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
            Load_permissiondata();
            Load_permissionFromTime();
            Load_permissionToTime();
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
            txtODDateTo_OnTextChanged(sender, e);
            Panel_Leave_Balance.Visible = false;
            Leave_Cancel_Div.Visible = false;
            btnCancel_Approve_Leave.Visible = false;
            txtCancel_Leave_ID.Value = "0";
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
        string query = "";
        DataTable dtdsupp = new DataTable();
        txtPermissionTo.Items.Clear();
        query = "Select *from Permission_Time_Load";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        txtPermissionTo.DataSource = dtdsupp;
        txtODTTime.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["Perm_Time"] = "0";
        dr["Perm_Time"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        txtPermissionTo.DataTextField = "Perm_Time";
        txtPermissionTo.DataValueField = "Perm_Time";
        txtPermissionTo.DataBind();
        txtODTTime.DataValueField = "Perm_Time";
        txtODTTime.DataTextField = "Perm_Time";
        txtODTTime.DataBind();
    }

    private void SearchRoster(object sender, EventArgs e)
    {
        SSQL = "";
        SSQL = "Select Roster_Name from Employee_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and EmpNo='" + txtEmpCode.Text + "'";
        DataTable dt_Check = new DataTable();
        dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
        ddlShiftRoster.SelectedValue = dt_Check.Rows[0]["Roster_Name"].ToString();
        //if(ddlShiftRoster.SelectedItem.Text!= "-Select-")
        //{                                     
        ddlShiftRoster_SelectedIndexChanged(sender, e);
    }

    private void loadddlShiftRoster()
    {
        SSQL = "";
        SSQL = "Select distinct Roster_name  from MstShiftRoster where Ccode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
        ddlShiftRoster.DataSource = objdata.RptEmployeeMultipleDetails(SSQL);
        ddlShiftRoster.DataTextField = "Roster_name";
        ddlShiftRoster.DataValueField = "Roster_name";
        ddlShiftRoster.DataBind();
        ddlShiftRoster.Items.Insert(0, new ListItem("-Select-", "-Select-", true));
    }

    private void Load_ShiftRoster()
    {
        SSQL = "";
        SSQL = "Select Auto_ID,Roster,PrevShift,NewShift,NewShifDate,Status as Status1,CASE when Status='1' then '<span style=background:green;padding:5px;border-radius:3px;color:white;font-weight:bold> Approved </span>'  when Status='2' then '<span style=background:yellow;padding:5px;border-radius:3px;color:white;font-weight:bold> Pending </span>' when Status='3' then '<span style=background:red;padding:5px;border-radius:3px;color:white;font-weight:bold> Cancel </span>' end as status from MstShiftRosterRequest where CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
        SSQL = SSQL + " and EmpNo='" + txtEmpCode.Text + "'";
        DataTable dt_ShftRoster = new DataTable();
        dt_ShftRoster = objdata.RptEmployeeMultipleDetails(SSQL);
        Repeater4.DataSource = dt_ShftRoster;
        Repeater4.DataBind();
    }

    private void Load_OD()
    {
        SSQL = "";
        SSQL = "Select WorkType,FDate,TDate, Auto_ID,ONDutyFromDate,ONDutyToDate,Days,fromArea,ToArea,Reason,Status as Status1,Total_hrs,Applied_on,CASE when Status='3' then '<span style=background:green;padding:5px;border-radius:3px;color:white;font-weight:bold> Final Approved </span>' ";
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
            SSQL = "Select isnull((Sum(Add_Days)-Sum(Minus_Days)) ,0) as OP_D From EL_Credit_Ledger_Det";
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

            if (DT_VH.Rows[0]["LeaveType"].ToString() == "Earned Leave")
            {
                if (DT_VH.Rows.Count != 0)
                {
                    string From_Date = DT_VH.Rows[0]["FromDate"].ToString();
                    string Year = From_Date.Substring(6, 4); ;
                    string EmpNo = DT_VH.Rows[0]["EmpNo"].ToString();

                    SSQL = "Select * from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                    SSQL = SSQL + " And Trans_Type <> 'Opening'";
                    dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (dt_Check.Rows.Count != 0)
                    {
                        SSQL = "Delete from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                        SSQL = SSQL + " And Trans_Type <> 'Opening'";
                        objdata.RptEmployeeMultipleDetails(SSQL);
                    }

                }
            }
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
        if (txtFromDate.Text != "" && txtToDate.Text != "")
        {
            date1 = Convert.ToDateTime(txtFromDate.Text);
            string dat = txtToDate.Text;
            Date2 = Convert.ToDateTime(dat);

            int daycount = (int)((Date2 - date1).TotalDays) + 1;

            if (ddlday.SelectedValue == "Full Day")
            {
                txtTaken.Text = daycount.ToString();
            }
            else
            {
                txtTaken.Text = "0.5";
            }
        }
        else
        {
            txtTaken.Text = "0";
        }

        if (ddlLeaveType.SelectedItem.Text == "Earned Leave")
        {
            Load_Year();
        }
        else if (ddlLeaveType.SelectedItem.Text == "Casual Leave")
        {
            Load_CL();
        }

        else if (ddlLeaveType.SelectedItem.Text == "Compensation Holiday")
        {
            Load_CF();
        }
        else
        {
            txtAvail.Text = "0";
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
    protected void ddlLeaveType_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (ddlLeaveType.SelectedValue == "Earned Leave")
        {
            Panel_Leave_Balance.Visible = true;
            avail.Visible = true;
            bal.Visible = true;
            //string Year = txtFromDate.Text;
            //Year = Year.Substring(6, 4);
            //SSQL = "";
            //SSQL = "Select isnull((Sum(Add_Days)-Sum(Minus_Days)) ,0) as OP_D From EL_Credit_Ledger_Det";
            //SSQL = SSQL + " where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and EmpNo='" + SessionUserID + "'";
            //DataTable dt_Check = new DataTable();
            //dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            //if (dt_Check.Rows.Count > 0)
            //{
            //    txtAvail.Text = dt_Check.Rows[0]["OP_D"].ToString();
            //}
            //else
            //{
            //    txtAvail.Text = "0";
            //}
            txtToDate_Changed(sender, e);
        }
        else if (ddlLeaveType.SelectedValue == "Casual Leave")
        {
            Panel_Leave_Balance.Visible = true;
            avail.Visible = true;
            bal.Visible = true;
            //string Year = txtFromDate.Text;
            //Year = Year.Substring(6, 4);
            //SSQL = "";
            //SSQL = "Select isnull((Sum(Add_Days)-Sum(Minus_Days)) ,0) as OP_D From EL_Credit_Ledger_Det";
            //SSQL = SSQL + " where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and EmpNo='" + SessionUserID + "'";
            //DataTable dt_Check = new DataTable();
            //dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            //if (dt_Check.Rows.Count > 0)
            //{
            //    txtAvail.Text = dt_Check.Rows[0]["OP_D"].ToString();
            //}
            //else
            //{
            //    txtAvail.Text = "0";
            //}
            txtToDate_Changed(sender, e);
        }
        else if (ddlLeaveType.SelectedValue == "Compensation Holiday")
        {
            Panel_Leave_Balance.Visible = true;
            avail.Visible = true;
            bal.Visible = true;
            //string Year = txtFromDate.Text;
            // Year = Year.Substring(6, 4);
            //SSQL = "";
            //SSQL = "Select isnull((Sum(Add_Days)-Sum(Minus_Days)) ,0) as OP_D From CF_Credit_Ledger_Det";
            //SSQL = SSQL + " where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and EmpNo='" + SessionUserID + "'";
            //DataTable dt_Check = new DataTable();
            //dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            //if (dt_Check.Rows.Count > 0)
            //{
            //    txtAvail.Text = dt_Check.Rows[0]["OP_D"].ToString();
            //}
            //else
            //{
            //    txtAvail.Text = "0";
            //}
            txtToDate_Changed(sender, e);
        }
        else if (ddlLeaveType.SelectedValue == "Loss Of Pay" || ddlLeaveType.SelectedValue == "ESI Leave" || ddlLeaveType.SelectedValue == "COVID Leave")
        {
            Panel_Leave_Balance.Visible = true;
            avail.Visible = false;
            bal.Visible = false;
            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                date1 = Convert.ToDateTime(txtFromDate.Text);
                string dat = txtToDate.Text;
                Date2 = Convert.ToDateTime(dat);

                int daycount = (int)((Date2 - date1).TotalDays) + 1;
                txtTaken.Text = daycount.ToString();
            }
            else
            {
                txtTaken.Text = "0";
            }
        }
        //SSQL = "";
        //DataTable Leave_dt = new DataTable();
        //if (ddlLeaveType.SelectedValue != "-Select-")
        //{
        //    if (ddlLeaveType.SelectedValue == "Earned Leave")
        //    {
        //        SSQL = "select SUM(CAST(ELAddDays as decimal(18,2))-CAST(ELMinDays as decimal(18,2))) as AvDays  from CLMst";
        //        SSQL = SSQL + " where EmpNo='" + txtEmpCode.Text + "'";
        //        SSQL = SSQL + "	group by EmpNo";

        //        Leave_dt = objdata.RptEmployeeMultipleDetails(SSQL);
        //    }
        //    else if (ddlLeaveType.SelectedValue == "Casual Leave")
        //    {
        //        SSQL = "select SUM(CAST(ELAddDays as decimal(18,2))-CAST(ELMinDays as decimal(18,2))) as AvDays  from CLMst";
        //        SSQL = SSQL + " where EmpNo='" + txtEmpCode.Text + "'";
        //        SSQL = SSQL + "	group by EmpNo";

        //        Leave_dt = objdata.RptEmployeeMultipleDetails(SSQL);
        //    }
        //    else if (ddlLeaveType.SelectedValue == "Compensation Leave")
        //    {
        //        SSQL = "Select (sum(isnull(cast(WH_Add as decimal(18,1)), '0'))  - sum(isnull(Cast(WH_Min as decimal(18,1)) , '0')) ) as AvDays";
        //        SSQL = SSQL + " from Mst_Compensation where MachineID='" + txtEmpCode.Text + "'";

        //        Leave_dt = objdata.RptEmployeeMultipleDetails(SSQL);
        //    }
        //    if (Leave_dt.Rows.Count > 0)
        //    {
        //        txtAvail.Text = Leave_dt.Rows[0]["AvDays"].ToString();
        //    }
        //    else
        //    {
        //        txtAvail.Text = "0";
        //    }
        //}
        //else
        //{
        //    txtAvail.Text = "0";
        //}
    }

    protected void btnLvApply_Click(object sender, EventArgs e)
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
        if (txtFromDate.Text == "" | txtToDate.Text == "")
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('Please Select the Date properly')", true);
            ErrFlag = true;
        }
        if (ddlLeaveType.SelectedValue == "Earned Leave")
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
                dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                if (dt_Check.Rows.Count != 0)
                {
                    Taken_Leave_Count = dt_Check.Rows[0]["M_Q"].ToString();
                }
                Taken_Leave_Count = (Convert.ToDecimal(txtTaken.Text.ToString()) + Convert.ToDecimal(Taken_Leave_Count)).ToString();
                //if (Convert.ToDecimal(Taken_Leave_Count) > 3)
                //{
                //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('EL Leave Taken Below 3 days Every Month...')", true);
                //    ErrFlag = true;
                //}

                string Leave_Balance = "0";
                SSQL = "";
                SSQL = "Select isnull((Sum(Add_Days)-Sum(Minus_Days)) ,0) as OP_D From EL_Credit_Ledger_Det";
                SSQL = SSQL + " where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and EL_Year='" + Year1 + "' and EmpNo='" + SessionUserID + "'";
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

                //if (!ErrFlag)
                //{
                //    DataTable dt_Admin = new DataTable();
                //    SSQL = "Select Convert(varchar(20),GetDate(),103) as CurrDate";
                //    dt_Admin = objdata.RptEmployeeMultipleDetails(SSQL);
                //    DateTime Current_Date = Convert.ToDateTime(dt_Admin.Rows[0]["CurrDate"].ToString()).AddDays(0);
                //    DateTime Leave_Date = Convert.ToDateTime(txtToDate.Text).AddDays(3);
                //    if (Convert.ToDateTime(Current_Date) > Convert.ToDateTime(Leave_Date))
                //    {
                //        ErrFlag = true;
                //        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "alert('You do not apply for this Leave Date. Because Your Leave date match with after 3 Days Only...');", true);
                //    }
                //}

            }

        }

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
        else if (ddlLeaveType.SelectedValue == "Compensation Holiday")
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
        if (!ErrFlag)
        {
            SSQL = "Select * from Leave_Register_Mst where EmpNo='" + txtEmpCode.Text + "' and LeaveStatus='0'";
            dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            if (dt_Check.Rows.Count != 0)
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('One Leave Already Pending..You can not apply for another leave...')", true);
                ErrFlag = true;
            }
        }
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
                if (ddlLeaveType.SelectedValue == "Earned Leave")
                {
                    LOP = "EL";
                }
                else if (ddlLeaveType.SelectedValue == "Casual Leave")
                {
                    LOP = "CL";
                }
                else if (ddlLeaveType.SelectedValue == "Compensation Holiday")
                {
                    LOP = "CH";
                }
                else if (ddlLeaveType.SelectedValue == "Loss Of Pay")
                {
                    LOP = "LOP";
                }
                else if (ddlLeaveType.SelectedValue == "ESI Leave")
                {
                    LOP = "ESI";
                }
                else if (ddlLeaveType.SelectedValue == "COVID Leave")
                {
                    LOP = "COVID";
                }
                SSQL = "";
                SSQL = "Insert into Leave_Register_Mst (CompCode,LocCode,Empno,ExistingCode,machine_no,Machine_Encrypt,EmpName,fromDate,ToDate,TotalDays,LeaveType,LeaveDesc,LeaveStatus,From_Date_Dt,To_Date_Dt,LOP,LeaveDays,Reason,Appliedon)";
                SSQL = SSQL + " values('" + SessionCcode + "','" + SessionLcode + "','" + txtEmpCode.Text + "','" + Excode + "','" + MachineID + "','" + machinID_Encrypt + "','" + txtEmpName.Text + "'";
                SSQL = SSQL + ",'" + txtFromDate.Text + "' ,'" + txtToDate.Text + "','" + txtTaken.Text + "','" + ddlLeaveType.SelectedValue + "','" + txtRemark.Text + "','0',Convert(date,'" + txtFromDate.Text + "',103),Convert(date,'" + txtToDate.Text + "',103),'" + LOP + "','" + ddlday.SelectedItem.Text + "','" + ddlReason.SelectedItem.Text + "','" + txtappliedon.Text + "')";
                objdata.RptEmployeeMultipleDetails(SSQL);

                SSQL = "";
                SSQL = "insert into Leave_History(CompCode,LocCode,Empno,ExistingCode,machine_no,machine_Encrypt,EmpName,FromDate,ToDate,TotalDays,Appliedon)";
                SSQL = SSQL + " values('" + SessionCcode + "','" + SessionLcode + "','" + txtEmpCode.Text + "','" + MachineID + "','" + MachineID + "','" + machinID_Encrypt + "','" + txtEmpName.Text + "','" + txtFromDate.Text + "','" + txtToDate.Text + "','" + txtTaken.Text + "','" + txtappliedon.Text + "')";
                objdata.RptEmployeeMultipleDetails(SSQL);


                string Year = txtFromDate.Text;
                Year = Year.Substring(6, 4);

                if (ddlLeaveType.SelectedValue == "Earned Leave")
                {
                    SSQL = "Select * from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + MachineID + "' And Trans_Date_Str='" + txtFromDate.Text + "'";
                    SSQL = SSQL + " And Trans_Type <> 'Opening'";
                    dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (dt_Check.Rows.Count != 0)
                    {
                        SSQL = "Delete from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + MachineID + "' And Trans_Date_Str='" + txtFromDate.Text + "'";
                        SSQL = SSQL + " And Trans_Type <> 'Opening'";
                        objdata.RptEmployeeMultipleDetails(SSQL);
                    }
                    if (ddlLeaveType.SelectedValue == "Earned Leave")
                    {
                        //insert Ledger Trans OP
                        SSQL = "Insert Into EL_Credit_Ledger_Det(CompCode,LocCode,EL_Year,EmpNo,Trans_Type,Trans_Date,Trans_Date_Str,Add_Days,Minus_Days) Values('" + SessionCcode + "',";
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
                        SSQL = "Insert Into CL_Credit_Ledger_Det(CompCode,LocCode,EL_Year,EmpNo,Trans_Type,Trans_Date,Trans_Date_Str,Add_Days,Minus_Days) Values('" + SessionCcode + "',";
                        SSQL = SSQL + " '" + SessionLcode + "','" + Year + "','" + MachineID + "','Leave',Convert(Datetime,'" + txtFromDate.Text + "',103),";
                        SSQL = SSQL + " '" + txtFromDate.Text + "','0','" + txtTaken.Text + "')";
                        objdata.RptEmployeeMultipleDetails(SSQL);
                    }
                }
                else if (ddlLeaveType.SelectedValue == "Compensation Holiday")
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
                    if (ddlLeaveType.SelectedValue == "Compensation Holiday")
                    {
                        //insert Ledger Trans OP
                        SSQL = "Insert Into CF_Credit_Ledger_Det(CompCode,LocCode,EL_Year,EmpNo,Trans_Type,Trans_Date,Trans_Date_Str,Add_Days,Minus_Days) Values('" + SessionCcode + "',";
                        SSQL = SSQL + " '" + SessionLcode + "','" + Year + "','" + MachineID + "','Leave',Convert(Datetime,'" + txtFromDate.Text + "',103),";
                        SSQL = SSQL + " '" + txtFromDate.Text + "','0','" + txtTaken.Text + "')";
                        objdata.RptEmployeeMultipleDetails(SSQL);
                    }
                }

                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('The Leave Details Applied Successfully')", true);

                Load_Data_EmpDet();
                btnLvCancel_Click(sender, e);
            }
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
        Panel_Leave_Balance.Visible = false;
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
                SSQL = SSQL + " '" + txtPermissionApplied.Text + "','" + txtPerm_Reason.Text + "')";
                objdata.RptEmployeeMultipleDetails(SSQL);

                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('The Permission Details Applied Successfully')", true);

                Load_permissiondata();
                btnCancelPermission_Click(sender, e);
            }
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
                txttolhrs.Text = Final_Hours1;
            }
            else
            {
                txttolhrs.Text = "0";
            }
            //}
            //else
            //{
            //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('On Duty Not Allowed For More than Time Limit')", true);
            //    txtODTTime.SelectedIndex = 0;
            //    txttolhrs.Text = "0";
            //}
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('Invalid Input')", true);
            txttolhrs.Text = "0";
        }
    }

    protected void txtODFTime_SelectedIndexChanged(object sender, EventArgs e)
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
                txttolhrs.Text = Final_Hours1;
            }
            else
            {
                txttolhrs.Text = "0";
            }
            //}
            //else
            //{
            //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('On Duty Not Allowed For More than Time Limit')", true);
            //    txtODTTime.SelectedIndex = 0;
            //    txttolhrs.Text = "0";
            //}
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('Invalid Input')", true);
            txttolhrs.Text = "0";
        }
    }

    protected void btnApplyOD_Click(object sender, EventArgs e)
    {
        txtODapplied.Text = Convert.ToDateTime(DateTime.Now).ToString("dd/MM/yyyy");
        bool ErrFlag = false;
        SSQL = "";
        if (txtoDDatefrom.Text == "" || txtODDateTo.Text == "")
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('Please Select the date Properly')", true);
            ErrFlag = true;
        }
        if (txtFromArea.Text == "" || txtToArea.Text == "")
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('Please Enter the Area Details')", true);
            ErrFlag = true;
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

                SSQL = "";
                SSQL = "Insert into OnDuty_Mst (CompCode,LocCode,TokenNo,EmpName,ONDutyFromDate,ONDutyToDate,Days,FromArea,ToArea,Reason,Status,FDate,TDate,Total_hrs,Applied_on,WorkType)";
                SSQL = SSQL + " values('" + SessionCcode + "','" + SessionLcode + "','" + txtEmpCode.Text + "','" + txtEmpName.Text + "'";
                SSQL = SSQL + ",'" + txtoDDatefrom.Text + "' ,'" + txtODDateTo.Text + "','" + txtODdays.Text + "','" + txtFromArea.Text + "','" + txtToArea.Text + "','" + txtODReason.Text + "','0','" + txtODFTime.SelectedItem.Text + "','" + txtODTTime.SelectedItem.Text + "','" + txttolhrs.Text + "','" + txtODapplied.Text + "','" + ddlType.SelectedValue + "')";
                objdata.RptEmployeeMultipleDetails(SSQL);

                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('" + ddlType.SelectedValue + " Applied Successfully')", true);

                Load_OD();
                btnCancelOD_Click(sender, e);
            }
        }
    }

    protected void btnCancelOD_Click(object sender, EventArgs e)
    {
        txtODFTime.ClearSelection(); txtODTTime.ClearSelection(); txttolhrs.Text = "0"; txtFromArea.Text = ""; txtToArea.Text = ""; txtODReason.Text = "";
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
        txtToDate_Changed(sender, e);

    }

    protected void txtODDateTo_OnTextChanged(object sender, EventArgs e)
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
            query = "update Leave_Register_Mst set Cancel_ID='" + txtCancel_Leave_ID.Value + "',Cancel_Reason='" + txtLeave_Cancel_Reason.Text + "',";
            query = query + " LeaveStatus='5' where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Auto_ID='" + txtCancel_Leave_ID.Value + "'";
            objdata.RptEmployeeMultipleDetails(query);
            txtLeave_Cancel_Reason.Text = "";
            txtCancel_Leave_ID.Value = "0";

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
                btnCancel_Approve_Leave.Visible = true;
                txtLeave_Cancel_Reason.Focus();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('You can cancel Current Date Leave only...')", true);
            }
        }
    }
}