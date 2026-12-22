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
            Page.Title = "PREMIER :: Advance Approve";
            //HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Link_Admin_Master"));
            //li.Attributes.Add("class", "droplink active open"); 
            //Load_WagesType();
        }

        btnSearch_Click(sender, e);
    }
    private void Load_WagesType()
    {
        //string query = "";
        //DataTable dtdsupp = new DataTable();
        //ddlWages.Items.Clear();
        //query = "Select *from MstEmployeeType";
        //dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        //ddlWages.DataSource = dtdsupp;
        //DataRow dr = dtdsupp.NewRow();
        //dr["EmpType"] = "-Select-";
        //dr["EmpType"] = "-Select-";
        //dtdsupp.Rows.InsertAt(dr, 0);
        //ddlWages.DataTextField = "EmpType";
        //ddlWages.DataValueField = "EmpType";
        //ddlWages.DataBind();
    }

    protected void GridApproveEnquiryClick(object sender, CommandEventArgs e)
    {
        DataTable DT = new DataTable();
        string Machine_ID_Str = "";
        string Token_No_Str = "";
        string Payroll_Emp_No = "";
        string PayrollStr;
        DataTable dt = new DataTable();
        PayrollStr = e.CommandArgument.ToString();
        Machine_ID_Str = e.CommandName.ToString(); 
        //Update Status

        SSQL = "Update AdvancePayment set Status='1'";
        SSQL = SSQL + " where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
        SSQL = SSQL + " And EmpNo='" + Machine_ID_Str + "' and ID='"+ e.CommandArgument.ToString() +"'";
        objdata.RptEmployeeMultipleDetails(SSQL);

        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Approved Successfully.!');", true);
        btnSearch_Click(sender, e);
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {

        DataTable Sal_Ds = new DataTable();
        if (ddlType.SelectedValue == "Pending")
        {
            SSQL = "select ID,EmpNo,Convert(DateTime,TransDate,103) as Trans,Amount";
            SSQL = SSQL + " from AdvancePayment where Ccode='" + SessionCcode + "'";
            SSQL = SSQL + " and Lcode='" + SessionLcode + "' And (Status='0' or Status is null)";
            Sal_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
            Repeater1.DataSource = Sal_Ds;
            Repeater1.DataBind();
            pnlPending.Visible = true;
            PnlApproved.Visible = false;
            PnlCancel.Visible = false;
        }
        else if (ddlType.SelectedValue == "Approved")
        {
            SSQL = "Select ID,EmpNo,Convert(DateTime,TransDate,103) as Trans,Amount";
            SSQL = SSQL + " from AdvancePayment where Ccode='" + SessionCcode + "'";
            SSQL = SSQL + " and Lcode='" + SessionLcode + "' And Status='1'";
            Sal_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
            Repeater2.DataSource = Sal_Ds;
            Repeater2.DataBind();
            pnlPending.Visible = false;
            PnlApproved.Visible = true;
            PnlCancel.Visible = false;
        }
        else
        {
            SSQL = "Select ID,EmpNo,Convert(DateTime,TransDate,103) as Trans,Amount";
            SSQL = SSQL + " from AdvancePayment where Ccode='" + SessionCcode + "'";
            SSQL = SSQL + " and Lcode='" + SessionLcode + "' And Status='-1'";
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

        //Update Status
        SSQL = "Update AdvancePayment set Status='-1'";
        SSQL = SSQL + " where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
        SSQL = SSQL + " And EmpNo='" + e.CommandName.ToString() + "' and ID='"+ e.CommandArgument.ToString() +"'";
        objdata.RptEmployeeMultipleDetails(SSQL);


        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Cancelled Successfully.!');", true);
        btnSearch_Click(sender, e);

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
