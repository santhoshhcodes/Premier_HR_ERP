using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Data.SqlClient;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using CrystalDecisions.Web;
using Altius.BusinessAccessLayer.BALDataAccess;
using System.Globalization;

public partial class HR_Reports_HR_ReportDisplay : System.Web.UI.Page
{
    String constr = ConfigurationManager.AppSettings["ConnectionString"];
    ReportDocument rd = new ReportDocument();
    BALDataAccess objdata = new BALDataAccess();
    SqlConnection con;
    string SessionCcode;
    string SessionLcode;
    string SessionAdmin;
    string SessionUserType;
    string fromdate;
    string Todate;
    string RptName = "";
    string SSQL = "";
    int intK;
    string Date_Value_Str;
    bool Errflag = false;
    DataTable dt1 = new DataTable();
    DateTime date1 = new DateTime();
    DateTime Date2 = new DateTime();
    DataTable AutoDTable = new DataTable();
    System.Web.UI.WebControls.DataGrid grid =
                            new System.Web.UI.WebControls.DataGrid();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            Response.Redirect("../Default.aspx");
            Response.Write("Your session expired");
        }
        SqlConnection con = new SqlConnection(constr);

        SessionAdmin = Session["Isadmin"].ToString();
        string ss = Session["UserId"].ToString();
        SessionCcode = Session["Ccode"].ToString();
        SessionLcode = Session["Lcode"].ToString();
        SessionUserType = Session["Isadmin"].ToString();
        RptName = Request.QueryString["RptName"].ToString();
        if (RptName == "LATE IN")
        {
            fromdate = Request.QueryString["FromDate"].ToString();
            Todate = Request.QueryString["ToDate"].ToString();
            Get_Late_IN_Rpt_New(fromdate, Todate);
        }
    }

    private void Get_Late_IN_Rpt_New(string fromdate, string Todate)
    {
        try
        {

            AutoDTable.Columns.Add("SNo");
            AutoDTable.Columns.Add("EmpNo");
            AutoDTable.Columns.Add("FirstName");
            AutoDTable.Columns.Add("DeptName");

            //AutoDTable.Columns.Add("Category");
            //AutoDTable.Columns.Add("Source");
            //AutoDTable.Columns.Add("Grade");

            date1 = Convert.ToDateTime(fromdate);
            string dat = Todate;
            Date2 = Convert.ToDateTime(dat);
            string Query_header = "";
            string Query_Pivot = "";

            int daycount = (int)((Date2 - date1).TotalDays);
            int daysAdded = 0;

            while (daycount >= 0)
            {
                DateTime dayy = Convert.ToDateTime(date1.AddDays(daysAdded).ToShortDateString());
                //string day1=string.Format("{MM/dd/yyyy}",date1.AddDays(daysAdded));
                AutoDTable.Columns.Add(Convert.ToString(dayy.ToShortDateString()));

                daycount -= 1;
                daysAdded += 1;
            }
            AutoDTable.Columns.Add("Total Days");

            if (!Errflag)
            {

                SSQL = "";
                SSQL = " Select ExistingCode,FirstName,DeptName";
                SSQL = SSQL + " from Logtime_Days where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                SSQL = SSQL + " and Convert(date,Attn_Date,103)>=Convert(date,'" + fromdate + "',103) and LateIn <> '' and LateIn <> '00:00'";
                SSQL = SSQL + " and Convert(date,Attn_Date,103)<=Convert(date,'" + Todate + "',103) ";
                SSQL = SSQL + "group by ExistingCode,FirstName,DeptName";
                DataTable dt = new DataTable();
                dt = objdata.RptEmployeeMultipleDetails(SSQL);

                intK = 0;

                decimal Present_Count;

                int SNo = 1;

                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    AutoDTable.NewRow();
                    AutoDTable.Rows.Add();
                    AutoDTable.Rows[intK]["SNo"] = SNo;
                    AutoDTable.Rows[intK]["EmpNo"] = dt.Rows[i]["ExistingCode"].ToString();
                    AutoDTable.Rows[intK]["FirstName"] = dt.Rows[i]["FirstName"].ToString();
                    AutoDTable.Rows[intK]["DeptName"] = dt.Rows[i]["DeptName"].ToString();
                    string DOJ_Date_Str = "";

                    int count = 5;
                    decimal count1 = 0;
                    decimal count2 = 0;
                    decimal count3 = 0;


                    DateTime Query_Date_Check = new DateTime();
                    DateTime DOJ_Date_Check_Emp = new DateTime();


                    for (int j = 0; j < daysAdded; j++)
                    {
                        DateTime dayy = Convert.ToDateTime(date1.AddDays(j).ToShortDateString());

                        string Date1 = dayy.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                        Date_Value_Str = dayy.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture);
                        Query_Date_Check = Convert.ToDateTime(Date_Value_Str.ToString());

                        SSQL = "Select TimeIN,TimeOUT,LateIN as Late_Hours";
                        SSQL = SSQL + " from Logtime_Days where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " and Convert(date,Attn_Date,103)=Convert(date,'" + Date1 + "',103) and LateIn <> '' and LateIn <> '00:00'";
                        SSQL = SSQL + " and ExistingCode='" + dt.Rows[i]["ExistingCode"] + "'";
                        dt1 = objdata.RptEmployeeMultipleDetails(SSQL);

                        string TimeIN = "";
                        string TimeOUT = "";
                        string LateIN = "";
                        if (dt1.Rows.Count > 0)
                        {
                            TimeIN = dt1.Rows[0]["TimeIN"].ToString();
                            TimeOUT = dt1.Rows[0]["TimeOUT"].ToString();
                            LateIN = dt1.Rows[0]["Late_Hours"].ToString();

                            AutoDTable.Rows[intK]["" + dayy.ToShortDateString() + ""] = "<span style=text-align:center;><b>" + TimeIN + "|" + TimeOUT + "|" + LateIN + "</b></span>";
                        }
                         
                    }
                    SNo = SNo + 1;

                    SSQL = "Select Count(LateIn) As Total";
                    SSQL = SSQL + " from Logtime_Days where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " and Convert(date,Attn_Date,103)>=Convert(date,'" + fromdate + "',103) and Convert(date,Attn_Date,103)<=Convert(date,'" + Todate + "',103) and LateIn <> '' and LateIn <> '00:00'";
                    SSQL = SSQL + " and ExistingCode='" + dt.Rows[i]["ExistingCode"] + "'";
                    DataTable dt2 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (Convert.ToInt32(dt2.Rows[0]["Total"]) > 15)
                    {

                        AutoDTable.Rows[intK]["Total Days"] = "<span style=text-align:center;color:yellow><b>" + dt2.Rows[0]["Total"].ToString() + "</b></span>";
                    }
                    else
                    {
                        AutoDTable.Rows[intK]["Total Days"] = dt2.Rows[0]["Total"].ToString();
                    }
                    intK = intK + 1;
                }
                if (AutoDTable.Rows.Count > 0)
                {
                    grid.DataSource = AutoDTable;
                    grid.DataBind();
                    string attachment = "attachment;filename=LATE IN REPORT.xls";
                    Response.ClearContent();
                    Response.AddHeader("content-disposition", attachment);
                    Response.ContentType = "application/ms-excel";
                    grid.HeaderStyle.Font.Bold = true;
                    System.IO.StringWriter stw = new System.IO.StringWriter();
                    HtmlTextWriter htextw = new HtmlTextWriter(stw);
                    grid.RenderControl(htextw);
                    Response.Write("<table>");
                    Response.Write("<tr Font-Bold='true' align='center'>");
                    Response.Write("<td colspan='8'>");
                    Response.Write("<a style=\"font-weight:bold\">" + Session["Lcode"].ToString() + "</a>");
                    Response.Write("</td>");
                    Response.Write("</tr>");
                    Response.Write("<tr Font-Bold='true' align='center'>");
                    Response.Write("<td colspan='8'>");
                    Response.Write("<a style=\"font-weight:bold\">LATE IN REPORT - Days - " + fromdate + " - " + Todate + "</a>");
                    Response.Write("</td>");
                    Response.Write("</tr>");
                    Response.Write("</table>");
                    Response.Write(stw.ToString());
                    Response.End();
                    Response.Clear();

                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('No Records Found!!!');", true);
                }
            }
        }
        catch (Exception ex)
        {

        }
    }
    private void Get_Late_IN_Rpt(string fromdate, string Todate)
    {
        SSQL = "";
        SSQL = " Select ExistingCode[Emp No],FirstName[Emp Name],DeptName[Department],Designation,Attn_Date_Str[Date],TimeIN,TimeOUT,isnull(DATEDIFF(MINUTE,0,LateIN),0) as Late_Minutes";
        SSQL = SSQL + " from Logtime_Days where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
        SSQL = SSQL + " and Convert(date,Attn_Date,103)>=Convert(date,'" + fromdate + "',103) and LateIn <> '' and LateIn <> '00:00'";
        SSQL = SSQL + " and Convert(date,Attn_Date,103)<=Convert(date,'" + Todate + "',103) ";
        SSQL = SSQL + " Order by ExistingCode,Convert(Date,Attn_Date_Str,103) ASC";
        DataTable dt = new DataTable();
        dt = objdata.RptEmployeeMultipleDetails(SSQL);
        if (dt.Rows.Count > 0)
        {
            grid.DataSource = dt;
            grid.DataBind();
            string attachment = "attachment;filename=LATE IN REPORT.xls";
            Response.ClearContent();
            Response.AddHeader("content-disposition", attachment);
            Response.ContentType = "application/ms-excel";
            grid.HeaderStyle.Font.Bold = true;
            System.IO.StringWriter stw = new System.IO.StringWriter();
            HtmlTextWriter htextw = new HtmlTextWriter(stw);
            grid.RenderControl(htextw);
            Response.Write("<table>");
            Response.Write("<tr Font-Bold='true' align='center'>");
            Response.Write("<td colspan='8'>");
            Response.Write("<a style=\"font-weight:bold\">" + Session["Lcode"].ToString() + "</a>");
            Response.Write("</td>");
            Response.Write("</tr>");
            Response.Write("<tr Font-Bold='true' align='center'>");
            Response.Write("<td colspan='8'>");
            Response.Write("<a style=\"font-weight:bold\">LATE IN REPORT - Days- " + fromdate + " - " + Todate + "</a>");
            Response.Write("</td>");
            Response.Write("</tr>");
            Response.Write("</table>");
            Response.Write(stw.ToString());
            Response.End();
            Response.Clear();

        }
        else
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('No Records Found!!!');", true);
        }
    }
}