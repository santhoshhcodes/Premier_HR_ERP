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


public partial class HR_Reports_HR_EmployeewisedayattendancereportNew : System.Web.UI.Page
{

    string EmpCode1 = "";
    string ShiftType1 = "";
    string Date1 = "";
    string Date2 = "";
    string ddlShiftType = "";
    String constr = ConfigurationManager.AppSettings["ConnectionString"];
    SqlConnection con;
    string SessionUserType;

    BALDataAccess objdata = new BALDataAccess();
    string SessionCompanyName;
    string SessionLocationName;
    string SessionAdmin;
    string SessionCcode;
    string SessionLcode;

    string SSQL = "";
    DateTime date1 = new DateTime();
    DateTime date2 = new DateTime();
    string[] Time_Minus_Value_Check;
    string EmpName = "";
    DataTable AutoDTable = new DataTable();
    DataTable mLocalDS = new DataTable();
    DataTable mLocalDS1 = new DataTable();
    DataTable mLocalDS2 = new DataTable();
    DataTable Attnstatus = new DataTable();
    DataTable Leave_status = new DataTable();
    DataTable OTHours = new DataTable();
    DataTable da_Weekoff_check = new DataTable();
    DataTable Da_Weekoff = new DataTable();
    int intK;
    string Adolescent_Shift;
    string Division = ""; string status = "";
    DateTime EmpdateIN;
    System.Web.UI.WebControls.DataGrid grid =
                             new System.Web.UI.WebControls.DataGrid();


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
                Page.Title = "Spay Module | Report-Employee DayWise Report";
            }

            SessionCcode = Session["Ccode"].ToString();
            SessionLcode = Session["Lcode"].ToString();
            SessionAdmin = Session["Isadmin"].ToString();
            //SessionCompanyName = Session["CompanyName"].ToString();
            //SessionLocationName = Session["LocationName"].ToString();
            SessionUserType = Session["Isadmin"].ToString();

            EmpCode1 = Request.QueryString["EmpCode"].ToString();
            Division = Request.QueryString["Division"].ToString();
            status = Request.QueryString["status"].ToString();
            Date1 = Request.QueryString["Date1"].ToString();
            Date2 = Request.QueryString["Date2"].ToString();

            DataSet ds = new DataSet();

            DataColumn auto = new DataColumn();
            auto.AutoIncrement = true;
            auto.AutoIncrementSeed = 1;

            AutoDTable.Columns.Add("Date");
            AutoDTable.Columns.Add("TIME_IN");


            //      AutoDTable.Columns.Add("2nd IN");
            //       AutoDTable.Columns.Add("2nd OUT");
            AutoDTable.Columns.Add("TIME_OUT");
            //AutoDTable.Columns.Add("3nd IN");
            //AutoDTable.Columns.Add("3nd OUT");
            //AutoDTable.Columns.Add("3nd Total Hours");
            AutoDTable.Columns.Add("Total Hours");
            AutoDTable.Columns.Add("OT_Hours");
            AutoDTable.Columns.Add("Shift");
            AutoDTable.Columns.Add("Attn_Status");


            if (SessionUserType == "2")
            {

            }
            else
            {

                Attd_Between_Dates();
            }

        }
    }
    public void Attd_Between_Dates()
    {
        try
        {
            date1 = Convert.ToDateTime(Date1);
            date2 = Convert.ToDateTime(Date2);
            if (date1 > date2)
                return;

            string iEmpDet = null;

            iEmpDet = EmpCode1;
            string Token_No_Display = "";
            string Name_Display = "";
            string T_Query = "";
            string SSQL1 = "";
            T_Query = "Select ExistingCode,FirstName from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And MachineID='" + EmpCode1 + "'";
            DataTable DT_To = new DataTable();
            DT_To = objdata.RptEmployeeMultipleDetails(T_Query);
            if (DT_To.Rows.Count != 0)
            {
                Token_No_Display = DT_To.Rows[0]["ExistingCode"].ToString();
                Name_Display = DT_To.Rows[0]["FirstName"].ToString();
            }

            long iRowVal = 0;

            int daysAdded = 0;
            int daycount = (int)((date2 - date1).TotalDays);
            int count = 0;

            iRowVal = daycount;

            int i = 0;
            while (daycount >= 0)
            {
                DateTime dayy = Convert.ToDateTime(date1.AddDays(daysAdded));
                AutoDTable.NewRow();
                AutoDTable.Rows.Add();
                AutoDTable.Rows[i]["Date"] = Convert.ToString(dayy.ToShortDateString());
                daycount -= 1;
                daysAdded += 1;
                i++;
            }

            DataTable mLocalShift = new DataTable();
            DataTable mEmployeeDT = new DataTable();
     //       DataTable Leave_status = new DataTable();
            DataTable leavestatus = new DataTable();
            DataTable Shift_DS = new DataTable();
            string Machine_ID_Str = null;

            SSQL = "";
            SSQL = "select ShiftDesc,StartIN,StartIN_Days,EndIN,EndIn_Days,StartOut,StartOut_Days,EndOut,EndOut_Days";
            SSQL = SSQL + " from Shift_Mst Where ShiftDesc Like '%Shift%'";
            SSQL = SSQL + " And CompCode='" + SessionCcode.ToString() + "'";
            SSQL = SSQL + " And LocCode='" + SessionLcode.ToString() + "'";

            mLocalShift = objdata.RptEmployeeMultipleDetails(SSQL);

            SSQL = "Select MachineID,(FirstName + '.' + MiddleInitial) as FirstName from Employee_Mst where IsActive='Yes' And EmpNo='" + iEmpDet + "'";
            SSQL = SSQL + " And CompCode='" + SessionCcode.ToString() + "'";
            SSQL = SSQL + " And LocCode='" + SessionLcode.ToString() + "'";

            mEmployeeDT = objdata.RptEmployeeMultipleDetails(SSQL);



            string Date_Value_Str = null;
            string Date_Value_Str1 = null;
            string Employee_Week_Name = null;
            string OT_Week_OFF_Machine_No = null;

            int p = 0;
            int a = 0;
            int mispunch = 0;

            for (int mGrdRow = 0; mGrdRow < AutoDTable.Rows.Count; mGrdRow++)
            {

                for (int j = 0; j < daysAdded; j++)
                {

                    string ColumnName = "";
                    double Totol_Hours_Check = 0;
                    double Totol_Hours_Check_1 = 8.2;

                    Machine_ID_Str = EmpCode1;
                    OT_Week_OFF_Machine_No = EmpCode1;
                    long Random_No_Get = 0;
                    string Datee = AutoDTable.Rows[j]["Date"].ToString();

                    Date_Value_Str = Convert.ToDateTime(Datee).ToString("yyyy/MM/dd");
                    Date_Value_Str1 = Convert.ToDateTime(Date_Value_Str).AddDays(1).ToString("yyyy/MM/dd");

                    SSQL = "select Attn_Status,*from LogTime_Days where Attn_Date_Str = '" + Date_Value_Str + "' and MachineID = '" + Machine_ID_Str + "'";

                    Leave_status = objdata.RptEmployeeMultipleDetails(SSQL);




                    SSQL = "Select Multi_IN,Multi_OUT,Total_Hrs1,OT_Hrs,Shift from LogTime_Days where MachineID='" + Machine_ID_Str + "'";
                    SSQL = SSQL + " And Compcode='" + SessionCcode.ToString() + "' And LocCode='" + SessionLcode.ToString() + "'";
                    SSQL = SSQL + " And Attn_Date >='" + Date_Value_Str + "' And Attn_Date <='" + Date_Value_Str1 + "' Order by Attn_Date ASC";
                    mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);




                    SSQL = "select OTHrs from OTHours where TokenNo='" + Machine_ID_Str + "'";
                    SSQL = SSQL + " And Ccode='" + SessionCcode.ToString() + "' And LCode='" + SessionLcode.ToString() + "'";
                    SSQL = SSQL + " And  CONVERT(datetime,TranDate,103) = CONVERT(datetime,'" + Convert.ToDateTime(Date_Value_Str).ToString("dd/MM/yyyy") + "',103)";

                    OTHours = objdata.RptEmployeeMultipleDetails(SSQL);




                    SSQL = "Select NFHDate from NFH_Mst where NFHDate=convert(varchar,'" + Date_Value_Str + "',103)";
                    mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (mLocalDS1.Rows.Count > 0)
                    {
                        //check NFH Form25_NFH_Present='Yes'
                        DataTable MLocal_Day = new DataTable();
                        string qry_nfh1 = "Select NFHDate from NFH_Mst where NFHDate=convert(varchar,'" + Date_Value_Str + "',103) AND Form25_NFH_Present='Yes'";
                        MLocal_Day = objdata.RptEmployeeMultipleDetails(qry_nfh1);
                        if (MLocal_Day.Rows.Count > 0)
                        {
                            ColumnName = "/NH-";
                        }
                        else
                        {
                            ColumnName = "/NH";
                        }

                    }
                    else
                    {
                        Employee_Week_Name = Convert.ToDateTime(Date_Value_Str).DayOfWeek.ToString();
                        //'Get Employee Week OF DAY
                        SSQL = "Select WeekOff from Employee_MST where MachineID='" + OT_Week_OFF_Machine_No + "' And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                        string MonthName = mLocalDS1.Rows[0]["WeekOff"].ToString();
                        if (Employee_Week_Name.ToString() == MonthName.ToString())
                        {
                            ColumnName = "/WH";
                        }

                    }



                    //TimeOUT Get


                    if (mLocalDS.Rows.Count > 0)
                    {
                        string Time_in = mLocalDS.Rows[mGrdRow]["Multi_IN"].ToString();
                        AutoDTable.Rows[j][1] = Time_in;
                    }
                   

                    if (mLocalDS.Rows.Count > 0)
                    {
                        string Time_Out = mLocalDS.Rows[mGrdRow]["Multi_OUT"].ToString();
                        AutoDTable.Rows[j][2] = Time_Out;

                    }
                    if (mLocalDS.Rows.Count > 0)
                    {

                        string ToTal_hrs = mLocalDS.Rows[mGrdRow]["ToTal_hrs1"].ToString();
                        AutoDTable.Rows[j][3] = ToTal_hrs + ColumnName;
                    }
                    if (OTHours.Rows.Count > 0)
                    {
                        string ot_hrs = OTHours.Rows[mGrdRow]["OTHrs"].ToString();
                        AutoDTable.Rows[j][4] = ot_hrs;
                    }
                    if (OTHours.Rows.Count == 0)
                    {

                        AutoDTable.Rows[j][4] = 0;
                    }

                    if (mLocalDS.Rows.Count > 0)
                    {

                        string shift = mLocalDS.Rows[mGrdRow]["Shift"].ToString();
                        AutoDTable.Rows[j][5] = shift;


                        if (shift == "Leave")
                        {
                            AutoDTable.Rows[j][6] = "A";
                            a++;
                        }
                        else
                        {
                            AutoDTable.Rows[j][6] = "P";

                            p++;
                        }
                    }


                }



                    grid.DataSource = AutoDTable;
                    grid.DataBind();
                    string attachment = "attachment;filename=EMPLOYEE WISE DAY ATTENDANCE BETWEEN DATES.xls";
                    Response.ClearContent();
                    Response.AddHeader("content-disposition", attachment);
                    Response.ContentType = "application/ms-excel";
                    grid.HeaderStyle.Font.Bold = true;
                    System.IO.StringWriter stw = new System.IO.StringWriter();
                    HtmlTextWriter htextw = new HtmlTextWriter(stw);
                    grid.RenderControl(htextw);
                    Response.Write("<table>");
                    Response.Write("<tr Font-Bold='true' align='center'>");
                    Response.Write("<td colspan='8'> <b>");
                    //      Response.Write("<a style=\"font-weight:bold\">PREMIER LIMITED - " + SessionLcode + "</a>");
                    Response.Write("<a style=\"font-weight:bold\">" + SessionLcode + "</a>" + "-UNIT");


                    Response.Write("</td>");
                    Response.Write("</tr>");

                    Response.Write("<tr Font-Bold='true' align='center'>");
                    Response.Write("<td colspan='8'>");
                    //Response.Write("<a style=\"font-weight:bold\">EMPLOYEE WISE DAY ATTENDANCE BETWEEN DATES -" + Token_No_Display + "-" + Name_Display + "-" + Date1 + "TO" + Date2 + "</a>");
                    Response.Write("<a style=\"font-weight:bold\">EMPLOYEE WISE DAY ATTENDANCE BETWEEN DATES  </a>");
                    Response.Write("</td>");
                    Response.Write("</tr>");

                    Response.Write("<tr Font-Bold='true' align='center'>");
                    Response.Write("<td colspan='8'>");
                    Response.Write("<a style=\"font-weight:bold\">Employee No: " + Token_No_Display + " - " + "  Employee Name: " + Name_Display + " - " + "  Date: " + Date1 + "TO" + Date2 + "</a>");

                    Response.Write(stw.ToString());
                    Response.Write("</td>");
                    Response.Write("</tr>");

                    Response.Write("</table>");


                    // start
                    Response.Write("<table>");
                    Response.Write("<tr></tr>");
                    Response.Write("<tr></tr>");
                    Response.Write("<tr></tr>");
                    Response.Write("</table>");

                    Response.Write("<table border=1>");
                    Response.Write("<tr >");
                    //       Response.Write("<td> </td>");


                    Response.Write("<td colspan='2'  align='Center'> <b>");

                    Response.Write("Attendance Status");
                    Response.Write("</td>");

                    Response.Write("<td colspan='3'  align='Center'> <b>");
                    Response.Write("Days");
                    Response.Write("</td>");
                    Response.Write("</tr>");

                    Response.Write("<tr >");
                    //          Response.Write("<td></td>");

                    Response.Write("<td colspan='2' align='Center'> ");
                    Response.Write("Present Total");
                    Response.Write("</td>");
                    Response.Write("<td colspan='3'align='center'  >");
                    Response.Write(p);
                    Response.Write("</td>");
                    Response.Write("</tr>");

                    Response.Write("<tr >");
                    //             Response.Write("<td></td>");
                    Response.Write("<td colspan='2'align='center'>");
                    Response.Write("Absent");
                    Response.Write("</td>");


                    Response.Write("<td colspan='3'align='center'>");
                    Response.Write(a);
                    Response.Write("</td>");
                    Response.Write("</tr>");

                
                    SSQL = "Select distinct Attn_Status from LogTime_Days";

                    Attnstatus = objdata.RptEmployeeMultipleDetails(SSQL);



                    for (int l = 0; l < Attnstatus.Rows.Count; l++)
                    {
                        if (Attnstatus.Rows[l][0].ToString() == "EL`" || Attnstatus.Rows[l][0].ToString() == "" || Attnstatus.Rows[l][0].ToString() == "A" || Attnstatus.Rows[l][0].ToString() == "P")
                        {
                            continue;
                        }


                        SSQL1 = "select sum(C) as status from (Select Count(*) as C from LogTime_Days where ";
                        SSQL1 = SSQL1 + "CONVERT(datetime,Attn_date_str,103) >= CONVERT(datetime,'" + Convert.ToDateTime(date1).ToString("dd/MM/yyyy") + "',103) and ";
                        SSQL1 = SSQL1 + "CONVERT(datetime,Attn_date_str,103) <= CONVERT(datetime,'" + Convert.ToDateTime(date2).ToString("dd/MM/yyyy") + "',103) and ";
                        SSQL1 = SSQL1 + " ExistingCode = '" + Machine_ID_Str + "' And Attn_Status = '" + Attnstatus.Rows[l][0] + "' And ShiftOffStatus = '3'union all Select(Count(*) / 2)";
                        SSQL1 = SSQL1 + " as C from LogTime_Days where "; 
                         SSQL1=SSQL1+  "CONVERT(datetime,Attn_date_str,103) >= CONVERT(datetime,'" + Convert.ToDateTime(Date_Value_Str).ToString("dd/MM/yyyy") + "',103) and ";
                        SSQL1 = SSQL1 + "CONVERT(datetime,Attn_date_str,103) <= CONVERT(datetime,'" + Convert.ToDateTime(date2).ToString("dd/MM/yyyy") + "',103) and ";
                        SSQL1 = SSQL1 + " ExistingCode = '" + Machine_ID_Str + "' And Attn_Status = '" + Attnstatus.Rows[l][0] + "' And(ShiftOffStatus = '1' or ShiftOffStatus = '2'))as P";
                        leavestatus = objdata.RptEmployeeMultipleDetails(SSQL1);


                        Response.Write("<tr>");
                        // Response.Write("<td></td>");
                        Response.Write("<td colspan='2' align='Center'> ");
                        Response.Write(Attnstatus.Rows[l][0]);
                        Response.Write("</td>");

                        Response.Write("<td colspan='3' align='Center'> ");
                        if (leavestatus.Rows[0][0].ToString() == "")
                        {
                            Response.Write("0");
                        }
                        else
                        {
                            Response.Write(leavestatus.Rows[0][0]);
                        }
                        Response.Write("</td>");




                    }

                

                Response.Write("</table>");
                Response.End();
                Response.Clear();




            }
        }
        catch (Exception ex)
        {

        }
    }
}

