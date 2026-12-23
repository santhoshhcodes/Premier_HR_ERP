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

public partial class HR_Master_MstQualify : System.Web.UI.Page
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
            Response.Redirect("../Default.aspx");
            Response.Write("Your session expired");
        }
        SessionCcode = Session["Ccode"].ToString();
        SessionLcode = Session["Lcode"].ToString();
        SessionUserName = Session["Usernmdisplay"].ToString();
        SessionUserID = Session["UserId"].ToString();
        //SessionRights = Session["Rights"].ToString();

        if (!IsPostBack)
        {
            Page.Title = "PREMIER :: Qualification Master";
            HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Menu_Head_HR_Master"));
            li.Attributes.Add("class", "droplink active open");
        }

        Load_Data_Qualification();
    }

    private void Load_Data_Qualification()
    {
        string query = "";
        DataTable DT = new DataTable();
        query = "Select * from MstQualification";
        DT = objdata.RptEmployeeMultipleDetails(query);
        Repeater1.DataSource = DT;
        Repeater1.DataBind();
    }

    protected void GridDeleteEnquiryClick(object sender, CommandEventArgs e)
    {
        try
        {
            string query;
            DataTable DT = new DataTable();

            bool RRights_Check = false;
            bool ErrFlag = false;

            RRights_Check = CommonClass_Function.DeleteRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Qualification");

            if (RRights_Check == false)
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights...');", true);
            }

            if (!ErrFlag)
            {
                query = "select * from MstQualification where Qualification='" + e.CommandName.ToString() + "'";
                DT = objdata.RptEmployeeMultipleDetails(query);

                if (DT.Rows.Count > 0)
                {
                    query = "delete from MstQualification where Qualification='" + e.CommandName.ToString() + "'";
                    objdata.RptEmployeeMultipleDetails(query);

                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Qualification Deleted Successfully...!');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('No Data Found..!');", true);
                }
                Load_Data_Qualification();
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
            string query;
            DataTable DT = new DataTable();

            bool RRights_Check = false;
            bool ErrFlag = false;

            RRights_Check = CommonClass_Function.ModifyRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Qualification");

            if (RRights_Check == false)
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights...');", true);
            }

            if (!ErrFlag)
            {
                query = "select * from MstQualification where Qualification='" + e.CommandName.ToString() + "'";
                DT = objdata.RptEmployeeMultipleDetails(query);

                if (DT.Rows.Count > 0)
                {
                    txtQualify.Text = DT.Rows[0]["Qualification"].ToString();


                    btnSave.Text = "Update";
                }
                else
                {
                    txtQualify.Text = "";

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
            string SaveMode = "Insert";
            string query = "";
            DataTable DT = new DataTable();

            bool RRights_Check = false;
            bool ErrFlag = false;

            RRights_Check = CommonClass_Function.AddRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Qualification");

            if (RRights_Check == false)
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights...');", true);
            }

            if (!ErrFlag)
            {
                query = "Delete  from MstQualification where Qualification='" + txtQualify.Text + "'";
                DT = objdata.RptEmployeeMultipleDetails(query);

                if (btnSave.Text == "Update")
                {
                    SaveMode = "Update";
                }
                else
                {
                    SaveMode = "Insert";
                }

                query = "Insert into MstQualification (Qualification)";
                query = query + "values('" + txtQualify.Text + "')";

                objdata.RptEmployeeMultipleDetails(query);

                if (SaveMode == "Update")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Qualification Updated Successfully...!');", true);
                }
                else if (SaveMode == "Insert")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Qualification Saved Successfully...!');", true);
                }
                else if (SaveMode == "Already")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Qualification Already Exists!');", true);
                }

                Load_Data_Qualification();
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
        txtQualify.Text = "";

        btnSave.Text = "Save";
    }
}
