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


public partial class Default2 : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();

    string SessionCcode;
    string SessionLcode;
    string SessionUserID;
    string SessionUserName;
    string SessionRights;
    bool ErrFlag = true;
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
            Page.Title = "HR Module :: Emplpoyee Asset";
            //HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Link_Admin_Master"));
            //li.Attributes.Add("class", "droplink active open");

            Load_data_EmpNo();
            Load_Data();
        }
        
    }

    private void Load_data_EmpNo()
    {
        string query = "";
        DataTable DT = new DataTable();
        ddlempno.Items.Clear();
        query = "Select CONVERT(varchar(10), EmpNo) as EmpNo from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        DT = objdata.RptEmployeeMultipleDetails(query);
        ddlempno.DataSource = DT;
        DataRow dr = DT.NewRow();
        dr["EmpNo"] = "-Select-";
        dr["EmpNo"] = "-Select-";
        DT.Rows.InsertAt(dr, 0);
        ddlempno.DataTextField = "EmpNo";
        ddlempno.DataValueField = "EmpNo";
        ddlempno.DataBind();
    }

    protected void GridEditEnquiryClick(object sender, CommandEventArgs e)
    {
        txtassets.Enabled = false;
        ddlempno.Enabled = false;
        string query = "";
        DataTable DT = new DataTable();
        query = "Select * from Employee_Asset where EmpNo='" + e.CommandName.ToString() + "'";
        query = query + " And CompCode='" + SessionCcode + "'";
        query = query + " And LocCode='" + SessionLcode + "'";
        query = query + " And Trans_ID='"+ e.CommandArgument.ToString() +"'";
        DT = objdata.RptEmployeeMultipleDetails(query);

        if (DT.Rows.Count != 0)
        {
            ddlempno.SelectedValue = DT.Rows[0]["EmpNo"].ToString();
            txtassets.Text = DT.Rows[0]["Assets"].ToString();
            txtissue_date.Text = DT.Rows[0]["Issue_Date"].ToString();
            txtreturn_date.Text = DT.Rows[0]["Return_Date"].ToString();

            btnSave.Text = "Update";
        }
        else
        {
            ddlempno.SelectedValue = "-Select-";
            txtassets.Text = "";
            txtissue_date.Text = "";
            txtreturn_date.Text = "";
            btnSave.Text = "Save";
        }
    }
    private void Load_Data()
    {
        string query = "";
        DataTable dt = new DataTable();
        query = "Select * from Employee_Asset where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
        dt = objdata.RptEmployeeMultipleDetails(query);

        Repeater1.DataSource = dt;
        Repeater1.DataBind();

    }

    private void Clear_All_Fileds()
    {
        ddlempno.SelectedValue = "-Select-";
        txtassets.Text = "";
        txtissue_date.Text = "";
        txtreturn_date.Text = "";

    }


    protected void btnClear_Click(object sender, EventArgs e)
    {
        Clear_All_Fileds();
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        string SaveMode = "Insert";
        string query = "";
        DataTable Dt = new DataTable();
        bool ErrFlag = false;

        if (ddlempno.SelectedValue == "-Select-")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the Employee_No...');", true);
        }

        if (txtassets.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the Assets...');", true);
        }

        if (txtissue_date.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the Issue_Date...');", true);
        }


        if (!ErrFlag)
        {

            //query = "Select * from Employee_Asset where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'  And  EmpNo='" + ddlempno.SelectedValue + "'";
            //objdata.RptEmployeeMultipleDetails(query);
            //if (Dt.Rows.Count != 0)
            //{
            //    SaveMode = "Update";
            //    query = "Delete from Employee_Asset where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'  And EmpNo='" + ddlempno.SelectedValue + "' ";
            //    objdata.RptEmployeeMultipleDetails(query);
            //}

            if(btnSave.Text=="Update")
            {
                query= "Update Employee_Asset set Issue_Date='"+ txtissue_date.Text +"',Return_Date='"+ txtreturn_date.Text +"' where EmpNo='"+ ddlempno.SelectedValue +"' and Assets='"+ txtassets.Text +"'";
                objdata.RptEmployeeMultipleDetails(query);

            }
            if (btnSave.Text == "Save")
            {
                query = "Insert into Employee_Asset (CompCode,LocCode,EmpNo,Assets,Issue_Date,Return_Date) ";
                query = query + " Values ('" + SessionCcode + "','" + SessionLcode + "','" + ddlempno.SelectedValue + "',";
                query = query + " '" + txtassets.Text + "','" + txtissue_date.Text + "', '" + txtreturn_date.Text + "')";
                objdata.RptEmployeeMultipleDetails(query);
            }
            

            if (SaveMode == "Insert")
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Employee Details Saved Successfully');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Employee Details Updated Successfully');", true);
            }

            Clear_All_Fileds();

        }
        Load_Data();
    }
}






           



        


  