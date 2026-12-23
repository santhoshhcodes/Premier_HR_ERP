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
using Payroll;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Security.Cryptography;


public partial class HR_Manual_Entry_ManualAttendance : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();
    String constr = ConfigurationManager.AppSettings["ConnectionString"];
    string SessionCcode;
    string SessionLcode;
    string SessionUserID;
    string SessionUserName;
    string SessionRights;
    string SSQL = "";
    bool isPresent = false;
    string SessionUserType;
    System.Web.UI.WebControls.DataGrid grid =
                             new System.Web.UI.WebControls.DataGrid();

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
        SessionUserType = Session["Isadmin"].ToString();

        if (!IsPostBack)
        {
            Page.Title = "HR Module :: Manual Attendance";
            //HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Link_Admin_Master"));
            //li.Attributes.Add("class", "droplink active open");

            Load_Shift();
            Load_Data_EmpDet();
            //Load_Department();
            //Load_Designation();
            // Load_Data_LogTime();
        }
        txtExistingCode_SelectedIndexChanged(sender, e);
    }

    private void Load_Shift()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        ddlShiftType.Items.Clear();
        query = "Select *from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        ddlShiftType.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["ShiftDesc"] = "-Select-";
        dr["ShiftDesc"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        ddlShiftType.DataTextField = "ShiftDesc";
        ddlShiftType.DataValueField = "ShiftDesc";
        ddlShiftType.DataBind();
    }

    protected void btnsearch_Onclick(object sender, EventArgs e)
    {
        lblLogIN.Text = "";
        lblLogOUT.Text = "";
        string SSQL = "";
        DataTable DT = new DataTable();
        SSQL = "select Multi_IN,Multi_OUT from LogTime_Days where MachineID='" + SessionUserID + "' and CONVERT(date,Attn_Date_Str,103) = CONVERT(date,'" + txtDate.Text + "',103) and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
        DT = objdata.RptEmployeeMultipleDetails(SSQL);
        if (DT.Rows.Count > 0)
        {
            lblLogIN.Visible = true; lblLogOUT.Visible = true;
            lblLogIN.Text = "Log-IN: " + DT.Rows[0]["Multi_IN"].ToString() + "";
            lblLogOUT.Text = "Log-OUT : " + DT.Rows[0]["Multi_OUT"].ToString() + "";
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        bool ErrFlag = false;
        DataTable DT = new DataTable();
        string[] Time_IN_Count_Check;
        string[] Time_OUT_Count_Check;
        string MachineID;
        string In_Machine_IP = "";
        string Out_Machine_IP = "";
        DateTime ShiftDate = new DateTime();

        DataTable DT_Shift = new DataTable();

        DataTable DT_Date = new DataTable();
        //Insert logtime in and logtime out
        //Insert Manual Attn. Record

        if (txtINDate.Text == "" && txtTimeIN.Text == "")
        {
            if (txtOUTDate.Text == "" && txtTimeOUT.Text == "")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Fill the Date & Time...!');", true);
            }
            else if(txtOUTDate.Text == "" || txtTimeOUT.Text == "")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('OUT Date Or Time is Missing...!');", true);
            }
        }
        else if(txtINDate.Text == "" || txtTimeIN.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('IN Date Or Time is Missing ...!');", true);
        }

        //if (txtDate.Text.ToString()=="")
        //{
        //    ErrFlag = true;
        //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the Attendance Date ...!');", true);
        //}

        if (!ErrFlag)
        {
            string AttnDate = txtINDate.Text;

            SSQL = "Delete from Emp_ManAttn_Details where ExistingCode='" + SessionUserID + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
            objdata.RptEmployeeMultipleDetails(SSQL);

            SSQL = "Insert Into Emp_ManAttn_Details(CompCode,LocCode,EmpNo,ExistingCode,Machine_No,EmpName,Department,AttnStatus,";
            SSQL = SSQL + "TimeIn,TimeOut,LogTimeIn,LogTimeOut,Enter_Date,UserName,Shift,Status,AttnDate) Values(";
            SSQL = SSQL + "'" + SessionCcode + "','" + SessionLcode + "','" + SessionUserID + "','" + SessionUserID + "',";
            SSQL = SSQL + "'" + txtMachineID.Value + "','" + txtEmpName.Text + "','"+ txtDepartment.Text +"',";
            SSQL = SSQL + "'" + ddlAttndType.SelectedValue + "','" + txtINDate.Text + "','" + txtOUTDate.Text + "','" + txtTimeIN.Text + "','" + txtTimeOUT.Text + "',";
            SSQL = SSQL + " Convert(Datetime,'" + AttnDate + "',103),'" + SessionUserName + "','" + ddlShiftType.SelectedItem.Text + "','0','" + AttnDate + "')";
            objdata.RptEmployeeMultipleDetails(SSQL);

            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Manual Attendance Saved Successfully...!');", true);
            Clear_All_Field();
        }

        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Clear_All_Field();
        }

        private void Clear_All_Field()
        {
            txtMachineID.Value = "";
            txtEmpName.Text = "";
            txtDepartment.Text = "";
            txtExistingCode.SelectedValue = "-Select-";

            txtOTHrs.Text = "";
            txtTimeIN.Text = ""; txtTimeOUT.Text = ""; txtINDate.Text = "";
            txtOUTDate.Text = "";
            ddlAttndType.SelectedValue = "-Select-";

            btnSave.Text = "Save";
        }

        protected void GridEditEnquiryClick(object sender, CommandEventArgs e)
        {
            string query;
            DataTable DT = new DataTable();

            query = "Select * from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
            query = query + " And EmpNo='" + e.CommandName.ToString() + "'";
            DT = objdata.RptEmployeeMultipleDetails(query);

            if (DT.Rows.Count != 0)
            {
                txtExistingCode.SelectedValue = DT.Rows[0]["ExistingCode"].ToString();
                txtEmpName.Text = DT.Rows[0]["FirstName"].ToString();
                txtDepartment.Text = DT.Rows[0]["DeptName"].ToString();
                txtMachineID.Value = DT.Rows[0]["MachineID"].ToString();
            }
            else
            {
                txtExistingCode.SelectedValue = "-Select-";
                txtEmpName.Text = "";
                txtDepartment.Text = "";
                txtMachineID.Value = "";
            }
        }

        private void Load_Data_EmpDet()
        {

            string TableName;

            TableName = "Employee_Mst";
            //}
            //else
            //{
            //    TableName = "Employee_Mst_New_Emp";
            //}

            string query = "";
            DataTable DT = new DataTable();

            //Repeater1.DataSource = DT;
            //Repeater1.DataBind();

            txtExistingCode.Items.Clear();
            query = "Select ExistingCode from " + TableName + " where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
            query = query + " And IsActive='Yes'";
            DT = objdata.RptEmployeeMultipleDetails(query);
            txtExistingCode.DataSource = DT;
            DataRow dr = DT.NewRow();
            dr["ExistingCode"] = "-Select-";
            dr["ExistingCode"] = "-Select-";
            DT.Rows.InsertAt(dr, 0);
            txtExistingCode.DataTextField = "ExistingCode";
            txtExistingCode.DataValueField = "ExistingCode";
            txtExistingCode.DataBind();
        }
        protected void txtExistingCode_SelectedIndexChanged(object sender, EventArgs e)
        {
            string query;
            DataTable DT = new DataTable();
            string TableName;

            TableName = "Employee_Mst";

            //else
            //{
            //    TableName = "Employee_Mst_New_Emp";
            //}

            query = "Select * from " + TableName + " where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
            query = query + " And ExistingCode='" + SessionUserID + "'";
            DT = objdata.RptEmployeeMultipleDetails(query);

            if (DT.Rows.Count != 0)
            {

                txtMachineID.Value = DT.Rows[0]["EmpNo"].ToString();
                txtEmpName.Text = DT.Rows[0]["FirstName"].ToString();
                txtDepartment.Text = DT.Rows[0]["DeptName"].ToString();
            }
            else
            {
                txtExistingCode.SelectedValue = "-Select-";
                txtEmpName.Text = "";
                txtDepartment.Text = "";
                txtMachineID.Value = "";
            }
        }

        public string Left_Val(string Value, int Length)
        {

            if (Value.Length >= Length)
            {
                return Value.Substring(0, Length);
            }
            else
            {
                return Value;
            }
        }

        public string Right_Val(string Value, int Length)
        {

            int i = 0;
            i = 0;
            if (Value.Length >= Length)
            {
                //i = Value.Length - Length
                return Value.Substring(Value.Length - Length, Length);
            }
            else
            {
                return Value;
            }
        }

    }
