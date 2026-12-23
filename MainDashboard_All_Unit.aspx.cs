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

public partial class MainDashboard_All_Unit : System.Web.UI.Page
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

        if (!IsPostBack)
        {
            Page.Title = "PREMIER:: Dashboard";

            Initial_Data_EmpStrength();

            txtShiftDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            txtOnRollStrength.Text = DateTime.Now.ToString("dd/MM/yyyy");

            string SSQL = "";

            SSQL = "Select * From Admin_User_Rights where CompCode = '" + Session["Ccode"].ToString() + "' And ";
            SSQL = SSQL + " LocCode = '" + Session["Lcode"].ToString() + "' And ";
            SSQL = SSQL + " UserName = '" + Session["Usernmdisplay"].ToString() + "' And ModuleID = '1' And MenuID = '1' ";
            SSQL = SSQL + " And FormName = 'Dash board' And ViewRights = '1'";

            DataTable DTDash = new DataTable();

            DTDash = objdata.RptEmployeeMultipleDetails(SSQL);

            All_Unit_Employee_Strength();
            All_Unit_OnRoll_Employee_Strength();
        }
        Load_OLD_data_EmpStrength();
        Load_OLD_data_OnRollStrength();
    }

    private void Load_OLD_data_EmpStrength()
    {
        DataTable dt = new DataTable();
        dt = (DataTable)ViewState["EmpStrength"];
        Repeater2.DataSource = dt;
        Repeater2.DataBind();
    }

    private void Initial_Data_EmpStrength()
    {
        DataTable dt = new DataTable();

        dt.Columns.Add(new DataColumn("UnitName", typeof(string)));
        dt.Columns.Add(new DataColumn("Employee_Strength", typeof(string)));

        Repeater2.DataSource = dt;
        Repeater2.DataBind();
        ViewState["EmpStrength"] = Repeater2.DataSource;
    }

    private void Load_OLD_data_OnRollStrength()
    {
        DataTable dt = new DataTable();
        dt = (DataTable)ViewState["OnRollStrength"];
        Repeater1.DataSource = dt;
        Repeater1.DataBind();
    }

    private void Initial_Data_OnRollStrength()
    {
        DataTable dt = new DataTable();

        dt.Columns.Add(new DataColumn("UnitName", typeof(string)));
        dt.Columns.Add(new DataColumn("Employee_Strength", typeof(string)));

        Repeater1.DataSource = dt;
        Repeater1.DataBind();
        ViewState["OnRollStrength"] = Repeater1.DataSource;
    }

    protected void btnShiftWist_Click(object sender, EventArgs e)
    {
        All_Unit_Employee_Strength();
        All_Unit_OnRoll_Employee_Strength();
    }

    private void All_Unit_Employee_Strength()
    {
        try
        {
            string SSQL = "";
            DataTable DT = new DataTable();

            SSQL = " Select P.LocCode[UnitName],Count(P.EmpCount)[Employee_Strength] from ( ";
            SSQL = SSQL + " Select distinct LocCode,MachineID[EmpCount] from LogTime_IN Where LocCode Not in ('PRECOT - B') ";
            SSQL = SSQL + " And Convert(Date,TimeIN,105)=Convert(Date,'" + txtShiftDate.Text + "',105)";
            SSQL = SSQL + " ) P Group by LocCode Order by P.LocCode ";

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            ViewState["EmpStrength"] = DT;
            Repeater2.DataSource = DT;
            Repeater2.DataBind();

            Employee_Attendance_ShiftWise.DataSource = DT;

            Employee_Attendance_ShiftWise.Series["sreShiftWise"].XValueMember = "UnitName";
            Employee_Attendance_ShiftWise.Series["sreShiftWise"].YValueMembers = "Employee_Strength";

            this.Employee_Attendance_ShiftWise.Series[0]["PieLabelStyle"] = "Inside";
            this.Employee_Attendance_ShiftWise.ChartAreas[0].Area3DStyle.Enable3D = false;
            this.Employee_Attendance_ShiftWise.ChartAreas[0].Area3DStyle.Inclination = 60;
            this.Employee_Attendance_ShiftWise.Series[0].BorderWidth = 1;
            this.Employee_Attendance_ShiftWise.Series[0].BorderColor = System.Drawing.Color.Red;
            this.Employee_Attendance_ShiftWise.Series[0].Color = System.Drawing.Color.MistyRose;
            this.Employee_Attendance_ShiftWise.Legends.Clear();
            this.Employee_Attendance_ShiftWise.Legends.Add("Legend2");
            this.Employee_Attendance_ShiftWise.Legends[0].Enabled = true;
            this.Employee_Attendance_ShiftWise.Legends[0].Docking = Docking.Bottom;
            this.Employee_Attendance_ShiftWise.Legends[0].Alignment = System.Drawing.StringAlignment.Center;
            this.Employee_Attendance_ShiftWise.Series[0].LegendText = "Unit Strength";
            this.Employee_Attendance_ShiftWise.ChartAreas["crtShiftWise"].AxisX.MajorGrid.Enabled = false;
            this.Employee_Attendance_ShiftWise.ChartAreas["crtShiftWise"].AxisY.MajorGrid.Enabled = false;
            this.Employee_Attendance_ShiftWise.ChartAreas["crtShiftWise"].AxisX.MajorTickMark.Enabled = false;
            this.Employee_Attendance_ShiftWise.ChartAreas["crtShiftWise"].AxisY.MajorTickMark.Enabled = false;
            //this.Current_Month_Sale_Chart.DataManipulator.Sort(PointSortOrder.Descending, Chart2.Series[0]);

            Employee_Attendance_ShiftWise.DataBind();

            DataTable DT_Tot_Strength = new DataTable();

            SSQL = " Select isnull(Count(P.EmpCount),'0')[Employee_Strength] from ( ";
            SSQL = SSQL + " Select distinct LocCode,MachineID[EmpCount] from LogTime_IN Where LocCode Not in ('PRECOT - B') ";
            SSQL = SSQL + " And Convert(Date,TimeIN,105)=Convert(Date,'" + txtShiftDate.Text + "',105))P ";

            DT_Tot_Strength = objdata.RptEmployeeMultipleDetails(SSQL);
            lblTotalPresent.Text = "";
            lblTotalPresent.Text = "All Unit Present Strength : ";
            lblTotalPresent.Text = lblTotalPresent.Text + DT_Tot_Strength.Rows[0]["Employee_Strength"].ToString();

        }
        catch (Exception ex)
        {

        }
    }

    private void All_Unit_OnRoll_Employee_Strength()
    {
        try
        {
            string SSQL = "";
            DataTable DT = new DataTable();

            SSQL = "Select LocCode[UnitName],Count(EmpNo)[Employee_Strength] from Employee_MST ";
            SSQL = SSQL + " Where (IsActive='Yes' or ";
            SSQL = SSQL + " CONVERT(DATETIME,DOR,103) >= CONVERT(DATETIME,'" + Convert.ToDateTime(txtShiftDate.Text).ToString("dd/MM/yyyy") + "',103))";
            SSQL = SSQL + " Group by LocCode Order By LocCode ";

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            ViewState["OnRollStrength"] = DT;
            Repeater1.DataSource = DT;
            Repeater1.DataBind();

            ChrOnRollStrength.DataSource = DT;

            ChrOnRollStrength.Series["sreTotOnRoll"].XValueMember = "UnitName";
            ChrOnRollStrength.Series["sreTotOnRoll"].YValueMembers = "Employee_Strength";

            this.ChrOnRollStrength.Series[0]["PieLabelStyle"] = "Inside";
            this.ChrOnRollStrength.ChartAreas[0].Area3DStyle.Enable3D = false;
            this.ChrOnRollStrength.ChartAreas[0].Area3DStyle.Inclination = 60;
            this.ChrOnRollStrength.Series[0].BorderWidth = 1;
            this.ChrOnRollStrength.Series[0].BorderColor = System.Drawing.Color.Blue;
            this.ChrOnRollStrength.Series[0].Color = System.Drawing.Color.LightBlue;
            this.ChrOnRollStrength.Legends.Clear();
            this.ChrOnRollStrength.Legends.Add("Legend2");
            this.ChrOnRollStrength.Legends[0].Enabled = true;
            this.ChrOnRollStrength.Legends[0].Docking = Docking.Bottom;
            this.ChrOnRollStrength.Legends[0].Alignment = System.Drawing.StringAlignment.Center;
            this.ChrOnRollStrength.Series[0].LegendText = "Unit OnRoll Strength";
            this.ChrOnRollStrength.ChartAreas["crtTotOnRoll"].AxisX.MajorGrid.Enabled = false;
            this.ChrOnRollStrength.ChartAreas["crtTotOnRoll"].AxisY.MajorGrid.Enabled = false;
            this.ChrOnRollStrength.ChartAreas["crtTotOnRoll"].AxisX.MajorTickMark.Enabled = false;
            this.ChrOnRollStrength.ChartAreas["crtTotOnRoll"].AxisY.MajorTickMark.Enabled = false;
            //this.Current_Month_Sale_Chart.DataManipulator.Sort(PointSortOrder.Descending, Chart2.Series[0]);

            ChrOnRollStrength.DataBind();

            DataTable DT_Tot_Strength = new DataTable();

            SSQL = "Select Count(EmpNo)[Employee_Strength] from Employee_MST ";
            SSQL = SSQL + " Where (IsActive='Yes' or ";
            SSQL = SSQL + " CONVERT(DATETIME,DOR,103) >= CONVERT(DATETIME,'" + Convert.ToDateTime(txtShiftDate.Text).ToString("dd/MM/yyyy") + "',103))";

            DT_Tot_Strength = objdata.RptEmployeeMultipleDetails(SSQL);

            lblTotOnRollStrength.Text = "";
            lblTotOnRollStrength.Text = "All Unit OnRoll Strength : ";
            lblTotOnRollStrength.Text = lblTotOnRollStrength.Text + DT_Tot_Strength.Rows[0]["Employee_Strength"].ToString();

        }
        catch (Exception ex)
        {

        }
    }

    protected void btnTotOnRoll_Click(object sender, EventArgs e)
    {
        All_Unit_OnRoll_Employee_Strength();
    }

}