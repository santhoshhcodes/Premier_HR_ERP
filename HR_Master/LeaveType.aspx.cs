using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Altius.BusinessAccessLayer.BALDataAccess;

public partial class HR_Master_LeaveType : System.Web.UI.Page
{
    string SessionCcode;
    string SessionLcode;
    string SessionUserID;
    string SessionUserName;
    string SessionRights;
    BALDataAccess objdata = new BALDataAccess();
    TransactionNoGenerate CommonClass_Function = new TransactionNoGenerate();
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


        if (!IsPostBack)
        {
            Page.Title = "PREMIER :: LeaveType Master";
        }
        Load_Data();

    }
    //protected void chkExment_CheckedChanged(object sender, EventArgs e)
    //{
    //    Load_Data();
    //}
    protected void GridDeleteEnquiryClick(object sender, CommandEventArgs e)
    {
        try
        {
            bool EErrFlag = false;
            bool RRights_Check = false;

            RRights_Check = CommonClass_Function.DeleteRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Leave Type Master");

            if (RRights_Check == false)
            {
                EErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Delete...');", true);
            }
            if (!EErrFlag)
            {
                string query = "";
                DataTable DT = new DataTable();
                query = "delete  from HR_Leavetype where id = '" + e.CommandName.ToString() + "'";
                DT = objdata.RptEmployeeMultipleDetails(query);
                Load_Data();
            }
        }
        catch (Exception ex)
        {
            lblErrMsg.Text = ex.Message.ToString();
        }
    }

    private void Load_Data()
    {
        string query = "";
        DataTable DT = new DataTable();
        query = "Select * from HR_LeaveType where LocCode='" + SessionLcode + "' And CompCode='" + SessionCcode + "'";
        query = query + " order by id ASC";
        DT = objdata.RptEmployeeMultipleDetails(query);
        Repeater1.DataSource = DT;
        Repeater1.DataBind();
    }

    protected void btnSave_Click(Object sender, EventArgs e)
    {
        try
        {
            bool EErrFlag = false;
            bool RRights_Check = false;

            RRights_Check = CommonClass_Function.AddRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Leave Type Master");

            if (RRights_Check == false)
            {
                EErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Add...');", true);
            }

            if (!EErrFlag)
            {
                DataTable DT = new DataTable();
                bool ErrFlag = false;
                string query = "";

                if (leavetype.Text == "")
                {
                    ErrFlag = true;
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('Enter the Leavetype...');", true);

                }

                else if (!ErrFlag)
                {
                    if (btnSave.Text == "Save")
                    {
                        query = "select Leavetype,ShortName from HR_Leavetype where Leavetype='" + leavetype.Text + "' And LocCode='" + SessionLcode + "' And CompCode='" + SessionCcode + "'";
                        DT = objdata.RptEmployeeMultipleDetails(query);

                        if (DT.Rows.Count != 0)
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('Already registered ...');", true);

                        }
                        else
                        {
                            query = "INSERT INTO HR_Leavetype(LeaveType,fixed,CompCode,LocCode,ShortName,visible,MultiDateOpt)VALUES('" + leavetype.Text + "','" + CheckBox1.Checked + "','" + SessionCcode + "','" + SessionLcode + "','" + ShortName.Text + "','" + Checkman.Checked + "','" + CheckMulti.Checked + "')";

                            DT = objdata.RptEmployeeMultipleDetails(query);

                        }
                    }
                    else if (btnSave.Text == "Update")
                    {
                        query = "update  HR_Leavetype set LeaveType='" + leavetype.Text + "', visible='" + Checkman.Checked + "', MultiDateOpt='" + CheckMulti.Checked + "', fixed='" + CheckBox1.Checked + "',ShortName='" + ShortName.Text + "' where id='" + htnid.Value + "'";
                        query = query + " And LocCode='" + SessionLcode + "' And CompCode='" + SessionCcode + "'";
                        DT = objdata.RptEmployeeMultipleDetails(query);

                        // Load_Data();
                    }
                    Load_Data();
                    Clear_Field();
                    btnSave.Text = "Save";
                }

            }
        }
        catch (Exception ex)
        {
            lblErrMsg.Text = ex.Message.ToString();
        }

    }


    protected void btnClear_Click(object sender, EventArgs e)
    {
        Clear_Field();
    }

    private void Clear_Field()
    {
        leavetype.Text = "";
        CheckBox1.Checked = false;
        Checkman.Checked = false;
        CheckMulti.Checked = false;
        btnSave.Text = "Save";
        ShortName.Text = "";
    }


    protected void btnEditEnquiry_Grid_Command(object sender, CommandEventArgs e)
    {
        try
        {
            bool EErrFlag = false;
            bool RRights_Check = false;

            RRights_Check = CommonClass_Function.ModifyRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Leave Type Master");

            if (RRights_Check == false)
            {
                EErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Edit...');", true);
            }
            if (!EErrFlag)
            {
                string query = "";

                DataTable DT = new DataTable();

                query = "select id,LeaveType,fixed,ShortName,ManualAttn,MultiDateOpt,visible from HR_Leavetype where id = '" + e.CommandName.ToString() + "'";

                DT = objdata.RptEmployeeMultipleDetails(query);

                for (int i = 0; i < DT.Rows.Count; i++)
                {
                    leavetype.Text = DT.Rows[i]["LeaveType"].ToString();
                    ShortName.Text = DT.Rows[i]["ShortName"].ToString();
                    CheckBox1.Checked = Convert.ToBoolean(DT.Rows[i]["fixed"]);
                    Checkman.Checked = Convert.ToBoolean(DT.Rows[i]["visible"]);
                    CheckMulti.Checked = Convert.ToBoolean(DT.Rows[i]["MultiDateOpt"]);
                    htnid.Value = DT.Rows[i]["id"].ToString();

                    btnSave.Text = "Update";
                }

                Load_Data();
            }
        }
        catch (Exception ex)
        {
            lblErrMsg.Text = ex.Message.ToString();
        }
    }
}