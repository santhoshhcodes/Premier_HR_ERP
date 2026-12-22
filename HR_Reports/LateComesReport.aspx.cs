using Altius.BusinessAccessLayer.BALDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class HR_Reports_LateComesReport : System.Web.UI.Page
{
    string SessionCompanyName;
    string SessionLocationName;
    string SessionAdmin;
    string SessionCcode;
    string SessionLcode;
    string SessionUserType;
    string Division;
    int TotalCount = 0;
    string Status;
    double Final_Count;
    string TokenNo;

    double Present_Count;
    double Absent_Count;
    decimal Fixed_Work_Days;
    decimal Month_WH_Count;
    double Present_WH_Count;
    double NFH_Days_Count;
    double NFH_Days_Present_Count;

    BALDataAccess objdata = new BALDataAccess();
    string SSQL = "";
    string fromdate = "";
    string todate = "";
    string Wages = "";
    string daycount = "";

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
    string TempWages = "";
    string SessionUserType_1 = "";

    string Rpt_Type_Str = "Days";
    System.Web.UI.WebControls.DataGrid grid =
    new System.Web.UI.WebControls.DataGrid();
    protected void Page_Load(object sender, EventArgs e)
    {


        if (Session["Isadmin"] == null)
        {
            Response.Redirect("../Default.aspx");
            Response.Write("Your session expired");
        }

        if (!IsPostBack)
        {
            Page.Title = "Spay Module | Late Come Details";
            //HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("masterpage"));
            //li.Attributes.Add("class", "droplink active open");

        }
        //Wages = Request.QueryString["Wages"].ToString();
        //year = Request.QueryString["Year"].ToString();

        SessionCcode = Session["Ccode"].ToString();
        SessionLcode = Session["Lcode"].ToString();
        //SessionAdmin = Session["Isadmin"].ToString();
        //SessionCompanyName = Session["CompanyName"].ToString();
        //SessionLocationName = Session["LocationName"].ToString();
        SessionUserType = Session["Isadmin"].ToString();
        //Status = Request.QueryString["Status"].ToString();
        Division = Request.QueryString["Division"].ToString();
        //TempWages = Request.QueryString["Wages"].ToString();
        WagesType = TempWages.Replace("_", "&");
        //WagesType = Request.QueryString["Wages"].ToString();
        //TokenNo = Request.QueryString["TokenNo"].ToString();
        //FromDate = Request.QueryString["FromDate"].ToString();
        //ToDate = Request.QueryString["ToDate"].ToString();
        //Rpt_Type_Str = Request.QueryString["Rpt_Type_Str"].ToString();
        SessionUserType_1 = SessionUserType;



        FromDate = Request.QueryString["FromDate"].ToString();
        ToDate = Request.QueryString["ToDate"].ToString();
        //TokenNo = Request.QueryString["TokenNo"].ToString();

        //SessionCcode = Session["Ccode"].ToString();
        //SessionLcode = Session["Lcode"].ToString();
        //SessionAdmin = Session["Isadmin"].ToString();
        //SessionCompanyName = Session["CompanyName"].ToString();
        //SessionLocationName = Session["LocationName"].ToString();
        SessionUserType = Session["Isadmin"].ToString();
        //string TempWages = Request.QueryString["Wages"].ToString();
        Wages = TempWages.Replace("_", "&");
        Late_Comers_List();
    }

    //public void LATECOMES()
    //{
    //    try
    //    {

    //        DataTable LogTime = new DataTable();
    //        SSQL = "Select * from LogTime_Days  WHERE Present <> '0' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
    //        SSQL = SSQL + " and convert(Date,Attn_Date_Str,103) >= convert(Date,'" + FromDate + "',103) and convert(Date,Attn_Date_Str,103) <= Convert(Date,'" + ToDate + "',103)  ";
    //        //if (TokenNo != "")
    //        //{
    //        //    SSQL = SSQL + " And ExistingCode='" + TokenNo + "'";
    //        //}
    //        LogTime = objdata.RptEmployeeMultipleDetails(SSQL);

    //        grid.DataSource = LogTime;
    //        grid.DataBind();
    //        string attachment = "attachment;filename=LATECOMESDETAILS.xls";
    //        Response.ClearContent();
    //        Response.AddHeader("content-disposition", attachment);
    //        Response.ContentType = "application/ms-excel";

    //        Response.Write("<table border='1'>");
    //        Response.Write("<tr Font-Bold='true' align='center'>");
    //        Response.Write("<td colspan='13' align='center'> ");
    //        Response.Write("<a style=\"font-weight:bold\"> PRECOT </a>");
    //        Response.Write("</td>");
    //        Response.Write("</tr>");

    //        Response.Write("<tr Font-Bold='true' align='center'>");
    //        Response.Write("<td colspan='13' align='center'> ");
    //        Response.Write("<a style=\"font-weight:bold\">" + SessionLcode + " </a>");
    //        Response.Write("</td>");
    //        Response.Write("</tr>");

    //        Response.Write("<tr Font-Bold='true' align='center'>");
    //        Response.Write("<td colspan='13' align='center'> ");
    //        Response.Write("<a style=\"font-weight:bold\"> Shift: All , Half: All </a>");
    //        Response.Write("</td>");
    //        Response.Write("</tr>");

    //        date1 = Convert.ToDateTime(FromDate);
    //        string dat = ToDate;
    //        int dayplus = 1 ;
    //        Date2 = Convert.ToDateTime(dat);

    //        int daycount = (int)((Date2 - date1).TotalDays);

    //        //int daysAdded = 0;

    //        for (int j = 0; j <= daycount; j++)          
    //        {

    //            DateTime dayy = Convert.ToDateTime(date1.AddDays(j).ToShortDateString());

    //            string Date1 = dayy.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

    //            Date_Value_Str = dayy.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture);

    //                Response.Write("<tr>");
    //                Response.Write("<tr Font-Bold='true' align='center'>");
    //                Response.Write("<td colspan='13' aligin='center'>");
    //                Response.Write("<a style=\"font-weight:bold\">" + Date1 + " </a>");
    //                Response.Write("</td>");
    //                Response.Write("</tr>");

    //            //Response.Write("<tr Font-Bold='true' align='center'>");
    //            //Response.Write("<a style=\"font-weight:bold\"> Late Coming Details Report '" + FromDate + "' To '" + ToDate + "' </a>");
    //            //Response.Write("</td>");
    //            //Response.Write("</tr>");





    //                DataTable DDWAGES = new DataTable();
    //                SSQL = "Select DISTINCT WAGES FROM LogTime_Days WHERE LateIN <> '' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
    //                SSQL = SSQL + " and Attn_Date_Str = '" + Date1 + "'  ";
    //                DDWAGES = objdata.RptEmployeeMultipleDetails(SSQL);

    //                for (int K = 0; K < DDWAGES.Rows.Count; K++)
    //                {
    //                TotalCount = TotalCount + 1;
    //                Response.Write("<table>");
    //                Response.Write("</table>");
    //                Response.Write("<tr>");
    //                Response.Write("<tr Font-Bold='true' align='center'>");
    //                Response.Write("<td align='left' colspan='3'>");
    //                Response.Write(DDWAGES.Rows[K]["WAGES"].ToString());
    //                Response.Write("</td>");
    //                Response.Write("</tr>");


    //                DataTable dddate = new DataTable();
    //                SSQL = "Select * from LogTime_Days  WHERE LateIN <> '' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
    //                SSQL = SSQL + " and wages='"+ (DDWAGES.Rows[K]["WAGES"].ToString()) + "' and Attn_Date_Str = '" + Date1 + "'  ";
    //                dddate = objdata.RptEmployeeMultipleDetails(SSQL);


    //                Response.Write("<table border='1'>");
    //                Response.Write("<tr>");
    //                Response.Write("<td align='left'>");
    //                Response.Write("<a style=\"font-weight:bold\"> S.No </a>");
    //                Response.Write("</td>");
    //                Response.Write("<td align='left' colspan='3'>");
    //                Response.Write("<a style=\"font-weight:bold\"> EmployeeNo </a>");
    //                Response.Write("</td>");
    //                Response.Write("<td align='left' colspan='6'>");
    //                Response.Write("<a style=\"font-weight:bold\"> Name </a>");
    //                Response.Write("</td>");
    //                Response.Write("<td align='left' colspan='1'>");
    //                Response.Write("<a style=\"font-weight:bold\"> IN </a>");
    //                Response.Write("</td>");
    //                Response.Write("<td align='left' colspan='1'>");
    //                Response.Write("<a style=\"font-weight:bold\"> OUT </a>");
    //                Response.Write("</td>");
    //                Response.Write("<td align='left' colspan='1'>");
    //                Response.Write("<a style=\"font-weight:bold\"> LATE IN </a>");
    //                Response.Write("</td>");
    //                Response.Write("</tr>");

    //                if (dddate.Rows.Count != 0)
    //                {

    //                    for (int i = 0; i < dddate.Rows.Count; i++)
    //                    {
    //                        TotalCount = TotalCount + 1;
    //                        Response.Write("<tr Font-Bold='true' align='center'>");
    //                        Response.Write("<td>");
    //                        Response.Write(Convert.ToDecimal(i) + Convert.ToDecimal(1));
    //                        Response.Write("</td>");

    //                        Response.Write("<td align='left' colspan='3'>");
    //                        Response.Write(dddate.Rows[i]["ExistingCode"].ToString());
    //                        Response.Write("</td>");
    //                        Response.Write("<td align='left' colspan='6'>");
    //                        Response.Write(dddate.Rows[i]["FirstName"].ToString());
    //                        Response.Write("</td>");

    //                        //string Sql = "";
    //                        //DataTable dt2 = new DataTable();
    //                        //Sql = Sql + " SELECT TimeIN,TimeOUT,Attn_Date_Str,LateIN FROM LogTime_Days WHERE Present <> '0' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
    //                        //dt2 = objdata.RptEmployeeMultipleDetails(Sql);

    //                        Response.Write("<td>");
    //                        Response.Write(dddate.Rows[i]["TimeIN"].ToString());
    //                        Response.Write("</td>");
    //                        Response.Write("<td>");
    //                        Response.Write(dddate.Rows[i]["TimeOUT"].ToString());
    //                        Response.Write("</td>");
    //                        Response.Write("<td>");
    //                        Response.Write(dddate.Rows[i]["LateIN"].ToString());
    //                        Response.Write("</td>");
    //                        Response.Write("</tr>");

    //                    }
    //                    Response.Write("</table>");

    //                }
    //                }
    //                Response.Write("<table >");
    //                Response.Write("<tr>");
    //                Response.Write("</tr>");
    //                Response.Write("</table>");
    //                Response.Write("<table border = 1>");
    //                Response.Write("<tr Font-Bold='true' align='center'>");
    //                Response.Write("<td colspan='09' align='center'> ");
    //                Response.Write("<a style=\"font-weight:bold\" align='center'> Late Comers List " + Date1 + " - Summary Report </a>");
    //                Response.Write("</td>");
    //                Response.Write("</tr>");
    //                Response.Write("<tr>");
    //                Response.Write("<td align='left'>");
    //                Response.Write("<a style=\"font-weight:bold\"> S.No </a>");
    //                Response.Write("</td>");
    //                Response.Write("<td align='left' colspan='3'>");
    //                Response.Write("<a style=\"font-weight:bold\"> Description </a>");
    //                Response.Write("</td>");
    //                Response.Write("<td align='left' colspan='6'>");
    //                Response.Write("<a style=\"font-weight:bold\"> Late Comers </a>");
    //                Response.Write("</td>");
    //                Response.Write("</tr>");


    //                DataTable dt2 = new DataTable();
    //                SSQL = " SELECT Wages, COUNT(*)as Wagescount FROM LogTime_Days where LateIN != '' ";
    //                SSQL = SSQL + "And CompCode = '" + SessionCcode + "' And LocCode = '" + SessionLcode + "' and Attn_Date_Str = '" + date1.AddDays(j).ToShortDateString() + "'  group by Wages";
    //                dt2 = objdata.RptEmployeeMultipleDetails(SSQL);
    //                int count = 0;

    //                for (int i = 0; i < dt2.Rows.Count; i++)
    //                {

    //                    count++;
    //                    Response.Write("<tr>");
    //                    Response.Write("<td align='left'>");
    //                    Response.Write("<a style=\"font-weight:bold\"> " + count + " </a>");
    //                    Response.Write("</td>");
    //                    Response.Write("<td align='left' colspan='3'>");
    //                    Response.Write("<a style=\"font-weight:bold\"> " + dt2.Rows[i]["Wages"] + " </a>");
    //                    Response.Write("</td>");
    //                    Response.Write("<td align='left' colspan='6'>");
    //                    Response.Write("<a style=\"font-weight:bold\">" + dt2.Rows[i]["Wagescount"] + " </a>");
    //                    Response.Write("</td>");
    //                    Response.Write("</tr>");

    //                }
    //            Response.Write("<tr>");
    //            Response.Write("<td align='left'>");

    //            Response.Write("</td>");
    //            Response.Write("<td align='left' colspan='3'>");
    //            Response.Write("<a style=\"font-weight:bold\"> Total </a>");
    //            Response.Write("</td>");
    //            Response.Write("<td align='left' colspan='6'>");
    //            Response.Write("<a style=\"font-weight:bold\">" + TotalCount + " </a>");
    //            Response.Write("</td>");

    //            Response.Write("</tr>");

    //            Response.Write("</table>");
    //            Response.Write("<table>");


    //            TotalCount = 0;


    //        }

    //        Response.Write("</table>");
    //        Response.Write("</table>");
    //        Response.Write("</table>");
    //        Response.End();
    //        Response.Clear();


    //    }

    //    catch (Exception ex)
    //    {

    //    }
    //}

    public void LATECOMES02()
    {
        //try
        //{

        //    DataTable LogTime = new DataTable();
        //    SSQL = "Select * from LogTime_Days  WHERE Present <> '0' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        //    SSQL = SSQL + " and convert(Date,Attn_Date_Str,103) >= convert(Date,'" + FromDate + "',103) and convert(Date,Attn_Date_Str,103) <= Convert(Date,'" + ToDate + "',103)  ";
        //    //if (TokenNo != "")
        //    //{
        //    //    SSQL = SSQL + " And ExistingCode='" + TokenNo + "'";
        //    //}
        //    LogTime = objdata.RptEmployeeMultipleDetails(SSQL);

        //    grid.DataSource = LogTime;
        //    grid.DataBind();
        //    string attachment = "attachment;filename=LateINDETAILS.xls";
        //    Response.ClearContent();
        //    Response.AddHeader("content-disposition", attachment);
        //    Response.ContentType = "application/ms-excel";

        //    Response.Write("<table border='1'>");
        //    Response.Write("<tr Font-Bold='true' align='center'>");
        //    Response.Write("<td colspan='13' align='center'> ");
        //    Response.Write("<a style=\"font-weight:bold\"> PRECOT </a>");
        //    Response.Write("</td>");
        //    Response.Write("</tr>");

        //    Response.Write("<tr Font-Bold='true' align='center'>");
        //    Response.Write("<td colspan='13' align='center'> ");
        //    Response.Write("<a style=\"font-weight:bold\">" + SessionLcode + " </a>");
        //    Response.Write("</td>");
        //    Response.Write("</tr>");

        //    Response.Write("<tr Font-Bold='true' align='center'>");
        //    Response.Write("<td colspan='13' align='center'> ");
        //    Response.Write("<a style=\"font-weight:bold\"> Shift: All , Half: All </a>");
        //    Response.Write("</td>");
        //    Response.Write("</tr>");

        //    date1 = Convert.ToDateTime(FromDate);
        //    string dat = ToDate;
        //    int dayplus = 1;
        //    Date2 = Convert.ToDateTime(dat);

        //    int daycount = (int)((Date2 - date1).TotalDays);

        //    //int daysAdded = 0;

        //    for (int j = 0; j <= daycount; j++)
        //    {

        //        DateTime dayy = Convert.ToDateTime(date1.AddDays(j).ToShortDateString());

        //        string Date1 = dayy.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

        //        Date_Value_Str = dayy.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture);

        //        Response.Write("<tr>");
        //        Response.Write("<tr Font-Bold='true' align='center'>");
        //        Response.Write("<td colspan='13' aligin='center'>");
        //        Response.Write("<a style=\"font-weight:bold\">" + Date1 + " </a>");
        //        Response.Write("</td>");
        //        Response.Write("</tr>");

        //        //Response.Write("<tr Font-Bold='true' align='center'>");
        //        //Response.Write("<a style=\"font-weight:bold\"> Late Coming Details Report '" + FromDate + "' To '" + ToDate + "' </a>");
        //        //Response.Write("</td>");
        //        //Response.Write("</tr>");





        //        DataTable DDWAGES = new DataTable();
        //        SSQL = "Select DISTINCT WAGES FROM LogTime_Days WHERE LateIN <> '' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        //        SSQL = SSQL + " and Attn_Date_Str = '" + Date1 + "'  ";
        //        DDWAGES = objdata.RptEmployeeMultipleDetails(SSQL);

        //        for (int K = 0; K < DDWAGES.Rows.Count; K++)
        //        {
        //            Response.Write("<table>");
        //            Response.Write("</table>");
        //            Response.Write("<tr>");
        //            Response.Write("<tr Font-Bold='true' align='center'>");
        //            Response.Write("<td align='left' colspan='3'>");
        //            Response.Write(DDWAGES.Rows[K]["WAGES"].ToString());
        //            Response.Write("</td>");
        //            Response.Write("</tr>");


        //            DataTable dddate = new DataTable();
        //            SSQL = "Select * from LogTime_Days  WHERE LateIN <> '' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        //            SSQL = SSQL + " and wages='" + (DDWAGES.Rows[K]["WAGES"].ToString()) + "' and Attn_Date_Str = '" + Date1 + "'  ";
        //            dddate = objdata.RptEmployeeMultipleDetails(SSQL);


        //            Response.Write("<table border='1'>");
        //            Response.Write("<tr>");
        //            Response.Write("<td align='left'>");
        //            Response.Write("<a style=\"font-weight:bold\"> S.No </a>");
        //            Response.Write("</td>");
        //            Response.Write("<td align='left' colspan='3'>");
        //            Response.Write("<a style=\"font-weight:bold\"> EmployeeNo </a>");
        //            Response.Write("</td>");
        //            Response.Write("<td align='left' colspan='6'>");
        //            Response.Write("<a style=\"font-weight:bold\"> Name </a>");
        //            Response.Write("</td>");
        //            Response.Write("<td align='left' colspan='1'>");
        //            Response.Write("<a style=\"font-weight:bold\"> IN </a>");
        //            Response.Write("</td>");
        //            Response.Write("<td align='left' colspan='1'>");
        //            Response.Write("<a style=\"font-weight:bold\"> OUT </a>");
        //            Response.Write("</td>");
        //            Response.Write("<td align='left' colspan='1'>");
        //            Response.Write("<a style=\"font-weight:bold\"> LATE IN </a>");
        //            Response.Write("</td>");
        //            Response.Write("</tr>");

        //            if (dddate.Rows.Count != 0)
        //            {

        //                for (int i = 0; i < dddate.Rows.Count; i++)
        //                {
        //                    TotalCount = TotalCount + 1;
        //                    Response.Write("<tr Font-Bold='true' align='center'>");
        //                    Response.Write("<td>");
        //                    Response.Write(Convert.ToDecimal(i) + Convert.ToDecimal(1));
        //                    Response.Write("</td>");

        //                    Response.Write("<td align='left' colspan='3'>");
        //                    Response.Write(dddate.Rows[i]["ExistingCode"].ToString());
        //                    Response.Write("</td>");
        //                    Response.Write("<td align='left' colspan='6'>");
        //                    Response.Write(dddate.Rows[i]["FirstName"].ToString());
        //                    Response.Write("</td>");

        //                    //string Sql = "";
        //                    //DataTable dt2 = new DataTable();
        //                    //Sql = Sql + " SELECT TimeIN,TimeOUT,Attn_Date_Str,LateIN FROM LogTime_Days WHERE Present <> '0' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
        //                    //dt2 = objdata.RptEmployeeMultipleDetails(Sql);

        //                    Response.Write("<td>");
        //                    Response.Write(dddate.Rows[i]["TimeIN"].ToString());
        //                    Response.Write("</td>");
        //                    Response.Write("<td>");
        //                    Response.Write(dddate.Rows[i]["TimeOUT"].ToString());
        //                    Response.Write("</td>");
        //                    Response.Write("<td>");
        //                    Response.Write(dddate.Rows[i]["LateIN"].ToString());
        //                    Response.Write("</td>");
        //                    Response.Write("</tr>");

        //                }
        //                Response.Write("</table>");

        //            }
        //        }
        //        Response.Write("<table >");
        //        Response.Write("<tr>");
        //        Response.Write("</tr>");
        //        Response.Write("</table>");
        //        Response.Write("<table border = 1>");
        //        Response.Write("<tr Font-Bold='true' align='center'>");
        //        Response.Write("<td colspan='09' align='center'> ");
        //        Response.Write("<a style=\"font-weight:bold\" align='center'> LateIN Details " + Date1 + " - Summary Report </a>");
        //        Response.Write("</td>");
        //        Response.Write("</tr>");
        //        Response.Write("<tr>");
        //        Response.Write("<td align='left'>");
        //        Response.Write("<a style=\"font-weight:bold\"> S.No </a>");
        //        Response.Write("</td>");
        //        Response.Write("<td align='left' colspan='3'>");
        //        Response.Write("<a style=\"font-weight:bold\"> Description </a>");
        //        Response.Write("</td>");
        //        Response.Write("<td align='left' colspan='6'>");
        //        Response.Write("<a style=\"font-weight:bold\"> LateIN </a>");
        //        Response.Write("</td>");
        //        Response.Write("</tr>");


        //        DataTable dt2 = new DataTable();
        //        SSQL = " SELECT Wages, COUNT(*)as Wagescount FROM LogTime_Days where LateIN <> '' ";
        //        SSQL = SSQL + "And CompCode = '" + SessionCcode + "' And LocCode = '" + SessionLcode + "' and Attn_Date_Str = '" + date1.AddDays(j).ToShortDateString() + "'  group by Wages";
        //        dt2 = objdata.RptEmployeeMultipleDetails(SSQL);
        //        int count = 0;

        //        for (int i = 0; i < dt2.Rows.Count; i++)
        //        {
        //            count++;
        //            Response.Write("<tr>");
        //            Response.Write("<td align='left'>");
        //            Response.Write("<a style=\"font-weight:bold\"> " + count + " </a>");
        //            Response.Write("</td>");
        //            Response.Write("<td align='left' colspan='3'>");
        //            Response.Write("<a style=\"font-weight:bold\"> " + dt2.Rows[i]["Wages"] + " </a>");
        //            Response.Write("</td>");
        //            Response.Write("<td align='left' colspan='6'>");
        //            Response.Write("<a style=\"font-weight:bold\">" + dt2.Rows[i]["Wagescount"] + " </a>");
        //            Response.Write("</td>");

        //            Response.Write("</tr>");

        //        }

        //        Response.Write("<tr>");
        //        Response.Write("<td align='left'>");
        //        //Response.Write("<a style=\"font-weight:bold\">   </a>");
        //        Response.Write("</td>");
        //        Response.Write("<td align='left' colspan='3'>");
        //        Response.Write("<a style=\"font-weight:bold\"> Total </a>");
        //        Response.Write("</td>");
        //        Response.Write("<td align='left' colspan='6'>");
        //        Response.Write("<a style=\"font-weight:bold\">" + TotalCount + " </a>");
        //        Response.Write("</td>");

        //        Response.Write("</tr>");

        //        Response.Write("</table>");
        //        Response.Write("<table>");

        //        TotalCount = 0;

        //    }

        //    Response.Write("</table>");
        //    Response.Write("</table>");
        //    Response.Write("</table>");
        //    Response.End();
        //    Response.Clear();


        //}

        //catch (Exception ex)
        //{

        //}
    }

    public void Late_Comers_List()
    {
        try
        {

            DataTable LogTime = new DataTable();
            SSQL = "Select * from LogTime_Days Where Present <> '0' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
            SSQL = SSQL + " and convert(Date,Attn_Date_Str,103) >= convert(Date,'" + FromDate + "',103) and ";
            SSQL = SSQL + " Convert(Date,Attn_Date_Str,103) <= Convert(Date,'" + ToDate + "',103)  ";
            
            LogTime = objdata.RptEmployeeMultipleDetails(SSQL);

            if (LogTime.Rows.Count > 0)
            {
                grid.DataSource = LogTime;
                grid.DataBind();

                DataTable DT_Loc = new DataTable();

                SSQL = "Select isnull(Loc_Short,'')[LocName],isnull(LocAddress,'')[LocAddress] from LocationMst Where Ccode='" + SessionCcode + "' ";
                SSQL = SSQL + " and LCode='" + SessionLcode + "' ";

                DT_Loc = objdata.RptEmployeeMultipleDetails(SSQL);

                string attachment = "attachment;filename=Late_Comers_Details_" + DateTime.Now.ToString("mmss") + ".xls";
                Response.ClearContent();
                Response.AddHeader("content-disposition", attachment);
                Response.ContentType = "application/ms-excel";

                Response.Write("<table>");
                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='7' align='center'> ");
                Response.Write("<a style=\"font-weight:bold\"> PREMIER LIMITED - " + DT_Loc.Rows[0]["LocName"].ToString() + " </a>");
                Response.Write("</td>");
                Response.Write("</tr>");

                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='7' align='center'> ");
                Response.Write("<a style=\"font-weight:bold\">" + DT_Loc.Rows[0]["LocAddress"].ToString() + " </a>");
                Response.Write("</td>");
                Response.Write("</tr>");

                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='7' align='center'> ");
                Response.Write("<a style=\"font-weight:bold\">Late Comer List On " + FromDate + " To " + ToDate + "</a>");
                Response.Write("</td>");
                Response.Write("</tr>");

                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='7' align='center'> ");
                Response.Write("<a style=\"font-weight:bold\"> Shift: All , Half: All </a>");
                Response.Write("</td>");
                Response.Write("</tr>");

                date1 = Convert.ToDateTime(FromDate);
                string dat = ToDate;
                int dayplus = 1;
                Date2 = Convert.ToDateTime(dat);

                int daycount = (int)((Date2 - date1).TotalDays);

                //int daysAdded = 0;

                for (int j = 0; j <= daycount; j++)
                {

                    DateTime dayy = Convert.ToDateTime(date1.AddDays(j).ToShortDateString());

                    string Date1 = dayy.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

                    Date_Value_Str = dayy.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture);

                    Response.Write("<table>");
                    Response.Write("<tr>");
                    Response.Write("<tr Font-Bold='true' align='center'>");
                    Response.Write("<td colspan='7' aligin='center' <b>");
                    Response.Write("<a style=\"font-weight:bold\">" + Date1 + " </a>");
                    Response.Write("</td>");
                    Response.Write("</tr>");
                    Response.Write("</table>");
                    //Response.Write("<tr Font-Bold='true' align='center'>");
                    //Response.Write("<a style=\"font-weight:bold\"> Late Coming Details Report '" + FromDate + "' To '" + ToDate + "' </a>");
                    //Response.Write("</td>");
                    //Response.Write("</tr>");


                    DataTable DDWAGES = new DataTable();
                    SSQL = "Select DISTINCT WAGES FROM LogTime_Days WHERE LateIN <> '' And CompCode='" + SessionCcode + "' ";
                    SSQL = SSQL + " And LocCode='" + SessionLcode + "' and Attn_Date_Str = '" + Date1 + "'  ";

                    DDWAGES = objdata.RptEmployeeMultipleDetails(SSQL);

                    for (int K = 0; K < DDWAGES.Rows.Count; K++)
                    {
                        
                        DataTable dddate = new DataTable();
                        SSQL = "Select Shift,ExistingCode,FirstName,TimeIN,TimeOUT,LateIN from LogTime_Days ";
                        SSQL = SSQL + " Where (LateIN <> '' and LateIN <> '00:00') And CompCode='" + SessionCcode + "' And Present <> '0.0' ";
                        SSQL = SSQL + " And LocCode='" + SessionLcode + "' and wages='" + (DDWAGES.Rows[K]["WAGES"].ToString()) + "' ";
                        SSQL = SSQL + " And Attn_Date_Str = '" + Date1 + "'  ";

                        dddate = objdata.RptEmployeeMultipleDetails(SSQL);

                        Response.Write("<table>");
                        Response.Write("<tr style='border-style: dotted;background-color: #FFFF99;' align='center'>");
                        Response.Write("<td align='left'>");
                        Response.Write("<a style=\"font-weight:bold\"> S.No </a>");
                        Response.Write("</td>");
                        Response.Write("<td align='left'>");
                        Response.Write("<a style=\"font-weight:bold\"> ShiftName </a>");
                        Response.Write("</td>");
                        Response.Write("<td align='left'>");
                        Response.Write("<a style=\"font-weight:bold\"> EmployeeNo </a>");
                        Response.Write("</td>");                        
                        Response.Write("<td align='left'>");
                        Response.Write("<a style=\"font-weight:bold\"> Name </a>");
                        Response.Write("</td>");
                        Response.Write("<td align='left'>");
                        Response.Write("<a style=\"font-weight:bold\"> IN </a>");
                        Response.Write("</td>");
                        Response.Write("<td align='left'>");
                        Response.Write("<a style=\"font-weight:bold\"> OUT </a>");
                        Response.Write("</td>");
                        Response.Write("<td align='left'>");
                        Response.Write("<a style=\"font-weight:bold\"> LATE IN </a>");
                        Response.Write("</td>");
                        Response.Write("</tr>");


                        //Response.Write("<tr>");
                        Response.Write("<tr style='border-style: dotted;' align='center'>");
                        Response.Write("<td align='left' colspan='7' <b>");
                        Response.Write(DDWAGES.Rows[K]["WAGES"].ToString());
                        Response.Write("</td>");
                        Response.Write("</tr>");


                        if (dddate.Rows.Count != 0)
                        {

                            for (int i = 0; i < dddate.Rows.Count; i++)
                            {
                                TotalCount = TotalCount + 1;
                                Response.Write("<tr style='border-style: dotted;' align='center'>");
                                Response.Write("<td>");
                                Response.Write(Convert.ToDecimal(i) + Convert.ToDecimal(1));
                                Response.Write("</td>");

                                Response.Write("<td align='left'>");
                                Response.Write(dddate.Rows[i]["Shift"].ToString());
                                Response.Write("</td>");

                                Response.Write("<td align='left'>");
                                Response.Write(dddate.Rows[i]["ExistingCode"].ToString());
                                Response.Write("</td>");
                                Response.Write("<td align='left'>");
                                Response.Write(dddate.Rows[i]["FirstName"].ToString());
                                Response.Write("</td>");

                                //string Sql = "";
                                //DataTable dt2 = new DataTable();
                                //Sql = Sql + " SELECT TimeIN,TimeOUT,Attn_Date_Str,LateIN FROM LogTime_Days WHERE Present <> '0' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
                                //dt2 = objdata.RptEmployeeMultipleDetails(Sql);

                                Response.Write("<td>");
                                Response.Write(dddate.Rows[i]["TimeIN"].ToString());
                                Response.Write("</td>");
                                Response.Write("<td>");
                                Response.Write(dddate.Rows[i]["TimeOUT"].ToString());
                                Response.Write("</td>");
                                Response.Write("<td>");
                                Response.Write(dddate.Rows[i]["LateIN"].ToString());
                                Response.Write("</td>");
                                Response.Write("</tr>");

                            }
                            Response.Write("<table>");
                            Response.Write("<tr>"); Response.Write("</tr>");
                            Response.Write("</table>");

                            Response.Write("</table>");

                        }
                    }
                    Response.Write("<table>");
                    Response.Write("<tr>");
                    Response.Write("</tr>");
                    Response.Write("</table>");

                    Response.Write("<table>");

                    Response.Write("<tr Font-Bold='true' align='center'>");
                    Response.Write("<td colspan='6' align='center'> ");
                    Response.Write("<a style=\"font-weight:bold\" align='center'> Late Comers List (" + Date1 + ") - Summary Report </a>");
                    Response.Write("</td>");
                    Response.Write("</tr>");

                    Response.Write("<tr></tr>");

                    Response.Write("<tr style='border-style: dotted;background-color: #FFFF99;' align='center'>");
                    Response.Write("<td align='left'>");
                    Response.Write("<a style=\"font-weight:bold\"> S.No </a>");
                    Response.Write("</td>");
                    Response.Write("<td align='left' colspan='3'>");
                    Response.Write("<a style=\"font-weight:bold\"> Description </a>");
                    Response.Write("</td>");
                    Response.Write("<td align='left' colspan='2'>");
                    Response.Write("<a style=\"font-weight:bold\"> Present </a>");
                    Response.Write("</td>");
                    //Response.Write("<td align='left' colspan='3'>");
                    //Response.Write("<a style=\"font-weight:bold\"> OT </a>");
                    //Response.Write("</td>");
                    Response.Write("</tr>");


                    DataTable dt2 = new DataTable();
                    SSQL = " Select Wages,COUNT(*) [Wagescount] From LogTime_Days Where (LateIN <> '' and LateIN <> '00:00') ";
                    SSQL = SSQL + " And CompCode = '" + SessionCcode + "' And LocCode = '" + SessionLcode + "' and Present <> '0.0' ";
                    SSQL = SSQL + " And Attn_Date_Str = '" + date1.AddDays(j).ToShortDateString() + "'  Group by Wages";

                    dt2 = objdata.RptEmployeeMultipleDetails(SSQL);

                    int count = 0;

                    for (int i = 0; i < dt2.Rows.Count; i++)
                    {
                        count++;
                        Response.Write("<tr style='border-style: dotted;'>");
                        Response.Write("<td align='center'>");
                        Response.Write("<a style=\"font-weight:bold\"> " + count + " </a>");
                        Response.Write("</td>");
                        Response.Write("<td align='center' colspan='3'>");
                        Response.Write("<a style=\"font-weight:bold\"> " + dt2.Rows[i]["Wages"] + " </a>");
                        Response.Write("</td>");
                        Response.Write("<td align='center' colspan='2'>");
                        Response.Write("<a style=\"font-weight:bold\">" + dt2.Rows[i]["Wagescount"] + " </a>");
                        Response.Write("</td>");
                       
                        Response.Write("</tr>");
                    }

                    Response.Write("<tr style='border-style: dotted;'>");
                    Response.Write("<td></td>");
                    Response.Write("<td align='center' colspan='3'>");
                    Response.Write("<a style=\"font-weight:bold\"> Total </a>");
                    Response.Write("</td>");
                    Response.Write("<td align='center' colspan='2'>");
                    Response.Write("<a style=\"font-weight:bold\">" + TotalCount + " </a>");
                    Response.Write("</td>");

                    Response.Write("</tr>");

                    Response.Write("</table>");
                    Response.Write("<table>");

                    TotalCount = 0;

                }

                Response.Write("</table>");
                Response.Write("</table>");
                Response.Write("</table>");
                Response.End();
                Response.Clear();
            }
            else
            {

            }

        }

        catch (Exception ex)
        {

        }
    }

}