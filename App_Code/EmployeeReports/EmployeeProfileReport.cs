using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

public class EmployeeProfileReport : IEmployeeReport
{
    private readonly ReportDbHelper _db;
    private readonly ReportConfig _config;

    public EmployeeProfileReport(ReportDbHelper db)
    {
        _db = db;
        _config = new ReportConfig();
        _config.ReportCode = "EmployeeProfile";
        _config.ReportName = "Employee Profile Report";
        _config.TemplateType = "GRID";
        _config.DateRange = true;
        _config.Employee = true;
        _config.Dept = true;
        _config.EmpType = true;
        _config.Status = true;
    }

    public ReportConfig Config
    {
        get { return _config; }
    }

    public DataTable GetData(ReportFilter filter)
    {
        string sql = @"
            SELECT
                ROW_NUMBER() OVER (ORDER BY EM.ExistingCode) AS [SNo],
                EM.ExistingCode                              AS [Emp Code],
                EM.MachineID                                 AS [Token No],
                EM.FirstName                                 AS [Employee Name],
                EM.Gender                                    AS [Gender],
                CONVERT(VARCHAR(10), EM.BirthDate, 103)      AS [DOB],
                CONVERT(VARCHAR(10), EM.DOJ, 103)            AS [DOJ],
                EM.DeptName                                  AS [Department],
                EM.Designation                               AS [Designation],
                EM.CatName                                   AS [Category],
                EM.Qualification                             AS [Qualification],
                EM.EmployeeMobile                            AS [Mobile],
                EM.IsActive                                  AS [Active]
            FROM Employee_Mst EM
            WHERE EM.CompCode = @CompCode
              AND EM.LocCode  = @LocCode ";

        List<SqlParameter> parameters = new List<SqlParameter>();
        parameters.Add(new SqlParameter("@CompCode", filter.CompCode ?? string.Empty));
        parameters.Add(new SqlParameter("@LocCode", filter.LocCode ?? string.Empty));

        if (filter.FromDate.HasValue)
        {
            sql += " AND CONVERT(DATE, EM.DOJ, 103) >= @FromDate ";
            parameters.Add(new SqlParameter("@FromDate", filter.FromDate.Value));
        }

        if (filter.ToDate.HasValue)
        {
            sql += " AND CONVERT(DATE, EM.DOJ, 103) <= @ToDate ";
            parameters.Add(new SqlParameter("@ToDate", filter.ToDate.Value));
        }

        if (!string.IsNullOrEmpty(filter.EmpCode) && filter.EmpCode != "0")
        {
            sql += " AND (EM.ExistingCode = @EmpCode OR EM.MachineID = @EmpCode) ";
            parameters.Add(new SqlParameter("@EmpCode", filter.EmpCode));
        }

        if (!string.IsNullOrEmpty(filter.DeptName) && filter.DeptName != "0")
        {
            sql += " AND EM.DeptName = @DeptName ";
            parameters.Add(new SqlParameter("@DeptName", filter.DeptName));
        }

        if (!string.IsNullOrEmpty(filter.EmpType) && filter.EmpType != "0")
        {
            sql += " AND UPPER(EM.CatName) = UPPER(@EmpType) ";
            parameters.Add(new SqlParameter("@EmpType", filter.EmpType));
        }

        if (filter.Status == "Active")
        {
            sql += " AND UPPER(ISNULL(EM.IsActive, '')) = 'YES' ";
        }
        else if (filter.Status == "DeActive")
        {
            sql += " AND UPPER(ISNULL(EM.IsActive, '')) <> 'YES' ";
        }

        sql += " ORDER BY EM.ExistingCode ";

        return _db.ExecuteQuery(sql, parameters.ToArray());
    }

    public string GetSubtitle(ReportFilter filter)
    {
        string text = "Location: " + filter.LocCode;
        if (filter.FromDate.HasValue || filter.ToDate.HasValue)
        {
            string fromText = filter.FromDate.HasValue ? filter.FromDate.Value.ToString("dd/MM/yyyy") : "-";
            string toText = filter.ToDate.HasValue ? filter.ToDate.Value.ToString("dd/MM/yyyy") : "-";
            text += "   |   DOJ Period: " + fromText + " to " + toText;
        }
        return text;
    }
}
