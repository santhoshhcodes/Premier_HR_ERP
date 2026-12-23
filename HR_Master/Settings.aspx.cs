using Altius.BusinessAccessLayer.BALDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class admin_master_Settings : System.Web.UI.Page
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
            Page.Title = "PREMIER :: Lock Master";
            HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Menu_Head_HR_Master"));
            li.Attributes.Add("class", "droplink active open");

            Load_FormName();


        }
        Load_Data_Settings();
    }

    public void Load_Data_Settings()
    {
        string query = "";
        DataTable DT = new DataTable();
        query = "Select * from Settings_Date_Lock where Lcode='" + SessionLcode + "'";
        DT = objdata.RptEmployeeMultipleDetails(query);
        Repeater1.DataSource = DT;
        Repeater1.DataBind();
    }

    private void Load_FormName()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        ddlformname.Items.Clear();
        query = "Select *from Admin_Module_MenuForm_List ";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        ddlformname.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        ddlformname.DataTextField = "FormName";
        ddlformname.DataValueField = "FormName";
        ddlformname.DataBind();
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            string query = "";
            DataTable DT = new DataTable();

            bool RRights_Check = false;
            bool ErrFlag = false;

            RRights_Check = CommonClass_Function.AddRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Lock Master");

            if (RRights_Check == false)
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights...');", true);
            }

            if (!ErrFlag)
            {
                if (btnSave.Text == "Save")
                {
                    query = "Insert into Settings_Date_Lock(Form_Name,Day_Count,LCode,Ccode)";
                    query = query + "Values('Manual Attendance','" + txtdaycount.Text + "','" + SessionLcode + "','" + SessionCcode + "') ";


                    objdata.RptEmployeeMultipleDetails(query);

                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert(' Settings Saved Successfully...!');", true);
                }

                if (btnSave.Text == "Update")
                {
                    query = "Update Settings_Date_Lock set Day_Count = '" + txtdaycount.Text + "' ";
                    query = query + " where Ccode ='" + SessionCcode + "' And Lcode = '" + SessionLcode + "' And Form_Name = 'Manual Attendance' ";
                    objdata.RptEmployeeMultipleDetails(query);

                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert(' Settings Updated Successfully...!');", true);

                }


                Load_Data_Settings();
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

    protected void Clear_All_Field()
    {
        ddlformname.ClearSelection();
        txtdaycount.Text = "";

        btnSave.Text = "Save";
        btnSave.Visible = false;
    }


    protected void btnEditEnquiry_Grid_Command(object sender, CommandEventArgs e)
    {
        try
        {
            string query;
            DataTable DT = new DataTable();
            bool RRights_Check = false;
            bool ErrFlag = false;

            RRights_Check = CommonClass_Function.ModifyRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Lock Master");

            if (RRights_Check == false)
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights...');", true);
            }

            if (!ErrFlag)
            {
                query = "select * from Settings_Date_Lock where Ccode ='" + SessionCcode + "' And Lcode = '" + SessionLcode + "' And ";
                query = query + " Form_Name = 'Manual Attendance'";

                DT = objdata.RptEmployeeMultipleDetails(query);

                if (DT.Rows.Count > 0)
                {
                    hiddenid.Value = e.CommandName.ToString();
                    ddlformname.SelectedValue = "Manual Attendance";
                    txtdaycount.Text = DT.Rows[0]["Day_Count"].ToString();
                    btnSave.Text = "Update";
                    btnSave.Visible = true;
                }
                else
                {

                    ddlformname.ClearSelection();
                    txtdaycount.Text = "";

                    btnSave.Text = "Save";
                    btnSave.Visible = false;
                }
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void btnDeleteEnquiry_Grid_Command(object sender, CommandEventArgs e)
    {
        try
        {
            string query;
            DataTable DT = new DataTable();
            bool RRights_Check = false;
            bool ErrFlag = false;

            RRights_Check = CommonClass_Function.DeleteRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Lock Master");

            if (RRights_Check == false)
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights...');", true);
            }

            if (!ErrFlag)
            {

                query = "select * from Settings_Date_Lock where Ccode ='" + SessionCcode + "' And Lcode = '" + SessionLcode + "'";
                query = query + " And Form_Name = 'Manual Attendance' ";

                DT = objdata.RptEmployeeMultipleDetails(query);

                if (DT.Rows.Count > 0)
                {
                    query = "delete from Settings_Date_Lock where Ccode ='" + SessionCcode + "' And Lcode = '" + SessionLcode + "' ";
                    query = query + " And Form_Name = 'Manual Attendance' ";
                    objdata.RptEmployeeMultipleDetails(query);

                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Settings Deleted Successfully...!');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('No Data Found..!');", true);
                }
                Load_Data_Settings();
            }
        }
        catch (Exception ex)
        {

        }
    }

}