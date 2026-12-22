using Altius.BusinessAccessLayer.BALDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class DepartmentAllot_Main : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();
    TransactionNoGenerate CommonClass_Function = new TransactionNoGenerate();

    string SessionCompanyName;
    string SessionUserRole;
    string SessionLocationName;
    string SSQL = "";
    bool ErrFlg = false;
    string SessionCcode = "";
    string SessionLcode = "";
    string SessionUserID = "";
    protected void Page_Load(object sender, EventArgs e)
    {

        if ((string)Session["UserID"] == null)
        {
            Response.Redirect("../Default.aspx");
        }
        else
        {
            SessionCcode = Session["Ccode"].ToString();
            SessionLcode = Session["Lcode"].ToString();
            SessionUserID = Session["UserId"].ToString();


            if (!IsPostBack)
            {
                Page.Title = "HR Module :: Department Allocation";
                //HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Link_Admin_Master"));
                //li.Attributes.Add("class", "droplink active open");

                Load_Data();

            }

            Load_Data();
        }
    }

    private void Load_Data()
    {
        string query = "";
        DataTable Dt = new DataTable();
        query = "Select * from Mst_DepartmentAttocation_Main  where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
        Dt = objdata.RptEmployeeMultipleDetails(query);
        Repeater1.DataSource = Dt;
        Repeater1.DataBind();
    }

    protected void btnAddNew_Click(object sender, EventArgs e)
    {
        Session.Remove("TRS");
        Response.Redirect("Department_Allot.aspx");
    }

    protected void btnEdit_Click(object sender, CommandEventArgs e)
    {
        string TR = e.CommandName.ToString();

        Session.Remove("TRS");
        Session.Remove("TrainingID");
        Session["TRS"] = e.CommandName.ToString();
        Session["TrainingID"] = e.CommandArgument.ToString();
        Response.Redirect("Department_Allot.aspx");
    }

    protected void btnEntryDelete_Click(object sender, CommandEventArgs e)
    {
        string[] Commad = e.CommandArgument.ToString().Split(',');
        string TraningName = Commad[0];
        string TrainingDate = Commad[1];

        SSQL = "Delete from Mst_DepartmentAttocation_Main  where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
        SSQL += " And DeptAllotID='" + e.CommandName.ToString() + "'";
        objdata.RptEmployeeMultipleDetails(SSQL);

        SSQL = "Delete from Mst_DepartmentAttocation_Sub  where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
        SSQL += " And DeptAllotID='" + e.CommandName.ToString() + "'";

        Load_Data();
    }
}