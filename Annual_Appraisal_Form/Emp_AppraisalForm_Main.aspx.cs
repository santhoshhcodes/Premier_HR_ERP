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

public partial class Annual_Appraisal_Form_Emp_AppraisalForm_Main : System.Web.UI.Page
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
        SessionEmpDept = Session["EmpDept"].ToString();
        SessionDesignation = Session["EmpDesig"].ToString();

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
        Session.Remove("Empno");
        Response.Redirect("Emp_AppraisalForm_Sub.aspx");
        //}
    }
    private void Load_Data_EmptyGrid()
    {
        SSQL = "Select EmpNo,EmpName,Designation,Assessment, ";
        SSQL += " Case when Approval_Status='0' then 'Pending' when Approval_Status='1' then 'First_Level_Approved' when Approval_Status='2' then 'Second_Level_Approved' ";
        SSQL += " when Approval_Status='3' then 'Third_Level_Approved' else 'Rejected' end Status";
        SSQL += " from Emp_Appraisel_form_main where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and EmpNo='" + SessionUserID + "'";
        DT = objdata.RptEmployeeMultipleDetails(SSQL);
        Repeater1.DataSource = DT;
        Repeater1.DataBind();
    }

    protected void btnEditGrid_Command(object sender, CommandEventArgs e)
    {
        DataTable dt = new DataTable();

        SSQL = "Select * from Emp_Appraisel_form_main where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' ";
        SSQL = SSQL + " And EmpNo='" + e.CommandArgument.ToString() + "' and Assessment='" + e.CommandName.ToString() + "'";

        dt = objdata.RptEmployeeMultipleDetails(SSQL);
        if (dt.Rows.Count > 0)
        {
            //string PONO="";
            string TransNo = e.CommandArgument.ToString();
            string Assesst = e.CommandName.ToString();
            Session["Empno"] = TransNo;
            Session["Assesst"] = Assesst;
            Response.Redirect("Emp_AppraisalForm_Sub.aspx");
        }
    }

    protected void Repeater1_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {

        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            RepeaterItem Item = e.Item;

            Label lblStatus = Item.FindControl("lblStatus") as Label;

            if (lblStatus.Text == "Rejected")
            {
                lblStatus.BackColor = Color.Red;
                lblStatus.ForeColor = Color.White;

            }
            else if (lblStatus.Text == "Pending")
            {
                lblStatus.BackColor = Color.Yellow;
                lblStatus.ForeColor = Color.White;

            }
            else
            {
                lblStatus.BackColor = Color.Green;
                lblStatus.ForeColor = Color.White;
            }
        }

    }
}