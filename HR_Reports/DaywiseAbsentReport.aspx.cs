using Altius.BusinessAccessLayer.BALDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class HR_Reports_DaywiseAbsentReport : System.Web.UI.Page
{
    string SessionCompanyName;
    string SessionLocationName;
    string SessionAdmin;
    string SessionCcode;
    string SessionLcode;
    string SessionUserType;
    string Division;
    string Status;
    double Final_Count;
    string TokenNo;

    double Present_Count;
    double Absent_Count;
    decimal Fixed_Work_Days;
    decimal Month_WH_Count;
    double Present_WH_Count;
    double NFH_Days_Count;
    double NFH_Days_Present_Count;

    BALDataAccess objdata = new BALDataAccess();

    string SSQL = "";
    DataTable AutoDTable = new DataTable();
    DataTable OTdata = new DataTable();
    DataTable MEmployeeDS = new DataTable();
    DateTime date1;
    DateTime date2;
    DateTime Date2 = new DateTime();
    int intK;
    string FromDate;
    string ToDate;
    string Date_Value_Str;
    string Date_Value_Str1;
    string Date_value_str1;
    string[] Time_Minus_Value_Check;
    string WagesType;
    double leaveCount;
    string TempWages = "";
    string SessionUserType_1 = "";
    string Rpt_Type_Str = "Days";
    System.Web.UI.WebControls.DataGrid grid =
                            new System.Web.UI.WebControls.DataGrid();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Isadmin"] == null)
        {
            Response.Redirect("../Default.aspx");
            Response.Write("Your session expired");
        }
        else
        {

            if (!IsPostBack)
            {
                Page.Title = "Spay Module | Report- OT Report";

            }

            SessionCcode = Session["Ccode"].ToString();
            SessionLcode = Session["Lcode"].ToString();
            SessionUserType = Session["Isadmin"].ToString();
            Status = Request.QueryString["Status"].ToString();
            Division = Request.QueryString["Division"].ToString();
            TempWages = Request.QueryString["Wages"].ToString();
            WagesType = TempWages.Replace("_", "&");
            //WagesType = Request.QueryString["Wages"].ToString();
            TokenNo = Request.QueryString["TokenNo"].ToString();
            FromDate = Request.QueryString["FromDate"].ToString();
       //     ToDate = Request.QueryString["ToDate"].ToString();
            //       Rpt_Type_Str = Request.QueryString["Rpt_Type_Str"].ToString();
            SessionUserType_1 = SessionUserType;
            OTReport();
        }   
    }
    private void OTReport()
    {
        try
        {

            double Total_Time_get;
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            DataTable dt3 = new DataTable();
            DataTable mLocalDS = new DataTable();

            string dat = ToDate;
            date2 = Convert.ToDateTime(dat);





            int count = 0;
            DateTime Date1 = Convert.ToDateTime(FromDate);

            int daycount = (int)((Date2 - Date1).TotalDays);
            int daysAdded = daycount + 1;



            SSQL = "select * from LogTime_Days LD join Employee_Mst EM on LD.LocCode=EM.LocCode and LD.MachineID=EM.MachineID";
            SSQL = SSQL + " where LD.CompCode='" + SessionCcode + "' And LD.LocCode='" + SessionLcode + "'";
            SSQL = SSQL + " And EM.CompCode='" + SessionCcode + "' And EM.LocCode='" + SessionLcode + "'";
            if (TokenNo != "")
            {
                SSQL = SSQL + " And em.MachineID='" + TokenNo + "'";
            }
            if (TempWages != "")
            {
                SSQL = SSQL + " And em.Wages='" + TempWages + "'";

            }
            if (Division != "-Select-")
            {
                SSQL = SSQL + " And em.Division = '" + Division + "'";
            }

            SSQL = SSQL + " And CONVERT(Date, Attn_Date_Str,103) = CONVERT(Date,'" + FromDate + "', 103) ";
            SSQL = SSQL + " And present!='1' and Attn_Status='A' And TimeIN=''";


            dt1 = objdata.RptEmployeeMultipleDetails(SSQL);








            Response.Write("<table>");
            Response.Write("<tr Font-Bold='true' align='center'>");
            Response.Write("<td colspan='14'> <b>");
            Response.Write("<a style=\"font-weight:bold\">PREMIER LIMITED - " + SessionLcode + "</a>");


            Response.Write("</td>");
            Response.Write("</tr>");

            Response.Write("<tr Font-Bold='true' align='center'>");
            Response.Write("<td colspan='14'>");

            Response.Write("<a style=\"font-weight:bold\">Daywise Absent Report </a>");
            Response.Write("</td>");
            Response.Write("</tr>");

            Response.Write("<tr Font-Bold='true' align='center'>");
            Response.Write("<td colspan='14'>");
            Response.Write("<a style=\"font-weight:bold\">Date: " + FromDate + "</a>");
            Response.Write("</td>");
            Response.Write("</tr>");

            Response.Write("</table>");

            string attachment = "attachment;filename=AbsentReport.xls";
            //   Response.ClearContent();
            Response.AddHeader("content-disposition", attachment);
            Response.ContentType = "application/ms-excel";



            Response.Write("<table border=1>");
            Response.Write("<tr align='Center'>");
            Response.Write("<td align='Center'colspan='2' > <b>");
            Response.Write("S.NO");
            Response.Write("</td>");
            Response.Write("<td align='Center' colspan='2'> <b>");
            Response.Write("Employee No");
            Response.Write("</td>");
            Response.Write("<td align='Center' colspan='2'> <b>");
            Response.Write("Name");
            Response.Write("</td>");
            Response.Write("</td>");
            Response.Write("<td align='Center' colspan='2'> <b>");
            Response.Write("Division");
            Response.Write("</td>");
            Response.Write("<td align='Center' colspan='2'> <b>");
            Response.Write("Caterory");
            Response.Write("</td>");
            Response.Write("<td align='Center' colspan='2'> <b>");
            Response.Write("Sub-Category");
            Response.Write("</td>");
            Response.Write("</td>");
            Response.Write("<td align='Center' colspan='2'> <b>");
            Response.Write("Status");
            Response.Write("</td>");
            Response.Write("</tr>");

            //  int count = 0;
            for (int i = 0; i < dt1.Rows.Count; i++)
            {
                count++;
                Response.Write("<tr align='Center'>");

                Response.Write("<td align='Center'colspan='2'>" + count + "</td>");
                Response.Write("<td align='Center' colspan = '2'>" + dt1.Rows[i]["ExistingCode"].ToString() + "</td>");
                Response.Write("<td align='Center' colspan='2'>" + dt1.Rows[i]["FirstName"].ToString() + "</td>");
                Response.Write("<td align='Center' colspan='2'>" + dt1.Rows[i]["Division"].ToString() + "</td>");
                Response.Write("<td align='Center' colspan='2'>" + dt1.Rows[i]["Wages"].ToString() + "</td>");
                Response.Write("<td align='Center' colspan='2'>" + dt1.Rows[i]["SubSection_Name"].ToString() + "</td>");
                Response.Write("<td align='Center' colspan='2'>" + dt1.Rows[i]["Attn_Status"].ToString() + "</td>");




                Response.Write("</tr>");


            }


            grid.HeaderStyle.Font.Bold = true;
            System.IO.StringWriter stw = new System.IO.StringWriter();
            HtmlTextWriter htextw = new HtmlTextWriter(stw);
            grid.RenderControl(htextw);

            Response.Write(stw.ToString());
            Response.End();
            Response.Clear();
        }
        catch (Exception ex)
        { 
        }
    }
}