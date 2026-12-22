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
using System.IO;

using Payroll;
using Payroll.Data;
using Payroll.Configuration;


using Altius.BusinessAccessLayer.BALDataAccess;


public partial class HR_Reports_HR_RptAttendanceView : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();
    string SessionAdmin;
    string Stafflabour;
    string SessionCcode;
    string SessionLcode;
    string SessionUserType;
    string SessionUserName;
    string SessionUserID;
    string SessionRights;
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
        SessionRights = "";// Session["Rights"].ToString();
        SessionUserType = Session["Isadmin"].ToString();
        if (!IsPostBack)
        {
            Load_TokenNo();
            Load_EmpNo_Det();
        }
    }

    private void Load_TokenNo()
    {
        SSQL = "";
        SSQL = "select * from Employee_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
        DataTable dt_ = new DataTable();
        dt_ = objdata.RptEmployeeMultipleDetails(SSQL);
        if (dt_.Rows.Count > 0)
        {
            ddlMachineID.DataSource = dt_;
            ddlMachineID.DataTextField = "MachineID";
            ddlMachineID.DataValueField = "ExistingCode";
            ddlMachineID.DataBind();
            ddlMachineID.Items.Insert(0, new ListItem("-Select-", "-Select-", true));

            ddlTkno.DataSource = dt_;
            ddlTkno.DataTextField = "ExistingCode";
            ddlTkno.DataValueField = "MachineID";
            ddlTkno.DataBind();
            ddlTkno.Items.Insert(0, new ListItem("-Select-", "-Select-", true));
        }
    }

    protected void ddlMachineID_SelectedIndexChanged(object sender, EventArgs e)
    {
        Load_Employee_Data("MachineID");
    }

    private void Load_Employee_Data(string Base)
    {
        SSQL = "";
        SSQL = "Select * from Employee_mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
        if (Base == "MachineID")
        {
            SSQL = SSQL + " and MachineID='" + ddlMachineID.SelectedValue + "'";
            ddlTkno.SelectedValue = ddlMachineID.SelectedItem.Text;
        }
        if (Base == "TokenNo")
        {
            SSQL = SSQL + " and ExistingCode='" + ddlTkno.SelectedValue + "'";
            ddlMachineID.SelectedValue = ddlTkno.SelectedItem.Text;
        }

        DataTable dt = new DataTable();
        dt = objdata.RptEmployeeMultipleDetails(SSQL);
        if (dt.Rows.Count > 0)
        {
            txtEmpName.Text = dt.Rows[0]["FirstName"].ToString();
        }
    }
    protected void ddlTkno_SelectedIndexChanged(object sender, EventArgs e)
    {
        Load_Employee_Data("TokenNo");
    }

    protected void btnAttnReport_Click1(object sender, EventArgs e)
    {
        bool ErrFlag = false;

        if (ddlMachineID.SelectedValue == "-Select-" || ddlTkno.SelectedValue == "-Select-")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('Please Select the Machine ID or Token Numnber');", true);
        }
        if (txtFromdate.Text == "" || txtToDate.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('Please Enter the From Date and ToDate Properly');", true);
        }
        if (!ErrFlag)
        {
            GetAttendance(txtFromdate.Text, txtToDate.Text);
            //SSQL = "";
            //SSQL = "Select Attn_Date_Str as Date,Shift,TimeIn ,TimeOUT ,LateIn,EarlyOUT,Total_Hrs1 as TotalHrs,OT_Hrs as OT_Hrs,CASE when Shift='Leave' then 'Leave' when Present='1' then 'Present' when Present='0.5' then 'Half Present' else 'Absent' end as Status";
            //SSQL = SSQL + " , case when Shift='Leave' then 'Leave' when Wh_Present_Count='1.0' then 'WH/X' when Wh_Present_Count='0.5' then 'WH/H' else 'WH' end as WeekOff from LogTime_Days where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and MachineID='" + ddlMachineID.SelectedItem.Text + "'";
            //SSQL = SSQL + " and Convert(date,Attn_Date,103)>=Convert(Date,'" + txtFromdate.Text + "',103) and Convert(date,Attn_Date,103)<=Convert(date,'" + txtToDate.Text + "',103) order by Attn_Date";

            //DataTable AttenDt = new DataTable();
            //AttenDt = objdata.RptEmployeeMultipleDetails(SSQL);

            //Repeater1.DataSource = AttenDt;
            //Repeater1.DataBind();
        }
    }

    private void GetAttendance(string from, string To)
    {

        DataTable AutoDataTable = new DataTable();
        DataTable DT = new DataTable();

        AutoDataTable.Columns.Add("Sno");
        AutoDataTable.Columns.Add("Days");
        AutoDataTable.Columns.Add("Hrs");
        AutoDataTable.Columns.Add("Date");
        AutoDataTable.Columns.Add("Shift");
        AutoDataTable.Columns.Add("IN");
        AutoDataTable.Columns.Add("LunchIN");
        AutoDataTable.Columns.Add("LunchOut");
        AutoDataTable.Columns.Add("OUT");
        AutoDataTable.Columns.Add("LateHrs");
        AutoDataTable.Columns.Add("EarlyOut");
        AutoDataTable.Columns.Add("TotalHrs");
        AutoDataTable.Columns.Add("OTApproval");
        AutoDataTable.Columns.Add("Status");



        string[] Time;
        string LateHrs = "";
        string LateOutHrs = "";
        string TotHrs = "";
        string Hrs = "";
        string EarlyOut = "";
        decimal LateTime;
        string FromDate = txtFromdate.Text;
        string ToDate = txtToDate.Text;
        string FromLunchIN = FromDate + " 13:30";
        string ToLunchIN = FromDate + " 15:00";
        string FromLunchOUT = FromDate + " 14:00";
        string TOLunchOUT = FromDate + " 16:00";
        string LunchIN = "";
        string LunchOUT = "";
        string ODDay = "";
        string ODTime = "";
        string Present = "";
        string OT_Approval = "";
        string Leave = "";
        DataTable OD_P = new DataTable();
        DataTable PP_P = new DataTable();
        DataTable DT_L = new DataTable();

        DataTable dt = new DataTable();
        if (txtFromdate.Text != "" && txtToDate.Text != "")
        {
            SSQL = "";
            SSQL = "Select LateIN,EarlyOUT,'' as LunchIn,'' as LunchOut,A.ExistingCode as TokenNo,format(convert(datetime2,Attn_Date_Str,103),'dddd') AS Days, A.TimeIn,B.ShiftType,A.Present, " +
                " Case when A.Present='0.0' then 'Absent' " +
                " when A.Present='0.5' then 'Half Day' when A.Present='1.0' then 'Present' End as Status,A.Total_Hrs1 as TotalHrs, " +
                "A.Attn_Date_Str as Date, A.TimeIN as [IN]," +
                " A.TimeOUT as [OUT],B.MachineID_Encrypt  from LogTime_Days A inner Join Employee_Mst B On A.MachineID=B.MachineID " +
                "and A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.MachineID='" + ddlMachineID.SelectedValue + "' ";
            SSQL = SSQL + " and Convert(datetime,A.Attn_Date,103)>=Convert(datetime,'" + txtFromdate.Text + "',103) " +
                "and Convert(datetime,A.Attn_Date,103)<=Convert(datetime,'" + txtToDate.Text + "',103) order by Date ASC ";

            //SSQL= SSQL + "inner Join LogTime_IN C on C.MachineID = B.MachineID_Encrypt and C.CompCode = '" + SessionCcode + "' and C.LocCode = '" + SessionLcode + "' and B.MachineID = '" + Session["EmpCode"].ToString() + "' And C.TimeIN >= Convert(datetime,'" + FromLunchOUT + "', 103) And C.TimeIN <= Convert(datetime, '" + TOLunchOUT + "', 103)";

            //SSQL = SSQL + "inner Join LogTime_Out D on D.MachineID= B.MachineID_Encrypt and D.CompCode='" + SessionCcode + "'and D.LocCode='" + SessionLcode + "' and B.MachineID='" + Session["EmpCode"].ToString() + "' And D.TimeOUT >=Convert(datetime,'" + FromLunchIN + "',103) And D.TimeOUT <=Convert(datetime,'" + ToLunchIN + "',103)";

            //SSQL = SSQL + " Select A.TimeIN [LunchIn] from LogTime_IN A inner join Employee_Mst B on " +
            //    "A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.MachineID='" + Session["EmpCode"].ToString() + "'" +
            //    " And A.TimeIN >=Convert(datetime,'" + FromLunchOUT + "',103) And A.TimeIN <=Convert(datetime,'" + TOLunchOUT + "',103) Union";

            //SSQL = SSQL + " Select A.TimeOUT[Lunchout] from LogTime_Out A inner join Employee_Mst B on " +
            //   "A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.MachineID='" + Session["EmpCode"].ToString() + "'" +
            //   " And A.TimeOUT >=Convert(datetime,'" + FromLunchIN + "',103) And A.TimeOUT <=Convert(datetime,'" + ToLunchIN + "',103)";


            dt = objdata.RptEmployeeMultipleDetails(SSQL);

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                LunchIN = dt.Rows[i]["LunchIn"].ToString();
                LunchOUT = dt.Rows[i]["LunchOut"].ToString();
                LateHrs = dt.Rows[i]["LateIN"].ToString();
                EarlyOut = dt.Rows[i]["EarlyOUT"].ToString();
                Present = dt.Rows[i]["Present"].ToString();


                string H_type = "";

                //if (LateHrs != "")
                //{
                //    LateHrs = LateHrs.Substring(0, 5);
                //    LateHrs = LateHrs.Replace(':', '.');
                //    //LateTime = LateHrs;
                //}
                //else
                //{
                //    LateHrs = "";

                //}


                //string TimeIn = "09.00";
                //string eArly_Out_Time = "06:30";
                //SSQL = "Select * from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ShiftDesc='" + dt.Rows[i]["ShiftType"].ToString() + "'";
                //DataTable DT_SH = new DataTable();
                //DT_SH = objdata.RptEmployeeMultipleDetails(SSQL);
                //if (DT_SH.Rows.Count != 0)
                //{
                //    TimeIn = DT_SH.Rows[0]["StartTime"].ToString().Replace(':','.');                    
                //    if (dt.Rows[i]["ShiftType"].ToString()== "GENERAL") { eArly_Out_Time = "06.30"; }
                //    if (dt.Rows[i]["ShiftType"].ToString() == "SHIFT1") { eArly_Out_Time = "02.30"; }
                //    if (dt.Rows[i]["ShiftType"].ToString() == "SHIFT2") { eArly_Out_Time = "10.30"; }
                //    if (dt.Rows[i]["ShiftType"].ToString() == "SHIFT3") { eArly_Out_Time = "06.30"; }
                //}
                //if (LateHrs != "")
                //{
                //    if (Convert.ToDecimal(LateHrs.ToString()) > Convert.ToDecimal(TimeIn.ToString()))
                //    {
                //        TotHrs = (Convert.ToDecimal(LateHrs) - Convert.ToDecimal("09.00")).ToString();
                //    }
                //    else
                //    {
                //        TotHrs = "0";
                //    }
                //}
                //else
                //{
                //    TotHrs = "0";
                //}

                DataTable OTM = new DataTable();
                SSQL = "";
                SSQL = "Select OTHrs,case when Status='0' then 'Pending' when Status='1' then '1st Level Approved' ";
                SSQL = SSQL + " when Status='2' then '2nd Level Approved' when Status='3' then '3rd Level Approved' End OT_Approval from OTHours ";
                SSQL = SSQL + " where CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "' and TokenNo='" + dt.Rows[i]["TokenNo"].ToString() + "' and Trandate='" + dt.Rows[i]["Date"].ToString() + "'";
                OTM = objdata.RptEmployeeMultipleDetails(SSQL);

                if (OTM.Rows.Count > 0)
                {
                    OT_Approval = OTM.Rows[0]["OT_Approval"].ToString();
                }
                else
                {
                    OT_Approval = "-";
                }

                SSQL = "";
                SSQL = "Select OTHrs from OTHours where CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "' and TokenNo='" + dt.Rows[i]["TokenNo"].ToString() + "' and Trandate='" + dt.Rows[i]["Date"].ToString() + "'";
                DT = objdata.RptEmployeeMultipleDetails(SSQL);
                if (DT.Rows.Count > 0)
                {
                    Hrs = DT.Rows[0]["OTHrs"].ToString();
                }
                else
                {
                    Hrs = "0";
                }

                //Get Lunch IN Query
                SSQL = "Select Convert(Time,TimeIN,103) as TimeIN from LogTime_IN where CompCOde='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And MachineID='" + dt.Rows[i]["MachineID_Encrypt"].ToString() + "'";
                SSQL = SSQL + " And TimeIN >= '" + Convert.ToDateTime(dt.Rows[i]["Date"].ToString()).ToString("yyyy-MM-dd") + " 12:00" + "'";
                SSQL = SSQL + " And TimeIN <= '" + Convert.ToDateTime(dt.Rows[i]["Date"].ToString()).ToString("yyyy-MM-dd") + " 15:00" + "'";
                DT = objdata.RptEmployeeMultipleDetails(SSQL);
                if (DT.Rows.Count != 0)
                {
                    LunchIN = Convert.ToDateTime(DT.Rows[0]["TimeIN"].ToString()).ToString("hh:mm tt");
                }
                else
                {
                    LunchIN = "";
                }

                //Get Lunch OUT Query
                SSQL = "Select Convert(Time,TimeOUT,103) as TimeOUT  from LogTime_OUT where CompCOde='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And MachineID='" + dt.Rows[i]["MachineID_Encrypt"].ToString() + "'";
                SSQL = SSQL + " And TimeOUT >= '" + Convert.ToDateTime(dt.Rows[i]["Date"].ToString()).ToString("yyyy-MM-dd") + " 12:00" + "'";
                SSQL = SSQL + " And TimeOUT <= '" + Convert.ToDateTime(dt.Rows[i]["Date"].ToString()).ToString("yyyy-MM-dd") + " 15:00" + "'";
                DT = objdata.RptEmployeeMultipleDetails(SSQL);
                if (DT.Rows.Count != 0)
                {
                    LunchOUT = Convert.ToDateTime(DT.Rows[0]["TimeOUT"].ToString()).ToString("hh:mm tt");
                }
                else
                {
                    LunchOUT = "";
                }

                AutoDataTable.NewRow();
                AutoDataTable.Rows.Add();

                AutoDataTable.Rows[AutoDataTable.Rows.Count - 1]["Sno"] = AutoDataTable.Rows.Count;
                AutoDataTable.Rows[AutoDataTable.Rows.Count - 1]["Days"] = dt.Rows[i]["Days"].ToString();
                AutoDataTable.Rows[AutoDataTable.Rows.Count - 1]["Date"] = dt.Rows[i]["Date"].ToString();
                AutoDataTable.Rows[AutoDataTable.Rows.Count - 1]["Shift"] = dt.Rows[i]["ShiftType"].ToString();
                AutoDataTable.Rows[AutoDataTable.Rows.Count - 1]["IN"] = dt.Rows[i]["IN"].ToString();
                AutoDataTable.Rows[AutoDataTable.Rows.Count - 1]["LunchIn"] = LunchOUT; //dt.Rows[i]["LunchIn"].ToString();
                AutoDataTable.Rows[AutoDataTable.Rows.Count - 1]["LunchOut"] = LunchIN;// dt.Rows[i]["LunchOut"].ToString();
                AutoDataTable.Rows[AutoDataTable.Rows.Count - 1]["OUT"] = dt.Rows[i]["OUT"].ToString();
                AutoDataTable.Rows[AutoDataTable.Rows.Count - 1]["LateHrs"] = LateHrs;
                AutoDataTable.Rows[AutoDataTable.Rows.Count - 1]["TotalHrs"] = dt.Rows[i]["TotalHrs"].ToString();
                AutoDataTable.Rows[AutoDataTable.Rows.Count - 1]["OTApproval"] = OT_Approval;
                AutoDataTable.Rows[AutoDataTable.Rows.Count - 1]["EarlyOut"] = EarlyOut;
                AutoDataTable.Rows[AutoDataTable.Rows.Count - 1]["Hrs"] = Hrs;

                //status Column get in logtime_days
                DataTable DT_Stat = new DataTable();
                SSQL = "Select Attn_Status from Logtime_Days where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' And MachineID='" + dt.Rows[i]["TokenNo"].ToString() + "'";
                SSQL = SSQL + " and Convert(datetime,Attn_Date,103)=Convert(datetime,'" + dt.Rows[i]["Date"].ToString() + "',103)";
                DT_Stat = objdata.RptEmployeeMultipleDetails(SSQL);
                if (DT_Stat.Rows.Count !=0)
                {
                    AutoDataTable.Rows[AutoDataTable.Rows.Count - 1]["Status"] = DT_Stat.Rows[0]["Attn_Status"].ToString();
                }
                else
                {
                    AutoDataTable.Rows[AutoDataTable.Rows.Count - 1]["Status"] = "";
                }

                
                

            }

            if (dt.Rows.Count <= 0)
            {

                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('No Records Found')", true);
            }
            Repeater1.DataSource = AutoDataTable;
            Repeater1.DataBind();

            ViewState["ItemTable"] = Repeater1.DataSource;
        }
    }

    protected void txtEmp_No_Search_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlMachineID.SelectedValue = txtEmp_No_Search.SelectedValue;
        ddlMachineID_SelectedIndexChanged(sender, e);
    }

    private void Load_EmpNo_Det()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        txtEmp_No_Search.Items.Clear();
        query = "Select ExistingCode +'->'+ FirstName As EmpName,ExistingCode as EmpNo From Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' Order by ExistingCode Asc";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        txtEmp_No_Search.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["EmpNo"] = "-Select-";
        dr["EmpName"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        txtEmp_No_Search.DataTextField = "EmpName";
        txtEmp_No_Search.DataValueField = "EmpNo";
        txtEmp_No_Search.DataBind();


    }
}