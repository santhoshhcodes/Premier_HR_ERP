using System;
using System.Collections.Generic;

public static class ReportFactory
{
    public static List<IEmployeeReport> GetAll(ReportDbHelper db)
    {
        // Register each report file here — NO Report_Master table needed!
        List<IEmployeeReport> reports = new List<IEmployeeReport>();
        reports.Add(new EmployeeProfileReport(db));
        reports.Add(new BankStatementReport(db));
        // Add remaining reports here, one class file per report inside App_Code/EmployeeReports/
        return reports;
    }

    public static IEmployeeReport Create(string reportCode, ReportDbHelper db)
    {
        List<IEmployeeReport> reports = GetAll(db);
        foreach (IEmployeeReport rpt in reports)
        {
            if (string.Equals(rpt.Config.ReportCode, reportCode, StringComparison.OrdinalIgnoreCase))
            {
                return rpt;
            }
        }

        throw new InvalidOperationException("No report class registered in ReportFactory for: " + reportCode);
    }
}
