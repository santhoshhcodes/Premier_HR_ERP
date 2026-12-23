using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using System.Data;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using Altius.BusinessAccessLayer.BALDataAccess;
using System.Security.Cryptography;
using System.Collections.Specialized;
using System.Text;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using WebFormsTest;
using Microsoft.Office;
using Excel = Microsoft.Office.Interop.Excel;
using System.Runtime.InteropServices;
using System.Collections;

public partial class Reporting_To_Report : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();
    string SessionAdmin;
    string SessionCcode;
    string SessionLcode;
    string SSQL;
    DateTime date1;
    DateTime Date2 = new DateTime();
    int intK;
    DataTable AutoDTable = new DataTable();
    string Date_Value_Str;

    DataTable dt = new DataTable();
    System.Web.UI.WebControls.DataGrid grid =
                           new System.Web.UI.WebControls.DataGrid();

    protected void Page_Load(object sender, EventArgs e)
    {


        if (Session["Isadmin"] == null)
        {
            Response.Redirect("../Default.aspx");
            Response.Write("Your session expired");
        }
        SessionAdmin = Session["Isadmin"].ToString();
        SessionCcode = Session["Ccode"].ToString();
        SessionLcode = Session["Lcode"].ToString();


        if (!IsPostBack)
        {
            Page.Title = "HR Module :: Master";
            //HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Link_Admin_Master"));
            //li.Attributes.Add("class", "droplink active open");
            Fin_Year_Add();
            //Load_Emp();
            Load_EmpType();
            txtfromDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
        }
        // Load_TwoDates();
         
    }

    private void Load_EmpType()
    {
        SSQL = "Select EmpType from MstEmployeeType";
        dt = objdata.RptEmployeeMultipleDetails(SSQL);
        ddlEmployee.DataSource = dt;
        DataRow dr = dt.NewRow();
        dr["EmpType"] = "-Select-";
        dr["EmpType"] = "-Select-";
        dt.Rows.InsertAt(dr, 0);
        ddlEmployee.DataValueField = "EmpType";
        ddlEmployee.DataTextField = "EmpType";
        ddlEmployee.DataBind();

    }

    private void Load_Emp()
    {
        SSQL = "Select EmpNo from Employee_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and CatName='" + ddlEmployee.SelectedItem.Text + "'";
        dt = objdata.RptEmployeeMultipleDetails(SSQL);
        ddlEmpNo.DataSource = dt;
        DataRow dr = dt.NewRow();
        dr["EmpNo"] = "0";
        dr["EmpNo"] = "0";
        dt.Rows.InsertAt(dr, 0);
        ddlEmpNo.DataValueField = "EmpNo";
        ddlEmpNo.DataTextField = "EmpNo";
        ddlEmpNo.DataBind();
    }
    protected void ddlEmployee_OnSelectedIndexChanged(object sender,EventArgs e)
    {
        Load_Emp();
    }
    public void Fin_Year_Add()
    {
        int CurrentYear;


        CurrentYear = System.DateTime.Now.Year;

        ddlYear.Items.Clear();
        ddlYear.Items.Add("-Select-");
        for (int i = 0; i < 11; i++)
        {
            ddlYear.Items.Add(Convert.ToString(CurrentYear));
            CurrentYear = CurrentYear - 1;
        }

    }

    protected void ddlYear_SelectedIndexChanged(object sender, EventArgs e)
    {
        //Load_Data_EL_Credit();
    }
    
    protected void ddlMonth_SelectedIndexChanged(object sender, EventArgs e)
    {
        
    }

    protected void btndownload_Click(object sender, EventArgs e)
    {
        SSQL = "Select ROW_NUMBER() over(order by MachineID)[S No],MachineID[EmpNo],FirstName[Name],DeptName[Department],";
        SSQL = SSQL + " Designation,Multi_IN[Punch IN],Multi_OUT[Punch OUT] from LogTime_Days";
        SSQL = SSQL + " Where CompCode='"+ SessionCcode +"' and LocCode='"+ SessionLcode +"' and CONVERT(Date,Attn_Date_Str,103)=CONVERT(date,'"+ txtfromDate.Text +"',103)";
        DataTable DT = objdata.RptEmployeeMultipleDetails(SSQL);

        grid.DataSource = DT;
        grid.DataBind();
        string attachment = "attachment;filename=PUNCHING_REPORT.xls";
        Response.ClearContent();
        Response.AddHeader("content-disposition", attachment);
        Response.ContentType = "application/ms-excel";
        grid.HeaderStyle.Font.Bold = true;
        System.IO.StringWriter stw = new System.IO.StringWriter();
        HtmlTextWriter htextw = new HtmlTextWriter(stw);
        grid.RenderControl(htextw);
        Response.Write("<table>");
        //Response.Write("<tr Font-Bold='true' align='center'>");
        //Response.Write("<td colspan='10'>");
        //Response.Write("<a style=\"font-weight:bold\">" + Session["Ccode"].ToString() + "</a>");
        //Response.Write("--");
        //Response.Write("<a style=\"font-weight:bold\">" + Session["Lcode"].ToString() + "</a>");
        //Response.Write("</td>");
        //Response.Write("</tr>");
        Response.Write("<tr Font-Bold='true' align='center'>");
        Response.Write("<td colspan='7'>");
        Response.Write("<a style=\"font-weight:bold;align='center'\">PUNCHING_Report -" + Session["Lcode"].ToString() + "-" + txtfromDate.Text + "</a>");

        Response.Write("</td>");
        Response.Write("</tr>");
        //Response.Write("<tr Font-Bold='true' align='center'>");
        //Response.Write("<td colspan='10'>");
        //Response.Write("<a style=\"font-weight:bold\"> FROM -" + FromDate + "</a>");
        //Response.Write("&nbsp;&nbsp;&nbsp;");
        //Response.Write("<a style=\"font-weight:bold\"> TO -" + ToDate + "</a>");
        //Response.Write("</td>");
        //Response.Write("</tr>");
        Response.Write("</table>");
        Response.Write(stw.ToString());
        Response.End();
        Response.Clear();

    }
}







