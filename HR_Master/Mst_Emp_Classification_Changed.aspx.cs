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


public partial class Mst_Emp_Classification_Changed : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();
    TransactionNoGenerate CommonClass_Function = new TransactionNoGenerate();
    string SessionCcode;
    string SessionLcode;
    string SessionUserID;
    string SessionUserName;
    string SessionRights;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            Response.Redirect("Default.aspx");
            Response.Write("Your session expired");
        }
        SessionCcode = Session["Ccode"].ToString();
        SessionLcode = Session["Lcode"].ToString();
        SessionUserName = Session["Usernmdisplay"].ToString();
        SessionUserID = Session["UserId"].ToString();
        //SessionRights = Session["Rights"].ToString();

        if (!IsPostBack)
        {
            Page.Title = "PREMIER :: Leave Allocation Master";
            //HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Link_Admin_Master"));
            //li.Attributes.Add("class", "droplink active open");

            Load_Data_LeaveAllocation();
            Load_Data_EmpDet();
        }
    }


    private void Load_Data_EmpDet()
    {
        try
        {
            string TableName;

            TableName = "Employee_Mst";

            string query = "";
            DataTable DT = new DataTable();

            //Repeater1.DataSource = DT;
            //Repeater1.DataBind();

            ddlEmpName.Items.Clear();
            query = "Select ExistingCode,(ExistingCode+' -> '+FirstName)[EmpName] from " + TableName + " where CompCode='" + SessionCcode + "' And ";
            query = query + " LocCode ='" + SessionLcode + "' And IsActive='Yes'";

            DT = objdata.RptEmployeeMultipleDetails(query);
            ddlEmpName.DataSource = DT;
            DataRow dr = DT.NewRow();
            dr["ExistingCode"] = "-Select-";
            dr["EmpName"] = "-Select-";
            DT.Rows.InsertAt(dr, 0);
            ddlEmpName.DataTextField = "EmpName";
            ddlEmpName.DataValueField = "ExistingCode";
            ddlEmpName.DataBind();
        }
        catch (Exception ex)
        {

        }
    }

    private void Load_Data_LeaveAllocation()
    {
        try
        {
            string query = "";
            DataTable DT = new DataTable();
            query = "Select * from Mst_LeaveAllocation where Ccode='" + SessionCcode + "' and LCode='" + SessionLcode + "' and Status!='Delete' ";
            DT = objdata.RptEmployeeMultipleDetails(query);
            Repeater1.DataSource = DT;
            Repeater1.DataBind();
        }
        catch (Exception ex)
        {

        }
    }

    protected void GridDeleteEnquiryClick(object sender, CommandEventArgs e)
    {
        try
        {
            bool EErrFlag = false;
            bool RRights_Check = false;

            RRights_Check = CommonClass_Function.DeleteRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Classification Changed");

            if (RRights_Check == false)
            {
                EErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Delete...');", true);
            }
            if (!EErrFlag)
            {
                string query;
                DataTable DT = new DataTable();


                query = "Select * from Mst_LeaveAllocation where Ccode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
                query = query + " And EmpType ='" + e.CommandName.ToString() + "' and LeaveType='" + e.CommandArgument.ToString() + "'";

                DT = objdata.RptEmployeeMultipleDetails(query);

                if (DT.Rows.Count > 0)
                {
                    query = "Delete from Mst_LeaveAllocation where Ccode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
                    query = query + " And EmpType ='" + e.CommandName.ToString() + "' and LeaveType='" + e.CommandArgument.ToString() + "'";

                    objdata.RptEmployeeMultipleDetails(query);

                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Leave Allocation Deleted Successfully...!');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('No Data Found..!');", true);
                }
                Load_Data_LeaveAllocation();
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void GridEditEnquiryClick(object sender, CommandEventArgs e)
    {
        try
        {
            bool EErrFlag = false;
            bool RRights_Check = false;

            RRights_Check = CommonClass_Function.ModifyRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Classification Changed");

            if (RRights_Check == false)
            {
                EErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Edit...');", true);
            }
            if (!EErrFlag)
            {
                string query;
                DataTable DT = new DataTable();
                
                query = "select * from Mst_LeaveAllocation where Ccode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
                query = query + " And EmpType ='" + e.CommandName.ToString() + "' and LeaveType='" + e.CommandArgument.ToString() + "'";

                DT = objdata.RptEmployeeMultipleDetails(query);

                if (DT.Rows.Count > 0)
                {
                    ddlEmpType.SelectedValue = DT.Rows[0]["EmpType"].ToString();
                    ddlLeaveType.SelectedValue = DT.Rows[0]["LeaveType"].ToString();
                    ddlEmpType.Enabled = false;
                    ddlLeaveType.Enabled = false;

                    txtNoOfDays.Text = DT.Rows[0]["NoOfDays"].ToString();
                    
                    btnSave.Text = "Update";
                }
                else
                {
                    ddlEmpType.SelectedIndex = 0;
                    ddlLeaveType.SelectedIndex = 0;
                    txtNoOfDays.Text = "0.0";
                    btnSave.Text = "Save";
                }
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            bool EErrFlag = false;
            bool RRights_Check = false;

            RRights_Check = CommonClass_Function.AddRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Classification Changed");

            if (RRights_Check == false)
            {
                EErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Add...');", true);
            }
            if (!EErrFlag)
            {
                string SaveMode = "Insert";
                string query = "";
                DataTable DT = new DataTable();


                if (btnSave.Text == "Update")
                {
                    SaveMode = "Update";

                    query = "Update Mst_LeaveAllocation set NoOfDays='" + txtNoOfDays.Text + "'";
                    query = query + " Where Ccode='" + SessionCcode + "' and LCode='" + SessionLcode + "' ";
                    query = query + " And EmpType='" + ddlEmpType.SelectedValue + "' and LeaveType='" + ddlLeaveType.SelectedValue + "'";

                    objdata.RptEmployeeMultipleDetails(query);

                }
                else
                {
                    query = "Select * from Mst_LeaveAllocation ";
                    query = query + " Where Ccode='" + SessionCcode + "' and LCode='" + SessionLcode + "' ";
                    query = query + " And EmpType='" + ddlEmpType.SelectedValue + "' and LeaveType='" + ddlLeaveType.SelectedValue + "'";

                    DT = objdata.RptEmployeeMultipleDetails(query);

                    if (DT.Rows.Count > 0)
                    {
                        SaveMode = "Already";
                    }
                    else
                    {
                        SaveMode = "Insert";

                        query = "Insert into Mst_LeaveAllocation(CCode,LCode,EmpType,LeaveType,NoOfDays,Status,UserId,UserName,SysIp,";
                        query = query + " SysName,CreateOn) values('" + SessionCcode + "','" + SessionLcode + "', ";
                        query = query + " '" + ddlEmpType.SelectedValue + "','" + ddlLeaveType.SelectedValue + "',";
                        query = query + " '" + txtNoOfDays.Text + "','Add','" + SessionUserID + "','" + SessionUserName + "',";
                        query = query + " '','',GetDate())";

                        objdata.RptEmployeeMultipleDetails(query);
                    }

                }

                if (SaveMode == "Update")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Leave Allocation Updated Successfully...');", true);
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Leave Allocation Updated Successfully...!');", true);
                }
                else if (SaveMode == "Insert")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Leave Allocation Saved Successfully...');", true);
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Leave Allocation Saved Successfully...!');", true);
                }
                else if (SaveMode == "Already")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Leave Allocation Already Exists...');", true);
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Leave Allocation Already Exists!');", true);
                }

                TransactionNoGenerate Entry_Log = new TransactionNoGenerate();

                Entry_Log.Entry_Log_Save(SessionCcode, SessionLcode, SessionUserName, ddlEmpType.SelectedValue, ddlLeaveType.SelectedValue, ddlEmpType.SelectedValue + "_" + ddlLeaveType.SelectedValue, "Leave Allocation Master", "Leave Allocation Master", SaveMode);

                Load_Data_LeaveAllocation();
                Clear_All_Field();
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        Clear_All_Field();
    }
    private void Clear_All_Field()
    {
        ddlEmpType.SelectedIndex= 0;
        ddlLeaveType.SelectedIndex = 0;
        ddlEmpType.Enabled = true;
        ddlLeaveType.Enabled = true;
        txtNoOfDays.Text = "0.0";
        btnSave.Text = "Save";
    }

    protected void ddlEmpName_SelectedIndexChanged(object sender,EventArgs e)
    {
        try
        {
            string DOJ = "";
            string SSQL = "";
            DataTable DT = new DataTable();

            SSQL = "Select DOJ from Employee_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
            SSQL = SSQL + " And ExistingCode='" + ddlEmpName.SelectedValue + "'";

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            DOJ = DT.Rows[0]["DOJ"].ToString();
        }
        catch(Exception ex)
        {

        }
    }
}
