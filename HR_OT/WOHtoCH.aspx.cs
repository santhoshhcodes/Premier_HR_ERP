using System;
using System.Collections.Generic;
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
using System.Net.Mail;

public partial class WOHtoCH : System.Web.UI.Page
{
    System.Web.UI.WebControls.DataGrid grid =
                  new System.Web.UI.WebControls.DataGrid();
    BALDataAccess objdata = new BALDataAccess();
    TransactionNoGenerate CommonClass_Function = new TransactionNoGenerate();

    string SSQL = "";
    DataTable AutoDTable = new DataTable();
    DataTable mEmployeeDT = new DataTable();
    DataTable MEmployeeDS = new DataTable();
    DateTime date1;
    DateTime Date2 = new DateTime();
    int intK;
    string FromDate;
    string ToDate;
    string Date_Value_Str;
    string Date_value_str1;
    string[] Time_Minus_Value_Check;
    string WagesType;
    double leaveCount;
    string SessionUserType;
    string Division;
    string Status;
    double Final_Count;
    string TokenNo;

    string SessionCcode;
    string SessionLcode;
    string SessionUserID;
    string SessionUserName;
    string SessionQuotationNo;
    string SessionFinYearCode;
    string SessionFinYearVal;
    string CmpName = "";
    string Cmpaddress = "";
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
        //SessionFinYearCode = Session["FinYearCode"].ToString();
        // SessionFinYearVal = Session["FinYear"].ToString();

        if (!IsPostBack)
        {
            Page.Title = "PRECOT HR::WOH Approval";

            Load_Department();
            Load_SubSection();
            Initial_Data_Referesh();
            txtDate.Text = DateTime.Now.ToString("01/MM/yyyy");
            txtToDate.Text = DateTime.Now.ToString("dd/MM/yyyy");

            if (SessionUserType != "System Admin")
            {
                txtDept_Select.Enabled = false;
                string SSQL = "";
                DataTable DT_Check = new DataTable();

                SSQL = " Select deptname from employee_mst where Empno='" + SessionUserID + "'and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
                DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                if (DT_Check.Rows.Count > 0)
                {
                    txtDept_Select.SelectedItem.Text = DT_Check.Rows[0]["deptname"].ToString();
                }
            }

        }
    }
    private void Load_SubSection()
    {
        string SSQL = "";
        DataTable DT_Check = new DataTable();
        SSQL = "";
        SSQL = "Select * from MstSubSection where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
        ddlSubSection.DataSource = objdata.RptEmployeeMultipleDetails(SSQL);
        ddlSubSection.DataTextField = "SubSection";
        ddlSubSection.DataValueField = "Auto_ID";
        ddlSubSection.DataBind();
        ddlSubSection.Items.Insert(0, new ListItem("-Select-", "-Select-", true));

    }

    private void Initial_Data_Referesh()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add(new DataColumn("EmpName", typeof(string)));
        dt.Columns.Add(new DataColumn("EmpNo", typeof(string)));
        dt.Columns.Add(new DataColumn("FromDate", typeof(string)));
        dt.Columns.Add(new DataColumn("ToDate", typeof(string)));
        dt.Columns.Add(new DataColumn("Days", typeof(string)));
        dt.Columns.Add(new DataColumn("LeaveType", typeof(string)));
        dt.Columns.Add(new DataColumn("Reason", typeof(string)));
        dt.Columns.Add(new DataColumn("AppliedOn", typeof(string)));
        //dt.Columns.Add(new DataColumn("LeaveType", typeof(string)));
        Repeater1.DataSource = dt;
        Repeater1.DataBind();
        ViewState["ItemTable"] = Repeater1.DataSource;

        //dt = Repeater1.DataSource;
    }
    private void Load_Data()
    {
        string SSQL = "";
        DataTable DT_Check = new DataTable();

        SSQL = " Select WorkType[LeaveType],a.FDate,a.TDate,a.Applied_on[AppliedOn],a.Auto_id,a.EmpName,a.TokenNo as EmpNo,a.OnDutyFromDate as FromDate,a.OnDutyToDate as ToDate,a.Reason,a.Days from OnDuty_Mst a inner join employee_mst b on a.TokenNo=b.empno";
        SSQL = SSQL + " and a.CompCode=b.CompCode and a.LocCode=b.LocCode  where (b.Report_Person_ID = '" + SessionUserID + "' or b.Report_Person_ID1 = '" + SessionUserID + "')";
        SSQL = SSQL + " and Status='0' and a.CompCode='" + SessionCcode + "' and a.LocCode='" + SessionLcode + "' And A.Worktype='Work on Holiday'";
        SSQL = SSQL + " And Convert(Datetime,a.OnDutyFromDate,103) >=Convert(Datetime,'" + txtDate.Text + "',103) And Convert(Datetime,a.OnDutyFromDate,103) <=Convert(Datetime,'" + txtToDate.Text + "',103) order by Applied_on ASC ";
        DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
        Repeater1.DataSource = DT_Check;
        Repeater1.DataBind();
        ViewState["ItemTable"] = Repeater1.DataSource;


    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        string SSQL = "";
        DataTable DT_Check = new DataTable();
        bool ErrFlag = false;

        if (txtDate.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You have to Select the Date..');", true);

        }

        if (txtDept_Select.SelectedValue == "-Select-")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You have to Select the Department Name..');", true);

        }
        //DateTime dtime = Convert.ToDateTime(txtDate.Text.ToString());
        Load_Data();
    }

    protected void GridApprovalClick(object sender, CommandEventArgs e)
    {
        string SSQL = "";
        DataTable DT_Check = new DataTable();
        bool ErrFlag = false;

        string OTid = e.CommandArgument.ToString();

        //User Rights Check End

        SSQL = "Update OTHours set Status='3' where id='" + OTid + "' And Lcode='" + SessionLcode + "' And CCode='" + SessionCcode + "'";
        DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
        // Mail_Sendting_Single_Employee(OTid);

        if (!ErrFlag)
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('OTHours Approved Successfully..');", true);
            Load_Data();
        }

    }
    protected void GridconvertClick(object sender, CommandEventArgs e)
    {
        string SSQL = "";
        DataTable DT_Check = new DataTable();
        bool ErrFlag = false;

        string OTid = e.CommandName.ToString();

        //User Rights Check End

        SSQL = "Update OnDuty_Mst set Status ='3' where Auto_ID='" + OTid + "' And Loccode='" + SessionLcode + "' And CompCode='" + SessionCcode + "'";
        objdata.RptEmployeeMultipleDetails(SSQL);

        SSQL = "select ONDutyFromDate[TranDate],TokenNo,Days from OnDuty_Mst where Auto_ID='" + OTid + "' and Status='3' and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
        DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);

        if (DT_Check.Rows.Count > 0)
        {
            string Year = DT_Check.Rows[0]["TranDate"].ToString();
            string Days = DT_Check.Rows[0]["Days"].ToString();
            string YR = Year.Substring(6, 4);
            SSQL = "Insert into CF_Credit_Days_Mst(EmpNo,EL_Days,EL_Year,LocCode,CompCode,TransDate)";
            SSQL = SSQL + "values ('" + DT_Check.Rows[0]["TokenNo"].ToString() + "','" + Days + "','" + YR + "','" + SessionLcode + "','" + SessionCcode + "','" + Convert.ToDateTime(DT_Check.Rows[0]["TranDate"]).ToString("dd/MM/yyyy") + "')";
            objdata.RptEmployeeMultipleDetails(SSQL);

            SSQL = "Insert Into CF_Credit_Ledger_Det(CompCode,LocCode,EL_Year,EmpNo,Trans_Type,Trans_Date,Trans_Date_Str,Add_Days,Minus_Days,Reason)";
            SSQL = SSQL + "values('" + SessionCcode + "','" + SessionLcode + "','" + YR + "','" + DT_Check.Rows[0]["TokenNo"].ToString() + "','Opening','" + Convert.ToDateTime(DT_Check.Rows[0]["TranDate"]).ToString("MMM d yyyy hh:mm tt") + "','" + Convert.ToDateTime(DT_Check.Rows[0]["TranDate"]).ToString("dd/MM/yyyy") + "','" + Days + "','0.00','Work on Holiday')";
            objdata.RptEmployeeMultipleDetails(SSQL);

        }


        if (!ErrFlag)
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('WOH Convert to CH Successfully..');", true);
            Load_Data();
        }

    }

    private void Load_Department()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        txtDept_Select.Items.Clear();
        query = "Select *from Department_Mst";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        txtDept_Select.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["DeptCode"] = "0";
        dr["DeptName"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        txtDept_Select.DataTextField = "DeptName";
        txtDept_Select.DataValueField = "DeptCode";
        txtDept_Select.DataBind();
    }
    protected void GridDeleteClick(object sender, CommandEventArgs e)
    {
        string SSQL = "";
        DataTable DT_Check = new DataTable();
        bool ErrFlag = false;

        string OTid = e.CommandName.ToString();

        //User Rights Check End

        SSQL = "Update OnDuty_Mst set Status='4' where Auto_id='" + OTid + "' And Loccode='" + SessionLcode + "' And CompCode='" + SessionCcode + "'";
        DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
        // Mail_Sendting_Single_Employee(OTid); 
        if (!ErrFlag)
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('WOH Rejected Successfully..');", true);
            Load_Data();
        }
    }
    protected void GridEditClick(object sender, CommandEventArgs e)
    {
        string SSQL = "";
        DataTable DT_Check = new DataTable();
        bool ErrFlag = false;
        txtOTHours.Enabled = true;
        Button1.Enabled = true;

        string OTid = e.CommandName.ToString();

        //User Rights Check End

        SSQL = "Select id,OTHrs from OnDuty_Mst where Auto_id='" + OTid + "' And Lcode='" + SessionLcode + "' And CCode='" + SessionCcode + "'";
        DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
        if (DT_Check.Rows.Count != 0)
        {
            txtOTHours.Text = DT_Check.Rows[0]["OTHrs"].ToString();
            Othrs.Value = DT_Check.Rows[0]["id"].ToString();
        }

    }
    protected void btnAdd_Click(object sender, EventArgs e)
    {
        string SSQL = "";
        DataTable DT_Check = new DataTable();
        bool ErrFlag = false;

        //string OTid = e.CommandName.ToString();

        //User Rights Check End

        SSQL = "Update OnDuty_Mst set OTHrs='" + txtOTHours.Text + "' where id='" + Othrs.Value + "' And Lcode='" + SessionLcode + "' And CCode='" + SessionCcode + "'";
        DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
        Load_Data();
        txtOTHours.Text = "";
        txtOTHours.Enabled = false;
        Button1.Enabled = false;
    }
    private void Get_OTApprove_REPORT()
    {
        bool ErrFlag = false;
        string Employee_Table = "";
        string SSQL = "";


        SSQL = " Select  Empname as EmployeeName,Dept as Department,SubSection, TokenNo as TokenNo, InTime, OutTime, isnull(Sum(cast(OTHrs as decimal(18,2))),0) as OTHrs,TranDate as Date from OTHours where trandate = '" + txtDate.Text + "' and status = '3' and CCode = '" + SessionCcode + "' and LCode = '" + SessionLcode + "'";
        SSQL = SSQL + " group by Empname,Dept,SubSection,TokenNo,InTime,OutTime,OTHrs,TranDate ";
        DataTable dt_ = new DataTable();
        dt_ = objdata.RptEmployeeMultipleDetails(SSQL);
        if (dt_.Rows.Count > 0)
        {
            DataTable dt_Cat = new DataTable();
            SSQL = "";
            SSQL = SSQL + "Select Cname,Location,Address1,Address2,Location,Pincode from AdminRights where Ccode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
            //dt = objdata.RptEmployeeMultipleDetails(SSQL);
            dt_Cat = objdata.RptEmployeeMultipleDetails(SSQL);

            if (dt_Cat.Rows.Count > 0)
            {
                CmpName = dt_Cat.Rows[0]["Cname"].ToString();
                Cmpaddress = (dt_Cat.Rows[0]["Location"].ToString());
            }

            grid.DataSource = dt_;
            grid.DataBind();
            string attachment = "attachment;filename=OnDuty_Mst.xls";
            Response.ClearContent();
            Response.AddHeader("content-disposition", attachment);
            Response.ContentType = "application/ms-excel";
            grid.HeaderStyle.Font.Bold = true;
            System.IO.StringWriter stw = new System.IO.StringWriter();
            HtmlTextWriter htextw = new HtmlTextWriter(stw);
            grid.RenderControl(htextw);
            Response.Write("<table>");
            Response.Write("<tr Font-Bold='true' align='center'>");
            Response.Write("<td colspan='5'>");
            Response.Write("<a style=\"font-weight:bold\">" + CmpName + "</a>");
            Response.Write("--");
            Response.Write("<a style=\"font-weight:bold\">" + Cmpaddress + "</a>");
            Response.Write("</td>");
            Response.Write("</tr>");
            Response.Write("<tr Font-Bold='true' align='center'>");
            Response.Write("<td colspan='5'>");
            Response.Write("<a style=\"font-weight:bold\">OT Hours Report--" + dt_.Rows[0]["Date"] + "</a>");

            Response.Write("</td>");
            Response.Write("</tr>");

            Response.Write("</table>");
            Response.Write(stw.ToString());
            Response.End();
            Response.Clear();
        }
        else
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('No Records Found');", true);
        }
    }
    protected void btnView_Click(object sender, EventArgs e)
    {

        Get_OTApprove_REPORT();
    }

    protected void btnDayBetween_Click(object sender, EventArgs e)
    {

        string TableName = "";

        if (Status == "Pending")
        {
            TableName = "Employee_Mst_New_Emp";
        }

        else
        {
            TableName = "Employee_Mst";
        }

        double Total_Time_get;
        DataTable dt = new DataTable();
        DataTable dt1 = new DataTable();
        DataTable mLocalDS = new DataTable();

        AutoDTable.Columns.Add("SNo");
        AutoDTable.Columns.Add("DeptName");
        AutoDTable.Columns.Add("MachineID");
        AutoDTable.Columns.Add("ExistingCode");
        AutoDTable.Columns.Add("FirstName");

        date1 = Convert.ToDateTime(txtDate.Text);
        string dat = txtToDate.Text;
        Date2 = Convert.ToDateTime(dat);

        DateTime Query_Date_Check = new DateTime();
        DateTime DOJ_Date_Check_Emp = new DateTime();

        int daycount = (int)((Date2 - date1).TotalDays);
        int daysAdded = 0;
        string Query_header = "";
        string Query_Pivot = "";
        while (daycount >= 0)
        {
            DateTime dayy = Convert.ToDateTime(date1.AddDays(daysAdded).ToShortDateString());
            //string day1=string.Format("{MM/dd/yyyy}",date1.AddDays(daysAdded));

            AutoDTable.Columns.Add(Convert.ToString(dayy.Day.ToString()));

            if (daysAdded == 0)
            {
                Query_header = "isnull([" + dayy.Day.ToString() + "],'A') as [" + dayy.Day.ToString() + "]";
                Query_Pivot = "[" + dayy.Day.ToString() + "]";
            }
            else
            {
                Query_header = Query_header + ",isnull([" + dayy.Day.ToString() + "],'A') as [" + dayy.Day.ToString() + "]";
                Query_Pivot = Query_Pivot + ",[" + dayy.Day.ToString() + "]";
            }
            daycount -= 1;
            daysAdded += 1;
        }

        AutoDTable.Columns.Add("Total_Hours");

        string query = "";

        query = "Select DeptName,MachineID,ExistingCode,FirstName,DOJ,WeekOff," + Query_header + " from ( ";
        query = query + " Select EM.DeptName,EM.MachineID,EM.ExistingCode,EM.FirstName,EM.DOJ,EM.WeekOff,DATENAME(dd, Attn_Date) as Day_V, ";
        query = query + " (Case when EM.DOJ > LD.Attn_Date then '' when Datename(weekday,LD.Attn_Date)=EM.WeekOff then (CASE WHEN LD.Present = 1.0 THEN '0' WHEN LD.Present = 0.5 THEN '0' else '0' End) ";
        query = query + " else (CASE WHEN LD.Present = 1.0 THEN '0' WHEN LD.Present = 0.5 THEN '0' else '0' End) end) as Presents ";
        query = query + " from LogTime_Days LD inner join " + TableName + " EM on EM.LocCode=LD.LocCode And EM.CompCode=LD.CompCode And EM.ExistingCode=LD.ExistingCode ";
        query = query + " where LD.LocCode='" + SessionLcode + "' ";
        query = query + " And CONVERT(datetime,LD.Attn_Date,103) >= CONVERT(datetime,'" + txtDate.Text + "',103) ";
        query = query + " And CONVERT(datetime,LD.Attn_Date,103) <= CONVERT(datetime,'" + txtToDate.Text + "',103) ";
        if (TokenNo != "")
        {
            //query = query + " And LD.ExistingCode='" + TokenNo + "' And EM.ExistingCode='" + TokenNo + "'";
        }
        if (WagesType != "-Select-")
        {
            //query = query + " And EM.Wages='" + WagesType + "'";
            //query = query + " And LD.Wages='" + WagesType + "'";
        }
        if (Division != "-Select-")
        {
            //query = query + " And EM.Division = '" + Division + "'";
        }
        query = query + " And EM.LocCode='" + SessionLcode + "') as CV ";
        query = query + " pivot (max (Presents) for Day_V in (" + Query_Pivot + ")) as AvgIncomePerDay ";
        query = query + " order by ExistingCode Asc";
        dt = objdata.RptEmployeeMultipleDetails(query);



        //NFH Check End

        for (int i = 0; i < dt.Rows.Count; i++)
        {

            AutoDTable.NewRow();
            AutoDTable.Rows.Add();

            string MachineID = dt.Rows[i]["MachineID"].ToString();
            int DT_Row = AutoDTable.Rows.Count - 1;
            AutoDTable.Rows[DT_Row]["SNo"] = (Convert.ToDecimal(i) + Convert.ToDecimal(1)).ToString();
            AutoDTable.Rows[DT_Row]["DeptName"] = dt.Rows[i]["DeptName"].ToString();
            AutoDTable.Rows[DT_Row]["MachineID"] = dt.Rows[i]["MachineID"].ToString();
            AutoDTable.Rows[DT_Row]["ExistingCode"] = dt.Rows[i]["ExistingCode"].ToString();
            AutoDTable.Rows[DT_Row]["FirstName"] = dt.Rows[i]["FirstName"].ToString();

            string Emp_WH = dt.Rows[i]["WeekOff"].ToString();
            string DOJ_Date_Str = "";
            if (dt.Rows[i]["DOJ"].ToString() != "")
            {
                DOJ_Date_Str = dt.Rows[i]["DOJ"].ToString();
            }
            else
            {
                DOJ_Date_Str = "";
            }

            daycount = (int)((Date2 - date1).TotalDays);
            daysAdded = 0;

            while (daycount >= 0)
            {
                DateTime dayy = Convert.ToDateTime(date1.AddDays(daysAdded).ToShortDateString());
                if (DOJ_Date_Str != "")
                {
                    Query_Date_Check = Convert.ToDateTime(dayy.Date.ToString());
                    DOJ_Date_Check_Emp = Convert.ToDateTime(DOJ_Date_Str.ToString());
                    if (DOJ_Date_Check_Emp <= Query_Date_Check)
                    {
                        //AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString();
                        //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "X") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "X" + "</b></span>"; }
                        //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "H") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:black><b>" + "H" + "</b></span>"; }
                        //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "A")
                        //{
                        // Check Leave,Permission and OD
                        DataTable dt_leave = new DataTable();
                        query = " select * from  OTHours where TokenNo='" + dt.Rows[i]["ExistingCode"] + "' and CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "' and Status='3'";
                        query = query + " And convert(datetime, TranDate,103)=Convert(datetime,'" + dayy + "',103)";
                        dt_leave = objdata.RptEmployeeMultipleDetails(query);
                        if (dt_leave.Rows.Count != 0)
                        {
                            AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + dt_leave.Rows[0]["OTHrs"] + "</b></span>";
                        }
                        else
                        {

                            AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:Black><b>" + "0" + "</b></span>";

                        }
                        //}
                        //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/X") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "WH/X" + "</b></span>"; }
                        //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/H") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "WH/H" + "</b></span>"; }
                        //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/A") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "WH/A" + "</b></span>"; }

                    }
                    else
                    {
                        AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "";
                    }
                }
                else
                {
                    //AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString();
                    //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "X") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "X" + "</b></span>"; }
                    //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "H") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:black><b>" + "H" + "</b></span>"; }
                    //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "A") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "A" + "</b></span>"; }
                    //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/X") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "WH/X" + "</b></span>"; }
                    //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/H") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:green><b>" + "WH/H" + "</b></span>"; }
                    //if (dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString() == "WH/A") { AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = "<span style=color:red><b>" + "WH/A" + "</b></span>"; }
                }

                daycount -= 1;
                daysAdded += 1;
            }
            //Get Total Days
            query = "Select isnull(sum(cast(OTHrs as decimal(18,2))),0) as Total_Hours from OTHours where TokenNo='" + dt.Rows[i]["ExistingCode"].ToString() + "' and CCode='" + SessionCcode + "'";
            query = query + " And LCode='" + SessionLcode + "' and Status='3'";
            query = query + " And CONVERT(datetime,TranDate,103) between CONVERT(datetime,'" + txtDate.Text + "',103) and CONVERT(datetime,'" + txtToDate.Text + "',103) ";
            //query = query + " And CONVERT(datetime,Attn_Date,103) <= CONVERT(datetime,'" + ToDate + "',103) ";
            dt1 = objdata.RptEmployeeMultipleDetails(query);
            if (dt1.Rows.Count != 0)
            {
                AutoDTable.Rows[DT_Row]["Total_Hours"] = dt1.Rows[0]["Total_Hours"].ToString();
            }
            else
            {
                AutoDTable.Rows[DT_Row]["Total_Hours"] = "0";
            }
        }

        if (AutoDTable.Rows.Count != 0)
        {
            grid.DataSource = AutoDTable;
            grid.DataBind();
            string attachment = "attachment;filename=OT DAYS BETWEEN DATES.xls";
            Response.ClearContent();
            Response.AddHeader("content-disposition", attachment);
            Response.ContentType = "application/ms-excel";
            grid.HeaderStyle.Font.Bold = true;
            System.IO.StringWriter stw = new System.IO.StringWriter();
            HtmlTextWriter htextw = new HtmlTextWriter(stw);
            grid.RenderControl(htextw);
            Response.Write("<table>");
            //Response.Write("<tr Font-Bold='true' align='center'>");
            //Response.Write("<td colspan='10'>");
            //Response.Write("<a style=\"font-weight:bold\">" + Session["Ccode"].ToString() + "</a>");
            //Response.Write("--");
            //Response.Write("<a style=\"font-weight:bold\">" + Session["Lcode"].ToString() + "</a>");
            //Response.Write("</td>");
            //Response.Write("</tr>");
            Response.Write("<tr Font-Bold='true' align='left'>");
            Response.Write("<td colspan='10'>");
            Response.Write("<a style=\"font-weight:bold\">OT DAYS BETWEEN DATES REPORT -" + Session["Lcode"].ToString() + "-" + txtDate.Text + "-" + txtToDate.Text + "</a>");

            Response.Write("</td>");
            Response.Write("</tr>");
            //Response.Write("<tr Font-Bold='true' align='center'>");
            //Response.Write("<td colspan='10'>");
            //Response.Write("<a style=\"font-weight:bold\"> FROM -" + FromDate + "</a>");
            //Response.Write("&nbsp;&nbsp;&nbsp;");
            //Response.Write("<a style=\"font-weight:bold\"> TO -" + ToDate + "</a>");
            //Response.Write("</td>");
            //Response.Write("</tr>");
            Response.Write("</table>");
            Response.Write(stw.ToString());
            Response.End();
            Response.Clear();
        }
        else
        {
        }

    }

    protected void BtnMail_Sent_Click(object sender, EventArgs e)
    {

        bool Mail_Checking = false;
        DataTable DT_RPT = new DataTable();
        DT_RPT = (DataTable)ViewState["ItemTable"];
        string query = "";

        try
        {
            for (int i = 0; i < Repeater1.Items.Count; i++)
            {
                CheckBox chk = (CheckBox)Repeater1.Items[i].FindControl("ChkPay_Select");
                if (chk.Checked == true)
                {
                    //Update
                    if (DT_RPT.Rows[i]["EmpNo"].ToString() != "")
                    {

                        string ID_No_Str = DT_RPT.Rows[i]["Auto_id"].ToString();
                        //User Rights Check End

                        SSQL = "Update OnDuty_Mst set Status='4' where Auto_id='" + ID_No_Str + "' And Loccode='" + SessionLcode + "' And CompCode='" + SessionCcode + "'";
                        objdata.RptEmployeeMultipleDetails(SSQL);
                        // Mail_Sendting_Single_Employee(ID_No_Str);
                        Mail_Checking = true;
                    }
                }

            }
            btnSearch_Click(sender, e);
            // ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "script", "ProgressBarHide();", true);
            if (Mail_Checking == true)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Rejected Successfully...');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Not Rejected...');", true);
            }
        }
        catch (Exception ex)
        {
            string Error_msg = ex.Message.ToString();
            //ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "script", "ProgressBarHide();", true);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert(' Failed..." + Error_msg + "');", true);
            //System.Windows.Forms.MessageBox.Show("Please Upload Correct File Format", "Altius InfoSystems", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
        }
    }

    protected void Approve_Sent_Click(object sender, EventArgs e)
    {
        bool Mail_Checking = false;
        DataTable DT_RPT = new DataTable();
        DT_RPT = (DataTable)ViewState["ItemTable"];
        string query = "";

        try
        {
            for (int i = 0; i < Repeater1.Items.Count; i++)
            {
                CheckBox chk = (CheckBox)Repeater1.Items[i].FindControl("ChkPay_Select");
                if (chk.Checked == true)
                {
                    //Update
                    if (DT_RPT.Rows[i]["EmpNo"].ToString() != "")
                    {

                        string ID_No_Str = DT_RPT.Rows[i]["Auto_ID"].ToString();
                        //User Rights Check End

                        SSQL = "Update OnDuty_Mst set Status='3' where Auto_ID='" + ID_No_Str + "' And Loccode='" + SessionLcode + "' And CompCode='" + SessionCcode + "'";
                        objdata.RptEmployeeMultipleDetails(SSQL);

                        SSQL = "select ONDutyFromDate[TranDate],TokenNo,Days from OnDuty_Mst where Auto_ID='" + ID_No_Str + "' and Status='3' and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                        DataTable DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_Check.Rows.Count > 0)
                        {
                            string Year = DT_Check.Rows[0]["TranDate"].ToString();
                            string Days = DT_Check.Rows[0]["Days"].ToString();
                            string YR = Year.Substring(6, 4);
                            SSQL = "Insert into CF_Credit_Days_Mst(EmpNo,EL_Days,EL_Year,LocCode,CompCode,TransDate)";
                            SSQL = SSQL + "values ('" + DT_Check.Rows[0]["TokenNo"].ToString() + "','" + Days + "','" + YR + "','" + SessionLcode + "','" + SessionCcode + "','" + Convert.ToDateTime(DT_Check.Rows[0]["TranDate"]).ToString("dd/MM/yyyy") + "')";
                            objdata.RptEmployeeMultipleDetails(SSQL);

                            SSQL = "Insert Into CF_Credit_Ledger_Det(CompCode,LocCode,EL_Year,EmpNo,Trans_Type,Trans_Date,Trans_Date_Str,Add_Days,Minus_Days,Reason)";
                            SSQL = SSQL + "values('" + SessionCcode + "','" + SessionLcode + "','" + YR + "','" + DT_Check.Rows[0]["TokenNo"].ToString() + "','Opening','" + Convert.ToDateTime(DT_Check.Rows[0]["TranDate"]).ToString("MMM d yyyy hh:mm tt") + "','" + Convert.ToDateTime(DT_Check.Rows[0]["TranDate"]).ToString("dd/MM/yyyy") + "','" + Days + "','0.00','Work on Holiday')";
                            objdata.RptEmployeeMultipleDetails(SSQL);

                        }
                        //Mail_Sendting_Single_Employee(ID_No_Str);
                        Mail_Checking = true;
                    }
                }

            }
            btnSearch_Click(sender, e);
            // ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "script", "ProgressBarHide();", true);
            if (Mail_Checking == true)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert(' Approved Successfully...');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert(' No Approved...');", true);
            }
        }
        catch (Exception ex)
        {
            string Error_msg = ex.Message.ToString();
            //ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "script", "ProgressBarHide();", true);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert(' Faild..." + Error_msg + "');", true);
            //System.Windows.Forms.MessageBox.Show("Please Upload Correct File Format", "Altius InfoSystems", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
        }

    }
    protected void ChkSelect_ALL_CheckedChanged(object sender, EventArgs e)
    {
        for (int i = 0; i < Repeater1.Items.Count; i++)
        {
            ((CheckBox)Repeater1.Items[i].FindControl("ChkPay_Select")).Checked = ChkSelect_ALL.Checked;

        }
    }
    private void Mail_Sendting_Single_Employee(string AutoID)
    {
        //mail code start
        //Get Mail Address
        string query = "";
        string To_Address = "";
        string CC_Address = "";
        string BCC_Address = "";
        string From_Mail_Add = "";
        string From_Mail_Password = "";
        string Mail_Subject = "";
        string Token_No_Str = "";
        string Fromdate = "";
        String Todate = "";
        string FromTime = "";
        string ToTime = "";
        String LeaveType = "";
        string Status = "";
        DataTable DT_Mail = new DataTable();
        DataTable DT = new DataTable();

        //Get From Address And Password 
        From_Mail_Add = "aatm2005@gmail.com";
        From_Mail_Password = "Altius@2005";

        query = "Select * from AA_HR_Mail_Det";
        DT_Mail = objdata.RptEmployeeMultipleDetails(query);
        if (DT_Mail.Rows.Count != 0)
        {
            From_Mail_Add = DT_Mail.Rows[0]["Mail_ID"].ToString();
            From_Mail_Password = DT_Mail.Rows[0]["Mail_Password"].ToString();

        }

        query = "select TokenNo,OTHrs,TranDate,Status from OTHours where id='" + AutoID + "' and CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
        DT = objdata.RptEmployeeMultipleDetails(query);

        Token_No_Str = DT.Rows[0]["TokenNo"].ToString();
        Fromdate = DT.Rows[0]["TranDate"].ToString();
        Status = DT.Rows[0]["Status"].ToString();

        if (Status == "3")
        {
            Mail_Subject = "Your OT On: " + Fromdate + " is Approved by Level 3";
        }
        else
        {
            Mail_Subject = "Your OT On: " + Fromdate + " is Rejected by Level 3";
        }

        query = "Select Mail_ID from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        query = query + " And ExistingCode='" + Token_No_Str + "'";
        DT_Mail = objdata.RptEmployeeMultipleDetails(query);
        if (DT_Mail.Rows.Count != 0)
        {
            To_Address = DT_Mail.Rows[0]["Mail_ID"].ToString();

        }
        if (To_Address != "")
        {
            System.Net.Mail.MailMessage message = new System.Net.Mail.MailMessage();

            //message.To.Add(To_Address);
            message.To.Add(To_Address);
            //if (CC_Address != "") { message.CC.Add(CC_Address); }
            //message.Bcc.Add(BCC_Address);
            message.Subject = "Leave/Permission/OD Details";
            message.From = new System.Net.Mail.MailAddress("Leave/Permission/OD Report<" + From_Mail_Add + "> ", "REPORT");
            message.Body = Mail_Subject;
            //message.Attachments.Add(new Attachment("test.pdf", "application/pdf"));
            //Attach_File_Name = "PaySlip_Reports_" + str_month.ToString() + "_" + YR.ToString();
            //Attach_File_Name = Attach_File_Name + "_" + Token_No_Str.ToString() + ".pdf";

            //message.Attachments.Add(new Attachment(new MemoryStream(MergeReports(All_Module_Report_files_Add).ToArray()), Attach_File_Name));

            message.IsBodyHtml = false;
            SmtpClient smtp = new SmtpClient();
            smtp.Host = "smtp.gmail.com";   // We use gmail as our smtp client
            smtp.Port = 587;
            smtp.EnableSsl = true;
            smtp.UseDefaultCredentials = true;
            smtp.Credentials = new System.Net.NetworkCredential(From_Mail_Add, From_Mail_Password);
            smtp.Send(message);
            message.Attachments.Dispose();
            //Mail Code End

        }

        //Response.End();

    }
}
