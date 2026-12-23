using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Reports_Employee_Profile : System.Web.UI.Page
{
    private ReportDbHelper _db;
    private ReportExporter _exporter;
    private string _compCode = "";
    private string _locCode = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            Response.Redirect("~/Default.aspx");
            return;
        }

        // CompCode and LocCode always come from the active header location selection (Session["Ccode"] / Session["Lcode"])
        _compCode = Convert.ToString(Session["Ccode"]);
        _locCode = Convert.ToString(Session["Lcode"]);
        _db = new ReportDbHelper();
        _exporter = new ReportExporter();

        lblHeaderContext.Text = "Company: " + _compCode + " | Location: " + _locCode;

        if (!IsPostBack)
        {
            ClearMessage();
            BindReportDropdown();
            BindEmployees();
            BindDepartments();
            ApplyFilterVisibility();
        }
    }

    private void BindReportDropdown()
    {
        ddlReportName.Items.Clear();
        ddlReportName.Items.Add(new ListItem("-Select Report-", ""));

        List<IEmployeeReport> reports = ReportFactory.GetAll(_db);
        foreach (IEmployeeReport rpt in reports)
        {
            ddlReportName.Items.Add(new ListItem(rpt.Config.ReportName, rpt.Config.ReportCode));
        }
    }

    private void BindEmployees()
    {
        try
        {
            DataTable dt = _db.GetEmployees(_compCode, _locCode);
            ddlEmpName.Items.Clear();
            ddlEmpName.DataSource = dt;
            ddlEmpName.DataTextField = "DisplayName";
            ddlEmpName.DataValueField = "ExistingCode";
            ddlEmpName.DataBind();
            ddlEmpName.Items.Insert(0, new ListItem("-All Employees-", "0"));
        }
        catch (Exception ex)
        {
            ddlEmpName.Items.Clear();
            ddlEmpName.Items.Insert(0, new ListItem("-All Employees-", "0"));
            ShowMessage("Could not load employees: " + ex.Message);
        }
    }

    private void BindDepartments()
    {
        try
        {
            DataTable dt = _db.GetDepartments(_compCode, _locCode);
            ddlDept.Items.Clear();
            ddlDept.DataSource = dt;
            ddlDept.DataTextField = "DeptName";
            ddlDept.DataValueField = "DeptName";
            ddlDept.DataBind();
            ddlDept.Items.Insert(0, new ListItem("-All Departments-", "0"));
        }
        catch (Exception ex)
        {
            ddlDept.Items.Clear();
            ddlDept.Items.Insert(0, new ListItem("-All Departments-", "0"));
            ShowMessage("Could not load departments: " + ex.Message);
        }
    }

    protected void ddlReportName_SelectedIndexChanged(object sender, EventArgs e)
    {
        ClearMessage();
        Result_Panel.Visible = false;
        ApplyFilterVisibility();
    }

    private void ApplyFilterVisibility()
    {
        // Form reports open as a PDF in a new tab; grid reports show below the filters.
        bool isForm = !string.IsNullOrEmpty(ddlReportName.SelectedValue)
            && ReportFactory.Create(ddlReportName.SelectedValue, _db) is IPrintableReport;
        btnView.Visible = !isForm;
        btnOpenPdf.Visible = isForm;

        if (string.IsNullOrEmpty(ddlReportName.SelectedValue))
        {
            SetFilterGroups(true, true, true, true, true);
            return;
        }

        IEmployeeReport report = ReportFactory.Create(ddlReportName.SelectedValue, _db);
        ReportConfig cfg = report.Config;
        SetFilterGroups(cfg.DateRange, cfg.Employee, cfg.Dept, cfg.EmpType, cfg.Status);
    }

    private void SetFilterGroups(bool dateRange, bool employee, bool dept, bool empType, bool status)
    {
        divFromDate.Visible = dateRange;
        divToDate.Visible = dateRange;
        divEmployee.Visible = employee;
        divTokenNo.Visible = employee;
        divDept.Visible = dept;
        divEmpType.Visible = empType;
        divStatus.Visible = status;
    }

    protected void btnView_Click(object sender, EventArgs e)
    {
        ClearMessage();
        IEmployeeReport report;
        ReportFilter filter;
        DataTable dt;
        if (!TryLoadReport(out report, out filter, out dt))
        {
            return;
        }

        gvReport.DataSource = dt;
        gvReport.DataBind();

        if (gvReport.Rows.Count > 0 && gvReport.HeaderRow != null)
        {
            gvReport.HeaderRow.TableSection = TableRowSection.TableHeader;
        }

        lblReportTitle.Text = report.Config.ReportName;
        lblRecordCount.Text = dt.Rows.Count + " Record(s)";
        Result_Panel.Visible = true;
    }

    protected void btnExcel_Click(object sender, EventArgs e)
    {
        ClearMessage();
        IEmployeeReport report;
        ReportFilter filter;
        DataTable dt;
        if (!TryLoadReport(out report, out filter, out dt))
        {
            return;
        }

        try
        {
            ReportConfig cfg = report.Config;
            string templatePath = null;
            if (string.Equals(cfg.TemplateType, "EXCEL", StringComparison.OrdinalIgnoreCase) &&
                !string.IsNullOrEmpty(cfg.TemplatePath))
            {
                templatePath = Server.MapPath(cfg.TemplatePath);
            }

            string subtitle = report.GetSubtitle(filter);
            _exporter.ExportToExcel(Response, dt, cfg.ReportName, subtitle, templatePath, cfg.StartRow);
        }
        catch (Exception ex)
        {
            ShowMessage("Excel export failed: " + ex.Message);
        }
    }

    protected void btnPdf_Click(object sender, EventArgs e)
    {
        ClearMessage();
        if (!string.IsNullOrEmpty(ddlReportName.SelectedValue))
        {
            IPrintableReport form = ReportFactory.Create(ddlReportName.SelectedValue, _db) as IPrintableReport;
            if (form != null)
            {
                SendFormPdf();
                return;
            }
        }

        IEmployeeReport report;
        ReportFilter filter;
        DataTable dt;
        if (!TryLoadReport(out report, out filter, out dt))
        {
            return;
        }

        try
        {
            string subtitle = report.GetSubtitle(filter);
            _exporter.ExportToPdf(Response, dt, report.Config.ReportName, subtitle);
        }
        catch (Exception ex)
        {
            ShowMessage("PDF export failed: " + ex.Message);
        }
    }

    // Runs in the new tab: either the PDF itself or a short message saying why there is none.
    private void SendFormPdf()
    {
        Result_Panel.Visible = false;
        byte[] pdf = null;
        string name = "Report";
        string problem = null;

        IEmployeeReport report;
        ReportFilter filter;
        DataTable ignored;
        if (!TryLoadReport(out report, out filter, out ignored, false))
        {
            problem = lblMessage.Text;
        }
        else
        {
            try
            {
                IPrintableReport form = (IPrintableReport)report;
                string html = form.BuildHtml(filter);
                pdf = FormPdf.Create(html, form.Landscape);
                name = form.Config.ReportCode;
                foreach (string warning in form.Warnings)
                {
                    System.Diagnostics.Trace.TraceWarning(name + ": " + warning);
                }
                if (form.Warnings.Count > 0) LogWarnings(name, form.Warnings);
            }
            catch (Exception ex)
            {
                problem = "Error creating report: " + ex.Message;
            }
        }
        ClearMessage();

        Response.Clear();
        if (pdf != null)
        {
            Response.ContentType = "application/pdf";
            Response.AddHeader("content-disposition", "inline; filename=" + name + "_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".pdf");
            Response.BinaryWrite(pdf);
        }
        else
        {
            Response.ContentType = "text/html";
            Response.Write("<meta charset='utf-8'><p style='font-family:Segoe UI,sans-serif'>" + Server.HtmlEncode(problem) + "</p>");
        }
        Response.Flush();
        Response.SuppressContent = true;
        Context.ApplicationInstance.CompleteRequest();
    }

    private void LogWarnings(string report, List<string> warnings)
    {
        try
        {
            foreach (string warning in warnings)
            {
                System.IO.File.AppendAllText(Server.MapPath("~/App_Data/report_warnings.log"),
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm") + "  " + report + "  " + warning + Environment.NewLine);
            }
        }
        catch (System.IO.IOException) { }
        catch (UnauthorizedAccessException) { }
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        ClearMessage();
        if (ddlReportName.Items.Count > 0) ddlReportName.SelectedIndex = 0;
        txtFromDate.Text = "";
        txtToDate.Text = "";
        if (ddlEmpName.Items.Count > 0) ddlEmpName.SelectedIndex = 0;
        txtTokenNo.Text = "";
        if (ddlDept.Items.Count > 0) ddlDept.SelectedIndex = 0;
        ddlEmpType.SelectedIndex = 0;
        ddlStatus.SelectedValue = "Active";
        Result_Panel.Visible = false;
        gvReport.DataSource = null;
        gvReport.DataBind();
        ApplyFilterVisibility();
    }

    private bool TryLoadReport(out IEmployeeReport report, out ReportFilter filter, out DataTable dt)
    {
        return TryLoadReport(out report, out filter, out dt, true);
    }

    private bool TryLoadReport(out IEmployeeReport report, out ReportFilter filter, out DataTable dt, bool loadData)
    {
        report = null;
        filter = null;
        dt = null;

        if (string.IsNullOrEmpty(ddlReportName.SelectedValue))
        {
            ShowMessage("Please select a Report Name.");
            return false;
        }

        DateTime? fromDate = null;
        DateTime? toDate = null;

        if (divFromDate.Visible && !string.IsNullOrEmpty(txtFromDate.Text.Trim()))
        {
            DateTime parsedFrom;
            if (!TryParseDate(txtFromDate.Text.Trim(), out parsedFrom))
            {
                ShowMessage("Invalid From Date. Please use dd/mm/yyyy format.");
                return false;
            }
            fromDate = parsedFrom;
        }

        if (divToDate.Visible && !string.IsNullOrEmpty(txtToDate.Text.Trim()))
        {
            DateTime parsedTo;
            if (!TryParseDate(txtToDate.Text.Trim(), out parsedTo))
            {
                ShowMessage("Invalid To Date. Please use dd/mm/yyyy format.");
                return false;
            }
            toDate = parsedTo;
        }

        if (fromDate.HasValue && toDate.HasValue && fromDate.Value > toDate.Value)
        {
            ShowMessage("From Date cannot be greater than To Date.");
            return false;
        }

        try
        {
            report = ReportFactory.Create(ddlReportName.SelectedValue, _db);

            string empCode = txtTokenNo.Text.Trim();
            if (string.IsNullOrEmpty(empCode) && ddlEmpName.SelectedValue != "0")
            {
                empCode = ddlEmpName.SelectedValue;
            }

            filter = new ReportFilter();
            filter.CompCode = _compCode;
            filter.LocCode = _locCode;
            filter.FromDate = fromDate;
            filter.ToDate = toDate;
            filter.EmpCode = divEmployee.Visible ? empCode : null;
            filter.DeptName = divDept.Visible ? ddlDept.SelectedValue : null;
            filter.EmpType = divEmpType.Visible ? ddlEmpType.SelectedValue : null;
            filter.Status = divStatus.Visible ? ddlStatus.SelectedValue : null;

            dt = loadData ? report.GetData(filter) : null;
            return true;
        }
        catch (Exception ex)
        {
            ShowMessage("Error loading report: " + ex.Message);
            return false;
        }
    }

    private bool TryParseDate(string input, out DateTime result)
    {
        string[] formats = new string[] { "dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy", "yyyy-MM-dd" };
        return DateTime.TryParseExact(input, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out result);
    }

    private void ShowMessage(string message)
    {
        lblMessage.Text = message;
        lblMessage.Visible = true;
    }

    private void ClearMessage()
    {
        lblMessage.Text = "";
        lblMessage.Visible = false;
    }
}
