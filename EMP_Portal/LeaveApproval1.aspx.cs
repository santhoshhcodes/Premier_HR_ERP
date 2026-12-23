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

public partial class EMP_Portal_LeaveApproval1 : System.Web.UI.Page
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
            Page.Title = "CORAL ERP :: Leave & Permission Approval";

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
        dt.Columns.Add(new DataColumn("EmpNo", typeof(string)));
        dt.Columns.Add(new DataColumn("FromDate", typeof(string)));
        dt.Columns.Add(new DataColumn("ToDate", typeof(string)));
        dt.Columns.Add(new DataColumn("Days", typeof(string)));
        dt.Columns.Add(new DataColumn("LeaveType", typeof(string)));
        dt.Columns.Add(new DataColumn("Reason", typeof(string)));
        dt.Columns.Add(new DataColumn("AppliedOn", typeof(string)));
        //dt.Columns.Add(new DataColumn("LeaveType", typeof(string)));
        Repeater1.DataSource = dt;
        Repeater1.DataBind();
        ViewState["ItemTable"] = Repeater1.DataSource;

        //dt = Repeater1.DataSource;
    }
    private void Load_Data_Leave()
    {
        string SSQL = "";
        DataTable DT_Check = new DataTable();

        //if (ddlSubSection.SelectedItem.Text == "-Select-" && txtDept_Select.SelectedItem.Text == "-Select-")
        //{
        //    SSQL = " Select Auto_id,Empname,EmpNo,FromDate,ToDate,LeaveType from Leave_Register_Mst where FromDate='" + txtDate.Text + "' and LeaveStatus='1' and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
        //    DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
        //    Repeater1.DataSource = DT_Check;
        //    Repeater1.DataBind();
        //}
        //else if (txtDept_Select.SelectedItem.Text == "-Select-")
        //{
        //    SSQL = " Select Auto_id,Empname,EmpNo,FromDate,ToDate,LeaveType from Leave_Register_Mst where FromDate='" + txtDate.Text + "' and LeaveStatus='1' and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
        //    DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
        //    Repeater1.DataSource = DT_Check;
        //    Repeater1.DataBind();
        //}
        //else if (txtDept_Select.SelectedItem.Text != "-Select-" && ddlSubSection.SelectedItem.Text == "-Select-")
        //{
        //    SSQL = " Select a.Auto_id,a.Empname,a.EmpNo,a.FromDate,a.ToDate,a.LeaveType from Leave_Register_Mst a inner join employee_mst b on a.ExistingCode=b.ExistingCode and a.CompCode=b.CompCode and a.LocCode=b.LocCode  where a.FromDate='" + txtDate.Text + "' and b.DeptName='" + txtDept_Select.SelectedItem.Text + "' and LeaveStatus='1' and a.CompCode='" + SessionCcode + "' and a.LocCode='" + SessionLcode + "' ";
        //    DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
        //    Repeater1.DataSource = DT_Check;
        //    Repeater1.DataBind();
        //}

        //else if (txtDept_Select.SelectedItem.Text != "-Select-" && ddlSubSection.SelectedItem.Text != "-Select-")
        //{
        //    SSQL = " Select a.Auto_id,a.Empname,a.EmpNo,a.FromDate,a.ToDate,a.LeaveType from Leave_Register_Mst a inner join employee_mst b on a.ExistingCode=b.ExistingCode and a.CompCode=b.CompCode and a.LocCode=b.LocCode where a.FromDate='" + txtDate.Text + "' and b.DeptName='" + txtDept_Select.SelectedItem.Text + "' and b.SubSection='" + ddlSubSection.SelectedItem.Text + "' and LeaveStatus='1' and a.CompCode='" + SessionCcode + "' and a.LocCode='" + SessionLcode + "' ";
        //    DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
        //    Repeater1.DataSource = DT_Check;
        //    Repeater1.DataBind();
        //}

        SSQL = " Select '' FDate,'' TDate,a.Appliedon[AppliedOn], a.Auto_id,a.Empname,a.EmpNo,a.FromDate,a.ToDate,a.LeaveType,a.Reason,a.LeaveDays,a.TotalDays[Days]  from Leave_Register_Mst a inner join employee_mst b on a.ExistingCode=b.ExistingCode and a.CompCode=b.CompCode";
        SSQL = SSQL + " and a.LocCode=b.LocCode  where (b.Report_Person_ID = '" + SessionUserID + "' or b.Report_Person_ID1 = '" + SessionUserID + "') and LeaveStatus='1' and a.CompCode='" + SessionCcode + "' and a.LocCode='" + SessionLcode + "' ";
        SSQL = SSQL + " And Convert(Datetime,a.FromDate,103) >=Convert(Datetime,'" + txtDate.Text + "',103) And Convert(Datetime,a.FromDate,103) <=Convert(Datetime,'" + txtToDate.Text + "',103) order by Appliedon asc ";
        DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
        Repeater1.DataSource = DT_Check;
        Repeater1.DataBind();
        ViewState["ItemTable"] = Repeater1.DataSource;

    }
    private void Load_Data_Permission()
    {
        string SSQL = "";
        DataTable DT_Check = new DataTable();

        //if (ddlSubSection.SelectedItem.Text == "-Select-" && txtDept_Select.SelectedItem.Text == "-Select-")
        //{
        //    SSQL = " Select Auto_id,Name as EmpName,EmpNo,FromDate,ToDate,PerMin as LeaveType from MstPermission where FDate='" + txtDate.Text + "' and Status='1' and CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "' ";
        //    DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
        //    Repeater1.DataSource = DT_Check;
        //    Repeater1.DataBind();
        //}
        //else if (txtDept_Select.SelectedItem.Text == "-Select-")
        //{
        //    SSQL = " Select Auto_id,Name as EmpName,EmpNo,FromDate,ToDate,PerMin as LeaveType from MstPermission where FDate='" + txtDate.Text + "' and Status='1' and CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "' ";
        //    DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
        //    Repeater1.DataSource = DT_Check;
        //    Repeater1.DataBind();
        //}
        //else if (txtDept_Select.SelectedItem.Text != "-Select-" && ddlSubSection.SelectedItem.Text == "-Select-")
        //{
        //    SSQL = " Select a.Auto_id,a.Name as EmpName,a.EmpNo,a.FromDate,a.ToDate,a.PerMin as LeaveType from MstPermission a inner join employee_mst b on a.empno=b.empno and a.CCode=b.CompCode and a.LCode=b.LocCode  where a.FDate='" + txtDate.Text + "' and b.DeptName='" + txtDept_Select.SelectedItem.Text + "' and Status='1' and a.CCode='" + SessionCcode + "' and a.LCode='" + SessionLcode + "' ";
        //    DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
        //    Repeater1.DataSource = DT_Check;
        //    Repeater1.DataBind();
        //}

        //else if (txtDept_Select.SelectedItem.Text != "-Select-" && ddlSubSection.SelectedItem.Text != "-Select-")
        //{
        //    SSQL = " Select a.Auto_id,a.Name as EmpName,a.EmpNo,a.FromDate,a.ToDate,a.PerMin as LeaveType from MstPermission a inner join employee_mst b on a.empno=b.empno and a.CCode=b.CompCode and a.LCode=b.LocCode where a.FDate='" + txtDate.Text + "' and b.DeptName='" + txtDept_Select.SelectedItem.Text + "' and b.SubSection='" + ddlSubSection.SelectedItem.Text + "' and Status='1' and a.CCode='" + SessionCcode + "' and a.LCode='" + SessionLcode + "' ";
        //    DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
        //    Repeater1.DataSource = DT_Check;
        //    Repeater1.DataBind();
        //}
        SSQL = " Select 'Permission' LeaveType,''Reason,a.Applied_on [AppliedOn],a.FromDate [FDate],a.ToDate [TDate],a.Auto_id,a.Name as EmpName,a.EmpNo,a.FromDate,a.ToDate,a.PerMin [Days] from MstPermission a inner join employee_mst b on a.empno=b.empno and a.CCode=b.CompCode";
        SSQL = SSQL + " and a.LCode=b.LocCode  where (b.Report_Person_ID = '" + SessionUserID + "' or b.Report_Person_ID1 = '" + SessionUserID + "') and Status='1' and a.CCode='" + SessionCcode + "' and a.LCode='" + SessionLcode + "' ";
        SSQL = SSQL + " And Convert(Datetime,a.FDate,103) >=Convert(Datetime,'" + txtDate.Text + "',103) And Convert(Datetime,a.FDate,103) <=Convert(Datetime,'" + txtToDate.Text + "',103) order by Applied_on ASC ";
        DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
        Repeater1.DataSource = DT_Check;
        Repeater1.DataBind();
        ViewState["ItemTable"] = Repeater1.DataSource;

    }
    private void Load_Data_OnDuty()
    {
        string SSQL = "";
        DataTable DT_Check = new DataTable();

        //if (ddlSubSection.SelectedItem.Text == "-Select-" && txtDept_Select.SelectedItem.Text == "-Select-")
        //{
        //    SSQL = " Select Auto_id,EmpName,TokenNo as EmpNo,OnDutyFromDate as FromDate,OnDutyToDate as ToDate,Reason as LeaveType from OnDuty_Mst where OnDutyFromDate='" + txtDate.Text + "' and Status='1' and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
        //    DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
        //    Repeater1.DataSource = DT_Check;
        //    Repeater1.DataBind();
        //}
        //else if (txtDept_Select.SelectedItem.Text == "-Select-")
        //{
        //    SSQL = " Select Auto_id,EmpName,TokenNo as EmpNo,OnDutyFromDate as FromDate,OnDutyToDate as ToDate,Reason as LeaveType from OnDuty_Mst where OnDutyFromDate='" + txtDate.Text + "' and Status='1' and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'  ";
        //    DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
        //    Repeater1.DataSource = DT_Check;
        //    Repeater1.DataBind();
        //}
        //else if (txtDept_Select.SelectedItem.Text != "-Select-" && ddlSubSection.SelectedItem.Text == "-Select-")
        //{
        //    SSQL = " Select a.Auto_id,a.EmpName,a.TokenNo as EmpNo,a.OnDutyFromDate as FromDate,a.OnDutyToDate as ToDate,a.Reason as LeaveType from OnDuty_Mst a inner join employee_mst b on a.TokenNo=b.empno and a.CompCode=b.CompCode and a.LocCode=b.LocCode  where a.OnDutyFromDate='" + txtDate.Text + "' and b.DeptName='" + txtDept_Select.SelectedItem.Text + "' and Status='1' and a.CompCode='" + SessionCcode + "' and a.LocCode='" + SessionLcode + "' ";
        //    DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
        //    Repeater1.DataSource = DT_Check;
        //    Repeater1.DataBind();
        //}

        //else if (txtDept_Select.SelectedItem.Text != "-Select-" && ddlSubSection.SelectedItem.Text != "-Select-")
        //{
        //    SSQL = " Select a.Auto_id,a.EmpName,a.TokenNo as EmpNo,a.OnDutyFromDate as FromDate,a.OnDutyToDate as ToDate,a.Reason as LeaveType from OnDuty_Mst a inner join employee_mst b on a.TokenNo=b.empno and a.CompCode=b.CompCode and a.LocCode=b.LocCode where a.OnDutyFromDate='" + txtDate.Text + "' and b.DeptName='" + txtDept_Select.SelectedItem.Text + "' and b.SubSection='" + ddlSubSection.SelectedItem.Text + "' and Status='1' and a.CompCode='" + SessionCcode + "' and a.LocCode='" + SessionLcode + "' ";
        //    DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
        //    Repeater1.DataSource = DT_Check;
        //    Repeater1.DataBind();
        //}

        SSQL = " Select 'OnDuty' LeaveType,a.Applied_on [AppliedOn],a.FDate,a.TDate, a.Auto_id,a.EmpName,a.TokenNo as EmpNo,a.OnDutyFromDate as FromDate,a.OnDutyToDate as ToDate,a.Reason,a.Days from OnDuty_Mst a inner join employee_mst b on a.TokenNo=b.empno";
        SSQL = SSQL + " and a.CompCode=b.CompCode and a.LocCode=b.LocCode  where (b.Report_Person_ID = '" + SessionUserID + "' or b.Report_Person_ID1 = '" + SessionUserID + "') and Status='1' and a.CompCode='" + SessionCcode + "' and a.LocCode='" + SessionLcode + "' ";
        SSQL = SSQL + " And Convert(Datetime,a.OnDutyFromDate,103) >= Convert(Datetime,'" + txtDate.Text + "',103) And Convert(Datetime,a.OnDutyFromDate,103) <= Convert(Datetime,'" + txtToDate.Text + "',103) order by Applied_on asc ";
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
        if (RdbLeave.SelectedValue == "0")
        {
            Load_Data_Leave();
        }
        else if (RdbLeave.SelectedValue == "1")
        {
            Load_Data_Permission();

        }
        else
        {
            Load_Data_OnDuty();
        }
        //DateTime dtime = Convert.ToDateTime(txtDate.Text.ToString());

    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        string SSQL = "";
        DataTable DT_Check = new DataTable();
        bool ErrFlag = false;

        if (RdbLeave.SelectedValue == "0")
        {
            DateTime dtime = Convert.ToDateTime(txtDate.Text.ToString());
            SSQL = " Select a.Auto_id,a.Empname as FirstName,a.EmpNo,a.DeptName,a.FromDate,a.ToDate,a.LeaveType from Leave_Register_Mst a inner join employee_mst b a.ExistingCode=b.ExistingCode and a.CompCode=b.CompCode and a.LocCode=b.LocCode";
            SSQL = SSQL + " where a.FromDate='" + dtime.ToString("dd/MM/yyyy") + "' and a.CompCode='" + SessionCcode + "' and a.LocCode='" + SessionLcode + "' ";
            DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            for (int i = 0; i < DT_Check.Rows.Count; i++)
            {
                SSQL = "Insert Into LeaveApproval(Ccode,Lcode,EmpName,Dept,TokenNo,FromDate,ToDate,LeaveType,TranDate,Status,SubSection,LeaveOption) Values('" + SessionCcode + "',";
                SSQL = SSQL + " '" + SessionLcode + "','" + DT_Check.Rows[i]["FirstName"].ToString() + "','" + DT_Check.Rows[i]["DeptName"].ToString() + "','" + DT_Check.Rows[i]["ExistingCode"].ToString() + "','" + DT_Check.Rows[i]["FromDate"].ToString() + "','" + DT_Check.Rows[i]["ToDate"].ToString() + "',";
                SSQL = SSQL + " '" + DT_Check.Rows[i]["LeaveType"].ToString() + "','" + txtDate.Text + "','2','" + ddlSubSection.SelectedItem.Text + "','" + RdbLeave.SelectedItem.Text + "')";
                objdata.RptEmployeeMultipleDetails(SSQL);
            }
        }
        else
        {
            DateTime dtime = Convert.ToDateTime(txtDate.Text.ToString());
            SSQL = " Select a.Auto_id,a.Name as FirstName,a.EmpNo,a.DeptName,a.FromDate,a.ToDate,a.PerMin from MstPermission a inner join employee_mst b a.ExistingCode=b.ExistingCode and a.CompCode=b.CompCode and a.LocCode=b.LocCode";
            SSQL = SSQL + " where a.FDate='" + dtime.ToString("dd/MM/yyyy") + "' and a.CCode='" + SessionCcode + "' and a.LCode='" + SessionLcode + "' ";
            DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            for (int i = 0; i < DT_Check.Rows.Count; i++)
            {
                SSQL = "Insert Into LeaveApproval(Ccode,Lcode,EmpName,Dept,TokenNo,FromDate,ToDate,LeaveType,TranDate,Status,SubSection,LeaveOption) Values('" + SessionCcode + "',";
                SSQL = SSQL + " '" + SessionLcode + "','" + DT_Check.Rows[i]["FirstName"].ToString() + "','" + DT_Check.Rows[i]["DeptName"].ToString() + "','" + DT_Check.Rows[i]["EmpNo"].ToString() + "','" + DT_Check.Rows[i]["FromDate"].ToString() + "','" + DT_Check.Rows[i]["ToDate"].ToString() + "',";
                SSQL = SSQL + " '" + DT_Check.Rows[i]["LeaveType"].ToString() + "','" + txtDate.Text + "','2','" + ddlSubSection.SelectedItem.Text + "','" + RdbLeave.SelectedItem.Text + "')";
                objdata.RptEmployeeMultipleDetails(SSQL);
            }

        }

        if (!ErrFlag)
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Leave Processed Successfully..');", true);
            //Load_Data();
        }
    }

    protected void GridDeleteClick(object sender, CommandEventArgs e)
    {
        string SSQL = "";
        DataTable DT_Check = new DataTable();
        bool ErrFlag = false;
        string msg = "";
        string OTid = e.CommandName.ToString();

        //User Rights Check End

        if (RdbLeave.SelectedValue == "0")
        {

            msg = "Leave";
            SSQL = "Update Leave_Register_Mst set Leavestatus='4' where Auto_id='" + OTid + "' And Loccode='" + SessionLcode + "' And CompCode='" + SessionCcode + "'";
            DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            //Mail_Sendting_Single_Employee(OTid);
            Load_Data_Leave();

        }
        else if (RdbLeave.SelectedValue == "1")
        {
            msg = "Permission";
            SSQL = "Update MstPermission set status='4' where Auto_id='" + OTid + "' And Lcode='" + SessionLcode + "' And CCode='" + SessionCcode + "'";
            DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            //Mail_Sendting_Single_Employee(OTid);
            Load_Data_Permission();
        }
        else
        {
            msg = "OnDuty";
            SSQL = "Update OnDuty_Mst set status='4' where Auto_id='" + OTid + "' And Loccode='" + SessionLcode + "' And CompCode='" + SessionCcode + "'";
            DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            //Mail_Sendting_Single_Employee(OTid);
            Load_Data_OnDuty();
        }

        if (!ErrFlag)
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('" + msg + " Cancelled Successfully..');", true);

        }
    }
    protected void GridApprovalClick(object sender, CommandEventArgs e)
    {
        string SSQL = "";
        DataTable DT_Check = new DataTable();
        bool ErrFlag = false;
        string msg = "";
        string OTid = e.CommandArgument.ToString();

        //User Rights Check End
        if (RdbLeave.SelectedValue == "0")
        {
            msg = "Leave";
            SSQL = "Update Leave_Register_Mst set Leavestatus='2' where Auto_id='" + OTid + "' And Loccode='" + SessionLcode + "' And CompCode='" + SessionCcode + "'";
            DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            //Mail_Sendting_Single_Employee(OTid);
            Load_Data_Leave();

        }
        else if (RdbLeave.SelectedValue == "1")
        {
            msg = "Permission";
            SSQL = "Update MstPermission set status='2' where Auto_id='" + OTid + "' And Lcode='" + SessionLcode + "' And CCode='" + SessionCcode + "'";
            DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            //Mail_Sendting_Single_Employee(OTid);
            Load_Data_Permission();
        }
        else
        {
            msg = "OnDuty";
            SSQL = "Update OnDuty_Mst set status='2' where Auto_id='" + OTid + "' And Loccode='" + SessionLcode + "' And CompCode='" + SessionCcode + "'";
            DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            //Mail_Sendting_Single_Employee(OTid);
            Load_Data_OnDuty();
        }

        if (!ErrFlag)
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('" + msg + " Approved Successfully..');", true);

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
                    string Token_No_Str = DT_RPT.Rows[i]["Auto_id"].ToString();
                    
                    //Update
                    //string SSQL = "";
                    // string msg = "";
                    DataTable DT_VH = new DataTable();
                    DataTable dt_Check = new DataTable();

                    //Leave
                    if (RdbLeave.SelectedValue == "0")
                    {
                        msg = "Leave";
                        SSQL = "Update Leave_Register_Mst set Leavestatus='2' where Auto_id='" + DT_RPT.Rows[i]["Auto_id"].ToString() + "' And Loccode='" + SessionLcode + "' And CompCode='" + SessionCcode + "'";
                        DT_Check = objdata.RptEmployeeMultipleDetails(SSQL); 
                        Mail_Checking = true;
                        //Mail_Sendting_Single_Employee(DT_RPT.Rows[i]["Auto_id"].ToString());

                    }
                    //Permission
                    else if (RdbLeave.SelectedValue == "1")
                    {
                        msg = "Permission";
                        SSQL = "Update MstPermission set status='2' where Auto_id='" + DT_RPT.Rows[i]["Auto_id"].ToString() + "' And Lcode='" + SessionLcode + "' And CCode='" + SessionCcode + "'";
                        DT_Check = objdata.RptEmployeeMultipleDetails(SSQL); 
                        Mail_Checking = true;
                        //Mail_Sendting_Single_Employee(DT_RPT.Rows[i]["Auto_id"].ToString());

                    }
                    //Onduty
                    else
                    {
                        msg = "OnDuty";
                        SSQL = "Update OnDuty_Mst set status='2' where Auto_id='" + DT_RPT.Rows[i]["Auto_id"].ToString() + "' And Loccode='" + SessionLcode + "' And CompCode='" + SessionCcode + "'";
                        DT_Check = objdata.RptEmployeeMultipleDetails(SSQL); 
                        Mail_Checking = true;
                        //Mail_Sendting_Single_Employee(DT_RPT.Rows[i]["Auto_id"].ToString());

                    }

                }
                //Load_Data_Leave();
                //Load_Data_Permission();
                //Load_Data_OnDuty();

            }
            //Load_OLD_data();
            btnSearch_Click(sender, e);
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

        bool Mail_Checking = false;
        DataTable DT_Check = new DataTable();
        DT_Check = (DataTable)ViewState["ItemTable"];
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
                    string Token_No_Str = DT_Check.Rows[i]["Auto_id"].ToString(); 
                    //Update
                    string SSQL = "";
                    string msg = "";
                    DataTable DT_VH = new DataTable();
                    DataTable dt_Check = new DataTable();

                    //Leave
                    if (RdbLeave.SelectedValue == "0")
                    {
                        msg = "Leave";
                        SSQL = "Update Leave_Register_Mst set Leavestatus='4' where Auto_id='" + DT_Check.Rows[i]["Auto_id"].ToString() + "' And Loccode='" + SessionLcode + "' And CompCode='" + SessionCcode + "'";
                        dt_Check = objdata.RptEmployeeMultipleDetails(SSQL); 
                        Mail_Checking = true;
                        //Mail_Sendting_Single_Employee(DT_Check.Rows[i]["Auto_id"].ToString());


                    }
                    //Permission
                    else if (RdbLeave.SelectedValue == "1")
                    {
                        msg = "Permission";
                        SSQL = "Update MstPermission set status='4' where Auto_id='" + DT_Check.Rows[i]["Auto_id"].ToString() + "' And Lcode='" + SessionLcode + "' And CCode='" + SessionCcode + "'";
                        dt_Check = objdata.RptEmployeeMultipleDetails(SSQL); 
                        Mail_Checking = true;
                        //Mail_Sendting_Single_Employee(DT_Check.Rows[i]["Auto_id"].ToString());

                    }
                    //Onduty
                    else
                    {
                        msg = "OnDuty";
                        SSQL = "Update OnDuty_Mst set status='4' where Auto_id='" + DT_Check.Rows[i]["Auto_id"].ToString() + "' And Loccode='" + SessionLcode + "' And CompCode='" + SessionCcode + "'";
                        dt_Check = objdata.RptEmployeeMultipleDetails(SSQL); 
                        Mail_Checking = true;
                        //Mail_Sendting_Single_Employee(DT_Check.Rows[i]["Auto_id"].ToString());

                    }

                }
                // Load_OLD_data();

            }
            btnSearch_Click(sender, e);
            ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "script", "ProgressBarHide();", true);
            if (Mail_Checking == true)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Rejected Successfully...');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert(' Not Rejected...');", true);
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

        if (RdbLeave.SelectedValue == "0")
        {
            query = "Select EmpNo,FromDate,ToDate,LeaveType,LeaveStatus from Leave_Register_Mst where Auto_ID='" + AutoID + "' and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
            DT = objdata.RptEmployeeMultipleDetails(query);

            Token_No_Str = DT.Rows[0]["EmpNo"].ToString();
            Fromdate = DT.Rows[0]["FromDate"].ToString();
            Todate = DT.Rows[0]["ToDate"].ToString();
            LeaveType = DT.Rows[0]["LeaveType"].ToString();
            Status = DT.Rows[0]["LeaveStatus"].ToString();

            if (Status == "2")
            {
                Mail_Subject = "Your " + LeaveType + " From : " + Fromdate + " TO : " + Todate + " is Approved by Level 2";
            }
            else
            {
                Mail_Subject = "Your " + LeaveType + " From : " + Fromdate + " TO : " + Todate + " is Rejected by Level 2";
            }

        }
        else if (RdbLeave.SelectedValue == "1")
        {
            query = "Select EmpNo,FromDate,ToDate,FDate,TDate,Status from MstPermission where Auto_ID='" + AutoID + "' and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
            DT = objdata.RptEmployeeMultipleDetails(query);

            Token_No_Str = DT.Rows[0]["EmpNo"].ToString();
            Fromdate = DT.Rows[0]["FDate"].ToString();
            Todate = DT.Rows[0]["TDate"].ToString();
            FromTime = DT.Rows[0]["FromDate"].ToString();
            ToTime = DT.Rows[0]["ToDate"].ToString();
            Status = DT.Rows[0]["Status"].ToString();

            if (Status == "2")
            {
                Mail_Subject = "Your Applied Permission From: " + Fromdate + " TO : " + Todate + " & Timing:" + FromTime + "-" + ToTime + " is Approved by Level 2";
            }
            else
            {
                Mail_Subject = "Your Applied Permission From: " + Fromdate + " TO : " + Todate + " & Timing: " + FromTime + "-" + ToTime + " is Rejected by Level 2";
            }

        }
        else
        {
            query = "Select TokenNo,ONDutyFromDate,ONDutyToDate,Days,Status from OnDuty_Mst where Auto_ID='" + AutoID + "' and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
            DT = objdata.RptEmployeeMultipleDetails(query);

            Token_No_Str = DT.Rows[0]["TokenNo"].ToString();
            Fromdate = DT.Rows[0]["ONDutyFromDate"].ToString();
            Todate = DT.Rows[0]["ONDutyToDate"].ToString();
            FromTime = DT.Rows[0]["Days"].ToString();
            Status = DT.Rows[0]["Status"].ToString();

            if (Status == "2")
            {
                Mail_Subject = "Your Applied OnDuty From:" + Fromdate + " TO :" + Todate + " & Days/Hours:" + FromTime + " is Approved by Level 2";
            }
            else
            {
                Mail_Subject = "Your Applied OnDuty From:" + Fromdate + " TO :" + Todate + " & Days/Hours:" + FromTime + " is Rejected by Level 2";
            }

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
}