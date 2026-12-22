using System;
using System.Collections;
using System.Configuration;
using System.Collections.Generic;
using System.Data;
using System.Security.Cryptography;
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Web;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Data.SqlClient;
using Altius.BusinessAccessLayer.BALDataAccess;
using System.IO;
using System.Collections.Specialized;
using System.Text;
//using CrystalDecisions.Shared;
//using CrystalDecisions.CrystalReports.Engine;
public partial class HR_Reports_HR_EmployeeWiseDayAttendanceReport : System.Web.UI.Page
{
    string ShiftType1 = "";
    string Date = "";

    String constr = ConfigurationManager.AppSettings["ConnectionString"];
    SqlConnection con;

    string SessionCompanyName;
    string SessionLocationName;
    string SessionAdmin;
    string SessionCcode;
    string SessionLcode;
    string SessionUserType;
    string BelowHrs;
    string ss = "";
    ReportDocument report = new ReportDocument();
    BALDataAccess objdata = new BALDataAccess();
    //  EmployeeDetailsClass objEmpDetails = new EmployeeDetailsClass();



    string SSQL = "";

    DataSet ds = new DataSet();

    string Division = "";
    DataTable AutoDTable = new DataTable();
    DataTable DataCell = new DataTable();
    DataTable dt = new DataTable();
    protected void Page_Load(object sender, EventArgs e)
    {
        
        // Session["LocCode"] = "CPT";

        if (Session["Isadmin"] == null)
        {
            Response.Redirect("../Default.aspx");
            Response.Write("Your session expired");
        }
        Session["CompCode"] = "PREMIER";
        
        
            Session["EmpCode"] = Request.QueryString["EmpCode"];
            Session["Date1"] = Request.QueryString["Date1"];
            Session["Date2"] = Request.QueryString["Date2"];
            Session["Division"] = Request.QueryString["Division"];
            Session["status"] = Request.QueryString["status"];

            

        
        Fill_Emp_Day_Attd_Between_Dates_Crystal();
    }



    public void Fill_Emp_Day_Attd_Between_Dates_Crystal()
    {
        // ReportDocument rpt = null;

        try
        {
            string empCode = Session["EmpCode"] != null ? Session["EmpCode"].ToString() : "";
            string date1 = Session["Date1"] != null ? Session["Date1"].ToString() : "";
            string date2 = Session["Date2"] != null ? Session["Date2"].ToString() : "";
            string division = Session["Division"] != null ? Session["Division"].ToString() : "";
            string status = Session["status"] != null ? Session["status"].ToString() : "";

            string ExistingCode = Request.QueryString["existingcode"] != null
                ? Request.QueryString["existingcode"].ToString()
                : empCode;

            if (string.IsNullOrEmpty(ExistingCode))
            {
                Response.Write("Employee code is missing. Cannot generate report.");
                return;
            }

            if (string.IsNullOrEmpty(date1) || string.IsNullOrEmpty(date2))
            {
                Response.Write("From Date / To Date is missing.");
                return;
            }

            DateTime fromDate = Convert.ToDateTime(date1);
            DateTime toDate = Convert.ToDateTime(date2);

            if (fromDate > toDate)
            {
                Response.Write("From Date cannot be greater than To Date.");
                return;
            }

            string empNo = empCode;

            string SessionCcode = Session["CompCode"] != null ? Session["CompCode"].ToString() : "";
            string SessionLcode = Session["LocCode"] != null ? Session["LocCode"].ToString() : "";

            // =====================================================
            // CREATE CRYSTAL DATATABLE
            // =====================================================

            DataTable dtReport = new DataTable();

            dtReport.Columns.Add("Date1");
            dtReport.Columns.Add("Date2");
            dtReport.Columns.Add("EmployeeName");
            dtReport.Columns.Add("FatherName");
            dtReport.Columns.Add("EmployeeCode");
            dtReport.Columns.Add("Department");
            dtReport.Columns.Add("Designation");
            dtReport.Columns.Add("AttDate");
            dtReport.Columns.Add("InTime");
            dtReport.Columns.Add("OutTime");
            dtReport.Columns.Add("WorkingHours");
            dtReport.Columns.Add("Present");
            dtReport.Columns.Add("OT");
            dtReport.Columns.Add("TotalPresent");
            dtReport.Columns.Add("TotalHolidays");
            dtReport.Columns.Add("TotalAbsent");
            dtReport.Columns.Add("TotalOTHours");
            dtReport.Columns.Add("TotalWeeklyOff");
            dtReport.Columns.Add("TimeIn1");
            dtReport.Columns.Add("TimeOut1");
            dtReport.Columns.Add("TimeIn2");
            dtReport.Columns.Add("TimeOut2");
            dtReport.Columns.Add("TimeIn3");
            dtReport.Columns.Add("TimeOut3");
            dtReport.Columns.Add("TimeIn4");
            dtReport.Columns.Add("TimeOut4");
            dtReport.Columns.Add("LicenseNo");
            dtReport.Columns.Add("SNo");
            dtReport.Columns.Add("CompCode");
            dtReport.Columns.Add("LocCode");

            // =====================================================
            // LOOP EACH DATE
            // =====================================================

            DateTime currentDate = fromDate;
            int sno = 1; // running serial number for the report

            while (currentDate <= toDate)
            {
                string currentDateStr = currentDate.ToString("yyyy-MM-dd");

                //SSQL = "select  EM.CompCode,EM.LocCode,EM.ExistingCode as EmployeeCode,EM.FirstName as EmployeeName,EM.FamilyDetails as FatherName ";
                //SSQL += ",EM.DeptName as Department,Em.Designation as Designation,Attn_Date_Str as AttDate,EM.OT_Hours as OT,";
                //SSQL += "Isnull(Case When Wh_Count='0.0' then TimeIn Else 'WO' End ,0)as InTime,  ";
                //SSQL += "Isnull(Case When Wh_Count='0.0' Then TimeOUT  Else 'WO' END ,0) as OutTime,Total_Hrs1 as WorkingHours, ";
                //SSQL += "Case When Present = '1.0' then '1.0' ";
                //SSQL += "when Wh_Present_Count= '1.0' then '1.0' ";
                //SSQL += "When Present = '0.5' then '0.5' ";
                //SSQL += "when Wh_Present_Count= '0.5' then '0.5' Else '0.0' End As Present ";
                //SSQL += "from LogTime_Days LD ";
                //SSQL += "Inner Join Employee_Mst EM on EM.Compcode=LD.COMPcode and EM.Loccode=LD.Loccode and EM.Existingcode=LD.Existingcode ";
                //SSQL += "and EM.Firstname=LD.Firstname ";
                //SSQL += "where LD.compcode='" + SessionCcode + "' and LD.LocCode='" + SessionLcode + "' and LD.existingcode='" + ExistingCode + "' ";
                //SSQL += "and convert(datetime,Attn_Date_Str,103)>=convert(date,'" + fromDate + "',103) ";
                //SSQL += "and convert(datetime,Attn_Date_Str,103)<=convert(date,'" + toDate + "',103) ";



                SSQL = "select EM.CompCode,EM.LocCode,";
                SSQL += "EM.ExistingCode as EmployeeCode,";
                SSQL += "EM.FirstName as EmployeeName,";
                SSQL += "EM.FamilyDetails as FatherName,";
                SSQL += "EM.DeptName as Department,";
                SSQL += "EM.Designation as Designation,";
                SSQL += "Attn_Date_Str as AttDate,";
                SSQL += "EM.OT_Hours as OT,";

                SSQL += "Isnull(Case ";
                SSQL += "When Wh_Count='0.0' then TimeIn ";
                SSQL += "Else 'WO' End,0) as InTime,";

                SSQL += "Isnull(Case ";
                SSQL += "When Wh_Count='0.0' Then TimeOUT ";
                SSQL += "Else 'WO' END,0) as OutTime,";

                SSQL += "Total_Hrs1 as WorkingHours,";

                SSQL += "Case ";
                SSQL += "When Present = '1.0' then '1.0' ";
                SSQL += "when Wh_Present_Count = '1.0' then '1.0' ";
                SSQL += "When Present = '0.5' then '0.5' ";
                SSQL += "when Wh_Present_Count = '0.5' then '0.5' ";
                SSQL += "Else '0.0' End As Present ";

                SSQL += "from LogTime_Days LD ";

                SSQL += "Inner Join Employee_Mst EM ";
                SSQL += "on EM.Compcode = LD.COMPcode ";
                SSQL += "and EM.Existingcode = LD.Existingcode ";
                SSQL += "and EM.Firstname = LD.Firstname ";

                SSQL += "where LD.compcode='" + SessionCcode + "' ";

                SSQL += "and LD.LocCode IN ('PSW','PCO','CPT') ";

                SSQL += "and LD.existingcode='" + ExistingCode + "' ";


                SSQL += "and convert(date, Attn_Date_Str, 103) = convert(date, '" + currentDateStr + "', 23) ";

                //SSQL += "and convert(datetime,Attn_Date_Str,103)>=convert(date,'" + fromDate + "',103) ";

                //SSQL += "and convert(datetime,Attn_Date_Str,103)<=convert(date,'" + toDate + "',103) ";



                DataTable dayDT = objdata.RptEmployeeMultipleDetails(SSQL);

                // =================================================    
                // THIS WAS MISSING: copy dayDT rows into dtReport
                // =================================================
                if (dayDT != null && dayDT.Rows.Count > 0)
                {
                    foreach (DataRow dr in dayDT.Rows)
                    {
                        DataRow newRow = dtReport.NewRow();

                        newRow["SNo"] = sno.ToString();
                        newRow["Date1"] = date1;
                        newRow["Date2"] = date2;
                        newRow["CompCode"] = dr["CompCode"] != DBNull.Value ? dr["CompCode"].ToString() : "";
                        newRow["LocCode"] = dr["LocCode"] != DBNull.Value ? dr["LocCode"].ToString() : "";
                        newRow["EmployeeCode"] = dr["EmployeeCode"] != DBNull.Value ? dr["EmployeeCode"].ToString() : "";
                        newRow["EmployeeName"] = dr["EmployeeName"] != DBNull.Value ? dr["EmployeeName"].ToString() : "";
                        newRow["FatherName"] = dr["FatherName"] != DBNull.Value ? dr["FatherName"].ToString() : "";
                        newRow["Department"] = dr["Department"] != DBNull.Value ? dr["Department"].ToString() : "";
                        newRow["Designation"] = dr["Designation"] != DBNull.Value ? dr["Designation"].ToString() : "";
                        newRow["AttDate"] = dr["AttDate"] != DBNull.Value ? dr["AttDate"].ToString() : "";
                        newRow["InTime"] = dr["InTime"] != DBNull.Value ? dr["InTime"].ToString() : "";
                        newRow["OutTime"] = dr["OutTime"] != DBNull.Value ? dr["OutTime"].ToString() : "";
                        newRow["WorkingHours"] = dr["WorkingHours"] != DBNull.Value ? dr["WorkingHours"].ToString() : "";
                        newRow["Present"] = dr["Present"] != DBNull.Value ? dr["Present"].ToString() : "";
                        newRow["OT"] = dr["OT"] != DBNull.Value ? dr["OT"].ToString() : "";

                        dtReport.Rows.Add(newRow);
                        sno++;
                    }
                }
                else
                {

                }

                currentDate = currentDate.AddDays(1);
            }

            // =====================================================
            // LOAD & EXPORT REPORT ONCE, AFTER THE LOOP
            // =====================================================

            DataSet ds = new DataSet();
            ds.Tables.Add(dtReport);

            ReportDocument report_New = new ReportDocument();
            string sss = Server.MapPath("~/crystal_HR/ConsolidateReport.rpt");
            report_New.Load(Server.MapPath("~/crystal_HR/ConsolidateReport.rpt"));
            report_New.SetDataSource(ds.Tables[0]);
            //report_New.Database.Tables[0].SetDataSource(ds.Tables[0]);

            report_New.ExportToHttpResponse(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, Response, false, "");
            CrystalReportViewer1.ReportSource = report_New;
            CrystalReportViewer1.RefreshReport();
            CrystalReportViewer1.DataBind();
        }
        catch (Exception ex)
        {

        }
    }
    //public void Fill_Emp_Day_Attd_Between_Dates_Crystal()
    //{
    //    ReportDocument rpt = null;

    //    try
    //    {
    //        // =====================================================
    //        // GET VALUES FROM SESSION
    //        // =====================================================

    //        string empCode = Session["EmpCode"] != null ? Session["EmpCode"].ToString() : "";
    //        string date1 = Session["Date1"] != null ? Session["Date1"].ToString() : "";
    //        string date2 = Session["Date2"] != null ? Session["Date2"].ToString() : "";
    //        string division = Session["Division"] != null ? Session["Division"].ToString() : "";
    //        string status = Session["status"] != null ? Session["status"].ToString() : "";
    //        string ExistingCode = Request.QueryString["existingcode"].ToString();


    //        DateTime fromDate = Convert.ToDateTime(date1);
    //        DateTime toDate = Convert.ToDateTime(date2);

    //        if (fromDate > toDate)
    //        {
    //            Response.Write("From Date cannot be greater than To Date.");
    //            return;
    //        }


    //        // =====================================================
    //        // GET EMPLOYEE DETAILS
    //        // =====================================================

    //        string employeeName = "";
    //        string employeeExistingCode = "";
    //        string machineID = "";

    //        string empNo = empCode;

    //        string SessionCcode = Session["CompCode"] != null
    //            ? Session["CompCode"].ToString()
    //            : "";

    //        string SessionLcode = Session["LocCode"] != null
    //            ? Session["LocCode"].ToString()
    //            : "";



    //        //String empQuery = "SELECT MachineID, ExistingCode, FirstName, WeekOff, DeptName, Designation " +
    //        // "FROM Employee_Mst " +
    //        // "WHERE EmpNo = '" + empCode + "' " +
    //        // "AND CompCode='" + SessionCcode + "' " +
    //        // "AND LocCode='" + SessionLcode + "'";



    //        //DataTable empDT = objdata.RptEmployeeMultipleDetails(empQuery);


    //        //string fatherName = "";

    //        //fatherName =
    //        //    empDT.Rows[0]["MotnerName"].ToString();

    //        //string department =
    //        //    empDT.Rows[0]["DeptName"].ToString();

    //        //string designation =
    //        //    empDT.Rows[0]["Designation"].ToString();


    //        // =====================================================
    //        // CREATE CRYSTAL DATATABLE
    //        // =====================================================

    //        DataTable dtReport = new DataTable();

    //        dtReport.Columns.Add("Date1");
    //        dtReport.Columns.Add("Date2");
    //        dtReport.Columns.Add("EmployeeName");
    //        dtReport.Columns.Add("FatherName");
    //        dtReport.Columns.Add("EmployeeCode");
    //        dtReport.Columns.Add("Department");
    //        dtReport.Columns.Add("Designation");
    //        dtReport.Columns.Add("AttDate");
    //        dtReport.Columns.Add("InTime");
    //        dtReport.Columns.Add("OutTime");
    //        dtReport.Columns.Add("WorkingHours");
    //        dtReport.Columns.Add("Present");
    //        dtReport.Columns.Add("OT");
    //        dtReport.Columns.Add("TotalPresent");
    //        dtReport.Columns.Add("TotalHolidays");
    //        dtReport.Columns.Add("TotalAbsent");
    //        dtReport.Columns.Add("TotalOTHours");
    //        dtReport.Columns.Add("TotalWeeklyOff");
    //        dtReport.Columns.Add("TimeIn1");
    //        dtReport.Columns.Add("TimeOut1");
    //        dtReport.Columns.Add("TimeIn2");
    //        dtReport.Columns.Add("TimeOut2");
    //        dtReport.Columns.Add("TimeIn3");
    //        dtReport.Columns.Add("TimeOut3");
    //        dtReport.Columns.Add("TimeIn4");
    //        dtReport.Columns.Add("TimeOut4");
    //        dtReport.Columns.Add("LicenseNo");
    //        dtReport.Columns.Add("SNo");


    //        // =====================================================
    //        // LOOP EACH DATE
    //        // =====================================================

    //        DateTime currentDate = fromDate;

    //        //string existingcode = "existingcode";

    //        while (currentDate <= toDate)
    //        {
    //            string currentDateStr =
    //                currentDate.ToString("yyyy-MM-dd");

    //            string nextDateStr =
    //                currentDate.AddDays(1).ToString("yyyy-MM-dd");

    //            // =================================================
    //            // GET IN PUNCHES
    //            // =================================================

    //            //string inQuery = "";

    //            //inQuery = "SELECT TimeIN " +
    //            //  "FROM LogTime_IN " +
    //            //  "WHERE MachineID='" + machineID + "' " +
    //            //  "AND TimeIN >= '" + currentDateStr + " 00:00:00' " +
    //            //  "AND TimeIN < '" + nextDateStr + " 00:00:00' " +
    //            //  "ORDER BY TimeIN ASC";

    //            //DataTable dtIn =
    //            //    objdata.RptEmployeeMultipleDetails(inQuery);


    //            // =================================================
    //            // GET OUT PUNCHES
    //            // =================================================

    //            //string outQuery = "";

    //            //outQuery = "SELECT TimeOUT " +
    //            //    "FROM LogTime_OUT " +
    //            //    "WHERE MachineID='" + machineID + "' " +
    //            //    "AND TimeOUT >= '" + currentDateStr + " 00:00:00' " +
    //            //    "AND TimeOUT < '" + nextDateStr + " 00:00:00' " +
    //            //    "ORDER BY TimeOUT ASC";
    //            //DataTable dtOut =
    //            //    objdata.RptEmployeeMultipleDetails(outQuery);


    //            // =================================================
    //            // GET WEEK OFF
    //            // =================================================

    //            //string weekOff = "";

    //            //string weekQuery = "";

    //            //weekQuery = "SELECT WeekOff " +
    //            //            "FROM Employee_Mst " +
    //            //            "WHERE MachineID='" + machineID + "' ";

    //            //DataTable weekDT =
    //            //    objdata.RptEmployeeMultipleDetails(weekQuery);

    //            //if (weekDT.Rows.Count > 0)
    //            //{
    //            //    weekOff =
    //            //        weekDT.Rows[0]["WeekOff"].ToString();
    //            //}


    //            // =================================================
    //            // CHECK HOLIDAY
    //            // =================================================

    //            //bool isHoliday = false;

    //            //string holidayQuery = "";

    //            //holidayQuery = "SELECT NFHDate " +
    //            //       "FROM NFH_Mst " +
    //            //       "WHERE CompCode='" + SessionCcode + "' " +
    //            //       "AND LocCode='" + SessionLcode + "' " +
    //            //       "AND NFHDate='" + currentDateStr + "'";

    //            //DataTable holidayDT = objdata.RptEmployeeMultipleDetails(
    //            //        holidayQuery
    //            //    );

    //            //if (holidayDT.Rows.Count > 0)
    //            //{
    //            //    isHoliday = true;
    //            //}


    //            // =================================================
    //            // GET IN TIME
    //            // =================================================

    //            //string inTime = "";

    //            //if (dtIn.Rows.Count > 0)
    //            //{
    //            //    inTime =
    //            //        Convert.ToDateTime(
    //            //            dtIn.Rows[0]["TimeIN"]
    //            //        ).ToString("hh:mm tt");
    //            //}


    //            // =================================================
    //            // GET OUT TIME
    //            // =================================================

    //            //string outTime = "";

    //            //if (dtOut.Rows.Count > 0)
    //            //{
    //            //    outTime =
    //            //        Convert.ToDateTime(
    //            //            dtOut.Rows[0]["TimeOUT"]
    //            //        ).ToString("hh:mm tt");
    //            //}


    //            // =================================================
    //            // WORKING HOURS
    //            // =================================================

    //            //string workingHours = "";

    //            //if (dtIn.Rows.Count > 0 &&
    //            //    dtOut.Rows.Count > 0)
    //            //{
    //            //    DateTime inDateTime =
    //            //        Convert.ToDateTime(
    //            //            dtIn.Rows[0]["TimeIN"]
    //            //        );

    //            //    DateTime outDateTime =
    //            //        Convert.ToDateTime(
    //            //            dtOut.Rows[0]["TimeOUT"]
    //            //        );

    //            //    TimeSpan workTime =
    //            //        outDateTime - inDateTime;

    //            //    if (workTime.TotalMinutes < 0)
    //            //    {
    //            //        outDateTime =
    //            //            outDateTime.AddDays(1);

    //            //        workTime =
    //            //            outDateTime - inDateTime;
    //            //    }

    //            //    workingHours =
    //            //        ((int)workTime.TotalHours)
    //            //        .ToString("00")
    //            //        + ":" +
    //            //        workTime.Minutes.ToString("00");
    //            //}


    //            // =================================================
    //            // ATTENDANCE STATUS
    //            // =================================================

    //            //string attendanceStatus = "";
    //            //string dayAbbrev = currentDate.DayOfWeek.ToString().Substring(0, 3);
    //            //bool isWeekOff = !string.IsNullOrEmpty(weekOff) &&
    //            //     dayAbbrev.Equals(
    //            //         weekOff.Substring(
    //            //             0,
    //            //             Math.Min(3, weekOff.Length)
    //            //         ),
    //            //         StringComparison.OrdinalIgnoreCase
    //            //     );

    //            //if (isHoliday)
    //            //{
    //            //    attendanceStatus =
    //            //        "NH / " + workingHours;
    //            //}
    //            //else if (isWeekOff)
    //            //{
    //            //    attendanceStatus =
    //            //        "WH / " + workingHours;
    //            //}
    //            //else if (dtIn.Rows.Count > 0)
    //            //{
    //            //    attendanceStatus = workingHours;
    //            //}
    //            //else
    //            //{
    //            //    attendanceStatus = "Absent";
    //            //}

    //            // =================================================
    //            // TIME IN / OUT
    //            // =================================================

    //            //string timeIn1 = "";
    //            //string timeOut1 = "";
    //            //string timeIn2 = "";
    //            //string timeOut2 = "";
    //            //string timeIn3 = "";
    //            //string timeOut3 = "";
    //            //string timeIn4 = "";
    //            //string timeOut4 = "";

    //            //if (dtIn.Rows.Count > 0)
    //            //{
    //            //    timeIn1 = Convert.ToDateTime(
    //            //        dtIn.Rows[0]["TimeIN"]).ToString("hh:mm tt");
    //            //}

    //            //if (dtOut.Rows.Count > 0)
    //            //{
    //            //    timeOut1 = Convert.ToDateTime(
    //            //        dtOut.Rows[0]["TimeOUT"]).ToString("hh:mm tt");
    //            //}

    //            //if (dtIn.Rows.Count > 1)
    //            //{
    //            //    timeIn2 = Convert.ToDateTime(
    //            //        dtIn.Rows[1]["TimeIN"]).ToString("hh:mm tt");
    //            //}

    //            //if (dtOut.Rows.Count > 1)
    //            //{
    //            //    timeOut2 = Convert.ToDateTime(
    //            //        dtOut.Rows[1]["TimeOUT"]).ToString("hh:mm tt");
    //            //}

    //            //if (dtIn.Rows.Count > 2)
    //            //{
    //            //    timeIn3 = Convert.ToDateTime(
    //            //        dtIn.Rows[2]["TimeIN"]).ToString("hh:mm tt");
    //            //}

    //            //if (dtOut.Rows.Count > 2)
    //            //{
    //            //    timeOut3 = Convert.ToDateTime(
    //            //        dtOut.Rows[2]["TimeOUT"]).ToString("hh:mm tt");
    //            //}

    //            //if (dtIn.Rows.Count > 3)
    //            //{
    //            //    timeIn4 = Convert.ToDateTime(
    //            //        dtIn.Rows[3]["TimeIN"]).ToString("hh:mm tt");
    //            //}

    //            //if (dtOut.Rows.Count > 3)
    //            //{
    //            //    timeOut4 = Convert.ToDateTime(
    //            //        dtOut.Rows[3]["TimeOUT"]).ToString("hh:mm tt");
    //            //}


    //            // =================================================
    //            // CREATE REPORT DATA
    //            // =================================================

    //            SSQL = "select EM.ExistingCode as EmployeeCode,EM.FirstName as EmployeeName,EM.FamilyDetails as FatherName ";
    //            SSQL += ",EM.DeptName as Department,Em.Designation as Designation,Attn_Date_Str as AttDate, ";
    //            SSQL += "Isnull(Case When Wh_Count='0.0' then TimeIn Else 'WO' End ,0)as InTime,  ";
    //            SSQL += "Isnull(Case When Wh_Count='0.0' Then TimeOUT  Else 'WO' END ,0) as OutTime,Total_Hrs1 as WorkingHours, ";
    //            SSQL += "Case When Present = '1.0' then '1.0' ";
    //            SSQL += "when Wh_Present_Count= '1.0' then '1.0' ";
    //            SSQL += "When Present = '0.5' then '0.5' ";
    //            SSQL += "when Wh_Present_Count= '0.5' then '0.5' Else '0.0' End As Present ";
    //            SSQL += "from LogTime_Days LD ";
    //            SSQL += "Inner Join Employee_Mst EM on EM.Compcode=LD.COMPcode and EM.Loccode=LD.Loccode and EM.Existingcode=LD.Existingcode ";
    //            SSQL += "and EM.Firstname=LD.Firstname ";
    //            SSQL += "where LD.compcode='" + SessionCcode + "' and LD.LocCode='" + SessionLcode + "' and LD.existingcode='"+ ExistingCode + "' ";
    //            SSQL += "and convert(datetime,Attn_Date_Str,103)>=convert(date,'"+fromDate+"',103) ";
    //            SSQL += "and convert(datetime,Attn_Date_Str,103)<=convert(date,'"+toDate+"',103)	";

    //            DataTable dayDT =objdata.RptEmployeeMultipleDetails(SSQL);

    //            ds.Tables.Add(DataCell);
    //            //ReportDocument report = new ReportDocument();
    //            report.Load(Server.MapPath("~/Crystal/ConsolidateReport.rpt"));

    //            report.Database.Tables[0].SetDataSource(ds.Tables[0]);

    //            //report.DataDefinition.FormulaFields["New_Formula"].Text = "'" + "Total Number of Below " + BelowHrs + " Hours :" + "'";
    //            report.ExportToHttpResponse(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, Response, false, "");
    //            CrystalReportViewer1.ReportSource = report;

    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        //Response.Clear();

    //        //Response.Write("<h3>Crystal report error</h3>");
    //        //Response.Write("<pre>" + Server.HtmlEncode(ex.ToString()) + "</pre>");

    //        //Response.End();


    //    }
    //}
}