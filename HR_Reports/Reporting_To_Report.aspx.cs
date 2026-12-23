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



public partial class Reporting_To_Report : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();
    string SessionAdmin;        
    string SessionCcode;
    string SessionLcode;
    string SSQL;
    DataTable dt = new DataTable();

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
            Page.Title = "PREMIER :: Master";
            //HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Link_Admin_Master"));
            //li.Attributes.Add("class", "droplink active open");
            Load_Report_Person_1(); 
            Load_Report_Person_2();

        }
        
    }


    protected void btndownload_Click(object sender, EventArgs e)
    {
        try
        {
            DataGrid grid = new DataGrid();


            SSQL = "";
            SSQL = SSQL + " Select ExistingCode,FirstName,DeptName,Designation,Report_Person_ID,Report_Person_Name,Report_Person_ID1,Report_Person_Name1 from Employee_Mst ";
            SSQL = SSQL + "where Compcode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and IsActive='Yes' ";

            if (ddlRepp1.SelectedItem.Text != "-Select-")
            {
                SSQL = SSQL + "and Report_Person_Name='" + ddlRepp1.SelectedItem.Text + "'";
            }
            if (ddlRepp2.SelectedItem.Text != "-Select-")
            {
                SSQL = SSQL + "and Report_Person_Name1='" + ddlRepp2.SelectedItem.Text + "'";
            }
            dt = objdata.RptEmployeeMultipleDetails(SSQL);

            if (dt.Rows.Count > 0)
            {
                grid.DataSource = dt;

                grid.DataBind();
                string attachment = "attachment;filename=Excel.xls";
                Response.ClearContent();
                Response.AddHeader("content-disposition", attachment);
                Response.ContentType = "application/ms-excel";


                grid.HeaderStyle.Font.Bold = true;
                System.IO.StringWriter stw = new System.IO.StringWriter();
                HtmlTextWriter htextw = new HtmlTextWriter(stw);
                grid.RenderControl(htextw);
                Response.Write("<table border='1'>");              

                Response.Write("<tr>");
                Response.Write("<td align='center' colspan='8'>");
                Response.Write("<a style=\"font-weight:bold\">PREMIER LIMITED</a>");
                Response.Write("</td>");
                Response.Write("</tr>");

                Response.Write("<tr>");
                Response.Write("<td align='center' colspan='8'>");
                Response.Write("<a style=\"font-weight:bold\">" + SessionCcode + "-" + SessionLcode + "</a>");
                Response.Write("</td>");
                Response.Write("</tr>");

                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td align='center' colspan='8'>");
                Response.Write("<a style=\"font-weight:bold\">Reporting_To_Report</a>");
                Response.Write("</td>");
                Response.Write("</tr Font-Bold='true' align='center'>");
                Response.Write("</table>");

                Response.Write(stw.ToString());
                Response.End();
                Response.Clear();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('No More Records..');", true);
            }
        }
        catch(Exception ex)
        {

        }
    }

    private void Load_Report_Person_1()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        ddlRepp1.Items.Clear();
        query = "select Distinct Report_Person_Name from Employee_Mst where Compcode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' "; 
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        ddlRepp1.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["Report_Person_Name"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        ddlRepp1.DataTextField = "Report_Person_Name";
        ddlRepp1.DataBind();
    }


    private void Load_Report_Person_2()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        ddlRepp2.Items.Clear();
        query = "Select Distinct Report_Person_Name1 from Employee_Mst where Compcode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        ddlRepp2.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["Report_Person_Name1"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        ddlRepp2.DataTextField = "Report_Person_Name1";
        ddlRepp2.DataBind();

    }


}



