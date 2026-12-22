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
using System.IO;

public partial class HR_Reports_HR_DayAttendanceDayWise : System.Web.UI.Page
{
    string ShiftType1 = "";
    string Date = "";
    string Status = "";

    String constr = ConfigurationManager.AppSettings["ConnectionString"];
    SqlConnection con;

    string SessionCompanyName;
    string SessionLocationName;
    string SessionAdmin;
    string SessionCcode;
    string SessionLcode;
    string SessionUserType;
    string ss = "";
    ReportDocument report = new ReportDocument();
    BALDataAccess objdata = new BALDataAccess();
    //  EmployeeDetailsClass objEmpDetails = new EmployeeDetailsClass();


    string RptName = "";
    string SSQL = "";
    string Wages = "";
    string FromDate = "";
    string Todate = "";
    string TokenNo = "";
    //string Wages = "";
    string Adolescent_Shift;
    DataSet ds = new DataSet();

    string Division = "";
    DataTable AutoDTable = new DataTable();
    DataTable DataCell = new DataTable();
    DataTable dt = new DataTable();
    DataGrid grid = new DataGrid();


    string Datestr = "";
    string Datestr1 = "";
    string ShiftType = "";
    DataTable mDataSet = new DataTable();

    DataTable mLocalDS_INTAB = new DataTable();
    DataTable mLocalDS_OUTTAB = new DataTable();
    string Date_Value_Str;
    string Time_IN_Str = "";
    string Time_Out_Str = "";
    int time_Check_dbl = 0;
    string Total_Time_get = "";

    DataRow dtRow;

    DataTable MLocal_Day = new DataTable();
    DataTable Payroll_DS = new DataTable();

    string Shift_Start_Time;
    string Shift_End_Time;
    string Employee_Time = "";
    DateTime ShiftdateStartIN = new DateTime();
    DateTime ShiftdateEndIN = new DateTime();
    DateTime EmpdateIN = new DateTime();
    string ColumnName = "";
    double Totol_Hours_Check = 0;
    double Totol_Hours_Check_1 = 8.2;
    string[] Time_Split_Str;
    string Time_IN_Get;
    string Time_Out_Update = "";
    long Random_No_Get;
    string[] Time_Minus_Value_Check;

    public string Left_Val(string Value, int Length)
    {
        if (Value.Length >= Length)
        {
            return Value.Substring(0, Length);
        }
        else
        {
            return Value;
        }
    }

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

                Page.Title = "Spay Module | Report-Day Attendance Day Wise";
                //HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Dashboard"));
                //li.Attributes.Add("class", "droplink active open");
            }
            SessionCcode = Session["Ccode"].ToString();
            SessionLcode = Session["Lcode"].ToString();
            SessionAdmin = Session["Isadmin"].ToString();
            //SessionCompanyName = Session["CompanyName"].ToString();
            //SessionLocationName = Session["LocationName"].ToString();
            SessionUserType = Session["Isadmin"].ToString();

            //Status = Request.QueryString["Status"].ToString();
            //ShiftType1 = Request.QueryString["ShiftType1"].ToString();
            FromDate = Request.QueryString["FromDate"].ToString();
            Todate = Request.QueryString["Todate"].ToString();
            TokenNo = Request.QueryString["TokenNo"].ToString();
            Division = Request.QueryString["Division"].ToString();
            Wages = Request.QueryString["Wages"].ToString();
            RptName = Request.QueryString["ReportName"].ToString();


            if (RptName == "PAYROLL ATTENDANCE(SAP UPLOAD)")
            {
                Payroll_Attn_Sap_Upload_Format();
                //Payroll_Attendance();
            }
            else
            {
                Payroll_Attn_Sap_Upload_Format_New();
                //Payroll_Attendance();

            }

        }
    }

    public void Payroll_Attendance()
    {
        AutoDTable.Columns.Add("S.No");
        AutoDTable.Columns.Add("Employee No");
        AutoDTable.Columns.Add("Name");
        AutoDTable.Columns.Add("Division");
        AutoDTable.Columns.Add("Category");
        AutoDTable.Columns.Add("Sub Category");
        AutoDTable.Columns.Add("P");
        AutoDTable.Columns.Add("WP");
        AutoDTable.Columns.Add("FS");
        AutoDTable.Columns.Add("SS");
        AutoDTable.Columns.Add("TS");
        //AutoDTable.Columns.Add("TT");
        AutoDTable.Columns.Add("OD");
        AutoDTable.Columns.Add("CO");
        AutoDTable.Columns.Add("EL");
        AutoDTable.Columns.Add("CL");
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
        AutoDTable.Columns.Add("NW");


        SSQL = " Select ExistingCode,FirstName,Division,Wages,SubSection_Name,Weekoff from Employee_Mst ";
        SSQL += " where LocCode='" + SessionLcode + "' And CompCode='" + SessionCcode + "' And IsActive='Yes'";

        //SSQL = SSQL + " And ExistingCode='11000090'";

        if (Division != "-Select-")
        {
            SSQL = " And  Division='" + Division + "' ''";
        }
        if (Wages != "-Select-")
        {
            SSQL += " And Wages='" + Wages + "'";
        }
        dt = objdata.RptEmployeeMultipleDetails(SSQL);
        if (dt.Rows.Count > 0)
        {
            for (int i = 0; i < dt.Rows.Count; i++)
            {

                AutoDTable.NewRow();
                AutoDTable.Rows.Add();

                AutoDTable.Rows[i]["S.No"] = i + 1;

                AutoDTable.Rows[i]["Employee No"] = dt.Rows[i]["ExistingCode"];
                AutoDTable.Rows[i]["Name"] = dt.Rows[i]["FirstName"];
                AutoDTable.Rows[i]["Division"] = dt.Rows[i]["Division"];
                AutoDTable.Rows[i]["Category"] = dt.Rows[i]["Wages"];
                AutoDTable.Rows[i]["Sub Category"] = dt.Rows[i]["SubSection_Name"];

                SSQL = " Select Sum(Present) As Present,Sum(Hrs) As Hrs,Sum(Half) as Half,Sum(LEFT(Half, CHARINDEX('.', Half)-1) + cast(('0.' +";
                SSQL += " convert(Varchar(20), cast((Case when Hrs > LEFT(Half, CHARINDEX('.', Half)-1) * 8 then Hrs - LEFT(Half, CHARINDEX('.', Half)-1) * 8 else 0 end)as int))) as decimal(18,1)))as PresentHrs";
                SSQL += " ,Sum(WHPresent) As WHPresent,Sum(WHHrs) as WHHrs,Sum(WHHalf) as WHHalf,Sum(LEFT(WHHalf, CHARINDEX('.', WHHalf)-1) + cast(('0.' +";
                SSQL += " convert(Varchar(20), cast((Case when WHHrs > LEFT(WHHalf, CHARINDEX('.', Half)-1) * 8 then WHHrs - LEFT(WHHalf, CHARINDEX('.', WHHalf)-1) * 8 else 0 end)as int))) as decimal(18,1)))as WHPresentHrs";
                SSQL += " ,Sum(Absent) As Absent,Sum(OD) as OD,Sum(LOP) As LOP,Sum(EL) As EL,Sum(CL) As CL ,Sum(ESL) As ESL";
                SSQL += " ,Sum(H) As H,Sum(WO) As WO,Sum(PM) As PM,Sum(HP) As HP,Sum(WOH) As WOH,Sum(PL) As PL,Sum(LTA) As LTA,Sum(ALW) As ALW,Sum(CO) As CO";
                SSQL += " ,Sum(NW) As NW,Sum(WH) As WH,Sum(FS) As FS,Sum(SS) As SS,Sum(TS) As TS ,Sum(OT) As OT  From( ";
                //Present
                SSQL += " Select isnull(Sum(Present),0) as Present,0 Hrs,0 Half,0 WHPresent,0 WHHrs,0 WHHalf,0 Absent,0 OD,0 LOP,0 EL,0 CL ,0 ESL,0 H,0 WO,0 PM,0 HP,0 WOH,0 PL,0 LTA,0 ALW,0 CO,0 NW,0 WH,0 FS,0 SS,0 TS,0 OT from LogTime_Days where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Present='1.0' And Wh_Present_Count!='1.0' and ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                SSQL += " And CONVERT(Date,Attn_Date_Str,103)>=CONVERT(Date,'" + FromDate + "',103) And CONVERT(Date,Attn_Date_Str,103)<=CONVERT(Date,'" + Todate + "',103)";

                SSQL += " Union All";
                //Half
                SSQL += " Select 0 Present,Sum(Total_Hrs) Hrs,cast((Sum(Total_Hrs)/8) as decimal(18,2)) as Half,0 WHPresent,0 WHHrs,0 WHHalf,0 Absent,0 OD,0 LOP,0 EL,0 CL ,0 ESL,0 H,0 WO,0 PM,0 HP,0 WOH,0 PL,0 LTA,0 ALW,0 CO,0 NW,0 WH,0 FS,0 SS,0 TS,0 OT from LogTime_Days where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Present!='1.0' And Wh_Present_Count!='1.0' and ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                SSQL += " And CONVERT(Date,Attn_Date_Str,103)>=CONVERT(Date,'" + FromDate + "',103) And CONVERT(Date,Attn_Date_Str,103)<=CONVERT(Date,'" + Todate + "',103)";

                SSQL += " Union All";
                //WHPresent
                SSQL += " Select 0 Present,0 Hrs,0 Half,isnull(Sum(Present),0) as WHPresent,0 WHHrs,0 WHHalf,0 Absent,0 OD,0 LOP,0 EL,0 CL ,0 ESL,0 H,0 WO,0 PM,0 HP,0 WOH,0 PL,0 LTA,0 ALW,0 CO,0 NW,0 WH,0 FS,0 SS,0 TS,0 OT from LogTime_Days where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Present='1.0' And Wh_Present_Count='1.0' and ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                SSQL += " And CONVERT(Date,Attn_Date_Str,103)>=CONVERT(Date,'" + FromDate + "',103) And CONVERT(Date,Attn_Date_Str,103)<=CONVERT(Date,'" + Todate + "',103)";

                SSQL += " Union All";
                //WHHalf
                SSQL += " Select 0 Present,0 Hrs,0 Half,0 WHPresent,cast(Sum(Total_Hrs) as decimal(18,2)) as WHHrs,cast((Sum(Total_Hrs)/8) as decimal(18,2)) as WHHalf,0 Absent,0 OD,0 LOP,0 EL,0 CL ,0 ESL,0 H,0 WO,0 PM,0 HP,0 WOH,0 PL,0 LTA,0 ALW,0 CO,0 NW,0 WH,0 FS,0 SS,0 TS,0 OT from LogTime_Days where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Present!='1.0' And Wh_Check='True' And Total_Hrs!='0.00' and ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                SSQL += " And CONVERT(Date,Attn_Date_Str,103)>=CONVERT(Date,'" + FromDate + "',103) And CONVERT(Date,Attn_Date_Str,103)<=CONVERT(Date,'" + Todate + "',103)";
                SSQL += " Union ALL";
                //Absent
                SSQL += " Select 0 Present,0 Hrs,0 Half,0 WHPresent,0 WHHrs,0 WHHalf,isnull((count(Present)-sum(Present)),0) As Absent,0 OD,0 LOP,0 EL,0 CL ,0 ESL,0 H,0 WO,0 PM,0 HP,0 WOH,0 PL,0 LTA,0 ALW,0 CO,0 NW,0 WH,0 FS,0 SS,0 TS,0 OT from LogTime_Days where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Present!='1.0' And upper(DATENAME(weekday,Attn_Date))!=upper('" + dt.Rows[i]["WeekOff"].ToString() + "')  and ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                SSQL += " And CONVERT(Date,Attn_Date_Str,103)>=CONVERT(Date,'" + FromDate + "',103) And CONVERT(Date,Attn_Date_Str,103)<=CONVERT(Date,'" + Todate + "',103)";
                SSQL += " Union All ";
                //OD
                SSQL += " Select 0 Present,0 Hrs,0 Half,0 WHPresent,0 WHHrs,0 WHHalf,0 Absent,cast(isnull(Sum(cast(Total_hrs as decimal(18,2)))/8,0) as decimal(18,2)) as OD,0 LOP,0 EL,0 CL ,0 ESL,0 H,0 WO,0 PM,0 HP,0 WOH,0 PL,0 LTA,0 ALW,0 CO,0 NW,0 WH,0 FS,0 SS,0 TS,0 OT from OnDuty_Mst where LocCode='" + SessionLcode + "' And CompCode='" + SessionCcode + "' And WorkType='OnDuty' And TokenNo='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                SSQL += " And CONVERT(Date,ONDutyFromDate,103)>=CONVERT(Date,'" + FromDate + "',103) And CONVERT(Date,ONDutyToDate,103)<=CONVERT(Date,'" + Todate + "',103) And Status='3'";
                SSQL += " Union All";
                //LOP
                SSQL += " Select 0 Present,0 Hrs,0 Half,0 WHPresent,0 WHHrs,0 WHHalf,0 Absent,0 OD,isnull(Sum(cast(TotalDays as decimal(18,2))),0) As LOP,0 EL,0 CL ,0 ESL,0 H,0 WO,0 PM,0 HP,0 WOH,0 PL,0 LTA,0 ALW,0 CO,0 NW,0 WH,0 FS,0 SS,0 TS,0 OT from Leave_Register_Mst where LocCode='" + SessionLcode + "' And CompCode='" + SessionCcode + "' And LOP='LOP' And EmpNo='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                SSQL += " And CONVERT(Date,FromDate,103)>=CONVERT(Date,'" + FromDate + "',103) And CONVERT(Date,ToDate,103)<=CONVERT(Date,'" + Todate + "',103) And LeaveStatus='3'";
                SSQL += " Union All";
                //EL
                SSQL += " Select 0 Present,0 Hrs,0 Half,0 WHPresent,0 WHHrs,0 WHHalf,0 Absent,0 OD,0 LOP,isnull(Sum(cast(TotalDays as decimal(18,2))),0) as EL,0 CL ,0 ESL,0 H,0 WO,0 PM,0 HP,0 WOH,0 PL,0 LTA,0 ALW,0 CO,0 NW,0 WH,0 FS,0 SS,0 TS,0 OT from Leave_Register_Mst where LocCode='" + SessionLcode + "' And CompCode='" + SessionCcode + "' And LOP='EL' And EmpNo='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                SSQL += " And CONVERT(Date,FromDate,103)>=CONVERT(Date,'" + FromDate + "',103) And CONVERT(Date,ToDate,103)<=CONVERT(Date,'" + Todate + "',103) And LeaveStatus='3'";
                SSQL += " Union All";
                //CL
                SSQL += " Select 0 Present,0 Hrs,0 Half,0 WHPresent,0 WHHrs,0 WHHalf,0 Absent,0 OD,0 LOP,0 EL,isnull(Sum(cast(TotalDays as decimal(18,2))),0) as CL,0 ESL,0 H,0 WO,0 PM,0 HP,0 WOH,0 PL,0 LTA,0 ALW,0 CO,0 NW,0 WH,0 FS,0 SS,0 TS,0 OT from Leave_Register_Mst where LocCode='" + SessionLcode + "' And CompCode='" + SessionCcode + "' And LOP='CL' And EmpNo='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                SSQL += " And CONVERT(Date,FromDate,103)>=CONVERT(Date,'" + FromDate + "',103) And CONVERT(Date,ToDate,103)<=CONVERT(Date,'" + Todate + "',103) And LeaveStatus='3'";
                SSQL += " Union All";
                //ESL
                SSQL += " Select 0 Present,0 Hrs,0 Half,0 WHPresent,0 WHHrs,0 WHHalf,0 Absent,0 OD,0 LOP,0 EL,0 CL ,isnull(Sum(cast(TotalDays as decimal(18,2))),0) as ESL,0 H,0 WO,0 PM,0 HP,0 WOH,0 PL,0 LTA,0 ALW,0 CO,0 NW,0 WH,0 FS,0 SS,0 TS,0 OT from Leave_Register_Mst where LocCode='" + SessionLcode + "' And CompCode='" + SessionCcode + "' And LOP='ESL' And EmpNo='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                SSQL += " And CONVERT(Date,FromDate,103)>=CONVERT(Date,'" + FromDate + "',103) And CONVERT(Date,ToDate,103)<=CONVERT(Date,'" + Todate + "',103) And LeaveStatus='3'";
                SSQL += " Union ALL";
                //H
                SSQL += " Select 0 Present,0 Hrs,0 Half,0 WHPresent,0 WHHrs,0 WHHalf,0 Absent,0 OD,0 LOP,0 EL,0 CL ,0 ESL,Count(NFHDate) As H,0 WO,0 PM,0 HP,0 WOH,0 PL,0 LTA,0 ALW,0 CO,0 NW,0 WH,0 FS,0 SS,0 TS,0 OT from NFH_Mst Where LocCode='" + SessionLcode + "' And CompCode='" + SessionCcode + "'";
                SSQL += " And CONVERT(Date,NFHDate,103)>=CONVERT(Date,'" + FromDate + "',103) And CONVERT(Date,NFHDate,103)<=CONVERT(Date,'" + Todate + "',103)";
                SSQL += " Union ALL";
                //WO
                SSQL += " Select 0 Present,0 Hrs,0 Half,0 WHPresent,0 WHHrs,0 WHHalf,0 Absent,0 OD,0 LOP,0 EL,0 CL ,0 ESL,0 H,Count(*) As WO,0 PM,0 HP,0 WOH,0 PL,0 LTA,0 ALW,0 CO,0 NW,0 WH,0 FS,0 SS,0 TS,0 OT from LogTime_Days where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And  upper(DATENAME(weekday,Attn_Date))=upper('" + dt.Rows[i]["Weekoff"].ToString() + "') and ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                SSQL += " And CONVERT(Date,Attn_Date_Str,103)>=CONVERT(Date,'" + FromDate + "',103) And CONVERT(Date,Attn_Date_Str,103)<=CONVERT(Date,'" + Todate + "',103)";
                SSQL += " Union ALL";
                //PM
                SSQL += " Select 0 Present,0 Hrs,0 Half,0 WHPresent,0 WHHrs,0 WHHalf,0 Absent,0 OD,0 LOP,0 EL,0 CL ,0 ESL,0 H,0 WO,Sum(PerMin) as PM,0 HP,0 WOH,0 PL,0 LTA,0 ALW,0 CO,0 NW,0 WH,0 FS,0 SS,0 TS,0 OT from MstPermission Where Lcode='" + SessionLcode + "' And Ccode='" + SessionCcode + "' And EmpNo='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                SSQL += " And CONVERT(Date,FDate,103)>=CONVERT(Date,'" + FromDate + "',103) And CONVERT(Date,TDate,103)<=CONVERT(Date,'" + Todate + "',103)";
                SSQL += " Union ALL";
                //HP
                SSQL += " Select 0 Present,0 Hrs,0 Half,0 WHPresent,0 WHHrs,0 WHHalf,0 Absent,0 OD,0 LOP,0 EL,0 CL ,0 ESL,0 H,0 WO,0 PM,isnull(Sum(Present),0) As HP,0 WOH,0 PL,0 LTA,0 ALW,0 CO,0 NW,0 WH,0 FS,0 SS,0 TS,0 OT from LogTime_Days where Present='1.0' And Attn_Status='HP' and LocCode='" + SessionLcode + "' And CompCode='" + SessionCcode + "' And ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                SSQL += " And CONVERT(Date,Attn_Date_Str,103)>=CONVERT(Date,'" + FromDate + "',103) And CONVERT(Date,Attn_Date_Str,103)<=CONVERT(Date,'" + Todate + "',103)";
                SSQL += " UNION ALL";
                //WOH
                SSQL += " Select 0 Present,0 Hrs,0 Half,0 WHPresent,0 WHHrs,0 WHHalf,0 Absent,0 OD,0 LOP,0 EL,0 CL ,0 ESL,0 H,0 WO,0 PM,0 HP,isnull(Sum(cast(Days as decimal(18,2))),0) As WOH,0 PL,0 LTA,0 ALW,0 CO,0 NW,0 WH,0 FS,0 SS,0 TS,0 OT from OnDuty_Mst where LocCode='" + SessionLcode + "' And CompCode='" + SessionCcode + "' And WorkType='Work On Holiday' And TokenNo='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                SSQL += " And CONVERT(Date,ONDutyFromDate,103)>=CONVERT(Date,'" + FromDate + "',103) And CONVERT(Date,ONDutyToDate,103)<=CONVERT(Date,'" + Todate + "',103) And Status='3'";
                SSQL += " UNION ALL";
                //PL
                SSQL += " Select 0 Present,0 Hrs,0 Half,0 WHPresent,0 WHHrs,0 WHHalf,0 Absent,0 OD,0 LOP,0 EL,0 CL ,0 ESL,0 H,0 WO,0 PM,0 HP,0 WOH,isnull(Sum(cast(TotalDays as decimal(18,2))),0) As PL,0 LTA,0 ALW,0 CO,0 NW,0 WH,0 FS,0 SS,0 TS,0 OT from Leave_Register_Mst where LocCode='" + SessionLcode + "' And CompCode='" + SessionCcode + "' And LOP='PL' And EmpNo='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                SSQL += " And CONVERT(Date,FromDate,103)>=CONVERT(Date,'" + FromDate + "',103) And CONVERT(Date,ToDate,103)<=CONVERT(Date,'" + Todate + "',103) And LeaveStatus='3'";
                SSQL += " UNION ALL";
                //LTA
                SSQL += " Select 0 Present,0 Hrs,0 Half,0 WHPresent,0 WHHrs,0 WHHalf,0 Absent,0 OD,0 LOP,0 EL,0 CL ,0 ESL,0 H,0 WO,0 PM,0 HP,0 WOH,0 PL,isnull(Sum(cast(TotalDays as decimal(18,2))),0) As LTA,0 ALW,0 CO,0 NW,0 WH,0 FS,0 SS,0 TS,0 OT from Leave_Register_Mst where LocCode='" + SessionLcode + "' And CompCode='" + SessionCcode + "' And LOP='LTA' And EmpNo='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                SSQL += " And CONVERT(Date,FromDate,103)>=CONVERT(Date,'" + FromDate + "',103) And CONVERT(Date,ToDate,103)<=CONVERT(Date,'" + Todate + "',103) And LeaveStatus='3'";
                SSQL += " UNION ALL";
                //ALW
                SSQL += " Select 0 Present,0 Hrs,0 Half,0 WHPresent,0 WHHrs,0 WHHalf,0 Absent,0 OD,0 LOP,0 EL,0 CL ,0 ESL,0 H,0 WO,0 PM,0 HP,0 WOH,0 PL,0 LTA,isnull(Sum(cast(TotalDays as decimal(18,2))),0) As ALW,0 CO,0 NW,0 WH,0 FS,0 SS,0 TS,0 OT from Leave_Register_Mst where LocCode='" + SessionLcode + "' And CompCode='" + SessionCcode + "' And LOP='ALW' And EmpNo='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                SSQL += " And CONVERT(Date,FromDate,103)>=CONVERT(Date,'" + FromDate + "',103) And CONVERT(Date,ToDate,103)<=CONVERT(Date,'" + Todate + "',103) And LeaveStatus='3'";
                SSQL += " UNION ALL";
                //CO
                SSQL += " Select 0 Present,0 Hrs,0 Half,0 WHPresent,0 WHHrs,0 WHHalf,0 Absent,0 OD,0 LOP,0 EL,0 CL ,0 ESL,0 H,0 WO,0 PM,0 HP,0 WOH,0 PL,0 LTA,0 ALW,isnull(Sum(cast(TotalDays as decimal(18,2))),0) As CO,0 NW,0 WH,0 FS,0 SS,0 TS,0 OT from Leave_Register_Mst where LocCode='" + SessionLcode + "' And CompCode='" + SessionCcode + "' And LOP='CO' And EmpNo='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                SSQL += " And CONVERT(Date,FromDate,103)>=CONVERT(Date,'" + FromDate + "',103) And CONVERT(Date,ToDate,103)<=CONVERT(Date,'" + Todate + "',103) And LeaveStatus='3'";
                SSQL += " Union ALL";
                //NW
                SSQL += " Select 0 Present,0 Hrs,0 Half,0 WHPresent,0 WHHrs,0 WHHalf,0 Absent,0 OD,0 LOP,0 EL,0 CL,0 ESL,0 H,0 WO,0 PM,0 HP,0 WOH,0 PL,0 LTA,0 ALW,0 CO,isnull(Sum(Cast(TakenHours as decimal(18,2))),0) As NW,0 WH,0 FS,0 SS,0 TS,0 OT from LogTime_Days where Attn_Status='NW' and LocCode='" + SessionLcode + "' And CompCode='" + SessionCcode + "' And ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                SSQL += " And CONVERT(Date,Attn_Date_Str,103)>=CONVERT(Date,'" + FromDate + "',103) And CONVERT(Date,Attn_Date_Str,103)<=CONVERT(Date,'" + Todate + "',103)";
                SSQL += " Union ALL";
                //WH
                SSQL += " Select 0 Present,0 Hrs,0 Half,0 WHPresent,0 WHHrs,0 WHHalf,0 Absent,0 OD,0 LOP,0 EL,0 CL,0 ESL,0 H,0 WO,0 PM,0 HP,0 WOH,0 PL,0 LTA,0 ALW,0 CO,0 NW,isnull(Sum(Cast(TakenHours as decimal(18,2))),0) As WH,0 FS,0 SS,0 TS,0 OT  from LogTime_Days where Attn_Status='WH' and LocCode='" + SessionLcode + "' And CompCode='" + SessionCcode + "' And ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                SSQL += " And CONVERT(Date,Attn_Date_Str,103)>=CONVERT(Date,'" + FromDate + "',103) And CONVERT(Date,Attn_Date_Str,103)<=CONVERT(Date,'" + Todate + "',103)";
                SSQL += " UNION ALL";
                //FS
                SSQL += " Select 0 Present,0 Hrs,0 Half,0 WHPresent,0 WHHrs,0 WHHalf,0 Absent,0 OD,0 LOP,0 EL,0 CL ,0 ESL,0 H,0 WO,0 PM,0 HP,0 WOH,0 PL,0 LTA,0 ALW,0 CO,0 NW,0 WH,isnull(SUM(Present),0) As FS,0 SS,0 TS,0 OT from LogTime_Days where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And (Present='1.0' or Present='0.5') And (Shift='GENERAL' Or Shift='SHIFT1' Or Shift='SHIFT4') and ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                SSQL += " And CONVERT(Date,Attn_Date_Str,103)>=CONVERT(Date,'" + FromDate + "',103) And CONVERT(Date,Attn_Date_Str,103)<=CONVERT(Date,'" + Todate + "',103)";
                SSQL += " UNION ALL";
                //SS
                SSQL += " Select 0 Present,0 Hrs,0 Half,0 WHPresent,0 WHHrs,0 WHHalf,0 Absent,0 OD,0 LOP,0 EL,0 CL ,0 ESL,0 H,0 WO,0 PM,0 HP,0 WOH,0 PL,0 LTA,0 ALW,0 CO,0 NW,0 WH,0 FS,isnull(SUM(Present),0) As SS,0 TS,0 OT from LogTime_Days where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And (Present='1.0' or Present='0.5') And (Shift='SHIFT2') and ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                SSQL += " And CONVERT(Date,Attn_Date_Str,103)>=CONVERT(Date,'" + FromDate + "',103) And CONVERT(Date,Attn_Date_Str,103)<=CONVERT(Date,'" + Todate + "',103)";
                SSQL += " UNION ALL";
                //SS
                SSQL += " Select 0 Present,0 Hrs,0 Half,0 WHPresent,0 WHHrs,0 WHHalf,0 Absent,0 OD,0 LOP,0 EL,0 CL ,0 ESL,0 H,0 WO,0 PM,0 HP,0 WOH,0 PL,0 LTA,0 ALW,0 CO,0 NW,0 WH,0 FS,0 SS,isnull(SUM(Present),0) As TS,0 OT from LogTime_Days where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And (Present='1.0' or Present='0.5') And (Shift='SHIFT3' or Shift='SHIFT5') and ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                SSQL += " And CONVERT(Date,Attn_Date_Str,103)>=CONVERT(Date,'" + FromDate + "',103) And CONVERT(Date,Attn_Date_Str,103)<=CONVERT(Date,'" + Todate + "',103)";
                SSQL += " UNION ALL";
                //OT
                SSQL += " Select 0 Present,0 Hrs,0 Half,0 WHPresent,0 WHHrs,0 WHHalf,0 Absent,0 OD,0 LOP,0 EL,0 CL ,0 ESL,0 H,0 WO,0 PM,0 HP,0 WOH,0 PL,0 LTA,0 ALW,0 CO,0 NW,0 WH,0 FS,0 SS,0 TS,isnull(SUM(cast(OTHrs as decimal(18,2))),0) As OT from OTHours where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "'  and TokenNo='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                SSQL += " And CONVERT(Date,TranDate,103)>=CONVERT(Date,'" + FromDate + "',103) And CONVERT(Date,TranDate,103)<=CONVERT(Date,'" + Todate + "',103)";
                SSQL += " ) A ";
                Payroll_DS = objdata.RptEmployeeMultipleDetails(SSQL);
                if (Payroll_DS.Rows.Count > 0)
                {

                    decimal Present = Convert.ToDecimal(Payroll_DS.Rows[0]["Present"]) + Convert.ToDecimal(Payroll_DS.Rows[0]["PresentHrs"]);
                    decimal WHPresent = Convert.ToDecimal(Payroll_DS.Rows[0]["WHPresent"]) + Convert.ToDecimal(Payroll_DS.Rows[0]["WHPresentHrs"]);


                    AutoDTable.Rows[i]["P"] = Present;
                    AutoDTable.Rows[i]["WP"] = WHPresent;
                    AutoDTable.Rows[i]["FS"] = Payroll_DS.Rows[0]["FS"];
                    AutoDTable.Rows[i]["SS"] = Payroll_DS.Rows[0]["SS"];
                    AutoDTable.Rows[i]["TS"] = Payroll_DS.Rows[0]["TS"];
                    //AutoDTable.Rows[i]["TT"] = Payroll_DS.Rows[0]["Present"];
                    AutoDTable.Rows[i]["OD"] = Payroll_DS.Rows[0]["OD"];

                    AutoDTable.Rows[i]["CO"] = Payroll_DS.Rows[0]["CO"];
                    AutoDTable.Rows[i]["EL"] = Payroll_DS.Rows[0]["EL"];
                    AutoDTable.Rows[i]["CL"] = Payroll_DS.Rows[0]["CL"];

                    decimal Absent = Convert.ToDecimal(Payroll_DS.Rows[0]["CO"]) + Convert.ToDecimal(Payroll_DS.Rows[0]["ESL"]) + Convert.ToDecimal(Payroll_DS.Rows[0]["WOH"]) + Convert.ToDecimal(Payroll_DS.Rows[0]["LOP"]) + Convert.ToDecimal(Payroll_DS.Rows[0]["PL"]) + Convert.ToDecimal(Payroll_DS.Rows[0]["LTA"]) + Convert.ToDecimal(Payroll_DS.Rows[0]["ALW"]) + Convert.ToDecimal(Payroll_DS.Rows[0]["EL"]);


                    Absent = Convert.ToDecimal(Payroll_DS.Rows[0]["Absent"]) - Absent;
                    AutoDTable.Rows[i]["A"] = Absent;
                    AutoDTable.Rows[i]["ESL"] = Payroll_DS.Rows[0]["ESL"];
                    AutoDTable.Rows[i]["H"] = Payroll_DS.Rows[0]["H"];
                    AutoDTable.Rows[i]["WO"] = Payroll_DS.Rows[0]["WO"];
                    AutoDTable.Rows[i]["PM"] = Payroll_DS.Rows[0]["PM"];
                    AutoDTable.Rows[i]["HP"] = Payroll_DS.Rows[0]["HP"];
                    AutoDTable.Rows[i]["WOH"] = Payroll_DS.Rows[0]["WOH"];
                    AutoDTable.Rows[i]["LOP"] = Payroll_DS.Rows[0]["LOP"];
                    AutoDTable.Rows[i]["OTH"] = Payroll_DS.Rows[0]["OT"];
                    AutoDTable.Rows[i]["PL"] = Payroll_DS.Rows[0]["PL"];
                    AutoDTable.Rows[i]["LTA"] = Payroll_DS.Rows[0]["LTA"];
                    AutoDTable.Rows[i]["ALW"] = Payroll_DS.Rows[0]["ALW"];
                    AutoDTable.Rows[i]["NW"] = Payroll_DS.Rows[0]["NW"];

                }
            }
        }

        if (AutoDTable.Rows.Count != 0)
        {
            grid.DataSource = AutoDTable;
            grid.DataBind();

            string attachment = "attachment;filename=Payroll_Attn_" + Convert.ToDateTime(DateTime.Now).ToString("mmss") + ".xls";

            Response.ClearContent();

            Response.AddHeader("content-disposition", attachment);
            Response.ContentType = "application/ms-excel";
            grid.HeaderStyle.Font.Bold = true;
            System.IO.StringWriter stw = new System.IO.StringWriter();
            HtmlTextWriter htextw = new HtmlTextWriter(stw);
            grid.RenderControl(htextw);
            Response.Write("<table>");
            Response.Write("<tr Font-Bold='true' align='center'>");
            Response.Write("<td colspan='8' align ='center'>");
            Response.Write("<a style=\"font-weight:bold\">PREMIER LIMITED</a>");
            Response.Write("-");
            Response.Write("<a style=\"font-weight:bold\">" + Session["Lcode"].ToString() + "</a>");
            Response.Write("</td>");
            Response.Write("</tr>");
            Response.Write("<tr Font-Bold='true' align='center'>");
            Response.Write("<td colspan='8' align ='center'>");
            Response.Write("<a style=\"font-weight:bold\">AbsentReport -" + Session["Lcode"].ToString() + "-" + FromDate + "-" + Todate + "</a>");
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

    private static string UTF8Decryption(string encryptpwd)
    {
        string decryptpwd = "0";
        BALDataAccess objdata_new = new BALDataAccess();

        string query = "Select * from Employee_Mst where MachineID_Encrypt='" + encryptpwd + "'";
        DataTable DT = new DataTable();
        DT = objdata_new.RptEmployeeMultipleDetails(query);
        if (DT.Rows.Count != 0)
        {
            decryptpwd = DT.Rows[0]["MachineID"].ToString();
        }
        else
        {
            query = "Select * from Employee_Mst_New_Emp where MachineID_Encrypt='" + encryptpwd + "'";
            DT = objdata_new.RptEmployeeMultipleDetails(query);
            if (DT.Rows.Count != 0)
            {
                decryptpwd = DT.Rows[0]["MachineID"].ToString();
            }
            else
            {
                decryptpwd = "0";
            }
        }

        //UTF8Encoding encodepwd = new UTF8Encoding();
        //Decoder Decode = encodepwd.GetDecoder();
        //byte[] todecode_byte = Convert.FromBase64String(encryptpwd);
        //int charCount = Decode.GetCharCount(todecode_byte, 0, todecode_byte.Length);
        //char[] decoded_char = new char[charCount];
        //Decode.GetChars(todecode_byte, 0, todecode_byte.Length, decoded_char, 0);
        //decryptpwd = new String(decoded_char);
        return decryptpwd;
    }
    public static string GetRandom(int Min, int Max)
    {
        System.Random Generator = new System.Random();

        return Generator.Next(Min, Max).ToString();


    }
    public static string UTF8Encryption_OLD(string password)
    {
        string strmsg = string.Empty;
        byte[] encode = new byte[password.Length];
        encode = Encoding.UTF8.GetBytes(password);
        strmsg = Convert.ToBase64String(encode);
        return strmsg;
    }

    public string UTF8Encryption(string mvarPlanText)
    {
        string cipherText = "";
        try
        {
            string passPhrase = "Altius";
            string saltValue = "info@altius.co.in";
            string hashAlgorithm = "SHA1";
            string initVector = "@1B2c3D4e5F6g7H8";
            int passwordIterations = 2;
            int keySize = 256;
            byte[] initVectorBytes = Encoding.ASCII.GetBytes(initVector);
            byte[] saltValueBytes = Encoding.ASCII.GetBytes(saltValue);
            byte[] plainTextBytes = Encoding.UTF8.GetBytes(mvarPlanText);
            PasswordDeriveBytes password = new PasswordDeriveBytes(passPhrase, saltValueBytes, hashAlgorithm, passwordIterations);
            byte[] keyBytes = password.GetBytes(keySize / 8);
            RijndaelManaged symmetricKey = new RijndaelManaged();
            symmetricKey.Mode = CipherMode.CBC;
            ICryptoTransform encryptor = symmetricKey.CreateEncryptor(keyBytes, initVectorBytes);
            MemoryStream memoryStream = new MemoryStream();
            CryptoStream cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write);
            cryptoStream.Write(plainTextBytes, 0, plainTextBytes.Length);
            cryptoStream.FlushFinalBlock();
            byte[] cipherTextBytes = memoryStream.ToArray();
            memoryStream.Close();
            cryptoStream.Close();
            cipherText = Convert.ToBase64String(cipherTextBytes);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

        return cipherText;
    }

    protected void Page_Unload(object sender, EventArgs e)
    {

    }

    private void Payroll_Attn_Sap_Upload_Format()
    {
        try
        {
            string query = "";
            string FromDate_Disp_Format = "";
            string ToDate_Disp_Format = "";
            string[] FromDate_Spilit = FromDate.ToString().Split('/');
            string[] ToDate_Spilit = Todate.ToString().Split('/');

            string date1 = FromDate;
            DateTime da1 = Convert.ToDateTime(date1.ToString());
            string UploadMonth = da1.ToString("MMMM");
            string UploadYear = da1.Year.ToString();

            FromDate_Disp_Format = FromDate_Spilit[0].ToString() + "." + FromDate_Spilit[1].ToString() + "." + FromDate_Spilit[2].ToString();
            ToDate_Disp_Format = ToDate_Spilit[0].ToString() + "." + ToDate_Spilit[1].ToString() + "." + ToDate_Spilit[2].ToString();

            DataTable DT_UP = new DataTable();
            DataTable DT_Comm = new DataTable();
            DataGrid GvExcel = new DataGrid();
            string CatName = "";
            string NFH_Eligible = "";
            string DOJ = "";
            string SubSection = "";
            //string Wages = "";

            query = " Select Unit,'" + FromDate_Disp_Format + "'[From Date],'" + ToDate_Disp_Format + "'[To Date],[Old Employee No],[AccessCard No],[SAP Code],[Name],'3000'[Working Day],";
            query = query + " [Working Days],'3033'[Working Hour],[Working Hours],'3001'[ALW Day],[ALW Days],'3002'[NFH Day],[NFH Days],'3003'[Compoff Day],[Compoff Days],";
            query = query + " '3004'[First Shift Day],[First Shift Days],'3005'[Second Shift Day],[Second Shift Days],'3006'[Third Shift Day],[Third Shift Days],";
            query = query + " '3007'[Lay off Day],'0'[LOD Days],'3008'[Lay off Hr],'0'[Lay off Hrs],'3009'[No Work Day],[No Work Days],'3010'[No Work Hr],'0'[No Work Hrs],";
            query = query + " '3011'[Absent Day],'0'[Absent Days],'3012'[Absent Hour],'0'[Absent Hours],'3013'[ESI Leave Day],[ESI Leave Days],'3014'[ESI Leave Hour],'0'[ESI Leave Hours],";
            query = query + " '3015'[Sick Leave Day],'0'[Sick Leave Days],'3016'[Casual Leave Day],[Casual Leave Days],'3017'[Accident Leave Day],'0'[Accident Leave Days],";
            query = query + " '3018'[Earned Leave Day],[Earned Leave Days],'3019'[Maternity Leave Day],'0'[Maternity Leave Days],'3020'[Personal Leave Day],[Personal Leave Days],";
            query = query + " '4585'[LTA Leave Day],'0'[LTA Leave Days],'3021'[Weekly off Day],[Weekly off Days],'3022'[LOP Day],[LOP Days],'3023'[OT Hour],[OT Hours],";
            query = query + " '3024'[On Duty Day],[On Duty Days],'3025'[Late Present Day],'0'[Late Present Days],'3026'[Holiday Present Day],[Holiday Present Days],";
            query = query + " '3027'[Permission Day],[Permission Days],'3028'[Suspension Day],'0'[Suspension Days],'3030'[ALW Hr],'0'[ALW Hrs],'3051'[LWW Day],'0'[LWW Days],";
            query = query + " '3031'[Cumulative ALW Day],'0'[Cumulative ALW Days],'3032'[Cumulative CL Day],'0'[Cumulative CL Days],'3034'[GroupB Day],'0'[GroupB Days],";
            query = query + " '3035'[GroupC Day],'0'[GroupC Days],'3036'[Cumulative Work Day],'0'[Cumulative Work Days],'3037'[Cumulative Work Hour],'0'[Cumulative Work Hours],";
            query = query + " '3038'[Cumulative Layoff Day],'0'[Cumulative Layoff Days],'3039'[Cumulative Layoff Hour],'0'[Cumulative Layoff Hours],";
            query = query + " '3040'[Cumulative NFH Day],'0'[Cumulative NFH Days],'3041'[Encashment ALW Day],'0'[Encashment ALW Days],'3042'[Cumulative LOP Day],'0'[Cumulative LOP Days],";
            query = query + " '3043'[Cumulative Absent Day],'0'[Cumulative Absent Days],'3044'[Cumulative SickLeave Day],'0'[Cumulative SickLeave Days],";
            query = query + " '3045'[Cumulative Accident Leave Day],'0'[Cumulative Accident Leave Days],'3046'[Opening Casual Leave Day],'0'[Opening Casual Leave Days],";
            query = query + " '3047'[Opening ALWLWW Day],'0'[Opening ALWLWW Days],'4580'[Opening LTA Day],'0'[Opening LTA Days],'3048'[Cumulative OnDuty Day],'0'[Cumulative OnDuty Days],";
            query = query + " '3049'[Cumulative Compoff Day],'0'[Cumulative Compoff Days],'4590'[Cumulative LTA Day],'0'[Cumulative LTA Days],'3400'[Weekly off Present Day],[Weekly off Present Days],";
            query = query + " '3401'[Weekly off Present Hour],[Weekly off Present Hours],'3402'[Weekly off Present in First Shift Day],[Weekly off Present in First Shift Days],";
            query = query + " '3403'[Weekly off Present in Second Shift Day],[Weekly off Present in Second Shift Days],'3404'[Weekly off Present in Third Shift Day],[Weekly off Present in Third Shift Days],";
            query = query + " '3405'[Weekly off Present in Group B Day],'0'[Weekly off Present in Group B Days],'3406'[Weekly off Present in Group C Day],";
            query = query + " '0'[Weekly off Present in Group C Days] From ( ";

            query = query + " Select Distinct C.Loc_Short as Unit,B.oldEmpno as [Old Employee No],B.ExistingCode as [AccessCard No],";
            query = query + " B.EmpNo as [SAP Code],B.FirstName as [Name],'0'[Working Days],'0'[Working Hours],'0'[ALW Days],";
            query = query + " '0'[NFH Days],'0'[Compoff Days],'0'[First Shift Days],'0'[Second Shift Days],'0'[Third Shift Days],";
            query = query + " '0'[No Work Days],'0'[ESI Leave Days],'0'[Casual Leave Days],'0'[Earned Leave Days],'0'[Personal Leave Days],'0'[Weekly off Days],'0'[LOP Days],";
            query = query + " '0'[OT Hours],'0'[On Duty Days],'0'[Holiday Present Days],'0'[Permission Days],'0'[Weekly off Present Days],'0'[Weekly off Present Hours],";
            query = query + " '0'[Weekly off Present in First Shift Days],'0'[Weekly off Present in Second Shift Days],'0'[Weekly off Present in Third Shift Days],'0'[Opening LTA Days],";
            query = query + " '0'[Cumulative LTA Days] From LogTime_Days A ";
            query = query + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
            query = query + " Inner join LocationMst C on A.CompCode=C.Ccode And A.LocCode=C.Lcode and B.CompCode=C.Ccode And B.LocCode=C.Lcode ";
            query = query + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' And B.CompCode='" + SessionCcode + "' ";
            query = query + " And B.LocCode='" + SessionLcode + "' And C.Ccode='" + SessionCcode + "' and C.Lcode='" + SessionLcode + "' ";
            query = query + " And (IsActive='Yes' or ";
            query = query + " (CONVERT(DATETIME,DOR,103)>= CONVERT(DATETIME,'" + Convert.ToDateTime(FromDate).ToString("dd/MM/yyyy") + "',103)";
            query = query + " And CONVERT(DATETIME,DOR,103)<= CONVERT(DATETIME,'" + Convert.ToDateTime(Todate).ToString("dd/MM/yyyy") + "',103)))";
            query = query + " And CONVERT(Date, '" + Todate + "', 103) >= CONVERT(Date, B.DOJ, 103)";

            //query = query + " and B.ExistingCode in ('23000958','23001115','23001252') ";

            if (Wages != "-Select-" && Wages != "")
            {
                query = query + " And B.Wages='" + Wages + "'  ";
            }

            if (TokenNo != "")
            {
                query = query + " and B.ExistingCode='" + TokenNo + "'";
            }

            //query = query + " and B.ExistingCode='25004993'";

            //query = query + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff)";
            //query = query + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103)";
            //query = query + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103)";
            query = query + " ) as P";
            //query = query + " where [SAP Code]='11000105'";
            query = query + " order by [SAP Code]";
            DT_UP = objdata.RptEmployeeMultipleDetails(query);

            if (DT_UP.Rows.Count != 0)
            {
                //Fill the all Value
                for (int i = 0; i < DT_UP.Rows.Count; i++)
                {
                    string EmpNo_Str = DT_UP.Rows[i]["SAP Code"].ToString();
                    string Week_Off_Present_Convert_Hours = "0";
                    string Present_Total_Work_Days = "0";
                    string Leavedays = "0";

                    string PB_Work_Days = "0";
                    string PB_WP_Work_Days = "0";
                    string PB_WP_Work_hours = "0";
                    string PB_Work_hours = "0";

                    string[] Day_H_SP;
                    string Full_Day_Str = "";

                    //check Current Month DOJ for this employee
                    DataTable DT_DOJ = new DataTable();

                    SSQL = "select CONVERT(varchar(20),DOJ,103) as DOJ from Employee_Mst where CompCode='" + SessionCcode + "' ";
                    SSQL = SSQL + " And LocCode='" + SessionLcode + "' and CONVERT(Date,DOJ,103) >= CONVERT(date,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(Date,DOJ,103) <= CONVERT(date,'" + Todate + "',103) And ExistingCode='" + EmpNo_Str + "' ";

                    DT_DOJ = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_DOJ.Rows.Count != 0)
                    {
                        string DOJ_Str = DT_DOJ.Rows[0]["DOJ"].ToString();
                        string[] DOJ_FromDate_Spilit = DOJ_Str.ToString().Split('/');
                        string DOJ_FromDate_Disp_Format = "";
                        DOJ_FromDate_Disp_Format = DOJ_FromDate_Spilit[0].ToString() + "." + DOJ_FromDate_Spilit[1].ToString() + "." + DOJ_FromDate_Spilit[2].ToString();
                        DT_UP.Rows[i]["From Date"] = DOJ_FromDate_Disp_Format;
                    }

                    //Get CatName
                    CatName = "";

                    SSQL = "Select CatName,Wages,SubSection_Name,DOJ,HolidayEligible From Employee_Mst where CompCode='" + SessionCcode + "' ";
                    SSQL = SSQL + "  And LocCode='" + SessionLcode + "' And ExistingCode ='" + EmpNo_Str + "'";

                    DataTable DT_Catn = new DataTable();

                    DT_Catn = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_Catn.Rows.Count != 0)
                    {
                        CatName = DT_Catn.Rows[0]["CatName"].ToString();
                        SubSection = DT_Catn.Rows[0]["SubSection_Name"].ToString();
                        Wages = DT_Catn.Rows[0]["Wages"].ToString();
                        DOJ = Convert.ToDateTime(DT_Catn.Rows[0]["DOJ"].ToString()).ToString("dd/MM/yyyy");
                        NFH_Eligible = DT_Catn.Rows[0]["HolidayEligible"].ToString();
                    }

                    //check OLD Employee no Empty or not
                    if (DT_UP.Rows[i]["Old Employee No"].ToString() == "")
                    {
                        DT_UP.Rows[i]["Old Employee No"] = DT_UP.Rows[i]["SAP Code"].ToString();
                    }

                    //NFH Present
                    DataTable DT_HP = new DataTable();

                    string HP_OT = "0";
                    string HP_Count = "0";

                    DataTable DT_NFH_Count = new DataTable();
                    DataTable DT_NFH_Fex = new DataTable();
                    DataTable DT_NFH_1 = new DataTable();
                    decimal NFH_count = 0;

                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A  ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Inner join NFH_Mst C on C.CompCode=A.CompCode And C.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And A.Present<>0 And A.ExistingCode='" + EmpNo_Str + "'";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) = CONVERT(datetime,C.NFHDate,103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103) ";
                    DT_HP = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_HP.Rows.Count > 0)
                    {
                        SSQL = " Select DateStr[NFH],H_Type from NFH_Mst A ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                        SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                        SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) <= CONVERT(datetime,'" + Todate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + DOJ + "',103)";

                        DT_NFH_1 = objdata.RptEmployeeMultipleDetails(SSQL);

                        for (int s = 0; s < DT_NFH_1.Rows.Count; s++)
                        {

                            if (SessionLcode == "PRECOT - A" || SessionLcode == "PRECOT - C" || SessionLcode == "PRECOT - D" || SessionLcode == "PRECOT - M")
                            {
                                SSQL = "Select Date from Fexible_NFHMst where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' ";
                                SSQL = SSQL + " And EmpNo='" + EmpNo_Str + "' ";
                                SSQL = SSQL + " And Convert(date,Date,103)=CONVERT(date,'" + Convert.ToDateTime(DT_NFH_1.Rows[s]["NFH"].ToString()).AddDays(-1).ToString("dd/MM/yyyy") + "',103)";

                                DT_NFH_Fex = objdata.RptEmployeeMultipleDetails(SSQL);

                                if (DT_NFH_Fex.Rows.Count > 0)
                                {
                                    DT_NFH_1.Rows[s]["NFH"] = DT_NFH_Fex.Rows[0]["Date"];
                                }
                            }

                            if (DT_NFH_1.Rows[s]["H_Type"].ToString() == "FH")
                            {

                                SSQL = "Select isnull(Sum(Present),'0') as Present from LogTime_Days where LocCode='" + SessionLcode + "' ";
                                SSQL += " and ExistingCode='" + EmpNo_Str + "' and Convert(date,Attn_Date_Str,105) >= convert(date,DATEADD(day,-90,Convert(date,'" + DT_NFH_1.Rows[s]["NFH"].ToString() + "',105)),105)";
                                SSQL += " And Convert(date,Attn_Date_Str,105) < Convert(date,'" + DT_NFH_1.Rows[s]["NFH"].ToString() + "',105) having isnull(Sum(Present),0)>=30";

                                DT_NFH_Count = objdata.RptEmployeeMultipleDetails(SSQL);
                            }
                            else
                            {
                                SSQL = " Select isnull(Sum(Present),'0') as Present from LogTime_Days where LocCode='" + SessionLcode + "' ";
                                SSQL += " and ExistingCode='" + EmpNo_Str + "' ";
                                SSQL += " And Convert(date,Attn_Date_Str,105) = Convert(date,'" + DT_NFH_1.Rows[s]["NFH"].ToString() + "',105) ";

                                DT_NFH_Count = objdata.RptEmployeeMultipleDetails(SSQL);
                            }

                            //if (Convert.ToDecimal(DT_NFH_Count.Rows[0]["Present"]) >= 30)

                            if (DT_NFH_Count.Rows.Count > 0)
                            {
                                DataTable DT_NFH_P = new DataTable();

                                SSQL = "Select isnull(Sum(Present),'0') as Present from LogTime_Days where LocCode='" + SessionLcode + "' and ";
                                SSQL = SSQL + " ExistingCode ='" + EmpNo_Str + "' and Present<>0 And ";
                                SSQL = SSQL + " Convert(date,Attn_Date_Str,105) = Convert(date,'" + DT_NFH_1.Rows[s]["NFH"].ToString() + "',105)";

                                DT_NFH_P = objdata.RptEmployeeMultipleDetails(SSQL);

                                if (DT_NFH_P.Rows.Count > 0)
                                {
                                    NFH_count = NFH_count + Convert.ToDecimal(DT_NFH_P.Rows[0]["Present"].ToString());
                                }
                            }

                        }

                        HP_Count = NFH_count.ToString();
                        //14032025_kavin
                        if (SubSection == "WORKER")
                        {
                            if (SessionLcode == "PRECOT - A" || SessionLcode == "PRECOT - C" || SessionLcode == "PRECOT - D" || SessionLcode == "PRECOT - M")
                            {
                                DT_UP.Rows[i]["Holiday Present Days"] = "0.00";

                                HP_OT = "0";//(Convert.ToDecimal(HP_Count) * 8).ToString();
                            }
                            else
                            {
                                DT_UP.Rows[i]["Holiday Present Days"] = HP_Count.ToString();
                            }
                        }
                        else
                        {
                            DT_UP.Rows[i]["Holiday Present Days"] = HP_Count.ToString();
                        }
                    }
                    else
                    {
                        DT_UP.Rows[i]["Holiday Present Days"] = "0.00";
                    }


                    //get Working day
                    string FD_P = "0";
                    string HD_P = "0";

                    //if (SessionLcode == "PRECOT - M" || SessionLcode == "PRECOT - K")
                    //{
                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And A.ExistingCode='" + EmpNo_Str + "'";

                    //14032025_kavin
                    if ((SessionLcode.ToString().ToUpper() == "PRECOT - B".ToString().ToUpper() && Wages == "B2") || (SubSection.ToString().ToUpper() == "PERMANENT WORKER"))
                    {
                        //SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                        SSQL = SSQL + " And A.Wh_Count !='1.0'";

                    }

                    if (SessionLcode == "PRECOT - A" || SessionLcode == "PRECOT - C" || SessionLcode == "PRECOT - D" || SessionLcode == "PRECOT - M")
                    {

                    }
                    else
                    {
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) Not in (Select CONVERT(datetime,NFHDate,105)[NFHDate] From NFH_Mst ";
                        SSQL = SSQL + " where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "')";
                    }

                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103) ";

                    DT_Comm = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_Comm.Rows.Count > 0)
                    {
                        FD_P = DT_Comm.Rows[0]["Present"].ToString();
                    }

                    string UNIT_K_M_FD = (Convert.ToDecimal(FD_P) + Convert.ToDecimal(0)).ToString();

                    Present_Total_Work_Days = (Convert.ToDecimal(UNIT_K_M_FD) - Convert.ToDecimal(0)).ToString();

                    string[] UNIT_K_M_SP = UNIT_K_M_FD.ToString().Split('.');

                    DT_UP.Rows[i]["Working Days"] = UNIT_K_M_SP[0];

                    if (Convert.ToDecimal(UNIT_K_M_SP[1].ToString()) > 0)
                    {
                        DT_UP.Rows[i]["Working Hours"] = "4";
                    }
                    else
                    {
                        DT_UP.Rows[i]["Working Hours"] = "0";
                    }



                    //All Leave Types

                    DataTable DT_LV = new DataTable();
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + EmpNo_Str + "'";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + Todate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + Todate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV.Rows.Count > 0)
                    {
                        for (int j = 0; j < DT_LV.Rows.Count; j++)
                        {
                            if (DT_LV.Rows[j]["LOP"].ToString() == "CO")
                            {
                                DT_UP.Rows[i]["Compoff Days"] = DT_LV.Rows[j]["LeaveDays"].ToString();
                            }
                            else if (DT_LV.Rows[j]["LOP"].ToString() == "CL")
                            {
                                DT_UP.Rows[i]["Casual Leave Days"] = DT_LV.Rows[j]["LeaveDays"].ToString();
                            }
                            else if (DT_LV.Rows[j]["LOP"].ToString() == "EL")
                            {
                                DT_UP.Rows[i]["Earned Leave Days"] = DT_LV.Rows[j]["LeaveDays"].ToString();
                            }
                            else if (DT_LV.Rows[j]["LOP"].ToString() == "ESL")
                            {
                                //DT_UP.Rows[i]["ESI Leave Days"] = DT_LV.Rows[j]["LeaveDays"].ToString();

                                Leavedays = DT_LV.Rows[j]["LeaveDays"].ToString();

                                Day_H_SP = Leavedays.ToString().Split('.');

                                DT_UP.Rows[i]["ESI Leave Days"] = Day_H_SP[0];


                                if (Convert.ToDecimal(Day_H_SP[1].ToString()) > 0)
                                {
                                    DT_UP.Rows[i]["ESI Leave Hours"] = "4";
                                }
                                else
                                {
                                    DT_UP.Rows[i]["ESI Leave Hours"] = "0";
                                }

                            }
                            else if (DT_LV.Rows[j]["LOP"].ToString() == "LOP")
                            {
                                DT_UP.Rows[i]["LOP Days"] = DT_LV.Rows[j]["LeaveDays"].ToString();
                            }
                            else if (DT_LV.Rows[j]["LOP"].ToString() == "PL")
                            {
                                DT_UP.Rows[i]["Personal Leave Days"] = DT_LV.Rows[j]["LeaveDays"].ToString();
                            }
                            else if (DT_LV.Rows[j]["LOP"].ToString() == "LTA")
                            {
                                DT_UP.Rows[i]["LTA Leave Days"] = DT_LV.Rows[j]["LeaveDays"].ToString();
                            }
                            else if (DT_LV.Rows[j]["LOP"].ToString() == "ALW")
                            {
                                //DT_UP.Rows[i]["ALW Days"] = DT_LV.Rows[j]["LeaveDays"].ToString();

                                Leavedays = DT_LV.Rows[j]["LeaveDays"].ToString();

                                Day_H_SP = Leavedays.ToString().Split('.');

                                DT_UP.Rows[i]["ALW Days"] = Day_H_SP[0];

                                //DT_UP.Rows[i]["ALW Hrs"] = Day_H_SP[1];

                                if (Convert.ToDecimal(Day_H_SP[1].ToString()) > 0)
                                {
                                    DT_UP.Rows[i]["ALW Hrs"] = "4";
                                }
                                else
                                {
                                    DT_UP.Rows[i]["ALW Hrs"] = "0";
                                }

                            }
                            else if (DT_LV.Rows[j]["LOP"].ToString() == "NW")
                            {
                                //DT_UP.Rows[i]["No Work Days"] = DT_LV.Rows[j]["LeaveDays"].ToString();

                                Leavedays = DT_LV.Rows[j]["LeaveDays"].ToString();

                                Day_H_SP = Leavedays.ToString().Split('.');

                                DT_UP.Rows[i]["No Work Days"] = Day_H_SP[0];

                                //DT_UP.Rows[i]["ALW Hrs"] = Day_H_SP[1];

                                if (Convert.ToDecimal(Day_H_SP[1].ToString()) > 0)
                                {
                                    DT_UP.Rows[i]["No Work Hrs"] = "4";
                                }
                                else
                                {
                                    DT_UP.Rows[i]["No Work Hrs"] = "0";
                                }


                            }
                            else if (DT_LV.Rows[j]["LOP"].ToString() == "LOD")
                            {
                                //DT_UP.Rows[i]["LOD Days"] = DT_LV.Rows[j]["LeaveDays"].ToString();

                                Leavedays = DT_LV.Rows[j]["LeaveDays"].ToString();

                                Day_H_SP = Leavedays.ToString().Split('.');

                                DT_UP.Rows[i]["LOD Days"] = Day_H_SP[0];

                                //DT_UP.Rows[i]["ALW Hrs"] = Day_H_SP[1];

                                if (Convert.ToDecimal(Day_H_SP[1].ToString()) > 0)
                                {
                                    DT_UP.Rows[i]["Lay off Hrs"] = "4";
                                }
                                else
                                {
                                    DT_UP.Rows[i]["Lay off Hrs"] = "0";
                                }

                            }
                            else if (DT_LV.Rows[j]["LOP"].ToString() == "SU")
                            {
                                DT_UP.Rows[i]["Suspension Days"] = DT_LV.Rows[j]["LeaveDays"].ToString();
                            }
                            else if (DT_LV.Rows[j]["LOP"].ToString() == "SL")
                            {
                                DT_UP.Rows[i]["Sick Leave Days"] = DT_LV.Rows[j]["LeaveDays"].ToString();
                            }
                        }
                    }

                    //Total Holiday(NFH)

                    NFH_count = 0;
                    DataTable DT_NFH = new DataTable();
                    //DataTable DT_NFH_Count = new DataTable();


                    SSQL = " Select DateStr[NFH],H_Type from NFH_Mst A ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                    SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) <= CONVERT(datetime,'" + Todate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + DOJ + "',103)";

                    DT_NFH = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_NFH.Rows.Count > 0)
                    {
                        for (int b = 0; b < DT_NFH.Rows.Count; b++)
                        {
                            if (DT_NFH.Rows[b]["H_Type"].ToString() == "FH")
                            {
                                SSQL = "Select isnull(Sum(Present),'0') as Present from LogTime_Days where LocCode='" + SessionLcode + "' and ExistingCode='" + EmpNo_Str + "' and";
                                SSQL += " Convert(date,Attn_Date_Str,105) >= convert(date,DATEADD(day,-90,Convert(date,'" + DT_NFH.Rows[b]["NFH"].ToString() + "',105)),105)";
                                SSQL += " And Convert(date,Attn_Date_Str,105) < Convert(date,'" + DT_NFH.Rows[b]["NFH"].ToString() + "',105) having isnull(Sum(Present),0)>=30";

                                DT_NFH_Count = objdata.RptEmployeeMultipleDetails(SSQL);
                            }
                            else
                            {
                                SSQL = "Select isnull(Sum(Present),'0') as Present from LogTime_Days where LocCode='" + SessionLcode + "' ";
                                SSQL = SSQL + " And ExistingCode='" + EmpNo_Str + "' ";
                                SSQL += " And Convert(date,Attn_Date_Str,105) = Convert(date,'" + DT_NFH.Rows[b]["NFH"].ToString() + "',105) ";

                                DT_NFH_Count = objdata.RptEmployeeMultipleDetails(SSQL);
                            }

                            //if (Convert.ToDecimal(DT_NFH_Count.Rows[0]["Present"]) >= 30)
                            if (DT_NFH_Count.Rows.Count > 0)
                            {
                                NFH_count++;
                            }
                        }
                        DT_UP.Rows[i]["NFH Days"] = NFH_count;// DT_NFH.Rows[0]["NFH"].ToString();

                    }
                    else
                    {
                        DT_UP.Rows[i]["NFH Days"] = "0";
                    }

                    //DataTable DT_NFH = new DataTable();
                    //SSQL = " Select Isnull(Count(*),'0')[NFH] from NFH_Mst A ";
                    //SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                    //SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                    //SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) <= CONVERT(datetime,'" + Todate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + DOJ + "',103)";
                    //DT_NFH = objdata.RptEmployeeMultipleDetails(SSQL);
                    //if (DT_NFH.Rows.Count > 0)
                    //{
                    //    if (NFH_Eligible.ToString().ToUpper() == "YES")
                    //    {
                    //        DT_UP.Rows[i]["NFH Days"] = DT_NFH.Rows[0]["NFH"].ToString();
                    //    }
                    //    else
                    //    {
                    //        DT_UP.Rows[i]["NFH Days"] = "0";
                    //    }
                    //}
                    //else
                    //{
                    //    DT_UP.Rows[i]["NFH Days"] = "0";
                    //}


                    //Leave With wages

                    DataTable DT_LWW = new DataTable();


                    //if()

                    //14032025_kavin
                    if (SessionLcode == "PRECOT - A")
                    {
                        SSQL = " Select * from Employee_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
                        SSQL = SSQL + " And IsActive='Yes' and ALWCategory in ('BALE PRESS','CONTRACT','EXT-SCHEME','FNG LOADING','LOADING',";
                        SSQL = SSQL + " 'OSP','POOL','SCHEME') And ExistingCode='" + EmpNo_Str + "'";

                        DT_LWW = objdata.RptEmployeeMultipleDetails(SSQL);
                    }
                    else if (SessionLcode == "PRECOT - B")
                    {
                        SSQL = " Select * from Employee_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
                        SSQL = SSQL + " And IsActive='Yes' and ALWCategory='FDW' And ExistingCode='" + EmpNo_Str + "' ";

                        DT_LWW = objdata.RptEmployeeMultipleDetails(SSQL);
                    }
                    else if (SessionLcode == "PRECOT - C" || SessionLcode == "PRECOT - D")
                    {
                        SSQL = " Select ExistingCode from Employee_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
                        SSQL = SSQL + " And IsActive='Yes' and ALWCategory in ('ANCILIARY','APPRENTICE','CONTRACT') And ExistingCode='" + EmpNo_Str + "' ";

                        DT_LWW = objdata.RptEmployeeMultipleDetails(SSQL);
                    }

                    if (DT_LWW.Rows.Count > 0)
                    {
                        DataTable DT_P = new DataTable();

                        SSQL = " Select Sum(P.Total)[Total] From( ";
                        SSQL = SSQL + " Select Isnull(Sum(Present),'0.00')[Total] from LogTime_Days where CompCode='" + SessionCcode + "' ";
                        SSQL = SSQL + " And LocCode='" + SessionLcode + "'  And ExistingCode='" + EmpNo_Str + "' ";
                        SSQL = SSQL + " And Convert(date,Attn_Date_Str,105)>=Convert(date,'" + FromDate + "',105) ";
                        SSQL = SSQL + " And Convert(date,Attn_Date_Str,105)<=Convert(date,'" + Todate + "',105) ";

                        SSQL = SSQL + " UNION ALL ";

                        SSQL = SSQL + " Select Isnull(Count(Attn_Status),'0.00')[Total] from LogTime_Days where CompCode='" + SessionCcode + "'";
                        SSQL = SSQL + " And LocCode='" + SessionLcode + "' and Attn_Status in ('NW','H','HP') And ExistingCode='" + EmpNo_Str + "' ";
                        SSQL = SSQL + " And Convert(date,Attn_Date_Str,105)>=Convert(date,'" + FromDate + "',105) ";
                        SSQL = SSQL + " And Convert(date,Attn_Date_Str,105)<=Convert(date,'" + Todate + "',105))P ";

                        DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (Convert.ToDecimal(DT_P.Rows[0]["Total"].ToString()) >= 20)
                        {
                            DT_UP.Rows[i]["LWW Days"] = "1";
                        }
                        else
                        {
                            DT_UP.Rows[i]["LWW Days"] = "0";
                        }
                    }
                    else
                    {
                        DT_UP.Rows[i]["LWW Days"] = "0";
                    }

                    //Total First Shift Days
                    //Full Day Present
                    DataTable DT_FS = new DataTable();
                    string FD_FS = "0";
                    string HD_FS = "0";

                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + EmpNo_Str + "'";
                    SSQL = SSQL + " And A.Shift in('GENERAL','SHIFT1','SHIFT4','No Shift') ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103) ";

                    //SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) Not in (Select CONVERT(datetime,NFHDate,105)[NFHDate] From NFH_Mst ";
                    //SSQL = SSQL + " where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "')";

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
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + EmpNo_Str + "'";
                    SSQL = SSQL + " And A.Shift in('GENERAL','SHIFT1','SHIFT4','No Shift') ";

                    //SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) Not in (Select CONVERT(datetime,NFHDate,105)[NFHDate] From NFH_Mst ";
                    //SSQL = SSQL + " where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "')";

                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103)) as P ";
                    DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_FS.Rows.Count > 0)
                    {
                        HD_FS = DT_FS.Rows[0]["Present"].ToString();
                    }

                    Day_H_SP = (Convert.ToDecimal(FD_FS) + Convert.ToDecimal(HD_FS)).ToString().Split('.');
                    DT_UP.Rows[i]["First Shift Days"] = Day_H_SP[0];

                    ////Total Second Shift Days
                    FD_FS = "0";
                    HD_FS = "0";
                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + EmpNo_Str + "' and A.Shift='SHIFT2' ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103)";
                    //SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) Not in (Select CONVERT(datetime,NFHDate,105)[NFHDate] From NFH_Mst ";
                    //SSQL = SSQL + " where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "')";

                    DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_FS.Rows.Count > 0)
                    {
                        FD_FS = DT_FS.Rows[0]["Present"].ToString();
                    }

                    //Half Day Present   
                    SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                    SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),'0.00') [Present] From (";
                    SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + EmpNo_Str + "' and A.Shift='SHIFT2' ";
                    //SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) Not in (Select CONVERT(datetime,NFHDate,105)[NFHDate] From NFH_Mst ";
                    //SSQL = SSQL + " where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "')";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103)) as P ";

                    DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_FS.Rows.Count > 0)
                    {
                        HD_FS = DT_FS.Rows[0]["Present"].ToString();
                    }
                    Day_H_SP = (Convert.ToDecimal(FD_FS) + Convert.ToDecimal(HD_FS)).ToString().Split('.');
                    DT_UP.Rows[i]["Second Shift Days"] = Day_H_SP[0];

                    //Full Day Present   
                    FD_FS = "0";
                    HD_FS = "0";
                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + EmpNo_Str + "'";
                    SSQL = SSQL + " And A.Shift in('SHIFT3','SHIFT5') ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) Not in (Select CONVERT(datetime,NFHDate,105)[NFHDate] From NFH_Mst ";
                    //SSQL = SSQL + " where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "')";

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
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + EmpNo_Str + "'";
                    SSQL = SSQL + " And A.Shift in('SHIFT3','SHIFT5') ";
                    //SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) Not in (Select CONVERT(datetime,NFHDate,105)[NFHDate] From NFH_Mst ";
                    //SSQL = SSQL + " where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "')";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103)) as P ";
                    DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_FS.Rows.Count > 0)
                    {
                        HD_FS = DT_FS.Rows[0]["Present"].ToString();
                    }
                    Day_H_SP = (Convert.ToDecimal(FD_FS) + Convert.ToDecimal(HD_FS)).ToString().Split('.');
                    DT_UP.Rows[i]["Third Shift Days"] = Day_H_SP[0];

                    //Total Absent-----------------------------------------------------

                    DataTable DT_Q_DOJ = new DataTable();

                    string FMDate_DOJ = Convert.ToDateTime(FromDate).ToString("dd/MM/yyyy");

                    SSQL = "Select * from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And EmpNo='" + EmpNo_Str + "'";
                    SSQL = SSQL + " And DATENAME(MM,DOJ)=DATENAME(MM,Convert(Date,'" + FMDate_DOJ + "',105)) And YEAR(DOJ)=YEAR(Convert(Date,'" + FMDate_DOJ + "',105))";

                    DT_Q_DOJ = objdata.RptEmployeeMultipleDetails(SSQL);

                    DataTable DT_A = new DataTable();
                    DateTime Date1_A = Convert.ToDateTime(FromDate);
                    DateTime Date2_A = Convert.ToDateTime(Todate);

                    if (DT_Q_DOJ.Rows.Count > 0)
                    {
                        Date1_A = Convert.ToDateTime(DT_Q_DOJ.Rows[0]["DOJ"].ToString());
                    }


                    int daycount_A = (int)((Date2_A - Date1_A).TotalDays);
                    int daysAdded_A = daycount_A + 1;

                    string Final_Total_Days = "0";
                    string Final_Absent_Days = "0";
                    string Total_Leave_And_OD_Days = "0";
                    string Total_Present_Days = Present_Total_Work_Days;// DT_UP.Rows[i]["Working Days"].ToString();
                    Final_Total_Days = daysAdded_A.ToString();

                    SSQL = " Select Sum(isnull(P.OD_Days,0)) as OD_Days,Sum(isnull(P.WeekOff,0)) as [WeekOff],Sum(isnull(P.LeaveDays,0)) as [LeaveDays] From (";

                    SSQL = SSQL + " Select isnull(Sum(Cast(Days as Decimal(18,2))),'0.00')[OD_Days],0[WeekOff],0[LeaveDays] from OnDuty_Mst A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.TokenNo and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3'  ";
                    SSQL = SSQL + " And A.TokenNo='" + EmpNo_Str + "' And (WorkType='OnDuty' or WorkType='ON Duty') and Days<>'0' ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + Todate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + Todate + "',103) ";

                    SSQL = SSQL + " UNION ALL";

                    SSQL = SSQL + " Select 0 [OD_Days],isnull(Count(*),0)[WeekOff],0[LeaveDays] from LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And A.ExistingCode='" + EmpNo_Str + "' ";

                    //14032025_kavin
                    if ((SessionLcode.ToString().ToUpper() == "PRECOT - B".ToString().ToUpper() && Wages == "B2") || (SubSection.ToString().ToUpper() == "PERMANENT WORKER"))
                    {

                    }
                    else
                    {
                        SSQL = SSQL + " And Present = 0 ";
                    }

                    //SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And A.Wh_Count ='1.0' ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103)";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + DOJ + "',103) ";

                    SSQL = SSQL + " UNION ALL ";

                    SSQL = SSQL + " Select 0 [OD_Days],0[WeekOff],Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' and  Loccode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And LeaveStatus='3' and ExistingCode='" + EmpNo_Str + "'  ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + Todate + "',103)  ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And LeaveType <> 'Weekly Off'";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + Todate + "',103)";

                    SSQL = SSQL + " UNION ALL ";

                    //SSQL = SSQL + " Select 0 [OD_Days],0[WeekOff],Isnull(Count(*),'0')[LeaveDays] from NFH_Mst A ";
                    //SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                    //SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                    //SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) <= CONVERT(datetime,'" + Todate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + DOJ + "',103)";


                    SSQL = SSQL + " Select 0 [OD_Days],0[WeekOff],isnull(Count(*),0)[LeaveDays] from LogTime_Days A ";
                    SSQL = SSQL + " Inner join NFH_Mst B on B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105)= CONVERT(datetime,B.NFHDate,103) ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And A.ExistingCode='" + EmpNo_Str + "' ";

                    //14032025_kavin
                    if ((SessionLcode.ToString().ToUpper() == "PRECOT - B".ToString().ToUpper() && Wages == "B2") || (SubSection.ToString().ToUpper() == "PERMANENT WORKER"))
                    {

                    }
                    else
                    {
                        SSQL = SSQL + " And Present = 0 ";
                    }

                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103)";
                    SSQL = SSQL + " And CONVERT(datetime,B.NFHDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                    SSQL = SSQL + " And CONVERT(datetime,B.NFHDate,105) <= CONVERT(datetime,'" + Todate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + DOJ + "',103) ";

                    SSQL = SSQL + " )P ";

                    DT_A = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_A.Rows.Count > 0)
                    {
                        Total_Leave_And_OD_Days = (Convert.ToDecimal(DT_A.Rows[0]["LeaveDays"].ToString()) + Convert.ToDecimal(DT_A.Rows[0]["OD_Days"].ToString())).ToString();
                        Total_Leave_And_OD_Days = (Convert.ToDecimal(Total_Leave_And_OD_Days) + Convert.ToDecimal(DT_A.Rows[0]["WeekOff"].ToString())).ToString();
                    }
                    Final_Absent_Days = (Convert.ToDecimal(Final_Total_Days) - (Convert.ToDecimal(Total_Leave_And_OD_Days) + Convert.ToDecimal(Total_Present_Days))).ToString();
                    if (Convert.ToDecimal(Final_Absent_Days) <= 0)
                    {
                        Final_Absent_Days = "0.0";
                    }

                    string[] absent_days_spilit;
                    absent_days_spilit = Final_Absent_Days.ToString().Split('.');
                    DT_UP.Rows[i]["Absent Days"] = absent_days_spilit[0].ToString();// Final_Absent_Days;                   

                    //Day_H_SP = Present_Total_Work_Days.ToString().Split('.');

                    //DT_UP.Rows[i]["Absent Days"] = Day_H_SP[0];

                    //DT_UP.Rows[i]["ALW Hrs"] = Day_H_SP[1];

                    if (Convert.ToDecimal(absent_days_spilit[1].ToString()) > 0)
                    {
                        DT_UP.Rows[i]["Absent Hours"] = "4";
                    }
                    else
                    {
                        DT_UP.Rows[i]["Absent Hours"] = "0";
                    }

                    //Total Week off Count
                    DataTable DT_WO = new DataTable();

                    if (SessionLcode == "PRECOT - A" || SessionLcode == "PRECOT - C" || SessionLcode == "PRECOT - D" || SessionLcode == "PRECOT - M")
                    {
                        SSQL = " Select isnull(Count(*),0)[WeekOff] from LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                        SSQL = SSQL + " And A.ExistingCode='" + EmpNo_Str + "' ";
                        //SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                        SSQL = SSQL + " And A.Wh_Count ='1.0' ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103)";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + DOJ + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) Not in (Select CONVERT(datetime,NFHDate,105)[NFHDate] From NFH_Mst ";
                        SSQL = SSQL + " where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And CONVERT(datetime,NFHDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,NFHDate,105) <= CONVERT(datetime,'" + Todate + "',103)";
                        SSQL = SSQL + " And CONVERT(datetime,NFHDate,105) >= CONVERT(datetime,'" + DOJ + "',103)";
                        SSQL = SSQL + " And CONVERT(datetime,NFHDate,105) Not in(Select CONVERT(datetime,AlterDate,105) from Fexible_NFHMst ";
                        SSQL = SSQL + " Where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' And EmpNo='" + EmpNo_Str + "'";
                        SSQL = SSQL + " And CONVERT(datetime,AlterDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                        SSQL = SSQL + " And CONVERT(datetime,AlterDate,105) <= CONVERT(datetime,'" + Todate + "',103)";
                        SSQL = SSQL + " And CONVERT(datetime,AlterDate,105) >= CONVERT(datetime,'" + DOJ + "',103)))";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) Not in (Select CONVERT(datetime,Date,105)[NFHDate] From Fexible_NFHMst";
                        SSQL = SSQL + " where CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And CONVERT(datetime,AlterDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                        SSQL = SSQL + " And CONVERT(datetime,AlterDate,105) <= CONVERT(datetime,'" + Todate + "',103)";
                        SSQL = SSQL + " And CONVERT(datetime,AlterDate,105) >= CONVERT(datetime,'" + DOJ + "',103))";
                    }
                    else
                    {
                        SSQL = " Select isnull(Count(*),0)[WeekOff] from LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                        SSQL = SSQL + " And A.ExistingCode='" + EmpNo_Str + "' ";
                        //SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                        SSQL = SSQL + " And A.Wh_Count ='1.0' ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103)";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + DOJ + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) Not in (Select CONVERT(datetime,NFHDate,105)[NFHDate] From NFH_Mst ";
                        SSQL = SSQL + " where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And CONVERT(datetime,NFHDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,NFHDate,105) <= CONVERT(datetime,'" + Todate + "',103)";
                        SSQL = SSQL + " And CONVERT(datetime,NFHDate,105) >= CONVERT(datetime,'" + DOJ + "',103)) ";
                    }
                    DT_WO = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_WO.Rows.Count > 0)
                    {
                        DT_UP.Rows[i]["Weekly off Days"] = DT_WO.Rows[0]["WeekOff"].ToString();
                    }
                    else
                    {
                        DT_UP.Rows[i]["Weekly off Days"] = "0.00";
                    }

                    //Total OT Hours

                    DataTable DT_OT = new DataTable();
                    SSQL = " Select Isnull(Sum(Cast(OTHrs as decimal(18,2))),'0.00') + " + Convert.ToDecimal(HP_OT) + "[OT_Hr] from OTHours   ";
                    SSQL = SSQL + " where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "' And Status='3' And TokenNo='" + EmpNo_Str + "' ";
                    SSQL = SSQL + " And CONVERT(datetime,TranDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,TranDate,105) <= CONVERT(datetime,'" + Todate + "',103) ";

                    DT_OT = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_OT.Rows.Count > 0)
                    {
                        DT_UP.Rows[i]["OT Hours"] = DT_OT.Rows[0]["OT_Hr"].ToString();
                    }
                    else
                    {
                        DT_UP.Rows[i]["OT Hours"] = "0.00";
                    }

                    //Total Extra Hours
                    string Extra_Hours = "0";
                    DataTable DT_EH = new DataTable();
                    SSQL = " Select isnull(Sum(Cast(Total_hrs as Decimal(18,2))),'0.00')[OD_Days] from OnDuty_Mst A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.TokenNo and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3'  ";
                    SSQL = SSQL + " And A.TokenNo='" + EmpNo_Str + "' And WorkType='Extra Hours' and Days <> '0'";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + Todate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + Todate + "',103) ";

                    DT_EH = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_EH.Rows.Count > 0)
                    {
                        Extra_Hours = DT_EH.Rows[0]["OD_Days"].ToString();
                    }
                    else
                    {
                        Extra_Hours = "0";
                    }

                    Extra_Hours = (Convert.ToDecimal(DT_UP.Rows[i]["OT Hours"]) + Convert.ToDecimal(Extra_Hours)).ToString();
                    Extra_Hours = (Math.Round(Convert.ToDecimal(Extra_Hours), 2, MidpointRounding.AwayFromZero)).ToString();

                    DT_UP.Rows[i]["OT Hours"] = Extra_Hours;

                    //Total ON Duty Days
                    DataTable DT_OD = new DataTable();
                    SSQL = " Select isnull(Sum(Cast(Days as Decimal(18,2))),'0.00')[OD_Days] from OnDuty_Mst A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.TokenNo and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3'  ";
                    SSQL = SSQL + " And A.TokenNo='" + EmpNo_Str + "' And (WorkType='OnDuty' or WorkType='ON Duty') and Days <> '0'";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + Todate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + Todate + "',103) ";

                    DT_OD = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_OD.Rows.Count > 0)
                    {
                        DT_UP.Rows[i]["On Duty Days"] = DT_OD.Rows[0]["OD_Days"].ToString();
                    }
                    else
                    {
                        DT_UP.Rows[i]["On Duty Days"] = "0";
                    }



                    //Total Permission

                    DataTable DT_PM = new DataTable();
                    SSQL = " Select Isnull(Count(Permin),'0.00')[Permission] from MstPermission ";
                    SSQL = SSQL + " Where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "'  And Status='3' ";
                    SSQL = SSQL + " And EmpNo='" + EmpNo_Str + "'";
                    SSQL = SSQL + " And CONVERT(datetime,FDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,FDate,105) <= CONVERT(datetime,'" + Todate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,TDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,TDate,105) <= CONVERT(datetime,'" + Todate + "',103) ";
                    DT_PM = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_PM.Rows.Count > 0)
                    {
                        DT_UP.Rows[i]["Permission Days"] = DT_PM.Rows[0]["Permission"].ToString();
                    }
                    else
                    {
                        DT_UP.Rows[i]["Permission Days"] = "0.00";
                    }

                    //CL Opening
                    query = "Select isnull(Sum(Add_Days),0) as L_OP from CL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    query = query + " And Trans_Type='Opening' And EmpNo='" + EmpNo_Str + "' and EL_Year='" + UploadYear + "' ";
                    DT_Comm = objdata.RptEmployeeMultipleDetails(query);
                    if (DT_Comm.Rows.Count != 0)
                    {
                        DT_UP.Rows[i]["Opening Casual Leave Days"] = DT_Comm.Rows[0]["L_OP"].ToString();
                    }
                    else
                    {
                        DT_UP.Rows[i]["Opening Casual Leave Days"] = "0";
                    }

                    //ALW Opening
                    query = "Select isnull(Sum(Add_Days),0) as L_OP from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And ";
                    query = query + " LocCode='" + SessionLcode + "' And LeaveType='ALW Leave' And Trans_Type='Opening' And EmpNo='" + EmpNo_Str + "'";
                    query = query + " And EL_Year='" + UploadYear + "' ";

                    DT_Comm = objdata.RptEmployeeMultipleDetails(query);
                    if (DT_Comm.Rows.Count != 0)
                    {
                        DT_UP.Rows[i]["Opening ALWLWW Days"] = DT_Comm.Rows[0]["L_OP"].ToString();
                    }
                    else
                    {
                        DT_UP.Rows[i]["Opening ALWLWW Days"] = "0";
                    }

                    //LTA Opening
                    query = "Select isnull(Sum(Add_Days),0) as L_OP from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    query = query + " And LeaveType='LTA Leave' And Trans_Type='Opening' And EmpNo='" + EmpNo_Str + "' and EL_Year='" + UploadYear + "' ";

                    DT_Comm = objdata.RptEmployeeMultipleDetails(query);
                    if (DT_Comm.Rows.Count != 0)
                    {
                        DT_UP.Rows[i]["Opening LTA Days"] = DT_Comm.Rows[0]["L_OP"].ToString();
                    }
                    else
                    {
                        DT_UP.Rows[i]["Opening LTA Days"] = "0";
                    }

                    //Total Weekly off Present Day
                    DataTable DT_WP = new DataTable();
                    //Full Day Present   
                    FD_FS = "0";
                    HD_FS = "0";
                    Week_Off_Present_Convert_Hours = "0";

                    //if (SessionLcode == "PRECOT - M" || SessionLcode == "PRECOT - K")
                    //{
                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And A.ExistingCode='" + EmpNo_Str + "' and A.Wh_Count ='1.0' ";
                    //SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103) ";

                    DT_WP = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_WP.Rows.Count > 0)
                    {
                        FD_FS = DT_WP.Rows[0]["Present"].ToString();
                    }

                    Day_H_SP = (Convert.ToDecimal(FD_FS) + Convert.ToDecimal(0)).ToString().Split('.');
                    DT_UP.Rows[i]["Weekly off Present Days"] = "0";//Day_H_SP[0]
                    //DT_UP.Rows[i]["Weekly off Present Hours"] = Day_H_SP[1];

                    if (Convert.ToDecimal(Day_H_SP[1].ToString()) > 0)
                    {
                        DT_UP.Rows[i]["Weekly off Present Hours"] = "0";
                    }
                    else
                    {
                        DT_UP.Rows[i]["Weekly off Present Hours"] = "0";
                    }

                    //}
                    //else
                    //{
                    //    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    //    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "'";
                    //    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + EmpNo_Str + "'";
                    //    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103) ";

                    //    DT_WP = objdata.RptEmployeeMultipleDetails(SSQL);

                    //    if (DT_WP.Rows.Count > 0)
                    //    {
                    //        FD_FS = DT_WP.Rows[0]["Present"].ToString();
                    //    }

                    //    //Half Day Present
                    //    SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                    //    SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),0)[Present] From (";
                    //    SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                    //    SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                    //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "'";
                    //    SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + EmpNo_Str + "'";
                    //    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103)) as P ";

                    //    DT_WP = objdata.RptEmployeeMultipleDetails(SSQL);

                    //    if (DT_WP.Rows.Count > 0)
                    //    {
                    //        HD_FS = DT_WP.Rows[0]["Present"].ToString();
                    //    }
                    //    Day_H_SP = (Convert.ToDecimal(FD_FS) + Convert.ToDecimal(HD_FS)).ToString().Split('.');
                    //    DT_UP.Rows[i]["Weekly off Present Days"] = Day_H_SP[0];
                    //    DT_UP.Rows[i]["Weekly off Present Hours"] = Day_H_SP[1];

                    //    PB_WP_Work_Days = Day_H_SP[0].ToString();
                    //    PB_WP_Work_hours = Day_H_SP[1].ToString();
                    //}

                    Week_Off_Present_Convert_Hours = (Convert.ToDecimal(DT_UP.Rows[i]["Weekly off Present Days"].ToString()) * Convert.ToDecimal(8)).ToString();
                    Week_Off_Present_Convert_Hours = (Convert.ToDecimal(Week_Off_Present_Convert_Hours) + Convert.ToDecimal(DT_UP.Rows[i]["Weekly off Present Hours"].ToString())).ToString();

                    //Total Weekly off First Shift Present Day
                    DataTable DT_WP_FS = new DataTable();
                    //Full Day Present   
                    FD_FS = "0";
                    HD_FS = "0";
                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + EmpNo_Str + "' and A.Wh_Count ='1.0' ";
                    //SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103) ";
                    SSQL = SSQL + " And A.Shift in ('GENERAL','SHIFT1','SHIFT4','No Shift') ";
                    DT_WP_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_WP_FS.Rows.Count > 0)
                    {
                        FD_FS = DT_WP_FS.Rows[0]["Present"].ToString();
                    }

                    //Half Day Present
                    SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                    SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),0)[Present] From (";
                    SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + EmpNo_Str + "'";
                    SSQL = SSQL + " And A.Shift in ('GENERAL','SHIFT1','SHIFT4','No Shift') and A.Wh_Count ='1.0' ";
                    //SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103)) as P ";

                    DT_WP_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_WP_FS.Rows.Count > 0)
                    {
                        HD_FS = DT_WP_FS.Rows[0]["Present"].ToString();
                    }
                    Day_H_SP = (Convert.ToDecimal(FD_FS) + Convert.ToDecimal(HD_FS)).ToString().Split('.');
                    DT_UP.Rows[i]["Weekly off Present in First Shift Days"] = "0";//Day_H_SP[0]

                    //Total Weekly off Second Shift Present Day
                    DataTable DT_WP_SS = new DataTable();
                    //Full Day Present   
                    FD_FS = "0";
                    HD_FS = "0";
                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + EmpNo_Str + "' and A.Wh_Count ='1.0' ";
                    //SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103) ";
                    SSQL = SSQL + " And A.Shift='SHIFT2'";
                    DT_WP_SS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_WP_SS.Rows.Count > 0)
                    {
                        FD_FS = DT_WP_SS.Rows[0]["Present"].ToString();
                    }

                    //Half Day Present
                    SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                    SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),0)[Present] From (";
                    SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + EmpNo_Str + "'";
                    SSQL = SSQL + " And A.Shift='SHIFT2' and A.Wh_Count ='1.0' ";
                    //SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103)) as P ";

                    DT_WP_SS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_WP_SS.Rows.Count > 0)
                    {
                        HD_FS = DT_WP_SS.Rows[0]["Present"].ToString();
                    }
                    Day_H_SP = (Convert.ToDecimal(FD_FS) + Convert.ToDecimal(HD_FS)).ToString().Split('.');
                    DT_UP.Rows[i]["Weekly off Present in Second Shift Days"] = "0";//Day_H_SP[0]

                    //Total Weekly off Third Shift Present Day
                    DataTable DT_WP_TS = new DataTable();
                    //Full Day Present   
                    FD_FS = "0";
                    HD_FS = "0";
                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + EmpNo_Str + "' and A.Wh_Count ='1.0'";
                    //SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103) ";
                    SSQL = SSQL + " And A.Shift in ('SHIFT3','SHIFT5')";
                    DT_WP_TS = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_WP_TS.Rows.Count > 0)
                    {
                        FD_FS = DT_WP_TS.Rows[0]["Present"].ToString();
                    }

                    //Half Day Present
                    SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                    SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),0)[Present] From (";
                    SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + EmpNo_Str + "'";
                    SSQL = SSQL + " And A.Shift in ('SHIFT3','SHIFT5') and A.Wh_Count ='1.0'";
                    //SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103)) as P ";

                    DT_WP_TS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_WP_TS.Rows.Count > 0)
                    {
                        HD_FS = DT_WP_TS.Rows[0]["Present"].ToString();
                    }
                    Day_H_SP = (Convert.ToDecimal(FD_FS) + Convert.ToDecimal(HD_FS)).ToString().Split('.');
                    DT_UP.Rows[i]["Weekly off Present in Third Shift Days"] = "0";//Day_H_SP[0]

                    //Weekly off Present Hours add to OT Hours
                    string Final_OT_Hours = "0";


                    //14032025_kavin
                    if (CatName.ToString().ToUpper() != "STAFF" || CatName.ToString().ToUpper() != "Manager" || CatName.ToString().ToUpper() != "Officer")
                    {
                        if (SubSection.ToString().ToUpper() != "PERMANENT WORKER")
                        {
                            if (SessionLcode.ToString().ToUpper() == "PRECOT - A".ToString().ToUpper() ||
                                //SessionLcode.ToString().ToUpper() == "PRECOT - B".ToString().ToUpper() ||
                                //SessionLcode.ToString().ToUpper() == "PRECOT - M".ToString().ToUpper() ||
                                SessionLcode.ToString().ToUpper() == "PRECOT - C".ToString().ToUpper() ||
                                SessionLcode.ToString().ToUpper() == "PRECOT - D".ToString().ToUpper())
                            {
                                Final_OT_Hours = (Convert.ToDecimal(DT_UP.Rows[i]["OT Hours"].ToString()) + Convert.ToDecimal(Week_Off_Present_Convert_Hours)).ToString();
                                DT_UP.Rows[i]["OT Hours"] = Final_OT_Hours;
                            }
                        }
                    }

                    //if (SessionLcode.ToString().ToUpper() == "PRECOT - M".ToString().ToUpper())
                    //{

                    var lastDayOfMonth = DateTime.DaysInMonth(Date1_A.Year, Date1_A.Month);
                    string Fixed_Work_Days = (Convert.ToDecimal(lastDayOfMonth) - (Convert.ToDecimal(DT_UP.Rows[i]["Weekly off Days"]) + Convert.ToDecimal(DT_UP.Rows[i]["NFH Days"].ToString()) + Convert.ToDecimal(DT_UP.Rows[i]["On Duty Days"].ToString()))).ToString();
                    //string Fixed_Work_Days = "26";
                    //14032025_kavin
                    if (CatName.ToString().ToUpper() != "STAFF" || CatName.ToString().ToUpper() != "Manager" || CatName.ToString().ToUpper() != "Officer")
                    {
                        if (Convert.ToDecimal(Present_Total_Work_Days) > Convert.ToDecimal(Fixed_Work_Days))
                        {

                            string Final_Balance_Days = (Convert.ToDecimal(Present_Total_Work_Days) - Convert.ToDecimal(Fixed_Work_Days)).ToString();
                            string[] Day_H_SP1 = Final_Balance_Days.ToString().Split('.');
                            string Days_Str = Day_H_SP1[0].ToString();

                            string Hours_Str = "0";

                            if (Convert.ToDecimal(Day_H_SP1[1].ToString()) > 0)
                            {
                                Hours_Str = "4";
                            }
                            else
                            {
                                Hours_Str = "0";
                            }

                            Final_OT_Hours = (Convert.ToDecimal(Days_Str) * Convert.ToDecimal(8)).ToString();
                            Final_OT_Hours = (Convert.ToDecimal(Final_OT_Hours) + Convert.ToDecimal(Hours_Str)).ToString();
                            Final_OT_Hours = (Convert.ToDecimal(DT_UP.Rows[i]["OT Hours"].ToString()) + Convert.ToDecimal(Final_OT_Hours)).ToString();
                            //14032025_kavin
                            if (SubSection.ToString().ToUpper() == "PERMANENT WORKER" && SessionLcode.ToString().ToUpper() == "PRECOT - M".ToString().ToUpper())
                            {
                                DT_UP.Rows[i]["OT Hours"] = "0";
                            }
                            else
                            {
                                DT_UP.Rows[i]["OT Hours"] = Final_OT_Hours;
                            }

                            DT_UP.Rows[i]["Working Days"] = Fixed_Work_Days;
                            DT_UP.Rows[i]["Working Hours"] = 0;
                        }
                    }
                    //}

                    //WP Add to Present Work days.
                    //if (SessionLcode.ToString().ToUpper()== "PRECOT - B".ToString().ToUpper())
                    //{
                    //    string PB_Final_Present_Days = (Convert.ToDecimal(PB_Work_Days) + Convert.ToDecimal(PB_WP_Work_Days)).ToString();
                    //    string PB_Final_Present_Hours = (Convert.ToDecimal(PB_Work_hours) + Convert.ToDecimal(PB_WP_Work_hours)).ToString();

                    //    DT_UP.Rows[i]["Working Days"] = PB_Final_Present_Days;//Day_H_SP[0];
                    //    DT_UP.Rows[i]["Working Hours"] = PB_Final_Present_Hours;// Day_H_SP[1];

                    //}




                    //Current Month Cumulative Insert

                    SSQL = "Delete from Sap_OLD_Cum_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And EmpNo='" + EmpNo_Str + "' And Month='" + UploadMonth + "' And Attn_Year='" + UploadYear + "'";
                    objdata.RptEmployeeMultipleDetails(SSQL);

                    SSQL = "Insert Into Sap_OLD_Cum_Det(CompCode,LocCode,EmpNo,Cum_ALW_Day,Cum_CL_Day,Cum_Work_Day,Cum_Work_Hrs,Cum_LayOff_Day,";
                    SSQL = SSQL + " Cum_LayOff_Hrs,Cum_NFH_Day,Cum_LOP_Day,Cum_Absent_Day,Cum_SickLeave_Day,Cum_Accident_Day,Cum_OnDuty_Day,Cum_Compoff_Day,";
                    SSQL = SSQL + " Cum_LTA_Day,Encashment_ALW_Day,Open_Casual_Leave_Days,Opening_ALWL_Day,FromDate,ToDate,Month,Attn_Year) Values('" + SessionCcode + "',";
                    SSQL = SSQL + " '" + SessionLcode + "','" + EmpNo_Str + "','" + DT_UP.Rows[i]["ALW Days"] + "','" + DT_UP.Rows[i]["Casual Leave Days"] + "',";
                    SSQL = SSQL + " '" + DT_UP.Rows[i]["Working Days"] + "','" + DT_UP.Rows[i]["Working Hours"] + "','" + DT_UP.Rows[i]["LOD Days"] + "','" + DT_UP.Rows[i]["Lay off Hrs"] + "',";
                    SSQL = SSQL + " '" + DT_UP.Rows[i]["NFH Days"] + "','" + DT_UP.Rows[i]["LOP Days"] + "','" + DT_UP.Rows[i]["Absent Days"] + "','" + DT_UP.Rows[i]["Sick Leave Days"] + "',";
                    SSQL = SSQL + " '" + DT_UP.Rows[i]["Accident Leave Days"] + "','" + DT_UP.Rows[i]["On Duty Days"] + "','" + DT_UP.Rows[i]["Compoff Days"] + "','" + DT_UP.Rows[i]["LTA Leave Days"] + "',";
                    SSQL = SSQL + " '" + DT_UP.Rows[i]["Encashment ALW Days"] + "','" + DT_UP.Rows[i]["Opening Casual Leave Days"] + "','" + DT_UP.Rows[i]["Opening ALWLWW Days"] + "',";
                    SSQL = SSQL + " '" + FromDate + "','" + Todate + "','" + UploadMonth + "','" + UploadYear + "')";
                    objdata.RptEmployeeMultipleDetails(SSQL);

                    //All Cumulative Data Fill
                    DataTable DT_CUM = new DataTable();
                    //query = "SELECT Cum_ALW_Day,Cum_CL_Day,Cum_Work_Day,Cum_Work_Hrs,Cum_LayOff_Day,Cum_LayOff_Hrs,Cum_NFH_Day,Cum_LOP_Day,";
                    //query = query + " Cum_Absent_Day,Cum_SickLeave_Day,Cum_Accident_Day,Cum_OnDuty_Day,Cum_Compoff_Day,Cum_LTA_Day,Encashment_ALW_Day,";
                    //query = query + " Open_Casual_Leave_Days,Opening_ALWL_Day FROM Sap_OLD_Cum_Det ";
                    //query = query + " where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And EmpNo='" + EmpNo_Str + "'";
                    query = "SELECT isnull(Sum(Cum_ALW_Day),0) as Cum_ALW_Day,isnull(Sum(Cum_CL_Day),0) as Cum_CL_Day,isnull(Sum(Cum_Work_Day),0) as Cum_Work_Day,";
                    query = query + " isnull(Sum(Cum_Work_Hrs),0) as Cum_Work_Hrs,isnull(Sum(Cum_LayOff_Day),0) as Cum_LayOff_Day,Isnull(Sum(Cum_LayOff_Hrs),0) as Cum_LayOff_Hrs,";
                    query = query + " Isnull(sum(Cum_NFH_Day),0) as Cum_NFH_Day,Isnull(sum(Cum_LOP_Day),0) as Cum_LOP_Day,Isnull(Sum(Cum_Absent_Day),0) as Cum_Absent_Day,";
                    query = query + " Isnull(sum(Cum_SickLeave_Day),0) as Cum_SickLeave_Day,Isnull(sum(Cum_Accident_Day),0) as Cum_Accident_Day,Isnull(Sum(Cum_OnDuty_Day),0) as Cum_OnDuty_Day,";
                    query = query + " Isnull(Sum(Cum_Compoff_Day),0) as Cum_Compoff_Day,Isnull(Sum(Cum_LTA_Day),0) as Cum_LTA_Day,isnull(sum(Encashment_ALW_Day),0) as Encashment_ALW_Day,";
                    query = query + " isnull(Sum(Open_Casual_Leave_Days),0) as Open_Casual_Leave_Days,isnull(Sum(Opening_ALWL_Day),0) as Opening_ALWL_Day FROM Sap_OLD_Cum_Det";
                    query = query + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And EmpNo='" + EmpNo_Str + "'";
                    query = query + " And Attn_Year='" + UploadYear + "' And Convert(Date,FromDate,103) < Convert(Date,'" + FromDate + "',103)";
                    DT_CUM = objdata.RptEmployeeMultipleDetails(query);

                    if (DT_CUM.Rows.Count != 0)
                    {
                        DT_UP.Rows[i]["Cumulative ALW Days"] = (Convert.ToDecimal(DT_CUM.Rows[0]["Cum_ALW_Day"].ToString()) + Convert.ToDecimal(DT_UP.Rows[i]["ALW Days"].ToString())).ToString();
                        DT_UP.Rows[i]["Cumulative CL Days"] = (Convert.ToDecimal(DT_CUM.Rows[0]["Cum_CL_Day"].ToString()) + Convert.ToDecimal(DT_UP.Rows[i]["Casual Leave Days"].ToString())).ToString();

                        if ((SessionLcode == "PRECOT - A" && (CatName.ToString().ToUpper() != "STAFF" || CatName.ToString().ToUpper() != "MANAGER" || CatName.ToString().ToUpper() != "OFFICER")) || (SessionLcode == "PRECOT - C" && CatName.ToString().ToUpper() != "STAFF"))
                        {
                            DT_UP.Rows[i]["Cumulative Work Days"] = ((Convert.ToDecimal(DT_CUM.Rows[0]["Cum_Work_Day"].ToString()) + Convert.ToDecimal(DT_CUM.Rows[0]["Cum_Compoff_Day"].ToString()) + Convert.ToDecimal(DT_CUM.Rows[0]["Cum_OnDuty_Day"].ToString())) + (Convert.ToDecimal(DT_UP.Rows[i]["Working Days"].ToString()) + Convert.ToDecimal(DT_UP.Rows[i]["On Duty Days"].ToString()) + Convert.ToDecimal(DT_UP.Rows[i]["Compoff Days"].ToString()))).ToString();
                        }
                        else
                        {
                            DT_UP.Rows[i]["Cumulative Work Days"] = (Convert.ToDecimal(DT_CUM.Rows[0]["Cum_Work_Day"].ToString()) + Convert.ToDecimal(DT_UP.Rows[i]["Working Days"].ToString())).ToString();
                        }
                        DT_UP.Rows[i]["Cumulative Work Hours"] = (Convert.ToDecimal(DT_CUM.Rows[0]["Cum_Work_Hrs"].ToString()) + Convert.ToDecimal(DT_UP.Rows[i]["Working Hours"].ToString())).ToString();
                        DT_UP.Rows[i]["Cumulative Layoff Days"] = (Convert.ToDecimal(DT_CUM.Rows[0]["Cum_LayOff_Day"].ToString()) + Convert.ToDecimal(DT_UP.Rows[i]["LOD Days"].ToString())).ToString();
                        DT_UP.Rows[i]["Cumulative Layoff Hours"] = (Convert.ToDecimal(DT_CUM.Rows[0]["Cum_LayOff_Hrs"].ToString()) + Convert.ToDecimal(DT_UP.Rows[i]["Lay off Hrs"].ToString())).ToString();
                        DT_UP.Rows[i]["Cumulative NFH Days"] = (Convert.ToDecimal(DT_CUM.Rows[0]["Cum_NFH_Day"].ToString()) + Convert.ToDecimal(DT_UP.Rows[i]["NFH Days"].ToString())).ToString();
                        DT_UP.Rows[i]["Cumulative LOP Days"] = (Convert.ToDecimal(DT_CUM.Rows[0]["Cum_LOP_Day"].ToString()) + Convert.ToDecimal(DT_UP.Rows[i]["LOP Days"].ToString())).ToString();
                        DT_UP.Rows[i]["Cumulative Absent Days"] = (Convert.ToDecimal(DT_CUM.Rows[0]["Cum_Absent_Day"].ToString()) + Convert.ToDecimal(DT_UP.Rows[i]["Absent Days"].ToString())).ToString();
                        DT_UP.Rows[i]["Cumulative SickLeave Days"] = (Convert.ToDecimal(DT_CUM.Rows[0]["Cum_SickLeave_Day"].ToString()) + Convert.ToDecimal(DT_UP.Rows[i]["Sick Leave Days"].ToString())).ToString();
                        DT_UP.Rows[i]["Cumulative Accident Leave Days"] = (Convert.ToDecimal(DT_CUM.Rows[0]["Cum_Accident_Day"].ToString()) + Convert.ToDecimal(DT_UP.Rows[i]["Accident Leave Days"].ToString())).ToString();
                        DT_UP.Rows[i]["Cumulative OnDuty Days"] = (Convert.ToDecimal(DT_CUM.Rows[0]["Cum_OnDuty_Day"].ToString()) + Convert.ToDecimal(DT_UP.Rows[i]["On Duty Days"].ToString())).ToString();
                        DT_UP.Rows[i]["Cumulative Compoff Days"] = (Convert.ToDecimal(DT_CUM.Rows[0]["Cum_Compoff_Day"].ToString()) + Convert.ToDecimal(DT_UP.Rows[i]["Compoff Days"].ToString())).ToString();

                        DT_UP.Rows[i]["Cumulative LTA Days"] = (Convert.ToDecimal(DT_CUM.Rows[0]["Cum_LTA_Day"].ToString()) + Convert.ToDecimal(DT_UP.Rows[i]["LTA Leave Days"].ToString())).ToString();

                        DT_UP.Rows[i]["Encashment ALW Days"] = (Convert.ToDecimal(DT_CUM.Rows[0]["Encashment_ALW_Day"].ToString()) + Convert.ToDecimal(DT_UP.Rows[i]["Encashment ALW Days"].ToString())).ToString();
                        DT_UP.Rows[i]["Opening Casual Leave Days"] = DT_UP.Rows[i]["Opening Casual Leave Days"].ToString();//(Convert.ToDecimal(DT_CUM.Rows[0]["Open_Casual_Leave_Days"].ToString()) + Convert.ToDecimal(DT_UP.Rows[i]["Opening Casual Leave Days"].ToString())).ToString();
                        DT_UP.Rows[i]["Opening ALWLWW Days"] = DT_UP.Rows[i]["Opening ALWLWW Days"].ToString();//(Convert.ToDecimal(DT_CUM.Rows[0]["Opening_ALWL_Day"].ToString()) + Convert.ToDecimal(DT_UP.Rows[i]["Opening ALWLWW Days"].ToString())).ToString();
                    }

                    if (SessionLcode == "PRECOT - A" || SessionLcode == "PRECOT - C" || SessionLcode == "PRECOT - D")
                    {
                        Time_Card(EmpNo_Str);
                    }
                    if (SessionLcode == "PRECOT - M")
                    {
                        Time_Card_PM_Unit(EmpNo_Str);
                    }
                    

                }

                string attachment = "attachment;filename=Attendance_Sap_Upload_Format_" + Convert.ToDateTime(DateTime.Now).ToString("mmss") + ".xls";
                Response.Clear();
                Response.AddHeader("content-disposition", attachment);
                Response.ContentType = "application/ms-excel";

                GvExcel.DataSource = DT_UP;
                GvExcel.DataBind();

                GvExcel.HeaderStyle.Font.Bold = true;

                System.IO.StringWriter stw = new System.IO.StringWriter();
                HtmlTextWriter htextw = new HtmlTextWriter(stw);
                GvExcel.RenderControl(htextw);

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
        dt.Columns.Add(new DataColumn("ShiftName", typeof(string)));
        dt.Columns.Add(new DataColumn("Present", typeof(string)));
        dt.Columns.Add(new DataColumn("S1_Status", typeof(string)));
        dt.Columns.Add(new DataColumn("S2_Status", typeof(string)));
        dt.Columns.Add(new DataColumn("TimeIN", typeof(string)));
        dt.Columns.Add(new DataColumn("TimeOut", typeof(string)));

        ViewState["TimeCard"] = dt;
    }

    private void Time_Card(string TokenNo)
    {
        try
        {
            DataTable Empdata = new DataTable();

            Initial_Data_TimeCard();

            DataTable DT = new DataTable();

            DataRow dr;

            DT = (DataTable)ViewState["TimeCard"];

            SSQL = "select Designation,FirstName,DeptName,TimeIN,TimeOUT,Ist_Half_Status,IInd_Half_Status,Attn_Date_Str, ";
            SSQL = SSQL + " Shift[ShiftName],Total_Hrs From LogTime_Days ";
            SSQL = SSQL + " Where ExistingCode='" + TokenNo + "' and CONVERT(Date,Attn_Date_Str,103)>=CONVERT(Date,'" + FromDate + "',103) ";
            SSQL = SSQL + " And CONVERT(Date,Attn_Date_Str,103)<=CONVERT(Date,'" + Todate + "',103) Order by Attn_Date";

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

                        DataTable DT_SW = new DataTable();
                        string SWName = Empdata.Rows[j]["ShiftName"].ToString();

                        if (Convert.ToDecimal(Empdata.Rows[j]["Total_Hrs"].ToString()) >= 9)
                        {
                            if (SessionCcode == "PRECOT - M")
                            {
                                if (SWName == "SHIFT4")
                                {
                                    SWName = "SHIFT3";
                                }
                            }

                            SSQL = " Select StartTime,EndTime from Shift_Mst where LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " and CompCode='" + SessionCcode + "' and ShiftDesc='" + SWName + "' ";

                            DT_SW = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (Empdata.Rows[j]["IInd_Half_Status"].ToString() == "P")
                            {

                                dr["TimeIN"] = DT_SW.Rows[0]["StartTime"].ToString();
                                dr["TimeOut"] = DT_SW.Rows[0]["EndTime"].ToString();
                                dr["Present"] = "1.00";
                                dr["ShiftName"] = Empdata.Rows[j]["ShiftName"].ToString();
                            }
                            else
                            {
                                dr["TimeIN"] = "";
                                dr["TimeOut"] = "";
                                dr["Present"] = "0.00";
                                dr["ShiftName"] = "";
                            }
                        }
                        else
                        {
                            if (Empdata.Rows[j]["IInd_Half_Status"].ToString() == "P")
                            {
                                dr["TimeIN"] = Empdata.Rows[j]["TimeIN"].ToString();
                                dr["TimeOut"] = Empdata.Rows[j]["TimeOUT"].ToString();
                                dr["Present"] = "1.00";
                                dr["ShiftName"] = Empdata.Rows[j]["ShiftName"].ToString();
                            }
                            else
                            {
                                dr["TimeIN"] = "";
                                dr["TimeOut"] = "";
                                dr["Present"] = "0.00";
                                dr["ShiftName"] = "";
                            }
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
                                SSQL = SSQL + " And Convert(datetime,Attn_Date_Str,105)<Convert(datetime,'" + AttnDate + "',105)  ";
                                SSQL = SSQL + " and Present<>0 Order by Convert(datetime,Attn_Date_Str,105) Desc ";

                                DT_Shift_Prv = objdata.RptEmployeeMultipleDetails(SSQL);

                                DataTable DT_Shift = new DataTable();
                                string ShiftName = "";

                                if (DT_Shift_Prv.Rows.Count > 0)
                                {
                                    ShiftName = DT_Shift_Prv.Rows[0]["Shift"].ToString();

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
                                SSQL = SSQL + " TimeOut ='" + Final_Time_Out + "',ShiftName='" + ShiftName + "' ";
                                SSQL = SSQL + " Where Ccode='" + SessionCcode + "' and LCode='" + SessionLcode + "' and EmpNo='" + TokenNo + "'  ";
                                SSQL = SSQL + " And MONTH='" + MonthName + "' and YEAR='" + Year + "' and S1_Status Not in ('WO','H','P') ";
                                SSQL = SSQL + " And Convert(datetime,AttnDate,105) = Convert(datetime,'" + AttnDate + "',105)  ";

                                objdata.RptEmployeeMultipleDetails(SSQL);
                            }

                        }
                    }

                    //DataTable DT_TimeCard = new DataTable();

                    //SSQL = " Select EmpNo,EmpName,DeptName,Designation,AttnDate,S1_Status,S2_Status,TimeIN,TimeOut ";
                    //SSQL = SSQL + " From LogTime_Days_TimeCard where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' ";
                    //SSQL = SSQL + " And EmpNo='" + TokenNo + "' And Convert(datetime,AttnDate,105)>=Convert(datetime,'" + FromDate + "',105) ";
                    //SSQL = SSQL + " And Convert(datetime,AttnDate,105)<=Convert(datetime,'" + Todate + "',105) ";

                    //DT_TimeCard = objdata.RptEmployeeMultipleDetails(SSQL);

                    //if (DT_TimeCard.Rows.Count > 0)
                    //{
                    //    DataGrid GvExcel = new DataGrid();


                    //    GvExcel.DataSource = DT_TimeCard;
                    //    GvExcel.DataBind();

                    //    GvExcel.HeaderStyle.Font.Bold = true;


                    //    System.IO.StringWriter stw = new System.IO.StringWriter();
                    //    HtmlTextWriter htextw = new HtmlTextWriter(stw);
                    //    GvExcel.RenderControl(htextw);

                    //    Response.Write("<table>");

                    //    DataTable DT_Loc = new DataTable();

                    //    SSQL = "Select IsNull(Loc_Short,'')[LocName],IsNull(LocAddress,'')[LocAddress] from LocationMst  ";
                    //    SSQL = SSQL + " Where Ccode='" + SessionCcode + "' And LCode='" + SessionLcode + "' ";

                    //    DT_Loc = objdata.RptEmployeeMultipleDetails(SSQL);

                    //    Response.Write("<tr Font-Bold='true' align='center'>");
                    //    Response.Write("<td colspan='9'>");
                    //    Response.Write("<a style=\"font-weight:bold\"> PREMIER LIMITED - " + DT_Loc.Rows[0]["LocName"].ToString() + "</a>");
                    //    Response.Write("</td>");
                    //    Response.Write("</tr>");

                    //    Response.Write("<tr Font-Bold='true' align='center'>");
                    //    Response.Write("<td colspan='9'> <b>");
                    //    Response.Write("<a style=\"font-weight:bold\">" + DT_Loc.Rows[0]["LocAddress"].ToString() + "</a>");
                    //    Response.Write("</td>");
                    //    Response.Write("</tr>");

                    //    Response.Write("<tr Font-Bold='true' align='center'>");
                    //    Response.Write("<td colspan='9'>");
                    //    Response.Write("<a style=\"font-weight:bold\"> Attendance Report From " + FromDate + " -" + Todate + " </a>");
                    //    Response.Write("</td>");
                    //    Response.Write("</tr>");
                    //    Response.Write("</table>");

                    //    Response.Write("<table><tr></tr></table>");

                    //    Response.Write("<table>");

                    //    Response.Write("<tr Font-Bold='true' align='left'>");
                    //    Response.Write("<td><a style=\"font-weight:bold\">Name : </a ></td>");
                    //    Response.Write("<td colspan='2'><a style=\"font-weight:bold\">" + Empdata.Rows[0]["FirstName"].ToString() + " </a></td>");
                    //    Response.Write("</tr>");

                    //    Response.Write("<tr Font-Bold='true' align='left'>");
                    //    Response.Write("<td><a style=\"font-weight:bold\">Emp.Code : </a ></td>");
                    //    Response.Write("<td colspan='2'><a style=\"font-weight:bold\">" + TokenNo + " </a></td>");
                    //    Response.Write("</tr>");

                    //    Response.Write("<tr Font-Bold='true' align='left'>");
                    //    Response.Write("<td><a style=\"font-weight:bold\">Emp.Dept : </a ></td>");
                    //    Response.Write("<td colspan='1'><a style=\"font-weight:bold\">" + Empdata.Rows[0]["DeptName"].ToString() + " </a></td>");
                    //    Response.Write("<td></td>");
                    //    Response.Write("<td><a style=\"font-weight:bold\">Designation : </a ></td>");
                    //    Response.Write("<td colspan='1'><a style=\"font-weight:bold\">" + Empdata.Rows[0]["Designation"].ToString() + " </a></td>");
                    //    Response.Write("</tr></table>");

                    //    string attachment = "attachment;filename=TimeCard_Report_" + DateTime.Now.ToString("mmss") + ".xls";

                    //    Response.AddHeader("content-disposition", attachment);
                    //    Response.ContentType = "application/ms-excel";

                    //    Response.Write(stw.ToString());
                    //    Response.End();
                    //    Response.Clear();
                    //}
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

    private void Payroll_Attn_Sap_Upload_Format_New()
    {
        try
        {
            string query = "";
            string FromDate_Disp_Format = "";
            string ToDate_Disp_Format = "";
            string[] FromDate_Spilit = FromDate.ToString().Split('/');
            string[] ToDate_Spilit = Todate.ToString().Split('/');

            string date1 = FromDate;
            DateTime da1 = Convert.ToDateTime(date1.ToString());
            string UploadMonth = da1.ToString("MMMM");
            string UploadYear = da1.Year.ToString();

            FromDate_Disp_Format = FromDate_Spilit[0].ToString() + "." + FromDate_Spilit[1].ToString() + "." + FromDate_Spilit[2].ToString();
            ToDate_Disp_Format = ToDate_Spilit[0].ToString() + "." + ToDate_Spilit[1].ToString() + "." + ToDate_Spilit[2].ToString();

            DataTable DT_UP = new DataTable();
            DataTable DT_Comm = new DataTable();
            DataGrid GvExcel = new DataGrid();
            string CatName = "";
            string NFH_Eligible = "";
            string DOJ = "";
            string SubSection = "";
            //string Wages = "";

            query = " Select Unit,'" + FromDate_Disp_Format + "'[From Date],'" + ToDate_Disp_Format + "'[To Date],[Old Employee No],[AccessCard No],[SAP Code],[Name],'3000'[Working Day],";
            query = query + " [Working Days],'3033'[Working Hour],[Working Hours],'3001'[ALW Day],[ALW Days],'3002'[NFH Day],[NFH Days],'3003'[Compoff Day],[Compoff Days],";
            query = query + " '3004'[First Shift Day],[First Shift Days],'3005'[Second Shift Day],[Second Shift Days],'3006'[Third Shift Day],[Third Shift Days],";
            query = query + " '3007'[Lay off Day],'0'[LOD Days],'3008'[Lay off Hr],'0'[Lay off Hrs],'3009'[No Work Day],[No Work Days],'3010'[No Work Hr],'0'[No Work Hrs],";
            query = query + " '3011'[Absent Day],'0'[Absent Days],'3012'[Absent Hour],'0'[Absent Hours],'3013'[ESI Leave Day],[ESI Leave Days],'3014'[ESI Leave Hour],'0'[ESI Leave Hours],";
            query = query + " '3015'[Sick Leave Day],'0'[Sick Leave Days],'3016'[Casual Leave Day],[Casual Leave Days],'3017'[Accident Leave Day],'0'[Accident Leave Days],";
            query = query + " '3018'[Earned Leave Day],[Earned Leave Days],'3019'[Maternity Leave Day],'0'[Maternity Leave Days],'3020'[Personal Leave Day],[Personal Leave Days],";
            query = query + " '4585'[LTA Leave Day],'0'[LTA Leave Days],'3021'[Weekly off Day],[Weekly off Days],'3022'[LOP Day],[LOP Days],'3023'[OT Hour],[OT Hours],";
            query = query + " '3024'[On Duty Day],[On Duty Days],'3025'[Late Present Day],'0'[Late Present Days],'3026'[Holiday Present Day],[Holiday Present Days],";
            query = query + " '3027'[Permission Day],[Permission Days],'3028'[Suspension Day],'0'[Suspension Days],'3030'[ALW Hr],'0'[ALW Hrs],'3051'[LWW Day],'0'[LWW Days],";
            query = query + " '3031'[Cumulative ALW Day],'0'[Cumulative ALW Days],'3032'[Cumulative CL Day],'0'[Cumulative CL Days],'3034'[GroupB Day],'0'[GroupB Days],";
            query = query + " '3035'[GroupC Day],'0'[GroupC Days],'3036'[Cumulative Work Day],'0'[Cumulative Work Days],'3037'[Cumulative Work Hour],'0'[Cumulative Work Hours],";
            query = query + " '3038'[Cumulative Layoff Day],'0'[Cumulative Layoff Days],'3039'[Cumulative Layoff Hour],'0'[Cumulative Layoff Hours],";
            query = query + " '3040'[Cumulative NFH Day],'0'[Cumulative NFH Days],'3041'[Encashment ALW Day],'0'[Encashment ALW Days],'3042'[Cumulative LOP Day],'0'[Cumulative LOP Days],";
            query = query + " '3043'[Cumulative Absent Day],'0'[Cumulative Absent Days],'3044'[Cumulative SickLeave Day],'0'[Cumulative SickLeave Days],";
            query = query + " '3045'[Cumulative Accident Leave Day],'0'[Cumulative Accident Leave Days],'3046'[Opening Casual Leave Day],'0'[Opening Casual Leave Days],";
            query = query + " '3047'[Opening ALWLWW Day],'0'[Opening ALWLWW Days],'4580'[Opening LTA Day],'0'[Opening LTA Days],'3048'[Cumulative OnDuty Day],'0'[Cumulative OnDuty Days],";
            query = query + " '3049'[Cumulative Compoff Day],'0'[Cumulative Compoff Days],'4590'[Cumulative LTA Day],'0'[Cumulative LTA Days],'3400'[Weekly off Present Day],[Weekly off Present Days],";
            query = query + " '3401'[Weekly off Present Hour],[Weekly off Present Hours],'3402'[Weekly off Present in First Shift Day],[Weekly off Present in First Shift Days],";
            query = query + " '3403'[Weekly off Present in Second Shift Day],[Weekly off Present in Second Shift Days],'3404'[Weekly off Present in Third Shift Day],[Weekly off Present in Third Shift Days],";
            query = query + " '3405'[Weekly off Present in Group B Day],'0'[Weekly off Present in Group B Days],'3406'[Weekly off Present in Group C Day],";
            query = query + " '0'[Weekly off Present in Group C Days],'Pending' as [Status],'" + Wages + "' as Catergory From ( ";

            query = query + " Select Distinct C.Loc_Short as Unit,B.oldEmpno as [Old Employee No],B.ExistingCode as [AccessCard No],B.EmpNo as [SAP Code],B.FirstName as [Name],";
            query = query + " '0'[Working Days],'0'[Working Hours],'0'[ALW Days],'0'[NFH Days],'0'[Compoff Days],'0'[First Shift Days],'0'[Second Shift Days],'0'[Third Shift Days],";
            query = query + " '0'[No Work Days],'0'[ESI Leave Days],'0'[Casual Leave Days],'0'[Earned Leave Days],'0'[Personal Leave Days],'0'[Weekly off Days],'0'[LOP Days],";
            query = query + " '0'[OT Hours],'0'[On Duty Days],'0'[Holiday Present Days],'0'[Permission Days],'0'[Weekly off Present Days],'0'[Weekly off Present Hours],";
            query = query + " '0'[Weekly off Present in First Shift Days],'0'[Weekly off Present in Second Shift Days],'0'[Weekly off Present in Third Shift Days],'0'[Opening LTA Days],";
            query = query + " '0'[Cumulative LTA Days] From LogTime_Days A ";
            query = query + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode";
            query = query + " inner join LocationMst C on A.CompCode=C.Ccode And A.LocCode=C.Lcode and B.CompCode=C.Ccode And B.LocCode=C.Lcode";
            query = query + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' And B.CompCode='" + SessionCcode + "' ";
            query = query + " And B.IsActive='Yes' and B.LocCode='" + SessionLcode + "' And C.Ccode='" + SessionCcode + "' and C.Lcode='" + SessionLcode + "' ";
            query = query + " And CONVERT(Date, '" + Todate + "', 103) >= CONVERT(Date, B.DOJ, 103)";

            //query = query + " and B.ExistingCode in ('23000958','23001115','23001252') ";

            if (Wages != "-Select-" && Wages != "")
            {
                query = query + " And B.Wages='" + Wages + "'  ";
            }

            if (TokenNo != "")
            {
                query = query + " and B.ExistingCode='" + TokenNo + "'";
            }
            //query = query + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff)";
            //query = query + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103)";
            //query = query + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103)";
            query = query + " ) as P";
            //query = query + " where [SAP Code]='11000105'";
            query = query + " order by [SAP Code]";
            DT_UP = objdata.RptEmployeeMultipleDetails(query);

            if (DT_UP.Rows.Count != 0)
            {
                //Fill the all Value
                for (int i = 0; i < DT_UP.Rows.Count; i++)
                {
                    string EmpNo_Str = DT_UP.Rows[i]["SAP Code"].ToString();
                    string Week_Off_Present_Convert_Hours = "0";
                    string Present_Total_Work_Days = "0";
                    string Leavedays = "0";

                    string PB_Work_Days = "0";
                    string PB_WP_Work_Days = "0";
                    string PB_WP_Work_hours = "0";
                    string PB_Work_hours = "0";

                    string[] Day_H_SP;
                    string Full_Day_Str = "";

                    //check Current Month DOJ for this employee
                    DataTable DT_DOJ = new DataTable();

                    SSQL = "select CONVERT(varchar(20),DOJ,103) as DOJ from Employee_Mst where CompCode='" + SessionCcode + "' ";
                    SSQL = SSQL + " And LocCode='" + SessionLcode + "' and CONVERT(Date,DOJ,103) >= CONVERT(date,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(Date,DOJ,103) <= CONVERT(date,'" + Todate + "',103) And ExistingCode='" + EmpNo_Str + "' ";

                    DT_DOJ = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_DOJ.Rows.Count != 0)
                    {
                        string DOJ_Str = DT_DOJ.Rows[0]["DOJ"].ToString();
                        string[] DOJ_FromDate_Spilit = DOJ_Str.ToString().Split('/');
                        string DOJ_FromDate_Disp_Format = "";
                        DOJ_FromDate_Disp_Format = DOJ_FromDate_Spilit[0].ToString() + "." + DOJ_FromDate_Spilit[1].ToString() + "." + DOJ_FromDate_Spilit[2].ToString();
                        DT_UP.Rows[i]["From Date"] = DOJ_FromDate_Disp_Format;
                    }

                    //Get CatName
                    CatName = "";

                    SSQL = "Select CatName,Wages,SubSection_Name,DOJ,HolidayEligible From Employee_Mst where CompCode='" + SessionCcode + "' ";
                    SSQL = SSQL + "  And LocCode='" + SessionLcode + "' And ExistingCode ='" + EmpNo_Str + "'";

                    DataTable DT_Catn = new DataTable();

                    DT_Catn = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_Catn.Rows.Count != 0)
                    {
                        CatName = DT_Catn.Rows[0]["CatName"].ToString();
                        SubSection = DT_Catn.Rows[0]["SubSection_Name"].ToString();
                        Wages = DT_Catn.Rows[0]["Wages"].ToString();
                        DOJ = Convert.ToDateTime(DT_Catn.Rows[0]["DOJ"].ToString()).ToString("dd/MM/yyyy");
                        NFH_Eligible = DT_Catn.Rows[0]["HolidayEligible"].ToString();
                    }

                    //check OLD Employee no Empty or not
                    if (DT_UP.Rows[i]["Old Employee No"].ToString() == "")
                    {
                        DT_UP.Rows[i]["Old Employee No"] = DT_UP.Rows[i]["SAP Code"].ToString();
                    }

                    //NFH Present
                    DataTable DT_HP = new DataTable();

                    string HP_OT = "0";
                    string HP_Count = "0";

                    DataTable DT_NFH_Count = new DataTable();
                    DataTable DT_NFH_Fex = new DataTable();
                    DataTable DT_NFH_1 = new DataTable();
                    decimal NFH_count = 0;

                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A  ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Inner join NFH_Mst C on C.CompCode=A.CompCode And C.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And A.Present<>0 And A.ExistingCode='" + EmpNo_Str + "'";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) = CONVERT(datetime,C.NFHDate,103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103) ";
                    DT_HP = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_HP.Rows.Count > 0)
                    {
                        SSQL = " Select DateStr[NFH],H_Type from NFH_Mst A ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                        SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                        SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) <= CONVERT(datetime,'" + Todate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + DOJ + "',103)";

                        DT_NFH_1 = objdata.RptEmployeeMultipleDetails(SSQL);

                        for (int s = 0; s < DT_NFH_1.Rows.Count; s++)
                        {

                            if (SessionLcode == "PRECOT - A" || SessionLcode == "PRECOT - C" || SessionLcode == "PRECOT - D" || SessionLcode == "PRECOT - M")
                            {
                                SSQL = "Select Date from Fexible_NFHMst where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' ";
                                SSQL = SSQL + " And EmpNo='" + EmpNo_Str + "' ";
                                SSQL = SSQL + " And Convert(date,Date,103)=CONVERT(date,'" + Convert.ToDateTime(DT_NFH_1.Rows[s]["NFH"].ToString()).AddDays(-1).ToString("dd/MM/yyyy") + "',103)";

                                DT_NFH_Fex = objdata.RptEmployeeMultipleDetails(SSQL);

                                if (DT_NFH_Fex.Rows.Count > 0)
                                {
                                    DT_NFH_1.Rows[s]["NFH"] = DT_NFH_Fex.Rows[0]["Date"];
                                }
                            }

                            if (DT_NFH_1.Rows[s]["H_Type"].ToString() == "FH")
                            {

                                SSQL = "Select isnull(Sum(Present),'0') as Present from LogTime_Days where LocCode='" + SessionLcode + "' ";
                                SSQL += " and ExistingCode='" + EmpNo_Str + "' and Convert(date,Attn_Date_Str,105) >= convert(date,DATEADD(day,-90,Convert(date,'" + DT_NFH_1.Rows[s]["NFH"].ToString() + "',105)),105)";
                                SSQL += " And Convert(date,Attn_Date_Str,105) < Convert(date,'" + DT_NFH_1.Rows[s]["NFH"].ToString() + "',105) having isnull(Sum(Present),0)>=30";

                                DT_NFH_Count = objdata.RptEmployeeMultipleDetails(SSQL);
                            }
                            else
                            {
                                SSQL = " Select isnull(Sum(Present),'0') as Present from LogTime_Days where LocCode='" + SessionLcode + "' ";
                                SSQL += " and ExistingCode='" + EmpNo_Str + "' ";
                                SSQL += " And Convert(date,Attn_Date_Str,105) = Convert(date,'" + DT_NFH_1.Rows[s]["NFH"].ToString() + "',105) ";

                                DT_NFH_Count = objdata.RptEmployeeMultipleDetails(SSQL);
                            }

                            //if (Convert.ToDecimal(DT_NFH_Count.Rows[0]["Present"]) >= 30)

                            if (DT_NFH_Count.Rows.Count > 0)
                            {
                                DataTable DT_NFH_P = new DataTable();

                                SSQL = "Select isnull(Sum(Present),'0') as Present from LogTime_Days where LocCode='" + SessionLcode + "' and ";
                                SSQL = SSQL + " ExistingCode ='" + EmpNo_Str + "' and Present<>0 And ";
                                SSQL = SSQL + " Convert(date,Attn_Date_Str,105) = Convert(date,'" + DT_NFH_1.Rows[s]["NFH"].ToString() + "',105)";

                                DT_NFH_P = objdata.RptEmployeeMultipleDetails(SSQL);

                                if (DT_NFH_P.Rows.Count > 0)
                                {
                                    NFH_count = NFH_count + Convert.ToDecimal(DT_NFH_P.Rows[0]["Present"].ToString());
                                }
                            }

                        }

                        HP_Count = NFH_count.ToString();
                        //14032025_kavin
                        if (SubSection == "WORKER")
                        {
                            if (SessionLcode == "PRECOT - A" || SessionLcode == "PRECOT - C" || SessionLcode == "PRECOT - D" || SessionLcode == "PRECOT - M")
                            {
                                DT_UP.Rows[i]["Holiday Present Days"] = "0.00";

                                HP_OT = "0";//(Convert.ToDecimal(HP_Count) * 8).ToString();
                            }
                            else
                            {
                                DT_UP.Rows[i]["Holiday Present Days"] = HP_Count.ToString();
                            }
                        }
                        else
                        {
                            DT_UP.Rows[i]["Holiday Present Days"] = HP_Count.ToString();
                        }
                    }
                    else
                    {
                        DT_UP.Rows[i]["Holiday Present Days"] = "0.00";
                    }


                    //get Working day
                    string FD_P = "0";
                    string HD_P = "0";

                    //if (SessionLcode == "PRECOT - M" || SessionLcode == "PRECOT - K")
                    //{
                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And A.ExistingCode='" + EmpNo_Str + "'";

                    //14032025_kavin
                    if ((SessionLcode.ToString().ToUpper() == "PRECOT - B".ToString().ToUpper() && Wages == "B2") || (SubSection.ToString().ToUpper() == "PERMANENT WORKER"))
                    {
                        //SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                        SSQL = SSQL + " And A.Wh_Count !='1.0'";

                    }

                    if (SessionLcode == "PRECOT - A" || SessionLcode == "PRECOT - C" || SessionLcode == "PRECOT - D" || SessionLcode == "PRECOT - M")
                    {

                    }
                    else
                    {
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) Not in (Select CONVERT(datetime,NFHDate,105)[NFHDate] From NFH_Mst ";
                        SSQL = SSQL + " where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "')";
                    }

                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103) ";

                    DT_Comm = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_Comm.Rows.Count > 0)
                    {
                        FD_P = DT_Comm.Rows[0]["Present"].ToString();
                    }

                    string UNIT_K_M_FD = (Convert.ToDecimal(FD_P) + Convert.ToDecimal(0)).ToString();

                    Present_Total_Work_Days = (Convert.ToDecimal(UNIT_K_M_FD) - Convert.ToDecimal(0)).ToString();

                    string[] UNIT_K_M_SP = UNIT_K_M_FD.ToString().Split('.');

                    DT_UP.Rows[i]["Working Days"] = UNIT_K_M_SP[0];

                    if (Convert.ToDecimal(UNIT_K_M_SP[1].ToString()) > 0)
                    {
                        DT_UP.Rows[i]["Working Hours"] = "4";
                    }
                    else
                    {
                        DT_UP.Rows[i]["Working Hours"] = "0";
                    }



                    //All Leave Types

                    DataTable DT_LV = new DataTable();
                    SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
                    SSQL = SSQL + " And EmpNo='" + EmpNo_Str + "'";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + Todate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + Todate + "',103) ";
                    SSQL = SSQL + " Group by LOP ";

                    DT_LV = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_LV.Rows.Count > 0)
                    {
                        for (int j = 0; j < DT_LV.Rows.Count; j++)
                        {
                            if (DT_LV.Rows[j]["LOP"].ToString() == "CO")
                            {
                                DT_UP.Rows[i]["Compoff Days"] = DT_LV.Rows[j]["LeaveDays"].ToString();
                            }
                            else if (DT_LV.Rows[j]["LOP"].ToString() == "CL")
                            {
                                DT_UP.Rows[i]["Casual Leave Days"] = DT_LV.Rows[j]["LeaveDays"].ToString();
                            }
                            else if (DT_LV.Rows[j]["LOP"].ToString() == "EL")
                            {
                                DT_UP.Rows[i]["Earned Leave Days"] = DT_LV.Rows[j]["LeaveDays"].ToString();
                            }
                            else if (DT_LV.Rows[j]["LOP"].ToString() == "ESL")
                            {
                                //DT_UP.Rows[i]["ESI Leave Days"] = DT_LV.Rows[j]["LeaveDays"].ToString();

                                Leavedays = DT_LV.Rows[j]["LeaveDays"].ToString();

                                Day_H_SP = Leavedays.ToString().Split('.');

                                DT_UP.Rows[i]["ESI Leave Days"] = Day_H_SP[0];


                                if (Convert.ToDecimal(Day_H_SP[1].ToString()) > 0)
                                {
                                    DT_UP.Rows[i]["ESI Leave Hours"] = "4";
                                }
                                else
                                {
                                    DT_UP.Rows[i]["ESI Leave Hours"] = "0";
                                }

                            }
                            else if (DT_LV.Rows[j]["LOP"].ToString() == "LOP")
                            {
                                DT_UP.Rows[i]["LOP Days"] = DT_LV.Rows[j]["LeaveDays"].ToString();
                            }
                            else if (DT_LV.Rows[j]["LOP"].ToString() == "PL")
                            {
                                DT_UP.Rows[i]["Personal Leave Days"] = DT_LV.Rows[j]["LeaveDays"].ToString();
                            }
                            else if (DT_LV.Rows[j]["LOP"].ToString() == "LTA")
                            {
                                DT_UP.Rows[i]["LTA Leave Days"] = DT_LV.Rows[j]["LeaveDays"].ToString();
                            }
                            else if (DT_LV.Rows[j]["LOP"].ToString() == "ALW")
                            {
                                //DT_UP.Rows[i]["ALW Days"] = DT_LV.Rows[j]["LeaveDays"].ToString();

                                Leavedays = DT_LV.Rows[j]["LeaveDays"].ToString();

                                Day_H_SP = Leavedays.ToString().Split('.');

                                DT_UP.Rows[i]["ALW Days"] = Day_H_SP[0];

                                //DT_UP.Rows[i]["ALW Hrs"] = Day_H_SP[1];

                                if (Convert.ToDecimal(Day_H_SP[1].ToString()) > 0)
                                {
                                    DT_UP.Rows[i]["ALW Hrs"] = "4";
                                }
                                else
                                {
                                    DT_UP.Rows[i]["ALW Hrs"] = "0";
                                }

                            }
                            else if (DT_LV.Rows[j]["LOP"].ToString() == "NW")
                            {
                                //DT_UP.Rows[i]["No Work Days"] = DT_LV.Rows[j]["LeaveDays"].ToString();

                                Leavedays = DT_LV.Rows[j]["LeaveDays"].ToString();

                                Day_H_SP = Leavedays.ToString().Split('.');

                                DT_UP.Rows[i]["No Work Days"] = Day_H_SP[0];

                                //DT_UP.Rows[i]["ALW Hrs"] = Day_H_SP[1];

                                if (Convert.ToDecimal(Day_H_SP[1].ToString()) > 0)
                                {
                                    DT_UP.Rows[i]["No Work Hrs"] = "4";
                                }
                                else
                                {
                                    DT_UP.Rows[i]["No Work Hrs"] = "0";
                                }


                            }
                            else if (DT_LV.Rows[j]["LOP"].ToString() == "LOD")
                            {
                                //DT_UP.Rows[i]["LOD Days"] = DT_LV.Rows[j]["LeaveDays"].ToString();

                                Leavedays = DT_LV.Rows[j]["LeaveDays"].ToString();

                                Day_H_SP = Leavedays.ToString().Split('.');

                                DT_UP.Rows[i]["LOD Days"] = Day_H_SP[0];

                                //DT_UP.Rows[i]["ALW Hrs"] = Day_H_SP[1];

                                if (Convert.ToDecimal(Day_H_SP[1].ToString()) > 0)
                                {
                                    DT_UP.Rows[i]["Lay off Hrs"] = "4";
                                }
                                else
                                {
                                    DT_UP.Rows[i]["Lay off Hrs"] = "0";
                                }

                            }
                            else if (DT_LV.Rows[j]["LOP"].ToString() == "SU")
                            {
                                DT_UP.Rows[i]["Suspension Days"] = DT_LV.Rows[j]["LeaveDays"].ToString();
                            }
                            else if (DT_LV.Rows[j]["LOP"].ToString() == "SL")
                            {
                                DT_UP.Rows[i]["Sick Leave Days"] = DT_LV.Rows[j]["LeaveDays"].ToString();
                            }
                        }
                    }

                    //Total Holiday(NFH)

                    NFH_count = 0;
                    DataTable DT_NFH = new DataTable();
                    //DataTable DT_NFH_Count = new DataTable();


                    SSQL = " Select DateStr[NFH],H_Type from NFH_Mst A ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                    SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) <= CONVERT(datetime,'" + Todate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + DOJ + "',103)";

                    DT_NFH = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_NFH.Rows.Count > 0)
                    {
                        for (int b = 0; b < DT_NFH.Rows.Count; b++)
                        {
                            if (DT_NFH.Rows[b]["H_Type"].ToString() == "FH")
                            {
                                SSQL = "Select isnull(Sum(Present),'0') as Present from LogTime_Days where LocCode='" + SessionLcode + "' and ExistingCode='" + EmpNo_Str + "' and";
                                SSQL += " Convert(date,Attn_Date_Str,105) >= convert(date,DATEADD(day,-90,Convert(date,'" + DT_NFH.Rows[b]["NFH"].ToString() + "',105)),105)";
                                SSQL += " And Convert(date,Attn_Date_Str,105) < Convert(date,'" + DT_NFH.Rows[b]["NFH"].ToString() + "',105) having isnull(Sum(Present),0)>=30";

                                DT_NFH_Count = objdata.RptEmployeeMultipleDetails(SSQL);
                            }
                            else
                            {
                                SSQL = "Select isnull(Sum(Present),'0') as Present from LogTime_Days where LocCode='" + SessionLcode + "' ";
                                SSQL = SSQL + " And ExistingCode='" + EmpNo_Str + "' ";
                                SSQL += " And Convert(date,Attn_Date_Str,105) = Convert(date,'" + DT_NFH.Rows[b]["NFH"].ToString() + "',105) ";

                                DT_NFH_Count = objdata.RptEmployeeMultipleDetails(SSQL);
                            }

                            //if (Convert.ToDecimal(DT_NFH_Count.Rows[0]["Present"]) >= 30)
                            if (DT_NFH_Count.Rows.Count > 0)
                            {
                                NFH_count++;
                            }
                        }
                        DT_UP.Rows[i]["NFH Days"] = NFH_count;// DT_NFH.Rows[0]["NFH"].ToString();

                    }
                    else
                    {
                        DT_UP.Rows[i]["NFH Days"] = "0";
                    }

                    //DataTable DT_NFH = new DataTable();
                    //SSQL = " Select Isnull(Count(*),'0')[NFH] from NFH_Mst A ";
                    //SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                    //SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                    //SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) <= CONVERT(datetime,'" + Todate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + DOJ + "',103)";
                    //DT_NFH = objdata.RptEmployeeMultipleDetails(SSQL);
                    //if (DT_NFH.Rows.Count > 0)
                    //{
                    //    if (NFH_Eligible.ToString().ToUpper() == "YES")
                    //    {
                    //        DT_UP.Rows[i]["NFH Days"] = DT_NFH.Rows[0]["NFH"].ToString();
                    //    }
                    //    else
                    //    {
                    //        DT_UP.Rows[i]["NFH Days"] = "0";
                    //    }
                    //}
                    //else
                    //{
                    //    DT_UP.Rows[i]["NFH Days"] = "0";
                    //}


                    //Leave With wages

                    DataTable DT_LWW = new DataTable();


                    //if()

                    //14032025_kavin
                    if (SessionLcode == "PRECOT - A")
                    {
                        SSQL = " Select * from Employee_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
                        SSQL = SSQL + " And IsActive='Yes' and ALWCategory in ('BALE PRESS','CONTRACT','EXT-SCHEME','FNG LOADING','LOADING',";
                        SSQL = SSQL + " 'OSP','POOL','SCHEME') And ExistingCode='" + EmpNo_Str + "'";

                        DT_LWW = objdata.RptEmployeeMultipleDetails(SSQL);
                    }
                    else if (SessionLcode == "PRECOT - B")
                    {
                        SSQL = " Select * from Employee_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
                        SSQL = SSQL + " And IsActive='Yes' and ALWCategory='FDW' And ExistingCode='" + EmpNo_Str + "' ";

                        DT_LWW = objdata.RptEmployeeMultipleDetails(SSQL);
                    }
                    else if (SessionLcode == "PRECOT - C" || SessionLcode == "PRECOT - D")
                    {
                        SSQL = " Select ExistingCode from Employee_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
                        SSQL = SSQL + " And IsActive='Yes' and ALWCategory in ('ANCILIARY','APPRENTICE','CONTRACT') And ExistingCode='" + EmpNo_Str + "' ";

                        DT_LWW = objdata.RptEmployeeMultipleDetails(SSQL);
                    }

                    if (DT_LWW.Rows.Count > 0)
                    {
                        DataTable DT_P = new DataTable();

                        SSQL = " Select Sum(P.Total)[Total] From( ";
                        SSQL = SSQL + " Select Isnull(Sum(Present),'0.00')[Total] from LogTime_Days where CompCode='" + SessionCcode + "' ";
                        SSQL = SSQL + " And LocCode='" + SessionLcode + "'  And ExistingCode='" + EmpNo_Str + "' ";
                        SSQL = SSQL + " And Convert(date,Attn_Date_Str,105)>=Convert(date,'" + FromDate + "',105) ";
                        SSQL = SSQL + " And Convert(date,Attn_Date_Str,105)<=Convert(date,'" + Todate + "',105) ";

                        SSQL = SSQL + " UNION ALL ";

                        SSQL = SSQL + " Select Isnull(Count(Attn_Status),'0.00')[Total] from LogTime_Days where CompCode='" + SessionCcode + "'";
                        SSQL = SSQL + " And LocCode='" + SessionLcode + "' and Attn_Status in ('NW','H','HP') And ExistingCode='" + EmpNo_Str + "' ";
                        SSQL = SSQL + " And Convert(date,Attn_Date_Str,105)>=Convert(date,'" + FromDate + "',105) ";
                        SSQL = SSQL + " And Convert(date,Attn_Date_Str,105)<=Convert(date,'" + Todate + "',105))P ";

                        DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (Convert.ToDecimal(DT_P.Rows[0]["Total"].ToString()) >= 20)
                        {
                            DT_UP.Rows[i]["LWW Days"] = "1";
                        }
                        else
                        {
                            DT_UP.Rows[i]["LWW Days"] = "0";
                        }
                    }
                    else
                    {
                        DT_UP.Rows[i]["LWW Days"] = "0";
                    }

                    //Total First Shift Days
                    //Full Day Present
                    DataTable DT_FS = new DataTable();
                    string FD_FS = "0";
                    string HD_FS = "0";

                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + EmpNo_Str + "'";
                    SSQL = SSQL + " And A.Shift in('GENERAL','SHIFT1','SHIFT4','No Shift') ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103) ";

                    //SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) Not in (Select CONVERT(datetime,NFHDate,105)[NFHDate] From NFH_Mst ";
                    //SSQL = SSQL + " where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "')";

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
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + EmpNo_Str + "'";
                    SSQL = SSQL + " And A.Shift in('GENERAL','SHIFT1','SHIFT4','No Shift') ";

                    //SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) Not in (Select CONVERT(datetime,NFHDate,105)[NFHDate] From NFH_Mst ";
                    //SSQL = SSQL + " where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "')";

                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103)) as P ";
                    DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_FS.Rows.Count > 0)
                    {
                        HD_FS = DT_FS.Rows[0]["Present"].ToString();
                    }

                    Day_H_SP = (Convert.ToDecimal(FD_FS) + Convert.ToDecimal(HD_FS)).ToString().Split('.');
                    DT_UP.Rows[i]["First Shift Days"] = Day_H_SP[0];

                    ////Total Second Shift Days
                    FD_FS = "0";
                    HD_FS = "0";
                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + EmpNo_Str + "' and A.Shift='SHIFT2' ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103)";
                    //SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) Not in (Select CONVERT(datetime,NFHDate,105)[NFHDate] From NFH_Mst ";
                    //SSQL = SSQL + " where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "')";

                    DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_FS.Rows.Count > 0)
                    {
                        FD_FS = DT_FS.Rows[0]["Present"].ToString();
                    }

                    //Half Day Present   
                    SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                    SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),'0.00') [Present] From (";
                    SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + EmpNo_Str + "' and A.Shift='SHIFT2' ";
                    //SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) Not in (Select CONVERT(datetime,NFHDate,105)[NFHDate] From NFH_Mst ";
                    //SSQL = SSQL + " where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "')";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103)) as P ";

                    DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_FS.Rows.Count > 0)
                    {
                        HD_FS = DT_FS.Rows[0]["Present"].ToString();
                    }
                    Day_H_SP = (Convert.ToDecimal(FD_FS) + Convert.ToDecimal(HD_FS)).ToString().Split('.');
                    DT_UP.Rows[i]["Second Shift Days"] = Day_H_SP[0];

                    //Full Day Present   
                    FD_FS = "0";
                    HD_FS = "0";
                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + EmpNo_Str + "'";
                    SSQL = SSQL + " And A.Shift in('SHIFT3','SHIFT5') ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) Not in (Select CONVERT(datetime,NFHDate,105)[NFHDate] From NFH_Mst ";
                    //SSQL = SSQL + " where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "')";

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
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + EmpNo_Str + "'";
                    SSQL = SSQL + " And A.Shift in('SHIFT3','SHIFT5') ";
                    //SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) Not in (Select CONVERT(datetime,NFHDate,105)[NFHDate] From NFH_Mst ";
                    //SSQL = SSQL + " where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "')";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103)) as P ";
                    DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_FS.Rows.Count > 0)
                    {
                        HD_FS = DT_FS.Rows[0]["Present"].ToString();
                    }
                    Day_H_SP = (Convert.ToDecimal(FD_FS) + Convert.ToDecimal(HD_FS)).ToString().Split('.');
                    DT_UP.Rows[i]["Third Shift Days"] = Day_H_SP[0];

                    //Total Absent-----------------------------------------------------

                    DataTable DT_Q_DOJ = new DataTable();

                    string FMDate_DOJ = Convert.ToDateTime(FromDate).ToString("dd/MM/yyyy");

                    SSQL = "Select * from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And EmpNo='" + EmpNo_Str + "'";
                    SSQL = SSQL + " And DATENAME(MM,DOJ)=DATENAME(MM,Convert(Date,'" + FMDate_DOJ + "',105)) And YEAR(DOJ)=YEAR(Convert(Date,'" + FMDate_DOJ + "',105))";

                    DT_Q_DOJ = objdata.RptEmployeeMultipleDetails(SSQL);

                    DataTable DT_A = new DataTable();
                    DateTime Date1_A = Convert.ToDateTime(FromDate);
                    DateTime Date2_A = Convert.ToDateTime(Todate);

                    if (DT_Q_DOJ.Rows.Count > 0)
                    {
                        Date1_A = Convert.ToDateTime(DT_Q_DOJ.Rows[0]["DOJ"].ToString());
                    }


                    int daycount_A = (int)((Date2_A - Date1_A).TotalDays);
                    int daysAdded_A = daycount_A + 1;

                    string Final_Total_Days = "0";
                    string Final_Absent_Days = "0";
                    string Total_Leave_And_OD_Days = "0";
                    string Total_Present_Days = Present_Total_Work_Days;// DT_UP.Rows[i]["Working Days"].ToString();
                    Final_Total_Days = daysAdded_A.ToString();

                    SSQL = " Select Sum(isnull(P.OD_Days,0)) as OD_Days,Sum(isnull(P.WeekOff,0)) as [WeekOff],Sum(isnull(P.LeaveDays,0)) as [LeaveDays] From (";

                    SSQL = SSQL + " Select isnull(Sum(Cast(Days as Decimal(18,2))),'0.00')[OD_Days],0[WeekOff],0[LeaveDays] from OnDuty_Mst A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.TokenNo and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3'  ";
                    SSQL = SSQL + " And A.TokenNo='" + EmpNo_Str + "' And (WorkType='OnDuty' or WorkType='ON Duty') and Days<>'0' ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + Todate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + Todate + "',103) ";

                    SSQL = SSQL + " UNION ALL";

                    SSQL = SSQL + " Select 0 [OD_Days],isnull(Count(*),0)[WeekOff],0[LeaveDays] from LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And A.ExistingCode='" + EmpNo_Str + "' ";

                    //14032025_kavin
                    if ((SessionLcode.ToString().ToUpper() == "PRECOT - B".ToString().ToUpper() && Wages == "B2") || (SubSection.ToString().ToUpper() == "PERMANENT WORKER"))
                    {

                    }
                    else
                    {
                        SSQL = SSQL + " And Present = 0 ";
                    }

                    //SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And A.Wh_Count ='1.0' ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103)";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + DOJ + "',103) ";

                    SSQL = SSQL + " UNION ALL ";

                    SSQL = SSQL + " Select 0 [OD_Days],0[WeekOff],Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' and  Loccode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And LeaveStatus='3' and ExistingCode='" + EmpNo_Str + "'  ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + Todate + "',103)  ";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And LeaveType <> 'Weekly Off'";
                    SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + Todate + "',103)";

                    SSQL = SSQL + " UNION ALL ";

                    //SSQL = SSQL + " Select 0 [OD_Days],0[WeekOff],Isnull(Count(*),'0')[LeaveDays] from NFH_Mst A ";
                    //SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                    //SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                    //SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) <= CONVERT(datetime,'" + Todate + "',103) ";
                    //SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + DOJ + "',103)";


                    SSQL = SSQL + " Select 0 [OD_Days],0[WeekOff],isnull(Count(*),0)[LeaveDays] from LogTime_Days A ";
                    SSQL = SSQL + " Inner join NFH_Mst B on B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105)= CONVERT(datetime,B.NFHDate,103) ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And A.ExistingCode='" + EmpNo_Str + "' ";

                    //14032025_kavin
                    if ((SessionLcode.ToString().ToUpper() == "PRECOT - B".ToString().ToUpper() && Wages == "B2") || (SubSection.ToString().ToUpper() == "PERMANENT WORKER"))
                    {

                    }
                    else
                    {
                        SSQL = SSQL + " And Present = 0 ";
                    }

                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103)";
                    SSQL = SSQL + " And CONVERT(datetime,B.NFHDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                    SSQL = SSQL + " And CONVERT(datetime,B.NFHDate,105) <= CONVERT(datetime,'" + Todate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + DOJ + "',103) ";

                    SSQL = SSQL + " )P ";

                    DT_A = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_A.Rows.Count > 0)
                    {
                        Total_Leave_And_OD_Days = (Convert.ToDecimal(DT_A.Rows[0]["LeaveDays"].ToString()) + Convert.ToDecimal(DT_A.Rows[0]["OD_Days"].ToString())).ToString();
                        Total_Leave_And_OD_Days = (Convert.ToDecimal(Total_Leave_And_OD_Days) + Convert.ToDecimal(DT_A.Rows[0]["WeekOff"].ToString())).ToString();
                    }
                    Final_Absent_Days = (Convert.ToDecimal(Final_Total_Days) - (Convert.ToDecimal(Total_Leave_And_OD_Days) + Convert.ToDecimal(Total_Present_Days))).ToString();
                    if (Convert.ToDecimal(Final_Absent_Days) <= 0)
                    {
                        Final_Absent_Days = "0.0";
                    }

                    string[] absent_days_spilit;
                    absent_days_spilit = Final_Absent_Days.ToString().Split('.');
                    DT_UP.Rows[i]["Absent Days"] = absent_days_spilit[0].ToString();// Final_Absent_Days;                   

                    //Day_H_SP = Present_Total_Work_Days.ToString().Split('.');

                    //DT_UP.Rows[i]["Absent Days"] = Day_H_SP[0];

                    //DT_UP.Rows[i]["ALW Hrs"] = Day_H_SP[1];

                    if (Convert.ToDecimal(absent_days_spilit[1].ToString()) > 0)
                    {
                        DT_UP.Rows[i]["Absent Hours"] = "4";
                    }
                    else
                    {
                        DT_UP.Rows[i]["Absent Hours"] = "0";
                    }

                    //Total Week off Count
                    DataTable DT_WO = new DataTable();

                    if (SessionLcode == "PRECOT - A" || SessionLcode == "PRECOT - C" || SessionLcode == "PRECOT - D" || SessionLcode == "PRECOT - M")
                    {
                        SSQL = " Select isnull(Count(*),0)[WeekOff] from LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                        SSQL = SSQL + " And A.ExistingCode='" + EmpNo_Str + "' ";
                        //SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                        SSQL = SSQL + " And A.Wh_Count ='1.0' ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103)";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + DOJ + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) Not in (Select CONVERT(datetime,NFHDate,105)[NFHDate] From NFH_Mst ";
                        SSQL = SSQL + " where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And CONVERT(datetime,NFHDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,NFHDate,105) <= CONVERT(datetime,'" + Todate + "',103)";
                        SSQL = SSQL + " And CONVERT(datetime,NFHDate,105) >= CONVERT(datetime,'" + DOJ + "',103)";
                        SSQL = SSQL + " And CONVERT(datetime,NFHDate,105) Not in(Select CONVERT(datetime,AlterDate,105) from Fexible_NFHMst ";
                        SSQL = SSQL + " Where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' And EmpNo='" + EmpNo_Str + "'";
                        SSQL = SSQL + " And CONVERT(datetime,AlterDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                        SSQL = SSQL + " And CONVERT(datetime,AlterDate,105) <= CONVERT(datetime,'" + Todate + "',103)";
                        SSQL = SSQL + " And CONVERT(datetime,AlterDate,105) >= CONVERT(datetime,'" + DOJ + "',103)))";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) Not in (Select CONVERT(datetime,Date,105)[NFHDate] From Fexible_NFHMst";
                        SSQL = SSQL + " where CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And CONVERT(datetime,AlterDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                        SSQL = SSQL + " And CONVERT(datetime,AlterDate,105) <= CONVERT(datetime,'" + Todate + "',103)";
                        SSQL = SSQL + " And CONVERT(datetime,AlterDate,105) >= CONVERT(datetime,'" + DOJ + "',103))";
                    }
                    else
                    {
                        SSQL = " Select isnull(Count(*),0)[WeekOff] from LogTime_Days A ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                        SSQL = SSQL + " And A.ExistingCode='" + EmpNo_Str + "' ";
                        //SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                        SSQL = SSQL + " And A.Wh_Count ='1.0' ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103)";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + DOJ + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) Not in (Select CONVERT(datetime,NFHDate,105)[NFHDate] From NFH_Mst ";
                        SSQL = SSQL + " where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And CONVERT(datetime,NFHDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                        SSQL = SSQL + " And CONVERT(datetime,NFHDate,105) <= CONVERT(datetime,'" + Todate + "',103)";
                        SSQL = SSQL + " And CONVERT(datetime,NFHDate,105) >= CONVERT(datetime,'" + DOJ + "',103)) ";
                    }
                    DT_WO = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_WO.Rows.Count > 0)
                    {
                        DT_UP.Rows[i]["Weekly off Days"] = DT_WO.Rows[0]["WeekOff"].ToString();
                    }
                    else
                    {
                        DT_UP.Rows[i]["Weekly off Days"] = "0.00";
                    }

                    //Total OT Hours

                    DataTable DT_OT = new DataTable();
                    SSQL = " Select Isnull(Sum(Cast(OTHrs as decimal(18,2))),'0.00') + " + Convert.ToDecimal(HP_OT) + "[OT_Hr] from OTHours   ";
                    SSQL = SSQL + " where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "' And Status='3' And TokenNo='" + EmpNo_Str + "' ";
                    SSQL = SSQL + " And CONVERT(datetime,TranDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,TranDate,105) <= CONVERT(datetime,'" + Todate + "',103) ";

                    DT_OT = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_OT.Rows.Count > 0)
                    {
                        DT_UP.Rows[i]["OT Hours"] = DT_OT.Rows[0]["OT_Hr"].ToString();
                    }
                    else
                    {
                        DT_UP.Rows[i]["OT Hours"] = "0.00";
                    }

                    //Total Extra Hours
                    string Extra_Hours = "0";
                    DataTable DT_EH = new DataTable();
                    SSQL = " Select isnull(Sum(Cast(Total_hrs as Decimal(18,2))),'0.00')[OD_Days] from OnDuty_Mst A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.TokenNo and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3'  ";
                    SSQL = SSQL + " And A.TokenNo='" + EmpNo_Str + "' And WorkType='Extra Hours' and Days <> '0'";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + Todate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + Todate + "',103) ";

                    DT_EH = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_EH.Rows.Count > 0)
                    {
                        Extra_Hours = DT_EH.Rows[0]["OD_Days"].ToString();
                    }
                    else
                    {
                        Extra_Hours = "0";
                    }

                    Extra_Hours = (Convert.ToDecimal(DT_UP.Rows[i]["OT Hours"]) + Convert.ToDecimal(Extra_Hours)).ToString();
                    Extra_Hours = (Math.Round(Convert.ToDecimal(Extra_Hours), 2, MidpointRounding.AwayFromZero)).ToString();

                    DT_UP.Rows[i]["OT Hours"] = Extra_Hours;

                    //Total ON Duty Days
                    DataTable DT_OD = new DataTable();
                    SSQL = " Select isnull(Sum(Cast(Days as Decimal(18,2))),'0.00')[OD_Days] from OnDuty_Mst A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.TokenNo and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3'  ";
                    SSQL = SSQL + " And A.TokenNo='" + EmpNo_Str + "' And (WorkType='OnDuty' or WorkType='ON Duty') and Days <> '0'";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + Todate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + Todate + "',103) ";

                    DT_OD = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_OD.Rows.Count > 0)
                    {
                        DT_UP.Rows[i]["On Duty Days"] = DT_OD.Rows[0]["OD_Days"].ToString();
                    }
                    else
                    {
                        DT_UP.Rows[i]["On Duty Days"] = "0";
                    }



                    //Total Permission

                    DataTable DT_PM = new DataTable();
                    SSQL = " Select Isnull(Count(Permin),'0.00')[Permission] from MstPermission ";
                    SSQL = SSQL + " Where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "'  And Status='3' ";
                    SSQL = SSQL + " And EmpNo='" + EmpNo_Str + "'";
                    SSQL = SSQL + " And CONVERT(datetime,FDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,FDate,105) <= CONVERT(datetime,'" + Todate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,TDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,TDate,105) <= CONVERT(datetime,'" + Todate + "',103) ";
                    DT_PM = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_PM.Rows.Count > 0)
                    {
                        DT_UP.Rows[i]["Permission Days"] = DT_PM.Rows[0]["Permission"].ToString();
                    }
                    else
                    {
                        DT_UP.Rows[i]["Permission Days"] = "0.00";
                    }

                    //CL Opening
                    query = "Select isnull(Sum(Add_Days),0) as L_OP from CL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    query = query + " And Trans_Type='Opening' And EmpNo='" + EmpNo_Str + "' and EL_Year='" + UploadYear + "' ";
                    DT_Comm = objdata.RptEmployeeMultipleDetails(query);
                    if (DT_Comm.Rows.Count != 0)
                    {
                        DT_UP.Rows[i]["Opening Casual Leave Days"] = DT_Comm.Rows[0]["L_OP"].ToString();
                    }
                    else
                    {
                        DT_UP.Rows[i]["Opening Casual Leave Days"] = "0";
                    }

                    //ALW Opening
                    query = "Select isnull(Sum(Add_Days),0) as L_OP from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And ";
                    query = query + " LocCode='" + SessionLcode + "' And LeaveType='ALW Leave' And Trans_Type='Opening' And EmpNo='" + EmpNo_Str + "'";
                    query = query + " And EL_Year='" + UploadYear + "' ";

                    DT_Comm = objdata.RptEmployeeMultipleDetails(query);
                    if (DT_Comm.Rows.Count != 0)
                    {
                        DT_UP.Rows[i]["Opening ALWLWW Days"] = DT_Comm.Rows[0]["L_OP"].ToString();
                    }
                    else
                    {
                        DT_UP.Rows[i]["Opening ALWLWW Days"] = "0";
                    }

                    //LTA Opening
                    query = "Select isnull(Sum(Add_Days),0) as L_OP from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    query = query + " And LeaveType='LTA Leave' And Trans_Type='Opening' And EmpNo='" + EmpNo_Str + "' and EL_Year='" + UploadYear + "' ";

                    DT_Comm = objdata.RptEmployeeMultipleDetails(query);
                    if (DT_Comm.Rows.Count != 0)
                    {
                        DT_UP.Rows[i]["Opening LTA Days"] = DT_Comm.Rows[0]["L_OP"].ToString();
                    }
                    else
                    {
                        DT_UP.Rows[i]["Opening LTA Days"] = "0";
                    }

                    //Total Weekly off Present Day
                    DataTable DT_WP = new DataTable();
                    //Full Day Present   
                    FD_FS = "0";
                    HD_FS = "0";
                    Week_Off_Present_Convert_Hours = "0";

                    //if (SessionLcode == "PRECOT - M" || SessionLcode == "PRECOT - K")
                    //{
                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And A.ExistingCode='" + EmpNo_Str + "' and A.Wh_Count ='1.0' ";
                    //SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103) ";

                    DT_WP = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_WP.Rows.Count > 0)
                    {
                        FD_FS = DT_WP.Rows[0]["Present"].ToString();
                    }

                    Day_H_SP = (Convert.ToDecimal(FD_FS) + Convert.ToDecimal(0)).ToString().Split('.');
                    DT_UP.Rows[i]["Weekly off Present Days"] = "0";//Day_H_SP[0]
                    //DT_UP.Rows[i]["Weekly off Present Hours"] = Day_H_SP[1];

                    if (Convert.ToDecimal(Day_H_SP[1].ToString()) > 0)
                    {
                        DT_UP.Rows[i]["Weekly off Present Hours"] = "0";
                    }
                    else
                    {
                        DT_UP.Rows[i]["Weekly off Present Hours"] = "0";
                    }

                    //}
                    //else
                    //{
                    //    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    //    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "'";
                    //    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + EmpNo_Str + "'";
                    //    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103) ";

                    //    DT_WP = objdata.RptEmployeeMultipleDetails(SSQL);

                    //    if (DT_WP.Rows.Count > 0)
                    //    {
                    //        FD_FS = DT_WP.Rows[0]["Present"].ToString();
                    //    }

                    //    //Half Day Present
                    //    SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                    //    SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),0)[Present] From (";
                    //    SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                    //    SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                    //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "'";
                    //    SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + EmpNo_Str + "'";
                    //    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103)) as P ";

                    //    DT_WP = objdata.RptEmployeeMultipleDetails(SSQL);

                    //    if (DT_WP.Rows.Count > 0)
                    //    {
                    //        HD_FS = DT_WP.Rows[0]["Present"].ToString();
                    //    }
                    //    Day_H_SP = (Convert.ToDecimal(FD_FS) + Convert.ToDecimal(HD_FS)).ToString().Split('.');
                    //    DT_UP.Rows[i]["Weekly off Present Days"] = Day_H_SP[0];
                    //    DT_UP.Rows[i]["Weekly off Present Hours"] = Day_H_SP[1];

                    //    PB_WP_Work_Days = Day_H_SP[0].ToString();
                    //    PB_WP_Work_hours = Day_H_SP[1].ToString();
                    //}

                    Week_Off_Present_Convert_Hours = (Convert.ToDecimal(DT_UP.Rows[i]["Weekly off Present Days"].ToString()) * Convert.ToDecimal(8)).ToString();
                    Week_Off_Present_Convert_Hours = (Convert.ToDecimal(Week_Off_Present_Convert_Hours) + Convert.ToDecimal(DT_UP.Rows[i]["Weekly off Present Hours"].ToString())).ToString();

                    //Total Weekly off First Shift Present Day
                    DataTable DT_WP_FS = new DataTable();
                    //Full Day Present   
                    FD_FS = "0";
                    HD_FS = "0";
                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + EmpNo_Str + "' and A.Wh_Count ='1.0' ";
                    //SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103) ";
                    SSQL = SSQL + " And A.Shift in ('GENERAL','SHIFT1','SHIFT4','No Shift') ";
                    DT_WP_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_WP_FS.Rows.Count > 0)
                    {
                        FD_FS = DT_WP_FS.Rows[0]["Present"].ToString();
                    }

                    //Half Day Present
                    SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                    SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),0)[Present] From (";
                    SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + EmpNo_Str + "'";
                    SSQL = SSQL + " And A.Shift in ('GENERAL','SHIFT1','SHIFT4','No Shift') and A.Wh_Count ='1.0' ";
                    //SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103)) as P ";

                    DT_WP_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_WP_FS.Rows.Count > 0)
                    {
                        HD_FS = DT_WP_FS.Rows[0]["Present"].ToString();
                    }
                    Day_H_SP = (Convert.ToDecimal(FD_FS) + Convert.ToDecimal(HD_FS)).ToString().Split('.');
                    DT_UP.Rows[i]["Weekly off Present in First Shift Days"] = "0";//Day_H_SP[0]

                    //Total Weekly off Second Shift Present Day
                    DataTable DT_WP_SS = new DataTable();
                    //Full Day Present   
                    FD_FS = "0";
                    HD_FS = "0";
                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + EmpNo_Str + "' and A.Wh_Count ='1.0' ";
                    //SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103) ";
                    SSQL = SSQL + " And A.Shift='SHIFT2'";
                    DT_WP_SS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_WP_SS.Rows.Count > 0)
                    {
                        FD_FS = DT_WP_SS.Rows[0]["Present"].ToString();
                    }

                    //Half Day Present
                    SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                    SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),0)[Present] From (";
                    SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + EmpNo_Str + "'";
                    SSQL = SSQL + " And A.Shift='SHIFT2' and A.Wh_Count ='1.0' ";
                    //SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103)) as P ";

                    DT_WP_SS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_WP_SS.Rows.Count > 0)
                    {
                        HD_FS = DT_WP_SS.Rows[0]["Present"].ToString();
                    }
                    Day_H_SP = (Convert.ToDecimal(FD_FS) + Convert.ToDecimal(HD_FS)).ToString().Split('.');
                    DT_UP.Rows[i]["Weekly off Present in Second Shift Days"] = "0";//Day_H_SP[0]

                    //Total Weekly off Third Shift Present Day
                    DataTable DT_WP_TS = new DataTable();
                    //Full Day Present   
                    FD_FS = "0";
                    HD_FS = "0";
                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + EmpNo_Str + "' and A.Wh_Count ='1.0'";
                    //SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103) ";
                    SSQL = SSQL + " And A.Shift in ('SHIFT3','SHIFT5')";
                    DT_WP_TS = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_WP_TS.Rows.Count > 0)
                    {
                        FD_FS = DT_WP_TS.Rows[0]["Present"].ToString();
                    }

                    //Half Day Present
                    SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                    SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),0)[Present] From (";
                    SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + EmpNo_Str + "'";
                    SSQL = SSQL + " And A.Shift in ('SHIFT3','SHIFT5') and A.Wh_Count ='1.0'";
                    //SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Todate + "',103)) as P ";

                    DT_WP_TS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_WP_TS.Rows.Count > 0)
                    {
                        HD_FS = DT_WP_TS.Rows[0]["Present"].ToString();
                    }
                    Day_H_SP = (Convert.ToDecimal(FD_FS) + Convert.ToDecimal(HD_FS)).ToString().Split('.');
                    DT_UP.Rows[i]["Weekly off Present in Third Shift Days"] = "0";//Day_H_SP[0]

                    //Weekly off Present Hours add to OT Hours
                    string Final_OT_Hours = "0";


                    //14032025_kavin
                    if (CatName.ToString().ToUpper() != "STAFF" || CatName.ToString().ToUpper() != "MANAGER" || CatName.ToString().ToUpper() != "OFFICER")
                    {
                        if (SubSection.ToString().ToUpper() != "PERMANENT WORKER")
                        {
                            if (SessionLcode.ToString().ToUpper() == "PRECOT - A".ToString().ToUpper() ||
                                //SessionLcode.ToString().ToUpper() == "PRECOT - B".ToString().ToUpper() ||
                                //SessionLcode.ToString().ToUpper() == "PRECOT - M".ToString().ToUpper() ||
                                SessionLcode.ToString().ToUpper() == "PRECOT - C".ToString().ToUpper() ||
                                SessionLcode.ToString().ToUpper() == "PRECOT - D".ToString().ToUpper())
                            {
                                Final_OT_Hours = (Convert.ToDecimal(DT_UP.Rows[i]["OT Hours"].ToString()) + Convert.ToDecimal(Week_Off_Present_Convert_Hours)).ToString();
                                DT_UP.Rows[i]["OT Hours"] = Final_OT_Hours;
                            }
                        }
                    }

                    //if (SessionLcode.ToString().ToUpper() == "PRECOT - M".ToString().ToUpper())
                    //{

                    var lastDayOfMonth = DateTime.DaysInMonth(Date1_A.Year, Date1_A.Month);
                    string Fixed_Work_Days = (Convert.ToDecimal(lastDayOfMonth) - (Convert.ToDecimal(DT_UP.Rows[i]["Weekly off Days"]) + Convert.ToDecimal(DT_UP.Rows[i]["NFH Days"].ToString()) + Convert.ToDecimal(DT_UP.Rows[i]["On Duty Days"].ToString()))).ToString();
                    //string Fixed_Work_Days = "26";
                    //14032025_kavin
                    if (CatName.ToString().ToUpper() != "STAFF")
                    {
                        if (Convert.ToDecimal(Present_Total_Work_Days) > Convert.ToDecimal(Fixed_Work_Days))
                        {

                            string Final_Balance_Days = (Convert.ToDecimal(Present_Total_Work_Days) - Convert.ToDecimal(Fixed_Work_Days)).ToString();
                            string[] Day_H_SP1 = Final_Balance_Days.ToString().Split('.');
                            string Days_Str = Day_H_SP1[0].ToString();

                            string Hours_Str = "0";

                            if (Convert.ToDecimal(Day_H_SP1[1].ToString()) > 0)
                            {
                                Hours_Str = "4";
                            }
                            else
                            {
                                Hours_Str = "0";
                            }

                            Final_OT_Hours = (Convert.ToDecimal(Days_Str) * Convert.ToDecimal(8)).ToString();
                            Final_OT_Hours = (Convert.ToDecimal(Final_OT_Hours) + Convert.ToDecimal(Hours_Str)).ToString();
                            Final_OT_Hours = (Convert.ToDecimal(DT_UP.Rows[i]["OT Hours"].ToString()) + Convert.ToDecimal(Final_OT_Hours)).ToString();
                            //14032025_kavin
                            if (SubSection.ToString().ToUpper() == "PERMANENT WORKER" && SessionLcode.ToString().ToUpper() == "PRECOT - M".ToString().ToUpper())
                            {
                                DT_UP.Rows[i]["OT Hours"] = "0";
                            }
                            else
                            {
                                DT_UP.Rows[i]["OT Hours"] = Final_OT_Hours;
                            }

                            DT_UP.Rows[i]["Working Days"] = Fixed_Work_Days;
                            DT_UP.Rows[i]["Working Hours"] = 0;
                        }
                    }
                    //}

                    //WP Add to Present Work days.
                    //if (SessionLcode.ToString().ToUpper()== "PRECOT - B".ToString().ToUpper())
                    //{
                    //    string PB_Final_Present_Days = (Convert.ToDecimal(PB_Work_Days) + Convert.ToDecimal(PB_WP_Work_Days)).ToString();
                    //    string PB_Final_Present_Hours = (Convert.ToDecimal(PB_Work_hours) + Convert.ToDecimal(PB_WP_Work_hours)).ToString();

                    //    DT_UP.Rows[i]["Working Days"] = PB_Final_Present_Days;//Day_H_SP[0];
                    //    DT_UP.Rows[i]["Working Hours"] = PB_Final_Present_Hours;// Day_H_SP[1];

                    //}




                    //Current Month Cumulative Insert

                    SSQL = "Delete from Sap_OLD_Cum_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And EmpNo='" + EmpNo_Str + "' And Month='" + UploadMonth + "' And Attn_Year='" + UploadYear + "'";
                    objdata.RptEmployeeMultipleDetails(SSQL);

                    SSQL = "Insert Into Sap_OLD_Cum_Det(CompCode,LocCode,EmpNo,Cum_ALW_Day,Cum_CL_Day,Cum_Work_Day,Cum_Work_Hrs,Cum_LayOff_Day,";
                    SSQL = SSQL + " Cum_LayOff_Hrs,Cum_NFH_Day,Cum_LOP_Day,Cum_Absent_Day,Cum_SickLeave_Day,Cum_Accident_Day,Cum_OnDuty_Day,Cum_Compoff_Day,";
                    SSQL = SSQL + " Cum_LTA_Day,Encashment_ALW_Day,Open_Casual_Leave_Days,Opening_ALWL_Day,FromDate,ToDate,Month,Attn_Year) Values('" + SessionCcode + "',";
                    SSQL = SSQL + " '" + SessionLcode + "','" + EmpNo_Str + "','" + DT_UP.Rows[i]["ALW Days"] + "','" + DT_UP.Rows[i]["Casual Leave Days"] + "',";
                    SSQL = SSQL + " '" + DT_UP.Rows[i]["Working Days"] + "','" + DT_UP.Rows[i]["Working Hours"] + "','" + DT_UP.Rows[i]["LOD Days"] + "','" + DT_UP.Rows[i]["Lay off Hrs"] + "',";
                    SSQL = SSQL + " '" + DT_UP.Rows[i]["NFH Days"] + "','" + DT_UP.Rows[i]["LOP Days"] + "','" + DT_UP.Rows[i]["Absent Days"] + "','" + DT_UP.Rows[i]["Sick Leave Days"] + "',";
                    SSQL = SSQL + " '" + DT_UP.Rows[i]["Accident Leave Days"] + "','" + DT_UP.Rows[i]["On Duty Days"] + "','" + DT_UP.Rows[i]["Compoff Days"] + "','" + DT_UP.Rows[i]["LTA Leave Days"] + "',";
                    SSQL = SSQL + " '" + DT_UP.Rows[i]["Encashment ALW Days"] + "','" + DT_UP.Rows[i]["Opening Casual Leave Days"] + "','" + DT_UP.Rows[i]["Opening ALWLWW Days"] + "',";
                    SSQL = SSQL + " '" + FromDate + "','" + Todate + "','" + UploadMonth + "','" + UploadYear + "')";
                    objdata.RptEmployeeMultipleDetails(SSQL);

                    //All Cumulative Data Fill
                    DataTable DT_CUM = new DataTable();
                    //query = "SELECT Cum_ALW_Day,Cum_CL_Day,Cum_Work_Day,Cum_Work_Hrs,Cum_LayOff_Day,Cum_LayOff_Hrs,Cum_NFH_Day,Cum_LOP_Day,";
                    //query = query + " Cum_Absent_Day,Cum_SickLeave_Day,Cum_Accident_Day,Cum_OnDuty_Day,Cum_Compoff_Day,Cum_LTA_Day,Encashment_ALW_Day,";
                    //query = query + " Open_Casual_Leave_Days,Opening_ALWL_Day FROM Sap_OLD_Cum_Det ";
                    //query = query + " where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And EmpNo='" + EmpNo_Str + "'";
                    query = "SELECT isnull(Sum(Cum_ALW_Day),0) as Cum_ALW_Day,isnull(Sum(Cum_CL_Day),0) as Cum_CL_Day,isnull(Sum(Cum_Work_Day),0) as Cum_Work_Day,";
                    query = query + " isnull(Sum(Cum_Work_Hrs),0) as Cum_Work_Hrs,isnull(Sum(Cum_LayOff_Day),0) as Cum_LayOff_Day,Isnull(Sum(Cum_LayOff_Hrs),0) as Cum_LayOff_Hrs,";
                    query = query + " Isnull(sum(Cum_NFH_Day),0) as Cum_NFH_Day,Isnull(sum(Cum_LOP_Day),0) as Cum_LOP_Day,Isnull(Sum(Cum_Absent_Day),0) as Cum_Absent_Day,";
                    query = query + " Isnull(sum(Cum_SickLeave_Day),0) as Cum_SickLeave_Day,Isnull(sum(Cum_Accident_Day),0) as Cum_Accident_Day,Isnull(Sum(Cum_OnDuty_Day),0) as Cum_OnDuty_Day,";
                    query = query + " Isnull(Sum(Cum_Compoff_Day),0) as Cum_Compoff_Day,Isnull(Sum(Cum_LTA_Day),0) as Cum_LTA_Day,isnull(sum(Encashment_ALW_Day),0) as Encashment_ALW_Day,";
                    query = query + " isnull(Sum(Open_Casual_Leave_Days),0) as Open_Casual_Leave_Days,isnull(Sum(Opening_ALWL_Day),0) as Opening_ALWL_Day FROM Sap_OLD_Cum_Det";
                    query = query + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And EmpNo='" + EmpNo_Str + "'";
                    query = query + " And Attn_Year='" + UploadYear + "' And Convert(Date,FromDate,103) < Convert(Date,'" + FromDate + "',103)";
                    DT_CUM = objdata.RptEmployeeMultipleDetails(query);

                    if (DT_CUM.Rows.Count != 0)
                    {
                        DT_UP.Rows[i]["Cumulative ALW Days"] = (Convert.ToDecimal(DT_CUM.Rows[0]["Cum_ALW_Day"].ToString()) + Convert.ToDecimal(DT_UP.Rows[i]["ALW Days"].ToString())).ToString();
                        DT_UP.Rows[i]["Cumulative CL Days"] = (Convert.ToDecimal(DT_CUM.Rows[0]["Cum_CL_Day"].ToString()) + Convert.ToDecimal(DT_UP.Rows[i]["Casual Leave Days"].ToString())).ToString();

                        if ((SessionLcode == "PRECOT - A" && CatName.ToString().ToUpper() != "STAFF") || (SessionLcode == "PRECOT - C" && CatName.ToString().ToUpper() != "STAFF"))
                        {
                            DT_UP.Rows[i]["Cumulative Work Days"] = ((Convert.ToDecimal(DT_CUM.Rows[0]["Cum_Work_Day"].ToString()) + Convert.ToDecimal(DT_CUM.Rows[0]["Cum_Compoff_Day"].ToString()) + Convert.ToDecimal(DT_CUM.Rows[0]["Cum_OnDuty_Day"].ToString())) + (Convert.ToDecimal(DT_UP.Rows[i]["Working Days"].ToString()) + Convert.ToDecimal(DT_UP.Rows[i]["On Duty Days"].ToString()) + Convert.ToDecimal(DT_UP.Rows[i]["Compoff Days"].ToString()))).ToString();
                        }
                        else
                        {
                            DT_UP.Rows[i]["Cumulative Work Days"] = (Convert.ToDecimal(DT_CUM.Rows[0]["Cum_Work_Day"].ToString()) + Convert.ToDecimal(DT_UP.Rows[i]["Working Days"].ToString())).ToString();
                        }
                        DT_UP.Rows[i]["Cumulative Work Hours"] = (Convert.ToDecimal(DT_CUM.Rows[0]["Cum_Work_Hrs"].ToString()) + Convert.ToDecimal(DT_UP.Rows[i]["Working Hours"].ToString())).ToString();
                        DT_UP.Rows[i]["Cumulative Layoff Days"] = (Convert.ToDecimal(DT_CUM.Rows[0]["Cum_LayOff_Day"].ToString()) + Convert.ToDecimal(DT_UP.Rows[i]["LOD Days"].ToString())).ToString();
                        DT_UP.Rows[i]["Cumulative Layoff Hours"] = (Convert.ToDecimal(DT_CUM.Rows[0]["Cum_LayOff_Hrs"].ToString()) + Convert.ToDecimal(DT_UP.Rows[i]["Lay off Hrs"].ToString())).ToString();
                        DT_UP.Rows[i]["Cumulative NFH Days"] = (Convert.ToDecimal(DT_CUM.Rows[0]["Cum_NFH_Day"].ToString()) + Convert.ToDecimal(DT_UP.Rows[i]["NFH Days"].ToString())).ToString();
                        DT_UP.Rows[i]["Cumulative LOP Days"] = (Convert.ToDecimal(DT_CUM.Rows[0]["Cum_LOP_Day"].ToString()) + Convert.ToDecimal(DT_UP.Rows[i]["LOP Days"].ToString())).ToString();
                        DT_UP.Rows[i]["Cumulative Absent Days"] = (Convert.ToDecimal(DT_CUM.Rows[0]["Cum_Absent_Day"].ToString()) + Convert.ToDecimal(DT_UP.Rows[i]["Absent Days"].ToString())).ToString();
                        DT_UP.Rows[i]["Cumulative SickLeave Days"] = (Convert.ToDecimal(DT_CUM.Rows[0]["Cum_SickLeave_Day"].ToString()) + Convert.ToDecimal(DT_UP.Rows[i]["Sick Leave Days"].ToString())).ToString();
                        DT_UP.Rows[i]["Cumulative Accident Leave Days"] = (Convert.ToDecimal(DT_CUM.Rows[0]["Cum_Accident_Day"].ToString()) + Convert.ToDecimal(DT_UP.Rows[i]["Accident Leave Days"].ToString())).ToString();
                        DT_UP.Rows[i]["Cumulative OnDuty Days"] = (Convert.ToDecimal(DT_CUM.Rows[0]["Cum_OnDuty_Day"].ToString()) + Convert.ToDecimal(DT_UP.Rows[i]["On Duty Days"].ToString())).ToString();
                        DT_UP.Rows[i]["Cumulative Compoff Days"] = (Convert.ToDecimal(DT_CUM.Rows[0]["Cum_Compoff_Day"].ToString()) + Convert.ToDecimal(DT_UP.Rows[i]["Compoff Days"].ToString())).ToString();

                        DT_UP.Rows[i]["Cumulative LTA Days"] = (Convert.ToDecimal(DT_CUM.Rows[0]["Cum_LTA_Day"].ToString()) + Convert.ToDecimal(DT_UP.Rows[i]["LTA Leave Days"].ToString())).ToString();

                        DT_UP.Rows[i]["Encashment ALW Days"] = (Convert.ToDecimal(DT_CUM.Rows[0]["Encashment_ALW_Day"].ToString()) + Convert.ToDecimal(DT_UP.Rows[i]["Encashment ALW Days"].ToString())).ToString();
                        DT_UP.Rows[i]["Opening Casual Leave Days"] = DT_UP.Rows[i]["Opening Casual Leave Days"].ToString();//(Convert.ToDecimal(DT_CUM.Rows[0]["Open_Casual_Leave_Days"].ToString()) + Convert.ToDecimal(DT_UP.Rows[i]["Opening Casual Leave Days"].ToString())).ToString();
                        DT_UP.Rows[i]["Opening ALWLWW Days"] = DT_UP.Rows[i]["Opening ALWLWW Days"].ToString();//(Convert.ToDecimal(DT_CUM.Rows[0]["Opening_ALWL_Day"].ToString()) + Convert.ToDecimal(DT_UP.Rows[i]["Opening ALWLWW Days"].ToString())).ToString();
                    }
                }

                DataTable DT_CStatus = new DataTable();

                SSQL = " Select * from Sap_Payroll_Attn_Upload_Status where LCode='" + SessionLcode + "' ";
                SSQL = SSQL + " And Month='" + UploadMonth + "' And Convert(Date,FromDate,103)= Convert(Date,'" + FromDate + "',103)";
                SSQL = SSQL + " And Convert(Date,ToDate,103)= Convert(Date,'" + Todate + "',103) and ComfStatus='1'";
                SSQL = SSQL + " And EmpType='" + Wages + "'";

                DT_CStatus = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_CStatus.Rows.Count == 0)
                {
                    SSQL = "Delete from Sap_Payroll_Attn_Upload where Unit='" + DT_UP.Rows[0]["Unit"].ToString() + "'";
                    SSQL = SSQL + " And Catergory='" + Wages + "' And FromDate='" + DT_UP.Rows[0]["From Date"].ToString() + "'";

                    objdata.RptEmployeeMultipleDetails(SSQL);

                    SSQL = "Delete from Sap_Payroll_Attn_Upload_Status where LCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And Month='" + UploadMonth + "' And Convert(Date,FromDate,103)= Convert(Date,'" + FromDate + "',103)";
                    SSQL = SSQL + " And Convert(Date,ToDate,103)= Convert(Date,'" + Todate + "',103)";
                    SSQL = SSQL + " And EmpType='" + Wages + "'";

                    objdata.RptEmployeeMultipleDetails(SSQL);

                    SSQL = "Insert into Sap_Payroll_Attn_Upload_Status (CCode,LCode,Month,FromDate,ToDate,ComfStatus,EmpType) Values ( ";
                    SSQL = SSQL + " '" + SessionCcode + "','" + SessionLcode + "','" + UploadMonth + "','" + FromDate + "',";
                    SSQL = SSQL + " '" + Todate + "','0','" + Wages + "')";

                    objdata.RptEmployeeMultipleDetails(SSQL);

                    String constr = ConfigurationManager.AppSettings["ConnectionString"];
                    using (SqlConnection connection = new SqlConnection(constr))
                    using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection))
                    {
                        connection.Open();
                        bulkCopy.DestinationTableName = "Sap_Payroll_Attn_Upload";

                        bulkCopy.WriteToServer(DT_UP);
                        connection.Close();
                    }
                }
                string attachment = "attachment;filename=Attendance_Sap_Upload_Format_" + Convert.ToDateTime(DateTime.Now).ToString("mmss") + ".xls";
                Response.Clear();
                Response.AddHeader("content-disposition", attachment);
                Response.ContentType = "application/ms-excel";

                GvExcel.DataSource = DT_UP;
                GvExcel.DataBind();

                GvExcel.HeaderStyle.Font.Bold = true;

                System.IO.StringWriter stw = new System.IO.StringWriter();
                HtmlTextWriter htextw = new HtmlTextWriter(stw);
                GvExcel.RenderControl(htextw);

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

    private void Time_Card_PM_Unit(string TokenNo)
    {
        try
        {
            DataTable Empdata = new DataTable();

            Initial_Data_TimeCard();

            DataTable DT = new DataTable();

            DataRow dr;

            DT = (DataTable)ViewState["TimeCard"];

            SSQL = "select Designation,FirstName,DeptName,TimeIN,TimeOUT,Ist_Half_Status,IInd_Half_Status,Attn_Date_Str, ";
            SSQL = SSQL + " Shift[ShiftName],Total_Hrs From LogTime_Days ";
            SSQL = SSQL + " Where ExistingCode='" + TokenNo + "' and CONVERT(Date,Attn_Date_Str,103)>=CONVERT(Date,'" + FromDate + "',103) ";
            SSQL = SSQL + " And CONVERT(Date,Attn_Date_Str,103)<=CONVERT(Date,'" + Todate + "',103) Order by Attn_Date";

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
                    string Current_Shift = "";
                    string Previous_Shift = Empdata.Rows[0]["ShiftName"].ToString();

                    if (Current_Shift == "GENERAL" || Current_Shift == "SHIFT1" || Current_Shift == "SHIFT2" ||
                        Current_Shift == "SHIFT3" || Current_Shift == "SHIFT4")
                    {
                        Current_Shift = Empdata.Rows[0]["ShiftName"].ToString();
                    }
                    else
                    {
                        Current_Shift = "";
                    }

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

                        DataTable DT_SW = new DataTable();
                        string SWName = Empdata.Rows[j]["ShiftName"].ToString();
                        if (SWName == "SHIFT4")
                        {
                            SWName = "SHIFT3";
                        }

                        if (SWName == "GENERAL" || SWName == "SHIFT1" || SWName == "SHIFT2" ||
                        SWName == "SHIFT3" || SWName == "SHIFT4")
                        {
                            SWName = Empdata.Rows[j]["ShiftName"].ToString();
                        }
                        else
                        {
                            SWName = "";
                        }

                        if (Current_Shift == "")
                        {
                            SWName = SWName;
                            Current_Shift = SWName;
                        }
                        else
                        {
                            SWName = Current_Shift;
                        }
                        if (Empdata.Rows.Count != (j + 1))
                        {
                            if (Empdata.Rows[j]["Ist_Half_Status"].ToString() == "WP" || Empdata.Rows[j]["Ist_Half_Status"].ToString() == "WO")
                            {
                                if (Current_Shift.ToUpper() == "Shift1".ToUpper()) { Current_Shift = "SHIFT2"; }
                                else if (Current_Shift.ToUpper() == "GENERAL".ToUpper()) { Current_Shift = "GENERAL"; }
                                else if (Current_Shift.ToUpper() == "Shift2".ToUpper()) { Current_Shift = "SHIFT3"; }
                                else if (Current_Shift.ToUpper() == "Shift3".ToUpper()) { Current_Shift = "SHIFT1"; }
                                else if (Current_Shift.ToUpper() == "Shift4".ToUpper()) { Current_Shift = "SHIFT1"; }
                            }
                        }
                        if (Convert.ToDecimal(Empdata.Rows[j]["Total_Hrs"].ToString()) >= 8)
                        {
                            //if (SessionLcode.ToString().ToUpper() == "PRECOT - M".ToUpper())
                            //{

                            //}

                            //SSQL = " Select StartTime,EndTime from Shift_Mst where LocCode='" + SessionLcode + "' ";
                            //SSQL = SSQL + " and CompCode='" + SessionCcode + "' and ShiftDesc='" + SWName + "' ";

                            SSQL = "Select ShiftDesc, StartTime,EndTime,Format((cast((cast(IN_Hours_T as varchar(20)) + ':' + cast(IN_Min_T as varchar(20))) as datetime)),'hh:mm tt') as IN_Time_D,";
                            SSQL = SSQL + " Format((cast((cast(Out_Hours_T as varchar(20)) + ':' + cast(Out_Min_T as varchar(20))) as datetime)),'hh:mm tt') as OUT_Time_D from ( ";
                            SSQL = SSQL + " Select ShiftDesc, StartTime,EndTime,";
                            SSQL = SSQL + " (Case when ShiftDesc='Shift3' then FORMAT((Left(StartTime,2)-0),'00') else FORMAT((Left(StartTime,2)-1),'00') end) as IN_Hours_T,";
                            SSQL = SSQL + " (ABS(CHECKSUM(NEWID()) % (59 - 46 + 1)) + 46) as IN_Min_T,";
                            SSQL = SSQL + " ((Left(EndTime,2))) as Out_Hours_T,FORMAT((ABS(CHECKSUM(NEWID()) % (15 - 1 + 1)) + 1),'00') as Out_Min_T";
                            SSQL = SSQL + " from Shift_Mst where LocCode='" + SessionLcode + "' and CompCode='" + SessionCcode + "' and ShiftDesc='" + SWName + "'";
                            SSQL = SSQL + " ) as P";
                            DT_SW = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (Empdata.Rows[j]["IInd_Half_Status"].ToString() == "P")
                            {
                                if (DT_SW.Rows.Count != 0)
                                {
                                    //Here Logic Changes
                                    dr["TimeIN"] = DT_SW.Rows[0]["IN_Time_D"].ToString(); // DT_SW.Rows[0]["StartTime"].ToString();
                                    dr["TimeOut"] = DT_SW.Rows[0]["OUT_Time_D"].ToString(); //DT_SW.Rows[0]["EndTime"].ToString();
                                    dr["Present"] = "1.00";
                                    dr["ShiftName"] = SWName; //Empdata.Rows[j]["ShiftName"].ToString();
                                }
                                else
                                {
                                    dr["TimeIN"] = Empdata.Rows[j]["TimeIN"].ToString();
                                    dr["TimeOut"] = Empdata.Rows[j]["TimeOUT"].ToString();
                                    dr["Present"] = "1.00";
                                    dr["ShiftName"] = Empdata.Rows[j]["ShiftName"].ToString();
                                }
                            }
                            else
                            {
                                dr["TimeIN"] = "";
                                dr["TimeOut"] = "";
                                dr["Present"] = "0.00";
                                dr["ShiftName"] = "";
                            }
                        }
                        else
                        {
                            if (Empdata.Rows[j]["IInd_Half_Status"].ToString() == "P")
                            {
                                //here Shift Change Time Update
                                SSQL = "Select ShiftDesc, StartTime,EndTime,Format((cast((cast(IN_Hours_T as varchar(20)) + ':' + cast(IN_Min_T as varchar(20))) as datetime)),'hh:mm tt') as IN_Time_D,";
                                SSQL = SSQL + " Format((cast((cast(Out_Hours_T as varchar(20)) + ':' + cast(Out_Min_T as varchar(20))) as datetime)),'hh:mm tt') as OUT_Time_D from ( ";
                                SSQL = SSQL + " Select ShiftDesc, StartTime,EndTime,";
                                SSQL = SSQL + " (Case when ShiftDesc='Shift3' then FORMAT((Left(StartTime,2)-0),'00') else FORMAT((Left(StartTime,2)-1),'00') end) as IN_Hours_T,";
                                SSQL = SSQL + " (ABS(CHECKSUM(NEWID()) % (59 - 46 + 1)) + 46) as IN_Min_T,";
                                SSQL = SSQL + " ((Left(EndTime,2))) as Out_Hours_T,FORMAT((ABS(CHECKSUM(NEWID()) % (15 - 1 + 1)) + 1),'00') as Out_Min_T";
                                SSQL = SSQL + " from Shift_Mst where LocCode='" + SessionLcode + "' and CompCode='" + SessionCcode + "' and ShiftDesc='" + SWName + "'";
                                SSQL = SSQL + " ) as P";
                                DT_SW = objdata.RptEmployeeMultipleDetails(SSQL);
                                if (DT_SW.Rows.Count != 0)
                                {
                                    dr["TimeIN"] = DT_SW.Rows[0]["IN_Time_D"].ToString(); // Empdata.Rows[j]["TimeIN"].ToString();
                                    //Get Out Time
                                    SSQL = "Select format(dateadd(HOUR, " + Empdata.Rows[j]["Total_Hrs"].ToString() + ", '" + DT_SW.Rows[0]["IN_Time_D"].ToString() + "'),'hh:mm tt') as time_added";
                                    DataTable DT_KL = new DataTable();
                                    DT_KL = objdata.RptEmployeeMultipleDetails(SSQL);

                                    dr["TimeOut"] = DT_KL.Rows[0]["time_added"].ToString(); //Empdata.Rows[j]["TimeOUT"].ToString();
                                    dr["Present"] = "0.5";
                                    dr["ShiftName"] = SWName; //Empdata.Rows[j]["ShiftName"].ToString();
                                }
                                else
                                {
                                    dr["TimeIN"] = Empdata.Rows[j]["TimeIN"].ToString();
                                    dr["TimeOut"] = Empdata.Rows[j]["TimeOUT"].ToString();
                                    dr["Present"] = "1.00";
                                    dr["ShiftName"] = Empdata.Rows[j]["ShiftName"].ToString();
                                }
                            }
                            else
                            {
                                dr["TimeIN"] = "";
                                dr["TimeOut"] = "";
                                dr["Present"] = "0.00";
                                dr["ShiftName"] = "";
                            }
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

                                SSQL = "Select Top(1) ShiftName as Shift from LogTime_Days_TimeCard where Ccode='" + SessionCcode + "' And lcode='" + SessionLcode + "'";
                                SSQL = SSQL + " And EmpNo='" + TokenNo + "' And isnull(ShiftName,'') <> ''";
                                SSQL = SSQL + " And Convert(datetime,AttnDate,103) < Convert(datetime,'" + AttnDate + "',103)";
                                SSQL = SSQL + " Order by Convert(datetime,AttnDate,105) Desc";
                                DT_Shift_Prv = objdata.RptEmployeeMultipleDetails(SSQL);
                                if (DT_Shift_Prv.Rows.Count == 0)
                                {
                                    SSQL = " Select Top(1) Shift from LogTime_Days Where LocCode='" + SessionLcode + "' and ExistingCode='" + TokenNo + "' ";
                                    SSQL = SSQL + " And Convert(datetime,Attn_Date_Str,105)<Convert(datetime,'" + AttnDate + "',105)  ";
                                    SSQL = SSQL + " and Present<>0 Order by Convert(datetime,Attn_Date_Str,105) Desc ";
                                }
                                DT_Shift_Prv = objdata.RptEmployeeMultipleDetails(SSQL);

                                DataTable DT_Shift = new DataTable();
                                string ShiftName = "";

                                if (DT_Shift_Prv.Rows.Count > 0)
                                {
                                    ShiftName = DT_Shift_Prv.Rows[0]["Shift"].ToString();

                                    SSQL = "Select StartTime,EndTime from Shift_Mst where LocCode='" + SessionLcode + "' ";
                                    SSQL = SSQL + " And ShiftDesc='" + ShiftName + "'";

                                    DT_Shift = objdata.RptEmployeeMultipleDetails(SSQL);
                                }
                                else
                                {
                                    SSQL = "Select StartTime,EndTime from Shift_Mst where LocCode='" + SessionLcode + "' and ShiftDesc='SHIFT2'";

                                    DT_Shift = objdata.RptEmployeeMultipleDetails(SSQL);
                                }

                                long Random_No_Fixed = 1;
                                long Random_No_Get_IN;
                                long Random_No_Get_OUT;
                                string Final_Time_In = "";
                                string Final_Time_Out = "";
                                DataTable DT_RS_H = new DataTable();
                                string GetRndIn = GetRandom(Convert.ToInt32(Random_No_Fixed), 14);
                                Random_No_Get_IN = Convert.ToInt64(GetRndIn);

                                string GetRndOut = GetRandom(Convert.ToInt32(Random_No_Fixed), 14);
                                Random_No_Get_OUT = Convert.ToInt64(GetRndOut);

                                DateTime StartTime = Convert.ToDateTime(DT_Shift.Rows[0]["StartTime"].ToString());
                                DateTime EndTime = Convert.ToDateTime(DT_Shift.Rows[0]["EndTime"].ToString());

                                StartTime = StartTime.AddMinutes(Random_No_Get_IN);
                                EndTime = EndTime.AddMinutes(Random_No_Get_OUT);

                                Final_Time_In = Convert.ToDateTime(StartTime).ToString("hh:mm tt");
                                Final_Time_Out = Convert.ToDateTime(EndTime).ToString("hh:mm tt");

                                SSQL = " Update LogTime_Days_TimeCard Set Present='1.00',S1_Status='P',S2_Status='P',TimeIN='" + Final_Time_In + "',";
                                SSQL = SSQL + " TimeOut ='" + Final_Time_Out + "',ShiftName='" + ShiftName + "' ";
                                SSQL = SSQL + " Where Ccode='" + SessionCcode + "' and LCode='" + SessionLcode + "' and EmpNo='" + TokenNo + "'  ";
                                SSQL = SSQL + " And MONTH='" + MonthName + "' and YEAR='" + Year + "' and S1_Status Not in ('WO','H','P') ";
                                SSQL = SSQL + " And Convert(datetime,AttnDate,105) = Convert(datetime,'" + AttnDate + "',105)  ";

                                objdata.RptEmployeeMultipleDetails(SSQL);
                            }

                        }
                    }

                    //DataTable DT_TimeCard = new DataTable();

                    //SSQL = " Select EmpNo,EmpName,DeptName,Designation,AttnDate,S1_Status,S2_Status,TimeIN,TimeOut ";
                    //SSQL = SSQL + " From LogTime_Days_TimeCard where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' ";
                    //SSQL = SSQL + " And EmpNo='" + TokenNo + "' And Convert(datetime,AttnDate,105)>=Convert(datetime,'" + FromDate + "',105) ";
                    //SSQL = SSQL + " And Convert(datetime,AttnDate,105)<=Convert(datetime,'" + Todate + "',105) ";

                    //DT_TimeCard = objdata.RptEmployeeMultipleDetails(SSQL);

                    //if (DT_TimeCard.Rows.Count > 0)
                    //{
                    //    DataGrid GvExcel = new DataGrid();


                    //    GvExcel.DataSource = DT_TimeCard;
                    //    GvExcel.DataBind();

                    //    GvExcel.HeaderStyle.Font.Bold = true;


                    //    System.IO.StringWriter stw = new System.IO.StringWriter();
                    //    HtmlTextWriter htextw = new HtmlTextWriter(stw);
                    //    GvExcel.RenderControl(htextw);

                    //    Response.Write("<table>");

                    //    DataTable DT_Loc = new DataTable();

                    //    SSQL = "Select IsNull(Loc_Short,'')[LocName],IsNull(LocAddress,'')[LocAddress] from LocationMst  ";
                    //    SSQL = SSQL + " Where Ccode='" + SessionCcode + "' And LCode='" + SessionLcode + "' ";

                    //    DT_Loc = objdata.RptEmployeeMultipleDetails(SSQL);

                    //    Response.Write("<tr Font-Bold='true' align='center'>");
                    //    Response.Write("<td colspan='9'>");
                    //    Response.Write("<a style=\"font-weight:bold\"> PREMIER LIMITED - " + DT_Loc.Rows[0]["LocName"].ToString() + "</a>");
                    //    Response.Write("</td>");
                    //    Response.Write("</tr>");

                    //    Response.Write("<tr Font-Bold='true' align='center'>");
                    //    Response.Write("<td colspan='9'> <b>");
                    //    Response.Write("<a style=\"font-weight:bold\">" + DT_Loc.Rows[0]["LocAddress"].ToString() + "</a>");
                    //    Response.Write("</td>");
                    //    Response.Write("</tr>");

                    //    Response.Write("<tr Font-Bold='true' align='center'>");
                    //    Response.Write("<td colspan='9'>");
                    //    Response.Write("<a style=\"font-weight:bold\"> Attendance Report From " + FromDate + " -" + Todate + " </a>");
                    //    Response.Write("</td>");
                    //    Response.Write("</tr>");
                    //    Response.Write("</table>");

                    //    Response.Write("<table><tr></tr></table>");

                    //    Response.Write("<table>");

                    //    Response.Write("<tr Font-Bold='true' align='left'>");
                    //    Response.Write("<td><a style=\"font-weight:bold\">Name : </a ></td>");
                    //    Response.Write("<td colspan='2'><a style=\"font-weight:bold\">" + Empdata.Rows[0]["FirstName"].ToString() + " </a></td>");
                    //    Response.Write("</tr>");

                    //    Response.Write("<tr Font-Bold='true' align='left'>");
                    //    Response.Write("<td><a style=\"font-weight:bold\">Emp.Code : </a ></td>");
                    //    Response.Write("<td colspan='2'><a style=\"font-weight:bold\">" + TokenNo + " </a></td>");
                    //    Response.Write("</tr>");

                    //    Response.Write("<tr Font-Bold='true' align='left'>");
                    //    Response.Write("<td><a style=\"font-weight:bold\">Emp.Dept : </a ></td>");
                    //    Response.Write("<td colspan='1'><a style=\"font-weight:bold\">" + Empdata.Rows[0]["DeptName"].ToString() + " </a></td>");
                    //    Response.Write("<td></td>");
                    //    Response.Write("<td><a style=\"font-weight:bold\">Designation : </a ></td>");
                    //    Response.Write("<td colspan='1'><a style=\"font-weight:bold\">" + Empdata.Rows[0]["Designation"].ToString() + " </a></td>");
                    //    Response.Write("</tr></table>");

                    //    string attachment = "attachment;filename=TimeCard_Report_" + DateTime.Now.ToString("mmss") + ".xls";

                    //    Response.AddHeader("content-disposition", attachment);
                    //    Response.ContentType = "application/ms-excel";

                    //    Response.Write(stw.ToString());
                    //    Response.End();
                    //    Response.Clear();
                    //}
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
