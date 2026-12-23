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
    string FromDate;
    string ToDate;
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
        //SessionFinYearCode = Session["FinYearCode"].ToString();
        //SessionFinYearVal = Session["FinYear"].ToString();

        if (!IsPostBack)
        {
            Page.Title = "PREMIER :: OT Head Approval";

            Load_Department();
            Load_SubSection();
            Load_Shift();
            Initial_Data_Referesh();
            txtDate.Text = DateTime.Now.ToString("01/MM/yyyy");
            txtToDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            txtOTDate.Text = txtToDate.Text;
            Drop_EmpCode();
            Load_Data();

        }
    }
    private void Load_SubSection()
    {
        string SSQL = "";
        DataTable DT_Check = new DataTable();
        SSQL = "";
        SSQL = "Select * from MstSubSection where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
        ddlSubSection.DataSource = objdata.RptEmployeeMultipleDetails(SSQL);
        ddlSubSection.DataTextField = "SubSection";
        ddlSubSection.DataValueField = "Auto_ID";
        ddlSubSection.DataBind();
        ddlSubSection.Items.Insert(0, new ListItem("-Select-", "-Select-", true));

    }

    private void Load_Shift()
    {
        string SSQL = "";
        DataTable DT_Check = new DataTable();
        SSQL = "";
        SSQL = "Select ShiftDesc from Shift_Mst where  Compcode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
        ddlShift.DataSource = objdata.RptEmployeeMultipleDetails(SSQL);
        ddlShift.DataTextField = "ShiftDesc";
        ddlShift.DataValueField = "ShiftDesc";
        ddlShift.DataBind();
        ddlShift.Items.Insert(0, new ListItem("-Select-", "-Select-", true));

    }

    private void Initial_Data_Referesh()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add(new DataColumn("EmpName", typeof(string)));
        dt.Columns.Add(new DataColumn("TokenNo", typeof(string)));
        dt.Columns.Add(new DataColumn("InTime", typeof(string)));
        dt.Columns.Add(new DataColumn("OutTime", typeof(string)));
        dt.Columns.Add(new DataColumn("Multi_IN", typeof(string)));
        dt.Columns.Add(new DataColumn("Multi_OUT", typeof(string)));
        dt.Columns.Add(new DataColumn("OTHrs", typeof(string)));
        Repeater1.DataSource = dt;
        Repeater1.DataBind();
        ViewState["ItemTable"] = Repeater1.DataSource;

        //dt = Repeater1.DataSource;
    }
    private void Load_Data()
    {
        try
        {
            string SSQL = "";
            DataTable DT_Check = new DataTable();


            SSQL = " Select A.id,A.Empname,A.TokenNo,A.Trandate,A.Update_Status,Format(Convert(datetime,A.InTime,103),'HH:mm')[InTime],";
            SSQL = SSQL + " Format(Convert(Datetime,A.OutTime,103),'HH:mm')[OutTime],A.OTHrs, L.Multi_IN, L.Multi_OUT From OTHours A ";
            SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.TokenNo and B.LocCode=A.LCode and B.CompCode=A.CCode ";
            SSQL = SSQL + " Left join LogTime_Days L on L.ExistingCode=A.TokenNo and L.CompCode=A.CCode and L.LocCode=A.LCode and L.Attn_Date_Str=A.Trandate ";
            SSQL = SSQL + " Where (A.Status='0') and A.CCode ='" + SessionCcode + "' and A.LCode='" + SessionLcode + "' ";
            SSQL = SSQL + " And Convert(Datetime,A.trandate,103) >=Convert(Datetime,'" + txtDate.Text + "',103) ";
            SSQL = SSQL + " And Convert(Datetime,A.trandate,103) <=Convert(Datetime,'" + txtToDate.Text + "',103)";

            if (txtEmployee_No_Name.SelectedIndex != 0)
            {
                SSQL = SSQL + " And A.TokenNo='" + txtEmployee_No_Name.SelectedValue + "'";
            }

            if (ddlShift.SelectedValue != "-Select-")
            {
                SSQL = SSQL + " And A.ShiftName='" + ddlShift.SelectedValue + "'";
            }

            //if (SessionDeptName != "")
            //{
            //    string DeptName = SessionDeptName;

            //    DeptName = DeptName.Replace(",", "','");

            //    //if 

            //    if (SessionLcode == "PRECOT - M")
            //    {
            //        SSQL = SSQL + " And B.Division in ('" + DeptName + "')";
            //    }
            //    else
            //    {
            //        SSQL = SSQL + " And B.DeptName in ('" + DeptName + "')";
            //    }
            //}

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
        string SSQL = "";
        DataTable DT_Check = new DataTable();
        bool ErrFlag = false;

        if (txtDate.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You have to Select the Date..');", true);

        }

        if (txtDept_Select.SelectedValue == "-Select-")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You have to Select the Department Name..');", true);

        }
        //DateTime dtime = Convert.ToDateTime(txtDate.Text.ToString());
        txtEmployee_No_Name.SelectedIndex = 0;
        Load_Data();
    }

    protected void GridApprovalClick(object sender, CommandEventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;

        RRights_Check = CommonClass_Function.ApproveRights_Check(SessionCcode, SessionLcode, SessionUserID, "13", "3", "OT Head Approval");

        if (RRights_Check == false)
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Approve...');", true);
        }
        if (!EErrFlag)
        {
            try
            {
                string SSQL = "";
                DataTable DT_Check = new DataTable();
                bool ErrFlag = false;

                string OTid = e.CommandArgument.ToString();

                DataTable DT = new DataTable();

                SSQL = "Select * from OTHours where CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "' and id='" + OTid + "'";

                DT = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT.Rows.Count > 0)
                {

                    if (DT.Rows[0]["Update_Status"].ToString() == "OT Bulk Upload")
                    {
                        string Time_IN_Date_Merge = "";
                        DateTime ShiftdateEndIN_Check = new DateTime();
                        DateTime ShiftdateEndIN_Check1 = new DateTime();
                        string Out_Time_Check = "";
                        string Out_Time_Date_Check = "";
                        string Serail_No = "";

                        DataTable DT_Shift = new DataTable();

                        SSQL = " Select StartIN_Days,EndIN_Days from Shift_Mst Where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
                        SSQL = SSQL + " and ShiftDesc='" + DT.Rows[0]["ShiftName"].ToString() + "' ";

                        DT_Shift = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_Shift.Rows.Count > 0)
                        {
                            Time_IN_Date_Merge = Convert.ToDateTime(DT.Rows[0]["TranDate"].ToString()).AddDays(Convert.ToDouble(DT_Shift.Rows[0]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + DT.Rows[0]["OutTime"].ToString();
                            ShiftdateEndIN_Check = Convert.ToDateTime(Time_IN_Date_Merge);
                            ShiftdateEndIN_Check1 = Convert.ToDateTime(Time_IN_Date_Merge);
                            //ShiftdateEndIN_Check = ShiftdateEndIN_Check.AddHours(Convert.ToDouble(txtOTHours.Text));
                            ShiftdateEndIN_Check1 = ShiftdateEndIN_Check;
                            Out_Time_Check = String.Format("{0:hh:mm tt}", ShiftdateEndIN_Check);

                            Out_Time_Date_Check = ShiftdateEndIN_Check.ToString();
                            Out_Time_Date_Check = Convert.ToDateTime(Out_Time_Date_Check).ToString("dd/MM/yyyy") + " " + Out_Time_Check;

                            DataTable DT_C = new DataTable();

                            //get serail no 
                            SSQL = "Select Top 1 IPAddress from LogTime_OUT where MachineID='" + DT.Rows[0]["TokenNo"].ToString() + "' and CompCode='" + SessionCcode + "' ";
                            SSQL = SSQL + " And LocCode='" + SessionLcode + "'";

                            DT_C = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_C.Rows.Count != 0)
                            {
                                Serail_No = DT_C.Rows[0]["IPAddress"].ToString();
                            }

                            SSQL = "delete from LogTime_Out where MachineID='" + DT.Rows[0]["TokenNo"].ToString() + "' and CompCode='" + SessionCcode + "' and ";
                            SSQL = SSQL + " LocCode='" + SessionLcode + "' and TimeOut >='" + Convert.ToDateTime(ShiftdateEndIN_Check).ToString("yyyy/MM/dd HH:mm:ss") + "' ";
                            SSQL = SSQL + " and CONVERT(date,Timeout,103) = CONVERT(date,'" + DT.Rows[0]["TranDate"].ToString() + "',103)";

                            objdata.RptEmployeeMultipleDetails(SSQL);

                            SSQL = "insert into LogTime_Out(CompCode,LocCode,IPAddress,MachineID,TimeOUT)values('" + SessionCcode + "','" + SessionLcode + "','" + Serail_No + "',";
                            SSQL = SSQL + " '" + DT.Rows[0]["TokenNo"].ToString() + "','" + Convert.ToDateTime(ShiftdateEndIN_Check).ToString("yyyy/MM/dd HH:mm:ss") + "')";

                            objdata.RptEmployeeMultipleDetails(SSQL);

                            DataTable Dt_DayAttn = new DataTable();

                            SSQL = "Select * from LogTime_Days where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Attn_Date_Str='" + DT.Rows[0]["TranDate"].ToString() + "' ";
                            SSQL = SSQL + " And ExistingCode='" + DT.Rows[0]["TokenNo"].ToString() + "'";

                            Dt_DayAttn = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (Dt_DayAttn.Rows.Count > 0)
                            {

                                string Attn_Hour = Dt_DayAttn.Rows[0]["Total_Hrs"].ToString();
                                string OT_Hour = DT.Rows[0]["OTHrs"].ToString();

                                string Tot_OTHour = (Convert.ToDecimal(Attn_Hour) + Convert.ToDecimal(OT_Hour)).ToString();

                                SSQL = " Update LogTime_Days set TimeIN='" + DT.Rows[0]["InTime"].ToString() + "',TimeOUT='" + DT.Rows[0]["OutTime"].ToString() + "',";
                                SSQL = SSQL + " Total_Hrs ='" + Tot_OTHour + "' Where CompCode='" + SessionCcode + "' And ";
                                SSQL = SSQL + " LocCode='" + SessionLcode + "' And ExistingCode='" + DT.Rows[0]["TokenNo"].ToString() + "' ";
                                SSQL = SSQL + " And CONVERT(date,Attn_Date,103) >= CONVERT(Date,'" + DT.Rows[0]["TranDate"].ToString() + "',103)";
                                SSQL = SSQL + " And CONVERT(date,Attn_Date,103) <= CONVERT(Date,'" + DT.Rows[0]["TranDate"].ToString() + "',103)";

                                objdata.RptEmployeeMultipleDetails(SSQL);


                                SSQL = "Update OTHours set Status='1' where id='" + OTid + "' And Lcode='" + SessionLcode + "' And CCode='" + SessionCcode + "'";
                                //SSQL = SSQL + " And TransType ='OT' ";

                                DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Input Was Missing');", true);
                            }
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Input Was Missing');", true);
                        }
                    }
                    else
                    {
                        SSQL = "Update OTHours set Status='1' where id='" + OTid + "' And Lcode='" + SessionLcode + "' And CCode='" + SessionCcode + "' ";
                        //SSQL = SSQL + " And TransType ='OT' ";

                        DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                    }

                    if (!ErrFlag)
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('OTHours Approved Successfully..');", true);
                        Load_Data();
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Input Was Missing');", true);
                    }

                }
            }
            catch (Exception ex)
            {

            }
        }
    }

    protected void GridconvertClick(object sender, CommandEventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;

        RRights_Check = CommonClass_Function.ApproveRights_Check(SessionCcode, SessionLcode, SessionUserID, "13", "3", "OT Head Approval");

        if (RRights_Check == false)
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Approve...');", true);
        }
        if (!EErrFlag)
        {
            string SSQL = "";
            DataTable DT_Check = new DataTable();
            bool ErrFlag = false;

            string OTid = e.CommandName.ToString();

            //User Rights Check End

            SSQL = "Update OTHours set OTHrs='0.00',Status ='3' where id='" + OTid + "' And Lcode='" + SessionLcode + "' And CCode='" + SessionCcode + "'";
            objdata.RptEmployeeMultipleDetails(SSQL);

            SSQL = "select TranDate,TokenNo from OTHours where id='" + OTid + "' and Status='3' and CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
            DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT_Check.Rows.Count > 0)
            {
                string Year = DT_Check.Rows[0]["TranDate"].ToString();
                string YR = Year.Substring(6, 4);
                //SSQL = "select * from CF_Credit_Days_Mst where EL_Year='" + YR + "' and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and EmpNo='"+ DT_Check.Rows[0]["TokenNo"].ToString() +"'";
                //DataTable cf = objdata.RptEmployeeMultipleDetails(SSQL);
                //if(cf.Rows.Count > 0)
                //{
                //    decimal count = 0;


                //    count = Convert.ToDecimal(cf.Rows[0]["EL_Days"]) + Convert.ToDecimal(1);

                //    SSQL = " update CF_Credit_Days_Mst set EL_Days='"+ count + "' where EL_Year='" + YR + "' and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and EmpNo='" + cf.Rows[0]["EmpNo"].ToString() + "'";
                //    objdata.RptEmployeeMultipleDetails(SSQL);



                //}
                //else
                //{
                SSQL = "Insert into CF_Credit_Days_Mst(EmpNo,EL_Days,EL_Year,LocCode,CompCode,TransDate)";
                SSQL = SSQL + "values ('" + DT_Check.Rows[0]["TokenNo"].ToString() + "','1','" + YR + "','" + SessionLcode + "','" + SessionCcode + "','" + Convert.ToDateTime(DT_Check.Rows[0]["TranDate"]).ToString("dd/MM/yyyy") + "')";
                objdata.RptEmployeeMultipleDetails(SSQL);
                //}
                //SSQL= "Select * from  CF_Credit_Ledger_Det where EL_Year='" + YR + "' and EmpNo='" + DT_Check.Rows[0]["TokenNo"].ToString() + "' and Trans_Type='Opening' and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                //DataTable cfl = objdata.RptEmployeeMultipleDetails(SSQL);
                //if(cfl.Rows.Count > 0)
                //{
                //    decimal count1 = 0;

                //    count1 = Convert.ToDecimal(cf.Rows[0]["Add_Days"]) + Convert.ToDecimal(1);

                //    SSQL = "update CF_Credit_Ledger_Det set Add_Days='"+ count1 + "' where EL_Year='" + YR + "' and EmpNo='" + cfl.Rows[0]["EmpNo"].ToString() + "' and Trans_Type='Opening' and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                //    objdata.RptEmployeeMultipleDetails(SSQL);
                //}
                //else
                //{
                SSQL = "Insert Into CF_Credit_Ledger_Det(CompCode,LocCode,EL_Year,EmpNo,Trans_Type,Trans_Date,Trans_Date_Str,Add_Days,Minus_Days,Reason)";
                SSQL = SSQL + "values('" + SessionCcode + "','" + SessionLcode + "','" + YR + "','" + DT_Check.Rows[0]["TokenNo"].ToString() + "','Opening','" + Convert.ToDateTime(DT_Check.Rows[0]["TranDate"]).ToString("MMM d yyyy hh:mm tt") + "','" + Convert.ToDateTime(DT_Check.Rows[0]["TranDate"]).ToString("dd/MM/yyyy") + "','1.00','0.00','OT Hours')";
                objdata.RptEmployeeMultipleDetails(SSQL);
                //}
                // Mail_Sendting_Single_Employee(OTid);
            }


            if (!ErrFlag)
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('OTHours Convert to CH Successfully..');", true);
                Load_Data();
            }
        }

    }

    private void Load_Department()
    {
        try
        {
            string SSQL = "";
            DataTable dtdsupp = new DataTable();
            txtDept_Select.Items.Clear();

            SSQL = "Select * from Department_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";

            if (SessionDeptName != "")
            {
                string DeptName = SessionDeptName;
                DeptName = DeptName.Replace(",", "','");

                SSQL = SSQL + "and DeptName in ('" + DeptName + "')";
            }

            dtdsupp = objdata.RptEmployeeMultipleDetails(SSQL);
            txtDept_Select.DataSource = dtdsupp;
            DataRow dr = dtdsupp.NewRow();
            dr["DeptCode"] = "0";
            dr["DeptName"] = "-Select-";
            dtdsupp.Rows.InsertAt(dr, 0);
            txtDept_Select.DataTextField = "DeptName";
            txtDept_Select.DataValueField = "DeptCode";
            txtDept_Select.DataBind();
        }
        catch (Exception ex)
        {

        }
    }

    protected void GridDeleteClick(object sender, CommandEventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;

        RRights_Check = CommonClass_Function.ApproveRights_Check(SessionCcode, SessionLcode, SessionUserID, "13", "3", "OT Head Approval");

        if (RRights_Check == false)
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Approve...');", true);
        }
        if (!EErrFlag)
        {
            string SSQL = "";
            DataTable DT_Check = new DataTable();
            bool ErrFlag = false;

            string OTid = e.CommandName.ToString();

            //User Rights Check End

            SSQL = "Update OTHours set Status='4' where id='" + OTid + "' And Lcode='" + SessionLcode + "' And CCode='" + SessionCcode + "'";
            DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            // Mail_Sendting_Single_Employee(OTid); 
            if (!ErrFlag)
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('OTHours Rejected Successfully..');", true);
                Load_Data();
            }
        }
    }

    protected void GridEditClick(object sender, CommandEventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;

        RRights_Check = CommonClass_Function.ApproveRights_Check(SessionCcode, SessionLcode, SessionUserID, "13", "3", "OT Head Approval");

        if (RRights_Check == false)
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Approve...');", true);
        }
        if (!EErrFlag)
        {
            string SSQL = "";
            DataTable DT_Check = new DataTable();
            bool ErrFlag = false;
            txtOTHours.Enabled = true;
            Button1.Enabled = true;

            string OTid = e.CommandName.ToString();

            //User Rights Check End

            SSQL = "Select id,OTHrs,TranDate,TokenNo from OTHours where id='" + OTid + "' And Lcode='" + SessionLcode + "' And CCode='" + SessionCcode + "'";
            DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            if (DT_Check.Rows.Count != 0)
            {
                txtOTHours.Text = DT_Check.Rows[0]["OTHrs"].ToString();
                Othrs.Value = DT_Check.Rows[0]["id"].ToString();

                txtOTDate.Text = DT_Check.Rows[0]["TranDate"].ToString();
                txtEmployee_No_Name.SelectedValue = DT_Check.Rows[0]["TokenNo"].ToString();
                txtEmployee_No_Name_SelectedIndexChanged(sender, e);


            }
        }
    }


    protected void btnAdd_Click(object sender, EventArgs e)
    {
        string SSQL = "";
        DataTable DT_Check = new DataTable();
        DataTable DT = new DataTable();
        bool ErrFlag = false;

        if (txtOTDate.Text.ToString() == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select the OT Date...');", true);
        }
        if (txtEmployee_No_Name.SelectedIndex == 0)
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select the Employee Details...');", true);
        }
        if (txtOTHours.Text.ToString() == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter the OT hours...');", true);
        }
        //string OTid = e.CommandName.ToString();

        SSQL = "Select * from OTHours where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "' And TranDate='" + txtOTDate.Text + "' ";
        SSQL = SSQL + " And TokenNo='" + txtEmpNo_Hide.Value + "'";

        DT = objdata.RptEmployeeMultipleDetails(SSQL);
        if (Convert.ToDecimal(txtOTHours.Text) > Convert.ToDecimal(DT.Rows[0]["OTHrs"]))
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('OT hours is Higher Then Present OT Hours...');", true);
        }

        if (!ErrFlag)
        {
            if (txtOTHours.Text.ToString() == "0" || txtOTHours.Text.ToString() == "0.0" || txtOTHours.Text.ToString() == "0.00")
            {
                SSQL = "Delete from OTHours where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "' And TranDate='" + txtOTDate.Text + "' And TokenNo='" + txtEmpNo_Hide.Value + "'";
                DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('OT hours Deleted...');", true);
            }
            else
            {
                string Time_IN_Date_Merge = "";
                DateTime ShiftdateEndIN_Check = new DateTime();
                DateTime ShiftdateEndIN_Check1 = new DateTime();
                string Out_Time_Check = "";
                string Out_Time_Date_Check = "";
                string Serail_No = "";
                SSQL = "Select * from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                SSQL = SSQL + " And ShiftDesc = '" + txtShift.Text + "'";
                DataTable DT_C = new DataTable();
                DT_C = objdata.RptEmployeeMultipleDetails(SSQL);
                if (DT_C.Rows.Count != 0)
                {
                    Time_IN_Date_Merge = Convert.ToDateTime(txtOTDate.Text).AddDays(Convert.ToDouble(DT_C.Rows[0]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + DT_C.Rows[0]["EndTime"].ToString();
                    ShiftdateEndIN_Check = Convert.ToDateTime(Time_IN_Date_Merge);
                    ShiftdateEndIN_Check1 = Convert.ToDateTime(Time_IN_Date_Merge);
                    ShiftdateEndIN_Check = ShiftdateEndIN_Check.AddHours(Convert.ToDouble(txtOTHours.Text));
                    ShiftdateEndIN_Check1 = ShiftdateEndIN_Check;
                    Out_Time_Check = String.Format("{0:hh:mm tt}", ShiftdateEndIN_Check);

                    Out_Time_Date_Check = ShiftdateEndIN_Check.ToString();
                    Out_Time_Date_Check = Convert.ToDateTime(Out_Time_Date_Check).ToString("dd/MM/yyyy") + " " + Out_Time_Check;

                    //get serail no 
                    SSQL = "Select Top 1 IPAddress from LogTime_OUT where MachineID='" + txtEmployee_No_Name.SelectedValue + "' and CompCode='" + SessionCcode + "' ";
                    SSQL = SSQL + " And LocCode='" + SessionLcode + "'";
                    DT_C = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_C.Rows.Count != 0)
                    {
                        Serail_No = DT_C.Rows[0]["IPAddress"].ToString();
                    }

                    SSQL = "delete from LogTime_Out where MachineID='" + txtEmployee_No_Name.SelectedValue + "' and CompCode='" + SessionCcode + "' and ";
                    SSQL = SSQL + " LocCode='" + SessionLcode + "' and TimeOut >='" + Convert.ToDateTime(ShiftdateEndIN_Check).ToString("yyyy/MM/dd HH:mm:ss") + "' ";
                    SSQL = SSQL + " and CONVERT(date,Timeout,103) = CONVERT(date,'" + txtOTDate.Text + "',103)";

                    objdata.RptEmployeeMultipleDetails(SSQL);

                    SSQL = "insert into LogTime_Out(CompCode,LocCode,IPAddress,MachineID,TimeOUT)values('" + SessionCcode + "','" + SessionLcode + "','" + Serail_No + "',";
                    SSQL = SSQL + " '" + txtEmployee_No_Name.SelectedValue + "','" + Convert.ToDateTime(ShiftdateEndIN_Check).ToString("yyyy/MM/dd HH:mm:ss") + "')";

                    objdata.RptEmployeeMultipleDetails(SSQL);

                    SSQL = "Delete from LogTime_Days where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Attn_Date_Str='" + txtOTDate.Text + "' ";
                    SSQL = SSQL + " And ExistingCode='" + txtEmployee_No_Name.SelectedValue + "'";

                    objdata.RptEmployeeMultipleDetails(SSQL);

                    //Get_Working_Days_Save_DB(txtEmployee_No_Name.SelectedValue, txtOTDate.Text, ShiftdateEndIN_Check.ToString("dd/MM/yyyy"));

                    TransactionNoGenerate Conversion_Fun = new TransactionNoGenerate();

                    Conversion_Fun.Get_Working_Days_Save_DB(SessionCcode, SessionLcode, SessionUserName, txtEmployee_No_Name.SelectedValue, txtOTDate.Text, ShiftdateEndIN_Check.ToString("dd/MM/yyyy"), "Manual");
                }

                //User Rights Check End

                SSQL = "Select * from OTHours where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "' And TranDate='" + txtOTDate.Text + "' ";
                SSQL = SSQL + " And TokenNo='" + txtEmpNo_Hide.Value + "'";

                DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_Check.Rows.Count != 0)
                {
                    string ID_Get = DT_Check.Rows[0]["id"].ToString();

                    SSQL = "Select A.TimeIN,A.TimeOUT from LogTime_Days A";
                    SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And A.Attn_Date_Str='" + txtOTDate.Text + "'";
                    SSQL = SSQL + " And A.ExistingCode='" + txtEmpNo_Hide.Value + "'";

                    DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_Check.Rows.Count != 0)
                    {
                        SSQL = "Update OTHours set OTHrs='" + txtOTHours.Text + "',InTime='" + DT_Check.Rows[0]["TimeIN"].ToString() + "',";
                        SSQL = SSQL + " OutTime ='" + DT_Check.Rows[0]["TimeOUT"].ToString() + "',CreateOn=GetDate(),CreateBy='" + SessionUserName + "',  ";
                        SSQL = SSQL + " Update_Status='OT Edit' where id='" + ID_Get + "' And Lcode='" + SessionLcode + "' And CCode='" + SessionCcode + "' ";

                        objdata.RptEmployeeMultipleDetails(SSQL);
                    }

                }
                else
                {
                    SSQL = "Select A.FirstName,A.DeptName,A.ExistingCode,A.TimeIN,A.TimeOUT,A.Attn_Date_Str,B.SubSection_Name from LogTime_Days A";
                    SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode";
                    SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And A.Attn_Date_Str='" + txtOTDate.Text + "'";
                    SSQL = SSQL + " And A.ExistingCode='" + txtEmpNo_Hide.Value + "'";
                    SSQL = SSQL + " And B.CompCode='" + SessionCcode + "' and B.LocCode='" + SessionLcode + "' And B.ExistingCode='" + txtEmpNo_Hide.Value + "'";
                    DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_Check.Rows.Count != 0)
                    {
                        SSQL = "Insert into OTHours(EmpName,Dept,TokenNo,InTime,OutTime,OTHrs,TranDate,Status,CCode,LCode,Subsection) Values('" + DT_Check.Rows[0]["FirstName"].ToString() + "',";
                        SSQL = SSQL + " '" + DT_Check.Rows[0]["DeptName"].ToString() + "','" + DT_Check.Rows[0]["ExistingCode"].ToString() + "','" + DT_Check.Rows[0]["TimeIN"].ToString() + "',";
                        SSQL = SSQL + " '" + DT_Check.Rows[0]["TimeOUT"].ToString() + "','" + txtOTHours.Text + "','" + DT_Check.Rows[0]["Attn_Date_Str"].ToString() + "','0','" + SessionCcode + "','" + SessionLcode + "',";
                        SSQL = SSQL + " '" + DT_Check.Rows[0]["SubSection_Name"].ToString() + "')";
                        objdata.RptEmployeeMultipleDetails(SSQL);
                    }
                }
                ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('OT hours updated...');", true);
            }

        }
        Shift_And_Time_Display();
        Load_Data();
        txtOTHours.Text = "";
        txtShift.Text = "";
        txtInTime.Text = "";
        txtOutTime.Text = "";
        txtMultiIn.Text = "";
        txtMultiOut.Text = "";


        //txtOTHours.Enabled = false;
        //Button1.Enabled = false;
    }
    private void Get_OTApprove_REPORT()
    {
        bool ErrFlag = false;
        string Employee_Table = "";
        string SSQL = "";


        SSQL = " Select  Empname as EmployeeName,Dept as Department,SubSection, TokenNo as TokenNo, InTime, OutTime, isnull(Sum(cast(OTHrs as decimal(18,2))),0) as OTHrs,TranDate as Date from OTHours where trandate = '" + txtDate.Text + "' and status = '3' and CCode = '" + SessionCcode + "' and LCode = '" + SessionLcode + "'";
        SSQL = SSQL + " group by Empname,Dept,SubSection,TokenNo,InTime,OutTime,OTHrs,TranDate ";
        DataTable dt_ = new DataTable();
        dt_ = objdata.RptEmployeeMultipleDetails(SSQL);
        if (dt_.Rows.Count > 0)
        {
            DataTable dt_Cat = new DataTable();
            SSQL = "";
            SSQL = SSQL + "Select Cname,Location,Address1,Address2,Location,Pincode from AdminRights where Ccode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
            //dt = objdata.RptEmployeeMultipleDetails(SSQL);
            dt_Cat = objdata.RptEmployeeMultipleDetails(SSQL);

            if (dt_Cat.Rows.Count > 0)
            {
                CmpName = dt_Cat.Rows[0]["Cname"].ToString();
                Cmpaddress = (dt_Cat.Rows[0]["Location"].ToString());
            }

            grid.DataSource = dt_;
            grid.DataBind();
            string attachment = "attachment;filename=OTHours.xls";
            Response.ClearContent();
            Response.AddHeader("content-disposition", attachment);
            Response.ContentType = "application/ms-excel";
            grid.HeaderStyle.Font.Bold = true;
            System.IO.StringWriter stw = new System.IO.StringWriter();
            HtmlTextWriter htextw = new HtmlTextWriter(stw);
            grid.RenderControl(htextw);
            Response.Write("<table>");
            Response.Write("<tr Font-Bold='true' align='center'>");
            Response.Write("<td colspan='5'>");
            Response.Write("<a style=\"font-weight:bold\">" + CmpName + "</a>");
            Response.Write("--");
            Response.Write("<a style=\"font-weight:bold\">" + Cmpaddress + "</a>");
            Response.Write("</td>");
            Response.Write("</tr>");
            Response.Write("<tr Font-Bold='true' align='center'>");
            Response.Write("<td colspan='5'>");
            Response.Write("<a style=\"font-weight:bold\">OT Hours Report--" + dt_.Rows[0]["Date"] + "</a>");

            Response.Write("</td>");
            Response.Write("</tr>");

            Response.Write("</table>");
            Response.Write(stw.ToString());
            Response.End();
            Response.Clear();
        }
        else
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('No Records Found');", true);
        }
    }
    protected void btnView_Click(object sender, EventArgs e)
    {

        Get_OTApprove_REPORT();
    }

    protected void btnDayBetween_Click(object sender, EventArgs e)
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

        date1 = Convert.ToDateTime(txtDate.Text);
        string dat = txtToDate.Text;
        Date2 = Convert.ToDateTime(dat);

        DateTime SSQL_Date_Check = new DateTime();
        DateTime DOJ_Date_Check_Emp = new DateTime();

        int daycount = (int)((Date2 - date1).TotalDays);
        int daysAdded = 0;
        string SSQL_header = "";
        string SSQL_Pivot = "";
        while (daycount >= 0)
        {
            DateTime dayy = Convert.ToDateTime(date1.AddDays(daysAdded).ToShortDateString());
            //string day1=string.Format("{MM/dd/yyyy}",date1.AddDays(daysAdded));

            AutoDTable.Columns.Add(Convert.ToString(dayy.Day.ToString()));

            if (daysAdded == 0)
            {
                SSQL_header = "isnull([" + dayy.Day.ToString() + "],'A') as [" + dayy.Day.ToString() + "]";
                SSQL_Pivot = "[" + dayy.Day.ToString() + "]";
            }
            else
            {
                SSQL_header = SSQL_header + ",isnull([" + dayy.Day.ToString() + "],'A') as [" + dayy.Day.ToString() + "]";
                SSQL_Pivot = SSQL_Pivot + ",[" + dayy.Day.ToString() + "]";
            }
            daycount -= 1;
            daysAdded += 1;
        }

        AutoDTable.Columns.Add("Total_Hours");

        string SSQL = "";

        SSQL = "Select DeptName,MachineID,ExistingCode,FirstName,DOJ,WeekOff," + SSQL_header + " from ( ";
        SSQL = SSQL + " Select EM.DeptName,EM.MachineID,EM.ExistingCode,EM.FirstName,EM.DOJ,EM.WeekOff,DATENAME(dd, Attn_Date) as Day_V, ";
        SSQL = SSQL + " (Case when EM.DOJ > LD.Attn_Date then '' when Datename(weekday,LD.Attn_Date)=EM.WeekOff then (CASE WHEN LD.Present = 1.0 THEN '0' WHEN LD.Present = 0.5 THEN '0' else '0' End) ";
        SSQL = SSQL + " else (CASE WHEN LD.Present = 1.0 THEN '0' WHEN LD.Present = 0.5 THEN '0' else '0' End) end) as Presents ";
        SSQL = SSQL + " from LogTime_Days LD inner join " + TableName + " EM on EM.LocCode=LD.LocCode And EM.CompCode=LD.CompCode And EM.ExistingCode=LD.ExistingCode ";
        SSQL = SSQL + " where LD.LocCode='" + SessionLcode + "' ";
        SSQL = SSQL + " And CONVERT(datetime,LD.Attn_Date,103) >= CONVERT(datetime,'" + txtDate.Text + "',103) ";
        SSQL = SSQL + " And CONVERT(datetime,LD.Attn_Date,103) <= CONVERT(datetime,'" + txtToDate.Text + "',103) ";
        if (TokenNo != "")
        {
            //SSQL = SSQL + " And LD.ExistingCode='" + TokenNo + "' And EM.ExistingCode='" + TokenNo + "'";
        }
        if (WagesType != "-Select-")
        {
            //SSQL = SSQL + " And EM.Wages='" + WagesType + "'";
            //SSQL = SSQL + " And LD.Wages='" + WagesType + "'";
        }
        if (Division != "-Select-")
        {
            //SSQL = SSQL + " And EM.Division = '" + Division + "'";
        }
        SSQL = SSQL + " And EM.LocCode='" + SessionLcode + "') as CV ";
        SSQL = SSQL + " pivot (max (Presents) for Day_V in (" + SSQL_Pivot + ")) as AvgIncomePerDay ";
        SSQL = SSQL + " order by ExistingCode Asc";
        dt = objdata.RptEmployeeMultipleDetails(SSQL);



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
                if (DOJ_Date_Str != "")
                {
                    SSQL_Date_Check = Convert.ToDateTime(dayy.Date.ToString());
                    DOJ_Date_Check_Emp = Convert.ToDateTime(DOJ_Date_Str.ToString());
                    if (DOJ_Date_Check_Emp <= SSQL_Date_Check)
                    {
                        //AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString();
                        //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "X") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "X" + "</b></span>"; }
                        //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "H") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:black><b>" + "H" + "</b></span>"; }
                        //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "A")
                        //{
                        // Check Leave,Permission and OD
                        DataTable dt_leave = new DataTable();
                        SSQL = " select * from  OTHours where TokenNo='" + dt.Rows[i]["ExistingCode"] + "' and CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "' and Status='3'";
                        SSQL = SSQL + " And convert(datetime, TranDate,103)=Convert(datetime,'" + dayy + "',103)";
                        dt_leave = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (dt_leave.Rows.Count != 0)
                        {
                            AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + dt_leave.Rows[0]["OTHrs"] + "</b></span>";
                        }
                        else
                        {

                            AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:Black><b>" + "0" + "</b></span>";

                        }
                        //}
                        //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/X") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "WH/X" + "</b></span>"; }
                        //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/H") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "WH/H" + "</b></span>"; }
                        //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/A") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "WH/A" + "</b></span>"; }

                    }
                    else
                    {
                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "";
                    }
                }
                else
                {
                    //AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString();
                    //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "X") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "X" + "</b></span>"; }
                    //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "H") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:black><b>" + "H" + "</b></span>"; }
                    //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "A") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "A" + "</b></span>"; }
                    //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/X") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "WH/X" + "</b></span>"; }
                    //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/H") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "WH/H" + "</b></span>"; }
                    //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/A") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "WH/A" + "</b></span>"; }
                }

                daycount -= 1;
                daysAdded += 1;
            }
            //Get Total Days
            SSQL = "Select isnull(sum(cast(OTHrs as decimal(18,2))),0) as Total_Hours from OTHours where TokenNo='" + dt.Rows[i]["ExistingCode"].ToString() + "' and CCode='" + SessionCcode + "'";
            SSQL = SSQL + " And LCode='" + SessionLcode + "' and Status='3'";
            SSQL = SSQL + " And CONVERT(datetime,TranDate,103) between CONVERT(datetime,'" + txtDate.Text + "',103) and CONVERT(datetime,'" + txtToDate.Text + "',103) ";
            //SSQL = SSQL + " And CONVERT(datetime,Attn_Date,103) <= CONVERT(datetime,'" + ToDate + "',103) ";
            dt1 = objdata.RptEmployeeMultipleDetails(SSQL);
            if (dt1.Rows.Count != 0)
            {
                AutoDTable.Rows[DT_Row]["Total_Hours"] = dt1.Rows[0]["Total_Hours"].ToString();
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
            string attachment = "attachment;filename=OT DAYS BETWEEN DATES.xls";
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
            Response.Write("<a style=\"font-weight:bold\">OT DAYS BETWEEN DATES REPORT -" + Session["Lcode"].ToString() + "-" + txtDate.Text + "-" + txtToDate.Text + "</a>");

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

    protected void BtnMail_Sent_Click(object sender, EventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;

        RRights_Check = CommonClass_Function.ApproveRights_Check(SessionCcode, SessionLcode, SessionUserID, "13", "3", "OT Head Approval");

        if (RRights_Check == false)
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Approve...');", true);
        }
        if (!EErrFlag)
        {

            bool Mail_Checking = false;
            DataTable DT_RPT = new DataTable();
            DT_RPT = (DataTable)ViewState["ItemTable"];
            string SSQL = "";

            try
            {
                for (int i = 0; i < Repeater1.Items.Count; i++)
                {
                    CheckBox chk = (CheckBox)Repeater1.Items[i].FindControl("ChkPay_Select");
                    if (chk.Checked == true)
                    {
                        //Update
                        if (DT_RPT.Rows[i]["TokenNo"].ToString() != "")
                        {

                            string ID_No_Str = DT_RPT.Rows[i]["id"].ToString();
                            //User Rights Check End

                            SSQL = "Update OTHours set Status='4' where id='" + ID_No_Str + "' And Lcode='" + SessionLcode + "' And CCode='" + SessionCcode + "'";
                            objdata.RptEmployeeMultipleDetails(SSQL);
                            // Mail_Sendting_Single_Employee(ID_No_Str);
                            Mail_Checking = true;
                        }
                    }

                }
                btnSearch_Click(sender, e);
                ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "script", "ProgressBarHide();", true);
                if (Mail_Checking == true)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Rejected Successfully...');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Not Rejected...');", true);
                }
            }
            catch (Exception ex)
            {
                string Error_msg = ex.Message.ToString();
                //ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "script", "ProgressBarHide();", true);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert(' Failed..." + Error_msg + "');", true);
                //System.Windows.Forms.MessageBox.Show("Please Upload Correct File Format", "Altius InfoSystems", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
            }
        }
    }

    protected void Approve_Sent_Click(object sender, EventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;

        RRights_Check = CommonClass_Function.ApproveRights_Check(SessionCcode, SessionLcode, SessionUserID, "13", "3", "OT Head Approval");

        if (RRights_Check == false)
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Approve...');", true);
        }
        if (!EErrFlag)
        {
            bool Mail_Checking = false;
            DataTable DT_RPT = new DataTable();
            DT_RPT = (DataTable)ViewState["ItemTable"];
            string SSQL = "";

            try
            {
                for (int i = 0; i < Repeater1.Items.Count; i++)
                {
                    CheckBox chk = (CheckBox)Repeater1.Items[i].FindControl("ChkPay_Select");
                    if (chk.Checked == true)
                    {
                        //Update
                        if (DT_RPT.Rows[i]["TokenNo"].ToString() != "")
                        {

                            string ID_No_Str = DT_RPT.Rows[i]["id"].ToString();


                            //User Rights Check End
                            //SSQL = "Update OTHours set Status='1' where id='" + ID_No_Str + "' And Lcode='" + SessionLcode + "' ";
                            //SSQL = SSQL + " And CCode='" + SessionCcode + "'";
                            //objdata.RptEmployeeMultipleDetails(SSQL);
                            //Mail_Sendting_Single_Employee(ID_No_Str);

                            OT_Approval_Time_Change_Call(ID_No_Str);

                            Mail_Checking = true;
                        }
                    }

                }
                btnSearch_Click(sender, e);
                // ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "script", "ProgressBarHide();", true);
                if (Mail_Checking == true)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert(' Approved Successfully...');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert(' No Approved...');", true);
                }
            }
            catch (Exception ex)
            {
                string Error_msg = ex.Message.ToString();
                //ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "script", "ProgressBarHide();", true);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert(' Faild..." + Error_msg + "');", true);
                //System.Windows.Forms.MessageBox.Show("Please Upload Correct File Format", "Altius InfoSystems", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
            }
        }

    }
    protected void ChkSelect_ALL_CheckedChanged(object sender, EventArgs e)
    {
        for (int i = 0; i < Repeater1.Items.Count; i++)
        {
            if (ChkSelect_ALL.Checked == true)
            {
                ((CheckBox)Repeater1.Items[i].FindControl("ChkPay_Select")).Checked = true;
            }
            else
            {
                ((CheckBox)Repeater1.Items[i].FindControl("ChkPay_Select")).Checked = false;
            }

        }
    }
    protected void unload(object sender, EventArgs e)
    {
        for (int i = 0; i < Repeater1.Items.Count; i++)
        {
            ((CheckBox)Repeater1.Items[i].FindControl("ChkPay_Select")).Checked = ChkSelect_ALL.Checked;

        }
        ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "script", "ProgressBarHide();", true);

    }
    private void Mail_Sendting_Single_Employee(string AutoID)
    {
        //mail code start
        //Get Mail Address
        string SSQL = "";
        string To_Address = "";
        string CC_Address = "";
        string BCC_Address = "";
        string From_Mail_Add = "";
        string From_Mail_Password = "";
        string Mail_Subject = "";
        string Token_No_Str = "";
        string Fromdate = "";
        String Todate = "";
        string FromTime = "";
        string ToTime = "";
        String LeaveType = "";
        string Status = "";
        DataTable DT_Mail = new DataTable();
        DataTable DT = new DataTable();

        //Get From Address And Password 
        From_Mail_Add = "aatm2005@gmail.com";
        From_Mail_Password = "Altius@2005";

        SSQL = "Select * from AA_HR_Mail_Det";
        DT_Mail = objdata.RptEmployeeMultipleDetails(SSQL);
        if (DT_Mail.Rows.Count != 0)
        {
            From_Mail_Add = DT_Mail.Rows[0]["Mail_ID"].ToString();
            From_Mail_Password = DT_Mail.Rows[0]["Mail_Password"].ToString();

        }

        SSQL = "select TokenNo,OTHrs,TranDate,Status from OTHours where id='" + AutoID + "' and CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
        DT = objdata.RptEmployeeMultipleDetails(SSQL);

        Token_No_Str = DT.Rows[0]["TokenNo"].ToString();
        Fromdate = DT.Rows[0]["TranDate"].ToString();
        Status = DT.Rows[0]["Status"].ToString();

        if (Status == "3")
        {
            Mail_Subject = "Your OT On: " + Fromdate + " is Approved by Level 3";
        }
        else
        {
            Mail_Subject = "Your OT On: " + Fromdate + " is Rejected by Level 3";
        }

        SSQL = "Select Mail_ID from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        SSQL = SSQL + " And ExistingCode='" + Token_No_Str + "'";
        DT_Mail = objdata.RptEmployeeMultipleDetails(SSQL);
        if (DT_Mail.Rows.Count != 0)
        {
            To_Address = DT_Mail.Rows[0]["Mail_ID"].ToString();

        }
        if (To_Address != "")
        {
            System.Net.Mail.MailMessage message = new System.Net.Mail.MailMessage();

            //message.To.Add(To_Address);
            message.To.Add(To_Address);
            //if (CC_Address != "") { message.CC.Add(CC_Address); }
            //message.Bcc.Add(BCC_Address);
            message.Subject = "Leave/Permission/OD Details";
            message.From = new System.Net.Mail.MailAddress("Leave/Permission/OD Report<" + From_Mail_Add + "> ", "REPORT");
            message.Body = Mail_Subject;
            //message.Attachments.Add(new Attachment("test.pdf", "application/pdf"));
            //Attach_File_Name = "PaySlip_Reports_" + str_month.ToString() + "_" + YR.ToString();
            //Attach_File_Name = Attach_File_Name + "_" + Token_No_Str.ToString() + ".pdf";

            //message.Attachments.Add(new Attachment(new MemoryStream(MergeReports(All_Module_Report_files_Add).ToArray()), Attach_File_Name));

            message.IsBodyHtml = false;
            SmtpClient smtp = new SmtpClient();
            smtp.Host = "smtp.gmail.com";   // We use gmail as our smtp client
            smtp.Port = 587;
            smtp.EnableSsl = true;
            smtp.UseDefaultCredentials = true;
            smtp.Credentials = new System.Net.NetworkCredential(From_Mail_Add, From_Mail_Password);
            smtp.Send(message);
            message.Attachments.Dispose();
            //Mail Code End

        }

        //Response.End();

    }

    protected void txtEmployee_No_Name_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (txtEmployee_No_Name.SelectedIndex != 0)
            {
                string EmpNo = txtEmployee_No_Name.SelectedValue;
                string SSQL = "";
                DataTable DT = new DataTable();
                SSQL = "Select * from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                SSQL = SSQL + " And ExistingCode='" + EmpNo + "'";
                DT = objdata.RptEmployeeMultipleDetails(SSQL);
                if (DT.Rows.Count != 0)
                {

                    txtEmpNo_Hide.Value = DT.Rows[0]["EmpNo"].ToString();
                    txtEmpName.Value = DT.Rows[0]["FirstName"].ToString();
                    Shift_And_Time_Display();
                    Load_Data();
                }
                else
                {
                    txtEmpNo_Hide.Value = "";
                    txtEmpName.Value = "";
                }
            }
            else
            {
                txtEmpNo_Hide.Value = "";
                txtEmpName.Value = "";
            }
        }
        catch (Exception ex)
        {

        }
    }

    public void Drop_EmpCode()
    {
        DataTable dt = new DataTable();

        string SSQL;
        txtEmployee_No_Name.Items.Clear();

        SSQL = "";
        SSQL = "Select ExistingCode +'->'+ FirstName As EmpName,ExistingCode From Employee_Mst";
        SSQL = SSQL + " Where CompCode='" + SessionCcode + "'";
        SSQL = SSQL + " and LocCode='" + SessionLcode + "' And IsActive='Yes' And OTEligible='Yes'";
        SSQL = SSQL + " Order By ExistingCode";
        dt = objdata.RptEmployeeMultipleDetails(SSQL);

        txtEmployee_No_Name.DataSource = dt;
        DataRow dr = dt.NewRow();
        dr["EmpName"] = "-Select-";
        dr["ExistingCode"] = "-Select-";
        dt.Rows.InsertAt(dr, 0);
        txtEmployee_No_Name.DataTextField = "EmpName";
        txtEmployee_No_Name.DataValueField = "ExistingCode";
        txtEmployee_No_Name.DataBind();
    }

    private void Shift_And_Time_Display()
    {
        string SSQL = "";
        DataTable DT_H = new DataTable();

        SSQL = "Select Shift,Format(Convert(datetime,TimeIN,103),'HH:mm') As TimeIN,Format(Convert(datetime,TimeOUT,103),'HH:mm') As TimeOUT,Multi_IN,Multi_OUT from LogTime_Days where ExistingCode='" + txtEmployee_No_Name.SelectedValue + "'";
        SSQL = SSQL + " And Attn_Date_Str='" + txtOTDate.Text + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        DT_H = objdata.RptEmployeeMultipleDetails(SSQL);
        if (DT_H.Rows.Count != 0)
        {
            txtShift.Text = DT_H.Rows[0]["Shift"].ToString();
            txtInTime.Text = DT_H.Rows[0]["TimeIN"].ToString();
            txtOutTime.Text = DT_H.Rows[0]["TimeOUT"].ToString();
            txtMultiIn.Text = DT_H.Rows[0]["Multi_IN"].ToString();
            txtMultiOut.Text = DT_H.Rows[0]["Multi_OUT"].ToString();
        }
    }

    protected void txtOTDate_Click(object sender, EventArgs e)
    {
        Shift_And_Time_Display();
    }

    public void Get_Working_Days_Save_DB_OLD_ONE(string Get_Machine_ID, string Get_Punching_Date1, string Get_Punching_Date2)
    {
        try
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

            string SSQL = "";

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

                    SSQL = " Select * from Employee_Mst where MachineID='" + MachineID1 + "' and  CompCode='" + SessionCcode + "' ";
                    SSQL = SSQL + " and LocCode='" + SessionLcode + "' ";

                    DS_WH = objdata.RptEmployeeMultipleDetails(SSQL);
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

                        SSQL = "Select Top 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";
                        mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                        //check with Previous Day Shift3
                        SSQL = "Select Top 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Previous_Date).ToString("yyyy/MM/dd") + " " + "23:30' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:45' Order by TimeIN ASC";
                        mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (mLocalDS.Rows.Count != 0)
                        {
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

                        ///Shift Check And Out SSQL Change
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
                            SSQL = "Select Top 1 TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "06:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "04:00' Order by TimeOUT Desc";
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

                        //                //IN Time SSQL Update
                        //                string SSQLs = "";
                        //                SSQLs = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'" +
                        //                " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                        //                mLocalDS = objdata.RptEmployeeMultipleDetails(SSQLs);

                        //                if (Final_Shift.ToUpper() == "SHIFT2")
                        //                {
                        //                    SSQLs = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                        //                    " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "13:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "03:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                        //                }
                        //                else
                        //                {
                        //                    SSQLs = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                        //                            " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "17:40' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";

                        //                }
                        //                mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQLs);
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
                            SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Previous_Date).ToString("yyyy/MM/dd") + " " + "23:30' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:45' Order by TimeIN ASC";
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


                            DT_MUL_IN = objdata.RptEmployeeMultipleDetails(SSQL);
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
                                SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "06:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "04:00' Order by TimeOUT Asc";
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
                            if (SessionLcode.ToString().ToUpper() == "PRECOT - H".ToString().ToUpper())
                            {
                                Calculate_Attd_Work_Time_half = 3.0;
                                Calculate_Attd_Work_Time = 5.49;
                            }
                            else
                            {
                                Calculate_Attd_Work_Time_half = 4.0;
                                Calculate_Attd_Work_Time = 7.0;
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
                                    //SSQL = SSQL + " And ShiftDesc like '%SHIFT%'";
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

                                Final_Hours1 = ((Convert.ToDecimal(Hrs_Str1) - Convert.ToDecimal(8)) + Convert.ToDecimal(Minus_Add1)).ToString();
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

                        SSQL = "Select * from  Leave_Register_Mst where EmpNo = '" + Machine_ID_Str + "' and CompCode = '" + SessionCcode + "' and LocCode = '" + SessionLcode + "' and LeaveStatus = '3'";
                        SSQL += " And Convert(datetime,'" + Convert.ToDateTime(Date_Value_Str).ToString("dd/MM/yyyy") + "',103) between convert(datetime, FromDate,103) and convert(datetime, ToDate,103)";
                        DataTable dt_leave = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (dt_leave.Rows.Count > 0)
                        {
                            Attn_Status = dt_leave.Rows[0]["LOP"].ToString();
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
                            else
                            {
                                Attn_Status = "OD";
                            }
                        }

                        SSQL = "Select * from MstPermission where EmpNo = '" + Machine_ID_Str + "' and Convert(date,FDate,103)=CONVERT(Datetime,'" + Date_Value_Str + "',103)";
                        SSQL = SSQL + " and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and Status='3'";

                        DataTable DT_P = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (DT_P.Rows.Count > 0)
                        {
                            Attn_Status = "P";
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


                        //SSQL = "Delete from LogTime_Days where MachineID='" + Get_Machine_ID + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Attn_Date_Str='" + Date_Value_Str + "'";
                        //objdata.RptEmployeeMultipleDetails(SSQL);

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
                        SSQL = SSQL + "TimeIN,TimeOUT,Total_Hrs1,TypeName,Present_Absent,Division,Multi_IN,Multi_OUT,OT_Hrs,LateIN,EarlyOUT,Attn_Status,EntryStatus,ShiftOffStatus)";
                        SSQL = SSQL + " Values('" + SessionCcode + "','" + SessionLcode + "','" + Get_Machine_ID + "','" + Emp_DS.Rows[intRow]["ExistingCode"] + "',";
                        SSQL = SSQL + "'" + Emp_DS.Rows[intRow]["FirstName"] + "','" + Emp_DS.Rows[intRow]["LastName"] + "',";
                        SSQL = SSQL + "'" + Emp_DS.Rows[intRow]["DeptName"] + "','" + Emp_DS.Rows[intRow]["Designation"] + "',";
                        SSQL = SSQL + "'" + Emp_DS.Rows[intRow]["DOJ"] + "','" + Emp_DS.Rows[intRow]["Wages"] + "','" + Present_Count + "','" + Check_Week_Off_DOJ + "',";
                        SSQL = SSQL + "'" + Month_WH_Count + "','" + Present_WH_Count + "','" + Employee_Shift_Name_DB + "','" + time_Check_dbl + "','" + Date_Value_Str + "','" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + "',";
                        SSQL = SSQL + "'" + INTime + "','" + OUTTime + "','" + Emp_Total_Work_Time_1 + "','" + ShiftType + "','" + Pre_Abs + "','" + Emp_DS.Rows[intRow]["Division"].ToString() + "','" + Multi_IN_Store + "','" + Multi_OUT_Store + "','" + OT_Hrs_Save + "','" + LateIN + "','" + EarlyOUT + "',";
                        SSQL = SSQL + "'" + Attn_Status + "','Automatic','" + Shift_Off_Status + "')";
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
            //lblDwnCmpltd.Text = ex.Message.ToString();
            //ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "script", "ProgressBarHide();", true);
        }
    }

    public void Get_Working_Days_Save_DB_09082023(string Get_Machine_ID, string Get_Punching_Date1, string Get_Punching_Date2)
    {
        try
        {
            long Random_No_Fixed = 1;
            DateTime Date1 = Convert.ToDateTime(Get_Punching_Date1);
            DateTime Date2 = Convert.ToDateTime(Get_Punching_Date2);

            string SSQL = "";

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

                        ///Shift Check And Out SSQL Change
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

                        //                //IN Time SSQL Update
                        //                string SSQLs = "";
                        //                SSQLs = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'" +
                        //                " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                        //                mLocalDS = objdata.RptEmployeeMultipleDetails(SSQLs);

                        //                if (Final_Shift.ToUpper() == "SHIFT2")
                        //                {
                        //                    SSQLs = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                        //                    " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "13:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "03:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                        //                }
                        //                else
                        //                {
                        //                    SSQLs = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                        //                            " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "17:40' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";

                        //                }
                        //                mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQLs);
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

    public static string GetRandom(int Min, int Max)
    {
        System.Random Generator = new System.Random();

        return Generator.Next(Min, Max).ToString();
    }

    protected void btnDayWiseOTBtw_Click(object sender, EventArgs e)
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

            if (txtDate.Text != "" && txtToDate.Text != "")
            {
                SSQL = SSQL + " And Convert(Date,TranDate,105)>= Convert(Date,'" + txtDate.Text + "',105) ";
                SSQL = SSQL + " And Convert(Date,TranDate,105)<= Convert(Date,'" + txtToDate.Text + "',105)";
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
                Response.Write("<a style=\"font-weight:bold\">PRECOT</a>");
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

                if (txtDate.Text != "" && txtToDate.Text != "")
                {
                    Response.Write("<tr Font-Bold='true' align='center'>");
                    Response.Write("<td colspan='" + Convert.ToInt32(daycolspan + 8) + "'>");
                    Response.Write("<a style=\"font-weight:bold\"> Date Range: " + txtDate.Text + " To " + txtToDate.Text + "</a>");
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


    protected void OT_Approval_Time_Change_Call(string Employee_OT_ID)
    {

        try
        {
            bool EErrFlag = false;
            bool RRights_Check = false;

            string SSQL = "";
            DataTable DT_Check = new DataTable();
            bool ErrFlag = false;

            string OTid = Employee_OT_ID;

            DataTable DT = new DataTable();

            SSQL = "Select * from OTHours where CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "' and id='" + OTid + "'";

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT.Rows.Count > 0)
            {

                if (DT.Rows[0]["Update_Status"].ToString() == "OT Bulk Upload")
                {
                    string Time_IN_Date_Merge = "";
                    DateTime ShiftdateEndIN_Check = new DateTime();
                    DateTime ShiftdateEndIN_Check1 = new DateTime();
                    string Out_Time_Check = "";
                    string Out_Time_Date_Check = "";
                    string Serail_No = "";

                    DataTable DT_Shift = new DataTable();

                    SSQL = " Select StartIN_Days,EndIN_Days from Shift_Mst Where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " and ShiftDesc='" + DT.Rows[0]["ShiftName"].ToString() + "' ";

                    DT_Shift = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_Shift.Rows.Count > 0)
                    {
                        Time_IN_Date_Merge = Convert.ToDateTime(DT.Rows[0]["TranDate"].ToString()).AddDays(Convert.ToDouble(DT_Shift.Rows[0]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + DT.Rows[0]["OutTime"].ToString();
                        ShiftdateEndIN_Check = Convert.ToDateTime(Time_IN_Date_Merge);
                        ShiftdateEndIN_Check1 = Convert.ToDateTime(Time_IN_Date_Merge);
                        //ShiftdateEndIN_Check = ShiftdateEndIN_Check.AddHours(Convert.ToDouble(txtOTHours.Text));
                        ShiftdateEndIN_Check1 = ShiftdateEndIN_Check;
                        Out_Time_Check = String.Format("{0:hh:mm tt}", ShiftdateEndIN_Check);

                        Out_Time_Date_Check = ShiftdateEndIN_Check.ToString();
                        Out_Time_Date_Check = Convert.ToDateTime(Out_Time_Date_Check).ToString("dd/MM/yyyy") + " " + Out_Time_Check;

                        DataTable DT_C = new DataTable();

                        //get serail no 
                        SSQL = "Select Top 1 IPAddress from LogTime_OUT where MachineID='" + DT.Rows[0]["TokenNo"].ToString() + "' and CompCode='" + SessionCcode + "' ";
                        SSQL = SSQL + " And LocCode='" + SessionLcode + "'";

                        DT_C = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_C.Rows.Count != 0)
                        {
                            Serail_No = DT_C.Rows[0]["IPAddress"].ToString();
                        }

                        SSQL = "delete from LogTime_Out where MachineID='" + DT.Rows[0]["TokenNo"].ToString() + "' and CompCode='" + SessionCcode + "' and ";
                        SSQL = SSQL + " LocCode='" + SessionLcode + "' and TimeOut >='" + Convert.ToDateTime(ShiftdateEndIN_Check).ToString("yyyy/MM/dd HH:mm:ss") + "' ";
                        SSQL = SSQL + " and CONVERT(date,Timeout,103) = CONVERT(date,'" + DT.Rows[0]["TranDate"].ToString() + "',103)";

                        objdata.RptEmployeeMultipleDetails(SSQL);

                        SSQL = "insert into LogTime_Out(CompCode,LocCode,IPAddress,MachineID,TimeOUT)values('" + SessionCcode + "','" + SessionLcode + "','" + Serail_No + "',";
                        SSQL = SSQL + " '" + DT.Rows[0]["TokenNo"].ToString() + "','" + Convert.ToDateTime(ShiftdateEndIN_Check).ToString("yyyy/MM/dd HH:mm:ss") + "')";

                        objdata.RptEmployeeMultipleDetails(SSQL);

                        DataTable Dt_DayAttn = new DataTable();

                        SSQL = "Select * from LogTime_Days where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Attn_Date_Str='" + DT.Rows[0]["TranDate"].ToString() + "' ";
                        SSQL = SSQL + " And ExistingCode='" + DT.Rows[0]["TokenNo"].ToString() + "'";

                        Dt_DayAttn = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (Dt_DayAttn.Rows.Count > 0)
                        {

                            string Attn_Hour = Dt_DayAttn.Rows[0]["Total_Hrs"].ToString();
                            string OT_Hour = DT.Rows[0]["OTHrs"].ToString();

                            string Tot_OTHour = (Convert.ToDecimal(Attn_Hour) + Convert.ToDecimal(OT_Hour)).ToString();

                            SSQL = " Update LogTime_Days set TimeIN='" + DT.Rows[0]["InTime"].ToString() + "',TimeOUT='" + DT.Rows[0]["OutTime"].ToString() + "',";
                            SSQL = SSQL + " Total_Hrs ='" + Tot_OTHour + "' Where CompCode='" + SessionCcode + "' And ";
                            SSQL = SSQL + " LocCode='" + SessionLcode + "' And ExistingCode='" + DT.Rows[0]["TokenNo"].ToString() + "' ";
                            SSQL = SSQL + " And CONVERT(date,Attn_Date,103) >= CONVERT(Date,'" + DT.Rows[0]["TranDate"].ToString() + "',103)";
                            SSQL = SSQL + " And CONVERT(date,Attn_Date,103) <= CONVERT(Date,'" + DT.Rows[0]["TranDate"].ToString() + "',103)";

                            objdata.RptEmployeeMultipleDetails(SSQL);


                            SSQL = "Update OTHours set Status='1' where id='" + OTid + "' And Lcode='" + SessionLcode + "' And CCode='" + SessionCcode + "'";
                            //SSQL = SSQL + " And TransType ='OT' ";

                            DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Input Was Missing');", true);
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Input Was Missing');", true);
                    }
                }
                else
                {
                    SSQL = "Update OTHours set Status='1' where id='" + OTid + "' And Lcode='" + SessionLcode + "' And CCode='" + SessionCcode + "' ";
                    //SSQL = SSQL + " And TransType ='OT' ";

                    DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                }

            }
        }
        catch (Exception ex)
        {

        }
    }
}

