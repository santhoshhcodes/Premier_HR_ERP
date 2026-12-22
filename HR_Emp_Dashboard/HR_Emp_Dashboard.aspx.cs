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
using System.Collections;
using System.Drawing;

public partial class HR_Emp_Dashboard_HR_Emp_Dashboard : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();
    string SessionCcode;
    string SessionLcode;
    string SessionUserID;
    string SessionUserName;
    string SessionFinYearCode;
    string SessionFinYearVal;
    Hashtable HolidayList;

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
        //SessionFinYearVal = Session["FinYear"].ToString();

        string Current_Date_Str = "";
        string To_Date_Str = "";

        string[] Date_Spilit;
        DataTable DT_K = new DataTable();
        DT_K = objdata.RptEmployeeMultipleDetails("Select CONVERT(varchar(20),GETDATE(),103) as Date_Now");

        Date_Spilit = DT_K.Rows[0]["Date_Now"].ToString().Split('/');
        Current_Date_Str = "01/" + Date_Spilit[1].ToString() + "/" + Date_Spilit[2].ToString();
        HolidayList = Getholiday(Current_Date_Str);

        if (!IsPostBack)
        {
            Page.Title = "PREMIER HR :: Employee Dashboard";
            HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Link_DashBoard"));
            li.Attributes.Add("class", "droplink active open");
            Load_EmpNo_Det();
            txtCalendor_Date_Val.Value = DT_K.Rows[0]["Date_Now"].ToString();

            var lastDayOfMonth = DateTime.DaysInMonth(Convert.ToInt32(Date_Spilit[2].ToString()), Convert.ToInt32(Date_Spilit[1].ToString()));
            To_Date_Str = lastDayOfMonth.ToString() + "/" + Date_Spilit[1].ToString() + "/" + Date_Spilit[2].ToString();
            //Calendar1.Caption = "Month Attendance Details";
            Calendar1.FirstDayOfWeek = FirstDayOfWeek.Sunday;
            Calendar1.NextPrevFormat = NextPrevFormat.ShortMonth;
            Calendar1.TitleFormat = TitleFormat.Month;
            Calendar1.ShowGridLines = true;
            Calendar1.DayStyle.Height = new Unit(40);
            Calendar1.DayStyle.Width = new Unit(80);
            Calendar1.DayStyle.HorizontalAlign = HorizontalAlign.Center;
            Calendar1.DayStyle.VerticalAlign = VerticalAlign.Middle;
            Calendar1.OtherMonthDayStyle.BackColor = System.Drawing.Color.AliceBlue;

            // today's date is selected by default
            Select_Today_And_Show_Punch();

            Initial_Data_Referesh_Emp_Personal();
            Employee_Personal_Det();
            Initial_Data_Referesh_Emp_professional();
            Employee_professional_Det();
            Initial_Data_Referesh_Emp_Salary();
            Get_Employee_Salary_Det(Current_Date_Str, To_Date_Str);
            //late_();

        }

        Load_Data();
    }

    // Selects today's date on the calendar and shows its IN / OUT time
    private void Select_Today_And_Show_Punch()
    {
        Calendar1.SelectedDate = DateTime.Today;
        Show_Punch_Time(Calendar1.SelectedDate);
    }

    // Fills the IN / OUT time tiles for the given date
    private void Show_Punch_Time(DateTime dt)
    {
        if (txtEmp_No_Search.SelectedIndex <= 0)
        {
            txtINTime_Display.Text = "";
            txtOUTTime_Display.Text = "";
            return;
        }

        string query = "Select Multi_IN,Multi_OUT from LogTime_Days where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ExistingCode='" + txtEmp_No_Search.SelectedValue + "'";
        query = query + " And CONVERT(Datetime,Attn_Date,103)=CONVERT(Datetime,'" + dt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) + "',103)";
        DataTable DT_TI = objdata.RptEmployeeMultipleDetails(query);

        if (DT_TI.Rows.Count != 0)
        {
            txtINTime_Display.Text = "IN TIME : " + DT_TI.Rows[0]["Multi_IN"].ToString();
            txtOUTTime_Display.Text = "OUT TIME : " + DT_TI.Rows[0]["Multi_OUT"].ToString();
        }
        else
        {
            txtINTime_Display.Text = " NO PUNCHING";
            txtOUTTime_Display.Text = " NO PUNCHING";
        }
    }

    private void Load_Data()
    {
        DataTable dt = new DataTable();
        dt = (DataTable)ViewState["Emp_Personal_Table"];

        Repeater1.DataSource = dt;
        Repeater1.DataBind();

        dt = (DataTable)ViewState["Emp_professional_Table"];
        Repeater2.DataSource = dt;
        Repeater2.DataBind();

        dt = (DataTable)ViewState["Emp_Salary_Table"];
        Repeater3.DataSource = dt;
        Repeater3.DataBind();

    }

    private void Initial_Data_Referesh_Emp_Personal()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add(new DataColumn("Description", typeof(string)));
        dt.Columns.Add(new DataColumn("Emp_Value", typeof(string)));

        Repeater1.DataSource = dt;
        Repeater1.DataBind();
        ViewState["Emp_Personal_Table"] = Repeater1.DataSource;

        //dt = Repeater1.DataSource;
    }

    private void Initial_Data_Referesh_Emp_professional()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add(new DataColumn("Description", typeof(string)));
        dt.Columns.Add(new DataColumn("Emp_Value", typeof(string)));

        Repeater2.DataSource = dt;
        Repeater2.DataBind();
        ViewState["Emp_professional_Table"] = Repeater2.DataSource;

        //dt = Repeater1.DataSource;
    }

    private void Initial_Data_Referesh_Emp_Salary()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add(new DataColumn("Desc1", typeof(string)));
        dt.Columns.Add(new DataColumn("Value1", typeof(string)));
        dt.Columns.Add(new DataColumn("Desc2", typeof(string)));
        dt.Columns.Add(new DataColumn("Value2", typeof(string)));

        Repeater3.DataSource = dt;
        Repeater3.DataBind();
        ViewState["Emp_Salary_Table"] = Repeater3.DataSource;

        //dt = Repeater1.DataSource;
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

    private void Employee_Personal_Det()
    {
        string query = "";
        DataTable DT_Emp = new DataTable();
        DataTable DT_CH = new DataTable();
        string Pan_Query = "Select 'Pan Number' as Description,'' as Emp_Value";
        string Aadhar_Query = "Select 'Aadhar Number' as Description,'' as Emp_Value";

        query = "Select 'Pan Number' as Description,isnull(DocNo, '') as Emp_Value from Employee_Doc_Mst where CompCode = '" + SessionCcode + "' And LocCode = '" + SessionLcode + "' and ExistingCode = '" + txtEmp_No_Search.SelectedValue + "' And DocType = 'Pan Card'";
        DT_CH = objdata.RptEmployeeMultipleDetails(query);
        if (DT_CH.Rows.Count != 0) { Pan_Query = query; }

        query = "Select 'Aadhar Number' as Description,isnull(DocNo, '') as Emp_Value from Employee_Doc_Mst where CompCode = '" + SessionCcode + "' And LocCode = '" + SessionLcode + "' and ExistingCode = '" + txtEmp_No_Search.SelectedValue + "' And DocType = 'Adhar Card'";
        DT_CH = objdata.RptEmployeeMultipleDetails(query);
        if (DT_CH.Rows.Count != 0) { Aadhar_Query = query; }


        query = "Select * from (";
        query = query + " Select 'Name' as Description,FirstName as Emp_Value from Employee_mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ExistingCode='" + txtEmp_No_Search.SelectedValue + "'";
        query = query + " Union All";
        query = query + " Select 'Date of Birth' as Description,Convert(varchar(20), BirthDate,103) as Emp_Value from Employee_mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ExistingCode='" + txtEmp_No_Search.SelectedValue + "'";
        query = query + " Union All";
        query = query + " Select 'Gender' as Description,Gender as Emp_Value from Employee_mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ExistingCode='" + txtEmp_No_Search.SelectedValue + "'";
        query = query + " Union All";
        query = query + " Select 'Qualification' as Description,Qualification as Emp_Value from Employee_mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ExistingCode='" + txtEmp_No_Search.SelectedValue + "'";
        query = query + " Union All";
        query = query + " Select 'Nationality' as Description,Nationality as Emp_Value from Employee_mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ExistingCode='" + txtEmp_No_Search.SelectedValue + "'";
        query = query + " Union All";
        query = query + " Select 'Present Address' as Description,Address2 as Emp_Value from Employee_mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ExistingCode='" + txtEmp_No_Search.SelectedValue + "'";
        query = query + " Union All";
        query = query + " Select 'Permanent Address' as Description,Address1 as Emp_Value from Employee_mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ExistingCode='" + txtEmp_No_Search.SelectedValue + "'";
        query = query + " Union All";
        query = query + " " + Aadhar_Query;
        query = query + " Union All";
        query = query + " " + Pan_Query;
        query = query + " ) as P";
        DT_Emp = objdata.RptEmployeeMultipleDetails(query);

        Repeater1.DataSource = DT_Emp;
        Repeater1.DataBind();
        ViewState["Emp_Personal_Table"] = Repeater1.DataSource;

    }

    private void Employee_professional_Det()
    {
        string query = "";
        DataTable DT_Emp = new DataTable();
        DataTable DT_CH = new DataTable();

        query = "Select * from (";
        query = query + " Select 'Date of Joining' as Description,Convert(varchar(20), DOJ,103) as Emp_Value from Employee_mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ExistingCode='" + txtEmp_No_Search.SelectedValue + "'";
        query = query + " Union All";
        query = query + " Select 'Department' as Description,DeptName as Emp_Value from Employee_mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ExistingCode='" + txtEmp_No_Search.SelectedValue + "'";
        query = query + " Union All";
        query = query + " Select 'Sub Section' as Description,SubSection_Name as Emp_Value from Employee_mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ExistingCode='" + txtEmp_No_Search.SelectedValue + "'";
        query = query + " Union All";
        query = query + " Select 'Designation' as Description,Designation as Emp_Value from Employee_mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ExistingCode='" + txtEmp_No_Search.SelectedValue + "'";
        query = query + " Union All";
        query = query + " Select 'Reporting To' as Description,Report_Person_Name as Emp_Value from Employee_mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ExistingCode='" + txtEmp_No_Search.SelectedValue + "'";
        query = query + " Union All";
        query = query + " Select 'Present Experience' as Description,cast(((((convert(varchar(3),DATEDIFF(MONTH, DOJ, GETDATE())/12)) * 12) + convert(varchar(2),DATEDIFF(MONTH, DOJ, GETDATE()) % 12))) as varchar(20)) + ' Months' as Emp_Value from Employee_mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ExistingCode='" + txtEmp_No_Search.SelectedValue + "'";
        query = query + " Union All";
        query = query + " Select 'Previous Experience' as Description,cast(isnull(cast((sum(convert(int,WorkingYear - (WorkingYear % 1))) * 12) + (sum(case when right(cast(convert(int, (WorkingYear % 1) * 100) as decimal(18,2)),1) = 0 then cast(left(convert(int, (WorkingYear % 1) * 100),1) as decimal(18,2)) else cast(convert(int, (WorkingYear % 1) * 100) as decimal(18,2)) end)) as int),0) as varchar(50)) + ' Months' as Emp_Value ";
        query = query + " from Employee_ExpDet_Mst where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "' And ExistingCode='" + txtEmp_No_Search.SelectedValue + "'";
        //query = query + " Select 'Previous Experience' as Description,cast(isnull(cast(sum(convert(int,WorkingYear - (WorkingYear % 1))) + (sum(cast(left(convert(int, (WorkingYear % 1) * 100),1) as decimal(18,2))) / 12) as decimal(18,1)),0) as varchar(50)) + ' Years' as Emp_Value from Employee_ExpDet_Mst where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "' And ExistingCode='" + txtEmp_No_Search.SelectedValue + "'";
        query = query + " Union All";
        query = query + " Select 'UAN' as Description,UAN as Emp_Value from Employee_mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ExistingCode='" + txtEmp_No_Search.SelectedValue + "'";
        query = query + " Union All";
        query = query + " Select 'ESI' as Description, (case when Eligible_ESI='1' then ESINo else 'Not Applicable' end) as Emp_Value from Employee_mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ExistingCode='" + txtEmp_No_Search.SelectedValue + "'";
        query = query + " Union All";
        query = query + " Select 'Bank Account' as Description,AccountNo as Emp_Value from Employee_mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ExistingCode='" + txtEmp_No_Search.SelectedValue + "'";
        query = query + " ) as P";
        DT_Emp = objdata.RptEmployeeMultipleDetails(query);

        Repeater2.DataSource = DT_Emp;
        Repeater2.DataBind();
        ViewState["Emp_professional_Table"] = Repeater2.DataSource;

    }

    private void Get_Employee_Salary_Det(string From_Date_Str, string To_Date_Str)
    {
        string query = "";
        DataTable DT_SAL = new DataTable();

        string SSQL = "";
        string ft = "";
        string time = "";
        Double total = 0;
        string total2 = "00:00";
        string total3 = "00";
        string total5 = "00";
        string iu = "00";
        string ui = "00";
        string uis = "00";

        TimeSpan dr = new TimeSpan();
        TimeSpan tr = new TimeSpan();
        TimeSpan ts4 = new TimeSpan();
        string drs = "00.00";
        DataTable dt = new DataTable();

        //SSQL = "(Select LateIN from LogTime_Days where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ExistingCode='" + txtEmp_No_Search.SelectedValue + "'";
        //SSQL = SSQL + " And CONVERT(Datetime,Attn_Date,103) between CONVERT(Datetime,'" + From_Date_Str + "',103) And CONVERT(Datetime,'" + To_Date_Str + "',103) And LateIN <> '' And LateIN is not null)";
        //dt = objdata.RptEmployeeMultipleDetails(SSQL);
        //if (dt.Rows.Count != 0)
        //{
        //    string late = DateTime.Now.ToString();
        //    string Error = "";

        //    for (int i = 0; i < dt.Rows.Count; i++)
        //    {
        //        string hour1 = dt.Rows[i]["LateIN"].ToString();

        //        TimeSpan ts = new TimeSpan(int.Parse(hour1.Split(':')[0]), int.Parse(hour1.Split(':')[1]), 0);
        //        ts4 = ts4.Add(ts);

        //    }
        //    drs = ts4.TotalMinutes.ToString();
        //    //drs = Convert.ToDateTime(string.Format("{0:hh\\:mm}",ts4)).ToString("HH.mm"); 

        //}
        //else
        //{
        //    total3 = "00.00";
        //}

        query = "Select 'Fixed Working Days' as Desc1,(Select Count(*) from LogTime_Days where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ExistingCode='" + txtEmp_No_Search.SelectedValue + "'";
        query = query + " And CONVERT(Datetime,Attn_Date,103) between CONVERT(Datetime,'" + From_Date_Str + "',103) And CONVERT(Datetime,'" + To_Date_Str + "',103))";
        query = query + " - (Select Count(*) from LogTime_Days where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ExistingCode='" + txtEmp_No_Search.SelectedValue + "'";
        query = query + " And CONVERT(Datetime,Attn_Date,103) between CONVERT(Datetime,'" + From_Date_Str + "',103) And CONVERT(Datetime,'" + To_Date_Str + "',103) And Wh_Check='True') as Value1,";
        query = query + " 'Absent Days' as Desc2,(Select (Count(*)-sum(Present)) from LogTime_Days where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ExistingCode='" + txtEmp_No_Search.SelectedValue + "' And (Present='0.0' or Present='0.5') And (Present_Absent='Absent')";
        query = query + " And CONVERT(Datetime,Attn_Date_Str,103) between CONVERT(Datetime,'" + From_Date_Str + "',103) And CONVERT(Datetime,'" + To_Date_Str + "',103)) as Value2";
        query = query + " Union All";
        query = query + " Select 'Actual Working Days' as Desc1,B.Days as Value1,'Permission Minutes' as Desc2,(Select (sum(PerMin) * 60) from MstPermission where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
        query = query + " And EmpNo='" + txtEmp_No_Search.SelectedValue + "' And CONVERT(Datetime, FDate,103) between CONVERT(Datetime,'" + From_Date_Str + "',103) And CONVERT(Datetime,'" + To_Date_Str + "',103)) as Value2";
        query = query + " from SalaryDetails A inner join AttenanceDetails B on A.Ccode=B.Ccode And A.Lcode=b.Lcode And A.FinancialYear=B.FinancialYear And A.Month=B.Months And A.FromDate=B.FromDate And A.ToDate=B.ToDate And A.EmpNo=B.EmpNo";
        query = query + " inner join Employee_Mst C on A.Ccode=C.CompCode And A.Lcode=C.LocCode And A.EmpNo=c.EmpNo where A.Ccode='" + SessionCcode + "' And B.Ccode='" + SessionCcode + "' And C.CompCode='" + SessionCcode + "'";
        query = query + " And A.Lcode='" + SessionLcode + "' And B.Lcode='" + SessionLcode + "' And C.LocCode='" + SessionLcode + "' And A.EmpNo='" + txtEmp_No_Search.SelectedValue + "' And B.ExistingCode='" + txtEmp_No_Search.SelectedValue + "' And C.ExistingCode='" + txtEmp_No_Search.SelectedValue + "'";
        query = query + " And CONVERT(Datetime,A.FromDate,103) = CONVERT(Datetime,'" + From_Date_Str + "',103) And CONVERT(Datetime,A.ToDate,103) = CONVERT(Datetime,'" + To_Date_Str + "',103)";
        query = query + " And CONVERT(Datetime,B.FromDate,103) = CONVERT(Datetime,'" + From_Date_Str + "',103) And CONVERT(Datetime,B.ToDate,103) = CONVERT(Datetime,'" + To_Date_Str + "',103)";
        query = query + " Union All";
        query = query + " Select 'NFH Days' as Desc1,B.NFh as Value1,'Over Time Hours' as Desc2,B.OTHoursNew as Value2 from SalaryDetails A inner join AttenanceDetails B on A.Ccode=B.Ccode And A.Lcode=b.Lcode And A.FinancialYear=B.FinancialYear And A.Month=B.Months And A.FromDate=B.FromDate And A.ToDate=B.ToDate And A.EmpNo=B.EmpNo";
        query = query + " inner join Employee_Mst C on A.Ccode=C.CompCode And A.Lcode=C.LocCode And A.EmpNo=c.EmpNo where A.Ccode='" + SessionCcode + "' And B.Ccode='" + SessionCcode + "' And C.CompCode='" + SessionCcode + "'";
        query = query + " And A.Lcode='" + SessionLcode + "' And B.Lcode='" + SessionLcode + "' And C.LocCode='" + SessionLcode + "' And A.ExisistingCode='" + txtEmp_No_Search.SelectedValue + "' And B.ExistingCode='" + txtEmp_No_Search.SelectedValue + "' And C.ExistingCode='" + txtEmp_No_Search.SelectedValue + "'";
        query = query + " And CONVERT(Datetime,A.FromDate,103) = CONVERT(Datetime,'" + From_Date_Str + "',103) And CONVERT(Datetime,A.ToDate,103) = CONVERT(Datetime,'" + To_Date_Str + "',103)";
        query = query + " And CONVERT(Datetime,B.FromDate,103) = CONVERT(Datetime,'" + From_Date_Str + "',103) And CONVERT(Datetime,B.ToDate,103) = CONVERT(Datetime,'" + To_Date_Str + "',103)";
        query = query + " Union All";
        query = query + " Select 'Leave Days' as Desc1, (Select isnull(Sum(cast(TotalDays as decimal(18,2))),0) from Leave_Register_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' And ExistingCode='" + txtEmp_No_Search.SelectedValue + "'";
        query = query + " And (CONVERT(Datetime,From_Date_Dt,103) between CONVERT(Datetime,'" + From_Date_Str + "',103) And CONVERT(Datetime,'" + To_Date_Str + "',103)";
        query = query + " or CONVERT(Datetime,To_Date_Dt,103) between CONVERT(Datetime,'" + From_Date_Str + "',103) And CONVERT(Datetime,'" + To_Date_Str + "',103))) as Value1,";
        //Late In Count
        query = query + " 'Late Coming Count' as Desc2,(Select Count(LateIN) from LogTime_Days where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ExistingCode='" + txtEmp_No_Search.SelectedValue + "'";
        query = query + " And CONVERT(Datetime,Attn_Date,103) between CONVERT(Datetime,'" + From_Date_Str + "',103) And CONVERT(Datetime,'" + To_Date_Str + "',103) And LateIN <> '' And LateIN <> '00:00' And LateIN is not null";
        query = query + " And Attn_Date_Str not in (Select FDate from MstPermission where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' And EmpNo='" + txtEmp_No_Search.SelectedValue + "'";
        query = query + " And CONVERT(Datetime,FDate,103) between CONVERT(Datetime,'" + From_Date_Str + "',103) And CONVERT(Datetime,'" + To_Date_Str + "',103))) as Value2";
        query = query + " Union All";
        //Late In Mints
        query = query + " Select 'Present Days' as Desc1,'0' as Value1,'Late Coming Minutes' as Desc2,"; //'" + drs + "' as Value2";
        query = query + " (select isnull(Sum(DATEDIFF(MINUTE,0,LateIN)),0) from LogTime_Days where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ExistingCode='" + txtEmp_No_Search.SelectedValue + "'";
        query = query + " And CONVERT(Datetime,Attn_Date,103) between CONVERT(Datetime,'" + From_Date_Str + "',103) And CONVERT(Datetime,'" + To_Date_Str + "',103) And LateIN <> '' And LateIN <> '00:00' And LateIN is not null";
        query = query + " And Attn_Date_Str not in (Select FDate from MstPermission where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' And EmpNo='" + txtEmp_No_Search.SelectedValue + "'";
        query = query + " And CONVERT(Datetime,FDate,103) between CONVERT(Datetime,'" + From_Date_Str + "',103) And CONVERT(Datetime,'" + To_Date_Str + "',103))) as Value2";
        DT_SAL = objdata.RptEmployeeMultipleDetails(query);
        if (DT_SAL.Rows.Count != 0)
        {
            string Fixed_Work_Days_Str = "0";
            string Other_All_Days_Str = "0";
            for (int i = 0; i < DT_SAL.Rows.Count; i++)
            {
                if (DT_SAL.Rows[i]["Desc1"].ToString().ToUpper() == "Fixed Working Days".ToString().ToUpper())
                {
                    Fixed_Work_Days_Str = DT_SAL.Rows[i]["Value1"].ToString();
                }
                else
                {
                    Other_All_Days_Str = (Convert.ToDecimal(Other_All_Days_Str) + Convert.ToDecimal(DT_SAL.Rows[i]["Value1"].ToString())).ToString();
                }
            }
            DT_SAL.Rows[DT_SAL.Rows.Count - 1]["Value1"] = (Convert.ToDecimal(Fixed_Work_Days_Str) - Convert.ToDecimal(Other_All_Days_Str)).ToString();

            Repeater3.DataSource = DT_SAL;
            Repeater3.DataBind();
            ViewState["Emp_Salary_Table"] = Repeater3.DataSource;
        }
    }

    private Hashtable Getholiday(string Attn_Date_Str)
    {
        string query = "";
        DataTable DT_N = new DataTable();
        DataTable DT_COMM = new DataTable();
        DataTable DT_P = new DataTable();
        DataTable DT_O = new DataTable();
        Hashtable holiday = new Hashtable();

        query = "Select A.TimeIN,A.Attn_Date,A.Attn_Date_Str,(case when upper(B.WeekOff) = upper(DATENAME(weekday,Attn_Date))  then 'WO' when A.Present = '1.0' then 'P' when A.Present = '0.5' then 'P/A' else 'A' end) as P_Status1,";
        query = query + " A.Attn_Status as P_Status";
        query = query + " from LogTime_Days A inner join Employee_mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
        query = query + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And B.CompCode='" + SessionCcode + "' And B.LocCode='" + SessionLcode + "'";
        query = query + " And Convert(Datetime,A.Attn_Date,103) >= Convert(Datetime,'" + Attn_Date_Str + "',103)";
        query = query + " And A.ExistingCode='" + txtEmp_No_Search.SelectedValue + "' And B.ExistingCode='" + txtEmp_No_Search.SelectedValue + "'";
        DT_N = objdata.RptEmployeeMultipleDetails(query);

        if (DT_N.Rows.Count != 0)
        {
            for (int i = 0; i < DT_N.Rows.Count; i++)
            {
                ////string TimeIN = Convert.ToDateTime(DT_N.Rows[i]["TimeIN"].ToString()).ToString("hh:mm");

                //if (Convert.ToDateTime(DT_N.Rows[i]["Attn_Date_Str"].ToString()).ToString("dd/MM/yyyy") == Convert.ToDateTime("02/06/2022").ToString("dd/MM/yyyy"))
                //{

                //}
                ////NFH Check
                //query = "Select * from NFH_Mst where CONVERT(Datetime,NFHDate,103)=CONVERT(Datetime,'" + DT_N.Rows[i]["Attn_Date_Str"].ToString() + "',103)";
                //DT_COMM = objdata.RptEmployeeMultipleDetails(query);
                //if (DT_COMM.Rows.Count != 0)
                //{
                //    DT_N.Rows[i]["P_Status"] = "NFH";
                //}

                //query = "Select * from Onduty_Mst where CONVERT(Datetime,'" + DT_N.Rows[i]["Attn_Date_Str"].ToString() + "',103) between convert(datetime,ONDutyFromDate,103)";
                //query = query + " and convert(datetime,ONDutyToDate,103) and Status='3' and TokenNo='" + txtEmp_No_Search.SelectedValue + "'";
                //DT_O = objdata.RptEmployeeMultipleDetails(query);
                //if (DT_O.Rows.Count != 0)
                //{
                //    if (DT_N.Rows[i]["P_Status"].ToString().ToUpper() == "P" || DT_N.Rows[i]["P_Status"].ToString().ToUpper() == "P/A")
                //    {
                //        if (DT_N.Rows[i]["TimeIN"].ToString() != "")
                //        {
                //            if (Convert.ToDateTime(DT_N.Rows[i]["TimeIN"]) < Convert.ToDateTime("12:00"))
                //            {
                //                if (DT_O.Rows[0]["WorkType"].ToString() == "Work On Holiday")
                //                {
                //                    DT_N.Rows[i]["P_Status"] = "P/WOH";
                //                }
                //                else if (DT_O.Rows[0]["WorkType"].ToString() == "Work From Home")
                //                {
                //                    DT_N.Rows[i]["P_Status"] = "P/WFH";
                //                }
                //                else
                //                {
                //                    DT_N.Rows[i]["P_Status"] = "P/OD";
                //                }
                //            }
                //            else
                //            {
                //                if (DT_O.Rows[0]["WorkType"].ToString() == "Work On Holiday")
                //                {
                //                    DT_N.Rows[i]["P_Status"] = "WOH/P";
                //                }
                //                else if (DT_O.Rows[0]["WorkType"].ToString() == "Work From Home")
                //                {
                //                    DT_N.Rows[i]["P_Status"] = "OD/P";
                //                }
                //                else
                //                {
                //                    DT_N.Rows[i]["P_Status"] = "OD/P";
                //                }
                //            }
                //        }
                //        else
                //        {
                //            if (DT_O.Rows[0]["WorkType"].ToString() == "Work On Holiday")
                //            {
                //                DT_N.Rows[i]["P_Status"] = "WOH/P";
                //            }
                //            else if (DT_O.Rows[0]["WorkType"].ToString() == "Work From Home")
                //            {
                //                DT_N.Rows[i]["P_Status"] = "OD/P";
                //            }
                //            else
                //            {
                //                DT_N.Rows[i]["P_Status"] = "OD/P";
                //            }
                //        }
                //    }
                //    else
                //    {
                //        if (DT_O.Rows[0]["WorkType"].ToString() == "Work On Holiday")
                //        {
                //            DT_N.Rows[i]["P_Status"] = "WOH";
                //        }
                //        else if (DT_O.Rows[0]["WorkType"].ToString() == "Work From Home")
                //        {
                //            DT_N.Rows[i]["P_Status"] = "WFH";
                //        }
                //        else
                //        {
                //            DT_N.Rows[i]["P_Status"] = "OD";
                //        }

                //    }

                //}

                //query = "Select * from MstPermission where EmpNo = '" + txtEmp_No_Search.SelectedValue + "' and Convert(date,FDate,103)=CONVERT(Datetime,'" + DT_N.Rows[i]["Attn_Date_Str"].ToString() + "',103)";
                //query = query + " and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and Status='3'";

                //DT_P = objdata.RptEmployeeMultipleDetails(query);

                //if (DT_P.Rows.Count != 0)
                //{
                //    DT_N.Rows[i]["P_Status"] = "P";
                //}

                //if (DT_N.Rows[i]["P_Status"].ToString().ToUpper() == "A" || DT_N.Rows[i]["P_Status"].ToString().ToUpper() == "P/A")
                //{
                //    //Leave Check
                //    query = "Select TotalDays,(Case when LeaveType='Earned Leave' then 'EL' when LeaveType='Compensation Holiday' then 'CH' when LeaveType='Casual Leave' then 'CL' when LeaveType='Loss Of Pay' then 'LOP' when LeaveType='ESI Leave' then 'ES' when LeaveType='COVID Leave' then 'CD' else 'L' end) as Leave_Type";
                //    query = query + " from Leave_Register_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' And ExistingCode='" + txtEmp_No_Search.SelectedValue + "'";
                //    //query = query + " And (CONVERT(Datetime,From_Date_Dt,103) between CONVERT(Datetime,'" + DT_N.Rows[i]["Attn_Date_Str"].ToString() + "',103)";
                //    //query = query + " And CONVERT(Datetime,'" + DT_N.Rows[i]["Attn_Date_Str"].ToString() + "',103)";
                //    //query = query + " or CONVERT(Datetime,To_Date_Dt,103) between CONVERT(Datetime,'" + DT_N.Rows[i]["Attn_Date_Str"].ToString() + "',103)";
                //    query = query + " And CONVERT(Datetime,'" + DT_N.Rows[i]["Attn_Date_Str"].ToString() + "',103) between convert(datetime, FromDate,103) and convert(datetime, ToDate,103) and LeaveStatus = '3'";
                //    DT_COMM = objdata.RptEmployeeMultipleDetails(query);
                //    if (DT_COMM.Rows.Count != 0)
                //    {
                //        if (DT_COMM.Rows[0]["TotalDays"].ToString() == "0.5")
                //        {
                //            if (DT_N.Rows[i]["TimeIN"].ToString() != "")
                //            {
                //                if (Convert.ToDateTime(DT_N.Rows[i]["TimeIN"]) < Convert.ToDateTime("12:00"))
                //                {
                //                    if (DT_COMM.Rows[0]["Leave_Type"].ToString() == "EL")
                //                    {
                //                        DT_N.Rows[i]["P_Status"] = "P/E";
                //                    }
                //                    else if (DT_COMM.Rows[0]["Leave_Type"].ToString() == "CL")
                //                    {
                //                        DT_N.Rows[i]["P_Status"] = "P/CL";
                //                    }
                //                    else if (DT_COMM.Rows[0]["Leave_Type"].ToString() == "CH")
                //                    {
                //                        DT_N.Rows[i]["P_Status"] = "P/CH";
                //                    }
                //                    else if (DT_COMM.Rows[0]["Leave_Type"].ToString() == "ES")
                //                    {
                //                        DT_N.Rows[i]["P_Status"] = "P/ES";
                //                    }
                //                    else if (DT_COMM.Rows[0]["Leave_Type"].ToString() == "CD")
                //                    {
                //                        DT_N.Rows[i]["P_Status"] = "P/CD";
                //                    }
                //                    else if (DT_COMM.Rows[0]["Leave_Type"].ToString() == "LOP")
                //                    {
                //                        DT_N.Rows[i]["P_Status"] = "P/LOP";
                //                    }
                //                }
                //                else
                //                {
                //                    if (DT_COMM.Rows[0]["Leave_Type"].ToString() == "EL")
                //                    {
                //                        DT_N.Rows[i]["P_Status"] = "E/P";
                //                    }
                //                    else if (DT_COMM.Rows[0]["Leave_Type"].ToString() == "CL")
                //                    {
                //                        DT_N.Rows[i]["P_Status"] = "CL/P";
                //                    }
                //                    else if (DT_COMM.Rows[0]["Leave_Type"].ToString() == "CH")
                //                    {
                //                        DT_N.Rows[i]["P_Status"] = "CH/P";
                //                    }
                //                    else if (DT_COMM.Rows[0]["Leave_Type"].ToString() == "ES")
                //                    {
                //                        DT_N.Rows[i]["P_Status"] = "ES/P";
                //                    }
                //                    else if (DT_COMM.Rows[0]["Leave_Type"].ToString() == "CD")
                //                    {
                //                        DT_N.Rows[i]["P_Status"] = "CD/P";
                //                    }
                //                    else if (DT_COMM.Rows[0]["Leave_Type"].ToString() == "LOP")
                //                    {
                //                        DT_N.Rows[i]["P_Status"] = "LOP/P";
                //                    }
                //                }
                //            }
                //            else
                //            {
                //                if (DT_COMM.Rows[0]["Leave_Type"].ToString() == "EL")
                //                {
                //                    DT_N.Rows[i]["P_Status"] = "E/P";
                //                }
                //                else if (DT_COMM.Rows[0]["Leave_Type"].ToString() == "CL")
                //                {
                //                    DT_N.Rows[i]["P_Status"] = "CL/P";
                //                }
                //                else if (DT_COMM.Rows[0]["Leave_Type"].ToString() == "CH")
                //                {
                //                    DT_N.Rows[i]["P_Status"] = "CH/P";
                //                }
                //                else if (DT_COMM.Rows[0]["Leave_Type"].ToString() == "ES")
                //                {
                //                    DT_N.Rows[i]["P_Status"] = "ES/P";
                //                }
                //                else if (DT_COMM.Rows[0]["Leave_Type"].ToString() == "CD")
                //                {
                //                    DT_N.Rows[i]["P_Status"] = "CD/P";
                //                }
                //                else if (DT_COMM.Rows[0]["Leave_Type"].ToString() == "LOP")
                //                {
                //                    DT_N.Rows[i]["P_Status"] = "LOP/P";
                //                }
                //            }
                //        }
                //        else
                //        {
                //            DT_N.Rows[i]["P_Status"] = DT_COMM.Rows[0]["Leave_Type"].ToString();
                //        }
                //    }

                //}
                //if (DT_N.Rows[i]["P_Status"].ToString() == "P/A")
                //{
                //    if (DT_N.Rows[i]["TimeIN"].ToString() != "")
                //    {
                //        if (Convert.ToDateTime(DT_N.Rows[i]["TimeIN"]) < Convert.ToDateTime("12:00"))
                //        {
                //            DT_N.Rows[i]["P_Status"] = "P/A";
                //        }
                //        else
                //        {
                //            DT_N.Rows[i]["P_Status"] = "A/P";
                //        }
                //    }
                //    else
                //    {
                //        DT_N.Rows[i]["P_Status"] = "A/P";
                //    }
                //}
                holiday[DT_N.Rows[i]["Attn_Date_Str"].ToString()] = DT_N.Rows[i]["P_Status"].ToString();
            }

            //holiday["01/01/2022"] = "New Year";
            //holiday["05/01/2022"] = "Guru Govind Singh Jayanti";
            //holiday["08/01/2022"] = "Muharam (Al Hijra)";
            //holiday["14/01/2022"] = "Pongal";
            //holiday["26/01/2022"] = "Republic Day";
            //holiday["23/02/2022"] = "Maha Shivaratri";
            //holiday["10/03/2022"] = "Milad un Nabi (Birthday of the Prophet";
            //holiday["21/03/2022"] = "Holi";
            //holiday["21/03/2022"] = "Telugu New Year";
            //holiday["03/04/2022"] = "Ram Navmi";
            //holiday["07/04/2022"] = "Mahavir Jayanti";
            //holiday["01/05/2022"] = "Present";
            //holiday["09/05/2022"] = "Buddha Jayanti and Buddha Purnima";
            //holiday["28/11/2022"] = "Bakrid";
            //holiday["25/12/2022"] = "Christmas";
            //holiday["28/12/2022"] = "Muharram";
        }
        return holiday;
    }

    protected void Calendar1_SelectionChanged(object sender, EventArgs e)
    {
        string Value = "";
        Value = "Date changed to :" + Calendar1.SelectedDate.ToShortDateString();

        string Current_Date_Str = "";
        string[] Date_Spilit;
        Date_Spilit = Calendar1.SelectedDate.ToShortDateString().ToString().Split('/');
        Current_Date_Str = "01/" + Date_Spilit[1].ToString() + "/" + Date_Spilit[2].ToString();
        HolidayList = Getholiday(Current_Date_Str);

        string Time_Display_Str = "";
        string query = "Select Multi_IN,Multi_OUT from LogTime_Days where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ExistingCode='" + txtEmp_No_Search.SelectedValue + "'";
        query = query + " And CONVERT(Datetime,Attn_Date,103)=CONVERT(Datetime,'" + Calendar1.SelectedDate.ToShortDateString() + "',103)";
        DataTable DT_TI = new DataTable();
        DT_TI = objdata.RptEmployeeMultipleDetails(query);
        if (DT_TI.Rows.Count != 0)
        {
            txtINTime_Display.Text = "IN TIME : " + DT_TI.Rows[0]["Multi_IN"].ToString();
            txtOUTTime_Display.Text = "OUT TIME : " + DT_TI.Rows[0]["Multi_OUT"].ToString();
        }
        else
        {
            txtINTime_Display.Text = " NO PUNCHING";
            txtOUTTime_Display.Text = " NO PUNCHING";

        }
        //txtTime_Display
    }

    protected void Calendar1_VisibleMonthChanged(object sender, MonthChangedEventArgs e)
    {
        string Value = "";
        Value = "Month changed to :" + e.NewDate.ToShortDateString();
        txtCalendor_Date_Val.Value = e.NewDate.ToShortDateString();
        string Current_Date_Str = "";
        string To_Date_Str = "";
        string[] Date_Spilit;
        Date_Spilit = e.NewDate.ToShortDateString().ToString().Split('/');
        Current_Date_Str = "01/" + Date_Spilit[1].ToString() + "/" + Date_Spilit[2].ToString();
        HolidayList = Getholiday(Current_Date_Str);

        var lastDayOfMonth = DateTime.DaysInMonth(Convert.ToInt32(Date_Spilit[2].ToString()), Convert.ToInt32(Date_Spilit[1].ToString()));
        To_Date_Str = lastDayOfMonth.ToString() + "/" + Date_Spilit[1].ToString() + "/" + Date_Spilit[2].ToString();

        Get_Employee_Salary_Det(Current_Date_Str, To_Date_Str);

        // every time the month changes, today's date is selected again
        Calendar1.SelectedDate = DateTime.Today;
        Show_Punch_Time(Calendar1.SelectedDate);
    }

    protected void Calendar1_DayRender(object sender, DayRenderEventArgs e)
    {
        if (HolidayList[e.Day.Date.ToShortDateString()] != null)
        {
            Literal literal1 = new Literal();
            literal1.Text = "<br/>";
            e.Cell.Controls.Add(literal1);
            Label label1 = new Label();
            label1.Text = (string)HolidayList[e.Day.Date.ToShortDateString()];
            label1.Font.Size = new FontUnit(FontSize.Small);
            if (label1.Text.ToString().ToUpper() == "A" || label1.Text.ToString().ToUpper() == "LOP" || label1.Text.ToString().ToUpper() == "A/P" || label1.Text.ToString().ToUpper() == "P/A" || label1.Text.ToString().ToUpper() == "P/E" || label1.Text.ToString().ToUpper() == "P/C")
            {
                label1.ForeColor = System.Drawing.Color.Red;
            }
            if (label1.Text.ToString().ToUpper() == "EL" || label1.Text.ToString().ToUpper() == "CH" || label1.Text.ToString().ToUpper() == "CL" || label1.Text.ToString().ToUpper() == "ES" || label1.Text.ToString().ToUpper() == "CD")
            {
                label1.ForeColor = System.Drawing.Color.Orange;
            }
            if (label1.Text.ToString().ToUpper() == "P" || label1.Text.ToString().ToUpper() == "OD" || label1.Text.ToString().ToUpper() == "WOH" || label1.Text.ToString().ToUpper() == "WFH")
            {
                label1.ForeColor = System.Drawing.Color.Green;
            }
            e.Cell.Controls.Add(label1);
        }
    }

    protected void Repeater1_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {

        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            RepeaterItem Item = e.Item;

            int aaa = e.Item.ItemIndex;
            if (aaa % 2 == 0)
            {
                HtmlTableRow tr = (HtmlTableRow)e.Item.FindControl("EMP_ID");
                tr.Attributes.Add("style", "background-color:#FAC9BF;");
            }
            else
            {
                HtmlTableRow tr = (HtmlTableRow)e.Item.FindControl("EMP_ID");
                tr.Attributes.Add("style", "background-color:White;");
            }

        }

    }

    protected void Repeater2_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {

        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            RepeaterItem Item = e.Item;

            int aaa = e.Item.ItemIndex;
            if (aaa % 2 == 0)
            {
                HtmlTableRow tr = (HtmlTableRow)e.Item.FindControl("EMP_Prof");
                tr.Attributes.Add("style", "background-color:#FAC9BF;");
            }
            else
            {
                HtmlTableRow tr = (HtmlTableRow)e.Item.FindControl("EMP_Prof");
                tr.Attributes.Add("style", "background-color:White;");
            }

        }

    }

    protected void Repeater3_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {

        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            RepeaterItem Item = e.Item;

            int aaa = e.Item.ItemIndex;
            if (aaa % 2 == 0)
            {
                HtmlTableRow tr = (HtmlTableRow)e.Item.FindControl("EMP_SAL");
                tr.Attributes.Add("style", "background-color:#FAC9BF;");
            }
            else
            {
                HtmlTableRow tr = (HtmlTableRow)e.Item.FindControl("EMP_SAL");
                tr.Attributes.Add("style", "background-color:White;");
            }

        }

    }

    protected void BtnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            string SSQL = "";
            DataTable DT_Check = new DataTable();
            bool ErrFlag = false;

            if (txtEmp_No_Search.SelectedIndex == 0)
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Select the Employee No..');", true);
            }

            if (!ErrFlag)
            {
                string Current_Date_Str = "";
                string To_Date_Str = "";

                string[] Date_Spilit;

                Date_Spilit = txtCalendor_Date_Val.Value.ToString().Split('/');
                Current_Date_Str = "01/" + Date_Spilit[1].ToString() + "/" + Date_Spilit[2].ToString();
                HolidayList = Getholiday(Current_Date_Str);

                var lastDayOfMonth = DateTime.DaysInMonth(Convert.ToInt32(Date_Spilit[2].ToString()), Convert.ToInt32(Date_Spilit[1].ToString()));
                To_Date_Str = lastDayOfMonth.ToString() + "/" + Date_Spilit[1].ToString() + "/" + Date_Spilit[2].ToString();
                //Calendar1.Caption = "Month Attendance Details";
                Calendar1.FirstDayOfWeek = FirstDayOfWeek.Sunday;
                Calendar1.NextPrevFormat = NextPrevFormat.ShortMonth;
                Calendar1.TitleFormat = TitleFormat.Month;
                Calendar1.ShowGridLines = true;
                Calendar1.DayStyle.Height = new Unit(40);
                Calendar1.DayStyle.Width = new Unit(80);
                Calendar1.DayStyle.HorizontalAlign = HorizontalAlign.Center;
                Calendar1.DayStyle.VerticalAlign = VerticalAlign.Middle;
                Calendar1.OtherMonthDayStyle.BackColor = System.Drawing.Color.AliceBlue;


                Initial_Data_Referesh_Emp_Personal();
                Employee_Personal_Det();
                Initial_Data_Referesh_Emp_professional();
                Employee_professional_Det();
                Initial_Data_Referesh_Emp_Salary();
                Get_Employee_Salary_Det(Current_Date_Str, To_Date_Str);

                // refresh IN / OUT time for the selected (default: today) date
                if (Calendar1.SelectedDate == DateTime.MinValue) Calendar1.SelectedDate = DateTime.Today;
                Show_Punch_Time(Calendar1.SelectedDate);

            }
        }
        catch (Exception ex)
        {
            Current_Date_Wise_load();
        }
    }

    private void Current_Date_Wise_load()
    {
        //Calendar1.Dispose();

        string Current_Date_Str = "";
        string To_Date_Str = "";

        string[] Date_Spilit;
        DataTable DT_K = new DataTable();
        DT_K = objdata.RptEmployeeMultipleDetails("Select CONVERT(varchar(20),GETDATE(),103) as Date_Now");
        Date_Spilit = DT_K.Rows[0]["Date_Now"].ToString().Split('/');
        Current_Date_Str = "01/" + Date_Spilit[1].ToString() + "/" + Date_Spilit[2].ToString();
        HolidayList = Getholiday(Current_Date_Str);

        var lastDayOfMonth = DateTime.DaysInMonth(Convert.ToInt32(Date_Spilit[2].ToString()), Convert.ToInt32(Date_Spilit[1].ToString()));
        To_Date_Str = lastDayOfMonth.ToString() + "/" + Date_Spilit[1].ToString() + "/" + Date_Spilit[2].ToString();
        //Calendar1.Caption = "Month Attendance Details";
        Calendar1.FirstDayOfWeek = FirstDayOfWeek.Sunday;
        Calendar1.NextPrevFormat = NextPrevFormat.ShortMonth;
        Calendar1.TitleFormat = TitleFormat.Month;
        Calendar1.ShowGridLines = true;
        Calendar1.DayStyle.Height = new Unit(40);
        Calendar1.DayStyle.Width = new Unit(80);
        Calendar1.DayStyle.HorizontalAlign = HorizontalAlign.Center;
        Calendar1.DayStyle.VerticalAlign = VerticalAlign.Middle;
        Calendar1.OtherMonthDayStyle.BackColor = System.Drawing.Color.AliceBlue;


        Initial_Data_Referesh_Emp_Personal();
        Employee_Personal_Det();
        Initial_Data_Referesh_Emp_professional();
        Employee_professional_Det();
        Initial_Data_Referesh_Emp_Salary();
        Get_Employee_Salary_Det(Current_Date_Str, To_Date_Str);
    }

    private void Calender_Selected_Date_Wise_Load()
    {
        //Calendar1.Dispose();

        string Current_Date_Str = "";
        string To_Date_Str = "";

        string[] Date_Spilit;
        DataTable DT_K = new DataTable();
        DT_K = objdata.RptEmployeeMultipleDetails("Select CONVERT(varchar(20),GETDATE(),103) as Date_Now");
        Date_Spilit = txtCalendor_Date_Val.Value.ToString().Split('/');//DT_K.Rows[0]["Date_Now"].ToString().Split('/');
        Current_Date_Str = "01/" + Date_Spilit[1].ToString() + "/" + Date_Spilit[2].ToString();
        HolidayList = Getholiday(Current_Date_Str);

        var lastDayOfMonth = DateTime.DaysInMonth(Convert.ToInt32(Date_Spilit[2].ToString()), Convert.ToInt32(Date_Spilit[1].ToString()));
        To_Date_Str = lastDayOfMonth.ToString() + "/" + Date_Spilit[1].ToString() + "/" + Date_Spilit[2].ToString();
        //Calendar1.Caption = "Month Attendance Details";
        Calendar1.FirstDayOfWeek = FirstDayOfWeek.Sunday;
        Calendar1.NextPrevFormat = NextPrevFormat.ShortMonth;
        Calendar1.TitleFormat = TitleFormat.Month;
        Calendar1.ShowGridLines = true;
        Calendar1.DayStyle.Height = new Unit(40);
        Calendar1.DayStyle.Width = new Unit(80);
        Calendar1.DayStyle.HorizontalAlign = HorizontalAlign.Center;
        Calendar1.DayStyle.VerticalAlign = VerticalAlign.Middle;
        Calendar1.OtherMonthDayStyle.BackColor = System.Drawing.Color.AliceBlue;


        Initial_Data_Referesh_Emp_Personal();
        Employee_Personal_Det();
        Initial_Data_Referesh_Emp_professional();
        Employee_professional_Det();
        Initial_Data_Referesh_Emp_Salary();
        Get_Employee_Salary_Det(Current_Date_Str, To_Date_Str);
    }

    protected void txtEmp_No_Search_SelectedIndexChanged(object sender, EventArgs e)
    {
        BtnSearch_Click(sender, e);
    }
}