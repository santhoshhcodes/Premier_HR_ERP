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
using System.IO;
using System.Data.OleDb;
using Payroll;

public partial class HR_ShiftAllowance : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();
    TransactionNoGenerate CommonClass_Function = new TransactionNoGenerate();

    string SessionCcode;
    string SessionLcode;
    string SessionUserID;
    string SessionUserName;
    string SessionRights;

    string MonthID;
    string Month;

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
            Page.Title = "PREMIER :: Shift Allowance Master";
            HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Menu_Head_HR_Master"));
            li.Attributes.Add("class", "droplink active open");
            //Fin_Year_Add();
            Load_WagesType();
            Load_Shift();
        }

        Load_Data_ShiftAllowance();
    }

    private void Load_WagesType()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        ddlWages.Items.Clear();
        query = "Select *from MstEmployeeType where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        ddlWages.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["EmpType"] = "-Select-";
        dr["EmpType"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        ddlWages.DataTextField = "EmpType";
        ddlWages.DataValueField = "EmpType";
        ddlWages.DataBind();
    }
    private void Load_Shift()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        ddlShift.Items.Clear();
        query = "Select ShiftDesc from Shift_Mst where Compcode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        ddlShift.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["ShiftDesc"] = "-Select-";
        dr["ShiftDesc"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        ddlShift.DataTextField = "ShiftDesc";
        ddlShift.DataValueField = "ShiftDesc";
        ddlShift.DataBind();
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            string SaveMode = "Insert";
            string query = "";
            DataTable DT = new DataTable();
            bool ErrFlag = false;

            DataTable DT_NFH = new DataTable();

            bool RRights_Check = false;

            RRights_Check = CommonClass_Function.AddRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Shift Allowance");

            if (RRights_Check == false)
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights...');", true);
            }

            if (!ErrFlag)
            {
                if (btnSave.Text == "Save")
                {
                    query = "Select * from MstshiftAllowance where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
                    query = query + " And Wages='" + ddlWages.SelectedValue + "' And Shift='" + ddlShift.SelectedValue + "'";
                    DT_NFH = objdata.RptEmployeeMultipleDetails(query);
                    if (DT_NFH.Rows.Count != 0)
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('This Employee was Already Registered');", true);
                    }
                    else
                    {
                        query = "Insert into MstshiftAllowance (Ccode,Lcode,Wages,Shift,Amount,AllowanceType,FromTime,ToTime) ";
                        query = query + " Values ('" + SessionCcode + "','" + SessionLcode + "','" + ddlWages.SelectedValue + "',";
                        query = query + " '" + ddlShift.SelectedValue + "','" + txtAmnt.Text + "','" + ddltype.SelectedValue + "','" + txtFromTime.Text + "','" + txtTotime.Text + "')";
                        objdata.RptEmployeeMultipleDetails(query);
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Saved Successfully...!');", true);
                    }
                }
                else if (btnSave.Text == "Update")
                {
                    query = "Update MstshiftAllowance set FromTime='" + txtFromTime.Text + "',ToTime='" + txtTotime.Text + "',Amount='" + txtAmnt.Text + "' ";
                    query = query + " ,Wages='" + ddlWages.SelectedValue + "',Shift='" + ddlShift.SelectedValue + "',AllowanceType='" + ddltype.SelectedValue + "'";
                    query = query + " Where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
                    query = query + " And Auto_id='" + hfAutotid.Value + "'";
                    objdata.RptEmployeeMultipleDetails(query);


                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Updated Successfully...!');", true);
                }

            }
            Load_Data_ShiftAllowance();
            Clear_All_Field();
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
        ddlWages.SelectedValue = "-Select-";
        ddlShift.SelectedValue = "-Select-";
        txtFromTime.Text = "";txtTotime.Text = "";
        txtAmnt.Text = "0";
        btnSave.Text = "Save";
    }

    protected void GridDeleteEnquiryClick(object sender, CommandEventArgs e)
    {
        try
        {
            string query = "";
            DataTable DT = new DataTable();

            bool RRights_Check = false;
            bool ErrFlag = false;

            RRights_Check = CommonClass_Function.DeleteRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Shift Allowance");

            if (RRights_Check == false)
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights...');", true);
            }

            if (!ErrFlag)
            {
                query = "Select * from MstshiftAllowance where ";
                query = query + " And Auto_id='" + e.CommandName.ToString() + "' And Ccode='" + SessionCcode + "'";
                query = query + " And Lcode='" + SessionLcode + "'";
                DT = objdata.RptEmployeeMultipleDetails(query);

                if (DT.Rows.Count != 0)
                {
                    query = "Delete from MstshiftAllowance where ";
                    query = query + " And Auto_id='" + e.CommandName.ToString() + "' And Ccode='" + SessionCcode + "'";
                    query = query + " And Lcode='" + SessionLcode + "'";
                    objdata.RptEmployeeMultipleDetails(query);

                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Shift Allowance Details Deleted Successfully');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Allowance Not Found');", true);
                }
                Load_Data_ShiftAllowance();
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
            string query = "";
            DataTable DT = new DataTable();
            DataTable DTS = new DataTable();

            bool RRights_Check = false;
            bool ErrFlag = false;

            RRights_Check = CommonClass_Function.ModifyRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Shift Allowance");

            if (RRights_Check == false)
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights...');", true);
            }

            if (!ErrFlag)
            {

                query = "Select * from MstshiftAllowance ";
                query = query + " Where Auto_id='" + e.CommandName.ToString() + "' And Ccode='" + SessionCcode + "'";
                query = query + " And Lcode='" + SessionLcode + "'";
                DT = objdata.RptEmployeeMultipleDetails(query);

                if (DT.Rows.Count != 0)
                {
                    ddlWages.SelectedValue = DT.Rows[0]["Wages"].ToString();
                    ddlShift.SelectedValue = DT.Rows[0]["Shift"].ToString();
                    ddltype.SelectedValue = DT.Rows[0]["AllowanceType"].ToString();
                    txtFromTime.Text = DT.Rows[0]["FromTime"].ToString();
                    txtTotime.Text = DT.Rows[0]["ToTime"].ToString();
                    txtAmnt.Text = DT.Rows[0]["Amount"].ToString();
                    hfAutotid.Value = e.CommandName.ToString();
                    btnSave.Text = "Update";
                }
                else
                {
                    ddlWages.SelectedValue = "-Select-";
                    ddlShift.SelectedValue = "-Select-";
                    txtFromTime.Text = ""; txtTotime.Text = "";
                    txtAmnt.Text = "0";
                    btnSave.Text = "Save";
                }
            }
        }
        catch (Exception ex)
        {

        }
    }

    private void Load_Data_ShiftAllowance()
    {
        string query = "";
        DataTable DT = new DataTable();
        DataTable DT_V = new DataTable();
        query = "Select * from MstshiftAllowance where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
        DT = objdata.RptEmployeeMultipleDetails(query);

        Repeater1.DataSource = DT;
        Repeater1.DataBind();
    }

    public override void VerifyRenderingInServerForm(Control control)
    {
        /* Verifies that the control is rendered */
    }


}

