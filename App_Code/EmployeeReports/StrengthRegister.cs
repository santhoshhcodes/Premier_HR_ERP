using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

/// <summary>Department / designation wise on-roll and present strength as on a date (To Date).</summary>
public class StrengthRegister : FormReportBase
{
    public StrengthRegister(ReportDbHelper db) : base(db, "StrengthRegister", "Strength Register")
    {
        _config.DateRange = true;
        _config.Dept = true;
        _config.EmpType = true;
    }

    private static DateTime AsOn(ReportFilter f)
    {
        return f.ToDate ?? f.FromDate ?? DateTime.Today;
    }

    public override string GetSubtitle(ReportFilter filter)
    {
        return "Location: " + filter.LocCode + "   |   As on " + AsOn(filter).ToString("dd-MM-yyyy");
    }

    public override DataTable GetData(ReportFilter f)
    {
        string sql = @"
            SELECT ISNULL(E.DeptName, '')    AS [Department],
                   ISNULL(E.Designation, '') AS [Designation],
                   SUM(CASE WHEN UPPER(E.Gender) LIKE 'M%' THEN 1 ELSE 0 END) AS [OnRoll Male],
                   SUM(CASE WHEN UPPER(E.Gender) LIKE 'F%' THEN 1 ELSE 0 END) AS [OnRoll Female],
                   COUNT(*) AS [OnRoll Total],
                   SUM(CASE WHEN P.ExistingCode IS NOT NULL AND UPPER(E.Gender) LIKE 'M%' THEN 1 ELSE 0 END) AS [Present Male],
                   SUM(CASE WHEN P.ExistingCode IS NOT NULL AND UPPER(E.Gender) LIKE 'F%' THEN 1 ELSE 0 END) AS [Present Female],
                   COUNT(P.ExistingCode) AS [Present Total],
                   COUNT(*) - COUNT(P.ExistingCode) AS [Diff]
            FROM Employee_Mst E
            LEFT JOIN (SELECT DISTINCT ExistingCode FROM LogTime_Days
                       WHERE CompCode = @CompCode AND LocCode = @LocCode
                         AND CONVERT(DATE, Attn_Date, 103) = @AsOn
                         AND TRY_CONVERT(DECIMAL(10,2), Present) > 0) P
                   ON P.ExistingCode = E.ExistingCode
            WHERE E.CompCode = @CompCode AND E.LocCode = @LocCode
              AND CONVERT(DATE, E.DOJ, 103) <= @AsOn
              AND (UPPER(E.IsActive) = 'YES' OR TRY_CONVERT(DATE, E.DOR, 103) > @AsOn) ";

        List<SqlParameter> ps = new List<SqlParameter>();
        ps.Add(P("@CompCode", f.CompCode));
        ps.Add(P("@LocCode", f.LocCode));
        ps.Add(P("@AsOn", AsOn(f)));
        if (HasValue(f.DeptName))
        {
            sql += " AND E.DeptName = @DeptName ";
            ps.Add(P("@DeptName", f.DeptName));
        }
        if (HasValue(f.EmpType))
        {
            sql += " AND UPPER(E.CatName) = UPPER(@EmpType) ";
            ps.Add(P("@EmpType", f.EmpType));
        }
        sql += " GROUP BY ISNULL(E.DeptName, ''), ISNULL(E.Designation, '') ORDER BY 1, 2";

        return _db.ExecuteQuery(sql, ps.ToArray());
    }

    public override string BuildHtml(ReportFilter filter)
    {
        StringBuilder sb = new StringBuilder();
        DataTable data = GetData(filter);
        if (data.Rows.Count == 0) { NoRecords(sb); return sb.ToString(); }

        CompanyInfo company = GetCompany(filter);
        sb.Append("<div class='page'><h2 class='c'>").Append(H(company.Name)).Append("</h2>")
          .Append("<div class='c'>Strength Register For ").Append(AsOn(filter).ToString("dd-MM-yyyy")).Append("</div>")
          .Append("<table class='g num'><thead><tr><th rowspan='2'>Department</th><th rowspan='2'>Designation</th>")
          .Append("<th colspan='3'>OnRoll Strength</th><th colspan='3'>Present Strength</th><th rowspan='2'>Diff</th></tr>")
          .Append("<tr><th>Male</th><th>Female</th><th>Total</th><th>Male</th><th>Female</th><th>Total</th></tr></thead><tbody>");

        int[] grand = new int[7];
        int i = 0;
        while (i < data.Rows.Count)
        {
            string dept = Convert.ToString(data.Rows[i]["Department"]);
            int end = i;
            while (end < data.Rows.Count && Convert.ToString(data.Rows[end]["Department"]) == dept) end++;

            int[] sub = new int[7];
            for (int r = i; r < end; r++)
            {
                sb.Append("<tr>");
                if (r == i) sb.Append("<td class='l b' rowspan='").Append(end - i + 1).Append("'><u>").Append(H(dept)).Append("</u></td>");
                sb.Append("<td class='l'>").Append(H(Convert.ToString(data.Rows[r]["Designation"]))).Append("</td>");
                for (int c = 0; c < 7; c++)
                {
                    int v = Convert.ToInt32(data.Rows[r][c + 2]);
                    sub[c] += v;
                    grand[c] += v;
                    sb.Append("<td>").Append(v).Append("</td>");
                }
                sb.Append("</tr>");
            }
            Total(sb, "<td class='b'>TOTAL:</td>", sub);
            i = end;
        }
        Total(sb, "<td class='b' colspan='2'>GRAND TOTAL:</td>", grand);
        sb.Append("</tbody></table></div>");
        return sb.ToString();
    }

    private static void Total(StringBuilder sb, string label, int[] values)
    {
        sb.Append("<tr class='b'>").Append(label);
        foreach (int v in values) sb.Append("<td>").Append(v).Append("</td>");
        sb.Append("</tr>");
    }
}
