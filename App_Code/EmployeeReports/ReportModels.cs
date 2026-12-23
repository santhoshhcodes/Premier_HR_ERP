using System;
using System.Data;

public class ReportConfig
{
    public string ReportCode { get; set; }
    public string ReportName { get; set; }
    public string TemplateType { get; set; } // GRID / EXCEL
    public string TemplatePath { get; set; }
    public int? StartRow { get; set; }
    public bool DateRange { get; set; }
    public bool Employee { get; set; }
    public bool Dept { get; set; }
    public bool EmpType { get; set; }
    public bool Status { get; set; }
}

public class ReportFilter
{
    public string CompCode { get; set; }
    public string LocCode { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public string EmpCode { get; set; }
    public string DeptName { get; set; }
    public string EmpType { get; set; }
    public string Status { get; set; }
}

public interface IEmployeeReport
{
    ReportConfig Config { get; }
    DataTable GetData(ReportFilter filter);
    string GetSubtitle(ReportFilter filter);
}
