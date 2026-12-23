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


public partial class HR_Reports_HR_RptEmployee_Confirm_Order : System.Web.UI.Page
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

    string Tokeno = "";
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

                Page.Title = "Spay Module | Confirm Order";
            }
            SessionCcode = Session["Ccode"].ToString();
            SessionLcode = Session["Lcode"].ToString();
            SessionAdmin = Session["Isadmin"].ToString();
            SessionUserType = Session["Isadmin"].ToString();
            if (Request.QueryString["Status"].ToString() != "")
            {
                Status = Request.QueryString["Status"].ToString();
            }

            Tokeno = Request.QueryString["TokenNo"].ToString();

            if (Request.QueryString["Division"].ToString() != "")
            {
                Division = Request.QueryString["Division"].ToString();
            }
            Get_Report();
        }
    }

    private void Get_Report()
    {
        string TableName = "";
       
        SSQL = "";
        //SSQL = "Select RfID,Date,MachineID,ExistingCode as TokenNo,Name,DeptName,Designation,Probation_Period_From_Str,Probation_Period_To_Str,ConfirmFrom_Str,Confirmed_By,Confirm_By_Designation";
        //SSQL = SSQL + " from Employee_Confirm_Details where ExistingCode='" + Tokeno + "'";

        SSQL = "Select EC.RfID,EC.Date,ED.MachineID,ED.ExistingCode as TokenNo,ED.FirstName as Name,ED.DeptName,ED.Designation,Convert(varchar(20),ED.DOJ,103) as Probation_Period_From_Str,";
        SSQL = SSQL + " '' as Probation_Period_To_Str,'' as ConfirmFrom_Str,'' as Confirmed_By,'' as Confirm_By_Designation from Employee_Confirm_Details EC";
        SSQL = SSQL + " inner join Employee_Mst ED on ED.CompCode=EC.Ccode And ED.LocCode=EC.Lcode And ED.ExistingCode=EC.ExistingCode";
        SSQL = SSQL + " where EC.Ccode='" + SessionCcode + "' And EC.Lcode='" + SessionLcode + "' And EC.ExistingCode='" + Tokeno + "'";
        SSQL = SSQL + " And ED.CompCode='" + SessionCcode + "' And ED.LocCode='" + SessionLcode + "' And ED.ExistingCode='" + Tokeno + "'";

        AutoDTable = objdata.RptEmployeeMultipleDetails(SSQL);

        SSQL = "Select * from Company_Mst where CompCode='" + SessionCcode + "' ";
        dt = objdata.RptEmployeeMultipleDetails(SSQL);
        string name = dt.Rows[0]["CompName"].ToString();
        if (AutoDTable.Rows.Count != 0)
        {
            
            ds.Tables.Add(AutoDTable);

            report.Load(Server.MapPath("../crystal_HR/Employee_Confirm_Order.rpt"));

            report.Database.Tables[0].SetDataSource(ds.Tables[0]);
            report.ExportToHttpResponse(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, Response, false, "");
            CrystalReportViewer1.ReportSource = report;
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('No Records Found');", true);
        }
    }
}