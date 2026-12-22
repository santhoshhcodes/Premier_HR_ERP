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
using Payroll;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Security.Cryptography;
using System.Drawing;

public partial class ManualAttendancewithApproval : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();
    TransactionNoGenerate CommonClass_Function = new TransactionNoGenerate();
    String constr = ConfigurationManager.AppSettings["ConnectionString"];
    string SessionCcode;
    string SessionLcode;
    string SessionUserID;
    string SessionUserName;
    string SessionRights;
    string SSQL = "";
    bool isPresent = false;
    string Automatic_Status_Str = "";
    long Random_No_Get;
    string SessionUserType;

    bool ErrFlag = false;
    DataTable DT = new DataTable();
    DataTable LL = new DataTable();
    DataTable OD = new DataTable();
    string[] Time_IN_Count_Check;
    string[] Time_OUT_Count_Check;
    string MachineID;
    string In_Machine_IP = "";
    string Out_Machine_IP = "";
    DateTime ShiftDate = new DateTime();
    DataTable DT_Shift = new DataTable();
    DataTable DT_Date = new DataTable();
    DataTable dt_Check = new DataTable();


    System.Web.UI.WebControls.DataGrid grid =
                             new System.Web.UI.WebControls.DataGrid();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            Response.Redirect("../Default.aspx");
            Response.Write("Your session expired");
        }
        SessionCcode = Session["Ccode"].ToString();
        SessionLcode = Session["Lcode"].ToString();
        SessionUserName = Session["Usernmdisplay"].ToString();
        SessionUserID = Session["UserId"].ToString();
        //SessionRights = Session["Rights"].ToString();
        SessionUserType = Session["Isadmin"].ToString();


        if (!IsPostBack)
        {
            Page.Title = "HR Module :: Manual Attendance";
            //HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Link_Admin_Master"));
            //li.Attributes.Add("class", "droplink active open");
            Initial_Data_Referesh();
            Initial_Data_Summary_Referesh();

            Load_Data_LeaveType();
            Load_Shift();
            Load_Data_EmpDet();

            Fin_Year_Add();
            Load_Data_FromTime();
            Load_Data_ToTime();

            ddlYear.SelectedValue = DateTime.Now.ToString("yyyy");
            ddlMonth.SelectedValue = DateTime.Now.ToString("MM");

            Load_Data_Month();
            Load_TwoDates();

            //string ktr;
            //for (int k = 0; k < 24; k++)
            //{
            //    if (k < 10)
            //    {
            //        ktr = "0" + k.ToString();
            //    }
            //    else
            //    {
            //        ktr = k.ToString();
            //    }
            //    //ddlTimeIN.Items.Add(new ListItem(ktr + ":" + "00"));
            //}

            SSQL = "Select Cast(Day_Count as int) As Days from Settings_Date_Lock where Form_Name='Manual Attendance' And ";
            SSQL = SSQL + " Ccode ='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT.Rows.Count > 0)
            {
                hfDateInterval.Value = DT.Rows[0]["Days"].ToString();
            }

            SSQL = " Select Format(DATEADD(DAY," + hfDateInterval.Value + ",GETDATE()),'dd/MM/yyyy')[FromDate], Format(GetDate(),'dd/MM/yyyy')[ToDate] ";

            DT_Date = objdata.RptEmployeeMultipleDetails(SSQL);

            hfLockFromDate.Value = DT_Date.Rows[0]["FromDate"].ToString();
            hfLockToDate.Value = DT_Date.Rows[0]["ToDate"].ToString();

        }

        Load_old_Data();
        Load_old_Data_Summary();
    }

    public void Load_Data_Month()
    {
        try
        {
            DataTable DT = new DataTable();

            SSQL = "Select Cast(Day_Count as int) As Dayss from Settings_Date_Lock where Form_Name='Manual Attendance'";
            DT = objdata.RptEmployeeMultipleDetails(SSQL);
            if (DT.Rows.Count > 0)
            {
                hfDateInterval.Value = DT.Rows[0]["Dayss"].ToString();
            }

            DataTable DT_Month = new DataTable();

            //if (SessionUserType == "HR User")
            //{
            //    SSQL = "Select ID[MonthID],Months[MonthName] From MonthDetails Where Cast(ID as int) >= (Select month(DATEADD(day," + hfDateInterval.Value + ", GetDate())))";
            //}
            //else
            //{
            SSQL = "Select ID[MonthID],Months[MonthName] From MonthDetails";
            //}

            DT_Month = objdata.RptEmployeeMultipleDetails(SSQL);

            ddlMonth.DataSource = DT_Month;

            ddlMonth.DataTextField = "MonthName";
            ddlMonth.DataValueField = "MonthID";
            ddlMonth.DataBind();
        }
        catch (Exception ex)
        {

        }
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
    protected void ddlMonth_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            Load_TwoDates();
            LogDays();

        }
        catch (Exception ex)
        {

        }
    }

    public void Load_TwoDates()
    {
        if (ddlMonth.SelectedValue != "-Select-")
        {
            //if (ddlYear.SelectedValue != "-select-")
            //{
            decimal Month_Total_days = 0;
            string Month_Last = "";
            string Year_Last = "0";
            string Temp_Years = "";
            string[] Years;
            string FromDate = "";
            string ToDate = "";

            Temp_Years = ddlYear.SelectedValue;
            // Years = Temp_Years.Split('-');
            if ((ddlMonth.SelectedValue == "01") || (ddlMonth.SelectedValue == "03") || (ddlMonth.SelectedValue == "05") || (ddlMonth.SelectedValue == "07") || (ddlMonth.SelectedValue == "08") || (ddlMonth.SelectedValue == "10") || (ddlMonth.SelectedValue == "12"))
            {
                Month_Total_days = 31;
            }
            else if ((ddlMonth.SelectedValue == "04") || (ddlMonth.SelectedValue == "06") || (ddlMonth.SelectedValue == "09") || (ddlMonth.SelectedValue == "11"))
            {
                Month_Total_days = 30;
            }

            else if (ddlMonth.SelectedValue == "02")
            {
                int yrs = (Convert.ToInt32(Temp_Years));
                if ((yrs % 4) == 0)
                {
                    Month_Total_days = 29;
                }
                else
                {
                    Month_Total_days = 28;
                }
            }
            switch (ddlMonth.SelectedItem.Text)
            {
                case "January":
                    Month_Last = "01";
                    break;
                case "February":
                    Month_Last = "02";
                    break;
                case "March":
                    Month_Last = "03";
                    break;
                case "April":
                    Month_Last = "04";
                    break;
                case "May":
                    Month_Last = "05";
                    break;
                case "June":
                    Month_Last = "06";
                    break;
                case "July":
                    Month_Last = "07";
                    break;
                case "August":
                    Month_Last = "08";
                    break;
                case "September":
                    Month_Last = "09";
                    break;
                case "October":
                    Month_Last = "10";
                    break;
                case "November":
                    Month_Last = "11";
                    break;
                case "December":
                    Month_Last = "12";
                    break;
                default:
                    break;
            }

            if ((ddlMonth.SelectedValue == "January") || (ddlMonth.SelectedValue == "February") || (ddlMonth.SelectedValue == "March"))
            {
                Year_Last = Temp_Years;
            }
            else
            {
                Year_Last = Temp_Years;
            }
            FromDate = "01" + "/" + Month_Last + "/" + Year_Last;
            ToDate = Month_Total_days + "/" + Month_Last + "/" + Year_Last;

            hfLockFromDate.Value = FromDate.ToString();
            hfLockToDate.Value = ToDate.ToString();

            //}
            //else
            //{
            //    Hffromdate.Value = "";
            //    HfTodate.Value = "";
            //}

        }
    }
    private void Initial_Data_Referesh()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add(new DataColumn("ShiftDays", typeof(string)));
        dt.Columns.Add(new DataColumn("1", typeof(string)));
        dt.Columns.Add(new DataColumn("2", typeof(string)));
        dt.Columns.Add(new DataColumn("3", typeof(string)));
        dt.Columns.Add(new DataColumn("4", typeof(string)));
        dt.Columns.Add(new DataColumn("5", typeof(string)));
        dt.Columns.Add(new DataColumn("6", typeof(string)));
        dt.Columns.Add(new DataColumn("7", typeof(string)));
        dt.Columns.Add(new DataColumn("8", typeof(string)));
        dt.Columns.Add(new DataColumn("9", typeof(string)));
        dt.Columns.Add(new DataColumn("10", typeof(string)));
        dt.Columns.Add(new DataColumn("11", typeof(string)));
        dt.Columns.Add(new DataColumn("12", typeof(string)));
        dt.Columns.Add(new DataColumn("13", typeof(string)));
        dt.Columns.Add(new DataColumn("14", typeof(string)));
        dt.Columns.Add(new DataColumn("15", typeof(string)));
        dt.Columns.Add(new DataColumn("16", typeof(string)));
        dt.Columns.Add(new DataColumn("17", typeof(string)));
        dt.Columns.Add(new DataColumn("18", typeof(string)));
        dt.Columns.Add(new DataColumn("19", typeof(string)));
        dt.Columns.Add(new DataColumn("20", typeof(string)));
        dt.Columns.Add(new DataColumn("21", typeof(string)));
        dt.Columns.Add(new DataColumn("22", typeof(string)));
        dt.Columns.Add(new DataColumn("23", typeof(string)));
        dt.Columns.Add(new DataColumn("24", typeof(string)));
        dt.Columns.Add(new DataColumn("25", typeof(string)));
        dt.Columns.Add(new DataColumn("26", typeof(string)));
        dt.Columns.Add(new DataColumn("27", typeof(string)));
        dt.Columns.Add(new DataColumn("28", typeof(string)));
        dt.Columns.Add(new DataColumn("29", typeof(string)));
        dt.Columns.Add(new DataColumn("30", typeof(string)));
        dt.Columns.Add(new DataColumn("31", typeof(string)));

        rptDays.DataSource = dt;
        rptDays.DataBind();
        ViewState["Days"] = rptDays.DataSource;
    }

    private void Initial_Data_Summary_Referesh()
    {
        DataTable dt = new DataTable();

        dt.Columns.Add(new DataColumn("P", typeof(string)));
        dt.Columns.Add(new DataColumn("HD_RD", typeof(string)));
        dt.Columns.Add(new DataColumn("WP", typeof(string)));
        dt.Columns.Add(new DataColumn("FS", typeof(string)));
        dt.Columns.Add(new DataColumn("SS", typeof(string)));
        dt.Columns.Add(new DataColumn("TS", typeof(string)));
        dt.Columns.Add(new DataColumn("OD", typeof(string)));
        dt.Columns.Add(new DataColumn("CO", typeof(string)));
        dt.Columns.Add(new DataColumn("CL", typeof(string)));
        dt.Columns.Add(new DataColumn("EL", typeof(string)));
        dt.Columns.Add(new DataColumn("ESL", typeof(string)));
        dt.Columns.Add(new DataColumn("SL", typeof(string)));
        dt.Columns.Add(new DataColumn("LOP", typeof(string)));
        dt.Columns.Add(new DataColumn("PL", typeof(string)));
        dt.Columns.Add(new DataColumn("LTA", typeof(string)));
        dt.Columns.Add(new DataColumn("ALW", typeof(string)));
        dt.Columns.Add(new DataColumn("LOD", typeof(string)));
        dt.Columns.Add(new DataColumn("NW", typeof(string)));
        dt.Columns.Add(new DataColumn("A", typeof(string)));
        dt.Columns.Add(new DataColumn("H", typeof(string)));
        dt.Columns.Add(new DataColumn("WO", typeof(string)));
        dt.Columns.Add(new DataColumn("PM", typeof(string)));
        dt.Columns.Add(new DataColumn("HP", typeof(string)));
        dt.Columns.Add(new DataColumn("WOH", typeof(string)));
        dt.Columns.Add(new DataColumn("OTH", typeof(string)));
        dt.Columns.Add(new DataColumn("WH", typeof(string)));
        dt.Columns.Add(new DataColumn("SU", typeof(string)));

        RptSummary.DataSource = dt;
        RptSummary.DataBind();
        ViewState["Summary"] = RptSummary.DataSource;
    }

    private void Load_old_Data()
    {
        DataTable dt = new DataTable();
        dt = (DataTable)ViewState["Days"];
        rptDays.DataSource = dt;
        rptDays.DataBind();
    }

    private void Load_old_Data_Summary()
    {
        DataTable dt = new DataTable();
        dt = (DataTable)ViewState["Summary"];
        RptSummary.DataSource = dt;
        RptSummary.DataBind();
    }


    private void Load_Shift()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        ddlShiftType.Items.Clear();
        query = "Select *from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        ddlShiftType.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["ShiftDesc"] = "-Select-";
        dr["ShiftDesc"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        ddlShiftType.DataTextField = "ShiftDesc";
        ddlShiftType.DataValueField = "ShiftDesc";
        ddlShiftType.DataBind();
    }

    protected void txtToTime_TextChanged(object sender, EventArgs e)
    {
        try
        {
            if (txtFromTime.Text.ToString() != "" && txtToTime.Text.ToString() != "")
            {
                DataTable DT_AddDays = new DataTable();

                //StartIN_Days,StartOUT_Days Discuse With Saba

                SSQL = " Select StartIN_Days,StartOUT_Days From Shift_Mst Where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " And ShiftDesc='" + ddlShiftType.SelectedItem.Text + "'";

                DT_AddDays = objdata.RptEmployeeMultipleDetails(SSQL);

                TimeSpan ts = new TimeSpan();

                if (DT_AddDays.Rows.Count > 0)
                {
                    string FromDate = Convert.ToDateTime(txtShiftDate.Text).AddDays(Convert.ToInt32(DT_AddDays.Rows[0]["StartIN_Days"].ToString())).ToString("yyyy/MM/dd");
                    string ToDate = Convert.ToDateTime(txtToDate.Text).AddDays(Convert.ToInt32(DT_AddDays.Rows[0]["StartOUT_Days"].ToString())).ToString("yyyy/MM/dd");

                    //txtShiftDate.Text= Convert.ToDateTime(txtShiftDate.Text).AddDays(Convert.ToInt32(DT_AddDays.Rows[0]["StartIN_Days"].ToString())).ToString("dd/MM/yyyy");
                    //txtToDate.Text = Convert.ToDateTime(txtShiftDate.Text).AddDays(Convert.ToInt32(DT_AddDays.Rows[0]["StartOUT_Days"].ToString())).ToString("dd/MM/yyyy");

                    //FromDate = FromDate.ToString("dd/MM/yyyy");
                    //ToDate = ToDate.ToString("dd/MM/yyyy");

                    string FromDateTime = (FromDate + " " + txtFromTime.Text).ToString();
                    string ToDateTime = (ToDate + " " + txtToTime.Text).ToString();

                    DateTime DT_FromdateTime = Convert.ToDateTime(FromDateTime);
                    DateTime DT_TodateTime = Convert.ToDateTime(ToDateTime);

                    ts = DT_TodateTime.Subtract(DT_FromdateTime);
                }
                else
                {
                    string FromDate = Convert.ToDateTime(txtShiftDate.Text).ToString("yyyy/MM/dd");
                    string ToDate = Convert.ToDateTime(txtToDate.Text).ToString("yyyy/MM/dd");

                    //FromDate = FromDate.ToString("dd/MM/yyyy");
                    //ToDate = ToDate.ToString("dd/MM/yyyy");

                    string FromDateTime = (FromDate + " " + txtFromTime.Text).ToString();
                    string ToDateTime = (ToDate + " " + txtToTime.Text).ToString();

                    DateTime DT_FromdateTime = Convert.ToDateTime(FromDateTime);
                    DateTime DT_TodateTime = Convert.ToDateTime(ToDateTime);

                    ts = DT_TodateTime.Subtract(DT_FromdateTime);
                }

                string InTimeDiff = ts.Hours.ToString("00") + ":" + ts.Minutes.ToString("00");
                string[] Hrs_Spilit1 = InTimeDiff.Split(':');
                string Hrs_Str1 = Hrs_Spilit1[0].ToString();
                string Minutes_Str1 = Hrs_Spilit1[1].ToString();
                string Minus_Add1 = "0";
                string Final_Hours1 = "0";

                if (Convert.ToDouble(Minutes_Str1) >= 11 && Convert.ToDouble(Minutes_Str1) <= 20)
                {
                    Minus_Add1 = "0.25";
                }

                if (Convert.ToDouble(Minutes_Str1) >= 21 && Convert.ToDouble(Minutes_Str1) <= 40)
                {
                    Minus_Add1 = "0.50";
                }
                if (Convert.ToDouble(Minutes_Str1) >= 41 && Convert.ToDouble(Minutes_Str1) <= 59)
                {
                    Minus_Add1 = "1";
                }
                Final_Hours1 = (Convert.ToDecimal(Hrs_Str1) + Convert.ToDecimal(Minus_Add1)).ToString();

                if (Convert.ToDouble(Final_Hours1) <= 10)
                {
                    txtTotHr.Text = Final_Hours1;
                }
                else
                {
                    txtTotHr.Text = Final_Hours1;
                }

                if (Convert.ToDecimal(txtTotHr.Text) <= 0)
                {
                    txtToTime.Text = "0:00";
                    txtTotHr.Text = "0.00";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Invalid To Time...!');", true);
                }
            }
        }
        catch (Exception ex)
        {
            txtToTime.Text = "0:00";
            txtTotHr.Text = "0.00";
            //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('Invalid Input')", true);
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Invalid Input...!');", true);
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;
        DataTable DT = new DataTable();

        RRights_Check = CommonClass_Function.AddRights_Check(SessionCcode, SessionLcode, SessionUserID, "7", "3", "Manual Attendance");

        if (RRights_Check == false)
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to save...');", true);
        }


        SSQL = "Select Cast(Day_Count as int) As Days from Settings_Date_Lock where Form_Name='Manual Attendance' And  ";
        SSQL = SSQL + " Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";

        DT = objdata.RptEmployeeMultipleDetails(SSQL);

        if (DT.Rows.Count > 0)
        {
            hfDateInterval.Value = DT.Rows[0]["Days"].ToString();
        }

        //DataTable DT_Month = new DataTable();
        //SSQL = "Select ID[MonthID],Months[MonthName] From MonthDetails Where Cast(ID as int) >= (Select month(DATEADD(day," + hfDateInterval.Value + ", GETDATE())))";
        //SSQL += " And MONTH(Convert(Date,'" + txtShiftDate.Text + "',103))<(Select month(DATEADD(day," + hfDateInterval.Value + ", GETDATE())))";

        //DT_Month = objdata.RptEmployeeMultipleDetails(SSQL);

        //if (DT_Month.Rows.Count > 0)
        //{
        //    EErrFlag = true;
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Not Able To Edit On This Date...');", true);
        //}

        int validDate = Convert.ToInt32(hfDateInterval.Value);

        var FSdate = DateTime.Parse(txtShiftDate.Text).ToString("dd/MM/yyyy");
        var LSdate = DateTime.Now.AddDays(-validDate).ToString("dd/MM/yyyy");

        if (Convert.ToDateTime(LSdate) > Convert.ToDateTime(FSdate))
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Not Able Edit the Date...');", true);
        }

        if (ddlLeaveType.SelectedValue == "OT Hour")
        {
            SSQL = "Select Attn_Status";
            SSQL = SSQL + " From LogTime_Days where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and ";
            SSQL = SSQL + " ExistingCode ='" + txtExistingCode.SelectedValue + "' and Attn_Date_Str='" + txtShiftDate.Text + "' And Attn_Status!='OD'";
            DT = objdata.RptEmployeeMultipleDetails(SSQL);
            if (DT.Rows.Count > 0)
            {
                EErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('OT Hours Not Applicable for this Date..');", true);
            }
        }

        if (!EErrFlag)
        {
            try
            {
                if (ddlLeaveType.SelectedItem.Text == "-Select-")
                {
                    ErrFlag = true;
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Leave Type Missing,Check It...!');", true);
                }

                if (ddlLeaveType.SelectedItem.Text == "OT Hour")
                {
                    if (txtOTHour.Text == "" || txtOTHour.Text == "0" || txtOTHour.Text == "0.0" || txtOTHour.Text == "0.00")
                    {
                        ErrFlag = true;
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('OT Hour Missing,Check It..');", true);
                    }
                }

                if (ddlLeaveType.SelectedItem.Text == "Present" || ddlLeaveType.SelectedItem.Text == "Permission" || ddlLeaveType.SelectedItem.Text == "Holiday Present")
                {
                    if (txtFromTime.Text == "-Select-" || txtToTime.Text == "-Select-")
                    {
                        ErrFlag = true;
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Some Input Missing,Check It..');", true);
                    }
                }

                if (ddlLeaveType.SelectedItem.Text == "Holiday Present")
                {
                    DataTable DT_NFH = new DataTable();

                    SSQL = "Select * from NFH_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and ";
                    SSQL = SSQL + " Convert(Date,NFHDate,105)=Convert(Date,'" + txtShiftDate.Text + "',105)";

                    DT_NFH = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_NFH.Rows.Count == 0)
                    {
                        ErrFlag = true;
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('This Leave Not Applicable');", true);
                    }
                }


                if (!ErrFlag)
                {
                    //weekOff

                    TransactionNoGenerate Entry_Log = new TransactionNoGenerate();

                    Entry_Log.Entry_Log_Save(SessionCcode, SessionLcode, SessionUserName, txtMachineID.Value, txtShiftDate.Text, "Manual - " + ddlLeaveType.SelectedItem.Text, ddlShift.SelectedItem.Text, ddlShiftType.SelectedItem.Text, "Edit");

                    if (ddlLeaveType.SelectedItem.Text == "Weekly Off" || ddlLeaveType.SelectedItem.Text == "Weekly off Present Day")
                    {
                        DataTable DT_WeekOff = new DataTable();

                        DT_WeekOff = objdata.RptEmployeeMultipleDetails("Select (DATENAME(weekday,CONVERT(datetime,'" + txtShiftDate.Text + "',103)))[WeekOff]");

                        SSQL = "update Employee_Mst Set WeekOff='" + DT_WeekOff.Rows[0]["WeekOff"].ToString() + "' ";
                        SSQL = SSQL + " Where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and ExistingCode='" + txtExistingCode.Text + "'";

                        objdata.RptEmployeeMultipleDetails(SSQL);
                    }


                    //OT

                    DataTable DT_OT = new DataTable();

                    SSQL = "Select * from OTHours where CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "' and TokenNo='" + txtExistingCode.SelectedValue + "'";
                    SSQL = SSQL + " and Convert(date,TranDate,105)=Convert(Date,'" + txtShiftDate.Text + "',105)";

                    DT_OT = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_OT.Rows.Count > 0)
                    {
                        //SSQL = "Delete from OTHours where CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "' and TokenNo='" + txtExistingCode.SelectedValue + "'";
                        //SSQL = SSQL + " and Convert(date,TranDate,105)=Convert(Date,'" + txtShiftDate.Text + "',105)";

                        //objdata.RptEmployeeMultipleDetails(SSQL);
                    }

                    //Permission

                    DataTable DT_Permis = new DataTable();

                    SSQL = "Select * from MstPermission where CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "' and EmpNo='" + txtExistingCode.SelectedValue + "'";
                    SSQL = SSQL + " and Convert(date,Fdate,105)=Convert(Date,'" + txtShiftDate.Text + "',105)";

                    DT_Permis = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_Permis.Rows.Count > 0)
                    {
                        //SSQL = "Delete from MstPermission where CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "' and EmpNo='" + txtExistingCode.SelectedValue + "'";
                        //SSQL = SSQL + " and Convert(date,Fdate,105)=Convert(Date,'" + txtShiftDate.Text + "',105)";

                        //objdata.RptEmployeeMultipleDetails(SSQL);
                    }

                    //Extra Hour

                    DataTable DT_OnDudy = new DataTable();

                    SSQL = "Select * from OnDuty_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And TokenNo='" + txtExistingCode.SelectedValue + "' And WorkType='Extra Hours' ";
                    SSQL = SSQL + " And Convert(date,ONDutyFromDate,105)=Convert(Date,'" + txtShiftDate.Text + "',105)";

                    DT_OnDudy = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_OnDudy.Rows.Count > 0)
                    {
                        //SSQL = "Delete from OnDuty_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
                        //SSQL = SSQL + " And TokenNo='" + txtExistingCode.SelectedValue + "' And WorkType='Extra Hours' ";
                        //SSQL = SSQL + " And WorkType='Extra Hours' and Convert(date,ONDutyFromDate,105)=Convert(Date,'" + txtShiftDate.Text + "',105)";

                        //objdata.RptEmployeeMultipleDetails(SSQL);
                    }


                    string Str_Leave_Half = "";

                    if (ddlShift.SelectedItem.Text == "First Half")
                    {
                        Str_Leave_Half = "First Half";
                    }
                    else if (ddlShift.SelectedItem.Text == "Second Half")
                    {
                        Str_Leave_Half = "Second Half";
                    }
                    else if (ddlShift.SelectedItem.Text == "Both")
                    {
                        Str_Leave_Half = "Full Day";
                    }


                    //Leave Register

                    if (chkMultiDateSelect.Checked == true)
                    {
                        SSQL = " Select Auto_ID,TotalDays,LeaveType,FromDate,EmpNo,Case When LeaveDays='First Half' Then '1' ";
                        SSQL = SSQL + " When LeaveDays='Second Half' ";
                        SSQL = SSQL + " Then '2' When LeaveDays='Full Day' then '3' End Leave From Leave_Register_Mst  ";
                        SSQL = SSQL + " Where CONVERT(Date,FromDate,103)>=CONVERT(Date,'" + txtShiftDate.Text + "',103)  ";
                        SSQL = SSQL + " And CONVERT(Date,FromDate,103)<=CONVERT(Date,'" + txtToDate.Text + "',103) ";
                        SSQL = SSQL + " And LocCode='" + SessionLcode + "' And CompCode='" + SessionCcode + "' And ";
                        SSQL = SSQL + " EmpNo ='" + txtExistingCode.SelectedValue + "' and LeaveStatus<>'4' ";
                    }
                    else
                    {
                        SSQL = " Select Auto_ID,TotalDays,LeaveType,FromDate,EmpNo,Case When LeaveDays='First Half' Then '1' ";
                        SSQL = SSQL + " When LeaveDays='Second Half' ";
                        SSQL = SSQL + " Then '2' When LeaveDays='Full Day' then '3' End Leave From Leave_Register_Mst  ";
                        SSQL = SSQL + " Where CONVERT(Date,FromDate,103)=CONVERT(Date,'" + txtShiftDate.Text + "',103) And ";
                        SSQL = SSQL + " CONVERT(Date, FromDate,103)= CONVERT(Date,'" + txtShiftDate.Text + "',103) ";
                        SSQL = SSQL + " And LocCode='" + SessionLcode + "' And CompCode='" + SessionCcode + "' And ";
                        SSQL = SSQL + " EmpNo ='" + txtExistingCode.SelectedValue + "' and LeaveStatus<>'4' ";
                    }

                    LL = objdata.RptEmployeeMultipleDetails(SSQL);


                    if (LL.Rows.Count > 0)
                    {
                        for (int i = 0; i < LL.Rows.Count; i++)
                        {
                            if (LL.Rows[i]["Leave"].ToString() == "3")
                            {
                                ErrFlag = true;
                                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('This Date Already Applied on Leave in Employee Portal,So Delete the Request');", true);
                            }
                            else
                            {
                                if (LL.Rows[i]["Leave"].ToString() == ddlShift.SelectedValue)
                                {
                                    ErrFlag = true;
                                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('This Date Already Applied on Leave in Employee Portal,So Delete the Request');", true);
                                }
                                else
                                {
                                    if (LL.Rows[i]["LeaveType"].ToString() == "Casual Leave")
                                    {
                                        if (LL.Rows.Count != 0)
                                        {
                                            string From_Date = LL.Rows[i]["FromDate"].ToString();
                                            string Year = From_Date.Substring(6, 4); ;
                                            string EmpNo = LL.Rows[i]["EmpNo"].ToString();

                                            SSQL = "Select * from CL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                            SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                                            SSQL = SSQL + " And Trans_Type <> 'Opening'";

                                            dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);

                                            if (dt_Check.Rows.Count != 0)
                                            {
                                                //SSQL = "Delete from CL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                                //SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                                                //SSQL = SSQL + " And Trans_Type <> 'Opening'";
                                                //objdata.RptEmployeeMultipleDetails(SSQL);
                                            }

                                        }
                                    }
                                    else if (LL.Rows[i]["LeaveType"].ToString() == "Compensation Holiday")
                                    {
                                        if (LL.Rows.Count != 0)
                                        {
                                            string From_Date = LL.Rows[i]["FromDate"].ToString();
                                            string Year = From_Date.Substring(6, 4); ;
                                            string EmpNo = LL.Rows[i]["EmpNo"].ToString();

                                            SSQL = "Select * from CF_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                            SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                                            SSQL = SSQL + " And Trans_Type <> 'Opening'";
                                            dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                                            if (dt_Check.Rows.Count != 0)
                                            {
                                                //SSQL = "Delete from CF_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                                //SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                                                //SSQL = SSQL + " And Trans_Type <> 'Opening'";
                                                //objdata.RptEmployeeMultipleDetails(SSQL);
                                            }

                                        }

                                    }
                                    else
                                    {
                                        if (LL.Rows.Count != 0)
                                        {
                                            string From_Date = LL.Rows[i]["FromDate"].ToString();
                                            string Year = From_Date.Substring(6, 4); ;
                                            string EmpNo = LL.Rows[i]["EmpNo"].ToString();
                                            string LeaveType = LL.Rows[i]["LeaveType"].ToString();

                                            SSQL = "Select * from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                            SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                                            SSQL = SSQL + " And Trans_Type <> 'Opening'";
                                            SSQL = SSQL + " And LeaveType='" + LeaveType + "'";
                                            dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                                            if (dt_Check.Rows.Count != 0)
                                            {
                                                //SSQL = "Delete from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                                //SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                                                //SSQL = SSQL + " And Trans_Type <> 'Opening'";
                                                //SSQL = SSQL + " And LeaveType='" + LeaveType + "'";
                                                //objdata.RptEmployeeMultipleDetails(SSQL);
                                            }

                                        }
                                    }
                                }
                            }

                            //SSQL = "Delete from Leave_Register_Mst where LocCode='" + SessionLcode + "' And CompCode='" + SessionCcode + "' And ";
                            //SSQL = SSQL + " Auto_ID ='" + LL.Rows[i]["Auto_ID"].ToString() + "'";

                            //objdata.RptEmployeeMultipleDetails(SSQL);
                        }
                    }


                    //On Duty

                    SSQL = " Select Auto_ID,Days,Case When Session='First Half' Then '1' when Session='Second Half' then '2' ";
                    SSQL = SSQL + " When Session='Full Day' then '3' End Leave From OnDuty_Mst ";
                    SSQL = SSQL + " Where CONVERT(Date,ONDutyFromDate,103)=CONVERT(Date,'" + txtShiftDate.Text + "',103) ";
                    SSQL = SSQL + " And CONVERT(Date,ONDutyToDate,103)=CONVERT(Date,'" + txtShiftDate.Text + "',103)";
                    SSQL = SSQL + " And LocCode='" + SessionLcode + "' And CompCode='" + SessionCcode + "' And ";
                    SSQL = SSQL + " TokenNo ='" + txtExistingCode.SelectedValue + "'";

                    OD = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (OD.Rows.Count > 0)
                    {

                        //SSQL = " delete from OnDuty_Mst where LocCode='" + SessionLcode + "' And CompCode='" + SessionCcode + "' And Auto_ID='" + OD.Rows[0]["Auto_ID"].ToString() + "'";
                        //objdata.RptEmployeeMultipleDetails(SSQL);

                    }



                    if (ddlLeaveType.SelectedItem.Text == "Absent")
                    {
                        Manual_Absend_Mark();
                    }
                    else if (ddlLeaveType.SelectedItem.Text == "Present")
                    {
                        Manual_Present_Mark();
                    }
                    else if (ddlLeaveType.SelectedValue == "OT Hour")
                    {
                        Manual_OT_Hour_Mark();
                    }
                    else if (ddlLeaveType.SelectedValue == "Permission")
                    {
                        Manual_Permission_Mark();
                    }
                    else if (ddlLeaveType.SelectedValue == "OnDuty" || ddlLeaveType.SelectedValue == "Work Hours" || ddlLeaveType.SelectedValue == "Extra Hours" || ddlLeaveType.SelectedValue == "Work From Home" || ddlLeaveType.SelectedValue == "Work On Holiday")
                    {
                        Manual_Other_Work_Mark();
                    }
                    else
                    {
                        Manual_Leave_Mark();
                    }

                    if (!ErrFlag)
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Manual Attendance Saved Successfully...!');", true);
                        Clear_All_Field();
                        LogDays();
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }
    }

    protected void Manual_Absend_Mark()
    {
        try
        {
            if (chkMultiDateSelect.Checked == true)
            {
                DataTable DT_Day_Count = new DataTable();
                string Date = txtShiftDate.Text;

                SSQL = " Select DATEDIFF(DAY, Convert(date,'" + txtShiftDate.Text + "',105),Convert(date, '" + txtToDate.Text + "', 105))+1 [DateCount]";

                DT_Day_Count = objdata.RptEmployeeMultipleDetails(SSQL);

                for (int k = 0; k < Convert.ToInt32(DT_Day_Count.Rows[0]["DateCount"].ToString()); k++)
                {
                    Date = Convert.ToDateTime(txtShiftDate.Text).AddDays(k).ToString("dd/MM/yyyy").ToString();

                    string Query = "Select convert(varchar,getdate(),105) as ServerDate";
                    DT_Date = objdata.RptEmployeeMultipleDetails(Query);

                    if (DT_Date.Rows.Count != 0)
                    {
                        string dtserver = DT_Date.Rows[0]["ServerDate"].ToString();
                        if (Convert.ToDateTime(ShiftDate) > Convert.ToDateTime(dtserver))
                        {
                            ErrFlag = true;
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Check with Date..!');", true);
                        }
                    }


                    if (ddlLeaveType.SelectedItem.Text == "Absent")
                    {
                        string Ab_Time = "00:00";

                        Time_IN_Count_Check = Ab_Time.Split(':');
                        Time_OUT_Count_Check = Ab_Time.Split(':');
                    }
                    else
                    {
                        Time_IN_Count_Check = txtFromTime.Text.Split(':');
                        Time_OUT_Count_Check = txtToTime.Text.Split(':');
                    }

                    if (Time_IN_Count_Check.Length != 2)
                    {
                        ErrFlag = true;
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Time IN Invalid...!');", true);
                    }

                    if (Time_OUT_Count_Check.Length != 2)
                    {
                        ErrFlag = true;
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Time OUT Invalid...!');", true);
                    }

                    //check with feature date

                    if (Date.ToString() != "")
                    {
                        string Query_F = "Select convert(varchar,getdate(),105) as Currt_Date";
                        DataTable DT_FU = new DataTable();
                        DT_FU = objdata.RptEmployeeMultipleDetails(Query_F);
                        string Current_Date_Str = DT_FU.Rows[0]["Currt_Date"].ToString();
                        string Manual_Attn_Dt_Str = Date.ToString();

                        if (Convert.ToDateTime(Current_Date_Str) <= Convert.ToDateTime(Manual_Attn_Dt_Str))
                        {
                            ErrFlag = true;
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Check with Date...Not Allowed Future Date');", true);
                        }
                    }

                    if (!ErrFlag)
                    {
                        DataTable DT_SOut = new DataTable();

                        SSQL = "Select cast(EndIN_Days as int)[StartOut],cast( StartIN_Days as int)[StartIn] From Shift_Mst ";
                        SSQL = SSQL + " Where LocCode='" + SessionLcode + "' and CompCode='" + SessionCcode + "' ";
                        SSQL = SSQL + " And ShiftDesc='" + ddlShiftType.SelectedItem.Text + "'";

                        DT_SOut = objdata.RptEmployeeMultipleDetails(SSQL);

                        DateTime dtin = new DateTime();
                        string login = "";

                        DateTime dtout = new DateTime();
                        string logout = "";

                        if (DT_SOut.Rows.Count > 0)
                        {
                            dtin = Convert.ToDateTime(Date).AddDays(Convert.ToInt32(DT_SOut.Rows[0]["StartIn"].ToString()));
                            login = dtin.ToString("dd/MM/yyyy");

                            dtout = Convert.ToDateTime(Date).AddDays(Convert.ToInt32(DT_SOut.Rows[0]["StartOut"].ToString()));
                            logout = dtout.ToString("dd/MM/yyyy");

                        }
                        else
                        {
                            dtin = Convert.ToDateTime(Date);
                            login = dtin.ToString("dd/MM/yyyy");

                            dtout = Convert.ToDateTime(Date);
                            logout = dtout.ToString("dd/MM/yyyy");
                        }

                        //string SSQL; 

                        string logtimein = "";
                        string logtimeout = "";
                        DateTime TimeIN = new DateTime();
                        DateTime TimeOUT = new DateTime();

                        if (ddlLeaveType.SelectedItem.Text == "Absent")
                        {
                            logtimein = login + " " + "00:00";
                            logtimeout = logout + " " + "00:00";

                            TimeIN = Convert.ToDateTime(logtimein);
                            TimeOUT = Convert.ToDateTime(logtimeout);
                        }
                        else
                        {
                            logtimein = login + " " + txtFromTime.Text;
                            logtimeout = logout + " " + txtToTime.Text;

                            TimeIN = Convert.ToDateTime(logtimein);
                            TimeOUT = Convert.ToDateTime(logtimeout);
                        }

                        MachineID = txtMachineID.Value;

                        DataTable mDataSet = new DataTable();

                        //Get IP Address
                        SSQL = "";
                        SSQL = "Select * from IPAddress_Mst where CompCode = '" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                        mDataSet = objdata.RptEmployeeMultipleDetails(SSQL);
                        for (int i = 0; i < mDataSet.Rows.Count; i++)
                        {
                            if (mDataSet.Rows[i]["IPMode"].ToString().ToUpper() == ("IN"))
                                In_Machine_IP = mDataSet.Rows[i]["IPAddress"].ToString();

                            if (mDataSet.Rows[i]["IPMode"].ToString().ToUpper() == ("OUT"))
                                Out_Machine_IP = mDataSet.Rows[i]["IPAddress"].ToString();

                        }

                        //Delete Improper Punches
                        string Date_Value_Str = "";
                        string Date_Value_Str1 = "";
                        Date_Value_Str = Convert.ToDateTime(Date).AddDays(0).ToShortDateString();
                        Date_Value_Str1 = Convert.ToDateTime(Date_Value_Str).AddDays(1).ToShortDateString();

                        //SSQL = "Delete from LogTime_IN where MachineID='" + MachineID + "'";
                        //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' ";
                        //SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' ";

                        objdata.RptEmployeeMultipleDetails(SSQL);

                        if (ddlShiftType.SelectedItem.Text == "GENERAL" || ddlShiftType.SelectedItem.Text == "SHIFT1" || ddlShiftType.SelectedItem.Text == "SHIFT4")
                        {
                            //SSQL = "Delete from LogTime_OUT where MachineID='" + MachineID + "'";
                            //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            //SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "07:00' ";
                            //SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00'";
                        }
                        else
                        {
                            //SSQL = "Delete from LogTime_OUT where MachineID='" + MachineID + "'";
                            //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            //SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' ";
                            //SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "10:00'";
                        }

                        objdata.RptEmployeeMultipleDetails(SSQL);


                        //SSQL = "Delete from ManAttn_Details where Machine_No='" + txtMachineID.Value + "' and AttnDate = '" + Date + "'";
                        //objdata.RptEmployeeMultipleDetails(SSQL);

                        //Insert logtime in and logtime out
                        //Insert Manual Attn. Record

                        SSQL = "Insert Into ManAttn_Details(CompCode,LocCode,EmpNo,ExistingCode,Machine_No,EmpName,AttnStatus,AttnDate,AttnDateStr,TimeIn,";
                        SSQL = SSQL + " TimeOut,LogTimeIn,LogTimeOut,Enter_Date,UserName,ShiftWise,Shift,OTHrs,ManualStatus) Values( '" + SessionCcode + "', ";
                        SSQL = SSQL + " '" + SessionLcode + "','" + txtMachineID.Value + "','" + txtExistingCode.SelectedValue + "',";
                        SSQL = SSQL + " '" + txtMachineID.Value + "','" + txtEmpName.Text + "','" + ddlLeaveType.SelectedValue + "','" + Date + "',";
                        SSQL = SSQL + " '" + Date + "','" + txtFromTime.Text + "','" + txtToTime.Text + "',";
                        SSQL = SSQL + " '" + Convert.ToDateTime(TimeIN).ToString("yyyy/MM/dd HH:mm") + "',";
                        SSQL = SSQL + " '" + Convert.ToDateTime(TimeOUT).ToString("yyyy/MM/dd HH:mm") + "',GetDate(),'" + SessionUserName + "',";
                        SSQL = SSQL + " '" + ddlShift.SelectedValue + "','" + ddlShiftType.SelectedItem.Text + "','" + txtOTHour.Text + "','1')";

                        objdata.RptEmployeeMultipleDetails(SSQL);

                        if (ddlLeaveType.SelectedItem.Text != "Absent")
                        {
                            //Insert LogTime_IN
                            //SSQL = "Insert Into LogTime_IN(CompCode,LocCode,IPAddress,MachineID,TimeIN) Values( '" + SessionCcode + "','" + SessionLcode + "',";
                            //SSQL = SSQL + " '" + In_Machine_IP + "','" + txtMachineID.Value + "','" + Convert.ToDateTime(TimeIN).ToString("yyyy/MM/dd HH:mm") + "')";

                            //objdata.RptEmployeeMultipleDetails(SSQL);


                            //////Insert LogTime_OUT
                            //SSQL = "Insert Into LogTime_OUT(CompCode,LocCode,IPAddress,MachineID,TimeOUT) Values ( '" + SessionCcode + "','" + SessionLcode + "',";
                            //SSQL = SSQL + " '" + Out_Machine_IP + "','" + txtMachineID.Value + "','" + Convert.ToDateTime(TimeOUT).ToString("yyyy/MM/dd HH:mm") + "')";

                            //objdata.RptEmployeeMultipleDetails(SSQL);
                        }

                        //SSQL = " Delete from LogTime_Days where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
                        //SSQL = SSQL + " And ExistingCode='" + txtMachineID.Value + "' ";
                        //SSQL = SSQL + " And CONVERT(date,Attn_Date,103) >= CONVERT(Date,'" + Date + "',103)";
                        //SSQL = SSQL + " And CONVERT(date,Attn_Date,103) <= CONVERT(Date,'" + Date + "',103)";

                        //objdata.RptEmployeeMultipleDetails(SSQL);

                        //Get_Working_Days_Save_DB(txtMachineID.Value, Date, Date);

                        //TransactionNoGenerate Conversion_Fun = new TransactionNoGenerate();

                        //Conversion_Fun.Get_Working_Days_Save_DB(SessionCcode, SessionLcode, SessionUserName, txtMachineID.Value, Date, Date, "Manual");


                        if (SessionLcode == "PRECOT - A")
                        {
                            DataTable DT_SubSect = new DataTable();

                            SSQL = "Select isnull(SubSection_Name,'')[SubSection_Name] From Employee_Mst where CompCode='" + SessionCcode + "' and ";
                            SSQL = SSQL + " LocCode ='" + SessionLcode + "' and ExistingCode='" + txtMachineID.Value + "' and IsActive='Yes' ";

                            DT_SubSect = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_SubSect.Rows.Count > 0)
                            {
                                if (DT_SubSect.Rows[0]["SubSection_Name"].ToString() == "PERMANENT WORKER")
                                {

                                    //SSQL = " Delete From CF_Credit_Days_Mst Where LocCode='" + SessionLcode + "' and EmpNo='" + txtMachineID.Value + "' and ";
                                    //SSQL = SSQL + " TransDate ='" + Convert.ToDateTime(Date).ToString("dd/MM/yyyy") + "' ";

                                    //objdata.RptEmployeeMultipleDetails(SSQL);

                                    //SSQL = " Delete From CF_Credit_Ledger_Det Where LocCode='" + SessionLcode + "' and EmpNo='" + txtMachineID.Value + "' and ";
                                    //SSQL = SSQL + " Trans_Date_Str ='" + Convert.ToDateTime(Date).ToString("dd/MM/yyyy") + "' ";

                                    //objdata.RptEmployeeMultipleDetails(SSQL);

                                }
                            }
                        }

                    }
                }

                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Manual Attendance Saved Successfully...!');", true);
                Clear_All_Field();

            }
            else
            {

                string Query = "Select convert(varchar,getdate(),105) as ServerDate";
                DT_Date = objdata.RptEmployeeMultipleDetails(Query);

                if (DT_Date.Rows.Count != 0)
                {
                    string dtserver = DT_Date.Rows[0]["ServerDate"].ToString();
                    if (Convert.ToDateTime(ShiftDate) > Convert.ToDateTime(dtserver))
                    {
                        ErrFlag = true;
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Check with Date..!');", true);
                    }
                }


                if (ddlLeaveType.SelectedItem.Text == "Absent")
                {
                    string Ab_Time = "00:00";

                    Time_IN_Count_Check = Ab_Time.Split(':');
                    Time_OUT_Count_Check = Ab_Time.Split(':');
                }
                else
                {
                    Time_IN_Count_Check = txtFromTime.Text.Split(':');
                    Time_OUT_Count_Check = txtToTime.Text.Split(':');
                }

                if (Time_IN_Count_Check.Length != 2)
                {
                    ErrFlag = true;
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Time IN Invalid...!');", true);
                }

                if (Time_OUT_Count_Check.Length != 2)
                {
                    ErrFlag = true;
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Time OUT Invalid...!');", true);
                }

                //check with feature date

                if (txtShiftDate.Text.ToString() != "")
                {
                    string Query_F = "Select convert(varchar,getdate(),105) as Currt_Date";
                    DataTable DT_FU = new DataTable();
                    DT_FU = objdata.RptEmployeeMultipleDetails(Query_F);
                    string Current_Date_Str = DT_FU.Rows[0]["Currt_Date"].ToString();
                    string Manual_Attn_Dt_Str = txtShiftDate.Text.ToString();

                    if (Convert.ToDateTime(Current_Date_Str) <= Convert.ToDateTime(Manual_Attn_Dt_Str))
                    {
                        ErrFlag = true;
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Check with Date...Not Allowed Future Date');", true);
                    }
                }

                if (!ErrFlag)
                {
                    DataTable DT_SOut = new DataTable();

                    SSQL = "Select cast(EndIN_Days as int)[StartOut],cast(StartIN_Days as int)[StartIn] From Shift_Mst ";
                    SSQL = SSQL + " Where LocCode='" + SessionLcode + "' and CompCode='" + SessionCcode + "' ";
                    SSQL = SSQL + " And ShiftDesc='" + ddlShiftType.SelectedItem.Text + "'";

                    DT_SOut = objdata.RptEmployeeMultipleDetails(SSQL);

                    DateTime dtin = new DateTime();
                    string login = "";

                    DateTime dtout = new DateTime();
                    string logout = "";

                    if (DT_SOut.Rows.Count > 0)
                    {
                        dtin = Convert.ToDateTime(txtShiftDate.Text).AddDays(Convert.ToInt32(DT_SOut.Rows[0]["StartIn"].ToString()));
                        login = dtin.ToString("dd/MM/yyyy");

                        dtout = Convert.ToDateTime(txtToDate.Text).AddDays(Convert.ToInt32(DT_SOut.Rows[0]["StartOut"].ToString()));
                        logout = dtout.ToString("dd/MM/yyyy");

                    }
                    else
                    {
                        dtin = Convert.ToDateTime(txtShiftDate.Text);
                        login = dtin.ToString("dd/MM/yyyy");

                        dtout = Convert.ToDateTime(txtToDate.Text);
                        logout = dtout.ToString("dd/MM/yyyy");
                    }

                    //string SSQL; 

                    string logtimein = "";
                    string logtimeout = "";
                    DateTime TimeIN = new DateTime();
                    DateTime TimeOUT = new DateTime();

                    if (ddlLeaveType.SelectedItem.Text == "Absent")
                    {
                        logtimein = login + " " + "00:00";
                        logtimeout = logout + " " + "00:00";

                        TimeIN = Convert.ToDateTime(logtimein);
                        TimeOUT = Convert.ToDateTime(logtimeout);
                    }
                    else
                    {
                        logtimein = login + " " + txtFromTime.Text;
                        logtimeout = logout + " " + txtToTime.Text;

                        TimeIN = Convert.ToDateTime(logtimein);
                        TimeOUT = Convert.ToDateTime(logtimeout);
                    }

                    MachineID = txtMachineID.Value;

                    DataTable mDataSet = new DataTable();

                    //Get IP Address
                    SSQL = "";
                    SSQL = "Select * from IPAddress_Mst where CompCode = '" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                    mDataSet = objdata.RptEmployeeMultipleDetails(SSQL);
                    for (int i = 0; i < mDataSet.Rows.Count; i++)
                    {
                        if (mDataSet.Rows[i]["IPMode"].ToString().ToUpper() == ("IN"))
                            In_Machine_IP = mDataSet.Rows[i]["IPAddress"].ToString();

                        if (mDataSet.Rows[i]["IPMode"].ToString().ToUpper() == ("OUT"))
                            Out_Machine_IP = mDataSet.Rows[i]["IPAddress"].ToString();

                    }

                    //Delete Improper Punches
                    string Date_Value_Str = "";
                    string Date_Value_Str1 = "";
                    Date_Value_Str = Convert.ToDateTime(txtShiftDate.Text).AddDays(0).ToShortDateString();
                    Date_Value_Str1 = Convert.ToDateTime(Date_Value_Str).AddDays(1).ToShortDateString();

                    //SSQL = "Delete from LogTime_IN where MachineID='" + MachineID + "'";
                    //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' ";
                    //SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' ";

                    //objdata.RptEmployeeMultipleDetails(SSQL);

                    //if (ddlShiftType.SelectedItem.Text == "GENERAL" || ddlShiftType.SelectedItem.Text == "SHIFT1" || ddlShiftType.SelectedItem.Text == "SHIFT4")
                    //{
                    //    SSQL = "Delete from LogTime_OUT where MachineID='" + MachineID + "'";
                    //    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    //    SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "07:00' ";
                    //    SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00'";
                    //}
                    //else
                    //{
                    //    SSQL = "Delete from LogTime_OUT where MachineID='" + MachineID + "'";
                    //    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    //    SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' ";
                    //    SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "10:00'";
                    //}

                    //objdata.RptEmployeeMultipleDetails(SSQL);


                    SSQL = "Delete from ManAttn_Details where Machine_No='" + txtMachineID.Value + "' and AttnDate = '" + txtShiftDate.Text + "'";
                    objdata.RptEmployeeMultipleDetails(SSQL);

                    //Insert logtime in and logtime out
                    //Insert Manual Attn. Record

                    SSQL = "Insert Into ManAttn_Details(CompCode,LocCode,EmpNo,ExistingCode,Machine_No,EmpName,AttnStatus,AttnDate,AttnDateStr,TimeIn,";
                    SSQL = SSQL + " TimeOut,LogTimeIn,LogTimeOut,Enter_Date,UserName,ShiftWise,Shift,OTHrs,ManualStatus) Values( '" + SessionCcode + "', ";
                    SSQL = SSQL + " '" + SessionLcode + "','" + txtMachineID.Value + "','" + txtExistingCode.SelectedValue + "',";
                    SSQL = SSQL + " '" + txtMachineID.Value + "','" + txtEmpName.Text + "','" + ddlLeaveType.SelectedValue + "','" + txtShiftDate.Text + "',";
                    SSQL = SSQL + "'" + txtShiftDate.Text + "','" + txtFromTime.Text + "','" + txtToTime.Text + "',";
                    SSQL = SSQL + "'" + Convert.ToDateTime(TimeIN).ToString("yyyy/MM/dd HH:mm") + "',";
                    SSQL = SSQL + " '" + Convert.ToDateTime(TimeOUT).ToString("yyyy/MM/dd HH:mm") + "',GetDate(),'" + SessionUserName + "',";
                    SSQL = SSQL + " '" + ddlShift.SelectedValue + "','" + ddlShiftType.SelectedItem.Text + "','" + txtOTHour.Text + "','1')";

                    objdata.RptEmployeeMultipleDetails(SSQL);

                    if (ddlLeaveType.SelectedItem.Text != "Absent")
                    {
                        //Insert LogTime_IN
                        //SSQL = "Insert Into LogTime_IN(CompCode,LocCode,IPAddress,MachineID,TimeIN) Values( '" + SessionCcode + "','" + SessionLcode + "',";
                        //SSQL = SSQL + " '" + In_Machine_IP + "','" + txtMachineID.Value + "','" + Convert.ToDateTime(TimeIN).ToString("yyyy/MM/dd HH:mm") + "')";

                        //objdata.RptEmployeeMultipleDetails(SSQL);


                        //////Insert LogTime_OUT
                        //SSQL = "Insert Into LogTime_OUT(CompCode,LocCode,IPAddress,MachineID,TimeOUT) Values ( '" + SessionCcode + "','" + SessionLcode + "',";
                        //SSQL = SSQL + " '" + Out_Machine_IP + "','" + txtMachineID.Value + "','" + Convert.ToDateTime(TimeOUT).ToString("yyyy/MM/dd HH:mm") + "')";

                        //objdata.RptEmployeeMultipleDetails(SSQL);
                    }

                    //SSQL = " Delete from LogTime_Days where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
                    //SSQL = SSQL + " And ExistingCode='" + txtMachineID.Value + "' ";
                    //SSQL = SSQL + " And CONVERT(date,Attn_Date,103) >= CONVERT(Date,'" + txtShiftDate.Text + "',103)";
                    //SSQL = SSQL + " And CONVERT(date,Attn_Date,103) <= CONVERT(Date,'" + txtShiftDate.Text + "',103)";

                    //objdata.RptEmployeeMultipleDetails(SSQL);

                    //Get_Working_Days_Save_DB(txtMachineID.Value, txtShiftDate.Text, txtShiftDate.Text);

                    //TransactionNoGenerate Conversion_Fun = new TransactionNoGenerate();

                    //Conversion_Fun.Get_Working_Days_Save_DB(SessionCcode, SessionLcode, SessionUserName, txtMachineID.Value, txtShiftDate.Text, txtShiftDate.Text, "Manual");


                    if (SessionLcode == "PRECOT - A")
                    {
                        DataTable DT_SubSect = new DataTable();

                        SSQL = "Select isnull(SubSection_Name,'')[SubSection_Name] From Employee_Mst where CompCode='" + SessionCcode + "' and ";
                        SSQL = SSQL + " LocCode ='" + SessionLcode + "' and ExistingCode='" + txtMachineID.Value + "' and IsActive='Yes' ";

                        DT_SubSect = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_SubSect.Rows.Count > 0)
                        {
                            if (DT_SubSect.Rows[0]["SubSection_Name"].ToString() == "PERMANENT WORKER")
                            {

                                //SSQL = " Delete From CF_Credit_Days_Mst Where LocCode='" + SessionLcode + "' and EmpNo='" + txtMachineID.Value + "' and ";
                                //SSQL = SSQL + " TransDate ='" + Convert.ToDateTime(txtShiftDate.Text).ToString("dd/MM/yyyy") + "' ";

                                //objdata.RptEmployeeMultipleDetails(SSQL);

                                //SSQL = " Delete From CF_Credit_Ledger_Det Where LocCode='" + SessionLcode + "' and EmpNo='" + txtMachineID.Value + "' and ";
                                //SSQL = SSQL + " Trans_Date_Str ='" + Convert.ToDateTime(txtShiftDate.Text).ToString("dd/MM/yyyy") + "' ";

                                //objdata.RptEmployeeMultipleDetails(SSQL);

                            }
                        }
                    }


                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Manual Attendance Saved Successfully...!');", true);
                    Clear_All_Field();
                }
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void Manual_Present_Mark()
    {
        try
        {
            string Query = "Select convert(varchar,getdate(),105) as ServerDate";
            DT_Date = objdata.RptEmployeeMultipleDetails(Query);

            if (DT_Date.Rows.Count != 0)
            {
                string dtserver = DT_Date.Rows[0]["ServerDate"].ToString();
                if (Convert.ToDateTime(ShiftDate) > Convert.ToDateTime(dtserver))
                {
                    ErrFlag = true;
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Check with Date..!');", true);
                }
            }


            if (ddlLeaveType.SelectedItem.Text == "Absent")
            {
                string Ab_Time = "00:00";

                Time_IN_Count_Check = Ab_Time.Split(':');
                Time_OUT_Count_Check = Ab_Time.Split(':');
            }
            else
            {
                Time_IN_Count_Check = txtFromTime.Text.Split(':');
                Time_OUT_Count_Check = txtToTime.Text.Split(':');
            }

            if (Time_IN_Count_Check.Length != 2)
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Time IN Invalid...!');", true);
            }

            if (Time_OUT_Count_Check.Length != 2)
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Time OUT Invalid...!');", true);
            }

            //check with feature date

            if (txtShiftDate.Text.ToString() != "")
            {
                string Query_F = "Select convert(varchar,getdate(),105) as Currt_Date";
                DataTable DT_FU = new DataTable();
                DT_FU = objdata.RptEmployeeMultipleDetails(Query_F);
                string Current_Date_Str = DT_FU.Rows[0]["Currt_Date"].ToString();
                string Manual_Attn_Dt_Str = txtShiftDate.Text.ToString();

                if (Convert.ToDateTime(Current_Date_Str) <= Convert.ToDateTime(Manual_Attn_Dt_Str))
                {
                    ErrFlag = true;
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Check with Date...Not Allowed Future Date');", true);
                }
            }

            if (!ErrFlag)
            {
                DataTable DT_SOut = new DataTable();

                SSQL = "Select cast(StartOUT_Days as int)[StartOut],cast(StartIN_Days as int)[StartIn] From Shift_Mst ";
                SSQL = SSQL + " Where LocCode='" + SessionLcode + "' and CompCode='" + SessionCcode + "' ";
                SSQL = SSQL + " And ShiftDesc='" + ddlShiftType.SelectedItem.Text + "'";

                DT_SOut = objdata.RptEmployeeMultipleDetails(SSQL);

                DateTime dtin = new DateTime();
                string login = "";

                DateTime dtout = new DateTime();
                string logout = "";

                if (DT_SOut.Rows.Count > 0)
                {
                    dtin = Convert.ToDateTime(txtShiftDate.Text).AddDays(Convert.ToInt32(DT_SOut.Rows[0]["StartIn"].ToString()));
                    login = dtin.ToString("dd/MM/yyyy");

                    dtout = Convert.ToDateTime(txtToDate.Text).AddDays(Convert.ToInt32(DT_SOut.Rows[0]["StartOut"].ToString()));
                    logout = dtout.ToString("dd/MM/yyyy");

                }
                else
                {
                    dtin = Convert.ToDateTime(txtShiftDate.Text);
                    login = dtin.ToString("dd/MM/yyyy");

                    dtout = Convert.ToDateTime(txtToDate.Text);
                    logout = dtout.ToString("dd/MM/yyyy");
                }

                //string SSQL; 

                string logtimein = "";
                string logtimeout = "";
                DateTime TimeIN = new DateTime();
                DateTime TimeOUT = new DateTime();

                if (ddlLeaveType.SelectedItem.Text == "Absent")
                {
                    logtimein = login + " " + "00:00";
                    logtimeout = logout + " " + "00:00";

                    TimeIN = Convert.ToDateTime(logtimein);
                    TimeOUT = Convert.ToDateTime(logtimeout);
                }
                else
                {
                    logtimein = login + " " + txtFromTime.Text;
                    logtimeout = logout + " " + txtToTime.Text;

                    TimeIN = Convert.ToDateTime(logtimein);
                    TimeOUT = Convert.ToDateTime(logtimeout);
                }

                MachineID = txtMachineID.Value;

                DataTable mDataSet = new DataTable();

                //Get IP Address
                SSQL = "";
                SSQL = "Select * from IPAddress_Mst where CompCode = '" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                mDataSet = objdata.RptEmployeeMultipleDetails(SSQL);
                for (int i = 0; i < mDataSet.Rows.Count; i++)
                {
                    if (mDataSet.Rows[i]["IPMode"].ToString().ToUpper() == ("IN"))
                        In_Machine_IP = mDataSet.Rows[i]["IPAddress"].ToString();

                    if (mDataSet.Rows[i]["IPMode"].ToString().ToUpper() == ("OUT"))
                        Out_Machine_IP = mDataSet.Rows[i]["IPAddress"].ToString();

                }

                //Delete Improper Punches
                string Date_Value_Str = "";
                string Date_Value_Str1 = "";
                Date_Value_Str = Convert.ToDateTime(txtShiftDate.Text).AddDays(0).ToShortDateString();
                Date_Value_Str1 = Convert.ToDateTime(Date_Value_Str).AddDays(1).ToShortDateString();

                //SSQL = "Delete from LogTime_IN where MachineID='" + MachineID + "'";
                //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' ";
                //SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' ";

                //objdata.RptEmployeeMultipleDetails(SSQL);

                //if (ddlShiftType.SelectedItem.Text == "GENERAL" || ddlShiftType.SelectedItem.Text == "SHIFT1" || ddlShiftType.SelectedItem.Text == "SHIFT4")
                //{
                //    SSQL = "Delete from LogTime_OUT where MachineID='" + MachineID + "'";
                //    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                //    SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "07:00' ";
                //    SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00'";
                //}
                //else
                //{
                //    SSQL = "Delete from LogTime_OUT where MachineID='" + MachineID + "'";
                //    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                //    SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' ";
                //    SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "10:00'";
                //}

                //objdata.RptEmployeeMultipleDetails(SSQL);


                SSQL = "Delete from ManAttn_Details where Machine_No='" + txtMachineID.Value + "' and AttnDate = '" + txtShiftDate.Text + "'";
                objdata.RptEmployeeMultipleDetails(SSQL);

                //Insert logtime in and logtime out
                //Insert Manual Attn. Record

                SSQL = "Insert Into ManAttn_Details(CompCode,LocCode,EmpNo,ExistingCode,Machine_No,EmpName,AttnStatus,AttnDate,AttnDateStr,TimeIn,";
                SSQL = SSQL + " TimeOut,LogTimeIn,LogTimeOut,Enter_Date,UserName,ShiftWise,Shift,OTHrs,ManualStatus) Values( '" + SessionCcode + "', ";
                SSQL = SSQL + " '" + SessionLcode + "','" + txtMachineID.Value + "','" + txtExistingCode.SelectedValue + "',";
                SSQL = SSQL + " '" + txtMachineID.Value + "','" + txtEmpName.Text + "','" + ddlLeaveType.SelectedValue + "','" + txtShiftDate.Text + "',";
                SSQL = SSQL + "'" + txtShiftDate.Text + "','" + txtFromTime.Text + "','" + txtToTime.Text + "',";
                SSQL = SSQL + "'" + Convert.ToDateTime(TimeIN).ToString("yyyy/MM/dd HH:mm") + "',";
                SSQL = SSQL + " '" + Convert.ToDateTime(TimeOUT).ToString("yyyy/MM/dd HH:mm") + "',GetDate(),'" + SessionUserName + "',";
                SSQL = SSQL + " '" + ddlShift.SelectedValue + "','" + ddlShiftType.SelectedItem.Text + "','" + txtOTHour.Text + "','1')";

                objdata.RptEmployeeMultipleDetails(SSQL);

                if (ddlLeaveType.SelectedItem.Text != "Absent")
                {
                    //Insert LogTime_IN
                    SSQL = "Insert Into LogTime_IN(CompCode,LocCode,IPAddress,MachineID,TimeIN) Values( '" + SessionCcode + "','" + SessionLcode + "',";
                    SSQL = SSQL + " '" + In_Machine_IP + "','" + txtMachineID.Value + "','" + Convert.ToDateTime(TimeIN).ToString("yyyy/MM/dd HH:mm") + "')";

                    objdata.RptEmployeeMultipleDetails(SSQL);


                    ////Insert LogTime_OUT
                    SSQL = "Insert Into LogTime_OUT(CompCode,LocCode,IPAddress,MachineID,TimeOUT) Values ( '" + SessionCcode + "','" + SessionLcode + "',";
                    SSQL = SSQL + " '" + Out_Machine_IP + "','" + txtMachineID.Value + "','" + Convert.ToDateTime(TimeOUT).ToString("yyyy/MM/dd HH:mm") + "')";

                    objdata.RptEmployeeMultipleDetails(SSQL);
                }

                //SSQL = " Delete from LogTime_Days where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
                //SSQL = SSQL + " And ExistingCode='" + txtMachineID.Value + "' ";
                //SSQL = SSQL + " And CONVERT(date,Attn_Date,103) >= CONVERT(Date,'" + txtShiftDate.Text + "',103)";
                //SSQL = SSQL + " And CONVERT(date,Attn_Date,103) <= CONVERT(Date,'" + txtShiftDate.Text + "',103)";

                //objdata.RptEmployeeMultipleDetails(SSQL);

                //Get_Working_Days_Save_DB(txtMachineID.Value, txtShiftDate.Text, txtShiftDate.Text);

                //TransactionNoGenerate Conversion_Fun = new TransactionNoGenerate();

                //Conversion_Fun.Get_Working_Days_Save_DB(SessionCcode, SessionLcode, SessionUserName, txtMachineID.Value, txtShiftDate.Text, txtShiftDate.Text, "Manual");


                // PERMANENT WORKER Added CF on Weekoff Present

                if (SessionLcode == "PRECOT - A")
                {
                    DataTable DT_SubSect = new DataTable();

                    SSQL = "Select isnull(SubSection_Name,'')[SubSection_Name] From Employee_Mst where CompCode='" + SessionCcode + "' and ";
                    SSQL = SSQL + " LocCode ='" + SessionLcode + "' and ExistingCode='" + txtMachineID.Value + "' and IsActive='Yes' ";

                    DT_SubSect = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_SubSect.Rows.Count > 0)
                    {
                        if (DT_SubSect.Rows[0]["SubSection_Name"].ToString() == "PERMANENT WORKER")
                        {
                            SSQL = " Select Present from LogTime_Days where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And ExistingCode='" + txtMachineID.Value + "' ";
                            SSQL = SSQL + " And CONVERT(date,Attn_Date,103) >= CONVERT(Date,'" + txtShiftDate.Text + "',103)";
                            SSQL = SSQL + " And CONVERT(date,Attn_Date,103) <= CONVERT(Date,'" + txtShiftDate.Text + "',103)";
                            SSQL = SSQL + " And Wh_Present_Count!='0.0'";

                            DataTable CO = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (CO.Rows.Count > 0)
                            {
                                //Deebhaghavel
                                SSQL = " Select * from CF_Credit_Days_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
                                SSQL += " And EmpNo='" + txtMachineID.Value + "' And CONVERT(Date,TransDate,103)=CONVERT(Date,'" + txtShiftDate.Text + "',103)";
                                DataTable DCM = objdata.RptEmployeeMultipleDetails(SSQL);
                                if (DCM.Rows.Count > 0)
                                {
                                    //SSQL = " Delete from CF_Credit_Days_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
                                    //SSQL += " And EmpNo='" + txtMachineID.Value + "' And CONVERT(Date,TransDate,103)=CONVERT(Date,'" + txtShiftDate.Text + "',103)";
                                    //objdata.RptEmployeeMultipleDetails(SSQL);
                                }
                                SSQL = " Select * from CF_Credit_Ledger_Det Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
                                SSQL += " And EmpNo='" + txtMachineID.Value + "' And CONVERT(Date,Trans_Date,103)=CONVERT(Date,'" + txtShiftDate.Text + "',103)  And Trans_Type='Opening'";
                                DCM = objdata.RptEmployeeMultipleDetails(SSQL);
                                if (DCM.Rows.Count > 0)
                                {
                                    //SSQL = " Delete from CF_Credit_Ledger_Det Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
                                    //SSQL += " And EmpNo='" + txtMachineID.Value + "' And CONVERT(Date,Trans_Date,103)=CONVERT(Date,'" + txtShiftDate.Text + "',103)  And Trans_Type='Opening'";
                                    //objdata.RptEmployeeMultipleDetails(SSQL);
                                }
                                //SSQL = "Insert into CF_Credit_Days_Mst(EmpNo,EL_Days,EL_Year,LocCode,CompCode,TransDate,Reason) Values ('" + txtMachineID.Value + "',";
                                //SSQL = SSQL + " '" + CO.Rows[0]["Present"].ToString() + "','" + Convert.ToDateTime(txtShiftDate.Text).ToString("yyyy") + "',";
                                //SSQL = SSQL + " '" + SessionLcode + "','" + SessionCcode + "','" + Convert.ToDateTime(txtShiftDate.Text).ToString("dd/MM/yyyy") + "',";
                                //SSQL = SSQL + " 'Week Off Present')";


                                //objdata.RptEmployeeMultipleDetails(SSQL);

                                //SSQL = "Insert Into CF_Credit_Ledger_Det(CompCode,LocCode,EL_Year,EmpNo,Trans_Type,Trans_Date,Trans_Date_Str,Add_Days,Minus_Days,";
                                //SSQL = SSQL + " Reason)values('" + SessionCcode + "','" + SessionLcode + "',";
                                //SSQL = SSQL + " '" + Convert.ToDateTime(txtShiftDate.Text).ToString("yyyy") + "','" + txtMachineID.Value + "','Opening',";
                                //SSQL = SSQL + " '" + Convert.ToDateTime(txtShiftDate.Text).ToString("MMM d yyyy hh:mm tt") + "',";
                                //SSQL = SSQL + " '" + Convert.ToDateTime(txtShiftDate.Text).ToString("dd/MM/yyyy") + "','" + CO.Rows[0]["Present"].ToString() + "',";
                                //SSQL = SSQL + " '0.00','Week Off Present')";

                                //objdata.RptEmployeeMultipleDetails(SSQL);
                            }
                        }
                    }
                }

                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Manual Attendance Saved Successfully...!');", true);
                Clear_All_Field();
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void Manual_OT_Hour_Mark()
    {
        try
        {
            if (!ErrFlag)
            {
                DataTable DT_SOut = new DataTable();

                SSQL = "Select cast(StartOUT_Days as int)[StartOut],cast(StartIN_Days as int)[StartIn] From Shift_Mst ";
                SSQL = SSQL + " Where LocCode='" + SessionLcode + "' and CompCode='" + SessionCcode + "' ";
                SSQL = SSQL + " And ShiftDesc='" + ddlShiftType.SelectedItem.Text + "'";

                DT_SOut = objdata.RptEmployeeMultipleDetails(SSQL);

                DateTime dtin = new DateTime();
                string login = "";

                DateTime dtout = new DateTime();
                string logout = "";

                if (DT_SOut.Rows.Count > 0)
                {
                    //dtin = Convert.ToDateTime(txtShiftDate.Text).AddDays(Convert.ToInt32(DT_SOut.Rows[0]["StartIn"].ToString()));
                    dtin = Convert.ToDateTime(txtShiftDate.Text);
                    login = dtin.ToString("dd/MM/yyyy");

                    dtout = Convert.ToDateTime(txtToDate.Text);
                    logout = dtout.ToString("dd/MM/yyyy");

                }
                else
                {
                    dtin = Convert.ToDateTime(txtShiftDate.Text);
                    login = dtin.ToString("dd/MM/yyyy");

                    dtout = Convert.ToDateTime(txtToDate.Text);
                    logout = dtout.ToString("dd/MM/yyyy");
                }

                //string SSQL; 

                string logtimein = "";
                string logtimeout = "";
                DateTime TimeIN = new DateTime();
                DateTime TimeOUT = new DateTime();

                if (ddlLeaveType.SelectedItem.Text == "Absent")
                {
                    logtimein = login + " " + "00:00";
                    logtimeout = logout + " " + "00:00";

                    TimeIN = Convert.ToDateTime(logtimein);
                    TimeOUT = Convert.ToDateTime(logtimeout);
                }
                else
                {
                    logtimein = login + " " + txtFromTime.Text;
                    logtimeout = logout + " " + txtToTime.Text;

                    TimeIN = Convert.ToDateTime(logtimein);
                    TimeOUT = Convert.ToDateTime(logtimeout);
                }

                MachineID = txtMachineID.Value;

                DataTable mDataSet = new DataTable();

                //Get IP Address
                SSQL = "";
                SSQL = "Select * from IPAddress_Mst where CompCode = '" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                mDataSet = objdata.RptEmployeeMultipleDetails(SSQL);
                for (int i = 0; i < mDataSet.Rows.Count; i++)
                {
                    if (mDataSet.Rows[i]["IPMode"].ToString().ToUpper() == ("IN"))
                        In_Machine_IP = mDataSet.Rows[i]["IPAddress"].ToString();

                    if (mDataSet.Rows[i]["IPMode"].ToString().ToUpper() == ("OUT"))
                        Out_Machine_IP = mDataSet.Rows[i]["IPAddress"].ToString();

                }

                //Delete Improper Punches
                string Date_Value_Str = "";
                string Date_Value_Str1 = "";
                Date_Value_Str = Convert.ToDateTime(txtShiftDate.Text).AddDays(0).ToShortDateString();
                Date_Value_Str1 = Convert.ToDateTime(Date_Value_Str).AddDays(1).ToShortDateString();

                SSQL = "Delete from LogTime_IN where MachineID='" + MachineID + "'";
                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' ";
                SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' ";

                objdata.RptEmployeeMultipleDetails(SSQL);

                if (ddlShiftType.SelectedItem.Text == "GENERAL" || ddlShiftType.SelectedItem.Text == "SHIFT1" || ddlShiftType.SelectedItem.Text == "SHIFT4")
                {
                    SSQL = "Delete from LogTime_OUT where MachineID='" + MachineID + "'";
                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "07:00' ";
                    SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00'";
                }
                else
                {
                    SSQL = "Delete from LogTime_OUT where MachineID='" + MachineID + "'";
                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' ";
                    SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "10:00'";
                }

                objdata.RptEmployeeMultipleDetails(SSQL);


                SSQL = "Delete from ManAttn_Details where Machine_No='" + txtMachineID.Value + "' and AttnDate = '" + txtShiftDate.Text + "'";
                objdata.RptEmployeeMultipleDetails(SSQL);

                //Insert logtime in and logtime out
                //Insert Manual Attn. Record

                SSQL = "Insert Into ManAttn_Details(CompCode,LocCode,EmpNo,ExistingCode,Machine_No,EmpName,AttnStatus,AttnDate,AttnDateStr,TimeIn,";
                SSQL = SSQL + " TimeOut,LogTimeIn,LogTimeOut,Enter_Date,UserName,ShiftWise,Shift,OTHrs,ManualStatus) Values( '" + SessionCcode + "', ";
                SSQL = SSQL + " '" + SessionLcode + "','" + txtMachineID.Value + "','" + txtExistingCode.SelectedValue + "',";
                SSQL = SSQL + " '" + txtMachineID.Value + "','" + txtEmpName.Text + "','" + ddlLeaveType.SelectedValue + "','" + txtShiftDate.Text + "',";
                SSQL = SSQL + "'" + txtShiftDate.Text + "','" + txtFromTime.Text + "','" + txtToTime.Text + "',";
                SSQL = SSQL + "'" + Convert.ToDateTime(TimeIN).ToString("yyyy/MM/dd HH:mm") + "',";
                SSQL = SSQL + " '" + Convert.ToDateTime(TimeOUT).ToString("yyyy/MM/dd HH:mm") + "',GetDate(),'" + SessionUserName + "',";
                SSQL = SSQL + " '" + ddlShift.SelectedValue + "','" + ddlShiftType.SelectedItem.Text + "','" + txtOTHour.Text + "','1')";

                objdata.RptEmployeeMultipleDetails(SSQL);

                if (ddlLeaveType.SelectedItem.Text != "Absent")
                {
                    //Insert LogTime_IN
                    SSQL = "Insert Into LogTime_IN(CompCode,LocCode,IPAddress,MachineID,TimeIN) Values( '" + SessionCcode + "','" + SessionLcode + "',";
                    SSQL = SSQL + " '" + In_Machine_IP + "','" + txtMachineID.Value + "','" + Convert.ToDateTime(TimeIN).ToString("yyyy/MM/dd HH:mm") + "')";

                    objdata.RptEmployeeMultipleDetails(SSQL);


                    //Insert LogTime_OUT
                    SSQL = "Insert Into LogTime_OUT(CompCode,LocCode,IPAddress,MachineID,TimeOUT) Values ( '" + SessionCcode + "','" + SessionLcode + "',";
                    SSQL = SSQL + " '" + Out_Machine_IP + "','" + txtMachineID.Value + "','" + Convert.ToDateTime(TimeOUT).ToString("yyyy/MM/dd HH:mm") + "')";

                    objdata.RptEmployeeMultipleDetails(SSQL);
                }

                SSQL = " Update LogTime_Days set TimeIN='" + txtFromTime.Text + "',TimeOUT='" + txtToTime.Text + "',Total_Hrs='" + txtTotHr.Text + "' ";
                SSQL = SSQL + " where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'  And ExistingCode='" + txtMachineID.Value + "' ";
                SSQL = SSQL + " And CONVERT(date,Attn_Date,103) >= CONVERT(Date,'" + txtShiftDate.Text + "',103)";
                SSQL = SSQL + " And CONVERT(date,Attn_Date,103) <= CONVERT(Date,'" + txtShiftDate.Text + "',103)";

                objdata.RptEmployeeMultipleDetails(SSQL);

                SSQL = "Insert Into OTHours(Ccode,Lcode,EmpName,Dept,TokenNo,InTime,OutTime,OTHrs,TranDate,Status,SubSection,CreateOn,CreateBy,";
                SSQL = SSQL + " Update_Status,ShiftName) Values('" + SessionCcode + "','" + SessionLcode + "','" + txtEmpName.Text + "','', ";
                SSQL = SSQL + " '" + txtExistingCode.SelectedValue + "','" + txtFromTime.Text + "','" + txtToTime.Text + "',";
                SSQL = SSQL + " '" + txtOTHour.Text + "','" + txtShiftDate.Text + "','0','',";
                SSQL = SSQL + " GetDate(),'" + SessionUserName + "','System Manual','" + ddlShiftType.SelectedItem.Text + "')";

                objdata.RptEmployeeMultipleDetails(SSQL);

                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Manual Attendance Saved Successfully...!');", true);
                Clear_All_Field();
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void Manual_Permission_Mark()
    {
        try
        {
            SSQL = "";
            SSQL = "Insert into MstPermission (Ccode,Lcode,EmpNo,Name,Month,Year,PerAdd,PerMin,Fromdate,Todate,Status,FDate,TDate,Applied_on,Perm_Reason)";
            SSQL = SSQL + " values('" + SessionCcode + "','" + SessionLcode + "','" + txtExistingCode.SelectedValue + "','" + txtEmpName.Text + "',";
            SSQL = SSQL + " '" + txtShiftDate.Text + "','" + txtShiftDate.Text + "','0','" + txtTotHr.Text.Replace(':', '.') + "',";
            SSQL = SSQL + " '" + txtFromTime.Text + "' ,'" + txtToTime.Text + "','3','" + txtShiftDate.Text + "',";
            SSQL = SSQL + " '" + txtShiftDate.Text + "', '" + Convert.ToDateTime(DateTime.Now).ToString("dd/MM/yyyy") + "','Permission')";

            objdata.RptEmployeeMultipleDetails(SSQL);

            //Get_Working_Days_Save_DB(txtMachineID.Value, txtShiftDate.Text, txtShiftDate.Text);

            TransactionNoGenerate Conversion_Fun = new TransactionNoGenerate();

            Conversion_Fun.Get_Working_Days_Save_DB(SessionCcode, SessionLcode, SessionUserName, txtMachineID.Value, txtShiftDate.Text, txtShiftDate.Text, "Manual");
        }
        catch (Exception ex)
        {

        }
    }

    protected void Manual_Other_Work_Mark()
    {
        try
        {
            SSQL = "";
            SSQL = "Insert into OnDuty_Mst(CompCode,LocCode,TokenNo,EmpName,ONDutyFromDate,ONDutyToDate,Days,FromArea,ToArea,Reason,Status,";
            SSQL = SSQL + " FDate,TDate,Total_hrs,Applied_on,WorkType,Session)values('" + SessionCcode + "','" + SessionLcode + "',";
            SSQL = SSQL + " '" + txtExistingCode.SelectedValue + "','" + txtEmpName.Text + "','" + txtShiftDate.Text + "',";
            SSQL = SSQL + " '" + txtShiftDate.Text + "','" + lblLeaveApply.Text + "','','','" + ddlLeaveType.SelectedValue + "','3',";
            SSQL = SSQL + " '" + txtFromTime.Text + "','" + txtToTime.Text + "',";
            SSQL = SSQL + " '" + txtTotHr.Text.Replace(':', '.') + "','" + Convert.ToDateTime(DateTime.Now).ToString("yyyy/MM/dd HH:mm") + "',";
            SSQL = SSQL + " '" + ddlLeaveType.SelectedValue + "','" + ddlShift.SelectedItem.Text + "')";

            objdata.RptEmployeeMultipleDetails(SSQL);

            //SSQL = "Insert Into ManAttn_Details(CompCode,LocCode,EmpNo,ExistingCode,Machine_No,EmpName,AttnStatus,AttnDate,";
            //SSQL = SSQL + "AttnDateStr,TimeIn,TimeOut,LogTimeIn,LogTimeOut,Enter_Date,UserName,ShiftWise,Shift,OTHrs,ManualStatus) Values(";
            //SSQL = SSQL + " '" + SessionCcode + "','" + SessionLcode + "','" + txtMachineID.Value + "','" + txtExistingCode.SelectedValue + "',";
            //SSQL = SSQL + " '" + txtMachineID.Value + "','" + txtEmpName.Text + "','" + ddlLeaveType.SelectedValue + "','" + txtShiftDate.Text + "',";
            //SSQL = SSQL + " '" + txtShiftDate.Text + "','" + txtFromTime.Text + "','" + txtToTime.Text + "',";
            //SSQL = SSQL + " '" + Convert.ToDateTime(txtShiftDate.Text).ToString("yyyy/MM/dd HH:mm") + "',";
            //SSQL = SSQL + " '" + Convert.ToDateTime(txtShiftDate.Text).ToString("yyyy/MM/dd HH:mm") + "',GetDate(), '" + SessionUserName + "',";
            //SSQL = SSQL + " '" + ddlShift.SelectedValue + "','" + ddlShiftType.SelectedItem.Text + "','" + txtOTHour.Text + "','1')";

            //objdata.RptEmployeeMultipleDetails(SSQL);


            TransactionNoGenerate Conversion_Fun = new TransactionNoGenerate();

            Conversion_Fun.Get_Working_Days_Save_DB(SessionCcode, SessionLcode, SessionUserName, txtMachineID.Value, txtShiftDate.Text, txtShiftDate.Text, "Manual");
        }
        catch (Exception ex)
        {

        }
    }

    protected void Manual_Leave_Mark()
    {
        try
        {
            if (chkMultiDateSelect.Checked == true)
            {
                DataTable DT_Day_Count = new DataTable();
                string Date = txtShiftDate.Text;
                string Emp_WH_Day = "";
                DataTable Emp_DS = new DataTable();

                SSQL = "Select * from Employee_Mst where CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "'";
                SSQL = SSQL + " And MachineID='" + txtExistingCode.SelectedValue + "'";
                Emp_DS = objdata.RptEmployeeMultipleDetails(SSQL);

                string holiday_Eligible = Emp_DS.Rows[0]["HolidayEligible"].ToString();

                DateTime da = Convert.ToDateTime(txtShiftDate.Text);
                string UploadMonth = da.ToString("MMMM");
                string UploadYear = da.Year.ToString();
                DataTable DT_WH_UP = new DataTable();

                SSQL = "Select * from Mstweekoff_Upload_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                SSQL = SSQL + " And EmpNo='" + txtExistingCode.SelectedValue + "' And Month='" + UploadMonth + "' And ";
                SSQL = SSQL + " Year ='" + UploadYear + "'";

                DT_WH_UP = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_WH_UP.Rows.Count != 0)
                {
                    Emp_WH_Day = DT_WH_UP.Rows[0]["Weekoff"].ToString();
                }
                else
                {
                    Emp_WH_Day = Emp_DS.Rows[0]["WeekOff"].ToString();
                }

                SSQL = " Select DATEDIFF(DAY, Convert(date,'" + txtShiftDate.Text + "',105),Convert(date, '" + txtToDate.Text + "', 105))+1 [DateCount]";

                DT_Day_Count = objdata.RptEmployeeMultipleDetails(SSQL);



                for (int k = 0; k < Convert.ToInt32(DT_Day_Count.Rows[0]["DateCount"].ToString()); k++)
                {
                    Date = Convert.ToDateTime(txtShiftDate.Text).AddDays(k).ToString("dd/MM/yyyy").ToString();

                    string Attn_Date_Day = DateTime.Parse(Date).DayOfWeek.ToString();
                    ErrFlag = false;
                    SSQL = "Select * from NFH_Mst where CONVERT(date,Datestr,103) >= CONVERT(date,'" + Date + "',103) and CONVERT(date,Datestr,103) <= CONVERT(date,'" + Date + "',103)";
                    SSQL += " And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";

                    DataTable NFH = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (NFH.Rows.Count > 0)
                    {
                        if (holiday_Eligible == "Yes")
                        {
                            ErrFlag = true;
                        }
                    }
                    else if (Emp_WH_Day.ToUpper() == Attn_Date_Day.ToUpper())
                    {
                        ErrFlag = true;
                    }

                    SSQL = " Select * from Leave_Register_Mst where EmpNo='" + txtExistingCode.SelectedValue + "' And LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And CONVERT(Date,'" + Date + "',103) between CONVERT(date,FromDate,103) And CONVERT(Date,ToDate,103) ";
                    SSQL = SSQL + " And CompCode='" + SessionCcode + "' And LeaveStatus='3' ";

                    DataTable LT = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (LT.Rows.Count > 0)
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('Leave is Already Apply for this Date...')", true);
                        ErrFlag = true;
                    }

                    if (Convert.ToDecimal(lblLeaveBal.Text) < 0)
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('No More Leaves,Check It...')", true);
                        ErrFlag = true;
                    }

                    if (!ErrFlag)
                    {
                        string LOP = "";
                        DataTable DT_ShortName_Leave = new DataTable();

                        SSQL = "Select ShortName from HR_Leavetype where LocCode='" + SessionLcode + "' and CompCode='" + SessionCcode + "' and ";
                        SSQL = SSQL + " LeaveType ='" + ddlLeaveType.SelectedValue + "'";

                        DT_ShortName_Leave = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_ShortName_Leave.Rows.Count > 0)
                        {
                            LOP = DT_ShortName_Leave.Rows[0]["ShortName"].ToString();
                        }

                        SSQL = "Insert into Leave_Register_Mst (CompCode,LocCode,Machine_Encrypt,Empno,ExistingCode,machine_no,EmpName,fromDate,ToDate,TotalDays,";
                        SSQL = SSQL + " LeaveType,LeaveDesc,LeaveStatus,From_Date_Dt,To_Date_Dt,LOP,LeaveDays,Reason,Appliedon)values('" + SessionCcode + "',";
                        SSQL = SSQL + " '" + SessionLcode + "','','" + txtExistingCode.SelectedValue + "','" + txtExistingCode.SelectedValue + "',";
                        SSQL = SSQL + " '" + txtExistingCode.SelectedValue + "','" + txtEmpName.Text + "','" + Date + "','" + Date + "','" + lblLeaveApply.Text + "',";
                        SSQL = SSQL + " '" + ddlLeaveType.SelectedValue + "','Manual Attendance','0',Convert(date,'" + txtShiftDate.Text + "',103),";
                        SSQL = SSQL + " Convert(date,'" + txtShiftDate.Text + "',103),'" + LOP + "','" + ddlShift.SelectedItem.Text + "',";
                        SSQL = SSQL + " 'Others','" + Convert.ToDateTime(DateTime.Now).ToString("dd/MM /yyyy") + "')";

                        objdata.RptEmployeeMultipleDetails(SSQL);

                        SSQL = "insert into Leave_History(CompCode,LocCode,Empno,ExistingCode,machine_no,machine_Encrypt,EmpName,FromDate,ToDate,TotalDays,";
                        SSQL = SSQL + " Appliedon) Values('" + SessionCcode + "','" + SessionLcode + "','" + txtExistingCode.SelectedValue + "',";
                        SSQL = SSQL + " '" + txtExistingCode.SelectedValue + "','" + txtExistingCode.SelectedValue + "','','" + txtEmpName.Text + "','" + Date + "',";
                        SSQL = SSQL + " '" + Date + "','" + lblLeaveApply.Text + "','" + Convert.ToDateTime(DateTime.Now).ToString("dd/MM/yyyy") + "')";

                        objdata.RptEmployeeMultipleDetails(SSQL);

                        if (ddlLeaveType.SelectedItem.Text == "Casual Leave")
                        {
                            SSQL = "Select * from CL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And EL_Year='" + ddlYear.SelectedValue + "' And EmpNo='" + txtExistingCode.SelectedValue + "' And ";
                            SSQL = SSQL + " Trans_Date_Str='" + Date + "' And Trans_Type <> 'Opening'";

                            dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (dt_Check.Rows.Count != 0)
                            {
                                SSQL = " Delete from CL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And EL_Year='" + ddlYear.SelectedValue + "' And EmpNo='" + txtExistingCode.SelectedValue + "' And ";
                                SSQL = SSQL + " Trans_Date_Str='" + Date + "' And Trans_Type <> 'Opening'";

                                objdata.RptEmployeeMultipleDetails(SSQL);

                            }
                            if (ddlLeaveType.SelectedValue == "Casual Leave")
                            {
                                //insert Ledger Trans OP
                                SSQL = "Insert Into CL_Credit_Ledger_Det(CompCode,LocCode,EL_Year,EmpNo,Trans_Type,Trans_Date,Trans_Date_Str,Add_Days,";
                                SSQL = SSQL + " Minus_Days) Values('" + SessionCcode + "','" + SessionLcode + "','" + ddlYear.SelectedValue + "',";
                                SSQL = SSQL + " '" + txtExistingCode.SelectedValue + "','Leave',Convert(Datetime,'" + Date + "',103),";
                                SSQL = SSQL + " '" + Date + "','0','" + lblLeaveApply.Text + "')";

                                objdata.RptEmployeeMultipleDetails(SSQL);
                            }

                        }
                        else if (ddlLeaveType.SelectedItem.Text == "Compensatory Off")
                        {
                            //DataTable dt_Check = new DataTable();

                            SSQL = "Select * from CF_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And EL_Year='" + ddlYear.SelectedItem.Text + "' And EmpNo='" + txtExistingCode.SelectedValue + "' ";
                            SSQL = SSQL + " And Trans_Date_Str='" + Date + "' And Trans_Type <> 'Opening'";

                            dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (dt_Check.Rows.Count != 0)
                            {
                                SSQL = "Delete from CF_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And EL_Year='" + ddlYear.SelectedItem.Text + "' And EmpNo='" + txtExistingCode.SelectedValue + "' ";
                                SSQL = SSQL + " And Trans_Date_Str='" + Date + "' And Trans_Type <> 'Opening'";

                                objdata.RptEmployeeMultipleDetails(SSQL);
                            }

                            if (ddlLeaveType.SelectedValue == "Compensatory Off")
                            {
                                //insert Ledger Trans OP
                                SSQL = "Insert Into CF_Credit_Ledger_Det(CompCode,LocCode,EL_Year,EmpNo,Trans_Type,Trans_Date,Trans_Date_Str,Add_Days,";
                                SSQL = SSQL + " Minus_Days) Values('" + SessionCcode + "','" + SessionLcode + "','" + ddlYear.SelectedItem.Text + "',";
                                SSQL = SSQL + " '" + txtExistingCode.SelectedValue + "','Leave',Convert(Datetime,'" + Date + "',103),";
                                SSQL = SSQL + " '" + Date + "','0','" + lblLeaveApply.Text + "')";

                                objdata.RptEmployeeMultipleDetails(SSQL);
                            }
                        }
                        else
                        {
                            DataTable DT_Fix = new DataTable();

                            SSQL = "Select fixed,ManualAttn from HR_Leavetype where LocCode='" + SessionLcode + "' and CompCode='" + SessionCcode + "' and ";
                            SSQL = SSQL + " LeaveType ='" + ddlLeaveType.SelectedValue + "'";

                            DT_Fix = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (ddlLeaveType.SelectedItem.Text == "Earned Leave" || ddlLeaveType.SelectedItem.Text == "ALW Leave" || ddlLeaveType.SelectedItem.Text == "LTA Leave")
                            {
                                SSQL = " Select * from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And EL_Year='" + ddlYear.SelectedValue + "' And EmpNo='" + txtExistingCode.SelectedValue + "' And ";
                                SSQL = SSQL + " Trans_Date_Str='" + Date + "' And Trans_Type <> 'Opening' and LeaveType='" + ddlLeaveType.SelectedValue + "' ";

                                dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);

                                if (dt_Check.Rows.Count != 0)
                                {
                                    SSQL = "Delete from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " And EL_Year='" + ddlYear.SelectedValue + "' And EmpNo='" + txtExistingCode.SelectedValue + "' And ";
                                    SSQL = SSQL + " Trans_Date_Str='" + Date + "' And Trans_Type <> 'Opening' and LeaveType='" + ddlLeaveType.SelectedValue + "' ";

                                    objdata.RptEmployeeMultipleDetails(SSQL);
                                }

                                //insert Earned Leave,ALW Leave, LTA Leave

                                SSQL = "Insert Into EL_Credit_Ledger_Det(CompCode,LocCode,EL_Year,EmpNo,Trans_Type,Trans_Date,Trans_Date_Str,";
                                SSQL = SSQL + " Add_Days,Minus_Days,LeaveType) Values('" + SessionCcode + "','" + SessionLcode + "','" + ddlYear.SelectedValue + "',";
                                SSQL = SSQL + " '" + txtExistingCode.SelectedValue + "','Leave',Convert(Datetime,'" + Date + "',103),'" + Date + "',";
                                SSQL = SSQL + " '0','" + lblLeaveApply.Text + "','" + ddlLeaveType.SelectedValue + "')";

                                objdata.RptEmployeeMultipleDetails(SSQL);
                            }
                        }

                        DataTable DT_NextDate = new DataTable();
                        DataTable DT_CurDate = new DataTable();

                        DT_CurDate = objdata.RptEmployeeMultipleDetails("Select format(DATEADD(DAY,0,CONVERT(date,'" + Date + "',105)),'yyyy/MM/dd')[CurDate]");
                        DT_NextDate = objdata.RptEmployeeMultipleDetails("Select format(DATEADD(DAY,1,CONVERT(date,'" + Date + "',105)),'yyyy/MM/dd')[NextDate]");

                        if (ddlShift.SelectedItem.Text == "Both")
                        {
                            //SSQL = "Delete from LogTime_IN where MachineID='" + txtMachineID.Value + "'";
                            //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            //SSQL = SSQL + " And TimeIN >='" + DT_CurDate.Rows[0]["CurDate"].ToString() + " " + "02:00" + "'";
                            //SSQL = SSQL + " And TimeIN <='" + DT_NextDate.Rows[0]["NextDate"].ToString() + " " + "02:00" + "'";

                            objdata.RptEmployeeMultipleDetails(SSQL);

                            //SSQL = "Delete from LogTime_OUT where MachineID='" + txtMachineID.Value + "'";
                            //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            //SSQL = SSQL + " And TimeOUT >='" + DT_CurDate.Rows[0]["CurDate"].ToString() + " " + "08:00" + "'";
                            //SSQL = SSQL + " And TimeOUT <='" + DT_NextDate.Rows[0]["NextDate"].ToString() + " " + "10:00" + "'";
                            //objdata.RptEmployeeMultipleDetails(SSQL);
                        }
                        else if (ddlShift.SelectedItem.Text == "First Half")
                        {
                            //SSQL = "Delete from LogTime_IN where MachineID='" + txtMachineID.Value + "'";
                            //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            //SSQL = SSQL + " And TimeIN >='" + DT_CurDate.Rows[0]["CurDate"].ToString() + " " + "02:00" + "'";
                            //SSQL = SSQL + " And TimeIN <='" + DT_NextDate.Rows[0]["NextDate"].ToString() + " " + "02:00" + "'";

                            //objdata.RptEmployeeMultipleDetails(SSQL);

                            DataTable DT_ShiftM = new DataTable();

                            SSQL = "Select Format(DATEADD(HOUR,4, StartTime),'HH:mm')[StartTime],StartIN_Days from Shift_Mst where LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And ShiftDesc ='" + ddlShiftType.SelectedItem.Text + "'";

                            DT_ShiftM = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_ShiftM.Rows.Count > 0)
                            {
                                txtFromTime.Text = DT_ShiftM.Rows[0]["StartTime"].ToString();

                                string Add_day = DT_ShiftM.Rows[0]["StartIN_Days"].ToString();

                                DateTime dtin = new DateTime();
                                string login = "";

                                dtin = Convert.ToDateTime(txtShiftDate.Text).AddDays(Convert.ToInt32(Add_day));
                                login = dtin.ToString("dd/MM/yyyy");
                                string logtimein = "";

                                DateTime TimeIN = new DateTime();

                                logtimein = login + " " + txtFromTime.Text;
                                TimeIN = Convert.ToDateTime(logtimein);


                                //SSQL = "Insert Into LogTime_IN(CompCode,LocCode,IPAddress,MachineID,TimeIN) Values( '" + SessionCcode + "',";
                                //SSQL = SSQL + " '" + SessionLcode + "','" + In_Machine_IP + "','" + txtMachineID.Value + "',";
                                //SSQL = SSQL + " '" + Convert.ToDateTime(TimeIN).ToString("yyyy/MM/dd HH:mm") + "')";

                                //objdata.RptEmployeeMultipleDetails(SSQL);

                                //SSQL = " Delete from LogTime_Days where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
                                //SSQL = SSQL + " And ExistingCode='" + txtMachineID.Value + "' ";
                                //SSQL = SSQL + " And CONVERT(date,Attn_Date,103) >= CONVERT(Date,'" + txtShiftDate.Text + "',103)";
                                //SSQL = SSQL + " And CONVERT(date,Attn_Date,103) <= CONVERT(Date,'" + txtShiftDate.Text + "',103)";

                                //objdata.RptEmployeeMultipleDetails(SSQL);
                            }
                        }
                        else if (ddlShift.SelectedItem.Text == "Second Half")
                        {
                            //SSQL = "Delete from LogTime_OUT where MachineID='" + txtMachineID.Value + "'";
                            //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            //SSQL = SSQL + " And TimeOUT >='" + DT_CurDate.Rows[0]["CurDate"].ToString() + " " + "08:00" + "'";
                            //SSQL = SSQL + " And TimeOUT <='" + DT_NextDate.Rows[0]["NextDate"].ToString() + " " + "10:00" + "'";
                            //objdata.RptEmployeeMultipleDetails(SSQL);

                            DataTable DT_ShiftM = new DataTable();

                            SSQL = "Select Format(DATEADD(HOUR,-4, EndTime),'HH:mm')[EndTime],EndIN_Days from Shift_Mst where LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And ShiftDesc ='" + ddlShiftType.SelectedItem.Text + "'";

                            DT_ShiftM = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_ShiftM.Rows.Count > 0)
                            {
                                txtToTime.Text = DT_ShiftM.Rows[0]["EndTime"].ToString();

                                string Add_day = DT_ShiftM.Rows[0]["EndIN_Days"].ToString();

                                DateTime dtOut = new DateTime();
                                string logOut = "";

                                dtOut = Convert.ToDateTime(Date).AddDays(Convert.ToInt32(Add_day));
                                logOut = dtOut.ToString("dd/MM/yyyy");
                                string logtimeout = "";

                                DateTime TimeOUT = new DateTime();

                                logtimeout = logOut + " " + txtToTime.Text;
                                TimeOUT = Convert.ToDateTime(logtimeout);


                                //SSQL = "Insert Into LogTime_OUT(CompCode,LocCode,IPAddress,MachineID,TimeOUT) Values ( '" + SessionCcode + "',";
                                //SSQL = SSQL + " '" + SessionLcode + "','" + Out_Machine_IP + "','" + txtMachineID.Value + "',";
                                //SSQL = SSQL + " '" + Convert.ToDateTime(TimeOUT).ToString("yyyy/MM/dd HH:mm") + "')";

                                //objdata.RptEmployeeMultipleDetails(SSQL);

                                //SSQL = " Delete from LogTime_Days where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
                                //SSQL = SSQL + " And ExistingCode='" + txtMachineID.Value + "' ";
                                //SSQL = SSQL + " And CONVERT(date,Attn_Date,103) >= CONVERT(Date,'" + txtShiftDate.Text + "',103)";
                                //SSQL = SSQL + " And CONVERT(date,Attn_Date,103) <= CONVERT(Date,'" + txtShiftDate.Text + "',103)";

                                //objdata.RptEmployeeMultipleDetails(SSQL);
                            }
                        }

                        SSQL = "Delete from ManAttn_Details where Machine_No='" + txtMachineID.Value + "' and AttnDate = '" + Date + "'";
                        objdata.RptEmployeeMultipleDetails(SSQL);

                        //Insert Manual Attn. Record

                        SSQL = "Insert Into ManAttn_Details(CompCode,LocCode,EmpNo,ExistingCode,Machine_No,EmpName,AttnStatus,AttnDate, AttnDateStr,TimeIn,TimeOut,LogTimeIn,";
                        SSQL = SSQL + " LogTimeOut,Enter_Date,UserName,ShiftWise,Shift,OTHrs,ManualStatus) Values( '" + SessionCcode + "','" + SessionLcode + "','" + txtMachineID.Value + "',";
                        SSQL = SSQL + " '" + txtExistingCode.SelectedValue + "','" + txtMachineID.Value + "','" + txtEmpName.Text + "','" + ddlLeaveType.SelectedValue + "',";
                        SSQL = SSQL + " '" + Date + "','" + Date + "','" + txtFromTime.Text + "','" + txtToTime.Text + "','" + Convert.ToDateTime(Date).ToString("yyyy/MM/dd HH:mm") + "',";
                        SSQL = SSQL + " '" + Convert.ToDateTime(Date).ToString("yyyy/MM/dd HH:mm") + "',GetDate(),'" + SessionUserName + "','" + ddlShift.SelectedValue + "',";
                        SSQL = SSQL + " '" + ddlShiftType.SelectedItem.Text + "','" + txtOTHour.Text + "','1')";

                        objdata.RptEmployeeMultipleDetails(SSQL);

                        if (ddlLeaveType.SelectedItem.Text == "Late Present")
                        {
                            DataTable DT_SOut = new DataTable();

                            SSQL = " Select cast(StartOUT_Days as int)[StartOut],cast(StartIN_Days as int)[StartIn] From Shift_Mst Where LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And CompCode='" + SessionCcode + "' And ShiftDesc='" + ddlShiftType.SelectedItem.Text + "'";

                            DT_SOut = objdata.RptEmployeeMultipleDetails(SSQL);

                            DateTime dtin = new DateTime();
                            string login = "";

                            DateTime dtout = new DateTime();
                            string logout = "";

                            if (DT_SOut.Rows.Count > 0)
                            {
                                dtin = Convert.ToDateTime(txtShiftDate.Text).AddDays(Convert.ToInt32(DT_SOut.Rows[0]["StartIn"].ToString()));
                                login = dtin.ToString("dd/MM/yyyy");

                                dtout = Convert.ToDateTime(txtToDate.Text).AddDays(Convert.ToInt32(DT_SOut.Rows[0]["StartOut"].ToString()));
                                logout = dtout.ToString("dd/MM/yyyy");
                            }
                            else
                            {
                                dtin = Convert.ToDateTime(txtShiftDate.Text);
                                login = dtin.ToString("dd/MM/yyyy");

                                dtout = Convert.ToDateTime(txtToDate.Text);
                                logout = dtout.ToString("dd/MM/yyyy");
                            }

                            //string SSQL; 

                            string logtimein = "";
                            string logtimeout = "";
                            DateTime TimeIN = new DateTime();
                            DateTime TimeOUT = new DateTime();

                            if (ddlLeaveType.SelectedItem.Text == "Absent")
                            {
                                logtimein = login + " " + "00:00";
                                logtimeout = logout + " " + "00:00";

                                TimeIN = Convert.ToDateTime(logtimein);
                                TimeOUT = Convert.ToDateTime(logtimeout);
                            }
                            else
                            {
                                logtimein = login + " " + txtFromTime.Text;
                                logtimeout = logout + " " + txtToTime.Text;

                                TimeIN = Convert.ToDateTime(logtimein);
                                TimeOUT = Convert.ToDateTime(logtimeout);
                            }

                            MachineID = txtMachineID.Value;

                            DataTable mDataSet = new DataTable();

                            //Get IP Address
                            SSQL = "";
                            SSQL = "Select * from IPAddress_Mst where CompCode = '" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                            mDataSet = objdata.RptEmployeeMultipleDetails(SSQL);

                            for (int i = 0; i < mDataSet.Rows.Count; i++)
                            {
                                if (mDataSet.Rows[i]["IPMode"].ToString().ToUpper() == ("IN"))
                                    In_Machine_IP = mDataSet.Rows[i]["IPAddress"].ToString();

                                if (mDataSet.Rows[i]["IPMode"].ToString().ToUpper() == ("OUT"))
                                    Out_Machine_IP = mDataSet.Rows[i]["IPAddress"].ToString();
                            }


                            //Insert LogTime_IN
                            //SSQL = "Insert Into LogTime_IN(CompCode,LocCode,IPAddress,MachineID,TimeIN) Values( '" + SessionCcode + "','" + SessionLcode + "',";
                            //SSQL = SSQL + " '" + In_Machine_IP + "','" + txtMachineID.Value + "','" + Convert.ToDateTime(TimeIN).ToString("yyyy/MM/dd HH:mm") + "')";

                            //objdata.RptEmployeeMultipleDetails(SSQL);


                            //////Insert LogTime_OUT
                            //SSQL = "Insert Into LogTime_OUT(CompCode,LocCode,IPAddress,MachineID,TimeOUT) Values ( '" + SessionCcode + "','" + SessionLcode + "',";
                            //SSQL = SSQL + " '" + Out_Machine_IP + "','" + txtMachineID.Value + "','" + Convert.ToDateTime(TimeOUT).ToString("yyyy/MM/dd HH:mm") + "')";

                            objdata.RptEmployeeMultipleDetails(SSQL);

                        }

                        //Get_Working_Days_Save_DB(txtMachineID.Value, Date, Date);

                        //TransactionNoGenerate Conversion_Fun = new TransactionNoGenerate();

                        //Conversion_Fun.Get_Working_Days_Save_DB(SessionCcode, SessionLcode, SessionUserName, txtMachineID.Value, Date, Date, "Manual");
                    }
                }
            }
            else
            {
                SSQL = " Select * from Leave_Register_Mst where EmpNo='" + txtExistingCode.SelectedValue + "' And CONVERT(Date,'" + txtShiftDate.Text + "',103) between CONVERT(date,FromDate,103) And CONVERT(Date,ToDate,103)";
                SSQL += " And LocCode='" + SessionLcode + "' And CompCode='" + SessionCcode + "' And LeaveStatus='3' ";
                DataTable LT = objdata.RptEmployeeMultipleDetails(SSQL);
                if (LT.Rows.Count > 0)
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('Leave is Already Apply for this Date...')", true);
                    ErrFlag = true;
                }

                if (Convert.ToDecimal(lblLeaveBal.Text) < 0)
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('No More Leaves,Check It...')", true);
                    ErrFlag = true;
                }

                if (!ErrFlag)
                {
                    string LOP = "";
                    DataTable DT_ShortName_Leave = new DataTable();

                    SSQL = "Select ShortName from HR_Leavetype where LocCode='" + SessionLcode + "' and CompCode='" + SessionCcode + "' and ";
                    SSQL = SSQL + " LeaveType ='" + ddlLeaveType.SelectedValue + "'";

                    DT_ShortName_Leave = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_ShortName_Leave.Rows.Count > 0)
                    {
                        LOP = DT_ShortName_Leave.Rows[0]["ShortName"].ToString();
                    }

                    SSQL = "Insert into Leave_Register_Mst (CompCode,LocCode,Empno,ExistingCode,machine_no,Machine_Encrypt,EmpName,fromDate,ToDate,TotalDays,";
                    SSQL = SSQL + " LeaveType,LeaveDesc,LeaveStatus,From_Date_Dt,To_Date_Dt,LOP,LeaveDays,Reason,Appliedon)values('" + SessionCcode + "',";
                    SSQL = SSQL + " '" + SessionLcode + "','" + txtExistingCode.SelectedValue + "','" + txtExistingCode.SelectedValue + "',";
                    SSQL = SSQL + " '" + txtExistingCode.SelectedValue + "','',";
                    SSQL = SSQL + " '" + txtEmpName.Text + "','" + txtShiftDate.Text + "' ,'" + txtShiftDate.Text + "','" + lblLeaveApply.Text + "',";
                    SSQL = SSQL + " '" + ddlLeaveType.SelectedValue + "','Manual Attendance','0',Convert(date,'" + txtShiftDate.Text + "',103),";
                    SSQL = SSQL + " Convert(date,'" + txtShiftDate.Text + "',103),'" + LOP + "','" + ddlShift.SelectedItem.Text + "',";
                    SSQL = SSQL + " 'Others','" + Convert.ToDateTime(DateTime.Now).ToString("dd/MM /yyyy") + "')";

                    objdata.RptEmployeeMultipleDetails(SSQL);

                    SSQL = "";
                    SSQL = "insert into Leave_History(CompCode,LocCode,Empno,ExistingCode,machine_no,machine_Encrypt,EmpName,FromDate,ToDate,TotalDays,Appliedon)";
                    SSQL = SSQL + " values('" + SessionCcode + "','" + SessionLcode + "','" + txtExistingCode.SelectedValue + "',";
                    SSQL = SSQL + " '" + txtExistingCode.SelectedValue + "','" + txtExistingCode.SelectedValue + "','','" + txtEmpName.Text + "',";
                    SSQL = SSQL + " '" + txtShiftDate.Text + "','" + txtShiftDate.Text + "','" + lblLeaveApply.Text + "',";
                    SSQL = SSQL + " '" + Convert.ToDateTime(DateTime.Now).ToString("dd/MM/yyyy") + "')";

                    objdata.RptEmployeeMultipleDetails(SSQL);

                    if (ddlLeaveType.SelectedItem.Text == "Casual Leave")
                    {
                        SSQL = "Select * from CL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And EL_Year='" + ddlYear.SelectedValue + "' And EmpNo='" + txtExistingCode.SelectedValue + "' And Trans_Date_Str='" + txtShiftDate.Text + "'";
                        SSQL = SSQL + " And Trans_Type <> 'Opening'";
                        dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (dt_Check.Rows.Count != 0)
                        {
                            SSQL = "Delete from CL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And EL_Year='" + ddlYear.SelectedValue + "' And EmpNo='" + txtExistingCode.SelectedValue + "' And Trans_Date_Str='" + txtShiftDate.Text + "'";
                            SSQL = SSQL + " And Trans_Type <> 'Opening'";
                            objdata.RptEmployeeMultipleDetails(SSQL);
                        }
                        if (ddlLeaveType.SelectedValue == "Casual Leave")
                        {
                            //insert Ledger Trans OP
                            SSQL = "Insert Into CL_Credit_Ledger_Det(CompCode,LocCode,EL_Year,EmpNo,Trans_Type,Trans_Date,Trans_Date_Str,Add_Days,Minus_Days) Values('" + SessionCcode + "',";
                            SSQL = SSQL + " '" + SessionLcode + "','" + ddlYear.SelectedValue + "','" + txtExistingCode.SelectedValue + "','Leave',Convert(Datetime,'" + txtShiftDate.Text + "',103),";
                            SSQL = SSQL + " '" + txtShiftDate.Text + "','0','" + lblLeaveApply.Text + "')";
                            objdata.RptEmployeeMultipleDetails(SSQL);
                        }

                    }
                    else if (ddlLeaveType.SelectedItem.Text == "Compensatory Off")
                    {
                        //DataTable dt_Check = new DataTable();

                        SSQL = "Select * from CF_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And EL_Year='" + ddlYear.SelectedItem.Text + "' And EmpNo='" + txtExistingCode.SelectedValue + "' ";
                        SSQL = SSQL + " And Trans_Date_Str='" + txtShiftDate.Text + "' And Trans_Type <> 'Opening'";

                        dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (dt_Check.Rows.Count != 0)
                        {
                            SSQL = "Delete from CF_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And EL_Year='" + ddlYear.SelectedItem.Text + "' And EmpNo='" + txtExistingCode.SelectedValue + "' ";
                            SSQL = SSQL + " And Trans_Date_Str='" + txtShiftDate.Text + "' And Trans_Type <> 'Opening'";

                            objdata.RptEmployeeMultipleDetails(SSQL);
                        }

                        if (ddlLeaveType.SelectedValue == "Compensatory Off")
                        {
                            //insert Ledger Trans OP
                            SSQL = "Insert Into CF_Credit_Ledger_Det(CompCode,LocCode,EL_Year,EmpNo,Trans_Type,Trans_Date,Trans_Date_Str,Add_Days,";
                            SSQL = SSQL + " Minus_Days) Values('" + SessionCcode + "','" + SessionLcode + "','" + ddlYear.SelectedItem.Text + "',";
                            SSQL = SSQL + " '" + txtExistingCode.SelectedValue + "','Leave',Convert(Datetime,'" + txtShiftDate.Text + "',103),";
                            SSQL = SSQL + " '" + txtShiftDate.Text + "','0','" + lblLeaveApply.Text + "')";

                            objdata.RptEmployeeMultipleDetails(SSQL);
                        }
                    }
                    else
                    {
                        DataTable DT_Fix = new DataTable();

                        SSQL = "Select fixed,ManualAttn from HR_Leavetype where LocCode='" + SessionLcode + "' and CompCode='" + SessionCcode + "' and ";
                        SSQL = SSQL + " LeaveType ='" + ddlLeaveType.SelectedValue + "'";

                        DT_Fix = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (ddlLeaveType.SelectedItem.Text == "Earned Leave" || ddlLeaveType.SelectedItem.Text == "ALW Leave" || ddlLeaveType.SelectedItem.Text == "LTA Leave")
                        {
                            SSQL = "Select * from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And EL_Year='" + ddlYear.SelectedValue + "' And EmpNo='" + txtExistingCode.SelectedValue + "' And Trans_Date_Str='" + txtShiftDate.Text + "'";
                            SSQL = SSQL + " And Trans_Type <> 'Opening' and LeaveType='" + ddlLeaveType.SelectedValue + "'";

                            dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (dt_Check.Rows.Count != 0)
                            {
                                SSQL = "Delete from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And EL_Year='" + ddlYear.SelectedValue + "' And EmpNo='" + txtExistingCode.SelectedValue + "' And Trans_Date_Str='" + txtShiftDate.Text + "'";
                                SSQL = SSQL + " And Trans_Type <> 'Opening' and LeaveType='" + ddlLeaveType.SelectedValue + "' ";
                                objdata.RptEmployeeMultipleDetails(SSQL);
                            }

                            //insert Ledger Trans OP
                            SSQL = "Insert Into EL_Credit_Ledger_Det(CompCode,LocCode,EL_Year,EmpNo,Trans_Type,Trans_Date,Trans_Date_Str,";
                            SSQL = SSQL + " Add_Days,Minus_Days,LeaveType) Values('" + SessionCcode + "','" + SessionLcode + "','" + ddlYear.SelectedValue + "',";
                            SSQL = SSQL + " '" + txtExistingCode.SelectedValue + "','Leave',Convert(Datetime,'" + txtShiftDate.Text + "',103),'" + txtShiftDate.Text + "',";
                            SSQL = SSQL + " '0','" + lblLeaveApply.Text + "','" + ddlLeaveType.SelectedValue + "')";
                            objdata.RptEmployeeMultipleDetails(SSQL);
                        }
                    }

                    DataTable DT_NextDate = new DataTable();
                    DataTable DT_CurDate = new DataTable();



                    DT_CurDate = objdata.RptEmployeeMultipleDetails("Select format(DATEADD(DAY,0,CONVERT(date,'" + txtShiftDate.Text + "',105)),'yyyy/MM/dd')[CurDate]");
                    DT_NextDate = objdata.RptEmployeeMultipleDetails("Select format(DATEADD(DAY,1,CONVERT(date,'" + txtShiftDate.Text + "',105)),'yyyy/MM/dd')[NextDate]");

                    if (ddlShift.SelectedItem.Text == "Both" || txtFromTime.Text == "")
                    {
                        //SSQL = "Delete from LogTime_IN where MachineID='" + txtMachineID.Value + "'";
                        //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        //SSQL = SSQL + " And TimeIN >='" + DT_CurDate.Rows[0]["CurDate"].ToString() + " " + "02:00" + "'";
                        //SSQL = SSQL + " And TimeIN <='" + DT_NextDate.Rows[0]["NextDate"].ToString() + " " + "02:00" + "'";

                        //objdata.RptEmployeeMultipleDetails(SSQL);

                        //SSQL = "Delete from LogTime_OUT where MachineID='" + txtMachineID.Value + "'";
                        //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        //SSQL = SSQL + " And TimeOUT >='" + DT_CurDate.Rows[0]["CurDate"].ToString() + " " + "08:00" + "'";
                        //SSQL = SSQL + " And TimeOUT <='" + DT_NextDate.Rows[0]["NextDate"].ToString() + " " + "10:00" + "'";
                        //objdata.RptEmployeeMultipleDetails(SSQL);
                    }
                    else if (ddlShift.SelectedItem.Text == "First Half")
                    {
                        //SSQL = "Delete from LogTime_IN where MachineID='" + txtMachineID.Value + "'";
                        //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        //SSQL = SSQL + " And TimeIN >='" + DT_CurDate.Rows[0]["CurDate"].ToString() + " " + "02:00" + "'";
                        //SSQL = SSQL + " And TimeIN <='" + DT_NextDate.Rows[0]["NextDate"].ToString() + " " + "02:00" + "'";

                        //objdata.RptEmployeeMultipleDetails(SSQL);

                        //SSQL = "Delete from LogTime_OUT where MachineID='" + txtMachineID.Value + "'";
                        //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        //SSQL = SSQL + " And TimeOUT >='" + DT_CurDate.Rows[0]["CurDate"].ToString() + " " + "08:00" + "'";
                        //SSQL = SSQL + " And TimeOUT <='" + DT_NextDate.Rows[0]["NextDate"].ToString() + " " + "10:00" + "'";
                        //objdata.RptEmployeeMultipleDetails(SSQL);

                        DataTable DT_ShiftM = new DataTable();

                        if (ddlShiftType.SelectedItem.Text == "SHIFT3")
                        {
                            SSQL = "Select Format(DATEADD(HOUR,3, StartTime),'HH')+':'+Format(DATEADD(MINUTE,30, StartTime),'mm')[StartTime],EndTime, ";
                            SSQL = SSQL + " StartIN_Days From Shift_Mst where LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And ShiftDesc ='" + ddlShiftType.SelectedItem.Text + "'";

                        }
                        else
                        {
                            SSQL = "Select Format(DATEADD(HOUR,4, StartTime),'HH:mm')[StartTime],EndTime,StartIN_Days ";
                            SSQL = SSQL + " from Shift_Mst where LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And ShiftDesc ='" + ddlShiftType.SelectedItem.Text + "'";
                        }

                        DT_ShiftM = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_ShiftM.Rows.Count > 0)
                        {
                            txtFromTime.Text = DT_ShiftM.Rows[0]["StartTime"].ToString();
                            txtToTime.Text = DT_ShiftM.Rows[0]["EndTime"].ToString();

                            string Add_day = DT_ShiftM.Rows[0]["StartIN_Days"].ToString();

                            DateTime dtin = new DateTime();
                            string login = "";

                            dtin = Convert.ToDateTime(txtShiftDate.Text).AddDays(Convert.ToInt32(Add_day));
                            login = dtin.ToString("dd/MM/yyyy");
                            string logtimein = "";

                            DateTime TimeIN = new DateTime();

                            logtimein = login + " " + txtFromTime.Text;
                            TimeIN = Convert.ToDateTime(logtimein);


                            //SSQL = "Insert Into LogTime_IN(CompCode,LocCode,IPAddress,MachineID,TimeIN) Values( '" + SessionCcode + "',";
                            //SSQL = SSQL + " '" + SessionLcode + "','" + In_Machine_IP + "','" + txtMachineID.Value + "',";
                            //SSQL = SSQL + " '" + Convert.ToDateTime(TimeIN).ToString("yyyy/MM/dd HH:mm") + "')";

                            //objdata.RptEmployeeMultipleDetails(SSQL);

                            //SSQL = " Delete from LogTime_Days where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
                            //SSQL = SSQL + " And ExistingCode='" + txtMachineID.Value + "' ";
                            //SSQL = SSQL + " And CONVERT(date,Attn_Date,103) >= CONVERT(Date,'" + txtShiftDate.Text + "',103)";
                            //SSQL = SSQL + " And CONVERT(date,Attn_Date,103) <= CONVERT(Date,'" + txtShiftDate.Text + "',103)";

                            //objdata.RptEmployeeMultipleDetails(SSQL);
                        }
                    }
                    else if (ddlShift.SelectedItem.Text == "Second Half")
                    {

                        //SSQL = "Delete from LogTime_IN where MachineID='" + txtMachineID.Value + "'";
                        //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        //SSQL = SSQL + " And TimeIN >='" + DT_CurDate.Rows[0]["CurDate"].ToString() + " " + "02:00" + "'";
                        //SSQL = SSQL + " And TimeIN <='" + DT_NextDate.Rows[0]["NextDate"].ToString() + " " + "02:00" + "'";

                        //objdata.RptEmployeeMultipleDetails(SSQL);

                        //SSQL = "Delete from LogTime_OUT where MachineID='" + txtMachineID.Value + "'";
                        //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        //SSQL = SSQL + " And TimeOUT >='" + DT_CurDate.Rows[0]["CurDate"].ToString() + " " + "08:00" + "'";
                        //SSQL = SSQL + " And TimeOUT <='" + DT_NextDate.Rows[0]["NextDate"].ToString() + " " + "10:00" + "'";
                        //objdata.RptEmployeeMultipleDetails(SSQL);

                        DataTable DT_ShiftM = new DataTable();
                        if (ddlShiftType.SelectedItem.Text == "SHIFT3")
                        {
                            SSQL = "Select StartTime,Format(DATEADD(HOUR,-4, EndTime),'HH')+':'+Format(DATEADD(MINUTE,-30, EndTime),'mm')[EndTime], ";
                            SSQL = SSQL + " EndIN_Days From Shift_Mst where LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And ShiftDesc ='" + ddlShiftType.SelectedItem.Text + "'";

                        }
                        else
                        {
                            SSQL = "Select StartTime,Format(DATEADD(HOUR,-4, EndTime),'HH:mm')[EndTime],EndIN_Days from Shift_Mst ";
                            SSQL = SSQL + " Where LocCode='" + SessionLcode + "'  And ShiftDesc ='" + ddlShiftType.SelectedItem.Text + "'";
                        }

                        DT_ShiftM = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_ShiftM.Rows.Count > 0)
                        {
                            txtFromTime.Text = DT_ShiftM.Rows[0]["StartTime"].ToString();
                            txtToTime.Text = DT_ShiftM.Rows[0]["EndTime"].ToString();

                            string Add_day = DT_ShiftM.Rows[0]["EndIN_Days"].ToString();

                            DateTime dtOut = new DateTime();
                            string logOut = "";

                            dtOut = Convert.ToDateTime(txtShiftDate.Text).AddDays(Convert.ToInt32(Add_day));
                            logOut = dtOut.ToString("dd/MM/yyyy");
                            string logtimeout = "";

                            DateTime TimeOUT = new DateTime();

                            logtimeout = logOut + " " + txtToTime.Text;
                            TimeOUT = Convert.ToDateTime(logtimeout);


                            //SSQL = "Insert Into LogTime_OUT(CompCode,LocCode,IPAddress,MachineID,TimeOUT) Values ( '" + SessionCcode + "',";
                            //SSQL = SSQL + " '" + SessionLcode + "','" + Out_Machine_IP + "','" + txtMachineID.Value + "',";
                            //SSQL = SSQL + " '" + Convert.ToDateTime(TimeOUT).ToString("yyyy/MM/dd HH:mm") + "')";

                            //objdata.RptEmployeeMultipleDetails(SSQL);

                            //SSQL = " Delete from LogTime_Days where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
                            //SSQL = SSQL + " And ExistingCode='" + txtMachineID.Value + "' ";
                            //SSQL = SSQL + " And CONVERT(date,Attn_Date,103) >= CONVERT(Date,'" + txtShiftDate.Text + "',103)";
                            //SSQL = SSQL + " And CONVERT(date,Attn_Date,103) <= CONVERT(Date,'" + txtShiftDate.Text + "',103)";

                            //objdata.RptEmployeeMultipleDetails(SSQL);
                        }
                    }

                    SSQL = "Delete from ManAttn_Details where Machine_No='" + txtMachineID.Value + "' and AttnDate = '" + txtShiftDate.Text + "'";
                    objdata.RptEmployeeMultipleDetails(SSQL);

                    //Insert Manual Attn. Record
                    SSQL = "Insert Into ManAttn_Details(CompCode,LocCode,EmpNo,ExistingCode,Machine_No,EmpName,AttnStatus,AttnDate,AttnDateStr,";
                    SSQL = SSQL + " TimeIn,TimeOut,LogTimeIn,LogTimeOut,Enter_Date,UserName,ShiftWise,Shift,OTHrs,ManualStatus) Values( '" + SessionCcode + "',";
                    SSQL = SSQL + " '" + SessionLcode + "','" + txtMachineID.Value + "','" + txtExistingCode.SelectedValue + "',";
                    SSQL = SSQL + " '" + txtMachineID.Value + "','" + txtEmpName.Text + "','" + ddlLeaveType.SelectedValue + "',";
                    SSQL = SSQL + " '" + txtShiftDate.Text + "','" + txtShiftDate.Text + "','" + txtFromTime.Text + "','" + txtToTime.Text + "',";
                    SSQL = SSQL + " '" + Convert.ToDateTime(txtShiftDate.Text).ToString("yyyy/MM/dd HH:mm") + "',";
                    SSQL = SSQL + " '" + Convert.ToDateTime(txtShiftDate.Text).ToString("yyyy/MM/dd HH:mm") + "',";
                    SSQL = SSQL + " GetDate(),'" + SessionUserName + "','" + ddlShift.SelectedValue + "','" + ddlShiftType.SelectedItem.Text + "',";
                    SSQL = SSQL + " '" + txtOTHour.Text + "','1')";

                    objdata.RptEmployeeMultipleDetails(SSQL);


                    if (ddlLeaveType.SelectedItem.Text == "Late Present")
                    {
                        DataTable DT_SOut = new DataTable();

                        SSQL = "Select cast(StartOUT_Days as int)[StartOut],cast(StartIN_Days as int)[StartIn] From Shift_Mst ";
                        SSQL = SSQL + " Where LocCode='" + SessionLcode + "' and CompCode='" + SessionCcode + "' ";
                        SSQL = SSQL + " And ShiftDesc='" + ddlShiftType.SelectedItem.Text + "'";

                        DT_SOut = objdata.RptEmployeeMultipleDetails(SSQL);

                        DateTime dtin = new DateTime();
                        string login = "";

                        DateTime dtout = new DateTime();
                        string logout = "";

                        if (DT_SOut.Rows.Count > 0)
                        {
                            dtin = Convert.ToDateTime(txtShiftDate.Text).AddDays(Convert.ToInt32(DT_SOut.Rows[0]["StartIn"].ToString()));
                            login = dtin.ToString("dd/MM/yyyy");

                            dtout = Convert.ToDateTime(txtToDate.Text).AddDays(Convert.ToInt32(DT_SOut.Rows[0]["StartOut"].ToString()));
                            logout = dtout.ToString("dd/MM/yyyy");

                        }

                        else
                        {
                            dtin = Convert.ToDateTime(txtShiftDate.Text);
                            login = dtin.ToString("dd/MM/yyyy");

                            dtout = Convert.ToDateTime(txtToDate.Text);
                            logout = dtout.ToString("dd/MM/yyyy");
                        }

                        //string SSQL; 

                        string logtimein = "";
                        string logtimeout = "";
                        DateTime TimeIN = new DateTime();
                        DateTime TimeOUT = new DateTime();

                        if (ddlLeaveType.SelectedItem.Text == "Absent")
                        {
                            logtimein = login + " " + "00:00";
                            logtimeout = logout + " " + "00:00";

                            TimeIN = Convert.ToDateTime(logtimein);
                            TimeOUT = Convert.ToDateTime(logtimeout);
                        }
                        else
                        {
                            logtimein = login + " " + txtFromTime.Text;
                            logtimeout = logout + " " + txtToTime.Text;

                            TimeIN = Convert.ToDateTime(logtimein);
                            TimeOUT = Convert.ToDateTime(logtimeout);
                        }

                        MachineID = txtMachineID.Value;

                        DataTable mDataSet = new DataTable();

                        //Get IP Address
                        SSQL = "";
                        SSQL = "Select * from IPAddress_Mst where CompCode = '" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                        mDataSet = objdata.RptEmployeeMultipleDetails(SSQL);
                        for (int i = 0; i < mDataSet.Rows.Count; i++)
                        {
                            if (mDataSet.Rows[i]["IPMode"].ToString().ToUpper() == ("IN"))
                                In_Machine_IP = mDataSet.Rows[i]["IPAddress"].ToString();

                            if (mDataSet.Rows[i]["IPMode"].ToString().ToUpper() == ("OUT"))
                                Out_Machine_IP = mDataSet.Rows[i]["IPAddress"].ToString();

                        }


                        //Insert LogTime_IN
                        //SSQL = "Insert Into LogTime_IN(CompCode,LocCode,IPAddress,MachineID,TimeIN) Values( '" + SessionCcode + "','" + SessionLcode + "',";
                        //SSQL = SSQL + " '" + In_Machine_IP + "','" + txtMachineID.Value + "','" + Convert.ToDateTime(TimeIN).ToString("yyyy/MM/dd HH:mm") + "')";

                        //objdata.RptEmployeeMultipleDetails(SSQL);


                        //////Insert LogTime_OUT
                        //SSQL = "Insert Into LogTime_OUT(CompCode,LocCode,IPAddress,MachineID,TimeOUT) Values ( '" + SessionCcode + "','" + SessionLcode + "',";
                        //SSQL = SSQL + " '" + Out_Machine_IP + "','" + txtMachineID.Value + "','" + Convert.ToDateTime(TimeOUT).ToString("yyyy/MM/dd HH:mm") + "')";

                        //objdata.RptEmployeeMultipleDetails(SSQL);

                    }

                    //Get_Working_Days_Save_DB(txtMachineID.Value, txtShiftDate.Text, txtShiftDate.Text);

                    //TransactionNoGenerate Conversion_Fun = new TransactionNoGenerate();

                    //Conversion_Fun.Get_Working_Days_Save_DB(SessionCcode, SessionLcode, SessionUserName, txtMachineID.Value, txtShiftDate.Text, txtToDate.Text, "Manual");
                }
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        Clear_All_Field();
        ddlLeaveType_SelectedIndexChanged(sender, e);
    }

    private void Clear_All_Field()
    {
        //txtMachineID.Value = "";
        //txtEmpName.Text = "";
        //txtDepartment.Text = "";
        //txtExistingCode.SelectedValue = "-Select-";
        RdbShiftWise.SelectedValue = "1";

        //if (RdbShiftWise.SelectedValue == "2")
        //{
        //    div_ShiftType.Visible = false;
        //    div_ShiftDate.Visible = false;
        //    Panel1.Visible = true;
        //}
        //else
        //{
        //    div_ShiftType.Visible = true;
        //    div_ShiftDate.Visible = true;
        //    Panel1.Visible = false;
        //}

        ddlShiftType.SelectedValue = "-Select-";
        txtShiftDate.Text = "";
        txtOTHour.Text = "";
        //ddlFromTime.SelectItem.text = "";
        //txtToTime.Text = ""; txtShiftDate.Text = "";
        //txtOUTDate.Text = "";
        ddlLeaveType.ClearSelection();
        lblAvailBal.Text = "";
        lblLeaveApply.Text = "";
        lblLeaveBal.Text = "1.00";
        txtFromTime.Text = "";
        txtToTime.Text = "";
        txtTotHr.Text = "";
        //txtODFTime.ClearSelection();
        //txtODTTime.ClearSelection();
        //txttolhrs.Text = "";

        btnSave.Text = "Save";
    }

    protected void GridEditEnquiryClick(object sender, CommandEventArgs e)
    {
        string query;
        DataTable DT = new DataTable();

        query = "Select * from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        query = query + " And EmpNo='" + e.CommandName.ToString() + "'";
        DT = objdata.RptEmployeeMultipleDetails(query);

        if (DT.Rows.Count != 0)
        {
            txtExistingCode.SelectedValue = DT.Rows[0]["ExistingCode"].ToString();
            txtEmpName.Text = DT.Rows[0]["FirstName"].ToString();
            txtDepartment.Text = DT.Rows[0]["DeptName"].ToString();
            txtMachineID.Value = DT.Rows[0]["MachineID"].ToString();
        }
        else
        {
            txtExistingCode.SelectedValue = "-Select-";
            txtEmpName.Text = "";
            txtDepartment.Text = "";
            txtMachineID.Value = "";
        }
    }
    protected void chkapproval_CheckedChanged(object sender, EventArgs e)
    {
        if (chkapproval.Checked == true)
        {
            chkPending.Checked = false;
        }
        Load_Data_EmpDet();
    }
    protected void chkPending_CheckedChanged(object sender, EventArgs e)
    {
        if (chkPending.Checked == true)
        {
            chkapproval.Checked = false;

        }
        Load_Data_EmpDet();
    }


    private void Load_Data_EmpDet()
    {

        string TableName;
        if (chkapproval.Checked == true)
        {
            TableName = "Employee_Mst";
        }
        else
        {
            TableName = "Employee_Mst_New_Emp";
        }


        string query = "";
        DataTable DT = new DataTable();

        //Repeater1.DataSource = DT;
        //Repeater1.DataBind();

        txtExistingCode.Items.Clear();
        query = "Select ExistingCode,(ExistingCode+' -> '+FirstName) as Emp from " + TableName + " where CompCode='" + SessionCcode + "' And ";
        query = query + " LocCode ='" + SessionLcode + "' And IsActive='Yes'";

        DT = objdata.RptEmployeeMultipleDetails(query);
        txtExistingCode.DataSource = DT;
        DataRow dr = DT.NewRow();
        dr["ExistingCode"] = "-Select-";
        dr["Emp"] = "-Select-";
        DT.Rows.InsertAt(dr, 0);
        txtExistingCode.DataTextField = "Emp";
        txtExistingCode.DataValueField = "ExistingCode";
        txtExistingCode.DataBind();
    }

    protected void txtExistingCode_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string query;
            DataTable DT = new DataTable();
            string TableName;

            DataTable DT_Empty = new DataTable();

            rptDays.DataSource = DT_Empty;
            rptDays.DataBind();


            if (chkapproval.Checked == true)
            {
                TableName = "Employee_Mst";
            }
            else
            {
                TableName = "Employee_Mst_New_Emp";
            }

            if (txtExistingCode.SelectedItem.Text != "-Select-")
            {
                query = "Select EmpNo,FirstName,DeptName,WeekOff from " + TableName + " where CompCode='" + SessionCcode + "' ";
                query = query + " And LocCode='" + SessionLcode + "' And ExistingCode='" + txtExistingCode.SelectedValue + "'";

                DT = objdata.RptEmployeeMultipleDetails(query);

                if (DT.Rows.Count != 0)
                {

                    txtMachineID.Value = DT.Rows[0]["EmpNo"].ToString();
                    txtEmpName.Text = DT.Rows[0]["FirstName"].ToString();
                    txtDepartment.Text = DT.Rows[0]["DeptName"].ToString();
                    hfWeekoff.Value = DT.Rows[0]["WeekOff"].ToString();
                }
                else
                {
                    txtExistingCode.SelectedValue = "-Select-";
                    txtEmpName.Text = "";
                    txtDepartment.Text = "";
                    txtMachineID.Value = "";
                    hfWeekoff.Value = "";
                }
            }
            else
            {
                txtExistingCode.SelectedValue = "-Select-";
                txtEmpName.Text = "";
                txtDepartment.Text = "";
                txtMachineID.Value = "";
                hfWeekoff.Value = "";
            }

            txtShiftDate_OnTextChanged(sender, e);
            ddlMonth_SelectedIndexChanged(sender, e);

            if (txtExistingCode.SelectedItem.Text != "-Select-")
            {
                pnlAttn.Visible = true;
            }
            else
            {
                pnlAttn.Visible = false;
            }
        }
        catch (Exception ex)
        {

        }
    }

    private static string UTF8Encryption_OLD(string password)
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


    private static string UTF8Decryption(string encryptpwd)
    {
        string decryptpwd = string.Empty;
        UTF8Encoding encodepwd = new UTF8Encoding();
        Decoder Decode = encodepwd.GetDecoder();
        byte[] todecode_byte = Convert.FromBase64String(encryptpwd);
        int charCount = Decode.GetCharCount(todecode_byte, 0, todecode_byte.Length);
        char[] decoded_char = new char[charCount];
        Decode.GetChars(todecode_byte, 0, todecode_byte.Length, decoded_char, 0);
        decryptpwd = new String(decoded_char);
        return decryptpwd;
    }



    public void Get_Working_Days_Save_DB_03072023(string Get_Machine_ID, string Get_Punching_Date1, string Get_Punching_Date2)
    {
        DateTime Date1 = Convert.ToDateTime(Get_Punching_Date1);
        DateTime Date2 = Convert.ToDateTime(Get_Punching_Date2);

        int daycount = (int)((Date2 - Date1).TotalDays);
        int daysAdded = daycount + 1;

        int intI;
        int intK;
        int intCol;
        string Fin_Year = "";
        string Months_Full_Str = "";
        string Date_Col_Str = "";
        int Month_Int = 1;
        string Spin_Machine_ID_Str = "";

        string[] Time_Minus_Value_Check;

        DataTable mLocalDS = new DataTable();

        DataTable mLocalDS1 = new DataTable();

        //Attn_Flex Col Add Var
        string[] Att_Date_Check;
        string Att_Already_Date_Check;
        string Att_Year_Check = "";
        int Month_Name_Change;
        string halfPresent = "0";
        int EPay_Total_Days_Get = 0;
        intCol = 4;
        Month_Name_Change = 1;


        EPay_Total_Days_Get = 1;

        intI = 2;
        intK = 1;

        bool ErrFlag = false;


        DataTable Emp_DS = new DataTable();

        SSQL = "Select * from Employee_Mst where CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "'";
        SSQL = SSQL + " And MachineID='" + Get_Machine_ID + "'";
        Emp_DS = objdata.RptEmployeeMultipleDetails(SSQL);

        if (Emp_DS.Rows.Count == 0)
        {
            SSQL = "Select * from Employee_Mst_New_Emp where CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "'";
            SSQL = SSQL + " And MachineID='" + Get_Machine_ID + "'";
            Emp_DS = objdata.RptEmployeeMultipleDetails(SSQL);

            if (Emp_DS.Rows.Count == 0)
            {
            }
        }

        if (Emp_DS.Rows.Count > 0)
        {
            ErrFlag = false;
        }
        else
        {
            ErrFlag = true;
        }
        if (!ErrFlag)
        {
            for (int intRow = 0; intRow < Emp_DS.Rows.Count; intRow++)
            {
                intK = 1;

                string Emp_Total_Work_Time_1 = "00:00";
                //Get Employee Week OF DAY
                DataTable DS_WH = new DataTable();
                string Emp_WH_Day;
                string DOJ_Date_Str;
                string MachineID1 = Emp_DS.Rows[intRow]["MachineID"].ToString();

                string Query = " Select * from Employee_Mst where MachineID='" + MachineID1 + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' ";
                DS_WH = objdata.RptEmployeeMultipleDetails(Query);
                if (DS_WH.Rows.Count != 0)
                {
                    Emp_WH_Day = DS_WH.Rows[0]["WeekOff"].ToString();
                    DOJ_Date_Str = DS_WH.Rows[0]["DOJ"].ToString();
                }
                else
                {
                    Emp_WH_Day = "";
                    DOJ_Date_Str = "";
                }

                int colIndex = intK;
                string DayofWeekName = "";
                decimal Weekoff_Count = 0;
                isPresent = false;
                bool isWHPresent = false;
                decimal Present_Count = 0;
                decimal Present_WH_Count = 0;
                int Appsent_Count = 0;
                decimal Final_Count = 0;
                decimal Total_Days_Count = 0;
                string Already_Date_Check;
                int Days_Insert_RowVal = 0;
                decimal FullNight_Shift_Count = 0;
                int NFH_Days_Count = 0;
                decimal NFH_Days_Present_Count = 0;
                Already_Date_Check = "";
                string Year_Check = "";
                string Time_IN_Str = "";
                string Time_Out_Str = "";
                int g = 1;

                double OT_Time;

                OT_Time = 0;

                string INTime = "";
                string Multi_IN_Store = "";
                string Multi_OUT_Store = "";
                string OUTTime = "";

                for (intCol = 0; (intCol <= (daysAdded - 1)); intCol++)
                {

                    Emp_Total_Work_Time_1 = "00:00";
                    string Machine_ID_Str = "";
                    string OT_Week_OFF_Machine_No;
                    string Date_Value_Str = "";
                    string Total_Time_get = "";
                    string Final_OT_Work_Time_1 = "";
                    string Attn_Status = "";
                    string LeaveTaken = "0";
                    string Hours = "0";
                    string Shift_Off_Status = "";
                    //DataSet mLocalDS = new DataSet();

                    //DataTable mLocalDS = new DataTable();

                    decimal Month_WH_Count = 0;
                    int j = 0;
                    double time_Check_dbl = 0;
                    string Date_Value_Str1 = "";
                    string Employee_Shift_Name_DB = "No Shift";
                    isPresent = false;
                    isWHPresent = false;

                    //Shift Change Check Variable Declaration Start
                    DateTime InTime_Check = new DateTime();
                    DateTime InToTime_Check = new DateTime();
                    TimeSpan InTime_TimeSpan;
                    string From_Time_Str = "";
                    string To_Time_Str = "";
                    //DataSet DS_InTime = new DataSet();
                    DataTable DS_Time = new DataTable();
                    //DataSet DS_Time = new DataSet();
                    DataTable DS_InTime = new DataTable();
                    DateTime EmpdateIN_Change = new DateTime();
                    DataTable InsertData = new DataTable();
                    string Final_InTime = "";
                    string Final_OutTime = "";
                    string Final_Shift = "";

                    int K = 0;
                    bool Shift_Check_blb = false;
                    string Shift_Start_Time_Change;
                    string Shift_End_Time_Change;
                    string Employee_Time_Change = "";
                    DateTime ShiftdateStartIN_Change = new DateTime();
                    DateTime ShiftdateEndIN_Change = new DateTime();

                    //Shift Change Check Variable Declaration End
                    string Employee_Punch = "";
                    string Employee_OUT_PUNCH = "";
                    Spin_Machine_ID_Str = Emp_DS.Rows[intRow]["MachineID"].ToString();

                    if (Spin_Machine_ID_Str == "1015")
                    {
                        Spin_Machine_ID_Str = "1015";
                    }

                    Machine_ID_Str = Emp_DS.Rows[intRow]["MachineID"].ToString();//UTF8Encryption()
                                                                                 //Machine_ID_Str = Emp_DS.Rows[intRow]["MachineID_Encrypt"].ToString();
                    OT_Week_OFF_Machine_No = Emp_DS.Rows[intRow]["MachineID"].ToString();
                    Date_Value_Str = Convert.ToDateTime(Get_Punching_Date1).AddDays(intCol).ToShortDateString();
                    Date_Value_Str1 = Convert.ToDateTime(Date_Value_Str).AddDays(1).ToShortDateString();

                    string Out_Punch_Date = Convert.ToDateTime(Get_Punching_Date1).AddDays(-1).ToShortDateString();
                    string Previous_Date = Convert.ToDateTime(Date_Value_Str).AddDays(-1).ToShortDateString();
                    //TimeIN Get

                    Multi_IN_Store = "";
                    Multi_OUT_Store = "";
                    string Check_Previous_Date_S3 = "No";

                    SSQL = "Select Top 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";
                    mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                    //check with Previous Day Shift3
                    SSQL = "Select Top 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Previous_Date).ToString("yyyy/MM/dd") + " " + "19:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:45' Order by TimeIN ASC";
                    mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (mLocalDS.Rows.Count != 0)
                    {
                        Check_Previous_Date_S3 = "Yes";
                        SSQL = "Select Top 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:50' Order by TimeIN ASC";
                        mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                        //SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                        //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "11:30' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "06:30' Order by TimeIN ASC";
                        //mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                    }
                    else
                    {
                        SSQL = "Select Top 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";
                        mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                    }

                    if (Machine_ID_Str == "HqkNX5fl7DFCIm9t/Zq5Fw==")
                    {
                        Machine_ID_Str = "HqkNX5fl7DFCIm9t/Zq5Fw==";
                    }

                    ///Shift Check And Out Query Change
                    DataTable Shift_Ds1 = new DataTable();
                    string Start_IN1 = "";
                    string End_In1 = "";
                    string Shift_Name_Store1 = "No Shift";
                    DateTime ShiftdateStartIN_Check1 = new DateTime();
                    DateTime ShiftdateEndIN_Check1 = new DateTime();
                    DateTime EmpdateIN_Check1 = new DateTime();

                    if (mLocalDS.Rows.Count == 0)
                    {
                        Employee_Punch = "";
                    }
                    else
                    {
                        Employee_Punch = mLocalDS.Rows[0][0].ToString();
                    }


                    if (mLocalDS.Rows.Count != 0)
                    {
                        SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        if (Emp_DS.Rows[intRow]["ShiftType"].ToString().ToUpper() == "GENERAL".ToString().ToUpper())
                        {
                            SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                        }
                        else
                        {
                            SSQL = SSQL + " And ShiftDesc <> 'GENERAL'";
                        }
                        SSQL = SSQL + " Order by ShiftDesc Asc";

                        Shift_Ds1 = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (Shift_Ds1.Rows.Count != 0)
                        {
                            SSQL = "Select * from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";

                            if (Emp_DS.Rows[intRow]["ShiftType"].ToString().ToUpper() == "GENERAL".ToString().ToUpper()) // || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Watch & Ward").ToUpper()) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Manager").ToUpper()))
                            {
                                SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                            }
                            else
                            {
                                //SSQL = SSQL + " And ShiftDesc like '%SHIFT%'";
                            }

                            Shift_Ds1 = objdata.RptEmployeeMultipleDetails(SSQL);
                            Shift_Check_blb = false;
                            for (K = 0; K < Shift_Ds1.Rows.Count; K++)
                            {
                                Start_IN1 = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds1.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds1.Rows[K]["StartIN"].ToString();
                                End_In1 = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds1.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds1.Rows[K]["EndIN"].ToString();

                                ShiftdateStartIN_Check1 = Convert.ToDateTime(Start_IN1);
                                ShiftdateEndIN_Check1 = Convert.ToDateTime(End_In1);
                                EmpdateIN_Check1 = Convert.ToDateTime(Employee_Punch);
                                if (EmpdateIN_Check1 >= ShiftdateStartIN_Check1 && EmpdateIN_Check1 <= ShiftdateEndIN_Check1)
                                {
                                    Shift_Name_Store1 = Shift_Ds1.Rows[K]["ShiftDesc"].ToString();
                                    break;
                                }
                            }
                        }
                    }


                    //TimeOUT Get
                    if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT3".ToString().ToUpper())
                    {
                        SSQL = "Select Top 1 TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "13:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "10:00' Order by TimeOUT Desc";
                    }
                    else if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT5".ToString().ToUpper())
                    {
                        SSQL = "Select Top 1 TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "17:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "11:00' Order by TimeOUT Desc";
                    }
                    else
                    {
                        if (Check_Previous_Date_S3 == "Yes")
                        {
                            SSQL = "Select Top 1 TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "08:59' Order by TimeOUT Desc";
                        }
                        else
                        {
                            SSQL = "Select Top 1 TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "06:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "04:00' Order by TimeOUT Desc";
                        }
                    }
                    mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);

                    //if (mLocalDS.Rows.Count == 0 && mLocalDS1.Rows.Count == 0)
                    //{
                    //    //Here Out Punch Check
                    //    //SSQL = OutPunch_Get(Machine_ID_Str, Date_Value_Str, Date_Value_Str1, Out_Punch_Date);
                    //    //mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                    //}

                    //Shift Change Check Start
                    //if (mLocalDS.Rows.Count != 0)
                    //{
                    //    InTime_Check = Convert.ToDateTime(mLocalDS.Rows[0]["TimeIN"].ToString());
                    //    InToTime_Check = InTime_Check.AddHours(2);

                    //    InTime_Check = Convert.ToDateTime(string.Format(Convert.ToString(InTime_Check), "HH:mm:ss"));
                    //    InToTime_Check = Convert.ToDateTime(string.Format(Convert.ToString(InToTime_Check), "HH:mm:ss"));

                    //    //Old Time check error for 24 format

                    //    string TimeIN = InTime_Check.ToString();
                    //    string[] TimeIN_Split = TimeIN.Split(' ');
                    //    string TimeIN1 = TimeIN_Split[1].ToString();
                    //    string[] final = TimeIN1.Split(':');
                    //    string Final_IN = "";
                    //    if (Convert.ToInt32(InTime_Check.Hour) >= 10)
                    //    {
                    //        if (Convert.ToInt32(InTime_Check.Minute) >= 10)
                    //        {
                    //            Final_IN = InTime_Check.Hour + ":" + InTime_Check.Minute;
                    //        }
                    //        else
                    //        {
                    //            Final_IN = InTime_Check.Hour + ":0" + InTime_Check.Minute;
                    //        }
                    //    }
                    //    else
                    //    {
                    //        if (Convert.ToInt32(InTime_Check.Minute) >= 10)
                    //        {
                    //            Final_IN = "0" + InTime_Check.Hour + ":" + InTime_Check.Minute;
                    //        }
                    //        else
                    //        {
                    //            Final_IN = "0" + InTime_Check.Hour + ":0" + InTime_Check.Minute;
                    //        }
                    //    }


                    //    string TimeOUT = InToTime_Check.ToString();
                    //    string[] TimeOUT_Split = TimeOUT.Split(' ');
                    //    string TimeOUT1 = TimeOUT_Split[1].ToString();
                    //    string[] final1 = TimeOUT1.Split(':');
                    //    string Final_IN1 = "";
                    //    if (Convert.ToInt32(InToTime_Check.Hour) >= 10)
                    //    {
                    //        if (Convert.ToInt32(InToTime_Check.Minute) >= 10)
                    //        {
                    //            Final_IN1 = InToTime_Check.Hour + ":" + InToTime_Check.Minute;
                    //        }
                    //        else
                    //        {
                    //            Final_IN1 = InToTime_Check.Hour + ":0" + InToTime_Check.Minute;
                    //        }
                    //    }
                    //    else
                    //    {
                    //        if (Convert.ToInt32(InToTime_Check.Minute) >= 10)
                    //        {
                    //            Final_IN1 = "0" + InToTime_Check.Hour + ":" + InToTime_Check.Minute;
                    //        }
                    //        else
                    //        {
                    //            Final_IN1 = "0" + InToTime_Check.Hour + ":0" + InToTime_Check.Minute;
                    //        }
                    //    }
                    //    string Final_IN_Date = InTime_Check.Date.ToString("dd/MM/yyyy");
                    //    string Final_IN_Date1 = InToTime_Check.Date.ToString("dd/MM/yyyy");
                    //    //string[] Night_Time_Check = Final_IN.Split(':');
                    //    ////Two Hours OutTime Check
                    //    //if (Night_Time_Check[0] == "00")
                    //    //{
                    //    //    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                    //    //            " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                    //    //}
                    //    //else
                    //    //{
                    //    //    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                    //    //            " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                    //    //}
                    //    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                    //                " And TimeOUT >='" + Convert.ToDateTime(Final_IN_Date).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN + "' And TimeOUT <='" + Convert.ToDateTime(Final_IN_Date1).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                    //    DS_Time = objdata.RptEmployeeMultipleDetails(SSQL);
                    //    if (DS_Time.Rows.Count != 0)
                    //    {
                    //        //After Out In Time Check
                    //        DateTime OUT_Winth_InTime_Check = Convert.ToDateTime(DS_Time.Rows[0]["TimeOUT"].ToString());
                    //        if (Convert.ToInt32(OUT_Winth_InTime_Check.Hour) >= 10)
                    //        {
                    //            if (Convert.ToInt32(OUT_Winth_InTime_Check.Minute) >= 10)
                    //            {
                    //                Final_IN1 = OUT_Winth_InTime_Check.Hour + ":" + OUT_Winth_InTime_Check.Minute;
                    //            }
                    //            else
                    //            {
                    //                Final_IN1 = OUT_Winth_InTime_Check.Hour + ":0" + OUT_Winth_InTime_Check.Minute;
                    //            }
                    //        }
                    //        else
                    //        {
                    //            if (Convert.ToInt32(OUT_Winth_InTime_Check.Minute) >= 10)
                    //            {
                    //                Final_IN1 = "0" + OUT_Winth_InTime_Check.Hour + ":" + OUT_Winth_InTime_Check.Minute;
                    //            }
                    //            else
                    //            {
                    //                Final_IN1 = "0" + OUT_Winth_InTime_Check.Hour + ":0" + OUT_Winth_InTime_Check.Minute;
                    //            }
                    //        }
                    //        string After_Final_Out_Date1 = OUT_Winth_InTime_Check.Date.ToString("dd/MM/yyyy");

                    //        if (After_Final_Out_Date1 == Date_Value_Str1)
                    //        {
                    //            SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'" +
                    //                   " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                    //        }
                    //        else
                    //        {
                    //            SSQL = "Select TimeIN from LogTime_IN where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                    //            " And TimeIN >='" + Convert.ToDateTime(After_Final_Out_Date1).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                    //        }
                    //        DS_InTime = objdata.RptEmployeeMultipleDetails(SSQL);
                    //        if (DS_InTime.Rows.Count != 0)
                    //        {
                    //            //DataSet Shift_DS_Change = new DataSet();

                    //            DataTable Shift_DS_Change = new DataTable();

                    //            Final_InTime = DS_InTime.Rows[0]["TimeIN"].ToString();
                    //            //Check With IN Time Shift
                    //            SSQL = "Select * from Shift_Mst Where ShiftDesc like '%SHIFT%'";
                    //            SSQL = SSQL + " And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    //            Shift_DS_Change = objdata.RptEmployeeMultipleDetails(SSQL);
                    //            Shift_Check_blb = false;
                    //            for (int k = 0; k < Shift_DS_Change.Rows.Count; k++)
                    //            {
                    //                Shift_Start_Time_Change = Date_Value_Str + " " + Shift_DS_Change.Rows[k]["StartIN"].ToString();
                    //                if (Shift_DS_Change.Rows[k]["EndIN_Days"].ToString() == "1")
                    //                {
                    //                    Shift_End_Time_Change = Date_Value_Str1 + " " + Shift_DS_Change.Rows[k]["EndIN"].ToString();
                    //                }
                    //                else
                    //                {
                    //                    Shift_End_Time_Change = Date_Value_Str + " " + Shift_DS_Change.Rows[k]["EndIN"].ToString();
                    //                }

                    //                ShiftdateStartIN_Change = System.Convert.ToDateTime(Shift_Start_Time_Change);
                    //                ShiftdateEndIN_Change = System.Convert.ToDateTime(Shift_End_Time_Change);

                    //                if (EmpdateIN_Change >= ShiftdateStartIN_Change && EmpdateIN_Change <= ShiftdateEndIN_Change)
                    //                {
                    //                    Final_Shift = Shift_DS_Change.Rows[k]["ShiftDesc"].ToString();
                    //                    Shift_Check_blb = true;
                    //                    break;
                    //                }
                    //                ShiftdateStartIN_Change = System.Convert.ToDateTime(Shift_Start_Time_Change);
                    //                ShiftdateEndIN_Change = System.Convert.ToDateTime(Shift_End_Time_Change);
                    //                EmpdateIN_Change = System.Convert.ToDateTime(Final_InTime);
                    //                if (EmpdateIN_Change >= ShiftdateStartIN_Change && EmpdateIN_Change <= ShiftdateEndIN_Change)
                    //                {
                    //                    Final_Shift = Shift_DS_Change.Rows[k]["ShiftDesc"].ToString();
                    //                    Shift_Check_blb = true;
                    //                    break;
                    //                }
                    //            }
                    //            if (Shift_Check_blb == true)
                    //            {

                    //                //IN Time Query Update
                    //                string Querys = "";
                    //                Querys = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'" +
                    //                " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                    //                mLocalDS = objdata.RptEmployeeMultipleDetails(Querys);

                    //                if (Final_Shift.ToUpper() == "SHIFT2")
                    //                {
                    //                    Querys = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                    //                    " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "13:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "03:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                    //                }
                    //                else
                    //                {
                    //                    Querys = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                    //                            " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "17:40' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";

                    //                }
                    //                mLocalDS1 = objdata.RptEmployeeMultipleDetails(Querys);
                    //            }
                    //            else
                    //            {
                    //                //Get Employee In Time
                    //                SSQL = "Select TimeIN from LogTime_IN where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                    //                " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                    //                mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                    //                //TimeOUT Get
                    //                SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                    //                       " And TimeOUT >'" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                    //                mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                    //            }
                    //        }
                    //        else
                    //        {
                    //            //Get Employee In Time
                    //            SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'" +
                    //                   " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                    //            mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                    //            //TimeOUT Get
                    //            //SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                    //            //      " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                    //            SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                    //            " And TimeOUT >'" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "23:55" + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";

                    //            mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                    //            if (mLocalDS1.Rows.Count == 0)
                    //            {
                    //                SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                    //                " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";

                    //                mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                    //            }

                    //        }
                    //    }
                    //    else
                    //    {
                    //        //Get Employee In Time
                    //        SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'" +
                    //               " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                    //        mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                    //        //TimeOUT Get
                    //        SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                    //              " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                    //        mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                    //    }
                    //}
                    //Shift Change Check End 


                    if (mLocalDS.Rows.Count <= 0)
                    {
                        Time_IN_Str = "";
                        INTime = "";
                    }
                    else
                    {
                        DateTime datetime1 = Convert.ToDateTime(mLocalDS.Rows[0][0].ToString());
                        INTime = datetime1.ToString("hh:mm tt");
                        DataTable DT_MUL_IN = new DataTable();
                        //SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                        //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";
                        SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Previous_Date).ToString("yyyy/MM/dd") + " " + "19:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:45' Order by TimeIN ASC";
                        DT_MUL_IN = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (DT_MUL_IN.Rows.Count != 0)
                        {
                            SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:50' Order by TimeIN ASC";
                            DT_MUL_IN = objdata.RptEmployeeMultipleDetails(SSQL);
                        }
                        else
                        {
                            SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";
                            DT_MUL_IN = objdata.RptEmployeeMultipleDetails(SSQL);
                        }
                        for (int IN_M = 0; IN_M < DT_MUL_IN.Rows.Count; IN_M++)
                        {
                            DateTime datetime_INM = Convert.ToDateTime(DT_MUL_IN.Rows[IN_M][0].ToString());
                            if (IN_M == 0)
                            {
                                Multi_IN_Store = datetime_INM.ToString("hh:mm tt");
                            }
                            else
                            {
                                Multi_IN_Store = Multi_IN_Store + "," + datetime_INM.ToString("hh:mm tt");
                            }
                        }
                        //INTime = string.Format("{0:hh:mm tt}", mLocalDS.Rows[0][0].ToString());
                    }

                    if (mLocalDS1.Rows.Count <= 0)
                    {
                        Time_Out_Str = "";
                        OUTTime = "";
                    }
                    else
                    {
                        DateTime datetime = Convert.ToDateTime(mLocalDS1.Rows[mLocalDS1.Rows.Count - 1][0].ToString());
                        OUTTime = datetime.ToString("hh:mm tt");
                        //TimeOUT Get
                        DataTable DT_MUL_OUT = new DataTable();
                        if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT3".ToString().ToUpper())
                        {
                            SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "13:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "10:00' Order by TimeOUT Asc";
                        }
                        if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT5".ToString().ToUpper())
                        {
                            SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "17:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "11:00' Order by TimeOUT Asc";
                        }
                        else
                        {
                            if (Check_Previous_Date_S3 == "Yes")
                            {
                                SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "08:59' Order by TimeOUT Asc";
                            }
                            else
                            {
                                SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "06:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "04:00' Order by TimeOUT Asc";
                            }

                        }
                        DT_MUL_OUT = objdata.RptEmployeeMultipleDetails(SSQL);

                        for (int IN_O = 0; IN_O < DT_MUL_OUT.Rows.Count; IN_O++)
                        {
                            DateTime datetime_INO = Convert.ToDateTime(DT_MUL_OUT.Rows[IN_O][0].ToString());
                            if (IN_O == 0)
                            {
                                Multi_OUT_Store = datetime_INO.ToString("hh:mm tt");
                            }
                            else
                            {
                                Multi_OUT_Store = Multi_OUT_Store + "," + datetime_INO.ToString("hh:mm tt");
                            }
                        }

                        //OUTTime = string.Format(Convert.ToString(datetime), "HH:mm:ss tt");
                        //OUTTime = string.Format("{0:hh:mm tt}", mLocalDS1.Rows[0][0].ToString());

                    }

                    if (mLocalDS.Rows.Count == 0)
                    {
                        Employee_Punch = "";
                    }
                    else
                    {
                        Employee_Punch = mLocalDS.Rows[0][0].ToString();
                    }
                    if (mLocalDS.Rows.Count > 1)
                    {
                        for (int tin = 0; tin < mLocalDS.Rows.Count; tin++)
                        {
                            Time_IN_Str = mLocalDS.Rows[tin][0].ToString();
                            if (mLocalDS1.Rows.Count > tin)
                            {
                                Time_Out_Str = mLocalDS1.Rows[tin][0].ToString();
                            }
                            else if (mLocalDS1.Rows.Count > mLocalDS.Rows.Count)
                            {
                                Time_Out_Str = mLocalDS1.Rows[mLocalDS1.Rows.Count - 1][0].ToString();
                            }
                            else
                            {
                                Time_Out_Str = "";
                            }
                            TimeSpan ts4 = new TimeSpan();
                            ts4 = Convert.ToDateTime(string.Format("{0:hh\\:mm}", Emp_Total_Work_Time_1)).TimeOfDay;
                            if (mLocalDS.Rows.Count <= 0)
                            {
                                Time_IN_Str = "";
                            }
                            else
                            {
                                Time_IN_Str = mLocalDS.Rows[tin][0].ToString();
                            }
                            if (Time_IN_Str == "" || Time_Out_Str == "")
                            {
                                time_Check_dbl = time_Check_dbl;
                            }
                            else
                            {

                                DateTime date1 = System.Convert.ToDateTime(Time_IN_Str);
                                DateTime date2 = System.Convert.ToDateTime(Time_Out_Str);
                                TimeSpan ts = new TimeSpan();
                                ts = date2.Subtract(date1);

                                //& ":" & Trim(ts.Minutes)
                                Total_Time_get = (ts.Hours).ToString();
                                ts4 = ts4.Add(ts);
                                Total_Time_get = ts4.Hours.ToString();
                                //OT Time Get
                                Emp_Total_Work_Time_1 = (ts4.Hours) + ":" + (ts4.Minutes);
                                Emp_Total_Work_Time_1 = (ts4.Hours) + ":" + (ts4.Minutes);

                                if (Left_Val(ts4.Minutes.ToString(), 1) == "-" || Left_Val(ts4.Hours.ToString(), 1) == "-" || Emp_Total_Work_Time_1 == "0:-1")
                                {
                                    Emp_Total_Work_Time_1 = "00:00";

                                }
                                if (Left_Val(Total_Time_get, 1) == "-")
                                {
                                    date2 = System.Convert.ToDateTime(Time_Out_Str).AddDays(1);
                                    ts = date2.Subtract(date1);
                                    ts = date2.Subtract(date1);
                                    Total_Time_get = (ts.Hours).ToString();
                                    time_Check_dbl = double.Parse(Total_Time_get);
                                    Emp_Total_Work_Time_1 = (ts.Hours) + ":" + (ts.Minutes).ToString();
                                    Time_Minus_Value_Check = Emp_Total_Work_Time_1.Split(':');

                                    if (Left_Val(Time_Minus_Value_Check[0], 1) == "-" || Left_Val(Time_Minus_Value_Check[1], 1) == "-")
                                    {
                                        Emp_Total_Work_Time_1 = "00:00";
                                    }
                                    if (Left_Val(Emp_Total_Work_Time_1, 1) == "0:" || Emp_Total_Work_Time_1 == "0:1" || Emp_Total_Work_Time_1 == "0:-3")
                                    {
                                        Emp_Total_Work_Time_1 = "00:00";
                                    }

                                }
                                else
                                {
                                    //time_Check_dbl = time_Check_dbl + double.Parse(Total_Time_get);
                                    time_Check_dbl = double.Parse(Total_Time_get);
                                }
                            }

                            //break;

                        }//For End
                    }
                    else
                    {
                        TimeSpan ts4 = new TimeSpan();
                        ts4 = Convert.ToDateTime(string.Format("{0:hh\\:mm}", Emp_Total_Work_Time_1)).TimeOfDay;

                        if (mLocalDS.Rows.Count <= 0)
                        {
                            Time_IN_Str = "";
                        }
                        else
                        {
                            Time_IN_Str = mLocalDS.Rows[0][0].ToString();
                        }
                        for (int tout = 0; tout < mLocalDS1.Rows.Count; tout++)
                        {
                            if (mLocalDS1.Rows.Count <= 0)
                            {
                                Time_Out_Str = "";
                            }
                            else
                            {
                                Time_Out_Str = mLocalDS1.Rows[0][0].ToString();
                            }

                            //break;

                        }
                        //Emp_Total_Work_Time
                        if (Time_IN_Str == "" || Time_Out_Str == "")
                        {
                            time_Check_dbl = 0;
                        }
                        else
                        {
                            DateTime date1 = System.Convert.ToDateTime(Time_IN_Str);
                            DateTime date2 = System.Convert.ToDateTime(Time_Out_Str);
                            TimeSpan ts = new TimeSpan();
                            ts = date2.Subtract(date1);
                            ts = date2.Subtract(date1);
                            Total_Time_get = (ts.Hours).ToString();
                            ts4 = ts4.Add(ts);
                            //OT Time Get
                            Emp_Total_Work_Time_1 = (ts4.Hours) + ":" + (ts4.Minutes);
                            Time_Minus_Value_Check = Emp_Total_Work_Time_1.Split(':');

                            if (Left_Val(Time_Minus_Value_Check[0], 1) == "-" || Left_Val(Time_Minus_Value_Check[1], 1) == "-")
                            {
                                Emp_Total_Work_Time_1 = "00:00";
                            }
                            if (Left_Val(Emp_Total_Work_Time_1, 1) == "0:" || Emp_Total_Work_Time_1 == "0:-1" || Emp_Total_Work_Time_1 == "0:-3")
                            {
                                Emp_Total_Work_Time_1 = "00:00";
                            }
                            if (Left_Val(Total_Time_get, 1) == "-")
                            {

                                date2 = System.Convert.ToDateTime(Time_Out_Str).AddDays(1);
                                ts = date2.Subtract(date1);
                                ts = date2.Subtract(date1);
                                Total_Time_get = ts.Hours.ToString();
                                time_Check_dbl = double.Parse(Total_Time_get);
                                Emp_Total_Work_Time_1 = (ts.Hours) + ":" + (ts.Minutes);
                                Time_Minus_Value_Check = Emp_Total_Work_Time_1.Split(':');
                                if (Left_Val(Time_Minus_Value_Check[0], 1) == "-" || Left_Val(Time_Minus_Value_Check[1], 1) == "-")
                                {
                                    Emp_Total_Work_Time_1 = "00:00";

                                    time_Check_dbl = 0;
                                }
                                if (Left_Val(Emp_Total_Work_Time_1, 1) == "0:" || Emp_Total_Work_Time_1 == "0:-1" || Emp_Total_Work_Time_1 == "0:-3")
                                {
                                    Emp_Total_Work_Time_1 = "00:00";

                                    time_Check_dbl = 0;
                                }
                            }
                            else
                            {
                                time_Check_dbl = double.Parse(Total_Time_get);
                            }
                        }
                    }
                    //Emp_Total_Work_Time

                    //Above 45 Mints Round off
                    string[] Time_Spilit = Emp_Total_Work_Time_1.Split(':');
                    string hours_str = Time_Spilit[0].ToString();
                    string Minuts_str = Time_Spilit[1].ToString();
                    string Final_Hours_Day = "0";

                    string[] Time_Spilit1 = Emp_Total_Work_Time_1.Split(':');
                    string Hrs_Str12 = Time_Spilit1[0].ToString();

                    string Minutes_Str12 = Time_Spilit1[1].ToString();
                    string Minus_Add12 = "0";
                    if (Convert.ToDouble(Minutes_Str12) >= 11 && Convert.ToDouble(Minutes_Str12) <= 20)
                    {
                        Minus_Add12 = "0.25";
                    }
                    if (Convert.ToDouble(Minutes_Str12) >= 21 && Convert.ToDouble(Minutes_Str12) <= 40)
                    {
                        Minus_Add12 = "0.50";
                    }
                    if (Convert.ToDouble(Minutes_Str12) >= 41 && Convert.ToDouble(Minutes_Str12) <= 59)
                    {
                        Minus_Add12 = "1";
                    }
                    Final_Hours_Day = (Convert.ToDecimal(Hrs_Str12) + Convert.ToDecimal(Minus_Add12)).ToString();

                    time_Check_dbl = Convert.ToDouble(Final_Hours_Day);

                    Employee_OUT_PUNCH = Time_Out_Str;

                    //Emp_Total_Work_Time
                    string Emp_Total_Work_Time = "";
                    string Final_OT_Work_Time = "00:00";
                    string Final_OT_Work_Time_Val = "00:00";
                    Emp_Total_Work_Time = Emp_Total_Work_Time_1;
                    //Find Week OFF
                    string Employee_Week_Name = "";
                    string Assign_Week_Name = "";
                    //mLocalDS = Nothing
                    Employee_Week_Name = Convert.ToDateTime(Date_Value_Str).DayOfWeek.ToString();
                    SSQL = "Select WeekOff from Shiftrrecording where MachineNo='" + OT_Week_OFF_Machine_No + "'";
                    mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (mLocalDS.Rows.Count <= 0)
                    {
                        Assign_Week_Name = "";
                    }
                    else
                    {
                        //Assign_Week_Name = mLocalDS.Tables(0).Rows(0)(0)
                        Assign_Week_Name = "";
                    }

                    //NFH Days Check Start
                    bool NFH_Day_Check = false;
                    DateTime NFH_Date = new DateTime();
                    DateTime DOJ_Date_Format = new DateTime();
                    String qry_nfh = "Select NFHDate from NFH_Mst where NFHDate=convert(varchar,'" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + "',103)";
                    mLocalDS = objdata.RptEmployeeMultipleDetails(qry_nfh);
                    //If mLocalDS.Tables(0).Rows.Count > 0 Then
                    //    'Date OF Joining Check Start
                    //    If DOJ_Date_Str <> "" Then
                    //        NFH_Date = mLocalDS.Tables(0).Rows(0)("NFHDate")
                    //        DOJ_Date_Format = DOJ_Date_Str
                    //        If DOJ_Date_Format.Date < NFH_Date.Date Then
                    //            'isPresent = True
                    //            NFH_Day_Check = True
                    //            NFH_Days_Count = NFH_Days_Count + 1
                    //        Else
                    //            'Skip
                    //       End If
                    //    Else
                    //        'isPresent = True
                    //        NFH_Day_Check = True
                    //        NFH_Days_Count = NFH_Days_Count + 1
                    //    End If
                    //    'Date OF Joining Check End
                    //End If
                    //NFH Days Check End

                    if (Employee_Week_Name.ToUpper() == Assign_Week_Name.ToUpper())
                    {
                        //Skip
                    }
                    else
                    {
                        //Get Employee Work Time
                        Double Calculate_Attd_Work_Time = 0;
                        Double Calculate_Attd_Work_Time_half = 0;
                        //Calculate_Attd_Work_Time_half = 5.0;
                        //Calculate_Attd_Work_Time = 7.20;

                        if (SessionLcode == "PRECOT - H")
                        {
                            Calculate_Attd_Work_Time_half = 3.0;
                            Calculate_Attd_Work_Time = 5.00;
                        }
                        else
                        {
                            Calculate_Attd_Work_Time_half = 4.0;
                            Calculate_Attd_Work_Time = 7.00;
                        }


                        string Wages_Name_Check = "";
                        DataTable MDS_DS = new DataTable();
                        SSQL = "Select * from Employee_MST where MachineID='" + OT_Week_OFF_Machine_No + "' and CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        MDS_DS = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (MDS_DS.Rows.Count != 0)
                        {
                            Wages_Name_Check = MDS_DS.Rows[0]["Wages"].ToString();
                        }
                        //if(((Wages_Name_Check).ToUpper()== ("STAFF")) || ((Wages_Name_Check).ToUpper() == ("Watch & Ward").ToUpper()) || ((Wages_Name_Check).ToUpper()== ("Manager").ToUpper()))
                        //{
                        //    Calculate_Attd_Work_Time = 8;
                        //}
                        //else
                        //{
                        //    Calculate_Attd_Work_Time = 8;
                        //}

                        string Employee_Work_Time = "0.0";
                        string[] Timing_Spilit = Emp_Total_Work_Time_1.Split(':');
                        Employee_Work_Time = Timing_Spilit[0].ToString() + "." + Timing_Spilit[1].ToString();
                        halfPresent = "0"; //Half Days Calculate Start
                                           //if (time_Check_dbl >= Calculate_Attd_Work_Time_half && time_Check_dbl < Calculate_Attd_Work_Time)
                        if (Convert.ToDouble(Employee_Work_Time) >= Calculate_Attd_Work_Time_half && Convert.ToDouble(Employee_Work_Time) < Calculate_Attd_Work_Time)
                        {
                            isPresent = true;
                            halfPresent = "1";
                        }
                        //Half Days Calculate End
                        //if (time_Check_dbl >= Calculate_Attd_Work_Time)
                        if (Convert.ToDouble(Employee_Work_Time) >= Calculate_Attd_Work_Time)
                        {
                            isPresent = true;
                            halfPresent = "0";
                        }
                    }

                    //Shift Check Code Start
                    DataTable Shift_Ds = new DataTable();
                    string Start_IN = "";
                    string End_In = "";
                    string Shift_Name_Store = "";
                    bool Shift_Check_blb_Check = false;

                    DateTime ShiftdateStartIN_Check = new DateTime();
                    DateTime ShiftdateEndIN_Check = new DateTime();
                    DateTime EmpdateIN_Check = new DateTime();
                    //if( isPresent == true)
                    //{
                    //    Shift_Check_blb_Check = false;
                    //    if((Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("STAFF")) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper()== ("Watch & Ward")))
                    //    {
                    //        Employee_Shift_Name_DB = "GENERAL";
                    //    }
                    //    else
                    //    {

                    //        //Shift Master Check Code Start
                    //        SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ShiftDesc <> 'GENERAL' Order by ShiftDesc Asc";
                    //        Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                    //        if(Shift_Ds.Rows.Count != 0 )
                    //        {
                    //            SSQL = "Select * from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ShiftDesc like '%SHIFT%'";
                    //            Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                    //            Shift_Check_blb = false;
                    //            for(K = 0;K < Shift_Ds.Rows.Count;K++)
                    //            {
                    //                Start_IN = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["StartIN"].ToString();
                    //                End_In = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["EndIN"].ToString();

                    //                ShiftdateStartIN_Check = Convert.ToDateTime(Start_IN);
                    //                ShiftdateEndIN_Check = Convert.ToDateTime(End_In);
                    //                EmpdateIN_Check = Convert.ToDateTime(Employee_Punch);
                    //                if(EmpdateIN_Check >= ShiftdateStartIN_Check && EmpdateIN_Check <= ShiftdateEndIN_Check)
                    //                {
                    //                    Employee_Shift_Name_DB = Shift_Ds.Rows[K]["ShiftDesc"].ToString();
                    //                    Shift_Check_blb_Check = true ;
                    //                    break;
                    //                }
                    //            }
                    //            if(Shift_Check_blb_Check == false)
                    //            {
                    //                Employee_Shift_Name_DB = "No Shift";
                    //            }
                    //        }
                    //        else
                    //        {
                    //            Employee_Shift_Name_DB = "No Shift";
                    //        }
                    //        //Shift Master Check Code End

                    //    }
                    //}
                    //else
                    //{
                    //    Shift_Name_Store = "No Shift";
                    //}



                    if (Time_IN_Str != "")
                    {
                        Shift_Check_blb_Check = false;
                        //if ((Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("STAFF")) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Watch & Ward").ToUpper()) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() ==("Manager").ToUpper()))
                        //{
                        //    Employee_Shift_Name_DB = "GENERAL";
                        //}
                        //else
                        //{

                        //Shift Master Check Code Start
                        //SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ShiftDesc <> 'GENERAL' Order by ShiftDesc Asc";

                        SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        if (Emp_DS.Rows[intRow]["ShiftType"].ToString().ToUpper() == "GENERAL".ToString().ToUpper())
                        {
                            SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                        }
                        else
                        {
                            SSQL = SSQL + " And ShiftDesc <> 'GENERAL'";
                        }
                        SSQL = SSQL + " Order by ShiftDesc Asc";
                        Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (Shift_Ds.Rows.Count != 0)
                        {
                            SSQL = "Select * from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'"; //And ShiftDesc like '%SHIFT%'";
                                                                                                                                       //if ((Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("STAFF")) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Watch & Ward").ToUpper()) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Manager").ToUpper()))
                                                                                                                                       //{
                                                                                                                                       //    SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                                                                                                                                       //}
                                                                                                                                       //else
                                                                                                                                       //{
                                                                                                                                       //    SSQL = SSQL + " And ShiftDesc like '%SHIFT%'";
                                                                                                                                       //}

                            if (Emp_DS.Rows[intRow]["ShiftType"].ToString().ToUpper() == "GENERAL".ToString().ToUpper()) // || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Watch & Ward").ToUpper()) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Manager").ToUpper()))
                            {
                                SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                            }
                            else
                            {
                                SSQL = SSQL + " And ShiftDesc like '%SHIFT%'";
                            }

                            Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                            Shift_Check_blb = false;
                            for (K = 0; K < Shift_Ds.Rows.Count; K++)
                            {
                                Start_IN = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["StartIN"].ToString();
                                End_In = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["EndIN"].ToString();

                                ShiftdateStartIN_Check = Convert.ToDateTime(Start_IN);
                                ShiftdateEndIN_Check = Convert.ToDateTime(End_In);
                                EmpdateIN_Check = Convert.ToDateTime(Employee_Punch);
                                if (EmpdateIN_Check >= ShiftdateStartIN_Check && EmpdateIN_Check <= ShiftdateEndIN_Check)
                                {
                                    Employee_Shift_Name_DB = Shift_Ds.Rows[K]["ShiftDesc"].ToString();
                                    Shift_Check_blb_Check = true;
                                    break;
                                }
                            }
                            if (Shift_Check_blb_Check == false)
                            {
                                Employee_Shift_Name_DB = "No Shift";
                            }
                        }
                        else
                        {
                            Employee_Shift_Name_DB = "No Shift";
                        }
                        //Shift Master Check Code End

                        //}
                    }
                    else
                    {
                        Shift_Name_Store = "No Shift";
                        Employee_Shift_Name_DB = "No Shift";
                    }

                    //Shift Check Code End



                    string ShiftType = "";
                    string Pre_Abs = "";
                    if (isPresent == true)
                    {

                        if (Employee_Shift_Name_DB != "No Shift")
                        {
                            ShiftType = "Proper";

                            if (halfPresent == "1")
                            {
                                Pre_Abs = "Half Day";
                            }
                            else
                            {
                                Pre_Abs = "Present";
                            }

                        }
                        else
                        {
                            ShiftType = "Mismatch";

                            if (halfPresent == "1")
                            {
                                Pre_Abs = "Half Day";
                            }
                            else
                            {
                                Pre_Abs = "Present";
                            }

                        }

                    }
                    else
                    {

                        if (INTime == "" && OUTTime == "")
                        {
                            ShiftType = "Leave";
                            Employee_Shift_Name_DB = "Leave";
                            Pre_Abs = "Leave";

                        }
                        else if (INTime == "")
                        {
                            if (OUTTime != "")
                            {
                                ShiftType = "Improper";
                            }
                            Pre_Abs = "Absent";

                        }
                        else if (OUTTime == "")
                        {
                            if (INTime != "")
                            {
                                ShiftType = "Improper";
                            }
                            Pre_Abs = "Absent";

                        }
                        else if (INTime != "" && OUTTime != "")
                        {
                            ShiftType = "Absent";
                            Pre_Abs = "Absent";

                        }
                    }

                    //LateIN & EarlyOUT Check by Selva
                    string LateIN = "";
                    string EarlyOUT = "";
                    string EmpIN = "";
                    string EmpOUT = "";
                    string StartOUT = "";
                    string EndOUT = "";

                    if (Time_IN_Str != "")
                    {
                        DateTime ShiftStartOUT_Check;
                        DateTime ShiftEndOUT_Check;
                        DateTime EmpdateOUT_Check;

                        SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And ShiftDesc = '" + Employee_Shift_Name_DB + "'";
                        SSQL = SSQL + " Order by ShiftDesc Asc";
                        Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (Shift_Ds.Rows.Count != 0)
                        {
                            SSQL = "Select * from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'"; //And ShiftDesc like '%SHIFT%'";
                            SSQL = SSQL + " And ShiftDesc = '" + Employee_Shift_Name_DB + "'";

                            Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                            Shift_Check_blb = false;
                            for (K = 0; K < Shift_Ds.Rows.Count; K++)
                            {
                                //  Start_IN = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["StartIN"].ToString();
                                End_In = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["StartTime"].ToString();

                                ShiftdateEndIN_Check = Convert.ToDateTime(End_In);

                                EmpdateIN_Check = Convert.ToDateTime(Employee_Punch);
                                if (EmpdateIN_Check > ShiftdateEndIN_Check)
                                {
                                    TimeSpan ts;
                                    ts = EmpdateIN_Check - ShiftdateEndIN_Check;
                                    LateIN = ts.Hours.ToString("00") + ":" + ts.Minutes.ToString("00");
                                    Shift_Check_blb = true;
                                    break;
                                }

                            }
                            if ((Employee_Shift_Name_DB != "No Shift" && Employee_OUT_PUNCH != ""))
                            {
                                SSQL = "";
                                SSQL = "Select * from Shift_mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " and ShiftDesc='" + Employee_Shift_Name_DB + "'";
                                DataTable dt_ = new DataTable();
                                dt_ = objdata.RptEmployeeMultipleDetails(SSQL);
                                if (dt_.Rows.Count > 0)
                                {
                                    //  Start_IN = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[0]["StartIN"].ToString();
                                    //  End_In = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[0]["EndIN"].ToString();
                                    StartOUT = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(dt_.Rows[0]["StartOUT_Days"])).ToString("dd/MM/yyyy") + " " + dt_.Rows[0]["EndTime"].ToString();
                                    //   EndOUT = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndOUT_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[0]["EndOUT"].ToString();
                                    EmpdateOUT_Check = Convert.ToDateTime(Employee_OUT_PUNCH);
                                    ShiftStartOUT_Check = Convert.ToDateTime(StartOUT);

                                    if (EmpdateOUT_Check < ShiftStartOUT_Check)
                                    {
                                        TimeSpan ts;
                                        ts = ShiftStartOUT_Check - EmpdateOUT_Check;
                                        EarlyOUT = ts.Hours.ToString("00") + ":" + ts.Minutes.ToString("00");
                                        Shift_Check_blb = true;
                                        //break;
                                    }
                                }

                            }
                        }
                    }


                    //Week OF Day Check
                    bool Check_Week_Off_DOJ = false;
                    string Attn_Date_Day = DateTime.Parse(Date_Value_Str).DayOfWeek.ToString();
                    if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())
                    {

                        //'Check DOJ Date to Report Date
                        DateTime Week_Off_Date;
                        DateTime WH_DOJ_Date_Format;

                        if (((Emp_DS.Rows[intRow]["Wages"].ToString().Trim().ToUpper()) == ("STAFF").ToUpper()) || ((Emp_DS.Rows[intRow]["Wages"].ToString().Trim().ToUpper()) == ("Watch & Ward").ToUpper()))
                        {
                            if (DOJ_Date_Str == "")
                            {
                                Week_Off_Date = Convert.ToDateTime(Date_Value_Str); //Report Date
                                WH_DOJ_Date_Format = Convert.ToDateTime(DOJ_Date_Str);
                                if (WH_DOJ_Date_Format <= Week_Off_Date)
                                {
                                    Check_Week_Off_DOJ = true;
                                }
                                else
                                {
                                    Check_Week_Off_DOJ = false;
                                }
                            }
                            else
                            {
                                Check_Week_Off_DOJ = true;
                            }
                        }
                        else
                        {
                            Check_Week_Off_DOJ = true;
                        }

                        Month_WH_Count = Month_WH_Count + 1;
                        if (isPresent == true)
                        {
                            if (NFH_Day_Check == false)
                            {
                                if (halfPresent == "1")
                                {
                                    Present_WH_Count = Convert.ToDecimal(Convert.ToDouble(Present_WH_Count) + (0.5));
                                }
                                else if (halfPresent == "0")
                                {
                                    Present_WH_Count = Present_WH_Count + 1;
                                }
                            }
                        }

                    }

                    if (isPresent == true)
                    {
                        if (halfPresent == "1")
                        {
                            Present_Count = Convert.ToDecimal(Convert.ToDouble(Present_Count) + (0.5));
                        }
                        else if (halfPresent == "0")
                        {
                            Present_Count = Present_Count + 1;
                        }
                    }
                    else
                    {
                        Appsent_Count = Appsent_Count + 1;
                    }
                    //'colIndex += shiftCount
                    //intK += 1


                    //OT Hrs Checking
                    string OT_Hrs_Save = "0";
                    string HRS_Eligible_Checking = "0";
                    if (Emp_DS.Rows[intRow]["OTEligible"].ToString() == "Yes")
                    {
                        string[] Hrs_Spilit1 = Emp_Total_Work_Time_1.Split(':');
                        string Hrs_Str1 = Hrs_Spilit1[0].ToString();
                        if (Convert.ToDecimal(time_Check_dbl) >= Convert.ToDecimal(9))
                        {
                            string Minutes_Str1 = Hrs_Spilit1[1].ToString();
                            string Minus_Add1 = "0";
                            string Final_Hours1 = "0";
                            if (Convert.ToDouble(Minutes_Str1) >= 11 && Convert.ToDouble(Minutes_Str1) <= 20)
                            {
                                Minus_Add1 = "0.25";
                            }
                            if (Convert.ToDouble(Minutes_Str1) >= 21 && Convert.ToDouble(Minutes_Str1) <= 40)
                            {
                                Minus_Add1 = "0.50";
                            }
                            if (Convert.ToDouble(Minutes_Str1) >= 41 && Convert.ToDouble(Minutes_Str1) <= 59)
                            {
                                Minus_Add1 = "1";
                            }

                            Final_Hours1 = ((Convert.ToDecimal(time_Check_dbl) - Convert.ToDecimal(8)) + Convert.ToDecimal(Minus_Add1)).ToString();
                            OT_Hrs_Save = Final_Hours1;
                        }
                    }

                    //OT Hours Save Table

                    //Attendance Status
                    if (Pre_Abs == "Half Day")
                    {
                        Shift_Off_Status = "1";
                    }
                    else if (Pre_Abs == "Half Day" && Employee_Shift_Name_DB == "No Shift")
                    {
                        Shift_Off_Status = "2";
                    }
                    else
                    {
                        Shift_Off_Status = "3";
                    }

                    if (Pre_Abs == "Present" || Pre_Abs == "Half Day")
                    {
                        Attn_Status = "P";
                    }
                    else
                    {
                        Attn_Status = "A";
                    }

                    if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())
                    {
                        Attn_Status = "WO";
                    }

                    if (Present_WH_Count == Convert.ToDecimal(1) || Present_WH_Count == Convert.ToDecimal(0.5) || ddlLeaveType.SelectedValue == "Weekly off Present Day")
                    {
                        Attn_Status = "WP";
                    }

                    SSQL = "Select * from  Leave_Register_Mst where EmpNo = '" + Machine_ID_Str + "' and CompCode = '" + SessionCcode + "' and LocCode = '" + SessionLcode + "' and LeaveStatus = '3'";
                    SSQL += " And Convert(datetime,'" + Convert.ToDateTime(Date_Value_Str).ToString("dd/MM/yyyy") + "',103) between convert(datetime, FromDate,103) and convert(datetime, ToDate,103)";
                    DataTable dt_leave = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (dt_leave.Rows.Count > 0)
                    {
                        Attn_Status = dt_leave.Rows[0]["LOP"].ToString();
                        if (Convert.ToDecimal(dt_leave.Rows[0]["TotalDays"].ToString()) <= 1)
                        {
                            LeaveTaken = dt_leave.Rows[0]["TotalDays"].ToString();
                            Hours = "0";
                        }
                        else
                        {
                            LeaveTaken = "1";
                            Hours = "0";
                        }
                    }

                    SSQL = "Select * from Onduty_Mst where Convert(datetime,'" + Convert.ToDateTime(Date_Value_Str).ToString("dd/MM/yyyy") + "',103) between convert(datetime,ONDutyFromDate,103)";
                    SSQL = SSQL + " and convert(datetime,ONDutyToDate,103) and Status='3' and TokenNo='" + Machine_ID_Str + "'";
                    DataTable DT_O = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_O.Rows.Count > 0)
                    {
                        if (DT_O.Rows[0]["WorkType"].ToString() == "Work From Home")
                        {
                            Attn_Status = "WFH";
                        }
                        else if (DT_O.Rows[0]["WorkType"].ToString() == "Work On Holiday")
                        {
                            Attn_Status = "WOH";
                        }
                        else if (DT_O.Rows[0]["WorkType"].ToString() == "Work Hours")
                        {
                            Attn_Status = "WH";
                        }
                        else
                        {
                            Attn_Status = "OD";
                        }
                        if (Convert.ToDecimal(DT_O.Rows[0]["Days"].ToString()) <= 1)
                        {
                            LeaveTaken = DT_O.Rows[0]["Days"].ToString();
                            Hours = DT_O.Rows[0]["Total_hrs"].ToString();
                        }
                        else
                        {
                            LeaveTaken = "1";
                            Hours = "0";
                        }
                    }

                    SSQL = "Select * from MstPermission where EmpNo = '" + Machine_ID_Str + "' and Convert(date,FDate,103)=CONVERT(Datetime,'" + Date_Value_Str + "',103)";
                    SSQL = SSQL + " and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and Status='3'";

                    DataTable DT_P = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_P.Rows.Count > 0)
                    {
                        Attn_Status = "P";
                        LeaveTaken = "0";
                        Hours = DT_P.Rows[0]["PerMin"].ToString();
                    }

                    SSQL = "Select * from NFH_Mst where CONVERT(date,Datestr,103) >= CONVERT(date,'" + Date_Value_Str + "',103) and CONVERT(date,Datestr,103) <= CONVERT(date,'" + Date_Value_Str + "',103)";
                    SSQL += " And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    DataTable NFH = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (NFH.Rows.Count > 0)
                    {
                        Attn_Status = "H";
                    }


                    //string SSQL = "";
                    DataTable DT_Check = new DataTable();
                    DataTable mDataSet = new DataTable();
                    //Update Employee Worked_Days
                    SSQL = "Select * from LogTime_Days where MachineID='" + Get_Machine_ID + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Attn_Date_Str='" + Date_Value_Str + "'";
                    mDataSet = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (mDataSet.Rows.Count != 0)
                    {

                        SSQL = "Delete from LogTime_Days where MachineID='" + Get_Machine_ID + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Attn_Date_Str='" + Date_Value_Str + "'";
                        objdata.RptEmployeeMultipleDetails(SSQL);
                        //SSQL = "Delete from OTHours where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And TranDate='" + Date_Value_Str + "'";
                        //objdata.RptEmployeeMultipleDetails(SSQL);


                    }
                    SSQL = " Select * from OTHours where trandate='" + Date_Value_Str + "' and TokenNo='" + Emp_DS.Rows[intRow]["ExistingCode"] + "' and status='3' and CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
                    DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_Check.Rows.Count == 0)
                    {

                        SSQL = " Select * from OTHours where trandate='" + Date_Value_Str + "' and TokenNo='" + Emp_DS.Rows[intRow]["ExistingCode"] + "' and CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
                        DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (DT_Check.Rows.Count > 0)
                        {
                            string status = DT_Check.Rows[0]["Status"].ToString();
                            if (status == "0")
                            {
                                SSQL = "Delete from OTHours where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "' And TranDate='" + Date_Value_Str + "' and TokenNo='" + Emp_DS.Rows[intRow]["ExistingCode"] + "'";
                                objdata.RptEmployeeMultipleDetails(SSQL);

                                if (OT_Hrs_Save != "0")
                                {
                                    SSQL = "Insert Into OTHours(Ccode,Lcode,EmpName,Dept,TokenNo,InTime,OutTime,OTHrs,TranDate,Status,SubSection) Values('" + SessionCcode + "',";
                                    SSQL = SSQL + " '" + SessionLcode + "','" + Emp_DS.Rows[intRow]["FirstName"] + "','" + Emp_DS.Rows[intRow]["DeptName"] + "','" + Emp_DS.Rows[intRow]["ExistingCode"] + "','" + INTime + "','" + OUTTime + "',";
                                    SSQL = SSQL + " '" + OT_Hrs_Save + "','" + Date_Value_Str + "','" + status + "','" + Emp_DS.Rows[intRow]["SubSection_Name"].ToString() + "')";
                                    objdata.RptEmployeeMultipleDetails(SSQL);
                                }
                            }

                        }
                        else
                        {
                            if (OT_Hrs_Save != "0")
                            {
                                SSQL = "Insert Into OTHours(Ccode,Lcode,EmpName,Dept,TokenNo,InTime,OutTime,OTHrs,TranDate,Status,SubSection) Values('" + SessionCcode + "',";
                                SSQL = SSQL + " '" + SessionLcode + "','" + Emp_DS.Rows[intRow]["FirstName"] + "','" + Emp_DS.Rows[intRow]["DeptName"] + "','" + Emp_DS.Rows[intRow]["ExistingCode"] + "','" + INTime + "','" + OUTTime + "',";
                                SSQL = SSQL + " '" + OT_Hrs_Save + "','" + Date_Value_Str + "','0','" + Emp_DS.Rows[intRow]["SubSection_Name"].ToString() + "')";
                                objdata.RptEmployeeMultipleDetails(SSQL);
                            }
                        }
                    }
                    SSQL = "Insert Into LogTime_Days(CompCode,LocCode,MachineID,ExistingCode,FirstName,LastName,DeptName,";
                    SSQL = SSQL + "Designation,DOJ,Wages,Present,Wh_Check,Wh_Count,Wh_Present_Count,Shift,Total_Hrs,Attn_Date_Str,Attn_Date,";
                    SSQL = SSQL + "TimeIN,TimeOUT,Total_Hrs1,TypeName,Present_Absent,Division,Multi_IN,Multi_OUT,OT_Hrs,LateIN,EarlyOUT,Attn_Status,EntryStatus,ShiftOffStatus,LeaveTaken,TakenHours)";
                    SSQL = SSQL + " Values('" + SessionCcode + "','" + SessionLcode + "','" + Get_Machine_ID + "','" + Emp_DS.Rows[intRow]["ExistingCode"] + "',";
                    SSQL = SSQL + "'" + Emp_DS.Rows[intRow]["FirstName"] + "','" + Emp_DS.Rows[intRow]["LastName"] + "',";
                    SSQL = SSQL + "'" + Emp_DS.Rows[intRow]["DeptName"] + "','" + Emp_DS.Rows[intRow]["Designation"] + "',";
                    SSQL = SSQL + "'" + Emp_DS.Rows[intRow]["DOJ"] + "','" + Emp_DS.Rows[intRow]["Wages"] + "','" + Present_Count + "','" + Check_Week_Off_DOJ + "',";
                    SSQL = SSQL + "'" + Month_WH_Count + "','" + Present_WH_Count + "','" + Employee_Shift_Name_DB + "','" + time_Check_dbl + "','" + Date_Value_Str + "','" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + "',";
                    SSQL = SSQL + "'" + INTime + "','" + OUTTime + "','" + Emp_Total_Work_Time_1 + "','" + ShiftType + "','" + Pre_Abs + "','" + Emp_DS.Rows[intRow]["Division"].ToString() + "','" + Multi_IN_Store + "','" + Multi_OUT_Store + "','" + OT_Hrs_Save + "','" + LateIN + "','" + EarlyOUT + "',";
                    SSQL = SSQL + "'" + Attn_Status + "','Manual','" + ddlShift.SelectedValue + "','" + LeaveTaken + "','" + Hours + "')";
                    objdata.RptEmployeeMultipleDetails(SSQL);


                    //Log_ImproperDays
                    if (ShiftType.ToUpper().ToString() == "Improper".ToUpper().ToString())
                    {
                        SSQL = "Select * from Log_ImproperDays where MachineID='" + Get_Machine_ID + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Attn_Date_Str='" + Date_Value_Str + "'";
                        mDataSet = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (mDataSet.Rows.Count != 0)
                        {
                            SSQL = "Delete from Log_ImproperDays where MachineID='" + Get_Machine_ID + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Attn_Date_Str='" + Date_Value_Str + "'";
                            objdata.RptEmployeeMultipleDetails(SSQL);
                        }
                        SSQL = "Insert Into Log_ImproperDays(CompCode,LocCode,MachineID,ExistingCode,Attn_Date_Str,TimeIN,TimeOUT,Total_Hrs1,TypeName,Total_Hrs) Values('" + SessionCcode + "','" + SessionLcode + "',";
                        SSQL = SSQL + "'" + Get_Machine_ID + "','" + Emp_DS.Rows[intRow]["ExistingCode"] + "','" + Date_Value_Str + "','" + INTime + "','" + OUTTime + "','" + Emp_Total_Work_Time_1 + "',";
                        SSQL = SSQL + "'" + ShiftType + "','" + time_Check_dbl + "')";
                        objdata.RptEmployeeMultipleDetails(SSQL);
                    }


                    Present_Count = 0;
                    Check_Week_Off_DOJ = false;
                    Month_WH_Count = 0;
                    Present_WH_Count = 0;
                    Employee_Shift_Name_DB = "No Shift";
                    //'Employee_Shift_Name_DB
                    //'Final_Count = Present_Count
                    //'Month_WH_Count
                    //'Present_WH_Count
                    //'time_Check_dbl
                }

                intI += 1;
                Total_Days_Count = 0;
                Final_Count = 0;
                Appsent_Count = 0;
                Present_Count = 0;
                //Month_WH_Count = 0;
                Present_WH_Count = 0;
                NFH_Days_Count = 0;
                NFH_Days_Present_Count = 0;
            }
        }

    }


    public void Get_Working_Days_Save_DB_Old_20072023(string Get_Machine_ID, string Get_Punching_Date1, string Get_Punching_Date2)
    {
        try
        {
            long Random_No_Fixed = 1;
            DateTime Date1 = Convert.ToDateTime(Get_Punching_Date1);
            DateTime Date2 = Convert.ToDateTime(Get_Punching_Date2);

            int daycount = (int)((Date2 - Date1).TotalDays);
            int daysAdded = daycount + 1;

            int intI;
            int intK;
            int intCol;
            string Fin_Year = "";
            string Months_Full_Str = "";
            string Date_Col_Str = "";
            int Month_Int = 1;
            string Spin_Machine_ID_Str = "";

            string[] Time_Minus_Value_Check;

            DataTable mLocalDS = new DataTable();

            DataTable mLocalDS1 = new DataTable();

            //Attn_Flex Col Add Var
            string[] Att_Date_Check;
            string Att_Already_Date_Check;
            string Att_Year_Check = "";
            int Month_Name_Change;
            string halfPresent = "0";
            int EPay_Total_Days_Get = 0;
            intCol = 4;
            Month_Name_Change = 1;


            EPay_Total_Days_Get = 1;

            intI = 2;
            intK = 1;

            bool ErrFlag = false;


            DataTable Emp_DS = new DataTable();

            SSQL = "Select * from Employee_Mst where CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "'";
            SSQL = SSQL + " And MachineID='" + Get_Machine_ID + "'";
            Emp_DS = objdata.RptEmployeeMultipleDetails(SSQL);

            if (Emp_DS.Rows.Count > 0)
            {
                ErrFlag = false;
            }
            else
            {
                ErrFlag = true;
            }
            if (!ErrFlag)
            {

                for (int intRow = 0; intRow < Emp_DS.Rows.Count; intRow++)
                {
                    intK = 1;

                    string Emp_Total_Work_Time_1 = "00:00";
                    //Get Employee Week OF DAY
                    DataTable DS_WH = new DataTable();
                    string Emp_WH_Day;
                    string DOJ_Date_Str;
                    string MachineID1 = Emp_DS.Rows[intRow]["MachineID"].ToString();

                    DOJ_Date_Str = Emp_DS.Rows[intRow]["DOJ"].ToString();

                    int colIndex = intK;
                    string DayofWeekName = "";
                    decimal Weekoff_Count = 0;
                    isPresent = false;
                    bool isWHPresent = false;
                    decimal Present_Count = 0;
                    decimal Present_WH_Count = 0;
                    int Appsent_Count = 0;
                    decimal Final_Count = 0;
                    decimal Total_Days_Count = 0;
                    string Already_Date_Check;
                    int Days_Insert_RowVal = 0;
                    decimal FullNight_Shift_Count = 0;
                    int NFH_Days_Count = 0;
                    decimal NFH_Days_Present_Count = 0;
                    Already_Date_Check = "";
                    string Year_Check = "";
                    string Time_IN_Str = "";
                    string Time_Out_Str = "";
                    int g = 1;

                    double OT_Time;

                    OT_Time = 0;

                    string INTime = "";
                    string Multi_IN_Store = "";
                    string Multi_OUT_Store = "";
                    string OUTTime = "";

                    for (intCol = 0; (intCol <= (daysAdded - 1)); intCol++)
                    {

                        Emp_Total_Work_Time_1 = "00:00";
                        string Machine_ID_Str = "";
                        string OT_Week_OFF_Machine_No;
                        string Date_Value_Str = "";
                        string Total_Time_get = "";
                        string Final_OT_Work_Time_1 = "";
                        string Attn_Status = "";
                        string LeaveTaken = "0";
                        string Hours = "0";
                        string Shift_Off_Status = "";
                        //DataSet mLocalDS = new DataSet();

                        //DataTable mLocalDS = new DataTable();

                        decimal Month_WH_Count = 0;
                        int j = 0;
                        double time_Check_dbl = 0;
                        string Date_Value_Str1 = "";
                        string Employee_Shift_Name_DB = "No Shift";
                        isPresent = false;
                        isWHPresent = false;

                        //Shift Change Check Variable Declaration Start
                        DateTime InTime_Check = new DateTime();
                        DateTime InToTime_Check = new DateTime();
                        TimeSpan InTime_TimeSpan;
                        string From_Time_Str = "";
                        string To_Time_Str = "";
                        //DataSet DS_InTime = new DataSet();
                        DataTable DS_Time = new DataTable();
                        //DataSet DS_Time = new DataSet();
                        DataTable DS_InTime = new DataTable();
                        DateTime EmpdateIN_Change = new DateTime();
                        DataTable InsertData = new DataTable();
                        string Final_InTime = "";
                        string Final_OutTime = "";
                        string Final_Shift = "";

                        int K = 0;
                        bool Shift_Check_blb = false;
                        string Shift_Start_Time_Change;
                        string Shift_End_Time_Change;
                        string Employee_Time_Change = "";
                        DateTime ShiftdateStartIN_Change = new DateTime();
                        DateTime ShiftdateEndIN_Change = new DateTime();

                        //Shift Change Check Variable Declaration End
                        string Employee_Punch = "";
                        string Employee_OUT_PUNCH = "";
                        Spin_Machine_ID_Str = Emp_DS.Rows[intRow]["MachineID"].ToString();

                        if (Spin_Machine_ID_Str == "1015")
                        {
                            Spin_Machine_ID_Str = "1015";
                        }

                        Machine_ID_Str = Emp_DS.Rows[intRow]["MachineID"].ToString();//UTF8Encryption()
                                                                                     //Machine_ID_Str = Emp_DS.Rows[intRow]["MachineID_Encrypt"].ToString();
                        OT_Week_OFF_Machine_No = Emp_DS.Rows[intRow]["MachineID"].ToString();
                        Date_Value_Str = Convert.ToDateTime(Get_Punching_Date1).AddDays(intCol).ToShortDateString();
                        Date_Value_Str1 = Convert.ToDateTime(Date_Value_Str).AddDays(1).ToShortDateString();

                        string Out_Punch_Date = Convert.ToDateTime(Get_Punching_Date1).AddDays(-1).ToShortDateString();
                        string Previous_Date = Convert.ToDateTime(Date_Value_Str).AddDays(-1).ToShortDateString();


                        //Weekly off upload table check
                        DateTime da = Convert.ToDateTime(Date_Value_Str.ToString());
                        string UploadMonth = da.ToString("MMMM");
                        string UploadYear = da.Year.ToString();
                        DataTable DT_WH_UP = new DataTable();
                        SSQL = "Select * from Mstweekoff_Upload_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And EmpNo='" + Emp_DS.Rows[intRow]["MachineID"].ToString() + "' And Month='" + UploadMonth + "' And Year='" + UploadYear + "'";
                        DT_WH_UP = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (DT_WH_UP.Rows.Count != 0)
                        {
                            Emp_WH_Day = DT_WH_UP.Rows[0]["Weekoff"].ToString();
                        }
                        else
                        {
                            Emp_WH_Day = Emp_DS.Rows[intRow]["WeekOff"].ToString();
                        }


                        //TimeIN Get

                        Multi_IN_Store = "";
                        Multi_OUT_Store = "";
                        string Check_Previous_Date_S3 = "No";
                        Automatic_Status_Str = "Automatic";

                        //SSQL = "Select Top 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                        //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";
                        //mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                        //check with Previous Day Shift3
                        SSQL = "Select Top 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Previous_Date).ToString("yyyy/MM/dd") + " " + "19:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:45' Order by TimeIN ASC";
                        mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (mLocalDS.Rows.Count != 0)
                        {

                            //SSQL = "Select Top 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                            //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Previous_Date).ToString("yyyy/MM/dd") + " " + "07:00' ";
                            //SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:45' Order by TimeIN ASC";
                            //mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                            Check_Previous_Date_S3 = "Yes";
                            SSQL = "Select Top 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:50' Order by TimeIN ASC";
                            mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                            //SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                            //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "11:30' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "06:30' Order by TimeIN ASC";
                            //mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                        }
                        else
                        {
                            SSQL = "Select Top 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";
                            mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                        }

                        if (Machine_ID_Str == "HqkNX5fl7DFCIm9t/Zq5Fw==")
                        {
                            Machine_ID_Str = "HqkNX5fl7DFCIm9t/Zq5Fw==";
                        }

                        ///Shift Check And Out Query Change
                        DataTable Shift_Ds1 = new DataTable();
                        string Start_IN1 = "";
                        string End_In1 = "";
                        string Shift_Name_Store1 = "No Shift";
                        DateTime ShiftdateStartIN_Check1 = new DateTime();
                        DateTime ShiftdateEndIN_Check1 = new DateTime();
                        DateTime EmpdateIN_Check1 = new DateTime();
                        if (mLocalDS.Rows.Count == 0)
                        {
                            Employee_Punch = "";
                        }
                        else
                        {
                            Employee_Punch = mLocalDS.Rows[0][0].ToString();
                        }
                        string Shift_Name_Store = "";
                        bool Shift_Check_blb_Check = false;

                        if (mLocalDS.Rows.Count != 0)
                        {
                            SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            if (Emp_DS.Rows[intRow]["ShiftType"].ToString().ToUpper() == "GENERAL".ToString().ToUpper())
                            {
                                SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                            }
                            else
                            {
                                //SSQL = SSQL + " And ShiftDesc <> 'GENERAL'";
                            }
                            SSQL = SSQL + " Order by ShiftDesc Asc";
                            Shift_Ds1 = objdata.RptEmployeeMultipleDetails(SSQL);
                            if (Shift_Ds1.Rows.Count != 0)
                            {
                                SSQL = "Select * from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";

                                if (Emp_DS.Rows[intRow]["ShiftType"].ToString().ToUpper() == "GENERAL".ToString().ToUpper()) // || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Watch & Ward").ToUpper()) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Manager").ToUpper()))
                                {
                                    SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                                }
                                else
                                {
                                    //SSQL = SSQL + " And ShiftDesc like '%SHIFT%'";
                                }

                                Shift_Ds1 = objdata.RptEmployeeMultipleDetails(SSQL);
                                Shift_Check_blb = false;
                                for (K = 0; K < Shift_Ds1.Rows.Count; K++)
                                {
                                    Start_IN1 = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds1.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds1.Rows[K]["StartIN"].ToString();
                                    End_In1 = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds1.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds1.Rows[K]["EndIN"].ToString();

                                    ShiftdateStartIN_Check1 = Convert.ToDateTime(Start_IN1);
                                    ShiftdateEndIN_Check1 = Convert.ToDateTime(End_In1);
                                    EmpdateIN_Check1 = Convert.ToDateTime(Employee_Punch);
                                    if (EmpdateIN_Check1 >= ShiftdateStartIN_Check1 && EmpdateIN_Check1 <= ShiftdateEndIN_Check1)
                                    {
                                        Shift_Name_Store1 = Shift_Ds1.Rows[K]["ShiftDesc"].ToString();
                                        Employee_Shift_Name_DB = Shift_Ds1.Rows[K]["ShiftDesc"].ToString();
                                        Shift_Check_blb_Check = true;
                                        break;
                                    }
                                }
                                if (Shift_Check_blb_Check == false)
                                {
                                    Employee_Shift_Name_DB = "No Shift";
                                }
                            }
                            else
                            {
                                Shift_Name_Store = "No Shift";
                                Employee_Shift_Name_DB = "No Shift";
                            }
                        }
                        else
                        {
                            Shift_Name_Store = "No Shift";
                            Employee_Shift_Name_DB = "No Shift";
                        }

                        //Time IN Change
                        if (SessionLcode.ToString().ToUpper() == "PRECOT - H".ToString().ToUpper())
                        {
                            if (mLocalDS.Rows.Count != 0)
                            {
                                string Display_Value = "";
                                DataTable DT_RS_H = new DataTable();
                                DateTime timeValue = Convert.ToDateTime(mLocalDS.Rows[0]["TimeIN"].ToString());
                                Display_Value = timeValue.ToString("HH:mm").ToString();
                                SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' and StartTime='" + Display_Value + "'";
                                DT_RS_H = objdata.RptEmployeeMultipleDetails(SSQL);
                                if (DT_RS_H.Rows.Count != 0)
                                {
                                    //Time in Change here
                                    string Final_Time_In = "";
                                    string GetRndpm = GetRandom(Convert.ToInt32(Random_No_Fixed), 15);
                                    Random_No_Get = Convert.ToInt64(GetRndpm);
                                    DateTime NewDT = Convert.ToDateTime(mLocalDS.Rows[0]["TimeIN"].ToString());

                                    NewDT = NewDT.AddMinutes(Random_No_Get); //'It adds Random Minutes from the Time IN datetime.
                                    Final_Time_In = Convert.ToDateTime(NewDT).ToString("yyyy/MM/dd HH:mm:ss");
                                    //Final_Time_In = (Convert.ToDateTime(NewDT.ToString("yyyy/MM/dd HH:mm:ss"))).ToString();
                                    SSQL = "Select cast('" + Final_Time_In + "' as datetime) as InTime";
                                    DT_RS_H = objdata.RptEmployeeMultipleDetails(SSQL);
                                    if (DT_RS_H.Rows.Count != 0)
                                    {
                                        SSQL = "Update LogTime_IN set TimeIN='" + Convert.ToDateTime(DT_RS_H.Rows[0]["InTime"]).ToString("yyyy/MM/dd HH:mm:ss") + "' where MachineID='" + Machine_ID_Str + "'";
                                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " And TimeIN ='" + Convert.ToDateTime(mLocalDS.Rows[0]["TimeIN"]).ToString("yyyy/MM/dd HH:mm:ss") + "'";
                                        objdata.RptEmployeeMultipleDetails(SSQL);

                                        mLocalDS.Rows[0]["TimeIN"] = DT_RS_H.Rows[0]["InTime"];
                                    }
                                }
                            }
                        }

                        //TimeOUT Get
                        if (mLocalDS.Rows.Count != 0)
                        {
                            if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT3".ToString().ToUpper())
                            {
                                SSQL = "Select Top 1 TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "13:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "10:00' Order by TimeOUT Desc";
                            }
                            else if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT5".ToString().ToUpper())
                            {
                                SSQL = "Select Top 1 TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "17:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "11:00' Order by TimeOUT Desc";
                            }
                            else
                            {
                                if (Check_Previous_Date_S3 == "Yes")
                                {
                                    SSQL = "Select Top 1 TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "08:59' Order by TimeOUT Desc";
                                }
                                else
                                {
                                    if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT1".ToString().ToUpper() || Shift_Name_Store1.ToString().ToUpper() == "SHIFT4".ToString().ToUpper() || Shift_Name_Store1.ToString().ToUpper() == "GENERAL".ToString().ToUpper())
                                    {
                                        SSQL = "Select Top 1 TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "06:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "00:01' Order by TimeOUT Desc";
                                    }
                                    else
                                    {
                                        if (mLocalDS.Rows.Count != 0)
                                        {
                                            SSQL = "Select Top 1 TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                            SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "06:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "08:00' Order by TimeOUT Desc";
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            SSQL = "Select Top 1 TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "00:01' Order by TimeOUT Desc";
                        }
                        mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);

                        //Time Out Change
                        if (SessionLcode.ToString().ToUpper() == "PRECOT - H".ToString().ToUpper())
                        {
                            if (mLocalDS1.Rows.Count != 0)
                            {
                                string Display_Value = "";
                                DataTable DT_RS_H = new DataTable();
                                DateTime timeValue = Convert.ToDateTime(mLocalDS1.Rows[0]["TimeOUT"].ToString());
                                Display_Value = timeValue.ToString("HH:mm").ToString();
                                SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' and EndTime='" + Display_Value + "'";
                                DT_RS_H = objdata.RptEmployeeMultipleDetails(SSQL);
                                if (DT_RS_H.Rows.Count != 0)
                                {
                                    //Time in Change here
                                    string Final_Time_In = "";
                                    string GetRndpm = GetRandom(Convert.ToInt32(Random_No_Fixed), 15);
                                    Random_No_Get = Convert.ToInt64(GetRndpm);
                                    DateTime NewDT = Convert.ToDateTime(mLocalDS1.Rows[0]["TimeOUT"].ToString());

                                    NewDT = NewDT.AddMinutes(Random_No_Get); //'It adds Random Minutes from the Time IN datetime.
                                    Final_Time_In = Convert.ToDateTime(NewDT).ToString("yyyy/MM/dd HH:mm:ss");
                                    //Final_Time_In = (Convert.ToDateTime(NewDT.ToString("yyyy/MM/dd HH:mm:ss"))).ToString();
                                    SSQL = "Select cast('" + Final_Time_In + "' as datetime) as OutTime";
                                    DT_RS_H = objdata.RptEmployeeMultipleDetails(SSQL);
                                    if (DT_RS_H.Rows.Count != 0)
                                    {
                                        SSQL = "Update LogTime_OUT set TimeOUT='" + Convert.ToDateTime(DT_RS_H.Rows[0]["OutTime"]).ToString("yyyy/MM/dd HH:mm:ss") + "' where MachineID='" + Machine_ID_Str + "'";
                                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " And TimeOUT ='" + Convert.ToDateTime(mLocalDS1.Rows[0]["TimeOUT"]).ToString("yyyy/MM/dd HH:mm:ss") + "'";
                                        objdata.RptEmployeeMultipleDetails(SSQL);

                                        mLocalDS1.Rows[0]["TimeOUT"] = DT_RS_H.Rows[0]["OutTime"];
                                    }
                                }
                            }
                        }


                        //if (mLocalDS.Rows.Count == 0 && mLocalDS1.Rows.Count == 0)
                        //{
                        //    //Here Out Punch Check
                        //    //SSQL = OutPunch_Get(Machine_ID_Str, Date_Value_Str, Date_Value_Str1, Out_Punch_Date);
                        //    //mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                        //}

                        //Shift Change Check Start
                        //if (mLocalDS.Rows.Count != 0)
                        //{
                        //    InTime_Check = Convert.ToDateTime(mLocalDS.Rows[0]["TimeIN"].ToString());
                        //    InToTime_Check = InTime_Check.AddHours(2);

                        //    InTime_Check = Convert.ToDateTime(string.Format(Convert.ToString(InTime_Check), "HH:mm:ss"));
                        //    InToTime_Check = Convert.ToDateTime(string.Format(Convert.ToString(InToTime_Check), "HH:mm:ss"));

                        //    //Old Time check error for 24 format

                        //    string TimeIN = InTime_Check.ToString();
                        //    string[] TimeIN_Split = TimeIN.Split(' ');
                        //    string TimeIN1 = TimeIN_Split[1].ToString();
                        //    string[] final = TimeIN1.Split(':');
                        //    string Final_IN = "";
                        //    if (Convert.ToInt32(InTime_Check.Hour) >= 10)
                        //    {
                        //        if (Convert.ToInt32(InTime_Check.Minute) >= 10)
                        //        {
                        //            Final_IN = InTime_Check.Hour + ":" + InTime_Check.Minute;
                        //        }
                        //        else
                        //        {
                        //            Final_IN = InTime_Check.Hour + ":0" + InTime_Check.Minute;
                        //        }
                        //    }
                        //    else
                        //    {
                        //        if (Convert.ToInt32(InTime_Check.Minute) >= 10)
                        //        {
                        //            Final_IN = "0" + InTime_Check.Hour + ":" + InTime_Check.Minute;
                        //        }
                        //        else
                        //        {
                        //            Final_IN = "0" + InTime_Check.Hour + ":0" + InTime_Check.Minute;
                        //        }
                        //    }


                        //    string TimeOUT = InToTime_Check.ToString();
                        //    string[] TimeOUT_Split = TimeOUT.Split(' ');
                        //    string TimeOUT1 = TimeOUT_Split[1].ToString();
                        //    string[] final1 = TimeOUT1.Split(':');
                        //    string Final_IN1 = "";
                        //    if (Convert.ToInt32(InToTime_Check.Hour) >= 10)
                        //    {
                        //        if (Convert.ToInt32(InToTime_Check.Minute) >= 10)
                        //        {
                        //            Final_IN1 = InToTime_Check.Hour + ":" + InToTime_Check.Minute;
                        //        }
                        //        else
                        //        {
                        //            Final_IN1 = InToTime_Check.Hour + ":0" + InToTime_Check.Minute;
                        //        }
                        //    }
                        //    else
                        //    {
                        //        if (Convert.ToInt32(InToTime_Check.Minute) >= 10)
                        //        {
                        //            Final_IN1 = "0" + InToTime_Check.Hour + ":" + InToTime_Check.Minute;
                        //        }
                        //        else
                        //        {
                        //            Final_IN1 = "0" + InToTime_Check.Hour + ":0" + InToTime_Check.Minute;
                        //        }
                        //    }
                        //    string Final_IN_Date = InTime_Check.Date.ToString("dd/MM/yyyy");
                        //    string Final_IN_Date1 = InToTime_Check.Date.ToString("dd/MM/yyyy");
                        //    //string[] Night_Time_Check = Final_IN.Split(':');
                        //    ////Two Hours OutTime Check
                        //    //if (Night_Time_Check[0] == "00")
                        //    //{
                        //    //    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                        //    //            " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                        //    //}
                        //    //else
                        //    //{
                        //    //    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                        //    //            " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                        //    //}
                        //    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                        //                " And TimeOUT >='" + Convert.ToDateTime(Final_IN_Date).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN + "' And TimeOUT <='" + Convert.ToDateTime(Final_IN_Date1).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                        //    DS_Time = objdata.RptEmployeeMultipleDetails(SSQL);
                        //    if (DS_Time.Rows.Count != 0)
                        //    {
                        //        //After Out In Time Check
                        //        DateTime OUT_Winth_InTime_Check = Convert.ToDateTime(DS_Time.Rows[0]["TimeOUT"].ToString());
                        //        if (Convert.ToInt32(OUT_Winth_InTime_Check.Hour) >= 10)
                        //        {
                        //            if (Convert.ToInt32(OUT_Winth_InTime_Check.Minute) >= 10)
                        //            {
                        //                Final_IN1 = OUT_Winth_InTime_Check.Hour + ":" + OUT_Winth_InTime_Check.Minute;
                        //            }
                        //            else
                        //            {
                        //                Final_IN1 = OUT_Winth_InTime_Check.Hour + ":0" + OUT_Winth_InTime_Check.Minute;
                        //            }
                        //        }
                        //        else
                        //        {
                        //            if (Convert.ToInt32(OUT_Winth_InTime_Check.Minute) >= 10)
                        //            {
                        //                Final_IN1 = "0" + OUT_Winth_InTime_Check.Hour + ":" + OUT_Winth_InTime_Check.Minute;
                        //            }
                        //            else
                        //            {
                        //                Final_IN1 = "0" + OUT_Winth_InTime_Check.Hour + ":0" + OUT_Winth_InTime_Check.Minute;
                        //            }
                        //        }
                        //        string After_Final_Out_Date1 = OUT_Winth_InTime_Check.Date.ToString("dd/MM/yyyy");

                        //        if (After_Final_Out_Date1 == Date_Value_Str1)
                        //        {
                        //            SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'" +
                        //                   " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                        //        }
                        //        else
                        //        {
                        //            SSQL = "Select TimeIN from LogTime_IN where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                        //            " And TimeIN >='" + Convert.ToDateTime(After_Final_Out_Date1).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                        //        }
                        //        DS_InTime = objdata.RptEmployeeMultipleDetails(SSQL);
                        //        if (DS_InTime.Rows.Count != 0)
                        //        {
                        //            //DataSet Shift_DS_Change = new DataSet();

                        //            DataTable Shift_DS_Change = new DataTable();

                        //            Final_InTime = DS_InTime.Rows[0]["TimeIN"].ToString();
                        //            //Check With IN Time Shift
                        //            SSQL = "Select * from Shift_Mst Where ShiftDesc like '%SHIFT%'";
                        //            SSQL = SSQL + " And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        //            Shift_DS_Change = objdata.RptEmployeeMultipleDetails(SSQL);
                        //            Shift_Check_blb = false;
                        //            for (int k = 0; k < Shift_DS_Change.Rows.Count; k++)
                        //            {
                        //                Shift_Start_Time_Change = Date_Value_Str + " " + Shift_DS_Change.Rows[k]["StartIN"].ToString();
                        //                if (Shift_DS_Change.Rows[k]["EndIN_Days"].ToString() == "1")
                        //                {
                        //                    Shift_End_Time_Change = Date_Value_Str1 + " " + Shift_DS_Change.Rows[k]["EndIN"].ToString();
                        //                }
                        //                else
                        //                {
                        //                    Shift_End_Time_Change = Date_Value_Str + " " + Shift_DS_Change.Rows[k]["EndIN"].ToString();
                        //                }

                        //                ShiftdateStartIN_Change = System.Convert.ToDateTime(Shift_Start_Time_Change);
                        //                ShiftdateEndIN_Change = System.Convert.ToDateTime(Shift_End_Time_Change);

                        //                if (EmpdateIN_Change >= ShiftdateStartIN_Change && EmpdateIN_Change <= ShiftdateEndIN_Change)
                        //                {
                        //                    Final_Shift = Shift_DS_Change.Rows[k]["ShiftDesc"].ToString();
                        //                    Shift_Check_blb = true;
                        //                    break;
                        //                }
                        //                ShiftdateStartIN_Change = System.Convert.ToDateTime(Shift_Start_Time_Change);
                        //                ShiftdateEndIN_Change = System.Convert.ToDateTime(Shift_End_Time_Change);
                        //                EmpdateIN_Change = System.Convert.ToDateTime(Final_InTime);
                        //                if (EmpdateIN_Change >= ShiftdateStartIN_Change && EmpdateIN_Change <= ShiftdateEndIN_Change)
                        //                {
                        //                    Final_Shift = Shift_DS_Change.Rows[k]["ShiftDesc"].ToString();
                        //                    Shift_Check_blb = true;
                        //                    break;
                        //                }
                        //            }
                        //            if (Shift_Check_blb == true)
                        //            {

                        //                //IN Time Query Update
                        //                string Querys = "";
                        //                Querys = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'" +
                        //                " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                        //                mLocalDS = objdata.RptEmployeeMultipleDetails(Querys);

                        //                if (Final_Shift.ToUpper() == "SHIFT2")
                        //                {
                        //                    Querys = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                        //                    " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "13:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "03:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                        //                }
                        //                else
                        //                {
                        //                    Querys = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                        //                            " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "17:40' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";

                        //                }
                        //                mLocalDS1 = objdata.RptEmployeeMultipleDetails(Querys);
                        //            }
                        //            else
                        //            {
                        //                //Get Employee In Time
                        //                SSQL = "Select TimeIN from LogTime_IN where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                        //                " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                        //                mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                        //                //TimeOUT Get
                        //                SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                        //                       " And TimeOUT >'" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                        //                mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                        //            }
                        //        }
                        //        else
                        //        {
                        //            //Get Employee In Time
                        //            SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'" +
                        //                   " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                        //            mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                        //            //TimeOUT Get
                        //            //SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                        //            //      " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                        //            SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                        //            " And TimeOUT >'" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "23:55" + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";

                        //            mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                        //            if (mLocalDS1.Rows.Count == 0)
                        //            {
                        //                SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                        //                " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";

                        //                mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                        //            }

                        //        }
                        //    }
                        //    else
                        //    {
                        //        //Get Employee In Time
                        //        SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'" +
                        //               " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                        //        mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                        //        //TimeOUT Get
                        //        SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                        //              " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                        //        mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                        //    }
                        //}
                        //Shift Change Check End 


                        if (mLocalDS.Rows.Count <= 0)
                        {
                            Time_IN_Str = "";
                            INTime = "";
                        }
                        else
                        {
                            DateTime datetime1 = Convert.ToDateTime(mLocalDS.Rows[0][0].ToString());
                            INTime = datetime1.ToString("hh:mm tt");
                            DataTable DT_MUL_IN = new DataTable();
                            //SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                            //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";
                            //SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                            //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Previous_Date).ToString("yyyy/MM/dd") + " " + "19:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:45' Order by TimeIN ASC";
                            //DT_MUL_IN = objdata.RptEmployeeMultipleDetails(SSQL);
                            if (Check_Previous_Date_S3 == "Yes")
                            {
                                SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:50' Order by TimeIN ASC";
                                DT_MUL_IN = objdata.RptEmployeeMultipleDetails(SSQL);
                            }
                            else
                            {
                                SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";
                                DT_MUL_IN = objdata.RptEmployeeMultipleDetails(SSQL);
                            }
                            for (int IN_M = 0; IN_M < DT_MUL_IN.Rows.Count; IN_M++)
                            {
                                DateTime datetime_INM = Convert.ToDateTime(DT_MUL_IN.Rows[IN_M][0].ToString());
                                if (IN_M == 0)
                                {
                                    Multi_IN_Store = datetime_INM.ToString("hh:mm tt");
                                }
                                else
                                {
                                    Multi_IN_Store = Multi_IN_Store + "," + datetime_INM.ToString("hh:mm tt");
                                }
                            }
                            //INTime = string.Format("{0:hh:mm tt}", mLocalDS.Rows[0][0].ToString());
                        }

                        if (mLocalDS1.Rows.Count <= 0)
                        {
                            Time_Out_Str = "";
                            OUTTime = "";
                        }
                        else
                        {
                            DateTime datetime = Convert.ToDateTime(mLocalDS1.Rows[mLocalDS1.Rows.Count - 1][0].ToString());
                            OUTTime = datetime.ToString("hh:mm tt");
                            //TimeOUT Get
                            DataTable DT_MUL_OUT = new DataTable();
                            if (mLocalDS.Rows.Count != 0)
                            {
                                if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT3".ToString().ToUpper())
                                {
                                    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "13:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "10:00' Order by TimeOUT Asc";
                                }
                                if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT5".ToString().ToUpper())
                                {
                                    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "17:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "11:00' Order by TimeOUT Asc";
                                }
                                else
                                {
                                    if (Check_Previous_Date_S3 == "Yes")
                                    {
                                        SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "08:59' Order by TimeOUT Asc";
                                    }
                                    else
                                    {
                                        if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT1".ToString().ToUpper() || Shift_Name_Store1.ToString().ToUpper() == "SHIFT4".ToString().ToUpper() || Shift_Name_Store1.ToString().ToUpper() == "GENERAL".ToString().ToUpper())
                                        {
                                            SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                            SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "06:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "00:01' Order by TimeOUT Asc";
                                        }
                                        else
                                        {
                                            if (Time_IN_Str != "")
                                            {
                                                SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                                SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "06:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "08:00' Order by TimeOUT Asc";
                                            }
                                        }
                                    }

                                }
                            }
                            else
                            {
                                SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "00:01' Order by TimeOUT Asc";
                            }
                            DT_MUL_OUT = objdata.RptEmployeeMultipleDetails(SSQL);

                            for (int IN_O = 0; IN_O < DT_MUL_OUT.Rows.Count; IN_O++)
                            {
                                DateTime datetime_INO = Convert.ToDateTime(DT_MUL_OUT.Rows[IN_O][0].ToString());
                                if (IN_O == 0)
                                {
                                    Multi_OUT_Store = datetime_INO.ToString("hh:mm tt");
                                }
                                else
                                {
                                    Multi_OUT_Store = Multi_OUT_Store + "," + datetime_INO.ToString("hh:mm tt");
                                }
                            }

                            //OUTTime = string.Format(Convert.ToString(datetime), "HH:mm:ss tt");
                            //OUTTime = string.Format("{0:hh:mm tt}", mLocalDS1.Rows[0][0].ToString());

                        }

                        if (mLocalDS.Rows.Count == 0)
                        {
                            Employee_Punch = "";
                        }
                        else
                        {
                            Employee_Punch = mLocalDS.Rows[0][0].ToString();
                        }
                        if (mLocalDS.Rows.Count > 1)
                        {
                            for (int tin = 0; tin < mLocalDS.Rows.Count; tin++)
                            {
                                Time_IN_Str = mLocalDS.Rows[tin][0].ToString();
                                if (mLocalDS1.Rows.Count > tin)
                                {
                                    Time_Out_Str = mLocalDS1.Rows[tin][0].ToString();
                                }
                                else if (mLocalDS1.Rows.Count > mLocalDS.Rows.Count)
                                {
                                    Time_Out_Str = mLocalDS1.Rows[mLocalDS1.Rows.Count - 1][0].ToString();
                                }
                                else
                                {
                                    Time_Out_Str = "";
                                }
                                TimeSpan ts4 = new TimeSpan();
                                ts4 = Convert.ToDateTime(string.Format("{0:hh\\:mm}", Emp_Total_Work_Time_1)).TimeOfDay;
                                if (mLocalDS.Rows.Count <= 0)
                                {
                                    Time_IN_Str = "";
                                }
                                else
                                {
                                    Time_IN_Str = mLocalDS.Rows[tin][0].ToString();
                                }
                                if (Time_IN_Str == "" || Time_Out_Str == "")
                                {
                                    time_Check_dbl = time_Check_dbl;
                                }
                                else
                                {

                                    DateTime date1 = System.Convert.ToDateTime(Time_IN_Str);
                                    DateTime date2 = System.Convert.ToDateTime(Time_Out_Str);
                                    TimeSpan ts = new TimeSpan();
                                    ts = date2.Subtract(date1);

                                    //& ":" & Trim(ts.Minutes)
                                    Total_Time_get = (ts.Hours).ToString();
                                    ts4 = ts4.Add(ts);
                                    Total_Time_get = ts4.Hours.ToString();
                                    //OT Time Get
                                    Emp_Total_Work_Time_1 = (ts4.Hours) + ":" + (ts4.Minutes);
                                    Emp_Total_Work_Time_1 = (ts4.Hours) + ":" + (ts4.Minutes);

                                    if (Left_Val(ts4.Minutes.ToString(), 1) == "-" || Left_Val(ts4.Hours.ToString(), 1) == "-" || Emp_Total_Work_Time_1 == "0:-1")
                                    {
                                        Emp_Total_Work_Time_1 = "00:00";

                                    }
                                    if (Left_Val(Total_Time_get, 1) == "-")
                                    {
                                        date2 = System.Convert.ToDateTime(Time_Out_Str).AddDays(1);
                                        ts = date2.Subtract(date1);
                                        ts = date2.Subtract(date1);
                                        Total_Time_get = (ts.Hours).ToString();
                                        time_Check_dbl = double.Parse(Total_Time_get);
                                        Emp_Total_Work_Time_1 = (ts.Hours) + ":" + (ts.Minutes).ToString();
                                        Time_Minus_Value_Check = Emp_Total_Work_Time_1.Split(':');

                                        if (Left_Val(Time_Minus_Value_Check[0], 1) == "-" || Left_Val(Time_Minus_Value_Check[1], 1) == "-")
                                        {
                                            Emp_Total_Work_Time_1 = "00:00";
                                        }
                                        if (Left_Val(Emp_Total_Work_Time_1, 1) == "0:" || Emp_Total_Work_Time_1 == "0:1" || Emp_Total_Work_Time_1 == "0:-3")
                                        {
                                            Emp_Total_Work_Time_1 = "00:00";
                                        }

                                    }
                                    else
                                    {
                                        //time_Check_dbl = time_Check_dbl + double.Parse(Total_Time_get);
                                        time_Check_dbl = double.Parse(Total_Time_get);
                                    }
                                }

                                //break;

                            }//For End
                        }
                        else
                        {
                            TimeSpan ts4 = new TimeSpan();
                            ts4 = Convert.ToDateTime(string.Format("{0:hh\\:mm}", Emp_Total_Work_Time_1)).TimeOfDay;

                            if (mLocalDS.Rows.Count <= 0)
                            {
                                Time_IN_Str = "";
                            }
                            else
                            {
                                Time_IN_Str = mLocalDS.Rows[0][0].ToString();
                            }
                            for (int tout = 0; tout < mLocalDS1.Rows.Count; tout++)
                            {
                                if (mLocalDS1.Rows.Count <= 0)
                                {
                                    Time_Out_Str = "";
                                }
                                else
                                {
                                    Time_Out_Str = mLocalDS1.Rows[0][0].ToString();
                                }

                                //break;

                            }
                            //Emp_Total_Work_Time
                            if (Time_IN_Str == "" || Time_Out_Str == "")
                            {
                                time_Check_dbl = 0;
                            }
                            else
                            {
                                DateTime date1 = System.Convert.ToDateTime(Time_IN_Str);
                                DateTime date2 = System.Convert.ToDateTime(Time_Out_Str);
                                TimeSpan ts = new TimeSpan();
                                ts = date2.Subtract(date1);
                                ts = date2.Subtract(date1);
                                Total_Time_get = (ts.Hours).ToString();
                                ts4 = ts4.Add(ts);
                                //OT Time Get
                                Emp_Total_Work_Time_1 = (ts4.Hours) + ":" + (ts4.Minutes);
                                Time_Minus_Value_Check = Emp_Total_Work_Time_1.Split(':');

                                if (Left_Val(Time_Minus_Value_Check[0], 1) == "-" || Left_Val(Time_Minus_Value_Check[1], 1) == "-")
                                {
                                    Emp_Total_Work_Time_1 = "00:00";
                                }
                                if (Left_Val(Emp_Total_Work_Time_1, 1) == "0:" || Emp_Total_Work_Time_1 == "0:-1" || Emp_Total_Work_Time_1 == "0:-3")
                                {
                                    Emp_Total_Work_Time_1 = "00:00";
                                }
                                if (Left_Val(Total_Time_get, 1) == "-")
                                {

                                    date2 = System.Convert.ToDateTime(Time_Out_Str).AddDays(1);
                                    ts = date2.Subtract(date1);
                                    ts = date2.Subtract(date1);
                                    Total_Time_get = ts.Hours.ToString();
                                    time_Check_dbl = double.Parse(Total_Time_get);
                                    Emp_Total_Work_Time_1 = (ts.Hours) + ":" + (ts.Minutes);
                                    Time_Minus_Value_Check = Emp_Total_Work_Time_1.Split(':');
                                    if (Left_Val(Time_Minus_Value_Check[0], 1) == "-" || Left_Val(Time_Minus_Value_Check[1], 1) == "-")
                                    {
                                        Emp_Total_Work_Time_1 = "00:00";

                                        time_Check_dbl = 0;
                                    }
                                    if (Left_Val(Emp_Total_Work_Time_1, 1) == "0:" || Emp_Total_Work_Time_1 == "0:-1" || Emp_Total_Work_Time_1 == "0:-3")
                                    {
                                        Emp_Total_Work_Time_1 = "00:00";

                                        time_Check_dbl = 0;
                                    }
                                }
                                else
                                {
                                    time_Check_dbl = double.Parse(Total_Time_get);
                                }
                            }
                        }
                        //Emp_Total_Work_Time

                        //Above 45 Mints Round off
                        string[] Time_Spilit = Emp_Total_Work_Time_1.Split(':');
                        string hours_str = Time_Spilit[0].ToString();
                        string Minuts_str = Time_Spilit[1].ToString();
                        string Final_Hours_Day = "0";

                        string[] Time_Spilit1 = Emp_Total_Work_Time_1.Split(':');
                        string Hrs_Str12 = Time_Spilit1[0].ToString();

                        string Minutes_Str12 = Time_Spilit1[1].ToString();
                        string Minus_Add12 = "0";
                        //if (Convert.ToDouble(Minutes_Str12) >= 11 && Convert.ToDouble(Minutes_Str12) <= 20)
                        //{
                        //    Minus_Add12 = "0.25";
                        //}
                        //if (Convert.ToDouble(Minutes_Str12) >= 21 && Convert.ToDouble(Minutes_Str12) <= 40)
                        //{
                        //    Minus_Add12 = "0.50";
                        //}
                        if (Convert.ToDouble(Minutes_Str12) >= 45 && Convert.ToDouble(Minutes_Str12) <= 59)
                        {
                            Minus_Add12 = "1";
                        }
                        Final_Hours_Day = (Convert.ToDecimal(Hrs_Str12) + Convert.ToDecimal(Minus_Add12)).ToString();

                        time_Check_dbl = Convert.ToDouble(Final_Hours_Day);

                        Employee_OUT_PUNCH = Time_Out_Str;

                        //Emp_Total_Work_Time
                        string Emp_Total_Work_Time = "";
                        string Final_OT_Work_Time = "00:00";
                        string Final_OT_Work_Time_Val = "00:00";
                        Emp_Total_Work_Time = Emp_Total_Work_Time_1;
                        //Find Week OFF
                        string Employee_Week_Name = "";
                        string Assign_Week_Name = "";
                        //mLocalDS = Nothing
                        Employee_Week_Name = Convert.ToDateTime(Date_Value_Str).DayOfWeek.ToString();
                        //SSQL = "Select WeekOff from Shiftrrecording where MachineNo='" + OT_Week_OFF_Machine_No + "'";
                        //mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                        //if (mLocalDS.Rows.Count <= 0)
                        //{
                        //    Assign_Week_Name = "";
                        //}
                        //else
                        //{
                        //    //Assign_Week_Name = mLocalDS.Tables(0).Rows(0)(0)
                        //    Assign_Week_Name = "";
                        //}

                        //NFH Days Check Start
                        bool NFH_Day_Check = false;
                        DateTime NFH_Date = new DateTime();
                        DateTime DOJ_Date_Format = new DateTime();
                        String qry_nfh = "Select NFHDate from NFH_Mst where NFHDate=convert(varchar,'" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + "',103)";
                        mLocalDS = objdata.RptEmployeeMultipleDetails(qry_nfh);
                        //If mLocalDS.Tables(0).Rows.Count > 0 Then
                        //    'Date OF Joining Check Start
                        //    If DOJ_Date_Str <> "" Then
                        //        NFH_Date = mLocalDS.Tables(0).Rows(0)("NFHDate")
                        //        DOJ_Date_Format = DOJ_Date_Str
                        //        If DOJ_Date_Format.Date < NFH_Date.Date Then
                        //            'isPresent = True
                        //            NFH_Day_Check = True
                        //            NFH_Days_Count = NFH_Days_Count + 1
                        //        Else
                        //            'Skip
                        //       End If
                        //    Else
                        //        'isPresent = True
                        //        NFH_Day_Check = True
                        //        NFH_Days_Count = NFH_Days_Count + 1
                        //    End If
                        //    'Date OF Joining Check End
                        //End If
                        //NFH Days Check End

                        if (Employee_Week_Name.ToUpper() == Assign_Week_Name.ToUpper())
                        {
                            //Skip
                        }
                        else
                        {
                            //Get Employee Work Time
                            Double Calculate_Attd_Work_Time = 0;
                            Double Calculate_Attd_Work_Time_half = 0;

                            if (SessionLcode == "PRECOT - H")
                            {
                                Calculate_Attd_Work_Time_half = 3.0;
                                Calculate_Attd_Work_Time = 5.00;
                            }
                            else
                            {
                                Calculate_Attd_Work_Time_half = 4.0;
                                if (SessionLcode.ToString().ToUpper() == "PRECOT - A".ToString().ToUpper() || SessionLcode.ToString().ToUpper() == "PRECOT - B".ToString().ToUpper() ||
                                    SessionLcode.ToString().ToUpper() == "PRECOT - C" || SessionLcode.ToString().ToUpper() == "PRECOT - D".ToString().ToUpper())
                                {
                                    if (Shift_Name_Store1 == "SHIFT3")
                                    {
                                        Calculate_Attd_Work_Time = 7.00;
                                    }
                                    else
                                    {
                                        Calculate_Attd_Work_Time = 8.00;
                                    }
                                }
                                else
                                {
                                    Calculate_Attd_Work_Time = 8.00;
                                }
                            }


                            string Wages_Name_Check = "";
                            DataTable MDS_DS = new DataTable();
                            Wages_Name_Check = Emp_DS.Rows[intRow]["Wages"].ToString();
                            //SSQL = "Select * from Employee_MST where MachineID='" + OT_Week_OFF_Machine_No + "' and CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            //MDS_DS = objdata.RptEmployeeMultipleDetails(SSQL);
                            //if (MDS_DS.Rows.Count != 0)
                            //{
                            //    Wages_Name_Check = MDS_DS.Rows[0]["Wages"].ToString();
                            //}
                            //if(((Wages_Name_Check).ToUpper()== ("STAFF")) || ((Wages_Name_Check).ToUpper() == ("Watch & Ward").ToUpper()) || ((Wages_Name_Check).ToUpper()== ("Manager").ToUpper()))
                            //{
                            //    Calculate_Attd_Work_Time = 8;
                            //}
                            //else
                            //{
                            //    Calculate_Attd_Work_Time = 8;
                            //}

                            string Employee_Work_Time = "0.0";
                            string[] Timing_Spilit = Emp_Total_Work_Time_1.Split(':');
                            Employee_Work_Time = Timing_Spilit[0].ToString() + "." + Timing_Spilit[1].ToString();
                            halfPresent = "0"; //Half Days Calculate Start
                                               //if (time_Check_dbl >= Calculate_Attd_Work_Time_half && time_Check_dbl < Calculate_Attd_Work_Time)
                            if (Convert.ToDouble(time_Check_dbl) >= Calculate_Attd_Work_Time_half && Convert.ToDouble(time_Check_dbl) < Calculate_Attd_Work_Time)
                            {
                                isPresent = true;
                                halfPresent = "1";
                            }
                            //Half Days Calculate End
                            //if (time_Check_dbl >= Calculate_Attd_Work_Time)
                            if (Convert.ToDouble(time_Check_dbl) >= Calculate_Attd_Work_Time)
                            {
                                isPresent = true;
                                halfPresent = "0";
                            }
                        }

                        //Shift Check Code Start
                        DataTable Shift_Ds = new DataTable();
                        string Start_IN = "";
                        string End_In = "";


                        DateTime ShiftdateStartIN_Check = new DateTime();
                        DateTime ShiftdateEndIN_Check = new DateTime();
                        DateTime EmpdateIN_Check = new DateTime();
                        //if( isPresent == true)
                        //{
                        //    Shift_Check_blb_Check = false;
                        //    if((Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("STAFF")) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper()== ("Watch & Ward")))
                        //    {
                        //        Employee_Shift_Name_DB = "GENERAL";
                        //    }
                        //    else
                        //    {

                        //        //Shift Master Check Code Start
                        //        SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ShiftDesc <> 'GENERAL' Order by ShiftDesc Asc";
                        //        Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                        //        if(Shift_Ds.Rows.Count != 0 )
                        //        {
                        //            SSQL = "Select * from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ShiftDesc like '%SHIFT%'";
                        //            Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                        //            Shift_Check_blb = false;
                        //            for(K = 0;K < Shift_Ds.Rows.Count;K++)
                        //            {
                        //                Start_IN = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["StartIN"].ToString();
                        //                End_In = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["EndIN"].ToString();

                        //                ShiftdateStartIN_Check = Convert.ToDateTime(Start_IN);
                        //                ShiftdateEndIN_Check = Convert.ToDateTime(End_In);
                        //                EmpdateIN_Check = Convert.ToDateTime(Employee_Punch);
                        //                if(EmpdateIN_Check >= ShiftdateStartIN_Check && EmpdateIN_Check <= ShiftdateEndIN_Check)
                        //                {
                        //                    Employee_Shift_Name_DB = Shift_Ds.Rows[K]["ShiftDesc"].ToString();
                        //                    Shift_Check_blb_Check = true ;
                        //                    break;
                        //                }
                        //            }
                        //            if(Shift_Check_blb_Check == false)
                        //            {
                        //                Employee_Shift_Name_DB = "No Shift";
                        //            }
                        //        }
                        //        else
                        //        {
                        //            Employee_Shift_Name_DB = "No Shift";
                        //        }
                        //        //Shift Master Check Code End

                        //    }
                        //}
                        //else
                        //{
                        //    Shift_Name_Store = "No Shift";
                        //}



                        //if (Time_IN_Str != "")
                        //{
                        //    Shift_Check_blb_Check = false;
                        //    //if ((Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("STAFF")) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Watch & Ward").ToUpper()) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() ==("Manager").ToUpper()))
                        //    //{
                        //    //    Employee_Shift_Name_DB = "GENERAL";
                        //    //}
                        //    //else
                        //    //{

                        //    //Shift Master Check Code Start
                        //    //SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ShiftDesc <> 'GENERAL' Order by ShiftDesc Asc";

                        //    SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        //    if (Emp_DS.Rows[intRow]["ShiftType"].ToString().ToUpper() == "GENERAL".ToString().ToUpper())
                        //    {
                        //        SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                        //    }
                        //    else
                        //    {
                        //        SSQL = SSQL + " And ShiftDesc <> 'GENERAL'";
                        //    }
                        //    SSQL = SSQL + " Order by ShiftDesc Asc";
                        //    Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                        //    if (Shift_Ds.Rows.Count != 0)
                        //    {
                        //        SSQL = "Select * from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'"; //And ShiftDesc like '%SHIFT%'";
                        //                                                                                                                   //if ((Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("STAFF")) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Watch & Ward").ToUpper()) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Manager").ToUpper()))
                        //                                                                                                                   //{
                        //                                                                                                                   //    SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                        //                                                                                                                   //}
                        //                                                                                                                   //else
                        //                                                                                                                   //{
                        //                                                                                                                   //    SSQL = SSQL + " And ShiftDesc like '%SHIFT%'";
                        //                                                                                                                   //}

                        //        if (Emp_DS.Rows[intRow]["ShiftType"].ToString().ToUpper() == "GENERAL".ToString().ToUpper()) // || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Watch & Ward").ToUpper()) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Manager").ToUpper()))
                        //        {
                        //            SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                        //        }
                        //        else
                        //        {
                        //            SSQL = SSQL + " And ShiftDesc like '%SHIFT%'";
                        //        }

                        //        Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                        //        Shift_Check_blb = false;
                        //        for (K = 0; K < Shift_Ds.Rows.Count; K++)
                        //        {
                        //            Start_IN = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["StartIN"].ToString();
                        //            End_In = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["EndIN"].ToString();

                        //            ShiftdateStartIN_Check = Convert.ToDateTime(Start_IN);
                        //            ShiftdateEndIN_Check = Convert.ToDateTime(End_In);
                        //            EmpdateIN_Check = Convert.ToDateTime(Employee_Punch);
                        //            if (EmpdateIN_Check >= ShiftdateStartIN_Check && EmpdateIN_Check <= ShiftdateEndIN_Check)
                        //            {
                        //                Employee_Shift_Name_DB = Shift_Ds.Rows[K]["ShiftDesc"].ToString();
                        //                Shift_Check_blb_Check = true;
                        //                break;
                        //            }
                        //        }
                        //        if (Shift_Check_blb_Check == false)
                        //        {
                        //            Employee_Shift_Name_DB = "No Shift";
                        //        }
                        //    }
                        //    else
                        //    {
                        //        Employee_Shift_Name_DB = "No Shift";
                        //    }
                        //    //Shift Master Check Code End

                        //    //}
                        //}
                        //else
                        //{
                        //    Shift_Name_Store = "No Shift";
                        //    Employee_Shift_Name_DB = "No Shift";
                        //}

                        //Shift Check Code End



                        string ShiftType = "";
                        string Pre_Abs = "";
                        if (isPresent == true)
                        {

                            if (Employee_Shift_Name_DB != "No Shift")
                            {
                                ShiftType = "Proper";

                                if (halfPresent == "1")
                                {
                                    Pre_Abs = "Half Day";
                                }
                                else
                                {
                                    Pre_Abs = "Present";
                                }

                            }
                            else
                            {
                                ShiftType = "Mismatch";

                                if (halfPresent == "1")
                                {
                                    Pre_Abs = "Half Day";
                                }
                                else
                                {
                                    Pre_Abs = "Present";
                                }

                            }

                        }
                        else
                        {

                            if (INTime == "" && OUTTime == "")
                            {
                                ShiftType = "Leave";
                                Employee_Shift_Name_DB = "Leave";
                                Pre_Abs = "Leave";

                            }
                            else if (INTime == "")
                            {
                                if (OUTTime != "")
                                {
                                    ShiftType = "Improper";
                                }
                                Pre_Abs = "Absent";

                            }
                            else if (OUTTime == "")
                            {
                                if (INTime != "")
                                {
                                    ShiftType = "Improper";
                                }
                                Pre_Abs = "Absent";

                            }
                            else if (INTime != "" && OUTTime != "")
                            {
                                ShiftType = "Absent";
                                Pre_Abs = "Absent";

                            }
                        }

                        //LateIN & EarlyOUT Check by Selva
                        string LateIN = "";
                        string EarlyOUT = "";
                        string EmpIN = "";
                        string EmpOUT = "";
                        string StartOUT = "";
                        string EndOUT = "";

                        if (Time_IN_Str != "")
                        {



                            DateTime ShiftStartOUT_Check;
                            DateTime ShiftEndOUT_Check;
                            DateTime EmpdateOUT_Check;

                            SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And ShiftDesc = '" + Employee_Shift_Name_DB + "'";
                            SSQL = SSQL + " Order by ShiftDesc Asc";
                            Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                            if (Shift_Ds.Rows.Count != 0)
                            {
                                SSQL = "Select * from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'"; //And ShiftDesc like '%SHIFT%'";
                                SSQL = SSQL + " And ShiftDesc = '" + Employee_Shift_Name_DB + "'";

                                Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                                Shift_Check_blb = false;
                                for (K = 0; K < Shift_Ds.Rows.Count; K++)
                                {
                                    //  Start_IN = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["StartIN"].ToString();
                                    End_In = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["StartTime"].ToString();

                                    ShiftdateEndIN_Check = Convert.ToDateTime(End_In);

                                    EmpdateIN_Check = Convert.ToDateTime(Employee_Punch);
                                    if (EmpdateIN_Check > ShiftdateEndIN_Check)
                                    {
                                        TimeSpan ts;
                                        ts = EmpdateIN_Check - ShiftdateEndIN_Check;
                                        LateIN = ts.Hours.ToString("00") + ":" + ts.Minutes.ToString("00");
                                        Shift_Check_blb = true;
                                        break;
                                    }

                                }
                                if ((Employee_Shift_Name_DB != "No Shift" && Employee_OUT_PUNCH != ""))
                                {
                                    SSQL = "";
                                    SSQL = "Select * from Shift_mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " and ShiftDesc='" + Employee_Shift_Name_DB + "'";
                                    DataTable dt_ = new DataTable();
                                    dt_ = objdata.RptEmployeeMultipleDetails(SSQL);
                                    if (dt_.Rows.Count > 0)
                                    {
                                        //  Start_IN = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[0]["StartIN"].ToString();
                                        //  End_In = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[0]["EndIN"].ToString();
                                        StartOUT = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(dt_.Rows[0]["StartOUT_Days"])).ToString("dd/MM/yyyy") + " " + dt_.Rows[0]["EndTime"].ToString();
                                        //   EndOUT = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndOUT_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[0]["EndOUT"].ToString();
                                        EmpdateOUT_Check = Convert.ToDateTime(Employee_OUT_PUNCH);
                                        ShiftStartOUT_Check = Convert.ToDateTime(StartOUT);

                                        if (EmpdateOUT_Check < ShiftStartOUT_Check)
                                        {
                                            TimeSpan ts;
                                            ts = ShiftStartOUT_Check - EmpdateOUT_Check;
                                            EarlyOUT = ts.Hours.ToString("00") + ":" + ts.Minutes.ToString("00");
                                            Shift_Check_blb = true;
                                            //break;
                                        }
                                    }

                                }
                            }
                        }


                        //Week OF Day Check
                        bool Check_Week_Off_DOJ = false;
                        string Attn_Date_Day = DateTime.Parse(Date_Value_Str).DayOfWeek.ToString();
                        if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())
                        {

                            //'Check DOJ Date to Report Date
                            DateTime Week_Off_Date;
                            DateTime WH_DOJ_Date_Format;

                            if (((Emp_DS.Rows[intRow]["Wages"].ToString().Trim().ToUpper()) == ("STAFF").ToUpper()) || ((Emp_DS.Rows[intRow]["Wages"].ToString().Trim().ToUpper()) == ("Watch & Ward").ToUpper()))
                            {
                                if (DOJ_Date_Str == "")
                                {
                                    Week_Off_Date = Convert.ToDateTime(Date_Value_Str); //Report Date
                                    WH_DOJ_Date_Format = Convert.ToDateTime(DOJ_Date_Str);
                                    if (WH_DOJ_Date_Format <= Week_Off_Date)
                                    {
                                        Check_Week_Off_DOJ = true;
                                    }
                                    else
                                    {
                                        Check_Week_Off_DOJ = false;
                                    }
                                }
                                else
                                {
                                    Check_Week_Off_DOJ = true;
                                }
                            }
                            else
                            {
                                Check_Week_Off_DOJ = true;
                            }

                            Month_WH_Count = Month_WH_Count + 1;
                            if (isPresent == true)
                            {
                                if (NFH_Day_Check == false)
                                {
                                    if (halfPresent == "1")
                                    {
                                        Present_WH_Count = Convert.ToDecimal(Convert.ToDouble(Present_WH_Count) + (0.5));
                                    }
                                    else if (halfPresent == "0")
                                    {
                                        Present_WH_Count = Present_WH_Count + 1;
                                    }
                                }
                            }

                        }

                        if (isPresent == true)
                        {
                            if (halfPresent == "1")
                            {
                                Present_Count = Convert.ToDecimal(Convert.ToDouble(Present_Count) + (0.5));
                            }
                            else if (halfPresent == "0")
                            {
                                Present_Count = Present_Count + 1;
                            }
                        }
                        else
                        {
                            Appsent_Count = Appsent_Count + 1;
                        }
                        //'colIndex += shiftCount
                        //intK += 1


                        //OT Hrs Checking
                        string OT_Hrs_Save = "0";
                        string HRS_Eligible_Checking = "0";
                        if (Emp_DS.Rows[intRow]["OTEligible"].ToString().ToUpper() == "Yes".ToString().ToUpper())
                        {
                            string[] Hrs_Spilit1 = Emp_Total_Work_Time_1.Split(':');
                            string Hrs_Str1 = Hrs_Spilit1[0].ToString();
                            if (Convert.ToDecimal(time_Check_dbl) >= Convert.ToDecimal(9))
                            {
                                string Minutes_Str1 = Hrs_Spilit1[1].ToString();
                                string Minus_Add1 = "0";
                                string Final_Hours1 = "0";
                                //if (Convert.ToDouble(Minutes_Str1) >= 11 && Convert.ToDouble(Minutes_Str1) <= 20)
                                //{
                                //    Minus_Add1 = "0.25";
                                //}
                                //if (Convert.ToDouble(Minutes_Str1) >= 21 && Convert.ToDouble(Minutes_Str1) <= 40)
                                //{
                                //    Minus_Add1 = "0.50";
                                //}
                                //if (Convert.ToDouble(Minutes_Str1) >= 41 && Convert.ToDouble(Minutes_Str1) <= 59)
                                //{
                                //    Minus_Add1 = "1";
                                //}

                                Final_Hours1 = ((Convert.ToDecimal(time_Check_dbl) - Convert.ToDecimal(8))).ToString();
                                OT_Hrs_Save = Final_Hours1;
                            }
                        }

                        //OT Hours Save Table

                        //Attendance Status
                        if (Pre_Abs == "Half Day")
                        {
                            Shift_Off_Status = "1";
                        }
                        else if (Pre_Abs == "Half Day" && Employee_Shift_Name_DB == "No Shift")
                        {
                            Shift_Off_Status = "2";
                        }
                        else
                        {
                            Shift_Off_Status = "3";
                        }


                        if (Pre_Abs == "Present")
                        {
                            Attn_Status = "P";
                        }
                        else if (Pre_Abs == "Half Day")
                        {
                            if (Pre_Abs == "Half Day")
                            {
                                Attn_Status = "P/A";
                            }
                            if (Pre_Abs == "Half Day" && Employee_Shift_Name_DB == "No Shift")
                            {
                                Attn_Status = "A/P";
                            }
                        }
                        else
                        {
                            Attn_Status = "A";
                        }


                        if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())
                        {
                            Attn_Status = "WO";
                        }

                        if (Present_WH_Count == Convert.ToDecimal(1) || Present_WH_Count == Convert.ToDecimal(0.5))
                        {
                            Attn_Status = "WP";
                        }

                        SSQL = "Select * from  Leave_Register_Mst where EmpNo = '" + Machine_ID_Str + "' and CompCode = '" + SessionCcode + "' ";
                        SSQL = SSQL + " And LocCode = '" + SessionLcode + "' and LeaveStatus = '3'";
                        SSQL += " And Convert(datetime,'" + Convert.ToDateTime(Date_Value_Str).ToString("dd/MM/yyyy") + "',103) ";
                        SSQL = SSQL + " between convert(datetime, FromDate,103) and convert(datetime, ToDate,103)";

                        DataTable dt_leave = objdata.RptEmployeeMultipleDetails(SSQL);


                        //if (dt_leave.Rows.Count > 0)
                        //{
                        //    Automatic_Status_Str = "Manual";
                        //    Attn_Status = dt_leave.Rows[0]["LOP"].ToString();
                        //    if (Convert.ToDecimal(dt_leave.Rows[0]["TotalDays"].ToString()) <= 1)
                        //    {
                        //        LeaveTaken = dt_leave.Rows[0]["TotalDays"].ToString();
                        //        Hours = "0";
                        //    }
                        //    else
                        //    {
                        //        LeaveTaken = "1";
                        //        Hours = "0";
                        //    }
                        //}


                        if (dt_leave.Rows.Count > 0)
                        {
                            if (Attn_Status == "A")
                            {
                                Attn_Status = dt_leave.Rows[0]["LOP"].ToString();
                            }
                            else
                            {
                                if (Attn_Status == "P/A")
                                {
                                    Attn_Status = "P/" + dt_leave.Rows[0]["LOP"].ToString();
                                }
                                else if (Attn_Status == "A/P")
                                {
                                    Attn_Status = dt_leave.Rows[0]["LOP"].ToString() + "/P";
                                }
                                else
                                {
                                    Attn_Status = "P/" + dt_leave.Rows[0]["LOP"].ToString();
                                }
                            }

                            if (Convert.ToDecimal(dt_leave.Rows[0]["TotalDays"].ToString()) <= 1)
                            {
                                LeaveTaken = dt_leave.Rows[0]["TotalDays"].ToString();
                                Hours = "0";
                            }
                            else
                            {
                                LeaveTaken = "1";
                                Hours = "0";
                            }
                        }

                        SSQL = "Select * from Onduty_Mst where Convert(datetime,'" + Convert.ToDateTime(Date_Value_Str).ToString("dd/MM/yyyy") + "',103) between convert(datetime,ONDutyFromDate,103)";
                        SSQL = SSQL + " and convert(datetime,ONDutyToDate,103) and Status='3' and TokenNo='" + Machine_ID_Str + "'";
                        DataTable DT_O = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (DT_O.Rows.Count > 0)
                        {
                            Automatic_Status_Str = "Manual";
                            if (DT_O.Rows[0]["WorkType"].ToString() == "Work From Home")
                            {
                                Attn_Status = "WFH";
                            }
                            else if (DT_O.Rows[0]["WorkType"].ToString() == "Work On Holiday")
                            {
                                Attn_Status = "WOH";
                            }
                            else if (DT_O.Rows[0]["WorkType"].ToString() == "Work Hours")
                            {
                                Attn_Status = "WH";
                            }
                            else if (DT_O.Rows[0]["WorkType"].ToString() == "Extra Hours")
                            {
                                Attn_Status = "EH";
                            }
                            else
                            {
                                if (Attn_Status == "A")
                                {
                                    Attn_Status = "OD";
                                }
                                else
                                {
                                    if (Attn_Status == "P/A")
                                    {
                                        Attn_Status = "P/OD";
                                    }
                                    else if (Attn_Status == "A/P")
                                    {
                                        Attn_Status = "OD/P";
                                    }
                                }
                            }
                            if (Convert.ToDecimal(DT_O.Rows[0]["Days"].ToString()) <= 1)
                            {
                                LeaveTaken = DT_O.Rows[0]["Days"].ToString();
                                Hours = DT_O.Rows[0]["Total_hrs"].ToString();
                            }
                            else
                            {
                                LeaveTaken = "1";
                                Hours = "0";
                            }
                        }

                        SSQL = "Select * from MstPermission where EmpNo = '" + Machine_ID_Str + "' and Convert(date,FDate,103)=CONVERT(Datetime,'" + Date_Value_Str + "',103)";
                        SSQL = SSQL + " and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and Status='3'";

                        DataTable DT_P = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (DT_P.Rows.Count > 0)
                        {
                            Automatic_Status_Str = "Manual";
                            Attn_Status = "P";
                            LeaveTaken = "0";
                            Hours = DT_P.Rows[0]["PerMin"].ToString();
                        }

                        SSQL = "Select * from NFH_Mst where CONVERT(date,Datestr,103) >= CONVERT(date,'" + Date_Value_Str + "',103) and CONVERT(date,Datestr,103) <= CONVERT(date,'" + Date_Value_Str + "',103)";
                        SSQL += " And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        DataTable NFH = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (NFH.Rows.Count > 0)
                        {
                            Attn_Status = "H";
                        }


                        //string SSQL = "";
                        DataTable DT_Check = new DataTable();
                        DataTable mDataSet = new DataTable();
                        //Update Employee Worked_Days
                        //SSQL = "Select * from LogTime_Days where MachineID='" + Get_Machine_ID + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Attn_Date_Str='" + Date_Value_Str + "'";
                        //mDataSet = objdata.RptEmployeeMultipleDetails(SSQL);
                        //if (mDataSet.Rows.Count != 0)
                        //{

                        SSQL = "Delete from LogTime_Days where MachineID='" + Get_Machine_ID + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And Attn_Date_Str='" + Date_Value_Str + "'";

                        objdata.RptEmployeeMultipleDetails(SSQL);

                        //    //SSQL = "Delete from OTHours where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And TranDate='" + Date_Value_Str + "'";
                        //    //objdata.RptEmployeeMultipleDetails(SSQL);


                        //}
                        SSQL = " Select * from OTHours where trandate='" + Date_Value_Str + "' and TokenNo='" + Emp_DS.Rows[intRow]["ExistingCode"] + "' and status='3' and CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
                        DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (DT_Check.Rows.Count == 0)
                        {

                            SSQL = " Select * from OTHours where trandate='" + Date_Value_Str + "' and TokenNo='" + Emp_DS.Rows[intRow]["ExistingCode"] + "' and CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
                            DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                            if (DT_Check.Rows.Count > 0)
                            {
                                string status = DT_Check.Rows[0]["Status"].ToString();
                                if (status == "0")
                                {
                                    SSQL = "Delete from OTHours where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "' And TranDate='" + Date_Value_Str + "' and TokenNo='" + Emp_DS.Rows[intRow]["ExistingCode"] + "'";
                                    objdata.RptEmployeeMultipleDetails(SSQL);

                                    if (OT_Hrs_Save != "0")
                                    {
                                        SSQL = "Insert Into OTHours(Ccode,Lcode,EmpName,Dept,TokenNo,InTime,OutTime,OTHrs,TranDate,Status,SubSection) Values('" + SessionCcode + "',";
                                        SSQL = SSQL + " '" + SessionLcode + "','" + Emp_DS.Rows[intRow]["FirstName"] + "','" + Emp_DS.Rows[intRow]["DeptName"] + "','" + Emp_DS.Rows[intRow]["ExistingCode"] + "','" + INTime + "','" + OUTTime + "',";
                                        SSQL = SSQL + " '" + OT_Hrs_Save + "','" + Date_Value_Str + "','" + status + "','" + Emp_DS.Rows[intRow]["SubSection_Name"].ToString() + "')";
                                        objdata.RptEmployeeMultipleDetails(SSQL);
                                    }
                                }

                            }
                            else
                            {
                                if (OT_Hrs_Save != "0")
                                {
                                    SSQL = "Insert Into OTHours(Ccode,Lcode,EmpName,Dept,TokenNo,InTime,OutTime,OTHrs,TranDate,Status,SubSection) Values('" + SessionCcode + "',";
                                    SSQL = SSQL + " '" + SessionLcode + "','" + Emp_DS.Rows[intRow]["FirstName"] + "','" + Emp_DS.Rows[intRow]["DeptName"] + "','" + Emp_DS.Rows[intRow]["ExistingCode"] + "','" + INTime + "','" + OUTTime + "',";
                                    SSQL = SSQL + " '" + OT_Hrs_Save + "','" + Date_Value_Str + "','0','" + Emp_DS.Rows[intRow]["SubSection_Name"].ToString() + "')";
                                    objdata.RptEmployeeMultipleDetails(SSQL);
                                }
                            }
                        }

                        SSQL = "Insert Into LogTime_Days(CompCode,LocCode,MachineID,ExistingCode,FirstName,LastName,DeptName,";
                        SSQL = SSQL + " Designation,DOJ,Wages,Present,Wh_Check,Wh_Count,Wh_Present_Count,Shift,Total_Hrs,Attn_Date_Str,Attn_Date,";
                        SSQL = SSQL + " TimeIN,TimeOUT,Total_Hrs1,TypeName,Present_Absent,Division,Multi_IN,Multi_OUT,OT_Hrs,LateIN,EarlyOUT,Attn_Status,";
                        SSQL = SSQL + " EntryStatus,ShiftOffStatus,LeaveTaken,TakenHours,CreateBy,CreateOn)";
                        SSQL = SSQL + " Values('" + SessionCcode + "','" + SessionLcode + "','" + Get_Machine_ID + "','" + Emp_DS.Rows[intRow]["ExistingCode"] + "',";
                        SSQL = SSQL + " '" + Emp_DS.Rows[intRow]["FirstName"] + "','" + Emp_DS.Rows[intRow]["LastName"] + "',";
                        SSQL = SSQL + " '" + Emp_DS.Rows[intRow]["DeptName"] + "','" + Emp_DS.Rows[intRow]["Designation"] + "',";
                        SSQL = SSQL + " '" + Emp_DS.Rows[intRow]["DOJ"] + "','" + Emp_DS.Rows[intRow]["Wages"] + "','" + Present_Count + "',";
                        SSQL = SSQL + " '" + Check_Week_Off_DOJ + "','" + Month_WH_Count + "','" + Present_WH_Count + "','" + Employee_Shift_Name_DB + "',";
                        SSQL = SSQL + " '" + time_Check_dbl + "','" + Date_Value_Str + "','" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + "',";
                        SSQL = SSQL + " '" + INTime + "','" + OUTTime + "','" + Emp_Total_Work_Time_1 + "','" + ShiftType + "','" + Pre_Abs + "',";
                        SSQL = SSQL + " '" + Emp_DS.Rows[intRow]["Division"].ToString() + "','" + Multi_IN_Store + "','" + Multi_OUT_Store + "',";
                        SSQL = SSQL + " '" + OT_Hrs_Save + "','" + LateIN + "','" + EarlyOUT + "','" + Attn_Status + "','" + Automatic_Status_Str + "',";
                        SSQL = SSQL + " '" + Employee_Shift_Name_DB + "','" + LeaveTaken + "','" + Hours + "','" + SessionUserName + "',GetDate())";
                        objdata.RptEmployeeMultipleDetails(SSQL);


                        //Log_ImproperDays
                        //if (ShiftType.ToUpper().ToString() == "Improper".ToUpper().ToString())
                        //{
                        //    SSQL = "Select * from Log_ImproperDays where MachineID='" + Get_Machine_ID + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Attn_Date_Str='" + Date_Value_Str + "'";
                        //    mDataSet = objdata.RptEmployeeMultipleDetails(SSQL);
                        //    if (mDataSet.Rows.Count != 0)
                        //    {
                        //        SSQL = "Delete from Log_ImproperDays where MachineID='" + Get_Machine_ID + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Attn_Date_Str='" + Date_Value_Str + "'";
                        //        objdata.RptEmployeeMultipleDetails(SSQL);
                        //    }
                        //    SSQL = "Insert Into Log_ImproperDays(CompCode,LocCode,MachineID,ExistingCode,Attn_Date_Str,TimeIN,TimeOUT,Total_Hrs1,TypeName,Total_Hrs) Values('" + SessionCcode + "','" + SessionLcode + "',";
                        //    SSQL = SSQL + "'" + Get_Machine_ID + "','" + Emp_DS.Rows[intRow]["ExistingCode"] + "','" + Date_Value_Str + "','" + INTime + "','" + OUTTime + "','" + Emp_Total_Work_Time_1 + "',";
                        //    SSQL = SSQL + "'" + ShiftType + "','" + time_Check_dbl + "')";
                        //    objdata.RptEmployeeMultipleDetails(SSQL);
                        //}


                        Present_Count = 0;
                        Check_Week_Off_DOJ = false;
                        Month_WH_Count = 0;
                        Present_WH_Count = 0;
                        Employee_Shift_Name_DB = "No Shift";
                        //'Employee_Shift_Name_DB
                        //'Final_Count = Present_Count
                        //'Month_WH_Count
                        //'Present_WH_Count
                        //'time_Check_dbl
                    }

                    intI += 1;
                    Total_Days_Count = 0;
                    Final_Count = 0;
                    Appsent_Count = 0;
                    Present_Count = 0;
                    //Month_WH_Count = 0;
                    Present_WH_Count = 0;
                    NFH_Days_Count = 0;
                    NFH_Days_Present_Count = 0;
                }
            }
        }
        catch (Exception ex)
        {

        }
    }


    public void Get_Working_Days_Save_DB_09082023(string Get_Machine_ID, string Get_Punching_Date1, string Get_Punching_Date2)
    {
        try
        {
            long Random_No_Fixed = 1;
            DateTime Date1 = Convert.ToDateTime(Get_Punching_Date1);
            DateTime Date2 = Convert.ToDateTime(Get_Punching_Date2);

            int daycount = (int)((Date2 - Date1).TotalDays);
            int daysAdded = daycount + 1;

            int intI;
            int intK;
            int intCol;
            string Fin_Year = "";
            string Months_Full_Str = "";
            string Date_Col_Str = "";
            int Month_Int = 1;
            string Spin_Machine_ID_Str = "";

            string[] Time_Minus_Value_Check;

            DataTable mLocalDS = new DataTable();

            DataTable mLocalDS1 = new DataTable();

            //Attn_Flex Col Add Var
            string[] Att_Date_Check;
            string Att_Already_Date_Check;
            string Att_Year_Check = "";
            int Month_Name_Change;
            string halfPresent = "0";
            int EPay_Total_Days_Get = 0;
            intCol = 4;
            Month_Name_Change = 1;


            EPay_Total_Days_Get = 1;

            intI = 2;
            intK = 1;

            bool ErrFlag = false;


            DataTable Emp_DS = new DataTable();

            SSQL = "Select * from Employee_Mst where CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "'";
            SSQL = SSQL + " And MachineID='" + Get_Machine_ID + "'";
            Emp_DS = objdata.RptEmployeeMultipleDetails(SSQL);

            if (Emp_DS.Rows.Count > 0)
            {
                ErrFlag = false;
            }
            else
            {
                ErrFlag = true;
            }
            if (!ErrFlag)
            {

                for (int intRow = 0; intRow < Emp_DS.Rows.Count; intRow++)
                {
                    intK = 1;

                    string Emp_Total_Work_Time_1 = "00:00";
                    //Get Employee Week OF DAY
                    DataTable DS_WH = new DataTable();
                    string Emp_WH_Day;
                    string DOJ_Date_Str;
                    string MachineID1 = Emp_DS.Rows[intRow]["MachineID"].ToString();

                    DOJ_Date_Str = Emp_DS.Rows[intRow]["DOJ"].ToString();

                    int colIndex = intK;
                    string DayofWeekName = "";
                    decimal Weekoff_Count = 0;
                    isPresent = false;
                    bool isWHPresent = false;
                    decimal Present_Count = 0;
                    decimal Present_WH_Count = 0;
                    int Appsent_Count = 0;
                    decimal Final_Count = 0;
                    decimal Total_Days_Count = 0;
                    string Already_Date_Check;
                    int Days_Insert_RowVal = 0;
                    decimal FullNight_Shift_Count = 0;
                    int NFH_Days_Count = 0;
                    decimal NFH_Days_Present_Count = 0;
                    Already_Date_Check = "";
                    string Year_Check = "";
                    string Time_IN_Str = "";
                    string Time_Out_Str = "";
                    int g = 1;

                    double OT_Time;

                    OT_Time = 0;

                    string INTime = "";
                    string Multi_IN_Store = "";
                    string Multi_OUT_Store = "";
                    string OUTTime = "";

                    for (intCol = 0; (intCol <= (daysAdded - 1)); intCol++)
                    {

                        Emp_Total_Work_Time_1 = "00:00";
                        string Machine_ID_Str = "";
                        string OT_Week_OFF_Machine_No;
                        string Date_Value_Str = "";
                        string Total_Time_get = "";
                        string Final_OT_Work_Time_1 = "";
                        string Attn_Status = "";
                        string LeaveTaken = "0";
                        string Hours = "0";
                        string Shift_Off_Status = "";
                        //DataSet mLocalDS = new DataSet();

                        //DataTable mLocalDS = new DataTable();

                        decimal Month_WH_Count = 0;
                        int j = 0;
                        double time_Check_dbl = 0;
                        string Date_Value_Str1 = "";
                        string Employee_Shift_Name_DB = "No Shift";
                        isPresent = false;
                        isWHPresent = false;

                        //Shift Change Check Variable Declaration Start
                        DateTime InTime_Check = new DateTime();
                        DateTime InToTime_Check = new DateTime();
                        TimeSpan InTime_TimeSpan;
                        string From_Time_Str = "";
                        string To_Time_Str = "";
                        //DataSet DS_InTime = new DataSet();
                        DataTable DS_Time = new DataTable();
                        //DataSet DS_Time = new DataSet();
                        DataTable DS_InTime = new DataTable();
                        DateTime EmpdateIN_Change = new DateTime();
                        DataTable InsertData = new DataTable();
                        string Final_InTime = "";
                        string Final_OutTime = "";
                        string Final_Shift = "";

                        int K = 0;
                        bool Shift_Check_blb = false;
                        string Shift_Start_Time_Change;
                        string Shift_End_Time_Change;
                        string Employee_Time_Change = "";
                        DateTime ShiftdateStartIN_Change = new DateTime();
                        DateTime ShiftdateEndIN_Change = new DateTime();

                        //Shift Change Check Variable Declaration End
                        string Employee_Punch = "";
                        string Employee_OUT_PUNCH = "";
                        Spin_Machine_ID_Str = Emp_DS.Rows[intRow]["MachineID"].ToString();

                        if (Spin_Machine_ID_Str == "1015")
                        {
                            Spin_Machine_ID_Str = "1015";
                        }

                        Machine_ID_Str = Emp_DS.Rows[intRow]["MachineID"].ToString();//UTF8Encryption()
                                                                                     //Machine_ID_Str = Emp_DS.Rows[intRow]["MachineID_Encrypt"].ToString();
                        OT_Week_OFF_Machine_No = Emp_DS.Rows[intRow]["MachineID"].ToString();
                        Date_Value_Str = Convert.ToDateTime(Get_Punching_Date1).AddDays(intCol).ToShortDateString();
                        Date_Value_Str1 = Convert.ToDateTime(Date_Value_Str).AddDays(1).ToShortDateString();

                        string Out_Punch_Date = Convert.ToDateTime(Get_Punching_Date1).AddDays(-1).ToShortDateString();
                        string Previous_Date = Convert.ToDateTime(Date_Value_Str).AddDays(-1).ToShortDateString();


                        //Weekly off upload table check
                        DateTime da = Convert.ToDateTime(Date_Value_Str.ToString());
                        string UploadMonth = da.ToString("MMMM");
                        string UploadYear = da.Year.ToString();
                        DataTable DT_WH_UP = new DataTable();
                        SSQL = "Select * from Mstweekoff_Upload_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And EmpNo='" + Emp_DS.Rows[intRow]["MachineID"].ToString() + "' And Month='" + UploadMonth + "' And Year='" + UploadYear + "'";
                        DT_WH_UP = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (DT_WH_UP.Rows.Count != 0)
                        {
                            Emp_WH_Day = DT_WH_UP.Rows[0]["Weekoff"].ToString();
                        }
                        else
                        {
                            Emp_WH_Day = Emp_DS.Rows[intRow]["WeekOff"].ToString();
                        }


                        //TimeIN Get

                        Multi_IN_Store = "";
                        Multi_OUT_Store = "";
                        string Check_Previous_Date_S3 = "No";
                        Automatic_Status_Str = "Automatic";

                        //SSQL = "Select Top 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                        //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";
                        //mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                        //check with Previous Day Shift3
                        SSQL = "Select Top 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Previous_Date).ToString("yyyy/MM/dd") + " " + "19:00' ";
                        SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:45' Order by TimeIN ASC";

                        mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (mLocalDS.Rows.Count != 0)
                        {
                            SSQL = "Select Top 1 TimeOut from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And TimeOut >='" + Convert.ToDateTime(Previous_Date).ToString("yyyy/MM/dd") + " " + "11:00' ";
                            SSQL = SSQL + " And TimeOut <='" + Convert.ToDateTime(Previous_Date).ToString("yyyy/MM/dd") + " " + "22:59' Order by TimeOut ASC";
                            mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (mLocalDS.Rows.Count == 0)
                            {
                                Check_Previous_Date_S3 = "Yes";

                                // 1st IN and 1st Out Method  24072023
                                //SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' ";
                                //SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:50' Order by TimeIN ASC";

                                SSQL = "Select Top 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' ";
                                SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:50' Order by TimeIN ASC";

                                mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                                //Old
                                //SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "11:30' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "06:30' Order by TimeIN ASC";
                                //mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                            }
                            else
                            {
                                // 1st IN and 1st Out Method  24072023
                                //SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' ";
                                //SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";

                                SSQL = "Select Top 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' ";
                                SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";

                                mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                            }
                        }
                        else
                        {
                            // 1st IN and 1st Out Method  24072023
                            //SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                            //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' And ";
                            //SSQL = SSQL + " TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";


                            SSQL = "Select Top 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' And ";
                            SSQL = SSQL + " TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";

                            mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                        }

                        if (Machine_ID_Str == "HqkNX5fl7DFCIm9t/Zq5Fw==")
                        {
                            Machine_ID_Str = "HqkNX5fl7DFCIm9t/Zq5Fw==";
                        }

                        ///Shift Check And Out Query Change
                        DataTable Shift_Ds1 = new DataTable();
                        string Start_IN1 = "";
                        string End_In1 = "";
                        string Shift_Name_Store1 = "No Shift";
                        DateTime ShiftdateStartIN_Check1 = new DateTime();
                        DateTime ShiftdateEndIN_Check1 = new DateTime();
                        DateTime EmpdateIN_Check1 = new DateTime();
                        if (mLocalDS.Rows.Count == 0)
                        {
                            Employee_Punch = "";
                        }
                        else
                        {
                            Employee_Punch = mLocalDS.Rows[0][0].ToString();
                        }
                        string Shift_Name_Store = "";
                        bool Shift_Check_blb_Check = false;

                        if (mLocalDS.Rows.Count != 0)
                        {
                            SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            if (Emp_DS.Rows[intRow]["ShiftType"].ToString().ToUpper() == "GENERAL".ToString().ToUpper())
                            {
                                SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                            }
                            else
                            {
                                //SSQL = SSQL + " And ShiftDesc <> 'GENERAL'";
                            }
                            SSQL = SSQL + " Order by ShiftDesc Asc";
                            Shift_Ds1 = objdata.RptEmployeeMultipleDetails(SSQL);
                            if (Shift_Ds1.Rows.Count != 0)
                            {
                                SSQL = "Select * from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";

                                if (Emp_DS.Rows[intRow]["ShiftType"].ToString().ToUpper() == "GENERAL".ToString().ToUpper()) // || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Watch & Ward").ToUpper()) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Manager").ToUpper()))
                                {
                                    SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                                }
                                else
                                {
                                    //SSQL = SSQL + " And ShiftDesc like '%SHIFT%'";
                                }

                                Shift_Ds1 = objdata.RptEmployeeMultipleDetails(SSQL);
                                Shift_Check_blb = false;
                                for (K = 0; K < Shift_Ds1.Rows.Count; K++)
                                {
                                    Start_IN1 = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds1.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds1.Rows[K]["StartIN"].ToString();
                                    End_In1 = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds1.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds1.Rows[K]["EndIN"].ToString();

                                    ShiftdateStartIN_Check1 = Convert.ToDateTime(Start_IN1);
                                    ShiftdateEndIN_Check1 = Convert.ToDateTime(End_In1);
                                    EmpdateIN_Check1 = Convert.ToDateTime(Employee_Punch);
                                    if (EmpdateIN_Check1 >= ShiftdateStartIN_Check1 && EmpdateIN_Check1 <= ShiftdateEndIN_Check1)
                                    {
                                        Shift_Name_Store1 = Shift_Ds1.Rows[K]["ShiftDesc"].ToString();
                                        Employee_Shift_Name_DB = Shift_Ds1.Rows[K]["ShiftDesc"].ToString();
                                        Shift_Check_blb_Check = true;
                                        break;
                                    }
                                }
                                if (Shift_Check_blb_Check == false)
                                {
                                    Employee_Shift_Name_DB = "No Shift";
                                }
                            }
                            else
                            {
                                Shift_Name_Store = "No Shift";
                                Employee_Shift_Name_DB = "No Shift";
                            }
                        }
                        else
                        {
                            Shift_Name_Store = "No Shift";
                            Employee_Shift_Name_DB = "No Shift";
                        }

                        //Time IN Change
                        if (SessionLcode.ToString().ToUpper() == "PRECOT - H".ToString().ToUpper())
                        {
                            if (mLocalDS.Rows.Count != 0)
                            {
                                string Display_Value = "";
                                DataTable DT_RS_H = new DataTable();
                                DateTime timeValue = Convert.ToDateTime(mLocalDS.Rows[0]["TimeIN"].ToString());
                                Display_Value = timeValue.ToString("HH:mm").ToString();
                                SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' and StartTime='" + Display_Value + "'";
                                DT_RS_H = objdata.RptEmployeeMultipleDetails(SSQL);
                                if (DT_RS_H.Rows.Count != 0)
                                {
                                    //Time in Change here
                                    string Final_Time_In = "";
                                    string GetRndpm = GetRandom(Convert.ToInt32(Random_No_Fixed), 15);
                                    Random_No_Get = Convert.ToInt64(GetRndpm);
                                    DateTime NewDT = Convert.ToDateTime(mLocalDS.Rows[0]["TimeIN"].ToString());

                                    NewDT = NewDT.AddMinutes(Random_No_Get); //'It adds Random Minutes from the Time IN datetime.
                                    Final_Time_In = Convert.ToDateTime(NewDT).ToString("yyyy/MM/dd HH:mm:ss");
                                    //Final_Time_In = (Convert.ToDateTime(NewDT.ToString("yyyy/MM/dd HH:mm:ss"))).ToString();
                                    SSQL = "Select cast('" + Final_Time_In + "' as datetime) as InTime";


                                    DT_RS_H = objdata.RptEmployeeMultipleDetails(SSQL);

                                    if (DT_RS_H.Rows.Count != 0)
                                    {
                                        SSQL = "Update LogTime_IN set TimeIN='" + Convert.ToDateTime(DT_RS_H.Rows[0]["InTime"]).ToString("yyyy/MM/dd HH:mm:ss") + "' ";
                                        SSQL = SSQL + " Where MachineID='" + Machine_ID_Str + "' And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " And TimeIN ='" + Convert.ToDateTime(mLocalDS.Rows[0]["TimeIN"]).ToString("yyyy/MM/dd HH:mm:ss") + "'";
                                        objdata.RptEmployeeMultipleDetails(SSQL);

                                        mLocalDS.Rows[0]["TimeIN"] = DT_RS_H.Rows[0]["InTime"];
                                    }
                                }
                            }
                        }

                        //TimeOUT Get
                        if (mLocalDS.Rows.Count != 0)
                        {
                            if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT3".ToString().ToUpper())
                            {
                                // 1st IN and 1st Out Method  24072023
                                //SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                //SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "13:00' And ";
                                //SSQL = SSQL + " TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "10:00' Order by TimeOUT";

                                SSQL = "Select Top 1 TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "13:00' And ";
                                SSQL = SSQL + " TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "10:00' Order by TimeOUT Desc";
                            }
                            else if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT5".ToString().ToUpper())
                            {
                                // 1st IN and 1st Out Method  24072023

                                //SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                //SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "17:00' ";
                                //SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "11:00' Order by TimeOUT";

                                SSQL = "Select Top 1 TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "17:00' ";
                                SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "11:00' Order by TimeOUT Desc";
                            }
                            else
                            {
                                if (Check_Previous_Date_S3 == "Yes")
                                {
                                    // 1st IN and 1st Out Method  24072023
                                    //SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                    //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    //SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' ";
                                    //SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "08:59' Order by TimeOUT";

                                    SSQL = "Select Top 1 TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' ";
                                    SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "08:59' Order by TimeOUT Desc";
                                }
                                else
                                {
                                    if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT1".ToString().ToUpper() || Shift_Name_Store1.ToString().ToUpper() == "SHIFT4".ToString().ToUpper() || Shift_Name_Store1.ToString().ToUpper() == "GENERAL".ToString().ToUpper())
                                    {
                                        // 1st IN and 1st Out Method  24072023

                                        //SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                        //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        //SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "06:00' ";
                                        //SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "00:01' Order by TimeOUT ";


                                        SSQL = "Select Top 1 TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "06:00' ";
                                        SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeOUT Desc ";
                                    }
                                    else
                                    {
                                        if (mLocalDS.Rows.Count != 0)
                                        {
                                            // 1st IN and 1st Out Method  24072023

                                            //SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                            //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                            //SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "06:00' ";
                                            //SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "08:00' Order by TimeOUT";

                                            SSQL = "Select Top 1 TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                            SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "06:00' ";
                                            SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "08:00' Order by TimeOUT Desc ";
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            // 1st IN and 1st Out Method  24072023

                            //SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                            //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            //SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' ";
                            //SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "00:01' Order by TimeOUT ";

                            SSQL = "Select Top 1 TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' ";
                            SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "00:01' Order by TimeOUT Desc ";
                        }
                        mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);

                        //Time Out Change
                        if (SessionLcode.ToString().ToUpper() == "PRECOT - H".ToString().ToUpper())
                        {
                            if (mLocalDS1.Rows.Count != 0)
                            {
                                string Display_Value = "";
                                DataTable DT_RS_H = new DataTable();
                                DateTime timeValue = Convert.ToDateTime(mLocalDS1.Rows[0]["TimeOUT"].ToString());
                                Display_Value = timeValue.ToString("HH:mm").ToString();
                                SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' and EndTime='" + Display_Value + "'";
                                DT_RS_H = objdata.RptEmployeeMultipleDetails(SSQL);
                                if (DT_RS_H.Rows.Count != 0)
                                {
                                    //Time in Change here
                                    string Final_Time_In = "";
                                    string GetRndpm = GetRandom(Convert.ToInt32(Random_No_Fixed), 15);
                                    Random_No_Get = Convert.ToInt64(GetRndpm);
                                    DateTime NewDT = Convert.ToDateTime(mLocalDS1.Rows[0]["TimeOUT"].ToString());

                                    NewDT = NewDT.AddMinutes(Random_No_Get); //'It adds Random Minutes from the Time IN datetime.
                                    Final_Time_In = Convert.ToDateTime(NewDT).ToString("yyyy/MM/dd HH:mm:ss");
                                    //Final_Time_In = (Convert.ToDateTime(NewDT.ToString("yyyy/MM/dd HH:mm:ss"))).ToString();
                                    SSQL = "Select cast('" + Final_Time_In + "' as datetime) as OutTime";
                                    DT_RS_H = objdata.RptEmployeeMultipleDetails(SSQL);
                                    if (DT_RS_H.Rows.Count != 0)
                                    {
                                        SSQL = "Update LogTime_OUT set TimeOUT='" + Convert.ToDateTime(DT_RS_H.Rows[0]["OutTime"]).ToString("yyyy/MM/dd HH:mm:ss") + "' where MachineID='" + Machine_ID_Str + "'";
                                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " And TimeOUT ='" + Convert.ToDateTime(mLocalDS1.Rows[0]["TimeOUT"]).ToString("yyyy/MM/dd HH:mm:ss") + "'";
                                        objdata.RptEmployeeMultipleDetails(SSQL);

                                        mLocalDS1.Rows[0]["TimeOUT"] = DT_RS_H.Rows[0]["OutTime"];
                                    }
                                }
                            }
                        }


                        //if (mLocalDS.Rows.Count == 0 && mLocalDS1.Rows.Count == 0)
                        //{
                        //    //Here Out Punch Check
                        //    //SSQL = OutPunch_Get(Machine_ID_Str, Date_Value_Str, Date_Value_Str1, Out_Punch_Date);
                        //    //mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                        //}

                        //Shift Change Check Start
                        //if (mLocalDS.Rows.Count != 0)
                        //{
                        //    InTime_Check = Convert.ToDateTime(mLocalDS.Rows[0]["TimeIN"].ToString());
                        //    InToTime_Check = InTime_Check.AddHours(2);

                        //    InTime_Check = Convert.ToDateTime(string.Format(Convert.ToString(InTime_Check), "HH:mm:ss"));
                        //    InToTime_Check = Convert.ToDateTime(string.Format(Convert.ToString(InToTime_Check), "HH:mm:ss"));

                        //    //Old Time check error for 24 format

                        //    string TimeIN = InTime_Check.ToString();
                        //    string[] TimeIN_Split = TimeIN.Split(' ');
                        //    string TimeIN1 = TimeIN_Split[1].ToString();
                        //    string[] final = TimeIN1.Split(':');
                        //    string Final_IN = "";
                        //    if (Convert.ToInt32(InTime_Check.Hour) >= 10)
                        //    {
                        //        if (Convert.ToInt32(InTime_Check.Minute) >= 10)
                        //        {
                        //            Final_IN = InTime_Check.Hour + ":" + InTime_Check.Minute;
                        //        }
                        //        else
                        //        {
                        //            Final_IN = InTime_Check.Hour + ":0" + InTime_Check.Minute;
                        //        }
                        //    }
                        //    else
                        //    {
                        //        if (Convert.ToInt32(InTime_Check.Minute) >= 10)
                        //        {
                        //            Final_IN = "0" + InTime_Check.Hour + ":" + InTime_Check.Minute;
                        //        }
                        //        else
                        //        {
                        //            Final_IN = "0" + InTime_Check.Hour + ":0" + InTime_Check.Minute;
                        //        }
                        //    }


                        //    string TimeOUT = InToTime_Check.ToString();
                        //    string[] TimeOUT_Split = TimeOUT.Split(' ');
                        //    string TimeOUT1 = TimeOUT_Split[1].ToString();
                        //    string[] final1 = TimeOUT1.Split(':');
                        //    string Final_IN1 = "";
                        //    if (Convert.ToInt32(InToTime_Check.Hour) >= 10)
                        //    {
                        //        if (Convert.ToInt32(InToTime_Check.Minute) >= 10)
                        //        {
                        //            Final_IN1 = InToTime_Check.Hour + ":" + InToTime_Check.Minute;
                        //        }
                        //        else
                        //        {
                        //            Final_IN1 = InToTime_Check.Hour + ":0" + InToTime_Check.Minute;
                        //        }
                        //    }
                        //    else
                        //    {
                        //        if (Convert.ToInt32(InToTime_Check.Minute) >= 10)
                        //        {
                        //            Final_IN1 = "0" + InToTime_Check.Hour + ":" + InToTime_Check.Minute;
                        //        }
                        //        else
                        //        {
                        //            Final_IN1 = "0" + InToTime_Check.Hour + ":0" + InToTime_Check.Minute;
                        //        }
                        //    }
                        //    string Final_IN_Date = InTime_Check.Date.ToString("dd/MM/yyyy");
                        //    string Final_IN_Date1 = InToTime_Check.Date.ToString("dd/MM/yyyy");
                        //    //string[] Night_Time_Check = Final_IN.Split(':');
                        //    ////Two Hours OutTime Check
                        //    //if (Night_Time_Check[0] == "00")
                        //    //{
                        //    //    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                        //    //            " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                        //    //}
                        //    //else
                        //    //{
                        //    //    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                        //    //            " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                        //    //}
                        //    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                        //                " And TimeOUT >='" + Convert.ToDateTime(Final_IN_Date).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN + "' And TimeOUT <='" + Convert.ToDateTime(Final_IN_Date1).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                        //    DS_Time = objdata.RptEmployeeMultipleDetails(SSQL);
                        //    if (DS_Time.Rows.Count != 0)
                        //    {
                        //        //After Out In Time Check
                        //        DateTime OUT_Winth_InTime_Check = Convert.ToDateTime(DS_Time.Rows[0]["TimeOUT"].ToString());
                        //        if (Convert.ToInt32(OUT_Winth_InTime_Check.Hour) >= 10)
                        //        {
                        //            if (Convert.ToInt32(OUT_Winth_InTime_Check.Minute) >= 10)
                        //            {
                        //                Final_IN1 = OUT_Winth_InTime_Check.Hour + ":" + OUT_Winth_InTime_Check.Minute;
                        //            }
                        //            else
                        //            {
                        //                Final_IN1 = OUT_Winth_InTime_Check.Hour + ":0" + OUT_Winth_InTime_Check.Minute;
                        //            }
                        //        }
                        //        else
                        //        {
                        //            if (Convert.ToInt32(OUT_Winth_InTime_Check.Minute) >= 10)
                        //            {
                        //                Final_IN1 = "0" + OUT_Winth_InTime_Check.Hour + ":" + OUT_Winth_InTime_Check.Minute;
                        //            }
                        //            else
                        //            {
                        //                Final_IN1 = "0" + OUT_Winth_InTime_Check.Hour + ":0" + OUT_Winth_InTime_Check.Minute;
                        //            }
                        //        }
                        //        string After_Final_Out_Date1 = OUT_Winth_InTime_Check.Date.ToString("dd/MM/yyyy");

                        //        if (After_Final_Out_Date1 == Date_Value_Str1)
                        //        {
                        //            SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'" +
                        //                   " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                        //        }
                        //        else
                        //        {
                        //            SSQL = "Select TimeIN from LogTime_IN where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                        //            " And TimeIN >='" + Convert.ToDateTime(After_Final_Out_Date1).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                        //        }
                        //        DS_InTime = objdata.RptEmployeeMultipleDetails(SSQL);
                        //        if (DS_InTime.Rows.Count != 0)
                        //        {
                        //            //DataSet Shift_DS_Change = new DataSet();

                        //            DataTable Shift_DS_Change = new DataTable();

                        //            Final_InTime = DS_InTime.Rows[0]["TimeIN"].ToString();
                        //            //Check With IN Time Shift
                        //            SSQL = "Select * from Shift_Mst Where ShiftDesc like '%SHIFT%'";
                        //            SSQL = SSQL + " And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        //            Shift_DS_Change = objdata.RptEmployeeMultipleDetails(SSQL);
                        //            Shift_Check_blb = false;
                        //            for (int k = 0; k < Shift_DS_Change.Rows.Count; k++)
                        //            {
                        //                Shift_Start_Time_Change = Date_Value_Str + " " + Shift_DS_Change.Rows[k]["StartIN"].ToString();
                        //                if (Shift_DS_Change.Rows[k]["EndIN_Days"].ToString() == "1")
                        //                {
                        //                    Shift_End_Time_Change = Date_Value_Str1 + " " + Shift_DS_Change.Rows[k]["EndIN"].ToString();
                        //                }
                        //                else
                        //                {
                        //                    Shift_End_Time_Change = Date_Value_Str + " " + Shift_DS_Change.Rows[k]["EndIN"].ToString();
                        //                }

                        //                ShiftdateStartIN_Change = System.Convert.ToDateTime(Shift_Start_Time_Change);
                        //                ShiftdateEndIN_Change = System.Convert.ToDateTime(Shift_End_Time_Change);

                        //                if (EmpdateIN_Change >= ShiftdateStartIN_Change && EmpdateIN_Change <= ShiftdateEndIN_Change)
                        //                {
                        //                    Final_Shift = Shift_DS_Change.Rows[k]["ShiftDesc"].ToString();
                        //                    Shift_Check_blb = true;
                        //                    break;
                        //                }
                        //                ShiftdateStartIN_Change = System.Convert.ToDateTime(Shift_Start_Time_Change);
                        //                ShiftdateEndIN_Change = System.Convert.ToDateTime(Shift_End_Time_Change);
                        //                EmpdateIN_Change = System.Convert.ToDateTime(Final_InTime);
                        //                if (EmpdateIN_Change >= ShiftdateStartIN_Change && EmpdateIN_Change <= ShiftdateEndIN_Change)
                        //                {
                        //                    Final_Shift = Shift_DS_Change.Rows[k]["ShiftDesc"].ToString();
                        //                    Shift_Check_blb = true;
                        //                    break;
                        //                }
                        //            }
                        //            if (Shift_Check_blb == true)
                        //            {

                        //                //IN Time Query Update
                        //                string Querys = "";
                        //                Querys = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'" +
                        //                " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                        //                mLocalDS = objdata.RptEmployeeMultipleDetails(Querys);

                        //                if (Final_Shift.ToUpper() == "SHIFT2")
                        //                {
                        //                    Querys = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                        //                    " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "13:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "03:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                        //                }
                        //                else
                        //                {
                        //                    Querys = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                        //                            " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "17:40' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";

                        //                }
                        //                mLocalDS1 = objdata.RptEmployeeMultipleDetails(Querys);
                        //            }
                        //            else
                        //            {
                        //                //Get Employee In Time
                        //                SSQL = "Select TimeIN from LogTime_IN where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                        //                " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                        //                mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                        //                //TimeOUT Get
                        //                SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                        //                       " And TimeOUT >'" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                        //                mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                        //            }
                        //        }
                        //        else
                        //        {
                        //            //Get Employee In Time
                        //            SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'" +
                        //                   " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                        //            mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                        //            //TimeOUT Get
                        //            //SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                        //            //      " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                        //            SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                        //            " And TimeOUT >'" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "23:55" + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";

                        //            mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                        //            if (mLocalDS1.Rows.Count == 0)
                        //            {
                        //                SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                        //                " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";

                        //                mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                        //            }

                        //        }
                        //    }
                        //    else
                        //    {
                        //        //Get Employee In Time
                        //        SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'" +
                        //               " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                        //        mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                        //        //TimeOUT Get
                        //        SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                        //              " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                        //        mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                        //    }
                        //}
                        //Shift Change Check End 


                        if (mLocalDS.Rows.Count <= 0)
                        {
                            Time_IN_Str = "";
                            INTime = "";
                        }
                        else
                        {
                            DateTime datetime1 = Convert.ToDateTime(mLocalDS.Rows[0][0].ToString());
                            INTime = datetime1.ToString("hh:mm tt");
                            DataTable DT_MUL_IN = new DataTable();
                            //SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                            //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";
                            //SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                            //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Previous_Date).ToString("yyyy/MM/dd") + " " + "19:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:45' Order by TimeIN ASC";
                            //DT_MUL_IN = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (Check_Previous_Date_S3 == "Yes")
                            {
                                SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' ";
                                SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:50' Order by TimeIN ASC";

                                DT_MUL_IN = objdata.RptEmployeeMultipleDetails(SSQL);
                            }
                            else
                            {
                                SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' ";
                                SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";

                                DT_MUL_IN = objdata.RptEmployeeMultipleDetails(SSQL);
                            }
                            for (int IN_M = 0; IN_M < DT_MUL_IN.Rows.Count; IN_M++)
                            {
                                DateTime datetime_INM = Convert.ToDateTime(DT_MUL_IN.Rows[IN_M][0].ToString());
                                if (IN_M == 0)
                                {
                                    Multi_IN_Store = datetime_INM.ToString("hh:mm tt");
                                }
                                else
                                {
                                    Multi_IN_Store = Multi_IN_Store + "," + datetime_INM.ToString("hh:mm tt");
                                }
                            }
                            //INTime = string.Format("{0:hh:mm tt}", mLocalDS.Rows[0][0].ToString());
                        }

                        if (mLocalDS1.Rows.Count <= 0)
                        {
                            Time_Out_Str = "";
                            OUTTime = "";
                        }
                        else
                        {
                            DateTime datetime = Convert.ToDateTime(mLocalDS1.Rows[mLocalDS1.Rows.Count - 1][0].ToString());
                            OUTTime = datetime.ToString("hh:mm tt");
                            //TimeOUT Get
                            DataTable DT_MUL_OUT = new DataTable();
                            if (mLocalDS.Rows.Count != 0)
                            {
                                if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT3".ToString().ToUpper())
                                {
                                    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "13:00' ";
                                    SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "10:00' Order by TimeOUT Asc";
                                }
                                if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT5".ToString().ToUpper())
                                {
                                    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "17:00' ";
                                    SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "11:00' Order by TimeOUT Asc";
                                }
                                else
                                {
                                    if (Check_Previous_Date_S3 == "Yes")
                                    {
                                        SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' ";
                                        SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "08:59' Order by TimeOUT Asc";
                                    }
                                    else
                                    {
                                        if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT1".ToString().ToUpper() || Shift_Name_Store1.ToString().ToUpper() == "SHIFT4".ToString().ToUpper() || Shift_Name_Store1.ToString().ToUpper() == "GENERAL".ToString().ToUpper())
                                        {
                                            SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                            SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "06:00' ";
                                            SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "00:01' Order by TimeOUT Asc";
                                        }
                                        else
                                        {
                                            if (Time_IN_Str != "")
                                            {
                                                SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                                SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "06:00' ";
                                                SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "08:00' Order by TimeOUT Asc";
                                            }
                                        }
                                    }

                                }
                            }
                            else
                            {
                                SSQL = "Select Top 1 TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' ";
                                SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "00:01' Order by TimeOUT Asc";
                            }

                            DT_MUL_OUT = objdata.RptEmployeeMultipleDetails(SSQL);

                            for (int IN_O = 0; IN_O < DT_MUL_OUT.Rows.Count; IN_O++)
                            {
                                DateTime datetime_INO = Convert.ToDateTime(DT_MUL_OUT.Rows[IN_O][0].ToString());
                                if (IN_O == 0)
                                {
                                    Multi_OUT_Store = datetime_INO.ToString("hh:mm tt");
                                }
                                else
                                {
                                    Multi_OUT_Store = Multi_OUT_Store + "," + datetime_INO.ToString("hh:mm tt");
                                }
                            }

                            //OUTTime = string.Format(Convert.ToString(datetime), "HH:mm:ss tt");
                            //OUTTime = string.Format("{0:hh:mm tt}", mLocalDS1.Rows[0][0].ToString());

                        }

                        if (mLocalDS.Rows.Count == 0)
                        {
                            Employee_Punch = "";
                        }
                        else
                        {
                            Employee_Punch = mLocalDS.Rows[0][0].ToString();
                        }
                        if (mLocalDS.Rows.Count > 1)
                        {
                            for (int tin = 0; tin < mLocalDS.Rows.Count; tin++)
                            {
                                Time_IN_Str = mLocalDS.Rows[tin][0].ToString();
                                if (mLocalDS1.Rows.Count > tin)
                                {
                                    Time_Out_Str = mLocalDS1.Rows[tin][0].ToString();
                                }
                                else if (mLocalDS1.Rows.Count > mLocalDS.Rows.Count)
                                {
                                    Time_Out_Str = mLocalDS1.Rows[mLocalDS1.Rows.Count - 1][0].ToString();
                                }
                                else
                                {
                                    Time_Out_Str = "";
                                }
                                TimeSpan ts4 = new TimeSpan();
                                ts4 = Convert.ToDateTime(string.Format("{0:hh\\:mm}", Emp_Total_Work_Time_1)).TimeOfDay;
                                if (mLocalDS.Rows.Count <= 0)
                                {
                                    Time_IN_Str = "";
                                }
                                else
                                {
                                    Time_IN_Str = mLocalDS.Rows[tin][0].ToString();
                                }
                                if (Time_IN_Str == "" || Time_Out_Str == "")
                                {
                                    time_Check_dbl = time_Check_dbl;
                                }
                                else
                                {

                                    DateTime date1 = System.Convert.ToDateTime(Time_IN_Str);
                                    DateTime date2 = System.Convert.ToDateTime(Time_Out_Str);
                                    TimeSpan ts = new TimeSpan();
                                    ts = date2.Subtract(date1);

                                    //& ":" & Trim(ts.Minutes)
                                    Total_Time_get = (ts.Hours).ToString();
                                    ts4 = ts4.Add(ts);
                                    Total_Time_get = ts4.Hours.ToString();
                                    //OT Time Get
                                    Emp_Total_Work_Time_1 = (ts4.Hours) + ":" + (ts4.Minutes);
                                    Emp_Total_Work_Time_1 = (ts4.Hours) + ":" + (ts4.Minutes);

                                    if (Left_Val(ts4.Minutes.ToString(), 1) == "-" || Left_Val(ts4.Hours.ToString(), 1) == "-" || Emp_Total_Work_Time_1 == "0:-1")
                                    {
                                        Emp_Total_Work_Time_1 = "00:00";

                                    }
                                    if (Left_Val(Total_Time_get, 1) == "-")
                                    {
                                        date2 = System.Convert.ToDateTime(Time_Out_Str).AddDays(1);
                                        ts = date2.Subtract(date1);
                                        ts = date2.Subtract(date1);
                                        Total_Time_get = (ts.Hours).ToString();
                                        time_Check_dbl = double.Parse(Total_Time_get);
                                        Emp_Total_Work_Time_1 = (ts.Hours) + ":" + (ts.Minutes).ToString();
                                        Time_Minus_Value_Check = Emp_Total_Work_Time_1.Split(':');

                                        if (Left_Val(Time_Minus_Value_Check[0], 1) == "-" || Left_Val(Time_Minus_Value_Check[1], 1) == "-")
                                        {
                                            Emp_Total_Work_Time_1 = "00:00";
                                        }
                                        if (Left_Val(Emp_Total_Work_Time_1, 1) == "0:" || Emp_Total_Work_Time_1 == "0:1" || Emp_Total_Work_Time_1 == "0:-3")
                                        {
                                            Emp_Total_Work_Time_1 = "00:00";
                                        }

                                    }
                                    else
                                    {
                                        //time_Check_dbl = time_Check_dbl + double.Parse(Total_Time_get);
                                        time_Check_dbl = double.Parse(Total_Time_get);
                                    }
                                }

                                //break;

                            }//For End
                        }
                        else
                        {
                            TimeSpan ts4 = new TimeSpan();
                            ts4 = Convert.ToDateTime(string.Format("{0:hh\\:mm}", Emp_Total_Work_Time_1)).TimeOfDay;

                            if (mLocalDS.Rows.Count <= 0)
                            {
                                Time_IN_Str = "";
                            }
                            else
                            {
                                Time_IN_Str = mLocalDS.Rows[0][0].ToString();
                            }
                            for (int tout = 0; tout < mLocalDS1.Rows.Count; tout++)
                            {
                                if (mLocalDS1.Rows.Count <= 0)
                                {
                                    Time_Out_Str = "";
                                }
                                else
                                {
                                    Time_Out_Str = mLocalDS1.Rows[0][0].ToString();
                                }

                                //break;

                            }
                            //Emp_Total_Work_Time
                            if (Time_IN_Str == "" || Time_Out_Str == "")
                            {
                                time_Check_dbl = 0;
                            }
                            else
                            {
                                DateTime date1 = System.Convert.ToDateTime(Time_IN_Str);
                                DateTime date2 = System.Convert.ToDateTime(Time_Out_Str);
                                TimeSpan ts = new TimeSpan();
                                ts = date2.Subtract(date1);
                                ts = date2.Subtract(date1);
                                Total_Time_get = (ts.Hours).ToString();
                                ts4 = ts4.Add(ts);
                                //OT Time Get
                                Emp_Total_Work_Time_1 = (ts4.Hours) + ":" + (ts4.Minutes);
                                Time_Minus_Value_Check = Emp_Total_Work_Time_1.Split(':');

                                if (Left_Val(Time_Minus_Value_Check[0], 1) == "-" || Left_Val(Time_Minus_Value_Check[1], 1) == "-")
                                {
                                    Emp_Total_Work_Time_1 = "00:00";
                                }
                                if (Left_Val(Emp_Total_Work_Time_1, 1) == "0:" || Emp_Total_Work_Time_1 == "0:-1" || Emp_Total_Work_Time_1 == "0:-3")
                                {
                                    Emp_Total_Work_Time_1 = "00:00";
                                }
                                if (Left_Val(Total_Time_get, 1) == "-")
                                {

                                    date2 = System.Convert.ToDateTime(Time_Out_Str).AddDays(1);
                                    ts = date2.Subtract(date1);
                                    ts = date2.Subtract(date1);
                                    Total_Time_get = ts.Hours.ToString();
                                    time_Check_dbl = double.Parse(Total_Time_get);
                                    Emp_Total_Work_Time_1 = (ts.Hours) + ":" + (ts.Minutes);
                                    Time_Minus_Value_Check = Emp_Total_Work_Time_1.Split(':');
                                    if (Left_Val(Time_Minus_Value_Check[0], 1) == "-" || Left_Val(Time_Minus_Value_Check[1], 1) == "-")
                                    {
                                        Emp_Total_Work_Time_1 = "00:00";

                                        time_Check_dbl = 0;
                                    }
                                    if (Left_Val(Emp_Total_Work_Time_1, 1) == "0:" || Emp_Total_Work_Time_1 == "0:-1" || Emp_Total_Work_Time_1 == "0:-3")
                                    {
                                        Emp_Total_Work_Time_1 = "00:00";

                                        time_Check_dbl = 0;
                                    }
                                }
                                else
                                {
                                    time_Check_dbl = double.Parse(Total_Time_get);
                                }
                            }
                        }
                        //Emp_Total_Work_Time

                        //Above 45 Mints Round off
                        string[] Time_Spilit = Emp_Total_Work_Time_1.Split(':');
                        string hours_str = Time_Spilit[0].ToString();
                        string Minuts_str = Time_Spilit[1].ToString();
                        string Final_Hours_Day = "0";

                        string[] Time_Spilit1 = Emp_Total_Work_Time_1.Split(':');
                        string Hrs_Str12 = Time_Spilit1[0].ToString();

                        string Minutes_Str12 = Time_Spilit1[1].ToString();
                        string Minus_Add12 = "0";
                        //if (Convert.ToDouble(Minutes_Str12) >= 11 && Convert.ToDouble(Minutes_Str12) <= 20)
                        //{
                        //    Minus_Add12 = "0.25";
                        //}
                        //if (Convert.ToDouble(Minutes_Str12) >= 21 && Convert.ToDouble(Minutes_Str12) <= 40)
                        //{
                        //    Minus_Add12 = "0.50";
                        //}
                        if (Convert.ToDouble(Minutes_Str12) >= 45 && Convert.ToDouble(Minutes_Str12) <= 59)
                        {
                            Minus_Add12 = "1";
                        }
                        Final_Hours_Day = (Convert.ToDecimal(Hrs_Str12) + Convert.ToDecimal(Minus_Add12)).ToString();

                        time_Check_dbl = Convert.ToDouble(Final_Hours_Day);

                        Employee_OUT_PUNCH = Time_Out_Str;

                        //Emp_Total_Work_Time
                        string Emp_Total_Work_Time = "";
                        string Final_OT_Work_Time = "00:00";
                        string Final_OT_Work_Time_Val = "00:00";
                        Emp_Total_Work_Time = Emp_Total_Work_Time_1;
                        //Find Week OFF
                        string Employee_Week_Name = "";
                        string Assign_Week_Name = "";
                        //mLocalDS = Nothing
                        Employee_Week_Name = Convert.ToDateTime(Date_Value_Str).DayOfWeek.ToString();
                        //SSQL = "Select WeekOff from Shiftrrecording where MachineNo='" + OT_Week_OFF_Machine_No + "'";
                        //mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                        //if (mLocalDS.Rows.Count <= 0)
                        //{
                        //    Assign_Week_Name = "";
                        //}
                        //else
                        //{
                        //    //Assign_Week_Name = mLocalDS.Tables(0).Rows(0)(0)
                        //    Assign_Week_Name = "";
                        //}

                        //NFH Days Check Start
                        bool NFH_Day_Check = false;
                        DateTime NFH_Date = new DateTime();
                        DateTime DOJ_Date_Format = new DateTime();
                        String qry_nfh = "Select NFHDate from NFH_Mst where NFHDate=convert(varchar,'" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + "',103)";
                        mLocalDS = objdata.RptEmployeeMultipleDetails(qry_nfh);
                        //If mLocalDS.Tables(0).Rows.Count > 0 Then
                        //    'Date OF Joining Check Start
                        //    If DOJ_Date_Str <> "" Then
                        //        NFH_Date = mLocalDS.Tables(0).Rows(0)("NFHDate")
                        //        DOJ_Date_Format = DOJ_Date_Str
                        //        If DOJ_Date_Format.Date < NFH_Date.Date Then
                        //            'isPresent = True
                        //            NFH_Day_Check = True
                        //            NFH_Days_Count = NFH_Days_Count + 1
                        //        Else
                        //            'Skip
                        //       End If
                        //    Else
                        //        'isPresent = True
                        //        NFH_Day_Check = True
                        //        NFH_Days_Count = NFH_Days_Count + 1
                        //    End If
                        //    'Date OF Joining Check End
                        //End If
                        //NFH Days Check End

                        if (Employee_Week_Name.ToUpper() == Assign_Week_Name.ToUpper())
                        {
                            //Skip
                        }
                        else
                        {
                            //Get Employee Work Time
                            Double Calculate_Attd_Work_Time = 0;
                            Double Calculate_Attd_Work_Time_half = 0;

                            if (SessionLcode == "PRECOT - H")
                            {
                                Calculate_Attd_Work_Time_half = 3.0;
                                Calculate_Attd_Work_Time = 5.00;
                            }
                            else
                            {
                                Calculate_Attd_Work_Time_half = 4.0;
                                if (SessionLcode.ToString().ToUpper() == "PRECOT - A".ToString().ToUpper() || SessionLcode.ToString().ToUpper() == "PRECOT - B".ToString().ToUpper() ||
                                    SessionLcode.ToString().ToUpper() == "PRECOT - C" || SessionLcode.ToString().ToUpper() == "PRECOT - D".ToString().ToUpper())
                                {
                                    if (Shift_Name_Store1 == "SHIFT3")
                                    {
                                        Calculate_Attd_Work_Time = 7.00;
                                    }
                                    else
                                    {
                                        Calculate_Attd_Work_Time = 8.00;
                                    }
                                }
                                else
                                {
                                    Calculate_Attd_Work_Time = 8.00;
                                }
                            }


                            string Wages_Name_Check = "";
                            DataTable MDS_DS = new DataTable();
                            Wages_Name_Check = Emp_DS.Rows[intRow]["Wages"].ToString();
                            //SSQL = "Select * from Employee_MST where MachineID='" + OT_Week_OFF_Machine_No + "' and CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            //MDS_DS = objdata.RptEmployeeMultipleDetails(SSQL);
                            //if (MDS_DS.Rows.Count != 0)
                            //{
                            //    Wages_Name_Check = MDS_DS.Rows[0]["Wages"].ToString();
                            //}
                            //if(((Wages_Name_Check).ToUpper()== ("STAFF")) || ((Wages_Name_Check).ToUpper() == ("Watch & Ward").ToUpper()) || ((Wages_Name_Check).ToUpper()== ("Manager").ToUpper()))
                            //{
                            //    Calculate_Attd_Work_Time = 8;
                            //}
                            //else
                            //{
                            //    Calculate_Attd_Work_Time = 8;
                            //}

                            string Employee_Work_Time = "0.0";
                            string[] Timing_Spilit = Emp_Total_Work_Time_1.Split(':');
                            Employee_Work_Time = Timing_Spilit[0].ToString() + "." + Timing_Spilit[1].ToString();
                            halfPresent = "0"; //Half Days Calculate Start
                                               //if (time_Check_dbl >= Calculate_Attd_Work_Time_half && time_Check_dbl < Calculate_Attd_Work_Time)
                            if (Convert.ToDouble(time_Check_dbl) >= Calculate_Attd_Work_Time_half && Convert.ToDouble(time_Check_dbl) < Calculate_Attd_Work_Time)
                            {
                                isPresent = true;
                                halfPresent = "1";
                            }
                            //Half Days Calculate End
                            //if (time_Check_dbl >= Calculate_Attd_Work_Time)
                            if (Convert.ToDouble(time_Check_dbl) >= Calculate_Attd_Work_Time)
                            {
                                isPresent = true;
                                halfPresent = "0";
                            }
                        }

                        //Shift Check Code Start
                        DataTable Shift_Ds = new DataTable();
                        string Start_IN = "";
                        string End_In = "";


                        DateTime ShiftdateStartIN_Check = new DateTime();
                        DateTime ShiftdateEndIN_Check = new DateTime();
                        DateTime EmpdateIN_Check = new DateTime();
                        //if( isPresent == true)
                        //{
                        //    Shift_Check_blb_Check = false;
                        //    if((Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("STAFF")) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper()== ("Watch & Ward")))
                        //    {
                        //        Employee_Shift_Name_DB = "GENERAL";
                        //    }
                        //    else
                        //    {

                        //        //Shift Master Check Code Start
                        //        SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ShiftDesc <> 'GENERAL' Order by ShiftDesc Asc";
                        //        Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                        //        if(Shift_Ds.Rows.Count != 0 )
                        //        {
                        //            SSQL = "Select * from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ShiftDesc like '%SHIFT%'";
                        //            Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                        //            Shift_Check_blb = false;
                        //            for(K = 0;K < Shift_Ds.Rows.Count;K++)
                        //            {
                        //                Start_IN = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["StartIN"].ToString();
                        //                End_In = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["EndIN"].ToString();

                        //                ShiftdateStartIN_Check = Convert.ToDateTime(Start_IN);
                        //                ShiftdateEndIN_Check = Convert.ToDateTime(End_In);
                        //                EmpdateIN_Check = Convert.ToDateTime(Employee_Punch);
                        //                if(EmpdateIN_Check >= ShiftdateStartIN_Check && EmpdateIN_Check <= ShiftdateEndIN_Check)
                        //                {
                        //                    Employee_Shift_Name_DB = Shift_Ds.Rows[K]["ShiftDesc"].ToString();
                        //                    Shift_Check_blb_Check = true ;
                        //                    break;
                        //                }
                        //            }
                        //            if(Shift_Check_blb_Check == false)
                        //            {
                        //                Employee_Shift_Name_DB = "No Shift";
                        //            }
                        //        }
                        //        else
                        //        {
                        //            Employee_Shift_Name_DB = "No Shift";
                        //        }
                        //        //Shift Master Check Code End

                        //    }
                        //}
                        //else
                        //{
                        //    Shift_Name_Store = "No Shift";
                        //}



                        //if (Time_IN_Str != "")
                        //{
                        //    Shift_Check_blb_Check = false;
                        //    //if ((Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("STAFF")) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Watch & Ward").ToUpper()) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() ==("Manager").ToUpper()))
                        //    //{
                        //    //    Employee_Shift_Name_DB = "GENERAL";
                        //    //}
                        //    //else
                        //    //{

                        //    //Shift Master Check Code Start
                        //    //SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ShiftDesc <> 'GENERAL' Order by ShiftDesc Asc";

                        //    SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        //    if (Emp_DS.Rows[intRow]["ShiftType"].ToString().ToUpper() == "GENERAL".ToString().ToUpper())
                        //    {
                        //        SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                        //    }
                        //    else
                        //    {
                        //        SSQL = SSQL + " And ShiftDesc <> 'GENERAL'";
                        //    }
                        //    SSQL = SSQL + " Order by ShiftDesc Asc";
                        //    Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                        //    if (Shift_Ds.Rows.Count != 0)
                        //    {
                        //        SSQL = "Select * from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'"; //And ShiftDesc like '%SHIFT%'";
                        //                                                                                                                   //if ((Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("STAFF")) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Watch & Ward").ToUpper()) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Manager").ToUpper()))
                        //                                                                                                                   //{
                        //                                                                                                                   //    SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                        //                                                                                                                   //}
                        //                                                                                                                   //else
                        //                                                                                                                   //{
                        //                                                                                                                   //    SSQL = SSQL + " And ShiftDesc like '%SHIFT%'";
                        //                                                                                                                   //}

                        //        if (Emp_DS.Rows[intRow]["ShiftType"].ToString().ToUpper() == "GENERAL".ToString().ToUpper()) // || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Watch & Ward").ToUpper()) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Manager").ToUpper()))
                        //        {
                        //            SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                        //        }
                        //        else
                        //        {
                        //            SSQL = SSQL + " And ShiftDesc like '%SHIFT%'";
                        //        }

                        //        Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                        //        Shift_Check_blb = false;
                        //        for (K = 0; K < Shift_Ds.Rows.Count; K++)
                        //        {
                        //            Start_IN = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["StartIN"].ToString();
                        //            End_In = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["EndIN"].ToString();

                        //            ShiftdateStartIN_Check = Convert.ToDateTime(Start_IN);
                        //            ShiftdateEndIN_Check = Convert.ToDateTime(End_In);
                        //            EmpdateIN_Check = Convert.ToDateTime(Employee_Punch);
                        //            if (EmpdateIN_Check >= ShiftdateStartIN_Check && EmpdateIN_Check <= ShiftdateEndIN_Check)
                        //            {
                        //                Employee_Shift_Name_DB = Shift_Ds.Rows[K]["ShiftDesc"].ToString();
                        //                Shift_Check_blb_Check = true;
                        //                break;
                        //            }
                        //        }
                        //        if (Shift_Check_blb_Check == false)
                        //        {
                        //            Employee_Shift_Name_DB = "No Shift";
                        //        }
                        //    }
                        //    else
                        //    {
                        //        Employee_Shift_Name_DB = "No Shift";
                        //    }
                        //    //Shift Master Check Code End

                        //    //}
                        //}
                        //else
                        //{
                        //    Shift_Name_Store = "No Shift";
                        //    Employee_Shift_Name_DB = "No Shift";
                        //}

                        //Shift Check Code End



                        string ShiftType = "";
                        string Pre_Abs = "";


                        string Ist_Half_Status = "";
                        string IInd_Half_Status = "";

                        if (isPresent == true)
                        {

                            if (Employee_Shift_Name_DB != "No Shift")
                            {
                                ShiftType = "Proper";

                                if (halfPresent == "1")
                                {
                                    Pre_Abs = "Half Day";
                                }
                                else
                                {
                                    Pre_Abs = "Present";
                                }

                            }
                            else
                            {
                                ShiftType = "Mismatch";

                                if (halfPresent == "1")
                                {
                                    Pre_Abs = "Half Day";
                                }
                                else
                                {
                                    Pre_Abs = "Present";
                                }

                            }

                        }
                        else
                        {

                            if (INTime == "" && OUTTime == "")
                            {
                                ShiftType = "Leave";
                                Employee_Shift_Name_DB = "Leave";
                                Pre_Abs = "Leave";

                            }
                            else if (INTime == "")
                            {
                                if (OUTTime != "")
                                {
                                    ShiftType = "Improper";
                                }
                                Pre_Abs = "Absent";

                            }
                            else if (OUTTime == "")
                            {
                                if (INTime != "")
                                {
                                    ShiftType = "Improper";
                                }
                                Pre_Abs = "Absent";
                            }
                            else if (INTime != "" && OUTTime != "")
                            {
                                ShiftType = "Absent";
                                Pre_Abs = "Absent";
                            }
                        }

                        //LateIN & EarlyOUT Check by Selva
                        string LateIN = "";
                        string EarlyOUT = "";
                        string EmpIN = "";
                        string EmpOUT = "";
                        string StartOUT = "";
                        string EndOUT = "";

                        if (Time_IN_Str != "")
                        {
                            DateTime ShiftStartOUT_Check;
                            DateTime ShiftEndOUT_Check;
                            DateTime EmpdateOUT_Check;

                            SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And ShiftDesc = '" + Employee_Shift_Name_DB + "' Order by ShiftDesc Asc";

                            Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (Shift_Ds.Rows.Count != 0)
                            {
                                SSQL = "Select * from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'"; //And ShiftDesc like '%SHIFT%'";
                                SSQL = SSQL + " And ShiftDesc = '" + Employee_Shift_Name_DB + "'";

                                Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                                Shift_Check_blb = false;
                                for (K = 0; K < Shift_Ds.Rows.Count; K++)
                                {
                                    //  Start_IN = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["StartIN"].ToString();
                                    End_In = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["StartTime"].ToString();

                                    ShiftdateEndIN_Check = Convert.ToDateTime(End_In);

                                    EmpdateIN_Check = Convert.ToDateTime(Employee_Punch);
                                    if (EmpdateIN_Check > ShiftdateEndIN_Check)
                                    {
                                        TimeSpan ts;
                                        ts = EmpdateIN_Check - ShiftdateEndIN_Check;
                                        LateIN = ts.Hours.ToString("00") + ":" + ts.Minutes.ToString("00");
                                        Shift_Check_blb = true;
                                        break;
                                    }

                                }
                                if ((Employee_Shift_Name_DB != "No Shift" && Employee_OUT_PUNCH != ""))
                                {
                                    SSQL = "";
                                    SSQL = "Select * from Shift_mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " and ShiftDesc='" + Employee_Shift_Name_DB + "'";
                                    DataTable dt_ = new DataTable();
                                    dt_ = objdata.RptEmployeeMultipleDetails(SSQL);
                                    if (dt_.Rows.Count > 0)
                                    {
                                        //  Start_IN = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[0]["StartIN"].ToString();
                                        //  End_In = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[0]["EndIN"].ToString();
                                        StartOUT = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(dt_.Rows[0]["StartOUT_Days"])).ToString("dd/MM/yyyy") + " " + dt_.Rows[0]["EndTime"].ToString();
                                        //   EndOUT = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndOUT_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[0]["EndOUT"].ToString();
                                        EmpdateOUT_Check = Convert.ToDateTime(Employee_OUT_PUNCH);
                                        ShiftStartOUT_Check = Convert.ToDateTime(StartOUT);

                                        if (EmpdateOUT_Check < ShiftStartOUT_Check)
                                        {
                                            TimeSpan ts;
                                            ts = ShiftStartOUT_Check - EmpdateOUT_Check;
                                            EarlyOUT = ts.Hours.ToString("00") + ":" + ts.Minutes.ToString("00");
                                            Shift_Check_blb = true;
                                            //break;
                                        }
                                    }

                                }
                            }
                        }


                        //Week OF Day Check
                        bool Check_Week_Off_DOJ = false;
                        string Attn_Date_Day = DateTime.Parse(Date_Value_Str).DayOfWeek.ToString();
                        if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())
                        {

                            //'Check DOJ Date to Report Date
                            DateTime Week_Off_Date;
                            DateTime WH_DOJ_Date_Format;

                            if (((Emp_DS.Rows[intRow]["Wages"].ToString().Trim().ToUpper()) == ("STAFF").ToUpper()) || ((Emp_DS.Rows[intRow]["Wages"].ToString().Trim().ToUpper()) == ("Watch & Ward").ToUpper()))
                            {
                                if (DOJ_Date_Str == "")
                                {
                                    Week_Off_Date = Convert.ToDateTime(Date_Value_Str); //Report Date
                                    WH_DOJ_Date_Format = Convert.ToDateTime(DOJ_Date_Str);
                                    if (WH_DOJ_Date_Format <= Week_Off_Date)
                                    {
                                        Check_Week_Off_DOJ = true;
                                    }
                                    else
                                    {
                                        Check_Week_Off_DOJ = false;
                                    }
                                }
                                else
                                {
                                    Check_Week_Off_DOJ = true;
                                }
                            }
                            else
                            {
                                Check_Week_Off_DOJ = true;
                            }

                            Month_WH_Count = Month_WH_Count + 1;
                            if (isPresent == true)
                            {
                                if (NFH_Day_Check == false)
                                {
                                    if (halfPresent == "1")
                                    {
                                        Present_WH_Count = Convert.ToDecimal(Convert.ToDouble(Present_WH_Count) + (0.5));
                                    }
                                    else if (halfPresent == "0")
                                    {
                                        Present_WH_Count = Present_WH_Count + 1;
                                    }
                                }
                            }

                        }

                        if (isPresent == true)
                        {
                            if (halfPresent == "1")
                            {
                                Present_Count = Convert.ToDecimal(Convert.ToDouble(Present_Count) + (0.5));
                            }
                            else if (halfPresent == "0")
                            {
                                Present_Count = Present_Count + 1;
                            }
                        }
                        else
                        {
                            Appsent_Count = Appsent_Count + 1;
                        }
                        //'colIndex += shiftCount
                        //intK += 1


                        ////OT Hrs Checking
                        //string OT_Hrs_Save = "0";
                        //string HRS_Eligible_Checking = "0";
                        //if (Emp_DS.Rows[intRow]["OTEligible"].ToString().ToUpper() == "Yes".ToString().ToUpper())
                        //{
                        //    string[] Hrs_Spilit1 = Emp_Total_Work_Time_1.Split(':');
                        //    string Hrs_Str1 = Hrs_Spilit1[0].ToString();
                        //    if (Convert.ToDecimal(time_Check_dbl) >= Convert.ToDecimal(9))
                        //    {
                        //        string Minutes_Str1 = Hrs_Spilit1[1].ToString();
                        //        string Minus_Add1 = "0";
                        //        string Final_Hours1 = "0";
                        //        //if (Convert.ToDouble(Minutes_Str1) >= 11 && Convert.ToDouble(Minutes_Str1) <= 20)
                        //        //{
                        //        //    Minus_Add1 = "0.25";
                        //        //}
                        //        //if (Convert.ToDouble(Minutes_Str1) >= 21 && Convert.ToDouble(Minutes_Str1) <= 40)
                        //        //{
                        //        //    Minus_Add1 = "0.50";
                        //        //}
                        //        //if (Convert.ToDouble(Minutes_Str1) >= 41 && Convert.ToDouble(Minutes_Str1) <= 59)
                        //        //{
                        //        //    Minus_Add1 = "1";
                        //        //}

                        //        Final_Hours1 = ((Convert.ToDecimal(time_Check_dbl) - Convert.ToDecimal(8))).ToString();
                        //        OT_Hrs_Save = Final_Hours1;
                        //    }
                        //}

                        ////OT Hours Save Table

                        //Attendance Status
                        if (Pre_Abs == "Half Day")
                        {
                            Shift_Off_Status = "1";
                        }
                        else if (Pre_Abs == "Half Day" && Employee_Shift_Name_DB == "No Shift")
                        {
                            Shift_Off_Status = "2";
                        }
                        else
                        {
                            Shift_Off_Status = "3";
                        }


                        if (Pre_Abs == "Present")
                        {
                            Attn_Status = "P";

                            Ist_Half_Status = "P";
                            IInd_Half_Status = "P";
                        }
                        else if (Pre_Abs == "Half Day")
                        {
                            if (Pre_Abs == "Half Day")
                            {
                                Attn_Status = "P/A";

                                Ist_Half_Status = "P";
                                IInd_Half_Status = "A";
                            }
                            if (Pre_Abs == "Half Day" && Employee_Shift_Name_DB == "No Shift")
                            {
                                Attn_Status = "A/P";

                                Ist_Half_Status = "A";
                                IInd_Half_Status = "P";
                            }
                        }
                        else
                        {
                            Attn_Status = "A";

                            Ist_Half_Status = "A";
                            IInd_Half_Status = "A";
                        }


                        if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())
                        {
                            Attn_Status = "WO";

                            Ist_Half_Status = "WO";
                            IInd_Half_Status = "WO";
                        }

                        if (Present_WH_Count == Convert.ToDecimal(1) || Present_WH_Count == Convert.ToDecimal(0.5))
                        {
                            if (Pre_Abs == "Present")
                            {
                                Attn_Status = "WP";

                                Ist_Half_Status = "WP";
                                IInd_Half_Status = "WP";
                            }
                            else if (Pre_Abs == "Half Day")
                            {
                                if (Pre_Abs == "Half Day")
                                {
                                    Attn_Status = "WP/WO";

                                    Ist_Half_Status = "WP";
                                    IInd_Half_Status = "WO";
                                }
                                if (Pre_Abs == "Half Day" && Employee_Shift_Name_DB == "No Shift")
                                {
                                    Attn_Status = "WO/WP";

                                    Ist_Half_Status = "WO";
                                    IInd_Half_Status = "WP";
                                }
                            }
                            else
                            {
                                Attn_Status = "WO";

                                Ist_Half_Status = "WO";
                                IInd_Half_Status = "WO";
                            }

                        }

                        SSQL = "Select * from  Leave_Register_Mst where EmpNo = '" + Machine_ID_Str + "' and CompCode = '" + SessionCcode + "' ";
                        SSQL = SSQL + " And LocCode = '" + SessionLcode + "' and LeaveStatus = '3'";
                        SSQL += " And Convert(datetime,'" + Convert.ToDateTime(Date_Value_Str).ToString("dd/MM/yyyy") + "',103) ";
                        SSQL = SSQL + " between convert(datetime, FromDate,103) and convert(datetime, ToDate,103)";

                        DataTable dt_leave = objdata.RptEmployeeMultipleDetails(SSQL);


                        //if (dt_leave.Rows.Count > 0)
                        //{
                        //    Automatic_Status_Str = "Manual";
                        //    Attn_Status = dt_leave.Rows[0]["LOP"].ToString();
                        //    if (Convert.ToDecimal(dt_leave.Rows[0]["TotalDays"].ToString()) <= 1)
                        //    {
                        //        LeaveTaken = dt_leave.Rows[0]["TotalDays"].ToString();
                        //        Hours = "0";
                        //    }
                        //    else
                        //    {
                        //        LeaveTaken = "1";
                        //        Hours = "0";
                        //    }
                        //}


                        if (dt_leave.Rows.Count > 0 && (Emp_WH_Day).ToUpper() != (Attn_Date_Day).ToUpper())
                        {
                            if (Attn_Status == "A")
                            {
                                Attn_Status = dt_leave.Rows[0]["LOP"].ToString();

                                Ist_Half_Status = dt_leave.Rows[0]["LOP"].ToString();
                                IInd_Half_Status = dt_leave.Rows[0]["LOP"].ToString();
                            }
                            else
                            {
                                if (Attn_Status == "P/A")
                                {
                                    Attn_Status = "P/" + dt_leave.Rows[0]["LOP"].ToString();

                                    Ist_Half_Status = "P";
                                    IInd_Half_Status = dt_leave.Rows[0]["LOP"].ToString();

                                }
                                else if (Attn_Status == "A/P")
                                {
                                    Attn_Status = dt_leave.Rows[0]["LOP"].ToString() + "/P";

                                    Ist_Half_Status = dt_leave.Rows[0]["LOP"].ToString();
                                    IInd_Half_Status = "P";
                                }
                                else
                                {
                                    Attn_Status = "P/" + dt_leave.Rows[0]["LOP"].ToString();

                                    Ist_Half_Status = "P";
                                    IInd_Half_Status = dt_leave.Rows[0]["LOP"].ToString();
                                }
                            }

                            if (Convert.ToDecimal(dt_leave.Rows[0]["TotalDays"].ToString()) <= 1)
                            {
                                LeaveTaken = dt_leave.Rows[0]["TotalDays"].ToString();
                                Hours = "0";
                            }
                            else
                            {
                                LeaveTaken = "1";
                                Hours = "0";
                            }
                        }

                        SSQL = "Select * from Onduty_Mst where Convert(datetime,'" + Convert.ToDateTime(Date_Value_Str).ToString("dd/MM/yyyy") + "',103) ";
                        SSQL = SSQL + " between convert(datetime,ONDutyFromDate,103)";
                        SSQL = SSQL + " and convert(datetime,ONDutyToDate,103) and Status='3' and TokenNo='" + Machine_ID_Str + "'";

                        DataTable DT_O = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_O.Rows.Count > 0)
                        {
                            Automatic_Status_Str = "Manual";
                            if (DT_O.Rows[0]["WorkType"].ToString() == "Work From Home")
                            {
                                Attn_Status = "WFH";

                                Ist_Half_Status = "WFH";
                                IInd_Half_Status = "WFH";
                            }
                            else if (DT_O.Rows[0]["WorkType"].ToString() == "Work On Holiday")
                            {
                                Attn_Status = "WOH";

                                Ist_Half_Status = "WOH";
                                IInd_Half_Status = "WOH";
                            }
                            else if (DT_O.Rows[0]["WorkType"].ToString() == "Work Hours")
                            {
                                Attn_Status = "WH";

                                Ist_Half_Status = "WH";
                                IInd_Half_Status = "WH";

                            }
                            else if (DT_O.Rows[0]["WorkType"].ToString() == "Extra Hours")
                            {
                                Attn_Status = "EH";

                                Ist_Half_Status = "EH";
                                IInd_Half_Status = "EH";
                            }
                            else
                            {
                                if (Attn_Status == "A")
                                {
                                    Attn_Status = "OD";

                                    Ist_Half_Status = "OD";
                                    IInd_Half_Status = "OD";
                                }
                                else
                                {
                                    if (Attn_Status == "P/A")
                                    {
                                        Attn_Status = "P/OD";

                                        Ist_Half_Status = "P";
                                        IInd_Half_Status = "OD";
                                    }
                                    else if (Attn_Status == "A/P")
                                    {
                                        Attn_Status = "OD/P";

                                        Ist_Half_Status = "OD";
                                        IInd_Half_Status = "P";
                                    }
                                }
                            }
                            if (Convert.ToDecimal(DT_O.Rows[0]["Days"].ToString()) <= 1)
                            {
                                LeaveTaken = DT_O.Rows[0]["Days"].ToString();
                                Hours = DT_O.Rows[0]["Total_hrs"].ToString();
                            }
                            else
                            {
                                LeaveTaken = "1";
                                Hours = "0";
                            }
                        }

                        SSQL = "Select * from MstPermission where EmpNo = '" + Machine_ID_Str + "' and Convert(date,FDate,103)=CONVERT(Datetime,'" + Date_Value_Str + "',103)";
                        SSQL = SSQL + " and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and Status='3'";

                        DataTable DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_P.Rows.Count > 0)
                        {
                            Automatic_Status_Str = "Manual";
                            Attn_Status = "P";
                            LeaveTaken = "0";
                            Hours = DT_P.Rows[0]["PerMin"].ToString();

                            Ist_Half_Status = "P";
                            IInd_Half_Status = "P";
                        }

                        SSQL = "Select * from NFH_Mst where CONVERT(date,Datestr,103) >= CONVERT(date,'" + Date_Value_Str + "',103) and CONVERT(date,Datestr,103) <= CONVERT(date,'" + Date_Value_Str + "',103)";
                        SSQL += " And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";

                        DataTable NFH = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (NFH.Rows.Count > 0)
                        {
                            Attn_Status = "H";

                            Ist_Half_Status = "H";
                            IInd_Half_Status = "H";
                        }


                        //string SSQL = "";
                        DataTable DT_Check = new DataTable();
                        DataTable mDataSet = new DataTable();
                        //Update Employee Worked_Days
                        //SSQL = "Select * from LogTime_Days where MachineID='" + Get_Machine_ID + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Attn_Date_Str='" + Date_Value_Str + "'";
                        //mDataSet = objdata.RptEmployeeMultipleDetails(SSQL);
                        //if (mDataSet.Rows.Count != 0)
                        //{

                        SSQL = "Delete from LogTime_Days where MachineID='" + Get_Machine_ID + "' And CompCode='" + SessionCcode + "' And ";
                        SSQL = SSQL + " LocCode ='" + SessionLcode + "' And Attn_Date_Str='" + Date_Value_Str + "'";

                        objdata.RptEmployeeMultipleDetails(SSQL);


                        //    //SSQL = "Delete from OTHours where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And TranDate='" + Date_Value_Str + "'";
                        //    //objdata.RptEmployeeMultipleDetails(SSQL);


                        //}

                        SSQL = "Insert Into LogTime_Days(CompCode,LocCode,MachineID,ExistingCode,FirstName,LastName,DeptName,";
                        SSQL = SSQL + " Designation,DOJ,Wages,Present,Wh_Check,Wh_Count,Wh_Present_Count,Shift,Total_Hrs,Attn_Date_Str,Attn_Date,";
                        SSQL = SSQL + " TimeIN,TimeOUT,Total_Hrs1,TypeName,Present_Absent,Division,Multi_IN,Multi_OUT,OT_Hrs,LateIN,EarlyOUT,";
                        SSQL = SSQL + " Attn_Status,EntryStatus,ShiftOffStatus,LeaveTaken,TakenHours,CreateBy,CreateOn,Ist_Half_Status,IInd_Half_Status)";
                        SSQL = SSQL + " Values('" + SessionCcode + "','" + SessionLcode + "','" + Get_Machine_ID + "','" + Emp_DS.Rows[intRow]["ExistingCode"] + "',";
                        SSQL = SSQL + " '" + Emp_DS.Rows[intRow]["FirstName"] + "','" + Emp_DS.Rows[intRow]["LastName"] + "',";
                        SSQL = SSQL + " '" + Emp_DS.Rows[intRow]["DeptName"] + "','" + Emp_DS.Rows[intRow]["Designation"] + "',";
                        SSQL = SSQL + " '" + Emp_DS.Rows[intRow]["DOJ"] + "','" + Emp_DS.Rows[intRow]["Wages"] + "','" + Present_Count + "',";
                        SSQL = SSQL + " '" + Check_Week_Off_DOJ + "','" + Month_WH_Count + "','" + Present_WH_Count + "','" + Employee_Shift_Name_DB + "',";
                        SSQL = SSQL + " '" + time_Check_dbl + "','" + Date_Value_Str + "','" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + "',";
                        SSQL = SSQL + " '" + INTime + "','" + OUTTime + "','" + Emp_Total_Work_Time_1 + "','" + ShiftType + "','" + Pre_Abs + "',";
                        SSQL = SSQL + " '" + Emp_DS.Rows[intRow]["Division"].ToString() + "','" + Multi_IN_Store + "','" + Multi_OUT_Store + "',";
                        SSQL = SSQL + " '0','" + LateIN + "','" + EarlyOUT + "','" + Attn_Status + "','" + Automatic_Status_Str + "',";
                        SSQL = SSQL + " '" + Shift_Off_Status + "','" + LeaveTaken + "','" + Hours + "','" + SessionUserName + "',GetDate(),";
                        SSQL = SSQL + " '" + Ist_Half_Status + "','" + IInd_Half_Status + "')";
                        objdata.RptEmployeeMultipleDetails(SSQL);


                        //Log_ImproperDays
                        //if (ShiftType.ToUpper().ToString() == "Improper".ToUpper().ToString())
                        //{
                        //    SSQL = "Select * from Log_ImproperDays where MachineID='" + Get_Machine_ID + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Attn_Date_Str='" + Date_Value_Str + "'";
                        //    mDataSet = objdata.RptEmployeeMultipleDetails(SSQL);
                        //    if (mDataSet.Rows.Count != 0)
                        //    {
                        //        SSQL = "Delete from Log_ImproperDays where MachineID='" + Get_Machine_ID + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Attn_Date_Str='" + Date_Value_Str + "'";
                        //        objdata.RptEmployeeMultipleDetails(SSQL);
                        //    }
                        //    SSQL = "Insert Into Log_ImproperDays(CompCode,LocCode,MachineID,ExistingCode,Attn_Date_Str,TimeIN,TimeOUT,Total_Hrs1,TypeName,Total_Hrs) Values('" + SessionCcode + "','" + SessionLcode + "',";
                        //    SSQL = SSQL + "'" + Get_Machine_ID + "','" + Emp_DS.Rows[intRow]["ExistingCode"] + "','" + Date_Value_Str + "','" + INTime + "','" + OUTTime + "','" + Emp_Total_Work_Time_1 + "',";
                        //    SSQL = SSQL + "'" + ShiftType + "','" + time_Check_dbl + "')";
                        //    objdata.RptEmployeeMultipleDetails(SSQL);
                        //}


                        Present_Count = 0;
                        Check_Week_Off_DOJ = false;
                        Month_WH_Count = 0;
                        Present_WH_Count = 0;
                        Employee_Shift_Name_DB = "No Shift";
                        //'Employee_Shift_Name_DB
                        //'Final_Count = Present_Count
                        //'Month_WH_Count
                        //'Present_WH_Count
                        //'time_Check_dbl
                    }

                    intI += 1;
                    Total_Days_Count = 0;
                    Final_Count = 0;
                    Appsent_Count = 0;
                    Present_Count = 0;
                    //Month_WH_Count = 0;
                    Present_WH_Count = 0;
                    NFH_Days_Count = 0;
                    NFH_Days_Present_Count = 0;
                }
            }
        }
        catch (Exception ex)
        {

        }
    }


    public string OutPunch_Get(string MachineID_Out, string OUT_Date_Str, string OUT_Date_Str1, string Time_Previous_Date)
    {
        string query = "";
        string SSQL = "";
        DataTable mLocalDS_New = new DataTable();
        DataTable mDataSet_New = new DataTable();

        SSQL = "Select MachineID,Max(TimeOUT) as [TimeOUT] from LogTime_OUT where MachineID='" + MachineID_Out + "'";
        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(OUT_Date_Str).ToString("yyyy/MM/dd") + " " + "08:00' And TimeOUT <='" + Convert.ToDateTime(OUT_Date_Str1).ToString("yyyy/MM/dd") + " " + "10:00'";
        SSQL = SSQL + " Group By MachineID";
        SSQL = SSQL + " Order By Max(TimeOUT)";
        mLocalDS_New = objdata.RptEmployeeMultipleDetails(SSQL);

        if (mLocalDS_New.Rows.Count == 0)
        {
            query = "";
            return query;
        }
        else
        {
            for (int iTabRow = 0; iTabRow < mLocalDS_New.Rows.Count; iTabRow++)
            {
                string Machine_ID_Check = "";
                string Time_IN_Check_Shift = "";
                string Time_OUT_Check = "";

                Machine_ID_Check = mLocalDS_New.Rows[iTabRow]["MachineID"].ToString();
                SSQL = "Select MachineID,TimeIN from LogTime_IN where MachineID='" + Machine_ID_Check + "' And Compcode='" + SessionCcode + "'";
                SSQL = SSQL + " And LocCode='" + SessionLcode + "'";
                SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(OUT_Date_Str).ToString("yyyy/MM/dd") + " " + "02:00'";
                SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(OUT_Date_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN Desc";
                mDataSet_New = objdata.RptEmployeeMultipleDetails(SSQL);
                if (mDataSet_New.Rows.Count == 0)
                {
                    Time_IN_Check_Shift = "";
                    Time_OUT_Check = mLocalDS_New.Rows[iTabRow]["TimeOUT"].ToString();
                    //Check Night Shift IN Time
                    //2nd Shift Check
                    string Shift_Start_Time = OUT_Date_Str + " " + "06:00";
                    string Shift_End_Time = OUT_Date_Str + " " + "10:00";
                    string Employee_Time = "";
                    DateTime ShiftdateStartIN;
                    DateTime ShiftdateEndIN;
                    DateTime EmpdateIN;

                    Employee_Time = Time_OUT_Check;
                    ShiftdateStartIN = System.Convert.ToDateTime(Shift_Start_Time);
                    ShiftdateEndIN = System.Convert.ToDateTime(Shift_End_Time);
                    EmpdateIN = System.Convert.ToDateTime(Employee_Time);

                    if ((EmpdateIN >= ShiftdateStartIN) && (EmpdateIN <= ShiftdateEndIN))
                    {
                        //Check Previous Day Night Shift In Time
                        SSQL = "Select MachineID,TimeIN from LogTime_IN where MachineID='" + Machine_ID_Check + "' And Compcode='" + SessionCcode + "'";
                        SSQL = SSQL + " And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Time_Previous_Date).ToString("yyyy/MM/dd") + " " + "18:00'";
                        SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(OUT_Date_Str).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN Desc";
                        mDataSet_New = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (mDataSet_New.Rows.Count <= 0)
                        {
                            SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + MachineID_Out + "'";
                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(OUT_Date_Str).ToString("yyyy/MM/dd") + " " + "08:00' And TimeOUT <='" + Convert.ToDateTime(OUT_Date_Str1).ToString("yyyy/MM/dd") + " " + "10:00'";
                            SSQL = SSQL + " Order by TimeOUT";
                            query = SSQL;
                            return query;
                        }
                        else
                        {
                            query = "";
                            return query;
                        }
                    }
                    else
                    {
                        //Check With Next Date
                        Shift_Start_Time = OUT_Date_Str1 + " " + "07:00";
                        Shift_End_Time = OUT_Date_Str1 + " " + "09:45";
                        Employee_Time = Time_OUT_Check;

                        ShiftdateStartIN = System.Convert.ToDateTime(Shift_Start_Time);
                        ShiftdateEndIN = System.Convert.ToDateTime(Shift_End_Time);
                        EmpdateIN = System.Convert.ToDateTime(Employee_Time);

                        if ((EmpdateIN >= ShiftdateStartIN) && (EmpdateIN <= ShiftdateEndIN))
                        {
                            SSQL = "Select MachineID,TimeIN from LogTime_IN where MachineID='" + Machine_ID_Check + "' And Compcode='" + SessionCcode + "'";
                            SSQL = SSQL + " And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(OUT_Date_Str1).ToString("yyyy/MM/dd") + " " + "06:00' And TimeIN <='" + Convert.ToDateTime(OUT_Date_Str1).ToString("yyyy/MM/dd") + " " + "09:45' Order by TimeIN Desc";
                            mDataSet_New = objdata.RptEmployeeMultipleDetails(SSQL);
                            if (mDataSet_New.Rows.Count <= 0)
                            {
                                //Check With Current Date Night Shift
                                SSQL = "Select MachineID,TimeIN from LogTime_IN where MachineID='" + Machine_ID_Check + "' And Compcode='" + SessionCcode + "'";
                                SSQL = SSQL + " And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(OUT_Date_Str).ToString("yyyy/MM/dd") + " " + "18:00' And TimeIN <='" + Convert.ToDateTime(OUT_Date_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN Desc";
                                mDataSet_New = objdata.RptEmployeeMultipleDetails(SSQL);
                                if (mDataSet_New.Rows.Count <= 0)
                                {
                                    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + MachineID_Out + "'";
                                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(OUT_Date_Str).ToString("yyyy/MM/dd") + " " + "08:00' And TimeOUT <='" + Convert.ToDateTime(OUT_Date_Str1).ToString("yyyy/MM/dd") + " " + "10:00'";
                                    SSQL = SSQL + " Order by TimeOUT";
                                    query = SSQL;
                                    return query;
                                }
                                else
                                {
                                    query = "";
                                    return query;
                                }
                            }
                            else
                            {
                                query = "";
                                return query;
                            }
                        }
                        else
                        {
                            SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + MachineID_Out + "'";
                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(OUT_Date_Str).ToString("yyyy/MM/dd") + " " + "08:00' And TimeOUT <='" + Convert.ToDateTime(OUT_Date_Str1).ToString("yyyy/MM/dd") + " " + "10:00'";
                            SSQL = SSQL + " Order by TimeOUT";
                            query = SSQL;
                            return query;
                        }
                    }

                }
                else
                {
                    query = "";
                    return query;
                }
            }
        }

        return query;
    }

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

    public string Right_Val(string Value, int Length)
    {

        int i = 0;
        i = 0;
        if (Value.Length >= Length)
        {
            //i = Value.Length - Length
            return Value.Substring(Value.Length - Length, Length);
        }
        else
        {
            return Value;
        }
    }

    protected void RdbShiftWise_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            ddlShiftType_SelectedIndexChanged(sender, e);

            txtToTime_TextChanged(sender, e);
        }
        catch (Exception ex)
        {

        }
    }

    private void Load_Data_LogTime()
    {
        try
        {
            //String SSQL = "";
            //DataTable DT = new DataTable();

            //if (txtExistingCode.SelectedItem.Text != "-Select-")
            //{

            //    SSQL = "Select TimeIN,Attn_Date_Str,TimeOUT from LogTime_Days where CompCode= '" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
            //    SSQL = SSQL + " and MachineID= '" + txtExistingCode.SelectedValue + "' and Attn_Date_Str= '" + txtShiftDate.Text + "' ";

            //    DT = objdata.RptEmployeeMultipleDetails(SSQL);

            //    if (DT.Rows.Count != 0)
            //    {
            //        //ddlFromTime.SelectItem.text = DT.Rows[0]["TimeIN"].ToString();
            //        txtOUTDate.Text = DT.Rows[0]["Attn_Date_Str"].ToString();
            //        txtToTime.Text = DT.Rows[0]["TimeOUT"].ToString();
            //    }
            //}
        }
        catch (Exception ex)
        {

        }
    }



    private void LogDays()
    {
        try
        {
            DateTime date1 = Convert.ToDateTime(hfLockFromDate.Value);
            string dat = hfLockToDate.Value;
            DateTime Date2 = Convert.ToDateTime(dat);

            int daycount = (int)((Date2 - date1).TotalDays);

            DataTable DT_Month = new DataTable();

            string CurDate = DateTime.Now.ToString("dd/MM/yyyy");

            DT_Month = objdata.RptEmployeeMultipleDetails("Select DATENAME(MONTH,Convert(Date,'" + CurDate + "',105)) AS [Month]");

            if (ddlMonth.SelectedItem.Text == DT_Month.Rows[0]["Month"].ToString())
            {
                txtShiftDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
                txtToDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            }
            else
            {
                txtShiftDate.Text = hfLockFromDate.Value.ToString();
                txtToDate.Text = hfLockToDate.Value.ToString();
            }

            string Query_header = "";
            string Query_Pivot = "";
            //'<a style=background-background-color:Yellow;border-background-color: black;>'++'</a>'


            //Query_header = " Case When isnull([1],'A')='WO' Then '<a style=background-color: Tomato;>'+ isnull([1],'A') +'</a>' Else isnull([1],'A') End [1], ";
            //Query_header = Query_header + " Case When isnull([2],'A')='WO' Then '<a style=background-color: Tomato;>'+ isnull([2],'A') +'</a>' Else isnull([2],'A') End [2],";
            //Query_header = Query_header + " Case When isnull([3],'A')='WO' Then '<a style=background-color: Tomato;>'+ isnull([3],'A') +'</a>' Else isnull([3],'A') End [3],";
            //Query_header = Query_header + " Case When isnull([4],'A')='WO' Then '<a style=background-color: Tomato;>'+ isnull([4],'A') +'</a>' Else isnull([1],'A') End [4],";
            //Query_header = Query_header + " Case When isnull([5],'A')='WO' Then '<a style=background-color: Tomato;>'+ isnull([5],'A') +'</a>' Else isnull([5],'A') End [5],";
            //Query_header = Query_header + " Case When isnull([6],'A')='WO' Then '<a style=background-color: Tomato;>'+ isnull([6],'A') +'</a>' Else isnull([6],'A') End [6],";
            //Query_header = Query_header + " Case When isnull([7],'A')='WO' Then '<a style=background-color: Tomato;>'+ isnull([7],'A') +'</a>' Else isnull([7],'A') End [7],";
            //Query_header = Query_header + " Case When isnull([8],'A')='WO' Then '<a style=background-color: Tomato;>'+ isnull([8],'A') +'</a>' Else isnull([8],'A') End [8],";
            //Query_header = Query_header + " Case When isnull([9],'A')='WO' Then '<a style=background-color: Tomato;>'+ isnull([9],'A') +'</a>' Else isnull([9],'A') End [9],";
            //Query_header = Query_header + " Case When isnull([10],'A')='WO' Then '<a style=background-color: Tomato;>'+ isnull([10],'A') +'</a>' Else isnull([10],'A') End [10],";
            //Query_header = Query_header + " Case When isnull([11],'A')='WO' Then '<a style=background-color: Tomato;>'+ isnull([11],'A') +'</a>' Else isnull([11],'A') End [11],";
            //Query_header = Query_header + " Case When isnull([12],'A')='WO' Then '<a style=background-color: Tomato;>'+ isnull([12],'A') +'</a>' Else isnull([12],'A') End [12],";
            //Query_header = Query_header + " Case When isnull([13],'A')='WO' Then '<a style=background-color: Tomato;>'+ isnull([13],'A') +'</a>' Else isnull([13],'A') End [13],";
            //Query_header = Query_header + " Case When isnull([14],'A')='WO' Then '<a style=background-color: Tomato;>'+ isnull([14],'A') +'</a>' Else isnull([14],'A') End [14],";
            //Query_header = Query_header + " Case When isnull([15],'A')='WO' Then '<a style=background-color: Tomato;>'+ isnull([15],'A') +'</a>' Else isnull([15],'A') End [15],";
            //Query_header = Query_header + " Case When isnull([16],'A')='WO' Then '<a style=background-color: Tomato;>'+ isnull([16],'A') +'</a>' Else isnull([16],'A') End [16],";
            //Query_header = Query_header + " Case When isnull([17],'A')='WO' Then '<a style=background-color: Tomato;>'+ isnull([17],'A') +'</a>' Else isnull([17],'A') End [17],";
            //Query_header = Query_header + " Case When isnull([18],'A')='WO' Then '<a style=background-color: Tomato;>'+ isnull([18],'A') +'</a>' Else isnull([18],'A') End [18],";
            //Query_header = Query_header + " Case When isnull([19],'A')='WO' Then '<a style=background-color: Tomato;>'+ isnull([19],'A') +'</a>' Else isnull([19],'A') End [19],";
            //Query_header = Query_header + " Case When isnull([20],'A')='WO' Then '<a style=background-color: Tomato;>'+ isnull([20],'A') +'</a>' Else isnull([20],'A') End [20],";
            //Query_header = Query_header + " Case When isnull([21],'A')='WO' Then '<a style=background-color: Tomato;>'+ isnull([21],'A') +'</a>' Else isnull([21],'A') End [21],";
            //Query_header = Query_header + " Case When isnull([22],'A')='WO' Then '<a style=background-color: Tomato;>'+ isnull([22],'A') +'</a>' Else isnull([22],'A') End [22],";
            //Query_header = Query_header + " Case When isnull([23],'A')='WO' Then '<a style=background-color: Tomato;>'+ isnull([23],'A') +'</a>' Else isnull([23],'A') End [23],";
            //Query_header = Query_header + " Case When isnull([24],'A')='WO' Then '<a style=background-color: Tomato;>'+ isnull([24],'A') +'</a>' Else isnull([24],'A') End [24],";
            //Query_header = Query_header + " Case When isnull([25],'A')='WO' Then '<a style=background-color: Tomato;>'+ isnull([25],'A') +'</a>' Else isnull([25],'A') End [25],";
            //Query_header = Query_header + " Case When isnull([26],'A')='WO' Then '<a style=background-color: Tomato;>'+ isnull([26],'A') +'</a>' Else isnull([26],'A') End [26],";
            //Query_header = Query_header + " Case When isnull([27],'A')='WO' Then '<a style=background-color: Tomato;>'+ isnull([27],'A') +'</a>' Else isnull([27],'A') End [27],";
            //Query_header = Query_header + " Case When isnull([28],'A')='WO' Then '<a style=background-color: Tomato;>'+ isnull([28],'A') +'</a>' Else isnull([28],'A') End [28],";
            //Query_header = Query_header + " Case When isnull([29],'A')='WO' Then '<a style=background-color: Tomato;>'+ isnull([29],'A') +'</a>' Else isnull([29],'A') End [29],";
            //Query_header = Query_header + " Case When isnull([30],'A')='WO' Then '<a style=background-color: Tomato;>'+ isnull([30],'A') +'</a>' Else isnull([30],'A') End [30],";
            //Query_header = Query_header + " Case When isnull([31],'A')='WO' Then '<a style=background-color: Tomato;>'+ isnull([31],'A') +'</a>' Else isnull([31],'A') End [31]";


            //Query_header = " isnull([1],'A')[1],isnull([2],'A')[2],isnull([3],'A')[3],isnull([4],'A')[4],isnull([5],'A')[5], isnull([6],'A')[6],isnull([7],'A')[7],";
            //Query_header = Query_header + " isnull([8],'A')[8],isnull([9],'A')[9], isnull([10],'A')[10],isnull([11],'A')[11],isnull([12],'A')[12],isnull([13],'A')[13],";
            //Query_header = Query_header + " isnull([14],'A')[14],isnull([15],'A')[15],isnull([16],'A')[16],isnull([17],'A')[17], isnull([18],'A')[18],isnull([19],'A')[19],";
            //Query_header = Query_header + " isnull([20],'A')[20],isnull([21],'A')[21], isnull([22],'A')[22],isnull([23],'A')[23],isnull([24],'A')[24],isnull([25],'A')[25],";
            //Query_header = Query_header + " isnull([26],'A')[26],isnull([27],'A')[27],isnull([28],'A')[28],isnull([29],'A')[29], isnull([30],'A')[30],isnull([31],'A')[31] ";


            Query_header = " Case When c=6 then isnull([1],'0')  When c=7 then isnull([1],'0') Else isnull([1],'ND') End [1], ";
            Query_header = Query_header + " Case When c=6 then isnull([2],'0') When c=7 then isnull([2],'0') Else isnull([2],'ND') End [2],";
            Query_header = Query_header + " Case When c=6 then isnull([3],'0') When c=7 then isnull([3],'0') Else isnull([3],'ND') End [3],";
            Query_header = Query_header + " Case When c=6 then isnull([4],'0') When c=7 then isnull([4],'0') Else isnull([4],'ND') End [4],";
            Query_header = Query_header + " Case When c=6 then isnull([5],'0') When c=7 then isnull([5],'0') Else isnull([5],'ND') End [5],";
            Query_header = Query_header + " Case When c=6 then isnull([6],'0') When c=7 then isnull([6],'0') Else isnull([6],'ND') End [6],";
            Query_header = Query_header + " Case When c=6 then isnull([7],'0') When c=7 then isnull([7],'0') Else isnull([7],'ND') End [7],";
            Query_header = Query_header + " Case When c=6 then isnull([8],'0') When c=7 then isnull([8],'0') Else isnull([8],'ND') End [8],";
            Query_header = Query_header + " Case When c=6 then isnull([9],'0') When c=7 then isnull([9],'0') Else isnull([9],'ND') End [9],";
            Query_header = Query_header + " Case When c=6 then isnull([10],'0') When c=7 then isnull([10],'0') Else isnull([10],'ND') End [10],";
            Query_header = Query_header + " Case When c=6 then isnull([11],'0') When c=7 then isnull([11],'0') Else isnull([11],'ND') End [11],";
            Query_header = Query_header + " Case When c=6 then isnull([12],'0') When c=7 then isnull([12],'0') Else isnull([12],'ND') End [12],";
            Query_header = Query_header + " Case When c=6 then isnull([13],'0') When c=7 then isnull([13],'0') Else isnull([13],'ND') End [13],";
            Query_header = Query_header + " Case When c=6 then isnull([14],'0') When c=7 then isnull([14],'0') Else isnull([14],'ND') End [14],";
            Query_header = Query_header + " Case When c=6 then isnull([15],'0') When c=7 then isnull([15],'0') Else isnull([15],'ND') End [15],";
            Query_header = Query_header + " Case When c=6 then isnull([16],'0') When c=7 then isnull([16],'0') Else isnull([16],'ND') End [16],";
            Query_header = Query_header + " Case When c=6 then isnull([17],'0') When c=7 then isnull([17],'0') Else isnull([17],'ND') End [17],";
            Query_header = Query_header + " Case When c=6 then isnull([18],'0') When c=7 then isnull([18],'0') Else isnull([18],'ND') End [18],";
            Query_header = Query_header + " Case When c=6 then isnull([19],'0') When c=7 then isnull([19],'0') Else isnull([19],'ND') End [19],";
            Query_header = Query_header + " Case When c=6 then isnull([20],'0') When c=7 then isnull([20],'0') Else isnull([20],'ND') End [20],";
            Query_header = Query_header + " Case When c=6 then isnull([21],'0') When c=7 then isnull([21],'0') Else isnull([21],'ND') End [21],";
            Query_header = Query_header + " Case When c=6 then isnull([22],'0') When c=7 then isnull([22],'0') Else isnull([22],'ND') End [22],";
            Query_header = Query_header + " Case When c=6 then isnull([23],'0') When c=7 then isnull([23],'0') Else isnull([23],'ND') End [23],";
            Query_header = Query_header + " Case When c=6 then isnull([24],'0') When c=7 then isnull([24],'0') Else isnull([24],'ND') End [24],";
            Query_header = Query_header + " Case When c=6 then isnull([25],'0') When c=7 then isnull([25],'0') Else isnull([25],'ND') End [25],";
            Query_header = Query_header + " Case When c=6 then isnull([26],'0') When c=7 then isnull([26],'0') Else isnull([26],'ND') End [26],";
            Query_header = Query_header + " Case When c=6 then isnull([27],'0') When c=7 then isnull([27],'0') Else isnull([27],'ND') End [27],";
            Query_header = Query_header + " Case When c=6 then isnull([28],'0') When c=7 then isnull([28],'0') Else isnull([28],'ND') End [28],";
            Query_header = Query_header + " Case When c=6 then isnull([29],'0') When c=7 then isnull([29],'0') Else isnull([29],'ND') End [29],";
            Query_header = Query_header + " Case When c=6 then isnull([30],'0') When c=7 then isnull([30],'0') Else isnull([30],'ND') End [30],";
            Query_header = Query_header + " Case When c=6 then isnull([31],'0') When c=7 then isnull([31],'0') Else isnull([31],'ND') End [31] ";

            Query_Pivot = "[1],[2],[3],[4],[5],[6],[7],[8],[9],[10],[11],[12],[13],[14],[15],[16],[17],[18],[19],[20],[21],[22],[23],[24],[25],[26],[27],";
            Query_Pivot = Query_Pivot + "[28],[29],[30],[31] ";


            SSQL = " Select c,ShiftDay," + Query_header + " From ( ";

            SSQL += " Select 1[c],'Shift Code'[ShiftDay],DATENAME(dd,Attn_Date)[Day_V],Case when LD.Shift='SHIFT1' then 'FS' ";
            SSQL += " When LD.Shift='SHIFT2' Then 'SS' When LD.Shift='SHIFT3' then 'TS' When LD.Shift= 'GENERAL' Then 'GS' ";
            SSQL += " When LD.Shift= 'No Shift' Then 'NS' When LD.Shift='SHIFT4' Then '4th' When LD.Shift='SHIFT5' Then '5th' else '' end [Presents] From LogTime_Days LD ";
            SSQL += " Inner join Employee_Mst EM on EM.LocCode= LD.LocCode And EM.CompCode= LD.CompCode And EM.ExistingCode= LD.ExistingCode ";
            SSQL += " Where LD.LocCode= '" + SessionLcode + "' And EM.LocCode='" + SessionLcode + "' And EM.ExistingCode= '" + txtExistingCode.SelectedValue + "' ";
            SSQL += " And CONVERT(Date, LD.Attn_Date,103) >= CONVERT(Date,'" + date1.ToString() + "',103) And ";
            SSQL += " CONVERT(Date, LD.Attn_Date,103) <= CONVERT(Date,'" + Date2.ToString() + "',103) ";

            SSQL += " UNION ALL ";

            SSQL += " Select 2[c],'1 Half'[ShiftDay], DATENAME(dd, Attn_Date)[Day_V],Ist_Half_Status[Presents] From LogTime_Days LD ";
            SSQL += " Inner join Employee_Mst EM on EM.LocCode=LD.LocCode And EM.CompCode= LD.CompCode And EM.ExistingCode= LD.ExistingCode ";
            SSQL += " Where LD.LocCode='" + SessionLcode + "' And EM.LocCode='" + SessionLcode + "' And EM.ExistingCode='" + txtExistingCode.SelectedValue + "' ";
            SSQL += " And CONVERT(Date,LD.Attn_Date,103) >= CONVERT(Date,'" + date1.ToString() + "',103) ";
            SSQL += " And CONVERT(Date,LD.Attn_Date,103) <= CONVERT(Date,'" + Date2.ToString() + "',103) ";

            SSQL += " UNION ALL ";

            SSQL += " Select 3[c],'Time I'[ShiftDay],DATENAME(dd, Attn_Date)[Day_V],";
            SSQL += " Case When LD.TimeIN='' Then '' Else Format(cast(LD.TimeIN as datetime),'HH:mm') End[Presents] From LogTime_Days LD ";
            SSQL += " Inner join Employee_Mst EM on EM.LocCode= LD.LocCode And EM.CompCode= LD.CompCode And EM.ExistingCode= LD.ExistingCode ";
            SSQL += " Where CONVERT(Date, LD.Attn_Date,103) >= CONVERT(Date,'" + date1.ToString() + "',103) And ";
            SSQL += " CONVERT(Date, LD.Attn_Date,103) <= CONVERT(Date,'" + Date2.ToString() + "',103) And ";
            SSQL += " EM.LocCode='" + SessionLcode + "' And LD.LocCode= '" + SessionLcode + "' And EM.ExistingCode= '" + txtExistingCode.SelectedValue + "' ";

            SSQL += " UNION ALL ";

            SSQL += " Select 4 [c],'2 Half' [ShiftDay], DATENAME(dd, Attn_Date) [Day_V],IInd_Half_Status[Presents] From LogTime_Days LD ";
            SSQL += " Inner Join Employee_Mst EM on EM.LocCode=LD.LocCode And EM.CompCode= LD.CompCode And EM.ExistingCode= LD.ExistingCode ";
            SSQL += " Where LD.LocCode='" + SessionLcode + "'  And CONVERT(Date,LD.Attn_Date,103) >= CONVERT(Date,'" + date1.ToString() + "',103) ";
            SSQL += " And CONVERT(Date, LD.Attn_Date,103) <= CONVERT(Date,'" + Date2 + "',103) And EM.LocCode='" + SessionLcode + "' And ";
            SSQL += " EM.ExistingCode= '" + txtExistingCode.SelectedValue + "' ";

            SSQL += " UNION ALL ";

            SSQL += " Select 5 [c],'Time II' [ShiftDay],DATENAME(dd, Attn_Date) [Day_V],";
            SSQL += " Case When LD.TimeOUT='' Then '' Else Format(cast(LD.TimeOUT as datetime),'HH:mm')End[Presents] From LogTime_Days LD ";
            SSQL += " Inner join Employee_Mst EM on EM.LocCode= LD.LocCode And EM.CompCode= LD.CompCode And EM.ExistingCode= LD.ExistingCode ";
            SSQL += " Where LD.LocCode= '" + SessionLcode + "' And EM.LocCode='" + SessionLcode + "' And EM.ExistingCode= '" + txtExistingCode.SelectedValue + "' ";
            SSQL += " And CONVERT(Date, LD.Attn_Date,103) >= CONVERT(Date,'" + date1.ToString() + "',103) ";
            SSQL += " And CONVERT(Date, LD.Attn_Date,103) <= CONVERT(Date,'" + Date2.ToString() + "',103) ";

            SSQL += " UNION ALL ";

            SSQL += " Select 6 [c],'OT' [ShiftDay], DATENAME(dd, Attn_Date) [Day_V],Isnull(OT.OTHrs,'0') [Presents] From LogTime_Days LD ";
            SSQL += " Inner Join Employee_Mst EM on EM.LocCode=LD.LocCode And EM.CompCode= LD.CompCode And EM.ExistingCode= LD.ExistingCode ";
            SSQL += " Left join OTHours OT on EM.LocCode= OT.LCode And EM.CompCode= OT.CCode And EM.ExistingCode= OT.TokenNo and ";
            SSQL += " Convert(date, LD.Attn_Date,105)=convert(date, OT.TranDate,105) ";
            SSQL += " where LD.LocCode='" + SessionLcode + "' And EM.LocCode='" + SessionLcode + "' And EM.ExistingCode='" + txtExistingCode.SelectedValue + "' ";
            SSQL += " And Status='3' And CONVERT(Date,LD.Attn_Date,103) >= CONVERT(Date,'" + date1.ToString() + "',103) ";
            SSQL += " And CONVERT(Date,LD.Attn_Date,103) <= CONVERT(Date,'" + Date2.ToString() + "',103) ";

            SSQL += " UNION ALL ";

            SSQL += " Select 7 [c],'Extra Hour' [ShiftDay], DATENAME(dd, Convert(Date,ONDutyFromDate,105)) [Day_V],Isnull(Total_hrs,'0') [Presents] From OnDuty_Mst LD ";
            SSQL += " Inner Join Employee_Mst EM on EM.LocCode=LD.LocCode And EM.CompCode= LD.CompCode And EM.ExistingCode= LD.TokenNo  ";
            SSQL += " Where LD.LocCode='" + SessionLcode + "' And EM.LocCode='" + SessionLcode + "' And EM.ExistingCode='" + txtExistingCode.SelectedValue + "' ";
            SSQL += " And Status='3' And WorkType='Extra Hours' And CONVERT(Date,LD.ONDutyFromDate,103) >= CONVERT(Date,'" + date1.ToString() + "',103) ";
            SSQL += " And CONVERT(Date,LD.ONDutyFromDate,103) <= CONVERT(Date,'" + Date2.ToString() + "',103) ";

            SSQL += " ) as CV Pivot(max(Presents) for Day_V in (" + Query_Pivot + ")) as AvgIncomePerDay order by c asc ";

            DataTable DT = objdata.RptEmployeeMultipleDetails(SSQL);

            DataRow dr;

            if (DT.Rows.Count == 5)
            {
                dr = DT.NewRow();

                dr["c"] = 6;
                dr["ShiftDay"] = "OT";
                dr["1"] = "0";
                dr["2"] = "0";
                dr["3"] = "0";
                dr["4"] = "0";
                dr["5"] = "0";
                dr["6"] = "0";
                dr["7"] = "0";
                dr["8"] = "0";
                dr["9"] = "0";
                dr["10"] = "0";
                dr["11"] = "0";
                dr["12"] = "0";
                dr["13"] = "0";
                dr["14"] = "0";
                dr["15"] = "0";
                dr["16"] = "0";
                dr["17"] = "0";
                dr["18"] = "0";
                dr["19"] = "0";
                dr["20"] = "0";
                dr["21"] = "0";
                dr["22"] = "0";
                dr["23"] = "0";
                dr["24"] = "0";
                dr["25"] = "0";
                dr["26"] = "0";
                dr["27"] = "0";
                dr["28"] = "0";
                dr["29"] = "0";
                dr["30"] = "0";
                dr["31"] = "0";

                DT.Rows.Add(dr);

                dr = DT.NewRow();

                dr["c"] = 7;
                dr["ShiftDay"] = "Extra Hour";
                dr["1"] = "0";
                dr["2"] = "0";
                dr["3"] = "0";
                dr["4"] = "0";
                dr["5"] = "0";
                dr["6"] = "0";
                dr["7"] = "0";
                dr["8"] = "0";
                dr["9"] = "0";
                dr["10"] = "0";
                dr["11"] = "0";
                dr["12"] = "0";
                dr["13"] = "0";
                dr["14"] = "0";
                dr["15"] = "0";
                dr["16"] = "0";
                dr["17"] = "0";
                dr["18"] = "0";
                dr["19"] = "0";
                dr["20"] = "0";
                dr["21"] = "0";
                dr["22"] = "0";
                dr["23"] = "0";
                dr["24"] = "0";
                dr["25"] = "0";
                dr["26"] = "0";
                dr["27"] = "0";
                dr["28"] = "0";
                dr["29"] = "0";
                dr["30"] = "0";
                dr["31"] = "0";

                DT.Rows.Add(dr);
            }

            rptDays.DataSource = DT;
            rptDays.DataBind();
            ViewState["Days"] = rptDays.DataSource;


            DataTable DT_Cate = new DataTable();

            SSQL = "Select CatName,DOJ,HolidayEligible from Employee_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and ";
            SSQL = SSQL + " EmpNo ='" + txtExistingCode.SelectedValue + "'";

            DT_Cate = objdata.RptEmployeeMultipleDetails(SSQL);

            //Summary Display

            string DOJ = DT_Cate.Rows[0]["DOJ"].ToString();
            string Holiday_Eligible = DT_Cate.Rows[0]["HolidayEligible"].ToString();

            DataTable DT_Summary = new DataTable();

            Initial_Data_Summary_Referesh();

            DT_Summary = (DataTable)ViewState["Summary"];

            DataRow dr_Sum;
            dr_Sum = DT_Summary.NewRow();

            DataTable DT_P = new DataTable();

            if (DT_Cate.Rows[0]["CatName"].ToString().ToUpper() == "STAFF")
            {

                SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                SSQL = SSQL + " And A.ExistingCode='" + txtExistingCode.SelectedValue + "'  ";
                SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + date1 + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Date2 + "',103) ";

                DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_P.Rows.Count > 0)
                {
                    dr_Sum["P"] = DT_P.Rows[0]["Present"].ToString();
                }
                else
                {
                    dr_Sum["P"] = "0.00";
                }

                SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                SSQL = SSQL + " And A.ExistingCode='" + txtExistingCode.SelectedValue + "' and A.Present<>1  ";
                SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + date1 + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Date2 + "',103) ";

                DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_P.Rows.Count > 0)
                {
                    dr_Sum["HD_RD"] = DT_P.Rows[0]["Present"].ToString();
                }
                else
                {
                    dr_Sum["HD_RD"] = "0.00";
                }
            }
            else
            {
                if (SessionLcode == "PRECOT - K" || SessionLcode == "PRECOT - M")
                {
                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName<>'STAFF' ";
                    SSQL = SSQL + " And A.ExistingCode='" + txtExistingCode.SelectedValue + "'  ";
                    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + date1 + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Date2 + "',103) ";

                    DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_P.Rows.Count > 0)
                    {
                        dr_Sum["P"] = DT_P.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        dr_Sum["P"] = "0.00";
                    }

                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName<>'STAFF' ";
                    SSQL = SSQL + " And A.ExistingCode='" + txtExistingCode.SelectedValue + "' and A.Present<>1  ";
                    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + date1 + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Date2 + "',103) ";

                    DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_P.Rows.Count > 0)
                    {
                        dr_Sum["HD_RD"] = DT_P.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        dr_Sum["HD_RD"] = "0.00";
                    }
                }
                else
                {
                    string FD_P = "0";
                    string HD_P = "0";

                    //Full Day Present   

                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + txtExistingCode.SelectedValue + "'";
                    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + date1 + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Date2 + "',103) ";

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
                    SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + txtExistingCode.SelectedValue + "'";
                    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + date1 + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Date2 + "',103)) as P ";

                    DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_P.Rows.Count > 0)
                    {
                        HD_P = DT_P.Rows[0]["Present"].ToString();
                    }


                    dr_Sum["P"] = (Convert.ToDecimal(FD_P) + Convert.ToDecimal(HD_P)).ToString();
                    dr_Sum["HD_RD"] = DT_P.Rows[0]["RD_Day"].ToString();
                }
            }

            //Total Weekly off Present Day

            DataTable DT_WP = new DataTable();

            if (DT_Cate.Rows[0]["CatName"].ToString().ToUpper() == "STAFF")
            {

                SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                SSQL = SSQL + " And A.ExistingCode='" + txtExistingCode.SelectedValue + "'";
                SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + date1 + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Date2 + "',103) ";

                DT_WP = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_WP.Rows.Count > 0)
                {
                    dr_Sum["WP"] = DT_WP.Rows[0]["Present"].ToString();
                }
                else
                {
                    dr_Sum["WP"] = "0.00";
                }
            }
            else
            {
                if (SessionLcode == "PRECOT - K" || SessionLcode == "PRECOT - M")
                {
                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName<>'STAFF' ";
                    SSQL = SSQL + " And A.ExistingCode='" + txtExistingCode.SelectedValue + "'";
                    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + date1 + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Date2 + "',103) ";

                    DT_WP = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_WP.Rows.Count > 0)
                    {
                        dr_Sum["WP"] = DT_WP.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        dr_Sum["WP"] = "0.00";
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
                    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + txtExistingCode.SelectedValue + "'";
                    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + date1 + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Date2 + "',103) ";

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
                    SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + txtExistingCode.SelectedValue + "'";
                    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + date1 + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Date2 + "',103)) as P ";

                    DT_WP = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_WP.Rows.Count > 0)
                    {
                        HD_WP = DT_WP.Rows[0]["Present"].ToString();
                    }


                    dr_Sum["WP"] = (Convert.ToDecimal(FD_WP) + Convert.ToDecimal(HD_WP)).ToString();
                }
            }

            //Total First Shift Days

            DataTable DT_FS = new DataTable();

            if (DT_Cate.Rows[0]["CatName"].ToString().ToUpper() == "STAFF")
            {
                SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                SSQL = SSQL + " And A.ExistingCode='" + txtExistingCode.SelectedValue + "' And A.Shift in ('GENERAL','SHIFT1','SHIFT4','No Shift') ";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + date1 + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Date2 + "',103) ";

                DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_FS.Rows.Count > 0)
                {
                    dr_Sum["FS"] = DT_FS.Rows[0]["Present"].ToString();
                }
                else
                {
                    dr_Sum["FS"] = "0.00";
                }
            }
            else
            {
                if (SessionLcode == "PRECOT - K" || SessionLcode == "PRECOT - M")
                {
                    SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName<>'STAFF' ";
                    SSQL = SSQL + " And A.ExistingCode='" + txtExistingCode.SelectedValue + "' And A.Shift in ('GENERAL','SHIFT1','SHIFT4','No Shift') ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + date1 + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Date2 + "',103) ";

                    DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_FS.Rows.Count > 0)
                    {
                        dr_Sum["FS"] = DT_FS.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        dr_Sum["FS"] = "0.00";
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
                    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + txtExistingCode.SelectedValue + "'";
                    SSQL = SSQL + " And A.Shift in('GENERAL','SHIFT1','SHIFT4','No Shift') ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + date1 + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Date2 + "',103) ";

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
                    SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + txtExistingCode.SelectedValue + "'";
                    SSQL = SSQL + " And A.Shift in('GENERAL','SHIFT1','SHIFT4','No Shift') ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + date1 + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Date2 + "',103)) as P ";

                    DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_FS.Rows.Count > 0)
                    {
                        HD_FS = DT_FS.Rows[0]["Present"].ToString();
                    }


                    dr_Sum["FS"] = (Convert.ToDecimal(FD_FS) + Convert.ToDecimal(HD_FS)).ToString();
                }
            }

            //Total Second Shift Days

            DataTable DT_SS = new DataTable();

            if (DT_Cate.Rows[0]["CatName"].ToString().ToUpper() == "STAFF")
            {
                SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                SSQL = SSQL + " And A.ExistingCode='" + txtExistingCode.SelectedValue + "' And A.Shift='SHIFT2' ";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + date1 + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Date2 + "',103) ";

                DT_SS = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_SS.Rows.Count > 0)
                {
                    dr_Sum["SS"] = DT_SS.Rows[0]["Present"].ToString();
                }
                else
                {
                    dr_Sum["SS"] = "0.00";
                }
            }
            else
            {
                if (SessionLcode == "PRECOT - K" || SessionLcode == "PRECOT - M")
                {
                    SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName<>'STAFF' ";
                    SSQL = SSQL + " And A.ExistingCode='" + txtExistingCode.SelectedValue + "' And A.Shift='SHIFT2' ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + date1 + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Date2 + "',103) ";

                    DT_SS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_SS.Rows.Count > 0)
                    {
                        dr_Sum["SS"] = DT_SS.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        dr_Sum["SS"] = "0.00";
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
                    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + txtExistingCode.SelectedValue + "' and A.Shift='SHIFT2' ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + date1 + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Date2 + "',103) ";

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
                    SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + txtExistingCode.SelectedValue + "' and A.Shift='SHIFT2' ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + date1 + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Date2 + "',103)) as P ";

                    DT_SS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_SS.Rows.Count > 0)
                    {
                        HD_SS = DT_SS.Rows[0]["Present"].ToString();
                    }

                    dr_Sum["SS"] = (Convert.ToDecimal(FD_SS) + Convert.ToDecimal(HD_SS)).ToString();
                }
            }


            //Total Third Shift Days

            DataTable DT_TS = new DataTable();

            if (DT_Cate.Rows[0]["CatName"].ToString().ToUpper() == "STAFF")
            {
                SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                SSQL = SSQL + " And A.ExistingCode='" + txtExistingCode.SelectedValue + "' And A.Shift in ('SHIFT3','SHIFT5') ";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + date1 + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Date2 + "',103) ";

                DT_TS = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_TS.Rows.Count > 0)
                {
                    dr_Sum["TS"] = DT_TS.Rows[0]["Present"].ToString();
                }
                else
                {
                    dr_Sum["TS"] = "0.00";
                }
            }
            else
            {
                if (SessionLcode == "PRECOT - K" || SessionLcode == "PRECOT - M")
                {
                    SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName<>'STAFF' ";
                    SSQL = SSQL + " And A.ExistingCode='" + txtExistingCode.SelectedValue + "' And A.Shift in ('SHIFT3','SHIFT5') ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + date1 + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Date2 + "',103) ";

                    DT_TS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_TS.Rows.Count > 0)
                    {
                        dr_Sum["TS"] = DT_TS.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        dr_Sum["TS"] = "0.00";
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
                    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + txtExistingCode.SelectedValue + "'";
                    SSQL = SSQL + " And A.Shift in('SHIFT3','SHIFT5') ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + date1 + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Date2 + "',103) ";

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
                    SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + txtExistingCode.SelectedValue + "'";
                    SSQL = SSQL + " And A.Shift in('SHIFT3','SHIFT5') ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + date1 + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Date2 + "',103)) as P ";

                    DT_TS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_TS.Rows.Count > 0)
                    {
                        HD_TS = DT_TS.Rows[0]["Present"].ToString();
                    }

                    dr_Sum["TS"] = (Convert.ToDecimal(FD_TS) + Convert.ToDecimal(HD_TS)).ToString();
                }
            }


            //Total OnDuty----------------------------------------------------------------------------------------------------------

            DataTable DT_OD = new DataTable();

            string FD_OD = "0";
            string HD_OD = "0";

            SSQL = " Select isnull(Sum(Cast(Days as Decimal(18,2))),'0.00')[OD_Days] from OnDuty_Mst A ";
            SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.TokenNo and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
            SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3'  ";
            SSQL = SSQL + " And A.TokenNo='" + txtExistingCode.SelectedValue + "' And (WorkType='OnDuty' or WorkType='ON Duty') and Days<>'0' ";
            SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + date1 + "',103) ";
            SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + Date2 + "',103) ";
            SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + date1 + "',103) ";
            SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + Date2 + "',103) ";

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
            SSQL = SSQL + " And A.TokenNo='" + txtExistingCode.SelectedValue + "' And (WorkType='OnDuty' or WorkType='ON Duty') and Days='0' ";
            SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + date1 + "',103) ";
            SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + Date2 + "',103) ";
            SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + date1 + "',103) ";
            SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + Date2 + "',103) ) as p";

            DT_OD = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT_OD.Rows.Count > 0)
            {
                HD_OD = DT_OD.Rows[0]["Present"].ToString();
            }

            dr_Sum["OD"] = (Convert.ToDecimal(FD_OD) + Convert.ToDecimal(HD_OD)).ToString();

            //----------------------------------------------------------------------------------------------------------


            //All Leave Types

            DataTable DT_LV = new DataTable();

            dr_Sum["CO"] = "0.00";
            dr_Sum["CL"] = "0.00";
            dr_Sum["EL"] = "0.00";
            dr_Sum["ESL"] = "0.00";
            dr_Sum["LOP"] = "0.00";
            dr_Sum["PL"] = "0.00";
            dr_Sum["LTA"] = "0.00";
            dr_Sum["ALW"] = "0.00";
            dr_Sum["NW"] = "0.00";
            dr_Sum["SL"] = "0.00";
            dr_Sum["LOD"] = "0.00";
            dr_Sum["SU"] = "0.00";


            SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst A ";
            SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
            SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And A.LeaveStatus='3' ";
            SSQL = SSQL + " And A.EmpNo='" + txtExistingCode.SelectedValue + "' ";
            SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.FromDate,103)))<>UPPER(B.WeekOff) ";
            SSQL = SSQL + " And CONVERT(datetime,A.From_Date_Dt,105) >= CONVERT(datetime,'" + date1 + "',103) ";
            SSQL = SSQL + " And CONVERT(datetime,A.From_Date_Dt,105) <= CONVERT(datetime,'" + Date2 + "',103) ";
            SSQL = SSQL + " And CONVERT(datetime,A.To_Date_Dt,105) >= CONVERT(datetime,'" + date1 + "',103) ";
            SSQL = SSQL + " And CONVERT(datetime,A.To_Date_Dt,105) <= CONVERT(datetime,'" + Date2 + "',103) ";
            SSQL = SSQL + " Group by LOP ";

            DT_LV = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT_LV.Rows.Count > 0)
            {
                for (int l = 0; l < DT_LV.Rows.Count; l++)
                {
                    if (DT_LV.Rows[l]["LOP"].ToString() == "CO")
                    {
                        dr_Sum["CO"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                    }
                    else if (DT_LV.Rows[l]["LOP"].ToString() == "CL")
                    {
                        dr_Sum["CL"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                    }
                    else if (DT_LV.Rows[l]["LOP"].ToString() == "EL")
                    {
                        dr_Sum["EL"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                    }
                    else if (DT_LV.Rows[l]["LOP"].ToString() == "ESL")
                    {
                        dr_Sum["ESL"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                    }
                    else if (DT_LV.Rows[l]["LOP"].ToString() == "LOP")
                    {
                        dr_Sum["LOP"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                    }
                    else if (DT_LV.Rows[l]["LOP"].ToString() == "PL")
                    {
                        dr_Sum["PL"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                    }
                    else if (DT_LV.Rows[l]["LOP"].ToString() == "LTA")
                    {
                        dr_Sum["LTA"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                    }
                    else if (DT_LV.Rows[l]["LOP"].ToString() == "ALW")
                    {
                        dr_Sum["ALW"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                    }
                    else if (DT_LV.Rows[l]["LOP"].ToString() == "NW")
                    {
                        dr_Sum["NW"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                    }
                    else if (DT_LV.Rows[l]["LOP"].ToString() == "SL")
                    {
                        dr_Sum["SL"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                    }
                    else if (DT_LV.Rows[l]["LOP"].ToString() == "LOD")
                    {
                        dr_Sum["LOD"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                    }
                    else if (DT_LV.Rows[l]["LOP"].ToString() == "SU")
                    {
                        dr_Sum["SU"] = DT_LV.Rows[l]["LeaveDays"].ToString();
                    }
                }
            }


            //Total Absent-----------------------------------------------------

            DataTable DT_Q_DOJ = new DataTable();

            SSQL = "Select * from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And EmpNo='" + txtExistingCode.SelectedValue + "'";
            SSQL = SSQL + " And DATENAME(MM,DOJ)='" + ddlMonth.SelectedItem.Text + "' And YEAR(DOJ)='" + ddlYear.SelectedItem.Text + "'";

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
            string Total_Present_Days = dr_Sum["P"].ToString();
            Final_Total_Days = daysAdded_A.ToString();

            SSQL = " Select Sum(isnull(P.OD_Days,0)) as OD_Days,Sum(isnull(P.WeekOff,0)) as [WeekOff],Sum(isnull(P.LeaveDays,0)) as [LeaveDays] From (";

            SSQL = SSQL + " Select isnull(Sum(Cast(Days as Decimal(18,2))),'0.00')[OD_Days],0[WeekOff],0[LeaveDays] from OnDuty_Mst A ";
            SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.TokenNo and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
            SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3'  ";
            SSQL = SSQL + " And A.TokenNo='" + txtExistingCode.SelectedValue + "' And (WorkType='OnDuty' or WorkType='ON Duty') and Days<>'0' ";
            SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + date1 + "',103) ";
            SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + Date2 + "',103) ";
            SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + date1 + "',103) ";
            SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + Date2 + "',103) ";


            SSQL = SSQL + " UNION ALL";

            SSQL = SSQL + " Select 0 [OD_Days],isnull(Count(*),0)[WeekOff],0[LeaveDays] from LogTime_Days A ";
            SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode";
            SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
            SSQL = SSQL + " And A.ExistingCode='" + txtExistingCode.SelectedValue + "' ";
            SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + date1 + "',103) ";
            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Date2 + "',103)";


            SSQL = SSQL + " UNION ALL ";

            SSQL = SSQL + " Select 0 [OD_Days],0[WeekOff],Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
            SSQL = SSQL + " Where CompCode='" + SessionCcode + "' and  Loccode='" + SessionLcode + "' ";
            SSQL = SSQL + " And LeaveStatus='3' and ExistingCode='" + txtExistingCode.SelectedValue + "' ";
            SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + date1 + "',103) ";
            SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + Date2 + "',103)  ";
            SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + date1 + "',103) ";
            SSQL = SSQL + " And LeaveType <> 'Weekly Off'";
            SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + Date2 + "',103)";


            if (Holiday_Eligible == "True")
            {
                SSQL = SSQL + " UNION ALL ";

                SSQL = SSQL + " Select 0 [OD_Days],0[WeekOff],Isnull(Count(*),'0')[LeaveDays] from NFH_Mst A ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + date1 + "',103)";
                SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) <= CONVERT(datetime,'" + Date2 + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + DOJ + "',103)";
            }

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
            dr_Sum["A"] = Final_Absent_Days;


            //-----------------------------------------------------------------


            //Total Holiday(NFH)


            DataTable DT_NFH = new DataTable();

            if (Holiday_Eligible == "True")
            {

                SSQL = " Select Isnull(Count(*),'0')[NFH] from NFH_Mst A ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + date1 + "',103)";
                SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) <= CONVERT(datetime,'" + Date2 + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + DOJ + "',103) ";

                DT_NFH = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_NFH.Rows.Count > 0)
                {
                    dr_Sum["H"] = DT_NFH.Rows[0]["NFH"].ToString();
                }
                else
                {
                    dr_Sum["H"] = "0.00";
                }
            }
            else
            {
                dr_Sum["H"] = "0.00";
            }

            //Total Weekly Off

            DataTable DT_WO = new DataTable();

            SSQL = " Select isnull(Count(*),0)[WeekOff] from LogTime_Days A ";
            SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode";
            SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
            SSQL = SSQL + " And A.ExistingCode='" + txtExistingCode.SelectedValue + "' ";
            SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + date1 + "',103) ";
            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Date2 + "',103)";
            SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + DOJ + "',103) ";

            DT_WO = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT_WO.Rows.Count > 0)
            {
                dr_Sum["WO"] = DT_WO.Rows[0]["WeekOff"].ToString();
            }
            else
            {
                dr_Sum["WO"] = "0.00";
            }

            //Total Permission

            DataTable DT_PM = new DataTable();

            SSQL = " Select Isnull(Sum(Permin),'0.00')[Permission] from MstPermission ";
            SSQL = SSQL + " Where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "'  And Status='3' ";
            SSQL = SSQL + " And EmpNo='" + txtExistingCode.SelectedValue + "'";
            SSQL = SSQL + " And CONVERT(datetime,FDate,105) >= CONVERT(datetime,'" + date1 + "',103) ";
            SSQL = SSQL + " And CONVERT(datetime,TDate,105) <= CONVERT(datetime,'" + Date2 + "',103) ";
            SSQL = SSQL + " And CONVERT(datetime,FDate,105) >= CONVERT(datetime,'" + date1 + "',103) ";
            SSQL = SSQL + " And CONVERT(datetime,TDate,105) <= CONVERT(datetime,'" + Date2 + "',103) ";

            DT_PM = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT_PM.Rows.Count > 0)
            {
                dr_Sum["PM"] = DT_PM.Rows[0]["Permission"].ToString();
            }
            else
            {
                dr_Sum["PM"] = "0.00";
            }


            //Total Holiday Present

            if (Holiday_Eligible == "True")
            {
                DataTable DT_HP = new DataTable();

                SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A  ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                SSQL = SSQL + " Inner join NFH_Mst C on C.CompCode=A.CompCode And C.LocCode=A.LocCode ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + txtExistingCode.SelectedValue + "'";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) = CONVERT(datetime,C.NFHDate,103) ";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + date1 + "',103) ";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + Date2 + "',103) ";

                DT_HP = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_HP.Rows.Count > 0)
                {
                    dr_Sum["HP"] = DT_HP.Rows[0]["Present"].ToString();
                }
                else
                {
                    dr_Sum["HP"] = "0.00";
                }
            }
            else
            {
                dr_Sum["HP"] = "0.00";
            }

            //Total Work on Holdiay

            DataTable DT_WOH = new DataTable();

            SSQL = " Select isnull(Sum(Cast(Days as Decimal(18,2))),'0.00')[WOH] From OnDuty_Mst A ";
            SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3' ";
            SSQL = SSQL + " And A.TokenNo='" + txtExistingCode.SelectedValue + "' And WorkType='Work On Holiday' ";
            SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + date1 + "',103) ";
            SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + Date2 + "',103) ";
            SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + date1 + "',103)";
            SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + Date2 + "',103) ";

            DT_WOH = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT_WOH.Rows.Count > 0)
            {
                dr_Sum["WOH"] = DT_WOH.Rows[0]["WOH"].ToString();
            }
            else
            {
                dr_Sum["WOH"] = "0.00";
            }


            //Total OT Hour

            DataTable DT_OT = new DataTable();

            SSQL = " Select Isnull(Sum(Cast(OTHrs as decimal(18,2))),'0.00')[OT_Hr] from OTHours where CCode='" + SessionCcode + "'  ";
            SSQL = SSQL + " And LCode='" + SessionLcode + "' And Status='3' And TokenNo='" + txtExistingCode.SelectedValue + "' ";
            SSQL = SSQL + " And CONVERT(datetime,TranDate,105) >= CONVERT(datetime,'" + date1 + "',103) ";
            SSQL = SSQL + " And CONVERT(datetime,TranDate,105) <= CONVERT(datetime,'" + Date2 + "',103) ";

            DT_OT = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT_OT.Rows.Count > 0)
            {
                dr_Sum["OTH"] = DT_OT.Rows[0]["OT_Hr"].ToString();
            }
            else
            {
                dr_Sum["OTH"] = "0.00";
            }

            //Total Extra Hour

            DataTable DT_EW = new DataTable();

            SSQL = " Select isnull(Sum(Cast(Total_hrs as Decimal(18,2))),'0.00')[WH] From OnDuty_Mst A ";
            SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3' ";
            SSQL = SSQL + " And A.TokenNo='" + txtExistingCode.SelectedValue + "' And WorkType='Extra Hours' ";
            SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + date1 + "',103) ";
            SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + Date2 + "',103) ";
            SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + date1 + "',103)";
            SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + Date2 + "',103) ";

            DT_EW = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT_EW.Rows.Count > 0)
            {
                dr_Sum["WH"] = DT_EW.Rows[0]["WH"].ToString();
            }
            else
            {
                dr_Sum["WH"] = "0.00";
            }

            DT_Summary.Rows.Add(dr_Sum);

            RptSummary.DataSource = DT_Summary;
            RptSummary.DataBind();
            ViewState["Summary"] = RptSummary.DataSource;

        }

        catch (Exception ex)
        {

        }
    }


    protected void rptDays_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        try
        {
            decimal Month_Total_days = 0;
            string Temp_Years = ddlYear.SelectedValue;
            string[] Date_Split = hfLockFromDate.Value.ToString().Split('/');
            string Month_No_get = Date_Split[1].ToString();
            string query = "";
            DataTable DT_Status = new DataTable();


            if ((ddlMonth.SelectedItem.Text == "January") || (ddlMonth.SelectedItem.Text == "March") || (ddlMonth.SelectedItem.Text == "May") || (ddlMonth.SelectedItem.Text == "July") || (ddlMonth.SelectedItem.Text == "August") || (ddlMonth.SelectedItem.Text == "October") || (ddlMonth.SelectedItem.Text == "December"))
            {
                Month_Total_days = 31;
            }
            else if ((ddlMonth.SelectedItem.Text == "April") || (ddlMonth.SelectedItem.Text == "June") || (ddlMonth.SelectedItem.Text == "September") || (ddlMonth.SelectedItem.Text == "November"))
            {
                Month_Total_days = 30;
            }
            else if (ddlMonth.SelectedItem.Text == "February")
            {
                int yrs = (Convert.ToInt32(Temp_Years));
                if ((yrs % 4) == 0)
                {
                    Month_Total_days = 29;
                }
                else
                {
                    Month_Total_days = 28;
                }
            }

            if (e.Item.ItemType == ListItemType.Header)
            {
                HtmlTableCell th29 = (HtmlTableCell)e.Item.FindControl("th29");
                HtmlTableCell th30 = (HtmlTableCell)e.Item.FindControl("th30");
                HtmlTableCell th31 = (HtmlTableCell)e.Item.FindControl("th31");
                if (Month_Total_days == 31)
                {
                    th29.Visible = true;
                    th30.Visible = true;
                    th31.Visible = true;
                }
                else if (Month_Total_days == 30)
                {
                    th29.Visible = true;
                    th30.Visible = true;
                    th31.Visible = false;
                }
                else if (Month_Total_days == 29)
                {
                    th29.Visible = true;
                    th30.Visible = false;
                    th31.Visible = false;
                }
            }

            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {

                HtmlTableCell td29 = (HtmlTableCell)e.Item.FindControl("td29");
                HtmlTableCell td30 = (HtmlTableCell)e.Item.FindControl("td30");
                HtmlTableCell td31 = (HtmlTableCell)e.Item.FindControl("td31");
                if (Month_Total_days == 31)
                {
                    td29.Visible = true;
                    td30.Visible = true;
                    td31.Visible = true;
                }
                else if (Month_Total_days == 30)
                {
                    td29.Visible = true;
                    td30.Visible = true;
                    td31.Visible = false;
                }
                else if (Month_Total_days == 29)
                {
                    td29.Visible = true;
                    td30.Visible = false;
                    td31.Visible = false;
                }
            }

            //if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
            //{
            //    //RepeaterItem Item = e.Item;
            //    HtmlTableCell Shift = (HtmlTableCell)e.Item.FindControl("Shift");

            //    Shift.Attributes.Add("style", "background-color:Yellow;border-color: black;font-weight:bold;");

            //    for (int i = 1; i <= Month_Total_days; i++)
            //    {
            //        string Pass_ID = "td" + i.ToString();
            //        var table_ID = (HtmlTableCell)e.Item.FindControl(Pass_ID);
            //        string Date_Pass = "";
            //        if (Convert.ToDecimal(i) < 10)
            //        {
            //            Date_Pass = "0" + i.ToString() + "/" + Month_No_get + "/" + ddlYear.SelectedValue;
            //        }
            //        else
            //        {
            //            Date_Pass = i.ToString() + "/" + Month_No_get + "/" + ddlYear.SelectedValue;
            //        }
            //        //Day One background-color set start
            //        query = "Select * from logtime_days where ExistingCode='" + txtExistingCode.SelectedValue + "' And Attn_Date_Str='" + Date_Pass + "'";
            //        query = query + " And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
            //        DT_Status = objdata.RptEmployeeMultipleDetails(query);
            //        if (DT_Status.Rows.Count != 0)
            //        {
            //            if (DT_Status.Rows[0]["Attn_Status"].ToString().ToUpper() == "H".ToString().ToUpper()) { table_ID.Attributes.Add("style", "background-color:#90EE90;border-color: black;text-align: center;"); }
            //            if (DT_Status.Rows[0]["Attn_Status"].ToString().ToUpper() == "WO".ToString().ToUpper()) { table_ID.Attributes.Add("style", "background-color:#9bedff;border-color: black;text-align: center;"); }
            //            if (DT_Status.Rows[0]["EntryStatus"].ToString().ToUpper() == "Manual".ToString().ToUpper())
            //            {
            //                if (DT_Status.Rows[0]["Attn_Status"].ToString().ToUpper() == "P".ToString().ToUpper())
            //                {
            //                    if (DT_Status.Rows[0]["ShiftOffStatus"].ToString().ToUpper() == "3")
            //                    {
            //                        if (Shift.InnerText.ToString().ToUpper() == "1 Half".ToString().ToUpper() || Shift.InnerText.ToString().ToUpper() == "Time I".ToString().ToUpper()
            //                            || Shift.InnerText.ToString().ToUpper() == "2 Half".ToString().ToUpper() || Shift.InnerText.ToString().ToUpper() == "Time II".ToString().ToUpper())
            //                        {
            //                            table_ID.Attributes.Add("style", "background-color:#FBCEB1;border-color: black;text-align: center;");
            //                        }
            //                    }
            //                    if (DT_Status.Rows[0]["ShiftOffStatus"].ToString().ToUpper() == "1")
            //                    {
            //                        if (Shift.InnerText.ToString().ToUpper() == "1 Half".ToString().ToUpper() || Shift.InnerText.ToString().ToUpper() == "Time I".ToString().ToUpper())
            //                        {
            //                            table_ID.Attributes.Add("style", "background-color:#FBCEB1;border-color: black;text-align: center;");
            //                        }
            //                    }
            //                    if (DT_Status.Rows[0]["ShiftOffStatus"].ToString().ToUpper() == "2")
            //                    {
            //                        if (Shift.InnerText.ToString().ToUpper() == "1 Half".ToString().ToUpper() || Shift.InnerText.ToString().ToUpper() == "Time I".ToString().ToUpper()
            //                            || Shift.InnerText.ToString().ToUpper() == "2 Half".ToString().ToUpper() || Shift.InnerText.ToString().ToUpper() == "Time II".ToString().ToUpper())
            //                        {
            //                            table_ID.Attributes.Add("style", "background-color:#FBCEB1;border-color: black;text-align: center;");
            //                        }
            //                    }
            //                }

            //                if (DT_Status.Rows[0]["Attn_Status"].ToString().ToUpper() != "P".ToString().ToUpper())
            //                {
            //                    if (DT_Status.Rows[0]["ShiftOffStatus"].ToString().ToUpper() == "3")
            //                    {
            //                        if (Shift.InnerText.ToString().ToUpper() == "1 Half".ToString().ToUpper() || Shift.InnerText.ToString().ToUpper() == "2 Half".ToString().ToUpper())
            //                        {
            //                            table_ID.Attributes.Add("style", "background-color:#FBCEB1;border-color: black;text-align: center;");
            //                        }
            //                    }
            //                    if (DT_Status.Rows[0]["ShiftOffStatus"].ToString().ToUpper() == "1")
            //                    {
            //                        if (Shift.InnerText.ToString().ToUpper() == "1 Half".ToString().ToUpper())
            //                        {
            //                            table_ID.Attributes.Add("style", "background-color:#FBCEB1;border-color: black;text-align: center;");
            //                        }
            //                    }
            //                    if (DT_Status.Rows[0]["ShiftOffStatus"].ToString().ToUpper() == "2")
            //                    {
            //                        if (Shift.InnerText.ToString().ToUpper() == "2 Half".ToString().ToUpper())
            //                        {
            //                            table_ID.Attributes.Add("style", "background-color:#FBCEB1;border-color: black;text-align: center;");
            //                        }
            //                    }
            //                }

            //            }
            //        }
            //        else
            //        {
            //            string Attn_Date_Day = Convert.ToDateTime(Date_Pass.ToString()).DayOfWeek.ToString();
            //            if (hfWeekoff.Value.ToString().ToUpper() == (Attn_Date_Day).ToUpper()) { table_ID.InnerText = "WO"; table_ID.Attributes.Add("style", "background-color:#9bedff;border-color: black;font:Bold;text-align: center;"); }
            //        }
            //    }
            //}
        }
        catch (Exception ex)
        {

        }
    }

    protected void lb1_OnCommand(object sender, CommandEventArgs e)
    {
        try
        {
            //string Month_Last = "";

            //switch (ddlMonth.SelectedItem.Text)
            //{
            //    case "January":
            //        Month_Last = "01";
            //        break;
            //    case "February":
            //        Month_Last = "02";
            //        break;
            //    case "March":
            //        Month_Last = "03";
            //        break;
            //    case "April":
            //        Month_Last = "04";
            //        break;
            //    case "May":
            //        Month_Last = "05";
            //        break;
            //    case "June":
            //        Month_Last = "06";
            //        break;
            //    case "July":
            //        Month_Last = "07";
            //        break;
            //    case "August":
            //        Month_Last = "08";
            //        break;
            //    case "September":
            //        Month_Last = "09";
            //        break;
            //    case "October":
            //        Month_Last = "10";
            //        break;
            //    case "November":
            //        Month_Last = "11";
            //        break;
            //    case "December":
            //        Month_Last = "12";
            //        break;
            //    default:
            //        break;
            //}
            //string date = e.CommandArgument.ToString() + "/" + Month_Last + "/" + ddlYear.SelectedValue;
            //txtShiftDate.Text = date;

            //if (e.CommandName.ToString() == "1 Half" || e.CommandName.ToString() == "Time I")
            //{
            //    rbshift.SelectedValue = "1";
            //}
            //else if (e.CommandName.ToString() == "2 Half" || e.CommandName.ToString() == "Time II")
            //{
            //    rbshift.SelectedValue = "2";
            //}
            //else
            //{
            //    rbshift.SelectedValue = "3";
            //}
        }
        catch (Exception ex)
        {

        }
    }


    private void Load_Data_LeaveType()
    {
        try
        {
            string SSQL = "";
            DataTable DT = new DataTable();

            ddlLeaveType.Items.Clear();

            if (chkMultiDateSelect.Checked == true)
            {
                SSQL = "Select LeaveType from Hr_LeaveType where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
                SSQL += " And ShortName Not in ('FS','SS','TS','WP','WO') and MultiDateOpt='1'";//,'OTH'
            }
            else
            {
                SSQL = "Select LeaveType from Hr_LeaveType where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
                SSQL += " And ShortName Not in ('FS','SS','TS','WP','WO') and  visible='1'";//,'OTH'
            }

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            ddlLeaveType.DataSource = DT;

            DataRow dr = DT.NewRow();

            dr["LeaveType"] = "-Select-";
            dr["LeaveType"] = "-Select-";

            DT.Rows.InsertAt(dr, 0);

            ddlLeaveType.DataTextField = "LeaveType";
            ddlLeaveType.DataValueField = "LeaveType";
            ddlLeaveType.DataBind();

        }
        catch (Exception ex)
        {

        }
    }

    private void Load_Data_FromTime()
    {
        //string query = "";
        //DataTable dtdsupp = new DataTable();

        //ddlFromTime.Items.Clear();

        //query = "Select * from Permission_Time_Load";
        //dtdsupp = objdata.RptEmployeeMultipleDetails(query);

        //ddlFromTime.DataSource = dtdsupp;

        ////txtODFTime.DataSource = dtdsupp;
        //DataRow dr = dtdsupp.NewRow();
        //dr["Perm_Time"] = "0";
        //dr["Perm_Time"] = "-Select-";
        //dtdsupp.Rows.InsertAt(dr, 0);

        //ddlFromTime.DataValueField = "Perm_Time";
        //ddlFromTime.DataTextField = "Perm_Time";
        //ddlFromTime.DataBind();

        //txtODFTime.DataValueField = "Perm_Time";
        //txtODFTime.DataTextField = "Perm_Time";
        //txtODFTime.DataBind();

    }

    protected void txtODTo_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            //if (txtODFTime.Text.ToString() != "-Select-" && txtODTTime.Text.ToString() != "-Select-")
            //{

            //    TimeSpan ts1 = TimeSpan.Parse(txtODFTime.Text);
            //    TimeSpan ts2 = TimeSpan.Parse(txtODTTime.Text);
            //TimeSpan ts = ts2.Subtract(ts1);
            //string InTimeDiff = ts.Hours.ToString("00") + ":" + ts.Minutes.ToString("00");
            //string[] Hrs_Spilit1 = InTimeDiff.Split(':');
            //string Hrs_Str1 = Hrs_Spilit1[0].ToString();
            //string Minutes_Str1 = Hrs_Spilit1[1].ToString();
            //string Minus_Add1 = "0";
            //string Final_Hours1 = "0";
            //if (Convert.ToDouble(Minutes_Str1) >= 11 && Convert.ToDouble(Minutes_Str1) <= 20)
            //{
            //    Minus_Add1 = "0.25";
            //}

            //if (Convert.ToDouble(Minutes_Str1) >= 21 && Convert.ToDouble(Minutes_Str1) <= 40)
            //{
            //    Minus_Add1 = "0.50";
            //}
            //if (Convert.ToDouble(Minutes_Str1) >= 41 && Convert.ToDouble(Minutes_Str1) <= 59)
            //{
            //    Minus_Add1 = "1";
            //}
            //Final_Hours1 = (Convert.ToDecimal(Hrs_Str1) + Convert.ToDecimal(Minus_Add1)).ToString();
            //if (Convert.ToDouble(Final_Hours1) <= 10)
            //{
            //    txttolhrs.Text = Final_Hours1;
            //}
            //else
            //{
            //    txttolhrs.Text = "0";
            //}
            //}
            //else
            //{
            //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('On Duty Not Allowed For More than Time Limit')", true);
            //    txtODTTime.SelectedIndex = 0;
            //    txttolhrs.Text = "0";
            //}
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('Invalid Input')", true);
            //txttolhrs.Text = "0";
        }
    }

    private void Load_Data_ToTime()
    {
        try
        {
            //string SSQL = "";
            //DataTable dtdsupp = new DataTable();
            //ddlToTime.Items.Clear();

            //if (txtFromTime.Text == "-Select-")
            //{
            //    SSQL = "Select Perm_Time from Permission_Time_Load";
            //}
            //else
            //{
            //    SSQL = " Select Left(convert(nvarchar,CONVERT(time,Perm_Time),108),5)[Perm_Time] from Permission_Time_Load ";
            //    SSQL = SSQL + " Where CONVERT(time,Perm_Time) > CONVERT(time,'" + txtFromTime.Text + "') ";

            //}

            //dtdsupp = objdata.RptEmployeeMultipleDetails(SSQL);

            //ddlToTime.DataSource = dtdsupp;

            //DataRow dr = dtdsupp.NewRow();

            //dr["Perm_Time"] = "-Select-";
            //dtdsupp.Rows.InsertAt(dr, 0);
            //ddlToTime.DataTextField = "Perm_Time";
            //ddlToTime.DataValueField = "Perm_Time";
            //ddlToTime.DataBind();
        }
        catch (Exception ex)
        {

        }
    }
    protected void ddlFromTime_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            Load_Data_ToTime();
        }
        catch (Exception ex)
        {

        }
    }


    protected void ddlLeaveType_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            lblLeaveBal.Text = "0.0";
            lblAvailBal.Text = "0.0";

            if (ddlShift.SelectedItem.Text == "Both")
            {
                lblLeaveApply.Text = "1.0";
            }
            else
            {
                lblLeaveApply.Text = "0.5";
            }

            if (ddlLeaveType.SelectedValue != "-Select-")
            {
                if (ddlLeaveType.SelectedItem.Text == "Present" || ddlLeaveType.SelectedItem.Text == "Weekly off Present Day")
                {
                    chkMultiDateSelect.Checked = false;
                    txtToDate.Text = txtShiftDate.Text;
                    txtToDate.Enabled = false;
                    ddlShiftType.Enabled = true;
                    RdbShiftWise.Enabled = true;

                    txtFromTime.Enabled = true;
                    txtToTime.Enabled = true;
                    txtOTHour.Visible = false;

                }
                else if (ddlLeaveType.SelectedItem.Text == "Permission")
                {

                }
                else if (ddlLeaveType.SelectedItem.Text == "OT Hour")
                {
                    DataTable DT_OT_Eligible = new DataTable();

                    SSQL = "Select OTEligible from Employee_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and ";
                    SSQL = SSQL + " ExistingCode ='" + txtExistingCode.SelectedValue + "' and IsActive='Yes'";

                    DT_OT_Eligible = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_OT_Eligible.Rows.Count > 0)
                    {
                        if (DT_OT_Eligible.Rows[0]["OTEligible"].ToString() == "No")
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('OT Not Eligible in This Employee....');", true);
                            ddlLeaveType.SelectedIndex = 0;
                        }
                        else
                        {
                            txtFromTime.Enabled = false;
                            txtToTime.Enabled = false;
                            txtOTHour.Visible = true;
                        }
                    }
                }
                else if (ddlLeaveType.SelectedItem.Text == "OnDuty" || ddlLeaveType.SelectedItem.Text == "Work Hours" || ddlLeaveType.SelectedItem.Text == "Work From Home" || ddlLeaveType.SelectedItem.Text == "Work On Holiday")
                {
                }

                else if (ddlLeaveType.SelectedItem.Text == "Holiday Present")
                {
                    DataTable DT_NFH = new DataTable();

                    SSQL = "Select * from NFH_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and ";
                    SSQL = SSQL + " Convert(Date,NFHDate,105)=Convert(Date,'" + txtShiftDate.Text + "',105)";

                    DT_NFH = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_NFH.Rows.Count == 0)
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('This Leave Not Applicable');", true);
                        ddlLeaveType.SelectedIndex = 0;
                    }
                }

                else
                {

                    DataTable DT_FixLeave = new DataTable();

                    DT_FixLeave = objdata.RptEmployeeMultipleDetails("Select * from HR_Leavetype where LocCode='" + SessionLcode + "' and CompCode='" + SessionCcode + "' and LeaveType='" + ddlLeaveType.SelectedValue + "'");

                    if (DT_FixLeave.Rows[0]["ManualAttn"].ToString() == "1" || DT_FixLeave.Rows[0]["ManualAttn"].ToString() == "True")
                    {
                        if (ddlLeaveType.SelectedItem.Text == "Casual Leave")
                        {
                            SSQL = "Select isnull((Sum(Add_Days)-Sum(Minus_Days)) ,0) as OP_D From CL_Credit_Ledger_Det";
                            SSQL = SSQL + " where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and EL_Year='" + ddlYear.SelectedValue + "' ";
                            SSQL = SSQL + " and EmpNo='" + txtExistingCode.SelectedValue + "'";
                        }
                        else if (ddlLeaveType.SelectedItem.Text == "Compensatory Off")
                        {
                            SSQL = "Select isnull((Sum(Add_Days)-Sum(Minus_Days)) ,0) as OP_D From CF_Credit_Ledger_Det";
                            SSQL = SSQL + " where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and EL_Year='" + ddlYear.SelectedValue + "' ";
                            SSQL = SSQL + " and EmpNo='" + txtExistingCode.SelectedValue + "'";
                            SSQL = SSQL + " And Convert(Datetime,Trans_Date,103) <= convert(Datetime,'" + txtShiftDate.Text + "',103)";
                        }
                        else
                        {
                            SSQL = "Select isnull((Sum(Add_Days)-Sum(Minus_Days)) ,0) as OP_D From EL_Credit_Ledger_Det";
                            SSQL = SSQL + " where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and EL_Year='" + ddlYear.SelectedValue + "' ";
                            SSQL = SSQL + " and EmpNo='" + txtExistingCode.SelectedValue + "' and LeaveType='" + ddlLeaveType.SelectedValue + "'";
                        }

                        DataTable dt_Check = new DataTable();
                        dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);

                        lblAvailBal.Text = dt_Check.Rows[0]["OP_D"].ToString();

                        lblLeaveBal.Text = (Convert.ToDecimal(lblAvailBal.Text) - Convert.ToDecimal(lblLeaveApply.Text)).ToString();


                    }
                    else
                    {

                    }
                }
            }
            else
            {
                //pnlPresent.Visible = false;
                //pnlFixedLeave.Visible = false;
                //pnlPremission.Visible = false;
                //pnlOnduty.Visible = false;
                //Clear_All_Field();
            }


        }
        catch (Exception ex)
        {

        }
    }

    protected void ddlShiftType_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            Load_Data_FromTime();
            Load_Data_ToTime();

            DataTable DT = new DataTable();

            if (ddlShift.SelectedItem.Text == "Both")
            {
                SSQL = " Select StartTime,EndTime,StartOUT_Days,StartIN_Days from Shift_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " and ShiftDesc='" + ddlShiftType.SelectedItem.Text + "'";

                DT = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT.Rows.Count > 0)
                {
                    //if (RdbShiftWise.SelectedValue == "1")
                    //{



                    txtFromTime.Text = DT.Rows[0]["StartTime"].ToString();
                    txtToTime.Text = DT.Rows[0]["EndTime"].ToString();

                    txtToTime_TextChanged(sender, e);
                    //}
                    //else
                    //{
                    //    txtFromTime.Text = "";
                    //    txtToTime.Text = "";
                    //}
                }
            }
            else
            {
                txtFromTime.Text = "";
                txtToTime.Text = "";

                SSQL = " Select StartTime,EndTime,StartOUT_Days from Shift_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " and ShiftDesc='" + ddlShiftType.SelectedItem.Text + "'";

                DT = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT.Rows.Count > 0)
                {
                    //if (RdbShiftWise.SelectedValue == "1")
                    //{
                    if (ddlShift.SelectedItem.Text == "First Half")
                    {
                        txtFromTime.Text = DT.Rows[0]["StartTime"].ToString();
                    }
                    else
                    {
                        DataTable DT_Sec_Half_Start = new DataTable();

                        if (ddlShiftType.SelectedItem.Text == "SHIFT3")
                        {
                            SSQL = " Select Left(CONVERT(time,dateadd(HOUR,3,StartTime)),5)[StartTime] from Shift_Mst where CompCode='" + SessionCcode + "' ";
                            SSQL = SSQL + " and LocCode='" + SessionLcode + "' and ShiftDesc='" + ddlShiftType.SelectedItem.Text + "'";
                        }
                        else
                        {

                            SSQL = " Select Left(CONVERT(time,dateadd(HOUR,4,StartTime)),5)[StartTime] from Shift_Mst where CompCode='" + SessionCcode + "' ";
                            SSQL = SSQL + " and LocCode='" + SessionLcode + "' and ShiftDesc='" + ddlShiftType.SelectedItem.Text + "'";
                        }

                        DT_Sec_Half_Start = objdata.RptEmployeeMultipleDetails(SSQL);

                        txtFromTime.Text = DT_Sec_Half_Start.Rows[0]["StartTime"].ToString();
                    }


                    if (SessionLcode == "PRECOT - H")
                    {
                        SSQL = " Select Left(convert(nvarchar,CONVERT(time,Perm_Time),108),5)[Perm_Time] from Permission_Time_Load ";
                        SSQL = SSQL + " Where CONVERT(time, Perm_Time) > CONVERT(time,dateadd(HOUR,3,'" + txtFromTime.Text + "')) and";
                        SSQL = SSQL + " CONVERT(time,Perm_Time) <= CONVERT(time,dateadd(HOUR,4,'" + txtFromTime.Text + "'))";
                    }
                    else
                    {
                        SSQL = " Select Left(convert(nvarchar,CONVERT(time,Perm_Time),108),5)[Perm_Time] from Permission_Time_Load ";
                        SSQL = SSQL + " Where CONVERT(time, Perm_Time) > CONVERT(time,dateadd(HOUR,4,'" + txtFromTime.Text + "')) and";
                        SSQL = SSQL + " CONVERT(time,Perm_Time) <= CONVERT(time,dateadd(HOUR,5,'" + txtFromTime.Text + "'))";
                    }

                    DataTable DT_ToTime = new DataTable();

                    DT_ToTime = objdata.RptEmployeeMultipleDetails(SSQL);

                    txtToTime.Text = DT_ToTime.Rows[0]["Perm_Time"].ToString();

                    //DataRow dr = DT_ToTime.NewRow();

                    //dr["Perm_Time"] = "-Select-";

                    //DT_ToTime.Rows.InsertAt(dr, 0);

                    //ddlToTime.DataTextField = "Perm_Time";
                    //ddlToTime.DataValueField = "Perm_Time";
                    //ddlToTime.DataBind();
                    //}
                    //else
                    //{
                    //    txtFromTime.Text = "";
                    //    txtToTime.Text = "";
                    //}
                }
            }

            txtToTime_TextChanged(sender, e);
        }
        catch (Exception ex)
        {

        }
    }


    protected void rbshift_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        ddlLeaveType_SelectedIndexChanged(sender, e);
    }

    protected void ddlShift_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddlShift.SelectedItem.Text == "Both")
            {
                lblLeaveApply.Text = "1.0";
            }
            else
            {
                lblLeaveApply.Text = "0.5";
            }
            ddlLeaveType_SelectedIndexChanged(sender, e);
            ddlShiftType_SelectedIndexChanged(sender, e);
        }
        catch (Exception ex)
        {

        }
    }

    protected void chkMultiDateSelect_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            DataTable DT_ShiftType = new DataTable();

            if (chkMultiDateSelect.Checked == true)
            {
                txtToDate.Text = txtShiftDate.Text;
                txtToDate.Enabled = true;

                SSQL = " Select A.ShiftTypeID,A.ShiftType From ( Select '1'[ShiftTypeID],'First Half'[ShiftType] Union All Select '2'[ShiftTypeID],'Second Half'[ShiftType] ";
                SSQL = SSQL + " Union All Select '3'[ShiftTypeID],'Both'[ShiftType]) A Where A.ShiftTypeID='3' ";

                DT_ShiftType = objdata.RptEmployeeMultipleDetails(SSQL);

                ddlShift.DataSource = DT_ShiftType;

                ddlShift.DataTextField = "ShiftType";
                ddlShift.DataValueField = "ShiftTypeID";
                ddlShift.DataBind();
            }
            else
            {
                SSQL = " Select A.ShiftTypeID,A.ShiftType From ( Select '1'[ShiftTypeID],'First Half'[ShiftType] Union All Select '2'[ShiftTypeID],'Second Half'[ShiftType] ";
                SSQL = SSQL + " Union All Select '3'[ShiftTypeID],'Both'[ShiftType]) A ";

                DT_ShiftType = objdata.RptEmployeeMultipleDetails(SSQL);

                ddlShift.DataSource = DT_ShiftType;

                ddlShift.DataTextField = "ShiftType";
                ddlShift.DataValueField = "ShiftTypeID";
                ddlShift.DataBind();

                txtToDate.Text = txtShiftDate.Text;
                txtToDate.Enabled = false;
            }

            Load_Data_LeaveType();
        }
        catch (Exception ex)
        {

        }
    }

    protected void txtShiftDate_OnTextChanged(object sender, EventArgs e)
    {
        try
        {
            txtToDate.Text = txtShiftDate.Text;

            DataTable DT_Attn_Time = new DataTable();

            SSQL = "Select Case When TimeIN='' Then '' Else Format(cast(TimeIN as datetime),'HH:mm') End [TimeIN], ";
            SSQL = SSQL + " Case When TimeOUT='' Then '' Else Format(cast(TimeOUT as datetime),'HH:mm') End [TimeOUT] ";
            SSQL = SSQL + " From LogTime_Days where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and ";
            SSQL = SSQL + " ExistingCode ='" + txtExistingCode.SelectedValue + "' and Attn_Date_Str='" + txtShiftDate.Text + "'";

            DT_Attn_Time = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT_Attn_Time.Rows.Count > 0)
            {
                txtFromTime.Text = DT_Attn_Time.Rows[0]["TimeIN"].ToString();
                txtToTime.Text = DT_Attn_Time.Rows[0]["TimeOUT"].ToString();
            }
            else
            {
                txtFromTime.Text = "00:00";
                txtToTime.Text = "00:00";
            }

        }
        catch (Exception ex)
        {

        }
    }

    public static string GetRandom(int Min, int Max)
    {
        System.Random Generator = new System.Random();

        return Generator.Next(Min, Max).ToString();
    }


    protected void txtOTHour_TextChanged(object sender, EventArgs e)
    {
        try
        {
            DateTime ShiftdateEndIN_Check = new DateTime();
            string FromDate = "";
            string Time_IN_Date_Merge = "";
            string Out_Time_Check = "";
            string Out_Date_Check = "";

            string OutTime = txtToTime.Text;
            string[] Time_Spilit1 = OutTime.Split(':');

            if (Convert.ToInt32(Time_Spilit1[0]) < 12)
            {
                FromDate = Convert.ToDateTime(txtShiftDate.Text).AddDays(1).ToString();
            }
            else
            {
                FromDate = Convert.ToDateTime(txtShiftDate.Text).AddDays(0).ToString();
            }

            Time_IN_Date_Merge = Convert.ToDateTime(FromDate).ToString("dd/MM/yyyy") + " " + txtToTime.Text.ToString();
            ShiftdateEndIN_Check = Convert.ToDateTime(Time_IN_Date_Merge);

            ShiftdateEndIN_Check = ShiftdateEndIN_Check.AddHours(Convert.ToDouble(txtOTHour.Text));

            Out_Time_Check = String.Format("{0:HH:mm}", ShiftdateEndIN_Check);
            Out_Date_Check = ShiftdateEndIN_Check.ToString();
            Out_Date_Check = Convert.ToDateTime(Out_Date_Check).ToString("dd/MM/yyyy");

            txtToTime.Text = Out_Time_Check;

            txtToDate.Text = Out_Date_Check;

            txtToTime_TextChanged(sender, e);
        }
        catch (Exception ex)
        {

        }
    }
}
