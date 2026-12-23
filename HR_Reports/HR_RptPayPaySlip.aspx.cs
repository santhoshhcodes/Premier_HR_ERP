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
using Altius.BusinessAccessLayer.BALDataAccess;
using Payroll;
using Payroll.Data;
using Payroll.Configuration;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html;
using iTextSharp.text.html.simpleparser;
using System.Data.SqlClient;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

public partial class HR_Reports_HR_RptPayPaySlip : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();
    DateTime TransDate;
    string SessionAdmin;
    string Stafflabour;
    string SessionCcode;
    string SessionLcode;
    string SessionUserType;
    string NetBase;
    string NetFDA;
    string NetVDA;
    string NetHRA;
    string Nettotal;
    string NetPFEarnings;
    string NetPF;
    string NetESI;
    string NetUnion;
    string NetAdvance;
    string NetAll1;
    string NetAll2;
    string NetAll3;
    string NetAll4;
    string NetAll5;
    string NetDed1;
    string NetDed2;
    string NetDed3;
    string NetDed4;
    string NetDed5;
    string HomeDays;
    string Halfnight;
    string FullNight;
    string DayIncentive;
    string Spinning;
    string ThreeSided;
    string NetLOP;
    string NetStamp;
    string NetTotalDeduction;
    string NetOT;
    string NetAmt;
    string Network;
    string totNFh;
    string totweekoff;
    string totCL;
    string totwork;
    string Roundoff;
    DateTime MyDate;
    DateTime MyDate1;
    DateTime MyDate2;
    static decimal AdvAmt;
    static string ID;
    static string Adv_id = "";
    static string Dec_mont = "0";
    static string Adv_BalanceAmt = "0";
    static string Adv_due = "0";
    static string Increment_mont = "0";
    static decimal val;
    static string EmployeeDays = "0";
    string MyMonth;
    static string cl = "0";
    string TempDate;
    static string Fixedsal = "0";
    static string FixedOT = "0";
    static string Tot_OThr = "0";
    static string Emp_ESI_Code = "";
    static string NetPay_Grand_Total = "0";
    static string NetPay_Grand_Total_Words = "";
    static bool isUK = false;
    DataTable AutoTable = new DataTable();

    string SessionUserName;
    string SessionUserID;
    string SessionRights;
    string SesRoleCode = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            Response.Redirect("../Default.aspx");
            Response.Write("Your session expired");
        }
        SessionCcode = Session["Ccode"].ToString();
        SessionLcode = Session["Lcode"].ToString();
        SessionUserName = Session["Usernmdisplay"].ToString();
        SessionUserID = Session["UserId"].ToString();
        SessionRights = "";//Session["Rights"].ToString();
        SessionUserType = Session["Isadmin"].ToString();
        SesRoleCode = Session["RoleCode"].ToString();
        if (!IsPostBack)
        {
            Load_Data_Category();
            Load_WagesType();
            Load_Token_No();
            Load_Department();
            Load_BankName();
            Months_load();
            //ESICode_load();
            int currentYear = Utility.GetFinancialYear;
            for (int i = 0; i < 10; i++)
            {
                ddlFinance.Items.Add(new System.Web.UI.WebControls.ListItem(currentYear.ToString() + "-" + Convert.ToString(currentYear + 1), currentYear.ToString()));
                //  ddlShowYear.Items.Add(new ListItem(currentYear.ToString() + "-" + Convert.ToString(currentYear + 1), currentYear.ToString()));
                currentYear = currentYear - 1;
            }

            currentYear = Utility.GetCurrentYearOnly;
            for (int i = 0; i < 10; i++)
            {
                txtLCYear.Items.Add(new System.Web.UI.WebControls.ListItem(currentYear.ToString(), currentYear.ToString()));
                currentYear = currentYear - 1;
            }
            Load_Division_Name();
            //Master.Visible = false;
            if (SessionUserType == "2")
            {
                IFUser_Fields_Hide();
            }
        }

        if (SesRoleCode == "Emp")
        {

            String SSQL = "";
            SSQL = "Select * from Employee_Mst where EmpNo = '" + SessionUserID + "'";
            DataTable dt = objdata.RptEmployeeMultipleDetails(SSQL);
            txtToken_No.SelectedItem.Text = dt.Rows[0]["ExistingCode"].ToString();
            ddlcategory.SelectedValue = dt.Rows[0]["CatName"].ToString();
            txtEmployeeType.SelectedItem.Text = dt.Rows[0]["Wages"].ToString();
            Cat.Visible = false;
            IF_FromDate_Hide.Visible = false;
            IF_Dept_Hide.Visible = false;
            IF_Emptype_Hide.Visible = false;
            Div.Visible = false;
            IF_ToDate_Hide.Visible = false;
            IF_Salary_Through_Hide.Visible = false;
            Div3.Visible = false;
            IF_rdbPayslipFormat_Hide.Visible = false;
            Div5.Visible = false;
            IF_PF_NON_PF_Hide.Visible = false;
            IF_Left_Employee_Hide.Visible = false;
            BtnWages_Abstract.Visible = false;
            btnCheckListExl.Visible = false;
            btnCTC_Report.Visible = false;
            BtnBank.Visible = false;
            BtnSummary.Visible = false;


        }
        else if (SessionUserType == "SuperSystemAdmin")
        {
            btnCheckListExl.Visible = false;
            BtnWages_Abstract.Visible = false;
            BtnBank.Visible = false;
            BtnSummary.Visible = false;

        }

        //IFUser Work
        //IFUserType();
    }
    private void Load_Data_Category()
    {
        string SSQL = "select Category from Mst_ALWLeave_Cate where CompCode='" + SessionCcode + "' ANd LocCode='" + SessionLcode + "' Order by CatType";
        DataTable DT = objdata.RptEmployeeMultipleDetails(SSQL);
        DataRow dr = DT.NewRow();
        dr["Category"] = "-Select-";
        DT.Rows.InsertAt(dr, 0);
        txtCatNo.DataSource = DT;
        txtCatNo.DataTextField = "Category";
        txtCatNo.DataValueField = "Category";
        txtCatNo.DataBind();
    }

    protected void txtCatNo_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        ddlcategory.SelectedValue = "-Select-";
        string query = "Select * from Mst_ALWLeave_Cate where CompCode='" + SessionCcode + "' ANd LocCode='" + SessionLcode + "' And Category='" + txtCatNo.SelectedValue + "'";
        DataTable DT_Check = objdata.RptEmployeeMultipleDetails(query);
        if (DT_Check.Rows.Count != 0)
        {
            string cat = DT_Check.Rows[0]["CatType"].ToString().Trim().ToUpper();
            if (cat == "WORKER") cat = "LABOUR";
            if (ddlcategory.Items.FindByValue(cat) != null) ddlcategory.SelectedValue = cat;
        }
        ddlcategory_SelectedIndexChanged(sender, e);   // reloads Grade, like EmployeeDetails
    }

    private void Load_WagesType()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        txtEmployeeType.Items.Clear();

        string catText = ddlcategory.SelectedValue;
        string catCode = (catText == "STAFF") ? "1" : (catText == "LABOUR" ? "2" : "0");
        string catDb = (catText == "LABOUR") ? "WORKER" : catText;

        query = "Select * from MstEmployeeType where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "'";
        query = query + " And (EmpCategory='" + catText + "' Or EmpCategory='" + catCode + "' Or EmpCategory='" + catDb + "')";
        if (SessionUserType == "2")
        {
            query = query + " And EmpType <> 'SUB-STAFF' And EmpType <> 'CIVIL' And EmpType <> 'OTHERS'";
        }

        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        txtEmployeeType.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["EmpTypeCd"] = "0";
        dr["EmpType"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        txtEmployeeType.DataTextField = "EmpType";
        txtEmployeeType.DataValueField = "EmpTypeCd";
        txtEmployeeType.DataBind();
    }

    private void Load_Division_Name()
    {
        string query = "";
        DataTable DIV_DT = new DataTable();
        query = "Select '0' as Row_Num,'-Select-' as Division union ";
        query = query + "Select '1' as Row_Num,Division from Division_Master";
        query = query + " where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        query = query + " Order by Row_Num,Division Asc";
        DIV_DT = objdata.RptEmployeeMultipleDetails(query);
        txtDivision.DataSource = DIV_DT;
        txtDivision.DataTextField = "Division";
        txtDivision.DataValueField = "Division";
        txtDivision.DataBind();

    }

    private void Load_Department()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        ddldept.Items.Clear();
        query = "Select *from Department_Mst";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        ddldept.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["DeptCode"] = "0";
        dr["DeptName"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        ddldept.DataTextField = "DeptName";
        ddldept.DataValueField = "DeptCode";
        ddldept.DataBind();
    }

    private void Load_BankName()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        txtBankName.Items.Clear();
        query = "Select BankName from MstBank order by BankName Asc";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        txtBankName.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["BankName"] = "-Select-";
        dr["BankName"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        txtBankName.DataTextField = "BankName";
        txtBankName.DataValueField = "BankName";
        txtBankName.DataBind();
    }

    private void Months_load()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        ddlMonths.Items.Clear();
        query = "Select ID,Months from MonthDetails order by ID ASC";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        ddlMonths.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["ID"] = "0";
        dr["Months"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        ddlMonths.DataTextField = "Months";
        ddlMonths.DataValueField = "ID";
        ddlMonths.DataBind();
    }

    // =====================================================================
    //  PAYSLIP (EXCEL) DOWNLOAD  -  columns as per "Payslip_Excel_Report" sheet
    //  Paste these members into the same page class (replaces btnCheckListExl_Click)
    //  Needs:  using System.Collections.Generic;  using System.Web;
    // =====================================================================

    // Header text  ->  DB column in SalaryDetails  ("" = no DB column yet, prints 0)
    private static readonly string[,] PayslipEarnings = new string[,]
        {
        { "Basic", "BasicAndDANew" },
        { "CA", "ConvAllow" },
        { "HRA", "BasicHRA" },
        { "Spl. Allowance", "Basic_Spl_Allowance" },
        { "Super Annuation", "BasicRAI" },
        { "BAM", "WashingAllow" },
        { "Other Earnings", "" },
        { "Other Allowance", "Basic_Spl_Allowance" },
        { "Arrear", "Arrear" },
        { "Omitted Wages / Refund", "Omitted_Wages_Refund" },
        { "Performance Incentive", "Perform_Inc" },
        { "Attn.Incentive", "Work_Attn_Inc" },
        { "Production Incentive", "" },
        { "SPG Allowance", "SPG_Allowance" },
        { "Weaving Allowance", "Weaving_Allowance" },
        { "Shift Allowance", "Shift_Allowance" },
        { "Over Time Wages", "OTHoursAmtNew" },
        { "House Rent Allowance", "Staff_Outside_HRA" },
        { "LTC", "LIC_Ded" },
        { "Motivational Incentive", "Motivational_Incentive" },
        { "Leave With Wages", "" },
        { "NFH Wages", "" },
        { "Notice Pay", "" },
        { "OT Wages", "OT_Wages_Manual" },
        };

    private static readonly string[,] PayslipDeductions = new string[,]
    {
        { "PF", "ProvidentFund" },
        { "ESI", "ESI" },
        { "VPF", "EMP_VPF" },
        { "LIC", "LIC_Ded" },
        { "HRD", "Deduction1" },
        { "Income Tax", "Income_Tax" },
        { "P.Tax", "IncomeTax" },
        { "Gas  / Fire Wood", "Gas_Fire_Wood" },
        { "Canteen Deduction", "Canteen_Auto" },
        { "Mess Deduction", "Messdeduction" },
        { "Guest House", "Hosteldeduction" },
        { "CL Food Deduction 1", "Deduction3" },
        { "CL Food Deduction 2", "Deduction4" },
        { "CL Food Deduction 3", "CL_Food_Ded_3" },
        { "CL Food Deduction 4", "CL_Food_Ded_4" },
        { "Tea Deduction", "" },
        { "Tea at Pay Time", "Deduction2" },
        { "Agent Advance", "Agent_Advance" },
        { "Donation", "Deduction5" },
        { "Medical Treatment", "MedicalReimburse" },
        { "Mask /Shoe ", "Stamp" },
        { "Staff Club", "DedOthers1" },
        { "Women Worker Club", "Women_Worker_Club" },
        { "Hostel Maintenance ", "" },
        { "Marriage Deduction", "Marriage_Deduction" },
        { "Fine", "Unioncg" },
        { "Vechicle Recovery", "DedOthers2" },
        { "Transport Advance", "M_Ded1" },
        { "Aadhar Card / Photo", "M_Ded2" },
        { "Advance", "Monthly_Advance" },
        { "Loan", "Advance" },
        { "Leader Incentive", "" },
        { "Health Insurance", "M_Ded3" },
        { "Ayah Deduction ", "Ayah_Deduction" },
        { "DRF", "DRF" },
        { "Uniform", "Uniform" },
        { "Electricity", "Electricity" },
        { "LWF", "LWF" },
        { "Cloth Sales", "Cloth_Sales" },
        { "Amenties", "Amenties" },
        { "Other Deduction", "Other_Deduction" },
        { "Temple Deduction", "Temple_Deduction" },
        { "Educational Deduction", "Educational_Deduction" },
        { "Petti Shop Deduction", "Petti_Shop_Deduction" },
        { "Snacks Deduction", "Snacks_Deduction" },
        { "Staff Welfare Fund", "Staff_Welfare_Fund" },
        { "Excess LOP Deduction", "Excess_LOP_Deduction" },
        { "Notice Pay Recorvery", "Notice_Pay_Recorvery" },
    };

    // ---- helpers -------------------------------------------------------
    private static decimal PsDec(DataRow r, string col)
    {
        if (string.IsNullOrEmpty(col) || !r.Table.Columns.Contains(col)) return 0;
        object v = r[col];
        if (v == null || v == DBNull.Value) return 0;
        decimal d;
        return decimal.TryParse(v.ToString(), out d) ? d : 0;
    }

    private static string PsAmt(DataRow r, string col)
    {
        return PsDec(r, col).ToString("0.##");
    }

    private static string PsTxt(DataRow r, string col)
    {
        if (!r.Table.Columns.Contains(col) || r[col] == DBNull.Value) return "";
        return HttpUtility.HtmlEncode(r[col].ToString());
    }

    private static string PsHead(string text)
    {
        return "<td style='text-align:center;background-color:#BFBFBF;'>" + HttpUtility.HtmlEncode(text.Trim()).Replace("  ", " ") + "</td>";
    }

    // ---- main ----------------------------------------------------------




    protected void btnCheckListExl_Click(object sender, EventArgs e)
    {
        string SSQL = "";
        DataTable DT = new DataTable();

        int earnCnt = PayslipEarnings.GetLength(0);
        int dedCnt = PayslipDeductions.GetLength(0);

        // ---------- SELECT LIST ----------
        SSQL = "Select ";

        SSQL += " EmpDet.ExistingCode as EmpNo,";
        SSQL += " EmpDet.MachineID as MachineID,";
        SSQL += " EmpDet.FirstName,";
        SSQL += " EmpDet.LocCode as Plant,";
        SSQL += " EmpDet.DeptName,";
        SSQL += " EmpDet.CatName as EmployeeCategory,";
        SSQL += " EmpDet.Designation,";

        SSQL += " SalDet.Basic_SM as FixBaseSal,";
        SSQL += " SalDet.WorkedDays,";
        SSQL += " ISNULL(AttnDet.NFH,0) as NFH_Days,";
        SSQL += " ISNULL(AttnDet.LWW_Days,0) as Total_Leave_Days,";
        SSQL += " ISNULL(AttnDet.CL_EL_Days,0) as CL_Days,";
        SSQL += " ISNULL(AttnDet.C_Off,0) as C_Off_Days,";
        SSQL += " ISNULL(SalDet.Worker_OT_Days,0) as OT_Days,";
        SSQL += " ISNULL(AttnDet.OTHoursNew,0) as OT_Hours,";

        SSQL += " SalDet.NFh,";
        SSQL += " SalDet.GrossEarnings,";
        SSQL += " SalDet.TotalDeductions,";
        SSQL += " SalDet.RoundOffNetPay,";

        SSQL += " (ISNULL(SalDet.Omitted_Wages,0)+ISNULL(SalDet.Refund,0)) as Omitted_Wages_Refund";

        System.Collections.Generic.List<string> added =
            new System.Collections.Generic.List<string>();

        // ---------- EARNINGS SELECT ----------
        for (int i = 0; i < earnCnt; i++)
        {
            string c = PayslipEarnings[i, 1];

            if (c != "" &&
                c != "Omitted_Wages_Refund" &&
                !added.Contains(c))
            {
                added.Add(c);
                SSQL += ",SalDet." + c;
            }
        }

        // ---------- DEDUCTIONS SELECT ----------
        for (int i = 0; i < dedCnt; i++)
        {
            string c = PayslipDeductions[i, 1];

            if (c != "" && !added.Contains(c))
            {
                added.Add(c);
                SSQL += ",SalDet." + c;
            }
        }

        // ---------- TABLE JOIN ----------
        SSQL += " From Employee_Mst EmpDet";

        SSQL += " Inner Join SalaryDetails SalDet";
        SSQL += " on EmpDet.EmpNo=SalDet.EmpNo";

        SSQL += " Inner Join AttenanceDetails AttnDet";
        SSQL += " on EmpDet.EmpNo=AttnDet.EmpNo";
        SSQL += " and SalDet.Month=AttnDet.Months";

        // ---------- WHERE CONDITION ----------
        SSQL += " Where SalDet.Month='" + ddlMonths.SelectedItem.Text + "'";

        SSQL += " AND SalDet.FinancialYear='" + ddlFinance.SelectedValue + "'";

        SSQL += " AND AttnDet.Months='" + ddlMonths.SelectedItem.Text + "'";

        SSQL += " AND AttnDet.FinancialYear='" + ddlFinance.SelectedValue + "'";

        SSQL += " AND SalDet.Lcode='" + SessionLcode + "'";

        SSQL += " AND AttnDet.Lcode='" + SessionLcode + "'";

        SSQL += " AND EmpDet.CompCode='" + SessionCcode + "'";

        SSQL += " AND EmpDet.LocCode='" + SessionLcode + "'";

        SSQL += " AND EmpDet.Wages='" + txtEmployeeType.SelectedItem.Text + "'";

        if (SessionUserType == "SuperSystemAdmin")
        {
            SSQL += " AND Eligible_PF='1'";
        }

        if (txtEmployeeType.SelectedItem.Text == "MIXING")
        {
            SSQL += " AND Convert(Datetime,SalDet.FromDate,103)";
            SSQL += " >= Convert(Datetime,'" + txtfrom.Text + "',103)";

            SSQL += " AND Convert(Datetime,SalDet.ToDate,103)";
            SSQL += " <= Convert(Datetime,'" + txtTo.Text + "',103)";

            SSQL += " AND Convert(Datetime,AttnDet.FromDate,103)";
            SSQL += " >= Convert(Datetime,'" + txtfrom.Text + "',103)";

            SSQL += " AND Convert(Datetime,AttnDet.ToDate,103)";
            SSQL += " <= Convert(Datetime,'" + txtTo.Text + "',103)";
        }

        if (txtDivision.SelectedItem.Text != "" &&
            txtDivision.SelectedItem.Text != "-Select-")
        {
            SSQL += " AND EmpDet.Division='" + txtDivision.SelectedItem.Text + "'";
        }

        SSQL += " AND EmpDet.IsActive='Yes'";

        SSQL += " Order by EmpDet.ExistingCode Asc";

        DT = objdata.RptEmployeeMultipleDetails(SSQL);

        if (DT.Rows.Count > 0)
        {
            // Fixed Columns = 13
            // Earnings = earnCnt
            // Deductions = dedCnt + Total Deduction
            // Net Amount = 1
            // OT Columns = 3

            int totalCols = 13 + earnCnt + dedCnt + 1 + 1 + 3;

            string attachment = "attachment;filename=PaySlip"
                + DateTime.Now.ToString("mmss") + ".xls";

            Response.Clear();
            Response.AddHeader("content-disposition", attachment);
            Response.ContentType = "application/ms-excel";

            // ---------- TITLE ----------
            Response.Write("<table border='1'>");

            Response.Write("<tr>");
            Response.Write("<td colspan='" + totalCols +
                "' style='text-align:center; vertical-align:middle;'>");
            Response.Write("<b>Premier -- " + SessionLcode + "</b>");
            Response.Write("</td>");
            Response.Write("</tr>");

            Response.Write("<tr>");
            Response.Write("<td colspan='" + totalCols +
                "' style='text-align:center; vertical-align:middle;'>");
            Response.Write("<b>PaySlip</b>");
            Response.Write("</td>");
            Response.Write("</tr>");

            Response.Write("<tr>");
            Response.Write("<td colspan='" + totalCols +
                "' style='text-align:center; vertical-align:middle;'>");
            Response.Write("<b>FROM - " + txtfrom.Text +
                "&nbsp;&nbsp;&nbsp;TO - " + txtTo.Text + "</b>");
            Response.Write("</td>");
            Response.Write("</tr>");

            // ---------- GROUP HEADER ----------
            Response.Write("<tr style='font-weight:bold;text-align:center;'>");

            Response.Write("<td colspan='13'></td>");

            Response.Write("<td colspan='" + earnCnt +
                "' style='background-color:#70AD47;'>Earnings</td>");

            Response.Write("<td colspan='" + (dedCnt + 1) +
                "' style='background-color:#C09200;'>Total Deduction</td>");

            Response.Write("<td></td>");

            Response.Write("<td colspan='3'></td>");

            Response.Write("</tr>");

            // ---------- COLUMN HEADERS ----------
            Response.Write("<tr style='font-weight:bold;'>");

            string[] fixedHdr =
            {
            "Employee No",
            "Machine ID",
            "Emp.Name",
            "Plant",
            "Department",
            "Designation",
            "Fixed_Salary",
            "Worked_Days",
            "NFH_Days",
            "Total_Leave_Days",
            "CL_Days",
            "C_Off_Days",
            "Total Payable Days"
        };

            for (int i = 0; i < fixedHdr.Length; i++)
            {
                Response.Write(PsHead(fixedHdr[i]));
            }

            // Earnings Headers
            for (int i = 0; i < earnCnt; i++)
            {
                if (PayslipEarnings[i, 0] == "Over Time Wages")
                    continue;

                Response.Write(PsHead(PayslipEarnings[i, 0]));
            }

            Response.Write(PsHead("Total Earnings"));

            // Deduction Headers
            for (int i = 0; i < dedCnt; i++)
            {
                Response.Write(PsHead(PayslipDeductions[i, 0]));
            }

            Response.Write(PsHead("Total Deduction"));
            Response.Write(PsHead("Net Amount"));
            Response.Write(PsHead("OT Days"));
            Response.Write(PsHead("OT Hours"));
            Response.Write(PsHead("Over Time Wages"));

            Response.Write("</tr>");

            // ---------- DATA ROWS ----------
            string textFmt = " style=\"mso-number-format:'\\@'\"";

            string[] max26Wages =
            {
            "Foreman",
            "Graduate Assistant",
            "Manager",
            "STAFF",
            "Canteen Worker",
            "Casual Worker"
        };

            // Spl Allowance Categories
            string[] splAllowanceCategories =
            {
            "Foreman",
            "Manager",
            "STAFF"
        };

            // Other Allowance Categories
            string[] otherAllowanceCategories =
            {
            "Graduate Assistant",
            "Canteen Worker",
            "Casual Worker",
            "Temporary Staff",
            "Temporary Worker PSW",
            "Women Worker",
            "Permanent Workers"
        };

            string employeeWages = txtEmployeeType.SelectedItem.Text.Trim();

            for (int k = 0; k < DT.Rows.Count; k++)
            {
                DataRow r = DT.Rows[k];

                // Get category for each employee
                string employeeCategory = "";

                if (r["EmployeeCategory"] != DBNull.Value)
                {
                    employeeCategory = r["EmployeeCategory"].ToString().Trim();
                }

                bool isSplAllowanceCategory =
    Array.Exists(splAllowanceCategories,
        x => x.Trim().Equals(employeeWages, StringComparison.OrdinalIgnoreCase));

                bool isOtherAllowanceCategory =
                    Array.Exists(otherAllowanceCategories,
                        x => x.Trim().Equals(employeeWages, StringComparison.OrdinalIgnoreCase));

                decimal fixedSal = PsDec(r, "FixBaseSal");
                decimal worked = PsDec(r, "WorkedDays");
                decimal nfhDays = PsDec(r, "NFH_Days");
                decimal leaveDays = PsDec(r, "Total_Leave_Days");
                decimal clDays = PsDec(r, "CL_Days");
                decimal cOffDays = PsDec(r, "C_Off_Days");
                decimal otDays = PsDec(r, "OT_Days");
                decimal otHours = PsDec(r, "OT_Hours");
                decimal nfh = PsDec(r, "NFh");

                Response.Write("<tr>");

                // ---------- EMPLOYEE DETAILS ----------
                Response.Write("<td" + textFmt + ">" +
                    PsTxt(r, "EmpNo") + "</td>");

                Response.Write("<td" + textFmt + ">" +
                    PsTxt(r, "MachineID") + "</td>");

                Response.Write("<td>" +
                    PsTxt(r, "FirstName") + "</td>");

                Response.Write("<td>" +
                    PsTxt(r, "Plant") + "</td>");

                Response.Write("<td>" +
                    PsTxt(r, "DeptName") + "</td>");

                Response.Write("<td>" +
                    PsTxt(r, "Designation") + "</td>");

                // ---------- FIXED SALARY ----------
                Response.Write("<td>" +
                    fixedSal.ToString("0.##") + "</td>");

                // ---------- WORKED DAYS ----------
                Response.Write("<td>" +
                    worked.ToString("0.##") + "</td>");

                // ---------- NFH DAYS ----------
                Response.Write("<td>" +
                    nfhDays.ToString("0.##") + "</td>");

                // ---------- LEAVE DAYS ----------
                Response.Write("<td>" +
                    leaveDays.ToString("0.##") + "</td>");

                // ---------- CL DAYS ----------
                Response.Write("<td>" +
                    clDays.ToString("0.##") + "</td>");

                // ---------- C OFF DAYS ----------
                Response.Write("<td>" +
                    cOffDays.ToString("0.##") + "</td>");

                // ---------- TOTAL PAYABLE DAYS ----------
                decimal payableDays = worked + leaveDays + nfh;

                if (Array.IndexOf(max26Wages, employeeWages) >= 0)
                {
                    if (payableDays > 26)
                    {
                        payableDays = 26;
                    }
                }

                Response.Write("<td>" +
                    payableDays.ToString("0.##") + "</td>");

                // ---------- EARNINGS ----------
                for (int i = 0; i < earnCnt; i++)
                {
                    string earningName = PayslipEarnings[i, 0];
                    string earningColumn = PayslipEarnings[i, 1];

                    // Move Over Time Wages after Net Amount
                    if (earningName == "Over Time Wages")
                        continue;

                    decimal amount = 0;

                    // Spl. Allowance
                    if (earningName == "Spl. Allowance")
                    {
                        if (isSplAllowanceCategory)
                        {
                            amount = PsDec(r, "Basic_Spl_Allowance");
                        }
                    }
                    // Other Allowance
                    else if (earningName == "Other Allowance")
                    {
                        if (isOtherAllowanceCategory)
                        {
                            amount = PsDec(r, "Basic_Spl_Allowance");
                        }
                    }
                    // Other earnings
                    else if (earningColumn != "")
                    {
                        amount = PsDec(r, earningColumn);
                    }

                    Response.Write("<td>" +
                        amount.ToString("0.##") + "</td>");
                }

                // Total Earnings
                Response.Write("<td>" +
                    PsAmt(r, "GrossEarnings") + "</td>");

                // ---------- DEDUCTIONS ----------
                for (int i = 0; i < dedCnt; i++)
                {
                    string deductionColumn = PayslipDeductions[i, 1];

                    decimal deductionAmount = 0;

                    if (deductionColumn != "")
                    {
                        deductionAmount = PsDec(r, deductionColumn);
                    }

                    Response.Write("<td>" +
                        deductionAmount.ToString("0.##") + "</td>");
                }

                // Total Deduction
                Response.Write("<td>" +
                    Math.Round(
                        PsDec(r, "TotalDeductions"),
                        0,
                        MidpointRounding.AwayFromZero
                    ).ToString("0.##") + "</td>");

                // ---------- NET AMOUNT ----------
                Response.Write("<td>" +
                    PsAmt(r, "RoundOffNetPay") + "</td>");

                // ---------- OT DETAILS AFTER NET AMOUNT ----------
                Response.Write("<td>" +
                    otDays.ToString("0.##") + "</td>");

                Response.Write("<td>" +
                    otHours.ToString("0.##") + "</td>");

                Response.Write("<td>" +
                    PsAmt(r, "OTHoursAmtNew") + "</td>");

                Response.Write("</tr>");
            }

            Response.Write("</table>");

            Response.End();
        }
        else
        {
            ScriptManager.RegisterStartupScript(
                this.Page,
                this.GetType(),
                "script",
                "SaveMsgAlert('No More Records');",
                true
            );
        }
    }




    protected void btnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            bool ErrFlag = false;
            string CmpName = "";
            string Cmpaddress = "";
            int YR = 0;
            if (ddlMonths.SelectedItem.Text == "January")
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
                YR = YR + 1;
            }
            else if (ddlMonths.SelectedItem.Text == "February")
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
                YR = YR + 1;
            }
            else if (ddlMonths.SelectedItem.Text == "March")
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
                YR = YR + 1;
            }
            else
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
            }

            if (ddlcategory.SelectedValue == "-Select-")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select the Category');", true);
                ErrFlag = true;
            }
            //else if ((txtEmployeeType.SelectedValue == "") || (txtEmployeeType.SelectedValue == "0"))
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select the Employee Type');", true);
            //    ErrFlag = true;
            //}

            else if ((ddlMonths.SelectedValue == "0") || (ddlMonths.SelectedValue == ""))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select the Months');", true);
                ErrFlag = true;
            }

            else if (txtEmployeeType.SelectedValue != "" && txtEmployeeType.SelectedValue == "0")
            {
                if (txtEmployeeType.SelectedValue == "9")
                {
                    if (txtfrom.Text == "" || txtTo.Text == "")
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select the From Date');", true);
                        ErrFlag = true;
                    }
                }
            }


            string Other_State = "";
            string Non_Other_State = "";
            if (RdbOtherState.SelectedValue == "0")
            {
                Other_State = "";
                Non_Other_State = "";
            }
            else if (RdbOtherState.SelectedValue == "1")
            {
                Other_State = "Yes";
                Non_Other_State = "";
            }
            else if (RdbOtherState.SelectedValue == "2")
            {
                Other_State = "";
                Non_Other_State = "No";
            }
            else
            {
                Other_State = "";
                Non_Other_State = "";
            }
            if (rdbPayslipFormat.SelectedValue == "2")
            {
                if (RdbCashBank.SelectedValue != "2")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select the Salary Through ON BANK');", true);
                    ErrFlag = true;
                }
            }
            //if (ChkOtherState.Checked == true)
            //{
            //    Other_State = "Yes";
            //}
            //else
            //{
            //    Other_State = "No";
            //}

            if (!ErrFlag)
            {
                //if (ddldept.SelectedValue == "0")
                //{
                //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Select the Department Properly');", true);
                //    ErrFlag = true;
                //}
                if (!ErrFlag)
                {
                    if (ddlcategory.SelectedValue == "STAFF")
                    {
                        Stafflabour = "STAFF";
                    }
                    else if (ddlcategory.SelectedValue == "LABOUR")
                    {
                        Stafflabour = "LABOUR";
                    }
                    string constr = ConfigurationManager.AppSettings["ConnectionString"];
                    SqlConnection con = new SqlConnection(constr);
                    //foreach (GridViewRow gvsal in gvSalary.Rows)
                    //{
                    //    Label lblEmpNo = (Label)gvsal.FindControl("lblExist");
                    //    string qry = "Update SalaryDetails set Process_Mode='" + 1 + "' where Month='" + ddlMonths.SelectedValue + "' and FinancialYear='" + ddlFinance.SelectedValue + "' and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and ExisistingCode='" + lblEmpNo.Text + "'";
                    //    SqlCommand cmd = new SqlCommand(qry, con);
                    //    con.Open();
                    //    cmd.ExecuteNonQuery();
                    //    con.Close();
                    //}
                    string Emp_ESI_Code = "";//ddESI.SelectedValue.ToString();
                    string Payslip_Format_Type = "";
                    if (SessionUserType == "2")
                    {
                        Payslip_Format_Type = rdbPayslipIFFormat.SelectedValue.ToString();
                    }
                    else
                    {
                        Payslip_Format_Type = rdbPayslipFormat.SelectedValue.ToString();
                    }
                    //Payslip_Format_Type = "5";
                    string Str_PFType = "";
                    if (SessionUserType == "2")
                    {
                        Str_PFType = RdpIFPF.SelectedValue.ToString();
                    }
                    else
                    {
                        Str_PFType = RdbPFNonPF.SelectedValue.ToString();
                    }

                    string Str_ChkLeft = "";
                    //Str_ChkLeft = ChkLeft.SelectedValue.ToString();
                    if (ChkLeft.Checked == true)
                    {
                        Str_ChkLeft = "1";
                    }
                    else { Str_ChkLeft = "0"; }

                    string SalaryType = "";
                    //if (SessionUserType == "2")
                    //{
                    //    SalaryType = rbIFsalary.SelectedValue;
                    //}
                    //else
                    //{
                    //    SalaryType = rbsalary.SelectedValue;
                    //}

                    string ExemptedStaff = "";
                    if (chkExment.Checked == true)
                    {
                        ExemptedStaff = "1";
                    }
                    string Bank_Name = "";
                    if (txtBankName.SelectedValue != "-Select-")
                    {
                        Bank_Name = txtBankName.SelectedValue;
                    }
                    string Token_No = "";
                    if (txtToken_No.SelectedItem.Text != "-Select-")
                    {
                        Token_No = txtToken_No.SelectedItem.Text;
                    }

                    if (SesRoleCode == "Emp")
                    {
                        string[] Fin = ddlFinance.SelectedValue.Split('-');
                        string SSQL = "";
                        SSQL = "Select * from SalaryDetails";
                        SSQL = SSQL + " where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and Month='" + ddlMonths.SelectedItem.Text + "' and FinancialYear='" + Fin[0].ToString() + "' and EmpNo='" + SessionUserID + "' and Salary_Conform='1'";
                        DataTable DDT_S = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (DDT_S.Rows.Count != 0)
                        {
                            ResponseHelper.Redirect("HR_View_Report_New.aspx?Cate=" + Stafflabour + "&Token_No=" + Token_No + "&Depat=" + Server.UrlEncode(ddldept.SelectedValue) + "&DeptName=" + Server.UrlEncode(ddldept.SelectedItem.Text) + "&Months=" + ddlMonths.SelectedItem.Text + "&yr=" + ddlFinance.SelectedValue + "&fromdate=" + txtfrom.Text + "&ToDate=" + txtTo.Text + "&Salary=" + SalaryType + "&CashBank=" + RdbCashBank.SelectedValue + "&ESICode=" + Emp_ESI_Code + "&EmpTypeCd=" + txtEmployeeType.SelectedValue.ToString() + "&EmpType=" + txtEmployeeType.SelectedItem.Text.ToString() + "&PayslipType=" + Payslip_Format_Type.ToString() + "&PFTypePost=" + Str_PFType.ToString() + "&Left_Emp=" + Str_ChkLeft.ToString() + "&Leftdate=" + txtLeftDate.Text + "&Division=" + txtDivision.Text + "&Report_Type=Payslip" + "&OtherState=" + Other_State + "&ExemptedStaff=" + ExemptedStaff + "&Bank_Name=" + Bank_Name + "&roleCode=" + SesRoleCode + "&NonOtherState=" + Non_Other_State, "_blank", "");
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Salary in Process');", true);
                        }

                    }
                    else
                    {
                        ResponseHelper.Redirect("HR_View_Report_New.aspx?Cate=" + Stafflabour + "&Token_No=" + Token_No + "&Depat=" + Server.UrlEncode(ddldept.SelectedValue) + "&DeptName=" + Server.UrlEncode(ddldept.SelectedItem.Text) + "&Months=" + ddlMonths.SelectedItem.Text + "&yr=" + ddlFinance.SelectedValue + "&fromdate=" + txtfrom.Text + "&ToDate=" + txtTo.Text + "&Salary=" + SalaryType + "&CashBank=" + RdbCashBank.SelectedValue + "&ESICode=" + Emp_ESI_Code + "&EmpTypeCd=" + txtEmployeeType.SelectedValue.ToString() + "&EmpType=" + txtEmployeeType.SelectedItem.Text.ToString() + "&PayslipType=" + Payslip_Format_Type.ToString() + "&PFTypePost=" + Str_PFType.ToString() + "&Left_Emp=" + Str_ChkLeft.ToString() + "&Leftdate=" + txtLeftDate.Text + "&Division=" + txtDivision.Text + "&Report_Type=Payslip" + "&OtherState=" + Other_State + "&ExemptedStaff=" + ExemptedStaff + "&Bank_Name=" + Bank_Name + "&roleCode=" + SesRoleCode + "&NonOtherState=" + Non_Other_State, "_blank", "");
                    }

                }
            }
        }
        catch (Exception ex)
        {
        }
    }

    protected void btnExport_Click(object sender, EventArgs e)
    {
        bool ErrFlag = false;
        //if (rbsalary.SelectedValue == "2")
        //{
        if (ddlMonths.SelectedValue == "0")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select the Month Properly');", true);
            ErrFlag = true;
        }
        //}
        //else
        //{
        if (txtfrom.Text.Trim() == "")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Enter the FromDate Properly');", true);
            ErrFlag = true;
        }
        else if (txtTo.Text.Trim() == "")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Enter the ToDate Properly');", true);
            ErrFlag = true;
        }
        if (!ErrFlag)
        {
            DateTime dfrom = Convert.ToDateTime(txtfrom.Text);
            DateTime dtto = Convert.ToDateTime(txtTo.Text);
            MyDate1 = DateTime.ParseExact(txtfrom.Text, "dd-MM-yyyy", null);
            MyDate2 = DateTime.ParseExact(txtTo.Text, "dd-MM-yyyy", null);
            if (dtto < dfrom)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Enter the From Date...');", true);
                txtfrom.Text = null;
                txtTo.Text = null;
                ErrFlag = true;
            }
        }
        //} 

        if ((ddlcategory.SelectedValue == "") || (ddlcategory.SelectedValue == "-Select-"))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select the Category Properly');", true);
            ErrFlag = true;
        }

        if ((txtEmployeeType.SelectedValue == "") || (txtEmployeeType.SelectedValue == "0"))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select the Employee Type Properly');", true);
            ErrFlag = true;
        }

        //else if ((ddldept.SelectedValue == "") || (ddldept.SelectedValue == "0"))
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select the Employee Type Properly');", true);
        //    ErrFlag = true;
        //}

        if (!ErrFlag)
        {
            string CmpName = "";
            string Cmpaddress = "";
            int YR = 0;
            string query = "";
            if (ddlMonths.SelectedItem.Text == "January")
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
                YR = YR + 1;
            }
            else if (ddlMonths.SelectedItem.Text == "February")
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
                YR = YR + 1;
            }
            else if (ddlMonths.SelectedItem.Text == "March")
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
                YR = YR + 1;
            }
            else
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
            }
            if (ddlcategory.SelectedValue == "STAFF")
            {
                Stafflabour = "STAFF";
            }
            else if (ddlcategory.SelectedValue == "LABOUR")
            {
                Stafflabour = "LABOUR";
            }

            Emp_ESI_Code = "";//ddESI.SelectedValue.ToString();

            if (Emp_ESI_Code == "--Select--") { Emp_ESI_Code = ""; }

            //if (rbsalary.SelectedValue == "2")
            //{
            //    query = "Select MstDpt.DepartmentNm,EmpDet.Designation,EmpDet.ExisistingCode,SalDet.EmpNo,EmpDet.EmpName,SalDet.WorkedDays, " +
            //            " SalDet.NFh,SalDet.CL,SalDet.Weekoff,SalDet.HomeDays,SalDet.Basic_SM as Base,SalDet.BasicandDA, " +
            //            " SalDet.allowances1,SalDet.allowances2,SalDet.allowances3,SalDet.allowances4,SalDet.allowances5," +
            //            " SalDet.GrossEarnings,SalDet.ProvidentFund,SalDet.ESI,SalDet.Advance,SalDet.Deduction1,SalDet.Deduction2, " +
            //            " SalDet.Deduction3,SalDet.Deduction4,SalDet.Deduction5,SalDet.TotalDeductions,SalDet.OverTime,SalDet.RoundOffNetPay as NetPay, " +
            //            " (SalDet.WorkedDays + SalDet.NFh) as tot,SalDet.Words,SalDet.Month,SalDet.Year,SalDet.LeaveDays, " +
            //            " sum(SalDet.RoundOffNetPay - SalDet.NetPay) as Roundoff, " +
            //            " SalDet.DayIncentive,SalDet.BasicAndDANew,SalDet.BasicHRA,SalDet.ConvAllow,SalDet.EduAllow,SalDet.MediAllow,SalDet.BasicRAI,SalDet.WashingAllow," +
            //            " SalDet.FullNightAmt,AttnDet.ThreeSided,SalDet.ThreesidedAmt,SalDet.OTHoursNew,SalDet.OTHoursAmtNew," +
            //            " SalDet.LOPDays,SalDet.Losspay,SalDet.Leave_Credit_Days as LeaveCredit,SalDet.WH_Work_Days " +

            //            " from EmployeeDetails EmpDet inner Join SalaryDetails SalDet on EmpDet.EmpNo=SalDet.EmpNo " +
            //            " inner Join AttenanceDetails as AttnDet on EmpDet.EmpNo=AttnDet.EmpNo and SalDet.Month=AttnDet.Months And AttnDet.EmpNo=SalDet.EmpNo" +
            //            " inner Join MstDepartment as MstDpt on MstDpt.DepartmentCd = EmpDet.Department inner Join OfficialProfile OP on OP.EmpNo=SalDet.EmpNo inner Join SalaryMaster SM on SM.EmpNo=SalDet.EmpNo where " +
            //            " SalDet.Month='" + ddlMonths.SelectedValue + "' AND SalDet.FinancialYear='" + ddlFinance.SelectedValue + "' and EmpDet.StafforLabor='" + Stafflabour + "' and " +
            //            " EmpDet.Ccode='" + SessionCcode + "' and EmpDet.Lcode='" + SessionLcode + "' and SalDet.WagesType='" + rbsalary.SelectedValue + "' And EmpDet.EmployeeType='" + txtEmployeeType.SelectedValue.ToString() + "'";

            //    if (RdbCashBank.SelectedValue.ToString() != "0") { query = query + " and SalDet.Salarythrough='" + RdbCashBank.SelectedValue + "'"; }
            //    if (ddldept.SelectedValue != "0") { query = query + " and EmpDet.Department='" + ddldept.SelectedValue + "'"; }

            //    //PF Check
            //    if (RdbPFNonPF.SelectedValue.ToString() != "0")
            //    {
            //        if (RdbPFNonPF.SelectedValue.ToString() == "1")
            //        {
            //            //PF Employee
            //            query = query + " and (OP.EligiblePF='1')";
            //        }
            //        else
            //        {
            //            //Non PF Employee
            //            query = query + " and (OP.EligiblePF='2')";
            //        }
            //    }




            //    if (txtDivision.Text.ToString() != "" && txtDivision.Text.ToString() != "-----Select----")
            //    {
            //        query = query + " and EmpDet.Division='" + txtDivision.Text.ToString() + "'";
            //    }


            //    query = query + " group by MstDpt.DepartmentNm,EmpDet.Designation,EmpDet.ExisistingCode,SalDet.EmpNo,EmpDet.EmpName,SalDet.WorkedDays, " +
            //            " SalDet.NFh,SalDet.CL,SalDet.Weekoff,SalDet.HomeDays,SalDet.Basic_SM,SalDet.BasicandDA, " +
            //            " SalDet.allowances1,SalDet.allowances2,SalDet.allowances3,SalDet.allowances4,SalDet.allowances5," +
            //            " SalDet.GrossEarnings,SalDet.ProvidentFund,SalDet.ESI,SalDet.Advance,SalDet.Deduction1,SalDet.Deduction2, " +
            //            " SalDet.Deduction3,SalDet.Deduction4,SalDet.Deduction5,SalDet.TotalDeductions,SalDet.OverTime,SalDet.RoundOffNetPay, " +
            //            " SalDet.Words,SalDet.Month,SalDet.Year,SalDet.LeaveDays, " +
            //            " SalDet.DayIncentive,SalDet.BasicAndDANew,SalDet.BasicHRA,SalDet.ConvAllow,SalDet.EduAllow," +
            //            " SalDet.MediAllow,SalDet.BasicRAI,SalDet.WashingAllow,SalDet.FullNightAmt,AttnDet.ThreeSided,SalDet.ThreesidedAmt, " +
            //            " SalDet.OTHoursNew,SalDet.OTHoursAmtNew,SalDet.LOPDays,SalDet.Losspay,SalDet.Leave_Credit_Days,SalDet.WH_Work_Days" +
            //            " Order by EmpDet.ExisistingCode,MstDpt.DepartmentNm Asc";

            //    if (txtEmployeeType.SelectedValue == "5")
            //    {
            //        query = "Select SalDet.EmpNo,MstDpt.DepartmentNm,EmpDet.Designation,EmpDet.ExisistingCode,EmpDet.EmpName,SalDet.WorkedDays,EmpDet.EmployeeType, " +
            //            " SalDet.NFh,SalDet.CL,SalDet.Weekoff,SalDet.Basic_SM as Base,SalDet.BasicandDA,(SalDet.WorkedDays + SalDet.NFh) as tot, " +
            //            " SalDet.Words,SalDet.allowances1,SalDet.allowances2,SalDet.allowances3,SalDet.allowances4,SalDet.allowances5,SalDet.GrossEarnings, " +
            //            " SalDet.ProvidentFund,SalDet.ESI,SalDet.Advance,SalDet.Deduction1,SalDet.Deduction2,SalDet.Deduction3,SalDet.Deduction4,SalDet.Deduction5, " +
            //            " SalDet.TotalDeductions,SalDet.RoundOffNetPay as NetPay,sum(SalDet.RoundOffNetPay - SalDet.NetPay) as Roundoff,SalDet.FullNightAmt," +
            //            " SalDet.DayIncentive,SalDet.Leave_Credit_Days as LeaveCredit,SalDet.OTHoursNew,SalDet.OTHoursAmtNew," +
            //            " cast((cast(SalDet.Basic_SM as decimal(18,2)) / 8) as decimal(18,2)) as OTFixed from EmployeeDetails EmpDet " +
            //            " inner Join SalaryDetails SalDet on EmpDet.EmpNo=SalDet.EmpNo " +
            //            " inner Join MstDepartment as MstDpt on MstDpt.DepartmentCd = EmpDet.Department " +
            //            " inner Join OfficialProfile OP on OP.EmpNo=SalDet.EmpNo " +
            //            " inner Join SalaryMaster SM on SM.EmpNo=SalDet.EmpNo where " +
            //            " SalDet.Month='" + ddlMonths.SelectedValue + "' AND SalDet.FinancialYear='" + ddlFinance.SelectedValue + "' and EmpDet.StafforLabor='" + Stafflabour + "' and " +
            //            " EmpDet.Ccode='" + SessionCcode + "' and EmpDet.Lcode='" + SessionLcode + "' and SalDet.WagesType='" + rbsalary.SelectedValue + "' and EmpDet.EmployeeType='" + txtEmployeeType.SelectedValue + "'";

            //        if (RdbCashBank.SelectedValue.ToString() != "0") { query = query + " and SalDet.Salarythrough='" + RdbCashBank.SelectedValue + "'"; }
            //        if (ddldept.SelectedValue != "0") { query = query + " and EmpDet.Department='" + ddldept.SelectedValue + "'"; }

            //        //PF Check
            //        if (RdbPFNonPF.SelectedValue.ToString() != "0")
            //        {
            //            if (RdbPFNonPF.SelectedValue.ToString() == "1")
            //            {
            //                //PF Employee
            //                query = query + " and (OP.EligiblePF='1')";
            //            }
            //            else
            //            {
            //                //Non PF Employee
            //                query = query + " and (OP.EligiblePF='2')";
            //            }
            //        }




            //        if (txtDivision.Text.ToString() != "" && txtDivision.Text.ToString() != "-----Select----")
            //        {
            //            query = query + " and EmpDet.Division='" + txtDivision.Text.ToString() + "'";
            //        }

            //        query = query + " group by SalDet.EmpNo,MstDpt.DepartmentNm,EmpDet.Designation,EmpDet.ExisistingCode,EmpDet.EmpName,SalDet.WorkedDays,EmpDet.EmployeeType, " +
            //                " SalDet.NFh,SalDet.CL,SalDet.Weekoff,SalDet.Basic_SM,SalDet.BasicandDA, " +
            //                " SalDet.Words,SalDet.allowances1,SalDet.allowances2,SalDet.allowances3,SalDet.allowances4,SalDet.allowances5,SalDet.GrossEarnings, " +
            //                " SalDet.ProvidentFund,SalDet.ESI,SalDet.Advance,SalDet.Deduction1,SalDet.Deduction2,SalDet.Deduction3,SalDet.Deduction4,SalDet.Deduction5, " +
            //                " SalDet.TotalDeductions,SalDet.RoundOffNetPay,SalDet.FullNightAmt,SalDet.DayIncentive,SalDet.Leave_Credit_Days,SalDet.OTHoursNew,SalDet.OTHoursAmtNew Order by EmpDet.ExisistingCode,MstDpt.DepartmentNm Asc";
            //    }

            //}
            //else
            //{
            query = "Select SalDet.EmpNo,EmpDet.ExistingCode as ExisistingCode,EmpDet.FirstName as EmpName,EmpDet.Designation,EmpDet.DeptName as Department,SalDet.Totalworkingdays, " +
                        " SalDet.NFh,SalDet.BasicandDA,(SalDet.BasicandDA - SalDet.ESI) as NetSalary,SalDet.FDA,SalDet.VDA,SalDet.HRA, SalDet.Advance,SalDet.Stamp,SalDet.Unioncg,(SalDet.WorkedDays + SalDet.NFh) as tot, " +
                        " SalDet.Words,SalDet.WorkedDays,SalDet.Month,SalDet.Year,SalDet.LeaveDays,SalDet.SalaryDate,SalDet.allowances1," +
                        " SalDet.allowances2,SalDet.allowances3,SalDet.allowances4,SalDet.allowances5,SalDet.Deduction1,SalDet.Weekoff,SalDet.CL,SalDet.Deduction2, " +
                        " SalDet.Deduction3,SalDet.Deduction4,SalDet.Deduction5,SalDet.Deduction5,SalDet.HomeDays,SalDet.Losspay,SalDet.RoundOffNetPay as NetPay,SalDet.TotalDeductions,SalDet.GrossEarnings,EmpDet.EmpNo as OldID,MstDpt.DeptName as DepartmentNm,EmpDet.BaseSalary as Base, " + //SM.PFS,  " +
                        " SalDet.OverTime,MstDpt.DeptName as DepartmentNm,SalDet.ProvidentFund,SalDet.ESI,SalDet.HRA,SalDet.WorkedDays,sum(SalDet.RoundOffNetPay - SalDet.NetPay) as Roundoff," +
                        " SalDet.PfSalary as PFEarnings,SalDet.HalfNightAmt,SalDet.FullNightAmt,SalDet.SpinningAmt,SalDet.DayIncentive,SalDet.ThreesidedAmt,SalDet.FullNightAmt,SalDet.Leave_Credit_Days as LeaveCredit from Employee_Mst EmpDet inner Join SalaryDetails SalDet on EmpDet.EmpNo=SalDet.EmpNo " +
                        " inner Join Department_Mst as MstDpt on MstDpt.DeptCode = EmpDet.DeptCode where " +
                        " SalDet.Month='" + ddlMonths.SelectedItem.Text + "' AND SalDet.FinancialYear='" + ddlFinance.SelectedValue + "' and EmpDet.CatName='" + Stafflabour + "' and " +
                        //" EmpDet.Ccode='" + SessionCcode + "' and EmpDet.Lcode='" + SessionLcode + "' and SalDet.WagesType='" + rbsalary.SelectedValue + "' and SalDet.FromDate = convert(datetime,'" + MyDate1 + "', 105) and SalDet.ToDate = Convert(Datetime,'" + MyDate2 + "', 105)";
                        " EmpDet.CompCode='" + SessionCcode + "' and EmpDet.LocCode='" + SessionLcode + "' and EmpDet.Wages='" + txtEmployeeType.SelectedItem.Text + "' and SalDet.FromDate = convert(datetime,'" + MyDate1 + "', 105) and SalDet.ToDate = Convert(Datetime,'" + MyDate2 + "', 105)";

            if (RdbCashBank.SelectedValue.ToString() != "0") { query = query + " and SalDet.Salarythrough='" + RdbCashBank.SelectedValue + "'"; }
            if (ddldept.SelectedValue != "0") { query = query + " and EmpDet.DeptCode='" + ddldept.SelectedValue + "'"; }

            //PF Check
            if (RdbPFNonPF.SelectedValue.ToString() != "0")
            {
                if (RdbPFNonPF.SelectedValue.ToString() == "1")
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




            if (txtDivision.Text.ToString() != "" && txtDivision.Text.ToString() != "-Select-")
            {
                query = query + " and EmpDet.Division='" + txtDivision.Text.ToString() + "'";
            }

            query = query + " group by SalDet.EmpNo,EmpDet.ExistingCode,EmpDet.FirstName,EmpDet.Designation,EmpDet.DeptName,SalDet.Totalworkingdays, " +
                    " SalDet.NFh,SalDet.BasicandDA,SalDet.FDA,SalDet.VDA,SalDet.HRA, SalDet.Advance,SalDet.Stamp,SalDet.Unioncg, " +
                    " SalDet.Words,SalDet.WorkedDays,SalDet.Month,SalDet.Year,SalDet.LeaveDays,SalDet.SalaryDate,SalDet.allowances1, " +
                    " SalDet.allowances2,SalDet.allowances3,SalDet.allowances4,SalDet.allowances5,SalDet.Deduction1,SalDet.Weekoff,SalDet.CL,SalDet.Deduction2, " +
                    " SalDet.Deduction3,SalDet.Deduction4,SalDet.Deduction5,SalDet.Deduction5,SalDet.HomeDays,SalDet.Losspay,SalDet.RoundOffNetPay,SalDet.TotalDeductions,SalDet.GrossEarnings,EmpDet.EmpNo,MstDpt.DeptName,EmpDet.BaseSalary, " + //SM.PFS,  " +
                    " SalDet.OverTime,SalDet.ProvidentFund,SalDet.ESI,SalDet.HRA,SalDet.WorkedDays,sum(SalDet.NetPay - (SalDet.GrossEarnings - SalDet.TotalDeductions)) as Roundoff, " +
                    " SalDet.PfSalary as PFEarnings,SalDet.HalfNightAmt,SalDet.FullNightAmt,SalDet.SpinningAmt,SalDet.DayIncentive,SalDet.ThreesidedAmt,SalDet.FullNightAmt,SalDet.Leave_Credit_Days " +
                    " Order by EmpDet.ExistingCode,MstDpt.DeptName Asc";

            if (txtEmployeeType.SelectedValue == "5")
            {
                query = "Select SalDet.EmpNo,MstDpt.DeptName as DepartmentNm,EmpDet.Designation,EmpDet.ExistingCode as ExisistingCode,EmpDet.FirstName as EmpName,SalDet.WorkedDays,EmpDet.Wages as EmployeeType, " +
                    " SalDet.NFh,SalDet.CL,SalDet.Weekoff,SalDet.Basic_SM as Base,SalDet.BasicandDA,(SalDet.WorkedDays + SalDet.NFh) as tot, " +
                    " SalDet.Words,SalDet.allowances1,SalDet.allowances2,SalDet.allowances3,SalDet.allowances4,SalDet.allowances5,SalDet.GrossEarnings, " +
                    " SalDet.ProvidentFund,SalDet.ESI,SalDet.Advance,SalDet.Deduction1,SalDet.Deduction2,SalDet.Deduction3,SalDet.Deduction4,SalDet.Deduction5, " +
                    " SalDet.TotalDeductions,SalDet.RoundOffNetPay as NetPay,sum(SalDet.RoundOffNetPay - SalDet.NetPay) as Roundoff,SalDet.FullNightAmt," +
                    " SalDet.DayIncentive,SalDet.Leave_Credit_Days as LeaveCredit,SalDet.OTHoursNew,SalDet.OTHoursAmtNew," +
                    " cast((cast(SalDet.Basic_SM as decimal(18,2)) / 8) as decimal(18,2)) as OTFixed from Employee_Mst EmpDet " +
                    " inner Join SalaryDetails SalDet on EmpDet.EmpNo=SalDet.EmpNo " +
                    " inner Join Department_Mst as MstDpt on MstDpt.DeptCode = EmpDet.DeptCode " +
                    //" inner Join OfficialProfile OP on OP.EmpNo=SalDet.EmpNo " +
                    //" inner Join SalaryMaster SM on SM.EmpNo=SalDet.EmpNo where " +
                    " where SalDet.Month='" + ddlMonths.SelectedItem.Text + "' AND SalDet.FinancialYear='" + ddlFinance.SelectedValue + "' and EmpDet.CatName='" + Stafflabour + "' and " +
                    " SalDet.FromDate = convert(datetime,'" + MyDate1 + "', 105) and SalDet.ToDate = Convert(Datetime,'" + MyDate2 + "', 105) and " +
                    " EmpDet.CompCode='" + SessionCcode + "' and EmpDet.LocCode='" + SessionLcode + "' and EmpDet.Wages='" + txtEmployeeType.SelectedItem.Text + "'";


                if (RdbCashBank.SelectedValue.ToString() != "0") { query = query + " and SalDet.Salarythrough='" + RdbCashBank.SelectedValue + "'"; }
                if (ddldept.SelectedValue != "0") { query = query + " and EmpDet.DeptCode='" + ddldept.SelectedValue + "'"; }

                //PF Check
                if (RdbPFNonPF.SelectedValue.ToString() != "0")
                {
                    if (RdbPFNonPF.SelectedValue.ToString() == "1")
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



                if (txtDivision.Text.ToString() != "" && txtDivision.Text.ToString() != "-Select-")
                {
                    query = query + " and EmpDet.Division='" + txtDivision.Text.ToString() + "'";
                }

                query = query + " group by SalDet.EmpNo,MstDpt.DeptName,EmpDet.Designation,EmpDet.ExistingCode,EmpDet.FirstName,SalDet.WorkedDays,EmpDet.Wages, " +
                        " SalDet.NFh,SalDet.CL,SalDet.Weekoff,SalDet.Basic_SM,SalDet.BasicandDA, " +
                        " SalDet.Words,SalDet.allowances1,SalDet.allowances2,SalDet.allowances3,SalDet.allowances4,SalDet.allowances5,SalDet.GrossEarnings, " +
                        " SalDet.ProvidentFund,SalDet.ESI,SalDet.Advance,SalDet.Deduction1,SalDet.Deduction2,SalDet.Deduction3,SalDet.Deduction4,SalDet.Deduction5, " +
                        " SalDet.TotalDeductions,SalDet.RoundOffNetPay,SalDet.FullNightAmt,SalDet.DayIncentive,SalDet.Leave_Credit_Days,SalDet.OTHoursNew,SalDet.OTHoursAmtNew Order by EmpDet.ExistingCode,MstDpt.DeptName Asc";
            }

            //}
            DataTable dt_1 = new DataTable();
            dt_1 = objdata.RptEmployeeMultipleDetails(query);


            //SqlCommand cmd = new SqlCommand(query, con);
            //DataTable dt_1 = new DataTable();
            //SqlDataAdapter sda = new SqlDataAdapter(cmd);
            ////DataSet ds1 = new DataSet();
            //con.Open();
            //sda.Fill(dt_1);
            //con.Close();

            //Leave Credit Update
            for (int k = 0; k < dt_1.Rows.Count; k++)
            {
                //string EmpNo_LC = "";

                //DataTable LC_DT = new DataTable();
                //EmpNo_LC = dt_1.Rows[k]["EmpNo"].ToString();
                //query = "Select * from SalaryDetails where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' And EmpNo='" + EmpNo_LC + "' And FinancialYear='" + ddlFinance.SelectedValue + "' And Month='" + + "'";
                //LC_DT = objdata.RptEmployeeMultipleDetails(query);
                //if (LC_DT.Rows.Count != 0)
                //{
                //    dt_1.Rows[k]["LeaveCredit"] = LC_DT.Rows[0]["LeaveCredit"].ToString();
                //}
                //else
                //{
                //    dt_1.Rows[k]["LeaveCredit"] = "0";
                //}

                //NetPayGrandTotal
                NetPay_Grand_Total = (Convert.ToDecimal(NetPay_Grand_Total) + Convert.ToDecimal(dt_1.Rows[k]["NetPay"].ToString())).ToString();
            }
            Decimal NetGrTot = Convert.ToDecimal(NetPay_Grand_Total.ToString());
            NetPay_Grand_Total_Words = NumerictoNumber(Convert.ToInt32(NetGrTot), isUK).ToString() + " " + "Only";

            if (txtEmployeeType.SelectedValue == "1" || txtEmployeeType.SelectedValue == "6")
            {
                GVStaff.DataSource = dt_1;
                GVStaff.DataBind();
            }
            else if (txtEmployeeType.SelectedValue == "2")
            {
                GVSub_Staff.DataSource = dt_1;
                GVSub_Staff.DataBind();
            }
            else if (txtEmployeeType.SelectedValue == "3")
            {
                GVRegular.DataSource = dt_1;
                GVRegular.DataBind();
            }
            else if (txtEmployeeType.SelectedValue == "4")
            {
                GVHostel.DataSource = dt_1;
                GVHostel.DataBind();
            }
            else if (txtEmployeeType.SelectedValue == "5")
            {
                GVCivil.DataSource = dt_1;
                GVCivil.DataBind();
            }
            else
            {
                gvSalary.DataSource = dt_1;
                gvSalary.DataBind();
            }
            //if (txtEmployeeType.SelectedValue == "4")
            //{
            //    foreach (GridViewRow gvsal in GVHostel.Rows)
            //    {
            //        Label lbl_EmpNo = (Label)gvsal.FindControl("lblEmpNo");
            //        Label lbl_OTHours = (Label)gvsal.FindControl("lblOThours");
            //        string qry_ot = "";
            //        if (rbsalary.SelectedValue == "2")
            //        {
            //            qry_ot = "Select NoHrs from OverTime where EmpNo='" + lbl_EmpNo.Text.Trim() + "' and Lcode='" + SessionLcode + "' and Ccode='" + SessionCcode + "' and Month='" + ddlMonths.SelectedValue + "' and Financialyr='" + ddlFinance.SelectedValue + "'";
            //        }
            //        else
            //        {
            //            qry_ot = "Select NoHrs from OverTime where EmpNo='" + lbl_EmpNo.Text.Trim() + "' and Lcode='" + SessionLcode + "' and Ccode='" + SessionCcode + "' and Month='" + ddlMonths.SelectedValue + "' and Financialyr='" + ddlFinance.SelectedValue + "'" +
            //                            " and convert(Datetime, FromDate, 105)=convert(Datetime,'" + MyDate1 + "', 105) and convert(Datetime, ToDate, 105)=convert(datetime,'" + MyDate2 + "', 105)";

            //        }
            //        SqlCommand cmd_ot = new SqlCommand(qry_ot, con);
            //        con.Open();
            //        string val_ot = Convert.ToString(cmd_ot.ExecuteScalar());
            //        con.Close();
            //        if (val_ot.Trim() == "")
            //        {
            //            lbl_OTHours.Text = "0";
            //        }
            //        else
            //        {
            //            lbl_OTHours.Text = val_ot;
            //        }
            //    }
            //}
            string attachment = "attachment;filename=Payslip.xls";
            Response.ClearContent();
            Response.AddHeader("content-disposition", attachment);
            Response.ContentType = "application/ms-excel";
            DataTable dt = new DataTable();
            query = "Select Cname,Location,Address1,Address2,Location,Pincode from AdminRights where Ccode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
            dt = objdata.RptEmployeeMultipleDetails(query);
            if (dt.Rows.Count > 0)
            {
                CmpName = dt.Rows[0]["Cname"].ToString();
                Cmpaddress = (dt.Rows[0]["Address1"].ToString() + ", " + dt.Rows[0]["Address2"].ToString() + "-" + dt.Rows[0]["Pincode"].ToString());
            }
            NetBase = "0";
            NetFDA = "0";
            NetVDA = "0";
            Nettotal = "0";
            NetPFEarnings = "0";
            NetPF = "0";
            NetESI = "0";
            NetUnion = "0";
            NetAdvance = "0";
            NetAll1 = "0";
            NetAll2 = "0";
            NetAll3 = "0";
            NetAll4 = "0";
            NetDed1 = "0";
            NetDed2 = "0";
            NetDed3 = "0";
            NetDed4 = "0";
            NetAll5 = "0";
            NetDed5 = "0";
            NetLOP = "0";
            NetStamp = "0";
            NetTotalDeduction = "0";
            NetOT = "0";
            NetAmt = "0";
            Network = "0";
            totCL = "0";
            totNFh = "0";
            totweekoff = "0";
            Roundoff = "0";
            Fixedsal = "0";
            FixedOT = "0";
            Tot_OThr = "0";
            //HomeDays = "0";
            //Halfnight = "0";
            //FullNight = "0";
            //Spinning = "0";
            //DayIncentive = "0";
            //ThreeSided = "0";
            //totwork = "0";

            StringWriter stw = new StringWriter();
            HtmlTextWriter htextw = new HtmlTextWriter(stw);

            if (txtEmployeeType.SelectedValue == "1" || txtEmployeeType.SelectedValue == "6")
            {
                GVStaff.RenderControl(htextw);
            }
            else if (txtEmployeeType.SelectedValue == "2")
            {
                GVSub_Staff.RenderControl(htextw);
            }
            else if (txtEmployeeType.SelectedValue == "3")
            {
                GVRegular.RenderControl(htextw);
            }
            else if (txtEmployeeType.SelectedValue == "4")
            {
                GVHostel.RenderControl(htextw);
            }
            else if (txtEmployeeType.SelectedValue == "5")
            {
                GVCivil.RenderControl(htextw);
            }
            else
            {
                gvSalary.RenderControl(htextw);
            }

            Response.Write("<table>");
            Response.Write("<tr align='Center'>");
            Response.Write("<td colspan='19'>");
            Response.Write("" + CmpName + " - PAYSLIP REPORT");
            Response.Write("</td>");
            Response.Write("</tr>");
            Response.Write("<tr align='Center'>");
            Response.Write("<td colspan='19'>");
            Response.Write("" + SessionLcode + "");
            Response.Write("</td>");
            Response.Write("</tr>");
            Response.Write("<tr align='Center'>");
            Response.Write("<td colspan='19'>");
            Response.Write("" + Cmpaddress + "");
            Response.Write("</td>");
            Response.Write("</tr>");
            string Salary_Head = "";
            //Salary Head
            if (txtEmployeeType.SelectedValue == "1" || txtEmployeeType.SelectedValue == "2" || txtEmployeeType.SelectedValue == "6")
            {
                Salary_Head = "SALARY FOR THE MONTH OF " + ddlMonths.SelectedValue.ToUpper() + " - " + YR;
            }
            if (txtEmployeeType.SelectedValue == "3")
            {
                Salary_Head = "WAGES WORKERS CHECK REPORT FOR THE MONTH OF " + ddlMonths.SelectedValue.ToUpper() + " - " + YR;
            }
            if (txtEmployeeType.SelectedValue == "4")
            {
                Salary_Head = "WAGES / CASUAL WORKERS CHECK REPORT FOR THE MONTH OF " + ddlMonths.SelectedValue.ToUpper() + " - " + YR;
            }
            if (txtEmployeeType.SelectedValue == "5")
            {
                Salary_Head = "WAGES WORKERS CHECK REPORT FOR THE MONTH OF " + txtfrom.Text + " - " + txtTo.Text;
            }


            //if (rbsalary.SelectedValue == "2")
            //{
            //    Response.Write("<tr align='Center'>");
            //    Response.Write("<td colspan='19'>");
            //    //Response.Write("Salary Month of " + ddlMonths.SelectedValue + " - " + YR);
            //    Response.Write(Salary_Head);
            //    Response.Write("</td>");
            //    Response.Write("</tr>");
            //}
            //else
            //{
            Response.Write("<tr align='Center'>");
            Response.Write("<td colspan='19'>");
            //Response.Write("Salary Month of " + txtfrom.Text + " - " + txtTo.Text);
            Response.Write(Salary_Head);
            Response.Write("</td>");
            Response.Write("</tr>");
            //}
            Response.Write("</table>");

            //gvSalary.RenderControl(htextw);
            //Response.Write("Contract Details");
            Response.Write(stw.ToString());

            Response.Write("<table border='1'>");
            Response.Write("<tr Font-Bold='true'>");
            Response.Write("<td font-Bold='true' align='right' colspan='5'>");
            Response.Write("Grand Total");
            Response.Write("</td>");

            Int32 Grand_Tot_End;

            if (txtEmployeeType.SelectedValue == "1" || txtEmployeeType.SelectedValue == "6")
            {
                Grand_Tot_End = GVStaff.Rows.Count + 5;
            }
            else if (txtEmployeeType.SelectedValue == "2")
            {
                Grand_Tot_End = GVSub_Staff.Rows.Count + 5;
            }
            else if (txtEmployeeType.SelectedValue == "3")
            {
                Grand_Tot_End = GVRegular.Rows.Count + 5;
            }
            else if (txtEmployeeType.SelectedValue == "4")
            {
                Grand_Tot_End = GVHostel.Rows.Count + 5;
            }
            else if (txtEmployeeType.SelectedValue == "5")
            {
                Grand_Tot_End = GVCivil.Rows.Count + 5;
            }
            else
            {
                Grand_Tot_End = gvSalary.Rows.Count + 5;
            }

            Response.Write("<td>=sum(F6:F" + Grand_Tot_End.ToString() + ")</td>");
            Response.Write("<td>=sum(G6:G" + Grand_Tot_End.ToString() + ")</td>");
            Response.Write("<td>=sum(H6:H" + Grand_Tot_End.ToString() + ")</td>");
            Response.Write("<td>=sum(I6:I" + Grand_Tot_End.ToString() + ")</td>");
            Response.Write("<td>=sum(J6:J" + Grand_Tot_End.ToString() + ")</td>");
            Response.Write("<td>=sum(K6:K" + Grand_Tot_End.ToString() + ")</td>");
            Response.Write("<td>=sum(L6:L" + Grand_Tot_End.ToString() + ")</td>");
            Response.Write("<td>=sum(M6:M" + Grand_Tot_End.ToString() + ")</td>");
            Response.Write("<td>=sum(N6:N" + Grand_Tot_End.ToString() + ")</td>");
            Response.Write("<td>=sum(O6:O" + Grand_Tot_End.ToString() + ")</td>");
            Response.Write("<td>=sum(P6:P" + Grand_Tot_End.ToString() + ")</td>");
            Response.Write("<td>=sum(Q6:Q" + Grand_Tot_End.ToString() + ")</td>");
            Response.Write("<td>=sum(R6:R" + Grand_Tot_End.ToString() + ")</td>");
            Response.Write("<td>=sum(S6:S" + Grand_Tot_End.ToString() + ")</td>");
            Response.Write("<td>=sum(T6:T" + Grand_Tot_End.ToString() + ")</td>");
            Response.Write("<td>=sum(U6:U" + Grand_Tot_End.ToString() + ")</td>");
            Response.Write("<td>=sum(V6:V" + Grand_Tot_End.ToString() + ")</td>");
            Response.Write("<td>=sum(W6:W" + Grand_Tot_End.ToString() + ")</td>");
            Response.Write("<td>=sum(X6:X" + Grand_Tot_End.ToString() + ")</td>");
            Response.Write("<td>=sum(Y6:Y" + Grand_Tot_End.ToString() + ")</td>");
            Response.Write("<td>=sum(Z6:Z" + Grand_Tot_End.ToString() + ")</td>");
            Response.Write("<td>=sum(AA6:AA" + Grand_Tot_End.ToString() + ")</td>");
            Response.Write("<td>=sum(AB6:AB" + Grand_Tot_End.ToString() + ")</td>");
            if (txtEmployeeType.SelectedValue != "5")
            {
                Response.Write("<td>=sum(AC6:AC" + Grand_Tot_End.ToString() + ")</td>");
                Response.Write("<td>=sum(AD6:AD" + Grand_Tot_End.ToString() + ")</td>");
                Response.Write("<td>=sum(AE6:AE" + Grand_Tot_End.ToString() + ")</td>");
                Response.Write("<td>=sum(AF6:AF" + Grand_Tot_End.ToString() + ")</td>");
                Response.Write("<td>=sum(AG6:AG" + Grand_Tot_End.ToString() + ")</td>");
                Response.Write("<td>=sum(AH6:AH" + Grand_Tot_End.ToString() + ")</td>");
            }
            if (txtEmployeeType.SelectedValue == "3")
            {

                Response.Write("<td>=sum(AI6:AI" + Grand_Tot_End.ToString() + ")</td>");
                Response.Write("<td>=sum(AJ6:AJ" + Grand_Tot_End.ToString() + ")</td>");
                Response.Write("<td>=sum(AK6:AK" + Grand_Tot_End.ToString() + ")</td>");
            }
            if (txtEmployeeType.SelectedValue == "1" || txtEmployeeType.SelectedValue == "6")
            {

                Response.Write("<td>=sum(AI6:AI" + Grand_Tot_End.ToString() + ")</td>");
                Response.Write("<td>=sum(AJ6:AJ" + Grand_Tot_End.ToString() + ")</td>");
                Response.Write("<td>=sum(AK6:AK" + Grand_Tot_End.ToString() + ")</td>");
                Response.Write("<td>=sum(AL6:AL" + Grand_Tot_End.ToString() + ")</td>");

            }
            if (txtEmployeeType.SelectedValue == "2")
            {

                Response.Write("<td>=sum(AI6:AI" + Grand_Tot_End.ToString() + ")</td>");
                Response.Write("<td>=sum(AJ6:AJ" + Grand_Tot_End.ToString() + ")</td>");
                Response.Write("<td>=sum(AK6:AK" + Grand_Tot_End.ToString() + ")</td>");
                Response.Write("<td>=sum(AL6:AL" + Grand_Tot_End.ToString() + ")</td>");
                Response.Write("<td>=sum(AM6:AM" + Grand_Tot_End.ToString() + ")</td>");
            }
            if (txtEmployeeType.SelectedValue == "4")
            {

                Response.Write("<td>=sum(AI6:AI" + Grand_Tot_End.ToString() + ")</td>");
                Response.Write("<td>=sum(AJ6:AJ" + Grand_Tot_End.ToString() + ")</td>");
                //Response.Write("<td>=sum(AJ6:AJ" + Grand_Tot_End.ToString() + ")</td>");
            }
            Response.Write("</tr></table>");

            //NetPay Grand Total In Words Add
            Response.Write("<table style='font-weight:bold;'><tr><td></td></tr>");
            Response.Write("<tr style='font-weight:bold;'>");
            Response.Write("<td></td><td colspan='11' align='left'>Rupess : " + NetPay_Grand_Total_Words + "</td>");
            Response.Write("</tr>");
            Response.Write("<tr><td></td></tr>");
            Response.Write("<tr><td></td></tr>");

            //Management Sign Area
            Response.Write("<tr style='font-weight:bold;'>");

            Response.Write("<td colspan='3' align='center'>PREPARED BY</td>");
            Response.Write("<td colspan='3' align='center'>CHECKED BY</td>");
            Response.Write("<td colspan='3' align='center'>AM</td>");
            Response.Write("<td colspan='3' align='center'>HRM</td>");
            Response.Write("<td colspan='3' align='center'>UNIT HEAD</td>");
            Response.Write("<td colspan='3' align='center'>GM</td>");
            Response.Write("<td colspan='3' align='center'>CGM</td>");
            Response.Write("<td colspan='3' align='center'>VP</td>");

            Response.Write("</tr>");
            Response.Write("</table>");


            Response.End();
            Response.Clear();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Downloaded Successfully');", true);
        }
    }

    public string NumerictoNumber(int Number, bool isUK)
    {
        if (Number == 0)
            return "Zero";

        string and = isUK ? "and " : "";
        if (Number == -2147483648)
            return "Minus Two Billion One Hundred " + and +
        "Forty Seven Million Four Hundred " + and + "Eighty Three Thousand " +
        "Six Hundred " + and + "Forty Eight";

        int[] num = new int[4];
        int first = 0;
        int u, h, t = 0;
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        if (Number < 0)
        {
            sb.Append("Minus");
            Number = -Number;
        }

        string[] words0 = { "", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine" };
        string[] words1 = { "Ten ", "Eleven ", "Twelve ", "Thirteen ", "Fourteen ", "Fifteen ", "Sixteen ", "Seventeen ", "Eighteen ", "Nineteen " };
        string[] words2 = { "Twenty ", "Thirty ", "Forty ", "Fifty ", "Sixty ", "Seventy ", "Eighty ", "Ninety " };
        string[] words3 = { "Thousand ", "Lak", "Crore", "Million ", "Billion " };
        num[0] = Number % 1000;
        num[1] = Number / 1000;
        num[2] = Number / 1000000;
        num[1] = num[1] - 1000 * num[2];  // thousands
        num[2] = num[2] - 100 * num[3];//laks
        num[3] = Number / 10000000;     // billions
        num[2] = num[2] - 1000 * num[3];  // millions

        for (int i = 3; i > 0; i--)
        {
            if (num[i] != 0)
            {
                first = i;
                break;
            }
        }
        for (int i = first; i >= 0; i--)
        {
            if (num[i] == 0) continue;
            u = num[i] % 10;
            t = num[i] / 10;
            h = num[i] / 100;
            t = t - 10 * h;

            if (h > 0)
                sb.Append(words0[h] + " Hundred ");
            if (u > 0 || t > 0)
            {
                if (h > 0 || i < first)
                    sb.Append(and);

                if (t == 0)
                    sb.Append(words0[u]);
                else if (t == 1)
                    sb.Append(words1[u]);
                else
                    sb.Append(words2[t - 2] + words0[u]);

            }

            if (i != 0)
                sb.Append(words3[i - 1]);

        }

        return sb.ToString().TrimEnd();



    }
    protected void gvSalary_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void btnBankSalary_Click(object sender, EventArgs e)
    {
        if (RdpBankType.SelectedValue == "OWN" || RdpBankType.SelectedValue == "ALL")
        {
            Bank_Salary_OWN_Bank();
        }
        else
        {
            Bank_Salary_Other_Bank();
        }
    }

    private void Bank_Salary_Other_Bank()
    {
        bool ErrFlag = false;

        if (!ErrFlag)
        {
            string CmpName = "";
            string Cmpaddress = "";
            int YR = 0;
            string query = "";
            if (ddlMonths.SelectedItem.Text == "January")
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
                YR = YR + 1;
            }
            else if (ddlMonths.SelectedItem.Text == "February")
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
                YR = YR + 1;
            }
            else if (ddlMonths.SelectedItem.Text == "March")
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
                YR = YR + 1;
            }
            else
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
            }
            Stafflabour = "";
            if (ddlcategory.SelectedValue == "STAFF")
            {
                Stafflabour = "STAFF";
            }
            else if (ddlcategory.SelectedValue == "LABOUR")
            {
                Stafflabour = "LABOUR";
            }

            Emp_ESI_Code = "";//ddESI.SelectedValue.ToString();

            if (Emp_ESI_Code == "--Select--") { Emp_ESI_Code = ""; }
            string PFTypeGet = RdbPFNonPF.SelectedValue.ToString();
            string Left_Employee = ""; //ChkLeft.SelectedValue.ToString();

            if (ChkLeft.Checked == true)
            {
                Left_Employee = "1";
            }
            else
            {
                Left_Employee = "0";
            }

            string Left_Date = "";
            Left_Date = txtLeftDate.Text.ToString();

            query = "Select SalDet.EmpNo,EmpDet.FirstName as EmpName,('`' + EmpDet.AccountNo) as AccountNo,EmpDet.DeptName as Department,EmpDet.ExistingCode as ExisistingCode, " +
                     " EmpDet.BankName,EmpDet.BranchCode,EmpDet.IFSC_Code,SalDet.RoundOffNetPay_IF," +
                        //" SalDet.BasicandDA,(SalDet.BasicandDA - SalDet.ESI) as NetSalary, " +
                        " Round((Sum(cast(SalDet.BasicAndDANew as decimal(18,2)) + cast(SalDet.BasicHRA as decimal(18,2)) + " +
                        " cast(SalDet.ConvAllow as decimal(18,2)) + cast(SalDet.EduAllow as decimal(18,2)) +  " +
                        " cast(SalDet.MediAllow as decimal(18,2)) + cast(SalDet.BasicRAI as decimal(18,2)) + " +

                        " isnull(cast(SalDet.Basic_Spl_Allowance as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Uniform as decimal(18,2)),0) + " +
                        " isnull(cast(SalDet.Basic_Vehicle_Maintenance as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Communication as decimal(18,2)),0) + " +
                        " isnull(cast(SalDet.Basic_Journ_Perid_Paper as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Incentives as decimal(18,2)),0) + ";
            if (txtEmployeeType.SelectedValue == "1" || txtEmployeeType.SelectedValue == "7" || txtEmployeeType.SelectedValue == "6")
            {
                query = query + " cast(SalDet.WashingAllow as decimal(18,2)) + (0 * (cast(SalDet.Basic_SM as decimal(18,2))))) - (Sum(SalDet.TotalDeductions))),0) as NetSalary,";
            }
            //else if (txtEmployeeType.SelectedValue == "3")
            //{
            //    query = query + " cast(SalDet.WashingAllow as decimal(18,2)) + (AD.NFH_Work_Days_Statutory * (cast(SalDet.Basic_SM as decimal(18,2))))) - (Sum(SalDet.TotalDeductions)-Sum(SalDet.Deduction3))),0) as NetSalary,";
            //}
            //else if (txtEmployeeType.SelectedValue == "4")
            //{
            //    query = query + " cast(SalDet.WashingAllow as decimal(18,2)) + (AD.NFH_Work_Days_Statutory * (cast(SalDet.Basic_SM as decimal(18,2))))) - (Sum(SalDet.TotalDeductions)-Sum(SalDet.Deduction1))),0) as NetSalary,";
            //}
            else if (txtEmployeeType.SelectedValue == "3" || txtEmployeeType.SelectedValue == "4")
            {
                query = query + " cast(SalDet.allowances1 as decimal(18,2)) + cast(SalDet.allowances2 as decimal(18,2)) + cast(SalDet.allowances3 as decimal(18,2)) + ";
                query = query + " cast(SalDet.DayIncentive as decimal(18,2)) + cast(SalDet.ThreesidedAmt as decimal(18,2)) + cast(SalDet.WashingAllow as decimal(18,2)) + (AD.NFH_Work_Days_Statutory * (cast(SalDet.Basic_SM as decimal(18,2))))) - (Sum(SalDet.Total_Deduction_IF))),0) as NetSalary,";
            }
            else
            {
                query = query + " cast(SalDet.WashingAllow as decimal(18,2)) + (AD.NFH_Work_Days_Statutory * (cast(SalDet.Basic_SM as decimal(18,2))))) - (Sum(SalDet.TotalDeductions))),0) as NetSalary,";
            }

            query = query + " SalDet.BasicandDA,((SalDet.NetPay)-(SalDet.ThreesidedAmt + SalDet.OTHoursAmtNew)) as NetSalary_Dummy,SalDet.RoundOffNetPay as NetSalaryOLD, " +
                        " SalDet.Words,SalDet.WorkedDays,SalDet.Month,SalDet.Year,SalDet.SalaryDate," +
                        " SalDet.NetPay,MstDpt.DeptName,SalDet.ESI from Employee_Mst EmpDet" +
                        " inner Join SalaryDetails SalDet on EmpDet.ExistingCode COLLATE DATABASE_DEFAULT = SalDet.ExisistingCode COLLATE DATABASE_DEFAULT And EmpDet.LocCode COLLATE DATABASE_DEFAULT = SalDet.Lcode COLLATE DATABASE_DEFAULT " +
                        " inner Join AttenanceDetails AD on EmpDet.ExistingCode COLLATE DATABASE_DEFAULT = AD.ExistingCode COLLATE DATABASE_DEFAULT And EmpDet.LocCode COLLATE DATABASE_DEFAULT = AD.Lcode COLLATE DATABASE_DEFAULT " +
                        " inner Join Department_Mst as MstDpt on MstDpt.DeptCode = EmpDet.DeptCode" +
                        " inner Join MstBank_New as MstBank on MstBank.BankName = EmpDet.BankName" +
                        //" inner Join OfficialProfile OP on OP.EmpNo=SalDet.EmpNo where " +
                        " where SalDet.Month='" + ddlMonths.SelectedItem.Text + "' AND SalDet.FinancialYear='" + ddlFinance.SelectedValue + "'" +
                        " And EmpDet.Salary_Through='2'" +
                        " And AD.Months='" + ddlMonths.SelectedItem.Text + "' AND AD.FinancialYear='" + ddlFinance.SelectedValue + "'";
            query = query + " And MstBank.BankType='Other Bank'";
            if (Stafflabour != "") { query = query + " and EmpDet.CatName='" + Stafflabour + "'"; }
            if (ddldept.SelectedValue != "0" && ddldept.SelectedValue != "") { query = query + " and EmpDet.DeptCode='" + ddldept.SelectedValue + "'"; }
            if (txtEmployeeType.SelectedValue != "0" && txtEmployeeType.SelectedValue != "") { query = query + " and EmpDet.Wages='" + txtEmployeeType.SelectedItem.Text + "'"; }

            //Activate Employee Check
            if (Left_Employee == "1") { query = query + " and EmpDet.IsActive='No' and Month(convert(datetime,EmpDet.DOR,105))=Month(convert(datetime,'" + Left_Date + "', 105)) And Year(convert(datetime,EmpDet.DOR,105))=Year(convert(datetime,'" + Left_Date + "', 105))"; }
            //if (Left_Employee == "2") { query = query + " and EmpDet.ActivateMode='N'"; }
            else
            {
                //if (Left_Date != "") { query = query + " and ED.deactivedate > convert(datetime,'" + Left_Date + "', 105)"; }
                if (Left_Date != "") { query = query + " and (convert(datetime,EmpDet.DOR,105) > convert(datetime,'" + Left_Date + "', 105) Or EmpDet.IsActive='Yes')"; }
            }


            if (SessionUserType == "2")
            {
                //PF Employee
                query = query + " and (EmpDet.Eligible_PF='1')";
            }
            else
            {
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
            }

            if (txtDivision.Text.ToString() != "" && txtDivision.Text.ToString() != "-Select-")
            {
                query = query + " and EmpDet.Division='" + txtDivision.Text.ToString() + "'";
            }

            if (txtBankName.SelectedValue != "-Select-")
            {
                query = query + " and EmpDet.BankName='" + txtBankName.SelectedValue.ToString() + "'";
            }

            //query = query + "and SalDet.FromDate = convert(datetime,'" + MyDate1 + "', 105) and SalDet.ToDate = Convert(Datetime,'" + MyDate2 + "', 105)";
            query = query + " and EmpDet.CompCode='" + SessionCcode + "' and EmpDet.LocCode='" + SessionLcode + "'" +
            " and SalDet.Ccode='" + SessionCcode + "' and SalDet.Lcode='" + SessionLcode + "'" +
            " and AD.Ccode='" + SessionCcode + "' and AD.Lcode='" + SessionLcode + "'" +
                    //" and SalDet.WagesType='" + rbsalary.SelectedValue + "' and SalDet.Salarythrough='2'" +
                    //Check here
                    //" and SalDet.Salarythrough='2'" +
                    " group by SalDet.EmpNo,EmpDet.FirstName,EmpDet.AccountNo,EmpDet.DeptName,EmpDet.ExistingCode,EmpDet.BankName,EmpDet.BranchCode,EmpDet.IFSC_Code,SalDet.RoundOffNetPay_IF," +
                    " SalDet.BasicandDA,SalDet.ThreesidedAmt,SalDet.OTHoursAmtNew,SalDet.RoundOffNetPay,SalDet.Words,SalDet.WorkedDays,SalDet.Month,SalDet.Year,SalDet.SalaryDate," +
                    " SalDet.NetPay,MstDpt.DeptName,SalDet.ESI Order by EmpDet.ExistingCode Asc";
            //}
            DataTable dt_1 = new DataTable();
            dt_1 = objdata.RptEmployeeMultipleDetails(query);


            string attachment = "attachment;filename=BankSalaryDetails.xls";
            Response.ClearContent();
            Response.AddHeader("content-disposition", attachment);
            Response.ContentType = "application/ms-excel";
            DataTable dt = new DataTable();
            query = "Select Cname,Location,Address1,Address2,Location,Pincode from AdminRights where Ccode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
            dt = objdata.RptEmployeeMultipleDetails(query);
            //dt = objdata.Company_retrive(SessionCcode, SessionLcode);
            if (dt.Rows.Count > 0)
            {
                CmpName = dt.Rows[0]["Cname"].ToString();
                Cmpaddress = (dt.Rows[0]["Address1"].ToString() + ", " + dt.Rows[0]["Address2"].ToString() + ", " + dt.Rows[0]["Location"].ToString() + "-" + dt.Rows[0]["Pincode"].ToString());
            }

            StringWriter stw = new StringWriter();
            HtmlTextWriter htextw = new HtmlTextWriter(stw);
            //BankSalaryGridView.RenderControl(htextw);
            Response.Write("<table>");
            Response.Write("<tr align='Center'>");
            Response.Write("<td colspan='7' style='font-size:16.0pt;font-weight:bold;text-decoration:underline;''>");
            Response.Write("Naveen Cotton Mill ( P ) Ltd. - " + SessionLcode);
            Response.Write("</td>");
            Response.Write("</tr>");
            Response.Write("<tr>");
            Response.Write("<td colspan='2' style='font-size:13.0pt;font-weight:bold;text-decoration:underline;''>");
            Response.Write("Cheque No : </td>");
            Response.Write("<td colspan='2' style='font-size:13.0pt;font-weight:bold;text-decoration:underline;''>");
            Response.Write("Date : </td>");
            Response.Write("<td colspan='3' style='font-size:13.0pt;font-weight:bold;text-decoration:underline;''>");
            Response.Write("</td>");
            Response.Write("</tr>");
            Response.Write("</table>");

            //Heading Fixed
            Response.Write("<table border='1'><tr style='font-size:12.0pt;font-weight:bold;'>");
            Response.Write("<td>IFSC CODE</td><td>Credit Amount</td><td>BENEFICIARY AC NO</td>");
            Response.Write("<td>BENFICIARY NAME</td><td>BENEFICIARY ADDRESS</td><td>NEFT Charges</td>");
            Response.Write("<td>Wages Amount</td>");
            Response.Write("</tr></table>");

            //Data Fill in FOR LOOP
            Response.Write("<table border='1'>");
            for (int i = 0; i < dt_1.Rows.Count; i++)
            {
                //Get RTGS Charges Details
                string Min_Amount = "0";
                string Below_Rate = "0";
                string Above_Rate = "0";
                string Final_Credit_Amt = "0";
                string Rate_Final = "0";
                query = "Select * from MstBank_New where BankName='" + dt_1.Rows[i]["BankName"].ToString() + "' And BankType='Other Bank'";
                DataTable DT_RTGS = new DataTable();
                DT_RTGS = objdata.RptEmployeeMultipleDetails(query);
                if (DT_RTGS.Rows.Count != 0)
                {
                    Min_Amount = DT_RTGS.Rows[0]["Min_Amt"].ToString();
                    Below_Rate = DT_RTGS.Rows[0]["Below_Rate"].ToString(); ;
                    Above_Rate = DT_RTGS.Rows[0]["Above_Rate"].ToString(); ;
                }
                //SalDet.RoundOffNetPay_IF
                if (Convert.ToDecimal(dt_1.Rows[i]["NetSalary"].ToString()) <= Convert.ToDecimal(Min_Amount))
                //if (Convert.ToDecimal(dt_1.Rows[i]["RoundOffNetPay_IF"].ToString()) <= Convert.ToDecimal(Min_Amount))
                {
                    Rate_Final = Below_Rate;
                }
                else
                {
                    Rate_Final = Above_Rate;
                }
                Final_Credit_Amt = (Convert.ToDecimal(dt_1.Rows[i]["NetSalary"].ToString()) - Convert.ToDecimal(Rate_Final)).ToString();
                //Final_Credit_Amt = (Convert.ToDecimal(dt_1.Rows[i]["RoundOffNetPay_IF"].ToString()) - Convert.ToDecimal(Rate_Final)).ToString();

                Response.Write("<tr>");
                Response.Write("<td>" + dt_1.Rows[i]["IFSC_Code"].ToString() + "</td>");
                Response.Write("<td>" + Final_Credit_Amt + "</td>");
                Response.Write("<td>" + dt_1.Rows[i]["AccountNo"].ToString() + "</td>");
                Response.Write("<td>" + dt_1.Rows[i]["EmpName"].ToString() + "</td>");
                Response.Write("<td>" + dt_1.Rows[i]["BankName"].ToString() + "</td>");
                Response.Write("<td>" + Rate_Final + "</td>");
                //Response.Write("<td>" + dt_1.Rows[i]["NetSalary"].ToString() + "</td>");
                Response.Write("<td>" + dt_1.Rows[i]["RoundOffNetPay_IF"].ToString() + "</td>");
                Response.Write("</tr>");
            }
            Response.Write("</table>");

            //Get Row Count
            string bank_row_count = "";
            bank_row_count = (Convert.ToDecimal(3) + Convert.ToDecimal(dt_1.Rows.Count)).ToString();

            if (dt_1.Rows.Count.ToString() != "0")
            {
                Response.Write("<table>");
                Response.Write("<tr style='font-size:12.0pt;font-weight:bold;'>");
                Response.Write("<td></td>");
                Response.Write("<td>=sum(B4:B" + bank_row_count.ToString() + ")</td>");
                Response.Write("<td></td>");
                Response.Write("<td></td>");
                Response.Write("<td></td>");
                Response.Write("<td>=sum(F4:F" + bank_row_count.ToString() + ")</td>");
                Response.Write("<td>=sum(G4:G" + bank_row_count.ToString() + ")</td>");
                Response.Write("</tr></table>");
            }
            Response.End();
            Response.Clear();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Downloaded Successfully');", true);
        }
    }

    private void Bank_Salary_OWN_Bank()
    {
        bool ErrFlag = false;

        if (!ErrFlag)
        {
            string CmpName = "";
            string Cmpaddress = "";
            int YR = 0;
            string query = "";
            if (ddlMonths.SelectedItem.Text == "January")
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
                YR = YR + 1;
            }
            else if (ddlMonths.SelectedItem.Text == "February")
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
                YR = YR + 1;
            }
            else if (ddlMonths.SelectedItem.Text == "March")
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
                YR = YR + 1;
            }
            else
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
            }
            Stafflabour = "";
            if (ddlcategory.SelectedValue == "STAFF")
            {
                Stafflabour = "STAFF";
            }
            else if (ddlcategory.SelectedValue == "LABOUR")
            {
                Stafflabour = "LABOUR";
            }

            Emp_ESI_Code = "";//ddESI.SelectedValue.ToString();

            if (Emp_ESI_Code == "--Select--") { Emp_ESI_Code = ""; }
            string PFTypeGet = RdbPFNonPF.SelectedValue.ToString();
            string Left_Employee = ""; //ChkLeft.SelectedValue.ToString();

            if (ChkLeft.Checked == true)
            {
                Left_Employee = "1";
            }
            else
            {
                Left_Employee = "0";
            }






            string Left_Date = "";
            Left_Date = txtLeftDate.Text.ToString();
            //if (rbsalary.SelectedValue == "2" || SessionUserType == "2")
            //{
            //    if (SessionUserType == "2") { rbsalary.SelectedValue = "2"; }
            //    query = "Select SalDet.EmpNo,EmpDet.EmpName,OP.BankACCNo as AccountNo,EmpDet.Department,EmpDet.ExisistingCode,";
            //    if (Stafflabour == "S")
            //    {
            //        query = query + " Round((Sum(cast(SalDet.BasicAndDANew as decimal(18,2)) + cast(SalDet.BasicHRA as decimal(18,2)) + ";
            //        query = query + " cast(SalDet.ConvAllow as decimal(18,2)) + cast(SalDet.EduAllow as decimal(18,2)) +  ";
            //        query = query + " cast(SalDet.MediAllow as decimal(18,2)) + cast(SalDet.BasicRAI as decimal(18,2)) + ";

            //        query = query + " isnull(cast(SalDet.Basic_Spl_Allowance as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Uniform as decimal(18,2)),0) + ";
            //        query = query + " isnull(cast(SalDet.Basic_Vehicle_Maintenance as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Communication as decimal(18,2)),0) + ";
            //        query = query + " isnull(cast(SalDet.Basic_Journ_Perid_Paper as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Incentives as decimal(18,2)),0) + ";

            //        query = query + " cast(SalDet.WashingAllow as decimal(18,2))) - (Sum(SalDet.TotalDeductions))),-1) as NetSalary,";
            //    }
            //    else
            //    {
            //        query = query + " Round((Sum(cast(SalDet.BasicAndDANew as decimal(18,2)) + cast(SalDet.BasicHRA as decimal(18,2)) + ";
            //        query = query + " cast(SalDet.ConvAllow as decimal(18,2)) + cast(SalDet.EduAllow as decimal(18,2)) +  ";
            //        query = query + " cast(SalDet.MediAllow as decimal(18,2)) + cast(SalDet.BasicRAI as decimal(18,2)) + ";

            //        query = query + " isnull(cast(SalDet.Basic_Spl_Allowance as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Uniform as decimal(18,2)),0) + ";
            //        query = query + " isnull(cast(SalDet.Basic_Vehicle_Maintenance as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Communication as decimal(18,2)),0) + ";
            //        query = query + " isnull(cast(SalDet.Basic_Journ_Perid_Paper as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Incentives as decimal(18,2)),0) + ";

            //        query = query + " cast(SalDet.WashingAllow as decimal(18,2)) + (AD.NFH_Work_Days_Statutory * (cast(SalDet.Basic_SM as decimal(18,2))))) - (Sum(SalDet.TotalDeductions))),-1) as NetSalary,";
            //    }

            //    //" SalDet.BasicandDA,(SalDet.BasicandDA - SalDet.ESI) as NetSalary, " +
            //    query = query + " SalDet.BasicandDA,((SalDet.NetPay)-(SalDet.ThreesidedAmt + SalDet.OTHoursAmtNew)) as NetSalary_Dummy,SalDet.RoundOffNetPay as NetSalaryOLD, " +
            //            " SalDet.Words,SalDet.WorkedDays,SalDet.Month,SalDet.Year,SalDet.SalaryDate," +
            //            " SalDet.NetPay,MstDpt.DepartmentNm,SalDet.ESI from EmployeeDetails EmpDet" +
            //            " inner Join SalaryDetails SalDet on EmpDet.EmpNo=SalDet.EmpNo " +
            //            " inner Join AttenanceDetails AD on EmpDet.EmpNo=AD.EmpNo " +
            //            " inner Join MstDepartment as MstDpt on MstDpt.DepartmentCd = EmpDet.Department" +
            //            " inner Join OfficialProfile OP on OP.EmpNo=SalDet.EmpNo where " +
            //            " SalDet.Month='" + ddlMonths.SelectedValue + "' AND SalDet.FinancialYear='" + ddlFinance.SelectedValue + "'" +
            //            " And AD.Months='" + ddlMonths.SelectedValue + "' AND AD.FinancialYear='" + ddlFinance.SelectedValue + "'";
            //    if (Stafflabour != "") { query = query + " and EmpDet.StafforLabor='" + Stafflabour + "'"; }
            //    if (ddldept.SelectedValue != "0" && ddldept.SelectedValue != "") { query = query + " and EmpDet.Department='" + ddldept.SelectedValue + "'"; }
            //    if (txtEmployeeType.SelectedValue != "0" && txtEmployeeType.SelectedValue != "") { query = query + " and EmpDet.EmployeeType='" + txtEmployeeType.SelectedValue + "'"; }

            //    //Activate Employee Check
            //    if (Left_Employee == "1") { query = query + " and EmpDet.ActivateMode='N' and Month(EmpDet.deactivedate)=Month(convert(datetime,'" + Left_Date + "', 105)) And Year(EmpDet.deactivedate)=Year(convert(datetime,'" + Left_Date + "', 105))"; }
            //    //if (Left_Employee == "2") { query = query + " and EmpDet.ActivateMode='N'"; }
            //    else
            //    {
            //        //if (Left_Date != "") { query = query + " and ED.deactivedate > convert(datetime,'" + Left_Date + "', 105)"; }
            //        if (Left_Date != "") { query = query + " and (EmpDet.deactivedate > convert(datetime,'" + Left_Date + "', 105) Or EmpDet.ActivateMode='Y')"; }
            //    }
            //    if (SessionUserType == "2")
            //    {
            //        query = query + " and (OP.EligiblePF='1')";
            //    }
            //    else
            //    {
            //        //PF Check
            //        if (PFTypeGet.ToString() != "0")
            //        {
            //            if (PFTypeGet.ToString() == "1")
            //            {
            //                //PF Employee
            //                query = query + " and (OP.EligiblePF='1')";
            //            }
            //            else
            //            {
            //                //Non PF Employee
            //                query = query + " and (OP.EligiblePF='2')";
            //            }
            //        }
            //    }


            //    if (txtDivision.Text.ToString() != "" && txtDivision.Text.ToString() != "-----Select----")
            //    {
            //        query = query + " and EmpDet.Division='" + txtDivision.Text.ToString() + "'";
            //    }

            //    query = query + " and EmpDet.Ccode='" + SessionCcode + "' and EmpDet.Lcode='" + SessionLcode + "'" +
            //            " and SalDet.WagesType='" + rbsalary.SelectedValue + "' and SalDet.Salarythrough='2'" +
            //            " group by SalDet.EmpNo,EmpDet.EmpName,OP.BankACCNo,EmpDet.Department,EmpDet.ExisistingCode," +
            //            " SalDet.BasicandDA,SalDet.ThreesidedAmt,SalDet.OTHoursAmtNew,SalDet.RoundOffNetPay,SalDet.Words,SalDet.WorkedDays,SalDet.Month,SalDet.Year,SalDet.SalaryDate," +
            //            " SalDet.NetPay,MstDpt.DepartmentNm,SalDet.ESI Order by EmpDet.ExisistingCode Asc";
            //}
            //else
            //{
            query = "Select SalDet.EmpNo,EmpDet.FirstName as EmpName,('`' + EmpDet.AccountNo) as AccountNo,EmpDet.DeptName as Department,EmpDet.ExistingCode as ExisistingCode, " +
                     " EmpDet.BankName,EmpDet.BranchCode,EmpDet.IFSC_Code," +
                        //" SalDet.BasicandDA,(SalDet.BasicandDA - SalDet.ESI) as NetSalary, " +
                        " Round((Sum(cast(SalDet.BasicAndDANew as decimal(18,2)) + cast(SalDet.BasicHRA as decimal(18,2)) + " +
                        " cast(SalDet.ConvAllow as decimal(18,2)) + cast(SalDet.EduAllow as decimal(18,2)) +  " +
                        " cast(SalDet.MediAllow as decimal(18,2)) + cast(SalDet.BasicRAI as decimal(18,2)) + " +

                        " isnull(cast(SalDet.Basic_Spl_Allowance as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Uniform as decimal(18,2)),0) + " +
                        " isnull(cast(SalDet.Basic_Vehicle_Maintenance as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Communication as decimal(18,2)),0) + " +
                        " isnull(cast(SalDet.Basic_Journ_Perid_Paper as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Incentives as decimal(18,2)),0) + ";
            if (txtEmployeeType.SelectedValue == "1" || txtEmployeeType.SelectedValue == "7" || txtEmployeeType.SelectedValue == "6")
            {
                query = query + " cast(SalDet.WashingAllow as decimal(18,2)) + (0 * (cast(SalDet.Basic_SM as decimal(18,2))))) - (Sum(SalDet.TotalDeductions))),0) as NetSalary,";
            }
            else if (txtEmployeeType.SelectedValue == "3")
            {
                query = query + " cast(SalDet.WashingAllow as decimal(18,2)) + (AD.NFH_Work_Days_Statutory * (cast(SalDet.Basic_SM as decimal(18,2))))) - (Sum(SalDet.TotalDeductions)-Sum(SalDet.Deduction3))),0) as NetSalary,";
            }
            else if (txtEmployeeType.SelectedValue == "4")
            {
                query = query + " cast(SalDet.WashingAllow as decimal(18,2)) + (AD.NFH_Work_Days_Statutory * (cast(SalDet.Basic_SM as decimal(18,2))))) - (Sum(SalDet.TotalDeductions)-Sum(SalDet.Deduction1))),0) as NetSalary,";
            }
            else
            {
                query = query + " cast(SalDet.WashingAllow as decimal(18,2)) + (AD.NFH_Work_Days_Statutory * (cast(SalDet.Basic_SM as decimal(18,2))))) - (Sum(SalDet.TotalDeductions))),0) as NetSalary,";
            }

            query = query + " SalDet.BasicandDA,((SalDet.NetPay)-(SalDet.ThreesidedAmt + SalDet.OTHoursAmtNew)) as NetSalary_Dummy,SalDet.RoundOffNetPay as NetSalaryOLD, " +
                        " SalDet.Words,SalDet.WorkedDays,SalDet.Month,SalDet.Year,SalDet.SalaryDate," +
                        " SalDet.NetPay,MstDpt.DeptName,SalDet.ESI from Employee_Mst EmpDet" +
                        " inner Join SalaryDetails SalDet on EmpDet.ExistingCode COLLATE DATABASE_DEFAULT = SalDet.ExisistingCode COLLATE DATABASE_DEFAULT And EmpDet.LocCode COLLATE DATABASE_DEFAULT = SalDet.Lcode COLLATE DATABASE_DEFAULT " +
                        " inner Join AttenanceDetails AD on EmpDet.ExistingCode COLLATE DATABASE_DEFAULT = AD.ExistingCode COLLATE DATABASE_DEFAULT And EmpDet.LocCode COLLATE DATABASE_DEFAULT = AD.Lcode COLLATE DATABASE_DEFAULT " +
                        " inner Join Department_Mst as MstDpt on MstDpt.DeptCode = EmpDet.DeptCode";
            if (RdpBankType.SelectedValue == "OWN")
            {
                query = query + " inner Join MstBank_New as MstBank on MstBank.BankName = EmpDet.BankName";
            }
            //" inner Join OfficialProfile OP on OP.EmpNo=SalDet.EmpNo where " +
            query = query + " where SalDet.Month='" + ddlMonths.SelectedItem.Text + "' AND SalDet.FinancialYear='" + ddlFinance.SelectedValue + "'" +
                        " And EmpDet.Salary_Through='2'" +
                        " And AD.Months='" + ddlMonths.SelectedItem.Text + "' AND AD.FinancialYear='" + ddlFinance.SelectedValue + "'";
            if (RdpBankType.SelectedValue == "OWN")
            {
                query = query + " And MstBank.BankType='OWN'";
            }
            if (Stafflabour != "") { query = query + " and EmpDet.CatName='" + Stafflabour + "'"; }
            if (ddldept.SelectedValue != "0" && ddldept.SelectedValue != "") { query = query + " and EmpDet.DeptCode='" + ddldept.SelectedValue + "'"; }
            if (txtEmployeeType.SelectedValue != "0" && txtEmployeeType.SelectedValue != "") { query = query + " and EmpDet.Wages='" + txtEmployeeType.SelectedItem.Text + "'"; }

            //Activate Employee Check
            if (Left_Employee == "1") { query = query + " and EmpDet.IsActive='No' and Month(convert(datetime,EmpDet.DOR,105))=Month(convert(datetime,'" + Left_Date + "', 105)) And Year(convert(datetime,EmpDet.DOR,105))=Year(convert(datetime,'" + Left_Date + "', 105))"; }
            //if (Left_Employee == "2") { query = query + " and EmpDet.ActivateMode='N'"; }
            else
            {
                //if (Left_Date != "") { query = query + " and ED.deactivedate > convert(datetime,'" + Left_Date + "', 105)"; }
                if (Left_Date != "") { query = query + " and (convert(datetime,EmpDet.DOR,105) > convert(datetime,'" + Left_Date + "', 105) Or EmpDet.IsActive='Yes')"; }
            }


            if (SessionUserType == "2")
            {
                //PF Employee
                query = query + " and (EmpDet.Eligible_PF='1')";
            }
            else
            {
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
            }

            if (txtDivision.Text.ToString() != "" && txtDivision.Text.ToString() != "-Select-")
            {
                query = query + " and EmpDet.Division='" + txtDivision.Text.ToString() + "'";
            }

            if (txtBankName.SelectedValue != "-Select-")
            {
                query = query + " and EmpDet.BankName='" + txtBankName.SelectedValue.ToString() + "'";
            }

            //query = query + "and SalDet.FromDate = convert(datetime,'" + MyDate1 + "', 105) and SalDet.ToDate = Convert(Datetime,'" + MyDate2 + "', 105)";
            query = query + " and EmpDet.CompCode='" + SessionCcode + "' and EmpDet.LocCode='" + SessionLcode + "'" +
            " and SalDet.Ccode='" + SessionCcode + "' and SalDet.Lcode='" + SessionLcode + "'" +
            " and AD.Ccode='" + SessionCcode + "' and AD.Lcode='" + SessionLcode + "'" +
                    //" and SalDet.WagesType='" + rbsalary.SelectedValue + "' and SalDet.Salarythrough='2'" +
                    //Check here
                    //" and SalDet.Salarythrough='2'" +
                    " group by SalDet.EmpNo,EmpDet.FirstName,EmpDet.AccountNo,EmpDet.DeptName,EmpDet.ExistingCode,EmpDet.BankName,EmpDet.BranchCode,EmpDet.IFSC_Code," +
                    " SalDet.BasicandDA,SalDet.ThreesidedAmt,SalDet.OTHoursAmtNew,SalDet.RoundOffNetPay,SalDet.Words,SalDet.WorkedDays,SalDet.Month,SalDet.Year,SalDet.SalaryDate," +
                    " SalDet.NetPay,MstDpt.DeptName,SalDet.ESI Order by EmpDet.ExistingCode Asc";
            //}
            DataTable dt_1 = new DataTable();
            dt_1 = objdata.RptEmployeeMultipleDetails(query);
            //SqlCommand cmd = new SqlCommand(query, con);
            //DataTable dt_1 = new DataTable();
            //SqlDataAdapter sda = new SqlDataAdapter(cmd);
            ////DataSet ds1 = new DataSet();
            //con.Open();
            //sda.Fill(dt_1);
            //con.Close();
            BankSalaryGridView.DataSource = dt_1;
            BankSalaryGridView.DataBind();

            string attachment = "attachment;filename=BankSalaryDetails.xls";
            Response.ClearContent();
            Response.AddHeader("content-disposition", attachment);
            Response.ContentType = "application/ms-excel";
            DataTable dt = new DataTable();
            query = "Select Cname,Location,Address1,Address2,Location,Pincode from AdminRights where Ccode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
            dt = objdata.RptEmployeeMultipleDetails(query);
            //dt = objdata.Company_retrive(SessionCcode, SessionLcode);
            if (dt.Rows.Count > 0)
            {
                CmpName = dt.Rows[0]["Cname"].ToString();
                Cmpaddress = (dt.Rows[0]["Address1"].ToString() + ", " + dt.Rows[0]["Address2"].ToString() + ", " + dt.Rows[0]["Location"].ToString() + "-" + dt.Rows[0]["Pincode"].ToString());
            }

            StringWriter stw = new StringWriter();
            HtmlTextWriter htextw = new HtmlTextWriter(stw);
            BankSalaryGridView.RenderControl(htextw);
            Response.Write("<table>");
            Response.Write("<tr align='Center'>");
            Response.Write("<td colspan='9' style='font-size:20.0pt;font-weight:bold;text-decoration:underline;''>");
            Response.Write("Naveen Cotton Mill");
            Response.Write("</td>");
            Response.Write("</tr>");
            Response.Write("<tr align='Center'>");
            Response.Write("<td colspan='9' style='font-size:13.0pt;font-weight:bold;text-decoration:underline;''>");
            Response.Write("" + SessionLcode + "");
            Response.Write("</td>");
            Response.Write("</tr>");
            if (txtBankName.SelectedValue != "-Select-")
            {
                Response.Write("<tr align='Center'>");
                Response.Write("<td colspan='9' style='font-size:12.0pt;font-weight:bold;text-decoration:underline;''>");
                Response.Write("BANK NAME : " + txtBankName.SelectedValue + "");
                Response.Write("</td>");
                Response.Write("</tr>");
            }
            else
            {
                Response.Write("<tr align='Center'>");
                Response.Write("<td colspan='9' style='font-size:12.0pt;font-weight:bold;text-decoration:underline;''>");
                //Response.Write("" + Cmpaddress + "");
                Response.Write("");
                Response.Write("</td>");
                Response.Write("</tr>");
            }

            //if (rbsalary.SelectedValue == "2")
            //{
            //    Response.Write("<tr align='center'>");
            //    Response.Write("<td colspan='6' style='font-size:11.0pt;font-weight:bold;text-decoration:underline;''>");
            //    Response.Write("BANK A/C SALARY DETAILS FOR THE MONTH OF " + ddlMonths.SelectedValue.ToUpper().ToString() + " - " + YR);
            //    Response.Write("</td>");
            //    Response.Write("</tr>");
            //}
            //else
            //{
            Response.Write("<tr align='center'>");
            Response.Write("<td colspan='9' style='font-size:11.0pt;font-weight:bold;text-decoration:underline;''>");
            Response.Write("BANK A/C SALARY DETAILS FOR THE MONTH OF " + ddlMonths.SelectedItem.Text + " - " + ddlFinance.SelectedValue);
            Response.Write("</td>");
            Response.Write("</tr>");
            //}
            Response.Write("</table>");

            Response.Write(stw.ToString());
            //Get Row Count
            string bank_row_count = "";
            bank_row_count = (Convert.ToDecimal(5) + Convert.ToDecimal(BankSalaryGridView.Rows.Count)).ToString();

            if (BankSalaryGridView.Rows.Count.ToString() != "0")
            {
                Response.Write("<table border='1'>");
                Response.Write("<tr style='font-size:12.0pt;font-weight:bold;'>");
                Response.Write("<td colspan='7' align='right'>Grand Total</td>");
                Response.Write("<td>=sum(H6:H" + bank_row_count.ToString() + ")</td>");
                Response.Write("<td></td>");
                Response.Write("</tr></table>");
            }
            Response.End();
            Response.Clear();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Downloaded Successfully');", true);
        }
    }

    protected void btnCivilAbstract_Click(object sender, EventArgs e)
    {
        try
        {
            bool ErrFlag = false;
            string CmpName = "";
            string Cmpaddress = "";
            int YR = 0;

            //if (rbsalary.SelectedValue != "1")
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select Weekly Wages Type');", true);
            //    ErrFlag = true;
            //}

            if (ddlMonths.SelectedItem.Text == "January")
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
                YR = YR + 1;
            }
            else if (ddlMonths.SelectedItem.Text == "February")
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
                YR = YR + 1;
            }
            else if (ddlMonths.SelectedItem.Text == "March")
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
                YR = YR + 1;
            }
            else
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
            }

            if (ddlcategory.SelectedValue == "-Select-")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select the Category');", true);
                ErrFlag = true;
            }
            else if ((txtEmployeeType.SelectedValue == "") || (txtEmployeeType.SelectedValue == "0"))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select the Employee Type');", true);
                ErrFlag = true;
            }

            else if ((ddlMonths.SelectedValue == "0") || (ddlMonths.SelectedValue == ""))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select the Months');", true);
                ErrFlag = true;
            }


            if (!ErrFlag)
            {
                //if (ddldept.SelectedValue == "0")
                //{
                //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Select the Department Properly');", true);
                //    ErrFlag = true;
                //}
                if (!ErrFlag)
                {
                    if (ddlcategory.SelectedValue == "STAFF")
                    {
                        Stafflabour = "STAFF";
                    }
                    else if (ddlcategory.SelectedValue == "LABOUR")
                    {
                        Stafflabour = "LABOUR";
                    }
                    string constr = ConfigurationManager.AppSettings["ConnectionString"];
                    SqlConnection con = new SqlConnection(constr);
                    //foreach (GridViewRow gvsal in gvSalary.Rows)
                    //{
                    //    Label lblEmpNo = (Label)gvsal.FindControl("lblExist");
                    //    string qry = "Update SalaryDetails set Process_Mode='" + 1 + "' where Month='" + ddlMonths.SelectedValue + "' and FinancialYear='" + ddlFinance.SelectedValue + "' and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and ExisistingCode='" + lblEmpNo.Text + "'";
                    //    SqlCommand cmd = new SqlCommand(qry, con);
                    //    con.Open();
                    //    cmd.ExecuteNonQuery();
                    //    con.Close();
                    //}
                    string Emp_ESI_Code = "";//ddESI.SelectedValue.ToString();

                    string Payslip_Format_Type = rdbPayslipFormat.SelectedValue.ToString();

                    string Str_PFType = RdbPFNonPF.SelectedValue.ToString();
                    string Str_ChkLeft = "";// ChkLeft.SelectedValue.ToString();
                    if (ChkLeft.Checked == true)
                    {
                        Str_ChkLeft = "1";
                    }
                    else
                    {
                        Str_ChkLeft = "0";
                    }


                    ResponseHelper.Redirect("ViewCivilAbstract.aspx?Cate=" + Stafflabour + "&Depat=" + ddldept.SelectedValue + "&Months=" + ddlMonths.SelectedItem.Text + "&yr=" + ddlFinance.SelectedValue + "&fromdate=" + txtfrom.Text + "&ToDate=" + txtTo.Text + "&CashBank=" + RdbCashBank.SelectedValue + "&ESICode=" + Emp_ESI_Code + "&EmpType=" + txtEmployeeType.SelectedValue.ToString() + "&PayslipType=" + rdbPayslipFormat.SelectedValue.ToString() + "&PFTypePost=" + RdbPFNonPF.SelectedValue.ToString() + "&Left_Emp=" + Str_ChkLeft.ToString() + "&Division=" + txtDivision.Text.ToString() + "&Leftdate=" + txtLeftDate.Text.ToString(), "_blank", "");

                }
            }
        }
        catch (Exception ex)
        {
        }
    }

    protected void btnLeaveWages_Click(object sender, EventArgs e)
    {
        try
        {
            bool ErrFlag = false;
            string CmpName = "";
            string Cmpaddress = "";
            int YR = 0;
            if (ddlMonths.SelectedItem.Text == "January")
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
                YR = YR + 1;
            }
            else if (ddlMonths.SelectedItem.Text == "February")
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
                YR = YR + 1;
            }
            else if (ddlMonths.SelectedItem.Text == "March")
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
                YR = YR + 1;
            }
            else
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
            }

            if (ddlcategory.SelectedValue == "-Select-")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select the Category');", true);
                ErrFlag = true;
            }
            else if ((txtEmployeeType.SelectedValue == "") || (txtEmployeeType.SelectedValue == "0"))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select the Employee Type');", true);
                ErrFlag = true;
            }

            else if ((ddlMonths.SelectedValue == "0") || (ddlMonths.SelectedValue == ""))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select the Months');", true);
                ErrFlag = true;
            }


            if (!ErrFlag)
            {
                //if (ddldept.SelectedValue == "0")
                //{
                //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Select the Department Properly');", true);
                //    ErrFlag = true;
                //}
                if (!ErrFlag)
                {
                    if (ddlcategory.SelectedValue == "STAFF")
                    {
                        Stafflabour = "STAFF";
                    }
                    else if (ddlcategory.SelectedValue == "LABOUR")
                    {
                        Stafflabour = "LABOUR";
                    }
                    string constr = ConfigurationManager.AppSettings["ConnectionString"];
                    SqlConnection con = new SqlConnection(constr);
                    //foreach (GridViewRow gvsal in gvSalary.Rows)
                    //{
                    //    Label lblEmpNo = (Label)gvsal.FindControl("lblExist");
                    //    string qry = "Update SalaryDetails set Process_Mode='" + 1 + "' where Month='" + ddlMonths.SelectedValue + "' and FinancialYear='" + ddlFinance.SelectedValue + "' and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and ExisistingCode='" + lblEmpNo.Text + "'";
                    //    SqlCommand cmd = new SqlCommand(qry, con);
                    //    con.Open();
                    //    cmd.ExecuteNonQuery();
                    //    con.Close();
                    //}
                    string Emp_ESI_Code = "";//ddESI.SelectedValue.ToString();

                    string Payslip_Format_Type = rdbPayslipFormat.SelectedValue.ToString();

                    string Str_PFType = RdbPFNonPF.SelectedValue.ToString();
                    string Str_ChkLeft = "";// ChkLeft.SelectedValue.ToString();
                    if (ChkLeft.Checked == true)
                    {
                        Str_ChkLeft = "1";
                    }
                    else { Str_ChkLeft = "0"; }
                    string SalaryType = "";

                    ResponseHelper.Redirect("HR_Payroll_ViewReport.aspx?Cate=" + Stafflabour + "&Depat=" + ddldept.SelectedValue + "&Months=" + ddlMonths.SelectedItem.Text + "&yr=" + ddlFinance.SelectedValue + "&fromdate=" + txtfrom.Text + "&ToDate=" + txtTo.Text + "&Salary=" + SalaryType + "&CashBank=" + RdbCashBank.SelectedValue + "&ESICode=" + Emp_ESI_Code + "&EmpTypeCd=" + txtEmployeeType.SelectedValue.ToString() + "&EmpType=" + txtEmployeeType.SelectedItem.Text.ToString() + "&PayslipType=" + rdbPayslipFormat.SelectedValue.ToString() + "&PFTypePost=" + RdbPFNonPF.SelectedValue.ToString() + "&Left_Emp=" + Str_ChkLeft.ToString() + "&Leftdate=" + txtLeftDate.Text + "&Division=" + txtDivision.Text + "&Report_Type=NFHWages", "_blank", "");
                }
            }
        }
        catch (Exception ex)
        {
        }
    }

    //protected void btnAllSalary_Click(object sender, EventArgs e)
    //{
    //    bool ErrFlag = false;
    //    //if (rbsalary.SelectedValue == "2")
    //    //{
    //        if (ddlMonths.SelectedValue == "0")
    //        {
    //            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select the Month Properly');", true);
    //            ErrFlag = true;
    //        }
    //    //}
    //    //else
    //    //{
    //        if (txtfrom.Text.Trim() == "")
    //        {
    //            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Enter the From Date');", true);
    //            ErrFlag = true;
    //        }
    //        else if (txtTo.Text.Trim() == "")
    //        {
    //            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Enter the To Date');", true);
    //            ErrFlag = true;
    //        }
    //        if (!ErrFlag)
    //        {
    //            DateTime dfrom = Convert.ToDateTime(txtfrom.Text);
    //            DateTime dtto = Convert.ToDateTime(txtTo.Text);
    //            MyDate1 = DateTime.ParseExact(txtfrom.Text, "dd-MM-yyyy", null);
    //            MyDate2 = DateTime.ParseExact(txtTo.Text, "dd-MM-yyyy", null);
    //            if (dtto < dfrom)
    //            {
    //                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Enter the Date properly...');", true);
    //                txtfrom.Text = null;
    //                txtTo.Text = null;
    //                ErrFlag = true;
    //            }
    //        }
    //    //}

    //    if (!ErrFlag)
    //    {
    //        string CmpName = "";
    //        string Cmpaddress = "";
    //        int YR = 0;
    //        string query = "";
    //        string Staff_Bank_Query = "";
    //        string Staff_Cash_Query = "";
    //        string Labour_Bank_Query = "";
    //        string Labour_Cash_Query = "";
    //        string Department_Name_Check = "";
    //        Int32 SI_Count = 0;

    //        if (ddlMonths.SelectedItem.Text == "January")
    //        {
    //            YR = Convert.ToInt32(ddlFinance.SelectedValue);
    //            YR = YR + 1;
    //        }
    //        else if (ddlMonths.SelectedItem.Text == "February")
    //        {
    //            YR = Convert.ToInt32(ddlFinance.SelectedValue);
    //            YR = YR + 1;
    //        }
    //        else if (ddlMonths.SelectedItem.Text == "March")
    //        {
    //            YR = Convert.ToInt32(ddlFinance.SelectedValue);
    //            YR = YR + 1;
    //        }
    //        else
    //        {
    //            YR = Convert.ToInt32(ddlFinance.SelectedValue);
    //        }
    //        if (ddlcategory.SelectedValue == "STAFF")
    //        {
    //            Stafflabour = "STAFF";
    //        }
    //        else if (ddlcategory.SelectedValue == "LABOUR")
    //        {
    //            Stafflabour = "LABOUR";
    //        }

    //        Emp_ESI_Code = "";//ddESI.SelectedValue.ToString();

    //        if (Emp_ESI_Code == "--Select--") { Emp_ESI_Code = ""; }

    //        if (rbsalary.SelectedValue == "2")
    //        {
    //            query = "Select SalDet.EmpNo,EmpDet.ExisistingCode,EmpDet.EmpName,EmpDet.OldID,EmpDet.Designation,EmpDet.Department,SalDet.Totalworkingdays, " +
    //                    " SalDet.NFh,SalDet.BasicandDA,(SalDet.BasicandDA - SalDet.ESI) as NetSalary,SalDet.FDA,SalDet.VDA,SalDet.HRA, SalDet.Advance,SalDet.Stamp,SalDet.Unioncg,(SalDet.WorkedDays + SalDet.NFh) as tot, " +
    //                    " CAST(EmpDet.ExisistingCode AS int) as OrderToken," +
    //                    " SalDet.Words,SalDet.WorkedDays,SalDet.Month,SalDet.Year,SalDet.LeaveDays,SalDet.SalaryDate,SalDet.allowances1," +
    //                    " SalDet.allowances2,SalDet.allowances3,SalDet.allowances4,SalDet.allowances5,SalDet.Deduction1,SalDet.Weekoff,SalDet.CL,SalDet.Deduction2, " +
    //                    " SalDet.Deduction3,SalDet.Deduction4,SalDet.Deduction5,SalDet.Losspay,SalDet.HomeDays,SalDet.NetPay,SalDet.TotalDeductions,SalDet.GrossEarnings,MstDpt.DepartmentNm,SM.Base,SM.PFS, " +
    //                    " SalDet.OverTime,MstDpt.DepartmentNm,SalDet.ProvidentFund,SalDet.ESI,SalDet.HRA,SalDet.WorkedDays,sum(SalDet.NetPay - (SalDet.GrossEarnings - SalDet.TotalDeductions)) as Roundoff," +
    //                    " SalDet.PfSalary as PFEarnings, SalDet.HalfNightAmt,SalDet.FullNightAmt,SalDet.SpinningAmt,SalDet.DayIncentive,SalDet.ThreesidedAmt from EmployeeDetails EmpDet inner Join SalaryDetails SalDet on EmpDet.EmpNo=SalDet.EmpNo " +
    //                    " inner Join MstDepartment as MstDpt on MstDpt.DepartmentCd = EmpDet.Department inner Join OfficialProfile OP on OP.EmpNo=SalDet.EmpNo inner Join SalaryMaster SM on SM.EmpNo=SalDet.EmpNo where " +
    //                    " SalDet.Month='" + ddlMonths.SelectedValue + "' AND SalDet.FinancialYear='" + ddlFinance.SelectedValue + "' and EmpDet.StafforLabor='" + Stafflabour + "' and " +
    //                    " EmpDet.Ccode='" + SessionCcode + "' and EmpDet.Lcode='" + SessionLcode + "' and SalDet.WagesType='" + rbsalary.SelectedValue + "'";

    //            if (txtDivision.Text.ToString() != "" && txtDivision.Text.ToString() != "-----Select----")
    //            {
    //                query = query + " and EmpDet.Division='" + txtDivision.Text.ToString() + "'";
    //            }

    //            query = query + " and SalDet.Salarythrough='" + RdbCashBank.SelectedValue + "'" +
    //                    " group by SalDet.EmpNo," +
    //                    " EmpDet.ExisistingCode,EmpDet.EmpName,EmpDet.Designation,EmpDet.Department,SalDet.Totalworkingdays,SalDet.NFh,SalDet.BasicandDA,SalDet.FDA,SalDet.VDA,SalDet.HRA," +
    //                    " SalDet.Advance,SalDet.Stamp,SalDet.Unioncg,SalDet.Words,SalDet.WorkedDays,SalDet.Month,SalDet.Year,SalDet.LeaveDays,SalDet.SalaryDate,SalDet.allowances1, " +
    //                    " SalDet.allowances2,SalDet.allowances3,SalDet.allowances4,SalDet.allowances5,SalDet.HomeDays,SalDet.Deduction1,SalDet.Weekoff,SalDet.CL,SalDet.Deduction2," +
    //                    " SalDet.Deduction3,SalDet.Deduction4,SalDet.Deduction5,SalDet.Losspay,SalDet.NetPay,SalDet.TotalDeductions,SalDet.GrossEarnings," +
    //                    " SalDet.OverTime,MstDpt.DepartmentNm,SalDet.ProvidentFund,SalDet.ESI,SalDet.HRA,SalDet.WorkedDays, SalDet.PfSalary, SalDet.HalfNightAmt," +
    //                    " SalDet.FullNightAmt,SalDet.SpinningAmt,SalDet.DayIncentive,SalDet.ThreesidedAmt,EmpDet.OldID,MstDpt.DepartmentNm,SM.Base,SM.PFS Order by OrderToken Asc";

    //            Staff_Bank_Query = "Select '' as OTHours,SalDet.EmpNo,EmpDet.ExisistingCode,EmpDet.EmpName,EmpDet.OldID,EmpDet.Designation,EmpDet.Department,SalDet.Totalworkingdays, " +
    //                    " SalDet.NFh,SalDet.BasicandDA,(SalDet.BasicandDA - SalDet.ESI) as NetSalary,SalDet.FDA,SalDet.VDA,SalDet.HRA, SalDet.Advance,SalDet.Stamp,SalDet.Unioncg,(SalDet.WorkedDays + SalDet.NFh) as tot, " +
    //                    " CAST(EmpDet.ExisistingCode AS int) as OrderToken," +
    //                    " SalDet.Words,SalDet.WorkedDays,SalDet.Month,SalDet.Year,SalDet.LeaveDays,SalDet.SalaryDate,SalDet.allowances1," +
    //                    " SalDet.allowances2,SalDet.allowances3,SalDet.allowances4,SalDet.allowances5,SalDet.Deduction1,SalDet.Weekoff,SalDet.CL,SalDet.Deduction2, " +
    //                    " SalDet.Deduction3,SalDet.Deduction4,SalDet.Deduction5,SalDet.Losspay,SalDet.HomeDays,SalDet.NetPay,SalDet.TotalDeductions,SalDet.GrossEarnings,MstDpt.DepartmentNm,SM.Base,SM.PFS, " +
    //                    " SalDet.OverTime,MstDpt.DepartmentNm,SalDet.ProvidentFund,SalDet.ESI,SalDet.HRA,SalDet.WorkedDays,sum(SalDet.NetPay - (SalDet.GrossEarnings - SalDet.TotalDeductions)) as Roundoff," +
    //                    " SalDet.PfSalary as PFEarnings, SalDet.HalfNightAmt,SalDet.FullNightAmt,SalDet.SpinningAmt,SalDet.DayIncentive,SalDet.ThreesidedAmt from EmployeeDetails EmpDet inner Join SalaryDetails SalDet on EmpDet.EmpNo=SalDet.EmpNo " +
    //                    " inner Join MstDepartment as MstDpt on MstDpt.DepartmentCd = EmpDet.Department inner Join OfficialProfile OP on OP.EmpNo=SalDet.EmpNo inner Join SalaryMaster SM on SM.EmpNo=SalDet.EmpNo where " +
    //                    " SalDet.Month='" + ddlMonths.SelectedValue + "' AND SalDet.FinancialYear='" + ddlFinance.SelectedValue + "' and EmpDet.StafforLabor='S' and " +
    //                    " EmpDet.Ccode='" + SessionCcode + "' and EmpDet.Lcode='" + SessionLcode + "' and SalDet.WagesType='" + rbsalary.SelectedValue + "'" +
    //                    " and SalDet.Salarythrough='2'";
    //            if (ddldept.SelectedValue != "0" && ddldept.SelectedValue != "")
    //            {
    //                Staff_Bank_Query = Staff_Bank_Query + " and EmpDet.Department='" + ddldept.SelectedValue + "'";
    //            }

    //            if (txtDivision.Text.ToString() != "" && txtDivision.Text.ToString() != "-----Select----")
    //            {
    //                Staff_Bank_Query = Staff_Bank_Query + " and EmpDet.Division='" + txtDivision.Text.ToString() + "'";
    //            }

    //            Staff_Bank_Query = Staff_Bank_Query + " group by SalDet.EmpNo," +
    //                    " EmpDet.ExisistingCode,EmpDet.EmpName,EmpDet.Designation,EmpDet.Department,SalDet.Totalworkingdays,SalDet.NFh,SalDet.BasicandDA,SalDet.FDA,SalDet.VDA,SalDet.HRA," +
    //                    " SalDet.Advance,SalDet.Stamp,SalDet.Unioncg,SalDet.Words,SalDet.WorkedDays,SalDet.Month,SalDet.Year,SalDet.LeaveDays,SalDet.SalaryDate,SalDet.allowances1, " +
    //                    " SalDet.allowances2,SalDet.allowances3,SalDet.allowances4,SalDet.allowances5,SalDet.HomeDays,SalDet.Deduction1,SalDet.Weekoff,SalDet.CL,SalDet.Deduction2," +
    //                    " SalDet.Deduction3,SalDet.Deduction4,SalDet.Deduction5,SalDet.Losspay,SalDet.NetPay,SalDet.TotalDeductions,SalDet.GrossEarnings," +
    //                    " SalDet.OverTime,MstDpt.DepartmentNm,SalDet.ProvidentFund,SalDet.ESI,SalDet.HRA,SalDet.WorkedDays, SalDet.PfSalary, SalDet.HalfNightAmt," +
    //                    " SalDet.FullNightAmt,SalDet.SpinningAmt,SalDet.DayIncentive,SalDet.ThreesidedAmt,EmpDet.OldID,MstDpt.DepartmentNm,SM.Base,SM.PFS Order by MstDpt.DepartmentNm,OrderToken Asc";

    //            Staff_Cash_Query = "Select '' as OTHours,SalDet.EmpNo,EmpDet.ExisistingCode,EmpDet.EmpName,EmpDet.OldID,EmpDet.Designation,EmpDet.Department,SalDet.Totalworkingdays, " +
    //                    " SalDet.NFh,SalDet.BasicandDA,(SalDet.BasicandDA - SalDet.ESI) as NetSalary,SalDet.FDA,SalDet.VDA,SalDet.HRA, SalDet.Advance,SalDet.Stamp,SalDet.Unioncg,(SalDet.WorkedDays + SalDet.NFh) as tot, " +
    //                    " CAST(EmpDet.ExisistingCode AS int) as OrderToken," +
    //                    " SalDet.Words,SalDet.WorkedDays,SalDet.Month,SalDet.Year,SalDet.LeaveDays,SalDet.SalaryDate,SalDet.allowances1," +
    //                    " SalDet.allowances2,SalDet.allowances3,SalDet.allowances4,SalDet.allowances5,SalDet.Deduction1,SalDet.Weekoff,SalDet.CL,SalDet.Deduction2, " +
    //                    " SalDet.Deduction3,SalDet.Deduction4,SalDet.Deduction5,SalDet.Losspay,SalDet.HomeDays,SalDet.NetPay,SalDet.TotalDeductions,SalDet.GrossEarnings,MstDpt.DepartmentNm,SM.Base,SM.PFS, " +
    //                    " SalDet.OverTime,MstDpt.DepartmentNm,SalDet.ProvidentFund,SalDet.ESI,SalDet.HRA,SalDet.WorkedDays,sum(SalDet.NetPay - (SalDet.GrossEarnings - SalDet.TotalDeductions)) as Roundoff," +
    //                    " SalDet.PfSalary as PFEarnings, SalDet.HalfNightAmt,SalDet.FullNightAmt,SalDet.SpinningAmt,SalDet.DayIncentive,SalDet.ThreesidedAmt from EmployeeDetails EmpDet inner Join SalaryDetails SalDet on EmpDet.EmpNo=SalDet.EmpNo " +
    //                    " inner Join MstDepartment as MstDpt on MstDpt.DepartmentCd = EmpDet.Department inner Join OfficialProfile OP on OP.EmpNo=SalDet.EmpNo inner Join SalaryMaster SM on SM.EmpNo=SalDet.EmpNo where " +
    //                    " SalDet.Month='" + ddlMonths.SelectedValue + "' AND SalDet.FinancialYear='" + ddlFinance.SelectedValue + "' and EmpDet.StafforLabor='S' and " +
    //                    " EmpDet.Ccode='" + SessionCcode + "' and EmpDet.Lcode='" + SessionLcode + "' and SalDet.WagesType='" + rbsalary.SelectedValue + "'" +
    //                    " and SalDet.Salarythrough='1'";
    //            if (ddldept.SelectedValue != "0" && ddldept.SelectedValue != "")
    //            {
    //                Staff_Cash_Query = Staff_Cash_Query + " and EmpDet.Department='" + ddldept.SelectedValue + "'";
    //            }

    //            if (txtDivision.Text.ToString() != "" && txtDivision.Text.ToString() != "-----Select----")
    //            {
    //                Staff_Cash_Query = Staff_Cash_Query + " and EmpDet.Division='" + txtDivision.Text.ToString() + "'";
    //            }

    //            Staff_Cash_Query = Staff_Cash_Query + " group by SalDet.EmpNo," +
    //                    " EmpDet.ExisistingCode,EmpDet.EmpName,EmpDet.Designation,EmpDet.Department,SalDet.Totalworkingdays,SalDet.NFh,SalDet.BasicandDA,SalDet.FDA,SalDet.VDA,SalDet.HRA," +
    //                    " SalDet.Advance,SalDet.Stamp,SalDet.Unioncg,SalDet.Words,SalDet.WorkedDays,SalDet.Month,SalDet.Year,SalDet.LeaveDays,SalDet.SalaryDate,SalDet.allowances1, " +
    //                    " SalDet.allowances2,SalDet.allowances3,SalDet.allowances4,SalDet.allowances5,SalDet.HomeDays,SalDet.Deduction1,SalDet.Weekoff,SalDet.CL,SalDet.Deduction2," +
    //                    " SalDet.Deduction3,SalDet.Deduction4,SalDet.Deduction5,SalDet.Losspay,SalDet.NetPay,SalDet.TotalDeductions,SalDet.GrossEarnings," +
    //                    " SalDet.OverTime,MstDpt.DepartmentNm,SalDet.ProvidentFund,SalDet.ESI,SalDet.HRA,SalDet.WorkedDays, SalDet.PfSalary, SalDet.HalfNightAmt," +
    //                    " SalDet.FullNightAmt,SalDet.SpinningAmt,SalDet.DayIncentive,SalDet.ThreesidedAmt,EmpDet.OldID,MstDpt.DepartmentNm,SM.Base,SM.PFS Order by MstDpt.DepartmentNm,OrderToken Asc";

    //            Labour_Bank_Query = "Select '' as OTHours,SalDet.EmpNo,EmpDet.ExisistingCode,EmpDet.EmpName,EmpDet.OldID,EmpDet.Designation,EmpDet.Department,SalDet.Totalworkingdays, " +
    //                    " SalDet.NFh,SalDet.BasicandDA,(SalDet.BasicandDA - SalDet.ESI) as NetSalary,SalDet.FDA,SalDet.VDA,SalDet.HRA, SalDet.Advance,SalDet.Stamp,SalDet.Unioncg,(SalDet.WorkedDays + SalDet.NFh) as tot, " +
    //                    " CAST(EmpDet.ExisistingCode AS int) as OrderToken," +
    //                    " SalDet.Words,SalDet.WorkedDays,SalDet.Month,SalDet.Year,SalDet.LeaveDays,SalDet.SalaryDate,SalDet.allowances1," +
    //                    " SalDet.allowances2,SalDet.allowances3,SalDet.allowances4,SalDet.allowances5,SalDet.Deduction1,SalDet.Weekoff,SalDet.CL,SalDet.Deduction2, " +
    //                    " SalDet.Deduction3,SalDet.Deduction4,SalDet.Deduction5,SalDet.Losspay,SalDet.HomeDays,SalDet.NetPay,SalDet.TotalDeductions,SalDet.GrossEarnings,MstDpt.DepartmentNm,SM.Base,SM.PFS, " +
    //                    " SalDet.OverTime,MstDpt.DepartmentNm,SalDet.ProvidentFund,SalDet.ESI,SalDet.HRA,SalDet.WorkedDays,sum(SalDet.NetPay - (SalDet.GrossEarnings - SalDet.TotalDeductions)) as Roundoff," +
    //                    " SalDet.PfSalary as PFEarnings, SalDet.HalfNightAmt,SalDet.FullNightAmt,SalDet.SpinningAmt,SalDet.DayIncentive,SalDet.ThreesidedAmt from EmployeeDetails EmpDet inner Join SalaryDetails SalDet on EmpDet.EmpNo=SalDet.EmpNo " +
    //                    " inner Join MstDepartment as MstDpt on MstDpt.DepartmentCd = EmpDet.Department inner Join OfficialProfile OP on OP.EmpNo=SalDet.EmpNo inner Join SalaryMaster SM on SM.EmpNo=SalDet.EmpNo where " +
    //                    " SalDet.Month='" + ddlMonths.SelectedValue + "' AND SalDet.FinancialYear='" + ddlFinance.SelectedValue + "' and EmpDet.StafforLabor='L' and " +
    //                    " EmpDet.Ccode='" + SessionCcode + "' and EmpDet.Lcode='" + SessionLcode + "' and SalDet.WagesType='" + rbsalary.SelectedValue + "'" +
    //                    " and SalDet.Salarythrough='2'";
    //            if (ddldept.SelectedValue != "0" && ddldept.SelectedValue != "")
    //            {
    //                Labour_Bank_Query = Labour_Bank_Query + " and EmpDet.Department='" + ddldept.SelectedValue + "'";
    //            }

    //            if (txtDivision.Text.ToString() != "" && txtDivision.Text.ToString() != "-----Select----")
    //            {
    //                Labour_Bank_Query = Labour_Bank_Query + " and EmpDet.Division='" + txtDivision.Text.ToString() + "'";
    //            }

    //            Labour_Bank_Query = Labour_Bank_Query + " group by SalDet.EmpNo," +
    //                    " EmpDet.ExisistingCode,EmpDet.EmpName,EmpDet.Designation,EmpDet.Department,SalDet.Totalworkingdays,SalDet.NFh,SalDet.BasicandDA,SalDet.FDA,SalDet.VDA,SalDet.HRA," +
    //                    " SalDet.Advance,SalDet.Stamp,SalDet.Unioncg,SalDet.Words,SalDet.WorkedDays,SalDet.Month,SalDet.Year,SalDet.LeaveDays,SalDet.SalaryDate,SalDet.allowances1, " +
    //                    " SalDet.allowances2,SalDet.allowances3,SalDet.allowances4,SalDet.allowances5,SalDet.HomeDays,SalDet.Deduction1,SalDet.Weekoff,SalDet.CL,SalDet.Deduction2," +
    //                    " SalDet.Deduction3,SalDet.Deduction4,SalDet.Deduction5,SalDet.Losspay,SalDet.NetPay,SalDet.TotalDeductions,SalDet.GrossEarnings," +
    //                    " SalDet.OverTime,MstDpt.DepartmentNm,SalDet.ProvidentFund,SalDet.ESI,SalDet.HRA,SalDet.WorkedDays, SalDet.PfSalary, SalDet.HalfNightAmt," +
    //                    " SalDet.FullNightAmt,SalDet.SpinningAmt,SalDet.DayIncentive,SalDet.ThreesidedAmt,EmpDet.OldID,MstDpt.DepartmentNm,SM.Base,SM.PFS Order by MstDpt.DepartmentNm,OrderToken Asc";

    //            Labour_Cash_Query = "Select '' as OTHours,SalDet.EmpNo,EmpDet.ExisistingCode,EmpDet.EmpName,EmpDet.OldID,EmpDet.Designation,EmpDet.Department,SalDet.Totalworkingdays, " +
    //                    " SalDet.NFh,SalDet.BasicandDA,(SalDet.BasicandDA - SalDet.ESI) as NetSalary,SalDet.FDA,SalDet.VDA,SalDet.HRA, SalDet.Advance,SalDet.Stamp,SalDet.Unioncg,(SalDet.WorkedDays + SalDet.NFh) as tot, " +
    //                    " CAST(EmpDet.ExisistingCode AS int) as OrderToken," +
    //                    " SalDet.Words,SalDet.WorkedDays,SalDet.Month,SalDet.Year,SalDet.LeaveDays,SalDet.SalaryDate,SalDet.allowances1," +
    //                    " SalDet.allowances2,SalDet.allowances3,SalDet.allowances4,SalDet.allowances5,SalDet.Deduction1,SalDet.Weekoff,SalDet.CL,SalDet.Deduction2, " +
    //                    " SalDet.Deduction3,SalDet.Deduction4,SalDet.Deduction5,SalDet.Losspay,SalDet.HomeDays,SalDet.NetPay,SalDet.TotalDeductions,SalDet.GrossEarnings,MstDpt.DepartmentNm,SM.Base,SM.PFS, " +
    //                    " SalDet.OverTime,MstDpt.DepartmentNm,SalDet.ProvidentFund,SalDet.ESI,SalDet.HRA,SalDet.WorkedDays,sum(SalDet.NetPay - (SalDet.GrossEarnings - SalDet.TotalDeductions)) as Roundoff," +
    //                    " SalDet.PfSalary as PFEarnings, SalDet.HalfNightAmt,SalDet.FullNightAmt,SalDet.SpinningAmt,SalDet.DayIncentive,SalDet.ThreesidedAmt from EmployeeDetails EmpDet inner Join SalaryDetails SalDet on EmpDet.EmpNo=SalDet.EmpNo " +
    //                    " inner Join MstDepartment as MstDpt on MstDpt.DepartmentCd = EmpDet.Department inner Join OfficialProfile OP on OP.EmpNo=SalDet.EmpNo inner Join SalaryMaster SM on SM.EmpNo=SalDet.EmpNo where " +
    //                    " SalDet.Month='" + ddlMonths.SelectedValue + "' AND SalDet.FinancialYear='" + ddlFinance.SelectedValue + "' and EmpDet.StafforLabor='L' and " +
    //                    " EmpDet.Ccode='" + SessionCcode + "' and EmpDet.Lcode='" + SessionLcode + "' and SalDet.WagesType='" + rbsalary.SelectedValue + "'" +
    //                    " and SalDet.Salarythrough='1'";
    //            if (ddldept.SelectedValue != "0" && ddldept.SelectedValue != "")
    //            {
    //                Labour_Cash_Query = Labour_Cash_Query + " and EmpDet.Department='" + ddldept.SelectedValue + "'";
    //            }

    //            if (txtDivision.Text.ToString() != "" && txtDivision.Text.ToString() != "-----Select----")
    //            {
    //                Labour_Cash_Query = Labour_Cash_Query + " and EmpDet.Division='" + txtDivision.Text.ToString() + "'";
    //            }

    //            Labour_Cash_Query = Labour_Cash_Query + " group by SalDet.EmpNo," +
    //                    " EmpDet.ExisistingCode,EmpDet.EmpName,EmpDet.Designation,EmpDet.Department,SalDet.Totalworkingdays,SalDet.NFh,SalDet.BasicandDA,SalDet.FDA,SalDet.VDA,SalDet.HRA," +
    //                    " SalDet.Advance,SalDet.Stamp,SalDet.Unioncg,SalDet.Words,SalDet.WorkedDays,SalDet.Month,SalDet.Year,SalDet.LeaveDays,SalDet.SalaryDate,SalDet.allowances1, " +
    //                    " SalDet.allowances2,SalDet.allowances3,SalDet.allowances4,SalDet.allowances5,SalDet.HomeDays,SalDet.Deduction1,SalDet.Weekoff,SalDet.CL,SalDet.Deduction2," +
    //                    " SalDet.Deduction3,SalDet.Deduction4,SalDet.Deduction5,SalDet.Losspay,SalDet.NetPay,SalDet.TotalDeductions,SalDet.GrossEarnings," +
    //                    " SalDet.OverTime,MstDpt.DepartmentNm,SalDet.ProvidentFund,SalDet.ESI,SalDet.HRA,SalDet.WorkedDays, SalDet.PfSalary, SalDet.HalfNightAmt," +
    //                    " SalDet.FullNightAmt,SalDet.SpinningAmt,SalDet.DayIncentive,SalDet.ThreesidedAmt,EmpDet.OldID,MstDpt.DepartmentNm,SM.Base,SM.PFS Order by MstDpt.DepartmentNm,OrderToken Asc";


    //        }
    //        else//
    //        {
    //            query = "Select '' as OTHours,SalDet.EmpNo,EmpDet.ExisistingCode,EmpDet.EmpName,EmpDet.Designation,EmpDet.Department,SalDet.Totalworkingdays, " +
    //                    " SalDet.NFh,SalDet.BasicandDA,(SalDet.BasicandDA - SalDet.ESI) as NetSalary,SalDet.FDA,SalDet.VDA,SalDet.HRA, SalDet.Advance,SalDet.Stamp,SalDet.Unioncg,(SalDet.WorkedDays + SalDet.NFh) as tot, " +
    //                    " CAST(EmpDet.ExisistingCode AS int) as OrderToken," +
    //                    " SalDet.Words,SalDet.WorkedDays,SalDet.Month,SalDet.Year,SalDet.LeaveDays,SalDet.SalaryDate,SalDet.allowances1," +
    //                    " SalDet.allowances2,SalDet.allowances3,SalDet.allowances4,SalDet.allowances5,SalDet.Deduction1,SalDet.Weekoff,SalDet.CL,SalDet.Deduction2, " +
    //                    " SalDet.Deduction3,SalDet.Deduction4,SalDet.Deduction5,SalDet.Deduction5,SalDet.HomeDays,SalDet.Losspay,SalDet.NetPay,SalDet.TotalDeductions,SalDet.GrossEarnings,EmpDet.OldID,MstDpt.DepartmentNm,SM.Base,SM.PFS,  " +
    //                    " SalDet.OverTime,MstDpt.DepartmentNm,SalDet.ProvidentFund,SalDet.ESI,SalDet.HRA,SalDet.WorkedDays,sum(SalDet.NetPay - (SalDet.GrossEarnings - SalDet.TotalDeductions)) as Roundoff," +
    //                    " SalDet.PfSalary as PFEarnings,SalDet.HalfNightAmt,SalDet.FullNightAmt,SalDet.SpinningAmt,SalDet.DayIncentive,SalDet.ThreesidedAmt from EmployeeDetails EmpDet inner Join SalaryDetails SalDet on EmpDet.EmpNo=SalDet.EmpNo " +
    //                    " inner Join MstDepartment as MstDpt on MstDpt.DepartmentCd = EmpDet.Department inner Join OfficialProfile OP on OP.EmpNo=SalDet.EmpNo inner Join SalaryMaster SM on SM.EmpNo=SalDet.EmpNo where " +
    //                    " SalDet.Month='" + ddlMonths.SelectedValue + "' AND SalDet.FinancialYear='" + ddlFinance.SelectedValue + "' and EmpDet.StafforLabor='" + Stafflabour + "' and " +
    //                    " EmpDet.Ccode='" + SessionCcode + "' and EmpDet.Lcode='" + SessionLcode + "' and SalDet.WagesType='" + rbsalary.SelectedValue + "' and SalDet.FromDate = convert(datetime,'" + MyDate1 + "', 105) and SalDet.ToDate = Convert(Datetime,'" + MyDate2 + "', 105)";

    //            if (txtDivision.Text.ToString() != "" && txtDivision.Text.ToString() != "-----Select----")
    //            {
    //                query = query + " and EmpDet.Division='" + txtDivision.Text.ToString() + "'";
    //            }

    //            query = query + " And SalDet.Salarythrough='" + RdbCashBank.SelectedValue + "'" +
    //                    " group by SalDet.EmpNo,EmpDet.ExisistingCode,EmpDet.EmpName,EmpDet.Designation,EmpDet.Department,SalDet.Totalworkingdays, " +
    //                    "SalDet.NFh,SalDet.BasicandDA,SalDet.FDA,SalDet.VDA,SalDet.HRA,SalDet.HomeDays, SalDet.Advance,SalDet.Stamp,SalDet.Unioncg,SalDet.Words,SalDet.WorkedDays,SalDet.Month,SalDet.Year,SalDet.LeaveDays,SalDet.SalaryDate,SalDet.allowances1, " +
    //                    " SalDet.allowances2,SalDet.allowances3,SalDet.allowances4,SalDet.allowances5,SalDet.Deduction1,SalDet.Weekoff,SalDet.CL,SalDet.Deduction2, SalDet.Deduction3,SalDet.Deduction4,SalDet.Deduction5,SalDet.Losspay,SalDet.NetPay,SalDet.TotalDeductions,SalDet.GrossEarnings," +
    //                    "SalDet.OverTime,MstDpt.DepartmentNm,SalDet.ProvidentFund,SalDet.ESI,SalDet.HRA,SalDet.WorkedDays, SalDet.PfSalary, SalDet.HalfNightAmt,SalDet.FullNightAmt,SalDet.SpinningAmt,SalDet.DayIncentive,SalDet.ThreesidedAmt,EmpDet.OldID,MstDpt.DepartmentNm,SM.Base,SM.PFS Order by MstDpt.DepartmentNm,OrderToken Asc";

    //            Staff_Bank_Query = "Select '' as OTHours,SalDet.EmpNo,EmpDet.ExisistingCode,EmpDet.EmpName,EmpDet.Designation,EmpDet.Department,SalDet.Totalworkingdays, " +
    //                    " SalDet.NFh,SalDet.BasicandDA,(SalDet.BasicandDA - SalDet.ESI) as NetSalary,SalDet.FDA,SalDet.VDA,SalDet.HRA, SalDet.Advance,SalDet.Stamp,SalDet.Unioncg,(SalDet.WorkedDays + SalDet.NFh) as tot, " +
    //                    " CAST(EmpDet.ExisistingCode AS int) as OrderToken," +
    //                    " SalDet.Words,SalDet.WorkedDays,SalDet.Month,SalDet.Year,SalDet.LeaveDays,SalDet.SalaryDate,SalDet.allowances1," +
    //                    " SalDet.allowances2,SalDet.allowances3,SalDet.allowances4,SalDet.allowances5,SalDet.Deduction1,SalDet.Weekoff,SalDet.CL,SalDet.Deduction2, " +
    //                    " SalDet.Deduction3,SalDet.Deduction4,SalDet.Deduction5,SalDet.Deduction5,SalDet.HomeDays,SalDet.Losspay,SalDet.NetPay,SalDet.TotalDeductions,SalDet.GrossEarnings,EmpDet.OldID,MstDpt.DepartmentNm,SM.Base,SM.PFS,  " +
    //                    " SalDet.OverTime,MstDpt.DepartmentNm,SalDet.ProvidentFund,SalDet.ESI,SalDet.HRA,SalDet.WorkedDays,sum(SalDet.NetPay - (SalDet.GrossEarnings - SalDet.TotalDeductions)) as Roundoff," +
    //                    " SalDet.PfSalary as PFEarnings,SalDet.HalfNightAmt,SalDet.FullNightAmt,SalDet.SpinningAmt,SalDet.DayIncentive,SalDet.ThreesidedAmt from EmployeeDetails EmpDet inner Join SalaryDetails SalDet on EmpDet.EmpNo=SalDet.EmpNo " +
    //                    " inner Join MstDepartment as MstDpt on MstDpt.DepartmentCd = EmpDet.Department inner Join OfficialProfile OP on OP.EmpNo=SalDet.EmpNo inner Join SalaryMaster SM on SM.EmpNo=SalDet.EmpNo where " +
    //                    " SalDet.Month='" + ddlMonths.SelectedValue + "' AND SalDet.FinancialYear='" + ddlFinance.SelectedValue + "' and EmpDet.StafforLabor='S' and " +
    //                    " EmpDet.Ccode='" + SessionCcode + "' and EmpDet.Lcode='" + SessionLcode + "' and SalDet.WagesType='" + rbsalary.SelectedValue + "' and SalDet.FromDate = convert(datetime,'" + MyDate1 + "', 105) and SalDet.ToDate = Convert(Datetime,'" + MyDate2 + "', 105)" +
    //                    " And SalDet.Salarythrough='2'";
    //            if (ddldept.SelectedValue != "0" && ddldept.SelectedValue != "")
    //            {
    //                Staff_Bank_Query = Staff_Bank_Query + " and EmpDet.Department='" + ddldept.SelectedValue + "'";
    //            }

    //            if (txtDivision.Text.ToString() != "" && txtDivision.Text.ToString() != "-----Select----")
    //            {
    //                Staff_Bank_Query = Staff_Bank_Query + " and EmpDet.Division='" + txtDivision.Text.ToString() + "'";
    //            }

    //            Staff_Bank_Query = Staff_Bank_Query + " group by SalDet.EmpNo,EmpDet.ExisistingCode,EmpDet.EmpName,EmpDet.Designation,EmpDet.Department,SalDet.Totalworkingdays, " +
    //                    "SalDet.NFh,SalDet.BasicandDA,SalDet.FDA,SalDet.VDA,SalDet.HRA,SalDet.HomeDays, SalDet.Advance,SalDet.Stamp,SalDet.Unioncg,SalDet.Words,SalDet.WorkedDays,SalDet.Month,SalDet.Year,SalDet.LeaveDays,SalDet.SalaryDate,SalDet.allowances1, " +
    //                    " SalDet.allowances2,SalDet.allowances3,SalDet.allowances4,SalDet.allowances5,SalDet.Deduction1,SalDet.Weekoff,SalDet.CL,SalDet.Deduction2, SalDet.Deduction3,SalDet.Deduction4,SalDet.Deduction5,SalDet.Losspay,SalDet.NetPay,SalDet.TotalDeductions,SalDet.GrossEarnings," +
    //                    "SalDet.OverTime,MstDpt.DepartmentNm,SalDet.ProvidentFund,SalDet.ESI,SalDet.HRA,SalDet.WorkedDays, SalDet.PfSalary, SalDet.HalfNightAmt,SalDet.FullNightAmt,SalDet.SpinningAmt,SalDet.DayIncentive,SalDet.ThreesidedAmt,EmpDet.OldID,MstDpt.DepartmentNm,SM.Base,SM.PFS Order by MstDpt.DepartmentNm,OrderToken Asc";
    //            Staff_Cash_Query = "Select '' as OTHours,SalDet.EmpNo,EmpDet.ExisistingCode,EmpDet.EmpName,EmpDet.Designation,EmpDet.Department,SalDet.Totalworkingdays, " +
    //                    " SalDet.NFh,SalDet.BasicandDA,(SalDet.BasicandDA - SalDet.ESI) as NetSalary,SalDet.FDA,SalDet.VDA,SalDet.HRA, SalDet.Advance,SalDet.Stamp,SalDet.Unioncg,(SalDet.WorkedDays + SalDet.NFh) as tot, " +
    //                    " CAST(EmpDet.ExisistingCode AS int) as OrderToken," +
    //                    " SalDet.Words,SalDet.WorkedDays,SalDet.Month,SalDet.Year,SalDet.LeaveDays,SalDet.SalaryDate,SalDet.allowances1," +
    //                    " SalDet.allowances2,SalDet.allowances3,SalDet.allowances4,SalDet.allowances5,SalDet.Deduction1,SalDet.Weekoff,SalDet.CL,SalDet.Deduction2, " +
    //                    " SalDet.Deduction3,SalDet.Deduction4,SalDet.Deduction5,SalDet.Deduction5,SalDet.HomeDays,SalDet.Losspay,SalDet.NetPay,SalDet.TotalDeductions,SalDet.GrossEarnings,EmpDet.OldID,MstDpt.DepartmentNm,SM.Base,SM.PFS,  " +
    //                    " SalDet.OverTime,MstDpt.DepartmentNm,SalDet.ProvidentFund,SalDet.ESI,SalDet.HRA,SalDet.WorkedDays,sum(SalDet.NetPay - (SalDet.GrossEarnings - SalDet.TotalDeductions)) as Roundoff," +
    //                    " SalDet.PfSalary as PFEarnings,SalDet.HalfNightAmt,SalDet.FullNightAmt,SalDet.SpinningAmt,SalDet.DayIncentive,SalDet.ThreesidedAmt from EmployeeDetails EmpDet inner Join SalaryDetails SalDet on EmpDet.EmpNo=SalDet.EmpNo " +
    //                    " inner Join MstDepartment as MstDpt on MstDpt.DepartmentCd = EmpDet.Department inner Join OfficialProfile OP on OP.EmpNo=SalDet.EmpNo inner Join SalaryMaster SM on SM.EmpNo=SalDet.EmpNo where " +
    //                    " SalDet.Month='" + ddlMonths.SelectedValue + "' AND SalDet.FinancialYear='" + ddlFinance.SelectedValue + "' and EmpDet.StafforLabor='S' and " +
    //                    " EmpDet.Ccode='" + SessionCcode + "' and EmpDet.Lcode='" + SessionLcode + "' and SalDet.WagesType='" + rbsalary.SelectedValue + "' and SalDet.FromDate = convert(datetime,'" + MyDate1 + "', 105) and SalDet.ToDate = Convert(Datetime,'" + MyDate2 + "', 105)" +
    //                    " And SalDet.Salarythrough='1'";
    //            if (ddldept.SelectedValue != "0" && ddldept.SelectedValue != "")
    //            {
    //                Staff_Cash_Query = Staff_Cash_Query + " and EmpDet.Department='" + ddldept.SelectedValue + "'";
    //            }
    //            if (txtDivision.Text.ToString() != "" && txtDivision.Text.ToString() != "-----Select----")
    //            {
    //                Staff_Cash_Query = Staff_Cash_Query + " and EmpDet.Division='" + txtDivision.Text.ToString() + "'";
    //            }
    //            Staff_Cash_Query = Staff_Cash_Query + " group by SalDet.EmpNo,EmpDet.ExisistingCode,EmpDet.EmpName,EmpDet.Designation,EmpDet.Department,SalDet.Totalworkingdays, " +
    //                    "SalDet.NFh,SalDet.BasicandDA,SalDet.FDA,SalDet.VDA,SalDet.HRA,SalDet.HomeDays, SalDet.Advance,SalDet.Stamp,SalDet.Unioncg,SalDet.Words,SalDet.WorkedDays,SalDet.Month,SalDet.Year,SalDet.LeaveDays,SalDet.SalaryDate,SalDet.allowances1, " +
    //                    " SalDet.allowances2,SalDet.allowances3,SalDet.allowances4,SalDet.allowances5,SalDet.Deduction1,SalDet.Weekoff,SalDet.CL,SalDet.Deduction2, SalDet.Deduction3,SalDet.Deduction4,SalDet.Deduction5,SalDet.Losspay,SalDet.NetPay,SalDet.TotalDeductions,SalDet.GrossEarnings," +
    //                    "SalDet.OverTime,MstDpt.DepartmentNm,SalDet.ProvidentFund,SalDet.ESI,SalDet.HRA,SalDet.WorkedDays, SalDet.PfSalary, SalDet.HalfNightAmt,SalDet.FullNightAmt,SalDet.SpinningAmt,SalDet.DayIncentive,SalDet.ThreesidedAmt,EmpDet.OldID,MstDpt.DepartmentNm,SM.Base,SM.PFS Order by MstDpt.DepartmentNm,OrderToken Asc";

    //            Labour_Bank_Query = "Select '' as OTHours,SalDet.EmpNo,EmpDet.ExisistingCode,EmpDet.EmpName,EmpDet.Designation,EmpDet.Department,SalDet.Totalworkingdays, " +
    //                    " SalDet.NFh,SalDet.BasicandDA,(SalDet.BasicandDA - SalDet.ESI) as NetSalary,SalDet.FDA,SalDet.VDA,SalDet.HRA, SalDet.Advance,SalDet.Stamp,SalDet.Unioncg,(SalDet.WorkedDays + SalDet.NFh) as tot, " +
    //                    " CAST(EmpDet.ExisistingCode AS int) as OrderToken," +
    //                    " SalDet.Words,SalDet.WorkedDays,SalDet.Month,SalDet.Year,SalDet.LeaveDays,SalDet.SalaryDate,SalDet.allowances1," +
    //                    " SalDet.allowances2,SalDet.allowances3,SalDet.allowances4,SalDet.allowances5,SalDet.Deduction1,SalDet.Weekoff,SalDet.CL,SalDet.Deduction2, " +
    //                    " SalDet.Deduction3,SalDet.Deduction4,SalDet.Deduction5,SalDet.Deduction5,SalDet.HomeDays,SalDet.Losspay,SalDet.NetPay,SalDet.TotalDeductions,SalDet.GrossEarnings,EmpDet.OldID,MstDpt.DepartmentNm,SM.Base,SM.PFS,  " +
    //                    " SalDet.OverTime,MstDpt.DepartmentNm,SalDet.ProvidentFund,SalDet.ESI,SalDet.HRA,SalDet.WorkedDays,sum(SalDet.NetPay - (SalDet.GrossEarnings - SalDet.TotalDeductions)) as Roundoff," +
    //                    " SalDet.PfSalary as PFEarnings,SalDet.HalfNightAmt,SalDet.FullNightAmt,SalDet.SpinningAmt,SalDet.DayIncentive,SalDet.ThreesidedAmt from EmployeeDetails EmpDet inner Join SalaryDetails SalDet on EmpDet.EmpNo=SalDet.EmpNo " +
    //                    " inner Join MstDepartment as MstDpt on MstDpt.DepartmentCd = EmpDet.Department inner Join OfficialProfile OP on OP.EmpNo=SalDet.EmpNo inner Join SalaryMaster SM on SM.EmpNo=SalDet.EmpNo where " +
    //                    " SalDet.Month='" + ddlMonths.SelectedValue + "' AND SalDet.FinancialYear='" + ddlFinance.SelectedValue + "' and EmpDet.StafforLabor='L' and " +
    //                    " EmpDet.Ccode='" + SessionCcode + "' and EmpDet.Lcode='" + SessionLcode + "' and SalDet.WagesType='" + rbsalary.SelectedValue + "' and SalDet.FromDate = convert(datetime,'" + MyDate1 + "', 105) and SalDet.ToDate = Convert(Datetime,'" + MyDate2 + "', 105)" +
    //                    " And SalDet.Salarythrough='2'";
    //            if (ddldept.SelectedValue != "0" && ddldept.SelectedValue != "")
    //            {
    //                Labour_Bank_Query = Labour_Bank_Query + " and EmpDet.Department='" + ddldept.SelectedValue + "'";
    //            }
    //            if (txtDivision.Text.ToString() != "" && txtDivision.Text.ToString() != "-----Select----")
    //            {
    //                Labour_Bank_Query = Labour_Bank_Query + " and EmpDet.Division='" + txtDivision.Text.ToString() + "'";
    //            }
    //            Labour_Bank_Query = Labour_Bank_Query + " group by SalDet.EmpNo,EmpDet.ExisistingCode,EmpDet.EmpName,EmpDet.Designation,EmpDet.Department,SalDet.Totalworkingdays, " +
    //                    "SalDet.NFh,SalDet.BasicandDA,SalDet.FDA,SalDet.VDA,SalDet.HRA,SalDet.HomeDays, SalDet.Advance,SalDet.Stamp,SalDet.Unioncg,SalDet.Words,SalDet.WorkedDays,SalDet.Month,SalDet.Year,SalDet.LeaveDays,SalDet.SalaryDate,SalDet.allowances1, " +
    //                    " SalDet.allowances2,SalDet.allowances3,SalDet.allowances4,SalDet.allowances5,SalDet.Deduction1,SalDet.Weekoff,SalDet.CL,SalDet.Deduction2, SalDet.Deduction3,SalDet.Deduction4,SalDet.Deduction5,SalDet.Losspay,SalDet.NetPay,SalDet.TotalDeductions,SalDet.GrossEarnings," +
    //                    "SalDet.OverTime,MstDpt.DepartmentNm,SalDet.ProvidentFund,SalDet.ESI,SalDet.HRA,SalDet.WorkedDays, SalDet.PfSalary, SalDet.HalfNightAmt,SalDet.FullNightAmt,SalDet.SpinningAmt,SalDet.DayIncentive,SalDet.ThreesidedAmt,EmpDet.OldID,MstDpt.DepartmentNm,SM.Base,SM.PFS Order by MstDpt.DepartmentNm,OrderToken Asc";
    //            Labour_Cash_Query = "Select '' as OTHours,SalDet.EmpNo,EmpDet.ExisistingCode,EmpDet.EmpName,EmpDet.Designation,EmpDet.Department,SalDet.Totalworkingdays, " +
    //                    " SalDet.NFh,SalDet.BasicandDA,(SalDet.BasicandDA - SalDet.ESI) as NetSalary,SalDet.FDA,SalDet.VDA,SalDet.HRA, SalDet.Advance,SalDet.Stamp,SalDet.Unioncg,(SalDet.WorkedDays + SalDet.NFh) as tot, " +
    //                    " CAST(EmpDet.ExisistingCode AS int) as OrderToken," +
    //                    " SalDet.Words,SalDet.WorkedDays,SalDet.Month,SalDet.Year,SalDet.LeaveDays,SalDet.SalaryDate,SalDet.allowances1," +
    //                    " SalDet.allowances2,SalDet.allowances3,SalDet.allowances4,SalDet.allowances5,SalDet.Deduction1,SalDet.Weekoff,SalDet.CL,SalDet.Deduction2, " +
    //                    " SalDet.Deduction3,SalDet.Deduction4,SalDet.Deduction5,SalDet.Deduction5,SalDet.HomeDays,SalDet.Losspay,SalDet.NetPay,SalDet.TotalDeductions,SalDet.GrossEarnings,EmpDet.OldID,MstDpt.DepartmentNm,SM.Base,SM.PFS,  " +
    //                    " SalDet.OverTime,MstDpt.DepartmentNm,SalDet.ProvidentFund,SalDet.ESI,SalDet.HRA,SalDet.WorkedDays,sum(SalDet.NetPay - (SalDet.GrossEarnings - SalDet.TotalDeductions)) as Roundoff," +
    //                    " SalDet.PfSalary as PFEarnings,SalDet.HalfNightAmt,SalDet.FullNightAmt,SalDet.SpinningAmt,SalDet.DayIncentive,SalDet.ThreesidedAmt from EmployeeDetails EmpDet inner Join SalaryDetails SalDet on EmpDet.EmpNo=SalDet.EmpNo " +
    //                    " inner Join MstDepartment as MstDpt on MstDpt.DepartmentCd = EmpDet.Department inner Join OfficialProfile OP on OP.EmpNo=SalDet.EmpNo inner Join SalaryMaster SM on SM.EmpNo=SalDet.EmpNo where " +
    //                    " SalDet.Month='" + ddlMonths.SelectedValue + "' AND SalDet.FinancialYear='" + ddlFinance.SelectedValue + "' and EmpDet.StafforLabor='L' and " +
    //                    " EmpDet.Ccode='" + SessionCcode + "' and EmpDet.Lcode='" + SessionLcode + "' and SalDet.WagesType='" + rbsalary.SelectedValue + "' and SalDet.FromDate = convert(datetime,'" + MyDate1 + "', 105) and SalDet.ToDate = Convert(Datetime,'" + MyDate2 + "', 105)" +
    //                    " And SalDet.Salarythrough='1'";
    //            if (ddldept.SelectedValue != "0" && ddldept.SelectedValue != "")
    //            {
    //                Labour_Cash_Query = Labour_Cash_Query + " and EmpDet.Department='" + ddldept.SelectedValue + "'";
    //            }
    //            if (txtDivision.Text.ToString() != "" && txtDivision.Text.ToString() != "-----Select----")
    //            {
    //                Labour_Cash_Query = Labour_Cash_Query + " and EmpDet.Division='" + txtDivision.Text.ToString() + "'";
    //            }
    //            Labour_Cash_Query = Labour_Cash_Query + " group by SalDet.EmpNo,EmpDet.ExisistingCode,EmpDet.EmpName,EmpDet.Designation,EmpDet.Department,SalDet.Totalworkingdays, " +
    //                    "SalDet.NFh,SalDet.BasicandDA,SalDet.FDA,SalDet.VDA,SalDet.HRA,SalDet.HomeDays, SalDet.Advance,SalDet.Stamp,SalDet.Unioncg,SalDet.Words,SalDet.WorkedDays,SalDet.Month,SalDet.Year,SalDet.LeaveDays,SalDet.SalaryDate,SalDet.allowances1, " +
    //                    " SalDet.allowances2,SalDet.allowances3,SalDet.allowances4,SalDet.allowances5,SalDet.Deduction1,SalDet.Weekoff,SalDet.CL,SalDet.Deduction2, SalDet.Deduction3,SalDet.Deduction4,SalDet.Deduction5,SalDet.Losspay,SalDet.NetPay,SalDet.TotalDeductions,SalDet.GrossEarnings," +
    //                    "SalDet.OverTime,MstDpt.DepartmentNm,SalDet.ProvidentFund,SalDet.ESI,SalDet.HRA,SalDet.WorkedDays, SalDet.PfSalary, SalDet.HalfNightAmt,SalDet.FullNightAmt,SalDet.SpinningAmt,SalDet.DayIncentive,SalDet.ThreesidedAmt,EmpDet.OldID,MstDpt.DepartmentNm,SM.Base,SM.PFS Order by MstDpt.DepartmentNm,OrderToken Asc";
    //            //Staff_Bank_Query = ""; Staff_Cash_Query = "";

    //        }

    //        SqlCommand cmd = new SqlCommand(query, con);
    //        DataTable dt_1 = new DataTable();
    //        SqlDataAdapter sda = new SqlDataAdapter(cmd);
    //        //DataSet ds1 = new DataSet();
    //        con.Open();
    //        sda.Fill(dt_1);
    //        con.Close();
    //        gvSalary.DataSource = dt_1;
    //        gvSalary.DataBind();
    //        foreach (GridViewRow gvsal in gvSalary.Rows)
    //        {
    //            Label lbl_EmpNo = (Label)gvsal.FindControl("lblEmpNo");
    //            Label lbl_OTHours = (Label)gvsal.FindControl("lblOThours");
    //            string qry_ot = "";
    //            if (rbsalary.SelectedValue == "2")
    //            {
    //                qry_ot = "Select NoHrs from OverTime where EmpNo='" + lbl_EmpNo.Text.Trim() + "' and Lcode='" + SessionLcode + "' and Ccode='" + SessionCcode + "' and Month='" + ddlMonths.SelectedValue + "' and Financialyr='" + ddlFinance.SelectedValue + "'";
    //            }
    //            else
    //            {
    //                qry_ot = "Select NoHrs from OverTime where EmpNo='" + lbl_EmpNo.Text.Trim() + "' and Lcode='" + SessionLcode + "' and Ccode='" + SessionCcode + "' and Month='" + ddlMonths.SelectedValue + "' and Financialyr='" + ddlFinance.SelectedValue + "'" +
    //                                " and convert(Datetime, FromDate, 105)=convert(Datetime,'" + MyDate1 + "', 105) and convert(Datetime, ToDate, 105)=convert(datetime,'" + MyDate2 + "', 105)";

    //            }
    //            SqlCommand cmd_ot = new SqlCommand(qry_ot, con);
    //            con.Open();
    //            string val_ot = Convert.ToString(cmd_ot.ExecuteScalar());
    //            con.Close();
    //            if (val_ot.Trim() == "")
    //            {
    //                lbl_OTHours.Text = "0";
    //            }
    //            else
    //            {
    //                lbl_OTHours.Text = val_ot;
    //            }
    //        }
    //        string attachment = "attachment;filename=SalaryDetails.xls";
    //        Response.ClearContent();
    //        Response.AddHeader("content-disposition", attachment);
    //        Response.ContentType = "application/ms-excel";
    //        DataTable dt = new DataTable();
    //        dt = objdata.Company_retrive(SessionCcode, SessionLcode);
    //        if (dt.Rows.Count > 0)
    //        {
    //            CmpName = dt.Rows[0]["Cname"].ToString();
    //            Cmpaddress = (dt.Rows[0]["Address1"].ToString() + ", " + dt.Rows[0]["Address2"].ToString() + ", " + dt.Rows[0]["Location"].ToString() + "-" + dt.Rows[0]["Pincode"].ToString());
    //        }

    //        StringWriter stw = new StringWriter();
    //        HtmlTextWriter htextw = new HtmlTextWriter(stw);
    //        gvSalary.RenderControl(htextw);
    //        Response.Write("<table style='font-weight:bold;'>");
    //        Response.Write("<tr align='Center' style='font-size:18.0pt; text-decoration:underline;'>");
    //        Response.Write("<td colspan='31'>");
    //        //Response.Write("" + CmpName + " - PAYSLIP REPORT");
    //        Response.Write("MURUGAN TEXTILES");
    //        Response.Write("</td>");
    //        Response.Write("</tr>");
    //        Response.Write("<tr align='Center' style='font-size:12.0pt; text-decoration:underline;'>");
    //        Response.Write("<td colspan='31'>");
    //        Response.Write("" + SessionLcode + "");
    //        Response.Write("</td>");
    //        Response.Write("</tr>");
    //        Response.Write("<tr align='Center' style='font-size:12.0pt; text-decoration:underline;'>");
    //        Response.Write("<td colspan='31'>");
    //        Response.Write("" + Cmpaddress + "");
    //        Response.Write("</td>");
    //        Response.Write("</tr>");
    //        if (rbsalary.SelectedValue == "2")
    //        {
    //            Response.Write("<tr align='Center' style='font-size:12.0pt; text-decoration:underline;'>");
    //            Response.Write("<td colspan='31'>");
    //            Response.Write("Salary Month of " + ddlMonths.SelectedValue + " - " + YR);
    //            Response.Write("</td>");
    //            Response.Write("</tr>");
    //        }
    //        else
    //        {
    //            Response.Write("<tr align='Center' style='font-size:12.0pt; text-decoration:underline;'>");
    //            Response.Write("<td colspan='31'>");
    //            Response.Write("Salary Month of " + txtfrom.Text + " - " + txtTo.Text);
    //            Response.Write("</td>");
    //            Response.Write("</tr>");
    //        }
    //        Response.Write("</table>");


    //        //PAYSLIP DESIGN IN EXCEL
    //        string Check_Heading_Add_OR_Not = "";
    //        Int32 Grand_Total_Count = 6;
    //        Int32 Grand_From_Count = 0;
    //        Int32 Grand_To_Count = 0;

    //        //BANK STAFF Payslip Design
    //        cmd = new SqlCommand(Staff_Bank_Query, con);
    //        dt_1 = new DataTable();
    //        sda = new SqlDataAdapter(cmd);
    //        //DataSet ds1 = new DataSet();
    //        con.Open();
    //        sda.Fill(dt_1);
    //        con.Close();
    //        //Fill OT Hours            
    //        for (int i = 0; i < dt_1.Rows.Count; i++)
    //        {
    //            string EmpNo = dt_1.Rows[i]["EmpNo"].ToString();
    //            string OTHours = "";
    //            string qry_ot = "";
    //            if (rbsalary.SelectedValue == "2")
    //            {
    //                qry_ot = "Select NoHrs from OverTime where EmpNo='" + EmpNo + "' and Lcode='" + SessionLcode + "' and Ccode='" + SessionCcode + "' and Month='" + ddlMonths.SelectedValue + "' and Financialyr='" + ddlFinance.SelectedValue + "'";
    //            }
    //            else
    //            {
    //                qry_ot = "Select NoHrs from OverTime where EmpNo='" + EmpNo + "' and Lcode='" + SessionLcode + "' and Ccode='" + SessionCcode + "' and Month='" + ddlMonths.SelectedValue + "' and Financialyr='" + ddlFinance.SelectedValue + "'" +
    //                                " and convert(Datetime, FromDate, 105)=convert(Datetime,'" + MyDate1 + "', 105) and convert(Datetime, ToDate, 105)=convert(datetime,'" + MyDate2 + "', 105)";

    //            }
    //            SqlCommand cmd_ot = new SqlCommand(qry_ot, con);
    //            con.Open();
    //            string val_ot = Convert.ToString(cmd_ot.ExecuteScalar());
    //            con.Close();
    //            if (val_ot.Trim() == "")
    //            {
    //                OTHours = "0".ToString();
    //            }
    //            else
    //            {
    //                OTHours = val_ot.ToString();
    //            }
    //            dt_1.Rows[i]["OTHours"] = OTHours.ToString();
    //        }

    //        for (int i = 0; i < dt_1.Rows.Count; i++) //Staff Bank Payslip Add
    //        {
    //            Response.Write("<table border='1'>");
    //            Response.Write("<tr>");
    //            if (i == 0)
    //            {
    //                Check_Heading_Add_OR_Not = "1";
    //                SI_Count = 1;
    //                Grand_From_Count = 7;
    //                Department_Name_Check = dt_1.Rows[i]["DepartmentNm"].ToString();
    //                Response.Write("<td colspan='5' align='left' style='font-weight:bold;'>STAFFS/LABOUR      : STAFFS</td><td colspan='6' align='center' style='font-weight:bold;'>DEPARTMENT            : " + dt_1.Rows[i]["DepartmentNm"].ToString() + "</td><td colspan='20' align='left' style='font-weight:bold;'>SALARY THROUGH       : BANK</td>");
    //                Response.Write("<tr align='center' valign='center' style='font-weight:bold;'>");
    //                Response.Write("<td>Si. No</td><td>Emp No</td><td>Ticket No</td><td>OldID</td><td>Name</td><td>Working Days</td><td>CL</td><td>Week Off</td><td>OT Hours</td><td>Fixed Salary</td><td>Fixed OT Salary</td><td>Base</td><td>P.F</td><td>ESI</td><td>Advance</td><td>Allowance 1</td><td>Allowance 2</td><td>Allowance 3</td><td>Allowance 4</td><td>Allowance 5</td><td>Deduction 1</td><td>Deduction 2</td><td>Deduction 3</td><td>Deduction 4</td><td>Deduction 5</td><td>LOP</td><td>Total Deduction</td><td>Net Salary</td><td>OT</td><td>Net Amount</td><td style='width: 10.5px;' width='400'>Signature     </td>");
    //                Response.Write("</tr><tr>");
    //                Response.Write("<td>" + SI_Count.ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["EmpNo"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["ExisistingCode"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["OldID"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["EmpName"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["WorkedDays"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["CL"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["Weekoff"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["OTHours"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["Base"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["PFS"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["BasicandDA"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["ProvidentFund"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["ESI"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["Advance"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["allowances1"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["allowances2"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["allowances3"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["allowances4"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["allowances5"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["Deduction1"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["Deduction2"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["Deduction3"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["Deduction4"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["Deduction5"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["Losspay"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["TotalDeductions"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["NetSalary"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["OverTime"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["NetPay"].ToString() + "</td>");
    //            }
    //            else
    //            {
    //                if (Department_Name_Check == dt_1.Rows[i]["DepartmentNm"].ToString())
    //                {
    //                    Response.Write("<td>" + SI_Count.ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["EmpNo"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["ExisistingCode"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["OldID"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["EmpName"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["WorkedDays"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["CL"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Weekoff"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["OTHours"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Base"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["PFS"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["BasicandDA"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["ProvidentFund"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["ESI"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Advance"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["allowances1"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["allowances2"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["allowances3"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["allowances4"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["allowances5"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Deduction1"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Deduction2"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Deduction3"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Deduction4"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Deduction5"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Losspay"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["TotalDeductions"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["NetSalary"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["OverTime"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["NetPay"].ToString() + "</td>");
    //                    Response.Write("<td></td>");
    //                }
    //                else
    //                {
    //                    if (SI_Count == 2)
    //                    {
    //                        Grand_To_Count = Grand_From_Count;
    //                    }
    //                    else
    //                    {
    //                        Grand_To_Count = SI_Count - 1;
    //                        Grand_To_Count = Grand_From_Count + Grand_To_Count;
    //                        Grand_To_Count = Grand_To_Count - 1;
    //                    }
    //                    Response.Write("<td colspan='5' align='right' style='font-size:12.0pt;font-weight:bold;'>Grand Total</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(F" + Grand_From_Count.ToString() + ":F" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(G" + Grand_From_Count.ToString() + ":G" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(H" + Grand_From_Count.ToString() + ":H" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(I" + Grand_From_Count.ToString() + ":I" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(J" + Grand_From_Count.ToString() + ":J" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(K" + Grand_From_Count.ToString() + ":K" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(L" + Grand_From_Count.ToString() + ":L" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(M" + Grand_From_Count.ToString() + ":M" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(N" + Grand_From_Count.ToString() + ":N" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(O" + Grand_From_Count.ToString() + ":O" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(P" + Grand_From_Count.ToString() + ":P" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(Q" + Grand_From_Count.ToString() + ":Q" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(R" + Grand_From_Count.ToString() + ":R" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(S" + Grand_From_Count.ToString() + ":S" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(T" + Grand_From_Count.ToString() + ":T" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(U" + Grand_From_Count.ToString() + ":U" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(V" + Grand_From_Count.ToString() + ":V" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(W" + Grand_From_Count.ToString() + ":W" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(X" + Grand_From_Count.ToString() + ":X" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(Y" + Grand_From_Count.ToString() + ":Y" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(Z" + Grand_From_Count.ToString() + ":Z" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(AA" + Grand_From_Count.ToString() + ":AA" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(AB" + Grand_From_Count.ToString() + ":AB" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(AC" + Grand_From_Count.ToString() + ":AC" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(AD" + Grand_From_Count.ToString() + ":AD" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td></td></tr></table><table border='1'><tr>");


    //                    Grand_From_Count = Grand_To_Count + 4;
    //                    SI_Count = 1;
    //                    Department_Name_Check = dt_1.Rows[i]["DepartmentNm"].ToString();
    //                    Response.Write("<td colspan='31'></td></tr></table><table border='1'><tr style='font-weight:bold;'>");
    //                    Response.Write("<td colspan='5' align='left' style='font-weight:bold;'>STAFFS/LABOUR      : STAFFS</td><td colspan='6' align='center' style='font-weight:bold;'>DEPARTMENT            : " + dt_1.Rows[i]["DepartmentNm"].ToString() + "</td><td colspan='20' align='left' style='font-weight:bold;'>SALARY THROUGH       : BANK</td></tr><tr>");
    //                    Response.Write("<td>" + SI_Count.ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["EmpNo"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["ExisistingCode"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["OldID"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["EmpName"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["WorkedDays"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["CL"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Weekoff"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["OTHours"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Base"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["PFS"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["BasicandDA"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["ProvidentFund"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["ESI"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Advance"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["allowances1"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["allowances2"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["allowances3"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["allowances4"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["allowances5"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Deduction1"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Deduction2"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Deduction3"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Deduction4"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Deduction5"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Losspay"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["TotalDeductions"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["NetSalary"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["OverTime"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["NetPay"].ToString() + "</td>");
    //                    Response.Write("<td></td>");
    //                }
    //            }
    //            Response.Write("</tr>");
    //            Response.Write("</table>");
    //            SI_Count++;
    //        }
    //        //GRAND Total
    //        if (dt_1.Rows.Count.ToString() != "0")
    //        {
    //            if (SI_Count == 2)
    //            {
    //                Grand_To_Count = Grand_From_Count;
    //            }
    //            else
    //            {
    //                Grand_To_Count = SI_Count - 1;
    //                Grand_To_Count = Grand_From_Count + Grand_To_Count;
    //                Grand_To_Count = Grand_To_Count - 1;
    //            }
    //            Response.Write("<table border='1'><tr style='font-size:12.0pt;font-weight:bold;'>");
    //            Response.Write("<td colspan='5' align='right'>Grand Total</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(F" + Grand_From_Count.ToString() + ":F" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(G" + Grand_From_Count.ToString() + ":G" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(H" + Grand_From_Count.ToString() + ":H" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(I" + Grand_From_Count.ToString() + ":I" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(J" + Grand_From_Count.ToString() + ":J" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(K" + Grand_From_Count.ToString() + ":K" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(L" + Grand_From_Count.ToString() + ":L" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(M" + Grand_From_Count.ToString() + ":M" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(N" + Grand_From_Count.ToString() + ":N" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(O" + Grand_From_Count.ToString() + ":O" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(P" + Grand_From_Count.ToString() + ":P" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(Q" + Grand_From_Count.ToString() + ":Q" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(R" + Grand_From_Count.ToString() + ":R" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(S" + Grand_From_Count.ToString() + ":S" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(T" + Grand_From_Count.ToString() + ":T" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(U" + Grand_From_Count.ToString() + ":U" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(V" + Grand_From_Count.ToString() + ":V" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(W" + Grand_From_Count.ToString() + ":W" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(X" + Grand_From_Count.ToString() + ":X" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(Y" + Grand_From_Count.ToString() + ":Y" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(Z" + Grand_From_Count.ToString() + ":Z" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(AA" + Grand_From_Count.ToString() + ":AA" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(AB" + Grand_From_Count.ToString() + ":AB" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(AC" + Grand_From_Count.ToString() + ":AC" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(AD" + Grand_From_Count.ToString() + ":AD" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td></td></tr></table>");
    //            Grand_From_Count = Grand_To_Count + 4;
    //        }

    //        //CASH STAFF Payslip Design
    //        cmd = new SqlCommand(Staff_Cash_Query, con);
    //        dt_1 = new DataTable();
    //        sda = new SqlDataAdapter(cmd);
    //        //DataSet ds1 = new DataSet();
    //        con.Open();
    //        sda.Fill(dt_1);
    //        con.Close();
    //        //Fill OT Hours            
    //        for (int i = 0; i < dt_1.Rows.Count; i++)
    //        {
    //            string EmpNo = dt_1.Rows[i]["EmpNo"].ToString();
    //            string OTHours = "";
    //            string qry_ot = "";
    //            if (rbsalary.SelectedValue == "2")
    //            {
    //                qry_ot = "Select NoHrs from OverTime where EmpNo='" + EmpNo + "' and Lcode='" + SessionLcode + "' and Ccode='" + SessionCcode + "' and Month='" + ddlMonths.SelectedValue + "' and Financialyr='" + ddlFinance.SelectedValue + "'";
    //            }
    //            else
    //            {
    //                qry_ot = "Select NoHrs from OverTime where EmpNo='" + EmpNo + "' and Lcode='" + SessionLcode + "' and Ccode='" + SessionCcode + "' and Month='" + ddlMonths.SelectedValue + "' and Financialyr='" + ddlFinance.SelectedValue + "'" +
    //                                " and convert(Datetime, FromDate, 105)=convert(Datetime,'" + MyDate1 + "', 105) and convert(Datetime, ToDate, 105)=convert(datetime,'" + MyDate2 + "', 105)";

    //            }
    //            SqlCommand cmd_ot = new SqlCommand(qry_ot, con);
    //            con.Open();
    //            string val_ot = Convert.ToString(cmd_ot.ExecuteScalar());
    //            con.Close();
    //            if (val_ot.Trim() == "")
    //            {
    //                OTHours = "0".ToString();
    //            }
    //            else
    //            {
    //                OTHours = val_ot.ToString();
    //            }
    //            dt_1.Rows[i]["OTHours"] = OTHours.ToString();
    //        }

    //        for (int i = 0; i < dt_1.Rows.Count; i++) //Staff CASH Payslip Add
    //        {
    //            Response.Write("<table border='1'>");
    //            Response.Write("<tr>");
    //            if (i == 0)
    //            {
    //                Department_Name_Check = dt_1.Rows[i]["DepartmentNm"].ToString();
    //                if (Check_Heading_Add_OR_Not == "")
    //                {
    //                    Check_Heading_Add_OR_Not = "1";
    //                    Grand_From_Count = 7;
    //                    Response.Write("<td colspan='5' align='left' style='font-weight:bold;'>STAFFS/LABOUR      : STAFFS</td><td colspan='6' align='center' style='font-weight:bold;'>DEPARTMENT            : " + dt_1.Rows[i]["DepartmentNm"].ToString() + "</td><td colspan='20' align='left' style='font-weight:bold;'>SALARY THROUGH       : CASH</td>");
    //                    Response.Write("<tr align='center' valign='center' style='font-weight:bold;'>");
    //                    Response.Write("<td>Si. No</td><td>Emp No</td><td>Ticket No</td><td>OldID</td><td>Name</td><td>Working Days</td><td>CL</td><td>Week Off</td><td>OT Hours</td><td>Fixed Salary</td><td>Fixed OT Salary</td><td>Base</td><td>P.F</td><td>ESI</td><td>Advance</td><td>Allowance 1</td><td>Allowance 2</td><td>Allowance 3</td><td>Allowance 4</td><td>Allowance 5</td><td>Deduction 1</td><td>Deduction 2</td><td>Deduction 3</td><td>Deduction 4</td><td>Deduction 5</td><td>LOP</td><td>Total Deduction</td><td>Net Salary</td><td>OT</td><td>Net Amount</td><td>Signature     </td>");
    //                    Response.Write("</tr><tr>");
    //                }
    //                else
    //                {
    //                    Response.Write("<td colspan='31'></td></tr></table>");
    //                    Response.Write("<table border='1'><tr style='font-weight:bold;'><td colspan='5' align='left' style='font-weight:bold;'>STAFFS/LABOUR      : STAFFS</td><td colspan='6' align='center' style='font-weight:bold;'>DEPARTMENT            : " + dt_1.Rows[i]["DepartmentNm"].ToString() + "</td><td colspan='20' align='left' style='font-weight:bold;'>SALARY THROUGH       : CASH</td>");
    //                    Response.Write("</tr><tr>");
    //                }
    //                SI_Count = 1;
    //                Response.Write("<td>" + SI_Count.ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["EmpNo"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["ExisistingCode"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["OldID"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["EmpName"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["WorkedDays"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["CL"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["Weekoff"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["OTHours"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["Base"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["PFS"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["BasicandDA"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["ProvidentFund"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["ESI"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["Advance"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["allowances1"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["allowances2"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["allowances3"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["allowances4"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["allowances5"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["Deduction1"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["Deduction2"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["Deduction3"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["Deduction4"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["Deduction5"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["Losspay"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["TotalDeductions"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["NetSalary"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["OverTime"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["NetPay"].ToString() + "</td>");
    //            }
    //            else
    //            {
    //                if (Department_Name_Check == dt_1.Rows[i]["DepartmentNm"].ToString())
    //                {
    //                    Response.Write("<td>" + SI_Count.ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["EmpNo"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["ExisistingCode"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["OldID"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["EmpName"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["WorkedDays"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["CL"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Weekoff"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["OTHours"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Base"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["PFS"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["BasicandDA"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["ProvidentFund"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["ESI"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Advance"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["allowances1"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["allowances2"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["allowances3"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["allowances4"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["allowances5"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Deduction1"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Deduction2"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Deduction3"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Deduction4"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Deduction5"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Losspay"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["TotalDeductions"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["NetSalary"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["OverTime"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["NetPay"].ToString() + "</td>");
    //                    Response.Write("<td></td>");
    //                }
    //                else
    //                {
    //                    if (SI_Count == 2)
    //                    {
    //                        Grand_To_Count = Grand_From_Count;
    //                    }
    //                    else
    //                    {
    //                        Grand_To_Count = SI_Count - 1;
    //                        Grand_To_Count = Grand_From_Count + Grand_To_Count;
    //                        Grand_To_Count = Grand_To_Count - 1;
    //                    }
    //                    Response.Write("<td colspan='5' align='right' style='font-size:12.0pt;font-weight:bold;'>Grand Total</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(F" + Grand_From_Count.ToString() + ":F" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(G" + Grand_From_Count.ToString() + ":G" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(H" + Grand_From_Count.ToString() + ":H" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(I" + Grand_From_Count.ToString() + ":I" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(J" + Grand_From_Count.ToString() + ":J" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(K" + Grand_From_Count.ToString() + ":K" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(L" + Grand_From_Count.ToString() + ":L" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(M" + Grand_From_Count.ToString() + ":M" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(N" + Grand_From_Count.ToString() + ":N" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(O" + Grand_From_Count.ToString() + ":O" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(P" + Grand_From_Count.ToString() + ":P" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(Q" + Grand_From_Count.ToString() + ":Q" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(R" + Grand_From_Count.ToString() + ":R" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(S" + Grand_From_Count.ToString() + ":S" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(T" + Grand_From_Count.ToString() + ":T" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(U" + Grand_From_Count.ToString() + ":U" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(V" + Grand_From_Count.ToString() + ":V" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(W" + Grand_From_Count.ToString() + ":W" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(X" + Grand_From_Count.ToString() + ":X" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(Y" + Grand_From_Count.ToString() + ":Y" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(Z" + Grand_From_Count.ToString() + ":Z" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(AA" + Grand_From_Count.ToString() + ":AA" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(AB" + Grand_From_Count.ToString() + ":AB" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(AC" + Grand_From_Count.ToString() + ":AC" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(AD" + Grand_From_Count.ToString() + ":AD" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td></td></tr></table><table border='1'><tr>");
    //                    Grand_From_Count = Grand_To_Count + 4;

    //                    SI_Count = 1;
    //                    Department_Name_Check = dt_1.Rows[i]["DepartmentNm"].ToString();
    //                    Response.Write("<td colspan='31'></td></tr></table><table border='1'><tr style='font-weight:bold;'>");
    //                    Response.Write("<td colspan='5' align='left' style='font-weight:bold;'>STAFFS/LABOUR      : STAFFS</td><td colspan='6' align='center' style='font-weight:bold;'>DEPARTMENT            : " + dt_1.Rows[i]["DepartmentNm"].ToString() + "</td><td colspan='20' align='left' style='font-weight:bold;'>SALARY THROUGH       : CASH</td></tr><tr>");
    //                    Response.Write("<td>" + SI_Count.ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["EmpNo"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["ExisistingCode"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["OldID"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["EmpName"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["WorkedDays"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["CL"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Weekoff"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["OTHours"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Base"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["PFS"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["BasicandDA"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["ProvidentFund"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["ESI"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Advance"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["allowances1"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["allowances2"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["allowances3"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["allowances4"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["allowances5"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Deduction1"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Deduction2"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Deduction3"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Deduction4"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Deduction5"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Losspay"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["TotalDeductions"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["NetSalary"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["OverTime"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["NetPay"].ToString() + "</td>");
    //                    Response.Write("<td></td>");
    //                }
    //            }
    //            Response.Write("</tr>");
    //            Response.Write("</table>");
    //            SI_Count++;
    //        }
    //        //GRAND Total
    //        if (dt_1.Rows.Count.ToString() != "0")
    //        {
    //            if (SI_Count == 2)
    //            {
    //                Grand_To_Count = Grand_From_Count;
    //            }
    //            else
    //            {
    //                Grand_To_Count = SI_Count - 1;
    //                Grand_To_Count = Grand_From_Count + Grand_To_Count;
    //                Grand_To_Count = Grand_To_Count - 1;
    //            }
    //            Response.Write("<table border='1'><tr style='font-size:12.0pt;font-weight:bold;'>");
    //            Response.Write("<td colspan='5' align='right'>Grand Total</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(F" + Grand_From_Count.ToString() + ":F" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(G" + Grand_From_Count.ToString() + ":G" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(H" + Grand_From_Count.ToString() + ":H" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(I" + Grand_From_Count.ToString() + ":I" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(J" + Grand_From_Count.ToString() + ":J" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(K" + Grand_From_Count.ToString() + ":K" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(L" + Grand_From_Count.ToString() + ":L" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(M" + Grand_From_Count.ToString() + ":M" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(N" + Grand_From_Count.ToString() + ":N" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(O" + Grand_From_Count.ToString() + ":O" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(P" + Grand_From_Count.ToString() + ":P" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(Q" + Grand_From_Count.ToString() + ":Q" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(R" + Grand_From_Count.ToString() + ":R" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(S" + Grand_From_Count.ToString() + ":S" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(T" + Grand_From_Count.ToString() + ":T" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(U" + Grand_From_Count.ToString() + ":U" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(V" + Grand_From_Count.ToString() + ":V" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(W" + Grand_From_Count.ToString() + ":W" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(X" + Grand_From_Count.ToString() + ":X" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(Y" + Grand_From_Count.ToString() + ":Y" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(Z" + Grand_From_Count.ToString() + ":Z" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(AA" + Grand_From_Count.ToString() + ":AA" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(AB" + Grand_From_Count.ToString() + ":AB" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(AC" + Grand_From_Count.ToString() + ":AC" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(AD" + Grand_From_Count.ToString() + ":AD" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td></td></tr></table>");
    //            Grand_From_Count = Grand_To_Count + 4;
    //        }


    //        //ALL LABOUR PAYSLIP
    //        //BANK LABOUR Payslip Design
    //        cmd = new SqlCommand(Labour_Bank_Query, con);
    //        dt_1 = new DataTable();
    //        sda = new SqlDataAdapter(cmd);
    //        //DataSet ds1 = new DataSet();
    //        con.Open();
    //        sda.Fill(dt_1);
    //        con.Close();
    //        //Fill OT Hours            
    //        for (int i = 0; i < dt_1.Rows.Count; i++)
    //        {
    //            string EmpNo = dt_1.Rows[i]["EmpNo"].ToString();
    //            string OTHours = "";
    //            string qry_ot = "";
    //            if (rbsalary.SelectedValue == "2")
    //            {
    //                qry_ot = "Select NoHrs from OverTime where EmpNo='" + EmpNo + "' and Lcode='" + SessionLcode + "' and Ccode='" + SessionCcode + "' and Month='" + ddlMonths.SelectedValue + "' and Financialyr='" + ddlFinance.SelectedValue + "'";
    //            }
    //            else
    //            {
    //                qry_ot = "Select NoHrs from OverTime where EmpNo='" + EmpNo + "' and Lcode='" + SessionLcode + "' and Ccode='" + SessionCcode + "' and Month='" + ddlMonths.SelectedValue + "' and Financialyr='" + ddlFinance.SelectedValue + "'" +
    //                                " and convert(Datetime, FromDate, 105)=convert(Datetime,'" + MyDate1 + "', 105) and convert(Datetime, ToDate, 105)=convert(datetime,'" + MyDate2 + "', 105)";

    //            }
    //            SqlCommand cmd_ot = new SqlCommand(qry_ot, con);
    //            con.Open();
    //            string val_ot = Convert.ToString(cmd_ot.ExecuteScalar());
    //            con.Close();
    //            if (val_ot.Trim() == "")
    //            {
    //                OTHours = "0".ToString();
    //            }
    //            else
    //            {
    //                OTHours = val_ot.ToString();
    //            }
    //            dt_1.Rows[i]["OTHours"] = OTHours.ToString();
    //        }

    //        for (int i = 0; i < dt_1.Rows.Count; i++) //LABOUR BANK Payslip Add
    //        {
    //            Response.Write("<table border='1'>");
    //            Response.Write("<tr>");
    //            if (i == 0)
    //            {
    //                Department_Name_Check = dt_1.Rows[i]["DepartmentNm"].ToString();
    //                if (Check_Heading_Add_OR_Not == "")
    //                {
    //                    Check_Heading_Add_OR_Not = "1";
    //                    Grand_From_Count = 7;
    //                    Response.Write("<td colspan='5' align='left' style='font-weight:bold;'>STAFFS/LABOUR      : LABOUR</td><td colspan='6' align='center' style='font-weight:bold;'>DEPARTMENT            : " + dt_1.Rows[i]["DepartmentNm"].ToString() + "</td><td colspan='20' align='left' style='font-weight:bold;'>SALARY THROUGH       : BANK</td>");
    //                    Response.Write("<tr align='center' valign='center' style='font-weight:bold;'>");
    //                    Response.Write("<td>Si. No</td><td>Emp No</td><td>Ticket No</td><td>OldID</td><td>Name</td><td>Working Days</td><td>CL</td><td>Week Off</td><td>OT Hours</td><td>Fixed Salary</td><td>Fixed OT Salary</td><td>Base</td><td>P.F</td><td>ESI</td><td>Advance</td><td>Allowance 1</td><td>Allowance 2</td><td>Allowance 3</td><td>Allowance 4</td><td>Allowance 5</td><td>Deduction 1</td><td>Deduction 2</td><td>Deduction 3</td><td>Deduction 4</td><td>Deduction 5</td><td>LOP</td><td>Total Deduction</td><td>Net Salary</td><td>OT</td><td>Net Amount</td><td>Signature     </td>");
    //                    Response.Write("</tr><tr>");
    //                }
    //                else
    //                {
    //                    Response.Write("<td colspan='31'></td></tr></table>");
    //                    Response.Write("<table border='1'><tr style='font-weight:bold;'><td colspan='5' align='left' style='font-weight:bold;'>STAFFS/LABOUR      : LABOUR</td><td colspan='6' align='center' style='font-weight:bold;'>DEPARTMENT            : " + dt_1.Rows[i]["DepartmentNm"].ToString() + "</td><td colspan='20' align='left' style='font-weight:bold;'>SALARY THROUGH       : BANK</td>");
    //                    Response.Write("</tr><tr>");
    //                }
    //                SI_Count = 1;
    //                Response.Write("<td>" + SI_Count.ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["EmpNo"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["ExisistingCode"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["OldID"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["EmpName"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["WorkedDays"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["CL"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["Weekoff"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["OTHours"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["Base"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["PFS"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["BasicandDA"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["ProvidentFund"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["ESI"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["Advance"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["allowances1"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["allowances2"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["allowances3"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["allowances4"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["allowances5"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["Deduction1"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["Deduction2"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["Deduction3"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["Deduction4"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["Deduction5"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["Losspay"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["TotalDeductions"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["NetSalary"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["OverTime"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["NetPay"].ToString() + "</td>");
    //            }
    //            else
    //            {
    //                if (Department_Name_Check == dt_1.Rows[i]["DepartmentNm"].ToString())
    //                {
    //                    Response.Write("<td>" + SI_Count.ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["EmpNo"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["ExisistingCode"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["OldID"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["EmpName"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["WorkedDays"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["CL"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Weekoff"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["OTHours"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Base"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["PFS"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["BasicandDA"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["ProvidentFund"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["ESI"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Advance"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["allowances1"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["allowances2"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["allowances3"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["allowances4"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["allowances5"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Deduction1"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Deduction2"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Deduction3"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Deduction4"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Deduction5"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Losspay"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["TotalDeductions"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["NetSalary"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["OverTime"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["NetPay"].ToString() + "</td>");
    //                    Response.Write("<td></td>");
    //                }
    //                else
    //                {
    //                    if (SI_Count == 2)
    //                    {
    //                        Grand_To_Count = Grand_From_Count;
    //                    }
    //                    else
    //                    {
    //                        Grand_To_Count = SI_Count - 1;
    //                        Grand_To_Count = Grand_From_Count + Grand_To_Count;
    //                        Grand_To_Count = Grand_To_Count - 1;
    //                    }
    //                    Response.Write("<td colspan='5' align='right' style='font-size:12.0pt;font-weight:bold;'>Grand Total</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(F" + Grand_From_Count.ToString() + ":F" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(G" + Grand_From_Count.ToString() + ":G" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(H" + Grand_From_Count.ToString() + ":H" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(I" + Grand_From_Count.ToString() + ":I" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(J" + Grand_From_Count.ToString() + ":J" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(K" + Grand_From_Count.ToString() + ":K" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(L" + Grand_From_Count.ToString() + ":L" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(M" + Grand_From_Count.ToString() + ":M" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(N" + Grand_From_Count.ToString() + ":N" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(O" + Grand_From_Count.ToString() + ":O" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(P" + Grand_From_Count.ToString() + ":P" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(Q" + Grand_From_Count.ToString() + ":Q" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(R" + Grand_From_Count.ToString() + ":R" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(S" + Grand_From_Count.ToString() + ":S" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(T" + Grand_From_Count.ToString() + ":T" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(U" + Grand_From_Count.ToString() + ":U" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(V" + Grand_From_Count.ToString() + ":V" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(W" + Grand_From_Count.ToString() + ":W" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(X" + Grand_From_Count.ToString() + ":X" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(Y" + Grand_From_Count.ToString() + ":Y" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(Z" + Grand_From_Count.ToString() + ":Z" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(AA" + Grand_From_Count.ToString() + ":AA" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(AB" + Grand_From_Count.ToString() + ":AB" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(AC" + Grand_From_Count.ToString() + ":AC" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(AD" + Grand_From_Count.ToString() + ":AD" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td></td></tr></table><table border='1'><tr>");
    //                    Grand_From_Count = Grand_To_Count + 4;

    //                    SI_Count = 1;
    //                    Department_Name_Check = dt_1.Rows[i]["DepartmentNm"].ToString();
    //                    Response.Write("<td colspan='31'></td></tr></table><table border='1'><tr style='font-weight:bold;'>");
    //                    Response.Write("<td colspan='5' align='left' style='font-weight:bold;'>STAFFS/LABOUR      : LABOUR</td><td colspan='6' align='center' style='font-weight:bold;'>DEPARTMENT            : " + dt_1.Rows[i]["DepartmentNm"].ToString() + "</td><td colspan='20' align='left' style='font-weight:bold;'>SALARY THROUGH       : BANK</td></tr><tr>");
    //                    Response.Write("<td>" + SI_Count.ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["EmpNo"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["ExisistingCode"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["OldID"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["EmpName"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["WorkedDays"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["CL"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Weekoff"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["OTHours"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Base"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["PFS"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["BasicandDA"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["ProvidentFund"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["ESI"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Advance"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["allowances1"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["allowances2"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["allowances3"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["allowances4"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["allowances5"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Deduction1"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Deduction2"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Deduction3"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Deduction4"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Deduction5"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Losspay"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["TotalDeductions"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["NetSalary"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["OverTime"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["NetPay"].ToString() + "</td>");
    //                    Response.Write("<td></td>");
    //                }
    //            }
    //            Response.Write("</tr>");
    //            Response.Write("</table>");
    //            SI_Count++;
    //        }
    //        //GRAND Total
    //        if (dt_1.Rows.Count.ToString() != "0")
    //        {
    //            if (SI_Count == 2)
    //            {
    //                Grand_To_Count = Grand_From_Count;
    //            }
    //            else
    //            {
    //                Grand_To_Count = SI_Count - 1;
    //                Grand_To_Count = Grand_From_Count + Grand_To_Count;
    //                Grand_To_Count = Grand_To_Count - 1;
    //            }
    //            Response.Write("<table border='1'><tr style='font-size:12.0pt;font-weight:bold;'>");
    //            Response.Write("<td colspan='5' align='right'>Grand Total</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(F" + Grand_From_Count.ToString() + ":F" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(G" + Grand_From_Count.ToString() + ":G" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(H" + Grand_From_Count.ToString() + ":H" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(I" + Grand_From_Count.ToString() + ":I" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(J" + Grand_From_Count.ToString() + ":J" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(K" + Grand_From_Count.ToString() + ":K" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(L" + Grand_From_Count.ToString() + ":L" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(M" + Grand_From_Count.ToString() + ":M" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(N" + Grand_From_Count.ToString() + ":N" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(O" + Grand_From_Count.ToString() + ":O" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(P" + Grand_From_Count.ToString() + ":P" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(Q" + Grand_From_Count.ToString() + ":Q" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(R" + Grand_From_Count.ToString() + ":R" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(S" + Grand_From_Count.ToString() + ":S" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(T" + Grand_From_Count.ToString() + ":T" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(U" + Grand_From_Count.ToString() + ":U" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(V" + Grand_From_Count.ToString() + ":V" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(W" + Grand_From_Count.ToString() + ":W" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(X" + Grand_From_Count.ToString() + ":X" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(Y" + Grand_From_Count.ToString() + ":Y" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(Z" + Grand_From_Count.ToString() + ":Z" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(AA" + Grand_From_Count.ToString() + ":AA" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(AB" + Grand_From_Count.ToString() + ":AB" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(AC" + Grand_From_Count.ToString() + ":AC" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(AD" + Grand_From_Count.ToString() + ":AD" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td></td></tr></table>");
    //            Grand_From_Count = Grand_To_Count + 4;
    //        }


    //        //CASH LABOUR Payslip Design
    //        cmd = new SqlCommand(Labour_Cash_Query, con);
    //        dt_1 = new DataTable();
    //        sda = new SqlDataAdapter(cmd);
    //        //DataSet ds1 = new DataSet();
    //        con.Open();
    //        sda.Fill(dt_1);
    //        con.Close();
    //        //Fill OT Hours            
    //        for (int i = 0; i < dt_1.Rows.Count; i++)
    //        {
    //            string EmpNo = dt_1.Rows[i]["EmpNo"].ToString();
    //            string OTHours = "";
    //            string qry_ot = "";
    //            if (rbsalary.SelectedValue == "2")
    //            {
    //                qry_ot = "Select NoHrs from OverTime where EmpNo='" + EmpNo + "' and Lcode='" + SessionLcode + "' and Ccode='" + SessionCcode + "' and Month='" + ddlMonths.SelectedValue + "' and Financialyr='" + ddlFinance.SelectedValue + "'";
    //            }
    //            else
    //            {
    //                qry_ot = "Select NoHrs from OverTime where EmpNo='" + EmpNo + "' and Lcode='" + SessionLcode + "' and Ccode='" + SessionCcode + "' and Month='" + ddlMonths.SelectedValue + "' and Financialyr='" + ddlFinance.SelectedValue + "'" +
    //                                " and convert(Datetime, FromDate, 105)=convert(Datetime,'" + MyDate1 + "', 105) and convert(Datetime, ToDate, 105)=convert(datetime,'" + MyDate2 + "', 105)";

    //            }
    //            SqlCommand cmd_ot = new SqlCommand(qry_ot, con);
    //            con.Open();
    //            string val_ot = Convert.ToString(cmd_ot.ExecuteScalar());
    //            con.Close();
    //            if (val_ot.Trim() == "")
    //            {
    //                OTHours = "0".ToString();
    //            }
    //            else
    //            {
    //                OTHours = val_ot.ToString();
    //            }
    //            dt_1.Rows[i]["OTHours"] = OTHours.ToString();
    //        }

    //        for (int i = 0; i < dt_1.Rows.Count; i++) //LABOUR CASH Payslip Add
    //        {
    //            Response.Write("<table border='1'>");
    //            Response.Write("<tr>");
    //            if (i == 0)
    //            {
    //                Department_Name_Check = dt_1.Rows[i]["DepartmentNm"].ToString();
    //                if (Check_Heading_Add_OR_Not == "")
    //                {
    //                    Check_Heading_Add_OR_Not = "1";
    //                    Grand_From_Count = 7;
    //                    Response.Write("<td colspan='5' align='left' style='font-weight:bold;'>STAFFS/LABOUR      : LABOUR</td><td colspan='6' align='center' style='font-weight:bold;'>DEPARTMENT            : " + dt_1.Rows[i]["DepartmentNm"].ToString() + "</td><td colspan='20' align='left' style='font-weight:bold;'>SALARY THROUGH       : CASH</td>");
    //                    Response.Write("<tr align='center' valign='center' style='font-weight:bold;'>");
    //                    Response.Write("<td>Si. No</td><td>Emp No</td><td>Ticket No</td><td>OldID</td><td>Name</td><td>Working Days</td><td>CL</td><td>Week Off</td><td>OT Hours</td><td>Fixed Salary</td><td>Fixed OT Salary</td><td>Base</td><td>P.F</td><td>ESI</td><td>Advance</td><td>Allowance 1</td><td>Allowance 2</td><td>Allowance 3</td><td>Allowance 4</td><td>Allowance 5</td><td>Deduction 1</td><td>Deduction 2</td><td>Deduction 3</td><td>Deduction 4</td><td>Deduction 5</td><td>LOP</td><td>Total Deduction</td><td>Net Salary</td><td>OT</td><td>Net Amount</td><td>Signature     </td>");
    //                    Response.Write("</tr><tr>");
    //                }
    //                else
    //                {
    //                    Response.Write("<td colspan='31'></td></tr></table>");
    //                    Response.Write("<table border='1'><tr style='font-weight:bold;'><td colspan='5' align='left' style='font-weight:bold;'>STAFFS/LABOUR      : LABOUR</td><td colspan='6' align='center' style='font-weight:bold;'>DEPARTMENT            : " + dt_1.Rows[i]["DepartmentNm"].ToString() + "</td><td colspan='20' align='left' style='font-weight:bold;'>SALARY THROUGH       : CASH</td>");
    //                    Response.Write("</tr><tr>");
    //                }
    //                SI_Count = 1;
    //                Response.Write("<td>" + SI_Count.ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["EmpNo"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["ExisistingCode"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["OldID"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["EmpName"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["WorkedDays"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["CL"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["Weekoff"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["OTHours"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["Base"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["PFS"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["BasicandDA"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["ProvidentFund"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["ESI"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["Advance"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["allowances1"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["allowances2"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["allowances3"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["allowances4"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["allowances5"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["Deduction1"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["Deduction2"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["Deduction3"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["Deduction4"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["Deduction5"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["Losspay"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["TotalDeductions"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["NetSalary"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["OverTime"].ToString() + "</td>");
    //                Response.Write("<td>" + dt_1.Rows[i]["NetPay"].ToString() + "</td>");
    //            }
    //            else
    //            {
    //                if (Department_Name_Check == dt_1.Rows[i]["DepartmentNm"].ToString())
    //                {
    //                    Response.Write("<td>" + SI_Count.ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["EmpNo"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["ExisistingCode"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["OldID"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["EmpName"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["WorkedDays"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["CL"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Weekoff"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["OTHours"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Base"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["PFS"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["BasicandDA"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["ProvidentFund"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["ESI"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Advance"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["allowances1"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["allowances2"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["allowances3"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["allowances4"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["allowances5"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Deduction1"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Deduction2"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Deduction3"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Deduction4"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Deduction5"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Losspay"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["TotalDeductions"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["NetSalary"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["OverTime"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["NetPay"].ToString() + "</td>");
    //                    Response.Write("<td></td>");
    //                }
    //                else
    //                {
    //                    if (SI_Count == 2)
    //                    {
    //                        Grand_To_Count = Grand_From_Count;
    //                    }
    //                    else
    //                    {
    //                        Grand_To_Count = SI_Count - 1;
    //                        Grand_To_Count = Grand_From_Count + Grand_To_Count;
    //                        Grand_To_Count = Grand_To_Count - 1;
    //                    }
    //                    Response.Write("<td colspan='5' align='right' style='font-size:12.0pt;font-weight:bold;'>Grand Total</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(F" + Grand_From_Count.ToString() + ":F" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(G" + Grand_From_Count.ToString() + ":G" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(H" + Grand_From_Count.ToString() + ":H" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(I" + Grand_From_Count.ToString() + ":I" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(J" + Grand_From_Count.ToString() + ":J" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(K" + Grand_From_Count.ToString() + ":K" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(L" + Grand_From_Count.ToString() + ":L" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(M" + Grand_From_Count.ToString() + ":M" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(N" + Grand_From_Count.ToString() + ":N" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(O" + Grand_From_Count.ToString() + ":O" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(P" + Grand_From_Count.ToString() + ":P" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(Q" + Grand_From_Count.ToString() + ":Q" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(R" + Grand_From_Count.ToString() + ":R" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(S" + Grand_From_Count.ToString() + ":S" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(T" + Grand_From_Count.ToString() + ":T" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(U" + Grand_From_Count.ToString() + ":U" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(V" + Grand_From_Count.ToString() + ":V" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(W" + Grand_From_Count.ToString() + ":W" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(X" + Grand_From_Count.ToString() + ":X" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(Y" + Grand_From_Count.ToString() + ":Y" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(Z" + Grand_From_Count.ToString() + ":Z" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(AA" + Grand_From_Count.ToString() + ":AA" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(AB" + Grand_From_Count.ToString() + ":AB" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(AC" + Grand_From_Count.ToString() + ":AC" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(AD" + Grand_From_Count.ToString() + ":AD" + Grand_To_Count.ToString() + ")</td>");
    //                    Response.Write("<td></td></tr></table><table border='1'><tr>");
    //                    Grand_From_Count = Grand_To_Count + 4;

    //                    SI_Count = 1;
    //                    Department_Name_Check = dt_1.Rows[i]["DepartmentNm"].ToString();
    //                    Response.Write("<td colspan='31'></td></tr></table><table border='1'><tr style='font-weight:bold;'>");
    //                    Response.Write("<td colspan='5' align='left' style='font-weight:bold;'>STAFFS/LABOUR      : LABOUR</td><td colspan='6' align='center' style='font-weight:bold;'>DEPARTMENT            : " + dt_1.Rows[i]["DepartmentNm"].ToString() + "</td><td colspan='20' align='left' style='font-weight:bold;'>SALARY THROUGH       : CASH</td></tr><tr>");
    //                    Response.Write("<td>" + SI_Count.ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["EmpNo"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["ExisistingCode"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["OldID"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["EmpName"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["WorkedDays"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["CL"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Weekoff"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["OTHours"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Base"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["PFS"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["BasicandDA"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["ProvidentFund"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["ESI"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Advance"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["allowances1"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["allowances2"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["allowances3"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["allowances4"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["allowances5"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Deduction1"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Deduction2"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Deduction3"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Deduction4"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Deduction5"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["Losspay"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["TotalDeductions"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["NetSalary"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["OverTime"].ToString() + "</td>");
    //                    Response.Write("<td>" + dt_1.Rows[i]["NetPay"].ToString() + "</td>");
    //                    Response.Write("<td></td>");
    //                }
    //            }
    //            Response.Write("</tr>");
    //            Response.Write("</table>");
    //            SI_Count++;
    //        }
    //        //GRAND Total
    //        if (dt_1.Rows.Count.ToString() != "0")
    //        {
    //            if (SI_Count == 2)
    //            {
    //                Grand_To_Count = Grand_From_Count;
    //            }
    //            else
    //            {
    //                Grand_To_Count = SI_Count - 1;
    //                Grand_To_Count = Grand_From_Count + Grand_To_Count;
    //                Grand_To_Count = Grand_To_Count - 1;
    //            }
    //            Response.Write("<table border='1'><tr style='font-size:12.0pt;font-weight:bold;'>");
    //            Response.Write("<td colspan='5' align='right'>Grand Total</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(F" + Grand_From_Count.ToString() + ":F" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(G" + Grand_From_Count.ToString() + ":G" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(H" + Grand_From_Count.ToString() + ":H" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(I" + Grand_From_Count.ToString() + ":I" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(J" + Grand_From_Count.ToString() + ":J" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(K" + Grand_From_Count.ToString() + ":K" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(L" + Grand_From_Count.ToString() + ":L" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(M" + Grand_From_Count.ToString() + ":M" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(N" + Grand_From_Count.ToString() + ":N" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(O" + Grand_From_Count.ToString() + ":O" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(P" + Grand_From_Count.ToString() + ":P" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(Q" + Grand_From_Count.ToString() + ":Q" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(R" + Grand_From_Count.ToString() + ":R" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(S" + Grand_From_Count.ToString() + ":S" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(T" + Grand_From_Count.ToString() + ":T" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(U" + Grand_From_Count.ToString() + ":U" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(V" + Grand_From_Count.ToString() + ":V" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(W" + Grand_From_Count.ToString() + ":W" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(X" + Grand_From_Count.ToString() + ":X" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(Y" + Grand_From_Count.ToString() + ":Y" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(Z" + Grand_From_Count.ToString() + ":Z" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(AA" + Grand_From_Count.ToString() + ":AA" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(AB" + Grand_From_Count.ToString() + ":AB" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(AC" + Grand_From_Count.ToString() + ":AC" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td style='font-size:12.0pt;font-weight:bold;'>=sum(AD" + Grand_From_Count.ToString() + ":AD" + Grand_To_Count.ToString() + ")</td>");
    //            Response.Write("<td></td></tr></table>");
    //            Grand_From_Count = Grand_To_Count + 4;
    //        }




    //        Response.End();
    //        //Response.Clear();
    //        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Downloaded Successfully');", true);
    //    }
    //}

    protected void BtnDeptManDays_Click(object sender, EventArgs e)
    {
        try
        {
            bool ErrFlag = false;
            string CmpName = "";
            string Cmpaddress = "";
            int YR = 0;
            if (ddlMonths.SelectedItem.Text == "January")
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
                YR = YR + 1;
            }
            else if (ddlMonths.SelectedItem.Text == "February")
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
                YR = YR + 1;
            }
            else if (ddlMonths.SelectedItem.Text == "March")
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
                YR = YR + 1;
            }
            else
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
            }

            if (ddlcategory.SelectedValue == "-Select-")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select the Category');", true);
                ErrFlag = true;
            }
            else if ((txtEmployeeType.SelectedValue == "") || (txtEmployeeType.SelectedValue == "0"))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select the Employee Type');", true);
                ErrFlag = true;
            }

            else if ((ddlMonths.SelectedValue == "0") || (ddlMonths.SelectedValue == ""))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select the Months');", true);
                ErrFlag = true;
            }


            if (!ErrFlag)
            {
                //if (ddldept.SelectedValue == "0")
                //{
                //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Select the Department Properly');", true);
                //    ErrFlag = true;
                //}
                if (!ErrFlag)
                {
                    if (ddlcategory.SelectedValue == "STAFF")
                    {
                        Stafflabour = "STAFF";
                    }
                    else if (ddlcategory.SelectedValue == "LABOUR")
                    {
                        Stafflabour = "LABOUR";
                    }
                    string constr = ConfigurationManager.AppSettings["ConnectionString"];
                    SqlConnection con = new SqlConnection(constr);
                    //foreach (GridViewRow gvsal in gvSalary.Rows)
                    //{
                    //    Label lblEmpNo = (Label)gvsal.FindControl("lblExist");
                    //    string qry = "Update SalaryDetails set Process_Mode='" + 1 + "' where Month='" + ddlMonths.SelectedValue + "' and FinancialYear='" + ddlFinance.SelectedValue + "' and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and ExisistingCode='" + lblEmpNo.Text + "'";
                    //    SqlCommand cmd = new SqlCommand(qry, con);
                    //    con.Open();
                    //    cmd.ExecuteNonQuery();
                    //    con.Close();
                    //}
                    string Emp_ESI_Code = "";//ddESI.SelectedValue.ToString();

                    string Payslip_Format_Type = rdbPayslipFormat.SelectedValue.ToString();

                    string Str_PFType = RdbPFNonPF.SelectedValue.ToString();
                    string Str_ChkLeft = ""; // ChkLeft.SelectedValue.ToString();
                    if (ChkLeft.Checked == true)
                    {
                        Str_ChkLeft = "1";
                    }
                    else { Str_ChkLeft = "0"; }
                    string SalaryType = "";
                    ResponseHelper.Redirect("HR_Payroll_ViewReport.aspx?Cate=" + Stafflabour + "&Depat=" + ddldept.SelectedValue + "&Months=" + ddlMonths.SelectedItem.Text + "&yr=" + ddlFinance.SelectedValue + "&fromdate=" + txtfrom.Text + "&ToDate=" + txtTo.Text + "&Salary=" + SalaryType + "&CashBank=" + RdbCashBank.SelectedValue + "&ESICode=" + Emp_ESI_Code + "&EmpTypeCd=" + txtEmployeeType.SelectedValue.ToString() + "&EmpType=" + txtEmployeeType.SelectedItem.Text.ToString() + "&PayslipType=" + rdbPayslipFormat.SelectedValue.ToString() + "&PFTypePost=" + RdbPFNonPF.SelectedValue.ToString() + "&Left_Emp=" + Str_ChkLeft.ToString() + "&Leftdate=" + txtLeftDate.Text + "&Division=" + txtDivision.Text + "&Report_Type=DeptManDays", "_blank", "");
                }
            }
        }
        catch (Exception ex)
        {
        }
    }

    protected void btnLCReport_Click(object sender, EventArgs e)
    {
        try
        {
            bool ErrFlag = false;
            string CmpName = "";
            string Cmpaddress = "";
            int YR = 0;

            if (txtLCYear.SelectedValue == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select the Leave Credit Year');", true);
                ErrFlag = true;
            }


            if (!ErrFlag)
            {
                Stafflabour = "STAFF";

                string Emp_ESI_Code = "";//ddESI.SelectedValue.ToString();

                string Payslip_Format_Type = rdbPayslipFormat.SelectedValue.ToString();

                string Str_PFType = RdbPFNonPF.SelectedValue.ToString();
                string Str_ChkLeft = ""; //ChkLeft.SelectedValue.ToString();
                if (ChkLeft.Checked == true)
                {
                    Str_ChkLeft = "1";
                }
                else { Str_ChkLeft = "0"; }
                string SalaryType = "";
                ResponseHelper.Redirect("HR_Payroll_ViewReport.aspx?Cate=" + Stafflabour + "&Depat=" + ddldept.SelectedValue + "&Months=" + ddlMonths.SelectedItem.Text + "&yr=" + txtLCYear.SelectedValue + "&fromdate=" + txtfrom.Text + "&ToDate=" + txtTo.Text + "&Salary=" + SalaryType + "&CashBank=" + RdbCashBank.SelectedValue + "&ESICode=" + Emp_ESI_Code + "&EmpTypeCd=" + txtEmployeeType.SelectedValue.ToString() + "&EmpType=" + txtEmployeeType.SelectedItem.Text.ToString() + "&PayslipType=" + rdbPayslipFormat.SelectedValue.ToString() + "&PFTypePost=" + RdbPFNonPF.SelectedValue.ToString() + "&Left_Emp=" + Str_ChkLeft.ToString() + "&Leftdate=" + txtLeftDate.Text + "&Division=" + txtDivision.Text + "&Report_Type=LC_ALL_REPORT", "_blank", "");
            }
        }
        catch (Exception ex)
        {
        }

    }

    protected void btnLCYearTotal_Click(object sender, EventArgs e)
    {
        try
        {
            bool ErrFlag = false;
            string CmpName = "";
            string Cmpaddress = "";
            int YR = 0;

            if (txtLCYear.SelectedValue == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select the Leave Credit Year');", true);
                ErrFlag = true;
            }


            if (!ErrFlag)
            {
                Stafflabour = "STAFF";

                string Emp_ESI_Code = "";//ddESI.SelectedValue.ToString();

                string Payslip_Format_Type = rdbPayslipFormat.SelectedValue.ToString();

                string Str_PFType = RdbPFNonPF.SelectedValue.ToString();
                string Str_ChkLeft = "";// ChkLeft.SelectedValue.ToString();
                if (ChkLeft.Checked == true)
                {
                    Str_ChkLeft = "1";
                }
                else { Str_ChkLeft = "0"; }
                string SalaryType = "";
                ResponseHelper.Redirect("HR_Payroll_ViewReport.aspx?Cate=" + Stafflabour + "&Depat=" + ddldept.SelectedValue + "&Months=" + ddlMonths.SelectedItem.Text + "&yr=" + txtLCYear.SelectedValue + "&fromdate=" + txtfrom.Text + "&ToDate=" + txtTo.Text + "&Salary=" + SalaryType + "&CashBank=" + RdbCashBank.SelectedValue + "&ESICode=" + Emp_ESI_Code + "&EmpTypeCd=" + txtEmployeeType.SelectedValue.ToString() + "&EmpType=" + txtEmployeeType.SelectedItem.Text.ToString() + "&PayslipType=" + rdbPayslipFormat.SelectedValue.ToString() + "&PFTypePost=" + RdbPFNonPF.SelectedValue.ToString() + "&Left_Emp=" + Str_ChkLeft.ToString() + "&Leftdate=" + txtLeftDate.Text + "&Division=" + txtDivision.Text + "&Report_Type=LC_YearTotal_REPORT", "_blank", "");
            }
        }
        catch (Exception ex)
        {
        }

    }
    protected void btnLCDetReport_Click(object sender, EventArgs e)
    {
        try
        {
            bool ErrFlag = false;
            string CmpName = "";
            string Cmpaddress = "";
            int YR = 0;

            if (txtLCYear.SelectedValue == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select the Leave Credit Year');", true);
                ErrFlag = true;
            }


            if (!ErrFlag)
            {
                Stafflabour = "STAFF";

                string Emp_ESI_Code = "";//ddESI.SelectedValue.ToString();

                string Payslip_Format_Type = rdbPayslipFormat.SelectedValue.ToString();

                string Str_PFType = RdbPFNonPF.SelectedValue.ToString();
                string Str_ChkLeft = "";// ChkLeft.SelectedValue.ToString();
                if (ChkLeft.Checked == true)
                {
                    Str_ChkLeft = "1";
                }
                else { Str_ChkLeft = "0"; }
                string SalaryType = "";
                ResponseHelper.Redirect("HR_Payroll_ViewReport.aspx?Cate=" + Stafflabour + "&Depat=" + ddldept.SelectedValue + "&Months=" + ddlMonths.SelectedItem.Text + "&yr=" + txtLCYear.SelectedValue + "&fromdate=" + txtfrom.Text + "&ToDate=" + txtTo.Text + "&Salary=" + SalaryType + "&CashBank=" + RdbCashBank.SelectedValue + "&ESICode=" + Emp_ESI_Code + "&EmpTypeCd=" + txtEmployeeType.SelectedValue.ToString() + "&EmpType=" + txtEmployeeType.SelectedItem.Text.ToString() + "&PayslipType=" + rdbPayslipFormat.SelectedValue.ToString() + "&PFTypePost=" + RdbPFNonPF.SelectedValue.ToString() + "&Left_Emp=" + Str_ChkLeft.ToString() + "&Leftdate=" + txtLeftDate.Text + "&Division=" + txtDivision.Text + "&Report_Type=LC_Details_REPORT", "_blank", "");
            }
        }
        catch (Exception ex)
        {
        }

    }
    protected void ddlcategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        Load_WagesType();
    }

    //IFUser Work
    public void IFUser_Fields_Hide()
    {
        IF_Dept_Hide.Visible = false;
        IF_FromDate_Hide.Visible = false;
        IF_ToDate_Hide.Visible = false;
        IF_Left_Employee_Hide.Visible = false;
        IF_State_Hide.Visible = false;
        btnBankSalary.Visible = false;
        btnCivilAbstract.Visible = false;
        BtnDeptManDays.Visible = false;
        IF_Leave_Credit.Visible = false;
        rdbPayslipFormat.Visible = false;
        rdbPayslipIFFormat.Visible = true;
        RdbCashBank.SelectedValue = "2";
        RdbPFNonPF.SelectedValue = "1";
        IF_Salary_Through_Hide.Visible = false;
        IF_PF_NON_PF_Hide.Visible = false;
        IF_Report_Type.Visible = true;
        IF_rdbPayslipFormat_Hide.Visible = false;
    }

    public override void VerifyRenderingInServerForm(Control control)
    {
        /* Confirms that an HtmlForm control is rendered for the specified ASP.NET
          server control at run time. */
    }

    protected void btnOtherBankSalary_Click(object sender, EventArgs e)
    {
        bool ErrFlag = false;
        //if (SessionUserType == "2")
        //{
        //    //rbsalary.SelectedValue = rbIFsalary.SelectedValue;
        //    //if (rbIFsalary.SelectedValue == "2")
        //    //{
        //        if (ddlMonths.SelectedValue == "0")
        //        {
        //            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select the Month Properly');", true);
        //            ErrFlag = true;
        //        }
        //    //}
        //}
        //else
        //{
        //    //if (rbsalary.SelectedValue == "2")
        //    //{
        //    //    if (ddlMonths.SelectedValue == "")
        //    //    {
        //    //        ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select the Month Properly');", true);
        //    //        ErrFlag = true;
        //    //    }
        //    //}
        //    //else
        //    //{
        //if (txtfrom.Text.Trim() == "")
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select the Month Properly');", true);
        //    ErrFlag = true;
        //}
        //else if (txtTo.Text.Trim() == "")
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select the Month Properly');", true);
        //    ErrFlag = true;
        //}
        //if (!ErrFlag)
        //{
        //    DateTime dfrom = Convert.ToDateTime(txtfrom.Text);
        //    DateTime dtto = Convert.ToDateTime(txtTo.Text);
        //    MyDate1 = DateTime.ParseExact(txtfrom.Text, "dd/MM/yyyy", null);
        //    MyDate2 = DateTime.ParseExact(txtTo.Text, "dd/MM/yyyy", null);
        //    if (dtto < dfrom)
        //    {
        //        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Enter the From Date...');", true);
        //        txtfrom.Text = null;
        //        txtTo.Text = null;
        //        ErrFlag = true;
        //    }
        //}
        //    //}
        //}
        if (!ErrFlag)
        {
            string CmpName = "";
            string Cmpaddress = "";
            int YR = 0;
            string query = "";
            if (ddlMonths.SelectedItem.Text == "January")
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
                YR = YR + 1;
            }
            else if (ddlMonths.SelectedItem.Text == "February")
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
                YR = YR + 1;
            }
            else if (ddlMonths.SelectedItem.Text == "March")
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
                YR = YR + 1;
            }
            else
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
            }
            Stafflabour = "";
            if (ddlcategory.SelectedValue == "STAFF")
            {
                Stafflabour = "STAFF";
            }
            else if (ddlcategory.SelectedValue == "LABOUR")
            {
                Stafflabour = "LABOUR";
            }

            Emp_ESI_Code = "";//ddESI.SelectedValue.ToString();

            if (Emp_ESI_Code == "--Select--") { Emp_ESI_Code = ""; }
            string PFTypeGet = RdbPFNonPF.SelectedValue.ToString();
            string Left_Employee = ""; //ChkLeft.SelectedValue.ToString();

            if (ChkLeft.Checked == true)
            {
                Left_Employee = "1";
            }
            else
            {
                Left_Employee = "0";
            }






            string Left_Date = "";
            Left_Date = txtLeftDate.Text.ToString();
            //if (rbsalary.SelectedValue == "2" || SessionUserType == "2")
            //{
            //    if (SessionUserType == "2") { rbsalary.SelectedValue = "2"; }
            //    query = "Select SalDet.EmpNo,EmpDet.EmpName,OP.BankACCNo as AccountNo,EmpDet.Department,EmpDet.ExisistingCode,";
            //    if (Stafflabour == "S")
            //    {
            //        query = query + " Round((Sum(cast(SalDet.BasicAndDANew as decimal(18,2)) + cast(SalDet.BasicHRA as decimal(18,2)) + ";
            //        query = query + " cast(SalDet.ConvAllow as decimal(18,2)) + cast(SalDet.EduAllow as decimal(18,2)) +  ";
            //        query = query + " cast(SalDet.MediAllow as decimal(18,2)) + cast(SalDet.BasicRAI as decimal(18,2)) + ";

            //        query = query + " isnull(cast(SalDet.Basic_Spl_Allowance as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Uniform as decimal(18,2)),0) + ";
            //        query = query + " isnull(cast(SalDet.Basic_Vehicle_Maintenance as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Communication as decimal(18,2)),0) + ";
            //        query = query + " isnull(cast(SalDet.Basic_Journ_Perid_Paper as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Incentives as decimal(18,2)),0) + ";

            //        query = query + " cast(SalDet.WashingAllow as decimal(18,2))) - (Sum(SalDet.TotalDeductions))),-1) as NetSalary,";
            //    }
            //    else
            //    {
            //        query = query + " Round((Sum(cast(SalDet.BasicAndDANew as decimal(18,2)) + cast(SalDet.BasicHRA as decimal(18,2)) + ";
            //        query = query + " cast(SalDet.ConvAllow as decimal(18,2)) + cast(SalDet.EduAllow as decimal(18,2)) +  ";
            //        query = query + " cast(SalDet.MediAllow as decimal(18,2)) + cast(SalDet.BasicRAI as decimal(18,2)) + ";

            //        query = query + " isnull(cast(SalDet.Basic_Spl_Allowance as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Uniform as decimal(18,2)),0) + ";
            //        query = query + " isnull(cast(SalDet.Basic_Vehicle_Maintenance as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Communication as decimal(18,2)),0) + ";
            //        query = query + " isnull(cast(SalDet.Basic_Journ_Perid_Paper as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Incentives as decimal(18,2)),0) + ";

            //        query = query + " cast(SalDet.WashingAllow as decimal(18,2)) + (AD.NFH_Work_Days_Statutory * (cast(SalDet.Basic_SM as decimal(18,2))))) - (Sum(SalDet.TotalDeductions))),-1) as NetSalary,";
            //    }

            //    //" SalDet.BasicandDA,(SalDet.BasicandDA - SalDet.ESI) as NetSalary, " +
            //    query = query + " SalDet.BasicandDA,((SalDet.NetPay)-(SalDet.ThreesidedAmt + SalDet.OTHoursAmtNew)) as NetSalary_Dummy,SalDet.RoundOffNetPay as NetSalaryOLD, " +
            //            " SalDet.Words,SalDet.WorkedDays,SalDet.Month,SalDet.Year,SalDet.SalaryDate," +
            //            " SalDet.NetPay,MstDpt.DepartmentNm,SalDet.ESI from EmployeeDetails EmpDet" +
            //            " inner Join SalaryDetails SalDet on EmpDet.EmpNo=SalDet.EmpNo " +
            //            " inner Join AttenanceDetails AD on EmpDet.EmpNo=AD.EmpNo " +
            //            " inner Join MstDepartment as MstDpt on MstDpt.DepartmentCd = EmpDet.Department" +
            //            " inner Join OfficialProfile OP on OP.EmpNo=SalDet.EmpNo where " +
            //            " SalDet.Month='" + ddlMonths.SelectedValue + "' AND SalDet.FinancialYear='" + ddlFinance.SelectedValue + "'" +
            //            " And AD.Months='" + ddlMonths.SelectedValue + "' AND AD.FinancialYear='" + ddlFinance.SelectedValue + "'";
            //    if (Stafflabour != "") { query = query + " and EmpDet.StafforLabor='" + Stafflabour + "'"; }
            //    if (ddldept.SelectedValue != "0" && ddldept.SelectedValue != "") { query = query + " and EmpDet.Department='" + ddldept.SelectedValue + "'"; }
            //    if (txtEmployeeType.SelectedValue != "0" && txtEmployeeType.SelectedValue != "") { query = query + " and EmpDet.EmployeeType='" + txtEmployeeType.SelectedValue + "'"; }

            //    //Activate Employee Check
            //    if (Left_Employee == "1") { query = query + " and EmpDet.ActivateMode='N' and Month(EmpDet.deactivedate)=Month(convert(datetime,'" + Left_Date + "', 105)) And Year(EmpDet.deactivedate)=Year(convert(datetime,'" + Left_Date + "', 105))"; }
            //    //if (Left_Employee == "2") { query = query + " and EmpDet.ActivateMode='N'"; }
            //    else
            //    {
            //        //if (Left_Date != "") { query = query + " and ED.deactivedate > convert(datetime,'" + Left_Date + "', 105)"; }
            //        if (Left_Date != "") { query = query + " and (EmpDet.deactivedate > convert(datetime,'" + Left_Date + "', 105) Or EmpDet.ActivateMode='Y')"; }
            //    }
            //    if (SessionUserType == "2")
            //    {
            //        query = query + " and (OP.EligiblePF='1')";
            //    }
            //    else
            //    {
            //        //PF Check
            //        if (PFTypeGet.ToString() != "0")
            //        {
            //            if (PFTypeGet.ToString() == "1")
            //            {
            //                //PF Employee
            //                query = query + " and (OP.EligiblePF='1')";
            //            }
            //            else
            //            {
            //                //Non PF Employee
            //                query = query + " and (OP.EligiblePF='2')";
            //            }
            //        }
            //    }


            //    if (txtDivision.Text.ToString() != "" && txtDivision.Text.ToString() != "-----Select----")
            //    {
            //        query = query + " and EmpDet.Division='" + txtDivision.Text.ToString() + "'";
            //    }

            //    query = query + " and EmpDet.Ccode='" + SessionCcode + "' and EmpDet.Lcode='" + SessionLcode + "'" +
            //            " and SalDet.WagesType='" + rbsalary.SelectedValue + "' and SalDet.Salarythrough='2'" +
            //            " group by SalDet.EmpNo,EmpDet.EmpName,OP.BankACCNo,EmpDet.Department,EmpDet.ExisistingCode," +
            //            " SalDet.BasicandDA,SalDet.ThreesidedAmt,SalDet.OTHoursAmtNew,SalDet.RoundOffNetPay,SalDet.Words,SalDet.WorkedDays,SalDet.Month,SalDet.Year,SalDet.SalaryDate," +
            //            " SalDet.NetPay,MstDpt.DepartmentNm,SalDet.ESI Order by EmpDet.ExisistingCode Asc";
            //}
            //else
            //{
            query = "Select SalDet.EmpNo,EmpDet.FirstName as EmpName,('`' + EmpDet.AccountNo) as AccountNo,EmpDet.DeptName as Department,EmpDet.ExistingCode as ExisistingCode, " +
                        " EmpDet.BankName,EmpDet.BranchCode,EmpDet.IFSC_Code," +
                        //" SalDet.BasicandDA,(SalDet.BasicandDA - SalDet.ESI) as NetSalary, " +
                        " Round((Sum(cast(SalDet.BasicAndDANew as decimal(18,2)) + cast(SalDet.BasicHRA as decimal(18,2)) + " +
                        " cast(SalDet.ConvAllow as decimal(18,2)) + cast(SalDet.EduAllow as decimal(18,2)) +  " +
                        " cast(SalDet.MediAllow as decimal(18,2)) + cast(SalDet.BasicRAI as decimal(18,2)) + " +

                        " isnull(cast(SalDet.Basic_Spl_Allowance as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Uniform as decimal(18,2)),0) + " +
                        " isnull(cast(SalDet.Basic_Vehicle_Maintenance as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Communication as decimal(18,2)),0) + " +
                        " isnull(cast(SalDet.Basic_Journ_Perid_Paper as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Incentives as decimal(18,2)),0) + " +

                        " cast(SalDet.WashingAllow as decimal(18,2)) + (AD.NFH_Work_Days_Statutory * (cast(SalDet.Basic_SM as decimal(18,2))))) - (Sum(SalDet.TotalDeductions))),0) as NetSalary," +


                        " ((SalDet.RoundOffNetPay) - Round((Sum(cast(SalDet.BasicAndDANew as decimal(18,2)) + cast(SalDet.BasicHRA as decimal(18,2)) + " +
                        " cast(SalDet.ConvAllow as decimal(18,2)) + cast(SalDet.EduAllow as decimal(18,2)) +  " +
                        " cast(SalDet.MediAllow as decimal(18,2)) + cast(SalDet.BasicRAI as decimal(18,2)) + " +

                        " isnull(cast(SalDet.Basic_Spl_Allowance as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Uniform as decimal(18,2)),0) + " +
                        " isnull(cast(SalDet.Basic_Vehicle_Maintenance as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Communication as decimal(18,2)),0) + " +
                        " isnull(cast(SalDet.Basic_Journ_Perid_Paper as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Incentives as decimal(18,2)),0) + ";
            if (txtEmployeeType.SelectedValue == "3")
            {
                query = query + " cast(SalDet.Deduction3 as decimal(18,2)) +";
            }
            if (txtEmployeeType.SelectedValue == "4")
            {
                query = query + " cast(SalDet.Deduction1 as decimal(18,2)) +";
            }

            query = query + " cast(SalDet.WashingAllow as decimal(18,2))";
            //query = query + " + (AD.NFH_Work_Days_Statutory * (cast(SalDet.Basic_SM as decimal(18,2))))";
            query = query + ") - (Sum(SalDet.TotalDeductions))),0)) as Bank_Others," +


            " SalDet.BasicandDA,((SalDet.NetPay)-(SalDet.ThreesidedAmt + SalDet.OTHoursAmtNew)) as NetSalary_Dummy,SalDet.RoundOffNetPay as NetSalaryOLD, " +
            " SalDet.Words,SalDet.WorkedDays,SalDet.Month,SalDet.Year,SalDet.SalaryDate," +
            " SalDet.NetPay,MstDpt.DeptName,SalDet.ESI from Employee_Mst EmpDet" +
            " inner Join SalaryDetails SalDet on EmpDet.ExistingCode COLLATE DATABASE_DEFAULT = SalDet.ExisistingCode COLLATE DATABASE_DEFAULT And EmpDet.LocCode COLLATE DATABASE_DEFAULT = SalDet.Lcode COLLATE DATABASE_DEFAULT " +
            " inner Join AttenanceDetails AD on EmpDet.ExistingCode COLLATE DATABASE_DEFAULT = AD.ExistingCode COLLATE DATABASE_DEFAULT And EmpDet.LocCode COLLATE DATABASE_DEFAULT = AD.Lcode COLLATE DATABASE_DEFAULT " +
            " inner Join Department_Mst as MstDpt on MstDpt.DeptCode = EmpDet.DeptCode";
            if (RdpBankType.SelectedValue == "OWN" || RdpBankType.SelectedValue == "Other Bank")
            {
                query = query + " inner Join MstBank_New as MstBank on MstBank.BankName = EmpDet.BankName";
            }
            //" inner Join OfficialProfile OP on OP.EmpNo=SalDet.EmpNo where " +
            query = query + " where SalDet.Month='" + ddlMonths.SelectedItem.Text + "' AND SalDet.FinancialYear='" + ddlFinance.SelectedValue + "'" +
                        " And EmpDet.Salary_Through='2'" +
                        " And AD.Months='" + ddlMonths.SelectedItem.Text + "' AND AD.FinancialYear='" + ddlFinance.SelectedValue + "'";
            if (RdpBankType.SelectedValue == "OWN" || RdpBankType.SelectedValue == "Other Bank")
            {
                query = query + " And MstBank.BankType='" + RdpBankType.SelectedValue + "'";
            }
            if (Stafflabour != "") { query = query + " and EmpDet.CatName='" + Stafflabour + "'"; }
            if (ddldept.SelectedValue != "0" && ddldept.SelectedValue != "") { query = query + " and EmpDet.DeptCode='" + ddldept.SelectedValue + "'"; }
            if (txtEmployeeType.SelectedValue != "0" && txtEmployeeType.SelectedValue != "") { query = query + " and EmpDet.Wages='" + txtEmployeeType.SelectedItem.Text + "'"; }

            //Activate Employee Check
            if (Left_Employee == "1") { query = query + " and EmpDet.IsActive='No' and Month(convert(datetime,EmpDet.DOR,105))=Month(convert(datetime,'" + Left_Date + "', 105)) And Year(convert(datetime,EmpDet.DOR,105))=Year(convert(datetime,'" + Left_Date + "', 105))"; }
            //if (Left_Employee == "2") { query = query + " and EmpDet.ActivateMode='N'"; }
            else
            {
                //if (Left_Date != "") { query = query + " and ED.deactivedate > convert(datetime,'" + Left_Date + "', 105)"; }
                if (Left_Date != "") { query = query + " and (convert(datetime,EmpDet.DOR,105) > convert(datetime,'" + Left_Date + "', 105) Or EmpDet.IsActive='Yes')"; }
            }


            if (SessionUserType == "2")
            {
                //PF Employee
                query = query + " and (EmpDet.Eligible_PF='1')";
            }
            else
            {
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
            }

            if (txtDivision.Text.ToString() != "" && txtDivision.Text.ToString() != "-Select-")
            {
                query = query + " and EmpDet.Division='" + txtDivision.Text.ToString() + "'";
            }

            if (txtBankName.SelectedValue != "-Select-")
            {
                query = query + " and EmpDet.BankName='" + txtBankName.SelectedValue.ToString() + "'";
            }

            //query = query + "and SalDet.FromDate = convert(datetime,'" + MyDate1 + "', 105) and SalDet.ToDate = Convert(Datetime,'" + MyDate2 + "', 105)";
            query = query + " and EmpDet.CompCode='" + SessionCcode + "' and EmpDet.LocCode='" + SessionLcode + "'" +
            " and SalDet.Ccode='" + SessionCcode + "' and SalDet.Lcode='" + SessionLcode + "'" +
            " and AD.Ccode='" + SessionCcode + "' and AD.Lcode='" + SessionLcode + "'" +
                    //" and SalDet.WagesType='" + rbsalary.SelectedValue + "' and SalDet.Salarythrough='2'" +
                    //Check here
                    //" and SalDet.Salarythrough='2'" +
                    " group by SalDet.EmpNo,EmpDet.FirstName,EmpDet.AccountNo,EmpDet.DeptName,EmpDet.ExistingCode,EmpDet.BankName,EmpDet.BranchCode,EmpDet.IFSC_Code," +
                    " SalDet.BasicandDA,SalDet.ThreesidedAmt,SalDet.OTHoursAmtNew,SalDet.RoundOffNetPay,SalDet.Words,SalDet.WorkedDays,SalDet.Month,SalDet.Year,SalDet.SalaryDate," +
                    " SalDet.NetPay,MstDpt.DeptName,SalDet.ESI Order by EmpDet.ExistingCode Asc";
            //}
            DataTable dt_1 = new DataTable();
            dt_1 = objdata.RptEmployeeMultipleDetails(query);
            //SqlCommand cmd = new SqlCommand(query, con);
            //DataTable dt_1 = new DataTable();
            //SqlDataAdapter sda = new SqlDataAdapter(cmd);
            ////DataSet ds1 = new DataSet();
            //con.Open();
            //sda.Fill(dt_1);
            //con.Close();
            OtherBankSalaryGridView.DataSource = dt_1;
            OtherBankSalaryGridView.DataBind();

            string attachment = "attachment;filename=OthersBankSalaryDetails.xls";
            Response.ClearContent();
            Response.AddHeader("content-disposition", attachment);
            Response.ContentType = "application/ms-excel";
            DataTable dt = new DataTable();
            query = "Select Cname,Location,Address1,Address2,Location,Pincode from AdminRights where Ccode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
            dt = objdata.RptEmployeeMultipleDetails(query);
            //dt = objdata.Company_retrive(SessionCcode, SessionLcode);
            if (dt.Rows.Count > 0)
            {
                CmpName = dt.Rows[0]["Cname"].ToString();
                Cmpaddress = (dt.Rows[0]["Address1"].ToString() + ", " + dt.Rows[0]["Address2"].ToString() + ", " + dt.Rows[0]["Location"].ToString() + "-" + dt.Rows[0]["Pincode"].ToString());
            }

            StringWriter stw = new StringWriter();
            HtmlTextWriter htextw = new HtmlTextWriter(stw);
            OtherBankSalaryGridView.RenderControl(htextw);
            Response.Write("<table>");
            Response.Write("<tr align='Center'>");
            Response.Write("<td colspan='9' style='font-size:20.0pt;font-weight:bold;text-decoration:underline;''>");
            Response.Write("Naveen Cotton Mill");
            Response.Write("</td>");
            Response.Write("</tr>");
            Response.Write("<tr align='Center'>");
            Response.Write("<td colspan='9' style='font-size:13.0pt;font-weight:bold;text-decoration:underline;''>");
            Response.Write("" + SessionLcode + "");
            Response.Write("</td>");
            Response.Write("</tr>");
            if (txtBankName.SelectedValue != "-Select-")
            {
                Response.Write("<tr align='Center'>");
                Response.Write("<td colspan='9' style='font-size:12.0pt;font-weight:bold;text-decoration:underline;''>");
                Response.Write("BANK NAME : " + txtBankName.SelectedValue + "");
                Response.Write("</td>");
                Response.Write("</tr>");
            }
            else
            {
                Response.Write("<tr align='Center'>");
                Response.Write("<td colspan='9' style='font-size:12.0pt;font-weight:bold;text-decoration:underline;''>");
                //Response.Write("" + Cmpaddress + "");
                Response.Write("");
                Response.Write("</td>");
                Response.Write("</tr>");
            }
            //if (rbsalary.SelectedValue == "2")
            //{
            //    Response.Write("<tr align='center'>");
            //    Response.Write("<td colspan='6' style='font-size:11.0pt;font-weight:bold;text-decoration:underline;''>");
            //    Response.Write("BANK A/C SALARY DETAILS FOR THE MONTH OF " + ddlMonths.SelectedValue.ToUpper().ToString() + " - " + YR);
            //    Response.Write("</td>");
            //    Response.Write("</tr>");
            //}
            //else
            //{
            Response.Write("<tr align='center'>");
            Response.Write("<td colspan='9' style='font-size:11.0pt;font-weight:bold;text-decoration:underline;''>");
            Response.Write("BANK A/C SALARY DETAILS FOR THE MONTH OF " + ddlMonths.SelectedItem.Text + " - " + ddlFinance.SelectedValue);
            Response.Write("</td>");
            Response.Write("</tr>");
            //}
            Response.Write("</table>");

            Response.Write(stw.ToString());
            //Get Row Count
            string bank_row_count = "";
            bank_row_count = (Convert.ToDecimal(5) + Convert.ToDecimal(OtherBankSalaryGridView.Rows.Count)).ToString();

            if (OtherBankSalaryGridView.Rows.Count.ToString() != "0")
            {
                Response.Write("<table border='1'>");
                Response.Write("<tr style='font-size:12.0pt;font-weight:bold;'>");
                Response.Write("<td colspan='7' align='right'>Grand Total</td>");
                Response.Write("<td>=sum(H6:H" + bank_row_count.ToString() + ")</td>");
                Response.Write("<td></td>");
                Response.Write("</tr></table>");
            }
            Response.End();
            Response.Clear();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Downloaded Successfully');", true);
        }
    }

    protected void btnBankAbstract_Click(object sender, EventArgs e)
    {
        bool ErrFlag = false;

        if (ddlMonths.SelectedItem.Text == "-Select-")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select the Month...');", true);
        }
        if (ddlcategory.SelectedValue == "-Select-")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select the Category...');", true);
        }

        if (!ErrFlag)
        {
            if (ddlcategory.SelectedValue == "STAFF")
            {
                Staff_Bank_Abstract();
            }
            else if (ddlcategory.SelectedValue == "LABOUR")
            {
                Labour_Bank_Abstract();
            }
        }

    }

    private void Staff_Bank_Abstract()
    {
        bool ErrFlag = false;

        if (!ErrFlag)
        {
            string CmpName = "";
            string Cmpaddress = "";
            int YR = 0;
            string query = "";
            if (ddlMonths.SelectedItem.Text == "January")
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
                YR = YR + 1;
            }
            else if (ddlMonths.SelectedItem.Text == "February")
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
                YR = YR + 1;
            }
            else if (ddlMonths.SelectedItem.Text == "March")
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
                YR = YR + 1;
            }
            else
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
            }
            Stafflabour = "";
            if (ddlcategory.SelectedValue == "STAFF")
            {
                Stafflabour = "STAFF";
            }
            else if (ddlcategory.SelectedValue == "LABOUR")
            {
                Stafflabour = "LABOUR";
            }

            Emp_ESI_Code = "";//ddESI.SelectedValue.ToString();

            if (Emp_ESI_Code == "--Select--") { Emp_ESI_Code = ""; }
            string PFTypeGet = RdbPFNonPF.SelectedValue.ToString();
            string Left_Employee = ""; //ChkLeft.SelectedValue.ToString();

            if (ChkLeft.Checked == true)
            {
                Left_Employee = "1";
            }
            else
            {
                Left_Employee = "0";
            }






            string Left_Date = "";
            Left_Date = txtLeftDate.Text.ToString();

            string attachment = "attachment;filename=Staff_Salary_Abstract.xls";
            Response.ClearContent();
            Response.AddHeader("content-disposition", attachment);
            Response.ContentType = "application/ms-excel";
            DataTable dt = new DataTable();
            query = "Select Cname,Location,Address1,Address2,Location,Pincode from AdminRights where Ccode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
            dt = objdata.RptEmployeeMultipleDetails(query);
            //dt = objdata.Company_retrive(SessionCcode, SessionLcode);
            if (dt.Rows.Count > 0)
            {
                CmpName = dt.Rows[0]["Cname"].ToString();
                Cmpaddress = (dt.Rows[0]["Address1"].ToString() + ", " + dt.Rows[0]["Address2"].ToString() + ", " + dt.Rows[0]["Location"].ToString() + "-" + dt.Rows[0]["Pincode"].ToString());
            }

            StringWriter stw = new StringWriter();
            HtmlTextWriter htextw = new HtmlTextWriter(stw);
            BankSalaryGridView.RenderControl(htextw);
            Response.Write("<table>");
            Response.Write("<tr align='center'>");
            Response.Write("<td colspan='8' style='font-size:11.0pt;font-weight:bold;text-decoration:underline;''>");
            Response.Write("Naveen Cotton Mill (P) Limited - " + SessionLcode);
            Response.Write("</td>");
            Response.Write("</tr>");
            Response.Write("<tr align='center'>");
            Response.Write("<td colspan='8' style='font-size:11.0pt;font-weight:bold;text-decoration:underline;''>");
            //Response.Write("Abstract of Salary paid for the month of " + ddlMonths.SelectedItem.Text + " - " + ddlFinance.SelectedValue);
            Response.Write("Bank Staff Salary " + ddlMonths.SelectedItem.Text + " - " + ddlFinance.SelectedValue);
            Response.Write("</td>");
            Response.Write("</tr>");
            //}
            Response.Write("</table>");

            Response.Write("<table border='1'><tr align='center'><td rowspan='2' colspan='2' style='font-weight:bold;'>BANKING</td>");
            Response.Write("<td colspan='2' style='font-weight:bold;'>Staff ( Including Managers )</td>");
            Response.Write("<td colspan='2' style='font-weight:bold;'>Watch & Ward</td>");
            Response.Write("<td colspan='2' style='font-weight:bold;'>Total</td></tr>");
            Response.Write("<tr align='center'><td>No. Staff</td>");
            Response.Write("<td>Amount</td>");
            Response.Write("<td>No. Staff</td>");
            Response.Write("<td>Amount</td>");
            Response.Write("<td>No. Staff</td>");
            Response.Write("<td>Amount</td></tr></table>");

            //Get Staff And Manager Salary ALL
            DataTable DT_STM_Tot = new DataTable();
            query = "Select count(EmpDet.ExistingCode) as Emp_Count,isnull(sum(SD.RoundOffNetPay),0) as NetAmt from Employee_Mst EmpDet";
            query = query + " inner join SalaryDetails SD on SD.Ccode COLLATE DATABASE_DEFAULT=EmpDet.CompCode COLLATE DATABASE_DEFAULT";
            query = query + " And SD.Lcode COLLATE DATABASE_DEFAULT=EmpDet.LocCode COLLATE DATABASE_DEFAULT And SD.ExisistingCode COLLATE DATABASE_DEFAULT=EmpDet.ExistingCode COLLATE DATABASE_DEFAULT";
            query = query + " where SD.Ccode='" + SessionCcode + "' And SD.Lcode='" + SessionLcode + "' And SD.Month='" + ddlMonths.SelectedItem.Text + "' And SD.FinancialYear='" + ddlFinance.SelectedValue + "'";
            query = query + " And EmpDet.CompCode='" + SessionCcode + "' And EmpDet.LocCode='" + SessionLcode + "' And (EmpDet.Wages='STAFF' or EmpDet.Wages='Manager')";
            //Activate Employee Check
            if (Left_Employee == "1") { query = query + " and EmpDet.IsActive='No' and Month(convert(datetime,EmpDet.DOR,105))=Month(convert(datetime,'" + Left_Date + "', 105)) And Year(convert(datetime,EmpDet.DOR,105))=Year(convert(datetime,'" + Left_Date + "', 105))"; }
            else
            {
                if (Left_Date != "") { query = query + " and (convert(datetime,EmpDet.DOR,105) > convert(datetime,'" + Left_Date + "', 105) Or EmpDet.IsActive='Yes')"; }
            }
            if (txtBankName.SelectedValue != "-Select-")
            {
                query = query + " and EmpDet.BankName='" + txtBankName.SelectedValue.ToString() + "'";
            }
            DT_STM_Tot = objdata.RptEmployeeMultipleDetails(query);
            //Get Watch & Ward Salary ALL
            DataTable DT_WW_Tot = new DataTable();
            query = "Select count(EmpDet.ExistingCode) as Emp_Count,isnull(sum(SD.RoundOffNetPay),0) as NetAmt from Employee_Mst EmpDet";
            query = query + " inner join SalaryDetails SD on SD.Ccode COLLATE DATABASE_DEFAULT=EmpDet.CompCode COLLATE DATABASE_DEFAULT";
            query = query + " And SD.Lcode COLLATE DATABASE_DEFAULT=EmpDet.LocCode COLLATE DATABASE_DEFAULT And SD.ExisistingCode COLLATE DATABASE_DEFAULT=EmpDet.ExistingCode COLLATE DATABASE_DEFAULT";
            query = query + " where SD.Ccode='" + SessionCcode + "' And SD.Lcode='" + SessionLcode + "' And SD.Month='" + ddlMonths.SelectedItem.Text + "' And SD.FinancialYear='" + ddlFinance.SelectedValue + "'";
            query = query + " And EmpDet.CompCode='" + SessionCcode + "' And EmpDet.LocCode='" + SessionLcode + "' And (EmpDet.Wages='Watch & Ward')";
            //Activate Employee Check
            if (Left_Employee == "1") { query = query + " and EmpDet.IsActive='No' and Month(convert(datetime,EmpDet.DOR,105))=Month(convert(datetime,'" + Left_Date + "', 105)) And Year(convert(datetime,EmpDet.DOR,105))=Year(convert(datetime,'" + Left_Date + "', 105))"; }
            else
            {
                if (Left_Date != "") { query = query + " and (convert(datetime,EmpDet.DOR,105) > convert(datetime,'" + Left_Date + "', 105) Or EmpDet.IsActive='Yes')"; }
            }
            if (txtBankName.SelectedValue != "-Select-")
            {
                query = query + " and EmpDet.BankName='" + txtBankName.SelectedValue.ToString() + "'";
            }
            DT_WW_Tot = objdata.RptEmployeeMultipleDetails(query);
            Response.Write("<table border='1'><tr><td colspan='2'>Staff & Costing</td>");
            Response.Write("<td>" + DT_STM_Tot.Rows[0]["Emp_Count"].ToString() + "</td>");
            Response.Write("<td>" + DT_STM_Tot.Rows[0]["NetAmt"].ToString() + "</td>");
            Response.Write("<td>" + DT_WW_Tot.Rows[0]["Emp_Count"].ToString() + "</td>");
            Response.Write("<td>" + DT_WW_Tot.Rows[0]["NetAmt"].ToString() + "</td>");
            Response.Write("<td>" + (Convert.ToDecimal(DT_STM_Tot.Rows[0]["Emp_Count"].ToString()) + Convert.ToDecimal(DT_WW_Tot.Rows[0]["Emp_Count"].ToString())).ToString() + "</td>");
            Response.Write("<td>" + (Convert.ToDecimal(DT_STM_Tot.Rows[0]["NetAmt"].ToString()) + Convert.ToDecimal(DT_WW_Tot.Rows[0]["NetAmt"].ToString())).ToString() + "</td>");
            Response.Write("</tr><tr><td colspan='2' style='font-weight:bold;'>BREAK UP STATEMENT</td><td></td><td></td><td></td><td></td><td></td><td></td></tr></table>");

            //Get BankName in Emp Master
            DataTable DT_Bank = new DataTable();
            DataTable DT_Bank_Amt = new DataTable();
            DataTable DT_Bank_WW = new DataTable();
            query = "Select Distinct ED.BankName from Employee_Mst ED inner join MstBank BM on BM.BankName=ED.BankName where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
            DT_Bank = objdata.RptEmployeeMultipleDetails(query);
            for (int k = 0; k < DT_Bank.Rows.Count; k++)
            {
                Response.Write("<table border='1'><tr><td colspan='2'>" + DT_Bank.Rows[k]["BankName"].ToString() + "</td>");
                //Get Staff And Manager Bank Amt
                query = "Select isnull(sum(NetSalary),0) as NetAmt,isnull(count(ExistingCode),0) as Emp_Count from (";
                query = query + " Select Empdet.ExistingCode,EmpDet.BankName,Round((Sum(cast(SalDet.BasicAndDANew as decimal(18,2)) + cast(SalDet.BasicHRA as decimal(18,2)) +  cast(SalDet.ConvAllow as decimal(18,2)) + cast(SalDet.EduAllow as decimal(18,2)) +   cast(SalDet.MediAllow as decimal(18,2)) + cast(SalDet.BasicRAI as decimal(18,2)) +  isnull(cast(SalDet.Basic_Spl_Allowance as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Uniform as decimal(18,2)),0) +  isnull(cast(SalDet.Basic_Vehicle_Maintenance as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Communication as decimal(18,2)),0) +  isnull(cast(SalDet.Basic_Journ_Perid_Paper as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Incentives as decimal(18,2)),0) +  cast(SalDet.WashingAllow as decimal(18,2)) + (0 * (cast(SalDet.Basic_SM as decimal(18,2))))) - (Sum(SalDet.TotalDeductions))),-1) as NetSalary";
                query = query + " from Employee_Mst EmpDet inner Join SalaryDetails SalDet on EmpDet.ExistingCode COLLATE DATABASE_DEFAULT = SalDet.ExisistingCode COLLATE DATABASE_DEFAULT And EmpDet.LocCode COLLATE DATABASE_DEFAULT = SalDet.Lcode COLLATE DATABASE_DEFAULT  ";
                query = query + " where SalDet.Month='" + ddlMonths.SelectedItem.Text + "' AND SalDet.FinancialYear='" + ddlFinance.SelectedValue + "' And EmpDet.Salary_Through='2'";
                query = query + " And (EmpDet.Wages='STAFF' or  EmpDet.Wages='Manager')";
                query = query + " and EmpDet.CompCode='" + SessionCcode + "' and EmpDet.LocCode='" + SessionLcode + "' and SalDet.Ccode='" + SessionCcode + "'";
                //Activate Employee Check
                if (Left_Employee == "1") { query = query + " and EmpDet.IsActive='No' and Month(convert(datetime,EmpDet.DOR,105))=Month(convert(datetime,'" + Left_Date + "', 105)) And Year(convert(datetime,EmpDet.DOR,105))=Year(convert(datetime,'" + Left_Date + "', 105))"; }
                else
                {
                    if (Left_Date != "") { query = query + " and (convert(datetime,EmpDet.DOR,105) > convert(datetime,'" + Left_Date + "', 105) Or EmpDet.IsActive='Yes')"; }
                }
                query = query + " and EmpDet.BankName='" + DT_Bank.Rows[k]["BankName"].ToString() + "'";
                query = query + " and SalDet.Lcode='" + SessionLcode + "' group by Empdet.ExistingCode,EmpDet.BankName";
                query = query + " ) as P";
                DT_Bank_Amt = objdata.RptEmployeeMultipleDetails(query);
                Response.Write("<td>" + DT_Bank_Amt.Rows[0]["Emp_Count"].ToString() + "</td>");
                Response.Write("<td>" + DT_Bank_Amt.Rows[0]["NetAmt"].ToString() + "</td>");

                //Get Watch & Ward Bank Amt
                query = "Select isnull(sum(NetSalary),0) as NetAmt,isnull(count(ExistingCode),0) as Emp_Count from (";
                query = query + " Select Empdet.ExistingCode,EmpDet.BankName,Round((Sum(cast(SalDet.BasicAndDANew as decimal(18,2)) + cast(SalDet.BasicHRA as decimal(18,2)) +  cast(SalDet.ConvAllow as decimal(18,2)) + cast(SalDet.EduAllow as decimal(18,2)) +   cast(SalDet.MediAllow as decimal(18,2)) + cast(SalDet.BasicRAI as decimal(18,2)) +  isnull(cast(SalDet.Basic_Spl_Allowance as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Uniform as decimal(18,2)),0) +  isnull(cast(SalDet.Basic_Vehicle_Maintenance as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Communication as decimal(18,2)),0) +  isnull(cast(SalDet.Basic_Journ_Perid_Paper as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Incentives as decimal(18,2)),0) +  cast(SalDet.WashingAllow as decimal(18,2)) + (0 * (cast(SalDet.Basic_SM as decimal(18,2))))) - (Sum(SalDet.TotalDeductions))),-1) as NetSalary";
                query = query + " from Employee_Mst EmpDet inner Join SalaryDetails SalDet on EmpDet.ExistingCode COLLATE DATABASE_DEFAULT = SalDet.ExisistingCode COLLATE DATABASE_DEFAULT And EmpDet.LocCode COLLATE DATABASE_DEFAULT = SalDet.Lcode COLLATE DATABASE_DEFAULT  ";
                query = query + " where SalDet.Month='" + ddlMonths.SelectedItem.Text + "' AND SalDet.FinancialYear='" + ddlFinance.SelectedValue + "' And EmpDet.Salary_Through='2'";
                query = query + " And (EmpDet.Wages='Watch & Ward')";
                query = query + " and EmpDet.CompCode='" + SessionCcode + "' and EmpDet.LocCode='" + SessionLcode + "' and SalDet.Ccode='" + SessionCcode + "'";
                //Activate Employee Check
                if (Left_Employee == "1") { query = query + " and EmpDet.IsActive='No' and Month(convert(datetime,EmpDet.DOR,105))=Month(convert(datetime,'" + Left_Date + "', 105)) And Year(convert(datetime,EmpDet.DOR,105))=Year(convert(datetime,'" + Left_Date + "', 105))"; }
                else
                {
                    if (Left_Date != "") { query = query + " and (convert(datetime,EmpDet.DOR,105) > convert(datetime,'" + Left_Date + "', 105) Or EmpDet.IsActive='Yes')"; }
                }
                query = query + " and EmpDet.BankName='" + DT_Bank.Rows[k]["BankName"].ToString() + "'";
                query = query + " and SalDet.Lcode='" + SessionLcode + "' group by Empdet.ExistingCode,EmpDet.BankName";
                query = query + " ) as P";
                DT_Bank_WW = objdata.RptEmployeeMultipleDetails(query);
                Response.Write("<td>" + DT_Bank_WW.Rows[0]["Emp_Count"].ToString() + "</td>");
                Response.Write("<td>" + DT_Bank_WW.Rows[0]["NetAmt"].ToString() + "</td>");
                Response.Write("<td>" + (Convert.ToDecimal(DT_Bank_Amt.Rows[0]["Emp_Count"].ToString()) + Convert.ToDecimal(DT_Bank_WW.Rows[0]["Emp_Count"].ToString())).ToString() + "</td>");
                Response.Write("<td>" + (Convert.ToDecimal(DT_Bank_Amt.Rows[0]["NetAmt"].ToString()) + Convert.ToDecimal(DT_Bank_WW.Rows[0]["NetAmt"].ToString())).ToString() + "</td>");
                Response.Write("</tr></table>");
            }
            Response.Write("<table border='1'><tr><td colspan='2'></td>");
            Response.Write("<td></td><td></td><td></td><td></td><td></td><td></td></tr></table>");
            Response.Write("<table border='1'><tr><td colspan='2'>BALANCE (THROUGH CASH)</td>");

            //Get Staff & Manager Cash Amount
            DataTable DT_STM_Cash = new DataTable();
            query = "Select isnull(count(EmpDet.ExistingCode),0) as Emp_Count,isnull(sum(SD.RoundOffNetPay),0) as NetAmt from Employee_Mst EmpDet";
            query = query + " inner join SalaryDetails SD on SD.Ccode COLLATE DATABASE_DEFAULT=EmpDet.CompCode COLLATE DATABASE_DEFAULT";
            query = query + " And SD.Lcode COLLATE DATABASE_DEFAULT=EmpDet.LocCode COLLATE DATABASE_DEFAULT And SD.ExisistingCode COLLATE DATABASE_DEFAULT=EmpDet.ExistingCode COLLATE DATABASE_DEFAULT";
            query = query + " where SD.Ccode='" + SessionCcode + "' And SD.Lcode='" + SessionLcode + "' And SD.Month='" + ddlMonths.SelectedItem.Text + "' And SD.FinancialYear='" + ddlFinance.SelectedValue + "'";
            query = query + " And EmpDet.CompCode='" + SessionCcode + "' And EmpDet.LocCode='" + SessionLcode + "' And (EmpDet.Wages='STAFF' or EmpDet.Wages='Manager')";
            query = query + " And EmpDet.Salary_Through='1'";
            //Activate Employee Check
            if (Left_Employee == "1") { query = query + " and EmpDet.IsActive='No' and Month(convert(datetime,EmpDet.DOR,105))=Month(convert(datetime,'" + Left_Date + "', 105)) And Year(convert(datetime,EmpDet.DOR,105))=Year(convert(datetime,'" + Left_Date + "', 105))"; }
            else
            {
                if (Left_Date != "") { query = query + " and (convert(datetime,EmpDet.DOR,105) > convert(datetime,'" + Left_Date + "', 105) Or EmpDet.IsActive='Yes')"; }
            }
            DT_STM_Cash = objdata.RptEmployeeMultipleDetails(query);
            Response.Write("<td>" + DT_STM_Cash.Rows[0]["Emp_Count"].ToString() + "</td>");
            Response.Write("<td>" + DT_STM_Cash.Rows[0]["NetAmt"].ToString() + "</td>");

            //Get Watch & Ward Cash Amount
            DataTable DT_WW_Cash = new DataTable();
            query = "Select isnull(count(EmpDet.ExistingCode),0) as Emp_Count,isnull(sum(SD.RoundOffNetPay),0) as NetAmt from Employee_Mst EmpDet";
            query = query + " inner join SalaryDetails SD on SD.Ccode COLLATE DATABASE_DEFAULT=EmpDet.CompCode COLLATE DATABASE_DEFAULT";
            query = query + " And SD.Lcode COLLATE DATABASE_DEFAULT=EmpDet.LocCode COLLATE DATABASE_DEFAULT And SD.ExisistingCode COLLATE DATABASE_DEFAULT=EmpDet.ExistingCode COLLATE DATABASE_DEFAULT";
            query = query + " where SD.Ccode='" + SessionCcode + "' And SD.Lcode='" + SessionLcode + "' And SD.Month='" + ddlMonths.SelectedItem.Text + "' And SD.FinancialYear='" + ddlFinance.SelectedValue + "'";
            query = query + " And EmpDet.CompCode='" + SessionCcode + "' And EmpDet.LocCode='" + SessionLcode + "' And (EmpDet.Wages='Watch & Ward')";
            query = query + " And EmpDet.Salary_Through='1'";
            //Activate Employee Check
            if (Left_Employee == "1") { query = query + " and EmpDet.IsActive='No' and Month(convert(datetime,EmpDet.DOR,105))=Month(convert(datetime,'" + Left_Date + "', 105)) And Year(convert(datetime,EmpDet.DOR,105))=Year(convert(datetime,'" + Left_Date + "', 105))"; }
            else
            {
                if (Left_Date != "") { query = query + " and (convert(datetime,EmpDet.DOR,105) > convert(datetime,'" + Left_Date + "', 105) Or EmpDet.IsActive='Yes')"; }
            }
            DT_WW_Cash = objdata.RptEmployeeMultipleDetails(query);
            Response.Write("<td>" + DT_WW_Cash.Rows[0]["Emp_Count"].ToString() + "</td>");
            Response.Write("<td>" + DT_WW_Cash.Rows[0]["NetAmt"].ToString() + "</td>");
            Response.Write("<td>" + (Convert.ToDecimal(DT_STM_Cash.Rows[0]["Emp_Count"].ToString()) + Convert.ToDecimal(DT_WW_Cash.Rows[0]["Emp_Count"].ToString())).ToString() + "</td>");
            Response.Write("<td>" + (Convert.ToDecimal(DT_STM_Cash.Rows[0]["NetAmt"].ToString()) + Convert.ToDecimal(DT_WW_Cash.Rows[0]["NetAmt"].ToString())).ToString() + "</td>");
            Response.Write("</tr></table>");

            Response.End();
            Response.Clear();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Downloaded Successfully');", true);
        }
    }

    private void Labour_Bank_Abstract()
    {
        bool ErrFlag = false;

        if (!ErrFlag)
        {
            string CmpName = "";
            string Cmpaddress = "";
            int YR = 0;
            string query = "";
            if (ddlMonths.SelectedItem.Text == "January")
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
                YR = YR + 1;
            }
            else if (ddlMonths.SelectedItem.Text == "February")
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
                YR = YR + 1;
            }
            else if (ddlMonths.SelectedItem.Text == "March")
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
                YR = YR + 1;
            }
            else
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
            }
            Stafflabour = "";
            if (ddlcategory.SelectedValue == "STAFF")
            {
                Stafflabour = "STAFF";
            }
            else if (ddlcategory.SelectedValue == "LABOUR")
            {
                Stafflabour = "LABOUR";
            }

            Emp_ESI_Code = "";//ddESI.SelectedValue.ToString();

            if (Emp_ESI_Code == "--Select--") { Emp_ESI_Code = ""; }
            string PFTypeGet = RdbPFNonPF.SelectedValue.ToString();
            string Left_Employee = ""; //ChkLeft.SelectedValue.ToString();

            if (ChkLeft.Checked == true)
            {
                Left_Employee = "1";
            }
            else
            {
                Left_Employee = "0";
            }






            string Left_Date = "";
            Left_Date = txtLeftDate.Text.ToString();

            string attachment = "attachment;filename=Labour_Salary_Abstract.xls";
            Response.ClearContent();
            Response.AddHeader("content-disposition", attachment);
            Response.ContentType = "application/ms-excel";
            DataTable dt = new DataTable();
            query = "Select Cname,Location,Address1,Address2,Location,Pincode from AdminRights where Ccode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
            dt = objdata.RptEmployeeMultipleDetails(query);
            //dt = objdata.Company_retrive(SessionCcode, SessionLcode);
            if (dt.Rows.Count > 0)
            {
                CmpName = dt.Rows[0]["Cname"].ToString();
                Cmpaddress = (dt.Rows[0]["Address1"].ToString() + ", " + dt.Rows[0]["Address2"].ToString() + ", " + dt.Rows[0]["Location"].ToString() + "-" + dt.Rows[0]["Pincode"].ToString());
            }

            StringWriter stw = new StringWriter();
            HtmlTextWriter htextw = new HtmlTextWriter(stw);
            BankSalaryGridView.RenderControl(htextw);
            Response.Write("<table>");
            Response.Write("<tr align='center'>");
            Response.Write("<td colspan='8' style='font-size:11.0pt;font-weight:bold;text-decoration:underline;''>");
            Response.Write("Naveen Cotton Mill (P) Limited - " + SessionLcode);
            Response.Write("</td>");
            Response.Write("</tr>");
            Response.Write("<tr align='center'>");
            Response.Write("<td colspan='8' style='font-size:11.0pt;font-weight:bold;text-decoration:underline;''>");
            //Response.Write("Abstract of Salary paid for the month of " + ddlMonths.SelectedItem.Text + " - " + ddlFinance.SelectedValue);
            Response.Write("Bank Labour Salary " + ddlMonths.SelectedItem.Text + " - " + ddlFinance.SelectedValue);
            Response.Write("</td>");
            Response.Write("</tr>");
            //}
            Response.Write("</table>");

            Response.Write("<table border='1'><tr align='center'><td rowspan='2' colspan='2' style='font-weight:bold;'>BANKING</td>");
            Response.Write("<td colspan='2' style='font-weight:bold;'>REGULAR</td>");
            Response.Write("<td colspan='2' style='font-weight:bold;'>HOSTEL</td>");
            Response.Write("<td colspan='2' style='font-weight:bold;'>Total</td></tr>");
            Response.Write("<tr align='center'><td>No.Employees</td>");
            Response.Write("<td>Amount</td>");
            Response.Write("<td>No.Employees</td>");
            Response.Write("<td>Amount</td>");
            Response.Write("<td>No.Employees</td>");
            Response.Write("<td>Amount</td></tr></table>");

            //Get REGULAR Salary ALL
            DataTable DT_STM_Tot = new DataTable();
            query = "Select isnull(count(ExistingCode),0) as Emp_Count,sum(NetSalary) as NetAmt from (";
            query = query + "Select EmpDet.ExistingCode,Round(((SD.GrossEarnings + (AD.NFH_Work_Days * EmpDet.BaseSalary)) - SD.Total_Deduction_IF),-1) as NetSalary from Employee_Mst EmpDet";
            query = query + " inner join SalaryDetails SD on SD.Ccode COLLATE DATABASE_DEFAULT=EmpDet.CompCode COLLATE DATABASE_DEFAULT";
            query = query + " And SD.Lcode COLLATE DATABASE_DEFAULT=EmpDet.LocCode COLLATE DATABASE_DEFAULT And SD.ExisistingCode COLLATE DATABASE_DEFAULT=EmpDet.ExistingCode COLLATE DATABASE_DEFAULT";
            query = query + " inner Join AttenanceDetails AD on EmpDet.ExistingCode COLLATE DATABASE_DEFAULT = AD.ExistingCode COLLATE DATABASE_DEFAULT And EmpDet.LocCode COLLATE DATABASE_DEFAULT = AD.Lcode COLLATE DATABASE_DEFAULT";
            query = query + " where SD.Ccode='" + SessionCcode + "' And SD.Lcode='" + SessionLcode + "' And SD.Month='" + ddlMonths.SelectedItem.Text + "' And SD.FinancialYear='" + ddlFinance.SelectedValue + "'";
            query = query + " And EmpDet.CompCode='" + SessionCcode + "' And EmpDet.LocCode='" + SessionLcode + "' And (EmpDet.Wages='REGULAR')";
            query = query + " And AD.Ccode='" + SessionCcode + "' And AD.Lcode='" + SessionLcode + "' And AD.Months='" + ddlMonths.SelectedItem.Text + "' And AD.FinancialYear='" + ddlFinance.SelectedValue + "'";
            //Activate Employee Check
            if (Left_Employee == "1") { query = query + " and EmpDet.IsActive='No' and Month(convert(datetime,EmpDet.DOR,105))=Month(convert(datetime,'" + Left_Date + "', 105)) And Year(convert(datetime,EmpDet.DOR,105))=Year(convert(datetime,'" + Left_Date + "', 105))"; }
            else
            {
                if (Left_Date != "") { query = query + " and (convert(datetime,EmpDet.DOR,105) > convert(datetime,'" + Left_Date + "', 105) Or EmpDet.IsActive='Yes')"; }
            }
            if (txtBankName.SelectedValue != "-Select-")
            {
                query = query + " and EmpDet.BankName='" + txtBankName.SelectedValue.ToString() + "'";
            }
            query = query + " ) as P";
            DT_STM_Tot = objdata.RptEmployeeMultipleDetails(query);
            //Get HOSTEL Salary ALL
            DataTable DT_WW_Tot = new DataTable();
            query = "Select isnull(count(ExistingCode),0) as Emp_Count,sum(NetSalary) as NetAmt from (";
            query = query + "Select EmpDet.ExistingCode,Round(((SD.GrossEarnings + (AD.NFH_Work_Days * EmpDet.BaseSalary)) - SD.Total_Deduction_IF),-1) as NetSalary from Employee_Mst EmpDet";
            query = query + " inner join SalaryDetails SD on SD.Ccode COLLATE DATABASE_DEFAULT=EmpDet.CompCode COLLATE DATABASE_DEFAULT";
            query = query + " And SD.Lcode COLLATE DATABASE_DEFAULT=EmpDet.LocCode COLLATE DATABASE_DEFAULT And SD.ExisistingCode COLLATE DATABASE_DEFAULT=EmpDet.ExistingCode COLLATE DATABASE_DEFAULT";
            query = query + " inner Join AttenanceDetails AD on EmpDet.ExistingCode COLLATE DATABASE_DEFAULT = AD.ExistingCode COLLATE DATABASE_DEFAULT And EmpDet.LocCode COLLATE DATABASE_DEFAULT = AD.Lcode COLLATE DATABASE_DEFAULT";
            query = query + " where SD.Ccode='" + SessionCcode + "' And SD.Lcode='" + SessionLcode + "' And SD.Month='" + ddlMonths.SelectedItem.Text + "' And SD.FinancialYear='" + ddlFinance.SelectedValue + "'";
            query = query + " And EmpDet.CompCode='" + SessionCcode + "' And EmpDet.LocCode='" + SessionLcode + "' And (EmpDet.Wages='HOSTEL')";
            query = query + " And AD.Ccode='" + SessionCcode + "' And AD.Lcode='" + SessionLcode + "' And AD.Months='" + ddlMonths.SelectedItem.Text + "' And AD.FinancialYear='" + ddlFinance.SelectedValue + "'";
            //Activate Employee Check
            if (Left_Employee == "1") { query = query + " and EmpDet.IsActive='No' and Month(convert(datetime,EmpDet.DOR,105))=Month(convert(datetime,'" + Left_Date + "', 105)) And Year(convert(datetime,EmpDet.DOR,105))=Year(convert(datetime,'" + Left_Date + "', 105))"; }
            else
            {
                if (Left_Date != "") { query = query + " and (convert(datetime,EmpDet.DOR,105) > convert(datetime,'" + Left_Date + "', 105) Or EmpDet.IsActive='Yes')"; }
            }
            if (txtBankName.SelectedValue != "-Select-")
            {
                query = query + " and EmpDet.BankName='" + txtBankName.SelectedValue.ToString() + "'";
            }
            query = query + " ) as P";
            DT_WW_Tot = objdata.RptEmployeeMultipleDetails(query);
            Response.Write("<table border='1'><tr><td colspan='2'>Labour & Costing</td>");
            Response.Write("<td>" + DT_STM_Tot.Rows[0]["Emp_Count"].ToString() + "</td>");
            Response.Write("<td>" + DT_STM_Tot.Rows[0]["NetAmt"].ToString() + "</td>");
            Response.Write("<td>" + DT_WW_Tot.Rows[0]["Emp_Count"].ToString() + "</td>");
            Response.Write("<td>" + DT_WW_Tot.Rows[0]["NetAmt"].ToString() + "</td>");
            Response.Write("<td>" + (Convert.ToDecimal(DT_STM_Tot.Rows[0]["Emp_Count"].ToString()) + Convert.ToDecimal(DT_WW_Tot.Rows[0]["Emp_Count"].ToString())).ToString() + "</td>");
            Response.Write("<td>" + (Convert.ToDecimal(DT_STM_Tot.Rows[0]["NetAmt"].ToString()) + Convert.ToDecimal(DT_WW_Tot.Rows[0]["NetAmt"].ToString())).ToString() + "</td>");
            Response.Write("</tr><tr><td colspan='2' style='font-weight:bold;'>BREAK UP STATEMENT</td><td></td><td></td><td></td><td></td><td></td><td></td></tr></table>");

            //Get BankName in Emp Master
            DataTable DT_Bank = new DataTable();
            DataTable DT_Bank_Amt = new DataTable();
            DataTable DT_Bank_WW = new DataTable();
            query = "Select Distinct ED.BankName from Employee_Mst ED inner join MstBank BM on BM.BankName=ED.BankName where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
            DT_Bank = objdata.RptEmployeeMultipleDetails(query);
            for (int k = 0; k < DT_Bank.Rows.Count; k++)
            {
                Response.Write("<table border='1'><tr><td colspan='2'>" + DT_Bank.Rows[k]["BankName"].ToString() + "</td>");
                //Get REGULAR Bank Amt
                query = "Select isnull(sum(NetSalary),0) as NetAmt,isnull(count(ExistingCode),0) as Emp_Count from (";
                query = query + " Select EmpDet.ExistingCode,Round((Sum(cast(SalDet.BasicAndDANew as decimal(18,2)) + cast(SalDet.BasicHRA as decimal(18,2)) +  cast(SalDet.ConvAllow as decimal(18,2)) + cast(SalDet.EduAllow as decimal(18,2)) +   cast(SalDet.MediAllow as decimal(18,2)) + cast(SalDet.BasicRAI as decimal(18,2)) +  isnull(cast(SalDet.Basic_Spl_Allowance as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Uniform as decimal(18,2)),0) +  isnull(cast(SalDet.Basic_Vehicle_Maintenance as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Communication as decimal(18,2)),0) +  isnull(cast(SalDet.Basic_Journ_Perid_Paper as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Incentives as decimal(18,2)),0) +  cast(SalDet.WashingAllow as decimal(18,2)) + (AD.NFH_Work_Days_Statutory * (cast(SalDet.Basic_SM as decimal(18,2))))) - (Sum(SalDet.TotalDeductions))),-1) as NetSalary";
                query = query + " from Employee_Mst EmpDet inner Join SalaryDetails SalDet on EmpDet.ExistingCode COLLATE DATABASE_DEFAULT = SalDet.ExisistingCode COLLATE DATABASE_DEFAULT And EmpDet.LocCode COLLATE DATABASE_DEFAULT = SalDet.Lcode COLLATE DATABASE_DEFAULT  ";
                query = query + " inner Join AttenanceDetails AD on EmpDet.ExistingCode COLLATE DATABASE_DEFAULT = AD.ExistingCode COLLATE DATABASE_DEFAULT And EmpDet.LocCode COLLATE DATABASE_DEFAULT = AD.Lcode COLLATE DATABASE_DEFAULT  ";
                query = query + " where SalDet.Month='" + ddlMonths.SelectedItem.Text + "' AND SalDet.FinancialYear='" + ddlFinance.SelectedValue + "' And EmpDet.Salary_Through='2' And AD.Months='" + ddlMonths.SelectedItem.Text + "'";
                query = query + " AND AD.FinancialYear='" + ddlFinance.SelectedValue + "' and EmpDet.Wages='REGULAR' and EmpDet.CompCode='" + SessionCcode + "'";
                query = query + " and EmpDet.LocCode='" + SessionLcode + "' and SalDet.Ccode='" + SessionCcode + "' and SalDet.Lcode='" + SessionLcode + "' and AD.Ccode='" + SessionCcode + "' and AD.Lcode='" + SessionLcode + "'";
                //Activate Employee Check
                if (Left_Employee == "1") { query = query + " and EmpDet.IsActive='No' and Month(convert(datetime,EmpDet.DOR,105))=Month(convert(datetime,'" + Left_Date + "', 105)) And Year(convert(datetime,EmpDet.DOR,105))=Year(convert(datetime,'" + Left_Date + "', 105))"; }
                else
                {
                    if (Left_Date != "") { query = query + " and (convert(datetime,EmpDet.DOR,105) > convert(datetime,'" + Left_Date + "', 105) Or EmpDet.IsActive='Yes')"; }
                }
                if (DT_Bank.Rows[k]["BankName"].ToString().ToUpper().ToString() == "INDIAN OVERSEAS BANK".ToUpper().ToString())
                {
                    query = query + " and (EmpDet.BankName='" + DT_Bank.Rows[k]["BankName"].ToString() + "' or EmpDet.BankName='-Select-')";
                }
                else
                {
                    query = query + " and EmpDet.BankName='" + DT_Bank.Rows[k]["BankName"].ToString() + "'";
                }
                query = query + " group by EmpDet.ExistingCode";
                query = query + " ) as P";
                DT_Bank_Amt = objdata.RptEmployeeMultipleDetails(query);
                Response.Write("<td>" + DT_Bank_Amt.Rows[0]["Emp_Count"].ToString() + "</td>");
                Response.Write("<td>" + DT_Bank_Amt.Rows[0]["NetAmt"].ToString() + "</td>");

                //Get Hostel Bank Amt
                query = "Select isnull(sum(NetSalary),0) as NetAmt,isnull(count(ExistingCode),0) as Emp_Count from (";
                query = query + " Select EmpDet.ExistingCode,Round((Sum(cast(SalDet.BasicAndDANew as decimal(18,2)) + cast(SalDet.BasicHRA as decimal(18,2)) +  cast(SalDet.ConvAllow as decimal(18,2)) + cast(SalDet.EduAllow as decimal(18,2)) +   cast(SalDet.MediAllow as decimal(18,2)) + cast(SalDet.BasicRAI as decimal(18,2)) +  isnull(cast(SalDet.Basic_Spl_Allowance as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Uniform as decimal(18,2)),0) +  isnull(cast(SalDet.Basic_Vehicle_Maintenance as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Communication as decimal(18,2)),0) +  isnull(cast(SalDet.Basic_Journ_Perid_Paper as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Incentives as decimal(18,2)),0) +  cast(SalDet.WashingAllow as decimal(18,2)) + (AD.NFH_Work_Days_Statutory * (cast(SalDet.Basic_SM as decimal(18,2))))) - (Sum(SalDet.TotalDeductions))),-1) as NetSalary";
                query = query + " from Employee_Mst EmpDet inner Join SalaryDetails SalDet on EmpDet.ExistingCode COLLATE DATABASE_DEFAULT = SalDet.ExisistingCode COLLATE DATABASE_DEFAULT And EmpDet.LocCode COLLATE DATABASE_DEFAULT = SalDet.Lcode COLLATE DATABASE_DEFAULT  ";
                query = query + " inner Join AttenanceDetails AD on EmpDet.ExistingCode COLLATE DATABASE_DEFAULT = AD.ExistingCode COLLATE DATABASE_DEFAULT And EmpDet.LocCode COLLATE DATABASE_DEFAULT = AD.Lcode COLLATE DATABASE_DEFAULT  ";
                query = query + " where SalDet.Month='" + ddlMonths.SelectedItem.Text + "' AND SalDet.FinancialYear='" + ddlFinance.SelectedValue + "' And EmpDet.Salary_Through='2' And AD.Months='" + ddlMonths.SelectedItem.Text + "'";
                query = query + " AND AD.FinancialYear='" + ddlFinance.SelectedValue + "' and EmpDet.Wages='HOSTEL' and EmpDet.CompCode='" + SessionCcode + "'";
                query = query + " and EmpDet.LocCode='" + SessionLcode + "' and SalDet.Ccode='" + SessionCcode + "' and SalDet.Lcode='" + SessionLcode + "' and AD.Ccode='" + SessionCcode + "' and AD.Lcode='" + SessionLcode + "'";
                //Activate Employee Check
                if (Left_Employee == "1") { query = query + " and EmpDet.IsActive='No' and Month(convert(datetime,EmpDet.DOR,105))=Month(convert(datetime,'" + Left_Date + "', 105)) And Year(convert(datetime,EmpDet.DOR,105))=Year(convert(datetime,'" + Left_Date + "', 105))"; }
                else
                {
                    if (Left_Date != "") { query = query + " and (convert(datetime,EmpDet.DOR,105) > convert(datetime,'" + Left_Date + "', 105) Or EmpDet.IsActive='Yes')"; }
                }
                query = query + " and EmpDet.BankName='" + DT_Bank.Rows[k]["BankName"].ToString() + "'";
                query = query + " group by EmpDet.ExistingCode";
                query = query + " ) as P";
                DT_Bank_WW = objdata.RptEmployeeMultipleDetails(query);
                Response.Write("<td>" + DT_Bank_WW.Rows[0]["Emp_Count"].ToString() + "</td>");
                Response.Write("<td>" + DT_Bank_WW.Rows[0]["NetAmt"].ToString() + "</td>");
                Response.Write("<td>" + (Convert.ToDecimal(DT_Bank_Amt.Rows[0]["Emp_Count"].ToString()) + Convert.ToDecimal(DT_Bank_WW.Rows[0]["Emp_Count"].ToString())).ToString() + "</td>");
                Response.Write("<td>" + (Convert.ToDecimal(DT_Bank_Amt.Rows[0]["NetAmt"].ToString()) + Convert.ToDecimal(DT_Bank_WW.Rows[0]["NetAmt"].ToString())).ToString() + "</td>");
                Response.Write("</tr></table>");
            }
            Response.Write("<table border='1'><tr><td colspan='2'></td>");
            Response.Write("<td></td><td></td><td></td><td></td><td></td><td></td></tr></table>");

            Response.Write("<table border='1'><tr><td colspan='2'>BANK BALANCE CASH</td>");
            //Get REGULAR Other Bank Amt
            DataTable DT_R_OT_B = new DataTable();
            query = "Select isnull(sum(Bank_Others),0) as NetAmt,isnull(count(ExistingCode),0) as Emp_Count from (";
            query = query + " Select EmpDet.ExistingCode,((Round(((SalDet.GrossEarnings + (AD.NFH_Work_Days * EmpDet.BaseSalary)) - SalDet.Total_Deduction_IF),-1)) - Round((Sum(cast(SalDet.BasicAndDANew as decimal(18,2)) + cast(SalDet.BasicHRA as decimal(18,2)) +  cast(SalDet.ConvAllow as decimal(18,2)) + cast(SalDet.EduAllow as decimal(18,2)) +   cast(SalDet.MediAllow as decimal(18,2)) + cast(SalDet.BasicRAI as decimal(18,2)) +  isnull(cast(SalDet.Basic_Spl_Allowance as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Uniform as decimal(18,2)),0) +  isnull(cast(SalDet.Basic_Vehicle_Maintenance as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Communication as decimal(18,2)),0) +  isnull(cast(SalDet.Basic_Journ_Perid_Paper as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Incentives as decimal(18,2)),0) +  cast(SalDet.WashingAllow as decimal(18,2)) + (AD.NFH_Work_Days_Statutory * (cast(SalDet.Basic_SM as decimal(18,2))))) - (Sum(SalDet.TotalDeductions))),-1)) as Bank_Others";
            query = query + " from Employee_Mst EmpDet inner Join SalaryDetails SalDet on EmpDet.ExistingCode COLLATE DATABASE_DEFAULT = SalDet.ExisistingCode COLLATE DATABASE_DEFAULT And EmpDet.LocCode COLLATE DATABASE_DEFAULT = SalDet.Lcode COLLATE DATABASE_DEFAULT";
            query = query + " inner Join AttenanceDetails AD on EmpDet.ExistingCode COLLATE DATABASE_DEFAULT = AD.ExistingCode COLLATE DATABASE_DEFAULT And EmpDet.LocCode COLLATE DATABASE_DEFAULT = AD.Lcode COLLATE DATABASE_DEFAULT";
            query = query + " where SalDet.Month='" + ddlMonths.SelectedItem.Text + "' AND SalDet.FinancialYear='" + ddlFinance.SelectedValue + "' And EmpDet.Salary_Through='2' And AD.Months='" + ddlMonths.SelectedItem.Text + "'";
            query = query + " AND AD.FinancialYear='" + ddlFinance.SelectedValue + "' And EmpDet.Wages='REGULAR' and EmpDet.CompCode='" + SessionCcode + "'";
            query = query + " and EmpDet.LocCode='" + SessionLcode + "' and SalDet.Ccode='" + SessionCcode + "' and SalDet.Lcode='" + SessionLcode + "' and AD.Ccode='" + SessionCcode + "' and AD.Lcode='" + SessionLcode + "'";
            //Activate Employee Check
            if (Left_Employee == "1") { query = query + " and EmpDet.IsActive='No' and Month(convert(datetime,EmpDet.DOR,105))=Month(convert(datetime,'" + Left_Date + "', 105)) And Year(convert(datetime,EmpDet.DOR,105))=Year(convert(datetime,'" + Left_Date + "', 105))"; }
            else
            {
                if (Left_Date != "") { query = query + " and (convert(datetime,EmpDet.DOR,105) > convert(datetime,'" + Left_Date + "', 105) Or EmpDet.IsActive='Yes')"; }
            }
            query = query + " group by EmpDet.ExistingCode,SalDet.GrossEarnings, SalDet.Total_Deduction_IF,AD.NFH_Work_Days,EmpDet.BaseSalary";
            query = query + " having ((Round(((SalDet.GrossEarnings + (AD.NFH_Work_Days * EmpDet.BaseSalary)) - SalDet.Total_Deduction_IF),-1)) - Round((Sum(cast(SalDet.BasicAndDANew as decimal(18,2)) + cast(SalDet.BasicHRA as decimal(18,2)) +  cast(SalDet.ConvAllow as decimal(18,2)) + cast(SalDet.EduAllow as decimal(18,2)) +   cast(SalDet.MediAllow as decimal(18,2)) + cast(SalDet.BasicRAI as decimal(18,2)) +  isnull(cast(SalDet.Basic_Spl_Allowance as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Uniform as decimal(18,2)),0) +  isnull(cast(SalDet.Basic_Vehicle_Maintenance as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Communication as decimal(18,2)),0) +  isnull(cast(SalDet.Basic_Journ_Perid_Paper as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Incentives as decimal(18,2)),0) +  cast(SalDet.WashingAllow as decimal(18,2)) + (AD.NFH_Work_Days_Statutory * (cast(SalDet.Basic_SM as decimal(18,2))))) - (Sum(SalDet.TotalDeductions))),-1)) > 0";
            query = query + " ) as P";
            DT_R_OT_B = objdata.RptEmployeeMultipleDetails(query);
            Response.Write("<td>" + DT_R_OT_B.Rows[0]["Emp_Count"].ToString() + "</td>");
            Response.Write("<td>" + DT_R_OT_B.Rows[0]["NetAmt"].ToString() + "</td>");

            //Get HOSTEL Other Bank Amt
            DataTable DT_H_OT_B = new DataTable();
            query = "Select isnull(sum(Bank_Others),0) as NetAmt,isnull(count(ExistingCode),0) as Emp_Count from (";
            query = query + " Select EmpDet.ExistingCode,((Round(((SalDet.GrossEarnings + (AD.NFH_Work_Days * EmpDet.BaseSalary)) - SalDet.Total_Deduction_IF),-1)) - Round((Sum(cast(SalDet.BasicAndDANew as decimal(18,2)) + cast(SalDet.BasicHRA as decimal(18,2)) +  cast(SalDet.ConvAllow as decimal(18,2)) + cast(SalDet.EduAllow as decimal(18,2)) +   cast(SalDet.MediAllow as decimal(18,2)) + cast(SalDet.BasicRAI as decimal(18,2)) +  isnull(cast(SalDet.Basic_Spl_Allowance as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Uniform as decimal(18,2)),0) +  isnull(cast(SalDet.Basic_Vehicle_Maintenance as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Communication as decimal(18,2)),0) +  isnull(cast(SalDet.Basic_Journ_Perid_Paper as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Incentives as decimal(18,2)),0) +  cast(SalDet.WashingAllow as decimal(18,2)) + (AD.NFH_Work_Days_Statutory * (cast(SalDet.Basic_SM as decimal(18,2))))) - (Sum(SalDet.TotalDeductions))),-1)) as Bank_Others";
            query = query + " from Employee_Mst EmpDet inner Join SalaryDetails SalDet on EmpDet.ExistingCode COLLATE DATABASE_DEFAULT = SalDet.ExisistingCode COLLATE DATABASE_DEFAULT And EmpDet.LocCode COLLATE DATABASE_DEFAULT = SalDet.Lcode COLLATE DATABASE_DEFAULT";
            query = query + " inner Join AttenanceDetails AD on EmpDet.ExistingCode COLLATE DATABASE_DEFAULT = AD.ExistingCode COLLATE DATABASE_DEFAULT And EmpDet.LocCode COLLATE DATABASE_DEFAULT = AD.Lcode COLLATE DATABASE_DEFAULT";
            query = query + " where SalDet.Month='" + ddlMonths.SelectedItem.Text + "' AND SalDet.FinancialYear='" + ddlFinance.SelectedValue + "' And EmpDet.Salary_Through='2' And AD.Months='" + ddlMonths.SelectedItem.Text + "'";
            query = query + " AND AD.FinancialYear='" + ddlFinance.SelectedValue + "' And EmpDet.Wages='HOSTEL' and EmpDet.CompCode='" + SessionCcode + "'";
            query = query + " and EmpDet.LocCode='" + SessionLcode + "' and SalDet.Ccode='" + SessionCcode + "' and SalDet.Lcode='" + SessionLcode + "' and AD.Ccode='" + SessionCcode + "' and AD.Lcode='" + SessionLcode + "'";
            //Activate Employee Check
            if (Left_Employee == "1") { query = query + " and EmpDet.IsActive='No' and Month(convert(datetime,EmpDet.DOR,105))=Month(convert(datetime,'" + Left_Date + "', 105)) And Year(convert(datetime,EmpDet.DOR,105))=Year(convert(datetime,'" + Left_Date + "', 105))"; }
            else
            {
                if (Left_Date != "") { query = query + " and (convert(datetime,EmpDet.DOR,105) > convert(datetime,'" + Left_Date + "', 105) Or EmpDet.IsActive='Yes')"; }
            }
            query = query + " group by EmpDet.ExistingCode,SalDet.GrossEarnings, SalDet.Total_Deduction_IF,AD.NFH_Work_Days,EmpDet.BaseSalary";
            query = query + " having ((Round(((SalDet.GrossEarnings + (AD.NFH_Work_Days * EmpDet.BaseSalary)) - SalDet.Total_Deduction_IF),-1)) - Round((Sum(cast(SalDet.BasicAndDANew as decimal(18,2)) + cast(SalDet.BasicHRA as decimal(18,2)) +  cast(SalDet.ConvAllow as decimal(18,2)) + cast(SalDet.EduAllow as decimal(18,2)) +   cast(SalDet.MediAllow as decimal(18,2)) + cast(SalDet.BasicRAI as decimal(18,2)) +  isnull(cast(SalDet.Basic_Spl_Allowance as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Uniform as decimal(18,2)),0) +  isnull(cast(SalDet.Basic_Vehicle_Maintenance as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Communication as decimal(18,2)),0) +  isnull(cast(SalDet.Basic_Journ_Perid_Paper as decimal(18,2)),0) + isnull(cast(SalDet.Basic_Incentives as decimal(18,2)),0) +  cast(SalDet.WashingAllow as decimal(18,2)) + (AD.NFH_Work_Days_Statutory * (cast(SalDet.Basic_SM as decimal(18,2))))) - (Sum(SalDet.TotalDeductions))),-1)) > 0";
            query = query + " ) as P";
            DT_H_OT_B = objdata.RptEmployeeMultipleDetails(query);
            Response.Write("<td>" + DT_H_OT_B.Rows[0]["Emp_Count"].ToString() + "</td>");
            Response.Write("<td>" + DT_H_OT_B.Rows[0]["NetAmt"].ToString() + "</td>");
            Response.Write("<td>" + (Convert.ToDecimal(DT_R_OT_B.Rows[0]["Emp_Count"].ToString()) + Convert.ToDecimal(DT_H_OT_B.Rows[0]["Emp_Count"].ToString())).ToString() + "</td>");
            Response.Write("<td>" + (Convert.ToDecimal(DT_R_OT_B.Rows[0]["NetAmt"].ToString()) + Convert.ToDecimal(DT_H_OT_B.Rows[0]["NetAmt"].ToString())).ToString() + "</td>");
            Response.Write("</tr></table>");


            Response.Write("<table border='1'><tr><td colspan='2'>BALANCE (THROUGH CASH)</td>");
            //Get REGULAR Cash Amount
            DataTable DT_STM_Cash = new DataTable();
            query = "Select isnull(count(ExistingCode),0) as Emp_Count,sum(NetSalary) as NetAmt from (";
            query = query + "Select EmpDet.ExistingCode,Round(((SD.GrossEarnings + (AD.NFH_Work_Days * EmpDet.BaseSalary)) - SD.Total_Deduction_IF),-1) as NetSalary from Employee_Mst EmpDet";
            query = query + " inner join SalaryDetails SD on SD.Ccode COLLATE DATABASE_DEFAULT=EmpDet.CompCode COLLATE DATABASE_DEFAULT";
            query = query + " And SD.Lcode COLLATE DATABASE_DEFAULT=EmpDet.LocCode COLLATE DATABASE_DEFAULT And SD.ExisistingCode COLLATE DATABASE_DEFAULT=EmpDet.ExistingCode COLLATE DATABASE_DEFAULT";
            query = query + " inner Join AttenanceDetails AD on EmpDet.ExistingCode COLLATE DATABASE_DEFAULT = AD.ExistingCode COLLATE DATABASE_DEFAULT And EmpDet.LocCode COLLATE DATABASE_DEFAULT = AD.Lcode COLLATE DATABASE_DEFAULT";
            query = query + " where SD.Ccode='" + SessionCcode + "' And SD.Lcode='" + SessionLcode + "' And SD.Month='" + ddlMonths.SelectedItem.Text + "' And SD.FinancialYear='" + ddlFinance.SelectedValue + "'";
            query = query + " And EmpDet.CompCode='" + SessionCcode + "' And EmpDet.LocCode='" + SessionLcode + "' And (EmpDet.Wages='REGULAR')";
            query = query + " And AD.Ccode='" + SessionCcode + "' And AD.Lcode='" + SessionLcode + "' And AD.Months='" + ddlMonths.SelectedItem.Text + "' And AD.FinancialYear='" + ddlFinance.SelectedValue + "'";
            query = query + " And EmpDet.Salary_Through='1'";
            //Activate Employee Check
            if (Left_Employee == "1") { query = query + " and EmpDet.IsActive='No' and Month(convert(datetime,EmpDet.DOR,105))=Month(convert(datetime,'" + Left_Date + "', 105)) And Year(convert(datetime,EmpDet.DOR,105))=Year(convert(datetime,'" + Left_Date + "', 105))"; }
            else
            {
                if (Left_Date != "") { query = query + " and (convert(datetime,EmpDet.DOR,105) > convert(datetime,'" + Left_Date + "', 105) Or EmpDet.IsActive='Yes')"; }
            }
            query = query + " ) as P";
            DT_STM_Cash = objdata.RptEmployeeMultipleDetails(query);
            Response.Write("<td>" + DT_STM_Cash.Rows[0]["Emp_Count"].ToString() + "</td>");
            Response.Write("<td>" + DT_STM_Cash.Rows[0]["NetAmt"].ToString() + "</td>");

            //Get HOSTEL Cash Amount
            DataTable DT_WW_Cash = new DataTable();
            query = "Select isnull(count(ExistingCode),0) as Emp_Count,sum(NetSalary) as NetAmt from (";
            query = query + "Select EmpDet.ExistingCode,Round(((SD.GrossEarnings + (AD.NFH_Work_Days * EmpDet.BaseSalary)) - SD.Total_Deduction_IF),-1) as NetSalary from Employee_Mst EmpDet";
            query = query + " inner join SalaryDetails SD on SD.Ccode COLLATE DATABASE_DEFAULT=EmpDet.CompCode COLLATE DATABASE_DEFAULT";
            query = query + " And SD.Lcode COLLATE DATABASE_DEFAULT=EmpDet.LocCode COLLATE DATABASE_DEFAULT And SD.ExisistingCode COLLATE DATABASE_DEFAULT=EmpDet.ExistingCode COLLATE DATABASE_DEFAULT";
            query = query + " inner Join AttenanceDetails AD on EmpDet.ExistingCode COLLATE DATABASE_DEFAULT = AD.ExistingCode COLLATE DATABASE_DEFAULT And EmpDet.LocCode COLLATE DATABASE_DEFAULT = AD.Lcode COLLATE DATABASE_DEFAULT";
            query = query + " where SD.Ccode='" + SessionCcode + "' And SD.Lcode='" + SessionLcode + "' And SD.Month='" + ddlMonths.SelectedItem.Text + "' And SD.FinancialYear='" + ddlFinance.SelectedValue + "'";
            query = query + " And EmpDet.CompCode='" + SessionCcode + "' And EmpDet.LocCode='" + SessionLcode + "' And (EmpDet.Wages='HOSTEL')";
            query = query + " And AD.Ccode='" + SessionCcode + "' And AD.Lcode='" + SessionLcode + "' And AD.Months='" + ddlMonths.SelectedItem.Text + "' And AD.FinancialYear='" + ddlFinance.SelectedValue + "'";
            query = query + " And EmpDet.Salary_Through='1'";
            //Activate Employee Check
            if (Left_Employee == "1") { query = query + " and EmpDet.IsActive='No' and Month(convert(datetime,EmpDet.DOR,105))=Month(convert(datetime,'" + Left_Date + "', 105)) And Year(convert(datetime,EmpDet.DOR,105))=Year(convert(datetime,'" + Left_Date + "', 105))"; }
            else
            {
                if (Left_Date != "") { query = query + " and (convert(datetime,EmpDet.DOR,105) > convert(datetime,'" + Left_Date + "', 105) Or EmpDet.IsActive='Yes')"; }
            }
            query = query + " ) as P";
            DT_WW_Cash = objdata.RptEmployeeMultipleDetails(query);
            Response.Write("<td>" + DT_WW_Cash.Rows[0]["Emp_Count"].ToString() + "</td>");
            Response.Write("<td>" + DT_WW_Cash.Rows[0]["NetAmt"].ToString() + "</td>");

            Response.Write("<td>" + (Convert.ToDecimal(DT_STM_Cash.Rows[0]["Emp_Count"].ToString()) + Convert.ToDecimal(DT_WW_Cash.Rows[0]["Emp_Count"].ToString())).ToString() + "</td>");
            Response.Write("<td>" + (Convert.ToDecimal(DT_STM_Cash.Rows[0]["NetAmt"].ToString()) + Convert.ToDecimal(DT_WW_Cash.Rows[0]["NetAmt"].ToString())).ToString() + "</td>");
            Response.Write("</tr></table>");

            Response.End();
            Response.Clear();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Downloaded Successfully');", true);
        }
    }

    protected void BtnWages_Abstract_Click(object sender, EventArgs e)
    {
        try
        {
            bool ErrFlag = false;
            string CmpName = "";
            string Cmpaddress = "";
            int YR = 0;
            if (ddlMonths.SelectedItem.Text == "January")
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
                YR = YR + 1;
            }
            else if (ddlMonths.SelectedItem.Text == "February")
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
                YR = YR + 1;
            }
            else if (ddlMonths.SelectedItem.Text == "March")
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
                YR = YR + 1;
            }
            else
            {
                YR = Convert.ToInt32(ddlFinance.SelectedValue);
            }

            //if (ddlcategory.SelectedValue == "-Select-")
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select the Category');", true);
            //    ErrFlag = true;
            //}
            //else if ((txtEmployeeType.SelectedValue == "") || (txtEmployeeType.SelectedValue == "0"))
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select the Employee Type');", true);
            //    ErrFlag = true;
            //}

            if ((ddlMonths.SelectedValue == "0") || (ddlMonths.SelectedValue == ""))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select the Months');", true);
                ErrFlag = true;
            }


            string Other_State = "";
            string Non_Other_State = "";
            if (RdbOtherState.SelectedValue == "0")
            {
                Other_State = "";
                Non_Other_State = "";
            }
            else if (RdbOtherState.SelectedValue == "1")
            {
                Other_State = "Yes";
                Non_Other_State = "";
            }
            else if (RdbOtherState.SelectedValue == "2")
            {
                Other_State = "";
                Non_Other_State = "No";
            }
            else
            {
                Other_State = "";
                Non_Other_State = "";
            }
            //if (rdbPayslipFormat.SelectedValue == "2")
            //{
            //    if (RdbCashBank.SelectedValue != "2")
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select the Salary Through ON BANK');", true);
            //        ErrFlag = true;
            //    }
            //}
            //if (ChkOtherState.Checked == true)
            //{
            //    Other_State = "Yes";
            //}
            //else
            //{
            //    Other_State = "No";
            //}

            if (!ErrFlag)
            {
                //if (ddldept.SelectedValue == "0")
                //{
                //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Select the Department Properly');", true);
                //    ErrFlag = true;
                //}
                if (!ErrFlag)
                {
                    if (ddlcategory.SelectedValue == "STAFF")
                    {
                        Stafflabour = "STAFF";
                    }
                    else if (ddlcategory.SelectedValue == "LABOUR")
                    {
                        Stafflabour = "LABOUR";
                    }
                    string constr = ConfigurationManager.AppSettings["ConnectionString"];
                    SqlConnection con = new SqlConnection(constr);
                    //foreach (GridViewRow gvsal in gvSalary.Rows)
                    //{
                    //    Label lblEmpNo = (Label)gvsal.FindControl("lblExist");
                    //    string qry = "Update SalaryDetails set Process_Mode='" + 1 + "' where Month='" + ddlMonths.SelectedValue + "' and FinancialYear='" + ddlFinance.SelectedValue + "' and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and ExisistingCode='" + lblEmpNo.Text + "'";
                    //    SqlCommand cmd = new SqlCommand(qry, con);
                    //    con.Open();
                    //    cmd.ExecuteNonQuery();
                    //    con.Close();
                    //}
                    string Emp_ESI_Code = "";//ddESI.SelectedValue.ToString();
                    string Payslip_Format_Type = "";
                    if (SessionUserType == "2")
                    {
                        Payslip_Format_Type = rdbPayslipIFFormat.SelectedValue.ToString();
                    }
                    else
                    {
                        Payslip_Format_Type = rdbPayslipFormat.SelectedValue.ToString();
                    }
                    string Str_PFType = "";
                    if (SessionUserType == "2")
                    {
                        Str_PFType = RdpIFPF.SelectedValue.ToString();
                    }
                    else
                    {
                        Str_PFType = RdbPFNonPF.SelectedValue.ToString();
                    }

                    string Str_ChkLeft = "";
                    //Str_ChkLeft = ChkLeft.SelectedValue.ToString();
                    if (ChkLeft.Checked == true)
                    {
                        Str_ChkLeft = "1";
                    }
                    else { Str_ChkLeft = "0"; }

                    string SalaryType = "";
                    //if (SessionUserType == "2")
                    //{
                    //    SalaryType = rbIFsalary.SelectedValue;
                    //}
                    //else
                    //{
                    //    SalaryType = rbsalary.SelectedValue;
                    //}

                    string ExemptedStaff = "";
                    if (chkExment.Checked == true)
                    {
                        ExemptedStaff = "1";
                    }
                    string Bank_Name = "";
                    if (txtBankName.SelectedValue != "-Select-")
                    {
                        Bank_Name = txtBankName.SelectedValue;
                    }

                    ResponseHelper.Redirect("HR_View_Report_New.aspx?Cate=" + Stafflabour + "&Depat=" + ddldept.SelectedValue + "&Months=" + ddlMonths.SelectedItem.Text + "&yr=" + ddlFinance.SelectedValue + "&fromdate=" + txtfrom.Text + "&ToDate=" + txtTo.Text + "&Salary=" + SalaryType + "&CashBank=" + RdbCashBank.SelectedValue + "&ESICode=" + Emp_ESI_Code + "&EmpTypeCd=" + txtEmployeeType.SelectedValue.ToString() + "&EmpType=" + txtEmployeeType.SelectedItem.Text.ToString() + "&PayslipType=" + Payslip_Format_Type.ToString() + "&PFTypePost=" + Str_PFType.ToString() + "&Left_Emp=" + Str_ChkLeft.ToString() + "&Leftdate=" + txtLeftDate.Text + "&Division=" + txtDivision.Text + "&Report_Type=Wages_Abstract" + "&OtherState=" + Other_State + "&ExemptedStaff=" + ExemptedStaff + "&Bank_Name=" + Bank_Name + "&NonOtherState=" + Non_Other_State, "_blank", "");

                }
            }
        }
        catch (Exception ex)
        {
        }
    }

    protected void txtEmployeeType_SelectedIndexChanged(object sender, EventArgs e)
    {
        Load_Token_No();
    }

    private void Load_Token_No()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        txtToken_No.Items.Clear();
        query = "Select ExistingCode from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        query = query + " And Wages='" + txtEmployeeType.SelectedItem.Text + "' Order by ExistingCode Asc";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        txtToken_No.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["ExistingCode"] = "-Select-";
        dr["ExistingCode"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        txtToken_No.DataTextField = "ExistingCode";
        txtToken_No.DataValueField = "ExistingCode";
        txtToken_No.DataBind();
    }

    protected void btnCTC_Report_Click(object sender, EventArgs e)
    {
        bool ErrFlag = false;
        string SSQL = "";

        if (ddlcategory.SelectedValue == "-Select-")
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('Please Select the Category');", true);
            ErrFlag = true;
            return;
        }
        if (txtEmployeeType.SelectedItem.Text == "-Select-")
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('Please Select the Employee Type');", true);
            ErrFlag = true;
            return;
        }
        if (txtfrom.Text == "" || txtTo.Text == "")
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('Please Select the Fromdate and To Date');", true);
            ErrFlag = true;
            return;
        }
        if (!ErrFlag)
        {

            SSQL = "";
            SSQL = "Select Particular,Cost from Employee_Expenses where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
            SSQL = SSQL + " and Convert(date,start_Date,103)>=Convert(date,'" + txtfrom.Text + "',103) and Convert(date,'" + txtTo.Text + "',103)>=Convert(date,Next_Due_Date,103)";
            DataTable dt_Expenses = new DataTable();
            dt_Expenses = objdata.RptEmployeeMultipleDetails(SSQL);

            SSQL = "";
            SSQL = "Select ROW_NUMBER() OVER (Order BY EM.MachineID) as [S.No],EM.MachineID as Empno,EM.FirstName as Name,EM.DeptName,(SUBSTRING(SalDet.Month,1,3)+'-'+RIGHT(RTRIM(SalDet.Year),2)) as Month";
            SSQL = SSQL + " ,SalDet.Basic_SM as Basic_SM, SalDet.BasicAndDANew as DA,SalDet.BasicHRA ,SalDet.Conveyance ,SalDet.allowances4 as [Other Allw],SalDet.OTHoursAmtNew as [Over Time]";
            SSQL = SSQL + " , SalDet.GrossEarnings as [Monhly Earned Gross],SalDet.EmployeerPFone as [Empr PF],SalDet.EmployeerPFTwo as [Empr Pension],SalDet.Deduction5 as [Canteen],SalDet.ESI,SalDet.M_Ded2 as LWF";
            SSQL = SSQL + " from Employee_Mst EM inner join SalaryDetails SalDet on SalDet.Empno=EM.MachineID where EM.CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
            SSQL = SSQL + " and Convert(date,'" + txtfrom.Text + "',103)>=Convert(date,FromDate,103) and Convert(date,ToDate,103)>=Convert(date,'" + txtTo.Text + "',103)";
            SSQL = SSQL + " and EM.CatName='" + ddlcategory.SelectedValue + "' and EM.Wages='" + txtEmployeeType.SelectedItem.Text + "'";
            DataTable AutoDT = new DataTable();
            AutoDT = objdata.RptEmployeeMultipleDetails(SSQL);

            if (AutoDT.Rows.Count > 0)
            {
                string attachment = "attachment;filename=Payslip.xls";
                Response.ClearContent();
                Response.AddHeader("content-disposition", attachment);
                Response.ContentType = "application/ms-excel";
                DataTable dt = new DataTable();
                string CmpName = "";
                string Cmpaddress = "";
                SSQL = "Select Cname,Location,Address1,Address2,Location,Pincode from AdminRights where Ccode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
                dt = objdata.RptEmployeeMultipleDetails(SSQL);
                if (dt.Rows.Count > 0)
                {
                    CmpName = dt.Rows[0]["Cname"].ToString();
                    Cmpaddress = (dt.Rows[0]["Address1"].ToString() + ", " + dt.Rows[0]["Address2"].ToString() + "-" + dt.Rows[0]["Pincode"].ToString());
                }
                StringWriter stw = new StringWriter();
                HtmlTextWriter htextw = new HtmlTextWriter(stw);
                Response.Write("<table border=1>");
                Response.Write("<tr align='Center'>");
                Response.Write("<td colspan='19'>");
                Response.Write("" + CmpName + " - CTC REPORT");
                Response.Write("</td>");
                Response.Write("</tr>");
                Response.Write("<tr align='Center'>");
                Response.Write("<td colspan='19'>");
                Response.Write("" + SessionLcode + "");
                Response.Write("</td>");
                Response.Write("</tr>");
                Response.Write("<tr align='Center'>");
                Response.Write("<td colspan='19'>");
                Response.Write("" + Cmpaddress + "");
                Response.Write("</td>");
                Response.Write("</tr>");
                Response.Write("</table>");
                Response.Write("<table border=1>");
                Response.Write("<tr align='Center'>");
                Response.Write("<td >");
                Response.Write("S.No");
                Response.Write("</td>");
                Response.Write("<td >");
                Response.Write("Emp No");
                Response.Write("</td>");
                Response.Write("<td >");
                Response.Write("Name");
                Response.Write("</td>");
                Response.Write("<td >");
                Response.Write("Department");
                Response.Write("</td>");
                Response.Write("<td >");
                Response.Write("Month");
                Response.Write("</td>");
                Response.Write("<td >");
                Response.Write("Basic");
                Response.Write("</td>");
                Response.Write("<td >");
                Response.Write("Dearness Allowance");
                Response.Write("</td>");
                Response.Write("<td >");
                Response.Write("House Rent Allowance");
                Response.Write("</td>");
                Response.Write("<td >");
                Response.Write("Conveyance Allowance");
                Response.Write("</td>");
                Response.Write("<td >");
                Response.Write("Other Allw");
                Response.Write("</td>");
                Response.Write("<td >");
                Response.Write("Over Time");
                Response.Write("</td>");
                Response.Write("<td >");
                Response.Write("Monhly Earned Gross");
                Response.Write("</td>");
                Response.Write("<td >");
                Response.Write("Empr PF");
                Response.Write("</td>");
                Response.Write("<td >");
                Response.Write("Empr Pension");
                Response.Write("</td>");
                Response.Write("<td >");
                Response.Write("Canteen");
                Response.Write("</td>");
                for (int i = 0; i < dt_Expenses.Rows.Count; i++)
                {
                    Response.Write("<td >");
                    Response.Write(dt_Expenses.Rows[i]["Particular"].ToString());
                    Response.Write("</td>");
                }
                Response.Write("<td >");
                Response.Write("ESI");
                Response.Write("</td>");
                Response.Write("<td >");
                Response.Write("LWF");
                Response.Write("</td>");
                Response.Write("<td >");
                Response.Write("Monthly CTC");
                Response.Write("</td>");
                Response.Write("</tr>");
                for (int i = 0; i < AutoDT.Rows.Count; i++)
                {
                    string total = "0";
                    Response.Write("<tr>");
                    Response.Write("<td >");
                    Response.Write(AutoDT.Rows[i]["S.no"].ToString());
                    Response.Write("</td>");
                    Response.Write("<td >");
                    Response.Write(AutoDT.Rows[i]["EmpNo"].ToString());
                    Response.Write("</td>");
                    Response.Write("<td >");
                    Response.Write(AutoDT.Rows[i]["Name"].ToString());
                    Response.Write("</td>");
                    Response.Write("<td >");
                    Response.Write(AutoDT.Rows[i]["DeptName"].ToString());
                    Response.Write("</td>");
                    Response.Write("<td >");
                    Response.Write(AutoDT.Rows[i]["Month"].ToString());
                    Response.Write("</td>");
                    Response.Write("<td >");
                    Response.Write(AutoDT.Rows[i]["Basic_SM"].ToString());
                    Response.Write("</td>");
                    Response.Write("<td >");
                    Response.Write(AutoDT.Rows[i]["DA"].ToString());
                    Response.Write("</td>");
                    Response.Write("<td >");
                    Response.Write(AutoDT.Rows[i]["BasicHRA"].ToString());
                    Response.Write("</td>");
                    Response.Write("<td >");
                    Response.Write(AutoDT.Rows[i]["Conveyance"].ToString());
                    Response.Write("</td>");
                    Response.Write("<td >");
                    Response.Write(AutoDT.Rows[i]["Other Allw"].ToString());
                    Response.Write("</td>");
                    Response.Write("<td >");
                    Response.Write(AutoDT.Rows[i]["Over Time"].ToString());
                    Response.Write("</td>");
                    Response.Write("<td >");
                    Response.Write(AutoDT.Rows[i]["Monhly Earned Gross"].ToString());
                    total = Convert.ToDecimal(AutoDT.Rows[i]["Monhly Earned Gross"]).ToString();
                    Response.Write("</td>");
                    Response.Write("<td >");
                    Response.Write(AutoDT.Rows[i]["Empr PF"].ToString());
                    total = (Convert.ToDecimal(total) + Convert.ToDecimal(AutoDT.Rows[i]["Empr PF"])).ToString();
                    Response.Write("</td>");
                    Response.Write("<td >");
                    Response.Write(AutoDT.Rows[i]["Empr Pension"].ToString());
                    total = (Convert.ToDecimal(total) + Convert.ToDecimal(AutoDT.Rows[i]["Empr Pension"])).ToString();
                    Response.Write("</td>");
                    Response.Write("<td >");
                    Response.Write(AutoDT.Rows[i]["Canteen"].ToString());
                    total = (Convert.ToDecimal(total) + Convert.ToDecimal(AutoDT.Rows[i]["Canteen"])).ToString();
                    Response.Write("</td>");
                    for (int j = 0; j < dt_Expenses.Rows.Count; j++)
                    {
                        Response.Write("<td >");
                        Response.Write(dt_Expenses.Rows[j]["Cost"].ToString());
                        Response.Write("</td>");
                        total = (Convert.ToDecimal(total) + Convert.ToDecimal(dt_Expenses.Rows[j]["Cost"])).ToString();
                    }
                    Response.Write("<td >");
                    Response.Write(AutoDT.Rows[i]["ESI"].ToString());
                    total = (Convert.ToDecimal(total) + Convert.ToDecimal(AutoDT.Rows[i]["ESI"])).ToString();
                    Response.Write("</td>");
                    Response.Write("<td >");
                    Response.Write(AutoDT.Rows[i]["LWF"].ToString());
                    total = (Convert.ToDecimal(total) + Convert.ToDecimal(AutoDT.Rows[i]["LWF"])).ToString();
                    Response.Write("</td>");
                    Response.Write("<td >");
                    Response.Write(total);
                    Response.Write("</td>");
                    Response.Write("</tr>");
                }
                Response.Write("</table>");
                Response.End();
                Response.Clear();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('No Records Found!!!');", true);
            }
        }
    }

    protected void BtnSummary_Click(object sender, EventArgs e)
    {
        string SSQL = "";
        DataGrid grid = new DataGrid();

        AutoTable.Columns.Add("Name");
        AutoTable.Columns.Add("Total");

        AutoTable.Rows.Add("PF Gross");
        AutoTable.Rows.Add("Net_Pay");
        AutoTable.Rows.Add("Total_Deduction");
        AutoTable.Rows.Add("PT_Tax");
        AutoTable.Rows.Add("Employeer PF");
        AutoTable.Rows.Add("Employeer ESI");
        AutoTable.Rows.Add("Round Net Pay");

        string[] Year = ddlFinance.SelectedItem.Text.Split('-');
        string PreYear = Year[0];

        SSQL = "select sum((cast(GrossEarnings as decimal(18,2))-cast(BasicHRA as decimal(18,2))-cast(allowances3 as decimal(18,2)))-cast(OTHoursAmtNew as decimal(18,2))) [PF Gross],sum(NetPay)[Net Pay],sum(TotalDeductions)[Total Deduction],sum(M_Ded1)[PT Tax],";
        SSQL = SSQL + "sum(EmployeerPFTwo)[Employeer PF],sum(EmployeerESI)[Employeer ESI],sum(RoundOffNetPay) [Round Net Pay]";
        SSQL = SSQL + "from SalaryDetails where Month='" + ddlMonths.SelectedItem.Text + "' and Year='" + PreYear + "' and Wagestype='2' and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
        //SSQL = SSQL + "";
        DataTable dt = objdata.RptEmployeeMultipleDetails(SSQL);

        if (dt.Rows.Count > 0)
        {
            AutoTable.NewRow();
            AutoTable.Rows.Add();
            string Total = "Total";
            string PFGross = "";

            AutoTable.Rows[0][1] = dt.Rows[0]["PF Gross"].ToString();
            AutoTable.Rows[1]["" + Total + ""] = dt.Rows[0]["Net Pay"].ToString();
            AutoTable.Rows[2]["" + Total + ""] = dt.Rows[0]["Total Deduction"].ToString();
            AutoTable.Rows[3]["" + Total + ""] = dt.Rows[0]["PT Tax"].ToString();
            AutoTable.Rows[4]["" + Total + ""] = dt.Rows[0]["Employeer PF"].ToString();
            AutoTable.Rows[5]["" + Total + ""] = dt.Rows[0]["Employeer ESI"].ToString();
            AutoTable.Rows[6]["" + Total + ""] = dt.Rows[0]["Round Net Pay"].ToString();
        }


        grid.DataSource = AutoTable;
        grid.DataBind();
        string attachment = "attachment;filename=Salary_Summary_REPORT.xls";
        Response.ClearContent();
        Response.AddHeader("content-disposition", attachment);
        Response.ContentType = "application/ms-excel";
        grid.HeaderStyle.Font.Bold = true;
        System.IO.StringWriter stw = new System.IO.StringWriter();
        HtmlTextWriter htextw = new HtmlTextWriter(stw);
        grid.RenderControl(htextw);
        Response.Write("<table>");
        Response.Write("<tr Font-Bold='true' align='Center'>");
        Response.Write("<td colspan='10'>");
        Response.Write("<a style=\"font-weight:bold\">SALARY SUMMARY-" + Session["Lcode"].ToString() + "-" + Convert.ToDateTime(DateTime.Now) + "</a>");

        Response.Write("</td>");
        Response.Write("</tr>");

        Response.Write("</table>");
        Response.Write(stw.ToString());
        Response.End();
        Response.Clear();
    }
}
