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
using System.Text;
using System.Security.Cryptography;
using System.IO;
using System.Drawing;

public partial class Annual_Appraisal_Form_FinalApproval : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();
    string SessionCcode;
    string SessionLcode;
    string SessionUserID;
    string SessionUserName;
    //string SessionRights;
    string SessionEmpDept;
    string SessionDesignation;
    string SSQL = "";
    DataTable DT = new DataTable();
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
        //SessionEmpDept = Session["EmpDept"].ToString();
        //SessionDesignation = Session["EmpDesig"].ToString();

        if (!IsPostBack)
        {
            Load_Data_EmptyGrid();
        }
    }
    protected void btnAddNew_Click(object sender, EventArgs e)
    {
        //User Rights Check Start

        bool Rights_Check = false;
        //Rights_Check = CommonClass_Function.AddRights_Check(SessionCcode, SessionLcode, SessionUserID, "11", "1", "Production");
        //if (Rights_Check == false)
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You do not have Rights to Add New Production Entry...');", true);
        //}
        //else
        //{
        Session.Remove("TransNo");
        Response.Redirect("Emp_AppraisalForm_Sub.aspx");
        //}
    }
    private void Load_Data_EmptyGrid()
    {
        SSQL = "Select EmpNo,EmpName,Designation,Assessment ";
        SSQL += " from Emp_Appraisel_form_main where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and Approval_Status='2'";
        DT = objdata.RptEmployeeMultipleDetails(SSQL);
        Repeater1.DataSource = DT;
        Repeater1.DataBind();
    }

    protected void btnApprovetGrid_Command(object sender, CommandEventArgs e)
    {
        DataTable DT_M = new DataTable();

        SSQL = "Select * from Emp_Appraisel_form_main where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' ";
        SSQL = SSQL + " And EmpNo='" + e.CommandArgument.ToString() + "' and Assessment='" + e.CommandName.ToString() + "' and Approval_Status='2'";
        DT_M = objdata.RptEmployeeMultipleDetails(SSQL);
        if (DT_M.Rows.Count > 0)
        {
            SSQL = "Update Emp_Appraisel_Form_Main set Approval_Status='3',ApprovedBy2='" + SessionUserName + "',ApprovedDate2=GETDATE() where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' ";
            SSQL = SSQL + " And EmpNo='" + e.CommandArgument.ToString() + "' and Assessment='" + e.CommandName.ToString() + "' and Approval_Status='2'";
            objdata.RptEmployeeMultipleDetails(SSQL);
        }

        Load_Data_EmptyGrid();
    }
    protected void btnRejectGrid_Command(object sender, CommandEventArgs e)
    {
        DataTable DT_M = new DataTable();

        SSQL = "Select * from Emp_Appraisel_form_main where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' ";
        SSQL = SSQL + " And EmpNo='" + e.CommandArgument.ToString() + "' and Assessment='" + e.CommandName.ToString() + "' and Approval_Status='2'";
        DT_M = objdata.RptEmployeeMultipleDetails(SSQL);
        if (DT_M.Rows.Count > 0)
        {
            SSQL = "Update Emp_Appraisel_Form_Main set Approval_Status='-1',Approvedby2='" + SessionUserName + "',ApprovedDate2=GETDATE() where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' ";
            SSQL = SSQL + " And EmpNo='" + e.CommandArgument.ToString() + "' and Assessment='" + e.CommandName.ToString() + "' and Approval_Status='2'";
            objdata.RptEmployeeMultipleDetails(SSQL);
        }

        Load_Data_EmptyGrid();
    }

    protected void Repeater1_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {

        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            RepeaterItem Item = e.Item;

            Label lblStatus = Item.FindControl("lblStatus") as Label;

            //if (lblStatus.Text == "Successfully")
            //{
            //    lblStatus.BackColor = Color.Green;
            //    lblStatus.ForeColor = Color.White;

            //}
            //else if (lblStatus.Text == "Pending")
            //{
            //    lblStatus.BackColor = Color.Red;
            //    lblStatus.ForeColor = Color.White;

            //}
            //else
            //{
            //    lblStatus.BackColor = Color.Green;
            //    lblStatus.ForeColor = Color.White;
            //}
        }

    }
}