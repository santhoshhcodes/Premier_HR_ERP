using Altius.BusinessAccessLayer.BALDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class admin_master_AutoMail_ID_Shift : System.Web.UI.Page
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
            Page.Title = "PREMIER :: Shift Details";
            HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Menu_Head_HR_Master"));
            li.Attributes.Add("class", "droplink active open");

            Load_Shift();
        }

        Load_Data_Automail_ID_Shift();
    }

    private void Load_Data_Automail_ID_Shift()
    {
        try
        {
            string query = "";
            DataTable DT = new DataTable();
            query = "Select * from HR_Daily_Shift_Mail_Address where Loccode='" + SessionLcode + "' And CompCode='" + SessionCcode + "'";
            DT = objdata.RptEmployeeMultipleDetails(query);
            Repeater1.DataSource = DT;
            Repeater1.DataBind();
        }
        catch (Exception ex)
        {

        }
    }

    private void Load_Shift()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        ddlshift.Items.Clear();
        query = "Select *from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        ddlshift.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["ShiftDesc"] = "--SELECT--";
        dr["ShiftDesc"] = "--SELECT--";
        dtdsupp.Rows.InsertAt(dr, 0);
        ddlshift.DataTextField = "ShiftDesc";
        ddlshift.DataValueField = "ShiftDesc";
        ddlshift.DataBind();
    }



    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            bool EErrFlag = false;
            bool RRights_Check = false;

            RRights_Check = CommonClass_Function.AddRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Auto MailID Master");

            if (RRights_Check == false)
            {
                EErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Add...');", true);
            }
            if (!EErrFlag)
            {
                string query = "";
                DataTable DT = new DataTable();
                //DT = objdata.RptEmployeeMultipleDetails(query);


                if (btnSave.Text == "Save")
                {
                    query = "Insert into HR_Daily_Shift_Mail_Address(Shift,Shift_Type,Mail_Time,Shift_From,Shift_To,ToAddress,CC_Add,BCC_Add,LocCode,CompCode)";
                    query = query + "Values('" + ddlshift.SelectedValue + "','" + ddlshifttype.SelectedValue + "','" + txtmailtime.Text + "','" + txtshiftfrom.Text + "','" + txtshiftto.Text + "', ";
                    query = query + "'" + txttoaddress.Text + "','" + txtccadd.Text + "','" + txtbccadd.Text + "','" + SessionLcode + "','" + SessionCcode + "')";
                    objdata.RptEmployeeMultipleDetails(query);

                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('AutoMail_ID_Shift Saved Successfully...!');", true);
                }

                if (btnSave.Text == "Update")
                {
                    query = "Update HR_Daily_Shift_Mail_Address set Shift_Type = '" + ddlshifttype.SelectedValue + "',Mail_Time = '" + txtmailtime.Text + "',Shift_From = '" + txtshiftfrom.Text + "',Shift_To = '" + txtshiftto.Text + "', ";
                    query = query + "ToAddress = '" + txttoaddress.Text + "',CC_Add = '" + txtccadd.Text + "',BCC_Add = '" + txtbccadd.Text + "'  ";
                    query = query + " where CompCode ='" + SessionCcode + "' And LocCode = '" + SessionLcode + "' And Shift = '" + hiddenid.Value + "' ";
                    objdata.RptEmployeeMultipleDetails(query);

                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('AutoMail_ID_Shift Updated Successfully...!');", true);

                }


                Load_Data_Automail_ID_Shift();
                Clear_All_Field();
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void Clear_All_Field()
    {
        ddlshift.ClearSelection();
        ddlshifttype.ClearSelection();
        txtmailtime.Text = "";
        txtshiftfrom.Text = "";
        txtshiftto.Text = "";
        txttoaddress.Text = "";
        txtccadd.Text = "";
        txtbccadd.Text = "";

        btnSave.Text = "Save";
    }
    protected void btnClear_Click(object sender, EventArgs e)
    {
        Clear_All_Field();
    }

    protected void btnEditEnquiry_Grid_Command(object sender, CommandEventArgs e)
    {
        try
        {
            bool EErrFlag = false;
            bool RRights_Check = false;

            RRights_Check = CommonClass_Function.ModifyRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Auto MailID Master");

            if (RRights_Check == false)
            {
                EErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Edit...');", true);
            }
            if (!EErrFlag)
            {
                string query;
                DataTable DT = new DataTable();


                query = "select * from HR_Daily_Shift_Mail_Address where CompCode ='" + SessionCcode + "' And LocCode = '" + SessionLcode + "' And Shift = '" + e.CommandName.ToString() + "'";
                DT = objdata.RptEmployeeMultipleDetails(query);

                if (DT.Rows.Count > 0)
                {
                    hiddenid.Value = e.CommandName.ToString();
                    ddlshift.SelectedValue = DT.Rows[0]["Shift"].ToString();
                    ddlshifttype.SelectedValue = DT.Rows[0]["Shift_Type"].ToString();
                    txtmailtime.Text = DT.Rows[0]["Mail_Time"].ToString();
                    txtshiftfrom.Text = DT.Rows[0]["Shift_From"].ToString();
                    txtshiftto.Text = DT.Rows[0]["Shift_To"].ToString();
                    txttoaddress.Text = DT.Rows[0]["ToAddress"].ToString();
                    txtccadd.Text = DT.Rows[0]["CC_Add"].ToString();
                    txtbccadd.Text = DT.Rows[0]["BCC_Add"].ToString();

                    btnSave.Text = "Update";
                }
                else
                {
                    ddlshift.ClearSelection();
                    ddlshifttype.ClearSelection();
                    txtmailtime.Text = "";
                    txtshiftfrom.Text = "";
                    txtshiftto.Text = "";
                    txttoaddress.Text = "";
                    txtccadd.Text = "";
                    txtbccadd.Text = "";


                    btnSave.Text = "Save";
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
            bool EErrFlag = false;
            bool RRights_Check = false;

            RRights_Check = CommonClass_Function.DeleteRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Auto MailID Master");

            if (RRights_Check == false)
            {
                EErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Delete...');", true);
            }

            if (!EErrFlag)
            {
                string query;
                DataTable DT = new DataTable();


                query = "select * from HR_Daily_Shift_Mail_Address where CompCode ='" + SessionCcode + "' And LocCode = '" + SessionLcode + "' And Shift = '" + e.CommandName.ToString() + "'";
                DT = objdata.RptEmployeeMultipleDetails(query);

                if (DT.Rows.Count > 0)
                {
                    query = "delete from HR_Daily_Shift_Mail_Address where CompCode ='" + SessionCcode + "' And LocCode = '" + SessionLcode + "' And Shift = '" + e.CommandName.ToString() + "' ";
                    objdata.RptEmployeeMultipleDetails(query);

                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('AutoMail_ID_Shift Deleted Successfully...!');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('No Data Found..!');", true);
                }
                Load_Data_Automail_ID_Shift();
            }
        }
        catch (Exception ex)
        {

        }
    }
}