using System;
using System.Collections.Generic;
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
using System.Net.Mail;

public partial class OTHeadApproval : System.Web.UI.Page
{
    System.Web.UI.WebControls.DataGrid grid =
                  new System.Web.UI.WebControls.DataGrid();
    BALDataAccess objdata = new BALDataAccess();
    TransactionNoGenerate CommonClass_Function = new TransactionNoGenerate();


    DataTable AutoDTable = new DataTable();
    DataTable mEmployeeDT = new DataTable();
    DataTable MEmployeeDS = new DataTable();
    DateTime date1;
    DateTime Date2 = new DateTime();
    int intK;

    string Date_Value_Str;
    string Date_value_str1;
    string[] Time_Minus_Value_Check;
    string WagesType;
    double leaveCount;
    string SessionUserType;
    string Division;
    string Status;
    double Final_Count;

    string TokenNo;
    string EmpName;
    string DeptName;
    string AttnDate;
    string ShiftName;
    string WorkType;
    string FromDate;
    string ToDate;
    string FromTime;
    string ToTime;
    string OT_Hour = "0";
    string[] Time_IN_Count_Check;
    string[] Time_OUT_Count_Check;

    string MachineID;
    string In_Machine_IP = "";
    string Out_Machine_IP = "";

    string SessionCcode;
    string SessionLcode;
    string SessionUserID;
    string SessionUserName;
    string SessionQuotationNo;
    string SessionFinYearCode;
    string SessionFinYearVal;
    string SessionDeptName;
    string CmpName = "";
    string Cmpaddress = "";
    bool isPresent = false;
    long Random_No_Get;
    string Automatic_Status_Str = "";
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
        SessionDeptName = Session["DeptName"].ToString();

        if (!IsPostBack)
        {
            Page.Title = "HR ERP :: E-Muster Manual Attn Approval";

            Load_Shift();
            //Initial_Data_Referesh();
            // Load_Data();

            Load_Data_EMuster_Manual_Attn();
        }
    }


    private void Load_Shift()
    {
        try
        {
            string SSQL = "";
            DataTable DT_Check = new DataTable();

            SSQL = "Select ShiftDesc from Shift_Mst where  Compcode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
            SSQL = SSQL + " And ShiftDesc !='GENERAL'";

            ddlShift.DataSource = objdata.RptEmployeeMultipleDetails(SSQL);

            ddlShift.DataTextField = "ShiftDesc";
            ddlShift.DataValueField = "ShiftDesc";
            ddlShift.DataBind();
            ddlShift.Items.Insert(0, new ListItem("-Select-", "-Select-", true));
        }
        catch (Exception ex)
        {

        }
    }

    private void Initial_Data_Referesh()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add(new DataColumn("EmpName", typeof(string)));
        dt.Columns.Add(new DataColumn("TokenNo", typeof(string)));
        dt.Columns.Add(new DataColumn("InTime", typeof(string)));
        dt.Columns.Add(new DataColumn("OutTime", typeof(string)));
        dt.Columns.Add(new DataColumn("OTHrs", typeof(string)));
        Repeater1.DataSource = dt;
        Repeater1.DataBind();
        ViewState["ItemTable"] = Repeater1.DataSource;

        //dt = Repeater1.DataSource;
    }


    private void Load_Data_EMuster_Manual_Attn()
    {
        try
        {
            string SSQL = "";
            DataTable DT = new DataTable();

            SSQL = " Select Existing_Code,Employee_Name,Department,Date,Shift,Starting_Date,Ending_Date,Working_Type, ";
            SSQL = SSQL + " Attendance_Status,From_Time,To_Time,Total_Working_Duration,Total_OT_Hours ";
            SSQL = SSQL + " From Web_Manual_Attendance_Mst Where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' ";
            SSQL = SSQL + " And Approved_Status='0' ";

            if (txtDate.Text != "")
            {
                //SSQL = SSQL + " And Convert(Date, Cast([Date] as datetime),105)=Convert(Date,'" + txtDate.Text + "',105) ";
                SSQL = SSQL + " And Date=Convert(Date,'" + txtDate.Text + "',103) ";
            }

            if (ddlShift.SelectedItem.Text != "-Select-")
            {
                SSQL = SSQL + " And Shift='" + ddlShift.SelectedItem.Text + "' ";
            }

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            Repeater1.DataSource = DT;
            Repeater1.DataBind();

            ViewState["ItemTable"] = Repeater1.DataSource;

        }
        catch (Exception ex)
        {

        }
    }

    protected void btnGrdApproval_Click(object sender, CommandEventArgs e)
    {
        try
        {
            string SSQL = "";
            DataTable DT = new DataTable();

            string[] Attch = e.CommandName.ToString().Split(',');

            string Date = Attch[0].ToString();
            string EmpNo = Attch[1].ToString();

            TokenNo = EmpNo;
            AttnDate = Convert.ToDateTime(Date).ToString("dd/MM/yyyy");

            SSQL = " Select * From Web_Manual_Attendance_Mst Where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' ";
            SSQL = SSQL + " And Approved_Status='0' and Existing_Code='" + TokenNo + "' ";
            SSQL = SSQL + " And Convert(Date, Cast([Date] as datetime),105)=Convert(Date,'" + AttnDate + "',105)";

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT.Rows.Count > 0)
            {
                EmpName = DT.Rows[0]["Employee_Name"].ToString();
                ShiftName = DT.Rows[0]["Shift"].ToString();

                if (DT.Rows[0]["Working_Type"].ToString() == "Both")
                {
                    WorkType = "3";
                }
                else if (DT.Rows[0]["Working_Type"].ToString() == "Second Half")
                {
                    WorkType = "2";
                }
                else if (DT.Rows[0]["Working_Type"].ToString() == "First Half")
                {
                    WorkType = "1";
                }

                FromDate = DT.Rows[0]["Starting_Date"].ToString();
                ToDate = DT.Rows[0]["Ending_Date"].ToString();
                FromTime = DT.Rows[0]["From_Time"].ToString();
                ToTime = DT.Rows[0]["To_Time"].ToString();

                if (DT.Rows[0]["Total_OT_Hours"].ToString() == "" || DT.Rows[0]["Total_OT_Hours"].ToString() == "0.0" || DT.Rows[0]["Total_OT_Hours"].ToString() == "0.00")
                {
                    OT_Hour = "0";
                }
                else
                {
                    OT_Hour = DT.Rows[0]["Total_OT_Hours"].ToString();
                }

                //OT Remove
                DataTable DT_OT = new DataTable();

                SSQL = "Select * from OTHours where CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "' and TokenNo='" + TokenNo + "'";
                SSQL = SSQL + " and Convert(date,TranDate,105)=Convert(Date,'" + AttnDate + "',105)";

                DT_OT = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_OT.Rows.Count > 0)
                {
                    SSQL = "Delete from OTHours where CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "' and TokenNo='" + TokenNo + "'";
                    SSQL = SSQL + " and Convert(date,TranDate,105)=Convert(Date,'" + AttnDate + "',105)";

                    objdata.RptEmployeeMultipleDetails(SSQL);
                }

                Manual_Present_Mark();

                SSQL = " Update Web_Manual_Attendance_Mst Set Approved_Status='1' Where Ccode='" + SessionCcode + "' ";
                SSQL = SSQL + " And Lcode='" + SessionLcode + "' And Approved_Status='0' and Existing_Code='" + TokenNo + "' ";
                SSQL = SSQL + " And Convert(Date, Cast([Date] as datetime),105)=Convert(Date,'" + AttnDate + "',105)";

                DT_OT = objdata.RptEmployeeMultipleDetails(SSQL);

                Load_Data_EMuster_Manual_Attn();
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
            DataTable DT_Date = new DataTable();
            bool ErrFlag = false;

            string SSQL = "";

            string Query = "Select convert(varchar,getdate(),105) as ServerDate";
            DT_Date = objdata.RptEmployeeMultipleDetails(Query);

            if (DT_Date.Rows.Count != 0)
            {
                string dtserver = DT_Date.Rows[0]["ServerDate"].ToString();
                if (Convert.ToDateTime(AttnDate) > Convert.ToDateTime(dtserver))
                {
                    ErrFlag = true;
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Check with Date..!');", true);
                }
            }

            Time_IN_Count_Check = FromTime.Split(':');
            Time_OUT_Count_Check = ToTime.Split(':');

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

            if (AttnDate.ToString() != "")
            {
                string Query_F = "Select convert(varchar,getdate(),105) as Currt_Date";
                DataTable DT_FU = new DataTable();
                DT_FU = objdata.RptEmployeeMultipleDetails(Query_F);
                string Current_Date_Str = DT_FU.Rows[0]["Currt_Date"].ToString();
                string Manual_Attn_Dt_Str = AttnDate.ToString();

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
                SSQL = SSQL + " And ShiftDesc='" + ShiftName + "'";

                DT_SOut = objdata.RptEmployeeMultipleDetails(SSQL);

                DateTime dtin = new DateTime();
                string login = "";

                DateTime dtout = new DateTime();
                string logout = "";

                if (DT_SOut.Rows.Count > 0)
                {
                    dtin = Convert.ToDateTime(AttnDate).AddDays(Convert.ToInt32(DT_SOut.Rows[0]["StartIn"].ToString()));
                    login = dtin.ToString("dd/MM/yyyy");

                    dtout = Convert.ToDateTime(AttnDate).AddDays(Convert.ToInt32(DT_SOut.Rows[0]["StartOut"].ToString()));
                    logout = dtout.ToString("dd/MM/yyyy");

                }
                else
                {
                    dtin = Convert.ToDateTime(AttnDate);
                    login = dtin.ToString("dd/MM/yyyy");

                    dtout = Convert.ToDateTime(AttnDate);
                    logout = dtout.ToString("dd/MM/yyyy");
                }

                //string SSQL; 

                string logtimein = "";
                string logtimeout = "";
                DateTime TimeIN = new DateTime();
                DateTime TimeOUT = new DateTime();


                logtimein = login + " " + FromTime;
                logtimeout = logout + " " + ToTime;

                TimeIN = Convert.ToDateTime(logtimein);
                TimeOUT = Convert.ToDateTime(logtimeout);


                MachineID = TokenNo;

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
                Date_Value_Str = Convert.ToDateTime(AttnDate).AddDays(0).ToShortDateString();
                Date_Value_Str1 = Convert.ToDateTime(Date_Value_Str).AddDays(1).ToShortDateString();

                if (SessionLcode == "PRECOT - H" || SessionLcode == "PRECOT - K")
                {
                    if (ShiftName == "SHIFT1")
                    {
                        SSQL = "Delete from LogTime_IN where MachineID='" + MachineID + "'";
                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "05:00' ";
                        SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' ";
                    }
                    else
                    {
                        SSQL = "Delete from LogTime_IN where MachineID='" + MachineID + "'";
                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "07:00' ";
                        SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' ";
                    }
                }
                else
                {

                    SSQL = "Delete from LogTime_IN where MachineID='" + MachineID + "'";
                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "07:00' ";
                    SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' ";

                }


                objdata.RptEmployeeMultipleDetails(SSQL);

                if (ShiftName == "GENERAL" || ShiftName == "SHIFT1" || ShiftName == "SHIFT4")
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


                SSQL = "Delete from ManAttn_Details where Machine_No='" + TokenNo + "' and AttnDate = '" + AttnDate + "'";
                objdata.RptEmployeeMultipleDetails(SSQL);

                //Insert logtime in and logtime out
                //Insert Manual Attn. Record

                SSQL = "Insert Into ManAttn_Details(CompCode,LocCode,EmpNo,ExistingCode,Machine_No,EmpName,AttnStatus,AttnDate,";
                SSQL = SSQL + " AttnDateStr,TimeIn,TimeOut,LogTimeIn,LogTimeOut,Enter_Date,UserName,ShiftWise,Shift,OTHrs,";
                SSQL = SSQL + " ManualStatus,ApprovalStatus) Values( '" + SessionCcode + "','" + SessionLcode + "','" + TokenNo + "', ";
                SSQL = SSQL + " '" + TokenNo + "','" + TokenNo + "','" + EmpName + "','Present','" + AttnDate + "',";
                SSQL = SSQL + "'" + AttnDate + "','" + FromTime + "','" + ToTime + "',";
                SSQL = SSQL + "'" + Convert.ToDateTime(TimeIN).ToString("yyyy/MM/dd HH:mm") + "',";
                SSQL = SSQL + " '" + Convert.ToDateTime(TimeOUT).ToString("yyyy/MM/dd HH:mm") + "',GetDate(),'" + SessionUserName + "',";
                SSQL = SSQL + " '" + WorkType + "','" + ShiftName + "','" + OT_Hour + "','1','E_Muster Update')";

                objdata.RptEmployeeMultipleDetails(SSQL);


                //Insert LogTime_IN
                SSQL = "Insert Into LogTime_IN(CompCode,LocCode,IPAddress,MachineID,TimeIN) Values('" + SessionCcode + "',";
                SSQL = SSQL + " '" + SessionLcode + "','" + In_Machine_IP + "','" + TokenNo + "',";
                SSQL = SSQL + " '" + Convert.ToDateTime(TimeIN).ToString("yyyy/MM/dd HH:mm") + "')";

                objdata.RptEmployeeMultipleDetails(SSQL);


                ////Insert LogTime_OUT
                SSQL = "Insert Into LogTime_OUT(CompCode,LocCode,IPAddress,MachineID,TimeOUT) Values ( '" + SessionCcode + "',";
                SSQL = SSQL + " '" + SessionLcode + "','" + Out_Machine_IP + "','" + TokenNo + "',";
                SSQL = SSQL + " '" + Convert.ToDateTime(TimeOUT).ToString("yyyy/MM/dd HH:mm") + "')";

                objdata.RptEmployeeMultipleDetails(SSQL);


                //OT Hour Update

                if (Convert.ToDecimal(OT_Hour) > 0)
                {
                    //OT Update

                    SSQL = "Insert Into OTHours(Ccode,Lcode,EmpName,Dept,TokenNo,InTime,OutTime,OTHrs,TranDate,Status,SubSection,";
                    SSQL = SSQL + " Update_Status,CreateOn,CreateBy,ShiftName)Values('" + SessionCcode + "', '" + SessionLcode + "',";
                    SSQL = SSQL + " '" + EmpName + "','" + DeptName + "','" + TokenNo + "','" + FromTime + "','" + ToTime + "',";
                    SSQL = SSQL + " '" + OT_Hour + "','" + AttnDate + "','0','Worker','E_Muster OT Update',GETDATE(),";
                    SSQL = SSQL + " '" + SessionUserName + "','" + ShiftName + "')";

                    objdata.RptEmployeeMultipleDetails(SSQL);

                }

                SSQL = " Delete from LogTime_Days where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " And ExistingCode='" + TokenNo + "' ";
                SSQL = SSQL + " And CONVERT(date,Attn_Date,103) >= CONVERT(Date,'" + AttnDate + "',103)";
                SSQL = SSQL + " And CONVERT(date,Attn_Date,103) <= CONVERT(Date,'" + AttnDate + "',103)";

                objdata.RptEmployeeMultipleDetails(SSQL);

                //Get_Working_Days_Save_DB(txtMachineID.Value, txtShiftDate.Text, txtShiftDate.Text);

                TransactionNoGenerate Conversion_Fun = new TransactionNoGenerate();

                Conversion_Fun.Get_Working_Days_Save_DB(SessionCcode, SessionLcode, SessionUserName, TokenNo, AttnDate, AttnDate, "Manual");


                // PERMANENT WORKER Added CF on Weekoff Present

                if (SessionLcode == "PRECOT - A" || SessionLcode == "PRECOT - CO" || SessionLcode == "PRECOT - M")
                {
                    DataTable DT_SubSect = new DataTable();

                    SSQL = "Select isnull(SubSection_Name,'')[SubSection_Name] From Employee_Mst where CompCode='" + SessionCcode + "' and ";
                    SSQL = SSQL + " LocCode ='" + SessionLcode + "' and ExistingCode='" + TokenNo + "' and IsActive='Yes' ";

                    DT_SubSect = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_SubSect.Rows.Count > 0)
                    {
                        if (DT_SubSect.Rows[0]["SubSection_Name"].ToString() == "PERMANENT WORKER")
                        {
                            SSQL = " Select Present from LogTime_Days where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And ExistingCode='" + TokenNo + "' ";
                            SSQL = SSQL + " And CONVERT(date,Attn_Date,103) >= CONVERT(Date,'" + AttnDate + "',103)";
                            SSQL = SSQL + " And CONVERT(date,Attn_Date,103) <= CONVERT(Date,'" + AttnDate + "',103)";
                            SSQL = SSQL + " And Wh_Present_Count!='0.0'";

                            DataTable CO = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (CO.Rows.Count > 0)
                            {
                                //Deebhaghavel
                                SSQL = " Select * from CF_Credit_Days_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
                                SSQL += " And EmpNo='" + TokenNo + "' And CONVERT(Date,TransDate,103)=CONVERT(Date,'" + AttnDate + "',103)";
                                DataTable DCM = objdata.RptEmployeeMultipleDetails(SSQL);
                                if (DCM.Rows.Count > 0)
                                {
                                    SSQL = " Delete from CF_Credit_Days_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
                                    SSQL += " And EmpNo='" + TokenNo + "' And CONVERT(Date,TransDate,103)=CONVERT(Date,'" + AttnDate + "',103)";
                                    objdata.RptEmployeeMultipleDetails(SSQL);
                                }
                                SSQL = " Select * from CF_Credit_Ledger_Det Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
                                SSQL += " And EmpNo='" + TokenNo + "' And CONVERT(Date,Trans_Date,103)=CONVERT(Date,'" + AttnDate + "',103)  And Trans_Type='Opening'";
                                DCM = objdata.RptEmployeeMultipleDetails(SSQL);
                                if (DCM.Rows.Count > 0)
                                {
                                    SSQL = " Delete from CF_Credit_Ledger_Det Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
                                    SSQL += " And EmpNo='" + TokenNo + "' And CONVERT(Date,Trans_Date,103)=CONVERT(Date,'" + AttnDate + "',103)  And Trans_Type='Opening'";
                                    objdata.RptEmployeeMultipleDetails(SSQL);
                                }
                                SSQL = "Insert into CF_Credit_Days_Mst(EmpNo,EL_Days,EL_Year,LocCode,CompCode,TransDate,Reason) Values ('" + TokenNo + "',";
                                SSQL = SSQL + " '" + CO.Rows[0]["Present"].ToString() + "','" + Convert.ToDateTime(AttnDate).ToString("yyyy") + "',";
                                SSQL = SSQL + " '" + SessionLcode + "','" + SessionCcode + "','" + Convert.ToDateTime(AttnDate).ToString("dd/MM/yyyy") + "',";
                                SSQL = SSQL + " 'Week Off Present')";


                                objdata.RptEmployeeMultipleDetails(SSQL);

                                SSQL = "Insert Into CF_Credit_Ledger_Det(CompCode,LocCode,EL_Year,EmpNo,Trans_Type,Trans_Date,Trans_Date_Str,Add_Days,Minus_Days,";
                                SSQL = SSQL + " Reason)values('" + SessionCcode + "','" + SessionLcode + "',";
                                SSQL = SSQL + " '" + Convert.ToDateTime(AttnDate).ToString("yyyy") + "','" + TokenNo + "','Opening',";
                                SSQL = SSQL + " '" + Convert.ToDateTime(AttnDate).ToString("MMM d yyyy hh:mm tt") + "',";
                                SSQL = SSQL + " '" + Convert.ToDateTime(AttnDate).ToString("dd/MM/yyyy") + "','" + CO.Rows[0]["Present"].ToString() + "',";
                                SSQL = SSQL + " '0.00','Week Off Present')";

                                objdata.RptEmployeeMultipleDetails(SSQL);
                            }
                        }
                    }
                }

                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Manual Attendance Saved Successfully...!');", true);
            }
        }
        catch (Exception ex)
        {

        }
    }

    private void Load_Data()
    {
        try
        {
            string SSQL = "";
            DataTable DT_Check = new DataTable();


            //SSQL = " Select Distinct Date,EmpNo,FirstName[EmployeeName],Department,Sub_Department,WorkArea[Position],";
            //SSQL = SSQL + " Job_Card_No[PositionId],Shift,Type,Work_Status,Assign_Status,Closing_Status ";
            //SSQL = SSQL + " From Web_Employee_Work_Allocation_Mst where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' ";

            SSQL = " Select Existing_Code,Employee_Name,Department,Date,Shift,Starting_Date,Ending_Date,Working_Type, ";
            SSQL = SSQL + " Attendance_Status,From_Time,To_Time,Total_Working_Duration,Total_OT_Hours ";
            SSQL = SSQL + " From Web_Manual_Attendance_Mst Where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' ";
            SSQL = SSQL + " And Approved_Status='0' ";

            if (txtDate.Text != "")
            {
                SSQL = SSQL + " And Date=Convert(Date,'" + txtDate.Text + "',103) ";
            }

            if (ddlShift.SelectedItem.Text != "-Select-")
            {
                SSQL = SSQL + " And Shift='" + ddlShift.SelectedItem.Text + "' ";
            }

            SSQL = SSQL + " And Work_Status='1' and Assign_Status='1' and Closing_Status='1' and isnull(TMS_Close_Status,'0')='0' ";


            DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);

            Repeater1.DataSource = DT_Check;
            Repeater1.DataBind();

            ViewState["ItemTable"] = Repeater1.DataSource;
        }
        catch (Exception ex)
        {

        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {

        bool ErrFlag = false;

        if (txtDate.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You have to Select the Date..');", true);
        }

        if (!ErrFlag)
        {
            //Load_Data();
            Load_Data_EMuster_Manual_Attn();
        }
    }



    protected void btnApprove_Click(object sender, EventArgs e)
    {
        try
        {
            string SSQL = "";
            DataTable DT = new DataTable();

            SSQL = " Update Web_Employee_Work_Allocation_Mst Set TMS_Close_Status='1' where Ccode='" + SessionCcode + "' ";
            SSQL = SSQL + " And Lcode='" + SessionLcode + "' ";

            if (txtDate.Text != "")
            {
                SSQL = SSQL + " And Date=Convert(Date,'" + txtDate.Text + "',105) ";
            }

            if (ddlShift.SelectedItem.Text != "-Select-")
            {
                SSQL = SSQL + " And Shift='" + ddlShift.SelectedItem.Text + "' ";
            }

            SSQL = SSQL + " And Work_Status='1' and Assign_Status='1' and Closing_Status='1' and isnull(TMS_Close_Status,'0')='0' ";


            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            Load_Data();
        }
        catch (Exception ex)
        {

        }
    }



}

