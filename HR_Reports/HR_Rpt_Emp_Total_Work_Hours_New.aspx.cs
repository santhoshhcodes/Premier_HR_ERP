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

public partial class HR_Reports_HR_Rpt_Emp_Total_Work_Hours_New : System.Web.UI.Page
{
    string SessionCompanyName;
    string SessionLocationName;
    string SessionAdmin;
    string SessionCcode;
    string SessionLcode;
    string SessionUserType;

    string Report_FromDate_Str = "";
    string Report_ToDate_Str = "";

    ReportDocument report = new ReportDocument();
    BALDataAccess objdata = new BALDataAccess();

    string SSQL = "";
    string ReportTypeName = "";
    string ReportName_Str = "";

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
                Page.Title = "Spay Module | Employee Total Working Hours";
            }
            SessionCcode = Session["Ccode"].ToString();
            SessionLcode = Session["Lcode"].ToString();
            SessionAdmin = Session["Isadmin"].ToString();
            SessionUserType = Session["Isadmin"].ToString();

            ReportTypeName = Request.QueryString["ReportType"].ToString();
            Report_FromDate_Str = Request.QueryString["FromDate"].ToString();
            Report_ToDate_Str = Request.QueryString["ToDate"].ToString();
            ReportName_Str = Request.QueryString["ReportName"].ToString();

            if (ReportName_Str.ToString().ToUpper() == "EMPLOYEE TOTAL WORKING HOURS".ToString().ToUpper())
            {
                if (ReportTypeName.ToString().ToUpper() == "Excel".ToString().ToUpper())
                {
                    if (Report_FromDate_Str.ToString().ToUpper() == Report_ToDate_Str.ToString().ToUpper())
                    {
                        Emp_Total_Work_Hours_Single_Day_Excel();
                    }
                    else
                    {
                        Emp_Total_Work_Hours_Excel();
                    }
                }
            }

            if (ReportName_Str.ToString().ToUpper() == "EMPLOYEE ATTRITION REPORT".ToString().ToUpper())
            {
                if (ReportTypeName.ToString().ToUpper() == "Excel".ToString().ToUpper())
                {
                    Emp_Attrition_Report_Excel();
                }
            }

            if (ReportName_Str.ToString().ToUpper() == "ALL UNIT EMPLOYEE ATTRITION REPORT".ToString().ToUpper())
            {
                if (ReportTypeName.ToString().ToUpper() == "Excel".ToString().ToUpper())
                {
                    Emp_All_Unit_Attrition_Report_Excel();
                }
            }

        }
    }

    private void Emp_Total_Work_Hours_Excel()
    {
        DataGrid GvExcel = new DataGrid();
        DataTable DT_Unit = new DataTable();
        DataTable DT_Comm = new DataTable();
        string Prev_Month_From_Date = "";
        string Prev_Month_To_Date = "";
        string Prev_Month_Name = "";
        string Curt_Month_Name = "";

        SSQL = "SELECT Convert(varchar(20),(DATEADD(DAY, 1 , EOMONTH (Convert(date,'" + Report_FromDate_Str + "',103),-2))),103) AS Prev_M_From_Date,";
        SSQL = SSQL + " Convert(varchar(20),(EOMONTH(DATEADD(DAY, 1 , EOMONTH (Convert(date,'" + Report_FromDate_Str + "',103),-2)))),103) AS Prev_M_ToDate,";
        SSQL = SSQL + " Datename(Month,(DATEADD(DAY, 1 , EOMONTH (Convert(date,'" + Report_FromDate_Str + "',103),-2)))) + ' ' + cast(Year((DATEADD(DAY, 1 , EOMONTH (Convert(date,'" + Report_FromDate_Str + "',103),-2)))) as varchar(10)) as Prev_M_Name,";
        SSQL = SSQL + " Datename(Month,Convert(date,'" + Report_FromDate_Str + "',103)) + ' ' + cast(Year(Convert(Date,'" + Report_FromDate_Str + "',103)) as varchar(10)) as Curr_M_Name";
        DT_Comm = objdata.RptEmployeeMultipleDetails(SSQL);
        if (DT_Comm.Rows.Count !=0)
        {
            Prev_Month_From_Date = DT_Comm.Rows[0]["Prev_M_From_Date"].ToString();
            Prev_Month_To_Date = DT_Comm.Rows[0]["Prev_M_ToDate"].ToString();
            Prev_Month_Name = DT_Comm.Rows[0]["Prev_M_Name"].ToString();
            Curt_Month_Name = DT_Comm.Rows[0]["Curr_M_Name"].ToString();
        }
        //Get Location Name Add
        SSQL = "Select * from (";
        SSQL = SSQL + " Select 2 as S_No, LocCode from Location_Mst where LocCode <> 'PRECOT - CO' And LocCode <> 'PRECOT - H'";
        SSQL = SSQL + " ) as P";
        SSQL = SSQL + " Order by S_No,LocCode Asc";
        DT_Unit = objdata.RptEmployeeMultipleDetails(SSQL);

        string attachment = "attachment;filename=MAN_HOURS_REPORT_MONTHLY.xls";
        Response.ClearContent();
        Response.AddHeader("content-disposition", attachment);
        Response.ContentType = "application/ms-excel";


        System.IO.StringWriter stw = new System.IO.StringWriter();
        HtmlTextWriter htextw = new HtmlTextWriter(stw);

        Response.Write("<table border='1'>");
        Response.Write("<tr align='center'>");
        Response.Write("<td colspan='11'><b>PREMIER LIMITED</b></td>");
        Response.Write("</tr>");

        Response.Write("<tr align='center'>");
        Response.Write("<td colspan='11'><b>WORKER - TOTAL MAN HOURS AND MAN DAYS :: PERIOD - " + Prev_Month_Name.ToUpper() + " TO " + Curt_Month_Name.ToUpper() + "</b></td>");        
        Response.Write("</tr>");

        Response.Write("<tr align='center'>");

        Response.Write("<td rowspan='2'><b>S.NO</b></td><td rowspan='2'><b>UNIT NAME</b></td>");

        Response.Write("<td rowspan='2' colspan='3'>");
        Response.Write("<table border='1'><tr align='center'>");
        Response.Write("<td colspan='3'><b>`" + Prev_Month_Name.ToUpper() + "`</b></td>");
        Response.Write("</tr>");
        Response.Write("<tr align='center'>");
        Response.Write("<td><b>ONROLL STRENGTH</b></td><td><b>MAN HOURS</b></td><td><b>MAN DAYS</b></td>");
        Response.Write("</tr></table>");
        Response.Write("</td>");

        Response.Write("<td rowspan='2' colspan='3'>");
        Response.Write("<table border='1'><tr align='center'>");
        Response.Write("<td colspan='3'><b>`" + Curt_Month_Name.ToUpper() + "`</b></td>");
        Response.Write("</tr>");
        Response.Write("<tr align='center'>");
        Response.Write("<td><b>ONROLL STRENGTH</b></td><td><b>MAN HOURS</b></td><td><b>MAN DAYS</b></td>");
        Response.Write("</tr></table>");
        Response.Write("</td>");

        Response.Write("<td rowspan='2' colspan='3'>");
        Response.Write("<table border='1'><tr align='center'>");
        Response.Write("<td colspan='3'><b>DIFFERENCE (+ OR -)</b></td>");
        Response.Write("</tr>");
        Response.Write("<tr align='center'>");
        Response.Write("<td><b>STRENGTH</b></td><td><b>MAN HOURS</b></td><td><b>MAN DAYS</b></td>");
        Response.Write("</tr></table>");
        Response.Write("</td>");

        Response.Write("</tr>");
        Response.Write("</table>");
        
        Response.Write("<table border='1'>");
        for (int i = 0; i < DT_Unit.Rows.Count; i++)
        {
            DataTable DT_OnRoll = new DataTable();

            Response.Write("<tr align='center'>");
            Response.Write("<td>" + (Convert.ToDecimal(i) + Convert.ToDecimal(1)).ToString() + "</td>");
            Response.Write("<td>" + DT_Unit.Rows[i]["LocCode"].ToString() + "</td>");

            //Get Result Worker
            SSQL = "Select isnull(Sum(Prev_Month_W_hrs),0) as Prev_Month_W_hrs,isnull(Sum(Prev_Month_W_Days),0) as Prev_Month_W_Days,";
            SSQL = SSQL + " isnull(Sum(Cur_M_W_hrs),0) as Cur_M_W_hrs,isnull(sum(Cur_M_W_Days),0) as Cur_M_W_Days,isnull(Sum(Cur_M_W_hrs),0) - isnull(Sum(Prev_Month_W_hrs),0) as Diff_W_Hrs,";
            SSQL = SSQL + " isnull(Sum(Cur_M_W_Days),0) - isnull(Sum(Prev_Month_W_Days),0) as Diff_M_Hrs from (";
            SSQL = SSQL + " Select Sum(cast(A.Total_Hrs as int)) as Prev_Month_W_hrs, (cast((((Sum(cast(A.Total_Hrs as int)))/Left('" + Prev_Month_To_Date + "',2))/8) as int)) as Prev_Month_W_Days,";
            SSQL = SSQL + " '0' as Cur_M_W_hrs,'0' as Cur_M_W_Days from Logtime_Days A";
            SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode";
            SSQL = SSQL + " where A.LocCode='" + DT_Unit.Rows[i]["LocCode"].ToString() + "' And B.LocCode='" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
            SSQL = SSQL + " And B.CatName in ('WORKER')";
            SSQL = SSQL + " And Convert(Date,A.Attn_Date,103) >= Convert(Date,'" + Prev_Month_From_Date + "',103)";
            SSQL = SSQL + " And Convert(Date,A.Attn_Date,103) <= Convert(Date,'" + Prev_Month_To_Date + "',103) And A.Present <> 0";
            SSQL = SSQL + " union all";
            SSQL = SSQL + " Select '0' as Prev_Month_W_hrs,'0' as Prev_Month_W_Days, Sum(cast(A.Total_Hrs as int)) as Cur_M_W_hrs, ";
            SSQL = SSQL + " (cast((((Sum(cast(A.Total_Hrs as int)))/Left('" + Report_ToDate_Str + "',2))/8) as int)) as Cur_M_W_Days from Logtime_Days A";
            SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode";
            SSQL = SSQL + " where A.LocCode='" + DT_Unit.Rows[i]["LocCode"].ToString() + "' And B.LocCode='" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
            SSQL = SSQL + " And B.CatName in ('WORKER')";
            SSQL = SSQL + " And Convert(Date,A.Attn_Date,103) >= Convert(Date,'" + Report_FromDate_Str + "',103)";
            SSQL = SSQL + " And Convert(Date,A.Attn_Date,103) <= Convert(Date,'" + Report_ToDate_Str + "',103) And A.Present <> 0";
            SSQL = SSQL + " ) as P";
            DT_Comm = objdata.RptEmployeeMultipleDetails(SSQL);
            if (DT_Comm.Rows.Count != 0)
            {
                //Prev Month Roll
                SSQL = " Select isnull(Sum(Prev_On_Roll_St),0) as Prev_On_Roll_St,isnull(Sum(Curt_On_Roll_St),0) as Curt_On_Roll_St from (";
                SSQL = SSQL + " Select isnull(Sum(DOJ_Total_St) - Sum(Left_St), 0) as Prev_On_Roll_St,'0' as Curt_On_Roll_St from(";
                SSQL = SSQL + " Select Count(ExistingCode) as DOJ_Total_St, '0' as Left_St from Employee_Mst where CompCode = '" + SessionCcode + "' And LocCode = '" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
                SSQL = SSQL + " And Convert(Date, DOJ, 103) <= Convert(Date, '" + Prev_Month_To_Date + "', 103)";
                SSQL = SSQL + " And CatName in ('WORKER')";
                SSQL = SSQL + " union all";
                SSQL = SSQL + " Select '0' as DOJ_Total_St, Count(ExistingCode) as Left_St from Employee_Mst where CompCode = '" + SessionCcode + "' And LocCode = '" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
                SSQL = SSQL + " And Convert(Date, DOJ,103) <= Convert(Date, '" + Prev_Month_To_Date + "', 103)";
                SSQL = SSQL + " And CatName in ('WORKER')";
                SSQL = SSQL + " and convert(datetime, DOR,103) <= convert(datetime, '" + Prev_Month_To_Date + "', 103) And isActive = 'No'";
                SSQL = SSQL + " ) as V";
                SSQL = SSQL + " Union All";
                //Current Month
                SSQL = SSQL + " Select '0' as Prev_On_Roll_St,isnull(Sum(DOJ_Total_St) - Sum(Left_St), 0) as Curt_On_Roll_St from(";
                SSQL = SSQL + " Select Count(ExistingCode) as DOJ_Total_St, '0' as Left_St from Employee_Mst where CompCode = '" + SessionCcode + "' And LocCode = '" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
                SSQL = SSQL + " And Convert(Date, DOJ, 103) <= Convert(Date, '" + Report_ToDate_Str + "', 103)";
                SSQL = SSQL + " And CatName in ('WORKER')";
                SSQL = SSQL + " union all";
                SSQL = SSQL + " Select '0' as DOJ_Total_St, Count(ExistingCode) as Left_St from Employee_Mst where CompCode = '" + SessionCcode + "' And LocCode = '" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
                SSQL = SSQL + " And Convert(Date, DOJ,103) <= Convert(Date, '" + Report_ToDate_Str + "', 103)";
                SSQL = SSQL + " And CatName in ('WORKER')";
                SSQL = SSQL + " and convert(datetime, DOR,103) <= convert(datetime, '" + Report_ToDate_Str + "', 103) And isActive = 'No'";
                SSQL = SSQL + " ) as V";
                SSQL = SSQL + " ) as H";
                DT_OnRoll = objdata.RptEmployeeMultipleDetails(SSQL);
                string Prev_OnRoll_St = "0";
                string Curt_OnRoll_St = "0";
                string Diff_OnRoll_St = "0";
                if (DT_OnRoll.Rows.Count !=0)
                {
                    Prev_OnRoll_St = DT_OnRoll.Rows[0]["Prev_On_Roll_St"].ToString();
                    Curt_OnRoll_St = DT_OnRoll.Rows[0]["Curt_On_Roll_St"].ToString();
                }
                Diff_OnRoll_St = (Convert.ToDecimal(Curt_OnRoll_St) - Convert.ToDecimal(Prev_OnRoll_St)).ToString();

                Response.Write("<td>" + Prev_OnRoll_St + "</td>");
                Response.Write("<td>" + DT_Comm.Rows[0]["Prev_Month_W_hrs"] + "</td>");
                Response.Write("<td>" + DT_Comm.Rows[0]["Prev_Month_W_Days"] + "</td>");
                Response.Write("<td>" + Curt_OnRoll_St + "</td>");
                Response.Write("<td>" + DT_Comm.Rows[0]["Cur_M_W_hrs"] + "</td>");
                Response.Write("<td>" + DT_Comm.Rows[0]["Cur_M_W_Days"] + "</td>");
                if (Convert.ToDecimal(Diff_OnRoll_St) >= 0)
                {
                    Response.Write("<td style='background-color: #FFA333;'><b>" + Diff_OnRoll_St + "</b></td>");
                }
                else
                {
                    Response.Write("<td style='background-color: yellow;'><b>" + Diff_OnRoll_St + "</b></td>");
                }

                if (Convert.ToDecimal(DT_Comm.Rows[0]["Diff_W_Hrs"]) >= 0)
                {
                    Response.Write("<td style='background-color: #FFA333;'><b>" + DT_Comm.Rows[0]["Diff_W_Hrs"] + "</b></td>");
                }
                else
                {
                    Response.Write("<td style='background-color: yellow;'><b>" + DT_Comm.Rows[0]["Diff_W_Hrs"] + "</b></td>");
                }
                if (Convert.ToDecimal(DT_Comm.Rows[0]["Diff_M_Hrs"]) >= 0)
                {
                    Response.Write("<td style='background-color: #FFA333;'><b>" + DT_Comm.Rows[0]["Diff_M_Hrs"] + "</b></td>");
                }
                else
                {
                    Response.Write("<td style='background-color: yellow;'><b>" + DT_Comm.Rows[0]["Diff_M_Hrs"] + "</b></td>");
                }
            }
            else
            {
                Response.Write("<td>0</td>");
                Response.Write("<td>0</td>");
                Response.Write("<td>0</td>");
                Response.Write("<td>0</td>");
                Response.Write("<td>0</td>");
                Response.Write("<td>0</td>");
                Response.Write("<td>0</td>");
                Response.Write("<td>0</td>");
                Response.Write("<td>0</td>");
            }
            Response.Write("</tr>");
        }
        Response.Write("</table>");

        //Get Location Name Add
        SSQL = "Select * from (Select 1 as S_No, LocCode from Location_mst where LocCode='PRECOT - CO'";
        SSQL = SSQL + " union all";
        SSQL = SSQL + " Select 2 as S_No, LocCode from Location_Mst where LocCode <> 'PRECOT - CO' And LocCode <> 'PRECOT - H'";
        SSQL = SSQL + " ) as P";
        SSQL = SSQL + " Order by S_No,LocCode Asc";
        DT_Unit = objdata.RptEmployeeMultipleDetails(SSQL);

        //STAFF
        Response.Write("<table border='1'>");
        Response.Write("<tr><td colspan='11'></td></tr>");
        Response.Write("<tr align='center'><td colspan='11'><b>STAFF - TOTAL MAN HOURS AND MAN DAYS :: PERIOD - " + Prev_Month_Name.ToUpper() + " TO " + Curt_Month_Name.ToUpper() + "</b></td></tr>");
        Response.Write("</table>");

        Response.Write("<table border='1'>");
        Response.Write("<tr align='center'>");

        Response.Write("<td rowspan='2'><b>S.NO</b></td><td rowspan='2'><b>UNIT NAME</b></td>");

        Response.Write("<td rowspan='2' colspan='3'>");
        Response.Write("<table border='1'><tr align='center'>");
        Response.Write("<td colspan='3'><b>`" + Prev_Month_Name.ToUpper() + "`</b></td>");
        Response.Write("</tr>");
        Response.Write("<tr align='center'>");
        Response.Write("<td><b>ONROLL STRENGTH</b></td><td><b>MAN HOURS</b></td><td><b>MAN DAYS</b></td>");
        Response.Write("</tr></table>");
        Response.Write("</td>");

        Response.Write("<td rowspan='2' colspan='3'>");
        Response.Write("<table border='1'><tr align='center'>");
        Response.Write("<td colspan='3'><b>`" + Curt_Month_Name.ToUpper() + "`</b></td>");
        Response.Write("</tr>");
        Response.Write("<tr align='center'>");
        Response.Write("<td><b>ONROLL STRENGTH</b></td><td><b>MAN HOURS</b></td><td><b>MAN DAYS</b></td>");
        Response.Write("</tr></table>");
        Response.Write("</td>");

        Response.Write("<td rowspan='2' colspan='3'>");
        Response.Write("<table border='1'><tr align='center'>");
        Response.Write("<td colspan='3'><b>DIFFERENCE (+ OR -)</b></td>");
        Response.Write("</tr>");
        Response.Write("<tr align='center'>");
        Response.Write("<td><b>STRENGTH</b></td><td><b>MAN HOURS</b></td><td><b>MAN DAYS</b></td>");
        Response.Write("</tr></table>");
        Response.Write("</td>");

        Response.Write("</tr>");
        Response.Write("</table>");

        Response.Write("<table border='1'>");

        for (int i = 0; i < DT_Unit.Rows.Count; i++)
        {
            DataTable DT_OnRoll = new DataTable();
            Response.Write("<tr align='center'>");
            Response.Write("<td>" + (Convert.ToDecimal(i) + Convert.ToDecimal(1)).ToString() + "</td>");
            Response.Write("<td>" + DT_Unit.Rows[i]["LocCode"].ToString() + "</td>");

            //Get Result
            SSQL = "Select isnull(Sum(Prev_Month_W_hrs),0) as Prev_Month_W_hrs,isnull(Sum(Prev_Month_W_Days),0) as Prev_Month_W_Days,";
            SSQL = SSQL + " isnull(Sum(Cur_M_W_hrs),0) as Cur_M_W_hrs,isnull(sum(Cur_M_W_Days),0) as Cur_M_W_Days,isnull(Sum(Cur_M_W_hrs),0) - isnull(Sum(Prev_Month_W_hrs),0) as Diff_W_Hrs,";
            SSQL = SSQL + " isnull(Sum(Cur_M_W_Days),0) - isnull(Sum(Prev_Month_W_Days),0) as Diff_M_Hrs from (";
            SSQL = SSQL + " Select Sum(cast(A.Total_Hrs as int)) as Prev_Month_W_hrs, (cast((((Sum(cast(A.Total_Hrs as int)))/Left('" + Prev_Month_To_Date + "',2))/8) as int)) as Prev_Month_W_Days,";
            SSQL = SSQL + " '0' as Cur_M_W_hrs,'0' as Cur_M_W_Days from Logtime_Days A";
            SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode";
            SSQL = SSQL + " where A.LocCode='" + DT_Unit.Rows[i]["LocCode"].ToString() + "' And B.LocCode='" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
            SSQL = SSQL + " And B.CatName in ('SUB-STAFF','STAFF')";
            SSQL = SSQL + " And Convert(Date,A.Attn_Date,103) >= Convert(Date,'" + Prev_Month_From_Date + "',103)";
            SSQL = SSQL + " And Convert(Date,A.Attn_Date,103) <= Convert(Date,'" + Prev_Month_To_Date + "',103) And A.Present <> 0";
            SSQL = SSQL + " union all";
            SSQL = SSQL + " Select '0' as Prev_Month_W_hrs,'0' as Prev_Month_W_Days, Sum(cast(A.Total_Hrs as int)) as Cur_M_W_hrs, ";
            SSQL = SSQL + " (cast((((Sum(cast(A.Total_Hrs as int)))/Left('" + Report_ToDate_Str + "',2))/8) as int)) as Cur_M_W_Days from Logtime_Days A";
            SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode";
            SSQL = SSQL + " where A.LocCode='" + DT_Unit.Rows[i]["LocCode"].ToString() + "' And B.LocCode='" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
            SSQL = SSQL + " And B.CatName in ('SUB-STAFF','STAFF')";
            SSQL = SSQL + " And Convert(Date,A.Attn_Date,103) >= Convert(Date,'" + Report_FromDate_Str + "',103)";
            SSQL = SSQL + " And Convert(Date,A.Attn_Date,103) <= Convert(Date,'" + Report_ToDate_Str + "',103) And A.Present <> 0";
            SSQL = SSQL + " ) as P";
            DT_Comm = objdata.RptEmployeeMultipleDetails(SSQL);
            if (DT_Comm.Rows.Count != 0)
            {
                //Prev Month Roll
                SSQL = " Select isnull(Sum(Prev_On_Roll_St),0) as Prev_On_Roll_St,isnull(Sum(Curt_On_Roll_St),0) as Curt_On_Roll_St from (";
                SSQL = SSQL + " Select isnull(Sum(DOJ_Total_St) - Sum(Left_St), 0) as Prev_On_Roll_St,'0' as Curt_On_Roll_St from(";
                SSQL = SSQL + " Select Count(ExistingCode) as DOJ_Total_St, '0' as Left_St from Employee_Mst where CompCode = '" + SessionCcode + "' And LocCode = '" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
                SSQL = SSQL + " And Convert(Date, DOJ, 103) <= Convert(Date, '" + Prev_Month_To_Date + "', 103)";
                SSQL = SSQL + " And CatName in ('SUB-STAFF','STAFF')";
                SSQL = SSQL + " union all";
                SSQL = SSQL + " Select '0' as DOJ_Total_St, Count(ExistingCode) as Left_St from Employee_Mst where CompCode = '" + SessionCcode + "' And LocCode = '" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
                SSQL = SSQL + " And Convert(Date, DOJ,103) <= Convert(Date, '" + Prev_Month_To_Date + "', 103)";
                SSQL = SSQL + " And CatName in ('SUB-STAFF','STAFF')";
                SSQL = SSQL + " and convert(datetime, DOR,103) <= convert(datetime, '" + Prev_Month_To_Date + "', 103) And isActive = 'No'";
                SSQL = SSQL + " ) as V";
                SSQL = SSQL + " Union All";
                //Current Month
                SSQL = SSQL + " Select '0' as Prev_On_Roll_St,isnull(Sum(DOJ_Total_St) - Sum(Left_St), 0) as Curt_On_Roll_St from(";
                SSQL = SSQL + " Select Count(ExistingCode) as DOJ_Total_St, '0' as Left_St from Employee_Mst where CompCode = '" + SessionCcode + "' And LocCode = '" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
                SSQL = SSQL + " And Convert(Date, DOJ, 103) <= Convert(Date, '" + Report_ToDate_Str + "', 103)";
                SSQL = SSQL + " And CatName in ('SUB-STAFF','STAFF')";
                SSQL = SSQL + " union all";
                SSQL = SSQL + " Select '0' as DOJ_Total_St, Count(ExistingCode) as Left_St from Employee_Mst where CompCode = '" + SessionCcode + "' And LocCode = '" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
                SSQL = SSQL + " And Convert(Date, DOJ,103) <= Convert(Date, '" + Report_ToDate_Str + "', 103)";
                SSQL = SSQL + " And CatName in ('SUB-STAFF','STAFF')";
                SSQL = SSQL + " and convert(datetime, DOR,103) <= convert(datetime, '" + Report_ToDate_Str + "', 103) And isActive = 'No'";
                SSQL = SSQL + " ) as V";
                SSQL = SSQL + " ) as H";
                DT_OnRoll = objdata.RptEmployeeMultipleDetails(SSQL);
                string Prev_OnRoll_St = "0";
                string Curt_OnRoll_St = "0";
                string Diff_OnRoll_St = "0";
                if (DT_OnRoll.Rows.Count != 0)
                {
                    Prev_OnRoll_St = DT_OnRoll.Rows[0]["Prev_On_Roll_St"].ToString();
                    Curt_OnRoll_St = DT_OnRoll.Rows[0]["Curt_On_Roll_St"].ToString();
                }
                Diff_OnRoll_St = (Convert.ToDecimal(Curt_OnRoll_St) - Convert.ToDecimal(Prev_OnRoll_St)).ToString();

                Response.Write("<td>" + Prev_OnRoll_St + "</td>");
                Response.Write("<td>" + DT_Comm.Rows[0]["Prev_Month_W_hrs"] + "</td>");
                Response.Write("<td>" + DT_Comm.Rows[0]["Prev_Month_W_Days"] + "</td>");
                Response.Write("<td>" + Curt_OnRoll_St + "</td>");
                Response.Write("<td>" + DT_Comm.Rows[0]["Cur_M_W_hrs"] + "</td>");
                Response.Write("<td>" + DT_Comm.Rows[0]["Cur_M_W_Days"] + "</td>");
                if (Convert.ToDecimal(Diff_OnRoll_St) >= 0)
                {
                    Response.Write("<td style='background-color: #FFA333;'><b>" + Diff_OnRoll_St + "</b></td>");
                }
                else
                {
                    Response.Write("<td style='background-color: yellow;'><b>" + Diff_OnRoll_St + "</b></td>");
                }
                if (Convert.ToDecimal(DT_Comm.Rows[0]["Diff_W_Hrs"]) >= 0)
                {
                    Response.Write("<td style='background-color: #FFA333;'><b>" + DT_Comm.Rows[0]["Diff_W_Hrs"] + "</b></td>");
                }
                else
                {
                    Response.Write("<td style='background-color: yellow;'><b>" + DT_Comm.Rows[0]["Diff_W_Hrs"] + "</b></td>");
                }
                if (Convert.ToDecimal(DT_Comm.Rows[0]["Diff_M_Hrs"]) >= 0)
                {
                    Response.Write("<td style='background-color: #FFA333;'><b>" + DT_Comm.Rows[0]["Diff_M_Hrs"] + "</b></td>");
                }
                else
                {
                    Response.Write("<td style='background-color: yellow;'><b>" + DT_Comm.Rows[0]["Diff_M_Hrs"] + "</b></td>");
                }
            }
            else
            {
                Response.Write("<td>0</td>");
                Response.Write("<td>0</td>");
                Response.Write("<td>0</td>");
                Response.Write("<td>0</td>");
                Response.Write("<td>0</td>");
                Response.Write("<td>0</td>");
                Response.Write("<td>0</td>");
                Response.Write("<td>0</td>");
                Response.Write("<td>0</td>");
            }
            Response.Write("</tr>");
        }
        

        Response.Write("</table>");
        Response.End();
        Response.Clear();
    }

    private void Emp_Total_Work_Hours_Single_Day_Excel()
    {
        DataGrid GvExcel = new DataGrid();
        DataTable DT_Unit = new DataTable();
        DataTable DT_Comm = new DataTable();
        string Prev_Month_From_Date = "";
        string Prev_Month_To_Date = "";
        string Prev_Month_Name = "";
        string Curt_Month_Name = "";

        SSQL = "SELECT Convert(varchar(20), DATEADD(DAY, -1, convert(date,'" + Report_FromDate_Str + "',103)),103) AS Prev_Date";        
        DT_Comm = objdata.RptEmployeeMultipleDetails(SSQL);
        if (DT_Comm.Rows.Count != 0)
        {
            Prev_Month_From_Date = DT_Comm.Rows[0]["Prev_Date"].ToString();
            Prev_Month_To_Date = DT_Comm.Rows[0]["Prev_Date"].ToString();
            Prev_Month_Name = DT_Comm.Rows[0]["Prev_Date"].ToString();
            Curt_Month_Name = Report_FromDate_Str;
        }
        //Get Location Name Add
        SSQL = "Select * from (";
        SSQL = SSQL + " Select 2 as S_No, LocCode from Location_Mst where LocCode <> 'PRECOT - CO' And LocCode <> 'PRECOT - H'";
        SSQL = SSQL + " ) as P";
        SSQL = SSQL + " Order by S_No,LocCode Asc";
        DT_Unit = objdata.RptEmployeeMultipleDetails(SSQL);

        string attachment = "attachment;filename=MAN_HOURS_REPORT_DAILY.xls";
        Response.ClearContent();
        Response.AddHeader("content-disposition", attachment);
        Response.ContentType = "application/ms-excel";


        System.IO.StringWriter stw = new System.IO.StringWriter();
        HtmlTextWriter htextw = new HtmlTextWriter(stw);

        Response.Write("<table border='1'>");
        Response.Write("<tr align='center'>");
        Response.Write("<td colspan='10'><b>PREMIER LIMITED</b></td>");
        Response.Write("</tr>");

        Response.Write("<tr align='center'>");
        Response.Write("<td colspan='10'><b>WORKER - TOTAL MAN HOURS AND MAN DAYS :: PERIOD - " + Prev_Month_Name.ToUpper() + " TO " + Curt_Month_Name.ToUpper() + "</b></td>");
        Response.Write("</tr>");

        Response.Write("<tr align='center'>");

        Response.Write("<td rowspan='2'><b>S.NO</b></td><td rowspan='2'><b>UNIT NAME</b></td>");

        Response.Write("<td rowspan='2' colspan='3'>");
        Response.Write("<table border='1'><tr align='center'>");
        Response.Write("<td colspan='3'><b>" + Prev_Month_Name.ToUpper() + "</b></td>");
        Response.Write("</tr>");
        Response.Write("<tr align='center'>");
        Response.Write("<td><b>ONROLL STRENGTH</b></td><td><b>MAN HOURS</b></td><td><b>MAN DAYS</b></td>");
        Response.Write("</tr></table>");
        Response.Write("</td>");

        Response.Write("<td rowspan='2' colspan='3'>");
        Response.Write("<table border='1'><tr align='center'>");
        Response.Write("<td colspan='3'><b>" + Curt_Month_Name + "</b></td>");
        Response.Write("</tr>");
        Response.Write("<tr align='center'>");
        Response.Write("<td><b>ONROLL STRENGTH</b></td><td><b>MAN HOURS</b></td><td><b>MAN DAYS</b></td>");
        Response.Write("</tr></table>");
        Response.Write("</td>");

        Response.Write("<td rowspan='2' colspan='2'>");
        Response.Write("<table border='1'><tr align='center'>");
        Response.Write("<td colspan='2'><b>DIFFERENCE (+ OR -)</b></td>");
        Response.Write("</tr>");
        Response.Write("<tr align='center'>");
        Response.Write("<td><b>MAN HOURS</b></td><td><b>MAN DAYS</b></td>");
        Response.Write("</tr></table>");
        Response.Write("</td>");

        Response.Write("</tr>");
        Response.Write("</table>");

        Response.Write("<table border='1'>");
        for (int i = 0; i < DT_Unit.Rows.Count; i++)
        {
            Response.Write("<tr align='center'>");
            Response.Write("<td>" + (Convert.ToDecimal(i) + Convert.ToDecimal(1)).ToString() + "</td>");
            Response.Write("<td>" + DT_Unit.Rows[i]["LocCode"].ToString() + "</td>");
            DataTable DT_OnRoll = new DataTable();
            //Prev Month Roll
            SSQL = " Select isnull(Sum(Prev_On_Roll_St),0) as Prev_On_Roll_St,isnull(Sum(Curt_On_Roll_St),0) as Curt_On_Roll_St from (";
            SSQL = SSQL + " Select isnull(Sum(DOJ_Total_St) - Sum(Left_St), 0) as Prev_On_Roll_St,'0' as Curt_On_Roll_St from(";
            SSQL = SSQL + " Select Count(ExistingCode) as DOJ_Total_St, '0' as Left_St from Employee_Mst where CompCode = '" + SessionCcode + "' And LocCode = '" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
            SSQL = SSQL + " And Convert(Date, DOJ, 103) <= Convert(Date, '" + Prev_Month_To_Date + "', 103)";
            SSQL = SSQL + " And CatName in ('WORKER')";
            SSQL = SSQL + " union all";
            SSQL = SSQL + " Select '0' as DOJ_Total_St, Count(ExistingCode) as Left_St from Employee_Mst where CompCode = '" + SessionCcode + "' And LocCode = '" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
            SSQL = SSQL + " And Convert(Date, DOJ,103) <= Convert(Date, '" + Prev_Month_To_Date + "', 103)";
            SSQL = SSQL + " And CatName in ('WORKER')";
            SSQL = SSQL + " and convert(datetime, DOR,103) <= convert(datetime, '" + Prev_Month_To_Date + "', 103) And isActive = 'No'";
            SSQL = SSQL + " ) as V";
            SSQL = SSQL + " Union All";
            //Current Month
            SSQL = SSQL + " Select '0' as Prev_On_Roll_St,isnull(Sum(DOJ_Total_St) - Sum(Left_St), 0) as Curt_On_Roll_St from(";
            SSQL = SSQL + " Select Count(ExistingCode) as DOJ_Total_St, '0' as Left_St from Employee_Mst where CompCode = '" + SessionCcode + "' And LocCode = '" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
            SSQL = SSQL + " And Convert(Date, DOJ, 103) <= Convert(Date, '" + Report_ToDate_Str + "', 103)";
            SSQL = SSQL + " And CatName in ('WORKER')";
            SSQL = SSQL + " union all";
            SSQL = SSQL + " Select '0' as DOJ_Total_St, Count(ExistingCode) as Left_St from Employee_Mst where CompCode = '" + SessionCcode + "' And LocCode = '" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
            SSQL = SSQL + " And Convert(Date, DOJ,103) <= Convert(Date, '" + Report_ToDate_Str + "', 103)";
            SSQL = SSQL + " And CatName in ('WORKER')";
            SSQL = SSQL + " and convert(datetime, DOR,103) <= convert(datetime, '" + Report_ToDate_Str + "', 103) And isActive = 'No'";
            SSQL = SSQL + " ) as V";
            SSQL = SSQL + " ) as H";
            DT_OnRoll = objdata.RptEmployeeMultipleDetails(SSQL);
            

            //Get Result Worker
            SSQL = "Select isnull(Sum(Prev_Month_W_hrs),0) as Prev_Month_W_hrs,isnull(Sum(Prev_Month_W_Days),0) as Prev_Month_W_Days,";
            SSQL = SSQL + " isnull(Sum(Cur_M_W_hrs),0) as Cur_M_W_hrs,isnull(sum(Cur_M_W_Days),0) as Cur_M_W_Days,isnull(Sum(Cur_M_W_hrs),0) - isnull(Sum(Prev_Month_W_hrs),0) as Diff_W_Hrs,";
            SSQL = SSQL + " isnull(Sum(Cur_M_W_Days),0) - isnull(Sum(Prev_Month_W_Days),0) as Diff_M_Hrs from (";
            SSQL = SSQL + " Select Sum(cast(A.Total_Hrs as int)) as Prev_Month_W_hrs, Sum(A.Present) as Prev_Month_W_Days,";
            SSQL = SSQL + " '0' as Cur_M_W_hrs,'0' as Cur_M_W_Days from Logtime_Days A";
            SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode";
            SSQL = SSQL + " where A.LocCode='" + DT_Unit.Rows[i]["LocCode"].ToString() + "' And B.LocCode='" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
            SSQL = SSQL + " And B.CatName in ('WORKER')";
            SSQL = SSQL + " And Convert(Date,A.Attn_Date,103) >= Convert(Date,'" + Prev_Month_From_Date + "',103)";
            SSQL = SSQL + " And Convert(Date,A.Attn_Date,103) <= Convert(Date,'" + Prev_Month_To_Date + "',103) And A.Present <> 0";
            SSQL = SSQL + " union all";
            SSQL = SSQL + " Select '0' as Prev_Month_W_hrs,'0' as Prev_Month_W_Days, Sum(cast(A.Total_Hrs as int)) as Cur_M_W_hrs, ";
            SSQL = SSQL + " Sum(A.Present) as Cur_M_W_Days from Logtime_Days A";
            SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode";
            SSQL = SSQL + " where A.LocCode='" + DT_Unit.Rows[i]["LocCode"].ToString() + "' And B.LocCode='" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
            SSQL = SSQL + " And B.CatName in ('WORKER')";
            SSQL = SSQL + " And Convert(Date,A.Attn_Date,103) >= Convert(Date,'" + Report_FromDate_Str + "',103)";
            SSQL = SSQL + " And Convert(Date,A.Attn_Date,103) <= Convert(Date,'" + Report_ToDate_Str + "',103) And A.Present <> 0";
            SSQL = SSQL + " ) as P";
            DT_Comm = objdata.RptEmployeeMultipleDetails(SSQL);
            if (DT_Comm.Rows.Count != 0)
            {
                string Prev_OnRoll_St = "0";
                string Curt_OnRoll_St = "0";
                string Diff_OnRoll_St = "0";
                if (DT_OnRoll.Rows.Count != 0)
                {
                    Prev_OnRoll_St = DT_OnRoll.Rows[0]["Prev_On_Roll_St"].ToString();
                    Curt_OnRoll_St = DT_OnRoll.Rows[0]["Curt_On_Roll_St"].ToString();
                }
                Diff_OnRoll_St = (Convert.ToDecimal(Curt_OnRoll_St) - Convert.ToDecimal(Prev_OnRoll_St)).ToString();

                Response.Write("<td>" + Prev_OnRoll_St + "</td>");
                Response.Write("<td>" + DT_Comm.Rows[0]["Prev_Month_W_hrs"] + "</td>");
                Response.Write("<td>" + DT_Comm.Rows[0]["Prev_Month_W_Days"] + "</td>");
                Response.Write("<td>" + Curt_OnRoll_St + "</td>");
                Response.Write("<td>" + DT_Comm.Rows[0]["Cur_M_W_hrs"] + "</td>");
                Response.Write("<td>" + DT_Comm.Rows[0]["Cur_M_W_Days"] + "</td>");
                //if (Convert.ToDecimal(Diff_OnRoll_St) >= 0)
                //{
                //    Response.Write("<td style='background-color: #FFA333;'>" + Diff_OnRoll_St + "</td>");
                //}
                //else
                //{
                //    Response.Write("<td style='background-color: yellow;'>" + Diff_OnRoll_St + "</td>");
                //}
                if (Convert.ToDecimal(DT_Comm.Rows[0]["Diff_W_Hrs"]) >= 0)
                {
                    Response.Write("<td style='background-color: #FFA333;'><b>" + DT_Comm.Rows[0]["Diff_W_Hrs"] + "</b></td>");
                }
                else
                {
                    Response.Write("<td style='background-color: yellow;'><b>" + DT_Comm.Rows[0]["Diff_W_Hrs"] + "</b></td>");
                }
                if (Convert.ToDecimal(DT_Comm.Rows[0]["Diff_M_Hrs"]) >= 0)
                {
                    Response.Write("<td style='background-color: #FFA333;'><b>" + DT_Comm.Rows[0]["Diff_M_Hrs"] + "</b></td>");
                }
                else
                {
                    Response.Write("<td style='background-color: yellow;'><b>" + DT_Comm.Rows[0]["Diff_M_Hrs"] + "</b></td>");
                }
            }
            else
            {
                //Response.Write("<td>0</td>");
                Response.Write("<td>0</td>");
                Response.Write("<td>0</td>");
                Response.Write("<td>0</td>");
                Response.Write("<td>0</td>");
                Response.Write("<td>0</td>");
                Response.Write("<td>0</td>");
                Response.Write("<td>0</td>");
                Response.Write("<td>0</td>");
            }
            Response.Write("</tr>");
        }
        
        Response.Write("</table>");

        //Get Location Name Add
        SSQL = "Select * from (Select 1 as S_No, LocCode from Location_mst where LocCode='PRECOT - CO'";
        SSQL = SSQL + " union all";
        SSQL = SSQL + " Select 2 as S_No, LocCode from Location_Mst where LocCode <> 'PRECOT - CO' And LocCode <> 'PRECOT - H'";
        SSQL = SSQL + " ) as P";
        SSQL = SSQL + " Order by S_No,LocCode Asc";
        DT_Unit = objdata.RptEmployeeMultipleDetails(SSQL);

        Response.Write("<table border='1'>");
        Response.Write("<tr><td colspan='10'></td></tr>");
        Response.Write("<tr align='center'><td colspan='10'><b>STAFF - TOTAL MAN HOURS AND MAN DAYS :: PERIOD - " + Prev_Month_Name.ToUpper() + " to " + Curt_Month_Name.ToUpper() + "</b></td></tr>");
        Response.Write("</table>");

        Response.Write("<table border='1'>");
        Response.Write("<tr align='center'>");

        Response.Write("<td rowspan='2'><b>S.NO</b></td><td rowspan='2'><b>UNIT NAME</b></td>");

        Response.Write("<td rowspan='2' colspan='3'>");
        Response.Write("<table border='1'><tr align='center'>");
        Response.Write("<td colspan='3'><b>" + Prev_Month_Name.ToUpper() + "</b></td>");
        Response.Write("</tr>");
        Response.Write("<tr align='center'>");
        Response.Write("<td><b>ONROLL STRENGTH</b></td><td><b>MAN HOURS</b></td><td><b>MAN DAYS</b></td>");
        Response.Write("</tr></table>");
        Response.Write("</td>");

        Response.Write("<td rowspan='2' colspan='3'>");
        Response.Write("<table border='1'><tr align='center'>");
        Response.Write("<td colspan='3'><b>" + Curt_Month_Name.ToUpper() + "</b></td>");
        Response.Write("</tr>");
        Response.Write("<tr align='center'>");
        Response.Write("<td><b>ONROLL STRENGTH</b></td><td><b>MAN HOURS</b></td><td><b>MAN DAYS</b></td>");
        Response.Write("</tr></table>");
        Response.Write("</td>");

        Response.Write("<td rowspan='2' colspan='2'>");
        Response.Write("<table border='1'><tr align='center'>");
        Response.Write("<td colspan='2'><b>DIFFERENCE (+ OR -)</b></td>");
        Response.Write("</tr>");
        Response.Write("<tr align='center'>");
        Response.Write("<td><b>MAN HOURS</b></td><td><b>MAN DAYS</b></td>");
        Response.Write("</tr></table>");
        Response.Write("</td>");

        Response.Write("</tr>");
        Response.Write("</table>");

        Response.Write("<table border='1'>");

        for (int i = 0; i < DT_Unit.Rows.Count; i++)
        {
            Response.Write("<tr align='center'>");
            Response.Write("<td>" + (Convert.ToDecimal(i) + Convert.ToDecimal(1)).ToString() + "</td>");
            Response.Write("<td>" + DT_Unit.Rows[i]["LocCode"].ToString() + "</td>");

            DataTable DT_OnRoll = new DataTable();
            //Prev Month Roll
            SSQL = " Select isnull(Sum(Prev_On_Roll_St),0) as Prev_On_Roll_St,isnull(Sum(Curt_On_Roll_St),0) as Curt_On_Roll_St from (";
            SSQL = SSQL + " Select isnull(Sum(DOJ_Total_St) - Sum(Left_St), 0) as Prev_On_Roll_St,'0' as Curt_On_Roll_St from(";
            SSQL = SSQL + " Select Count(ExistingCode) as DOJ_Total_St, '0' as Left_St from Employee_Mst where CompCode = '" + SessionCcode + "' And LocCode = '" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
            SSQL = SSQL + " And Convert(Date, DOJ, 103) <= Convert(Date, '" + Prev_Month_To_Date + "', 103)";
            SSQL = SSQL + " And CatName in ('SUB-STAFF','STAFF')";
            SSQL = SSQL + " union all";
            SSQL = SSQL + " Select '0' as DOJ_Total_St, Count(ExistingCode) as Left_St from Employee_Mst where CompCode = '" + SessionCcode + "' And LocCode = '" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
            SSQL = SSQL + " And Convert(Date, DOJ,103) <= Convert(Date, '" + Prev_Month_To_Date + "', 103)";
            SSQL = SSQL + " And CatName in ('SUB-STAFF','STAFF')";
            SSQL = SSQL + " and convert(datetime, DOR,103) <= convert(datetime, '" + Prev_Month_To_Date + "', 103) And isActive = 'No'";
            SSQL = SSQL + " ) as V";
            SSQL = SSQL + " Union All";
            //Current Month
            SSQL = SSQL + " Select '0' as Prev_On_Roll_St,isnull(Sum(DOJ_Total_St) - Sum(Left_St), 0) as Curt_On_Roll_St from(";
            SSQL = SSQL + " Select Count(ExistingCode) as DOJ_Total_St, '0' as Left_St from Employee_Mst where CompCode = '" + SessionCcode + "' And LocCode = '" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
            SSQL = SSQL + " And Convert(Date, DOJ, 103) <= Convert(Date, '" + Report_ToDate_Str + "', 103)";
            SSQL = SSQL + " And CatName in ('SUB-STAFF','STAFF')";
            SSQL = SSQL + " union all";
            SSQL = SSQL + " Select '0' as DOJ_Total_St, Count(ExistingCode) as Left_St from Employee_Mst where CompCode = '" + SessionCcode + "' And LocCode = '" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
            SSQL = SSQL + " And Convert(Date, DOJ,103) <= Convert(Date, '" + Report_ToDate_Str + "', 103)";
            SSQL = SSQL + " And CatName in ('SUB-STAFF','STAFF')";
            SSQL = SSQL + " and convert(datetime, DOR,103) <= convert(datetime, '" + Report_ToDate_Str + "', 103) And isActive = 'No'";
            SSQL = SSQL + " ) as V";
            SSQL = SSQL + " ) as H";
            DT_OnRoll = objdata.RptEmployeeMultipleDetails(SSQL);

            //Get Staff Result
            SSQL = "Select isnull(Sum(Prev_Month_W_hrs),0) as Prev_Month_W_hrs,isnull(Sum(Prev_Month_W_Days),0) as Prev_Month_W_Days,";
            SSQL = SSQL + " isnull(Sum(Cur_M_W_hrs),0) as Cur_M_W_hrs,isnull(sum(Cur_M_W_Days),0) as Cur_M_W_Days,isnull(Sum(Cur_M_W_hrs),0) - isnull(Sum(Prev_Month_W_hrs),0) as Diff_W_Hrs,";
            SSQL = SSQL + " isnull(Sum(Cur_M_W_Days),0) - isnull(Sum(Prev_Month_W_Days),0) as Diff_M_Hrs from (";
            SSQL = SSQL + " Select Sum(cast(A.Total_Hrs as int)) as Prev_Month_W_hrs, Sum(A.Present) as Prev_Month_W_Days,";
            SSQL = SSQL + " '0' as Cur_M_W_hrs,'0' as Cur_M_W_Days from Logtime_Days A";
            SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode";
            SSQL = SSQL + " where A.LocCode='" + DT_Unit.Rows[i]["LocCode"].ToString() + "' And B.LocCode='" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
            SSQL = SSQL + " And B.CatName in ('SUB-STAFF','STAFF')";
            SSQL = SSQL + " And Convert(Date,A.Attn_Date,103) >= Convert(Date,'" + Prev_Month_From_Date + "',103)";
            SSQL = SSQL + " And Convert(Date,A.Attn_Date,103) <= Convert(Date,'" + Prev_Month_To_Date + "',103) And A.Present <> 0";
            SSQL = SSQL + " union all";
            SSQL = SSQL + " Select '0' as Prev_Month_W_hrs,'0' as Prev_Month_W_Days, Sum(cast(A.Total_Hrs as int)) as Cur_M_W_hrs, ";
            SSQL = SSQL + " Sum(A.Present) as Cur_M_W_Days from Logtime_Days A";
            SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode";
            SSQL = SSQL + " where A.LocCode='" + DT_Unit.Rows[i]["LocCode"].ToString() + "' And B.LocCode='" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
            SSQL = SSQL + " And B.CatName in ('SUB-STAFF','STAFF')";
            SSQL = SSQL + " And Convert(Date,A.Attn_Date,103) >= Convert(Date,'" + Report_FromDate_Str + "',103)";
            SSQL = SSQL + " And Convert(Date,A.Attn_Date,103) <= Convert(Date,'" + Report_ToDate_Str + "',103) And A.Present <> 0";
            SSQL = SSQL + " ) as P";
            DT_Comm = objdata.RptEmployeeMultipleDetails(SSQL);
            if (DT_Comm.Rows.Count != 0)
            {
                string Prev_OnRoll_St = "0";
                string Curt_OnRoll_St = "0";
                string Diff_OnRoll_St = "0";
                if (DT_OnRoll.Rows.Count != 0)
                {
                    Prev_OnRoll_St = DT_OnRoll.Rows[0]["Prev_On_Roll_St"].ToString();
                    Curt_OnRoll_St = DT_OnRoll.Rows[0]["Curt_On_Roll_St"].ToString();
                }
                Diff_OnRoll_St = (Convert.ToDecimal(Curt_OnRoll_St) - Convert.ToDecimal(Prev_OnRoll_St)).ToString();

                Response.Write("<td>" + Prev_OnRoll_St + "</td>");
                Response.Write("<td>" + DT_Comm.Rows[0]["Prev_Month_W_hrs"] + "</td>");
                Response.Write("<td>" + DT_Comm.Rows[0]["Prev_Month_W_Days"] + "</td>");
                Response.Write("<td>" + Curt_OnRoll_St + "</td>");
                Response.Write("<td>" + DT_Comm.Rows[0]["Cur_M_W_hrs"] + "</td>");
                Response.Write("<td>" + DT_Comm.Rows[0]["Cur_M_W_Days"] + "</td>");
                //if (Convert.ToDecimal(Diff_OnRoll_St) >= 0)
                //{
                //    Response.Write("<td style='background-color: #FFA333;'>" + Diff_OnRoll_St + "</td>");
                //}
                //else
                //{
                //    Response.Write("<td style='background-color: yellow;'>" + Diff_OnRoll_St + "</td>");
                //}
                if (Convert.ToDecimal(DT_Comm.Rows[0]["Diff_W_Hrs"]) >= 0)
                {
                    Response.Write("<td style='background-color: #FFA333;'><b>" + DT_Comm.Rows[0]["Diff_W_Hrs"] + "</b></td>");
                }
                else
                {
                    Response.Write("<td style='background-color: yellow;'><b>" + DT_Comm.Rows[0]["Diff_W_Hrs"] + "</b></td>");
                }
                if (Convert.ToDecimal(DT_Comm.Rows[0]["Diff_M_Hrs"]) >= 0)
                {
                    Response.Write("<td style='background-color: #FFA333;'><b>" + DT_Comm.Rows[0]["Diff_M_Hrs"] + "</b></td>");
                }
                else
                {
                    Response.Write("<td style='background-color: yellow;'><b>" + DT_Comm.Rows[0]["Diff_M_Hrs"] + "</b></td>");
                }
            }
            else
            {
                //Response.Write("<td>0</td>");
                Response.Write("<td>0</td>");
                Response.Write("<td>0</td>");
                Response.Write("<td>0</td>");
                Response.Write("<td>0</td>");
                Response.Write("<td>0</td>");
                Response.Write("<td>0</td>");
                Response.Write("<td>0</td>");
                Response.Write("<td>0</td>");
            }
            Response.Write("</tr>");
        }

        Response.Write("</table>");
        Response.End();
        Response.Clear();
    }

    private void Emp_Attrition_Report_Excel()
    {
        DataGrid GvExcel = new DataGrid();
        DataTable DT_Month = new DataTable();
        DataTable DT_Comm = new DataTable();
        string Prev_Month_From_Date = "";
        string Prev_Month_To_Date = "";
        string Prev_Month_Name = "";
        string Curt_Month_Name = "";

        SSQL = "Select Month_No,Left(Month_Name,3) + '-' + cast(YearName as varchar(20)) as Month_Name,YearName,Report_From_Date,";
        SSQL = SSQL + " Convert(varchar(20),EOMONTH(Convert(date,Report_From_Date,103)),103) as Report_To_Date from (";
        SSQL = SSQL + " Select Distinct Datename(Month,Attn_Date) as Month_Name,Year(Attn_Date) as YearName,DATEPART(mm,Attn_Date) as Month_No,";
        SSQL = SSQL + " (case when len(DATEPART(mm,Attn_Date))=1 then ('01/0' + cast(DATEPART(mm,Attn_Date) as varchar(20)) + '/' + cast(Year(Attn_Date) as varchar(20))) ";
        SSQL = SSQL + " else ('01/' + cast(DATEPART(mm,Attn_Date) as varchar(20)) + '/' + cast(Year(Attn_Date) as varchar(20))) end) as Report_From_Date";
        SSQL = SSQL + " from Logtime_days where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        SSQL = SSQL + " And CONVERT(date,Attn_Date,103) >= CONVERT(date,'" + Report_FromDate_Str + "',103) ";
        SSQL = SSQL + " And CONVERT(date,Attn_Date,103) <= CONVERT(date,'" + Report_ToDate_Str + "',103) ";
        SSQL = SSQL + " ) as P Order by Month_No";
        DT_Month = objdata.RptEmployeeMultipleDetails(SSQL);
        if (DT_Month.Rows.Count !=0)
        {
            string attachment = "attachment;filename=EMPLOYEE_ATTRITION_UNIT_WISE.xls";
            Response.ClearContent();
            Response.AddHeader("content-disposition", attachment);
            Response.ContentType = "application/ms-excel";


            System.IO.StringWriter stw = new System.IO.StringWriter();
            HtmlTextWriter htextw = new HtmlTextWriter(stw);

            Response.Write("<table border='1'>");
            Response.Write("<tr align='center'>");
            Response.Write("<td colspan='7'><b>PREMIER LIMITED</b></td>");
            Response.Write("</tr>");
            string OnRoll_St_Prev_Val = "0";
            if (SessionLcode.ToString().ToUpper() != "PRECOT - CO".ToString().ToUpper())
            {
                //WORKER
                Response.Write("<tr align='center'>");
                Response.Write("<td colspan='7'><b>" + SessionLcode.ToUpper() + " :: WORKER ATTRITION REPORT :: PERIOD - " + DT_Month.Rows[0]["Month_Name"].ToString().ToUpper() + " TO " + DT_Month.Rows[DT_Month.Rows.Count - 1]["Month_Name"].ToString().ToUpper() + "</b></td>");
                Response.Write("</tr>");

                Response.Write("<tr align='center'>");
                Response.Write("<td><b>S.NO</b></td><td><b>MONTH</b></td><td><b>ONROLL STRENGTH</b></td>");
                Response.Write("<td><b>EMPLOYEE LEFT</b></td><td><b>EMPLOYEE JOINED</b></td><td><b>CLOSING STRENGTH</b></td>");
                Response.Write("<td><b>ATTRITION %</b></td>");
                Response.Write("</tr>");
                OnRoll_St_Prev_Val = "0";
                for (int i = 0; i < DT_Month.Rows.Count; i++)
                {
                    //if (i == 0) { OnRoll_St_Prev_Val = DT_Comm.Rows[0]["On_Roll_St"].ToString(); }

                    Response.Write("<tr align='center'>");
                    Response.Write("<td>" + (Convert.ToDecimal(i) + Convert.ToDecimal(1)).ToString() + "</td>");
                    Response.Write("<td>" + DT_Month.Rows[i]["Month_Name"].ToString().ToUpper() + "</td>");

                    //Get Result
                    SSQL = "Select isnull(Sum(On_Roll_St),0) as On_Roll_St,isnull(sum(Left_Emp_St),0) as Left_Emp_St,isnull(sum(Emp_Join_St),0) as Emp_Join_St,";
                    SSQL = SSQL + " isnull(((Sum(On_Roll_St) + Sum(Emp_Join_St))-Sum(Left_Emp_St)),0) as Close_St,";
                    SSQL = SSQL + " (case when ((Sum(On_Roll_St) + Sum(Emp_Join_St))-Sum(Left_Emp_St))=0 then 0.00";
                    SSQL = SSQL + " else cast(((sum(Left_Emp_St) / ((Sum(On_Roll_St) + Sum(Emp_Join_St))-Sum(Left_Emp_St))) * 100) as decimal(18,2)) end) as Emp_Attr_Percent";
                    SSQL = SSQL + " from (";
                    SSQL = SSQL + " Select isnull(Count(ExistingCode),0) as On_Roll_St,0 as Left_Emp_St,0 as Emp_Join_St  from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And Convert(Date,DOJ,103) < Convert(Date,'" + DT_Month.Rows[i]["Report_From_Date"].ToString() + "',103) And CatName in ('WORKER')";
                    SSQL = SSQL + " and (convert(datetime,DOR,105) > convert(datetime,'" + DT_Month.Rows[i]["Report_From_Date"].ToString() + "', 103) or isActive='Yes')";
                    SSQL = SSQL + " Union all";
                    SSQL = SSQL + " Select 0 as On_Roll_St,isnull(Count(ExistingCode),0) as Left_Emp_St,0 as Emp_Join_St from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And Convert(Date,DOJ,103) <= Convert(Date,'" + DT_Month.Rows[i]["Report_To_Date"].ToString() + "',103) And CatName in ('WORKER')";
                    SSQL = SSQL + " and convert(datetime,DOR,105) >= convert(datetime,'" + DT_Month.Rows[i]["Report_From_Date"].ToString() + "', 103) ";
                    SSQL = SSQL + " and convert(datetime,DOR,105) <= convert(datetime,'" + DT_Month.Rows[i]["Report_To_Date"].ToString() + "', 103) And isActive='No'";
                    SSQL = SSQL + " Union all";
                    SSQL = SSQL + " Select 0 as On_Roll_St,0 as Left_Emp_St,isnull(Count(ExistingCode),0) as Emp_Join_St from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And CatName in ('WORKER')";
                    SSQL = SSQL + " and convert(datetime,DOJ,105) >= convert(datetime,'" + DT_Month.Rows[i]["Report_From_Date"].ToString() + "', 103) ";
                    SSQL = SSQL + " and convert(datetime,DOJ,105) <= convert(datetime,'" + DT_Month.Rows[i]["Report_To_Date"].ToString() + "', 103)";
                    SSQL = SSQL + " and (convert(datetime,DOR,105) > convert(datetime,'" + DT_Month.Rows[i]["Report_To_Date"].ToString() + "', 103)  or isActive='Yes')";
                    SSQL = SSQL + " ) as P";
                    DT_Comm = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_Comm.Rows.Count != 0)
                    {
                        if (i == 0) { OnRoll_St_Prev_Val = DT_Comm.Rows[0]["On_Roll_St"].ToString(); }
                        Response.Write("<td>" + OnRoll_St_Prev_Val + "</td>");
                        Response.Write("<td>" + DT_Comm.Rows[0]["Left_Emp_St"].ToString() + "</td>");
                        Response.Write("<td>" + DT_Comm.Rows[0]["Emp_Join_St"].ToString() + "</td>");


                        string Closing_St_Str = ((Convert.ToDecimal(OnRoll_St_Prev_Val) + Convert.ToDecimal(DT_Comm.Rows[0]["Emp_Join_St"].ToString())) - Convert.ToDecimal(DT_Comm.Rows[0]["Left_Emp_St"].ToString())).ToString();
                        Response.Write("<td>" + Closing_St_Str + "</td>");

                        string Left_St_Str = DT_Comm.Rows[0]["Left_Emp_St"].ToString();
                        string Final_Attrition_Str = "0.00";
                        string Tollarnace_St_Str = ((Convert.ToDecimal(OnRoll_St_Prev_Val) * Convert.ToDecimal(5)) / 100).ToString();
                        Tollarnace_St_Str = (Math.Round(Convert.ToDecimal(Tollarnace_St_Str), 0, MidpointRounding.AwayFromZero)).ToString();
                        string Differents_Check_St = (Convert.ToDecimal(OnRoll_St_Prev_Val) - Convert.ToDecimal(Tollarnace_St_Str)).ToString();

                        if (Convert.ToDecimal(Closing_St_Str) != 0 && Convert.ToDecimal(Left_St_Str) != 0)
                        {
                            Final_Attrition_Str = ((Convert.ToDecimal(Left_St_Str) / Convert.ToDecimal(Closing_St_Str)) * 100).ToString();
                            Final_Attrition_Str = (Math.Round(Convert.ToDecimal(Final_Attrition_Str), 2, MidpointRounding.ToEven)).ToString();
                        }
                        //
                        if (Convert.ToDecimal(Closing_St_Str) >= Convert.ToDecimal(Differents_Check_St))
                        {
                            Response.Write("<td style='color: #4CAF50;'><span>&#8593;</span>" + Final_Attrition_Str + "</td>");
                        }
                        else
                        {
                            Response.Write("<td style='color: #ff0000;'><span>&#8595;</span>" + Final_Attrition_Str + "</td>");
                        }

                        OnRoll_St_Prev_Val = Closing_St_Str;
                    }
                    else
                    {
                        Response.Write("<td>0</td>");
                        Response.Write("<td>0</td>");
                        Response.Write("<td>0</td>");
                        Response.Write("<td>0</td>");
                        Response.Write("<td>0</td>");
                    }
                    Response.Write("</tr>");
                }
            }
            OnRoll_St_Prev_Val = "0";
            Response.Write("</table>");
            //Staff
            Response.Write("<table border='1'>");
            if (SessionLcode.ToString().ToUpper() != "PRECOT - CO".ToString().ToUpper())
            {
                Response.Write("<tr><td colspan='7'></td></tr>");
            }
            Response.Write("<tr align='center'><td colspan='7'><b>" + SessionLcode.ToUpper() + " :: STAFF ATTRITION REPORT :: PERIOD - " + DT_Month.Rows[0]["Month_Name"].ToString().ToUpper() + " TO " + DT_Month.Rows[DT_Month.Rows.Count-1]["Month_Name"].ToString().ToUpper() + "</b></td></tr>");

            Response.Write("<tr align='center'>");
            Response.Write("<td><b>S.NO</b></td><td><b>MONTH</b></td><td><b>ONROLL STRENGTH</b></td>");
            Response.Write("<td><b>EMPLOYEE LEFT</b></td><td><b>EMPLOYEE JOINED</b></td><td><b>CLOSING STRENGTH</b></td>");
            Response.Write("<td><b>ATTRITION %</b></td>");
            Response.Write("</tr>");
            for (int i = 0; i < DT_Month.Rows.Count; i++)
            {
                Response.Write("<tr align='center'>");
                Response.Write("<td>" + (Convert.ToDecimal(i) + Convert.ToDecimal(1)).ToString() + "</td>");
                Response.Write("<td>" + DT_Month.Rows[i]["Month_Name"].ToString().ToUpper() + "</td>");

                //Get Result
                SSQL = "Select isnull(Sum(On_Roll_St),0) as On_Roll_St,isnull(sum(Left_Emp_St),0) as Left_Emp_St,isnull(sum(Emp_Join_St),0) as Emp_Join_St,";
                SSQL = SSQL + " isnull(((Sum(On_Roll_St) + Sum(Emp_Join_St))-Sum(Left_Emp_St)),0) as Close_St,";
                SSQL = SSQL + " (case when ((Sum(On_Roll_St) + Sum(Emp_Join_St))-Sum(Left_Emp_St))=0 then 0.00";
                SSQL = SSQL + " else cast(((sum(Left_Emp_St) / ((Sum(On_Roll_St) + Sum(Emp_Join_St))-Sum(Left_Emp_St))) * 100) as decimal(18,2)) end) as Emp_Attr_Percent";
                SSQL = SSQL + " from (";
                SSQL = SSQL + " Select isnull(Count(ExistingCode),0) as On_Roll_St,0 as Left_Emp_St,0 as Emp_Join_St  from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                SSQL = SSQL + " And Convert(Date,DOJ,103) < Convert(Date,'" + DT_Month.Rows[i]["Report_From_Date"].ToString() + "',103) And CatName in ('SUB-STAFF','STAFF')";
                SSQL = SSQL + " and (convert(datetime,DOR,105) > convert(datetime,'" + DT_Month.Rows[i]["Report_From_Date"].ToString() + "', 103) or isActive='Yes')";
                SSQL = SSQL + " Union all";
                SSQL = SSQL + " Select 0 as On_Roll_St,isnull(Count(ExistingCode),0) as Left_Emp_St,0 as Emp_Join_St from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                SSQL = SSQL + " And Convert(Date,DOJ,103) <= Convert(Date,'" + DT_Month.Rows[i]["Report_To_Date"].ToString() + "',103) And CatName in ('SUB-STAFF','STAFF')";
                SSQL = SSQL + " and convert(datetime,DOR,105) >= convert(datetime,'" + DT_Month.Rows[i]["Report_From_Date"].ToString() + "', 103) ";
                SSQL = SSQL + " and convert(datetime,DOR,105) <= convert(datetime,'" + DT_Month.Rows[i]["Report_To_Date"].ToString() + "', 103) And isActive='No'";
                SSQL = SSQL + " Union all";
                SSQL = SSQL + " Select 0 as On_Roll_St,0 as Left_Emp_St,isnull(Count(ExistingCode),0) as Emp_Join_St from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                SSQL = SSQL + " And CatName in ('SUB-STAFF','STAFF')";
                SSQL = SSQL + " and convert(datetime,DOJ,105) >= convert(datetime,'" + DT_Month.Rows[i]["Report_From_Date"].ToString() + "', 103) ";
                SSQL = SSQL + " and convert(datetime,DOJ,105) <= convert(datetime,'" + DT_Month.Rows[i]["Report_To_Date"].ToString() + "', 103)";
                SSQL = SSQL + " and (convert(datetime,DOR,105) > convert(datetime,'" + DT_Month.Rows[i]["Report_To_Date"].ToString() + "', 103)  or isActive='Yes')";
                SSQL = SSQL + " ) as P";
                DT_Comm = objdata.RptEmployeeMultipleDetails(SSQL);
                if (DT_Comm.Rows.Count != 0)
                {
                    if (i == 0) { OnRoll_St_Prev_Val = DT_Comm.Rows[0]["On_Roll_St"].ToString(); }
                    Response.Write("<td>" + OnRoll_St_Prev_Val + "</td>");
                    Response.Write("<td>" + DT_Comm.Rows[0]["Left_Emp_St"].ToString() + "</td>");
                    Response.Write("<td>" + DT_Comm.Rows[0]["Emp_Join_St"].ToString() + "</td>");


                    string Closing_St_Str = ((Convert.ToDecimal(OnRoll_St_Prev_Val) + Convert.ToDecimal(DT_Comm.Rows[0]["Emp_Join_St"].ToString())) - Convert.ToDecimal(DT_Comm.Rows[0]["Left_Emp_St"].ToString())).ToString();
                    Response.Write("<td>" + Closing_St_Str + "</td>");

                    string Left_St_Str = DT_Comm.Rows[0]["Left_Emp_St"].ToString();
                    string Final_Attrition_Str = "0.00";
                    string Tollarnace_St_Str = ((Convert.ToDecimal(OnRoll_St_Prev_Val) * Convert.ToDecimal(5)) / 100).ToString();
                    Tollarnace_St_Str = (Math.Round(Convert.ToDecimal(Tollarnace_St_Str), 0, MidpointRounding.AwayFromZero)).ToString();
                    string Differents_Check_St = (Convert.ToDecimal(OnRoll_St_Prev_Val) - Convert.ToDecimal(Tollarnace_St_Str)).ToString();

                    if (Convert.ToDecimal(Closing_St_Str) != 0 && Convert.ToDecimal(Left_St_Str) != 0)
                    {
                        Final_Attrition_Str = ((Convert.ToDecimal(Left_St_Str) / Convert.ToDecimal(Closing_St_Str)) * 100).ToString();
                        Final_Attrition_Str = (Math.Round(Convert.ToDecimal(Final_Attrition_Str), 2, MidpointRounding.ToEven)).ToString();
                    }
                    //
                    if (Convert.ToDecimal(Closing_St_Str) >= Convert.ToDecimal(Differents_Check_St))
                    {
                        Response.Write("<td style='color: #4CAF50;'><span>&#8593;</span>" + Final_Attrition_Str + "</td>");
                    }
                    else
                    {
                        Response.Write("<td style='color: #ff0000;'><span>&#8595;</span>" + Final_Attrition_Str + "</td>");
                    }

                    OnRoll_St_Prev_Val = Closing_St_Str;

                }
                else
                {
                    Response.Write("<td>0</td>");
                    Response.Write("<td>0</td>");
                    Response.Write("<td>0</td>");
                    Response.Write("<td>0</td>");
                    Response.Write("<td>0</td>");
                }
                Response.Write("</tr>");
            }
            

            Response.Write("</table>");
            Response.End();
            Response.Clear();
        }
    }

    private void Emp_All_Unit_Attrition_Report_Excel()
    {
        DataGrid GvExcel = new DataGrid();
        DataTable DT_Unit = new DataTable();
        DataTable DT_Comm = new DataTable();
        string Prev_Month_From_Date = "";
        string Prev_Month_To_Date = "";
        string Prev_Month_Name = "";
        string Curt_Month_Name = "";

        SSQL = "Select Datename(Month,Convert(date,'" + Report_FromDate_Str + "',103)) + ' ' + cast(Year(Convert(Date,'" + Report_FromDate_Str + "',103)) as varchar(10)) as Curr_M_Name";
        DT_Comm = objdata.RptEmployeeMultipleDetails(SSQL);
        if (DT_Comm.Rows.Count !=0)
        {
            Curt_Month_Name = DT_Comm.Rows[0]["Curr_M_Name"].ToString();
        }
        //Get Location Name Add
        SSQL = "Select * from (";
        SSQL = SSQL + " Select 2 as S_No, LocCode from Location_Mst where LocCode <> 'PRECOT - CO' And LocCode <> 'PRECOT - H'";
        SSQL = SSQL + " ) as P";
        SSQL = SSQL + " Order by S_No,LocCode Asc";
        DT_Unit = objdata.RptEmployeeMultipleDetails(SSQL);

        
        if (DT_Unit.Rows.Count != 0)
        {
            string attachment = "attachment;filename=EMPLOYEE_ATTRITION_CONSOLIDATED.xls";
            Response.ClearContent();
            Response.AddHeader("content-disposition", attachment);
            Response.ContentType = "application/ms-excel";


            System.IO.StringWriter stw = new System.IO.StringWriter();
            HtmlTextWriter htextw = new HtmlTextWriter(stw);

            Response.Write("<table border='1'>");
            Response.Write("<tr align='center'>");
            Response.Write("<td colspan='12'><b>PREMIER LIMITED</b></td>");
            Response.Write("</tr>");

            Response.Write("<tr align='center'>");
            Response.Write("<td colspan='12'><b>WORKER ATTRITION REPORT :: PERIOD - " + Curt_Month_Name.ToUpper() + "</b></td>");
            Response.Write("</tr>");

            Response.Write("<tr align='center'>");
            Response.Write("<td><b>S.NO</b></td><td><b>UNIT</b></td><td><b>FIXED STRENGTH</b></td>");
            Response.Write("<td><b>ONROLL STRENGTH</b></td><td><b>PRESENT STRENGTH</b></td><td><b>PROD.ATTRITION</b></td>");
            Response.Write("<td><b>PRESENT %</b></td><td><b>ABSENT %</b></td><td><b>LEFT EMPLOYEE</b></td>");
            Response.Write("<td><b>NEW JOIN</b></td><td><b>CLOSING</b></td><td><b>ATTRITION %</b></td>");
            Response.Write("</tr>");

            for (int i = 0; i < DT_Unit.Rows.Count; i++)
            {
                Response.Write("<tr align='center'>");
                Response.Write("<td>" + (Convert.ToDecimal(i) + Convert.ToDecimal(1)).ToString() + "</td>");
                Response.Write("<td>" + DT_Unit.Rows[i]["LocCode"].ToString() + "</td>");

                //Get Worker Result
                SSQL = "Select isnull(Sum(Staff_Strength),0) as Staff_Strength,isnull(Sum(On_Roll_St),0) as On_Roll_St,isnull(Sum(Present_Count),0) as Present_Count,";
                SSQL = SSQL + " isnull(Sum(Left_St),0) as Left_St,isnull(Sum(New_Join),0) as New_Join from (";
                //--Fixed St
                SSQL = SSQL + " Select isnull(sum(cast(Worker_Dept_Strength as int)),0) as Staff_Strength,'0' as On_Roll_St,'0' as Present_Count,'0' as Left_St,'0' as New_Join from Unit_Worker_Fixed_Strength where Ccode='" + SessionCcode + "' And Lcode='" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
                SSQL = SSQL + " Union all";
                //onRoll St
                SSQL = SSQL + " Select '0' as Staff_Strength,isnull(Sum(DOJ_Total_St)-Sum(Left_St),0) as On_Roll_St,'0' as Present_Count,'0' as Left_St,'0' as New_Join from (";
                SSQL = SSQL + " Select Count(ExistingCode) as DOJ_Total_St,'0' as Left_St from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
                SSQL = SSQL + " And Convert(Date,DOJ,103) < Convert(Date,'" + Report_FromDate_Str + "',103) ";
                SSQL = SSQL + " And CatName in ('WORKER')";
                SSQL = SSQL + " union all";
                SSQL = SSQL + " Select '0' as DOJ_Total_St, Count(ExistingCode) as Left_St from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
                SSQL = SSQL + " And Convert(Date,DOJ,103) < Convert(Date,'" + Report_FromDate_Str + "',103)";
                SSQL = SSQL + " And CatName in ('WORKER')";
                SSQL = SSQL + " and convert(datetime,DOR,103) < convert(datetime,'" + Report_FromDate_Str + "', 103) And isActive='No'";
                SSQL = SSQL + " ) as V";
                SSQL = SSQL + " union all";
                //--Prsent St
                SSQL = SSQL + " Select '0' as Staff_Strength,'0' as On_Roll_St,Avg(P_C) as Present_Count,'0' as Left_St,'0' as New_Join from (";
                SSQL = SSQL + " Select A.Attn_Date_Str,Count(A.ExistingCode) as P_C from Logtime_Days A";
                SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode";
                SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + DT_Unit.Rows[i]["LocCode"].ToString() + "' And B.CompCode='" + SessionCcode + "' And B.LocCode='" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
                SSQL = SSQL + " And B.CatName in ('WORKER') And A.Present <> '0'";
                SSQL = SSQL + " And Convert(date,Attn_Date,103) >= Convert(date,'" + Report_FromDate_Str + "',103)";
                SSQL = SSQL + " And Convert(date,Attn_Date,103) <= Convert(date,'" + Report_ToDate_Str + "',103)";
                SSQL = SSQL + " group by A.Attn_Date_Str";
                SSQL = SSQL + " ) as P";
                SSQL = SSQL + " union all";
                //--Left Emp
                SSQL = SSQL + " Select '0' as Staff_Strength,'0' as On_Roll_St,'0' as Present_Count,Count(ExistingCode) as Left_St,'0' as New_Join from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
                SSQL = SSQL + " and convert(datetime,DOJ,103) <= convert(datetime,'" + Report_ToDate_Str + "', 103)";
                SSQL = SSQL + " And CatName in ('WORKER')";
                SSQL = SSQL + " and convert(datetime,DOR,103) >= convert(datetime,'" + Report_FromDate_Str + "', 103) ";
                SSQL = SSQL + " and convert(datetime,DOR,103) <= convert(datetime,'" + Report_ToDate_Str + "', 103) ";
                SSQL = SSQL + " And isActive='No'";
                SSQL = SSQL + " union all";
                //--New Join
                SSQL = SSQL + " Select '0' as Staff_Strength,'0' as On_Roll_St,'0' as Present_Count,'0' as Left_St,isnull((Sum(New_Join) + Sum(New_Join_Left)),0) as New_Join from (";
                SSQL = SSQL + " Select Count(ExistingCode) as New_Join,'0' as New_Join_Left from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
                SSQL = SSQL + " and convert(datetime,DOJ,103) >= convert(datetime,'" + Report_FromDate_Str + "', 103) ";
                SSQL = SSQL + " and convert(datetime,DOJ,103) <= convert(datetime,'" + Report_ToDate_Str + "', 103) ";
                SSQL = SSQL + " And CatName in ('WORKER') And IsActive='Yes'";
                SSQL = SSQL + " union all";
                SSQL = SSQL + " Select '0' as New_Join,Count(ExistingCode) as New_Join_Left from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
                SSQL = SSQL + " and convert(datetime,DOJ,103) >= convert(datetime,'" + Report_FromDate_Str + "', 103) ";
                SSQL = SSQL + " and convert(datetime,DOJ,103) <= convert(datetime,'" + Report_ToDate_Str + "', 103) ";
                SSQL = SSQL + " And CatName in ('WORKER')";
                SSQL = SSQL + " and convert(datetime,DOR,103) > convert(datetime,'" + Report_ToDate_Str + "', 103) And isActive='No'";
                SSQL = SSQL + " ) as V";
                SSQL = SSQL + " ) as H";
                DT_Comm = objdata.RptEmployeeMultipleDetails(SSQL);
                if (DT_Comm.Rows.Count != 0)
                {
                    string Fixed_St_Range_From = "0";
                    string Fixed_St_Range_To = "0";
                    string OnRoll_St_Range_From = "0";
                    string OnRoll_St_Range_To = "0";
                    string Fixed_Tollorance_Val = "0";
                    string OnRoll_Tollorance_Val = "0";
                    Fixed_Tollorance_Val = ((Convert.ToDecimal(DT_Comm.Rows[0]["Staff_Strength"].ToString()) * Convert.ToDecimal(5)) / 100).ToString();
                    Fixed_Tollorance_Val = (Math.Round(Convert.ToDecimal(Fixed_Tollorance_Val), 0, MidpointRounding.AwayFromZero)).ToString();

                    OnRoll_Tollorance_Val = ((Convert.ToDecimal(DT_Comm.Rows[0]["On_Roll_St"].ToString()) * Convert.ToDecimal(5)) / 100).ToString();
                    OnRoll_Tollorance_Val = (Math.Round(Convert.ToDecimal(OnRoll_Tollorance_Val), 0, MidpointRounding.AwayFromZero)).ToString();

                    Fixed_St_Range_From = (Convert.ToDecimal(DT_Comm.Rows[0]["Staff_Strength"].ToString()) - Convert.ToDecimal(Fixed_Tollorance_Val)).ToString();
                    Fixed_St_Range_From = (Math.Round(Convert.ToDecimal(Fixed_St_Range_From), 0, MidpointRounding.AwayFromZero)).ToString();

                    Fixed_St_Range_To = (Convert.ToDecimal(DT_Comm.Rows[0]["Staff_Strength"].ToString()) + Convert.ToDecimal(Fixed_Tollorance_Val)).ToString();
                    Fixed_St_Range_To = (Math.Round(Convert.ToDecimal(Fixed_St_Range_To), 0, MidpointRounding.AwayFromZero)).ToString();

                    OnRoll_St_Range_From = (Convert.ToDecimal(DT_Comm.Rows[0]["On_Roll_St"].ToString()) - Convert.ToDecimal(OnRoll_Tollorance_Val)).ToString();
                    OnRoll_St_Range_From = (Math.Round(Convert.ToDecimal(OnRoll_St_Range_From), 0, MidpointRounding.AwayFromZero)).ToString();

                    OnRoll_St_Range_To = (Convert.ToDecimal(DT_Comm.Rows[0]["On_Roll_St"].ToString()) + Convert.ToDecimal(OnRoll_Tollorance_Val)).ToString();
                    OnRoll_St_Range_To = (Math.Round(Convert.ToDecimal(OnRoll_St_Range_To), 0, MidpointRounding.AwayFromZero)).ToString();

                    Response.Write("<td>" + DT_Comm.Rows[0]["Staff_Strength"].ToString() + "</td>");
                    Response.Write("<td>" + DT_Comm.Rows[0]["On_Roll_St"].ToString() + "</td>");
                    Response.Write("<td>" + DT_Comm.Rows[0]["Present_Count"].ToString() + "</td>");
                    if (Convert.ToDecimal(Fixed_St_Range_From) >= Convert.ToDecimal(DT_Comm.Rows[0]["Present_Count"].ToString()) && Convert.ToDecimal(Fixed_St_Range_To) <= Convert.ToDecimal(DT_Comm.Rows[0]["Present_Count"].ToString()))
                    {
                        Response.Write("<td style='background-color: #FFA333;'><b>" + "Standard" + "</b></td>");
                    }
                    else if (Convert.ToDecimal(Fixed_St_Range_From) < Convert.ToDecimal(DT_Comm.Rows[0]["Present_Count"].ToString()))
                    {
                        Response.Write("<td style='background-color: #4CAF50;'><b>" + "High" + "</b></td>");
                    }
                    else if (Convert.ToDecimal(Fixed_St_Range_To) > Convert.ToDecimal(DT_Comm.Rows[0]["Present_Count"].ToString()))
                    {
                        Response.Write("<td style='background-color: #ff0000;'><b>" + "LOW" + "</b></td>");
                    }
                    else
                    {
                        Response.Write("<td style='background-color: #FFA333;'><b>" + "Standard" + "</b></td>");
                    }

                    string Prsent_Percentage = "0.00";
                    string Absent_Percentage = "0.00";
                    string Absent_Count = "0";
                    if (Convert.ToDecimal(DT_Comm.Rows[0]["On_Roll_St"].ToString()) != 0)
                    {
                        Prsent_Percentage = ((Convert.ToDecimal(DT_Comm.Rows[0]["Present_Count"].ToString()) / Convert.ToDecimal(DT_Comm.Rows[0]["On_Roll_St"].ToString())) * 100).ToString();
                        Prsent_Percentage = (Math.Round(Convert.ToDecimal(Prsent_Percentage), 2, MidpointRounding.AwayFromZero)).ToString();

                        Absent_Count = (Convert.ToDecimal(DT_Comm.Rows[0]["On_Roll_St"].ToString()) - Convert.ToDecimal(DT_Comm.Rows[0]["Present_Count"].ToString())).ToString();
                        Absent_Count = (Math.Round(Convert.ToDecimal(Absent_Count), 0, MidpointRounding.AwayFromZero)).ToString();

                        Absent_Percentage = ((Convert.ToDecimal(Absent_Count) / Convert.ToDecimal(DT_Comm.Rows[0]["On_Roll_St"].ToString())) * 100).ToString();
                        Absent_Percentage = (Math.Round(Convert.ToDecimal(Absent_Percentage), 2, MidpointRounding.AwayFromZero)).ToString();
                    }
                    Response.Write("<td>" + Prsent_Percentage + "</td>");
                    Response.Write("<td>" + Absent_Percentage + "</td>");

                    Response.Write("<td>" + DT_Comm.Rows[0]["Left_St"].ToString() + "</td>");
                    Response.Write("<td>" + DT_Comm.Rows[0]["New_Join"].ToString() + "</td>");

                    string Closing_St_Str = "0";
                    string Attrition_Percentage = "0.00";
                    Closing_St_Str = ((Convert.ToDecimal(DT_Comm.Rows[0]["On_Roll_St"].ToString()) + Convert.ToDecimal(DT_Comm.Rows[0]["New_Join"].ToString())) - (Convert.ToDecimal(DT_Comm.Rows[0]["Left_St"].ToString()))).ToString();
                    Closing_St_Str = (Math.Round(Convert.ToDecimal(Closing_St_Str), 0, MidpointRounding.AwayFromZero)).ToString();

                    if (Convert.ToDecimal(Closing_St_Str) != 0 && Convert.ToDecimal(DT_Comm.Rows[0]["Left_St"].ToString()) != 0)
                    {
                        Attrition_Percentage = ((Convert.ToDecimal(DT_Comm.Rows[0]["Left_St"].ToString()) / Convert.ToDecimal(Closing_St_Str)) * 100).ToString();
                        Attrition_Percentage = (Math.Round(Convert.ToDecimal(Attrition_Percentage), 2, MidpointRounding.ToEven)).ToString();
                    }

                    Response.Write("<td>" + Closing_St_Str + "</td>");
                    if (Convert.ToDecimal(Closing_St_Str) >= Convert.ToDecimal(OnRoll_St_Range_From))
                    {
                        Response.Write("<td style='color: #4CAF50;'><span>&#8593;</span>" + Attrition_Percentage + "</td>");
                    }
                    else
                    {
                        Response.Write("<td style='color: #ff0000;'><span>&#8595;</span>" + Attrition_Percentage + "</td>");
                    }
                }
                else
                {
                    Response.Write("<td>0</td>");
                    Response.Write("<td>0</td>");
                    Response.Write("<td>0</td>");
                    Response.Write("<td>0</td>");
                    Response.Write("<td>0</td>");
                    Response.Write("<td>0</td>");
                    Response.Write("<td>0</td>");
                    Response.Write("<td>0</td>");
                    Response.Write("<td>0</td>");
                    Response.Write("<td>0</td>");
                }
                Response.Write("</tr>");
            }

            
            
            Response.Write("</table>");
            //Staff
            //Get Location Name Add
            SSQL = "Select * from (Select 1 as S_No, LocCode from Location_mst where LocCode='PRECOT - CO'";
            SSQL = SSQL + " union all";
            SSQL = SSQL + " Select 2 as S_No, LocCode from Location_Mst where LocCode <> 'PRECOT - CO' And LocCode <> 'PRECOT - H'";
            SSQL = SSQL + " ) as P";
            SSQL = SSQL + " Order by S_No,LocCode Asc";
            DT_Unit = objdata.RptEmployeeMultipleDetails(SSQL);

            Response.Write("<table border='1'>");
            Response.Write("<tr><td colspan='11'></td></tr>");            

            Response.Write("<tr align='center'>");
            Response.Write("<td colspan='11'><b>STAFF ATTRITION REPORT :: PERIOD - " + Curt_Month_Name.ToUpper() + "</b></td>");
            Response.Write("</tr>");

            Response.Write("<tr align='center'>");
            Response.Write("<td><b>S.NO</b></td><td><b>UNIT</b></td><td><b>FIXED STRENGTH</b></td>");
            Response.Write("<td><b>ONROLL STRENGTH</b></td><td><b>PRESENT STRENGTH</b></td>");
            Response.Write("<td><b>PRESENT %</b></td><td><b>ABSENT %</b></td><td><b>LEFT EMPLOYEE</b></td>");
            Response.Write("<td><b>NEW JOIN</b></td><td><b>CLOSING</b></td><td><b>ATTRITION %</b></td>");
            Response.Write("</tr>");


            for (int i = 0; i < DT_Unit.Rows.Count; i++)
            {
                Response.Write("<tr align='center'>");
                Response.Write("<td>" + (Convert.ToDecimal(i) + Convert.ToDecimal(1)).ToString() + "</td>");
                Response.Write("<td>" + DT_Unit.Rows[i]["LocCode"].ToString() + "</td>");

                //Get Staff Result
                SSQL = "Select isnull(Sum(Staff_Strength),0) as Staff_Strength,isnull(Sum(On_Roll_St),0) as On_Roll_St,isnull(Sum(Present_Count),0) as Present_Count,";
                SSQL = SSQL + " isnull(Sum(Left_St),0) as Left_St,isnull(Sum(New_Join),0) as New_Join from (";
                //--Fixed St
                SSQL = SSQL + " Select cast(Staff_Strength as int) as Staff_Strength,'0' as On_Roll_St,'0' as Present_Count,'0' as Left_St,'0' as New_Join from Unit_Staff_Fixed_Strength where Ccode='" + SessionCcode + "' And Lcode='" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
                SSQL = SSQL + " Union all";
                //onRoll St
                SSQL = SSQL + " Select '0' as Staff_Strength,isnull(Sum(DOJ_Total_St)-Sum(Left_St),0) as On_Roll_St,'0' as Present_Count,'0' as Left_St,'0' as New_Join from (";
                SSQL = SSQL + " Select Count(ExistingCode) as DOJ_Total_St,'0' as Left_St from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
                SSQL = SSQL + " And Convert(Date,DOJ,103) < Convert(Date,'" + Report_FromDate_Str + "',103) ";
                SSQL = SSQL + " And CatName in ('SUB-STAFF','STAFF')";
                SSQL = SSQL + " union all";
                SSQL = SSQL + " Select '0' as DOJ_Total_St, Count(ExistingCode) as Left_St from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
                SSQL = SSQL + " And Convert(Date,DOJ,103) < Convert(Date,'" + Report_FromDate_Str + "',103)";
                SSQL = SSQL + " And CatName in ('SUB-STAFF','STAFF')";
                SSQL = SSQL + " and convert(datetime,DOR,103) < convert(datetime,'" + Report_FromDate_Str + "', 103) And isActive='No'";
                SSQL = SSQL + " ) as V";
                SSQL = SSQL + " union all";
                //--Prsent St
                SSQL = SSQL + " Select '0' as Staff_Strength,'0' as On_Roll_St,Avg(P_C) as Present_Count,'0' as Left_St,'0' as New_Join from (";
                SSQL = SSQL + " Select A.Attn_Date_Str,Count(A.ExistingCode) as P_C from Logtime_Days A";
                SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode";
                SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + DT_Unit.Rows[i]["LocCode"].ToString() + "' And B.CompCode='" + SessionCcode + "' And B.LocCode='" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
                SSQL = SSQL + " And B.CatName in ('SUB-STAFF','STAFF') And A.Present <> '0'";
                SSQL = SSQL + " And Convert(date,Attn_Date,103) >= Convert(date,'" + Report_FromDate_Str + "',103)";
                SSQL = SSQL + " And Convert(date,Attn_Date,103) <= Convert(date,'" + Report_ToDate_Str + "',103)";
                SSQL = SSQL + " group by A.Attn_Date_Str";
                SSQL = SSQL + " ) as P";
                SSQL = SSQL + " union all";
                //--Left Emp
                SSQL = SSQL + " Select '0' as Staff_Strength,'0' as On_Roll_St,'0' as Present_Count,Count(ExistingCode) as Left_St,'0' as New_Join from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
                SSQL = SSQL + " and convert(datetime,DOJ,103) <= convert(datetime,'" + Report_ToDate_Str + "', 103)";
                SSQL = SSQL + " And CatName in ('SUB-STAFF','STAFF')";
                SSQL = SSQL + " and convert(datetime,DOR,103) >= convert(datetime,'" + Report_FromDate_Str + "', 103) ";
                SSQL = SSQL + " and convert(datetime,DOR,103) <= convert(datetime,'" + Report_ToDate_Str + "', 103) ";
                SSQL = SSQL + " And isActive='No'";
                SSQL = SSQL + " union all";
                //--New Join
                SSQL = SSQL + " Select '0' as Staff_Strength,'0' as On_Roll_St,'0' as Present_Count,'0' as Left_St,isnull((Sum(New_Join) + Sum(New_Join_Left)),0) as New_Join from (";
                SSQL = SSQL + " Select Count(ExistingCode) as New_Join,'0' as New_Join_Left from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
                SSQL = SSQL + " and convert(datetime,DOJ,103) >= convert(datetime,'" + Report_FromDate_Str + "', 103) ";
                SSQL = SSQL + " and convert(datetime,DOJ,103) <= convert(datetime,'" + Report_ToDate_Str + "', 103) ";
                SSQL = SSQL + " And CatName in ('SUB-STAFF','STAFF') And IsActive='Yes'";
                SSQL = SSQL + " union all";
                SSQL = SSQL + " Select '0' as New_Join,Count(ExistingCode) as New_Join_Left from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
                SSQL = SSQL + " and convert(datetime,DOJ,103) >= convert(datetime,'" + Report_FromDate_Str + "', 103) ";
                SSQL = SSQL + " and convert(datetime,DOJ,103) <= convert(datetime,'" + Report_ToDate_Str + "', 103) ";
                SSQL = SSQL + " And CatName in ('SUB-STAFF','STAFF')";
                SSQL = SSQL + " and convert(datetime,DOR,103) > convert(datetime,'" + Report_ToDate_Str + "', 103) And isActive='No'";
                SSQL = SSQL + " ) as V";
                SSQL = SSQL + " ) as H";
                DT_Comm = objdata.RptEmployeeMultipleDetails(SSQL);
                if (DT_Comm.Rows.Count != 0)
                {
                    string Fixed_St_Range_From = "0";
                    string Fixed_St_Range_To = "0";
                    string OnRoll_St_Range_From = "0";
                    string OnRoll_St_Range_To = "0";
                    string Fixed_Tollorance_Val = "0";
                    string OnRoll_Tollorance_Val = "0";
                    Fixed_Tollorance_Val = ((Convert.ToDecimal(DT_Comm.Rows[0]["Staff_Strength"].ToString()) * Convert.ToDecimal(5)) / 100).ToString();
                    Fixed_Tollorance_Val = (Math.Round(Convert.ToDecimal(Fixed_Tollorance_Val), 0, MidpointRounding.AwayFromZero)).ToString();

                    OnRoll_Tollorance_Val = ((Convert.ToDecimal(DT_Comm.Rows[0]["On_Roll_St"].ToString()) * Convert.ToDecimal(5)) / 100).ToString();
                    OnRoll_Tollorance_Val = (Math.Round(Convert.ToDecimal(OnRoll_Tollorance_Val), 0, MidpointRounding.AwayFromZero)).ToString();

                    Fixed_St_Range_From = (Convert.ToDecimal(DT_Comm.Rows[0]["Staff_Strength"].ToString()) - Convert.ToDecimal(Fixed_Tollorance_Val)).ToString();
                    Fixed_St_Range_From = (Math.Round(Convert.ToDecimal(Fixed_St_Range_From), 0, MidpointRounding.AwayFromZero)).ToString();

                    Fixed_St_Range_To = (Convert.ToDecimal(DT_Comm.Rows[0]["Staff_Strength"].ToString()) + Convert.ToDecimal(Fixed_Tollorance_Val)).ToString();
                    Fixed_St_Range_To = (Math.Round(Convert.ToDecimal(Fixed_St_Range_To), 0, MidpointRounding.AwayFromZero)).ToString();

                    OnRoll_St_Range_From = (Convert.ToDecimal(DT_Comm.Rows[0]["On_Roll_St"].ToString()) - Convert.ToDecimal(OnRoll_Tollorance_Val)).ToString();
                    OnRoll_St_Range_From = (Math.Round(Convert.ToDecimal(OnRoll_St_Range_From), 0, MidpointRounding.AwayFromZero)).ToString();

                    OnRoll_St_Range_To = (Convert.ToDecimal(DT_Comm.Rows[0]["On_Roll_St"].ToString()) + Convert.ToDecimal(OnRoll_Tollorance_Val)).ToString();
                    OnRoll_St_Range_To = (Math.Round(Convert.ToDecimal(OnRoll_St_Range_To), 0, MidpointRounding.AwayFromZero)).ToString();

                    Response.Write("<td>" + DT_Comm.Rows[0]["Staff_Strength"].ToString() + "</td>");
                    Response.Write("<td>" + DT_Comm.Rows[0]["On_Roll_St"].ToString() + "</td>");
                    Response.Write("<td>" + DT_Comm.Rows[0]["Present_Count"].ToString() + "</td>");
                    //if (Convert.ToDecimal(Fixed_St_Range_From) >= Convert.ToDecimal(DT_Comm.Rows[0]["Present_Count"].ToString()) && Convert.ToDecimal(Fixed_St_Range_To) <= Convert.ToDecimal(DT_Comm.Rows[0]["Present_Count"].ToString()))
                    //{
                    //    Response.Write("<td style='background-color: #FFA333;'><b>" + "Standard" + "</b></td>");
                    //}
                    //else if (Convert.ToDecimal(Fixed_St_Range_From) < Convert.ToDecimal(DT_Comm.Rows[0]["Present_Count"].ToString()))
                    //{
                    //    Response.Write("<td style='background-color: #4CAF50;'><b>" + "High" + "</b></td>");
                    //}
                    //else if (Convert.ToDecimal(Fixed_St_Range_To) > Convert.ToDecimal(DT_Comm.Rows[0]["Present_Count"].ToString()))
                    //{
                    //    Response.Write("<td style='background-color: #ff0000;'><b>" + "LOW" + "</b></td>");
                    //}
                    //else
                    //{
                    //    Response.Write("<td style='background-color: #FFA333;'><b>" + "Standard" + "</b></td>");
                    //}

                    string Prsent_Percentage = "0.00";
                    string Absent_Percentage = "0.00";
                    string Absent_Count = "0";
                    if (Convert.ToDecimal(DT_Comm.Rows[0]["On_Roll_St"].ToString()) != 0)
                    {
                        Prsent_Percentage = ((Convert.ToDecimal(DT_Comm.Rows[0]["Present_Count"].ToString()) / Convert.ToDecimal(DT_Comm.Rows[0]["On_Roll_St"].ToString())) * 100).ToString();
                        Prsent_Percentage = (Math.Round(Convert.ToDecimal(Prsent_Percentage), 2, MidpointRounding.AwayFromZero)).ToString();

                        Absent_Count = (Convert.ToDecimal(DT_Comm.Rows[0]["On_Roll_St"].ToString()) - Convert.ToDecimal(DT_Comm.Rows[0]["Present_Count"].ToString())).ToString();
                        Absent_Count = (Math.Round(Convert.ToDecimal(Absent_Count), 0, MidpointRounding.AwayFromZero)).ToString();

                        Absent_Percentage = ((Convert.ToDecimal(Absent_Count) / Convert.ToDecimal(DT_Comm.Rows[0]["On_Roll_St"].ToString())) * 100).ToString();
                        Absent_Percentage = (Math.Round(Convert.ToDecimal(Absent_Percentage), 2, MidpointRounding.AwayFromZero)).ToString();
                    }
                    Response.Write("<td>" + Prsent_Percentage + "</td>");
                    Response.Write("<td>" + Absent_Percentage + "</td>");

                    Response.Write("<td>" + DT_Comm.Rows[0]["Left_St"].ToString() + "</td>");
                    Response.Write("<td>" + DT_Comm.Rows[0]["New_Join"].ToString() + "</td>");

                    string Closing_St_Str = "0";
                    string Attrition_Percentage = "0.00";
                    Closing_St_Str = ((Convert.ToDecimal(DT_Comm.Rows[0]["On_Roll_St"].ToString()) + Convert.ToDecimal(DT_Comm.Rows[0]["New_Join"].ToString())) - (Convert.ToDecimal(DT_Comm.Rows[0]["Left_St"].ToString()))).ToString();
                    Closing_St_Str = (Math.Round(Convert.ToDecimal(Closing_St_Str), 0, MidpointRounding.AwayFromZero)).ToString();

                    if (Convert.ToDecimal(Closing_St_Str) != 0 && Convert.ToDecimal(DT_Comm.Rows[0]["Left_St"].ToString()) != 0)
                    {
                        Attrition_Percentage = ((Convert.ToDecimal(DT_Comm.Rows[0]["Left_St"].ToString()) / Convert.ToDecimal(Closing_St_Str)) * 100).ToString();
                        Attrition_Percentage = (Math.Round(Convert.ToDecimal(Attrition_Percentage), 2, MidpointRounding.ToEven)).ToString();
                    }

                    Response.Write("<td>" + Closing_St_Str + "</td>");
                    if (Convert.ToDecimal(Closing_St_Str) >= Convert.ToDecimal(OnRoll_St_Range_From))
                    {
                        Response.Write("<td style='color: #4CAF50;'><span>&#8593;</span>" + Attrition_Percentage + "</td>");
                    }
                    else
                    {
                        Response.Write("<td style='color: #ff0000;'><span>&#8595;</span>" + Attrition_Percentage + "</td>");
                    }
                }
                else
                {
                   // Response.Write("<td>0</td>");
                    Response.Write("<td>0</td>");
                    Response.Write("<td>0</td>");
                    Response.Write("<td>0</td>");
                    Response.Write("<td>0</td>");
                    Response.Write("<td>0</td>");
                    Response.Write("<td>0</td>");
                    Response.Write("<td>0</td>");
                    Response.Write("<td>0</td>");
                    Response.Write("<td>0</td>");
                }
                Response.Write("</tr>");
            }

            Response.Write("</table>");
            Response.End();
            Response.Clear();
        }
    }
}