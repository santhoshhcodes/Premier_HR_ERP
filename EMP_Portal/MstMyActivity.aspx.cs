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
using System.Text;
using System.Security.Cryptography;
using System.IO;
using System.Net.Mail;

public partial class MstMyActivity : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();

    string SessionCcode;
    string SessionLcode;
    string SessionUserID;
    string SessionUserName;
    //string SessionRights;
    string SessionEmpDept;
    string SessionDesignation;
    string SSQL = "";
    DateTime date1;
    DateTime Date2 = new DateTime();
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
        SessionEmpDept = Session["EmpDept"].ToString();
        SessionDesignation = Session["EmpDesig"].ToString();

        txtEmpCode.Text = Session["EmpCode"].ToString();
        txtEmpName.Text = SessionUserName;
        txtEmpDept.Text = SessionEmpDept;
        txtEmpDesig.Text = SessionDesignation;


        if (!IsPostBack)
        {
            Load_Data_EmpDet();
            Load_Data_LeaveType();
            Load_Data_WorkType();
            Load_permissiondata();
            Load_permissionFromTime();
            Load_permissionToTime();
            Load_ODToTime();
            Load_OD();
            Load_ShiftRoster();
            loadddlShiftRoster();
            SearchRoster(sender, e);
            txtPermissionfromdate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            txtPermissiontodate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            //txtFromDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            //txtToDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            txtoDDatefrom.Text = DateTime.Now.ToString("dd/MM/yyyy");
            txtODDateTo.Text = DateTime.Now.ToString("dd/MM/yyyy");
            txtToDate_Changed(sender, e);
            //txtODDateTo_OnTextChanged(sender, e);

            ddlODSession_SelectedIndexChanged(sender, e);

            ddlType_SelectedIndexChanged(sender, e);
            ddlday_OnSelectedIndexChanged(sender, e);

            //Panel_Leave_Balance.Visible = false;
            Leave_Cancel_Div.Visible = false;
            btnCancel_Approve_Leave.Visible = false;
            txtCancel_Leave_ID.Value = "0";
        }
    }

    private void Load_Data_LeaveType()
    {
        try
        {
            string SSQL = "";
            DataTable DT = new DataTable();

            ddlLeaveType.Items.Clear();

            SSQL = "Select LeaveType from Hr_LeaveType where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and ";
            SSQL = SSQL + " Fixed ='1'";

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            ddlLeaveType.DataSource = DT;

            DataRow dr = DT.NewRow();

            dr["LeaveType"] = "-Select-";

            DT.Rows.InsertAt(dr, 0);

            ddlLeaveType.DataTextField = "LeaveType";
            ddlLeaveType.DataValueField = "LeaveType";
            ddlLeaveType.DataBind();

        }
        catch (Exception ex)
        {

        }
    }

    private void Load_Data_WorkType()
    {
        try
        {
            string SSQL = "";
            DataTable DT = new DataTable();

            ddlType.Items.Clear();

            if (SessionLcode == "PRECOT - A" || SessionLcode == "PRECOT - B")
            {
                SSQL = " Select 'ON Duty'[WorkType] Union All Select 'Work On Holiday'[WorkType] Union All Select 'Work From Home'[WorkType] ";
                SSQL = SSQL + " Union All Select 'Extra Hours'[WorkType] ";
            }
            else
            {
                SSQL = " Select 'ON Duty'[WorkType] Union All Select 'Work On Holiday'[WorkType] Union All Select 'Work From Home'[WorkType] ";
            }

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            ddlType.DataSource = DT;

            DataRow dr = DT.NewRow();

            dr["WorkType"] = "-Select-";

            DT.Rows.InsertAt(dr, 0);

            ddlType.DataTextField = "WorkType";
            ddlType.DataValueField = "WorkType";
            ddlType.DataBind();

        }
        catch (Exception ex)
        {

        }
    }

    private void Load_permissionFromTime()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        txtpersmisionFrom.Items.Clear();
        query = "Select *from Permission_Time_Load";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        txtpersmisionFrom.DataSource = dtdsupp;
        txtODFTime.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["Perm_Time"] = "0";
        dr["Perm_Time"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        txtpersmisionFrom.DataTextField = "Perm_Time";
        txtpersmisionFrom.DataValueField = "Perm_Time";
        txtpersmisionFrom.DataBind();
        txtODFTime.DataValueField = "Perm_Time";
        txtODFTime.DataTextField = "Perm_Time";
        txtODFTime.DataBind();

    }
    private void Load_permissionToTime()
    {
        try
        {
            string SSQL = "";
            DataTable dtdsupp = new DataTable();
            txtPermissionTo.Items.Clear();

            if (txtpersmisionFrom.SelectedItem.Text == "-Select-")
            {
                SSQL = "Select Perm_Time from Permission_Time_Load";
            }
            else
            {
                SSQL = " Select Left(convert(nvarchar,CONVERT(time,Perm_Time),108),5)[Perm_Time] from Permission_Time_Load ";
                SSQL = SSQL + " Where CONVERT(time,Perm_Time) > CONVERT(time,'" + txtpersmisionFrom.SelectedItem.Text + "') and";
                SSQL = SSQL + " CONVERT(time,Perm_Time) <= CONVERT(time,dateadd(HOUR,2,'" + txtpersmisionFrom.SelectedItem.Text + "'))";
            }

            dtdsupp = objdata.RptEmployeeMultipleDetails(SSQL);

            txtPermissionTo.DataSource = dtdsupp;

            DataRow dr = dtdsupp.NewRow();

            dr["Perm_Time"] = "-Select-";
            dtdsupp.Rows.InsertAt(dr, 0);
            txtPermissionTo.DataTextField = "Perm_Time";
            txtPermissionTo.DataValueField = "Perm_Time";
            txtPermissionTo.DataBind();
        }
        catch (Exception ex)
        {

        }
    }

    private void Load_ODToTime()
    {
        try
        {
            string SSQL = "";
            DataTable dtdsupp = new DataTable();
            txtPermissionTo.Items.Clear();

            if (txtODFTime.SelectedItem.Text == "-Select-")
            {
                SSQL = "Select Perm_Time from Permission_Time_Load";
            }
            else
            {
                SSQL = " Select Left(convert(nvarchar,CONVERT(time,Perm_Time),108),5)[Perm_Time] from Permission_Time_Load ";
                SSQL = SSQL + " Where CONVERT(time,Perm_Time) > CONVERT(time,'" + txtODFTime.SelectedItem.Text + "') ";

            }

            dtdsupp = objdata.RptEmployeeMultipleDetails(SSQL);

            txtODTTime.DataSource = dtdsupp;

            DataRow dr = dtdsupp.NewRow();

            dr["Perm_Time"] = "-Select-";
            dtdsupp.Rows.InsertAt(dr, 0);
            txtODTTime.DataTextField = "Perm_Time";
            txtODTTime.DataValueField = "Perm_Time";
            txtODTTime.DataBind();
        }
        catch (Exception ex)
        {

        }
    }

    private void SearchRoster(object sender, EventArgs e)
    {
        try
        {
            SSQL = "";
            SSQL = "Select Roster_Name from Employee_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and EmpNo='" + txtEmpCode.Text + "'";
            DataTable dt_Check = new DataTable();
            dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);

            if (dt_Check.Rows.Count > 0)
            {
                ddlShiftRoster.SelectedValue = dt_Check.Rows[0]["Roster_Name"].ToString();
                ddlShiftRoster_SelectedIndexChanged(sender, e);
            }
        }
        catch (Exception ex)
        {

        }
    }

    private void loadddlShiftRoster()
    {
        try
        {
            SSQL = "";
            SSQL = "Select distinct Roster_name  from MstShiftRoster where Ccode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
            ddlShiftRoster.DataSource = objdata.RptEmployeeMultipleDetails(SSQL);


            ddlShiftRoster.DataTextField = "Roster_name";
            ddlShiftRoster.DataValueField = "Roster_name";
            ddlShiftRoster.DataBind();
            ddlShiftRoster.Items.Insert(0, new ListItem("-Select-", "-Select-", true));
        }
        catch (Exception ex)
        {

        }
    }

    private void Load_ShiftRoster()
    {
        try
        {
            SSQL = "";
            SSQL = "Select Auto_ID,Roster,PrevShift,NewShift,NewShifDate,Status as Status1,CASE when Status='1' then '<span style=background:green;padding:5px;border-radius:3px;color:white;font-weight:bold> Approved </span>'  when Status='2' then '<span style=background:yellow;padding:5px;border-radius:3px;color:white;font-weight:bold> Pending </span>' when Status='3' then '<span style=background:red;padding:5px;border-radius:3px;color:white;font-weight:bold> Cancel </span>' end as status from MstShiftRosterRequest where CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
            SSQL = SSQL + " and EmpNo='" + txtEmpCode.Text + "'";
            DataTable dt_ShftRoster = new DataTable();
            dt_ShftRoster = objdata.RptEmployeeMultipleDetails(SSQL);
            Repeater4.DataSource = dt_ShftRoster;
            Repeater4.DataBind();
        }
        catch (Exception ex)
        {

        }
    }

    private void Load_OD()
    {
        SSQL = "";
        SSQL = "Select WorkType,FDate,TDate, Auto_ID,ONDutyFromDate,ONDutyToDate,Days,fromArea,ToArea,Reason,Status as Status1,Total_hrs,Applied_on,Session,";
        SSQL = SSQL + " CASE when Status='3' then '<span style=background:green;padding:5px;border-radius:3px;color:white;font-weight:bold> Final Approved </span>' ";
        SSQL = SSQL + " when Status='0' then '<span style=background:yellow;padding:5px;border-radius:3px;color:black;font-weight:bold> Pending </span>'" +
           " when Status='1' then '<span style=background:yellow;padding:5px;border-radius:3px;color:black;font-weight:bold> First Level Approved</span>'" +
           "when Status = '2' then '<span style=background:yellow;padding:5px;border-radius:3px;color:black;font-weight:bold> Second Level Approved</span>'" +
            " when Status='4' then '<span style=background:red;padding:5px;border-radius:3px;color:white;font-weight:bold> Cancel </span>' end as status" +
            " from OnDuty_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
        SSQL = SSQL + " and TokenNo='" + txtEmpCode.Text + "' Order by convert(date,ONDutyFromDate,103) DESC";
        DataTable dt_OD = new DataTable();

        dt_OD = objdata.RptEmployeeMultipleDetails(SSQL);
        Repeater3.DataSource = dt_OD;
        Repeater3.DataBind();
    }

    private void Load_permissiondata()
    {
        SSQL = "";
        SSQL = "Select Auto_ID,FDate,TDate,Fromdate,Todate,PerMin,Perm_Reason,Status as Status1,Applied_on, PerMin, CASE when Status='3' then '<span style=background:green;padding:5px;border-radius:3px;color:white;font-weight:bold> Final Approved </span>' " +
            " when Status='0' then '<span style=background:yellow;padding:5px;border-radius:3px;color:black;font-weight:bold> Pending </span>' when Status='1' then '<span style=background:yellow;padding:5px;border-radius:3px;color:black;font-weight:bold> First Level Approved </span>'" +
            "when Status='2' then '<span style=background:yellow;padding:5px;border-radius:3px;color:black;font-weight:bold>Second Level Approved </span>'" +
            " when Status='4' then '<span style=background:red;padding:5px;border-radius:3px;color:white;font-weight:bold> Cancel </span>' end as status  from MstPermission where EmpNo='" + txtEmpCode.Text + "' and PerMin>0 order by convert(date,FDate,103) DESC";
        DataTable dt_Permission = new DataTable();
        dt_Permission = objdata.RptEmployeeMultipleDetails(SSQL);
        Repeater2.DataSource = dt_Permission;
        Repeater2.DataBind();
    }

    private void Load_Data_EmpDet()
    {
        SSQL = "";
        SSQL = "select Auto_ID,LeaveType,FromDate,ToDate,TotalDays,LeaveStatus,LeaveDays,Reason,Appliedon,CASE when LeaveStatus='3' then '<span style=background:green;padding:5px;border-radius:3px;color:white;font-weight:bold>Final Approved </span>'" +
            "  when LeaveStatus='0' then '<span style=background:yellow;padding:5px;border-radius:3px;color:black;font-weight:bold> Pending </span>'" +
            " when LeaveStatus='1' then '<span style=background:yellow;padding:5px;border-radius:3px;color:black;font-weight:bold> First Level Approved </span>' " +
            " when LeaveStatus='2' then '<span style=background:yellow;padding:5px;border-radius:3px;color:black;font-weight:bold> Second Level Approved </span>' " +
            " when LeaveStatus='5' then '<span style=background:yellow;padding:5px;border-radius:3px;color:black;font-weight:bold> Cancel Approval Pending </span>' " +
            "when LeaveStatus='4' then '<span style=background:red;padding:5px;border-radius:3px;color:white;font-weight:bold> Cancel </span>' end as status,LeaveDesc";
        SSQL = SSQL + " from Leave_Register_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
        SSQL = SSQL + " and EmpNo='" + txtEmpCode.Text + "' Order by convert(date,FromDate,103) DESC";
        Repeater1.DataSource = objdata.RptEmployeeMultipleDetails(SSQL);
        Repeater1.DataBind();
    }
    private void Load_Year()
    {
        if (txtFromDate.Text != "")
        {
            string Year = txtFromDate.Text;
            Year = Year.Substring(6, 4);
            SSQL = "";
            SSQL = "Select isnull((Sum(Add_Days)-Sum(Minus_Days)) ,0) as OP_D From EL_Credit_Ledger_Det";
            SSQL = SSQL + " where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and EL_Year='" + Year + "' ";
            SSQL = SSQL + " and EmpNo='" + SessionUserID + "' and LeaveType='" + ddlLeaveType.SelectedValue + "'";

            DataTable dt_Check = new DataTable();

            dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);

            if (dt_Check.Rows.Count > 0)
            {
                txtAvail.Text = dt_Check.Rows[0]["OP_D"].ToString();
            }
            else
            {
                txtAvail.Text = "0";
            }
        }
        else
        {
            string Current_Date = Convert.ToDateTime(DateTime.Now).ToString("dd/MM/yyyy");
            string Year = Current_Date;
            Year = Year.Substring(6, 4);
            SSQL = "";
            SSQL = "Select isnull((Sum(Add_Days)-Sum(Minus_Days)) ,0) as OP_D From EL_Credit_Ledger_Det";
            SSQL = SSQL + " where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and EL_Year='" + Year + "' and EmpNo='" + SessionUserID + "'";
            SSQL = SSQL + "  and LeaveType='" + ddlLeaveType.SelectedValue + "'";
            DataTable dt_Check = new DataTable();
            dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            if (dt_Check.Rows.Count > 0)
            {
                txtAvail.Text = dt_Check.Rows[0]["OP_D"].ToString();
            }
            else
            {
                txtAvail.Text = "0";
            }

        }


    }

    private void Load_CL()
    {
        if (txtFromDate.Text != "")
        {
            string Year = txtFromDate.Text;
            Year = Year.Substring(6, 4);
            SSQL = "";
            SSQL = "Select isnull((Sum(Add_Days)-Sum(Minus_Days)) ,0) as OP_D From CL_Credit_Ledger_Det";
            SSQL = SSQL + " where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and EL_Year='" + Year + "' and EmpNo='" + SessionUserID + "'";
            DataTable dt_Check = new DataTable();
            dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            if (dt_Check.Rows.Count > 0)
            {
                txtAvail.Text = dt_Check.Rows[0]["OP_D"].ToString();
            }
            else
            {
                txtAvail.Text = "0";
            }
        }
        else
        {
            string Current_Date = Convert.ToDateTime(DateTime.Now).ToString("dd/MM/yyyy");
            string Year = Current_Date;
            Year = Year.Substring(6, 4);
            SSQL = "";
            SSQL = "Select isnull((Sum(Add_Days)-Sum(Minus_Days)) ,0) as OP_D From CL_Credit_Ledger_Det";
            SSQL = SSQL + " where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and EL_Year='" + Year + "' and EmpNo='" + SessionUserID + "'";
            DataTable dt_Check = new DataTable();
            dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            if (dt_Check.Rows.Count > 0)
            {
                txtAvail.Text = dt_Check.Rows[0]["OP_D"].ToString();
            }
            else
            {
                txtAvail.Text = "0";
            }
        }
    }

    private void Load_CF()
    {

        if (txtFromDate.Text != "")
        {
            string Year = txtFromDate.Text;
            Year = Year.Substring(6, 4);
            SSQL = "";
            SSQL = "Select isnull((Sum(Add_Days)-Sum(Minus_Days)) ,0) as OP_D From CF_Credit_Ledger_Det";
            SSQL = SSQL + " where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and EL_Year='" + Year + "' and EmpNo='" + SessionUserID + "'";
            SSQL = SSQL + " And Convert(Datetime,Trans_Date,103) <= convert(Datetime,'" + txtFromDate.Text + "',103)";
            DataTable dt_Check = new DataTable();
            dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            if (dt_Check.Rows.Count > 0)
            {
                txtAvail.Text = dt_Check.Rows[0]["OP_D"].ToString();
            }
            else
            {
                txtAvail.Text = "0";
            }
        }
        else
        {
            string Current_Date = Convert.ToDateTime(DateTime.Now).ToString("dd/MM/yyyy");
            string Year = Current_Date;
            Year = Year.Substring(6, 4);
            SSQL = "";
            SSQL = "Select isnull((Sum(Add_Days)-Sum(Minus_Days)) ,0) as OP_D From CF_Credit_Ledger_Det";
            SSQL = SSQL + " where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and EL_Year='" + Year + "' and EmpNo='" + SessionUserID + "'";
            SSQL = SSQL + " And Convert(Datetime,Trans_Date,103) <= convert(Datetime,'" + Current_Date + "',103)";
            DataTable dt_Check = new DataTable();
            dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            if (dt_Check.Rows.Count > 0)
            {
                txtAvail.Text = dt_Check.Rows[0]["OP_D"].ToString();
            }
            else
            {
                txtAvail.Text = "0";
            }
            //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('Please Select the From Date')", true);
        }

    }

    protected void btnDeleteGrid_Command(object sender, CommandEventArgs e)
    {
        string Status = e.CommandArgument.ToString();
        string ID = e.CommandName.ToString();
        if (Status == "0")
        {
            //get FromData And Machine ID
            DataTable DT_VH = new DataTable();
            DataTable dt_Check = new DataTable();
            SSQL = "Select * from Leave_Register_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Auto_ID='" + ID + "'";
            DT_VH = objdata.RptEmployeeMultipleDetails(SSQL);


            if (DT_VH.Rows[0]["LeaveType"].ToString() == "Casual Leave")
            {
                if (DT_VH.Rows.Count != 0)
                {
                    string From_Date = DT_VH.Rows[0]["FromDate"].ToString();
                    string Year = From_Date.Substring(6, 4); ;
                    string EmpNo = DT_VH.Rows[0]["EmpNo"].ToString();

                    SSQL = "Select * from CL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                    SSQL = SSQL + " And Trans_Type <> 'Opening'";
                    dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (dt_Check.Rows.Count != 0)
                    {
                        SSQL = "Delete from CL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                        SSQL = SSQL + " And Trans_Type <> 'Opening'";
                        objdata.RptEmployeeMultipleDetails(SSQL);
                    }

                }
            }
            else if (DT_VH.Rows[0]["LeaveType"].ToString() == "Compensation Holiday")
            {
                if (DT_VH.Rows.Count != 0)
                {
                    string From_Date = DT_VH.Rows[0]["FromDate"].ToString();
                    string Year = From_Date.Substring(6, 4); ;
                    string EmpNo = DT_VH.Rows[0]["EmpNo"].ToString();

                    SSQL = "Select * from CF_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                    SSQL = SSQL + " And Trans_Type <> 'Opening'";
                    dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (dt_Check.Rows.Count != 0)
                    {
                        SSQL = "Delete from CF_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                        SSQL = SSQL + " And Trans_Type <> 'Opening'";
                        objdata.RptEmployeeMultipleDetails(SSQL);
                    }

                }

            }
            else
            {
                if (DT_VH.Rows.Count != 0)
                {
                    string From_Date = DT_VH.Rows[0]["FromDate"].ToString();
                    string Year = From_Date.Substring(6, 4); ;
                    string EmpNo = DT_VH.Rows[0]["EmpNo"].ToString();
                    string LeaveType = DT_VH.Rows[0]["LeaveType"].ToString();

                    SSQL = "Select * from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                    SSQL = SSQL + " And Trans_Type <> 'Opening'";
                    SSQL = SSQL + " And LeaveType='" + LeaveType + "'";
                    dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (dt_Check.Rows.Count != 0)
                    {
                        SSQL = "Delete from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                        SSQL = SSQL + " And Trans_Type <> 'Opening'";
                        SSQL = SSQL + " And LeaveType='" + LeaveType + "'";
                        objdata.RptEmployeeMultipleDetails(SSQL);
                    }

                }
            }
            SSQL = "";
            SSQL = "Delete from Leave_Register_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and Auto_ID='" + ID + "'";
            objdata.RptEmployeeMultipleDetails(SSQL);
            Load_Data_EmpDet();
        }

        if (Status == "4")
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('This Detail is Already Cancel')", true);
        }
        if (Status == "3")
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('This Detail is Already Approved')", true);
        }
        if (Status == "2")
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('This Detail is Already Approved')", true);
        }
        if (Status == "1")
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('This Detail is in Progress')", true);
        }
    }

    protected void txtTaken_Changed(object sender, EventArgs e)
    {
        txtBal.Text = (Convert.ToDecimal(txtAvail.Text) - Convert.ToDecimal(txtTaken.Text)).ToString();
    }

    protected void txtToDate_Changed(object sender, EventArgs e)
    {
        try
        {

            if (ddlday.SelectedValue != "Full Day")
            {
                txtToDate.Text = txtFromDate.Text;
            }

            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                date1 = Convert.ToDateTime(txtFromDate.Text);
                string dat = txtToDate.Text;
                Date2 = Convert.ToDateTime(dat);

                int daycount = (int)((Date2 - date1).TotalDays) + 1;

                if (ddlday.SelectedValue == "Full Day")
                {
                    txtToDate.Enabled = true;
                    txtTaken.Text = daycount.ToString();
                }
                else
                {
                    txtToDate.Text = txtFromDate.Text;
                    txtToDate.Enabled = false;
                    txtTaken.Text = "0.5";
                }
            }
            else
            {
                txtTaken.Text = "0";
            }


            if (ddlLeaveType.SelectedItem.Text == "Casual Leave")
            {
                Load_CL();
            }
            else if (ddlLeaveType.SelectedItem.Text == "Compensatory Off")
            {
                Load_CF();
            }
            else
            {
                txtAvail.Text = "0";
                Load_Year();
            }

            DataTable DT_WeekDay = new DataTable();
            string Date_Value_Str = "";
            string Emp_WH_name = "";
            string WeekoffDayCount = "0";

            SSQL = " Select WeekOff from Employee_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and ";
            SSQL = SSQL + " EmpNo ='" + SessionUserID + "'";

            DT_WeekDay = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT_WeekDay.Rows.Count > 0)
            {

                Emp_WH_name = DT_WeekDay.Rows[0]["WeekOff"].ToString();

                if (Convert.ToDecimal(txtTaken.Text) > 1)
                {
                    for (int L = 1; L <= Convert.ToDecimal(txtTaken.Text); L++)
                    {
                        Date_Value_Str = Convert.ToDateTime(txtFromDate.Text).AddDays(L - 1).ToShortDateString();

                        string Attn_Date_Day = DateTime.Parse(Date_Value_Str).DayOfWeek.ToString();

                        if ((Emp_WH_name).ToUpper() == (Attn_Date_Day).ToUpper())
                        {
                            WeekoffDayCount = (Convert.ToDecimal(WeekoffDayCount) + 1).ToString();
                        }
                    }
                }

                txtTaken.Text = (Convert.ToDecimal(txtTaken.Text) - Convert.ToDecimal(WeekoffDayCount)).ToString();
            }

            if (txtAvail.Text == "0")
            {
                txtBal.Text = "0";
            }
            else
            {
                txtBal.Text = (Convert.ToDecimal(txtAvail.Text) - Convert.ToDecimal(txtTaken.Text)).ToString();
            }
        }
        catch (Exception ex)
        {

        }
    }
    protected void ddlLeaveType_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {

            if (ddlLeaveType.SelectedValue == "Casual Leave")
            {
                //Panel_Leave_Balance.Visible = true;
                avail.Visible = true;
                bal.Visible = true;

                txtToDate_Changed(sender, e);
            }
            else if (ddlLeaveType.SelectedValue == "Compensatory Off")
            {
                //Panel_Leave_Balance.Visible = true;
                avail.Visible = true;
                bal.Visible = true;

                txtToDate_Changed(sender, e);
            }
            else
            {
                //Panel_Leave_Balance.Visible = true;
                avail.Visible = true;
                bal.Visible = true;

                txtToDate_Changed(sender, e);
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void btnLvApply_Click(object sender, EventArgs e)
    {
        try
        {
            txtappliedon.Text = Convert.ToDateTime(DateTime.Now).ToString("dd/MM/yyyy");
            bool ErrFlag = false;
            SSQL = "";
            DataTable dt_Check = new DataTable();


            if (ddlLeaveType.SelectedValue == "-Select-")
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('Please Select the Leave Type')", true);
                ErrFlag = true;
            }
            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                if (Convert.ToDateTime(txtToDate.Text) < Convert.ToDateTime(txtFromDate.Text))
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('ToDate is Lesser than FromDate')", true);
                    ErrFlag = true;
                }
            }
            if (txtFromDate.Text == "" || txtToDate.Text == "")
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('Please Select the Date properly')", true);
                ErrFlag = true;
            }



            if (!ErrFlag)
            {
                if (ddlLeaveType.SelectedValue == "Casual Leave")
                {
                    //if (Convert.ToDecimal(txtTaken.Text.ToString()) > 3)
                    //{
                    //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('EL Leave Taken Below 3 days only...')", true);
                    //    ErrFlag = true;
                    //}

                    if (txtFromDate.Text != "" && txtToDate.Text != "")
                    {
                        string Year1 = txtFromDate.Text;
                        Year1 = Year1.Substring(6, 4);
                        string Taken_Leave_Count = "0";
                        //Check With EL Leave for Particular Month
                        SSQL = "Select isnull(Sum(Minus_Days),0) as M_Q from CL_Credit_Ledger_Det where EL_Year='" + Year1 + "'";
                        SSQL = SSQL + " And EmpNo='" + txtEmpCode.Text + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And Month(convert(datetime,Trans_Date,103))=Month(convert(datetime,'" + txtFromDate.Text + "', 103))";
                        dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (dt_Check.Rows.Count != 0)
                        {
                            Taken_Leave_Count = dt_Check.Rows[0]["M_Q"].ToString();
                        }
                        Taken_Leave_Count = (Convert.ToDecimal(txtTaken.Text.ToString()) + Convert.ToDecimal(Taken_Leave_Count)).ToString();

                        //if (Convert.ToDecimal(Taken_Leave_Count) > 1)
                        //{
                        //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('CL Leave Taken Below 1 days Every Month...')", true);
                        //    ErrFlag = true;
                        //}

                        string Leave_Balance = "0";
                        SSQL = "";
                        SSQL = "Select isnull((Sum(Add_Days)-Sum(Minus_Days)) ,0) as OP_D From CL_Credit_Ledger_Det";
                        SSQL = SSQL + " where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and EL_Year='" + Year1 + "' and EmpNo='" + SessionUserID + "'";
                        dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (dt_Check.Rows.Count != 0)
                        {
                            Leave_Balance = dt_Check.Rows[0]["OP_D"].ToString();
                        }
                        Leave_Balance = (Convert.ToDecimal(Leave_Balance) - Convert.ToDecimal(txtTaken.Text.ToString())).ToString();
                        if (Convert.ToDecimal(Leave_Balance) < 0)
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('ALL CL Leave Already Taken...')", true);
                            ErrFlag = true;
                        }

                    }

                }

                else if (ddlLeaveType.SelectedValue == "Compensatory Off")
                {
                    //if (Convert.ToDecimal(txtTaken.Text.ToString()) > 3)
                    //{
                    //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('Comp Off Leave Taken Below 3 days only...')", true);
                    //    ErrFlag = true;
                    //}

                    if (txtFromDate.Text != "" && txtToDate.Text != "")
                    {
                        string Year1 = txtFromDate.Text;
                        Year1 = Year1.Substring(6, 4);
                        string Taken_Leave_Count = "0";
                        //Check With EL Leave for Particular Month
                        SSQL = "Select isnull(Sum(Minus_Days),0) as M_Q from CF_Credit_Ledger_Det where EL_Year='" + Year1 + "'";
                        SSQL = SSQL + " And EmpNo='" + txtEmpCode.Text + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And Month(convert(datetime,Trans_Date,103))=Month(convert(datetime,'15/01/2022', 103))";
                        dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (dt_Check.Rows.Count != 0)
                        {
                            Taken_Leave_Count = dt_Check.Rows[0]["M_Q"].ToString();
                        }
                        Taken_Leave_Count = (Convert.ToDecimal(txtTaken.Text.ToString()) + Convert.ToDecimal(Taken_Leave_Count)).ToString();
                        //if (Convert.ToDecimal(Taken_Leave_Count) > 3)
                        //{
                        //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('Comp Off Leave Taken Below 3 days Every Month...')", true);
                        //    ErrFlag = true;
                        //}

                        string Leave_Balance = "0";
                        SSQL = "";
                        SSQL = "Select isnull((Sum(Add_Days)-Sum(Minus_Days)) ,0) as OP_D From CF_Credit_Ledger_Det";
                        SSQL = SSQL + " where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and EL_Year='" + Year1 + "' and EmpNo='" + SessionUserID + "'";

                        dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (dt_Check.Rows.Count != 0)
                        {
                            Leave_Balance = dt_Check.Rows[0]["OP_D"].ToString();
                        }
                        Leave_Balance = (Convert.ToDecimal(Leave_Balance) - Convert.ToDecimal(txtTaken.Text.ToString())).ToString();
                        if (Convert.ToDecimal(Leave_Balance) < 0)
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('ALL Comp Off Leave Already Taken...')", true);
                            ErrFlag = true;
                        }
                    }
                }

                else
                {
                    //if (Convert.ToDecimal(txtTaken.Text.ToString()) > 3)
                    //{
                    //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('EL Leave Taken Below 3 days only...')", true);
                    //    ErrFlag = true;
                    //}

                    if (txtFromDate.Text != "" && txtToDate.Text != "")
                    {
                        string Year1 = txtFromDate.Text;
                        Year1 = Year1.Substring(6, 4);
                        string Taken_Leave_Count = "0";

                        //Check With EL Leave for Particular Month

                        SSQL = "Select isnull(Sum(Minus_Days),0) as M_Q from EL_Credit_Ledger_Det where EL_Year='" + Year1 + "'";
                        SSQL = SSQL + " And EmpNo='" + txtEmpCode.Text + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And LeaveType='" + ddlLeaveType.SelectedValue + "'";

                        dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (dt_Check.Rows.Count != 0)
                        {
                            Taken_Leave_Count = dt_Check.Rows[0]["M_Q"].ToString();
                        }

                        Taken_Leave_Count = (Convert.ToDecimal(txtTaken.Text.ToString()) + Convert.ToDecimal(Taken_Leave_Count)).ToString();

                        if (ddlLeaveType.SelectedValue == "Earned Leave")
                        {
                            string Leave_Balance = "0";

                            SSQL = "Select isnull((Sum(Add_Days)-Sum(Minus_Days)) ,0) as OP_D From EL_Credit_Ledger_Det";
                            SSQL = SSQL + " where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and EL_Year='" + Year1 + "' and ";
                            SSQL = SSQL + " EmpNo ='" + SessionUserID + "' And LeaveType='" + ddlLeaveType.SelectedValue + "' ";

                            dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (dt_Check.Rows.Count != 0)
                            {
                                Leave_Balance = dt_Check.Rows[0]["OP_D"].ToString();
                            }

                            Leave_Balance = (Convert.ToDecimal(Leave_Balance) - Convert.ToDecimal(txtTaken.Text.ToString())).ToString();

                            if (Convert.ToDecimal(Leave_Balance) < 0)
                            {
                                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('ALL EL Leave Already Taken...')", true);
                                ErrFlag = true;
                            }
                        }

                    }

                }
            }

            //if (!ErrFlag)
            //{
            //    SSQL = "Select * from Leave_Register_Mst where EmpNo='" + txtEmpCode.Text + "' and LeaveStatus='0'";
            //    dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            //    if (dt_Check.Rows.Count != 0)
            //    {
            //        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('One Leave Already Pending..You can not apply for another leave...')", true);
            //        ErrFlag = true;
            //    }
            //}
            if (!ErrFlag)
            {
                SSQL = "";
                SSQL = "Select * from Leave_Register_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                SSQL = SSQL + " And (Convert(Datetime,'" + txtFromDate.Text + "',103) BETWEEN From_Date_DT AND To_Date_DT ";
                SSQL = SSQL + " Or Convert(Datetime,'" + txtToDate.Text + "',103) BETWEEN From_Date_DT AND To_Date_DT)";
                SSQL = SSQL + " And LeaveDays = '" + ddlday.SelectedItem.Text + "'";
                //SSQL = SSQL + " and Convert(date,'" + txtFromDate.Text + "',103)>=Convert(date,FromDate,103) and Convert(date,'" + txtToDate.Text + "',103)<=Convert(date,ToDate,103)";
                SSQL = SSQL + " and EmpNo='" + txtEmpCode.Text + "'";

                dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                if (dt_Check.Rows.Count > 0)
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('The leave is already applied on the date Please Select another Date')", true);
                    ErrFlag = true;
                }
                if (!ErrFlag)
                {

                    string machinID_Encrypt = "";
                    string Excode = "";
                    string MachineID = "";
                    string LOP = "";

                    SSQL = "Select EmpNo,ExistingCode,MachineID_Encrypt,MachineID from Employee_Mst where CompCode='" + SessionCcode + "' and ";
                    SSQL = SSQL + " LocCode='" + SessionLcode + "' and EmpNo='" + txtEmpCode.Text + "' and IsActive='Yes'";

                    DataTable dt_emp = new DataTable();
                    dt_emp = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (dt_emp.Rows.Count > 0)
                    {
                        machinID_Encrypt = dt_emp.Rows[0]["MachineID_Encrypt"].ToString();
                        Excode = dt_emp.Rows[0]["ExistingCode"].ToString();
                        MachineID = dt_emp.Rows[0]["MachineID"].ToString();
                    }

                    DataTable DT_ShortName_Leave = new DataTable();

                    SSQL = "Select ShortName from HR_Leavetype where LocCode='" + SessionLcode + "' and CompCode='" + SessionCcode + "' and ";
                    SSQL = SSQL + " LeaveType ='" + ddlLeaveType.SelectedValue + "'";

                    DT_ShortName_Leave = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_ShortName_Leave.Rows.Count > 0)
                    {
                        LOP = DT_ShortName_Leave.Rows[0]["ShortName"].ToString();
                    }

                    SSQL = "";
                    SSQL = "Insert into Leave_Register_Mst (CompCode,LocCode,Empno,ExistingCode,machine_no,Machine_Encrypt,EmpName,fromDate,ToDate,TotalDays,";
                    SSQL = SSQL + " LeaveType,LeaveDesc,LeaveStatus,From_Date_Dt,To_Date_Dt,LOP,LeaveDays,Reason,Appliedon)values('" + SessionCcode + "',";
                    SSQL = SSQL + " '" + SessionLcode + "','" + txtEmpCode.Text + "','" + Excode + "','" + MachineID + "','" + machinID_Encrypt + "',";
                    SSQL = SSQL + " '" + txtEmpName.Text + "','" + txtFromDate.Text + "' ,'" + txtToDate.Text + "','" + txtTaken.Text + "',";
                    SSQL = SSQL + " '" + ddlLeaveType.SelectedValue + "','" + txtRemark.Text.Replace("'", "`") + "','0',Convert(date,'" + txtFromDate.Text + "',103),";
                    SSQL = SSQL + " Convert(date,'" + txtToDate.Text + "',103),'" + LOP + "','" + ddlday.SelectedItem.Text + "',";
                    SSQL = SSQL + " '" + ddlReason.SelectedItem.Text + "','" + txtappliedon.Text + "')";

                    objdata.RptEmployeeMultipleDetails(SSQL);

                    SSQL = "";
                    SSQL = "insert into Leave_History(CompCode,LocCode,Empno,ExistingCode,machine_no,machine_Encrypt,EmpName,FromDate,ToDate,TotalDays,Appliedon)";
                    SSQL = SSQL + " values('" + SessionCcode + "','" + SessionLcode + "','" + txtEmpCode.Text + "','" + MachineID + "','" + MachineID + "','" + machinID_Encrypt + "',";
                    SSQL = SSQL + " '" + txtEmpName.Text + "','" + txtFromDate.Text + "','" + txtToDate.Text + "','" + txtTaken.Text + "','" + txtappliedon.Text + "')";

                    objdata.RptEmployeeMultipleDetails(SSQL);


                    string Year = txtFromDate.Text;
                    Year = Year.Substring(6, 4);

                    if (ddlLeaveType.SelectedValue == "Compensatory Off")
                    {
                        SSQL = "Select * from CF_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + MachineID + "' And Trans_Date_Str='" + txtFromDate.Text + "'";
                        SSQL = SSQL + " And Trans_Type <> 'Opening'";
                        dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (dt_Check.Rows.Count != 0)
                        {
                            SSQL = "Delete from CF_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + MachineID + "' And Trans_Date_Str='" + txtFromDate.Text + "'";
                            SSQL = SSQL + " And Trans_Type <> 'Opening'";
                            objdata.RptEmployeeMultipleDetails(SSQL);
                        }

                        if (ddlLeaveType.SelectedValue == "Compensatory Off")
                        {
                            //insert Ledger Trans OP
                            SSQL = "Insert Into CF_Credit_Ledger_Det(CompCode,LocCode,EL_Year,EmpNo,Trans_Type,Trans_Date,Trans_Date_Str,Add_Days,Minus_Days) Values('" + SessionCcode + "',";
                            SSQL = SSQL + " '" + SessionLcode + "','" + Year + "','" + MachineID + "','Leave',Convert(Datetime,'" + txtFromDate.Text + "',103),";
                            SSQL = SSQL + " '" + txtFromDate.Text + "','0','" + txtTaken.Text + "')";
                            objdata.RptEmployeeMultipleDetails(SSQL);
                        }
                    }
                    else if (ddlLeaveType.SelectedValue == "Casual Leave")
                    {
                        SSQL = "Select * from CL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + MachineID + "' And Trans_Date_Str='" + txtFromDate.Text + "'";
                        SSQL = SSQL + " And Trans_Type <> 'Opening'";
                        dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (dt_Check.Rows.Count != 0)
                        {
                            SSQL = "Delete from CL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + MachineID + "' And Trans_Date_Str='" + txtFromDate.Text + "'";
                            SSQL = SSQL + " And Trans_Type <> 'Opening'";
                            objdata.RptEmployeeMultipleDetails(SSQL);
                        }
                        if (ddlLeaveType.SelectedValue == "Casual Leave")
                        {
                            //insert Ledger Trans OP
                            SSQL = "Insert Into CL_Credit_Ledger_Det(CompCode,LocCode,EL_Year,EmpNo,Trans_Type,Trans_Date,Trans_Date_Str,";
                            SSQL = SSQL + " Add_Days,Minus_Days,LeaveType,CreateOn,UserId,UserName,Remarks) Values('" + SessionCcode + "',";
                            SSQL = SSQL + " '" + SessionLcode + "','" + Year + "','" + MachineID + "','Leave',Convert(Datetime,'" + txtFromDate.Text + "',103),";
                            SSQL = SSQL + " '" + txtFromDate.Text + "','0','" + txtTaken.Text + "','Casual Leave',Getdate(),'" + SessionUserID + "',";
                            SSQL = SSQL + " '" + SessionUserName + "','" + txtRemark.Text + "')";
                            objdata.RptEmployeeMultipleDetails(SSQL);
                        }
                    }
                    else
                    {
                        DataTable DT_Fix = new DataTable();

                        SSQL = "Select fixed from HR_Leavetype where LocCode='" + SessionLcode + "' and CompCode='" + SessionCcode + "' and ";
                        SSQL = SSQL + " LeaveType ='" + ddlLeaveType.SelectedValue + "'";

                        DT_Fix = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_Fix.Rows[0]["fixed"].ToString() == "1" || DT_Fix.Rows[0]["fixed"].ToString() == "True")
                        {
                            SSQL = "Select * from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + MachineID + "' And Trans_Date_Str='" + txtFromDate.Text + "'";
                            SSQL = SSQL + " And Trans_Type <> 'Opening' and LeaveType='" + ddlLeaveType.SelectedValue + "'";

                            dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (dt_Check.Rows.Count != 0)
                            {
                                SSQL = "Delete from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + MachineID + "' And Trans_Date_Str='" + txtFromDate.Text + "'";
                                SSQL = SSQL + " And Trans_Type <> 'Opening' and LeaveType='" + ddlLeaveType.SelectedValue + "' ";
                                objdata.RptEmployeeMultipleDetails(SSQL);
                            }

                            //insert Ledger Trans OP
                            SSQL = "Insert Into EL_Credit_Ledger_Det(CompCode,LocCode,EL_Year,EmpNo,Trans_Type,Trans_Date,Trans_Date_Str,";
                            SSQL = SSQL + " Add_Days,Minus_Days,LeaveType,CreateOn,UserId,UserName,Remarks) Values('" + SessionCcode + "',";
                            SSQL = SSQL + " '" + SessionLcode + "','" + Year + "','" + MachineID + "','Leave',";
                            SSQL = SSQL + " Convert(Datetime,'" + txtFromDate.Text + "',103),'" + txtFromDate.Text + "',";
                            SSQL = SSQL + " '0','" + txtTaken.Text + "','" + ddlLeaveType.SelectedValue + "',GetDate(),'" + SessionUserID + "',";
                            SSQL = SSQL + " '" + SessionUserName + "','" + txtRemark.Text + "')";

                            objdata.RptEmployeeMultipleDetails(SSQL);
                        }
                    }

                    string Rpt_Person_Id = "";
                    string Rpt_Person_Mail_Id = "";
                    string Rpt_Person_Name = "";
                    DataTable DT_EMP = new DataTable();
                    DataTable DT_Rpt_EMP = new DataTable();

                    if (!ErrFlag)
                    {
                        SSQL = "Select Report_Person_ID,* from Employee_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and ";
                        SSQL = SSQL + " EmpNo ='" + txtEmpCode.Text + "'";

                        DT_EMP = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_EMP.Rows.Count > 0)
                        {
                            Rpt_Person_Id = DT_EMP.Rows[0]["Report_Person_ID"].ToString();

                            SSQL = "Select MailID,* from Employee_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and ";
                            SSQL = SSQL + " EmpNo ='" + Rpt_Person_Id + "'";

                            DT_Rpt_EMP = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_Rpt_EMP.Rows.Count > 0)
                            {
                                Rpt_Person_Mail_Id = DT_Rpt_EMP.Rows[0]["MailID"].ToString();
                                Rpt_Person_Name = DT_Rpt_EMP.Rows[0]["FirstName"].ToString();
                            }
                        }

                        //string To_Address = "kavinprasath.m@scoto.in";
                        string To_Address = Rpt_Person_Mail_Id;
                        string Cc_Address = "";


                        DataTable DT_LCode = new DataTable();

                        SSQL = " Select Country from LocationMst where LCode='" + SessionLcode + "'";

                        DT_LCode = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_LCode.Rows.Count > 0)
                        {
                            Cc_Address = DT_LCode.Rows[0]["Country"].ToString();
                        }

                        //Cc_Address = "";

                        string Mail_Subject = "Leave Request";

                        if (To_Address == "")
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Reporting Person Mail Id Missing...');", true);
                        }
                        else
                        {

                            System.Net.Mail.MailMessage message = new System.Net.Mail.MailMessage();

                            message.To.Add(To_Address);

                            if (Cc_Address != "")
                            {
                                message.CC.Add(Cc_Address);
                            }

                            message.Subject = Mail_Subject;

                            message.From = new System.Net.Mail.MailAddress("Leave Request<automail@precot.com>", "Leave Request");

                            message.IsBodyHtml = true;

                            string Mail_Body = "";
                            Mail_Body = @"<Html><body><b>Respected Sir/Madam</b> ";
                            Mail_Body = Mail_Body + " <p><b>Employee's Name :</b> " + txtEmpName.Text + " - [" + txtEmpCode.Text + "]</p>";
                            Mail_Body = Mail_Body + " <p>I would like to request a day off on " + txtFromDate.Text + " - " + txtToDate.Text + "  -  ";
                            Mail_Body = Mail_Body + " [" + txtTaken.Text + " ].<br>";
                            Mail_Body = Mail_Body + " <br><b>Reason :</b> <br> " + txtRemark.Text + " <br>";
                            Mail_Body = Mail_Body + " <br><a href = 'http://172.20.0.90:8082/Default.aspx'>login</a>";
                            Mail_Body = Mail_Body + " <br><br><b> This mail Auto-Generate Don't Reply...</b></p>";
                            Mail_Body = Mail_Body + " <p>Sincerely,<br>" + txtEmpName.Text + "</p>";

                            Mail_Body = Mail_Body + " </body></html>";

                            message.Body = Mail_Body;

                            SmtpClient smtp = new SmtpClient();
                            smtp.Host = "smtp-mail.outlook.com";   // We use gmail as our smtp client
                            smtp.Port = 587;
                            smtp.EnableSsl = true;
                            smtp.UseDefaultCredentials = true;
                            smtp.Credentials = new System.Net.NetworkCredential("automail@precot.com", "vty@Sx5/ED");

                            smtp.Send(message);

                            message.Attachments.Dispose();
                        }

                    }

                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('The Leave Details Applied Successfully')", true);

                    Load_Data_EmpDet();
                    btnLvCancel_Click(sender, e);
                }
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void btnLvCancel_Click(object sender, EventArgs e)
    {
        ddlLeaveType.ClearSelection();
        txtFromDate.Text = "";
        txtToDate.Text = "";
        txtAvail.Text = "0";
        txtTaken.Text = "0";
        txtBal.Text = "0";
        Leave_Cancel_Div.Visible = false;
        btnCancel_Approve_Leave.Visible = false;
        txtCancel_Leave_ID.Value = "0";
        //txtFromDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
        //txtToDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
        Load_Year();
        txtToDate_Changed(sender, e);
        //Panel_Leave_Balance.Visible = false;
    }

    protected void ddlShiftRoster_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlShiftRoster.SelectedValue != "-Select-")
        {
            SSQL = "";
            SSQL = "Select * from MstShiftRoster where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and Roster_Name='" + ddlShiftRoster.SelectedItem.Text + "'";
            ddlFromShift.DataSource = objdata.RptEmployeeMultipleDetails(SSQL);
            ddlFromShift.DataTextField = "Shift_order";
            ddlFromShift.DataValueField = "Shift_order";
            ddlFromShift.DataBind();
            ddlFromShift.Items.Insert(0, new ListItem("-Select-", "-Select-", true));

            ddlToShift.DataSource = objdata.RptEmployeeMultipleDetails(SSQL);
            ddlToShift.DataTextField = "Shift_order";
            ddlToShift.DataValueField = "Shift_order";
            ddlToShift.DataBind();
            ddlToShift.Items.Insert(0, new ListItem("-Select-", "-Select-", true));
        }
    }

    protected void btnApplyPermission_Click(object sender, EventArgs e)
    {
        try
        {
            txtPermissionApplied.Text = Convert.ToDateTime(DateTime.Now).ToString("dd/MM/yyyy");

            bool ErrFlag = false;
            SSQL = "";
            DataTable dt = new DataTable();
            if (txtPermissionfromdate.Text == "" || txtPermissiontodate.Text == "")
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('Please Enter the Permission Date Properly')", true);
                ErrFlag = true;
            }
            if ((txtpersmisionFrom.Text == "" | txtPermissionTo.Text == "") || (txtpersmisionFrom.SelectedItem.Text == "-Select-" | txtPermissionTo.SelectedItem.Text == "-Select-"))
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('Please Enter the permission Time Properly')", true);
                ErrFlag = true;
            }

            SSQL = "";
            SSQL = "Select * from MstPermission where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
            SSQL = SSQL + " and Month(Convert(date,'" + txtPermissionfromdate.Text + "',103))=Month(Convert(date,FDate,103))";
            SSQL = SSQL + " and Year(Convert(date,'" + txtPermissionfromdate.Text + "',103))=Year(Convert(date,FDate,103))";
            SSQL = SSQL + " and EmpNo='" + txtEmpCode.Text + "'";
            dt = objdata.RptEmployeeMultipleDetails(SSQL);
            if (dt.Rows.Count > 4)
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('Permission are Taken already')", true);
                ErrFlag = true;
            }

            decimal Per = 0;
            SSQL = "";
            SSQL = "Select isnull(sum(PerMin),0) as Per from MstPermission where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
            SSQL = SSQL + " and Month(Convert(date,'" + txtPermissionfromdate.Text + "',103))=Month(Convert(date,FDate,103))";
            SSQL = SSQL + " and Year(Convert(date,'" + txtPermissionfromdate.Text + "',103))=Year(Convert(date,FDate,103))";
            SSQL = SSQL + " and EmpNo='" + txtEmpCode.Text + "'";
            dt = objdata.RptEmployeeMultipleDetails(SSQL);

            Per = Convert.ToDecimal(dt.Rows[0]["Per"]) + Convert.ToDecimal(txtpermissiontotalhrstake.Text);
            if (Per > 4)
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('Permission are Taken already')", true);
                ErrFlag = true;
            }

            if (!ErrFlag)
            {
                SSQL = "";
                SSQL = "Select * from MstPermission where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
                SSQL = SSQL + " and Convert(date,'" + txtPermissionfromdate.Text + "',103)>=Convert(date,FDate,103) and Convert(date,'" + txtPermissiontodate.Text + "',103)<=Convert(date,TDate,103)";
                SSQL = SSQL + " and EmpNo='" + txtEmpCode.Text + "'";
                DataTable dt_Check = new DataTable();
                dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                if (dt_Check.Rows.Count > 0)
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('The Permission is already applied on the date Please Select another Date')", true);
                    ErrFlag = true;
                }
                if (!ErrFlag)
                {

                    string machinID_Encrypt = "";
                    string Excode = "";
                    string MachineID = "";

                    SSQL = "";
                    SSQL = "Select EmpNo,ExistingCode,MachineID_Encrypt,MachineID from Employee_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " and EmpNo='" + txtEmpCode.Text + "' and IsActive='Yes'";
                    DataTable dt_emp = new DataTable();
                    dt_emp = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (dt_emp.Rows.Count > 0)
                    {
                        machinID_Encrypt = dt_emp.Rows[0]["MachineID_Encrypt"].ToString();
                        Excode = dt_emp.Rows[0]["ExistingCode"].ToString();
                        MachineID = dt_emp.Rows[0]["MachineID"].ToString();
                    }

                    SSQL = "";
                    SSQL = "Insert into MstPermission (Ccode,Lcode,EmpNo,Name,Month,Year,PerAdd,PerMin,Fromdate,Todate,Status,FDate,TDate,Applied_on,Perm_Reason)";
                    SSQL = SSQL + " values('" + SessionCcode + "','" + SessionLcode + "','" + txtEmpCode.Text + "','" + txtEmpName.Text + "',";
                    SSQL = SSQL + " '" + txtPermissionfromdate.Text + "','" + txtPermissiontodate.Text + "','0','" + txtpermissiontotalhrstake.Text + "',";
                    SSQL = SSQL + " '" + txtpersmisionFrom.Text + "' ,'" + txtPermissionTo.Text + "','0','" + txtPermissionfromdate.Text + "','" + txtPermissiontodate.Text + "',";
                    SSQL = SSQL + " '" + txtPermissionApplied.Text + "','" + txtPerm_Reason.Text.Replace("'", "`") + "')";
                    objdata.RptEmployeeMultipleDetails(SSQL);


                    string Rpt_Person_Id = "";
                    string Rpt_Person_Mail_Id = "";
                    string Rpt_Person_Name = "";
                    DataTable DT_EMP = new DataTable();
                    DataTable DT_Rpt_EMP = new DataTable();

                    if (!ErrFlag)
                    {
                        SSQL = "Select Report_Person_ID,* from Employee_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and ";
                        SSQL = SSQL + " EmpNo ='" + txtEmpCode.Text + "'";

                        DT_EMP = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_EMP.Rows.Count > 0)
                        {
                            Rpt_Person_Id = DT_EMP.Rows[0]["Report_Person_ID"].ToString();

                            SSQL = "Select MailID,* from Employee_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and ";
                            SSQL = SSQL + " EmpNo ='" + Rpt_Person_Id + "'";

                            DT_Rpt_EMP = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_Rpt_EMP.Rows.Count > 0)
                            {
                                Rpt_Person_Mail_Id = DT_Rpt_EMP.Rows[0]["MailID"].ToString();
                                Rpt_Person_Name = DT_Rpt_EMP.Rows[0]["FirstName"].ToString();
                            }
                        }

                        //string To_Address = "deebhaghavel@scoto.in";
                        string To_Address = Rpt_Person_Mail_Id;

                        string Cc_Address = "";
                        DataTable DT_Loc_Hr = new DataTable();

                        SSQL = " Select Country from LocationMst where LCode='" + SessionLcode + "'";

                        DT_Loc_Hr = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_Loc_Hr.Rows.Count > 0)
                        {
                            Cc_Address = DT_Loc_Hr.Rows[0]["Country"].ToString();
                        }

                        Cc_Address = "";

                        string Mail_Subject = "Premission Request";

                        if (To_Address == "")
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Reporting Person Mail Id Missing...');", true);
                        }
                        else
                        {

                            System.Net.Mail.MailMessage message = new System.Net.Mail.MailMessage();

                            message.To.Add(To_Address);
                            if (Cc_Address != "")
                            {
                                message.CC.Add(Cc_Address);
                            }

                            message.Subject = Mail_Subject;

                            message.From = new System.Net.Mail.MailAddress("Premission Request<automail@precot.com>", "Premission Request");

                            message.IsBodyHtml = true;

                            string Mail_Body = "";
                            Mail_Body = @"<Html><body><b>Respected Sir/Madam</b> ";
                            Mail_Body = Mail_Body + " <p><b>Employee's Name :</b> " + txtEmpName.Text + " - [" + txtEmpCode.Text + "]</p>";
                            Mail_Body = Mail_Body + " <p>I would like to request a Permission on " + txtpersmisionFrom.SelectedItem.Text + " To " + txtPermissionTo.SelectedItem.Text + ",";
                            Mail_Body = Mail_Body + " [" + txtPermissionfromdate.Text + " / " + txtpermissiontotalhrstake.Text + " hr ].<br>";
                            Mail_Body = Mail_Body + " <br><b>Reason :</b> <br> " + txtPerm_Reason.Text + " <br>";
                            Mail_Body = Mail_Body + " <br><a href = 'http://172.20.0.90:8082/Default.aspx'>login</a>";
                            Mail_Body = Mail_Body + " <br><br><b> This mail Auto-Generate Don't Reply...</b></p>";
                            Mail_Body = Mail_Body + " <p>Sincerely,<br>" + txtEmpName.Text + "</p>";

                            Mail_Body = Mail_Body + " </body></html>";

                            message.Body = Mail_Body;

                            SmtpClient smtp = new SmtpClient();
                            smtp.Host = "smtp-mail.outlook.com";   // We use gmail as our smtp client
                            smtp.Port = 587;
                            smtp.EnableSsl = true;
                            smtp.UseDefaultCredentials = true;
                            smtp.Credentials = new System.Net.NetworkCredential("automail@precot.com", "vty@Sx5/ED");

                            smtp.Send(message);

                            message.Attachments.Dispose();
                        }

                    }


                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('The Permission Details Applied Successfully')", true);

                    Load_permissiondata();
                    btnCancelPermission_Click(sender, e);
                }
            }
        }
        catch (Exception ex)
        {

        }
    }


    protected void btnCancelPermission_Click(object sender, EventArgs e)
    {
        txtpersmisionFrom.SelectedIndex = 0; txtPermissionTo.SelectedIndex = 0; txtpermissiontotalhrstake.Text = "0";
        txtPermissionfromdate.Text = DateTime.Now.ToString("dd/MM/yyyy");
        txtPermissiontodate.Text = DateTime.Now.ToString("dd/MM/yyyy");

    }
    protected void txtPermissionTo_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {

            TimeSpan ts1 = TimeSpan.Parse(txtpersmisionFrom.Text);
            TimeSpan ts2 = TimeSpan.Parse(txtPermissionTo.Text);
            TimeSpan ts = ts2.Subtract(ts1);
            string InTimeDiff = ts.Hours.ToString("00") + ":" + ts.Minutes.ToString("00");
            string[] Hrs_Spilit1 = InTimeDiff.Split(':');
            string Hrs_Str1 = Hrs_Spilit1[0].ToString();
            string Minutes_Str1 = Hrs_Spilit1[1].ToString();
            string Minus_Add1 = "0";
            string Final_Hours1 = "0";
            //if (Convert.ToDouble(Minutes_Str1) >= 11 && Convert.ToDouble(Minutes_Str1) <= 20)
            //{
            //    Minus_Add1 = "0.25";
            //}

            if (Convert.ToDouble(Minutes_Str1) >= 01 && Convert.ToDouble(Minutes_Str1) <= 30)
            {
                Minus_Add1 = "0";
            }
            if (Convert.ToDouble(Minutes_Str1) >= 31 && Convert.ToDouble(Minutes_Str1) <= 59)
            {
                Minus_Add1 = "1";
            }
            Final_Hours1 = (Convert.ToDecimal(Hrs_Str1) + Convert.ToDecimal(Minus_Add1)).ToString();

            if (Convert.ToDouble(Final_Hours1) >= 1 && Convert.ToDouble(Final_Hours1) <= 2)
            {
                txtpermissiontotalhrstake.Text = Final_Hours1;
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('Permission Not Allowed For More than Time Limit')", true);
                txtPermissionTo.SelectedIndex = 0;
                txtpermissiontotalhrstake.Text = "0";
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('Invalid Input')", true);
        }
    }

    protected void txtODTo_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (txtODFTime.Text.ToString() != "-Select-" && txtODTTime.Text.ToString() != "-Select-")
            {

                TimeSpan ts1 = TimeSpan.Parse(txtODFTime.Text);
                TimeSpan ts2 = TimeSpan.Parse(txtODTTime.Text);
                TimeSpan ts = ts2.Subtract(ts1);
                string InTimeDiff = ts.Hours.ToString("00") + ":" + ts.Minutes.ToString("00");
                string[] Hrs_Spilit1 = InTimeDiff.Split(':');
                string Hrs_Str1 = Hrs_Spilit1[0].ToString();
                string Minutes_Str1 = Hrs_Spilit1[1].ToString();
                string Minus_Add1 = "0";
                string Final_Hours1 = "0";
                if (Convert.ToDouble(Minutes_Str1) >= 11 && Convert.ToDouble(Minutes_Str1) <= 20)
                {
                    Minus_Add1 = "0.25";
                }

                if (Convert.ToDouble(Minutes_Str1) >= 21 && Convert.ToDouble(Minutes_Str1) <= 40)
                {
                    Minus_Add1 = "0.50";
                }
                if (Convert.ToDouble(Minutes_Str1) >= 41 && Convert.ToDouble(Minutes_Str1) <= 59)
                {
                    Minus_Add1 = "1";
                }
                Final_Hours1 = (Convert.ToDecimal(Hrs_Str1) + Convert.ToDecimal(Minus_Add1)).ToString();
                //if (Convert.ToDouble(Final_Hours1) <= 10)
                //{
                txtODhrs.Text = Final_Hours1;
            }
            else
            {
                txtODhrs.Text = "0";
            }
            //}
            //else
            //{
            //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('On Duty Not Allowed For More than Time Limit')", true);
            //    txtODTTime.SelectedIndex = 0;
            //    txtODhrs.Text = "0";
            //}
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('Invalid Input')", true);
            txtODhrs.Text = "0";
        }
    }

    protected void txtODFTime_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            Load_ODToTime();

            //if (txtODFTime.Text.ToString() != "-Select-" && txtODTTime.Text.ToString() != "-Select-")
            //{

            //    TimeSpan ts1 = TimeSpan.Parse(txtODFTime.Text);
            //    TimeSpan ts2 = TimeSpan.Parse(txtODTTime.Text);
            //    TimeSpan ts = ts2.Subtract(ts1);
            //    string InTimeDiff = ts.Hours.ToString("00") + ":" + ts.Minutes.ToString("00");
            //    string[] Hrs_Spilit1 = InTimeDiff.Split(':');
            //    string Hrs_Str1 = Hrs_Spilit1[0].ToString();
            //    string Minutes_Str1 = Hrs_Spilit1[1].ToString();
            //    string Minus_Add1 = "0";
            //    string Final_Hours1 = "0";
            //    if (Convert.ToDouble(Minutes_Str1) >= 11 && Convert.ToDouble(Minutes_Str1) <= 20)
            //    {
            //        Minus_Add1 = "0.25";
            //    }

            //    if (Convert.ToDouble(Minutes_Str1) >= 21 && Convert.ToDouble(Minutes_Str1) <= 40)
            //    {
            //        Minus_Add1 = "0.50";
            //    }
            //    if (Convert.ToDouble(Minutes_Str1) >= 41 && Convert.ToDouble(Minutes_Str1) <= 59)
            //    {
            //        Minus_Add1 = "1";
            //    }
            //    Final_Hours1 = (Convert.ToDecimal(Hrs_Str1) + Convert.ToDecimal(Minus_Add1)).ToString();
            //    //if (Convert.ToDouble(Final_Hours1) <= 10)
            //    //{
            //    txtODhrs.Text = Final_Hours1;
            //}
            //else
            //{
            //    txtODhrs.Text = "0";
            //}
            ////}
            ////else
            ////{
            ////    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('On Duty Not Allowed For More than Time Limit')", true);
            ////    txtODTTime.SelectedIndex = 0;
            ////    txtODhrs.Text = "0";
            ////}
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('Invalid Input')", true);
            txtODhrs.Text = "0";
        }
    }

    protected void btnApplyOD_Click(object sender, EventArgs e)
    {
        try
        {
            txtODapplied.Text = Convert.ToDateTime(DateTime.Now).ToString("dd/MM/yyyy");
            bool ErrFlag = false;

            SSQL = "";


            if (txtODdays.Text == "") { txtODdays.Text = "0.00"; }

            if (Convert.ToDecimal(txtODdays.Text) == 0)
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('Some Input Missing,Check It..')", true);
                ErrFlag = true;
            }

            if (txtoDDatefrom.Text == "" || txtODDateTo.Text == "")
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('Please Select the date Properly')", true);
                ErrFlag = true;
            }

            if (ddlType.SelectedItem.Text.ToString() == "ON Duty")
            {
                if (txtFromArea.Text == "" || txtToArea.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('Please Enter the Area Details')", true);
                    ErrFlag = true;
                }
            }

            if (Convert.ToDateTime(txtODDateTo.Text) < Convert.ToDateTime(txtoDDatefrom.Text))
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('ToDate is Lesser than FromDate')", true);
                ErrFlag = true;
            }

            if (!ErrFlag)
            {
                SSQL = "";
                SSQL = "Select * from OnDuty_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                SSQL = SSQL + " and Convert(date,'" + txtoDDatefrom.Text + "',103)>=Convert(date,ONDutyFromDate,103) and Convert(date,'" + txtODDateTo.Text + "',103)<=Convert(date,ONDutyToDate,103)";
                SSQL = SSQL + " and TokenNo='" + txtEmpCode.Text + "'";
                DataTable dt_Check = new DataTable();
                dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                if (dt_Check.Rows.Count > 0)
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('" + ddlType.SelectedValue + " is already applied on the date Please Select another Date')", true);
                    ErrFlag = true;
                }
                if (!ErrFlag)
                {

                    string machinID_Encrypt = "";
                    string Excode = "";
                    string MachineID = "";


                    SSQL = "";
                    SSQL = "Select EmpNo,ExistingCode,MachineID_Encrypt,MachineID from Employee_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " and EmpNo='" + txtEmpCode.Text + "' and IsActive='Yes'";
                    DataTable dt_emp = new DataTable();
                    dt_emp = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (dt_emp.Rows.Count > 0)
                    {
                        machinID_Encrypt = dt_emp.Rows[0]["MachineID_Encrypt"].ToString();
                        Excode = dt_emp.Rows[0]["ExistingCode"].ToString();
                        MachineID = dt_emp.Rows[0]["MachineID"].ToString();
                    }

                    if (txtODhrs.Text == "") { txtODhrs.Text = "0"; }

                    SSQL = "";
                    SSQL = "Insert into OnDuty_Mst(CompCode,LocCode,TokenNo,EmpName,ONDutyFromDate,ONDutyToDate,Days,FromArea,ToArea,Reason,Status,";
                    SSQL = SSQL + " FDate,TDate,Total_hrs,Applied_on,WorkType,Session) Values('" + SessionCcode + "','" + SessionLcode + "','" + txtEmpCode.Text + "',";
                    SSQL = SSQL + " '" + txtEmpName.Text + "','" + txtoDDatefrom.Text + "' ,'" + txtODDateTo.Text + "','" + txtODdays.Text + "','" + txtFromArea.Text + "',";
                    SSQL = SSQL + " '" + txtToArea.Text + "','" + txtODReason.Text.Replace("'", "`") + "','0','" + txtODFTime.SelectedItem.Text + "','" + txtODTTime.SelectedItem.Text + "',";
                    SSQL = SSQL + " '" + txtODhrs.Text + "','" + txtODapplied.Text + "','" + ddlType.SelectedValue + "','" + ddlODSession.SelectedItem.Text + "')";

                    objdata.RptEmployeeMultipleDetails(SSQL);

                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('" + ddlType.SelectedValue + " Applied Successfully')", true);

                    string Rpt_Person_Id = "";
                    string Rpt_Person_Mail_Id = "";
                    string Rpt_Person_Name = "";
                    DataTable DT_EMP = new DataTable();
                    DataTable DT_Rpt_EMP = new DataTable();

                    if (!ErrFlag)
                    {
                        SSQL = "Select Report_Person_ID,* from Employee_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and ";
                        SSQL = SSQL + " EmpNo ='" + txtEmpCode.Text + "'";

                        DT_EMP = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_EMP.Rows.Count > 0)
                        {
                            Rpt_Person_Id = DT_EMP.Rows[0]["Report_Person_ID"].ToString();

                            SSQL = "Select MailID,* from Employee_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and ";
                            SSQL = SSQL + " EmpNo ='" + Rpt_Person_Id + "'";

                            DT_Rpt_EMP = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_Rpt_EMP.Rows.Count > 0)
                            {
                                Rpt_Person_Mail_Id = DT_Rpt_EMP.Rows[0]["MailID"].ToString();
                                Rpt_Person_Name = DT_Rpt_EMP.Rows[0]["FirstName"].ToString();
                            }
                        }

                        //string To_Address = "kavinprasath.m@scoto.in";
                        string To_Address = Rpt_Person_Mail_Id;


                        string Cc_Address = "";
                        DataTable DT_Loc_Hr = new DataTable();

                        SSQL = " Select Country from LocationMst where LCode='" + SessionLcode + "'";

                        DT_Loc_Hr = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_Loc_Hr.Rows.Count > 0)
                        {
                            Cc_Address = DT_Loc_Hr.Rows[0]["Country"].ToString();
                        }

                        Cc_Address = "";

                        string Mail_Subject = "OnDuty";

                        if (To_Address == "")
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Reporting Person Mail Id Missing...');", true);
                        }
                        else
                        {
                            System.Net.Mail.MailMessage message = new System.Net.Mail.MailMessage();

                            message.To.Add(To_Address);
                            if (Cc_Address != "")
                            {
                                message.CC.Add(Cc_Address);
                            }
                            message.Subject = Mail_Subject;

                            message.From = new System.Net.Mail.MailAddress("" + ddlType.SelectedValue + "<automail@precot.com>", ddlType.SelectedValue);

                            message.IsBodyHtml = true;

                            string Mail_Body = "";
                            Mail_Body = @"<Html><body><b>Respected Sir/Madam</b> ";
                            Mail_Body = Mail_Body + " <p><b>Employee's Name :</b> " + txtEmpName.Text + " - [" + txtEmpCode.Text + "]</p>";

                            if (ddlODSession.SelectedItem.Text == "Full Day")
                            {
                                Mail_Body = Mail_Body + " <p>" + ddlType.SelectedItem.Text + " on " + txtoDDatefrom.Text + " To " + txtODDateTo.Text + ",";
                                Mail_Body = Mail_Body + " [" + txtODdays.Text + " Days].<br>";
                            }
                            else
                            {
                                Mail_Body = Mail_Body + " <p>" + ddlType.SelectedItem.Text + " on " + txtODFTime.SelectedItem.Text + " To " + txtODTTime.SelectedItem.Text + ",";
                                Mail_Body = Mail_Body + " [" + txtODhrs.Text + " Hours].<br>";
                            }

                            Mail_Body = Mail_Body + " <br><b>Reason :</b> <br> " + txtODReason.Text + " <br>";
                            Mail_Body = Mail_Body + " <br><a href = 'http://172.20.0.90:8082/Default.aspx'>login</a>";
                            Mail_Body = Mail_Body + " <br><br><b> This mail Auto-Generate Don't Reply...</b></p>";
                            Mail_Body = Mail_Body + " <p>Sincerely,<br>" + txtEmpName.Text + "</p>";

                            Mail_Body = Mail_Body + " </body></html>";

                            message.Body = Mail_Body;

                            SmtpClient smtp = new SmtpClient();
                            smtp.Host = "smtp-mail.outlook.com";   // We use gmail as our smtp client
                            smtp.Port = 587;
                            smtp.EnableSsl = true;
                            smtp.UseDefaultCredentials = true;
                            smtp.Credentials = new System.Net.NetworkCredential("automail@precot.com", "vty@Sx5/ED");

                            smtp.Send(message);

                            message.Attachments.Dispose();
                        }

                    }

                    Load_OD();
                    btnCancelOD_Click(sender, e);
                }
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void btnCancelOD_Click(object sender, EventArgs e)
    {
        txtODFTime.ClearSelection(); txtODTTime.ClearSelection(); txtODhrs.Text = "0"; txtFromArea.Text = ""; txtToArea.Text = ""; txtODReason.Text = "";
        ddlODSession.SelectedIndex = 0; ddlType.SelectedIndex = 0; txtODdays.Text = "0.00";
        txtoDDatefrom.Text = DateTime.Now.ToString("dd/MM/yyyy");
        txtODDateTo.Text = DateTime.Now.ToString("dd/MM/yyyy");
    }

    protected void btnApplyShiftRoster_Click(object sender, EventArgs e)
    {
        bool ErrFlag = false;
        SSQL = "";
        if (ddlShiftRoster.SelectedValue == "-Select-")
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('Please Select the Roster Type')", true);
            ErrFlag = true;
        }
        if (ddlFromShift.SelectedValue == "-Select-" || ddlToShift.SelectedValue == "-Select-")
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('Please Select the Shifts properly')", true);
            ErrFlag = true;
        }
        if (!ErrFlag)
        {
            SSQL = "";
            SSQL = "Select * from MstShiftRosterRequest where CopmCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
            SSQL = SSQL + " and Convert(date,'" + txtFromDate.Text + "',103)>=Convert(date,FromDate,103) and Convert(date,'" + txtToDate.Text + "',103)<=Convert(date,ToDate,103)";
            SSQL = SSQL + " and EmpNo='" + txtEmpCode.Text + "'";
            DataTable dt_Check = new DataTable();
            dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            if (dt_Check.Rows.Count > 0)
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('The leave is already applied on the date Please Select another Date')", true);
                ErrFlag = true;
            }
            if (!ErrFlag)
            {

                string machinID_Encrypt = "";
                string Excode = "";
                string MachineID = "";

                SSQL = "";
                SSQL = "Select EmpNo,ExistingCode,MachineID_Encrypt,MachineID from Employee_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                SSQL = SSQL + " and EmpNo='" + txtEmpCode.Text + "' and IsActive='Yes'";
                DataTable dt_emp = new DataTable();
                dt_emp = objdata.RptEmployeeMultipleDetails(SSQL);
                if (dt_emp.Rows.Count > 0)
                {
                    machinID_Encrypt = dt_emp.Rows[0]["MachineID_Encrypt"].ToString();
                    Excode = dt_emp.Rows[0]["ExistingCode"].ToString();
                    MachineID = dt_emp.Rows[0]["MachineID"].ToString();
                }

                SSQL = "";
                SSQL = "Insert into MstShiftRosterRequest (Ccode,Lcode,Empno,Roster,PrevShift,NewShift,NewShifDate,Status)";
                SSQL = SSQL + " values('" + SessionCcode + "','" + SessionLcode + "','" + txtEmpCode.Text + "','" + ddlShiftRoster.SelectedValue + "','" + ddlFromShift.SelectedValue + "','" + ddlToShift.SelectedValue + "','" + txtNewShiftDate.Text + "','0')";

                objdata.RptEmployeeMultipleDetails(SSQL);

                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('The Shift Roster Change Request Details Applied Successfully')", true);

                Load_Data_EmpDet();
                btnLvCancel_Click(sender, e);
            }
        }
    }

    protected void btnCancelShiftRoster_Click(object sender, EventArgs e)
    {

    }

    protected void btnDeletePermission_Command(object sender, CommandEventArgs e)
    {
        string Status = e.CommandArgument.ToString();
        string ID = e.CommandName.ToString();
        if (Status == "0")
        {
            SSQL = "";
            SSQL = "Delete from MstPermission where CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "' and Auto_ID='" + ID + "'";
            objdata.RptEmployeeMultipleDetails(SSQL);
            Load_permissiondata();
        }
        if (Status == "3")
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('This Detail is Already Canceld')", true);
        }
        if (Status == "2")
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('This Detail is Already Approved')", true);
        }
        if (Status == "1")
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('This Detail is in Progress')", true);
        }
    }

    protected void btnDeleteOD_Command(object sender, CommandEventArgs e)
    {
        string Status = e.CommandArgument.ToString();
        string ID = e.CommandName.ToString();
        if (Status == "0")
        {
            SSQL = "";
            SSQL = "Delete from OnDuty_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and Auto_ID='" + ID + "'";
            objdata.RptEmployeeMultipleDetails(SSQL);
            Load_OD();
        }
        if (Status == "3")
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('This Detail is Already Canceld')", true);
        }
        if (Status == "1")
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('This Detail is in Progress')", true);
        }
        if (Status == "2")
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('This Detail is Already Approved')", true);
        }
    }

    protected void btnDeleteRoster_Command(object sender, CommandEventArgs e)
    {
        string Status = e.CommandArgument.ToString();
        string ID = e.CommandName.ToString();
        if (Status == "2")
        {
            SSQL = "";
            SSQL = "Delete from MstShiftRosterRequest where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and Auto_ID='" + ID + "'";
            objdata.RptEmployeeMultipleDetails(SSQL);
            Load_ShiftRoster();
        }
        if (Status == "3")
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('This Detail is Already Canceld')", true);
        }
        if (Status == "1")
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('This Detail is Already Approved')", true);
        }
    }

    protected void ddlday_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddlday.SelectedValue == "Full Day")
            {
                txtToDate.Enabled = true;
            }
            else
            {
                txtToDate.Enabled = false;
                txtToDate.Text = txtFromDate.Text;
            }

            txtToDate_Changed(sender, e);
        }
        catch (Exception ex)
        {

        }
    }

    protected void txtODDateTo_OnTextChanged(object sender, EventArgs e)
    {
        if (txtoDDatefrom.Text != "" && txtODDateTo.Text != "")
        {
            date1 = Convert.ToDateTime(txtoDDatefrom.Text);
            string dat = txtODDateTo.Text;
            Date2 = Convert.ToDateTime(dat);

            if (date1 <= Date2)
            {
                //int daycount = (int)((Date2 - date1).TotalDays);
                int daycount = (int)((Date2 - date1).TotalDays) + 1;
                //if (txtoDDatefrom.Text == txtODDateTo.Text)
                //{
                //    txtODdays.Text = "1.00";
                //}
                //else
                //{

                DataTable DT_WeekOff = new DataTable();
                string Date_Value_Str = "";
                string Emp_WH_name = "";

                string WeekOffCount = "0";

                SSQL = "Select isnull(WeekOff,'')[WeekOff] from Employee_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " and EmpNo='" + SessionUserID + "'";

                DT_WeekOff = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_WeekOff.Rows.Count > 0)
                {
                    Emp_WH_name = DT_WeekOff.Rows[0]["WeekOff"].ToString();

                    for (int L = 1; L <= daycount; L++)
                    {
                        Date_Value_Str = Convert.ToDateTime(date1).AddDays(L - 1).ToShortDateString();
                        string Attn_Date_Day = DateTime.Parse(Date_Value_Str).DayOfWeek.ToString();

                        if ((Emp_WH_name).ToUpper() == (Attn_Date_Day).ToUpper())
                        {
                            WeekOffCount = (Convert.ToDecimal(WeekOffCount) + 1).ToString();
                        }
                    }
                }

                if (ddlType.SelectedItem.Text != "Work On Holiday")
                {

                    txtODdays.Text = (daycount - Convert.ToDecimal(WeekOffCount)).ToString();
                }
                else
                {
                    txtODdays.Text = daycount.ToString();
                }

                txtODdays.Text = Convert.ToDecimal(txtODdays.Text).ToString("#,##0.00");
                //}

            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('Date Mismatch')", true);
                txtODDateTo.Text = txtoDDatefrom.Text;
            }
        }
        else
        {
            txtODdays.Text = "0.00";
        }
    }

    protected void txtoDDatefrom_OnTextChanged(object sender, EventArgs e)
    {
        if (txtoDDatefrom.Text != "" && txtODDateTo.Text != "")
        {
            date1 = Convert.ToDateTime(txtoDDatefrom.Text);
            string dat = txtODDateTo.Text;
            Date2 = Convert.ToDateTime(dat);

            int daycount = (int)((Date2 - date1).TotalDays);
            txtODdays.Text = daycount.ToString();
        }
        else
        {
            txtODdays.Text = "0";
        }
    }

    protected void txtPermissionfromdate_OnTextChanged(object sender, EventArgs e)
    {
        txtPermissiontodate.Text = txtPermissionfromdate.Text;
    }

    protected void btnCancel_Approve_Leave_Click(object sender, EventArgs e)
    {
        string query = "";
        DataTable DT_CH = new DataTable();
        if (txtLeave_Cancel_Reason.Text.ToString() == "")
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('Enter the Leave Cancel Reason...')", true);
        }
        else
        {
            SSQL = "Update Leave_Register_Mst set Cancel_ID='" + txtCancel_Leave_ID.Value + "',";
            SSQL = SSQL + " Cancel_Reason='" + txtLeave_Cancel_Reason.Text + "',LeaveStatus='5' ";
            SSQL = SSQL + " where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
            SSQL = SSQL + " And Auto_ID='" + txtCancel_Leave_ID.Value + "'";

            objdata.RptEmployeeMultipleDetails(SSQL);


            if (ddlLeaveType.SelectedValue == "Casual Leave")
            {
                SSQL = " Delete from A from CL_Credit_Ledger_Det A ";
                SSQL = SSQL + " Inner Join Leave_Register_Mst B on B.EmpNo=A.EmpNo and B.LeaveType=A.LeaveType and B.FromDate=A.Trans_Date_Str ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " And B.CompCode='" + SessionCcode + "' and B.LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " And B.Auto_ID='" + txtCancel_Leave_ID.Value + "' and B.LeaveStatus='5'";

                objdata.RptEmployeeMultipleDetails(SSQL);
            }
            else if (ddlLeaveType.SelectedValue == "Compensatory Off")
            {
                SSQL = " Delete from A from CF_Credit_Ledger_Det A ";
                SSQL = SSQL + " Inner Join Leave_Register_Mst B on B.EmpNo=A.EmpNo and B.FromDate=A.Trans_Date_Str ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " And B.CompCode='" + SessionCcode + "' and B.LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " And B.Auto_ID='" + txtCancel_Leave_ID.Value + "' and B.LeaveStatus='5'";

                objdata.RptEmployeeMultipleDetails(SSQL);
            }
            else
            {
                SSQL = " Delete from A from EL_Credit_Ledger_Det A ";
                SSQL = SSQL + " Inner Join Leave_Register_Mst B on B.EmpNo=A.EmpNo and B.LeaveType=A.LeaveType and B.FromDate=A.Trans_Date_Str ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " And B.CompCode='" + SessionCcode + "' and B.LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " And B.Auto_ID='" + txtCancel_Leave_ID.Value + "' and B.LeaveStatus='5'";

                objdata.RptEmployeeMultipleDetails(SSQL);
            }

            txtLeave_Cancel_Reason.Text = "";
            ddlLeaveType.SelectedIndex = 0;
            txtFromDate.Text = "";
            txtToDate.Text = "";

            txtCancel_Leave_ID.Value = "0";
            ddlLeaveType.Enabled = true;
            txtFromDate.Enabled = true;
            Leave_Cancel_Div.Visible = false;
            btnCancel_Approve_Leave.Visible = false;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('Leave Cancel Request Apply Sucessfully...')", true);
            Load_Data_EmpDet();
        }
    }

    protected void btnApprove_Leave_Cancel_Grid_Command(object sender, CommandEventArgs e)
    {
        string Status = e.CommandArgument.ToString();
        string ID = e.CommandName.ToString();
        DataTable DT_VH = new DataTable();
        DataTable dt_Check = new DataTable();
        if (Status == "0")
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('This Leave is Pending. You can not cancel this leave...')", true);
        }
        else if (Status == "4")
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('This Leave Already Cancel...')", true);
        }
        else if (Status == "5")
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('This Leave Already Cancel..Cancel Approval Pending')", true);
        }
        else
        {
            //get FromData And Machine ID           
            string Get_Current_Date = "";
            SSQL = "Select Convert(varchar(20),GetDate(),103) as Curr_Date";
            dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            if (dt_Check.Rows.Count != 0)
            {
                Get_Current_Date = dt_Check.Rows[0]["Curr_Date"].ToString();
            }
            SSQL = "Select * from Leave_Register_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Auto_ID='" + ID + "'";
            SSQL = SSQL + " And(Convert(Datetime, '" + Get_Current_Date + "', 103) BETWEEN From_Date_DT AND To_Date_DT";
            SSQL = SSQL + " Or Convert(Datetime, '" + Get_Current_Date + "', 103) BETWEEN From_Date_DT AND To_Date_DT)";
            DT_VH = objdata.RptEmployeeMultipleDetails(SSQL);
            if (DT_VH.Rows.Count != 0)
            {
                //Approve Leave Cancel Update Here
                Leave_Cancel_Div.Visible = true;
                txtCancel_Leave_ID.Value = e.CommandName.ToString();

                string LeaveType = "";
                string FDate = "";
                string TDate = "";
                string[] CondValue;
                CondValue = e.CommandArgument.ToString().Split(',');

                LeaveType = CondValue[0].ToString();
                FDate = CondValue[1].ToString();
                TDate = CondValue[2].ToString();

                ddlLeaveType.SelectedValue = LeaveType;
                txtFromDate.Text = FDate;
                txtToDate.Text = TDate;

                ddlLeaveType.Enabled = false;
                txtFromDate.Enabled = false;

                btnLvApply.Visible = false;

                btnCancel_Approve_Leave.Visible = true;
                txtLeave_Cancel_Reason.Focus();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('You can cancel Current Date Leave only...')", true);
            }
        }
    }

    protected void txtpersmisionFrom_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            Load_permissionToTime();
        }
        catch (Exception ex)
        {

        }
    }

    protected void txtODdays_TextChanged(object secder, EventArgs e)
    {
        try
        {
            string SSQL = "";
            DataTable DT_ToDate = new DataTable();

            if (Convert.ToDecimal(txtODdays.Text) <= 1)
            {
                txtODDateTo.Text = txtoDDatefrom.Text;
            }
            else
            {
                SSQL = " Select CONVERT(varchar, DATEADD(day," + txtODdays.Text + "-1,Convert(date,'" + txtoDDatefrom.Text + "',105)),103)[ToDate]";

                DT_ToDate = objdata.RptEmployeeMultipleDetails(SSQL);

                txtODDateTo.Text = DT_ToDate.Rows[0]["ToDate"].ToString();
            }


        }
        catch (Exception ex)
        {

        }
    }

    protected void ddlODSession_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {

            if (ddlODSession.SelectedItem.Text == "Full Day")
            {
                txtoDDatefrom.Enabled = true;
                txtODDateTo.Enabled = true;
                txtODdays.Enabled = true;
                txtODhrs.Enabled = false;
                txtODdays.Text = "1.00";
            }
            else
            {
                txtoDDatefrom.Enabled = true;
                txtODDateTo.Enabled = true;
                txtODdays.Enabled = true;
                txtODhrs.Enabled = true;

                txtODDateTo.Text = txtoDDatefrom.Text;
                txtODdays.Text = "0.50";
            }

        }
        catch (Exception ex)
        {

        }
    }

    protected void txtODhrs_TextChanged(object secder, EventArgs e)
    {
        try
        {
            string SSQL = "";
            DataTable DT_ToTime = new DataTable();

            if (Convert.ToDecimal(txtODhrs.Text) < 1 || Convert.ToDecimal(txtODhrs.Text) > 8)
            {
                txtODhrs.Text = "0.00";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('Extra Hours Applied in Minimum 1 hr To Maximum 8 hr...')", true);
            }
            else
            {
                Load_ODToTime();

                SSQL = " SELECT Left(CONVERT(time, dateadd(HOUR," + txtODhrs.Text + ",'" + txtODFTime.SelectedValue + "')),5)[ToTime]";

                DT_ToTime = objdata.RptEmployeeMultipleDetails(SSQL);

                txtODTTime.SelectedValue = DT_ToTime.Rows[0]["ToTime"].ToString();
            }


        }
        catch (Exception ex)
        {

        }
    }

    protected void ddlType_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddlType.SelectedItem.Text == "ON Duty" || ddlType.SelectedItem.Text == "Work From Home")
            {
                txtODFTime.Enabled = true;
                txtODhrs.Enabled = true;
            }
            else
            {
                txtODFTime.Enabled = false;
                txtODhrs.Enabled = false;
                txtODTTime.Enabled = false;
                txtFromArea.Enabled = false;
                txtToArea.Enabled = false;

                txtODFTime.SelectedIndex = 0;
                txtODTTime.SelectedIndex = 0;
                txtODhrs.Text = "0.00";
                txtFromArea.Text = "NA";
                txtToArea.Text = "NA";
            }
        }
        catch (Exception ex)
        {

        }
    }
}