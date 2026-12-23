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
using System.IO;

public partial class EMP_Portal_LeaveApproval : System.Web.UI.Page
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
    string SessionUserType;
    protected void Page_Load(object sender, EventArgs e)
    {
        try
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
            SessionUserType = Session["UserType"].ToString();
            //SessionFinYearCode = Session["FinYearCode"].ToString();
            //SessionFinYearVal = Session["FinYear"].ToString();

            if (!IsPostBack)
            {
                Page.Title = "PRECOT TMS:: Leave & Permission Approval";

                Load_Department();
                Load_SubSection();
                Initial_Data_Referesh();
                txtDate.Text = DateTime.Now.ToString("01/MM/yyyy");
                txtToDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
                RdbLeave_OnSelectedIndexChanged(sender, e);

                if (SessionUserType != "System Admin")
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
        catch (Exception ex)
        {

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
        try
        {
            string SSQL = "";
            DataTable DT_Check = new DataTable();

            //if (ddlSubSection.SelectedItem.Text == "-Select-" && txtDept_Select.SelectedItem.Text == "-Select-")
            //{
            //    SSQL = " Select Auto_id,Empname,EmpNo,FromDate,ToDate,LeaveType from Leave_Register_Mst where FromDate='" + txtDate.Text + "' and LeaveStatus='0' and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
            //    DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            //    Repeater1.DataSource = DT_Check;
            //    Repeater1.DataBind();
            //}
            //else if (txtDept_Select.SelectedItem.Text == "-Select-")
            //{
            //    SSQL = " Select Auto_id,Empname,EmpNo,FromDate,ToDate,LeaveType from Leave_Register_Mst where FromDate='" + txtDate.Text + "' and LeaveStatus='0' and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
            //    DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            //    Repeater1.DataSource = DT_Check;
            //    Repeater1.DataBind();
            //}
            //else if (txtDept_Select.SelectedItem.Text != "-Select-" && ddlSubSection.SelectedItem.Text == "-Select-")
            //{
            //    SSQL = " Select a.Auto_id,a.Empname,a.EmpNo,a.FromDate,a.ToDate,a.LeaveType from Leave_Register_Mst a inner join employee_mst b on a.ExistingCode=b.ExistingCode and a.CompCode=b.CompCode and a.LocCode=b.LocCode  where a.FromDate='" + txtDate.Text + "' and b.DeptName='" + txtDept_Select.SelectedItem.Text + "' and LeaveStatus='0' and a.CompCode='" + SessionCcode + "' and a.LocCode='" + SessionLcode + "' ";
            //    DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            //    Repeater1.DataSource = DT_Check;
            //    Repeater1.DataBind();
            //}

            //else if (txtDept_Select.SelectedItem.Text != "-Select-" && ddlSubSection.SelectedItem.Text != "-Select-")
            //{
            //    SSQL = " Select a.Auto_id,a.Empname,a.EmpNo,a.FromDate,a.ToDate,a.LeaveType from Leave_Register_Mst a inner join employee_mst b on a.ExistingCode=b.ExistingCode and a.CompCode=b.CompCode and a.LocCode=b.LocCode where a.FromDate='" + txtDate.Text + "' and b.DeptName='" + txtDept_Select.SelectedItem.Text + "' and b.SubSection='" + ddlSubSection.SelectedItem.Text + "' and LeaveStatus='0' and a.CompCode='" + SessionCcode + "' and a.LocCode='" + SessionLcode + "' ";
            //    DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            //    Repeater1.DataSource = DT_Check;
            //    Repeater1.DataBind();
            //}
            SSQL = "Select * from (";

            SSQL = SSQL + " Select '' FDate,'' TDate,a.Appliedon[AppliedOn], a.Auto_id,a.Empname,a.EmpNo,a.FromDate,a.ToDate,a.LeaveType,a.Reason,";
            SSQL = SSQL + " a.TotalDays[Days] from Leave_Register_Mst a inner join employee_mst b on a.ExistingCode=b.ExistingCode and a.CompCode=b.CompCode";
            SSQL = SSQL + " and a.LocCode=b.LocCode  where (b.Report_Person_ID='" + SessionUserID + "' or b.Report_Person_ID1='" + SessionUserID + "') ";
            SSQL = SSQL + " and LeaveStatus='0' and a.CompCode='" + SessionCcode + "' and a.LocCode='" + SessionLcode + "' And b.Isactive='Yes'";
            //SSQL = SSQL + " And Convert(Datetime,a.FromDate,103) >=Convert(Datetime,'" + txtDate.Text + "',103) And Convert(Datetime,a.FromDate,103) <=Convert(Datetime,'" + txtToDate.Text + "',103)";

            SSQL = SSQL + " Union All";

            SSQL = SSQL + " Select '' FDate,'' TDate,a.Appliedon[AppliedOn], a.Auto_id,a.Empname,a.EmpNo,a.FromDate,a.ToDate,";
            SSQL = SSQL + " '<span style=background:yellow;padding:5px;border-radius:3px;color:black;font-weight:bold>' + a.LeaveType + ' Cancel Request </span>' as LeaveType,";
            //SSQL = SSQL + " (a.LeaveType + ' Cancel Request') as LeaveType,";
            SSQL = SSQL + " a.Cancel_Reason as Reason,a.TotalDays[Days] ";
            SSQL = SSQL + " From Leave_Register_Mst a inner join employee_mst b on a.ExistingCode=b.ExistingCode and a.CompCode=b.CompCode";
            SSQL = SSQL + " And a.LocCode=b.LocCode  where (b.Report_Person_ID='" + SessionUserID + "' or b.Report_Person_ID1='" + SessionUserID + "') ";
            SSQL = SSQL + " And LeaveStatus='5' and a.CompCode='" + SessionCcode + "' and a.LocCode='" + SessionLcode + "' And b.Isactive='Yes'";
            //SSQL = SSQL + " And Convert(Datetime,a.FromDate,103) >=Convert(Datetime,'" + txtDate.Text + "',103) And Convert(Datetime,a.FromDate,103) <=Convert(Datetime,'" + txtToDate.Text + "',103)";
            SSQL = SSQL + " ) as P order by Appliedon ASC";

            DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            Repeater1.DataSource = DT_Check;
            Repeater1.DataBind();
            ViewState["ItemTable"] = Repeater1.DataSource;
        }
        catch (Exception ex)
        {

        }
    }

    private void Load_Data_Permission()
    {
        try
        {
            string SSQL = "";
            DataTable DT_Check = new DataTable();

            //if (ddlSubSection.SelectedItem.Text == "-Select-" && txtDept_Select.SelectedItem.Text == "-Select-")
            //{
            //    SSQL = " Select Auto_id,Name as EmpName,EmpNo,FromDate,ToDate,PerMin as LeaveType from MstPermission where FDate='" + txtDate.Text + "' and Status='0' and CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "' ";
            //    DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            //    Repeater1.DataSource = DT_Check;
            //    Repeater1.DataBind();
            //}
            //else if (txtDept_Select.SelectedItem.Text == "-Select-")
            //{
            //    SSQL = " Select Auto_id,Name as EmpName,EmpNo,FromDate,ToDate,PerMin as LeaveType from MstPermission where FDate='" + txtDate.Text + "' and Status='0' and CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "' ";
            //    DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            //    Repeater1.DataSource = DT_Check;
            //    Repeater1.DataBind();
            //}
            //else if (txtDept_Select.SelectedItem.Text != "-Select-" && ddlSubSection.SelectedItem.Text == "-Select-")
            //{
            //    SSQL = " Select a.Auto_id,a.Name as EmpName,a.EmpNo,a.FromDate,a.ToDate,a.PerMin as LeaveType from MstPermission a inner join employee_mst b on a.empno=b.empno and a.CCode=b.CompCode and a.LCode=b.LocCode  where a.FDate='" + txtDate.Text + "' and b.DeptName='" + txtDept_Select.SelectedItem.Text + "' and Status='0' and a.CCode='" + SessionCcode + "' and a.LCode='" + SessionLcode + "' ";
            //    DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            //    Repeater1.DataSource = DT_Check;
            //    Repeater1.DataBind();
            //}

            //else if (txtDept_Select.SelectedItem.Text != "-Select-" && ddlSubSection.SelectedItem.Text != "-Select-")
            //{
            //    SSQL = " Select a.Auto_id,a.Name as EmpName,a.EmpNo,a.FromDate,a.ToDate,a.PerMin as LeaveType from MstPermission a inner join employee_mst b on a.empno=b.empno and a.CCode=b.CompCode and a.LCode=b.LocCode where a.FDate='" + txtDate.Text + "' and b.DeptName='" + txtDept_Select.SelectedItem.Text + "' and b.SubSection='" + ddlSubSection.SelectedItem.Text + "' and Status='0' and a.CCode='" + SessionCcode + "' and a.LCode='" + SessionLcode + "' ";
            //    DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            //    Repeater1.DataSource = DT_Check;
            //    Repeater1.DataBind();
            //}

            SSQL = " Select 'Permission' LeaveType,a.FDate as [FDate],a.ToDate [TDate],a.Perm_Reason as Reason ,a.Applied_on [AppliedOn],a.Auto_id,";
            SSQL = SSQL + " a.Name as EmpName,a.EmpNo,a.FromDate,a.ToDate,a.PerMin [Days] from MstPermission a ";
            SSQL = SSQL + " Inner join employee_mst b on a.empno=b.empno and a.CCode=b.CompCode and a.LCode=b.LocCode";
            SSQL = SSQL + " Where (b.Report_Person_ID = '" + SessionUserID + "' or b.Report_Person_ID1 = '" + SessionUserID + "') and Status='0' ";
            SSQL = SSQL + " And a.CCode='" + SessionCcode + "' and a.LCode='" + SessionLcode + "' And b.Isactive='Yes' ";
            SSQL = SSQL + " Order by Applied_on ASC ";

            //And Convert(Datetime,a.FDate,103) >=Convert(Datetime,'" + txtDate.Text + "',103) And Convert(Datetime,a.FDate,103) <=Convert(Datetime,'" + txtToDate.Text + "',103)

            DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            Repeater1.DataSource = DT_Check;
            Repeater1.DataBind();
            ViewState["ItemTable"] = Repeater1.DataSource;
        }
        catch (Exception ex)
        {

        }
    }

    private void Load_Data_OnDuty()
    {
        try
        {
            string SSQL = "";
            DataTable DT_Check = new DataTable();

            //if (ddlSubSection.SelectedItem.Text == "-Select-" && txtDept_Select.SelectedItem.Text == "-Select-")
            //{
            //    SSQL = " Select Auto_id,EmpName,TokenNo as EmpNo,OnDutyFromDate as FromDate,OnDutyToDate as ToDate,Reason as LeaveType from OnDuty_Mst where OnDutyFromDate='" + txtDate.Text + "' and Status='0' and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
            //    DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            //    Repeater1.DataSource = DT_Check;
            //    Repeater1.DataBind();
            //}
            //else if (txtDept_Select.SelectedItem.Text == "-Select-")
            //{
            //    SSQL = " Select Auto_id,EmpName,TokenNo as EmpNo,OnDutyFromDate as FromDate,OnDutyToDate as ToDate,Reason as LeaveType from OnDuty_Mst where OnDutyFromDate='" + txtDate.Text + "' and Status='0' and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'  ";
            //    DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            //    Repeater1.DataSource = DT_Check;
            //    Repeater1.DataBind();
            //}
            //else if (txtDept_Select.SelectedItem.Text != "-Select-" && ddlSubSection.SelectedItem.Text == "-Select-")
            //{
            //    SSQL = " Select a.Auto_id,a.EmpName,a.TokenNo as EmpNo,a.OnDutyFromDate as FromDate,a.OnDutyToDate as ToDate,a.Reason as LeaveType from OnDuty_Mst a inner join employee_mst b on a.TokenNo=b.empno and a.CompCode=b.CompCode and a.LocCode=b.LocCode  where a.OnDutyFromDate='" + txtDate.Text + "' and b.DeptName='" + txtDept_Select.SelectedItem.Text + "' and Status='0' and a.CompCode='" + SessionCcode + "' and a.LocCode='" + SessionLcode + "' ";
            //    DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            //    Repeater1.DataSource = DT_Check;
            //    Repeater1.DataBind();
            //}

            //else if (txtDept_Select.SelectedItem.Text != "-Select-" && ddlSubSection.SelectedItem.Text != "-Select-")
            //{
            //    SSQL = " Select a.Auto_id,a.EmpName,a.TokenNo as EmpNo,a.OnDutyFromDate as FromDate,a.OnDutyToDate as ToDate,a.Reason as LeaveType from OnDuty_Mst a inner join employee_mst b on a.TokenNo=b.empno and a.CompCode=b.CompCode and a.LocCode=b.LocCode where a.OnDutyFromDate='" + txtDate.Text + "' and b.DeptName='" + txtDept_Select.SelectedItem.Text + "' and b.SubSection='" + ddlSubSection.SelectedItem.Text + "' and Status='0' and a.CompCode='" + SessionCcode + "' and a.LocCode='" + SessionLcode + "' ";
            //    DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            //    Repeater1.DataSource = DT_Check;
            //    Repeater1.DataBind();
            //}

            SSQL = " Select WorkType[LeaveType],a.FDate,a.TDate,a.Applied_on[AppliedOn],a.Auto_id,a.EmpName,a.TokenNo as EmpNo,a.OnDutyFromDate as FromDate,a.OnDutyToDate as ToDate,a.Reason,a.Days from OnDuty_Mst a inner join employee_mst b on a.TokenNo=b.empno";
            SSQL = SSQL + " and a.CompCode=b.CompCode and a.LocCode=b.LocCode  where (b.Report_Person_ID = '" + SessionUserID + "' or b.Report_Person_ID1 = '" + SessionUserID + "')";
            SSQL = SSQL + " and Status='0' and a.CompCode='" + SessionCcode + "' and a.LocCode='" + SessionLcode + "' And b.Isactive='Yes'";
            //SSQL = SSQL + " And Convert(Datetime,a.OnDutyFromDate,103) >=Convert(Datetime,'" + txtDate.Text + "',103) And Convert(Datetime,a.OnDutyFromDate,103) <=Convert(Datetime,'" + txtToDate.Text + "',103)";
            SSQL = SSQL + " order by Applied_on ASC ";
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
        try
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
        catch (Exception ex)
        {

        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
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
                    SSQL = SSQL + " '" + DT_Check.Rows[i]["LeaveType"].ToString() + "','" + txtDate.Text + "','1','" + ddlSubSection.SelectedItem.Text + "','" + RdbLeave.SelectedItem.Text + "')";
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
                    SSQL = SSQL + " '" + DT_Check.Rows[i]["LeaveType"].ToString() + "','" + txtDate.Text + "','1','" + ddlSubSection.SelectedItem.Text + "','" + RdbLeave.SelectedItem.Text + "')";
                    objdata.RptEmployeeMultipleDetails(SSQL);
                }

            }

            if (!ErrFlag)
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Leave Processed Successfully..');", true);
                //Load_Data();
            }
        }
        catch (Exception ex)
        {

        }
    }


    protected void GridApprovalClick(object sender, CommandEventArgs e)
    {
        try
        {
            string SSQL = "";

            DataTable DT_Check = new DataTable();
            bool ErrFlag = false;
            string msg = "";
            string OTid = e.CommandArgument.ToString();
            DataTable DT_CAN = new DataTable();
            DataTable dtCheck = new DataTable();


            string EmpName = "";
            string EmpCode = "";
            string FromDate = "";
            string Todate = "";
            string Days = "";
            string Remarks = "";
            string ApprovedBy = "";

            string OD_FTime = "";
            string OD_TTime = "";
            string OD_TotHr = "";
            string OD_Type = "";
            string OD_Session = "";


            DataTable DT_App = new DataTable();

            SSQL = "  Select * from Employee_Mst where CompCode = '" + SessionCcode + "' and LocCode = '" + SessionLcode + "' and ";
            SSQL = SSQL + " EmpNo = '" + SessionUserID + "'";

            DT_App = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT_App.Rows.Count > 0)
            {
                ApprovedBy = DT_App.Rows[0]["FirstName"].ToString();
            }



            if (RdbLeave.SelectedValue == "0")
            {
                SSQL = "Select * from Leave_Register_Mst where Auto_id='" + OTid + "' And Loccode='" + SessionLcode + "' And CompCode='" + SessionCcode + "'";

                DT_CAN = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_CAN.Rows.Count != 0)
                {
                    EmpName = DT_CAN.Rows[0]["EmpName"].ToString();
                    EmpCode = DT_CAN.Rows[0]["EmpNo"].ToString();
                    FromDate = DT_CAN.Rows[0]["FromDate"].ToString();
                    Todate = DT_CAN.Rows[0]["ToDate"].ToString();
                    Days = DT_CAN.Rows[0]["TotalDays"].ToString();
                    Remarks = DT_CAN.Rows[0]["Reason"].ToString();

                    if (DT_CAN.Rows[0]["LeaveStatus"].ToString() == "5")
                    {
                        msg = "Leave Cancel";
                        SSQL = "Update Leave_Register_Mst set Leavestatus='4' where Auto_id='" + OTid + "' And Loccode='" + SessionLcode + "' And CompCode='" + SessionCcode + "'";
                        DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);

                        //Leave Balance Table Delete

                        if (DT_CAN.Rows[0]["LeaveType"].ToString() == "Casual Leave")
                        {
                            if (DT_CAN.Rows.Count != 0)
                            {
                                string From_Date = DT_CAN.Rows[0]["FromDate"].ToString();
                                string Year = From_Date.Substring(6, 4); ;
                                string CL_EmpNo = DT_CAN.Rows[0]["EmpNo"].ToString();

                                SSQL = "Select * from CL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + CL_EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                                SSQL = SSQL + " And Trans_Type <> 'Opening'";
                                dtCheck = objdata.RptEmployeeMultipleDetails(SSQL);
                                if (dtCheck.Rows.Count != 0)
                                {
                                    SSQL = "Delete from CL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + CL_EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                                    SSQL = SSQL + " And Trans_Type <> 'Opening'";
                                    objdata.RptEmployeeMultipleDetails(SSQL);
                                }

                            }
                        }
                        else if (DT_CAN.Rows[0]["LeaveType"].ToString() == "Compensatory Off")
                        {
                            if (DT_CAN.Rows.Count != 0)
                            {
                                string From_Date = DT_CAN.Rows[0]["FromDate"].ToString();
                                string Year = From_Date.Substring(6, 4); ;
                                string CH_EmpNo = DT_CAN.Rows[0]["EmpNo"].ToString();

                                SSQL = "Select * from CF_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + CH_EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                                SSQL = SSQL + " And Trans_Type <> 'Opening'";
                                dtCheck = objdata.RptEmployeeMultipleDetails(SSQL);
                                if (dtCheck.Rows.Count != 0)
                                {
                                    SSQL = "Delete from CF_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + CH_EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                                    SSQL = SSQL + " And Trans_Type <> 'Opening'";
                                    objdata.RptEmployeeMultipleDetails(SSQL);
                                }

                            }

                        }
                        else
                        {
                            if (DT_CAN.Rows.Count != 0)
                            {
                                string From_Date = DT_CAN.Rows[0]["FromDate"].ToString();
                                string Year = From_Date.Substring(6, 4); ;
                                string EL_EmpNo = DT_CAN.Rows[0]["EmpNo"].ToString();

                                SSQL = "Select * from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EL_EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                                SSQL = SSQL + " And Trans_Type <> 'Opening' and LeaveType='" + DT_CAN.Rows[0]["LeaveType"].ToString() + "'";

                                dtCheck = objdata.RptEmployeeMultipleDetails(SSQL);
                                if (dtCheck.Rows.Count != 0)
                                {
                                    SSQL = "Delete from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EL_EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                                    SSQL = SSQL + " And Trans_Type <> 'Opening'  and LeaveType='" + DT_CAN.Rows[0]["LeaveType"].ToString() + "' ";
                                    objdata.RptEmployeeMultipleDetails(SSQL);
                                }

                            }
                        }
                    }
                    else
                    {
                        msg = "Leave";

                        SSQL = "Update Leave_Register_Mst set Leavestatus='3' where Auto_id='" + OTid + "' And Loccode='" + SessionLcode + "' ";
                        SSQL = SSQL + " And CompCode='" + SessionCcode + "'";

                        DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);

                        //Get_Working_Days_Save_DB(EmpCode, FromDate, Todate);

                        TransactionNoGenerate Conversion_Fun = new TransactionNoGenerate();

                        Conversion_Fun.Get_Working_Days_Save_DB(SessionCcode, SessionLcode, SessionUserName, EmpCode, FromDate, Todate, "Manual");
                    }
                }
                Load_Data_Leave();

            }
            else if (RdbLeave.SelectedValue == "1")
            {
                DataTable DT = new DataTable();

                SSQL = "Select * from MstPermission Where Auto_id='" + OTid + "' And Lcode='" + SessionLcode + "' And CCode='" + SessionCcode + "'";

                DT = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT.Rows.Count > 0)
                {
                    EmpName = DT.Rows[0]["Name"].ToString();
                    EmpCode = DT.Rows[0]["EmpNo"].ToString();
                    FromDate = DT.Rows[0]["FDate"].ToString();
                    Todate = DT.Rows[0]["TDate"].ToString();
                    Days = DT.Rows[0]["Month"].ToString() + " / " + DT.Rows[0]["PerMin"].ToString() + " hr";
                    Remarks = DT.Rows[0]["Perm_Reason"].ToString();

                    msg = "Permission";
                    SSQL = "Update MstPermission set status='3' where Auto_id='" + OTid + "' And Lcode='" + SessionLcode + "' And CCode='" + SessionCcode + "'";
                    DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                    // Mail_Sendting_Single_Employee(OTid);

                    //Get_Working_Days_Save_DB(EmpCode, FromDate, Todate);

                    TransactionNoGenerate Conversion_Fun = new TransactionNoGenerate();

                    Conversion_Fun.Get_Working_Days_Save_DB(SessionCcode, SessionLcode, SessionUserName, EmpCode, FromDate, Todate, "Manual");

                    Load_Data_Permission();
                }
            }
            else
            {
                msg = "OnDuty";
                SSQL = "Update OnDuty_Mst set status='3' where Auto_id='" + OTid + "' And Loccode='" + SessionLcode + "' And CompCode='" + SessionCcode + "'";
                objdata.RptEmployeeMultipleDetails(SSQL);

                Load_Data_OnDuty();

                SSQL = "select ONDutyFromDate[TranDate],* from OnDuty_Mst where Auto_ID='" + OTid + "' and Status='3' ";
                SSQL = SSQL + " and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";

                DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_Check.Rows.Count > 0)
                {

                    EmpName = DT_Check.Rows[0]["EmpName"].ToString();
                    EmpCode = DT_Check.Rows[0]["TokenNo"].ToString();
                    FromDate = DT_Check.Rows[0]["ONDutyFromDate"].ToString();
                    Todate = DT_Check.Rows[0]["ONDutyToDate"].ToString();
                    Days = DT_Check.Rows[0]["Days"].ToString();
                    Remarks = DT_Check.Rows[0]["Reason"].ToString();
                    OD_Session = DT_Check.Rows[0]["Session"].ToString();
                    OD_TTime = DT_Check.Rows[0]["FDate"].ToString();
                    OD_FTime = DT_Check.Rows[0]["TDate"].ToString();
                    OD_Type = DT_Check.Rows[0]["WorkType"].ToString();
                    OD_TotHr = DT_Check.Rows[0]["Total_hrs"].ToString();

                    string Year = DT_Check.Rows[0]["TranDate"].ToString();
                    string Days_1 = DT_Check.Rows[0]["Days"].ToString();
                    string YR = Year.Substring(6, 4);

                    if (DT_Check.Rows[0]["WorkType"].ToString() == "Work On Holiday")
                    {
                        SSQL = "Insert into CF_Credit_Days_Mst(EmpNo,EL_Days,EL_Year,LocCode,CompCode,TransDate)";
                        SSQL = SSQL + "values ('" + DT_Check.Rows[0]["TokenNo"].ToString() + "','" + Days + "','" + YR + "','" + SessionLcode + "',";
                        SSQL = SSQL + " '" + SessionCcode + "','" + Convert.ToDateTime(DT_Check.Rows[0]["TranDate"]).ToString("dd/MM/yyyy") + "')";

                        objdata.RptEmployeeMultipleDetails(SSQL);

                        SSQL = "Insert Into CF_Credit_Ledger_Det(CompCode,LocCode,EL_Year,EmpNo,Trans_Type,Trans_Date,Trans_Date_Str,Add_Days,Minus_Days,";
                        SSQL = SSQL + " Reason) values('" + SessionCcode + "','" + SessionLcode + "','" + YR + "','" + DT_Check.Rows[0]["TokenNo"].ToString() + "',";
                        SSQL = SSQL + "'Opening','" + Convert.ToDateTime(DT_Check.Rows[0]["TranDate"]).ToString("MMM d yyyy hh:mm tt") + "',";
                        SSQL = SSQL + " '" + Convert.ToDateTime(DT_Check.Rows[0]["TranDate"]).ToString("dd/MM/yyyy") + "','" + Days + "','0.00',";
                        SSQL = SSQL + " '" + Remarks + "')";

                        objdata.RptEmployeeMultipleDetails(SSQL);

                    }
                    else if (DT_Check.Rows[0]["WorkType"].ToString() == "Extra Hours")
                    {

                        //if (Convert.ToDecimal(OD_TotHr) > 7)
                        //{
                        //    Days = "1.00";
                        //}
                        //else
                        //{
                        //    Days = "0.5";
                        //}

                        SSQL = "Insert into CF_Credit_Days_Mst(EmpNo,EL_Days,EL_Year,LocCode,CompCode,TransDate)";
                        SSQL = SSQL + "values ('" + DT_Check.Rows[0]["TokenNo"].ToString() + "','" + Days + "','" + YR + "','" + SessionLcode + "',";
                        SSQL = SSQL + " '" + SessionCcode + "','" + Convert.ToDateTime(DT_Check.Rows[0]["TranDate"]).ToString("dd/MM/yyyy") + "')";

                        objdata.RptEmployeeMultipleDetails(SSQL);

                        SSQL = "Insert Into CF_Credit_Ledger_Det(CompCode,LocCode,EL_Year,EmpNo,Trans_Type,Trans_Date,Trans_Date_Str,Add_Days,Minus_Days,";
                        SSQL = SSQL + " Reason) values('" + SessionCcode + "','" + SessionLcode + "','" + YR + "','" + DT_Check.Rows[0]["TokenNo"].ToString() + "',";
                        SSQL = SSQL + "'Opening','" + Convert.ToDateTime(DT_Check.Rows[0]["TranDate"]).ToString("MMM d yyyy hh:mm tt") + "',";
                        SSQL = SSQL + " '" + Convert.ToDateTime(DT_Check.Rows[0]["TranDate"]).ToString("dd/MM/yyyy") + "','" + Days + "','0.00',";
                        SSQL = SSQL + " '" + Remarks + "')";

                        objdata.RptEmployeeMultipleDetails(SSQL);
                    }
                }

                TransactionNoGenerate Conversion_Fun = new TransactionNoGenerate();

                Conversion_Fun.Get_Working_Days_Save_DB(SessionCcode, SessionLcode, SessionUserName, EmpCode, FromDate, Todate, "Manual");

            }

            if (!ErrFlag)
            {
                string To_Address = "";

                DataTable DT_LCode = new DataTable();

                SSQL = " Select Country from LocationMst where LCode='" + SessionLcode + "'";

                DT_LCode = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_LCode.Rows.Count > 0)
                {
                    To_Address = DT_LCode.Rows[0]["Country"].ToString();
                }

                string Mail_Body = "";

                System.Net.Mail.MailMessage message = new System.Net.Mail.MailMessage();

                // To_Address = "deebhaghavel@scoto.in";

                //string Cc_Address = "";
                //DataTable DT_Loc_Hr = new DataTable();

                //SSQL = " Select mailid from Employee_Mst where LCode='" + SessionLcode + "'";

                //DT_Loc_Hr = objdata.RptEmployeeMultipleDetails(SSQL);

                //if (DT_Loc_Hr.Rows.Count > 0)
                //{
                //    Cc_Address = DT_Loc_Hr.Rows[0]["Country"].ToString();
                //}


                message.To.Add(To_Address);

                if (RdbLeave.SelectedValue == "0")
                {
                    message.Subject = "Leave Approval Details";

                    message.From = new System.Net.Mail.MailAddress("Leave Request<automail@precot.com>", "Leave Request Approval");

                    message.IsBodyHtml = true;

                    if (To_Address == "")
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Reporting Person Mail Id Missing...');", true);
                    }


                    Mail_Body = @"<Html><body><b>Respected Sir/Madam</b> ";

                    Mail_Body = Mail_Body + " <p>Leave Approved.</p>";

                    Mail_Body = Mail_Body + " <p><b>Employee's Name :</b> " + EmpName + " - [" + EmpCode + "]</p>";
                    Mail_Body = Mail_Body + " <p>I would like to request a day off on " + FromDate + " - " + Todate + "  -  ";
                    Mail_Body = Mail_Body + " [" + Days + " ].<br>";
                    Mail_Body = Mail_Body + " <br><b>Reason :</b> <br> " + Remarks + " <br>";
                    Mail_Body = Mail_Body + " <br><br><b> This mail Auto-Generate Don't Reply...</b></p>";
                    Mail_Body = Mail_Body + " <p>Sincerely,<br>" + ApprovedBy + "</p>";

                    Mail_Body = Mail_Body + " </body></html>";
                }
                else if (RdbLeave.SelectedValue == "1")
                {
                    message.Subject = "Permission Approval Details";

                    message.From = new System.Net.Mail.MailAddress("Permission Approval<automail@precot.com>", "Permission Approval");

                    message.IsBodyHtml = true;

                    if (To_Address == "")
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Reporting Person Mail Id Missing...');", true);
                    }

                    Mail_Body = @"<Html><body><b>Respected Sir/Madam</b> ";
                    Mail_Body = Mail_Body + " <p>Permission Approved.</p>";
                    Mail_Body = Mail_Body + " <p><b>Employee's Name :</b> " + EmpName + " - [" + EmpCode + "]</p>";
                    Mail_Body = Mail_Body + " <p>I would like to request a Permission on " + FromDate + " To " + Todate + ",";
                    Mail_Body = Mail_Body + " [" + Days + "].<br>";
                    Mail_Body = Mail_Body + " <br><b>Reason :</b> <br> " + Remarks + " <br>";

                    Mail_Body = Mail_Body + " <br><br><b> This mail Auto-Generate Don't Reply...</b></p>";
                    Mail_Body = Mail_Body + " <p>Sincerely,<br>" + ApprovedBy + "</p>";
                }
                else
                {
                    message.Subject = "OnDuty Approval Details";

                    message.From = new System.Net.Mail.MailAddress("Permission Approval<automail@precot.com>", "Permission Approval");

                    message.IsBodyHtml = true;

                    if (To_Address == "")
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Reporting Person Mail Id Missing...');", true);
                    }

                    Mail_Body = @"<Html><body><b>Respected Sir/Madam</b> ";
                    Mail_Body = Mail_Body + " <p><b>Employee's Name :</b> " + EmpName + " - [" + EmpCode + "]</p>";

                    if (OD_Session == "Full Day")
                    {
                        Mail_Body = Mail_Body + " <p>" + OD_Type + " on " + FromDate + " To " + Todate + ",";
                        Mail_Body = Mail_Body + " [" + Days + " Days].<br>";
                    }
                    else
                    {
                        Mail_Body = Mail_Body + " <p>" + OD_Type + " on " + OD_FTime + " To " + OD_TTime + ",";
                        Mail_Body = Mail_Body + " [" + OD_TotHr + " Hours].<br>";
                    }

                    Mail_Body = Mail_Body + " <br><b>Reason :</b> <br> " + Remarks + " <br>";

                    Mail_Body = Mail_Body + " <br><br><b> This mail Auto-Generate Don't Reply...</b></p>";
                    Mail_Body = Mail_Body + " <p>Sincerely,<br>" + ApprovedBy + "</p>";

                    Mail_Body = Mail_Body + " </body></html>";
                }

                message.Body = Mail_Body;

                SmtpClient smtp = new SmtpClient();
                smtp.Host = "smtp-mail.outlook.com";   // We use gmail as our smtp client
                smtp.Port = 587;
                smtp.EnableSsl = true;
                smtp.UseDefaultCredentials = true;
                smtp.Credentials = new System.Net.NetworkCredential("automail@precot.com", "vty@Sx5/ED");

                smtp.Send(message);

                message.Attachments.Dispose();

                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('" + msg + " Approved Successfully..');", true);

            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void GridDeleteClick(object sender, CommandEventArgs e)
    {
        try
        {
            string SSQL = "";
            DataTable DT_Check = new DataTable();
            bool ErrFlag = false;
            string msg = "";
            string OTid = e.CommandName.ToString();

            //User Rights Check End

            if (RdbLeave.SelectedValue == "0")
            {
                //get FromData And Machine ID
                DataTable DT_VH = new DataTable();
                DataTable dt_Check = new DataTable();
                SSQL = "Select * from Leave_Register_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Auto_ID='" + OTid + "'";
                DT_VH = objdata.RptEmployeeMultipleDetails(SSQL);
                if (DT_VH.Rows.Count != 0)
                {
                    string From_Date = DT_VH.Rows[0]["FromDate"].ToString();
                    string Year = From_Date.Substring(6, 4);
                    string EmpNo = DT_VH.Rows[0]["EmpNo"].ToString();

                    //if (DT_VH.Rows[0]["LeaveType"].ToString() == "Earned Leave")
                    //{
                    //    SSQL = "Select * from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    //    SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                    //    SSQL = SSQL + " And Trans_Type <> 'Opening'";
                    //    dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                    //    if (dt_Check.Rows.Count != 0)
                    //    {
                    //        SSQL = "Delete from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    //        SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                    //        SSQL = SSQL + " And Trans_Type <> 'Opening'";
                    //        objdata.RptEmployeeMultipleDetails(SSQL);
                    //    }
                    //}


                    if (DT_VH.Rows[0]["LeaveType"].ToString() == "Casual Leave")
                    {
                        SSQL = "Select * from CL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                        SSQL = SSQL + " And Trans_Type <> 'Opening'";
                        dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (dt_Check.Rows.Count != 0)
                        {
                            SSQL = "Delete from CL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                            SSQL = SSQL + " And Trans_Type <> 'Opening'";
                            objdata.RptEmployeeMultipleDetails(SSQL);
                        }
                    }
                    else if (DT_VH.Rows[0]["LeaveType"].ToString() == "Compensatory Off")
                    {
                        SSQL = "Select * from CF_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                        SSQL = SSQL + " And Trans_Type <> 'Opening'";
                        dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (dt_Check.Rows.Count != 0)
                        {
                            SSQL = "Delete from CF_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                            SSQL = SSQL + " And Trans_Type <> 'Opening'";
                            objdata.RptEmployeeMultipleDetails(SSQL);
                        }

                    }
                    else
                    {
                        SSQL = "Select * from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                        SSQL = SSQL + " And Trans_Type <> 'Opening' and LeaveType='" + DT_VH.Rows[0]["LeaveType"].ToString() + "'";

                        dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (dt_Check.Rows.Count != 0)
                        {
                            SSQL = "Delete from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                            SSQL = SSQL + " And Trans_Type <> 'Opening' and LeaveType='" + DT_VH.Rows[0]["LeaveType"].ToString() + "' ";

                            objdata.RptEmployeeMultipleDetails(SSQL);
                        }
                    }
                }

                msg = "Leave";
                SSQL = "Update Leave_Register_Mst set Leavestatus='4' where Auto_id='" + OTid + "' And Loccode='" + SessionLcode + "' And CompCode='" + SessionCcode + "'";
                DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                // Mail_Sendting_Single_Employee(OTid);
                Load_Data_Leave();

            }
            else if (RdbLeave.SelectedValue == "1")
            {
                msg = "Permission";
                SSQL = "Update MstPermission set status='4' where Auto_id='" + OTid + "' And Lcode='" + SessionLcode + "' And CCode='" + SessionCcode + "'";
                // Mail_Sendting_Single_Employee(OTid);
                DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                Load_Data_Permission();
            }
            else
            {
                msg = "OnDuty";
                SSQL = "Update OnDuty_Mst set status='4' where Auto_id='" + OTid + "' And Loccode='" + SessionLcode + "' And CompCode='" + SessionCcode + "'";
                //Mail_Sendting_Single_Employee(OTid);
                DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                Load_Data_OnDuty();
            }

            if (!ErrFlag)
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('" + msg + " Cancelled Successfully..');", true);

            }
        }
        catch (Exception ex)
        {

        }
    }

    private void Load_Department()
    {
        try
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
        catch (Exception ex)
        {

        }
    }

    private void Load_SubSection()
    {
        try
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
        catch (Exception ex)
        {

        }
    }

    public static string GetRandom(int Min, int Max)
    {
        System.Random Generator = new System.Random();

        return Generator.Next(Min, Max).ToString();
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

    public void Get_Working_Days_Save_DB_09082023(string Get_Machine_ID, string Get_Punching_Date1, string Get_Punching_Date2)
    {
        try
        {
            string SSQL = "";
            bool isPresent = false;
            string SessionUserType;
            string Automatic_Status_Str = "";
            string Mac = "";
            long Random_No_Get;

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
                                        SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "00:01' Order by TimeOUT Desc ";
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

    protected void RdbLeave_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        if (RdbLeave.SelectedItem.Text == "Leave")
        {

        }
        else if (RdbLeave.SelectedItem.Text == "Permission")
        {

        }
        else if (RdbLeave.SelectedItem.Text == "OnDuty")
        {

        }

        btnSearch_Click(sender, e);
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
        try
        {
            string SSQL = "";
            DataTable DT_Check = new DataTable();
            DataTable DT_CAN = new DataTable();
            DataTable DT_Days = new DataTable();

            string EmpName = "";
            string EmpCode = "";
            string FromDate = "";
            string Todate = "";
            string Days = "";
            string Remarks = "";
            string ApprovedBy = "";

            string OD_FTime = "";
            string OD_TTime = "";
            string OD_TotHr = "";
            string OD_Type = "";
            string OD_Session = "";

            string msg = "";
            //string OTid = e.CommandArgument.ToString();


            bool Mail_Checking = false;
            DataTable DT_RPT = new DataTable();
            DT_RPT = (DataTable)ViewState["ItemTable"];


            DataTable DT_App = new DataTable();

            SSQL = "  Select * from Employee_Mst where CompCode = '" + SessionCcode + "' and LocCode = '" + SessionLcode + "' and ";
            SSQL = SSQL + " EmpNo = '" + SessionUserID + "'";

            DT_App = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT_App.Rows.Count > 0)
            {
                ApprovedBy = DT_App.Rows[0]["FirstName"].ToString();
            }

            for (int i = 0; i < Repeater1.Items.Count; i++)
            {
                CheckBox chk = (CheckBox)Repeater1.Items[i].FindControl("ChkPay_Select");

                if (chk.Checked == true)
                {
                    string Token_No_Str = DT_RPT.Rows[i]["Auto_id"].ToString();
                    DataTable DT_VH = new DataTable();
                    DataTable dt_Check = new DataTable();

                    //Leave
                    if (RdbLeave.SelectedValue == "0")
                    {
                        //Get Leave Status
                        SSQL = "Select * from Leave_Register_Mst  where Auto_id='" + DT_RPT.Rows[i]["Auto_id"].ToString() + "' ";
                        SSQL = SSQL + " And Loccode='" + SessionLcode + "' And CompCode='" + SessionCcode + "'";

                        DT_CAN = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_CAN.Rows.Count != 0)
                        {
                            EmpName = DT_CAN.Rows[0]["EmpName"].ToString();
                            EmpCode = DT_CAN.Rows[0]["EmpNo"].ToString();
                            FromDate = DT_CAN.Rows[0]["FromDate"].ToString();
                            Todate = DT_CAN.Rows[0]["ToDate"].ToString();
                            Days = DT_CAN.Rows[0]["TotalDays"].ToString();
                            Remarks = DT_CAN.Rows[0]["Reason"].ToString();

                            if (DT_CAN.Rows[0]["LeaveStatus"].ToString() == "5")
                            {
                                msg = "Leave Cancel";
                                SSQL = "Update Leave_Register_Mst set Leavestatus='4' where Loccode='" + SessionLcode + "' ";
                                SSQL = SSQL + " And CompCode='" + SessionCcode + "' And Auto_id ='" + DT_RPT.Rows[i]["Auto_id"].ToString() + "'  ";

                                DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);

                                Mail_Checking = true;

                                //Leave Balance Table Delete
                                if (DT_CAN.Rows[0]["LeaveType"].ToString() == "Earned Leave")
                                {
                                    if (DT_CAN.Rows.Count != 0)
                                    {
                                        string From_Date = DT_CAN.Rows[0]["FromDate"].ToString();
                                        string Year = From_Date.Substring(6, 4); ;
                                        string EL_EmpNo = DT_CAN.Rows[0]["EmpNo"].ToString();

                                        SSQL = "Select * from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EL_EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                                        SSQL = SSQL + " And Trans_Type <> 'Opening'";
                                        dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                                        if (dt_Check.Rows.Count != 0)
                                        {
                                            SSQL = "Delete from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                            SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EL_EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                                            SSQL = SSQL + " And Trans_Type <> 'Opening'";
                                            objdata.RptEmployeeMultipleDetails(SSQL);
                                        }

                                    }
                                }
                                if (DT_CAN.Rows[0]["LeaveType"].ToString() == "Casual Leave")
                                {
                                    if (DT_CAN.Rows.Count != 0)
                                    {
                                        string From_Date = DT_CAN.Rows[0]["FromDate"].ToString();
                                        string Year = From_Date.Substring(6, 4); ;
                                        string CL_EmpNo = DT_CAN.Rows[0]["EmpNo"].ToString();

                                        SSQL = "Select * from CL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + CL_EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                                        SSQL = SSQL + " And Trans_Type <> 'Opening'";
                                        dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                                        if (dt_Check.Rows.Count != 0)
                                        {
                                            SSQL = "Delete from CL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                            SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + CL_EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                                            SSQL = SSQL + " And Trans_Type <> 'Opening'";
                                            objdata.RptEmployeeMultipleDetails(SSQL);
                                        }

                                    }
                                }
                                else if (DT_CAN.Rows[0]["LeaveType"].ToString() == "Compensation Holiday")
                                {
                                    if (DT_CAN.Rows.Count != 0)
                                    {
                                        string From_Date = DT_CAN.Rows[0]["FromDate"].ToString();
                                        string Year = From_Date.Substring(6, 4); ;
                                        string CH_EmpNo = DT_CAN.Rows[0]["EmpNo"].ToString();

                                        SSQL = "Select * from CF_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + CH_EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                                        SSQL = SSQL + " And Trans_Type <> 'Opening'";
                                        dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                                        if (dt_Check.Rows.Count != 0)
                                        {
                                            SSQL = "Delete from CF_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                            SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + CH_EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                                            SSQL = SSQL + " And Trans_Type <> 'Opening'";
                                            objdata.RptEmployeeMultipleDetails(SSQL);
                                        }

                                    }

                                }
                            }
                            else
                            {
                                msg = "Leave";

                                SSQL = "Update Leave_Register_Mst set Leavestatus='3' ";
                                SSQL = SSQL + " Where Auto_id='" + DT_RPT.Rows[i]["Auto_id"].ToString() + "' ";
                                SSQL = SSQL + " And Loccode='" + SessionLcode + "' And CompCode='" + SessionCcode + "'";

                                DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                                //Mail_Sendting_Single_Employee(DT_RPT.Rows[i]["Auto_id"].ToString());
                                Mail_Checking = true;

                                TransactionNoGenerate Conversion_Fun = new TransactionNoGenerate();

                                Conversion_Fun.Get_Working_Days_Save_DB(SessionCcode, SessionLcode, SessionUserName, EmpCode, FromDate, Todate, "Manual");
                            }
                        }
                    }
                    //Permission
                    else if (RdbLeave.SelectedValue == "1")
                    {
                        msg = "Permission";

                        SSQL = "Update MstPermission set status='3' where Auto_id='" + DT_RPT.Rows[i]["Auto_id"].ToString() + "' ";
                        SSQL = SSQL + " And Lcode='" + SessionLcode + "' And CCode='" + SessionCcode + "'";

                        DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);

                        Mail_Checking = true;

                        TransactionNoGenerate Conversion_Fun = new TransactionNoGenerate();

                        Conversion_Fun.Get_Working_Days_Save_DB(SessionCcode, SessionLcode, SessionUserName, EmpCode, FromDate, Todate, "Manual");
                    }
                    //Onduty
                    else
                    {
                        msg = "OnDuty";

                        SSQL = "Update OnDuty_Mst set status='3' where Auto_id='" + DT_RPT.Rows[i]["Auto_id"].ToString() + "' ";
                        SSQL = SSQL + " And Loccode='" + SessionLcode + "' And CompCode='" + SessionCcode + "'";

                        DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);

                        Mail_Checking = true;

                        SSQL = "select ONDutyFromDate[TranDate],* from OnDuty_Mst where Auto_ID='" + DT_RPT.Rows[i]["Auto_id"].ToString() + "'  ";
                        SSQL = SSQL + " And Status='3' and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";

                        DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_Check.Rows.Count > 0)
                        {

                            EmpName = DT_Check.Rows[0]["EmpName"].ToString();
                            EmpCode = DT_Check.Rows[0]["TokenNo"].ToString();
                            FromDate = DT_Check.Rows[0]["ONDutyFromDate"].ToString();
                            Todate = DT_Check.Rows[0]["ONDutyToDate"].ToString();
                            Days = DT_Check.Rows[0]["Days"].ToString();
                            Remarks = DT_Check.Rows[0]["Reason"].ToString();
                            OD_Session = DT_Check.Rows[0]["Session"].ToString();
                            OD_TTime = DT_Check.Rows[0]["FDate"].ToString();
                            OD_FTime = DT_Check.Rows[0]["TDate"].ToString();
                            OD_Type = DT_Check.Rows[0]["WorkType"].ToString();
                            OD_TotHr = DT_Check.Rows[0]["Total_hrs"].ToString();

                            string Year = DT_Check.Rows[0]["TranDate"].ToString();
                            string Days_1 = DT_Check.Rows[0]["Days"].ToString();
                            string YR = Year.Substring(6, 4);

                            if (DT_Check.Rows[0]["WorkType"].ToString() == "Work On Holiday")
                            {
                                SSQL = "Insert into CF_Credit_Days_Mst(EmpNo,EL_Days,EL_Year,LocCode,CompCode,TransDate) Values (";
                                SSQL = SSQL + " '" + DT_Check.Rows[0]["TokenNo"].ToString() + "','" + Days + "','" + YR + "',";
                                SSQL = SSQL + " '" + SessionLcode + "','" + SessionCcode + "',";
                                SSQL = SSQL + " '" + Convert.ToDateTime(DT_Check.Rows[0]["TranDate"]).ToString("dd/MM/yyyy") + "')";

                                objdata.RptEmployeeMultipleDetails(SSQL);

                                SSQL = "Insert Into CF_Credit_Ledger_Det(CompCode,LocCode,EL_Year,EmpNo,Trans_Type,Trans_Date,";
                                SSQL = SSQL + " Trans_Date_Str,Add_Days,Minus_Days,Reason) values('" + SessionCcode + "',";
                                SSQL = SSQL + " '" + SessionLcode + "','" + YR + "','" + DT_Check.Rows[0]["TokenNo"].ToString() + "',";
                                SSQL = SSQL + "'Opening','" + Convert.ToDateTime(DT_Check.Rows[0]["TranDate"]).ToString("MMM d yyyy hh:mm tt") + "',";
                                SSQL = SSQL + " '" + Convert.ToDateTime(DT_Check.Rows[0]["TranDate"]).ToString("dd/MM/yyyy") + "',";
                                SSQL = SSQL + " '" + Days + "','0.00','" + Remarks + "')";

                                objdata.RptEmployeeMultipleDetails(SSQL);

                            }
                            else if (DT_Check.Rows[0]["WorkType"].ToString() == "Extra Hours")
                            {

                                //if (Convert.ToDecimal(OD_TotHr) > 7)
                                //{
                                //    Days = "1.00";
                                //}
                                //else
                                //{
                                //    Days = "0.5";
                                //}

                                SSQL = "Insert into CF_Credit_Days_Mst(EmpNo,EL_Days,EL_Year,LocCode,CompCode,TransDate) Values (";
                                SSQL = SSQL + " '" + DT_Check.Rows[0]["TokenNo"].ToString() + "','" + Days + "','" + YR + "',";
                                SSQL = SSQL + " '" + SessionLcode + "','" + SessionCcode + "',";
                                SSQL = SSQL + " '" + Convert.ToDateTime(DT_Check.Rows[0]["TranDate"]).ToString("dd/MM/yyyy") + "')";

                                objdata.RptEmployeeMultipleDetails(SSQL);

                                SSQL = "Insert Into CF_Credit_Ledger_Det(CompCode,LocCode,EL_Year,EmpNo,Trans_Type,Trans_Date,Trans_Date_Str,";
                                SSQL = SSQL + " Add_Days,Minus_Days,Reason) values('" + SessionCcode + "','" + SessionLcode + "','" + YR + "',";
                                SSQL = SSQL + " '" + DT_Check.Rows[0]["TokenNo"].ToString() + "','Opening',";
                                SSQL = SSQL + " '" + Convert.ToDateTime(DT_Check.Rows[0]["TranDate"]).ToString("MMM d yyyy hh:mm tt") + "',";
                                SSQL = SSQL + " '" + Convert.ToDateTime(DT_Check.Rows[0]["TranDate"]).ToString("dd/MM/yyyy") + "',";
                                SSQL = SSQL + " '" + Days + "','0.00','" + Remarks + "')";

                                objdata.RptEmployeeMultipleDetails(SSQL);
                            }

                            TransactionNoGenerate Conversion_Fun = new TransactionNoGenerate();

                            Conversion_Fun.Get_Working_Days_Save_DB(SessionCcode, SessionLcode, SessionUserName, EmpCode, FromDate, Todate, "Manual");
                        }

                    }

                }

            }
            
            btnSearch_Click(sender, e);


            if (Mail_Checking == true)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('" + msg + " Approved Successfully...');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert(' Not Approved...');", true);
            }

            Load_Data_Leave();
            Load_Data_Permission();
            Load_Data_OnDuty();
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
                    //PaySlip_Mail_Sendting_Single_Employee(DT_RPT.Rows[i]["Token_No"].ToString());
                    //Update
                    string SSQL = "";
                    string msg = "";
                    DataTable DT_VH = new DataTable();
                    DataTable dt_Check = new DataTable();

                    if (RdbLeave.SelectedValue == "0")
                    {
                        //get FromData And Machine ID

                        SSQL = "Select * from Leave_Register_Mst where (LeaveStatus='0' or LeaveStatus='5') and CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Auto_ID='" + DT_Check.Rows[i]["Auto_id"].ToString() + "'";
                        DT_VH = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (DT_VH.Rows[0]["Auto_id"].ToString() != "")
                        {
                            string From_Date = DT_VH.Rows[0]["FromDate"].ToString();
                            string Year = From_Date.Substring(6, 4); ;
                            string EmpNo = DT_VH.Rows[0]["EmpNo"].ToString();

                            if (DT_VH.Rows[0]["LeaveType"].ToString() == "Earned Leave")
                            {
                                SSQL = "Select * from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                                SSQL = SSQL + " And Trans_Type <> 'Opening'";
                                dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                                if (dt_Check.Rows.Count != 0)
                                {
                                    SSQL = "Delete from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' ";
                                    SSQL = SSQL + " And Trans_Type <> 'Opening' And Trans_Date_Str='" + From_Date + "'";
                                    objdata.RptEmployeeMultipleDetails(SSQL);
                                }
                            }
                            else if (DT_VH.Rows[0]["LeaveType"].ToString() == "Casual Leave")
                            {
                                SSQL = "Select * from CL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' ";
                                SSQL = SSQL + " And Trans_Type <> 'Opening' And Trans_Date_Str='" + From_Date + "'";
                                dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                                if (dt_Check.Rows.Count != 0)
                                {
                                    SSQL = "Delete from CL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' ";
                                    SSQL = SSQL + " And Trans_Type <> 'Opening' And Trans_Date_Str='" + From_Date + "'";
                                    objdata.RptEmployeeMultipleDetails(SSQL);
                                }
                            }
                            else if (DT_VH.Rows[0]["LeaveType"].ToString() == "Compensation Holiday")
                            {
                                SSQL = "Select * from CF_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                                SSQL = SSQL + " And Trans_Type <> 'Opening' And Trans_Date_Str='" + From_Date + "'";
                                dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                                if (dt_Check.Rows.Count != 0)
                                {
                                    SSQL = "Delete from CF_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                                    SSQL = SSQL + " And Trans_Type <> 'Opening' And Trans_Date_Str='" + From_Date + "'";
                                    objdata.RptEmployeeMultipleDetails(SSQL);
                                }

                            }
                            else if (DT_VH.Rows[0]["LeaveType"].ToString() == "Loss Of Pay")
                            {
                                Mail_Checking = true;

                            }


                        }

                        msg = "Leave";
                        SSQL = "Update Leave_Register_Mst set Leavestatus='4' where Auto_id='" + DT_Check.Rows[i]["Auto_id"].ToString() + "' And Loccode='" + SessionLcode + "' And CompCode='" + SessionCcode + "'";
                        dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                        //Mail_Sendting_Single_Employee(DT_Check.Rows[i]["Auto_id"].ToString());
                        Mail_Checking = true;


                    }
                    else if (RdbLeave.SelectedValue == "1")
                    {
                        msg = "Permission";
                        SSQL = "Update MstPermission set status='4' where Auto_id='" + DT_Check.Rows[i]["Auto_id"].ToString() + "' And Lcode='" + SessionLcode + "' And CCode='" + SessionCcode + "'";
                        dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                        //Mail_Sendting_Single_Employee(DT_Check.Rows[i]["Auto_id"].ToString());
                        Mail_Checking = true;

                    }
                    else
                    {
                        msg = "OnDuty";
                        SSQL = "Update OnDuty_Mst set status='4' where Auto_id='" + DT_Check.Rows[i]["Auto_id"].ToString() + "' And Loccode='" + SessionLcode + "' And CompCode='" + SessionCcode + "'";
                        dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                        //Mail_Sendting_Single_Employee(DT_Check.Rows[i]["Auto_id"].ToString());
                        Mail_Checking = true;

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
        try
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

                if (Status == "1")
                {
                    Mail_Subject = "Your " + LeaveType + " From : " + Fromdate + " TO : " + Todate + " is Approved by Level 1";
                }
                else
                {
                    Mail_Subject = "Your " + LeaveType + " From : " + Fromdate + " TO : " + Todate + " is Rejected by Level 1";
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

                if (Status == "1")
                {
                    Mail_Subject = "Your Applied Permission From: " + Fromdate + " TO : " + Todate + " & Timing:" + FromTime + "-" + ToTime + " is Approved by Level 1";
                }
                else
                {
                    Mail_Subject = "Your Applied Permission From: " + Fromdate + " TO : " + Todate + " & Timing: " + FromTime + "-" + ToTime + " is Rejected by Level 1";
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

                if (Status == "1")
                {
                    Mail_Subject = "Your Applied OnDuty From:" + Fromdate + " TO :" + Todate + " & Days/Hours:" + FromTime + " is Approved by Level 1";
                }
                else
                {
                    Mail_Subject = "Your Applied OnDuty From:" + Fromdate + " TO :" + Todate + " & Days/Hours:" + FromTime + " is Rejected by Level 1";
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
        catch (Exception ex)
        {

        }
    }

    protected void OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        try
        {
            if (RdbLeave.SelectedItem.Text == "Permission")
            {
                if (e.Item.ItemType == ListItemType.Header)
                {
                    ((HtmlTableCell)e.Item.FindControl("th_Leave_FromDate")).Visible = false;
                    ((HtmlTableCell)e.Item.FindControl("th_Per_FromDate")).Visible = true;
                    ((HtmlTableCell)e.Item.FindControl("th_Per_From_Time")).Visible = true;
                    ((HtmlTableCell)e.Item.FindControl("th_Leave_ToDate")).Visible = false;
                    ((HtmlTableCell)e.Item.FindControl("th_Per_To_Time")).Visible = true;
                }

                if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
                {
                    ((HtmlTableCell)e.Item.FindControl("td_Leave_FromDate")).Visible = false;
                    ((HtmlTableCell)e.Item.FindControl("td_Per_From_Date_Val")).Visible = true;
                    ((HtmlTableCell)e.Item.FindControl("td_Per_From_Time_Val")).Visible = true;
                    ((HtmlTableCell)e.Item.FindControl("td_Leave_ToDate")).Visible = false;
                    ((HtmlTableCell)e.Item.FindControl("td_Per_To_Time")).Visible = true;

                }
            }
            else
            {
                if (e.Item.ItemType == ListItemType.Header)
                {
                    ((HtmlTableCell)e.Item.FindControl("th_Leave_FromDate")).Visible = true;
                    ((HtmlTableCell)e.Item.FindControl("th_Per_FromDate")).Visible = false;
                    ((HtmlTableCell)e.Item.FindControl("th_Per_From_Time")).Visible = false;
                    ((HtmlTableCell)e.Item.FindControl("th_Leave_ToDate")).Visible = true;
                    ((HtmlTableCell)e.Item.FindControl("th_Per_To_Time")).Visible = false;
                }

                if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
                {
                    ((HtmlTableCell)e.Item.FindControl("td_Leave_FromDate")).Visible = true;
                    ((HtmlTableCell)e.Item.FindControl("td_Per_From_Date_Val")).Visible = false;
                    ((HtmlTableCell)e.Item.FindControl("td_Per_From_Time_Val")).Visible = false;
                    ((HtmlTableCell)e.Item.FindControl("td_Leave_ToDate")).Visible = true;
                    ((HtmlTableCell)e.Item.FindControl("td_Per_To_Time")).Visible = false;

                }
            }
        }
        catch (Exception ex)
        {

        }
    }
}