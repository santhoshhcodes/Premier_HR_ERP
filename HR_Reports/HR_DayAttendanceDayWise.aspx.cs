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
using System.Data.SqlClient;
using Altius.BusinessAccessLayer.BALDataAccess;
using System.Security.Cryptography;
using System.Collections.Specialized;
using System.Text;
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;
using System.IO;

using OfficeOpenXml;
using OfficeOpenXml.Style;


public partial class HR_Reports_HR_DayAttendanceDayWise : System.Web.UI.Page
{
    string ShiftType1 = "";
    string Date = "";
    string Status = "";

    String constr = ConfigurationManager.AppSettings["ConnectionString"];
    SqlConnection con;

    string SessionCompanyName;
    string SessionLocationName;
    string SessionAdmin;
    string SessionCcode;
    string SessionLcode;
    string SessionUserType;
    string ss = "";

    string Report_Date_Str = "";
    string Report_Date_Str1 = "";
    string Report_Shift_From_Time = "";
    string Report_Shift_To_Time = "";
    string Report_Shift_Name = "";

    string Report_Shift_BRK_From_Time = "00:00";
    string Report_Shift_BRK_To_Time = "00:00";

    string Break_Out_From_Time = "00:00";
    string Break_Out_To_Time = "00:00";
    string Break_In_From_Time = "00:00";
    string Break_In_To_Time = "00:00";
    string Break_Date = "";

    ReportDocument report = new ReportDocument();
    BALDataAccess objdata = new BALDataAccess();
    //  EmployeeDetailsClass objEmpDetails = new EmployeeDetailsClass();



    string SSQL = "";
    string Adolescent_Shift;
    DataSet ds = new DataSet();

    string Division = "";
    DataTable AutoDTable = new DataTable();
    DataTable DataCell = new DataTable();
    DataTable dt = new DataTable();


    string Datestr = "";
    string Datestr1 = "";
    string ShiftType = "";
    DataTable mDataSet = new DataTable();

    DataTable mLocalDS_INTAB = new DataTable();
    DataTable mLocalDS_OUTTAB = new DataTable();
    string Date_Value_Str;
    string Time_IN_Str = "";
    string Time_Out_Str = "";
    int time_Check_dbl = 0;
    string Total_Time_get = "";

    DataRow dtRow;

    DataTable MLocal_Day = new DataTable();
    DataTable Payroll_DS = new DataTable();

    string Shift_Start_Time;
    string Shift_End_Time;
    string Employee_Time = "";
    DateTime ShiftdateStartIN = new DateTime();
    DateTime ShiftdateEndIN = new DateTime();
    DateTime EmpdateIN = new DateTime();
    string ColumnName = "";
    double Totol_Hours_Check = 0;
    double Totol_Hours_Check_1 = 8.2;
    string[] Time_Split_Str;
    string Time_IN_Get;
    string Time_Out_Update = "";
    long Random_No_Get;
    string[] Time_Minus_Value_Check;
    string Punching_Type_Str = "Full Punching";
    string ReportName = "";
    string Punching_Type = "";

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

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Isadmin"] == null)
        {
            Response.Redirect("../Default.aspx");
            Response.Write("Your session expired");
        }
        else
        {
            if (!IsPostBack)
            {

                Page.Title = "Spay Module | Report-Day Attendance Day Wise";
                //HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Dashboard"));
                //li.Attributes.Add("class", "droplink active open");
            }
            SessionCcode = Session["Ccode"].ToString();
            SessionLcode = Session["Lcode"].ToString();
            SessionAdmin = Session["Isadmin"].ToString();
            //SessionCompanyName = Session["CompanyName"].ToString();
            //SessionLocationName = Session["LocationName"].ToString();
            SessionUserType = Session["Isadmin"].ToString();

            Status = Request.QueryString["Status"].ToString();
            ShiftType1 = Request.QueryString["ShiftType1"].ToString();
            Date = Request.QueryString["Date"].ToString();
            Division = Request.QueryString["Division"].ToString();
            Punching_Type_Str = Request.QueryString["Punching_Type"].ToString();
            ReportName = Request.QueryString["ReportName"].ToString();

            //Punching_Type = Request.QueryString["PunchType"].ToString();

            //Session.Remove("excel");
            //if (SessionUserType == "1")
            //{
            //    GetAttdDayWise_Change();
            //}

            if (ReportName == "DAY ATTENDANCE - DAY WISE")
            {
                if (SessionUserType == "SystemAdmin")
                {
                    GetAttdDayWise_Change();
                }
                else
                {
                    GetAttdDayWise_Change(); //NonAdminGetAttdDayWise_Change();
                }
            }
            else if (ReportName == "DAY WISE ATTN. - AUTO MAIL REPORT")
            {
                Day_Wise_Attendance_Auto_Mail_Report();
            }
            else
            {
                Attendance_Tally_Report();
            }

        }
    }

    public void NonAdminGetAttdDayWise_Change()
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


        AutoDTable.Columns.Add("SNo");
        AutoDTable.Columns.Add("Dept");
        AutoDTable.Columns.Add("Type");
        AutoDTable.Columns.Add("Shift");


        AutoDTable.Columns.Add("EmpCode");
        AutoDTable.Columns.Add("ExCode");
        AutoDTable.Columns.Add("Name");
        AutoDTable.Columns.Add("TimeIN");
        AutoDTable.Columns.Add("TimeOUT");
        AutoDTable.Columns.Add("MachineID");
        AutoDTable.Columns.Add("Category");
        AutoDTable.Columns.Add("SubCategory");
        AutoDTable.Columns.Add("TotalMIN");
        AutoDTable.Columns.Add("GrandTOT");
        AutoDTable.Columns.Add("ShiftDate");
        AutoDTable.Columns.Add("CompanyName");
        AutoDTable.Columns.Add("LocationName");

        DataCell.Columns.Add("CompanyName");
        DataCell.Columns.Add("LocationName");
        DataCell.Columns.Add("ShiftDate");
        DataCell.Columns.Add("SNo");
        DataCell.Columns.Add("Dept");
        DataCell.Columns.Add("Type");
        DataCell.Columns.Add("Shift");
        DataCell.Columns.Add("Category");
        DataCell.Columns.Add("SubCategory");
        DataCell.Columns.Add("EmpCode");
        DataCell.Columns.Add("ExCode");
        DataCell.Columns.Add("Name");
        DataCell.Columns.Add("TimeIN");
        DataCell.Columns.Add("TimeOUT");

        DataCell.Columns.Add("TotalMIN");
        DataCell.Columns.Add("GrandTOT");
        DataCell.Columns.Add("MachineID");
        DataCell.Columns.Add("PrepBy");
        DataCell.Columns.Add("PrepDate");






        DataTable mLocalDS = new DataTable();

        string ng = string.Format(Date, "MM-dd-yyyy");
        Datestr = Convert.ToDateTime(Date).AddDays(0).ToShortDateString();
        Datestr1 = Convert.ToDateTime(Date).AddDays(1).ToShortDateString();
        DateTime date1 = Convert.ToDateTime(ng);
        DateTime date2 = date1.AddDays(1);

        SSQL = "";
        SSQL = "Select shiftDesc,StartIN,EndIN,StartOUT,EndOUT,StartIN_Days,";
        SSQL = SSQL + " EndIN_Days,StartOUT_Days,EndOUT_Days ";
        SSQL = SSQL + " from Shift_Mst Where CompCode='" + SessionCcode + "'";
        SSQL = SSQL + " And LocCode='" + SessionLcode + "'";
        if (ShiftType1 != "ALL")
        {
            SSQL = SSQL + " And shiftDesc='" + ShiftType1 + "'";
        }
        SSQL = SSQL + " Order By shiftDesc";

        mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

        if (SessionLcode == "UNIT I")
        {
            for (int i = 0; i < mLocalDS.Rows.Count; i++)
            {
                if (mLocalDS.Rows[i]["shiftDesc"] == "SHIFT10")
                {
                    mLocalDS.Rows[i]["StartIN_Days"] = -1;
                    mLocalDS.Rows[i]["EndIN_Days"] = 0;
                }
            }

        }

        int mStartINRow = 0;
        int mStartOUTRow = 0;

        for (int iTabRow = 0; iTabRow < mLocalDS.Rows.Count; iTabRow++)
        {
            if (AutoDTable.Rows.Count <= 1)
            {
                mStartOUTRow = 0;
            }
            else
            {
                mStartOUTRow = AutoDTable.Rows.Count - 1;
            }

            if (mLocalDS.Rows[iTabRow]["shiftDesc"].ToString() == "GENERAL")
            {
                ShiftType = "GENERAL";

            }
            else
            {
                ShiftType = "SHIFT";
            }
            string sIndays_str = mLocalDS.Rows[iTabRow]["StartIN_Days"].ToString();
            double sINdays = Convert.ToDouble(sIndays_str);
            string eIndays_str = mLocalDS.Rows[iTabRow]["EndIN_Days"].ToString();
            double eINdays = Convert.ToDouble(eIndays_str);
            if (ShiftType == "GENERAL")
            {
                SSQL = "";
                SSQL = "Select LT.MachineID,Min(LT.TimeIN) as [TimeIN] from LogTime_IN LT inner join " + TableName + " EM on EM.MachineID_Encrypt=LT.MachineID ";
                SSQL = SSQL + " Where LT.Compcode='" + SessionCcode + "'";
                SSQL = SSQL + " And LT.LocCode='" + SessionLcode + "' and EM.Eligible_PF='1' ";

                if (Division != "-Select-")
                {
                    SSQL = SSQL + " And EM.Division = '" + Division + "'";
                }



                SSQL = SSQL + "And LT.TimeIN >='" + date1.ToString("yyyy/MM/dd") + " " + "02:00" + "'";
                SSQL = SSQL + "And LT.TimeIN <='" + date2.ToString("yyyy/MM/dd") + " " + "02:00" + "'";
                SSQL = SSQL + " AND EM.ShiftType='" + ShiftType + "' And EM.Compcode='" + SessionCcode + "'";
                SSQL = SSQL + " And EM.LocCode='" + SessionLcode + "' And (EM.IsActive='Yes' or CONVERT(DATETIME,EM.DOR,103)>= CONVERT(DATETIME,'" + Convert.ToDateTime(Date).ToString("dd/MM/yyyy") + "',103))";
                SSQL = SSQL + " Group By LT.MachineID";
                SSQL = SSQL + " Order By Min(LT.TimeIN)";
            }

            else if (ShiftType == "SHIFT")
            {

                SSQL = "";
                SSQL = "Select LT.MachineID,Min(LT.TimeIN) as [TimeIN] from LogTime_IN LT inner join " + TableName + " EM on EM.MachineID_Encrypt=LT.MachineID ";
                SSQL = SSQL + " Where LT.Compcode='" + SessionCcode + "'";
                SSQL = SSQL + " And LT.LocCode='" + SessionLcode + "' and EM.Eligible_PF='1'";
                SSQL = SSQL + " And EM.Compcode='" + SessionCcode + "' And EM.LocCode='" + SessionLcode + "' And (EM.IsActive='Yes' or CONVERT(DATETIME,EM.DOR,103)>= CONVERT(DATETIME,'" + Convert.ToDateTime(Date).ToString("dd/MM/yyyy") + "',103))";



                if (Division != "-Select-")
                {
                    SSQL = SSQL + " And EM.Division = '" + Division + "'";
                }


                SSQL = SSQL + "  And LT.TimeIN >='" + date1.AddDays(sINdays).ToString("yyyy/MM/dd") + " " + mLocalDS.Rows[iTabRow]["StartIN"].ToString() + "' ";
                SSQL = SSQL + " And LT.TimeIN <='" + date1.AddDays(eINdays).ToString("yyyy/MM/dd") + " " + mLocalDS.Rows[iTabRow]["EndIN"].ToString() + "'";

                SSQL = SSQL + " Group By LT.MachineID";
                SSQL = SSQL + " Order By Min(LT.TimeIN)";
            }
            else
            {
                SSQL = "";
                SSQL = "Select LT.MachineID,Min(LT.TimeIN) as [TimeIN] from LogTime_IN LT inner join " + TableName + " EM on EM.MachineID_Encrypt=LT.MachineID ";
                SSQL = SSQL + " Where LT.Compcode='" + SessionCcode + "'";
                SSQL = SSQL + " And LT.LocCode='" + SessionLcode + "'And (EM.IsActive='Yes' or CONVERT(DATETIME,EM.DOR,103)>= CONVERT(DATETIME,'" + Convert.ToDateTime(Date).ToString("dd/MM/yyyy") + "',103))";
                if (Division != "-Select-")
                {
                    SSQL = SSQL + " And EM.Division = '" + Division + "'";
                }


                SSQL = SSQL + "  And LT.TimeIN >='" + date1.AddDays(sINdays).ToString("yyyy/MM/dd") + " " + mLocalDS.Rows[iTabRow]["StartIN"].ToString() + "' ";
                SSQL = SSQL + " And LT.TimeIN <='" + date2.AddDays(eINdays).ToString("yyyy/MM/dd") + " " + mLocalDS.Rows[iTabRow]["EndIN"].ToString() + "' ";
                SSQL = SSQL + " AND EM.ShiftType='" + ShiftType + "' and EM.IsNonAdmin='2'";
                SSQL = SSQL + " Group By LT.MachineID Order By Min(LT.TimeIN)";
            }



            mDataSet = objdata.RptEmployeeMultipleDetails(SSQL);



            if (mDataSet.Rows.Count > 0)
            {
                string MachineID;

                for (int iRow = 0; iRow < mDataSet.Rows.Count; iRow++)
                {

                    Boolean chkduplicate = false;
                    chkduplicate = false;

                    for (int ia = 0; ia < AutoDTable.Rows.Count; ia++)
                    {
                        string id = mDataSet.Rows[iRow]["MachineID"].ToString();

                        if (id == AutoDTable.Rows[ia][9].ToString())
                        {
                            chkduplicate = true;
                        }
                    }




                    MachineID = UTF8Decryption(mDataSet.Rows[iRow]["MachineID"].ToString());
                    // 'Get Employee Week OF DAY
                    DataTable DS_WH = new DataTable();
                    string Emp_WH_Day = "";
                    string DOJ_Date_Str = "";

                    SSQL = "Select * from " + TableName + " where MachineID='" + MachineID + "' And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    DS_WH = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DS_WH.Rows.Count != 0)
                    {
                        Emp_WH_Day = DS_WH.Rows[0]["WeekOff"].ToString();
                        DOJ_Date_Str = DS_WH.Rows[0]["DOJ"].ToString();
                    }
                    else
                    {
                        Emp_WH_Day = "";
                    }

                    // 'Check Week off
                    DateTime CurrentDate = Convert.ToDateTime(Date.ToString());
                    string day = CurrentDate.DayOfWeek.ToString();
                    string MonthName = CurrentDate.ToString("dddd");
                    if (Emp_WH_Day.ToString() == MonthName.ToString())
                    {
                        ColumnName = "WH";
                    }

                    Date_Value_Str = string.Format(Date, "yyyy/MM/dd");


                    // 'check NFH
                    string qry_nfh = "Select NFHDate from NFH_Mst where NFHDate= CONVERT(DATETIME,'" + Convert.ToDateTime(Date).ToString("dd/MM/yyyy") + "',103) AND Form25_NFH_Present='No'";
                    MLocal_Day = objdata.RptEmployeeMultipleDetails(qry_nfh);




                    //'check NFH Form25_NFH_Present='Yes'

                    string qry_nfh1 = "Select NFHDate from NFH_Mst where NFHDate=CONVERT(DATETIME,'" + Convert.ToDateTime(Date).ToString("dd/MM/yyyy") + "',103) AND Form25_NFH_Present='Yes'";
                    MLocal_Day = objdata.RptEmployeeMultipleDetails(qry_nfh1);
                    if (MLocal_Day.Rows.Count > 0)
                    {
                        ColumnName = "NH-";
                    }
                    // 'Check SHIFT CHANGE TIME DETAILS
                    string Query = "";
                    DataTable Shift_Change_DS = new DataTable();

                    //Query = "Select * from ShiftChange_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                    //Query = Query + " And ShiftDate='" + Date + "' and Machine_Encrypt='" + mDataSet.Rows[iRow]["MachineID"].ToString() + "'";
                    //Shift_Change_DS = objdata.RptEmployeeMultipleDetails(Query);
                    //if (Shift_Change_DS.Rows.Count != 0)
                    //{
                    //    if (ShiftType1 == "ALL" || ShiftType == Shift_Change_DS.Rows[0]["ShiftDesc"])
                    //    {

                    //    }
                    //    else
                    //    {
                    //        chkduplicate = true;
                    //    }

                    //}

                    if (chkduplicate == false)
                    {
                        AutoDTable.NewRow();
                        AutoDTable.Rows.Add();

                        AutoDTable.Rows[AutoDTable.Rows.Count - 1][3] = mLocalDS.Rows[iTabRow]["ShiftDesc"].ToString();

                        if (ShiftType == "SHIFT")
                        {
                            string str = mDataSet.Rows[iRow][1].ToString();


                            if (ColumnName == "WH")
                            {
                                AutoDTable.Rows[AutoDTable.Rows.Count - 1][7] = "WH";
                            }
                            else if (ColumnName == "NH-")
                            {
                                AutoDTable.Rows[AutoDTable.Rows.Count - 1][7] = "NH-" + String.Format("{0:hh:mm tt}", mDataSet.Rows[iRow]["TimeIN"]);
                            }
                            else
                            {
                                AutoDTable.Rows[AutoDTable.Rows.Count - 1][7] = String.Format("{0:hh:mm tt}", mDataSet.Rows[iRow]["TimeIN"]);
                            }

                        }
                        else
                        {
                            if (ColumnName == "WH")
                            {
                                AutoDTable.Rows[AutoDTable.Rows.Count - 1][7] = "WH";
                            }
                            else if (ColumnName == "NH-")
                            {
                                AutoDTable.Rows[AutoDTable.Rows.Count - 1][7] = "NH-" + String.Format("{0:hh:mm tt}", mDataSet.Rows[iRow]["TimeIN"]);
                            }
                            else
                            {
                                AutoDTable.Rows[AutoDTable.Rows.Count - 1][7] = String.Format("{0:hh:mm tt}", mDataSet.Rows[iRow]["TimeIN"]);
                            }
                        }
                        MachineID = (UTF8Decryption(mDataSet.Rows[iRow]["MachineID"].ToString()));

                        AutoDTable.Rows[AutoDTable.Rows.Count - 1][9] = MachineID.ToString();


                    }
                    mStartINRow += 1;
                    ColumnName = "";
                }

            }


            SSQL = "";
            SSQL = "Select MachineID,Max(TimeOUT) as [TimeOUT] from LogTime_OUT ";


            SSQL = SSQL + " Where Compcode='" + SessionCcode + "'";
            SSQL = SSQL + " And LocCode='" + SessionLcode + "'";


            if (mLocalDS.Rows[iTabRow]["shiftDesc"] == "SHIFT1")
            {
                SSQL = SSQL + " and TimeOUT >='" + date1.AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00" + "'";
                SSQL = SSQL + " and TimeOUT <='" + date1.AddDays(1).ToString("yyyy/MM/dd") + " " + "10:00" + "'";
            }
            else
            {
                SSQL = SSQL + " and TimeOUT >='" + date1.AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00" + "'";
                SSQL = SSQL + " and TimeOUT <='" + date1.AddDays(1).ToString("yyyy/MM/dd") + " " + "10:00" + "'";
            }


            SSQL = SSQL + " Group By MachineID";
            SSQL = SSQL + " Order By Max(TimeOUT)";

            mDataSet = objdata.RptEmployeeMultipleDetails(SSQL);
            string InMachine_IP = "";
            DataTable mLocalDS_out = new DataTable();
            long Random_No_Fixed = 1;

            for (int iRow2 = mStartOUTRow; iRow2 < AutoDTable.Rows.Count; iRow2++)
            {
                InMachine_IP = UTF8Encryption(AutoDTable.Rows[iRow2][9].ToString());


                SSQL = "Select MachineID,TimeOUT from LogTime_OUT where MachineID='" + InMachine_IP + "'";
                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";

                //'Day Atten. Time Order by Change (Naveen Cotton Mill (P) Ltd)
                if (AutoDTable.Rows[iRow2][3] == "SHIFT1")
                {
                    SSQL = SSQL + " And TimeOUT >='" + date1.AddDays(0).ToString("yyyy/MM/dd") + " " + "08:00" + "'";
                    SSQL = SSQL + " And TimeOUT <='" + date1.AddDays(0).ToString("yyyy/MM/dd") + " " + "23:45" + "' Order by TimeOUT Asc";

                }
                else
                {
                    SSQL = SSQL + " and TimeOUT >='" + date1.AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00" + "'";
                    SSQL = SSQL + " and TimeOUT <='" + date1.AddDays(1).ToString("yyyy/MM/dd") + " " + "10:00" + "' Order by TimeOUT Asc";

                }
                mLocalDS_out = objdata.RptEmployeeMultipleDetails(SSQL);


                if (mLocalDS_out.Rows.Count <= 0)
                {

                }
                else
                {
                    if (AutoDTable.Rows[iRow2][9].ToString() == UTF8Decryption(mLocalDS_out.Rows[0][0].ToString()))
                    {
                        AutoDTable.Rows[iRow2][8] = string.Format("{0:hh:mm tt}", mLocalDS_out.Rows[0][1]);
                    }

                }


                Time_IN_Str = "";
                Time_Out_Str = "";

                Date_Value_Str = string.Format(Date, "yyyy/MM/dd");
                if (SessionLcode == "UNIT I" && mLocalDS.Rows[iTabRow]["shiftDesc"] == "SHIFT10")
                {
                    SSQL = "Select TimeIN from LogTime_IN where MachineID='" + InMachine_IP + "'";
                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And TimeIN >='" + date1.AddDays(0).ToString("yyyy/MM/dd") + " " + "23:00' And TimeIN <='" + date1.AddDays(-1).ToString("yyyy/MM/dd") + " " + "00:59' Order by TimeIN ASC";

                }
                else
                {
                    SSQL = "Select TimeIN from LogTime_IN where MachineID='" + InMachine_IP + "'";
                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And TimeIN >='" + date1.AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + date1.AddDays(1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";

                }

                mLocalDS_INTAB = objdata.RptEmployeeMultipleDetails(SSQL);

                DateTime InTime_Check = new DateTime();
                DateTime InToTime_Check = new DateTime();
                TimeSpan InTime_TimeSpan;
                string From_Time_Str = "";
                string To_Time_Str = "";
                DataTable DS_Time = new DataTable();
                DataTable DS_InTime = new DataTable();
                string Final_InTime = "";
                string Final_OutTime = "";
                string Final_Shift = "";
                DataTable Shift_DS = new DataTable();
                int K = 0;
                Boolean Shift_Check_blb = false;




                //'Get Employee Week OF DAY
                string MachineID;
                MachineID = (UTF8Decryption(InMachine_IP));

                //  ' Agin Calculate Week Off because ColumnName = "" so
                DataTable DS_WH = new DataTable();
                string Emp_WH_Day = "";
                string DOJ_Date_Str = "";

                SSQL = "Select * from " + TableName + " where MachineID='" + MachineID + "' And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                DS_WH = objdata.RptEmployeeMultipleDetails(SSQL);
                if (DS_WH.Rows.Count != 0)
                {
                    Emp_WH_Day = DS_WH.Rows[0]["WeekOff"].ToString();
                    DOJ_Date_Str = DS_WH.Rows[0]["DOJ"].ToString();
                }
                else
                {
                    Emp_WH_Day = "";
                }

                DateTime CurrentDate = Convert.ToDateTime(Date.ToString());
                string day = CurrentDate.DayOfWeek.ToString();
                string MonthName = CurrentDate.ToString("dddd");
                if (Emp_WH_Day.ToString() == MonthName.ToString())
                {
                    ColumnName = "WH";
                }

                // 'check NFH Form25_NFH_Present='Yes'

                string qry_nfh1 = "Select NFHDate from NFH_Mst where NFHDate=CONVERT(DATETIME,'" + Convert.ToDateTime(Date).ToString("dd/MM/yyyy") + "',103) AND Form25_NFH_Present='Yes'";
                MLocal_Day = objdata.RptEmployeeMultipleDetails(qry_nfh1);
                if (MLocal_Day.ToString() == MonthName.ToString())
                {
                    ColumnName = "NH-";
                }

                Date_Value_Str = string.Format(Date, "yyyy/MM/dd");
                if (ColumnName == "WH")
                {
                    AutoDTable.Rows[iRow2][8] = ColumnName;
                    AutoDTable.Rows[iRow2][12] = ColumnName;
                    AutoDTable.Rows[iRow2][13] = ColumnName;

                }
                else
                {
                    if (AutoDTable.Rows[iRow2][3] == "SHIFT1" || AutoDTable.Rows[iRow2][3] == "SHIFT2")
                    {
                        if (ColumnName == "NH-")
                        {
                            string[] NHandTime = AutoDTable.Rows[iRow2][7].ToString().Split('-');
                            Time_IN_Get = NHandTime[1];
                            InTime_Check = Convert.ToDateTime(Time_IN_Get);

                        }
                        else
                        {
                            InTime_Check = Convert.ToDateTime(AutoDTable.Rows[iRow2][7].ToString());
                        }


                        InToTime_Check = InTime_Check.AddHours(2);

                        string InTime_Check_str = string.Format("{0:hh\\:mm\\:ss}", InTime_Check);
                        string InToTime_Check_str = string.Format("{0:hh\\:mm\\:ss}", InToTime_Check);
                        InTime_TimeSpan = TimeSpan.Parse(InTime_Check_str);
                        From_Time_Str = InTime_TimeSpan.Hours + ":" + InTime_TimeSpan.Minutes;
                        InTime_TimeSpan = TimeSpan.Parse(InToTime_Check_str);
                        To_Time_Str = InTime_TimeSpan.Hours + ":" + InTime_TimeSpan.Minutes;



                        //'Two Hours OutTime Check
                        SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + InMachine_IP + "'";
                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And TimeOUT >='" + date1.AddDays(0).ToString("yyyy/MM/dd") + " " + From_Time_Str + "' And TimeOUT <='" + date1.AddDays(0).ToString("yyyy/MM/dd") + " " + To_Time_Str + "' Order by TimeOUT Asc";
                        DS_Time = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DS_Time.Rows.Count != 0)
                        {
                            SSQL = "Select TimeIN from LogTime_IN where MachineID='" + InMachine_IP + "'";
                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And TimeIN >='" + date1.AddDays(0).ToString("yyyy/MM/dd") + " " + To_Time_Str + "' And TimeIN <='" + date1.AddDays(1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";
                            DS_InTime = objdata.RptEmployeeMultipleDetails(SSQL);
                            if (DS_InTime.Rows.Count != 0)
                            {
                                Final_InTime = DS_InTime.Rows[0][0].ToString();


                                //'Check With IN Time Shift
                                SSQL = "Select * from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ShiftDesc like '%SHIFT%'";
                                Shift_DS = objdata.RptEmployeeMultipleDetails(SSQL);
                                Shift_Check_blb = false;
                                for (int k = 0; k < Shift_DS.Rows.Count; k++)
                                {
                                    string a = Shift_DS.Rows[k]["StartIN_Days"].ToString();
                                    int b = Convert.ToInt16(a.ToString());
                                    Shift_Start_Time = date1.AddDays(b).ToString("yyyy/MM/dd") + " " + Shift_DS.Rows[k]["StartIN"].ToString();
                                    string a1 = Shift_DS.Rows[k]["EndIN_Days"].ToString();
                                    int b1 = Convert.ToInt16(a1.ToString());
                                    Shift_End_Time = date1.AddDays(b1).ToString("yyyy/MM/dd") + " " + Shift_DS.Rows[k]["EndIN"].ToString();

                                    ShiftdateStartIN = Convert.ToDateTime(Shift_Start_Time.ToString());
                                    ShiftdateEndIN = Convert.ToDateTime(Shift_End_Time.ToString());

                                    EmpdateIN = Convert.ToDateTime(Final_InTime.ToString());
                                    if (EmpdateIN >= ShiftdateStartIN && EmpdateIN <= ShiftdateEndIN)
                                    {
                                        Final_Shift = Shift_DS.Rows[k]["ShiftDesc"].ToString();
                                        Shift_Check_blb = true;
                                    }
                                }
                                if (Shift_Check_blb == true)
                                {
                                    //'IN Time And Shift Update
                                    AutoDTable.Rows[iRow2][3] = Final_Shift.ToString();
                                    if (ColumnName == "NH-")
                                    {
                                        AutoDTable.Rows[iRow2][7] = "NH-" + string.Format("{0:hh:mm tt}", Final_InTime);
                                    }
                                    else
                                    {
                                        AutoDTable.Rows[iRow2][7] = string.Format("{0:hh:mm tt}", Final_InTime);
                                    }
                                    // 'IN Time Query Update
                                    SSQL = "Select TimeIN from LogTime_IN where MachineID='" + InMachine_IP + "'";
                                    SSQL = SSQL + " And Compcode='" + SessionLcode + "' And LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " And TimeIN >='" + date1.AddDays(0).ToString("yyyy/MM/dd") + " " + To_Time_Str + "' And TimeIN <='" + date1.AddDays(1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";
                                    mLocalDS_INTAB = objdata.RptEmployeeMultipleDetails(SSQL);

                                    // 'Out Time Query Update
                                    if (Final_Shift == "SHIFT2")
                                    {
                                        SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + InMachine_IP + "'";
                                        SSQL = SSQL + " And Compcode='" + SessionLcode + "' And LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " And TimeOUT >='" + date1.AddDays(0).ToString("yyyy/MM/dd") + " " + "13:00' And TimeOUT <='" + date1.AddDays(1).ToString("yyyy/MM/dd") + " " + "03:00' Order by TimeOUT Asc";

                                    }
                                    else
                                    {
                                        SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + InMachine_IP + "'";
                                        SSQL = SSQL + " And Compcode='" + SessionLcode + "' And LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " And TimeOUT >='" + date1.AddDays(0).ToString("yyyy/MM/dd") + " " + "17:40' And TimeOUT <='" + date1.AddDays(1).ToString("yyyy/MM/dd") + " " + "10:00' Order by TimeOUT Asc";

                                    }

                                    DS_Time = objdata.RptEmployeeMultipleDetails(SSQL);

                                    if (DS_Time.Rows.Count != 0)
                                    {
                                        if (ColumnName == "NH-")
                                        {
                                            AutoDTable.Rows[iRow2][8] = "NH-" + string.Format("{0:hh:mm tt}", (DS_Time.Rows[0][0]));
                                        }
                                        else
                                        {
                                            AutoDTable.Rows[iRow2][8] = String.Format("{0:hh:mm tt}", DS_Time.Rows[0][0]);
                                        }

                                    }

                                }
                                else
                                {
                                    if (AutoDTable.Rows[iRow2][3] == "SHIFT1")
                                    {
                                        SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + InMachine_IP + "'";
                                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " And TimeOUT >='" + date1.AddDays(0).ToString("yyyy/MM/dd") + " " + "06:00' And TimeOUT <='" + date1.AddDays(0).ToString("yyyy/MM/dd") + " " + "13:00' Order by TimeOUT Asc";

                                    }
                                    else
                                    {
                                        SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + InMachine_IP + "'";
                                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " And TimeOUT >='" + date1.AddDays(0).ToString("yyyy/MM/dd") + " " + "13:00' And TimeOUT <='" + date1.AddDays(1).ToString("yyyy/MM/dd") + " " + "03:00' Order by TimeOUT Asc";

                                    }
                                    DS_Time = objdata.RptEmployeeMultipleDetails(SSQL);
                                    // 'Out Time Update
                                    if (DS_Time.Rows.Count != 0)
                                    {
                                        if (ColumnName == "NH-")
                                        {
                                            AutoDTable.Rows[iRow2][8] = "NH-" + string.Format("{0:hh:mm tt}", (DS_Time.Rows[0][0]));
                                        }
                                        else
                                        {
                                            AutoDTable.Rows[iRow2][8] = String.Format("{0:hh:mm tt}", DS_Time.Rows[0][0]);
                                        }
                                    }

                                }
                            }
                            else
                            {
                                if (AutoDTable.Rows[iRow2][3] == "SHIFT1")
                                {
                                    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + InMachine_IP + "'";
                                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " And TimeOUT >='" + date1.AddDays(0).ToString("yyyy/MM/dd") + " " + "06:00' And TimeOUT <='" + date1.AddDays(0).ToString("yyyy/MM/dd") + " " + "14:00' Order by TimeOUT Asc";

                                }
                                else
                                {
                                    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + InMachine_IP + "'";
                                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " And TimeOUT >='" + date1.AddDays(0).ToString("yyyy/MM/dd") + " " + "13:00' And TimeOUT <='" + date1.AddDays(1).ToString("yyyy/MM/dd") + " " + "03:00' Order by TimeOUT Asc";

                                }


                                DS_Time = objdata.RptEmployeeMultipleDetails(SSQL);
                                //'Out Time Update
                                if (DS_Time.Rows.Count != 0)
                                {
                                    AutoDTable.Rows[iRow2][8] = String.Format("{0:hh:mm tt}", DS_Time.Rows[0][0]);
                                }

                            }

                        }
                        else
                        {
                            SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + InMachine_IP + "'";
                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And TimeOUT >='" + date1.AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' And TimeOUT <='" + date1.AddDays(1).ToString("yyyy/MM/dd") + " " + "10:00' Order by TimeOUT Asc";

                        }

                    }


                    else
                    {
                        SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + InMachine_IP + "'";
                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And TimeOUT >='" + date1.AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' And TimeOUT <='" + date1.AddDays(1).ToString("yyyy/MM/dd") + " " + "10:00' Order by TimeOUT Asc";

                    }
                    mLocalDS_OUTTAB = objdata.RptEmployeeMultipleDetails(SSQL);

                    string Emp_Total_Work_Time_1 = "00:00";
                    if (mLocalDS_INTAB.Rows.Count > 1)
                    {
                        for (int tin = 0; tin < mLocalDS_INTAB.Rows.Count; tin++)
                        {
                            Time_IN_Str = mLocalDS_INTAB.Rows[tin][0].ToString();
                            if (mLocalDS_OUTTAB.Rows.Count > tin)
                            {
                                Time_Out_Str = mLocalDS_OUTTAB.Rows[tin][0].ToString();
                            }
                            else if (mLocalDS_OUTTAB.Rows.Count > mLocalDS_INTAB.Rows.Count)
                            {
                                Time_Out_Str = mLocalDS_OUTTAB.Rows[mLocalDS_OUTTAB.Rows.Count - 1][0].ToString();
                            }

                            else
                            {
                                Time_Out_Str = "";
                            }
                            TimeSpan ts4;
                            ts4 = Convert.ToDateTime(String.Format("{0:hh:mm tt}", Emp_Total_Work_Time_1)).TimeOfDay;

                            if (mLocalDS.Rows.Count <= 0)
                            {
                                Time_IN_Str = "";
                            }
                            else
                            {
                                Time_IN_Str = mLocalDS_INTAB.Rows[tin][0].ToString();
                            }
                            if (Time_IN_Str == "" || Time_Out_Str == "")
                            {
                                time_Check_dbl = time_Check_dbl;
                            }
                            else
                            {
                                DateTime date3 = Convert.ToDateTime(Time_IN_Str);
                                DateTime date4 = Convert.ToDateTime(Time_Out_Str);
                                TimeSpan ts1;
                                ts1 = date4.Subtract(date3);
                                Total_Time_get = ts1.Hours.ToString();
                                Emp_Total_Work_Time_1 = ts4.Hours + ":" + ts4.Minutes;

                                string[] Time_Minus_Value_Check = Emp_Total_Work_Time_1.Split(':');

                                if (Left_Val(Time_Minus_Value_Check[0], 1) == "-" | Left_Val(Time_Minus_Value_Check[1], 1) == "-")
                                {
                                    Emp_Total_Work_Time_1 = "00:00";
                                }
                                if (Left_Val(Emp_Total_Work_Time_1, 1) == "0:" | Emp_Total_Work_Time_1 == "0:-1" | Emp_Total_Work_Time_1 == "0:-3")
                                {
                                    Emp_Total_Work_Time_1 = "00:00";
                                }
                                if (Left_Val(Total_Time_get, 1) == "-")
                                {
                                    date4 = System.Convert.ToDateTime(Time_Out_Str).AddDays(1);
                                    ts1 = date4.Subtract(date3);
                                    ts1 = date4.Subtract(date3);
                                    ts4 = ts4.Add(ts1);
                                    Total_Time_get = ts1.Hours.ToString();
                                    time_Check_dbl = Convert.ToInt16(Total_Time_get);
                                    Emp_Total_Work_Time_1 = ts4.Hours + ":" + ts4.Minutes;
                                    Time_Minus_Value_Check = Emp_Total_Work_Time_1.Split(':');


                                    if (Left_Val(Time_Minus_Value_Check[0], 1) == "-" | Left_Val(Time_Minus_Value_Check[1], 1) == "-")
                                    {

                                        Emp_Total_Work_Time_1 = "00:00";
                                    }
                                    if (Left_Val(Emp_Total_Work_Time_1, 1) == "0:" | Emp_Total_Work_Time_1 == "0:-1" | Emp_Total_Work_Time_1 == "0:-3")
                                    {

                                        Emp_Total_Work_Time_1 = "00:00";
                                    }

                                }

                                else
                                {


                                    ts4 = ts4.Add(ts1);
                                    Emp_Total_Work_Time_1 = ts4.Hours + ":" + ts4.Minutes;
                                    Time_Minus_Value_Check = Emp_Total_Work_Time_1.Split(':');
                                    if (Left_Val(Time_Minus_Value_Check[0], 1) == "-" | Left_Val(Time_Minus_Value_Check[1], 1) == "-")
                                    {
                                        Emp_Total_Work_Time_1 = "00:00";
                                    }
                                    if (Left_Val(Emp_Total_Work_Time_1, 1) == "0:" | Emp_Total_Work_Time_1 == "0:-1" | Emp_Total_Work_Time_1 == "0:-3")
                                    {
                                        Emp_Total_Work_Time_1 = "00:00";
                                        time_Check_dbl = Convert.ToInt16(Total_Time_get);
                                    }
                                }
                            }

                            Time_Split_Str = Emp_Total_Work_Time_1.Split(':');

                            if (ColumnName == "NH-")
                            {
                                string[] NHandTime = AutoDTable.Rows[iRow2][7].ToString().Split('-');
                                Time_IN_Get = NHandTime[1];
                            }
                            else
                            {
                                Time_IN_Get = AutoDTable.Rows[iRow2][7].ToString();
                            }
                            Time_Out_Update = "";
                            Totol_Hours_Check = Convert.ToDouble(Time_Split_Str[0] + "." + Time_Split_Str[1]);
                            if (Totol_Hours_Check_1 < Totol_Hours_Check)
                            {
                                string GetRndpm = GetRandom(Convert.ToInt32(Random_No_Fixed), 15);
                                Random_No_Get = Convert.ToInt64(GetRndpm);
                                DateTime NewDT = Convert.ToDateTime(Time_IN_Get);

                                SSQL = "Select ISNULL(cast(OTHrs as decimal(18,2)),0) OTHrs from OTHours_IF";
                                SSQL = SSQL + " where Ccode='" + SessionCcode + "' and LCode='" + SessionLcode + "' and Convert(Date,TranDate,103)=Convert(Date,'" + Date + "',103) and TokenNo='" + MachineID + "'";
                                DataTable OT = objdata.RptEmployeeMultipleDetails(SSQL);
                                if (OT.Rows.Count > 0)
                                {
                                    string[] OTHr = OT.Rows[0]["OTHrs"].ToString().Split('.');
                                    int OTHrs1 = Convert.ToInt32(OTHr[0]);
                                    int OTHrs2 = Convert.ToInt32(OTHr[1]);
                                    int addHr = (8) + OTHrs1;

                                    NewDT = NewDT.AddHours(addHr);//'It adds 8 hours from the Time IN Datetime.
                                    NewDT = NewDT.AddMinutes(OTHrs2); //'It adds Random Minutes from the Time IN datetime.
                                                                      //  'Time_Out_Update = Format((Convert.ToDateTime(NewDT.ToString())), "dd/MM/yyyy HH:mm:ss")
                                    Time_Out_Update = String.Format("{0:hh:mm tt}", NewDT);
                                    DateTime OTd1 = Convert.ToDateTime(Time_IN_Get);
                                    DateTime OTd2 = Convert.ToDateTime(Time_Out_Update);
                                    TimeSpan ts = new TimeSpan();
                                    ts = OTd2.Subtract(OTd1);
                                    Emp_Total_Work_Time_1 = ts.Hours + ":" + Random_No_Get;

                                    Time_Minus_Value_Check = Emp_Total_Work_Time_1.Split(':');


                                    if (Left_Val(Time_Minus_Value_Check[0], 1) == "-" | Left_Val(Time_Minus_Value_Check[1], 1) == "-")
                                    {

                                        Emp_Total_Work_Time_1 = "00:00";
                                    }
                                    if (Left_Val(Emp_Total_Work_Time_1, 1) == "0:" | Emp_Total_Work_Time_1 == "0:-1" | Emp_Total_Work_Time_1 == "0:-3")
                                    {

                                        Emp_Total_Work_Time_1 = "00:00";
                                    }
                                }
                                else
                                {
                                    NewDT = NewDT.AddHours(8);//'It adds 8 hours from the Time IN Datetime.
                                    NewDT = NewDT.AddMinutes(Random_No_Get); //'It adds Random Minutes from the Time IN datetime.
                                                                             //  'Time_Out_Update = Format((Convert.ToDateTime(NewDT.ToString())), "dd/MM/yyyy HH:mm:ss")
                                    Time_Out_Update = String.Format("{0:hh:mm tt}", NewDT);
                                    Emp_Total_Work_Time_1 = "08" + ":" + Random_No_Get;
                                }

                                if (ColumnName == "NH-")
                                {
                                    AutoDTable.Rows[iRow2][8] = "NH-" + Time_Out_Update;
                                }
                                else
                                {
                                    AutoDTable.Rows[iRow2][8] = Time_Out_Update;
                                }

                            }


                            if (ColumnName == "NH-")
                            {
                                AutoDTable.Rows[iRow2][13] = " " + Emp_Total_Work_Time_1;

                            }
                            else
                            {
                                AutoDTable.Rows[iRow2][13] = Emp_Total_Work_Time_1;
                            }




                        }

                    }
                    else
                    {
                        TimeSpan ts4;
                        ts4 = Convert.ToDateTime(String.Format("{0:h:mm}", Emp_Total_Work_Time_1)).TimeOfDay;
                        if (mLocalDS_INTAB.Rows.Count <= 0)
                        {
                            Time_IN_Str = "";
                        }
                        else
                        {
                            Time_IN_Str = mLocalDS_INTAB.Rows[0][0].ToString();
                        }

                        for (int tout = 0; tout < mLocalDS_OUTTAB.Rows.Count; tout++)
                        {
                            if (mLocalDS_OUTTAB.Rows.Count <= 0)
                            {
                                Time_Out_Str = "";
                            }
                            else
                            {
                                Time_Out_Str = mLocalDS_OUTTAB.Rows[0][0].ToString();
                            }

                        }
                        //'Emp_Total_Work_Time
                        if (Time_IN_Str == "" || Time_Out_Str == "")
                        {
                            time_Check_dbl = 0;
                        }
                        else
                        {
                            DateTime date3 = System.Convert.ToDateTime(Time_IN_Str);
                            DateTime date4 = System.Convert.ToDateTime(Time_Out_Str);
                            TimeSpan ts1;

                            ts1 = date4.Subtract(date3);
                            ts1 = date4.Subtract(date3);
                            Total_Time_get = ts1.Hours.ToString(); //'& ":" & Trim(ts.Minutes)


                            if (Left_Val(Total_Time_get, 1) == "-")
                            {
                                date4 = System.Convert.ToDateTime(Time_Out_Str).AddDays(1);
                                ts1 = date4.Subtract(date3);
                                ts1 = date4.Subtract(date3);
                                ts4 = ts4.Add(ts1);
                                Total_Time_get = ts1.Hours.ToString();
                                Emp_Total_Work_Time_1 = ts4.Hours + ":" + ts4.Minutes;
                                Time_Minus_Value_Check = Emp_Total_Work_Time_1.Split(':');
                                if (Left_Val(Time_Minus_Value_Check[0], 1) == "-" | Left_Val(Time_Minus_Value_Check[1], 1) == "-")
                                {

                                    Emp_Total_Work_Time_1 = "00:00";
                                }
                                if (Left_Val(Emp_Total_Work_Time_1, 1) == "0:" | Emp_Total_Work_Time_1 == "0:-1" | Emp_Total_Work_Time_1 == "0:-3")
                                {

                                    Emp_Total_Work_Time_1 = "00:00";
                                }
                            }
                            else
                            {
                                ts4 = ts4.Add(ts1);
                                Emp_Total_Work_Time_1 = ts4.Hours + ":" + ts4.Minutes;
                                Time_Minus_Value_Check = Emp_Total_Work_Time_1.Split(':');
                                if (Left_Val(Time_Minus_Value_Check[0], 1) == "-" | Left_Val(Time_Minus_Value_Check[1], 1) == "-")
                                {
                                    Emp_Total_Work_Time_1 = "00:00";
                                }
                                if (Left_Val(Emp_Total_Work_Time_1, 1) == "0:" | Emp_Total_Work_Time_1 == "0:-1" | Emp_Total_Work_Time_1 == "0:-3")
                                {
                                    Emp_Total_Work_Time_1 = "00:00";
                                    time_Check_dbl = Convert.ToInt16(Total_Time_get);
                                }

                            }
                            Time_Split_Str = Emp_Total_Work_Time_1.Split(':');
                            if (ColumnName == "NH-")
                            {
                                string[] NHandTime = AutoDTable.Rows[iRow2][7].ToString().Split('-');
                                Time_IN_Get = NHandTime[1];
                            }
                            else
                            {
                                Time_IN_Get = AutoDTable.Rows[iRow2][7].ToString();
                            }
                            Time_Out_Update = "";
                            Totol_Hours_Check = Convert.ToDouble(Time_Split_Str[0] + "." + Time_Split_Str[1]);
                            if (Totol_Hours_Check_1 < Totol_Hours_Check)
                            {
                                //'Update Time Out And Total
                                string GetRndpm = GetRandom(Convert.ToInt32(Random_No_Fixed), 15);
                                Random_No_Get = Convert.ToInt64(GetRndpm);
                                //Random_No_Get = GetRandom(Random_No_Fixed, 15);
                                if (ColumnName == "NH-")
                                {
                                    string[] NHandTime = AutoDTable.Rows[iRow2][7].ToString().Split('-');
                                    Time_IN_Get = NHandTime[1];
                                }
                                else
                                {
                                    Time_IN_Get = AutoDTable.Rows[iRow2][7].ToString();
                                }
                                if (ColumnName != "WH")
                                {
                                    if (ColumnName != "NH")
                                    {
                                        DateTime NewDT = Convert.ToDateTime(Time_IN_Get);

                                        NewDT = NewDT.AddHours(8); //'It adds 8 hours from the Time IN Datetime.
                                        NewDT = NewDT.AddMinutes(Random_No_Get);//'It adds Random Minutes from the Time IN datetime.
                                        //  'Time_Out_Update = Format((Convert.ToDateTime(NewDT.ToString())), "dd/MM/yyyy HH:mm:ss")
                                        Time_Out_Update = String.Format("{0:hh:mm tt}", NewDT);
                                        Emp_Total_Work_Time_1 = "08" + ":" + Random_No_Get;

                                    }
                                }
                                if (ColumnName == "NH-")
                                {
                                    AutoDTable.Rows[iRow2][8] = "NH-" + Time_Out_Update;

                                }
                                else
                                {
                                    AutoDTable.Rows[iRow2][8] = Time_Out_Update;
                                }



                            }
                            if (ColumnName == "NH-")
                            {
                                AutoDTable.Rows[iRow2][12] = "NH-" + Emp_Total_Work_Time_1;
                            }
                            else
                            {
                                AutoDTable.Rows[iRow2][12] = Emp_Total_Work_Time_1;
                            }



                        }

                    }
                    if (ColumnName == "NH-")
                    {
                        AutoDTable.Rows[iRow2][13] = "NH-" + Emp_Total_Work_Time_1;
                    }
                    else
                    {
                        AutoDTable.Rows[iRow2][13] = Emp_Total_Work_Time_1;
                    }

                }



                //' CODE FOR ADOLESCENT SHIFT1
                DataTable DS_WH1 = new DataTable();
                Adolescent_Shift = "";
                string[] Adole_Time;
                int Adole_NoTime;


                SSQL = "Select * from " + TableName + " where MachineID='" + AutoDTable.Rows[iRow2][9].ToString() + "' And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                DS_WH1 = objdata.RptEmployeeMultipleDetails(SSQL);
                DateTime birthday = new DateTime();
                DateTime today = DateTime.Now;
                string DOB = DS_WH1.Rows[0]["BirthDate"].ToString();

                birthday = Convert.ToDateTime(DOB);
                // 'Dim Years = today.Year - birthday.Year 

                //date1 = Convert.ToDateTime(FromDate);
                // string dd =string.Format("{dd/MM/yyyy}",TxtTo.Text);
                //date2 = Convert.ToDateTime(ToDate);
                //int dayCount = (int)((date2 - date1).TotalDays);

                //int Age_Years =DateDiff(DateInterval.Year, birthday, ) - 1;

                int Age_Years = (today.Year - birthday.Year) - 1;
                //int Age_Months = DateDiff(DateInterval.Month, birthday, today) % 12;
                int Age_Months = 0;
                if (birthday.Month > today.Month)
                {
                    Age_Months = (birthday.Month - today.Month) % 12;
                }
                else
                {
                    Age_Months = (today.Month - birthday.Month) % 12;
                }
                string Years_Check = Age_Years + "." + Age_Months.ToString();
                double Years = Convert.ToDouble(Years_Check);
                if (Years <= 18.0)
                {
                    Adolescent_Shift = "SHIFT1";
                    AutoDTable.Rows[iRow2][3] = "SHIFT1";
                }
                if (ColumnName != "WH")
                {
                    if (Adolescent_Shift == "SHIFT1")
                    {
                        if (AutoDTable.Rows[iRow2][8].ToString() == "")
                        {
                            SSQL = "Select * from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ShiftDesc = 'SHIFT1'";
                            Shift_DS = objdata.RptEmployeeMultipleDetails(SSQL);
                            Shift_Check_blb = false;

                            for (int k = 0; k < Shift_DS.Rows.Count; k++)
                            {
                                string a = Shift_DS.Rows[k]["StartIN_Days"].ToString();
                                int b = Convert.ToInt16(a.ToString());
                                Shift_Start_Time = date1.AddDays(b).ToString("yyyy/MM/dd") + " " + Shift_DS.Rows[k]["StartIN"].ToString();
                                string a1 = Shift_DS.Rows[k]["EndIN_Days"].ToString();
                                int b1 = Convert.ToInt16(a1.ToString());
                                Shift_End_Time = date1.AddDays(b1).ToString("yyyy/MM/dd") + " " + Shift_DS.Rows[k]["EndIN"].ToString();

                                ShiftdateStartIN = System.Convert.ToDateTime(Shift_Start_Time);
                                ShiftdateEndIN = System.Convert.ToDateTime(Shift_End_Time);
                                if (ColumnName == "NH-")
                                {
                                    string[] NHandTime = AutoDTable.Rows[iRow2][7].ToString().Split('-');
                                    Time_IN_Get = NHandTime[1];
                                }
                                else
                                {
                                    Time_IN_Get = AutoDTable.Rows[iRow2][7].ToString();
                                }
                                EmpdateIN = System.Convert.ToDateTime(Time_IN_Get);

                                if (EmpdateIN >= ShiftdateStartIN && EmpdateIN <= ShiftdateEndIN)
                                {
                                    if (ColumnName == "NH-")
                                    {
                                        AutoDTable.Rows[iRow2][7] = "NH-" + string.Format("{0:hh:mm tt}", Time_IN_Get);
                                    }
                                    else
                                    {
                                        AutoDTable.Rows[iRow2][7] = string.Format("{0:hh:mm tt}", Time_IN_Get);
                                    }

                                }
                                else
                                {
                                    string GetRndpm = GetRandom(Convert.ToInt32(Random_No_Fixed), 15);
                                    Random_No_Get = Convert.ToInt64(GetRndpm);
                                    //Random_No_Get = GetRandom(Random_No_Fixed, 15);
                                    Time_IN_Get = "08" + ":" + Random_No_Get;

                                    if (ColumnName == "NH-")
                                    {
                                        AutoDTable.Rows[iRow2][7] = "NH-" + string.Format("{0:hh:mm tt}", Time_IN_Get);
                                    }
                                    else
                                    {
                                        AutoDTable.Rows[iRow2][7] = string.Format("{0:hh:mm tt}", Time_IN_Get);
                                    }



                                }
                            }

                        }
                        else
                        {
                            if (ColumnName == "NH-")
                            {

                                string[] stringSeparators = new string[] { "NH-" };
                                string[] Totaltime = AutoDTable.Rows[iRow2][13].ToString().Split(stringSeparators, StringSplitOptions.None);
                                //string[] Totaltime = AutoDTable.Rows[iRow2][13].ToString().Split(new String() {"NH-"}, StringSplitOptions.RemoveEmptyEntries);
                                //.Split("NH-");.Split(New String() {"NH-"}, StringSplitOptions.RemoveEmptyEntries)
                                Adole_Time = Totaltime[0].Split(':');
                            }
                            else
                            {
                                Adole_Time = AutoDTable.Rows[iRow2][13].ToString().Split(':');
                                if (Adole_Time[0] == "")
                                {
                                    Adole_Time[0] = "0";
                                    //Adole_Time[1] = "0";
                                }
                            }
                            Adole_NoTime = Convert.ToInt16(Adole_Time[0]);
                            if (Adole_NoTime >= 8)
                            {
                                SSQL = "Select * from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ShiftDesc = 'SHIFT1'";
                                Shift_DS = objdata.RptEmployeeMultipleDetails(SSQL);

                                Shift_Check_blb = false;
                                for (int k = 0; k < Shift_DS.Rows.Count; k++)
                                {
                                    string a = Shift_DS.Rows[k]["StartIN_Days"].ToString();
                                    int b = Convert.ToInt16(a.ToString());
                                    Shift_Start_Time = date1.AddDays(b).ToString("yyyy/MM/dd") + " " + Shift_DS.Rows[k]["StartIN"].ToString();
                                    string a1 = Shift_DS.Rows[k]["EndIN_Days"].ToString();
                                    int b1 = Convert.ToInt16(a1.ToString());
                                    Shift_End_Time = date1.AddDays(b1).ToString("yyyy/MM/dd") + " " + Shift_DS.Rows[k]["EndIN"].ToString();

                                    ShiftdateStartIN = System.Convert.ToDateTime(Shift_Start_Time);
                                    ShiftdateEndIN = System.Convert.ToDateTime(Shift_End_Time);
                                    if (ColumnName == "NH-")
                                    {
                                        string[] NHandTime = AutoDTable.Rows[iRow2][7].ToString().Split('-');
                                        Time_IN_Get = NHandTime[1];
                                    }
                                    else
                                    {
                                        Time_IN_Get = AutoDTable.Rows[iRow2][7].ToString();
                                    }

                                    EmpdateIN = System.Convert.ToDateTime(Time_IN_Get);


                                    if (EmpdateIN >= ShiftdateStartIN && EmpdateIN <= ShiftdateEndIN)
                                    {
                                        if (ColumnName == "NH-")
                                        {
                                            AutoDTable.Rows[iRow2][7] = "NH-" + string.Format("{0:hh:mm tt}", Time_IN_Get);
                                        }
                                        else
                                        {
                                            AutoDTable.Rows[iRow2][7] = string.Format("{0:hh:mm tt}", Time_IN_Get);
                                        }

                                    }
                                    else
                                    {
                                        string GetRndpm = GetRandom(Convert.ToInt32(Random_No_Fixed), 15);
                                        Random_No_Get = Convert.ToInt64(GetRndpm);
                                        //Random_No_Get = GetRandom(Random_No_Fixed, 15);
                                        Time_IN_Get = "08" + ":" + Random_No_Get;

                                        if (ColumnName == "NH-")
                                        {
                                            AutoDTable.Rows[iRow2][7] = "NH-" + string.Format("{0:hh:mm tt}", Time_IN_Get);
                                        }
                                        else
                                        {
                                            AutoDTable.Rows[iRow2][7] = string.Format("{0:hh:mm tt}", Time_IN_Get);
                                        }
                                    }



                                }
                                if (ColumnName == "NH-")
                                {
                                    string[] NHandTime = AutoDTable.Rows[iRow2][7].ToString().Split('-');
                                    Time_IN_Get = NHandTime[1];
                                }
                                else
                                {
                                    Time_IN_Get = AutoDTable.Rows[iRow2][7].ToString();
                                }
                                DateTime NewDT = Convert.ToDateTime(Time_IN_Get);
                                string Emp_Total_Work_Time_11;


                                NewDT = NewDT.AddHours(8); //'It adds 8 hours from the Time IN Datetime.
                                NewDT = NewDT.AddMinutes(Random_No_Get); //'It adds Random Minutes from the Time IN datetime.

                                Time_Out_Update = String.Format("{0:hh:mm tt}", NewDT);
                                Emp_Total_Work_Time_11 = "08" + ":" + Random_No_Get;
                                if (ColumnName == "NH-")
                                {
                                    AutoDTable.Rows[iRow2][8] = "NH-" + Time_Out_Update;
                                }
                                else
                                {
                                    AutoDTable.Rows[iRow2][8] = Time_Out_Update;
                                }
                                if (ColumnName == "NH-")
                                {
                                    AutoDTable.Rows[iRow2][13] = "NH-" + Emp_Total_Work_Time_11;
                                }
                                else
                                {
                                    AutoDTable.Rows[iRow2][13] = Emp_Total_Work_Time_11;
                                }


                            }
                            else
                            {


                                SSQL = "Select * from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ShiftDesc = 'SHIFT1'";
                                Shift_DS = objdata.RptEmployeeMultipleDetails(SSQL);

                                Shift_Check_blb = false;
                                for (int k = 0; k < Shift_DS.Rows.Count; k++)
                                {
                                    string a = Shift_DS.Rows[k]["StartIN_Days"].ToString();
                                    int b = Convert.ToInt16(a.ToString());
                                    Shift_Start_Time = date1.AddDays(b).ToString("yyyy/MM/dd") + " " + Shift_DS.Rows[k]["StartIN"].ToString();
                                    string a1 = Shift_DS.Rows[k]["EndIN_Days"].ToString();
                                    int b1 = Convert.ToInt16(a1.ToString());
                                    Shift_End_Time = date1.AddDays(b1).ToString("yyyy/MM/dd") + " " + Shift_DS.Rows[k]["EndIN"].ToString();

                                    ShiftdateStartIN = System.Convert.ToDateTime(Shift_Start_Time);
                                    ShiftdateEndIN = System.Convert.ToDateTime(Shift_End_Time);

                                    if (ColumnName == "NH-")
                                    {
                                        string[] NHandTime = AutoDTable.Rows[iRow2][7].ToString().Split('-');
                                        Time_IN_Get = NHandTime[1];
                                    }
                                    else
                                    {
                                        Time_IN_Get = AutoDTable.Rows[iRow2][7].ToString();
                                    }
                                    EmpdateIN = System.Convert.ToDateTime(Time_IN_Get);

                                    if (EmpdateIN >= ShiftdateStartIN && EmpdateIN <= ShiftdateEndIN)
                                    {
                                        if (ColumnName == "NH-")
                                        {
                                            AutoDTable.Rows[iRow2][7] = "NH-" + string.Format("{0:hh:mm tt}", Time_IN_Get);
                                        }
                                        else
                                        {
                                            AutoDTable.Rows[iRow2][7] = string.Format("{0:hh:mm tt}", Time_IN_Get);
                                        }

                                    }

                                    else
                                    {

                                        string GetRndpm = GetRandom(Convert.ToInt32(Random_No_Fixed), 15);
                                        Random_No_Get = Convert.ToInt64(GetRndpm);
                                        //Random_No_Get = GetRandom(Random_No_Fixed, 15);
                                        Time_IN_Get = "08" + ":" + Random_No_Get;

                                        if (ColumnName == "NH-")
                                        {
                                            AutoDTable.Rows[iRow2][7] = "NH-" + string.Format("{0:hh:mm tt}", Time_IN_Get);
                                        }
                                        else
                                        {
                                            AutoDTable.Rows[iRow2][7] = string.Format("{0:hh:mm tt}", Time_IN_Get);
                                        }
                                    }



                                }
                                if (ColumnName == "NH-")
                                {
                                    string[] NHandTime = AutoDTable.Rows[iRow2][7].ToString().Split('-');
                                    Time_IN_Get = NHandTime[1];
                                }
                                else
                                {
                                    Time_IN_Get = AutoDTable.Rows[iRow2][7].ToString();
                                }

                                Adole_NoTime = Convert.ToInt16(Adole_Time[0]);
                                int Adole_NoTime1 = 0;
                                if (Adole_Time.Length > 1)
                                {
                                    Adole_NoTime1 = Convert.ToInt16(Adole_Time[1]);
                                }
                                else
                                {
                                    Adole_NoTime1 = 0;
                                }


                                DateTime NewDT = Convert.ToDateTime(Time_IN_Get);

                                string Emp_Total_Work_Time_11;


                                NewDT = NewDT.AddHours(Adole_NoTime); //' 0 It adds 4 hours from the Time IN Datetime.
                                NewDT = NewDT.AddMinutes(Adole_NoTime1); //56 It adds Random Minutes from the Time IN datetime.

                                Time_Out_Update = String.Format("{0:hh:mm tt}", NewDT);

                                DateTime MDate1 = Convert.ToDateTime(Time_IN_Get.ToString());
                                DateTime MDate2 = Convert.ToDateTime(Time_Out_Update.ToString());

                                TimeSpan ts1;

                                ts1 = MDate2.Subtract(MDate1);

                                Emp_Total_Work_Time_11 = ts1.Hours.ToString() + ":" + ts1.Minutes.ToString();

                                if (ColumnName == "NH-")
                                {
                                    AutoDTable.Rows[iRow2][8] = "NH-" + Time_Out_Update;
                                }
                                else
                                {
                                    AutoDTable.Rows[iRow2][8] = Time_Out_Update;
                                }
                                if (ColumnName == "NH-")
                                {
                                    AutoDTable.Rows[iRow2][13] = "NH-" + Emp_Total_Work_Time_11;
                                }
                                else
                                {
                                    AutoDTable.Rows[iRow2][13] = Emp_Total_Work_Time_11;
                                }
                                //'end of 4 hours
                            }



                        }

                    }
                }

                //'ADOLSCENT SHIFT 1 END


                ColumnName = "";
            }


        }

        DataTable mEmployeeDS = new DataTable();

        for (int iRow2 = 0; iRow2 < AutoDTable.Rows.Count; iRow2++)
        {

            SSQL = "";
            SSQL = "select Distinct isnull(EM.MachineID,'') as [MachineID],isnull(EM.DeptName,'') as [DeptName]";
            SSQL = SSQL + ",isnull(EM.TypeName,'') as [TypeName],EM.EmpNo,isnull(EM.ExistingCode,'') as [ExistingCode]";
            SSQL = SSQL + ",isnull(EM.FirstName,'') + '.'+ isnull(EM.MiddleInitial,'') as [FirstName]";
            SSQL = SSQL + ",isnull(EM.CatName,'') as [CatName], isnull(EM.SubCatName,'') as [SubCatName]";
            SSQL = SSQL + ",DM.DeptCode from " + TableName + " EM inner Join Department_Mst DM on DM.DeptName=EM.DeptName Where EM.Compcode='" + SessionCcode + "'";
            SSQL = SSQL + " And EM.LocCode='" + SessionLcode + "'and EM.Eligible_PF='1' and EM.MachineID='" + AutoDTable.Rows[iRow2]["MachineID"].ToString() + "'  And (EM.IsActive='Yes' or CONVERT(DATETIME,EM.DOR,103)>= CONVERT(DATETIME,'" + Convert.ToDateTime(Date).ToString("dd/MM/yyyy") + "',103))";
            if (Division != "-Select-")
            {
                SSQL = SSQL + " And EM.Division = '" + Division + "'";
            }

            SSQL = SSQL + " order by DM.DeptCode Asc";

            mEmployeeDS = objdata.RptEmployeeMultipleDetails(SSQL);
            if (mEmployeeDS.Rows.Count > 0)
            {
                for (int iRow1 = 0; iRow1 < mEmployeeDS.Rows.Count; iRow1++)
                {

                    AutoDTable.Rows[iRow2][1] = mEmployeeDS.Rows[iRow1]["DeptName"];
                    AutoDTable.Rows[iRow2][2] = mEmployeeDS.Rows[iRow1]["TypeName"];
                    AutoDTable.Rows[iRow2][4] = mEmployeeDS.Rows[iRow1]["EmpNo"];
                    AutoDTable.Rows[iRow2][5] = mEmployeeDS.Rows[iRow1]["ExistingCode"];
                    AutoDTable.Rows[iRow2][6] = mEmployeeDS.Rows[iRow1]["FirstName"];
                    AutoDTable.Rows[iRow2][10] = mEmployeeDS.Rows[iRow1]["CatName"];
                    AutoDTable.Rows[iRow2][11] = mEmployeeDS.Rows[iRow1]["SubCatName"];


                }
            }
        }


        DataTable DtdIFReport = new DataTable();

        SSQL = "Select * from Company_Mst where CompCode='" + SessionCcode + "' ";
        dt = objdata.RptEmployeeMultipleDetails(SSQL);


        string name = dt.Rows[0]["CompName"].ToString();

        DataTable table_DT = new DataTable();
        table_DT.Columns.Add("CompanyName");
        table_DT.Columns.Add("LocationName");
        table_DT.Columns.Add("ShiftDate");

        table_DT.Columns.Add("SNo");
        table_DT.Columns.Add("Dept");
        table_DT.Columns.Add("Type");
        table_DT.Columns.Add("Shift");
        table_DT.Columns.Add("Category");
        table_DT.Columns.Add("SubCategory");
        table_DT.Columns.Add("EmpCode");
        table_DT.Columns.Add("ExCode");
        table_DT.Columns.Add("Name");
        table_DT.Columns.Add("TimeIN");
        table_DT.Columns.Add("TimeOUT");
        table_DT.Columns.Add("MachineID");
        table_DT.Columns.Add("PrepBy");
        table_DT.Columns.Add("PrepDate");
        table_DT.Columns.Add("TotalMIN");
        table_DT.Columns.Add("GrandTOT");

        int sno = 1;
        for (int iRow1 = 0; iRow1 < AutoDTable.Rows.Count; iRow1++)
        {
            dtRow = table_DT.NewRow();
            dtRow["CompanyName"] = name;
            dtRow["LocationName"] = SessionLcode;
            dtRow["ShiftDate"] = Date;
            dtRow["SNo"] = sno;
            dtRow["Dept"] = AutoDTable.Rows[iRow1][1].ToString();
            dtRow["Type"] = AutoDTable.Rows[iRow1][2].ToString();
            dtRow["Shift"] = AutoDTable.Rows[iRow1][3].ToString();
            dtRow["Category"] = AutoDTable.Rows[iRow1][10].ToString();
            dtRow["SubCategory"] = AutoDTable.Rows[iRow1][11].ToString();
            dtRow["EmpCode"] = AutoDTable.Rows[iRow1][4].ToString();
            dtRow["ExCode"] = AutoDTable.Rows[iRow1][5].ToString();
            dtRow["Name"] = AutoDTable.Rows[iRow1][6].ToString();

            if (AutoDTable.Rows[iRow1][7].ToString() != "")
            {
                ColumnName = AutoDTable.Rows[iRow1][7].ToString();
                if (ColumnName.ToString() == "WH")
                {
                    dtRow["TimeIN"] = "WH";
                }
                else
                {
                    string ColumnNew = ColumnName.Substring(0, 2);
                    if (ColumnNew == "NH")
                    {
                        string[] columnnew = ColumnName.Split('-');
                        dtRow["TimeIN"] = "NH/" + String.Format("{0:hh:mm tt}", (columnnew[1]));
                    }
                    else
                    {
                        dtRow["TimeIN"] = String.Format("{0:hh:mm tt}", AutoDTable.Rows[iRow1][7].ToString());
                    }

                }


            }

            else
            {
                dtRow["TimeIN"] = String.Format("{0:hh:mm tt}", AutoDTable.Rows[iRow1][7].ToString());
            }



            if (AutoDTable.Rows[iRow1][8].ToString() != "")
            {
                ColumnName = AutoDTable.Rows[iRow1][8].ToString();
                if (ColumnName.ToString() == "WH")
                {
                    dtRow["TimeIN"] = "WH";
                }
                else
                {
                    string ColumnNew = ColumnName.Substring(0, 2);
                    // string[] ColumnNew = ColumnName.Split('-');
                    if (ColumnNew == "NH")
                    {
                        string[] columnnew = ColumnName.Split('-');
                        dtRow["TimeOUT"] = "NH/" + String.Format("{0:hh:mm tt}", (columnnew[1]));
                        //dtRow["TimeOUT"] = "NH/" + String.Format("{0:hh:mm tt}", (ColumnNew[1]));
                    }
                    else
                    {
                        dtRow["TimeOUT"] = String.Format("{0:hh:mm tt}", AutoDTable.Rows[iRow1][8].ToString());
                    }

                }


            }

            else
            {
                dtRow["TimeOUT"] = String.Format("{0:hh:mm tt}", AutoDTable.Rows[iRow1][8].ToString());
            }


            dtRow["MachineID"] = AutoDTable.Rows[iRow1][9].ToString();

            dtRow["PrepBy"] = "User";
            dtRow["PrepDate"] = Date;

            if (AutoDTable.Rows[iRow1][12].ToString() != "")
            {
                ColumnName = AutoDTable.Rows[iRow1][12].ToString();
                if (ColumnName.ToString() == "WH")
                {
                    dtRow["TotalMIN"] = "WH";
                }
                else
                {
                    string ColumnNew = ColumnName.Substring(0, 2);
                    if (ColumnNew == "NH")
                    {
                        string[] columnnew = ColumnName.Split('-');
                        dtRow["TotalMIN"] = "NH/" + String.Format("{0:hh:mm tt}", (columnnew[1]));
                        //dtRow["TotalMIN"] = "NH/" + String.Format("{0:hh:mm tt}", (ColumnNew[1]));
                    }
                    else
                    {
                        dtRow["TotalMIN"] = String.Format("{0:hh:mm tt}", AutoDTable.Rows[iRow1][12].ToString());
                    }
                }
            }

            if (AutoDTable.Rows[iRow1][8].ToString() == "" || AutoDTable.Rows[iRow1][13].ToString() == "00:00")
            {
                dtRow["GrandTOT"] = "00:00";
            }

            else
            {
                if (AutoDTable.Rows[iRow1][13].ToString() != "")
                {
                    ColumnName = AutoDTable.Rows[iRow1][13].ToString();
                    if (ColumnName.ToString() == "WH")
                    {
                        dtRow["GrandTOT"] = "WH";
                    }
                    else
                    {
                        string ColumnNew = ColumnName.Substring(0, 2);
                        if (ColumnNew == "NH")
                        {
                            string[] columnnew = ColumnName.Split('-');

                            dtRow["GrandTOT"] = "NH/" + (columnnew[1]);
                        }
                        else
                        {
                            dtRow["GrandTOT"] = AutoDTable.Rows[iRow1][13].ToString();
                        }
                    }
                }
            }
            Date_Value_Str = string.Format(Date, "yyyy/MM/dd");
            SSQL = "select * from IFReport_DayAttendance where AttendanceDate = '" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + "'";
            SSQL = SSQL + " And Compcode='" + SessionCcode + "'";
            SSQL = SSQL + " And LocCode='" + SessionLcode + "'";
            SSQL = SSQL + " And MachineID='" + dtRow["MachineID"] + "'";


            DtdIFReport = objdata.RptEmployeeMultipleDetails(SSQL);


            if (DtdIFReport.Rows.Count == 0)
            {

                SSQL = "insert into IFReport_DayAttendance(CompCode,LocCode,MachineID,ExistingCode,FirstName,DeptName,Shift,TimeIn,";
                SSQL = SSQL + "TimeOut,Category,SubCategory,TotalMIN,GrandTOT,AttendanceDate,PrepBy,TypeName)values('" + SessionCcode + "',";
                SSQL = SSQL + "'" + SessionLcode + "','" + dtRow["MachineID"] + "','" + dtRow["ExCode"] + "','" + dtRow["Name"] + "',";
                SSQL = SSQL + "'" + dtRow["Dept"] + "','" + dtRow["Shift"] + "','" + dtRow["TimeIN"] + "','" + dtRow["TimeOUT"] + "',";
                SSQL = SSQL + "'" + dtRow["Category"] + "','" + dtRow["SubCategory"] + "','" + dtRow["TotalMIN"] + "',";
                SSQL = SSQL + "'" + dtRow["GrandTOT"] + "','" + Convert.ToDateTime(dtRow["ShiftDate"]).ToString("yyyy/MM/dd") + "','User','" + dtRow["Type"] + "')";

                objdata.RptEmployeeMultipleDetails(SSQL);


            }
            table_DT.Rows.Add(dtRow);

            sno = sno + 1;

        }
        Date_Value_Str = Convert.ToDateTime(Date).ToString("yyyy/MM/dd");
        SSQL = "select * from IFReport_DayAttendance where AttendanceDate = '" + Date_Value_Str + "'";
        SSQL = SSQL + " And Compcode='" + SessionCcode + "'";
        SSQL = SSQL + " And LocCode='" + SessionLcode + "'";


        if (ShiftType1 != "ALL")
        {
            SSQL = SSQL + " And Shift='" + dtRow["Shift"] + "'";
        }


        DtdIFReport = objdata.RptEmployeeMultipleDetails(SSQL);

        int ssno = 1;
        for (int iRow = 0; iRow < DtdIFReport.Rows.Count; iRow++)
        {

            DataCell.NewRow();
            DataCell.Rows.Add();

            DataCell.Rows[iRow]["CompanyName"] = DtdIFReport.Rows[iRow]["CompCode"].ToString();
            DataCell.Rows[iRow]["LocationName"] = DtdIFReport.Rows[iRow]["LocCode"].ToString();
            DataCell.Rows[iRow]["ShiftDate"] = DtdIFReport.Rows[iRow]["AttendanceDate"].ToString();
            DataCell.Rows[iRow]["SNo"] = ssno;
            DataCell.Rows[iRow]["Dept"] = DtdIFReport.Rows[iRow]["DeptName"].ToString();
            DataCell.Rows[iRow]["Type"] = DtdIFReport.Rows[iRow]["TypeName"].ToString();
            DataCell.Rows[iRow]["Shift"] = DtdIFReport.Rows[iRow]["Shift"].ToString();
            DataCell.Rows[iRow]["Category"] = DtdIFReport.Rows[iRow]["Category"].ToString();
            DataCell.Rows[iRow]["SubCategory"] = DtdIFReport.Rows[iRow]["SubCategory"].ToString();
            DataCell.Rows[iRow]["EmpCode"] = DtdIFReport.Rows[iRow]["MachineID"].ToString();
            DataCell.Rows[iRow]["ExCode"] = DtdIFReport.Rows[iRow]["ExistingCode"].ToString();
            DataCell.Rows[iRow]["Name"] = DtdIFReport.Rows[iRow]["FirstName"].ToString();
            DataCell.Rows[iRow]["TimeIN"] = DtdIFReport.Rows[iRow]["TimeIn"].ToString();
            DataCell.Rows[iRow]["TimeOUT"] = DtdIFReport.Rows[iRow]["TimeOut"].ToString();

            DataCell.Rows[iRow]["TotalMIN"] = DtdIFReport.Rows[iRow]["TotalMIN"].ToString();
            DataCell.Rows[iRow]["GrandTOT"] = DtdIFReport.Rows[iRow]["GrandTOT"].ToString();
            DataCell.Rows[iRow]["MachineID"] = DtdIFReport.Rows[iRow]["MachineID"].ToString();
            DataCell.Rows[iRow]["PrepBy"] = DtdIFReport.Rows[iRow]["PrepBy"].ToString();
            DataCell.Rows[iRow]["PrepDate"] = DtdIFReport.Rows[iRow]["AttendanceDate"].ToString();


            ssno = ssno + 1;
        }
        ds.Tables.Add(DataCell);
        //ReportDocument report = new ReportDocument();
        //report.Load(Server.MapPath("crystal/Attendance.rpt"));

        //report.Database.Tables[0].SetDataSource(ds.Tables[0]);
        //report.ExportToHttpResponse(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, Response, false, "");
        //CrystalReportViewer1.ReportSource = report;


    }

    public void Day_Wise_Attendance_Auto_Mail_Report()
    {
        try
        {

            string SSQL = "";

            DataTable DT_SH_A = new DataTable();


            SSQL = " Select CompCode,LocCode,ShiftDesc[Shift],StartIN[Shift_From],EndIN[Shift_To],";
            SSQL = SSQL + " Convert(varchar(20),DATEADD(day,StartOUT_Days,Convert(Date,'" + Date + "',105)),103) as Report_Date,";
            SSQL = SSQL + " Convert(varchar(20),DATEADD(day, EndOUT_Days,Convert(Date,'" + Date + "',105)),103) as Report_ToDate from Shift_Mst ";
            SSQL = SSQL + " Where LocCode='" + SessionLcode + "' ";
            if (ShiftType1 != "ALL")
            {
                SSQL = SSQL + " And ShiftDesc = '" + ShiftType1 + "'";
            }

            DT_SH_A = objdata.RptEmployeeMultipleDetails(SSQL);

            for (int kj = 0; kj < DT_SH_A.Rows.Count; kj++)
            {
                if (kj == 0)
                {
                    Report_Shift_Name = DT_SH_A.Rows[kj]["Shift"].ToString();
                }
                else
                {
                    Report_Shift_Name = Report_Shift_Name + ", " + DT_SH_A.Rows[kj]["Shift"].ToString();
                }
            }
            SessionCcode = DT_SH_A.Rows[0]["CompCode"].ToString();
            SessionLcode = DT_SH_A.Rows[0]["LocCode"].ToString();
            Report_Shift_From_Time = DT_SH_A.Rows[0]["Shift_From"].ToString();
            Report_Shift_To_Time = DT_SH_A.Rows[0]["Shift_To"].ToString();
            Report_Date_Str = DT_SH_A.Rows[0]["Report_Date"].ToString();
            Report_Date_Str1 = DT_SH_A.Rows[0]["Report_ToDate"].ToString();

            //Shift_Daily_Mail_Report_Sent_Function_Call(Report_Date_Str, Report_Date_Str1, Report_Shift_From_Time, Report_Shift_To_Time);


            if (SessionLcode.ToUpper() == "PRECOT - M".ToString().ToUpper())
            {
                if (Punching_Type == "Multiple Punching")
                {
                    Shift_Daily_Mail_Report_Sent_Function_Call_M_Unit(Report_Date_Str, Report_Date_Str1, Report_Shift_From_Time, Report_Shift_To_Time, Report_Shift_BRK_From_Time, Report_Shift_BRK_To_Time);
                }
                else
                {
                    Shift_Daily_Mail_Report_Sent_Function_Call_M_Unit_Single_Punching(Report_Date_Str, Report_Date_Str1, Report_Shift_From_Time, Report_Shift_To_Time);
                }



            }
            else
            {
                if (Punching_Type == "Multiple Punching")
                {
                    Shift_Daily_Mail_Report_Sent_Function_Call(Report_Date_Str, Report_Date_Str1, Report_Shift_From_Time, Report_Shift_To_Time, Report_Shift_BRK_From_Time, Report_Shift_BRK_To_Time);
                }
                else
                {
                    Shift_Daily_Mail_Report_Sent_Function_Call_Single_Punching(Report_Date_Str, Report_Date_Str1, Report_Shift_From_Time, Report_Shift_To_Time);
                }
            }

        }
        catch (Exception ex)
        {


        }
    }

    private void Shift_Daily_Mail_Report_Sent_Function_Call(string Report_Date, string Report_Date1, string Search_From_Time, string Search_To_Time)
    {
        try
        {
            DataGrid GvExcel = new DataGrid();
            DataTable DT = new DataTable();

            SSQL = "Select B.Division as Unit,B.DeptName,B.Grade as WorkLoad,B.Wages as Category,B.EmpNo,B.oldEmpno as OLD_EmpNo,B.FirstName as EmpName,";
            SSQL = SSQL + " FORMAT(Min(A.TimeIN), 'hh:mm tt', 'en-US') as Intime from LogTime_IN A";
            SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.MachineID=B.MachineID";
            SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And B.CompCode='" + SessionCcode + "' ";
            SSQL = SSQL + " And B.LocCode='" + SessionLcode + "' And B.Isactive='Yes' ";
            //SSQL = SSQL + " And B.ShiftType='" + Report_Shift_Type + "'";
            SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Report_Date).ToString("yyyy/MM/dd") + " " + Search_From_Time + "'";
            SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Report_Date1).ToString("yyyy/MM/dd") + " " + Search_To_Time + "'";
            SSQL = SSQL + " Group by B.Division,B.DeptName,B.Grade,B.Wages,B.EmpNo,B.oldEmpno,B.FirstName";
            SSQL = SSQL + " Order by B.Division,B.DeptName,cast(B.EmpNo as decimal(18,0)) Asc";

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT.Rows.Count > 0)
            {
                string attachment = "attachment;filename=Day_Wise_Attn_Auto_Mail_Report_On_" + Convert.ToDateTime(DateTime.Now).ToString("mmss") + ".xls";

                Response.Clear();
                Response.AddHeader("content-disposition", attachment);
                Response.ContentType = "application/ms-excel";

                GvExcel.DataSource = DT;
                GvExcel.DataBind();

                GvExcel.HeaderStyle.Font.Bold = true;

                System.IO.StringWriter stw = new System.IO.StringWriter();
                HtmlTextWriter htextw = new HtmlTextWriter(stw);
                GvExcel.RenderControl(htextw);

                Response.Write("<table>");

                Response.Write("<tr Font-Bold='true' font-Size='30' align='center'>");
                Response.Write("<td colspan='" + Convert.ToInt32(8) + "'>");
                Response.Write("<a style=\"font-weight:bold\">PREMIER LIMITED</a>");
                //Response.Write("--");
                //Response.Write("<a style=\"font-weight:bold\" > " + SessionLcode + "</a>");
                Response.Write("</td>");
                Response.Write("</tr>");

                Response.Write("<tr Font-Bold='true' font-Size='30' align='center'>");
                Response.Write("<td colspan='" + Convert.ToInt32(8) + "'>");
                Response.Write("<a style=\"font-weight:bold\">" + SessionLcode + "</a>");
                //Response.Write("--");
                //Response.Write("<a style=\"font-weight:bold\" > " + SessionLcode + "</a>");
                Response.Write("</td>");
                Response.Write("</tr>");

                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='" + Convert.ToInt32(8) + "'>");
                Response.Write("<a style=\"font-weight:bold\">Day Attendence Report On " + Date + "</a>");
                Response.Write("  ");

                Response.Write("</td>");
                Response.Write("</tr>");
                Response.Write("</table>");

                Response.Write(stw.ToString());

                Response.Write("<table>");
                Response.Write("<tr></tr><tr></tr><tr></tr>");
                Response.Write("</table>");

                Response.Write("<table border='1'>");
                Response.Write("<tr>");
                Response.Write("<td colspan='8'>Department Summary Report on " + Date + "</td>");
                Response.Write("</tr>");

                Response.Write("<tr>");
                Response.Write("<td colspan='4'>Department_Name</td>");
                Response.Write("<td colspan='4'>No_Of_Presents</td>");
                Response.Write("</tr>");

                DataTable DT_DPT = new DataTable();

                SSQL = " Select DeptName as [Department_Name],Count(EmpNo) as [Total_Presesnt] from ( ";
                SSQL = SSQL + "  Select B.DeptName,B.EmpNo,FORMAT(Min(A.TimeIN), 'hh:mm tt', 'en-US') as Intime from LogTime_IN A ";
                SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.MachineID=B.MachineID ";
                SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And B.CompCode= '" + SessionCcode + "' ";
                SSQL = SSQL + " And B.LocCode='" + SessionLcode + "' And B.Isactive='Yes' And ";
                SSQL = SSQL + " TimeIN >='" + Convert.ToDateTime(Report_Date).ToString("yyyy/MM/dd") + " " + Search_From_Time + "' ";
                SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Report_Date1).ToString("yyyy/MM/dd") + " " + Search_To_Time + "' ";
                SSQL = SSQL + " Group by B.DeptName,B.EmpNo) As P group by DeptName Order by DeptName Asc ";


                DT_DPT = objdata.RptEmployeeMultipleDetails(SSQL);

                for (int i = 0; i < DT_DPT.Rows.Count; i++)
                {
                    Response.Write("<tr>");
                    Response.Write("<td colspan='4'>" + DT_DPT.Rows[i]["Department_Name"].ToString() + "</td>");
                    Response.Write("<td colspan='4'>" + DT_DPT.Rows[i]["Total_Presesnt"].ToString() + "</td>");
                    Response.Write("</tr>");
                }

                DataTable DT_Tot_Sum = new DataTable();

                SSQL = "Select isnull(Count(EmpNo),0) as [Total_Presesnt] from (";
                SSQL = SSQL + " Select B.DeptName,B.EmpNo,FORMAT(Min(A.TimeIN), 'hh:mm tt', 'en-US') as Intime from LogTime_IN A";
                SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.MachineID=B.MachineID";
                SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And B.CompCode='" + SessionCcode + "' ";
                SSQL = SSQL + " And B.LocCode='" + SessionLcode + "' And B.Isactive='Yes' ";
                //SSQL = SSQL + " And B.ShiftType='" + Report_Shift_Type + "'";
                SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Report_Date).ToString("yyyy/MM/dd") + " " + Search_From_Time + "'";
                SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Report_Date1).ToString("yyyy/MM/dd") + " " + Search_To_Time + "'";
                SSQL = SSQL + " Group by B.DeptName,B.EmpNo) As P";

                DT_Tot_Sum = objdata.RptEmployeeMultipleDetails(SSQL);

                Response.Write("<tr>");
                Response.Write("<td colspan='4'>Shift Total</td>");
                Response.Write("<td colspan='4'>" + DT_Tot_Sum.Rows[0]["Total_Presesnt"].ToString() + "</td>");
                Response.Write("</tr>");

                Response.Write("</table>");

                Response.End();
                Response.Clear();
            }
            else
            {
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('No Records..');", true);
            }
        }
        catch (Exception ex)
        {

        }
    }

    public void Attendance_Tally_Report()
    {
        try
        {
            if (Session["excel"].ToString() != "yes")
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

                DataCell.Columns.Add("SNo");
                DataCell.Columns.Add("Dept");
                DataCell.Columns.Add("Type");
                DataCell.Columns.Add("Shift");


                DataCell.Columns.Add("EmpCode");
                DataCell.Columns.Add("ExCode");
                DataCell.Columns.Add("Name");
                DataCell.Columns.Add("TimeIN");
                DataCell.Columns.Add("TimeOUT");
                DataCell.Columns.Add("MachineID");
                DataCell.Columns.Add("Category");
                DataCell.Columns.Add("SubCategory");
                DataCell.Columns.Add("TotalMIN");
                DataCell.Columns.Add("GrandTOT");
                DataCell.Columns.Add("ShiftDate");
                DataCell.Columns.Add("CompanyName");
                DataCell.Columns.Add("LocationName");

                SSQL = "";
                SSQL = "select LD.MachineID,LD.ExistingCode,isnull(LD.DeptName,'') As DeptName,LD.Shift,LD.TypeName,isnull(LD.FirstName,'') as FirstName,";
                SSQL = SSQL + " LD.Multi_IN as TimeIN,LD.Multi_OUT as TimeOUT,LD.Total_Hrs1 as Total_Hrs,EM.CatName as CatName,EM.SubCatName as SubCatName from LogTime_Days LD";
                SSQL = SSQL + " inner join " + TableName + " EM on EM.MachineID = LD.MachineID";
                //SSQL = SSQL + " inner join MstCategory MC on EM.WageCategoty = MC.CateID";
                //SSQL = SSQL + " inner join AgentMst AM on EM.BrokerName = AM.AgentID";
                //SSQL = SSQL + " inner join MstGrade MG on EM.Grade = MG.GradeID";
                SSQL = SSQL + " where EM.Isactive='Yes' and  LD.CompCode='" + Session["Ccode"].ToString() + "' ANd LD.LocCode='" + Session["Lcode"].ToString() + "'";
                SSQL = SSQL + " And EM.CompCode='" + Session["Ccode"].ToString() + "' ANd EM.LocCode='" + Session["Lcode"].ToString() + "'";
                //SSQL = SSQL + " And AM.CompCode='" + Session["SessionCcode"].ToString() + "' ANd AM.LocCode='" + Request.Cookies["SessionLcode"].Value.ToString() + "'";
                //SSQL = SSQL + " And MG.CompCode='" + Session["SessionCcode"].ToString() + "' ANd MG.LocCode='" + Request.Cookies["SessionLcode"].Value.ToString() + "'";
                if (Punching_Type_Str == "Half Punching")
                {
                    SSQL = SSQL + " And LD.Present = 0.5";
                }
                if (Punching_Type_Str == "Absent")
                {
                    SSQL = SSQL + " And LD.Present = 0";
                }
                if (Punching_Type_Str == "IN One Punching")
                {
                    SSQL = SSQL + " And LEN(Multi_IN) = 8";
                }
                if (Punching_Type_Str == "OUT One Punching")
                {
                    SSQL = SSQL + " And LEN(Multi_OUT) = 8";
                }
                if (Punching_Type_Str == "Both One Punching")
                {
                    SSQL = SSQL + " And LEN(Multi_OUT) = 8 And LEN(Multi_IN) = 8";
                }
                if (Punching_Type_Str == "Uneven Punching")
                {
                    SSQL = SSQL + " And len(Multi_IN) <> LEN(Multi_OUT)";
                }
                if (Division != "-Select-")
                {
                    SSQL = SSQL + " And EM.Division = '" + Division + "'";
                }
                if (ShiftType1 != "ALL")
                {
                    if (ShiftType1 == "GENERAL")
                    {
                        SSQL = SSQL + " And Shift='" + ShiftType1 + "'";
                        //SSQL = SSQL + " And (LD.Wages='MANAGER' or LD.Wages='STAFF' or LD.Wages='Watch & Ward')";
                    }
                    else
                    {
                        SSQL = SSQL + " And Shift='" + ShiftType1 + "'";
                    }
                }
                if (Date != "")
                {
                    SSQL = SSQL + " And CONVERT(DATETIME,Attn_Date_Str,103)= CONVERT(DATETIME,'" + Convert.ToDateTime(Date).ToString("dd/MM/yyyy") + "',103)";
                }
                if (ShiftType1 == "GENERAL")
                {
                    if (Punching_Type_Str != "Uneven Punching")
                    {
                        SSQL = SSQL + "  And TimeIN!=''  ";
                    }
                }
                else
                {
                    if (Punching_Type_Str != "Uneven Punching")
                    {
                        SSQL = SSQL + "  And TimeIN!=''  ";
                    }
                }
                // 
                AutoDTable = objdata.RptEmployeeMultipleDetails(SSQL);


                SSQL = "Select * from Company_Mst where CompCode='" + SessionCcode + "' ";
                dt = objdata.RptEmployeeMultipleDetails(SSQL);
                string name = dt.Rows[0]["CompName"].ToString();
                if (AutoDTable.Rows.Count != 0)
                {
                    int sno = 1;
                    for (int i = 0; i < AutoDTable.Rows.Count; i++)
                    {
                        DataCell.NewRow();
                        DataCell.Rows.Add();


                        DataCell.Rows[i]["SNo"] = sno;
                        DataCell.Rows[i]["Dept"] = AutoDTable.Rows[i]["DeptName"].ToString();
                        DataCell.Rows[i]["Type"] = AutoDTable.Rows[i]["TypeName"].ToString();
                        if (ShiftType1 == "GENERAL")
                        {
                            DataCell.Rows[i]["Shift"] = AutoDTable.Rows[i]["Shift"].ToString();
                            //DataCell.Rows[i]["Shift"] = "GENERAL";//AutoDTable.Rows[i]["Shift"].ToString();
                        }
                        else
                        {
                            DataCell.Rows[i]["Shift"] = AutoDTable.Rows[i]["Shift"].ToString();
                        }
                        DataCell.Rows[i]["EmpCode"] = AutoDTable.Rows[i]["MachineID"].ToString();
                        DataCell.Rows[i]["ExCode"] = AutoDTable.Rows[i]["ExistingCode"].ToString();
                        DataCell.Rows[i]["Name"] = AutoDTable.Rows[i]["FirstName"].ToString();
                        DataCell.Rows[i]["TimeIN"] = AutoDTable.Rows[i]["TimeIN"].ToString();
                        DataCell.Rows[i]["TimeOUT"] = AutoDTable.Rows[i]["TimeOUT"].ToString();
                        DataCell.Rows[i]["MachineID"] = AutoDTable.Rows[i]["MachineID"].ToString();
                        DataCell.Rows[i]["Category"] = AutoDTable.Rows[i]["CatName"].ToString();
                        DataCell.Rows[i]["SubCategory"] = AutoDTable.Rows[i]["SubCatName"].ToString();
                        DataCell.Rows[i]["TotalMIN"] = AutoDTable.Rows[i]["Total_Hrs"].ToString();
                        DataCell.Rows[i]["GrandTOT"] = AutoDTable.Rows[i]["Total_Hrs"].ToString();
                        DataCell.Rows[i]["ShiftDate"] = Date;
                        DataCell.Rows[i]["CompanyName"] = name.ToString();
                        DataCell.Rows[i]["LocationName"] = SessionLcode;


                        sno += 1;
                    }
                    ds.Tables.Add(DataCell);
                    //ReportDocument report = new ReportDocument();
                    //report.Load(Server.MapPath("crystal_HR/Attendance.rpt"));

                    //report.Load(Server.MapPath("../crystal_HR/Attendance.rpt"));
                    report.Load(Server.MapPath("../crystal_HR/Day_Attendance_Summary.rpt"));

                    //Punching_Type_Str

                    report.Subreports[0].SetDataSource(ds.Tables[0]);
                    report.Subreports[1].SetDataSource(ds.Tables[0]);
                    report.Database.Tables[0].SetDataSource(ds.Tables[0]);
                    report.DataDefinition.FormulaFields["Punch_Type"].Text = "'" + Punching_Type_Str + "'";

                    report.ExportToHttpResponse(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, Response, false, "");
                    CrystalReportViewer1.ReportSource = report;
                }
            }
            else if (Session["excel"].ToString() == "yes")
            {

                DataTable DT = new DataTable();
                DataGrid GvExcel = new DataGrid();
                //Multi_IN[IN_Punchs],Multi_OUT[OUT_Punchs],
                SSQL = " SELECT DISTINCT A.MachineID[EmpNo],A.FirstName[Emp_Name],A.Shift,A.DeptName,B.Division,B.Wages[Wages],A.TimeIN[Day_IN],''[Break_OUT],''[Break_IN],";
                SSQL = SSQL + " A.TimeOUT[Day_OUT],''[Punch_Count],''[Multiple_Punch(>4)],Case When A.Total_Hrs < 4 then A.Total_Hrs1 else '00:00' End [Short_Shift],";
                SSQL = SSQL + " Case When A.Total_Hrs > 4 then A.Total_Hrs1 else '00:00' End [Total_Hours],";
                SSQL = SSQL + " Case when (Cast(A.Total_Hrs as decimal(18,2))-8)>0 then Cast(A.Total_Hrs as decimal(18,2))-8 else '0.00' End [OT_Hours], ";
                SSQL = SSQL + " EntryStatus[Attn_Status],''[Ist_Half],''[2nd_Half] FROM LogTime_Days A  ";
                SSQL = SSQL + " Inner Join Employee_Mst B on B.ExistingCode=A.MachineID and B.CompCode=A.CompCode and B.LocCode=A.LocCode";
                SSQL = SSQL + " Where B.Isactive='Yes' And A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' and  A.Attn_Date_Str ='" + Date + "' ";

                //SSQL = SSQL + " And DeptName='STAFF' ";

                if (ShiftType1 != "ALL")
                {
                    SSQL = SSQL + " and A.Shift='" + ShiftType1 + "'";
                }
                //SSQL = SSQL + " And A.MachineID in ('21001709')";

                SSQL = SSQL + " Order by A.DeptName,A.Shift "; //And MachineID='11000437'

                DT = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT.Rows.Count > 0)
                {
                    //GvExcel.DataSource = Shift_DS;
                    //GvExcel.DataBind();

                    string attachment = "attachment;filename=Attn_Tally_Report_With_Break_Time_" + DateTime.Now.ToString("mmss") + ".xls";
                    Response.ClearContent();
                    Response.AddHeader("content-disposition", attachment);
                    Response.ContentType = "application/ms-excel";

                    DataTable DT_Break_IN = new DataTable();
                    DataTable DT_Break_OUT = new DataTable();
                    DataTable DT_Punch = new DataTable();

                    string FromDate = "";
                    string ToDate = "";

                    string FromDateTime = "";
                    string ToDateTime = "";

                    for (int i = 0; i < DT.Rows.Count; i++)
                    {
                        string Dt_FromDate = Convert.ToDateTime(Date).AddDays(0).ToString("yyyy-MM-dd");
                        string Dt_ToDate = Convert.ToDateTime(Date).AddDays(1).ToString("yyyy-MM-dd");

                        if (DT.Rows[i]["Shift"].ToString() == "No Shift" || DT.Rows[i]["Shift"].ToString() == "Leave")
                        {
                            Dt_FromDate = ""; Dt_ToDate = "";
                            //SSQL = "Select Top(1) Format(cast(TimeIN as datetime),'hh:mm tt')[Break_IN] from LogTime_IN ";
                            //SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
                            //SSQL = SSQL + " and MachineID='" + DT.Rows[i]["EmpNo"].ToString() + "' and ";
                            //SSQL = SSQL + " TimeIN >='" + Dt_FromDate + "' and TimeIN <='" + Dt_ToDate + "' ";
                            //SSQL = SSQL + " Order By TimeIN ";

                            //DT_Break_IN = objdata.RptEmployeeMultipleDetails(SSQL);

                            //if (DT_Break_IN.Rows.Count > 0)
                            //{
                            //    DT.Rows[i]["Break_IN"] = DT_Break_IN.Rows[0]["Break_IN"].ToString();
                            DT.Rows[i]["Break_IN"] = "";

                            //}

                            //SSQL = "Select Top(1) Format(cast(TimeOUT as datetime),'hh:mm tt')[Break_OUT] from LogTime_OUT ";
                            //SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
                            //SSQL = SSQL + " and MachineID='" + DT.Rows[i]["EmpNo"].ToString() + "' and ";
                            //SSQL = SSQL + " TimeOut >='" + Dt_FromDate + "' and TimeOut <='" + Dt_ToDate + "' ";
                            //SSQL = SSQL + " Order By TimeOut";

                            //DT_Break_OUT = objdata.RptEmployeeMultipleDetails(SSQL);

                            //if (DT_Break_OUT.Rows.Count > 0)
                            //{
                            //DT.Rows[i]["Break_OUT"] = DT_Break_OUT.Rows[0]["Break_OUT"].ToString();
                            DT.Rows[i]["Break_OUT"] = "";

                            //}
                        }
                        else
                        {
                            DataTable DT_Break = new DataTable();

                            SSQL = " Select Break_IN,Break_Out,StartIN_Days,EndIN_Days from Shift_Mst where LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And ShiftDesc='" + DT.Rows[i]["Shift"].ToString() + "'";

                            DT_Break = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_Break.Rows.Count > 0)
                            {
                                FromDate = Convert.ToDateTime(Date).AddDays(Convert.ToInt32(DT_Break.Rows[0]["StartIN_Days"].ToString())).ToString("yyyy-MM-dd");
                                ToDate = Convert.ToDateTime(Date).AddDays(Convert.ToInt32(DT_Break.Rows[0]["EndIN_Days"].ToString())).ToString("yyyy-MM-dd");

                                FromDateTime = Convert.ToDateTime(Date).AddDays(Convert.ToInt32(DT_Break.Rows[0]["StartIN_Days"].ToString())).ToString("yyyy-MM-dd");
                                ToDateTime = Convert.ToDateTime(Date).AddDays(Convert.ToInt32(DT_Break.Rows[0]["EndIN_Days"].ToString())).ToString("yyyy-MM-dd");

                                FromDateTime = FromDateTime + " " + DT_Break.Rows[0]["Break_IN"].ToString();
                                ToDateTime = ToDateTime + " " + DT_Break.Rows[0]["Break_Out"].ToString();
                            }
                            else
                            {
                                FromDate = Convert.ToDateTime(Date).AddDays(0).ToString("yyyy-MM-dd") + " 00:01";
                                ToDate = Convert.ToDateTime(Date).AddDays(1).ToString("yyyy-MM-dd") + " 23:59";
                            }

                            SSQL = "Select Top(1) Format(cast(TimeIN as datetime),'hh:mm tt')[Break_IN] from LogTime_IN ";
                            SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " and MachineID='" + DT.Rows[i]["EmpNo"].ToString() + "' and ";
                            SSQL = SSQL + " TimeIN >='" + FromDateTime + "' and TimeIN <='" + ToDateTime + "' ";
                            SSQL = SSQL + " Order By TimeIN Desc";

                            DT_Break_IN = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_Break_IN.Rows.Count > 0)
                            {
                                DT.Rows[i]["Break_IN"] = DT_Break_IN.Rows[0]["Break_IN"].ToString();

                            }

                            SSQL = "Select Top(1) Format(cast(TimeOUT as datetime),'hh:mm tt')[Break_OUT] from LogTime_OUT ";
                            SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " and MachineID='" + DT.Rows[i]["EmpNo"].ToString() + "' and ";
                            SSQL = SSQL + " TimeOut >='" + FromDateTime + "' and TimeOut <='" + ToDateTime + "' ";
                            SSQL = SSQL + " Order By TimeOut";

                            DT_Break_OUT = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_Break_OUT.Rows.Count > 0)
                            {
                                DT.Rows[i]["Break_OUT"] = DT_Break_OUT.Rows[0]["Break_OUT"].ToString();

                            }


                        }


                        SSQL = " Select isnull(Case When SUM(A.Count) <=4 then SUM(A.Count) Else 0 End,'0') [Punch_Count],";
                        SSQL = SSQL + " isnull(Case When SUM(A.Count) >4 then SUM(A.Count) Else 0 End,'0')[Multiple_Punch(>4)] from (";

                        SSQL = SSQL + " Select Count(*)[Count] from LogTime_IN Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' and  ";
                        SSQL = SSQL + " MachineID='" + DT.Rows[i]["EmpNo"].ToString() + "' and  ";
                        SSQL = SSQL + " TimeIN >='" + Dt_FromDate + "' and TimeIN <='" + Dt_ToDate + " " + "06:00'";

                        SSQL = SSQL + " Union All ";

                        SSQL = SSQL + " Select Count(*)[Count] from LogTime_OUT Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' and ";
                        SSQL = SSQL + " MachineID ='" + DT.Rows[i]["EmpNo"].ToString() + "' and ";
                        SSQL = SSQL + " TimeOut >='" + Dt_FromDate + "' and TimeOut <='" + Dt_ToDate + " " + "10:00')A ";


                        DT_Punch = objdata.RptEmployeeMultipleDetails(SSQL);


                        if (DT_Punch.Rows.Count > 0)
                        {
                            DT.Rows[i]["Punch_Count"] = DT_Punch.Rows[0]["Punch_Count"].ToString();
                            DT.Rows[i]["Multiple_Punch(>4)"] = DT_Punch.Rows[0]["Multiple_Punch(>4)"].ToString();
                        }

                        DataTable DT_Attn_Status = new DataTable();

                        SSQL = " Select Attn_Status from LogTime_Days Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' and  ";
                        SSQL = SSQL + " Attn_Date_Str='" + Date + "' and MachineID='" + DT.Rows[i]["EmpNo"].ToString() + "' ";

                        DT_Attn_Status = objdata.RptEmployeeMultipleDetails(SSQL);


                        if (DT_Attn_Status.Rows.Count > 0)
                        {
                            string[] Attn_Status = DT_Attn_Status.Rows[0]["Attn_Status"].ToString().Split('/');

                            if (Attn_Status.Length == 2)
                            {
                                DT.Rows[i]["Ist_Half"] = Attn_Status[0].ToString();
                                DT.Rows[i]["2nd_Half"] = Attn_Status[1].ToString();
                            }
                            else
                            {
                                DT.Rows[i]["Ist_Half"] = Attn_Status[0].ToString();
                                DT.Rows[i]["2nd_Half"] = Attn_Status[0].ToString();
                            }
                        }
                    }

                    GvExcel.DataSource = DT;
                    GvExcel.DataBind();

                    GvExcel.HeaderStyle.Font.Bold = true;

                    System.IO.StringWriter stw = new System.IO.StringWriter();
                    HtmlTextWriter htextw = new HtmlTextWriter(stw);
                    GvExcel.RenderControl(htextw);

                    DataTable DT_Loc = new DataTable();

                    SSQL = " Select isnull(LocAddress,'')[LocAddress],isnull(Loc_Short,'')[LocShort] from LocationMst ";
                    SSQL = SSQL + " Where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";

                    DT_Loc = objdata.RptEmployeeMultipleDetails(SSQL);

                    Response.Write("<table>");

                    Response.Write("<tr Font-Bold='true' font-Size='30' align='center'>");
                    Response.Write("<td colspan='18'>");
                    Response.Write("<a style=\"font-weight:bold\">PREMIER LIMITED - " + DT_Loc.Rows[0]["LocShort"] + "</a>");
                    Response.Write("</td>");
                    Response.Write("</tr>");

                    Response.Write("<tr Font-Bold='true' align='center'>");
                    Response.Write("<td colspan='18'>");
                    Response.Write("<a style=\"font-weight:bold\">" + DT_Loc.Rows[0]["LocAddress"] + "</a>");
                    Response.Write("</td>");

                    Response.Write("<tr Font-Bold='true' align='center'>");
                    Response.Write("<td colspan='18'>");
                    Response.Write("<a style=\"font-weight:bold\">Report On - " + Date + "</a>");
                    Response.Write("</td>");
                    Response.Write("</tr>");

                    Response.Write("</table>");

                    Response.Write(stw.ToString());
                    Response.End();
                    Response.Clear();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('No Records Found');", true);
                }
            }
        }
        catch (Exception ex)
        {

        }
    }

    public void GetAttdDayWise_Change()
    {
        try
        {
            if (Session["excel"].ToString() != "yes")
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

                DataCell.Columns.Add("SNo");
                DataCell.Columns.Add("Dept");
                DataCell.Columns.Add("Type");
                DataCell.Columns.Add("Shift");


                DataCell.Columns.Add("EmpCode");
                DataCell.Columns.Add("ExCode");
                DataCell.Columns.Add("Name");
                DataCell.Columns.Add("TimeIN");
                DataCell.Columns.Add("TimeOUT");
                DataCell.Columns.Add("MachineID");
                DataCell.Columns.Add("Category");
                DataCell.Columns.Add("SubCategory");
                DataCell.Columns.Add("TotalMIN");
                DataCell.Columns.Add("GrandTOT");
                DataCell.Columns.Add("ShiftDate");
                DataCell.Columns.Add("CompanyName");
                DataCell.Columns.Add("LocationName");

                SSQL = "";
                SSQL = "select LD.MachineID,LD.ExistingCode,isnull(LD.DeptName,'') As DeptName,";
                SSQL = SSQL + " Case When LD.Shift='No Shift' Then 'NO-SHIFT' Else LD.Shift End [Shift],LD.TypeName,";
                SSQL = SSQL + " Isnull(LD.FirstName,'') as FirstName,LD.Multi_IN as TimeIN,LD.Multi_OUT as TimeOUT,";
                SSQL = SSQL + " LD.Total_Hrs1 as Total_Hrs,EM.CatName as CatName,EM.SubCatName as SubCatName from LogTime_Days LD";
                SSQL = SSQL + " Inner join " + TableName + " EM on EM.MachineID = LD.MachineID ";
                SSQL = SSQL + " where EM.Isactive='Yes' And LD.CompCode='" + Session["Ccode"].ToString() + "' ";
                SSQL = SSQL + " ANd LD.LocCode='" + Session["Lcode"].ToString() + "'";
                SSQL = SSQL + " And EM.CompCode='" + Session["Ccode"].ToString() + "' And EM.LocCode='" + Session["Lcode"].ToString() + "'";

                if (Punching_Type_Str == "Half Punching")
                {
                    SSQL = SSQL + " And LD.Present = '0.5'";
                }
                if (Punching_Type_Str == "Absent")
                {
                    SSQL = SSQL + " And LD.Present = '0.0'";
                }
                if (Punching_Type_Str == "IN One Punching")
                {
                    SSQL = SSQL + " And (LEN(Multi_IN) = 8 or LEN(Multi_IN) = 5)";
                }
                if (Punching_Type_Str == "OUT One Punching")
                {
                    SSQL = SSQL + " And (LEN(Multi_OUT) = 8 or LEN(Multi_OUT) = 5)";
                }
                if (Punching_Type_Str == "Both One Punching")
                {
                    SSQL = SSQL + " And ((LEN(Multi_OUT) = 8 And LEN(Multi_IN) = 8) or (LEN(Multi_OUT) = 5 And LEN(Multi_IN) = 5)";
                }
                if (Punching_Type_Str == "Uneven Punching")
                {
                    SSQL = SSQL + " And len(Multi_IN) <> LEN(Multi_OUT)";
                }
                if (Division != "-Select-")
                {
                    SSQL = SSQL + " And EM.Division = '" + Division + "'";
                }
                if (ShiftType1 != "ALL")
                {
                    if (ShiftType1 == "GENERAL")
                    {
                        SSQL = SSQL + " And Shift='" + ShiftType1 + "'";
                        //SSQL = SSQL + " And (LD.Wages='MANAGER' or LD.Wages='STAFF' or LD.Wages='Watch & Ward')";
                    }
                    else
                    {
                        SSQL = SSQL + " And Shift='" + ShiftType1 + "'";
                    }
                }

                if (Date != "")
                {
                    SSQL = SSQL + " And CONVERT(DATETIME,Attn_Date_Str,103)= CONVERT(DATETIME,'" + Convert.ToDateTime(Date).ToString("dd/MM/yyyy") + "',103)";
                }

                if (Punching_Type_Str != "Uneven Punching")
                {
                    SSQL = SSQL + "  And TimeIN!=''  ";
                }


                AutoDTable = objdata.RptEmployeeMultipleDetails(SSQL);


                SSQL = "Select * from Company_Mst where CompCode='" + SessionCcode + "' ";
                dt = objdata.RptEmployeeMultipleDetails(SSQL);
                string name = dt.Rows[0]["CompName"].ToString();
                if (AutoDTable.Rows.Count != 0)
                {
                    int sno = 1;
                    for (int i = 0; i < AutoDTable.Rows.Count; i++)
                    {
                        DataCell.NewRow();
                        DataCell.Rows.Add();


                        DataCell.Rows[i]["SNo"] = sno;
                        DataCell.Rows[i]["Dept"] = AutoDTable.Rows[i]["DeptName"].ToString();
                        DataCell.Rows[i]["Type"] = AutoDTable.Rows[i]["TypeName"].ToString();
                        if (ShiftType1 == "GENERAL")
                        {
                            DataCell.Rows[i]["Shift"] = AutoDTable.Rows[i]["Shift"].ToString();
                            //DataCell.Rows[i]["Shift"] = "GENERAL";//AutoDTable.Rows[i]["Shift"].ToString();
                        }
                        else
                        {
                            DataCell.Rows[i]["Shift"] = AutoDTable.Rows[i]["Shift"].ToString();
                        }
                        DataCell.Rows[i]["EmpCode"] = AutoDTable.Rows[i]["MachineID"].ToString();
                        DataCell.Rows[i]["ExCode"] = AutoDTable.Rows[i]["ExistingCode"].ToString();
                        DataCell.Rows[i]["Name"] = AutoDTable.Rows[i]["FirstName"].ToString();
                        DataCell.Rows[i]["TimeIN"] = AutoDTable.Rows[i]["TimeIN"].ToString();
                        DataCell.Rows[i]["TimeOUT"] = AutoDTable.Rows[i]["TimeOUT"].ToString();
                        DataCell.Rows[i]["MachineID"] = AutoDTable.Rows[i]["MachineID"].ToString();
                        DataCell.Rows[i]["Category"] = AutoDTable.Rows[i]["CatName"].ToString();
                        DataCell.Rows[i]["SubCategory"] = AutoDTable.Rows[i]["SubCatName"].ToString();
                        DataCell.Rows[i]["TotalMIN"] = AutoDTable.Rows[i]["Total_Hrs"].ToString();
                        DataCell.Rows[i]["GrandTOT"] = AutoDTable.Rows[i]["Total_Hrs"].ToString();
                        DataCell.Rows[i]["ShiftDate"] = Date;
                        DataCell.Rows[i]["CompanyName"] = name.ToString();
                        DataCell.Rows[i]["LocationName"] = SessionLcode;


                        sno += 1;
                    }
                    ds.Tables.Add(DataCell);
                    //ReportDocument report = new ReportDocument();
                    //report.Load(Server.MapPath("crystal_HR/Attendance.rpt"));

                    //report.Load(Server.MapPath("../crystal_HR/Attendance.rpt"));
                    report.Load(Server.MapPath("../crystal_HR/Day_Attendance_Summary.rpt"));

                    //Punching_Type_Str

                    report.Subreports[0].SetDataSource(ds.Tables[0]);
                    report.Subreports[1].SetDataSource(ds.Tables[0]);
                    report.Database.Tables[0].SetDataSource(ds.Tables[0]);
                    report.DataDefinition.FormulaFields["Punch_Type"].Text = "'" + Punching_Type_Str + "'";

                    report.ExportToHttpResponse(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, Response, false, "");
                    CrystalReportViewer1.ReportSource = report;
                    //CrystalReportViewer1.sho
                }
            }
            else if (Session["excel"].ToString() == "yes")
            {

                DataTable Shift_DS = new DataTable();
                DataTable empcount = new DataTable();

                SSQL = "Select shiftDesc from Shift_Mst Where  CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";

                if (ShiftType1 != "ALL")
                {
                    SSQL = SSQL + " and shiftDesc='" + ShiftType1 + "' ";
                }
                else
                {
                    SSQL = SSQL + " UNION ALL ";

                    SSQL = SSQL + " Select 'NO SHIFT'shiftDesc";
                }

                Shift_DS = objdata.RptEmployeeMultipleDetails(SSQL);

                //GvExcel.DataSource = Shift_DS;
                //GvExcel.DataBind();

                string attachment = "attachment;filename=Day_Attendance_Day_Wise_" + DateTime.Now.ToString("mmss") + ".xls";
                Response.ClearContent();
                Response.AddHeader("content-disposition", attachment);
                Response.ContentType = "application/ms-excel";

                DataTable DT_Loc = new DataTable();

                SSQL = "Select isnull(Loc_Short,'')[LocName],isnull(LocAddress,'')[LocAddr] from LocationMst Where Ccode='" + SessionCcode + "' ";
                SSQL = SSQL + " and LCode='" + SessionLcode + "' ";

                DT_Loc = objdata.RptEmployeeMultipleDetails(SSQL);

                Response.Write("<table>");
                Response.Write("<tr align='center'>");
                Response.Write("<td colspan='12'> <b>");
                Response.Write("PREMIER LIMITED - " + DT_Loc.Rows[0]["LocName"].ToString() + "");
                Response.Write("</td>");
                Response.Write("</tr>");

                Response.Write("<tr align='center'>");
                Response.Write("<td colspan='12'> <b>");
                Response.Write(DT_Loc.Rows[0]["LocAddr"].ToString());
                Response.Write("</td>");
                Response.Write("</tr>");

                DataTable DT_Emp = new DataTable();

                SSQL = " Select Count(P.MachineID)[Emp_Count] From ( ";
                SSQL = SSQL + " Select A.MachineID,A.Present,A.Multi_IN,A.Multi_OUT,B.Division From LogTime_Days A  ";
                SSQL = SSQL + " Inner Join Employee_Mst B on B.ExistingCode= A.ExistingCode and B.LocCode= A.LocCode and B.CompCode= A.CompCode ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' ";

                if (ShiftType1 == "ALL")
                {
                    SSQL = SSQL + " And A.Shift not in ('leave','') ";
                }
                else
                {
                    SSQL = SSQL + " And A.Shift ='" + ShiftType1 + "' ";
                }

                SSQL = SSQL + " And Convert(date,A.Attn_Date_Str,105)= Convert(date,'" + Convert.ToDateTime(Date).ToString("dd/MM/yyyy") + "',105) ";

                if (Punching_Type_Str == "Half Punching")
                {
                    SSQL = SSQL + " And A.Present = '0.5'";
                }
                else if (Punching_Type_Str == "Absent")
                {
                    SSQL = SSQL + " And A.Present = '0.0'";
                }
                else if (Punching_Type_Str == "IN One Punching")
                {
                    SSQL = SSQL + " And (LEN(Multi_IN) = 8 or LEN(Multi_IN) = 5)";
                }
                else if (Punching_Type_Str == "OUT One Punching")
                {
                    SSQL = SSQL + " And (LEN(Multi_OUT) = 8 or LEN(Multi_OUT) = 5)";
                }
                else if (Punching_Type_Str == "Both One Punching")
                {
                    SSQL = SSQL + " And ((LEN(Multi_OUT) = 8 And LEN(Multi_IN) = 8) or (LEN(Multi_OUT) = 5 And LEN(Multi_IN) = 5)";
                }
                else if (Punching_Type_Str == "Uneven Punching")
                {
                    SSQL = SSQL + " And len(Multi_IN) <> LEN(Multi_OUT)";
                }

                SSQL = SSQL + " And TimeIN!='' )P ";

                DT_Emp = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_Emp.Rows.Count > 0)
                {
                    Response.Write("<tr style='border-style: solid;background-color: #d7faf9;' align='left'>");
                    Response.Write("<td colspan='6'> <b>");
                    Response.Write("No of Employees Worked:" + DT_Emp.Rows[0]["Emp_Count"].ToString());
                    Response.Write("</td>");
                    Response.Write("<td align='Right' colspan='6'> <b>");
                    Response.Write("Shift Date :" + Convert.ToDateTime(Date).ToString("dd/MM/yyyy") + ""); //shift date
                    Response.Write("</td>");

                    Response.Write("</tr>");
                    Response.Write("</table>");

                    Response.Write("<table >");
                    Response.Write("<tr style='border-style: dotted;background-color: #FFFF99;' align='Center'>");

                    Response.Write("<td> <b>");
                    Response.Write("Division");
                    Response.Write("</td>");

                    Response.Write("<td> <b>");
                    Response.Write("Employee Level");
                    Response.Write("</td>");

                    Response.Write("<td> <b>");
                    Response.Write("Category");
                    Response.Write("</td>");

                    Response.Write("<td colspan='2'> <b>");
                    Response.Write("Sub Category");
                    Response.Write("</td>");

                    Response.Write("<td> <b>");
                    Response.Write("Sub Section");
                    Response.Write("</td>");

                    Response.Write("<td> <b>");
                    Response.Write("Token No");
                    Response.Write("</td>");

                    Response.Write("<td colspan='2'><b>");
                    Response.Write("Name");
                    Response.Write("</td>");

                    Response.Write("<td colspan='1'> <b>");
                    Response.Write("TimeIN");
                    Response.Write("</td>");

                    Response.Write("<td colspan='1'> <b>");
                    Response.Write("TimeOut");
                    Response.Write("</td>");

                    Response.Write("<td colspan='1'> <b>");
                    Response.Write("Total_Hrs");
                    Response.Write("</td>");

                    Response.Write("</tr>");
                    Response.Write("</table>");


                    for (int i = 0; i < Shift_DS.Rows.Count; i++)
                    {
                        string Shift = Shift_DS.Rows[i]["ShiftDesc"].ToString();
                        DataTable log = new DataTable();

                        //  log = emp.AsEnumerable().Where(X => (string)X.Field("Shift") = shift);

                        SSQL = " Select P.DeptName,P.Division,P.EmpLevel,P.CatName,P.SubCatName,P.SubSection_Name,P.MachineID,P.FirstName, ";
                        SSQL = SSQL + " P.TimeIN,P.TimeOUT,P.Total_Hrs1 From ( ";

                        SSQL = SSQL + " Select A.DeptName,A.Present,B.Division,B.EmpLevel,B.CatName,B.SubCatName,B.SubSection_Name,A.MachineID,";
                        SSQL = SSQL + " A.FirstName, A.Multi_IN[TimeIn],A.Multi_Out[TimeOut], A.Total_Hrs1 FROM LogTime_Days A  ";
                        SSQL = SSQL + " Inner Join Employee_Mst B on B.ExistingCode= A.ExistingCode and B.LocCode= A.LocCode and B.CompCode= A.CompCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' And A.LocCode= '" + SessionLcode + "' and A.Shift='" + Shift + "' ";
                        SSQL = SSQL + " And Convert(date,A.Attn_Date_Str,105)= Convert(date,'" + Convert.ToDateTime(Date).ToString("dd/MM/yyyy") + "',105) ";

                        if (Punching_Type_Str == "Half Punching")
                        {
                            SSQL = SSQL + " And A.Present = '0.5'";
                        }
                        else if (Punching_Type_Str == "Absent")
                        {
                            SSQL = SSQL + " And A.Present = '0.0'";
                        }
                        else if (Punching_Type_Str == "IN One Punching")
                        {
                            SSQL = SSQL + " And (LEN(Multi_IN) = 8 or LEN(Multi_IN) = 5)";
                        }
                        else if (Punching_Type_Str == "OUT One Punching")
                        {
                            SSQL = SSQL + " And (LEN(Multi_OUT) = 8 or LEN(Multi_OUT) = 5)";
                        }
                        else if (Punching_Type_Str == "Both One Punching")
                        {
                            SSQL = SSQL + " And ((LEN(Multi_OUT) = 8 And LEN(Multi_IN) = 8) or (LEN(Multi_OUT) = 5 And LEN(Multi_IN) = 5)";
                        }
                        else if (Punching_Type_Str == "Uneven Punching")
                        {
                            SSQL = SSQL + " And len(Multi_IN) <> LEN(Multi_OUT)";
                        }

                        SSQL = SSQL + " And TimeIN!='' )P Order by P.DeptName,Cast(P.MachineID as int) ";

                        log = objdata.RptEmployeeMultipleDetails(SSQL);

                        Response.Write("<table border=1 style='background-color: #FFFF99;'>");
                        Response.Write("<tr align='Center'>");
                        Response.Write("<td colspan='12'> <b>");
                        Response.Write(Shift_DS.Rows[i]["ShiftDesc"].ToString());
                        Response.Write("</td>");
                        Response.Write("</tr>");
                        Response.Write("</table>");

                        var count = 0;

                        for (int j = 0; j < log.Rows.Count; j++)
                        {
                            count = count + 1;

                            if (j == 0 || (j > 0 && log.Rows[j]["DeptName"].ToString() != log.Rows[j - 1]["DeptName"].ToString()))

                            {
                                Response.Write("<table>");
                                Response.Write("<tr align='left'>");
                                Response.Write("<td colspan='12'> <b>");
                                Response.Write(log.Rows[j]["DeptName"].ToString());
                                Response.Write("</td>");
                                Response.Write("</tr>");
                                Response.Write("</table>");
                            }

                            Response.Write("<table>");
                            Response.Write("<tr style='border-style: dotted;' align='left'>");

                            Response.Write("<td>");
                            Response.Write(log.Rows[j]["Division"].ToString());
                            Response.Write("</td>");

                            Response.Write("<td>");
                            Response.Write(log.Rows[j]["EmpLevel"].ToString());
                            Response.Write("</td>");

                            Response.Write("<td>");
                            Response.Write(log.Rows[j]["CatName"].ToString());
                            Response.Write("</td>");

                            Response.Write("<td colspan='2'>");
                            Response.Write(log.Rows[j]["SubCatName"].ToString());
                            Response.Write("</td>");

                            Response.Write("<td>");
                            Response.Write(log.Rows[j]["SubSection_Name"].ToString());
                            Response.Write("</td>");

                            Response.Write("<td>");
                            Response.Write(log.Rows[j]["MachineID"].ToString());
                            Response.Write("</td>");

                            Response.Write("<td colspan='2'>");
                            Response.Write(log.Rows[j]["FirstName"].ToString());
                            Response.Write("</td>");

                            Response.Write("<td>");
                            Response.Write(log.Rows[j]["TimeIN"]);
                            Response.Write("</td>");

                            Response.Write("<td>");
                            Response.Write(log.Rows[j]["TimeOUT"].ToString());
                            Response.Write("</td>");

                            Response.Write("<td>");
                            Response.Write(log.Rows[j]["Total_Hrs1"].ToString());
                            Response.Write("</td>");

                            Response.Write("</tr>");
                            Response.Write("</table>");


                            if (j != 1 && (j + 1 == log.Rows.Count ? true : (log.Rows[j]["DeptName"].ToString() != log.Rows[j + 1]["DeptName"].ToString())))
                            {
                                Response.Write("<table border=1>");
                                Response.Write("<tr align='right'>");
                                Response.Write("<td colspan='12'> <b>");
                                Response.Write("Total:" + count);
                                Response.Write("</td>");
                                Response.Write("</tr>");
                                Response.Write("</table>");

                                count = 0;
                            }
                            //Response.Write("<table border=1>");
                            //Response.Write("<tr align='left'>");
                            //Response.Write("<td colspan='5'>");
                            //Response.Write("No of Employees worked:" + empcount);


                        }
                    }

                    Response.Write("<table border=1>");
                    Response.Write("<tr >");
                    Response.Write("<td colspan='12'>");
                    Response.Write("</td>");
                    Response.Write("</tr>");

                    Response.Write("<tr >");
                    Response.Write("<td colspan='12'>");
                    Response.Write("</td>");
                    Response.Write("</tr>");


                    Response.Write("<tr align='Center'>");
                    Response.Write("<td colspan='12'> <b>");
                    Response.Write("Present List Shift WIse Summary Details");
                    Response.Write("</td>");
                    Response.Write("</tr>");

                    Response.Write("<tr align='Center'>");
                    Response.Write("<td colspan='6'> <b>");
                    Response.Write("ShiftName");
                    Response.Write("</td>");

                    Response.Write("<td colspan='6'  align='Center'> <b>");
                    Response.Write("Total Present");
                    Response.Write("</td>");
                    Response.Write("</tr>");

                    for (int i = 0; i < Shift_DS.Rows.Count; i++)
                    {
                        Response.Write("<tr align='Center'>");
                        Response.Write("<td colspan='6'>");
                        Response.Write(Shift_DS.Rows[i]["ShiftDesc"].ToString());
                        Response.Write("</td>");

                        DataTable summarycount = new DataTable();
                        //string SSQL = "";

                        //SSQL = "SELECT DISTINCT DeptName,MachineID,FirstName,TimeIN,TimeOUT,Total_Hrs1 FROM LogTime_Days ";
                        //SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
                        //SSQL = SSQL + " And Attn_Date_Str='" + Convert.ToDateTime(Date).ToString("dd/MM/yyyy") + "' ";
                        //SSQL = SSQL + " And Shift = '" + Shift_DS.Rows[i]["ShiftDesc"].ToString() + "'";

                        SSQL = " Select Count(P.MachineID)[Emp_Count] From ( ";
                        SSQL = SSQL + " Select A.MachineID,A.Present,A.Multi_IN,A.Multi_OUT,B.Division From LogTime_Days A  ";
                        SSQL = SSQL + " Inner Join Employee_Mst B on B.ExistingCode= A.ExistingCode and B.LocCode= A.LocCode and B.CompCode= A.CompCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' ";

                        if (Shift_DS.Rows[i]["ShiftDesc"].ToString() == "ALL")
                        {
                            SSQL = SSQL + " And A.Shift not in ('leave','') ";
                        }
                        else
                        {
                            SSQL = SSQL + " And A.Shift ='" + Shift_DS.Rows[i]["ShiftDesc"].ToString() + "' ";
                        }

                        SSQL = SSQL + " And Convert(date,A.Attn_Date_Str,105)= Convert(date,'" + Convert.ToDateTime(Date).ToString("dd/MM/yyyy") + "',105) ";

                        if (Punching_Type_Str == "Half Punching")
                        {
                            SSQL = SSQL + " And A.Present = '0.5'";
                        }
                        else if (Punching_Type_Str == "Absent")
                        {
                            SSQL = SSQL + " And A.Present = '0.0'";
                        }
                        else if (Punching_Type_Str == "IN One Punching")
                        {
                            SSQL = SSQL + " And (LEN(Multi_IN) = 8 or LEN(Multi_IN) = 5)";
                        }
                        else if (Punching_Type_Str == "OUT One Punching")
                        {
                            SSQL = SSQL + " And (LEN(Multi_OUT) = 8 or LEN(Multi_OUT) = 5)";
                        }
                        else if (Punching_Type_Str == "Both One Punching")
                        {
                            SSQL = SSQL + " And ((LEN(Multi_OUT) = 8 And LEN(Multi_IN) = 8) or (LEN(Multi_OUT) = 5 And LEN(Multi_IN) = 5)";
                        }
                        else if (Punching_Type_Str == "Uneven Punching")
                        {
                            SSQL = SSQL + " And len(Multi_IN) <> LEN(Multi_OUT)";
                        }

                        SSQL = SSQL + " And TimeIN!='' )P ";

                        summarycount = objdata.RptEmployeeMultipleDetails(SSQL);

                        Response.Write("<td colspan='6'>");
                        Response.Write(summarycount.Rows[0]["Emp_Count"].ToString());
                        Response.Write("</td>");

                    }

                    Response.Write("<tr>");
                    Response.Write("<td colspan='6' align='Center'> <b>");
                    Response.Write("Total Present");
                    Response.Write("</td>");

                    Response.Write("<td colspan='6'  align='Center'> <b>");
                    Response.Write(DT_Emp.Rows[0]["Emp_Count"].ToString());
                    Response.Write("</td>");
                    Response.Write("</tr>");


                    Response.Write("<tr >");
                    Response.Write("<td colspan='12'>");
                    Response.Write("</td>");
                    Response.Write("</tr>");

                    Response.Write("<tr >");
                    Response.Write("<td colspan='12'>");
                    Response.Write("</td>");
                    Response.Write("</tr>");

                    Response.Write("<tr align='Center'>");
                    Response.Write("<td colspan='12'> <b>");
                    Response.Write("Present List Department Wise Summary Details");
                    Response.Write("</td>");
                    Response.Write("</tr>");


                    Response.Write("<tr align='Center'>");
                    Response.Write("<td colspan='6'> <b> ");
                    Response.Write("Deparment Name");
                    Response.Write("</td>");

                    Response.Write("<td colspan='6'> <b>");
                    Response.Write("Total Present");
                    Response.Write("</td>");
                    Response.Write("</tr>");


                    DataTable DeptName = new DataTable();
                    DataTable DeptNamecount = new DataTable();

                    SSQL = " Select distinct P.DeptName From( ";
                    SSQL = SSQL + " Select A.DeptName,A.Present,B.Division,B.EmpLevel,B.CatName,B.SubCatName,B.SubSection_Name,A.MachineID,";
                    SSQL = SSQL + " A.FirstName,A.Multi_IN[TimeIn],A.Multi_Out[TimeOut],A.Total_Hrs1 FROM LogTime_Days A  ";
                    SSQL = SSQL + " Inner Join Employee_Mst B on B.ExistingCode= A.ExistingCode and B.LocCode= A.LocCode and B.CompCode= A.CompCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' And A.LocCode= '" + SessionLcode + "' ";

                    if (ShiftType1 == "ALL")
                    {
                        SSQL = SSQL + " And A.Shift not in ('leave','') ";
                    }
                    else
                    {
                        SSQL = SSQL + " And A.Shift ='" + ShiftType1 + "' ";
                    }

                    SSQL = SSQL + " And Convert(date,A.Attn_Date_Str,105)=Convert(date,'" + Convert.ToDateTime(Date).ToString("dd/MM/yyyy") + "',105) ";

                    if (Punching_Type_Str == "Half Punching")
                    {
                        SSQL = SSQL + " And A.Present = '0.5'";
                    }
                    else if (Punching_Type_Str == "Absent")
                    {
                        SSQL = SSQL + " And A.Present = '0.0'";
                    }
                    else if (Punching_Type_Str == "IN One Punching")
                    {
                        SSQL = SSQL + " And (LEN(Multi_IN) = 8 or LEN(Multi_IN) = 5)";
                    }
                    else if (Punching_Type_Str == "OUT One Punching")
                    {
                        SSQL = SSQL + " And (LEN(Multi_OUT) = 8 or LEN(Multi_OUT) = 5)";
                    }
                    else if (Punching_Type_Str == "Both One Punching")
                    {
                        SSQL = SSQL + " And ((LEN(Multi_OUT) = 8 And LEN(Multi_IN) = 8) or (LEN(Multi_OUT) = 5 And LEN(Multi_IN) = 5)";
                    }
                    else if (Punching_Type_Str == "Uneven Punching")
                    {
                        SSQL = SSQL + " And len(Multi_IN) <> LEN(Multi_OUT)";
                    }

                    SSQL = SSQL + " And TimeIN!='')P Order by P.DeptName ";

                    DeptName = objdata.RptEmployeeMultipleDetails(SSQL);

                    for (int j = 0; j < DeptName.Rows.Count; j++)
                    {
                        Response.Write("<tr align='Center'>");
                        Response.Write("<td colspan='6'>");
                        Response.Write(DeptName.Rows[j]["DeptName"].ToString());
                        Response.Write("</td>");

                        SSQL = " Select Count(*)[DeptCount] From(  ";
                        SSQL = SSQL + " Select A.DeptName,A.Present,B.Division,B.EmpLevel,B.CatName,B.SubCatName,B.SubSection_Name,A.MachineID,";
                        SSQL = SSQL + " A.FirstName, A.Multi_IN[TimeIn],A.Multi_Out[TimeOut], A.Total_Hrs1 FROM LogTime_Days A  ";
                        SSQL = SSQL + " Inner Join Employee_Mst B on B.ExistingCode= A.ExistingCode and B.LocCode= A.LocCode and B.CompCode= A.CompCode ";
                        SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' And A.LocCode= '" + SessionLcode + "' ";

                        if (ShiftType1 == "ALL")
                        {
                            SSQL = SSQL + " And A.Shift not in ('leave','') ";
                        }
                        else
                        {
                            SSQL = SSQL + " And A.Shift='" + ShiftType1 + "' ";
                        }

                        SSQL = SSQL + " And Convert(date,A.Attn_Date_Str,105)= Convert(date,'" + Convert.ToDateTime(Date).ToString("dd/MM/yyyy") + "',105) ";

                        if (Punching_Type_Str == "Half Punching")
                        {
                            SSQL = SSQL + " And A.Present = '0.5'";
                        }
                        else if (Punching_Type_Str == "Absent")
                        {
                            SSQL = SSQL + " And A.Present = '0.0'";
                        }
                        else if (Punching_Type_Str == "IN One Punching")
                        {
                            SSQL = SSQL + " And (LEN(Multi_IN) = 8 or LEN(Multi_IN) = 5)";
                        }
                        else if (Punching_Type_Str == "OUT One Punching")
                        {
                            SSQL = SSQL + " And (LEN(Multi_OUT) = 8 or LEN(Multi_OUT) = 5)";
                        }
                        else if (Punching_Type_Str == "Both One Punching")
                        {
                            SSQL = SSQL + " And ((LEN(Multi_OUT) = 8 And LEN(Multi_IN) = 8) or (LEN(Multi_OUT) = 5 And LEN(Multi_IN) = 5)";
                        }
                        else if (Punching_Type_Str == "Uneven Punching")
                        {
                            SSQL = SSQL + " And len(Multi_IN) <> LEN(Multi_OUT)";
                        }

                        SSQL = SSQL + " And TimeIN!='' )P Where P.DeptName='" + DeptName.Rows[j]["DeptName"].ToString() + "' ";

                        DeptNamecount = objdata.RptEmployeeMultipleDetails(SSQL);

                        Response.Write("<td colspan='6'>");
                        Response.Write(DeptNamecount.Rows[0]["DeptCount"].ToString());
                        Response.Write("</td>");
                        Response.Write("</tr>");

                    }

                    Response.Write("<tr align='Center'>");
                    Response.Write("<td colspan='6'> <b>");
                    Response.Write("TOTAl PRESENT");
                    Response.Write("</td>");

                    Response.Write("<td colspan='6' align='Center'> <b>");
                    Response.Write(DT_Emp.Rows[0]["Emp_Count"].ToString());
                    Response.Write("</td>");
                    //new

                    Response.Write("</table>");
                    Response.End();
                    Response.Clear();
                    Session.Remove("excel");
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('No Records Found');", true);
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('No Records Found');", true);
            }
        }
        catch (Exception ex)
        {

        }
    }

    private static string UTF8Decryption(string encryptpwd)
    {
        string decryptpwd = "0";
        BALDataAccess objdata_new = new BALDataAccess();

        string query = "Select * from Employee_Mst where MachineID_Encrypt='" + encryptpwd + "'";
        DataTable DT = new DataTable();
        DT = objdata_new.RptEmployeeMultipleDetails(query);
        if (DT.Rows.Count != 0)
        {
            decryptpwd = DT.Rows[0]["MachineID"].ToString();
        }
        else
        {
            query = "Select * from Employee_Mst_New_Emp where MachineID_Encrypt='" + encryptpwd + "'";
            DT = objdata_new.RptEmployeeMultipleDetails(query);
            if (DT.Rows.Count != 0)
            {
                decryptpwd = DT.Rows[0]["MachineID"].ToString();
            }
            else
            {
                decryptpwd = "0";
            }
        }

        //UTF8Encoding encodepwd = new UTF8Encoding();
        //Decoder Decode = encodepwd.GetDecoder();
        //byte[] todecode_byte = Convert.FromBase64String(encryptpwd);
        //int charCount = Decode.GetCharCount(todecode_byte, 0, todecode_byte.Length);
        //char[] decoded_char = new char[charCount];
        //Decode.GetChars(todecode_byte, 0, todecode_byte.Length, decoded_char, 0);
        //decryptpwd = new String(decoded_char);
        return decryptpwd;
    }
    public static string GetRandom(int Min, int Max)
    {
        System.Random Generator = new System.Random();

        return Generator.Next(Min, Max).ToString();


    }
    public static string UTF8Encryption_OLD(string password)
    {
        string strmsg = string.Empty;
        byte[] encode = new byte[password.Length];
        encode = Encoding.UTF8.GetBytes(password);
        strmsg = Convert.ToBase64String(encode);
        return strmsg;
    }

    public string UTF8Encryption(string mvarPlanText)
    {
        string cipherText = "";
        try
        {
            string passPhrase = "Altius";
            string saltValue = "info@altius.co.in";
            string hashAlgorithm = "SHA1";
            string initVector = "@1B2c3D4e5F6g7H8";
            int passwordIterations = 2;
            int keySize = 256;
            byte[] initVectorBytes = Encoding.ASCII.GetBytes(initVector);
            byte[] saltValueBytes = Encoding.ASCII.GetBytes(saltValue);
            byte[] plainTextBytes = Encoding.UTF8.GetBytes(mvarPlanText);
            PasswordDeriveBytes password = new PasswordDeriveBytes(passPhrase, saltValueBytes, hashAlgorithm, passwordIterations);
            byte[] keyBytes = password.GetBytes(keySize / 8);
            RijndaelManaged symmetricKey = new RijndaelManaged();
            symmetricKey.Mode = CipherMode.CBC;
            ICryptoTransform encryptor = symmetricKey.CreateEncryptor(keyBytes, initVectorBytes);
            MemoryStream memoryStream = new MemoryStream();
            CryptoStream cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write);
            cryptoStream.Write(plainTextBytes, 0, plainTextBytes.Length);
            cryptoStream.FlushFinalBlock();
            byte[] cipherTextBytes = memoryStream.ToArray();
            memoryStream.Close();
            cryptoStream.Close();
            cipherText = Convert.ToBase64String(cipherTextBytes);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

        return cipherText;
    }

    protected void Page_Unload(object sender, EventArgs e)
    {

    }

    private void Shift_Daily_Mail_Report_Sent_Function_Call_M_Unit(string Report_Date, string Report_Date1, string Search_From_Time, string Search_To_Time, string Break_From_Time, string Break_To_Time)
    {
        try
        {
            DataGrid GvExcel = new DataGrid();
            string SSQL = "";
            DataTable DT = new DataTable();

            // PM - 1

            if (ShiftType1 == "SHIFT1")
            {
                //Time Input 
                //Day   : 08:00 To 16:00 
                //Break : 11:00 To 14:30

                Search_From_Time = "07:00";
                Search_To_Time = "10:30";
                Break_From_Time = "10:59";
                Break_To_Time = "14:30";
                Break_Date = Report_Date;

            }
            else if (ShiftType1 == "SHIFT2")
            {
                //Time Input 
                //Day   : 16:00 To 00:00 
                //Break : 19:00 To 22:30

                Search_From_Time = "15:30";
                Search_To_Time = "18:30";
                Break_From_Time = "18:59";
                Break_To_Time = "22:31";
                Break_Date = Report_Date;
            }
            else if (ShiftType1 == "SHIFT3")
            {
                //Time Input 
                //Day   : 00:00 To 08:00 
                //Break : 01:30 To 04:30

                Search_From_Time = "22:30";
                Search_To_Time = "02:30";
                Break_From_Time = "01:29";
                Break_To_Time = "04:31";
                Break_Date = Report_Date1;
            }
            else if (ShiftType1 == "SHIFT4")
            {
                //Time Input 
                //Day   : 20:00 To 04:00 
                //Break : 01:30 To 03:30

                Search_From_Time = "19:30";
                Search_To_Time = "21:30";
                Break_From_Time = "01:29";
                Break_To_Time = "03:31";
                Break_Date = Report_Date1;
            }


            if (Division == "PM 1")
            {
                SSQL = " Select  B.Division[Unit],B.DeptName,B.EmpLevel[Category],B.MachineID,B.oldEmpno[OLD_EmpNo],B.FirstName[EmpName],";

                //Day IN

                SSQL = SSQL + " (Select Top (1) (Format(cast(A.TimeIN as datetime),'HH:mm tt')) from LogTime_IN A ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=A.MachineID and B.CompCode=A.CompCode and B.LocCode=A.LocCode ";
                SSQL = SSQL + " where A.Compcode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And A.MachineID=C.MachineID and ";
                SSQL = SSQL + " Convert (Datetime,TimeIN,105) >= Convert(Datetime, '" + Report_Date + " " + Search_From_Time + "',105) And ";
                SSQL = SSQL + " Convert (Datetime,TimeIN,105) <= Convert(Datetime, '" + Report_Date1 + " " + Search_To_Time + "',105)) [Day_In], ";

                //Break Out

                SSQL = SSQL + " (Select Top (1) Format(cast(A.TimeOut as datetime),'hh:mm tt') from LogTime_OUT A ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=A.MachineID and B.CompCode=A.CompCode and B.LocCode=A.LocCode ";
                SSQL = SSQL + " where A.Compcode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And A.MachineID=C.MachineID and ";
                SSQL = SSQL + " Convert (Datetime,TimeOut,105) >= Convert(Datetime, '" + Break_Date + " " + Break_From_Time + "',105) And ";
                SSQL = SSQL + " Convert (Datetime,TimeOut,105) <= Convert(Datetime, '" + Break_Date + " " + Break_To_Time + "',105)) [Break_Out], ";

                //Break IN

                SSQL = SSQL + " (Select Top (1) (Format(cast(A.TimeIN as datetime),'HH:mm tt')) from LogTime_IN A ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=A.MachineID and B.CompCode=A.CompCode and B.LocCode=A.LocCode ";
                SSQL = SSQL + " where A.Compcode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And A.MachineID=C.MachineID and ";
                SSQL = SSQL + " Convert (Datetime,TimeIN,105) >= Convert(Datetime, '" + Break_Date + " " + Break_From_Time + "',105) And ";
                SSQL = SSQL + " Convert (Datetime,TimeIN,105) <= Convert(Datetime, '" + Break_Date + " " + Break_To_Time + "',105)) [Break_IN] ";

                SSQL = SSQL + " From LogTime_IN C ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=C.MachineID and B.CompCode=C.CompCode and B.LocCode=C.LocCode ";
                SSQL = SSQL + " where C.Compcode='" + SessionCcode + "' And C.LocCode='" + SessionLcode + "' And Division='PM 1' and B.Wages<>'M1' And ";
                SSQL = SSQL + " Convert (Datetime,TimeIN,105) >= Convert(Datetime, '" + Report_Date + " " + Search_From_Time + "',105) And ";
                SSQL = SSQL + " Convert (Datetime,TimeIN,105) <= Convert(Datetime, '" + Report_Date1 + " " + Search_To_Time + "',105) ";
                SSQL = SSQL + " Order by C.TimeIN Asc,C.MachineID ";

                DT = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT.Rows.Count > 0)
                {
                    string attachment = "attachment;filename=Day_Wise_Attn_Report_On_PM_1_" + Convert.ToDateTime(DateTime.Now).ToString("mmss") + ".xls";

                    Response.Clear();
                    Response.AddHeader("content-disposition", attachment);
                    Response.ContentType = "application/ms-excel";

                    GvExcel.DataSource = DT;
                    GvExcel.DataBind();

                    GvExcel.HeaderStyle.Font.Bold = true;

                    System.IO.StringWriter stw = new System.IO.StringWriter();
                    HtmlTextWriter htextw = new HtmlTextWriter(stw);
                    GvExcel.RenderControl(htextw);

                    Response.Write("<table>");

                    Response.Write("<tr Font-Bold='true' font-Size='30' align='center'>");
                    Response.Write("<td colspan='" + Convert.ToInt32(8) + "'>");
                    Response.Write("<a style=\"font-weight:bold\">PREMIER LIMITED</a>");
                    //Response.Write("--");
                    //Response.Write("<a style=\"font-weight:bold\" > " + SessionLcode + "</a>");
                    Response.Write("</td>");
                    Response.Write("</tr>");

                    Response.Write("<tr Font-Bold='true' font-Size='30' align='center'>");
                    Response.Write("<td colspan='" + Convert.ToInt32(8) + "'>");
                    Response.Write("<a style=\"font-weight:bold\">" + SessionLcode + "</a>");
                    //Response.Write("--");
                    //Response.Write("<a style=\"font-weight:bold\" > " + SessionLcode + "</a>");
                    Response.Write("</td>");
                    Response.Write("</tr>");

                    Response.Write("<tr Font-Bold='true' align='center'>");
                    Response.Write("<td colspan='" + Convert.ToInt32(8) + "'>");
                    Response.Write("<a style=\"font-weight:bold\">Shift Report Details (PM_1) On " + Date + " - " + Report_Shift_Name + "</a>");
                    Response.Write("  ");

                    Response.Write("</td>");
                    Response.Write("</tr>");
                    Response.Write("</table>");

                    Response.Write(stw.ToString());

                    Response.Write("<table>");
                    Response.Write("<tr></tr><tr></tr><tr></tr>");
                    Response.Write("</table>");

                    Response.Write("<table border='1'>");
                    Response.Write("<tr>");
                    Response.Write("<td colspan='8'>Department Summary Report on " + Date + "</td>");
                    Response.Write("</tr>");

                    Response.Write("<tr>");
                    Response.Write("<td colspan='4'>Department_Name</td>");
                    Response.Write("<td colspan='4'>No_Of_Presents</td>");
                    Response.Write("</tr>");

                    DataTable DT_DPT = new DataTable();

                    SSQL = " Select DeptName as [Department_Name],Count(EmpNo) as [Total_Presesnt] from ( ";
                    SSQL = SSQL + "  Select B.DeptName,B.EmpNo,FORMAT(Min(A.TimeIN), 'hh:mm tt', 'en-US') as Intime from LogTime_IN A ";
                    SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.MachineID=B.MachineID ";
                    SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And B.CompCode= '" + SessionCcode + "' ";
                    SSQL = SSQL + " And B.LocCode='" + SessionLcode + "' And B.Isactive='Yes' And A.Division='PM 1' And ";
                    SSQL = SSQL + " TimeIN >='" + Convert.ToDateTime(Report_Date).ToString("yyyy/MM/dd") + " " + Search_From_Time + "' ";
                    SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Report_Date1).ToString("yyyy/MM/dd") + " " + Search_To_Time + "' ";
                    SSQL = SSQL + " Group by B.DeptName,B.EmpNo) As P group by DeptName Order by DeptName Asc ";


                    DT_DPT = objdata.RptEmployeeMultipleDetails(SSQL);

                    for (int i = 0; i < DT_DPT.Rows.Count; i++)
                    {
                        Response.Write("<tr>");
                        Response.Write("<td colspan='4'>" + DT_DPT.Rows[i]["Department_Name"].ToString() + "</td>");
                        Response.Write("<td colspan='4'>" + DT_DPT.Rows[i]["Total_Presesnt"].ToString() + "</td>");
                        Response.Write("</tr>");
                    }

                    DataTable DT_Tot_Sum = new DataTable();

                    SSQL = "Select isnull(Count(EmpNo),0) as [Total_Presesnt] from (";
                    SSQL = SSQL + " Select B.DeptName,B.EmpNo,FORMAT(Min(A.TimeIN), 'hh:mm tt', 'en-US') as Intime from LogTime_IN A";
                    SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.MachineID=B.MachineID";
                    SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And B.CompCode='" + SessionCcode + "' ";
                    SSQL = SSQL + " And B.LocCode='" + SessionLcode + "' And B.Isactive='Yes' ";
                    //SSQL = SSQL + " And B.ShiftType='" + Report_Shift_Type + "'";
                    SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Report_Date).ToString("yyyy/MM/dd") + " " + Search_From_Time + "'";
                    SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Report_Date1).ToString("yyyy/MM/dd") + " " + Search_To_Time + "'";
                    SSQL = SSQL + " Group by B.DeptName,B.EmpNo) As P";

                    DT_Tot_Sum = objdata.RptEmployeeMultipleDetails(SSQL);

                    Response.Write("<tr>");
                    Response.Write("<td colspan='4'>Shift Total</td>");
                    Response.Write("<td colspan='4'>" + DT_Tot_Sum.Rows[0]["Total_Presesnt"].ToString() + "</td>");
                    Response.Write("</tr>");

                    Response.Write("</table>");

                    Response.End();
                    Response.Clear();

                }
                else
                {
                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('No Records..');", true);
                }
            }
            else if (Division == "PM 2")

            {
                //PM - 2

                SSQL = " Select  B.Division[Unit],B.DeptName,B.EmpLevel[Category],B.MachineID,B.oldEmpno[OLD_EmpNo],B.FirstName[EmpName],";

                //Day IN

                SSQL = SSQL + " (Select Top (1) (Format(cast(A.TimeIN as datetime),'HH:mm tt')) from LogTime_IN A ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=A.MachineID and B.CompCode=A.CompCode and B.LocCode=A.LocCode ";
                SSQL = SSQL + " where A.Compcode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And A.MachineID=C.MachineID and ";
                SSQL = SSQL + " Convert (Datetime,TimeIN,105) >= Convert(Datetime, '" + Report_Date + " " + Search_From_Time + "',105) And ";
                SSQL = SSQL + " Convert (Datetime,TimeIN,105) <= Convert(Datetime, '" + Report_Date1 + " " + Search_To_Time + "',105)) [Day_In], ";

                //Break Out

                SSQL = SSQL + " (Select Top (1) Format(cast(A.TimeOut as datetime),'hh:mm tt') from LogTime_OUT A ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=A.MachineID and B.CompCode=A.CompCode and B.LocCode=A.LocCode ";
                SSQL = SSQL + " where A.Compcode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And A.MachineID=C.MachineID and ";
                SSQL = SSQL + " Convert (Datetime,TimeOut,105) >= Convert(Datetime, '" + Break_Date + " " + Break_From_Time + "',105) And ";
                SSQL = SSQL + " Convert (Datetime,TimeOut,105) <= Convert(Datetime, '" + Break_Date + " " + Break_To_Time + "',105)) [Break_Out], ";

                //Break IN

                SSQL = SSQL + " (Select Top (1) (Format(cast(A.TimeIN as datetime),'HH:mm tt')) from LogTime_IN A ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=A.MachineID and B.CompCode=A.CompCode and B.LocCode=A.LocCode ";
                SSQL = SSQL + " where A.Compcode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And A.MachineID=C.MachineID and ";
                SSQL = SSQL + " Convert (Datetime,TimeIN,105) >= Convert(Datetime, '" + Break_Date + " " + Break_From_Time + "',105) And ";
                SSQL = SSQL + " Convert (Datetime,TimeIN,105) <= Convert(Datetime, '" + Break_Date + " " + Break_To_Time + "',105)) [Break_IN] ";

                SSQL = SSQL + " From LogTime_IN C ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=C.MachineID and B.CompCode=C.CompCode and B.LocCode=C.LocCode ";
                SSQL = SSQL + " where C.Compcode='" + SessionCcode + "' And C.LocCode='" + SessionLcode + "' And Division='PM 2' and B.Wages<>'M1' And ";
                SSQL = SSQL + " Convert (Datetime,TimeIN,105) >= Convert(Datetime, '" + Report_Date + " " + Search_From_Time + "',105) And ";
                SSQL = SSQL + " Convert (Datetime,TimeIN,105) <= Convert(Datetime, '" + Report_Date1 + " " + Search_To_Time + "',105) ";
                SSQL = SSQL + " Order by C.TimeIN Asc,C.MachineID ";

                DT = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT.Rows.Count > 0)
                {
                    string attachment = "attachment;filename=Day_Wise_Attn_Report_On_PM_2_" + Convert.ToDateTime(DateTime.Now).ToString("mmss") + ".xls";

                    Response.Clear();
                    Response.AddHeader("content-disposition", attachment);
                    Response.ContentType = "application/ms-excel";

                    GvExcel.DataSource = DT;
                    GvExcel.DataBind();

                    GvExcel.HeaderStyle.Font.Bold = true;

                    System.IO.StringWriter stw = new System.IO.StringWriter();
                    HtmlTextWriter htextw = new HtmlTextWriter(stw);
                    GvExcel.RenderControl(htextw);

                    Response.Write("<table>");

                    Response.Write("<tr Font-Bold='true' font-Size='30' align='center'>");
                    Response.Write("<td colspan='" + Convert.ToInt32(8) + "'>");
                    Response.Write("<a style=\"font-weight:bold\">PREMIER LIMITED</a>");
                    //Response.Write("--");
                    //Response.Write("<a style=\"font-weight:bold\" > " + SessionLcode + "</a>");
                    Response.Write("</td>");
                    Response.Write("</tr>");

                    Response.Write("<tr Font-Bold='true' font-Size='30' align='center'>");
                    Response.Write("<td colspan='" + Convert.ToInt32(8) + "'>");
                    Response.Write("<a style=\"font-weight:bold\">" + SessionLcode + "</a>");
                    //Response.Write("--");
                    //Response.Write("<a style=\"font-weight:bold\" > " + SessionLcode + "</a>");
                    Response.Write("</td>");
                    Response.Write("</tr>");

                    Response.Write("<tr Font-Bold='true' align='center'>");
                    Response.Write("<td colspan='" + Convert.ToInt32(8) + "'>");
                    Response.Write("<a style=\"font-weight:bold\">Shift Report Details (PM_2) On " + Date + " - " + Report_Shift_Name + "</a>");
                    Response.Write("  ");

                    Response.Write("</td>");
                    Response.Write("</tr>");
                    Response.Write("</table>");

                    Response.Write(stw.ToString());

                    Response.Write("<table>");
                    Response.Write("<tr></tr><tr></tr><tr></tr>");
                    Response.Write("</table>");

                    Response.Write("<table border='1'>");
                    Response.Write("<tr>");
                    Response.Write("<td colspan='8'>Department Summary Report on " + Date + "</td>");
                    Response.Write("</tr>");

                    Response.Write("<tr>");
                    Response.Write("<td colspan='4'>Department_Name</td>");
                    Response.Write("<td colspan='4'>No_Of_Presents</td>");
                    Response.Write("</tr>");

                    DataTable DT_DPT = new DataTable();

                    SSQL = " Select DeptName as [Department_Name],Count(EmpNo) as [Total_Presesnt] from ( ";
                    SSQL = SSQL + "  Select B.DeptName,B.EmpNo,FORMAT(Min(A.TimeIN), 'hh:mm tt', 'en-US') as Intime from LogTime_IN A ";
                    SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.MachineID=B.MachineID ";
                    SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And B.CompCode= '" + SessionCcode + "' ";
                    SSQL = SSQL + " And B.LocCode='" + SessionLcode + "' And B.Isactive='Yes' And A.Division='PM 2' And ";
                    SSQL = SSQL + " TimeIN >='" + Convert.ToDateTime(Report_Date).ToString("yyyy/MM/dd") + " " + Search_From_Time + "' ";
                    SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Report_Date1).ToString("yyyy/MM/dd") + " " + Search_To_Time + "' ";
                    SSQL = SSQL + " Group by B.DeptName,B.EmpNo) As P group by DeptName Order by DeptName Asc ";


                    DT_DPT = objdata.RptEmployeeMultipleDetails(SSQL);

                    for (int i = 0; i < DT_DPT.Rows.Count; i++)
                    {
                        Response.Write("<tr>");
                        Response.Write("<td colspan='4'>" + DT_DPT.Rows[i]["Department_Name"].ToString() + "</td>");
                        Response.Write("<td colspan='4'>" + DT_DPT.Rows[i]["Total_Presesnt"].ToString() + "</td>");
                        Response.Write("</tr>");
                    }

                    DataTable DT_Tot_Sum = new DataTable();

                    SSQL = "Select isnull(Count(EmpNo),0) as [Total_Presesnt] from (";
                    SSQL = SSQL + " Select B.DeptName,B.EmpNo,FORMAT(Min(A.TimeIN), 'hh:mm tt', 'en-US') as Intime from LogTime_IN A";
                    SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.MachineID=B.MachineID";
                    SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And B.CompCode='" + SessionCcode + "' ";
                    SSQL = SSQL + " And B.LocCode='" + SessionLcode + "' And B.Isactive='Yes' And A.Division='PM 2' ";
                    //SSQL = SSQL + " And B.ShiftType='" + Report_Shift_Type + "'";
                    SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Report_Date).ToString("yyyy/MM/dd") + " " + Search_From_Time + "'";
                    SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Report_Date1).ToString("yyyy/MM/dd") + " " + Search_To_Time + "'";
                    SSQL = SSQL + " Group by B.DeptName,B.EmpNo) As P";

                    DT_Tot_Sum = objdata.RptEmployeeMultipleDetails(SSQL);

                    Response.Write("<tr>");
                    Response.Write("<td colspan='4'>Shift Total</td>");
                    Response.Write("<td colspan='4'>" + DT_Tot_Sum.Rows[0]["Total_Presesnt"].ToString() + "</td>");
                    Response.Write("</tr>");

                    Response.Write("</table>");

                    Response.End();
                    Response.Clear();

                }

                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('No Records..');", true);
                }
            }
        }
        catch (Exception ex)
        {

        }
    }

    private void Shift_Daily_Mail_Report_Sent_Function_Call(string Report_Date, string Report_Date1, string Search_From_Time, string Search_To_Time, string Break_From_Time, string Break_To_Time)
    {
        try
        {
            DataGrid GvExcel = new DataGrid();

            string SSQL = "";
            DataTable DT = new DataTable();

            if (SessionLcode == "PRECOT - A")
            {
                if (Report_Shift_Name == "SHIFT1")
                {
                    //Time Input 
                    //Day   : 08:00 To 16:30 
                    //Break : 11:00 To 14:00

                    Search_From_Time = "07:00";
                    Search_To_Time = "10:00";
                    Break_From_Time = "10:59";
                    Break_To_Time = "14:01";
                    Break_Date = Report_Date;


                }
                else if (Report_Shift_Name == "SHIFT2")
                {
                    //Time Input 
                    //Day   : 16:30 To 01:00 
                    //Break : 19:00 To 22:30

                    Search_From_Time = "16:00";
                    Search_To_Time = "18:00";
                    Break_From_Time = "18:59";
                    Break_To_Time = "22:31";
                    Break_Date = Report_Date;

                }
                else if (Report_Shift_Name == "SHIFT3")
                {
                    //Time Input 
                    //Day   : 01:00 To 08:00 
                    //Break : 19:00 To 22:30

                    Report_Date = Report_Date1;

                    Search_From_Time = "00:30";
                    Search_To_Time = "02:15";
                    Break_From_Time = "02:59";
                    Break_To_Time = "06:31";
                    Break_Date = Report_Date;
                }
            }
            else if (SessionLcode == "PRECOT - B")
            {
                if (Report_Shift_Name == "SHIFT1")
                {
                    //Time Input 
                    //Day   : 08:00 To 16:30 
                    //Break : 11:00 To 14:00

                    Search_From_Time = "07:00";
                    Search_To_Time = "10:00";
                    Break_From_Time = "10:59";
                    Break_To_Time = "14:01";
                    Break_Date = Report_Date;

                }
                else if (Report_Shift_Name == "SHIFT2")
                {
                    //Time Input 
                    //Day   : 16:30 To 01:00 
                    //Break : 19:00 To 22:00

                    Search_From_Time = "16:00";
                    Search_To_Time = "18:00";
                    Break_From_Time = "18:59";
                    Break_To_Time = "22:01";
                    Break_Date = Report_Date;
                }
                else if (Report_Shift_Name == "SHIFT3")
                {
                    //Time Input 
                    //Day   : 01:00 To 08:00 
                    //Break : 03:00 To 06:00

                    Report_Date = Report_Date1;

                    Search_From_Time = "00:30";
                    Search_To_Time = "02:15";
                    Break_From_Time = "02:59";
                    Break_To_Time = "06:01";
                    Break_Date = Report_Date;
                }
            }
            else if (SessionLcode == "PRECOT - C" || SessionLcode == "PRECOT - D")
            {
                if (Report_Shift_Name == "SHIFT1")
                {
                    //Time Input 
                    //Day   : 08:00 To 16:30 
                    //Break : 11:00 To 13:30

                    Search_From_Time = "07:00";
                    Search_To_Time = "10:00";
                    Break_From_Time = "10:59";
                    Break_To_Time = "13:01";
                    Break_Date = Report_Date;
                }
                else if (Report_Shift_Name == "SHIFT2")
                {
                    //Time Input 
                    //Day   : 16:30 To 01:00 
                    //Break : 19:00 To 21:30

                    Search_From_Time = "16:00";
                    Search_To_Time = "18:00";
                    Break_From_Time = "18:59";
                    Break_To_Time = "21:31";
                    Break_Date = Report_Date;
                }
                else if (Report_Shift_Name == "SHIFT3")
                {
                    //Report_Date = Report_Date1;

                    //Time Input 
                    //Day   : 01:00 To 08:00 
                    //Break : 03:00 To 05:30

                    Search_From_Time = "23:59";
                    Search_To_Time = "02:15";
                    Break_From_Time = "02:59";
                    Break_To_Time = "05:31";
                    Break_Date = Report_Date1;
                }
            }
            else if (SessionLcode == "PRECOT - K")
            {
                if (Report_Shift_Name == "SHIFT1")
                {
                    //Time Input 
                    //Day   : 06:00 To 14:00 
                    //Break : 08:00 To 09:30

                    Search_From_Time = "05:10";
                    Search_To_Time = "07:30";
                    Break_From_Time = "07:59";
                    Break_To_Time = "09:31";
                    Break_Date = Report_Date;
                }
                else if (Report_Shift_Name == "SHIFT2")
                {
                    //Time Input 
                    //Day   : 14:00 To 22:00 
                    //Break : 19:30 To 21:30

                    Search_From_Time = "13:30";
                    Search_To_Time = "15:30";
                    Break_From_Time = "19:29";
                    Break_To_Time = "21:31";
                    Break_Date = Report_Date;
                }
                else if (Report_Shift_Name == "SHIFT3")
                {
                    //Time Input 
                    //Day   : 22:00 To 06:00 
                    //Break : 00:01 To 02:00

                    //Report_Date = Report_Date1;

                    Search_From_Time = "21:30";
                    Search_To_Time = "23:30";
                    Break_From_Time = "00:01";
                    Break_To_Time = "02:01";
                    Break_Date = Report_Date;
                }
            }

            string FromDate = Convert.ToDateTime(Report_Date).ToShortDateString();
            string ToDate = Convert.ToDateTime(Report_Date1).ToShortDateString();

            if (SessionLcode == "PRECOT - A")
            {
                SSQL = " Select  B.Division[Unit],B.Wages[Category],B.DeptName,B.SubSection_Name[EmpLevel],B.MachineID,B.oldEmpno[OLD_EmpNo],B.FirstName[EmpName],";
            }
            else
            {
                SSQL = " Select  B.Division[Unit],B.Wages[Category],B.DeptName,B.EmpLevel[EmpLevel],B.MachineID,B.oldEmpno[OLD_EmpNo],B.FirstName[EmpName],";
            }
            //Day IN

            SSQL = SSQL + " (Select Top (1) (Format(cast(A.TimeIN as datetime),'HH:mm tt')) from LogTime_IN A ";
            SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=A.MachineID and B.CompCode=A.CompCode and B.LocCode=A.LocCode ";
            SSQL = SSQL + " where A.Compcode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And A.MachineID=C.MachineID and ";
            SSQL = SSQL + " Convert (Datetime,TimeIN,105) >= Convert(Datetime, '" + FromDate + " " + Search_From_Time + "',105) And ";
            SSQL = SSQL + " Convert (Datetime,TimeIN,105) <= Convert(Datetime, '" + ToDate + " " + Search_To_Time + "',105)) [Day_In], ";

            //Break Out

            SSQL = SSQL + " (Select Top (1) Format(cast(A.TimeOut as datetime),'hh:mm tt') from LogTime_OUT A ";
            SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=A.MachineID and B.CompCode=A.CompCode and B.LocCode=A.LocCode ";
            SSQL = SSQL + " where A.Compcode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And A.MachineID=C.MachineID and ";
            SSQL = SSQL + " Convert (Datetime,TimeOut,105) >= Convert(Datetime, '" + Break_Date + " " + Break_From_Time + "',105) And ";
            SSQL = SSQL + " Convert (Datetime,TimeOut,105) <= Convert(Datetime, '" + Break_Date + " " + Break_To_Time + "',105)) [Break_Out], ";

            //Break IN

            SSQL = SSQL + " (Select Top (1) (Format(cast(A.TimeIN as datetime),'HH:mm tt')) from LogTime_IN A ";
            SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=A.MachineID and B.CompCode=A.CompCode and B.LocCode=A.LocCode ";
            SSQL = SSQL + " where A.Compcode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And A.MachineID=C.MachineID and ";
            SSQL = SSQL + " Convert (Datetime,TimeIN,105) >= Convert(Datetime, '" + Break_Date + " " + Break_From_Time + "',105) And ";
            SSQL = SSQL + " Convert (Datetime,TimeIN,105) <= Convert(Datetime, '" + Break_Date + " " + Break_To_Time + "',105)) [Break_IN] ";

            SSQL = SSQL + " From LogTime_IN C ";
            SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=C.MachineID and B.CompCode=C.CompCode and B.LocCode=C.LocCode ";
            SSQL = SSQL + " where C.Compcode='" + SessionCcode + "' And C.LocCode='" + SessionLcode + "' And ";
            SSQL = SSQL + " Convert (Datetime,TimeIN,105) >= Convert(Datetime, '" + FromDate + " " + Search_From_Time + "',105) And ";
            SSQL = SSQL + " Convert (Datetime,TimeIN,105) <= Convert(Datetime, '" + ToDate + " " + Search_To_Time + "',105) ";

            //SSQL = SSQL + " And B.MachineID='23000104' ";

            SSQL = SSQL + " Order by B.Division,B.Wages,B.DeptName,B.MachineID";

            DT = objdata.RptEmployeeMultipleDetails(SSQL);


            if (DT.Rows.Count > 0)
            {
                string attachment = "attachment;filename=Day_Wise_Attn_Auto_Mail_Report_On_" + Convert.ToDateTime(DateTime.Now).ToString("mmss") + ".xls";

                Response.Clear();
                Response.AddHeader("content-disposition", attachment);
                Response.ContentType = "application/ms-excel";

                GvExcel.DataSource = DT;
                GvExcel.DataBind();

                GvExcel.HeaderStyle.Font.Bold = true;

                System.IO.StringWriter stw = new System.IO.StringWriter();
                HtmlTextWriter htextw = new HtmlTextWriter(stw);
                GvExcel.RenderControl(htextw);

                Response.Write("<table>");

                Response.Write("<tr Font-Bold='true' font-Size='30' align='center'>");
                Response.Write("<td colspan='" + Convert.ToInt32(8) + "'>");
                Response.Write("<a style=\"font-weight:bold\">PREMIER LIMITED</a>");
                //Response.Write("--");
                //Response.Write("<a style=\"font-weight:bold\" > " + SessionLcode + "</a>");
                Response.Write("</td>");
                Response.Write("</tr>");

                Response.Write("<tr Font-Bold='true' font-Size='30' align='center'>");
                Response.Write("<td colspan='" + Convert.ToInt32(8) + "'>");
                Response.Write("<a style=\"font-weight:bold\">" + SessionLcode + "</a>");
                //Response.Write("--");
                //Response.Write("<a style=\"font-weight:bold\" > " + SessionLcode + "</a>");
                Response.Write("</td>");
                Response.Write("</tr>");

                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='" + Convert.ToInt32(8) + "'>");
                Response.Write("<a style=\"font-weight:bold\">Day Attendence Report On " + Date + " - " + Report_Shift_Name + "</a>");
                Response.Write("  ");

                Response.Write("</td>");
                Response.Write("</tr>");
                Response.Write("</table>");

                Response.Write(stw.ToString());

                Response.Write("<table>");
                Response.Write("<tr></tr><tr></tr><tr></tr>");
                Response.Write("</table>");

                Response.Write("<table border='1'>");
                Response.Write("<tr>");
                Response.Write("<td colspan='8'>Department Summary Report on " + Date + "</td>");
                Response.Write("</tr>");

                Response.Write("<tr>");
                Response.Write("<td colspan='4'>Department_Name</td>");
                Response.Write("<td colspan='4'>No_Of_Presents</td>");
                Response.Write("</tr>");

                DataTable DT_DPT = new DataTable();

                SSQL = " Select DeptName as [Department_Name],Count(EmpNo) as [Total_Presesnt] from ( ";
                SSQL = SSQL + "  Select B.DeptName,B.EmpNo,FORMAT(Min(A.TimeIN), 'hh:mm tt', 'en-US') as Intime from LogTime_IN A ";
                SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.MachineID=B.MachineID ";
                SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And B.CompCode= '" + SessionCcode + "' ";
                SSQL = SSQL + " And B.LocCode='" + SessionLcode + "' And B.Isactive='Yes' And ";
                SSQL = SSQL + " TimeIN >='" + Convert.ToDateTime(Report_Date).ToString("yyyy/MM/dd") + " " + Search_From_Time + "' ";
                SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Report_Date1).ToString("yyyy/MM/dd") + " " + Search_To_Time + "' ";
                SSQL = SSQL + " Group by B.DeptName,B.EmpNo) As P group by DeptName Order by DeptName Asc ";


                DT_DPT = objdata.RptEmployeeMultipleDetails(SSQL);

                for (int i = 0; i < DT_DPT.Rows.Count; i++)
                {
                    Response.Write("<tr>");
                    Response.Write("<td colspan='4'>" + DT_DPT.Rows[i]["Department_Name"].ToString() + "</td>");
                    Response.Write("<td colspan='4'>" + DT_DPT.Rows[i]["Total_Presesnt"].ToString() + "</td>");
                    Response.Write("</tr>");
                }

                DataTable DT_Tot_Sum = new DataTable();

                SSQL = "Select isnull(Count(EmpNo),0) as [Total_Presesnt] from (";
                SSQL = SSQL + " Select B.DeptName,B.EmpNo,FORMAT(Min(A.TimeIN), 'hh:mm tt', 'en-US') as Intime from LogTime_IN A";
                SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.MachineID=B.MachineID";
                SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And B.CompCode='" + SessionCcode + "' ";
                SSQL = SSQL + " And B.LocCode='" + SessionLcode + "' And B.Isactive='Yes' ";
                //SSQL = SSQL + " And B.ShiftType='" + Report_Shift_Type + "'";
                SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Report_Date).ToString("yyyy/MM/dd") + " " + Search_From_Time + "'";
                SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Report_Date1).ToString("yyyy/MM/dd") + " " + Search_To_Time + "'";
                SSQL = SSQL + " Group by B.DeptName,B.EmpNo) As P";

                DT_Tot_Sum = objdata.RptEmployeeMultipleDetails(SSQL);

                Response.Write("<tr>");
                Response.Write("<td colspan='4'>Shift Total</td>");
                Response.Write("<td colspan='4'>" + DT_Tot_Sum.Rows[0]["Total_Presesnt"].ToString() + "</td>");
                Response.Write("</tr>");

                Response.Write("</table>");

                Response.End();
                Response.Clear();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('No Records..');", true);
            }

        }
        catch (Exception ex)
        {

        }
    }

    private void Shift_Daily_Mail_Report_Sent_Function_Call_Single_Punching(string Report_Date, string Report_Date1, string Search_From_Time, string Search_To_Time)
    {
        try
        {
            DataGrid GvExcel = new DataGrid();

            string SSQL = "";
            DataTable DT = new DataTable();

            if (SessionLcode == "PRECOT - A")
            {
                if (Report_Shift_Name == "SHIFT1")
                {
                    //Time Input 
                    //Day   : 08:00 To 16:30 
                    //Break : 11:00 To 14:00

                    Search_From_Time = "07:00";
                    Search_To_Time = "10:00";
                    //Break_From_Time = "10:59";
                    //Break_To_Time = "14:01";
                    Break_Date = Report_Date;


                }
                else if (Report_Shift_Name == "SHIFT2")
                {
                    //Time Input 
                    //Day   : 16:30 To 01:00 
                    //Break : 19:00 To 22:30

                    Search_From_Time = "16:00";
                    Search_To_Time = "18:00";
                    //Break_From_Time = "18:59";
                    //Break_To_Time = "22:31";
                    Break_Date = Report_Date;

                }
                else if (Report_Shift_Name == "SHIFT3")
                {
                    //Time Input 
                    //Day   : 01:00 To 08:00 
                    //Break : 19:00 To 22:30

                    Report_Date = Report_Date1;

                    Search_From_Time = "00:30";
                    Search_To_Time = "02:15";
                    //Break_From_Time = "02:59";
                    //Break_To_Time = "06:31";
                    Break_Date = Report_Date;
                }
            }
            else if (SessionLcode == "PRECOT - B")
            {
                if (Report_Shift_Name == "SHIFT1")
                {
                    //Time Input 
                    //Day   : 08:00 To 16:30 
                    //Break : 11:00 To 14:00

                    Search_From_Time = "07:00";
                    Search_To_Time = "10:00";
                    //Break_From_Time = "10:59";
                    //Break_To_Time = "14:01";
                    Break_Date = Report_Date;

                }
                else if (Report_Shift_Name == "SHIFT2")
                {
                    //Time Input 
                    //Day   : 16:30 To 01:00 
                    //Break : 19:00 To 22:00

                    Search_From_Time = "16:00";
                    Search_To_Time = "18:00";
                    //Break_From_Time = "18:59";
                    //Break_To_Time = "22:01";
                    Break_Date = Report_Date;
                }
                else if (Report_Shift_Name == "SHIFT3")
                {
                    //Time Input 
                    //Day   : 01:00 To 08:00 
                    //Break : 03:00 To 06:00

                    Report_Date = Report_Date1;

                    Search_From_Time = "00:30";
                    Search_To_Time = "02:15";
                    //Break_From_Time = "02:59";
                    //Break_To_Time = "06:01";
                    Break_Date = Report_Date;
                }
            }
            else if (SessionLcode == "PRECOT - C" || SessionLcode == "PRECOT - D")
            {
                if (Report_Shift_Name == "SHIFT1")
                {
                    //Time Input 
                    //Day   : 08:00 To 16:30 
                    //Break : 11:00 To 13:30

                    Search_From_Time = "07:00";
                    Search_To_Time = "10:00";
                    //Break_From_Time = "10:59";
                    //Break_To_Time = "13:01";
                    Break_Date = Report_Date;
                }
                else if (Report_Shift_Name == "SHIFT2")
                {
                    //Time Input 
                    //Day   : 16:30 To 01:00 
                    //Break : 19:00 To 21:30

                    Search_From_Time = "16:00";
                    Search_To_Time = "18:00";
                    //Break_From_Time = "18:59";
                    //Break_To_Time = "21:31";
                    Break_Date = Report_Date;
                }
                else if (Report_Shift_Name == "SHIFT3")
                {
                    //Report_Date = Report_Date1;

                    //Time Input 
                    //Day   : 01:00 To 08:00 
                    //Break : 03:00 To 05:30

                    Search_From_Time = "23:59";
                    Search_To_Time = "02:15";
                    //Break_From_Time = "02:59";
                    //Break_To_Time = "05:31";
                    Break_Date = Report_Date1;
                }
            }
            else if (SessionLcode == "PRECOT - K")
            {
                if (Report_Shift_Name == "SHIFT1")
                {
                    //Time Input 
                    //Day   : 06:00 To 14:00 
                    //Break : 08:00 To 09:30

                    Search_From_Time = "05:10";
                    Search_To_Time = "07:30";
                    //Break_From_Time = "07:59";
                    //Break_To_Time = "09:31";
                    Break_Date = Report_Date;
                }
                else if (Report_Shift_Name == "SHIFT2")
                {
                    //Time Input 
                    //Day   : 14:00 To 22:00 
                    //Break : 19:30 To 21:30

                    Search_From_Time = "13:30";
                    Search_To_Time = "15:30";
                    //Break_From_Time = "19:29";
                    //Break_To_Time = "21:31";
                    Break_Date = Report_Date;
                }
                else if (Report_Shift_Name == "SHIFT3")
                {
                    //Time Input 
                    //Day   : 22:00 To 06:00 
                    //Break : 00:01 To 02:00

                    //Report_Date = Report_Date1;

                    Search_From_Time = "21:30";
                    Search_To_Time = "23:30";
                    //Break_From_Time = "00:01";
                    //Break_To_Time = "02:01";
                    Break_Date = Report_Date;
                }
            }

            if (SessionLcode == "PRECOT - A")
            {
                SSQL = "Select B.Division as Unit,B.DeptName,B.SubSection_Name as WorkLoad,B.Wages as Category,B.EmpNo,B.oldEmpno as OLD_EmpNo,B.FirstName as EmpName,";
                SSQL = SSQL + " FORMAT(Min(A.TimeIN), 'hh:mm tt', 'en-US') as Intime from LogTime_IN A";
                SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.MachineID=B.MachineID";
                SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And B.CompCode='" + SessionCcode + "' And B.LocCode='" + SessionLcode + "'";
                //SSQL = SSQL + " And B.ShiftType='" + Report_Shift_Type + "'";
                SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Report_Date).ToString("yyyy/MM/dd") + " " + Search_From_Time + "'";
                SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Report_Date1).ToString("yyyy/MM/dd") + " " + Search_To_Time + "'";
                SSQL = SSQL + " Group by B.Division,B.DeptName,B.SubSection_Name,B.Wages,B.EmpNo,B.oldEmpno,B.FirstName";
                SSQL = SSQL + " Order by B.Division,B.DeptName,cast(B.EmpNo as decimal(18,0)) Asc";
            }
            else
            {
                SSQL = "Select B.Division as Unit,B.DeptName,B.EmpLevel as WorkLoad,B.Wages as Category,B.EmpNo,B.oldEmpno as OLD_EmpNo,B.FirstName as EmpName,";
                SSQL = SSQL + " FORMAT(Min(A.TimeIN), 'hh:mm tt', 'en-US') as Intime from LogTime_IN A";
                SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.MachineID=B.MachineID";
                SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And B.CompCode='" + SessionCcode + "' And B.LocCode='" + SessionLcode + "'";
                //SSQL = SSQL + " And B.ShiftType='" + Report_Shift_Type + "'";
                SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Report_Date).ToString("yyyy/MM/dd") + " " + Search_From_Time + "'";
                SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Report_Date1).ToString("yyyy/MM/dd") + " " + Search_To_Time + "'";
                SSQL = SSQL + " Group by B.Division,B.DeptName,B.EmpLevel,B.Wages,B.EmpNo,B.oldEmpno,B.FirstName";
                SSQL = SSQL + " Order by B.Division,B.DeptName,cast(B.EmpNo as decimal(18,0)) Asc";
            }

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT.Rows.Count > 0)
            {
                string attachment = "attachment;filename=Day_Wise_Attn_Auto_Mail_Report_On_" + Convert.ToDateTime(DateTime.Now).ToString("mmss") + ".xls";

                Response.Clear();
                Response.AddHeader("content-disposition", attachment);
                Response.ContentType = "application/ms-excel";

                GvExcel.DataSource = DT;
                GvExcel.DataBind();

                GvExcel.HeaderStyle.Font.Bold = true;

                System.IO.StringWriter stw = new System.IO.StringWriter();
                HtmlTextWriter htextw = new HtmlTextWriter(stw);
                GvExcel.RenderControl(htextw);

                Response.Write("<table>");

                Response.Write("<tr Font-Bold='true' font-Size='30' align='center'>");
                Response.Write("<td colspan='" + Convert.ToInt32(8) + "'>");
                Response.Write("<a style=\"font-weight:bold\">PREMIER LIMITED</a>");
                //Response.Write("--");
                //Response.Write("<a style=\"font-weight:bold\" > " + SessionLcode + "</a>");
                Response.Write("</td>");
                Response.Write("</tr>");

                Response.Write("<tr Font-Bold='true' font-Size='30' align='center'>");
                Response.Write("<td colspan='" + Convert.ToInt32(8) + "'>");
                Response.Write("<a style=\"font-weight:bold\">" + SessionLcode + "</a>");
                //Response.Write("--");
                //Response.Write("<a style=\"font-weight:bold\" > " + SessionLcode + "</a>");
                Response.Write("</td>");
                Response.Write("</tr>");

                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='" + Convert.ToInt32(8) + "'>");
                Response.Write("<a style=\"font-weight:bold\">Day Attendence Report On " + Date + " - " + Report_Shift_Name + "</a>");
                Response.Write("  ");

                Response.Write("</td>");
                Response.Write("</tr>");
                Response.Write("</table>");

                Response.Write(stw.ToString());

                Response.Write("<table>");
                Response.Write("<tr></tr><tr></tr><tr></tr>");
                Response.Write("</table>");

                Response.Write("<table border='1'>");
                Response.Write("<tr>");
                Response.Write("<td colspan='8'>Department Summary Report on " + Date + "</td>");
                Response.Write("</tr>");

                Response.Write("<tr>");
                Response.Write("<td colspan='4'>Department_Name</td>");
                Response.Write("<td colspan='4'>No_Of_Presents</td>");
                Response.Write("</tr>");

                DataTable DT_DPT = new DataTable();

                SSQL = " Select DeptName as [Department_Name],Count(EmpNo) as [Total_Presesnt] from ( ";
                SSQL = SSQL + "  Select B.DeptName,B.EmpNo,FORMAT(Min(A.TimeIN), 'hh:mm tt', 'en-US') as Intime from LogTime_IN A ";
                SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.MachineID=B.MachineID ";
                SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And B.CompCode= '" + SessionCcode + "' ";
                SSQL = SSQL + " And B.LocCode='" + SessionLcode + "' And B.Isactive='Yes' And ";
                SSQL = SSQL + " TimeIN >='" + Convert.ToDateTime(Report_Date).ToString("yyyy/MM/dd") + " " + Search_From_Time + "' ";
                SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Report_Date1).ToString("yyyy/MM/dd") + " " + Search_To_Time + "' ";
                SSQL = SSQL + " Group by B.DeptName,B.EmpNo) As P group by DeptName Order by DeptName Asc ";


                DT_DPT = objdata.RptEmployeeMultipleDetails(SSQL);

                for (int i = 0; i < DT_DPT.Rows.Count; i++)
                {
                    Response.Write("<tr>");
                    Response.Write("<td colspan='4'>" + DT_DPT.Rows[i]["Department_Name"].ToString() + "</td>");
                    Response.Write("<td colspan='4'>" + DT_DPT.Rows[i]["Total_Presesnt"].ToString() + "</td>");
                    Response.Write("</tr>");
                }

                DataTable DT_Tot_Sum = new DataTable();

                SSQL = "Select isnull(Count(EmpNo),0) as [Total_Presesnt] from (";
                SSQL = SSQL + " Select B.DeptName,B.EmpNo,FORMAT(Min(A.TimeIN), 'hh:mm tt', 'en-US') as Intime from LogTime_IN A";
                SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.MachineID=B.MachineID";
                SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And B.CompCode='" + SessionCcode + "' ";
                SSQL = SSQL + " And B.LocCode='" + SessionLcode + "' And B.Isactive='Yes' ";
                //SSQL = SSQL + " And B.ShiftType='" + Report_Shift_Type + "'";
                SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Report_Date).ToString("yyyy/MM/dd") + " " + Search_From_Time + "'";
                SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Report_Date1).ToString("yyyy/MM/dd") + " " + Search_To_Time + "'";
                SSQL = SSQL + " Group by B.DeptName,B.EmpNo) As P";

                DT_Tot_Sum = objdata.RptEmployeeMultipleDetails(SSQL);

                Response.Write("<tr>");
                Response.Write("<td colspan='4'>Shift Total</td>");
                Response.Write("<td colspan='4'>" + DT_Tot_Sum.Rows[0]["Total_Presesnt"].ToString() + "</td>");
                Response.Write("</tr>");

                Response.Write("</table>");

                Response.End();
                Response.Clear();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('No Records..');", true);
            }
        }
        catch (Exception ex)
        {
            //txtMail_error.Text = ex.Message.ToString();
        }
    }

    private void Shift_Daily_Mail_Report_Sent_Function_Call_M_Unit_Single_Punching(string Report_Date, string Report_Date1, string Search_From_Time, string Search_To_Time)
    {
        try
        {
            DataGrid GvExcel = new DataGrid();
            string SSQL = "";
            DataTable DT = new DataTable();

            // PM - 1

            if (Report_Shift_Name == "SHIFT1")
            {
                //Time Input 
                //Day   : 08:00 To 16:00 
                //Break : 11:00 To 14:30

                Search_From_Time = "07:00";
                Search_To_Time = "10:30";
                //Break_From_Time = "10:59";
                //Break_To_Time = "14:30";
                Break_Date = Report_Date;

            }
            else if (Report_Shift_Name == "SHIFT2")
            {
                //Time Input 
                //Day   : 16:00 To 00:00 
                //Break : 19:00 To 22:30

                Search_From_Time = "15:30";
                Search_To_Time = "18:30";
                //Break_From_Time = "18:59";
                //Break_To_Time = "22:31";
                Break_Date = Report_Date;
            }
            else if (Report_Shift_Name == "SHIFT3")
            {
                //Time Input 
                //Day   : 00:00 To 08:00 
                //Break : 01:30 To 04:30

                Search_From_Time = "22:30";
                Search_To_Time = "02:30";
                //Break_From_Time = "01:29";
                //Break_To_Time = "04:31";
                Break_Date = Report_Date1;
            }
            else if (Report_Shift_Name == "SHIFT4")
            {
                //Time Input 
                //Day   : 20:00 To 04:00 
                //Break : 01:30 To 03:30

                Search_From_Time = "19:30";
                Search_To_Time = "21:30";
                //Break_From_Time = "01:29";
                //Break_To_Time = "03:31";
                Break_Date = Report_Date1;
            }

            if (Division == "PM 1")
            {
                // PM - 1
                SSQL = "Select B.Division as Unit,B.DeptName,B.EmpLevel as WorkLoad,B.Wages as Category,B.EmpNo,B.oldEmpno as OLD_EmpNo,B.FirstName as EmpName,";
                SSQL = SSQL + " FORMAT(Min(A.TimeIN), 'hh:mm tt', 'en-US') as Intime from LogTime_IN A";
                SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.MachineID=B.MachineID";
                SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And B.CompCode='" + SessionCcode + "' ";
                SSQL = SSQL + " And B.LocCode='" + SessionLcode + "' and B.Division='PM 1' and B.Wages<>'M1' ";
                //SSQL = SSQL + " And B.ShiftType='" + Report_Shift_Type + "'";
                SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Report_Date).ToString("yyyy/MM/dd") + " " + Search_From_Time + "'";
                SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Report_Date1).ToString("yyyy/MM/dd") + " " + Search_To_Time + "'";
                SSQL = SSQL + " Group by B.Division,B.DeptName,B.EmpLevel,B.Wages,B.EmpNo,B.oldEmpno,B.FirstName";
                SSQL = SSQL + " Order by B.Division,B.DeptName,cast(B.EmpNo as decimal(18,0)) Asc";

                DT = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT.Rows.Count > 0)
                {
                    string attachment = "attachment;filename=Day_Wise_Attn_Auto_Mail_Report_PM_1_On_" + Convert.ToDateTime(DateTime.Now).ToString("mmss") + ".xls";

                    Response.Clear();
                    Response.AddHeader("content-disposition", attachment);
                    Response.ContentType = "application/ms-excel";

                    GvExcel.DataSource = DT;
                    GvExcel.DataBind();

                    GvExcel.HeaderStyle.Font.Bold = true;

                    System.IO.StringWriter stw = new System.IO.StringWriter();
                    HtmlTextWriter htextw = new HtmlTextWriter(stw);
                    GvExcel.RenderControl(htextw);

                    Response.Write("<table>");

                    Response.Write("<tr Font-Bold='true' font-Size='30' align='center'>");
                    Response.Write("<td colspan='" + Convert.ToInt32(8) + "'>");
                    Response.Write("<a style=\"font-weight:bold\">PREMIER LIMITED</a>");
                    //Response.Write("--");
                    //Response.Write("<a style=\"font-weight:bold\" > " + SessionLcode + "</a>");
                    Response.Write("</td>");
                    Response.Write("</tr>");

                    Response.Write("<tr Font-Bold='true' font-Size='30' align='center'>");
                    Response.Write("<td colspan='" + Convert.ToInt32(8) + "'>");
                    Response.Write("<a style=\"font-weight:bold\">" + SessionLcode + "</a>");
                    //Response.Write("--");
                    //Response.Write("<a style=\"font-weight:bold\" > " + SessionLcode + "</a>");
                    Response.Write("</td>");
                    Response.Write("</tr>");

                    Response.Write("<tr Font-Bold='true' align='center'>");
                    Response.Write("<td colspan='" + Convert.ToInt32(8) + "'>");
                    Response.Write("<a style=\"font-weight:bold\">Day Attendence Report(PM-1) On " + Date + " - " + Report_Shift_Name + "</a>");
                    Response.Write("  ");

                    Response.Write("</td>");
                    Response.Write("</tr>");
                    Response.Write("</table>");

                    Response.Write(stw.ToString());

                    Response.Write("<table>");
                    Response.Write("<tr></tr><tr></tr><tr></tr>");
                    Response.Write("</table>");

                    Response.Write("<table border='1'>");
                    Response.Write("<tr>");
                    Response.Write("<td colspan='8'>Department Summary Report on " + Date + "</td>");
                    Response.Write("</tr>");

                    Response.Write("<tr>");
                    Response.Write("<td colspan='4'>Department_Name</td>");
                    Response.Write("<td colspan='4'>No_Of_Presents</td>");
                    Response.Write("</tr>");

                    DataTable DT_DPT = new DataTable();

                    SSQL = " Select DeptName as [Department_Name],Count(EmpNo) as [Total_Presesnt] from ( ";
                    SSQL = SSQL + "  Select B.DeptName,B.EmpNo,FORMAT(Min(A.TimeIN), 'hh:mm tt', 'en-US') as Intime from LogTime_IN A ";
                    SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.MachineID=B.MachineID ";
                    SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And B.CompCode= '" + SessionCcode + "' ";
                    SSQL = SSQL + " And B.LocCode='" + SessionLcode + "' And B.Isactive='Yes' And B.Division='PM 1' And ";
                    SSQL = SSQL + " TimeIN >='" + Convert.ToDateTime(Report_Date).ToString("yyyy/MM/dd") + " " + Search_From_Time + "' ";
                    SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Report_Date1).ToString("yyyy/MM/dd") + " " + Search_To_Time + "' ";
                    SSQL = SSQL + " Group by B.DeptName,B.EmpNo) As P group by DeptName Order by DeptName Asc ";


                    DT_DPT = objdata.RptEmployeeMultipleDetails(SSQL);

                    for (int i = 0; i < DT_DPT.Rows.Count; i++)
                    {
                        Response.Write("<tr>");
                        Response.Write("<td colspan='4'>" + DT_DPT.Rows[i]["Department_Name"].ToString() + "</td>");
                        Response.Write("<td colspan='4'>" + DT_DPT.Rows[i]["Total_Presesnt"].ToString() + "</td>");
                        Response.Write("</tr>");
                    }

                    DataTable DT_Tot_Sum = new DataTable();

                    SSQL = "Select isnull(Count(EmpNo),0) as [Total_Presesnt] from (";
                    SSQL = SSQL + " Select B.DeptName,B.EmpNo,FORMAT(Min(A.TimeIN), 'hh:mm tt', 'en-US') as Intime from LogTime_IN A";
                    SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.MachineID=B.MachineID";
                    SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And B.CompCode='" + SessionCcode + "' ";
                    SSQL = SSQL + " And B.LocCode='" + SessionLcode + "' And B.Isactive='Yes' And B.Division='PM 1' ";
                    //SSQL = SSQL + " And B.ShiftType='" + Report_Shift_Type + "'";
                    SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Report_Date).ToString("yyyy/MM/dd") + " " + Search_From_Time + "'";
                    SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Report_Date1).ToString("yyyy/MM/dd") + " " + Search_To_Time + "'";
                    SSQL = SSQL + " Group by B.DeptName,B.EmpNo) As P";

                    DT_Tot_Sum = objdata.RptEmployeeMultipleDetails(SSQL);

                    Response.Write("<tr>");
                    Response.Write("<td colspan='4'>Shift Total</td>");
                    Response.Write("<td colspan='4'>" + DT_Tot_Sum.Rows[0]["Total_Presesnt"].ToString() + "</td>");
                    Response.Write("</tr>");

                    Response.Write("</table>");

                    Response.End();
                    Response.Clear();
                }
                else
                {
                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('No Records..');", true);
                }


                //*************************************************************************************************************************************************
                //*************************************************************************************************************************************************

                //PM - 2
            }
            else if (Division == "PM 2")
            {
                SSQL = "Select B.Division as Unit,B.DeptName,B.EmpLevel as WorkLoad,B.Wages as Category,B.EmpNo,B.oldEmpno as OLD_EmpNo,B.FirstName as EmpName,";
                SSQL = SSQL + " FORMAT(Min(A.TimeIN), 'hh:mm tt', 'en-US') as Intime from LogTime_IN A";
                SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.MachineID=B.MachineID";
                SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And B.CompCode='" + SessionCcode + "' ";
                SSQL = SSQL + " And B.LocCode='" + SessionLcode + "' and B.Division='PM 2' and B.Wages<>'M1' ";
                //SSQL = SSQL + " And B.ShiftType='" + Report_Shift_Type + "'";
                SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Report_Date).ToString("yyyy/MM/dd") + " " + Search_From_Time + "'";
                SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Report_Date1).ToString("yyyy/MM/dd") + " " + Search_To_Time + "'";
                SSQL = SSQL + " Group by B.Division,B.DeptName,B.EmpLevel,B.Wages,B.EmpNo,B.oldEmpno,B.FirstName";
                SSQL = SSQL + " Order by B.Division,B.DeptName,cast(B.EmpNo as decimal(18,0)) Asc";

                DT = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT.Rows.Count > 0)
                {
                    string attachment = "attachment;filename=Day_Wise_Attn_Auto_Mail_Report_PM_2_On_" + Convert.ToDateTime(DateTime.Now).ToString("mmss") + ".xls";

                    Response.Clear();
                    Response.AddHeader("content-disposition", attachment);
                    Response.ContentType = "application/ms-excel";

                    GvExcel.DataSource = DT;
                    GvExcel.DataBind();

                    GvExcel.HeaderStyle.Font.Bold = true;

                    System.IO.StringWriter stw = new System.IO.StringWriter();
                    HtmlTextWriter htextw = new HtmlTextWriter(stw);
                    GvExcel.RenderControl(htextw);

                    Response.Write("<table>");

                    Response.Write("<tr Font-Bold='true' font-Size='30' align='center'>");
                    Response.Write("<td colspan='" + Convert.ToInt32(8) + "'>");
                    Response.Write("<a style=\"font-weight:bold\">PREMIER LIMITED</a>");
                    //Response.Write("--");
                    //Response.Write("<a style=\"font-weight:bold\" > " + SessionLcode + "</a>");
                    Response.Write("</td>");
                    Response.Write("</tr>");

                    Response.Write("<tr Font-Bold='true' font-Size='30' align='center'>");
                    Response.Write("<td colspan='" + Convert.ToInt32(8) + "'>");
                    Response.Write("<a style=\"font-weight:bold\">" + SessionLcode + "</a>");
                    //Response.Write("--");
                    //Response.Write("<a style=\"font-weight:bold\" > " + SessionLcode + "</a>");
                    Response.Write("</td>");
                    Response.Write("</tr>");

                    Response.Write("<tr Font-Bold='true' align='center'>");
                    Response.Write("<td colspan='" + Convert.ToInt32(8) + "'>");
                    Response.Write("<a style=\"font-weight:bold\">Day Attendence Report (PM_2) On " + Date + " - " + Report_Shift_Name + "</a>");
                    Response.Write("  ");

                    Response.Write("</td>");
                    Response.Write("</tr>");
                    Response.Write("</table>");

                    Response.Write(stw.ToString());

                    Response.Write("<table>");
                    Response.Write("<tr></tr><tr></tr><tr></tr>");
                    Response.Write("</table>");

                    Response.Write("<table border='1'>");
                    Response.Write("<tr>");
                    Response.Write("<td colspan='8'>Department Summary Report on " + Date + "</td>");
                    Response.Write("</tr>");

                    Response.Write("<tr>");
                    Response.Write("<td colspan='4'>Department_Name</td>");
                    Response.Write("<td colspan='4'>No_Of_Presents</td>");
                    Response.Write("</tr>");

                    DataTable DT_DPT = new DataTable();

                    SSQL = " Select DeptName as [Department_Name],Count(EmpNo) as [Total_Presesnt] from ( ";
                    SSQL = SSQL + "  Select B.DeptName,B.EmpNo,FORMAT(Min(A.TimeIN), 'hh:mm tt', 'en-US') as Intime from LogTime_IN A ";
                    SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.MachineID=B.MachineID ";
                    SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And B.CompCode= '" + SessionCcode + "' ";
                    SSQL = SSQL + " And B.LocCode='" + SessionLcode + "' And B.Isactive='Yes' And B.Division='PM 2' And ";
                    SSQL = SSQL + " TimeIN >='" + Convert.ToDateTime(Report_Date).ToString("yyyy/MM/dd") + " " + Search_From_Time + "' ";
                    SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Report_Date1).ToString("yyyy/MM/dd") + " " + Search_To_Time + "' ";
                    SSQL = SSQL + " Group by B.DeptName,B.EmpNo) As P group by DeptName Order by DeptName Asc ";


                    DT_DPT = objdata.RptEmployeeMultipleDetails(SSQL);

                    for (int i = 0; i < DT_DPT.Rows.Count; i++)
                    {
                        Response.Write("<tr>");
                        Response.Write("<td colspan='4'>" + DT_DPT.Rows[i]["Department_Name"].ToString() + "</td>");
                        Response.Write("<td colspan='4'>" + DT_DPT.Rows[i]["Total_Presesnt"].ToString() + "</td>");
                        Response.Write("</tr>");
                    }

                    DataTable DT_Tot_Sum = new DataTable();

                    SSQL = "Select isnull(Count(EmpNo),0) as [Total_Presesnt] from (";
                    SSQL = SSQL + " Select B.DeptName,B.EmpNo,FORMAT(Min(A.TimeIN), 'hh:mm tt', 'en-US') as Intime from LogTime_IN A";
                    SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.MachineID=B.MachineID";
                    SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And B.CompCode='" + SessionCcode + "' ";
                    SSQL = SSQL + " And B.LocCode='" + SessionLcode + "' And B.Isactive='Yes' And B.Division='PM 2' ";
                    //SSQL = SSQL + " And B.ShiftType='" + Report_Shift_Type + "'";
                    SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Report_Date).ToString("yyyy/MM/dd") + " " + Search_From_Time + "'";
                    SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Report_Date1).ToString("yyyy/MM/dd") + " " + Search_To_Time + "'";
                    SSQL = SSQL + " Group by B.DeptName,B.EmpNo) As P";

                    DT_Tot_Sum = objdata.RptEmployeeMultipleDetails(SSQL);

                    Response.Write("<tr>");
                    Response.Write("<td colspan='4'>Shift Total</td>");
                    Response.Write("<td colspan='4'>" + DT_Tot_Sum.Rows[0]["Total_Presesnt"].ToString() + "</td>");
                    Response.Write("</tr>");

                    Response.Write("</table>");

                    Response.End();
                    Response.Clear();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('No Records..');", true);
                }
            }
        }

        catch (Exception ex)
        {
            //txtMail_error.Text = ex.Message.ToString();
        }
    }
}
