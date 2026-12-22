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

public partial class HR_BasicWages_SalaryApprove : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();
    TransactionNoGenerate CommonClass_Function = new TransactionNoGenerate();
    string SessionCcode;
    string SessionLcode;
    string SessionUserID;
    string SessionUserName;
    string SessionRights;
    string SSQL = "";
    string SessionUserType;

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
            Page.Title = "PREMIER :: Profile Modification";
            //HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Link_Admin_Master"));
            //li.Attributes.Add("class", "droplink active open"); 
            Load_WagesType();
        }

        btnSearch_Click(sender, e);
    }
    private void Load_WagesType()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        ddlWages.Items.Clear();
        query = "Select *from MstEmployeeType";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        ddlWages.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["EmpType"] = "-Select-";
        dr["EmpType"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        ddlWages.DataTextField = "EmpType";
        ddlWages.DataValueField = "EmpType";
        ddlWages.DataBind();
    }

    protected void GridApproveEnquiryClick(object sender, CommandEventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;

        RRights_Check = CommonClass_Function.ApproveRights_Check(SessionCcode, SessionLcode, SessionUserID, "6", "3", "Employee_Mod_Approval");

        if (RRights_Check == false)
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Approve...');", true);
        }
        if (!EErrFlag)
        {
            DataTable DT = new DataTable();
            string Machine_ID_Str = "";
            string Token_No_Str = "";
            string Payroll_Emp_No = "";
            string PayrollStr;
            DataTable dt = new DataTable();
            PayrollStr = e.CommandArgument.ToString();
            Machine_ID_Str = e.CommandName.ToString();

            SSQL = "Select EmpNo,EmpName,DOB,DOJ,Department,Designation";
            SSQL = SSQL + " from Profile_Modification where Ccode='" + SessionCcode + "'";
            SSQL = SSQL + " and Lcode='" + SessionLcode + "' And Status='0' and EmpNo='" + Machine_ID_Str + "' and Trans_ID='" + PayrollStr + "'";
            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT.Rows.Count != 0)
            {

                //Update Base Salary IN eAlert Employee Master
                SSQL = "Update Employee_Mst set FirstName='" + DT.Rows[0]["EmpName"] + "',BirthDate='" + Convert.ToDateTime(DT.Rows[0]["DOB"]).ToString("yyyy/MM/dd") + "'";
                SSQL = SSQL + " ,DOJ='" + Convert.ToDateTime(DT.Rows[0]["DOJ"]).ToString("yyyy/MM/dd") + "',DeptName='" + DT.Rows[0]["Department"] + "',Designation='" + DT.Rows[0]["Designation"] + "'";
                SSQL = SSQL + " where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And MachineID='" + DT.Rows[0]["EmpNo"] + "' ";//And ExistingCode='" + PayrollStr + "'
                                                                                                                                                       //SSQL = SSQL + " ";
                objdata.RptEmployeeMultipleDetails(SSQL);

                SSQL = "Update Employee_Mst_New_Emp set FirstName='" + DT.Rows[0]["EmpName"] + "',BirthDate='" + Convert.ToDateTime(DT.Rows[0]["DOB"]).ToString("yyyy/MM/dd") + "'";
                SSQL = SSQL + " ,DOJ='" + Convert.ToDateTime(DT.Rows[0]["DOJ"]).ToString("yyyy/MM/dd") + "',DeptName='" + DT.Rows[0]["Department"] + "',Designation='" + DT.Rows[0]["Designation"] + "'";
                SSQL = SSQL + " where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And MachineID='" + DT.Rows[0]["EmpNo"] + "'"; // And ExistingCode = '" + PayrollStr + "'

                objdata.RptEmployeeMultipleDetails(SSQL);
            }
            //Update Status

            SSQL = "Update Profile_Modification set Status='1'";
            SSQL = SSQL + " where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
            SSQL = SSQL + " And EmpNo='" + Machine_ID_Str + "' and Trans_ID='" + e.CommandArgument.ToString() + "'";
            objdata.RptEmployeeMultipleDetails(SSQL);

            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Approved Successfully.!');", true);
            btnSearch_Click(sender, e);
        }
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {

        DataTable Sal_Ds = new DataTable();
        if (ddlType.SelectedValue == "Pending")
        {
            SSQL = "Select Trans_ID,EmpNo,EmpName,DOB,DOJ,Department,Designation";
            SSQL = SSQL + " from Profile_Modification where Ccode='" + SessionCcode + "'";
            SSQL = SSQL + " and Lcode='" + SessionLcode + "' And Status='0' And Category='" + ddlWages.SelectedValue + "'";
            Sal_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
            Repeater1.DataSource = Sal_Ds;
            Repeater1.DataBind();
            pnlPending.Visible = true;
            PnlApproved.Visible = false;
            PnlCancel.Visible = false;
        }
        else if (ddlType.SelectedValue == "Approved")
        {
            SSQL = "Select Trans_ID,EmpNo,EmpName,DOB,DOJ,Department,Designation";
            SSQL = SSQL + " from Profile_Modification where Ccode='" + SessionCcode + "'";
            SSQL = SSQL + " and Lcode='" + SessionLcode + "' And Status='1' And Category='" + ddlWages.SelectedValue + "'";
            Sal_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
            Repeater2.DataSource = Sal_Ds;
            Repeater2.DataBind();
            pnlPending.Visible = false;
            PnlApproved.Visible = true;
            PnlCancel.Visible = false;
        }
        else
        {
            SSQL = "Select Trans_ID,EmpNo,EmpName,DOB,DOJ,Department,Designation";
            SSQL = SSQL + " from Profile_Modification where Ccode='" + SessionCcode + "'";
            SSQL = SSQL + " and Lcode='" + SessionLcode + "' And Status='-1' And Category='" + ddlWages.SelectedValue + "'";
            Sal_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
            Repeater3.DataSource = Sal_Ds;
            Repeater3.DataBind();
            pnlPending.Visible = false;
            PnlApproved.Visible = false;
            PnlCancel.Visible = true;
        }
        
    }
    protected void GridCancelEnquiryClick(object sender, CommandEventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;

        RRights_Check = CommonClass_Function.ApproveRights_Check(SessionCcode, SessionLcode, SessionUserID, "6", "3", "Employee_Appoinment");

        if (RRights_Check == false)
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Cancel...');", true);
        }
        if (!EErrFlag)
        {
            //Update Status
            SSQL = "Update Profile_Modification set Status='-1'";
            SSQL = SSQL + " where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
            SSQL = SSQL + " And EmpNo='" + e.CommandName.ToString() + "' and Trans_ID='" + e.CommandArgument.ToString() + "'";
            objdata.RptEmployeeMultipleDetails(SSQL);


            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Cancelled Successfully.!');", true);
            btnSearch_Click(sender, e);
        }

    }
    protected void ddlWages_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        btnSearch_Click(sender, e);
    }
    protected void ddlType_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        btnSearch_Click(sender, e);
    }
}
