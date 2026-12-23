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


public partial class MainDashboard : System.Web.UI.Page
{

    BALDataAccess objdata = new BALDataAccess();
    string SessionCcode;
    string SessionLcode;
    string SessionUserID;
    string SessionUserName;
    string SessionFinYearCode;
    string SessionFinYearVal;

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
            Page.Title = "HR ERP :: Dashboard";
            //HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Link_DashBoard"));
            //li.Attributes.Add("class", "droplink active open");

            string SSQL = "";

            SSQL = "Select * From Admin_User_Rights where CompCode = '" + Session["Ccode"].ToString() + "' And ";
            SSQL = SSQL + " LocCode = '" + Session["Lcode"].ToString() + "' And ";
            SSQL = SSQL + " UserName = '" + Session["Usernmdisplay"].ToString() + "' And ModuleID = '1' And MenuID = '1' ";
            SSQL = SSQL + " And FormName = 'Dash board' And ViewRights = '1'";

            DataTable DTDash = new DataTable();

            DTDash = objdata.RptEmployeeMultipleDetails(SSQL);
            //Load_Barchart();
            //Load_Pie_Chart();
            Current_Employee_Strength_Departmentwise();
            Current_Employee_Attendance_Departmentwise();
            Current_Year_Employee_Join();
            if (SessionUserID.ToString() == "Scoto")
            {
                //Load_Barchart();
                //Load_Pie_Chart();
                Current_Employee_Strength_Departmentwise();
                Current_Employee_Attendance_Departmentwise();
                Current_Year_Employee_Join();
            }
            else
            {
                if (DTDash.Rows.Count > 0)
                {
                    //Load_Barchart();
                    //Load_Pie_Chart();

                    Current_Employee_Strength_Departmentwise();
                    Current_Employee_Attendance_Departmentwise();
                    Current_Year_Employee_Join();
                }
            }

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

    private void Current_Employee_Strength_Departmentwise()
    {
        DataTable dt = new DataTable();
        string query = "";

        query = "Select Wages ,count(EmpNo) as present ";
        query = query + " from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        query = query + " And IsActive='Yes' ";
        query = query + " group by Wages";

        dt = objdata.RptEmployeeMultipleDetails(query);
        Employee_Strength_DeptWise.DataSource = dt;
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

    private void Current_Employee_Attendance_Departmentwise()
    {

        DataTable dt = new DataTable();
        string query = "";
        DataTable DT_Date = new DataTable();
        DateTime Curr_Date = new DateTime();

        query = "Select GetDate() as CurrDate";
        DT_Date = objdata.RptEmployeeMultipleDetails(query);
        if (DT_Date.Rows.Count != 0)
        {
            Curr_Date = Convert.ToDateTime(DT_Date.Rows[0]["CurrDate"].ToString()).AddDays(-1);//DT_Date.Rows[0]["CurrDate"].ToString()
        }


        query = "Select E.Wages ,count(E.MachineID) as present ";
        query = query + " from LogTime_Days L inner Join Employee_Mst E On L.CompCode=E.CompCode And L.LocCode=E.LocCode And L.ExistingCode=E.ExistingCode";
        query = query + " where E.CompCode='" + SessionCcode + "' And E.LocCode='" + SessionLcode + "'";
        //query = query + " And Attn_Date_Str='01/12/2017' And Present!='0.0'";
        query = query + " And L.Attn_Date_Str='" + Curr_Date.ToString("dd/MM/yyyy") + "' And L.Present!='0.0'";
        query = query + " group by E.Wages";

        dt = objdata.RptEmployeeMultipleDetails(query);
        Employee_Attendance_DeptWise.DataSource = dt;
        Employee_Attendance_DeptWise.Series["Series1"].XValueMember = "Wages";
        Employee_Attendance_DeptWise.Series["Series1"].YValueMembers = "present";

        this.Employee_Attendance_DeptWise.Series[0]["PieLabelStyle"] = "Outside";
        this.Employee_Attendance_DeptWise.ChartAreas[0].Area3DStyle.Enable3D = false;
        this.Employee_Attendance_DeptWise.ChartAreas[0].Area3DStyle.Inclination = 50;
        this.Employee_Attendance_DeptWise.Series[0].BorderWidth = 1;
        this.Employee_Attendance_DeptWise.Series[0].BorderColor = System.Drawing.Color.FromArgb(26, 59, 105);
        this.Employee_Attendance_DeptWise.Legends.Clear();
        this.Employee_Attendance_DeptWise.Legends.Add("Legend1");
        this.Employee_Attendance_DeptWise.Legends[0].Enabled = true;
        this.Employee_Attendance_DeptWise.Legends[0].Docking = Docking.Bottom;
        this.Employee_Attendance_DeptWise.Legends[0].Alignment = System.Drawing.StringAlignment.Center;
        this.Employee_Attendance_DeptWise.Series[0].LegendText = "PERCENT";
        this.Employee_Attendance_DeptWise.ChartAreas["ChartArea2"].AxisX.MajorGrid.Enabled = false;
        this.Employee_Attendance_DeptWise.ChartAreas["ChartArea2"].AxisY.MajorGrid.Enabled = false;
        this.Employee_Attendance_DeptWise.ChartAreas["ChartArea2"].AxisX.MajorTickMark.Enabled = false;
        this.Employee_Attendance_DeptWise.ChartAreas["ChartArea2"].AxisY.MajorTickMark.Enabled = false;
        //this.Current_Month_Sale_Chart.DataManipulator.Sort(PointSortOrder.Descending, Chart2.Series[0]);
        Employee_Attendance_DeptWise.DataBind();
    }

    private void Current_Year_Employee_Join()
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
        DT1 = objdata.RptEmployeeMultipleDetails(query);

        if (DT1.Rows.Count != 0)
        {
            Current_Year_Emp_Join.DataSource = DT1;
            Current_Year_Emp_Join.Series["Series1"].XValueMember = "Wages";
            Current_Year_Emp_Join.Series["Series1"].YValueMembers = "YES";

            this.Current_Year_Emp_Join.Series[0]["PieLabelStyle"] = "Outside";
            this.Current_Year_Emp_Join.ChartAreas[0].Area3DStyle.Enable3D = false;
            this.Current_Year_Emp_Join.ChartAreas[0].Area3DStyle.Inclination = 50;
            this.Current_Year_Emp_Join.Series[0].BorderWidth = 1;
            this.Current_Year_Emp_Join.Series[0].BorderColor = System.Drawing.Color.FromArgb(26, 59, 105);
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

            Current_Year_Emp_Left.DataSource = DT1;
            Current_Year_Emp_Left.Series["Series1"].XValueMember = "Wages";
            Current_Year_Emp_Left.Series["Series1"].YValueMembers = "NO";

            this.Current_Year_Emp_Left.Series[0]["PieLabelStyle"] = "Outside";
            this.Current_Year_Emp_Left.ChartAreas[0].Area3DStyle.Enable3D = false;
            this.Current_Year_Emp_Left.ChartAreas[0].Area3DStyle.Inclination = 50;
            this.Current_Year_Emp_Left.Series[0].BorderWidth = 1;
            this.Current_Year_Emp_Left.Series[0].BorderColor = System.Drawing.Color.FromArgb(26, 59, 105);
            this.Current_Year_Emp_Left.Legends.Clear();
            this.Current_Year_Emp_Left.Legends.Add("Legend1");
            this.Current_Year_Emp_Left.Legends[0].Enabled = true;
            this.Current_Year_Emp_Left.Legends[0].Docking = Docking.Bottom;
            this.Current_Year_Emp_Left.Legends[0].Alignment = System.Drawing.StringAlignment.Center;
            this.Current_Year_Emp_Left.Series[0].LegendText = "LEFT";
            this.Current_Year_Emp_Left.ChartAreas["ChartArea1"].AxisX.MajorGrid.Enabled = false;
            this.Current_Year_Emp_Left.ChartAreas["ChartArea1"].AxisY.MajorGrid.Enabled = false;
            this.Current_Year_Emp_Left.ChartAreas["ChartArea1"].AxisX.MajorTickMark.Enabled = false;
            this.Current_Year_Emp_Left.ChartAreas["ChartArea1"].AxisY.MajorTickMark.Enabled = false;
            //this.Current_Month_Sale_Chart.DataManipulator.Sort(PointSortOrder.Descending, Chart2.Series[0]);
            Current_Year_Emp_Left.DataBind();
        }



    }
}