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
using Altius.BusinessAccessLayer.BALDataAccess;
using System.Security.Cryptography;
using System.Collections.Specialized;
using System.Text;
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;
using System.Globalization;

public partial class DayAttendanceShiftAllowance : System.Web.UI.Page
{
    string Shift = "";
    string Date = "";
    string Date2 = "";
    string FromDate;
    string ToDate;
    string TokenNo = "";

    String constr = ConfigurationManager.AppSettings["ConnectionString"];
    SqlConnection con;

    string SessionCompanyName;
    string SessionLocationName;
    string SessionAdmin;
    string SessionCcode;
    string SessionLcode;
    string SessionUserType;
    string AboveHrs;
    string BelowHrs;
    string RptName;
    string Wages;
    string ss = "";
    ReportDocument report = new ReportDocument();
    BALDataAccess objdata = new BALDataAccess();
    //  EmployeeDetailsClass objEmpDetails = new EmployeeDetailsClass();



    string SSQL = "";

    DataSet ds = new DataSet();

    string Division = "";
    DataTable AutoDTable = new DataTable();
    DataTable DataCell = new DataTable();
    DataTable dt = new DataTable();
    DataGrid grid = new DataGrid();


    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Isadmin"] == null)
        {
            Response.Redirect("Default.aspx");
            Response.Write("Your session expired");
        }
        else
        {
            if (!IsPostBack)
            {

                Page.Title = "Spay Module | Report-Day Attendance Day Wise-Between Hours";
                //HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Dashboard"));
                //li.Attributes.Add("class", "droplink active open");
            }
            SessionCcode = Session["Ccode"].ToString();
            SessionLcode = Session["Lcode"].ToString();
            SessionAdmin = Session["Isadmin"].ToString();
            SessionUserType = Session["Isadmin"].ToString();
            RptName = Request.QueryString["RptName"].ToString();

            //RptName = "Shift Allowance";

            if (RptName == "Shift Allowance")
            {
                Date = Request.QueryString["FromDate"].ToString();
                Date2 = Request.QueryString["ToDate"].ToString();
                Wages = Request.QueryString["Wages"].ToString();
                Shift = Request.QueryString["Shift"].ToString();
                Division = Request.QueryString["Division"].ToString();
                shiftAllowance();
            }
            else if (RptName == "LATE IN COUNT")
            {
                Date = Request.QueryString["FromDate"].ToString();
                Date2 = Request.QueryString["ToDate"].ToString();
                Wages = Request.QueryString["Wages"].ToString();
                Shift = Request.QueryString["Shift"].ToString();
                Division = Request.QueryString["Division"].ToString();
                LateinCount();
            }
            else if (RptName == "Right time Incentive")
            {
                FromDate = Request.QueryString["FromDate"].ToString();
                ToDate = Request.QueryString["ToDate"].ToString();
                Wages = Request.QueryString["Wages"].ToString();
                Shift = Request.QueryString["Shift"].ToString();
                Division = Request.QueryString["Division"].ToString();
                BetweenDate_Right_Incentive_Report_New();
            }

            else if (RptName == "LOP Days")
            {
                FromDate = Request.QueryString["FromDate"].ToString();
                ToDate = Request.QueryString["ToDate"].ToString();
                Wages = Request.QueryString["Wages"].ToString();
                Shift = Request.QueryString["Shift"].ToString();
                Division = Request.QueryString["Division"].ToString();
                LOPDaysReport();
            }
            else if (RptName == "OT Report DAY WISE")
            {
                FromDate = Request.QueryString["FromDate"].ToString();
                ToDate = Request.QueryString["ToDate"].ToString();
                Wages = Request.QueryString["Wages"].ToString();
                Shift = Request.QueryString["Shift"].ToString();
                Division = Request.QueryString["Division"].ToString();
                TokenNo = Request.QueryString["TokenNo"].ToString();
                OT_Report_DAY_WISE();
            }
        }
    }
    private void shiftAllowance()
    {
        try
        {
            AutoDTable.Columns.Add("EmpNo");
            AutoDTable.Columns.Add("EmpName");
            AutoDTable.Columns.Add("Unit");
            AutoDTable.Columns.Add("WorkLoad");
            AutoDTable.Columns.Add("Category");
            AutoDTable.Columns.Add("Allowance");
            AutoDTable.Columns.Add("Shift");

            //SSQL = " Select EM.ExistingCode,EM.FirstName[Name],EM.Wages,isnull(Sum(LD.Present),0) as Allowance,LD.Shift from LogTime_Days LD inner join Employee_Mst EM on EM.CompCode=LD.CompCode and EM.LocCode=LD.LocCode";
            //SSQL += " And EM.ExistingCode=LD.ExistingCode where CONVERT(Date,Attn_Date_Str,103)>=CONVERT(Date,'" + Date + "',103) And CONVERT(date,Attn_Date_Str,103)<=CONVERT(Date,'" + Date2 + "',103)";

            SSQL = " Select ExistingCode[EMP.CODE],Name[NAME],DeptName[DEPT],Unit[UNIT],Category[CATEGORY],";
            SSQL = SSQL + " isnull([SHIFT2],'0')[TOTAL 2ND SHIFT DAYS],isnull([SHIFT3],'0')[TOTAL 3RD SHIFT DAYS] From (";

            SSQL = SSQL + " Select EM.ExistingCode,EM.FirstName[Name],EM.DeptName,EM.Division[Unit],EM.Wages[Category],";
            SSQL = SSQL + " Isnull(Sum(LD.Present),0)[Allowance],LD.Shift From LogTime_Days LD  ";
            SSQL = SSQL + " Inner join Employee_Mst EM on EM.CompCode=LD.CompCode and EM.LocCode=LD.LocCode And EM.ExistingCode=LD.ExistingCode ";
            SSQL = SSQL + " Where LD.CompCode='" + SessionCcode + "' and LD.LocCode='" + SessionLcode + "' and Present!='0.0' ";
            SSQL = SSQL + " And Shift IN ('SHIFT2','SHIFT3') and LD.LateIN in('','00:00') ";
            SSQL = SSQL + " And CONVERT(Date,Attn_Date_Str,103)>=CONVERT(Date,'" + Date + "',103) ";
            SSQL = SSQL + " And CONVERT(date,Attn_Date_Str,103)<=CONVERT(Date,'" + Date2 + "',103) ";

            if (Wages != "-Select-")
            {
                SSQL = SSQL + " And EM.Wages='" + Wages + "'";
            }

            if (Division != "-Select-")
            {
                SSQL = SSQL + " And EM.Division='" + Division + "'";
            }

            SSQL = SSQL + " Group by EM.ExistingCode,EM.FirstName,EM.DeptName,EM.Division,EM.Wages,LD.Shift ) as A ";

            SSQL = SSQL + " pivot (max(Allowance) for Shift in ([SHIFT2],[SHIFT3])) as AvgIncomePerDay Order by ExistingCode ";

            dt = objdata.RptEmployeeMultipleDetails(SSQL);

            if (dt.Rows.Count > 0)
            {

                grid.DataSource = dt;
                grid.DataBind();
                string attachment = "attachment;filename=Shift_Allowance_Report_" + DateTime.Now.ToString("mmss") + ".xls";
                Response.ClearContent();
                Response.AddHeader("content-disposition", attachment);
                Response.ContentType = "application/ms-excel";
                grid.HeaderStyle.Font.Bold = true;
                System.IO.StringWriter stw = new System.IO.StringWriter();
                HtmlTextWriter htextw = new HtmlTextWriter(stw);
                grid.RenderControl(htextw);
                Response.Write("<table>");
                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='10'>");
                Response.Write("<a style=\"font-weight:bold\">PREMIER LIMITED</a>");
                Response.Write("--");
                Response.Write("<a style=\"font-weight:bold\">" + Session["Lcode"].ToString() + "</a>");
                Response.Write("</td>");
                Response.Write("</tr>");
                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='10'>");
                Response.Write("<a style=\"font-weight:bold\">SHIFT ALLOWANCE REPORT</a>");
                Response.Write("</td>");
                Response.Write("</tr>");

                if (Wages != "-Select-")
                {
                    Response.Write("<tr Font-Bold='true' align='center'>");
                    Response.Write("<td colspan='10'>");
                    Response.Write("<a style=\"font-weight:bold\">CATEGORY : " + Wages + "</a>");
                    Response.Write("</td>");
                    Response.Write("</tr>");
                }

                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='5'>");
                Response.Write("<a style=\"font-weight:bold\">From Date : " + Date + "</a>");
                Response.Write("</td>");
                Response.Write("<td colspan='5'>");
                Response.Write("<a style=\"font-weight:bold\">To Date : " + Date2 + "</a>");
                Response.Write("</td>");
                Response.Write("</tr>");

                Response.Write("</table>");
                Response.Write(stw.ToString());
                Response.End();
                Response.Clear();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('NO Records Found');", true);
            }
        }
        catch (Exception ex)
        {

        }
    }

    private void LateinCount()
    {

        SSQL = " Select EM.ExistingCode,EM.FirstName[Name],EM.Wages,count(LD.LateIN) as Total from LogTime_Days LD inner join Employee_Mst EM on EM.CompCode=LD.CompCode and EM.LocCode=LD.LocCode";
        SSQL += " And EM.ExistingCode=LD.ExistingCode where CONVERT(Date,Attn_Date_Str,103)>CONVERT(Date,'" + Date + "',103) And CONVERT(date,Attn_Date_Str,103)<=CONVERT(Date,'" + Date2 + "',103)";
        SSQL += " And (LD.LateIN !='00:00' or LD.LateIN !='' or LateIN is null) and Present!='0.0'";
        if (Shift != "ALL")
        {
            SSQL += " AND Shift='" + Shift + "'";
        }
        if (Division != "-Select-")
        {
            SSQL += " And EM.Division='" + Division + "'";
        }
        if (Wages != "-Select-")
        {
            SSQL += " And EM.Wages='" + Wages + "'";
        }
        SSQL += " Group by EM.ExistingCode,EM.FirstName,EM.Wages,LD.LateIN Having COUNT(LD.LateIN)>5 ";
        dt = objdata.RptEmployeeMultipleDetails(SSQL);
        if (dt.Rows.Count != 0)
        {
            grid.DataSource = dt;
            grid.DataBind();
            string attachment = "attachment;filename=LATE COUNT.xls";
            Response.ClearContent();
            Response.AddHeader("content-disposition", attachment);
            Response.ContentType = "application/ms-excel";
            grid.HeaderStyle.Font.Bold = true;
            System.IO.StringWriter stw = new System.IO.StringWriter();
            HtmlTextWriter htextw = new HtmlTextWriter(stw);
            grid.RenderControl(htextw);
            Response.Write("<table>");
            Response.Write("<tr Font-Bold='true' align='center'>");
            Response.Write("<td colspan='10'>");
            Response.Write("<a style=\"font-weight:bold\">PREMIER LIMITED</a>");
            Response.Write("--");
            Response.Write("<a style=\"font-weight:bold\">" + Session["Lcode"].ToString() + "</a>");
            Response.Write("</td>");
            Response.Write("</tr>");
            Response.Write("<tr Font-Bold='true' align='center'>");
            Response.Write("<td colspan='10'>");
            Response.Write("<a style=\"font-weight:bold\">LATE COUNT REPORT -" + Session["Lcode"].ToString() + "-" + Date + "-" + Date2 + "</a>");
            Response.Write("</td>");
            Response.Write("</tr>");
            //Response.Write("<tr Font-Bold='true' align='center'>");
            //Response.Write("<td colspan='10'>");
            //if (Wages != "-Select-")
            //{
            //    Response.Write("<a style=\"font-weight:bold\">EMPLOYEE TYPE - ALL</a>");
            //}
            //else
            //{
            //    Response.Write("<a style=\"font-weight:bold\">EMPLOYEE TYPE -" + Wages + "</a>");
            //}
            ////Response.Write("&nbsp;&nbsp;&nbsp;");
            ////Response.Write("<a style=\"font-weight:bold\"> TO -" + ToDate + "</a>");
            //Response.Write("</td>");
            //Response.Write("</tr>");
            Response.Write("</table>");
            Response.Write(stw.ToString());
            Response.End();
            Response.Clear();
        }
        else
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('NO Records Found');", true);
        }

    }

    private void RighttimeIncentive()
    {
        AutoDTable.Columns.Add("EmpNo");
        AutoDTable.Columns.Add("EmpName");
        AutoDTable.Columns.Add("Wages");
        AutoDTable.Columns.Add("Shift");
        AutoDTable.Columns.Add("Total");
        AutoDTable.Columns.Add("Amount");
        AutoDTable.Columns.Add("TotalAmount");

        SSQL = " Select EM.ExistingCode,EM.FirstName[Name],EM.Wages,isnull(Sum(LD.Present),0) as Allowance,LD.Shift from LogTime_Days LD ";
        SSQL = SSQL + " Inner join Employee_Mst EM on EM.CompCode=LD.CompCode and EM.LocCode=LD.LocCode And EM.ExistingCode=LD.ExistingCode ";
        SSQL = SSQL + " Where LD.CompCode='" + SessionCcode + "' and LD.LocCode='" + SessionLcode + "' and ";
        SSQL = SSQL + " CONVERT(Date,Attn_Date_Str,103)>CONVERT(Date,'" + Date + "',103) And ";
        SSQL = SSQL + " CONVERT(date,Attn_Date_Str,103)<=CONVERT(Date,'" + Date2 + "',103) And ";
        SSQL = SSQL + " (LD.LateIN ='00:00' or LD.LateIN ='' or LateIN is null) and Present!='0.0'";

        if (Shift != "ALL")
        {
            SSQL += " AND Shift='" + Shift + "'";
        }
        if (Division != "-Select-")
        {
            SSQL += " And EM.Division='" + Division + "'";
        }
        if (Wages != "-Select-")
        {
            SSQL += " And EM.Wages='" + Wages + "'";
        }
        SSQL += " Group by EM.ExistingCode,EM.FirstName,EM.Wages,LD.Shift";
        dt = objdata.RptEmployeeMultipleDetails(SSQL);
        if (dt.Rows.Count > 0)
        {
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                decimal Total = 0;
                decimal amt = 0;
                AutoDTable.NewRow();
                AutoDTable.Rows.Add();

                AutoDTable.Rows[i]["EmpNo"] = dt.Rows[i]["ExistingCode"].ToString();
                AutoDTable.Rows[i]["EmpName"] = dt.Rows[i]["Name"].ToString();
                AutoDTable.Rows[i]["Shift"] = dt.Rows[i]["Shift"].ToString();
                AutoDTable.Rows[i]["Wages"] = dt.Rows[i]["Wages"].ToString();
                DataTable DT = new DataTable();
                SSQL = " Select isnull(Amount,0) as Amnt from MstshiftAllowance where Ccode='" + SessionCcode + "'";
                SSQL += " And Lcode='" + SessionLcode + "' And Wages='" + dt.Rows[i]["Wages"].ToString() + "' And Shift='" + dt.Rows[i]["Shift"].ToString() + "'";
                DT = objdata.RptEmployeeMultipleDetails(SSQL);
                if (DT.Rows.Count > 0)
                {
                    amt = Convert.ToDecimal(DT.Rows[0]["Amnt"].ToString());
                }
                else
                {
                    amt = 0;
                }

                AutoDTable.Rows[i]["Total"] = dt.Rows[i]["Allowance"].ToString();
                AutoDTable.Rows[i]["Amount"] = amt;
                Total = Convert.ToDecimal(dt.Rows[i]["Allowance"].ToString()) * amt;
                AutoDTable.Rows[i]["TotalAmount"] = Total;
            }
        }

        if (AutoDTable.Rows.Count != 0)
        {
            grid.DataSource = AutoDTable;
            grid.DataBind();
            string attachment = "attachment;filename=RIGHT TIME INCENTIVE.xls";
            Response.ClearContent();
            Response.AddHeader("content-disposition", attachment);
            Response.ContentType = "application/ms-excel";
            grid.HeaderStyle.Font.Bold = true;
            System.IO.StringWriter stw = new System.IO.StringWriter();
            HtmlTextWriter htextw = new HtmlTextWriter(stw);
            grid.RenderControl(htextw);
            Response.Write("<table>");
            Response.Write("<tr Font-Bold='true' align='center'>");
            Response.Write("<td colspan='10'>");
            Response.Write("<a style=\"font-weight:bold\">PREMIER LIMITED</a>");
            Response.Write("--");
            Response.Write("<a style=\"font-weight:bold\">" + Session["Lcode"].ToString() + "</a>");
            Response.Write("</td>");
            Response.Write("</tr>");
            Response.Write("<tr Font-Bold='true' align='center'>");
            Response.Write("<td colspan='10'>");
            Response.Write("<a style=\"font-weight:bold\">RIGHT TIME INCENTIVE REPORT -" + Session["Lcode"].ToString() + "-" + Date + "-" + Date2 + "</a>");
            Response.Write("</td>");
            Response.Write("</tr>");
            //Response.Write("<tr Font-Bold='true' align='center'>");
            //Response.Write("<td colspan='10'>");
            //if (Wages != "-Select-")
            //{
            //    Response.Write("<a style=\"font-weight:bold\">EMPLOYEE TYPE - ALL</a>");
            //}
            //else
            //{
            //    Response.Write("<a style=\"font-weight:bold\">EMPLOYEE TYPE -" + Wages + "</a>");
            //}
            ////Response.Write("&nbsp;&nbsp;&nbsp;");
            ////Response.Write("<a style=\"font-weight:bold\"> TO -" + ToDate + "</a>");
            //Response.Write("</td>");
            //Response.Write("</tr>");
            Response.Write("</table>");
            Response.Write(stw.ToString());
            Response.End();
            Response.Clear();
        }
        else
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('NO Records Found');", true);
        }

    }

    private void BetweenDate_Right_Incentive_Report_New()
    {
        try
        {
            string query = "";
            DataTable DT_SH = new DataTable();
            DataTable DT_Comm = new DataTable();
            DataTable DT_Comms = new DataTable();
            DataTable DT_LType = new DataTable();
            DataTable PM_Check = new DataTable();
            string[] FromDate_Split;
            string Month_Str = "";
            string Year_Str = "";
            TimeSpan ts = new TimeSpan();


            string Query_header = "";
            string Query_Pivot = "";

            Query_header = " isnull([1],'') as [1],isnull([2],'') as [2],isnull([3],'') as [3],isnull([4],'') as [4],isnull([5],'') as [5],";
            Query_header = Query_header + " isnull([6],'') as [6],isnull([7],'') as [7],isnull([8],'') as [8],isnull([9],'') as [9],";
            Query_header = Query_header + " isnull([10],'') as [10],isnull([11],'') as [11],isnull([12],'') as [12],isnull([13],'') as [13],";
            Query_header = Query_header + " isnull([14],'') as [14],isnull([15],'') as [15],isnull([16],'') as [16],isnull([17],'') as [17],";
            Query_header = Query_header + " isnull([18],'') as [18],isnull([19],'') as [19],isnull([20],'') as [20],isnull([21],'') as [21],";
            Query_header = Query_header + " isnull([22],'') as [22],isnull([23],'') as [23],isnull([24],'') as [24],isnull([25],'') as [25],";
            Query_header = Query_header + " isnull([26],'') as [26],isnull([27],'') as [27],isnull([28],'') as [28],isnull([29],'') as [29],";
            Query_header = Query_header + " isnull([30],'') as [30],isnull([31],'') as [31] ";

            Query_Pivot = "[1],[2],[3],[4],[5],[6],[7],[8],[9],[10],[11],[12],[13],[14],[15],[16],[17],[18],[19],[20],[21],[22],[23],[24],[25],[26],[27],";
            Query_Pivot = Query_Pivot + "[28],[29],[30],[31] ";

            query = "Select Distinct ShortName from HR_Leavetype where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' Order by ShortName";
            DT_LType = objdata.RptEmployeeMultipleDetails(query);


            string attachment = "attachment;filename=Right_Time_Incentive _Report_" + Convert.ToDateTime(DateTime.Now).ToString("mmss") + ".xls";
            Response.ClearContent();



            Response.AddHeader("content-disposition", attachment);
            Response.ContentType = "application/ms-excel";

            grid.HeaderStyle.Font.Bold = true;
            System.IO.StringWriter stw = new System.IO.StringWriter();
            HtmlTextWriter htextw = new HtmlTextWriter(stw);
            grid.RenderControl(htextw);

            //stw.Write("\r\n\r\n<worksheetoptions xmlns=\"urn:schemas-microsoft-com:office:excel\" >< pagesetup >< layout x: orientation = \"Landscape\" xmlns: x = \"#unknown\" >< pagemargins x: bottom = \"0.5\" x: left = \"0.5\" x: right = \"0.5\" x: top = \"0.5\" ></ pagemargins ></ layout ></ pagesetup >< fittopage />< print x: fitwidth = \"1\" x: fitheight = \"1000\" xmlns: x = \"#unknown\" /></ worksheetoptions > ");

            Response.Write("<table>");
            Response.Write("<tr Font-Bold='true' align='center'>");
            Response.Write("<td colspan='46'>");
            Response.Write("<a style=\"font-weight:bold\">PREMIER LIMITED - " + SessionLcode.ToString() + "</a>");
            Response.Write("</td>");
            Response.Write("</tr>");
            Response.Write("<tr Font-Bold='true' align='center'>");
            Response.Write("<td colspan='46'>");
            Response.Write("<a style=\"font-weight:bold\">Right Time Incentive Report From : " + FromDate + " To : " + ToDate + "</a>");
            Response.Write("</td>");
            Response.Write("</tr>");
            Response.Write("</table>");


            Response.Write("<table style='font-weight:bold;border-style: dotted;'>");
            Response.Write("<tr Font-Bold='true' align='center' style='font-weight:bold;border-style: dotted;background-color: #FFFF99;'>");
            Response.Write("<td rowspan='2' style='border-style: dotted;'>S.No</td>");
            Response.Write("<td rowspan='2' style='border-style: dotted;'>Employee No</td>");
            Response.Write("<td rowspan='2' style='border-style: dotted;'>Name</td>");
            Response.Write("<td rowspan='2' style='border-style: dotted;'>DepartName</td>");

            DateTime Date1 = Convert.ToDateTime(FromDate);
            DateTime Date2 = Convert.ToDateTime(ToDate);
            int daycount = (int)((Date2 - Date1).TotalDays);
            int daysAdded = daycount + 1;

            for (int i = 1; i <= daysAdded; i++)
            {
                string Day_Disp = "";
                if (Convert.ToDecimal(i) > Convert.ToDecimal(10))
                {
                    Day_Disp = "0" + i.ToString();
                }
                else
                {
                    Day_Disp = i.ToString();
                }
                Response.Write("<td rowspan='2'>" + Day_Disp.ToString() + "</td>");
            }

            Response.Write("<td rowspan='2' style='border-style: dotted;'>No of Days</td>");
            //Response.Write("<td rowspan='2' style='border-style: dotted;'>Total (Min)</td>");
            //Response.Write("<td rowspan='2' style='border-style: dotted;'>Avg.Late (Min)</td>");

            //GENERAL
            Response.Write("<td rowspan='2' style='border-style: dotted;font-weight:bold'>");
            Response.Write("<table style='font-weight:bold;border-style: dotted;'><tr>");
            Response.Write("<td colspan='1' style='border-style: dotted;text-align: center'>GENERAL & SHIFT I</td></tr>");
            Response.Write("<tr><td rowspan='2' style='border-style: dotted;'>Up to 7.50 AM(Nos)</td>");
            Response.Write("</tr>");
            Response.Write("</table>");
            Response.Write("</td>");

            //SHIFT 2
            Response.Write("<td rowspan='2' style='border-style: dotted;font-weight:bold'>");
            Response.Write("<table style='font-weight:bold;border-style: dotted;'><tr>");
            Response.Write("<td colspan='1' style='border-style: dotted;text-align: center'>SHIFT II</td></tr>");
            Response.Write("<tr><td rowspan='2' style='border-style: dotted;'>Up to 3.50 PM(Nos)</td>");
            Response.Write("</tr>");
            Response.Write("</table>");
            Response.Write("</td>");

            //SHIFT 3
            Response.Write("<td rowspan='2' style='border-style: dotted;font-weight:bold'>");
            Response.Write("<table style='font-weight:bold;border-style: dotted;'><tr>");
            Response.Write("<td colspan='1' style='border-style: dotted;text-align: center'>SHIFT III</td></tr>");
            Response.Write("<tr><td rowspan='2' style='border-style: dotted;'>Up to 11.50 PM(Nos)</td>");
            Response.Write("</tr>");
            Response.Write("</table>");
            Response.Write("</td>");

            //SHIFT 3
            Response.Write("<td rowspan='2' style='border-style: dotted;font-weight:bold'>");
            Response.Write("<table style='font-weight:bold;border-style: dotted;'><tr>");
            Response.Write("<td colspan='1' style='border-style: dotted;text-align: center'>8-8 SHIFT</td></tr>");
            Response.Write("<tr><td rowspan='2' style='border-style: dotted;'>Up to 7.50 PM(Nos)</td>");
            Response.Write("</tr>");
            Response.Write("</table>");
            Response.Write("</td>");

            Response.Write("</tr>");
            Response.Write("</table>");

            SSQL = " Select Distinct A.ExistingCode,A.FirstName,B.DOJ,B.DeptName[Wages] from LogTime_Days A ";
            SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode and B.LocCode=A.LocCode ";
            SSQL = SSQL + " Inner Join MstShiftAllowance C on A.LocCode=C.Lcode And A.CompCode=C.Ccode And A.Shift=C.Shift";
            SSQL = SSQL + " Where A.Present > 0 and A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' and (LateIN ='00:00' or LateIN ='') And A.Shift!='No Shift' ";
            SSQL = SSQL + " And CONVERT(Date, A.Attn_Date,103) >= CONVERT(Date, '" + FromDate + "', 103)";
            SSQL = SSQL + " And CONVERT(Date, A.Attn_Date,103) <= CONVERT(Date, '" + ToDate + "', 103)";
            SSQL = SSQL + " And Convert(time,A.TimeIN,103)>=Convert(time,C.FromTime,103)";
            SSQL = SSQL + " And Convert(time,A.TimeIN,103)<=Convert(time,C.ToTime,103) And C.AllowanceType='RIGHT TIME INCENTIVE'";
            if (Wages != "-Select-")
            {
                SSQL = SSQL + " And A.Wages='" + Wages + "' ";
            }
            if (TokenNo != "")
            {
                SSQL = SSQL + " And A.ExistingCode='" + TokenNo + "' ";
            }
            SSQL = SSQL + " Order by A.ExistingCode Asc";

            DT_SH = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT_SH.Rows.Count != 0)
            {
                Response.Write("<table style='border-style: dotted;'>");

                for (int i = 0; i < DT_SH.Rows.Count; i++)
                {
                    //if (DT_SH.Rows[i]["ExistingCode"].ToString() == "11000141")
                    //{

                    //}

                    Response.Write("<tr style='font-weight:bold;border-style: dotted;'>");
                    Response.Write("<td>" + (Convert.ToDecimal(i) + Convert.ToDecimal(1)).ToString() + "</td>");
                    Response.Write("<td>" + DT_SH.Rows[i]["ExistingCode"].ToString() + "</td>");
                    Response.Write("<td>" + DT_SH.Rows[i]["FirstName"].ToString() + "</td>");
                    Response.Write("<td>" + DT_SH.Rows[i]["Wages"].ToString() + "</td>");

                    SSQL = " Select c,ShiftDay," + Query_header + " From ( ";
                    SSQL = SSQL + " Select 3[c],'IN'[ShiftDay],DATENAME(dd, Attn_Date)[Day_V],LD.TimeIN [Presents]";
                    SSQL = SSQL + " From LogTime_Days LD  Inner Join MstShiftAllowance SH On LD.CompCode=SH.Ccode And LD.LocCode=SH.Lcode And LD.Shift=SH.Shift";
                    SSQL = SSQL + " Where LD.LocCode='" + SessionLcode + "' And LD.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and (LateIN='00:00' or LateIN='') And LD.Shift!='No Shift'";
                    SSQL = SSQL + " And CONVERT(Date, LD.Attn_Date,103) >= CONVERT(Date, '" + FromDate + "', 103)";
                    SSQL = SSQL + " And CONVERT(Date, LD.Attn_Date,103) <= CONVERT(Date, '" + ToDate + "', 103)";
                    SSQL = SSQL + " And LD.Present > 0 ";
                    SSQL = SSQL + " And SH.AllowanceType='RIGHT TIME INCENTIVE'";
                    SSQL = SSQL + " And Convert(time,LD.TimeIN,103)<=Convert(time,SH.ToTime,103)";

                    SSQL = SSQL + " ) as CV Pivot(max(Presents) for Day_V in (" + Query_Pivot + ")) as AvgIncomePerDay order by c asc";

                    DT_Comm = objdata.RptEmployeeMultipleDetails(SSQL);

                    for (int k = 0; k < DT_Comm.Rows.Count; k++)
                    {
                        decimal Late_Come_Count = 0, Sub_Late_Come_Count = 0, GSRight_Time_Count = 0, SII_Right_Time_Count = 0, SIII_Right_Time_Count = 0, SIV_Right_Time_Count = 0;

                        for (int L = 1; L <= daysAdded; L++)
                        {
                            string Display_Value = "";
                            DateTime timeValue = new DateTime();
                            DateTime dayy = Convert.ToDateTime(Date1.AddDays(L - 1).ToShortDateString());
                            string Date = dayy.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

                            if (DT_Comm.Rows[k][L.ToString()].ToString() != "")
                            {
                                timeValue = Convert.ToDateTime(DT_Comm.Rows[k][L.ToString()].ToString());
                                ts = timeValue.TimeOfDay;
                                Display_Value = timeValue.ToString("HH:mm").ToString();
                            }
                            else
                            {
                                Display_Value = "";
                            }

                            decimal Late_Hr;
                            decimal Shift_Hr;
                            decimal StartShift_Hr;

                            if (Display_Value != "")
                            {

                                SSQL = "Select LD.Shift,SH.FromTime,SH.ToTime,LD.TimeIN from LogTime_Days LD INNER JOIN MstshiftAllowance SH On";
                                SSQL += " LD.CompCode=LD.CompCode And LD.LocCode=SH.Lcode And LD.Shift=SH.Shift";
                                SSQL += " Where ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and CONVERT(Date,LD.Attn_Date_Str,103)=CONVERT(date,'" + Date + "',103)";
                                SSQL += " And SH.AllowanceType='RIGHT TIME INCENTIVE'";
                                DT_Comms = objdata.RptEmployeeMultipleDetails(SSQL);

                                Late_Hr = Convert.ToDecimal(Display_Value.Replace(':', '.'));
                                StartShift_Hr = Convert.ToDecimal(DT_Comms.Rows[0]["FromTime"].ToString().Replace(':', '.'));
                                Shift_Hr = Convert.ToDecimal(DT_Comms.Rows[0]["ToTime"].ToString().Replace(':', '.'));
                                if (Late_Hr >= StartShift_Hr && Late_Hr <= Shift_Hr)
                                {
                                    Late_Come_Count = Late_Come_Count + 1;

                                    if (DT_Comms.Rows[0]["Shift"].ToString() == "GENERAL" || DT_Comms.Rows[0]["Shift"].ToString() == "SHIFT1")
                                    {
                                        GSRight_Time_Count = GSRight_Time_Count + 1;
                                    }
                                    else if (DT_Comms.Rows[0]["Shift"].ToString() == "SHIFT2")
                                    {
                                        SII_Right_Time_Count = SII_Right_Time_Count + 1;
                                    }
                                    else if (DT_Comms.Rows[0]["Shift"].ToString() == "SHIFT3")
                                    {
                                        SIII_Right_Time_Count = SIII_Right_Time_Count + 1;
                                    }
                                    else if (DT_Comms.Rows[0]["Shift"].ToString() == "SHIFT4")
                                    {
                                        SIV_Right_Time_Count = SIV_Right_Time_Count + 1;
                                    }

                                    Response.Write("<td align='center'>" + Display_Value + "</td>");
                                }
                                else
                                {
                                    Response.Write("<td></td>");
                                }

                            }
                            else
                            {
                                Response.Write("<td align='center'>" + Display_Value + "</td>");
                            }

                        }


                        Response.Write("<td align='center'>" + Late_Come_Count + "</td>");

                        //GENERAL & SHIFT 1
                        Response.Write("<td align='center'>" + GSRight_Time_Count + "</td>");
                        //SHIFT 2
                        Response.Write("<td align='center'>" + SII_Right_Time_Count + "</td>");
                        //SHIFT 3
                        Response.Write("<td align='center'>" + SIII_Right_Time_Count + "</td>");
                        //SHIFT 4
                        Response.Write("<td align='center'>" + SIV_Right_Time_Count + "</td>");

                        Response.Write("</tr>");
                    }
                }

                Response.Write("</table>");

                Response.End();
                Response.Clear();
            }
        }
        catch (Exception ex)
        {
            //txtReport_Err.Text = ex.Message.ToString();
        }

    }

    private void LOPDaysReport_OLD_29_09_2025()
    {
        try
        {
            SSQL = " Select ExistingCode[Emp ID],FromDate[Start Date],ToDate[End Date],'1000' [Absence Type],StartTime[Start Time],";
            SSQL += " EndTime[End Time] From( ";

            SSQL += " Select EM.ExistingCode,LL.FromDate,LL.ToDate,SM.StartTime,";
            SSQL += " Case when Cast(LL.TotalDays as decimal(18,2))>=1 then SM.EndTime";
            SSQL += " when Cast(LL.TotalDays as decimal(18,2))=0.5 then format(DATEADD(Hour,4,SM.StartTime),'HH:mm') End EndTime ";
            SSQL += " From Leave_Register_Mst LL ";
            SSQL += " Inner Join Employee_Mst EM On LL.CompCode=EM.Compcode And LL.LocCode=EM.LocCode And LL.ExistingCode=EM.ExistingCode";
            SSQL += " Inner Join Shift_Mst SM On EM.CompCode=Sm.CompCode And EM.LocCode=SM.LocCode";
            SSQL += " Where LL.CompCode='" + SessionCcode + "' And LL.LocCode='" + SessionLcode + "' And EM.Compcode='" + SessionCcode + "' ";
            SSQL += " And (EM.CatName='STAFF' Or EM.CatName='SUB-STAFF') And SM.ShiftDesc='GENERAL' And EM.LocCode='" + SessionLcode + "' ";
            SSQL += " And (EM.IsActive='Yes' or CONVERT(DATETIME,EM.DOR,103)>= CONVERT(DATETIME,'" + FromDate + "',103)) ";
            SSQL += " And LL.LOP='LOP' And LL.LeaveStatus='3' And CONVERT(Date,LL.From_Date_Dt,103)>=";
            SSQL += " CASE when Convert(Date,EM.DOJ,103) >= Convert(Date,'" + FromDate + "',103) ";
            SSQL += " Then Convert(Date, EM.DOJ,103) else Convert(Date, '" + FromDate + "', 103) end ";
            SSQL += " And CONVERT(Date,LL.To_Date_Dt,103)<=Convert(Date,'" + ToDate + "',103)";


            SSQL += " UNION ALL ";

            SSQL += " Select EM.ExistingCode,LD.Attn_Date_Str[FromDate],LD.Attn_Date_Str[ToDate],SM.StartTime,";
            SSQL += " Case when LD.Present='0.0' then SM.EndTime When LD.Present='0.5' then format(DATEADD(Hour,4,SM.StartTime),'HH:mm') End EndTime ";
            SSQL += " From LogTime_Days LD ";
            SSQL += " Inner Join Employee_Mst EM On  LD.CompCode=EM.Compcode And LD.LocCode=EM.LocCode And LD.ExistingCode=EM.ExistingCode";
            SSQL += " Inner Join Shift_Mst SM On EM.CompCode=Sm.CompCode And EM.LocCode=SM.LocCode";
            SSQL += " Where LD.CompCode='" + SessionCcode + "' And LD.LocCode='" + SessionLcode + "' And EM.Compcode='" + SessionCcode + "' ";
            SSQL += " And EM.LocCode='" + SessionLcode + "' And (EM.CatName='STAFF' Or EM.CatName='SUB-STAFF') And SM.ShiftDesc='GENERAL'";

            SSQL += " And (EM.IsActive='Yes' or CONVERT(DATETIME,EM.DOR,103)>= CONVERT(DATETIME,'" + FromDate + "',103)) ";

            SSQL += " And CONVERT(Date,LD.Attn_Date_Str,103)>=";
            SSQL += " CASE when Convert(Date,EM.DOJ,103) >= Convert(Date,'" + FromDate + "',103) ";
            SSQL += " Then Convert(Date, EM.DOJ,103) else Convert(Date, '" + FromDate + "', 103) end ";

            SSQL += " And CONVERT(Date,LD.Attn_Date_Str,103)<= ";
            SSQL += " CASE When isnull(EM.DOR,'')='' then Convert(Date, '" + ToDate + "', 103) ";
            SSQL += " else CASE when Convert(Date,EM.DOR,103) <= Convert(Date,'" + ToDate + "',103) ";
            SSQL += " Then Convert(Date, EM.DOR,103) else Convert(Date, '" + ToDate + "', 103) end end ";

            SSQL += " And LD.Attn_Status Like '%A%')A ";
            //SSQL += " Where A.ExistingCode='11000614'";
            SSQL += " Order by ExistingCode,convert(Date,FromDate,103) Asc";

            dt = objdata.RptEmployeeMultipleDetails(SSQL);

            if (dt.Rows.Count != 0)
            {
                grid.DataSource = dt;
                grid.DataBind();
                string attachment = "attachment;filename=Payroll_Attendance_Staff_" + DateTime.Now.ToString("mmss") + ".xls";
                Response.ClearContent();
                Response.AddHeader("content-disposition", attachment);
                Response.ContentType = "application/ms-excel";
                grid.HeaderStyle.Font.Bold = true;
                System.IO.StringWriter stw = new System.IO.StringWriter();
                HtmlTextWriter htextw = new HtmlTextWriter(stw);
                grid.RenderControl(htextw);
                Response.Write("<table>");
                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='6'>");
                Response.Write("<a style=\"font-weight:bold\">PREMIER LIMITED</a>");
                Response.Write("--");
                Response.Write("<a style=\"font-weight:bold\">" + Session["Lcode"].ToString() + "</a>");
                Response.Write("</td>");
                Response.Write("</tr>");
                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='6'>");
                Response.Write("<a style=\"font-weight:bold\">PAYROLL ATTENDANCE STAFF -" + Session["Lcode"].ToString() + "-" + FromDate + "-" + ToDate + "</a>");
                Response.Write("</td>");
                Response.Write("</tr>");
                Response.Write("</table>");
                Response.Write(stw.ToString());
                Response.End();
                Response.Clear();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('NO Records Found');", true);
            }
        }
        catch (Exception ex)
        {

        }
    }

    private void LOPDaysReport()
    {
        try
        {
            //string Salary_From_Date = FromDate.Replace('/', '.').ToString();
            //string Salary_To_Date = ToDate.Replace('/', '.').ToString();
            string Salary_From_Date = FromDate.ToString();
            string Salary_To_Date = ToDate.ToString();

            string loc_Short_Name = "";
            //Get Unit Code
            DataTable DT_Unit = new DataTable();
            SSQL = "Select Loc_Short from LocationMst where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
            DT_Unit = objdata.RptEmployeeMultipleDetails(SSQL);
            if (DT_Unit.Rows.Count != 0)
            {
                loc_Short_Name = DT_Unit.Rows[0]["Loc_Short"].ToString();
            }

            SSQL = " Select Unit,ExistingCode[Emp ID],FromDate[Start Date],ToDate[End Date],'1000' [Absence Type],StartTime[Start Time],";
            SSQL += " EndTime[End Time],Salary_From_Date,Salary_To_Date,'Pending' as Status,Catergory From( ";

            SSQL += " Select '" + loc_Short_Name + "' as Unit,EM.Wages as Catergory,'" + Salary_From_Date + "' as Salary_From_Date,'" + Salary_To_Date + "' as Salary_To_Date, EM.ExistingCode,LL.FromDate,LL.ToDate,SM.StartTime,";
            SSQL += " Case when Cast(LL.TotalDays as decimal(18,2))>=1 then SM.EndTime";
            SSQL += " when Cast(LL.TotalDays as decimal(18,2))=0.5 then format(DATEADD(Hour,4,SM.StartTime),'HH:mm') End EndTime ";
            SSQL += " From Leave_Register_Mst LL ";
            SSQL += " Inner Join Employee_Mst EM On LL.CompCode=EM.Compcode And LL.LocCode=EM.LocCode And LL.ExistingCode=EM.ExistingCode";
            SSQL += " Inner Join Shift_Mst SM On EM.CompCode=Sm.CompCode And EM.LocCode=SM.LocCode";
            SSQL += " Where LL.CompCode='" + SessionCcode + "' And LL.LocCode='" + SessionLcode + "' And EM.Compcode='" + SessionCcode + "' ";
            SSQL += " And (EM.CatName !='Worker') And SM.ShiftDesc='GENERAL' And EM.LocCode='" + SessionLcode + "' ";
            SSQL += " And (EM.IsActive='Yes' or CONVERT(DATETIME,EM.DOR,103)>= CONVERT(DATETIME,'" + FromDate + "',103)) ";
            SSQL += " And LL.LOP='LOP' And LL.LeaveStatus='3' And CONVERT(Date,LL.From_Date_Dt,103)>=";
            SSQL += " CASE when Convert(Date,EM.DOJ,103) >= Convert(Date,'" + FromDate + "',103) ";
            SSQL += " Then Convert(Date, EM.DOJ,103) else Convert(Date, '" + FromDate + "', 103) end ";
            SSQL += " And CONVERT(Date,LL.To_Date_Dt,103)<=Convert(Date,'" + ToDate + "',103)";


            SSQL += " UNION ALL ";

            SSQL += " Select '" + loc_Short_Name + "' as Unit,EM.Wages as Catergory,'" + Salary_From_Date + "' as Salary_From_Date,'" + Salary_To_Date + "' as Salary_To_Date,EM.ExistingCode,LD.Attn_Date_Str[FromDate],LD.Attn_Date_Str[ToDate],SM.StartTime,";
            SSQL += " Case when LD.Present='0.0' then SM.EndTime When LD.Present='0.5' then format(DATEADD(Hour,4,SM.StartTime),'HH:mm') End EndTime ";
            SSQL += " From LogTime_Days LD ";
            SSQL += " Inner Join Employee_Mst EM On  LD.CompCode=EM.Compcode And LD.LocCode=EM.LocCode And LD.ExistingCode=EM.ExistingCode";
            SSQL += " Inner Join Shift_Mst SM On EM.CompCode=Sm.CompCode And EM.LocCode=SM.LocCode";
            SSQL += " Where LD.CompCode='" + SessionCcode + "' And LD.LocCode='" + SessionLcode + "' And EM.Compcode='" + SessionCcode + "' ";
            SSQL += " And EM.LocCode='" + SessionLcode + "' And (EM.CatName !='Worker') And SM.ShiftDesc='GENERAL'";

            SSQL += " And (EM.IsActive='Yes' or CONVERT(DATETIME,EM.DOR,103)>= CONVERT(DATETIME,'" + FromDate + "',103)) ";

            SSQL += " And CONVERT(Date,LD.Attn_Date_Str,103)>=";
            SSQL += " CASE when Convert(Date,EM.DOJ,103) >= Convert(Date,'" + FromDate + "',103) ";
            SSQL += " Then Convert(Date, EM.DOJ,103) else Convert(Date, '" + FromDate + "', 103) end ";

            SSQL += " And CONVERT(Date,LD.Attn_Date_Str,103)<= ";
            SSQL += " CASE When isnull(EM.DOR,'')='' then Convert(Date, '" + ToDate + "', 103) ";
            SSQL += " else CASE when Convert(Date,EM.DOR,103) <= Convert(Date,'" + ToDate + "',103) ";
            SSQL += " Then Convert(Date, EM.DOR,103) else Convert(Date, '" + ToDate + "', 103) end end ";

            SSQL += " And LD.Attn_Status Like '%A%' And LD.Attn_Status Not like '%LOP%')A ";
            //SSQL += " Where A.ExistingCode='11000614'";
            SSQL += " Order by ExistingCode,convert(Date,FromDate,103) Asc";

            dt = objdata.RptEmployeeMultipleDetails(SSQL);

            if (dt.Rows.Count != 0)
            {
                //insert Auto Process Table
                DateTime da1 = Convert.ToDateTime(FromDate.ToString());
                string UploadMonth = da1.ToString("MMMM");
                DataTable DT_CStatus = new DataTable();
                SSQL = " Select * from Sap_Payroll_Attn_Upload_Status where LCode='" + SessionLcode + "' ";
                SSQL = SSQL + " And Month='" + UploadMonth + "' And Convert(Date,FromDate,103)= Convert(Date,'" + FromDate + "',103)";
                SSQL = SSQL + " And Convert(Date,ToDate,103)= Convert(Date,'" + ToDate + "',103) and ComfStatus='1'";
                SSQL = SSQL + " And EmpType='" + dt.Rows[0]["Catergory"].ToString() + "'";

                DT_CStatus = objdata.RptEmployeeMultipleDetails(SSQL);
                if (DT_CStatus.Rows.Count == 0)
                {
                    //Delete OLD Record
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        SSQL = "Delete from Sap_Payroll_Attn_Upload_Staff where Unit='" + dt.Rows[i]["Unit"].ToString() + "'";
                        SSQL = SSQL + " And Catergory='" + dt.Rows[i]["Catergory"].ToString() + "' And Salary_FromDate='" + dt.Rows[i]["Salary_From_Date"].ToString() + "'";
                        objdata.RptEmployeeMultipleDetails(SSQL);

                        SSQL = "Delete from Sap_Payroll_Attn_Upload_Status where LCode='" + SessionLcode + "' ";
                        SSQL = SSQL + " And Month='" + UploadMonth + "' And Convert(Date,FromDate,103)= Convert(Date,'" + FromDate + "',103)";
                        SSQL = SSQL + " And Convert(Date,ToDate,103)= Convert(Date,'" + ToDate + "',103)";
                        SSQL = SSQL + " And EmpType='" + dt.Rows[i]["Catergory"].ToString() + "'";
                        objdata.RptEmployeeMultipleDetails(SSQL);
                    }
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataTable DT_kj = new DataTable();
                        SSQL = "Select * from Sap_Payroll_Attn_Upload_Status where LCode='" + SessionLcode + "' ";
                        SSQL = SSQL + " And Month='" + UploadMonth + "' And Convert(Date,FromDate,103)= Convert(Date,'" + FromDate + "',103)";
                        SSQL = SSQL + " And Convert(Date,ToDate,103)= Convert(Date,'" + ToDate + "',103)";
                        SSQL = SSQL + " And EmpType='" + dt.Rows[i]["Catergory"].ToString() + "'";
                        DT_kj = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (DT_kj.Rows.Count == 0)
                        {
                            SSQL = "Insert into Sap_Payroll_Attn_Upload_Status (CCode,LCode,Month,FromDate,ToDate,ComfStatus,EmpType) Values ( ";
                            SSQL = SSQL + " '" + SessionCcode + "','" + SessionLcode + "','" + UploadMonth + "','" + FromDate + "',";
                            SSQL = SSQL + " '" + ToDate + "','0','" + dt.Rows[i]["Catergory"].ToString() + "')";
                            objdata.RptEmployeeMultipleDetails(SSQL);
                        }

                        SSQL = "Insert into Sap_Payroll_Attn_Upload_Staff(Unit,Emp_ID,Start_Date,End_Date,Absence_Type,Start_Time,End_Time,Salary_FromDate,Salary_ToDate,Status,Catergory) Values ( ";
                        SSQL = SSQL + " '" + dt.Rows[i]["Unit"].ToString() + "','" + dt.Rows[i]["Emp ID"].ToString() + "','" + dt.Rows[i]["Start Date"].ToString() + "',";
                        SSQL = SSQL + " '" + dt.Rows[i]["End Date"].ToString() + "','" + dt.Rows[i]["Absence Type"].ToString() + "','" + dt.Rows[i]["Start Time"].ToString() + "',";
                        SSQL = SSQL + " '" + dt.Rows[i]["End Time"].ToString() + "','" + dt.Rows[i]["Salary_From_Date"].ToString() + "','" + dt.Rows[i]["Salary_To_Date"].ToString() + "',";
                        SSQL = SSQL + " '" + dt.Rows[i]["Status"].ToString() + "','" + dt.Rows[i]["Catergory"].ToString() + "')";
                        objdata.RptEmployeeMultipleDetails(SSQL);
                    }
                }


                grid.DataSource = dt;
                grid.DataBind();
                string attachment = "attachment;filename=Payroll_Attendance_Staff_" + DateTime.Now.ToString("mmss") + ".xls";
                Response.ClearContent();
                Response.AddHeader("content-disposition", attachment);
                Response.ContentType = "application/ms-excel";
                grid.HeaderStyle.Font.Bold = true;
                System.IO.StringWriter stw = new System.IO.StringWriter();
                HtmlTextWriter htextw = new HtmlTextWriter(stw);
                grid.RenderControl(htextw);
                Response.Write("<table>");
                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='6'>");
                Response.Write("<a style=\"font-weight:bold\">PREMIER LIMITED</a>");
                Response.Write("--");
                Response.Write("<a style=\"font-weight:bold\">" + Session["Lcode"].ToString() + "</a>");
                Response.Write("</td>");
                Response.Write("</tr>");
                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='6'>");
                Response.Write("<a style=\"font-weight:bold\">PAYROLL ATTENDANCE STAFF -" + Session["Lcode"].ToString() + "-" + FromDate + "-" + ToDate + "</a>");
                Response.Write("</td>");
                Response.Write("</tr>");
                Response.Write("</table>");
                Response.Write(stw.ToString());
                Response.End();
                Response.Clear();
            }
            else
            {
                //insert Auto Process Table
                DateTime da1 = Convert.ToDateTime(FromDate.ToString());
                string UploadMonth = da1.ToString("MMMM");
                DataTable DT_CStatus = new DataTable();
                SSQL = " Select * from Sap_Payroll_Attn_Upload_Status where LCode='" + SessionLcode + "' ";
                SSQL = SSQL + " And Month='" + UploadMonth + "' And Convert(Date,FromDate,103)= Convert(Date,'" + FromDate + "',103)";
                SSQL = SSQL + " And Convert(Date,ToDate,103)= Convert(Date,'" + ToDate + "',103) and ComfStatus='1'";
                SSQL = SSQL + " And EmpType in (Select Distinct Wages from employee_mst where CompCode='" + SessionCcode + "'";
                SSQL = SSQL + " And LocCode='" + SessionLcode + "' And CatName != 'Worker')";

                DT_CStatus = objdata.RptEmployeeMultipleDetails(SSQL);
                if (DT_CStatus.Rows.Count == 0)
                {
                    //Get Wages Type
                    DataTable DT_ST_Type = new DataTable();
                    SSQL = "Select Distinct Wages from employee_mst where CompCode='" + SessionCcode + "'";
                    SSQL = SSQL + " And LocCode='" + SessionLcode + "' And CatName != 'Worker'";
                    DT_ST_Type = objdata.RptEmployeeMultipleDetails(SSQL);
                    //Delete OLD Record
                    for (int i = 0; i < DT_ST_Type.Rows.Count; i++)
                    {
                        SSQL = "Delete from Sap_Payroll_Attn_Upload_Status where LCode='" + SessionLcode + "' ";
                        SSQL = SSQL + " And Month='" + UploadMonth + "' And Convert(Date,FromDate,103)= Convert(Date,'" + FromDate + "',103)";
                        SSQL = SSQL + " And Convert(Date,ToDate,103)= Convert(Date,'" + ToDate + "',103)";
                        SSQL = SSQL + " And EmpType='" + DT_ST_Type.Rows[i]["Wages"].ToString() + "'";
                        objdata.RptEmployeeMultipleDetails(SSQL);

                        SSQL = "Insert into Sap_Payroll_Attn_Upload_Status (CCode,LCode,Month,FromDate,ToDate,ComfStatus,EmpType) Values ( ";
                        SSQL = SSQL + " '" + SessionCcode + "','" + SessionLcode + "','" + UploadMonth + "','" + FromDate + "',";
                        SSQL = SSQL + " '" + ToDate + "','0','" + DT_ST_Type.Rows[i]["Wages"].ToString() + "')";
                        objdata.RptEmployeeMultipleDetails(SSQL);

                    }
                }
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('NO Records Found');", true);
            }
        }
        catch (Exception ex)
        {

        }
    }


    private void OT_Report_DAY_WISE()
    {
        try
        {
            string SSQL = "";
            DataTable DT = new DataTable();
            DataGrid GvExcel = new DataGrid();
            string daycolspan = "";

            SSQL = " Select EmpName,TokenNo,Dept,Subsection,ShiftName,TranDate,OTHrs,Update_Status From( ";
            SSQL = SSQL + " Select distinct EmpName,Dept,TokenNo,ShiftName,OTHrs,Subsection,Update_Status,";
            SSQL = SSQL + " Format(Convert(Date,TranDate,105),'dd/MM/yyyy')[TranDate] ";
            SSQL = SSQL + " From OTHours Where CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "' ";

            if (TokenNo != "")
            {
                SSQL = SSQL + " And TokenNo='" + TokenNo + "'";
            }

            if (FromDate != "" && ToDate != "")
            {
                SSQL = SSQL + " And Convert(Date,TranDate,105)>= Convert(Date,'" + FromDate + "',105) ";
                SSQL = SSQL + " And Convert(Date,TranDate,105)<= Convert(Date,'" + ToDate + "',105)";
            }
            SSQL = SSQL + " And Status='3' )P Order by Convert(Date,P.TranDate,105),P.TokenNo ";

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT.Rows.Count > 0)
            {
                string attachment = "attachment;filename=OT_Batween_Day_Wise_Report_" + Convert.ToDateTime(DateTime.Now).ToString("mmss") + ".xls";
                Response.Clear();
                Response.AddHeader("content-disposition", attachment);
                Response.ContentType = "application/ms-excel";

                GvExcel.DataSource = DT;
                GvExcel.DataBind();

                GvExcel.HeaderStyle.Font.Bold = true;

                System.IO.StringWriter stw = new System.IO.StringWriter();
                HtmlTextWriter htextw = new HtmlTextWriter(stw);
                GvExcel.RenderControl(htextw);

                Response.Write("<table>");

                Response.Write("<tr Font-Bold='true' font-Size='30' align='center'>");
                Response.Write("<td colspan='" + Convert.ToInt32(daycolspan + 8) + "'>");
                Response.Write("<a style=\"font-weight:bold\">PREMIER LIMITED</a>");
                Response.Write("--");
                Response.Write("<a style=\"font-weight:bold\" > " + SessionLcode + "</a>");
                Response.Write("</td>");
                Response.Write("</tr>");

                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='" + Convert.ToInt32(daycolspan + 8) + "'>");
                Response.Write("<a style=\"font-weight:bold\">OT Batween Day Wise Report</a>");
                Response.Write("  ");

                Response.Write("</td>");
                Response.Write("</tr>");

                if (FromDate != "" && ToDate != "")
                {
                    Response.Write("<tr Font-Bold='true' align='center'>");
                    Response.Write("<td colspan='" + Convert.ToInt32(daycolspan + 8) + "'>");
                    Response.Write("<a style=\"font-weight:bold\"> Date Range: " + FromDate + " To " + ToDate + "</a>");
                    Response.Write("  ");
                    Response.Write("</td>");
                    Response.Write("</tr>");
                }
                else
                {
                    string Date = Convert.ToDateTime(DateTime.Now.ToShortDateString()).ToString();

                    Response.Write("<tr Font-Bold='true' align='center'>");
                    Response.Write("<td colspan='" + Convert.ToInt32(daycolspan + 8) + "'>");
                    Response.Write("<a style=\"font-weight:bold\"> As Date On : " + Date + "</a>");
                    Response.Write("  ");
                    Response.Write("</td>");
                    Response.Write("</tr>");
                }

                Response.Write("</table>");
                Response.Write(stw.ToString());
                Response.End();
                Response.Clear();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('No Racords');", true);
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void Page_Unload(object sender, EventArgs e)
    {

    }
}
