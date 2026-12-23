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
using System.Text;
using System.Data.SqlClient;
using System.IO;
using System.Net.Mail;
using System.Drawing;
using OfficeOpenXml;
using OfficeOpenXml.Style;


public partial class HR_Reports_Report_old1 : System.Web.UI.Page
{
    System.Web.UI.WebControls.DataGrid grid =
                   new System.Web.UI.WebControls.DataGrid();
    String CurrentYear1;
    static int CurrentYear;
    string SessionCompanyName;
    string SessionLocationName;
    string SessionAdmin;
    string SessionCcode;
    string SessionLcode; string SessionUser;
    string SessionDivision; string SessionRights;
    BALDataAccess objdata = new BALDataAccess();
    //string SSQL = "";
    string ss1 = "";
    String constr = ConfigurationManager.AppSettings["ConnectionString"];
    SqlConnection con;
    string SessionUserType;
    string SessionName;
    string Date1_str;
    string Date2_str;
    string Wages_Type;
    bool Errflag = false;
    bool Errflag1 = false;

    //Mail 
    string Report_Shift_Name = "";
    string Report_Shift_Type = "";
    string Report_Shift_From_Time = "00:00";
    string Report_Shift_To_Time = "00:00";
    string Report_ToAddress = "";
    string Report_CC_Address = "";
    string Report_BCC_Address = "";
    string Report_Subject = "";
    string Report_Date_Str = "";
    string Report_Date_Str1 = "";


    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["Isadmin"] == null)
        {
            Response.Redirect("../Default.aspx");
            Response.Write("Your session expired");
        }
        else
        {

            SessionCcode = Session["Ccode"].ToString();
            SessionLcode = Session["Lcode"].ToString();
            SessionAdmin = Session["Isadmin"].ToString();
            //SessionCompanyName = Session["CompanyName"].ToString();
            //SessionLocationName = Session["LocationName"].ToString();
            SessionUserType = Session["Isadmin"].ToString();
            SessionRights = "PRECOT_ERP_HR";//Session["Rights"].ToString();
            SessionUser = Session["Usernmdisplay"].ToString();
            SessionName = Session["UserId"].ToString();

            con = new SqlConnection(constr);
            if (!IsPostBack)
            {
                Page.Title = "Spay Module | Report";
                //HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("masterpage"));
                //li.Attributes.Add("class", "droplink active open");

                // Drop_EmpCode();
                Drop_Shift();
                DropDown_Division();
                DropDown_WagesType();
                DropDown_Department();
                Drop_EmpCode();

                Financial_Year();
                Load_Route();
                Appointment_No_Load();
                btnAttendanceDetails.Visible = false;
                Between_Date_Summary_Report.Visible = false;
                Between_Date_OT_Summary_Report.Visible = false;
                Punching_Type_DIV.Visible = false;
                Div_Above_Hours.Visible = false;
                Div_Below_Hours.Visible = false;
                //if (SessionDivision != "")
                //{
                //    ddlDivision.SelectedItem.Text = SessionDivision;
                //    ddlDivision.Enabled = false;
                //    empdetails();

                //}
                // ListRptName_SelectedIndexChanged(sender, e);  

            }

        }
        Session.Remove("excel");
    }

    public void DropDown_WagesType()
    {
        DataTable dt = new DataTable();

        string query = "";
        DataTable dtdsupp = new DataTable();
        ddlWagesType.Items.Clear();
        query = "Select *from MstEmployeeType where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        ddlWagesType.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["EmpTypeCd"] = "0";
        dr["EmpType"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        ddlWagesType.DataTextField = "EmpType";
        ddlWagesType.DataValueField = "EmpTypeCd";
        ddlWagesType.DataBind();
    }

    public void Appointment_No_Load()
    {
        DataTable dt = new DataTable();

        string query = "";
        DataTable dtdsupp = new DataTable();
        txtAppointment_No.Items.Clear();
        query = "Select Distinct cast(AppNo as varchar(20)) as AppNo from Employee_Appointment where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        txtAppointment_No.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["AppNo"] = "-Select-";
        dr["AppNo"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        txtAppointment_No.DataTextField = "AppNo";
        txtAppointment_No.DataValueField = "AppNo";
        txtAppointment_No.DataBind();
    }

    public void DropDown_Division()
    {
        DataTable dt = new DataTable();

        string query = "";
        DataTable dtdsupp = new DataTable();
        ddlDivision.Items.Clear();
        query = "Select *from Division_Master where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        ddlDivision.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["Division"] = "0";
        dr["Division"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        ddlDivision.DataTextField = "Division";
        ddlDivision.DataValueField = "Division";
        ddlDivision.DataBind();


    }

    private void Load_Route()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        ddlRouteNo.Items.Clear();
        query = "Select Distinct RouteName from RouteMst";
        if (ddlVehicleType.SelectedItem.Text != "ALL")
        {
            query = query + " where Type='" + ddlVehicleType.SelectedItem.Text + "'";
        }
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        ddlRouteNo.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["RouteName"] = "ALL";
        dr["RouteName"] = "ALL";
        dtdsupp.Rows.InsertAt(dr, 0);
        ddlRouteNo.DataTextField = "RouteName";
        ddlRouteNo.DataValueField = "RouteName";
        ddlRouteNo.DataBind();
    }

    public void DropDown_Department()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        ddlDepartment.Items.Clear();
        query = "Select *from Department_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        ddlDepartment.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["DeptCode"] = "0";
        dr["DeptName"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        ddlDepartment.DataTextField = "DeptName";
        ddlDepartment.DataValueField = "DeptCode";
        ddlDepartment.DataBind();


    }

    public void Drop_EmpCode()
    {
        DataTable dt = new DataTable();

        string SSQL;

        SSQL = "";
        SSQL = "Select ExistingCode +'->'+CONVERT(varchar(10), MachineID) +'->'+ FirstName As EmpName From Employee_Mst";
        SSQL = SSQL + " Where CompCode='" + SessionCcode + "'";
        SSQL = SSQL + " and LocCode='" + SessionLcode + "' And IsActive='Yes' ";
        if (ddlDivision.SelectedItem.Text != "-Select-")
        {
            SSQL = SSQL + " and Division='" + ddlDivision.SelectedItem.Text + "' ";
        }

        //If UCase(mvarUserType) = UCase("IF User") Then
        //    SSQL = SSQL & " And PFNo <> '' And PFNo IS Not Null And PFNo <> '0' And PFNo <> 'o' And PFNo <> 'A'"
        //    SSQL = SSQL & " And PFNo <> 'NULL'"
        //End If

        //If mUserLocation <> "" Then
        //if (SessionUserType == "2")
        //{
        //    SSQL = SSQL + " And IsNonAdmin='1'";
        //}

        // End If

        SSQL = SSQL + " Order By EmpNo";

        dt = objdata.RptEmployeeMultipleDetails(SSQL);
        if (dt.Rows.Count > 0)
        {
            ddlEmpName.Items.Clear();
            ddlEmpName.Items.Add("- select -");

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                ddlEmpName.Items.Add(dt.Rows[i]["EmpName"].ToString());
            }
        }
    }
    public void empdetails()
    {
        DataTable dt = new DataTable();
        string Division = "";
        Division = ddlDivision.SelectedItem.Text;


        // ddlDivision.SelectedItem.Text = SessionDivision;



        string SSQL;

        SSQL = "";
        SSQL = "Select ExistingCode +'->'+CONVERT(varchar(10), MachineID) +'->'+ FirstName As EmpName From Employee_Mst";
        SSQL = SSQL + " Where CompCode='" + SessionCcode + "' and Division='" + ddlDivision.SelectedItem.Text + "'";
        SSQL = SSQL + " and LocCode='" + SessionLcode + "' And IsActive='Yes'";


        SSQL = SSQL + " Order By EmpNo";

        dt = objdata.RptEmployeeMultipleDetails(SSQL);

        if (dt.Rows.Count > 0)
        {
            ddlEmpName.Items.Clear();
            ddlEmpName.Items.Add("- select -");

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                ddlEmpName.Items.Add(dt.Rows[i]["EmpName"].ToString());
            }
        }
    }

    protected void ddlDivision_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataTable dt = new DataTable();

        string Division = "";
        Division = ddlDivision.SelectedItem.Text;

        if (Division != "-Select-")
        {

            Drop_EmpCode();

        }


    }
    public void Financial_Year()
    {

        CurrentYear1 = DateTime.Now.Year.ToString();
        CurrentYear = Convert.ToUInt16(CurrentYear1.ToString());
        //if (DateTime.Now.Month >= 1 && DateTime.Now.Month <= 3)
        //{
        //    CurrentYear = CurrentYear - 1;
        //}
        for (int i = 0; i < 11; i++)
        {

            string tt = (CurrentYear1);
            ddlYear.Items.Add(tt.ToString());
            CurrentYear = CurrentYear - 1;
            string cy = Convert.ToString(CurrentYear);
            CurrentYear1 = cy;
        }
    }



    public void Drop_Shift()
    {
        string SSQL;
        DataTable dt = new DataTable();
        SSQL = "";
        SSQL = "select ShiftDesc,StartTime,EndTime from Shift_Mst Where Compcode='" + SessionCcode + "'";
        SSQL = SSQL + " And LocCode='" + SessionLcode + "'";
        dt = objdata.RptEmployeeMultipleDetails(SSQL);
        if (dt.Rows.Count > 0)
        {
            ddlShift.Items.Clear();

            ddlShift.Items.Add("ALL");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                ddlShift.Items.Add(dt.Rows[i]["ShiftDesc"].ToString());
            }
            // ddlShift.Items.Add("NO SHIFT");
        }

    }

    protected void ddlRptName_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (SessionUserType != "SystemAdmin" && SessionUserType != "4")
            {
                if (ddlRptName.SelectedItem.Text == "ALL")
                {

                    string query = "";
                    DataTable DT = new DataTable();

                    query = "Select ReportName From Report_User_Rights_HR Where CompCode='" + SessionCcode + "'"; //[" + SessionRights + "]..
                    query = query + " And LocCode='" + SessionLcode + "' And ReportType='ALL' And AddRights='1' And UserName='" + SessionUser + "'";
                    query = query + " Order by Cast(ReportID as Int) ";

                    DT = objdata.RptEmployeeMultipleDetails(query);

                    ListRptName.Items.Clear();

                    if (DT.Rows.Count != 0)
                    {
                        for (int i = 0; i < DT.Rows.Count; i++)
                        {
                            ListRptName.Items.Add(DT.Rows[i]["ReportName"].ToString());
                        }
                    }

                    //ListRptName.Items.Add("DAY ATTENDANCE WITH LUNCH - DAY WISE");
                    //ListRptName.Items.Add("DAY ATTENDANCE - BETWEEN DATES");
                    //ListRptName.Items.Add("DAY ATTENDANCE - DAY WISE");
                    //ListRptName.Items.Add("DAY ATTENDANCE TOKEN NO - DAY WISE");
                    //ListRptName.Items.Add("LUNCH REPORT-DAYWISE");
                    //// ListRptName.Items.Add("ABSENT REPORT - BETWEEN DATES");

                    //// ListRptName.Items.Add("OT REPORT - BETWEEN DATES");
                    //// ListRptName.Items.Add("PAYROLL ATTENDANCE");
                    //ListRptName.Items.Add("PAYROLL ATTENDANCE");
                    ////ListRptName.Items.Add("NEW PAYROLL ATTENDANCE");
                    //ListRptName.Items.Add("MANUAL ATTENDANCE - BETWEEN DATES");
                    //ListRptName.Items.Add("ALL EMPLOYEE PROFILE");


                    //ListRptName.Items.Add("DAY ATTENDANCE - DAY WISE :: BELOW HOURS");
                    //ListRptName.Items.Add("DAY ATTENDANCE - DAY WISE :: ABOVE HOURS");
                    //ListRptName.Items.Add("DAY ATTENDANCE - DAY WISE :: BETWEEN HOURS");
                    //ListRptName.Items.Add("EMPLOYEE ID CARD FORMAT");
                    ////ListRptName.Items.Add("BELOW FOUR HOURS");
                    ////ListRptName.Items.Add("BELOW EIGHT HOURS");
                    ////ListRptName.Items.Add("ABOVE FOURTEEN HOURS");
                    ////ListRptName.Items.Add("ABSENT REPORT DAY WISE");

                    ////ListRptName.Items.Add("LATE IN");
                    ////ListRptName.Items.Add("LATE IN NEW");
                    ////ListRptName.Items.Add("EARLY OUT");
                    ////ListRptName.Items.Add("EARLY OUT NEW");
                    ////ListRptName.Items.Add("EMPLOYEE LONG ABSENT REPORT");
                    //ListRptName.Items.Add("MANUAL ATTENDANCE DAY WISE");
                    // ListRptName.Items.Add("PAYROLL OT HOURS");
                    ////ListRptName.Items.Add("DAY ATTENDANCE WITH OT HOURS");
                    ////ListRptName.Items.Add("EMPLOYEE WISE MUSTER REPORT");
                    ////ListRptName.Items.Add("LUNCH TIME REPORT");
                    ////ListRptName.Items.Add("DEPARTMENT SALARY CONSOLDIDATE REPORT");
                    ////  ListRptName.Items.Add("GRACE TIME DEDUCTION");
                    ////ListRptName.Items.Add("OT EMPLOYEE LIST");
                    // ListRptName.Items.Add("SALARY CONSOLDIDATE REPORT");
                    //ListRptName.Items.Add("TOTAL DAYS SUMMARY REPORT");
                    ////ListRptName.Items.Add("WEEKLY OT SLIP");
                }
                if (ddlRptName.SelectedItem.Text == "SPECIFIC")
                {
                    string query = "";
                    DataTable DT = new DataTable();

                    query = "Select ReportName from Report_User_Rights_HR where CompCode='" + SessionCcode + "'";//[" + SessionRights + "]..
                    query = query + " And LocCode='" + SessionLcode + "' And ReportType='SPECIFIC' And AddRights='1' And UserName='" + SessionUser + "'";
                    query = query + " Order by Cast(ReportID as Int) ";

                    DT = objdata.RptEmployeeMultipleDetails(query);
                    ListRptName.Items.Clear();
                    if (DT.Rows.Count != 0)
                    {
                        for (int i = 0; i < DT.Rows.Count; i++)
                        {
                            ListRptName.Items.Add(DT.Rows[i]["ReportName"].ToString());
                        }
                    }
                    //ListRptName.Items.Clear();
                    //ListRptName.Items.Add("EMPLOYEE WISE DAY ATTENDANCE - BETWEEN DATES");
                    //ListRptName.Items.Add("EMPLOYEE FULL PROFILE");
                    ////ListRptName.Items.Add("DEPARTMENT WISE EMPLOYEE DETAILS");
                    ////ListRptName.Items.Add("DEPARTMENT SALARY CONSOLDIDATE REPORT");
                    //// ListRptName.Items.Add("TOTAL DAYS SUMMARY REPORT");

                }

                if (ddlRptName.SelectedItem.Text == "ABSTRACT")
                {
                    string query = "";
                    DataTable DT = new DataTable();

                    query = "Select ReportName From Report_User_Rights_HR where CompCode='" + SessionCcode + "'";//[" + SessionRights + "]..
                    query = query + " And LocCode='" + SessionLcode + "' And ReportType='ABSTRACT' And AddRights='1' And UserName='" + SessionUser + "'";
                    query = query + " Order by Cast(ReportID as Int) ";


                    DT = objdata.RptEmployeeMultipleDetails(query);
                    ListRptName.Items.Clear();
                    if (DT.Rows.Count != 0)
                    {
                        for (int i = 0; i < DT.Rows.Count; i++)
                        {
                            ListRptName.Items.Add(DT.Rows[i]["ReportName"].ToString());
                        }
                    }

                    //ListRptName.Items.Clear();
                    //ListRptName.Items.Add("DAY EMPLOYEE SUMMARY");
                    //ListRptName.Items.Add("DAY ATTENDANCE SUMMARY");
                    //ListRptName.Items.Add("MISMATCH SHIFT REPORT - DAY WISE");
                    //ListRptName.Items.Add("EMPLOYEE NEW JOINING");
                    //ListRptName.Items.Add("EMPLOYEE RESIGN");
                    ////ListRptName.Items.Add("MALE FEMALE COUNT REPORT");
                    //ListRptName.Items.Add("PRESENT ABSENT STRENGTH REPORT");
                    //ListRptName.Items.Add("SALARY COVER REPORT");              
                }
                if (ddlRptName.SelectedItem.Text == "OTHERS")
                {
                    string query = "";
                    DataTable DT = new DataTable();
                    query = "Select ReportName from Report_User_Rights_HR where CompCode='" + SessionCcode + "'";//[" + SessionRights + "]..
                    query = query + " And LocCode='" + SessionLcode + "' And ReportType='OTHERS' And AddRights='1' And UserName='" + SessionUser + "'";
                    query = query + " Order by Cast(ReportID as Int) ";

                    DT = objdata.RptEmployeeMultipleDetails(query);
                    ListRptName.Items.Clear();
                    if (DT.Rows.Count != 0)
                    {
                        for (int i = 0; i < DT.Rows.Count; i++)
                        {
                            ListRptName.Items.Add(DT.Rows[i]["ReportName"].ToString());
                        }
                    }

                    //ListRptName.Items.Clear();

                    //ListRptName.Items.Add("EMPLOYEE MASTER");
                    //// ListRptName.Items.Add("BREAK TIME");
                    //ListRptName.Items.Add("LEAVE DETAILS DAY ATTENDANCE - BETWEEN DATES");
                    //ListRptName.Items.Add("GRACE TIME DAYWISE");
                    //ListRptName.Items.Add("GRACE TIME DAY ATTENDANCE - BETWEEN DATES");
                    //ListRptName.Items.Add("SHIFT REPORT");
                    //ListRptName.Items.Add("UNMATCH-SHIFT REPORT");
                    //ListRptName.Items.Add("WEEK-OFF REPORT");
                    //ListRptName.Items.Add("FORM6-NFH");
                    //ListRptName.Items.Add("NIGHT SHIFT REPORTS");

                    //ListRptName.Items.Add("DEACTIVATED EMPLOYEE REPORT");
                    //ListRptName.Items.Add("HOSTEL MALE FEMALE REPORT");
                    //ListRptName.Items.Add("MACHINE MANIPULATION REPORT");
                    //ListRptName.Items.Add("DAY ATTENDANCE CHART");
                    //ListRptName.Items.Add("MALE FEMALE CHAT");
                    //ListRptName.Items.Add("TEST1");
                    //ListRptName.Items.Add("TEST2");
                }
                if (ddlRptName.SelectedItem.Text == "STATUTORY REPORTS")
                {
                    string query = "";
                    DataTable DT = new DataTable();

                    query = "Select ReportName from Report_User_Rights_HR where CompCode='" + SessionCcode + "'";//[" + SessionRights + "]..
                    query = query + " And LocCode='" + SessionLcode + "' And ReportType='STATUTORY REPORTS' And AddRights='1' And UserName='" + SessionUser + "'";
                    query = query + " Order by Cast(ReportID as Int) ";

                    DT = objdata.RptEmployeeMultipleDetails(query);
                    ListRptName.Items.Clear();
                    if (DT.Rows.Count != 0)
                    {
                        for (int i = 0; i < DT.Rows.Count; i++)
                        {
                            ListRptName.Items.Add(DT.Rows[i]["ReportName"].ToString());
                        }
                    }
                }
                if (ddlRptName.SelectedItem.Text == "TIME MANAGEMENT REPORT")
                {
                    string query = "";
                    DataTable DT = new DataTable();

                    query = "Select ReportName from Report_User_Rights_HR where CompCode='" + SessionCcode + "'";//[" + SessionRights + "]..
                    query = query + " And LocCode='" + SessionLcode + "' And ReportType='TIME MANAGEMENT REPORT' And AddRights='1' ";
                    query = query + " And UserName='" + SessionUser + "' Order by Cast(ReportID as Int)";

                    DT = objdata.RptEmployeeMultipleDetails(query);

                    ListRptName.Items.Clear();
                    if (DT.Rows.Count != 0)
                    {
                        for (int i = 0; i < DT.Rows.Count; i++)
                        {
                            ListRptName.Items.Add(DT.Rows[i]["ReportName"].ToString());
                        }
                    }
                }
                if (ddlRptName.SelectedItem.Text == "LEAVE MANAGEMENT")
                {
                    string query = "";
                    DataTable DT = new DataTable();

                    query = "Select ReportName from Report_User_Rights_HR where CompCode='" + SessionCcode + "'";//[" + SessionRights + "]..
                    query = query + " And LocCode='" + SessionLcode + "' And ReportType='LEAVE MANAGEMENT' And AddRights='1' And UserName='" + SessionUser + "'";
                    query = query + " Order by Cast(ReportID as Int) ";

                    DT = objdata.RptEmployeeMultipleDetails(query);
                    ListRptName.Items.Clear();
                    if (DT.Rows.Count != 0)
                    {
                        for (int i = 0; i < DT.Rows.Count; i++)
                        {
                            ListRptName.Items.Add(DT.Rows[i]["ReportName"].ToString());
                        }
                    }
                }
                if (ddlRptName.SelectedItem.Text == "MAN MANAGEMENT")
                {
                    string query = "";
                    DataTable DT = new DataTable();

                    query = "Select ReportName from Report_User_Rights_HR where CompCode='" + SessionCcode + "'";//[" + SessionRights + "]..
                    query = query + " And LocCode='" + SessionLcode + "' And ReportType='MAN MANAGEMENT' And AddRights='1' And UserName='" + SessionUser + "'";
                    query = query + " Order by Cast(ReportID as Int) ";

                    DT = objdata.RptEmployeeMultipleDetails(query);
                    ListRptName.Items.Clear();
                    if (DT.Rows.Count != 0)
                    {
                        for (int i = 0; i < DT.Rows.Count; i++)
                        {
                            ListRptName.Items.Add(DT.Rows[i]["ReportName"].ToString());
                        }
                    }
                }
                if (ddlRptName.SelectedItem.Text == "PAYROLL MANAGEMENT")
                {
                    string query = "";
                    DataTable DT = new DataTable();
                    query = "Select ReportName From Report_User_Rights_HR where CompCode='" + SessionCcode + "'";//[" + SessionRights + "]..
                    query = query + " And LocCode='" + SessionLcode + "' And ReportType='PAYROLL MANAGEMENT' And AddRights='1' And UserName='" + SessionUser + "'";
                    query = query + " Order by Cast(ReportID as Int) ";

                    DT = objdata.RptEmployeeMultipleDetails(query);
                    ListRptName.Items.Clear();
                    if (DT.Rows.Count != 0)
                    {
                        for (int i = 0; i < DT.Rows.Count; i++)
                        {
                            ListRptName.Items.Add(DT.Rows[i]["ReportName"].ToString());
                        }
                    }
                }


            }
            else
            {
                if (ddlRptName.SelectedItem.Text == "ALL")
                {
                    ListRptName.Items.Clear();
                    ListRptName.Items.Add("DAY ATTENDANCE - DAY WISE");
                    //ListRptName.Items.Add("DAY ATTENDANCE - SHIFT WISE");
                    //ListRptName.Items.Add("DAY ATTENDANCE TOKEN NO - DAY WISE");
                    ListRptName.Items.Add("DAY ATTENDANCE WITH LUNCH - DAY WISE");
                    ListRptName.Items.Add("LUNCH REPORT-DAYWISE");
                    ListRptName.Items.Add("DAY ATTENDANCE - BETWEEN DATES");
                    ListRptName.Items.Add("ABSENT REPORT :: DAY WISE");
                    //ListRptName.Items.Add("ABSENT REPORT - BETWEEN DATES");
                    //ListRptName.Items.Add("WEEKLY OT HOURS");
                    ListRptName.Items.Add("PAYROLL ATTENDANCE");
                    ListRptName.Items.Add("MANUAL ATTENDANCE - DAY DATES");
                    ListRptName.Items.Add("MANUAL ATTENDANCE - BETWEEN DATES");
                    //ListRptName.Items.Add("ALL EMPLOYEE PROFILE");
                    ListRptName.Items.Add("EMPLOYEE PROFILE");
                    //ListRptName.Items.Add("BUS ROUTE");
                    //ListRptName.Items.Add("REGULAR EMPLOYEE TRANSPORT");
                    //ListRptName.Items.Add("SPINNING INCENTIVE DAYS");
                    //ListRptName.Items.Add("SPINNING INCENTIVE SHIFT WISE");
                    ListRptName.Items.Add("LONG LEAVE ABSENT - BETWEEN DATES");
                    ListRptName.Items.Add("EMPLOYEE ID CARD FORMAT");
                    ListRptName.Items.Add("PARENTS ID CARD FORMAT");
                    ListRptName.Items.Add("DAY ATTENDANCE - DAY WISE :: BELOW HOURS");
                    ListRptName.Items.Add("DAY ATTENDANCE - DAY WISE :: ABOVE HOURS");
                    ListRptName.Items.Add("DAY ATTENDANCE - DAY WISE :: BETWEEN HOURS");
                    ListRptName.Items.Add("SHIFT WiSE PRESENT TOTAL DAYS");
                    ListRptName.Items.Add("LATE IN COUNT");
                    ListRptName.Items.Add("RIGHT TIME INCENTIVE");
                    //ListRptName.Items.Add("SCHEDULED LEAVE REPORT");
                    //ListRptName.Items.Add("DAY ATTENDANCE - DAY WISE WITH WORKING HOUSE");
                    ////ListRptName.Items.Add("ABOVE FOURTEEN HOURS");
                    ////ListRptName.Items.Add("ABSENT REPORT DAY WISE");

                    ListRptName.Items.Add("LATE COMMERS");
                    //ListRptName.Items.Add("LATE IN NEW");
                    ////ListRptName.Items.Add("EARLY OUT");
                    ////ListRptName.Items.Add("EARLY OUT NEW");
                    ////ListRptName.Items.Add("EMPLOYEE LONG ABSENT REPORT");
                    //ListRptName.Items.Add("MANUAL ATTENDANCE DAY WISE");
                    // ListRptName.Items.Add("PAYROLL OT HOURS");
                    ////ListRptName.Items.Add("DAY ATTENDANCE WITH OT HOURS");
                    ////ListRptName.Items.Add("EMPLOYEE WISE MUSTER REPORT");
                    ////ListRptName.Items.Add("LUNCH TIME REPORT");
                    ////ListRptName.Items.Add("DEPARTMENT SALARY CONSOLDIDATE REPORT");
                    //// ListRptName.Items.Add("GRACE TIME DEDUCTION");
                    ////ListRptName.Items.Add("OT EMPLOYEE LIST");
                    //  ListRptName.Items.Add("SALARY CONSOLDIDATE REPORT");
                    //ListRptName.Items.Add("TOTAL DAYS SUMMARY REPORT");
                    ////ListRptName.Items.Add("WEEKLY OT SLIP");
                }
                if (ddlRptName.SelectedItem.Text == "SPECIFIC")
                {
                    ListRptName.Items.Clear();
                    ListRptName.Items.Add("EMPLOYEE WISE DAY ATTENDANCE - BETWEEN DATES");
                    ListRptName.Items.Add("EMPLOYEE FULL PROFILE");
                    ListRptName.Items.Add("EMPLOYEE HISTORY");
                    ListRptName.Items.Add("EMPLOYEE CONFIRMATION ORDER");
                    ListRptName.Items.Add("EMPLOYEE RELIEVING ORDER");
                    //ListRptName.Items.Add("DEPARTMENT WISE EMPLOYEE DETAILS");
                    ////ListRptName.Items.Add("DEPARTMENT SALARY CONSOLDIDATE REPORT");

                }

                if (ddlRptName.SelectedItem.Text == "ABSTRACT")
                {
                    ListRptName.Items.Clear();
                    //ListRptName.Items.Add("LUNCH REPORT BETWEEN DATES");
                    ListRptName.Items.Add("DAY ATTN. MAN DAYS WITH PERCENTAGE");
                    //ListRptName.Items.Add("MAN DAYS REPORT ABSTRACT");
                    ListRptName.Items.Add("DEPARTMENT ABSTRACT REPORT");
                    ListRptName.Items.Add("DAY EMPLOYEE SUMMARY");
                    ListRptName.Items.Add("DAY ATTENDANCE SUMMARY");
                    ListRptName.Items.Add("MISMATCH SHIFT REPORT - DAY WISE");

                    ListRptName.Items.Add("FORM-I WORK MEN PERMANENT");
                    ListRptName.Items.Add("FORM6-NFH");

                    ListRptName.Items.Add("FORM 22");
                    ListRptName.Items.Add("FORM-12");
                    ListRptName.Items.Add("FORM-15");
                    ListRptName.Items.Add("FORM-25B");

                    ListRptName.Items.Add("ADOLESCENT REPORT");
                    //ListRptName.Items.Add("SALARY COVER REPORT");
                    //ListRptName.Items.Add("SALARY COVER ABSTRACT");
                    //ListRptName.Items.Add("BONUS COVER REPORT");
                    //ListRptName.Items.Add("Department Min & Max Wages");
                    //ListRptName.Items.Add("Designation Wise Worker Employed");
                    ListRptName.Items.Add("MALE FEMALE COUNT REPORT");
                    //ListRptName.Items.Add("MONTHLY OT PAYSLIP");
                    //ListRptName.Items.Add("MONTHLY OT CHECKLIST");
                    //ListRptName.Items.Add("DAY EMPLOYEE SUMMARY FOR WORKER IN");
                    //ListRptName.Items.Add("DAY EMPLOYEE SUMMARY BETWEEN DATES FOR WORKER IN");
                    //ListRptName.Items.Add("EMPLOYEE NEW JOINING");
                    //ListRptName.Items.Add("EMPLOYEE RESIGN");

                    ////ListRptName.Items.Add("MALE FEMALE COUNT REPORT");
                    //ListRptName.Items.Add("PRESENT ABSENT STRENGTH REPORT");
                    //ListRptName.Items.Add("SALARY COVER REPORT");   

                    //ListRptName.Items.Add("UNPAID SALARY COVER REPORT");
                    //ListRptName.Items.Add("COVER ABSTRACT REPORT");
                }
                if (ddlRptName.SelectedItem.Text == "STATUTORY REPORTS")
                {
                    ListRptName.Items.Add("FORM-12");
                    ListRptName.Items.Add("FORM-15");
                    ListRptName.Items.Add("FORM-25B");
                }
                if (ddlRptName.SelectedItem.Text == "OTHERS")
                {
                    ListRptName.Items.Clear();
                    //ListRptName.Items.Add("HOSTEL BREAK TIME");
                    //ListRptName.Items.Add("RECURITMENT SUMMARY REPORTS");
                    //ListRptName.Items.Add("RECURITMENT DETAIL REPORTS");
                    //ListRptName.Items.Add("LUNCH LATEIN REPORT");
                    //ListRptName.Items.Add("LUNCH ImproperPunch");
                    //ListRptName.Items.Add("LUNCH IMPROPER AND LATEIN BETWEEN DATES");
                    //ListRptName.Items.Add("CommunityWise Employee Count");
                    //ListRptName.Items.Add("EMPLOYEE MASTER");
                    //// ListRptName.Items.Add("BREAK TIME");
                    //ListRptName.Items.Add("LEAVE DETAILS DAY ATTENDANCE - BETWEEN DATES");
                    //ListRptName.Items.Add("GRACE TIME DAYWISE");
                    //ListRptName.Items.Add("GRACE TIME DAY ATTENDANCE - BETWEEN DATES");
                    //ListRptName.Items.Add("SHIFT REPORT");
                    //ListRptName.Items.Add("UNMATCH-SHIFT REPORT");
                    //ListRptName.Items.Add("WEEK-OFF REPORT");
                    //ListRptName.Items.Add("FORM6-NFH");
                    //ListRptName.Items.Add("NIGHT SHIFT REPORTS");
                    //ListRptName.Items.Add("DEACTIVATED EMPLOYEE REPORT");
                    //ListRptName.Items.Add("HOSTEL MALE FEMALE REPORT");
                    //ListRptName.Items.Add("MACHINE MANIPULATION REPORT");
                    //ListRptName.Items.Add("DAY ATTENDANCE CHART");
                    //ListRptName.Items.Add("MALE FEMALE CHAT");
                    //ListRptName.Items.Add("TEST1");
                    //ListRptName.Items.Add("TEST2");


                }
            }
        }
        catch (Exception ex)
        {

        }
    }
    protected void btnReport_Click(object sender, EventArgs e)
    {
        try
        {
            string status;
            if (chkapproval.Checked == true)
            {
                status = "Approval";
            }
            else
            {
                status = "Pending";
            }

            if (RptLabel.Text == "APPOINTMENT LETTER")
            {

                if (txtAppointment_No.SelectedValue == "-Select-")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select the Appointment No...');", true);
                }
                //else if (txtTodate.Text == "")
                //{
                //    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter ToDate');", true);
                //}
                else
                {
                    //string TempWages = ddlWagesType.SelectedItem.Text.Replace("&", "_");
                    ResponseHelper.Redirect("HR_AppointmentLetter.aspx?AppNo=" + txtAppointment_No.SelectedItem.Text, "_blank", "");
                }
            }

            if (RptLabel.Text == "EMPLOYEE RELIEVING ORDER")
            {
                if (txtTokenNo.Text == "" || ddlEmpName.SelectedItem.Text == "-Select-")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('Please Select the Employee Token Number');", true);
                }
                else
                {
                    ResponseHelper.Redirect("HR_RptEmployee_Relieving_Order.aspx?Status=" + status + " &TokenNo=" + txtTokenNo.Text + "&Division=" + ddlDivision.SelectedItem.Text, "_blank", "");
                }
            }

            if (RptLabel.Text == "EMPLOYEE CONFIRMATION ORDER")
            {
                if (txtTokenNo.Text == "" || ddlEmpName.SelectedItem.Text == "-Select-")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('Please Select the Employee Token Number');", true);
                }
                else
                {
                    ResponseHelper.Redirect("HR_RptEmployee_Confirm_Order.aspx?Status=" + status + " &TokenNo=" + txtTokenNo.Text + "&Division=" + ddlDivision.SelectedItem.Text, "_blank", "");
                }
            }

            if (RptLabel.Text == "EMPLOYEE PROFILE")
            {
                ResponseHelper.Redirect("HR_EmployeeProfile.aspx?Division=" + ddlDivision.SelectedItem.Text, "_blank", "");
            }

            if (RptLabel.Text == "DAY ATTN. MAN DAYS WITH PERCENTAGE")
            {
                if (ddlShift.SelectedItem.Text == "- select -")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter Shift');", true);
                }
                else if (txtFrmdate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate');", true);
                }
                else
                {
                    ResponseHelper.Redirect("DayAttnManDaysWithPer.aspx?Division=" + ddlDivision.SelectedItem.Text + "&ShiftType1=" + ddlShift.SelectedValue + "&Date=" + txtFrmdate.Text, "_blank", "");
                }
            }

            if (RptLabel.Text == "FORM-I WORK MEN PERMANENT")
            {
                string Wages = "";
                string TempWages = "";
                if (ddlWagesType.SelectedItem.Text != "-Select-")
                {
                    Wages = ddlWagesType.SelectedItem.Text;
                }
                if (Wages != "")
                {
                    TempWages = Wages.Replace("&", "_");
                }
                ResponseHelper.Redirect("HR_FormI_WorkMenPermanent_PDF.aspx?FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&WagesType=" + TempWages, "_blank", "");

            }

            if (RptLabel.Text == "FORM-15")
            {
                if (ddlWagesType.SelectedItem.Text == "-Select-")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter Wages Type');", true);
                }
                else if (txtFrmdate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate');", true);
                }
                else if (txtTodate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter ToDate');", true);
                }
                else if (ddlYear.SelectedItem.Text == "- select -")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select Year');", true);
                }
                else
                {
                    //DateTime date1;
                    //DateTime date2;
                    //date1 = Convert.ToDateTime(txtFrmdate.Text);
                    //date2 = Convert.ToDateTime(txtTodate.Text);
                    //string monthname = date1.ToString("MMMM");
                    //string Year = ddlYear.SelectedItem.Text;
                    //string[] Fyear = Year.Split('-');
                    //string First_Year = Fyear[0];
                    //string Second_Year = Fyear[1];

                    //string FromDate = "01/04/" + First_Year.ToString();
                    //string Todate = "31/03/" + Second_Year.ToString();

                    //DateTime FDate = Convert.ToDateTime(FromDate.ToString());
                    //DateTime TDate = Convert.ToDateTime(Todate.ToString());


                    //if (date1 >= FDate && date2 <= TDate)
                    //{
                    string TempWages = ddlWagesType.SelectedItem.Text.Replace("&", "_");
                    ResponseHelper.Redirect("HR_Form_15_PDF_Rpt.aspx?FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&WagesType=" + TempWages + "&Year=" + ddlYear.SelectedItem.Text, "_blank", "");

                    //}
                    //else
                    //{
                    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Check Finacial Year');", true);
                    //}

                    //ResponseHelper.Redirect("Form15.aspx?FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&WagesType=" + ddlWagesType.SelectedItem.Text + "&Year=" + ddlYear.SelectedItem.Text, "_blank", "");
                }
            }

            if (RptLabel.Text == "MAN DAYS REPORT ABSTRACT")
            {

                if (ddlShift.SelectedItem.Text == "- select -")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter Shift');", true);
                }
                else if (txtFrmdate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate');", true);
                }
                else
                {
                    ResponseHelper.Redirect("ManDayReportAbstract.aspx?Division=" + ddlDivision.SelectedItem.Text + "&ShiftType1=" + ddlShift.SelectedValue + "&Date=" + txtFrmdate.Text, "_blank", "");
                }
            }

            if (RptLabel.Text == "LUNCH REPORT BETWEEN DATES")
            {
                string TempWages = ddlWagesType.SelectedItem.Text.Replace("&", "_");
                if (txtFrmdate.Text != "" && txtTodate.Text != "")
                {
                    //ResponseHelper.Redirect("MusterReportBWDates.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&Wages=" + TempWages, "_blank", "");
                    ResponseHelper.Redirect("LunchReportBWDates.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&Wages=" + TempWages + "&Status=" + status + "&TokenNo=" + txtTokenNo.Text, "_blank", "");
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate and ToDate');", true);
                }
            }

            if (RptLabel.Text == "DAY ATTENDANCE - DAY WISE WITH WORKING HOUSE")
            {

                if (ddlShift.SelectedItem.Text == "- select -")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter Shift');", true);
                }
                else if (txtFrmdate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate');", true);
                }
                else
                {
                    ResponseHelper.Redirect("DayAttendanceWorkingHouseReport.aspx?Division=" + ddlDivision.SelectedItem.Text + "&ShiftType1=" + ddlShift.SelectedValue + "&Status=" + status + "&Date=" + txtFrmdate.Text, "_blank", "");
                }
            }

            if (RptLabel.Text == "DAY EMPLOYEE SUMMARY FOR WORKER IN")
            {
                if (ddlShift.SelectedItem.Text == "- select -")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter Shift');", true);
                }
                else if (txtFrmdate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate');", true);
                }
                else
                {
                    ResponseHelper.Redirect("improperWorkerIn.aspx?Division=" + ddlDivision.SelectedItem.Text + "&ShiftType1=" + ddlShift.SelectedValue + "&status=" + status + "&Date=" + txtFrmdate.Text, "_blank", "");
                }
            }

            if (RptLabel.Text == "MALE FEMALE COUNT REPORT")
            {

                if (ddlShift.SelectedItem.Text == "- select -")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter Shift');", true);
                }
                else if (txtFrmdate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate');", true);
                }
                else
                {
                    ResponseHelper.Redirect("HR_MaleFemaleCountReport.aspx?Division=" + ddlDivision.SelectedItem.Text + "&ShiftType1=" + ddlShift.SelectedValue + "&Date=" + txtFrmdate.Text, "_blank", "");
                }
            }

            if (RptLabel.Text == "DAY ATTENDANCE - DAY WISE")
            {
                Session["excel"] = "No";
                if (ddlShift.SelectedItem.Text == "- select -")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter Shift');", true);
                }
                else if (txtFrmdate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate');", true);
                }
                else
                {

                    ResponseHelper.Redirect("HR_DayAttendanceDayWise.aspx?ReportName=" + "DAY ATTENDANCE - DAY WISE" + "&Division=" + ddlDivision.SelectedItem.Text + "&Punching_Type=" + txtPunching_Type.SelectedValue + "&ShiftType1=" + ddlShift.SelectedValue + "&Status=" + status + "&Date=" + txtFrmdate.Text, "_blank", "");
                }
            }

            if (RptLabel.Text == "DEPARTMENT ABSTRACT REPORT")
            {

                if (ddlShift.SelectedItem.Text == "- select -")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter Shift');", true);
                }
                else if (txtFrmdate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate');", true);
                }
                else
                {
                    ResponseHelper.Redirect("HR_DepartmentAbstractRpt.aspx?Division=" + ddlDivision.SelectedItem.Text + "&ShiftType1=" + ddlShift.SelectedValue + "&Date=" + txtFrmdate.Text, "_blank", "");
                }
            }

            if (RptLabel.Text == "LUNCH REPORT-DAYWISE")
            {

                if (ddlShift.SelectedItem.Text == "- select -")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter Shift');", true);
                }
                else if (txtFrmdate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate');", true);
                }
                else
                {
                    ResponseHelper.Redirect("LunchReportDaywise.aspx?Division=" + ddlDivision.SelectedItem.Text + "&ShiftType1=" + ddlShift.SelectedValue + "&status=" + status + "&Date=" + txtFrmdate.Text, "_blank", "");
                }
            }

            if (RptLabel.Text == "EMPLOYEE FULL PROFILE")
            {
                if (ddlEmpName.SelectedItem.Text == "- select -")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select EmpName');", true);
                }
                else
                {
                    ResponseHelper.Redirect("HR_EmployeeFull.aspx?Division=" + ddlDivision.SelectedItem.Text + "&status=" + status + "&Empcode=" + ddlEmpName.SelectedItem.Text, "_blank", "");
                }
            }

            if (RptLabel.Text == "EMPLOYEE HISTORY")
            {
                if (ddlEmpName.SelectedItem.Text == "- select -")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select EmpName');", true);
                }
                else
                {
                    ResponseHelper.Redirect("HR_EmployeeHistory.aspx?Division=" + ddlDivision.SelectedItem.Text + "&status=" + status + "&Empcode=" + ddlEmpName.SelectedItem.Text, "_blank", "");
                }
            }

            if (RptLabel.Text == "EMPLOYEE JOIN AND RELEAVING DETTAILS")
            {
                if (ddlWagesType.SelectedItem.Text == "-Select-")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select Wages Type');", true);
                }
                else if (txtFrmdate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate');", true);
                }
                else if (txtTodate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter ToDate');", true);
                }
                else
                {
                    ResponseHelper.Redirect("HR_EmployeeJoinReleavingDet.aspx?Wages=" + ddlWagesType.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text, "_blank", "");
                }
            }

            if (RptLabel.Text == "MISMATCH SHIFT REPORT - DAY WISE")
            {

                //if (ddlShift.SelectedItem.Text == "ALL")
                //{
                //    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter Shift');", true);
                //}else

                if (txtFrmdate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate');", true);
                }
                else if (txtTodate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter ToDate');", true);
                }
                else
                {
                    ResponseHelper.Redirect("HR_MismatchReport.aspx?Division=" + ddlDivision.SelectedItem.Text + "&ShiftType1=" + ddlShift.SelectedValue + "&status=" + status + "&FDate=" + txtFrmdate.Text + "&TDate=" + txtTodate.Text, "_blank", "");
                }
            }

            if (RptLabel.Text == "DAY ATTENDANCE WITH LUNCH - DAY WISE")
            {

                if (ddlShift.SelectedItem.Text == "- select -")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter Shift');", true);
                }
                else if (txtFrmdate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate');", true);
                }
                else
                {
                    ResponseHelper.Redirect("DayAttendancewithLunch.aspx?Division=" + ddlDivision.SelectedItem.Text + "&ShiftType1=" + ddlShift.SelectedValue + "&status=" + status + "&Date=" + txtFrmdate.Text, "_blank", "");
                }
            }

            if (RptLabel.Text == "DAY ATTENDANCE TOKEN NO - DAY WISE")
            {

                if (ddlShift.SelectedItem.Text == "- select -")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter Shift');", true);
                }
                else if (txtFrmdate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate');", true);
                }
                else
                {
                    ResponseHelper.Redirect("DayAttendanceTokenWise.aspx?Division=" + ddlDivision.SelectedItem.Text + "&ShiftType1=" + ddlShift.SelectedValue + "&Status=" + status + "&Date=" + txtFrmdate.Text, "_blank", "");
                }
            }

            if (RptLabel.Text == "DAY EMPLOYEE SUMMARY")
            {
                if (ddlShift.SelectedItem.Text == "- select -")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter Shift');", true);
                }
                else if (txtFrmdate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate');", true);
                }
                else
                {
                    ResponseHelper.Redirect("HR_improper.aspx?Division=" + ddlDivision.SelectedItem.Text + "&ShiftType1=" + ddlShift.SelectedValue + "&status=" + status + "&Date=" + txtFrmdate.Text, "_blank", "");
                }
            }

            if (RptLabel.Text == "WEEKLY OT HOURS")
            {

                string TempWages = ddlWagesType.SelectedItem.Text.Replace("&", "_");
                if (txtFrmdate.Text != "" && txtTodate.Text != "")
                {
                    ResponseHelper.Redirect("WeeklyOTHours.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&Wages=" + TempWages, "_blank", "");
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate and ToDate');", true);
                }
            }

            if (RptLabel.Text == "MONTHLY OT PAYSLIP")
            {

                string TempWages = ddlWagesType.SelectedItem.Text.Replace("&", "_");
                if (txtFrmdate.Text != "" && txtTodate.Text != "")
                {
                    ResponseHelper.Redirect("WeeklyOTHours_Monthly.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&Wages=" + TempWages, "_blank", "");
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate and ToDate');", true);
                }
            }

            if (RptLabel.Text == "MONTHLY OT CHECKLIST")
            {

                string TempWages = ddlWagesType.SelectedItem.Text.Replace("&", "_");
                if (txtFrmdate.Text != "" && txtTodate.Text != "")
                {
                    ResponseHelper.Redirect("WeeklyOTHours_Monthly_Checklist.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&Wages=" + TempWages, "_blank", "");
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate and ToDate');", true);
                }
            }

            if (RptLabel.Text == "MANUAL ATTENDANCE - DAY DATES")
            {

                if (ddlShift.SelectedItem.Text == "- select -")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter Shift');", true);
                }
                else if (txtFrmdate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate');", true);
                }
                else
                {
                    //ResponseHelper.Redirect("ManualAttendanceDayWise.aspx?Division=" + ddlDivision.SelectedItem.Text + "&ShiftType1=" + ddlShift.SelectedValue + "&Date=" + txtFrmdate.Text, "_blank", "");
                    ResponseHelper.Redirect("HR_ManualAttendanceDayWise.aspx?Division=" + ddlDivision.SelectedItem.Text + "&ShiftType1=" + ddlShift.SelectedValue + "&Date=" + txtFrmdate.Text + "&Status=" + status, "_blank", "");
                }
            }

            if (RptLabel.Text == "EMPLOYEE ID CARD FORMAT")
            {

                string TempWages = ddlWagesType.SelectedItem.Text.Replace("&", "_");
                if (ddlWagesType.SelectedItem.Text == "-Select-")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select the WagesType');", true);
                }
                else if (txtFrmdate.Text != "" && txtTodate.Text != "")
                {
                    ResponseHelper.Redirect("HR_EmployeeIDCardFormat.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&Wages=" + TempWages, "_blank", "");
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate and ToDate');", true);
                }
            }

            if (RptLabel.Text == "DAY ATTENDANCE - DAY WISE :: BELOW HOURS")
            {

                if (ddlShift.SelectedItem.Text == "- select -")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter Shift');", true);
                }
                else if (txtFrmdate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate');", true);
                }
                else if (txtbelowHrs.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter Below Hour');", true);
                }
                else
                {
                    ResponseHelper.Redirect("HR_DayAttendanceDayWiseBelowFourHours.aspx?Division=" + ddlDivision.SelectedItem.Text + "&Below=" + txtbelowHrs.Text + "&ShiftType1=" + ddlShift.SelectedValue + "&Date=" + txtFrmdate.Text, "_blank", "");
                }
            }

            if (RptLabel.Text == "DAY ATTENDANCE - DAY WISE :: ABOVE HOURS")
            {

                if (ddlShift.SelectedItem.Text == "- select -")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter Shift');", true);
                }
                else if (txtFrmdate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate');", true);
                }
                else if (txtAboveHrs.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter Above Hour');", true);
                }
                else
                {
                    ResponseHelper.Redirect("HR_DayAttendanceDayWiseAboveHours.aspx?Division=" + ddlDivision.SelectedItem.Text + "&Above=" + txtAboveHrs.Text + "&ShiftType1=" + ddlShift.SelectedValue + "&Date=" + txtFrmdate.Text, "_blank", "");
                }
            }

            if (RptLabel.Text == "DAY ATTENDANCE - DAY WISE :: BETWEEN HOURS")
            {

                if (ddlShift.SelectedItem.Text == "- select -")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter Shift');", true);
                }
                else if (txtFrmdate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate');", true);
                }
                else
                {
                    ResponseHelper.Redirect("DayAttendanceDayWiseBetweenHours.aspx?Division=" + ddlDivision.SelectedItem.Text + "&Above=" + txtAboveHrs.Text + "&Below=" + txtbelowHrs.Text + "&ShiftType1=" + ddlShift.SelectedValue + "&Date=" + txtFrmdate.Text, "_blank", "");
                }
            }

            if (RptLabel.Text == "Department Min & Max Wages")
            {


                if (ddlWagesType.SelectedItem.Text == "-Select-")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select the WagesType');", true);
                }
                else
                {
                    string TempWages = ddlWagesType.SelectedItem.Text.Replace("&", "_");
                    ResponseHelper.Redirect("DeptMinMaxWages.aspx?Division=" + ddlDivision.SelectedItem.Text + "&Wages=" + TempWages, "_blank", "");
                }
            }

           

            //if (RptLabel.Text == "SALARY COVER REPORT")
            //{

            //    if (txtFrmdate.Text == "" && txtTodate.Text == "")
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate and ToDate');", true);

            //    }

            //    else
            //    {

            //        ResponseHelper.Redirect("SalaryCoverReport.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text, "_blank", "");
            //    }
            //}

            if (RptLabel.Text == "SALARY COVER REPORT")
            {
                string TempWages = ddlWagesType.SelectedItem.Text.Replace("&", "_");

                if (txtFrmdate.Text == "" && txtTodate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate and ToDate');", true);

                }
                else if (txtpayfromdate.Text == "" && txtpaytodate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter PayFromDate and PayToDate');", true);

                }
                else if (ddlWagesType.SelectedItem.Text == "-Select-")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select the WagesType');", true);
                }
                else if (txtpayfromdate.Text == "" && txtpaytodate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter PayFromDate and PayToDate');", true);

                }
                else if (txtLeft_Date.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select the Left Date');", true);

                }
                else
                {

                    ResponseHelper.Redirect("SalaryCoverReport.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&PayFromDate=" + txtpayfromdate.Text + "&payToDate=" + txtpaytodate.Text + "&LeftDate_Str=" + txtLeft_Date.Text + "&Wages=" + TempWages, "_blank", "");
                }
            }

            if (RptLabel.Text == "SALARY COVER ABSTRACT")
            {
                string TempWages = ddlWagesType.SelectedItem.Text.Replace("&", "_");

                if (txtFrmdate.Text == "" && txtTodate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate and ToDate');", true);

                }
                else if (txtpayfromdate.Text == "" && txtpaytodate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter PayFromDate and PayToDate');", true);

                }
                else if (txtLeft_Date.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select The Left Date...');", true);
                }

                else
                {

                    ResponseHelper.Redirect("SalaryCoverAbstract.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&PayFromDate=" + txtpayfromdate.Text + "&LeftDate_Str=" + txtLeft_Date.Text + "&payToDate=" + txtpaytodate.Text, "_blank", "");
                }
            }

            if (RptLabel.Text == "BONUS COVER REPORT")
            {
                string TempWages = ddlWagesType.SelectedItem.Text.Replace("&", "_");
                if (ddlYear.SelectedItem.Text == "- select -")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select the Financial Year');", true);
                }
                else if (ddlWagesType.SelectedItem.Text == "-Select-")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select the WagesType');", true);
                }
                else if (txtpayfromdate.Text == "" && txtpaytodate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter PayFromDate and PayToDate');", true);

                }
                else
                {
                    ResponseHelper.Redirect("BonusCoverReport.aspx?Division=" + ddlDivision.SelectedItem.Text + "&Year=" + ddlYear.SelectedItem.Text + "&PayFromDate=" + txtpayfromdate.Text + "&payToDate=" + txtpaytodate.Text + "&Wages=" + TempWages, "_blank", "");
                }
            }

            if (RptLabel.Text == "SPINNING INCENTIVE DAYS")
            {

                if (txtFrmdate.Text == "" && txtTodate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate and ToDate');", true);

                }
                else if (ddlWagesType.SelectedItem.Text == "-Select-")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select the WagesType');", true);
                }
                else
                {
                    string TempWages = ddlWagesType.SelectedItem.Text.Replace("&", "_");
                    ResponseHelper.Redirect("SpinningIncentiveDays.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&Wages=" + TempWages, "_blank", "");
                }
            }

            if (RptLabel.Text == "SPINNING INCENTIVE SHIFT WISE")
            {

                if (txtFrmdate.Text == "" && txtTodate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate and ToDate');", true);

                }
                else if (ddlWagesType.SelectedItem.Text == "-Select-")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select the WagesType');", true);
                }
                else
                {
                    string TempWages = ddlWagesType.SelectedItem.Text.Replace("&", "_");
                    ResponseHelper.Redirect("SpinningIncentiveShiftWise.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&Wages=" + TempWages, "_blank", "");
                }
            }

            if (RptLabel.Text == "Designation Wise Worker Employed")
            {

                if (txtFrmdate.Text == "" && txtTodate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate and ToDate');", true);

                }

                else
                {

                    ResponseHelper.Redirect("DesignationWiseWorker.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text, "_blank", "");
                }
            }

            if (RptLabel.Text == "LUNCH ImproperPunch")
            {
                if (ddlShift.SelectedItem.Text == "- select -")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter Shift');", true);
                }
                else if (txtFrmdate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate');", true);
                }
                else
                {
                    ResponseHelper.Redirect("Lunchimproper.aspx?Division=" + ddlDivision.SelectedItem.Text + "&ShiftType1=" + ddlShift.SelectedValue + "&Date=" + txtFrmdate.Text, "_blank", "");
                }
            }

            if (RptLabel.Text == "LUNCH LATEIN REPORT")
            {

                if (ddlShift.SelectedItem.Text == "- select -")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter Shift');", true);
                }
                else if (txtFrmdate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate');", true);
                }

                else
                {
                    ResponseHelper.Redirect("LunchLateinReport.aspx?Division=" + ddlDivision.SelectedItem.Text + "&ShiftType1=" + ddlShift.SelectedValue + "&FromDate=" + txtFrmdate.Text, "_blank", "");
                }
            }

            if (RptLabel.Text == "CommunityWise Employee Count")
            {
                if (txtFrmdate.Text == "" || txtTodate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate and Todate ');", true);
                }
                else
                {
                    ResponseHelper.Redirect("CommunitywiseEmployeeCount.aspx?Division=" + ddlDivision.SelectedItem.Text + " &FromDate=" + txtFrmdate.Text + " &ToDate=" + txtTodate.Text, "_blank", "");
                }

            }

            if (RptLabel.Text == "PARENTS ID CARD FORMAT")
            {

                string TempWages = ddlWagesType.SelectedItem.Text.Replace("&", "_");
                if (ddlWagesType.SelectedItem.Text == "-Select-")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select the WagesType');", true);
                }
                else if (txtFrmdate.Text != "" && txtTodate.Text != "")
                {
                    ResponseHelper.Redirect("HR_ParentsIDCardFormat.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&Wages=" + TempWages, "_blank", "");
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate and ToDate');", true);
                }
            }

            if (RptLabel.Text == "SCHEDULED LEAVE REPORT")
            {
                string TempWages = "";
                ResponseHelper.Redirect("ScheduledLeaveRpt.aspx?Wages=" + TempWages, "_blank", "");
            }

            if (RptLabel.Text == "UNPAID SALARY COVER REPORT")
            {

                if (txtFrmdate.Text == "" || txtTodate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate and ToDate');", true);
                }
                else
                {
                    ResponseHelper.Redirect("UnpaidSalaryCoverReport.aspx?RptName=" + RptLabel.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text, "_blank", "");
                }
            }

            if (RptLabel.Text == "COVER ABSTRACT REPORT")
            {

                if (txtFrmdate.Text == "" || txtTodate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate and ToDate');", true);
                }
                else
                {
                    ResponseHelper.Redirect("UnpaidSalaryCoverReport.aspx?RptName=" + RptLabel.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text, "_blank", "");
                }
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void btnExcel_Click(object sender, EventArgs e)
    {
        try
        {
            string status;

            if (chkapproval.Checked == true)
            {
                status = "Approval";
            }
            else
            {
                status = "Pending";
            }

            //LATE IN
            if (RptLabel.Text == "LATE IN")
            {
                if (txtFrmdate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate');", true);
                }
                else
                {
                    string TempWages = ddlWagesType.SelectedItem.Text.Replace("&", "_");
                    ResponseHelper.Redirect("HR_ReportDisplay.aspx?Division=" + ddlDivision.SelectedItem.Text + "&RptName=" + RptLabel.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text, "_blank", "");

                }
            }

            //Murugaraj
            if (RptLabel.Text == "DAILY BASIC ABSENT REPORT")
            {

                if (txtFrmdate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate');", true);
                }

                else if (txtTodate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter ToDate');", true);
                }
                else
                {


                    ResponseHelper.Redirect("DailyBasicAbsentRpt.aspx?Division=" + ddlDivision.SelectedItem.Text + "&TokenNO=" + txtTokenNo.Text + "&status=" + status + "&wages=" + ddlWagesType.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text, "_blank", "");
                }

            }

            if (RptLabel.Text == "INDIVIDUAL ATTENDANCE REPORT")
            {

                if (txtFrmdate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate');", true);
                }

                else if (txtTodate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter ToDate');", true);
                }
                else if (txtTokenNo.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter TokenNo');", true);
                }
                else
                {
                    ResponseHelper.Redirect("individualAttendanceReport.aspx?Division=" + ddlDivision.SelectedItem.Text + "&TokenNO=" + txtTokenNo.Text + "&status=" + status + "&wages=" + ddlWagesType.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text, "_blank", "");
                }

            }
            //Murugaraj
            //Surya
            if (RptLabel.Text == "LATE COMES DETAILS")
            {
                if (txtFrmdate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate');", true);
                }
                else
                {
                    string TempWages = ddlWagesType.SelectedItem.Text.Replace("&", "_");
                    ResponseHelper.Redirect("LateComesReport.aspx?Division=" + ddlDivision.SelectedItem.Text + "&RptName=" + RptLabel.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text, "_blank", "");

                }
            }

            if (RptLabel.Text == "PRESENT DETAILS")
            {
                if (txtFrmdate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate');", true);
                }
                else
                {
                    string TempWages = ddlWagesType.SelectedItem.Text.Replace("&", "_");
                    ResponseHelper.Redirect("PresentDetailsRpt.aspx?Division=" + ddlDivision.SelectedItem.Text + "&RptName=" + RptLabel.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text, "_blank", "");

                }
            }
            //surya

            if (RptLabel.Text == "DAY ATTENDANCE - DAY WISE" || RptLabel.Text == "ATTENDANCE TALLY REPORT" || RptLabel.Text == "DAY WISE ATTENDANCE - AUTO MAIL REPORT")
            {
                Session["excel"] = "yes";

                if (ddlShift.SelectedItem.Text == "- select -")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter Shift');", true);
                }
                else if (txtFrmdate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate');", true);
                }
                else
                {
                    ResponseHelper.Redirect("HR_DayAttendanceDayWise.aspx?ReportName=" + RptLabel.Text + "&Division=" + ddlDivision.SelectedItem.Text + "&Punching_Type=" + txtPunching_Type.SelectedValue + "&ShiftType1=" + ddlShift.SelectedValue + "&Status=" + status + "&Date=" + txtFrmdate.Text, "_blank", "");
                }
            }

            if (RptLabel.Text == "ABSENT REPORT :: DAY WISE")
            {
                if (txtFrmdate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate');", true);
                }
                else
                {

                    string Wages = "";
                    string TempWages = "";
                    if (ddlWagesType.SelectedItem.Text != "-Select-")
                    {
                        Wages = ddlWagesType.SelectedItem.Text;
                    }
                    if (Wages != "")
                    {
                        TempWages = Wages.Replace("&", "_");
                    }

                    ResponseHelper.Redirect("DaywiseAbsentReport.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&Wages=" + TempWages + "&Status=" + status + "&TokenNo=" + txtTokenNo.Text, "_blank", "");

                }
            }

            if (RptLabel.Text == "HOSTEL BREAK TIME")
            {
                if (txtFrmdate.Text == "" && txtTodate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate And  Todate');", true);
                }
                else
                {
                    string TempWages = ddlWagesType.SelectedItem.Text.Replace("&", "_");
                    ResponseHelper.Redirect("HostelBreakTimeReport.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text, "_blank", "");

                }
            }

            if (RptLabel.Text == "LONG LEAVE ABSENT - BETWEEN DATES")
            {
                if (txtLLeaveDays.Text == " ")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter Leave Days');", true);
                }
                else if (ddlWagesType.SelectedItem.Text == "-Select-")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter Wages Type');", true);
                }

                else
                {
                    string TempWages = ddlWagesType.SelectedItem.Text.Replace("&", "_");
                    ResponseHelper.Redirect("LongLeaveDaysReport.aspx?Division=" + ddlDivision.SelectedItem.Text + "&Wages=" + TempWages + "&LeaveDays=" + txtLLeaveDays.Text, "_blank", "");

                }

            }

            if (RptLabel.Text == "DAY EMPLOYEE SUMMARY BETWEEN DATES FOR WORKER IN")
            {
                string TempWages = ddlWagesType.SelectedItem.Text.Replace("&", "_");
                if (txtFrmdate.Text != "" && txtTodate.Text != "")
                {
                    //ResponseHelper.Redirect("MusterReportBWDates.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&Wages=" + TempWages, "_blank", "");
                    ResponseHelper.Redirect("ImproperWorkersBWDates.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&Wages=" + TempWages + "&Status=" + status + "&TokenNo=" + txtTokenNo.Text, "_blank", "");
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate and ToDate');", true);
                }
            }

            if (RptLabel.Text == "BUS ROUTE")
            {

                ResponseHelper.Redirect("BusRoute.aspx?Division=" + ddlDivision.SelectedItem.Text, "_blank", "");

            }

            if (RptLabel.Text == "REGULAR EMPLOYEE TRANSPORT")
            {
                if (txtFrmdate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate');", true);
                }
                else
                {
                    ResponseHelper.Redirect("RegularEmployeeTransport.aspx?Division=" + ddlDivision.SelectedItem.Text + "&BusNo=" + ddlRouteNo.SelectedItem.Text + "&Vehicles_Type=" + ddlVehicleType.SelectedItem.Text + "&Shift=" + ddlShift.SelectedItem.Text + "&Date=" + txtFrmdate.Text, "_blank", "");

                }

            }

            if (RptLabel.Text == "LUNCH REPORT BETWEEN DATES")
            {
                string TempWages = ddlWagesType.SelectedItem.Text.Replace("&", "_");
                if (txtFrmdate.Text != "" && txtTodate.Text != "")
                {
                    //ResponseHelper.Redirect("MusterReportBWDates.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&Wages=" + TempWages, "_blank", "");
                    ResponseHelper.Redirect("LunchReportBWDates.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&Wages=" + TempWages + "&Status=" + status + "&TokenNo=" + txtTokenNo.Text, "_blank", "");
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate and ToDate');", true);
                }
            }

            if (RptLabel.Text == "SHIFT WiSE PRESENT TOTAL DAYS")
            {
                string TempWages = ddlWagesType.SelectedItem.Text.Replace("&", "_");
                if (txtFrmdate.Text != "" && txtTodate.Text != "")
                {
                    //ResponseHelper.Redirect("MusterReportBWDates.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&Wages=" + TempWages, "_blank", "");
                    ResponseHelper.Redirect("ShiftwiseTotaldaysReport.aspx?RptName=" + "SHIFT WiSE PRESENT TOTAL DAYS" + "&Division=" + ddlDivision.SelectedItem.Text + "&TokenNo=" + txtTokenNo.Text + "&Shift=" + ddlShift.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&Wages=" + TempWages, "_blank", "");
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate and ToDate');", true);
                }
            }

            if (RptLabel.Text == "LATE IN COUNT")
            {
                string TempWages = ddlWagesType.SelectedItem.Text.Replace("&", "_");
                if (txtFrmdate.Text != "" && txtTodate.Text != "")
                {
                    //ResponseHelper.Redirect("MusterReportBWDates.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&Wages=" + TempWages, "_blank", "");
                    ResponseHelper.Redirect("DayAttendanceShiftAllowance.aspx?RptName=" + "LATE IN COUNT" + "&Division=" + ddlDivision.SelectedItem.Text + "&Shift=" + ddlShift.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&Wages=" + TempWages, "_blank", "");
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate and ToDate');", true);
                }
            }

            if (RptLabel.Text == "RIGHT TIME INCENTIVE")
            {
                string TempWages = ddlWagesType.SelectedItem.Text.Replace("&", "_");
                if (txtFrmdate.Text != "" && txtTodate.Text != "")
                {
                    //ResponseHelper.Redirect("MusterReportBWDates.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&Wages=" + TempWages, "_blank", "");
                    ResponseHelper.Redirect("DayAttendanceShiftAllowance.aspx?RptName=" + "Right time Incentive" + "&Division=" + ddlDivision.SelectedItem.Text + "&Shift=" + ddlShift.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&Wages=" + TempWages, "_blank", "");
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate and ToDate');", true);
                }
            }

            if (RptLabel.Text == "SPINNING INCENTIVE SHIFT WISE")
            {

                if (txtFrmdate.Text == "" && txtTodate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate and ToDate');", true);

                }
                else if (ddlWagesType.SelectedItem.Text == "-Select-")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select the WagesType');", true);
                }
                else
                {
                    string TempWages = ddlWagesType.SelectedItem.Text.Replace("&", "_");
                    ResponseHelper.Redirect("SpinningIncentiveShiftWise.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&Wages=" + TempWages, "_blank", "");
                }
            }

            if (RptLabel.Text == "DAY ATTENDANCE - BETWEEN DATES")
            {
                string TempWages = ddlWagesType.SelectedItem.Text.Replace("&", "_");
                string Hours_Check = "Details";
                if (chkBWDate_Hours.Checked == true)
                {
                    Hours_Check = "Hours";
                }
                if (chkBetween_Date_Summary.Checked == true)
                {
                    Hours_Check = "Days";
                }
                if (chkOT_Report.Checked == true)
                {
                    Hours_Check = "OT Report";
                }


                if (txtFrmdate.Text != "" && txtTodate.Text != "")
                {
                    //BetweenDate_Full_Details_Report();
                    //ResponseHelper.Redirect("MusterReportBWDates.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&Wages=" + TempWages, "_blank", "");
                    ResponseHelper.Redirect("HR_MusterReportBWDates.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&Wages=" + TempWages + "&Status=" + status + "&Rpt_Type_Str=" + Hours_Check + "&TokenNo=" + txtTokenNo.Text, "_blank", "");
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate and ToDate');", true);
                }
            }

            if (RptLabel.Text == "LATE COMING REPORT")
            {
                if (txtFrmdate.Text != "" && txtTodate.Text != "")
                {
                    //BetweenDate_Full_Details_Report();
                    //ResponseHelper.Redirect("MusterReportBWDates.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&Wages=" + TempWages, "_blank", "");
                    ResponseHelper.Redirect("HR_Late_Coming_CO.aspx?FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text, "_blank", "");
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate and ToDate');", true);
                }
            }

            if (RptLabel.Text == "FORM 22")
            {
                string TempWages = ddlWagesType.SelectedItem.Text.Replace("&", "_");
                string Hours_Check = "FORM 22";

                if (txtFrmdate.Text != "" && txtTodate.Text != "")
                {
                    //BetweenDate_Full_Details_Report();
                    //ResponseHelper.Redirect("MusterReportBWDates.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&Wages=" + TempWages, "_blank", "");
                    ResponseHelper.Redirect("HR_Form22.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&Wages=" + TempWages + "&Status=" + status + "&Rpt_Type_Str=" + Hours_Check + "&TokenNo=" + txtTokenNo.Text, "_blank", "");
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate and ToDate');", true);
                }
            }

            if (RptLabel.Text == "DAY ATTENDANCE SUMMARY")
            {
                if (txtFrmdate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter From Date');", true);
                }

                else
                {
                    ResponseHelper.Redirect("HR_DayAttendanceSummary.aspx?Division=" + ddlDivision.SelectedItem.Text + "&Date1=" + txtFrmdate.Text, "_blank", "");
                }
            }

            if (RptLabel.Text == "MANUAL ATTENDANCE - BETWEEN DATES")
            {
                if (txtFrmdate.Text != "" && txtTodate.Text != "")
                {
                    //ResponseHelper.Redirect("ManualAttendanceReport.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text, "_blank", "");
                    ResponseHelper.Redirect("ManualAttendanceReport.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&Status=" + status, "_blank", "");

                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate and ToDate');", true);
                }
            }

            if (RptLabel.Text == "EMPLOYEE WISE DAY ATTENDANCE - BETWEEN DATES")
            {
                if (ddlEmpName.SelectedItem.Text == "- select -")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select EmpName');", true);
                }
                else if (txtFrmdate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate');", true);
                }

                else if (txtTodate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter ToDate');", true);
                }
                else
                {
                    string s = ddlEmpName.SelectedItem.Text;
                    string[] delimiters = new string[] { "->" };
                    string[] items = s.Split(delimiters, StringSplitOptions.None);
                    string ss = items[0];
                    ss1 = items[1];

                    ResponseHelper.Redirect("HR_EmployeeDaywiseAttendance.aspx?Division=" + ddlDivision.SelectedItem.Text + "&EmpCode=" + ss1 + "&status=" + status + "&Date1=" + txtFrmdate.Text + "&Date2=" + txtTodate.Text, "_blank", "");
                }

            }

            if (RptLabel.Text == "PAYROLL ATTENDANCE")
            {
                if (txtFrmdate.Text == "" && txtTodate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate and ToDate');", true);
                }
                //else if (ddlWagesType.SelectedItem.Text == "-Select-")
                //{
                //    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter Wages Type');", true);
                //}
                else
                {

                    //ResponseHelper.Redirect("HR_PayrollAttendance_New.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&Todate=" + txtTodate.Text + "&wages=" + ddlWagesType.SelectedItem.Text, "_blank", "");
                    //ResponseHelper.Redirect("HR_PayrollAttendance_New.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&Todate=" + txtTodate.Text + "&wages=" + ddlWagesType.SelectedValue, "_blank", "");
                    ResponseHelper.Redirect("HR_Precot_PayrollAttendance.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&Todate=" + txtTodate.Text + "&wages=" + ddlWagesType.SelectedItem.Text, "_blank", "");
                }

            }

            if (RptLabel.Text == "ABSENT REPORT - BETWEEN DATES")
            {
                string TempWages = ddlWagesType.SelectedItem.Text.Replace("&", "_");
                if (txtFrmdate.Text != "" && txtTodate.Text != "")
                {
                    ResponseHelper.Redirect("AbsentReportBWDates.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&Wages=" + TempWages, "_blank", "");
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate and ToDate');", true);
                }
            }

            if (RptLabel.Text == "FORM-I WORK MEN PERMANENT")
            {
                if (ddlWagesType.SelectedItem.Text == "-Select-")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter Wages Type');", true);
                }
                else if (txtFrmdate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate');", true);
                }
                else if (txtTodate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter ToDate');", true);
                }
                else
                {
                    string TempWages = ddlWagesType.SelectedItem.Text.Replace("&", "_");
                    ResponseHelper.Redirect("HR_FormI-WorkMenPermanent.aspx?FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&WagesType=" + TempWages, "_blank", "");
                }
            }

            if (RptLabel.Text == "FORM-12")
            {
                if (ddlWagesType.SelectedItem.Text == "-Select-")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter Wages Type');", true);
                }
                else if (txtFrmdate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate');", true);
                }
                else if (txtTodate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter ToDate');", true);
                }
                else
                {
                    string TempWages = ddlWagesType.SelectedItem.Text.Replace("&", "_");
                    ResponseHelper.Redirect("Form12.aspx?FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&WagesType=" + TempWages, "_blank", "");
                }
            }

            if (RptLabel.Text == "FORM-14")
            {
                if (ddlWagesType.SelectedItem.Text == "-Select-")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter Wages Type');", true);
                }
                else if (txtFrmdate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate');", true);
                }
                else if (txtTodate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter ToDate');", true);
                }
                else
                {
                    string TempWages = ddlWagesType.SelectedItem.Text.Replace("&", "_");
                    ResponseHelper.Redirect("Form14.aspx?FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&WagesType=" + TempWages, "_blank", "");
                }
            }

            if (RptLabel.Text == "FORM-15")
            {
                if (ddlWagesType.SelectedItem.Text == "-Select-")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter Wages Type');", true);
                }
                else if (txtFrmdate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate');", true);
                }
                else if (txtTodate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter ToDate');", true);
                }
                else if (ddlYear.SelectedItem.Text == "- select -")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select Year');", true);
                }
                else
                {
                    //DateTime date1;
                    //DateTime date2;
                    //date1 = Convert.ToDateTime(txtFrmdate.Text);
                    //date2 = Convert.ToDateTime(txtTodate.Text);
                    //string monthname = date1.ToString("MMMM");
                    //string Year = ddlYear.SelectedItem.Text;
                    //string[] Fyear = Year.Split('-');
                    //string First_Year = Fyear[0];
                    //string Second_Year = Fyear[1];

                    //string FromDate = "01/04/" + First_Year.ToString();
                    //string Todate = "31/03/" + Second_Year.ToString();

                    //DateTime FDate = Convert.ToDateTime(FromDate.ToString());
                    //DateTime TDate = Convert.ToDateTime(Todate.ToString());


                    //if (date1 >= FDate && date2 <= TDate)
                    //{
                    string TempWages = ddlWagesType.SelectedItem.Text.Replace("&", "_");
                    ResponseHelper.Redirect("HR_Form15.aspx?FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&WagesType=" + TempWages + "&Year=" + ddlYear.SelectedItem.Text, "_blank", "");

                    //}
                    //else
                    //{
                    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Check Finacial Year');", true);
                    //}

                    //ResponseHelper.Redirect("Form15.aspx?FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&WagesType=" + ddlWagesType.SelectedItem.Text + "&Year=" + ddlYear.SelectedItem.Text, "_blank", "");
                }
            }

            if (RptLabel.Text == "FORM6-NFH")
            {
                if (ddlWagesType.SelectedItem.Text == "-Select-")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter Wages Type');", true);
                }
                else if (ddlYear.SelectedItem.Text == "- select -")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select Year');", true);
                }
                else
                {

                    string TempWages = ddlWagesType.SelectedItem.Text.Replace("&", "_");
                    ResponseHelper.Redirect("HR_Form6H.aspx?WagesType=" + TempWages + "&Year=" + ddlYear.SelectedItem.Text, "_blank", "");

                    //ResponseHelper.Redirect("Form15.aspx?FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&WagesType=" + ddlWagesType.SelectedItem.Text + "&Year=" + ddlYear.SelectedItem.Text, "_blank", "");
                }
            }

            if (RptLabel.Text == "FORM-25B")
            {
                string TempWages = ddlWagesType.SelectedItem.Text.Replace("&", "_");
                if (txtFrmdate.Text == "" && txtTodate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate and ToDate');", true);
                }
                else if (ddlWagesType.SelectedItem.Text == "-Select-")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter Wages Type');", true);
                }
                else
                {
                    ResponseHelper.Redirect("HR_Form25B.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&TokenNo=" + txtTokenNo.Text + "&Wages=" + TempWages, "_blank", "");

                }
            }

            if (RptLabel.Text == "ADOLESCENT REPORT")
            {
                if (ddlTypeofCertificate.SelectedItem.Text == "- select -")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select the CertifiCate Type');", true);
                }
                else if (ddlWagesType.SelectedItem.Text == "-Select-")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter Wages Type');", true);
                }
                else
                {
                    string TempWages = ddlWagesType.SelectedItem.Text.Replace("&", "_");
                    ResponseHelper.Redirect("AdolescentReport.aspx?Division=" + ddlDivision.SelectedItem.Text + "&AdolescentType=" + ddlTypeofCertificate.SelectedItem.Text + "&Wages=" + TempWages, "_blank", "");

                }

            }

            if (RptLabel.Text == "RECURITMENT SUMMARY REPORTS")
            {

                ResponseHelper.Redirect("RecuritmentSummaryReport.aspx?Division=" + ddlDivision.SelectedItem.Text, "_blank", "");

            }

            if (RptLabel.Text == "RECURITMENT DETAIL REPORTS")
            {

                ResponseHelper.Redirect("RecuritmentDetailsReport.aspx?Division=" + ddlDivision.SelectedItem.Text, "_blank", "");

            }

            if (RptLabel.Text == "LUNCH IMPROPER AND LATEIN BETWEEN DATES")
            {
                if (txtFrmdate.Text == "" && txtTodate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate And  Todate');", true);
                }
                else if (ddlShift.SelectedItem.Text == "- select -")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter Shift');", true);
                }
                else
                {

                    ResponseHelper.Redirect("LunchimproperandLateinBetweenDates.aspx?Division=" + ddlDivision.SelectedItem.Text + "&Shift=" + ddlShift.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text, "_blank", "");

                }
            }

            if (RptLabel.Text == "DAY ATTENDANCE - SHIFT WISE")
            {

                if (txtFrmdate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate ');", true);
                }
                else if (ddlShift.SelectedItem.Text == "- select -")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter Shift');", true);
                }
                else
                {

                    ResponseHelper.Redirect("DayAttendanceShiftWise.aspx?Division=" + ddlDivision.SelectedItem.Text + "&Shift=" + ddlShift.SelectedItem.Text + "&Date=" + txtFrmdate.Text + "&Status=" + status, "_blank", "");

                }
            }

        }
        catch (Exception ex)
        {

        }
    }

    protected void deactive_Click(object sender, EventArgs e)
    {
        //  ResponseHelper.Redirect("DeactiveReport.aspx?FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&Division=" + ddlDivision.SelectedItem.Text, "_blank", "");
    }
    protected void Mail_Click(object sender, EventArgs e)
    {
    }
    protected void btnAttendanceDetails_Click(object sender, EventArgs e)
    {
    }
    protected void btnEmployee_Click(object sender, EventArgs e)
    {
    }
    protected void btnClear_Click(object sender, EventArgs e)
    {
    }

    protected void RdbGendarF_CheckedChanged(object sender, EventArgs e)
    {

    }
    protected void RdbGendarM_CheckedChanged(object sender, EventArgs e)
    {
    }
    protected void OTNo_CheckedChanged(object sender, EventArgs e)
    {
    }
    protected void OTYes_CheckedChanged(object sender, EventArgs e)
    {
    }

    protected void ddlEmpName_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void ListRptName_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            RptLabel.Text = ListRptName.SelectedItem.Text;
            txtLeft_Date.Enabled = false;
            txtAppointment_No.SelectedIndex = 0;
            txtAppointment_No.Enabled = false;
            Between_Date_Summary_Report.Visible = false;
            Between_Date_OT_Summary_Report.Visible = false;
            divtxtAppointment_No.Visible = false;
            divChkNonOtherState.Visible = false;
            divChkOtherState.Visible = false;
            Punching_Type_DIV.Visible = false;
            Div_Above_Hours.Visible = false;
            Div_Below_Hours.Visible = false;
            divchkBWDate_Hours.Visible = false;

            btnSendMail.Visible = false;

            //EMPLOYEE RELIEVING ORDER
            if (RptLabel.Text == "ABSENT REPORT :: DAY WISE")
            {
                divchkBWDate_Hours.Visible = false;
                btnReport.Enabled = false;
                btnExcel.Enabled = true;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = true;

                ddlShift.Enabled = true;
                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = false;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                btnAttendanceDetails.Visible = false;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;
                txtAboveHrs.Enabled = false;
                txtbelowHrs.Enabled = false;
            }

            if (RptLabel.Text == "INDIVIDUAL ATTENDANCE REPORT")
            {
                btnReport.Enabled = false;
                btnExcel.Enabled = true;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = true;

                ddlShift.Enabled = false;

                //ddlShift.BackColor = Color.Black;

                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = true;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                //btnAttendanceDetails.Visible = true;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;

                divChkNonOtherState.Visible = false;
                divChkOtherState.Visible = false;
                divchkapproval.Visible = false;
                divchkPending.Visible = false;
                divtxtAppointment_No.Visible = false;

                divchkBWDate_Hours.Visible = true;
                txtTokenNo.Enabled = true;
                txtAboveHrs.Enabled = false;
                txtbelowHrs.Enabled = false;
                Between_Date_Summary_Report.Visible = true;
                Between_Date_OT_Summary_Report.Visible = true;
                Clear();

            }

            //Murugaraj
            if (RptLabel.Text == "DAILY BASIC ABSENT REPORT")
            {
                btnReport.Enabled = false;
                btnExcel.Enabled = true;
                ddlEmpName.Enabled = true;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = true;

                ddlShift.Enabled = false;

                //ddlShift.BackColor = Color.Black;

                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = true;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                //btnAttendanceDetails.Visible = true;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;

                divChkNonOtherState.Visible = false;
                divChkOtherState.Visible = false;
                divchkapproval.Visible = false;
                divchkPending.Visible = false;
                divtxtAppointment_No.Visible = false;

                divchkBWDate_Hours.Visible = true;
                txtTokenNo.Enabled = true;
                txtAboveHrs.Enabled = false;
                txtbelowHrs.Enabled = false;
                Between_Date_Summary_Report.Visible = true;
                Between_Date_OT_Summary_Report.Visible = true;
                Clear();

            }

            if (RptLabel.Text == "LATE COMES DETAILS")
            {
                divchkBWDate_Hours.Visible = false;
                btnReport.Enabled = false;
                btnExcel.Enabled = true;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = true;

                ddlShift.Enabled = true;
                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = true;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                btnAttendanceDetails.Visible = false;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;
                txtAboveHrs.Enabled = false;
                txtbelowHrs.Enabled = false;
            }

            if (RptLabel.Text == "PRESENT DETAILS")
            {
                divchkBWDate_Hours.Visible = false;
                btnReport.Enabled = false;
                btnExcel.Enabled = true;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = true;

                ddlShift.Enabled = true;
                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = true;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                btnAttendanceDetails.Visible = false;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;
                txtAboveHrs.Enabled = false;
                txtbelowHrs.Enabled = false;
            }

            if (RptLabel.Text == "APPOINTMENT LETTER")
            {
                btnReport.Enabled = true;
                btnExcel.Enabled = false;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = false;
                btnAttendanceDetails.Visible = false;
                ddlShift.Enabled = false;
                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = false;
                txtTodate.Enabled = false;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtAboveHrs.Enabled = false;
                txtbelowHrs.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;
                Clear();
                txtAppointment_No.SelectedIndex = 0;
                txtAppointment_No.Enabled = true;
            }

            if (RptLabel.Text == "LATE IN")
            {
                btnReport.Enabled = false;
                btnExcel.Enabled = true;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = false;
                btnAttendanceDetails.Visible = false;
                ddlShift.Enabled = false;
                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = true;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtAboveHrs.Enabled = false;
                txtbelowHrs.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;
                Clear();
            }

            if (RptLabel.Text == "EMPLOYEE RELIEVING ORDER")
            {
                btnReport.Enabled = true;
                btnExcel.Enabled = false;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = false;
                btnAttendanceDetails.Visible = false;
                ddlShift.Enabled = false;
                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = false;
                txtTodate.Enabled = false;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtAboveHrs.Enabled = false;
                txtbelowHrs.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;

                divChkNonOtherState.Visible = false;
                divChkOtherState.Visible = false;
                divchkapproval.Visible = false;
                divchkPending.Visible = false;
                divtxtAppointment_No.Visible = false;
                divchkBWDate_Hours.Visible = false;
                txtTokenNo.Enabled = true;

                Clear();
            }

            if (RptLabel.Text == "EMPLOYEE CONFIRMATION ORDER")
            {
                txtTokenNo.Enabled = true;
                btnReport.Enabled = true;
                btnExcel.Enabled = false;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = false;
                btnAttendanceDetails.Visible = false;
                ddlShift.Enabled = false;
                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = false;
                txtTodate.Enabled = false;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtAboveHrs.Enabled = false;
                txtbelowHrs.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;

                divChkNonOtherState.Visible = false;
                divChkOtherState.Visible = false;
                divchkapproval.Visible = false;
                divchkPending.Visible = false;
                divtxtAppointment_No.Visible = false;
                divchkBWDate_Hours.Visible = false;
                Clear();
            }

            if (RptLabel.Text == "RECURITMENT SUMMARY REPORTS")
            {
                btnReport.Enabled = false;
                btnExcel.Enabled = true;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = false;
                btnAttendanceDetails.Visible = false;
                ddlShift.Enabled = false;
                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = false;
                txtTodate.Enabled = false;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtAboveHrs.Enabled = false;
                txtbelowHrs.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;
                Clear();
            }

            if (RptLabel.Text == "DAY ATTENDANCE - DAY WISE WITH WORKING HOUSE")
            {
                btnReport.Enabled = true;
                btnExcel.Enabled = false;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = false;

                ddlShift.Enabled = true;
                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = false;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                btnAttendanceDetails.Visible = false;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;
                // Clear();
            }

            if (RptLabel.Text == "DAY EMPLOYEE SUMMARY FOR WORKER IN")
            {
                btnReport.Enabled = true;
                btnExcel.Enabled = false;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = false;

                ddlShift.Enabled = true;
                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = false;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                btnAttendanceDetails.Visible = false;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;
                Clear();

            }

            if (RptLabel.Text == "DAY EMPLOYEE SUMMARY BETWEEN DATES FOR WORKER IN")
            {

                btnReport.Enabled = false;
                btnExcel.Enabled = true;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = true;

                ddlShift.Enabled = false;

                //ddlShift.BackColor = Color.Black;

                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = true;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                //btnAttendanceDetails.Visible = true;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;
                Clear();
            }

            if (RptLabel.Text == "RECURITMENT DETAIL REPORTS")
            {
                btnReport.Enabled = false;
                btnExcel.Enabled = true;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = false;
                btnAttendanceDetails.Visible = false;
                ddlShift.Enabled = false;
                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = false;
                txtTodate.Enabled = false;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtAboveHrs.Enabled = false;
                txtbelowHrs.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;
                Clear();
            }

            if (RptLabel.Text == "MALE FEMALE COUNT REPORT")
            {
                btnReport.Enabled = true;
                btnExcel.Enabled = false;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = false;

                ddlShift.Enabled = true;
                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = false;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                btnAttendanceDetails.Visible = false;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;

                divChkNonOtherState.Visible = false;
                divChkOtherState.Visible = false;
                divchkapproval.Visible = false;
                divchkPending.Visible = false;
                divtxtAppointment_No.Visible = false;
                divchkBWDate_Hours.Visible = false;
                txtTokenNo.Enabled = false;
                Clear();

            }

            if (RptLabel.Text == "DAY ATTENDANCE - DAY WISE" || RptLabel.Text == "ATTENDANCE TALLY REPORT")
            {
                Punching_Type_DIV.Visible = false;
                btnReport.Enabled = true;
                btnExcel.Enabled = true;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = false;
                txtTokenNo.Enabled = false;

                ddlShift.Enabled = true;
                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = false;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                btnAttendanceDetails.Visible = false;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;
                txtbelowHrs.Enabled = false;
                txtAboveHrs.Enabled = false;

                divChkNonOtherState.Visible = false;
                divChkOtherState.Visible = false;
                divchkapproval.Visible = false;
                divchkPending.Visible = false;
                divtxtAppointment_No.Visible = false;
                divchkBWDate_Hours.Visible = false;
                // Clear();

            }

            if (RptLabel.Text == "DAY WISE ATTENDANCE - AUTO MAIL REPORT")
            {
                Punching_Type_DIV.Visible = true;
                btnReport.Enabled = true;
                btnExcel.Enabled = true;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = false;
                txtTokenNo.Enabled = false;

                ddlShift.Enabled = true;
                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = false;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                btnAttendanceDetails.Visible = false;

                btnSendMail.Visible = true;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;
                txtbelowHrs.Enabled = false;
                txtAboveHrs.Enabled = false;

                divChkNonOtherState.Visible = false;
                divChkOtherState.Visible = false;
                divchkapproval.Visible = false;
                divchkPending.Visible = false;
                divtxtAppointment_No.Visible = false;
                divchkBWDate_Hours.Visible = false;
            }

            if (RptLabel.Text == "MAN DAYS REPORT ABSTRACT" || RptLabel.Text == "DAY ATTN. MAN DAYS WITH PERCENTAGE" || RptLabel.Text == "DAY ATTENDANCE WITH LUNCH - DAY WISE" || RptLabel.Text == "DAY ATTENDANCE TOKEN NO - DAY WISE" || RptLabel.Text == "MANUAL ATTENDANCE - DAY DATES" || RptLabel.Text == "DEPARTMENT ABSTRACT REPORT")
            {

                btnReport.Enabled = true;
                btnExcel.Enabled = false;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = false;

                ddlShift.Enabled = true;
                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = false;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                btnAttendanceDetails.Visible = false;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;
                txtbelowHrs.Enabled = false;
                txtAboveHrs.Enabled = false;

                divChkNonOtherState.Visible = false;
                divChkOtherState.Visible = false;
                divchkapproval.Visible = false;
                divchkPending.Visible = false;
                divtxtAppointment_No.Visible = false;
                divchkBWDate_Hours.Visible = false;

                txtTokenNo.Enabled = false;

                Clear();
            }

            if (RptLabel.Text == "LUNCH REPORT-DAYWISE")
            {

                btnReport.Enabled = true;
                btnExcel.Enabled = false;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = false;

                ddlShift.Enabled = true;
                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = false;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                btnAttendanceDetails.Visible = false;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;
                txtbelowHrs.Enabled = false;
                txtAboveHrs.Enabled = false;

                divChkNonOtherState.Visible = false;
                divChkOtherState.Visible = false;
                divchkapproval.Visible = false;
                divchkPending.Visible = false;
                divtxtAppointment_No.Visible = false;
                divchkBWDate_Hours.Visible = false;

                txtTokenNo.Enabled = false;
                Clear();
            }

            if (RptLabel.Text == "Designation Wise Worker Employed")
            {

                btnReport.Enabled = true;
                btnExcel.Enabled = false;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = false;

                ddlShift.Enabled = false;

                //ddlShift.BackColor = Color.Black;

                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = true;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                //btnAttendanceDetails.Visible = true;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtAboveHrs.Enabled = false;
                txtbelowHrs.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;
                //   Clear();
            }

            if (RptLabel.Text == "FORM6-NFH")
            {

                btnReport.Enabled = false;
                btnExcel.Enabled = true;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = true;

                ddlShift.Enabled = false;

                ddlYear.Enabled = true;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = false;
                txtTodate.Enabled = false;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                btnAttendanceDetails.Visible = false;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;

                divChkNonOtherState.Visible = false;
                divChkOtherState.Visible = false;
                divchkapproval.Visible = false;
                divchkPending.Visible = false;
                divtxtAppointment_No.Visible = false;
                divchkBWDate_Hours.Visible = false;

                txtTokenNo.Enabled = false;


                Clear();
            }

            if (RptLabel.Text == "FORM-12" || RptLabel.Text == "FORM-14")
            {

                btnReport.Enabled = false;
                btnExcel.Enabled = true;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = true;

                ddlShift.Enabled = false;

                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = true;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                btnAttendanceDetails.Visible = false;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;

                divChkNonOtherState.Visible = false;
                divChkOtherState.Visible = false;
                divchkapproval.Visible = false;
                divchkPending.Visible = false;
                divtxtAppointment_No.Visible = false;
                divchkBWDate_Hours.Visible = false;

                txtTokenNo.Enabled = false;
                Clear();
            }

            if (RptLabel.Text == "FORM-I WORK MEN PERMANENT")
            {

                btnReport.Enabled = true;
                btnExcel.Enabled = true;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = true;

                ddlShift.Enabled = false;

                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = true;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                btnAttendanceDetails.Visible = false;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;

                divChkNonOtherState.Visible = false;
                divChkOtherState.Visible = false;
                divchkapproval.Visible = false;
                divchkPending.Visible = false;
                divtxtAppointment_No.Visible = false;
                divchkBWDate_Hours.Visible = false;
                txtTokenNo.Enabled = false;
                Clear();
            }

            if (RptLabel.Text == "ADOLESCENT REPORT")
            {
                btnReport.Enabled = false;
                btnExcel.Enabled = true;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = true;

                ddlShift.Enabled = false;
                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = false;
                txtTodate.Enabled = false;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                btnAttendanceDetails.Visible = false;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = true;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtAboveHrs.Enabled = false;
                txtbelowHrs.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;

                divChkNonOtherState.Visible = false;
                divChkOtherState.Visible = false;
                divchkapproval.Visible = false;
                divchkPending.Visible = false;
                divtxtAppointment_No.Visible = false;
                divchkBWDate_Hours.Visible = false;
                txtTokenNo.Enabled = false;


                Clear();
            }

            if (RptLabel.Text == "FORM-15")
            {
                btnAttendanceDetails.Visible = false;
                btnReport.Enabled = true;
                btnExcel.Enabled = true;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = true;

                ddlShift.Enabled = false;
                ddlYear.Enabled = true;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = true;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtAboveHrs.Enabled = false;
                txtbelowHrs.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;

                divChkNonOtherState.Visible = false;
                divChkOtherState.Visible = false;
                divchkapproval.Visible = false;
                divchkPending.Visible = false;
                divtxtAppointment_No.Visible = false;
                divchkBWDate_Hours.Visible = false;
                txtTokenNo.Enabled = false;
                Clear();
            }

            if (RptLabel.Text == "BUS ROUTE")
            {
                btnReport.Enabled = false;
                btnExcel.Enabled = true;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = false;
                btnAttendanceDetails.Visible = false;
                ddlShift.Enabled = false;
                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = false;
                txtTodate.Enabled = false;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;
                Clear();
            }

            if (RptLabel.Text == "REGULAR EMPLOYEE TRANSPORT")
            {
                btnReport.Enabled = false;
                btnExcel.Enabled = true;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = false;
                btnAttendanceDetails.Visible = false;
                ddlShift.Enabled = true;
                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = false;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;

                ddlVehicleType.Enabled = true;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = true;
                txtLLeaveDays.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;
                Clear();
            }

            if (RptLabel.Text == "ABSENT REPORT - BETWEEN DATES" || RptLabel.Text == "FORM-25B")
            {

                btnReport.Enabled = false;
                btnExcel.Enabled = true;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = true;

                ddlShift.Enabled = false;

                //ddlShift.BackColor = Color.Black;

                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = true;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                //btnAttendanceDetails.Visible = true;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;

                divChkNonOtherState.Visible = false;
                divChkOtherState.Visible = false;
                divchkapproval.Visible = false;
                divchkPending.Visible = false;
                divtxtAppointment_No.Visible = false;
                divchkBWDate_Hours.Visible = false;

                Clear();
            }

            if (RptLabel.Text == "DAY ATTENDANCE - BETWEEN DATES")
            {
                btnReport.Enabled = false;
                btnExcel.Enabled = true;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = true;

                ddlShift.Enabled = false;

                //ddlShift.BackColor = Color.Black;

                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = true;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                //btnAttendanceDetails.Visible = true;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;

                divChkNonOtherState.Visible = false;
                divChkOtherState.Visible = false;
                divchkapproval.Visible = false;
                divchkPending.Visible = false;
                divtxtAppointment_No.Visible = false;

                divchkBWDate_Hours.Visible = true;
                txtTokenNo.Enabled = true;
                txtAboveHrs.Enabled = false;
                txtbelowHrs.Enabled = false;
                Between_Date_Summary_Report.Visible = true;
                Between_Date_OT_Summary_Report.Visible = true;
                Clear();

            }

            if (RptLabel.Text == "FORM 22")
            {
                btnReport.Enabled = false;
                btnExcel.Enabled = true;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = true;

                ddlShift.Enabled = false;

                //ddlShift.BackColor = Color.Black;

                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = true;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                //btnAttendanceDetails.Visible = true;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;

                divChkNonOtherState.Visible = false;
                divChkOtherState.Visible = false;
                divchkapproval.Visible = false;
                divchkPending.Visible = false;
                divtxtAppointment_No.Visible = false;


                txtTokenNo.Enabled = true;
                txtAboveHrs.Enabled = false;
                txtbelowHrs.Enabled = false;

                Clear();

            }

            if (RptLabel.Text == "PAYROLL ATTENDANCE")
            {

                btnReport.Enabled = false;
                btnExcel.Enabled = true;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = true;

                ddlShift.Enabled = false;

                //ddlShift.BackColor = Color.Black;

                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = true;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                //btnAttendanceDetails.Visible = true;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;

                divChkNonOtherState.Visible = false;
                divChkOtherState.Visible = false;
                divchkapproval.Visible = false;
                divchkPending.Visible = false;
                divtxtAppointment_No.Visible = false;
                divchkBWDate_Hours.Visible = false;
                txtTokenNo.Enabled = false;

                Clear();
            }

            if (RptLabel.Text == "DAY ATTENDANCE SUMMARY")
            {
                btnAttendanceDetails.Visible = false;
                btnReport.Enabled = false;
                btnExcel.Enabled = true;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = false;

                ddlShift.Enabled = false;
                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = false;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;

                divChkNonOtherState.Visible = false;
                divChkOtherState.Visible = false;
                divchkapproval.Visible = false;
                divchkPending.Visible = false;
                divtxtAppointment_No.Visible = false;
                divchkBWDate_Hours.Visible = false;
                txtTokenNo.Enabled = false;
                Clear();
            }

            if (RptLabel.Text == "EMPLOYEE PROFILE")
            {
                btnReport.Enabled = true;
                btnExcel.Enabled = false;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = false;
                btnAttendanceDetails.Visible = false;
                ddlShift.Enabled = false;
                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = false;
                txtTodate.Enabled = false;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;
                Clear();
            }

            if (RptLabel.Text == "LUNCH REPORT BETWEEN DATES")
            {

                btnReport.Enabled = false;
                btnExcel.Enabled = true;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = true;

                ddlShift.Enabled = false;

                //ddlShift.BackColor = Color.Black;

                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = true;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                //btnAttendanceDetails.Visible = true;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;

                divchkapproval.Visible = false;
                divchkPending.Visible = false;
                divtxtAppointment_No.Visible = false;
                //  divchkBWDate_Hours.Visible = false;
                Clear();
            }

            if (RptLabel.Text == "SHIFT WiSE PRESENT TOTAL DAYS")
            {

                btnReport.Enabled = false;
                btnExcel.Enabled = true;
                ddlEmpName.Enabled = true;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = true;

                ddlShift.Enabled = false;

                //ddlShift.BackColor = Color.Black;

                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = true;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                //btnAttendanceDetails.Visible = true;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;
                txtTokenNo.Enabled = true;

                divChkNonOtherState.Visible = false;
                divChkOtherState.Visible = false;
                divchkapproval.Visible = false;
                divchkPending.Visible = false;
                divtxtAppointment_No.Visible = false;
                divchkBWDate_Hours.Visible = false;
                txtbelowHrs.Enabled = false;
                txtAboveHrs.Enabled = false;

                Clear();
            }

            if (RptLabel.Text == "LATE IN COUNT")
            {

                btnReport.Enabled = false;
                btnExcel.Enabled = true;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = true;

                ddlShift.Enabled = true;

                //ddlShift.BackColor = Color.Black;

                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = true;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                //btnAttendanceDetails.Visible = true;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;

                txtTokenNo.Enabled = false;

                divChkNonOtherState.Visible = false;
                divChkOtherState.Visible = false;
                divchkapproval.Visible = false;
                divchkPending.Visible = false;
                divtxtAppointment_No.Visible = false;
                divchkBWDate_Hours.Visible = false;

                Clear();
            }

            if (RptLabel.Text == "RIGHT TIME INCENTIVE")
            {

                btnReport.Enabled = false;
                btnExcel.Enabled = true;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = true;

                ddlShift.Enabled = true;

                //ddlShift.BackColor = Color.Black;

                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = true;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                //btnAttendanceDetails.Visible = true;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;

                txtTokenNo.Enabled = false;

                divChkNonOtherState.Visible = false;
                divChkOtherState.Visible = false;
                divchkapproval.Visible = false;
                divchkPending.Visible = false;
                divtxtAppointment_No.Visible = false;
                divchkBWDate_Hours.Visible = false;

                Clear();
            }

            if (RptLabel.Text == "DAY ATTENDANCE - DAY WISE :: ABOVE HOURS")
            {
                Div_Above_Hours.Visible = true;
                btnReport.Enabled = true;
                btnExcel.Enabled = false;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = false;

                ddlShift.Enabled = true;
                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = false;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                btnAttendanceDetails.Visible = false;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtAboveHrs.Enabled = true;
                txtbelowHrs.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;
                txtTokenNo.Enabled = false;
                Clear();
            }

            if (RptLabel.Text == "DAY ATTENDANCE - DAY WISE :: BELOW HOURS")
            {
                Div_Below_Hours.Visible = true;
                btnReport.Enabled = true;
                btnExcel.Enabled = false;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = false;

                ddlShift.Enabled = true;
                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = false;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                btnAttendanceDetails.Visible = false;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtAboveHrs.Enabled = false;
                txtbelowHrs.Enabled = true;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;
                txtTokenNo.Enabled = false;
                Clear();
            }

            if (RptLabel.Text == "DAY ATTENDANCE - DAY WISE :: BETWEEN HOURS")
            {
                Div_Above_Hours.Visible = true;
                Div_Below_Hours.Visible = true;
                btnReport.Enabled = true;
                btnExcel.Enabled = false;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = false;

                ddlShift.Enabled = true;
                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = false;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                btnAttendanceDetails.Visible = false;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtAboveHrs.Enabled = true;
                txtbelowHrs.Enabled = true;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;
                txtTokenNo.Enabled = false;
                Clear();
            }

            if (RptLabel.Text == "EMPLOYEE ID CARD FORMAT")
            {

                btnReport.Enabled = true;
                btnExcel.Enabled = false;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = true;

                ddlShift.Enabled = false;

                //ddlShift.BackColor = Color.Black;

                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = true;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                //btnAttendanceDetails.Visible = true;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtAboveHrs.Enabled = false;
                txtbelowHrs.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;

                txtTokenNo.Enabled = false;
                Clear();
            }

            if (RptLabel.Text == "PARENTS ID CARD FORMAT")
            {

                btnReport.Enabled = true;
                btnExcel.Enabled = false;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = true;

                ddlShift.Enabled = false;

                //ddlShift.BackColor = Color.Black;

                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = true;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                //btnAttendanceDetails.Visible = true;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtAboveHrs.Enabled = false;
                txtbelowHrs.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;
                txtTokenNo.Enabled = false;
                Clear();
            }

            if (RptLabel.Text == "Department Min & Max Wages")
            {

                btnReport.Enabled = true;
                btnExcel.Enabled = false;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = true;

                ddlShift.Enabled = false;

                //ddlShift.BackColor = Color.Black;

                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = false;
                txtTodate.Enabled = false;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                //btnAttendanceDetails.Visible = true;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtAboveHrs.Enabled = false;
                txtbelowHrs.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;
                Clear();
            }

            if (RptLabel.Text == "SALARY COVER REPORT")
            {

                btnReport.Enabled = true;
                btnExcel.Enabled = false;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = true;

                ddlShift.Enabled = false;
                txtLeft_Date.Enabled = true;

                //ddlShift.BackColor = Color.Black;

                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = true;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                //btnAttendanceDetails.Visible = true;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtAboveHrs.Enabled = false;
                txtbelowHrs.Enabled = false;
                txtpayfromdate.Enabled = true;
                txtpaytodate.Enabled = true;
                Clear();
            }

            if (RptLabel.Text == "UNPAID SALARY COVER REPORT" || RptLabel.Text == "COVER ABSTRACT REPORT")
            {

                btnReport.Enabled = true;
                btnExcel.Enabled = false;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = true;

                ddlShift.Enabled = false;

                //ddlShift.BackColor = Color.Black;

                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = true;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                //btnAttendanceDetails.Visible = true;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtAboveHrs.Enabled = false;
                txtbelowHrs.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;
                Clear();
            }

            if (RptLabel.Text == "SALARY COVER ABSTRACT")
            {

                btnReport.Enabled = true;
                btnExcel.Enabled = false;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = false;

                ddlShift.Enabled = false;
                txtLeft_Date.Enabled = true;
                //ddlShift.BackColor = Color.Black;

                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = true;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                //btnAttendanceDetails.Visible = true;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtAboveHrs.Enabled = false;
                txtbelowHrs.Enabled = false;
                txtpayfromdate.Enabled = true;
                txtpaytodate.Enabled = true;
                Clear();
            }

            if (RptLabel.Text == "BONUS COVER REPORT")
            {

                btnReport.Enabled = true;
                btnExcel.Enabled = false;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = true;

                ddlShift.Enabled = false;

                //ddlShift.BackColor = Color.Black;

                ddlYear.Enabled = true;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = false;
                txtTodate.Enabled = false;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                //btnAttendanceDetails.Visible = true;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtAboveHrs.Enabled = false;
                txtbelowHrs.Enabled = false;
                txtpayfromdate.Enabled = true;
                txtpaytodate.Enabled = true;
                Clear();
            }

            if (RptLabel.Text == "SPINNING INCENTIVE DAYS")
            {

                btnReport.Enabled = true;
                btnExcel.Enabled = false;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = true;

                ddlShift.Enabled = false;

                //ddlShift.BackColor = Color.Black;

                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = true;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                //btnAttendanceDetails.Visible = true;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtAboveHrs.Enabled = false;
                txtbelowHrs.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;
                Clear();
            }

            if (RptLabel.Text == "SPINNING INCENTIVE SHIFT WISE")
            {

                btnReport.Enabled = false;
                btnExcel.Enabled = true;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = true;

                ddlShift.Enabled = false;

                //ddlShift.BackColor = Color.Black;

                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = true;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                //btnAttendanceDetails.Visible = true;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtAboveHrs.Enabled = false;
                txtbelowHrs.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;
                Clear();
            }

            if (RptLabel.Text == "LONG LEAVE ABSENT - BETWEEN DATES")
            {

                btnReport.Enabled = false;
                btnExcel.Enabled = true;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = true;

                ddlShift.Enabled = false;

                //ddlShift.BackColor = Color.Black;

                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = false;
                txtTodate.Enabled = false;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                //btnAttendanceDetails.Visible = true;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = true;
                txtAboveHrs.Enabled = false;
                txtbelowHrs.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;
                txtTokenNo.Enabled = false;

                divChkNonOtherState.Visible = false;
                divChkOtherState.Visible = false;
                divchkapproval.Visible = false;
                divchkPending.Visible = false;
                divtxtAppointment_No.Visible = false;
                divchkBWDate_Hours.Visible = false;
                Clear();
            }
            //if (RptLabel.Text == "DAY ATTENDANCE SHIFT WISE")
            //{
            //    btnAttendanceDetails.Visible = false;
            //    btnReport.Enabled = false;
            //    btnExcel.Enabled = true;
            //    ddlEmpName.Enabled = false;
            //    ddlDepartment.Enabled = false;
            //    ddlWagesType.Enabled = false;

            //    ddlShift.Enabled = true;
            //    ddlYear.Enabled = false;
            //    ddlIsAct.Enabled = false;
            //    ddlCategory.Enabled = false;
            //    txtTypeOfCertificate.Enabled = false;
            //    txtleavedays.Enabled = false;
            //    txtFrmdate.Enabled = true;
            //    txtTodate.Enabled = false;
            //    OTYes.Enabled = false;
            //    OTNo.Enabled = false;
            //    RdbGendarM.Enabled = false;
            //    RdbGendarF.Enabled = false;

            //    ddlVehicleType.Enabled = false;
            //    ddlTypeofCertificate.Enabled = false;
            //    ddlShiftType.Enabled = false;
            //    ddlRouteNo.Enabled = false;
            //    txtLLeaveDays.Enabled = false;

            //    Clear();
            //}
            if (RptLabel.Text == "MANUAL ATTENDANCE - BETWEEN DATES")
            {
                btnReport.Enabled = false;
                btnExcel.Enabled = true;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = false;
                btnAttendanceDetails.Visible = false;
                ddlShift.Enabled = false;
                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = true;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;
                Clear();
            }

            if (RptLabel.Text == "EMPLOYEE FULL PROFILE")
            {
                btnReport.Enabled = true;
                btnExcel.Enabled = false;
                ddlEmpName.Enabled = true;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = false;
                btnAttendanceDetails.Visible = false;
                ddlShift.Enabled = false;
                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = false;
                txtTodate.Enabled = false;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;

                divChkNonOtherState.Visible = false;
                divChkOtherState.Visible = false;
                divchkapproval.Visible = false;
                divchkPending.Visible = false;
                divtxtAppointment_No.Visible = false;
                divchkBWDate_Hours.Visible = false;
                Clear();
            }

            if (RptLabel.Text == "EMPLOYEE HISTORY")
            {
                btnReport.Enabled = true;
                btnExcel.Enabled = false;
                ddlEmpName.Enabled = true;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = false;
                btnAttendanceDetails.Visible = false;
                ddlShift.Enabled = false;
                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = false;
                txtTodate.Enabled = false;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;

                divChkNonOtherState.Visible = false;
                divChkOtherState.Visible = false;
                divchkapproval.Visible = false;
                divchkPending.Visible = false;
                divtxtAppointment_No.Visible = false;
                divchkBWDate_Hours.Visible = false;
                txtTokenNo.Enabled = false;
                txtbelowHrs.Enabled = false;
                txtAboveHrs.Enabled = false;

                Clear();
            }

            if (RptLabel.Text == "EMPLOYEE JOIN AND RELEAVING DETTAILS")
            {
                btnReport.Enabled = true;
                btnExcel.Enabled = false;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = true;

                ddlShift.Enabled = false;

                //ddlShift.BackColor = Color.Black;

                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = true;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                //btnAttendanceDetails.Visible = true;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;
                Clear();
            }

            if (RptLabel.Text == "EMPLOYEE WISE DAY ATTENDANCE - BETWEEN DATES")
            {
                btnAttendanceDetails.Visible = false;
                btnReport.Enabled = false;
                btnExcel.Enabled = true;
                ddlEmpName.Enabled = true;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = false;
                ddlShift.Enabled = false;
                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = true;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;

                divChkNonOtherState.Visible = false;
                divChkOtherState.Visible = false;
                divchkapproval.Visible = false;
                divchkPending.Visible = false;
                divtxtAppointment_No.Visible = false;
                divchkBWDate_Hours.Visible = false;


                Clear();
            }

            if (RptLabel.Text == "LATE COMING REPORT")
            {
                btnAttendanceDetails.Visible = false;
                btnReport.Enabled = false;
                btnExcel.Enabled = true;
                ddlEmpName.Enabled = true;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = false;
                ddlShift.Enabled = false;
                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = true;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;

                ddlDivision.Enabled = false;
                txtTokenNo.Enabled = false;
                ddlEmpName.Enabled = false;
                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;

                divChkNonOtherState.Visible = false;
                divChkOtherState.Visible = false;
                divchkapproval.Visible = false;
                divchkPending.Visible = false;
                divtxtAppointment_No.Visible = false;
                divchkBWDate_Hours.Visible = false;


                Clear();
            }

            if (RptLabel.Text == "MISMATCH SHIFT REPORT - DAY WISE" || RptLabel.Text == "DAY EMPLOYEE SUMMARY")
            {
                btnReport.Enabled = true;
                btnExcel.Enabled = false;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = false;

                ddlShift.Enabled = true;
                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = true;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                btnAttendanceDetails.Visible = false;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = true;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;

                divChkNonOtherState.Visible = false;
                divChkOtherState.Visible = false;
                divchkapproval.Visible = false;
                divchkPending.Visible = false;
                divtxtAppointment_No.Visible = false;
                divchkBWDate_Hours.Visible = false;
                txtTokenNo.Enabled = false;
                Clear();

            }

            if (RptLabel.Text == "WEEKLY OT HOURS")
            {
                btnReport.Enabled = true;
                btnExcel.Enabled = false;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = true;

                ddlShift.Enabled = false;

                //ddlShift.BackColor = Color.Black;

                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = true;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                //btnAttendanceDetails.Visible = true;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;
                Clear();
            }

            if (RptLabel.Text == "MONTHLY OT PAYSLIP")
            {
                btnReport.Enabled = true;
                btnExcel.Enabled = false;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = true;

                ddlShift.Enabled = false;

                //ddlShift.BackColor = Color.Black;

                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = true;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                //btnAttendanceDetails.Visible = true;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;
                Clear();
            }

            if (RptLabel.Text == "MONTHLY OT CHECKLIST")
            {
                btnReport.Enabled = true;
                btnExcel.Enabled = false;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = true;

                ddlShift.Enabled = false;

                //ddlShift.BackColor = Color.Black;

                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = true;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                //btnAttendanceDetails.Visible = true;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;
                Clear();
            }

            if (RptLabel.Text == "HOSTEL BREAK TIME")
            {
                btnReport.Enabled = false;
                btnExcel.Enabled = true;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = false;

                ddlShift.Enabled = false;
                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = true;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                btnAttendanceDetails.Visible = false;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtAboveHrs.Enabled = false;
                txtbelowHrs.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;
                // Clear();
            }

            if (RptLabel.Text == "LUNCH LATEIN REPORT" || RptLabel.Text == "LUNCH ImproperPunch")
            {
                btnReport.Enabled = true;
                btnExcel.Enabled = false;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = false;
                btnAttendanceDetails.Visible = false;
                ddlShift.Enabled = true;
                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = false;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtAboveHrs.Enabled = false;
                txtbelowHrs.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;
                txtAboveHrs.Enabled = false;
                txtbelowHrs.Enabled = false;
                Clear();
            }

            if (RptLabel.Text == "LUNCH IMPROPER AND LATEIN BETWEEN DATES")
            {
                btnReport.Enabled = false;
                btnExcel.Enabled = true;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = false;
                btnAttendanceDetails.Visible = false;
                ddlShift.Enabled = true;
                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = true;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtAboveHrs.Enabled = false;
                txtbelowHrs.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;
                txtAboveHrs.Enabled = false;
                txtbelowHrs.Enabled = false;
                Clear();
            }

            if (RptLabel.Text == "CommunityWise Employee Count")
            {
                btnReport.Enabled = true;
                btnExcel.Enabled = false;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = false;
                btnAttendanceDetails.Visible = false;
                ddlShift.Enabled = false;
                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = true;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtAboveHrs.Enabled = false;
                txtbelowHrs.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;
                txtAboveHrs.Enabled = false;
                txtbelowHrs.Enabled = false;
                Clear();
            }

            if (RptLabel.Text == "SCHEDULED LEAVE REPORT")
            {
                btnReport.Enabled = true;
                btnExcel.Enabled = false;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = false;

                ddlShift.Enabled = false;
                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = false;
                txtTodate.Enabled = false;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;
                btnAttendanceDetails.Visible = false;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;
            }

            if (RptLabel.Text == "DAY ATTENDANCE - SHIFT WISE")
            {
                btnReport.Enabled = false;
                btnExcel.Enabled = true;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = false;
                btnAttendanceDetails.Visible = false;
                ddlShift.Enabled = true;
                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = false;
                OTYes.Enabled = false;
                OTNo.Enabled = false;
                RdbGendarM.Enabled = false;
                RdbGendarF.Enabled = false;

                ddlVehicleType.Enabled = false;
                ddlTypeofCertificate.Enabled = false;
                ddlShiftType.Enabled = false;
                ddlRouteNo.Enabled = false;
                txtLLeaveDays.Enabled = false;
                txtAboveHrs.Enabled = false;
                txtbelowHrs.Enabled = false;
                txtpayfromdate.Enabled = false;
                txtpaytodate.Enabled = false;
                Clear();
            }
        }
        catch (Exception ex)
        {

        }
    }

    public void Clear()
    {
        try
        {
            chkapproval.Checked = true;
            chkPending.Checked = false;
            ddlCategory.SelectedIndex = 0;
            ddlDepartment.SelectedIndex = 0;
            ddlEmpName.SelectedValue = "- select -";
            ddlIsAct.SelectedIndex = 0;

            ddlShift.SelectedIndex = 0;

            ddlWagesType.SelectedIndex = 0;
            ddlYear.SelectedIndex = 0;

            txtFrmdate.Text = "";
            txtleavedays.Text = "";
            txtTypeOfCertificate.Text = "";
            txtTodate.Text = "";

            RdbGendarF.Checked = false;
            RdbGendarM.Checked = false;
            OTNo.Checked = false;
            OTYes.Checked = false;

            txtAboveHrs.Text = "";
            txtbelowHrs.Text = "";
            btnAttendanceDetails.Visible = false;
            txtpayfromdate.Text = "";
            txtpayfromdate.Text = "";
            txtTokenNo.Text = "";

            Appointment_No_Load();
        }
        catch (Exception ex)
        {

        }
    }

    protected void chkapproval_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            if (chkapproval.Checked == true)
            {
                chkPending.Checked = false;
            }
        }
        catch (Exception ex)
        {

        }
    }
    protected void chkPending_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            if (chkPending.Checked == true)
            {
                chkapproval.Checked = false;
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void txtTokenNo_TextChanged(object sender, EventArgs e)
    {
        try
        {
            string SSQL;
            DataTable dt = new DataTable();
            SSQL = "";
            SSQL = "Select ExistingCode +'->'+CONVERT(varchar(10), MachineID) +'->'+ FirstName As EmpName From Employee_Mst";
            SSQL = SSQL + " Where CompCode='" + SessionCcode + "'";
            SSQL = SSQL + " and LocCode='" + SessionLcode + "' And IsActive='Yes' ";
            if (ddlDivision.SelectedItem.Text != "-Select-")
            {
                SSQL = SSQL + " and Division='" + ddlDivision.SelectedItem.Text + "' ";
            }
            SSQL = SSQL + " And ExistingCode='" + txtTokenNo.Text + "'";


            SSQL = SSQL + " Order By EmpNo";

            dt = objdata.RptEmployeeMultipleDetails(SSQL);
            if (dt.Rows.Count > 0)
            {

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ddlEmpName.SelectedValue = dt.Rows[i]["EmpName"].ToString();
                }
            }
        }
        catch (Exception ex)
        {

        }
    }


    protected void chkBWDate_Hours_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            if (chkBWDate_Hours.Checked == true)
            {
                chkBetween_Date_Summary.Checked = false;
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void chkBetween_Date_Summary_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            if (chkBetween_Date_Summary.Checked == true)
            {
                chkBWDate_Hours.Checked = false;
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void btnSendMail_Click(object sender, EventArgs e)
    {
        try
        {
            string SSQL = "";
            DataTable DT_SH_A = new DataTable();
            
            if (txtFrmdate.Text == "")
            {
                Errflag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate');", true);
            }

            if (ddlShift.SelectedItem.Text == "ALL")
            {
                Errflag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select The Shift Name');", true);
            }

            if (!Errflag)
            {
                SSQL = "SELECT Distinct Shift,CompCode,LocCode,Shift_From,Shift_To,ToAddress,CC_Add,BCC_Add,Subject,Add_Days,";
                SSQL = SSQL + " Convert(varchar(20),DATEADD(day, Add_Days, '" + txtFrmdate.Text + "'),103) as Report_Date,";
                SSQL = SSQL + " Convert(varchar(20),DATEADD(day, ToAdd_Days, '" + txtFrmdate.Text + "'),103) as Report_ToDate from HR_Daily_Shift_Mail_Address ";
                SSQL = SSQL + " Where Shift='" + ddlShift.SelectedItem.Text + "' Order by LocCode Asc";

                DT_SH_A = objdata.RptEmployeeMultipleDetails(SSQL);

                for (int kj = 0; kj < DT_SH_A.Rows.Count; kj++)
                {
                    if (kj == 0)
                    {
                        Report_Shift_Name = DT_SH_A.Rows[kj]["Shift"].ToString();
                    }
                    else
                    {
                        Report_Shift_Name = Report_Shift_Name + ", " + DT_SH_A.Rows[kj]["Shift"].ToString();
                    }
                }
                SessionCcode = DT_SH_A.Rows[0]["CompCode"].ToString();
                SessionLcode = DT_SH_A.Rows[0]["LocCode"].ToString();
                Report_Shift_Type = "";//DT_SH.Rows[Q]["Shift_Type"].ToString();
                Report_Shift_From_Time = DT_SH_A.Rows[0]["Shift_From"].ToString();
                Report_Shift_To_Time = DT_SH_A.Rows[0]["Shift_To"].ToString();
                Report_ToAddress = DT_SH_A.Rows[0]["ToAddress"].ToString();
                Report_CC_Address = DT_SH_A.Rows[0]["CC_Add"].ToString();
                Report_BCC_Address = DT_SH_A.Rows[0]["BCC_Add"].ToString();
                Report_Subject = DT_SH_A.Rows[0]["Subject"].ToString();
                Report_Date_Str = DT_SH_A.Rows[0]["Report_Date"].ToString();
                Report_Date_Str1 = DT_SH_A.Rows[0]["Report_ToDate"].ToString();
                //Report_Date_Str = "22/06/2023";
                //Report_Date_Str1 = "22/06/2023";
                Shift_Daily_Mail_Report_Sent_Function_Call_M_Unit(Report_Date_Str, Report_Date_Str1, Report_Shift_From_Time, Report_Shift_To_Time);

            }

        }
        catch (Exception ex)
        {

        }
    }

    private void Shift_Daily_Mail_Report_Sent_Function_Call_M_Unit(string Report_Date, string Report_Date1, string Search_From_Time, string Search_To_Time)
    {
        try
        {
            DataGrid GvExcel = new DataGrid();
            string SSQL = "";
            DataTable DT = new DataTable();

            SSQL = "Select B.Division as Unit,B.DeptName,B.Grade as WorkLoad,B.Wages as Category,B.EmpNo,B.oldEmpno as OLD_EmpNo,B.FirstName as EmpName,";
            SSQL = SSQL + " FORMAT(Min(A.TimeIN), 'hh:mm tt', 'en-US') as Intime from LogTime_IN A";
            SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.MachineID=B.MachineID";
            SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And B.CompCode='" + SessionCcode + "' ";
            SSQL = SSQL + " And B.LocCode='" + SessionLcode + "' ";
            //SSQL = SSQL + " And B.ShiftType='" + Report_Shift_Type + "'";
            SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Report_Date).ToString("yyyy/MM/dd") + " " + Search_From_Time + "'";
            SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Report_Date1).ToString("yyyy/MM/dd") + " " + Search_To_Time + "'";
            SSQL = SSQL + " Group by B.Division,B.DeptName,B.Grade,B.Wages,B.EmpNo,B.oldEmpno,B.FirstName";
            SSQL = SSQL + " Order by B.Division,B.DeptName,cast(B.EmpNo as decimal(18,0)) Asc";

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT.Rows.Count > 0)
            {
                ExcelPackage.LicenseContext = LicenseContext.Commercial;
                ExcelPackage excel = new ExcelPackage();
                var workSheet = excel.Workbook.Worksheets.Add("Sheet1");
                workSheet.TabColor = System.Drawing.Color.Black;
                workSheet.DefaultRowHeight = 12;
                workSheet.Cells.AutoFitColumns();

                using (var memoryStream = new MemoryStream())
                {
                    MemoryStream outputStream = new MemoryStream();
                    using (ExcelPackage package = new ExcelPackage(outputStream))
                    {


                        ExcelWorksheet facilityWorksheet = package.Workbook.Worksheets.Add("sheetName");
                        var centerStyle = package.Workbook.Styles.CreateNamedStyle("Center");
                        centerStyle.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;


                        facilityWorksheet.Cells["A1:H1"].Merge = true;
                        facilityWorksheet.Cells["A1:H1"].Value = SessionLcode.ToUpper();
                        facilityWorksheet.Cells["A1:H1"].Style.Font.Bold = true;
                        facilityWorksheet.Cells["A1:H1"].StyleName = "Center";

                        //facilityWorksheet.Cells["A2"].Value = "Shift IN Time Report Details";
                        facilityWorksheet.Cells["A2:H2"].Merge = true;
                        facilityWorksheet.Cells["A2:H2"].Value = "Shift IN Time Report Details - " + Report_Date + " - " + Report_Shift_Name;
                        facilityWorksheet.Cells["A2:H2"].Style.Font.Bold = true;
                        facilityWorksheet.Cells["A2:H2"].StyleName = "Center";

                        facilityWorksheet.Cells["A3"].LoadFromDataTable(DT, true);

                        string Get_Finishing_Rows_No = (Convert.ToDecimal(DT.Rows.Count) + Convert.ToDecimal(5)).ToString();
                        string Get_Border_Rows_No = (Convert.ToDecimal(DT.Rows.Count) + Convert.ToDecimal(3)).ToString();

                        var modelTable = facilityWorksheet.Cells["A1:H" + Get_Border_Rows_No];

                        // Assign borders
                        modelTable.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        modelTable.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                        modelTable.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        modelTable.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                        facilityWorksheet.Cells["A" + Get_Finishing_Rows_No + ":H" + Get_Finishing_Rows_No].Merge = true;
                        facilityWorksheet.Cells["A" + Get_Finishing_Rows_No + ":H" + Get_Finishing_Rows_No].Value = "Present List Department Wise Summary Details";
                        facilityWorksheet.Cells["A" + Get_Finishing_Rows_No + ":H" + Get_Finishing_Rows_No].StyleName = "Center";

                        modelTable = facilityWorksheet.Cells["A" + Get_Finishing_Rows_No + ":H" + Get_Finishing_Rows_No];
                        // Assign borders
                        modelTable.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        modelTable.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                        modelTable.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        modelTable.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                        workSheet.Cells["A3:H3"].AutoFitColumns();

                        //facilityWorksheet.Cells["C" + (Convert.ToDecimal(Get_Finishing_Rows_No) + Convert.ToDecimal(1)).ToString() + ":C" + (Convert.ToDecimal(Get_Finishing_Rows_No) + Convert.ToDecimal(1)).ToString()].Value = "Department Name";
                        //facilityWorksheet.Cells["D" + (Convert.ToDecimal(Get_Finishing_Rows_No) + Convert.ToDecimal(1)).ToString() + ":D" + (Convert.ToDecimal(Get_Finishing_Rows_No) + Convert.ToDecimal(1)).ToString()].Value = "Total Present";

                        DataTable DT_DPT = new DataTable();

                        SSQL = "Select DeptName as [Department Name],Count(EmpNo) as [Total Presesnt] from (";
                        SSQL = SSQL + " Select B.DeptName,B.EmpNo,FORMAT(Min(A.TimeIN), 'hh:mm tt', 'en-US') as Intime from LogTime_IN A";
                        SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.MachineID=B.MachineID";
                        SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And B.CompCode='" + SessionCcode + "' ";
                        SSQL = SSQL + " And B.LocCode='" + SessionLcode + "'";
                        //SSQL = SSQL + " And B.ShiftType='" + Report_Shift_Type + "'";
                        SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Report_Date).ToString("yyyy/MM/dd") + " " + Search_From_Time + "'";
                        SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Report_Date1).ToString("yyyy/MM/dd") + " " + Search_To_Time + "'";
                        SSQL = SSQL + " Group by B.DeptName,B.EmpNo";
                        SSQL = SSQL + " ) As P";
                        SSQL = SSQL + " group by DeptName Order by DeptName Asc";
                        DT_DPT = objdata.RptEmployeeMultipleDetails(SSQL);
                        string Summary_Border_Row_Count = (Convert.ToDecimal(Get_Finishing_Rows_No) + Convert.ToDecimal(1)).ToString();
                        Summary_Border_Row_Count = (Convert.ToDecimal(DT_DPT.Rows.Count) + Convert.ToDecimal(Summary_Border_Row_Count)).ToString();

                        if (DT_DPT.Rows.Count != 0)
                        {
                            facilityWorksheet.Cells["D" + (Convert.ToDecimal(Get_Finishing_Rows_No) + Convert.ToDecimal(1)).ToString()].LoadFromDataTable(DT_DPT, true);
                            Summary_Border_Row_Count = (Convert.ToDecimal(Get_Finishing_Rows_No) + Convert.ToDecimal(1)).ToString();
                            Summary_Border_Row_Count = (Convert.ToDecimal(DT_DPT.Rows.Count) + Convert.ToDecimal(Summary_Border_Row_Count)).ToString();

                            modelTable = facilityWorksheet.Cells["D" + (Convert.ToDecimal(Get_Finishing_Rows_No) + Convert.ToDecimal(1)).ToString() + ":E" + Summary_Border_Row_Count];
                            // Assign borders
                            modelTable.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                            modelTable.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                            modelTable.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                            modelTable.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                            //Total Add
                            SSQL = "Select isnull(Count(EmpNo),0) as [Total_Presesnt] from (";
                            SSQL = SSQL + " Select B.DeptName,B.EmpNo,FORMAT(Min(A.TimeIN), 'hh:mm tt', 'en-US') as Intime from LogTime_IN A";
                            SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.MachineID=B.MachineID";
                            SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And B.CompCode='" + SessionCcode + "' And B.LocCode='" + SessionLcode + "'";
                            //SSQL = SSQL + " And B.ShiftType='" + Report_Shift_Type + "'";
                            SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Report_Date).ToString("yyyy/MM/dd") + " " + Search_From_Time + "'";
                            SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Report_Date1).ToString("yyyy/MM/dd") + " " + Search_To_Time + "'";
                            SSQL = SSQL + " Group by B.DeptName,B.EmpNo";
                            SSQL = SSQL + " ) As P";
                            DT_DPT = objdata.RptEmployeeMultipleDetails(SSQL);
                            if (DT_DPT.Rows.Count != 0)
                            {
                                string Total_Row_Count = (Convert.ToDecimal(Summary_Border_Row_Count) + Convert.ToDecimal(1)).ToString();
                                facilityWorksheet.Cells["D" + Total_Row_Count + ":D" + Total_Row_Count].Value = "Shift Total Present";
                                facilityWorksheet.Cells["E" + Total_Row_Count + ":E" + Total_Row_Count].Value = DT_DPT.Rows[0]["Total_Presesnt"];

                                var RightStyle = package.Workbook.Styles.CreateNamedStyle("Right");
                                RightStyle.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                                facilityWorksheet.Cells["E" + Total_Row_Count + ":E" + Total_Row_Count].StyleName = "Right";

                                modelTable = facilityWorksheet.Cells["D" + Total_Row_Count + ":E" + Total_Row_Count];
                                // Assign borders
                                modelTable.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                                modelTable.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                                modelTable.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                                modelTable.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;


                            }
                        }

                        workSheet.Cells.AutoFitColumns();



                        package.Save();
                    }
                    string File_Report_Date = Report_Date.ToString().Replace('/', '_');
                    outputStream.Position = 0;
                    Attachment attachment = new Attachment(outputStream, Report_Shift_Name + "_Report_On_" + File_Report_Date + ".xlsx", "application/vnd.ms-excel");

                    string To_Address = Report_ToAddress;
                    string CC_Address = Report_CC_Address;
                    string BCC_Address = Report_BCC_Address;
                    string Mail_Subject = Report_Subject;
                    DateTime dateTime = DateTime.UtcNow.Date;

                    if (Mail_Subject == "")
                    {
                        Mail_Subject = "Shift Report Details " + dateTime.ToString("dd/MM/yyyy");
                    }


                    if (To_Address != "")
                    {
                        System.Net.Mail.MailMessage Mail_Purchase = new System.Net.Mail.MailMessage();
                        //Mail_Purchase.To.Add("automail@precot.com");
                        Mail_Purchase.To.Add(To_Address);
                        if (CC_Address != "")
                        {
                            Mail_Purchase.CC.Add(CC_Address);
                        }
                        if (BCC_Address != "")
                        {
                            Mail_Purchase.Bcc.Add(BCC_Address);
                        }

                        Mail_Purchase.Subject = Mail_Subject;

                        Mail_Purchase.From = new System.Net.Mail.MailAddress("SHIFT REPORT<autoreports@precot.com>", SessionCcode + " - " + SessionLcode);
                        Mail_Purchase.Body = "Find the attachment for SHIFT REPORTS. This mail Auto-Generate Don't Reply...";
                        Mail_Purchase.Attachments.Add(attachment);

                        Mail_Purchase.IsBodyHtml = false;

                        SmtpClient smtp = new SmtpClient();
                        smtp.Host = "smtp-mail.outlook.com";   // We use gmail as our smtp client
                        //smtp.Host = "smtp-mail.outlook.com";   // We use gmail as our smtp client
                        //smtp.Host = "smtp.zoho.com";
                        smtp.Port = 587;
                        smtp.EnableSsl = true;

                        smtp.UseDefaultCredentials = true;
                        smtp.Credentials = new System.Net.NetworkCredential("autoreports@precot.com", "Vsssjsss@2024");//automail@precot.com Precot@123

                        smtp.Send(Mail_Purchase);

                        Mail_Purchase.Attachments.Dispose();
                    }
                }
            }
            else
            {
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('No Records..');", true);
            }
        }
        catch (Exception ex)
        {
            
        }
    }
}
