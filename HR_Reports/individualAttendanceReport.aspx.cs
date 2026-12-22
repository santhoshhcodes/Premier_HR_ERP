using Altius.BusinessAccessLayer.BALDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;

public partial class HR_Reports_individualAttendanceReport : System.Web.UI.Page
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
    int count = 0;
    string SSQL = "";

    DataTable AutoDTable = new DataTable();
    DataTable Empdata = new DataTable();
    DataTable Summarydata = new DataTable();
    DataTable Leavetype = new DataTable();
    DataTable Attncount = new DataTable();

    DateTime Date2 = new DateTime();
    int intK;

    string ReportName;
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
            //      TempWages = Request.QueryString["Wages"].ToString();
            WagesType = TempWages.Replace("_", "&");
            WagesType = Request.QueryString["wages"].ToString();
            TokenNo = Request.QueryString["TokenNo"].ToString();
            FromDate = Request.QueryString["FromDate"].ToString();
            ToDate = Request.QueryString["ToDate"].ToString();
            ReportName = Request.QueryString["ReportName"].ToString();
            //       Rpt_Type_Str = Request.QueryString["Rpt_Type_Str"].ToString();
            SessionUserType_1 = SessionUserType;

            if (ReportName == "INDIVIDUAL ATTENDANCE REPORT")
            {
                Individual_Attendance_Report();
            }
            else
            {
                Time_Card();
            }
        }
    }

    private void Individual_Attendance_Report()
    {
        try
        {

            SSQL = "select Designation,FirstName,DeptName,TimeIN,LateIN,TimeOUT,Attn_Status,Attn_Date_Str,Multi_IN,Multi_OUT from LogTime_Days ";
            SSQL = SSQL + " Where ExistingCode='" + TokenNo + "' and CONVERT(Date,Attn_Date_Str,103)>=CONVERT(Date,'" + FromDate + "',103) ";
            SSQL = SSQL + " And CONVERT(Date,Attn_Date_Str,103)<=CONVERT(Date,'" + ToDate + "',103) Order by Attn_Date";

            Empdata = objdata.RptEmployeeMultipleDetails(SSQL);

            if (Empdata.Rows.Count > 0)
            {
                Response.Write("<table>");

                DataTable DT_Loc = new DataTable();

                SSQL = "Select isnull(Loc_Short,'')[LocName],isnull(LocAddress,'')[LocAddress] from LocationMst Where Ccode='" + SessionCcode + "' ";
                SSQL = SSQL + " and LCode='" + SessionLcode + "' ";

                DT_Loc = objdata.RptEmployeeMultipleDetails(SSQL);

                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='8'>");
                Response.Write("<a style=\"font-weight:bold\"> PREMIER LIMITED - " + DT_Loc.Rows[0]["LocName"].ToString() + "</a>");
                Response.Write("</td>");
                Response.Write("</tr>");

                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='8'> <b>");
                Response.Write("<a style=\"font-weight:bold\">" + DT_Loc.Rows[0]["LocAddress"].ToString() + "</a>");
                Response.Write("</td>");
                Response.Write("</tr>");

                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='8'>");
                Response.Write("<a style=\"font-weight:bold\"> Attendance Report From " + FromDate + " -" + ToDate + " </a>");
                Response.Write("</td>");
                Response.Write("</tr>");
                Response.Write("</table>");

                Response.Write("<table><tr></tr></table>");



                Response.Write("<table>");

                Response.Write("<tr Font-Bold='true' align='left'>");
                Response.Write("<td><a style=\"font-weight:bold\">Name : </a ></td>");
                Response.Write("<td colspan='2'><a style=\"font-weight:bold\">" + Empdata.Rows[0]["FirstName"].ToString() + " </a></td>");
                Response.Write("</tr>");

                Response.Write("<tr Font-Bold='true' align='left'>");
                Response.Write("<td><a style=\"font-weight:bold\">Emp.Code : </a ></td>");
                Response.Write("<td colspan='2'><a style=\"font-weight:bold\">" + TokenNo + " </a></td>");
                Response.Write("</tr>");

                Response.Write("<tr Font-Bold='true' align='left'>");
                Response.Write("<td><a style=\"font-weight:bold\">Emp.Dept : </a ></td>");
                Response.Write("<td colspan='2'><a style=\"font-weight:bold\">" + Empdata.Rows[0]["DeptName"].ToString() + " </a></td>");
                Response.Write("<td></td>");
                Response.Write("<td><a style=\"font-weight:bold\">Designation : </a ></td>");
                Response.Write("<td colspan='2'><a style=\"font-weight:bold\">" + Empdata.Rows[0]["Designation"].ToString() + " </a></td>");
                Response.Write("</tr></table>");

                string attachment = "attachment;filename=Individual_Attendance_Report_" + DateTime.Now.ToString("mmss") + ".xls";

                Response.AddHeader("content-disposition", attachment);
                Response.ContentType = "application/ms-excel";


                Response.Write("<table>");
                Response.Write("<tr style='border-style: dotted;background-color: #FFFF99;' align='center'>");
                Response.Write("<td align='Center'> <b> Date </td>");
                Response.Write("<td align='Center'> <b> S1-Status </td>");
                Response.Write("<td align='Center'> <b> S2-Status </td>");
                Response.Write("<td align='Center'> <b> IN </td>");
                Response.Write("<td align='Center'> <b> OUT </td>");
                Response.Write("<td align='Center'> <b> Late(Min) </td>");
                Response.Write("<td align='Center'> <b> Multi. IN </td>");
                Response.Write("<td align='Center'> <b> Multi. OUT </td>");

                Response.Write("</tr>");

                //  int count = 0;
                for (int j = 0; j < Empdata.Rows.Count; j++)
                {

                    Response.Write("<tr style='border-style: dotted;' align='Center'>");

                    //  Response.Write("<td align='Center'colspan='2'>" + count + "</td>");
                    Response.Write("<td align='Center'>" + Empdata.Rows[j]["Attn_Date_Str"].ToString() + "</td>");
                    Response.Write("<td align='Center'>" + Empdata.Rows[j]["Attn_Status"].ToString() + "</td>");
                    Response.Write("<td align='Center'>" + Empdata.Rows[j]["Attn_Status"].ToString() + "</td>");
                    Response.Write("<td align='Center'>" + Empdata.Rows[j]["TimeIN"].ToString() + "</td>");
                    Response.Write("<td align='Center'>" + Empdata.Rows[j]["TimeOUT"].ToString() + "</td>");
                    Response.Write("<td align='Center'>" + Empdata.Rows[j]["LateIN"].ToString() + "</td>");
                    Response.Write("<td align='Center'>" + Empdata.Rows[j]["Multi_IN"].ToString() + "</td>");
                    Response.Write("<td align='Center'>" + Empdata.Rows[j]["Multi_OUT"].ToString() + "</td>");
                    Response.Write("</tr>");
                }
                Response.Write("</Table>");


                Response.Write("<table><tr></tr><tr></tr></table>");

                //summary
                Response.Write("<Table>");

                Response.Write("<tr align='center'>");
                Response.Write("<td colspan='8' align='Center'> <b>Attendance List - Summary Report</td>");
                Response.Write("</tr>");

                Response.Write("<tr Font-Bold='true' align='left'>");
                Response.Write("<td><a style=\"font-weight:bold\">Name : </a ></td>");
                Response.Write("<td colspan='2'><a style=\"font-weight:bold\">" + Empdata.Rows[0]["FirstName"].ToString() + " </a></td>");
                Response.Write("</tr>");

                Response.Write("<tr Font-Bold='true' align='left'>");
                Response.Write("<td><a style=\"font-weight:bold\">Emp.Dept : </a ></td>");
                Response.Write("<td colspan='2'><a style=\"font-weight:bold\">" + Empdata.Rows[0]["DeptName"].ToString() + " </a></td>");
                Response.Write("<td></td>");
                Response.Write("<td><a style=\"font-weight:bold\">Designation : </a ></td>");
                Response.Write("<td colspan='1'><a style=\"font-weight:bold\">" + Empdata.Rows[0]["Designation"].ToString() + " </a></td>");
                Response.Write("</tr></table>");

                Response.Write("<table>");
                Response.Write("<tr style='border-style: dotted;background-color: #FFFF99;' align='center'>");
                Response.Write("<td align='Center'colspan='1' > <b>");
                Response.Write("S.NO");
                Response.Write("</td>");
                Response.Write("<td align='Center' colspan='2'> <b>");
                Response.Write("Status");
                Response.Write("</td>");
                Response.Write("<td align='Center' colspan='4'> <b>");
                Response.Write("Description");
                Response.Write("</td>");
                Response.Write("<td align='Center' colspan='1'> <b>");
                Response.Write("Days");
                Response.Write("</td>");
                Response.Write("</tr>");

                SSQL = "select Distinct (Attn_Status) as Attn_Status  from LogTime_Days where ExistingCode='" + TokenNo + "'";
                SSQL += " and CONVERT(Date,Attn_Date_Str,103)>=CONVERT(Date,'" + FromDate + "',103) And CONVERT(Date,Attn_Date_Str,103)<=CONVERT(Date,'" + ToDate + "',103)";
                SSQL += " group by Attn_Status";

                Summarydata = objdata.RptEmployeeMultipleDetails(SSQL);



                for (int i = 0; i < Summarydata.Rows.Count; i++)
                {

                    SSQL = "select LeaveType from HR_Leavetype where ShortName='" + Summarydata.Rows[i]["Attn_Status"] + "' and Loccode='" + SessionLcode + "'";
                    Leavetype = objdata.RptEmployeeMultipleDetails(SSQL);
                    SSQL = "select count(Attn_Status) as Statuscount  from LogTime_Days where ExistingCode='" + TokenNo + "'";
                    SSQL += " and Attn_Status='" + Summarydata.Rows[i]["Attn_Status"] + "' and CONVERT(Date,Attn_Date_Str,103)>=CONVERT(Date,'" + FromDate + "',103) And CONVERT(Date,Attn_Date_Str,103)<=CONVERT(Date,'" + ToDate + "',103)";
                    SSQL += " group by Attn_Status";
                    Attncount = objdata.RptEmployeeMultipleDetails(SSQL);

                    count++;
                    Response.Write("<tr style='border-style: dotted;' align='Center'>");
                    Response.Write("<td align='Center'colspan='1' > <b>");
                    Response.Write(count);
                    Response.Write("</td>");

                    Response.Write("<td align='Center' colspan='2'>" + Summarydata.Rows[i]["Attn_Status"].ToString() + "</td>");

                    if (Leavetype.Rows.Count > 0)
                    {
                        Response.Write("<td align='Center' colspan='4'>" + Leavetype.Rows[0]["Leavetype"].ToString() + "</td>");
                    }
                    else
                    {
                        if (Summarydata.Rows[i]["Attn_Status"].ToString() == "P/A")
                        {
                            Response.Write("<td align='Center' colspan='4'>");
                            Response.Write("First Half Present Second Half Absent");
                        }
                        else if (Summarydata.Rows[i]["Attn_Status"].ToString() == "A/P")
                        {
                            Response.Write("<td align='Center' colspan='4'>");
                            Response.Write("First Half Absent Second Half Present");
                        }
                        else if (Summarydata.Rows[i]["Attn_Status"].ToString() == "P/CO")
                        {
                            Response.Write("<td align='Center' colspan='4'>");
                            Response.Write("First Half Present Second Half Compensatory off");
                        }
                        else if (Summarydata.Rows[i]["Attn_Status"].ToString() == "NW/P")
                        {
                            Response.Write("<td align='Center' colspan='4'>");
                            Response.Write("First Half NO Work Second Half Present");
                        }
                        else if (Summarydata.Rows[i]["Attn_Status"].ToString() == "P/LOP")
                        {
                            Response.Write("<td align='Center' colspan='4'>");
                            Response.Write("First Half Present Second Half LOP");
                        }
                        else if (Summarydata.Rows[i]["Attn_Status"].ToString() == "OD/P")
                        {
                            Response.Write("<td align='Center' colspan='4'>");
                            Response.Write("First Half On-Duty Second Half Present");
                        }
                        else if (Summarydata.Rows[i]["Attn_Status"].ToString() == "P/PL")
                        {
                            Response.Write("<td align='Center' colspan='4'>");
                            Response.Write("First Half Present Second Half Personal Leave");
                        }
                        else if (Summarydata.Rows[i]["Attn_Status"].ToString() == "EL/P")
                        {
                            Response.Write("<td align='Center' colspan='4'>");
                            Response.Write("First Half Earned Leave Second Half Present");
                        }
                        else if (Summarydata.Rows[i]["Attn_Status"].ToString() == "P/ESL")
                        {
                            Response.Write("<td align='Center' colspan='4'>");
                            Response.Write("First Half Present Second Half Present");
                        }
                        else if (Summarydata.Rows[i]["Attn_Status"].ToString() == "PL/P")
                        {
                            Response.Write("<td align='Center' colspan='4'>");
                            Response.Write("First Half Personal Leave Second Half Present");
                        }
                        else if (Summarydata.Rows[i]["Attn_Status"].ToString() == "CL/P")
                        {
                            Response.Write("<td align='Center' colspan='4'>");
                            Response.Write("First Half Casual Leave Second Half Present");
                        }
                        else if (Summarydata.Rows[i]["Attn_Status"].ToString() == "P/CL")
                        {
                            Response.Write("<td align='Center' colspan='4'>");
                            Response.Write("First Half Present Second Half Casual Leave");
                        }
                        else if (Summarydata.Rows[i]["Attn_Status"].ToString() == "P/ALW")
                        {
                            Response.Write("<td align='Center' colspan='4'>");
                            Response.Write("First Half Present Second Half ALW Leave");
                        }
                        else if (Summarydata.Rows[i]["Attn_Status"].ToString() == "CO/P")
                        {
                            Response.Write("<td align='Center' colspan='4'>");
                            Response.Write("First Half Compensatory off Second Half Present");
                        }
                        else if (Summarydata.Rows[i]["Attn_Status"].ToString() == "ALW/P")
                        {
                            Response.Write("<td align='Center' colspan='4'>");
                            Response.Write("First Half ALW Leave Second Half Present");
                        }
                        else if (Summarydata.Rows[i]["Attn_Status"].ToString() == "P/NW")
                        {
                            Response.Write("<td align='Center' colspan='4'>");
                            Response.Write("First Half Present Second NoWork");
                        }
                        else if (Summarydata.Rows[i]["Attn_Status"].ToString() == "P/OD")
                        {
                            Response.Write("<td align='Center' colspan='4'>");
                            Response.Write("First Half Present Second ON-Duty");
                        }
                        else if (Summarydata.Rows[i]["Attn_Status"].ToString() == "WOH")
                        {
                            Response.Write("<td align='Center' colspan='4'>");
                            Response.Write("Work On Holiday");
                        }
                        else
                        {
                            Response.Write("<td align='Center' colspan='4'>");
                            Response.Write("First Half Present Second Earned Leave");
                        }
                    }
                    Response.Write("<td align='left' colspan='1'>" + Attncount.Rows[0]["Statuscount"].ToString() + "</td>");
                    Response.Write("</tr>");

                }
                Response.Write("<tr style='border-style: dotted;' align='Center'>");
                Response.Write("<td align='Center'colspan='7' > <b>");
                Response.Write("Total");
                Response.Write("</td>");
                Response.Write("<td align='left'>" + Empdata.Rows.Count + "</td>");



                grid.HeaderStyle.Font.Bold = true;
                System.IO.StringWriter stw = new System.IO.StringWriter();
                HtmlTextWriter htextw = new HtmlTextWriter(stw);
                grid.RenderControl(htextw);

                Response.Write(stw.ToString());
                Response.End();
                Response.Clear();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('No Records...');", true);
            }
        }
        catch (Exception ex)
        {

        }
    }

    private void Initial_Data_TimeCard()
    {

        DataTable dt = new DataTable();

        dt.Columns.Add(new DataColumn("Ccode", typeof(string)));
        dt.Columns.Add(new DataColumn("Lcode", typeof(string)));
        dt.Columns.Add(new DataColumn("EmpNo", typeof(string)));
        dt.Columns.Add(new DataColumn("EmpName", typeof(string)));
        dt.Columns.Add(new DataColumn("DeptName", typeof(string)));
        dt.Columns.Add(new DataColumn("Designation", typeof(string)));
        dt.Columns.Add(new DataColumn("Year", typeof(string)));
        dt.Columns.Add(new DataColumn("Month", typeof(string)));
        dt.Columns.Add(new DataColumn("WorkingDays", typeof(string)));
        dt.Columns.Add(new DataColumn("AttnDate", typeof(string)));
        dt.Columns.Add(new DataColumn("Present", typeof(string)));
        dt.Columns.Add(new DataColumn("S1_Status", typeof(string)));
        dt.Columns.Add(new DataColumn("S2_Status", typeof(string)));
        dt.Columns.Add(new DataColumn("TimeIN", typeof(string)));
        dt.Columns.Add(new DataColumn("TimeOut", typeof(string)));

        ViewState["TimeCard"] = dt;
    }

    public static string GetRandom(int Min, int Max)
    {
        System.Random Generator = new System.Random();

        return Generator.Next(Min, Max).ToString();
    }

    private void Time_Card_Old()
    {
        try
        {

            Initial_Data_TimeCard();

            DataTable DT = new DataTable();

            DataRow dr;

            DT = (DataTable)ViewState["TimeCard"];

            SSQL = "select Designation,FirstName,DeptName,TimeIN,TimeOUT,Ist_Half_Status,IInd_Half_Status,Attn_Date_Str from LogTime_Days ";
            SSQL = SSQL + " Where ExistingCode='" + TokenNo + "' and CONVERT(Date,Attn_Date_Str,103)>=CONVERT(Date,'" + FromDate + "',103) ";
            SSQL = SSQL + " And CONVERT(Date,Attn_Date_Str,103)<=CONVERT(Date,'" + ToDate + "',103) Order by Attn_Date";

            Empdata = objdata.RptEmployeeMultipleDetails(SSQL);

            if (Empdata.Rows.Count > 0)
            {
                DataTable DT_SapRec = new DataTable();

                SSQL = " Select Year(Convert(datetime,'" + FromDate + "',105))[Year],Datepart(Month,Convert(datetime,'" + FromDate + "',105))[Month],";
                SSQL = SSQL + " Format(Convert(datetime,'" + FromDate + "',105),'MMMM')[MonthName] ";

                DT_SapRec = objdata.RptEmployeeMultipleDetails(SSQL);

                string Year = DT_SapRec.Rows[0]["Year"].ToString();
                string Month = DT_SapRec.Rows[0]["Month"].ToString();
                string MonthName = DT_SapRec.Rows[0]["MonthName"].ToString();

                DataTable DT_PayReg = new DataTable();

                SSQL = " Select Cum_Work_Day from Sap_OLD_Cum_Det where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " and EmpNo='" + TokenNo + "' and Attn_Year='" + Year + "' and Month='" + MonthName + "'";

                DT_PayReg = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_PayReg.Rows.Count > 0)
                {
                    string Cum_Work_Day = DT_PayReg.Rows[0]["Cum_Work_Day"].ToString();

                    for (int j = 0; j < Empdata.Rows.Count; j++)
                    {
                        dr = DT.NewRow();

                        dr["Ccode"] = SessionCcode;
                        dr["LCode"] = SessionLcode;
                        dr["EmpNo"] = TokenNo;
                        dr["EmpName"] = Empdata.Rows[0]["FirstName"].ToString();
                        dr["DeptName"] = Empdata.Rows[0]["DeptName"].ToString();
                        dr["Designation"] = Empdata.Rows[0]["Designation"].ToString();
                        dr["Year"] = Year;
                        dr["Month"] = MonthName;
                        dr["WorkingDays"] = Cum_Work_Day;
                        dr["AttnDate"] = Empdata.Rows[j]["Attn_Date_Str"].ToString();

                        if (Empdata.Rows[j]["Ist_Half_Status"].ToString() == "WP")
                        {
                            dr["S1_Status"] = "WO";
                        }
                        else if (Empdata.Rows[j]["Ist_Half_Status"].ToString() == "HP")
                        {
                            dr["S1_Status"] = "H";
                        }
                        else
                        {
                            dr["S1_Status"] = Empdata.Rows[j]["Ist_Half_Status"].ToString();
                        }

                        if (Empdata.Rows[j]["Ist_Half_Status"].ToString() == "WP")
                        {
                            dr["S2_Status"] = "WO";
                        }
                        else if (Empdata.Rows[j]["Ist_Half_Status"].ToString() == "HP")
                        {
                            dr["S2_Status"] = "H";
                        }
                        else
                        {
                            dr["S2_Status"] = Empdata.Rows[j]["Ist_Half_Status"].ToString();
                        }

                        if (Empdata.Rows[j]["IInd_Half_Status"].ToString() == "P")
                        {
                            dr["TimeIN"] = Empdata.Rows[j]["TimeIN"].ToString();
                            dr["TimeOut"] = Empdata.Rows[j]["TimeOUT"].ToString();
                            dr["Present"] = "1.00";
                        }
                        else
                        {
                            dr["TimeIN"] = "";
                            dr["TimeOut"] = "";
                            dr["Present"] = "0.00";
                        }

                        DT.Rows.Add(dr);

                        ViewState["TimeCard"] = DT;
                    }

                    SSQL = "Delete from LogTime_Days_TimeCard where EmpNo='" + TokenNo + "' and Year='" + Year + "' and Month='" + MonthName + "'";

                    objdata.RptEmployeeMultipleDetails(SSQL);

                    String constr = System.Configuration.ConfigurationManager.AppSettings["ConnectionString"];

                    using (SqlConnection connection = new SqlConnection(constr))
                    using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection))
                    {
                        connection.Open();
                        bulkCopy.DestinationTableName = "LogTime_Days_TimeCard";

                        bulkCopy.WriteToServer(DT);
                        connection.Close();
                    }

                    DataTable DT_TC_Calc = new DataTable();

                    SSQL = " Select Sum(Convert(decimal(18,2),A.PayRegDays))[PayRegDays],Sum(Convert(decimal(18,2),A.PresentDays))[PresentDays], ";
                    SSQL = SSQL + " Sum(Convert(decimal(18,2),A.PresentDays))-Sum(Convert(decimal(18,2),A.PayRegDays))[DayDiff] from ( ";

                    SSQL = SSQL + " Select distinct WorkingDays[PayRegDays],'0.0'[PresentDays] from LogTime_Days_TimeCard ";
                    SSQL = SSQL + " Where Ccode='" + SessionCcode + "' and LCode='" + SessionLcode + "' and EmpNo='" + TokenNo + "' ";
                    SSQL = SSQL + " And MONTH='" + MonthName + "' and YEAR='" + Year + "' ";

                    SSQL = SSQL + " Union All ";

                    SSQL = SSQL + " Select '0.0'[PayRegDays],Sum(Convert(decimal(18,2),Present))[PresentDays] from LogTime_Days_TimeCard ";
                    SSQL = SSQL + " Where Ccode='" + SessionCcode + "' and LCode='" + SessionLcode + "' and EmpNo='" + TokenNo + "' ";
                    SSQL = SSQL + " And MONTH='" + MonthName + "' and YEAR='" + Year + "')A ";

                    DT_TC_Calc = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_TC_Calc.Rows.Count > 0)
                    {
                        if (Convert.ToDecimal(DT_TC_Calc.Rows[0]["DayDiff"].ToString()) < 0)
                        {
                            DataTable DT_Abs_Up = new DataTable();

                            string DayDiff = Math.Abs(Convert.ToDecimal(DT_TC_Calc.Rows[0]["DayDiff"].ToString())).ToString();

                            SSQL = " Select * from LogTime_Days_TimeCard ";
                            SSQL = SSQL + " Where Ccode='" + SessionCcode + "' and LCode='" + SessionLcode + "' and EmpNo='" + TokenNo + "' ";
                            SSQL = SSQL + " And MONTH='" + MonthName + "' and YEAR='" + Year + "' and S1_Status Not in ('WO','H','P') ";
                            SSQL = SSQL + " Order by Convert(datetime,AttnDate,105) ";

                            DT_Abs_Up = objdata.RptEmployeeMultipleDetails(SSQL);

                            for (int a = 0; a < Convert.ToDecimal(DayDiff); a++)
                            {
                                string AttnDate = DT_Abs_Up.Rows[a]["AttnDate"].ToString();

                                DataTable DT_Shift_Prv = new DataTable();

                                SSQL = " Select Top(1) Shift from LogTime_Days Where LocCode='" + SessionLcode + "' and ExistingCode='" + TokenNo + "' ";
                                SSQL = SSQL + " And Convert(datetime,Attn_Date_Str,105)<Convert(datetime,'" + AttnDate + "',105) ";
                                SSQL = SSQL + " Order by Convert(datetime,Attn_Date_Str,105) Desc ";

                                DT_Shift_Prv = objdata.RptEmployeeMultipleDetails(SSQL);

                                DataTable DT_Shift = new DataTable();

                                if (DT_Shift_Prv.Rows.Count > 0)
                                {
                                    string ShiftName = DT_Shift_Prv.Rows[0]["Shift"].ToString();

                                    SSQL = "Select StartTime,EndTime from Shift_Mst where LocCode='" + SessionLcode + "' ";
                                    SSQL = SSQL + " And ShiftDesc='" + ShiftName + "'";

                                    DT_Shift = objdata.RptEmployeeMultipleDetails(SSQL);
                                }
                                else
                                {
                                    SSQL = "Select StartTime,EndTime from Shift_Mst where LocCode='" + SessionLcode + "' and ShiftDesc='GENERAL'";

                                    DT_Shift = objdata.RptEmployeeMultipleDetails(SSQL);
                                }

                                long Random_No_Fixed = 1;
                                long Random_No_Get_IN;
                                long Random_No_Get_OUT;
                                string Final_Time_In = "";
                                string Final_Time_Out = "";
                                DataTable DT_RS_H = new DataTable();
                                string GetRndIn = GetRandom(Convert.ToInt32(Random_No_Fixed), 15);
                                Random_No_Get_IN = Convert.ToInt64(GetRndIn);

                                string GetRndOut = GetRandom(Convert.ToInt32(Random_No_Fixed), 30);
                                Random_No_Get_OUT = Convert.ToInt64(GetRndOut);

                                DateTime StartTime = Convert.ToDateTime(DT_Shift.Rows[0]["StartTime"].ToString());
                                DateTime EndTime = Convert.ToDateTime(DT_Shift.Rows[0]["EndTime"].ToString());

                                StartTime = StartTime.AddMinutes(Random_No_Get_IN);
                                EndTime = EndTime.AddMinutes(Random_No_Get_OUT);

                                Final_Time_In = Convert.ToDateTime(StartTime).ToString("hh:mm tt");
                                Final_Time_Out = Convert.ToDateTime(EndTime).ToString("hh:mm tt");

                                SSQL = " Update LogTime_Days_TimeCard Set Present='1.00',S1_Status='P',S2_Status='P',TimeIN='" + Final_Time_In + "',";
                                SSQL = SSQL + " TimeOut ='" + Final_Time_Out + "' ";
                                SSQL = SSQL + " Where Ccode='" + SessionCcode + "' and LCode='" + SessionLcode + "' and EmpNo='" + TokenNo + "'  ";
                                SSQL = SSQL + " And MONTH='" + MonthName + "' and YEAR='" + Year + "' and S1_Status Not in ('WO','H','P') ";
                                SSQL = SSQL + " And Convert(datetime,AttnDate,105) = Convert(datetime,'" + AttnDate + "',105)  ";

                                objdata.RptEmployeeMultipleDetails(SSQL);
                            }

                        }
                    }

                    DataTable DT_TimeCard = new DataTable();

                    SSQL = " Select EmpNo,EmpName,DeptName,Designation,AttnDate,S1_Status,S2_Status,TimeIN,TimeOut ";
                    SSQL = SSQL + " From LogTime_Days_TimeCard where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And EmpNo='" + TokenNo + "' And Convert(datetime,AttnDate,105)>=Convert(datetime,'" + FromDate + "',105) ";
                    SSQL = SSQL + " And Convert(datetime,AttnDate,105)<=Convert(datetime,'" + ToDate + "',105) ";

                    DT_TimeCard = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_TimeCard.Rows.Count > 0)
                    {
                        DataGrid GvExcel = new DataGrid();
                        

                        GvExcel.DataSource = DT_TimeCard;
                        GvExcel.DataBind();

                        GvExcel.HeaderStyle.Font.Bold = true;


                        System.IO.StringWriter stw = new System.IO.StringWriter();
                        HtmlTextWriter htextw = new HtmlTextWriter(stw);
                        GvExcel.RenderControl(htextw);

                        Response.Write("<table>");

                        DataTable DT_Loc = new DataTable();

                        SSQL = "Select IsNull(Loc_Short,'')[LocName],IsNull(LocAddress,'')[LocAddress] from LocationMst  ";
                        SSQL = SSQL + " Where Ccode='" + SessionCcode + "' And LCode='" + SessionLcode + "' ";

                        DT_Loc = objdata.RptEmployeeMultipleDetails(SSQL);

                        Response.Write("<tr Font-Bold='true' align='center'>");
                        Response.Write("<td colspan='9'>");
                        Response.Write("<a style=\"font-weight:bold\"> PREMIER LIMITED - " + DT_Loc.Rows[0]["LocName"].ToString() + "</a>");
                        Response.Write("</td>");
                        Response.Write("</tr>");

                        Response.Write("<tr Font-Bold='true' align='center'>");
                        Response.Write("<td colspan='9'> <b>");
                        Response.Write("<a style=\"font-weight:bold\">" + DT_Loc.Rows[0]["LocAddress"].ToString() + "</a>");
                        Response.Write("</td>");
                        Response.Write("</tr>");

                        Response.Write("<tr Font-Bold='true' align='center'>");
                        Response.Write("<td colspan='9'>");
                        Response.Write("<a style=\"font-weight:bold\"> Attendance Report From " + FromDate + " -" + ToDate + " </a>");
                        Response.Write("</td>");
                        Response.Write("</tr>");
                        Response.Write("</table>");

                        Response.Write("<table><tr></tr></table>");

                        Response.Write("<table>");

                        Response.Write("<tr Font-Bold='true' align='left'>");
                        Response.Write("<td><a style=\"font-weight:bold\">Name : </a ></td>");
                        Response.Write("<td colspan='2'><a style=\"font-weight:bold\">" + Empdata.Rows[0]["FirstName"].ToString() + " </a></td>");
                        Response.Write("</tr>");

                        Response.Write("<tr Font-Bold='true' align='left'>");
                        Response.Write("<td><a style=\"font-weight:bold\">Emp.Code : </a ></td>");
                        Response.Write("<td colspan='2'><a style=\"font-weight:bold\">" + TokenNo + " </a></td>");
                        Response.Write("</tr>");

                        Response.Write("<tr Font-Bold='true' align='left'>");
                        Response.Write("<td><a style=\"font-weight:bold\">Emp.Dept : </a ></td>");
                        Response.Write("<td colspan='1'><a style=\"font-weight:bold\">" + Empdata.Rows[0]["DeptName"].ToString() + " </a></td>");
                        Response.Write("<td></td>");
                        Response.Write("<td><a style=\"font-weight:bold\">Designation : </a ></td>");
                        Response.Write("<td colspan='1'><a style=\"font-weight:bold\">" + Empdata.Rows[0]["Designation"].ToString() + " </a></td>");
                        Response.Write("</tr></table>");

                        string attachment = "attachment;filename=TimeCard_Report_" + DateTime.Now.ToString("mmss") + ".xls";

                        Response.AddHeader("content-disposition", attachment);
                        Response.ContentType = "application/ms-excel";

                        Response.Write(stw.ToString());
                        Response.End();
                        Response.Clear();
                    }
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('No Records...');", true);
            }
        }
        catch (Exception ex)
        {

        }
    }


    private void Time_Card()
    {
        try
        {

            Initial_Data_TimeCard();

            DataTable DT = new DataTable();

            DataRow dr;

            DT = (DataTable)ViewState["TimeCard"];

            SSQL = "select Designation,FirstName,DeptName,TimeIN,TimeOUT,Ist_Half_Status,IInd_Half_Status,Attn_Date_Str from LogTime_Days ";
            SSQL = SSQL + " Where ExistingCode='" + TokenNo + "' and CONVERT(Date,Attn_Date_Str,103)>=CONVERT(Date,'" + FromDate + "',103) ";
            SSQL = SSQL + " And CONVERT(Date,Attn_Date_Str,103)<=CONVERT(Date,'" + ToDate + "',103) Order by Attn_Date";

            Empdata = objdata.RptEmployeeMultipleDetails(SSQL);

            if (Empdata.Rows.Count > 0)
            {
                DataTable DT_SapRec = new DataTable();

                SSQL = " Select Year(Convert(datetime,'" + FromDate + "',105))[Year],Datepart(Month,Convert(datetime,'" + FromDate + "',105))[Month],";
                SSQL = SSQL + " Format(Convert(datetime,'" + FromDate + "',105),'MMMM')[MonthName] ";

                DT_SapRec = objdata.RptEmployeeMultipleDetails(SSQL);

                string Year = DT_SapRec.Rows[0]["Year"].ToString();
                string Month = DT_SapRec.Rows[0]["Month"].ToString();
                string MonthName = DT_SapRec.Rows[0]["MonthName"].ToString();

                DataTable DT_PayReg = new DataTable();

                SSQL = " Select Cum_Work_Day from Sap_OLD_Cum_Det where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " and EmpNo='" + TokenNo + "' and Attn_Year='" + Year + "' and Month='" + MonthName + "'";

                DT_PayReg = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_PayReg.Rows.Count > 0)
                {
                    DataTable DT_TimeCard = new DataTable();

                    SSQL = " Select EmpNo,EmpName,DeptName,Designation,AttnDate,S1_Status,S2_Status,TimeIN,TimeOut ";
                    SSQL = SSQL + " From LogTime_Days_TimeCard where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And EmpNo='" + TokenNo + "' And Convert(datetime,AttnDate,105)>=Convert(datetime,'" + FromDate + "',105) ";
                    SSQL = SSQL + " And Convert(datetime,AttnDate,105)<=Convert(datetime,'" + ToDate + "',105) ";
                    SSQL = SSQL + " Order by Convert(datetime,AttnDate,105) ";

                    DT_TimeCard = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_TimeCard.Rows.Count > 0)
                    {
                        DataGrid GvExcel = new DataGrid();


                        GvExcel.DataSource = DT_TimeCard;
                        GvExcel.DataBind();

                        GvExcel.HeaderStyle.Font.Bold = true;


                        System.IO.StringWriter stw = new System.IO.StringWriter();
                        HtmlTextWriter htextw = new HtmlTextWriter(stw);
                        GvExcel.RenderControl(htextw);

                        Response.Write("<table>");

                        DataTable DT_Loc = new DataTable();

                        SSQL = "Select IsNull(Loc_Short,'')[LocName],IsNull(LocAddress,'')[LocAddress] from LocationMst  ";
                        SSQL = SSQL + " Where Ccode='" + SessionCcode + "' And LCode='" + SessionLcode + "' ";

                        DT_Loc = objdata.RptEmployeeMultipleDetails(SSQL);

                        Response.Write("<tr Font-Bold='true' align='center'>");
                        Response.Write("<td colspan='9'>");
                        Response.Write("<a style=\"font-weight:bold\"> PREMIER LIMITED - " + DT_Loc.Rows[0]["LocName"].ToString() + "</a>");
                        Response.Write("</td>");
                        Response.Write("</tr>");

                        Response.Write("<tr Font-Bold='true' align='center'>");
                        Response.Write("<td colspan='9'> <b>");
                        Response.Write("<a style=\"font-weight:bold\">" + DT_Loc.Rows[0]["LocAddress"].ToString() + "</a>");
                        Response.Write("</td>");
                        Response.Write("</tr>");

                        Response.Write("<tr Font-Bold='true' align='center'>");
                        Response.Write("<td colspan='9'>");
                        Response.Write("<a style=\"font-weight:bold\"> Attendance Report From " + FromDate + " -" + ToDate + " </a>");
                        Response.Write("</td>");
                        Response.Write("</tr>");
                        Response.Write("</table>");

                        Response.Write("<table><tr></tr></table>");

                        Response.Write("<table>");

                        Response.Write("<tr Font-Bold='true' align='left'>");
                        Response.Write("<td><a style=\"font-weight:bold\">Name : </a ></td>");
                        Response.Write("<td colspan='2'><a style=\"font-weight:bold\">" + Empdata.Rows[0]["FirstName"].ToString() + " </a></td>");
                        Response.Write("</tr>");

                        Response.Write("<tr Font-Bold='true' align='left'>");
                        Response.Write("<td><a style=\"font-weight:bold\">Emp.Code : </a ></td>");
                        Response.Write("<td colspan='2'><a style=\"font-weight:bold\">" + TokenNo + " </a></td>");
                        Response.Write("</tr>");

                        Response.Write("<tr Font-Bold='true' align='left'>");
                        Response.Write("<td><a style=\"font-weight:bold\">Emp.Dept : </a ></td>");
                        Response.Write("<td colspan='1'><a style=\"font-weight:bold\">" + Empdata.Rows[0]["DeptName"].ToString() + " </a></td>");
                        Response.Write("<td></td>");
                        Response.Write("<td><a style=\"font-weight:bold\">Designation : </a ></td>");
                        Response.Write("<td colspan='1'><a style=\"font-weight:bold\">" + Empdata.Rows[0]["Designation"].ToString() + " </a></td>");
                        Response.Write("</tr></table>");

                        string attachment = "attachment;filename=TimeCard_Report_" + DateTime.Now.ToString("mmss") + ".xls";

                        Response.AddHeader("content-disposition", attachment);
                        Response.ContentType = "application/ms-excel";

                        Response.Write(stw.ToString());
                        Response.End();
                        Response.Clear();
                    }
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('No Records...');", true);
            }
        }
        catch (Exception ex)
        {

        }
    }

}

