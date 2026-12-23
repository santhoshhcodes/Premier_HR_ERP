using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using System.Web;

/// <summary>A report that has its own print layout in addition to the flat data table.</summary>
public interface IPrintableReport : IEmployeeReport
{
    bool Landscape { get; }
    string BuildHtml(ReportFilter filter);
    List<string> Warnings { get; }
}

public class CompanyInfo
{
    public string Name;
    public string Address;
}

public abstract class FormReportBase : IPrintableReport
{
    protected readonly ReportDbHelper _db;
    protected readonly ReportConfig _config = new ReportConfig();
    private readonly List<string> _warnings = new List<string>();

    protected FormReportBase(ReportDbHelper db, string code, string name)
    {
        _db = db;
        _config.ReportCode = code;
        _config.ReportName = name;
        _config.TemplateType = "GRID";
    }

    public ReportConfig Config { get { return _config; } }
    public virtual bool Landscape { get { return false; } }
    public List<string> Warnings { get { return _warnings; } }

    public abstract DataTable GetData(ReportFilter filter);
    public abstract string BuildHtml(ReportFilter filter);

    public virtual string GetSubtitle(ReportFilter filter)
    {
        return "Location: " + filter.LocCode;
    }

    protected void Warn(string message)
    {
        if (!_warnings.Contains(message)) _warnings.Add(message);
    }

    // ---------------- data ----------------

    protected static SqlParameter P(string name, object value)
    {
        return new SqlParameter(name, value ?? string.Empty);
    }

    /// <summary>Secondary lookup: a failure leaves those fields blank and is shown on screen.</summary>
    protected DataTable TryQuery(string what, string sql, params SqlParameter[] parameters)
    {
        try
        {
            return _db.ExecuteQuery(sql, parameters);
        }
        catch (SqlException ex)
        {
            Warn("Could not read " + what + " (left blank): " + ex.Message);
            return new DataTable();
        }
    }

    protected static bool HasValue(string v)
    {
        return !string.IsNullOrEmpty(v) && v != "0";
    }

    /// <summary>Employees matching the screen filters. Date range applies to DOJ unless applyDojRange is false.</summary>
    protected DataTable GetEmployeeRows(ReportFilter f, bool applyDojRange)
    {
        bool hasRange = f.FromDate.HasValue || f.ToDate.HasValue;
        if (!HasValue(f.EmpCode) && !HasValue(f.DeptName) && !hasRange)
        {
            throw new InvalidOperationException("Select an employee, a department or a date range.");
        }

        string sql = "SELECT * FROM Employee_Mst WHERE CompCode = @CompCode AND LocCode = @LocCode ";
        List<SqlParameter> ps = new List<SqlParameter>();
        ps.Add(P("@CompCode", f.CompCode));
        ps.Add(P("@LocCode", f.LocCode));

        if (HasValue(f.EmpCode))
        {
            sql += " AND (ExistingCode = @EmpCode OR MachineID = @EmpCode) ";
            ps.Add(P("@EmpCode", f.EmpCode));
        }
        if (HasValue(f.DeptName))
        {
            sql += " AND DeptName = @DeptName ";
            ps.Add(P("@DeptName", f.DeptName));
        }
        if (applyDojRange && f.FromDate.HasValue)
        {
            sql += " AND CONVERT(DATE, DOJ, 103) >= @FromDate ";
            ps.Add(P("@FromDate", f.FromDate.Value));
        }
        if (applyDojRange && f.ToDate.HasValue)
        {
            sql += " AND CONVERT(DATE, DOJ, 103) <= @ToDate ";
            ps.Add(P("@ToDate", f.ToDate.Value));
        }
        sql += " ORDER BY ExistingCode";

        return _db.ExecuteQuery(sql, ps.ToArray());
    }

    protected CompanyInfo GetCompany(ReportFilter f)
    {
        CompanyInfo info = new CompanyInfo();
        DataTable comp = TryQuery("company master",
            "SELECT * FROM Company_Mst WHERE CompCode = @CompCode", P("@CompCode", f.CompCode));
        DataTable loc = TryQuery("location master",
            "SELECT * FROM Location_Mst WHERE CompCode = @CompCode AND LocCode = @LocCode",
            P("@CompCode", f.CompCode), P("@LocCode", f.LocCode));

        DataRow c = comp.Rows.Count > 0 ? comp.Rows[0] : null;
        DataRow l = loc.Rows.Count > 0 ? loc.Rows[0] : null;

        info.Name = First(S(c, "Cname"), S(c, "CompName"), Setting("Report_CompanyName", "Premier Spg & Wvg Mills Pvt Ltd"));

        string address = Join(", ", S(l, "Add1"), S(l, "Add2"), S(l, "Pincode"));
        if (address.Length == 0) address = Join(", ", S(c, "Address1"), S(c, "Address2"), S(c, "Pincode"));
        if (address.Length == 0) address = Setting("Report_CompanyAddress", "Malur Road, Belathur Post, Bagalur, Hosur Taluk, Krishnagiri Dist - 635124");
        info.Address = address;
        return info;
    }

    /// <summary>Family members flagged as nominee (or given a nominee percentage).</summary>
    protected DataTable GetNominees(ReportFilter f, DataRow emp)
    {
        return TryQuery("family / nominee details",
            @"SELECT * FROM Employee_Family_Members_Det
              WHERE CCode = @CompCode AND LCode = @LocCode AND EmpNo = @EmpNo
                AND (ISNULL(CONVERT(VARCHAR(20), Member_Nominee_Per), '') NOT IN ('', '0', '0.00')
                     OR UPPER(ISNULL(Member_Nominee, '')) NOT IN ('', 'NO', 'N', '-', '0'))",
            P("@CompCode", f.CompCode), P("@LocCode", f.LocCode), P("@EmpNo", S(emp, "EmpNo")));
    }

    // ---------------- values ----------------

    protected static string S(DataRow r, string column)
    {
        if (r == null || !r.Table.Columns.Contains(column) || r[column] == DBNull.Value) return "";
        object v = r[column];
        if (v is DateTime) return FormatDate((DateTime)v);
        return Convert.ToString(v).Trim();
    }

    protected static decimal Dec(DataRow r, string column)
    {
        decimal d;
        return decimal.TryParse(S(r, column), NumberStyles.Any, CultureInfo.InvariantCulture, out d) ? d : 0m;
    }

    protected static DateTime? Date(DataRow r, string column)
    {
        if (r == null || !r.Table.Columns.Contains(column) || r[column] == DBNull.Value) return null;
        DateTime d;
        if (r[column] is DateTime)
        {
            d = (DateTime)r[column];
        }
        else
        {
            string[] formats = { "dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy", "yyyy-MM-dd", "yyyy/MM/dd",
                                 "dd/MM/yyyy HH:mm:ss", "dd-MM-yyyy HH:mm:ss" };
            if (!DateTime.TryParseExact(Convert.ToString(r[column]).Trim(), formats,
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out d)) return null;
        }
        if (d.Year <= 1900) return null;   // empty text saved into a datetime column
        return d;
    }

    protected static string FormatDate(DateTime? d)
    {
        return d.HasValue && d.Value.Year > 1900 ? d.Value.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture) : "";
    }

    protected static DateTime? LeftDate(DataRow emp)
    {
        DateTime? d = Date(emp, "DOR");
        return d.HasValue ? d : Date(emp, "ResignDate");
    }

    protected static string Money(decimal value)
    {
        return value.ToString("0.00", CultureInfo.InvariantCulture);
    }

    protected static string First(params string[] values)
    {
        foreach (string v in values) if (!string.IsNullOrEmpty(v)) return v;
        return "";
    }

    protected static string Join(string separator, params string[] values)
    {
        List<string> parts = new List<string>();
        foreach (string v in values)
        {
            string t = (v ?? "").Trim().TrimEnd(',');
            if (t.Length > 0 && !t.StartsWith("-Select", StringComparison.OrdinalIgnoreCase)) parts.Add(t);
        }
        return string.Join(separator, parts.ToArray());
    }

    protected static string PermanentAddress(DataRow e)
    {
        return Join(", ", S(e, "Address1"), S(e, "Taluk_Perm"), S(e, "Permanent_Dist"), S(e, "StateName"));
    }

    protected static string Setting(string key, string fallback)
    {
        string v = ConfigurationManager.AppSettings[key];
        return string.IsNullOrEmpty(v) ? fallback : v;
    }

    // ---------------- html ----------------

    protected static string H(string text)
    {
        return HttpUtility.HtmlEncode(text ?? "");
    }

    /// <summary>Numbered "label ....... value" line used by the statutory forms.</summary>
    protected static void Field(StringBuilder sb, string number, string label, string value)
    {
        sb.Append("<div class='fld'><span class='no'>").Append(H(number)).Append("</span><span class='lb'>")
          .Append(H(label)).Append("</span><span class='vl'>").Append(H(value)).Append("</span></div>");
    }

    protected static void NoRecords(StringBuilder sb)
    {
        sb.Append("<p>No records found for the selected filters.</p>");
    }

    protected static DataTable TextTable(params string[] columns)
    {
        DataTable t = new DataTable();
        foreach (string c in columns) t.Columns.Add(c, typeof(string));
        return t;
    }
}
