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
            Page.Title = "PREMIER :: Master";
            //HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Link_Admin_Master"));
            //li.Attributes.Add("class", "droplink active open");

            Fin_Year_Add();

            Load_Data_EmpDet();
            txtfromDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
        }
    }

    private void Load_Data_EmpDet()
    {
        try
        {
            string TableName;

            TableName = "Employee_Mst";

            string SSQL = "";
            DataTable DT = new DataTable();

            ddlEmpNo.Items.Clear();
            SSQL = "Select ExistingCode,(ExistingCode+' -> '+FirstName) as Emp from " + TableName + " where CompCode='" + SessionCcode + "' ";
            SSQL = SSQL + " And LocCode ='" + SessionLcode + "' And IsActive='Yes'";

            DT = objdata.RptEmployeeMultipleDetails(SSQL);
            ddlEmpNo.DataSource = DT;
            DataRow dr = DT.NewRow();
            dr["ExistingCode"] = "-Select-";
            dr["Emp"] = "-Select-";
            DT.Rows.InsertAt(dr, 0);
            ddlEmpNo.DataTextField = "Emp";
            ddlEmpNo.DataValueField = "ExistingCode";
            ddlEmpNo.DataBind();
        }
        catch (Exception ex)
        {

        }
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

    protected void ddlMonth_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void btndownload_Click(object sender, EventArgs e)
    {
        try
        {
            SSQL = "Select ROW_NUMBER() over(order by MachineID)[S No],MachineID[EmpNo],FirstName[Name],DeptName[Department],";
            SSQL = SSQL + " Designation,Multi_IN[Punch IN],Multi_OUT[Punch OUT] from LogTime_Days";
            SSQL = SSQL + " Where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and MachineID='"+ ddlEmpNo.SelectedValue + "' and CONVERT(Date,Attn_Date_Str,103)=CONVERT(date,'" + txtfromDate.Text + "',103)";
            DataTable DT = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT.Rows.Count > 0)
            {
                grid.DataSource = DT;
                grid.DataBind();
                string attachment = "attachment;filename=PUNCHING_REPORT.xls";
                Response.ClearContent();
                Response.AddHeader("content-disposition", attachment);
                Response.ContentType = "application/ms-excel";
                grid.HeaderStyle.Font.Bold = true;
                System.IO.StringWriter stw = new System.IO.StringWriter();
                HtmlTextWriter htextw = new HtmlTextWriter(stw);
                grid.RenderControl(htextw);

                Response.Write("<table><tr Font-Bold='true'><td colspan='7' align='center'><a style=\"font-weight:bold;align='center'\">PREMIER LIMITED</a></td></tr></table>");
                Response.Write("<table><tr Font-Bold='true'><td colspan='7' align='center'><a style=\"font-weight:bold;align='center'\">" + SessionCcode + "-" + SessionLcode + "</a></td></tr></table>");
                Response.Write("<table><tr Font-Bold='true'><td colspan='7' align='center'><a style=\"font-weight:bold;align='center'\">Punching Report on " + txtfromDate.Text + "</a></td></tr></table>");

                Response.Write(stw.ToString());
                Response.End();
                Response.Clear();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('No More Records..');", true);
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void BtnMachine_Data_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtfromDate.Text.ToString() == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Select the Date...');", true);
            }
            else
            {
                string SSQL = "";
                DataTable DT_Q = new DataTable();
                DataTable DT_IN = new DataTable();
                DataTable DT_OUT = new DataTable();
                string Date_Value_Str1 = "";
                Date_Value_Str = Convert.ToDateTime(txtfromDate.Text).AddDays(0).ToShortDateString();
                Date_Value_Str1 = Convert.ToDateTime(Date_Value_Str).AddDays(0).ToShortDateString();

                SSQL = "Select Distinct [EmpNo],[Name],[Department],Designation,Category,SubCateogry,[Punch_IN],[Punch_OUT] from (";

                SSQL = SSQL + " Select Distinct B.MachineID[EmpNo],B.FirstName[Name],B.DeptName[Department],B.Designation,B.wages as Category,";
                SSQL = SSQL + " B.SubSection_Name as SubCateogry, ''[Punch_IN],''[Punch_OUT] from essl_AttendanceLogs A";
                SSQL = SSQL + " inner join Employee_Mst B on A.EmployeeCode=B.EmpNo";
                SSQL = SSQL + " where B.CompCode='" + SessionCcode + "' And B.LocCode='" + SessionLcode + "' And A.DeviceShortName like '%IN%'";
                SSQL = SSQL + " And Logdatetime >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "00:00' ";
                SSQL = SSQL + " And Logdatetime <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "23:59' ";

                SSQL = SSQL + " Union All";

                SSQL = SSQL + " Select Distinct B.MachineID[EmpNo],B.FirstName[Name],B.DeptName[Department],B.Designation,B.wages as Category,";
                SSQL = SSQL + " B.SubSection_Name as SubCateogry, ''[Punch_IN],''[Punch_OUT] from essl_AttendanceLogs A";
                SSQL = SSQL + " inner join Employee_Mst B on A.EmployeeCode=B.EmpNo";
                SSQL = SSQL + " where B.CompCode='" + SessionCcode + "' And B.LocCode='" + SessionLcode + "' And A.DeviceShortName like '%OUT%'";
                SSQL = SSQL + " And Logdatetime >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "00:00' ";
                SSQL = SSQL + " And Logdatetime <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "23:59'";

                SSQL = SSQL + " ) as P ";

                if (ddlEmpNo.SelectedValue != "-Select-")
                {
                    SSQL = SSQL + " Where P.EmpNo='" + ddlEmpNo.SelectedValue + "'";
                }

                SSQL = SSQL + " Order by EmpNo Asc";

                DT_Q = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_Q.Rows.Count != 0)
                {
                    for (int i = 0; i < DT_Q.Rows.Count; i++)
                    {
                        //In Time Fill
                        string multi_in_Fill = "";
                        string multi_out_Fill = "";

                        SSQL = "Select Logdatetime,FORMAT(Logdatetime,'HH:mm') as Punch_Time from essl_AttendanceLogs ";
                        SSQL = SSQL + " Where EmployeeCode='" + DT_Q.Rows[i]["EmpNo"].ToString() + "' And DeviceShortName like '%IN%'";
                        SSQL = SSQL + " And Logdatetime >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "00:00' ";
                        SSQL = SSQL + " And Logdatetime <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "23:59'";
                        SSQL = SSQL + " Order by Logdatetime Asc";

                        DT_IN = objdata.RptEmployeeMultipleDetails(SSQL);

                        for (int IN_O = 0; IN_O < DT_IN.Rows.Count; IN_O++)
                        {
                            if (IN_O == 0)
                            {
                                multi_in_Fill = DT_IN.Rows[IN_O]["Punch_Time"].ToString();
                            }
                            else
                            {
                                multi_in_Fill = multi_in_Fill + ", " + DT_IN.Rows[IN_O]["Punch_Time"].ToString();
                            }
                        }

                        DT_Q.Rows[i]["Punch_IN"] = multi_in_Fill;


                        //Out Time Fill
                        SSQL = "Select Logdatetime,FORMAT(Logdatetime,'HH:mm') as Punch_Time from essl_AttendanceLogs ";
                        SSQL = SSQL + " Where EmployeeCode='" + DT_Q.Rows[i]["EmpNo"].ToString() + "' And DeviceShortName like '%Out%'";
                        SSQL = SSQL + " And Logdatetime >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "00:00' ";
                        SSQL = SSQL + " And Logdatetime <='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "23:59' ";
                        SSQL = SSQL + " Order by Logdatetime Asc";

                        DT_OUT = objdata.RptEmployeeMultipleDetails(SSQL);

                        //if (DT_OUT.Rows.Count != 0)
                        //{
                        //    SSQL = "Select Logdatetime,FORMAT(Logdatetime,'HH:mm') as Punch_Time from essl_AttendanceLogs ";
                        //    SSQL = SSQL + " Where EmployeeCode='" + DT_Q.Rows[i]["EmpNo"].ToString() + "' And DeviceShortName like '%Out%'";
                        //    SSQL = SSQL + " And Logdatetime >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "07:00' ";
                        //    SSQL = SSQL + " And Logdatetime <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "01:00' ";
                        //    SSQL = SSQL + " Order by Logdatetime Asc";

                        //    DT_OUT = objdata.RptEmployeeMultipleDetails(SSQL);
                        //}
                        //else
                        //{

                        //    SSQL = "Select Logdatetime,FORMAT(Logdatetime,'HH:mm') as Punch_Time from essl_AttendanceLogs ";
                        //    SSQL = SSQL + " Where EmployeeCode='" + DT_Q.Rows[i]["EmpNo"].ToString() + "' And DeviceShortName like '%Out%'";
                        //    SSQL = SSQL + " And Logdatetime >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' ";
                        //    SSQL = SSQL + " And Logdatetime <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "10:00' ";
                        //    SSQL = SSQL + " Order by Logdatetime Asc";

                        //    DT_OUT = objdata.RptEmployeeMultipleDetails(SSQL);

                        //}
                        for (int IN_O = 0; IN_O < DT_OUT.Rows.Count; IN_O++)
                        {
                            if (IN_O == 0)
                            {
                                multi_out_Fill = DT_OUT.Rows[IN_O]["Punch_Time"].ToString();
                            }
                            else
                            {
                                multi_out_Fill = multi_out_Fill + ", " + DT_OUT.Rows[IN_O]["Punch_Time"].ToString();
                            }
                        }

                        DT_Q.Rows[i]["Punch_OUT"] = multi_out_Fill;
                    }

                    grid.DataSource = DT_Q;
                    grid.DataBind();
                    string attachment = "attachment;filename=MACHINE_PUNCHING_REPORT_" + DateTime.Now.ToString("mmss") + ".xls";
                    Response.ClearContent();
                    Response.AddHeader("content-disposition", attachment);
                    Response.ContentType = "application/ms-excel";
                    grid.HeaderStyle.Font.Bold = true;
                    System.IO.StringWriter stw = new System.IO.StringWriter();
                    HtmlTextWriter htextw = new HtmlTextWriter(stw);
                    grid.RenderControl(htextw);

                    Response.Write("<table><tr Font-Bold='true'><td colspan='8' align='center'><a style=\"font-weight:bold;align='center'\">PREMIER LIMITED - " + SessionLcode + "</a></td></tr></table>");
                    Response.Write("<table><tr Font-Bold='true'><td colspan='8' align='center'><a style=\"font-weight:bold;align='center'\">Machine Punching Report on " + txtfromDate.Text + "</a></td></tr></table>");

                    Response.Write(stw.ToString());
                    Response.End();
                    Response.Clear();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('No More Records..');", true);
                }
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void BtnExtraHour_Data_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtfromDate.Text.ToString() == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Select the Date...');", true);
            }
            else
            {
                string SSQL = "";
                DataTable DT_Q = new DataTable();
                DataTable DT_IN = new DataTable();
                DataTable DT_OUT = new DataTable();
                string Date_Value_Str1 = "";
                Date_Value_Str = Convert.ToDateTime(txtfromDate.Text).AddDays(0).ToShortDateString();
                Date_Value_Str1 = Convert.ToDateTime(Date_Value_Str).AddDays(0).ToShortDateString();

                SSQL = "Select Distinct [EmpNo],[Name],[Department],Designation,Category,SubCateogry,[Extra_Hour_Punch] from (";

                SSQL = SSQL + " Select Distinct B.MachineID[EmpNo],B.FirstName[Name],B.DeptName[Department],B.Designation,B.wages as Category,";
                SSQL = SSQL + " B.SubSection_Name as SubCateogry, ''[Extra_Hour_Punch] from essl_AttendanceLogs A";
                SSQL = SSQL + " inner join Employee_Mst B on A.EmployeeCode=B.EmpNo";
                SSQL = SSQL + " where B.CompCode='" + SessionCcode + "' And B.LocCode='" + SessionLcode + "' And A.DeviceShortName like '%IN%'";
                SSQL = SSQL + " And Logdatetime >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "00:00' ";
                SSQL = SSQL + " And Logdatetime <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "23:59' ";

                SSQL = SSQL + " Union All";

                SSQL = SSQL + " Select Distinct B.MachineID[EmpNo],B.FirstName[Name],B.DeptName[Department],B.Designation,B.wages as Category,";
                SSQL = SSQL + " B.SubSection_Name as SubCateogry, ''[Extra_Hour_Punch] from essl_AttendanceLogs A";
                SSQL = SSQL + " inner join Employee_Mst B on A.EmployeeCode=B.EmpNo";
                SSQL = SSQL + " where B.CompCode='" + SessionCcode + "' And B.LocCode='" + SessionLcode + "' And A.DeviceShortName like '%OUT%'";
                SSQL = SSQL + " And Logdatetime >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "00:00' ";
                SSQL = SSQL + " And Logdatetime <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "23:59'";

                SSQL = SSQL + " ) as P ";

                if (ddlEmpNo.SelectedValue != "-Select-")
                {
                    SSQL = SSQL + " Where P.EmpNo='" + ddlEmpNo.SelectedValue + "'";
                }

                SSQL = SSQL + " Order by EmpNo Asc";

                DT_Q = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_Q.Rows.Count != 0)
                {
                    for (int i = 0; i < DT_Q.Rows.Count; i++)
                    {
                        //In Time Fill
                        string PunchingData = "";


                        SSQL = "Select Logdatetime,FORMAT(Logdatetime,'HH:mm:ss') as Punch_Time from essl_AttendanceLogs ";
                        SSQL = SSQL + " Where EmployeeCode='" + DT_Q.Rows[i]["EmpNo"].ToString() + "' And DeviceShortName like '%EXTRA%'";
                        SSQL = SSQL + " And Logdatetime >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "00:00' ";
                        SSQL = SSQL + " And Logdatetime <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "23:59'";
                        SSQL = SSQL + " Order by Logdatetime Asc";

                        DT_IN = objdata.RptEmployeeMultipleDetails(SSQL);

                        for (int IN_O = 0; IN_O < DT_IN.Rows.Count; IN_O++)
                        {
                            if (IN_O == 0)
                            {
                                PunchingData = DT_IN.Rows[IN_O]["Punch_Time"].ToString();
                            }
                            else
                            {
                                PunchingData = PunchingData + ", " + DT_IN.Rows[IN_O]["Punch_Time"].ToString();
                            }
                        }

                        DT_Q.Rows[i]["Extra_Hour_Punch"] = PunchingData;



                    }

                    grid.DataSource = DT_Q;
                    grid.DataBind();
                    string attachment = "attachment;filename=MACHINE_EXTRAHOUR_PUNCHING_REPORT_" + DateTime.Now.ToString("mmss") + ".xls";
                    Response.ClearContent();
                    Response.AddHeader("content-disposition", attachment);
                    Response.ContentType = "application/ms-excel";
                    grid.HeaderStyle.Font.Bold = true;
                    System.IO.StringWriter stw = new System.IO.StringWriter();
                    HtmlTextWriter htextw = new HtmlTextWriter(stw);
                    grid.RenderControl(htextw);

                    Response.Write("<table><tr Font-Bold='true'><td colspan='7' align='center'><a style=\"font-weight:bold;align='center'\">PREMIER LIMITED - " + SessionLcode + "</a></td></tr></table>");
                    Response.Write("<table><tr Font-Bold='true'><td colspan='7' align='center'><a style=\"font-weight:bold;align='center'\">Machine Punching Report on " + txtfromDate.Text + "</a></td></tr></table>");

                    Response.Write(stw.ToString());
                    Response.End();
                    Response.Clear();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('No More Records..');", true);
                }
            }
        }
        catch (Exception ex)
        {

        }
    }

}







