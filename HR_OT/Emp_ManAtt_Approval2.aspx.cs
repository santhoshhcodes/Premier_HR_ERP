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
using System.Text;
using System.Security.Cryptography;
using System.IO;

public partial class HR_OT_OT_Approval : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();
    TransactionNoGenerate CommonClass_Function = new TransactionNoGenerate();
    string SessionCcode;
    string SessionLcode;
    string SessionUserID;
    string SessionUserName;
    string SessionQuotationNo;
    string SessionFinYearCode;
    string SessionFinYearVal;
    bool isPresent = false;
    string SSQL = "";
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
        //SessionFinYearCode = Session["FinYearCode"].ToString();
        //SessionFinYearVal = Session["FinYear"].ToString();

        if (!IsPostBack)
        {
            Page.Title = "CORAL ERP :: OT Approval";

            Load_Department();
            Load_SubSection();
            Initial_Data_Referesh();
            txtDate.Text = DateTime.Now.ToString("01/MM/yyyy");
            txtToDate.Text = DateTime.Now.ToString("dd/MM/yyyy");

            //if (SessionUserID != "Coral")
            //{
            //    txtDept_Select.Enabled = false;
            //    string SSQL = "";
            //    DataTable DT_Check = new DataTable();

            //    SSQL = " Select deptname from employee_mst where Empno='" + SessionUserID + "'and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
            //    DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            //    if (DT_Check.Rows.Count > 0)
            //    {
            //        txtDept_Select.SelectedItem.Text = DT_Check.Rows[0]["deptname"].ToString();
            //    }
            //}


        }

    }
    private void Initial_Data_Referesh()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add(new DataColumn("Trans_ID", typeof(string)));
        dt.Columns.Add(new DataColumn("EmpNo", typeof(string)));
        dt.Columns.Add(new DataColumn("TimeIn", typeof(string)));
        dt.Columns.Add(new DataColumn("TimeOut", typeof(string)));
        dt.Columns.Add(new DataColumn("LogTimeIn", typeof(string)));
        dt.Columns.Add(new DataColumn("LogTimeOut", typeof(string)));
        dt.Columns.Add(new DataColumn("Enter_Date", typeof(string)));
        dt.Columns.Add(new DataColumn("AttnStatus", typeof(string)));
        Repeater1.DataSource = dt;
        Repeater1.DataBind();
        ViewState["ItemTable"] = Repeater1.DataSource;

        //dt = Repeater1.DataSource;
    }
    private void Load_Data()
    {
        string SSQL = "";
        DataTable DT_Check = new DataTable();
        // where Status='0'
        SSQL = "Select B.FirstName,A.AttnDate, A.Trans_ID,A.EmpNo,A.TimeIn,A.TimeOut,A.LogTimeIn,A.LogTimeOut,A.Enter_Date,A.AttnStatus from Emp_ManAttn_Details A inner join Employee_Mst B on B.ExistingCode=A.EmpNo And A.CompCode=B.CompCode";
        //SSQL = SSQL + " where (B.Report_Person_ID='" + SessionUserID + "' or B.Report_Person_ID1='" + SessionUserID + "')";
        SSQL = SSQL + " where A.status='1' and A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
        SSQL = SSQL + " and B.CompCode='" + SessionCcode + "' and B.LocCode='" + SessionLcode + "' ";
        SSQL = SSQL + " And Convert(Datetime,A.Enter_Date,103) >=Convert(Datetime,'" + txtDate.Text + "',103) And Convert(Datetime,A.Enter_Date,103) <=Convert(Datetime,'" + txtToDate.Text + "',103)";
        DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
        Repeater1.DataSource = DT_Check;
        Repeater1.DataBind();
        ViewState["ItemTable"] = Repeater1.DataSource;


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
        Load_Data();
    }

    protected void GridApprovalClick(object sender, CommandEventArgs e)
    {
        string SSQL = "";
        DataTable DT_Check = new DataTable();
        bool ErrFlag = false;
        //string SSQL = "";
        //DataTable DT_Check = new DataTable();
        DataTable DT_Days = new DataTable();
        string Total_Days = "";
        string EmpNo = "";
        //bool ErrFlag = false;
        string msg = "";
        string InDate = "";
        string OutDate = "";
        string Timein = "";
        string TimeOut = "";
        string In_Machine_IP = "";
        string Out_Machine_IP = "";
        DateTime ShiftDate = new DateTime();
        DataTable DT_Shift = new DataTable();

        string OTid = e.CommandArgument.ToString();

        //User Rights Check End 
        SSQL = "Update Emp_ManAttn_Details set Status='2' where Trans_ID='" + OTid + "' And LocCode='" + SessionLcode + "' And CompCode='" + SessionCcode + "'";
        objdata.RptEmployeeMultipleDetails(SSQL);
        //Mail_Sendting_Single_Employee(Token_No_Str);
        //Mail_Checking = true;
        SSQL = "select * from Emp_ManAttn_Details where Trans_ID='" + OTid + "' And LocCode='" + SessionLcode + "' And CompCode='" + SessionCcode + "'";
        DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);

        if (DT_Check.Rows.Count != 0)
        {
            if (DT_Check.Rows[0]["TimeIn"].ToString() != "")
            {
                InDate = Convert.ToDateTime(DT_Check.Rows[0]["TimeIn"].ToString()).ToString("dd/MM/yyyy");
                Timein = DT_Check.Rows[0]["LogTimeIn"].ToString();
            }

            if (DT_Check.Rows[0]["TimeOut"].ToString() != "")
            {
                OutDate = Convert.ToDateTime(DT_Check.Rows[0]["TimeOut"].ToString()).ToString("dd/MM/yyyy");
                TimeOut = DT_Check.Rows[0]["LogTimeOut"].ToString();
            }


        }
        if (!ErrFlag)
        {

            DateTime dtin = new DateTime();
            string login = "";
            string logtimein = "";
            DateTime TimeIN = new DateTime();
            DateTime dtout = new DateTime();
            string logout = "";
            string logtimeout = "";
            DateTime TimeOUT = new DateTime();

            if (DT_Check.Rows[0]["TimeIn"].ToString() != "")
            {
                dtin = Convert.ToDateTime(InDate);
                login = dtin.ToString("dd/MM/yyyy");
                logtimein = login + " " + Timein;
                TimeIN = Convert.ToDateTime(logtimein);
                //TimeOUT = Convert.ToDateTime(logtimein);
            }

            if (DT_Check.Rows[0]["TimeOut"].ToString() != "")
            {
                dtout = Convert.ToDateTime(OutDate);
                logout = dtout.ToString("dd/MM/yyyy");
                logtimeout = logout + " " + TimeOut;
                TimeOUT = Convert.ToDateTime(logtimeout);
            }
            //string SSQL; 

            if (DT_Check.Rows[0]["AttnStatus"].ToString() == "H") // Adding 4 hours to TimeIN for Half day 
            {
                TimeOUT = Convert.ToDateTime(logtimein).AddHours(4);
            }
            else if (DT_Check.Rows[0]["AttnStatus"].ToString() == "A") // Adding 2 hours to TimeIN for Absent
            {
                TimeOUT = Convert.ToDateTime(logtimein).AddHours(2);
            }

            string MachineID = UTF8Encryption(DT_Check.Rows[0]["EmpNo"].ToString());

            DataTable mDataSet = new DataTable();

            //Get IP Address
            SSQL = "";
            SSQL = "Select * from IPAddress_Mst where CompCode = '" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
            mDataSet = objdata.RptEmployeeMultipleDetails(SSQL);
            for (int j = 0; j < mDataSet.Rows.Count; j++)
            {
                if (mDataSet.Rows[j]["IPMode"].ToString().ToUpper() == ("IN"))
                    In_Machine_IP = mDataSet.Rows[j]["IPAddress"].ToString();

                if (mDataSet.Rows[j]["IPMode"].ToString().ToUpper() == ("OUT"))
                    Out_Machine_IP = mDataSet.Rows[j]["IPAddress"].ToString();

            }

            //Delete Improper Punches
            //if (DT_Check.Rows[0]["TimeIn"].ToString() != "" && DT_Check.Rows[0]["LogTimeIn"].ToString() != "")
            //{
            //    SSQL = "Delete from LogTime_IN where MachineID='" + MachineID + "'";
            //    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
            //    SSQL = SSQL + " And TimeIN >='" + TimeIN.AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00" + "'";
            //    SSQL = SSQL + " And TimeIN <='" + TimeIN.AddDays(1).ToString("yyyy/MM/dd") + " " + "02:00" + "'";
            //    objdata.RptEmployeeMultipleDetails(SSQL);
            //}

            //if (DT_Check.Rows[0]["TimeOut"].ToString() != "" && DT_Check.Rows[0]["LogTimeOut"].ToString() != "")
            //{
            //    SSQL = "Delete from LogTime_OUT where MachineID='" + MachineID + "'";
            //    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
            //    SSQL = SSQL + " And TimeOUT >='" + TimeIN.AddDays(0).ToString("yyyy/MM/dd") + " " + "08:00" + "'";
            //    SSQL = SSQL + " And TimeOUT <='" + TimeIN.AddDays(1).ToString("yyyy/MM/dd") + " " + "07:00" + "'";
            //    objdata.RptEmployeeMultipleDetails(SSQL);
            //}

            //Insert LogTime_IN
            if (DT_Check.Rows[0]["TimeIn"].ToString() != "" && DT_Check.Rows[0]["LogTimeIn"].ToString() != "")
            {

                SSQL = "Insert Into LogTime_IN(CompCode,LocCode,IPAddress,MachineID,TimeIN) Values(";
                SSQL = SSQL + "'" + SessionCcode + "','" + SessionLcode + "','" + In_Machine_IP + "','" + MachineID + "','" + Convert.ToDateTime(TimeIN).ToString("yyyy/MM/dd HH:mm") + "')";
                objdata.RptEmployeeMultipleDetails(SSQL);
            }


            //Insert LogTime_OUT
            if (DT_Check.Rows[0]["TimeOut"].ToString() != "" && DT_Check.Rows[0]["LogTimeOut"].ToString() != "")
            {
                SSQL = "Insert Into LogTime_OUT(CompCode,LocCode,IPAddress,MachineID,TimeOUT) Values(";
                SSQL = SSQL + "'" + SessionCcode + "','" + SessionLcode + "','" + Out_Machine_IP + "','" + MachineID + "','" + Convert.ToDateTime(TimeOUT).ToString("yyyy/MM/dd HH:mm") + "')";
                objdata.RptEmployeeMultipleDetails(SSQL);
            }

            if (DT_Check.Rows[0]["Timein"].ToString() != "")
            {
                InDate = Convert.ToDateTime(DT_Check.Rows[0]["TimeIn"].ToString()).ToString("dd/MM/yyyy");
            }
            else if (DT_Check.Rows[0]["TimeOut"].ToString() != "")
            {
                InDate = Convert.ToDateTime(DT_Check.Rows[0]["TimeOut"].ToString()).ToString("dd/MM/yyyy");
            }

            Get_Working_Days_Save_DB(DT_Check.Rows[0]["EMpNo"].ToString(), InDate, InDate);

            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Manual Attendance Saved Successfully...!');", true);
            Load_Data();
        } 
    }
    protected void GridDeleteClick(object sender, CommandEventArgs e)
    {
        string SSQL = "";
        DataTable DT_Check = new DataTable();
        bool ErrFlag = false;

        string OTid = e.CommandArgument.ToString();

        //User Rights Check End

        SSQL = "Update Emp_ManAttn_Details set Status='-1' where Trans_ID='" + OTid + "' And LocCode='" + SessionLcode + "' And CompCode='" + SessionCcode + "'";
        DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);


        if (!ErrFlag)
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Attendance Rejected Successfully..');", true);
            Load_Data();
        }

    }

    private void Load_Department()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        txtDept_Select.Items.Clear();
        query = "Select *from Department_Mst";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        txtDept_Select.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["DeptCode"] = "0";
        dr["DeptName"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        txtDept_Select.DataTextField = "DeptName";
        txtDept_Select.DataValueField = "DeptCode";
        txtDept_Select.DataBind();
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

    protected void ChkSelect_ALL_CheckedChanged(object sender, EventArgs e)
    {
        for (int i = 0; i < Repeater1.Items.Count; i++)
        {
            ((CheckBox)Repeater1.Items[i].FindControl("ChkPay_Select")).Checked = ChkSelect_ALL.Checked;

        }
    }
    protected void Approve_Sent_Click(object sender, EventArgs e)
    {

        string SSQL = "";
        DataTable DT_Check = new DataTable();
        DataTable DT_Days = new DataTable();
        string Total_Days = "";
        string EmpNo = "";
        bool ErrFlag = false;
        string msg = "";
        string InDate = "";
        string OutDate = "";
        string Timein = "";
        string TimeOut = "";
        string In_Machine_IP = "";
        string Out_Machine_IP = "";
        DateTime ShiftDate = new DateTime();
        DataTable DT_Shift = new DataTable();
        //string OTid = e.CommandArgument.ToString();


        bool Mail_Checking = false;
        DataTable DT_RPT = new DataTable();
        DT_RPT = (DataTable)ViewState["ItemTable"];
        string query = "";
        try
        {
            for (int i = 0; i < Repeater1.Items.Count; i++)
            {
                CheckBox chk = (CheckBox)Repeater1.Items[i].FindControl("ChkPay_Select");
                if (chk.Checked == true)
                {
                    //Sent Mail Function Call   
                    // All_Module_Report_files_Add.Clear();
                    string Token_No_Str = DT_RPT.Rows[i]["Trans_ID"].ToString();
                    //PaySlip_Mail_Sendting_Single_Employee(DT_RPT.Rows[i]["Token_No"].ToString()); 
                    SSQL = "Update Emp_ManAttn_Details set Status='2' where Trans_ID='" + Token_No_Str + "' And LocCode='" + SessionLcode + "' And CompCode='" + SessionCcode + "'";
                    objdata.RptEmployeeMultipleDetails(SSQL);
                    //Mail_Sendting_Single_Employee(Token_No_Str);
                    Mail_Checking = true;
                    SSQL = "select * from Emp_ManAttn_Details where Trans_ID='" + Token_No_Str + "' And LocCode='" + SessionLcode + "' And CompCode='" + SessionCcode + "'";
                    DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);

                    //ShiftDate = Convert.ToDateTime(DT_Check.Rows[0]["Shift"].ToString());
                    //SSQL = "Select *from  Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    //SSQL = SSQL + " And ShiftDesc='" + DT_Check.Rows[0]["Shift"].ToString() + "'";
                    //DT_Shift = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_Check.Rows.Count != 0)
                    {
                        if (DT_Check.Rows[0]["TimeIn"].ToString() != "")
                        {
                            InDate = Convert.ToDateTime(DT_Check.Rows[0]["TimeIn"].ToString()).ToString("dd/MM/yyyy");
                            Timein = DT_Check.Rows[0]["LogTimeIn"].ToString();
                        }

                        if (DT_Check.Rows[0]["TimeOut"].ToString() != "")
                        {
                            OutDate = Convert.ToDateTime(DT_Check.Rows[0]["TimeOut"].ToString()).ToString("dd/MM/yyyy");
                            TimeOut = DT_Check.Rows[0]["LogTimeOut"].ToString();
                        }
                        
                        
                    }
                    if (!ErrFlag)
                    {

                        DateTime dtin = new DateTime();
                        string login = "";
                        string logtimein = "";
                        DateTime TimeIN = new DateTime();
                        DateTime dtout = new DateTime();
                        string logout = "";
                        string logtimeout = "";
                        DateTime TimeOUT = new DateTime();

                        if (DT_Check.Rows[0]["TimeIn"].ToString() != "")
                        {
                            dtin = Convert.ToDateTime(InDate);
                            login = dtin.ToString("dd/MM/yyyy");
                            logtimein = login + " " + Timein;
                            TimeIN = Convert.ToDateTime(logtimein);
                            //TimeOUT = Convert.ToDateTime(logtimein);
                        }

                        if (DT_Check.Rows[0]["TimeOut"].ToString() != "")
                        {
                            dtout = Convert.ToDateTime(OutDate);
                            logout = dtout.ToString("dd/MM/yyyy");
                            logtimeout = logout + " " + TimeOut;
                            TimeOUT = Convert.ToDateTime(logtimeout);
                        }
                        //string SSQL; 
                        
                        if (DT_Check.Rows[0]["AttnStatus"].ToString() == "H") // Adding 4 hours to TimeIN for Half day 
                        {
                            TimeOUT = Convert.ToDateTime(logtimein).AddHours(4);
                        }
                        else if (DT_Check.Rows[0]["AttnStatus"].ToString() == "A") // Adding 2 hours to TimeIN for Absent
                        {
                            TimeOUT = Convert.ToDateTime(logtimein).AddHours(2);
                        }

                        string MachineID = UTF8Encryption(DT_Check.Rows[0]["EmpNo"].ToString());

                        DataTable mDataSet = new DataTable();

                        //Get IP Address
                        SSQL = "";
                        SSQL = "Select * from IPAddress_Mst where CompCode = '" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                        mDataSet = objdata.RptEmployeeMultipleDetails(SSQL);
                        for (int j = 0; j < mDataSet.Rows.Count; j++)
                        {
                            if (mDataSet.Rows[j]["IPMode"].ToString().ToUpper() == ("IN"))
                                In_Machine_IP = mDataSet.Rows[j]["IPAddress"].ToString();

                            if (mDataSet.Rows[j]["IPMode"].ToString().ToUpper() == ("OUT"))
                                Out_Machine_IP = mDataSet.Rows[j]["IPAddress"].ToString();

                        }

                        //Delete Improper Punches
                        //if (DT_Check.Rows[0]["TimeIn"].ToString() != "" && DT_Check.Rows[0]["LogTimeIn"].ToString() != "")
                        //{
                        //    SSQL = "Delete from LogTime_IN where MachineID='" + MachineID + "'";
                        //    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        //    SSQL = SSQL + " And TimeIN >='" + TimeIN.AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00" + "'";
                        //    SSQL = SSQL + " And TimeIN <='" + TimeIN.AddDays(1).ToString("yyyy/MM/dd") + " " + "02:00" + "'";
                        //    objdata.RptEmployeeMultipleDetails(SSQL);
                        //}

                        //if (DT_Check.Rows[0]["TimeOut"].ToString() != "" && DT_Check.Rows[0]["LogTimeOut"].ToString() != "")
                        //{
                        //    SSQL = "Delete from LogTime_OUT where MachineID='" + MachineID + "'";
                        //    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        //    SSQL = SSQL + " And TimeOUT >='" + TimeIN.AddDays(0).ToString("yyyy/MM/dd") + " " + "08:00" + "'";
                        //    SSQL = SSQL + " And TimeOUT <='" + TimeIN.AddDays(1).ToString("yyyy/MM/dd") + " " + "07:00" + "'";
                        //    objdata.RptEmployeeMultipleDetails(SSQL);
                        //}

                        //Insert LogTime_IN
                        if (DT_Check.Rows[0]["TimeIn"].ToString() != "" && DT_Check.Rows[0]["LogTimeIn"].ToString() != "")
                        { 

                            SSQL = "Insert Into LogTime_IN(CompCode,LocCode,IPAddress,MachineID,TimeIN) Values(";
                            SSQL = SSQL + "'" + SessionCcode + "','" + SessionLcode + "','" + In_Machine_IP + "','" + MachineID + "','" + Convert.ToDateTime(TimeIN).ToString("yyyy/MM/dd HH:mm") + "')";
                            objdata.RptEmployeeMultipleDetails(SSQL);
                        }


                        //Insert LogTime_OUT
                        if (DT_Check.Rows[0]["TimeOut"].ToString() != "" && DT_Check.Rows[0]["LogTimeOut"].ToString() != "")
                        {
                            SSQL = "Insert Into LogTime_OUT(CompCode,LocCode,IPAddress,MachineID,TimeOUT) Values(";
                            SSQL = SSQL + "'" + SessionCcode + "','" + SessionLcode + "','" + Out_Machine_IP + "','" + MachineID + "','" + Convert.ToDateTime(TimeOUT).ToString("yyyy/MM/dd HH:mm") + "')";
                            objdata.RptEmployeeMultipleDetails(SSQL);
                        }

                        if(DT_Check.Rows[0]["Timein"].ToString() != "")
                        {
                            InDate = Convert.ToDateTime(DT_Check.Rows[0]["TimeIn"].ToString()).ToString("dd/MM/yyyy");
                        }
                        else if(DT_Check.Rows[0]["TimeOut"].ToString() != "")
                        {
                            InDate = Convert.ToDateTime(DT_Check.Rows[0]["TimeOut"].ToString()).ToString("dd/MM/yyyy");
                        }

                        Get_Working_Days_Save_DB(DT_Check.Rows[0]["EMpNo"].ToString(),InDate,InDate);

                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Manual Attendance Saved Successfully...!');", true);
                       
                    }

                }

            }
            //Load_OLD_data();
            Load_Data();
            ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "script", "ProgressBarHide();", true);
            if (Mail_Checking == true)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Approved Successfully...');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert(' Not Approved...');", true);
            }
        }
        catch (Exception ex)
        {
            string Error_msg = ex.Message.ToString();
            ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "script", "ProgressBarHide();", true);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert(' Failed..." + Error_msg + "');", true);
            //System.Windows.Forms.MessageBox.Show("Please Upload Correct File Format", "Altius InfoSystems", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
        }
    }
    protected void Reject_Sent_Click(object sender, EventArgs e)
    {

        string SSQL = "";
        DataTable DT_Check = new DataTable();
        DataTable DT_Days = new DataTable();
        string Total_Days = "";
        string EmpNo = "";
        bool ErrFlag = false;
        string msg = "";
        //string OTid = e.CommandArgument.ToString();


        bool Mail_Checking = false;
        DataTable DT_RPT = new DataTable();
        DT_RPT = (DataTable)ViewState["ItemTable"];
        string query = "";
        try
        {
            for (int i = 0; i < Repeater1.Items.Count; i++)
            {
                CheckBox chk = (CheckBox)Repeater1.Items[i].FindControl("ChkPay_Select");
                if (chk.Checked == true)
                {
                    //Sent Mail Function Call   
                    // All_Module_Report_files_Add.Clear();
                    string Token_No_Str = DT_RPT.Rows[i]["Trans_ID"].ToString();

                    SSQL = "Update Emp_ManAttn_Details set Status='-1' where Trans_ID='" + Token_No_Str + "' And LocCode='" + SessionLcode + "' And CompCode='" + SessionCcode + "'";
                    objdata.RptEmployeeMultipleDetails(SSQL);
                    //Mail_Sendting_Single_Employee(Token_No_Str);
                    Mail_Checking = true;
                }

            }
            //Load_OLD_data();
            Load_Data();
            ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "script", "ProgressBarHide();", true);
            if (Mail_Checking == true)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Approved Successfully...');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert(' Not Approved...');", true);
            }
        }
        catch (Exception ex)
        {
            string Error_msg = ex.Message.ToString();
            ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "script", "ProgressBarHide();", true);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert(' Failed..." + Error_msg + "');", true);
            //System.Windows.Forms.MessageBox.Show("Please Upload Correct File Format", "Altius InfoSystems", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
        }
    }
    private void Mail_Sendting_Single_Employee(string AutoID)
    {
        //mail code start
        //Get Mail Address
        string query = "";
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

        query = "select TokenNo,OTHrs,TranDate,Status from OTHours where id='" + AutoID + "' and CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
        DT = objdata.RptEmployeeMultipleDetails(query);

        Token_No_Str = DT.Rows[0]["TokenNo"].ToString();
        Fromdate = DT.Rows[0]["TranDate"].ToString();
        Status = DT.Rows[0]["Status"].ToString();

        if (Status == "1")
        {
            Mail_Subject = "Your OT On: " + Fromdate + " is Approved by Level 1";
        }
        else
        {
            Mail_Subject = "Your OT On: " + Fromdate + " is Rejected by Level 1";
        }

        query = "Select Mail_ID from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        query = query + " And ExistingCode='" + Token_No_Str + "'";
        DT_Mail = objdata.RptEmployeeMultipleDetails(query);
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
            message.Subject = "Over Time Approval Details";
            message.From = new System.Net.Mail.MailAddress("Leave/Permission/OD Report<aatm2005@gmail.com> ", "REPORT");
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
    public void Get_Working_Days_Save_DB_old(string Get_Machine_ID, string Get_Punching_Date1, string Get_Punching_Date2)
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

                    if (Spin_Machine_ID_Str == "1019")
                    {
                        Spin_Machine_ID_Str = "1019";
                    }

                    Machine_ID_Str = UTF8Encryption(Emp_DS.Rows[intRow]["MachineID"].ToString());
                    //Machine_ID_Str = Emp_DS.Rows[intRow]["MachineID_Encrypt"].ToString();
                    OT_Week_OFF_Machine_No = Emp_DS.Rows[intRow]["MachineID"].ToString();
                    Date_Value_Str = Convert.ToDateTime(Get_Punching_Date1).AddDays(intCol).ToShortDateString();
                    Date_Value_Str1 = Convert.ToDateTime(Date_Value_Str).AddDays(1).ToShortDateString();

                    string Out_Punch_Date = Convert.ToDateTime(Get_Punching_Date1).AddDays(-1).ToShortDateString();
                    string Previous_Date = Convert.ToDateTime(Date_Value_Str).AddDays(-1).ToShortDateString();
                    //TimeIN Get

                    Multi_IN_Store = "";
                    Multi_OUT_Store = "";

                    SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";
                    mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                    //check with Previous Day Shift3
                    SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Previous_Date).ToString("yyyy/MM/dd") + " " + "22:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "01:00' Order by TimeIN ASC";
                    mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (mLocalDS.Rows.Count != 0)
                    {
                        SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";
                        mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                        //SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                        //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "11:30' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "06:30' Order by TimeIN ASC";
                        //mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                    }
                    else
                    {
                        SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";
                        mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                    }

                    if (Machine_ID_Str == "HqkNX5fl7DFCIm9t/Zq5Fw==")
                    {
                        Machine_ID_Str = "HqkNX5fl7DFCIm9t/Zq5Fw==";
                    }

                    //TimeOUT Get
                    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "10:00' Order by TimeOUT Asc";
                    mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (mLocalDS.Rows.Count == 0 && mLocalDS1.Rows.Count == 0)
                    {
                        //Here Out Punch Check
                        //SSQL = OutPunch_Get(Machine_ID_Str, Date_Value_Str, Date_Value_Str1, Out_Punch_Date);
                        //mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                    }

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
                        for (int IN_M = 0; IN_M < mLocalDS.Rows.Count; IN_M++)
                        {
                            DateTime datetime_INM = Convert.ToDateTime(mLocalDS.Rows[IN_M][0].ToString());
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
                        for (int IN_O = 0; IN_O < mLocalDS1.Rows.Count; IN_O++)
                        {
                            DateTime datetime_INO = Convert.ToDateTime(mLocalDS1.Rows[IN_O][0].ToString());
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
                        Calculate_Attd_Work_Time_half = 5.0;
                        Calculate_Attd_Work_Time = 7.20;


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
                        if ((Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("STAFF")) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Watch & Ward").ToUpper()) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Manager").ToUpper()))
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

                            if (Emp_DS.Rows[intRow]["ShiftType"].ToString().ToUpper() == ("GENERAL")) // || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Watch & Ward").ToUpper()) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Manager").ToUpper()))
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
                        if ((Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("STAFF")) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Watch & Ward").ToUpper()) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Manager").ToUpper()))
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

                            if (Emp_DS.Rows[intRow]["ShiftType"].ToString().ToUpper() == ("GENERAL")) // || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Watch & Ward").ToUpper()) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Manager").ToUpper()))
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
                                //  Start_IN = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["StartIN"].ToString();
                                End_In = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["EndIN"].ToString();
                                StartOUT = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["StartOUT_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["StartOUT"].ToString();
                                //  EndOUT = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndOUT_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["EndOUT"].ToString();

                                //  ShiftdateStartIN_Check = Convert.ToDateTime(Start_IN);
                                ShiftdateEndIN_Check = Convert.ToDateTime(End_In);

                                ShiftStartOUT_Check = Convert.ToDateTime(StartOUT);
                                //  ShiftEndOUT_Check = Convert.ToDateTime(EndOUT);

                                EmpdateIN_Check = Convert.ToDateTime(Employee_Punch);
                                //  EmpdateOUT_Check = Convert.ToDateTime(Employee_OUT_PUNCH);
                                if (Employee_Shift_Name_DB == "No Shift")
                                {
                                    if (EmpdateIN_Check >= ShiftdateEndIN_Check && EmpdateIN_Check <= ShiftStartOUT_Check)
                                    {
                                        TimeSpan ts;
                                        ts = EmpdateIN_Check - ShiftdateEndIN_Check;
                                        LateIN = ts.Hours.ToString("00") + ":" + ts.Minutes.ToString("00");
                                        Shift_Check_blb = true;
                                        break;
                                    }
                                }
                            }
                            if ((Employee_Shift_Name_DB != "No Shift" && Employee_OUT_PUNCH != "") || Shift_Check_blb)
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
                                    StartOUT = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(dt_.Rows[0]["StartOUT_Days"])).ToString("dd/MM/yyyy") + " " + dt_.Rows[0]["StartOUT"].ToString();
                                    //   EndOUT = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndOUT_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[0]["EndOUT"].ToString();
                                    EmpdateOUT_Check = Convert.ToDateTime(Employee_OUT_PUNCH);
                                    ShiftStartOUT_Check = Convert.ToDateTime(StartOUT);

                                    if (EmpdateOUT_Check >= ShiftdateEndIN_Check && EmpdateOUT_Check <= ShiftStartOUT_Check)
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
                        string Attn_Date_Day1 = DateTime.Parse(Date_Value_Str).DayOfWeek.ToString();
                        if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day1).ToUpper())
                        {
                            string[] Hrs_Spilit1 = Emp_Total_Work_Time_1.Split(':');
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
                            OT_Hrs_Save = Final_Hours1;
                        }
                        else
                        {
                            if (isPresent == true)
                            {
                                string[] Hrs_Spilit = Emp_Total_Work_Time_1.Split(':');
                                string Hrs_Str = Hrs_Spilit[0].ToString();
                                string Minutes_Str = Hrs_Spilit[1].ToString();
                                string Minus_Add = "0";
                                string Final_Hours = "0";
                                if (Convert.ToDouble(Minutes_Str) >= 11 && Convert.ToDouble(Minutes_Str) <= 20)
                                {
                                    Minus_Add = "0.25";
                                }
                                if (Convert.ToDouble(Minutes_Str) >= 21 && Convert.ToDouble(Minutes_Str) <= 40)
                                {
                                    Minus_Add = "0.50";
                                }
                                if (Convert.ToDouble(Minutes_Str) >= 41 && Convert.ToDouble(Minutes_Str) <= 59)
                                {
                                    Minus_Add = "1";
                                }

                                Final_Hours = (Convert.ToDecimal(Hrs_Str) + Convert.ToDecimal(Minus_Add)).ToString();

                                if (Convert.ToDecimal(Final_Hours) >= Convert.ToDecimal(10.5))
                                {
                                    HRS_Eligible_Checking = (Convert.ToDecimal(Final_Hours) - Convert.ToDecimal(9.5)).ToString();
                                    OT_Hrs_Save = HRS_Eligible_Checking;
                                }

                            }
                        }
                    }

                    //OT Hours Save Table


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
                    SSQL = " Select * from OTHours where trandate='" + Date_Value_Str + "' and dept='" + Emp_DS.Rows[intRow]["DeptName"] + "' and SubSection='" + Emp_DS.Rows[intRow]["Subsection_Name"].ToString() + "' and status='3' and CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "' ";
                    DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_Check.Rows.Count == 0)
                    {



                        SSQL = " Select * from OTHours where trandate='" + Date_Value_Str + "' and dept='" + Emp_DS.Rows[intRow]["DeptName"] + "' and SubSection='" + Emp_DS.Rows[intRow]["Subsection_Name"].ToString() + "' and CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "' ";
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
                    SSQL = SSQL + "TimeIN,TimeOUT,Total_Hrs1,TypeName,Present_Absent,Division,Multi_IN,Multi_OUT,OT_Hrs,LateIN,EarlyOUT)";
                    SSQL = SSQL + " Values('" + SessionCcode + "','" + SessionLcode + "','" + Get_Machine_ID + "','" + Emp_DS.Rows[intRow]["ExistingCode"] + "',";
                    SSQL = SSQL + "'" + Emp_DS.Rows[intRow]["FirstName"] + "','" + Emp_DS.Rows[intRow]["LastName"] + "',";
                    SSQL = SSQL + "'" + Emp_DS.Rows[intRow]["DeptName"] + "','" + Emp_DS.Rows[intRow]["Designation"] + "',";
                    SSQL = SSQL + "'" + Emp_DS.Rows[intRow]["DOJ"] + "','" + Emp_DS.Rows[intRow]["Wages"] + "','" + Present_Count + "','" + Check_Week_Off_DOJ + "',";
                    SSQL = SSQL + "'" + Month_WH_Count + "','" + Present_WH_Count + "','" + Employee_Shift_Name_DB + "','" + time_Check_dbl + "','" + Date_Value_Str + "','" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + "',";
                    SSQL = SSQL + "'" + INTime + "','" + OUTTime + "','" + Emp_Total_Work_Time_1 + "','" + ShiftType + "','" + Pre_Abs + "','" + Emp_DS.Rows[intRow]["Division"].ToString() + "','" + Multi_IN_Store + "','" + Multi_OUT_Store + "','" + OT_Hrs_Save + "','" + LateIN + "','" + EarlyOUT + "')";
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
    public void Get_Working_Days_Save_DB(string Get_Machine_ID, string Get_Punching_Date1, string Get_Punching_Date2)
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

                    Machine_ID_Str = UTF8Encryption(Emp_DS.Rows[intRow]["MachineID"].ToString());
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
                    SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Previous_Date).ToString("yyyy/MM/dd") + " " + "22:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "01:00' Order by TimeIN ASC";
                    mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (mLocalDS.Rows.Count != 0)
                    {
                        SSQL = "Select Top 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";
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
                                SSQL = SSQL + " And ShiftDesc like '%SHIFT%'";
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
                        SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";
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
                        Calculate_Attd_Work_Time_half = 5.0;
                        Calculate_Attd_Work_Time = 7.20;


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
                        string Attn_Date_Day1 = DateTime.Parse(Date_Value_Str).DayOfWeek.ToString();
                        if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day1).ToUpper())
                        {
                            string[] Hrs_Spilit1 = Emp_Total_Work_Time_1.Split(':');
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
                            OT_Hrs_Save = Final_Hours1;
                        }
                        else
                        {
                            if (isPresent == true)
                            {
                                string[] Hrs_Spilit = Emp_Total_Work_Time_1.Split(':');
                                string Hrs_Str = Hrs_Spilit[0].ToString();
                                string Minutes_Str = Hrs_Spilit[1].ToString();
                                string Minus_Add = "0";
                                string Final_Hours = "0";
                                string Emp_OT_hours_Checking = "00:00";
                                if ((Employee_Shift_Name_DB != "No Shift" && Employee_OUT_PUNCH != ""))
                                {
                                    SSQL = "";
                                    SSQL = "Select * from Shift_mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " and ShiftDesc='" + Employee_Shift_Name_DB + "'";
                                    DataTable dt_ = new DataTable();
                                    dt_ = objdata.RptEmployeeMultipleDetails(SSQL);
                                    if (dt_.Rows.Count > 0)
                                    {
                                        DateTime ShiftStartOUT_Check1;
                                        DateTime EmpdateOUT_Check1;
                                        if (Employee_Shift_Name_DB.ToString().ToUpper() == "SHIFT1".ToString().ToUpper())
                                        {
                                            StartOUT = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(dt_.Rows[0]["StartOUT_Days"])).ToString("dd/MM/yyyy") + " " + "15:00";
                                        }
                                        else
                                        {
                                            StartOUT = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(dt_.Rows[0]["StartOUT_Days"])).ToString("dd/MM/yyyy") + " " + dt_.Rows[0]["EndTime"].ToString();
                                        }
                                        EmpdateOUT_Check1 = Convert.ToDateTime(Employee_OUT_PUNCH);
                                        ShiftStartOUT_Check1 = Convert.ToDateTime(StartOUT);
                                        if (EmpdateOUT_Check1 > ShiftStartOUT_Check1)
                                        {
                                            TimeSpan ts;
                                            ts = EmpdateOUT_Check1 - ShiftStartOUT_Check1;
                                            Emp_OT_hours_Checking = ts.Hours.ToString("00") + ":" + ts.Minutes.ToString("00");
                                        }
                                    }

                                }

                                Hrs_Spilit = Emp_OT_hours_Checking.Split(':');
                                Hrs_Str = Hrs_Spilit[0].ToString();
                                Minutes_Str = Hrs_Spilit[1].ToString();


                                if (Convert.ToDouble(Minutes_Str) >= 11 && Convert.ToDouble(Minutes_Str) <= 20)
                                {
                                    Minus_Add = "0.25";
                                }
                                if (Convert.ToDouble(Minutes_Str) >= 21 && Convert.ToDouble(Minutes_Str) <= 40)
                                {
                                    Minus_Add = "0.50";
                                }
                                if (Convert.ToDouble(Minutes_Str) >= 41 && Convert.ToDouble(Minutes_Str) <= 59)
                                {
                                    Minus_Add = "1";
                                }

                                Final_Hours = (Convert.ToDecimal(Hrs_Str) + Convert.ToDecimal(Minus_Add)).ToString();
                                if (Convert.ToDecimal(Final_Hours) >= Convert.ToDecimal(1))
                                {
                                    OT_Hrs_Save = Final_Hours;
                                }
                                //if (Emp_DS.Rows[intRow]["ShiftType"].ToString().ToUpper() == "GENERAL" || Employee_Shift_Name_DB.ToString().ToUpper() == "SHIFT4".ToString().ToUpper())
                                //{
                                //    if (Convert.ToDecimal(Final_Hours) >= Convert.ToDecimal(10.5))
                                //    {
                                //        HRS_Eligible_Checking = (Convert.ToDecimal(Final_Hours) - Convert.ToDecimal(9.5)).ToString();
                                //        OT_Hrs_Save = HRS_Eligible_Checking;
                                //    }
                                //}
                                //else
                                //{
                                //    if (Convert.ToDecimal(Final_Hours) >= Convert.ToDecimal(9.5))
                                //    {
                                //        HRS_Eligible_Checking = (Convert.ToDecimal(Final_Hours) - Convert.ToDecimal(8.5)).ToString();
                                //        OT_Hrs_Save = HRS_Eligible_Checking;
                                //    }
                                //}

                            }
                        }
                    }

                    //OT Hours Save Table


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
                    SSQL = SSQL + "TimeIN,TimeOUT,Total_Hrs1,TypeName,Present_Absent,Division,Multi_IN,Multi_OUT,OT_Hrs,LateIN,EarlyOUT)";
                    SSQL = SSQL + " Values('" + SessionCcode + "','" + SessionLcode + "','" + Get_Machine_ID + "','" + Emp_DS.Rows[intRow]["ExistingCode"] + "',";
                    SSQL = SSQL + "'" + Emp_DS.Rows[intRow]["FirstName"] + "','" + Emp_DS.Rows[intRow]["LastName"] + "',";
                    SSQL = SSQL + "'" + Emp_DS.Rows[intRow]["DeptName"] + "','" + Emp_DS.Rows[intRow]["Designation"] + "',";
                    SSQL = SSQL + "'" + Emp_DS.Rows[intRow]["DOJ"] + "','" + Emp_DS.Rows[intRow]["Wages"] + "','" + Present_Count + "','" + Check_Week_Off_DOJ + "',";
                    SSQL = SSQL + "'" + Month_WH_Count + "','" + Present_WH_Count + "','" + Employee_Shift_Name_DB + "','" + time_Check_dbl + "','" + Date_Value_Str + "','" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + "',";
                    SSQL = SSQL + "'" + INTime + "','" + OUTTime + "','" + Emp_Total_Work_Time_1 + "','" + ShiftType + "','" + Pre_Abs + "','" + Emp_DS.Rows[intRow]["Division"].ToString() + "','" + Multi_IN_Store + "','" + Multi_OUT_Store + "','" + OT_Hrs_Save + "','" + LateIN + "','" + EarlyOUT + "')";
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
}