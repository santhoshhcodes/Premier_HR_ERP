using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using System.Data;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using Altius.BusinessAccessLayer.BALDataAccess;
using System.Security.Cryptography;
using System.Collections.Specialized;
using System.Text;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using WebFormsTest;
using Microsoft.Office;
using Excel = Microsoft.Office.Interop.Excel;
using System.Runtime.InteropServices;
using System.Collections;

public partial class Reporting_To_Report : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();
    string SessionAdmin;
    string SessionCcode;
    string SessionLcode;
    string SSQL;
    DateTime date1;
    DateTime Date2 = new DateTime();
    int intK;
    DataTable AutoDTable = new DataTable();
    string Date_Value_Str;

    DataTable dt = new DataTable();
    System.Web.UI.WebControls.DataGrid grid =
                           new System.Web.UI.WebControls.DataGrid();

    protected void Page_Load(object sender, EventArgs e)
    {


        if (Session["Isadmin"] == null)
        {
            Response.Redirect("../Default.aspx");
            Response.Write("Your session expired");
        }
        SessionAdmin = Session["Isadmin"].ToString();
        SessionCcode = Session["Ccode"].ToString();
        SessionLcode = Session["Lcode"].ToString();


        if (!IsPostBack)
        {
            Page.Title = "HR Module :: Master";
            //HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Link_Admin_Master"));
            //li.Attributes.Add("class", "droplink active open");
            Fin_Year_Add();
            Load_EmpType();

        }
        Load_TwoDates();
    }
    private void Load_EmpType()
    {
        SSQL = "Select EmpType from MstEmployeeType";
        dt = objdata.RptEmployeeMultipleDetails(SSQL);
        ddlEmployee.DataSource = dt;
        DataRow dr = dt.NewRow();
        dr["EmpType"] = "-Select-";
        dr["EmpType"] = "-Select-";
        dt.Rows.InsertAt(dr, 0);
        ddlEmployee.DataValueField = "EmpType";
        ddlEmployee.DataTextField = "EmpType";
        ddlEmployee.DataBind();

    }

    private void Load_Emp()
    {
        SSQL = "Select EmpNo from Employee_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and CatName='" + ddlEmployee.SelectedItem.Text + "'";
        dt = objdata.RptEmployeeMultipleDetails(SSQL);
        ddlEmpNo.DataSource = dt;
        DataRow dr = dt.NewRow();
        dr["EmpNo"] = "0";
        dr["EmpNo"] = "0";
        dt.Rows.InsertAt(dr, 0);
        ddlEmpNo.DataValueField = "EmpNo";
        ddlEmpNo.DataTextField = "EmpNo";
        ddlEmpNo.DataBind();
    }
    protected void ddlEmployee_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        Load_Emp();
    }
    public void Fin_Year_Add()
    {
        int CurrentYear;


        CurrentYear = System.DateTime.Now.Year;

        ddlYear.Items.Clear();
        ddlYear.Items.Add("-Select-");
        for (int i = 0; i < 11; i++)
        {
            ddlYear.Items.Add(Convert.ToString(CurrentYear));
            CurrentYear = CurrentYear - 1;
        }

    }
    protected void ddlYear_SelectedIndexChanged(object sender, EventArgs e)
    {
        //Load_Data_EL_Credit();
    }
    public void Load_TwoDates()
    {
        if (ddlMonth.SelectedValue != "-Select-")
        {
            if (ddlYear.SelectedValue != "-select-")
            {
                decimal Month_Total_days = 0;
                string Month_Last = "";
                string Year_Last = "0";
                string Temp_Years = "";
                string[] Years;
                string FromDate = "";
                string ToDate = "";

                Temp_Years = ddlYear.SelectedValue;
                // Years = Temp_Years.Split('-');
                if ((ddlMonth.SelectedValue == "January") || (ddlMonth.SelectedValue == "March") || (ddlMonth.SelectedValue == "May") || (ddlMonth.SelectedValue == "July") || (ddlMonth.SelectedValue == "August") || (ddlMonth.SelectedValue == "October") || (ddlMonth.SelectedValue == "December"))
                {
                    Month_Total_days = 31;
                }
                else if ((ddlMonth.SelectedValue == "April") || (ddlMonth.SelectedValue == "June") || (ddlMonth.SelectedValue == "September") || (ddlMonth.SelectedValue == "November"))
                {
                    Month_Total_days = 30;
                }

                else if (ddlMonth.SelectedValue == "February")
                {
                    int yrs = (Convert.ToInt32(Temp_Years));
                    if ((yrs % 4) == 0)
                    {
                        Month_Total_days = 29;
                    }
                    else
                    {
                        Month_Total_days = 28;
                    }
                }
                switch (ddlMonth.SelectedItem.Text)
                {
                    case "January":
                        Month_Last = "01";
                        break;
                    case "February":
                        Month_Last = "02";
                        break;
                    case "March":
                        Month_Last = "03";
                        break;
                    case "April":
                        Month_Last = "04";
                        break;
                    case "May":
                        Month_Last = "05";
                        break;
                    case "June":
                        Month_Last = "06";
                        break;
                    case "July":
                        Month_Last = "07";
                        break;
                    case "August":
                        Month_Last = "08";
                        break;
                    case "September":
                        Month_Last = "09";
                        break;
                    case "October":
                        Month_Last = "10";
                        break;
                    case "November":
                        Month_Last = "11";
                        break;
                    case "December":
                        Month_Last = "12";
                        break;
                    default:
                        break;
                }

                if ((ddlMonth.SelectedValue == "January") || (ddlMonth.SelectedValue == "February") || (ddlMonth.SelectedValue == "March"))
                {
                    Year_Last = Temp_Years;
                }
                else
                {
                    Year_Last = Temp_Years;
                }
                FromDate = "01" + "/" + Month_Last + "/" + Year_Last;
                ToDate = Month_Total_days + "/" + Month_Last + "/" + Year_Last;

                txtfromDate.Text = FromDate.ToString();
                txtTodate.Text = ToDate.ToString();

            }
            else
            {
                txtTodate.Text = "";
                txtfromDate.Text = "";
            }

        }
    }
    protected void ddlMonth_SelectedIndexChanged(object sender, EventArgs e)
    {
        //if (ddlYear.SelectedValue == "-Select-")
        //{
        //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select Year');", true);
        //}
        //else
        //{
        Load_TwoDates();
        //Load_Data_EL_Credit();
        // }
    }

    protected void btndownload_Click(object sender, EventArgs e)
    {
        bool ErrFlag = false;

        if (ddlEmployee.SelectedValue == "-Select-")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select Employee Category');", true);
        }

        if (ddlMonth.SelectedValue == "-Select-")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select Month');", true);
        }

        double Total_Time_get;
        DataTable dt = new DataTable();
        DataTable dt1 = new DataTable();
        DataTable mLocalDS = new DataTable();

        AutoDTable.Columns.Add("SNo");
        AutoDTable.Columns.Add("DeptName");
        AutoDTable.Columns.Add("MachineID");
        AutoDTable.Columns.Add("ExistingCode");
        AutoDTable.Columns.Add("FirstName");

        //AutoDTable.Columns.Add("Category");
        //AutoDTable.Columns.Add("Source");
        //AutoDTable.Columns.Add("Grade");

        date1 = Convert.ToDateTime(txtfromDate.Text);
        string dat = txtTodate.Text;
        Date2 = Convert.ToDateTime(dat);
        string Query_header = "";
        string Query_Pivot = "";

        int daycount = (int)((Date2 - date1).TotalDays);
        int daysAdded = 0;

        while (daycount >= 0)
        {
            DateTime dayy = Convert.ToDateTime(date1.AddDays(daysAdded).ToShortDateString());
            //string day1=string.Format("{MM/dd/yyyy}",date1.AddDays(daysAdded));
            AutoDTable.Columns.Add(Convert.ToString(dayy.ToShortDateString()));

            daycount -= 1;
            daysAdded += 1;
        }

        AutoDTable.Columns.Add("Total");

        if (!ErrFlag)
        {
            SSQL = "select MachineID_Encrypt,MachineID,isnull(FirstName,'') as FirstName,ExistingCode,DeptName,";
            SSQL = SSQL + " OTEligible,WeekOff,DOJ from Employee_Mst ";
            SSQL = SSQL + " Where CompCode='" + Session["Ccode"].ToString() + "' And LocCode='" + Session["Lcode"].ToString() + "' and IsActive='Yes' ";
            if (ddlEmployee.SelectedValue != "-Select-")
            {
                SSQL = SSQL + " And CatName='" + ddlEmployee.SelectedItem.Text + "'";
            }
            if (ddlEmpNo.SelectedValue != "0")
            {
                SSQL = SSQL + " And EmpNo ='" + ddlEmpNo.SelectedItem.Text + "'";
            }
            SSQL = SSQL + " Group by MachineID_Encrypt,MachineID,FirstName,ExistingCode,DeptName,OTEligible,WeekOff,DOJ order by ExistingCode";
            dt = objdata.RptEmployeeMultipleDetails(SSQL); 

            intK = 0;

            decimal Present_Count;

            int SNo = 1;

            for (int i = 0; i < dt.Rows.Count; i++)
            {

                AutoDTable.NewRow();
                AutoDTable.Rows.Add();

                string MachineID = dt.Rows[i]["MachineID_Encrypt"].ToString();

                if (MachineID == "10004")
                {
                    string CheckVal = "12";
                }

                AutoDTable.Rows[intK]["SNo"] = SNo;
                AutoDTable.Rows[intK]["DeptName"] = dt.Rows[i]["DeptName"].ToString();
                AutoDTable.Rows[intK]["MachineID"] = dt.Rows[i]["MachineID"].ToString();
                AutoDTable.Rows[intK]["ExistingCode"] = dt.Rows[i]["ExistingCode"].ToString();
                AutoDTable.Rows[intK]["FirstName"] = dt.Rows[i]["FirstName"].ToString();
                string Emp_WH = dt.Rows[i]["WeekOff"].ToString();
                string DOJ_Date_Str = "";

                int count = 5;
                decimal count1 = 0;
                decimal count2 = 0;
                decimal count3 = 0;


                DateTime Query_Date_Check = new DateTime();
                DateTime DOJ_Date_Check_Emp = new DateTime();


                for (int j = 0; j < daysAdded; j++)
                {
                    DateTime dayy = Convert.ToDateTime(date1.AddDays(j).ToShortDateString());

                    string Date1 = dayy.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

                    Date_Value_Str = dayy.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture);


                    Query_Date_Check = Convert.ToDateTime(Date_Value_Str.ToString());
                    //DOJ_Date_Check_Emp = Convert.ToDateTime(DOJ_Date_Str.ToString());
                    //if (DOJ_Date_Check_Emp <= Query_Date_Check)
                    //{

                    SSQL = "Select count(*) as CCount from LogTime_Canteen where CompCode='" + Session["Ccode"].ToString() + "' And LocCode='" + Session["Lcode"].ToString() + "'";
                    SSQL = SSQL + " And MachineID='" + MachineID + "' And CONVERT(date,TimeIN,103) = CONVERT(date,'" + Date1 + "',103)";

                    dt1 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (dt1.Rows.Count >= 0)
                    {
                        Present_Count = (Convert.ToDecimal(dt1.Rows[0]["CCount"].ToString()) * Convert.ToDecimal(10));
                        AutoDTable.Rows[intK]["" + dayy.ToShortDateString() + ""] = "<span style=color:green;text-align:center;><b>" + Present_Count + "</b></span>";
                    }
                    else
                    {
                        Present_Count = 0;
                        //AutoDTable.Rows[intK]["" + dayy.ToShortDateString() + ""] = "<span style=color:green><b>" + Present_Count + "</b></span>";
                    }

                    count1 = count1 + Convert.ToDecimal(Present_Count);
                    SNo = SNo + 1;

                }

                AutoDTable.Rows[intK]["Total"] = count1;
                intK = intK + 1;

            }

            grid.DataSource = AutoDTable;
            grid.DataBind();
            string attachment = "attachment;filename=CANTEEN_REPORT.xls";
            Response.ClearContent();
            Response.AddHeader("content-disposition", attachment);
            Response.ContentType = "application/ms-excel";
            grid.HeaderStyle.Font.Bold = true;
            System.IO.StringWriter stw = new System.IO.StringWriter();
            HtmlTextWriter htextw = new HtmlTextWriter(stw);
            grid.RenderControl(htextw);
            Response.Write("<table>");
            
            Response.Write("<tr Font-Bold='true' align='left'>");
            Response.Write("<td colspan='10'>");
            Response.Write("<a style=\"font-weight:bold\">Canteen -" + Session["Lcode"].ToString() + "-" + txtfromDate.Text + "-" + txtTodate.Text + "</a>");

            Response.Write("</td>");
            Response.Write("</tr>");
           
            Response.Write("</table>");
            Response.Write(stw.ToString());
            Response.End();
            Response.Clear();

        }
    }
}







