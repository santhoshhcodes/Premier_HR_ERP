using Altius.BusinessAccessLayer.BALDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Supervisor_OT_Entry : System.Web.UI.Page
{
    System.Web.UI.WebControls.DataGrid GvExcel =
                  new System.Web.UI.WebControls.DataGrid();

    BALDataAccess objdata = new BALDataAccess();
    TransactionNoGenerate CommonClass_Function = new TransactionNoGenerate();
    string SessionCcode;
    string SessionLcode;
    string SessionUserID;
    string SessionUserName;
    string SessionQuotationNo;
    string SessionFinYearCode;
    string SessionFinYearVal;
    string query;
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
            Page.Title = "PREMIER :: Supervisor OT Entry";

          
            Load_Employee_No();
            Load_Shift_Name();

        }
        Load_Data();

    }

    protected void Load_Data()
    {
        string query = "";
        DataTable DT = new DataTable();
        query = " select * from Supervisor_OT_Entry  where CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "' ";
        DT = objdata.RptEmployeeMultipleDetails(query);
        Repeater1.DataSource = DT;
        Repeater1.DataBind();
    }

    private void Load_Employee_No()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        ddlempno.Items.Clear();
        query = "select * from Employee_Mst where CompCode = '"+ SessionCcode +"' and LocCode= '"+ SessionLcode +"' And Isactive='Yes' ";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        ddlempno.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["ExistingCode"] = "-Select-";
        dr["ExistingCode"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        ddlempno.DataTextField = "ExistingCode";
        ddlempno.DataValueField = "ExistingCode";
        ddlempno.DataBind();

    }

    private void Load_Shift_Name()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        ddlshiftname.Items.Clear();
        query = "select * from Shift_Mst where CompCode = '" + SessionCcode + "' and LocCode= '" + SessionLcode + "'";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        ddlshiftname.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["ShiftDesc"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        ddlshiftname.DataTextField = "ShiftDesc";
        ddlshiftname.DataValueField = "ShiftDesc";
        ddlshiftname.DataBind();

    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
           
            bool ErrFlag = false;
            bool RRights_Check = false;
            DataTable DT = new DataTable();

            RRights_Check = CommonClass_Function.AddRights_Check(SessionCcode, SessionLcode, SessionUserID, "7", "3", "Supervisor OT Entry");

            if (RRights_Check == false)
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Add...');", true);
            }



            if (btnSave.Text == "Update")
            {

                query = " Update Supervisor_OT_Entry set EmpName = '" + txtempname.Text + "',Dept = '',OTHrs ='" + txtothrs.Text + "',  ";
                query += " TranDate = '" + txtDate.Text + "',ShiftName = '" + ddlshiftname.SelectedItem.Text + "' ";
                query += " where CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "' and TokenNo = '" + ddlempno.SelectedItem.Text + "'";
                objdata.RptEmployeeMultipleDetails(query);

                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Supervisor OT Entry Updated Successfully...!');", true);

            }

            if (btnSave.Text != "Update")
            {


                if (!ErrFlag)
                {
                    query = "Insert Into Supervisor_OT_Entry(EmpName,Dept,TokenNo,InTime,OutTime,OTHrs,TranDate,Status,CCode,LCode,Subsection,Update_Status,CreateBy,CreateOn,ShiftName) ";
                    query += " Values( '" + txtempname.Text + "','','" + ddlempno.SelectedItem.Text + "','','','" + txtothrs.Text + "','" + txtDate.Text + "','3','" + SessionCcode + "', ";
                    query += " '" + SessionLcode + "','','0','" + SessionUserID + "',getdate(),'" + ddlshiftname.SelectedItem.Text + "' ) ";
                    objdata.RptEmployeeMultipleDetails(query);

                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Supervisor OT Entry Inserted Successfully...!');", true);
                }
            }

            Load_Data();
            Clear_All_Field();
        }
        catch(Exception ex)
        {

        }
    }

    protected void GridEditEntryClick(object sender, CommandEventArgs e)
    {
        try
        {
            bool EErrFlag = false;
            bool RRights_Check = false;

            RRights_Check = CommonClass_Function.ModifyRights_Check(SessionCcode, SessionLcode, SessionUserID, "7", "3", "Supervisor OT Entry");

            if (RRights_Check == false)
            {
                EErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Edit...');", true);
            }

            if (!EErrFlag)
            {

                string query = "";
                DataTable DT = new DataTable();
                query = "Select * from Supervisor_OT_Entry where id ='" + e.CommandName.ToString() + "'";
                DT = objdata.RptEmployeeMultipleDetails(query);

                if (DT.Rows.Count != 0)
                {
                    ddlempno.SelectedItem.Text = DT.Rows[0]["TokenNo"].ToString();
                    txtempname.Text = DT.Rows[0]["EmpName"].ToString();
                    txtDate.Text = DT.Rows[0]["TranDate"].ToString();
                    txtothrs.Text = DT.Rows[0]["OTHrs"].ToString();
                    ddlshiftname.SelectedItem.Text = DT.Rows[0]["ShiftName"].ToString();
                    

                    btnSave.Text = "Update";
                }
                else
                {
                    ddlempno.ClearSelection();
                    txtempname.Text = "" ;
                    txtDate.Text = "";
                    txtothrs.Text = "";
                    ddlshiftname.ClearSelection(); 
                    btnSave.Text = "Save";
                }
            }
            Load_Data();
        }
        catch (Exception ex)
        {

        }
    }
      protected void Clear_All_Field()
    {
        ddlempno.SelectedItem.Text="-Select-";
        txtempname.Text = "";
        txtDate.Text = "";
        txtothrs.Text = "";
        ddlshiftname.SelectedItem.Text = "-Select-";

        btnSave.Text = "Save";
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        Clear_All_Field();
    }

    protected void btnDeleteEnquiry_Grid_Command(object sender, CommandEventArgs e)
    {
        try
        {
            string query;
            DataTable DT = new DataTable();
            bool ErrFlag = false;
            bool RRights_Check = false;
         

            RRights_Check = CommonClass_Function.DeleteRights_Check(SessionCcode, SessionLcode, SessionUserID, "7", "3", "Supervisor OT Entry");

            if (RRights_Check == false)
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Delete...');", true);
            }

            query = "select * from Supervisor_OT_Entry where CCode ='" + SessionCcode + "' And LCode = '" + SessionLcode + "' And id = '" + e.CommandName.ToString() + "' ";
            DT = objdata.RptEmployeeMultipleDetails(query);

            if (DT.Rows.Count > 0)
            {
                query = "delete from Supervisor_OT_Entry where CCode ='" + SessionCcode + "' And LCode = '" + SessionLcode + "' And id = '" + e.CommandName.ToString() + "' ";
                objdata.RptEmployeeMultipleDetails(query);

                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Supervisor OT Entry Deleted Successfully...!');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('No Data Found..!');", true);
            }
            Load_Data();
        }
        catch(Exception ex)
        {

        }
    }



    protected void ddlempno_SelectedIndexChanged(object sender, EventArgs e)
    {
        query = " select FirstName from Employee_Mst where EmpNo = '" + ddlempno.SelectedItem.Text + "' And CompCode = '" + SessionCcode + "' and LocCode = '" + SessionLcode + "' ";
        DataTable DT = objdata.RptEmployeeMultipleDetails(query);

        if (DT.Rows.Count > 0)
        {
            txtempname.Text = DT.Rows[0]["FirstName"].ToString();
        }
    }

    protected void btnExcelDownLoad_Click(object sender, EventArgs e)
    {
        query = "select TokenNo,EmpName,TranDate,OTHrs,ShiftName from Supervisor_OT_Entry where CCode = 'PRECOT' and LCode = 'PRECOT - CO'  ";
        DataTable DT = objdata.RptEmployeeMultipleDetails(query);

        if (DT.Rows.Count != 0)
        {
            string attachment = "attachment;filename=SUPERVISOR OT ENTRY.xls";
            Response.ClearContent();
            Response.AddHeader("content-disposition", attachment);
            Response.ContentType = "application/ms-excel";

            GvExcel.DataSource = DT;
            GvExcel.DataBind();

            GvExcel.HeaderStyle.Font.Bold = true;

            System.IO.StringWriter stw = new System.IO.StringWriter();
            HtmlTextWriter htextw = new HtmlTextWriter(stw);
            GvExcel.RenderControl(htextw);



            Response.Write("<table>");

            Response.Write("<tr Font-Bold='true' font-Size='30' align='center'>");
            Response.Write("<td colspan='12'>");
            Response.Write("<a style=\"font-weight:bold\">PREMIER LIMITED " + SessionLcode + "</a>");
            Response.Write("</td>");
            Response.Write("</tr>");

            Response.Write("<tr Font-Bold='true' align='center'>");
            Response.Write("<td colspan='12'>");
            Response.Write("<a style=\"font-weight:bold\">  FROM : " + txtfromdate.Text + " TO : " + txttodate.Text + "</a>");
            Response.Write(" ");

            Response.Write("</td>");
            Response.Write("</tr>");

            Response.Write("</table>");

            Response.Write(stw.ToString());

            Response.Write("</table>");

            Response.End();
            Response.Clear();
        }
            
    }
}