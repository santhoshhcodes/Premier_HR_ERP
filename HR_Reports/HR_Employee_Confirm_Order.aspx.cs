using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Altius.BusinessAccessLayer.BALDataAccess;
public partial class HR_Employee_Profile_HR_Employee_Confirm_Order : System.Web.UI.Page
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
            Page.Title = "HR Module :: Employee Confirm Order";
            Load_EmpNo();
            Fin_Year_Add();

        }
        Load_Data();
    }

    public void Fin_Year_Add()
    {
        int CurrentYear;


        CurrentYear = System.DateTime.Now.Year;

        ddlYear.Items.Clear();
        ddlYear.Items.Add("-Select-");
        for (int i = 0; i < 11; i++)
        {
            ddlYear.Items.Add(Convert.ToString(CurrentYear));
            CurrentYear = CurrentYear - 1;
        }

    }
    private void Load_Data()
    {

        bool ErrFlag = false;

        string Query_Val = "";
        decimal Month_Total_days = 0;
        string Month_Last = "";
        string Year_Last = "0";
        string Temp_Years = "";
        string[] Years;
        string FromDate = "";
        string ToDate = "";

        if (RbListview.SelectedValue == "0")
        {
            Panel1.Visible = true;
            Panel2.Visible = false;

            SSQL = "";
            SSQL = "Select * from Employee_Confirm_Details where CCode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
            Repeater1.DataSource = objdata.RptEmployeeMultipleDetails(SSQL);
            Repeater1.DataBind();
        }
        else
        {
            if (ddlYear.SelectedValue == "-Select-")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select From Year');", true);
                ErrFlag = true;
            }

            if (ddlMonth.SelectedItem.Text == "-Select-")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select Month');", true);
                ErrFlag = true;
            }
            //Month to Dates
            if (ddlMonth.SelectedValue != "-Select-")
            {
                if (ddlYear.SelectedValue != "-Select-")
                {
                    Temp_Years = ddlYear.SelectedValue;
                    // Years = Temp_Years.Split('-');
                    if ((ddlMonth.SelectedValue == "January") || (ddlMonth.SelectedValue == "March") || (ddlMonth.SelectedValue == "May") || (ddlMonth.SelectedValue == "July") || (ddlMonth.SelectedValue == "August") || (ddlMonth.SelectedValue == "October") || (ddlMonth.SelectedValue == "December"))
                    {
                        Month_Total_days = 31;
                    }
                    else if ((ddlMonth.SelectedValue == "April") || (ddlMonth.SelectedValue == "June") || (ddlMonth.SelectedValue == "September") || (ddlMonth.SelectedValue == "November"))
                    {
                        Month_Total_days = 30;
                    }

                    else if (ddlMonth.SelectedValue == "February")
                    {
                        int yrs = (Convert.ToInt32(Temp_Years) + 1);
                        if ((yrs % 4) == 0)
                        {
                            Month_Total_days = 29;
                        }
                        else
                        {
                            Month_Total_days = 28;
                        }
                    }
                    switch (ddlMonth.SelectedValue)
                    {
                        case "January":
                            Month_Last = "01";
                            break;
                        case "February":
                            Month_Last = "02";
                            break;
                        case "March":
                            Month_Last = "03";
                            break;
                        case "April":
                            Month_Last = "04";
                            break;
                        case "May":
                            Month_Last = "05";
                            break;
                        case "June":
                            Month_Last = "06";
                            break;
                        case "July":
                            Month_Last = "07";
                            break;
                        case "August":
                            Month_Last = "08";
                            break;
                        case "September":
                            Month_Last = "09";
                            break;
                        case "October":
                            Month_Last = "10";
                            break;
                        case "November":
                            Month_Last = "11";
                            break;
                        case "December":
                            Month_Last = "12";
                            break;
                        default:
                            break;
                    }

                    if ((ddlMonth.SelectedValue == "January") || (ddlMonth.SelectedValue == "February") || (ddlMonth.SelectedValue == "March"))
                    {
                        Year_Last = Temp_Years;
                    }
                    else
                    {
                        Year_Last = Temp_Years;
                    }
                    FromDate = "01" + "/" + Month_Last + "/" + Year_Last;
                    ToDate = Month_Total_days + "/" + Month_Last + "/" + Year_Last;

                    FromDate.ToString();
                    ToDate.ToString();

                }
                else
                {
                    FromDate = "";
                    ToDate = "";
                }

            }

            Panel1.Visible = false;
            Panel2.Visible = true;

            SSQL = "Select MachineID,FirstName,DeptName,Designation,FORMAT(convert(date,DOJ,103),'dd/MM/yyyy') [Date of Joining] from Employee_Mst";
            SSQL = SSQL + " where IsActive='Yes' and WorkingType='1' and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
            SSQL = SSQL + " and convert(date, DOJ,103) >= DATEADD(DD, -180, CONVERT(date, '"+ FromDate +"', 103))";
            SSQL = SSQL + " and convert(date,DOJ,103) <= DATEADD(DD, -180, CONVERT(date, '"+ ToDate +"', 103))";
            SSQL = SSQL + " Order by cast(MachineID as int) ASC";
            DataTable DT = objdata.RptEmployeeMultipleDetails(SSQL);
            Repeater2.DataSource = DT;
            Repeater2.DataBind();
        }
    }

    protected void RbListview_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        Load_Data();
    }
    protected void ddlmonth_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        Load_Data();
    }
    protected void ddlYear_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        Load_Data();
    }
    protected void btnEditEnquiry_Grid_NonConfirm(object sender, CommandEventArgs e)
    {
        SSQL = "Select MachineID,EmpNo,FirstName,DeptName,Designation from Employee_Mst";
        SSQL = SSQL + " where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and MachineID='" + e.CommandName.ToString() + "'";
        DataTable DT = objdata.RptEmployeeMultipleDetails(SSQL);
        if (DT.Rows.Count > 0)
        {
            ddlMachineID.SelectedValue = DT.Rows[0]["MachineID"].ToString();
            ddlTokenNo.SelectedValue = DT.Rows[0]["EmpNo"].ToString();
            txtName.Text = DT.Rows[0]["FirstName"].ToString();
            txtDeptName.Text = DT.Rows[0]["DeptName"].ToString();
            txtDesignation.Text = DT.Rows[0]["Designation"].ToString();
        }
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
        //if (txtProbationFrom.Text == "" || txtProbationTo.Text == "")
        //{
        //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('Please Select the Probation Date From and To Properly');", true);
        //    ErrFlag = true;
        //    return;
        //}
        //if (txtConfirmName.Text == "")
        //{
        //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('Please Enter the Confirm by Name');", true);
        //    ErrFlag = true;
        //    return;
        //}if (txtConfirmedFrom.Text == "")
        //{
        //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('Please Enter the Confirm Date');", true);
        //    ErrFlag = true;
        //    return;
        //}
        //if (txtConfirmDesignation.Text == "")
        //{
        //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('Please Enter the Confirm by Designation');", true);
        //    ErrFlag = true;
        //    return;
        //}
        if (!ErrFlag)
        {
            SSQL = "";
            SSQL = "Delete from Employee_Confirm_Details where Ccode='" + SessionCcode + "' and lCode='" + SessionLcode + "' and machineID='" + ddlMachineID.SelectedValue + "'";
            objdata.RptEmployeeMultipleDetails(SSQL);

            SSQL = "";
            SSQL = "Insert into Employee_Confirm_Details(Ccode,Lcode,RfID,Date,MachineID,ExistingCode,Name,DeptName,Designation,Probation_Period_From,Probation_Period_From_Str,Probation_Period_To,Probation_Period_To_Str,ConfirmFrom,ConfirmFrom_Str,Confirmed_By,Confirm_By_Designation,Created_On)";
            SSQL = SSQL + " Values('" + SessionCcode + "','" + SessionLcode + "','" + txtRefID.Text + "','" + txtDate.Text + "','" + ddlMachineID.SelectedValue + "','" + ddlTokenNo.SelectedValue + "','" + txtName.Text + "','" + txtDeptName.Text + "','" + txtDesignation.Text + "'";
            SSQL = SSQL + ", Convert(date,'" + txtProbationFrom.Text + "',103),'" + txtProbationFrom.Text + "',Convert(date,'" + txtProbationTo.Text + "',103),'" + txtProbationTo.Text + "',Convert(date,'" + txtConfirmedFrom.Text + "',103),'" + txtConfirmedFrom.Text + "','" + txtConfirmName.Text + "'";
            SSQL = SSQL + ",'" + txtConfirmDesignation.Text + "','" + DateTime.Now.ToString("dd/MM/yyyy") + "')";
            objdata.RptEmployeeMultipleDetails(SSQL);

            SSQL = " Update Employee_Mst Set WorkingType='2',Confirmation_Date='" + txtConfirmedFrom.Text + "' where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and MachineID='" + ddlMachineID.SelectedValue + "'";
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
        txtProbationFrom.Text = "";
        txtProbationTo.Text = "";
        txtConfirmedFrom.Text = "";
        txtConfirmName.Text = "";
        txtConfirmDesignation.Text = "";
        btnSave.Text = "Save";
    }

    protected void btnDeleteEnquiry_Grid_Command(object sender, CommandEventArgs e)
    {
        SSQL = "";
        SSQL = "Delete from Employee_Confirm_Details where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and Auto_ID='" + e.CommandName.ToString() + "'";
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
        SSQL = "Select * from Employee_Confirm_Details where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and Auto_ID='" + e.CommandName.ToString() + "'";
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
            txtProbationFrom.Text = dt.Rows[0]["Probation_Period_From_Str"].ToString();
            txtProbationTo.Text = dt.Rows[0]["Probation_Period_To_Str"].ToString();
            txtConfirmedFrom.Text = dt.Rows[0]["ConfirmFrom_Str"].ToString();
            txtConfirmName.Text = dt.Rows[0]["Confirmed_By"].ToString();
            txtConfirmDesignation.Text = dt.Rows[0]["Confirm_By_Designation"].ToString();
            btnSave.Text = "Update";
        }
        Load_Data();
    }

    protected void btnPrint_command(object sender, CommandEventArgs e)
    {
        string con_No = e.CommandName.ToString();
        string status = "";
        string Division = "";


        ResponseHelper.Redirect("HR_RptEmployee_Confirm_Order.aspx?Status=" + status + " &TokenNo=" + con_No + "&Division=" + Division, "_blank", "");
    }
}