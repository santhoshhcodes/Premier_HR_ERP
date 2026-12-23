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

public partial class Default2 : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();

    string SessionCcode;
    string SessionLcode;
    string SessionUserID;
    string SessionUserName;
    string SessionRights;
    string SSQL = "";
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
            Page.Title = "HR Module :: Exit Formalities";
            //HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Link_Admin_Master"));
            //li.Attributes.Add("class", "droplink active open");

            Initial_Data_Referesh();
            Load_Data();
            Load_data_EmpNo();
        }
    }

    private void Load_Data()
    {
        string query = "";
        DataTable Dt = new DataTable();
        query = "Select * from Exit_Formalities  where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        Dt = objdata.RptEmployeeMultipleDetails(query);

        Repeater1.DataSource = Dt;
        Repeater1.DataBind();
        ViewState["EmpNo"] = Repeater1.DataSource;
    }


    private void Initial_Data_Referesh()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add(new DataColumn("EmpNo", typeof(string)));
        dt.Columns.Add(new DataColumn("EmpName", typeof(string)));
        dt.Columns.Add(new DataColumn("Designation", typeof(string)));
        dt.Columns.Add(new DataColumn("DOJ", typeof(string)));
        dt.Columns.Add(new DataColumn("Resignation_Date", typeof(string)));
        dt.Columns.Add(new DataColumn("Relieving_Date", typeof(string)));

        Repeater1.DataSource = dt;
        Repeater1.DataBind();

        ViewState["EmpNo"] = Repeater1.DataSource;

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

    protected void ddlempno_SelectedIndexChanged(object sender, EventArgs e)
    {
        string query = "";
        DataTable DT = new DataTable();

        query = "Select * from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        query = query + " And EmpNo='" + ddlempno.SelectedValue + "'";
        DT = objdata.RptEmployeeMultipleDetails(query);

        if (DT.Rows.Count != 0)
        {
            txtempname.Text = DT.Rows[0]["FirstName"].ToString();
            txtdesignation.Text = DT.Rows[0]["Designation"].ToString();
            txtdoj.Text = Convert.ToDateTime(DT.Rows[0]["DOJ"]).ToString("dd/MM/yyyy");
        }
        else
        {
            ddlempno.SelectedValue = "";
            txtdesignation.Text = "";
            txtdoj.Text = "";

        }
    }


    private void Load_OLD_Data()
    {
        DataTable dt = new DataTable();
        dt = (DataTable)ViewState["EmpNo"];
        Repeater1.DataSource = dt;
        Repeater1.DataBind();
    }

    protected void btnadd_Click(object sender, EventArgs e)
    {
        DataTable DT = new DataTable();
        bool ErrFlag = false;
        DataRow dr = null;
        DT = (DataTable)ViewState["EmpNo"];

        if (txtresignationdate.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Enter Resignation Date');", true);
        }
        if (!ErrFlag)
        {
            dr = DT.NewRow();

            dr["EmpNo"] = ddlempno.SelectedValue;
            dr["EmpName"] = txtempname.Text;
            dr["Designation"] = txtdesignation.Text;
            dr["DOJ"] = txtdoj.Text;
            dr["Resignation_Date"] = txtresignationdate.Text;
            dr["Relieving_Date"] = txtrelievingdate.Text;


            DT.Rows.Add(dr);
            ViewState["EmpNo"] = DT;
            Repeater1.DataSource = DT;
            Repeater1.DataBind();


            ddlempno.SelectedIndex = 0;
            txtempname.Text = "";
            txtdoj.Text = "";
            txtresignationdate.Text = "";
            txtrelievingdate.Text = "";

            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert(' Details Added Successfully');", true);
        }

    }



    private void Clear_All_Fileds()
    {
        ddlempno.SelectedValue = "-Select-";
        txtempname.Text = "";
        txtdoj.Text = "";
        txtdesignation.Text = "";
        txtresignationdate.Text = "";
        txtrelievingdate.Text = "";

    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        Clear_All_Fileds();
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            string SSQL = "";
            DataTable DT = new DataTable();

            if (btnSave.Text == "Save")
            {

                SSQL = "Delete from Exit_Formalities where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                objdata.RptEmployeeMultipleDetails(SSQL);

                DT = (DataTable)ViewState["EmpNo"]; 
                for (int i = 0; i < DT.Rows.Count; i++)
                {
                    SSQL = " Insert Into Exit_Formalities(CompCode,LocCode,EmpNo,EmpName,Designation,DOJ,Resignation_Date,Relieving_Date)";
                    SSQL = SSQL + " Values('" + SessionCcode + "', '" + SessionLcode + "', '" + DT.Rows[i]["EmpNo"].ToString() + "','" + DT.Rows[i]["EmpName"].ToString() + "','" + DT.Rows[i]["Designation"].ToString() + "','" + DT.Rows[i]["DOJ"].ToString() + "', '" + Convert.ToDateTime(DT.Rows[i]["Resignation_Date"]).ToString("dd/MM/yyyy") + "','" + Convert.ToDateTime(DT.Rows[i]["Relieving_Date"]).ToString("dd/MM/yyyy") + "')";

                    objdata.RptEmployeeMultipleDetails(SSQL);

                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert(' Saved Successfully');", true);

                }
                Clear_All_Fileds();
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void btnPrint1Enquiry_Grid_OnCommand(object sender,CommandEventArgs e)
    {
        string TokenNo = e.CommandName.ToString();

        ResponseHelper.Redirect("HR_RptEmployee_Nodues.aspx?TokenNo=" + TokenNo , "_blank", "");
    }
}
