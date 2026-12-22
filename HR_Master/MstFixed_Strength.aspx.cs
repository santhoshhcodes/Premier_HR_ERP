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

public partial class HR_Master_MstFixed_Strength : System.Web.UI.Page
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
            Page.Title = "HR Module :: Holiday Master";
            HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Menu_Head_HR_Master"));
            li.Attributes.Add("class", "droplink active open");
            Load_Data_Dept();
            Initial_Data_Referesh();
            Load_Data_Worker_Strength();
        }        
        Load_OLD_Data();
    }

    private void Initial_Data_Referesh()
    {
        DataTable Dt = new DataTable();
        Dt.Columns.Add(new DataColumn("DeptName", typeof(string)));
        Dt.Columns.Add(new DataColumn("Worker_Dept_Strength", typeof(string)));
        Dt.Columns.Add(new DataColumn("Dept_ID", typeof(string)));        

        Repeater1.DataSource = Dt;
        Repeater1.DataBind();

        ViewState["ItemTable"] = Repeater1.DataSource;
    }

    private void Load_OLD_Data()
    {
        DataTable dt = new DataTable();
        dt = (DataTable)ViewState["ItemTable"];
        Repeater1.DataSource = dt;
        Repeater1.DataBind();
    }

    private void Load_Data_Dept()
    {
        DataTable DT = new DataTable();
        string SSQL = "";

        SSQL = " Select DeptCode,DeptName from Department_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        DT = objdata.RptEmployeeMultipleDetails(SSQL);
        txtDeptName.DataSource = DT;
        txtDeptName.DataValueField = "DeptCode";
        txtDeptName.DataTextField = "DeptName";
        txtDeptName.DataBind();
        txtDeptName.Items.Insert(0, new ListItem("-Select-", "-Select-", true));
    }


    protected void btnSave_Click(object sender, EventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;

        if (txtDeptName.SelectedIndex==0)
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Select the Department Name...');", true);
        }
        if (txtDept_Strength.Text.ToString() == "" || txtDept_Strength.Text.ToString()=="0" 
            || txtDept_Strength.Text.ToString()=="0.0" || txtDept_Strength.Text.ToString()=="0.00" 
            || txtDept_Strength.Text.ToString()=="0.")
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Enter the Department Strength...');", true);
        }
        
        if (!EErrFlag)
        {
            try
            {
                string SaveMode = "Insert";
                string query = "";
                DataTable DT = new DataTable();
                bool ErrFlag = false;

                query = "Select * from Unit_Worker_Fixed_Strength where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
                query = query + " And Dept_ID='" + txtDeptName.SelectedValue + "'";
                DT = objdata.RptEmployeeMultipleDetails(query);
                if (DT.Rows.Count !=0)
                {
                    query= "Update Unit_Worker_Fixed_Strength set Worker_Dept_Strength='" + txtDept_Strength.Text + "' where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
                    query = query + " And Dept_ID='" + txtDeptName.SelectedValue + "'";
                    objdata.RptEmployeeMultipleDetails(query);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Worker Department Strength Updated...');", true);
                }
                else
                {
                    query = "Insert Into Unit_Worker_Fixed_Strength(Ccode,Lcode,Dept_ID,DeptName,Worker_Dept_Strength) Values('" + SessionCcode + "','" + SessionLcode + "',";
                    query = query + " '" + txtDeptName.SelectedValue + "','" + txtDeptName.SelectedItem.Text + "','" + txtDept_Strength.Text + "')";
                    objdata.RptEmployeeMultipleDetails(query);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Worker Department Strength Inserted...');", true);
                }
                txtDeptName.SelectedIndex = 0;
                txtDept_Strength.Text = "";                
            }
            catch (Exception ex)
            {

            }
        }
        Load_Data_Worker_Strength();
    }
   

    protected void GridDeleteEnquiryClick(object sender, CommandEventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;

        
        if (!EErrFlag)
        {
            try
            {
                string query = "";
                DataTable DT = new DataTable();
                query = "Select * from Unit_Worker_Fixed_Strength where Dept_ID='" + e.CommandName.ToString() + "'";
                DT = objdata.RptEmployeeMultipleDetails(query);

                if (DT.Rows.Count != 0)
                {                    
                    query = "Delete from Unit_Worker_Fixed_Strength where Dept_ID='" + e.CommandName.ToString() + "'";
                    objdata.RptEmployeeMultipleDetails(query);

                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Worker Department Strength Details Deleted Successfully');", true);

                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Worker Department Strength Details Not Found');", true);
                }
                Load_Data_Worker_Strength();
            }
            catch (Exception ex)
            {

            }
        }
    }

    protected void GridEditEnquiryClick(object sender, CommandEventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;

        
        if (!EErrFlag)
        {
            try
            {
                string query = "";
                DataTable DT = new DataTable();
                query = "Select * from Unit_Worker_Fixed_Strength where Dept_ID='" + e.CommandName.ToString() + "'";
                DT = objdata.RptEmployeeMultipleDetails(query);

                if (DT.Rows.Count != 0)
                {
                    txtDeptName.SelectedValue = DT.Rows[0]["Dept_ID"].ToString();
                    txtDept_Strength.Text = DT.Rows[0]["Worker_Dept_Strength"].ToString();
                }
                else
                {
                    
                    txtDeptName.SelectedIndex = 0;
                    txtDept_Strength.Text = "";
                }
            }
            catch (Exception ex)
            {

            }
        }
    }

    private void Load_Data_Worker_Strength()
    {
        try
        {
            string query = "";
            DataTable DT = new DataTable();

            query = "Select * from Unit_Staff_Fixed_Strength where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
            DT = objdata.RptEmployeeMultipleDetails(query);
            txtStaff_Strength.Text = "";
            if (DT.Rows.Count !=0)
            {
                txtStaff_Strength.Text = DT.Rows[0]["Staff_Strength"].ToString();
            }

            query = "Select * from Unit_Worker_Fixed_Strength where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
            DT = objdata.RptEmployeeMultipleDetails(query);
            Repeater1.DataSource = DT;
            Repeater1.DataBind();

            ViewState["ItemTable"] = Repeater1.DataSource;
            
        }
        catch (Exception ex)
        {

        }
    }

    protected void BtnStaff_Save_Click(object sender, EventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;
        
        if (txtStaff_Strength.Text.ToString() == "" || txtStaff_Strength.Text.ToString() == "0"
            || txtStaff_Strength.Text.ToString() == "0.0" || txtStaff_Strength.Text.ToString() == "0.00"
            || txtStaff_Strength.Text.ToString() == "0.")
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Enter the Staff Strength...');", true);
        }

        if (!EErrFlag)
        {
            string SaveMode = "Insert";
            string query = "";
            DataTable DT = new DataTable();
            bool ErrFlag = false;

            query = "Select * from Unit_Staff_Fixed_Strength where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";            
            DT = objdata.RptEmployeeMultipleDetails(query);
            if (DT.Rows.Count != 0)
            {
                query = "Update Unit_Staff_Fixed_Strength set Staff_Strength='" + txtStaff_Strength.Text + "' where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";                
                objdata.RptEmployeeMultipleDetails(query);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Staff Strength Updated...');", true);
            }
            else
            {
                query = "Insert Into Unit_Staff_Fixed_Strength(Ccode,Lcode,Staff_Strength) Values('" + SessionCcode + "','" + SessionLcode + "',";
                query = query + " '" + txtStaff_Strength.Text + "')";
                objdata.RptEmployeeMultipleDetails(query);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Staff Strength Inserted...');", true);
            }
        }
    }
}