using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

public class BankStatementReport : IEmployeeReport
{
    private readonly ReportDbHelper _db;
    private readonly ReportConfig _config;

    public BankStatementReport(ReportDbHelper db)
    {
        _db = db;
        _config = new ReportConfig();
        _config.ReportCode = "BankStatement";
        _config.ReportName = "Bank Statement Report";
        _config.TemplateType = "GRID";
        _config.DateRange = true;   // Only From Date & To Date shown on UI
        _config.Employee = false;
        _config.Dept = false;
        _config.EmpType = false;
        _config.Status = false;
    }

    public ReportConfig Config
    {
        get { return _config; }
    }

    public DataTable GetData(ReportFilter filter)
    {
        string sql = @"
            SELECT
                EmpNo       AS [Emp No],
                FirstName   AS [Employee Name],
                BankName    AS [Bank Name],
                AccountNo   AS [Account No],
                BaseSalary  AS [Base Salary]
            FROM Employee_Mst
            WHERE IsActive = 'yes'
              AND CompCode = @CompCode
              AND LocCode  = @LocCode ";

        List<SqlParameter> parameters = new List<SqlParameter>();
        parameters.Add(new SqlParameter("@CompCode", filter.CompCode ?? string.Empty));
        parameters.Add(new SqlParameter("@LocCode", filter.LocCode ?? string.Empty));

        if (filter.FromDate.HasValue)
        {
            sql += " AND CONVERT(DATE, DOJ, 103) >= @FromDate ";
            parameters.Add(new SqlParameter("@FromDate", filter.FromDate.Value));
        }

        if (filter.ToDate.HasValue)
        {
            sql += " AND CONVERT(DATE, DOJ, 103) <= @ToDate ";
            parameters.Add(new SqlParameter("@ToDate", filter.ToDate.Value));
        }

        sql += " ORDER BY EmpNo ";

        return _db.ExecuteQuery(sql, parameters.ToArray());
    }

    public string GetSubtitle(ReportFilter filter)
    {
        string text = "Location: " + filter.LocCode;
        if (filter.FromDate.HasValue || filter.ToDate.HasValue)
        {
            string fromText = filter.FromDate.HasValue ? filter.FromDate.Value.ToString("dd/MM/yyyy") : "-";
            string toText = filter.ToDate.HasValue ? filter.ToDate.Value.ToString("dd/MM/yyyy") : "-";
            text += "   |   Period: " + fromText + " to " + toText;
        }
        return text;
    }
}
