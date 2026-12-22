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
using System.Collections.Generic;
using System.IO;

public partial class HR_Reports_HR_View_Report_New : System.Web.UI.Page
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
    string SesRoleCode = "";
    string SessionAdmin; string SessionUserType;
    static string CmpName;
    static string Cmpaddress;
    static string Cmpaddress1;
    static string Cmpaddress2;
    string query;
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
    string Payslip_Folder = "HR_Payslip";


    // ---- Wages Abstract mapping: { report field (TTX name), SalaryDetails column }  ----
    // Use "0" for a field that has no database column yet. Change only the 2nd value to remap.
    static readonly string[][] StaffWagesMap = new string[][] {
        new[]{"Basic","BasicAndDANew"}, new[]{"HRA","BasicHRA"}, new[]{"BAM","0"}, new[]{"CA","0"},
        new[]{"SPA","Basic_Spl_Allowance"}, new[]{"Super_Annuation","0"}, new[]{"Earnings","GrossEarnings"},
        new[]{"PF","ProvidentFund"}, new[]{"VPF","0"}, new[]{"ESI","ESI"}, new[]{"HRD","0"}, new[]{"LIC","0"},
        new[]{"Loan","L_One"}, new[]{"Staff_Club","0"}, new[]{"EB","0"}, new[]{"Tea_Deduction","0"},
        new[]{"Mess_Deduction","0"}, new[]{"Cloth_Sale","0"}, new[]{"Donation","0"}, new[]{"Temp_Donation","0"},
        new[]{"Ayah","0"}, new[]{"Edu_Ben_Fund","0"}, new[]{"Salary_Advance","Advance"}, new[]{"Star_Health","0"},
        new[]{"Food_Expense","0"}, new[]{"Vehicle_Recovery","0"}, new[]{"Uniform_Deduction","0"},
        new[]{"Medical_Treatment","Medical"}, new[]{"Medi_Claim","0"}, new[]{"LWF","0"}, new[]{"Amenities","0"},
        new[]{"DRF","0"}, new[]{"Guest_House","0"}, new[]{"Total_Deduction","TotalDeductions"},
        new[]{"Net_Pay","RoundOffNetPay"}, new[]{"Emp_PF","ProvidentFund"}, new[]{"PF_1","EmployeerPFone"},
        new[]{"ESI_1","EmployeerESI"}, new[]{"PF_2","EmployeerPFTwo"}, new[]{"ESI_2","0"}
    };

    static readonly string[][] WorkWagesMap = new string[][] {
        new[]{"Paid_Days","WorkedDays"}, new[]{"BA","BasicAndDANew"}, new[]{"CA","0"}, new[]{"HA","BasicHRA"},
        new[]{"BAM","0"}, new[]{"SNA","0"}, new[]{"Weaving_Allowance","0"}, new[]{"Vamatex_Allowance","0"},
        new[]{"Arrear_amount","0"}, new[]{"Weaver_Att_Inc","0"}, new[]{"TSK_Allowance","0"}, new[]{"Refund","0"},
        new[]{"Total_Allowance","GrossEarnings"}, new[]{"PF","ProvidentFund"}, new[]{"ESI","ESI"}, new[]{"PT","0"},
        new[]{"ADV","Advance"}, new[]{"MES","0"}, new[]{"Amenties","0"}, new[]{"Mask","0"},
        new[]{"Other_Deduction","0"}, new[]{"UFM","0"}, new[]{"LWF_EE","0"}, new[]{"Transport_Advance","0"},
        new[]{"MTA","0"}, new[]{"WW_Aadhar","0"}, new[]{"CL_Food_Deduction_2","0"}, new[]{"Educational_Loan","0"},
        new[]{"Emergency_Loan","0"}, new[]{"Total_Deductions","TotalDeductions"}, new[]{"Net_Paid","RoundOffNetPay"},
        new[]{"OT_Hours","OTHoursNew"}, new[]{"OTW","OTHoursAmtNew"}, new[]{"Holiday_Payment","DayIncentive"}
    };

    static readonly string[][] PayslipMap = new string[][] {
        new[]{"Basic","BasicAndDANew"}, new[]{"HRA","BasicHRA"}, new[]{"CA","Conveyance"}, new[]{"BAM","0"},
        new[]{"SpecialAllowance","Basic_Spl_Allowance"}, new[]{"TotalEarnings","GrossEarnings"},
        new[]{"PFDeduction","ProvidentFund"}, new[]{"VPF","0"}, new[]{"ESI","ESI"},
        new[]{"OtherDeductions","DedOthers1"}, new[]{"PTax","M_Ded1"}, new[]{"HRD","0"},
        new[]{"StaffClub","0"}, new[]{"LIC","0"}, new[]{"StarHealth","0"}, new[]{"EduBenFund","0"},
        new[]{"TempDonation","0"}, new[]{"Ayah","0"}, new[]{"TotalDeductions","TotalDeductions"},
        new[]{"NetPay","RoundOffNetPay"}, new[]{"DaysPresent","WorkedDays"}, new[]{"WOffNFH","NFh"},
        new[]{"LOP","LOPDays"}, new[]{"CL","CL"}, new[]{"EL","0"}, new[]{"SL","0"},
        new[]{"BalCL","0"}, new[]{"BalEL","0"}, new[]{"BalSL","0"}
    };

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            Response.Redirect("../Default.aspx");
            Response.Write("Your session expired");
        }

        string date_1 = "";
        date_1 = ("01".ToString() + "-" + "12".ToString() + "-" + "2018".ToString()).ToString();
        SqlConnection con = new SqlConnection(constr);

        SessionAdmin = Session["Isadmin"].ToString();
        string ss = Session["UserId"].ToString();
        SessionCcode = Session["Ccode"].ToString();
        SessionLcode = Session["Lcode"].ToString();
        SessionUserType = Session["Isadmin"].ToString();
        SesRoleCode = Session["RoleCode"].ToString();

        str_cate = Request.QueryString["Cate"].ToString();
        if (str_cate.Trim().ToUpper() == "LABOUR") { str_cate = "WORKER"; }
        str_dept = Request.QueryString["Depat"].ToString();
        str_month = Request.QueryString["Months"].ToString();
        str_yr = Request.QueryString["yr"].ToString();
        fromdate = Request.QueryString["fromdate"].ToString();
        ToDate = Request.QueryString["ToDate"].ToString();
        salaryType = Request.QueryString["Salary"].ToString();
        EmployeeTypeCd = Request.QueryString["EmpTypeCd"].ToString();
        EmployeeType = Request.QueryString["EmpType"].ToString();


        if (EmployeeTypeCd == "1") { EmployeeType = "STAFF"; }
        if (EmployeeTypeCd == "2") { EmployeeType = "SUB STAFF"; }
        if (EmployeeTypeCd == "3") { EmployeeType = "CANTEEN"; }
        if (EmployeeTypeCd == "4") { EmployeeType = "DAYSCHOLAR"; }
        if (EmployeeTypeCd == "5") { EmployeeType = "DOFFING"; }
        if (EmployeeTypeCd == "6") { EmployeeType = "FAMILY QTRS"; }
        if (EmployeeTypeCd == "7") { EmployeeType = "HOSTEL - GENTS"; }
        if (EmployeeTypeCd == "8") { EmployeeType = "HOSTEL - LADIES"; }
        if (EmployeeTypeCd == "9") { EmployeeType = "MIXING"; }
        if (EmployeeTypeCd == "10") { EmployeeType = "SECURITY"; }
        if (EmployeeTypeCd == "11") { EmployeeType = "SWEEPER"; }

        Emp_ESI_Code = Request.QueryString["ESICode"].ToString();
        PFTypeGet = Request.QueryString["PFTypePost"].ToString();
        Left_Employee = Request.QueryString["Left_Emp"].ToString();
        Left_Date = Request.QueryString["Leftdate"].ToString();
        Salary_CashOrBank = Request.QueryString["CashBank"].ToString();
        salaryType = Request.QueryString["Salary"].ToString();
        Get_Report_Type = Request.QueryString["Report_Type"].ToString();
        ExemptedStaff = Request.QueryString["ExemptedStaff"].ToString();
        Other_state = Request.QueryString["OtherState"].ToString();
        Non_Other_state = Request.QueryString["NonOtherState"].ToString();
        Get_Division_Name = Request.QueryString["Division"].ToString();

        if (Emp_ESI_Code == "--Select--") { Emp_ESI_Code = ""; }

        int YR = 0;
        if (str_month == "January")
        {
            YR = Convert.ToInt32(str_yr);
            YR = YR + 1;
        }
        else if (str_month == "February")
        {
            YR = Convert.ToInt32(str_yr);
            YR = YR + 1;
        }
        else if (str_month == "March")
        {
            YR = Convert.ToInt32(str_yr);
            YR = YR + 1;
        }
        else
        {
            YR = Convert.ToInt32(str_yr);
        }
        DataTable DT_Q_OUT = new DataTable();
        DataTable dt = new DataTable();
        //query = "Select Cname,Location,Address1,Address2,Location,Pincode from AdminRights where Ccode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";

        query = "select LocName,LocAddress,Ccode,Lcode,PIN from LocationMst where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
        dt = objdata.RptEmployeeMultipleDetails(query);
        if (dt.Rows.Count > 0)
        {
            CmpName = dt.Rows[0]["Ccode"].ToString();
            Cmpaddress = dt.Rows[0]["LocName"].ToString();
            Cmpaddress1 = dt.Rows[0]["LocAddress"].ToString();
            Cmpaddress2 = (dt.Rows[0]["Lcode"].ToString() + "-" + dt.Rows[0]["PIN"].ToString());
        }
        if (Get_Report_Type == "Payslip_OLD")
        {
            string Bank_Name_Str = "";
            string Token_No_Search = "";
            PayslipType = Request.QueryString["PayslipType"].ToString();
            Bank_Name_Str = Request.QueryString["Bank_Name"].ToString();
            Token_No_Search = Request.QueryString["Token_No"].ToString();


            //SalDet.Stores,SalDet.Medical,SalDet.L_One,SalDet.L_Two,

            query = "Select EmpDet.SubSection_Name,EmpDet.UAN,AttnDet.Fixed_Work_Days, EmpDet.BankName,EmpDet.BranchCode,EmpDet.AccountNo,EmpDet.IFSC_Code,";
            query = query + " EmpDet.ExistingCode as ExisistingCode,EmpDet.FirstName,EmpDet.LastName as FatherName,";
            query = query + " EmpDet.DeptName,EmpDet.Designation,convert(varchar,EmpDet.DOJ,105) as Dateofjoining,";
            query = query + " SalDet.FixBaseSal [FixBaseSal],SalDet.FixDA[FixDA],SalDet.FixHRA[FixHRA],";
            query = query + " SalDet.FixWA[FIXWA],SalDet.FixAllow[FixAllow],SalDet.FixOtherAllow[FixOtherAllow],";
            query = query + " EmpDet.PFNo as PFnumber,EmpDet.ESINo as ESICnumber,AttnDet.TotalDays as Total_Month_Days,";
            query = query + " SalDet.WorkedDays,SalDet.NFh,AttnDet.ThreeSided as OTDays,SalDet.CL,Cast(SalDet.WH_Work_Days as decimal(18,2))[WH_Work_Days],";
            query = query + " SalDet.LOPDays,SalDet.Losspay,SalDet.Basic_SM,SalDet.BasicAndDANew,SalDet.BasicHRA,SalDet.Conveyance,";
            query = query + " SalDet.Basic_Uniform as PF_Fixed_Sal,Cast(SalDet.Basic_Spl_Allowance as Decimal(18,2)) Basic_Spl_Allowance,";
            query = query + " Cast(SalDet.BasicRAI as decimal(8,2)) BasicRAI,Cast(SalDet.WashingAllow as Decimal(18,2))[WH],SalDet.allowances1,SalDet.allowances2,";
            query = query + " SalDet.allowances3,SalDet.allowances4,SalDet.allowances5,SalDet.Deduction1,SalDet.Deduction2,";
            query = query + " SalDet.Deduction3,SalDet.Deduction4,SalDet.Deduction5,SalDet.Misc,SalDet.Advance,";
            //query = query + " (Cast(SalDet.ProvidentFund as Decimal(18,2))+Cast(EmpDet.VPF as Decimal(18,2)))ProvidentFund,SalDet.ESI,";
            query = query + " SalDet.ProvidentFund,SalDet.ESI,";
            query = query + " SalDet.GrossEarnings,SalDet.TotalDeductions,SalDet.FullNightAmt,SalDet.DayIncentive,SalDet.ThreesidedAmt,";
            query = query + " AttnDet.Permission_Hrs,SalDet.OTHoursAmtNew,cast(SalDet.DedOthers1 as decimal(18,2)) as M_Ded2,";
            if (SessionUserType == "SuperSystemAdmin")
            {
                query = query + " cast((cast(SalDet.OTHoursNew as decimal(18,2))/2) as  decimal(18,2)) as OTHoursNew,";
            }
            else
            {
                query = query + " SalDet.OTHoursNew,";
            }
            query = query + " cast(SalDet.DedOthers2 as decimal(18,2)) as DedOthers2,SalDet.Month,SalDet.Year,SalDet.SalaryDate,";
            query = query + " AttnDet.NFH_Work_Days,AttnDet.NFH_Work_Days_Statutory,AttnDet.AEH,AttnDet.LBH,SalDet.SalaryThrough,";
            query = query + " SalDet.RoundOffNetPay,EmpDet.Account_Holder_Name,AttnDet.LWW_Days,SalDet.EmployeerPFone[EmpPFone],SalDet.EmployeerPFTwo[EmpPFTwo], ";
            query = query + " TDSAmt[TDS],SalDet.M_Ded1,cast(SalDet.M_Ded2 as decimal(18,2)) as DedOthers1 From Employee_Mst EmpDet Inner Join SalaryDetails SalDet on EmpDet.EmpNo=SalDet.EmpNo";
            query = query + " Inner Join AttenanceDetails as AttnDet on EmpDet.EmpNo=AttnDet.EmpNo and SalDet.Month=AttnDet.Months And AttnDet.EmpNo=SalDet.EmpNo";
            query = query + " Where SalDet.Month='" + str_month + "' AND SalDet.FinancialYear='" + str_yr + "' and ";
            query = query + " EmpDet.CatName='" + str_cate + "' And AttnDet.Months='" + str_month + "' AND ";
            query = query + " AttnDet.FinancialYear='" + str_yr + "' and SalDet.Lcode='" + SessionLcode + "' And ";
            query = query + " AttnDet.Lcode='" + SessionLcode + "' And EmpDet.CompCode='" + SessionCcode + "' ";
            query = query + " and EmpDet.LocCode='" + SessionLcode + "' and EmpDet.Wages='" + EmployeeType + "'";

            if (EmployeeType == "MIXING")
            {
                query = query + " And Convert(Datetime,SalDet.FromDate,103)=Convert(Datetime,'" + fromdate + "',103)";
                query = query + " And Convert(Datetime,SalDet.ToDate,103)=Convert(Datetime,'" + ToDate + "',103)";

                query = query + " And Convert(Datetime,AttnDet.FromDate,103)=Convert(Datetime,'" + fromdate + "',103)";
                query = query + " And Convert(Datetime,AttnDet.ToDate,103)=Convert(Datetime,'" + ToDate + "',103)";
            }
            //Activate Employee Check
            if (Left_Employee == "1") { query = query + " and EmpDet.IsActive='No' and Month(convert(datetime,EmpDet.DOR,105))=Month(convert(datetime,'" + Left_Date + "', 105)) And Year(convert(datetime,EmpDet.DOR,105))=Year(convert(datetime,'" + Left_Date + "', 105))"; }
            else
            {
                if (Left_Date != "") { query = query + " and (convert(datetime,EmpDet.DOR,105) > convert(datetime,'" + Left_Date + "', 105) Or EmpDet.IsActive='Yes')"; }
            }
            // Other State
            if (Other_state == "Yes") { query = query + " and EmpDet.OtherState='Yes'"; }
            if (Non_Other_state == "No")
            {
                query = query + " and (EmpDet.OtherState='No' or EmpDet.OtherState=''";
                query = query + " or EmpDet.OtherState='null' or EmpDet.OtherState is null)";
            }
            //PF Check
            if (PFTypeGet.ToString() != "0")
            {
                if (PFTypeGet.ToString() == "1")
                {
                    //PF Employee
                    query = query + " and (EmpDet.Eligible_PF='1')";
                }
                else
                {
                    //Non PF Employee
                    query = query + " and (EmpDet.Eligible_PF='2')";
                }
            }
            else if (SessionUserType == "SuperSystemAdmin")
            {
                query = query + " and (EmpDet.Eligible_PF='1')";
            }
            //Salary Through Bank Or Cash Check
            if (Salary_CashOrBank.ToString() != "0")
            {
                if (Salary_CashOrBank.ToString() == "1")
                {
                    //Cash Employee
                    query = query + " and (EmpDet.Salary_Through='1')";
                }
                else
                {
                    //Bank Employee
                    query = query + " and (EmpDet.Salary_Through='2')";
                }
            }
            //Add Division Condition
            if (Get_Division_Name != "" && Get_Division_Name != "-Select-")
            {
                query = query + " and EmpDet.Division='" + Get_Division_Name + "'";
            }
            if (ExemptedStaff != "")
            {
                query = query + " and EmpDet.ExemptedStaff='1'";
            }

            if (str_dept != "0" && str_dept != "")
            {
                query = query + " and EmpDet.DeptCode='" + str_dept + "'";
            }
            if (Bank_Name_Str != "")
            {
                query = query + " and EmpDet.BankName='" + Bank_Name_Str + "'";
            }
            if (Token_No_Search != "")
            {
                query = query + " and EmpDet.ExistingCode='" + Token_No_Search + "'";
            }
            //query = query + " and EmpDet.IsActive='Yes' Order by EmpDet.ExistingCode Asc";
            query = query + " Order by EmpDet.ExistingCode Asc";

            DT_Q_OUT = objdata.RptEmployeeMultipleDetails(query);

            if (DT_Q_OUT.Rows.Count != 0)
            {
                DataSet ds1 = new DataSet();
                ds1.Tables.Add(DT_Q_OUT);
                if (SesRoleCode == "Emp")
                {
                    rd.Load(Server.MapPath("~/HR_Payslip/Coral_Payslip_Cover_Mail.rpt"));
                }
                else
                {
                    if (PayslipType == "0")
                    {
                        rd.Load(Server.MapPath("~/HR_Payslip/Check_List_1.rpt"));
                    }
                    if (PayslipType == "1")
                    {
                        rd.Load(Server.MapPath("~/HR_Payslip/SignList.rpt"));
                    }
                    if (PayslipType == "2")
                    {
                        rd.Load(Server.MapPath("~/HR_Payslip/Bank_Slip_New.rpt"));
                    }

                    if (PayslipType == "3")
                    {
                        rd.Load(Server.MapPath("~/HR_Payslip/SamplePayslip.rpt"));
                    }

                    if (PayslipType == "4")
                    {
                        rd.Load(Server.MapPath("~/HR_Payslip/Signature_Matrix_New.rpt"));
                    }

                    if (PayslipType == "5")
                    {
                        rd.Load(Server.MapPath("~/HR_Payslip/Coral_Payslip_Cover_Mail.rpt"));
                    }

                }

                rd.SetDataSource(ds1.Tables[0]);

                rd.DataDefinition.FormulaFields["CompanyName"].Text = "'" + CmpName + "'";
                rd.DataDefinition.FormulaFields["Unit"].Text = "'" + SessionLcode + "'";
                rd.DataDefinition.FormulaFields["CompanyAddress1"].Text = "'" + Cmpaddress + "'";
                //rd.DataDefinition.FormulaFields["CompanyAddress2"].Text = "'" + Cmpaddress1 + "'";
                //rd.DataDefinition.FormulaFields["CompanyAddress3"].Text = "'" + Cmpaddress2 + "'";
                rd.DataDefinition.FormulaFields["Month"].Text = "'" + str_month.ToUpper().ToString() + "'";
                rd.DataDefinition.FormulaFields["Year"].Text = "'" + YR.ToString() + "'";
                rd.DataDefinition.FormulaFields["From_Date"].Text = "'" + fromdate.ToString() + "'";
                rd.DataDefinition.FormulaFields["To_Date"].Text = "'" + ToDate.ToString() + "'";
                rd.DataDefinition.FormulaFields["Employee_Type"].Text = "'" + EmployeeType.ToString() + "'";

                if (PayslipType == "5")
                {
                    string Get_PF_Code = "";
                    DataTable DT_PFC = new DataTable();
                    query = "Select PF_Code from Location_Mst where LocCode='" + SessionLcode + "' And CompCode='" + SessionCcode + "'";
                    DT_PFC = objdata.RptEmployeeMultipleDetails(query);
                    if (DT_PFC.Rows.Count != 0)
                    {
                        Get_PF_Code = DT_PFC.Rows[0]["PF_Code"].ToString();
                    }
                    rd.DataDefinition.FormulaFields["PF_Code"].Text = "'" + Get_PF_Code.ToString() + "'";
                }

                rd.ExportToHttpResponse(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, Response, false, "");

                CrystalReportViewer1.ReportSource = rd;
                CrystalReportViewer1.RefreshReport();
                CrystalReportViewer1.DataBind();
            }
        }

        if (Get_Report_Type == "Payslip")
        {
            string tokenNo = Request.QueryString["Token_No"] ?? "";
            string bankName = Request.QueryString["Bank_Name"] ?? "";

            string q = "Select '" + str_month + "' as Month, '" + SessionLcode.Replace("'", "''") + "' as Branch,";
            q += " '" + (Cmpaddress ?? "").Replace("'", "''") + "' as LocName,";      // line 1 : company name (LocationMst.LocName)
            q += " '" + (Cmpaddress1 ?? "").Replace("'", "''") + "' as LocAddress,";  // line 2 : address      (LocationMst.LocAddress)
            q += " IsNull(EmpDet.Division,'') as Division, EmpDet.ExistingCode as EmpCode, EmpDet.FirstName as EmployeeName,";
            q += " IsNull(EmpDet.LastName,'') as FatherName,";
            q += " (Case When IsNull(EmpDet.SubSection_Name,'') In ('-Select-','NULL') Then '' Else EmpDet.SubSection_Name End) as Grade,";
            q += " IsNull(EmpDet.DeptName,'') as Department, IsNull(EmpDet.Designation,'') as Designation,";
            q += " IsNull(EmpDet.PFNo,'') as PFNo, IsNull(EmpDet.ESINo,'') as ESICNo, IsNull(EmpDet.UAN,'') as UANNo,";
            q += " convert(varchar,EmpDet.DOJ,105) as DOJ, IsNull(EmpDet.AccountNo,'') as BankAccNo,";
            q += " Cast(IsNull(SalDet.FixBaseSal,0) as decimal(18,2)) as BasicRate,";
            q += " Cast(IsNull(SalDet.WorkedDays,0) + IsNull(SalDet.NFh,0) + IsNull(AttnDet.LWW_Days,0) as decimal(18,2)) as DaysPaid,";
            q += " Cast(IsNull(SalDet.WorkedDays,0) as decimal(18,2)) as DaysPresent,";
            q += " Cast(IsNull(SalDet.GrossEarnings,0) as decimal(18,2)) as TotalEarnings,";
            q += " Cast(IsNull(SalDet.TotalDeductions,0) as decimal(18,2)) as TotalDeductions,";
            q += " Cast(IsNull(SalDet.RoundOffNetPay,0) as decimal(18,2)) as NetPay";
            // every earning / deduction column (only those that exist in SalaryDetails)
            System.Collections.Generic.List<string> salCols = new System.Collections.Generic.List<string>();
            try { foreach (DataColumn dc in objdata.RptEmployeeMultipleDetails("Select Top 0 * From SalaryDetails").Columns) salCols.Add(dc.ColumnName); } catch { }
            q += PayslipPdf.SelectColumns(salCols) + ",";
            q += " '' as NetPayWords";
            q += " From Employee_Mst EmpDet Inner Join SalaryDetails SalDet on EmpDet.EmpNo=SalDet.EmpNo";
            q += " Inner Join AttenanceDetails AttnDet on EmpDet.EmpNo=AttnDet.EmpNo and SalDet.Month=AttnDet.Months";
            q += " Where SalDet.Month='" + str_month + "' AND SalDet.FinancialYear='" + str_yr + "'";
            q += " And AttnDet.Months='" + str_month + "' AND AttnDet.FinancialYear='" + str_yr + "'";
            q += " And SalDet.Lcode='" + SessionLcode + "' And AttnDet.Lcode='" + SessionLcode + "'";
            q += " And EmpDet.CompCode='" + SessionCcode + "' And EmpDet.LocCode='" + SessionLcode + "'";
            q += " And EmpDet.CatName='" + str_cate + "' And EmpDet.Wages='" + EmployeeType + "'";
            if (tokenNo != "") q += " And EmpDet.ExistingCode='" + tokenNo + "'";
            if (bankName != "") q += " And EmpDet.BankName='" + bankName + "'";
            if (Get_Division_Name != "" && Get_Division_Name != "-Select-") q += " And EmpDet.Division='" + Get_Division_Name.Replace("'", "''") + "'";
            string deptName = (Request.QueryString["DeptName"] ?? "").Trim();
            if (deptName != "" && deptName != "-Select-") q += " And EmpDet.DeptName='" + deptName.Replace("'", "''") + "'";
            q += " Order by EmpDet.ExistingCode Asc";


            DataTable dtPay = objdata.RptEmployeeMultipleDetails(q);
            if (dtPay.Rows.Count != 0)
            {
                foreach (DataRow r in dtPay.Rows)
                    r["NetPayWords"] = AmountInWords(Convert.ToInt64(Convert.ToDecimal(r["NetPay"]))) + " Only";

                // Built directly in code (iTextSharp) - no Crystal report. Only non-zero earnings / deductions are printed.
                byte[] pdf = PayslipPdf.Build(dtPay, FindPayslipLogo());
                Response.Clear();
                Response.ContentType = "application/pdf";
                Response.AddHeader("content-disposition", "inline; filename=Payslip.pdf");
                Response.BinaryWrite(pdf);
                Response.Flush();
                Response.End();
            }
        }

        if (Get_Report_Type == "Wages_Abstract")
        {
            string Bank_Name_Str = "";
            PayslipType = Request.QueryString["PayslipType"].ToString();
            Bank_Name_Str = Request.QueryString["Bank_Name"].ToString();

            bool isStaffReport = str_cate.Trim().ToUpper() == "STAFF";   // category (CatName) decides the report
            string[][] wagesMap = isStaffReport ? StaffWagesMap : WorkWagesMap;

            // Heading = <Unit> STAFF/WORKER - ABS - <MONTH> <YEAR>  (unit = logged-in unit, month/year from SalaryDetails)
            query = "Select EmpDet.Wages, '" + SessionLcode.ToUpper().Replace("'", "''") + (isStaffReport ? " STAFF" : " WORKER")
                  + " - ABS - ' + UPPER(Max(RTrim(SalDet.Month))) + ' ' + Max(Cast(RTrim(SalDet.Year) as varchar(10))) as Report_Heading";
            foreach (string[] m in wagesMap)
            {
                if (m[1] == "0")
                {
                    query = query + ", Cast(0 as decimal(18,2)) as " + m[0];
                }
                else
                {
                    query = query + ", Cast(Sum(IsNull(Cast(SalDet." + m[1] + " as decimal(18,2)),0)) as decimal(18,2)) as " + m[0];
                }
            }
            query = query + " from Employee_Mst EmpDet";
            query = query + " inner join SalaryDetails SalDet on EmpDet.EmpNo=SalDet.EmpNo";
            query = query + " where SalDet.Ccode='" + SessionCcode + "' And SalDet.Month='" + str_month + "' AND SalDet.FinancialYear='" + str_yr + "'";
            query = query + " And SalDet.Lcode='" + SessionLcode + "' And EmpDet.CompCode='" + SessionCcode + "'";
            query = query + " and EmpDet.LocCode='" + SessionLcode + "'";
            if (str_cate.Trim() != "") { query = query + " and EmpDet.CatName='" + str_cate + "'"; }
            else if (!isStaffReport) { query = query + " and EmpDet.CatName='WORKER'"; }
            //Activate Employee Check
            if (Left_Employee == "1") { query = query + " and EmpDet.IsActive='No' and Month(convert(datetime,EmpDet.DOR,105))=Month(convert(datetime,'" + Left_Date + "', 105)) And Year(convert(datetime,EmpDet.DOR,105))=Year(convert(datetime,'" + Left_Date + "', 105))"; }
            else
            {
                if (Left_Date != "") { query = query + " and (convert(datetime,EmpDet.DOR,105) > convert(datetime,'" + Left_Date + "', 105) Or EmpDet.IsActive='Yes')"; }
            }
            // Other State
            if (Other_state == "Yes") { query = query + " and EmpDet.OtherState='Yes'"; }
            if (Non_Other_state == "No")
            {
                query = query + " and (EmpDet.OtherState='No' or EmpDet.OtherState=''";
                query = query + " or EmpDet.OtherState='null' or EmpDet.OtherState is null)";
            }
            //PF Check
            if (PFTypeGet.ToString() != "0")
            {
                if (PFTypeGet.ToString() == "1")
                {
                    //PF Employee
                    query = query + " and (EmpDet.Eligible_PF='1')";
                }
                else
                {
                    //Non PF Employee
                    query = query + " and (EmpDet.Eligible_PF='2')";
                }

            }
            //Salary Through Bank Or Cash Check
            if (Salary_CashOrBank.ToString() != "0")
            {
                if (Salary_CashOrBank.ToString() == "1")
                {
                    //Cash Employee
                    query = query + " and (EmpDet.Salary_Through='1')";
                }
                else
                {
                    //Bank Employee
                    query = query + " and (EmpDet.Salary_Through='2')";
                }
            }

            //Add Division Condition
            if (Get_Division_Name != "" && Get_Division_Name != "-Select-")
            {
                query = query + " and EmpDet.Division='" + Get_Division_Name + "'";
            }
            if (ExemptedStaff != "")
            {
                query = query + " and EmpDet.ExemptedStaff='1'";
            }

            if (str_dept != "0" && str_dept != "")
            {
                query = query + " and EmpDet.DeptCode='" + str_dept + "'";
            }
            if (Bank_Name_Str != "")
            {
                query = query + " and EmpDet.BankName='" + Bank_Name_Str + "'";
            }
            query = query + " Group by EmpDet.Wages order by EmpDet.Wages Asc";

            DT_Q_OUT = objdata.RptEmployeeMultipleDetails(query);

            if (DT_Q_OUT.Rows.Count != 0)
            {
                DataSet ds1 = new DataSet();
                ds1.Tables.Add(DT_Q_OUT);

                if (isStaffReport)
                {
                    rd.Load(Server.MapPath("~/HR_Payslip/Staff_Wages_Abstract.rpt"));
                }
                else
                {
                    rd.Load(Server.MapPath("~/HR_Payslip/Work_Wages_Report.rpt"));
                }



                rd.SetDataSource(ds1.Tables[0]);

                //rd.DataDefinition.FormulaFields["CompanyName"].Text = "'" + CmpName + "'";
                //rd.DataDefinition.FormulaFields["Unit"].Text = "'" + SessionLcode + "'";
                //rd.DataDefinition.FormulaFields["CompanyAddress1"].Text = "'" + Cmpaddress + "'";
                //rd.DataDefinition.FormulaFields["Month"].Text = "'" + str_month.ToUpper().ToString() + "'";
                //rd.DataDefinition.FormulaFields["Year"].Text = "'" + YR.ToString() + "'";
                //rd.DataDefinition.FormulaFields["From_Date"].Text = "'" + fromdate.ToString() + "'";
                //rd.DataDefinition.FormulaFields["To_Date"].Text = "'" + ToDate.ToString() + "'";
                //rd.DataDefinition.FormulaFields["Employee_Type"].Text = "'" + EmployeeType.ToString() + "'";

                rd.ExportToHttpResponse(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, Response, false, "");

                CrystalReportViewer1.ReportSource = rd;
                CrystalReportViewer1.RefreshReport();
                CrystalReportViewer1.DataBind();
            }
        }
    }

    // logo for the payslip: put logo.png (or .jpg) in the HR_Payslip folder; the built-in logo is used if none is found
    string FindPayslipLogo()
    {
        string[] names = { "~/HR_Payslip/logo.png", "~/HR_Payslip/logo.jpg", "~/HR_Payslip/premier_logo.png", "~/HR_Payslip/premier_logo.jpg" };
        foreach (string n in names)
        {
            try { string pth = Server.MapPath(n); if (File.Exists(pth)) return pth; } catch { }
        }
        return null;
    }

    static string AmountInWords(long n)
    {
        if (n == 0) return "Zero";
        string[] u = { "", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Eleven",
                       "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen" };
        string[] t = { "", "", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };
        Func<int, string> two = x => x < 20 ? u[x] : (t[x / 10] + (x % 10 > 0 ? " " + u[x % 10] : ""));
        Func<int, string> three = x => (x >= 100 ? u[x / 100] + " Hundred" + (x % 100 > 0 ? " " : "") : "") + (x % 100 > 0 ? two(x % 100) : "");
        string s = "";
        long cr = n / 10000000; n %= 10000000;
        long lk = n / 100000; n %= 100000;
        long th = n / 1000; n %= 1000;
        if (cr > 0) s += three((int)cr) + " Crore ";
        if (lk > 0) s += two((int)lk) + " Lakh ";
        if (th > 0) s += two((int)th) + " Thousand ";
        if (n > 0) s += three((int)n);
        return s.Trim();
    }
}