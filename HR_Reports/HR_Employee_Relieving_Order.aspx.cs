using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Altius.BusinessAccessLayer.BALDataAccess;

public partial class HR_Employee_Profile_HR_Employee_Relieving_Order : System.Web.UI.Page
{
    public static BALDataAccess objdata = new BALDataAccess();

    public static String CurrentYear1;
    public static int CurrentYear;

    public static string SessionCcode;
    public static string SessionLcode;
    public static string SessionUserID;
    public static string SessionUserName;
    public static string SessionRights;

    string SSQL = "";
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
            Page.Title = "HR Module :: Employee Relieving Order";
            Load_EmpNo();

        }
        Load_Data();
        txtRefID.Text = "CMW/HR/REL/" + "/" + DateTime.Now.Year + "/";
    }
    private void Load_Data()
    {
        SSQL = "";
        SSQL = "Select * from Employee_Relieved_Details where CCode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
        Repeater1.DataSource = objdata.RptEmployeeMultipleDetails(SSQL);
        Repeater1.DataBind();
    }
    private void Load_EmpNo()
    {
        SSQL = "";
        SSQL = "Select * from Employee_mst where CompCode='" + SessionCcode + "' and  LocCode='" + SessionLcode + "'";
        DataTable dt_ = new DataTable();
        dt_ = objdata.RptEmployeeMultipleDetails(SSQL);
        ddlMachineID.DataSource = dt_;
        ddlMachineID.DataTextField = "MachineID";
        ddlMachineID.DataValueField = "MachineID";
        ddlMachineID.DataBind();
        ddlMachineID.Items.Insert(0, new ListItem("-Select-", "-Select-", true));

        ddlTokenNo.DataSource = dt_;
        ddlTokenNo.DataTextField = "ExistingCode";
        ddlTokenNo.DataValueField = "ExistingCode";
        ddlTokenNo.DataBind();
        ddlTokenNo.Items.Insert(0, new ListItem("-Select-", "-Select-", true));
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        bool ErrFlag = false;
        if (ddlMachineID.SelectedValue == "-Select-")
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('Please Select the MachineID to Confirm');", true);
            ErrFlag = true;
            return;
        }
        if (ddlTokenNo.SelectedValue == "-Select-")
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('Please Select the Token No to Confirm');", true);
            ErrFlag = true;
            return;
        }
        if (txtRefID.Text == "")
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('Please Enter the Reference Number');", true);
            ErrFlag = true;
            return;
        }
        if (txtDate.Text == "")
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('Please Enter the Date');", true);
            ErrFlag = true;
            return;
        }
        //if (txtRelievingOn.Text == "")
        //{
        //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('Please Select the Probation Date From and To Properly');", true);
        //    ErrFlag = true;
        //    return;
        //}
        //if (txtRelievedby.Text == "")
        //{
        //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('Please Enter the Confirm by Name');", true);
        //    ErrFlag = true;
        //    return;
        //}
        //if (txtReliverDesignation.Text == "")
        //{
        //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('Please Enter the Confirm by Designation');", true);
        //    ErrFlag = true;
        //    return;
        //}
        //if (txtWorkFrom.Text == "")
        //{
        //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('Please Enter the Date of Work from');", true);
        //    ErrFlag = true;
        //    return;
        //}
        if (!ErrFlag)
        {
            SSQL = "";
            SSQL = "Delete from Employee_Relieved_Details where Ccode='" + SessionCcode + "' and lCode='" + SessionLcode + "' and machineID='" + ddlMachineID.SelectedValue + "'";
            objdata.RptEmployeeMultipleDetails(SSQL);

            SSQL = "update Employee_Mst set DOR='',IsActive='Yes' where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and EmpNo='" + ddlMachineID.SelectedValue + "'";
            objdata.RptEmployeeMultipleDetails(SSQL);

            SSQL = "";
            SSQL = "Insert into Employee_Relieved_Details(Ccode,Lcode,RfID,Date,MachineID,ExistingCode,Name,DeptName,Designation,Relieved_On,Relieved_On_Str,Relieved_By,Relieved_By_Designation,Work_From,Work_From_Str,Created_On)";
            SSQL = SSQL + " Values('" + SessionCcode + "','" + SessionLcode + "','" + txtRefID.Text + "','" + txtDate.Text + "','" + ddlMachineID.SelectedValue + "','" + ddlTokenNo.SelectedValue + "','" + txtName.Text + "','" + txtDeptName.Text + "','" + txtDesignation.Text + "'";
            SSQL = SSQL + ",Convert(date,'" + txtRelievingOn.Text + "',103),'" + txtresign.Text + "','" + txtRelievedby.Text + "'";
            SSQL = SSQL + ",'" + txtReliverDesignation.Text + "',Convert(date,'" + txtWorkFrom.Text + "',103),'" + txtWorkFrom.Text + "','" + DateTime.Now.ToString("dd/MM/yyyy") + "')";
            objdata.RptEmployeeMultipleDetails(SSQL);

            SSQL = "update Employee_Mst set DOR='"+ txtRelievingOn.Text + "',IsActive='No' where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and EmpNo='" + ddlMachineID.SelectedValue + "'";
            objdata.RptEmployeeMultipleDetails(SSQL);

            if (btnSave.Text == "Save")
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('Data Saved Successfully!!!');", true);

            }
            if (btnSave.Text == "Update")
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('Data Updated Successfully!!!');", true);
            }
            btnClear_Click(sender, e);
            Load_Data();
        }
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        ddlMachineID.ClearSelection();
        ddlTokenNo.ClearSelection();
        txtName.Text = "";
        txtDeptName.Text = "";
        txtRefID.Text = "";
        txtDate.Text = "";
        txtDesignation.Text = "";
        txtRelievingOn.Text = "";
        txtRelievedby.Text = "";
        txtReliverDesignation.Text = "";
        txtWorkFrom.Text = "";
        btnSave.Text = "Save";
    }

    protected void btnDeleteEnquiry_Grid_Command(object sender, CommandEventArgs e)
    {
        SSQL = "";
        SSQL = "Delete from Employee_Relieved_Details where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and Auto_ID='" + e.CommandName.ToString() + "'";
        objdata.RptEmployeeMultipleDetails(SSQL);
        Load_Data();
    }
    protected void ddlTokenNo_SelectedIndexChanged(object sender, EventArgs e)
    {
        Load_EmpData("TokenNo");
    }

    protected void ddlMachineID_SelectedIndexChanged(object sender, EventArgs e)
    {
        Load_EmpData("MachineID");
    }
    private void Load_EmpData(string Base)
    {
        SSQL = "";
        SSQL = "Select * from Employee_mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
        if (Base == "MachineID")
        {
            SSQL = SSQL + " and MachineID='" + ddlMachineID.SelectedValue + "'";
            ddlTokenNo.SelectedValue = ddlMachineID.SelectedItem.Text;
        }
        if (Base == "TokenNo")
        {
            SSQL = SSQL + " and ExistingCode='" + ddlTokenNo.SelectedValue + "'";
            ddlMachineID.SelectedValue = ddlTokenNo.SelectedItem.Text;
        }

        DataTable dt = new DataTable();
        dt = objdata.RptEmployeeMultipleDetails(SSQL);
        if (dt.Rows.Count > 0)
        {
            txtName.Text = dt.Rows[0]["FirstName"].ToString();
            txtDeptName.Text = dt.Rows[0]["DeptName"].ToString();
            txtDesignation.Text = dt.Rows[0]["Designation"].ToString();
        }
    }
    protected void btnEditEnquiry_Grid_Command(object sender, CommandEventArgs e)
    {
        SSQL = "";
        SSQL = "Select * from Employee_Relieved_Details where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and Auto_ID='" + e.CommandName.ToString() + "'";
        DataTable dt = new DataTable();
        dt = objdata.RptEmployeeMultipleDetails(SSQL);
        if (dt.Rows.Count > 0)
        {
            ddlMachineID.SelectedValue = dt.Rows[0]["MachineID"].ToString();
            ddlTokenNo.SelectedValue = dt.Rows[0]["ExistingCode"].ToString();
            txtName.Text = dt.Rows[0]["Name"].ToString();
            txtDeptName.Text = dt.Rows[0]["DeptName"].ToString();
            txtRefID.Text = dt.Rows[0]["RfID"].ToString();
            txtDate.Text = dt.Rows[0]["date"].ToString();
            txtDesignation.Text = dt.Rows[0]["Designation"].ToString();
            txtRelievingOn.Text = dt.Rows[0]["Relieved_On_Str"].ToString();
            txtWorkFrom.Text = dt.Rows[0]["Work_From_Str"].ToString();
            txtRelievedby.Text = dt.Rows[0]["Relieved_By"].ToString();
            txtReliverDesignation.Text = dt.Rows[0]["Relieved_By_Designation"].ToString();
            btnSave.Text = "Update";
        }
        Load_Data();
    }

    protected void btnprint_Command(object sender, CommandEventArgs e)
    {
        string EmpNo = e.CommandName.ToString();
        string status = "";
        string Division = "";

        ResponseHelper.Redirect("HR_RptEmployee_Relieving_Order.aspx?Status=" + status + " &TokenNo=" + EmpNo + "&Division=" + Division, "_blank", "");
    }
    protected void btnPrint1Enquiry_Grid_OnCommand(object sender, CommandEventArgs e)
    {
        string TokenNo = e.CommandName.ToString();

        ResponseHelper.Redirect("HR_RptEmployee_Nodues.aspx?TokenNo=" + TokenNo, "_blank", "");
    }
}