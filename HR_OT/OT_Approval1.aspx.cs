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

public partial class HR_OT_OT_Approval1 : System.Web.UI.Page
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
            Page.Title = "HR ERP :: OT Approval";

            Load_Department();
            Load_SubSection();
            Initial_Data_Referesh();
            txtDate.Text = DateTime.Now.ToString("01/MM/yyyy");
            txtToDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            if (SessionUserID != "Coral")
            {
                txtDept_Select.Enabled = false;
                string SSQL = "";
                DataTable DT_Check = new DataTable();

                SSQL = " Select deptname from employee_mst where Empno='" + SessionUserID + "'and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
                DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                if (DT_Check.Rows.Count > 0)
                {
                    txtDept_Select.SelectedItem.Text = DT_Check.Rows[0]["deptname"].ToString();
                }
            }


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
    private void Load_Data()
    {
        string SSQL = "";
        DataTable DT_Check = new DataTable();

        //if (ddlSubSection.SelectedItem.Text == "-Select-" && txtDept_Select.SelectedItem.Text == "-Select-")
        //{
        //    SSQL = " Select id,Empname,TokenNo,InTime,OutTime,OTHrs from OTHours where trandate='" + txtDate.Text + "' and status='1' and CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "' ";
        //    DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
        //    Repeater1.DataSource = DT_Check;
        //    Repeater1.DataBind();
        //}
        //else if (txtDept_Select.SelectedItem.Text == "-Select-")
        //{
        //    SSQL = " Select id,Empname,TokenNo,InTime,OutTime,OTHrs from OTHours where trandate='" + txtDate.Text + "' and status='1' and CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "' ";
        //    DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
        //    Repeater1.DataSource = DT_Check;
        //    Repeater1.DataBind();
        //}
        //else if (txtDept_Select.SelectedItem.Text != "-Select-" && ddlSubSection.SelectedItem.Text == "-Select-")
        //{
        //    SSQL = " Select id,Empname,TokenNo,InTime,OutTime,OTHrs from OTHours where trandate='" + txtDate.Text + "' and dept='" + txtDept_Select.SelectedItem.Text + "' and status='1' and CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "' ";
        //    DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
        //    Repeater1.DataSource = DT_Check;
        //    Repeater1.DataBind();
        //}

        //else if (txtDept_Select.SelectedItem.Text != "-Select-" && ddlSubSection.SelectedItem.Text != "-Select-")
        //{
        //    SSQL = " Select id,Empname,TokenNo,InTime,OutTime,OTHrs from OTHours where trandate='" + txtDate.Text + "' and dept='" + txtDept_Select.SelectedItem.Text + "' and SubSection='" + ddlSubSection.SelectedItem.Text + "' and status='1' and CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "' ";
        //    DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
        //    Repeater1.DataSource = DT_Check;
        //    Repeater1.DataBind();
        //}

        SSQL = " Select A.id,A.Empname,A.TokenNo,A.trandate,A.InTime,A.OutTime,A.OTHrs from OTHours A inner join Employee_Mst B on B.ExistingCode=A.TokenNo And A.CCode=B.CompCode";
        SSQL = SSQL + " where A.status='1' and A.CCode='" + SessionCcode + "' and A.LCode='" + SessionLcode + "' ";
        SSQL = SSQL + " And (B.Report_Person_ID='" + SessionUserID + "' or B.Report_Person_ID1='" + SessionUserID + "')";
        SSQL = SSQL + " and B.CompCode='" + SessionCcode + "' and B.LocCode='" + SessionLcode + "' ";
        SSQL = SSQL + " And Convert(Datetime,A.trandate,103) >=Convert(Datetime,'" + txtDate.Text + "',103) And Convert(Datetime,A.trandate,103) <=Convert(Datetime,'" + txtToDate.Text + "',103)";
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
    protected void btnSave_Click(object sender, EventArgs e)
    {
        string SSQL = "";
        DataTable DT_Check = new DataTable();
        bool ErrFlag = false;

        DateTime dtime = Convert.ToDateTime(txtDate.Text.ToString());
        SSQL = " select FirstName,ExistingCode,DeptName,TimeIN,TimeOUT,cast(cast(Total_Hrs as decimal(18,0))-8 as decimal(18,0)) as OTHrs";
        SSQL = SSQL + " from LogTime_Days where Attn_Date_Str='" + dtime.ToString("dd/MM/yyyy") + "' and Total_Hrs>=9 and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
        DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
        for (int i = 0; i < DT_Check.Rows.Count; i++)
        {
            SSQL = "Insert Into OTHours(Ccode,Lcode,EmpName,Dept,TokenNo,InTime,OutTime,OTHrs,TranDate,Status,SubSection) Values('" + SessionCcode + "',";
            SSQL = SSQL + " '" + SessionLcode + "','" + DT_Check.Rows[i]["FirstName"].ToString() + "','" + DT_Check.Rows[i]["DeptName"].ToString() + "','" + DT_Check.Rows[i]["ExistingCode"].ToString() + "','" + DT_Check.Rows[i]["TimeIN"].ToString() + "','" + DT_Check.Rows[i]["TimeOUT"].ToString() + "',";
            SSQL = SSQL + " '" + DT_Check.Rows[i]["OTHrs"].ToString() + "','" + txtDate.Text + "','1','" + ddlSubSection.SelectedItem.Text + "')";
            objdata.RptEmployeeMultipleDetails(SSQL);
        }

        if (!ErrFlag)
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('OTHours Processed Successfully..');", true);
            //Load_Data();
        }
    }


    protected void GridApprovalClick(object sender, CommandEventArgs e)
    {
        string SSQL = "";
        DataTable DT_Check = new DataTable();
        bool ErrFlag = false;

        string OTid = e.CommandArgument.ToString();

        //User Rights Check End

        SSQL = "Update OTHours set Status='2' where id='" + OTid + "' And Lcode='" + SessionLcode + "' And CCode='" + SessionCcode + "'";
        DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
       // Mail_Sendting_Single_Employee(OTid);


        if (!ErrFlag)
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('OTHours Approved Successfully..');", true);
            Load_Data();
        }

    }
    
    protected void GridDeleteClick(object sender, CommandEventArgs e)
    {
        string SSQL = "";
        DataTable DT_Check = new DataTable();
        bool ErrFlag = false;

        string OTid = e.CommandName.ToString();

        //User Rights Check End

        SSQL = "Update OTHours set Status='-1' where id='" + OTid + "' And Lcode='" + SessionLcode + "' And CCode='" + SessionCcode + "'";
        DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
       // Mail_Sendting_Single_Employee(OTid);


        if (!ErrFlag)
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('OTHours Rejected Successfully..');", true);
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
                    string Token_No_Str = DT_RPT.Rows[i]["id"].ToString();
                    //PaySlip_Mail_Sendting_Single_Employee(DT_RPT.Rows[i]["Token_No"].ToString()); 
                    SSQL = "Update OTHours set Status='2' where id='" + Token_No_Str + "' And Lcode='" + SessionLcode + "' And CCode='" + SessionCcode + "'";
                    objdata.RptEmployeeMultipleDetails(SSQL);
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
                    string Token_No_Str = DT_RPT.Rows[i]["id"].ToString();
                    //PaySlip_Mail_Sendting_Single_Employee(DT_RPT.Rows[i]["Token_No"].ToString()); 
                    SSQL = "Update OTHours set Status='-1' where id='" + Token_No_Str + "' And Lcode='" + SessionLcode + "' And CCode='" + SessionCcode + "'";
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

        query = "Select * from AA_HR_Mail_Det";
        DT_Mail = objdata.RptEmployeeMultipleDetails(query);
        if (DT_Mail.Rows.Count != 0)
        {
            From_Mail_Add = DT_Mail.Rows[0]["Mail_ID"].ToString();
            From_Mail_Password = DT_Mail.Rows[0]["Mail_Password"].ToString();

        }

        query = "select TokenNo,OTHrs,TranDate,Status from OTHours where id='" + AutoID + "' and CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
        DT = objdata.RptEmployeeMultipleDetails(query);

        Token_No_Str = DT.Rows[0]["TokenNo"].ToString();
        Fromdate = DT.Rows[0]["TranDate"].ToString();
        Status = DT.Rows[0]["Status"].ToString();

        if (Status == "2")
        {
            Mail_Subject = "Your OT On: " + Fromdate + " is Approved by Level 2";
        }
        else
        {
            Mail_Subject = "Your OT On: " + Fromdate + " is Rejected by Level 2";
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
}