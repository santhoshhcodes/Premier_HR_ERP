using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Web.UI.DataVisualization.Charting;
using System.Globalization;
using System.Data;
using Payroll;
using Altius.BusinessAccessLayer.BALDataAccess;

using Payroll;
using Altius.BusinessAccessLayer.BALDataAccess;
using System.Drawing;

public partial class MainDashboard : System.Web.UI.Page
{

    BALDataAccess objdata = new BALDataAccess();
    string SessionCcode;
    string SessionLcode;
    string SessionUserID;
    string SessionUserName;
    string SessionFinYearCode;
    string SessionFinYearVal;

    string DOJ_FDate = "";
    string DOJ_TDate = "";

    string DOR_FDate = "";
    string DOR_TDate = "";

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
        //SessionFinYearCode = Session["FinYearCode"].ToString();
        //SessionFinYearVal = Session["FinYear"].ToString();

        if (!IsPostBack)
        {
            Page.Title = "PREMIER :: Dashboard";
            //HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Link_DashBoard"));
            //li.Attributes.Add("class", "droplink active open");


            Load_Data_Month();
            Load_data_Year();

            ddlYear.SelectedValue = DateTime.Now.ToString("yyyy");
            ddlMonth.SelectedValue = DateTime.Now.ToString("MM");

            ddlDOJYear.SelectedValue = DateTime.Now.ToString("yyyy");
            ddlDOJMonth.SelectedValue = DateTime.Now.ToString("MM");

            ddlDORYear.SelectedValue = DateTime.Now.ToString("yyyy");
            ddlDORMonth.SelectedValue = DateTime.Now.ToString("MM");

           
            txtShiftDate.Text = DateTime.Now.AddDays(-1).ToString("dd/MM/yyyy");

            string SSQL = "";

            SSQL = "Select * From Admin_User_Rights where CompCode = '" + Session["Ccode"].ToString() + "' And ";
            SSQL = SSQL + " LocCode = '" + Session["Lcode"].ToString() + "' And ";
            SSQL = SSQL + " UserName = '" + Session["Usernmdisplay"].ToString() + "' And ModuleID = '1' And MenuID = '1' ";
            SSQL = SSQL + " And FormName = 'Dash board' And ViewRights = '1'";

            DataTable DTDash = new DataTable();

            DTDash = objdata.RptEmployeeMultipleDetails(SSQL);
            //Load_Barchart();
            //Load_Pie_Chart();
            //Current_Employee_Strength_Departmentwise();
            //Current_Employee_Attendance_Departmentwise();
            //Current_Year_Employee_Join();
            if (SessionUserID.ToString() == "Scoto")
            {
                //Load_Barchart();
                //Load_Pie_Chart();
                Current_Employee_Strength_Departmentwise();
                Month_Wise_Employee_Join();
                Month_Wise_Employee_DOR();
            }
            else
            {
                Current_Employee_Strength_Departmentwise();
                Shift_Wise_Employee_Strength();
                Month_Wise_Employee_Join();
                Month_Wise_Employee_DOR();
            }

        }

    }

    public void Load_data_Year()
    {
        try
        {
            int CurrentYear;
            int DOJ_CurrentYear;
            int DOR_CurrentYear;

            CurrentYear = System.DateTime.Now.Year;

            ddlYear.Items.Clear();
            ddlYear.Items.Add("-Select-");
            for (int i = 0; i < 11; i++)
            {
                ddlYear.Items.Add(Convert.ToString(CurrentYear));
                CurrentYear = CurrentYear - 1;
            }

            DOJ_CurrentYear = System.DateTime.Now.Year;
            ddlDOJYear.Items.Clear();
            ddlDOJYear.Items.Add("-Select-");
            for (int i = 0; i < 11; i++)
            {
                ddlDOJYear.Items.Add(Convert.ToString(DOJ_CurrentYear));
                DOJ_CurrentYear = DOJ_CurrentYear - 1;
            }

            DOR_CurrentYear = System.DateTime.Now.Year;
            ddlDORYear.Items.Clear();
            ddlDORYear.Items.Add("-Select-");
            for (int i = 0; i < 11; i++)
            {
                ddlDORYear.Items.Add(Convert.ToString(DOR_CurrentYear));
                DOR_CurrentYear = DOR_CurrentYear - 1;
            }
        }
        catch (Exception ex)
        {

        }
    }

    private void Load_Data_Month()
    {
        try
        {
            string SSQL = "";
            DataTable DT = new DataTable();
            DataTable DT_DOJ = new DataTable();
            DataTable DT_DOR = new DataTable();

            SSQL = "Select ID,Months from MonthDetails ";

            DT = objdata.RptEmployeeMultipleDetails(SSQL);
            DT_DOJ = objdata.RptEmployeeMultipleDetails(SSQL);
            DT_DOR = objdata.RptEmployeeMultipleDetails(SSQL);

            ddlMonth.DataSource = DT;
            ddlDOJMonth.DataSource = DT_DOJ;
            ddlDORMonth.DataSource = DT_DOR;

            DataRow dr = DT.NewRow();

            DataRow dr_DOJ = DT_DOJ.NewRow();
            DataRow dr_DOR = DT_DOR.NewRow();

            dr["ID"] = "-Select-";
            dr["Months"] = "-Select-";

            DT.Rows.InsertAt(dr, 0);
            ddlMonth.DataValueField = "ID";
            ddlMonth.DataTextField = "Months";
            ddlMonth.DataBind();

            dr_DOJ["ID"] = "-Select-";
            dr_DOJ["Months"] = "-Select-";

            DT_DOJ.Rows.InsertAt(dr_DOJ, 0);
            ddlDOJMonth.DataValueField = "ID";
            ddlDOJMonth.DataTextField = "Months";
            ddlDOJMonth.DataBind();

            dr_DOR["ID"] = "-Select-";
            dr_DOR["Months"] = "-Select-";

            DT_DOR.Rows.InsertAt(dr_DOR, 0);
            ddlDORMonth.DataValueField = "ID";
            ddlDORMonth.DataTextField = "Months";
            ddlDORMonth.DataBind();
        }
        catch (Exception ex)
        {

        }
    }

    //public void Load_Barchart()
    //{
    //    string SSQL = "";
    //    DataTable DT = new DataTable();

    //    lblTit1.Visible = true;

    //    SSQL = "Select CAST((Sum(Present)/DAY(DATEADD(MONTH, DATEDIFF(MONTH, -1, GETDATE())-3,-1)))  as decimal(18,0)) as Days,DeptName from Logtime_Days";
    //    SSQL = SSQL + " where CompCode='"+SessionCcode+"' and LocCode='"+SessionLcode+ "' and Convert(date,Attn_Date,103)>=Convert(date,DATEADD(MONTH, DATEDIFF(MONTH, 0, GETDATE())-3,0),103)";
    //    SSQL = SSQL + " and Convert(date,Attn_Date,103)<=Convert(date,DATEADD(MONTH, DATEDIFF(MONTH, -1, GETDATE())-3,-1),103) group by Deptname order by DeptName";

    //    DT = objdata.RptEmployeeMultipleDetails(SSQL);

    //    chSuppWisePurDet.DataSource = DT;
    //    chSuppWisePurDet.Visible = false;
    //    chSuppWisePurDet.Series["sriSuppPurDet"].XValueMember = "Days";
    //    chSuppWisePurDet.Series["sriSuppPurDet"].YValueMembers = "DeptName";
    //    this.chSuppWisePurDet.Series[0]["PieLabelStyle"] = "Outside";
    //    this.chSuppWisePurDet.ChartAreas[0].Area3DStyle.Enable3D = true;
    //    this.chSuppWisePurDet.ChartAreas[0].Area3DStyle.Inclination = 1;
    //    this.chSuppWisePurDet.Series[0].BorderWidth = 1;
    //    this.chSuppWisePurDet.Series[0].BorderColor = System.Drawing.Color.FromArgb(26, 59, 105);
    //    this.chSuppWisePurDet.Legends.Add("Legend1");
    //    this.chSuppWisePurDet.Legends[0].Enabled = true;
    //    this.chSuppWisePurDet.Legends[0].Docking = Docking.Bottom;
    //    this.chSuppWisePurDet.Legends[0].Alignment = System.Drawing.StringAlignment.Center;

    //    chSuppWisePurDet.DataBind();

    //    this.Chart1.DataSource = DT;
    //    this.Chart1.Series[0].ChartType = (SeriesChartType)int.Parse("10");
    //    this.Chart1.Legends[0].Enabled = true;
    //    this.Chart1.Series[0].XValueMember = "DeptName";
    //    this.Chart1.Series[0].YValueMembers = "Days";
    //    this.Chart1.DataBind();

    //    Chart1.DataSource = DT;
    //}

    //public void Load_Pie_Chart()
    //{
    //    string SSQL = "";
    //    DataTable DT = new DataTable();

    //    lblTit2.Visible = true;

    //    SSQL = "Select ItemName,sum(ReceiveQty)Qty from Trans_GoodsReceipt_Sub ";
    //    SSQL = SSQL + " Where CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "' and FinYearCode='" + SessionFinYearCode + "' ";
    //    SSQL = SSQL + " Group By ItemName ";

    //    DT = objdata.RptEmployeeMultipleDetails(SSQL);

    //    chItemWisePurDet.DataSource = DT;

    //    chItemWisePurDet.Series["sriItemPurDet"].XValueMember = "ItemName";
    //    chItemWisePurDet.Series["sriItemPurDet"].YValueMembers = "Qty";
    //    this.chItemWisePurDet.Series[0]["PieLabelStyle"] = "Outside";
    //    this.chItemWisePurDet.ChartAreas[0].Area3DStyle.Enable3D = true;
    //    this.chItemWisePurDet.ChartAreas[0].Area3DStyle.Inclination = 1;
    //    this.chItemWisePurDet.Series[0].BorderWidth = 1;
    //    this.chItemWisePurDet.Series[0].BorderColor = System.Drawing.Color.FromArgb(26, 59, 105);
    //    this.chItemWisePurDet.Legends.Add("Legend1");
    //    this.chItemWisePurDet.Legends[0].Enabled = true;
    //    this.chItemWisePurDet.Legends[0].Docking = Docking.Bottom;
    //    this.chItemWisePurDet.Legends[0].Alignment = System.Drawing.StringAlignment.Center;

    //    chItemWisePurDet.DataBind();
    //}

    protected void btnShiftWist_Click(object sender, EventArgs e)
    {
        Shift_Wise_Employee_Strength();
    }


    private void Shift_Wise_Employee_Strength()
    {
        try
        {
            string SSQL = "";
            DataTable DT = new DataTable();
            DataTable DT_SH = new DataTable();

            SSQL = "Select Count(*)[OnRoll] from Employee_MST where Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
            SSQL = SSQL + " And (IsActive='Yes' or ";
            SSQL = SSQL + " CONVERT(DATETIME,DOR,103) >= CONVERT(DATETIME,'" + Convert.ToDateTime(txtShiftDate.Text).ToString("dd/MM/yyyy") + "',103))";

            DT_SH = objdata.RptEmployeeMultipleDetails(SSQL);

            lblOnRollStren.Text = "OnRoll Strength : " + DT_SH.Rows[0]["OnRoll"].ToString();

            SSQL = "Select Count(*)[OnRoll] from Employee_MST where Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
            SSQL = SSQL + " and CatName <> 'WORKER' And (IsActive='Yes' or ";
            SSQL = SSQL + " CONVERT(DATETIME,DOR,103) >= CONVERT(DATETIME,'" + Convert.ToDateTime(txtShiftDate.Text).ToString("dd/MM/yyyy") + "',103))";

            DT_SH = objdata.RptEmployeeMultipleDetails(SSQL);

            lblOnRollStaff.Text = "OnRoll Staff : " + DT_SH.Rows[0]["OnRoll"].ToString();

            SSQL = "Select Count(*)[OnRoll] from Employee_MST where Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
            SSQL = SSQL + " And CatName = 'WORKER' And (IsActive='Yes' or ";
            SSQL = SSQL + " CONVERT(DATETIME,DOR,103) >= CONVERT(DATETIME,'" + Convert.ToDateTime(txtShiftDate.Text).ToString("dd/MM/yyyy") + "',103))";

            DT_SH = objdata.RptEmployeeMultipleDetails(SSQL);

            lblOnRollWorker.Text = "OnRoll Worker : " + DT_SH.Rows[0]["OnRoll"].ToString();

            if (SessionLcode == "PRECOT - CO")
            {
                lblOnRollWorker.Visible = false;
            }
            else
            {
                lblOnRollWorker.Visible = true;
            }

            string S1F_Time = "";
            string S1T_Time = "";
            string S2F_Time = "";
            string S2T_Time = "";
            string S3F_Time = "";
            string S3T_Time = "";
            string S4F_Time = "";
            string S4T_Time = "";

            string FromDate = txtShiftDate.Text;
            string ToDate = txtShiftDate.Text;

            // TimeIN may be a real datetime, dd/MM/yyyy text or yyyy-MM-dd text - read all three safely
            string TI = " COALESCE(TRY_CONVERT(datetime, A.TimeIN, 105), TRY_CONVERT(datetime, A.TimeIN, 120)) ";

            // Punch table stores the short location ("PSW"); the session / Employee_Mst use "PSW - 102". Accept both.
            string ShortLoc = SessionLcode.Contains(" - ") ? SessionLcode.Substring(0, SessionLcode.IndexOf(" - ")).Trim() : SessionLcode;
            string sl = SessionLcode.Replace("'", "''");
            string sh = ShortLoc.Replace("'", "''");
            string LogLocCond = "(A.LocCode = '" + sl + "' or A.LocCode = '" + sh + "' or A.LocCode = 'P" + sh + "')";
            string EmpLocCond = "(B.LocCode = '" + sl + "' or B.LocCode = '" + sh + "')";

            if (SessionLcode == "PRECOT - CO")
            {
                S1F_Time = "07:00";
                S1T_Time = "13:00";
                S2F_Time = "15:45";
                S2T_Time = "20:00";
                S3F_Time = "15:45";
                S3T_Time = "20:00";
            }
            else if (SessionLcode == "PRECOT - A")
            {
                S1F_Time = "07:00";
                S1T_Time = "13:00";
                S2F_Time = "15:45";
                S2T_Time = "20:00";
                S3F_Time = "00:45";
                S3T_Time = "04:00";
            }
            else if (SessionLcode == "PRECOT - C")
            {
                S1F_Time = "07:00";
                S1T_Time = "13:00";
                S2F_Time = "15:45";
                S2T_Time = "20:00";
                S3F_Time = "00:45";
                S3T_Time = "04:00";
            }
            else if (SessionLcode == "PRECOT - D")
            {
                S1F_Time = "07:00";
                S1T_Time = "13:00";
                S2F_Time = "15:45";
                S2T_Time = "20:00";
                S3F_Time = "00:45";
                S3T_Time = "04:00";
            }
            else if (SessionLcode == "PRECOT - K")
            {
                S1F_Time = "07:00";
                S1T_Time = "13:00";
                S2F_Time = "15:45";
                S2T_Time = "20:00";
                S3F_Time = "00:45";
                S3T_Time = "04:00";
            }
            else if (SessionLcode == "PRECOT - M")
            {
                S1F_Time = "07:00";
                S1T_Time = "13:00";
                S2F_Time = "15:45";
                S2T_Time = "20:00";
                S3F_Time = "00:45";
                S3T_Time = "04:00";
            }
            else
            {
                // Default shift timings for any other location (e.g. PSW - 102).
                // Without this the time values stay empty and every shift count is 0.
                S1F_Time = "07:00";
                S1T_Time = "13:00";
                S2F_Time = "15:45";
                S2T_Time = "20:00";
                S3F_Time = "00:45";
                S3T_Time = "04:00";
            }


            SSQL = "Select * from ( ";

            SSQL = SSQL + " Select 'General'[Shift],'Staff'[EmpType], Count(EmpCount)[ShiftPresent] from(  ";

            if (SessionLcode == "PRECOT - CO")
            {
                SSQL = SSQL + " Select distinct A.MachineID[EmpCount] from LogTime_IN A ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.CompCode = A.CompCode and " + EmpLocCond + " and (B.ExistingCode = A.MachineID or B.MachineID = A.MachineID) ";
                SSQL = SSQL + " Where A.CompCode = '" + SessionCcode + "' and " + LogLocCond + " and B.CatName <> 'Worker' ";
                SSQL = SSQL + " And " + TI + " >= Convert(datetime, '" + FromDate + "  " + S1F_Time + "', 105) ";
                SSQL = SSQL + " And " + TI + " <= Convert(datetime, '" + ToDate + " " + S1T_Time + "', 105) )P ";
            }
            else
            {
                SSQL = SSQL + " Select distinct A.MachineID[EmpCount] from LogTime_IN A ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.CompCode = A.CompCode and " + EmpLocCond + " and (B.ExistingCode = A.MachineID or B.MachineID = A.MachineID) ";
                SSQL = SSQL + " Where A.CompCode = '" + SessionCcode + "' and " + LogLocCond + " and B.CatName <> 'Worker' ";
                SSQL = SSQL + " And " + TI + " >= Convert(datetime, '" + FromDate + "  " + S1F_Time + "', 105) ";
                SSQL = SSQL + " And " + TI + " <= Convert(datetime, '" + ToDate + " " + S1T_Time + "', 105) )P ";

                SSQL = SSQL + " Union ALL ";

                SSQL = SSQL + " Select 'Worker Shift I'[Shift],'Worker'[EmpType], Count(EmpCount)[ShiftPresent] from(";
                SSQL = SSQL + " Select distinct A.MachineID[EmpCount] from LogTime_IN A ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.CompCode = A.CompCode and " + EmpLocCond + " and (B.ExistingCode = A.MachineID or B.MachineID = A.MachineID) ";
                SSQL = SSQL + " Where A.CompCode = '" + SessionCcode + "' and " + LogLocCond + " and B.CatName = 'Worker' ";
                SSQL = SSQL + " And " + TI + " >= Convert(datetime, '" + FromDate + "  " + S1F_Time + "', 105) ";
                SSQL = SSQL + " And " + TI + " <= Convert(datetime, '" + ToDate + " " + S1T_Time + "', 105) )P ";

                SSQL = SSQL + " Union ALL ";

                SSQL = SSQL + " Select 'Staff Shift II'[Shift],'Staff'[EmpType], Count(EmpCount)[ShiftPresent] from(  ";
                SSQL = SSQL + " Select distinct A.MachineID[EmpCount] from LogTime_IN A ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.CompCode = A.CompCode and " + EmpLocCond + " and (B.ExistingCode = A.MachineID or B.MachineID = A.MachineID) ";
                SSQL = SSQL + " Where A.CompCode = '" + SessionCcode + "' and " + LogLocCond + " and B.CatName <> 'Worker' ";
                SSQL = SSQL + " And " + TI + " >= Convert(datetime, '" + FromDate + "  " + S2F_Time + "', 105) ";
                SSQL = SSQL + " And " + TI + " <= Convert(datetime, '" + ToDate + " " + S2T_Time + "', 105) )P ";

                SSQL = SSQL + " Union ALL ";

                SSQL = SSQL + " Select 'Worker Shift II'[Shift],'Worker'[EmpType], Count(EmpCount)[ShiftPresent] from(";
                SSQL = SSQL + " Select distinct A.MachineID[EmpCount] from LogTime_IN A ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.CompCode = A.CompCode and " + EmpLocCond + " and (B.ExistingCode = A.MachineID or B.MachineID = A.MachineID) ";
                SSQL = SSQL + " Where A.CompCode = '" + SessionCcode + "' and " + LogLocCond + " and B.CatName = 'Worker' ";
                SSQL = SSQL + " And " + TI + " >= Convert(datetime, '" + FromDate + "  " + S2F_Time + "', 105) ";
                SSQL = SSQL + " And " + TI + " <= Convert(datetime, '" + ToDate + " " + S2T_Time + "', 105) )P ";

                SSQL = SSQL + " Union ALL ";

                SSQL = SSQL + " Select 'Staff Shift III'[Shift],'Staff'[EmpType], Count(EmpCount)[ShiftPresent] from(  ";
                SSQL = SSQL + " Select distinct A.MachineID[EmpCount] from LogTime_IN A ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.CompCode = A.CompCode and " + EmpLocCond + " and (B.ExistingCode = A.MachineID or B.MachineID = A.MachineID) ";
                SSQL = SSQL + " Where A.CompCode = '" + SessionCcode + "' and " + LogLocCond + " and B.CatName <> 'Worker' ";

                if (SessionLcode == "PRECOT - A" || SessionLcode == "PRECOT - C" || SessionLcode == "PRECOT - D")
                {
                    string Date = Convert.ToDateTime(FromDate).AddDays(1).ToString("dd/MM/yyyy");
                    SSQL = SSQL + " And " + TI + " >= Convert(datetime, '" + Date + "  " + S3F_Time + "', 105) ";
                    SSQL = SSQL + " And " + TI + " <= Convert(datetime, '" + Date + " " + S3T_Time + "', 105) )P ";
                }
                else
                {
                    SSQL = SSQL + " And " + TI + " >= Convert(datetime, '" + FromDate + "  " + S3F_Time + "', 105) ";
                    SSQL = SSQL + " And " + TI + " <= Convert(datetime, '" + ToDate + " " + S3T_Time + "', 105) )P ";
                }

                SSQL = SSQL + " Union ALL ";

                SSQL = SSQL + " Select 'Worker Shift III'[Shift],'Worker'[EmpType],Count(EmpCount)[ShiftPresent] from(";
                SSQL = SSQL + " Select distinct A.MachineID[EmpCount] from LogTime_IN A ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.CompCode = A.CompCode and " + EmpLocCond + " and (B.ExistingCode = A.MachineID or B.MachineID = A.MachineID) ";
                SSQL = SSQL + " Where A.CompCode = '" + SessionCcode + "' and " + LogLocCond + " and B.CatName = 'Worker' ";

                if (SessionLcode == "PRECOT - A" || SessionLcode == "PRECOT - C" || SessionLcode == "PRECOT - D")
                {
                    string Date = Convert.ToDateTime(FromDate).AddDays(1).ToString("dd/MM/yyyy");
                    SSQL = SSQL + " And " + TI + " >= Convert(datetime, '" + Date + "  " + S3F_Time + "', 105) ";
                    SSQL = SSQL + " And " + TI + " <= Convert(datetime, '" + Date + " " + S3T_Time + "', 105) )P ";
                }
                else
                {
                    SSQL = SSQL + " And " + TI + " >= Convert(datetime, '" + FromDate + "  " + S3F_Time + "', 105) ";
                    SSQL = SSQL + " And " + TI + " <= Convert(datetime, '" + ToDate + " " + S3T_Time + "', 105) )P ";
                }
            }

            SSQL = SSQL + " )A ";

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            Employee_Attendance_ShiftWise.DataSource = DT;

            Employee_Attendance_ShiftWise.Series["sreShiftWise"].XValueMember = "Shift";
            Employee_Attendance_ShiftWise.Series["sreShiftWise"].YValueMembers = "ShiftPresent";

            this.Employee_Attendance_ShiftWise.Series[0]["PieLabelStyle"] = "Inside";
            this.Employee_Attendance_ShiftWise.ChartAreas[0].Area3DStyle.Enable3D = false;
            this.Employee_Attendance_ShiftWise.ChartAreas[0].Area3DStyle.Inclination = 60;
            this.Employee_Attendance_ShiftWise.Series[0].BorderWidth = 1;
            this.Employee_Attendance_ShiftWise.Series[0].BorderColor = System.Drawing.Color.Yellow;
            this.Employee_Attendance_ShiftWise.Series[0].Color = System.Drawing.Color.Green;
            this.Employee_Attendance_ShiftWise.Legends.Clear();
            this.Employee_Attendance_ShiftWise.Legends.Add("Legend2");
            this.Employee_Attendance_ShiftWise.Legends[0].Enabled = true;
            this.Employee_Attendance_ShiftWise.Legends[0].Docking = Docking.Bottom;
            this.Employee_Attendance_ShiftWise.Legends[0].Alignment = System.Drawing.StringAlignment.Center;
            this.Employee_Attendance_ShiftWise.Series[0].LegendText = "Shift Strength";
            this.Employee_Attendance_ShiftWise.ChartAreas["crtShiftWise"].AxisX.MajorGrid.Enabled = false;
            this.Employee_Attendance_ShiftWise.ChartAreas["crtShiftWise"].AxisY.MajorGrid.Enabled = false;
            this.Employee_Attendance_ShiftWise.ChartAreas["crtShiftWise"].AxisX.MajorTickMark.Enabled = false;
            this.Employee_Attendance_ShiftWise.ChartAreas["crtShiftWise"].AxisY.MajorTickMark.Enabled = false;
            //this.Current_Month_Sale_Chart.DataManipulator.Sort(PointSortOrder.Descending, Chart2.Series[0]);

            Employee_Attendance_ShiftWise.DataBind();

        }
        catch (Exception ex)
        {
            // show the real error instead of a silent empty chart
            ScriptManager.RegisterStartupScript(this, this.GetType(), "shiftErr",
                "alert('Shift chart error: " + ex.Message.Replace("'", "").Replace("\r", " ").Replace("\n", " ") + "');", true);
        }
    }


    private void Current_Employee_Strength_Departmentwise()
    {
        try
        {
            DataTable dt = new DataTable();
            string SSQL = "";

            SSQL = "Select Wages,Count(EmpNo)[present] From Employee_Mst ";
            SSQL = SSQL + " Where CompCode ='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
            SSQL = SSQL + " And IsActive='Yes' Group by Wages";

            SSQL = "Select Wages,Count(EmpNo)[present] from Employee_MST where Compcode='" + SessionCcode + "' ";
            SSQL = SSQL + " And LocCode='" + SessionLcode + "' And (IsActive='Yes' or ";
            SSQL = SSQL + " CONVERT(DATETIME,DOR,103) >= CONVERT(DATETIME,'" + Convert.ToDateTime(txtShiftDate.Text).ToString("dd/MM/yyyy") + "',103))";
            SSQL = SSQL + " Group by Wages ";
            dt = objdata.RptEmployeeMultipleDetails(SSQL);

            Employee_Strength_DeptWise.DataSource = dt;
            Employee_Strength_DeptWise.Series["srDeptWise"].XValueMember = "Wages";
            Employee_Strength_DeptWise.Series["srDeptWise"].YValueMembers = "present";

            //Font myFont = new Font(FontFamily.Generic.SansSerif, 14, FontStyle.Bold);

            this.Employee_Strength_DeptWise.Series[0]["PieLabelStyle"] = "Inside";
            this.Employee_Strength_DeptWise.ChartAreas[0].Area3DStyle.Enable3D = false;
            this.Employee_Strength_DeptWise.ChartAreas[0].Area3DStyle.Inclination = 60;
            this.Employee_Strength_DeptWise.Series[0].BorderWidth = 1;
            this.Employee_Strength_DeptWise.Series[0].BorderColor = System.Drawing.Color.FromArgb(26, 59, 255);
            this.Employee_Strength_DeptWise.Series[0].Color = System.Drawing.Color.Orange;
            //this.Employee_Strength_DeptWise.Series[0].Font=
            //this.Employee_Strength_DeptWise.Series[0].Font = "18";
            this.Employee_Strength_DeptWise.Legends.Clear();
            this.Employee_Strength_DeptWise.Legends.Add("Legend1");
            this.Employee_Strength_DeptWise.Legends[0].Enabled = true;
            this.Employee_Strength_DeptWise.Legends[0].Docking = Docking.Bottom;
            this.Employee_Strength_DeptWise.Legends[0].Alignment = System.Drawing.StringAlignment.Center;
            this.Employee_Strength_DeptWise.Series[0].LegendText = "Employee Strength";
            this.Employee_Strength_DeptWise.ChartAreas["crtDeptWise"].AxisX.MajorGrid.Enabled = false;
            this.Employee_Strength_DeptWise.ChartAreas["crtDeptWise"].AxisY.MajorGrid.Enabled = false;
            this.Employee_Strength_DeptWise.ChartAreas["crtDeptWise"].AxisX.MajorTickMark.Enabled = false;
            this.Employee_Strength_DeptWise.ChartAreas["crtDeptWise"].AxisY.MajorTickMark.Enabled = false;
            //this.Current_Month_Sale_Chart.DataManipulator.Sort(PointSortOrder.Descending, Chart2.Series[0]);
            Employee_Strength_DeptWise.DataBind();
        }
        catch (Exception ex)
        {

        }
    }

    public void Load_DOJ_TwoDates()
    {
        try
        {
            if (ddlDOJMonth.SelectedItem.Text != "-Select-")
            {
                //if (ddlYear.SelectedValue != "-select-")
                //{
                decimal Month_Total_days = 0;
                string Month_Last = "";
                string Year_Last = "0";
                string Temp_Years = "";
                string[] Years;
                string FromDate = "";
                string ToDate = "";

                Temp_Years = ddlDOJYear.SelectedValue;
                // Years = Temp_Years.Split('-');
                if ((ddlDOJMonth.SelectedValue == "01") || (ddlDOJMonth.SelectedValue == "03") || (ddlDOJMonth.SelectedValue == "05") || (ddlDOJMonth.SelectedValue == "07") || (ddlDOJMonth.SelectedValue == "08") || (ddlDOJMonth.SelectedValue == "10") || (ddlDOJMonth.SelectedValue == "12"))
                {
                    Month_Total_days = 31;
                }
                else if ((ddlDOJMonth.SelectedValue == "04") || (ddlDOJMonth.SelectedValue == "06") || (ddlDOJMonth.SelectedValue == "09") || (ddlDOJMonth.SelectedValue == "11"))
                {
                    Month_Total_days = 30;
                }

                else if (ddlDOJMonth.SelectedValue == "02")
                {
                    int yrs = (Convert.ToInt32(Temp_Years));
                    if ((yrs % 4) == 0)
                    {
                        Month_Total_days = 29;
                    }
                    else
                    {
                        Month_Total_days = 28;
                    }
                }
                switch (ddlDOJMonth.SelectedItem.Text)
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

                if ((ddlDOJMonth.SelectedItem.Text == "January") || (ddlDOJMonth.SelectedItem.Text == "February") || (ddlDOJMonth.SelectedItem.Text == "March"))
                {
                    Year_Last = Temp_Years;
                }
                else
                {
                    Year_Last = Temp_Years;
                }
                FromDate = "01" + "/" + Month_Last + "/" + Year_Last;
                ToDate = Month_Total_days + "/" + Month_Last + "/" + Year_Last;

                DOJ_FDate = FromDate.ToString();
                DOJ_TDate = ToDate.ToString();

                //}
                //else
                //{
                //    Hffromdate.Value = "";
                //    HfTodate.Value = "";
                //}

            }
        }
        catch (Exception ex)
        {

        }
    }

    private void Month_Wise_Employee_Join()
    {
        try
        {
            DataTable DT1 = new DataTable();
            DataTable dt = new DataTable();
            string query = "";

            query = "Select isnull([Yes],0) as YES,isnull([No],0) as No,Wages from ";
            query = query + "(select (IsActive) as Shift_Join, count(EmpNo) as present,Wages ";
            query = query + "from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
            query = query + " And DATEPART(yyyy, (CONVERT(DATETIME,DOJ, 103))) <= DATEPART(yyyy, GETDATE()) ";
            query = query + "group by  IsActive,Wages ) as p  pivot (max(present)";
            query = query + " for Shift_Join in ( [Yes],[No] )) as pvtt";

            string SSQL = "";

            Load_DOJ_TwoDates();

            SSQL = " Select CatName,Count(ExistingCode)[DOJ] from Employee_Mst where CompCode='" + SessionCcode + "' ";
            SSQL = SSQL + " and LocCode='" + SessionLcode + "' and IsActive='Yes' ";
            SSQL = SSQL + " and CONVERT(Date,DOJ,105)>=CONVERT(Date,'" + DOJ_FDate + "',105) ";
            SSQL = SSQL + " and CONVERT(Date,DOJ,105)<=CONVERT(Date,'" + DOJ_TDate + "',105) ";
            SSQL = SSQL + " Group by CatName ";

            DT1 = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT1.Rows.Count != 0)
            {
                Current_Year_Emp_Join.DataSource = DT1;
                Current_Year_Emp_Join.Series["Series1"].XValueMember = "CatName";
                Current_Year_Emp_Join.Series["Series1"].YValueMembers = "DOJ";

                this.Current_Year_Emp_Join.Series[0]["PieLabelStyle"] = "Outside";
                this.Current_Year_Emp_Join.ChartAreas[0].Area3DStyle.Enable3D = false;
                this.Current_Year_Emp_Join.ChartAreas[0].Area3DStyle.Inclination = 50;
                this.Current_Year_Emp_Join.Series[0].BorderWidth = 1;
                this.Current_Year_Emp_Join.Series[0].BorderColor = System.Drawing.Color.FromArgb(26, 59, 105);
                this.Current_Year_Emp_Join.Series[0].Color = System.Drawing.Color.Yellow;
                this.Current_Year_Emp_Join.Legends.Clear();
                this.Current_Year_Emp_Join.Legends.Add("Legend1");
                this.Current_Year_Emp_Join.Legends[0].Enabled = true;
                this.Current_Year_Emp_Join.Legends[0].Docking = Docking.Bottom;
                this.Current_Year_Emp_Join.Legends[0].Alignment = System.Drawing.StringAlignment.Center;
                this.Current_Year_Emp_Join.Series[0].LegendText = "NEW";
                this.Current_Year_Emp_Join.ChartAreas["ChartArea1"].AxisX.MajorGrid.Enabled = false;
                this.Current_Year_Emp_Join.ChartAreas["ChartArea1"].AxisY.MajorGrid.Enabled = false;
                this.Current_Year_Emp_Join.ChartAreas["ChartArea1"].AxisX.MajorTickMark.Enabled = false;
                this.Current_Year_Emp_Join.ChartAreas["ChartArea1"].AxisY.MajorTickMark.Enabled = false;
                //this.Current_Month_Sale_Chart.DataManipulator.Sort(PointSortOrder.Descending, Chart2.Series[0]);
                Current_Year_Emp_Join.DataBind();
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void btnNewJoin_Click(object sender, EventArgs e)
    {
        Month_Wise_Employee_Join();
    }

    public void Load_DOR_TwoDates()
    {
        try
        {
            if (ddlDORMonth.SelectedItem.Text != "-Select-")
            {
                //if (ddlYear.SelectedValue != "-select-")
                //{
                decimal Month_Total_days = 0;
                string Month_Last = "";
                string Year_Last = "0";
                string Temp_Years = "";
                string[] Years;
                string FromDate = "";
                string ToDate = "";

                Temp_Years = ddlDORYear.SelectedValue;
                // Years = Temp_Years.Split('-');
                if ((ddlDORMonth.SelectedValue == "01") || (ddlDORMonth.SelectedValue == "03") || (ddlDORMonth.SelectedValue == "05") || (ddlDORMonth.SelectedValue == "07") || (ddlDORMonth.SelectedValue == "08") || (ddlDORMonth.SelectedValue == "10") || (ddlDOJMonth.SelectedValue == "12"))
                {
                    Month_Total_days = 31;
                }
                else if ((ddlDORMonth.SelectedValue == "04") || (ddlDORMonth.SelectedValue == "06") || (ddlDORMonth.SelectedValue == "09") || (ddlDORMonth.SelectedValue == "11"))
                {
                    Month_Total_days = 30;
                }

                else if (ddlDORMonth.SelectedValue == "02")
                {
                    int yrs = (Convert.ToInt32(Temp_Years));
                    if ((yrs % 4) == 0)
                    {
                        Month_Total_days = 29;
                    }
                    else
                    {
                        Month_Total_days = 28;
                    }
                }
                switch (ddlDORMonth.SelectedItem.Text)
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

                if ((ddlDORMonth.SelectedItem.Text == "January") || (ddlDORMonth.SelectedItem.Text == "February") || (ddlDORMonth.SelectedItem.Text == "March"))
                {
                    Year_Last = Temp_Years;
                }
                else
                {
                    Year_Last = Temp_Years;
                }
                FromDate = "01" + "/" + Month_Last + "/" + Year_Last;
                ToDate = Month_Total_days + "/" + Month_Last + "/" + Year_Last;

                DOR_FDate = FromDate.ToString();
                DOR_TDate = ToDate.ToString();

                //}
                //else
                //{
                //    Hffromdate.Value = "";
                //    HfTodate.Value = "";
                //}

            }
        }
        catch (Exception ex)
        {

        }
    }

    private void Month_Wise_Employee_DOR()
    {
        try
        {
            DataTable DT1 = new DataTable();
            DataTable dt = new DataTable();
            string query = "";

            query = "Select isnull([Yes],0) as YES,isnull([No],0) as No,Wages from ";
            query = query + "(select (IsActive) as Shift_Join, count(EmpNo) as present,Wages ";
            query = query + "from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
            query = query + " And DATEPART(yyyy, (CONVERT(DATETIME,DOJ, 103))) <= DATEPART(yyyy, GETDATE()) ";
            query = query + "group by  IsActive,Wages ) as p  pivot (max(present)";
            query = query + " for Shift_Join in ( [Yes],[No] )) as pvtt";

            string SSQL = "";
            Load_DOR_TwoDates();
            SSQL = " Select CatName,Count(ExistingCode)[DOR] from Employee_Mst where CompCode='" + SessionCcode + "'  ";
            SSQL = SSQL + " and LocCode='" + SessionLcode + "' and IsActive='No'  ";
            SSQL = SSQL + " and CONVERT(Date,DOJ,105)>=CONVERT(Date,'" + DOR_FDate + "',105) ";
            SSQL = SSQL + " and CONVERT(Date,DOJ,105)<=CONVERT(Date,'" + DOR_TDate + "',105) ";
            SSQL = SSQL + " Group by CatName ";

            DT1 = objdata.RptEmployeeMultipleDetails(SSQL);


            Current_Year_Emp_Left.DataSource = DT1;
            Current_Year_Emp_Left.Series["Series1"].XValueMember = "CatName";
            Current_Year_Emp_Left.Series["Series1"].YValueMembers = "DOR";

            this.Current_Year_Emp_Left.Series[0]["PieLabelStyle"] = "Outside";
            this.Current_Year_Emp_Left.ChartAreas[0].Area3DStyle.Enable3D = false;
            this.Current_Year_Emp_Left.ChartAreas[0].Area3DStyle.Inclination = 50;
            this.Current_Year_Emp_Left.Series[0].BorderWidth = 1;
            this.Current_Year_Emp_Left.Series[0].BorderColor = System.Drawing.Color.FromArgb(26, 59, 105);
            this.Current_Year_Emp_Left.Series[0].Color = System.Drawing.Color.Red;
            this.Current_Year_Emp_Left.Legends.Clear();
            this.Current_Year_Emp_Left.Legends.Add("Legend1");
            this.Current_Year_Emp_Left.Legends[0].Enabled = true;
            this.Current_Year_Emp_Left.Legends[0].Docking = Docking.Bottom;
            this.Current_Year_Emp_Left.Legends[0].Alignment = System.Drawing.StringAlignment.Center;
            this.Current_Year_Emp_Left.Series[0].LegendText = "NEW";
            this.Current_Year_Emp_Left.ChartAreas["ChartArea1"].AxisX.MajorGrid.Enabled = false;
            this.Current_Year_Emp_Left.ChartAreas["ChartArea1"].AxisY.MajorGrid.Enabled = false;
            this.Current_Year_Emp_Left.ChartAreas["ChartArea1"].AxisX.MajorTickMark.Enabled = false;
            this.Current_Year_Emp_Left.ChartAreas["ChartArea1"].AxisY.MajorTickMark.Enabled = false;
            //this.Current_Month_Sale_Chart.DataManipulator.Sort(PointSortOrder.Descending, Chart2.Series[0]);
            Current_Year_Emp_Left.DataBind();

        }
        catch (Exception ex)
        {

        }
    }

    protected void btnDOR_Click(object sender, EventArgs e)
    {
        Month_Wise_Employee_DOR();
    }

    protected void btnempChart_Click(object sender, EventArgs e)
    {

        DataTable dt = new DataTable();
        string query = "";

        query = "Select isnull([Yes],0) as YES,isnull([No],0) as No,Wages from ";
        query = query + "(select (IsActive) as Shift_Join, count(EmpNo) as present,Wages ";
        query = query + "from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";

        if (ddlMonth.Text != "--Select--")
        {
            query = query + " And DATENAME(MONTH, CONVERT(DATETIME,DOJ, 103))='" + ddlMonth.Text + "'";
            query = query + " And DATENAME(MONTH, CONVERT(DATETIME,DOJ, 103))='" + ddlMonth.Text + "'";
        }

        query = query + "group by  IsActive,Wages ) as p  pivot (max(present)";
        query = query + " for Shift_Join in ( [Yes],[No] )) as pvtt";

        dt = objdata.RptEmployeeMultipleDetails(query);

        if (dt.Rows.Count != 0)
        {
            Current_Year_Emp_Join.DataSource = dt;
            Current_Year_Emp_Join.Series["Series1"].XValueMember = "Wages";
            Current_Year_Emp_Join.Series["Series1"].YValueMembers = "YES";

            this.Current_Year_Emp_Join.Series[0]["PieLabelStyle"] = "Outside";
            this.Current_Year_Emp_Join.ChartAreas[0].Area3DStyle.Enable3D = false;
            this.Current_Year_Emp_Join.ChartAreas[0].Area3DStyle.Inclination = 1;
            this.Current_Year_Emp_Join.Series[0].BorderWidth = 1;
            this.Current_Year_Emp_Join.Series[0].BorderColor = System.Drawing.Color.FromArgb(26, 59, 105);
            //this.Current_Year_Emp_Join.Legends.Add("Legend1");
            this.Current_Year_Emp_Join.Legends[0].Enabled = true;
            this.Current_Year_Emp_Join.Legends[0].Docking = Docking.Bottom;
            this.Current_Year_Emp_Join.Legends[0].Alignment = System.Drawing.StringAlignment.Center;
            this.Current_Year_Emp_Join.Series[0].LegendText = "NEW";

            this.Current_Year_Emp_Join.ChartAreas["ChartArea1"].AxisX.MajorGrid.Enabled = false;
            this.Current_Year_Emp_Join.ChartAreas["ChartArea1"].AxisY.MajorGrid.Enabled = false;
            this.Current_Year_Emp_Join.ChartAreas["ChartArea1"].AxisX.MajorTickMark.Enabled = false;
            this.Current_Year_Emp_Join.ChartAreas["ChartArea1"].AxisY.MajorTickMark.Enabled = false;


            Current_Year_Emp_Join.DataBind();


            Current_Year_Emp_Left.DataSource = dt;
            Current_Year_Emp_Left.Series["Series1"].XValueMember = "Wages";
            Current_Year_Emp_Left.Series["Series1"].YValueMembers = "NO";

            this.Current_Year_Emp_Left.Series[0]["PieLabelStyle"] = "Outside";
            this.Current_Year_Emp_Left.ChartAreas[0].Area3DStyle.Enable3D = false;
            this.Current_Year_Emp_Left.ChartAreas[0].Area3DStyle.Inclination = 1;
            this.Current_Year_Emp_Left.Series[0].BorderWidth = 1;
            this.Current_Year_Emp_Left.Series[0].BorderColor = System.Drawing.Color.FromArgb(26, 59, 105);
            // this.Current_Year_Emp_Left.Legends.Add("Legend1");
            this.Current_Year_Emp_Left.Legends[0].Enabled = true;
            this.Current_Year_Emp_Left.Legends[0].Docking = Docking.Bottom;
            this.Current_Year_Emp_Left.Legends[0].Alignment = System.Drawing.StringAlignment.Center;
            this.Current_Year_Emp_Left.Series[0].LegendText = "LEFT";

            this.Current_Year_Emp_Left.ChartAreas["ChartArea1"].AxisX.MajorGrid.Enabled = false;
            this.Current_Year_Emp_Left.ChartAreas["ChartArea1"].AxisY.MajorGrid.Enabled = false;
            this.Current_Year_Emp_Left.ChartAreas["ChartArea1"].AxisX.MajorTickMark.Enabled = false;
            this.Current_Year_Emp_Left.ChartAreas["ChartArea1"].AxisY.MajorTickMark.Enabled = false;
            Current_Year_Emp_Left.DataBind();


        }

        DataTable DT = new DataTable();

        query = "Select Wages ,count(EmpNo) as present ";
        query = query + " from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        query = query + " And IsActive='Yes' ";

        if (ddlMonth.Text != "--Select--")
        {
            query = query + " And DATENAME(MONTH, CONVERT(DATETIME,DOJ, 103))='" + ddlMonth.Text + "'";
            query = query + " And DATENAME(MONTH, CONVERT(DATETIME,DOJ, 103))='" + ddlMonth.Text + "'";
        }
        query = query + " group by Wages";

        DT = objdata.RptEmployeeMultipleDetails(query);


        if (DT.Rows.Count != 0)
        {


            Employee_Strength_DeptWise.DataSource = DT;

            Employee_Strength_DeptWise.Series["Series1"].XValueMember = "Wages";
            Employee_Strength_DeptWise.Series["Series1"].YValueMembers = "present";


            this.Employee_Strength_DeptWise.Series[0]["PieLabelStyle"] = "Inside";
            this.Employee_Strength_DeptWise.ChartAreas[0].Area3DStyle.Enable3D = false;
            this.Employee_Strength_DeptWise.ChartAreas[0].Area3DStyle.Inclination = 60;
            this.Employee_Strength_DeptWise.Series[0].BorderWidth = 1;
            this.Employee_Strength_DeptWise.Series[0].BorderColor = System.Drawing.Color.FromArgb(26, 59, 105);
            this.Employee_Strength_DeptWise.Legends.Clear();
            this.Employee_Strength_DeptWise.Legends.Add("Legend1");
            this.Employee_Strength_DeptWise.Legends[0].Enabled = true;
            this.Employee_Strength_DeptWise.Legends[0].Docking = Docking.Bottom;
            this.Employee_Strength_DeptWise.Legends[0].Alignment = System.Drawing.StringAlignment.Center;
            this.Employee_Strength_DeptWise.Series[0].LegendText = "PERCENT";
            this.Employee_Strength_DeptWise.ChartAreas["ChartArea2"].AxisX.MajorGrid.Enabled = false;
            this.Employee_Strength_DeptWise.ChartAreas["ChartArea2"].AxisY.MajorGrid.Enabled = false;
            this.Employee_Strength_DeptWise.ChartAreas["ChartArea2"].AxisX.MajorTickMark.Enabled = false;
            this.Employee_Strength_DeptWise.ChartAreas["ChartArea2"].AxisY.MajorTickMark.Enabled = false;
            //this.Current_Month_Sale_Chart.DataManipulator.Sort(PointSortOrder.Descending, Chart2.Series[0]);
            Employee_Strength_DeptWise.DataBind();

        }

    }

}