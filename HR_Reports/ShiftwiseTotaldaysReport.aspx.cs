using Altius.BusinessAccessLayer.BALDataAccess;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class HR_Reports_ShiftwiseTotaldaysReport : System.Web.UI.Page
{


    string FromDate = "";
    string ToDate = "";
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
    string TokenNo = "";
    string EmpName = "";
    int count = 0;
    DataTable AutoDTable = new DataTable();
    DataTable Data1 = new DataTable();
    DataTable Data2 = new DataTable();

    string Division = ""; string status = "";
    DateTime EmpdateIN; string wages;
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
                Page.Title = "Spay Module | Report-Employee DayWise Report";
            }

            SessionCcode = Session["Ccode"].ToString();
            SessionLcode = Session["Lcode"].ToString();
            SessionAdmin = Session["Isadmin"].ToString();
            SessionUserType = Session["Isadmin"].ToString();
            TokenNo = Request.QueryString["TokenNo"].ToString();
            Division = Request.QueryString["Division"].ToString();
            FromDate = Request.QueryString["FromDate"].ToString();
            ToDate = Request.QueryString["ToDate"].ToString();
            wages = Request.QueryString["Wages"].ToString();

            DataSet ds = new DataSet();

            DataColumn auto = new DataColumn();
            auto.AutoIncrement = true;
            auto.AutoIncrementSeed = 1;




            AutoDTable.Columns.Add("S.No");
            AutoDTable.Columns.Add("Employee NO");
            AutoDTable.Columns.Add("Name");
            AutoDTable.Columns.Add("Catergory");
            AutoDTable.Columns.Add("Sub-Catergory");
            AutoDTable.Columns.Add("Division");
            Attd_Between_Dates();
        }
    }
    private void Attd_Between_Dates()
    {
        try   // int count = 0;
        {
            date1 = Convert.ToDateTime(FromDate);
            date2 = Convert.ToDateTime(ToDate);
            if (date1 > date2)
                return;





            SSQL = "Select Division,MachineID,FirstName,Wages,SubSection_Name,isnull(SHIFT1,'0') as SHIFT1,isnull(SHIFT2,'0') as SHIFT2,isnull(SHIFT3,'0') as SHIFT3,isnull(SHIFT4,'0') as";
            SSQL = SSQL + " SHIFT4,isnull(SHIFT5,'0') as SHIFT5,isnull(GENERAL,'0') as GENERAL,isnull([No Shift],'0') as [No Shift] from";
            SSQL = SSQL + "(select LD.MachineID,sum(cast(LD.Present as decimal(18, 2))) as Total,em.FirstName,em.Wages,em.SubSection_Name,LD.Division,LD.Shift";
            SSQL = SSQL + " from LogTime_Days LD join employee_Mst em on LD.CompCode=em.CompCode And LD.LocCode=em.LocCode And LD.MachineID = em.MachineID where";
            if (TokenNo != "")
            {
                SSQL = SSQL + "  LD.MachineID='" + TokenNo + "' and";
            }
            if (wages != "-Select-")
            {
                SSQL = SSQL + "  LD.Wages='" + wages + "' and";

            }
            if (Division != "-Select-")
            {
                SSQL = SSQL + "  LD.Division = '" + Division + "' and";
            }

            SSQL = SSQL + " CONVERT(datetime, LD.Attn_Date,103) >= CONVERT(datetime, '" + date1 + "', 103)";
            SSQL = SSQL + " And CONVERT(datetime, LD.Attn_Date,103) <= CONVERT(datetime, '" + date2 + "', 103) and LD.CompCode = '" + SessionCcode + "' and ";
            SSQL = SSQL + " LD.LocCode = '" + SessionLcode + "'and shift != 'Leave' Group by LD.MachineID,em.FirstName,em.Wages,em.SubSection_Name,LD.Division,LD.Shift) as c";
            SSQL = SSQL + " pivot(max(Total) for shift in (SHIFT1, SHIFT2,SHIFT3,SHIFT4,SHIFT5,GENERAL,[No Shift])) as av";





            Data1 = objdata.RptEmployeeMultipleDetails(SSQL);

            SSQL = "select Distinct Shift from LogTime_Days where LocCode='" + SessionLcode + "' and CompCode='" + SessionCcode + "'and ";
            SSQL = SSQL + " shift in ('SHIFT1', 'SHIFT2','SHIFT3','SHIFT4','SHIFT5','GENERAL','No Shift') ";
            SSQL = SSQL + " And CONVERT(datetime, Attn_Date,103) >= CONVERT(datetime, '" + date1 + "', 103)";
            SSQL = SSQL + " And CONVERT(datetime, Attn_Date,103) <= CONVERT(datetime, '" + date2 + "', 103)  order by Shift";
            Data2 = objdata.RptEmployeeMultipleDetails(SSQL);

            for (int j = 0; j < Data2.Rows.Count; j++)
            {

                AutoDTable.Columns.Add(Data2.Rows[j]["Shift"].ToString());
                //AutoDTable.Columns.Add("Shift-II");
                //AutoDTable.Columns.Add("Shift-III");
                //AutoDTable.Columns.Add("Shift-IV");
                //AutoDTable.Columns.Add("Shift-V");
                //AutoDTable.Columns.Add("General");
                //AutoDTable.Columns.Add("No-Shift");

            }
            AutoDTable.Columns.Add("Total_Days");

            for (int i = 0; i < Data1.Rows.Count; i++)
            {



                string Total_Days = "0";
                if (Data2.AsEnumerable().Any(X => X.Field<String>("Shift") == "GENERAL"))
                {
                    Total_Days = (Convert.ToDecimal(Total_Days) + Convert.ToDecimal(Data1.Rows[i]["GENERAL"].ToString())).ToString();
                }

                if (Data2.AsEnumerable().Any(X => X.Field<String>("Shift") == "No Shift"))
                {
                    Total_Days = (Convert.ToDecimal(Total_Days) + Convert.ToDecimal(Data1.Rows[i]["No Shift"].ToString())).ToString();
                }

                if (Data2.AsEnumerable().Any(X => X.Field<String>("Shift") == "SHIFT1"))
                {
                    Total_Days = (Convert.ToDecimal(Total_Days) + Convert.ToDecimal(Data1.Rows[i]["SHIFT1"].ToString())).ToString();
                }
                if (Data2.AsEnumerable().Any(X => X.Field<String>("Shift") == "SHIFT2"))
                {
                    Total_Days = (Convert.ToDecimal(Total_Days) + Convert.ToDecimal(Data1.Rows[i]["SHIFT2"].ToString())).ToString();
                }
                if (Data2.AsEnumerable().Any(X => X.Field<String>("Shift") == "SHIFT3"))
                {
                    Total_Days = (Convert.ToDecimal(Total_Days) + Convert.ToDecimal(Data1.Rows[i]["SHIFT3"].ToString())).ToString();
                }
                if (Data2.AsEnumerable().Any(X => X.Field<String>("Shift") == "SHIFT4"))
                {
                    Total_Days = (Convert.ToDecimal(Total_Days) + Convert.ToDecimal(Data1.Rows[i]["SHIFT4"].ToString())).ToString();
                }
                if (Data2.AsEnumerable().Any(X => X.Field<String>("Shift") == "SHIFT5"))
                {
                    Total_Days = (Convert.ToDecimal(Total_Days) + Convert.ToDecimal(Data1.Rows[i]["SHIFT5"].ToString())).ToString();
                }
                if (Convert.ToDecimal(Total_Days) != 0)
                {
                    count++;
                    AutoDTable.NewRow();
                    AutoDTable.Rows.Add();
                    AutoDTable.Rows[AutoDTable.Rows.Count - 1][0] = count;

                    int lp = 0;
                    if (Data1.Rows[i]["MachineID"].ToString() != "")
                    {
                        string Machineid = Data1.Rows[i]["MachineID"].ToString();
                        AutoDTable.Rows[AutoDTable.Rows.Count - 1][1] = Machineid;
                    }
                    if (Data1.Rows[i]["FirstName"].ToString() != "")
                    {

                        AutoDTable.Rows[AutoDTable.Rows.Count - 1][2] = Data1.Rows[i]["FirstName"].ToString();
                        EmpName = Data1.Rows[i]["FirstName"].ToString();
                    }
                    if (Data1.Rows[i]["Wages"].ToString() != "")
                    {

                        AutoDTable.Rows[AutoDTable.Rows.Count - 1][3] = Data1.Rows[i]["Wages"].ToString();
                    }
                    if (Data1.Rows[i]["SubSection_Name"].ToString() != "")
                    {

                        AutoDTable.Rows[AutoDTable.Rows.Count - 1][4] = Data1.Rows[i]["SubSection_Name"].ToString();
                    }
                    if (Data1.Rows[i]["Division"].ToString() != "")
                    {

                        AutoDTable.Rows[AutoDTable.Rows.Count - 1][5] = Data1.Rows[i]["Division"].ToString();
                    }

                    if (Data2.AsEnumerable().Any(X => X.Field<String>("Shift") == "GENERAL"))
                    {

                        AutoDTable.Rows[AutoDTable.Rows.Count - 1]["GENERAL"] = Data1.Rows[i]["GENERAL"].ToString();
                    }

                    if (Data2.AsEnumerable().Any(X => X.Field<String>("Shift") == "No Shift"))
                    {
                        AutoDTable.Rows[AutoDTable.Rows.Count - 1]["No Shift"] = Data1.Rows[i]["No Shift"].ToString();
                    }

                    if (Data2.AsEnumerable().Any(X => X.Field<String>("Shift") == "SHIFT1"))
                    {
                        AutoDTable.Rows[AutoDTable.Rows.Count - 1]["SHIFT1"] = Data1.Rows[i]["SHIFT1"].ToString();
                    }
                    if (Data2.AsEnumerable().Any(X => X.Field<String>("Shift") == "SHIFT2"))
                    {
                        AutoDTable.Rows[AutoDTable.Rows.Count - 1]["SHIFT2"] = Data1.Rows[i]["SHIFT2"].ToString();
                    }
                    if (Data2.AsEnumerable().Any(X => X.Field<String>("Shift") == "SHIFT3"))
                    {
                        AutoDTable.Rows[AutoDTable.Rows.Count - 1]["SHIFT3"] = Data1.Rows[i]["SHIFT3"].ToString();
                    }
                    if (Data2.AsEnumerable().Any(X => X.Field<String>("Shift") == "SHIFT4"))
                    {
                        AutoDTable.Rows[AutoDTable.Rows.Count - 1]["SHIFT4"] = Data1.Rows[i]["SHIFT4"].ToString();
                    }
                    if (Data2.AsEnumerable().Any(X => X.Field<String>("Shift") == "SHIFT5"))
                    {
                        AutoDTable.Rows[AutoDTable.Rows.Count - 1]["SHIFT5"] = Data1.Rows[i]["SHIFT5"].ToString();
                    }
                    //if (Data2.AsEnumerable().Any(X => X.Field<String>("Shift") == "SHIFT5"))
                    //{
                    //    AutoDTable.Rows[i][12] = Data1.Rows[i]["SHIFT5"].ToString();
                    //}
                    AutoDTable.Rows[AutoDTable.Rows.Count - 1]["Total_Days"] = Total_Days.ToString();

                }
            }


            grid.DataSource = AutoDTable;
            grid.DataBind();

            string attachment = "attachment;filename=Shift_Wise_Present_Total_Days_" + Convert.ToDateTime(DateTime.Now).ToString("mmss") + ".xls";
            Response.ClearContent();
            Response.AddHeader("content-disposition", attachment);
            Response.ContentType = "application/ms-excel";

            grid.HeaderStyle.Font.Bold = true;
            System.IO.StringWriter stw = new System.IO.StringWriter();
            HtmlTextWriter htextw = new HtmlTextWriter(stw);
            grid.RenderControl(htextw);
            Response.Write("<table>");
            Response.Write("<tr Font-Bold='true' align='center'>");
            Response.Write("<td colspan='12'> <b>");
            Response.Write("<a style=\"font-weight:bold\"> PREMIER LIMITED - " + SessionLcode + "</a>");

            Response.Write("</td>");
            Response.Write("</tr>");

            Response.Write("<tr Font-Bold='true' align='center'>");
            Response.Write("<td colspan='12'>");

            Response.Write("<a style=\"font-weight:bold\"> ShiftWise Total Days </a>");
            Response.Write("</td>");
            Response.Write("</tr>");

            Response.Write("<tr Font-Bold='true' align='center'>");
            Response.Write("<td colspan='12'>");
            Response.Write("<a style=\"font-weight:bold\">Date: " + FromDate + " TO " + ToDate + "</a>");
            Response.Write("</td>");
            Response.Write("</tr>");

            Response.Write("</table>");
            Response.Write(stw.ToString());
            Response.End();
            Response.Clear();


        }

        catch (Exception ex)
        {

        }
    }
}