using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;

/// <summary>Month and category wise wage statement from SalaryDetails.</summary>
public class WageStatementReport : FormReportBase
{
    private const int RowsPerPage = 18;

    private static readonly string[] Heads =
    {
        "Wage<br/>P.Day /<br/>Month", "Work<br/>Days", "NFH<br/>Day", "OT<br/>Hour", "Earned<br/>Basic", "Earned<br/>HRA",
        "Earned<br/>Conveyance", "Earned<br/>WA", "Earned<br/>Other Allow", "OT<br/>Wages", "Total<br/>wages",
        "ESI", "PF", "Mess", "Other<br/>Deduct", "Tot<br/>Deduct", "Net<br/>wages"
    };

    // Columns before this index (wage rate, days, hours) are not totalled.
    private const int FirstTotalled = 4;

    public WageStatementReport(ReportDbHelper db) : base(db, "WageStatement", "Wage Statement")
    {
        _config.DateRange = true;   // matched against the salary period's From Date
        _config.Employee = true;
        _config.Dept = true;
        _config.EmpType = true;
    }

    public override bool Landscape { get { return true; } }

    private class Line
    {
        public DateTime Month;
        public string Category, Code, Name, Dept, Designation;
        public decimal[] V;
    }

    private List<Line> Load(ReportFilter f)
    {
        if (!f.FromDate.HasValue || !f.ToDate.HasValue)
        {
            throw new InvalidOperationException("Select From Date and To Date (salary period).");
        }

        string sql = @"
            SELECT SD.*, EM.ExistingCode AS Emp_Code, EM.FirstName AS Emp_Name, EM.DeptName AS Emp_Dept,
                   EM.Designation AS Emp_Desig, EM.CatName AS Emp_Cat
            FROM SalaryDetails SD
            INNER JOIN Employee_Mst EM ON EM.EmpNo = SD.EmpNo AND EM.CompCode = SD.Ccode AND EM.LocCode = SD.Lcode
            WHERE SD.Ccode = @CompCode AND SD.Lcode = @LocCode
              AND CONVERT(DATE, SD.FromDate, 103) >= @FromDate
              AND CONVERT(DATE, SD.FromDate, 103) <= @ToDate ";

        List<SqlParameter> ps = new List<SqlParameter>();
        ps.Add(P("@CompCode", f.CompCode));
        ps.Add(P("@LocCode", f.LocCode));
        ps.Add(P("@FromDate", f.FromDate.Value));
        ps.Add(P("@ToDate", f.ToDate.Value));
        if (HasValue(f.EmpCode))
        {
            sql += " AND (EM.ExistingCode = @EmpCode OR EM.MachineID = @EmpCode) ";
            ps.Add(P("@EmpCode", f.EmpCode));
        }
        if (HasValue(f.DeptName))
        {
            sql += " AND EM.DeptName = @DeptName ";
            ps.Add(P("@DeptName", f.DeptName));
        }
        if (HasValue(f.EmpType))
        {
            sql += " AND UPPER(EM.CatName) = UPPER(@EmpType) ";
            ps.Add(P("@EmpType", f.EmpType));
        }
        sql += " ORDER BY CONVERT(DATE, SD.FromDate, 103), EM.CatName, EM.ExistingCode";

        List<Line> lines = new List<Line>();
        foreach (DataRow r in _db.ExecuteQuery(sql, ps.ToArray()).Rows)
        {
            DateTime from = Date(r, "FromDate") ?? f.FromDate.Value;
            decimal basic = Dec(r, "BasicAndDANew");
            if (basic == 0) basic = Dec(r, "BasicandDA");
            decimal esi = Dec(r, "ESI"), pf = Dec(r, "ProvidentFund"), mess = Dec(r, "Messdeduction");
            decimal totalDeduction = Dec(r, "TotalDeductions");

            Line l = new Line();
            l.Month = new DateTime(from.Year, from.Month, 1);
            l.Category = S(r, "Emp_Cat");
            l.Code = S(r, "Emp_Code");
            l.Name = S(r, "Emp_Name");
            l.Dept = S(r, "Emp_Dept");
            l.Designation = S(r, "Emp_Desig");
            l.V = new decimal[]
            {
                Dec(r, "Basic_SM"), Dec(r, "WorkedDays"), Dec(r, "NFh"), Dec(r, "OTHoursNew"),
                basic, Dec(r, "BasicHRA"), Dec(r, "ConvAllow"), Dec(r, "WashingAllow"), Dec(r, "Basic_Spl_Allowance"),
                Dec(r, "OTHoursAmtNew"), Dec(r, "GrossEarnings"), esi, pf, mess,
                totalDeduction - esi - pf - mess, totalDeduction, Dec(r, "RoundOffNetPay")
            };
            lines.Add(l);
        }
        return lines;
    }

    private static string Month(DateTime m)
    {
        return m.ToString("MMMM - yyyy", CultureInfo.InvariantCulture);
    }

    public override DataTable GetData(ReportFilter filter)
    {
        DataTable t = TextTable("Month", "Emp ID", "Emp Name", "Department", "Designation");
        foreach (string h in Heads) t.Columns.Add(h.Replace("<br/>", " "), typeof(string));
        foreach (Line l in Load(filter))
        {
            List<object> row = new List<object>(new object[] { Month(l.Month), l.Code, l.Name, l.Dept, l.Designation });
            foreach (decimal v in l.V) row.Add(Money(v));
            t.Rows.Add(row.ToArray());
        }
        return t;
    }

    public override string BuildHtml(ReportFilter filter)
    {
        StringBuilder sb = new StringBuilder();
        List<Line> lines = Load(filter);
        if (lines.Count == 0) { NoRecords(sb); return sb.ToString(); }
        CompanyInfo company = GetCompany(filter);

        // group by month + category, then split each group into pages
        List<List<Line>> groups = new List<List<Line>>();
        foreach (Line l in lines)
        {
            List<Line> g = groups.Count > 0 ? groups[groups.Count - 1] : null;
            if (g == null || g[0].Month != l.Month || g[0].Category != l.Category) groups.Add(g = new List<Line>());
            g.Add(l);
        }
        int pages = 0, page = 0;
        foreach (List<Line> g in groups) pages += (g.Count + RowsPerPage - 1) / RowsPerPage;

        foreach (List<Line> g in groups)
        {
            decimal[] totals = new decimal[Heads.Length];
            for (int start = 0; start < g.Count; start += RowsPerPage)
            {
                page++;
                sb.Append("<div class='page wage'><h2 class='c'>").Append(H(company.Name)).Append("</h2>")
                  .Append("<div class='split b'><span></span><span>Wage Statement for ").Append(Month(g[0].Month))
                  .Append("</span><span>").Append(H(g[0].Category)).Append("</span></div>")
                  .Append("<table class='g num'><thead><tr><th>S.<br/>No</th><th>Emp<br/>ID</th><th>EmpName</th><th>Department<br/>Designation</th>");
                foreach (string h in Heads) sb.Append("<th>").Append(h).Append("</th>");
                sb.Append("</tr></thead><tbody>");

                for (int i = start; i < g.Count && i < start + RowsPerPage; i++)
                {
                    Line l = g[i];
                    sb.Append("<tr><td>").Append(i + 1).Append("</td><td>").Append(H(l.Code))
                      .Append("</td><td class='l'>").Append(H(l.Name))
                      .Append("</td><td class='l'>").Append(H(l.Dept)).Append("<br/>").Append(H(l.Designation)).Append("</td>");
                    for (int c = 0; c < Heads.Length; c++)
                    {
                        totals[c] += l.V[c];
                        sb.Append("<td>").Append(Money(l.V[c])).Append("</td>");
                    }
                    sb.Append("</tr>");
                }

                if (start + RowsPerPage >= g.Count)
                {
                    sb.Append("<tr class='b'><td colspan='4'>TOTAL</td>");
                    for (int c = 0; c < Heads.Length; c++) sb.Append("<td>").Append(c < FirstTotalled ? "" : Money(totals[c])).Append("</td>");
                    sb.Append("</tr>");
                }
                sb.Append("</tbody></table><div class='r'>Page ").Append(page).Append(" of ").Append(pages).Append("</div></div>");
            }
        }
        return sb.ToString();
    }
}
