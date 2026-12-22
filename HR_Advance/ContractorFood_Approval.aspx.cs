using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using Payroll;
using Payroll.Configuration;
using Payroll.Data;
using Altius.BusinessAccessLayer.BALDataAccess;

public partial class HR_Advance_ContractorFood_Approval : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();
    string SessionAdmin;
    string SessionCcode;
    string SessionLcode;
    string SessionUser;
    string SSQL;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            Response.Redirect("../Default.aspx");
            return;
        }

        SessionUser = Session["UserId"].ToString();
        SessionAdmin = Session["Isadmin"].ToString();
        SessionCcode = Session["Ccode"].ToString();
        SessionLcode = Session["Lcode"].ToString();

        if (!IsPostBack)
        {
            ddlType.SelectedValue = "Pending";
        }

        // rebind on every request so the Approve / Cancel icons fire their events
        Load_Data();
    }

    protected void ddlType_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        Load_Data();
    }

    private void Load_Data()
    {
        pnlPending.Visible = false;
        PnlApproved.Visible = false;
        PnlCancel.Visible = false;

        string status = "";
        if (ddlType.SelectedValue == "Pending") status = "(Status is null or Status='0')";
        else if (ddlType.SelectedValue == "Approved") status = "Status='1'";
        else if (ddlType.SelectedValue == "Cancel") status = "Status='-1'";
        else return;

        SSQL = "Select ID,EmpNo,EmpName,GradeType,Format(DOJ,'dd/MM/yyyy') as DOJ,Salary,";
        SSQL = SSQL + " Format(TransDate,'dd/MM/yyyy') as Trans,CanteenType,isnull(ContractorName,'') as ContractorName,";
        SSQL = SSQL + " isnull(CanteenMonth,'') as CanteenMonth,isnull(Cast(CanteenYear as varchar(10)),'') as CanteenYear,isnull(Format(CanteenAmt,'0.##'),'') as CanteenAmt";
        SSQL = SSQL + " from ContractorFoodDeduction where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and " + status + " order by ID desc";
        DataTable DT = objdata.RptEmployeeMultipleDetails(SSQL);

        if (ddlType.SelectedValue == "Pending")
        {
            pnlPending.Visible = true;
            Repeater1.DataSource = DT;
            Repeater1.DataBind();
        }
        else if (ddlType.SelectedValue == "Approved")
        {
            PnlApproved.Visible = true;
            Repeater2.DataSource = DT;
            Repeater2.DataBind();
        }
        else
        {
            PnlCancel.Visible = true;
            Repeater3.DataSource = DT;
            Repeater3.DataBind();
        }
    }

    protected void GridApproveEnquiryClick(object sender, CommandEventArgs e)
    {
        int id = Convert.ToInt32(e.CommandArgument);
        SSQL = "Update ContractorFoodDeduction set Status='1',ApprovedBy='" + SessionUser + "',ApprovedDate=getDate() where ID='" + id + "' and (Status is null or Status='0')";
        SSQL = SSQL + " and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
        objdata.RptEmployeeMultipleDetails(SSQL);
        ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Approved Successfully....!');", true);
        Load_Data();
    }

    protected void GridCancelEnquiryClick(object sender, CommandEventArgs e)
    {
        int id = Convert.ToInt32(e.CommandArgument);
        SSQL = "Update ContractorFoodDeduction set Status='-1',ApprovedBy='" + SessionUser + "',ApprovedDate=getDate() where ID='" + id + "' and (Status is null or Status='0')";
        SSQL = SSQL + " and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
        objdata.RptEmployeeMultipleDetails(SSQL);
        ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Cancelled Successfully....!');", true);
        Load_Data();
    }

}