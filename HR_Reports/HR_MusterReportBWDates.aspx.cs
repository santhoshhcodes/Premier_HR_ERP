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
using Altius.BusinessAccessLayer.BALDataAccess;
using System.Security.Cryptography;
using System.Collections.Specialized;
using System.Data.SqlClient;
using System.Globalization;
using OfficeOpenXml;
using OfficeOpenXml.Style;

public partial class HR_Reports_HR_MusterReportBWDates : System.Web.UI.Page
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
    DataTable mEmployeeDT = new DataTable();
    DataTable MEmployeeDS = new DataTable();
    DateTime date1;
    DateTime Date2 = new DateTime();
    int intK;
    string FromDate;
    string ToDate;
    string Date_Value_Str;
    string Date_value_str1;
    string[] Time_Minus_Value_Check;
    string WagesType;
    double leaveCount;
    string TempWages = "";
    string SessionUserType_1 = "";
    string Rpt_Type_Str = "Days";

    string RptType = "";
    string EmpType = "";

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
                Page.Title = "Spay Module | Report- Muster Report Between Dates";
                //HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("ManualEntry"));
                //li.Attributes.Add("class", "droplink active open");
            }

            SessionCcode = Session["Ccode"].ToString();
            SessionLcode = Session["Lcode"].ToString();
            //SessionAdmin = Session["Isadmin"].ToString();
            //SessionCompanyName = Session["CompanyName"].ToString();
            //SessionLocationName = Session["LocationName"].ToString();
            SessionUserType = Session["Isadmin"].ToString();
            Status = Request.QueryString["Status"].ToString();
            Division = Request.QueryString["Division"].ToString();
            TempWages = Request.QueryString["Wages"].ToString();
            WagesType = TempWages.Replace("_", "&");
            //WagesType = Request.QueryString["Wages"].ToString();
            TokenNo = Request.QueryString["TokenNo"].ToString();
            FromDate = Request.QueryString["FromDate"].ToString();
            ToDate = Request.QueryString["ToDate"].ToString();
            Rpt_Type_Str = Request.QueryString["Rpt_Type_Str"].ToString();
            RptType = Request.QueryString["RptType"].ToString();
            EmpType = Request.QueryString["EmpType"].ToString();
            SessionUserType_1 = SessionUserType;

            if (RptType == "DAY ATTENDANCE - BETWEEN DATES")
            {
                Days_Rpt_Between_Date_Query_Output();
            }
            else
            {
                if (SessionLcode.ToString().ToUpper() == "PRECOT - M".ToUpper())
                {
                    BetweenDate_Full_Details_Report_Audit_PM_Unit();
                }
                else
                {
                    BetweenDate_Full_Details_Report_Audit();
                }
            }
        }
    }

    public void NonAdminBetweenDates()
    {

        double Total_Time_get;
        DataTable dt = new DataTable();
        DataTable dt1 = new DataTable();
        DataTable mLocalDS = new DataTable();

        AutoDTable.Columns.Add("SNo");
        AutoDTable.Columns.Add("DeptName");
        AutoDTable.Columns.Add("MachineID");
        AutoDTable.Columns.Add("ExistingCode");
        AutoDTable.Columns.Add("FirstName");

        //AutoDTable.Columns.Add("Category");
        //AutoDTable.Columns.Add("Source");
        //AutoDTable.Columns.Add("Grade");

        date1 = Convert.ToDateTime(FromDate);
        string dat = ToDate;
        Date2 = Convert.ToDateTime(dat);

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
        AutoDTable.Columns.Add("NFH");
        //AutoDTable.Columns.Add("EL");
        //AutoDTable.Columns.Add("CH");

        SSQL = "select MachineID,isnull(FirstName,'') as FirstName,ExistingCode,DeptName,";
        SSQL = SSQL + " OTEligible,WeekOff,DOJ from Employee_Mst ";
        SSQL = SSQL + " Where CompCode='" + Session["Ccode"].ToString() + "' And LocCode='" + Session["Lcode"].ToString() + "' and IsActive='Yes' ";
        SSQL = SSQL + " And Eligible_PF='1' ";

        if (WagesType != "-Select-")
        {
            SSQL = SSQL + " And Wages='" + WagesType + "'";
        }
        if (TokenNo != "")
        {
            SSQL = SSQL + " And ExistingCode='" + TokenNo + "'";
        }

        if (Division != "-Select-")
        {
            SSQL = SSQL + " And Division = '" + Division + "'";
        }

        SSQL = SSQL + " Group by MachineID,FirstName,ExistingCode,DeptName,OTEligible order by MachineID";
        dt = objdata.RptEmployeeMultipleDetails(SSQL);




        intK = 0;

        Present_WH_Count = 0;

        int SNo = 1;

        for (int i = 0; i < dt.Rows.Count; i++)
        {

            AutoDTable.NewRow();
            AutoDTable.Rows.Add();

            string MachineID = dt.Rows[i]["MachineID"].ToString();

            AutoDTable.Rows[intK]["SNo"] = SNo;
            AutoDTable.Rows[intK]["DeptName"] = dt.Rows[i]["DeptName"].ToString();
            AutoDTable.Rows[intK]["MachineID"] = dt.Rows[i]["MachineID"].ToString();
            AutoDTable.Rows[intK]["ExistingCode"] = dt.Rows[i]["ExistingCode"].ToString();
            AutoDTable.Rows[intK]["FirstName"] = dt.Rows[i]["FirstName"].ToString();
            string Emp_WH = dt.Rows[i]["WeekOff"].ToString();
            string DOJ_Date_Str = "";
            if (dt.Rows[i]["DOJ"].ToString() != "")
            {
                DOJ_Date_Str = dt.Rows[i]["DOJ"].ToString();
            }
            else
            {
                DOJ_Date_Str = "";
            }
            //AutoDTable.Rows[intK]["Source"] = dt.Rows[i]["AgentName"].ToString();
            //AutoDTable.Rows[intK]["Grade"] = dt.Rows[i]["GradeName"].ToString();



            string OTEllible = "";
            OTEllible = dt.Rows[i]["OTEligible"].ToString();

            int count = 5;
            decimal count1 = 0;
            decimal count2 = 0;
            decimal count3 = 0;

            if (dt.Rows[i]["MachineID"].ToString() == "7404")
            {
                string Val;
                Val = "1";
            }
            if (dt.Rows[i]["MachineID"].ToString() == "7406")
            {
                string Val;
                Val = "1";
            }
            DateTime Query_Date_Check = new DateTime();
            DateTime DOJ_Date_Check_Emp = new DateTime();


            for (int j = 0; j < daysAdded; j++)
            {
                DateTime dayy = Convert.ToDateTime(date1.AddDays(j).ToShortDateString());

                string Date1 = dayy.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

                Date_Value_Str = dayy.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture);

                if (DOJ_Date_Str != "")
                {

                    Query_Date_Check = Convert.ToDateTime(Date_Value_Str.ToString());
                    DOJ_Date_Check_Emp = Convert.ToDateTime(DOJ_Date_Str.ToString());
                    if (DOJ_Date_Check_Emp <= Query_Date_Check)
                    {

                        SSQL = "select Wh_Present_Count,Present from LogTime_Days where CompCode='" + Session["Ccode"].ToString() + "' And LocCode='" + Session["Lcode"].ToString() + "'";
                        SSQL = SSQL + " And MachineID='" + MachineID + "' And CONVERT(datetime,Attn_Date_Str,103) = CONVERT(datetime,'" + Date1 + "',103)";

                        dt1 = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (dt1.Rows.Count > 0)
                        {
                            Present_WH_Count = Convert.ToDouble(dt1.Rows[0]["Wh_Present_Count"].ToString());
                            // NFH_Days_Present_Count = Convert.ToDouble(dt1.Rows[0]["NFH_Present_Count"].ToString());
                            Present_Count = Convert.ToDouble(dt1.Rows[0]["Present"].ToString());
                            //  Total_Time_get = Convert.ToDouble(dt1.Rows[0]["OTHours"].ToString());


                            //NFh Days
                            SSQL = "Select NFHDate from NFH_Mst where NFHDate=convert(varchar,'" + Date_Value_Str + "',103)";
                            SSQL += " And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                            if (mLocalDS.Rows.Count > 0)
                            {

                                if (Present_Count == 1)
                                {
                                    AutoDTable.Rows[intK][count] = "<span style=color:green><b>" + "NH" + "</b></span>";
                                    count1 = count1 + 1;
                                    NFH_Days_Present_Count = 1;

                                }
                                else if (Present_Count == 0.5)
                                {
                                    AutoDTable.Rows[intK][count] = "<span style=color:green><b>" + "NH" + "</b></span>";

                                    count1 = count1 + Convert.ToDecimal(0.5);
                                    NFH_Days_Present_Count = 0.5;
                                }
                                else
                                {
                                    AutoDTable.Rows[intK][count] = "<span style=color:red><b>" + "NH" + "</b></span>";

                                }

                            }


                            string Attn_Date_Day = DateTime.Parse(Date_Value_Str).DayOfWeek.ToString();
                            if (Emp_WH == Attn_Date_Day)
                            {
                                if (Present_WH_Count == 1)
                                {
                                    AutoDTable.Rows[intK][count] = "<span style=color:green><b>" + "WH" + "</b></span>";

                                    count1 = count1 + 1;
                                }
                                else if (Present_WH_Count == 0.5)
                                {
                                    AutoDTable.Rows[intK][count] = "<span style=color:green><b>" + "WH" + "</b></span>";

                                    count1 = count1 + Convert.ToDecimal(0.5);
                                }
                                else
                                {
                                    if (Present_Count == 0.0)
                                    {
                                        AutoDTable.Rows[intK][count] = "<span style=color:red><b>" + "WH" + "</b></span>";
                                    }

                                }
                            }

                            if (Present_Count == 1)
                            {
                                if (NFH_Days_Present_Count != 1 && Present_WH_Count != 1.0)
                                {

                                    AutoDTable.Rows[intK][count] = "<span style=color:green><b>" + "X" + "</b></span>";
                                    count1 = count1 + 1;
                                }
                            }


                            else if (Present_Count == 0.5)
                            {
                                if (NFH_Days_Present_Count != 0.5 && Present_WH_Count != 0.5)
                                {
                                    AutoDTable.Rows[intK][count] = "<span style=color:black><b>" + "H" + "</b></span>";

                                    count1 = count1 + Convert.ToDecimal(0.5);
                                }
                            }
                            else
                            {
                                if (Emp_WH != Attn_Date_Day)
                                {
                                    AutoDTable.Rows[intK][count] = "<span style=color:red><b>" + "A" + "</b></span>";
                                }
                            }

                            NFH_Days_Present_Count = 0;
                            Present_WH_Count = 0;
                            Present_Count = 0;
                        }

                    }
                    else
                    {
                        AutoDTable.Rows[intK][count] = "";
                    }
                }

                count = count + 1;
            }

            AutoDTable.Rows[intK]["Total Days"] = count1;

            SSQL = "select COUNT(*) as Nfhdays from NFH_Mst where CONVERT(date,Datestr,103) >= CONVERT(date,'" + FromDate + "',103) and CONVERT(date,Datestr,103) <= CONVERT(date,'" + ToDate + "',103)";
            SSQL += " And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
            DataTable NFH = objdata.RptEmployeeMultipleDetails(SSQL);
            if (NFH.Rows.Count >= 0)
            {
                AutoDTable.Rows[intK]["NFH"] = NFH.Rows[0]["Nfhdays"].ToString();
            }

            intK = intK + 1;

            SNo = SNo + 1;

            count1 = 0;
            //count2 = 0;

        }


        grid.DataSource = AutoDTable;
        grid.DataBind();
        string attachment = "attachment;filename=DAY ATTENDANCE BETWEEN DATES.xls";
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
        Response.Write("<tr Font-Bold='true' align='left'>");
        Response.Write("<td colspan='10'>");
        Response.Write("<a style=\"font-weight:bold\">DAY ATTENANCE BETWEEN DATES REPORT -" + Session["Lcode"].ToString() + "-" + FromDate + "-" + ToDate + "</a>");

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

    private void Between_Date_Query_Output_OLDDDDDD()
    {
        try
        {
            string TableName = "";

            if (Status == "Pending")
            {
                TableName = "Employee_Mst_New_Emp";
            }

            else
            {
                TableName = "Employee_Mst";
            }

            double Total_Time_get;
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            DataTable mLocalDS = new DataTable();

            AutoDTable.Columns.Add("SNo");
            AutoDTable.Columns.Add("DeptName");
            AutoDTable.Columns.Add("MachineID");
            AutoDTable.Columns.Add("ExistingCode");
            AutoDTable.Columns.Add("FirstName");

            date1 = Convert.ToDateTime(FromDate);
            string dat = ToDate;
            Date2 = Convert.ToDateTime(dat);

            DateTime Query_Date_Check = new DateTime();
            DateTime DOJ_Date_Check_Emp = new DateTime();

            int daycount = (int)((Date2 - date1).TotalDays);
            int daysAdded = 0;
            string Query_header = "";
            string Query_Pivot = "";
            while (daycount >= 0)
            {
                DateTime dayy = Convert.ToDateTime(date1.AddDays(daysAdded).ToShortDateString());
                //string day1=string.Format("{MM/dd/yyyy}",date1.AddDays(daysAdded));
                AutoDTable.Columns.Add(Convert.ToString(dayy.Day.ToString()));

                if (daysAdded == 0)
                {
                    Query_header = "isnull([" + dayy.Day.ToString() + "],'A') as [" + dayy.Day.ToString() + "]";
                    Query_Pivot = "[" + dayy.Day.ToString() + "]";
                }
                else
                {
                    Query_header = Query_header + ",isnull([" + dayy.Day.ToString() + "],'A') as [" + dayy.Day.ToString() + "]";
                    Query_Pivot = Query_Pivot + ",[" + dayy.Day.ToString() + "]";
                }
                daycount -= 1;
                daysAdded += 1;
            }

            AutoDTable.Columns.Add("Total_Days");
            AutoDTable.Columns.Add("NFH");
            AutoDTable.Columns.Add("EL");
            AutoDTable.Columns.Add("CL");
            AutoDTable.Columns.Add("CH");
            AutoDTable.Columns.Add("LOP");
            AutoDTable.Columns.Add("Total_Working_Days");

            string query = "";

            query = "Select DeptName,MachineID,ExistingCode,FirstName,DOJ,WeekOff," + Query_header + " from ( ";
            query = query + " Select EM.DeptName,EM.MachineID,EM.ExistingCode,EM.FirstName,EM.DOJ,EM.WeekOff,DATENAME(dd, Attn_Date) as Day_V, ";
            query = query + " (Case when EM.DOJ > LD.Attn_Date then '' when Datename(weekday,LD.Attn_Date)=EM.WeekOff then (CASE WHEN LD.Present = 1.0 THEN 'WH/X' WHEN LD.Present = 0.5 THEN 'WH/H' else 'WH/A' End) ";
            query = query + " else (CASE WHEN LD.Present = 1.0 THEN 'X' WHEN LD.Present = 0.5 THEN 'H' else 'A' End) end) as Presents ";
            query = query + " from LogTime_Days LD inner join " + TableName + " EM on EM.LocCode=LD.LocCode And EM.CompCode=LD.CompCode And EM.ExistingCode=LD.ExistingCode ";
            query = query + " where LD.LocCode='" + SessionLcode + "' ";
            query = query + " And CONVERT(datetime,LD.Attn_Date,103) >= CONVERT(datetime,'" + FromDate + "',103) ";
            query = query + " And CONVERT(datetime,LD.Attn_Date,103) <= CONVERT(datetime,'" + ToDate + "',103) ";

            if (SessionUserType_1 == "SuperSystemAdmin")
            {
                query = query + " and Eligible_PF='1'";
            }
            if (TokenNo != "")
            {
                query = query + " And LD.ExistingCode='" + TokenNo + "' And EM.ExistingCode='" + TokenNo + "'";
            }
            if (WagesType != "-Select-")
            {
                query = query + " And EM.Wages='" + WagesType + "'";
                query = query + " And LD.Wages='" + WagesType + "'";
            }
            if (Division != "-Select-")
            {
                query = query + " And EM.Division = '" + Division + "'";
            }
            query = query + " And EM.LocCode='" + SessionLcode + "') as CV ";
            query = query + " pivot (max (Presents) for Day_V in (" + Query_Pivot + ")) as AvgIncomePerDay ";
            query = query + " order by ExistingCode Asc";
            dt = objdata.RptEmployeeMultipleDetails(query);


            //NFH Check start
            query = "Select NFHDate from NFH_Mst where convert(datetime,NFHDate,103) >=convert(datetime,'" + FromDate + "',103)";
            query = query + " And convert(datetime,NFHDate,103) <=convert(datetime,'" + ToDate + "',103) And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' order by NFHDate Asc";
            DataTable DT_NH = new DataTable();
            DT_NH = objdata.RptEmployeeMultipleDetails(query);
            if (DT_NH.Rows.Count != 0)
            {
                for (int ih = 0; ih < DT_NH.Rows.Count; ih++)
                {
                    DateTime dayy = Convert.ToDateTime(DT_NH.Rows[ih]["NFHDate"].ToString());

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        string DOJ_Date_Str = "";
                        if (dt.Rows[i]["DOJ"].ToString() != "")
                        {
                            DOJ_Date_Str = dt.Rows[i]["DOJ"].ToString();
                        }
                        else
                        {
                            DOJ_Date_Str = "";
                        }
                        if (DOJ_Date_Str != "")
                        {
                            Query_Date_Check = Convert.ToDateTime(dayy.Date.ToString());
                            DOJ_Date_Check_Emp = Convert.ToDateTime(DOJ_Date_Str.ToString());
                            if (DOJ_Date_Check_Emp <= Query_Date_Check)
                            {

                                if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "P") { dt.Rows[i]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "NH" + "</b></span>"; }
                                if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "P/A") { dt.Rows[i]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "NH" + "</b></span>"; }
                                if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "A")
                                {

                                    dt.Rows[i]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "NH" + "</b></span>";
                                }
                                if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/X") { dt.Rows[i]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "NH" + "</b></span>"; }
                                if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/H") { dt.Rows[i]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "NH" + "</b></span>"; }
                                if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/A") { dt.Rows[i]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "NH" + "</b></span>"; }
                            }
                            else
                            {
                                dt.Rows[i]["" + dayy.Day.ToString() + ""] = "";
                            }
                        }
                    }
                }
            }
            //NFH Check End

            for (int i = 0; i < dt.Rows.Count; i++)
            {


                AutoDTable.NewRow();
                AutoDTable.Rows.Add();

                string MachineID = dt.Rows[i]["MachineID"].ToString();
                int DT_Row = AutoDTable.Rows.Count - 1;
                AutoDTable.Rows[DT_Row]["SNo"] = (Convert.ToDecimal(i) + Convert.ToDecimal(1)).ToString();
                AutoDTable.Rows[DT_Row]["DeptName"] = dt.Rows[i]["DeptName"].ToString();
                AutoDTable.Rows[DT_Row]["MachineID"] = dt.Rows[i]["MachineID"].ToString();
                AutoDTable.Rows[DT_Row]["ExistingCode"] = dt.Rows[i]["ExistingCode"].ToString();
                AutoDTable.Rows[DT_Row]["FirstName"] = dt.Rows[i]["FirstName"].ToString();

                if (AutoDTable.Rows[DT_Row]["MachineID"].ToString() == "1246")
                {

                }

                string Emp_WH = dt.Rows[i]["WeekOff"].ToString();
                string DOJ_Date_Str = "";
                if (dt.Rows[i]["DOJ"].ToString() != "")
                {
                    DOJ_Date_Str = dt.Rows[i]["DOJ"].ToString();
                }
                else
                {
                    DOJ_Date_Str = "";
                }

                daycount = (int)((Date2 - date1).TotalDays);
                daysAdded = 0;

                while (daycount >= 0)
                {
                    DateTime dayy = Convert.ToDateTime(date1.AddDays(daysAdded).ToShortDateString());
                    if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "X")
                    {
                        dt.Rows[i]["" + dayy.Day.ToString() + ""] = "P";
                    }
                    if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "H")
                    {
                        dt.Rows[i]["" + dayy.Day.ToString() + ""] = "P/A";
                    }
                    if (DOJ_Date_Str != "")
                    {
                        Query_Date_Check = Convert.ToDateTime(dayy.Date.ToString());
                        DOJ_Date_Check_Emp = Convert.ToDateTime(DOJ_Date_Str.ToString());
                        if (DOJ_Date_Check_Emp <= Query_Date_Check)
                        {
                            AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString();
                            if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "P") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "P" + "</b></span>"; }
                            if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "P/A") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:black><b>" + "P/A" + "</b></span>"; }

                            //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "A")
                            //{
                            // Check Leave,Permission and OD 
                            DataTable dt_leave = new DataTable();
                            query = " select * from  Leave_Register_Mst where EmpNo='" + dt.Rows[i]["ExistingCode"] + "' and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and LeaveStatus='3'";
                            query = query + " And Convert(datetime,'" + dayy + "',103) between convert(datetime, FromDate,103) and convert(datetime, ToDate,103)";
                            dt_leave = objdata.RptEmployeeMultipleDetails(query);
                            if (dt_leave.Rows.Count != 0)
                            {
                                if (dt_leave.Rows[0]["LeaveType"].ToString() == "Earned Leave")
                                {
                                    if (dt_leave.Rows[0]["TotalDays"].ToString() == "0.5")
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "P/EL" + "</b></span>";
                                    }
                                    else
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "EL" + "</b></span>";
                                    }

                                }
                                else if (dt_leave.Rows[0]["LeaveType"].ToString() == "Casual Leave")
                                {
                                    if (dt_leave.Rows[0]["TotalDays"].ToString() == "0.5")
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "P/CL" + "</b></span>";
                                    }
                                    else
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "CL" + "</b></span>";
                                    }

                                }
                                else if (dt_leave.Rows[0]["LeaveType"].ToString() == "Compensation Holiday")
                                {
                                    if (dt_leave.Rows[0]["TotalDays"].ToString() == "0.5")
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "P/CH" + "</b></span>";
                                    }
                                    else
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "CH" + "</b></span>";
                                    }
                                }
                                else if (dt_leave.Rows[0]["LeaveType"].ToString() == "ESI Leave")
                                {
                                    if (dt_leave.Rows[0]["TotalDays"].ToString() == "0.5")
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "P/ES" + "</b></span>";
                                    }
                                    else
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "ES" + "</b></span>";
                                    }
                                }
                                else if (dt_leave.Rows[0]["LeaveType"].ToString() == "COVID Leave")
                                {
                                    if (dt_leave.Rows[0]["TotalDays"].ToString() == "0.5")
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "P/CD" + "</b></span>";
                                    }
                                    else
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "CD" + "</b></span>";
                                    }
                                }
                                else
                                {
                                    if (dt_leave.Rows[0]["TotalDays"].ToString() == "0.5")
                                    {

                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "P/L" + "</b></span>";
                                    }
                                    else
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "L" + "</b></span>";
                                    }
                                }
                            }
                            else
                            {
                                query = "Select * from Onduty_Mst where Convert(datetime,'" + dayy + "',103) between convert(datetime,ONDutyFromDate,103)";
                                query = query + " and convert(datetime,ONDutyToDate,103) and Status='3' and TokenNo='" + dt.Rows[i]["ExistingCode"] + "'";
                                DataTable DT_O = objdata.RptEmployeeMultipleDetails(query);
                                if (DT_O.Rows.Count != 0)
                                {
                                    if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "P" || dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "P/A")
                                    {
                                        if (DT_O.Rows[0]["WorkType"].ToString() == "Work On Holiday")
                                        {
                                            AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:blue><b>" + "P/WOH" + "</b></span>";
                                        }
                                        else if (DT_O.Rows[0]["WorkType"].ToString() == "Work From Home")
                                        {
                                            AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:blue><b>" + "P/WFH" + "</b></span>";
                                        }
                                        else
                                        {
                                            AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:blue><b>" + "P/OD" + "</b></span>";
                                        }

                                    }
                                    else if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "A")
                                    {
                                        if (DT_O.Rows[0]["WorkType"].ToString() == "Work On Holiday")
                                        {
                                            AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:blue><b>" + "WOH" + "</b></span>";
                                        }
                                        else if (DT_O.Rows[0]["WorkType"].ToString() == "Work From Home")
                                        {
                                            AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:blue><b>" + "WFH" + "</b></span>";
                                        }
                                        else
                                        {
                                            AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:blue><b>" + "OD" + "</b></span>";
                                        }
                                    }
                                }
                                else if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "A")
                                {
                                    AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "A" + "</b></span>";
                                }
                            }
                            //}
                            if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/X") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "WP" + "</b></span>"; }
                            if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/H") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "WP/A" + "</b></span>"; }
                            if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/A") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "WO" + "</b></span>"; }

                            //Manual Entry Leave Check

                        }
                        else
                        {
                            AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "";
                        }
                    }
                    else
                    {
                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString();
                        if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "P") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "P" + "</b></span>"; }
                        if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "P/A") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:black><b>" + "P/A" + "</b></span>"; }
                        if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "A") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "A" + "</b></span>"; }
                        if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/X") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "WH/X" + "</b></span>"; }
                        if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/H") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "WH/H" + "</b></span>"; }
                        if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/A") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "WH/A" + "</b></span>"; }
                    }

                    daycount -= 1;
                    daysAdded += 1;
                }
                //Get Total Days
                query = "Select isnull(sum(present),0) as Total_Days from LogTime_Days where ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                query = query + " And LocCode='" + SessionLcode + "'";
                query = query + " And CONVERT(datetime,Attn_Date,103) >= CONVERT(datetime,'" + FromDate + "',103) ";
                query = query + " And CONVERT(datetime,Attn_Date,103) <= CONVERT(datetime,'" + ToDate + "',103) ";
                dt1 = objdata.RptEmployeeMultipleDetails(query);
                if (dt1.Rows.Count != 0)
                {
                    AutoDTable.Rows[DT_Row]["Total_Days"] = dt1.Rows[0]["Total_Days"].ToString();
                }
                else
                {
                    AutoDTable.Rows[DT_Row]["Total_Days"] = "0";
                }

                SSQL = "select COUNT(*) as Nfhdays from NFH_Mst where CONVERT(date,Datestr,103) >= CONVERT(date,'" + FromDate + "',103) and CONVERT(date,Datestr,103) <= CONVERT(date,'" + ToDate + "',103)";
                SSQL += " And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                DataTable NFH = objdata.RptEmployeeMultipleDetails(SSQL);
                if (NFH.Rows.Count > 0)
                {
                    AutoDTable.Rows[DT_Row]["NFH"] = NFH.Rows[0]["Nfhdays"].ToString();
                }
                else
                {
                    AutoDTable.Rows[DT_Row]["NFH"] = "0";
                }
                SSQL = "select sum(cast(TotalDays as decimal(18,2)))as Total from Leave_Register_Mst where convert(date,FromDate,103) >= convert(Date,'" + FromDate + "',103)";
                SSQL = SSQL + "and convert(date,FromDate,103) <= convert(Date,'" + ToDate + "',103) and LeaveStatus='3' ";
                SSQL = SSQL + "and LeaveType='Earned Leave' and EmpNo='" + dt.Rows[i]["ExistingCode"] + "'";
                DataTable EL = objdata.RptEmployeeMultipleDetails(SSQL);

                if (EL.Rows.Count > 0 && EL.Rows[0]["Total"].ToString() != "")
                {
                    AutoDTable.Rows[DT_Row]["EL"] = EL.Rows[0]["Total"];
                }
                else
                {
                    AutoDTable.Rows[DT_Row]["EL"] = "0";
                }
                SSQL = "select sum(cast(TotalDays as decimal(18,2)))as Total from Leave_Register_Mst where convert(date,FromDate,103) >= convert(Date,'" + FromDate + "',103)";
                SSQL = SSQL + "and convert(date,FromDate,103) <= convert(Date,'" + ToDate + "',103) and LeaveStatus='3' ";
                SSQL = SSQL + "and LeaveType='Casual Leave' and EmpNo='" + dt.Rows[i]["ExistingCode"] + "'";
                DataTable CL = objdata.RptEmployeeMultipleDetails(SSQL);

                if (CL.Rows.Count > 0 && CL.Rows[0]["Total"].ToString() != "")
                {
                    AutoDTable.Rows[DT_Row]["CL"] = CL.Rows[0]["Total"];
                }
                else
                {
                    AutoDTable.Rows[DT_Row]["CL"] = "0";
                }
                SSQL = "select sum(cast(TotalDays as decimal(18,2)))as Total from Leave_Register_Mst where convert(date,FromDate,103) >= convert(Date,'" + FromDate + "',103)";
                SSQL = SSQL + "and convert(date,FromDate,103) <= convert(Date,'" + ToDate + "',103) and LeaveStatus='3' ";
                SSQL = SSQL + "and LeaveType='Compensation Holiday' and EmpNo='" + dt.Rows[i]["ExistingCode"] + "'";
                DataTable CH = objdata.RptEmployeeMultipleDetails(SSQL);

                if (CH.Rows.Count > 0 && CH.Rows[0]["Total"].ToString() != "")
                {
                    AutoDTable.Rows[DT_Row]["CH"] = CH.Rows[0]["Total"];
                }
                else
                {
                    AutoDTable.Rows[DT_Row]["CH"] = "0";
                }
                SSQL = "select sum(cast(TotalDays as decimal(18,2)))as Total from Leave_Register_Mst where convert(date,FromDate,103) >= convert(Date,'" + FromDate + "',103)";
                SSQL = SSQL + "and convert(date,FromDate,103) <= convert(Date,'" + ToDate + "',103) and LeaveStatus='3' ";
                SSQL = SSQL + "and LeaveType='Loss Of Pay' and EmpNo='" + dt.Rows[i]["ExistingCode"] + "'";
                DataTable LOP = objdata.RptEmployeeMultipleDetails(SSQL);

                if (LOP.Rows.Count > 0 && LOP.Rows[0]["Total"].ToString() != "")
                {
                    AutoDTable.Rows[DT_Row]["LOP"] = LOP.Rows[0]["Total"];
                }
                else
                {
                    AutoDTable.Rows[DT_Row]["LOP"] = "0";
                }

                string ESCD = "";
                SSQL = "select sum(cast(TotalDays as decimal(18,2)))as Total from Leave_Register_Mst where convert(date,FromDate,103) >= convert(Date,'" + FromDate + "',103)";
                SSQL = SSQL + "and convert(date,FromDate,103) <= convert(Date,'" + ToDate + "',103) and LeaveStatus='3' ";
                SSQL = SSQL + "and (LeaveType='ESI Leave' or LeaveType='COVID Leave') and EmpNo='" + dt.Rows[i]["ExistingCode"] + "'";
                DataTable LOPS = objdata.RptEmployeeMultipleDetails(SSQL);

                if (LOPS.Rows.Count > 0 && LOPS.Rows[0]["Total"].ToString() != "")
                {
                    ESCD = LOPS.Rows[0]["Total"].ToString();
                }
                else
                {
                    ESCD = "0";
                }

                AutoDTable.Rows[DT_Row]["Total_Working_Days"] = Convert.ToDecimal(AutoDTable.Rows[DT_Row]["Total_Days"]) + Convert.ToDecimal(ESCD) + Convert.ToDecimal(AutoDTable.Rows[DT_Row]["CL"]) + Convert.ToDecimal(AutoDTable.Rows[DT_Row]["EL"]) + Convert.ToDecimal(AutoDTable.Rows[DT_Row]["CH"]) + Convert.ToDecimal(AutoDTable.Rows[DT_Row]["NFH"]);
            }

            if (AutoDTable.Rows.Count != 0)
            {
                grid.DataSource = AutoDTable;
                grid.DataBind();
                string attachment = "attachment;filename=DAY ATTENDANCE BETWEEN DATES.xls";
                Response.ClearContent();
                Response.AddHeader("content-disposition", attachment);
                Response.ContentType = "application/ms-excel";
                grid.HeaderStyle.Font.Bold = true;
                System.IO.StringWriter stw = new System.IO.StringWriter();
                HtmlTextWriter htextw = new HtmlTextWriter(stw);
                grid.RenderControl(htextw);



                Response.Write("<table><tr Font-Bold='true'><td colspan='13' align='center'><a style=\"font-weight:bold;align='center'\">PREMIER LIMITED</a></td></tr></table>");
                Response.Write("<table><tr Font-Bold='true'><td colspan='13' align='center'><a style=\"font-weight:bold;align='center'\">" + SessionLcode + "</a></td></tr></table>");
                Response.Write("<table><tr Font-Bold='true'><td colspan='13' align='center'><a style=\"font-weight:bold;align='center'\">Day Attendance Between Dates Report on " + FromDate + " To " + ToDate + "</a></td></tr></table>");

                Response.Write(stw.ToString());
                Response.End();
                Response.Clear();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('No More Records..');", true);
            }
        }
        catch (Exception ex)
        {

        }
    }

    private void Between_Date_Query_Output()
    {
        string MacID = "";
        try
        {
            string TableName = "";

            if (Status == "Pending")
            {
                TableName = "Employee_Mst_New_Emp";
            }

            else
            {
                TableName = "Employee_Mst";
            }

            double Total_Time_get;
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            DataTable mLocalDS = new DataTable();

            AutoDTable.Columns.Add("SNo");
            AutoDTable.Columns.Add("DeptName");
            AutoDTable.Columns.Add("MachineID");
            AutoDTable.Columns.Add("ExistingCode");
            AutoDTable.Columns.Add("FirstName");
            AutoDTable.Columns.Add("Category");
            AutoDTable.Columns.Add("SubCategory");

            date1 = Convert.ToDateTime(FromDate);
            string dat = ToDate;
            Date2 = Convert.ToDateTime(dat);

            DateTime Query_Date_Check = new DateTime();
            DateTime DOJ_Date_Check_Emp = new DateTime();

            int daycount = (int)((Date2 - date1).TotalDays);
            int daysAdded = 0;
            string Query_header = "";
            string Query_Pivot = "";
            while (daycount >= 0)
            {
                DateTime dayy = Convert.ToDateTime(date1.AddDays(daysAdded).ToShortDateString());
                //string day1=string.Format("{MM/dd/yyyy}",date1.AddDays(daysAdded));
                AutoDTable.Columns.Add(Convert.ToString(dayy.Day.ToString()));

                if (daysAdded == 0)
                {
                    Query_header = "isnull([" + dayy.Day.ToString() + "],'A') as [" + dayy.Day.ToString() + "]";
                    Query_Pivot = "[" + dayy.Day.ToString() + "]";
                }
                else
                {
                    Query_header = Query_header + ",isnull([" + dayy.Day.ToString() + "],'A') as [" + dayy.Day.ToString() + "]";
                    Query_Pivot = Query_Pivot + ",[" + dayy.Day.ToString() + "]";
                }
                daycount -= 1;
                daysAdded += 1;
            }

            AutoDTable.Columns.Add("P");
            AutoDTable.Columns.Add("HD_RD");
            AutoDTable.Columns.Add("WP");
            AutoDTable.Columns.Add("FS");
            AutoDTable.Columns.Add("SS");
            AutoDTable.Columns.Add("TS");
            AutoDTable.Columns.Add("OD");
            AutoDTable.Columns.Add("CO");
            AutoDTable.Columns.Add("CL");
            AutoDTable.Columns.Add("EL");
            AutoDTable.Columns.Add("A");
            AutoDTable.Columns.Add("ESL");
            AutoDTable.Columns.Add("H");
            AutoDTable.Columns.Add("WO");
            AutoDTable.Columns.Add("PM");
            AutoDTable.Columns.Add("HP");
            AutoDTable.Columns.Add("WOH");
            AutoDTable.Columns.Add("LOP");
            AutoDTable.Columns.Add("OTH");
            AutoDTable.Columns.Add("PL");
            AutoDTable.Columns.Add("LTA");
            AutoDTable.Columns.Add("ALW");
            AutoDTable.Columns.Add("LOD");
            AutoDTable.Columns.Add("NW");
            AutoDTable.Columns.Add("WH");
            AutoDTable.Columns.Add("SU");

            string query = "";

            query = "Select DeptName,MachineID,ExistingCode,FirstName,CatName[Category],Wages,SubSection_Name[SubCategory],DOJ,WeekOff," + Query_header + " from ( ";
            query = query + " Select EM.DeptName,EM.MachineID,EM.ExistingCode,EM.FirstName,EM.CatName,EM.Wages,EM.SubSection_Name,EM.DOJ,EM.WeekOff,";
            query = query + " DATENAME(dd, Attn_Date) as Day_V,isnull(LD.Attn_Status,'')[Presents] From LogTime_Days LD  ";

            //query = query + " (Case when EM.DOJ > LD.Attn_Date then '' when Datename(weekday,LD.Attn_Date)=EM.WeekOff then (CASE WHEN LD.Present = 1.0 THEN 'WH/X' WHEN LD.Present = 0.5 THEN 'WH/H' else 'WH/A' End) ";
            //query = query + " else (CASE WHEN LD.Present = 1.0 THEN 'X' WHEN LD.Present = 0.5 THEN 'H' else 'A' End) end) as Presents ";

            query = query + " Inner join " + TableName + " EM on EM.LocCode=LD.LocCode And EM.CompCode=LD.CompCode And EM.ExistingCode=LD.ExistingCode ";
            query = query + " Where LD.LocCode='" + SessionLcode + "' ";
            query = query + " And CONVERT(datetime,LD.Attn_Date,103) >= CONVERT(datetime,'" + FromDate + "',103)  And IsActive = 'Yes' ";
            query = query + " And CONVERT(datetime,LD.Attn_Date,103) <= CONVERT(datetime,'" + ToDate + "',103) ";

            if (SessionUserType_1 == "SuperSystemAdmin")
            {
                query = query + " and Eligible_PF='1'";
            }

            if (TokenNo != "")
            {
                query = query + " And LD.ExistingCode='" + TokenNo + "' And EM.ExistingCode='" + TokenNo + "'";
            }

            if (EmpType.ToString().ToUpper() == "STAFF".ToString().ToUpper())
            {
                query = query + " And EM.CatName in ('Manager','Officer','STAFF')";
            }
            else
            {
                query = query + " And EM.CatName in ('Worker')";
            }

            if (WagesType != "-Select-")
            {
                query = query + " And EM.Wages='" + WagesType + "'";
                query = query + " And LD.Wages='" + WagesType + "'";
            }

            if (Division != "-Select-")
            {
                query = query + " And EM.Division = '" + Division + "'";
            }

            query = query + " And EM.LocCode='" + SessionLcode + "') as CV ";
            query = query + " pivot (max (Presents) for Day_V in (" + Query_Pivot + ")) as AvgIncomePerDay ";
            query = query + " order by ExistingCode Asc";

            dt = objdata.RptEmployeeMultipleDetails(query);


            //NFH Check start
            query = "Select NFHDate from NFH_Mst Where CompCode ='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
            query = query + " And convert(datetime,NFHDate,103) >= Convert(datetime,'" + FromDate + "',103) ";
            query = query + " And convert(datetime,NFHDate,103) <= Convert(datetime,'" + ToDate + "',103)  ";
            query = query + " Order by NFHDate Asc";

            DataTable DT_NH = new DataTable();

            DT_NH = objdata.RptEmployeeMultipleDetails(query);

            if (DT_NH.Rows.Count != 0)
            {
                for (int ih = 0; ih < DT_NH.Rows.Count; ih++)
                {
                    DateTime dayy = Convert.ToDateTime(DT_NH.Rows[ih]["NFHDate"].ToString());

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        string DOJ_Date_Str = "";
                        if (dt.Rows[i]["DOJ"].ToString() != "")
                        {
                            DOJ_Date_Str = dt.Rows[i]["DOJ"].ToString();
                        }
                        else
                        {
                            DOJ_Date_Str = "";
                        }
                        if (DOJ_Date_Str != "")
                        {
                            Query_Date_Check = Convert.ToDateTime(dayy.Date.ToString());
                            DOJ_Date_Check_Emp = Convert.ToDateTime(DOJ_Date_Str.ToString());

                            if (DOJ_Date_Check_Emp <= Query_Date_Check)
                            {
                                if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "P")
                                {
                                    dt.Rows[i]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "NH" + "</b></span>";
                                }

                                if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "P/A")
                                {
                                    dt.Rows[i]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "NH" + "</b></span>";
                                }

                                if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "A")
                                {
                                    dt.Rows[i]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "NH" + "</b></span>";
                                }

                                if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/X")
                                {
                                    dt.Rows[i]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "NH" + "</b></span>";
                                }

                                if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/H")
                                {
                                    dt.Rows[i]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "NH" + "</b></span>";
                                }

                                if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/A")
                                {
                                    dt.Rows[i]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "NH" + "</b></span>";
                                }
                            }
                            else
                            {
                                dt.Rows[i]["" + dayy.Day.ToString() + ""] = "";
                            }
                        }
                    }
                }
            }

            //NFH Check End

            for (int i = 0; i < dt.Rows.Count; i++)
            {

                AutoDTable.NewRow();
                AutoDTable.Rows.Add();

                string MachineID = dt.Rows[i]["MachineID"].ToString();
                MacID = MachineID;
                int DT_Row = AutoDTable.Rows.Count - 1;
                AutoDTable.Rows[DT_Row]["SNo"] = (Convert.ToDecimal(i) + Convert.ToDecimal(1)).ToString();
                AutoDTable.Rows[DT_Row]["DeptName"] = dt.Rows[i]["DeptName"].ToString();
                AutoDTable.Rows[DT_Row]["MachineID"] = dt.Rows[i]["MachineID"].ToString();
                AutoDTable.Rows[DT_Row]["ExistingCode"] = dt.Rows[i]["ExistingCode"].ToString();
                AutoDTable.Rows[DT_Row]["FirstName"] = dt.Rows[i]["FirstName"].ToString();
                AutoDTable.Rows[DT_Row]["Category"] = dt.Rows[i]["Category"].ToString();
                AutoDTable.Rows[DT_Row]["SubCategory"] = dt.Rows[i]["SubCategory"].ToString();

                if (AutoDTable.Rows[DT_Row]["MachineID"].ToString() == "1246")
                {

                }

                string Emp_WH = dt.Rows[i]["WeekOff"].ToString();

                string DOJ_Date_Str = "";

                if (dt.Rows[i]["DOJ"].ToString() != "")
                {
                    DOJ_Date_Str = dt.Rows[i]["DOJ"].ToString();
                }
                else
                {
                    DOJ_Date_Str = "";
                }

                daycount = (int)((Date2 - date1).TotalDays);
                daysAdded = 0;

                while (daycount >= 0)
                {
                    DateTime dayy = Convert.ToDateTime(date1.AddDays(daysAdded).ToShortDateString());

                    //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "X")
                    //{
                    //    dt.Rows[i]["" + dayy.Day.ToString() + ""] = "P";
                    //}

                    //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "H")
                    //{
                    //    dt.Rows[i]["" + dayy.Day.ToString() + ""] = "P/A";
                    //}

                    if (DOJ_Date_Str != "")
                    {
                        Query_Date_Check = Convert.ToDateTime(dayy.Date.ToString());
                        DOJ_Date_Check_Emp = Convert.ToDateTime(DOJ_Date_Str.ToString());
                        if (DOJ_Date_Check_Emp <= Query_Date_Check)
                        {
                            //AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString();
                            if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "P") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "P" + "</b></span>"; }
                            else if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "A")
                            {
                                AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() + "</b></span>";
                            }
                            else
                            {
                                AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:blue><b>" + dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() + "</b></span>";
                            }

                            //AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString();
                            //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "P") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "P" + "</b></span>"; }
                            //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "P/A") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:black><b>" + "P/A" + "</b></span>"; }

                            //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "A")
                            //{
                            // Check Leave,Permission and OD 

                            DataTable dt_leave = new DataTable();

                            query = " Select * from Leave_Register_Mst where EmpNo='" + dt.Rows[i]["ExistingCode"] + "' and CompCode='" + SessionCcode + "' ";
                            query = query + " And LocCode='" + SessionLcode + "' and LeaveStatus='3' And Convert(datetime,'" + dayy + "',103) between  ";
                            query = query + " Convert(datetime, FromDate,103) And convert(datetime, ToDate,103)";

                            dt_leave = objdata.RptEmployeeMultipleDetails(query);

                            if (dt_leave.Rows.Count != 0)
                            {
                                if (dt_leave.Rows[0]["LeaveType"].ToString() == "Earned Leave")
                                {
                                    if (dt_leave.Rows[0]["TotalDays"].ToString() == "0.5")
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() + "</b></span>";//"P/EL"
                                    }
                                    else
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "EL" + "</b></span>";
                                    }

                                }
                                else if (dt_leave.Rows[0]["LeaveType"].ToString() == "Casual Leave")
                                {
                                    if (dt_leave.Rows[0]["TotalDays"].ToString() == "0.5")
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() + "</b></span>";//"P/CL"
                                    }
                                    else
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "CL" + "</b></span>";
                                    }

                                }
                                else if (dt_leave.Rows[0]["LeaveType"].ToString() == "Compensatory Off")
                                {
                                    if (dt_leave.Rows[0]["TotalDays"].ToString() == "0.5")
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() + "</b></span>";//"P/CO"
                                    }
                                    else
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "CO" + "</b></span>";
                                    }
                                }
                                else if (dt_leave.Rows[0]["LeaveType"].ToString() == "ESI Leave")
                                {
                                    if (dt_leave.Rows[0]["TotalDays"].ToString() == "0.5")
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() + "</b></span>";//"P/ES"
                                    }
                                    else
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "ES" + "</b></span>";
                                    }
                                }
                                else if (dt_leave.Rows[0]["LeaveType"].ToString() == "COVID Leave")
                                {
                                    if (dt_leave.Rows[0]["TotalDays"].ToString() == "0.5")
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() + "</b></span>";
                                    }
                                    else
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "CD" + "</b></span>";
                                    }
                                }
                                else
                                {
                                    if (dt_leave.Rows[0]["TotalDays"].ToString() == "0.5")
                                    {

                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() + "</b></span>";
                                    }
                                    else
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() + "</b></span>";
                                    }
                                }
                            }
                            else
                            {
                                query = "Select * from Onduty_Mst where Convert(datetime,'" + dayy + "',103) between convert(datetime,ONDutyFromDate,103)";
                                query = query + " and convert(datetime,ONDutyToDate,103) and Status='583' and TokenNo='" + dt.Rows[i]["ExistingCode"] + "'";
                                DataTable DT_O = objdata.RptEmployeeMultipleDetails(query);
                                if (DT_O.Rows.Count != 0)
                                {
                                    if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "P" || dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "P/A")
                                    {
                                        if (DT_O.Rows[0]["WorkType"].ToString() == "Work On Holiday")
                                        {
                                            AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:blue><b>" + "P/WOH" + "</b></span>";
                                        }
                                        else if (DT_O.Rows[0]["WorkType"].ToString() == "Work From Home")
                                        {
                                            AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:blue><b>" + "P/WFH" + "</b></span>";
                                        }
                                        else
                                        {
                                            AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:blue><b>" + "P/OD" + "</b></span>";
                                        }

                                    }
                                    else if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "A")
                                    {
                                        if (DT_O.Rows[0]["WorkType"].ToString() == "Work On Holiday")
                                        {
                                            AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:blue><b>" + "WOH" + "</b></span>";
                                        }
                                        else if (DT_O.Rows[0]["WorkType"].ToString() == "Work From Home")
                                        {
                                            AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:blue><b>" + "WFH" + "</b></span>";
                                        }
                                        else
                                        {
                                            AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:blue><b>" + "OD" + "</b></span>";
                                        }
                                    }
                                }
                                else if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "A")
                                {
                                    //AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "A" + "</b></span>";
                                }
                            }
                            //}
                            //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/X") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "WP" + "</b></span>"; }
                            //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/H") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "WP/A" + "</b></span>"; }
                            //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/A") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "WO" + "</b></span>"; }

                            //Manual Entry Leave Check

                        }
                        else
                        {
                            AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "";
                        }
                    }
                    else
                    {
                        if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "P") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "P" + "</b></span>"; }
                        else if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "A")
                        {
                            AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() + "</b></span>";
                        }
                        else
                        {
                            AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:blue><b>" + dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() + "</b></span>";
                        }
                        //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "P") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "P" + "</b></span>"; }
                        //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "P/A") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:black><b>" + "P/A" + "</b></span>"; }
                        //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "A") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "A" + "</b></span>"; }
                        //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/X") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "WH/X" + "</b></span>"; }
                        //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/H") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "WH/H" + "</b></span>"; }
                        //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/A") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "WH/A" + "</b></span>"; }
                    }

                    daycount -= 1;
                    daysAdded += 1;
                }

                //Summary Details

                //Total Present
                //Total Present

                DataTable DT_P = new DataTable();


                if (dt.Rows[i]["Category"].ToString().ToUpper() == "STAFF" || dt.Rows[i]["Category"].ToString().ToUpper() == "MANAGER" ||
                    dt.Rows[i]["Category"].ToString().ToUpper() == "OFFICER" || dt.Rows[i]["Category"].ToString().ToUpper() == "A1")
                {

                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " and B.CatName in ('STAFF','MANAGER','OFFICER') ";
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'  ";
                    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_P.Rows.Count > 0)
                    {
                        AutoDTable.Rows[DT_Row]["P"] = DT_P.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        AutoDTable.Rows[DT_Row]["P"] = "0.00";
                    }

                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " and B.CatName in ('STAFF','MANAGER','OFFICER') ";
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' and A.Present<>1  ";
                    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_P.Rows.Count > 0)
                    {
                        AutoDTable.Rows[DT_Row]["HD_RD"] = DT_P.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        AutoDTable.Rows[DT_Row]["HD_RD"] = "0.00";
                    }
                }
                else
                {
                    //if (SessionLcode == "PRECOT - K" || SessionLcode == "PRECOT - M")
                    //{
                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='Worker' ";
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'  ";
                    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_P.Rows.Count > 0)
                    {
                        AutoDTable.Rows[DT_Row]["P"] = DT_P.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        AutoDTable.Rows[DT_Row]["P"] = "0.00";
                    }

                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' and A.Present<>1  ";
                    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_P.Rows.Count > 0)
                    {
                        AutoDTable.Rows[DT_Row]["HD_RD"] = DT_P.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        AutoDTable.Rows[DT_Row]["HD_RD"] = "0.00";
                    }
                    //}
                    //else
                    //{

                    //    string FD_P = "0";
                    //    string HD_P = "0";

                    //    //Full Day Present   

                    //    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    //    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                    //    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                    //    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    //    DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                    //    if (DT_P.Rows.Count > 0)
                    //    {
                    //        FD_P = DT_P.Rows[0]["Present"].ToString();
                    //    }

                    //    //Half Day Present   

                    //    SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                    //    SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),0)[Present],";
                    //    SSQL = SSQL + " isnull(LEFT(Days, CHARINDEX('.', Days)-1),0) [RD_Day] From (";

                    //    SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                    //    SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                    //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                    //    SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                    //    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                    //    DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                    //    if (DT_P.Rows.Count > 0)
                    //    {
                    //        HD_P = DT_P.Rows[0]["Present"].ToString();
                    //    }


                    //    AutoDTable.Rows[DT_Row]["P"] = (Convert.ToDecimal(FD_P) + Convert.ToDecimal(HD_P)).ToString();
                    //    AutoDTable.Rows[DT_Row]["HD_RD"] = DT_P.Rows[0]["RD_Day"].ToString();
                    //}
                }

                //Total Weekly off Present Day

                DataTable DT_WP = new DataTable();

                if (dt.Rows[i]["Category"].ToString().ToUpper() == "STAFF" || dt.Rows[i]["Category"].ToString().ToUpper() == "MANAGER" ||
                    dt.Rows[i]["Category"].ToString().ToUpper() == "OFFICER" || dt.Rows[i]["Category"].ToString().ToUpper() == "A1")
                {

                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " and B.CatName in ('STAFF','MANAGER','OFFICER') "; 
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_WP = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_WP.Rows.Count > 0)
                    {
                        AutoDTable.Rows[DT_Row]["WP"] = DT_WP.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        AutoDTable.Rows[DT_Row]["WP"] = "0.00";
                    }
                }
                else
                {
                    //if (SessionLcode == "PRECOT - K" || SessionLcode == "PRECOT - M")
                    //{
                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='Worker' ";
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_WP = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_WP.Rows.Count > 0)
                    {
                        AutoDTable.Rows[DT_Row]["WP"] = DT_WP.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        AutoDTable.Rows[DT_Row]["WP"] = "0.00";
                    }
                    //}
                    //else
                    //{
                    //    string FD_WP = "0";
                    //    string HD_WP = "0";

                    //    //Full Day Present   

                    //    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    //    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                    //    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                    //    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    //    DT_WP = objdata.RptEmployeeMultipleDetails(SSQL);

                    //    if (DT_WP.Rows.Count > 0)
                    //    {
                    //        FD_WP = DT_WP.Rows[0]["Present"].ToString();
                    //    }

                    //    //Half Day Present   

                    //    SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                    //    SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),0)[Present] From (";
                    //    SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                    //    SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                    //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                    //    SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                    //    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                    //    DT_WP = objdata.RptEmployeeMultipleDetails(SSQL);

                    //    if (DT_WP.Rows.Count > 0)
                    //    {
                    //        HD_WP = DT_WP.Rows[0]["Present"].ToString();
                    //    }


                    //    AutoDTable.Rows[DT_Row]["WP"] = (Convert.ToDecimal(FD_WP) + Convert.ToDecimal(HD_WP)).ToString();
                    //}
                }

                //Total First Shift Days

                DataTable DT_FS = new DataTable();

                if (dt.Rows[i]["Category"].ToString().ToUpper() == "STAFF" || dt.Rows[i]["Category"].ToString().ToUpper() == "MANAGER" ||
                    dt.Rows[i]["Category"].ToString().ToUpper() == "OFFICER" || dt.Rows[i]["Category"].ToString().ToUpper() == "A1")
                {
                    SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " and B.CatName in ('STAFF','MANAGER','OFFICER') ";
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' And A.Shift in ('GENERAL','SHIFT1','SHIFT4','No Shift') ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_FS.Rows.Count > 0)
                    {
                        AutoDTable.Rows[DT_Row]["FS"] = DT_FS.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        AutoDTable.Rows[DT_Row]["FS"] = "0.00";
                    }
                }
                else
                {

                    //if (SessionLcode == "PRECOT - K" || SessionLcode == "PRECOT - M")
                    //{
                    SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='Worker' ";
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' And A.Shift in ('GENERAL','SHIFT1','SHIFT4','No Shift') ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_FS.Rows.Count > 0)
                    {
                        AutoDTable.Rows[DT_Row]["FS"] = DT_FS.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        AutoDTable.Rows[DT_Row]["FS"] = "0.00";
                    }
                    //}
                    //else
                    //{
                    //    string FD_FS = "0";
                    //    string HD_FS = "0";

                    //    //Full Day Present
                    //    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    //    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                    //    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                    //    SSQL = SSQL + " And A.Shift in('GENERAL','SHIFT1','SHIFT4','No Shift') ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    //    DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                    //    if (DT_FS.Rows.Count > 0)
                    //    {
                    //        FD_FS = DT_FS.Rows[0]["Present"].ToString();
                    //    }

                    //    //Half Day Present   

                    //    SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                    //    SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),'0.00')[Present] From (";
                    //    SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                    //    SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                    //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                    //    SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                    //    SSQL = SSQL + " And A.Shift in('GENERAL','SHIFT1','SHIFT4','No Shift') ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                    //    DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                    //    if (DT_FS.Rows.Count > 0)
                    //    {
                    //        HD_FS = DT_FS.Rows[0]["Present"].ToString();
                    //    }


                    //    AutoDTable.Rows[DT_Row]["FS"] = (Convert.ToDecimal(FD_FS) + Convert.ToDecimal(HD_FS)).ToString();
                    //}
                }

                //Total Second Shift Days

                DataTable DT_SS = new DataTable();

                if (dt.Rows[i]["Category"].ToString().ToUpper() == "STAFF" || dt.Rows[i]["Category"].ToString().ToUpper() == "MANAGER" ||
                    dt.Rows[i]["Category"].ToString().ToUpper() == "OFFICER" || dt.Rows[i]["Category"].ToString().ToUpper() == "A1")
                {
                    SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " and B.CatName in ('STAFF','MANAGER','OFFICER') "; 
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' And A.Shift='SHIFT2' ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_SS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_SS.Rows.Count > 0)
                    {
                        AutoDTable.Rows[DT_Row]["SS"] = DT_SS.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        AutoDTable.Rows[DT_Row]["SS"] = "0.00";
                    }
                }
                else
                {

                    //if (SessionLcode == "PRECOT - K" || SessionLcode == "PRECOT - M")
                    //{
                    SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='Worker' ";
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' And A.Shift='SHIFT2' ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_SS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_SS.Rows.Count > 0)
                    {
                        AutoDTable.Rows[DT_Row]["SS"] = DT_SS.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        AutoDTable.Rows[DT_Row]["SS"] = "0.00";
                    }
                    //}
                    //else
                    //{
                    //    string FD_SS = "0";
                    //    string HD_SS = "0";

                    //    //Full Day Present   

                    //    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    //    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                    //    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' and A.Shift='SHIFT2' ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    //    DT_SS = objdata.RptEmployeeMultipleDetails(SSQL);

                    //    if (DT_SS.Rows.Count > 0)
                    //    {
                    //        FD_SS = DT_SS.Rows[0]["Present"].ToString();
                    //    }

                    //    //Half Day Present   

                    //    SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                    //    SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),'0.00') [Present] From (";
                    //    SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                    //    SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                    //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                    //    SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' and A.Shift='SHIFT2' ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                    //    DT_SS = objdata.RptEmployeeMultipleDetails(SSQL);

                    //    if (DT_SS.Rows.Count > 0)
                    //    {
                    //        HD_SS = DT_SS.Rows[0]["Present"].ToString();
                    //    }

                    //    AutoDTable.Rows[DT_Row]["SS"] = (Convert.ToDecimal(FD_SS) + Convert.ToDecimal(HD_SS)).ToString();
                    //}
                }


                //Total Third Shift Days

                DataTable DT_TS = new DataTable();

                if (dt.Rows[i]["Category"].ToString().ToUpper() == "STAFF" || dt.Rows[i]["Category"].ToString().ToUpper() == "MANAGER" ||
                    dt.Rows[i]["Category"].ToString().ToUpper() == "OFFICER" || dt.Rows[i]["Category"].ToString().ToUpper() == "A1")
                {
                    SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " and B.CatName in ('STAFF','MANAGER','OFFICER') "; 
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' And A.Shift in ('SHIFT3','SHIFT5') ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_TS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_TS.Rows.Count > 0)
                    {
                        AutoDTable.Rows[DT_Row]["TS"] = DT_TS.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        AutoDTable.Rows[DT_Row]["TS"] = "0.00";
                    }
                }
                else
                {
                    if (SessionLcode == "PRECOT - K")
                    {
                        SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='Worker' ";
                        SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' And A.Shift in ('SHIFT3','SHIFT5') ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_TS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_TS.Rows.Count > 0)
                        {
                            AutoDTable.Rows[DT_Row]["TS"] = DT_TS.Rows[0]["Present"].ToString();
                        }
                        else
                        {
                            AutoDTable.Rows[DT_Row]["TS"] = "0.00";
                        }
                    }
                    else
                    {
                        string FD_TS = "0";
                        string HD_TS = "0";

                        //Full Day Present   

                        SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='Worker' ";
                        SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                        SSQL = SSQL + " And A.Shift in('SHIFT3','SHIFT5') ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_TS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_TS.Rows.Count > 0)
                        {
                            FD_TS = DT_TS.Rows[0]["Present"].ToString();
                        }

                        //Half Day Present   

                        SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                        SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),'0.00')[Present] From (";
                        SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='Worker' ";
                        SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                        SSQL = SSQL + " And A.Shift in('SHIFT3','SHIFT5') ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                        DT_TS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_TS.Rows.Count > 0)
                        {
                            HD_TS = DT_TS.Rows[0]["Present"].ToString();
                        }

                        AutoDTable.Rows[DT_Row]["TS"] = (Convert.ToDecimal(FD_TS) + Convert.ToDecimal(HD_TS)).ToString();
                    }
                }


                //Total OnDuty----------------------------------------------------------------------------------------------------------

                DataTable DT_OD = new DataTable();

                string FD_OD = "0";
                string HD_OD = "0";

                SSQL = " Select isnull(Sum(Cast(Days as Decimal(18,2))),'0.00')[OD_Days] from OnDuty_Mst A ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.TokenNo and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3'  ";
                SSQL = SSQL + " And A.TokenNo='" + dt.Rows[i]["ExistingCode"].ToString() + "' And (WorkType='OnDuty' or WorkType='ON Duty') and Days<>'0' ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                DT_OD = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_OD.Rows.Count > 0)
                {
                    FD_OD = DT_OD.Rows[0]["OD_Days"].ToString();
                }

                SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), Cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8 ";
                SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),'0.00')[Present] From (";
                SSQL = SSQL + " Select Sum(cast(A.Total_Hrs as decimal(18,2))) Hrs, cast((Sum(cast(A.Total_Hrs as decimal(18,2)))/8) as decimal(18,2)) as Days ";
                SSQL = SSQL + " From OnDuty_Mst A Inner join Employee_Mst B on B.ExistingCode=A.TokenNo and B.CompCode=A.CompCode And B.LocCode=A.LocCode";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3' ";
                SSQL = SSQL + " And A.TokenNo='" + dt.Rows[i]["ExistingCode"].ToString() + "' And (WorkType='OnDuty' or WorkType='ON Duty') and Days='0' ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ) as p";

                DT_OD = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_OD.Rows.Count > 0)
                {
                    HD_OD = DT_OD.Rows[0]["Present"].ToString();
                }

                AutoDTable.Rows[DT_Row]["OD"] = (Convert.ToDecimal(FD_OD) + Convert.ToDecimal(HD_OD)).ToString();

                //----------------------------------------------------------------------------------------------------------


                //All Leave Types

                DataTable DT_LV = new DataTable();

                AutoDTable.Rows[DT_Row]["CO"] = "0.00";
                AutoDTable.Rows[DT_Row]["CL"] = "0.00";
                AutoDTable.Rows[DT_Row]["EL"] = "0.00";
                AutoDTable.Rows[DT_Row]["ESL"] = "0.00";
                AutoDTable.Rows[DT_Row]["LOP"] = "0.00";
                AutoDTable.Rows[DT_Row]["PL"] = "0.00";
                AutoDTable.Rows[DT_Row]["LTA"] = "0.00";
                AutoDTable.Rows[DT_Row]["ALW"] = "0.00";
                AutoDTable.Rows[DT_Row]["LOD"] = "0.00";
                AutoDTable.Rows[DT_Row]["NW"] = "0.00";
                AutoDTable.Rows[DT_Row]["SU"] = "0.00";

                SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                SSQL = SSQL + " And EmpNo='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                SSQL = SSQL + " Group by LOP ";

                DT_LV = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_LV.Rows.Count > 0)
                {
                    for (int l = 0; l < DT_LV.Rows.Count; l++)
                    {
                        if (DT_LV.Rows[l]["LOP"].ToString() == "CO")
                        {
                            AutoDTable.Rows[DT_Row]["CO"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        }
                        else if (DT_LV.Rows[l]["LOP"].ToString() == "CL")
                        {
                            AutoDTable.Rows[DT_Row]["CL"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        }
                        else if (DT_LV.Rows[l]["LOP"].ToString() == "EL")
                        {
                            AutoDTable.Rows[DT_Row]["EL"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        }
                        else if (DT_LV.Rows[l]["LOP"].ToString() == "ESL")
                        {
                            AutoDTable.Rows[DT_Row]["ESL"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        }
                        else if (DT_LV.Rows[l]["LOP"].ToString() == "LOP")
                        {
                            AutoDTable.Rows[DT_Row]["LOP"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        }
                        else if (DT_LV.Rows[l]["LOP"].ToString() == "PL")
                        {
                            AutoDTable.Rows[DT_Row]["PL"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        }
                        else if (DT_LV.Rows[l]["LOP"].ToString() == "LTA")
                        {
                            AutoDTable.Rows[DT_Row]["LTA"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        }
                        else if (DT_LV.Rows[l]["LOP"].ToString() == "ALW")
                        {
                            AutoDTable.Rows[DT_Row]["ALW"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        }
                        else if (DT_LV.Rows[l]["LOP"].ToString() == "NW")
                        {
                            AutoDTable.Rows[DT_Row]["NW"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        }
                        else if (DT_LV.Rows[l]["LOP"].ToString() == "LOD")
                        {
                            AutoDTable.Rows[DT_Row]["LOD"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        }
                        else if (DT_LV.Rows[l]["LOP"].ToString() == "SU")
                        {
                            AutoDTable.Rows[DT_Row]["SU"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        }
                    }
                }


                //Total Absent-----------------------------------------------------
                DataTable DT_Q_DOJ = new DataTable();

                string FMDate_DOJ = date1.ToString("dd/MM/yyyy");

                SSQL = "Select * from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " And EmpNo='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                SSQL = SSQL + " And DATENAME(MM,DOJ)=DATENAME(MM,Convert(Date,'" + FMDate_DOJ + "',105)) And YEAR(DOJ)=YEAR(Convert(Date,'" + FMDate_DOJ + "',105))";

                DT_Q_DOJ = objdata.RptEmployeeMultipleDetails(SSQL);

                DataTable DT_A = new DataTable();
                DateTime Date1_A = Convert.ToDateTime(date1);
                DateTime Date2_A = Convert.ToDateTime(Date2);

                if (DT_Q_DOJ.Rows.Count > 0)
                {
                    Date1_A = Convert.ToDateTime(DT_Q_DOJ.Rows[0]["DOJ"].ToString());
                }

                int daycount_A = (int)((Date2_A - Date1_A).TotalDays);
                int daysAdded_A = daycount_A + 1;

                string Final_Total_Days = "0";
                string Final_Absent_Days = "0";
                string Total_Leave_And_OD_Days = "0";
                string Total_Present_Days = AutoDTable.Rows[DT_Row]["P"].ToString();
                Final_Total_Days = daysAdded_A.ToString();

                SSQL = " Select Sum(isnull(P.OD_Days,0)) as OD_Days,Sum(isnull(P.WeekOff,0)) as [WeekOff],Sum(isnull(P.LeaveDays,0)) as [LeaveDays] From (";

                SSQL = SSQL + " Select isnull(Sum(Cast(Days as Decimal(18,2))),'0.00')[OD_Days],0[WeekOff],0[LeaveDays] from OnDuty_Mst A ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.TokenNo and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3'  ";
                SSQL = SSQL + " And A.TokenNo='" + dt.Rows[i]["ExistingCode"].ToString() + "' And (WorkType='OnDuty' or WorkType='ON Duty') and Days<>'0' ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                SSQL = SSQL + " UNION ALL";

                SSQL = SSQL + " Select 0 [OD_Days],isnull(Count(*),0)[WeekOff],0[LeaveDays] from LogTime_Days A ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' ";
                SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + DOJ_Date_Str + "',103) ";

                SSQL = SSQL + " UNION ALL ";

                SSQL = SSQL + " Select 0 [OD_Days],0[WeekOff],Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                SSQL = SSQL + " Where CompCode='" + SessionCcode + "' and  Loccode='" + SessionLcode + "' ";
                SSQL = SSQL + " And LeaveStatus='3' and ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' ";
                SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103)  ";
                SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And LeaveType <> 'Weekly Off'";
                SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103)";

                SSQL = SSQL + " UNION ALL ";

                SSQL = SSQL + " Select 0 [OD_Days],0[WeekOff],Isnull(Count(*),'0')[LeaveDays] from NFH_Mst A ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) <= CONVERT(datetime,'" + ToDate + "',103)";
                SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + DOJ_Date_Str + "',103))P ";

                DT_A = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_A.Rows.Count > 0)
                {
                    Total_Leave_And_OD_Days = (Convert.ToDecimal(DT_A.Rows[0]["LeaveDays"].ToString()) + Convert.ToDecimal(DT_A.Rows[0]["OD_Days"].ToString())).ToString();
                    Total_Leave_And_OD_Days = (Convert.ToDecimal(Total_Leave_And_OD_Days) + Convert.ToDecimal(DT_A.Rows[0]["WeekOff"].ToString())).ToString();
                }
                Final_Absent_Days = (Convert.ToDecimal(Final_Total_Days) - (Convert.ToDecimal(Total_Leave_And_OD_Days) + Convert.ToDecimal(Total_Present_Days))).ToString();
                if (Convert.ToDecimal(Final_Absent_Days) <= 0)
                {
                    Final_Absent_Days = "0";
                }
                AutoDTable.Rows[DT_Row]["A"] = Final_Absent_Days;


                //-----------------------------------------------------------------


                //Total Holiday(NFH)

                DataTable DT_NFH = new DataTable();

                SSQL = " Select Isnull(Count(*),'0')[NFH] from NFH_Mst A ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + DOJ_Date_Str + "',103)";

                DT_NFH = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_NFH.Rows.Count > 0)
                {
                    AutoDTable.Rows[DT_Row]["H"] = DT_NFH.Rows[0]["NFH"].ToString();
                }
                else
                {
                    AutoDTable.Rows[DT_Row]["H"] = "0.00";
                }


                //Total Weekly Off

                DataTable DT_WO = new DataTable();

                SSQL = " Select isnull(Count(*),0)[WeekOff] from LogTime_Days A ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' ";
                SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + DOJ_Date_Str + "',103) ";
                SSQL = SSQL + " And A.Attn_Date_Str Not in (";
                SSQL = SSQL + " Select Convert(varchar(20),NFHDate,103) NFH_Date from NFH_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                SSQL = SSQL + " And CONVERT(datetime,NFHDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                SSQL = SSQL + " And CONVERT(datetime,NFHDate,105) <= CONVERT(datetime,'" + ToDate + "',103))";

                DT_WO = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_WO.Rows.Count > 0)
                {
                    AutoDTable.Rows[DT_Row]["WO"] = DT_WO.Rows[0]["WeekOff"].ToString();
                }
                else
                {
                    AutoDTable.Rows[DT_Row]["WO"] = "0.00";
                }

                //Total Permission

                DataTable DT_PM = new DataTable();

                SSQL = " Select Isnull(Sum(Permin),'0.00')[Permission] from MstPermission ";
                SSQL = SSQL + " Where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "'  And Status='3' ";
                SSQL = SSQL + " And EmpNo='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                SSQL = SSQL + " And CONVERT(datetime,FDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,FDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,TDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,TDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                DT_PM = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_PM.Rows.Count > 0)
                {
                    AutoDTable.Rows[DT_Row]["PM"] = DT_PM.Rows[0]["Permission"].ToString();
                }
                else
                {
                    AutoDTable.Rows[DT_Row]["PM"] = "0.00";
                }


                //Total Holiday Present


                DataTable DT_HP = new DataTable();

                SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A  ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                SSQL = SSQL + " Inner join NFH_Mst C on C.CompCode=A.CompCode And C.LocCode=A.LocCode ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) = CONVERT(datetime,C.NFHDate,103) ";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                DT_HP = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_HP.Rows.Count > 0)
                {
                    AutoDTable.Rows[DT_Row]["HP"] = DT_HP.Rows[0]["Present"].ToString();
                }
                else
                {
                    AutoDTable.Rows[DT_Row]["HP"] = "0.00";
                }

                //Total Work on Holdiay

                DataTable DT_WOH = new DataTable();

                SSQL = " Select isnull(Sum(Cast(Days as Decimal(18,2))),'0.00')[WOH] From OnDuty_Mst A ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3' ";
                SSQL = SSQL + " And A.TokenNo='" + dt.Rows[i]["ExistingCode"].ToString() + "' And WorkType='Work On Holiday' ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                DT_WOH = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_WOH.Rows.Count > 0)
                {
                    AutoDTable.Rows[DT_Row]["WOH"] = DT_WOH.Rows[0]["WOH"].ToString();
                }
                else
                {
                    AutoDTable.Rows[DT_Row]["WOH"] = "0.00";
                }


                //Total OT Hour

                DataTable DT_OT = new DataTable();

                SSQL = " Select Isnull(Sum(Cast(OTHrs as decimal(18,2))),'0.00')[OT_Hr] from OTHours where CCode='" + SessionCcode + "'  ";
                SSQL = SSQL + " And LCode='" + SessionLcode + "' And Status='3' And TokenNo='" + dt.Rows[i]["ExistingCode"].ToString() + "' ";
                SSQL = SSQL + " And CONVERT(datetime,TranDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,TranDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                DT_OT = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_OT.Rows.Count > 0)
                {
                    AutoDTable.Rows[DT_Row]["OTH"] = DT_OT.Rows[0]["OT_Hr"].ToString();
                }
                else
                {
                    AutoDTable.Rows[DT_Row]["OTH"] = "0.00";
                }

                //Total Work Hour

                //Total Extra Hour

                DataTable DT_EW = new DataTable();

                SSQL = " Select isnull(Sum(Cast(Total_hrs as Decimal(18,2))),'0.00')[WH] From OnDuty_Mst A ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3' ";
                SSQL = SSQL + " And A.TokenNo='" + dt.Rows[i]["ExistingCode"].ToString() + "' And WorkType='Extra Hours' ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                DT_EW = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_EW.Rows.Count > 0)
                {
                    AutoDTable.Rows[DT_Row]["WH"] = DT_EW.Rows[0]["WH"].ToString();
                }
                else
                {
                    AutoDTable.Rows[DT_Row]["WH"] = "0.00";
                }



            }

            if (AutoDTable.Rows.Count != 0)
            {
                grid.DataSource = AutoDTable;
                grid.DataBind();
                string attachment = "attachment;filename=Day_Attendance_Between_Dates_" + Convert.ToDateTime(DateTime.Now).ToString("mmss") + ".xls";
                Response.ClearContent();
                Response.AddHeader("content-disposition", attachment);
                Response.ContentType = "application/ms-excel";
                grid.HeaderStyle.Font.Bold = true;
                System.IO.StringWriter stw = new System.IO.StringWriter();
                HtmlTextWriter htextw = new HtmlTextWriter(stw);
                grid.RenderControl(htextw);

                Response.Write("<table><tr Font-Bold='true'><td colspan='13' align='center'><a style=\"font-weight:bold;align='center'\">PREMIER LIMITED</a></td></tr></table>");
                Response.Write("<table><tr Font-Bold='true'><td colspan='13' align='center'><a style=\"font-weight:bold;align='center'\">" + SessionLcode + "</a></td></tr></table>");
                Response.Write("<table><tr Font-Bold='true'><td colspan='13' align='center'><a style=\"font-weight:bold;align='center'\">Day Attendance Between Dates Report on " + FromDate + " To " + ToDate + "</a></td></tr></table>");

                Response.Write(stw.ToString());

                Response.Write("<table><tr></tr><tr></tr><tr></tr></table>");

                Response.Write("<table border='1'>");
                Response.Write("<tr Font-Bold='true'><td>P</td><td>Present</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>HD/RD</td><td>Half Day / RoundOff Day</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>WP</td><td>Weekly off Present Day</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>FS</td><td>First Shift Days</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>SS</td><td>Second Shift Days</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>TS</td><td>Third Shift Days</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>OD</td><td>OnDuty</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>CO</td><td>Compensatory Off</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>CL</td><td>Casual Leave</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>EL</td><td>Earned Leave</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>A</td><td>Absent</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>ESL</td><td>ESI Leave</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>H</td><td>Holiday</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>WO</td><td>Weekly Off</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>PM</td><td>Permission</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>HP</td><td>Holiday Present</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>WOH</td><td>Work On Holiday</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>LOP</td><td>Loss Of Pay</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>OTH</td><td>OverTime Hours</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>PL</td><td>Personal Leave</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>LTA</td><td>LTA Leave</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>ALW</td><td>ALW Leave</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>LOD</td><td>Lay Off Day</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>NW</td><td>No Work</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>WH</td><td>Work Hour(Extra Hours)</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>SU</td><td>Suspension Day</td></tr>");
                Response.Write("</table>");


                Response.End();
                Response.Clear();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('No More Records..');", true);
            }
        }
        catch (Exception ex)
        {
            string dd = MacID;
        }
    }

    private void Between_Date_Query_Output_04122023()
    {
        string MacID = "";
        try
        {
            string TableName = "";

            if (Status == "Pending")
            {
                TableName = "Employee_Mst_New_Emp";
            }

            else
            {
                TableName = "Employee_Mst";
            }

            double Total_Time_get;
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            DataTable mLocalDS = new DataTable();

            AutoDTable.Columns.Add("SNo");
            AutoDTable.Columns.Add("DeptName");
            AutoDTable.Columns.Add("MachineID");
            AutoDTable.Columns.Add("ExistingCode");
            AutoDTable.Columns.Add("FirstName");
            AutoDTable.Columns.Add("Category");
            AutoDTable.Columns.Add("SubCategory");

            date1 = Convert.ToDateTime(FromDate);
            string dat = ToDate;
            Date2 = Convert.ToDateTime(dat);

            DateTime Query_Date_Check = new DateTime();
            DateTime DOJ_Date_Check_Emp = new DateTime();

            int daycount = (int)((Date2 - date1).TotalDays);
            int daysAdded = 0;
            string Query_header = "";
            string Query_Pivot = "";
            while (daycount >= 0)
            {
                DateTime dayy = Convert.ToDateTime(date1.AddDays(daysAdded).ToShortDateString());
                //string day1=string.Format("{MM/dd/yyyy}",date1.AddDays(daysAdded));
                AutoDTable.Columns.Add(Convert.ToString(dayy.Day.ToString()));

                if (daysAdded == 0)
                {
                    Query_header = "isnull([" + dayy.Day.ToString() + "],'A') as [" + dayy.Day.ToString() + "]";
                    Query_Pivot = "[" + dayy.Day.ToString() + "]";
                }
                else
                {
                    Query_header = Query_header + ",isnull([" + dayy.Day.ToString() + "],'A') as [" + dayy.Day.ToString() + "]";
                    Query_Pivot = Query_Pivot + ",[" + dayy.Day.ToString() + "]";
                }
                daycount -= 1;
                daysAdded += 1;
            }

            AutoDTable.Columns.Add("P");
            AutoDTable.Columns.Add("HD_RD");
            AutoDTable.Columns.Add("WP");
            AutoDTable.Columns.Add("FS");
            AutoDTable.Columns.Add("SS");
            AutoDTable.Columns.Add("TS");
            AutoDTable.Columns.Add("OD");
            AutoDTable.Columns.Add("CO");
            AutoDTable.Columns.Add("CL");
            AutoDTable.Columns.Add("EL");
            AutoDTable.Columns.Add("A");
            AutoDTable.Columns.Add("ESL");
            AutoDTable.Columns.Add("H");
            AutoDTable.Columns.Add("WO");
            AutoDTable.Columns.Add("PM");
            AutoDTable.Columns.Add("HP");
            AutoDTable.Columns.Add("WOH");
            AutoDTable.Columns.Add("LOP");
            AutoDTable.Columns.Add("OTH");
            AutoDTable.Columns.Add("PL");
            AutoDTable.Columns.Add("LTA");
            AutoDTable.Columns.Add("ALW");
            AutoDTable.Columns.Add("LOD");
            AutoDTable.Columns.Add("NW");
            AutoDTable.Columns.Add("WH");
            AutoDTable.Columns.Add("SU");

            string query = "";

            query = "Select DeptName,MachineID,ExistingCode,FirstName,CatName[Category],Wages,SubSection_Name[SubCategory],DOJ,WeekOff," + Query_header + " from ( ";
            query = query + " Select EM.DeptName,EM.MachineID,EM.ExistingCode,EM.FirstName,EM.CatName,EM.Wages,EM.SubSection_Name,EM.DOJ,EM.WeekOff,";
            query = query + " DATENAME(dd, Attn_Date) as Day_V,isnull(LD.Attn_Status,'')[Presents] From LogTime_Days LD  ";

            //query = query + " (Case when EM.DOJ > LD.Attn_Date then '' when Datename(weekday,LD.Attn_Date)=EM.WeekOff then (CASE WHEN LD.Present = 1.0 THEN 'WH/X' WHEN LD.Present = 0.5 THEN 'WH/H' else 'WH/A' End) ";
            //query = query + " else (CASE WHEN LD.Present = 1.0 THEN 'X' WHEN LD.Present = 0.5 THEN 'H' else 'A' End) end) as Presents ";

            query = query + " Inner join " + TableName + " EM on EM.LocCode=LD.LocCode And EM.CompCode=LD.CompCode And EM.ExistingCode=LD.ExistingCode ";
            query = query + " Where LD.LocCode='" + SessionLcode + "' ";
            query = query + " And CONVERT(datetime,LD.Attn_Date,103) >= CONVERT(datetime,'" + FromDate + "',103)  And IsActive = 'Yes' ";
            query = query + " And CONVERT(datetime,LD.Attn_Date,103) <= CONVERT(datetime,'" + ToDate + "',103) ";

            if (SessionUserType_1 == "SuperSystemAdmin")
            {
                query = query + " and Eligible_PF='1'";
            }

            if (TokenNo != "")
            {
                query = query + " And LD.ExistingCode='" + TokenNo + "' And EM.ExistingCode='" + TokenNo + "'";
            }

            if (WagesType != "-Select-")
            {
                query = query + " And EM.Wages='" + WagesType + "'";
                query = query + " And LD.Wages='" + WagesType + "'";
            }

            if (Division != "-Select-")
            {
                query = query + " And EM.Division = '" + Division + "'";
            }

            query = query + " And EM.LocCode='" + SessionLcode + "') as CV ";
            query = query + " pivot (max (Presents) for Day_V in (" + Query_Pivot + ")) as AvgIncomePerDay ";
            query = query + " order by ExistingCode Asc";

            dt = objdata.RptEmployeeMultipleDetails(query);


            //NFH Check start
            query = "Select NFHDate from NFH_Mst Where CompCode ='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
            query = query + " And convert(datetime,NFHDate,103) >= Convert(datetime,'" + FromDate + "',103) ";
            query = query + " And convert(datetime,NFHDate,103) <= Convert(datetime,'" + ToDate + "',103)  ";
            query = query + " Order by NFHDate Asc";

            DataTable DT_NH = new DataTable();

            DT_NH = objdata.RptEmployeeMultipleDetails(query);

            if (DT_NH.Rows.Count != 0)
            {
                for (int ih = 0; ih < DT_NH.Rows.Count; ih++)
                {
                    DateTime dayy = Convert.ToDateTime(DT_NH.Rows[ih]["NFHDate"].ToString());

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        string DOJ_Date_Str = "";
                        if (dt.Rows[i]["DOJ"].ToString() != "")
                        {
                            DOJ_Date_Str = dt.Rows[i]["DOJ"].ToString();
                        }
                        else
                        {
                            DOJ_Date_Str = "";
                        }
                        if (DOJ_Date_Str != "")
                        {
                            Query_Date_Check = Convert.ToDateTime(dayy.Date.ToString());
                            DOJ_Date_Check_Emp = Convert.ToDateTime(DOJ_Date_Str.ToString());

                            if (DOJ_Date_Check_Emp <= Query_Date_Check)
                            {
                                if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "P")
                                {
                                    dt.Rows[i]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "NH" + "</b></span>";
                                }

                                if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "P/A")
                                {
                                    dt.Rows[i]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "NH" + "</b></span>";
                                }

                                if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "A")
                                {
                                    dt.Rows[i]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "NH" + "</b></span>";
                                }

                                if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/X")
                                {
                                    dt.Rows[i]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "NH" + "</b></span>";
                                }

                                if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/H")
                                {
                                    dt.Rows[i]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "NH" + "</b></span>";
                                }

                                if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/A")
                                {
                                    dt.Rows[i]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "NH" + "</b></span>";
                                }
                            }
                            else
                            {
                                dt.Rows[i]["" + dayy.Day.ToString() + ""] = "";
                            }
                        }
                    }
                }
            }

            //NFH Check End

            for (int i = 0; i < dt.Rows.Count; i++)
            {

                AutoDTable.NewRow();
                AutoDTable.Rows.Add();

                string MachineID = dt.Rows[i]["MachineID"].ToString();
                MacID = MachineID;
                int DT_Row = AutoDTable.Rows.Count - 1;
                AutoDTable.Rows[DT_Row]["SNo"] = (Convert.ToDecimal(i) + Convert.ToDecimal(1)).ToString();
                AutoDTable.Rows[DT_Row]["DeptName"] = dt.Rows[i]["DeptName"].ToString();
                AutoDTable.Rows[DT_Row]["MachineID"] = dt.Rows[i]["MachineID"].ToString();
                AutoDTable.Rows[DT_Row]["ExistingCode"] = dt.Rows[i]["ExistingCode"].ToString();
                AutoDTable.Rows[DT_Row]["FirstName"] = dt.Rows[i]["FirstName"].ToString();
                AutoDTable.Rows[DT_Row]["Category"] = dt.Rows[i]["Category"].ToString();
                AutoDTable.Rows[DT_Row]["SubCategory"] = dt.Rows[i]["SubCategory"].ToString();

                if (AutoDTable.Rows[DT_Row]["MachineID"].ToString() == "1246")
                {

                }

                string Emp_WH = dt.Rows[i]["WeekOff"].ToString();

                string DOJ_Date_Str = "";

                if (dt.Rows[i]["DOJ"].ToString() != "")
                {
                    DOJ_Date_Str = dt.Rows[i]["DOJ"].ToString();
                }
                else
                {
                    DOJ_Date_Str = "";
                }

                daycount = (int)((Date2 - date1).TotalDays);
                daysAdded = 0;

                while (daycount >= 0)
                {
                    DateTime dayy = Convert.ToDateTime(date1.AddDays(daysAdded).ToShortDateString());

                    //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "X")
                    //{
                    //    dt.Rows[i]["" + dayy.Day.ToString() + ""] = "P";
                    //}

                    //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "H")
                    //{
                    //    dt.Rows[i]["" + dayy.Day.ToString() + ""] = "P/A";
                    //}

                    if (DOJ_Date_Str != "")
                    {
                        Query_Date_Check = Convert.ToDateTime(dayy.Date.ToString());
                        DOJ_Date_Check_Emp = Convert.ToDateTime(DOJ_Date_Str.ToString());
                        if (DOJ_Date_Check_Emp <= Query_Date_Check)
                        {
                            //AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString();
                            if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "P") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "P" + "</b></span>"; }
                            else if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "A")
                            {
                                AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() + "</b></span>";
                            }
                            else
                            {
                                AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:blue><b>" + dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() + "</b></span>";
                            }

                            //AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString();
                            //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "P") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "P" + "</b></span>"; }
                            //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "P/A") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:black><b>" + "P/A" + "</b></span>"; }

                            //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "A")
                            //{
                            // Check Leave,Permission and OD 

                            DataTable dt_leave = new DataTable();

                            query = " Select * from Leave_Register_Mst where EmpNo='" + dt.Rows[i]["ExistingCode"] + "' and CompCode='" + SessionCcode + "' ";
                            query = query + " And LocCode='" + SessionLcode + "' and LeaveStatus='3' And Convert(datetime,'" + dayy + "',103) between  ";
                            query = query + " Convert(datetime, FromDate,103) And convert(datetime, ToDate,103)";

                            dt_leave = objdata.RptEmployeeMultipleDetails(query);

                            if (dt_leave.Rows.Count != 0)
                            {
                                if (dt_leave.Rows[0]["LeaveType"].ToString() == "Earned Leave")
                                {
                                    if (dt_leave.Rows[0]["TotalDays"].ToString() == "0.5")
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "P/EL" + "</b></span>";
                                    }
                                    else
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "EL" + "</b></span>";
                                    }

                                }
                                else if (dt_leave.Rows[0]["LeaveType"].ToString() == "Casual Leave")
                                {
                                    if (dt_leave.Rows[0]["TotalDays"].ToString() == "0.5")
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "P/CL" + "</b></span>";
                                    }
                                    else
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "CL" + "</b></span>";
                                    }

                                }
                                else if (dt_leave.Rows[0]["LeaveType"].ToString() == "Compensatory Off")
                                {
                                    if (dt_leave.Rows[0]["TotalDays"].ToString() == "0.5")
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "P/CO" + "</b></span>";
                                    }
                                    else
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "CO" + "</b></span>";
                                    }
                                }
                                else if (dt_leave.Rows[0]["LeaveType"].ToString() == "ESI Leave")
                                {
                                    if (dt_leave.Rows[0]["TotalDays"].ToString() == "0.5")
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "P/ES" + "</b></span>";
                                    }
                                    else
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "ES" + "</b></span>";
                                    }
                                }
                                else if (dt_leave.Rows[0]["LeaveType"].ToString() == "COVID Leave")
                                {
                                    if (dt_leave.Rows[0]["TotalDays"].ToString() == "0.5")
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "P/CD" + "</b></span>";
                                    }
                                    else
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "CD" + "</b></span>";
                                    }
                                }
                                else
                                {
                                    if (dt_leave.Rows[0]["TotalDays"].ToString() == "0.5")
                                    {

                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "P/L" + "</b></span>";
                                    }
                                    else
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "L" + "</b></span>";
                                    }
                                }
                            }
                            else
                            {
                                query = "Select * from Onduty_Mst where Convert(datetime,'" + dayy + "',103) between convert(datetime,ONDutyFromDate,103)";
                                query = query + " and convert(datetime,ONDutyToDate,103) and Status='583' and TokenNo='" + dt.Rows[i]["ExistingCode"] + "'";
                                DataTable DT_O = objdata.RptEmployeeMultipleDetails(query);
                                if (DT_O.Rows.Count != 0)
                                {
                                    if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "P" || dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "P/A")
                                    {
                                        if (DT_O.Rows[0]["WorkType"].ToString() == "Work On Holiday")
                                        {
                                            AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:blue><b>" + "P/WOH" + "</b></span>";
                                        }
                                        else if (DT_O.Rows[0]["WorkType"].ToString() == "Work From Home")
                                        {
                                            AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:blue><b>" + "P/WFH" + "</b></span>";
                                        }
                                        else
                                        {
                                            AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:blue><b>" + "P/OD" + "</b></span>";
                                        }

                                    }
                                    else if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "A")
                                    {
                                        if (DT_O.Rows[0]["WorkType"].ToString() == "Work On Holiday")
                                        {
                                            AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:blue><b>" + "WOH" + "</b></span>";
                                        }
                                        else if (DT_O.Rows[0]["WorkType"].ToString() == "Work From Home")
                                        {
                                            AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:blue><b>" + "WFH" + "</b></span>";
                                        }
                                        else
                                        {
                                            AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:blue><b>" + "OD" + "</b></span>";
                                        }
                                    }
                                }
                                else if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "A")
                                {
                                    //AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "A" + "</b></span>";
                                }
                            }
                            //}
                            //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/X") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "WP" + "</b></span>"; }
                            //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/H") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "WP/A" + "</b></span>"; }
                            //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/A") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "WO" + "</b></span>"; }

                            //Manual Entry Leave Check

                        }
                        else
                        {
                            AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "";
                        }
                    }
                    else
                    {
                        if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "P") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "P" + "</b></span>"; }
                        else if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "A")
                        {
                            AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() + "</b></span>";
                        }
                        else
                        {
                            AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:blue><b>" + dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() + "</b></span>";
                        }
                        //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "P") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "P" + "</b></span>"; }
                        //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "P/A") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:black><b>" + "P/A" + "</b></span>"; }
                        //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "A") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "A" + "</b></span>"; }
                        //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/X") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "WH/X" + "</b></span>"; }
                        //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/H") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "WH/H" + "</b></span>"; }
                        //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/A") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "WH/A" + "</b></span>"; }
                    }

                    daycount -= 1;
                    daysAdded += 1;
                }

                //Summary Details

                //Total Present
                //Total Present

                DataTable DT_P = new DataTable();


                if (dt.Rows[i]["Category"].ToString().ToUpper() == "STAFF" || dt.Rows[i]["Category"].ToString().ToUpper() == "A1")
                {

                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'  ";
                    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_P.Rows.Count > 0)
                    {
                        AutoDTable.Rows[DT_Row]["P"] = DT_P.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        AutoDTable.Rows[DT_Row]["P"] = "0.00";
                    }

                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' and A.Present<>1  ";
                    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_P.Rows.Count > 0)
                    {
                        AutoDTable.Rows[DT_Row]["HD_RD"] = DT_P.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        AutoDTable.Rows[DT_Row]["HD_RD"] = "0.00";
                    }
                }
                else
                {
                    //if (SessionLcode == "PRECOT - K" || SessionLcode == "PRECOT - M")
                    //{
                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName<>'STAFF' ";
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'  ";
                    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_P.Rows.Count > 0)
                    {
                        AutoDTable.Rows[DT_Row]["P"] = DT_P.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        AutoDTable.Rows[DT_Row]["P"] = "0.00";
                    }

                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' and A.Present<>1  ";
                    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_P.Rows.Count > 0)
                    {
                        AutoDTable.Rows[DT_Row]["HD_RD"] = DT_P.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        AutoDTable.Rows[DT_Row]["HD_RD"] = "0.00";
                    }
                    //}
                    //else
                    //{

                    //    string FD_P = "0";
                    //    string HD_P = "0";

                    //    //Full Day Present   

                    //    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    //    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                    //    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                    //    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    //    DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                    //    if (DT_P.Rows.Count > 0)
                    //    {
                    //        FD_P = DT_P.Rows[0]["Present"].ToString();
                    //    }

                    //    //Half Day Present   

                    //    SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                    //    SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),0)[Present],";
                    //    SSQL = SSQL + " isnull(LEFT(Days, CHARINDEX('.', Days)-1),0) [RD_Day] From (";

                    //    SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                    //    SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                    //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                    //    SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                    //    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                    //    DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                    //    if (DT_P.Rows.Count > 0)
                    //    {
                    //        HD_P = DT_P.Rows[0]["Present"].ToString();
                    //    }


                    //    AutoDTable.Rows[DT_Row]["P"] = (Convert.ToDecimal(FD_P) + Convert.ToDecimal(HD_P)).ToString();
                    //    AutoDTable.Rows[DT_Row]["HD_RD"] = DT_P.Rows[0]["RD_Day"].ToString();
                    //}
                }

                //Total Weekly off Present Day

                DataTable DT_WP = new DataTable();

                if (dt.Rows[i]["Category"].ToString().ToUpper() == "STAFF" || dt.Rows[i]["Category"].ToString().ToUpper() == "A1")
                {

                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_WP = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_WP.Rows.Count > 0)
                    {
                        AutoDTable.Rows[DT_Row]["WP"] = DT_WP.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        AutoDTable.Rows[DT_Row]["WP"] = "0.00";
                    }
                }
                else
                {
                    //if (SessionLcode == "PRECOT - K" || SessionLcode == "PRECOT - M")
                    //{
                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName<>'STAFF' ";
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_WP = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_WP.Rows.Count > 0)
                    {
                        AutoDTable.Rows[DT_Row]["WP"] = DT_WP.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        AutoDTable.Rows[DT_Row]["WP"] = "0.00";
                    }
                    //}
                    //else
                    //{
                    //    string FD_WP = "0";
                    //    string HD_WP = "0";

                    //    //Full Day Present   

                    //    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    //    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                    //    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                    //    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    //    DT_WP = objdata.RptEmployeeMultipleDetails(SSQL);

                    //    if (DT_WP.Rows.Count > 0)
                    //    {
                    //        FD_WP = DT_WP.Rows[0]["Present"].ToString();
                    //    }

                    //    //Half Day Present   

                    //    SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                    //    SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),0)[Present] From (";
                    //    SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                    //    SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                    //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                    //    SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                    //    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                    //    DT_WP = objdata.RptEmployeeMultipleDetails(SSQL);

                    //    if (DT_WP.Rows.Count > 0)
                    //    {
                    //        HD_WP = DT_WP.Rows[0]["Present"].ToString();
                    //    }


                    //    AutoDTable.Rows[DT_Row]["WP"] = (Convert.ToDecimal(FD_WP) + Convert.ToDecimal(HD_WP)).ToString();
                    //}
                }

                //Total First Shift Days

                DataTable DT_FS = new DataTable();

                if (dt.Rows[i]["Category"].ToString().ToUpper() == "STAFF" || dt.Rows[i]["Category"].ToString().ToUpper() == "A1")
                {
                    SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' And A.Shift in ('GENERAL','SHIFT1','SHIFT4','No Shift') ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_FS.Rows.Count > 0)
                    {
                        AutoDTable.Rows[DT_Row]["FS"] = DT_FS.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        AutoDTable.Rows[DT_Row]["FS"] = "0.00";
                    }
                }
                else
                {

                    //if (SessionLcode == "PRECOT - K" || SessionLcode == "PRECOT - M")
                    //{
                    SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName<>'STAFF' ";
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' And A.Shift in ('GENERAL','SHIFT1','SHIFT4','No Shift') ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_FS.Rows.Count > 0)
                    {
                        AutoDTable.Rows[DT_Row]["FS"] = DT_FS.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        AutoDTable.Rows[DT_Row]["FS"] = "0.00";
                    }
                    //}
                    //else
                    //{
                    //    string FD_FS = "0";
                    //    string HD_FS = "0";

                    //    //Full Day Present
                    //    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    //    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                    //    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                    //    SSQL = SSQL + " And A.Shift in('GENERAL','SHIFT1','SHIFT4','No Shift') ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    //    DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                    //    if (DT_FS.Rows.Count > 0)
                    //    {
                    //        FD_FS = DT_FS.Rows[0]["Present"].ToString();
                    //    }

                    //    //Half Day Present   

                    //    SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                    //    SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),'0.00')[Present] From (";
                    //    SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                    //    SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                    //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                    //    SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                    //    SSQL = SSQL + " And A.Shift in('GENERAL','SHIFT1','SHIFT4','No Shift') ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                    //    DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                    //    if (DT_FS.Rows.Count > 0)
                    //    {
                    //        HD_FS = DT_FS.Rows[0]["Present"].ToString();
                    //    }


                    //    AutoDTable.Rows[DT_Row]["FS"] = (Convert.ToDecimal(FD_FS) + Convert.ToDecimal(HD_FS)).ToString();
                    //}
                }

                //Total Second Shift Days

                DataTable DT_SS = new DataTable();

                if (dt.Rows[i]["Category"].ToString().ToUpper() == "STAFF" || dt.Rows[i]["Category"].ToString().ToUpper() == "A1")
                {
                    SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' And A.Shift='SHIFT2' ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_SS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_SS.Rows.Count > 0)
                    {
                        AutoDTable.Rows[DT_Row]["SS"] = DT_SS.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        AutoDTable.Rows[DT_Row]["SS"] = "0.00";
                    }
                }
                else
                {

                    //if (SessionLcode == "PRECOT - K" || SessionLcode == "PRECOT - M")
                    //{
                    SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName<>'STAFF' ";
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' And A.Shift='SHIFT2' ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_SS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_SS.Rows.Count > 0)
                    {
                        AutoDTable.Rows[DT_Row]["SS"] = DT_SS.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        AutoDTable.Rows[DT_Row]["SS"] = "0.00";
                    }
                    //}
                    //else
                    //{
                    //    string FD_SS = "0";
                    //    string HD_SS = "0";

                    //    //Full Day Present   

                    //    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    //    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                    //    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' and A.Shift='SHIFT2' ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    //    DT_SS = objdata.RptEmployeeMultipleDetails(SSQL);

                    //    if (DT_SS.Rows.Count > 0)
                    //    {
                    //        FD_SS = DT_SS.Rows[0]["Present"].ToString();
                    //    }

                    //    //Half Day Present   

                    //    SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                    //    SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),'0.00') [Present] From (";
                    //    SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                    //    SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                    //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                    //    SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' and A.Shift='SHIFT2' ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                    //    DT_SS = objdata.RptEmployeeMultipleDetails(SSQL);

                    //    if (DT_SS.Rows.Count > 0)
                    //    {
                    //        HD_SS = DT_SS.Rows[0]["Present"].ToString();
                    //    }

                    //    AutoDTable.Rows[DT_Row]["SS"] = (Convert.ToDecimal(FD_SS) + Convert.ToDecimal(HD_SS)).ToString();
                    //}
                }


                //Total Third Shift Days

                DataTable DT_TS = new DataTable();

                if (dt.Rows[i]["Category"].ToString().ToUpper() == "STAFF" || dt.Rows[i]["Category"].ToString().ToUpper() == "A1")
                {
                    SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' And A.Shift in ('SHIFT3','SHIFT5') ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_TS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_TS.Rows.Count > 0)
                    {
                        AutoDTable.Rows[DT_Row]["TS"] = DT_TS.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        AutoDTable.Rows[DT_Row]["TS"] = "0.00";
                    }
                }
                else
                {
                    if (SessionLcode == "PRECOT - K")
                    {
                        SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName<>'STAFF' ";
                        SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' And A.Shift in ('SHIFT3','SHIFT5') ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_TS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_TS.Rows.Count > 0)
                        {
                            AutoDTable.Rows[DT_Row]["TS"] = DT_TS.Rows[0]["Present"].ToString();
                        }
                        else
                        {
                            AutoDTable.Rows[DT_Row]["TS"] = "0.00";
                        }
                    }
                    else
                    {
                        string FD_TS = "0";
                        string HD_TS = "0";

                        //Full Day Present   

                        SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                        SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                        SSQL = SSQL + " And A.Shift in('SHIFT3','SHIFT5') ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_TS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_TS.Rows.Count > 0)
                        {
                            FD_TS = DT_TS.Rows[0]["Present"].ToString();
                        }

                        //Half Day Present   

                        SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                        SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),'0.00')[Present] From (";
                        SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                        SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                        SSQL = SSQL + " And A.Shift in('SHIFT3','SHIFT5') ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                        DT_TS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_TS.Rows.Count > 0)
                        {
                            HD_TS = DT_TS.Rows[0]["Present"].ToString();
                        }

                        AutoDTable.Rows[DT_Row]["TS"] = (Convert.ToDecimal(FD_TS) + Convert.ToDecimal(HD_TS)).ToString();
                    }
                }


                //Total OnDuty----------------------------------------------------------------------------------------------------------

                DataTable DT_OD = new DataTable();

                string FD_OD = "0";
                string HD_OD = "0";

                SSQL = " Select isnull(Sum(Cast(Days as Decimal(18,2))),'0.00')[OD_Days] from OnDuty_Mst A ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.TokenNo and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3'  ";
                SSQL = SSQL + " And A.TokenNo='" + dt.Rows[i]["ExistingCode"].ToString() + "' And (WorkType='OnDuty' or WorkType='ON Duty') and Days<>'0' ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                DT_OD = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_OD.Rows.Count > 0)
                {
                    FD_OD = DT_OD.Rows[0]["OD_Days"].ToString();
                }

                SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), Cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8 ";
                SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),'0.00')[Present] From (";
                SSQL = SSQL + " Select Sum(cast(A.Total_Hrs as decimal(18,2))) Hrs, cast((Sum(cast(A.Total_Hrs as decimal(18,2)))/8) as decimal(18,2)) as Days ";
                SSQL = SSQL + " From OnDuty_Mst A Inner join Employee_Mst B on B.ExistingCode=A.TokenNo and B.CompCode=A.CompCode And B.LocCode=A.LocCode";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3' ";
                SSQL = SSQL + " And A.TokenNo='" + dt.Rows[i]["ExistingCode"].ToString() + "' And (WorkType='OnDuty' or WorkType='ON Duty') and Days='0' ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ) as p";

                DT_OD = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_OD.Rows.Count > 0)
                {
                    HD_OD = DT_OD.Rows[0]["Present"].ToString();
                }

                AutoDTable.Rows[DT_Row]["OD"] = (Convert.ToDecimal(FD_OD) + Convert.ToDecimal(HD_OD)).ToString();

                //----------------------------------------------------------------------------------------------------------


                //All Leave Types

                DataTable DT_LV = new DataTable();

                AutoDTable.Rows[DT_Row]["CO"] = "0.00";
                AutoDTable.Rows[DT_Row]["CL"] = "0.00";
                AutoDTable.Rows[DT_Row]["EL"] = "0.00";
                AutoDTable.Rows[DT_Row]["ESL"] = "0.00";
                AutoDTable.Rows[DT_Row]["LOP"] = "0.00";
                AutoDTable.Rows[DT_Row]["PL"] = "0.00";
                AutoDTable.Rows[DT_Row]["LTA"] = "0.00";
                AutoDTable.Rows[DT_Row]["ALW"] = "0.00";
                AutoDTable.Rows[DT_Row]["LOD"] = "0.00";
                AutoDTable.Rows[DT_Row]["NW"] = "0.00";
                AutoDTable.Rows[DT_Row]["SU"] = "0.00";

                SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                SSQL = SSQL + " And EmpNo='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                SSQL = SSQL + " Group by LOP ";

                DT_LV = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_LV.Rows.Count > 0)
                {
                    for (int l = 0; l < DT_LV.Rows.Count; l++)
                    {
                        if (DT_LV.Rows[l]["LOP"].ToString() == "CO")
                        {
                            AutoDTable.Rows[DT_Row]["CO"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        }
                        else if (DT_LV.Rows[l]["LOP"].ToString() == "CL")
                        {
                            AutoDTable.Rows[DT_Row]["CL"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        }
                        else if (DT_LV.Rows[l]["LOP"].ToString() == "EL")
                        {
                            AutoDTable.Rows[DT_Row]["EL"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        }
                        else if (DT_LV.Rows[l]["LOP"].ToString() == "ESL")
                        {
                            AutoDTable.Rows[DT_Row]["ESL"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        }
                        else if (DT_LV.Rows[l]["LOP"].ToString() == "LOP")
                        {
                            AutoDTable.Rows[DT_Row]["LOP"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        }
                        else if (DT_LV.Rows[l]["LOP"].ToString() == "PL")
                        {
                            AutoDTable.Rows[DT_Row]["PL"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        }
                        else if (DT_LV.Rows[l]["LOP"].ToString() == "LTA")
                        {
                            AutoDTable.Rows[DT_Row]["LTA"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        }
                        else if (DT_LV.Rows[l]["LOP"].ToString() == "ALW")
                        {
                            AutoDTable.Rows[DT_Row]["ALW"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        }
                        else if (DT_LV.Rows[l]["LOP"].ToString() == "NW")
                        {
                            AutoDTable.Rows[DT_Row]["NW"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        }
                        else if (DT_LV.Rows[l]["LOP"].ToString() == "LOD")
                        {
                            AutoDTable.Rows[DT_Row]["LOD"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        }
                        else if (DT_LV.Rows[l]["LOP"].ToString() == "SU")
                        {
                            AutoDTable.Rows[DT_Row]["SU"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        }
                    }
                }


                //Total Absent-----------------------------------------------------
                DataTable DT_Q_DOJ = new DataTable();

                string FMDate_DOJ = date1.ToString("dd/MM/yyyy");

                SSQL = "Select * from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " And EmpNo='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                SSQL = SSQL + " And DATENAME(MM,DOJ)=DATENAME(MM,Convert(Date,'" + FMDate_DOJ + "',105)) And YEAR(DOJ)=YEAR(Convert(Date,'" + FMDate_DOJ + "',105))";

                DT_Q_DOJ = objdata.RptEmployeeMultipleDetails(SSQL);

                DataTable DT_A = new DataTable();
                DateTime Date1_A = Convert.ToDateTime(date1);
                DateTime Date2_A = Convert.ToDateTime(Date2);

                if (DT_Q_DOJ.Rows.Count > 0)
                {
                    Date1_A = Convert.ToDateTime(DT_Q_DOJ.Rows[0]["DOJ"].ToString());
                }

                int daycount_A = (int)((Date2_A - Date1_A).TotalDays);
                int daysAdded_A = daycount_A + 1;

                string Final_Total_Days = "0";
                string Final_Absent_Days = "0";
                string Total_Leave_And_OD_Days = "0";
                string Total_Present_Days = AutoDTable.Rows[DT_Row]["P"].ToString();
                Final_Total_Days = daysAdded_A.ToString();

                SSQL = " Select Sum(isnull(P.OD_Days,0)) as OD_Days,Sum(isnull(P.WeekOff,0)) as [WeekOff],Sum(isnull(P.LeaveDays,0)) as [LeaveDays] From (";

                SSQL = SSQL + " Select isnull(Sum(Cast(Days as Decimal(18,2))),'0.00')[OD_Days],0[WeekOff],0[LeaveDays] from OnDuty_Mst A ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.TokenNo and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3'  ";
                SSQL = SSQL + " And A.TokenNo='" + dt.Rows[i]["ExistingCode"].ToString() + "' And (WorkType='OnDuty' or WorkType='ON Duty') and Days<>'0' ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                SSQL = SSQL + " UNION ALL";

                SSQL = SSQL + " Select 0 [OD_Days],isnull(Count(*),0)[WeekOff],0[LeaveDays] from LogTime_Days A ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' ";
                SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + DOJ_Date_Str + "',103) ";

                SSQL = SSQL + " UNION ALL ";

                SSQL = SSQL + " Select 0 [OD_Days],0[WeekOff],Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                SSQL = SSQL + " Where CompCode='" + SessionCcode + "' and  Loccode='" + SessionLcode + "' ";
                SSQL = SSQL + " And LeaveStatus='3' and ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' ";
                SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103)  ";
                SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And LeaveType <> 'Weekly Off'";
                SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103)";

                SSQL = SSQL + " UNION ALL ";

                SSQL = SSQL + " Select 0 [OD_Days],0[WeekOff],Isnull(Count(*),'0')[LeaveDays] from NFH_Mst A ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) <= CONVERT(datetime,'" + ToDate + "',103)";
                SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + DOJ_Date_Str + "',103))P ";

                DT_A = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_A.Rows.Count > 0)
                {
                    Total_Leave_And_OD_Days = (Convert.ToDecimal(DT_A.Rows[0]["LeaveDays"].ToString()) + Convert.ToDecimal(DT_A.Rows[0]["OD_Days"].ToString())).ToString();
                    Total_Leave_And_OD_Days = (Convert.ToDecimal(Total_Leave_And_OD_Days) + Convert.ToDecimal(DT_A.Rows[0]["WeekOff"].ToString())).ToString();
                }
                Final_Absent_Days = (Convert.ToDecimal(Final_Total_Days) - (Convert.ToDecimal(Total_Leave_And_OD_Days) + Convert.ToDecimal(Total_Present_Days))).ToString();
                if (Convert.ToDecimal(Final_Absent_Days) <= 0)
                {
                    Final_Absent_Days = "0";
                }
                AutoDTable.Rows[DT_Row]["A"] = Final_Absent_Days;


                //-----------------------------------------------------------------


                //Total Holiday(NFH)

                DataTable DT_NFH = new DataTable();

                SSQL = " Select Isnull(Count(*),'0')[NFH] from NFH_Mst A ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + DOJ_Date_Str + "',103)";

                DT_NFH = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_NFH.Rows.Count > 0)
                {
                    AutoDTable.Rows[DT_Row]["H"] = DT_NFH.Rows[0]["NFH"].ToString();
                }
                else
                {
                    AutoDTable.Rows[DT_Row]["H"] = "0.00";
                }


                //Total Weekly Off

                DataTable DT_WO = new DataTable();

                SSQL = " Select isnull(Count(*),0)[WeekOff] from LogTime_Days A ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' ";
                SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + DOJ_Date_Str + "',103) ";

                DT_WO = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_WO.Rows.Count > 0)
                {
                    AutoDTable.Rows[DT_Row]["WO"] = DT_WO.Rows[0]["WeekOff"].ToString();
                }
                else
                {
                    AutoDTable.Rows[DT_Row]["WO"] = "0.00";
                }

                //Total Permission

                DataTable DT_PM = new DataTable();

                SSQL = " Select Isnull(Sum(Permin),'0.00')[Permission] from MstPermission ";
                SSQL = SSQL + " Where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "'  And Status='3' ";
                SSQL = SSQL + " And EmpNo='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                SSQL = SSQL + " And CONVERT(datetime,FDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,FDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,TDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,TDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                DT_PM = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_PM.Rows.Count > 0)
                {
                    AutoDTable.Rows[DT_Row]["PM"] = DT_PM.Rows[0]["Permission"].ToString();
                }
                else
                {
                    AutoDTable.Rows[DT_Row]["PM"] = "0.00";
                }


                //Total Holiday Present


                DataTable DT_HP = new DataTable();

                SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A  ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                SSQL = SSQL + " Inner join NFH_Mst C on C.CompCode=A.CompCode And C.LocCode=A.LocCode ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) = CONVERT(datetime,C.NFHDate,103) ";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                DT_HP = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_HP.Rows.Count > 0)
                {
                    AutoDTable.Rows[DT_Row]["HP"] = DT_HP.Rows[0]["Present"].ToString();
                }
                else
                {
                    AutoDTable.Rows[DT_Row]["HP"] = "0.00";
                }

                //Total Work on Holdiay

                DataTable DT_WOH = new DataTable();

                SSQL = " Select isnull(Sum(Cast(Days as Decimal(18,2))),'0.00')[WOH] From OnDuty_Mst A ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3' ";
                SSQL = SSQL + " And A.TokenNo='" + dt.Rows[i]["ExistingCode"].ToString() + "' And WorkType='Work On Holiday' ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                DT_WOH = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_WOH.Rows.Count > 0)
                {
                    AutoDTable.Rows[DT_Row]["WOH"] = DT_WOH.Rows[0]["WOH"].ToString();
                }
                else
                {
                    AutoDTable.Rows[DT_Row]["WOH"] = "0.00";
                }


                //Total OT Hour

                DataTable DT_OT = new DataTable();

                SSQL = " Select Isnull(Sum(Cast(OTHrs as decimal(18,2))),'0.00')[OT_Hr] from OTHours where CCode='" + SessionCcode + "'  ";
                SSQL = SSQL + " And LCode='" + SessionLcode + "' And Status='3' And TokenNo='" + dt.Rows[i]["ExistingCode"].ToString() + "' ";
                SSQL = SSQL + " And CONVERT(datetime,TranDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,TranDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                DT_OT = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_OT.Rows.Count > 0)
                {
                    AutoDTable.Rows[DT_Row]["OTH"] = DT_OT.Rows[0]["OT_Hr"].ToString();
                }
                else
                {
                    AutoDTable.Rows[DT_Row]["OTH"] = "0.00";
                }

                //Total Work Hour

                //Total Extra Hour

                DataTable DT_EW = new DataTable();

                SSQL = " Select isnull(Sum(Cast(Total_hrs as Decimal(18,2))),'0.00')[WH] From OnDuty_Mst A ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3' ";
                SSQL = SSQL + " And A.TokenNo='" + dt.Rows[i]["ExistingCode"].ToString() + "' And WorkType='Extra Hours' ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                DT_EW = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_EW.Rows.Count > 0)
                {
                    AutoDTable.Rows[DT_Row]["WH"] = DT_EW.Rows[0]["WH"].ToString();
                }
                else
                {
                    AutoDTable.Rows[DT_Row]["WH"] = "0.00";
                }
            }

            if (AutoDTable.Rows.Count != 0)
            {
                grid.DataSource = AutoDTable;
                grid.DataBind();
                string attachment = "attachment;filename=Day_Attendance_Between_Dates_" + Convert.ToDateTime(DateTime.Now).ToString("mmss") + ".xls";
                Response.ClearContent();
                Response.AddHeader("content-disposition", attachment);
                Response.ContentType = "application/ms-excel";
                grid.HeaderStyle.Font.Bold = true;
                System.IO.StringWriter stw = new System.IO.StringWriter();
                HtmlTextWriter htextw = new HtmlTextWriter(stw);
                grid.RenderControl(htextw);

                Response.Write("<table><tr Font-Bold='true'><td colspan='13' align='center'><a style=\"font-weight:bold;align='center'\">PREMIER LIMITED</a></td></tr></table>");
                Response.Write("<table><tr Font-Bold='true'><td colspan='13' align='center'><a style=\"font-weight:bold;align='center'\">" + SessionLcode + "</a></td></tr></table>");
                Response.Write("<table><tr Font-Bold='true'><td colspan='13' align='center'><a style=\"font-weight:bold;align='center'\">Day Attendance Between Dates Report on " + FromDate + " To " + ToDate + "</a></td></tr></table>");

                Response.Write(stw.ToString());

                Response.Write("<table><tr></tr><tr></tr><tr></tr></table>");

                Response.Write("<table border='1'>");
                Response.Write("<tr Font-Bold='true'><td>P</td><td>Present</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>HD/RD</td><td>Half Day / RoundOff Day</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>WP</td><td>Weekly off Present Day</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>FS</td><td>First Shift Days</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>SS</td><td>Second Shift Days</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>TS</td><td>Third Shift Days</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>OD</td><td>OnDuty</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>CO</td><td>Compensatory Off</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>CL</td><td>Casual Leave</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>EL</td><td>Earned Leave</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>A</td><td>Absent</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>ESL</td><td>ESI Leave</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>H</td><td>Holiday</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>WO</td><td>Weekly Off</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>PM</td><td>Permission</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>HP</td><td>Holiday Present</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>WOH</td><td>Work On Holiday</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>LOP</td><td>Loss Of Pay</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>OTH</td><td>OverTime Hours</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>PL</td><td>Personal Leave</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>LTA</td><td>LTA Leave</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>ALW</td><td>ALW Leave</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>LOD</td><td>Lay Off Day</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>NW</td><td>No Work</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>WH</td><td>Work Hour(Extra Hours)</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>SU</td><td>Suspension Day</td></tr>");
                Response.Write("</table>");


                Response.End();
                Response.Clear();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('No More Records..');", true);
            }
        }
        catch (Exception ex)
        {
            string dd = MacID;
        }
    }


    private void Between_Date_Query_Output_Hours()
    {
        string TableName = "";

        if (Status == "Pending")
        {
            TableName = "Employee_Mst_New_Emp";
        }

        else
        {
            TableName = "Employee_Mst";
        }

        double Total_Time_get;
        DataTable dt = new DataTable();
        DataTable dt1 = new DataTable();
        DataTable mLocalDS = new DataTable();

        AutoDTable.Columns.Add("SNo");
        AutoDTable.Columns.Add("DeptName");
        AutoDTable.Columns.Add("MachineID");
        AutoDTable.Columns.Add("ExistingCode");
        AutoDTable.Columns.Add("FirstName");

        date1 = Convert.ToDateTime(FromDate);
        string dat = ToDate;
        Date2 = Convert.ToDateTime(dat);

        DateTime Query_Date_Check = new DateTime();
        DateTime DOJ_Date_Check_Emp = new DateTime();

        int daycount = (int)((Date2 - date1).TotalDays);
        int daysAdded = 0;
        string Query_header = "";
        string Query_Pivot = "";
        while (daycount >= 0)
        {
            DateTime dayy = Convert.ToDateTime(date1.AddDays(daysAdded).ToShortDateString());
            //string day1=string.Format("{MM/dd/yyyy}",date1.AddDays(daysAdded));
            AutoDTable.Columns.Add(Convert.ToString(dayy.Day.ToString()));

            if (daysAdded == 0)
            {
                Query_header = "isnull([" + dayy.Day.ToString() + "],'A') as [" + dayy.Day.ToString() + "]";
                Query_Pivot = "[" + dayy.Day.ToString() + "]";
            }
            else
            {
                Query_header = Query_header + ",isnull([" + dayy.Day.ToString() + "],'A') as [" + dayy.Day.ToString() + "]";
                Query_Pivot = Query_Pivot + ",[" + dayy.Day.ToString() + "]";
            }
            daycount -= 1;
            daysAdded += 1;
        }

        AutoDTable.Columns.Add("Total_Hours");

        string query = "";

        query = "Select DeptName,MachineID,ExistingCode,FirstName,DOJ,WeekOff," + Query_header + " from ( ";
        query = query + " Select EM.DeptName,EM.MachineID,EM.ExistingCode,EM.FirstName,EM.DOJ,EM.WeekOff,DATENAME(dd, Attn_Date) as Day_V, ";
        query = query + " (Case when EM.DOJ > LD.Attn_Date then '' when Datename(weekday,LD.Attn_Date)=EM.WeekOff then (CASE WHEN LD.Present = 1.0 THEN 'WH/X' WHEN LD.Present = 0.5 THEN 'WH/H' else 'WH/A' End) ";
        query = query + " else (CASE WHEN LD.Present = 1.0 THEN 'X' WHEN LD.Present = 0.5 THEN 'H' else 'A' End) end) as Presents ";
        query = query + " from LogTime_Days LD inner join " + TableName + " EM on EM.LocCode=LD.LocCode And EM.CompCode=LD.CompCode And EM.ExistingCode=LD.ExistingCode ";
        query = query + " where LD.LocCode='" + SessionLcode + "' ";
        query = query + " And CONVERT(datetime,LD.Attn_Date,103) >= CONVERT(datetime,'" + FromDate + "',103) ";
        query = query + " And CONVERT(datetime,LD.Attn_Date,103) <= CONVERT(datetime,'" + ToDate + "',103) And IsActive = 'Yes' ";
        if (TokenNo != "")
        {
            query = query + " And LD.ExistingCode='" + TokenNo + "' And EM.ExistingCode='" + TokenNo + "'";
        }

        if (EmpType.ToString().ToUpper() == "STAFF".ToString().ToUpper())
        {
            query = query + " And EM.CatName in ('Manager','Officer','STAFF')";
        }
        else
        {
            query = query + " And EM.CatName in ('Worker')";
        }

        if (WagesType != "-Select-")
        {
            query = query + " And EM.Wages='" + WagesType + "'";
            query = query + " And LD.Wages='" + WagesType + "'";
        }
        if (Division != "-Select-")
        {
            query = query + " And EM.Division = '" + Division + "'";
        }
        query = query + " And EM.LocCode='" + SessionLcode + "') as CV ";
        query = query + " pivot (max (Presents) for Day_V in (" + Query_Pivot + ")) as AvgIncomePerDay ";
        query = query + " order by ExistingCode Asc";
        dt = objdata.RptEmployeeMultipleDetails(query);


        //NFH Check start
        query = "Select NFHDate from NFH_Mst where convert(datetime,NFHDate,103) >=convert(datetime,'" + FromDate + "',103)";
        query = query + " And convert(datetime,NFHDate,103) <=convert(datetime,'" + ToDate + "',103) And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' order by NFHDate Asc";
        DataTable DT_NH = new DataTable();
        DT_NH = objdata.RptEmployeeMultipleDetails(query);
        if (DT_NH.Rows.Count != 0)
        {
            for (int ih = 0; ih < DT_NH.Rows.Count; ih++)
            {
                DateTime dayy = Convert.ToDateTime(DT_NH.Rows[ih]["NFHDate"].ToString());

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string DOJ_Date_Str = "";
                    if (dt.Rows[i]["DOJ"].ToString() != "")
                    {
                        DOJ_Date_Str = dt.Rows[i]["DOJ"].ToString();
                    }
                    else
                    {
                        DOJ_Date_Str = "";
                    }
                    string Work_Hours = "0";
                    DataTable DT_Comm = new DataTable();
                    query = "Select Present,Total_Hrs,Total_Hrs1,FORMAT(DATEADD(minute,-90,cast(Total_Hrs1 as datetime)) ,'hh:mm') as Total_Hours_D from Logtime_days ";
                    query = query + " where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                    query = query + " And Convert(Datetime,Attn_Date,103)=Convert(Datetime,'" + dayy.ToShortDateString() + "',103)";
                    DT_Comm = objdata.RptEmployeeMultipleDetails(query);
                    if (DT_Comm.Rows.Count != 0)
                    {
                        if (Convert.ToDecimal(DT_Comm.Rows[0]["Present"].ToString()) != 0)
                        {
                            Work_Hours = DT_Comm.Rows[0]["Total_Hrs1"].ToString();
                        }
                    }
                    if (DOJ_Date_Str != "")
                    {
                        Query_Date_Check = Convert.ToDateTime(dayy.Date.ToString());
                        DOJ_Date_Check_Emp = Convert.ToDateTime(DOJ_Date_Str.ToString());
                        if (DOJ_Date_Check_Emp <= Query_Date_Check)
                        {

                            if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "X") { dt.Rows[i]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "NH/" + Work_Hours + "</b></span>"; }
                            if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "H") { dt.Rows[i]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "NH/" + Work_Hours + "</b></span>"; }
                            if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "A")
                            {

                                dt.Rows[i]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "NH/A" + "</b></span>";
                            }
                            if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/X") { dt.Rows[i]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "NH/" + Work_Hours + "</b></span>"; }
                            if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/H") { dt.Rows[i]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "NH/" + Work_Hours + "</b></span>"; }
                            if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/A") { dt.Rows[i]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "NH/A" + "</b></span>"; }
                        }
                        else
                        {
                            dt.Rows[i]["" + dayy.Day.ToString() + ""] = "";
                        }
                    }
                }
            }
        }
        //NFH Check End

        for (int i = 0; i < dt.Rows.Count; i++)
        {

            AutoDTable.NewRow();
            AutoDTable.Rows.Add();

            string MachineID = dt.Rows[i]["MachineID"].ToString();
            int DT_Row = AutoDTable.Rows.Count - 1;
            AutoDTable.Rows[DT_Row]["SNo"] = (Convert.ToDecimal(i) + Convert.ToDecimal(1)).ToString();
            AutoDTable.Rows[DT_Row]["DeptName"] = dt.Rows[i]["DeptName"].ToString();
            AutoDTable.Rows[DT_Row]["MachineID"] = dt.Rows[i]["MachineID"].ToString();
            AutoDTable.Rows[DT_Row]["ExistingCode"] = dt.Rows[i]["ExistingCode"].ToString();
            AutoDTable.Rows[DT_Row]["FirstName"] = dt.Rows[i]["FirstName"].ToString();

            string Emp_WH = dt.Rows[i]["WeekOff"].ToString();
            string DOJ_Date_Str = "";
            if (dt.Rows[i]["DOJ"].ToString() != "")
            {
                DOJ_Date_Str = dt.Rows[i]["DOJ"].ToString();
            }
            else
            {
                DOJ_Date_Str = "";
            }

            daycount = (int)((Date2 - date1).TotalDays);
            daysAdded = 0;

            while (daycount >= 0)
            {
                DateTime dayy = Convert.ToDateTime(date1.AddDays(daysAdded).ToShortDateString());
                string Work_Hours = "0";
                DataTable DT_Comm = new DataTable();
                query = "Select Present,Total_Hrs,Total_Hrs1,FORMAT(DATEADD(minute,-90,cast(Total_Hrs1 as datetime)) ,'hh:mm') as Total_Hours_D from Logtime_days ";
                query = query + " where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                query = query + " And Convert(Datetime,Attn_Date,103)=Convert(Datetime,'" + dayy + "',103)";
                DT_Comm = objdata.RptEmployeeMultipleDetails(query);
                if (DT_Comm.Rows.Count != 0)
                {
                    if (Convert.ToDecimal(DT_Comm.Rows[0]["Present"].ToString()) != 0)
                    {
                        Work_Hours = DT_Comm.Rows[0]["Total_Hrs1"].ToString();
                    }
                }

                if (DOJ_Date_Str != "")
                {
                    Query_Date_Check = Convert.ToDateTime(dayy.Date.ToString());
                    DOJ_Date_Check_Emp = Convert.ToDateTime(DOJ_Date_Str.ToString());
                    if (DOJ_Date_Check_Emp <= Query_Date_Check)
                    {
                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString();
                        if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "X") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + Work_Hours + "</b></span>"; }
                        if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "H") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:black><b>" + Work_Hours + "</b></span>"; }
                        //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "A")
                        //{
                        // Check Leave,Permission and OD
                        DataTable dt_leave = new DataTable();
                        query = " select * from  Leave_Register_Mst where EmpNo='" + dt.Rows[i]["ExistingCode"] + "' and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and LeaveStatus='3'";
                        query = query + " And Convert(datetime,'" + dayy + "',103) between convert(datetime, FromDate,103) and convert(datetime, ToDate,103)";
                        dt_leave = objdata.RptEmployeeMultipleDetails(query);
                        if (dt_leave.Rows.Count != 0)
                        {
                            if (dt_leave.Rows[0]["LeaveType"].ToString() == "Earned Leave")
                            {
                                AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "EL" + "</b></span>";
                            }
                            else if (dt_leave.Rows[0]["LeaveType"].ToString() == "Casual Leave")
                            {
                                AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "CL" + "</b></span>";
                            }
                            else if (dt_leave.Rows[0]["LeaveType"].ToString() == "Compensatory Off")
                            {
                                AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "CO" + "</b></span>";
                            }
                            else
                            {
                                AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "L" + "</b></span>";
                            }
                        }
                        else
                        {
                            if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "A")
                            {
                                AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "A" + "</b></span>";
                            }
                        }
                        //}
                        if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/X") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "WH/" + Work_Hours + "</b></span>"; }
                        if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/H") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "WH/" + Work_Hours + "</b></span>"; }
                        if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/A") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "WH/A" + "</b></span>"; }

                    }
                    else
                    {
                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "";
                    }
                }
                else
                {
                    AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString();
                    if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "X") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + Work_Hours + "</b></span>"; }
                    if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "H") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:black><b>" + Work_Hours + "</b></span>"; }
                    if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "A") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "A" + "</b></span>"; }
                    if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/X") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "WH/" + Work_Hours + "</b></span>"; }
                    if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/H") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "WH/" + Work_Hours + "</b></span>"; }
                    if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/A") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "WH/A" + "</b></span>"; }
                }

                daycount -= 1;
                daysAdded += 1;
            }
            //Get Total Days
            query = "Select isnull(sum(present),0) as Total_Days,isnull(Sum(Total_Hrs),0) as Hrs_Count from LogTime_Days where ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
            query = query + " And LocCode='" + SessionLcode + "'";
            query = query + " And CONVERT(datetime,Attn_Date,103) >= CONVERT(datetime,'" + FromDate + "',103) ";
            query = query + " And CONVERT(datetime,Attn_Date,103) <= CONVERT(datetime,'" + ToDate + "',103) ";
            dt1 = objdata.RptEmployeeMultipleDetails(query);
            if (dt1.Rows.Count != 0)
            {
                //AutoDTable.Rows[DT_Row]["Total_Days"] = dt1.Rows[0]["Total_Days"].ToString();
                AutoDTable.Rows[DT_Row]["Total_Hours"] = dt1.Rows[0]["Hrs_Count"].ToString();
            }
            else
            {
                AutoDTable.Rows[DT_Row]["Total_Hours"] = "0";
            }
        }

        if (AutoDTable.Rows.Count != 0)
        {
            grid.DataSource = AutoDTable;
            grid.DataBind();
            string attachment = "attachment;filename=DAY ATTENDANCE BETWEEN DATES.xls";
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
            Response.Write("<tr Font-Bold='true'><td colspan='" + (daycount + 5) + "' align='center'><a style=\"font-weight:bold;align='center'\">PREMIER LIMITED</a></td></tr>");//<table></table>
            Response.Write("<tr Font-Bold='true'><td colspan='" + (daycount + 5) + "' align='center'><a style=\"font-weight:bold;align='center'\">" + SessionLcode + "</a></td></tr>");//<table> </table>
            Response.Write("<tr Font-Bold='true' align='center'>");
            Response.Write("<td colspan='" + (daycount + 5) + "'>");
            Response.Write("<a style=\"font-weight:bold;align='center\">DAY ATTENANCE BETWEEN DATES HOURS REPORT - Days - " + FromDate + " - " + ToDate + "</a>");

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
        else
        {
        }

    }

    private void Days_Rpt_Between_Date_Query_Output()
    {
        try
        {
            if (Rpt_Type_Str == "Hours")
            {
                Between_Date_Query_Output_Hours();
            }
            if (Rpt_Type_Str == "Shift")
            {
                Between_Date_Query_Shift_Output();
            }
            else if (Rpt_Type_Str == "Days")
            {
                Between_Date_Query_Output();
            }
            else if (Rpt_Type_Str == "OT Report")
            {
                OT_Between_Date();
            }
            else if (Rpt_Type_Str == "Extra Hours")
            {
                ExtraHrs_Between_Date();
            }
            else if (Rpt_Type_Str == "ATTENDANCE SUMMARY ONLY")
            {
                Between_Date_Query_Output_Abstract_CO_Unit();
            }
            else
            {
                if (SessionLcode.ToString().ToUpper() == "PRECOT - H".ToString().ToUpper())
                {
                    BetweenDate_Full_Details_Report_PH_Unit();
                }

                else
                {
                    BetweenDate_Full_Details_Report();
                }

            }
        }
        catch (Exception ex)
        {

        }
    }

    private void BetweenDate_Full_Details_Report()
    {
        try
        {
            string query = "";
            DataTable DT_SH = new DataTable();
            DataTable DT_Comm = new DataTable();
            DataTable DT_LType = new DataTable();
            string[] FromDate_Split;
            string Month_Str = "";
            string Year_Str = "";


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


            string attachment = "attachment;filename=Day_Attendance_Between_Dates_" + Convert.ToDateTime(DateTime.Now).ToString("mmss") + ".xls";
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
            Response.Write("<td colspan='31'>");
            Response.Write("<a style=\"font-weight:bold\">PREMIER LIMITED - " + SessionLcode.ToString() + "</a>");
            Response.Write("</td>");
            Response.Write("</tr>");
            Response.Write("<tr Font-Bold='true' align='center'>");
            Response.Write("<td colspan='31'>");
            Response.Write("<a style=\"font-weight:bold\">Attendance Report From : " + FromDate + " To : " + ToDate + "</a>");
            Response.Write("</td>");
            Response.Write("</tr>");
            Response.Write("<tr Font-Bold='true' align='center'>");
            Response.Write("<td></td>");
            Response.Write("</tr>");
            Response.Write("</table>");

            //header add
            Response.Write("<table style='font-weight:bold;border-style: dotted;'>");
            Response.Write("<tr Font-Bold='true' align='center' style='font-weight:bold;border-style: dotted;background-color: #FFFF99;'>");
            Response.Write("<td style='border-style: dotted;'>S.No</td><td colspan='3'style='border-style: dotted;'>Employee No</td>");
            Response.Write("<td colspan='6'style='border-style: dotted;'>Name</td>");
            //Leave Type Add
            //for (int i = 0; i < DT_LType.Rows.Count; i++)
            //{
            //    Response.Write("<td>" + DT_LType.Rows[i]["ShortName"].ToString() + "</td>");
            //}

            Response.Write("<td>P</td>");
            Response.Write("<td>HD</td>");
            Response.Write("<td>WP</td>");
            Response.Write("<td>FS</td>");
            Response.Write("<td>SS</td>");
            Response.Write("<td>TS</td>");
            Response.Write("<td>OD</td>");
            Response.Write("<td>CO</td>");
            Response.Write("<td>CL</td>");
            Response.Write("<td>EL</td>");
            Response.Write("<td>A</td>");
            Response.Write("<td>ESL</td>");
            Response.Write("<td>H</td>");
            Response.Write("<td>WO</td>");
            Response.Write("<td>PM</td>");
            Response.Write("<td>HP</td>");
            Response.Write("<td>WOH</td>");
            Response.Write("<td>LOP</td>");
            Response.Write("<td>OTH</td>");
            Response.Write("<td>PL</td>");
            Response.Write("<td>LTA</td>");
            Response.Write("<td>ALW</td>");
            Response.Write("<td>LOD</td>");
            Response.Write("<td>NW</td>");
            Response.Write("<td>WH</td>");
            Response.Write("<td>SU</td>");

            //Total Add
            Response.Write("<td>Total</td>");
            Response.Write("</tr>");
            Response.Write("</table>");

            DateTime Date1 = Convert.ToDateTime(FromDate);
            DateTime Date2 = Convert.ToDateTime(ToDate);
            int daycount = (int)((Date2 - Date1).TotalDays);
            int daysAdded = daycount + 1;

            Response.Write("<table style='font-weight:bold;border-style: dotted;'>");
            Response.Write("<tr style='font-weight:bold;border-style: dotted;background-color: #FFFF99;' align='center'>");
            Response.Write("<td></td>");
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
                Response.Write("<td>" + Day_Disp.ToString() + "</td>");
            }
            Response.Write("</tr>");
            Response.Write("</table>");
             
            SSQL = " Select Distinct B.CatName[Wages],A.ExistingCode,A.FirstName,B.DOJ from LogTime_Days A ";
            SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode and B.LocCode=A.LocCode ";
            SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "'";
            SSQL = SSQL + " And CONVERT(Date, A.Attn_Date,103) >= CONVERT(Date, '" + FromDate + "', 103)";
            SSQL = SSQL + " And CONVERT(Date, A.Attn_Date,103) <= CONVERT(Date, '" + ToDate + "', 103)";

            if (TokenNo != "")
            {
                SSQL = SSQL + " And A.ExistingCode = '" + TokenNo + "'";
            }

            if (EmpType.ToString().ToUpper() == "STAFF".ToString().ToUpper())
            {
                SSQL = SSQL + " And B.CatName in ('Manager','Officer','STAFF')";
            }
            else
            {
                SSQL = SSQL + " And B.CatName in ('WORKER')";
            }

            if (WagesType != "-Select-")
            {
                SSQL = SSQL + " And A.Wages = '" + WagesType + "'";
            }

            SSQL = SSQL + " Order by B.CatName,A.ExistingCode Asc";

            DT_SH = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT_SH.Rows.Count != 0)
            {
                Response.Write("<table style='border-style: dotted;'>");

                string OLD_Employee_Wages = "";


                for (int i = 0; i < DT_SH.Rows.Count; i++)
                {
                    //Get Employee Week off
                    string Emp_WH_name = "";
                    string DOJ = "";

                    query = "Select WeekOff,CatName,DOJ from Employee_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    query = query + " And ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";

                    DT_Comm = objdata.RptEmployeeMultipleDetails(query);

                    if (DT_Comm.Rows.Count != 0)
                    {
                        Emp_WH_name = DT_Comm.Rows[0]["WeekOff"].ToString();
                        DOJ = DT_Comm.Rows[0]["DOJ"].ToString();
                    }
                    if (i == 0)
                    {
                        Response.Write("<tr style='font-weight:bold;border-style: dotted;'>");
                        Response.Write("<td colspan='31'>" + DT_SH.Rows[i]["Wages"].ToString() + "</td>");
                        Response.Write("</tr>");
                        OLD_Employee_Wages = DT_SH.Rows[i]["Wages"].ToString();
                    }
                    else
                    {
                        if (OLD_Employee_Wages.ToString().ToUpper() != DT_SH.Rows[i]["Wages"].ToString().ToUpper())
                        {
                            Response.Write("<tr style='font-weight:bold;border-style: dotted;'>");
                            Response.Write("<td colspan='31'>" + DT_SH.Rows[i]["Wages"].ToString() + "</td>");
                            Response.Write("</tr>");
                            OLD_Employee_Wages = DT_SH.Rows[i]["Wages"].ToString();
                        }
                        else
                        {
                            Response.Write("<tr style='font-weight:bold;border-style: dotted;'>");
                            Response.Write("<td colspan='31'></td>");
                            Response.Write("</tr>");
                        }
                    }


                    Response.Write("<tr style='font-weight:bold;border-style: dotted;'>");
                    Response.Write("<td>" + (Convert.ToDecimal(i) + Convert.ToDecimal(1)).ToString() + "</td>");
                    Response.Write("<td colspan='3'>" + DT_SH.Rows[i]["ExistingCode"].ToString() + "</td>");
                    Response.Write("<td colspan='6'>" + DT_SH.Rows[i]["FirstName"].ToString() + "</td>");

                    ////Leave Type Total Add
                    //for (int j = 0; j < DT_LType.Rows.Count; j++)
                    //{
                    //    //Leave Type Total Query
                    //    if (DT_LType.Rows[j]["ShortName"].ToString() == "OTH")
                    //    {
                    //        query = "Select '0' as P,isnull(Sum(cast(OTHrs as decimal(18,2))),0) as OT from OTHours where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "'";
                    //        query = query + " And TokenNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    //        query = query + " And CONVERT(Date, Trandate,103) >= CONVERT(Date, '" + FromDate + "', 103)";
                    //        query = query + " And CONVERT(Date, Trandate,103) <= CONVERT(Date, '" + ToDate + "', 103)";
                    //    }
                    //    else
                    //    {
                    //        query = "Select isnull(Sum(Present),0) as P,isnull(Sum(OT_Hrs),0) as OT from Logtime_Days where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    //        query = query + " And ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And Attn_Status='" + DT_LType.Rows[j]["ShortName"].ToString() + "'";
                    //        query = query + " And CONVERT(Date, Attn_Date,103) >= CONVERT(Date, '" + FromDate + "', 103)";
                    //        query = query + " And CONVERT(Date, Attn_Date,103) <= CONVERT(Date, '" + ToDate + "', 103)";
                    //    }
                    //    DT_Comm = objdata.RptEmployeeMultipleDetails(query);
                    //    if (DT_Comm.Rows.Count != 0)
                    //    {
                    //        if (DT_LType.Rows[j]["ShortName"].ToString() == "OTH")
                    //        {
                    //            Response.Write("<td>" + DT_Comm.Rows[0]["OT"].ToString() + "</td>");
                    //        }
                    //        else
                    //        {
                    //            Response.Write("<td>" + DT_Comm.Rows[0]["P"].ToString() + "</td>");
                    //        }
                    //    }
                    //    else
                    //    {
                    //        Response.Write("<td>" + "0" + "</td>");
                    //    }

                    //}


                    //Summary Details

                    //Total Present

                    DataTable DT_P = new DataTable();
                    string Top_Summary_Tot_Present = "0";
                    if (DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "STAFF" || DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "MANAGER" ||
                        DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "OFFICER")
                    {

                        SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                        SSQL = SSQL + " And B.CatName in ('STAFF','MANAGER','OFFICER') ";
                        SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                        SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_P.Rows.Count > 0)
                        {
                            Response.Write("<td>" + DT_P.Rows[0]["Present"].ToString() + "</td>");
                            Top_Summary_Tot_Present = DT_P.Rows[0]["Present"].ToString();
                        }
                        else
                        {
                            Response.Write("<td>0.00</td>");
                        }


                        SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                        SSQL = SSQL + " And B.CatName in ('STAFF','MANAGER','OFFICER') ";
                        SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and A.Present<>1  ";
                        SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_P.Rows.Count > 0)
                        {
                            Response.Write("<td>" + DT_P.Rows[0]["Present"].ToString() + "</td>");
                        }
                        else
                        {
                            Response.Write("<td>0.00</td>");
                        }
                    }
                    else
                    {
                        if (SessionLcode == "PRECOT - K" || SessionLcode == "PRECOT - M")
                        {
                            SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                            SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                            SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And B.CatName Not in ('STAFF','MANAGER','OFFICER') ";
                            SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                            SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                            DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_P.Rows.Count > 0)
                            {
                                Response.Write("<td>" + DT_P.Rows[0]["Present"].ToString() + "</td>");
                                Top_Summary_Tot_Present = DT_P.Rows[0]["Present"].ToString();
                            }
                            else
                            {
                                Response.Write("<td>0.00</td>");
                            }


                            SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                            SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                            SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And B.CatName Not in ('STAFF','MANAGER','OFFICER') "; 
                            SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and A.Present<>1  ";
                            SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                            DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_P.Rows.Count > 0)
                            {
                                Response.Write("<td>" + DT_P.Rows[0]["Present"].ToString() + "</td>");
                            }
                            else
                            {
                                Response.Write("<td>0.00</td>");
                            }
                        }
                        else
                        {
                            string FD_P = "0";
                            string HD_P = "0";

                            //Full Day Present   

                            SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                            SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                            SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And B.CatName Not in ('STAFF','MANAGER','OFFICER') ";
                            SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                            SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                            DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_P.Rows.Count > 0)
                            {
                                FD_P = DT_P.Rows[0]["Present"].ToString();
                            }

                            //Half Day Present   

                            SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                            SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),0)[Present],";
                            SSQL = SSQL + " isnull(LEFT(Days, CHARINDEX('.', Days)-1),0) [RD_Day] From (";

                            SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                            SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                            SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And B.CatName Not in ('STAFF','MANAGER','OFFICER') ";
                            SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                            SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                            DT_P = objdata.RptEmployeeMultipleDetails(SSQL);
                            string HRD_P = "0";
                            if (DT_P.Rows.Count > 0)
                            {
                                HD_P = DT_P.Rows[0]["Present"].ToString();
                                HRD_P = DT_P.Rows[0]["RD_Day"].ToString();
                            }
                            Top_Summary_Tot_Present = (Convert.ToDecimal(FD_P) + Convert.ToDecimal(HD_P)).ToString();
                            Response.Write("<td>" + (Convert.ToDecimal(FD_P) + Convert.ToDecimal(HD_P)).ToString() + "</td>");
                            Response.Write("<td>" + HRD_P + "</td>");

                        }
                    }

                    //Total Weekoff Present Day

                    DataTable DT_WP = new DataTable();

                    if (DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "STAFF" || DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "MANAGER" ||
                        DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "OFFICER" || DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "A1")
                    {

                        SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                        SSQL = SSQL + " And B.CatName in ('STAFF','MANAGER','OFFICER') ";
                        SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                        SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_WP = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_WP.Rows.Count > 0)
                        {
                            Response.Write("<td>" + DT_WP.Rows[0]["Present"].ToString() + "</td>");
                        }
                        else
                        {
                            Response.Write("<td>0.00</td>");
                        }
                    }
                    else
                    {
                        if (SessionLcode == "PRECOT - K" || SessionLcode == "PRECOT - M")
                        {
                            SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                            SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                            SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And B.CatName Not in ('STAFF','MANAGER','OFFICER') "; 
                            SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                            SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                            DT_WP = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_WP.Rows.Count > 0)
                            {
                                Response.Write("<td>" + DT_WP.Rows[0]["Present"].ToString() + "</td>");
                            }
                            else
                            {
                                Response.Write("<td>0.00</td>");
                            }
                        }
                        else
                        {
                            string FD_WP = "0";
                            string HD_WP = "0";

                            //Full Day Present   

                            SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                            SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                            SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And B.CatName Not in ('STAFF','MANAGER','OFFICER') "; 
                            SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                            SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                            DT_WP = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_WP.Rows.Count > 0)
                            {
                                FD_WP = DT_WP.Rows[0]["Present"].ToString();
                            }

                            //Half Day Present   

                            SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                            SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),0)[Present] From (";
                            SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                            SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                            SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And B.CatName Not in ('STAFF','MANAGER','OFFICER') "; 
                            SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                            SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                            DT_WP = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_WP.Rows.Count > 0)
                            {
                                HD_WP = DT_WP.Rows[0]["Present"].ToString();
                            }

                            Response.Write("<td>" + (Convert.ToDecimal(FD_WP) + Convert.ToDecimal(HD_WP)).ToString() + "</td>");

                        }
                    }


                    //Total First Shift Days

                    DataTable DT_FS = new DataTable();

                    if (DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "STAFF" || DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "MANAGER" ||
                        DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "OFFICER" || DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "A1")
                    {
                        SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                        SSQL = SSQL + " And B.CatName in ('STAFF','MANAGER','OFFICER') ";
                        SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And A.Shift in ('GENERAL','SHIFT1','SHIFT4','No Shift') ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_FS.Rows.Count > 0)
                        {
                            Response.Write("<td>" + DT_FS.Rows[0]["Present"].ToString() + "</td>");
                        }
                        else
                        {
                            Response.Write("<td>0.00</td>");
                        }
                    }
                    else
                    {
                        if (SessionLcode == "PRECOT - K" || SessionLcode == "PRECOT - M")
                        {
                            SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                            SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                            SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And B.CatName Not in ('STAFF','MANAGER','OFFICER') ";
                            SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And A.Shift in ('GENERAL','SHIFT1','SHIFT4','No Shift') ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                            DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_FS.Rows.Count > 0)
                            {
                                Response.Write("<td>" + DT_FS.Rows[0]["Present"].ToString() + "</td>");
                            }
                            else
                            {
                                Response.Write("<td>0.00</td>");
                            }
                        }
                        else
                        {
                            string FD_FS = "0";
                            string HD_FS = "0";

                            //Full Day Present   

                            SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                            SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                            SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And B.CatName Not in ('STAFF','MANAGER','OFFICER') "; 
                            SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                            SSQL = SSQL + " And A.Shift in('GENERAL','SHIFT1','SHIFT4','No Shift') ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                            DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_FS.Rows.Count > 0)
                            {
                                FD_FS = DT_FS.Rows[0]["Present"].ToString();
                            }

                            //Half Day Present   

                            SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                            SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),'0.00')[Present] From (";
                            SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                            SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                            SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And B.CatName Not in ('STAFF','MANAGER','OFFICER') "; 
                            SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                            SSQL = SSQL + " And A.Shift in('GENERAL','SHIFT1','SHIFT4','No Shift') ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                            DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_FS.Rows.Count > 0)
                            {
                                HD_FS = DT_FS.Rows[0]["Present"].ToString();
                            }

                            Response.Write("<td>" + (Convert.ToDecimal(FD_FS) + Convert.ToDecimal(HD_FS)).ToString() + "</td>");
                        }
                    }

                    //Total Second Shift Days

                    DataTable DT_SS = new DataTable();

                    if (DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "STAFF" || DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "MANAGER" ||
                        DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "OFFICER" || DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "A1")
                    {
                        SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                        SSQL = SSQL + " And B.CatName in ('STAFF','MANAGER','OFFICER') "; 
                        SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And A.Shift='SHIFT2' ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_SS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_SS.Rows.Count > 0)
                        {
                            Response.Write("<td>" + DT_SS.Rows[0]["Present"].ToString() + "</td>");
                        }
                        else
                        {
                            Response.Write("<td>0.00</td>");
                        }
                    }
                    else
                    {
                        if (SessionLcode == "PRECOT - K" || SessionLcode == "PRECOT - M")
                        {
                            SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                            SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                            SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And B.CatName Not in ('STAFF','MANAGER','OFFICER') "; 
                            SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And A.Shift='SHIFT2' ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                            DT_SS = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_SS.Rows.Count > 0)
                            {
                                Response.Write("<td>" + DT_SS.Rows[0]["Present"].ToString() + "</td>");
                            }
                            else
                            {
                                Response.Write("<td>0.00</td>");
                            }
                        }
                        else
                        {
                            string FD_SS = "0";
                            string HD_SS = "0";

                            //Full Day Present   

                            SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                            SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                            SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And B.CatName Not in ('STAFF','MANAGER','OFFICER') "; 
                            SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and A.Shift='SHIFT2' ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                            DT_SS = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_SS.Rows.Count > 0)
                            {
                                FD_SS = DT_SS.Rows[0]["Present"].ToString();
                            }

                            //Half Day Present   

                            SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                            SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),'0.00') [Present] From (";
                            SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                            SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                            SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And B.CatName Not in ('STAFF','MANAGER','OFFICER') "; 
                            SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and A.Shift='SHIFT2' ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                            DT_SS = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_SS.Rows.Count > 0)
                            {
                                HD_SS = DT_SS.Rows[0]["Present"].ToString();
                            }

                            Response.Write("<td>" + (Convert.ToDecimal(FD_SS) + Convert.ToDecimal(HD_SS)).ToString() + "</td>");
                        }
                    }


                    //Total Third Shift Days

                    DataTable DT_TS = new DataTable();

                    if (DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "STAFF" || DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "MANAGER" ||
                        DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "OFFICER" || DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "A1")
                    {
                        SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                        SSQL = SSQL + " And B.CatName in ('STAFF','MANAGER','OFFICER') "; 
                        SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And A.Shift in ('SHIFT3','SHIFT5') ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_TS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_TS.Rows.Count > 0)
                        {
                            Response.Write("<td>" + DT_TS.Rows[0]["Present"].ToString() + "</td>");
                        }
                        else
                        {
                            Response.Write("<td>0.00</td>");
                        }
                    }
                    else
                    {
                        if (SessionLcode == "PRECOT - K" || SessionLcode == "PRECOT - M")
                        {
                            SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                            SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                            SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And B.CatName Not in ('STAFF','MANAGER','OFFICER') "; 
                            SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And A.Shift in ('SHIFT3','SHIFT5') ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                            DT_TS = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_TS.Rows.Count > 0)
                            {
                                Response.Write("<td>" + DT_TS.Rows[0]["Present"].ToString() + "</td>");
                            }
                            else
                            {
                                Response.Write("<td>0.00</td>");
                            }
                        }
                        else
                        {
                            string FD_TS = "0";
                            string HD_TS = "0";

                            //Full Day Present   

                            SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                            SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                            SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And B.CatName Not in ('STAFF','MANAGER','OFFICER') "; 
                            SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                            SSQL = SSQL + " And A.Shift in('SHIFT3','SHIFT5') ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                            DT_TS = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_TS.Rows.Count > 0)
                            {
                                FD_TS = DT_TS.Rows[0]["Present"].ToString();
                            }

                            //Half Day Present   

                            SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                            SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),'0.00')[Present] From (";
                            SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                            SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                            SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And B.CatName Not in ('STAFF','MANAGER','OFFICER') "; 
                            SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                            SSQL = SSQL + " And A.Shift in('SHIFT3','SHIFT5') ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                            DT_TS = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_TS.Rows.Count > 0)
                            {
                                HD_TS = DT_TS.Rows[0]["Present"].ToString();
                            }

                            Response.Write("<td>" + (Convert.ToDecimal(FD_TS) + Convert.ToDecimal(HD_TS)).ToString() + "</td>");
                        }
                    }


                    //Total OnDuty----------------------------------------------------------------------------------------------------------

                    DataTable DT_OD = new DataTable();

                    string FD_OD = "0";
                    string HD_OD = "0";

                    SSQL = " Select isnull(Sum(Cast(Days as Decimal(18,2))),'0.00')[OD_Days] from OnDuty_Mst A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.TokenNo and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3'  ";
                    SSQL = SSQL + " And A.TokenNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And (WorkType='OnDuty' or WorkType='ON Duty') and Days<>'0' ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_OD = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_OD.Rows.Count > 0)
                    {
                        FD_OD = DT_OD.Rows[0]["OD_Days"].ToString();
                    }

                    SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), Cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8 ";
                    SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),'0.00')[Present] From (";
                    SSQL = SSQL + " Select Sum(cast(A.Total_Hrs as decimal(18,2))) Hrs, cast((Sum(cast(A.Total_Hrs as decimal(18,2)))/8) as decimal(18,2)) as Days ";
                    SSQL = SSQL + " From OnDuty_Mst A Inner join Employee_Mst B on B.ExistingCode=A.TokenNo and B.CompCode=A.CompCode And B.LocCode=A.LocCode";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3' ";
                    SSQL = SSQL + " And A.TokenNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And (WorkType='OnDuty' or WorkType='ON Duty') and Days='0' ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ) as p";

                    DT_OD = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_OD.Rows.Count > 0)
                    {
                        HD_OD = DT_OD.Rows[0]["Present"].ToString();
                    }

                    Response.Write("<td>" + (Convert.ToDecimal(FD_OD) + Convert.ToDecimal(HD_OD)).ToString() + "</td>");

                    //----------------------------------------------------------------------------------------------------------


                    //All Leave Types

                    DataTable DT_LV1 = new DataTable();
                    //CO Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('CO')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";
                    DT_LV1 = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_LV1.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV1.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }
                    //CL Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('CL')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";
                    DT_LV1 = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_LV1.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV1.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }
                    //EL Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('EL')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";
                    DT_LV1 = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_LV1.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV1.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    //SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    //SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('CO','CL','EL')";
                    //SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    //SSQL = SSQL + " Group by LOP ";

                    //DT_LV1 = objdata.RptEmployeeMultipleDetails(SSQL);

                    //if (DT_LV1.Rows.Count > 0)
                    //{
                    //    for (int l = 0; l < DT_LV1.Rows.Count; l++)
                    //    {
                    //        //CO
                    //        if (DT_LV1.Rows[l]["LOP"].ToString() == "CO")
                    //        {
                    //            Response.Write("<td>" + DT_LV1.Rows[l]["LeaveDays"].ToString() + "</td>");
                    //        }
                    //        else
                    //        {
                    //            Response.Write("<td>0.00</td>");
                    //        }

                    //        if (DT_LV1.Rows[l]["LOP"].ToString() == "CL")
                    //        {
                    //            Response.Write("<td>" + DT_LV1.Rows[l]["LeaveDays"].ToString() + "</td>");
                    //        }
                    //        else
                    //        {
                    //            Response.Write("<td>0.00</td>");
                    //        }


                    //        if (DT_LV1.Rows[l]["LOP"].ToString() == "EL")
                    //        {
                    //            Response.Write("<td>" + DT_LV1.Rows[l]["LeaveDays"].ToString() + "</td>");
                    //        }
                    //        else
                    //        {
                    //            Response.Write("<td>0.00</td>");
                    //        }
                    //    }
                    //}
                    //else
                    //{
                    //    Response.Write("<td>0.00</td>");
                    //    Response.Write("<td>0.00</td>");
                    //    Response.Write("<td>0.00</td>");
                    //}

                    //Total Absent-----------------------------------------------------


                    DataTable DT_Q_DOJ = new DataTable();

                    string FMDate_DOJ = Convert.ToDateTime(FromDate).ToString("dd/MM/yyyy");

                    SSQL = "Select * from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And DATENAME(MM,DOJ)=DATENAME(MM,Convert(Date,'" + FMDate_DOJ + "',105)) And YEAR(DOJ)=YEAR(Convert(Date,'" + FMDate_DOJ + "',103))";

                    DT_Q_DOJ = objdata.RptEmployeeMultipleDetails(SSQL);

                    DataTable DT_A = new DataTable();
                    DateTime Date1_A = Convert.ToDateTime(FromDate);
                    DateTime Date2_A = Convert.ToDateTime(ToDate);

                    if (DT_Q_DOJ.Rows.Count > 0)
                    {
                        Date1_A = Convert.ToDateTime(DT_Q_DOJ.Rows[0]["DOJ"].ToString());
                    }

                    int daycount_A = (int)((Date2_A - Date1_A).TotalDays);
                    int daysAdded_A = daycount_A + 1;

                    string Final_Total_Days = "0";
                    string Final_Absent_Days = "0";
                    string Total_Leave_And_OD_Days = "0";
                    string Total_Present_Days = Top_Summary_Tot_Present;
                    Final_Total_Days = daysAdded_A.ToString();

                    SSQL = " Select Sum(isnull(P.OD_Days,0)) as OD_Days,Sum(isnull(P.WeekOff,0)) as [WeekOff],Sum(isnull(P.LeaveDays,0)) as [LeaveDays] From (";

                    SSQL = SSQL + " Select isnull(Sum(Cast(Days as Decimal(18,2))),'0.00')[OD_Days],0[WeekOff],0[LeaveDays] from OnDuty_Mst A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.TokenNo and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3'  ";
                    SSQL = SSQL + " And A.TokenNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And (WorkType='OnDuty' or WorkType='ON Duty') and Days<>'0' ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    SSQL = SSQL + " UNION ALL";

                    SSQL = SSQL + " Select 0 [OD_Days],isnull(Count(*),0)[WeekOff],0[LeaveDays] from LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And A.Wh_Count ='1.0' ";
                    //SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + DOJ + "',103) ";

                    SSQL = SSQL + " UNION ALL ";

                    SSQL = SSQL + " Select 0 [OD_Days],0[WeekOff],Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' and  Loccode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And LeaveStatus='3' and ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103)  ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And LeaveType <> 'Weekly Off'";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103)";

                    SSQL = SSQL + " UNION ALL ";

                    SSQL = SSQL + " Select 0 [OD_Days],0[WeekOff],Isnull(Count(*),'0')[LeaveDays] from NFH_Mst A ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                    SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) <= CONVERT(datetime,'" + ToDate + "',103)";
                    SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + DOJ + "',103) )P ";

                    DT_A = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_A.Rows.Count > 0)
                    {
                        Total_Leave_And_OD_Days = (Convert.ToDecimal(DT_A.Rows[0]["LeaveDays"].ToString()) + Convert.ToDecimal(DT_A.Rows[0]["OD_Days"].ToString())).ToString();
                        Total_Leave_And_OD_Days = (Convert.ToDecimal(Total_Leave_And_OD_Days) + Convert.ToDecimal(DT_A.Rows[0]["WeekOff"].ToString())).ToString();
                    }
                    Final_Absent_Days = (Convert.ToDecimal(Final_Total_Days) - (Convert.ToDecimal(Total_Leave_And_OD_Days) + Convert.ToDecimal(Total_Present_Days))).ToString();
                    if (Convert.ToDecimal(Final_Absent_Days) <= 0)
                    {
                        Final_Absent_Days = "0";
                    }
                    Response.Write("<td>" + Final_Absent_Days + "</td>");


                    //ESL Leave

                    DataTable DT_LV2 = new DataTable();

                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('ESL')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV2 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV2.Rows.Count > 0)
                    {
                        for (int l = 0; l < DT_LV2.Rows.Count; l++)
                        {
                            if (DT_LV2.Rows[l]["LOP"].ToString() == "ESL")
                            {
                                Response.Write("<td>" + DT_LV2.Rows[l]["LeaveDays"].ToString() + "</td>");
                            }
                            else
                            {
                                Response.Write("<td>0.00</td>");
                            }
                        }
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }


                    //Total Holiday(NFH)

                    DataTable DT_NFH = new DataTable();

                    SSQL = " Select Isnull(Count(*),'0')[NFH] from NFH_Mst A ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                    SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + DOJ + "',103) ";

                    DT_NFH = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_NFH.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_NFH.Rows[0]["NFH"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }


                    //Total Weekly Off

                    DataTable DT_WO = new DataTable();

                    SSQL = " Select isnull(Count(*),0)[WeekOff] from LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And A.Wh_Count ='1.0' ";
                    //SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + DOJ + "',103) ";

                    DT_WO = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_WO.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_WO.Rows[0]["WeekOff"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //Total Permission

                    DataTable DT_PM = new DataTable();

                    SSQL = " Select Isnull(Sum(Permin),'0.00')[Permission] from MstPermission ";
                    SSQL = SSQL + " Where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "'  And Status='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And CONVERT(datetime,FDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,FDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,TDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,TDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_PM = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_PM.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_PM.Rows[0]["Permission"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }


                    //Total Holiday Present

                    DataTable DT_HP = new DataTable();

                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A  ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Inner join NFH_Mst C on C.CompCode=A.CompCode And C.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) = CONVERT(datetime,C.NFHDate,103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_HP = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_HP.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_HP.Rows[0]["Present"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //Total Work on Holdiay

                    DataTable DT_WOH = new DataTable();

                    SSQL = " Select isnull(Sum(Cast(Days as Decimal(18,2))),'0.00')[WOH] From OnDuty_Mst A ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3' ";
                    SSQL = SSQL + " And A.TokenNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And WorkType='Work On Holiday' ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_WOH = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_WOH.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_WOH.Rows[0]["WOH"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //LOP

                    DataTable DT_LV3 = new DataTable();

                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('LOP')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV3 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV3.Rows.Count > 0)
                    {
                        for (int l = 0; l < DT_LV3.Rows.Count; l++)
                        {
                            if (DT_LV3.Rows[l]["LOP"].ToString() == "LOP")
                            {
                                Response.Write("<td>" + DT_LV3.Rows[l]["LeaveDays"].ToString() + "</td>");
                            }
                            else
                            {
                                Response.Write("<td>0.00</td>");
                            }
                        }
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //Total OT Hour

                    DataTable DT_OT = new DataTable();

                    SSQL = " Select Isnull(Sum(Cast(OTHrs as decimal(18,2))),'0.00')[OT_Hr] from OTHours where CCode='" + SessionCcode + "'  ";
                    SSQL = SSQL + " And LCode='" + SessionLcode + "' And Status='3' And TokenNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And CONVERT(datetime,TranDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,TranDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_OT = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_OT.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_OT.Rows[0]["OT_Hr"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }


                    DataTable DT_LV4 = new DataTable();
                    //PL Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('PL')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";
                    DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_LV4.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }
                    //LTA Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('LTA')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";
                    DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_LV4.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //ALW Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('ALW')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";
                    DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_LV4.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //LOD Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('LOD')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";
                    DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_LV4.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }


                    //NW Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('NW')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";
                    DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_LV4.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //Total Work Hour

                    DataTable DT_WH = new DataTable();

                    SSQL = " Select isnull(Sum(Cast(Total_hrs as Decimal(18,2))),'0.00')[WH] From OnDuty_Mst A ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3' ";
                    SSQL = SSQL + " And A.TokenNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And WorkType='Extra Hours' ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_WH = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_WH.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_WH.Rows[0]["WH"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //SU Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('SU')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";
                    DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_LV4.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    Response.Write("<td>" + daysAdded.ToString() + "</td>");
                    Response.Write("</tr>");

                    //SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    //SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    //SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('PL','LTA','ALW','NW')";
                    //SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    //SSQL = SSQL + " Group by LOP ";

                    //DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);

                    //if (DT_LV4.Rows.Count > 0)
                    //{
                    //    for (int l = 0; l < DT_LV4.Rows.Count; l++)
                    //    {
                    //        if (DT_LV4.Rows[l]["LOP"].ToString() == "PL")
                    //        {
                    //            Response.Write("<td>" + DT_LV4.Rows[l]["LeaveDays"].ToString() + "</td>");
                    //        }
                    //        else
                    //        {
                    //            Response.Write("<td>0.00</td>");
                    //        }


                    //        if (DT_LV4.Rows[l]["LOP"].ToString() == "LTA")
                    //        {
                    //            Response.Write("<td>" + DT_LV4.Rows[l]["LeaveDays"].ToString() + "</td>");
                    //        }
                    //        else
                    //        {
                    //            Response.Write("<td>0.00</td>");
                    //        }


                    //        if (DT_LV4.Rows[l]["LOP"].ToString() == "ALW")
                    //        {
                    //            Response.Write("<td>" + DT_LV4.Rows[l]["LeaveDays"].ToString() + "</td>");
                    //        }
                    //        else
                    //        {
                    //            Response.Write("<td>0.00</td>");
                    //        }


                    //        if (DT_LV4.Rows[l]["LOP"].ToString() == "NW")
                    //        {
                    //            Response.Write("<td>" + DT_LV4.Rows[l]["LeaveDays"].ToString() + "</td>");
                    //        }
                    //        else
                    //        {
                    //            Response.Write("<td>0.00</td>");
                    //        }
                    //    }
                    //}
                    //else
                    //{
                    //    Response.Write("<td>0.00</td>");
                    //    Response.Write("<td>0.00</td>");
                    //    Response.Write("<td>0.00</td>");
                    //    Response.Write("<td>0.00</td>");
                    //}
                    //-----------------------------------------------------------------





                    //Summery Details End

                    SSQL = " Select c,ShiftDay," + Query_header + " From ( ";
                    //SSQL = SSQL + " Select 1[c],'Shift Name'[ShiftDay],DATENAME(dd, Attn_Date)[Day_V],Case when LD.TimeIN != '' then LD.Shift else '' end[Presents]";
                    //SSQL = SSQL + " From LogTime_Days LD Where LD.LocCode = '" + SessionLcode + "' And LD.ExistingCode = '" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    //SSQL = SSQL + " And CONVERT(Date, LD.Attn_Date,103) >= CONVERT(Date, '" + FromDate + "', 103)";
                    //SSQL = SSQL + " And CONVERT(Date, LD.Attn_Date,103) <= CONVERT(Date, '" + ToDate + "', 103)";
                    //SSQL = SSQL + " UNION ALL";
                    SSQL = SSQL + " Select 2[c],'S1'[ShiftDay], DATENAME(dd, Attn_Date)[Day_V],Case when LD.Attn_Status !='' then LD.Attn_Status else '' end [Presents] From LogTime_Days LD";
                    SSQL = SSQL + " Where LD.LocCode='" + SessionLcode + "' And LD.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And CONVERT(Date, LD.Attn_Date,103) >= CONVERT(Date, '" + FromDate + "', 103)";
                    SSQL = SSQL + " And CONVERT(Date, LD.Attn_Date,103) <= CONVERT(Date, '" + ToDate + "', 103)";

                    SSQL = SSQL + " UNION ALL";

                    SSQL = SSQL + " Select 3[c],'IN'[ShiftDay],DATENAME(dd, Attn_Date)[Day_V],LD.TimeIN [Presents] From LogTime_Days LD";
                    SSQL = SSQL + " Where LD.LocCode='" + SessionLcode + "' And LD.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And CONVERT(Date, LD.Attn_Date,103) >= CONVERT(Date, '" + FromDate + "', 103)";
                    SSQL = SSQL + " And CONVERT(Date, LD.Attn_Date,103) <= CONVERT(Date, '" + ToDate + "', 103)";

                    SSQL = SSQL + " UNION ALL";

                    SSQL = SSQL + " Select 4[c],'OUT'[ShiftDay],DATENAME(dd, CONVERT(Date, LD.TimeOUT,103))[Day_V],";
                    SSQL = SSQL + " Format(cast(LD.Timeout as datetime),'HH:mm') [Presents] From LogTime_OUT LD";
                    SSQL = SSQL + " Where LD.LocCode='" + SessionLcode + "' And LD.MachineID='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And CONVERT(Date, LD.TimeOUT,103) >= CONVERT(Date, '" + FromDate + "', 103)";
                    SSQL = SSQL + " And CONVERT(Date, LD.TimeOUT,103) <= CONVERT(Date, '" + ToDate + "', 103)";


                    SSQL = SSQL + " UNION ALL";

                    SSQL = SSQL + " Select 5[c],'S2'[ShiftDay], DATENAME(dd, Attn_Date)[Day_V],Case when LD.Attn_Status !='' then LD.Attn_Status else '' end [Presents] From LogTime_Days LD";
                    SSQL = SSQL + " Where LD.LocCode='" + SessionLcode + "' And LD.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And CONVERT(Date, LD.Attn_Date,103) >= CONVERT(Date, '" + FromDate + "', 103)";
                    SSQL = SSQL + " And CONVERT(Date, LD.Attn_Date,103) <= CONVERT(Date, '" + ToDate + "', 103)";

                    SSQL = SSQL + " UNION ALL";

                    SSQL = SSQL + " Select 6[c],'IN'[ShiftDay],DATENAME(dd, CONVERT(Date, LD.TimeIN,103))[Day_V],";
                    SSQL = SSQL + " Format(cast(LD.TimeIN as datetime),'HH:mm') [Presents] From LogTime_IN LD";
                    SSQL = SSQL + " Where LD.LocCode='" + SessionLcode + "' And LD.MachineID='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And CONVERT(Date, LD.TimeIN,103) >= CONVERT(Date, '" + FromDate + "', 103)";
                    SSQL = SSQL + " And CONVERT(Date, LD.TimeIN,103) <= CONVERT(Date, '" + ToDate + "', 103)";

                    SSQL = SSQL + " UNION ALL";

                    SSQL = SSQL + " Select 7[c],'OUT'[ShiftDay],DATENAME(dd, Attn_Date)[Day_V],LD.Timeout [Presents] From LogTime_Days LD";
                    SSQL = SSQL + " Where LD.LocCode='" + SessionLcode + "' And LD.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And CONVERT(Date, LD.Attn_Date,103) >= CONVERT(Date, '" + FromDate + "', 103)";
                    SSQL = SSQL + " And CONVERT(Date, LD.Attn_Date,103) <= CONVERT(Date, '" + ToDate + "', 103)";

                    //SSQL = SSQL + " Union ALL";

                    //SSQL = SSQL + " Select 8 [c],'OT Hours' [ShiftDay], DATENAME(dd, Attn_Date) [Day_V],Isnull(OT.OTHrs,'0') [Presents] From LogTime_Days LD";
                    //SSQL = SSQL + " Left join OTHours OT on LD.LocCode= OT.LCode And LD.CompCode= OT.CCode And LD.ExistingCode= OT.TokenNo and Convert(date, LD.Attn_Date,105)=convert(date, OT.TranDate,105)";
                    //SSQL = SSQL + " where LD.LocCode='" + SessionLcode + "' And LD.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    //SSQL = SSQL + " And CONVERT(Date, LD.Attn_Date,103) >= CONVERT(Date, '" + FromDate + "', 103)";
                    //SSQL = SSQL + " And CONVERT(Date, LD.Attn_Date,103) <= CONVERT(Date, '" + ToDate + "', 103)";
                    //SSQL = SSQL + " And OT.Status='3'";

                    //SSQL = SSQL + " Union ALL";

                    //SSQL = SSQL + " Select 8 [c],'Extra Hour' [ShiftDay], DATENAME(dd, Attn_Date) [Day_V],Isnull(OT.OTHrs,'0') [Presents] From LogTime_Days LD";
                    //SSQL = SSQL + " Left join OTHours OT on LD.LocCode= OT.LCode And LD.CompCode= OT.CCode And LD.ExistingCode= OT.TokenNo and Convert(date, LD.Attn_Date,105)=convert(date, OT.TranDate,105)";
                    //SSQL = SSQL + " where LD.LocCode='" + SessionLcode + "' And LD.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    //SSQL = SSQL + " And CONVERT(Date, LD.Attn_Date,103) >= CONVERT(Date, '" + FromDate + "', 103)";
                    //SSQL = SSQL + " And CONVERT(Date, LD.Attn_Date,103) <= CONVERT(Date, '" + ToDate + "', 103)";
                    //SSQL = SSQL + " And OT.Status='3'";

                    SSQL = SSQL + " ) as CV Pivot(max(Presents) for Day_V in (" + Query_Pivot + ")) as AvgIncomePerDay order by c asc";
                    DT_Comm = objdata.RptEmployeeMultipleDetails(SSQL);
                    for (int k = 0; k < DT_Comm.Rows.Count; k++)
                    {
                        Response.Write("<tr style='border-style: dotted;'>");
                        Response.Write("<td align='center'>" + DT_Comm.Rows[k]["ShiftDay"].ToString() + "</td>");
                        for (int L = 1; L <= daysAdded; L++)
                        {
                            //Date_Value_Str = Convert.ToDateTime(FromDate).AddDays(L - 1).ToShortDateString();
                            //string Attn_Date_Day = DateTime.Parse(Date_Value_Str).DayOfWeek.ToString();
                            //if ((Emp_WH_name).ToUpper() == (Attn_Date_Day).ToUpper())
                            //{
                            //    Response.Write("<td>WO</td>");
                            //}
                            //else
                            //{

                            //}
                            string Display_Value = "";
                            if (DT_Comm.Rows[k]["ShiftDay"].ToString() == "IN" || DT_Comm.Rows[k]["ShiftDay"].ToString() == "Out")
                            {
                                if (DT_Comm.Rows[k][L.ToString()].ToString() != "")
                                {
                                    DateTime timeValue = Convert.ToDateTime(DT_Comm.Rows[k][L.ToString()].ToString());
                                    Display_Value = timeValue.ToString("HH:mm").ToString();
                                }
                                else
                                {
                                    Display_Value = "";
                                }

                            }
                            else
                            {
                                Display_Value = DT_Comm.Rows[k][L.ToString()].ToString();
                            }
                            //Response.Write("<td>" + DT_Comm.Rows[k][L.ToString()].ToString() + "</td>");
                            Response.Write("<td align='center'>" + Display_Value + "</td>");
                        }
                        Response.Write("</tr>");
                    }
                    //Add OT Hours

                    SSQL = " Select c,ShiftDay," + Query_header + " From ( ";
                    SSQL = SSQL + " Select 8 [c],'OT Hours' [ShiftDay], DATENAME(dd, Attn_Date) [Day_V],Isnull(OT.OTHrs,'0') [Presents] From LogTime_Days LD";
                    SSQL = SSQL + " Left join OTHours OT on LD.LocCode= OT.LCode And LD.CompCode= OT.CCode And LD.ExistingCode= OT.TokenNo and Convert(date, LD.Attn_Date,105)=convert(date, OT.TranDate,105)";
                    SSQL = SSQL + " where LD.LocCode='" + SessionLcode + "' And LD.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And CONVERT(Date, LD.Attn_Date,103) >= CONVERT(Date, '" + FromDate + "', 103)";
                    SSQL = SSQL + " And CONVERT(Date, LD.Attn_Date,103) <= CONVERT(Date, '" + ToDate + "', 103)";
                    SSQL = SSQL + " And OT.Status='3'";
                    SSQL = SSQL + " ) as CV Pivot(max(Presents) for Day_V in (" + Query_Pivot + ")) as AvgIncomePerDay order by c asc";
                    DT_Comm = objdata.RptEmployeeMultipleDetails(SSQL);
                    Response.Write("<tr style='border-style: dotted;'>");
                    Response.Write("<td align='center'>OT</td>");
                    if (DT_Comm.Rows.Count != 0)
                    {
                        for (int L = 1; L <= daysAdded; L++)
                        {
                            Response.Write("<td align='center'>" + DT_Comm.Rows[0][L.ToString()].ToString() + "</td>");
                        }
                    }
                    else
                    {
                        for (int L = 1; L <= daysAdded; L++)
                        {
                            Response.Write("<td align='center'></td>");
                        }
                    }
                    Response.Write("</tr>");


                }

                Response.Write("</table>");


                //Report Summary Add
                Response.Write("<table style=\"font-weight:bold\">");
                Response.Write("<tr><td></td></tr>");
                Response.Write("<tr><td></td></tr>");
                Response.Write("</table>");

                Response.Write("<table style=\"font-weight:bold\">");
                Response.Write("<tr><td colspan='32'>Attendance List From : " + FromDate + " To : " + ToDate + ") - Summary Report</td></tr>");
                Response.Write("<tr><td colspan='32'></td></tr>");
                Response.Write("</table>");

                query = "Select Distinct B.CatName[Wages],A.ExistingCode,A.FirstName,B.SubSection_Name,B.DOJ from LogTime_Days A";
                query = query + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode";
                query = query + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "'";
                query = query + " And B.CompCode='" + SessionCcode + "' And B.LocCode='" + SessionLcode + "'";
                query = query + " And CONVERT(Date, A.Attn_Date,103) >= CONVERT(Date, '" + FromDate + "', 103)";
                query = query + " And CONVERT(Date, A.Attn_Date,103) <= CONVERT(Date, '" + ToDate + "', 103)";
                if (TokenNo != "")
                {
                    query = query + " And A.ExistingCode = '" + TokenNo + "' And B.ExistingCode = '" + TokenNo + "'";
                }

                if (EmpType.ToString().ToUpper() == "STAFF".ToString().ToUpper())
                {
                    query = query + " And B.CatName in ('Manager','Officer','STAFF')";
                }
                else
                {
                    query = query + " And B.CatName in ('WORKER')";
                }

                if (WagesType != "-Select-")
                {
                    query = query + " And A.Wages = '" + WagesType + "' And B.Wages = '" + WagesType + "'";
                }
                query = query + " Order by B.CatName,A.ExistingCode Asc";

                DT_SH = objdata.RptEmployeeMultipleDetails(query);

                Response.Write("<table style='border-style: dotted;'>");
                //heading Fixed
                Response.Write("<tr style='font-weight:bold;border-style: dotted;background-color: #FFFF99;'>");
                Response.Write("<td>S.No</td>");
                //Response.Write("<td>Category</td>");
                //Response.Write("<td>Sub Category</td>");
                Response.Write("<td colspan='3'>Employee No</td>");
                Response.Write("<td colspan='6'>Name</td>");
                Response.Write("<td>P</td>");
                Response.Write("<td>HD</td>");
                Response.Write("<td>WP</td>");
                Response.Write("<td>FS</td>");
                Response.Write("<td>SS</td>");
                Response.Write("<td>TS</td>");
                Response.Write("<td>OD</td>");
                Response.Write("<td>CO</td>");
                Response.Write("<td>CL</td>");
                Response.Write("<td>EL</td>");
                Response.Write("<td>A</td>");
                Response.Write("<td>ESL</td>");
                Response.Write("<td>H</td>");
                Response.Write("<td>WO</td>");
                Response.Write("<td>PM</td>");
                Response.Write("<td>HP</td>");
                Response.Write("<td>WOH</td>");
                Response.Write("<td>LOP</td>");
                Response.Write("<td>OTH</td>");
                Response.Write("<td>PL</td>");
                Response.Write("<td>LTA</td>");
                Response.Write("<td>ALW</td>");
                Response.Write("<td>LOD</td>");
                Response.Write("<td>NW</td>");
                Response.Write("<td>WH</td>");
                Response.Write("<td>SU</td>");
                Response.Write("<td>Total</td>");
                Response.Write("</tr>");

                for (int i = 0; i < DT_SH.Rows.Count; i++)
                {
                    string DOJ = DT_SH.Rows[i]["DOJ"].ToString();

                    Response.Write("<tr style='border-style: dotted;'>");
                    Response.Write("<td>" + (Convert.ToDecimal(i) + Convert.ToString(1)).ToString() + "</td>");
                    //Response.Write("<td>" + DT_SH.Rows[i]["Wages"].ToString() + "</td>");
                    //Response.Write("<td>" + DT_SH.Rows[i]["SubSection_Name"].ToString() + "</td>");
                    Response.Write("<td colspan='3'>" + DT_SH.Rows[i]["ExistingCode"].ToString() + "</td>");
                    Response.Write("<td colspan='6'>" + DT_SH.Rows[i]["FirstName"].ToString() + "</td>");

                    //for (int j = 0; j < DT_LType.Rows.Count; j++)
                    //{
                    //    if (DT_LType.Rows[j]["ShortName"].ToString() == "OTH")
                    //    {
                    //        query = "Select '0' as P,isnull(Sum(cast(OTHrs as decimal(18,2))),0) as OT from OTHours where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "'";
                    //        query = query + " And TokenNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    //        query = query + " And CONVERT(Date, Trandate,103) >= CONVERT(Date, '" + FromDate + "', 103)";
                    //        query = query + " And CONVERT(Date, Trandate,103) <= CONVERT(Date, '" + ToDate + "', 103)";
                    //    }
                    //    else
                    //    {
                    //        query = "Select isnull(Sum(Present),0) as P,isnull(Sum(OT_Hrs),0) as OT from Logtime_Days where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    //        query = query + " And ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And Attn_Status='" + DT_LType.Rows[j]["ShortName"].ToString() + "'";
                    //        query = query + " And CONVERT(Date, Attn_Date,103) >= CONVERT(Date, '" + FromDate + "', 103)";
                    //        query = query + " And CONVERT(Date, Attn_Date,103) <= CONVERT(Date, '" + ToDate + "', 103)";
                    //    }
                    //    DT_Comm = objdata.RptEmployeeMultipleDetails(query);
                    //    if (DT_Comm.Rows.Count != 0)
                    //    {
                    //        if (DT_LType.Rows[j]["ShortName"].ToString() == "OTH")
                    //        {
                    //            Response.Write("<td>" + DT_Comm.Rows[0]["OT"].ToString() + "</td>");
                    //        }
                    //        else
                    //        {
                    //            Response.Write("<td>" + DT_Comm.Rows[0]["P"].ToString() + "</td>");
                    //        }
                    //    }
                    //    else
                    //    {
                    //        Response.Write("<td>" + "0" + "</td>");
                    //    }
                    //}


                    //Summary Details

                    //Total Present
                    string Fotter_Summary_Tot_Present = "0";
                    DataTable DT_P = new DataTable();

                    if (DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "STAFF" || DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "MANAGER" ||
                        DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "OFFICER" || DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "A1")
                    {

                        SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                        SSQL = SSQL + " And B.CatName in ('STAFF','MANAGER','OFFICER') ";
                        SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                        SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_P.Rows.Count > 0)
                        {
                            Response.Write("<td>" + DT_P.Rows[0]["Present"].ToString() + "</td>");
                            Fotter_Summary_Tot_Present = DT_P.Rows[0]["Present"].ToString();
                        }
                        else
                        {
                            Response.Write("<td>0.00</td>");
                        }

                        SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                        SSQL = SSQL + " And B.CatName in ('STAFF','MANAGER','OFFICER') "; 
                        SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and A.Present<>1  ";
                        SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_P.Rows.Count > 0)
                        {
                            Response.Write("<td>" + DT_P.Rows[0]["Present"].ToString() + "</td>");
                        }
                        else
                        {
                            Response.Write("<td>0.00</td>");
                        }
                    }
                    else
                    {
                        if (SessionLcode == "PRECOT - K" || SessionLcode == "PRECOT - M")
                        {
                            SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                            SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                            SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And B.CatName Not in ('STAFF','MANAGER','OFFICER') "; 
                            SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                            SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                            DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_P.Rows.Count > 0)
                            {
                                Response.Write("<td>" + DT_P.Rows[0]["Present"].ToString() + "</td>");
                                Fotter_Summary_Tot_Present = DT_P.Rows[0]["Present"].ToString();
                            }
                            else
                            {
                                Response.Write("<td>0.00</td>");
                            }

                            SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                            SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                            SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And B.CatName Not in ('STAFF','MANAGER','OFFICER') "; 
                            SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and A.Present<>1  ";
                            SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                            DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_P.Rows.Count > 0)
                            {
                                Response.Write("<td>" + DT_P.Rows[0]["Present"].ToString() + "</td>");
                            }
                            else
                            {
                                Response.Write("<td>0.00</td>");
                            }
                        }
                        else
                        {
                            string FD_P = "0";
                            string HD_P = "0";

                            //Full Day Present   

                            SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                            SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                            SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And B.CatName Not in ('STAFF','MANAGER','OFFICER') "; 
                            SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                            SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                            DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_P.Rows.Count > 0)
                            {
                                FD_P = DT_P.Rows[0]["Present"].ToString();
                            }

                            //Half Day Present   

                            SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                            SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),0)[Present],";
                            SSQL = SSQL + " isnull(LEFT(Days, CHARINDEX('.', Days)-1),0) [RD_Day] From (";

                            SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                            SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                            SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And B.CatName Not in ('STAFF','MANAGER','OFFICER') "; 
                            SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                            SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                            DT_P = objdata.RptEmployeeMultipleDetails(SSQL);
                            string HRD_Str2 = "0";
                            if (DT_P.Rows.Count > 0)
                            {
                                HD_P = DT_P.Rows[0]["Present"].ToString();
                                HRD_Str2 = DT_P.Rows[0]["RD_Day"].ToString();
                            }
                            Fotter_Summary_Tot_Present = (Convert.ToDecimal(FD_P) + Convert.ToDecimal(HD_P)).ToString();
                            Response.Write("<td>" + (Convert.ToDecimal(FD_P) + Convert.ToDecimal(HD_P)).ToString() + "</td>");
                            Response.Write("<td>" + HRD_Str2 + "</td>");
                        }
                    }

                    //Total Weekoff Present Day

                    DataTable DT_WP = new DataTable();

                    if (DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "STAFF" || DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "MANAGER" ||
                        DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "OFFICER" || DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "A1")
                    {

                        SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                        SSQL = SSQL + " And B.CatName in ('STAFF','MANAGER','OFFICER') "; 
                        SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                        SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_WP = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_WP.Rows.Count > 0)
                        {
                            Response.Write("<td>" + DT_WP.Rows[0]["Present"].ToString() + "</td>");
                        }
                        else
                        {
                            Response.Write("<td>0.00</td>");
                        }
                    }
                    else
                    {

                        if (SessionLcode == "PRECOT - K" || SessionLcode == "PRECOT - M")
                        {
                            SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                            SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                            SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And B.CatName Not in ('STAFF','MANAGER','OFFICER') "; 
                            SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                            SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                            DT_WP = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_WP.Rows.Count > 0)
                            {
                                Response.Write("<td>" + DT_WP.Rows[0]["Present"].ToString() + "</td>");
                            }
                            else
                            {
                                Response.Write("<td>0.00</td>");
                            }
                        }
                        else
                        {
                            string FD_WP = "0";
                            string HD_WP = "0";

                            //Full Day Present   

                            SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                            SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                            SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And B.CatName Not in ('STAFF','MANAGER','OFFICER') "; 
                            SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                            SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                            DT_WP = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_WP.Rows.Count > 0)
                            {
                                FD_WP = DT_WP.Rows[0]["Present"].ToString();
                            }

                            //Half Day Present   

                            SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                            SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),0)[Present] From (";
                            SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                            SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                            SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And B.CatName Not in ('STAFF','MANAGER','OFFICER') "; 
                            SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                            SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                            DT_WP = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_WP.Rows.Count > 0)
                            {
                                HD_WP = DT_WP.Rows[0]["Present"].ToString();
                            }

                            Response.Write("<td>" + (Convert.ToDecimal(FD_WP) + Convert.ToDecimal(HD_WP)).ToString() + "</td>");

                        }
                    }


                    //Total First Shift Days

                    DataTable DT_FS = new DataTable();

                    if (DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "STAFF" || DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "MANAGER" ||
                        DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "OFFICER" || DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "A1")
                    {
                        SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                        SSQL = SSQL + " And B.CatName in ('STAFF','MANAGER','OFFICER') "; 
                        SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And A.Shift in ('GENERAL','SHIFT1','SHIFT4','No Shift') ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_FS.Rows.Count > 0)
                        {
                            Response.Write("<td>" + DT_FS.Rows[0]["Present"].ToString() + "</td>");
                        }
                        else
                        {
                            Response.Write("<td>0.00</td>");
                        }
                    }
                    else
                    {
                        if (SessionLcode == "PRECOT - K" || SessionLcode == "PRECOT - M")
                        {
                            SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                            SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                            SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And B.CatName Not in ('STAFF','MANAGER','OFFICER') "; 
                            SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And A.Shift in ('GENERAL','SHIFT1','SHIFT4','No Shift') ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                            DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_FS.Rows.Count > 0)
                            {
                                Response.Write("<td>" + DT_FS.Rows[0]["Present"].ToString() + "</td>");
                            }
                            else
                            {
                                Response.Write("<td>0.00</td>");
                            }
                        }
                        else
                        {
                            string FD_FS = "0";
                            string HD_FS = "0";

                            //Full Day Present   

                            SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                            SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                            SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And B.CatName Not in ('STAFF','MANAGER','OFFICER') "; 
                            SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                            SSQL = SSQL + " And A.Shift in('GENERAL','SHIFT1','SHIFT4','No Shift') ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                            DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_FS.Rows.Count > 0)
                            {
                                FD_FS = DT_FS.Rows[0]["Present"].ToString();
                            }

                            //Half Day Present   

                            SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                            SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),'0.00')[Present] From (";
                            SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                            SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                            SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And B.CatName Not in ('STAFF','MANAGER','OFFICER') "; 
                            SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                            SSQL = SSQL + " And A.Shift in('GENERAL','SHIFT1','SHIFT4','No Shift') ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                            DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_FS.Rows.Count > 0)
                            {
                                HD_FS = DT_FS.Rows[0]["Present"].ToString();
                            }

                            Response.Write("<td>" + (Convert.ToDecimal(FD_FS) + Convert.ToDecimal(HD_FS)).ToString() + "</td>");
                        }
                    }

                    //Total Second Shift Days

                    DataTable DT_SS = new DataTable();

                    if (DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "STAFF" || DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "MANAGER" ||
                        DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "OFFICER" || DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "A1")
                    {
                        SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                        SSQL = SSQL + " And B.CatName in ('STAFF','MANAGER','OFFICER') "; 
                        SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And A.Shift='SHIFT2' ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_SS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_SS.Rows.Count > 0)
                        {
                            Response.Write("<td>" + DT_SS.Rows[0]["Present"].ToString() + "</td>");
                        }
                        else
                        {
                            Response.Write("<td>0.00</td>");
                        }
                    }
                    else
                    {
                        if (SessionLcode == "PRECOT - K" || SessionLcode == "PRECOT - M")
                        {
                            SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                            SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                            SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And B.CatName Not in ('STAFF','MANAGER','OFFICER') "; 
                            SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And A.Shift='SHIFT2' ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                            DT_SS = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_SS.Rows.Count > 0)
                            {
                                Response.Write("<td>" + DT_SS.Rows[0]["Present"].ToString() + "</td>");
                            }
                            else
                            {
                                Response.Write("<td>0.00</td>");
                            }
                        }
                        else
                        {
                            string FD_SS = "0";
                            string HD_SS = "0";

                            //Full Day Present   

                            SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                            SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                            SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And B.CatName Not in ('STAFF','MANAGER','OFFICER') "; 
                            SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and A.Shift='SHIFT2' ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                            DT_SS = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_SS.Rows.Count > 0)
                            {
                                FD_SS = DT_SS.Rows[0]["Present"].ToString();
                            }

                            //Half Day Present   

                            SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                            SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),'0.00') [Present] From (";
                            SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                            SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                            SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And B.CatName Not in ('STAFF','MANAGER','OFFICER') "; 
                            SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and A.Shift='SHIFT2' ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                            DT_SS = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_SS.Rows.Count > 0)
                            {
                                HD_SS = DT_SS.Rows[0]["Present"].ToString();
                            }

                            Response.Write("<td>" + (Convert.ToDecimal(FD_SS) + Convert.ToDecimal(HD_SS)).ToString() + "</td>");
                        }
                    }


                    //Total Third Shift Days

                    DataTable DT_TS = new DataTable();

                    if (DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "STAFF" || DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "MANAGER" ||
                        DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "OFFICER" || DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "A1")
                    {
                        SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                        SSQL = SSQL + " And B.CatName in ('STAFF','MANAGER','OFFICER') "; 
                        SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And A.Shift in ('SHIFT3','SHIFT5') ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_TS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_TS.Rows.Count > 0)
                        {
                            Response.Write("<td>" + DT_TS.Rows[0]["Present"].ToString() + "</td>");
                        }
                        else
                        {
                            Response.Write("<td>0.00</td>");
                        }
                    }
                    else
                    {
                        if (SessionLcode == "PRECOT - K" || SessionLcode == "PRECOT - M")
                        {
                            SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                            SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                            SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And B.CatName Not in ('STAFF','MANAGER','OFFICER') "; 
                            SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And A.Shift in ('SHIFT3','SHIFT5') ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                            DT_TS = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_TS.Rows.Count > 0)
                            {
                                Response.Write("<td>" + DT_TS.Rows[0]["Present"].ToString() + "</td>");
                            }
                            else
                            {
                                Response.Write("<td>0.00</td>");
                            }
                        }
                        else
                        {
                            string FD_TS = "0";
                            string HD_TS = "0";

                            //Full Day Present   

                            SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                            SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                            SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And B.CatName Not in ('STAFF','MANAGER','OFFICER') "; 
                            SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                            SSQL = SSQL + " And A.Shift in('SHIFT3','SHIFT5') ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                            DT_TS = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_TS.Rows.Count > 0)
                            {
                                FD_TS = DT_TS.Rows[0]["Present"].ToString();
                            }

                            //Half Day Present   

                            SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                            SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),'0.00')[Present] From (";
                            SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                            SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                            SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And B.CatName Not in ('STAFF','MANAGER','OFFICER') "; 
                            SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                            SSQL = SSQL + " And A.Shift in('SHIFT3','SHIFT5') ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                            DT_TS = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_TS.Rows.Count > 0)
                            {
                                HD_TS = DT_TS.Rows[0]["Present"].ToString();
                            }

                            Response.Write("<td>" + (Convert.ToDecimal(FD_TS) + Convert.ToDecimal(HD_TS)).ToString() + "</td>");
                        }
                    }


                    //Total OnDuty----------------------------------------------------------------------------------------------------------

                    DataTable DT_OD = new DataTable();

                    string FD_OD = "0";
                    string HD_OD = "0";

                    SSQL = " Select isnull(Sum(Cast(Days as Decimal(18,2))),'0.00')[OD_Days] from OnDuty_Mst A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.TokenNo and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3'  ";
                    SSQL = SSQL + " And A.TokenNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And (WorkType='OnDuty' or WorkType='ON Duty') and Days<>'0' ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_OD = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_OD.Rows.Count > 0)
                    {
                        FD_OD = DT_OD.Rows[0]["OD_Days"].ToString();
                    }

                    SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), Cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8 ";
                    SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),'0.00')[Present] From (";
                    SSQL = SSQL + " Select Sum(cast(A.Total_Hrs as decimal(18,2))) Hrs, cast((Sum(cast(A.Total_Hrs as decimal(18,2)))/8) as decimal(18,2)) as Days ";
                    SSQL = SSQL + " From OnDuty_Mst A Inner join Employee_Mst B on B.ExistingCode=A.TokenNo and B.CompCode=A.CompCode And B.LocCode=A.LocCode";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3' ";
                    SSQL = SSQL + " And A.TokenNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And (WorkType='OnDuty' or WorkType='ON Duty') and Days='0' ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ) as p";

                    DT_OD = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_OD.Rows.Count > 0)
                    {
                        HD_OD = DT_OD.Rows[0]["Present"].ToString();
                    }

                    Response.Write("<td>" + (Convert.ToDecimal(FD_OD) + Convert.ToDecimal(HD_OD)).ToString() + "</td>");

                    //----------------------------------------------------------------------------------------------------------


                    //All Leave Types

                    DataTable DT_LV1 = new DataTable();
                    //CO Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP='CO'";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";
                    DT_LV1 = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_LV1.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV1.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }
                    //CL Add                    
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP='CL'";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";
                    DT_LV1 = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_LV1.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV1.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }
                    //EL Add                    
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP='EL'";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";
                    DT_LV1 = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_LV1.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV1.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    //SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    //SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('CO','CL','EL')";
                    //SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    //SSQL = SSQL + " Group by LOP ";

                    //DT_LV1 = objdata.RptEmployeeMultipleDetails(SSQL);

                    //if (DT_LV1.Rows.Count > 0)
                    //{
                    //    for (int l = 0; l < DT_LV1.Rows.Count; l++)
                    //    {
                    //        //CO
                    //        if (DT_LV1.Rows[l]["LOP"].ToString() == "CO")
                    //        {
                    //            Response.Write("<td>" + DT_LV1.Rows[l]["LeaveDays"].ToString() + "</td>");
                    //        }
                    //        else
                    //        {
                    //            Response.Write("<td>0.00</td>");
                    //        }

                    //        if (DT_LV1.Rows[l]["LOP"].ToString() == "CL")
                    //        {
                    //            Response.Write("<td>" + DT_LV1.Rows[l]["LeaveDays"].ToString() + "</td>");
                    //        }
                    //        else
                    //        {
                    //            Response.Write("<td>0.00</td>");
                    //        }


                    //        if (DT_LV1.Rows[l]["LOP"].ToString() == "EL")
                    //        {
                    //            Response.Write("<td>" + DT_LV1.Rows[l]["LeaveDays"].ToString() + "</td>");
                    //        }
                    //        else
                    //        {
                    //            Response.Write("<td>0.00</td>");
                    //        }
                    //    }
                    //}
                    //else
                    //{
                    //    Response.Write("<td>0.00</td>");
                    //    Response.Write("<td>0.00</td>");
                    //    Response.Write("<td>0.00</td>");
                    //}

                    //Total Absent-----------------------------------------------------


                    DataTable DT_Q_DOJ = new DataTable();

                    string FMDate_DOJ = Convert.ToDateTime(FromDate).ToString("dd/MM/yyyy");

                    SSQL = "Select * from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And DATENAME(MM,DOJ)=DATENAME(MM,Convert(Date,'" + FMDate_DOJ + "',105)) And YEAR(DOJ)=YEAR('" + FMDate_DOJ + "')";

                    DT_Q_DOJ = objdata.RptEmployeeMultipleDetails(SSQL);

                    DataTable DT_A = new DataTable();
                    DateTime Date1_A = Convert.ToDateTime(FromDate);
                    DateTime Date2_A = Convert.ToDateTime(ToDate);

                    if (DT_Q_DOJ.Rows.Count > 0)
                    {
                        Date1_A = Convert.ToDateTime(DT_Q_DOJ.Rows[0]["DOJ"].ToString());
                    }

                    int daycount_A = (int)((Date2_A - Date1_A).TotalDays);
                    int daysAdded_A = daycount_A + 1;

                    string Final_Total_Days = "0";
                    string Final_Absent_Days = "0";
                    string Total_Leave_And_OD_Days = "0";
                    string Total_Present_Days = Fotter_Summary_Tot_Present;
                    Final_Total_Days = daysAdded_A.ToString();

                    SSQL = " Select Sum(isnull(P.OD_Days,0)) as OD_Days,Sum(isnull(P.WeekOff,0)) as [WeekOff],Sum(isnull(P.LeaveDays,0)) as [LeaveDays] From (";

                    SSQL = SSQL + " Select isnull(Sum(Cast(Days as Decimal(18,2))),'0.00')[OD_Days],0[WeekOff],0[LeaveDays] from OnDuty_Mst A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.TokenNo and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3'  ";
                    SSQL = SSQL + " And A.TokenNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And (WorkType='OnDuty' or WorkType='ON Duty') and Days<>'0' ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    SSQL = SSQL + " UNION ALL";

                    SSQL = SSQL + " Select 0 [OD_Days],isnull(Count(*),0)[WeekOff],0[LeaveDays] from LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And A.Wh_Count ='1.0' ";
                    //SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + DOJ + "',103) ";

                    SSQL = SSQL + " UNION ALL ";

                    SSQL = SSQL + " Select 0 [OD_Days],0[WeekOff],Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' and  Loccode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And LeaveStatus='3' and ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103)  ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And LeaveType <> 'Weekly Off'";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103)";

                    SSQL = SSQL + " UNION ALL ";

                    SSQL = SSQL + " Select 0 [OD_Days],0[WeekOff],Isnull(Count(*),'0')[LeaveDays] from NFH_Mst A ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                    SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + DOJ + "',103)";
                    SSQL = SSQL + ")P ";

                    DT_A = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_A.Rows.Count > 0)
                    {
                        Total_Leave_And_OD_Days = (Convert.ToDecimal(DT_A.Rows[0]["LeaveDays"].ToString()) + Convert.ToDecimal(DT_A.Rows[0]["OD_Days"].ToString())).ToString();
                        Total_Leave_And_OD_Days = (Convert.ToDecimal(Total_Leave_And_OD_Days) + Convert.ToDecimal(DT_A.Rows[0]["WeekOff"].ToString())).ToString();
                    }
                    Final_Absent_Days = (Convert.ToDecimal(Final_Total_Days) - (Convert.ToDecimal(Total_Leave_And_OD_Days) + Convert.ToDecimal(Total_Present_Days))).ToString();
                    if (Convert.ToDecimal(Final_Absent_Days) <= 0)
                    {
                        Final_Absent_Days = "0";
                    }
                    Response.Write("<td>" + Final_Absent_Days + "</td>");



                    //ESL Leave

                    DataTable DT_LV2 = new DataTable();

                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('ESL')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV2 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV2.Rows.Count > 0)
                    {
                        for (int l = 0; l < DT_LV2.Rows.Count; l++)
                        {
                            if (DT_LV2.Rows[l]["LOP"].ToString() == "ESL")
                            {
                                Response.Write("<td>" + DT_LV2.Rows[l]["LeaveDays"].ToString() + "</td>");
                            }
                            else
                            {
                                Response.Write("<td>0.00</td>");
                            }
                        }
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }


                    //Total Holiday(NFH)

                    DataTable DT_NFH = new DataTable();

                    SSQL = " Select Isnull(Count(*),'0')[NFH] from NFH_Mst A ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                    SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + DOJ + "',103)";

                    DT_NFH = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_NFH.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_NFH.Rows[0]["NFH"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }


                    //Total Weekly Off

                    DataTable DT_WO = new DataTable();

                    SSQL = " Select isnull(Count(*),0)[WeekOff] from LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And A.Wh_Count ='1.0' ";
                    //SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + DOJ + "',103) ";
                    SSQL = SSQL + "";

                    DT_WO = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_WO.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_WO.Rows[0]["WeekOff"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //Total Permission

                    DataTable DT_PM = new DataTable();

                    SSQL = " Select Isnull(Sum(Permin),'0.00')[Permission] from MstPermission ";
                    SSQL = SSQL + " Where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "'  And Status='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And CONVERT(datetime,FDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,FDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,TDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,TDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_PM = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_PM.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_PM.Rows[0]["Permission"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }


                    //Total Holiday Present

                    DataTable DT_HP = new DataTable();

                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A  ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Inner join NFH_Mst C on C.CompCode=A.CompCode And C.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) = CONVERT(datetime,C.NFHDate,103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_HP = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_HP.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_HP.Rows[0]["Present"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //Total Work on Holdiay

                    DataTable DT_WOH = new DataTable();

                    SSQL = " Select isnull(Sum(Cast(Days as Decimal(18,2))),'0.00')[WOH] From OnDuty_Mst A ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3' ";
                    SSQL = SSQL + " And A.TokenNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And WorkType='Work On Holiday' ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_WOH = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_WOH.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_WOH.Rows[0]["WOH"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //LOP

                    DataTable DT_LV3 = new DataTable();

                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('LOP')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV3 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV3.Rows.Count > 0)
                    {
                        for (int l = 0; l < DT_LV3.Rows.Count; l++)
                        {
                            if (DT_LV3.Rows[l]["LOP"].ToString() == "LOP")
                            {
                                Response.Write("<td>" + DT_LV3.Rows[l]["LeaveDays"].ToString() + "</td>");
                            }
                            else
                            {
                                Response.Write("<td>0.00</td>");
                            }
                        }
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //Total OT Hour

                    DataTable DT_OT = new DataTable();

                    SSQL = " Select Isnull(Sum(Cast(OTHrs as decimal(18,2))),'0.00')[OT_Hr] from OTHours where CCode='" + SessionCcode + "'  ";
                    SSQL = SSQL + " And LCode='" + SessionLcode + "' And Status='3' And TokenNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And CONVERT(datetime,TranDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,TranDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_OT = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_OT.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_OT.Rows[0]["OT_Hr"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }


                    DataTable DT_LV4 = new DataTable();
                    //PL Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('PL')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";
                    DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_LV4.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }
                    //LTA Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('LTA')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";
                    DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_LV4.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }
                    //ALW Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('ALW')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";
                    DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_LV4.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }


                    //LOD Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('LOD')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";
                    DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_LV4.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //NW Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('NW')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";
                    DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_LV4.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //Total Work Hour

                    DataTable DT_WH = new DataTable();

                    SSQL = " Select isnull(Sum(Cast(Total_hrs as Decimal(18,2))),'0.00')[WH] From OnDuty_Mst A ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3' ";
                    SSQL = SSQL + " And A.TokenNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And WorkType='Extra Hours' ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_WH = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_WH.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_WH.Rows[0]["WH"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //SU Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('SU')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";
                    DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_LV4.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    Response.Write("<td>" + daysAdded.ToString() + "</td>");


                    Response.Write("</tr>");

                    //SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    //SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    //SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('PL','LTA','ALW','NW')";
                    //SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    //SSQL = SSQL + " Group by LOP ";

                    //DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);

                    //if (DT_LV4.Rows.Count > 0)
                    //{
                    //    for (int l = 0; l < DT_LV4.Rows.Count; l++)
                    //    {
                    //        if (DT_LV4.Rows[l]["LOP"].ToString() == "PL")
                    //        {
                    //            Response.Write("<td>" + DT_LV4.Rows[l]["LeaveDays"].ToString() + "</td>");
                    //        }
                    //        else
                    //        {
                    //            Response.Write("<td>0.00</td>");
                    //        }


                    //        if (DT_LV4.Rows[l]["LOP"].ToString() == "LTA")
                    //        {
                    //            Response.Write("<td>" + DT_LV4.Rows[l]["LeaveDays"].ToString() + "</td>");
                    //        }
                    //        else
                    //        {
                    //            Response.Write("<td>0.00</td>");
                    //        }


                    //        if (DT_LV4.Rows[l]["LOP"].ToString() == "ALW")
                    //        {
                    //            Response.Write("<td>" + DT_LV4.Rows[l]["LeaveDays"].ToString() + "</td>");
                    //        }
                    //        else
                    //        {
                    //            Response.Write("<td>0.00</td>");
                    //        }


                    //        if (DT_LV4.Rows[l]["LOP"].ToString() == "NW")
                    //        {
                    //            Response.Write("<td>" + DT_LV4.Rows[l]["LeaveDays"].ToString() + "</td>");
                    //        }
                    //        else
                    //        {
                    //            Response.Write("<td>0.00</td>");
                    //        }
                    //    }
                    //}
                    //else
                    //{
                    //    Response.Write("<td>0.00</td>");
                    //    Response.Write("<td>0.00</td>");
                    //    Response.Write("<td>0.00</td>");
                    //    Response.Write("<td>0.00</td>");
                    //}
                    //-----------------------------------------------------------------



                }
                //Leave Type Total Query

                Response.Write("</table>");
            }

            Response.End();
            Response.Clear();
        }
        catch (Exception ex)
        {
            txtReport_Err.Text = ex.Message.ToString();
        }

    }

    private void BetweenDate_Full_Details_Report_PH_Unit()
    {
        try
        {
            string query = "";
            DataTable DT_SH = new DataTable();
            DataTable DT_Comm = new DataTable();
            DataTable DT_LType = new DataTable();
            string[] FromDate_Split;
            string Month_Str = "";
            string Year_Str = "";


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
            //using (ExcelPackage package = new ExcelPackage())
            //{
            //var sheet = package.Workbook.Worksheets.Add("Sheet1");
            string attachment = "attachment;filename=Between_Date_Attendance_Report_" + Convert.ToDateTime(DateTime.Now).ToString("mmss") + ".xls";
            Response.ClearContent();


            //Response.BufferOutput = true; //Buffer output before sending.
            Response.AddHeader("content-disposition", attachment);
            //Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            Response.ContentType = "application/ms-excel";

            grid.HeaderStyle.Font.Bold = true;
            System.IO.StringWriter stw = new System.IO.StringWriter();
            HtmlTextWriter htextw = new HtmlTextWriter(stw);
            grid.RenderControl(htextw);

            DataTable DT_Date = new DataTable();
            string From_Date_Display = "";
            string To_Date_Display = "";
            query = "Select convert(varchar(20),Convert(date,'" + FromDate + "',103),106) as From_Date,convert(varchar(20),Convert(date,'" + ToDate + "',103),106) as To_Date";
            DT_Date = objdata.RptEmployeeMultipleDetails(query);
            if (DT_Date.Rows.Count != 0)
            {
                From_Date_Display = DT_Date.Rows[0]["From_Date"].ToString();
                To_Date_Display = DT_Date.Rows[0]["To_Date"].ToString();
            }

            //stw.Write("\r\n\r\n<worksheetoptions xmlns=\"urn:schemas-microsoft-com:office:excel\" >< pagesetup >< layout x: orientation = \"Landscape\" xmlns: x = \"#unknown\" >< pagemargins x: bottom = \"0.5\" x: left = \"0.5\" x: right = \"0.5\" x: top = \"0.5\" ></ pagemargins ></ layout ></ pagesetup >< fittopage />< print x: fitwidth = \"1\" x: fitheight = \"1000\" xmlns: x = \"#unknown\" /></ worksheetoptions > ");

            Response.Write("<table>");
            Response.Write("<tr Font-Bold='true' align='center'>");
            Response.Write("<td colspan='31'>");
            Response.Write("<a style=\"font-weight:bold\">PREMIER LIMITED - PH</a>");
            Response.Write("</td>");
            Response.Write("</tr>");
            Response.Write("<tr Font-Bold='true' align='center'>");
            Response.Write("<td colspan='31'>Hassan</td>");
            Response.Write("</tr>");
            Response.Write("<tr Font-Bold='true' align='center'>");
            Response.Write("<td colspan='31'>Attendance Report From " + From_Date_Display + " To " + To_Date_Display + "</td>");
            Response.Write("</tr>");
            Response.Write("<tr Font-Bold='true' align='center'>");
            Response.Write("<td colspan='31'>");
            Response.Write("<a style=\"font-weight:bold\">Shift: All , Half: All</a>");
            Response.Write("</td>");
            Response.Write("</tr>");
            Response.Write("<tr Font-Bold='true' align='center'>");
            Response.Write("<td></td>");
            Response.Write("</tr>");
            Response.Write("</table>");

            //header add
            Response.Write("<table style='font-weight:bold;border-style: dotted;'>");
            Response.Write("<tr Font-Bold='true' align='center' style='font-weight:bold;border-style: dotted;background-color: #FFFF99;'>");
            Response.Write("<td style='border-style: dotted;'>S.No</td><td colspan='3'style='border-style: dotted;'>Employee No</td>");
            Response.Write("<td colspan='6'style='border-style: dotted;'>Name</td>");
            //Leave Type Add
            //for (int i = 0; i < DT_LType.Rows.Count; i++)
            //{
            //    Response.Write("<td>" + DT_LType.Rows[i]["ShortName"].ToString() + "</td>");
            //}

            Response.Write("<td>P</td>");
            //Response.Write("<td>HD</td>");
            Response.Write("<td>WP</td>");
            Response.Write("<td>GS</td>");
            Response.Write("<td>FS</td>");
            Response.Write("<td>SS</td>");
            Response.Write("<td>TS</td>");
            Response.Write("<td>OD</td>");
            Response.Write("<td>CO</td>");
            Response.Write("<td>CL</td>");
            Response.Write("<td>EL</td>");
            Response.Write("<td>A</td>");
            Response.Write("<td>ESL</td>");
            Response.Write("<td>H</td>");
            Response.Write("<td>WO</td>");
            Response.Write("<td>PM</td>");
            Response.Write("<td>HP</td>");
            Response.Write("<td>WOH</td>");
            Response.Write("<td>LOP</td>");
            Response.Write("<td>OTH</td>");
            //Response.Write("<td>PL</td>");
            Response.Write("<td>LTA</td>");
            //Response.Write("<td>ALW</td>");
            //Response.Write("<td>NW</td>");
            //Response.Write("<td>WH</td>");

            //Total Add
            Response.Write("<td>Total</td>");
            Response.Write("</tr>");
            Response.Write("</table>");

            DateTime Date1 = Convert.ToDateTime(FromDate);
            DateTime Date2 = Convert.ToDateTime(ToDate);
            int daycount = (int)((Date2 - Date1).TotalDays);
            int daysAdded = daycount + 1;

            Response.Write("<table style='font-weight:bold;border-style: dotted;'>");
            Response.Write("<tr style='font-weight:bold;border-style: dotted;background-color: #FFFF99;' align='center'>");
            Response.Write("<td></td>");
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
                Response.Write("<td>" + Day_Disp.ToString() + "</td>");
            }
            Response.Write("</tr>");
            Response.Write("</table>");



            SSQL = " Select Distinct Wages,ExistingCode,FirstName from LogTime_Days where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
            SSQL = SSQL + " And CONVERT(Date, Attn_Date,103) >= CONVERT(Date, '" + FromDate + "', 103)";
            SSQL = SSQL + " And CONVERT(Date, Attn_Date,103) <= CONVERT(Date, '" + ToDate + "', 103)";

            if (TokenNo != "")
            {
                SSQL = SSQL + " And ExistingCode = '" + TokenNo + "'";
            }

            if (WagesType != "-Select-")
            {
                SSQL = SSQL + " And Wages = '" + WagesType + "'";
            }

            SSQL = SSQL + " Order by Wages,ExistingCode Asc";

            DT_SH = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT_SH.Rows.Count != 0)
            {
                Response.Write("<table style='border-style: dotted;'>");

                string OLD_Employee_Wages = "";
                for (int i = 0; i < DT_SH.Rows.Count; i++)
                {
                    //Get Employee Week off
                    string Emp_WH_name = "";

                    query = "Select WeekOff,CatName from Employee_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    query = query + " And ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";

                    DT_Comm = objdata.RptEmployeeMultipleDetails(query);

                    if (DT_Comm.Rows.Count != 0)
                    {
                        Emp_WH_name = DT_Comm.Rows[0]["WeekOff"].ToString();
                    }
                    if (i == 0)
                    {
                        Response.Write("<tr style='font-weight:bold;border-style: dotted;'>");
                        Response.Write("<td colspan='31'>" + DT_SH.Rows[i]["Wages"].ToString() + "</td>");
                        Response.Write("</tr>");
                        OLD_Employee_Wages = DT_SH.Rows[i]["Wages"].ToString();
                    }
                    else
                    {
                        if (OLD_Employee_Wages.ToString().ToUpper() != DT_SH.Rows[i]["Wages"].ToString().ToUpper())
                        {
                            Response.Write("<tr style='font-weight:bold;border-style: dotted;'>");
                            Response.Write("<td colspan='31'>" + DT_SH.Rows[i]["Wages"].ToString() + "</td>");
                            Response.Write("</tr>");
                            OLD_Employee_Wages = DT_SH.Rows[i]["Wages"].ToString();
                        }
                        else
                        {
                            Response.Write("<tr style='font-weight:bold;border-style: dotted;'>");
                            Response.Write("<td colspan='31'></td>");
                            Response.Write("</tr>");
                        }
                    }


                    Response.Write("<tr style='font-weight:bold;border-style: dotted;'>");
                    Response.Write("<td>" + (Convert.ToDecimal(i) + Convert.ToDecimal(1)).ToString() + "</td>");
                    Response.Write("<td colspan='3'>" + DT_SH.Rows[i]["ExistingCode"].ToString() + "</td>");
                    Response.Write("<td colspan='6'>" + DT_SH.Rows[i]["FirstName"].ToString() + "</td>");

                    ////Leave Type Total Add
                    //for (int j = 0; j < DT_LType.Rows.Count; j++)
                    //{
                    //    //Leave Type Total Query
                    //    if (DT_LType.Rows[j]["ShortName"].ToString() == "OTH")
                    //    {
                    //        query = "Select '0' as P,isnull(Sum(cast(OTHrs as decimal(18,2))),0) as OT from OTHours where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "'";
                    //        query = query + " And TokenNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    //        query = query + " And CONVERT(Date, Trandate,103) >= CONVERT(Date, '" + FromDate + "', 103)";
                    //        query = query + " And CONVERT(Date, Trandate,103) <= CONVERT(Date, '" + ToDate + "', 103)";
                    //    }
                    //    else
                    //    {
                    //        query = "Select isnull(Sum(Present),0) as P,isnull(Sum(OT_Hrs),0) as OT from Logtime_Days where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    //        query = query + " And ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And Attn_Status='" + DT_LType.Rows[j]["ShortName"].ToString() + "'";
                    //        query = query + " And CONVERT(Date, Attn_Date,103) >= CONVERT(Date, '" + FromDate + "', 103)";
                    //        query = query + " And CONVERT(Date, Attn_Date,103) <= CONVERT(Date, '" + ToDate + "', 103)";
                    //    }
                    //    DT_Comm = objdata.RptEmployeeMultipleDetails(query);
                    //    if (DT_Comm.Rows.Count != 0)
                    //    {
                    //        if (DT_LType.Rows[j]["ShortName"].ToString() == "OTH")
                    //        {
                    //            Response.Write("<td>" + DT_Comm.Rows[0]["OT"].ToString() + "</td>");
                    //        }
                    //        else
                    //        {
                    //            Response.Write("<td>" + DT_Comm.Rows[0]["P"].ToString() + "</td>");
                    //        }
                    //    }
                    //    else
                    //    {
                    //        Response.Write("<td>" + "0" + "</td>");
                    //    }

                    //}


                    //Summary Details

                    //Total Present

                    DataTable DT_P = new DataTable();
                    string Top_Summary_Tot_Present = "0";
                    if (DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "STAFF" || DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "A1")
                    {

                        SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                        SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                        SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_P.Rows.Count > 0)
                        {
                            Response.Write("<td>" + DT_P.Rows[0]["Present"].ToString() + "</td>");
                            Top_Summary_Tot_Present = DT_P.Rows[0]["Present"].ToString();
                        }
                        else
                        {
                            Response.Write("<td>0.00</td>");
                        }


                        //SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                        //SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        //SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                        //SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and A.Present<>1  ";
                        //SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                        //SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        //SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        //DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                        //if (DT_P.Rows.Count > 0)
                        //{
                        //    Response.Write("<td>" + DT_P.Rows[0]["Present"].ToString() + "</td>");
                        //}
                        //else
                        //{
                        //    Response.Write("<td>0.00</td>");
                        //}
                    }
                    else
                    {
                        string FD_P = "0";
                        string HD_P = "0";

                        //Full Day Present   

                        SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                        SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                        SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_P.Rows.Count > 0)
                        {
                            FD_P = DT_P.Rows[0]["Present"].ToString();
                        }

                        //Half Day Present   

                        SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                        SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),0)[Present],";
                        SSQL = SSQL + " isnull(LEFT(Days, CHARINDEX('.', Days)-1),0) [RD_Day] From (";

                        SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                        SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                        SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                        DT_P = objdata.RptEmployeeMultipleDetails(SSQL);
                        string HRD_P = "0";
                        if (DT_P.Rows.Count > 0)
                        {
                            HD_P = DT_P.Rows[0]["Present"].ToString();
                            HRD_P = DT_P.Rows[0]["RD_Day"].ToString();
                        }
                        Top_Summary_Tot_Present = (Convert.ToDecimal(FD_P) + Convert.ToDecimal(HD_P)).ToString();
                        Response.Write("<td>" + (Convert.ToDecimal(FD_P) + Convert.ToDecimal(HD_P)).ToString() + "</td>");
                        //Response.Write("<td>" + HRD_P + "</td>");


                    }

                    //Total Weekoff Present Day

                    DataTable DT_WP = new DataTable();

                    if (DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "STAFF" || DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "A1")
                    {

                        SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                        SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                        SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_WP = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_WP.Rows.Count > 0)
                        {
                            Response.Write("<td>" + DT_WP.Rows[0]["Present"].ToString() + "</td>");
                        }
                        else
                        {
                            Response.Write("<td>0.00</td>");
                        }
                    }
                    else
                    {
                        string FD_WP = "0";
                        string HD_WP = "0";

                        //Full Day Present   

                        SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                        SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                        SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_WP = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_WP.Rows.Count > 0)
                        {
                            FD_WP = DT_WP.Rows[0]["Present"].ToString();
                        }

                        //Half Day Present   

                        SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                        SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),0)[Present] From (";
                        SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                        SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                        SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                        DT_WP = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_WP.Rows.Count > 0)
                        {
                            HD_WP = DT_WP.Rows[0]["Present"].ToString();
                        }

                        Response.Write("<td>" + (Convert.ToDecimal(FD_WP) + Convert.ToDecimal(HD_WP)).ToString() + "</td>");


                    }

                    //Total General Shift Days

                    DataTable DT_GS = new DataTable();

                    if (DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "STAFF" || DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "A1")
                    {
                        SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                        SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And A.Shift in ('GENERAL') ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_GS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_GS.Rows.Count > 0)
                        {
                            Response.Write("<td>" + DT_GS.Rows[0]["Present"].ToString() + "</td>");
                        }
                        else
                        {
                            Response.Write("<td>0.00</td>");
                        }
                    }
                    else
                    {
                        string FD_GS = "0";
                        string HD_GS = "0";

                        //Full Day Present   

                        SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                        SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                        SSQL = SSQL + " And A.Shift in ('GENERAL') ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_GS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_GS.Rows.Count > 0)
                        {
                            FD_GS = DT_GS.Rows[0]["Present"].ToString();
                        }

                        //Half Day Present   

                        SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                        SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),'0.00')[Present] From (";
                        SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                        SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                        SSQL = SSQL + " And A.Shift in ('GENERAL') ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                        DT_GS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_GS.Rows.Count > 0)
                        {
                            HD_GS = DT_GS.Rows[0]["Present"].ToString();
                        }

                        Response.Write("<td>" + (Convert.ToDecimal(FD_GS) + Convert.ToDecimal(HD_GS)).ToString() + "</td>");

                    }

                    //Total First Shift Days

                    DataTable DT_FS = new DataTable();

                    if (DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "STAFF" || DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "A1")
                    {
                        SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                        SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And A.Shift in ('SHIFT1','SHIFT4','No Shift') ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_FS.Rows.Count > 0)
                        {
                            Response.Write("<td>" + DT_FS.Rows[0]["Present"].ToString() + "</td>");
                        }
                        else
                        {
                            Response.Write("<td>0.00</td>");
                        }
                    }
                    else
                    {
                        string FD_FS = "0";
                        string HD_FS = "0";

                        //Full Day Present   

                        SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                        SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                        SSQL = SSQL + " And A.Shift in('SHIFT1','SHIFT4','No Shift') ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_FS.Rows.Count > 0)
                        {
                            FD_FS = DT_FS.Rows[0]["Present"].ToString();
                        }

                        //Half Day Present   

                        SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                        SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),'0.00')[Present] From (";
                        SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                        SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                        SSQL = SSQL + " And A.Shift in('SHIFT1','SHIFT4','No Shift') ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                        DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_FS.Rows.Count > 0)
                        {
                            HD_FS = DT_FS.Rows[0]["Present"].ToString();
                        }

                        Response.Write("<td>" + (Convert.ToDecimal(FD_FS) + Convert.ToDecimal(HD_FS)).ToString() + "</td>");

                    }

                    //Total Second Shift Days

                    DataTable DT_SS = new DataTable();

                    if (DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "STAFF" || DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "A1")
                    {
                        SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                        SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And A.Shift='SHIFT2' ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_SS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_SS.Rows.Count > 0)
                        {
                            Response.Write("<td>" + DT_SS.Rows[0]["Present"].ToString() + "</td>");
                        }
                        else
                        {
                            Response.Write("<td>0.00</td>");
                        }
                    }
                    else
                    {
                        string FD_SS = "0";
                        string HD_SS = "0";

                        //Full Day Present   

                        SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                        SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and A.Shift='SHIFT2' ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_SS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_SS.Rows.Count > 0)
                        {
                            FD_SS = DT_SS.Rows[0]["Present"].ToString();
                        }

                        //Half Day Present   

                        SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                        SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),'0.00') [Present] From (";
                        SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                        SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and A.Shift='SHIFT2' ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                        DT_SS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_SS.Rows.Count > 0)
                        {
                            HD_SS = DT_SS.Rows[0]["Present"].ToString();
                        }

                        Response.Write("<td>" + (Convert.ToDecimal(FD_SS) + Convert.ToDecimal(HD_SS)).ToString() + "</td>");
                    }


                    //Total Third Shift Days

                    DataTable DT_TS = new DataTable();

                    if (DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "STAFF" || DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "A1")
                    {
                        SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                        SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And A.Shift in ('SHIFT3','SHIFT5') ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_TS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_TS.Rows.Count > 0)
                        {
                            Response.Write("<td>" + DT_TS.Rows[0]["Present"].ToString() + "</td>");
                        }
                        else
                        {
                            Response.Write("<td>0.00</td>");
                        }
                    }
                    else
                    {
                        string FD_TS = "0";
                        string HD_TS = "0";

                        //Full Day Present   

                        SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                        SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                        SSQL = SSQL + " And A.Shift in('SHIFT3','SHIFT5') ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_TS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_TS.Rows.Count > 0)
                        {
                            FD_TS = DT_TS.Rows[0]["Present"].ToString();
                        }

                        //Half Day Present   

                        SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                        SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),'0.00')[Present] From (";
                        SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                        SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                        SSQL = SSQL + " And A.Shift in('SHIFT3','SHIFT5') ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                        DT_TS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_TS.Rows.Count > 0)
                        {
                            HD_TS = DT_TS.Rows[0]["Present"].ToString();
                        }

                        Response.Write("<td>" + (Convert.ToDecimal(FD_TS) + Convert.ToDecimal(HD_TS)).ToString() + "</td>");
                    }


                    //Total OnDuty----------------------------------------------------------------------------------------------------------

                    DataTable DT_OD = new DataTable();

                    string FD_OD = "0";
                    string HD_OD = "0";

                    SSQL = " Select isnull(Sum(Cast(Days as Decimal(18,2))),'0.00')[OD_Days] from OnDuty_Mst A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.TokenNo and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3'  ";
                    SSQL = SSQL + " And A.TokenNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And (WorkType='OnDuty' or WorkType='ON Duty') and Days<>'0' ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_OD = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_OD.Rows.Count > 0)
                    {
                        FD_OD = DT_OD.Rows[0]["OD_Days"].ToString();
                    }

                    SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), Cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8 ";
                    SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),'0.00')[Present] From (";
                    SSQL = SSQL + " Select Sum(cast(A.Total_Hrs as decimal(18,2))) Hrs, cast((Sum(cast(A.Total_Hrs as decimal(18,2)))/8) as decimal(18,2)) as Days ";
                    SSQL = SSQL + " From OnDuty_Mst A Inner join Employee_Mst B on B.ExistingCode=A.TokenNo and B.CompCode=A.CompCode And B.LocCode=A.LocCode";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3' ";
                    SSQL = SSQL + " And A.TokenNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And (WorkType='OnDuty' or WorkType='ON Duty') and Days='0' ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ) as p";

                    DT_OD = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_OD.Rows.Count > 0)
                    {
                        HD_OD = DT_OD.Rows[0]["Present"].ToString();
                    }

                    Response.Write("<td>" + (Convert.ToDecimal(FD_OD) + Convert.ToDecimal(HD_OD)).ToString() + "</td>");

                    //----------------------------------------------------------------------------------------------------------


                    //All Leave Types

                    DataTable DT_LV1 = new DataTable();
                    //CO Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('CO')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";
                    DT_LV1 = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_LV1.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV1.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }
                    //CL Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('CL')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";
                    DT_LV1 = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_LV1.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV1.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }
                    //EL Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('EL')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";
                    DT_LV1 = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_LV1.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV1.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    //SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    //SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('CO','CL','EL')";
                    //SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    //SSQL = SSQL + " Group by LOP ";

                    //DT_LV1 = objdata.RptEmployeeMultipleDetails(SSQL);

                    //if (DT_LV1.Rows.Count > 0)
                    //{
                    //    for (int l = 0; l < DT_LV1.Rows.Count; l++)
                    //    {
                    //        //CO
                    //        if (DT_LV1.Rows[l]["LOP"].ToString() == "CO")
                    //        {
                    //            Response.Write("<td>" + DT_LV1.Rows[l]["LeaveDays"].ToString() + "</td>");
                    //        }
                    //        else
                    //        {
                    //            Response.Write("<td>0.00</td>");
                    //        }

                    //        if (DT_LV1.Rows[l]["LOP"].ToString() == "CL")
                    //        {
                    //            Response.Write("<td>" + DT_LV1.Rows[l]["LeaveDays"].ToString() + "</td>");
                    //        }
                    //        else
                    //        {
                    //            Response.Write("<td>0.00</td>");
                    //        }


                    //        if (DT_LV1.Rows[l]["LOP"].ToString() == "EL")
                    //        {
                    //            Response.Write("<td>" + DT_LV1.Rows[l]["LeaveDays"].ToString() + "</td>");
                    //        }
                    //        else
                    //        {
                    //            Response.Write("<td>0.00</td>");
                    //        }
                    //    }
                    //}
                    //else
                    //{
                    //    Response.Write("<td>0.00</td>");
                    //    Response.Write("<td>0.00</td>");
                    //    Response.Write("<td>0.00</td>");
                    //}

                    //Total Absent-----------------------------------------------------

                    DataTable DT_A = new DataTable();
                    DateTime Date1_A = Convert.ToDateTime(FromDate);
                    DateTime Date2_A = Convert.ToDateTime(ToDate);

                    int daycount_A = (int)((Date2_A - Date1_A).TotalDays);
                    int daysAdded_A = daycount_A + 1;

                    string Final_Total_Days = "0";
                    string Final_Absent_Days = "0";
                    string Total_Leave_And_OD_Days = "0";
                    string Total_Present_Days = Top_Summary_Tot_Present;
                    Final_Total_Days = daysAdded_A.ToString();

                    SSQL = " Select Sum(isnull(P.OD_Days,0)) as OD_Days,Sum(isnull(P.WeekOff,0)) as [WeekOff],Sum(isnull(P.LeaveDays,0)) as [LeaveDays] From (";

                    SSQL = SSQL + " Select isnull(Sum(Cast(Days as Decimal(18,2))),'0.00')[OD_Days],0[WeekOff],0[LeaveDays] from OnDuty_Mst A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.TokenNo and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3'  ";
                    SSQL = SSQL + " And A.TokenNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And (WorkType='OnDuty' or WorkType='ON Duty') and Days<>'0' ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    SSQL = SSQL + " UNION ALL";

                    SSQL = SSQL + " Select 0 [OD_Days],isnull(Count(*),0)[WeekOff],0[LeaveDays] from LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)";

                    SSQL = SSQL + " UNION ALL ";

                    SSQL = SSQL + " Select 0 [OD_Days],0[WeekOff],Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' and  Loccode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And LeaveStatus='3' and ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103)  ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And LeaveType <> 'Weekly Off'";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103))P ";

                    DT_A = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_A.Rows.Count > 0)
                    {
                        Total_Leave_And_OD_Days = (Convert.ToDecimal(DT_A.Rows[0]["LeaveDays"].ToString()) + Convert.ToDecimal(DT_A.Rows[0]["OD_Days"].ToString())).ToString();
                        Total_Leave_And_OD_Days = (Convert.ToDecimal(Total_Leave_And_OD_Days) + Convert.ToDecimal(DT_A.Rows[0]["WeekOff"].ToString())).ToString();
                    }
                    Final_Absent_Days = (Convert.ToDecimal(Final_Total_Days) - (Convert.ToDecimal(Total_Leave_And_OD_Days) + Convert.ToDecimal(Total_Present_Days))).ToString();
                    if (Convert.ToDecimal(Final_Absent_Days) <= 0)
                    {
                        Final_Absent_Days = "0";
                    }
                    Response.Write("<td>" + Final_Absent_Days + "</td>");


                    //ESL Leave

                    DataTable DT_LV2 = new DataTable();

                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('ESL')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV2 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV2.Rows.Count > 0)
                    {
                        for (int l = 0; l < DT_LV2.Rows.Count; l++)
                        {
                            if (DT_LV2.Rows[l]["LOP"].ToString() == "ESL")
                            {
                                Response.Write("<td>" + DT_LV2.Rows[l]["LeaveDays"].ToString() + "</td>");
                            }
                            else
                            {
                                Response.Write("<td>0.00</td>");
                            }
                        }
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }


                    //Total Holiday(NFH)

                    DataTable DT_NFH = new DataTable();

                    SSQL = " Select Isnull(Count(*),'0')[NFH] from NFH_Mst A ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                    SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_NFH = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_NFH.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_NFH.Rows[0]["NFH"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }


                    //Total Weekly Off

                    DataTable DT_WO = new DataTable();

                    SSQL = " Select isnull(Count(*),0)[WeekOff] from LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)";

                    DT_WO = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_WO.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_WO.Rows[0]["WeekOff"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //Total Permission

                    DataTable DT_PM = new DataTable();

                    SSQL = " Select Isnull(Sum(Permin),'0.00')[Permission] from MstPermission ";
                    SSQL = SSQL + " Where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "'  And Status='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And CONVERT(datetime,FDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,FDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,TDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,TDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_PM = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_PM.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_PM.Rows[0]["Permission"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }


                    //Total Holiday Present

                    DataTable DT_HP = new DataTable();

                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A  ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Inner join NFH_Mst C on C.CompCode=A.CompCode And C.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) = CONVERT(datetime,C.NFHDate,103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_HP = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_HP.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_HP.Rows[0]["Present"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //Total Work on Holdiay

                    DataTable DT_WOH = new DataTable();

                    SSQL = " Select isnull(Sum(Cast(Days as Decimal(18,2))),'0.00')[WOH] From OnDuty_Mst A ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3' ";
                    SSQL = SSQL + " And A.TokenNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And WorkType='Work On Holiday' ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_WOH = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_WOH.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_WOH.Rows[0]["WOH"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //LOP

                    DataTable DT_LV3 = new DataTable();

                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('LOP')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV3 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV3.Rows.Count > 0)
                    {
                        for (int l = 0; l < DT_LV3.Rows.Count; l++)
                        {
                            if (DT_LV3.Rows[l]["LOP"].ToString() == "LOP")
                            {
                                Response.Write("<td>" + DT_LV3.Rows[l]["LeaveDays"].ToString() + "</td>");
                            }
                            else
                            {
                                Response.Write("<td>0.00</td>");
                            }
                        }
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //Total OT Hour

                    DataTable DT_OT = new DataTable();

                    SSQL = " Select Isnull(Sum(Cast(OTHrs as decimal(18,2))),'0.00')[OT_Hr] from OTHours where CCode='" + SessionCcode + "'  ";
                    SSQL = SSQL + " And LCode='" + SessionLcode + "' And Status='3' And TokenNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And CONVERT(datetime,TranDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,TranDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_OT = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_OT.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_OT.Rows[0]["OT_Hr"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }


                    DataTable DT_LV4 = new DataTable();
                    ////PL Add
                    //SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    //SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    //SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('PL')";
                    //SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    //SSQL = SSQL + " Group by LOP ";
                    //DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);
                    //if (DT_LV4.Rows.Count > 0)
                    //{
                    //    Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    //}
                    //else
                    //{
                    //    Response.Write("<td>0.00</td>");
                    //}
                    //LTA Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('LTA')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";
                    DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_LV4.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }
                    ////ALW Add
                    //SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    //SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    //SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('ALW')";
                    //SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    //SSQL = SSQL + " Group by LOP ";
                    //DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);
                    //if (DT_LV4.Rows.Count > 0)
                    //{
                    //    Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    //}
                    //else
                    //{
                    //    Response.Write("<td>0.00</td>");
                    //}
                    ////NW Add
                    //SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    //SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    //SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('NW')";
                    //SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    //SSQL = SSQL + " Group by LOP ";
                    //DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);
                    //if (DT_LV4.Rows.Count > 0)
                    //{
                    //    Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    //}
                    //else
                    //{
                    //    Response.Write("<td>0.00</td>");
                    //}

                    //Total Work Hour


                    //Response.Write("<td>0.00</td>");

                    Response.Write("<td>" + daysAdded.ToString() + "</td>");
                    Response.Write("</tr>");

                    //SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    //SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    //SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('PL','LTA','ALW','NW')";
                    //SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    //SSQL = SSQL + " Group by LOP ";

                    //DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);

                    //if (DT_LV4.Rows.Count > 0)
                    //{
                    //    for (int l = 0; l < DT_LV4.Rows.Count; l++)
                    //    {
                    //        if (DT_LV4.Rows[l]["LOP"].ToString() == "PL")
                    //        {
                    //            Response.Write("<td>" + DT_LV4.Rows[l]["LeaveDays"].ToString() + "</td>");
                    //        }
                    //        else
                    //        {
                    //            Response.Write("<td>0.00</td>");
                    //        }


                    //        if (DT_LV4.Rows[l]["LOP"].ToString() == "LTA")
                    //        {
                    //            Response.Write("<td>" + DT_LV4.Rows[l]["LeaveDays"].ToString() + "</td>");
                    //        }
                    //        else
                    //        {
                    //            Response.Write("<td>0.00</td>");
                    //        }


                    //        if (DT_LV4.Rows[l]["LOP"].ToString() == "ALW")
                    //        {
                    //            Response.Write("<td>" + DT_LV4.Rows[l]["LeaveDays"].ToString() + "</td>");
                    //        }
                    //        else
                    //        {
                    //            Response.Write("<td>0.00</td>");
                    //        }


                    //        if (DT_LV4.Rows[l]["LOP"].ToString() == "NW")
                    //        {
                    //            Response.Write("<td>" + DT_LV4.Rows[l]["LeaveDays"].ToString() + "</td>");
                    //        }
                    //        else
                    //        {
                    //            Response.Write("<td>0.00</td>");
                    //        }
                    //    }
                    //}
                    //else
                    //{
                    //    Response.Write("<td>0.00</td>");
                    //    Response.Write("<td>0.00</td>");
                    //    Response.Write("<td>0.00</td>");
                    //    Response.Write("<td>0.00</td>");
                    //}
                    //-----------------------------------------------------------------





                    //Summery Details End

                    SSQL = " Select c,ShiftDay," + Query_header + " From ( ";
                    //SSQL = SSQL + " Select 1[c],'Shift Name'[ShiftDay],DATENAME(dd, Attn_Date)[Day_V],Case when LD.TimeIN != '' then LD.Shift else '' end[Presents]";
                    //SSQL = SSQL + " From LogTime_Days LD Where LD.LocCode = '" + SessionLcode + "' And LD.ExistingCode = '" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    //SSQL = SSQL + " And CONVERT(Date, LD.Attn_Date,103) >= CONVERT(Date, '" + FromDate + "', 103)";
                    //SSQL = SSQL + " And CONVERT(Date, LD.Attn_Date,103) <= CONVERT(Date, '" + ToDate + "', 103)";
                    //SSQL = SSQL + " UNION ALL";
                    SSQL = SSQL + " Select 2[c],'S1'[ShiftDay], DATENAME(dd, Attn_Date)[Day_V],Case when LD.Attn_Status !='' then LD.Attn_Status else '' end [Presents] From LogTime_Days LD";
                    SSQL = SSQL + " Where LD.LocCode='" + SessionLcode + "' And LD.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And CONVERT(Date, LD.Attn_Date,103) >= CONVERT(Date, '" + FromDate + "', 103)";
                    SSQL = SSQL + " And CONVERT(Date, LD.Attn_Date,103) <= CONVERT(Date, '" + ToDate + "', 103)";
                    SSQL = SSQL + " UNION ALL";
                    SSQL = SSQL + " Select 3[c],'IN'[ShiftDay],DATENAME(dd, Attn_Date)[Day_V],LD.TimeIN [Presents] From LogTime_Days LD";
                    SSQL = SSQL + " Where LD.LocCode='" + SessionLcode + "' And LD.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And CONVERT(Date, LD.Attn_Date,103) >= CONVERT(Date, '" + FromDate + "', 103)";
                    SSQL = SSQL + " And CONVERT(Date, LD.Attn_Date,103) <= CONVERT(Date, '" + ToDate + "', 103)";
                    SSQL = SSQL + " UNION ALL";
                    SSQL = SSQL + " Select 4[c],'S2'[ShiftDay], DATENAME(dd, Attn_Date)[Day_V],Case when LD.Attn_Status !='' then LD.Attn_Status else '' end [Presents] From LogTime_Days LD";
                    SSQL = SSQL + " Where LD.LocCode='" + SessionLcode + "' And LD.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And CONVERT(Date, LD.Attn_Date,103) >= CONVERT(Date, '" + FromDate + "', 103)";
                    SSQL = SSQL + " And CONVERT(Date, LD.Attn_Date,103) <= CONVERT(Date, '" + ToDate + "', 103)";
                    SSQL = SSQL + " UNION ALL";
                    SSQL = SSQL + " Select 5[c],'Out'[ShiftDay],DATENAME(dd, Attn_Date)[Day_V],LD.Timeout [Presents] From LogTime_Days LD";
                    SSQL = SSQL + " Where LD.LocCode='" + SessionLcode + "' And LD.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And CONVERT(Date, LD.Attn_Date,103) >= CONVERT(Date, '" + FromDate + "', 103)";
                    SSQL = SSQL + " And CONVERT(Date, LD.Attn_Date,103) <= CONVERT(Date, '" + ToDate + "', 103)";
                    //SSQL = SSQL + " Union ALL";
                    //SSQL = SSQL + " Select 6 [c],'OT Hours' [ShiftDay], DATENAME(dd, Attn_Date) [Day_V],Isnull(OT.OTHrs,'0') [Presents] From LogTime_Days LD";
                    //SSQL = SSQL + " Left join OTHours OT on LD.LocCode= OT.LCode And LD.CompCode= OT.CCode And LD.ExistingCode= OT.TokenNo and Convert(date, LD.Attn_Date,105)=convert(date, OT.TranDate,105)";
                    //SSQL = SSQL + " where LD.LocCode='" + SessionLcode + "' And LD.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    //SSQL = SSQL + " And CONVERT(Date, LD.Attn_Date,103) >= CONVERT(Date, '" + FromDate + "', 103)";
                    //SSQL = SSQL + " And CONVERT(Date, LD.Attn_Date,103) <= CONVERT(Date, '" + ToDate + "', 103)";
                    //SSQL = SSQL + " And OT.Status='3'";
                    SSQL = SSQL + " ) as CV Pivot(max(Presents) for Day_V in (" + Query_Pivot + ")) as AvgIncomePerDay order by c asc";
                    DT_Comm = objdata.RptEmployeeMultipleDetails(SSQL);
                    for (int k = 0; k < DT_Comm.Rows.Count; k++)
                    {
                        Response.Write("<tr style='border-style: dotted;'>");
                        Response.Write("<td align='center'>" + DT_Comm.Rows[k]["ShiftDay"].ToString() + "</td>");
                        for (int L = 1; L <= daysAdded; L++)
                        {
                            //Date_Value_Str = Convert.ToDateTime(FromDate).AddDays(L - 1).ToShortDateString();
                            //string Attn_Date_Day = DateTime.Parse(Date_Value_Str).DayOfWeek.ToString();
                            //if ((Emp_WH_name).ToUpper() == (Attn_Date_Day).ToUpper())
                            //{
                            //    Response.Write("<td>WO</td>");
                            //}
                            //else
                            //{

                            //}
                            string Display_Value = "";
                            string[] Disp_Text_Spilit;
                            if (DT_Comm.Rows[k]["ShiftDay"].ToString() == "IN" || DT_Comm.Rows[k]["ShiftDay"].ToString() == "Out")
                            {
                                if (DT_Comm.Rows[k][L.ToString()].ToString() != "")
                                {
                                    DateTime timeValue = Convert.ToDateTime(DT_Comm.Rows[k][L.ToString()].ToString());
                                    Display_Value = timeValue.ToString("HH:mm").ToString();
                                }
                                else
                                {
                                    Display_Value = "";
                                }

                            }
                            else
                            {
                                if (DT_Comm.Rows[k]["ShiftDay"].ToString() == "S1")
                                {
                                    if (DT_Comm.Rows[k][L.ToString()].ToString().Contains("P/"))
                                    {
                                        Display_Value = "P";
                                    }
                                    else
                                    {
                                        if (DT_Comm.Rows[k][L.ToString()].ToString().Contains("/P"))
                                        {
                                            Disp_Text_Spilit = DT_Comm.Rows[k][L.ToString()].ToString().Split('/');
                                            Display_Value = Disp_Text_Spilit[0].ToString();//DT_Comm.Rows[k][L.ToString()].ToString();
                                        }
                                        else
                                        {
                                            Display_Value = DT_Comm.Rows[k][L.ToString()].ToString();
                                        }
                                    }
                                }
                                else if (DT_Comm.Rows[k]["ShiftDay"].ToString() == "S2")
                                {
                                    if (DT_Comm.Rows[k][L.ToString()].ToString().Contains("P/"))
                                    {
                                        Disp_Text_Spilit = DT_Comm.Rows[k][L.ToString()].ToString().Split('/');
                                        Display_Value = Disp_Text_Spilit[1].ToString();//DT_Comm.Rows[k][L.ToString()].ToString();
                                    }
                                    else
                                    {
                                        if (DT_Comm.Rows[k][L.ToString()].ToString().Contains("/P"))
                                        {
                                            Display_Value = "P";
                                        }
                                        else
                                        {
                                            Display_Value = DT_Comm.Rows[k][L.ToString()].ToString();
                                        }
                                    }
                                }
                                else
                                {
                                    Display_Value = DT_Comm.Rows[k][L.ToString()].ToString();
                                }


                            }
                            //Response.Write("<td>" + DT_Comm.Rows[k][L.ToString()].ToString() + "</td>");
                            Response.Write("<td align='center'>" + Display_Value + "</td>");
                        }
                        Response.Write("</tr>");
                    }
                    //Add OT Hours

                    SSQL = " Select c,ShiftDay," + Query_header + " From ( ";
                    SSQL = SSQL + " Select 6 [c],'OT Hours' [ShiftDay], DATENAME(dd, Attn_Date) [Day_V],Isnull(OT.OTHrs,'0') [Presents] From LogTime_Days LD";
                    SSQL = SSQL + " Left join OTHours OT on LD.LocCode= OT.LCode And LD.CompCode= OT.CCode And LD.ExistingCode= OT.TokenNo and Convert(date, LD.Attn_Date,105)=convert(date, OT.TranDate,105)";
                    SSQL = SSQL + " where LD.LocCode='" + SessionLcode + "' And LD.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And CONVERT(Date, LD.Attn_Date,103) >= CONVERT(Date, '" + FromDate + "', 103)";
                    SSQL = SSQL + " And CONVERT(Date, LD.Attn_Date,103) <= CONVERT(Date, '" + ToDate + "', 103)";
                    SSQL = SSQL + " And OT.Status='3'";
                    SSQL = SSQL + " ) as CV Pivot(max(Presents) for Day_V in (" + Query_Pivot + ")) as AvgIncomePerDay order by c asc";
                    DT_Comm = objdata.RptEmployeeMultipleDetails(SSQL);
                    Response.Write("<tr style='border-style: dotted;'>");
                    Response.Write("<td align='center'>OT</td>");
                    if (DT_Comm.Rows.Count != 0)
                    {
                        for (int L = 1; L <= daysAdded; L++)
                        {
                            Response.Write("<td align='center'>" + DT_Comm.Rows[0][L.ToString()].ToString() + "</td>");
                        }
                    }
                    else
                    {
                        for (int L = 1; L <= daysAdded; L++)
                        {
                            Response.Write("<td align='center'></td>");
                        }
                    }
                    Response.Write("</tr>");


                }

                Response.Write("</table>");


                //Report Summary Add
                Response.Write("<table style=\"font-weight:bold\">");
                Response.Write("<tr><td></td></tr>");
                Response.Write("<tr><td></td></tr>");
                Response.Write("</table>");

                Response.Write("<table style=\"font-weight:bold\">");
                Response.Write("<tr><td colspan='32'>Attendance List From : " + FromDate + " To : " + ToDate + ") - Summary Report</td></tr>");
                Response.Write("<tr><td colspan='32'></td></tr>");
                Response.Write("</table>");

                query = "Select Distinct A.Wages,A.ExistingCode,A.FirstName,B.SubSection_Name from LogTime_Days A";
                query = query + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode";
                query = query + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "'";
                query = query + " And B.CompCode='" + SessionCcode + "' And B.LocCode='" + SessionLcode + "'";
                query = query + " And CONVERT(Date, A.Attn_Date,103) >= CONVERT(Date, '" + FromDate + "', 103)";
                query = query + " And CONVERT(Date, A.Attn_Date,103) <= CONVERT(Date, '" + ToDate + "', 103)";
                if (TokenNo != "")
                {
                    query = query + " And A.ExistingCode = '" + TokenNo + "' And B.ExistingCode = '" + TokenNo + "'";
                }
                if (WagesType != "-Select-")
                {
                    query = query + " And A.Wages = '" + WagesType + "' And B.Wages = '" + WagesType + "'";
                }
                query = query + " Order by A.Wages,A.ExistingCode Asc";
                DT_SH = objdata.RptEmployeeMultipleDetails(query);
                Response.Write("<table style='border-style: dotted;'>");
                //heading Fixed
                Response.Write("<tr style='font-weight:bold;border-style: dotted;background-color: #FFFF99;'>");
                Response.Write("<td>S.No</td>");
                //Response.Write("<td>Category</td>");
                //Response.Write("<td>Sub Category</td>");
                Response.Write("<td colspan='3'>Employee No</td>");
                Response.Write("<td colspan='6'>Name</td>");
                Response.Write("<td>P</td>");
                //Response.Write("<td>HD</td>");
                Response.Write("<td>WP</td>");
                Response.Write("<td>GS</td>");
                Response.Write("<td>FS</td>");
                Response.Write("<td>SS</td>");
                Response.Write("<td>TS</td>");
                Response.Write("<td>OD</td>");
                Response.Write("<td>CO</td>");
                Response.Write("<td>CL</td>");
                Response.Write("<td>EL</td>");
                Response.Write("<td>A</td>");
                Response.Write("<td>ESL</td>");
                Response.Write("<td>H</td>");
                Response.Write("<td>WO</td>");
                Response.Write("<td>PM</td>");
                Response.Write("<td>HP</td>");
                Response.Write("<td>WOH</td>");
                Response.Write("<td>LOP</td>");
                Response.Write("<td>OTH</td>");
                //Response.Write("<td>PL</td>");
                Response.Write("<td>LTA</td>");
                //Response.Write("<td>ALW</td>");
                //Response.Write("<td>NW</td>");
                //Response.Write("<td>WH</td>");
                Response.Write("<td>Total</td>");
                Response.Write("</tr>");

                for (int i = 0; i < DT_SH.Rows.Count; i++)
                {
                    Response.Write("<tr style='border-style: dotted;'>");
                    Response.Write("<td>" + (Convert.ToDecimal(i) + Convert.ToString(1)).ToString() + "</td>");
                    //Response.Write("<td>" + DT_SH.Rows[i]["Wages"].ToString() + "</td>");
                    //Response.Write("<td>" + DT_SH.Rows[i]["SubSection_Name"].ToString() + "</td>");
                    Response.Write("<td colspan='3'>" + DT_SH.Rows[i]["ExistingCode"].ToString() + "</td>");
                    Response.Write("<td colspan='6'>" + DT_SH.Rows[i]["FirstName"].ToString() + "</td>");

                    //for (int j = 0; j < DT_LType.Rows.Count; j++)
                    //{
                    //    if (DT_LType.Rows[j]["ShortName"].ToString() == "OTH")
                    //    {
                    //        query = "Select '0' as P,isnull(Sum(cast(OTHrs as decimal(18,2))),0) as OT from OTHours where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "'";
                    //        query = query + " And TokenNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    //        query = query + " And CONVERT(Date, Trandate,103) >= CONVERT(Date, '" + FromDate + "', 103)";
                    //        query = query + " And CONVERT(Date, Trandate,103) <= CONVERT(Date, '" + ToDate + "', 103)";
                    //    }
                    //    else
                    //    {
                    //        query = "Select isnull(Sum(Present),0) as P,isnull(Sum(OT_Hrs),0) as OT from Logtime_Days where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    //        query = query + " And ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And Attn_Status='" + DT_LType.Rows[j]["ShortName"].ToString() + "'";
                    //        query = query + " And CONVERT(Date, Attn_Date,103) >= CONVERT(Date, '" + FromDate + "', 103)";
                    //        query = query + " And CONVERT(Date, Attn_Date,103) <= CONVERT(Date, '" + ToDate + "', 103)";
                    //    }
                    //    DT_Comm = objdata.RptEmployeeMultipleDetails(query);
                    //    if (DT_Comm.Rows.Count != 0)
                    //    {
                    //        if (DT_LType.Rows[j]["ShortName"].ToString() == "OTH")
                    //        {
                    //            Response.Write("<td>" + DT_Comm.Rows[0]["OT"].ToString() + "</td>");
                    //        }
                    //        else
                    //        {
                    //            Response.Write("<td>" + DT_Comm.Rows[0]["P"].ToString() + "</td>");
                    //        }
                    //    }
                    //    else
                    //    {
                    //        Response.Write("<td>" + "0" + "</td>");
                    //    }
                    //}


                    //Summary Details

                    //Total Present
                    string Fotter_Summary_Tot_Present = "0";
                    DataTable DT_P = new DataTable();

                    if (DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "STAFF" || DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "A1")
                    {

                        SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                        SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                        SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_P.Rows.Count > 0)
                        {
                            Response.Write("<td>" + DT_P.Rows[0]["Present"].ToString() + "</td>");
                            Fotter_Summary_Tot_Present = DT_P.Rows[0]["Present"].ToString();
                        }
                        else
                        {
                            Response.Write("<td>0.00</td>");
                        }

                        //SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                        //SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        //SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                        //SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and A.Present<>1  ";
                        //SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                        //SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        //SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        //DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                        //if (DT_P.Rows.Count > 0)
                        //{
                        //    Response.Write("<td>" + DT_P.Rows[0]["Present"].ToString() + "</td>");
                        //}
                        //else
                        //{
                        //    Response.Write("<td>0.00</td>");
                        //}
                    }
                    else
                    {
                        string FD_P = "0";
                        string HD_P = "0";

                        //Full Day Present   

                        SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                        SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                        SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_P.Rows.Count > 0)
                        {
                            FD_P = DT_P.Rows[0]["Present"].ToString();
                        }

                        //Half Day Present   

                        SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                        SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),0)[Present],";
                        SSQL = SSQL + " isnull(LEFT(Days, CHARINDEX('.', Days)-1),0) [RD_Day] From (";

                        SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                        SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                        SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                        DT_P = objdata.RptEmployeeMultipleDetails(SSQL);
                        string HRD_Str2 = "0";
                        if (DT_P.Rows.Count > 0)
                        {
                            HD_P = DT_P.Rows[0]["Present"].ToString();
                            HRD_Str2 = DT_P.Rows[0]["RD_Day"].ToString();
                        }
                        Fotter_Summary_Tot_Present = (Convert.ToDecimal(FD_P) + Convert.ToDecimal(HD_P)).ToString();
                        Response.Write("<td>" + (Convert.ToDecimal(FD_P) + Convert.ToDecimal(HD_P)).ToString() + "</td>");
                        //Response.Write("<td>" + HRD_Str2 + "</td>");

                    }

                    //Total Weekoff Present Day

                    DataTable DT_WP = new DataTable();

                    if (DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "STAFF" || DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "A1")
                    {

                        SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                        SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                        SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_WP = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_WP.Rows.Count > 0)
                        {
                            Response.Write("<td>" + DT_WP.Rows[0]["Present"].ToString() + "</td>");
                        }
                        else
                        {
                            Response.Write("<td>0.00</td>");
                        }
                    }
                    else
                    {
                        string FD_WP = "0";
                        string HD_WP = "0";

                        //Full Day Present   

                        SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                        SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                        SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_WP = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_WP.Rows.Count > 0)
                        {
                            FD_WP = DT_WP.Rows[0]["Present"].ToString();
                        }

                        //Half Day Present   

                        SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                        SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),0)[Present] From (";
                        SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                        SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                        SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                        DT_WP = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_WP.Rows.Count > 0)
                        {
                            HD_WP = DT_WP.Rows[0]["Present"].ToString();
                        }

                        Response.Write("<td>" + (Convert.ToDecimal(FD_WP) + Convert.ToDecimal(HD_WP)).ToString() + "</td>");


                    }

                    //Total General Shift Days

                    DataTable DT_GS = new DataTable();

                    if (DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "STAFF" || DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "A1")
                    {
                        SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                        SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And A.Shift in ('GENERAL') ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_GS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_GS.Rows.Count > 0)
                        {
                            Response.Write("<td>" + DT_GS.Rows[0]["Present"].ToString() + "</td>");
                        }
                        else
                        {
                            Response.Write("<td>0.00</td>");
                        }
                    }
                    else
                    {
                        string FD_GS = "0";
                        string HD_GS = "0";

                        //Full Day Present   

                        SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                        SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                        SSQL = SSQL + " And A.Shift in('GENERAL') ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_GS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_GS.Rows.Count > 0)
                        {
                            FD_GS = DT_GS.Rows[0]["Present"].ToString();
                        }

                        //Half Day Present   

                        SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                        SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),'0.00')[Present] From (";
                        SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                        SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                        SSQL = SSQL + " And A.Shift in('GENERAL') ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                        DT_GS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_GS.Rows.Count > 0)
                        {
                            HD_GS = DT_GS.Rows[0]["Present"].ToString();
                        }

                        Response.Write("<td>" + (Convert.ToDecimal(FD_GS) + Convert.ToDecimal(HD_GS)).ToString() + "</td>");

                    }

                    //Total First Shift Days

                    DataTable DT_FS = new DataTable();

                    if (DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "STAFF" || DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "A1")
                    {
                        SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                        SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And A.Shift in ('SHIFT1','SHIFT4','No Shift') ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_FS.Rows.Count > 0)
                        {
                            Response.Write("<td>" + DT_FS.Rows[0]["Present"].ToString() + "</td>");
                        }
                        else
                        {
                            Response.Write("<td>0.00</td>");
                        }
                    }
                    else
                    {
                        string FD_FS = "0";
                        string HD_FS = "0";

                        //Full Day Present   

                        SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                        SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                        SSQL = SSQL + " And A.Shift in('SHIFT1','SHIFT4','No Shift') ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_FS.Rows.Count > 0)
                        {
                            FD_FS = DT_FS.Rows[0]["Present"].ToString();
                        }

                        //Half Day Present   

                        SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                        SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),'0.00')[Present] From (";
                        SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                        SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                        SSQL = SSQL + " And A.Shift in('SHIFT1','SHIFT4','No Shift') ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                        DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_FS.Rows.Count > 0)
                        {
                            HD_FS = DT_FS.Rows[0]["Present"].ToString();
                        }

                        Response.Write("<td>" + (Convert.ToDecimal(FD_FS) + Convert.ToDecimal(HD_FS)).ToString() + "</td>");

                    }

                    //Total Second Shift Days

                    DataTable DT_SS = new DataTable();

                    if (DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "STAFF" || DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "A1")
                    {
                        SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                        SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And A.Shift='SHIFT2' ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_SS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_SS.Rows.Count > 0)
                        {
                            Response.Write("<td>" + DT_SS.Rows[0]["Present"].ToString() + "</td>");
                        }
                        else
                        {
                            Response.Write("<td>0.00</td>");
                        }
                    }
                    else
                    {
                        string FD_SS = "0";
                        string HD_SS = "0";

                        //Full Day Present   

                        SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                        SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and A.Shift='SHIFT2' ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_SS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_SS.Rows.Count > 0)
                        {
                            FD_SS = DT_SS.Rows[0]["Present"].ToString();
                        }

                        //Half Day Present   

                        SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                        SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),'0.00') [Present] From (";
                        SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                        SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and A.Shift='SHIFT2' ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                        DT_SS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_SS.Rows.Count > 0)
                        {
                            HD_SS = DT_SS.Rows[0]["Present"].ToString();
                        }

                        Response.Write("<td>" + (Convert.ToDecimal(FD_SS) + Convert.ToDecimal(HD_SS)).ToString() + "</td>");
                    }


                    //Total Third Shift Days

                    DataTable DT_TS = new DataTable();

                    if (DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "STAFF" || DT_SH.Rows[i]["Wages"].ToString().ToUpper() == "A1")
                    {
                        SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                        SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And A.Shift in ('SHIFT3','SHIFT5') ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_TS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_TS.Rows.Count > 0)
                        {
                            Response.Write("<td>" + DT_TS.Rows[0]["Present"].ToString() + "</td>");
                        }
                        else
                        {
                            Response.Write("<td>0.00</td>");
                        }
                    }
                    else
                    {
                        string FD_TS = "0";
                        string HD_TS = "0";

                        //Full Day Present   

                        SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                        SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                        SSQL = SSQL + " And A.Shift in('SHIFT3','SHIFT5') ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_TS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_TS.Rows.Count > 0)
                        {
                            FD_TS = DT_TS.Rows[0]["Present"].ToString();
                        }

                        //Half Day Present   

                        SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                        SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),'0.00')[Present] From (";
                        SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                        SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                        SSQL = SSQL + " And A.Shift in('SHIFT3','SHIFT5') ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                        DT_TS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_TS.Rows.Count > 0)
                        {
                            HD_TS = DT_TS.Rows[0]["Present"].ToString();
                        }

                        Response.Write("<td>" + (Convert.ToDecimal(FD_TS) + Convert.ToDecimal(HD_TS)).ToString() + "</td>");
                    }


                    //Total OnDuty----------------------------------------------------------------------------------------------------------

                    DataTable DT_OD = new DataTable();

                    string FD_OD = "0";
                    string HD_OD = "0";

                    SSQL = " Select isnull(Sum(Cast(Days as Decimal(18,2))),'0.00')[OD_Days] from OnDuty_Mst A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.TokenNo and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3'  ";
                    SSQL = SSQL + " And A.TokenNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And (WorkType='OnDuty' or WorkType='ON Duty') and Days<>'0' ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_OD = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_OD.Rows.Count > 0)
                    {
                        FD_OD = DT_OD.Rows[0]["OD_Days"].ToString();
                    }

                    SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), Cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8 ";
                    SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),'0.00')[Present] From (";
                    SSQL = SSQL + " Select Sum(cast(A.Total_Hrs as decimal(18,2))) Hrs, cast((Sum(cast(A.Total_Hrs as decimal(18,2)))/8) as decimal(18,2)) as Days ";
                    SSQL = SSQL + " From OnDuty_Mst A Inner join Employee_Mst B on B.ExistingCode=A.TokenNo and B.CompCode=A.CompCode And B.LocCode=A.LocCode";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3' ";
                    SSQL = SSQL + " And A.TokenNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And (WorkType='OnDuty' or WorkType='ON Duty') and Days='0' ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ) as p";

                    DT_OD = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_OD.Rows.Count > 0)
                    {
                        HD_OD = DT_OD.Rows[0]["Present"].ToString();
                    }

                    Response.Write("<td>" + (Convert.ToDecimal(FD_OD) + Convert.ToDecimal(HD_OD)).ToString() + "</td>");

                    //----------------------------------------------------------------------------------------------------------


                    //All Leave Types

                    DataTable DT_LV1 = new DataTable();
                    //CO Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP='CO'";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";
                    DT_LV1 = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_LV1.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV1.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }
                    //CL Add                    
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP='CL'";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";
                    DT_LV1 = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_LV1.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV1.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }
                    //EL Add                    
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP='EL'";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";
                    DT_LV1 = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_LV1.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV1.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    //SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    //SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('CO','CL','EL')";
                    //SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    //SSQL = SSQL + " Group by LOP ";

                    //DT_LV1 = objdata.RptEmployeeMultipleDetails(SSQL);

                    //if (DT_LV1.Rows.Count > 0)
                    //{
                    //    for (int l = 0; l < DT_LV1.Rows.Count; l++)
                    //    {
                    //        //CO
                    //        if (DT_LV1.Rows[l]["LOP"].ToString() == "CO")
                    //        {
                    //            Response.Write("<td>" + DT_LV1.Rows[l]["LeaveDays"].ToString() + "</td>");
                    //        }
                    //        else
                    //        {
                    //            Response.Write("<td>0.00</td>");
                    //        }

                    //        if (DT_LV1.Rows[l]["LOP"].ToString() == "CL")
                    //        {
                    //            Response.Write("<td>" + DT_LV1.Rows[l]["LeaveDays"].ToString() + "</td>");
                    //        }
                    //        else
                    //        {
                    //            Response.Write("<td>0.00</td>");
                    //        }


                    //        if (DT_LV1.Rows[l]["LOP"].ToString() == "EL")
                    //        {
                    //            Response.Write("<td>" + DT_LV1.Rows[l]["LeaveDays"].ToString() + "</td>");
                    //        }
                    //        else
                    //        {
                    //            Response.Write("<td>0.00</td>");
                    //        }
                    //    }
                    //}
                    //else
                    //{
                    //    Response.Write("<td>0.00</td>");
                    //    Response.Write("<td>0.00</td>");
                    //    Response.Write("<td>0.00</td>");
                    //}

                    //Total Absent-----------------------------------------------------

                    DataTable DT_A = new DataTable();
                    DateTime Date1_A = Convert.ToDateTime(FromDate);
                    DateTime Date2_A = Convert.ToDateTime(ToDate);

                    int daycount_A = (int)((Date2_A - Date1_A).TotalDays);
                    int daysAdded_A = daycount_A + 1;

                    string Final_Total_Days = "0";
                    string Final_Absent_Days = "0";
                    string Total_Leave_And_OD_Days = "0";
                    string Total_Present_Days = Fotter_Summary_Tot_Present;
                    Final_Total_Days = daysAdded_A.ToString();

                    SSQL = " Select Sum(isnull(P.OD_Days,0)) as OD_Days,Sum(isnull(P.WeekOff,0)) as [WeekOff],Sum(isnull(P.LeaveDays,0)) as [LeaveDays] From (";

                    SSQL = SSQL + " Select isnull(Sum(Cast(Days as Decimal(18,2))),'0.00')[OD_Days],0[WeekOff],0[LeaveDays] from OnDuty_Mst A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.TokenNo and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3'  ";
                    SSQL = SSQL + " And A.TokenNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And (WorkType='OnDuty' or WorkType='ON Duty') and Days<>'0' ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    SSQL = SSQL + " UNION ALL";

                    SSQL = SSQL + " Select 0 [OD_Days],isnull(Count(*),0)[WeekOff],0[LeaveDays] from LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)";

                    SSQL = SSQL + " UNION ALL ";

                    SSQL = SSQL + " Select 0 [OD_Days],0[WeekOff],Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' and  Loccode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And LeaveStatus='3' and ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103)  ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And LeaveType <> 'Weekly Off'";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103))P ";

                    DT_A = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_A.Rows.Count > 0)
                    {
                        Total_Leave_And_OD_Days = (Convert.ToDecimal(DT_A.Rows[0]["LeaveDays"].ToString()) + Convert.ToDecimal(DT_A.Rows[0]["OD_Days"].ToString())).ToString();
                        Total_Leave_And_OD_Days = (Convert.ToDecimal(Total_Leave_And_OD_Days) + Convert.ToDecimal(DT_A.Rows[0]["WeekOff"].ToString())).ToString();
                    }
                    Final_Absent_Days = (Convert.ToDecimal(Final_Total_Days) - (Convert.ToDecimal(Total_Leave_And_OD_Days) + Convert.ToDecimal(Total_Present_Days))).ToString();
                    if (Convert.ToDecimal(Final_Absent_Days) <= 0)
                    {
                        Final_Absent_Days = "0";
                    }
                    Response.Write("<td>" + Final_Absent_Days + "</td>");



                    //ESL Leave

                    DataTable DT_LV2 = new DataTable();

                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('ESL')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV2 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV2.Rows.Count > 0)
                    {
                        for (int l = 0; l < DT_LV2.Rows.Count; l++)
                        {
                            if (DT_LV2.Rows[l]["LOP"].ToString() == "ESL")
                            {
                                Response.Write("<td>" + DT_LV2.Rows[l]["LeaveDays"].ToString() + "</td>");
                            }
                            else
                            {
                                Response.Write("<td>0.00</td>");
                            }
                        }
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }


                    //Total Holiday(NFH)

                    DataTable DT_NFH = new DataTable();

                    SSQL = " Select Isnull(Count(*),'0')[NFH] from NFH_Mst A ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                    SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_NFH = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_NFH.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_NFH.Rows[0]["NFH"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }


                    //Total Weekly Off

                    DataTable DT_WO = new DataTable();

                    SSQL = " Select isnull(Count(*),0)[WeekOff] from LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)";

                    DT_WO = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_WO.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_WO.Rows[0]["WeekOff"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //Total Permission

                    DataTable DT_PM = new DataTable();

                    SSQL = " Select Isnull(Sum(Permin),'0.00')[Permission] from MstPermission ";
                    SSQL = SSQL + " Where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "'  And Status='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And CONVERT(datetime,FDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,FDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,TDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,TDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_PM = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_PM.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_PM.Rows[0]["Permission"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }


                    //Total Holiday Present

                    DataTable DT_HP = new DataTable();

                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A  ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Inner join NFH_Mst C on C.CompCode=A.CompCode And C.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) = CONVERT(datetime,C.NFHDate,103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_HP = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_HP.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_HP.Rows[0]["Present"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //Total Work on Holdiay

                    DataTable DT_WOH = new DataTable();

                    SSQL = " Select isnull(Sum(Cast(Days as Decimal(18,2))),'0.00')[WOH] From OnDuty_Mst A ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3' ";
                    SSQL = SSQL + " And A.TokenNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And WorkType='Work On Holiday' ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_WOH = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_WOH.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_WOH.Rows[0]["WOH"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //LOP

                    DataTable DT_LV3 = new DataTable();

                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('LOP')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV3 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV3.Rows.Count > 0)
                    {
                        for (int l = 0; l < DT_LV3.Rows.Count; l++)
                        {
                            if (DT_LV3.Rows[l]["LOP"].ToString() == "LOP")
                            {
                                Response.Write("<td>" + DT_LV3.Rows[l]["LeaveDays"].ToString() + "</td>");
                            }
                            else
                            {
                                Response.Write("<td>0.00</td>");
                            }
                        }
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //Total OT Hour

                    DataTable DT_OT = new DataTable();

                    SSQL = " Select Isnull(Sum(Cast(OTHrs as decimal(18,2))),'0.00')[OT_Hr] from OTHours where CCode='" + SessionCcode + "'  ";
                    SSQL = SSQL + " And LCode='" + SessionLcode + "' And Status='3' And TokenNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And CONVERT(datetime,TranDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,TranDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_OT = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_OT.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_OT.Rows[0]["OT_Hr"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }


                    DataTable DT_LV4 = new DataTable();
                    ////PL Add
                    //SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    //SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    //SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('PL')";
                    //SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    //SSQL = SSQL + " Group by LOP ";
                    //DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);
                    //if (DT_LV4.Rows.Count > 0)
                    //{
                    //    Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    //}
                    //else
                    //{
                    //    Response.Write("<td>0.00</td>");
                    //}
                    //LTA Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('LTA')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";
                    DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_LV4.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }
                    ////ALW Add
                    //SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    //SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    //SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('ALW')";
                    //SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    //SSQL = SSQL + " Group by LOP ";
                    //DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);
                    //if (DT_LV4.Rows.Count > 0)
                    //{
                    //    Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    //}
                    //else
                    //{
                    //    Response.Write("<td>0.00</td>");
                    //}
                    ////NW Add
                    //SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    //SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    //SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('NW')";
                    //SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    //SSQL = SSQL + " Group by LOP ";
                    //DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);
                    //if (DT_LV4.Rows.Count > 0)
                    //{
                    //    Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    //}
                    //else
                    //{
                    //    Response.Write("<td>0.00</td>");
                    //}

                    //Total Work Hour


                    //Response.Write("<td>0.00</td>");

                    Response.Write("<td>" + daysAdded.ToString() + "</td>");


                    Response.Write("</tr>");

                    //SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    //SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    //SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('PL','LTA','ALW','NW')";
                    //SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    //SSQL = SSQL + " Group by LOP ";

                    //DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);

                    //if (DT_LV4.Rows.Count > 0)
                    //{
                    //    for (int l = 0; l < DT_LV4.Rows.Count; l++)
                    //    {
                    //        if (DT_LV4.Rows[l]["LOP"].ToString() == "PL")
                    //        {
                    //            Response.Write("<td>" + DT_LV4.Rows[l]["LeaveDays"].ToString() + "</td>");
                    //        }
                    //        else
                    //        {
                    //            Response.Write("<td>0.00</td>");
                    //        }


                    //        if (DT_LV4.Rows[l]["LOP"].ToString() == "LTA")
                    //        {
                    //            Response.Write("<td>" + DT_LV4.Rows[l]["LeaveDays"].ToString() + "</td>");
                    //        }
                    //        else
                    //        {
                    //            Response.Write("<td>0.00</td>");
                    //        }


                    //        if (DT_LV4.Rows[l]["LOP"].ToString() == "ALW")
                    //        {
                    //            Response.Write("<td>" + DT_LV4.Rows[l]["LeaveDays"].ToString() + "</td>");
                    //        }
                    //        else
                    //        {
                    //            Response.Write("<td>0.00</td>");
                    //        }


                    //        if (DT_LV4.Rows[l]["LOP"].ToString() == "NW")
                    //        {
                    //            Response.Write("<td>" + DT_LV4.Rows[l]["LeaveDays"].ToString() + "</td>");
                    //        }
                    //        else
                    //        {
                    //            Response.Write("<td>0.00</td>");
                    //        }
                    //    }
                    //}
                    //else
                    //{
                    //    Response.Write("<td>0.00</td>");
                    //    Response.Write("<td>0.00</td>");
                    //    Response.Write("<td>0.00</td>");
                    //    Response.Write("<td>0.00</td>");
                    //}
                    //-----------------------------------------------------------------



                }
                //Leave Type Total Query

                Response.Write("</table>");
            }
            //sheet.Cells["A23"].Value = "113322222";
            //Response.BinaryWrite(package.GetAsByteArray());
            //Response.Flush(); //Send buffered output to client.

            Response.End();
            Response.Clear();
            //}
        }
        catch (Exception ex)
        {
            txtReport_Err.Text = ex.Message.ToString();
        }

    }

    private void OT_Between_Date()
    {
        string query = "";
        DataTable DT_SH = new DataTable();
        DataTable DT_Comm = new DataTable();
        DataTable DT_LType = new DataTable();
        string Query_Header = "";
        string Query_Pivot = "";
        string Query_Total = "";

        DateTime Date1 = Convert.ToDateTime(FromDate);
        DateTime Date2 = Convert.ToDateTime(ToDate);
        int daycount = (int)((Date2 - Date1).TotalDays);
        int daysAdded = daycount + 1;

        string attachment = "attachment;filename=Between_Date_OT_Report.xls";
        Response.ClearContent();
        Response.AddHeader("content-disposition", attachment);
        Response.ContentType = "application/ms-excel";
        grid.HeaderStyle.Font.Bold = true;
        System.IO.StringWriter stw = new System.IO.StringWriter();
        HtmlTextWriter htextw = new HtmlTextWriter(stw);
        grid.RenderControl(htextw);

        Response.Write("<table>");
        Response.Write("<tr Font-Bold='true' align='center'>");
        Response.Write("<td colspan='" + (Convert.ToDecimal(daysAdded) + Convert.ToDecimal(6)) + "'>");
        Response.Write("<a style=\"font-weight:bold\">PREMIER LIMITED - " + SessionLcode.ToString() + "</a>");
        Response.Write("</td>");
        Response.Write("</tr>");
        Response.Write("<tr Font-Bold='true' align='center'>");
        Response.Write("<td colspan='" + (Convert.ToDecimal(daysAdded) + Convert.ToDecimal(6)) + "'>");
        Response.Write("<a style=\"font-weight:bold\">OT Report From : " + FromDate + " To : " + ToDate + "</a>");
        Response.Write("</td>");
        Response.Write("</tr>");
        Response.Write("<tr Font-Bold='true' align='center'>");
        Response.Write("<td></td>");
        Response.Write("</tr>");
        Response.Write("</table>");

        //head Add
        Response.Write("<table border='1' style=\"font-weight:bold\">");
        Response.Write("<tr Font-Bold='true' align='center'>");
        Response.Write("<td>S.No</td>");
        Response.Write("<td>Category</td>");
        Response.Write("<td>Sub Category</td>");
        Response.Write("<td>Employee No</td>");
        Response.Write("<td>Name</td>");
        for (int i = 1; i <= daysAdded; i++)
        {
            if (i == 1)
            {
                Query_Header = "isnull([" + i.ToString() + "],0) as [" + i.ToString() + "]";
                Query_Pivot = "[" + i.ToString() + "]";
                Query_Total = "(isnull(cast([" + i.ToString() + "] as decimal(18,2)),0)";
            }
            else
            {
                Query_Header = Query_Header + "," + "isnull([" + i.ToString() + "],0) as [" + i.ToString() + "]";
                Query_Pivot = Query_Pivot + "," + "[" + i.ToString() + "]";
                Query_Total = Query_Total + " + isnull(cast([" + i.ToString() + "] as decimal(18,2)),0)";
            }
            if (i == daysAdded)
            {
                Query_Total = Query_Total + ") as Total_Hrs";
            }
            string Day_Disp = "";
            if (Convert.ToDecimal(i) > Convert.ToDecimal(10))
            {
                Day_Disp = "0" + i.ToString();
            }
            else
            {
                Day_Disp = i.ToString();
            }
            Response.Write("<td>" + Day_Disp.ToString() + "</td>");
        }
        Response.Write("<td>Total OT Hours</td>");
        Response.Write("</tr>");

        //Output
        query = "Select Wages,SubSection_Name,ExistingCode,FirstName," + Query_Header + "," + Query_Total + " from (";
        query = query + " Select B.Wages,B.SubSection_Name,B.ExistingCode,B.FirstName,DATENAME(dd, Attn_Date) [Day_V],Isnull(OT.OTHrs,'0') [Presents] From LogTime_Days LD";
        query = query + " inner join Employee_Mst B on LD.CompCode=B.CompCode And LD.LocCode=B.LocCode And LD.ExistingCode=B.ExistingCode";
        query = query + " Left join OTHours OT on LD.LocCode= OT.LCode And LD.CompCode= OT.CCode And LD.ExistingCode= OT.TokenNo";
        query = query + " and Convert(date, LD.Attn_Date,105)=convert(date, OT.TranDate,105)";
        query = query + " where LD.LocCode='" + SessionLcode + "' And B.IsActive='Yes'";
        query = query + " And CONVERT(Date, LD.Attn_Date,103) >= CONVERT(Date, '" + FromDate + "', 103)";
        query = query + " And CONVERT(Date, LD.Attn_Date,103) <= CONVERT(Date, '" + ToDate + "', 103)";
        query = query + " And OT.Status='3'";
        query = query + " ) as CV Pivot(max(Presents) for Day_V in (" + Query_Pivot + ")) as AvgIncomePerDay order by Wages,ExistingCode asc";
        DT_SH = objdata.RptEmployeeMultipleDetails(query);
        if (DT_SH.Rows.Count != 0)
        {
            string S_No_Add = "0";
            for (int i = 0; i < DT_SH.Rows.Count; i++)
            {
                if (Convert.ToDecimal(DT_SH.Rows[i]["Total_Hrs"].ToString()) != 0)
                {
                    Response.Write("<tr>");
                    Response.Write("<td>" + (Convert.ToDecimal(S_No_Add) + Convert.ToDecimal(1)).ToString() + "</td>");
                    Response.Write("<td>" + DT_SH.Rows[i]["Wages"].ToString() + "</td>");
                    Response.Write("<td>" + DT_SH.Rows[i]["SubSection_Name"].ToString() + "</td>");
                    Response.Write("<td>" + DT_SH.Rows[i]["ExistingCode"].ToString() + "</td>");
                    Response.Write("<td>" + DT_SH.Rows[i]["FirstName"].ToString() + "</td>");
                    for (int j = 1; j <= daysAdded; j++)
                    {
                        Response.Write("<td>" + DT_SH.Rows[i][j.ToString()].ToString() + "</td>");
                    }
                    Response.Write("<td>" + DT_SH.Rows[i]["Total_Hrs"].ToString() + "</td>");
                    Response.Write("</tr>");

                    S_No_Add = (Convert.ToDecimal(S_No_Add) + Convert.ToDecimal(1)).ToString();
                }
            }
        }
        Response.Write("</table>");

        Response.End();
        Response.Clear();

    }

    private void ExtraHrs_Between_Date()
    {
        try
        {
            string query = "";
            DataTable DT_SH = new DataTable();
            DataTable DT_Comm = new DataTable();
            DataTable DT_LType = new DataTable();
            string Query_Header = "";
            string Query_Pivot = "";
            string Query_Total = "";

            DateTime Date1 = Convert.ToDateTime(FromDate);
            DateTime Date2 = Convert.ToDateTime(ToDate);
            int daycount = (int)((Date2 - Date1).TotalDays);
            int daysAdded = daycount + 1;

            string attachment = "attachment;filename=Between_Date_Extra_Hours_Report_" + Convert.ToDateTime(DateTime.Now).ToString("mmss") + ".xls";
            Response.ClearContent();
            Response.AddHeader("content-disposition", attachment);
            Response.ContentType = "application/ms-excel";
            grid.HeaderStyle.Font.Bold = true;
            System.IO.StringWriter stw = new System.IO.StringWriter();
            HtmlTextWriter htextw = new HtmlTextWriter(stw);
            grid.RenderControl(htextw);

            Response.Write("<table>");
            Response.Write("<tr Font-Bold='true' align='center'>");
            Response.Write("<td colspan='" + (Convert.ToDecimal(daysAdded) + Convert.ToDecimal(6)) + "'>");
            Response.Write("<a style=\"font-weight:bold\">PREMIER LIMITED - " + SessionLcode.ToString() + "</a>");
            Response.Write("</td>");
            Response.Write("</tr>");
            Response.Write("<tr Font-Bold='true' align='center'>");
            Response.Write("<td colspan='" + (Convert.ToDecimal(daysAdded) + Convert.ToDecimal(6)) + "'>");
            Response.Write("<a style=\"font-weight:bold\">Extra Hours Report From : " + FromDate + " To : " + ToDate + "</a>");
            Response.Write("</td>");
            Response.Write("</tr>");
            Response.Write("<tr Font-Bold='true' align='center'>");
            Response.Write("<td></td>");
            Response.Write("</tr>");
            Response.Write("</table>");

            //head Add
            Response.Write("<table border='1' style=\"font-weight:bold\">");
            Response.Write("<tr Font-Bold='true' align='center'>");
            Response.Write("<td>S.No</td>");
            Response.Write("<td>Category</td>");
            Response.Write("<td>Sub Category</td>");
            Response.Write("<td>Employee No</td>");
            Response.Write("<td>Name</td>");
            for (int i = 1; i <= daysAdded; i++)
            {
                if (i == 1)
                {
                    Query_Header = "isnull([" + i.ToString() + "],0) as [" + i.ToString() + "]";
                    Query_Pivot = "[" + i.ToString() + "]";
                    Query_Total = "(isnull(cast([" + i.ToString() + "] as decimal(18,2)),0)";
                }
                else
                {
                    Query_Header = Query_Header + "," + "isnull([" + i.ToString() + "],0) as [" + i.ToString() + "]";
                    Query_Pivot = Query_Pivot + "," + "[" + i.ToString() + "]";
                    Query_Total = Query_Total + " + isnull(cast([" + i.ToString() + "] as decimal(18,2)),0)";
                }
                if (i == daysAdded)
                {
                    Query_Total = Query_Total + ") as Total_Hrs";
                }
                string Day_Disp = "";
                if (Convert.ToDecimal(i) > Convert.ToDecimal(10))
                {
                    Day_Disp = "0" + i.ToString();
                }
                else
                {
                    Day_Disp = i.ToString();
                }
                Response.Write("<td>" + Day_Disp.ToString() + "</td>");
            }
            Response.Write("<td>Total Extra Hours</td>");
            Response.Write("</tr>");

            //Output
            query = "Select Wages,SubSection_Name,ExistingCode,FirstName," + Query_Header + "," + Query_Total + " from (";
            query = query + " Select B.Wages,B.SubSection_Name,B.ExistingCode,B.FirstName,DATENAME(dd, Attn_Date) [Day_V],Isnull(OT.Total_hrs,'0') ";
            query = query + " [Presents] From LogTime_Days LD inner join Employee_Mst B on LD.CompCode=B.CompCode And LD.LocCode=B.LocCode And ";
            query = query + " LD.ExistingCode=B.ExistingCode Left join OnDuty_Mst OT on LD.LocCode= OT.LocCode And LD.CompCode= OT.CompCode And ";
            query = query + " LD.ExistingCode= OT.TokenNo and Convert(date, LD.Attn_Date,105)=convert(date, OT.ONDutyFromDate,105) ";
            query = query + " where LD.LocCode='" + SessionLcode + "' ";
            query = query + " And CONVERT(Date, LD.Attn_Date,103) >= CONVERT(Date, '" + FromDate + "', 103) And B.IsActive='Yes' ";
            query = query + " And CONVERT(Date, LD.Attn_Date,103) <= CONVERT(Date, '" + ToDate + "', 103)";
            query = query + " And OT.Status='3' And  OT.WorkType='Extra Hours'";
            query = query + " ) as CV Pivot(max(Presents) for Day_V in (" + Query_Pivot + ")) as AvgIncomePerDay order by Wages,ExistingCode asc";
            DT_SH = objdata.RptEmployeeMultipleDetails(query);
            if (DT_SH.Rows.Count != 0)
            {
                string S_No_Add = "0";
                for (int i = 0; i < DT_SH.Rows.Count; i++)
                {
                    if (Convert.ToDecimal(DT_SH.Rows[i]["Total_Hrs"].ToString()) != 0)
                    {
                        Response.Write("<tr>");
                        Response.Write("<td>" + (Convert.ToDecimal(S_No_Add) + Convert.ToDecimal(1)).ToString() + "</td>");
                        Response.Write("<td>" + DT_SH.Rows[i]["Wages"].ToString() + "</td>");
                        Response.Write("<td>" + DT_SH.Rows[i]["SubSection_Name"].ToString() + "</td>");
                        Response.Write("<td>" + DT_SH.Rows[i]["ExistingCode"].ToString() + "</td>");
                        Response.Write("<td>" + DT_SH.Rows[i]["FirstName"].ToString() + "</td>");
                        for (int j = 1; j <= daysAdded; j++)
                        {
                            Response.Write("<td>" + DT_SH.Rows[i][j.ToString()].ToString() + "</td>");
                        }
                        Response.Write("<td>" + DT_SH.Rows[i]["Total_Hrs"].ToString() + "</td>");
                        Response.Write("</tr>");

                        S_No_Add = (Convert.ToDecimal(S_No_Add) + Convert.ToDecimal(1)).ToString();
                    }
                }
            }
            Response.Write("</table>");

            Response.End();
            Response.Clear();
        }
        catch (Exception ex)
        {

        }
    }

    private void Between_Date_Query_Output_Abstract_CO_Unit()
    {
        string MacID = "";
        try
        {
            string TableName = "";


            TableName = "Employee_Mst";


            double Total_Time_get;
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            DataTable mLocalDS = new DataTable();

            AutoDTable.Columns.Add("SNo");
            AutoDTable.Columns.Add("DeptName");
            AutoDTable.Columns.Add("MachineID");
            AutoDTable.Columns.Add("ExistingCode");
            AutoDTable.Columns.Add("FirstName");
            AutoDTable.Columns.Add("Category");
            AutoDTable.Columns.Add("SubCategory");

            date1 = Convert.ToDateTime(FromDate);
            string dat = ToDate;
            Date2 = Convert.ToDateTime(dat);

            DateTime Query_Date_Check = new DateTime();
            DateTime DOJ_Date_Check_Emp = new DateTime();

            int daycount = (int)((Date2 - date1).TotalDays);
            int daysAdded = 0;
            string Query_header = "";
            string Query_Pivot = "";
            //while (daycount >= 0)
            //{
            //    DateTime dayy = Convert.ToDateTime(date1.AddDays(daysAdded).ToShortDateString());
            //    //string day1=string.Format("{MM/dd/yyyy}",date1.AddDays(daysAdded));
            //    AutoDTable.Columns.Add(Convert.ToString(dayy.Day.ToString()));

            //    if (daysAdded == 0)
            //    {
            //        Query_header = "isnull([" + dayy.Day.ToString() + "],'A') as [" + dayy.Day.ToString() + "]";
            //        Query_Pivot = "[" + dayy.Day.ToString() + "]";
            //    }
            //    else
            //    {
            //        Query_header = Query_header + ",isnull([" + dayy.Day.ToString() + "],'A') as [" + dayy.Day.ToString() + "]";
            //        Query_Pivot = Query_Pivot + ",[" + dayy.Day.ToString() + "]";
            //    }
            //    daycount -= 1;
            //    daysAdded += 1;
            //}

            AutoDTable.Columns.Add("P");
            //AutoDTable.Columns.Add("HD_RD");
            AutoDTable.Columns.Add("WP");
            //AutoDTable.Columns.Add("FS");
            //AutoDTable.Columns.Add("SS");
            //AutoDTable.Columns.Add("TS");
            AutoDTable.Columns.Add("OD");
            AutoDTable.Columns.Add("CO");
            AutoDTable.Columns.Add("CL");
            AutoDTable.Columns.Add("EL");
            AutoDTable.Columns.Add("A");
            AutoDTable.Columns.Add("ESL");
            AutoDTable.Columns.Add("H");
            AutoDTable.Columns.Add("WO");
            AutoDTable.Columns.Add("WFH");
            AutoDTable.Columns.Add("HP");
            AutoDTable.Columns.Add("WOH");
            AutoDTable.Columns.Add("LOP");
            AutoDTable.Columns.Add("OTH");
            AutoDTable.Columns.Add("PM");
            AutoDTable.Columns.Add("Payable_Days");

            //AutoDTable.Columns.Add("PL");
            //AutoDTable.Columns.Add("LTA");
            //AutoDTable.Columns.Add("ALW");


            //AutoDTable.Columns.Add("LOD");
            //AutoDTable.Columns.Add("NW");
            //AutoDTable.Columns.Add("WH");
            //AutoDTable.Columns.Add("SU");

            string query = "";

            query = "Select Distinct DeptName,MachineID,ExistingCode,FirstName,CatName[Category],Wages,SubSection_Name[SubCategory],DOJ,WeekOff from ( ";
            query = query + " Select Distinct EM.DeptName,EM.MachineID,EM.ExistingCode,EM.FirstName,EM.CatName,EM.Wages,EM.SubSection_Name,EM.DOJ,EM.WeekOff";
            query = query + " From LogTime_Days LD  ";

            //query = query + " (Case when EM.DOJ > LD.Attn_Date then '' when Datename(weekday,LD.Attn_Date)=EM.WeekOff then (CASE WHEN LD.Present = 1.0 THEN 'WH/X' WHEN LD.Present = 0.5 THEN 'WH/H' else 'WH/A' End) ";
            //query = query + " else (CASE WHEN LD.Present = 1.0 THEN 'X' WHEN LD.Present = 0.5 THEN 'H' else 'A' End) end) as Presents ";

            query = query + " Inner join " + TableName + " EM on EM.LocCode=LD.LocCode And EM.CompCode=LD.CompCode And EM.ExistingCode=LD.ExistingCode ";
            query = query + " Where LD.LocCode='" + SessionLcode + "' ";
            query = query + " And CONVERT(datetime,LD.Attn_Date,103) >= CONVERT(datetime,'" + FromDate + "',103)  And IsActive = 'Yes' ";
            query = query + " And CONVERT(datetime,LD.Attn_Date,103) <= CONVERT(datetime,'" + ToDate + "',103) ";

            if (SessionUserType_1 == "SuperSystemAdmin")
            {
                query = query + " and Eligible_PF='1'";
            }

            if (TokenNo != "")
            {
                query = query + " And LD.ExistingCode='" + TokenNo + "' And EM.ExistingCode='" + TokenNo + "'";
            }

            if (EmpType.ToString().ToUpper() == "STAFF".ToString().ToUpper())
            {
                query = query + " And EM.CatName in ('Manager','Officer','STAFF')";
            }
            else
            {
                query = query + " And EM.CatName in ('Worker')";
            }

            if (WagesType != "-Select-")
            {
                query = query + " And EM.Wages='" + WagesType + "'";
                query = query + " And LD.Wages='" + WagesType + "'";
            }

            if (Division != "-Select-")
            {
                query = query + " And EM.Division = '" + Division + "'";
            }

            query = query + " And EM.LocCode='" + SessionLcode + "') as CV ";
            //query = query + " pivot (max (Presents) for Day_V in (" + Query_Pivot + ")) as AvgIncomePerDay ";
            query = query + " order by ExistingCode Asc";

            dt = objdata.RptEmployeeMultipleDetails(query);


            //NFH Check start
            //query = "Select NFHDate from NFH_Mst Where CompCode ='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
            //query = query + " And convert(datetime,NFHDate,103) >= Convert(datetime,'" + FromDate + "',103) ";
            //query = query + " And convert(datetime,NFHDate,103) <= Convert(datetime,'" + ToDate + "',103)  ";
            //query = query + " Order by NFHDate Asc";

            //DataTable DT_NH = new DataTable();

            //DT_NH = objdata.RptEmployeeMultipleDetails(query);

            //if (DT_NH.Rows.Count != 0)
            //{
            //    for (int ih = 0; ih < DT_NH.Rows.Count; ih++)
            //    {
            //        DateTime dayy = Convert.ToDateTime(DT_NH.Rows[ih]["NFHDate"].ToString());

            //        for (int i = 0; i < dt.Rows.Count; i++)
            //        {
            //            string DOJ_Date_Str = "";
            //            if (dt.Rows[i]["DOJ"].ToString() != "")
            //            {
            //                DOJ_Date_Str = dt.Rows[i]["DOJ"].ToString();
            //            }
            //            else
            //            {
            //                DOJ_Date_Str = "";
            //            }
            //            if (DOJ_Date_Str != "")
            //            {
            //                Query_Date_Check = Convert.ToDateTime(dayy.Date.ToString());
            //                DOJ_Date_Check_Emp = Convert.ToDateTime(DOJ_Date_Str.ToString());

            //                if (DOJ_Date_Check_Emp <= Query_Date_Check)
            //                {
            //                    if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "P")
            //                    {
            //                        dt.Rows[i]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "NH" + "</b></span>";
            //                    }

            //                    if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "P/A")
            //                    {
            //                        dt.Rows[i]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "NH" + "</b></span>";
            //                    }

            //                    if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "A")
            //                    {
            //                        dt.Rows[i]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "NH" + "</b></span>";
            //                    }

            //                    if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/X")
            //                    {
            //                        dt.Rows[i]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "NH" + "</b></span>";
            //                    }

            //                    if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/H")
            //                    {
            //                        dt.Rows[i]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "NH" + "</b></span>";
            //                    }

            //                    if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/A")
            //                    {
            //                        dt.Rows[i]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "NH" + "</b></span>";
            //                    }
            //                }
            //                else
            //                {
            //                    dt.Rows[i]["" + dayy.Day.ToString() + ""] = "";
            //                }
            //            }
            //        }
            //    }
            //}

            //NFH Check End

            for (int i = 0; i < dt.Rows.Count; i++)
            {

                AutoDTable.NewRow();
                AutoDTable.Rows.Add();

                string MachineID = dt.Rows[i]["MachineID"].ToString();
                MacID = MachineID;
                int DT_Row = AutoDTable.Rows.Count - 1;
                AutoDTable.Rows[DT_Row]["SNo"] = (Convert.ToDecimal(i) + Convert.ToDecimal(1)).ToString();
                AutoDTable.Rows[DT_Row]["DeptName"] = dt.Rows[i]["DeptName"].ToString();
                AutoDTable.Rows[DT_Row]["MachineID"] = dt.Rows[i]["MachineID"].ToString();
                AutoDTable.Rows[DT_Row]["ExistingCode"] = dt.Rows[i]["ExistingCode"].ToString();
                AutoDTable.Rows[DT_Row]["FirstName"] = dt.Rows[i]["FirstName"].ToString();
                AutoDTable.Rows[DT_Row]["Category"] = dt.Rows[i]["Category"].ToString();
                AutoDTable.Rows[DT_Row]["SubCategory"] = dt.Rows[i]["SubCategory"].ToString();

                if (AutoDTable.Rows[DT_Row]["MachineID"].ToString() == "11000183")
                {
                    string dfdffd = "11000183";
                }

                string Emp_WH = dt.Rows[i]["WeekOff"].ToString();

                string DOJ_Date_Str = "";

                if (dt.Rows[i]["DOJ"].ToString() != "")
                {
                    DOJ_Date_Str = dt.Rows[i]["DOJ"].ToString();
                }
                else
                {
                    DOJ_Date_Str = "";
                }

                daycount = (int)((Date2 - date1).TotalDays);
                daysAdded = 0;



                //Summary Details

                //Total Present
                //Total Present

                DataTable DT_P = new DataTable();


                if (dt.Rows[i]["Category"].ToString().ToUpper() == "STAFF" || dt.Rows[i]["Category"].ToString().ToUpper() == "A1")
                {

                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'  ";
                    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And A.Attn_Date_Str Not in (";
                    SSQL = SSQL + " Select Convert(varchar(20),NFHDate,103) NFH_Date from NFH_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And CONVERT(datetime,NFHDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                    SSQL = SSQL + " And CONVERT(datetime,NFHDate,105) <= CONVERT(datetime,'" + ToDate + "',103))";
                    DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_P.Rows.Count > 0)
                    {
                        AutoDTable.Rows[DT_Row]["P"] = DT_P.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        AutoDTable.Rows[DT_Row]["P"] = "0.00";
                    }

                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' and A.Present<>1  ";
                    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                    //if (DT_P.Rows.Count > 0)
                    //{
                    //    AutoDTable.Rows[DT_Row]["HD_RD"] = DT_P.Rows[0]["Present"].ToString();
                    //}
                    //else
                    //{
                    //    AutoDTable.Rows[DT_Row]["HD_RD"] = "0.00";
                    //}
                }
                else
                {
                    //if (SessionLcode == "PRECOT - K" || SessionLcode == "PRECOT - M")
                    //{
                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName<>'STAFF' ";
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'  ";
                    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_P.Rows.Count > 0)
                    {
                        AutoDTable.Rows[DT_Row]["P"] = DT_P.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        AutoDTable.Rows[DT_Row]["P"] = "0.00";
                    }

                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' and A.Present<>1  ";
                    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                    //if (DT_P.Rows.Count > 0)
                    //{
                    //    AutoDTable.Rows[DT_Row]["HD_RD"] = DT_P.Rows[0]["Present"].ToString();
                    //}
                    //else
                    //{
                    //    AutoDTable.Rows[DT_Row]["HD_RD"] = "0.00";
                    //}
                    //}
                    //else
                    //{

                    //    string FD_P = "0";
                    //    string HD_P = "0";

                    //    //Full Day Present   

                    //    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    //    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                    //    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                    //    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    //    DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                    //    if (DT_P.Rows.Count > 0)
                    //    {
                    //        FD_P = DT_P.Rows[0]["Present"].ToString();
                    //    }

                    //    //Half Day Present   

                    //    SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                    //    SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),0)[Present],";
                    //    SSQL = SSQL + " isnull(LEFT(Days, CHARINDEX('.', Days)-1),0) [RD_Day] From (";

                    //    SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                    //    SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                    //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                    //    SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                    //    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                    //    DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                    //    if (DT_P.Rows.Count > 0)
                    //    {
                    //        HD_P = DT_P.Rows[0]["Present"].ToString();
                    //    }


                    //    AutoDTable.Rows[DT_Row]["P"] = (Convert.ToDecimal(FD_P) + Convert.ToDecimal(HD_P)).ToString();
                    //    AutoDTable.Rows[DT_Row]["HD_RD"] = DT_P.Rows[0]["RD_Day"].ToString();
                    //}
                }

                //Total Weekly off Present Day

                DataTable DT_WP = new DataTable();

                if (dt.Rows[i]["Category"].ToString().ToUpper() == "STAFF" || dt.Rows[i]["Category"].ToString().ToUpper() == "A1")
                {

                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_WP = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_WP.Rows.Count > 0)
                    {
                        AutoDTable.Rows[DT_Row]["WP"] = DT_WP.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        AutoDTable.Rows[DT_Row]["WP"] = "0.00";
                    }
                }
                else
                {
                    //if (SessionLcode == "PRECOT - K" || SessionLcode == "PRECOT - M")
                    //{
                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName<>'STAFF' ";
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_WP = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_WP.Rows.Count > 0)
                    {
                        AutoDTable.Rows[DT_Row]["WP"] = DT_WP.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        AutoDTable.Rows[DT_Row]["WP"] = "0.00";
                    }
                    //}
                    //else
                    //{
                    //    string FD_WP = "0";
                    //    string HD_WP = "0";

                    //    //Full Day Present   

                    //    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    //    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                    //    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                    //    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    //    DT_WP = objdata.RptEmployeeMultipleDetails(SSQL);

                    //    if (DT_WP.Rows.Count > 0)
                    //    {
                    //        FD_WP = DT_WP.Rows[0]["Present"].ToString();
                    //    }

                    //    //Half Day Present   

                    //    SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                    //    SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),0)[Present] From (";
                    //    SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                    //    SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                    //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                    //    SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                    //    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                    //    DT_WP = objdata.RptEmployeeMultipleDetails(SSQL);

                    //    if (DT_WP.Rows.Count > 0)
                    //    {
                    //        HD_WP = DT_WP.Rows[0]["Present"].ToString();
                    //    }


                    //    AutoDTable.Rows[DT_Row]["WP"] = (Convert.ToDecimal(FD_WP) + Convert.ToDecimal(HD_WP)).ToString();
                    //}
                }

                //Total First Shift Days

                DataTable DT_FS = new DataTable();

                if (dt.Rows[i]["Category"].ToString().ToUpper() == "STAFF" || dt.Rows[i]["Category"].ToString().ToUpper() == "A1")
                {
                    SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' And A.Shift in ('GENERAL','SHIFT1','SHIFT4','No Shift') ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                    //if (DT_FS.Rows.Count > 0)
                    //{
                    //    AutoDTable.Rows[DT_Row]["FS"] = DT_FS.Rows[0]["Present"].ToString();
                    //}
                    //else
                    //{
                    //    AutoDTable.Rows[DT_Row]["FS"] = "0.00";
                    //}
                }
                else
                {

                    //if (SessionLcode == "PRECOT - K" || SessionLcode == "PRECOT - M")
                    //{
                    SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName<>'STAFF' ";
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' And A.Shift in ('GENERAL','SHIFT1','SHIFT4','No Shift') ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                    //if (DT_FS.Rows.Count > 0)
                    //{
                    //    AutoDTable.Rows[DT_Row]["FS"] = DT_FS.Rows[0]["Present"].ToString();
                    //}
                    //else
                    //{
                    //    AutoDTable.Rows[DT_Row]["FS"] = "0.00";
                    //}
                    //}
                    //else
                    //{
                    //    string FD_FS = "0";
                    //    string HD_FS = "0";

                    //    //Full Day Present
                    //    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    //    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                    //    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                    //    SSQL = SSQL + " And A.Shift in('GENERAL','SHIFT1','SHIFT4','No Shift') ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    //    DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                    //    if (DT_FS.Rows.Count > 0)
                    //    {
                    //        FD_FS = DT_FS.Rows[0]["Present"].ToString();
                    //    }

                    //    //Half Day Present   

                    //    SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                    //    SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),'0.00')[Present] From (";
                    //    SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                    //    SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                    //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                    //    SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                    //    SSQL = SSQL + " And A.Shift in('GENERAL','SHIFT1','SHIFT4','No Shift') ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                    //    DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                    //    if (DT_FS.Rows.Count > 0)
                    //    {
                    //        HD_FS = DT_FS.Rows[0]["Present"].ToString();
                    //    }


                    //    AutoDTable.Rows[DT_Row]["FS"] = (Convert.ToDecimal(FD_FS) + Convert.ToDecimal(HD_FS)).ToString();
                    //}
                }

                //Total Second Shift Days

                DataTable DT_SS = new DataTable();

                if (dt.Rows[i]["Category"].ToString().ToUpper() == "STAFF" || dt.Rows[i]["Category"].ToString().ToUpper() == "A1")
                {
                    SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' And A.Shift='SHIFT2' ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_SS = objdata.RptEmployeeMultipleDetails(SSQL);

                    //if (DT_SS.Rows.Count > 0)
                    //{
                    //    AutoDTable.Rows[DT_Row]["SS"] = DT_SS.Rows[0]["Present"].ToString();
                    //}
                    //else
                    //{
                    //    AutoDTable.Rows[DT_Row]["SS"] = "0.00";
                    //}
                }
                else
                {

                    //if (SessionLcode == "PRECOT - K" || SessionLcode == "PRECOT - M")
                    //{
                    SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName<>'STAFF' ";
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' And A.Shift='SHIFT2' ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_SS = objdata.RptEmployeeMultipleDetails(SSQL);

                    //if (DT_SS.Rows.Count > 0)
                    //{
                    //    AutoDTable.Rows[DT_Row]["SS"] = DT_SS.Rows[0]["Present"].ToString();
                    //}
                    //else
                    //{
                    //    AutoDTable.Rows[DT_Row]["SS"] = "0.00";
                    //}
                    //}
                    //else
                    //{
                    //    string FD_SS = "0";
                    //    string HD_SS = "0";

                    //    //Full Day Present   

                    //    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    //    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                    //    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' and A.Shift='SHIFT2' ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    //    DT_SS = objdata.RptEmployeeMultipleDetails(SSQL);

                    //    if (DT_SS.Rows.Count > 0)
                    //    {
                    //        FD_SS = DT_SS.Rows[0]["Present"].ToString();
                    //    }

                    //    //Half Day Present   

                    //    SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                    //    SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),'0.00') [Present] From (";
                    //    SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                    //    SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                    //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                    //    SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' and A.Shift='SHIFT2' ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                    //    DT_SS = objdata.RptEmployeeMultipleDetails(SSQL);

                    //    if (DT_SS.Rows.Count > 0)
                    //    {
                    //        HD_SS = DT_SS.Rows[0]["Present"].ToString();
                    //    }

                    //    AutoDTable.Rows[DT_Row]["SS"] = (Convert.ToDecimal(FD_SS) + Convert.ToDecimal(HD_SS)).ToString();
                    //}
                }


                //Total Third Shift Days

                DataTable DT_TS = new DataTable();

                if (dt.Rows[i]["Category"].ToString().ToUpper() == "STAFF" || dt.Rows[i]["Category"].ToString().ToUpper() == "A1")
                {
                    SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' And A.Shift in ('SHIFT3','SHIFT5') ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_TS = objdata.RptEmployeeMultipleDetails(SSQL);

                    //if (DT_TS.Rows.Count > 0)
                    //{
                    //    AutoDTable.Rows[DT_Row]["TS"] = DT_TS.Rows[0]["Present"].ToString();
                    //}
                    //else
                    //{
                    //    AutoDTable.Rows[DT_Row]["TS"] = "0.00";
                    //}
                }
                else
                {
                    if (SessionLcode == "PRECOT - K")
                    {
                        SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName<>'STAFF' ";
                        SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' And A.Shift in ('SHIFT3','SHIFT5') ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_TS = objdata.RptEmployeeMultipleDetails(SSQL);

                        //if (DT_TS.Rows.Count > 0)
                        //{
                        //    AutoDTable.Rows[DT_Row]["TS"] = DT_TS.Rows[0]["Present"].ToString();
                        //}
                        //else
                        //{
                        //    AutoDTable.Rows[DT_Row]["TS"] = "0.00";
                        //}
                    }
                    else
                    {
                        string FD_TS = "0";
                        string HD_TS = "0";

                        //Full Day Present   

                        SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                        SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                        SSQL = SSQL + " And A.Shift in('SHIFT3','SHIFT5') ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_TS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_TS.Rows.Count > 0)
                        {
                            FD_TS = DT_TS.Rows[0]["Present"].ToString();
                        }

                        //Half Day Present   

                        SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                        SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),'0.00')[Present] From (";
                        SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                        SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                        SSQL = SSQL + " And A.Shift in('SHIFT3','SHIFT5') ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                        DT_TS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_TS.Rows.Count > 0)
                        {
                            HD_TS = DT_TS.Rows[0]["Present"].ToString();
                        }

                        // AutoDTable.Rows[DT_Row]["TS"] = (Convert.ToDecimal(FD_TS) + Convert.ToDecimal(HD_TS)).ToString();
                    }
                }


                //Total OnDuty----------------------------------------------------------------------------------------------------------

                DataTable DT_OD = new DataTable();

                string FD_OD = "0";
                string HD_OD = "0";

                SSQL = " Select isnull(Sum(Cast(Days as Decimal(18,2))),'0.00')[OD_Days] from OnDuty_Mst A ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.TokenNo and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3'  ";
                SSQL = SSQL + " And A.TokenNo='" + dt.Rows[i]["ExistingCode"].ToString() + "' And (WorkType='OnDuty' or WorkType='ON Duty') and Days<>'0' ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                DT_OD = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_OD.Rows.Count > 0)
                {
                    FD_OD = DT_OD.Rows[0]["OD_Days"].ToString();
                }

                SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), Cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8 ";
                SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),'0.00')[Present] From (";
                SSQL = SSQL + " Select Sum(cast(A.Total_Hrs as decimal(18,2))) Hrs, cast((Sum(cast(A.Total_Hrs as decimal(18,2)))/8) as decimal(18,2)) as Days ";
                SSQL = SSQL + " From OnDuty_Mst A Inner join Employee_Mst B on B.ExistingCode=A.TokenNo and B.CompCode=A.CompCode And B.LocCode=A.LocCode";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3' ";
                SSQL = SSQL + " And A.TokenNo='" + dt.Rows[i]["ExistingCode"].ToString() + "' And (WorkType='OnDuty' or WorkType='ON Duty') and Days='0' ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ) as p";

                DT_OD = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_OD.Rows.Count > 0)
                {
                    HD_OD = DT_OD.Rows[0]["Present"].ToString();
                }

                AutoDTable.Rows[DT_Row]["OD"] = (Convert.ToDecimal(FD_OD) + Convert.ToDecimal(HD_OD)).ToString();

                //----------------------------------------------------------------------------------------------------------

                //Total Work From Home----------------------------------------------------------------------------------------------------------

                DataTable DT_WFH = new DataTable();

                string WFH_Days = "0";

                SSQL = " Select isnull(Sum(Cast(Days as Decimal(18,2))),'0.00')[WFH_Days] from OnDuty_Mst A ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.TokenNo and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3'  ";
                SSQL = SSQL + " And A.TokenNo='" + dt.Rows[i]["ExistingCode"].ToString() + "' And (WorkType='Work From Home') and Days <>'0' ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                DT_WFH = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_WFH.Rows.Count > 0)
                {
                    WFH_Days = DT_WFH.Rows[0]["WFH_Days"].ToString();
                }
                AutoDTable.Rows[DT_Row]["WFH"] = WFH_Days.ToString();

                //All Leave Types

                DataTable DT_LV = new DataTable();

                AutoDTable.Rows[DT_Row]["CO"] = "0.00";
                AutoDTable.Rows[DT_Row]["CL"] = "0.00";
                AutoDTable.Rows[DT_Row]["EL"] = "0.00";
                AutoDTable.Rows[DT_Row]["ESL"] = "0.00";
                AutoDTable.Rows[DT_Row]["LOP"] = "0.00";
                //AutoDTable.Rows[DT_Row]["PL"] = "0.00";
                //AutoDTable.Rows[DT_Row]["LTA"] = "0.00";
                //AutoDTable.Rows[DT_Row]["ALW"] = "0.00";
                //AutoDTable.Rows[DT_Row]["LOD"] = "0.00";
                //AutoDTable.Rows[DT_Row]["NW"] = "0.00";
                //AutoDTable.Rows[DT_Row]["SU"] = "0.00";

                SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                SSQL = SSQL + " And EmpNo='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                SSQL = SSQL + " Group by LOP ";

                DT_LV = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_LV.Rows.Count > 0)
                {
                    for (int l = 0; l < DT_LV.Rows.Count; l++)
                    {
                        if (DT_LV.Rows[l]["LOP"].ToString() == "CO")
                        {
                            AutoDTable.Rows[DT_Row]["CO"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        }
                        else if (DT_LV.Rows[l]["LOP"].ToString() == "CL")
                        {
                            AutoDTable.Rows[DT_Row]["CL"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        }
                        else if (DT_LV.Rows[l]["LOP"].ToString() == "EL")
                        {
                            AutoDTable.Rows[DT_Row]["EL"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        }
                        else if (DT_LV.Rows[l]["LOP"].ToString() == "ESL")
                        {
                            AutoDTable.Rows[DT_Row]["ESL"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        }
                        else if (DT_LV.Rows[l]["LOP"].ToString() == "LOP")
                        {
                            AutoDTable.Rows[DT_Row]["LOP"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        }
                        //else if (DT_LV.Rows[l]["LOP"].ToString() == "PL")
                        //{
                        //    AutoDTable.Rows[DT_Row]["PL"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        //}
                        //else if (DT_LV.Rows[l]["LOP"].ToString() == "LTA")
                        //{
                        //    AutoDTable.Rows[DT_Row]["LTA"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        //}
                        //else if (DT_LV.Rows[l]["LOP"].ToString() == "ALW")
                        //{
                        //    AutoDTable.Rows[DT_Row]["ALW"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        //}
                        //else if (DT_LV.Rows[l]["LOP"].ToString() == "NW")
                        //{
                        //    AutoDTable.Rows[DT_Row]["NW"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        //}
                        //else if (DT_LV.Rows[l]["LOP"].ToString() == "LOD")
                        //{
                        //    AutoDTable.Rows[DT_Row]["LOD"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        //}
                        //else if (DT_LV.Rows[l]["LOP"].ToString() == "SU")
                        //{
                        //    AutoDTable.Rows[DT_Row]["SU"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        //}
                    }
                }


                //Total Absent-----------------------------------------------------
                DataTable DT_Q_DOJ = new DataTable();

                string FMDate_DOJ = date1.ToString("dd/MM/yyyy");

                SSQL = "Select * from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " And EmpNo='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                SSQL = SSQL + " And DATENAME(MM,DOJ)=DATENAME(MM,Convert(Date,'" + FMDate_DOJ + "',105)) And YEAR(DOJ)=YEAR(Convert(Date,'" + FMDate_DOJ + "',105))";

                DT_Q_DOJ = objdata.RptEmployeeMultipleDetails(SSQL);

                DataTable DT_A = new DataTable();
                DateTime Date1_A = Convert.ToDateTime(date1);
                DateTime Date2_A = Convert.ToDateTime(Date2);

                if (DT_Q_DOJ.Rows.Count > 0)
                {
                    Date1_A = Convert.ToDateTime(DT_Q_DOJ.Rows[0]["DOJ"].ToString());
                }

                int daycount_A = (int)((Date2_A - Date1_A).TotalDays);
                int daysAdded_A = daycount_A + 1;

                string Final_Total_Days = "0";
                string Final_Absent_Days = "0";
                string Total_Leave_And_OD_Days = "0";
                string Total_Present_Days = AutoDTable.Rows[DT_Row]["P"].ToString();
                Final_Total_Days = daysAdded_A.ToString();

                SSQL = " Select Sum(isnull(P.OD_Days,0)) as OD_Days,Sum(isnull(P.WeekOff,0)) as [WeekOff],Sum(isnull(P.LeaveDays,0)) as [LeaveDays],Sum(isnull(P.WFH,0)) as WFH From (";

                SSQL = SSQL + " Select isnull(Sum(Cast(Days as Decimal(18,2))),'0.00')[OD_Days],0[WeekOff],0[LeaveDays],0[WFH] from OnDuty_Mst A ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.TokenNo and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3'  ";
                SSQL = SSQL + " And A.TokenNo='" + dt.Rows[i]["ExistingCode"].ToString() + "' And (WorkType='OnDuty' or WorkType='ON Duty') and Days<>'0' ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                SSQL = SSQL + " UNION ALL";

                SSQL = SSQL + " Select 0 [OD_Days],0[WeekOff],0[LeaveDays],isnull(Sum(Cast(Days as Decimal(18,2))),'0.00') as WFH from OnDuty_Mst A ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.TokenNo and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3'  ";
                SSQL = SSQL + " And A.TokenNo='" + dt.Rows[i]["ExistingCode"].ToString() + "' And (WorkType='Work From Home') and Days<>'0' ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";



                SSQL = SSQL + " UNION ALL";

                SSQL = SSQL + " Select 0 [OD_Days],isnull(Count(*),0)[WeekOff],0[LeaveDays],0[WFH] from LogTime_Days A ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' ";
                SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + DOJ_Date_Str + "',103) ";
                SSQL = SSQL + " And A.Attn_Date_Str Not in (";
                SSQL = SSQL + " Select Convert(varchar(20),NFHDate,103) NFH_Date from NFH_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                SSQL = SSQL + " And CONVERT(datetime,NFHDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                SSQL = SSQL + " And CONVERT(datetime,NFHDate,105) <= CONVERT(datetime,'" + ToDate + "',103))";

                SSQL = SSQL + " UNION ALL ";

                SSQL = SSQL + " Select 0 [OD_Days],0[WeekOff],Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays],0[WFH] from Leave_Register_Mst ";
                SSQL = SSQL + " Where CompCode='" + SessionCcode + "' and  Loccode='" + SessionLcode + "' ";
                SSQL = SSQL + " And LeaveStatus='3' and ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' ";
                SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103)  ";
                SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And LeaveType <> 'Weekly Off'";
                SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103)";

                SSQL = SSQL + " UNION ALL ";

                SSQL = SSQL + " Select 0 [OD_Days],0[WeekOff],Isnull(Count(*),'0')[LeaveDays],0[WFH] from NFH_Mst A ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) <= CONVERT(datetime,'" + ToDate + "',103)";
                SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + DOJ_Date_Str + "',103))P ";

                DT_A = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_A.Rows.Count > 0)
                {
                    Total_Leave_And_OD_Days = (Convert.ToDecimal(DT_A.Rows[0]["LeaveDays"].ToString()) + Convert.ToDecimal(DT_A.Rows[0]["OD_Days"].ToString())).ToString();
                    Total_Leave_And_OD_Days = (Convert.ToDecimal(Total_Leave_And_OD_Days) + Convert.ToDecimal(DT_A.Rows[0]["WeekOff"].ToString())).ToString();
                    Total_Leave_And_OD_Days = (Convert.ToDecimal(Total_Leave_And_OD_Days) + Convert.ToDecimal(DT_A.Rows[0]["WFH"].ToString())).ToString();
                }
                Final_Absent_Days = (Convert.ToDecimal(Final_Total_Days) - (Convert.ToDecimal(Total_Leave_And_OD_Days) + Convert.ToDecimal(Total_Present_Days))).ToString();
                if (Convert.ToDecimal(Final_Absent_Days) <= 0)
                {
                    Final_Absent_Days = "0";
                }
                AutoDTable.Rows[DT_Row]["A"] = Final_Absent_Days;


                //-----------------------------------------------------------------


                //Total Holiday(NFH)

                DataTable DT_NFH = new DataTable();

                SSQL = " Select Isnull(Count(*),'0')[NFH] from NFH_Mst A ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + DOJ_Date_Str + "',103)";

                DT_NFH = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_NFH.Rows.Count > 0)
                {
                    AutoDTable.Rows[DT_Row]["H"] = DT_NFH.Rows[0]["NFH"].ToString();
                }
                else
                {
                    AutoDTable.Rows[DT_Row]["H"] = "0.00";
                }


                //Total Weekly Off

                DataTable DT_WO = new DataTable();

                SSQL = " Select isnull(Count(*),0)[WeekOff] from LogTime_Days A ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' ";
                SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + DOJ_Date_Str + "',103) ";

                DT_WO = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_WO.Rows.Count > 0)
                {
                    AutoDTable.Rows[DT_Row]["WO"] = DT_WO.Rows[0]["WeekOff"].ToString();
                }
                else
                {
                    AutoDTable.Rows[DT_Row]["WO"] = "0.00";
                }

                //Total Permission

                DataTable DT_PM = new DataTable();

                SSQL = " Select Isnull(Sum(Permin),'0.00')[Permission] from MstPermission ";
                SSQL = SSQL + " Where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "'  And Status='3' ";
                SSQL = SSQL + " And EmpNo='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                SSQL = SSQL + " And CONVERT(datetime,FDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,FDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,TDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,TDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                DT_PM = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_PM.Rows.Count > 0)
                {
                    AutoDTable.Rows[DT_Row]["PM"] = DT_PM.Rows[0]["Permission"].ToString();
                }
                else
                {
                    AutoDTable.Rows[DT_Row]["PM"] = "0.00";
                }


                //Total Holiday Present


                DataTable DT_HP = new DataTable();

                SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A  ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                SSQL = SSQL + " Inner join NFH_Mst C on C.CompCode=A.CompCode And C.LocCode=A.LocCode ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) = CONVERT(datetime,C.NFHDate,103) ";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                DT_HP = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_HP.Rows.Count > 0)
                {
                    AutoDTable.Rows[DT_Row]["HP"] = DT_HP.Rows[0]["Present"].ToString();
                }
                else
                {
                    AutoDTable.Rows[DT_Row]["HP"] = "0.00";
                }

                //Total Work on Holdiay

                DataTable DT_WOH = new DataTable();

                SSQL = " Select isnull(Sum(Cast(Days as Decimal(18,2))),'0.00')[WOH] From OnDuty_Mst A ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3' ";
                SSQL = SSQL + " And A.TokenNo='" + dt.Rows[i]["ExistingCode"].ToString() + "' And WorkType='Work On Holiday' ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                DT_WOH = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_WOH.Rows.Count > 0)
                {
                    AutoDTable.Rows[DT_Row]["WOH"] = DT_WOH.Rows[0]["WOH"].ToString();
                }
                else
                {
                    AutoDTable.Rows[DT_Row]["WOH"] = "0.00";
                }


                //Total OT Hour

                DataTable DT_OT = new DataTable();

                SSQL = " Select Isnull(Sum(Cast(OTHrs as decimal(18,2))),'0.00')[OT_Hr] from OTHours where CCode='" + SessionCcode + "'  ";
                SSQL = SSQL + " And LCode='" + SessionLcode + "' And Status='3' And TokenNo='" + dt.Rows[i]["ExistingCode"].ToString() + "' ";
                SSQL = SSQL + " And CONVERT(datetime,TranDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,TranDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                DT_OT = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_OT.Rows.Count > 0)
                {
                    AutoDTable.Rows[DT_Row]["OTH"] = DT_OT.Rows[0]["OT_Hr"].ToString();
                }
                else
                {
                    AutoDTable.Rows[DT_Row]["OTH"] = "0.00";
                }

                //Total Work Hour

                //Total Extra Hour

                DataTable DT_EW = new DataTable();

                //SSQL = " Select isnull(Sum(Cast(Total_hrs as Decimal(18,2))),'0.00')[WH] From OnDuty_Mst A ";
                //SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3' ";
                //SSQL = SSQL + " And A.TokenNo='" + dt.Rows[i]["ExistingCode"].ToString() + "' And WorkType='Extra Hours' ";
                //SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                //SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                //SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                //SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                //DT_EW = objdata.RptEmployeeMultipleDetails(SSQL);

                //if (DT_EW.Rows.Count > 0)
                //{
                //    AutoDTable.Rows[DT_Row]["WH"] = DT_EW.Rows[0]["WH"].ToString();
                //}
                //else
                //{
                //    AutoDTable.Rows[DT_Row]["WH"] = "0.00";
                //}


                //Total Payable Days
                string Total_Pay_Days_Str = "0";
                Total_Pay_Days_Str = (Convert.ToDecimal(AutoDTable.Rows[DT_Row]["P"].ToString())).ToString();//+ Convert.ToDecimal(AutoDTable.Rows[DT_Row]["OD"].ToString()) + Convert.ToDecimal(AutoDTable.Rows[DT_Row]["H"].ToString())
                Total_Pay_Days_Str = (Convert.ToDecimal(Total_Pay_Days_Str) + Convert.ToDecimal(AutoDTable.Rows[DT_Row]["CO"].ToString())).ToString();
                Total_Pay_Days_Str = (Convert.ToDecimal(Total_Pay_Days_Str) + Convert.ToDecimal(AutoDTable.Rows[DT_Row]["CL"].ToString())).ToString();
                Total_Pay_Days_Str = (Convert.ToDecimal(Total_Pay_Days_Str) + Convert.ToDecimal(AutoDTable.Rows[DT_Row]["EL"].ToString())).ToString();
                Total_Pay_Days_Str = (Convert.ToDecimal(Total_Pay_Days_Str) + Convert.ToDecimal(AutoDTable.Rows[DT_Row]["WFH"].ToString())).ToString();


                AutoDTable.Rows[DT_Row]["Payable_Days"] = Total_Pay_Days_Str;
            }

            if (AutoDTable.Rows.Count != 0)
            {
                grid.DataSource = AutoDTable;
                grid.DataBind();
                string attachment = "attachment;filename=Attendance_Summary_Between_Dates_" + Convert.ToDateTime(DateTime.Now).ToString("mmss") + ".xls";
                Response.ClearContent();
                Response.AddHeader("content-disposition", attachment);
                Response.ContentType = "application/ms-excel";
                grid.HeaderStyle.Font.Bold = true;
                System.IO.StringWriter stw = new System.IO.StringWriter();
                HtmlTextWriter htextw = new HtmlTextWriter(stw);
                grid.RenderControl(htextw);

                Response.Write("<table><tr Font-Bold='true'><td colspan='13' align='center'><a style=\"font-weight:bold;align='center'\">PREMIER LIMITED</a></td></tr></table>");
                Response.Write("<table><tr Font-Bold='true'><td colspan='13' align='center'><a style=\"font-weight:bold;align='center'\">" + SessionLcode + "</a></td></tr></table>");
                Response.Write("<table><tr Font-Bold='true'><td colspan='13' align='center'><a style=\"font-weight:bold;align='center'\">Attendance Summary Between Dates Report on " + FromDate + " To " + ToDate + "</a></td></tr></table>");

                Response.Write(stw.ToString());

                Response.Write("<table><tr></tr><tr></tr><tr></tr></table>");

                Response.Write("<table border='1'>");
                Response.Write("<tr Font-Bold='true'><td>P</td><td>Present</td></tr>");
                //Response.Write("<tr Font-Bold='true'><td>HD/RD</td><td>Half Day / RoundOff Day</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>WP</td><td>Weekly off Present Day</td></tr>");
                //Response.Write("<tr Font-Bold='true'><td>FS</td><td>First Shift Days</td></tr>");
                //Response.Write("<tr Font-Bold='true'><td>SS</td><td>Second Shift Days</td></tr>");
                //Response.Write("<tr Font-Bold='true'><td>TS</td><td>Third Shift Days</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>OD</td><td>OnDuty</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>CO</td><td>Compensatory Off</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>CL</td><td>Casual Leave</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>EL</td><td>Earned Leave</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>A</td><td>Absent</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>ESL</td><td>ESI Leave</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>H</td><td>Holiday</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>WO</td><td>Weekly Off</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>WFH</td><td>Work From Home</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>HP</td><td>Holiday Present</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>WOH</td><td>Work On Holiday</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>LOP</td><td>Loss Of Pay</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>OTH</td><td>OverTime Hours</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>PM</td><td>Permission</td></tr>");
                //Response.Write("<tr Font-Bold='true'><td>PL</td><td>Personal Leave</td></tr>");
                //Response.Write("<tr Font-Bold='true'><td>LTA</td><td>LTA Leave</td></tr>");
                //Response.Write("<tr Font-Bold='true'><td>ALW</td><td>ALW Leave</td></tr>");
                //Response.Write("<tr Font-Bold='true'><td>LOD</td><td>Lay Off Day</td></tr>");
                //Response.Write("<tr Font-Bold='true'><td>NW</td><td>No Work</td></tr>");
                //Response.Write("<tr Font-Bold='true'><td>WH</td><td>Work Hour(Extra Hours)</td></tr>");
                //Response.Write("<tr Font-Bold='true'><td>SU</td><td>Suspension Day</td></tr>");
                Response.Write("</table>");
                //AutoDTable.Columns.Add("PL");
                //AutoDTable.Columns.Add("LTA");
                //AutoDTable.Columns.Add("ALW");


                //AutoDTable.Columns.Add("LOD");
                //AutoDTable.Columns.Add("NW");
                //AutoDTable.Columns.Add("WH");
                //AutoDTable.Columns.Add("SU");

                Response.End();
                Response.Clear();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('No More Records..');", true);
            }
        }
        catch (Exception ex)
        {
            string dd = MacID;
        }
    }

    private void Between_Date_Query_Shift_Output()
    {
        string MacID = "";
        try
        {
            string TableName = "";

            if (Status == "Pending")
            {
                TableName = "Employee_Mst_New_Emp";
            }

            else
            {
                TableName = "Employee_Mst";
            }

            double Total_Time_get;
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            DataTable mLocalDS = new DataTable();

            AutoDTable.Columns.Add("SNo");
            AutoDTable.Columns.Add("DeptName");
            AutoDTable.Columns.Add("MachineID");
            AutoDTable.Columns.Add("ExistingCode");
            AutoDTable.Columns.Add("FirstName");
            AutoDTable.Columns.Add("Category");
            AutoDTable.Columns.Add("SubCategory");

            date1 = Convert.ToDateTime(FromDate);
            string dat = ToDate;
            Date2 = Convert.ToDateTime(dat);

            DateTime Query_Date_Check = new DateTime();
            DateTime DOJ_Date_Check_Emp = new DateTime();

            int daycount = (int)((Date2 - date1).TotalDays);
            int daysAdded = 0;
            string Query_header = "";
            string Query_Pivot = "";
            while (daycount >= 0)
            {
                DateTime dayy = Convert.ToDateTime(date1.AddDays(daysAdded).ToShortDateString());
                //string day1=string.Format("{MM/dd/yyyy}",date1.AddDays(daysAdded));
                AutoDTable.Columns.Add(Convert.ToString(dayy.Day.ToString()));

                if (daysAdded == 0)
                {
                    Query_header = "isnull([" + dayy.Day.ToString() + "],'A') as [" + dayy.Day.ToString() + "]";
                    Query_Pivot = "[" + dayy.Day.ToString() + "]";
                }
                else
                {
                    Query_header = Query_header + ",isnull([" + dayy.Day.ToString() + "],'A') as [" + dayy.Day.ToString() + "]";
                    Query_Pivot = Query_Pivot + ",[" + dayy.Day.ToString() + "]";
                }
                daycount -= 1;
                daysAdded += 1;
            }

            AutoDTable.Columns.Add("P");
            AutoDTable.Columns.Add("HD_RD");
            AutoDTable.Columns.Add("WP");
            AutoDTable.Columns.Add("FS");
            AutoDTable.Columns.Add("SS");
            AutoDTable.Columns.Add("TS");
            AutoDTable.Columns.Add("OD");
            AutoDTable.Columns.Add("CO");
            AutoDTable.Columns.Add("CL");
            AutoDTable.Columns.Add("EL");
            AutoDTable.Columns.Add("A");
            AutoDTable.Columns.Add("ESL");
            AutoDTable.Columns.Add("H");
            AutoDTable.Columns.Add("WO");
            AutoDTable.Columns.Add("PM");
            AutoDTable.Columns.Add("HP");
            AutoDTable.Columns.Add("WOH");
            AutoDTable.Columns.Add("LOP");
            AutoDTable.Columns.Add("OTH");
            AutoDTable.Columns.Add("PL");
            AutoDTable.Columns.Add("LTA");
            AutoDTable.Columns.Add("ALW");
            AutoDTable.Columns.Add("LOD");
            AutoDTable.Columns.Add("NW");
            AutoDTable.Columns.Add("WH");
            AutoDTable.Columns.Add("SU");

            string query = "";

            query = "Select DeptName,MachineID,ExistingCode,FirstName,CatName[Category],Wages,SubSection_Name[SubCategory],DOJ,WeekOff," + Query_header + " from ( ";
            query = query + " Select EM.DeptName,EM.MachineID,EM.ExistingCode,EM.FirstName,EM.CatName,EM.Wages,EM.SubSection_Name,EM.DOJ,EM.WeekOff,";
            query = query + " DATENAME(dd, Attn_Date) as Day_V,";

            query = query + " Case When LD.Attn_Status Like '%P%' Then";
            query = query + " Case When Shift='GENERAL' Then 'G' When Shift='No Shift' Then 'N' When Shift='SHIFT1' Then '1' When Shift='SHIFT2' Then '2'";
            query = query + " When Shift='SHIFT3' Then '3' When Shift='SHIFT4' Then '4' When Shift='SHIFT5' Then '5' End else LD.Attn_Status End [Presents] From LogTime_Days LD";


            //query = query + " (Case when EM.DOJ > LD.Attn_Date then '' when Datename(weekday,LD.Attn_Date)=EM.WeekOff then (CASE WHEN LD.Present = 1.0 THEN 'WH/X' WHEN LD.Present = 0.5 THEN 'WH/H' else 'WH/A' End) ";
            //query = query + " else (CASE WHEN LD.Present = 1.0 THEN 'X' WHEN LD.Present = 0.5 THEN 'H' else 'A' End) end) as Presents ";

            query = query + " Inner join " + TableName + " EM on EM.LocCode=LD.LocCode And EM.CompCode=LD.CompCode And EM.ExistingCode=LD.ExistingCode ";
            query = query + " Where LD.LocCode='" + SessionLcode + "' ";
            query = query + " And CONVERT(datetime,LD.Attn_Date,103) >= CONVERT(datetime,'" + FromDate + "',103)  And IsActive = 'Yes' ";
            query = query + " And CONVERT(datetime,LD.Attn_Date,103) <= CONVERT(datetime,'" + ToDate + "',103) ";

            if (SessionUserType_1 == "SuperSystemAdmin")
            {
                query = query + " and Eligible_PF='1'";
            }

            if (TokenNo != "")
            {
                query = query + " And LD.ExistingCode='" + TokenNo + "' And EM.ExistingCode='" + TokenNo + "'";
            }

            if (EmpType.ToString().ToUpper() == "STAFF".ToString().ToUpper())
            {
                query = query + " And EM.CatName in ('Manager','Officer','STAFF')";
            }
            else
            {
                query = query + " And EM.CatName in ('Worker')";
            }

            if (WagesType != "-Select-")
            {
                query = query + " And EM.Wages='" + WagesType + "'";
                query = query + " And LD.Wages='" + WagesType + "'";
            }

            if (Division != "-Select-")
            {
                query = query + " And EM.Division = '" + Division + "'";
            }

            query = query + " And EM.LocCode='" + SessionLcode + "') as CV ";
            query = query + " pivot (max (Presents) for Day_V in (" + Query_Pivot + ")) as AvgIncomePerDay ";
            query = query + " order by ExistingCode Asc";

            dt = objdata.RptEmployeeMultipleDetails(query);


            //NFH Check start
            query = "Select NFHDate from NFH_Mst Where CompCode ='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
            query = query + " And convert(datetime,NFHDate,103) >= Convert(datetime,'" + FromDate + "',103) ";
            query = query + " And convert(datetime,NFHDate,103) <= Convert(datetime,'" + ToDate + "',103)  ";
            query = query + " Order by NFHDate Asc";

            DataTable DT_NH = new DataTable();

            DT_NH = objdata.RptEmployeeMultipleDetails(query);

            if (DT_NH.Rows.Count != 0)
            {
                for (int ih = 0; ih < DT_NH.Rows.Count; ih++)
                {
                    DateTime dayy = Convert.ToDateTime(DT_NH.Rows[ih]["NFHDate"].ToString());

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        string DOJ_Date_Str = "";
                        if (dt.Rows[i]["DOJ"].ToString() != "")
                        {
                            DOJ_Date_Str = dt.Rows[i]["DOJ"].ToString();
                        }
                        else
                        {
                            DOJ_Date_Str = "";
                        }
                        if (DOJ_Date_Str != "")
                        {
                            Query_Date_Check = Convert.ToDateTime(dayy.Date.ToString());
                            DOJ_Date_Check_Emp = Convert.ToDateTime(DOJ_Date_Str.ToString());

                            if (DOJ_Date_Check_Emp <= Query_Date_Check)
                            {
                                if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "P")
                                {
                                    dt.Rows[i]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "NH" + "</b></span>";
                                }

                                if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "P/A")
                                {
                                    dt.Rows[i]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "NH" + "</b></span>";
                                }

                                if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "A")
                                {
                                    dt.Rows[i]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "NH" + "</b></span>";
                                }

                                if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/X")
                                {
                                    dt.Rows[i]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "NH" + "</b></span>";
                                }

                                if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/H")
                                {
                                    dt.Rows[i]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "NH" + "</b></span>";
                                }

                                if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/A")
                                {
                                    dt.Rows[i]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "NH" + "</b></span>";
                                }
                            }
                            else
                            {
                                dt.Rows[i]["" + dayy.Day.ToString() + ""] = "";
                            }
                        }
                    }
                }
            }

            //NFH Check End

            for (int i = 0; i < dt.Rows.Count; i++)
            {

                AutoDTable.NewRow();
                AutoDTable.Rows.Add();

                string MachineID = dt.Rows[i]["MachineID"].ToString();
                MacID = MachineID;
                int DT_Row = AutoDTable.Rows.Count - 1;
                AutoDTable.Rows[DT_Row]["SNo"] = (Convert.ToDecimal(i) + Convert.ToDecimal(1)).ToString();
                AutoDTable.Rows[DT_Row]["DeptName"] = dt.Rows[i]["DeptName"].ToString();
                AutoDTable.Rows[DT_Row]["MachineID"] = dt.Rows[i]["MachineID"].ToString();
                AutoDTable.Rows[DT_Row]["ExistingCode"] = dt.Rows[i]["ExistingCode"].ToString();
                AutoDTable.Rows[DT_Row]["FirstName"] = dt.Rows[i]["FirstName"].ToString();
                AutoDTable.Rows[DT_Row]["Category"] = dt.Rows[i]["Category"].ToString();
                AutoDTable.Rows[DT_Row]["SubCategory"] = dt.Rows[i]["SubCategory"].ToString();

                if (AutoDTable.Rows[DT_Row]["MachineID"].ToString() == "1246")
                {

                }

                string Emp_WH = dt.Rows[i]["WeekOff"].ToString();

                string DOJ_Date_Str = "";

                if (dt.Rows[i]["DOJ"].ToString() != "")
                {
                    DOJ_Date_Str = dt.Rows[i]["DOJ"].ToString();
                }
                else
                {
                    DOJ_Date_Str = "";
                }

                daycount = (int)((Date2 - date1).TotalDays);
                daysAdded = 0;

                while (daycount >= 0)
                {
                    DateTime dayy = Convert.ToDateTime(date1.AddDays(daysAdded).ToShortDateString());

                    //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "X")
                    //{
                    //    dt.Rows[i]["" + dayy.Day.ToString() + ""] = "P";
                    //}

                    //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "H")
                    //{
                    //    dt.Rows[i]["" + dayy.Day.ToString() + ""] = "P/A";
                    //}

                    if (DOJ_Date_Str != "")
                    {
                        Query_Date_Check = Convert.ToDateTime(dayy.Date.ToString());
                        DOJ_Date_Check_Emp = Convert.ToDateTime(DOJ_Date_Str.ToString());
                        if (DOJ_Date_Check_Emp <= Query_Date_Check)
                        {
                            //AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString();
                            if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "P") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "P" + "</b></span>"; }
                            else if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "A")
                            {
                                AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() + "</b></span>";
                            }
                            else
                            {
                                AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() + "</b></span>";
                            }

                            //AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString();
                            //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "P") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "P" + "</b></span>"; }
                            //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "P/A") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:black><b>" + "P/A" + "</b></span>"; }

                            //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "A")
                            //{
                            // Check Leave,Permission and OD 

                            DataTable dt_leave = new DataTable();

                            query = " Select * from Leave_Register_Mst where EmpNo='" + dt.Rows[i]["ExistingCode"] + "' and CompCode='" + SessionCcode + "' ";
                            query = query + " And LocCode='" + SessionLcode + "' and LeaveStatus='3' And Convert(datetime,'" + dayy + "',103) between  ";
                            query = query + " Convert(datetime, FromDate,103) And convert(datetime, ToDate,103)";

                            dt_leave = objdata.RptEmployeeMultipleDetails(query);

                            if (dt_leave.Rows.Count != 0)
                            {
                                if (dt_leave.Rows[0]["LeaveType"].ToString() == "Earned Leave")
                                {
                                    if (dt_leave.Rows[0]["TotalDays"].ToString() == "0.5")
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() + "</b></span>";//"P/EL"
                                    }
                                    else
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "EL" + "</b></span>";
                                    }

                                }
                                else if (dt_leave.Rows[0]["LeaveType"].ToString() == "Casual Leave")
                                {
                                    if (dt_leave.Rows[0]["TotalDays"].ToString() == "0.5")
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() + "</b></span>";//"P/CL"
                                    }
                                    else
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "CL" + "</b></span>";
                                    }

                                }
                                else if (dt_leave.Rows[0]["LeaveType"].ToString() == "Compensatory Off")
                                {
                                    if (dt_leave.Rows[0]["TotalDays"].ToString() == "0.5")
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() + "</b></span>";//"P/CO"
                                    }
                                    else
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "CO" + "</b></span>";
                                    }
                                }
                                else if (dt_leave.Rows[0]["LeaveType"].ToString() == "ESI Leave")
                                {
                                    if (dt_leave.Rows[0]["TotalDays"].ToString() == "0.5")
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() + "</b></span>";//"P/ES"
                                    }
                                    else
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "ES" + "</b></span>";
                                    }
                                }
                                else if (dt_leave.Rows[0]["LeaveType"].ToString() == "COVID Leave")
                                {
                                    if (dt_leave.Rows[0]["TotalDays"].ToString() == "0.5")
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() + "</b></span>";
                                    }
                                    else
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "CD" + "</b></span>";
                                    }
                                }
                                else
                                {
                                    if (dt_leave.Rows[0]["TotalDays"].ToString() == "0.5")
                                    {

                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() + "</b></span>";
                                    }
                                    else
                                    {
                                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() + "</b></span>";
                                    }
                                }
                            }
                            else
                            {
                                query = "Select * from Onduty_Mst where Convert(datetime,'" + dayy + "',103) between convert(datetime,ONDutyFromDate,103)";
                                query = query + " and convert(datetime,ONDutyToDate,103) and Status='583' and TokenNo='" + dt.Rows[i]["ExistingCode"] + "'";
                                DataTable DT_O = objdata.RptEmployeeMultipleDetails(query);
                                if (DT_O.Rows.Count != 0)
                                {
                                    if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "P" || dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "P/A")
                                    {
                                        if (DT_O.Rows[0]["WorkType"].ToString() == "Work On Holiday")
                                        {
                                            AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:blue><b>" + "P/WOH" + "</b></span>";
                                        }
                                        else if (DT_O.Rows[0]["WorkType"].ToString() == "Work From Home")
                                        {
                                            AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:blue><b>" + "P/WFH" + "</b></span>";
                                        }
                                        else
                                        {
                                            AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:blue><b>" + "P/OD" + "</b></span>";
                                        }

                                    }
                                    else if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "A")
                                    {
                                        if (DT_O.Rows[0]["WorkType"].ToString() == "Work On Holiday")
                                        {
                                            AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:blue><b>" + "WOH" + "</b></span>";
                                        }
                                        else if (DT_O.Rows[0]["WorkType"].ToString() == "Work From Home")
                                        {
                                            AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:blue><b>" + "WFH" + "</b></span>";
                                        }
                                        else
                                        {
                                            AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:blue><b>" + "OD" + "</b></span>";
                                        }
                                    }
                                }
                                else if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "A")
                                {
                                    //AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "A" + "</b></span>";
                                }
                            }
                            //}
                            //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/X") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "WP" + "</b></span>"; }
                            //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/H") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "WP/A" + "</b></span>"; }
                            //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/A") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "WO" + "</b></span>"; }

                            //Manual Entry Leave Check

                        }
                        else
                        {
                            AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "";
                        }
                    }
                    else
                    {
                        if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "P") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "P" + "</b></span>"; }
                        else if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "A")
                        {
                            AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() + "</b></span>";
                        }
                        else
                        {
                            AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:blue><b>" + dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() + "</b></span>";
                        }
                        //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "P") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "P" + "</b></span>"; }
                        //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "P/A") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:black><b>" + "P/A" + "</b></span>"; }
                        //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "A") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "A" + "</b></span>"; }
                        //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/X") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "WH/X" + "</b></span>"; }
                        //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/H") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "WH/H" + "</b></span>"; }
                        //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/A") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "WH/A" + "</b></span>"; }
                    }

                    daycount -= 1;
                    daysAdded += 1;
                }

                //Summary Details

                //Total Present
                //Total Present

                DataTable DT_P = new DataTable();


                if (dt.Rows[i]["Category"].ToString().ToUpper() == "STAFF" || dt.Rows[i]["Category"].ToString().ToUpper() == "A1")
                {

                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'  ";
                    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_P.Rows.Count > 0)
                    {
                        AutoDTable.Rows[DT_Row]["P"] = DT_P.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        AutoDTable.Rows[DT_Row]["P"] = "0.00";
                    }

                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' and A.Present<>1  ";
                    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_P.Rows.Count > 0)
                    {
                        AutoDTable.Rows[DT_Row]["HD_RD"] = DT_P.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        AutoDTable.Rows[DT_Row]["HD_RD"] = "0.00";
                    }
                }
                else
                {
                    //if (SessionLcode == "PRECOT - K" || SessionLcode == "PRECOT - M")
                    //{
                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName<>'STAFF' ";
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'  ";
                    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_P.Rows.Count > 0)
                    {
                        AutoDTable.Rows[DT_Row]["P"] = DT_P.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        AutoDTable.Rows[DT_Row]["P"] = "0.00";
                    }

                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' and A.Present<>1  ";
                    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_P.Rows.Count > 0)
                    {
                        AutoDTable.Rows[DT_Row]["HD_RD"] = DT_P.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        AutoDTable.Rows[DT_Row]["HD_RD"] = "0.00";
                    }
                    //}
                    //else
                    //{

                    //    string FD_P = "0";
                    //    string HD_P = "0";

                    //    //Full Day Present   

                    //    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    //    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                    //    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                    //    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    //    DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                    //    if (DT_P.Rows.Count > 0)
                    //    {
                    //        FD_P = DT_P.Rows[0]["Present"].ToString();
                    //    }

                    //    //Half Day Present   

                    //    SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                    //    SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),0)[Present],";
                    //    SSQL = SSQL + " isnull(LEFT(Days, CHARINDEX('.', Days)-1),0) [RD_Day] From (";

                    //    SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                    //    SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                    //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                    //    SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                    //    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                    //    DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                    //    if (DT_P.Rows.Count > 0)
                    //    {
                    //        HD_P = DT_P.Rows[0]["Present"].ToString();
                    //    }


                    //    AutoDTable.Rows[DT_Row]["P"] = (Convert.ToDecimal(FD_P) + Convert.ToDecimal(HD_P)).ToString();
                    //    AutoDTable.Rows[DT_Row]["HD_RD"] = DT_P.Rows[0]["RD_Day"].ToString();
                    //}
                }

                //Total Weekly off Present Day

                DataTable DT_WP = new DataTable();

                if (dt.Rows[i]["Category"].ToString().ToUpper() == "STAFF" || dt.Rows[i]["Category"].ToString().ToUpper() == "A1")
                {

                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_WP = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_WP.Rows.Count > 0)
                    {
                        AutoDTable.Rows[DT_Row]["WP"] = DT_WP.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        AutoDTable.Rows[DT_Row]["WP"] = "0.00";
                    }
                }
                else
                {
                    //if (SessionLcode == "PRECOT - K" || SessionLcode == "PRECOT - M")
                    //{
                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName<>'STAFF' ";
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_WP = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_WP.Rows.Count > 0)
                    {
                        AutoDTable.Rows[DT_Row]["WP"] = DT_WP.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        AutoDTable.Rows[DT_Row]["WP"] = "0.00";
                    }
                    //}
                    //else
                    //{
                    //    string FD_WP = "0";
                    //    string HD_WP = "0";

                    //    //Full Day Present   

                    //    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    //    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                    //    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                    //    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    //    DT_WP = objdata.RptEmployeeMultipleDetails(SSQL);

                    //    if (DT_WP.Rows.Count > 0)
                    //    {
                    //        FD_WP = DT_WP.Rows[0]["Present"].ToString();
                    //    }

                    //    //Half Day Present   

                    //    SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                    //    SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),0)[Present] From (";
                    //    SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                    //    SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                    //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                    //    SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                    //    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                    //    DT_WP = objdata.RptEmployeeMultipleDetails(SSQL);

                    //    if (DT_WP.Rows.Count > 0)
                    //    {
                    //        HD_WP = DT_WP.Rows[0]["Present"].ToString();
                    //    }


                    //    AutoDTable.Rows[DT_Row]["WP"] = (Convert.ToDecimal(FD_WP) + Convert.ToDecimal(HD_WP)).ToString();
                    //}
                }

                //Total First Shift Days

                DataTable DT_FS = new DataTable();

                if (dt.Rows[i]["Category"].ToString().ToUpper() == "STAFF" || dt.Rows[i]["Category"].ToString().ToUpper() == "A1")
                {
                    SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' And A.Shift in ('GENERAL','SHIFT1','SHIFT4','No Shift') ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_FS.Rows.Count > 0)
                    {
                        AutoDTable.Rows[DT_Row]["FS"] = DT_FS.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        AutoDTable.Rows[DT_Row]["FS"] = "0.00";
                    }
                }
                else
                {

                    //if (SessionLcode == "PRECOT - K" || SessionLcode == "PRECOT - M")
                    //{
                    SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName<>'STAFF' ";
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' And A.Shift in ('GENERAL','SHIFT1','SHIFT4','No Shift') ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_FS.Rows.Count > 0)
                    {
                        AutoDTable.Rows[DT_Row]["FS"] = DT_FS.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        AutoDTable.Rows[DT_Row]["FS"] = "0.00";
                    }
                    //}
                    //else
                    //{
                    //    string FD_FS = "0";
                    //    string HD_FS = "0";

                    //    //Full Day Present
                    //    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    //    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                    //    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                    //    SSQL = SSQL + " And A.Shift in('GENERAL','SHIFT1','SHIFT4','No Shift') ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    //    DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                    //    if (DT_FS.Rows.Count > 0)
                    //    {
                    //        FD_FS = DT_FS.Rows[0]["Present"].ToString();
                    //    }

                    //    //Half Day Present   

                    //    SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                    //    SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),'0.00')[Present] From (";
                    //    SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                    //    SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                    //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                    //    SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                    //    SSQL = SSQL + " And A.Shift in('GENERAL','SHIFT1','SHIFT4','No Shift') ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                    //    DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                    //    if (DT_FS.Rows.Count > 0)
                    //    {
                    //        HD_FS = DT_FS.Rows[0]["Present"].ToString();
                    //    }


                    //    AutoDTable.Rows[DT_Row]["FS"] = (Convert.ToDecimal(FD_FS) + Convert.ToDecimal(HD_FS)).ToString();
                    //}
                }

                //Total Second Shift Days

                DataTable DT_SS = new DataTable();

                if (dt.Rows[i]["Category"].ToString().ToUpper() == "STAFF" || dt.Rows[i]["Category"].ToString().ToUpper() == "A1")
                {
                    SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' And A.Shift='SHIFT2' ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_SS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_SS.Rows.Count > 0)
                    {
                        AutoDTable.Rows[DT_Row]["SS"] = DT_SS.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        AutoDTable.Rows[DT_Row]["SS"] = "0.00";
                    }
                }
                else
                {

                    //if (SessionLcode == "PRECOT - K" || SessionLcode == "PRECOT - M")
                    //{
                    SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName<>'STAFF' ";
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' And A.Shift='SHIFT2' ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_SS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_SS.Rows.Count > 0)
                    {
                        AutoDTable.Rows[DT_Row]["SS"] = DT_SS.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        AutoDTable.Rows[DT_Row]["SS"] = "0.00";
                    }
                    //}
                    //else
                    //{
                    //    string FD_SS = "0";
                    //    string HD_SS = "0";

                    //    //Full Day Present   

                    //    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    //    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                    //    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' and A.Shift='SHIFT2' ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    //    DT_SS = objdata.RptEmployeeMultipleDetails(SSQL);

                    //    if (DT_SS.Rows.Count > 0)
                    //    {
                    //        FD_SS = DT_SS.Rows[0]["Present"].ToString();
                    //    }

                    //    //Half Day Present   

                    //    SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                    //    SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),'0.00') [Present] From (";
                    //    SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                    //    SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                    //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                    //    SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' and A.Shift='SHIFT2' ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                    //    DT_SS = objdata.RptEmployeeMultipleDetails(SSQL);

                    //    if (DT_SS.Rows.Count > 0)
                    //    {
                    //        HD_SS = DT_SS.Rows[0]["Present"].ToString();
                    //    }

                    //    AutoDTable.Rows[DT_Row]["SS"] = (Convert.ToDecimal(FD_SS) + Convert.ToDecimal(HD_SS)).ToString();
                    //}
                }


                //Total Third Shift Days

                DataTable DT_TS = new DataTable();

                if (dt.Rows[i]["Category"].ToString().ToUpper() == "STAFF" || dt.Rows[i]["Category"].ToString().ToUpper() == "A1")
                {
                    SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' And A.Shift in ('SHIFT3','SHIFT5') ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_TS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_TS.Rows.Count > 0)
                    {
                        AutoDTable.Rows[DT_Row]["TS"] = DT_TS.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        AutoDTable.Rows[DT_Row]["TS"] = "0.00";
                    }
                }
                else
                {
                    if (SessionLcode == "PRECOT - K")
                    {
                        SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName<>'STAFF' ";
                        SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' And A.Shift in ('SHIFT3','SHIFT5') ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_TS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_TS.Rows.Count > 0)
                        {
                            AutoDTable.Rows[DT_Row]["TS"] = DT_TS.Rows[0]["Present"].ToString();
                        }
                        else
                        {
                            AutoDTable.Rows[DT_Row]["TS"] = "0.00";
                        }
                    }
                    else
                    {
                        string FD_TS = "0";
                        string HD_TS = "0";

                        //Full Day Present   

                        SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                        SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                        SSQL = SSQL + " And A.Shift in('SHIFT3','SHIFT5') ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                        DT_TS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_TS.Rows.Count > 0)
                        {
                            FD_TS = DT_TS.Rows[0]["Present"].ToString();
                        }

                        //Half Day Present   

                        SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                        SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),'0.00')[Present] From (";
                        SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                        SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                        SSQL = SSQL + " And A.Shift in('SHIFT3','SHIFT5') ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                        DT_TS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_TS.Rows.Count > 0)
                        {
                            HD_TS = DT_TS.Rows[0]["Present"].ToString();
                        }

                        AutoDTable.Rows[DT_Row]["TS"] = (Convert.ToDecimal(FD_TS) + Convert.ToDecimal(HD_TS)).ToString();
                    }
                }


                //Total OnDuty----------------------------------------------------------------------------------------------------------

                DataTable DT_OD = new DataTable();

                string FD_OD = "0";
                string HD_OD = "0";

                SSQL = " Select isnull(Sum(Cast(Days as Decimal(18,2))),'0.00')[OD_Days] from OnDuty_Mst A ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.TokenNo and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3'  ";
                SSQL = SSQL + " And A.TokenNo='" + dt.Rows[i]["ExistingCode"].ToString() + "' And (WorkType='OnDuty' or WorkType='ON Duty') and Days<>'0' ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                DT_OD = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_OD.Rows.Count > 0)
                {
                    FD_OD = DT_OD.Rows[0]["OD_Days"].ToString();
                }

                SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), Cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8 ";
                SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),'0.00')[Present] From (";
                SSQL = SSQL + " Select Sum(cast(A.Total_Hrs as decimal(18,2))) Hrs, cast((Sum(cast(A.Total_Hrs as decimal(18,2)))/8) as decimal(18,2)) as Days ";
                SSQL = SSQL + " From OnDuty_Mst A Inner join Employee_Mst B on B.ExistingCode=A.TokenNo and B.CompCode=A.CompCode And B.LocCode=A.LocCode";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3' ";
                SSQL = SSQL + " And A.TokenNo='" + dt.Rows[i]["ExistingCode"].ToString() + "' And (WorkType='OnDuty' or WorkType='ON Duty') and Days='0' ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ) as p";

                DT_OD = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_OD.Rows.Count > 0)
                {
                    HD_OD = DT_OD.Rows[0]["Present"].ToString();
                }

                AutoDTable.Rows[DT_Row]["OD"] = (Convert.ToDecimal(FD_OD) + Convert.ToDecimal(HD_OD)).ToString();

                //----------------------------------------------------------------------------------------------------------


                //All Leave Types

                DataTable DT_LV = new DataTable();

                AutoDTable.Rows[DT_Row]["CO"] = "0.00";
                AutoDTable.Rows[DT_Row]["CL"] = "0.00";
                AutoDTable.Rows[DT_Row]["EL"] = "0.00";
                AutoDTable.Rows[DT_Row]["ESL"] = "0.00";
                AutoDTable.Rows[DT_Row]["LOP"] = "0.00";
                AutoDTable.Rows[DT_Row]["PL"] = "0.00";
                AutoDTable.Rows[DT_Row]["LTA"] = "0.00";
                AutoDTable.Rows[DT_Row]["ALW"] = "0.00";
                AutoDTable.Rows[DT_Row]["LOD"] = "0.00";
                AutoDTable.Rows[DT_Row]["NW"] = "0.00";
                AutoDTable.Rows[DT_Row]["SU"] = "0.00";

                SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                SSQL = SSQL + " And EmpNo='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                SSQL = SSQL + " Group by LOP ";

                DT_LV = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_LV.Rows.Count > 0)
                {
                    for (int l = 0; l < DT_LV.Rows.Count; l++)
                    {
                        if (DT_LV.Rows[l]["LOP"].ToString() == "CO")
                        {
                            AutoDTable.Rows[DT_Row]["CO"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        }
                        else if (DT_LV.Rows[l]["LOP"].ToString() == "CL")
                        {
                            AutoDTable.Rows[DT_Row]["CL"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        }
                        else if (DT_LV.Rows[l]["LOP"].ToString() == "EL")
                        {
                            AutoDTable.Rows[DT_Row]["EL"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        }
                        else if (DT_LV.Rows[l]["LOP"].ToString() == "ESL")
                        {
                            AutoDTable.Rows[DT_Row]["ESL"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        }
                        else if (DT_LV.Rows[l]["LOP"].ToString() == "LOP")
                        {
                            AutoDTable.Rows[DT_Row]["LOP"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        }
                        else if (DT_LV.Rows[l]["LOP"].ToString() == "PL")
                        {
                            AutoDTable.Rows[DT_Row]["PL"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        }
                        else if (DT_LV.Rows[l]["LOP"].ToString() == "LTA")
                        {
                            AutoDTable.Rows[DT_Row]["LTA"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        }
                        else if (DT_LV.Rows[l]["LOP"].ToString() == "ALW")
                        {
                            AutoDTable.Rows[DT_Row]["ALW"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        }
                        else if (DT_LV.Rows[l]["LOP"].ToString() == "NW")
                        {
                            AutoDTable.Rows[DT_Row]["NW"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        }
                        else if (DT_LV.Rows[l]["LOP"].ToString() == "LOD")
                        {
                            AutoDTable.Rows[DT_Row]["LOD"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        }
                        else if (DT_LV.Rows[l]["LOP"].ToString() == "SU")
                        {
                            AutoDTable.Rows[DT_Row]["SU"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                        }
                    }
                }


                //Total Absent-----------------------------------------------------
                DataTable DT_Q_DOJ = new DataTable();

                string FMDate_DOJ = date1.ToString("dd/MM/yyyy");

                SSQL = "Select * from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " And EmpNo='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                SSQL = SSQL + " And DATENAME(MM,DOJ)=DATENAME(MM,Convert(Date,'" + FMDate_DOJ + "',105)) And YEAR(DOJ)=YEAR(Convert(Date,'" + FMDate_DOJ + "',105))";

                DT_Q_DOJ = objdata.RptEmployeeMultipleDetails(SSQL);

                DataTable DT_A = new DataTable();
                DateTime Date1_A = Convert.ToDateTime(date1);
                DateTime Date2_A = Convert.ToDateTime(Date2);

                if (DT_Q_DOJ.Rows.Count > 0)
                {
                    Date1_A = Convert.ToDateTime(DT_Q_DOJ.Rows[0]["DOJ"].ToString());
                }

                int daycount_A = (int)((Date2_A - Date1_A).TotalDays);
                int daysAdded_A = daycount_A + 1;

                string Final_Total_Days = "0";
                string Final_Absent_Days = "0";
                string Total_Leave_And_OD_Days = "0";
                string Total_Present_Days = AutoDTable.Rows[DT_Row]["P"].ToString();
                Final_Total_Days = daysAdded_A.ToString();

                SSQL = " Select Sum(isnull(P.OD_Days,0)) as OD_Days,Sum(isnull(P.WeekOff,0)) as [WeekOff],Sum(isnull(P.LeaveDays,0)) as [LeaveDays] From (";

                SSQL = SSQL + " Select isnull(Sum(Cast(Days as Decimal(18,2))),'0.00')[OD_Days],0[WeekOff],0[LeaveDays] from OnDuty_Mst A ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.TokenNo and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3'  ";
                SSQL = SSQL + " And A.TokenNo='" + dt.Rows[i]["ExistingCode"].ToString() + "' And (WorkType='OnDuty' or WorkType='ON Duty') and Days<>'0' ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                SSQL = SSQL + " UNION ALL";

                SSQL = SSQL + " Select 0 [OD_Days],isnull(Count(*),0)[WeekOff],0[LeaveDays] from LogTime_Days A ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' ";
                SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + DOJ_Date_Str + "',103) ";

                SSQL = SSQL + " UNION ALL ";

                SSQL = SSQL + " Select 0 [OD_Days],0[WeekOff],Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                SSQL = SSQL + " Where CompCode='" + SessionCcode + "' and  Loccode='" + SessionLcode + "' ";
                SSQL = SSQL + " And LeaveStatus='3' and ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' ";
                SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103)  ";
                SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And LeaveType <> 'Weekly Off'";
                SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103)";

                SSQL = SSQL + " UNION ALL ";

                SSQL = SSQL + " Select 0 [OD_Days],0[WeekOff],Isnull(Count(*),'0')[LeaveDays] from NFH_Mst A ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) <= CONVERT(datetime,'" + ToDate + "',103)";
                SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + DOJ_Date_Str + "',103))P ";

                DT_A = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_A.Rows.Count > 0)
                {
                    Total_Leave_And_OD_Days = (Convert.ToDecimal(DT_A.Rows[0]["LeaveDays"].ToString()) + Convert.ToDecimal(DT_A.Rows[0]["OD_Days"].ToString())).ToString();
                    Total_Leave_And_OD_Days = (Convert.ToDecimal(Total_Leave_And_OD_Days) + Convert.ToDecimal(DT_A.Rows[0]["WeekOff"].ToString())).ToString();
                }
                Final_Absent_Days = (Convert.ToDecimal(Final_Total_Days) - (Convert.ToDecimal(Total_Leave_And_OD_Days) + Convert.ToDecimal(Total_Present_Days))).ToString();
                if (Convert.ToDecimal(Final_Absent_Days) <= 0)
                {
                    Final_Absent_Days = "0";
                }
                AutoDTable.Rows[DT_Row]["A"] = Final_Absent_Days;


                //-----------------------------------------------------------------


                //Total Holiday(NFH)

                DataTable DT_NFH = new DataTable();

                SSQL = " Select Isnull(Count(*),'0')[NFH] from NFH_Mst A ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + DOJ_Date_Str + "',103)";

                DT_NFH = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_NFH.Rows.Count > 0)
                {
                    AutoDTable.Rows[DT_Row]["H"] = DT_NFH.Rows[0]["NFH"].ToString();
                }
                else
                {
                    AutoDTable.Rows[DT_Row]["H"] = "0.00";
                }


                //Total Weekly Off

                DataTable DT_WO = new DataTable();

                SSQL = " Select isnull(Count(*),0)[WeekOff] from LogTime_Days A ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' ";
                SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + DOJ_Date_Str + "',103) ";
                SSQL = SSQL + " And A.Attn_Date_Str Not in (";
                SSQL = SSQL + " Select Convert(varchar(20),NFHDate,103) NFH_Date from NFH_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                SSQL = SSQL + " And CONVERT(datetime,NFHDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                SSQL = SSQL + " And CONVERT(datetime,NFHDate,105) <= CONVERT(datetime,'" + ToDate + "',103))";

                DT_WO = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_WO.Rows.Count > 0)
                {
                    AutoDTable.Rows[DT_Row]["WO"] = DT_WO.Rows[0]["WeekOff"].ToString();
                }
                else
                {
                    AutoDTable.Rows[DT_Row]["WO"] = "0.00";
                }

                //Total Permission

                DataTable DT_PM = new DataTable();

                SSQL = " Select Isnull(Sum(Permin),'0.00')[Permission] from MstPermission ";
                SSQL = SSQL + " Where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "'  And Status='3' ";
                SSQL = SSQL + " And EmpNo='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                SSQL = SSQL + " And CONVERT(datetime,FDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,FDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,TDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,TDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                DT_PM = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_PM.Rows.Count > 0)
                {
                    AutoDTable.Rows[DT_Row]["PM"] = DT_PM.Rows[0]["Permission"].ToString();
                }
                else
                {
                    AutoDTable.Rows[DT_Row]["PM"] = "0.00";
                }


                //Total Holiday Present


                DataTable DT_HP = new DataTable();

                SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A  ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                SSQL = SSQL + " Inner join NFH_Mst C on C.CompCode=A.CompCode And C.LocCode=A.LocCode ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) = CONVERT(datetime,C.NFHDate,103) ";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                DT_HP = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_HP.Rows.Count > 0)
                {
                    AutoDTable.Rows[DT_Row]["HP"] = DT_HP.Rows[0]["Present"].ToString();
                }
                else
                {
                    AutoDTable.Rows[DT_Row]["HP"] = "0.00";
                }

                //Total Work on Holdiay

                DataTable DT_WOH = new DataTable();

                SSQL = " Select isnull(Sum(Cast(Days as Decimal(18,2))),'0.00')[WOH] From OnDuty_Mst A ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3' ";
                SSQL = SSQL + " And A.TokenNo='" + dt.Rows[i]["ExistingCode"].ToString() + "' And WorkType='Work On Holiday' ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                DT_WOH = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_WOH.Rows.Count > 0)
                {
                    AutoDTable.Rows[DT_Row]["WOH"] = DT_WOH.Rows[0]["WOH"].ToString();
                }
                else
                {
                    AutoDTable.Rows[DT_Row]["WOH"] = "0.00";
                }


                //Total OT Hour

                DataTable DT_OT = new DataTable();

                SSQL = " Select Isnull(Sum(Cast(OTHrs as decimal(18,2))),'0.00')[OT_Hr] from OTHours where CCode='" + SessionCcode + "'  ";
                SSQL = SSQL + " And LCode='" + SessionLcode + "' And Status='3' And TokenNo='" + dt.Rows[i]["ExistingCode"].ToString() + "' ";
                SSQL = SSQL + " And CONVERT(datetime,TranDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,TranDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                DT_OT = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_OT.Rows.Count > 0)
                {
                    AutoDTable.Rows[DT_Row]["OTH"] = DT_OT.Rows[0]["OT_Hr"].ToString();
                }
                else
                {
                    AutoDTable.Rows[DT_Row]["OTH"] = "0.00";
                }

                //Total Work Hour

                //Total Extra Hour

                DataTable DT_EW = new DataTable();

                SSQL = " Select isnull(Sum(Cast(Total_hrs as Decimal(18,2))),'0.00')[WH] From OnDuty_Mst A ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3' ";
                SSQL = SSQL + " And A.TokenNo='" + dt.Rows[i]["ExistingCode"].ToString() + "' And WorkType='Extra Hours' ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                DT_EW = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_EW.Rows.Count > 0)
                {
                    AutoDTable.Rows[DT_Row]["WH"] = DT_EW.Rows[0]["WH"].ToString();
                }
                else
                {
                    AutoDTable.Rows[DT_Row]["WH"] = "0.00";
                }



            }

            if (AutoDTable.Rows.Count != 0)
            {
                grid.DataSource = AutoDTable;
                grid.DataBind();
                string attachment = "attachment;filename=Day_Attendance_Between_Dates_" + Convert.ToDateTime(DateTime.Now).ToString("mmss") + ".xls";
                Response.ClearContent();
                Response.AddHeader("content-disposition", attachment);
                Response.ContentType = "application/ms-excel";
                grid.HeaderStyle.Font.Bold = true;
                System.IO.StringWriter stw = new System.IO.StringWriter();
                HtmlTextWriter htextw = new HtmlTextWriter(stw);
                grid.RenderControl(htextw);

                Response.Write("<table><tr Font-Bold='true'><td colspan='13' align='center'><a style=\"font-weight:bold;align='center'\">PREMIER LIMITED</a></td></tr></table>");
                Response.Write("<table><tr Font-Bold='true'><td colspan='13' align='center'><a style=\"font-weight:bold;align='center'\">" + SessionLcode + "</a></td></tr></table>");
                Response.Write("<table><tr Font-Bold='true'><td colspan='13' align='center'><a style=\"font-weight:bold;align='center'\">Day Attendance Between Dates Report on " + FromDate + " To " + ToDate + "</a></td></tr></table>");

                Response.Write(stw.ToString());

                Response.Write("<table><tr></tr><tr></tr><tr></tr></table>");

                Response.Write("<table border='1'>");
                Response.Write("<tr Font-Bold='true'><td>P</td><td>Present</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>HD/RD</td><td>Half Day / RoundOff Day</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>WP</td><td>Weekly off Present Day</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>FS</td><td>First Shift Days</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>SS</td><td>Second Shift Days</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>TS</td><td>Third Shift Days</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>OD</td><td>OnDuty</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>CO</td><td>Compensatory Off</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>CL</td><td>Casual Leave</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>EL</td><td>Earned Leave</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>A</td><td>Absent</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>ESL</td><td>ESI Leave</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>H</td><td>Holiday</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>WO</td><td>Weekly Off</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>PM</td><td>Permission</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>HP</td><td>Holiday Present</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>WOH</td><td>Work On Holiday</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>LOP</td><td>Loss Of Pay</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>OTH</td><td>OverTime Hours</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>PL</td><td>Personal Leave</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>LTA</td><td>LTA Leave</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>ALW</td><td>ALW Leave</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>LOD</td><td>Lay Off Day</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>NW</td><td>No Work</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>WH</td><td>Work Hour(Extra Hours)</td></tr>");
                Response.Write("<tr Font-Bold='true'><td>SU</td><td>Suspension Day</td></tr>");
                Response.Write("</table>");


                Response.End();
                Response.Clear();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('No More Records..');", true);
            }
        }
        catch (Exception ex)
        {
            string dd = MacID;
        }
    }

    private void BetweenDate_Full_Details_Report_Audit()
    {
        try
        {
            string query = "";
            DataTable DT_SH = new DataTable();
            DataTable DT_Comm = new DataTable();
            DataTable DT_LType = new DataTable();
            string[] FromDate_Split;
            string Month_Str = "";
            string Year_Str = "";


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

            string attachment = "attachment;filename=Day_Attendance_Between_Dates_" + Convert.ToDateTime(DateTime.Now).ToString("mmss") + ".xls";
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
            Response.Write("<td colspan='31'>");
            Response.Write("<a style=\"font-weight:bold\">PREMIER LIMITED - " + SessionLcode.ToString() + "</a>");
            Response.Write("</td>");
            Response.Write("</tr>");
            Response.Write("<tr Font-Bold='true' align='center'>");
            Response.Write("<td colspan='31'>");
            Response.Write("<a style=\"font-weight:bold\">Attendance Report From : " + FromDate + " To : " + ToDate + "</a>");
            Response.Write("</td>");
            Response.Write("</tr>");
            Response.Write("<tr Font-Bold='true' align='center'>");
            Response.Write("<td></td>");
            Response.Write("</tr>");
            Response.Write("</table>");

            //header add
            Response.Write("<table style='font-weight:bold;border-style: dotted;'>");
            Response.Write("<tr Font-Bold='true' align='center' style='font-weight:bold;border-style: dotted;background-color: #FFFF99;'>");
            Response.Write("<td style='border-style: dotted;'>S.No</td><td colspan='3'style='border-style: dotted;'>Employee No</td>");
            Response.Write("<td colspan='6'style='border-style: dotted;'>Name</td>");
            //Leave Type Add
            //for (int i = 0; i < DT_LType.Rows.Count; i++)
            //{
            //    Response.Write("<td>" + DT_LType.Rows[i]["ShortName"].ToString() + "</td>");
            //}

            Response.Write("<td>P</td>");
            Response.Write("<td>HD</td>");
            Response.Write("<td>WP</td>");
            Response.Write("<td>FS</td>");
            Response.Write("<td>SS</td>");
            Response.Write("<td>TS</td>");
            Response.Write("<td>OD</td>");
            Response.Write("<td>CO</td>");
            Response.Write("<td>CL</td>");
            Response.Write("<td>EL</td>");
            Response.Write("<td>A</td>");
            Response.Write("<td>ESL</td>");
            Response.Write("<td>H</td>");
            Response.Write("<td>WO</td>");
            Response.Write("<td>PM</td>");
            Response.Write("<td>HP</td>");
            Response.Write("<td>WOH</td>");
            Response.Write("<td>LOP</td>");
            Response.Write("<td>OTH</td>");
            Response.Write("<td>PL</td>");
            Response.Write("<td>LTA</td>");
            Response.Write("<td>ALW</td>");
            Response.Write("<td>LOD</td>");
            Response.Write("<td>NW</td>");
            Response.Write("<td>WH</td>");
            Response.Write("<td>SU</td>");

            //Total Add
            Response.Write("<td>Total</td>");
            Response.Write("</tr>");
            Response.Write("</table>");

            DateTime Date1 = Convert.ToDateTime(FromDate);
            DateTime Date2 = Convert.ToDateTime(ToDate);
            int daycount = (int)((Date2 - Date1).TotalDays);
            int daysAdded = daycount + 1;

            Response.Write("<table style='font-weight:bold;border-style: dotted;'>");
            Response.Write("<tr style='font-weight:bold;border-style: dotted;background-color: #FFFF99;' align='center'>");
            Response.Write("<td></td>");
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
                Response.Write("<td>" + Day_Disp.ToString() + "</td>");
            }
            Response.Write("</tr>");
            Response.Write("</table>");

            SSQL = " Select Distinct B.CatName[Wages],A.ExistingCode,A.FirstName,B.DOJ from LogTime_Days A ";
            SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode and B.LocCode=A.LocCode ";
            SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "'";
            SSQL = SSQL + " And CONVERT(Date, A.Attn_Date,103) >= CONVERT(Date, '" + FromDate + "', 103)";
            SSQL = SSQL + " And CONVERT(Date, A.Attn_Date,103) <= CONVERT(Date, '" + ToDate + "', 103)";

            if (TokenNo != "")
            {
                SSQL = SSQL + " And A.ExistingCode = '" + TokenNo + "'";
            }

            if (WagesType != "-Select-")
            {
                SSQL = SSQL + " And A.Wages = '" + WagesType + "'";
            }

            SSQL = SSQL + " Order by B.CatName,A.ExistingCode Asc";

            DT_SH = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT_SH.Rows.Count != 0)
            {
                Response.Write("<table style='border-style: dotted;'>");

                string OLD_Employee_Wages = "";


                for (int i = 0; i < DT_SH.Rows.Count; i++)
                {
                    //Get Employee Week off
                    string Emp_WH_name = "";
                    string DOJ = "";

                    query = "Select WeekOff,CatName,DOJ from Employee_Mst Where Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    query = query + " And ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";

                    DT_Comm = objdata.RptEmployeeMultipleDetails(query);

                    if (DT_Comm.Rows.Count != 0)
                    {
                        Emp_WH_name = DT_Comm.Rows[0]["WeekOff"].ToString();
                        DOJ = DT_Comm.Rows[0]["DOJ"].ToString();
                    }
                    if (i == 0)
                    {
                        Response.Write("<tr style='font-weight:bold;border-style: dotted;'>");
                        Response.Write("<td colspan='31'>" + DT_SH.Rows[i]["Wages"].ToString() + "</td>");
                        Response.Write("</tr>");
                        OLD_Employee_Wages = DT_SH.Rows[i]["Wages"].ToString();
                    }
                    else
                    {
                        if (OLD_Employee_Wages.ToString().ToUpper() != DT_SH.Rows[i]["Wages"].ToString().ToUpper())
                        {
                            Response.Write("<tr style='font-weight:bold;border-style: dotted;'>");
                            Response.Write("<td colspan='31'>" + DT_SH.Rows[i]["Wages"].ToString() + "</td>");
                            Response.Write("</tr>");
                            OLD_Employee_Wages = DT_SH.Rows[i]["Wages"].ToString();
                        }
                        else
                        {
                            Response.Write("<tr style='font-weight:bold;border-style: dotted;'>");
                            Response.Write("<td colspan='31'></td>");
                            Response.Write("</tr>");
                        }
                    }


                    Response.Write("<tr style='font-weight:bold;border-style: dotted;'>");
                    Response.Write("<td>" + (Convert.ToDecimal(i) + Convert.ToDecimal(1)).ToString() + "</td>");
                    Response.Write("<td colspan='3'>" + DT_SH.Rows[i]["ExistingCode"].ToString() + "</td>");
                    Response.Write("<td colspan='6'>" + DT_SH.Rows[i]["FirstName"].ToString() + "</td>");



                    //Summary Details

                    //Total Present

                    DataTable DT_P = new DataTable();
                    string Top_Summary_Tot_Present = "0";

                    SSQL = " Select isnull(Sum(Convert(Decimal(18,2),Present)),0)[Present] from LogTime_Days_TimeCard ";
                    SSQL = SSQL + " Where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And CONVERT(datetime,AttnDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                    SSQL = SSQL + " And CONVERT(datetime,AttnDate,105) <= CONVERT(datetime,'" + ToDate + "',103)";


                    DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_P.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_P.Rows[0]["Present"].ToString() + "</td>");
                        Top_Summary_Tot_Present = DT_P.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }


                    SSQL = " Select isnull(Sum(Convert(Decimal(18,2),Present)),0)[Present] From LogTime_Days_TimeCard A ";
                    SSQL = SSQL + " Where A.Ccode='" + SessionCcode + "' and A.Lcode='" + SessionLcode + "'  ";
                    SSQL = SSQL + " And A.EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And Convert(Decimal(18,2),Present)<>Convert(Decimal(18,2),'1')  ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_P.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_P.Rows[0]["Present"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //Total Weekoff Present Day


                    Response.Write("<td>0.00</td>");


                    //Total First Shift Days

                    DataTable DT_FS = new DataTable();

                    SSQL = " Select isnull(Sum(Convert(Decimal(18,2),Present)),0)[Present] from LogTime_Days_TimeCard A ";
                    SSQL = SSQL + " Where A.Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And A.EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And A.ShiftName in ('GENERAL','SHIFT1','SHIFT4','No Shift') ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_FS.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_FS.Rows[0]["Present"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //Total Second Shift Days

                    DataTable DT_SS = new DataTable();

                    SSQL = " Select isnull(Sum(Convert(Decimal(18,2),Present)),0)[Present] from LogTime_Days_TimeCard A ";
                    SSQL = SSQL + " Where A.Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And A.EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And A.ShiftName in ('SHIFT2') ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_SS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_SS.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_SS.Rows[0]["Present"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //Total Third Shift Days

                    DataTable DT_TS = new DataTable();

                    SSQL = " Select isnull(Sum(Convert(Decimal(18,2),Present)),0)[Present] from LogTime_Days_TimeCard A ";
                    SSQL = SSQL + " Where A.Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And A.EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And A.ShiftName in ('SHIFT3','SHIFT5') ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_TS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_TS.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_TS.Rows[0]["Present"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }



                    //Total OnDuty----------------------------------------------------------------------------------------------------------

                    DataTable DT_OD = new DataTable();

                    string FD_OD = "0";
                    string HD_OD = "0";

                    Response.Write("<td>" + (Convert.ToDecimal(FD_OD) + Convert.ToDecimal(HD_OD)).ToString() + "</td>");

                    //----------------------------------------------------------------------------------------------------------


                    //All Leave Types

                    DataTable DT_LV1 = new DataTable();

                    //CO Add

                    SSQL = " Select isnull(Count(Convert(Decimal(18,2),Present)),0)[LeaveDays] from LogTime_Days_TimeCard A ";
                    SSQL = SSQL + " Where A.Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And A.EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And A.S1_Status in ('CO') ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_LV1 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV1.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV1.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //CL Add

                    SSQL = " Select isnull(Count(Convert(Decimal(18,2),Present)),0)[LeaveDays] from LogTime_Days_TimeCard A ";
                    SSQL = SSQL + " Where A.Ccode='" + SessionCcode + "' and A.Lcode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And A.EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And A.S1_Status in ('CL') ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_LV1 = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_LV1.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV1.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //EL Add
                    SSQL = " Select isnull(Count(Convert(Decimal(18,2),Present)),0)[LeaveDays] from LogTime_Days_TimeCard A ";
                    SSQL = SSQL + " Where A.Ccode='" + SessionCcode + "' and A.Lcode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And A.EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And A.S1_Status in ('EL') ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_LV1 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV1.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV1.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    DataTable DT_Q_DOJ = new DataTable();

                    string FMDate_DOJ = Convert.ToDateTime(FromDate).ToString("dd/MM/yyyy");

                    SSQL = "Select * from Employee_Mst where Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And DATENAME(MM,DOJ)=DATENAME(MM,Convert(Date,'" + FMDate_DOJ + "',105)) ";
                    SSQL = SSQL + " And YEAR(DOJ)=YEAR(Convert(Date,'" + FMDate_DOJ + "',103)) ";

                    DT_Q_DOJ = objdata.RptEmployeeMultipleDetails(SSQL);

                    DataTable DT_A = new DataTable();
                    DateTime Date1_A = Convert.ToDateTime(FromDate);
                    DateTime Date2_A = Convert.ToDateTime(ToDate);

                    if (DT_Q_DOJ.Rows.Count > 0)
                    {
                        Date1_A = Convert.ToDateTime(DT_Q_DOJ.Rows[0]["DOJ"].ToString());
                    }

                    int daycount_A = (int)((Date2_A - Date1_A).TotalDays);
                    int daysAdded_A = daycount_A + 1;

                    string Final_Total_Days = "0";
                    string Final_Absent_Days = "0";
                    string Total_Leave_And_OD_Days = "0";
                    string Total_Present_Days = Top_Summary_Tot_Present;
                    Final_Total_Days = daysAdded_A.ToString();

                    SSQL = " Select isnull(Count(Convert(Decimal(18,2),Present)),0)[Present] from LogTime_Days_TimeCard ";
                    SSQL = SSQL + " Where Ccode='" + SessionCcode + "' And LCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And Convert(Decimal(18,2),Present)<>Convert(Decimal(18,2),'1') and S1_Status Not in ('WO','H') ";
                    SSQL = SSQL + " and EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And CONVERT(datetime,AttnDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,AttnDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_A = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_A.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_A.Rows[0]["Present"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }


                    //ESL Leave

                    DataTable DT_LV2 = new DataTable();

                    SSQL = " Select 'ESL'[LOP],isnull(Count(Convert(Decimal(18,2),Present)),0)[LeaveDays] from LogTime_Days_TimeCard A ";
                    SSQL = SSQL + " Where A.Ccode='" + SessionCcode + "' and A.Lcode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And A.EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And A.S1_Status in ('ESL') ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_LV2 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV2.Rows.Count > 0)
                    {
                        for (int l = 0; l < DT_LV2.Rows.Count; l++)
                        {
                            if (DT_LV2.Rows[l]["LOP"].ToString() == "ESL")
                            {
                                Response.Write("<td>" + DT_LV2.Rows[l]["LeaveDays"].ToString() + "</td>");
                            }
                            else
                            {
                                Response.Write("<td>0.00</td>");
                            }
                        }
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }


                    //Total Holiday(NFH)

                    DataTable DT_NFH = new DataTable();

                    SSQL = " Select Isnull(Count(*),'0')[NFH] from NFH_Mst A ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                    SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + DOJ + "',103) ";

                    DT_NFH = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_NFH.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_NFH.Rows[0]["NFH"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }


                    //Total Weekly Off

                    DataTable DT_WO = new DataTable();

                    SSQL = " Select isnull(Count(*),0)[WeekOff] from LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + DOJ + "',103) ";

                    DT_WO = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_WO.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_WO.Rows[0]["WeekOff"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //Total Permission

                    DataTable DT_PM = new DataTable();

                    SSQL = " Select Isnull(Sum(Permin),'0.00')[Permission] from MstPermission ";
                    SSQL = SSQL + " Where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "' And Status='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And CONVERT(datetime,FDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,FDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,TDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,TDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_PM = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_PM.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_PM.Rows[0]["Permission"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }


                    //Total Holiday Present

                    Response.Write("<td>0.00</td>");


                    //Total Work on Holdiay

                    Response.Write("<td>0.00</td>");


                    //LOP

                    DataTable DT_LV3 = new DataTable();

                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('LOP')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV3 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV3.Rows.Count > 0)
                    {
                        for (int l = 0; l < DT_LV3.Rows.Count; l++)
                        {
                            if (DT_LV3.Rows[l]["LOP"].ToString() == "LOP")
                            {
                                Response.Write("<td>" + DT_LV3.Rows[l]["LeaveDays"].ToString() + "</td>");
                            }
                            else
                            {
                                Response.Write("<td>0.00</td>");
                            }
                        }
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //Total OT Hour

                    Response.Write("<td>0.00</td>");



                    DataTable DT_LV4 = new DataTable();
                    //PL Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('PL')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV4.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //LTA Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('LTA')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV4.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //ALW Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('ALW')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV4.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //LOD Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('LOD')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV4.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }


                    //NW Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('NW')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV4.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //Total Work Hour

                    DataTable DT_WH = new DataTable();

                    SSQL = " Select isnull(Sum(Cast(Total_hrs as Decimal(18,2))),'0.00')[WH] From OnDuty_Mst A ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and A.Status='3' ";
                    SSQL = SSQL + " And A.TokenNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And WorkType='Extra Hours' ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_WH = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_WH.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_WH.Rows[0]["WH"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //SU Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('SU')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV4.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    Response.Write("<td>" + daysAdded.ToString() + "</td>");
                    Response.Write("</tr>");

                    //Summery Details End


                    SSQL = " Select c,ShiftDay," + Query_header + " From ( ";

                    SSQL = SSQL + " Select 2[c],'S1'[ShiftDay], DATENAME(dd,CONVERT(Date,LD.AttnDate,105))[Day_V], ";
                    SSQL = SSQL + " Case when LD.S1_Status !='' then LD.S1_Status Else '' End [Presents] From LogTime_Days_TimeCard LD ";
                    SSQL = SSQL + " Where LD.Lcode='" + SessionLcode + "' And LD.EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And CONVERT(Date, LD.AttnDate,103) >= CONVERT(Date, '" + FromDate + "', 103)";
                    SSQL = SSQL + " And CONVERT(Date, LD.AttnDate,103) <= CONVERT(Date, '" + ToDate + "', 103)";

                    SSQL = SSQL + " UNION ALL";

                    SSQL = SSQL + " Select 3[c],'IN'[ShiftDay],DATENAME(dd,CONVERT(Date,LD.AttnDate,105))[Day_V],LD.TimeIN[Presents] ";
                    SSQL = SSQL + " From LogTime_Days_TimeCard LD ";
                    SSQL = SSQL + " Where LD.Lcode='" + SessionLcode + "' And LD.EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And CONVERT(Date, LD.AttnDate,103) >= CONVERT(Date, '" + FromDate + "', 103) ";
                    SSQL = SSQL + " And CONVERT(Date, LD.AttnDate,103) <= CONVERT(Date, '" + ToDate + "', 103) ";

                    SSQL = SSQL + " UNION ALL";

                    SSQL = SSQL + " Select 5[c],'S2'[ShiftDay],DATENAME(dd,CONVERT(Date,LD.AttnDate,105))[Day_V], ";
                    SSQL = SSQL + " Case when LD.S2_Status !='' then LD.S2_Status Else '' end [Presents] From LogTime_Days_TimeCard LD ";
                    SSQL = SSQL + " Where LD.Lcode='" + SessionLcode + "' And LD.EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And CONVERT(Date, LD.AttnDate,103) >= CONVERT(Date, '" + FromDate + "', 103)";
                    SSQL = SSQL + " And CONVERT(Date, LD.AttnDate,103) <= CONVERT(Date, '" + ToDate + "', 103)";

                    SSQL = SSQL + " UNION ALL";

                    SSQL = SSQL + " Select 7[c],'OUT'[ShiftDay],DATENAME(dd,CONVERT(Date,LD.AttnDate,105))[Day_V],LD.Timeout[Presents] ";
                    SSQL = SSQL + " From LogTime_Days_TimeCard LD ";
                    SSQL = SSQL + " Where LD.Lcode='" + SessionLcode + "' And LD.EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And CONVERT(Date,LD.AttnDate,103) >= CONVERT(Date,'" + FromDate + "', 103)";
                    SSQL = SSQL + " And CONVERT(Date,LD.AttnDate,103) <= CONVERT(Date,'" + ToDate + "', 103)";


                    SSQL = SSQL + " ) as CV Pivot(max(Presents) for Day_V in (" + Query_Pivot + ")) as AvgIncomePerDay order by c asc";

                    DT_Comm = objdata.RptEmployeeMultipleDetails(SSQL);

                    for (int k = 0; k < DT_Comm.Rows.Count; k++)
                    {
                        Response.Write("<tr style='border-style: dotted;'>");
                        Response.Write("<td align='center'>" + DT_Comm.Rows[k]["ShiftDay"].ToString() + "</td>");
                        for (int L = 1; L <= daysAdded; L++)
                        {
                            //Date_Value_Str = Convert.ToDateTime(FromDate).AddDays(L - 1).ToShortDateString();
                            //string Attn_Date_Day = DateTime.Parse(Date_Value_Str).DayOfWeek.ToString();
                            //if ((Emp_WH_name).ToUpper() == (Attn_Date_Day).ToUpper())
                            //{
                            //    Response.Write("<td>WO</td>");
                            //}
                            //else
                            //{

                            //}
                            string Display_Value = "";
                            if (DT_Comm.Rows[k]["ShiftDay"].ToString() == "IN" || DT_Comm.Rows[k]["ShiftDay"].ToString() == "Out")
                            {
                                if (DT_Comm.Rows[k][L.ToString()].ToString() != "")
                                {
                                    DateTime timeValue = Convert.ToDateTime(DT_Comm.Rows[k][L.ToString()].ToString());
                                    Display_Value = timeValue.ToString("hh:mm tt").ToString();
                                }
                                else
                                {
                                    Display_Value = "";
                                }

                            }
                            else
                            {
                                Display_Value = DT_Comm.Rows[k][L.ToString()].ToString();
                            }
                            //Response.Write("<td>" + DT_Comm.Rows[k][L.ToString()].ToString() + "</td>");
                            Response.Write("<td align='center'>" + Display_Value + "</td>");
                        }
                        Response.Write("</tr>");
                    }
                }

                Response.Write("</table>");


                //Report Summary Add
                Response.Write("<table style=\"font-weight:bold\">");
                Response.Write("<tr><td></td></tr>");
                Response.Write("<tr><td></td></tr>");
                Response.Write("</table>");

                Response.Write("<table style=\"font-weight:bold\">");
                Response.Write("<tr><td colspan='32'>Attendance List From : " + FromDate + " To : " + ToDate + ") - Summary Report</td></tr>");
                Response.Write("<tr><td colspan='32'></td></tr>");
                Response.Write("</table>");

                query = "Select Distinct B.CatName[Wages],A.ExistingCode,A.FirstName,B.SubSection_Name,B.DOJ from LogTime_Days A";
                query = query + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode";
                query = query + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "'";
                query = query + " And B.CompCode='" + SessionCcode + "' And B.LocCode='" + SessionLcode + "'";
                query = query + " And CONVERT(Date, A.Attn_Date,103) >= CONVERT(Date, '" + FromDate + "', 103)";
                query = query + " And CONVERT(Date, A.Attn_Date,103) <= CONVERT(Date, '" + ToDate + "', 103)";

                if (TokenNo != "")
                {
                    query = query + " And A.ExistingCode = '" + TokenNo + "' And B.ExistingCode = '" + TokenNo + "'";
                }
                if (WagesType != "-Select-")
                {
                    query = query + " And A.Wages = '" + WagesType + "' And B.Wages = '" + WagesType + "'";
                }
                query = query + " Order by B.CatName,A.ExistingCode Asc";

                DT_SH = objdata.RptEmployeeMultipleDetails(query);

                Response.Write("<table style='border-style: dotted;'>");
                //heading Fixed
                Response.Write("<tr style='font-weight:bold;border-style: dotted;background-color: #FFFF99;'>");
                Response.Write("<td>S.No</td>");
                //Response.Write("<td>Category</td>");
                //Response.Write("<td>Sub Category</td>");
                Response.Write("<td colspan='3'>Employee No</td>");
                Response.Write("<td colspan='6'>Name</td>");
                Response.Write("<td>P</td>");
                Response.Write("<td>HD</td>");
                Response.Write("<td>WP</td>");
                Response.Write("<td>FS</td>");
                Response.Write("<td>SS</td>");
                Response.Write("<td>TS</td>");
                Response.Write("<td>OD</td>");
                Response.Write("<td>CO</td>");
                Response.Write("<td>CL</td>");
                Response.Write("<td>EL</td>");
                Response.Write("<td>A</td>");
                Response.Write("<td>ESL</td>");
                Response.Write("<td>H</td>");
                Response.Write("<td>WO</td>");
                Response.Write("<td>PM</td>");
                Response.Write("<td>HP</td>");
                Response.Write("<td>WOH</td>");
                Response.Write("<td>LOP</td>");
                Response.Write("<td>OTH</td>");
                Response.Write("<td>PL</td>");
                Response.Write("<td>LTA</td>");
                Response.Write("<td>ALW</td>");
                Response.Write("<td>LOD</td>");
                Response.Write("<td>NW</td>");
                Response.Write("<td>WH</td>");
                Response.Write("<td>SU</td>");
                Response.Write("<td>Total</td>");
                Response.Write("</tr>");

                for (int i = 0; i < DT_SH.Rows.Count; i++)
                {
                    string DOJ = DT_SH.Rows[i]["DOJ"].ToString();

                    Response.Write("<tr style='border-style: dotted;'>");
                    Response.Write("<td>" + (Convert.ToDecimal(i) + Convert.ToDecimal(1)).ToString() + "</td>");
                    Response.Write("<td colspan='3'>" + DT_SH.Rows[i]["ExistingCode"].ToString() + "</td>");
                    Response.Write("<td colspan='6'>" + DT_SH.Rows[i]["FirstName"].ToString() + "</td>");



                    //Summary Details

                    //Total Present
                    string Fotter_Summary_Tot_Present = "0";
                    DataTable DT_P = new DataTable();

                    SSQL = " Select isnull(Sum(Convert(Decimal(18,2),Present)),0)[Present] from LogTime_Days_TimeCard ";
                    SSQL = SSQL + " Where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And CONVERT(datetime,AttnDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                    SSQL = SSQL + " And CONVERT(datetime,AttnDate,105) <= CONVERT(datetime,'" + ToDate + "',103)";


                    DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_P.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_P.Rows[0]["Present"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }


                    SSQL = " Select isnull(Sum(Convert(Decimal(18,2),Present)),0)[Present] From LogTime_Days_TimeCard A ";
                    SSQL = SSQL + " Where A.Ccode='" + SessionCcode + "' and A.Lcode='" + SessionLcode + "'  ";
                    SSQL = SSQL + " And A.EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And Convert(Decimal(18,2),Present)<>Convert(Decimal(18,2),'1')  ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_P.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_P.Rows[0]["Present"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //Total Weekoff Present Day


                    Response.Write("<td>0.00</td>");


                    //Total First Shift Days

                    DataTable DT_FS = new DataTable();

                    SSQL = " Select isnull(Sum(Convert(Decimal(18,2),Present)),0)[Present] from LogTime_Days_TimeCard A ";
                    SSQL = SSQL + " Where A.Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And A.EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And A.ShiftName in ('GENERAL','SHIFT1','SHIFT4','No Shift') ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_FS.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_FS.Rows[0]["Present"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //Total Second Shift Days

                    DataTable DT_SS = new DataTable();

                    SSQL = " Select isnull(Sum(Convert(Decimal(18,2),Present)),0)[Present] from LogTime_Days_TimeCard A ";
                    SSQL = SSQL + " Where A.Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And A.EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And A.ShiftName in ('SHIFT2') ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_SS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_SS.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_SS.Rows[0]["Present"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //Total Third Shift Days

                    DataTable DT_TS = new DataTable();

                    SSQL = " Select isnull(Sum(Convert(Decimal(18,2),Present)),0)[Present] from LogTime_Days_TimeCard A ";
                    SSQL = SSQL + " Where A.Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And A.EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And A.ShiftName in ('SHIFT3','SHIFT5') ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_TS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_TS.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_TS.Rows[0]["Present"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }


                    //Total OnDuty----------------------------------------------------------------------------------------------------------

                    DataTable DT_OD = new DataTable();

                    string FD_OD = "0";
                    string HD_OD = "0";


                    Response.Write("<td>" + (Convert.ToDecimal(FD_OD) + Convert.ToDecimal(HD_OD)).ToString() + "</td>");

                    //----------------------------------------------------------------------------------------------------------


                    //All Leave Types

                    DataTable DT_LV1 = new DataTable();
                    //CO Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP='CO'";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV1 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV1.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV1.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }


                    //CL Add                    
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP='CL'";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV1 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV1.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV1.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //EL Add   

                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP='EL'";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV1 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV1.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV1.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    DataTable DT_Q_DOJ = new DataTable();

                    string FMDate_DOJ = Convert.ToDateTime(FromDate).ToString("dd/MM/yyyy");

                    SSQL = "Select * from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And DATENAME(MM,DOJ)=DATENAME(MM,Convert(Date,'" + FMDate_DOJ + "',105)) And YEAR(DOJ)=YEAR('" + FMDate_DOJ + "')";

                    DT_Q_DOJ = objdata.RptEmployeeMultipleDetails(SSQL);

                    DataTable DT_A = new DataTable();
                    DateTime Date1_A = Convert.ToDateTime(FromDate);
                    DateTime Date2_A = Convert.ToDateTime(ToDate);
                     
                    if (DT_Q_DOJ.Rows.Count > 0)
                    {
                        Date1_A = Convert.ToDateTime(DT_Q_DOJ.Rows[0]["DOJ"].ToString());
                    }

                    int daycount_A = (int)((Date2_A - Date1_A).TotalDays);
                    int daysAdded_A = daycount_A + 1;

                    string Final_Total_Days = "0";
                    string Final_Absent_Days = "0";

                    string Total_Present_Days = Fotter_Summary_Tot_Present;
                    Final_Total_Days = daysAdded_A.ToString();

                    SSQL = " Select isnull(Count(Convert(Decimal(18,2),Present)),0)[Present] from LogTime_Days_TimeCard ";
                    SSQL = SSQL + " Where Ccode='" + SessionCcode + "' And LCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And Convert(Decimal(18,2),Present)<>Convert(Decimal(18,2),'1') and S1_Status Not in ('WO','H') ";
                    SSQL = SSQL + " and EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And CONVERT(datetime,AttnDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,AttnDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_A = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_A.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_A.Rows[0]["Present"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }


                    //ESL Leave

                    DataTable DT_LV2 = new DataTable();

                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('ESL')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV2 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV2.Rows.Count > 0)
                    {
                        for (int l = 0; l < DT_LV2.Rows.Count; l++)
                        {
                            if (DT_LV2.Rows[l]["LOP"].ToString() == "ESL")
                            {
                                Response.Write("<td>" + DT_LV2.Rows[l]["LeaveDays"].ToString() + "</td>");
                            }
                            else
                            {
                                Response.Write("<td>0.00</td>");
                            }
                        }
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }


                    //Total Holiday(NFH)

                    DataTable DT_NFH = new DataTable();

                    SSQL = " Select Isnull(Count(*),'0')[NFH] from NFH_Mst A ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                    SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + DOJ + "',103)";

                    DT_NFH = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_NFH.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_NFH.Rows[0]["NFH"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }


                    //Total Weekly Off

                    DataTable DT_WO = new DataTable();

                    SSQL = " Select isnull(Count(*),0)[WeekOff] from LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + DOJ + "',103) ";

                    DT_WO = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_WO.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_WO.Rows[0]["WeekOff"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //Total Permission

                    DataTable DT_PM = new DataTable();

                    SSQL = " Select Isnull(Sum(Permin),'0.00')[Permission] from MstPermission ";
                    SSQL = SSQL + " Where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "'  And Status='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And CONVERT(datetime,FDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,FDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,TDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,TDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_PM = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_PM.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_PM.Rows[0]["Permission"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }


                    //Total Holiday Present

                    Response.Write("<td>0.00</td>");


                    //Total Work on Holdiay

                    Response.Write("<td>0.00</td>");

                    //LOP

                    DataTable DT_LV3 = new DataTable();

                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('LOP')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV3 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV3.Rows.Count > 0)
                    {
                        for (int l = 0; l < DT_LV3.Rows.Count; l++)
                        {
                            if (DT_LV3.Rows[l]["LOP"].ToString() == "LOP")
                            {
                                Response.Write("<td>" + DT_LV3.Rows[l]["LeaveDays"].ToString() + "</td>");
                            }
                            else
                            {
                                Response.Write("<td>0.00</td>");
                            }
                        }
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //Total OT Hour

                    Response.Write("<td>0.00</td>");


                    DataTable DT_LV4 = new DataTable();
                    //PL Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('PL')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV4.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //LTA Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('LTA')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV4.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //ALW Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('ALW')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV4.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }


                    //LOD Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('LOD')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV4.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //NW Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('NW')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV4.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //Total Work Hour

                    DataTable DT_WH = new DataTable();

                    SSQL = " Select isnull(Sum(Cast(Total_hrs as Decimal(18,2))),'0.00')[WH] From OnDuty_Mst A ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and A.Status='3' ";
                    SSQL = SSQL + " And A.TokenNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And WorkType='Extra Hours' ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_WH = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_WH.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_WH.Rows[0]["WH"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //SU Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('SU')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV4.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    Response.Write("<td>" + daysAdded.ToString() + "</td>");


                    Response.Write("</tr>");
                }
                //Leave Type Total Query

                Response.Write("</table>");
            }

            Response.End();
            Response.Clear();
        }
        catch (Exception ex)
        {
            txtReport_Err.Text = ex.Message.ToString();
        }

    }

    private void BetweenDate_Full_Details_Report_Audit_PM_Unit()
    {
        try
        {
            string query = "";
            DataTable DT_SH = new DataTable();
            DataTable DT_Comm = new DataTable();
            DataTable DT_LType = new DataTable();
            string[] FromDate_Split;
            string Month_Str = "";
            string Year_Str = "";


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

            string attachment = "attachment;filename=Day_Attendance_Between_Dates_" + Convert.ToDateTime(DateTime.Now).ToString("mmss") + ".xls";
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
            Response.Write("<td colspan='31'>");
            Response.Write("<a style=\"font-weight:bold\">PREMIER LIMITED - " + SessionLcode.ToString() + "</a>");
            Response.Write("</td>");
            Response.Write("</tr>");
            Response.Write("<tr Font-Bold='true' align='center'>");
            Response.Write("<td colspan='31'>");
            Response.Write("<a style=\"font-weight:bold\">Attendance Report From : " + FromDate + " To : " + ToDate + "</a>");
            Response.Write("</td>");
            Response.Write("</tr>");
            Response.Write("<tr Font-Bold='true' align='center'>");
            Response.Write("<td></td>");
            Response.Write("</tr>");
            Response.Write("</table>");

            //header add
            Response.Write("<table style='font-weight:bold;border-style: dotted;'>");
            Response.Write("<tr Font-Bold='true' align='center' style='font-weight:bold;border-style: dotted;background-color: #FFFF99;'>");
            Response.Write("<td style='border-style: dotted;'>S.No</td><td colspan='3'style='border-style: dotted;'>Employee No</td>");
            Response.Write("<td colspan='6'style='border-style: dotted;'>Name</td>");
            //Leave Type Add
            //for (int i = 0; i < DT_LType.Rows.Count; i++)
            //{
            //    Response.Write("<td>" + DT_LType.Rows[i]["ShortName"].ToString() + "</td>");
            //}


            Response.Write("</tr>");
            Response.Write("</table>");

            DateTime Date1 = Convert.ToDateTime(FromDate);
            DateTime Date2 = Convert.ToDateTime(ToDate);
            int daycount = (int)((Date2 - Date1).TotalDays);
            int daysAdded = daycount + 1;

            Response.Write("<table style='font-weight:bold;border-style: dotted;'>");
            Response.Write("<tr style='font-weight:bold;border-style: dotted;background-color: #FFFF99;' align='center'>");
            Response.Write("<td></td>");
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
                Response.Write("<td>" + Day_Disp.ToString() + "</td>");
            }
            Response.Write("</tr>");
            Response.Write("</table>");

            SSQL = " Select Distinct B.CatName[Wages],A.ExistingCode,A.FirstName,B.DOJ from LogTime_Days A ";
            SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode and B.LocCode=A.LocCode ";
            SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "'";
            SSQL = SSQL + " And CONVERT(Date, A.Attn_Date,103) >= CONVERT(Date, '" + FromDate + "', 103)";
            SSQL = SSQL + " And CONVERT(Date, A.Attn_Date,103) <= CONVERT(Date, '" + ToDate + "', 103)";

            if (TokenNo != "")
            {
                SSQL = SSQL + " And A.ExistingCode = '" + TokenNo + "'";
            }

            if (WagesType != "-Select-")
            {
                SSQL = SSQL + " And A.Wages = '" + WagesType + "'";
            }

            SSQL = SSQL + " Order by B.CatName,A.ExistingCode Asc";

            DT_SH = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT_SH.Rows.Count != 0)
            {
                Response.Write("<table style='border-style: dotted;'>");

                string OLD_Employee_Wages = "";


                for (int i = 0; i < DT_SH.Rows.Count; i++)
                {
                    //Get Employee Week off
                    string Emp_WH_name = "";
                    string DOJ = "";

                    query = "Select WeekOff,CatName,DOJ from Employee_Mst Where Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    query = query + " And ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";

                    DT_Comm = objdata.RptEmployeeMultipleDetails(query);

                    if (DT_Comm.Rows.Count != 0)
                    {
                        Emp_WH_name = DT_Comm.Rows[0]["WeekOff"].ToString();
                        DOJ = DT_Comm.Rows[0]["DOJ"].ToString();
                    }
                    if (i == 0)
                    {
                        Response.Write("<tr style='font-weight:bold;border-style: dotted;'>");
                        Response.Write("<td colspan='31'>" + DT_SH.Rows[i]["Wages"].ToString() + "</td>");
                        Response.Write("</tr>");
                        OLD_Employee_Wages = DT_SH.Rows[i]["Wages"].ToString();
                    }
                    else
                    {
                        if (OLD_Employee_Wages.ToString().ToUpper() != DT_SH.Rows[i]["Wages"].ToString().ToUpper())
                        {
                            Response.Write("<tr style='font-weight:bold;border-style: dotted;'>");
                            Response.Write("<td colspan='31'>" + DT_SH.Rows[i]["Wages"].ToString() + "</td>");
                            Response.Write("</tr>");
                            OLD_Employee_Wages = DT_SH.Rows[i]["Wages"].ToString();
                        }
                        else
                        {
                            Response.Write("<tr style='font-weight:bold;border-style: dotted;'>");
                            Response.Write("<td colspan='31'></td>");
                            Response.Write("</tr>");
                        }
                    }


                    Response.Write("<tr style='font-weight:bold;border-style: dotted;'>");
                    Response.Write("<td>" + (Convert.ToDecimal(i) + Convert.ToDecimal(1)).ToString() + "</td>");
                    Response.Write("<td colspan='3'>" + DT_SH.Rows[i]["ExistingCode"].ToString() + "</td>");
                    Response.Write("<td colspan='6'>" + DT_SH.Rows[i]["FirstName"].ToString() + "</td>");



                    //Summary Details

                    //Total Present

                    DataTable DT_P = new DataTable();
                    string Top_Summary_Tot_Present = "0";

                    SSQL = " Select isnull(Sum(Convert(Decimal(18,2),Present)),0)[Present] from LogTime_Days_TimeCard ";
                    SSQL = SSQL + " Where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And CONVERT(datetime,AttnDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                    SSQL = SSQL + " And CONVERT(datetime,AttnDate,105) <= CONVERT(datetime,'" + ToDate + "',103)";


                    DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_P.Rows.Count > 0)
                    {
                        //Response.Write("<td>" + DT_P.Rows[0]["Present"].ToString() + "</td>");
                        Top_Summary_Tot_Present = DT_P.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        //Response.Write("<td>0.00</td>");
                    }


                    SSQL = " Select isnull(Sum(Convert(Decimal(18,2),Present)),0)[Present] From LogTime_Days_TimeCard A ";
                    SSQL = SSQL + " Where A.Ccode='" + SessionCcode + "' and A.Lcode='" + SessionLcode + "'  ";
                    SSQL = SSQL + " And A.EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And Convert(Decimal(18,2),Present)<>Convert(Decimal(18,2),'1')  ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_P.Rows.Count > 0)
                    {
                        //Response.Write("<td>" + DT_P.Rows[0]["Present"].ToString() + "</td>");
                    }
                    else
                    {
                        //Response.Write("<td>0.00</td>");
                    }

                    //Total Weekoff Present Day


                    //Response.Write("<td>0.00</td>");


                    //Total First Shift Days

                    DataTable DT_FS = new DataTable();

                    SSQL = " Select isnull(Sum(Convert(Decimal(18,2),Present)),0)[Present] from LogTime_Days_TimeCard A ";
                    SSQL = SSQL + " Where A.Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And A.EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And A.ShiftName in ('GENERAL','SHIFT1','SHIFT4','No Shift') ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_FS.Rows.Count > 0)
                    {
                        //Response.Write("<td>" + DT_FS.Rows[0]["Present"].ToString() + "</td>");
                    }
                    else
                    {
                        //Response.Write("<td>0.00</td>");
                    }

                    //Total Second Shift Days

                    DataTable DT_SS = new DataTable();

                    SSQL = " Select isnull(Sum(Convert(Decimal(18,2),Present)),0)[Present] from LogTime_Days_TimeCard A ";
                    SSQL = SSQL + " Where A.Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And A.EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And A.ShiftName in ('SHIFT2') ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_SS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_SS.Rows.Count > 0)
                    {
                        //Response.Write("<td>" + DT_SS.Rows[0]["Present"].ToString() + "</td>");
                    }
                    else
                    {
                        //Response.Write("<td>0.00</td>");
                    }

                    //Total Third Shift Days

                    DataTable DT_TS = new DataTable();

                    SSQL = " Select isnull(Sum(Convert(Decimal(18,2),Present)),0)[Present] from LogTime_Days_TimeCard A ";
                    SSQL = SSQL + " Where A.Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And A.EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And A.ShiftName in ('SHIFT3','SHIFT5') ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_TS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_TS.Rows.Count > 0)
                    {
                        //Response.Write("<td>" + DT_TS.Rows[0]["Present"].ToString() + "</td>");
                    }
                    else
                    {
                        //Response.Write("<td>0.00</td>");
                    }



                    //Total OnDuty----------------------------------------------------------------------------------------------------------

                    DataTable DT_OD = new DataTable();

                    string FD_OD = "0";
                    string HD_OD = "0";

                    //Response.Write("<td>" + (Convert.ToDecimal(FD_OD) + Convert.ToDecimal(HD_OD)).ToString() + "</td>");

                    //----------------------------------------------------------------------------------------------------------


                    //All Leave Types

                    DataTable DT_LV1 = new DataTable();

                    //CO Add

                    SSQL = " Select isnull(Count(Convert(Decimal(18,2),Present)),0)[LeaveDays] from LogTime_Days_TimeCard A ";
                    SSQL = SSQL + " Where A.Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And A.EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And A.S1_Status in ('CO') ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_LV1 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV1.Rows.Count > 0)
                    {
                        //Response.Write("<td>" + DT_LV1.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        //Response.Write("<td>0.00</td>");
                    }

                    //CL Add

                    SSQL = " Select isnull(Count(Convert(Decimal(18,2),Present)),0)[LeaveDays] from LogTime_Days_TimeCard A ";
                    SSQL = SSQL + " Where A.Ccode='" + SessionCcode + "' and A.Lcode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And A.EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And A.S1_Status in ('CL') ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_LV1 = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_LV1.Rows.Count > 0)
                    {
                        //Response.Write("<td>" + DT_LV1.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        //Response.Write("<td>0.00</td>");
                    }

                    //EL Add
                    SSQL = " Select isnull(Count(Convert(Decimal(18,2),Present)),0)[LeaveDays] from LogTime_Days_TimeCard A ";
                    SSQL = SSQL + " Where A.Ccode='" + SessionCcode + "' and A.Lcode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And A.EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And A.S1_Status in ('EL') ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_LV1 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV1.Rows.Count > 0)
                    {
                        //Response.Write("<td>" + DT_LV1.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        //Response.Write("<td>0.00</td>");
                    }

                    DataTable DT_Q_DOJ = new DataTable();

                    string FMDate_DOJ = Convert.ToDateTime(FromDate).ToString("dd/MM/yyyy");

                    SSQL = "Select * from Employee_Mst where Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And DATENAME(MM,DOJ)=DATENAME(MM,Convert(Date,'" + FMDate_DOJ + "',105)) ";
                    SSQL = SSQL + " And YEAR(DOJ)=YEAR(Convert(Date,'" + FMDate_DOJ + "',103)) ";

                    DT_Q_DOJ = objdata.RptEmployeeMultipleDetails(SSQL);

                    DataTable DT_A = new DataTable();
                    DateTime Date1_A = Convert.ToDateTime(FromDate);
                    DateTime Date2_A = Convert.ToDateTime(ToDate);

                    if (DT_Q_DOJ.Rows.Count > 0)
                    {
                        Date1_A = Convert.ToDateTime(DT_Q_DOJ.Rows[0]["DOJ"].ToString());
                    }

                    int daycount_A = (int)((Date2_A - Date1_A).TotalDays);
                    int daysAdded_A = daycount_A + 1;

                    string Final_Total_Days = "0";
                    string Final_Absent_Days = "0";
                    string Total_Leave_And_OD_Days = "0";
                    string Total_Present_Days = Top_Summary_Tot_Present;
                    Final_Total_Days = daysAdded_A.ToString();

                    SSQL = " Select isnull(Count(Convert(Decimal(18,2),Present)),0)[Present] from LogTime_Days_TimeCard ";
                    SSQL = SSQL + " Where Ccode='" + SessionCcode + "' And LCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And Convert(Decimal(18,2),Present)<>Convert(Decimal(18,2),'1') and S1_Status Not in ('WO','H') ";
                    SSQL = SSQL + " and EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And CONVERT(datetime,AttnDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,AttnDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_A = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_A.Rows.Count > 0)
                    {
                        //Response.Write("<td>" + DT_A.Rows[0]["Present"].ToString() + "</td>");
                    }
                    else
                    {
                        //Response.Write("<td>0.00</td>");
                    }


                    //ESL Leave

                    DataTable DT_LV2 = new DataTable();

                    SSQL = " Select 'ESL'[LOP],isnull(Count(Convert(Decimal(18,2),Present)),0)[LeaveDays] from LogTime_Days_TimeCard A ";
                    SSQL = SSQL + " Where A.Ccode='" + SessionCcode + "' and A.Lcode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And A.EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And A.S1_Status in ('ESL') ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_LV2 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV2.Rows.Count > 0)
                    {
                        for (int l = 0; l < DT_LV2.Rows.Count; l++)
                        {
                            if (DT_LV2.Rows[l]["LOP"].ToString() == "ESL")
                            {
                                // Response.Write("<td>" + DT_LV2.Rows[l]["LeaveDays"].ToString() + "</td>");
                            }
                            else
                            {
                                //Response.Write("<td>0.00</td>");
                            }
                        }
                    }
                    else
                    {
                        //Response.Write("<td>0.00</td>");
                    }


                    //Total Holiday(NFH)

                    DataTable DT_NFH = new DataTable();

                    SSQL = " Select Isnull(Count(*),'0')[NFH] from NFH_Mst A ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                    SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + DOJ + "',103) ";

                    DT_NFH = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_NFH.Rows.Count > 0)
                    {
                        //Response.Write("<td>" + DT_NFH.Rows[0]["NFH"].ToString() + "</td>");
                    }
                    else
                    {
                        //Response.Write("<td>0.00</td>");
                    }


                    //Total Weekly Off

                    DataTable DT_WO = new DataTable();

                    SSQL = " Select isnull(Count(*),0)[WeekOff] from LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + DOJ + "',103) ";

                    DT_WO = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_WO.Rows.Count > 0)
                    {
                        //Response.Write("<td>" + DT_WO.Rows[0]["WeekOff"].ToString() + "</td>");
                    }
                    else
                    {
                        //Response.Write("<td>0.00</td>");
                    }

                    //Total Permission

                    DataTable DT_PM = new DataTable();

                    SSQL = " Select Isnull(Sum(Permin),'0.00')[Permission] from MstPermission ";
                    SSQL = SSQL + " Where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "' And Status='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And CONVERT(datetime,FDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,FDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,TDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,TDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_PM = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_PM.Rows.Count > 0)
                    {
                        //Response.Write("<td>" + DT_PM.Rows[0]["Permission"].ToString() + "</td>");
                    }
                    else
                    {
                        //Response.Write("<td>0.00</td>");
                    }


                    //Total Holiday Present

                    //Response.Write("<td>0.00</td>");


                    //Total Work on Holdiay

                    //Response.Write("<td>0.00</td>");


                    //LOP

                    DataTable DT_LV3 = new DataTable();

                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('LOP')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV3 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV3.Rows.Count > 0)
                    {
                        for (int l = 0; l < DT_LV3.Rows.Count; l++)
                        {
                            if (DT_LV3.Rows[l]["LOP"].ToString() == "LOP")
                            {
                                //Response.Write("<td>" + DT_LV3.Rows[l]["LeaveDays"].ToString() + "</td>");
                            }
                            else
                            {
                                //Response.Write("<td>0.00</td>");
                            }
                        }
                    }
                    else
                    {
                        //Response.Write("<td>0.00</td>");
                    }

                    //Total OT Hour

                    //Response.Write("<td>0.00</td>");



                    DataTable DT_LV4 = new DataTable();
                    //PL Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('PL')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV4.Rows.Count > 0)
                    {
                        //Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        //Response.Write("<td>0.00</td>");
                    }

                    //LTA Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('LTA')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV4.Rows.Count > 0)
                    {
                        //Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        //Response.Write("<td>0.00</td>");
                    }

                    //ALW Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('ALW')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV4.Rows.Count > 0)
                    {
                        //Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        //Response.Write("<td>0.00</td>");
                    }

                    //LOD Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('LOD')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV4.Rows.Count > 0)
                    {
                        //Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        //Response.Write("<td>0.00</td>");
                    }


                    //NW Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('NW')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV4.Rows.Count > 0)
                    {
                        //Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        //Response.Write("<td>0.00</td>");
                    }

                    //Total Work Hour

                    DataTable DT_WH = new DataTable();

                    SSQL = " Select isnull(Sum(Cast(Total_hrs as Decimal(18,2))),'0.00')[WH] From OnDuty_Mst A ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and A.Status='3' ";
                    SSQL = SSQL + " And A.TokenNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And WorkType='Extra Hours' ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_WH = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_WH.Rows.Count > 0)
                    {
                        //Response.Write("<td>" + DT_WH.Rows[0]["WH"].ToString() + "</td>");
                    }
                    else
                    {
                        //Response.Write("<td>0.00</td>");
                    }

                    //SU Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('SU')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV4.Rows.Count > 0)
                    {
                        //Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        //Response.Write("<td>0.00</td>");
                    }

                    //Response.Write("<td>" + daysAdded.ToString() + "</td>");
                    Response.Write("</tr>");

                    //Summery Details End


                    SSQL = " Select c,ShiftDay," + Query_header + " From ( ";

                    SSQL = SSQL + " Select 2[c],'S1'[ShiftDay], DATENAME(dd,CONVERT(Date,LD.AttnDate,105))[Day_V], ";
                    SSQL = SSQL + " Case when LD.S1_Status !='' then LD.S1_Status Else '' End [Presents] From LogTime_Days_TimeCard LD ";
                    SSQL = SSQL + " Where LD.Lcode='" + SessionLcode + "' And LD.EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And CONVERT(Date, LD.AttnDate,103) >= CONVERT(Date, '" + FromDate + "', 103)";
                    SSQL = SSQL + " And CONVERT(Date, LD.AttnDate,103) <= CONVERT(Date, '" + ToDate + "', 103)";

                    SSQL = SSQL + " UNION ALL";

                    SSQL = SSQL + " Select 3[c],'IN'[ShiftDay],DATENAME(dd,CONVERT(Date,LD.AttnDate,105))[Day_V],LD.TimeIN[Presents] ";
                    SSQL = SSQL + " From LogTime_Days_TimeCard LD ";
                    SSQL = SSQL + " Where LD.Lcode='" + SessionLcode + "' And LD.EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And CONVERT(Date, LD.AttnDate,103) >= CONVERT(Date, '" + FromDate + "', 103) ";
                    SSQL = SSQL + " And CONVERT(Date, LD.AttnDate,103) <= CONVERT(Date, '" + ToDate + "', 103) ";

                    SSQL = SSQL + " UNION ALL";

                    SSQL = SSQL + " Select 5[c],'S2'[ShiftDay],DATENAME(dd,CONVERT(Date,LD.AttnDate,105))[Day_V], ";
                    SSQL = SSQL + " Case when LD.S2_Status !='' then LD.S2_Status Else '' end [Presents] From LogTime_Days_TimeCard LD ";
                    SSQL = SSQL + " Where LD.Lcode='" + SessionLcode + "' And LD.EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And CONVERT(Date, LD.AttnDate,103) >= CONVERT(Date, '" + FromDate + "', 103)";
                    SSQL = SSQL + " And CONVERT(Date, LD.AttnDate,103) <= CONVERT(Date, '" + ToDate + "', 103)";

                    SSQL = SSQL + " UNION ALL";

                    SSQL = SSQL + " Select 7[c],'OUT'[ShiftDay],DATENAME(dd,CONVERT(Date,LD.AttnDate,105))[Day_V],LD.Timeout[Presents] ";
                    SSQL = SSQL + " From LogTime_Days_TimeCard LD ";
                    SSQL = SSQL + " Where LD.Lcode='" + SessionLcode + "' And LD.EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And CONVERT(Date,LD.AttnDate,103) >= CONVERT(Date,'" + FromDate + "', 103)";
                    SSQL = SSQL + " And CONVERT(Date,LD.AttnDate,103) <= CONVERT(Date,'" + ToDate + "', 103)";


                    SSQL = SSQL + " ) as CV Pivot(max(Presents) for Day_V in (" + Query_Pivot + ")) as AvgIncomePerDay order by c asc";

                    DT_Comm = objdata.RptEmployeeMultipleDetails(SSQL);

                    for (int k = 0; k < DT_Comm.Rows.Count; k++)
                    {
                        Response.Write("<tr style='border-style: dotted;'>");
                        Response.Write("<td align='center'>" + DT_Comm.Rows[k]["ShiftDay"].ToString() + "</td>");
                        for (int L = 1; L <= daysAdded; L++)
                        {
                            //Date_Value_Str = Convert.ToDateTime(FromDate).AddDays(L - 1).ToShortDateString();
                            //string Attn_Date_Day = DateTime.Parse(Date_Value_Str).DayOfWeek.ToString();
                            //if ((Emp_WH_name).ToUpper() == (Attn_Date_Day).ToUpper())
                            //{
                            //    Response.Write("<td>WO</td>");
                            //}
                            //else
                            //{

                            //}
                            string Display_Value = "";
                            if (DT_Comm.Rows[k]["ShiftDay"].ToString() == "IN" || DT_Comm.Rows[k]["ShiftDay"].ToString() == "Out")
                            {
                                if (DT_Comm.Rows[k][L.ToString()].ToString() != "")
                                {
                                    DateTime timeValue = Convert.ToDateTime(DT_Comm.Rows[k][L.ToString()].ToString());
                                    Display_Value = timeValue.ToString("hh:mm tt").ToString();
                                }
                                else
                                {
                                    Display_Value = "";
                                }

                            }
                            else
                            {
                                Display_Value = DT_Comm.Rows[k][L.ToString()].ToString();
                            }
                            //Response.Write("<td>" + DT_Comm.Rows[k][L.ToString()].ToString() + "</td>");
                            Response.Write("<td align='center'>" + Display_Value + "</td>");
                        }
                        Response.Write("</tr>");
                    }
                }

                Response.Write("</table>");


                //Report Summary Add
                Response.Write("<table style=\"font-weight:bold\">");
                Response.Write("<tr><td></td></tr>");
                Response.Write("<tr><td></td></tr>");
                Response.Write("</table>");

                Response.Write("<table style=\"font-weight:bold\">");
                Response.Write("<tr><td colspan='32'>Attendance List From : " + FromDate + " To : " + ToDate + ") - Summary Report</td></tr>");
                Response.Write("<tr><td colspan='32'></td></tr>");
                Response.Write("</table>");

                query = "Select Distinct B.CatName[Wages],A.ExistingCode,A.FirstName,B.SubSection_Name,B.DOJ from LogTime_Days A";
                query = query + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode";
                query = query + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "'";
                query = query + " And B.CompCode='" + SessionCcode + "' And B.LocCode='" + SessionLcode + "'";
                query = query + " And CONVERT(Date, A.Attn_Date,103) >= CONVERT(Date, '" + FromDate + "', 103)";
                query = query + " And CONVERT(Date, A.Attn_Date,103) <= CONVERT(Date, '" + ToDate + "', 103)";

                if (TokenNo != "")
                {
                    query = query + " And A.ExistingCode = '" + TokenNo + "' And B.ExistingCode = '" + TokenNo + "'";
                }
                if (WagesType != "-Select-")
                {
                    query = query + " And A.Wages = '" + WagesType + "' And B.Wages = '" + WagesType + "'";
                }
                query = query + " Order by B.CatName,A.ExistingCode Asc";

                DT_SH = objdata.RptEmployeeMultipleDetails(query);

                Response.Write("<table style='border-style: dotted;'>");
                //heading Fixed
                Response.Write("<tr style='font-weight:bold;border-style: dotted;background-color: #FFFF99;'>");
                Response.Write("<td>S.No</td>");
                //Response.Write("<td>Category</td>");
                //Response.Write("<td>Sub Category</td>");
                Response.Write("<td colspan='3'>Employee No</td>");
                Response.Write("<td colspan='6'>Name</td>");
                Response.Write("<td>P</td>");
                Response.Write("<td>HD</td>");
                Response.Write("<td>WP</td>");
                Response.Write("<td>FS</td>");
                Response.Write("<td>SS</td>");
                Response.Write("<td>TS</td>");
                Response.Write("<td>OD</td>");
                Response.Write("<td>CO</td>");
                Response.Write("<td>CL</td>");
                Response.Write("<td>EL</td>");
                Response.Write("<td>A</td>");
                Response.Write("<td>ESL</td>");
                Response.Write("<td>H</td>");
                Response.Write("<td>WO</td>");
                Response.Write("<td>PM</td>");
                Response.Write("<td>HP</td>");
                Response.Write("<td>WOH</td>");
                Response.Write("<td>LOP</td>");
                Response.Write("<td>OTH</td>");
                Response.Write("<td>PL</td>");
                Response.Write("<td>LTA</td>");
                Response.Write("<td>ALW</td>");
                Response.Write("<td>LOD</td>");
                Response.Write("<td>NW</td>");
                Response.Write("<td>WH</td>");
                Response.Write("<td>SU</td>");
                Response.Write("<td>Total</td>");
                Response.Write("</tr>");

                for (int i = 0; i < DT_SH.Rows.Count; i++)
                {
                    string DOJ = DT_SH.Rows[i]["DOJ"].ToString();

                    Response.Write("<tr style='border-style: dotted;'>");
                    Response.Write("<td>" + (Convert.ToDecimal(i) + Convert.ToDecimal(1)).ToString() + "</td>");
                    Response.Write("<td colspan='3'>" + DT_SH.Rows[i]["ExistingCode"].ToString() + "</td>");
                    Response.Write("<td colspan='6'>" + DT_SH.Rows[i]["FirstName"].ToString() + "</td>");



                    //Summary Details

                    //Total Present
                    string Fotter_Summary_Tot_Present = "0";
                    DataTable DT_P = new DataTable();

                    SSQL = " Select isnull(Sum(Convert(Decimal(18,2),Present)),0)[Present] from LogTime_Days_TimeCard ";
                    SSQL = SSQL + " Where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And CONVERT(datetime,AttnDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                    SSQL = SSQL + " And CONVERT(datetime,AttnDate,105) <= CONVERT(datetime,'" + ToDate + "',103)";


                    DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_P.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_P.Rows[0]["Present"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }


                    SSQL = " Select isnull(Sum(Convert(Decimal(18,2),Present)),0)[Present] From LogTime_Days_TimeCard A ";
                    SSQL = SSQL + " Where A.Ccode='" + SessionCcode + "' and A.Lcode='" + SessionLcode + "'  ";
                    SSQL = SSQL + " And A.EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And Convert(Decimal(18,2),Present)<>Convert(Decimal(18,2),'1')  ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_P.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_P.Rows[0]["Present"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //Total Weekoff Present Day


                    Response.Write("<td>0.00</td>");


                    //Total First Shift Days

                    DataTable DT_FS = new DataTable();

                    SSQL = " Select isnull(Sum(Convert(Decimal(18,2),Present)),0)[Present] from LogTime_Days_TimeCard A ";
                    SSQL = SSQL + " Where A.Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And A.EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And A.ShiftName in ('GENERAL','SHIFT1','No Shift') ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_FS.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_FS.Rows[0]["Present"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //Total Second Shift Days

                    DataTable DT_SS = new DataTable();

                    SSQL = " Select isnull(Sum(Convert(Decimal(18,2),Present)),0)[Present] from LogTime_Days_TimeCard A ";
                    SSQL = SSQL + " Where A.Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And A.EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And A.ShiftName in ('SHIFT2') ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_SS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_SS.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_SS.Rows[0]["Present"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //Total Third Shift Days

                    DataTable DT_TS = new DataTable();

                    SSQL = " Select isnull(Sum(Convert(Decimal(18,2),Present)),0)[Present] from LogTime_Days_TimeCard A ";
                    SSQL = SSQL + " Where A.Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And A.EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And A.ShiftName in ('SHIFT3','SHIFT5') ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.AttnDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_TS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_TS.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_TS.Rows[0]["Present"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }


                    //Total OnDuty----------------------------------------------------------------------------------------------------------

                    DataTable DT_OD = new DataTable();

                    string FD_OD = "0";
                    string HD_OD = "0";


                    Response.Write("<td>" + (Convert.ToDecimal(FD_OD) + Convert.ToDecimal(HD_OD)).ToString() + "</td>");

                    //----------------------------------------------------------------------------------------------------------


                    //All Leave Types

                    DataTable DT_LV1 = new DataTable();
                    //CO Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP='CO'";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV1 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV1.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV1.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }


                    //CL Add                    
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP='CL'";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV1 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV1.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV1.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //EL Add   

                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP='EL'";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV1 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV1.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV1.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    DataTable DT_Q_DOJ = new DataTable();

                    string FMDate_DOJ = Convert.ToDateTime(FromDate).ToString("dd/MM/yyyy");

                    SSQL = "Select * from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And DATENAME(MM,DOJ)=DATENAME(MM,Convert(Date,'" + FMDate_DOJ + "',105)) And YEAR(DOJ)=YEAR('" + FMDate_DOJ + "')";

                    DT_Q_DOJ = objdata.RptEmployeeMultipleDetails(SSQL);

                    DataTable DT_A = new DataTable();
                    DateTime Date1_A = Convert.ToDateTime(FromDate);
                    DateTime Date2_A = Convert.ToDateTime(ToDate);

                    if (DT_Q_DOJ.Rows.Count > 0)
                    {
                        Date1_A = Convert.ToDateTime(DT_Q_DOJ.Rows[0]["DOJ"].ToString());
                    }

                    int daycount_A = (int)((Date2_A - Date1_A).TotalDays);
                    int daysAdded_A = daycount_A + 1;

                    string Final_Total_Days = "0";
                    string Final_Absent_Days = "0";

                    string Total_Present_Days = Fotter_Summary_Tot_Present;
                    Final_Total_Days = daysAdded_A.ToString();

                    SSQL = " Select isnull(Count(Convert(Decimal(18,2),Present)),0)[Present] from LogTime_Days_TimeCard ";
                    SSQL = SSQL + " Where Ccode='" + SessionCcode + "' And LCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And Convert(Decimal(18,2),Present)<>Convert(Decimal(18,2),'1') and S1_Status Not in ('WO','H') ";
                    SSQL = SSQL + " and EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And CONVERT(datetime,AttnDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,AttnDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_A = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_A.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_A.Rows[0]["Present"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }


                    //ESL Leave

                    DataTable DT_LV2 = new DataTable();

                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('ESL')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV2 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV2.Rows.Count > 0)
                    {
                        for (int l = 0; l < DT_LV2.Rows.Count; l++)
                        {
                            if (DT_LV2.Rows[l]["LOP"].ToString() == "ESL")
                            {
                                Response.Write("<td>" + DT_LV2.Rows[l]["LeaveDays"].ToString() + "</td>");
                            }
                            else
                            {
                                Response.Write("<td>0.00</td>");
                            }
                        }
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }


                    //Total Holiday(NFH)

                    DataTable DT_NFH = new DataTable();

                    SSQL = " Select Isnull(Count(*),'0')[NFH] from NFH_Mst A ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                    SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + DOJ + "',103)";

                    DT_NFH = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_NFH.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_NFH.Rows[0]["NFH"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }


                    //Total Weekly Off

                    DataTable DT_WO = new DataTable();

                    SSQL = " Select isnull(Count(*),0)[WeekOff] from LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And A.ExistingCode='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' ";
                    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + DOJ + "',103) ";

                    DT_WO = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_WO.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_WO.Rows[0]["WeekOff"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //Total Permission

                    DataTable DT_PM = new DataTable();

                    SSQL = " Select Isnull(Sum(Permin),'0.00')[Permission] from MstPermission ";
                    SSQL = SSQL + " Where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "'  And Status='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And CONVERT(datetime,FDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,FDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,TDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,TDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_PM = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_PM.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_PM.Rows[0]["Permission"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }


                    //Total Holiday Present

                    Response.Write("<td>0.00</td>");


                    //Total Work on Holdiay

                    Response.Write("<td>0.00</td>");

                    //LOP

                    DataTable DT_LV3 = new DataTable();

                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('LOP')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV3 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV3.Rows.Count > 0)
                    {
                        for (int l = 0; l < DT_LV3.Rows.Count; l++)
                        {
                            if (DT_LV3.Rows[l]["LOP"].ToString() == "LOP")
                            {
                                Response.Write("<td>" + DT_LV3.Rows[l]["LeaveDays"].ToString() + "</td>");
                            }
                            else
                            {
                                Response.Write("<td>0.00</td>");
                            }
                        }
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //Total OT Hour

                    Response.Write("<td>0.00</td>");


                    DataTable DT_LV4 = new DataTable();
                    //PL Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('PL')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV4.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //LTA Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('LTA')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV4.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //ALW Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('ALW')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV4.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }


                    //LOD Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('LOD')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV4.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //NW Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('NW')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV4.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //Total Work Hour

                    DataTable DT_WH = new DataTable();

                    SSQL = " Select isnull(Sum(Cast(Total_hrs as Decimal(18,2))),'0.00')[WH] From OnDuty_Mst A ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and A.Status='3' ";
                    SSQL = SSQL + " And A.TokenNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' And WorkType='Extra Hours' ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_WH = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_WH.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_WH.Rows[0]["WH"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    //SU Add
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + DT_SH.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('SU')";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV4 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV4.Rows.Count > 0)
                    {
                        Response.Write("<td>" + DT_LV4.Rows[0]["LeaveDays"].ToString() + "</td>");
                    }
                    else
                    {
                        Response.Write("<td>0.00</td>");
                    }

                    Response.Write("<td>" + daysAdded.ToString() + "</td>");


                    Response.Write("</tr>");
                }
                //Leave Type Total Query

                Response.Write("</table>");
            }

            Response.End();
            Response.Clear();
        }
        catch (Exception ex)
        {
            txtReport_Err.Text = ex.Message.ToString();
        }

    }
}
