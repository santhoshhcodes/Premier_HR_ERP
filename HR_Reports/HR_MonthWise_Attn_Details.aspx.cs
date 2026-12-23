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
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using CrystalDecisions.Web;
using Altius.BusinessAccessLayer.BALDataAccess;
using System.Globalization;

public partial class HR_MonthWise_Attn_Details : System.Web.UI.Page
{
    String constr = ConfigurationManager.AppSettings["ConnectionString"];
    ReportDocument rd = new ReportDocument();
    BALDataAccess objdata = new BALDataAccess();
    SqlConnection con;
    string str_month;
    string str_yr;
    string str_cate;
    string str_dept;
    string SessionCcode;
    string SessionLcode;
    string SessionAdmin; string SessionUserType;
    static string CmpName;
    static string Cmpaddress;
    string SSQL;
    string fromdate;
    string ToDate;
    string salaryType;
    string Emp_ESI_Code;

    string EmployeeType; string EmployeeTypeCd;
    string PayslipType;

    string PFTypeGet;

    string Left_Employee = "0";
    string Left_Date = "";
    string Get_Report_Type = "0";
    string Salary_CashOrBank;
    string Get_Division_Name = "";

    string Other_state = "";
    string Non_Other_state = "";
    string Basic_Report_Date = "";
    string Basic_Report_Type = "OLD";
    string ExemptedStaff = "";

    string Basic_Report_To_Date = "";
    string Payslip_Folder = "Payslip_IF_Feb_2019_above";

    protected void Page_Load(object sender, EventArgs e)
    {
        string date_1 = "";
        date_1 = ("01".ToString() + "-" + "12".ToString() + "-" + "2018".ToString()).ToString();

        SqlConnection con = new SqlConnection(constr);
        SessionAdmin = Session["Isadmin"].ToString();

        if (Session["UserId"] == null)
        {
            Response.Redirect("../Default.aspx");
            Response.Write("Your session expired");
        }

        string ss = Session["UserId"].ToString();

        SessionCcode = Session["Ccode"].ToString();
        SessionLcode = Session["Lcode"].ToString();
        SessionUserType = Session["Isadmin"].ToString();

        string DivisionName = Request.QueryString["Division"].ToString();
        string Category = Request.QueryString["Category"].ToString();
        string Year = Request.QueryString["Year"].ToString();
        string Empcode = Request.QueryString["Empcode"].ToString();

        string Get_AttnDaysRptType = "";
        string sum_of_Days_Field = "";

        //Get_AttnDaysRptType = Request.QueryString["AttnDaysType"].ToString();

        sum_of_Days_Field = "AD.Days";

        SSQL = "SELECT	ED.EmpNo,ED.FirstName as EmpName,ED.ExistingCode as ExisistingCode,MD.DeptName as DepartmentNm,ED.Designation,convert(varchar,ED.DOJ,103) as DOJ,ED.BaseSalary as Base,AD_Year.AttnYear,";
        SSQL = SSQL + " (SELECT Sum(" + sum_of_Days_Field + ") FROM [CORAL_ERP_HR]..AttenanceDetails AD WHERE AD.EmpNo=ED.EmpNo And month(AD.FromDate)='1' and AD.Months='January' And Year(AD.FromDate)=AD_Year.AttnYear And AD.Ccode='" + SessionCcode + "' And AD.Lcode='" + SessionLcode + "') AS Jan,";
        SSQL = SSQL + " (SELECT Sum(" + sum_of_Days_Field + ") FROM [CORAL_ERP_HR]..AttenanceDetails AD WHERE AD.EmpNo=ED.EmpNo And month(AD.FromDate)='2' and AD.Months='February' And Year(AD.FromDate)=AD_Year.AttnYear And AD.Ccode='" + SessionCcode + "' And AD.Lcode='" + SessionLcode + "') AS Feb,";
        SSQL = SSQL + " (SELECT Sum(" + sum_of_Days_Field + ") FROM [CORAL_ERP_HR]..AttenanceDetails AD WHERE AD.EmpNo=ED.EmpNo And month(AD.FromDate)='3' and AD.Months='March' And Year(AD.FromDate)=AD_Year.AttnYear And AD.Ccode='" + SessionCcode + "' And AD.Lcode='" + SessionLcode + "') AS Mar,";
        SSQL = SSQL + " (SELECT Sum(" + sum_of_Days_Field + ") FROM [CORAL_ERP_HR]..AttenanceDetails AD WHERE AD.EmpNo=ED.EmpNo And month(AD.FromDate)='4' and AD.Months='April' And Year(AD.FromDate)=AD_Year.AttnYear And AD.Ccode='" + SessionCcode + "' And AD.Lcode='" + SessionLcode + "') AS Apr,";
        SSQL = SSQL + " (SELECT Sum(" + sum_of_Days_Field + ") FROM [CORAL_ERP_HR]..AttenanceDetails AD WHERE AD.EmpNo=ED.EmpNo And month(AD.FromDate)='5' and AD.Months='May' And Year(AD.FromDate)=AD_Year.AttnYear And AD.Ccode='" + SessionCcode + "' And AD.Lcode='" + SessionLcode + "') AS May,";
        SSQL = SSQL + " (SELECT Sum(" + sum_of_Days_Field + ") FROM [CORAL_ERP_HR]..AttenanceDetails AD WHERE AD.EmpNo=ED.EmpNo And month(AD.FromDate)='6' and AD.Months='June' And Year(AD.FromDate)=AD_Year.AttnYear And AD.Ccode='" + SessionCcode + "' And AD.Lcode='" + SessionLcode + "') AS Jun,";
        SSQL = SSQL + " (SELECT Sum(" + sum_of_Days_Field + ") FROM [CORAL_ERP_HR]..AttenanceDetails AD WHERE AD.EmpNo=ED.EmpNo And month(AD.FromDate)='7' and AD.Months='July' And Year(AD.FromDate)=AD_Year.AttnYear And AD.Ccode='" + SessionCcode + "' And AD.Lcode='" + SessionLcode + "') AS Jul,";
        SSQL = SSQL + " (SELECT Sum(" + sum_of_Days_Field + ") FROM [CORAL_ERP_HR]..AttenanceDetails AD WHERE AD.EmpNo=ED.EmpNo And month(AD.FromDate)='8' and AD.Months='August' And Year(AD.FromDate)=AD_Year.AttnYear And AD.Ccode='" + SessionCcode + "' And AD.Lcode='" + SessionLcode + "') AS Aug,";
        SSQL = SSQL + " (SELECT Sum(" + sum_of_Days_Field + ") FROM [CORAL_ERP_HR]..AttenanceDetails AD WHERE AD.EmpNo=ED.EmpNo And month(AD.FromDate)='9' and AD.Months='September' And Year(AD.FromDate)=AD_Year.AttnYear And AD.Ccode='" + SessionCcode + "' And AD.Lcode='" + SessionLcode + "') AS Sep,";
        SSQL = SSQL + " (SELECT Sum(" + sum_of_Days_Field + ") FROM [CORAL_ERP_HR]..AttenanceDetails AD WHERE AD.EmpNo=ED.EmpNo And month(AD.FromDate)='10' and AD.Months='October' And Year(AD.FromDate)=AD_Year.AttnYear And AD.Ccode='" + SessionCcode + "' And AD.Lcode='" + SessionLcode + "') AS Oct,";
        SSQL = SSQL + " (SELECT Sum(" + sum_of_Days_Field + ") FROM [CORAL_ERP_HR]..AttenanceDetails AD WHERE AD.EmpNo=ED.EmpNo And month(AD.FromDate)='11' and AD.Months='November' And Year(AD.FromDate)=AD_Year.AttnYear And AD.Ccode='" + SessionCcode + "' And AD.Lcode='" + SessionLcode + "') AS Nov,";
        SSQL = SSQL + " (SELECT Sum(" + sum_of_Days_Field + ") FROM [CORAL_ERP_HR]..AttenanceDetails AD WHERE AD.EmpNo=ED.EmpNo And month(AD.FromDate)='12' and AD.Months='December' And Year(AD.FromDate)=AD_Year.AttnYear And AD.Ccode='" + SessionCcode + "' And AD.Lcode='" + SessionLcode + "') AS Dec";

        SSQL = SSQL + " FROM	Employee_Mst as ED";
        SSQL = SSQL + " outer apply (SELECT	Distinct Year(Attn.FromDate) as AttnYear from [CORAL_ERP_HR]..AttenanceDetails as Attn where Attn.EmpNo=ED.EmpNo And Attn.Ccode='" + SessionCcode + "' And Attn.Lcode='" + SessionLcode + "') as AD_Year";
        SSQL = SSQL + " inner join Department_Mst as MD on MD.DeptCode = ED.DeptCode";
        SSQL = SSQL + " inner join [CORAL_ERP_HR]..AttenanceDetails as AD on AD.EmpNo=ED.EmpNo";
        SSQL = SSQL + " WHERE (ED.CompCode='" + SessionCcode + "' And ED.LocCode='" + SessionLcode + "' And ED.Wages='" + EmployeeType + "')";

        //Add Division Condition
        if (Get_Division_Name != "" && Get_Division_Name != "-Select-")
        {
            SSQL = SSQL + " and ED.Division='" + Get_Division_Name + "'";
        }

        SSQL = SSQL + " Group by ED.EmpNo,ED.FirstName,ED.ExistingCode,MD.DeptName,ED.Designation,";
        SSQL = SSQL + " ED.DOJ,ED.BaseSalary,AD_Year.AttnYear";
        SSQL = SSQL + " Order by ED.ExistingCode,AD_Year.AttnYear Asc";

        SqlCommand cmd = new SqlCommand(SSQL, con);
        cmd.CommandTimeout = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["SqlCommandTimeOut"]);

        SqlDataAdapter sda = new SqlDataAdapter(cmd);
        DataSet ds1 = new DataSet();
        con.Open();
        sda.Fill(ds1);
        DataTable dt_1 = new DataTable();
        sda.Fill(dt_1);
        con.Close();

        if (ds1.Tables[0].Rows.Count != 0)
        {

            rd.Load(Server.MapPath("../HR_Payslip/Attn_Report.rpt"));
            rd.SetDataSource(ds1.Tables[0]);

            rd.DataDefinition.FormulaFields["CompanyName"].Text = "'" + CmpName + "'";
            rd.DataDefinition.FormulaFields["Unit"].Text = "'" + SessionLcode + "'";
            rd.DataDefinition.FormulaFields["CompanyAddress1"].Text = "'" + Cmpaddress + "'";

            rd.DataDefinition.FormulaFields["ReportHead"].Text = "'" + "STAFF - ATTENDANCE DETAILS FROM HIS JOINING DATE" + "'";
            if (EmployeeTypeCd == "5")
            {
                rd.DataDefinition.FormulaFields["ReportHead"].Text = "'" + "WEEKLY CIVIL - ATTENDANCE DETAILS FROM HIS JOINING DATE" + "'";
            }
            if (EmployeeTypeCd == "4")
            {
                rd.DataDefinition.FormulaFields["ReportHead"].Text = "'" + "WORKERS CASUAL - ATTENDANCE DETAILS FROM HIS JOINING DATE" + "'";
            }
            if (EmployeeTypeCd == "3" || EmployeeTypeCd == "2")
            {
                rd.DataDefinition.FormulaFields["ReportHead"].Text = "'" + "WORKERS - ATTENDANCE DETAILS FROM HIS JOINING DATE" + "'";
            }
            rd.DataDefinition.FormulaFields["Division_Name_Str"].Text = "'" + "Division : " + Get_Division_Name + "'";

            rd.ExportToHttpResponse(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, Response, false, "");

            CrystalReportViewer1.ReportSource = rd;
            CrystalReportViewer1.RefreshReport();
            CrystalReportViewer1.DataBind();
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('No Data Found');", true);
        }
    }

    protected void Page_Unload(object sender, EventArgs e)
    {

    }
}
