using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Security.Cryptography;
using System.Collections.Specialized;
using System.Text;
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;
using Altius.BusinessAccessLayer.BALDataAccess;
using System.Data.SqlClient;

public partial class HR_Reports_HR_Lunch_Report : System.Web.UI.Page
{

    BALDataAccess objdata = new BALDataAccess();
    ReportDocument RD_Report = new ReportDocument();
    TransactionNoGenerate CommonClass_Function = new TransactionNoGenerate();


    System.Web.UI.WebControls.DataGrid grid = new System.Web.UI.WebControls.DataGrid();

    string SessionCompanyName;
    string SessionLocationName;
    string SessionAdmin;
    string SessionCcode;
    string SessionLcode;
    string RptName;string SSQL = ""; DataTable DT = new DataTable();
    string CompanyName = "";
    string LCode = "";
    string Address1 = ""; string FromDate = ""; string ToDate = "";
    string Address2 = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Isadmin"] == null)
        {
            Response.Redirect("../Default.aspx");
            Response.Write("Your session expired");
        }
        if (!IsPostBack)
        {

        }
        SessionCcode = Session["Ccode"].ToString();
        SessionLcode = Session["Lcode"].ToString();
        SessionAdmin = Session["Isadmin"].ToString();
        RptName = Request.QueryString["ReportName"].ToString();



        if (RptName == "Lunch Report")
        {
            FromDate = Request.QueryString["FromDate"] != null ? Request.QueryString["FromDate"].ToString().Trim() : "";
            ToDate = Request.QueryString["ToDate"] != null ? Request.QueryString["ToDate"].ToString().Trim() : "";

            // Only From Date given -> report for that single date
            if (ToDate == "")
            {
                ToDate = FromDate;
            }

            LUNCH_Report();
        }

    }

    private void LUNCH_Report()
    {
        SSQL = "select Date,ExistingCode,EmpName,Grade,DeptGrp as Department,DeptName as Sub_Department,IN_Time,Out_Time, ";
        SSQL += "isnull(Lunch_OUT,'') as Lunch_OUT,isnull(Lunch_IN,'') as Lunch_IN, (case when isnull(Lunch_OUT,'') <> '' And isnull(Lunch_IN,'') <> '' then ";
        SSQL += "(cast((DATEDIFF(MINUTE, CONVERT(TIME, Lunch_OUT), CONVERT(TIME, Lunch_IN)) / 60) as varchar(20)) + ':' + ";
        SSQL += "cast((DATEDIFF(MINUTE, CONVERT(TIME, Lunch_OUT), CONVERT(TIME, Lunch_IN)) % 60) as varchar(20))) else '' End) AS Total_hours from ( ";
        SSQL += "SELECT A.Attn_Date_Str as Date,A.ExistingCode,B.Wages as Grade,B.FirstName as EmpName,B.DeptGrp,B.DeptName,Multi_IN as IN_Time,Multi_OUT as Out_Time, ";
        SSQL += "PARSENAME(REPLACE(Multi_OUT, ',', '.'), 2) AS Lunch_OUT, ";
        SSQL += "(case when len(Multi_IN)<=8 then '' else PARSENAME(REPLACE(Multi_IN, ',', '.'), 1) end) AS Lunch_IN ";
        SSQL += "FROM Logtime_Days A inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
        SSQL += "WHERE A.loccode = 'PSW' AND (Multi_IN <> '' or Multi_OUT <> '') ";
        SSQL += "and convert(datetime,Attn_Date_Str,103) >= convert(datetime,'"+ FromDate + "',103) and convert(datetime,Attn_Date_Str,103) <= convert(datetime,'"+ ToDate + "',103)";
        SSQL += ") P Order by ExistingCode Asc ";

        DT = objdata.RptEmployeeMultipleDetails(SSQL);

        if (DT.Rows.Count > 0)
        {
            string attachment = "attachment;filename=Lunch_Report.xls";
            Response.ClearContent();
            Response.AddHeader("content-disposition", attachment);
            Response.ContentType = "application/ms-excel";


            DataTable CompanyDT = new DataTable();
            String query = "select * from CompanyMst where Ccode='" + SessionCcode + "'";
            CompanyDT = objdata.RptEmployeeMultipleDetails(query);

            CompanyName = CompanyDT.Rows[0]["Name"].ToString();
            LCode = SessionLcode;
            Address1 = CompanyDT.Rows[0]["Address1"].ToString();
            Address2 = CompanyDT.Rows[0]["Address2"].ToString();

            Response.Write("<table>");

            Response.Write("<tr Font-Bold='true' align='center'>");
            Response.Write("<td colspan='12'>");
            Response.Write("<a style=\"font-weight:bold\">" + CompanyName + "</a>");
            Response.Write(" -- ");
            Response.Write("<a style=\"font-weight:bold\">" + LCode + "</a>");
            Response.Write("</td>");
            Response.Write("</tr>");

            //Response.Write("<tr Font-Bold='true' align='center'>");
            //Response.Write("<td colspan='12'>");
            //Response.Write("<a style=\"font-weight:bold\">" + Address1 + " - " + Address2 + "</a>");
            //Response.Write("</td>");
            //Response.Write("</tr>");

            Response.Write("<tr Font-Bold='true' align='center'>");
            Response.Write("<td colspan='12'>");
            Response.Write("<a style=\"font-weight:bold\">LUNCH REPORT - " + FromDate + " to " + ToDate + "</a>");
            Response.Write("</td>");
            Response.Write("</tr>");

            Response.Write("</table>");

            grid.DataSource = DT;
            grid.DataBind();

            grid.HeaderStyle.Font.Bold = true;
            System.IO.StringWriter stw = new System.IO.StringWriter();
            HtmlTextWriter htextw = new HtmlTextWriter(stw);
            grid.RenderControl(htextw);

            Response.Write(stw.ToString());

            Response.End();
            Response.Clear();
        }

    }



}