using Altius.BusinessAccessLayer.BALDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
public partial class HR_Reports_DailyBasicAbsentRpt : System.Web.UI.Page
{
    string SessionCompanyName;
    string SessionLocationName;
    string SessionAdmin;
    string SessionCcode;
    string SessionLcode;
    string SessionUserType;
    string Division;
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
    int wagescount = 0;
    string SSQL = "";
    DataTable AutoDTable = new DataTable();
    DataTable OTdata = new DataTable();
    DataTable MEmployeeDS = new DataTable();
    DateTime date1;
    DateTime date2;
    DateTime Date2 = new DateTime();
    int intK;
    string FromDate;
    string ToDate;
    string Date_Value_Str;
    string Date_Value_Str1;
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
        else
        {

            if (!IsPostBack)
            {
                Page.Title = "Spay Module | Report- OT Report";

            }

            SessionCcode = Session["Ccode"].ToString();
            SessionLcode = Session["Lcode"].ToString();
            SessionUserType = Session["Isadmin"].ToString();
            Status = Request.QueryString["Status"].ToString();
            Division = Request.QueryString["Division"].ToString();
            //      TempWages = Request.QueryString["Wages"].ToString();
            WagesType = TempWages.Replace("_", "&");
            WagesType = Request.QueryString["wages"].ToString();
            TokenNo = Request.QueryString["TokenNo"].ToString();
            FromDate = Request.QueryString["FromDate"].ToString();
            ToDate = Request.QueryString["ToDate"].ToString();
            //       Rpt_Type_Str = Request.QueryString["Rpt_Type_Str"].ToString();
            SessionUserType_1 = SessionUserType;
            Daily_Basic_Absent_Report();
        }
    }

    private void Daily_Basic_Absent_Report()
    {
        try
        {

            double Total_Time_get;
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            DataTable dt3 = new DataTable();
            DataTable mLocalDS = new DataTable();

            string dat = ToDate;
            date2 = Convert.ToDateTime(dat);

            DataTable DT_WagesType = new DataTable();
            DateTime Date1 = Convert.ToDateTime(FromDate);
            DateTime Date2 = Convert.ToDateTime(ToDate);

            int daycount = (int)((Date2 - Date1).TotalDays);

            int daysAdded = daycount + 1;
            DateTime dayy = Convert.ToDateTime(FromDate);



            SSQL = "select distinct wages from Employee_Mst where LocCode='" + SessionLcode + "' and wages !='' And Isactive='Yes'";

            if (WagesType != "-Select-")
            {
                SSQL = SSQL + " and Wages='" + WagesType + "'";

            }
            if (TokenNo != "")
            {
                SSQL = SSQL + " and Existingcode='" + TokenNo + "'";
            }

            DT_WagesType = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT_WagesType.Rows.Count > 0)
            {
                string attachment = "attachment;filename=Daily_Basic_Leave_Report_" + DateTime.Now.ToString("mmss") + ".xls";
                Response.AddHeader("content-disposition", attachment);
                Response.ContentType = "application/ms-excel";

                Response.Write("<table>");

                DataTable DT_Loc = new DataTable();

                SSQL = "Select isnull(Loc_Short,'')[LocName],isnull(LocAddress,'')[LocAddress] from LocationMst Where Ccode='" + SessionCcode + "' ";
                SSQL = SSQL + " and LCode='" + SessionLcode + "' ";

                DT_Loc = objdata.RptEmployeeMultipleDetails(SSQL);

                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='5'>");
                Response.Write("<a style=\"font-weight:bold\">PREMIER LIMITED " + DT_Loc.Rows[0]["LocName"].ToString() + "</a>");
                Response.Write("</td>");
                Response.Write("</tr>");

                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='5'>");
                Response.Write("<a style=\"font-weight:bold\">" + DT_Loc.Rows[0]["LocAddress"].ToString() + "</a>");
                Response.Write("</td>");
                Response.Write("</tr>");

                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='5'>");
                Response.Write("<a style=\"font-weight:bold\"> Daily Basic Absent </a>");
                Response.Write("</td>");
                Response.Write("</tr>");

                Response.Write("</table>");

                for (int i = 0; i < daysAdded; i++)
                {

                    for (int K = 0; K < DT_WagesType.Rows.Count; K++)
                    {

                        int count = 0;

                        SSQL = "select LD.ExistingCode,LD.FirstName from LogTime_Days LD ";
                        SSQL = SSQL + " Inner join Employee_Mst EM on LD.FirstName =EM.FirstName and LD.LocCode=EM.LocCode and LD.MachineID=EM.MachineID ";
                        SSQL = SSQL + " Where EM.wages='" + DT_WagesType.Rows[K]["wages"] + "' And EM.Isactive='Yes' and ";

                        if (TokenNo != "")
                        {
                            SSQL = SSQL + "  EM.MachineID='" + TokenNo + "' and";
                        }
                        if (WagesType != "-Select-")
                        {
                            SSQL = SSQL + "  EM.Wages='" + WagesType + "' and";

                        }
                        if (Division != "-Select-")
                        {
                            SSQL = SSQL + "  EM.Division = '" + Division + "' and";
                        }

                        SSQL = SSQL + " CONVERT(datetime,LD.Attn_Date,103) = CONVERT(datetime,'" + dayy.AddDays(i) + "',103) ";

                        SSQL = SSQL + " And present!='1' and wh_count!='1' and Attn_Status='A' and LD.LocCode='" + SessionLcode + "'";


                        dt1 = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (dt1.Rows.Count > 0)
                        {
                            Response.Write("<table>");
                            Response.Write("<tr Font-Bold='true' align='center'>");
                            Response.Write("<td colspan='5'>");
                            Response.Write("<a style=\"font-weight:bold\">Date : " + dayy.AddDays(i).ToShortDateString() + "</a>");
                            Response.Write("</td>");
                            Response.Write("</tr>");

                            Response.Write("<tr Font-Bold='true' align='center'>");
                            Response.Write("<td colspan='5' <b> ");
                            Response.Write("<a style=\"font-weight:bold\">Wages Type: " + DT_WagesType.Rows[K]["wages"] + "</a>");
                            Response.Write("</td>");
                            Response.Write("</tr>");
                            Response.Write("</table>");


                            Response.Write("<table> <tr></tr></table>");

                            Response.Write("<table>");
                            Response.Write("<tr style='border-style: dotted;background-color: #FFFF99;' align='center'>");

                            Response.Write("<td align='Center'> <b>");
                            Response.Write("S.NO");
                            Response.Write("</td>");

                            Response.Write("<td align='Center'> <b>");
                            Response.Write("Employee No");
                            Response.Write("</td>");

                            Response.Write("<td align='Center' colspan='3'> <b>");
                            Response.Write("Employee Name");
                            Response.Write("</td>");

                            Response.Write("</tr>");

                            Response.Write("<tr style='border-style: dotted;' align='center'>");
                            Response.Write("<td align='Center'colspan='5' >" + DT_WagesType.Rows[K]["wages"] + "<b>");
                            Response.Write("</tr>");


                            //  int count = 0;
                            for (int j = 0; j < dt1.Rows.Count; j++)
                            {
                                count++;
                                Response.Write("<tr style='border-style: dotted;' align='center'>");

                                Response.Write("<td align='Center'>" + count + "</td>");
                                Response.Write("<td align='Center'>" + dt1.Rows[j]["ExistingCode"].ToString() + "</td>");
                                Response.Write("<td align='left' colspan='3'>" + dt1.Rows[j]["FirstName"].ToString() + "</td>");
                                Response.Write("</tr>");
                            }

                            Response.Write("</Table>");

                            Response.Write("<Table><tr></tr></Table>");

                            //summary
                            Response.Write("<table>");
                            Response.Write("<tr align='center'>");

                            Response.Write("<td colspan='5' align='Center'> <b>");
                            Response.Write("Absent List(" + dayy.AddDays(i).ToShortDateString() + ")-Summary Report </b>");
                            Response.Write("</td>");
                            Response.Write("</tr>");


                            Response.Write("<tr style='border-style: dotted;background-color: #FFFF99;' align='center'>");
                            Response.Write("<td align='Center'> <b>");
                            Response.Write("S.NO");
                            Response.Write("</td>");
                            Response.Write("<td align='Center'> <b>");
                            Response.Write("Description");
                            Response.Write("</td>");
                            Response.Write("<td align='Center'> <b>");
                            Response.Write("Complement");
                            Response.Write("</td>");
                            Response.Write("<td align='Center'> <b>");
                            Response.Write("Absent");
                            Response.Write("</td>");
                            Response.Write("<td align='Center'> <b>");
                            Response.Write("Shoft-Fall");
                            Response.Write("</td>");
                            Response.Write("</tr>");


                            Response.Write("<tr style='border-style: dotted;' align='Center'>");
                            //  Response.Write("<td>");

                            Response.Write("<td align='Center'>" + 1 + "</td>");
                            Response.Write("<td align='Center'>" + DT_WagesType.Rows[K]["wages"] + "</td>");
                            Response.Write("<td align='Center'>" + 0 + "</td>");
                            Response.Write("<td align='Center'>" + count + "</td>");
                            Response.Write("<td align='Center'>" + count + "</td>");
                            Response.Write("</tr>");
                            Response.Write("</table>");

                            Response.Write("<Table>");
                            Response.Write("<tr></tr>");
                            Response.Write("</Table>");


                        }
                    }
                }

                grid.HeaderStyle.Font.Bold = true;
                System.IO.StringWriter stw = new System.IO.StringWriter();
                HtmlTextWriter htextw = new HtmlTextWriter(stw);
                grid.RenderControl(htextw);

                Response.Write(stw.ToString());
                Response.End();
                Response.Clear();
            }
        }
        catch (Exception ex)
        {

        }
    }





}