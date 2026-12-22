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
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Web;
using CrystalDecisions.Shared;


public partial class HR_Reports_Report : System.Web.UI.Page
{
    System.Web.UI.WebControls.DataGrid grid = new System.Web.UI.WebControls.DataGrid();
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

    string Report_Shift_BRK_From_Time = "00:00";
    string Report_Shift_BRK_To_Time = "00:00";

    string Break_Out_From_Time = "00:00";
    string Break_Out_To_Time = "00:00";
    string Break_In_From_Time = "00:00";
    string Break_In_To_Time = "00:00";
    string Break_Date = "";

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
                Page.Title = "PREMIER | Report";
                //HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("masterpage"));
                //li.Attributes.Add("class", "droplink active open");

                // Drop_EmpCode();



                Load_Data_ReportType();
                Fin_Year_Add();
                Drop_Shift();
                DropDown_Division();
                DropDown_WagesType();
                DropDown_Department();
                Drop_EmpCode();

                ddlEmpType_OnSelectedIndexChanged(sender, e);
                Financial_Year();
                Load_Route();
                Appointment_No_Load();
                btnAttendanceDetails.Visible = false;
                Between_Date_Summary_Report.Visible = false;
                Between_Date_OT_Summary_Report.Visible = false;
                Punching_Type_DIV.Visible = false;
                Div_Above_Hours.Visible = false;
                Div_Below_Hours.Visible = false;
                btnSapConf.Visible = false;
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

    public void DropDown_WagesType()
    {
        try
        {
            DataTable dt = new DataTable();

            string query = "";
            DataTable dtdsupp = new DataTable();
            ddlWagesType.Items.Clear();

            //if (SessionLcode == "PRECOT - A")
            //{
            query = "Select * from MstEmployeeType where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";

            if (ddlEmpType.SelectedItem.Text.ToString().ToUpper() == "STAFF".ToString().ToUpper())
            {
                query = query + " And EmpCategory!='Worker'";
            }
            else
            {
                query = query + " And EmpCategory='Worker'";
            }
            //}
            //else
            //{
            //    query = "Select * from MstEmployeeType where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";

            //    if (ddlEmpType.SelectedItem.Text == "STAFF")
            //    {
            //        query = query + " And EmpCategory='1'";
            //    }
            //    else
            //    {
            //        query = query + " And EmpCategory='2'";
            //    }
            //}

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
        catch (Exception ex)
        {

        }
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

        // End ddlDivision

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

    public void Load_Data_ReportType()
    {
        try
        {
            string SSQL = "";
            DataTable DT = new DataTable();

            if (SessionUserType != "SystemAdmin" && SessionUserType != "4")
            {
                SSQL = " Select A.ReportType From ( Select distinct ReportType,ReportTypeId from Report_User_Rights_HR ";
                SSQL = SSQL + " Where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                SSQL = SSQL + " And UserName='" + SessionUser + "')A Order by Cast(A.ReportTypeId as int)";
            }
            else
            {
                SSQL = " Select A.ReportType From ( Select distinct ReportType,ReportTypeId from ReportType_Name)A ";
                SSQL = SSQL + " Order by Cast(A.ReportTypeId as int)";
            }

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            ddlRptName.DataSource = DT;

            DataRow dr = DT.NewRow();
            dr["ReportType"] = "-Select-";

            DT.Rows.InsertAt(dr, 0);

            ddlRptName.DataTextField = "ReportType";
            ddlRptName.DataValueField = "ReportType";
            ddlRptName.DataBind();
        }
        catch (Exception ex)
        {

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
                }
                else if (ddlRptName.SelectedItem.Text == "E-MUSTER")
                {
                    string query = "";
                    DataTable DT = new DataTable();

                    query = "Select ReportName From Report_User_Rights_HR Where CompCode='" + SessionCcode + "'"; //[" + SessionRights + "]..
                    query = query + " And LocCode='" + SessionLcode + "' And ReportType='E-MUSTER' And AddRights='1' And UserName='" + SessionUser + "'";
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
                else if (ddlRptName.SelectedItem.Text == "SPECIFIC")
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
                }
                else if (ddlRptName.SelectedItem.Text == "ABSTRACT")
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
                }
                else if (ddlRptName.SelectedItem.Text == "OTHERS")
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
                }
                else if (ddlRptName.SelectedItem.Text == "MANAGEMENT")
                {
                    string query = "";
                    DataTable DT = new DataTable();
                    query = "Select ReportName from Report_User_Rights_HR where CompCode='" + SessionCcode + "'";//[" + SessionRights + "]..
                    query = query + " And LocCode='" + SessionLcode + "' And ReportType='MANAGEMENT' And AddRights='1' And UserName='" + SessionUser + "'";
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
                else if (ddlRptName.SelectedItem.Text == "AUDITOR")
                {
                    string query = "";
                    DataTable DT = new DataTable();
                    query = "Select ReportName from Report_User_Rights_HR where CompCode='" + SessionCcode + "'";//[" + SessionRights + "]..
                    query = query + " And LocCode='" + SessionLcode + "' And ReportType='AUDITOR' And AddRights='1' And UserName='" + SessionUser + "'";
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
                else if (ddlRptName.SelectedItem.Text == "STATUTORY REPORTS")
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
                else if (ddlRptName.SelectedItem.Text == "TIME MANAGEMENT REPORT")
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
                else if (ddlRptName.SelectedItem.Text == "LEAVE MANAGEMENT")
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
                else if (ddlRptName.SelectedItem.Text == "MAN MANAGEMENT")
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
                else if (ddlRptName.SelectedItem.Text == "PAYROLL MANAGEMENT")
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
                    //ListRptName.Items.Clear();
                    //ListRptName.Items.Add("DAY ATTENDANCE - DAY WISE");
                    ////ListRptName.Items.Add("DAY ATTENDANCE - SHIFT WISE");
                    ////ListRptName.Items.Add("DAY ATTENDANCE TOKEN NO - DAY WISE");
                    //ListRptName.Items.Add("DAY ATTENDANCE WITH LUNCH - DAY WISE");
                    //ListRptName.Items.Add("LUNCH REPORT-DAYWISE");
                    //ListRptName.Items.Add("DAY ATTENDANCE - BETWEEN DATES");
                    //ListRptName.Items.Add("ATTENDANCE SUMMARY - BETWEEN DATES");
                    //ListRptName.Items.Add("ABSENT REPORT :: DAY WISE");
                    ////ListRptName.Items.Add("ABSENT REPORT - BETWEEN DATES");
                    ////ListRptName.Items.Add("WEEKLY OT HOURS");
                    //ListRptName.Items.Add("SAP ATTENDANCE UPLOAD REPORT");
                    //ListRptName.Items.Add("MANUAL ATTENDANCE - DAY DATES");
                    //ListRptName.Items.Add("MANUAL ATTENDANCE - BETWEEN DATES");
                    ////ListRptName.Items.Add("ALL EMPLOYEE PROFILE");
                    //ListRptName.Items.Add("EMPLOYEE PROFILE");
                    ////ListRptName.Items.Add("BUS ROUTE");
                    ////ListRptName.Items.Add("REGULAR EMPLOYEE TRANSPORT");
                    ////ListRptName.Items.Add("SPINNING INCENTIVE DAYS");
                    ////ListRptName.Items.Add("SPINNING INCENTIVE SHIFT WISE");
                    //ListRptName.Items.Add("LONG LEAVE ABSENT - BETWEEN DATES");
                    //ListRptName.Items.Add("EMPLOYEE ID CARD FORMAT");
                    //ListRptName.Items.Add("PARENTS ID CARD FORMAT");
                    //ListRptName.Items.Add("DAY ATTENDANCE - DAY WISE :: BELOW HOURS");
                    //ListRptName.Items.Add("DAY ATTENDANCE - DAY WISE :: ABOVE HOURS");
                    //ListRptName.Items.Add("DAY ATTENDANCE - DAY WISE :: BETWEEN HOURS");
                    //ListRptName.Items.Add("SHIFT WiSE PRESENT TOTAL DAYS");
                    //ListRptName.Items.Add("LATE IN COUNT");
                    //ListRptName.Items.Add("RIGHT TIME INCENTIVE");
                    ////ListRptName.Items.Add("SCHEDULED LEAVE REPORT");
                    ////ListRptName.Items.Add("DAY ATTENDANCE - DAY WISE WITH WORKING HOUSE");
                    //////ListRptName.Items.Add("ABOVE FOURTEEN HOURS");
                    //////ListRptName.Items.Add("ABSENT REPORT DAY WISE");

                    //ListRptName.Items.Add("LATE COMMERS");
                    ////ListRptName.Items.Add("LATE IN NEW");
                    //////ListRptName.Items.Add("EARLY OUT");
                    //////ListRptName.Items.Add("EARLY OUT NEW");
                    //////ListRptName.Items.Add("EMPLOYEE LONG ABSENT REPORT");
                    ////ListRptName.Items.Add("MANUAL ATTENDANCE DAY WISE");
                    //// ListRptName.Items.Add("PAYROLL OT HOURS");
                    //////ListRptName.Items.Add("DAY ATTENDANCE WITH OT HOURS");
                    //////ListRptName.Items.Add("EMPLOYEE WISE MUSTER REPORT");
                    //////ListRptName.Items.Add("LUNCH TIME REPORT");
                    //////ListRptName.Items.Add("DEPARTMENT SALARY CONSOLDIDATE REPORT");
                    ////// ListRptName.Items.Add("GRACE TIME DEDUCTION");
                    //////ListRptName.Items.Add("OT EMPLOYEE LIST");
                    ////  ListRptName.Items.Add("SALARY CONSOLDIDATE REPORT");
                    ////ListRptName.Items.Add("TOTAL DAYS SUMMARY REPORT");
                    //////ListRptName.Items.Add("WEEKLY OT SLIP");

                    string query = "";
                    DataTable DT = new DataTable();

                    query = "Select ReportName From ReportType_Name Where ReportType='ALL' Order by Cast(ReportID as Int) ";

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


                if (ddlRptName.SelectedItem.Text == "E-MUSTER")
                {
                    string query = "";
                    DataTable DT = new DataTable();

                    query = "Select ReportName From ReportType_Name Where ReportType='E-MUSTER' Order by Cast(ReportID as Int) ";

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

                if (ddlRptName.SelectedItem.Text == "SPECIFIC")
                {
                    //ListRptName.Items.Clear();
                    //ListRptName.Items.Add("EMPLOYEE WISE DAY ATTENDANCE - BETWEEN DATES");
                    //ListRptName.Items.Add("EMPLOYEE FULL PROFILE");
                    //ListRptName.Items.Add("EMPLOYEE HISTORY");
                    //ListRptName.Items.Add("EMPLOYEE CONFIRMATION ORDER");
                    //ListRptName.Items.Add("EMPLOYEE RELIEVING ORDER");
                    ////ListRptName.Items.Add("DEPARTMENT WISE EMPLOYEE DETAILS");
                    //////ListRptName.Items.Add("DEPARTMENT SALARY CONSOLDIDATE REPORT");
                    ///

                    string query = "";
                    DataTable DT = new DataTable();

                    query = "Select ReportName From ReportType_Name Where ReportType='SPECIFIC' Order by Cast(ReportID as Int) ";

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
                if (ddlRptName.SelectedItem.Text == "ABSTRACT")
                {
                    //ListRptName.Items.Clear();
                    ////ListRptName.Items.Add("LUNCH REPORT BETWEEN DATES");
                    //ListRptName.Items.Add("DAY ATTN. MAN DAYS WITH PERCENTAGE");
                    ////ListRptName.Items.Add("MAN DAYS REPORT ABSTRACT");
                    //ListRptName.Items.Add("DEPARTMENT ABSTRACT REPORT");
                    //ListRptName.Items.Add("IMPROPER PUNCHES REPORT");
                    //ListRptName.Items.Add("DAY ATTENDANCE SUMMARY");
                    //ListRptName.Items.Add("MISMATCH SHIFT REPORT - DAY WISE");

                    //ListRptName.Items.Add("FORM-I WORK MEN PERMANENT");
                    //ListRptName.Items.Add("FORM6-NFH");

                    //ListRptName.Items.Add("FORM 22");
                    //ListRptName.Items.Add("FORM-12");
                    //ListRptName.Items.Add("FORM-15");
                    //ListRptName.Items.Add("FORM-25B");

                    //ListRptName.Items.Add("ADOLESCENT REPORT");
                    ////ListRptName.Items.Add("SALARY COVER REPORT");
                    ////ListRptName.Items.Add("SALARY COVER ABSTRACT");
                    ////ListRptName.Items.Add("BONUS COVER REPORT");
                    ////ListRptName.Items.Add("Department Min & Max Wages");
                    ////ListRptName.Items.Add("Designation Wise Worker Employed");
                    //ListRptName.Items.Add("MALE FEMALE COUNT REPORT");
                    ////ListRptName.Items.Add("MONTHLY OT PAYSLIP");
                    ////ListRptName.Items.Add("MONTHLY OT CHECKLIST");
                    ////ListRptName.Items.Add("DAY EMPLOYEE SUMMARY FOR WORKER IN");
                    ////ListRptName.Items.Add("DAY EMPLOYEE SUMMARY BETWEEN DATES FOR WORKER IN");
                    ////ListRptName.Items.Add("EMPLOYEE NEW JOINING");
                    ////ListRptName.Items.Add("EMPLOYEE RESIGN");

                    //////ListRptName.Items.Add("MALE FEMALE COUNT REPORT");
                    ////ListRptName.Items.Add("PRESENT ABSENT STRENGTH REPORT");
                    ////ListRptName.Items.Add("SALARY COVER REPORT");   

                    ////ListRptName.Items.Add("UNPAID SALARY COVER REPORT");
                    ////ListRptName.Items.Add("COVER ABSTRACT REPORT");


                    string query = "";
                    DataTable DT = new DataTable();

                    query = "Select ReportName From ReportType_Name Where ReportType='ABSTRACT' Order by Cast(ReportID as Int) ";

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
                if (ddlRptName.SelectedItem.Text == "STATUTORY REPORTS")
                {
                    ListRptName.Items.Add("FORM-12");
                    ListRptName.Items.Add("FORM-15");
                    ListRptName.Items.Add("FORM-25B");
                }
                if (ddlRptName.SelectedItem.Text == "OTHERS")
                {

                    string query = "";
                    DataTable DT = new DataTable();

                    query = "Select ReportName From ReportType_Name Where ReportType='OTHERS' Order by Cast(ReportID as Int) ";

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
                if (ddlRptName.SelectedItem.Text == "MANAGEMENT")
                {

                    string query = "";
                    DataTable DT = new DataTable();

                    query = "Select ReportName From ReportType_Name Where ReportType='MANAGEMENT' Order by Cast(ReportID as Int) ";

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
                if (ddlRptName.SelectedItem.Text == "AUDITOR")
                {

                    string query = "";
                    DataTable DT = new DataTable();

                    query = "Select ReportName From ReportType_Name Where ReportType='AUDITOR' Order by Cast(ReportID as Int) ";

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

            if (RptLabel.Text.Trim() == "EMPLOYEE WISE DAY ATTN. - BETWEEN DATES")
            {
                if (ddlEmpName.SelectedItem == null ||
                    ddlEmpName.SelectedItem.Text.Trim() == "- select -")
                {
                    ScriptManager.RegisterStartupScript(
                        this, GetType(), "window",
                        "alert('Select EmpName');", true);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtFrmdate.Text))
                {
                    ScriptManager.RegisterStartupScript(
                        this, GetType(), "window",
                        "alert('Enter FromDate');", true);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtTodate.Text))
                {
                    ScriptManager.RegisterStartupScript(
                        this, GetType(), "window",
                        "alert('Enter ToDate');", true);
                    return;
                }

                string employeeText = ddlEmpName.SelectedItem.Text.Trim();

                string[] items = employeeText.Split(
                    new string[] { "->" },
                    StringSplitOptions.None
                );

                if (items.Length < 2)
                {
                    ScriptManager.RegisterStartupScript(
                        this, GetType(), "window",
                        "alert('Invalid Employee selection');", true);
                    return;
                }

                string empCode = items[0].Trim();

                string reportUrl =
                    ResolveUrl("~/HR_Reports/HR_EmployeeWiseDayAttendanceReport.aspx") +
                    "?Division=" + Server.UrlEncode(ddlDivision.SelectedItem.Text.Trim()) +
                    "&EmpCode=" + Server.UrlEncode(empCode) +
                    "&status=" + Server.UrlEncode(status ?? "") +
                    "&Date1=" + Server.UrlEncode(txtFrmdate.Text.Trim()) +
                    "&Date2=" + Server.UrlEncode(txtTodate.Text.Trim());

                string script =
                    "window.open('" +
                    reportUrl.Replace("'", "\\'") +
                    "', '_blank');";

                ScriptManager.RegisterStartupScript(  this, GetType(), "OpenEmployeeAttendanceReport", script, true );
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

                if (RptLabel.Text == "DAY ATTN. - DAY WISE :: BELOW HOURS")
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

                if (RptLabel.Text == "MONTH WISE EMPLOYEE WORKING DAYS")
                {

                    if (ddlYear.SelectedItem.Text == "-Select-")
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter Below Hour');", true);
                    }
                    else
                    {
                        ResponseHelper.Redirect("HR_MonthWise_Attn_Details.aspx?Division=" + ddlDivision.SelectedItem.Text + "&Category=" + ddlWagesType.SelectedItem.Text + "&Year=" + ddlYear.SelectedItem.Text + "&Empcode=" + ddlEmpName.SelectedItem.Text, "_blank", "");
                    }
                }

                if (RptLabel.Text == "DAY ATTN. - DAY WISE :: ABOVE HOURS")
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

                if (RptLabel.Text == "DAY ATTN. - DAY WISE :: BETWEEN HOURS")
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

                if (RptLabel.Text == "MISMATCH (NO-SHIFT) REPORT - DAY WISE")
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

                //---------------------------------------------------------------------------------

                //Report - SPECIFIC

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

                //---------------------------------------------------------------------------------

                //Report - ABSTRACT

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

                if (RptLabel.Text == "IMPROPER PUNCHES REPORT")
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

                //---------------------------------------------------------------------------------

                //Report - Others

                if (RptLabel.Text == "EMPLOYEE PROFILE")
                {
                    //if (ddlEmpName.SelectedItem.Text == "- select -")
                    //{
                    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter Shift');", true);
                    //}
                    //else
                    //{

                    //+ "&Empcode=" + ddlEmpName.SelectedItem.Text

                    ResponseHelper.Redirect("HR_EmployeeProfile.aspx?Division=" + ddlDivision.SelectedItem.Text + "&Empcode=" + ddlEmpName.SelectedItem.Text, "_blank", "");
                    //}
                }

                //---------------------------------------------------------------------------------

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

            // Report - ALL

            if (RptLabel.Text == "DAY ATTENDANCE - DAY WISE" || RptLabel.Text == "ATTN. TALLY REPORT - WITH BREAK TIME" || RptLabel.Text == "DAY WISE ATTN. - AUTO MAIL REPORT")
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
                    ResponseHelper.Redirect("HR_DayAttendanceDayWise.aspx?ReportName=" + RptLabel.Text + "&Division=" + ddlDivision.SelectedItem.Text + "&Punching_Type=" + txtPunching_Type.SelectedValue + "&PunchType=" + ddlPunchingType.SelectedValue + "&ShiftType1=" + ddlShift.SelectedValue + "&Status=" + status + "&Date=" + txtFrmdate.Text, "_blank", "");
                }
            }


            //if (RptLabel.Text == "Lunch Report" || RptLabel.Text == "Lunch Report")
            //{

            //    if (txtFrmdate.Text == "")
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate');", true);
            //    }

            //    else if (txtTodate.Text == "")
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter ToDate');", true);
            //    }
            //    else if (txtTokenNo.Text == "")
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter TokenNo');", true);
            //    }
            //    else
            //    {
            //        ResponseHelper.Redirect(" HR_Lunch_Report.aspx?ReportName=" + RptLabel.Text + "&Division=" + ddlDivision.SelectedItem.Text + "&TokenNO=" + txtTokenNo.Text + "&status=" + status + "&wages=" + ddlWagesType.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text, "_blank", "");
            //    }

            //}

            if (RptLabel.Text == "DAY ATTENDANCE - BETWEEN DATES" || RptLabel.Text == "DAY ATTN. - BETWEEN DATES")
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

                if (ChkExtrahrs.Checked == true)
                {
                    Hours_Check = "Extra Hours";
                }

                if (ChkShiftRpt.Checked == true)
                {
                    Hours_Check = "Shift";
                }

                if (txtFrmdate.Text != "" && txtTodate.Text != "")
                {
                    ResponseHelper.Redirect("HR_MusterReportBWDates.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&Wages=" + TempWages + "&Status=" + status + "&Rpt_Type_Str=" + Hours_Check + "&TokenNo=" + txtTokenNo.Text + "&RptType=" + RptLabel.Text + "&EmpType=" + ddlEmpType.SelectedItem.Text, "_blank", "");
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate and ToDate');", true);
                }
            }

            if (RptLabel.Text == "INDIVIDUAL ATTENDANCE REPORT" || RptLabel.Text == "TIME CARD")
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
                    ResponseHelper.Redirect("individualAttendanceReport.aspx?ReportName=" + RptLabel.Text + "&Division=" + ddlDivision.SelectedItem.Text + "&TokenNO=" + txtTokenNo.Text + "&status=" + status + "&wages=" + ddlWagesType.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text, "_blank", "");
                }

            }

            if (RptLabel.Text == "SHIFT WISE PRESENT TOTAL DAYS")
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

            if (RptLabel.Text == "DAILY BASIC LEAVE REPORT")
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

            if (RptLabel.Text == "LATE COMERS FINES REPORT" || RptLabel.Text == "ACTUAL VS SUPERVISOR MANUAL ATTN.")
            {

                if (txtFrmdate.Text != "" && txtTodate.Text != "")
                {
                    //BetweenDate_Full_Details_Report();
                    //ResponseHelper.Redirect("MusterReportBWDates.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&Wages=" + TempWages, "_blank", "");
                    ResponseHelper.Redirect("HR_Late_Coming_CO.aspx?FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&Wages=" + ddlWagesType.SelectedItem.Text + "&TokenNo=" + txtTokenNo.Text + "&ReportName=" + RptLabel.Text, "_blank", "");
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate and ToDate');", true);
                }
            }

            if (RptLabel.Text == "DAY WISE LATE COMERS DETAILS ")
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

            if (RptLabel.Text == "PAYROLL ATTENDANCE(SAP UPLOAD)" || RptLabel.Text == "PAYROLL ATTENDANCE(AUTO UPLOAD)")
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
                    ResponseHelper.Redirect("HR_Precot_PayrollAttendance.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&Todate=" + txtTodate.Text + "&wages=" + ddlWagesType.SelectedItem.Text + "&TokenNo=" + txtTokenNo.Text + "&ReportName=" + RptLabel.Text, "_blank", "");
                }

            }

            if (RptLabel.Text == "MANUAL ATTENDANCE - BETWEEN DATES")
            {
                if (txtFrmdate.Text != "" && txtTodate.Text != "")
                {
                    //ResponseHelper.Redirect("ManualAttendanceReport.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text, "_blank", "");
                    //ResponseHelper.Redirect("ManualAttendanceReport.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&Status=" + status, "_blank", "");
                    ResponseHelper.Redirect("HR_ManualAttendanceReport.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&Status=" + status + "&Wages=" + ddlWagesType.SelectedItem.Text + "&TokenNo=" + txtTokenNo.Text, "_blank", "");
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate and ToDate');", true);
                }
            }

            if (RptLabel.Text == "OT Report - DAY WISE")
            {
                Session["excel"] = "yes";

                if (ddlShift.SelectedItem.Text == "- select -")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter Shift');", true);
                }
                else if (txtFrmdate.Text == "" || txtTodate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter Date');", true);
                }
                else
                {
                    ResponseHelper.Redirect("DayAttendanceShiftAllowance.aspx?RptName=OT Report DAY WISE&Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&Status=" + status + "&Shift=" + ddlShift.SelectedItem.Text + "&Wages=" + ddlWagesType.SelectedItem.Text + "&TokenNo=" + txtTokenNo.Text, "_blank", "");

                }
            }

            //---------------------------------------------------------------------------------------------------------

            // Report - SPECIFIC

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

            //---------------------------------------------------------------------------------------------------------

            // Report - ABSTRACT

            if (RptLabel.Text == "FORM-I WORK MEN PERMANENT")
            {
                //if (ddlWagesType.SelectedItem.Text == "-Select-")
                //{
                //    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter Wages Type');", true);
                //}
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
                    string TempWages = ddlWagesType.SelectedItem.Text.Replace("&", "_");
                    ResponseHelper.Redirect("HR_FormI-WorkMenPermanent.aspx?FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&WagesType=" + TempWages, "_blank", "");
                }
            }

            if (RptLabel.Text == "FORM6-NFH")
            {
                //if (ddlWagesType.SelectedItem.Text == "-Select-")
                //{
                //    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter Wages Type');", true);
                //}

                if (ddlYear.SelectedItem.Text == "- select -")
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

            //---------------------------------------------------------------------------------------------------------

            // Report - MANAGEMENT


            if (RptLabel.Text.ToString().ToUpper() == "EMPLOYEE TOTAL WORKING HOURS".ToString().ToUpper())
            {
                if (txtFrmdate.Text.ToString() == "" || txtTodate.Text.ToString() == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select the FromDate And ToDate...');", true);
                }
                else
                {
                    ResponseHelper.Redirect("HR_Rpt_Emp_Total_Work_Hours_New.aspx?ReportType=" + "Excel" + "&ReportName=" + "EMPLOYEE TOTAL WORKING HOURS" + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text, "_blank", "");
                }
            }
            if (RptLabel.Text.ToString().ToUpper() == "EMPLOYEE ATTRITION REPORT".ToString().ToUpper())
            {
                if (txtFrmdate.Text.ToString() == "" || txtTodate.Text.ToString() == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select the FromDate And ToDate...');", true);
                }
                else
                {
                    ResponseHelper.Redirect("HR_Rpt_Emp_Total_Work_Hours_New.aspx?ReportType=" + "Excel" + "&ReportName=" + "EMPLOYEE ATTRITION REPORT" + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text, "_blank", "");
                }
            }

            if (RptLabel.Text.ToString().ToUpper() == "ALL UNIT EMPLOYEE ATTRITION REPORT".ToString().ToUpper())
            {
                if (txtFrmdate.Text.ToString() == "" || txtTodate.Text.ToString() == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select the FromDate And ToDate...');", true);
                }
                else
                {
                    ResponseHelper.Redirect("HR_Rpt_Emp_Total_Work_Hours_New.aspx?ReportType=" + "Excel" + "&ReportName=" + "ALL UNIT EMPLOYEE ATTRITION REPORT" + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text, "_blank", "");
                }
            }


            //---------------------------------------------------------------------------------------------------------

            // Report - ABSTRACT

            if (RptLabel.Text == "LONG LEAVE ABSENT - BETWEEN DATES")
            {
                if (txtLLeaveDays.Text == "" || txtLLeaveDays.Text == "0" || txtLLeaveDays.Text == "0.0" || txtLLeaveDays.Text == "0.00" || txtLLeaveDays.Text == "00.00")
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

            //---------------------------------------------------------------------------------------------------------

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

            if (RptLabel.Text == "Lunch Report")
            {
                if (txtFrmdate.Text.Trim() == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate');", true);
                }
                else
                {
                    string RptName = "Lunch Report";
                    // If To Date is blank, use From Date so the report is for that single day
                    string toDate = txtTodate.Text.Trim() == "" ? txtFrmdate.Text.Trim() : txtTodate.Text.Trim();

                    ResponseHelper.Redirect("HR_Lunch_Report.aspx?ReportName=" + RptName + "&FromDate=" + txtFrmdate.Text.Trim() + "&ToDate=" + toDate, "_blank", "");
                }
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

            if (RptLabel.Text == "SHIFT ALLOWANCE REPORT")
            {
                string TempWages = ddlWagesType.SelectedItem.Text.Replace("&", "_");
                if (txtFrmdate.Text != "" && txtTodate.Text != "")
                {
                    //ResponseHelper.Redirect("MusterReportBWDates.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&Wages=" + TempWages, "_blank", "");
                    ResponseHelper.Redirect("DayAttendanceShiftAllowance.aspx?RptName=" + "Shift Allowance" + "&Division=" + ddlDivision.SelectedItem.Text + "&Shift=" + ddlShift.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&Wages=" + TempWages, "_blank", "");
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter FromDate and ToDate');", true);
                }
            }

            if (RptLabel.Text == "PAYROLL ATTENDANCE STAFF")
            {
                string TempWages = ddlWagesType.SelectedItem.Text.Replace("&", "_");
                if (txtFrmdate.Text != "" && txtTodate.Text != "")
                {
                    //ResponseHelper.Redirect("MusterReportBWDates.aspx?Division=" + ddlDivision.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&Wages=" + TempWages, "_blank", "");
                    ResponseHelper.Redirect("DayAttendanceShiftAllowance.aspx?RptName=" + "LOP Days" + "&Division=" + ddlDivision.SelectedItem.Text + "&Shift=" + ddlShift.SelectedItem.Text + "&FromDate=" + txtFrmdate.Text + "&ToDate=" + txtTodate.Text + "&Wages=" + TempWages, "_blank", "");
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

            if (RptLabel.Text == "ATTENDANCE SUMMARY - BETWEEN DATES")
            {
                string TempWages = ddlWagesType.SelectedItem.Text.Replace("&", "_");
                string Hours_Check = "ATTENDANCE SUMMARY ONLY";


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
            Between_Date_Extra_Hours_Report.Visible = false;

            btnSendMail.Visible = false;
            btnSapConf.Visible = false;

            //Report Type - All

            if (RptLabel.Text == "DAY ATTENDANCE - DAY WISE")
            {
                Between_Date_Extra_Hours_Report.Visible = false;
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
            if (RptLabel.Text == "Lunch Report")
            {
                Between_Date_Extra_Hours_Report.Visible = false;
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
                txtbelowHrs.Enabled = false;
                txtAboveHrs.Enabled = false;

                divChkNonOtherState.Visible = false;
                divChkOtherState.Visible = false;
                divchkapproval.Visible = false;
                divchkPending.Visible = false;
                divtxtAppointment_No.Visible = false;
                divchkBWDate_Hours.Visible = false;
                btnReport.Enabled = false; 
                // Clear();

            }
            if (RptLabel.Text == "ACTUAL VS SUPERVISOR MANUAL ATTN.")
            {
                Between_Date_Extra_Hours_Report.Visible = false;
                Punching_Type_DIV.Visible = true;
                btnReport.Enabled = false;
                btnExcel.Enabled = true;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = true;
                txtTokenNo.Enabled = true;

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

            if (RptLabel.Text == "LATE COMERS FINES REPORT")
            {
                Between_Date_Extra_Hours_Report.Visible = false;
                Punching_Type_DIV.Visible = true;
                btnReport.Enabled = false;
                btnExcel.Enabled = true;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = true;
                txtTokenNo.Enabled = true;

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

            if (RptLabel.Text == "MONTH WISE EMPLOYEE WORKING DAYS")
            {
                Between_Date_Extra_Hours_Report.Visible = false;
                Punching_Type_DIV.Visible = true;
                btnReport.Enabled = true;
                btnExcel.Enabled = false;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = true;
                txtTokenNo.Enabled = true;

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
                txtbelowHrs.Enabled = false;
                txtAboveHrs.Enabled = false;

                divChkNonOtherState.Visible = false;
                divChkOtherState.Visible = false;
                divchkapproval.Visible = false;
                divchkPending.Visible = false;
                divtxtAppointment_No.Visible = false;
                divchkBWDate_Hours.Visible = false;
                divBWShiftRpt.Visible = false;
                Punching_Type_DIV.Visible = false;
                divPunches.Visible = false;
                divLeftDate.Visible = false;

                // Clear();

            }

            if (RptLabel.Text == "ATTN. TALLY REPORT - WITH BREAK TIME")
            {
                Between_Date_Extra_Hours_Report.Visible = false;
                Punching_Type_DIV.Visible = true;
                btnReport.Enabled = false;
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

            if (RptLabel.Text == "DAY ATTENDANCE - BETWEEN DATES")
            {
                btnReport.Enabled = true;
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
                Between_Date_Extra_Hours_Report.Visible = true;
                Clear();

            }




            if (RptLabel.Text == "DAY ATTN. - BETWEEN DATES")
            {
                btnReport.Enabled = true;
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

                divPunches.Visible = false;
                divLeftDate.Visible = false;
                divchkBWDate_Hours.Visible = false;
                txtTokenNo.Enabled = true;
                txtAboveHrs.Enabled = false;
                txtbelowHrs.Enabled = false;
                divBWShiftRpt.Visible = false;

                Between_Date_Summary_Report.Visible = false;
                Between_Date_OT_Summary_Report.Visible = false;
                Between_Date_Extra_Hours_Report.Visible = false;
                Clear();

            }

            if (RptLabel.Text == "INDIVIDUAL ATTENDANCE REPORT" || RptLabel.Text == "TIME CARD")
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
                txtTokenNo.Enabled = true;
                txtAboveHrs.Enabled = false;
                txtbelowHrs.Enabled = false;
                Between_Date_Summary_Report.Visible = false;
                Between_Date_OT_Summary_Report.Visible = false;
                Between_Date_Extra_Hours_Report.Visible = false;
                divBWShiftRpt.Visible = false;
                divLeftDate.Visible = false;
                divPunches.Visible = false;
                divPayDate.Visible = false;

                Clear();

            }

            if (RptLabel.Text == "DAY ATTN. - DAY WISE :: BELOW HOURS")
            {
                Between_Date_Extra_Hours_Report.Visible = false;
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

            if (RptLabel.Text == "DAY ATTN. - DAY WISE :: ABOVE HOURS")
            {
                Between_Date_Extra_Hours_Report.Visible = false;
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

            if (RptLabel.Text == "DAY ATTN. - DAY WISE :: BETWEEN HOURS")
            {
                Between_Date_Extra_Hours_Report.Visible = false;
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

            if (RptLabel.Text == "SHIFT WISE PRESENT TOTAL DAYS")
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

            if (RptLabel.Text == "DAILY BASIC LEAVE REPORT")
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
                Between_Date_Extra_Hours_Report.Visible = false;
                Clear();

            }

            if (RptLabel.Text == "DAY WISE ATTN. - AUTO MAIL REPORT")
            {
                Between_Date_Extra_Hours_Report.Visible = false;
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

            if (RptLabel.Text == "LATE COMERS FINE REPORT")
            {
                Between_Date_Extra_Hours_Report.Visible = false;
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

            if (RptLabel.Text == "DAY WISE LATE COMERS DETAILS ")
            {
                Between_Date_Extra_Hours_Report.Visible = false;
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

            if (RptLabel.Text == "MANUAL ATTENDANCE - DAY DATES")
            {
                Between_Date_Extra_Hours_Report.Visible = false;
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

            if (RptLabel.Text == "MISMATCH (NO-SHIFT) REPORT - DAY WISE")
            {
                Between_Date_Extra_Hours_Report.Visible = false;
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

            if (RptLabel.Text == "PAYROLL ATTENDANCE(SAP UPLOAD)")
            {
                Between_Date_Extra_Hours_Report.Visible = false;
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
                txtTokenNo.Enabled = true;
                btnSapConf.Visible = false;

                Clear();
            }
            if (RptLabel.Text == "PAYROLL ATTENDANCE(AUTO UPLOAD)")
            {

                Between_Date_Extra_Hours_Report.Visible = false;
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
                txtTokenNo.Enabled = true;
                btnSapConf.Visible = true;

                Clear();
            }

            if (RptLabel.Text == "MANUAL ATTENDANCE - BETWEEN DATES")
            {
                Between_Date_Extra_Hours_Report.Visible = false;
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

            if (RptLabel.Text == "OT Report - DAY WISE")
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
                txtTokenNo.Enabled = true;
                txtAboveHrs.Enabled = false;
                txtbelowHrs.Enabled = false;
                Between_Date_Summary_Report.Visible = false;
                Between_Date_OT_Summary_Report.Visible = true;
                Between_Date_Extra_Hours_Report.Visible = false;
                divPunches.Visible = false;
                divBWShiftRpt.Visible = false;
                Clear();

            }

            //-----------------------------------------------------------------------------------------------------------------


            //Report Type - SPECIFIC

            if (RptLabel.Text == "EMPLOYEE WISE DAY ATTENDANCE - BETWEEN DATES")
            {
                Between_Date_Extra_Hours_Report.Visible = false;
                btnAttendanceDetails.Visible = false;
                btnReport.Enabled = true;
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

            if (RptLabel.Text == "EMPLOYEE FULL PROFILE")
            {
                Between_Date_Extra_Hours_Report.Visible = false;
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
                Between_Date_Extra_Hours_Report.Visible = false;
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
                Between_Date_Extra_Hours_Report.Visible = false;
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

            //-----------------------------------------------------------------------------------------------------------------

            //Report Type - Abstract

            if (RptLabel.Text == "FORM-I WORK MEN PERMANENT")
            {
                Between_Date_Extra_Hours_Report.Visible = false;
                btnReport.Enabled = true;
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

            if (RptLabel.Text == "FORM6-NFH")
            {
                Between_Date_Extra_Hours_Report.Visible = false;
                btnReport.Enabled = false;
                btnExcel.Enabled = true;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = false;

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

            if (RptLabel.Text == "FORM 22")
            {
                Between_Date_Extra_Hours_Report.Visible = false;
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

            if (RptLabel.Text == "IMPROPER PUNCHES REPORT")
            {
                Between_Date_Extra_Hours_Report.Visible = false;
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

            if (RptLabel.Text == "DEPARTMENT ABSTRACT REPORT")
            {
                Between_Date_Extra_Hours_Report.Visible = false;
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

            if (RptLabel.Text == "MALE FEMALE COUNT REPORT")
            {
                Between_Date_Extra_Hours_Report.Visible = false;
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

            //-----------------------------------------------------------------------------------------------------------------

            //Report Type - Others

            if (RptLabel.Text == "LONG LEAVE ABSENT - BETWEEN DATES")
            {
                Between_Date_Extra_Hours_Report.Visible = false;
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

            if (RptLabel.Text == "PRESENT DETAILS")
            {
                divchkBWDate_Hours.Visible = false;
                Between_Date_Extra_Hours_Report.Visible = false;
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

            if (RptLabel.Text == "EMPLOYEE PROFILE")
            {
                Between_Date_Extra_Hours_Report.Visible = false;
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

            //-----------------------------------------------------------------------------------------------------------------
            //Report Type - MANAGEMENT

            if (RptLabel.Text.ToString().ToUpper() == "EMPLOYEE TOTAL WORKING HOURS".ToString().ToUpper()
                || RptLabel.Text.ToString().ToUpper() == "EMPLOYEE ATTRITION REPORT".ToString().ToUpper()
                || RptLabel.Text.ToString().ToUpper() == "ALL UNIT EMPLOYEE ATTRITION REPORT".ToString().ToUpper())
            {
                btnReport.Enabled = true;
                btnExcel.Enabled = true;
                txtFrmdate.Enabled = true;
                txtTodate.Enabled = true;

                ddlDivision.Enabled = false;

                Between_Date_Extra_Hours_Report.Visible = false;
                Punching_Type_DIV.Visible = false;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = false;
                txtTokenNo.Enabled = false;
                ddlShift.Enabled = false;
                ddlYear.Enabled = false;
                ddlIsAct.Enabled = false;
                ddlCategory.Enabled = false;
                txtTypeOfCertificate.Enabled = false;
                txtleavedays.Enabled = false;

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
            }


            //-----------------------------------------------------------------------------------------------------------------
            if (RptLabel.Text == "DAY ATTN. MAN DAYS WITH PERCENTAGE")
            {
                Between_Date_Extra_Hours_Report.Visible = false;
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

            if (RptLabel.Text == "ABSENT REPORT :: DAY WISE")
            {
                Between_Date_Extra_Hours_Report.Visible = false;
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

            if (RptLabel.Text == "DAY EMPLOYEE SUMMARY FOR WORKER IN")
            {
                Between_Date_Extra_Hours_Report.Visible = false;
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



            if (RptLabel.Text == "APPOINTMENT LETTER")
            {
                Between_Date_Extra_Hours_Report.Visible = false;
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
                Between_Date_Extra_Hours_Report.Visible = false;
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
                Between_Date_Extra_Hours_Report.Visible = false;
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
                Between_Date_Extra_Hours_Report.Visible = false;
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
                Between_Date_Extra_Hours_Report.Visible = false;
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
                Between_Date_Extra_Hours_Report.Visible = false;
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

            if (RptLabel.Text == "DAY EMPLOYEE SUMMARY BETWEEN DATES FOR WORKER IN")
            {
                Between_Date_Extra_Hours_Report.Visible = false;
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
                Between_Date_Extra_Hours_Report.Visible = false;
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

            if (RptLabel.Text == "MAN DAYS REPORT ABSTRACT" || RptLabel.Text == "DAY ATTENDANCE WITH LUNCH - DAY WISE" || RptLabel.Text == "DAY ATTENDANCE TOKEN NO - DAY WISE")
            {
                Between_Date_Extra_Hours_Report.Visible = false;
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
                Between_Date_Extra_Hours_Report.Visible = false;
                txtTokenNo.Enabled = false;
                Clear();
            }

            if (RptLabel.Text == "Designation Wise Worker Employed")
            {
                Between_Date_Extra_Hours_Report.Visible = false;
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



            if (RptLabel.Text == "FORM-12" || RptLabel.Text == "FORM-14")
            {
                Between_Date_Extra_Hours_Report.Visible = false;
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



            if (RptLabel.Text == "ADOLESCENT REPORT")
            {
                Between_Date_Extra_Hours_Report.Visible = false;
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
                Between_Date_Extra_Hours_Report.Visible = false;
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
                Between_Date_Extra_Hours_Report.Visible = false;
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
                Between_Date_Extra_Hours_Report.Visible = false;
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

                Between_Date_Extra_Hours_Report.Visible = false;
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

            if (RptLabel.Text == "ATTENDANCE SUMMARY - BETWEEN DATES")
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
                txtTokenNo.Enabled = true;
                txtAboveHrs.Enabled = false;
                txtbelowHrs.Enabled = false;
                Between_Date_Summary_Report.Visible = false;
                Between_Date_OT_Summary_Report.Visible = false;
                Between_Date_Extra_Hours_Report.Visible = false;
                Clear();

            }





            if (RptLabel.Text == "DAY ATTENDANCE SUMMARY")
            {
                Between_Date_Extra_Hours_Report.Visible = false;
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



            if (RptLabel.Text == "LUNCH REPORT BETWEEN DATES")
            {
                Between_Date_Extra_Hours_Report.Visible = false;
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
                Between_Date_Extra_Hours_Report.Visible = false;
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
                Between_Date_Extra_Hours_Report.Visible = false;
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

            if (RptLabel.Text == "PAYROLL ATTENDANCE STAFF")
            {
                Between_Date_Extra_Hours_Report.Visible = false;
                btnReport.Enabled = false;
                btnExcel.Enabled = true;
                ddlEmpName.Enabled = false;
                ddlDepartment.Enabled = false;
                ddlWagesType.Enabled = false;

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
                btnSapConf.Visible = true;
                Clear();
            }

            if (RptLabel.Text == "SHIFT ALLOWANCE REPORT")
            {
                Between_Date_Extra_Hours_Report.Visible = false;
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

            if (RptLabel.Text == "EMPLOYEE ID CARD FORMAT")
            {
                Between_Date_Extra_Hours_Report.Visible = false;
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
                Between_Date_Extra_Hours_Report.Visible = false;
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
                Between_Date_Extra_Hours_Report.Visible = false;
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
                Between_Date_Extra_Hours_Report.Visible = false;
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
                Between_Date_Extra_Hours_Report.Visible = false;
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
                Between_Date_Extra_Hours_Report.Visible = false;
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
                Between_Date_Extra_Hours_Report.Visible = false;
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
                Between_Date_Extra_Hours_Report.Visible = false;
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
                Between_Date_Extra_Hours_Report.Visible = false;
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



            if (RptLabel.Text == "WEEKLY OT HOURS")
            {
                Between_Date_Extra_Hours_Report.Visible = false;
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
                Between_Date_Extra_Hours_Report.Visible = false;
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
                Between_Date_Extra_Hours_Report.Visible = false;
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
                Between_Date_Extra_Hours_Report.Visible = false;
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
                Between_Date_Extra_Hours_Report.Visible = false;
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
                Between_Date_Extra_Hours_Report.Visible = false;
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
                Between_Date_Extra_Hours_Report.Visible = false;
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
                Between_Date_Extra_Hours_Report.Visible = false;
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
                chkOT_Report.Checked = false;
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
                ChkExtrahrs.Checked = false;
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

                if (ddlShift.SelectedValue == "SHIFT3")
                {
                    SSQL = "SELECT Distinct Shift,CompCode,LocCode,Shift_From,Shift_To,ToAddress,CC_Add,BCC_Add,Subject,Add_Days,";
                    SSQL = SSQL + " Convert(varchar(20),DATEADD(day, 0,Convert(Date, '" + txtFrmdate.Text + "',103)),103) as Report_Date,";
                    SSQL = SSQL + " Convert(varchar(20),DATEADD(day, 1, Convert(Date, '" + txtFrmdate.Text + "',103)),103) as Report_ToDate ";
                    SSQL = SSQL + " from HR_Daily_Shift_Mail_Address ";
                    SSQL = SSQL + " Where Shift='" + ddlShift.SelectedItem.Text + "' and LocCode='" + SessionLcode + "' Order by LocCode Asc";
                }
                else
                {
                    SSQL = "SELECT Distinct Shift,CompCode,LocCode,Shift_From,Shift_To,ToAddress,CC_Add,BCC_Add,Subject,Add_Days,";
                    SSQL = SSQL + " Convert(varchar(20),DATEADD(day, Add_Days,Convert(Date, '" + txtFrmdate.Text + "',103)),103) as Report_Date,";
                    SSQL = SSQL + " Convert(varchar(20),DATEADD(day, ToAdd_Days, Convert(Date, '" + txtFrmdate.Text + "',103)),103) as Report_ToDate ";
                    SSQL = SSQL + " from HR_Daily_Shift_Mail_Address ";
                    SSQL = SSQL + " Where Shift='" + ddlShift.SelectedItem.Text + "' and LocCode='" + SessionLcode + "' Order by LocCode Asc";
                }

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

                if (SessionLcode.ToUpper() == "PRECOT - M".ToString().ToUpper())
                {
                    if (ddlPunchingType.SelectedValue == "Multiple Punching")
                    {
                        Shift_Daily_Mail_Report_Sent_Function_Call_M_Unit(Report_Date_Str, Report_Date_Str1, Report_Shift_From_Time, Report_Shift_To_Time, Report_Shift_BRK_From_Time, Report_Shift_BRK_To_Time);
                    }
                    else
                    {
                        Shift_Daily_Mail_Report_Sent_Function_Call_M_Unit_Single_Punching(Report_Date_Str, Report_Date_Str1, Report_Shift_From_Time, Report_Shift_To_Time);
                    }



                }
                else
                {
                    if (ddlPunchingType.SelectedValue == "Multiple Punching")
                    {
                        Shift_Daily_Mail_Report_Sent_Function_Call(Report_Date_Str, Report_Date_Str1, Report_Shift_From_Time, Report_Shift_To_Time, Report_Shift_BRK_From_Time, Report_Shift_BRK_To_Time);
                    }
                    else
                    {
                        Shift_Daily_Mail_Report_Sent_Function_Call_Single_Punching(Report_Date_Str, Report_Date_Str1, Report_Shift_From_Time, Report_Shift_To_Time);
                    }
                }
            }

        }
        catch (Exception ex)
        {

        }
    }


    private void Shift_Daily_Mail_Report_Sent_Function_Call_M_Unit(string Report_Date, string Report_Date1, string Search_From_Time, string Search_To_Time, string Break_From_Time, string Break_To_Time)
    {
        try
        {
            DataGrid GvExcel = new DataGrid();
            string SSQL = "";
            DataTable DT = new DataTable();

            // PM - 1

            if (ddlShift.SelectedItem.Text == "SHIFT1")
            {
                //Time Input 
                //Day   : 08:00 To 16:00 
                //Break : 11:00 To 14:30

                Search_From_Time = "07:00";
                Search_To_Time = "10:30";
                Break_From_Time = "10:59";
                Break_To_Time = "14:30";
                Break_Date = Report_Date;

            }
            else if (ddlShift.SelectedItem.Text == "SHIFT2")
            {
                //Time Input 
                //Day   : 16:00 To 00:00 
                //Break : 19:00 To 22:30

                Search_From_Time = "15:30";
                Search_To_Time = "18:30";
                Break_From_Time = "18:59";
                Break_To_Time = "22:31";
                Break_Date = Report_Date;
            }
            else if (ddlShift.SelectedItem.Text == "SHIFT3")
            {
                //Time Input 
                //Day   : 00:00 To 08:00 
                //Break : 01:30 To 04:30

                Search_From_Time = "22:30";
                Search_To_Time = "02:30";
                Break_From_Time = "01:29";
                Break_To_Time = "04:31";
                Break_Date = Report_Date1;
            }
            else if (ddlShift.SelectedItem.Text == "SHIFT4")
            {
                //Time Input 
                //Day   : 20:00 To 04:00 
                //Break : 01:30 To 03:30

                Search_From_Time = "19:30";
                Search_To_Time = "21:30";
                Break_From_Time = "01:29";
                Break_To_Time = "03:31";
                Break_Date = Report_Date1;
            }

            SSQL = " Select  B.Division[Unit],B.DeptName,B.EmpLevel[Category],B.MachineID,B.oldEmpno[OLD_EmpNo],B.FirstName[EmpName],";

            //Day IN

            SSQL = SSQL + " (Select Top (1) (Format(cast(A.TimeIN as datetime),'HH:mm tt')) from LogTime_IN A ";
            SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=A.MachineID and B.CompCode=A.CompCode and B.LocCode=A.LocCode ";
            SSQL = SSQL + " where A.Compcode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And A.MachineID=C.MachineID and ";
            SSQL = SSQL + " Convert (Datetime,TimeIN,105) >= Convert(Datetime, '" + Report_Date + " " + Search_From_Time + "',105) And ";
            SSQL = SSQL + " Convert (Datetime,TimeIN,105) <= Convert(Datetime, '" + Report_Date1 + " " + Search_To_Time + "',105)) [Day_In], ";

            //Break Out

            SSQL = SSQL + " (Select Top (1) Format(cast(A.TimeOut as datetime),'hh:mm tt') from LogTime_OUT A ";
            SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=A.MachineID and B.CompCode=A.CompCode and B.LocCode=A.LocCode ";
            SSQL = SSQL + " where A.Compcode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And A.MachineID=C.MachineID and ";
            SSQL = SSQL + " Convert (Datetime,TimeOut,105) >= Convert(Datetime, '" + Break_Date + " " + Break_From_Time + "',105) And ";
            SSQL = SSQL + " Convert (Datetime,TimeOut,105) <= Convert(Datetime, '" + Break_Date + " " + Break_To_Time + "',105)) [Break_Out], ";

            //Break IN

            SSQL = SSQL + " (Select Top (1) (Format(cast(A.TimeIN as datetime),'HH:mm tt')) from LogTime_IN A ";
            SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=A.MachineID and B.CompCode=A.CompCode and B.LocCode=A.LocCode ";
            SSQL = SSQL + " where A.Compcode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And A.MachineID=C.MachineID and ";
            SSQL = SSQL + " Convert (Datetime,TimeIN,105) >= Convert(Datetime, '" + Break_Date + " " + Break_From_Time + "',105) And ";
            SSQL = SSQL + " Convert (Datetime,TimeIN,105) <= Convert(Datetime, '" + Break_Date + " " + Break_To_Time + "',105)) [Break_IN] ";

            SSQL = SSQL + " From LogTime_IN C ";
            SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=C.MachineID and B.CompCode=C.CompCode and B.LocCode=C.LocCode ";
            SSQL = SSQL + " where C.Compcode='" + SessionCcode + "' And C.LocCode='" + SessionLcode + "' And Division='PM 1' and B.Wages<>'M1' And ";
            SSQL = SSQL + " Convert (Datetime,TimeIN,105) >= Convert(Datetime, '" + Report_Date + " " + Search_From_Time + "',105) And ";
            SSQL = SSQL + " Convert (Datetime,TimeIN,105) <= Convert(Datetime, '" + Report_Date1 + " " + Search_To_Time + "',105) ";
            SSQL = SSQL + " Order by C.TimeIN Asc,C.MachineID ";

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
                        facilityWorksheet.Cells["A2:H2"].Value = "Shift IN Time Report Details (PM_1) - " + Report_Date + " - " + Report_Shift_Name;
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

                        SSQL = " Select B.DeptName,Count(*)[Total Presesnt] From LogTime_IN C ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID = C.MachineID and B.CompCode = C.CompCode and B.LocCode = C.LocCode ";
                        SSQL = SSQL + " Where C.Compcode = '" + SessionCcode + "' And C.LocCode = '" + SessionLcode + "' And Division='PM 1' And ";
                        SSQL = SSQL + " B.Wages<>'M1' And ";
                        SSQL = SSQL + " Convert (Datetime,TimeIN,105) >= Convert(Datetime, '" + Report_Date + " " + Search_From_Time + "',105) And ";
                        SSQL = SSQL + " Convert (Datetime,TimeIN,105) <= Convert(Datetime, '" + Report_Date1 + " " + Search_To_Time + "',105) ";
                        SSQL = SSQL + " Group by B.DeptName Order by B.DeptName Asc ";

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
                            SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And B.CompCode='" + SessionCcode + "' ";
                            SSQL = SSQL + " And B.LocCode='" + SessionLcode + "' and B.Division='PM 1' and B.Wages<>'M1' ";
                            //SSQL = SSQL + " And B.ShiftType='" + Report_Shift_Type + "'";
                            SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Report_Date).ToString("yyyy/MM/dd") + " " + Search_From_Time + "'";
                            SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Report_Date1).ToString("yyyy/MM/dd") + " " + Search_To_Time + "'";
                            SSQL = SSQL + " Group by B.DeptName,B.EmpNo";
                            SSQL = SSQL + " ) As P";

                            SSQL = " Select isnull(Count(B.MachineID),0) as [Total_Presesnt] From LogTime_IN C ";
                            SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=C.MachineID and B.CompCode=C.CompCode and B.LocCode=C.LocCode ";
                            SSQL = SSQL + " where C.Compcode='" + SessionCcode + "' And C.LocCode='" + SessionLcode + "' And Division='PM 1' and ";
                            SSQL = SSQL + " B.Wages<>'M1' And ";
                            SSQL = SSQL + " Convert (Datetime,TimeIN,105) >= Convert(Datetime, '" + Report_Date + " " + Search_From_Time + "',105) And ";
                            SSQL = SSQL + " Convert (Datetime,TimeIN,105) <= Convert(Datetime, '" + Report_Date1 + " " + Search_To_Time + "',105) ";
                            SSQL = SSQL + " Group by B.DeptName,B.MachineID ";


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
                    Attachment attachment = new Attachment(outputStream, Report_Shift_Name + "_Report_On_PM_1_" + File_Report_Date + ".xlsx", "application/vnd.ms-excel");

                    string To_Address = Report_ToAddress;
                    string CC_Address = Report_CC_Address;
                    string BCC_Address = Report_BCC_Address;
                    string Mail_Subject = Report_Subject;
                    DateTime dateTime = DateTime.UtcNow.Date;

                    if (Mail_Subject == "")
                    {
                        Mail_Subject = "Shift Report Details (PM_1) " + txtFrmdate.Text.ToString();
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
                        //smtp.Host = "smtp-mail.outlook.com";   // We use gmail as our smtp client
                        //smtp.Host = "smtp-mail.outlook.com";   // We use gmail as our smtp client
                        //smtp.Host = "smtp.zoho.com";

                        smtp.Host = "smtp-mail.outlook.com";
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


            //*************************************************************************************************************************************************
            //*************************************************************************************************************************************************

            //PM - 2

            SSQL = " Select  B.Division[Unit],B.DeptName,B.EmpLevel[Category],B.MachineID,B.oldEmpno[OLD_EmpNo],B.FirstName[EmpName],";

            //Day IN

            SSQL = SSQL + " (Select Top (1) (Format(cast(A.TimeIN as datetime),'HH:mm tt')) from LogTime_IN A ";
            SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=A.MachineID and B.CompCode=A.CompCode and B.LocCode=A.LocCode ";
            SSQL = SSQL + " where A.Compcode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And A.MachineID=C.MachineID and ";
            SSQL = SSQL + " Convert (Datetime,TimeIN,105) >= Convert(Datetime, '" + Report_Date + " " + Search_From_Time + "',105) And ";
            SSQL = SSQL + " Convert (Datetime,TimeIN,105) <= Convert(Datetime, '" + Report_Date1 + " " + Search_To_Time + "',105)) [Day_In], ";

            //Break Out

            SSQL = SSQL + " (Select Top (1) Format(cast(A.TimeOut as datetime),'hh:mm tt') from LogTime_OUT A ";
            SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=A.MachineID and B.CompCode=A.CompCode and B.LocCode=A.LocCode ";
            SSQL = SSQL + " where A.Compcode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And A.MachineID=C.MachineID and ";
            SSQL = SSQL + " Convert (Datetime,TimeOut,105) >= Convert(Datetime, '" + Break_Date + " " + Break_From_Time + "',105) And ";
            SSQL = SSQL + " Convert (Datetime,TimeOut,105) <= Convert(Datetime, '" + Break_Date + " " + Break_To_Time + "',105)) [Break_Out], ";

            //Break IN

            SSQL = SSQL + " (Select Top (1) (Format(cast(A.TimeIN as datetime),'HH:mm tt')) from LogTime_IN A ";
            SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=A.MachineID and B.CompCode=A.CompCode and B.LocCode=A.LocCode ";
            SSQL = SSQL + " where A.Compcode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And A.MachineID=C.MachineID and ";
            SSQL = SSQL + " Convert (Datetime,TimeIN,105) >= Convert(Datetime, '" + Break_Date + " " + Break_From_Time + "',105) And ";
            SSQL = SSQL + " Convert (Datetime,TimeIN,105) <= Convert(Datetime, '" + Break_Date + " " + Break_To_Time + "',105)) [Break_IN] ";

            SSQL = SSQL + " From LogTime_IN C ";
            SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=C.MachineID and B.CompCode=C.CompCode and B.LocCode=C.LocCode ";
            SSQL = SSQL + " where C.Compcode='" + SessionCcode + "' And C.LocCode='" + SessionLcode + "' And Division='PM 2' and B.Wages<>'M1' And ";
            SSQL = SSQL + " Convert (Datetime,TimeIN,105) >= Convert(Datetime, '" + Report_Date + " " + Search_From_Time + "',105) And ";
            SSQL = SSQL + " Convert (Datetime,TimeIN,105) <= Convert(Datetime, '" + Report_Date1 + " " + Search_To_Time + "',105) ";
            SSQL = SSQL + " Order by C.TimeIN Asc,C.MachineID ";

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
                        facilityWorksheet.Cells["A2:H2"].Value = "Shift IN Time Report Details (PM_2) - " + Report_Date + " - " + Report_Shift_Name;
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

                        SSQL = " Select B.DeptName,Count(*)[Total Presesnt] From LogTime_IN C ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID = C.MachineID and B.CompCode = C.CompCode and B.LocCode = C.LocCode ";
                        SSQL = SSQL + " Where C.Compcode = '" + SessionCcode + "' And C.LocCode = '" + SessionLcode + "' And Division='PM 2' And ";
                        SSQL = SSQL + " B.Wages<>'M1' And ";
                        SSQL = SSQL + " Convert (Datetime,TimeIN,105) >= Convert(Datetime, '" + Report_Date + " " + Search_From_Time + "',105) And ";
                        SSQL = SSQL + " Convert (Datetime,TimeIN,105) <= Convert(Datetime, '" + Report_Date1 + " " + Search_To_Time + "',105) ";
                        SSQL = SSQL + " Group by B.DeptName Order by B.DeptName Asc ";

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

                            ////Total Add
                            //SSQL = "Select isnull(Count(EmpNo),0) as [Total_Presesnt] from (";
                            //SSQL = SSQL + " Select B.DeptName,B.EmpNo,FORMAT(Min(A.TimeIN), 'hh:mm tt', 'en-US') as Intime from LogTime_IN A";
                            //SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.MachineID=B.MachineID";
                            //SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And B.CompCode='" + SessionCcode + "' ";
                            //SSQL = SSQL + " And B.LocCode='" + SessionLcode + "' and B.Division='PM 2' and B.Wages<>'M1' ";
                            ////SSQL = SSQL + " And B.ShiftType='" + Report_Shift_Type + "'";
                            //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Report_Date).ToString("yyyy/MM/dd") + " " + Search_From_Time + "'";
                            //SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Report_Date1).ToString("yyyy/MM/dd") + " " + Search_To_Time + "'";
                            //SSQL = SSQL + " Group by B.DeptName,B.EmpNo";
                            //SSQL = SSQL + " ) As P";

                            SSQL = " Select isnull(Count(B.MachineID),0) as [Total_Presesnt] From LogTime_IN C ";
                            SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=C.MachineID and B.CompCode=C.CompCode and B.LocCode=C.LocCode ";
                            SSQL = SSQL + " where C.Compcode='" + SessionCcode + "' And C.LocCode='" + SessionLcode + "' And Division='PM 1' and ";
                            SSQL = SSQL + " B.Wages<>'M1' And ";
                            SSQL = SSQL + " Convert (Datetime,TimeIN,105) >= Convert(Datetime, '" + Report_Date + " " + Search_From_Time + "',105) And ";
                            SSQL = SSQL + " Convert (Datetime,TimeIN,105) <= Convert(Datetime, '" + Report_Date1 + " " + Search_To_Time + "',105) ";
                            SSQL = SSQL + " Group by B.DeptName,B.MachineID ";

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
                    Attachment attachment = new Attachment(outputStream, Report_Shift_Name + "_Report_On_PM_2_" + File_Report_Date + ".xlsx", "application/vnd.ms-excel");

                    string To_Address = Report_ToAddress;
                    string CC_Address = Report_CC_Address;
                    string BCC_Address = Report_BCC_Address;
                    string Mail_Subject = Report_Subject;
                    DateTime dateTime = DateTime.UtcNow.Date;

                    if (Mail_Subject == "")
                    {
                        Mail_Subject = "Shift Report Details (PM_2) " + txtFrmdate.Text.ToString();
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
                        //smtp.Host = "smtp-mail.outlook.com";   // We use gmail as our smtp client
                        //smtp.Host = "smtp-mail.outlook.com";   // We use gmail as our smtp client
                        //smtp.Host = "smtp.zoho.com";
                        smtp.Host = "smtp-mail.outlook.com";
                        smtp.Port = 587;
                        smtp.EnableSsl = true;

                        smtp.UseDefaultCredentials = true;
                        smtp.Credentials = new System.Net.NetworkCredential("autoreports@precot.com", "Vsssjsss@2024");//automail@precot.com Precot@123

                        smtp.Send(Mail_Purchase);

                        Mail_Purchase.Attachments.Dispose();

                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Mail sent Successfully..');", true);
                    }
                }

            }

            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('No Records..');", true);
            }
        }

        catch (Exception ex)
        {

        }
    }

    private void Shift_Daily_Mail_Report_Sent_Function_Call(string Report_Date, string Report_Date1, string Search_From_Time, string Search_To_Time, string Break_From_Time, string Break_To_Time)
    {
        try
        {
            DataGrid GvExcel = new DataGrid();

            string SSQL = "";
            DataTable DT = new DataTable();

            if (SessionLcode == "PRECOT - A")
            {
                if (Report_Shift_Name == "SHIFT1")
                {
                    //Time Input 
                    //Day   : 08:00 To 16:30 
                    //Break : 11:00 To 14:00

                    Search_From_Time = "07:00";
                    Search_To_Time = "10:00";
                    Break_From_Time = "10:59";
                    Break_To_Time = "14:01";
                    Break_Date = Report_Date;


                }
                else if (Report_Shift_Name == "SHIFT2")
                {
                    //Time Input 
                    //Day   : 16:30 To 01:00 
                    //Break : 19:00 To 22:30

                    Search_From_Time = "16:00";
                    Search_To_Time = "18:00";
                    Break_From_Time = "18:59";
                    Break_To_Time = "22:31";
                    Break_Date = Report_Date;

                }
                else if (Report_Shift_Name == "SHIFT3")
                {
                    //Time Input 
                    //Day   : 01:00 To 08:00 
                    //Break : 19:00 To 22:30

                    Report_Date = Report_Date1;

                    Search_From_Time = "00:30";
                    Search_To_Time = "02:15";
                    Break_From_Time = "02:59";
                    Break_To_Time = "06:31";
                    Break_Date = Report_Date;
                }
            }
            else if (SessionLcode == "PRECOT - B")
            {
                if (Report_Shift_Name == "SHIFT1")
                {
                    //Time Input 
                    //Day   : 08:00 To 16:30 
                    //Break : 11:00 To 14:00

                    Search_From_Time = "07:00";
                    Search_To_Time = "10:00";
                    Break_From_Time = "10:59";
                    Break_To_Time = "14:01";
                    Break_Date = Report_Date;

                }
                else if (Report_Shift_Name == "SHIFT2")
                {
                    //Time Input 
                    //Day   : 16:30 To 01:00 
                    //Break : 19:00 To 22:00

                    Search_From_Time = "16:00";
                    Search_To_Time = "18:00";
                    Break_From_Time = "18:59";
                    Break_To_Time = "22:01";
                    Break_Date = Report_Date;
                }
                else if (Report_Shift_Name == "SHIFT3")
                {
                    //Time Input 
                    //Day   : 01:00 To 08:00 
                    //Break : 03:00 To 06:00

                    Report_Date = Report_Date1;

                    Search_From_Time = "00:30";
                    Search_To_Time = "02:15";
                    Break_From_Time = "02:59";
                    Break_To_Time = "06:01";
                    Break_Date = Report_Date;
                }
            }
            else if (SessionLcode == "PRECOT - C" || SessionLcode == "PRECOT - D")
            {
                if (Report_Shift_Name == "SHIFT1")
                {
                    //Time Input 
                    //Day   : 08:00 To 16:30 
                    //Break : 11:00 To 13:30

                    Search_From_Time = "07:00";
                    Search_To_Time = "10:00";
                    Break_From_Time = "10:59";
                    Break_To_Time = "13:01";
                    Break_Date = Report_Date;
                }
                else if (Report_Shift_Name == "SHIFT2")
                {
                    //Time Input 
                    //Day   : 16:30 To 01:00 
                    //Break : 19:00 To 21:30

                    Search_From_Time = "16:00";
                    Search_To_Time = "18:00";
                    Break_From_Time = "18:59";
                    Break_To_Time = "21:31";
                    Break_Date = Report_Date;
                }
                else if (Report_Shift_Name == "SHIFT3")
                {
                    //Report_Date = Report_Date1;

                    //Time Input 
                    //Day   : 01:00 To 08:00 
                    //Break : 03:00 To 05:30

                    Search_From_Time = "23:59";
                    Search_To_Time = "02:15";
                    Break_From_Time = "02:59";
                    Break_To_Time = "05:31";
                    Break_Date = Report_Date1;
                }
            }
            else if (SessionLcode == "PRECOT - K")
            {
                if (Report_Shift_Name == "SHIFT1")
                {
                    //Time Input 
                    //Day   : 06:00 To 14:00 
                    //Break : 08:00 To 09:30

                    Search_From_Time = "05:10";
                    Search_To_Time = "07:30";
                    Break_From_Time = "07:59";
                    Break_To_Time = "09:31";
                    Break_Date = Report_Date;
                }
                else if (Report_Shift_Name == "SHIFT2")
                {
                    //Time Input 
                    //Day   : 14:00 To 22:00 
                    //Break : 19:30 To 21:30

                    Search_From_Time = "13:30";
                    Search_To_Time = "15:30";
                    Break_From_Time = "19:29";
                    Break_To_Time = "21:31";
                    Break_Date = Report_Date;
                }
                else if (Report_Shift_Name == "SHIFT3")
                {
                    //Time Input 
                    //Day   : 22:00 To 06:00 
                    //Break : 00:01 To 02:00

                    //Report_Date = Report_Date1;

                    Search_From_Time = "21:30";
                    Search_To_Time = "23:30";
                    Break_From_Time = "00:01";
                    Break_To_Time = "02:01";
                    Break_Date = Report_Date;
                }
            }

            string FromDate = Convert.ToDateTime(Report_Date).ToShortDateString();
            string ToDate = Convert.ToDateTime(Report_Date1).ToShortDateString();

            if (SessionLcode == "PRECOT - A")
            {
                SSQL = " Select B.Division[Unit],B.Wages[Category],B.DeptName,B.SubSection_Name[EmpLevel],B.MachineID,";
                SSQL = SSQL + " B.oldEmpno[OLD_EmpNo],B.FirstName[EmpName],";
            }
            else
            {
                SSQL = " Select B.Division[Unit],B.Wages[Category],B.DeptName,B.EmpLevel[EmpLevel],B.MachineID,";
                SSQL = SSQL + " B.oldEmpno[OLD_EmpNo],B.FirstName[EmpName],";
            }

            //Day IN

            SSQL = SSQL + " (Select Top (1) (Format(cast(A.TimeIN as datetime),'HH:mm tt')) from LogTime_IN A ";
            SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=A.MachineID and B.CompCode=A.CompCode and B.LocCode=A.LocCode ";
            SSQL = SSQL + " where A.Compcode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And A.MachineID=C.MachineID and ";
            SSQL = SSQL + " Convert (Datetime,TimeIN,105) >= Convert(Datetime, '" + FromDate + " " + Search_From_Time + "',105) And ";
            SSQL = SSQL + " Convert (Datetime,TimeIN,105) <= Convert(Datetime, '" + ToDate + " " + Search_To_Time + "',105)) [Day_In], ";

            //Break Out

            SSQL = SSQL + " (Select Top (1) Format(cast(A.TimeOut as datetime),'hh:mm tt') from LogTime_OUT A ";
            SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=A.MachineID and B.CompCode=A.CompCode and B.LocCode=A.LocCode ";
            SSQL = SSQL + " where A.Compcode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And A.MachineID=C.MachineID and ";
            SSQL = SSQL + " Convert (Datetime,TimeOut,105) >= Convert(Datetime, '" + Break_Date + " " + Break_From_Time + "',105) And ";
            SSQL = SSQL + " Convert (Datetime,TimeOut,105) <= Convert(Datetime, '" + Break_Date + " " + Break_To_Time + "',105)) [Break_Out], ";

            //Break IN

            SSQL = SSQL + " (Select Top (1) (Format(cast(A.TimeIN as datetime),'HH:mm tt')) from LogTime_IN A ";
            SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=A.MachineID and B.CompCode=A.CompCode and B.LocCode=A.LocCode ";
            SSQL = SSQL + " where A.Compcode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And A.MachineID=C.MachineID and ";
            SSQL = SSQL + " Convert (Datetime,TimeIN,105) >= Convert(Datetime, '" + Break_Date + " " + Break_From_Time + "',105) And ";
            SSQL = SSQL + " Convert (Datetime,TimeIN,105) <= Convert(Datetime, '" + Break_Date + " " + Break_To_Time + "',105)) [Break_IN] ";

            SSQL = SSQL + " From LogTime_IN C ";
            SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=C.MachineID and B.CompCode=C.CompCode and B.LocCode=C.LocCode ";
            SSQL = SSQL + " where C.Compcode='" + SessionCcode + "' And C.LocCode='" + SessionLcode + "' And ";
            SSQL = SSQL + " Convert (Datetime,TimeIN,105) >= Convert(Datetime, '" + FromDate + " " + Search_From_Time + "',105) And ";
            SSQL = SSQL + " Convert (Datetime,TimeIN,105) <= Convert(Datetime, '" + ToDate + " " + Search_To_Time + "',105) ";

            //SSQL = SSQL + " And B.MachineID='23000104' ";

            SSQL = SSQL + " Order by B.Division,B.Wages,B.DeptName,B.MachineID";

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

                        facilityWorksheet.Cells["A1:J1"].Merge = true;
                        facilityWorksheet.Cells["A1:J1"].Value = SessionLcode.ToUpper();
                        facilityWorksheet.Cells["A1:J1"].Style.Font.Bold = true;
                        facilityWorksheet.Cells["A1:J1"].StyleName = "Center";

                        //facilityWorksheet.Cells["A2"].Value = "Shift IN Time Report Details";
                        facilityWorksheet.Cells["A2:J2"].Merge = true;
                        facilityWorksheet.Cells["A2:J2"].Value = "Shift IN Time Report Details - " + Report_Date + " - " + Report_Shift_Name;
                        facilityWorksheet.Cells["A2:J2"].Style.Font.Bold = true;
                        facilityWorksheet.Cells["A2:J2"].StyleName = "Center";

                        facilityWorksheet.Cells["A3"].LoadFromDataTable(DT, true);

                        string Get_Finishing_Rows_No = (Convert.ToDecimal(DT.Rows.Count) + Convert.ToDecimal(5)).ToString();
                        string Get_Border_Rows_No = (Convert.ToDecimal(DT.Rows.Count) + Convert.ToDecimal(3)).ToString();

                        var modelTable = facilityWorksheet.Cells["A1:J" + Get_Border_Rows_No];

                        // Assign borders
                        modelTable.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        modelTable.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                        modelTable.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        modelTable.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                        facilityWorksheet.Cells["A" + Get_Finishing_Rows_No + ":J" + Get_Finishing_Rows_No].Merge = true;
                        facilityWorksheet.Cells["A" + Get_Finishing_Rows_No + ":J" + Get_Finishing_Rows_No].Value = "Present List Department Wise Summary Details";
                        facilityWorksheet.Cells["A" + Get_Finishing_Rows_No + ":J" + Get_Finishing_Rows_No].StyleName = "Center";

                        modelTable = facilityWorksheet.Cells["A" + Get_Finishing_Rows_No + ":J" + Get_Finishing_Rows_No];
                        // Assign borders
                        modelTable.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        modelTable.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                        modelTable.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        modelTable.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                        workSheet.Cells["A3:J3"].AutoFitColumns();

                        //facilityWorksheet.Cells["C" + (Convert.ToDecimal(Get_Finishing_Rows_No) + Convert.ToDecimal(1)).ToString() + ":C" + (Convert.ToDecimal(Get_Finishing_Rows_No) + Convert.ToDecimal(1)).ToString()].Value = "Department Name";
                        //facilityWorksheet.Cells["D" + (Convert.ToDecimal(Get_Finishing_Rows_No) + Convert.ToDecimal(1)).ToString() + ":D" + (Convert.ToDecimal(Get_Finishing_Rows_No) + Convert.ToDecimal(1)).ToString()].Value = "Total Present";

                        DataTable DT_DPT = new DataTable();

                        //SSQL = "Select DeptName as [Department Name],Count(EmpNo) as [Total Presesnt] from (";
                        //SSQL = SSQL + " Select B.DeptName,B.EmpNo,FORMAT(Min(A.TimeIN), 'hh:mm tt', 'en-US') as Intime from LogTime_IN A";
                        //SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.MachineID=B.MachineID";
                        //SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And B.CompCode='" + SessionCcode + "' And B.LocCode='" + SessionLcode + "'";
                        //SSQL = SSQL + " And B.ShiftType='" + Report_Shift_Type + "'";
                        //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Report_Date).ToString("yyyy/MM/dd") + " " + Search_From_Time + "'";
                        //SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Report_Date1).ToString("yyyy/MM/dd") + " " + Search_To_Time + "'";
                        //SSQL = SSQL + " Group by B.DeptName,B.EmpNo";
                        //SSQL = SSQL + " ) As P";
                        //SSQL = SSQL + " group by DeptName Order by DeptName Asc";


                        SSQL = " Select B.DeptName,Count(*)[Total Presesnt] From LogTime_IN C ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=C.MachineID and B.CompCode=C.CompCode and B.LocCode=C.LocCode ";
                        SSQL = SSQL + " Where C.Compcode='" + SessionCcode + "' And C.LocCode='" + SessionLcode + "' And ";
                        SSQL = SSQL + " Convert (Datetime,TimeIN,105) >= Convert(Datetime, '" + Report_Date + " " + Search_From_Time + "',105) And ";
                        SSQL = SSQL + " Convert (Datetime,TimeIN,105) <= Convert(Datetime, '" + Report_Date1 + " " + Search_To_Time + "',105) ";
                        SSQL = SSQL + " Group by B.DeptName Order by B.DeptName Asc ";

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
                            //SSQL = "Select isnull(Count(EmpNo),0) as [Total_Presesnt] from (";
                            //SSQL = SSQL + " Select B.DeptName,B.EmpNo,FORMAT(Min(A.TimeIN), 'hh:mm tt', 'en-US') as Intime from LogTime_IN A";
                            //SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.MachineID=B.MachineID";
                            //SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And B.CompCode='" + SessionCcode + "' And B.LocCode='" + SessionLcode + "'";
                            //SSQL = SSQL + " And B.ShiftType='" + Report_Shift_Type + "'";
                            //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Report_Date).ToString("yyyy/MM/dd") + " " + Search_From_Time + "'";
                            //SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Report_Date1).ToString("yyyy/MM/dd") + " " + Search_To_Time + "'";
                            //SSQL = SSQL + " Group by B.DeptName,B.EmpNo";
                            //SSQL = SSQL + " ) As P";

                            SSQL = " Select isnull(Count(B.MachineID),0)[Total_Presesnt] From LogTime_IN C ";
                            SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=C.MachineID and B.CompCode=C.CompCode and B.LocCode=C.LocCode ";
                            SSQL = SSQL + " Where C.Compcode='" + SessionCcode + "' And C.LocCode='" + SessionLcode + "' And ";
                            SSQL = SSQL + " Convert (Datetime,TimeIN,105) >= Convert(Datetime, '" + Report_Date + " " + Search_From_Time + "',105) And ";
                            SSQL = SSQL + " Convert (Datetime,TimeIN,105) <= Convert(Datetime, '" + Report_Date1 + " " + Search_To_Time + "',105) ";
                            //SSQL = SSQL + " Group by B.DeptName ";

                            DT_DPT = objdata.RptEmployeeMultipleDetails(SSQL);
                            if (DT_DPT.Rows.Count != 0)
                            {
                                string Total_Row_Count = (Convert.ToDecimal(Summary_Border_Row_Count) + Convert.ToDecimal(1)).ToString();
                                facilityWorksheet.Cells["D" + Total_Row_Count + ":D" + Total_Row_Count].Value = "Shift Total Present";
                                facilityWorksheet.Cells["E" + Total_Row_Count + ":E" + Total_Row_Count].Value = DT_DPT.Rows[0]["Total_Presesnt"];

                                var RightStyle = package.Workbook.Styles.CreateNamedStyle("Right");
                                RightStyle.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                                facilityWorksheet.Cells["D" + Total_Row_Count + ":D" + Total_Row_Count].StyleName = "Right";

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
                    //string To_Address = "deebhaghavel@scoto.in,kavinprasath.m@scoto.in";
                    string CC_Address = Report_CC_Address;
                    string BCC_Address = Report_BCC_Address;
                    string Mail_Subject = Report_Subject;

                    DateTime dateTime = DateTime.UtcNow.Date;

                    if (Mail_Subject == "")
                    {
                        Mail_Subject = "Shift Report Details " + txtFrmdate.Text.ToString();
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
                        //smtp.Host = "smtp-mail.outlook.com";    We use gmail as our smtp client
                        //smtp.Host = "smtp-mail.outlook.com";   // We use gmail as our smtp client
                        //smtp.Host = "smtp.zoho.com";
                        smtp.Host = "smtp-mail.outlook.com";
                        smtp.Port = 587;
                        smtp.EnableSsl = true;

                        smtp.UseDefaultCredentials = true;
                        smtp.Credentials = new System.Net.NetworkCredential("autoreports@precot.com", "Vsssjsss@2024");//automail@precot.com Precot@123

                        smtp.Send(Mail_Purchase);

                        Mail_Purchase.Attachments.Dispose();


                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Mail sent Successfully..');", true);
                    }
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('No Records..');", true);
            }

        }
        catch (Exception ex)
        {

        }
    }

    private void Shift_Daily_Mail_Report_Sent_Function_Call_Single_Punching(string Report_Date, string Report_Date1, string Search_From_Time, string Search_To_Time)
    {
        try
        {
            DataGrid GvExcel = new DataGrid();

            string SSQL = "";
            DataTable DT = new DataTable();

            if (SessionLcode == "PRECOT - A")
            {
                if (Report_Shift_Name == "SHIFT1")
                {
                    //Time Input 
                    //Day   : 08:00 To 16:30 
                    //Break : 11:00 To 14:00

                    Search_From_Time = "07:00";
                    Search_To_Time = "10:00";
                    //Break_From_Time = "10:59";
                    //Break_To_Time = "14:01";
                    Break_Date = Report_Date;


                }
                else if (Report_Shift_Name == "SHIFT2")
                {
                    //Time Input 
                    //Day   : 16:30 To 01:00 
                    //Break : 19:00 To 22:30

                    Search_From_Time = "16:00";
                    Search_To_Time = "18:00";
                    //Break_From_Time = "18:59";
                    //Break_To_Time = "22:31";
                    Break_Date = Report_Date;

                }
                else if (Report_Shift_Name == "SHIFT3")
                {
                    //Time Input 
                    //Day   : 01:00 To 08:00 
                    //Break : 19:00 To 22:30

                    Report_Date = Report_Date1;

                    Search_From_Time = "00:30";
                    Search_To_Time = "02:15";
                    //Break_From_Time = "02:59";
                    //Break_To_Time = "06:31";
                    Break_Date = Report_Date;
                }
            }
            else if (SessionLcode == "PRECOT - B")
            {
                if (Report_Shift_Name == "SHIFT1")
                {
                    //Time Input 
                    //Day   : 08:00 To 16:30 
                    //Break : 11:00 To 14:00

                    Search_From_Time = "07:00";
                    Search_To_Time = "10:00";
                    //Break_From_Time = "10:59";
                    //Break_To_Time = "14:01";
                    Break_Date = Report_Date;

                }
                else if (Report_Shift_Name == "SHIFT2")
                {
                    //Time Input 
                    //Day   : 16:30 To 01:00 
                    //Break : 19:00 To 22:00

                    Search_From_Time = "16:00";
                    Search_To_Time = "18:00";
                    //Break_From_Time = "18:59";
                    //Break_To_Time = "22:01";
                    Break_Date = Report_Date;
                }
                else if (Report_Shift_Name == "SHIFT3")
                {
                    //Time Input 
                    //Day   : 01:00 To 08:00 
                    //Break : 03:00 To 06:00

                    Report_Date = Report_Date1;

                    Search_From_Time = "00:30";
                    Search_To_Time = "02:15";
                    //Break_From_Time = "02:59";
                    //Break_To_Time = "06:01";
                    Break_Date = Report_Date;
                }
            }
            else if (SessionLcode == "PRECOT - C" || SessionLcode == "PRECOT - D")
            {
                if (Report_Shift_Name == "SHIFT1")
                {
                    //Time Input 
                    //Day   : 08:00 To 16:30 
                    //Break : 11:00 To 13:30

                    Search_From_Time = "07:00";
                    Search_To_Time = "10:00";
                    //Break_From_Time = "10:59";
                    //Break_To_Time = "13:01";
                    Break_Date = Report_Date;
                }
                else if (Report_Shift_Name == "SHIFT2")
                {
                    //Time Input 
                    //Day   : 16:30 To 01:00 
                    //Break : 19:00 To 21:30

                    Search_From_Time = "16:00";
                    Search_To_Time = "18:00";
                    //Break_From_Time = "18:59";
                    //Break_To_Time = "21:31";
                    Break_Date = Report_Date;
                }
                else if (Report_Shift_Name == "SHIFT3")
                {
                    //Report_Date = Report_Date1;

                    //Time Input 
                    //Day   : 01:00 To 08:00 
                    //Break : 03:00 To 05:30

                    Search_From_Time = "23:59";
                    Search_To_Time = "02:15";
                    //Break_From_Time = "02:59";
                    //Break_To_Time = "05:31";
                    Break_Date = Report_Date1;
                }
            }
            else if (SessionLcode == "PRECOT - K")
            {
                if (Report_Shift_Name == "SHIFT1")
                {
                    //Time Input 
                    //Day   : 06:00 To 14:00 
                    //Break : 08:00 To 09:30

                    Search_From_Time = "05:10";
                    Search_To_Time = "07:30";
                    //Break_From_Time = "07:59";
                    //Break_To_Time = "09:31";
                    Break_Date = Report_Date;
                }
                else if (Report_Shift_Name == "SHIFT2")
                {
                    //Time Input 
                    //Day   : 14:00 To 22:00 
                    //Break : 19:30 To 21:30

                    Search_From_Time = "13:30";
                    Search_To_Time = "15:30";
                    //Break_From_Time = "19:29";
                    //Break_To_Time = "21:31";
                    Break_Date = Report_Date;
                }
                else if (Report_Shift_Name == "SHIFT3")
                {
                    //Time Input 
                    //Day   : 22:00 To 06:00 
                    //Break : 00:01 To 02:00

                    //Report_Date = Report_Date1;

                    Search_From_Time = "21:30";
                    Search_To_Time = "23:30";
                    //Break_From_Time = "00:01";
                    //Break_To_Time = "02:01";
                    Break_Date = Report_Date;
                }
            }

            if (SessionLcode == "PRECOT - A")
            {
                SSQL = "Select B.Division as Unit,B.DeptName,B.SubSection_Name as WorkLoad,B.Wages as Category,B.EmpNo,B.oldEmpno as OLD_EmpNo,B.FirstName as EmpName,";
                SSQL = SSQL + " FORMAT(Min(A.TimeIN), 'hh:mm tt', 'en-US') as Intime from LogTime_IN A";
                SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.MachineID=B.MachineID";
                SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And B.CompCode='" + SessionCcode + "' And B.LocCode='" + SessionLcode + "'";
                //SSQL = SSQL + " And B.ShiftType='" + Report_Shift_Type + "'";
                SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Report_Date).ToString("yyyy/MM/dd") + " " + Search_From_Time + "'";
                SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Report_Date1).ToString("yyyy/MM/dd") + " " + Search_To_Time + "'";
                SSQL = SSQL + " Group by B.Division,B.DeptName,B.SubSection_Name,B.Wages,B.EmpNo,B.oldEmpno,B.FirstName";
                SSQL = SSQL + " Order by B.Division,B.DeptName,cast(B.EmpNo as decimal(18,0)) Asc";
            }
            else
            {
                SSQL = "Select B.Division as Unit,B.DeptName,B.EmpLevel as WorkLoad,B.Wages as Category,B.EmpNo,B.oldEmpno as OLD_EmpNo,B.FirstName as EmpName,";
                SSQL = SSQL + " FORMAT(Min(A.TimeIN), 'hh:mm tt', 'en-US') as Intime from LogTime_IN A";
                SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.MachineID=B.MachineID";
                SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And B.CompCode='" + SessionCcode + "' And B.LocCode='" + SessionLcode + "'";
                //SSQL = SSQL + " And B.ShiftType='" + Report_Shift_Type + "'";
                SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Report_Date).ToString("yyyy/MM/dd") + " " + Search_From_Time + "'";
                SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Report_Date1).ToString("yyyy/MM/dd") + " " + Search_To_Time + "'";
                SSQL = SSQL + " Group by B.Division,B.DeptName,B.EmpLevel,B.Wages,B.EmpNo,B.oldEmpno,B.FirstName";
                SSQL = SSQL + " Order by B.Division,B.DeptName,cast(B.EmpNo as decimal(18,0)) Asc";
            }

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
                        SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And B.CompCode='" + SessionCcode + "' And B.LocCode='" + SessionLcode + "'";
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

                    string To_Address = Report_ToAddress;//"deebhaghavel@scoto.in"
                    string CC_Address = "";//Report_CC_Address
                    string BCC_Address = "";//Report_BCC_Address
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
                        //smtp.Host = "smtp-mail.outlook.com";   // We use gmail as our smtp client
                        //smtp.Host = "smtp-mail.outlook.com";   // We use gmail as our smtp client
                        //smtp.Host = "smtp.zoho.com";
                        smtp.Host = "smtp-mail.outlook.com";
                        smtp.Port = 587;
                        smtp.EnableSsl = true;

                        smtp.UseDefaultCredentials = true;
                        smtp.Credentials = new System.Net.NetworkCredential("autoreports@precot.com", "Vsssjsss@2024");//automail@precot.com Precot@123

                        smtp.Send(Mail_Purchase);

                        Mail_Purchase.Attachments.Dispose();

                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Sent Successfully..');", true);
                    }
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('No Records..');", true);
            }
        }
        catch (Exception ex)
        {
            //txtMail_error.Text = ex.Message.ToString();
        }
    }

    private void Shift_Daily_Mail_Report_Sent_Function_Call_M_Unit_Single_Punching(string Report_Date, string Report_Date1, string Search_From_Time, string Search_To_Time)
    {
        try
        {
            DataGrid GvExcel = new DataGrid();
            string SSQL = "";
            DataTable DT = new DataTable();

            // PM - 1

            if (ddlShift.SelectedItem.Text == "SHIFT1")
            {
                //Time Input 
                //Day   : 08:00 To 16:00 
                //Break : 11:00 To 14:30

                Search_From_Time = "07:00";
                Search_To_Time = "10:30";
                //Break_From_Time = "10:59";
                //Break_To_Time = "14:30";
                Break_Date = Report_Date;

            }
            else if (ddlShift.SelectedItem.Text == "SHIFT2")
            {
                //Time Input 
                //Day   : 16:00 To 00:00 
                //Break : 19:00 To 22:30

                Search_From_Time = "15:30";
                Search_To_Time = "18:30";
                //Break_From_Time = "18:59";
                //Break_To_Time = "22:31";
                Break_Date = Report_Date;
            }
            else if (ddlShift.SelectedItem.Text == "SHIFT3")
            {
                //Time Input 
                //Day   : 00:00 To 08:00 
                //Break : 01:30 To 04:30

                Search_From_Time = "22:30";
                Search_To_Time = "02:30";
                //Break_From_Time = "01:29";
                //Break_To_Time = "04:31";
                Break_Date = Report_Date1;
            }
            else if (ddlShift.SelectedItem.Text == "SHIFT4")
            {
                //Time Input 
                //Day   : 20:00 To 04:00 
                //Break : 01:30 To 03:30

                Search_From_Time = "19:30";
                Search_To_Time = "21:30";
                //Break_From_Time = "01:29";
                //Break_To_Time = "03:31";
                Break_Date = Report_Date1;
            }


            // PM - 1
            SSQL = "Select B.Division as Unit,B.DeptName,B.EmpLevel as WorkLoad,B.Wages as Category,B.EmpNo,B.oldEmpno as OLD_EmpNo,B.FirstName as EmpName,";
            SSQL = SSQL + " FORMAT(Min(A.TimeIN), 'hh:mm tt', 'en-US') as Intime from LogTime_IN A";
            SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.MachineID=B.MachineID";
            SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And B.CompCode='" + SessionCcode + "' ";
            SSQL = SSQL + " And B.LocCode='" + SessionLcode + "' and B.Division='PM 1' and B.Wages<>'M1' ";
            //SSQL = SSQL + " And B.ShiftType='" + Report_Shift_Type + "'";
            SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Report_Date).ToString("yyyy/MM/dd") + " " + Search_From_Time + "'";
            SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Report_Date1).ToString("yyyy/MM/dd") + " " + Search_To_Time + "'";
            SSQL = SSQL + " Group by B.Division,B.DeptName,B.EmpLevel,B.Wages,B.EmpNo,B.oldEmpno,B.FirstName";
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
                        facilityWorksheet.Cells["A2:H2"].Value = "Shift IN Time Report Details (PM_1) - " + Report_Date + " - " + Report_Shift_Name;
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
                        SSQL = SSQL + " And B.LocCode='" + SessionLcode + "' and B.Division='PM 1' and B.Wages<>'M1' ";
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
                            SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And B.CompCode='" + SessionCcode + "' ";
                            SSQL = SSQL + " And B.LocCode='" + SessionLcode + "' and B.Division='PM 1' and B.Wages<>'M1' ";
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
                    Attachment attachment = new Attachment(outputStream, Report_Shift_Name + "_Report_On_PM_1_" + File_Report_Date + ".xlsx", "application/vnd.ms-excel");

                    string To_Address = Report_ToAddress;
                    string CC_Address = Report_CC_Address;
                    string BCC_Address = Report_BCC_Address;
                    string Mail_Subject = Report_Subject;
                    DateTime dateTime = DateTime.UtcNow.Date;

                    if (Mail_Subject == "")
                    {
                        Mail_Subject = "Shift Report Details (PM_1) " + dateTime.ToString("dd/MM/yyyy");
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
                        //smtp.Host = "smtp-mail.outlook.com";   // We use gmail as our smtp client
                        //smtp.Host = "smtp-mail.outlook.com";   // We use gmail as our smtp client
                        //smtp.Host = "smtp.zoho.com";
                        smtp.Host = "smtp-mail.outlook.com";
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


            //*************************************************************************************************************************************************
            //*************************************************************************************************************************************************

            //PM - 2


            SSQL = "Select B.Division as Unit,B.DeptName,B.EmpLevel as WorkLoad,B.Wages as Category,B.EmpNo,B.oldEmpno as OLD_EmpNo,B.FirstName as EmpName,";
            SSQL = SSQL + " FORMAT(Min(A.TimeIN), 'hh:mm tt', 'en-US') as Intime from LogTime_IN A";
            SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.MachineID=B.MachineID";
            SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And B.CompCode='" + SessionCcode + "' ";
            SSQL = SSQL + " And B.LocCode='" + SessionLcode + "' and B.Division='PM 2' and B.Wages<>'M1' ";
            //SSQL = SSQL + " And B.ShiftType='" + Report_Shift_Type + "'";
            SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Report_Date).ToString("yyyy/MM/dd") + " " + Search_From_Time + "'";
            SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Report_Date1).ToString("yyyy/MM/dd") + " " + Search_To_Time + "'";
            SSQL = SSQL + " Group by B.Division,B.DeptName,B.EmpLevel,B.Wages,B.EmpNo,B.oldEmpno,B.FirstName";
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
                        facilityWorksheet.Cells["A2:H2"].Value = "Shift IN Time Report Details (PM_2) - " + Report_Date + " - " + Report_Shift_Name;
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
                        SSQL = SSQL + " And B.LocCode='" + SessionLcode + "' and B.Division='PM 2' and B.Wages<>'M1' ";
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
                            SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And B.CompCode='" + SessionCcode + "' ";
                            SSQL = SSQL + " And B.LocCode='" + SessionLcode + "' and B.Division='PM 2' and B.Wages<>'M1' ";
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
                    Attachment attachment = new Attachment(outputStream, Report_Shift_Name + "_Report_On_PM_2_" + File_Report_Date + ".xlsx", "application/vnd.ms-excel");

                    string To_Address = Report_ToAddress;
                    string CC_Address = Report_CC_Address;
                    string BCC_Address = Report_BCC_Address;
                    string Mail_Subject = Report_Subject;
                    DateTime dateTime = DateTime.UtcNow.Date;

                    if (Mail_Subject == "")
                    {
                        Mail_Subject = "Shift Report Details (PM_2) " + dateTime.ToString("dd/MM/yyyy");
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
                        //smtp.Host = "smtp-mail.outlook.com";   // We use gmail as our smtp client
                        //smtp.Host = "smtp-mail.outlook.com";   // We use gmail as our smtp client
                        //smtp.Host = "smtp.zoho.com";
                        smtp.Host = "smtp-mail.outlook.com";
                        smtp.Port = 587;
                        smtp.EnableSsl = true;

                        smtp.UseDefaultCredentials = true;
                        smtp.Credentials = new System.Net.NetworkCredential("autoreports@precot.com", "Vsssjsss@2024");//automail@precot.com Precot@123

                        smtp.Send(Mail_Purchase);

                        Mail_Purchase.Attachments.Dispose();

                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Sent Successfully..');", true);
                    }
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('No Records..');", true);
            }
        }


        catch (Exception ex)
        {
            //txtMail_error.Text = ex.Message.ToString();
        }
    }


    protected void ChkExtrahrs_CheckedChanged(object sender, EventArgs e)
    {
        try
        {

            if (ChkExtrahrs.Checked == true)
            {
                chkOT_Report.Checked = false;
                chkBetween_Date_Summary.Checked = false;
                ChkShiftRpt.Checked = false;
            }

        }

        catch (Exception ex)
        {

        }
    }

    protected void chkOT_Report_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            if (chkOT_Report.Checked == true)
            {
                chkBetween_Date_Summary.Checked = false;
                ChkExtrahrs.Checked = false;
                ChkShiftRpt.Checked = false;
            }

        }
        catch (Exception ex)
        {

        }
    }

    protected void ChkShiftRpt_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            if (ChkShiftRpt.Checked == true)
            {
                chkOT_Report.Checked = false;
                chkBetween_Date_Summary.Checked = false;
                ChkExtrahrs.Checked = false;
            }

        }
        catch (Exception ex)
        {

        }
    }

    protected void btnSapConf_Click_OLD_29_09_2025(object sender, EventArgs e)
    {
        try
        {
            bool ErrFlag = false;

            if (ddlWagesType.SelectedIndex == 0)
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select the Employee Type...');", true);
            }
            if (txtFrmdate.Text == "")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select the From Date...');", true);
            }
            if (txtTodate.Text == "")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select the To Date...');", true);
            }

            if (!ErrFlag)
            {
                string SSQL = "";
                DataTable DT_CH = new DataTable();

                SSQL = "Select * from Sap_Payroll_Attn_Upload_Status where Ccode='" + SessionCcode + "' And LCode='" + SessionLcode + "'";
                SSQL = SSQL + " And Convert(Date,FromDate,103)= Convert(Date,'" + txtFrmdate.Text + "',103)";
                SSQL = SSQL + " And Convert(Date,ToDate,103)= Convert(Date,'" + txtTodate.Text + "',103) And ComfStatus='1'";
                SSQL = SSQL + " And EmpType='" + ddlWagesType.SelectedItem.Text + "'";

                DT_CH = objdata.RptEmployeeMultipleDetails(SSQL);
                if (DT_CH.Rows.Count != 0)
                {
                    ErrFlag = true;
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('This Category Already Confromed...');", true);
                }
                if (!ErrFlag)
                {
                    string From_Date_Str = "";
                    string Category_Name = "";
                    string Unit_Short_Name = "";
                    string Comp_Code_Str = SessionCcode;
                    string Loc_Code_Str = SessionLcode;
                    string Update_From_Date = txtFrmdate.Text.ToString().Replace('/', '_');
                    string Update_To_Date = txtTodate.Text.ToString().Replace('/', '_');


                    SSQL = "Select * from LocationMst where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
                    DT_CH = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_CH.Rows.Count != 0)
                    {
                        Unit_Short_Name = DT_CH.Rows[0]["Loc_Short"].ToString();
                        From_Date_Str = txtFrmdate.Text.Replace('/', '.').ToString();
                        Category_Name = ddlWagesType.SelectedItem.Text;

                        SSQL = "Select Distinct Unit,FromDate,Catergory from Sap_Payroll_Attn_Upload where Unit='" + Unit_Short_Name + "'";
                        SSQL = SSQL + " And FromDate='" + From_Date_Str + "' and Catergory='" + Category_Name + "'";
                        DT_CH = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (DT_CH.Rows.Count != 0)
                        {
                            Unit_Short_Name = DT_CH.Rows[0]["Unit"].ToString();
                            From_Date_Str = DT_CH.Rows[0]["FromDate"].ToString();
                            Category_Name = DT_CH.Rows[0]["Catergory"].ToString();

                            string API_Link_Str = "";
                            SSQL = "Select * from Sap_Upload_API_Link";
                            DT_CH = objdata.RptEmployeeMultipleDetails(SSQL);
                            API_Link_Str = DT_CH.Rows[0]["Labour_Link"].ToString();


                            ResponseHelper.Redirect(API_Link_Str + "?Unit_Short_Name=" + Unit_Short_Name + "&From_Date_Str=" + From_Date_Str + "&Category_Name=" + Category_Name + "&Comp_Code_Str=" + Comp_Code_Str + "&Loc_Code_Str=" + Loc_Code_Str + "&Update_From_Date=" + Update_From_Date + "&Update_To_Date=" + Update_To_Date, "_blank", "");

                            //SSQL = " Update Sap_Payroll_Attn_Upload_Status Set ComfStatus='1' where Ccode='" + SessionCcode + "'";
                            //SSQL = SSQL + " And LCode='" + SessionLcode + "' and And Convert(Date,FromDate,103)= Convert(Date,'" + txtFrmdate.Text + "',103)";
                            //SSQL = SSQL + " And Convert(Date,ToDate,103)= Convert(Date,'" + txtTodate.Text + "',103)";

                            //objdata.RptEmployeeMultipleDetails(SSQL);
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('First You have to Download the Sap Upload Format And Check it After that Conform...');", true);
                        }

                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Location Short Name Not Found...');", true);
                    }
                }
            }


        }
        catch (Exception ex)
        {

        }
    }

    protected void btnSapConf_Click(object sender, EventArgs e)
    {
        try
        {
            bool ErrFlag = false;
            if (RptLabel.Text == "PAYROLL ATTENDANCE STAFF")
            {
                if (txtFrmdate.Text == "")
                {
                    ErrFlag = true;
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select the From Date...');", true);
                }
                if (txtTodate.Text == "")
                {
                    ErrFlag = true;
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select the To Date...');", true);
                }

                if (!ErrFlag)
                {
                    string SSQL = "";
                    DataTable DT_CH = new DataTable();

                    SSQL = "Select * from Sap_Payroll_Attn_Upload_Status where Ccode='" + SessionCcode + "' And LCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And Convert(Date,FromDate,103)= Convert(Date,'" + txtFrmdate.Text + "',103)";
                    SSQL = SSQL + " And Convert(Date,ToDate,103)= Convert(Date,'" + txtTodate.Text + "',103) And ComfStatus='1'";
                    SSQL = SSQL + " And EmpType in (Select Distinct Wages from employee_mst where CompCode='" + SessionCcode + "'";
                    SSQL = SSQL + " And LocCode='" + SessionLcode + "' And CatName != 'Worker')";

                    DT_CH = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_CH.Rows.Count != 0)
                    {
                        ErrFlag = true;
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('STAFF Salary Process Already Conformed...');", true);
                    }
                    if (!ErrFlag)
                    {
                        string From_Date_Str = "";
                        string Category_Name = "";
                        string Unit_Short_Name = "";
                        string Comp_Code_Str = SessionCcode;
                        string Loc_Code_Str = SessionLcode;
                        string Update_From_Date = txtFrmdate.Text.ToString().Replace('/', '_');
                        string Update_To_Date = txtTodate.Text.ToString().Replace('/', '_');


                        SSQL = "Select * from LocationMst where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
                        DT_CH = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (DT_CH.Rows.Count != 0)
                        {
                            Unit_Short_Name = DT_CH.Rows[0]["Loc_Short"].ToString();
                            From_Date_Str = txtFrmdate.Text.Replace('/', '.').ToString();


                            SSQL = "Select * from Sap_Payroll_Attn_Upload_Status where Ccode='" + SessionCcode + "' And LCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And Convert(Date,FromDate,103)= Convert(Date,'" + txtFrmdate.Text + "',103)";
                            SSQL = SSQL + " And Convert(Date,ToDate,103)= Convert(Date,'" + txtTodate.Text + "',103) And ComfStatus='0'";
                            SSQL = SSQL + " And EmpType in (Select Distinct Wages from employee_mst where CompCode='" + SessionCcode + "'";
                            SSQL = SSQL + " And LocCode='" + SessionLcode + "' And CatName != 'Worker')";
                            DT_CH = objdata.RptEmployeeMultipleDetails(SSQL);
                            if (DT_CH.Rows.Count != 0)
                            {
                                Category_Name = DT_CH.Rows[0]["EmpType"].ToString();
                                string API_Link_Str = "";
                                SSQL = "Select * from Sap_Upload_API_Link";
                                DT_CH = objdata.RptEmployeeMultipleDetails(SSQL);
                                API_Link_Str = DT_CH.Rows[0]["Staff_Link"].ToString();


                                ResponseHelper.Redirect(API_Link_Str + "?Unit_Short_Name=" + Unit_Short_Name + "&From_Date_Str=" + From_Date_Str + "&Category_Name=" + Category_Name + "&Comp_Code_Str=" + Comp_Code_Str + "&Loc_Code_Str=" + Loc_Code_Str + "&Update_From_Date=" + Update_From_Date + "&Update_To_Date=" + Update_To_Date, "_blank", "");

                                //SSQL = " Update Sap_Payroll_Attn_Upload_Status Set ComfStatus='1' where Ccode='" + SessionCcode + "'";
                                //SSQL = SSQL + " And LCode='" + SessionLcode + "' and And Convert(Date,FromDate,103)= Convert(Date,'" + txtFrmdate.Text + "',103)";
                                //SSQL = SSQL + " And Convert(Date,ToDate,103)= Convert(Date,'" + txtTodate.Text + "',103)";

                                //objdata.RptEmployeeMultipleDetails(SSQL);
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('First You have to Download the Sap Upload Format And Check it After that Conform...');", true);
                            }

                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Location Short Name Not Found...');", true);
                        }
                    }
                }
            }
            else
            {
                if (ddlWagesType.SelectedIndex == 0)
                {
                    ErrFlag = true;
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select the Employee Type...');", true);
                }
                if (txtFrmdate.Text == "")
                {
                    ErrFlag = true;
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select the From Date...');", true);
                }
                if (txtTodate.Text == "")
                {
                    ErrFlag = true;
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select the To Date...');", true);
                }

                if (!ErrFlag)
                {
                    string SSQL = "";
                    DataTable DT_CH = new DataTable();

                    SSQL = "Select * from Sap_Payroll_Attn_Upload_Status where Ccode='" + SessionCcode + "' And LCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And Convert(Date,FromDate,103)= Convert(Date,'" + txtFrmdate.Text + "',103)";
                    SSQL = SSQL + " And Convert(Date,ToDate,103)= Convert(Date,'" + txtTodate.Text + "',103) And ComfStatus='1'";
                    SSQL = SSQL + " And EmpType='" + ddlWagesType.SelectedItem.Text + "'";

                    DT_CH = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_CH.Rows.Count != 0)
                    {
                        ErrFlag = true;
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('This Category Already Conformed...');", true);
                    }
                    if (!ErrFlag)
                    {
                        string From_Date_Str = "";
                        string Category_Name = "";
                        string Unit_Short_Name = "";
                        string Comp_Code_Str = SessionCcode;
                        string Loc_Code_Str = SessionLcode;
                        string Update_From_Date = txtFrmdate.Text.ToString().Replace('/', '_');
                        string Update_To_Date = txtTodate.Text.ToString().Replace('/', '_');


                        SSQL = "Select * from LocationMst where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
                        DT_CH = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (DT_CH.Rows.Count != 0)
                        {
                            Unit_Short_Name = DT_CH.Rows[0]["Loc_Short"].ToString();
                            From_Date_Str = txtFrmdate.Text.Replace('/', '.').ToString();
                            Category_Name = ddlWagesType.SelectedItem.Text;

                            SSQL = "Select Distinct Unit,FromDate,Catergory from Sap_Payroll_Attn_Upload where Unit='" + Unit_Short_Name + "'";
                            SSQL = SSQL + " And FromDate='" + From_Date_Str + "' and Catergory='" + Category_Name + "'";
                            DT_CH = objdata.RptEmployeeMultipleDetails(SSQL);
                            if (DT_CH.Rows.Count != 0)
                            {
                                Unit_Short_Name = DT_CH.Rows[0]["Unit"].ToString();
                                From_Date_Str = DT_CH.Rows[0]["FromDate"].ToString();
                                Category_Name = DT_CH.Rows[0]["Catergory"].ToString();

                                string API_Link_Str = "";
                                SSQL = "Select * from Sap_Upload_API_Link";
                                DT_CH = objdata.RptEmployeeMultipleDetails(SSQL);
                                API_Link_Str = DT_CH.Rows[0]["Labour_Link"].ToString();


                                ResponseHelper.Redirect(API_Link_Str + "?Unit_Short_Name=" + Unit_Short_Name + "&From_Date_Str=" + From_Date_Str + "&Category_Name=" + Category_Name + "&Comp_Code_Str=" + Comp_Code_Str + "&Loc_Code_Str=" + Loc_Code_Str + "&Update_From_Date=" + Update_From_Date + "&Update_To_Date=" + Update_To_Date, "_blank", "");

                                //SSQL = " Update Sap_Payroll_Attn_Upload_Status Set ComfStatus='1' where Ccode='" + SessionCcode + "'";
                                //SSQL = SSQL + " And LCode='" + SessionLcode + "' and And Convert(Date,FromDate,103)= Convert(Date,'" + txtFrmdate.Text + "',103)";
                                //SSQL = SSQL + " And Convert(Date,ToDate,103)= Convert(Date,'" + txtTodate.Text + "',103)";

                                //objdata.RptEmployeeMultipleDetails(SSQL);
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('First You have to Download the Sap Upload Format And Check it After that Conform...');", true);
                            }

                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Location Short Name Not Found...');", true);
                        }
                    }
                }
            }


        }
        catch (Exception ex)
        {

        }
    }

    protected void ddlEmpType_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            DropDown_WagesType();
        }
        catch (Exception ex)
        {

        }
    }
}
