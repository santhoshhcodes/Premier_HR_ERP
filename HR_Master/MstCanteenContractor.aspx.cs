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

public partial class HR_Master_MstCanteenContractor : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();

    string SessionCcode;
    string SessionLcode;
    string SessionUserID;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            Response.Redirect("../Default.aspx");
            return;
        }
        SessionCcode = Session["Ccode"].ToString();
        SessionLcode = Session["Lcode"].ToString();
        SessionUserID = Session["UserId"].ToString();

        if (!IsPostBack)
        {
            Page.Title = "PREMIER :: Canteen Contractor Master";
            HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Menu_Head_HR_Master"));
            if (li != null) li.Attributes.Add("class", "droplink active open");
        }

        Load_Data();
    }

    private void Load_Data()
    {
        string query = "Select ID,Name,ContactNo,Address from MstCanteenContractor order by ID desc";
        DataTable DT = objdata.RptEmployeeMultipleDetails(query);
        Repeater1.DataSource = DT;
        Repeater1.DataBind();
    }

    protected void GridEditEnquiryClick(object sender, CommandEventArgs e)
    {
        try
        {
            int id = Convert.ToInt32(e.CommandArgument);
            string query = "Select ID,Name,ContactNo,Address from MstCanteenContractor where ID=" + id;
            DataTable DT = objdata.RptEmployeeMultipleDetails(query);

            if (DT.Rows.Count > 0)
            {
                hfID.Value = DT.Rows[0]["ID"].ToString();
                txtName.Text = DT.Rows[0]["Name"].ToString();
                txtContact.Text = DT.Rows[0]["ContactNo"].ToString();
                txtAddress.Text = DT.Rows[0]["Address"].ToString();
                btnSave.Text = "Update";
            }
            else
            {
                Clear_All_Field();
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Contact Admin....!');", true);
        }
    }

    protected void GridDeleteEnquiryClick(object sender, CommandEventArgs e)
    {
        try
        {
            int id = Convert.ToInt32(e.CommandArgument);
            string query = "Select ID from MstCanteenContractor where ID=" + id;
            DataTable DT = objdata.RptEmployeeMultipleDetails(query);

            if (DT.Rows.Count > 0)
            {
                query = "Delete from MstCanteenContractor where ID=" + id;
                objdata.RptEmployeeMultipleDetails(query);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Canteen Contractor Deleted Successfully...!');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('No Data Found..!');", true);
            }
            Clear_All_Field();
            Load_Data();
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Contact Admin....!');", true);
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            string name = txtName.Text.Trim().Replace("'", "''");
            string contact = txtContact.Text.Trim().Replace("'", "''");
            string address = txtAddress.Text.Trim().Replace("'", "''");
            string query = "";

            if (name == "")
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the Name...!');", true);
                return;
            }

            // duplicate name check (ignore the row being edited)
            string dupId = (btnSave.Text == "Update" && hfID.Value != "") ? hfID.Value : "0";
            query = "Select ID from MstCanteenContractor where Name='" + name + "' and ID<>" + Convert.ToInt32(dupId);
            DataTable DT = objdata.RptEmployeeMultipleDetails(query);
            if (DT.Rows.Count > 0)
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Canteen Contractor Already Exists!');", true);
                return;
            }

            if (btnSave.Text == "Update" && hfID.Value != "")
            {
                query = "Update MstCanteenContractor set Name='" + name + "',ContactNo='" + contact + "',Address='" + address + "' where ID=" + Convert.ToInt32(hfID.Value);
                objdata.RptEmployeeMultipleDetails(query);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Canteen Contractor Updated Successfully...!');", true);
            }
            else
            {
                query = "Insert into MstCanteenContractor (Name,ContactNo,Address) values('" + name + "','" + contact + "','" + address + "')";
                objdata.RptEmployeeMultipleDetails(query);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Canteen Contractor Saved Successfully...!');", true);
            }

            Load_Data();
            Clear_All_Field();
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Contact Admin....!');", true);
        }
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        Clear_All_Field();
    }

    private void Clear_All_Field()
    {
        hfID.Value = "";
        txtName.Text = "";
        txtContact.Text = "";
        txtAddress.Text = "";
        btnSave.Text = "Save";
    }
}