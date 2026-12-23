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


public partial class Mst_WorkArea : System.Web.UI.Page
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
            Response.Redirect("Default.aspx");
            Response.Write("Your session expired");
        }
        SessionCcode = Session["Ccode"].ToString();
        SessionLcode = Session["Lcode"].ToString();
        SessionUserName = Session["Usernmdisplay"].ToString();
        SessionUserID = Session["UserId"].ToString();
        //SessionRights = Session["Rights"].ToString();

        if (!IsPostBack)
        {
            Page.Title = "PREMIER :: Agent Master";
            //HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Link_Admin_Master"));
            //li.Attributes.Add("class", "droplink active open");
        }

        Load_Data_Agent();
        //Load_Parent_Commission();
    }

    private void Load_Data_Agent()
    {
        try
        {
            string query = "";
            DataTable DT = new DataTable();
            query = "Select * from MstAgent where Ccode='" + SessionCcode + "' and LCode='" + SessionLcode + "' ";
            DT = objdata.RptEmployeeMultipleDetails(query);
            Repeater1.DataSource = DT;
            Repeater1.DataBind();
        }
        catch (Exception ex)
        {

        }
    }

    protected void GridDeleteEnquiryClick(object sender, CommandEventArgs e)
    {
        try
        {
            bool EErrFlag = false;
            bool RRights_Check = false;

            RRights_Check = CommonClass_Function.DeleteRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Agent Master");

            if (RRights_Check == false)
            {
                EErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Delete...');", true);
            }
            if (!EErrFlag)
            {
                string query;
                DataTable DT = new DataTable();


                query = "select * from MstAgent where Ccode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
                query = query + " And AgentID ='" + e.CommandName.ToString() + "'";

                DT = objdata.RptEmployeeMultipleDetails(query);

                if (DT.Rows.Count > 0)
                {
                    query = "Delete from MstAgent where AgentID='" + e.CommandName.ToString() + "' and Ccode='" + SessionCcode + "' ";
                    query = query + " and LCode='" + SessionLcode + "' ";

                    objdata.RptEmployeeMultipleDetails(query);

                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Agent Deleted Successfully...!');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('No Data Found..!');", true);
                }
                Load_Data_Agent();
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
            bool EErrFlag = false;
            bool RRights_Check = false;

            RRights_Check = CommonClass_Function.ModifyRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Agent Master");

            if (RRights_Check == false)
            {
                EErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Edit...');", true);
            }
            if (!EErrFlag)
            {
                string query;
                DataTable DT = new DataTable();


                query = "select * from MstAgent where Ccode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
                query = query + " And AgentID ='" + e.CommandName.ToString() + "'";

                DT = objdata.RptEmployeeMultipleDetails(query);

                if (DT.Rows.Count > 0)
                {
                    txtAgentID.Value = DT.Rows[0]["AgentID"].ToString();
                    txtAgentName.Text = DT.Rows[0]["AgentName"].ToString();
                    txtMobileNo.Text = DT.Rows[0]["Mobile"].ToString();
                    txtLocation.Text = DT.Rows[0]["Location"].ToString();
                    txtCommission.Text = DT.Rows[0]["Commission"].ToString();
                    txtAddress.Text = DT.Rows[0]["Address"].ToString();
                    btnSave.Text = "Update";
                }
                else
                {
                    txtAgentID.Value = "";
                    txtAgentName.Text = "";
                    txtMobileNo.Text = "";
                    txtLocation.Text = "";
                    txtCommission.Text = "0";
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
            bool EErrFlag = false;
            bool RRights_Check = false;

            RRights_Check = CommonClass_Function.AddRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Agent Master");

            if (RRights_Check == false)
            {
                EErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Add...');", true);
            }
            if (!EErrFlag)
            {
                string SaveMode = "Insert";
                string query = "";
                DataTable DT = new DataTable();


                if (btnSave.Text == "Update")
                {
                    SaveMode = "Update";

                    query = "Update MstAgent set AgentName='" + txtAgentName.Text.ToUpper() + "',Mobile='" + txtMobileNo.Text + "',";
                    query = query + " Location='" + txtLocation.Text + "',Commission='" + txtCommission.Text + "',Address='" + txtAddress.Text + "'";
                    query = query + " Where AgentID='" + txtAgentID.Value + "' and Ccode='" + SessionCcode + "' and LCode='" + SessionLcode + "' ";

                    objdata.RptEmployeeMultipleDetails(query);

                }
                else
                {
                    query = "select * from MstAgent where AgentName='" + txtAgentName.Text.ToUpper() + "'";
                    DT = objdata.RptEmployeeMultipleDetails(query);

                    if (DT.Rows.Count > 0)
                    {
                        SaveMode = "Already";
                    }
                    else
                    {
                        SaveMode = "Insert";

                        query = "Insert into MstAgent(Ccode,LCode,AgentName,Mobile,Location,Commission,Address) values('" + SessionCcode + "', ";
                        query = query + " '" + SessionLcode + "','" + txtAgentName.Text.ToUpper() + "','" + txtMobileNo.Text + "',";
                        query = query + " '" + txtLocation.Text + "','" + txtCommission.Text + "','" + txtAddress.Text + "')";

                        objdata.RptEmployeeMultipleDetails(query);
                    }

                }

                if (SaveMode == "Update")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Agent Updated Successfully...!');", true);
                }
                else if (SaveMode == "Insert")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Agent Saved Successfully...!');", true);
                }
                else if (SaveMode == "Already")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Agent Already Exists!');", true);
                }

                Load_Data_Agent();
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
        txtAgentID.Value = "";
        txtAgentName.Text = "";
        txtMobileNo.Text = "";
        txtLocation.Text = "";
        txtCommission.Text = "0";
        btnSave.Text = "Save";
        txtAddress.Text = "";
    }

    protected void BtnParentComm_Save_Click(object sender, EventArgs e)
    {
        string query = "";
        DataTable DT_P = new DataTable();

        if (txtParent_Commission.Text.ToString() != "" && txtParent_Commission.Text.ToString() != "0" && txtParent_Commission.Text.ToString() != "0.00" && txtParent_Commission.Text.ToString() != "0.0")
        {
            query = "Select * from Commission_Parent_Mst where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
            DT_P = objdata.RptEmployeeMultipleDetails(query);
            if (DT_P.Rows.Count != 0)
            {
                query = "Delete from Commission_Parent_Mst where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
                objdata.RptEmployeeMultipleDetails(query);
            }
            query = "Insert Into Commission_Parent_Mst(Ccode,Lcode,Commission_Amt) Values('" + SessionCcode + "','" + SessionLcode + "','" + txtParent_Commission.Text + "')";
            objdata.RptEmployeeMultipleDetails(query);
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Parents Commission Saved...!');", true);
        }
        else
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the Parents Commission...!');", true);
        }
    }

    private void Load_Parent_Commission()
    {
        string query = "";
        DataTable DT_P = new DataTable();
        query = "Select * from Commission_Parent_Mst where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
        DT_P = objdata.RptEmployeeMultipleDetails(query);
        if (DT_P.Rows.Count != 0)
        {
            txtParent_Commission.Text = DT_P.Rows[0]["Commission_Amt"].ToString();
        }
    }
}
