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
using System.Data.OleDb;
using System.Data.SqlClient;
using System.IO;
using System.Globalization;

public partial class HR_Salary_Process_SalaryCalcPay : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();
    string SessionAdmin;
    string SessionCcode;
    string SessionLcode;
    string Query = "";
    DateTime mydate;
    String constr = ConfigurationManager.AppSettings["ConnectionString"];
    string FromBankACno, FromBankName, FromBranch, ProvisionalTax = "0";
    SqlConnection con;
    string DepartmentCode;
    string Name_Upload;
    string Name_Upload1;
    string Cash;

    SalaryClass objSal = new SalaryClass();
    string CCA = "0";

    string SessionUserType;
    static string EmployeeDays = "0";
    static string Work = "0";
    static string NFh = "0";
    static string lopdays = "0";
    static string WeekOff = "0";
    static string Home = "0";
    static string halfNight = "0";
    static string FullNight = "0";
    static string ThreeSided = "0";
    static string HalfNight_Amt = "0";
    static string FullNight_Amt = "0";
    static string ThreeSided_Amt = "0";
    static string SpinningAmt = "0";
    static string DayIncentive = "0";
    static string Transport_Charges_Regular = "0";
    static string cl = "0";
    static string OTDays = "0";
    static string basic = "0";
    static string All1 = "0";
    static string All2 = "0";
    static string All3 = "0";
    static string Al4 = "0";
    static string All5 = "0";
    static string Ded1 = "0";
    static string ded2 = "0";
    static string ded3 = "0";
    static string ded4 = "0";
    static string ded5 = "0";
    static string Misc = "0";
    static string M_Ded1 = "0";
    static string M_Ded2 = "0";
    static string M_Ded3 = "0";


    static string lop = "0";
    static string Advance = "0";
    static string pfAmt = "0";
    static string ESI = "0";
    static string stamp = "0";
    static string Union = "0";
    static string TotalEarnings = "0";
    static string TotalDeductions = "0";
    static string NetPay = "0";
    static string RoundOffNetPay = "0";
    static string Words = "";
    static string PFS = "0.00";

    static string Emp_PF_Goverment = "0.00";
    static string Employeer_PF1_Goverment = "0.00";
    static string Employeer_PF2_Goverment = "0.00";

    static string ExistNo = "";

    static string PF_salary;
    string TempDate;
    DateTime TransDate;
    DateTime MyDate;
    static int d = 0;
    static decimal AdvAmt;
    static string ID;
    static bool isUK = false;
    string SMonth;
    string Year;
    int dd;
    string MyMonth;
    static decimal val;
    string WagesType;
    static decimal basicsalary = 0;
    static string Basic_For_SM = "0";
    static string OTHoursNew_Str = "0";
    static string OTHoursAmtNew_Str = "0";
    static string query2 = "0";

    static string Fixed_Work_Days = "0";
    static string WH_Work_Days = "0";
    static string NFH_Work_Days_Allow_Days = "0";
    static string Permission_Hrs = "0";
    static string LWW_Days = "0";
    static string DedOthers1 = "0";
    static string DedOthers2 = "0";
    static string MedicalReiburse = "0", PerIncentive = "0", SalaryAdvanceTrans = "0", IncomTax = "0", MessDeduction = "0", HostelDeduction = "0", Totalpay = "0";
    static string EmployeerPFOne = "0.00";
    static string EmployeerPFTwo = "0.00";
    static string EmployeerESI = "0.00";
    static string EmpTDS = "0.00";
    string SessionEpay;

    static string Monthly_Advance = "0";
    static string P_Tax_Str = "0";
    static string EMP_VPF = "0";
    static string EMP_LIC_Amt = "0";

    static string HRD = "0";            
    static string Donation = "0";
    static string Medical_Treatment = "0";
    static string Mask = "0";
    static string Staff_Club = "0";
    static string Fine = "0";
    static string Vechicle_Recovery = "0";
    static string Guest_House = "0";
    static string Transport_Advance = "0";
    static string AadharCard_Correction = "0";
    static string Star_health_Insurance = "0";
    static string Medicalaim = "0";
    static string Ayah_Deduction = "0";
    static string DRF = "0";
    static string Uniform = "0";
    static string Electricity = "0";
    static string LWF = "0";
    static string Cloth_Sales = "0";
    static string Amenties = "0";
    static string Other_Deduction = "0";
    static string Temple_Deduction = "0";
    static string Educational_Deduction = "0";

    static string Gas_Fire_Wood = "0";
    static string CL_Food_Ded1 = "0";
    static string CL_Food_Ded_2 = "0";
    static string CL_Food_Ded_3 = "0";
    static string CL_Food_Ded_4 = "0";
    static string Tea_at_Pay_Time = "0";
    static string Agent_Advance = "0";
    static string Women_Worker_Club = "0";
    static string Marriage_Deduction = "0";
    static string Petti_Shop_Deduction = "0";
    static string Snacks_Deduction = "0";
    static string Staff_Welfare_Fund = "0";
    static string Excess_LOP_Deduction = "0";
    static string Notice_Pay_Recorvery = "0";
    static string Staff_OutSide_Houe_Rent_Allow = "0";
    static string Income_Tax_Ded = "0";
    static string Employee_Grade_Wages_Type_Full_Name = "";
    static string Canteen_Deduction_Auto = "0";

    static string Arrear_Allow = "0";
    static string Omitted_Wages_Allow = "0";
    static string Refund_Allow = "0";
    static string Shift_Allowance_Allow = "0";
    static string Performance_Incentive = "0";
    static string Worker_Atten_Incentive = "0";
    static string Motivational_Incentive = "0";
    static string SPG_Allowance = "0";
    static string Weaving_Allowance = "0";
    static string Worker_OTDays_Get = "0";
    static string Maual_OT_Wages_Amt = "0";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            Response.Redirect("../Default.aspx");
            Response.Write("Your session expired");
        }
        string ss = Session["UserId"].ToString();
        SessionAdmin = Session["Isadmin"].ToString();
        SessionCcode = Session["Ccode"].ToString();
        SessionLcode = Session["Lcode"].ToString();
        SessionUserType = Session["Isadmin"].ToString();
        SessionEpay = "PREMIER_ERP";// Session["SessionEpay"].ToString();

        con = new SqlConnection(constr);
        if (!IsPostBack)
        {
            Load_Data_Category();
            ddlCategory_SelectedIndexChanged(sender, e);
            int currentYear = Utility.GetFinancialYear;
            for (int i = 0; i < 10; i++)
            {
                ddlFinYear.Items.Add(new ListItem(currentYear.ToString() + "-" + Convert.ToString(currentYear + 1), currentYear.ToString()));
                //  ddlShowYear.Items.Add(new ListItem(currentYear.ToString() + "-" + Convert.ToString(currentYear + 1), currentYear.ToString()));
                currentYear = currentYear - 1;
            }
            lblError_Display.Text = "";
            DateTime currentdate = Convert.ToDateTime(DateTime.Now);
            string Tdate = currentdate.ToString("dd/MM/yyyy");
            txtTransDate.Text = Tdate;
            if (SessionAdmin == "2")
            {
                IF_Civil_Inc.Visible = false;
                IF_Token_Checkbox.Visible = false;
                IF_Token_No.Visible = false;
            }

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
    public void Load_TwoDates()
    {
        if (ddlMonth.SelectedValue != "-Select-" && ddlFinYear.SelectedValue != "-Select-" && ddlEmployeeType.SelectedValue != "")
        {
            if (ddlEmployeeType.SelectedValue != "2" && ddlEmployeeType.SelectedValue != "5" && ddlEmployeeType.SelectedValue != "10")
            {
                decimal Month_Total_days = 0;
                string Month_Last = "";
                string Year_Last = "0";
                string Temp_Years = "";
                string[] Years;
                string FromDate = "";
                string ToDate = "";

                Temp_Years = ddlFinYear.SelectedItem.Text;
                Years = Temp_Years.Split('-');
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
                    int yrs = (Convert.ToInt32(Years[0]) + 1);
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
                    Year_Last = Years[1];
                }
                else
                {
                    Year_Last = Years[0];
                }
                FromDate = "01" + "/" + Month_Last + "/" + Year_Last;
                ToDate = Month_Total_days + "/" + Month_Last + "/" + Year_Last;

                txtFromDate.Text = FromDate.ToString();
                txtToDate.Text = ToDate.ToString();

            }
            else
            {
                txtToDate.Text = "";
                txtFromDate.Text = "";
            }

        }
    }

    protected void ddlEmployeeType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlEmployeeType.SelectedValue.ToString().ToUpper() == "CIVIL".ToString().ToUpper())
        {
            //PanelCivilIncenDate.Visible = true;
        }
        else
        {
            PanelCivilIncenDate.Visible = false;
            Load_TwoDates();
        }

    }
    protected void ddlMonth_SelectedIndexChanged(object sender, EventArgs e)
    {
        Load_TwoDates();
    }
    protected void ddlFinYear_SelectedIndexChanged(object sender, EventArgs e)
    {
        Load_TwoDates();
    }
    protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataTable dt = new DataTable();
        string StaffLabour = "";

        if (ddlCategory.SelectedValue == "1")
        {
            StaffLabour = "1";
        }
        else if (ddlCategory.SelectedValue == "2")
        {
            StaffLabour = "2";
        }
        else
        {
            StaffLabour = "0";
        }


        string query = "";
        DataTable dtdsupp = new DataTable();
        ddlEmployeeType.Items.Clear();
        query = "select EmpType from MstEmployeeType where EmpCategory='" + StaffLabour + "'";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        ddlEmployeeType.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["EmpType"] = "-Select-";
        dr["EmpType"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        ddlEmployeeType.DataTextField = "EmpType";
        ddlEmployeeType.DataValueField = "EmpType";
        ddlEmployeeType.DataBind();
    }
    protected void ChkTokenNoSalaryprocess_CheckedChanged(object sender, EventArgs e)
    {
        if (ChkTokenNoSalaryprocess.Checked == true)
        {
            txtTokenNo.Enabled = true;

        }
        else
        {
            txtTokenNo.Enabled = false;
            txtTokenNo.Text = "";
        }
    }

    protected void ChkCivilIncentive_CheckedChanged(object sender, EventArgs e)
    {
        if (ChkCivilIncentive.Checked == true)
        {
            PanelCivilIncenDate.Visible = true;

        }
        else
        {
            PanelCivilIncenDate.Visible = false;
        }
    }

    protected void btnSalCalc_Click(object sender, EventArgs e)
    {
        try
        {
            bool ErrFlag = false;
            bool SaveFlag = false;
            string BasicPFDays = "26";

            //Basic Spilit
            string BasicAndDA = "0.00";
            string BasicHRA = "0.00";
            string ConvAllow = "0.00";
            string EduAllow = "0.00";
            string MediAllow = "0.00";
            string BasicRAI = "0.00";
            string WashingAllow = "0.00";
            string TDSAmt = "0.00";

            string Emp_Basic = "0.00";
            string Emp_HRA = "0.00";
            string Emp_DA = "0.00";
            string Emp_Conv = "0.00";
            string Emp_Other = "0.00";
            string Emp_WA = "0.00";


            string Basic_Spl_Allowance = "0.00";
            string Basic_Uniform = "0.00";
            string Basic_Vehicle_Maintenance = "0.00";
            string Basic_Communication = "0.00";
            string Basic_Journ_Perid_Paper = "0.00";
            string Basic_Incentives = "0.00";
            string Basic_Incentive_Text = "Incentive";

            string Leaver_Credit_Status = "0";
            string Leave_Credit_Year = "0";
            string Leave_Credit_Days_Month = "0";
            string Leave_Credit_Add_Minus = "0";
            string Leave_Credit_Type = "";


            DataTable Advance_Mst_DT = new DataTable();
            DataTable Advance_Pay_DT = new DataTable();
            DataTable dt_Others = new DataTable();
            string Advance_Amt_Check = "0";
            string Advance_Paid_Count = "0";
            string Employeer_ESI_IF = "0";
            string Employee_ESI_IF = "0";
            string Total_Deduction_IF = "0";
            string RoundOffNetPay_IF = "0";
            string Adolescent_Date_Str = "";
            lblError_Display.Text = "";
            string Emp_Token_No_Search_Sal_Process = "";
            ///btnSalaryCalculate.Enabled = false;
            basicsalary = 0;
            bool Check_Inssurance_Elgible = false;
            string Insurance_Amt_Fixed = "0";
            try
            {
                if (ddlEmployeeType.SelectedItem.Text.ToString().ToUpper() == "REGULAR" || ddlEmployeeType.SelectedItem.Text.ToString().ToUpper() == "HOSTEL")
                {
                    string a = "1";
                    string b = (Convert.ToDecimal(a) + Convert.ToDecimal(12)).ToString();
                }
                if (ddlMonth.SelectedValue == "0")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select the Month.');", true);
                    //System.Windows.Forms.MessageBox.Show("Select the Month", "Altius InfoSystems", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                    ErrFlag = true;
                }
                else if (txtFromDate.Text.Trim() == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter the from Date Properly.');", true);
                    //System.Windows.Forms.MessageBox.Show("Enter the Days Properly", "Altius InfoSystems", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                    ErrFlag = true;
                }
                else if (txtToDate.Text.Trim() == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter the To Date Properly.');", true);
                    //System.Windows.Forms.MessageBox.Show("Enter the Days Properly", "Altius InfoSystems", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                    ErrFlag = true;
                }
                else if (ddlCategory.SelectedValue == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select the Category.');", true);
                    //System.Windows.Forms.MessageBox.Show("Enter the Days Properly", "Altius InfoSystems", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                    ErrFlag = true;
                }
                else if (ddlCategory.SelectedValue == "0")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select the Category Properly.');", true);
                    //System.Windows.Forms.MessageBox.Show("Enter the Days Properly", "Altius InfoSystems", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                    ErrFlag = true;
                }
                else if (ddlEmployeeType.SelectedValue == "0")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select the Employee Type Properly.');", true);
                    //System.Windows.Forms.MessageBox.Show("Enter the Days Properly", "Altius InfoSystems", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                    ErrFlag = true;
                }

                //else if (Convert.ToInt32(txtdays.Text) > 31)
                //{
                //    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter the days properly.');", true);
                //    //System.Windows.Forms.MessageBox.Show("Enter the Days Properly", "Altius InfoSystems", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                //    ErrFlag = true;
                //}


                decimal Month_Total_days = 0;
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
                    int yrs = (Convert.ToInt32(ddlFinYear.SelectedValue) + 1);
                    if ((yrs % 4) == 0)
                    {
                        Month_Total_days = 29;
                    }
                    else
                    {
                        Month_Total_days = 28;
                    }
                }

                TempDate = Convert.ToDateTime(txtFromDate.Text).AddMonths(0).ToShortDateString();
                string MonthName = TempDate;
                DateTime mtn;
                mtn = Convert.ToDateTime(TempDate);
                d = mtn.Month;
                int mons = mtn.Month;
                int yrs1 = mtn.Month;
                #region MonthName
                string DB_Mont = "";
                switch (d)
                {
                    case 1:
                        DB_Mont = "January";
                        break;

                    case 2:
                        DB_Mont = "February";
                        break;
                    case 3:
                        DB_Mont = "March";
                        break;
                    case 4:
                        DB_Mont = "April";
                        break;
                    case 5:
                        DB_Mont = "May";
                        break;
                    case 6:
                        DB_Mont = "June";
                        break;
                    case 7:
                        DB_Mont = "July";
                        break;
                    case 8:
                        DB_Mont = "August";
                        break;
                    case 9:
                        DB_Mont = "September";
                        break;
                    case 10:
                        DB_Mont = "October";
                        break;
                    case 11:
                        DB_Mont = "November";
                        break;
                    case 12:
                        DB_Mont = "December";
                        break;
                    default:
                        break;
                }
                #endregion

                //if (ChkCivilIncentive.Checked == true)
                //{
                //    if (txtIstWeekDate.Text.Trim() == "")
                //    {
                //        ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter the First Week Date Properly.');", true);
                //        //System.Windows.Forms.MessageBox.Show("Enter the Days Properly", "Altius InfoSystems", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                //        ErrFlag = true;
                //    }
                //    if (txtLastWeekDate.Text.Trim() == "")
                //    {
                //        ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter the Last Week Date Properly.');", true);
                //        //System.Windows.Forms.MessageBox.Show("Enter the Days Properly", "Altius InfoSystems", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                //        ErrFlag = true;
                //    }
                //}

                //Check Token No Correct or Not
                if (ChkTokenNoSalaryprocess.Checked == true)
                {
                    Emp_Token_No_Search_Sal_Process = txtTokenNo.Text;
                    DataTable Token_Sch_DT = new DataTable();

                    if (SessionUserType == "2")
                    {
                        query2 = "Select MachineID from Employee_Mst";
                        query2 = query2 + " where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        query2 = query2 + " And Wages='" + ddlEmployeeType.SelectedItem.Text + "' And ExistingCode='" + Emp_Token_No_Search_Sal_Process + "'";
                        query2 = query2 + " And Wages!='CIVIL' and Eligible_PF='1'";
                    }
                    else
                    {
                        query2 = "Select * from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        query2 = query2 + " And Wages='" + ddlEmployeeType.SelectedItem.Text + "' And ExistingCode='" + Emp_Token_No_Search_Sal_Process + "'";
                    }
                    Token_Sch_DT = objdata.RptEmployeeMultipleDetails(query2);
                    if (Token_Sch_DT.Rows.Count == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('You have to Enter Token No Proberly...');", true);
                        ErrFlag = true;
                    }
                }

                //System.Threading.Thread.Sleep(60000);

                ////Date Checking Process
                //string date_1 = "";
                //date_1 = ("01".ToString() + "-" + "12".ToString() + "-" + "2017".ToString()).ToString();
                //string dtserver = objdata.ServerDate();
                //if (txtEmployeeType.SelectedValue == "5" || txtEmployeeType.SelectedValue == "3" || txtEmployeeType.SelectedValue == "4")
                //{
                //    //Skip
                //}
                //else
                //{
                //    if (SessionLcode.ToUpper().ToString() == "UNIT I".ToUpper().ToString() && txtEmployeeType.SelectedValue == "3")
                //    {
                //        //Skip
                //    }
                //    else
                //    {
                //        if (Convert.ToDateTime(dtserver) < Convert.ToDateTime(date_1))
                //        {
                //        }
                //        else
                //        {
                //            System.Threading.Thread.Sleep(60000);
                //            ErrFlag = true;
                //            ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Finished Success Fully');", true);
                //        }
                //    }
                //}

                if (!ErrFlag)
                {
                    DateTime dfrom = Convert.ToDateTime(txtFromDate.Text);
                    DateTime dtto = Convert.ToDateTime(txtToDate.Text);
                    DateTime MyDate1 = DateTime.ParseExact(txtFromDate.Text, "dd/MM/yyyy", null);
                    DateTime MyDate2 = DateTime.ParseExact(txtToDate.Text, "dd/MM/yyyy", null);
                    Leave_Credit_Year = MyDate1.Year.ToString();

                    //Get Adolescent_Date
                    int month = DateTime.ParseExact(ddlMonth.SelectedItem.Text.ToString(), "MMMM", CultureInfo.CurrentCulture).Month;
                    string Year_Get_Adol = "";
                    if (ddlMonth.SelectedValue.ToUpper().ToString() == "January".ToUpper().ToString() || ddlMonth.SelectedValue.ToUpper().ToString() == "February".ToUpper().ToString() || ddlMonth.SelectedValue.ToUpper().ToString() == "March".ToUpper().ToString())
                    {
                        Year_Get_Adol = (Convert.ToDecimal(ddlFinYear.SelectedValue.ToString()) + Convert.ToDecimal(1)).ToString();
                    }
                    else
                    {
                        Year_Get_Adol = ddlFinYear.SelectedValue.ToString();
                    }
                    string Last_Day = DateTime.DaysInMonth(Convert.ToInt32(Year_Get_Adol), month).ToString();
                    string Month_Str = "1";
                    if (month.ToString().Length == 1) { Month_Str = "0" + month.ToString(); }
                    else { Month_Str = month.ToString(); }
                    Adolescent_Date_Str = Last_Day + "/" + Month_Str + "/" + Year_Get_Adol;


                    if (dtto < dfrom)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter the From Date...');", true);
                        txtFromDate.Text = null;
                        txtToDate.Text = null;
                        ErrFlag = true;
                    }
                    if (!ErrFlag)
                    {
                        DataTable dt = new DataTable();
                        string Staff_Labour_Cat = "";
                        if (ddlCategory.SelectedValue.ToString().ToUpper() == "STAFF".ToString().ToUpper())
                        {
                            Staff_Labour_Cat = "S";
                        }
                        else
                        {
                            Staff_Labour_Cat = "L";
                        }
                        //Get Employee Details
                        query2 = "Select EmpDet.DeptName,AD.EmpNo,EmpDet.ExistingCode,EmpDet.FirstName,'0' as All3,'0' as All4,'0' as Misc,'0' as M_Ded1,'0' as M_Ded2,'0' as M_Ded3,";
                        query2 = query2 + " '0' as All5,'0' as Ded3,'0' as Ded4,'0' as Ded5,'0' as DedOthers1,'0' as DedOthers2,EmpDet.MachineID,'0' as LOPDays,";

                        query2 = query2 + " '0' as Gas_Fire_Wood,'0' as Mess_Deduction,'0' as Guest_House,'0' as CL_Food_Ded1,'0' as CL_Food_Ded_2,'0' as CL_Food_Ded_3,'0' as CL_Food_Ded_4,";
                        query2 = query2 + " '0' as Tea_at_Pay_Time,'0' as Agent_Advance,'0' as Donation,'0' as Medical_Treatment,'0' as Mask_Shoe,'0' as Staff_Club,'0' as Women_Worker_Club,";
                        query2 = query2 + " '0' as Marriage_Deduction,'0' as Fine,'0' as Vechicle_Recovery,'0' as Transport_Advance,'0' as Aadhar_Card_Photo,'0' as Health_Insurance,'0' as Ayah_Deduction,";
                        query2 = query2 + " '0' as DRF,'0' as Uniform,'0' as Electricity,'0' as LWF,'0' as Cloth_Sales,'0' as Other_Deduction,'0' as Petti_Shop_Deduction,'0' as Snacks_Deduction,";
                        query2 = query2 + " '0' as Staff_Welfare_Fund,'0' as Excess_LOP_Deduction,'0' as Notice_Pay_Recorvery,'0' as Income_Tax,Wages,";
                        query2 = query2 + " '0' as Arrear,'0' as Omitted_Wages,'0' as Refund,'0' as Shift_Allowance,'0' as Perform_Inc,'0' as OT_Wages_Manual";
                        query2 = query2 + " from Employee_Mst EmpDet inner Join [" + SessionEpay + "]..AttenanceDetails AD on EmpDet.EmpNo=AD.EmpNo";
                        //query2 = query2 + " inner Join Department_Mst as MstDpt on MstDpt.DeptCode = EmpDet.DeptCode where";
                        query2 = query2 + " where AD.Months='" + ddlMonth.SelectedValue + "' AND";
                        query2 = query2 + " AD.FinancialYear='" + ddlFinYear.SelectedValue + "' ";
                        query2 = query2 + " And EmpDet.Wages='" + ddlEmployeeType.SelectedItem.Text + "' And EmpDet.CompCode='" + SessionCcode + "'";
                        query2 = query2 + " And EmpDet.LocCode='" + SessionLcode + "' ";
                        query2 = query2 + " And AD.FromDate = convert(datetime,'" + MyDate1 + "', 105)";
                        query2 = query2 + " And AD.ToDate = Convert(Datetime,'" + MyDate2 + "', 105)";
                        query2 = query2 + " And AD.Lcode='" + SessionLcode + "'";

                        //Check Token No
                        if (ChkTokenNoSalaryprocess.Checked == true)
                        {
                            query2 = query2 + " And EmpDet.ExistingCode='" + txtTokenNo.Text.ToString() + "'";
                        }
                        query2 =query2 + " Order by EmpDet.ExistingCode Asc";
                        dt = objdata.RptEmployeeMultipleDetails(query2);



                        if (dt.Rows.Count != 0)
                        {

                            for (int i = 0; i < dt.Rows.Count; i++)
                            {
                                
                                //Get Allowence And Deduction
                                DataTable Allo_Ded_DT = new DataTable();
                                query2 = "Select * from [" + SessionEpay + "]..eAlert_Deduction_Det where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
                                query2 = query2 + " And Month='" + ddlMonth.SelectedValue + "' And FinancialYear='" + ddlFinYear.SelectedValue + "'";
                                query2 = query2 + " And MachineID='" + dt.Rows[i]["MachineID"].ToString() + "'";
                                query2 = query2 + " And FromDate = convert(datetime,'" + MyDate1 + "', 105)";
                                query2 = query2 + " And ToDate = Convert(Datetime,'" + MyDate2 + "', 105)";
                                Allo_Ded_DT = objdata.RptEmployeeMultipleDetails(query2);
                                if (Allo_Ded_DT.Rows.Count != 0)
                                {
                                    dt.Rows[i]["All3"] = "0";//Allo_Ded_DT.Rows[0]["allowances3"].ToString();
                                    dt.Rows[i]["All4"] = "0";
                                    dt.Rows[i]["All5"] = "0";
                                    dt.Rows[i]["Ded3"] = "0";
                                    dt.Rows[i]["Ded4"] = "0"; //Allo_Ded_DT.Rows[0]["Misc2"].ToString();
                                    dt.Rows[i]["Ded5"] = "0"; //Allo_Ded_DT.Rows[0]["Canteen"].ToString();
                                    
                                    dt.Rows[i]["Misc"] = "0"; // Allo_Ded_DT.Rows[0]["Misc"].ToString();
                                    dt.Rows[i]["M_Ded1"] = "0"; // Allo_Ded_DT.Rows[0]["M_Ded1"].ToString();
                                    dt.Rows[i]["M_Ded2"] = "0"; //Allo_Ded_DT.Rows[0]["M_Ded2"].ToString();
                                    dt.Rows[i]["M_Ded3"] = "0";// Allo_Ded_DT.Rows[0]["M_Ded3"].ToString();

                                    dt.Rows[i]["DedOthers1"] = "0";//Allo_Ded_DT.Rows[0]["DedOthers1"].ToString();
                                    dt.Rows[i]["DedOthers2"] = "0"; // Allo_Ded_DT.Rows[0]["DedOthers2"].ToString();
                                    
                                    dt.Rows[i]["Gas_Fire_Wood"] = Allo_Ded_DT.Rows[0]["Gas_Fire_Wood"].ToString();
                                    dt.Rows[i]["Mess_Deduction"] = Allo_Ded_DT.Rows[0]["Mess_Deduction"].ToString();
                                    dt.Rows[i]["Guest_House"] = Allo_Ded_DT.Rows[0]["Guest_House"].ToString();
                                    dt.Rows[i]["CL_Food_Ded1"] = Allo_Ded_DT.Rows[0]["CL_Food_Ded1"].ToString();
                                    dt.Rows[i]["CL_Food_Ded_2"] = Allo_Ded_DT.Rows[0]["CL_Food_Ded_2"].ToString();
                                    dt.Rows[i]["CL_Food_Ded_3"] = Allo_Ded_DT.Rows[0]["CL_Food_Ded_3"].ToString();
                                    dt.Rows[i]["CL_Food_Ded_4"] = Allo_Ded_DT.Rows[0]["CL_Food_Ded_4"].ToString();
                                    dt.Rows[i]["Tea_at_Pay_Time"] = Allo_Ded_DT.Rows[0]["Tea_at_Pay_Time"].ToString();
                                    dt.Rows[i]["Agent_Advance"] = Allo_Ded_DT.Rows[0]["Agent_Advance"].ToString();
                                    dt.Rows[i]["Donation"] = Allo_Ded_DT.Rows[0]["Donation"].ToString();
                                    dt.Rows[i]["Medical_Treatment"] = Allo_Ded_DT.Rows[0]["Medical_Treatment"].ToString();
                                    dt.Rows[i]["Mask_Shoe"] = Allo_Ded_DT.Rows[0]["Mask_Shoe"].ToString();
                                    dt.Rows[i]["Staff_Club"] = Allo_Ded_DT.Rows[0]["Staff_Club"].ToString();
                                    dt.Rows[i]["Women_Worker_Club"] = Allo_Ded_DT.Rows[0]["Women_Worker_Club"].ToString();                                    
                                    
                                    dt.Rows[i]["Marriage_Deduction"] = Allo_Ded_DT.Rows[0]["Marriage_Deduction"].ToString();
                                    dt.Rows[i]["Fine"] = Allo_Ded_DT.Rows[0]["Fine"].ToString();
                                    dt.Rows[i]["Vechicle_Recovery"] = Allo_Ded_DT.Rows[0]["Vechicle_Recovery"].ToString();
                                    dt.Rows[i]["Transport_Advance"] = Allo_Ded_DT.Rows[0]["Transport_Advance"].ToString();
                                    dt.Rows[i]["Aadhar_Card_Photo"] = Allo_Ded_DT.Rows[0]["Aadhar_Card_Photo"].ToString();
                                    dt.Rows[i]["Health_Insurance"] = Allo_Ded_DT.Rows[0]["Health_Insurance"].ToString();
                                    dt.Rows[i]["Ayah_Deduction"] = Allo_Ded_DT.Rows[0]["Ayah_Deduction"].ToString();
                                    dt.Rows[i]["DRF"] = Allo_Ded_DT.Rows[0]["DRF"].ToString();
                                    dt.Rows[i]["Uniform"] = Allo_Ded_DT.Rows[0]["Uniform"].ToString();
                                    dt.Rows[i]["Electricity"] = Allo_Ded_DT.Rows[0]["Electricity"].ToString();
                                    dt.Rows[i]["LWF"] = Allo_Ded_DT.Rows[0]["LWF"].ToString();
                                    dt.Rows[i]["Cloth_Sales"] = Allo_Ded_DT.Rows[0]["Cloth_Sales"].ToString();


                                    dt.Rows[i]["Other_Deduction"] = Allo_Ded_DT.Rows[0]["Other_Deduction"].ToString();
                                    dt.Rows[i]["Petti_Shop_Deduction"] = Allo_Ded_DT.Rows[0]["Petti_Shop_Deduction"].ToString();
                                    dt.Rows[i]["Snacks_Deduction"] = Allo_Ded_DT.Rows[0]["Snacks_Deduction"].ToString();
                                    dt.Rows[i]["Staff_Welfare_Fund"] = Allo_Ded_DT.Rows[0]["Staff_Welfare_Fund"].ToString();
                                    dt.Rows[i]["Excess_LOP_Deduction"] = Allo_Ded_DT.Rows[0]["Excess_LOP_Deduction"].ToString();
                                    dt.Rows[i]["Notice_Pay_Recorvery"] = Allo_Ded_DT.Rows[0]["Notice_Pay_Recorvery"].ToString();
                                    dt.Rows[i]["Income_Tax"] = Allo_Ded_DT.Rows[0]["Income_Tax"].ToString();

                                    dt.Rows[i]["Arrear"] = Allo_Ded_DT.Rows[0]["Arrear"].ToString();
                                    dt.Rows[i]["Omitted_Wages"] = Allo_Ded_DT.Rows[0]["Omitted_Wages"].ToString();
                                    dt.Rows[i]["Refund"] = Allo_Ded_DT.Rows[0]["Refund"].ToString();
                                    dt.Rows[i]["Shift_Allowance"] = Allo_Ded_DT.Rows[0]["Shift_Allowance"].ToString();
                                    dt.Rows[i]["Perform_Inc"] = Allo_Ded_DT.Rows[0]["Perform_Inc"].ToString();
                                    dt.Rows[i]["OT_Wages_Manual"] = Allo_Ded_DT.Rows[0]["OT_Wages"].ToString(); 
                                }

                            }
                            string constr = ConfigurationManager.AppSettings["ConnectionString"];


                            bool sucess = false;
                            if (!ErrFlag)
                            {
                                sucess = false;
                                for (int i = 0; i < dt.Rows.Count; i++)
                                {
                                    Employee_Grade_Wages_Type_Full_Name = dt.Rows[i]["Wages"].ToString();
                                    //btnSalaryCalculate.Enabled = false;
                                    string Updateval = "1";
                                    bool PassFlag = false;
                                    bool ErrVerify = false;
                                    string EmpNo = "";
                                    string EmpType = "";
                                    string SalarythroughType = "";
                                    string Get_Wagestype = "";
                                    basic = "0.00";
                                    All1 = "0.00";
                                    All2 = "0.00";
                                    All3 = "0.00";
                                    All5 = "0.00";
                                    Al4 = "0.00";
                                    Ded1 = "0.00";
                                    ded2 = "0.00";
                                    ded3 = "0.00";
                                    ded4 = "0.00";
                                    ded5 = "0.00";
                                    Misc = "0.00";
                                    M_Ded1 = "0.00";
                                    M_Ded2 = "0.00";
                                    M_Ded3 = "0.00";

                                    //All Veriable Null Set Start
                                    Work = "0";
                                    NFh = "0";
                                    lopdays = "0";
                                    TotalEarnings = "0.0";
                                    TotalDeductions = "0.0";
                                    NetPay = "0.0";
                                    RoundOffNetPay = "0.0";
                                    Words = "";
                                    EmployeeDays = "0.0";
                                    WeekOff = "0.0";
                                    cl = "0";
                                    HalfNight_Amt = "0.0";
                                    FullNight_Amt = "0.0";
                                    ThreeSided_Amt = "0.0";
                                    SpinningAmt = "0.0";
                                    DayIncentive = "0.0";
                                    PFS = "0";
                                    ESI = "0";
                                    Advance = "0";
                                    lop = "0";
                                    OTDays = "0";
                                    lopdays = "0";

                                    //Basic Spilit Det
                                    BasicAndDA = "0.0";
                                    BasicHRA = "0.0";
                                    ConvAllow = "0.0";
                                    EduAllow = "0.0";
                                    MediAllow = "0.0";
                                    BasicRAI = "0.0";
                                    WashingAllow = "0.0";
                                    OTHoursAmtNew_Str = "0";
                                    OTHoursNew_Str = "0";
                                    Fixed_Work_Days = "0";
                                    WH_Work_Days = "0";

                                    DedOthers1 = "0.0";
                                    DedOthers2 = "0.0";

                                    //Employeer PF And ESI
                                    EmployeerPFOne = "0";
                                    EmployeerPFTwo = "0";
                                    EmployeerESI = "0";
                                    //All Veriable Null Set End
                                    Emp_PF_Goverment = "0.00";
                                    Employeer_PF1_Goverment = "0.00";
                                    Employeer_PF2_Goverment = "0.00";

                                    HRD = "0";
                                    Gas_Fire_Wood = "0";
                                    MessDeduction = "0";
                                    Guest_House = "0";
                                    
                                    CL_Food_Ded1 = "0";
                                    CL_Food_Ded_2 = "0";
                                    CL_Food_Ded_3 = "0";
                                    CL_Food_Ded_4 = "0";
                                    Tea_at_Pay_Time = "0";
                                    Agent_Advance = "0";
                                    Donation = "0";
                                    Medical_Treatment = "0";
                                    Mask = "0";
                                    Staff_Club = "0";
                                    Women_Worker_Club = "0";
                                    Marriage_Deduction = "0";
                                    Fine = "0";
                                    Vechicle_Recovery = "0";
                                    Transport_Advance = "0";
                                    AadharCard_Correction = "0";
                                    Star_health_Insurance = "0";
                                    Ayah_Deduction = "0";
                                    DRF = "0";
                                    Uniform = "0";
                                    Electricity = "0";
                                    LWF = "0";
                                    Cloth_Sales = "0";
                                    Other_Deduction = "0";
                                    Petti_Shop_Deduction = "0";
                                    Snacks_Deduction = "0";
                                    Staff_Welfare_Fund = "0";
                                    Excess_LOP_Deduction = "0";
                                    Notice_Pay_Recorvery = "0";

                                    
                                    Amenties = "0";
                                    Temple_Deduction = "0";
                                    Educational_Deduction = "0";

                                    Monthly_Advance = "0";
                                    P_Tax_Str = "0";
                                    EMP_VPF = "0";
                                    EMP_LIC_Amt = "0";

                                    Staff_OutSide_Houe_Rent_Allow = "0";
                                    Income_Tax_Ded = "0";
                                    Canteen_Deduction_Auto = "0";

                                    Arrear_Allow = dt.Rows[i]["Arrear"].ToString();
                                    Omitted_Wages_Allow = dt.Rows[i]["Omitted_Wages"].ToString();
                                    Refund_Allow = dt.Rows[i]["Refund"].ToString();
                                    Shift_Allowance_Allow = dt.Rows[i]["Shift_Allowance"].ToString();
                                    if (Employee_Grade_Wages_Type_Full_Name.ToString().ToUpper() == "Manager".ToString().ToUpper())
                                    {
                                        Performance_Incentive = dt.Rows[i]["Perform_Inc"].ToString();
                                    }
                                    else
                                    {
                                        Performance_Incentive = "0.00";
                                    }
                                    Worker_Atten_Incentive = "0";
                                    Motivational_Incentive = "0";
                                    SPG_Allowance = "0";
                                    Weaving_Allowance = "0";
                                    Maual_OT_Wages_Amt = dt.Rows[i]["OT_Wages_Manual"].ToString();


                                    SqlConnection cn = new SqlConnection(constr);
                                    cn.Open();
                                    string qry_dpt1 = "Select DeptCode from Department_Mst where DeptName = '" + dt.Rows[i][0].ToString() + "'";
                                    SqlCommand cmd_dpt1 = new SqlCommand(qry_dpt1, cn);
                                    DepartmentCode = Convert.ToString(cmd_dpt1.ExecuteScalar());

                                    string qry_emp = "Select EmpNo from [" + SessionEpay + "]..SalaryDetails where EmpNo='" + dt.Rows[i][1].ToString() + "' and " +
                                                     "Month='" + ddlMonth.SelectedItem.Text + "' and FinancialYear='" + ddlFinYear.SelectedValue + "' and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'" +
                                                     " and Process_Mode='1' and convert(datetime,FromDate,105) = convert(datetime,'" + txtFromDate.Text + "',105) and convert(datetime, ToDate, 105) = convert(datetime, '" + txtToDate.Text + "', 105)";

                                    string qry_EmpType = "select ET.EmpTypeCd from Employee_Mst EM inner join MstEmployeeType ET on EM.Wages=ET.EmpType where EM.MachineID='" + dt.Rows[i][1].ToString() + "' AND EM.CompCode='" + SessionCcode + "' and EM.LocCode = '" + SessionLcode + "'";
                                    SqlCommand cmd_EmpType = new SqlCommand(qry_EmpType, cn);
                                    EmpType = (cmd_EmpType.ExecuteScalar()).ToString();


                                    //Get Employee Wagestype and Salarythrough
                                    string wages_query = "";
                                    SqlCommand cmd_wages = new SqlCommand();
                                    //wages_query = "Select Wagestype from Officialprofile where EmpNo='" + dt.Rows[i][1].ToString() + "' and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
                                    //SqlCommand cmd_wages = new SqlCommand(wages_query, cn);
                                    //Get_Wagestype = (cmd_wages.ExecuteScalar()).ToString();

                                    if (ddlEmployeeType.SelectedItem.Text == "CIVIL")
                                    {
                                        Get_Wagestype = "1";
                                    }
                                    else
                                    {
                                        Get_Wagestype = "2";
                                    }

                                    wages_query = "Select Salary_Through from Employee_Mst where EmpNo='" + dt.Rows[i][1].ToString() + "' and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                                    SqlCommand cmd_cash_bank = new SqlCommand(wages_query, cn);
                                    SalarythroughType = (cmd_cash_bank.ExecuteScalar()).ToString();

                                    SqlCommand cmd_verify = new SqlCommand(qry_emp, cn);
                                    Name_Upload = Convert.ToString(cmd_verify.ExecuteScalar());
                                    //DateTime dfrom = Convert.ToDateTime(txtFromDate.Text);
                                    //DateTime dtto = Convert.ToDateTime(txtToDate.Text);
                                    //DateTime MyDate1 = DateTime.ParseExact(txtFromDate.Text, "dd-MM-yyyy", null);
                                    //DateTime MyDate2 = DateTime.ParseExact(txtToDate.Text, "dd-MM-yyyy", null);
                                    TempDate = Convert.ToDateTime(txtFromDate.Text).AddMonths(0).ToShortDateString();
                                    EmpNo = dt.Rows[i][1].ToString();

                                    dt.Rows[i]["All3"] = "0";//Allo_Ded_DT.Rows[0]["allowances3"].ToString();
                                    dt.Rows[i]["All4"] = "0";
                                    dt.Rows[i]["All5"] = "0";
                                    dt.Rows[i]["Ded3"] = "0";
                                    dt.Rows[i]["Ded4"] = "0"; //Allo_Ded_DT.Rows[0]["Misc2"].ToString();
                                    dt.Rows[i]["Ded5"] = "0"; //Allo_Ded_DT.Rows[0]["Canteen"].ToString();

                                    dt.Rows[i]["Misc"] = "0"; // Allo_Ded_DT.Rows[0]["Misc"].ToString();
                                    dt.Rows[i]["M_Ded1"] = "0"; // Allo_Ded_DT.Rows[0]["M_Ded1"].ToString();
                                    dt.Rows[i]["M_Ded2"] = "0"; //Allo_Ded_DT.Rows[0]["M_Ded2"].ToString();
                                    dt.Rows[i]["M_Ded3"] = "0";// Allo_Ded_DT.Rows[0]["M_Ded3"].ToString();

                                    dt.Rows[i]["DedOthers1"] = "0";//Allo_Ded_DT.Rows[0]["DedOthers1"].ToString();
                                    dt.Rows[i]["DedOthers2"] = "0"; // Allo_Ded_DT.Rows[0]["DedOthers2"].ToString();
                                    //Advance = dt.Rows[i]["Advance"].ToString();

                                    All3 = dt.Rows[i]["All3"].ToString();
                                    Al4 = dt.Rows[i]["All4"].ToString();
                                    All5 = dt.Rows[i]["All5"].ToString();
                                    ded3 = dt.Rows[i]["Ded3"].ToString();
                                    ded4 = dt.Rows[i]["Ded4"].ToString();
                                    ded5 = dt.Rows[i]["Ded3"].ToString();

                                    Misc = dt.Rows[i]["Misc"].ToString();
                                    M_Ded1 = dt.Rows[i]["M_Ded1"].ToString();
                                    M_Ded2 = dt.Rows[i]["M_Ded2"].ToString();
                                    M_Ded3 = dt.Rows[i]["M_Ded3"].ToString();
                                    
                                    
                                    
                                    ExistNo = dt.Rows[i][2].ToString();

                                    //Deduction Others
                                    DedOthers1 = dt.Rows[i]["DedOthers1"].ToString();
                                    DedOthers2 = dt.Rows[i]["DedOthers2"].ToString();

                                    Transport_Charges_Regular = "0";

                                    if (EmpNo == "7398")
                                    {
                                        string Check = "";
                                    }

                                    //Get Insurance Amt                                
                                    Insurance_Amt_Fixed = "0";

                                    //Advance Amt Check And Update Start
                                    DataTable Advance_Check_DT = new DataTable();
                                    Advance_Amt_Check = "0";
                                    if (Convert.ToDecimal(Advance.ToString()) > 0)
                                    {
                                        Advance_Amt_Check = "1";
                                    }
                                    else { Advance_Amt_Check = "0"; }

                                    string Advance_Paid_Amt = "0";
                                    string Balance_Amt = "0";
                                    string Monthly_Paid_Amt = "0";
                                    DataTable Update_Advance = new DataTable();

                                    //Check Already Paid Or Not
                                    query2 = "Select * from [" + SessionEpay + "]..Advancerepayment where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
                                    query2 = query2 + " And EmpNo='" + dt.Rows[i]["EmpNo"].ToString() + "' And TransDate=convert(datetime,'" + MyDate1 + "', 105)";
                                    Advance_Pay_DT = objdata.RptEmployeeMultipleDetails(query2);
                                    if (Advance_Pay_DT.Rows.Count != 0)
                                    {
                                        string Advance_ID_Get = "0";
                                        Advance_ID_Get = Advance_Pay_DT.Rows[0]["AdvanceId"].ToString();
                                        //Delete OLD Amount Paid...
                                        query2 = "Delete from [" + SessionEpay + "]..Advancerepayment where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
                                        query2 = query2 + " And EmpNo='" + dt.Rows[i]["EmpNo"].ToString() + "' And TransDate=convert(datetime,'" + MyDate1 + "', 105)";
                                        Update_Advance = objdata.RptEmployeeMultipleDetails(query2);
                                        //Update Advance Status
                                        query2 = "Update [" + SessionEpay + "]..AdvancePayment set Completed='N' where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
                                        query2 = query2 + " And EmpNo='" + dt.Rows[i]["EmpNo"].ToString() + "' And ID='" + Advance_ID_Get + "'";
                                        Update_Advance = objdata.RptEmployeeMultipleDetails(query2);
                                    }

                                    if (Advance_Amt_Check.ToString() == "0")
                                    {
                                        query2 = "Select * from [" + SessionEpay + "]..AdvancePayment where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
                                        query2 = query2 + " And EmpNo='" + dt.Rows[i]["EmpNo"].ToString() + "' And Completed='N' and Status='1'";
                                        Advance_Mst_DT = objdata.RptEmployeeMultipleDetails(query2);
                                        if (Advance_Mst_DT.Rows.Count != 0)
                                        {


                                            //get Balance Amt
                                            if (Advance_Amt_Check.ToString() == "0")
                                            {

                                                query2 = "Select isnull(sum(Amount),0) as Paid_Amt from [" + SessionEpay + "]..Advancerepayment where EmpNo='" + dt.Rows[i][1].ToString() + "' and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' And AdvanceId='" + Advance_Mst_DT.Rows[0]["ID"] + "'";
                                                cmd_wages = new SqlCommand(query2, cn);
                                                Advance_Paid_Amt = (cmd_wages.ExecuteScalar()).ToString();
                                                Balance_Amt = (Convert.ToDecimal(Advance_Mst_DT.Rows[0]["Amount"].ToString()) - Convert.ToDecimal(Advance_Paid_Amt)).ToString();
                                                Monthly_Paid_Amt = Advance_Mst_DT.Rows[0]["MonthlyDeduction"].ToString();
                                                if (Convert.ToDecimal(Monthly_Paid_Amt.ToString()) >= Convert.ToDecimal(Balance_Amt.ToString()))
                                                {
                                                    Advance = Balance_Amt;
                                                }
                                                else
                                                {
                                                    Advance = Monthly_Paid_Amt;
                                                }
                                            }
                                            if (Convert.ToDecimal(Advance.ToString()) > 0)
                                            {
                                                //Paid Count Get
                                                query2 = "Select isnull(count(Amount),0) as Paid_Amt from [" + SessionEpay + "]..Advancerepayment where EmpNo='" + EmpNo + "' and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' And AdvanceId='" + Advance_Mst_DT.Rows[0]["ID"] + "'";
                                                cmd_wages = new SqlCommand(query2, cn);
                                                Advance_Paid_Count = (cmd_wages.ExecuteScalar()).ToString();
                                                Advance_Paid_Count = (Convert.ToDecimal(Advance_Paid_Count.ToString()) + Convert.ToDecimal(1)).ToString();

                                                //Update Advance
                                                string Advance_Status = "N";
                                                Balance_Amt = (Convert.ToDecimal(Balance_Amt.ToString()) - Convert.ToDecimal(Advance.ToString())).ToString();
                                                Balance_Amt = (Math.Round(Convert.ToDecimal(Balance_Amt), 2, MidpointRounding.AwayFromZero)).ToString();
                                                if (Convert.ToDecimal(Balance_Amt.ToString()) <= 0)
                                                {
                                                    Advance_Status = "Y";
                                                }
                                                else { Advance_Status = "N"; }
                                                query2 = "Update [" + SessionEpay + "]..AdvancePayment set BalanceAmount='" + Balance_Amt + "',Completed='" + Advance_Status + "',IncreaseMonth='" + Advance_Paid_Count + "',ReductionMonth='0' where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
                                                query2 = query2 + " And EmpNo='" + dt.Rows[i]["EmpNo"].ToString() + "' And ID='" + Advance_Mst_DT.Rows[0]["ID"] + "'";
                                                Update_Advance = objdata.RptEmployeeMultipleDetails(query2);
                                                //Insert Paid Amount
                                                query2 = "Insert Into [" + SessionEpay + "]..Advancerepayment(EmpNo,TransDate,Months,Amount,AdvanceId,Ccode,Lcode) values ('" + dt.Rows[i]["EmpNo"].ToString() + "',";
                                                query2 = query2 + "convert(datetime, '" + MyDate1 + "', 105),'" + ddlMonth.SelectedValue + "','" + Advance + "','" + Advance_Mst_DT.Rows[0]["ID"] + "',";
                                                query2 = query2 + "'" + SessionCcode + "','" + SessionLcode + "')";
                                                Update_Advance = objdata.RptEmployeeMultipleDetails(query2);
                                            }

                                        }
                                    }

                                    //Advance Amt Check And Update End

                                    //Arrer Amount update Start
                                    //    string ssql = "";
                                    //DataTable Ar = new DataTable();
                                    //string Perday_Amt = "0";
                                    //string Wk_Amt = "0";
                                    //decimal Total_Arr = 0;

                                    //ssql = "select Arrear_Amount,Salary_Month_Date,Salary_Process_Period,Token_No from MstArrear_HR where Token_No='" + dt.Rows[i]["EmpNo"].ToString() + "' and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                                    //ssql = ssql + " and convert(Date,Salary_Month_Date,103) >= convert(Date,'" + txtFromDate.Text + "',103) and convert(Date,Salary_Month_Date,103) <= convert(Date,'" + txtToDate.Text + "',103)";
                                    //Ar = objdata.RptEmployeeMultipleDetails(ssql);
                                    //if (Ar.Rows.Count > 0)
                                    //{
                                    //    ssql = "Select FromDate,ToDate,Fixed_Work_Days,WorkedDays,* from SalaryDetails where CONVERT(Date,FromDate,103) >= CONVERT(Date,'" + dt.Rows[0]["Salary_Process_Period"] + "',103) and";
                                    //    ssql = ssql + " CONVERT(Date,ToDate,103) <= CONVERT(Date,'" + Ar.Rows[0]["Salary_Month_Date"] + "',103) and EmpNo='" + Ar.Rows[0]["Token_No"] + "' and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
                                    //    DataTable fr = objdata.RptEmployeeMultipleDetails(ssql);

                                    //    for (int j = 0; j < fr.Rows.Count; j++)
                                    //    {

                                    //        Perday_Amt = (Convert.ToDecimal(dt.Rows[0]["Arrear_Amount"]) / Convert.ToDecimal(fr.Rows[j]["Fixed_Work_Days"])).ToString();
                                    //        Perday_Amt = (Math.Round(Convert.ToDecimal(Perday_Amt), 0, MidpointRounding.AwayFromZero)).ToString();

                                    //        Wk_Amt = (Convert.ToDecimal(fr.Rows[j]["WorkedDays"]) * Convert.ToDecimal(Perday_Amt)).ToString();
                                    //        Wk_Amt = (Math.Round(Convert.ToDecimal(Wk_Amt), 0, MidpointRounding.AwayFromZero)).ToString();

                                    //        Total_Arr = Total_Arr + Convert.ToDecimal(Wk_Amt);
                                    //    }
                                    //}


                                    //Get Basic Incentive Text Display Payslip Start                                
                                    Basic_Incentive_Text = "Incentive";
                                    //Get Basic Incentive Text Display Payslip End

                                    string Month = TempDate;
                                    DateTime m;
                                    m = Convert.ToDateTime(TempDate);
                                    d = m.Month;
                                    int mon = m.Month;
                                    int yr = m.Year;
                                    #region Month
                                    string Mont = "";
                                    switch (d)
                                    {
                                        case 1:
                                            Mont = "January";
                                            break;

                                        case 2:
                                            Mont = "February";
                                            break;
                                        case 3:
                                            Mont = "March";
                                            break;
                                        case 4:
                                            Mont = "April";
                                            break;
                                        case 5:
                                            Mont = "May";
                                            break;
                                        case 6:
                                            Mont = "June";
                                            break;
                                        case 7:
                                            Mont = "July";
                                            break;
                                        case 8:
                                            Mont = "August";
                                            break;
                                        case 9:
                                            Mont = "September";
                                            break;
                                        case 10:
                                            Mont = "October";
                                            break;
                                        case 11:
                                            Mont = "November";
                                            break;
                                        case 12:
                                            Mont = "December";
                                            break;
                                        default:
                                            break;
                                    }
                                    #endregion

                                    SMonth = Convert.ToString(mon);
                                    Year = Convert.ToString(yr);
                                    dd = DateTime.DaysInMonth(yr, mon);
                                    MyMonth = Mont;
                                    DataTable dtAttenance = new DataTable();

                                    OTHoursNew_Str = "0";
                                    OTHoursAmtNew_Str = "0";
                                    lop = "0.00";
                                    Query = "";
                                    Query = Query + "Select DeptName,EmpNo,Days,Months,FinancialYear,TotalDays,NFh,CL,AbsentDays,weekoff,home,halfNight,";
                                    Query = Query + "FullNight,ThreeSided,OTHoursNew,Fixed_Work_Days,WH_Work_Days,NFH_Work_Days,Permission_Hrs,LWW_Days from [" + SessionEpay + "]..AttenanceDetails where EmpNo='" + EmpNo + "' and ";
                                    Query = Query + "FinancialYear='" + ddlFinYear.SelectedValue + "' and Months='" + Mont + "' and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and convert(datetime, FromDate, 105 ) = Convert(datetime, '" + MyDate1 + "',105) ";
                                    Query = Query + "and convert(datetime, ToDate, 105) = convert(Datetime, '" + MyDate2 + "', 105) ";
                                    dtAttenance = objdata.RptEmployeeMultipleDetails(Query);
                                    //dtAttenance = objdata.Salary_attenanceDetails(EmpNo, Mont, ddlFinYear.SelectedValue, DepartmentCode, SessionCcode, SessionLcode, MyDate1, MyDate2);
                                    if (dtAttenance.Rows.Count <= 0)
                                    {
                                        //i = i + 2;
                                        //ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('No Data Found " + i + "');", true);
                                        //ErrVerify = true;
                                        EmployeeDays = "0";
                                        Work = "0";
                                        NFh = "0";
                                        cl = "0";
                                        lopdays = "0";
                                        WeekOff = "0";
                                        Home = "0";
                                        halfNight = "0";
                                        FullNight = "0";
                                        ThreeSided = "0";
                                        OTHoursNew_Str = "0";
                                        OTHoursAmtNew_Str = "0";
                                        Fixed_Work_Days = "0";
                                        WH_Work_Days = "0";
                                        NFH_Work_Days_Allow_Days = "0";
                                        Permission_Hrs = "0";
                                        LWW_Days = "0";
                                    }
                                    else
                                    {
                                        if (dtAttenance.Rows.Count > 0)
                                        {

                                            EmployeeDays = dtAttenance.Rows[0]["Days"].ToString();
                                            Work = dtAttenance.Rows[0]["TotalDays"].ToString();
                                            NFh = dtAttenance.Rows[0]["NFh"].ToString();
                                            cl = dtAttenance.Rows[0]["CL"].ToString();
                                            lopdays = dtAttenance.Rows[0]["AbsentDays"].ToString();
                                            WeekOff = dtAttenance.Rows[0]["weekoff"].ToString();
                                            Home = dtAttenance.Rows[0]["home"].ToString();
                                            halfNight = dtAttenance.Rows[0]["halfNight"].ToString();
                                            FullNight = dtAttenance.Rows[0]["FullNight"].ToString();
                                            ThreeSided = dtAttenance.Rows[0]["ThreeSided"].ToString();
                                            OTHoursNew_Str = dtAttenance.Rows[0]["OTHoursNew"].ToString();
                                            Fixed_Work_Days = dtAttenance.Rows[0]["Fixed_Work_Days"].ToString();
                                            WH_Work_Days = dtAttenance.Rows[0]["WH_Work_Days"].ToString();
                                            NFH_Work_Days_Allow_Days = dtAttenance.Rows[0]["NFH_Work_Days"].ToString();
                                            Permission_Hrs = dtAttenance.Rows[0]["Permission_Hrs"].ToString();
                                            LWW_Days = dtAttenance.Rows[0]["LWW_Days"].ToString();
                                            //txtlossofpay.Text = (Convert.ToDecimal(txtwork.Text) - (Convert.ToDecimal(txtempdays.Text) + (Convert.ToDecimal(txtNFh.Text) + (Convert.ToDecimal(txtcl.Text))))).ToString();
                                            DataTable dt_ot = new DataTable();
                                            OTDays = "0";
                                        }
                                    }
                                    string Salarymonth = "";
                                    Query = "";
                                    Query = Query + "Select Month from [" + SessionEpay + "]..SalaryDetails where EmpNo='" + EmpNo + "' and FinancialYear='" + ddlFinYear.SelectedValue + "' and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
                                    Query = Query + "and Month='" + ddlMonth.Text + "' and convert(datetime,FromDate,105) = convert(datetime,'" + MyDate1 + "',105) and convert(datetime, ToDate, 105) = convert(datetime, '" + MyDate2 + "', 105) ";
                                    dt_Others = objdata.RptEmployeeMultipleDetails(Query);
                                    if (dt_Others.Rows.Count > 0) { Salarymonth = dt_Others.Rows[0]["Month"].ToString(); } else { Salarymonth = "0"; }

                                    //Salarymonth = objdata.SalaryMonthFromLeave(EmpNo, ddlFinYear.SelectedValue, SessionCcode, SessionLcode, Mont, MyDate1, MyDate2);

                                    string MonthEEE = Salarymonth.Replace(" ", "");

                                    int result = string.Compare(Salarymonth, Mont, true);
                                    //int i = DateTime.ParseExact(Salarymonth, "MMMM", CultureInfo.CurrentCulture).Month;
                                    string PayDay = "";
                                    PayDay = "0";

                                    if (Name_Upload == "")
                                    {
                                        if (Mont == MonthEEE)
                                        {
                                            Updateval = "1";
                                            //ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('This " + Mont + " Month Salary All Ready Processed...!');", true);
                                            //ErrVerify = true;
                                        }
                                        else
                                        {
                                            Updateval = "1";
                                        }

                                    }
                                    else
                                    {
                                        //Updateval = "0"; 
                                    }
                                    //if (Mont == MonthEEE)
                                    //{
                                    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('This " + Mont + " Month Salary All Ready Processed...!');", true);
                                    //    ErrVerify = true;
                                    //}
                                    //else
                                    {
                                        if (EmpNo == "9602")
                                        {
                                            string asdasda = "";
                                        }
                                        Leaver_Credit_Status = "0";
                                        if (ddlCategory.SelectedValue.ToString().ToUpper() == "Staff".ToString().ToUpper()) //Staff Salary Calculation
                                        {
                                            AdvAmt = 0;
                                            ID = "";
                                            basicsalary = 0;
                                            Basic_For_SM = "0";
                                            DataTable dt1 = new DataTable();
                                            Query = "select EmpNo,BaseSalary,FDA,VDA,HRA,Total,Unioncharges,Alllowance1,Alllowance2,Deduction1,Deduction2,";
                                            Query = Query + " PFS,Basic_Sal_Part,DA_Sal_Part,HRA_Sal_Part,WA_Sal_Part,SPL_Allow_Part,Other_Allow_Part";
                                            Query = Query + " from Employee_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                                            Query = Query + " and EmpNo='" + EmpNo + "'";
                                            dt1 = objdata.RptEmployeeMultipleDetails(Query);
                                            if (dt1.Rows.Count != 0)
                                            {
                                                if (dt1.Rows[0]["Alllowance1"].ToString() == "") { dt1.Rows[0]["Alllowance1"] = "0"; }
                                                if (dt1.Rows[0]["Alllowance2"].ToString() == "") { dt1.Rows[0]["Alllowance2"] = "0"; }
                                                if (dt1.Rows[0]["Deduction1"].ToString() == "") { dt1.Rows[0]["Deduction1"] = "0"; }
                                                if (dt1.Rows[0]["Deduction2"].ToString() == "") { dt1.Rows[0]["Deduction2"] = "0"; }
                                                if (dt1.Rows[0]["PFS"].ToString() == "") { dt1.Rows[0]["PFS"] = "0"; }

                                                if (dt1.Rows[0]["Basic_Sal_Part"].ToString() == "") { dt1.Rows[0]["Basic_Sal_Part"] = "0"; }
                                                if (dt1.Rows[0]["DA_Sal_Part"].ToString() == "") { dt1.Rows[0]["DA_Sal_Part"] = "0"; }
                                                if (dt1.Rows[0]["HRA_Sal_Part"].ToString() == "") { dt1.Rows[0]["HRA_Sal_Part"] = "0"; }
                                                if (dt1.Rows[0]["WA_Sal_Part"].ToString() == "") { dt1.Rows[0]["WA_Sal_Part"] = "0"; }
                                                if (dt1.Rows[0]["SPL_Allow_Part"].ToString() == "") { dt1.Rows[0]["SPL_Allow_Part"] = "0"; }
                                                if (dt1.Rows[0]["Other_Allow_Part"].ToString() == "") { dt1.Rows[0]["Other_Allow_Part"] = "0"; }
                                                //if (dt1.Rows[0]["BaseSalary"].ToString() != "") 
                                                //{
                                                //    dt1.Rows[0]["BaseSalary"] = (Convert.ToDecimal(123) + Convert.ToDecimal(dt1.Rows[0]["BaseSalary"])).ToString();
                                                //}
                                            }

                                            DataTable dteligible = new DataTable();
                                            DataTable dtpf = new DataTable();
                                            Query = "";
                                            Query = Query + "Select PF_per,ESI_per,StaffSalary,StampCg,VDA1,VDA2,Union_val,Spinning,DayIncentive,";
                                            Query = Query + "halfNight,FullNight,ThreeSideAmt,EmployeerPFone,EmployeerPFTwo,EmployeerESI from MstESIPF where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
                                            dtpf = objdata.RptEmployeeMultipleDetails(Query);


                                            Query = "";
                                            Query = Query + "Select (Eligible_ESI)as ElgibleESI,(Eligible_PF) as EligiblePF,'0' as PF_Type,PF_Goverment_Check from Employee_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and EmpNo='" + EmpNo + "'";
                                            dteligible = objdata.RptEmployeeMultipleDetails(Query);

                                            DataTable dtBasicPercent = new DataTable();
                                            Query = "";
                                            Query = Query + " Select * from MstBasicDet where Ccode='" + SessionCcode + "' and ";
                                            Query = Query + " Lcode ='" + SessionLcode + "' And Category='" + ddlCategory.SelectedValue + "' ";
                                            Query = Query + " and EmployeeType_Value='" + Employee_Grade_Wages_Type_Full_Name.ToString() + "'";
                                            dtBasicPercent = objdata.RptEmployeeMultipleDetails(Query);

                                            if (dt1.Rows.Count > 0)
                                            {
                                                string basic1 = "0.00";

                                                DataTable Get_Leave_Credit = new DataTable();
                                                DataTable Get_Leave_EmpDet = new DataTable();
                                                DataTable Update_Leave = new DataTable();
                                                string query = "";
                                                string OLD_Leave_Credit = "0";
                                                string EmployeeDays_Sal_Cal = "0";
                                                string Staff_Work_Days = "0";
                                                Staff_Work_Days = (Convert.ToDecimal(EmployeeDays) + Convert.ToDecimal(NFh) + Convert.ToDecimal(WH_Work_Days) + Convert.ToDecimal(LWW_Days)).ToString();

                                                Basic_For_SM = "0";
                                                Basic_For_SM = dt1.Rows[0]["BaseSalary"].ToString();
                                                Emp_Basic = dt1.Rows[0]["Basic_Sal_Part"].ToString();
                                                Emp_DA = dt1.Rows[0]["DA_Sal_Part"].ToString();
                                                Emp_HRA = dt1.Rows[0]["HRA_Sal_Part"].ToString();
                                                Emp_Conv = dt1.Rows[0]["SPL_Allow_Part"].ToString();
                                                Emp_Other = dt1.Rows[0]["Other_Allow_Part"].ToString();
                                                Emp_WA = dt1.Rows[0]["WA_Sal_Part"].ToString();

                                                basic = dt1.Rows[0]["BaseSalary"].ToString();
                                                basic1 = (Convert.ToDecimal(dt1.Rows[0]["BaseSalary"].ToString()) / Convert.ToDecimal(26)).ToString();
                                                if (Convert.ToDecimal(Staff_Work_Days) > 26)
                                                {
                                                    basic = (Convert.ToDecimal(basic1) * (Convert.ToDecimal(26))).ToString();
                                                }
                                                else
                                                {
                                                    basic = (Convert.ToDecimal(basic1) * (Convert.ToDecimal(Staff_Work_Days))).ToString();
                                                }
                                                lop = "0.00";
                                                lopdays = "0";
                                                lop = "0";
                                                //Loss Of Pay Days And Amt Add
                                                //lop = "0.00";
                                                //lopdays = (Convert.ToDecimal(Fixed_Work_Days) - Convert.ToDecimal(Staff_Work_Days)).ToString();
                                                //lop = (Convert.ToDecimal(Basic_For_SM) - Convert.ToDecimal(basic)).ToString();
                                                //lop = (Math.Round(Convert.ToDecimal(lop), 2, MidpointRounding.AwayFromZero)).ToString();

                                                //Basic Spilit
                                                string PF_ESI_Salary_get = "0";
                                                string Staff_Calculate_Working_Days = "0";
                                                if (Convert.ToDecimal(Staff_Work_Days) > 26)
                                                {
                                                    Staff_Calculate_Working_Days = "26";
                                                }
                                                else
                                                {
                                                    Staff_Calculate_Working_Days = Staff_Work_Days;
                                                }
                                                if (Convert.ToDecimal(basic) != 0)
                                                {
                                                    if (Employee_Grade_Wages_Type_Full_Name.ToString().ToUpper() == "Graduate Assistant".ToString().ToUpper())
                                                    {
                                                        //Basic And DA
                                                        BasicAndDA = ((Convert.ToDecimal(basic.ToString()) * Convert.ToDecimal(dtBasicPercent.Rows[0]["BasicDA"].ToString())) / 100).ToString();
                                                        BasicAndDA = (Math.Round(Convert.ToDecimal(BasicAndDA), 2, MidpointRounding.AwayFromZero)).ToString();
                                                        //BasicAndDA = (Math.Round(Convert.ToDecimal(BasicAndDA), 0, MidpointRounding.AwayFromZero)).ToString();

                                                        //Spl_Allowance
                                                        Basic_Spl_Allowance = ((Convert.ToDecimal(basic.ToString()) * Convert.ToDecimal(dtBasicPercent.Rows[0]["Spl_Allowance"].ToString())) / 100).ToString();
                                                        Basic_Spl_Allowance = (Math.Round(Convert.ToDecimal(Basic_Spl_Allowance), 2, MidpointRounding.AwayFromZero)).ToString();
                                                        //Basic_Spl_Allowance = (Math.Round(Convert.ToDecimal(Basic_Spl_Allowance), 0, MidpointRounding.AwayFromZero)).ToString();

                                                        //Basic HRA
                                                        BasicHRA = ((Convert.ToDecimal(basic.ToString()) * Convert.ToDecimal(dtBasicPercent.Rows[0]["HRA"].ToString())) / 100).ToString();
                                                        BasicHRA = (Math.Round(Convert.ToDecimal(BasicHRA), 2, MidpointRounding.AwayFromZero)).ToString();
                                                        //BasicHRA = (Math.Round(Convert.ToDecimal(BasicHRA), 0, MidpointRounding.AwayFromZero)).ToString();

                                                        //ConvAllow
                                                        ConvAllow = ((Convert.ToDecimal(basic.ToString()) * Convert.ToDecimal(dtBasicPercent.Rows[0]["ConvAllow"].ToString())) / 100).ToString();
                                                        ConvAllow = (Math.Round(Convert.ToDecimal(ConvAllow), 2, MidpointRounding.AwayFromZero)).ToString();

                                                        //PF Fixed Salay Get
                                                        //dtpf.Rows[0]["StaffSalary"] = dtBasicPercent.Rows[0]["Uniform"];

                                                        //Uniform
                                                        Basic_Uniform = "0";
                                                        Basic_Vehicle_Maintenance = "0";
                                                        Basic_Communication = "0";
                                                        Basic_Journ_Perid_Paper = "0";
                                                        //ConvAllow = "0";
                                                        EduAllow = "0";
                                                        MediAllow = "0";
                                                        BasicRAI = "0";
                                                        WashingAllow = "0";
                                                        Basic_Incentives = "0";
                                                    }
                                                    else
                                                    {
                                                        //Basic
                                                        BasicAndDA = (Convert.ToDecimal(dt1.Rows[0]["Basic_Sal_Part"].ToString()) / Convert.ToDecimal(26)).ToString();
                                                        BasicAndDA = (Convert.ToDecimal(BasicAndDA) * Convert.ToDecimal(Staff_Calculate_Working_Days)).ToString();
                                                        //BasicAndDA = (Math.Round(Convert.ToDecimal(BasicAndDA), 2, MidpointRounding.AwayFromZero)).ToString();
                                                        BasicAndDA = (Math.Round(Convert.ToDecimal(BasicAndDA), 0, MidpointRounding.AwayFromZero)).ToString();

                                                        //DA = "0";
                                                        ConvAllow = (Convert.ToDecimal(dt1.Rows[0]["DA_Sal_Part"].ToString()) / Convert.ToDecimal(26)).ToString();
                                                        ConvAllow = (Convert.ToDecimal(ConvAllow) * Convert.ToDecimal(Staff_Calculate_Working_Days)).ToString();
                                                        //ConvAllow = (Math.Round(Convert.ToDecimal(ConvAllow), 2, MidpointRounding.AwayFromZero)).ToString();
                                                        ConvAllow = (Math.Round(Convert.ToDecimal(ConvAllow), 0, MidpointRounding.AwayFromZero)).ToString();

                                                        //HRA
                                                        BasicHRA = (Convert.ToDecimal(dt1.Rows[0]["HRA_Sal_Part"].ToString()) / Convert.ToDecimal(26)).ToString();
                                                        BasicHRA = (Convert.ToDecimal(BasicHRA) * Convert.ToDecimal(Staff_Calculate_Working_Days)).ToString();
                                                        //BasicHRA = (Math.Round(Convert.ToDecimal(BasicHRA), 2, MidpointRounding.AwayFromZero)).ToString();
                                                        BasicHRA = (Math.Round(Convert.ToDecimal(BasicHRA), 0, MidpointRounding.AwayFromZero)).ToString();

                                                        //WashingAllow = "0";
                                                        WashingAllow = (Convert.ToDecimal(dt1.Rows[0]["WA_Sal_Part"].ToString()) / Convert.ToDecimal(26)).ToString();
                                                        WashingAllow = (Convert.ToDecimal(WashingAllow) * Convert.ToDecimal(Staff_Calculate_Working_Days)).ToString();
                                                        //WashingAllow = (Math.Round(Convert.ToDecimal(WashingAllow), 2, MidpointRounding.AwayFromZero)).ToString();
                                                        WashingAllow = (Math.Round(Convert.ToDecimal(WashingAllow), 0, MidpointRounding.AwayFromZero)).ToString();

                                                        //Spl_Allowance
                                                        Basic_Spl_Allowance = (Convert.ToDecimal(dt1.Rows[0]["SPL_Allow_Part"].ToString()) / Convert.ToDecimal(26)).ToString();
                                                        Basic_Spl_Allowance = (Convert.ToDecimal(Basic_Spl_Allowance) * Convert.ToDecimal(Staff_Calculate_Working_Days)).ToString();
                                                        //Basic_Spl_Allowance = (Math.Round(Convert.ToDecimal(Basic_Spl_Allowance), 2, MidpointRounding.AwayFromZero)).ToString();
                                                        Basic_Spl_Allowance = (Math.Round(Convert.ToDecimal(Basic_Spl_Allowance), 0, MidpointRounding.AwayFromZero)).ToString();

                                                        //BasicRAI = "0";
                                                        BasicRAI = (Convert.ToDecimal(dt1.Rows[0]["Other_Allow_Part"].ToString()) / Convert.ToDecimal(26)).ToString();
                                                        BasicRAI = (Convert.ToDecimal(BasicRAI) * Convert.ToDecimal(Staff_Calculate_Working_Days)).ToString();
                                                        //BasicRAI = (Math.Round(Convert.ToDecimal(BasicRAI), 2, MidpointRounding.AwayFromZero)).ToString();
                                                        BasicRAI = (Math.Round(Convert.ToDecimal(BasicRAI), 0, MidpointRounding.AwayFromZero)).ToString();

                                                        Basic_Uniform = "0";
                                                        Basic_Vehicle_Maintenance = "0";
                                                        Basic_Communication = "0";
                                                        Basic_Journ_Perid_Paper = "0";
                                                        EduAllow = "0";
                                                        MediAllow = "0";
                                                        Basic_Incentives = "0";
                                                    }
                                                }
                                                else
                                                {
                                                    BasicAndDA = "0.00";
                                                    BasicHRA = "0.00";
                                                    ConvAllow = "0.00";
                                                    EduAllow = "0.00";
                                                    MediAllow = "0.00";
                                                    BasicRAI = "0.00";
                                                    WashingAllow = "0.00";

                                                    Basic_Spl_Allowance = "0.00";
                                                    Basic_Uniform = "0.00";
                                                    Basic_Vehicle_Maintenance = "0.00";
                                                    Basic_Communication = "0.00";
                                                    Basic_Journ_Perid_Paper = "0.00";
                                                    Basic_Incentives = "0.00";
                                                    //Basic_Incentive_Text = "";
                                                }

                                                //Sub Staff Full Night Shift Incentive
                                                All1 = "0";
                                                //All1 = (Math.Round(Convert.ToDecimal(All1), 2, MidpointRounding.AwayFromZero)).ToString();
                                                All1 = (Math.Round(Convert.ToDecimal(All1), 0, MidpointRounding.AwayFromZero)).ToString();

                                                //basic = (Math.Round(Convert.ToDecimal(basic), 2, MidpointRounding.AwayFromZero)).ToString();
                                                basic = (Math.Round(Convert.ToDecimal(basic), 0, MidpointRounding.AwayFromZero)).ToString();

                                                All2 = "0";
                                                //All2 = (Math.Round(Convert.ToDecimal(All2), 2, MidpointRounding.AwayFromZero)).ToString();
                                                All2 = (Math.Round(Convert.ToDecimal(All2), 0, MidpointRounding.AwayFromZero)).ToString();

                                                Ded1 = "0";
                                                //Ded1 = (Math.Round(Convert.ToDecimal(All2), 2, MidpointRounding.AwayFromZero)).ToString();
                                                Ded1 = (Math.Round(Convert.ToDecimal(Ded1), 0, MidpointRounding.AwayFromZero)).ToString();

                                                ded2 = "0";//(Convert.ToDecimal(dt1.Rows[0]["Deduction2"].ToString())).ToString();
                                                //ded2 = (Math.Round(Convert.ToDecimal(ded2), 2, MidpointRounding.AwayFromZero)).ToString();
                                                ded2 = (Math.Round(Convert.ToDecimal(ded2), 0, MidpointRounding.AwayFromZero)).ToString();


                                                stamp = "0";
                                                HalfNight_Amt = "0.00";
                                                FullNight_Amt = "0.00";
                                                DayIncentive = "0.00";
                                                SpinningAmt = "0.00";
                                                ThreeSided_Amt = "0.00";


                                                Basic_For_SM = "0";
                                                Basic_For_SM = dt1.Rows[0]["BaseSalary"].ToString();
                                                string PF_ESI_Emp_Work_Salary = "0";
                                                //basicsalary = (Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString()) / Convert.ToDecimal(Fixed_Work_Days));
                                                //basicsalary = (Convert.ToDecimal(basicsalary) * Convert.ToDecimal(EmployeeDays));
                                                if (Employee_Grade_Wages_Type_Full_Name.ToString().ToUpper() == "Graduate Assistant".ToString().ToUpper())
                                                {
                                                    string Base_50_Per_Check = (Convert.ToDecimal(dt1.Rows[0]["BaseSalary"].ToString()) * Convert.ToDecimal(50)).ToString();
                                                    Base_50_Per_Check = (Convert.ToDecimal(Base_50_Per_Check) / Convert.ToDecimal(100)).ToString();
                                                    Base_50_Per_Check = (Math.Round(Convert.ToDecimal(Base_50_Per_Check), 0, MidpointRounding.AwayFromZero)).ToString();
                                                    if (Convert.ToDecimal(Base_50_Per_Check) >= Convert.ToDecimal("25000".ToString()))
                                                    {
                                                        string Perday_PF_Salary = (Convert.ToDecimal("25000") / Convert.ToDecimal(26)).ToString();
                                                        basicsalary = (Convert.ToDecimal(Perday_PF_Salary) * Convert.ToDecimal(Staff_Calculate_Working_Days));
                                                        basicsalary = (Math.Round(Convert.ToDecimal(basicsalary), 0, MidpointRounding.AwayFromZero));
                                                        //basicsalary = (Convert.ToDecimal(BasicAndDA));
                                                    }
                                                    else
                                                    {
                                                        basicsalary = (Convert.ToDecimal(BasicAndDA));
                                                    }
                                                }
                                                else
                                                {
                                                    if (Convert.ToDecimal(dt1.Rows[0]["Basic_Sal_Part"].ToString()) >= Convert.ToDecimal("25000".ToString()))
                                                    {
                                                        string Perday_PF_Salary = (Convert.ToDecimal("25000") / Convert.ToDecimal(26)).ToString();
                                                        basicsalary = (Convert.ToDecimal(Perday_PF_Salary) * Convert.ToDecimal(Staff_Calculate_Working_Days));
                                                        basicsalary = (Math.Round(Convert.ToDecimal(basicsalary), 0, MidpointRounding.AwayFromZero));
                                                        //basicsalary = (Convert.ToDecimal(BasicAndDA));
                                                    }
                                                    else
                                                    {
                                                        basicsalary = (Convert.ToDecimal(BasicAndDA));
                                                    }
                                                }

                                                
                                                PF_ESI_Emp_Work_Salary = (Convert.ToDecimal(BasicAndDA)).ToString();

                                                Emp_PF_Goverment = "0.00";
                                                Employeer_PF1_Goverment = "0.00";
                                                Employeer_PF2_Goverment = "0.00";

                                                if (dteligible.Rows[0]["EligiblePF"].ToString() == "1")
                                                {
                                                    if (dteligible.Rows[0]["PF_Goverment_Check"].ToString() == "1")
                                                    {
                                                        PF_salary = "0";
                                                        PFS = "0";
                                                        EmployeerPFOne = "0";
                                                        EmployeerPFTwo = "0";
                                                        if (Convert.ToDecimal(basicsalary) >= Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString()))
                                                        {
                                                            Emp_PF_Goverment = ((Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString()) * Convert.ToDecimal(dtpf.Rows[0]["PF_per"].ToString())) / 100).ToString();
                                                            Emp_PF_Goverment = (Math.Round(Convert.ToDecimal(Emp_PF_Goverment), 0, MidpointRounding.AwayFromZero)).ToString();

                                                            //Employeer PF
                                                            Employeer_PF2_Goverment = ((Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString()) * Convert.ToDecimal(dtpf.Rows[0]["EmployeerPFTwo"].ToString())) / 100).ToString();
                                                            Employeer_PF2_Goverment = (Math.Round(Convert.ToDecimal(Employeer_PF2_Goverment), 0, MidpointRounding.AwayFromZero)).ToString();

                                                            Employeer_PF1_Goverment = (Convert.ToDecimal(Emp_PF_Goverment) - Convert.ToDecimal(Employeer_PF2_Goverment)).ToString();
                                                            Employeer_PF1_Goverment = (Math.Round(Convert.ToDecimal(Employeer_PF1_Goverment), 0, MidpointRounding.AwayFromZero)).ToString();

                                                            Emp_PF_Goverment = (Convert.ToDecimal(dt1.Rows[0]["PFS"].ToString()) + Convert.ToDecimal(Emp_PF_Goverment.ToString())).ToString();
                                                        }
                                                        else
                                                        {
                                                            decimal PF_val1 = (Convert.ToDecimal(basicsalary));
                                                            Emp_PF_Goverment = ((PF_val1 * Convert.ToDecimal(dtpf.Rows[0]["PF_per"].ToString())) / 100).ToString();
                                                            Emp_PF_Goverment = (Math.Round(Convert.ToDecimal(Emp_PF_Goverment), 0, MidpointRounding.AwayFromZero)).ToString();

                                                            //Employeer PF
                                                            Employeer_PF2_Goverment = ((PF_val1 * Convert.ToDecimal(dtpf.Rows[0]["EmployeerPFTwo"].ToString())) / 100).ToString();
                                                            Employeer_PF2_Goverment = (Math.Round(Convert.ToDecimal(Employeer_PF2_Goverment), 0, MidpointRounding.AwayFromZero)).ToString();

                                                            Employeer_PF1_Goverment = (Convert.ToDecimal(Emp_PF_Goverment) - Convert.ToDecimal(Employeer_PF2_Goverment)).ToString();
                                                            Employeer_PF1_Goverment = (Math.Round(Convert.ToDecimal(Employeer_PF1_Goverment), 0, MidpointRounding.AwayFromZero)).ToString();

                                                            Emp_PF_Goverment = (Convert.ToDecimal(dt1.Rows[0]["PFS"].ToString()) + Convert.ToDecimal(Emp_PF_Goverment.ToString())).ToString();
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (dteligible.Rows[0]["PF_Type"].ToString() == "1")
                                                        {
                                                            PF_salary = "1";
                                                            if (Convert.ToDecimal(basicsalary) >= Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString()))
                                                            {
                                                                PFS = ((Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString()) * Convert.ToDecimal(dtpf.Rows[0]["PF_per"].ToString())) / 100).ToString();
                                                                PFS = (Math.Round(Convert.ToDecimal(PFS), 0, MidpointRounding.AwayFromZero)).ToString();

                                                                //Employeer PF

                                                                EmployeerPFTwo = ((Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString()) * Convert.ToDecimal(dtpf.Rows[0]["EmployeerPFTwo"].ToString())) / 100).ToString();
                                                                //EmployeerPFTwo = (Convert.ToDecimal(dt1.Rows[0]["PFS"].ToString()) + Convert.ToDecimal(PFS.ToString())).ToString();
                                                                EmployeerPFTwo = (Math.Round(Convert.ToDecimal(EmployeerPFTwo), 0, MidpointRounding.AwayFromZero)).ToString();

                                                                //EmployeerPFOne = ((Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString()) * Convert.ToDecimal(dtpf.Rows[0]["EmployeerPFone"].ToString())) / 100).ToString();
                                                                EmployeerPFOne = (Convert.ToDecimal(PFS) - Convert.ToDecimal(EmployeerPFTwo)).ToString();
                                                                EmployeerPFOne = (Math.Round(Convert.ToDecimal(EmployeerPFOne), 0, MidpointRounding.AwayFromZero)).ToString();

                                                                PFS = (Convert.ToDecimal(dt1.Rows[0]["PFS"].ToString()) + Convert.ToDecimal(PFS.ToString())).ToString();
                                                                Emp_PF_Goverment = PFS;
                                                                Employeer_PF1_Goverment = EmployeerPFOne;
                                                                Employeer_PF2_Goverment = EmployeerPFTwo;
                                                            }
                                                            else
                                                            {
                                                                decimal PF_val = (Convert.ToDecimal(basicsalary));
                                                                PFS = ((PF_val * Convert.ToDecimal(dtpf.Rows[0]["PF_per"].ToString())) / 100).ToString();
                                                                PFS = (Math.Round(Convert.ToDecimal(PFS), 0, MidpointRounding.AwayFromZero)).ToString();

                                                                //Employeer PF
                                                                EmployeerPFTwo = ((PF_val * Convert.ToDecimal(dtpf.Rows[0]["EmployeerPFTwo"].ToString())) / 100).ToString();
                                                                //EmployeerPFOne = (Convert.ToDecimal(dt1.Rows[0]["PFS"].ToString()) + Convert.ToDecimal(PFS.ToString())).ToString();
                                                                EmployeerPFTwo = (Math.Round(Convert.ToDecimal(EmployeerPFTwo), 0, MidpointRounding.AwayFromZero)).ToString();

                                                                //EmployeerPFOne = ((PF_val * Convert.ToDecimal(dtpf.Rows[0]["EmployeerPFone"].ToString())) / 100).ToString();
                                                                EmployeerPFOne = (Convert.ToDecimal(PFS) - Convert.ToDecimal(EmployeerPFTwo)).ToString();
                                                                EmployeerPFOne = (Math.Round(Convert.ToDecimal(EmployeerPFOne), 0, MidpointRounding.AwayFromZero)).ToString();

                                                                PFS = (Convert.ToDecimal(dt1.Rows[0]["PFS"].ToString()) + Convert.ToDecimal(PFS.ToString())).ToString();
                                                                Emp_PF_Goverment = PFS;
                                                                Employeer_PF1_Goverment = EmployeerPFOne;
                                                                Employeer_PF2_Goverment = EmployeerPFTwo;
                                                            }
                                                        }
                                                        else
                                                        {
                                                            PF_salary = "0";
                                                            //decimal PF_val = (Convert.ToDecimal(basicsalary));
                                                            //PFS = ((PF_val * Convert.ToDecimal(dtpf.Rows[0]["PF_per"].ToString())) / 100).ToString();
                                                            //PFS = (Math.Round(Convert.ToDecimal(PFS), 0, MidpointRounding.AwayFromZero)).ToString();

                                                            if (Convert.ToDecimal(basicsalary) >= Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString()))
                                                            {
                                                                PFS = ((Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString()) * Convert.ToDecimal(dtpf.Rows[0]["PF_per"].ToString())) / 100).ToString();

                                                                PFS = (Math.Round(Convert.ToDecimal(PFS), 0, MidpointRounding.AwayFromZero)).ToString();

                                                                //Employeer PF

                                                                EmployeerPFTwo = ((Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString()) * Convert.ToDecimal(dtpf.Rows[0]["EmployeerPFTwo"].ToString())) / 100).ToString();
                                                                //EmployeerPFTwo = (Convert.ToDecimal(dt1.Rows[0]["PFS"].ToString()) + Convert.ToDecimal(PFS.ToString())).ToString();
                                                                EmployeerPFTwo = (Math.Round(Convert.ToDecimal(EmployeerPFTwo), 0, MidpointRounding.AwayFromZero)).ToString();

                                                                //EmployeerPFOne = ((Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString()) * Convert.ToDecimal(dtpf.Rows[0]["EmployeerPFone"].ToString())) / 100).ToString();
                                                                EmployeerPFOne = (Convert.ToDecimal(PFS) - Convert.ToDecimal(EmployeerPFTwo)).ToString();
                                                                EmployeerPFOne = (Math.Round(Convert.ToDecimal(EmployeerPFOne), 0, MidpointRounding.AwayFromZero)).ToString();

                                                                PFS = (Convert.ToDecimal(dt1.Rows[0]["PFS"].ToString()) + Convert.ToDecimal(PFS.ToString())).ToString();
                                                                Emp_PF_Goverment = PFS;
                                                                Employeer_PF1_Goverment = EmployeerPFOne;
                                                                Employeer_PF2_Goverment = EmployeerPFTwo;
                                                            }
                                                            else
                                                            {
                                                                decimal PF_val = (Convert.ToDecimal(basicsalary));
                                                                PFS = ((PF_val * Convert.ToDecimal(dtpf.Rows[0]["PF_per"].ToString())) / 100).ToString();

                                                                PFS = (Math.Round(Convert.ToDecimal(PFS), 0, MidpointRounding.AwayFromZero)).ToString();

                                                                //Employeer PF
                                                                EmployeerPFTwo = ((PF_val * Convert.ToDecimal(dtpf.Rows[0]["EmployeerPFTwo"].ToString())) / 100).ToString();
                                                                //EmployeerPFTwo = (Convert.ToDecimal(dt1.Rows[0]["PFS"].ToString()) + Convert.ToDecimal(PFS.ToString())).ToString();
                                                                EmployeerPFTwo = (Math.Round(Convert.ToDecimal(EmployeerPFTwo), 0, MidpointRounding.AwayFromZero)).ToString();

                                                                //EmployeerPFOne = ((PF_val * Convert.ToDecimal(dtpf.Rows[0]["EmployeerPFone"].ToString())) / 100).ToString();
                                                                EmployeerPFOne = (Convert.ToDecimal(PFS) - Convert.ToDecimal(EmployeerPFTwo)).ToString();
                                                                EmployeerPFOne = (Math.Round(Convert.ToDecimal(EmployeerPFOne), 0, MidpointRounding.AwayFromZero)).ToString();

                                                                PFS = (Convert.ToDecimal(dt1.Rows[0]["PFS"].ToString()) + Convert.ToDecimal(PFS.ToString())).ToString();
                                                                Emp_PF_Goverment = PFS;
                                                                Employeer_PF1_Goverment = EmployeerPFOne;
                                                                Employeer_PF2_Goverment = EmployeerPFTwo;
                                                            }

                                                        }
                                                    }

                                                    //PFS = dt1.Rows[0]["PFS"].ToString();
                                                    //decimal PF_val = (Convert.ToDecimal(dt1.Rows[0]["PFS"].ToString()));
                                                    //pfAmt = ((PF_val * Convert.ToDecimal(dtpf.Rows[0]["PF_per"].ToString())) / 100).ToString();
                                                    //pfAmt = (Math.Round(Convert.ToDecimal(pfAmt), 0, MidpointRounding.AwayFromZero)).ToString();
                                                }
                                                else
                                                {
                                                    PFS = "0";
                                                    EmployeerPFOne = "0";
                                                    EmployeerPFTwo = "0";
                                                }

                                                //OT Hours Amt calculate    ....Tomorrow Continue...
                                                OTHoursAmtNew_Str = (Convert.ToDecimal(dt1.Rows[0]["BaseSalary"].ToString()) / Convert.ToDecimal(26)).ToString();
                                                OTHoursAmtNew_Str = (Convert.ToDecimal(OTHoursAmtNew_Str) / Convert.ToDecimal(8)).ToString();
                                                OTHoursAmtNew_Str = (Convert.ToDecimal(OTHoursAmtNew_Str.ToString()) * Convert.ToDecimal(OTHoursNew_Str.ToString())).ToString();
                                                OTHoursAmtNew_Str = (Math.Round(Convert.ToDecimal(OTHoursAmtNew_Str), 0, MidpointRounding.ToEven)).ToString();

                                                string ESI_Basic_Salary = "0";// (Convert.ToDecimal(BasicAndDA) +  Convert.ToDecimal(BasicHRA) + Convert.ToDecimal(ConvAllow) + Convert.ToDecimal(WashingAllow) + Convert.ToDecimal(Basic_Spl_Allowance) + Convert.ToDecimal(BasicRAI)).ToString();
                                                                              //ESI_Basic_Salary = (Convert.ToDecimal(ESI_Basic_Salary) + Convert.ToDecimal(OTHoursAmtNew_Str)).ToString();

                                                //string Basic_Spilit_Tot = "0.00";
                                                ESI_Basic_Salary = (Convert.ToDecimal(BasicAndDA)).ToString();
                                                ESI_Basic_Salary = (Math.Round(Convert.ToDecimal(ESI_Basic_Salary), 0, MidpointRounding.ToEven)).ToString();



                                                Employee_ESI_IF = "0";
                                                Employeer_ESI_IF = "0";
                                                if (Convert.ToDecimal(dt1.Rows[0]["Basic_Sal_Part"].ToString()) <= Convert.ToDecimal(21000))
                                                {
                                                    if (dteligible.Rows[0]["ElgibleESI"].ToString() == "1")
                                                    {
                                                        //BasicHRA
                                                        decimal ESI_val = (Convert.ToDecimal(ESI_Basic_Salary));

                                                        //if (Convert.ToDecimal(ESI_val) >= Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString()))
                                                        //{
                                                        //    ESI_val = Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString());
                                                        //}
                                                        //else
                                                        //{
                                                        //    ESI_val = (Convert.ToDecimal(ESI_Basic_Salary));
                                                        //}


                                                        //decimal ESI_val = (Convert.ToDecimal(BasicAndDA) + Convert.ToDecimal(BasicHRA));

                                                        ESI = ((ESI_val * Convert.ToDecimal(dtpf.Rows[0]["ESI_per"].ToString())) / 100).ToString();
                                                        //ESI = (Math.Round(Convert.ToDecimal(ESI), 0, MidpointRounding.AwayFromZero)).ToString();
                                                        //int myInt = (int)Math.Ceiling(Convert.ToDecimal(ESI));
                                                        ESI = (Math.Round(Convert.ToDecimal(ESI), 2, MidpointRounding.ToEven)).ToString();
                                                        //ESI = (myInt).ToString();
                                                        string[] split_val = ESI.Split('.');
                                                        string Ist = split_val[0].ToString();
                                                        string IInd = split_val[1].ToString();

                                                        if (Convert.ToInt32(IInd) > 0)
                                                        {
                                                            ESI = (Convert.ToInt32(Ist) + 1).ToString();
                                                        }
                                                        else
                                                        {
                                                            ESI = Ist;
                                                        }

                                                        //Employeer ESI
                                                        EmployeerESI = ((ESI_val * Convert.ToDecimal(dtpf.Rows[0]["EmployeerESI"].ToString())) / 100).ToString();
                                                        //EmployeerESI = (Math.Round(Convert.ToDecimal(EmployeerESI), 2, MidpointRounding.ToEven)).ToString();
                                                        //EmployeerESI = (Math.Round(Convert.ToDecimal(EmployeerESI), 0, MidpointRounding.AwayFromZero)).ToString();
                                                        //myInt = (int)Math.Ceiling(Convert.ToDecimal(EmployeerESI));
                                                        //EmployeerESI = (myInt).ToString();

                                                        int myInt1 = (int)Math.Ceiling(Convert.ToDecimal(EmployeerESI));
                                                        //EmployeerESI = (Math.Round(Convert.ToDecimal(EmployeerESI), 2, MidpointRounding.ToEven)).ToString();
                                                        EmployeerESI = (myInt1).ToString();
                                                        //string[] split_val1 = EmployeerESI.Split('.');
                                                        //string Ist1 = split_val1[0].ToString();
                                                        //string IInd1 = split_val1[1].ToString();

                                                        //if (Convert.ToInt32(IInd1) > 0)
                                                        //{
                                                        //    EmployeerESI = (Convert.ToInt32(Ist1) + 1).ToString();
                                                        //}
                                                        //else
                                                        //{
                                                        //    EmployeerESI = Ist1;
                                                        //}


                                                        Employee_ESI_IF = ESI;
                                                        Employeer_ESI_IF = EmployeerESI;
                                                    }
                                                    else
                                                    {
                                                        ESI = "0";
                                                        EmployeerESI = "0";
                                                    }
                                                }
                                                else
                                                {
                                                    ESI = "0";
                                                    EmployeerESI = "0";
                                                }

                                                //txtStamp.Text = dtpf.Rows[0]["StampCg"].ToString();
                                                string Basic_Spilit_Tot = "0.00";
                                                Basic_Spilit_Tot = (Convert.ToDecimal(BasicAndDA) + Convert.ToDecimal(BasicHRA) + Convert.ToDecimal(ConvAllow) + Convert.ToDecimal(EduAllow) + Convert.ToDecimal(MediAllow) + Convert.ToDecimal(BasicRAI) + Convert.ToDecimal(WashingAllow)).ToString();
                                                Basic_Spilit_Tot = (Convert.ToDecimal(Basic_Spilit_Tot) + Convert.ToDecimal(Basic_Spl_Allowance) + Convert.ToDecimal(Basic_Uniform) + Convert.ToDecimal(Basic_Vehicle_Maintenance) + Convert.ToDecimal(Basic_Communication) + Convert.ToDecimal(Basic_Journ_Perid_Paper) + Convert.ToDecimal(Basic_Incentives)).ToString();

                                                TotalEarnings = (Convert.ToDecimal(Basic_Spilit_Tot) + Convert.ToDecimal(All1) + Convert.ToDecimal(All2) + Convert.ToDecimal(All3) + Convert.ToDecimal(Al4) + Convert.ToDecimal(OTDays) + Convert.ToDecimal(All5) + Convert.ToDecimal(DayIncentive) + Convert.ToDecimal(ThreeSided_Amt)).ToString();
                                                TotalEarnings = (Convert.ToDecimal(TotalEarnings) + Convert.ToDecimal(Arrear_Allow) + Convert.ToDecimal(Omitted_Wages_Allow) + Convert.ToDecimal(Refund_Allow) + Convert.ToDecimal(Shift_Allowance_Allow)).ToString();
                                                TotalEarnings = (Convert.ToDecimal(TotalEarnings) + Convert.ToDecimal(Performance_Incentive) + Convert.ToDecimal(Maual_OT_Wages_Amt)).ToString();
                                                


                                                TotalEarnings = (Math.Round(Convert.ToDecimal(TotalEarnings), 2, MidpointRounding.ToEven)).ToString();
                                                //TotalEarnings = (Math.Round(Convert.ToDecimal(TotalEarnings), 0, MidpointRounding.ToEven)).ToString();


                                                //Manual & Auto Deduction Calculate;
                                                //Permission_Deduction
                                                ded3 = "0";
                                                //ded3 = (Convert.ToDecimal(dt1.Rows[0]["BaseSalary"].ToString()) / Convert.ToDecimal(26)).ToString();

                                                //Working HR 8.5 Refer Exce by Kavin
                                                //ded3 = (Convert.ToDecimal(ded3) / Convert.ToDecimal(8)).ToString();
                                                //ded3 = (Convert.ToDecimal(ded3) / Convert.ToDecimal(8.5)).ToString();

                                                //ded3 = (Convert.ToDecimal(ded3) * Convert.ToDecimal(Permission_Hrs.ToString())).ToString();
                                                //ded3 = (Math.Round(Convert.ToDecimal(ded3), 2, MidpointRounding.ToEven)).ToString();

                                                //Get Automatic Deduction Start                                                
                                                DataTable M_Ded_DT = new DataTable();
                                                string Elg_HRD_Guest_House = "No";
                                                string HRD_Guest_House_Type = "No";
                                                string HRD_Ded_Amt = "0";
                                                string Elg_HRD_OutSide_Rent = "No";
                                                string Elg_Temple = "No";
                                                string Temple_Ded_Amt = "0";
                                                string Elg_Education = "No";
                                                string Education_Ded_Amt = "0";
                                                string Emp_Grade_Str = "";

                                                //Monthly Advance
                                                query = "select isnull(Sum(AdvanceAmt),0) as Monthly_Adv_Amt from MonthlyAdvance where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
                                                query = query + " And ExistNo='" + dt.Rows[i]["ExistingCode"].ToString() + "' And Status='1'";
                                                query = query + " And Convert(date,DeductionDate,103) >= Convert(date,'" + txtFromDate.Text + "',103) And Convert(date,DeductionDate,103) <= Convert(date,'" + txtToDate.Text + "',103)";
                                                M_Ded_DT = objdata.RptEmployeeMultipleDetails(query);
                                                if (M_Ded_DT.Rows.Count != 0)
                                                {
                                                    Monthly_Advance = M_Ded_DT.Rows[0]["Monthly_Adv_Amt"].ToString();
                                                }
                                                //P_Tax Amt
                                                //Employee_Grade_Wages_Type_Full_Name
                                                P_Tax_Str = "0";
                                                if (Employee_Grade_Wages_Type_Full_Name.ToString().ToUpper() == "Foreman".ToString().ToUpper() ||
                                                    Employee_Grade_Wages_Type_Full_Name.ToString().ToUpper() == "Permanent Workers".ToString().ToUpper() ||
                                                    Employee_Grade_Wages_Type_Full_Name.ToString().ToUpper() == "STAFF".ToString().ToUpper() ||
                                                    Employee_Grade_Wages_Type_Full_Name.ToString().ToUpper() == "Manager".ToString().ToUpper())
                                                {
                                                    string P_Tax_Fixed_Amt_Check = (Convert.ToDecimal(dt1.Rows[0]["Basic_Sal_Part"].ToString()) + Convert.ToDecimal(dt1.Rows[0]["SPL_Allow_Part"].ToString())).ToString();
                                                    P_Tax_Fixed_Amt_Check = (Convert.ToDecimal(P_Tax_Fixed_Amt_Check) * Convert.ToDecimal(6)).ToString();
                                                    P_Tax_Fixed_Amt_Check = (Math.Round(Convert.ToDecimal(P_Tax_Fixed_Amt_Check), 0, MidpointRounding.ToEven)).ToString();
                                                    query = "SELECT isnull(PTaxAmt,0) as P_Tax_Amt FROM PTax WHERE Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
                                                    query = query + " And GradeType='" + Employee_Grade_Wages_Type_Full_Name + "'";
                                                    query = query + " And " + (P_Tax_Fixed_Amt_Check).ToString() + " BETWEEN FromAmt AND ToAmt";
                                                    M_Ded_DT = objdata.RptEmployeeMultipleDetails(query);
                                                    if (M_Ded_DT.Rows.Count != 0)
                                                    {
                                                        P_Tax_Str = M_Ded_DT.Rows[0]["P_Tax_Amt"].ToString();
                                                    }
                                                }
                                                if (Employee_Grade_Wages_Type_Full_Name.ToString().ToUpper() == "Women Worker".ToString().ToUpper())
                                                {
                                                    P_Tax_Str = "21";
                                                }
                                                //VPF Amount
                                                query = "Select isnull((case when isnull(VPF_Type,0)='2' then cast(((" + BasicAndDA + " * cast(VPF as decimal(18,2)))/100) as decimal(18,2)) else isnull(VPF,0) end),0) as VPF_Amount";
                                                query = query + " from Employee_Mst where Compcode = '" + SessionCcode + "' And LocCode = '" + SessionLcode + "' And ExistingCode = '" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                                                M_Ded_DT = objdata.RptEmployeeMultipleDetails(query);
                                                if (M_Ded_DT.Rows.Count != 0)
                                                {
                                                    EMP_VPF = M_Ded_DT.Rows[0]["VPF_Amount"].ToString();
                                                }
                                                //EMP_LIC_Amt
                                                query = "Select isnull(LIC,'0') as LIC_Amount,Eligible_HRD,HRD_Type,Eligible_Temple,Eligible_Education,Eligible_HouseRent,Wages";
                                                query = query + " from Employee_Mst where Compcode = '" + SessionCcode + "' And LocCode = '" + SessionLcode + "' And ExistingCode = '" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                                                M_Ded_DT = objdata.RptEmployeeMultipleDetails(query);
                                                if (M_Ded_DT.Rows.Count != 0)
                                                {
                                                    EMP_LIC_Amt = M_Ded_DT.Rows[0]["LIC_Amount"].ToString();
                                                    Elg_HRD_Guest_House = M_Ded_DT.Rows[0]["Eligible_HRD"].ToString();
                                                    HRD_Guest_House_Type = M_Ded_DT.Rows[0]["HRD_Type"].ToString();
                                                    Elg_HRD_OutSide_Rent = M_Ded_DT.Rows[0]["Eligible_HouseRent"].ToString();
                                                    Elg_Temple = M_Ded_DT.Rows[0]["Eligible_Temple"].ToString();
                                                    Elg_Education = M_Ded_DT.Rows[0]["Eligible_Education"].ToString();
                                                    Emp_Grade_Str = M_Ded_DT.Rows[0]["Wages"].ToString();

                                                }
                                                //HRD Deduction Logic
                                                HRD_Ded_Amt = "0";
                                                Staff_OutSide_Houe_Rent_Allow = "0";
                                                if (Elg_HRD_Guest_House.ToString().ToUpper() == "Yes".ToString().ToUpper())
                                                {
                                                    query = "Select isnull(FamilyAmt,'0.00') as FamilyAmt,isnull(BachelorAmt,'0.00') as BachelorAmt from MstDeduction_HRD where Ccode='" + SessionCcode + "'";
                                                    query = query + " and Lcode ='" + SessionLcode + "' And Grade='" + Emp_Grade_Str + "'";
                                                    M_Ded_DT = objdata.RptEmployeeMultipleDetails(query);
                                                    if (M_Ded_DT.Rows.Count != 0)
                                                    {
                                                        if (HRD_Guest_House_Type.ToString().ToUpper() == "Family".ToString().ToUpper()) { HRD_Ded_Amt = M_Ded_DT.Rows[0]["FamilyAmt"].ToString(); }
                                                        else { HRD_Ded_Amt = M_Ded_DT.Rows[0]["BachelorAmt"].ToString(); }
                                                    }
                                                }
                                                else
                                                {
                                                    if (Elg_HRD_OutSide_Rent.ToString().ToUpper() == "Yes".ToString().ToUpper())
                                                    {
                                                        query = "Select HouseRentAmt from MstDeduction_Other where Ccode='" + SessionCcode + "' and Lcode ='" + SessionLcode + "'";
                                                        M_Ded_DT = objdata.RptEmployeeMultipleDetails(query);
                                                        if (M_Ded_DT.Rows.Count != 0)
                                                        {
                                                            Staff_OutSide_Houe_Rent_Allow = M_Ded_DT.Rows[0]["HouseRentAmt"].ToString();
                                                        }
                                                    }
                                                }
                                                //Temple Deduction 
                                                Temple_Ded_Amt = "0";
                                                if (Elg_Temple.ToString().ToUpper() == "Yes".ToString().ToUpper())
                                                {
                                                    query = "Select TempleAmt from MstDeduction_Other where Ccode='" + SessionCcode + "' and Lcode ='" + SessionLcode + "'";
                                                    M_Ded_DT = objdata.RptEmployeeMultipleDetails(query);
                                                    if (M_Ded_DT.Rows.Count != 0)
                                                    {
                                                        Temple_Ded_Amt = M_Ded_DT.Rows[0]["TempleAmt"].ToString();
                                                    }
                                                }
                                                //Education Deduction 
                                                Education_Ded_Amt = "0";
                                                if (Elg_Education.ToString().ToUpper() == "Yes".ToString().ToUpper())
                                                {
                                                    query = "Select EducationAmt from MstDeduction_Other where Ccode='" + SessionCcode + "' and Lcode ='" + SessionLcode + "'";
                                                    M_Ded_DT = objdata.RptEmployeeMultipleDetails(query);
                                                    if (M_Ded_DT.Rows.Count != 0)
                                                    {
                                                        Education_Ded_Amt = M_Ded_DT.Rows[0]["EducationAmt"].ToString();
                                                    }
                                                }
                                                Canteen_Deduction_Auto = "0";
                                                Amenties = "0";//dt.Rows[i]["Amenties"].ToString();
                                                //Get Automatic Deduction End

                                                //Get Mothly Upload Manual Deduction Start
                                                HRD = HRD_Ded_Amt; //dt.Rows[i]["HRD"].ToString();
                                                Gas_Fire_Wood = dt.Rows[i]["Gas_Fire_Wood"].ToString();
                                                MessDeduction = dt.Rows[i]["Mess_Deduction"].ToString();
                                                Guest_House = dt.Rows[i]["Guest_House"].ToString();
                                                CL_Food_Ded1 = dt.Rows[i]["CL_Food_Ded1"].ToString();
                                                CL_Food_Ded_2 = dt.Rows[i]["CL_Food_Ded_2"].ToString();
                                                CL_Food_Ded_3 = dt.Rows[i]["CL_Food_Ded_3"].ToString();
                                                CL_Food_Ded_4 = dt.Rows[i]["CL_Food_Ded_4"].ToString();
                                                Tea_at_Pay_Time = dt.Rows[i]["Tea_at_Pay_Time"].ToString();
                                                Agent_Advance = dt.Rows[i]["Agent_Advance"].ToString();
                                                Donation = dt.Rows[i]["Donation"].ToString();
                                                Medical_Treatment = dt.Rows[i]["Medical_Treatment"].ToString();
                                                Mask = dt.Rows[i]["Mask_Shoe"].ToString();
                                                Staff_Club = dt.Rows[i]["Staff_Club"].ToString();
                                                Women_Worker_Club = dt.Rows[i]["Women_Worker_Club"].ToString();
                                                Marriage_Deduction = dt.Rows[i]["Marriage_Deduction"].ToString();
                                                Fine = dt.Rows[i]["Fine"].ToString();
                                                Vechicle_Recovery = dt.Rows[i]["Vechicle_Recovery"].ToString();
                                                Transport_Advance = dt.Rows[i]["Transport_Advance"].ToString();
                                                AadharCard_Correction = dt.Rows[i]["Aadhar_Card_Photo"].ToString();
                                                Star_health_Insurance = dt.Rows[i]["Health_Insurance"].ToString();
                                                Ayah_Deduction = dt.Rows[i]["Ayah_Deduction"].ToString();
                                                DRF = dt.Rows[i]["DRF"].ToString();
                                                Uniform = dt.Rows[i]["Uniform"].ToString();
                                                Electricity = dt.Rows[i]["Electricity"].ToString();
                                                LWF = dt.Rows[i]["LWF"].ToString();
                                                Cloth_Sales = dt.Rows[i]["Cloth_Sales"].ToString();
                                                Other_Deduction = dt.Rows[i]["Other_Deduction"].ToString();
                                                Petti_Shop_Deduction = dt.Rows[i]["Petti_Shop_Deduction"].ToString();
                                                Snacks_Deduction = dt.Rows[i]["Snacks_Deduction"].ToString();
                                                Staff_Welfare_Fund = dt.Rows[i]["Staff_Welfare_Fund"].ToString();
                                                Excess_LOP_Deduction = dt.Rows[i]["Excess_LOP_Deduction"].ToString();
                                                Notice_Pay_Recorvery = dt.Rows[i]["Notice_Pay_Recorvery"].ToString();
                                                Income_Tax_Ded = dt.Rows[i]["Income_Tax"].ToString();
                                                Temple_Deduction = Temple_Ded_Amt;//dt.Rows[i]["Temple_Deduction"].ToString();
                                                Educational_Deduction = Education_Ded_Amt;//dt.Rows[i]["Educational_Deduction"].ToString();

                                                //Get Mothly Upload Manual Deduction End

                                                IncomTax = P_Tax_Str;
                                                MedicalReiburse = Medical_Treatment;
                                                Ded1 = HRD;
                                                ded2 = Tea_at_Pay_Time;
                                                ded3 = CL_Food_Ded1;
                                                ded4 = CL_Food_Ded_2;
                                                ded5 = Donation;
                                                //MessDeduction = Food_Expenses;
                                                HostelDeduction = Guest_House;
                                                stamp = Mask;
                                                Union = Fine;
                                                DedOthers1 = Staff_Club;
                                                DedOthers2 = Vechicle_Recovery;
                                                M_Ded1 = Transport_Advance;
                                                M_Ded2 = AadharCard_Correction;
                                                M_Ded3 = Star_health_Insurance;

                                                //Gas_Fire_Wood[varchar](50) NULL,
                                                //CL_Food_Ded_3[varchar](50) NULL,
                                                //CL_Food_Ded_4[varchar](50) NULL,
                                                //Agent_Advance[varchar](50) NULL,
                                                //Women_Worker_Club[varchar](50) NULL,
                                                //Marriage_Deduction[varchar](50) NULL,
                                                //Petti_Shop_Deduction[varchar](50) NULL,
                                                //Snacks_Deduction[varchar](50) NULL,
                                                //Staff_Welfare_Fund[varchar](50) NULL,
                                                //Excess_LOP_Deduction[varchar](50) NULL,
                                                //Notice_Pay_Recorvery[varchar](50) NULL,



                                                TotalDeductions = (Convert.ToDecimal(PFS) + Convert.ToDecimal(ESI) + Convert.ToDecimal(Advance) + Convert.ToDecimal(stamp) + Convert.ToDecimal(Ded1)).ToString();
                                                TotalDeductions = (Convert.ToDecimal(TotalDeductions) + Convert.ToDecimal(ded2) + Convert.ToDecimal(ded3) + Convert.ToDecimal(ded4) + Convert.ToDecimal(ded5)).ToString();
                                                TotalDeductions = (Convert.ToDecimal(TotalDeductions) + Convert.ToDecimal(DedOthers1) + Convert.ToDecimal(DedOthers2)).ToString();
                                                TotalDeductions = (Convert.ToDecimal(TotalDeductions) + Convert.ToDecimal(IncomTax) + Convert.ToDecimal(MedicalReiburse)).ToString();
                                                TotalDeductions = (Convert.ToDecimal(TotalDeductions) + Convert.ToDecimal(HostelDeduction) + Convert.ToDecimal(Union) + Convert.ToDecimal(MessDeduction)).ToString();
                                                TotalDeductions = (Convert.ToDecimal(TotalDeductions) + Convert.ToDecimal(EMP_VPF) + Convert.ToDecimal(M_Ded1) + Convert.ToDecimal(M_Ded2) + Convert.ToDecimal(M_Ded3)).ToString();
                                                TotalDeductions = (Convert.ToDecimal(TotalDeductions) + Convert.ToDecimal(Medical_Treatment) + Convert.ToDecimal(Ayah_Deduction) + Convert.ToDecimal(DRF) + Convert.ToDecimal(Uniform)).ToString();
                                                TotalDeductions = (Convert.ToDecimal(TotalDeductions) + Convert.ToDecimal(Electricity) + Convert.ToDecimal(LWF) + Convert.ToDecimal(Cloth_Sales) + Convert.ToDecimal(Amenties)).ToString();
                                                TotalDeductions = (Convert.ToDecimal(TotalDeductions) + Convert.ToDecimal(Other_Deduction) + Convert.ToDecimal(Temple_Deduction) + Convert.ToDecimal(Educational_Deduction) + Convert.ToDecimal(Monthly_Advance)).ToString();
                                                TotalDeductions = (Convert.ToDecimal(TotalDeductions) + Convert.ToDecimal(Gas_Fire_Wood) + Convert.ToDecimal(CL_Food_Ded_3) + Convert.ToDecimal(CL_Food_Ded_4) + Convert.ToDecimal(Agent_Advance)).ToString();
                                                TotalDeductions = (Convert.ToDecimal(TotalDeductions) + Convert.ToDecimal(Women_Worker_Club) + Convert.ToDecimal(Marriage_Deduction) + Convert.ToDecimal(Petti_Shop_Deduction) + Convert.ToDecimal(Snacks_Deduction)).ToString();
                                                TotalDeductions = (Convert.ToDecimal(TotalDeductions) + Convert.ToDecimal(Staff_Welfare_Fund) + Convert.ToDecimal(Excess_LOP_Deduction) + Convert.ToDecimal(Petti_Shop_Deduction) + Convert.ToDecimal(Notice_Pay_Recorvery)).ToString();
                                                TotalDeductions = (Convert.ToDecimal(TotalDeductions) + Convert.ToDecimal(Income_Tax_Ded) + Convert.ToDecimal(EMP_LIC_Amt) + Convert.ToDecimal(Canteen_Deduction_Auto)).ToString();

                                                TotalDeductions = (Math.Round(Convert.ToDecimal(TotalDeductions), 2, MidpointRounding.ToEven)).ToString();
                                                Total_Deduction_IF = TotalDeductions;


                                                //01-05-2021 Manual Deduction To Be Change in TDS Amonunt (Allowance And Deduction) By Kavin
                                                //TDSAmt = Convert.ToDecimal(M_Ded3).ToString();

                                                TotalEarnings = (Convert.ToDecimal(TotalEarnings) + Convert.ToDecimal(Staff_OutSide_Houe_Rent_Allow)).ToString();
                                                TotalEarnings = (Math.Round(Convert.ToDecimal(TotalEarnings), 2, MidpointRounding.ToEven)).ToString();

                                                NetPay = (Convert.ToDecimal(TotalEarnings) - Convert.ToDecimal(TotalDeductions)).ToString();
                                                NetPay = (Math.Round(Convert.ToDecimal(NetPay), 0, MidpointRounding.AwayFromZero)).ToString();
                                                if (Convert.ToDecimal(NetPay) < 0)
                                                {
                                                    NetPay = "0";
                                                }
                                                if (SalarythroughType == "2")
                                                {
                                                    RoundOffNetPay = NetPay;
                                                    RoundOffNetPay_IF = NetPay;
                                                }
                                                else
                                                {
                                                    RoundOffNetPay = NetPay;
                                                    RoundOffNetPay_IF = NetPay;
                                                    //double d1 = Convert.ToDouble(NetPay.ToString());
                                                    //int rounded1 = ((int)((d1 + 5) / 10)) * 10;  // Output is 20
                                                    //RoundOffNetPay = rounded1.ToString();
                                                }

                                                //string SSQL = "";
                                                //DataTable dtTDS = new DataTable();

                                                //SSQL = "Select Eligible_TDS,TDS_Perc From Employee_Mst Where CompCode='" + SessionCcode + "' ";
                                                //SSQL = SSQL + " And LocCode='" + SessionLcode + "' And EmpNo='" + EmpNo + "' ";

                                                //dtTDS = objdata.RptEmployeeMultipleDetails(SSQL);

                                                //if (dtTDS.Rows[0]["Eligible_TDS"].ToString() == "1")
                                                //{
                                                //    TDSAmt = ((Convert.ToDecimal(NetPay) * Convert.ToDecimal(dtTDS.Rows[0]["TDS_Perc"].ToString())) / 100).ToString();
                                                //    TDSAmt = (Math.Round(Convert.ToDecimal(TDSAmt), 0, MidpointRounding.AwayFromZero)).ToString();
                                                //}

                                                Words = NumerictoNumber(Convert.ToInt32(RoundOffNetPay), isUK).ToString() + " " + "Only";

                                            }
                                        }
                                        else //Labour Salary Calculation
                                        {

                                            AdvAmt = 0;
                                            ID = "";
                                            basicsalary = 0;
                                            Basic_For_SM = "0";
                                            Transport_Charges_Regular = "0";
                                            DataTable dt1 = new DataTable();
                                            Query = "select EmpNo,BaseSalary,'0' as FDA,'0' as VDA,'0' as HRA,'0' as Total,'0' as Unioncharges,Alllowance1,Alllowance2,Deduction1,Deduction2,PFS from Employee_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and EmpNo='" + EmpNo + "'";
                                            dt1 = objdata.RptEmployeeMultipleDetails(Query);
                                            if (dt1.Rows.Count != 0)
                                            {
                                                if (dt1.Rows[0]["Alllowance1"].ToString() == "") { dt1.Rows[0]["Alllowance1"] = "0"; }
                                                if (dt1.Rows[0]["Alllowance2"].ToString() == "") { dt1.Rows[0]["Alllowance2"] = "0"; }
                                                if (dt1.Rows[0]["Deduction1"].ToString() == "") { dt1.Rows[0]["Deduction1"] = "0"; }
                                                if (dt1.Rows[0]["Deduction2"].ToString() == "") { dt1.Rows[0]["Deduction2"] = "0"; }
                                                if (dt1.Rows[0]["PFS"].ToString() == "") { dt1.Rows[0]["PFS"] = "0"; }
                                            }
                                            DataTable dt_con = new DataTable();
                                            DataTable dt_slab = new DataTable();

                                            string basic1 = "0.00";
                                            string Staff_Work_Days = (Convert.ToDecimal(EmployeeDays) + Convert.ToDecimal(NFh) + Convert.ToDecimal(WH_Work_Days) + Convert.ToDecimal(LWW_Days)).ToString();

                                            

                                            //Get Women Worker Perday Salary
                                            if (Employee_Grade_Wages_Type_Full_Name.ToString().ToUpper() == "Women Worker".ToString().ToUpper())
                                            {
                                                DataTable DT_WW_B = new DataTable();
                                                query2 = "Select isnull(ActualCTCDay,'0') as WW_Basic from WW_Wages_Cal where CompCode = '" + SessionCcode + "' And LocCode = '" + SessionLcode + "'";
                                                query2 = query2 + " And ( Select sum(No_Of_Months) as No_Of_Months from (";
                                                query2 = query2 + " select isnull(Pre_Ex_Month,0) as No_Of_Months from employee_mst where CompCode = '" + SessionCcode + "'";
                                                query2 = query2 + " and LocCode = '" + SessionLcode + "' and ExistingCode = '" + dt.Rows[i]["ExistingCode"].ToString() + "' union all";
                                                query2 = query2 + " SELECT isnull((DATEDIFF(MONTH, DOJ, GETDATE()) - CASE WHEN DAY(DOJ) > DAY(GETDATE()) THEN 1 ELSE 0 END), '0') AS No_Of_Months";
                                                query2 = query2 + " FROM employee_mst where CompCode = '" + SessionCcode + "' and LocCode = '" + SessionLcode + "'";
                                                query2 = query2 + " and ExistingCode = '" + dt.Rows[i]["ExistingCode"].ToString() + "') as P)";
                                                query2 = query2 + " BETWEEN FromMonth AND ToMonth";
                                                DT_WW_B = objdata.RptEmployeeMultipleDetails(query2);
                                                if (DT_WW_B.Rows.Count != 0)
                                                {
                                                    dt1.Rows[0]["BaseSalary"] = DT_WW_B.Rows[0]["WW_Basic"];
                                                }
                                                else
                                                {
                                                    dt1.Rows[0]["BaseSalary"] = "0";
                                                }
                                            }
                                            Basic_For_SM = "0";
                                            Basic_For_SM = dt1.Rows[0]["BaseSalary"].ToString();

                                            basic1 = (Convert.ToDecimal(dt1.Rows[0]["BaseSalary"].ToString())).ToString();
                                            //basic = (Convert.ToDecimal(basic1) * (Convert.ToDecimal(EmployeeDays) + Convert.ToDecimal(NFh))).ToString();
                                            if (Employee_Grade_Wages_Type_Full_Name.ToString().ToUpper() == "Casual Worker".ToString().ToUpper() ||
                                                Employee_Grade_Wages_Type_Full_Name.ToString().ToUpper() == "Canteen Worker".ToString().ToUpper())
                                            {
                                                if (Convert.ToDecimal(Staff_Work_Days) > 26 )
                                                {
                                                    basic = (Convert.ToDecimal(basic1) * (Convert.ToDecimal(26))).ToString();
                                                }
                                                else
                                                {
                                                    basic = (Convert.ToDecimal(basic1) * (Convert.ToDecimal(Staff_Work_Days))).ToString();
                                                }
                                            }
                                            else
                                            {
                                                basic = (Convert.ToDecimal(basic1) * (Convert.ToDecimal(Staff_Work_Days))).ToString();
                                            }


                                            DataTable dtBasicPercent = new DataTable();
                                            Query = "";
                                            Query = Query + " Select * from [" + SessionEpay + "]..MstBasicDet where Ccode='" + SessionCcode + "' and  Lcode='" + SessionLcode + "'";
                                            Query = Query + " And Category='" + ddlCategory.SelectedValue + "' and EmployeeType_Value='" + Employee_Grade_Wages_Type_Full_Name.ToString() + "'";
                                            dtBasicPercent = objdata.RptEmployeeMultipleDetails(Query);

                                            DataTable dteligible = new DataTable();
                                            DataTable dtpf = new DataTable();

                                            Query = "";
                                            Query = Query + "Select PF_per,ESI_per,StaffSalary,StampCg,VDA1,VDA2,Union_val,Spinning,DayIncentive,";
                                            Query = Query + "halfNight,FullNight,ThreeSideAmt,EmployeerPFone,EmployeerPFTwo,EmployeerESI from [" + SessionEpay + "]..MstESIPF where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
                                            dtpf = objdata.RptEmployeeMultipleDetails(Query);

                                            Query = "";
                                            Query = Query + "Select (Eligible_ESI)as ElgibleESI,(Eligible_PF) as EligiblePF,'0' as PF_Type,PF_Goverment_Check";
                                            Query = Query + " from Employee_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and EmpNo='" + EmpNo + "'";
                                            dteligible = objdata.RptEmployeeMultipleDetails(Query);


                                            //Basic Spilit
                                            BasicAndDA = "0.00";
                                            BasicHRA = "0.00";
                                            ConvAllow = "0.00";
                                            EduAllow = "0.00";
                                            MediAllow = "0.00";
                                            BasicRAI = "0.00";
                                            WashingAllow = "0.00";

                                            Basic_Uniform = "0.00";
                                            Basic_Spl_Allowance = "0.00";
                                            Basic_Vehicle_Maintenance = "0.00";
                                            Basic_Communication = "0.00";
                                            Basic_Journ_Perid_Paper = "0.00";
                                            Basic_Incentives = "0.00";
                                            //Basic Spilit
                                            string PF_ESI_Salary_get = "0";
                                            //if (dtBasicPercent.Rows.Count != 0)
                                            //{
                                            //    PF_ESI_Salary_get = dtBasicPercent.Rows[0]["Uniform"].ToString();
                                            //}
                                            //if (dtpf.Rows.Count != 0)
                                            //{
                                            //    dtpf.Rows[0]["StaffSalary"] = PF_ESI_Salary_get;
                                            //}
                                            if (Convert.ToDecimal(basic) != 0)
                                            {
                                                //Basic And DA
                                                BasicAndDA = ((Convert.ToDecimal(basic.ToString()) * Convert.ToDecimal(dtBasicPercent.Rows[0]["BasicDA"].ToString())) / 100).ToString();
                                                BasicAndDA = (Math.Round(Convert.ToDecimal(BasicAndDA), 2, MidpointRounding.AwayFromZero)).ToString();
                                                //BasicAndDA = (Math.Round(Convert.ToDecimal(BasicAndDA), 0, MidpointRounding.AwayFromZero)).ToString();

                                                //Spl_Allowance
                                                Basic_Spl_Allowance = ((Convert.ToDecimal(basic.ToString()) * Convert.ToDecimal(dtBasicPercent.Rows[0]["Spl_Allowance"].ToString())) / 100).ToString();
                                                Basic_Spl_Allowance = (Math.Round(Convert.ToDecimal(Basic_Spl_Allowance), 2, MidpointRounding.AwayFromZero)).ToString();
                                                //Basic_Spl_Allowance = (Math.Round(Convert.ToDecimal(Basic_Spl_Allowance), 0, MidpointRounding.AwayFromZero)).ToString();

                                                //Basic HRA
                                                BasicHRA = ((Convert.ToDecimal(basic.ToString()) * Convert.ToDecimal(dtBasicPercent.Rows[0]["HRA"].ToString())) / 100).ToString();
                                                BasicHRA = (Math.Round(Convert.ToDecimal(BasicHRA), 2, MidpointRounding.AwayFromZero)).ToString();
                                                //BasicHRA = (Math.Round(Convert.ToDecimal(BasicHRA), 0, MidpointRounding.AwayFromZero)).ToString();

                                                //ConvAllow
                                                ConvAllow = ((Convert.ToDecimal(basic.ToString()) * Convert.ToDecimal(dtBasicPercent.Rows[0]["ConvAllow"].ToString())) / 100).ToString();
                                                ConvAllow = (Math.Round(Convert.ToDecimal(ConvAllow), 2, MidpointRounding.AwayFromZero)).ToString();

                                                //PF Fixed Salay Get
                                                //dtpf.Rows[0]["StaffSalary"] = dtBasicPercent.Rows[0]["Uniform"];

                                                //Uniform
                                                Basic_Uniform = "0";
                                                Basic_Vehicle_Maintenance = "0";
                                                Basic_Communication = "0";
                                                Basic_Journ_Perid_Paper = "0";
                                                //ConvAllow = "0";
                                                EduAllow = "0";
                                                MediAllow = "0";
                                                BasicRAI = "0";
                                                WashingAllow = "0";
                                                Basic_Incentives = "0";
                                            }
                                            else
                                            {
                                                BasicAndDA = "0.00";
                                                BasicHRA = "0.00";
                                                ConvAllow = "0.00";
                                                EduAllow = "0.00";
                                                MediAllow = "0.00";
                                                BasicRAI = "0.00";
                                                WashingAllow = "0.00";

                                                Basic_Uniform = "0.00";
                                                Basic_Spl_Allowance = "0.00";
                                                Basic_Vehicle_Maintenance = "0.00";
                                                Basic_Communication = "0.00";
                                                Basic_Journ_Perid_Paper = "0.00";
                                                Basic_Incentives = "0.00";
                                            }

                                            if (dt1.Rows.Count > 0)
                                            {
                                                basic = (Math.Round(Convert.ToDecimal(basic), 2, MidpointRounding.AwayFromZero)).ToString();
                                                DataTable dt_SPGINC = new DataTable();
                                                DataTable DT_Emp_Q = new DataTable();
                                                string SPGIN_AllAmt = "0";

                                                //Night Shift Allowance
                                                if (EmpType == "700000" || EmpType == "80000" || EmpType == "900000" || EmpType == "600000" || EmpType == "400000" || EmpType == "1000000")
                                                {
                                                    Query = "Select Amt from [PREMIER_ERP]..HostelIncentive where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
                                                    dt_SPGINC = objdata.RptEmployeeMultipleDetails(Query);
                                                    if (dt_SPGINC.Rows.Count != 0)
                                                    {
                                                        if (dt_SPGINC.Rows[0]["Amt"].ToString() != "")
                                                        {
                                                            SPGIN_AllAmt = dt_SPGINC.Rows[0]["Amt"].ToString();
                                                        }
                                                        else
                                                        {
                                                            SPGIN_AllAmt = "0";
                                                        }
                                                    }
                                                    else
                                                    {
                                                        SPGIN_AllAmt = "0";
                                                    }
                                                    All1 = ((Convert.ToDecimal(FullNight)) * Convert.ToDecimal(SPGIN_AllAmt)).ToString();
                                                    //All1 = (Math.Round(Convert.ToDecimal(All1), 2, MidpointRounding.AwayFromZero)).ToString();
                                                    All1 = (Math.Round(Convert.ToDecimal(All1), 0, MidpointRounding.AwayFromZero)).ToString();
                                                }
                                                else
                                                {
                                                    All1 = "0";
                                                }

                                                if (EmpType == "40000")
                                                {
                                                    Query = "select Dayscholar_Vehicle from Employee_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and EmpNo='" + EmpNo + "'";
                                                    dt_SPGINC = objdata.RptEmployeeMultipleDetails(Query);
                                                    if (dt_SPGINC.Rows.Count != 0)
                                                    {
                                                        if (dt_SPGINC.Rows[0]["Dayscholar_Vehicle"].ToString() == "2")
                                                        {
                                                            Query = "Select * from MstTravel_Allowance_AmtDet where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                                            dt_SPGINC = objdata.RptEmployeeMultipleDetails(Query);
                                                            if (dt_SPGINC.Rows.Count != 0)
                                                            {
                                                                All2 = (Convert.ToDecimal(dt_SPGINC.Rows[0]["Travel_Allown_Amt"].ToString()) * Convert.ToDecimal(EmployeeDays)).ToString();
                                                                //All2 = (Math.Round(Convert.ToDecimal(All2), 2, MidpointRounding.AwayFromZero)).ToString();
                                                                All2 = (Math.Round(Convert.ToDecimal(All2), 0, MidpointRounding.AwayFromZero)).ToString();
                                                            }
                                                            else
                                                            {
                                                                All2 = "0";
                                                            }
                                                        }
                                                        else
                                                        {
                                                            All2 = "0";
                                                        }
                                                    }
                                                    else
                                                    {
                                                        All2 = "0";
                                                    }

                                                }
                                                else
                                                {
                                                    All2 = "0";
                                                    //txtSAll2.Text = (Convert.ToDecimal(dt1.Rows[0]["Allowance2amt"].ToString()) * Convert.ToDecimal(txtempdays.Text)).ToString();
                                                    //All2 = ((Convert.ToDecimal(EmployeeDays)) * Convert.ToDecimal(dt1.Rows[0]["Alllowance2"].ToString())).ToString();
                                                    //All2 = (Math.Round(Convert.ToDecimal(All2), 2, MidpointRounding.AwayFromZero)).ToString();
                                                    //txtSded1.Text = (Convert.ToDecimal(dt1.Rows[0]["Deduction1"].ToString()) * Convert.ToDecimal(txtempdays.Text)).ToString();
                                                }

                                                //Room Rent
                                                Ded1 = "0";//(Convert.ToDecimal(dt1.Rows[0]["Deduction1"].ToString())).ToString();
                                                Ded1 = (Math.Round(Convert.ToDecimal(Ded1), 2, MidpointRounding.AwayFromZero)).ToString();

                                                //Get LWF
                                                //DataTable DT_LW = new DataTable();
                                                //Query = "Select * from MstLWF_Ded_AmtDet where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                                                //DT_LW = objdata.RptEmployeeMultipleDetails(Query);
                                                //ded2 = "0";
                                                //if (DT_LW.Rows.Count != 0)
                                                //{
                                                //    ded2 = DT_LW.Rows[0]["LWF_Amt"].ToString();
                                                //    ded2 = (Math.Round(Convert.ToDecimal(ded2), 2, MidpointRounding.AwayFromZero)).ToString();
                                                //}
                                                lop = "0.00";

                                                //basicsalary = (Convert.ToDecimal(BasicAndDA));
                                                string PF_ESI_Emp_Work_Salary = "0";
                                                //basicsalary = (Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString()) / Convert.ToDecimal(26));
                                                //basicsalary = (Convert.ToDecimal(basicsalary) * Convert.ToDecimal(EmployeeDays));
                                                //string Fixed_Basic_Get = (Convert.ToDecimal(dt1.Rows[0]["BaseSalary"].ToString()) * Convert.ToDecimal(26)).ToString();
                                                //Fixed_Basic_Get = (Convert.ToDecimal(Fixed_Basic_Get) * Convert.ToDecimal(50)).ToString();
                                                //Fixed_Basic_Get = (Convert.ToDecimal(Fixed_Basic_Get) / Convert.ToDecimal(100)).ToString();
                                                //Fixed_Basic_Get = (Math.Round(Convert.ToDecimal(Fixed_Basic_Get), 2, MidpointRounding.AwayFromZero)).ToString();

                                                //if (Convert.ToDecimal(Fixed_Basic_Get) >= Convert.ToDecimal("25000".ToString()))
                                                //{
                                                //    string Perday_PF_Salary = (Convert.ToDecimal("25000") / Convert.ToDecimal(26)).ToString();
                                                //    if (Convert.ToDecimal(Staff_Work_Days) > 26)
                                                //    {
                                                //        basicsalary = (Convert.ToDecimal(Perday_PF_Salary) * Convert.ToDecimal(26));
                                                //    }
                                                //    basicsalary = (Convert.ToDecimal(Perday_PF_Salary) * Convert.ToDecimal(Staff_Work_Days));
                                                //    basicsalary = (Math.Round(Convert.ToDecimal(basicsalary), 0, MidpointRounding.AwayFromZero));
                                                //    basicsalary = (Convert.ToDecimal(BasicAndDA));
                                                //}
                                                //else
                                                //{
                                                //    basicsalary = (Convert.ToDecimal(BasicAndDA));
                                                //}

                                                basicsalary = (Convert.ToDecimal(BasicAndDA));
                                                //basicsalary = (Convert.ToDecimal(BasicAndDA));
                                                PF_ESI_Emp_Work_Salary = (Convert.ToDecimal(BasicAndDA)).ToString();

                                                if (EmpNo == "1027")
                                                {

                                                }
                                                Emp_PF_Goverment = "0";
                                                Employeer_PF1_Goverment = "0";
                                                Employeer_PF2_Goverment = "0";

                                                if (dteligible.Rows[0]["EligiblePF"].ToString() == "1")
                                                {
                                                    if (dteligible.Rows[0]["PF_Goverment_Check"].ToString() == "1")
                                                    {
                                                        PF_salary = "0";
                                                        PFS = "0";
                                                        EmployeerPFOne = "0";
                                                        EmployeerPFTwo = "0";
                                                        if (Convert.ToDecimal(basicsalary) >= Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString()))
                                                        {
                                                            Emp_PF_Goverment = ((Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString()) * Convert.ToDecimal(dtpf.Rows[0]["PF_per"].ToString())) / 100).ToString();
                                                            Emp_PF_Goverment = (Math.Round(Convert.ToDecimal(Emp_PF_Goverment), 0, MidpointRounding.AwayFromZero)).ToString();

                                                            //Employeer PF
                                                            Employeer_PF2_Goverment = ((Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString()) * Convert.ToDecimal(dtpf.Rows[0]["EmployeerPFTwo"].ToString())) / 100).ToString();
                                                            Employeer_PF2_Goverment = (Math.Round(Convert.ToDecimal(Employeer_PF2_Goverment), 0, MidpointRounding.AwayFromZero)).ToString();

                                                            Employeer_PF1_Goverment = (Convert.ToDecimal(Emp_PF_Goverment) - Convert.ToDecimal(Employeer_PF2_Goverment)).ToString();
                                                            Employeer_PF1_Goverment = (Math.Round(Convert.ToDecimal(Employeer_PF1_Goverment), 0, MidpointRounding.AwayFromZero)).ToString();

                                                            Emp_PF_Goverment = (Convert.ToDecimal(dt1.Rows[0]["PFS"].ToString()) + Convert.ToDecimal(Emp_PF_Goverment.ToString())).ToString();
                                                        }
                                                        else
                                                        {
                                                            decimal PF_val1 = (Convert.ToDecimal(basicsalary));
                                                            Emp_PF_Goverment = ((PF_val1 * Convert.ToDecimal(dtpf.Rows[0]["PF_per"].ToString())) / 100).ToString();
                                                            Emp_PF_Goverment = (Math.Round(Convert.ToDecimal(Emp_PF_Goverment), 0, MidpointRounding.AwayFromZero)).ToString();

                                                            //Employeer PF
                                                            Employeer_PF2_Goverment = ((PF_val1 * Convert.ToDecimal(dtpf.Rows[0]["EmployeerPFTwo"].ToString())) / 100).ToString();
                                                            Employeer_PF2_Goverment = (Math.Round(Convert.ToDecimal(Employeer_PF2_Goverment), 0, MidpointRounding.AwayFromZero)).ToString();

                                                            Employeer_PF1_Goverment = (Convert.ToDecimal(Emp_PF_Goverment) - Convert.ToDecimal(Employeer_PF2_Goverment)).ToString();
                                                            Employeer_PF1_Goverment = (Math.Round(Convert.ToDecimal(Employeer_PF1_Goverment), 0, MidpointRounding.AwayFromZero)).ToString();

                                                            Emp_PF_Goverment = (Convert.ToDecimal(dt1.Rows[0]["PFS"].ToString()) + Convert.ToDecimal(Emp_PF_Goverment.ToString())).ToString();
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (dteligible.Rows[0]["PF_Type"].ToString() == "1")
                                                        {
                                                            PF_salary = "1";
                                                            if (Convert.ToDecimal(basicsalary) >= Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString()))
                                                            {
                                                                PFS = ((Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString()) * Convert.ToDecimal(dtpf.Rows[0]["PF_per"].ToString())) / 100).ToString();
                                                                PFS = (Math.Round(Convert.ToDecimal(PFS), 0, MidpointRounding.AwayFromZero)).ToString();

                                                                //Employeer PF
                                                                EmployeerPFTwo = ((Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString()) * Convert.ToDecimal(dtpf.Rows[0]["EmployeerPFTwo"].ToString())) / 100).ToString();
                                                                EmployeerPFTwo = (Math.Round(Convert.ToDecimal(EmployeerPFTwo), 0, MidpointRounding.AwayFromZero)).ToString();

                                                                //EmployeerPFOne = ((Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString()) * Convert.ToDecimal(dtpf.Rows[0]["EmployeerPFone"].ToString())) / 100).ToString();
                                                                EmployeerPFOne = (Convert.ToDecimal(PFS) - Convert.ToDecimal(EmployeerPFTwo)).ToString();
                                                                EmployeerPFOne = (Math.Round(Convert.ToDecimal(EmployeerPFOne), 0, MidpointRounding.AwayFromZero)).ToString();

                                                                Emp_PF_Goverment = PFS;
                                                                Employeer_PF1_Goverment = EmployeerPFOne;
                                                                Employeer_PF2_Goverment = EmployeerPFTwo;
                                                            }
                                                            else
                                                            {
                                                                decimal PF_val = (Convert.ToDecimal(basicsalary));
                                                                PFS = ((PF_val * Convert.ToDecimal(dtpf.Rows[0]["PF_per"].ToString())) / 100).ToString();
                                                                PFS = (Math.Round(Convert.ToDecimal(PFS), 0, MidpointRounding.AwayFromZero)).ToString();

                                                                //Employeer PF
                                                                EmployeerPFTwo = ((PF_val * Convert.ToDecimal(dtpf.Rows[0]["EmployeerPFTwo"].ToString())) / 100).ToString();
                                                                EmployeerPFTwo = (Math.Round(Convert.ToDecimal(EmployeerPFTwo), 0, MidpointRounding.AwayFromZero)).ToString();

                                                                //EmployeerPFOne = ((PF_val * Convert.ToDecimal(dtpf.Rows[0]["EmployeerPFone"].ToString())) / 100).ToString();
                                                                EmployeerPFOne = (Convert.ToDecimal(PFS) - Convert.ToDecimal(EmployeerPFTwo)).ToString();
                                                                EmployeerPFOne = (Math.Round(Convert.ToDecimal(EmployeerPFOne), 0, MidpointRounding.AwayFromZero)).ToString();

                                                                Emp_PF_Goverment = PFS;
                                                                Employeer_PF1_Goverment = EmployeerPFOne;
                                                                Employeer_PF2_Goverment = EmployeerPFTwo;
                                                            }
                                                        }
                                                        else
                                                        {
                                                            PF_salary = "0";
                                                            //decimal PF_val = (Convert.ToDecimal(basicsalary));
                                                            //PFS = ((PF_val * Convert.ToDecimal(dtpf.Rows[0]["PF_per"].ToString())) / 100).ToString();
                                                            //PFS = (Math.Round(Convert.ToDecimal(PFS), 0, MidpointRounding.AwayFromZero)).ToString();
                                                            if (Convert.ToDecimal(basicsalary) >= Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString()))
                                                            {
                                                                PFS = ((Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString()) * Convert.ToDecimal(dtpf.Rows[0]["PF_per"].ToString())) / 100).ToString();
                                                                PFS = (Math.Round(Convert.ToDecimal(PFS), 0, MidpointRounding.AwayFromZero)).ToString();

                                                                //Employeer PF
                                                                EmployeerPFTwo = ((Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString()) * Convert.ToDecimal(dtpf.Rows[0]["EmployeerPFTwo"].ToString())) / 100).ToString();
                                                                EmployeerPFTwo = (Math.Round(Convert.ToDecimal(EmployeerPFTwo), 0, MidpointRounding.AwayFromZero)).ToString();

                                                                //EmployeerPFOne = ((Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString()) * Convert.ToDecimal(dtpf.Rows[0]["EmployeerPFone"].ToString())) / 100).ToString();
                                                                EmployeerPFOne = (Convert.ToDecimal(PFS) - Convert.ToDecimal(EmployeerPFTwo)).ToString();
                                                                EmployeerPFOne = (Math.Round(Convert.ToDecimal(EmployeerPFOne), 0, MidpointRounding.AwayFromZero)).ToString();

                                                                Emp_PF_Goverment = PFS;
                                                                Employeer_PF1_Goverment = EmployeerPFOne;
                                                                Employeer_PF2_Goverment = EmployeerPFTwo;
                                                            }
                                                            else
                                                            {
                                                                decimal PF_val = (Convert.ToDecimal(basicsalary));
                                                                PFS = ((PF_val * Convert.ToDecimal(dtpf.Rows[0]["PF_per"].ToString())) / 100).ToString();
                                                                PFS = (Math.Round(Convert.ToDecimal(PFS), 0, MidpointRounding.AwayFromZero)).ToString();

                                                                //Employeer PF
                                                                EmployeerPFTwo = ((PF_val * Convert.ToDecimal(dtpf.Rows[0]["EmployeerPFTwo"].ToString())) / 100).ToString();
                                                                EmployeerPFTwo = (Math.Round(Convert.ToDecimal(EmployeerPFTwo), 0, MidpointRounding.AwayFromZero)).ToString();

                                                                //EmployeerPFOne = ((PF_val * Convert.ToDecimal(dtpf.Rows[0]["EmployeerPFone"].ToString())) / 100).ToString();
                                                                EmployeerPFOne = (Convert.ToDecimal(PFS) - Convert.ToDecimal(EmployeerPFTwo)).ToString();
                                                                EmployeerPFOne = (Math.Round(Convert.ToDecimal(EmployeerPFOne), 0, MidpointRounding.AwayFromZero)).ToString();

                                                                Emp_PF_Goverment = PFS;
                                                                Employeer_PF1_Goverment = EmployeerPFOne;
                                                                Employeer_PF2_Goverment = EmployeerPFTwo;
                                                            }
                                                        }
                                                    }



                                                    //PF_salary = "0";
                                                    //PFS = dt1.Rows[0]["PFS"].ToString();
                                                    //decimal PF_val = (Convert.ToDecimal(dt1.Rows[0]["PFS"].ToString()));
                                                    //pfAmt = ((PF_val * Convert.ToDecimal(dtpf.Rows[0]["PF_per"].ToString())) / 100).ToString();
                                                    //pfAmt = (Math.Round(Convert.ToDecimal(pfAmt), 0, MidpointRounding.AwayFromZero)).ToString();
                                                }
                                                else
                                                {
                                                    PFS = "0";
                                                    EmployeerPFOne = "0";
                                                    EmployeerPFTwo = "0";
                                                }

                                                HalfNight_Amt = "0.00";
                                                FullNight_Amt = "0.00";
                                                DayIncentive = "0.00";
                                                SpinningAmt = "0.00";
                                                ThreeSided_Amt = "0.00";
                                                string OT_Base = "0";//(Convert.ToDecimal(dt1.Rows[0]["Alllowance2"].ToString()) + Convert.ToDecimal(dt1.Rows[0]["BaseSalary"].ToString())).ToString();
                                                ThreeSided_Amt = (Convert.ToDecimal(dt1.Rows[0]["BaseSalary"].ToString()) * Convert.ToDecimal(ThreeSided.ToString())).ToString();
                                                //ThreeSided_Amt = (Convert.ToDecimal(OT_Base) * Convert.ToDecimal(ThreeSided.ToString())).ToString();
                                                ThreeSided_Amt = (Math.Round(Convert.ToDecimal(ThreeSided_Amt), 2, MidpointRounding.ToEven)).ToString();

                                                ////Regular Labour DayIncentive Calculate
                                                //DataTable dtIncentive = new DataTable();
                                                DataTable dtIncentive_Month = new DataTable();
                                                //if (EmpType == "7" || EmpType == "8" || EmpType == "9" || EmpType == "6" || EmpType == "4" || EmpType == "10" || EmpType == "11")
                                                //{
                                                //    Query = "";
                                                //    Query = Query + "Select Ccode,Lcode,WorkerDays,WorkerAmt from [" + SessionEpay + "]..WorkerIncentive_mst where Ccode='" + SessionCcode + "' ";
                                                //    Query = Query + "and Lcode='" + SessionLcode + "' And WorkerDays=" + EmployeeDays;
                                                //    dtIncentive = objdata.RptEmployeeMultipleDetails(Query);
                                                //    if (dtIncentive.Rows.Count != 0)
                                                //    {
                                                //        DayIncentive = dtIncentive.Rows[0]["WorkerAmt"].ToString();
                                                //    }
                                                //}
                                                Query = "";
                                                Query = Query + "Select Amt,WDays,HAllowed,OTDays,NFHDays,CalWDays,CalHAllowed,CalOTDays,CalNFHDays,NFHWorkDays,CalNFHWorkDays ";
                                                Query = Query + "from [" + SessionEpay + "]..HostelIncentive where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' order by Amt Desc ";
                                                dtIncentive_Month = objdata.RptEmployeeMultipleDetails(Query);

                                                //OT Hours Amt calculate    ....Tomorrow Continue...
                                                OTHoursAmtNew_Str = (Convert.ToDecimal(dt1.Rows[0]["BaseSalary"].ToString()) / Convert.ToDecimal(8)).ToString();
                                                OTHoursAmtNew_Str = (Convert.ToDecimal(OTHoursAmtNew_Str.ToString()) * Convert.ToDecimal(OTHoursNew_Str.ToString())).ToString();
                                                OTHoursAmtNew_Str = (Math.Round(Convert.ToDecimal(OTHoursAmtNew_Str), 2, MidpointRounding.ToEven)).ToString();

                                                Worker_OTDays_Get = "0";
                                                string OT_Amt_Calculate = "0";
                                                if (Employee_Grade_Wages_Type_Full_Name.ToString().ToUpper() == "Casual Worker".ToString().ToUpper() ||
                                                Employee_Grade_Wages_Type_Full_Name.ToString().ToUpper() == "Canteen Worker".ToString().ToUpper())
                                                {
                                                    if (Convert.ToDecimal(Staff_Work_Days) > 26)
                                                    {
                                                        Worker_OTDays_Get = (Convert.ToDecimal(Staff_Work_Days) - (Convert.ToDecimal(26))).ToString();
                                                        OT_Amt_Calculate = (Convert.ToDecimal(dt1.Rows[0]["BaseSalary"].ToString()) * Convert.ToDecimal(Worker_OTDays_Get)).ToString();
                                                        OT_Amt_Calculate = (Math.Round(Convert.ToDecimal(OT_Amt_Calculate), 2, MidpointRounding.ToEven)).ToString();

                                                        OTHoursAmtNew_Str = (Convert.ToDecimal(OTHoursAmtNew_Str) + Convert.ToDecimal(OT_Amt_Calculate)).ToString();
                                                        OTHoursAmtNew_Str = (Math.Round(Convert.ToDecimal(OTHoursAmtNew_Str), 2, MidpointRounding.ToEven)).ToString();

                                                    }
                                                }


                                                string ESI_Basic_Salary = "0.00";
                                                string query = "";
                                                Employee_ESI_IF = "0";
                                                Employeer_ESI_IF = "0";
                                                //ESI_Basic_Salary = PF_ESI_Salary_get;//(Convert.ToDecimal(BasicAndDA)).ToString();
                                                //ESI_Basic_Salary = PF_ESI_Emp_Work_Salary;
                                                //ESI_Basic_Salary = (Convert.ToDecimal(BasicAndDA) + Convert.ToDecimal(BasicHRA) + Convert.ToDecimal(ConvAllow) + Convert.ToDecimal(WashingAllow) + Convert.ToDecimal(Basic_Spl_Allowance) + Convert.ToDecimal(BasicRAI)).ToString();
                                                ESI_Basic_Salary = (Convert.ToDecimal(BasicAndDA)).ToString();
                                                if (Convert.ToDecimal(ESI_Basic_Salary) <= Convert.ToDecimal(21000))
                                                {
                                                    if (dteligible.Rows[0]["ElgibleESI"].ToString() == "1")
                                                    {
                                                        decimal ESI_val = (Convert.ToDecimal(ESI_Basic_Salary));
                                                        //if (Convert.ToDecimal(ESI_val) >= Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString()))
                                                        //{
                                                        //    ESI_val = Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString());
                                                        //}
                                                        //else
                                                        //{
                                                        //    ESI_val = (Convert.ToDecimal(ESI_Basic_Salary));
                                                        //}


                                                        //decimal ESI_val = (Convert.ToDecimal(BasicAndDA) + Convert.ToDecimal(BasicHRA));
                                                        ESI = ((ESI_val * Convert.ToDecimal(dtpf.Rows[0]["ESI_per"].ToString())) / 100).ToString();
                                                        ESI = (Math.Round(Convert.ToDecimal(ESI), 0, MidpointRounding.AwayFromZero)).ToString();
                                                        //ESI = (Math.Round(Convert.ToDecimal(ESI), 2, MidpointRounding.ToEven)).ToString();
                                                        //int myInt = (int)Math.Ceiling(Convert.ToDecimal(ESI));
                                                        //ESI = (myInt).ToString();

                                                        //string[] split_val = ESI.Split('.');
                                                        //string Ist = split_val[0].ToString();
                                                        //string IInd = split_val[1].ToString();

                                                        //if (Convert.ToInt32(IInd) > 0)
                                                        //{
                                                        //    ESI = (Convert.ToInt32(Ist) + 1).ToString();
                                                        //}
                                                        //else
                                                        //{
                                                        //    ESI = Ist;
                                                        //}

                                                        //Employeer ESI
                                                        EmployeerESI = ((ESI_val * Convert.ToDecimal(dtpf.Rows[0]["EmployeerESI"].ToString())) / 100).ToString();
                                                        //EmployeerESI = (Math.Round(Convert.ToDecimal(EmployeerESI), 2, MidpointRounding.ToEven)).ToString();
                                                        EmployeerESI = (Math.Round(Convert.ToDecimal(EmployeerESI), 0, MidpointRounding.AwayFromZero)).ToString();
                                                        //myInt = (int)Math.Ceiling(Convert.ToDecimal(EmployeerESI));
                                                        //EmployeerESI = (myInt).ToString();

                                                        Employee_ESI_IF = ESI;
                                                        Employeer_ESI_IF = EmployeerESI;


                                                    }
                                                    else
                                                    {
                                                        ESI = "0";
                                                        EmployeerESI = "0";
                                                    }
                                                }
                                                else
                                                {
                                                    ESI = "0";
                                                    EmployeerESI = "0";
                                                }
                                                stamp = "0";
                                                DataTable dt_OT = new DataTable();
                                                OTDays = "0";

                                                //Check Attendance Incentive
                                                Worker_Atten_Incentive = "0";
                                                DataTable DT_Attn = new DataTable();
                                                query2 = "select Eligible_Weaver,Eligible_AttnIncentive FROM employee_mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                                                query2 = query2 + " And ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' And (Eligible_Weaver='Yes' or Eligible_AttnIncentive='Yes')";
                                                DT_Attn = objdata.RptEmployeeMultipleDetails(query2);
                                                if (DT_Attn.Rows.Count !=0)
                                                {
                                                    if (DT_Attn.Rows[0]["Eligible_AttnIncentive"].ToString().ToUpper()=="Yes".ToString().ToUpper())
                                                    {
                                                        if (Convert.ToDecimal(Staff_Work_Days)==Convert.ToDecimal("24") || Convert.ToDecimal(Staff_Work_Days) == Convert.ToDecimal("24.5"))
                                                        {
                                                            Worker_Atten_Incentive = "360";
                                                        }
                                                        if (Convert.ToDecimal(Staff_Work_Days) >= Convert.ToDecimal("25"))
                                                        {
                                                            Worker_Atten_Incentive = "500";
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (DT_Attn.Rows[0]["Eligible_Weaver"].ToString().ToUpper() == "Yes".ToString().ToUpper())
                                                        {
                                                            if (Convert.ToDecimal(Staff_Work_Days) >= Convert.ToDecimal("24"))
                                                            {
                                                                Worker_Atten_Incentive = "500";
                                                            }
                                                        }
                                                    }
                                                }
                                                //Motivational_Incentive = "0";
                                                Motivational_Incentive = "0";
                                                if (Employee_Grade_Wages_Type_Full_Name.ToString().ToUpper()== "Permanent Workers".ToString().ToUpper())
                                                {
                                                    string Working_Days_Check = (Convert.ToDecimal(EmployeeDays) + Convert.ToDecimal(WH_Work_Days)).ToString();
                                                    if (Convert.ToDecimal(Working_Days_Check) >= Convert.ToDecimal(24)) { Motivational_Incentive = (Convert.ToDecimal(15) * Convert.ToDecimal(Working_Days_Check)).ToString(); }
                                                    if (Convert.ToDecimal(Working_Days_Check) >= Convert.ToDecimal(21) && 
                                                        Convert.ToDecimal(Working_Days_Check) <= Convert.ToDecimal(23.5)) { Motivational_Incentive = (Convert.ToDecimal(12) * Convert.ToDecimal(Working_Days_Check)).ToString(); }
                                                    if (Convert.ToDecimal(Working_Days_Check) <= Convert.ToDecimal(20.5)) { Motivational_Incentive = (Convert.ToDecimal(15) * Convert.ToDecimal(Working_Days_Check)).ToString(); }
                                                }
                                                //SPG_Allowance
                                                SPG_Allowance = "0";                                                
                                                query2 = "select Eligible_SPG,SPG_Amt FROM employee_mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                                                query2 = query2 + " And ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' And Eligible_SPG='Yes'";
                                                DT_Attn = objdata.RptEmployeeMultipleDetails(query2);
                                                if (DT_Attn.Rows.Count !=0)
                                                {
                                                    string Working_Days_Check = (Convert.ToDecimal(EmployeeDays) + Convert.ToDecimal(WH_Work_Days)).ToString();
                                                    string SPG_Amt_str = DT_Attn.Rows[0]["SPG_Amt"].ToString();
                                                    string OT_Per_hour_Amt = (Convert.ToDecimal(DT_Attn.Rows[0]["SPG_Amt"].ToString()) / Convert.ToDecimal(8)).ToString();
                                                    string Days_Amt = (Convert.ToDecimal(Working_Days_Check) * Convert.ToDecimal(SPG_Amt_str)).ToString();
                                                    string OT_Hours_Amt = (Convert.ToDecimal(OTHoursNew_Str) * Convert.ToDecimal(OT_Per_hour_Amt)).ToString();
                                                    SPG_Allowance = (Convert.ToDecimal(Days_Amt) + Convert.ToDecimal(OT_Hours_Amt)).ToString();
                                                    SPG_Allowance = (Math.Round(Convert.ToDecimal(SPG_Allowance), 2, MidpointRounding.ToEven)).ToString();
                                                }
                                                //Weaving_Allowance
                                                Weaving_Allowance = "0";
                                                query2 = "select Eligible_WeavingAllow,Weaving_Allow_Amt FROM employee_mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                                                query2 = query2 + " And ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' And Eligible_WeavingAllow='Yes'";
                                                DT_Attn = objdata.RptEmployeeMultipleDetails(query2);
                                                if (DT_Attn.Rows.Count != 0)
                                                {
                                                    string Working_Days_Check = (Convert.ToDecimal(EmployeeDays) + Convert.ToDecimal(WH_Work_Days)).ToString();
                                                    string Weaving_Amt_str = DT_Attn.Rows[0]["Weaving_Allow_Amt"].ToString();
                                                    string OT_Per_hour_Amt = (Convert.ToDecimal(DT_Attn.Rows[0]["Weaving_Allow_Amt"].ToString()) / Convert.ToDecimal(8)).ToString();
                                                    string Days_Amt = (Convert.ToDecimal(Working_Days_Check) * Convert.ToDecimal(Weaving_Amt_str)).ToString();
                                                    string OT_Hours_Amt = (Convert.ToDecimal(OTHoursNew_Str) * Convert.ToDecimal(OT_Per_hour_Amt)).ToString();
                                                    Weaving_Allowance = (Convert.ToDecimal(Days_Amt) + Convert.ToDecimal(OT_Hours_Amt)).ToString();
                                                    Weaving_Allowance = (Math.Round(Convert.ToDecimal(Weaving_Allowance), 2, MidpointRounding.ToEven)).ToString();
                                                }


                                                string Basic_Spilit_Sum = "0.00";
                                                Basic_Spilit_Sum = (Convert.ToDecimal(BasicAndDA) + Convert.ToDecimal(BasicHRA) + Convert.ToDecimal(ConvAllow) + Convert.ToDecimal(EduAllow) + Convert.ToDecimal(MediAllow) + Convert.ToDecimal(BasicRAI) + Convert.ToDecimal(WashingAllow)).ToString();
                                                Basic_Spilit_Sum = (Convert.ToDecimal(Basic_Spilit_Sum) + Convert.ToDecimal(Basic_Spl_Allowance) + Convert.ToDecimal(Basic_Uniform) + Convert.ToDecimal(Basic_Vehicle_Maintenance) + Convert.ToDecimal(Basic_Communication) + Convert.ToDecimal(Basic_Journ_Perid_Paper) + Convert.ToDecimal(Basic_Incentives)).ToString();
                                                TotalEarnings = (Convert.ToDecimal(Basic_Spilit_Sum) + Convert.ToDecimal(All1) + Convert.ToDecimal(All2) + Convert.ToDecimal(All3) + Convert.ToDecimal(Al4) + Convert.ToDecimal(OTDays) + Convert.ToDecimal(All5) + Convert.ToDecimal(DayIncentive) + Convert.ToDecimal(ThreeSided_Amt)).ToString();
                                                //TotalEarnings = (Convert.ToDecimal(TotalEarnings) + Convert.ToDecimal(OTHoursAmtNew_Str)).ToString();
                                                
                                                TotalEarnings = (Convert.ToDecimal(TotalEarnings) + Convert.ToDecimal(Arrear_Allow) + Convert.ToDecimal(Omitted_Wages_Allow) + Convert.ToDecimal(Refund_Allow) + Convert.ToDecimal(Shift_Allowance_Allow)).ToString();
                                                TotalEarnings = (Convert.ToDecimal(TotalEarnings) + Convert.ToDecimal(Worker_Atten_Incentive) + Convert.ToDecimal(Motivational_Incentive) + Convert.ToDecimal(SPG_Allowance) + Convert.ToDecimal(Weaving_Allowance)).ToString();
                                                TotalEarnings = (Convert.ToDecimal(TotalEarnings) + Convert.ToDecimal(Maual_OT_Wages_Amt)).ToString();
                                                TotalEarnings = (Math.Round(Convert.ToDecimal(TotalEarnings), 2, MidpointRounding.ToEven)).ToString();
                                                //TotalEarnings = (Math.Round(Convert.ToDecimal(TotalEarnings), 0, MidpointRounding.ToEven)).ToString();

                                                //below 22 Days Deduction Check tomorrow start                                            
                                                DataTable DT_Below = new DataTable();
                                                ded3 = "0";
                                                //if (EmpType == "7" || EmpType == "8" || EmpType == "9" || EmpType == "6" || EmpType == "4")
                                                //{
                                                //    //Check DOJ Current Month
                                                //    string query_doj = "";
                                                //    bool DOJ_Check_True_or_False = false;
                                                //    DataTable DT_Q_DOJ = new DataTable();
                                                //    query_doj = "Select * from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And EmpNo='" + EmpNo + "'";
                                                //    query_doj = query_doj + " And DATENAME(MM,DOJ)='" + ddlMonth.Text + "' And YEAR(DOJ)='" + Leave_Credit_Year + "'";
                                                //    DT_Q_DOJ = objdata.RptEmployeeMultipleDetails(query_doj);
                                                //    if (DT_Q_DOJ.Rows.Count != 0)
                                                //    {
                                                //        DOJ_Check_True_or_False = true;
                                                //    }
                                                //    else
                                                //    {
                                                //        DOJ_Check_True_or_False = false;
                                                //    }
                                                //    if (DOJ_Check_True_or_False == false)
                                                //    {
                                                //        Query = "Select * from [PREMIER_ERP]..CivilIncentive where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
                                                //        Query = Query + " And cast(ElbDays as decimal(18,2)) > " + EmployeeDays;
                                                //        DT_Below = objdata.RptEmployeeMultipleDetails(Query);
                                                //        if (DT_Below.Rows.Count != 0)
                                                //        {
                                                //            ded3 = (Convert.ToDecimal(DT_Below.Rows[0]["Amt"].ToString()) * Convert.ToDecimal(EmployeeDays)).ToString();
                                                //        }
                                                //    }
                                                //    else
                                                //    {
                                                //        ded3 = "0";
                                                //    }
                                                //}
                                                //TotalDeductions = (Convert.ToDecimal(PFS) + Convert.ToDecimal(ESI) + Convert.ToDecimal(Advance) + Convert.ToDecimal(stamp) + Convert.ToDecimal(Ded1) + Convert.ToDecimal(ded2) + Convert.ToDecimal(ded3) + Convert.ToDecimal(ded4) + Convert.ToDecimal(ded5) + Convert.ToDecimal(DedOthers1) + Convert.ToDecimal(DedOthers2)).ToString();
                                                //TotalDeductions = (Convert.ToDecimal(TotalDeductions) + Convert.ToDecimal(Misc) + Convert.ToDecimal(M_Ded1) + Convert.ToDecimal(M_Ded2) + Convert.ToDecimal(M_Ded3)).ToString();
                                                //TotalDeductions = (Convert.ToDecimal(TotalDeductions) + Convert.ToDecimal(Misc) + Convert.ToDecimal(M_Ded1) + Convert.ToDecimal(M_Ded2) + Convert.ToDecimal(M_Ded3)).ToString();

                                                //Get Automatic Deduction Start                                                
                                                DataTable M_Ded_DT = new DataTable();
                                                string Elg_Temple = "No";
                                                string Temple_Ded_Amt = "0";
                                                string Elg_Education = "No";
                                                string Education_Ded_Amt = "0";
                                                string Emp_Grade_Str = "";

                                                //Monthly Advance
                                                query = "select isnull(Sum(AdvanceAmt),0) as Monthly_Adv_Amt from MonthlyAdvance where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
                                                query = query + " And ExistNo='" + dt.Rows[i]["ExistingCode"].ToString() + "' And Status='1'";
                                                query = query + " And Convert(date,DeductionDate,103) >= Convert(date,'" + txtFromDate.Text + "',103) And Convert(date,DeductionDate,103) <= Convert(date,'" + txtToDate.Text + "',103)";
                                                M_Ded_DT = objdata.RptEmployeeMultipleDetails(query);
                                                if (M_Ded_DT.Rows.Count != 0)
                                                {
                                                    Monthly_Advance = M_Ded_DT.Rows[0]["Monthly_Adv_Amt"].ToString();
                                                }
                                                //P_Tax Amt
                                                P_Tax_Str = "0";
                                                if (Employee_Grade_Wages_Type_Full_Name.ToString().ToUpper() == "Foreman".ToString().ToUpper() ||                                                    
                                                    Employee_Grade_Wages_Type_Full_Name.ToString().ToUpper() == "Permanent Workers".ToString().ToUpper() ||
                                                    Employee_Grade_Wages_Type_Full_Name.ToString().ToUpper() == "STAFF".ToString().ToUpper() ||
                                                    Employee_Grade_Wages_Type_Full_Name.ToString().ToUpper() == "Manager".ToString().ToUpper())
                                                {
                                                    string P_Tax_Fixed_Amt = (Convert.ToDecimal(dt1.Rows[0]["BaseSalary"].ToString()) * Convert.ToDecimal(26)).ToString();
                                                    P_Tax_Fixed_Amt = (Convert.ToDecimal(P_Tax_Fixed_Amt) * Convert.ToDecimal(60)).ToString();
                                                    P_Tax_Fixed_Amt = (Convert.ToDecimal(P_Tax_Fixed_Amt) / Convert.ToDecimal(100)).ToString();
                                                    P_Tax_Fixed_Amt = (Convert.ToDecimal(P_Tax_Fixed_Amt) * Convert.ToDecimal(6)).ToString();
                                                    P_Tax_Fixed_Amt = (Math.Round(Convert.ToDecimal(TotalDeductions), 0, MidpointRounding.ToEven)).ToString();
                                                    query = "SELECT isnull(PTaxAmt,0) as P_Tax_Amt FROM PTax WHERE Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
                                                    query = query + " And GradeType='" + Employee_Grade_Wages_Type_Full_Name + "'";
                                                    query = query + " And " + (Convert.ToDecimal(P_Tax_Fixed_Amt) + Convert.ToDecimal(0)).ToString() + " BETWEEN FromAmt AND ToAmt";
                                                    M_Ded_DT = objdata.RptEmployeeMultipleDetails(query);
                                                    if (M_Ded_DT.Rows.Count != 0)
                                                    {
                                                        P_Tax_Str = M_Ded_DT.Rows[0]["P_Tax_Amt"].ToString();
                                                    }
                                                }
                                                if (Employee_Grade_Wages_Type_Full_Name.ToString().ToUpper() == "Women Worker".ToString().ToUpper())
                                                {
                                                    P_Tax_Str = "21";
                                                }
                                                //VPF Amount
                                                query = "Select isnull((case when isnull(VPF_Type,0)='2' then cast(((" + BasicAndDA + " * VPF)/100) as decimal(18,2)) else isnull(VPF,0) end),0) as VPF_Amount";
                                                query = query + " from Employee_Mst where Compcode = '" + SessionCcode + "' And LocCode = '" + SessionLcode + "' And ExistingCode = '" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                                                M_Ded_DT = objdata.RptEmployeeMultipleDetails(query);
                                                if (M_Ded_DT.Rows.Count != 0)
                                                {
                                                    EMP_VPF = M_Ded_DT.Rows[0]["VPF_Amount"].ToString();
                                                }
                                                //EMP_LIC_Amt
                                                query = "Select isnull(LIC,'0') as LIC_Amount,Eligible_Temple,Eligible_Education,Wages";
                                                query = query + " from Employee_Mst where Compcode = '" + SessionCcode + "' And LocCode = '" + SessionLcode + "' And ExistingCode = '" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                                                M_Ded_DT = objdata.RptEmployeeMultipleDetails(query);
                                                if (M_Ded_DT.Rows.Count != 0)
                                                {
                                                    EMP_LIC_Amt = M_Ded_DT.Rows[0]["LIC_Amount"].ToString();
                                                    Elg_Temple = M_Ded_DT.Rows[0]["Eligible_Temple"].ToString();
                                                    Elg_Education = M_Ded_DT.Rows[0]["Eligible_Education"].ToString();
                                                    Emp_Grade_Str = M_Ded_DT.Rows[0]["Wages"].ToString();

                                                }

                                                //Temple Deduction 
                                                Temple_Ded_Amt = "0";
                                                if (Elg_Temple.ToString().ToUpper() == "Yes".ToString().ToUpper())
                                                {
                                                    query = "Select TempleAmt from MstDeduction_Other where Ccode='" + SessionCcode + "' and Lcode ='" + SessionLcode + "'";
                                                    M_Ded_DT = objdata.RptEmployeeMultipleDetails(query);
                                                    if (M_Ded_DT.Rows.Count != 0)
                                                    {
                                                        Temple_Ded_Amt = M_Ded_DT.Rows[0]["TempleAmt"].ToString();
                                                    }
                                                }
                                                //Education Deduction 
                                                Education_Ded_Amt = "0";
                                                if (Elg_Education.ToString().ToUpper() == "Yes".ToString().ToUpper())
                                                {
                                                    query = "Select EducationAmt from MstDeduction_Other where Ccode='" + SessionCcode + "' and Lcode ='" + SessionLcode + "'";
                                                    M_Ded_DT = objdata.RptEmployeeMultipleDetails(query);
                                                    if (M_Ded_DT.Rows.Count != 0)
                                                    {
                                                        Education_Ded_Amt = M_Ded_DT.Rows[0]["EducationAmt"].ToString();
                                                    }
                                                }
                                                Amenties = "0";//dt.Rows[i]["Amenties"].ToString();
                                                if (Employee_Grade_Wages_Type_Full_Name.ToString().ToUpper() == "Women Worker".ToString().ToUpper())
                                                {
                                                    query = "Select AmenitiesAmt from MstDeduction_Other where Ccode='" + SessionCcode + "' and Lcode ='" + SessionLcode + "'";
                                                    M_Ded_DT = objdata.RptEmployeeMultipleDetails(query);
                                                    if (M_Ded_DT.Rows.Count != 0)
                                                    {
                                                        Amenties = M_Ded_DT.Rows[0]["AmenitiesAmt"].ToString();
                                                    }
                                                }
                                                //Canteen Automatic Deduction 
                                                Canteen_Deduction_Auto = "0";
                                                if (Employee_Grade_Wages_Type_Full_Name.ToString().ToUpper() == "Women Worker".ToString().ToUpper())
                                                {
                                                    string Total_Paid_Days = (Convert.ToDecimal(EmployeeDays) + Convert.ToDecimal(NFh) + Convert.ToDecimal(WH_Work_Days) + Convert.ToDecimal(LWW_Days)).ToString();
                                                    query = "Select CanteenAmt from MstCanteenAmtDet where CompCode='" + SessionCcode + "' and LocCode ='" + SessionLcode + "'";
                                                    M_Ded_DT = objdata.RptEmployeeMultipleDetails(query);
                                                    if (M_Ded_DT.Rows.Count != 0)
                                                    {
                                                        Canteen_Deduction_Auto = M_Ded_DT.Rows[0]["CanteenAmt"].ToString();
                                                        Canteen_Deduction_Auto = (Convert.ToDecimal(Canteen_Deduction_Auto) * Convert.ToDecimal(Total_Paid_Days)).ToString();
                                                        Canteen_Deduction_Auto = (Math.Round(Convert.ToDecimal(Canteen_Deduction_Auto), 2, MidpointRounding.ToEven)).ToString();
                                                    }
                                                }
                                                //Get Automatic Deduction End

                                                //Get Mothly Upload Manual Deduction Start
                                                HRD = "0"; //dt.Rows[i]["HRD"].ToString();
                                                Gas_Fire_Wood = dt.Rows[i]["Gas_Fire_Wood"].ToString();
                                                MessDeduction = dt.Rows[i]["Mess_Deduction"].ToString();
                                                Guest_House = dt.Rows[i]["Guest_House"].ToString();
                                                CL_Food_Ded1 = dt.Rows[i]["CL_Food_Ded1"].ToString();
                                                CL_Food_Ded_2 = dt.Rows[i]["CL_Food_Ded_2"].ToString();
                                                CL_Food_Ded_3 = dt.Rows[i]["CL_Food_Ded_3"].ToString();
                                                CL_Food_Ded_4 = dt.Rows[i]["CL_Food_Ded_4"].ToString();
                                                Tea_at_Pay_Time = dt.Rows[i]["Tea_at_Pay_Time"].ToString();
                                                Agent_Advance = dt.Rows[i]["Agent_Advance"].ToString();
                                                Donation = dt.Rows[i]["Donation"].ToString();
                                                Medical_Treatment = dt.Rows[i]["Medical_Treatment"].ToString();
                                                Mask = dt.Rows[i]["Mask_Shoe"].ToString();
                                                Staff_Club = dt.Rows[i]["Staff_Club"].ToString();
                                                Women_Worker_Club = dt.Rows[i]["Women_Worker_Club"].ToString();
                                                Marriage_Deduction = dt.Rows[i]["Marriage_Deduction"].ToString();
                                                Fine = dt.Rows[i]["Fine"].ToString();
                                                Vechicle_Recovery = dt.Rows[i]["Vechicle_Recovery"].ToString();
                                                Transport_Advance = dt.Rows[i]["Transport_Advance"].ToString();
                                                AadharCard_Correction = dt.Rows[i]["Aadhar_Card_Photo"].ToString();
                                                Star_health_Insurance = dt.Rows[i]["Health_Insurance"].ToString();
                                                Ayah_Deduction = dt.Rows[i]["Ayah_Deduction"].ToString();
                                                DRF = dt.Rows[i]["DRF"].ToString();
                                                Uniform = dt.Rows[i]["Uniform"].ToString();
                                                Electricity = dt.Rows[i]["Electricity"].ToString();
                                                LWF = dt.Rows[i]["LWF"].ToString();
                                                Cloth_Sales = dt.Rows[i]["Cloth_Sales"].ToString();
                                                Other_Deduction = dt.Rows[i]["Other_Deduction"].ToString();
                                                Petti_Shop_Deduction = dt.Rows[i]["Petti_Shop_Deduction"].ToString();
                                                Snacks_Deduction = dt.Rows[i]["Snacks_Deduction"].ToString();
                                                Staff_Welfare_Fund = dt.Rows[i]["Staff_Welfare_Fund"].ToString();
                                                Excess_LOP_Deduction = dt.Rows[i]["Excess_LOP_Deduction"].ToString();
                                                Notice_Pay_Recorvery = dt.Rows[i]["Notice_Pay_Recorvery"].ToString();
                                                Income_Tax_Ded = dt.Rows[i]["Income_Tax"].ToString();
                                                Temple_Deduction = Temple_Ded_Amt;//dt.Rows[i]["Temple_Deduction"].ToString();
                                                Educational_Deduction = Education_Ded_Amt;//dt.Rows[i]["Educational_Deduction"].ToString();

                                                //Get Mothly Upload Manual Deduction End

                                                IncomTax = P_Tax_Str;
                                                MedicalReiburse = Medical_Treatment;
                                                Ded1 = HRD;
                                                ded2 = Tea_at_Pay_Time;
                                                ded3 = CL_Food_Ded1;
                                                ded4 = CL_Food_Ded_2;
                                                ded5 = Donation;
                                                //MessDeduction = Food_Expenses;
                                                HostelDeduction = Guest_House;
                                                stamp = Mask;
                                                Union = Fine;
                                                DedOthers1 = Staff_Club;
                                                DedOthers2 = Vechicle_Recovery;
                                                M_Ded1 = Transport_Advance;
                                                M_Ded2 = AadharCard_Correction;
                                                M_Ded3 = Star_health_Insurance;

                                                //Gas_Fire_Wood[varchar](50) NULL,
                                                //CL_Food_Ded_3[varchar](50) NULL,
                                                //CL_Food_Ded_4[varchar](50) NULL,
                                                //Agent_Advance[varchar](50) NULL,
                                                //Women_Worker_Club[varchar](50) NULL,
                                                //Marriage_Deduction[varchar](50) NULL,
                                                //Petti_Shop_Deduction[varchar](50) NULL,
                                                //Snacks_Deduction[varchar](50) NULL,
                                                //Staff_Welfare_Fund[varchar](50) NULL,
                                                //Excess_LOP_Deduction[varchar](50) NULL,
                                                //Notice_Pay_Recorvery[varchar](50) NULL,



                                                TotalDeductions = (Convert.ToDecimal(PFS) + Convert.ToDecimal(ESI) + Convert.ToDecimal(Advance) + Convert.ToDecimal(stamp) + Convert.ToDecimal(Ded1)).ToString();
                                                TotalDeductions = (Convert.ToDecimal(TotalDeductions) + Convert.ToDecimal(ded2) + Convert.ToDecimal(ded3) + Convert.ToDecimal(ded4) + Convert.ToDecimal(ded5)).ToString();
                                                TotalDeductions = (Convert.ToDecimal(TotalDeductions) + Convert.ToDecimal(DedOthers1) + Convert.ToDecimal(DedOthers2)).ToString();
                                                TotalDeductions = (Convert.ToDecimal(TotalDeductions) + Convert.ToDecimal(IncomTax) + Convert.ToDecimal(MedicalReiburse) + Convert.ToDecimal(MessDeduction)).ToString();
                                                TotalDeductions = (Convert.ToDecimal(TotalDeductions) + Convert.ToDecimal(HostelDeduction) + Convert.ToDecimal(Union)).ToString();
                                                TotalDeductions = (Convert.ToDecimal(TotalDeductions) + Convert.ToDecimal(EMP_VPF) + Convert.ToDecimal(M_Ded1) + Convert.ToDecimal(M_Ded2) + Convert.ToDecimal(M_Ded3)).ToString();
                                                TotalDeductions = (Convert.ToDecimal(TotalDeductions) + Convert.ToDecimal(Medical_Treatment) + Convert.ToDecimal(Ayah_Deduction) + Convert.ToDecimal(DRF) + Convert.ToDecimal(Uniform)).ToString();
                                                TotalDeductions = (Convert.ToDecimal(TotalDeductions) + Convert.ToDecimal(Electricity) + Convert.ToDecimal(LWF) + Convert.ToDecimal(Cloth_Sales) + Convert.ToDecimal(Amenties)).ToString();
                                                TotalDeductions = (Convert.ToDecimal(TotalDeductions) + Convert.ToDecimal(Other_Deduction) + Convert.ToDecimal(Temple_Deduction) + Convert.ToDecimal(Educational_Deduction) + Convert.ToDecimal(Monthly_Advance)).ToString();
                                                TotalDeductions = (Convert.ToDecimal(TotalDeductions) + Convert.ToDecimal(Gas_Fire_Wood) + Convert.ToDecimal(CL_Food_Ded_3) + Convert.ToDecimal(CL_Food_Ded_4) + Convert.ToDecimal(Agent_Advance)).ToString();
                                                TotalDeductions = (Convert.ToDecimal(TotalDeductions) + Convert.ToDecimal(Women_Worker_Club) + Convert.ToDecimal(Marriage_Deduction) + Convert.ToDecimal(Petti_Shop_Deduction) + Convert.ToDecimal(Snacks_Deduction)).ToString();
                                                TotalDeductions = (Convert.ToDecimal(TotalDeductions) + Convert.ToDecimal(Staff_Welfare_Fund) + Convert.ToDecimal(Excess_LOP_Deduction) + Convert.ToDecimal(Petti_Shop_Deduction) + Convert.ToDecimal(Notice_Pay_Recorvery)).ToString();
                                                TotalDeductions = (Convert.ToDecimal(TotalDeductions) + Convert.ToDecimal(Income_Tax_Ded) + Convert.ToDecimal(EMP_LIC_Amt) + Convert.ToDecimal(Canteen_Deduction_Auto)).ToString();

                                                TotalDeductions = (Math.Round(Convert.ToDecimal(TotalDeductions), 2, MidpointRounding.ToEven)).ToString();
                                                Total_Deduction_IF = TotalDeductions;


                                                TDSAmt = Convert.ToDecimal(M_Ded3).ToString();

                                                string SSQL = "";
                                                DataTable dtTDS = new DataTable();




                                                NetPay = (Convert.ToDecimal(TotalEarnings) - Convert.ToDecimal(TotalDeductions)).ToString();
                                                NetPay = (Math.Round(Convert.ToDecimal(NetPay), 0, MidpointRounding.AwayFromZero)).ToString();
                                                if (Convert.ToDecimal(NetPay) < 0)
                                                {
                                                    NetPay = "0";
                                                }
                                                if (SalarythroughType == "2")
                                                {
                                                    RoundOffNetPay = NetPay;
                                                    RoundOffNetPay_IF = NetPay;
                                                }
                                                else
                                                {
                                                    RoundOffNetPay = NetPay;
                                                    RoundOffNetPay_IF = NetPay;
                                                    //double d1 = Convert.ToDouble(NetPay.ToString());
                                                    //int rounded1 = ((int)((d1 + 5) / 10)) * 10;  // Output is 20
                                                    //RoundOffNetPay = rounded1.ToString();
                                                }
                                                RoundOffNetPay_IF = RoundOffNetPay;


                                                Words = NumerictoNumber(Convert.ToInt32(RoundOffNetPay), isUK).ToString() + " " + "Only";

                                            }
                                        }
                                    }

                                    if (!ErrVerify)
                                    {
                                        string pfEligible = "";
                                        Query = "";
                                        Query = Query + "Select Eligible_PF from Employee_Mst where EmpNo='" + EmpNo + "' and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                                        dt_Others = objdata.RptEmployeeMultipleDetails(Query);
                                        if (dt_Others.Rows.Count > 0) { pfEligible = dt_Others.Rows[0]["Eligible_PF"].ToString(); }
                                        //pfEligible = objdata.PF_Eligible_Salary(EmpNo, SessionCcode, SessionLcode);
                                        DateTime MyDate = new DateTime();
                                        objSal.TotalWorkingDays = Work;
                                        objSal.NFh = NFh;
                                        objSal.Lcode = SessionLcode;
                                        objSal.Ccode = SessionCcode;
                                        objSal.ApplyLeaveDays = lopdays;
                                        objSal.GrossEarnings = TotalEarnings;
                                        objSal.TotalDeduction = TotalDeductions;
                                        objSal.NetPay = NetPay;
                                        objSal.RoundOffNetPay = RoundOffNetPay;
                                        objSal.Words = Words;
                                        objSal.AvailableDays = EmployeeDays;
                                        objSal.SalaryDate = txtTransDate.Text;
                                        objSal.work = EmployeeDays;
                                        objSal.weekoff = WeekOff;
                                        objSal.CL = cl;
                                        objSal.FixedBase = basic;
                                        objSal.FixedFDA = "0.00";
                                        objSal.FixedFRA = "0.00";
                                        objSal.HomeTown = "0.00";
                                        objSal.HalfNightAmt = HalfNight_Amt;
                                        objSal.FullNightAmt = FullNight_Amt;
                                        objSal.ThreesidedAmt = ThreeSided_Amt;
                                        objSal.SpinningAmt = SpinningAmt;
                                        objSal.DayIncentive = DayIncentive;
                                        MyDate = DateTime.ParseExact(objSal.SalaryDate, "dd/MM/yyyy", null);
                                        //if (EmpType == "1")
                                        //{
                                        objSal.BasicAndDA = basic;
                                        objSal.HRA = "0";
                                        objSal.FDA = "0";
                                        objSal.VDA = "0";
                                        objSal.OT = "0";
                                        objSal.Allowances1 = All1;
                                        objSal.Allowances2 = All2;
                                        objSal.Allowances3 = All3;
                                        objSal.Allowances4 = Al4;
                                        objSal.Allowances5 = All5;
                                        objSal.Deduction1 = Ded1;
                                        objSal.Deduction2 = ded2;
                                        objSal.Deduction3 = ded3;
                                        objSal.Deduction4 = ded4;
                                        objSal.Deduction5 = ded5;
                                        objSal.ProvidentFund = PFS;
                                        objSal.ESI = ESI;
                                        objSal.Stamp = "0";
                                        objSal.Advance = Advance;
                                        objSal.LossofPay = lop;
                                        objSal.OT = OTDays;
                                        objSal.LOPDays = lopdays;

                                        //Basic Spilit Det
                                        objSal.BasicDA = BasicAndDA;
                                        objSal.Basic_HRA = BasicHRA;
                                        objSal.Conv_Allow = ConvAllow;
                                        objSal.Edu_Allow = EduAllow;
                                        objSal.Medi_Allow = MediAllow;
                                        objSal.Basic_RAI = BasicRAI;
                                        objSal.Washing_Allow = WashingAllow;

                                        objSal.Basic_Spl_Allowance = Basic_Spl_Allowance;
                                        objSal.Basic_Uniform = Basic_Uniform;
                                        objSal.Basic_Vehicle_Maintenance = Basic_Vehicle_Maintenance;
                                        objSal.Basic_Communication = Basic_Communication;
                                        objSal.Basic_Journ_Perid_Paper = Basic_Journ_Perid_Paper;
                                        objSal.Basic_Incentives = Basic_Incentives;
                                        objSal.Basic_Incentive_Text = Basic_Incentive_Text;

                                        if (pfEligible == "1")
                                        {
                                            objSal.PfSalary = PFS;
                                            objSal.Emp_PF = PFS;
                                        }
                                        else
                                        {
                                            objSal.PfSalary = "0.00";
                                            objSal.Emp_PF = "0.00";
                                        }

                                        objSal.EmpTDS = TDSAmt;

                                        //Sub-Staff OT Hours Set
                                        objSal.OTHoursAmt = OTHoursAmtNew_Str;
                                        objSal.OTHoursNew = OTHoursNew_Str;
                                        objSal.Leave_Credit_Check = Leaver_Credit_Status;

                                        objSal.Fixed_Work_Days = Fixed_Work_Days;
                                        objSal.WH_Work_Days = WH_Work_Days;

                                        //Deduction Others
                                        objSal.Ded_Others1 = DedOthers1;
                                        objSal.Ded_Others2 = DedOthers2;

                                        //Employeer PF And ESI
                                        objSal.EmployeerPFone = EmployeerPFOne;
                                        objSal.EmployeerPFTwo = EmployeerPFTwo;
                                        objSal.EmployeerESI = EmployeerESI;

                                        objSal.Leave_Credit_Days = Leave_Credit_Days_Month;
                                        objSal.Leave_Credit_Add = Leave_Credit_Add_Minus;
                                        objSal.Leave_Credit_Type = Leave_Credit_Type;

                                        //PassFlag = true;

                                        //Check Salary Conformation
                                        DataTable Sal_Confm_DT = new DataTable();
                                        string Sal_Conform_qry = "Select * from SalaryDetails where EmpNo='" + EmpNo + "' and " +
                                                     "Month='" + ddlMonth.Text + "' and FinancialYear='" + ddlFinYear.SelectedValue + "' and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'" +
                                                     " and convert(datetime,FromDate,105) = convert(datetime,'" + txtFromDate.Text + "',105)" +
                                                     " and convert(datetime, ToDate, 105) = convert(datetime, '" + txtToDate.Text + "', 105) And Salary_Conform='1'";
                                        Sal_Confm_DT = objdata.RptEmployeeMultipleDetails(Sal_Conform_qry);
                                        if (Sal_Confm_DT.Rows.Count == 0)
                                        {
                                            PassFlag = true;
                                        }
                                        else
                                        {
                                            PassFlag = false;
                                        }

                                    }
                                    if (PassFlag == true)
                                    {
                                        if (Updateval == "0")
                                        {
                                            string Del2 = "Delete from SalaryDetails where EmpNo='" + EmpNo + "' and " +
                                                     "Month='" + ddlMonth.Text + "' and FinancialYear='" + ddlFinYear.SelectedValue + "' and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'" +
                                                     " and convert(datetime,FromDate,105) = convert(datetime,'" + txtFromDate.Text + "',105) and convert(datetime, ToDate, 105) = convert(datetime, '" + txtToDate.Text + "', 105)";
                                            //cn.Open();
                                            SqlCommand cmd_verify3 = new SqlCommand(Del2, cn);
                                            cmd_verify3.ExecuteNonQuery();
                                        }
                                        else if (Updateval == "1")
                                        {
                                            string Del = "Delete from SalaryDetails where EmpNo='" + EmpNo + "' and " +
                                                     "Month='" + ddlMonth.Text + "' and FinancialYear='" + ddlFinYear.SelectedValue + "' and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'" +
                                                     " and convert(datetime,FromDate,105) = convert(datetime,'" + txtFromDate.Text + "',105) and convert(datetime, ToDate, 105) = convert(datetime, '" + txtToDate.Text + "', 105)";
                                            //cn.Open();
                                            SqlCommand cmd_verify1 = new SqlCommand(Del, cn);
                                            cmd_verify1.ExecuteNonQuery();
                                            MyDate = DateTime.ParseExact(objSal.SalaryDate, "dd/MM/yyyy", null);

                                            TempDate = Convert.ToDateTime(txtTransDate.Text).AddMonths(0).ToShortDateString();
                                            TransDate = DateTime.ParseExact(TempDate, "dd/MM/yyyy", null);

                                            //Get Basic Salary for Salary Master
                                            objSal.BasicforSM = Basic_For_SM;

                                            //if (EmpType == "5")
                                            //{
                                            //    BasicAndDA = basic;
                                            //}

                                            Query = "";
                                            Query = Query = "Insert into SalaryDetails(EmpNo,MachineNo,ExisistingCode,FromBankACNo,FromBankName,FromBranch,";
                                            Query = Query + "ToBankACNo,ToBankName,ToBranch,Cash,Totalworkingdays,BasicandDA,ProvidentFund,HRA,ESI,Conveyance,ProfessionalTax,";
                                            Query = Query + "CCA,IncomeTax,GrossEarnings,SalaryAdvanceTrans,MedicalReimburse,PerIncentive,Allowances1,Allowances2,Allowances3,Allowances4,Allowances5,";
                                            Query = Query + "Deduction1,Deduction2,Deduction3,Deduction4,Deduction5,Messdeduction,Hosteldeduction,LossPay,";
                                            Query = Query + "TotalDeductions,TotalPay,NetPay,SalaryDate,Month,Year,FinancialYear,LeaveDays,LOPDays,TransDate,Ccode, Lcode,";
                                            Query = Query + "OverTime,NFh,FDA,VDA,Advance,Stamp,Unioncg,PfSalary,Words,WorkedDays,Process_Mode,Weekoff,CL,Fbasic,FFDA,FHRA,";
                                            Query = Query + "Emp_PF, FromDate, ToDate, HomeDays,HalfNightAmt,FullNightAmt,SpinningAmt,DayIncentive,ThreesidedAmt,SalaryThrough,";
                                            Query = Query + "Wagestype,Basic_SM,BasicAndDANew,BasicHRA,ConvAllow,EduAllow,MediAllow,BasicRAI,WashingAllow,RoundOffNetPay,";
                                            Query = Query + "OTHoursNew,OTHoursAmtNew,Leave_Credit_Use,Fixed_Work_Days,WH_Work_Days,DedOthers1,DedOthers2,";
                                            Query = Query + "EmployeerPFone,EmployeerPFTwo,EmployeerESI,Leave_Credit_Days,Leave_Credit_Add,Leave_Credit_Type,";
                                            Query = Query + "Basic_Spl_Allowance,Basic_Uniform,Basic_Vehicle_Maintenance,Basic_Communication,Basic_Journ_Perid_Paper,";
                                            Query = Query + " Basic_Incentives,Basic_Incentive_Text,Employeer_ESI_IF,Employee_ESI_IF,Total_Deduction_IF,";
                                            Query = Query + "RoundOffNetPay_IF,Transport_Char_Regular,Misc,M_Ded1,M_Ded2,M_Ded3,TDSAmt,Emp_PF_Goverment,Employeer_PF1_Goverment,Employeer_PF2_Goverment,FixBaseSal,";
                                            Query = Query + "FixDA,FixHRA,FixAllow,FixOtherAllow,FixWA,EMP_VPF,Medical_Treatment,Ayah_Deduction,DRF,Uniform,Electricity,LWF,Cloth_Sales,Amenties,Other_Deduction,";
                                            Query = Query + "Temple_Deduction,Educational_Deduction,Monthly_Advance,LIC_Ded,Gas_Fire_Wood,CL_Food_Ded_3,CL_Food_Ded_4,Agent_Advance,Women_Worker_Club,Marriage_Deduction,";
                                            Query = Query + "Petti_Shop_Deduction,Snacks_Deduction,Staff_Welfare_Fund,Excess_LOP_Deduction,Notice_Pay_Recorvery,Staff_Outside_HRA,Income_Tax,Canteen_Auto,Perform_Inc,";
                                            Query = Query + "Work_Attn_Inc,Motivational_Incentive,SPG_Allowance,Weaving_Allowance,Arrear,Omitted_Wages,Refund,Shift_Allowance,Worker_OT_Days,OT_Wages_Manual)";
                                            Query = Query + "Values('" + EmpNo + "','" + EmpNo + "','" + ExistNo + "','" + FromBankACno + "','" + FromBankName + "','" + FromBranch + "','" + FromBankACno + "',";
                                            Query = Query + "'" + FromBankName + "','" + FromBranch + "','" + Cash + "','" + Work + "','" + basic + "','" + PFS + "','0','" + ESI + "','" + ConvAllow + "','" + ProvisionalTax + "','" + CCA + "',";
                                            Query = Query + "'" + IncomTax + "','" + TotalEarnings + "','" + SalaryAdvanceTrans + "','" + MedicalReiburse + "','" + PerIncentive + "','" + All1 + "','" + All2 + "','" + All3 + "','" + Al4 + "','" + All5 + "',";
                                            Query = Query + "'" + Ded1 + "','" + ded2 + "','" + ded3 + "','" + ded4 + "','" + ded5 + "','" + MessDeduction + "','" + HostelDeduction + "','" + lop + "','" + TotalDeductions + "','" + Totalpay + "','" + NetPay + "',";
                                            Query = Query + "convert(datetime,'" + MyDate + "',105),'" + ddlMonth.Text + "','" + Year + "','" + ddlFinYear.SelectedValue + "','" + lopdays + "','" + lopdays + "',Convert(Datetime,'" + TransDate + "',105),'" + SessionCcode + "','" + SessionLcode + "','0','" + NFh + "',";
                                            Query = Query + "'0','0','" + Advance + "','" + stamp + "','" + Union + "','" + PFS + "','" + Words + "','" + EmployeeDays + "','0','" + WeekOff + "','" + cl + "','" + basic + "','0.0','0.0','" + PFS + "',";
                                            Query = Query + "Convert(Datetime,'" + MyDate1 + "',105),Convert(Datetime,'" + MyDate2 + "',105),'0.0','" + HalfNight_Amt + "','" + FullNight_Amt + "','" + SpinningAmt + "',";
                                            Query = Query + "'" + DayIncentive + "','" + ThreeSided_Amt + "','" + SalarythroughType + "','" + Get_Wagestype + "','" + Basic_For_SM + "','" + BasicAndDA + "','" + BasicHRA + "','" + ConvAllow + "',";
                                            Query = Query + "'" + EduAllow + "','" + MediAllow + "','" + BasicRAI + "','" + WashingAllow + "','" + RoundOffNetPay + "','" + OTHoursNew_Str + "','" + OTHoursAmtNew_Str + "','" + Leaver_Credit_Status + "',";
                                            Query = Query + "'" + Fixed_Work_Days + "','" + WH_Work_Days + "','" + DedOthers1 + "','" + DedOthers2 + "','" + EmployeerPFOne + "','" + EmployeerPFTwo + "',";
                                            Query = Query + "'" + EmployeerESI + "','" + Leave_Credit_Days_Month + "','" + Leave_Credit_Add_Minus + "','" + Leave_Credit_Type + "',";
                                            Query = Query + "'" + Basic_Spl_Allowance + "','" + Basic_Uniform + "','" + Basic_Vehicle_Maintenance + "','" + Basic_Communication + "',";
                                            Query = Query + "'" + Basic_Journ_Perid_Paper + "','" + Basic_Incentives + "','" + Basic_Incentive_Text + "',";
                                            Query = Query + "'" + Employeer_ESI_IF + "','" + Employee_ESI_IF + "','" + Total_Deduction_IF + "','" + RoundOffNetPay_IF + "','" + Transport_Charges_Regular + "',";
                                            Query = Query + "'" + Misc + "','" + M_Ded1 + "','" + M_Ded2 + "','" + M_Ded3 + "','" + TDSAmt + "','" + Emp_PF_Goverment + "','" + Employeer_PF1_Goverment + "',";
                                            Query = Query + "'" + Employeer_PF2_Goverment + "','" + Emp_Basic + "','" + Emp_DA + "','" + Emp_HRA + "','" + Emp_Conv + "','" + Emp_Other + "','" + Emp_WA + "',";
                                            Query = Query + "'" + EMP_VPF + "','" + Medical_Treatment + "','" + Ayah_Deduction + "','" + DRF + "','" + Uniform + "','" + Electricity + "','" + LWF + "',";
                                            Query = Query + "'" + Cloth_Sales + "','" + Amenties + "','" + Other_Deduction + "','" + Temple_Deduction + "','" + Educational_Deduction + "','" + Monthly_Advance + "','" + EMP_LIC_Amt + "',";
                                            Query = Query + "'" + Gas_Fire_Wood + "','" + CL_Food_Ded_3 + "','" + CL_Food_Ded_4 + "','" + Agent_Advance + "','" + Women_Worker_Club + "','" + Marriage_Deduction + "','" + Petti_Shop_Deduction + "',";
                                            Query = Query + "'" + Snacks_Deduction + "','" + Staff_Welfare_Fund + "','" + Excess_LOP_Deduction + "','" + Notice_Pay_Recorvery + "','" + Staff_OutSide_Houe_Rent_Allow + "',";
                                            Query = Query + "'" + Income_Tax_Ded + "','" + Canteen_Deduction_Auto + "','" + Performance_Incentive + "','" + Worker_Atten_Incentive + "','" + Motivational_Incentive + "',";
                                            Query = Query + "'" + SPG_Allowance + "','" + Weaving_Allowance + "','" + Arrear_Allow + "','" + Omitted_Wages_Allow + "','" + Refund_Allow + "','" + Shift_Allowance_Allow + "',";
                                            Query = Query + "'" + Worker_OTDays_Get + "','" + Maual_OT_Wages_Amt + "')";

                                            objdata.RptEmployeeMultipleDetails(Query);

                                            //LWW Days Update
                                            //LWW_Days                                        
                                            //DataTable DT_LW = new DataTable();
                                            //string[] Year_Spilit = txtFromDate.Text.ToString().Split('/');
                                            //string Date_Year = Year_Spilit[2].ToString();
                                            //Query = "Select * from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                            //Query = Query + " And Convert(Datetime,Trans_Date,103)=Convert(Datetime,'" + txtFromDate.Text + "',103) And EmpNo='" + EmpNo + "'";
                                            //DT_LW = objdata.RptEmployeeMultipleDetails(Query);
                                            //if (DT_LW.Rows.Count != 0)
                                            //{
                                            //    Query = "Delete from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                            //    Query = Query + " And Convert(Datetime,Trans_Date,103)=Convert(Datetime,'" + txtFromDate.Text + "',103) And EmpNo='" + EmpNo + "'";
                                            //    objdata.RptEmployeeMultipleDetails(Query);
                                            //}
                                            //if (Convert.ToDecimal(LWW_Days) != 0)
                                            //{
                                            //    Query = "Insert Into EL_Credit_Ledger_Det(CompCode,LocCode,EL_Year,EmpNo,Trans_Type,Trans_Date,Trans_Date_Str,Add_Days,Minus_Days) Values('" + SessionCcode + "',";
                                            //    Query = Query + " '" + SessionLcode + "','" + Date_Year + "','" + EmpNo + "','Salary Process',Convert(Datetime,'" + txtFromDate.Text + "',103),'" + txtFromDate.Text + "',";
                                            //    Query = Query + " '0','" + LWW_Days + "')";
                                            //    objdata.RptEmployeeMultipleDetails(Query);
                                            //}
                                        }
                                    }
                                    sucess = true;
                                    cn.Close();

                                }
                                if (sucess == true)
                                {
                                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "ProgressBarHide();", true);
                                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Finished Success Fully');", true);
                                }
                                btnSalCalc.Enabled = true;
                            }
                        }
                    }
                }
                btnSalCalc.Enabled = true;
            }
            catch (Exception ex)
            {

            }
        }
        catch (Exception ex)
        {
            lblError_Display.Text = ex.Message.ToString();
            btnSalCalc.Enabled = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Please Upload Correct File Format...');", true);
            //System.Windows.Forms.MessageBox.Show("Please Upload Correct File Format", "Altius InfoSystems", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
        }

    }
    private void Load_Data_Category()
    {
        try
        {
            string SSQL = "";
            DataTable DT = new DataTable();
            ddlCategory.Items.Clear();

            SSQL = "select CatType as CateName,Category from Mst_ALWLeave_Cate where CompCode='" + SessionCcode + "' ANd LocCode='" + SessionLcode + "' Order by CatType";

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            ddlCategory.DataSource = DT;
            txtCat_No.DataSource = DT;
            DataRow dr = DT.NewRow();

            dr["CateName"] = "-Select-";
            dr["Category"] = "-Select-";
            DT.Rows.InsertAt(dr, 0);

            ddlCategory.DataTextField = "CateName";
            ddlCategory.DataValueField = "CateName";
            ddlCategory.DataBind();

            txtCat_No.DataTextField = "Category";
            txtCat_No.DataValueField = "Category";
            txtCat_No.DataBind();
        }
        catch (Exception ex)
        {
            // consider logging ex here instead of swallowing silently
        }
    }

    protected void txtCat_No_SelectedIndexChanged(object sender, EventArgs e)
    {
        string query = "";
        DataTable DT_Check = new DataTable();
        query = "Select * from Mst_ALWLeave_Cate where CompCode='" + SessionCcode + "' ANd LocCode='" + SessionLcode + "' And Category='" + txtCat_No.SelectedValue + "'";
        DT_Check = objdata.RptEmployeeMultipleDetails(query);
        if (DT_Check.Rows.Count != 0)
        {
            ddlCategory.SelectedValue = DT_Check.Rows[0]["CatType"].ToString();
        }

        ddlCategory_SelectedIndexChanged1(sender, e);
    }
    protected void ddlCategory_SelectedIndexChanged1(object sender, EventArgs e)
    {
        DataTable dtemp = new DataTable();
        Query = "Select 0 EmpTypeCd,'-----Select------' EmpType union ";
        Query = Query + "Select EmpTypeCd,EmpType from mstEmployeeType where EmpCategory='" + ddlCategory.SelectedValue + "'";
        Query = Query + " And Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
        //if (SessionAdmin == "2")
        //{
        //    Query = Query + " And EmpType <> 'SUB-STAFF' And EmpType <> 'CIVIL' And EmpType <> 'OTHERS'";
        //}
        dtemp = objdata.RptEmployeeMultipleDetails(Query);
        ddlEmployeeType.DataSource = dtemp;
        ddlEmployeeType.DataTextField = "EmpType";
        ddlEmployeeType.DataValueField = "EmpTypeCd";
        ddlEmployeeType.DataBind();
    }
    protected void btnUpload_Click(object sender, EventArgs e)
    {
        bool ErrFlag = false;
        bool SaveFlag = false;
        string BasicPFDays = "26";

        //Basic Spilit
        string BasicAndDA = "0.00";
        string BasicHRA = "0.00";
        string ConvAllow = "0.00";
        string EduAllow = "0.00";
        string MediAllow = "0.00";
        string BasicRAI = "0.00";
        string WashingAllow = "0.00";

        string Basic_Spl_Allowance = "0.00";
        string Basic_Uniform = "0.00";
        string Basic_Vehicle_Maintenance = "0.00";
        string Basic_Communication = "0.00";
        string Basic_Journ_Perid_Paper = "0.00";
        string Basic_Incentives = "0.00";
        string Basic_Incentive_Text = "Incentive";

        string Leaver_Credit_Status = "0";
        string Leave_Credit_Year = "0";
        string Leave_Credit_Days_Month = "0";
        string Leave_Credit_Add_Minus = "0";
        string Leave_Credit_Type = "";


        DataTable Advance_Mst_DT = new DataTable();
        DataTable Advance_Pay_DT = new DataTable();
        DataTable dt_Others = new DataTable();
        string Advance_Amt_Check = "0";
        string Advance_Paid_Count = "0";

        string Emp_Token_No_Search_Sal_Process = "";
        ///btnSalaryCalculate.Enabled = false;
        basicsalary = 0;
        try
        {
            if (!ErrFlag)
            {
                string SSQL = "";
                DataTable DT = new DataTable();

                SSQL = SSQL + "select * from SalaryDetails where Ccode='" + SessionCcode + "' and Lcode = '" + SessionLcode + "' and FinancialYear = '" + ddlFinYear.SelectedItem.Text + "'";

                DT = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT.Rows[0]["Month"].ToString() == ddlMonth.SelectedItem.Text)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('This Month Already Updated');", true);
                }

            }
            if (ddlMonth.SelectedValue == "0")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select the Month.');", true);
                //System.Windows.Forms.MessageBox.Show("Select the Month", "Altius InfoSystems", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                ErrFlag = true;
            }
            else if (txtFromDate.Text.Trim() == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter the from Date Properly.');", true);
                //System.Windows.Forms.MessageBox.Show("Enter the Days Properly", "Altius InfoSystems", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                ErrFlag = true;
            }
            else if (txtToDate.Text.Trim() == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter the To Date Properly.');", true);
                //System.Windows.Forms.MessageBox.Show("Enter the Days Properly", "Altius InfoSystems", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                ErrFlag = true;
            }
            else if (ddlCategory.SelectedValue == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select the Category.');", true);
                //System.Windows.Forms.MessageBox.Show("Enter the Days Properly", "Altius InfoSystems", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                ErrFlag = true;
            }
            else if (ddlCategory.SelectedValue == "0")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select the Category Properly.');", true);
                //System.Windows.Forms.MessageBox.Show("Enter the Days Properly", "Altius InfoSystems", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                ErrFlag = true;
            }
            else if (ddlEmployeeType.SelectedValue == "0")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select the Employee Type Properly.');", true);
                //System.Windows.Forms.MessageBox.Show("Enter the Days Properly", "Altius InfoSystems", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                ErrFlag = true;
            }

            //else if (Convert.ToInt32(txtdays.Text) > 31)
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter the days properly.');", true);
            //    //System.Windows.Forms.MessageBox.Show("Enter the Days Properly", "Altius InfoSystems", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
            //    ErrFlag = true;
            //}


            decimal Month_Total_days = 0;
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
                int yrs = (Convert.ToInt32(ddlFinYear.SelectedValue) + 1);
                if ((yrs % 4) == 0)
                {
                    Month_Total_days = 29;
                }
                else
                {
                    Month_Total_days = 28;
                }
            }

            TempDate = Convert.ToDateTime(txtFromDate.Text).AddMonths(0).ToShortDateString();
            string MonthName = TempDate;
            DateTime mtn;
            mtn = Convert.ToDateTime(TempDate);
            d = mtn.Month;
            int mons = mtn.Month;
            int yrs1 = mtn.Month;
            #region MonthName
            string DB_Mont = "";
            switch (d)
            {
                case 1:
                    DB_Mont = "January";
                    break;

                case 2:
                    DB_Mont = "February";
                    break;
                case 3:
                    DB_Mont = "March";
                    break;
                case 4:
                    DB_Mont = "April";
                    break;
                case 5:
                    DB_Mont = "May";
                    break;
                case 6:
                    DB_Mont = "June";
                    break;
                case 7:
                    DB_Mont = "July";
                    break;
                case 8:
                    DB_Mont = "August";
                    break;
                case 9:
                    DB_Mont = "September";
                    break;
                case 10:
                    DB_Mont = "October";
                    break;
                case 11:
                    DB_Mont = "November";
                    break;
                case 12:
                    DB_Mont = "December";
                    break;
                default:
                    break;
            }
            #endregion

            if (ChkCivilIncentive.Checked == true)
            {
                if (txtIstWeekDate.Text.Trim() == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter the First Week Date Properly.');", true);
                    //System.Windows.Forms.MessageBox.Show("Enter the Days Properly", "Altius InfoSystems", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                    ErrFlag = true;
                }
                if (txtLastWeekDate.Text.Trim() == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter the Last Week Date Properly.');", true);
                    //System.Windows.Forms.MessageBox.Show("Enter the Days Properly", "Altius InfoSystems", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                    ErrFlag = true;
                }
            }

            //Check Token No Correct or Not
            //if (ChkTokenNoSalaryprocess.Checked == true)
            //{
            //    Emp_Token_No_Search_Sal_Process = txtTokenNo.Text;
            //    DataTable Token_Sch_DT = new DataTable();

            //    if (SessionUserType == "2")
            //    {
            //        query2 = "Select MachineID from Employee_Mst";
            //        query2 = query2 + " where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
            //        query2 = query2 + " And Wages='" + ddlEmployeeType.SelectedItem.Text + "' And ExistingCode='" + Emp_Token_No_Search_Sal_Process + "'";
            //        query2 = query2 + " And Wages!='CIVIL' and Eligible_PF='1'";
            //    }
            //    else
            //    {
            //        query2 = "Select * from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
            //        query2 = query2 + " And Wages='" + ddlEmployeeType.SelectedItem.Text + "' And ExistingCode='" + Emp_Token_No_Search_Sal_Process + "'";
            //    }
            //    Token_Sch_DT = objdata.RptEmployeeMultipleDetails(query2);
            //    if (Token_Sch_DT.Rows.Count == 0)
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('You have to Enter Token No Proberly...');", true);
            //        ErrFlag = true;
            //    }
            //}

            //System.Threading.Thread.Sleep(60000);

            ////Date Checking Process
            //string date_1 = "";
            //date_1 = ("01".ToString() + "-" + "12".ToString() + "-" + "2017".ToString()).ToString();
            //string dtserver = objdata.ServerDate();
            //if (txtEmployeeType.SelectedValue == "5" || txtEmployeeType.SelectedValue == "3" || txtEmployeeType.SelectedValue == "4")
            //{
            //    //Skip
            //}
            //else
            //{
            //    if (SessionLcode.ToUpper().ToString() == "UNIT I".ToUpper().ToString() && txtEmployeeType.SelectedValue == "3")
            //    {
            //        //Skip
            //    }
            //    else
            //    {
            //        if (Convert.ToDateTime(dtserver) < Convert.ToDateTime(date_1))
            //        {
            //        }
            //        else
            //        {
            //            System.Threading.Thread.Sleep(60000);
            //            ErrFlag = true;
            //            ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Finished Success Fully');", true);
            //        }
            //    }
            //}

            if (FileUpload.HasFile)
            {
                FileUpload.SaveAs(Server.MapPath("Upload/" + FileUpload.FileName));
            }
            if (!ErrFlag)
            {
                DateTime dfrom = Convert.ToDateTime(txtFromDate.Text);
                DateTime dtto = Convert.ToDateTime(txtToDate.Text);
                DateTime MyDate1 = DateTime.ParseExact(txtFromDate.Text, "dd/MM/yyyy", null);
                DateTime MyDate2 = DateTime.ParseExact(txtToDate.Text, "dd/MM/yyyy", null);
                Leave_Credit_Year = MyDate1.Year.ToString();

                if (dtto < dfrom)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Enter the From Date...');", true);
                    txtFromDate.Text = null;
                    txtToDate.Text = null;
                    ErrFlag = true;
                }
                if (!ErrFlag)
                {
                    //DataTable dt = new DataTable();
                    string Staff_Labour_Cat = "";
                    if (ddlCategory.SelectedValue == "1")
                    {
                        Staff_Labour_Cat = "S";
                    }
                    else
                    {
                        Staff_Labour_Cat = "L";
                    }



                    string connectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + Server.MapPath("Upload/" + FileUpload.FileName) + ";" + "Extended Properties=Excel 8.0;";
                    OleDbConnection sSourceConnection = new OleDbConnection(connectionString);
                    DataTable dts = new DataTable();
                    using (sSourceConnection)
                    {
                        sSourceConnection.Open();

                        OleDbCommand command = new OleDbCommand("Select * FROM [Sheet1$];", sSourceConnection);
                        sSourceConnection.Close();

                        using (OleDbCommand cmd = sSourceConnection.CreateCommand())
                        {
                            command.CommandText = "Select * FROM [Sheet1$];";
                            sSourceConnection.Open();
                        }
                        using (OleDbDataReader dr = command.ExecuteReader())
                        {

                            if (dr.HasRows)
                            {

                            }

                        }
                        OleDbDataAdapter objDataAdapter = new OleDbDataAdapter();
                        objDataAdapter.SelectCommand = command;
                        DataSet ds = new DataSet();

                        objDataAdapter.Fill(ds);
                        DataTable dt = new DataTable();
                        dt = ds.Tables[0];
                        for (int i = 0; i < dt.Columns.Count; i++)
                        {
                            dt.Columns[i].ColumnName = dt.Columns[i].ColumnName.Replace(" ", string.Empty).ToString();

                        }
                        string constr = ConfigurationManager.AppSettings["ConnectionString"];

                        ////Get Employee Details
                        //query2 = "Select MstDpt.DeptName,AD.EmpNo,EmpDet.ExistingCode,EmpDet.FirstName,'0' as All3,'0' as All4,";
                        //query2 = query2 + " '0' as All5,'0' as Ded3,'0' as Ded4,'0' as Ded5,'0' as Advance,'0' as DedOthers1,'0' as DedOthers2,EmpDet.MachineID,'0' as LOPDays";
                        //query2 = query2 + " from Employee_Mst EmpDet inner Join [" + SessionEpay + "]..AttenanceDetails AD on EmpDet.EmpNo=AD.EmpNo";
                        //query2 = query2 + " inner Join Department_Mst as MstDpt on MstDpt.DeptCode = EmpDet.DeptCode where";
                        //query2 = query2 + " AD.Months='" + ddlMonth.SelectedValue + "' AND";
                        //query2 = query2 + " AD.FinancialYear='" + ddlFinYear.SelectedValue + "' ";
                        //query2 = query2 + " And EmpDet.Wages='" + ddlEmployeeType.SelectedItem.Text + "' And EmpDet.CompCode='" + SessionCcode + "'";
                        //query2 = query2 + " And EmpDet.LocCode='" + SessionLcode + "' And AD.FromDate = convert(datetime,'" + MyDate1 + "', 105)";
                        //query2 = query2 + " And AD.ToDate = Convert(Datetime,'" + MyDate2 + "', 105)";

                        ////Check Token No
                        //if (ChkTokenNoSalaryprocess.Checked == true)
                        //{
                        //    query2 = query2 + " And EmpDet.ExistingCode='" + txtTokenNo.Text.ToString() + "'";
                        //}
                        //query2 = query2 + " Order by EmpDet.ExistingCode Asc";
                        //dt = objdata.RptEmployeeMultipleDetails(query2);



                        if (dt.Rows.Count != 0)
                        {

                            //for (int i = 0; i < dt.Rows.Count; i++)
                            //{
                            //    //Get Allowence And Deduction
                            //    DataTable Allo_Ded_DT = new DataTable();
                            //    query2 = "Select * from [" + SessionEpay + "]..eAlert_Deduction_Det where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
                            //    query2 = query2 + " And Month='" + ddlMonth.SelectedValue + "' And FinancialYear='" + ddlFinYear.SelectedValue + "'";
                            //    query2 = query2 + " And MachineID='" + dt.Rows[i]["MachineID"].ToString() + "'";
                            //    query2 = query2 + " And FromDate = convert(datetime,'" + MyDate1 + "', 105)";
                            //    query2 = query2 + " And ToDate = Convert(Datetime,'" + MyDate2 + "', 105)";
                            //    Allo_Ded_DT = objdata.RptEmployeeMultipleDetails(query2);
                            //    if (Allo_Ded_DT.Rows.Count != 0)
                            //    {
                            //        dt.Rows[i]["All3"] = Allo_Ded_DT.Rows[0]["allowances3"].ToString();
                            //        dt.Rows[i]["All4"] = Allo_Ded_DT.Rows[0]["allowances4"].ToString();
                            //        dt.Rows[i]["All5"] = Allo_Ded_DT.Rows[0]["allowances5"].ToString();
                            //        dt.Rows[i]["Ded3"] = Allo_Ded_DT.Rows[0]["Deduction3"].ToString();
                            //        dt.Rows[i]["Ded4"] = Allo_Ded_DT.Rows[0]["Deduction4"].ToString();
                            //        dt.Rows[i]["Ded5"] = Allo_Ded_DT.Rows[0]["Deduction5"].ToString();
                            //        dt.Rows[i]["Advance"] = Allo_Ded_DT.Rows[0]["Advance"].ToString();
                            //        dt.Rows[i]["DedOthers1"] = Allo_Ded_DT.Rows[0]["DedOthers1"].ToString();
                            //        dt.Rows[i]["DedOthers2"] = Allo_Ded_DT.Rows[0]["DedOthers2"].ToString();
                            //        dt.Rows[i]["LOPDays"] = Allo_Ded_DT.Rows[0]["LOPDays"].ToString();
                            //    }

                            //}
                            //string constr = ConfigurationManager.AppSettings["ConnectionString"];


                            bool sucess = false;
                            if (!ErrFlag)
                            {
                                sucess = false;
                                for (int i = 0; i < dt.Rows.Count; i++)
                                {
                                    //btnSalaryCalculate.Enabled = false;
                                    string Updateval = "1";
                                    bool PassFlag = false;
                                    bool ErrVerify = false;
                                    string EmpNo = "";
                                    string EmpType = "";
                                    string SalarythroughType = "";
                                    string Get_Wagestype = "";
                                    basic = "0.00";
                                    All1 = "0.00";
                                    All2 = "0.00";
                                    All3 = "0.00";
                                    All5 = "0.00";
                                    Al4 = "0.00";
                                    Ded1 = "0.00";
                                    ded2 = "0.00";
                                    ded3 = "0.00";
                                    ded4 = "0.00";
                                    ded5 = "0.00";


                                    //All Veriable Null Set Start
                                    Work = "0";
                                    NFh = "0";
                                    lopdays = "0";
                                    TotalEarnings = "0.0";
                                    TotalDeductions = "0.0";
                                    NetPay = "0.0";
                                    RoundOffNetPay = "0.0";
                                    Words = "";
                                    EmployeeDays = "0.0";
                                    WeekOff = "0.0";
                                    cl = "0";
                                    HalfNight_Amt = "0.0";
                                    FullNight_Amt = "0.0";
                                    ThreeSided_Amt = "0.0";
                                    SpinningAmt = "0.0";
                                    DayIncentive = "0.0";
                                    PFS = "0";
                                    ESI = "0";
                                    Advance = "0";
                                    lop = "0";
                                    OTDays = "0";
                                    lopdays = "0";
                                    LWW_Days = "0";
                                    //Basic Spilit Det
                                    BasicAndDA = "0.0";
                                    BasicHRA = "0.0";
                                    ConvAllow = "0.0";
                                    EduAllow = "0.0";
                                    MediAllow = "0.0";
                                    BasicRAI = "0.0";
                                    WashingAllow = "0.0";
                                    OTHoursAmtNew_Str = "0";
                                    OTHoursNew_Str = "0";
                                    Fixed_Work_Days = "0";
                                    WH_Work_Days = "0";

                                    DedOthers1 = "0.0";
                                    DedOthers2 = "0.0";

                                    //Employeer PF And ESI
                                    EmployeerPFOne = "0";
                                    EmployeerPFTwo = "0";
                                    EmployeerESI = "0";
                                    //All Veriable Null Set End


                                    SqlConnection cn = new SqlConnection(constr);
                                    cn.Open();
                                    string qry_dpt1 = "Select DeptCode from Department_Mst where DeptName = '" + dt.Rows[i][0].ToString() + "'";
                                    SqlCommand cmd_dpt1 = new SqlCommand(qry_dpt1, cn);
                                    DepartmentCode = Convert.ToString(cmd_dpt1.ExecuteScalar());

                                    string qry_emp = "Select EmpNo from [" + SessionEpay + "]..SalaryDetails where EmpNo='" + dt.Rows[i][1].ToString() + "' and " +
                                                     "Month='" + ddlMonth.SelectedItem.Text + "' and FinancialYear='" + ddlFinYear.SelectedValue + "' and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'" +
                                                     " and Process_Mode='1' and convert(datetime,FromDate,105) = convert(datetime,'" + txtFromDate.Text + "',105) and convert(datetime, ToDate, 105) = convert(datetime, '" + txtToDate.Text + "', 105)";

                                    string qry_EmpType = "select ET.EmpTypeCd from Employee_Mst EM inner join MstEmployeeType ET on EM.Wages=ET.EmpType where EM.MachineID='" + dt.Rows[i][1].ToString() + "' AND EM.CompCode='" + SessionCcode + "' and EM.LocCode = '" + SessionLcode + "'";
                                    SqlCommand cmd_EmpType = new SqlCommand(qry_EmpType, cn);
                                    EmpType = (cmd_EmpType.ExecuteScalar()).ToString();


                                    //Get Employee Wagestype and Salarythrough
                                    string wages_query = "";
                                    SqlCommand cmd_wages = new SqlCommand();
                                    //wages_query = "Select Wagestype from Officialprofile where EmpNo='" + dt.Rows[i][1].ToString() + "' and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
                                    //SqlCommand cmd_wages = new SqlCommand(wages_query, cn);
                                    //Get_Wagestype = (cmd_wages.ExecuteScalar()).ToString();

                                    if (ddlEmployeeType.SelectedItem.Text == "CIVIL")
                                    {
                                        Get_Wagestype = "1";
                                    }
                                    else
                                    {
                                        Get_Wagestype = "2";
                                    }

                                    wages_query = "Select Salary_Through from Employee_Mst where EmpNo='" + dt.Rows[i][1].ToString() + "' and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                                    SqlCommand cmd_cash_bank = new SqlCommand(wages_query, cn);
                                    SalarythroughType = (cmd_cash_bank.ExecuteScalar()).ToString();



                                    // " and Process_Mode='1' and convert(datetime,TODate,105) >= convert(datetime,'" + txtFromDate.Text + "',105)";

                                    SqlCommand cmd_verify = new SqlCommand(qry_emp, cn);
                                    Name_Upload = Convert.ToString(cmd_verify.ExecuteScalar());
                                    //DateTime dfrom = Convert.ToDateTime(txtFromDate.Text);
                                    //DateTime dtto = Convert.ToDateTime(txtToDate.Text);
                                    //DateTime MyDate1 = DateTime.ParseExact(txtFromDate.Text, "dd-MM-yyyy", null);
                                    //DateTime MyDate2 = DateTime.ParseExact(txtToDate.Text, "dd-MM-yyyy", null);
                                    TempDate = Convert.ToDateTime(txtFromDate.Text).AddMonths(0).ToShortDateString();
                                    EmpNo = dt.Rows[i][1].ToString();
                                    All3 = dt.Rows[i][4].ToString();
                                    Al4 = dt.Rows[i][5].ToString();
                                    All5 = dt.Rows[i][6].ToString();
                                    ded3 = dt.Rows[i][7].ToString();
                                    ded4 = dt.Rows[i][8].ToString();
                                    ded5 = dt.Rows[i][9].ToString();
                                    Advance = dt.Rows[i][10].ToString();
                                    ExistNo = dt.Rows[i][2].ToString();

                                    //Deduction Others
                                    DedOthers1 = dt.Rows[i][11].ToString();
                                    DedOthers2 = dt.Rows[i][12].ToString();


                                    if (EmpNo == "7398")
                                    {
                                        string Check = "";
                                    }

                                    //Advance Amt Check And Update Start
                                    DataTable Advance_Check_DT = new DataTable();
                                    //query2 = "Select * from eAlert_Deduction_Det where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
                                    //query2 = query2 + " And Month='" + ddlMonth.SelectedValue + "' And FinancialYear='" + ddlFinYear.SelectedValue + "'";
                                    //query2 = query2 + " And MachineID='" + dt.Rows[i]["BiometricID"].ToString() + "'";
                                    //query2 = query2 + " And FromDate = convert(datetime,'" + MyDate1 + "', 105)";
                                    //query2 = query2 + " And ToDate = Convert(Datetime,'" + MyDate2 + "', 105)";
                                    //Advance_Check_DT = objdata.RptEmployeeMultipleDetails(query2);
                                    Advance_Amt_Check = "0";
                                    //if (Advance_Check_DT.Rows.Count != 0)
                                    //{
                                    //    if (Advance_Check_DT.Rows[0]["Advance_Check"].ToString() == "1")
                                    //    {
                                    //        Advance = dt.Rows[i][10].ToString();
                                    //        Advance_Amt_Check = "1";
                                    //    }
                                    //    else { Advance_Amt_Check = "0"; }
                                    //}

                                    if (Convert.ToDecimal(Advance.ToString()) > 0)
                                    {
                                        Advance_Amt_Check = "1";
                                    }
                                    else { Advance_Amt_Check = "0"; }

                                    string Advance_Paid_Amt = "0";
                                    string Balance_Amt = "0";
                                    string Monthly_Paid_Amt = "0";
                                    DataTable Update_Advance = new DataTable();

                                    //Check Already Paid Or Not
                                    query2 = "Select * from [" + SessionEpay + "]..Advancerepayment where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
                                    query2 = query2 + " And EmpNo='" + dt.Rows[i]["EmpNo"].ToString() + "' And TransDate=convert(datetime,'" + MyDate1 + "', 105)";
                                    Advance_Pay_DT = objdata.RptEmployeeMultipleDetails(query2);
                                    if (Advance_Pay_DT.Rows.Count != 0)
                                    {
                                        string Advance_ID_Get = "0";
                                        Advance_ID_Get = Advance_Pay_DT.Rows[0]["AdvanceId"].ToString();
                                        //Delete OLD Amount Paid...
                                        query2 = "Delete from [" + SessionEpay + "]..Advancerepayment where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
                                        query2 = query2 + " And EmpNo='" + dt.Rows[i]["EmpNo"].ToString() + "' And TransDate=convert(datetime,'" + MyDate1 + "', 105)";
                                        Update_Advance = objdata.RptEmployeeMultipleDetails(query2);
                                        //Update Advance Status
                                        query2 = "Update [" + SessionEpay + "]..AdvancePayment set Completed='N' where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
                                        query2 = query2 + " And EmpNo='" + dt.Rows[i]["EmpNo"].ToString() + "' And ID='" + Advance_ID_Get + "'";
                                        Update_Advance = objdata.RptEmployeeMultipleDetails(query2);
                                    }

                                    if (Advance_Amt_Check.ToString() == "0")
                                    {
                                        query2 = "Select * from [" + SessionEpay + "]..AdvancePayment where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
                                        query2 = query2 + " And EmpNo='" + dt.Rows[i]["EmpNo"].ToString() + "' And Completed='N'";
                                        Advance_Mst_DT = objdata.RptEmployeeMultipleDetails(query2);
                                        if (Advance_Mst_DT.Rows.Count != 0)
                                        {


                                            //get Balance Amt
                                            if (Advance_Amt_Check.ToString() == "0")
                                            {

                                                query2 = "Select isnull(sum(Amount),0) as Paid_Amt from [" + SessionEpay + "]..Advancerepayment where EmpNo='" + dt.Rows[i][1].ToString() + "' and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' And AdvanceId='" + Advance_Mst_DT.Rows[0]["ID"] + "'";
                                                cmd_wages = new SqlCommand(query2, cn);
                                                Advance_Paid_Amt = (cmd_wages.ExecuteScalar()).ToString();
                                                Balance_Amt = (Convert.ToDecimal(Advance_Mst_DT.Rows[0]["Amount"].ToString()) - Convert.ToDecimal(Advance_Paid_Amt)).ToString();
                                                Monthly_Paid_Amt = Advance_Mst_DT.Rows[0]["MonthlyDeduction"].ToString();
                                                if (Convert.ToDecimal(Monthly_Paid_Amt.ToString()) >= Convert.ToDecimal(Balance_Amt.ToString()))
                                                {
                                                    Advance = Balance_Amt;
                                                }
                                                else
                                                {
                                                    Advance = Monthly_Paid_Amt;
                                                }
                                            }
                                            if (Convert.ToDecimal(Advance.ToString()) > 0)
                                            {
                                                //Paid Count Get
                                                query2 = "Select isnull(count(Amount),0) as Paid_Amt from [" + SessionEpay + "]..Advancerepayment where EmpNo='" + EmpNo + "' and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' And AdvanceId='" + Advance_Mst_DT.Rows[0]["ID"] + "'";
                                                cmd_wages = new SqlCommand(query2, cn);
                                                Advance_Paid_Count = (cmd_wages.ExecuteScalar()).ToString();
                                                Advance_Paid_Count = (Convert.ToDecimal(Advance_Paid_Count.ToString()) + Convert.ToDecimal(1)).ToString();

                                                //Update Advance
                                                string Advance_Status = "N";
                                                Balance_Amt = (Convert.ToDecimal(Balance_Amt.ToString()) - Convert.ToDecimal(Advance.ToString())).ToString();
                                                Balance_Amt = (Math.Round(Convert.ToDecimal(Balance_Amt), 2, MidpointRounding.AwayFromZero)).ToString();
                                                if (Convert.ToDecimal(Balance_Amt.ToString()) <= 0)
                                                {
                                                    Advance_Status = "Y";
                                                }
                                                else { Advance_Status = "N"; }
                                                query2 = "Update [" + SessionEpay + "]..AdvancePayment set BalanceAmount='" + Balance_Amt + "',Completed='" + Advance_Status + "',IncreaseMonth='" + Advance_Paid_Count + "',ReductionMonth='0' where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
                                                query2 = query2 + " And EmpNo='" + dt.Rows[i]["EmpNo"].ToString() + "' And ID='" + Advance_Mst_DT.Rows[0]["ID"] + "'";
                                                Update_Advance = objdata.RptEmployeeMultipleDetails(query2);
                                                //Insert Paid Amount
                                                query2 = "Insert Into [" + SessionEpay + "]..Advancerepayment(EmpNo,TransDate,Months,Amount,AdvanceId,Ccode,Lcode) values ('" + dt.Rows[i]["EmpNo"].ToString() + "',";
                                                query2 = query2 + "convert(datetime, '" + MyDate1 + "', 105),'" + ddlMonth.SelectedValue + "','" + Advance + "','" + Advance_Mst_DT.Rows[0]["ID"] + "',";
                                                query2 = query2 + "'" + SessionCcode + "','" + SessionLcode + "')";
                                                Update_Advance = objdata.RptEmployeeMultipleDetails(query2);
                                            }

                                        }
                                    }


                                    //Advance Amt Check And Update End


                                    //Get Basic Incentive Text Display Payslip Start

                                    // 23-11-2020 @Kavin
                                    //string Ince_query = "";
                                    //DataTable DT_Inc_Q = new DataTable();
                                    //Ince_query = "Select * from [" + SessionEpay + "]..MstBasic_Incentive_text where Ccode='" + SessionCcode + "' And LCode='" + SessionLcode + "' and Month='" + ddlMonth.Text + "' and Years='" + ddlFinYear.SelectedValue + "'";
                                    //DT_Inc_Q = objdata.RptEmployeeMultipleDetails(Ince_query);
                                    //if (DT_Inc_Q.Rows.Count != 0)
                                    //{
                                    //    Basic_Incentive_Text = DT_Inc_Q.Rows[0]["Incentive_Text"].ToString();
                                    //}
                                    //else
                                    //{
                                    //    Basic_Incentive_Text = "Incentive";
                                    //}
                                    //Get Basic Incentive Text Display Payslip End

                                    string Month = TempDate;
                                    DateTime m;
                                    m = Convert.ToDateTime(TempDate);
                                    d = m.Month;
                                    int mon = m.Month;
                                    int yr = m.Year;
                                    #region Month
                                    string Mont = "";
                                    switch (d)
                                    {
                                        case 1:
                                            Mont = "January";
                                            break;

                                        case 2:
                                            Mont = "February";
                                            break;
                                        case 3:
                                            Mont = "March";
                                            break;
                                        case 4:
                                            Mont = "April";
                                            break;
                                        case 5:
                                            Mont = "May";
                                            break;
                                        case 6:
                                            Mont = "June";
                                            break;
                                        case 7:
                                            Mont = "July";
                                            break;
                                        case 8:
                                            Mont = "August";
                                            break;
                                        case 9:
                                            Mont = "September";
                                            break;
                                        case 10:
                                            Mont = "October";
                                            break;
                                        case 11:
                                            Mont = "November";
                                            break;
                                        case 12:
                                            Mont = "December";
                                            break;
                                        default:
                                            break;
                                    }
                                    #endregion

                                    SMonth = Convert.ToString(mon);
                                    Year = Convert.ToString(yr);
                                    dd = DateTime.DaysInMonth(yr, mon);
                                    MyMonth = Mont;
                                    DataTable dtAttenance = new DataTable();

                                    OTHoursNew_Str = "0";
                                    OTHoursAmtNew_Str = "0";
                                    lop = "0.00";
                                    Query = "";
                                    Query = Query + "Select DeptName,EmpNo,Days,Months,FinancialYear,TotalDays,NFh,CL,AbsentDays,weekoff,home,halfNight,";
                                    Query = Query + "FullNight,ThreeSided,OTHoursNew,Fixed_Work_Days,WH_Work_Days from [" + SessionEpay + "]..AttenanceDetails where EmpNo='" + EmpNo + "' and ";
                                    Query = Query + "DeptName='" + DepartmentCode + "' and FinancialYear='" + ddlFinYear.SelectedValue + "' ";
                                    Query = Query + "and Months='" + Mont + "' and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' ";
                                    //Query = Query + "and convert(datetime, FromDate, 105 ) = Convert(datetime, '" + MyDate1 + "',105) ";
                                    //Query = Query + "and convert(datetime, ToDate, 105) = convert(Datetime, '" + MyDate2 + "', 105) ";
                                    dtAttenance = objdata.RptEmployeeMultipleDetails(Query);
                                    //dtAttenance = objdata.Salary_attenanceDetails(EmpNo, Mont, ddlFinYear.SelectedValue, DepartmentCode, SessionCcode, SessionLcode, MyDate1, MyDate2);
                                    if (dtAttenance.Rows.Count <= 0)
                                    {
                                        //i = i + 2;
                                        //ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('No Data Found " + i + "');", true);
                                        //ErrVerify = true;
                                        EmployeeDays = "0";
                                        Work = "0";
                                        NFh = "0";
                                        cl = "0";
                                        lopdays = "0";
                                        WeekOff = "0";
                                        Home = "0";
                                        halfNight = "0";
                                        FullNight = "0";
                                        ThreeSided = "0";
                                        OTHoursNew_Str = "0";
                                        OTHoursAmtNew_Str = "0";
                                        Fixed_Work_Days = "0";
                                        WH_Work_Days = "0";
                                    }
                                    else
                                    {
                                        if (dtAttenance.Rows.Count > 0)
                                        {

                                            EmployeeDays = dtAttenance.Rows[0]["Days"].ToString();
                                            Work = dtAttenance.Rows[0]["TotalDays"].ToString();
                                            NFh = dtAttenance.Rows[0]["NFh"].ToString();
                                            cl = dtAttenance.Rows[0]["CL"].ToString();
                                            lopdays = dtAttenance.Rows[0]["AbsentDays"].ToString();
                                            WeekOff = dtAttenance.Rows[0]["weekoff"].ToString();
                                            Home = dtAttenance.Rows[0]["home"].ToString();
                                            halfNight = dtAttenance.Rows[0]["halfNight"].ToString();
                                            FullNight = dtAttenance.Rows[0]["FullNight"].ToString();
                                            ThreeSided = dtAttenance.Rows[0]["ThreeSided"].ToString();
                                            OTHoursNew_Str = dtAttenance.Rows[0]["OTHoursNew"].ToString();
                                            Fixed_Work_Days = dtAttenance.Rows[0]["Fixed_Work_Days"].ToString();
                                            WH_Work_Days = dtAttenance.Rows[0]["WH_Work_Days"].ToString();
                                            //txtlossofpay.Text = (Convert.ToDecimal(txtwork.Text) - (Convert.ToDecimal(txtempdays.Text) + (Convert.ToDecimal(txtNFh.Text) + (Convert.ToDecimal(txtcl.Text))))).ToString();
                                            DataTable dt_ot = new DataTable();
                                            Query = "";
                                            Query = Query + "Select netAmount from [" + SessionEpay + "]..OverTime where EmpNo='" + EmpNo + "' and Department='" + DepartmentCode + "' and Financialyr='" + ddlFinYear.SelectedValue + "' and Ccode='" + SessionCcode + "'";
                                            Query = Query + "and Lcode='" + SessionLcode + "' and Month='" + Mont + "' and FromDate=convert(datetime, '" + MyDate1 + "', 105) and ToDate=convert(datetime,'" + MyDate2 + "',105)";
                                            dt_ot = objdata.RptEmployeeMultipleDetails(Query);
                                            //dt_ot = objdata.Attenance_ot(EmpNo, Mont, ddlFinYear.SelectedValue, DepartmentCode, SessionCcode, SessionLcode, MyDate1, MyDate2);
                                            if (dt_ot.Rows.Count > 0)
                                            {
                                                OTDays = dt_ot.Rows[0]["netAmount"].ToString();
                                            }
                                            else
                                            {
                                                OTDays = "0";
                                            }
                                        }
                                    }
                                    string Salarymonth = "";
                                    Query = "";
                                    Query = Query + "Select Month from [" + SessionEpay + "]..SalaryDetails where EmpNo='" + EmpNo + "' and FinancialYear='" + ddlFinYear.SelectedValue + "' and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
                                    Query = Query + "and Month='" + ddlMonth.Text + "' and convert(datetime,FromDate,105) = convert(datetime,'" + MyDate1 + "',105) and convert(datetime, ToDate, 105) = convert(datetime, '" + MyDate2 + "', 105) ";
                                    dt_Others = objdata.RptEmployeeMultipleDetails(Query);
                                    if (dt_Others.Rows.Count > 0) { Salarymonth = dt_Others.Rows[0]["Month"].ToString(); } else { Salarymonth = "0"; }

                                    //Salarymonth = objdata.SalaryMonthFromLeave(EmpNo, ddlFinYear.SelectedValue, SessionCcode, SessionLcode, Mont, MyDate1, MyDate2);

                                    string MonthEEE = Salarymonth.Replace(" ", "");

                                    int result = string.Compare(Salarymonth, Mont, true);
                                    //int i = DateTime.ParseExact(Salarymonth, "MMMM", CultureInfo.CurrentCulture).Month;
                                    string PayDay = "";
                                    Query = "";
                                    Query = Query + "Select LeavePaydayStaff From  [" + SessionEpay + "]..MstLeavePayMaster  Where Leaveid=1";
                                    dt_Others = objdata.RptEmployeeMultipleDetails(Query);
                                    if (dt_Others.Rows.Count > 0) { PayDay = dt_Others.Rows[0]["LeavePaydayStaff"].ToString(); } else { PayDay = "0"; }
                                    //PayDay = objdata.SalaryPayDay();
                                    // txtattendancewithpay.Text = PayDay;

                                    if (Name_Upload == "")
                                    {
                                        if (Mont == MonthEEE)
                                        {
                                            Updateval = "1";
                                            //ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('This " + Mont + " Month Salary All Ready Processed...!');", true);
                                            //ErrVerify = true;
                                        }
                                        else
                                        {
                                            Updateval = "1";
                                        }

                                    }
                                    else
                                    {
                                        //Updateval = "0"; 
                                    }
                                    //if (Mont == MonthEEE)
                                    //{
                                    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('This " + Mont + " Month Salary All Ready Processed...!');", true);
                                    //    ErrVerify = true;
                                    //}
                                    //else
                                    {
                                        if (EmpNo == "9602")
                                        {
                                            string asdasda = "";
                                        }
                                        Leaver_Credit_Status = "0";
                                        if (ddlCategory.SelectedValue == "1") //Staff Salary Calculation
                                        {
                                            AdvAmt = 0;
                                            ID = "";
                                            basicsalary = 0;
                                            Basic_For_SM = "0";
                                            DataTable dt1 = new DataTable();
                                            Query = "Select EmpNo,BaseSalary,FDA,VDA,HRA,Total,Unioncharges,Alllowance1,Alllowance2,Deduction1,";
                                            Query = Query + " Deduction2,PFS,Basic_Sal_Part,DA_Sal_Part,HRA_Sal_Part,WA_Sal_Part,SPL_Allow_Part,";
                                            Query = Query + " Other_Allow_Part from Employee_Mst where CompCode='" + SessionCcode + "'";
                                            Query = Query + " And LocCode='" + SessionLcode + "' and EmpNo='" + EmpNo + "'";
                                            dt1 = objdata.RptEmployeeMultipleDetails(Query);
                                            if (dt1.Rows.Count != 0)
                                            {
                                                if (dt1.Rows[0]["Alllowance1"].ToString() == "") { dt1.Rows[0]["Alllowance1"] = "0"; }
                                                if (dt1.Rows[0]["Alllowance2"].ToString() == "") { dt1.Rows[0]["Alllowance2"] = "0"; }
                                                if (dt1.Rows[0]["Deduction1"].ToString() == "") { dt1.Rows[0]["Deduction1"] = "0"; }
                                                if (dt1.Rows[0]["Deduction2"].ToString() == "") { dt1.Rows[0]["Deduction2"] = "0"; }
                                                if (dt1.Rows[0]["PFS"].ToString() == "") { dt1.Rows[0]["PFS"] = "0"; }

                                                if (dt1.Rows[0]["Basic_Sal_Part"].ToString() == "") { dt1.Rows[0]["Basic_Sal_Part"] = "0"; }
                                                if (dt1.Rows[0]["DA_Sal_Part"].ToString() == "") { dt1.Rows[0]["DA_Sal_Part"] = "0"; }
                                                if (dt1.Rows[0]["HRA_Sal_Part"].ToString() == "") { dt1.Rows[0]["HRA_Sal_Part"] = "0"; }
                                                if (dt1.Rows[0]["WA_Sal_Part"].ToString() == "") { dt1.Rows[0]["WA_Sal_Part"] = "0"; }
                                                if (dt1.Rows[0]["SPL_Allow_Part"].ToString() == "") { dt1.Rows[0]["SPL_Allow_Part"] = "0"; }
                                                if (dt1.Rows[0]["Other_Allow_Part"].ToString() == "") { dt1.Rows[0]["Other_Allow_Part"] = "0"; }
                                            }

                                            DataTable dteligible = new DataTable();
                                            DataTable dtpf = new DataTable();
                                            Query = "";
                                            Query = Query + "Select PF_per,ESI_per,StaffSalary,StampCg,VDA1,VDA2,Union_val,Spinning,DayIncentive,";
                                            Query = Query + "halfNight,FullNight,ThreeSideAmt,EmployeerPFone,EmployeerPFTwo,EmployeerESI from [" + SessionEpay + "]..MstESIPF where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
                                            dtpf = objdata.RptEmployeeMultipleDetails(Query);


                                            Query = "";
                                            Query = Query + "Select (Eligible_ESI)as ElgibleESI,(Eligible_PF) as EligiblePF,'0' as PF_Type from Employee_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and EmpNo='" + EmpNo + "'";
                                            dteligible = objdata.RptEmployeeMultipleDetails(Query);
                                            //txtStamp.Text = dtpf.Rows[0]["StampCg"].ToString();
                                            //if (dtpf.Rows[0]["Union_val"].ToString() == "1")
                                            //{
                                            //    txtunion.Text = dt1.Rows[0]["Unioncharges"].ToString();
                                            //}
                                            //else
                                            //{
                                            //    txtunion.Text = "0";
                                            //}

                                            DataTable dtBasicPercent = new DataTable();
                                            Query = "";
                                            Query = Query + "Select * from [" + SessionEpay + "]..MstBasicDet where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' And Category='" + ddlCategory.SelectedValue + "' and EmployeeType='" + EmpType.ToString() + "'";
                                            dtBasicPercent = objdata.RptEmployeeMultipleDetails(Query);

                                            if (dt1.Rows.Count > 0)
                                            {
                                                string basic1 = "0.00";

                                                DataTable Get_Leave_Credit = new DataTable();
                                                DataTable Get_Leave_EmpDet = new DataTable();
                                                DataTable Update_Leave = new DataTable();
                                                string query = "";
                                                string Staff_Work_Days = "0";
                                                Leave_Credit_Add_Minus = "0";
                                                Leave_Credit_Days_Month = "0";
                                                Leave_Credit_Type = "";


                                                Basic_For_SM = "0";
                                                Basic_For_SM = dt1.Rows[0]["BaseSalary"].ToString();
                                                Staff_Work_Days = (Convert.ToDecimal(EmployeeDays) + Convert.ToDecimal(NFh) + Convert.ToDecimal(WH_Work_Days)).ToString();

                                                //basic1 = (Convert.ToDecimal(dt1.Rows[0]["BaseSalary"].ToString()) / Convert.ToDecimal(Fixed_Work_Days)).ToString();
                                                basic1 = (Convert.ToDecimal(dt1.Rows[0]["BaseSalary"].ToString()) / Convert.ToDecimal(26)).ToString();
                                                basic = (Convert.ToDecimal(basic1) * (Convert.ToDecimal(EmployeeDays))).ToString();

                                                //Basic Spilit
                                                if (Convert.ToDecimal(basic) != 0)
                                                {
                                                    //Basic And DA
                                                    BasicAndDA = ((Convert.ToDecimal(basic.ToString()) * Convert.ToDecimal(dtBasicPercent.Rows[0]["BasicDA"].ToString())) / 100).ToString();
                                                    BasicAndDA = (Math.Round(Convert.ToDecimal(BasicAndDA), 2, MidpointRounding.AwayFromZero)).ToString();
                                                    //Spl_Allowance
                                                    Basic_Spl_Allowance = ((Convert.ToDecimal(basic.ToString()) * Convert.ToDecimal(dtBasicPercent.Rows[0]["Spl_Allowance"].ToString())) / 100).ToString();
                                                    Basic_Spl_Allowance = (Math.Round(Convert.ToDecimal(Basic_Spl_Allowance), 2, MidpointRounding.AwayFromZero)).ToString();
                                                    //Basic HRA
                                                    BasicHRA = ((Convert.ToDecimal(basic.ToString()) * Convert.ToDecimal(dtBasicPercent.Rows[0]["HRA"].ToString())) / 100).ToString();
                                                    BasicHRA = (Math.Round(Convert.ToDecimal(BasicHRA), 2, MidpointRounding.AwayFromZero)).ToString();
                                                    //Uniform
                                                    Basic_Uniform = ((Convert.ToDecimal(basic.ToString()) * Convert.ToDecimal(dtBasicPercent.Rows[0]["Uniform"].ToString())) / 100).ToString();
                                                    Basic_Uniform = (Math.Round(Convert.ToDecimal(Basic_Uniform), 2, MidpointRounding.AwayFromZero)).ToString();
                                                    //Basic_Vehicle_Maintenance
                                                    Basic_Vehicle_Maintenance = ((Convert.ToDecimal(basic.ToString()) * Convert.ToDecimal(dtBasicPercent.Rows[0]["Vehicle_Maintenance"].ToString())) / 100).ToString();
                                                    Basic_Vehicle_Maintenance = (Math.Round(Convert.ToDecimal(Basic_Vehicle_Maintenance), 2, MidpointRounding.AwayFromZero)).ToString();
                                                    //Basic_Communication
                                                    Basic_Communication = ((Convert.ToDecimal(basic.ToString()) * Convert.ToDecimal(dtBasicPercent.Rows[0]["Communication"].ToString())) / 100).ToString();
                                                    Basic_Communication = (Math.Round(Convert.ToDecimal(Basic_Communication), 2, MidpointRounding.AwayFromZero)).ToString();
                                                    //Basic_Journ_Perid_Paper
                                                    Basic_Journ_Perid_Paper = ((Convert.ToDecimal(basic.ToString()) * Convert.ToDecimal(dtBasicPercent.Rows[0]["Journ_Perid_Paper"].ToString())) / 100).ToString();
                                                    Basic_Journ_Perid_Paper = (Math.Round(Convert.ToDecimal(Basic_Journ_Perid_Paper), 2, MidpointRounding.AwayFromZero)).ToString();
                                                    //ConvAllow
                                                    ConvAllow = ((Convert.ToDecimal(basic.ToString()) * Convert.ToDecimal(dtBasicPercent.Rows[0]["ConvAllow"].ToString())) / 100).ToString();
                                                    ConvAllow = (Math.Round(Convert.ToDecimal(ConvAllow), 2, MidpointRounding.AwayFromZero)).ToString();
                                                    //EduAllow
                                                    EduAllow = ((Convert.ToDecimal(basic.ToString()) * Convert.ToDecimal(dtBasicPercent.Rows[0]["EduAllow"].ToString())) / 100).ToString();
                                                    EduAllow = (Math.Round(Convert.ToDecimal(EduAllow), 2, MidpointRounding.AwayFromZero)).ToString();
                                                    //MediAllow
                                                    MediAllow = ((Convert.ToDecimal(basic.ToString()) * Convert.ToDecimal(dtBasicPercent.Rows[0]["MediAllow"].ToString())) / 100).ToString();
                                                    MediAllow = (Math.Round(Convert.ToDecimal(MediAllow), 2, MidpointRounding.AwayFromZero)).ToString();
                                                    //BasicRAI
                                                    BasicRAI = ((Convert.ToDecimal(basic.ToString()) * Convert.ToDecimal(dtBasicPercent.Rows[0]["RAI"].ToString())) / 100).ToString();
                                                    BasicRAI = (Math.Round(Convert.ToDecimal(BasicRAI), 2, MidpointRounding.AwayFromZero)).ToString();
                                                    //WashingAllow
                                                    WashingAllow = ((Convert.ToDecimal(basic.ToString()) * Convert.ToDecimal(dtBasicPercent.Rows[0]["WashingAllow"].ToString())) / 100).ToString();
                                                    WashingAllow = (Math.Round(Convert.ToDecimal(WashingAllow), 2, MidpointRounding.AwayFromZero)).ToString();
                                                    //Basic_Incentives
                                                    Basic_Incentives = ((Convert.ToDecimal(basic.ToString()) * Convert.ToDecimal(dtBasicPercent.Rows[0]["Incentives"].ToString())) / 100).ToString();
                                                    Basic_Incentives = (Math.Round(Convert.ToDecimal(Basic_Incentives), 2, MidpointRounding.AwayFromZero)).ToString();
                                                    //Basic_Incentive_Text = "";
                                                }
                                                else
                                                {
                                                    BasicAndDA = "0.00";
                                                    BasicHRA = "0.00";
                                                    ConvAllow = "0.00";
                                                    EduAllow = "0.00";
                                                    MediAllow = "0.00";
                                                    BasicRAI = "0.00";
                                                    WashingAllow = "0.00";

                                                    Basic_Spl_Allowance = "0.00";
                                                    Basic_Uniform = "0.00";
                                                    Basic_Vehicle_Maintenance = "0.00";
                                                    Basic_Communication = "0.00";
                                                    Basic_Journ_Perid_Paper = "0.00";
                                                    Basic_Incentives = "0.00";
                                                    //Basic_Incentive_Text = "";
                                                }

                                                //Sub Staff Full Night Shift Incentive
                                                if (EmpType == "2")
                                                {
                                                    All1 = ((Convert.ToDecimal(FullNight)) * Convert.ToDecimal(dt1.Rows[0]["Alllowance1"].ToString())).ToString();
                                                    All1 = (Math.Round(Convert.ToDecimal(All1), 2, MidpointRounding.AwayFromZero)).ToString();
                                                }
                                                else
                                                {
                                                    All1 = ((Convert.ToDecimal(EmployeeDays)) * Convert.ToDecimal(dt1.Rows[0]["Alllowance1"].ToString())).ToString();
                                                    All1 = (Math.Round(Convert.ToDecimal(All1), 2, MidpointRounding.AwayFromZero)).ToString();
                                                }

                                                basic = (Math.Round(Convert.ToDecimal(basic), 2, MidpointRounding.AwayFromZero)).ToString();
                                                //txtSAll1.Text = (Convert.ToDecimal(dt1.Rows[0]["Alllowance1amt"].ToString()) * Convert.ToDecimal(txtempdays.Text)).ToString();

                                                //txtSAll2.Text = (Convert.ToDecimal(dt1.Rows[0]["Allowance2amt"].ToString()) * Convert.ToDecimal(txtempdays.Text)).ToString();
                                                All2 = ((Convert.ToDecimal(EmployeeDays)) * Convert.ToDecimal(dt1.Rows[0]["Alllowance2"].ToString())).ToString();
                                                All2 = (Math.Round(Convert.ToDecimal(All2), 2, MidpointRounding.AwayFromZero)).ToString();
                                                //txtSded1.Text = (Convert.ToDecimal(dt1.Rows[0]["Deduction1"].ToString()) * Convert.ToDecimal(txtempdays.Text)).ToString();
                                                Ded1 = ((Convert.ToDecimal(EmployeeDays)) * Convert.ToDecimal(dt1.Rows[0]["Deduction1"].ToString())).ToString();
                                                Ded1 = (Math.Round(Convert.ToDecimal(All2), 2, MidpointRounding.AwayFromZero)).ToString();
                                                //txtSded2.Text = (Convert.ToDecimal(dt1.Rows[0]["Deduction2"].ToString()) * Convert.ToDecimal(txtempdays.Text)).ToString();
                                                ded2 = ((Convert.ToDecimal(EmployeeDays)) * Convert.ToDecimal(dt1.Rows[0]["Deduction2"].ToString())).ToString();
                                                ded2 = (Math.Round(Convert.ToDecimal(ded2), 2, MidpointRounding.AwayFromZero)).ToString();


                                                stamp = "0";
                                                HalfNight_Amt = "0.00";
                                                FullNight_Amt = "0.00";
                                                DayIncentive = "0.00";
                                                SpinningAmt = "0.00";
                                                ThreeSided_Amt = "0.00";

                                                //Sub-Staff Attn DayIncentive Calculate
                                                DataTable dtIncentive = new DataTable();
                                                DataTable dtIncentive_Month = new DataTable();
                                                Query = "";
                                                Query = Query + "Select Ccode,Lcode,WorkerDays,WorkerAmt,MonthDays from [" + SessionEpay + "]..WorkerIncentive_mst where Ccode='" + SessionCcode + "'";
                                                Query = Query + "and Lcode='" + SessionLcode + "' And MonthDays='" + Month_Total_days.ToString() + "' order by WorkerDays Asc";
                                                dtIncentive = objdata.RptEmployeeMultipleDetails(Query);


                                                Query = "";
                                                Query = Query + "Select Amt,WDays,HAllowed,OTDays,NFHDays,CalWDays,CalHAllowed,CalOTDays,CalNFHDays,NFHWorkDays,CalNFHWorkDays ";
                                                Query = Query + "from [" + SessionEpay + "]..HostelIncentive where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' order by Amt Desc";
                                                dtIncentive_Month = objdata.RptEmployeeMultipleDetails(Query);
                                                string Eligible_Day_Incnt_Tot_Days = "0";
                                                string Amt_Calculate_Day_Inc_Tot_Days = "0";
                                                if (EmpType == "2")
                                                {
                                                    if (dtIncentive_Month.Rows.Count != 0)
                                                    {

                                                        //Get NFH Working Days
                                                        DataTable NFH_Work_Days_DT = new DataTable();
                                                        query = "Select * from [" + SessionEpay + "]..AttenanceDetails where EmpNo='" + EmpNo + "' and " +
                                                             "Months='" + ddlMonth.Text + "' and FinancialYear='" + ddlFinYear.SelectedValue + "' and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'" +
                                                             " and convert(datetime,FromDate,105) = convert(datetime,'" + txtFromDate.Text + "',105) and convert(datetime, ToDate, 105) = convert(datetime, '" + txtToDate.Text + "', 105)";
                                                        NFH_Work_Days_DT = objdata.RptEmployeeMultipleDetails(query);
                                                        string NFH_Worked_Days = "0";
                                                        if (NFH_Work_Days_DT.Rows.Count != 0) { NFH_Worked_Days = NFH_Work_Days_DT.Rows[0]["NFH_Work_Days_Incentive"].ToString(); }

                                                        //Eligible Total Days Count
                                                        if (dtIncentive_Month.Rows[0]["WDays"].ToString().ToUpper() == "true".ToUpper())
                                                        {
                                                            Eligible_Day_Incnt_Tot_Days = (Convert.ToDecimal(Eligible_Day_Incnt_Tot_Days) + Convert.ToDecimal(EmployeeDays)).ToString();
                                                        }
                                                        if (dtIncentive_Month.Rows[0]["HAllowed"].ToString().ToUpper() == "true".ToUpper())
                                                        {
                                                            Eligible_Day_Incnt_Tot_Days = (Convert.ToDecimal(Eligible_Day_Incnt_Tot_Days) + Convert.ToDecimal(cl)).ToString();
                                                        }
                                                        if (dtIncentive_Month.Rows[0]["OTDays"].ToString().ToUpper() == "true".ToUpper())
                                                        {
                                                            Eligible_Day_Incnt_Tot_Days = (Convert.ToDecimal(Eligible_Day_Incnt_Tot_Days) + Convert.ToDecimal(ThreeSided)).ToString();
                                                        }
                                                        if (dtIncentive_Month.Rows[0]["NFHDays"].ToString().ToUpper() == "true".ToUpper())
                                                        {
                                                            Eligible_Day_Incnt_Tot_Days = (Convert.ToDecimal(Eligible_Day_Incnt_Tot_Days) + Convert.ToDecimal(NFh)).ToString();
                                                        }
                                                        if (dtIncentive_Month.Rows[0]["NFHWorkDays"].ToString().ToUpper() == "true".ToUpper())
                                                        {
                                                            Eligible_Day_Incnt_Tot_Days = (Convert.ToDecimal(Eligible_Day_Incnt_Tot_Days) + Convert.ToDecimal(NFH_Worked_Days)).ToString();
                                                        }
                                                        //Attn Total Days Count in Multiple Inct. Amount
                                                        if (dtIncentive_Month.Rows[0]["CalWDays"].ToString().ToUpper() == "true".ToUpper())
                                                        {
                                                            Amt_Calculate_Day_Inc_Tot_Days = (Convert.ToDecimal(Amt_Calculate_Day_Inc_Tot_Days) + Convert.ToDecimal(EmployeeDays)).ToString();
                                                        }
                                                        if (dtIncentive_Month.Rows[0]["CalHAllowed"].ToString().ToUpper() == "true".ToUpper())
                                                        {
                                                            Amt_Calculate_Day_Inc_Tot_Days = (Convert.ToDecimal(Amt_Calculate_Day_Inc_Tot_Days) + Convert.ToDecimal(cl)).ToString();
                                                        }
                                                        if (dtIncentive_Month.Rows[0]["CalOTDays"].ToString().ToUpper() == "true".ToUpper())
                                                        {
                                                            Amt_Calculate_Day_Inc_Tot_Days = (Convert.ToDecimal(Amt_Calculate_Day_Inc_Tot_Days) + Convert.ToDecimal(ThreeSided)).ToString();
                                                        }
                                                        if (dtIncentive_Month.Rows[0]["CalNFHDays"].ToString().ToUpper() == "true".ToUpper())
                                                        {
                                                            Amt_Calculate_Day_Inc_Tot_Days = (Convert.ToDecimal(Amt_Calculate_Day_Inc_Tot_Days) + Convert.ToDecimal(NFh)).ToString();
                                                        }
                                                        if (dtIncentive_Month.Rows[0]["CalNFHWorkDays"].ToString().ToUpper() == "true".ToUpper())
                                                        {
                                                            Amt_Calculate_Day_Inc_Tot_Days = (Convert.ToDecimal(Amt_Calculate_Day_Inc_Tot_Days) + Convert.ToDecimal(NFH_Worked_Days)).ToString();
                                                        }
                                                    }
                                                    if ((Convert.ToDecimal(Month_Total_days.ToString())) <= (Convert.ToDecimal(Eligible_Day_Incnt_Tot_Days.ToString())))
                                                    {
                                                        if (dtIncentive_Month.Rows.Count != 0)
                                                        {
                                                            DayIncentive = dtIncentive_Month.Rows[0][0].ToString();
                                                        }
                                                        else
                                                        {
                                                            DayIncentive = "0.00";
                                                        }
                                                    }
                                                    else if ((Convert.ToDecimal(31) - Convert.ToDecimal(1)) <= (Convert.ToDecimal(Eligible_Day_Incnt_Tot_Days.ToString())))
                                                    {
                                                        if (dtIncentive_Month.Rows.Count != 0)
                                                        {
                                                            DayIncentive = dtIncentive_Month.Rows[0][0].ToString();
                                                        }
                                                        else
                                                        {
                                                            DayIncentive = "0.00";
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (Convert.ToDecimal(dtIncentive.Rows[0]["WorkerDays"].ToString()) <= (Convert.ToDecimal(Eligible_Day_Incnt_Tot_Days.ToString())))
                                                        {
                                                            DayIncentive = dtIncentive.Rows[0]["WorkerAmt"].ToString();
                                                        }
                                                        else
                                                        {
                                                            DayIncentive = "0.00";
                                                        }
                                                    }
                                                    if (Convert.ToDecimal(DayIncentive.ToString()) > 0)
                                                    {

                                                        //Amt_Calculate_Day_Inc_Tot_Days = (Convert.ToDecimal(Amt_Calculate_Day_Inc_Tot_Days) + Convert.ToDecimal(NFH_Worked_Days)).ToString();

                                                        DayIncentive = (Convert.ToDecimal(DayIncentive.ToString()) * (Convert.ToDecimal(Amt_Calculate_Day_Inc_Tot_Days.ToString()))).ToString();
                                                        DayIncentive = (Math.Round(Convert.ToDecimal(DayIncentive), 2, MidpointRounding.ToEven)).ToString();
                                                    }
                                                }
                                                if (EmpType == "2") //OT Days Amount
                                                {
                                                    ThreeSided_Amt = (Convert.ToDecimal(dt1.Rows[0]["BaseSalary"].ToString()) * Convert.ToDecimal(ThreeSided.ToString())).ToString();
                                                    ThreeSided_Amt = (Math.Round(Convert.ToDecimal(ThreeSided_Amt), 2, MidpointRounding.ToEven)).ToString();
                                                }
                                                if (EmpType == "2") //OT Hours Amount Calculate
                                                {
                                                    OTHoursAmtNew_Str = (Convert.ToDecimal(dt1.Rows[0]["BaseSalary"].ToString()) / Convert.ToDecimal(8)).ToString();
                                                    OTHoursAmtNew_Str = (Convert.ToDecimal(OTHoursAmtNew_Str.ToString()) * Convert.ToDecimal(OTHoursNew_Str.ToString())).ToString();
                                                    OTHoursAmtNew_Str = (Math.Round(Convert.ToDecimal(OTHoursAmtNew_Str), 2, MidpointRounding.ToEven)).ToString();
                                                }
                                                //Sub-Staff Attn DayIncentive Calculate End
                                                Basic_For_SM = "0";
                                                Basic_For_SM = dt1.Rows[0]["BaseSalary"].ToString();
                                                //basicsalary = (Convert.ToDecimal(dt1.Rows[0]["BaseSalary"].ToString()) - Convert.ToDecimal(lop));
                                                if (EmpType == "1" || EmpType == "6")
                                                {
                                                    basicsalary = (Convert.ToDecimal(BasicAndDA) + Convert.ToDecimal(Basic_Spl_Allowance));
                                                    //basicsalary = (Convert.ToDecimal(basicsalary) * Convert.ToDecimal(60));
                                                    //basicsalary = (Convert.ToDecimal(basicsalary) / Convert.ToDecimal(100));
                                                }
                                                else
                                                {
                                                    basicsalary = (Convert.ToDecimal(BasicAndDA) + Convert.ToDecimal(Basic_Spl_Allowance));
                                                    //basicsalary = (Convert.ToDecimal(basicsalary) * Convert.ToDecimal(60));
                                                    //basicsalary = (Convert.ToDecimal(basicsalary) / Convert.ToDecimal(100));

                                                    //if (Convert.ToDecimal(EmployeeDays) >= Convert.ToDecimal(BasicPFDays))
                                                    //{
                                                    //    //basic1 = (Convert.ToDecimal(dt1.Rows[0]["Base"].ToString()) / Convert.ToDecimal(BasicPFDays)).ToString();
                                                    //    //basicsalary = Convert.ToDecimal((Convert.ToDecimal(basic1) * (Convert.ToDecimal(BasicPFDays))));                                                    
                                                    //    basicsalary = (Convert.ToDecimal(BasicAndDA) + Convert.ToDecimal(EduAllow) + Convert.ToDecimal(MediAllow));
                                                    //}
                                                    //else
                                                    //{
                                                    //    //basicsalary = Convert.ToDecimal(basic);
                                                    //    basicsalary = (Convert.ToDecimal(BasicAndDA) + Convert.ToDecimal(EduAllow) + Convert.ToDecimal(MediAllow));
                                                    //}
                                                }
                                                //basicsalary = Convert.ToDecimal(basic);

                                                if (dteligible.Rows[0]["EligiblePF"].ToString() == "1")
                                                {
                                                    if (dteligible.Rows[0]["PF_Type"].ToString() == "1")
                                                    {

                                                        PF_salary = "1";
                                                        if (Convert.ToDecimal(basicsalary) >= Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString()))
                                                        {
                                                            PFS = ((Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString()) * Convert.ToDecimal(dtpf.Rows[0]["PF_per"].ToString())) / 100).ToString();
                                                            PFS = (Convert.ToDecimal(dt1.Rows[0]["PFS"].ToString()) + Convert.ToDecimal(PFS.ToString())).ToString();
                                                            PFS = (Math.Round(Convert.ToDecimal(PFS), 0, MidpointRounding.AwayFromZero)).ToString();

                                                            //Employeer PF

                                                            EmployeerPFTwo = ((Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString()) * Convert.ToDecimal(dtpf.Rows[0]["EmployeerPFTwo"].ToString())) / 100).ToString();
                                                            //EmployeerPFTwo = (Convert.ToDecimal(dt1.Rows[0]["PFS"].ToString()) + Convert.ToDecimal(PFS.ToString())).ToString();
                                                            EmployeerPFTwo = (Math.Round(Convert.ToDecimal(EmployeerPFTwo), 0, MidpointRounding.AwayFromZero)).ToString();

                                                            //EmployeerPFOne = ((Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString()) * Convert.ToDecimal(dtpf.Rows[0]["EmployeerPFone"].ToString())) / 100).ToString();
                                                            EmployeerPFOne = (Convert.ToDecimal(PFS) - Convert.ToDecimal(EmployeerPFTwo)).ToString();
                                                            EmployeerPFOne = (Math.Round(Convert.ToDecimal(EmployeerPFOne), 0, MidpointRounding.AwayFromZero)).ToString();
                                                        }
                                                        else
                                                        {
                                                            decimal PF_val = (Convert.ToDecimal(basicsalary));
                                                            PFS = ((PF_val * Convert.ToDecimal(dtpf.Rows[0]["PF_per"].ToString())) / 100).ToString();
                                                            PFS = (Convert.ToDecimal(dt1.Rows[0]["PFS"].ToString()) + Convert.ToDecimal(PFS.ToString())).ToString();
                                                            PFS = (Math.Round(Convert.ToDecimal(PFS), 0, MidpointRounding.AwayFromZero)).ToString();

                                                            //Employeer PF
                                                            EmployeerPFTwo = ((PF_val * Convert.ToDecimal(dtpf.Rows[0]["EmployeerPFTwo"].ToString())) / 100).ToString();
                                                            //EmployeerPFOne = (Convert.ToDecimal(dt1.Rows[0]["PFS"].ToString()) + Convert.ToDecimal(PFS.ToString())).ToString();
                                                            EmployeerPFTwo = (Math.Round(Convert.ToDecimal(EmployeerPFTwo), 0, MidpointRounding.AwayFromZero)).ToString();

                                                            //EmployeerPFOne = ((PF_val * Convert.ToDecimal(dtpf.Rows[0]["EmployeerPFone"].ToString())) / 100).ToString();
                                                            EmployeerPFOne = (Convert.ToDecimal(PFS) - Convert.ToDecimal(EmployeerPFTwo)).ToString();
                                                            EmployeerPFOne = (Math.Round(Convert.ToDecimal(EmployeerPFOne), 0, MidpointRounding.AwayFromZero)).ToString();
                                                        }
                                                    }
                                                    else
                                                    {
                                                        PF_salary = "0";
                                                        //decimal PF_val = (Convert.ToDecimal(basicsalary));
                                                        //PFS = ((PF_val * Convert.ToDecimal(dtpf.Rows[0]["PF_per"].ToString())) / 100).ToString();
                                                        //PFS = (Math.Round(Convert.ToDecimal(PFS), 0, MidpointRounding.AwayFromZero)).ToString();

                                                        if (Convert.ToDecimal(basicsalary) >= Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString()))
                                                        {
                                                            PFS = ((Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString()) * Convert.ToDecimal(dtpf.Rows[0]["PF_per"].ToString())) / 100).ToString();
                                                            PFS = (Convert.ToDecimal(dt1.Rows[0]["PFS"].ToString()) + Convert.ToDecimal(PFS.ToString())).ToString();
                                                            PFS = (Math.Round(Convert.ToDecimal(PFS), 0, MidpointRounding.AwayFromZero)).ToString();

                                                            //Employeer PF

                                                            EmployeerPFTwo = ((Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString()) * Convert.ToDecimal(dtpf.Rows[0]["EmployeerPFTwo"].ToString())) / 100).ToString();
                                                            //EmployeerPFTwo = (Convert.ToDecimal(dt1.Rows[0]["PFS"].ToString()) + Convert.ToDecimal(PFS.ToString())).ToString();
                                                            EmployeerPFTwo = (Math.Round(Convert.ToDecimal(EmployeerPFTwo), 0, MidpointRounding.AwayFromZero)).ToString();

                                                            //EmployeerPFOne = ((Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString()) * Convert.ToDecimal(dtpf.Rows[0]["EmployeerPFone"].ToString())) / 100).ToString();
                                                            EmployeerPFOne = (Convert.ToDecimal(PFS) - Convert.ToDecimal(EmployeerPFTwo)).ToString();
                                                            EmployeerPFOne = (Math.Round(Convert.ToDecimal(EmployeerPFOne), 0, MidpointRounding.AwayFromZero)).ToString();
                                                        }
                                                        else
                                                        {
                                                            decimal PF_val = (Convert.ToDecimal(basicsalary));
                                                            PFS = ((PF_val * Convert.ToDecimal(dtpf.Rows[0]["PF_per"].ToString())) / 100).ToString();
                                                            PFS = (Convert.ToDecimal(dt1.Rows[0]["PFS"].ToString()) + Convert.ToDecimal(PFS.ToString())).ToString();
                                                            PFS = (Math.Round(Convert.ToDecimal(PFS), 0, MidpointRounding.AwayFromZero)).ToString();

                                                            //Employeer PF
                                                            EmployeerPFTwo = ((PF_val * Convert.ToDecimal(dtpf.Rows[0]["EmployeerPFTwo"].ToString())) / 100).ToString();
                                                            //EmployeerPFTwo = (Convert.ToDecimal(dt1.Rows[0]["PFS"].ToString()) + Convert.ToDecimal(PFS.ToString())).ToString();
                                                            EmployeerPFTwo = (Math.Round(Convert.ToDecimal(EmployeerPFTwo), 0, MidpointRounding.AwayFromZero)).ToString();

                                                            //EmployeerPFOne = ((PF_val * Convert.ToDecimal(dtpf.Rows[0]["EmployeerPFone"].ToString())) / 100).ToString();
                                                            EmployeerPFOne = (Convert.ToDecimal(PFS) - Convert.ToDecimal(EmployeerPFTwo)).ToString();
                                                            EmployeerPFOne = (Math.Round(Convert.ToDecimal(EmployeerPFOne), 0, MidpointRounding.AwayFromZero)).ToString();
                                                        }

                                                    }
                                                    //PFS = dt1.Rows[0]["PFS"].ToString();
                                                    //decimal PF_val = (Convert.ToDecimal(dt1.Rows[0]["PFS"].ToString()));
                                                    //pfAmt = ((PF_val * Convert.ToDecimal(dtpf.Rows[0]["PF_per"].ToString())) / 100).ToString();
                                                    //pfAmt = (Math.Round(Convert.ToDecimal(pfAmt), 0, MidpointRounding.AwayFromZero)).ToString();
                                                }
                                                else
                                                {
                                                    PFS = "0";
                                                    EmployeerPFOne = "0";
                                                    EmployeerPFTwo = "0";
                                                }
                                                string ESI_Basic_Salary = "0.00";
                                                if (EmpType == "1" || EmpType == "6")
                                                {
                                                    ESI_Basic_Salary = (Convert.ToDecimal(BasicAndDA) + Convert.ToDecimal(Basic_Spl_Allowance) + Convert.ToDecimal(BasicHRA) + Convert.ToDecimal(ConvAllow)).ToString();
                                                    ESI_Basic_Salary = (Convert.ToDecimal(ESI_Basic_Salary) + Convert.ToDecimal(EduAllow) + Convert.ToDecimal(MediAllow)).ToString();
                                                }
                                                else
                                                {
                                                    ESI_Basic_Salary = (Convert.ToDecimal(BasicAndDA) + Convert.ToDecimal(Basic_Spl_Allowance) + Convert.ToDecimal(BasicHRA) + Convert.ToDecimal(Basic_Vehicle_Maintenance)).ToString();
                                                    ESI_Basic_Salary = (Convert.ToDecimal(ESI_Basic_Salary) + Convert.ToDecimal(Basic_Communication) + Convert.ToDecimal(Basic_Journ_Perid_Paper)).ToString();
                                                }
                                                if (dteligible.Rows[0]["ElgibleESI"].ToString() == "1")
                                                {
                                                    decimal ESI_val = (Convert.ToDecimal(ESI_Basic_Salary));
                                                    //decimal ESI_val = (Convert.ToDecimal(BasicAndDA) + Convert.ToDecimal(BasicHRA));

                                                    ESI = ((ESI_val * Convert.ToDecimal(dtpf.Rows[0]["ESI_per"].ToString())) / 100).ToString();
                                                    int myInt = (int)Math.Ceiling(Convert.ToDecimal(ESI));
                                                    //ESI = (Math.Round(Convert.ToDecimal(ESI), 2, MidpointRounding.ToEven)).ToString();
                                                    ESI = (myInt).ToString();
                                                    //string[] split_val = ESI.Split('.');
                                                    //string Ist = split_val[0].ToString();
                                                    //string IInd = split_val[1].ToString();

                                                    //if (Convert.ToInt32(IInd) > 0)
                                                    //{
                                                    //    ESI = (Convert.ToInt32(Ist) + 1).ToString();
                                                    //}
                                                    //else
                                                    //{
                                                    //    ESI = Ist;
                                                    //}

                                                    //Employeer ESI
                                                    EmployeerESI = ((ESI_val * Convert.ToDecimal(dtpf.Rows[0]["EmployeerESI"].ToString())) / 100).ToString();
                                                    EmployeerESI = (Math.Round(Convert.ToDecimal(EmployeerESI), 2, MidpointRounding.ToEven)).ToString();
                                                    //myInt = (int)Math.Ceiling(Convert.ToDecimal(EmployeerESI));
                                                    //EmployeerESI = (myInt).ToString();

                                                }
                                                else
                                                {
                                                    ESI = "0";
                                                    EmployeerESI = "0";
                                                }
                                                //txtStamp.Text = dtpf.Rows[0]["StampCg"].ToString();
                                                string Basic_Spilit_Tot = "0.00";
                                                Basic_Spilit_Tot = (Convert.ToDecimal(BasicAndDA) + Convert.ToDecimal(BasicHRA) + Convert.ToDecimal(ConvAllow) + Convert.ToDecimal(EduAllow) + Convert.ToDecimal(MediAllow) + Convert.ToDecimal(BasicRAI) + Convert.ToDecimal(WashingAllow)).ToString();
                                                Basic_Spilit_Tot = (Convert.ToDecimal(Basic_Spilit_Tot) + Convert.ToDecimal(Basic_Spl_Allowance) + Convert.ToDecimal(Basic_Uniform) + Convert.ToDecimal(Basic_Vehicle_Maintenance) + Convert.ToDecimal(Basic_Communication) + Convert.ToDecimal(Basic_Journ_Perid_Paper) + Convert.ToDecimal(Basic_Incentives)).ToString();
                                                if (EmpType == "2")
                                                {
                                                    TotalEarnings = (Convert.ToDecimal(Basic_Spilit_Tot) + Convert.ToDecimal(All1) + Convert.ToDecimal(All2) + Convert.ToDecimal(All3) + Convert.ToDecimal(Al4) + Convert.ToDecimal(OTDays) + Convert.ToDecimal(All5) + Convert.ToDecimal(DayIncentive) + Convert.ToDecimal(ThreeSided_Amt) + Convert.ToDecimal(OTHoursAmtNew_Str)).ToString();
                                                }
                                                else
                                                {
                                                    TotalEarnings = (Convert.ToDecimal(Basic_Spilit_Tot) + Convert.ToDecimal(All1) + Convert.ToDecimal(All2) + Convert.ToDecimal(All3) + Convert.ToDecimal(Al4) + Convert.ToDecimal(OTDays) + Convert.ToDecimal(All5)).ToString();
                                                }
                                                //TotalEarnings = (Convert.ToDecimal(basic) + Convert.ToDecimal(All1) + Convert.ToDecimal(All2) + Convert.ToDecimal(All3) + Convert.ToDecimal(Al4) + Convert.ToDecimal(OTDays) + Convert.ToDecimal(All5)).ToString();

                                                TotalEarnings = (Math.Round(Convert.ToDecimal(TotalEarnings), 2, MidpointRounding.ToEven)).ToString();

                                                TotalDeductions = (Convert.ToDecimal(PFS) + Convert.ToDecimal(ESI) + Convert.ToDecimal(Advance) + Convert.ToDecimal(stamp) + Convert.ToDecimal(Ded1) + Convert.ToDecimal(ded2) + Convert.ToDecimal(ded3) + Convert.ToDecimal(ded4) + Convert.ToDecimal(ded5) + Convert.ToDecimal(DedOthers1) + Convert.ToDecimal(DedOthers2)).ToString();
                                                TotalDeductions = (Math.Round(Convert.ToDecimal(TotalDeductions), 2, MidpointRounding.ToEven)).ToString();
                                                NetPay = (Convert.ToDecimal(TotalEarnings) - Convert.ToDecimal(TotalDeductions)).ToString();
                                                NetPay = (Math.Round(Convert.ToDecimal(NetPay), 0, MidpointRounding.AwayFromZero)).ToString();
                                                if (Convert.ToDecimal(NetPay) < 0)
                                                {
                                                    NetPay = "0";
                                                }
                                                if (SalarythroughType == "2")
                                                {
                                                    RoundOffNetPay = NetPay;
                                                }
                                                else
                                                {
                                                    double d1 = Convert.ToDouble(NetPay.ToString());
                                                    int rounded1 = ((int)((d1 + 5) / 10)) * 10;  // Output is 20
                                                    RoundOffNetPay = rounded1.ToString();
                                                }
                                                Words = NumerictoNumber(Convert.ToInt32(RoundOffNetPay), isUK).ToString() + " " + "Only";
                                            }
                                        }
                                        else //Labour Salary Calculation
                                        {

                                            AdvAmt = 0;
                                            ID = "";
                                            basicsalary = 0;
                                            Basic_For_SM = "0";
                                            DataTable dt1 = new DataTable();
                                            Query = "select EmpNo,BaseSalary,'0' as FDA,'0' as VDA,'0' as HRA,'0' as Total,'0' as Unioncharges,Alllowance1,Alllowance2,Deduction1,Deduction2,PFS from Employee_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and EmpNo='" + EmpNo + "'";
                                            dt1 = objdata.RptEmployeeMultipleDetails(Query);
                                            if (dt1.Rows.Count != 0)
                                            {
                                                if (dt1.Rows[0]["Alllowance1"].ToString() == "") { dt1.Rows[0]["Alllowance1"] = "0"; }
                                                if (dt1.Rows[0]["Alllowance2"].ToString() == "") { dt1.Rows[0]["Alllowance2"] = "0"; }
                                                if (dt1.Rows[0]["Deduction1"].ToString() == "") { dt1.Rows[0]["Deduction1"] = "0"; }
                                                if (dt1.Rows[0]["Deduction2"].ToString() == "") { dt1.Rows[0]["Deduction2"] = "0"; }
                                                if (dt1.Rows[0]["PFS"].ToString() == "") { dt1.Rows[0]["PFS"] = "0"; }
                                            }
                                            DataTable dt_con = new DataTable();
                                            DataTable dt_slab = new DataTable();
                                            ////saba Command Start
                                            //dt_con = objdata.Contract_SalaryCal(EmpNo, SessionCcode, SessionLcode);
                                            //if (dt_con.Rows.Count > 0)
                                            //{
                                            //    string BasicDays = dt_con.Rows[0]["BasicDays"].ToString();
                                            //    BasicDays = (Convert.ToDecimal(BasicDays) + Convert.ToDecimal(EmployeeDays)).ToString();

                                            //    dt_slab = objdata.Slab_cal_salary(dt_con.Rows[0]["ContractName"].ToString());
                                            //    string K_val = "0";
                                            //    for (int K = 0; K < dt_slab.Rows.Count; K++)
                                            //    {
                                            //        if ((Convert.ToDecimal(BasicDays) > Convert.ToDecimal(K_val)) && (Convert.ToDecimal(BasicDays) <= Convert.ToDecimal(dt_slab.Rows[K]["SlabName"].ToString())))
                                            //        {
                                            //            basic = (Convert.ToDecimal(dt_slab.Rows[K]["Amount"].ToString()) * (Convert.ToDecimal(EmployeeDays))).ToString();
                                            //            break;
                                            //        }
                                            //        else
                                            //        {
                                            //            basic = (Convert.ToDecimal(dt1.Rows[0]["Base"].ToString()) * (Convert.ToDecimal(EmployeeDays))).ToString();
                                            //        }
                                            //        K_val = dt_slab.Rows[K]["SlabName"].ToString();
                                            //    }

                                            //}
                                            //else
                                            //{
                                            //    basic = (Convert.ToDecimal(dt1.Rows[0]["Base"].ToString()) * (Convert.ToDecimal(EmployeeDays))).ToString();
                                            //}
                                            ////saba Command
                                            // saba Change
                                            string basic1 = "0.00";
                                            Basic_For_SM = "0";
                                            Basic_For_SM = dt1.Rows[0]["BaseSalary"].ToString();
                                            basic1 = (Convert.ToDecimal(dt1.Rows[0]["BaseSalary"].ToString())).ToString();
                                            if (EmpType == "4")
                                            {
                                                //ThreeSided = "";
                                                basic = (Convert.ToDecimal(basic1) * (Convert.ToDecimal(EmployeeDays) + Convert.ToDecimal(NFh))).ToString();
                                            }
                                            else
                                            {
                                                basic = (Convert.ToDecimal(basic1) * (Convert.ToDecimal(EmployeeDays) + Convert.ToDecimal(NFh))).ToString();
                                                //basic = (Convert.ToDecimal(dt1.Rows[0]["Base"].ToString()) * (Convert.ToDecimal(EmployeeDays))).ToString();
                                            }

                                            //Basic Spilit
                                            BasicAndDA = "0.00";
                                            BasicHRA = "0.00";
                                            ConvAllow = "0.00";
                                            EduAllow = "0.00";
                                            MediAllow = "0.00";
                                            BasicRAI = "0.00";
                                            WashingAllow = "0.00";

                                            Basic_Uniform = "0.00";
                                            Basic_Spl_Allowance = "0.00";
                                            Basic_Vehicle_Maintenance = "0.00";
                                            Basic_Communication = "0.00";
                                            Basic_Journ_Perid_Paper = "0.00";
                                            Basic_Incentives = "0.00";

                                            DataTable dtBasicPercent = new DataTable();
                                            Query = "";
                                            Query = Query + "Select * from [" + SessionEpay + "]..MstBasicDet where Ccode='" + SessionCcode + "' and  Lcode='" + SessionLcode + "' And Category='" + ddlCategory.SelectedValue + "' and EmployeeType='" + EmpType.ToString() + "'";
                                            dtBasicPercent = objdata.RptEmployeeMultipleDetails(Query);

                                            if (EmpType == "3" || EmpType == "4")
                                            {
                                                //Basic Spilit
                                                if (Convert.ToDecimal(basic) != 0)
                                                {
                                                    ////Basic And DA
                                                    //BasicAndDA = ((Convert.ToDecimal(basic.ToString()) * Convert.ToDecimal(dtBasicPercent.Rows[0]["BasicDA"].ToString())) / 100).ToString();
                                                    //BasicAndDA = (Math.Round(Convert.ToDecimal(BasicAndDA), 2, MidpointRounding.AwayFromZero)).ToString();
                                                    ////Basic HRA
                                                    //BasicHRA = ((Convert.ToDecimal(basic.ToString()) * Convert.ToDecimal(dtBasicPercent.Rows[0]["HRA"].ToString())) / 100).ToString();
                                                    //BasicHRA = (Math.Round(Convert.ToDecimal(BasicHRA), 2, MidpointRounding.AwayFromZero)).ToString();
                                                    ////ConvAllow
                                                    //ConvAllow = ((Convert.ToDecimal(basic.ToString()) * Convert.ToDecimal(dtBasicPercent.Rows[0]["ConvAllow"].ToString())) / 100).ToString();
                                                    //ConvAllow = (Math.Round(Convert.ToDecimal(ConvAllow), 2, MidpointRounding.AwayFromZero)).ToString();
                                                    ////EduAllow
                                                    //EduAllow = ((Convert.ToDecimal(basic.ToString()) * Convert.ToDecimal(dtBasicPercent.Rows[0]["EduAllow"].ToString())) / 100).ToString();
                                                    //EduAllow = (Math.Round(Convert.ToDecimal(EduAllow), 2, MidpointRounding.AwayFromZero)).ToString();
                                                    ////MediAllow
                                                    //MediAllow = ((Convert.ToDecimal(basic.ToString()) * Convert.ToDecimal(dtBasicPercent.Rows[0]["MediAllow"].ToString())) / 100).ToString();
                                                    //MediAllow = (Math.Round(Convert.ToDecimal(MediAllow), 2, MidpointRounding.AwayFromZero)).ToString();
                                                    ////BasicRAI
                                                    //BasicRAI = ((Convert.ToDecimal(basic.ToString()) * Convert.ToDecimal(dtBasicPercent.Rows[0]["RAI"].ToString())) / 100).ToString();
                                                    //BasicRAI = (Math.Round(Convert.ToDecimal(BasicRAI), 2, MidpointRounding.AwayFromZero)).ToString();
                                                    ////WashingAllow
                                                    //WashingAllow = ((Convert.ToDecimal(basic.ToString()) * Convert.ToDecimal(dtBasicPercent.Rows[0]["WashingAllow"].ToString())) / 100).ToString();
                                                    //WashingAllow = (Math.Round(Convert.ToDecimal(WashingAllow), 2, MidpointRounding.AwayFromZero)).ToString();



                                                    //Basic And DA
                                                    BasicAndDA = ((Convert.ToDecimal(basic.ToString()) * Convert.ToDecimal(dtBasicPercent.Rows[0]["BasicDA"].ToString())) / 100).ToString();
                                                    BasicAndDA = (Math.Round(Convert.ToDecimal(BasicAndDA), 2, MidpointRounding.AwayFromZero)).ToString();
                                                    //Spl_Allowance
                                                    Basic_Spl_Allowance = ((Convert.ToDecimal(basic.ToString()) * Convert.ToDecimal(dtBasicPercent.Rows[0]["Spl_Allowance"].ToString())) / 100).ToString();
                                                    Basic_Spl_Allowance = (Math.Round(Convert.ToDecimal(Basic_Spl_Allowance), 2, MidpointRounding.AwayFromZero)).ToString();
                                                    //Basic HRA
                                                    BasicHRA = ((Convert.ToDecimal(basic.ToString()) * Convert.ToDecimal(dtBasicPercent.Rows[0]["HRA"].ToString())) / 100).ToString();
                                                    BasicHRA = (Math.Round(Convert.ToDecimal(BasicHRA), 2, MidpointRounding.AwayFromZero)).ToString();
                                                    //Uniform
                                                    Basic_Uniform = ((Convert.ToDecimal(basic.ToString()) * Convert.ToDecimal(dtBasicPercent.Rows[0]["Uniform"].ToString())) / 100).ToString();
                                                    Basic_Uniform = (Math.Round(Convert.ToDecimal(Basic_Uniform), 2, MidpointRounding.AwayFromZero)).ToString();
                                                    //Basic_Vehicle_Maintenance
                                                    Basic_Vehicle_Maintenance = ((Convert.ToDecimal(basic.ToString()) * Convert.ToDecimal(dtBasicPercent.Rows[0]["Vehicle_Maintenance"].ToString())) / 100).ToString();
                                                    Basic_Vehicle_Maintenance = (Math.Round(Convert.ToDecimal(Basic_Vehicle_Maintenance), 2, MidpointRounding.AwayFromZero)).ToString();
                                                    //Basic_Communication
                                                    Basic_Communication = ((Convert.ToDecimal(basic.ToString()) * Convert.ToDecimal(dtBasicPercent.Rows[0]["Communication"].ToString())) / 100).ToString();
                                                    Basic_Communication = (Math.Round(Convert.ToDecimal(Basic_Communication), 2, MidpointRounding.AwayFromZero)).ToString();
                                                    //Basic_Journ_Perid_Paper
                                                    Basic_Journ_Perid_Paper = ((Convert.ToDecimal(basic.ToString()) * Convert.ToDecimal(dtBasicPercent.Rows[0]["Journ_Perid_Paper"].ToString())) / 100).ToString();
                                                    Basic_Journ_Perid_Paper = (Math.Round(Convert.ToDecimal(Basic_Journ_Perid_Paper), 2, MidpointRounding.AwayFromZero)).ToString();
                                                    //ConvAllow
                                                    ConvAllow = ((Convert.ToDecimal(basic.ToString()) * Convert.ToDecimal(dtBasicPercent.Rows[0]["ConvAllow"].ToString())) / 100).ToString();
                                                    ConvAllow = (Math.Round(Convert.ToDecimal(ConvAllow), 2, MidpointRounding.AwayFromZero)).ToString();
                                                    //EduAllow
                                                    EduAllow = ((Convert.ToDecimal(basic.ToString()) * Convert.ToDecimal(dtBasicPercent.Rows[0]["EduAllow"].ToString())) / 100).ToString();
                                                    EduAllow = (Math.Round(Convert.ToDecimal(EduAllow), 2, MidpointRounding.AwayFromZero)).ToString();
                                                    //MediAllow
                                                    MediAllow = ((Convert.ToDecimal(basic.ToString()) * Convert.ToDecimal(dtBasicPercent.Rows[0]["MediAllow"].ToString())) / 100).ToString();
                                                    MediAllow = (Math.Round(Convert.ToDecimal(MediAllow), 2, MidpointRounding.AwayFromZero)).ToString();
                                                    //BasicRAI
                                                    BasicRAI = ((Convert.ToDecimal(basic.ToString()) * Convert.ToDecimal(dtBasicPercent.Rows[0]["RAI"].ToString())) / 100).ToString();
                                                    BasicRAI = (Math.Round(Convert.ToDecimal(BasicRAI), 2, MidpointRounding.AwayFromZero)).ToString();
                                                    //WashingAllow
                                                    WashingAllow = ((Convert.ToDecimal(basic.ToString()) * Convert.ToDecimal(dtBasicPercent.Rows[0]["WashingAllow"].ToString())) / 100).ToString();
                                                    WashingAllow = (Math.Round(Convert.ToDecimal(WashingAllow), 2, MidpointRounding.AwayFromZero)).ToString();
                                                    //Basic_Incentives
                                                    Basic_Incentives = ((Convert.ToDecimal(basic.ToString()) * Convert.ToDecimal(dtBasicPercent.Rows[0]["Incentives"].ToString())) / 100).ToString();
                                                    Basic_Incentives = (Math.Round(Convert.ToDecimal(Basic_Incentives), 2, MidpointRounding.AwayFromZero)).ToString();

                                                }
                                                else
                                                {
                                                    BasicAndDA = "0.00";
                                                    BasicHRA = "0.00";
                                                    ConvAllow = "0.00";
                                                    EduAllow = "0.00";
                                                    MediAllow = "0.00";
                                                    BasicRAI = "0.00";
                                                    WashingAllow = "0.00";

                                                    Basic_Uniform = "0.00";
                                                    Basic_Spl_Allowance = "0.00";
                                                    Basic_Vehicle_Maintenance = "0.00";
                                                    Basic_Communication = "0.00";
                                                    Basic_Journ_Perid_Paper = "0.00";
                                                    Basic_Incentives = "0.00";
                                                }
                                            }

                                            //Hostel Basic Details Get
                                            string query = "";
                                            string basic_Check_Hostel = "0";
                                            basic_Check_Hostel = (Convert.ToDecimal(dt1.Rows[0]["BaseSalary"].ToString())).ToString();
                                            basic_Check_Hostel = (Math.Round(Convert.ToDecimal(basic_Check_Hostel), 2, MidpointRounding.AwayFromZero)).ToString();

                                            //query = "Select * from MstBasicDetHostel where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' and TotalAmt='" + basic_Check_Hostel + "'";
                                            //DataTable dt_Hostel = new DataTable();
                                            //SqlCommand cmd = new SqlCommand(query, con);
                                            //SqlDataAdapter sda = new SqlDataAdapter(cmd);
                                            //con.Open();
                                            //sda.Fill(dt_Hostel);
                                            //con.Close();
                                            //Hostel Basic Details Spilit
                                            //if (EmpType == "4")
                                            //{
                                            //    //Basic Spilit
                                            //    if (Convert.ToDecimal(dt1.Rows[0]["Base"].ToString()) != 0 && dt_Hostel.Rows.Count != 0)
                                            //    {
                                            //        //Basic And DA
                                            //        BasicAndDA = ((Convert.ToDecimal(dt_Hostel.Rows[0]["BasicAndDA"].ToString())) * (Convert.ToDecimal(EmployeeDays.ToString()) + Convert.ToDecimal(NFh.ToString()))).ToString(); //+ Convert.ToDecimal(ThreeSided.ToString()))).ToString();
                                            //        BasicAndDA = (Math.Round(Convert.ToDecimal(BasicAndDA), 2, MidpointRounding.AwayFromZero)).ToString();
                                            //        //Basic HRA
                                            //        BasicHRA = ((Convert.ToDecimal(dt_Hostel.Rows[0]["HRA"].ToString())) * (Convert.ToDecimal(EmployeeDays.ToString()) + Convert.ToDecimal(NFh.ToString()))).ToString(); //+ Convert.ToDecimal(ThreeSided.ToString()))).ToString();
                                            //        BasicHRA = (Math.Round(Convert.ToDecimal(BasicHRA), 2, MidpointRounding.AwayFromZero)).ToString();
                                            //        //ConvAllow
                                            //        ConvAllow = ((Convert.ToDecimal(dt_Hostel.Rows[0]["ConvAllow"].ToString())) * (Convert.ToDecimal(EmployeeDays.ToString()) + Convert.ToDecimal(NFh.ToString()))).ToString(); //+ Convert.ToDecimal(ThreeSided.ToString()))).ToString();
                                            //        ConvAllow = (Math.Round(Convert.ToDecimal(ConvAllow), 2, MidpointRounding.AwayFromZero)).ToString();
                                            //        //EduAllow
                                            //        EduAllow = "0.00";

                                            //        //MediAllow
                                            //        MediAllow = "0.0";

                                            //        //BasicRAI
                                            //        BasicRAI = "0.0";

                                            //        //WashingAllow
                                            //        WashingAllow = ((Convert.ToDecimal(dt_Hostel.Rows[0]["WashingAllow"].ToString())) * (Convert.ToDecimal(EmployeeDays.ToString()) + Convert.ToDecimal(NFh.ToString()))).ToString(); //+ Convert.ToDecimal(ThreeSided.ToString()))).ToString();
                                            //        WashingAllow = (Math.Round(Convert.ToDecimal(WashingAllow), 2, MidpointRounding.AwayFromZero)).ToString();
                                            //    }
                                            //    else
                                            //    {
                                            //        BasicAndDA = "0.00";
                                            //        BasicHRA = "0.00";
                                            //        ConvAllow = "0.00";
                                            //        EduAllow = "0.00";
                                            //        MediAllow = "0.00";
                                            //        BasicRAI = "0.00";
                                            //        WashingAllow = "0.00";
                                            //    }
                                            //}

                                            //saba End
                                            DataTable dteligible = new DataTable();
                                            DataTable dtpf = new DataTable();

                                            Query = "";
                                            Query = Query + "Select PF_per,ESI_per,StaffSalary,StampCg,VDA1,VDA2,Union_val,Spinning,DayIncentive,";
                                            Query = Query + "halfNight,FullNight,ThreeSideAmt,EmployeerPFone,EmployeerPFTwo,EmployeerESI from [NAVEEN_ERP_HR_Payroll]..MstESIPF where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
                                            dtpf = objdata.RptEmployeeMultipleDetails(Query);

                                            Query = "";
                                            Query = Query + "Select (Eligible_ESI)as ElgibleESI,(Eligible_PF) as EligiblePF,'0' as PF_Type from Employee_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and EmpNo='" + EmpNo + "'";
                                            dteligible = objdata.RptEmployeeMultipleDetails(Query);
                                            //txtStamp.Text = dtpf.Rows[0]["StampCg"].ToString();
                                            //if (dtpf.Rows[0]["Union_val"].ToString() == "1")
                                            //{
                                            //    txtunion.Text = dt1.Rows[0]["Unioncharges"].ToString();
                                            //}
                                            //else
                                            //{
                                            //    txtunion.Text = "0";
                                            //}

                                            if (dt1.Rows.Count > 0)
                                            {


                                                //string basic1 = "0.00";                                               

                                                basic = (Math.Round(Convert.ToDecimal(basic), 2, MidpointRounding.AwayFromZero)).ToString();

                                                if (EmpType == "3" || EmpType == "4")
                                                {

                                                    DataTable dt_SPGINC = new DataTable();
                                                    DataTable DT_Emp_Q = new DataTable();
                                                    string SPGIN_AllAmt = "0";

                                                    Query = "";
                                                    Query = Query + "Select * from Employee_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' And MachineID='" + EmpNo + "'";
                                                    DT_Emp_Q = objdata.RptEmployeeMultipleDetails(Query);
                                                    if (DT_Emp_Q.Rows.Count != 0)
                                                    {
                                                        Query = "";
                                                        Query = Query + "Select * from Incentive_Mst where DeptName='" + DT_Emp_Q.Rows[0]["DeptName"].ToString() + "' and Designation='" + DT_Emp_Q.Rows[0]["Designation"].ToString() + "' And Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
                                                        Query = Query + " And Wages='" + DT_Emp_Q.Rows[0]["Wages"].ToString() + "'";
                                                        dt_SPGINC = objdata.RptEmployeeMultipleDetails(Query);
                                                        if (dt_SPGINC.Rows.Count != 0)
                                                        {
                                                            if (dt_SPGINC.Rows[0]["IncAmt"].ToString() != "")
                                                            {
                                                                SPGIN_AllAmt = dt_SPGINC.Rows[0]["IncAmt"].ToString();
                                                            }
                                                            else
                                                            {
                                                                SPGIN_AllAmt = "0";
                                                            }

                                                        }
                                                        else
                                                        {
                                                            SPGIN_AllAmt = dt1.Rows[0]["Alllowance1"].ToString();
                                                        }
                                                    }
                                                    else
                                                    {
                                                        SPGIN_AllAmt = dt1.Rows[0]["Alllowance1"].ToString();
                                                    }

                                                    All1 = ((Convert.ToDecimal(FullNight)) * Convert.ToDecimal(SPGIN_AllAmt)).ToString();
                                                    All1 = (Math.Round(Convert.ToDecimal(All1), 2, MidpointRounding.AwayFromZero)).ToString();
                                                }
                                                else
                                                {

                                                    All1 = ((Convert.ToDecimal(EmployeeDays)) * Convert.ToDecimal(dt1.Rows[0]["Alllowance1"].ToString())).ToString();
                                                    All1 = (Math.Round(Convert.ToDecimal(All1), 2, MidpointRounding.AwayFromZero)).ToString();
                                                }

                                                //txtSAll2.Text = (Convert.ToDecimal(dt1.Rows[0]["Allowance2amt"].ToString()) * Convert.ToDecimal(txtempdays.Text)).ToString();
                                                All2 = ((Convert.ToDecimal(EmployeeDays)) * Convert.ToDecimal(dt1.Rows[0]["Alllowance2"].ToString())).ToString();
                                                All2 = (Math.Round(Convert.ToDecimal(All2), 2, MidpointRounding.AwayFromZero)).ToString();
                                                //txtSded1.Text = (Convert.ToDecimal(dt1.Rows[0]["Deduction1"].ToString()) * Convert.ToDecimal(txtempdays.Text)).ToString();

                                                //Canteen Deduction for Hostel Girls
                                                if (EmpType == "4")
                                                {
                                                    string Candeen_Full_Month_Amt = "0.00"; string Candeen_Minus_Amt = "0.00";
                                                    string Candeen_Final_Amt = "0.00";
                                                    Candeen_Full_Month_Amt = ((Convert.ToDecimal(Work)) * Convert.ToDecimal(dt1.Rows[0]["Deduction1"].ToString())).ToString();
                                                    Candeen_Minus_Amt = ((Convert.ToDecimal(Home)) * Convert.ToDecimal(dt1.Rows[0]["Deduction1"].ToString())).ToString();
                                                    Candeen_Final_Amt = ((Convert.ToDecimal(Candeen_Full_Month_Amt)) - Convert.ToDecimal(Candeen_Minus_Amt)).ToString();
                                                    Ded1 = (Convert.ToDecimal(Candeen_Final_Amt)).ToString();
                                                    Ded1 = (Math.Round(Convert.ToDecimal(Ded1), 2, MidpointRounding.AwayFromZero)).ToString();
                                                }
                                                else
                                                {
                                                    Ded1 = ((Convert.ToDecimal(EmployeeDays)) * Convert.ToDecimal(dt1.Rows[0]["Deduction1"].ToString())).ToString();
                                                    Ded1 = (Math.Round(Convert.ToDecimal(Ded1), 2, MidpointRounding.AwayFromZero)).ToString();
                                                }

                                                //txtSded2.Text = (Convert.ToDecimal(dt1.Rows[0]["Deduction2"].ToString()) * Convert.ToDecimal(txtempdays.Text)).ToString();
                                                ded2 = ((Convert.ToDecimal(EmployeeDays)) * Convert.ToDecimal(dt1.Rows[0]["Deduction2"].ToString())).ToString();
                                                ded2 = (Math.Round(Convert.ToDecimal(ded2), 2, MidpointRounding.AwayFromZero)).ToString();
                                                //lop = ((Convert.ToDecimal(basic) / 30) * Convert.ToDecimal(lopdays)).ToString();
                                                lop = "0.00";
                                                //txtSLOP.Text = (Math.Round(Convert.ToDecimal(txtSLOP.Text), 0, MidpointRounding.AwayFromZero)).ToString();

                                                //if (EmpType == "3") //Regular PF Salary Sum
                                                //{
                                                //    if (Convert.ToDecimal(EmployeeDays) >= Convert.ToDecimal(BasicPFDays))
                                                //    {
                                                //        basicsalary = (Convert.ToDecimal(BasicAndDA) + Convert.ToDecimal(BasicRAI));
                                                //    }
                                                //    else
                                                //    {
                                                //        basicsalary = (Convert.ToDecimal(BasicAndDA) + Convert.ToDecimal(BasicRAI));
                                                //    }
                                                //}

                                                //if (EmpType == "4") //Regular PF Salary Sum
                                                //{
                                                //    if (Convert.ToDecimal(EmployeeDays) >= Convert.ToDecimal(BasicPFDays))
                                                //    {
                                                //        basicsalary = (Convert.ToDecimal(BasicAndDA));
                                                //    }
                                                //    else
                                                //    {
                                                //        basicsalary = (Convert.ToDecimal(BasicAndDA));
                                                //    }
                                                //}

                                                //if (EmpType == "4") //Regular PF Salary Sum
                                                //{
                                                //    if (Convert.ToDecimal(EmployeeDays) >= Convert.ToDecimal(BasicPFDays))
                                                //    {
                                                //        basicsalary = (Convert.ToDecimal(BasicAndDA));
                                                //    }
                                                //    else
                                                //    {
                                                //        basicsalary = (Convert.ToDecimal(BasicAndDA));
                                                //    }
                                                //}

                                                if (EmpType == "3" || EmpType == "4") //Regular PF Salary Sum
                                                {
                                                    basicsalary = (Convert.ToDecimal(BasicAndDA) + Convert.ToDecimal(Basic_Spl_Allowance));
                                                }

                                                if (dteligible.Rows[0]["EligiblePF"].ToString() == "1")
                                                {
                                                    if (dteligible.Rows[0]["PF_Type"].ToString() == "1")
                                                    {
                                                        PF_salary = "1";
                                                        if (Convert.ToDecimal(basicsalary) >= Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString()))
                                                        {
                                                            PFS = ((Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString()) * Convert.ToDecimal(dtpf.Rows[0]["PF_per"].ToString())) / 100).ToString();
                                                            PFS = (Math.Round(Convert.ToDecimal(PFS), 0, MidpointRounding.AwayFromZero)).ToString();

                                                            //Employeer PF
                                                            EmployeerPFTwo = ((Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString()) * Convert.ToDecimal(dtpf.Rows[0]["EmployeerPFTwo"].ToString())) / 100).ToString();
                                                            EmployeerPFTwo = (Math.Round(Convert.ToDecimal(EmployeerPFTwo), 0, MidpointRounding.AwayFromZero)).ToString();

                                                            //EmployeerPFOne = ((Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString()) * Convert.ToDecimal(dtpf.Rows[0]["EmployeerPFone"].ToString())) / 100).ToString();
                                                            EmployeerPFOne = (Convert.ToDecimal(PFS) - Convert.ToDecimal(EmployeerPFTwo)).ToString();
                                                            EmployeerPFOne = (Math.Round(Convert.ToDecimal(EmployeerPFOne), 0, MidpointRounding.AwayFromZero)).ToString();
                                                        }
                                                        else
                                                        {
                                                            decimal PF_val = (Convert.ToDecimal(basicsalary));
                                                            PFS = ((PF_val * Convert.ToDecimal(dtpf.Rows[0]["PF_per"].ToString())) / 100).ToString();
                                                            PFS = (Math.Round(Convert.ToDecimal(PFS), 0, MidpointRounding.AwayFromZero)).ToString();

                                                            //Employeer PF
                                                            EmployeerPFTwo = ((PF_val * Convert.ToDecimal(dtpf.Rows[0]["EmployeerPFTwo"].ToString())) / 100).ToString();
                                                            EmployeerPFTwo = (Math.Round(Convert.ToDecimal(EmployeerPFTwo), 0, MidpointRounding.AwayFromZero)).ToString();

                                                            //EmployeerPFOne = ((PF_val * Convert.ToDecimal(dtpf.Rows[0]["EmployeerPFone"].ToString())) / 100).ToString();
                                                            EmployeerPFOne = (Convert.ToDecimal(PFS) - Convert.ToDecimal(EmployeerPFTwo)).ToString();
                                                            EmployeerPFOne = (Math.Round(Convert.ToDecimal(EmployeerPFOne), 0, MidpointRounding.AwayFromZero)).ToString();
                                                        }
                                                    }
                                                    else
                                                    {
                                                        PF_salary = "0";
                                                        //decimal PF_val = (Convert.ToDecimal(basicsalary));
                                                        //PFS = ((PF_val * Convert.ToDecimal(dtpf.Rows[0]["PF_per"].ToString())) / 100).ToString();
                                                        //PFS = (Math.Round(Convert.ToDecimal(PFS), 0, MidpointRounding.AwayFromZero)).ToString();
                                                        if (Convert.ToDecimal(basicsalary) >= Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString()))
                                                        {
                                                            PFS = ((Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString()) * Convert.ToDecimal(dtpf.Rows[0]["PF_per"].ToString())) / 100).ToString();
                                                            PFS = (Math.Round(Convert.ToDecimal(PFS), 0, MidpointRounding.AwayFromZero)).ToString();

                                                            //Employeer PF
                                                            EmployeerPFTwo = ((Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString()) * Convert.ToDecimal(dtpf.Rows[0]["EmployeerPFTwo"].ToString())) / 100).ToString();
                                                            EmployeerPFTwo = (Math.Round(Convert.ToDecimal(EmployeerPFTwo), 0, MidpointRounding.AwayFromZero)).ToString();

                                                            //EmployeerPFOne = ((Convert.ToDecimal(dtpf.Rows[0]["StaffSalary"].ToString()) * Convert.ToDecimal(dtpf.Rows[0]["EmployeerPFone"].ToString())) / 100).ToString();
                                                            EmployeerPFOne = (Convert.ToDecimal(PFS) - Convert.ToDecimal(EmployeerPFTwo)).ToString();
                                                            EmployeerPFOne = (Math.Round(Convert.ToDecimal(EmployeerPFOne), 0, MidpointRounding.AwayFromZero)).ToString();
                                                        }
                                                        else
                                                        {
                                                            decimal PF_val = (Convert.ToDecimal(basicsalary));
                                                            PFS = ((PF_val * Convert.ToDecimal(dtpf.Rows[0]["PF_per"].ToString())) / 100).ToString();
                                                            PFS = (Math.Round(Convert.ToDecimal(PFS), 0, MidpointRounding.AwayFromZero)).ToString();

                                                            //Employeer PF
                                                            EmployeerPFTwo = ((PF_val * Convert.ToDecimal(dtpf.Rows[0]["EmployeerPFTwo"].ToString())) / 100).ToString();
                                                            EmployeerPFTwo = (Math.Round(Convert.ToDecimal(EmployeerPFTwo), 0, MidpointRounding.AwayFromZero)).ToString();

                                                            //EmployeerPFOne = ((PF_val * Convert.ToDecimal(dtpf.Rows[0]["EmployeerPFone"].ToString())) / 100).ToString();
                                                            EmployeerPFOne = (Convert.ToDecimal(PFS) - Convert.ToDecimal(EmployeerPFTwo)).ToString();
                                                            EmployeerPFOne = (Math.Round(Convert.ToDecimal(EmployeerPFOne), 0, MidpointRounding.AwayFromZero)).ToString();
                                                        }
                                                    }
                                                    //PF_salary = "0";
                                                    //PFS = dt1.Rows[0]["PFS"].ToString();
                                                    //decimal PF_val = (Convert.ToDecimal(dt1.Rows[0]["PFS"].ToString()));
                                                    //pfAmt = ((PF_val * Convert.ToDecimal(dtpf.Rows[0]["PF_per"].ToString())) / 100).ToString();
                                                    //pfAmt = (Math.Round(Convert.ToDecimal(pfAmt), 0, MidpointRounding.AwayFromZero)).ToString();
                                                }
                                                else
                                                {
                                                    PFS = "0";
                                                    EmployeerPFOne = "0";
                                                    EmployeerPFTwo = "0";
                                                }

                                                HalfNight_Amt = "0.00";
                                                FullNight_Amt = "0.00";
                                                DayIncentive = "0.00";
                                                SpinningAmt = "0.00";
                                                ThreeSided_Amt = "0.00";
                                                if (EmpType == "3" || EmpType == "4") //OT Days Amount
                                                {
                                                    ThreeSided_Amt = (Convert.ToDecimal(dt1.Rows[0]["BaseSalary"].ToString()) * Convert.ToDecimal(ThreeSided.ToString())).ToString();
                                                    ThreeSided_Amt = (Math.Round(Convert.ToDecimal(ThreeSided_Amt), 2, MidpointRounding.ToEven)).ToString();
                                                }

                                                //Regular Labour Full Night Incentive Calculate
                                                //if (EmpType == "3")
                                                //{
                                                //    FullNight_Amt = (Convert.ToDecimal(FullNight.ToString()) * Convert.ToDecimal("15".ToString())).ToString();
                                                //    FullNight_Amt = (Math.Round(Convert.ToDecimal(FullNight_Amt), 2, MidpointRounding.ToEven)).ToString();
                                                //}
                                                //if (EmpType == "4")
                                                //{
                                                //    FullNight_Amt = (Convert.ToDecimal(FullNight.ToString()) * Convert.ToDecimal("20".ToString())).ToString();
                                                //    FullNight_Amt = (Math.Round(Convert.ToDecimal(FullNight_Amt), 2, MidpointRounding.ToEven)).ToString();
                                                //}


                                                //Regular Labour DayIncentive Calculate
                                                DataTable dtIncentive = new DataTable();
                                                DataTable dtIncentive_Month = new DataTable();
                                                Query = "";
                                                Query = Query + "Select Ccode,Lcode,WorkerDays,WorkerAmt,MonthDays from [" + SessionEpay + "]..WorkerIncentive_mst where Ccode='" + SessionCcode + "' ";
                                                Query = Query + "and Lcode='" + SessionLcode + "' And MonthDays='" + Month_Total_days.ToString() + "' order by WorkerDays Asc";
                                                dtIncentive = objdata.RptEmployeeMultipleDetails(Query);

                                                Query = "";
                                                Query = Query + "Select Amt,WDays,HAllowed,OTDays,NFHDays,CalWDays,CalHAllowed,CalOTDays,CalNFHDays,NFHWorkDays,CalNFHWorkDays ";
                                                Query = Query + "from [" + SessionEpay + "]..HostelIncentive where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' order by Amt Desc ";
                                                dtIncentive_Month = objdata.RptEmployeeMultipleDetails(Query);

                                                string Eligible_Day_Incnt_Tot_Days = "0";
                                                string Amt_Calculate_Day_Inc_Tot_Days = "0";
                                                string WagesType_IF = "";
                                                if (SessionUserType == "2")
                                                {
                                                    WagesType_IF = "2";
                                                }
                                                else
                                                {
                                                    WagesType_IF = "2";
                                                }
                                                if (EmpType == "3" && WagesType_IF.ToString() == "2")
                                                {
                                                    if (EmpNo == "REG10201410136")
                                                    {
                                                        EmpNo = EmpNo;
                                                    }
                                                    //Get NFH Working Days
                                                    DataTable NFH_Work_Days_DT = new DataTable();
                                                    query = "Select * from [" + SessionEpay + "]..AttenanceDetails where EmpNo='" + EmpNo + "' and " +
                                                         " Months='" + ddlMonth.Text + "' and FinancialYear='" + ddlFinYear.SelectedValue + "' and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'" +
                                                         " and convert(datetime,FromDate,105) = convert(datetime,'" + txtFromDate.Text + "',105) and convert(datetime, ToDate, 105) = convert(datetime, '" + txtToDate.Text + "', 105)";
                                                    NFH_Work_Days_DT = objdata.RptEmployeeMultipleDetails(query);

                                                    string NFH_Worked_Days = "0";

                                                    if (NFH_Work_Days_DT.Rows.Count != 0) { NFH_Worked_Days = NFH_Work_Days_DT.Rows[0]["NFH_Work_Days_Incentive"].ToString(); }

                                                    //Eligible Total Days Count
                                                    if (dtIncentive_Month.Rows[0]["WDays"].ToString().ToUpper() == "true".ToUpper())
                                                    {
                                                        Eligible_Day_Incnt_Tot_Days = (Convert.ToDecimal(Eligible_Day_Incnt_Tot_Days) + Convert.ToDecimal(EmployeeDays)).ToString();
                                                    }
                                                    if (dtIncentive_Month.Rows[0]["HAllowed"].ToString().ToUpper() == "true".ToUpper())
                                                    {
                                                        Eligible_Day_Incnt_Tot_Days = (Convert.ToDecimal(Eligible_Day_Incnt_Tot_Days) + Convert.ToDecimal(cl)).ToString();
                                                    }
                                                    if (dtIncentive_Month.Rows[0]["OTDays"].ToString().ToUpper() == "true".ToUpper())
                                                    {
                                                        Eligible_Day_Incnt_Tot_Days = (Convert.ToDecimal(Eligible_Day_Incnt_Tot_Days) + Convert.ToDecimal(ThreeSided)).ToString();
                                                    }
                                                    if (dtIncentive_Month.Rows[0]["NFHDays"].ToString().ToUpper() == "true".ToUpper())
                                                    {
                                                        Eligible_Day_Incnt_Tot_Days = (Convert.ToDecimal(Eligible_Day_Incnt_Tot_Days) + Convert.ToDecimal(NFh)).ToString();
                                                    }
                                                    if (dtIncentive_Month.Rows[0]["NFHWorkDays"].ToString().ToUpper() == "true".ToUpper())
                                                    {
                                                        Eligible_Day_Incnt_Tot_Days = (Convert.ToDecimal(Eligible_Day_Incnt_Tot_Days) + Convert.ToDecimal(NFH_Worked_Days)).ToString();
                                                    }
                                                    //Attn Total Days Count in Multiple Inct. Amount
                                                    if (dtIncentive_Month.Rows[0]["CalWDays"].ToString().ToUpper() == "true".ToUpper())
                                                    {
                                                        Amt_Calculate_Day_Inc_Tot_Days = (Convert.ToDecimal(Amt_Calculate_Day_Inc_Tot_Days) + Convert.ToDecimal(EmployeeDays)).ToString();
                                                    }
                                                    if (dtIncentive_Month.Rows[0]["CalHAllowed"].ToString().ToUpper() == "true".ToUpper())
                                                    {
                                                        Amt_Calculate_Day_Inc_Tot_Days = (Convert.ToDecimal(Amt_Calculate_Day_Inc_Tot_Days) + Convert.ToDecimal(cl)).ToString();
                                                    }
                                                    if (dtIncentive_Month.Rows[0]["CalOTDays"].ToString().ToUpper() == "true".ToUpper())
                                                    {
                                                        Amt_Calculate_Day_Inc_Tot_Days = (Convert.ToDecimal(Amt_Calculate_Day_Inc_Tot_Days) + Convert.ToDecimal(ThreeSided)).ToString();
                                                    }
                                                    if (dtIncentive_Month.Rows[0]["CalNFHDays"].ToString().ToUpper() == "true".ToUpper())
                                                    {
                                                        Amt_Calculate_Day_Inc_Tot_Days = (Convert.ToDecimal(Amt_Calculate_Day_Inc_Tot_Days) + Convert.ToDecimal(NFh)).ToString();
                                                    }
                                                    if (dtIncentive_Month.Rows[0]["CalNFHWorkDays"].ToString().ToUpper() == "true".ToUpper())
                                                    {
                                                        Amt_Calculate_Day_Inc_Tot_Days = (Convert.ToDecimal(Amt_Calculate_Day_Inc_Tot_Days) + Convert.ToDecimal(NFH_Worked_Days)).ToString();
                                                    }
                                                    //
                                                    if ((Convert.ToDecimal(Month_Total_days.ToString())) <= (Convert.ToDecimal(Eligible_Day_Incnt_Tot_Days.ToString())))
                                                    {
                                                        if (dtIncentive_Month.Rows.Count != 0)
                                                        {
                                                            DayIncentive = dtIncentive_Month.Rows[0][0].ToString();
                                                        }
                                                        else
                                                        {
                                                            DayIncentive = "0.00";
                                                        }
                                                    }
                                                    else if ((Convert.ToDecimal(31) - Convert.ToDecimal(1)) <= (Convert.ToDecimal(Eligible_Day_Incnt_Tot_Days.ToString())))
                                                    {
                                                        if (dtIncentive_Month.Rows.Count != 0)
                                                        {
                                                            DayIncentive = dtIncentive_Month.Rows[0][0].ToString();
                                                        }
                                                        else
                                                        {
                                                            DayIncentive = "0.00";
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (Convert.ToDecimal(dtIncentive.Rows[0]["WorkerDays"].ToString()) <= (Convert.ToDecimal(Eligible_Day_Incnt_Tot_Days.ToString())))
                                                        {
                                                            DayIncentive = dtIncentive.Rows[0]["WorkerAmt"].ToString();
                                                        }
                                                        else
                                                        {
                                                            DayIncentive = "0.00";
                                                        }
                                                    }
                                                    if (Convert.ToDecimal(DayIncentive.ToString()) > 0)
                                                    {
                                                        //Amt_Calculate_Day_Inc_Tot_Days = (Convert.ToDecimal(Amt_Calculate_Day_Inc_Tot_Days) + Convert.ToDecimal(NFH_Worked_Days)).ToString();

                                                        DayIncentive = (Convert.ToDecimal(DayIncentive.ToString()) * (Convert.ToDecimal(Amt_Calculate_Day_Inc_Tot_Days.ToString()))).ToString();
                                                        DayIncentive = (Math.Round(Convert.ToDecimal(DayIncentive), 2, MidpointRounding.ToEven)).ToString();
                                                    }
                                                }

                                                //OT Hours Amt calculate    ....Tomorrow Continue...
                                                if (EmpType == "5")
                                                {
                                                    OTHoursAmtNew_Str = (Convert.ToDecimal(dt1.Rows[0]["BaseSalary"].ToString()) / Convert.ToDecimal(8)).ToString();
                                                    OTHoursAmtNew_Str = (Convert.ToDecimal(OTHoursAmtNew_Str.ToString()) * Convert.ToDecimal(OTHoursNew_Str.ToString())).ToString();
                                                    OTHoursAmtNew_Str = (Math.Round(Convert.ToDecimal(OTHoursAmtNew_Str), 2, MidpointRounding.ToEven)).ToString();
                                                }

                                                //Civil 4th Week Day Attn. Incentive
                                                if (EmpType == "5")
                                                {
                                                    if (ChkCivilIncentive.Checked == true)
                                                    {
                                                        string DelCivil = "Delete from [" + SessionEpay + "]..SalaryDetails where EmpNo='" + EmpNo + "' and " +
                                                             "Month='" + ddlMonth.Text + "' and FinancialYear='" + ddlFinYear.SelectedValue + "' and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'" +
                                                             " and convert(datetime,FromDate,105) = convert(datetime,'" + txtFromDate.Text + "',105) and convert(datetime, ToDate, 105) = convert(datetime, '" + txtToDate.Text + "', 105)";
                                                        con.Open();
                                                        SqlCommand cmd_verifyCivil1 = new SqlCommand(DelCivil, con);
                                                        cmd_verifyCivil1.ExecuteNonQuery();

                                                        //query = "Select sum(WorkedDays) as CWorkDays from SalaryDetails where EmpNo='" + EmpNo + "' and " +
                                                        //"Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' and Month='" + ddlMonth.Text + "' and " +
                                                        //"FinancialYear='" + ddlFinYear.SelectedValue + "' and convert(datetime,FromDate,105) >= convert(datetime,'" + txtIstWeekDate.Text + "',105) and convert(datetime, FromDate, 105) <= convert(datetime, '" + txtLastWeekDate.Text + "', 105)";

                                                        //eAlert Civil Incentive Days
                                                        query = "Select Incent_Days as CWorkDays from [" + SessionEpay + "]..eAlert_Civil_Incent_Days_Det where EmpNo='" + EmpNo + "' and " +
                                                        "Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' and Month='" + ddlMonth.Text + "' and " +
                                                        "FinancialYear='" + ddlFinYear.SelectedValue + "' and convert(datetime,FromDate,105) = convert(datetime,'" + txtIstWeekDate.Text + "',105) and convert(datetime, ToDate, 105) = convert(datetime, '" + txtLastWeekDate.Text + "', 105)";

                                                        DataTable dt_Civil = new DataTable();
                                                        SqlCommand cmd1 = new SqlCommand(query, con);
                                                        SqlDataAdapter sda1 = new SqlDataAdapter(cmd1);
                                                        sda1.Fill(dt_Civil);

                                                        //Get Civil Incentive Details
                                                        query = "Select * from [" + SessionEpay + "]..CivilIncentive where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
                                                        DataTable dt_CivilIncentive = new DataTable();
                                                        SqlCommand cmd_CivilIncen = new SqlCommand(query, con);
                                                        SqlDataAdapter sda_CivilIncen = new SqlDataAdapter(cmd_CivilIncen);
                                                        sda_CivilIncen.Fill(dt_CivilIncentive);
                                                        con.Close();
                                                        string Civil_Eligible_Days = "0";
                                                        string Civil_Incentive_Amount = "0.0";
                                                        if (dt_CivilIncentive.Rows.Count != 0)
                                                        {
                                                            Civil_Eligible_Days = dt_CivilIncentive.Rows[0]["ElbDays"].ToString();
                                                            Civil_Incentive_Amount = dt_CivilIncentive.Rows[0]["Amt"].ToString();
                                                        }

                                                        string Current_Worked_Days = "0";
                                                        //if (dt_Civil.Rows.Count != 0) { Current_Worked_Days = (Convert.ToDecimal(EmployeeDays.ToString()) + Convert.ToDecimal(dt_Civil.Rows[0]["CWorkDays"].ToString())).ToString(); }
                                                        if (dt_Civil.Rows.Count != 0) { Current_Worked_Days = (Convert.ToDecimal(0) + Convert.ToDecimal(dt_Civil.Rows[0]["CWorkDays"].ToString())).ToString(); }
                                                        if (Convert.ToDecimal(Civil_Eligible_Days) <= Convert.ToDecimal(Current_Worked_Days))
                                                        {
                                                            //string Current_Worked_Days = (Convert.ToDecimal(EmployeeDays.ToString()) + Convert.ToDecimal(dt_Civil.Rows[0]["CWorkDays"].ToString())).ToString();
                                                            DayIncentive = (Convert.ToDecimal(Civil_Incentive_Amount) * (Convert.ToDecimal(Current_Worked_Days.ToString()))).ToString();
                                                            DayIncentive = (Math.Round(Convert.ToDecimal(DayIncentive), 2, MidpointRounding.ToEven)).ToString();
                                                        }
                                                        else
                                                        {
                                                            DayIncentive = "0.00";
                                                        }

                                                    }
                                                    else
                                                    {
                                                        DayIncentive = "0.00";
                                                    }


                                                }

                                                string ESI_Basic_Salary = "0.00";
                                                if (EmpType == "3" || EmpType == "4")
                                                {
                                                    ESI_Basic_Salary = (Convert.ToDecimal(BasicAndDA) + Convert.ToDecimal(Basic_Spl_Allowance) + Convert.ToDecimal(BasicHRA) + Convert.ToDecimal(Basic_Uniform)).ToString();
                                                }
                                                if (dteligible.Rows[0]["ElgibleESI"].ToString() == "1")
                                                {
                                                    decimal ESI_val = (Convert.ToDecimal(ESI_Basic_Salary));
                                                    //decimal ESI_val = (Convert.ToDecimal(BasicAndDA) + Convert.ToDecimal(BasicHRA));
                                                    ESI = ((ESI_val * Convert.ToDecimal(dtpf.Rows[0]["ESI_per"].ToString())) / 100).ToString();
                                                    //ESI = (Math.Round(Convert.ToDecimal(ESI), 2, MidpointRounding.ToEven)).ToString();
                                                    int myInt = (int)Math.Ceiling(Convert.ToDecimal(ESI));
                                                    ESI = (myInt).ToString();

                                                    //string[] split_val = ESI.Split('.');
                                                    //string Ist = split_val[0].ToString();
                                                    //string IInd = split_val[1].ToString();

                                                    //if (Convert.ToInt32(IInd) > 0)
                                                    //{
                                                    //    ESI = (Convert.ToInt32(Ist) + 1).ToString();
                                                    //}
                                                    //else
                                                    //{
                                                    //    ESI = Ist;
                                                    //}

                                                    //Employeer ESI
                                                    EmployeerESI = ((ESI_val * Convert.ToDecimal(dtpf.Rows[0]["EmployeerESI"].ToString())) / 100).ToString();
                                                    EmployeerESI = (Math.Round(Convert.ToDecimal(EmployeerESI), 2, MidpointRounding.ToEven)).ToString();
                                                    //myInt = (int)Math.Ceiling(Convert.ToDecimal(EmployeerESI));
                                                    //EmployeerESI = (myInt).ToString();

                                                }
                                                else
                                                {
                                                    ESI = "0";
                                                    EmployeerESI = "0";
                                                }
                                                stamp = "0";
                                                DataTable dt_OT = new DataTable();
                                                string dt_ot1 = "";
                                                Query = "";
                                                Query = Query + "Select netAmount from [" + SessionEpay + "]..OverTime where EmpNo='" + EmpNo + "' and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and Month='" + Mont + "' and ";
                                                Query = Query + "FromDate=convert(Datetime, '" + MyDate1 + "', 105) and ToDate = Convert(Datetime, '" + MyDate2 + "', 105)";
                                                dt_OT = objdata.RptEmployeeMultipleDetails(Query);
                                                if (dt_OT.Rows.Count > 0) { dt_ot1 = dt_OT.Rows[0]["netAmount"].ToString(); }
                                                if (dt_ot1.Trim() != "")
                                                {
                                                    OTDays = dt_ot1.ToString();
                                                }
                                                else
                                                {
                                                    OTDays = "0";
                                                }
                                                if (EmpType != "5")
                                                {
                                                    string Basic_Spilit_Sum = "0.00";
                                                    Basic_Spilit_Sum = (Convert.ToDecimal(BasicAndDA) + Convert.ToDecimal(BasicHRA) + Convert.ToDecimal(ConvAllow) + Convert.ToDecimal(EduAllow) + Convert.ToDecimal(MediAllow) + Convert.ToDecimal(BasicRAI) + Convert.ToDecimal(WashingAllow)).ToString();
                                                    Basic_Spilit_Sum = (Convert.ToDecimal(Basic_Spilit_Sum) + Convert.ToDecimal(Basic_Spl_Allowance) + Convert.ToDecimal(Basic_Uniform) + Convert.ToDecimal(Basic_Vehicle_Maintenance) + Convert.ToDecimal(Basic_Communication) + Convert.ToDecimal(Basic_Journ_Perid_Paper) + Convert.ToDecimal(Basic_Incentives)).ToString();
                                                    TotalEarnings = (Convert.ToDecimal(Basic_Spilit_Sum) + Convert.ToDecimal(All1) + Convert.ToDecimal(All2) + Convert.ToDecimal(All3) + Convert.ToDecimal(Al4) + Convert.ToDecimal(OTDays) + Convert.ToDecimal(All5) + Convert.ToDecimal(DayIncentive) + Convert.ToDecimal(ThreeSided_Amt)).ToString();
                                                }
                                                else
                                                {
                                                    TotalEarnings = (Convert.ToDecimal(basic) + Convert.ToDecimal(All1) + Convert.ToDecimal(All2) + Convert.ToDecimal(All3) + Convert.ToDecimal(Al4) + Convert.ToDecimal(OTDays) + Convert.ToDecimal(All5) + Convert.ToDecimal(DayIncentive) + Convert.ToDecimal(OTHoursAmtNew_Str)).ToString();
                                                }
                                                //TotalEarnings = (Convert.ToDecimal(basic) + Convert.ToDecimal(All1) + Convert.ToDecimal(All2) + Convert.ToDecimal(All3) + Convert.ToDecimal(Al4) + Convert.ToDecimal(OTDays) + Convert.ToDecimal(All5) + Convert.ToDecimal(DayIncentive)).ToString();
                                                TotalEarnings = (Math.Round(Convert.ToDecimal(TotalEarnings), 2, MidpointRounding.ToEven)).ToString();
                                                TotalDeductions = (Convert.ToDecimal(PFS) + Convert.ToDecimal(ESI) + Convert.ToDecimal(Advance) + Convert.ToDecimal(stamp) + Convert.ToDecimal(Ded1) + Convert.ToDecimal(ded2) + Convert.ToDecimal(ded3) + Convert.ToDecimal(ded4) + Convert.ToDecimal(ded5) + Convert.ToDecimal(DedOthers1) + Convert.ToDecimal(DedOthers2)).ToString();
                                                TotalDeductions = (Math.Round(Convert.ToDecimal(TotalDeductions), 2, MidpointRounding.ToEven)).ToString();
                                                NetPay = (Convert.ToDecimal(TotalEarnings) - Convert.ToDecimal(TotalDeductions)).ToString();
                                                NetPay = (Math.Round(Convert.ToDecimal(NetPay), 0, MidpointRounding.AwayFromZero)).ToString();

                                                if (Convert.ToDecimal(NetPay) < 0)
                                                {
                                                    NetPay = "0";
                                                }
                                                if (SalarythroughType == "2")
                                                {
                                                    RoundOffNetPay = NetPay;
                                                }
                                                else
                                                {
                                                    double d1 = Convert.ToDouble(NetPay.ToString());
                                                    int rounded1 = ((int)((d1 + 5) / 10)) * 10;  // Output is 20
                                                    RoundOffNetPay = rounded1.ToString();
                                                }
                                                Words = NumerictoNumber(Convert.ToInt32(RoundOffNetPay), isUK).ToString() + " " + "Only";

                                            }
                                        }
                                    }

                                    if (!ErrVerify)
                                    {
                                        string pfEligible = "";
                                        Query = "";
                                        Query = Query + "Select Eligible_PF from Employee_Mst where EmpNo='" + EmpNo + "' and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                                        dt_Others = objdata.RptEmployeeMultipleDetails(Query);
                                        if (dt_Others.Rows.Count > 0) { pfEligible = dt_Others.Rows[0]["Eligible_PF"].ToString(); }
                                        //pfEligible = objdata.PF_Eligible_Salary(EmpNo, SessionCcode, SessionLcode);
                                        DateTime MyDate = new DateTime();
                                        objSal.TotalWorkingDays = Work;
                                        objSal.NFh = NFh;
                                        objSal.Lcode = SessionLcode;
                                        objSal.Ccode = SessionCcode;
                                        objSal.ApplyLeaveDays = lopdays;
                                        objSal.GrossEarnings = TotalEarnings;
                                        objSal.TotalDeduction = TotalDeductions;
                                        objSal.NetPay = NetPay;
                                        objSal.RoundOffNetPay = RoundOffNetPay;
                                        objSal.Words = Words;
                                        objSal.AvailableDays = EmployeeDays;
                                        objSal.SalaryDate = txtTransDate.Text;
                                        objSal.work = EmployeeDays;
                                        objSal.weekoff = WeekOff;
                                        objSal.CL = cl;
                                        objSal.FixedBase = basic;
                                        objSal.FixedFDA = "0.00";
                                        objSal.FixedFRA = "0.00";
                                        objSal.HomeTown = "0.00";
                                        objSal.HalfNightAmt = HalfNight_Amt;
                                        objSal.FullNightAmt = FullNight_Amt;
                                        objSal.ThreesidedAmt = ThreeSided_Amt;
                                        objSal.SpinningAmt = SpinningAmt;
                                        objSal.DayIncentive = DayIncentive;
                                        MyDate = DateTime.ParseExact(objSal.SalaryDate, "dd/MM/yyyy", null);
                                        //if (EmpType == "1")
                                        //{
                                        objSal.BasicAndDA = basic;
                                        objSal.HRA = "0";
                                        objSal.FDA = "0";
                                        objSal.VDA = "0";
                                        objSal.OT = "0";
                                        objSal.Allowances1 = All1;
                                        objSal.Allowances2 = All2;
                                        objSal.Allowances3 = All3;
                                        objSal.Allowances4 = Al4;
                                        objSal.Allowances5 = All5;
                                        objSal.Deduction1 = Ded1;
                                        objSal.Deduction2 = ded2;
                                        objSal.Deduction3 = ded3;
                                        objSal.Deduction4 = ded4;
                                        objSal.Deduction5 = ded5;
                                        objSal.ProvidentFund = PFS;
                                        objSal.ESI = ESI;
                                        objSal.Stamp = "0";
                                        objSal.Advance = Advance;
                                        objSal.LossofPay = lop;
                                        objSal.OT = OTDays;
                                        objSal.LOPDays = lopdays;

                                        //Basic Spilit Det
                                        objSal.BasicDA = BasicAndDA;
                                        objSal.Basic_HRA = BasicHRA;
                                        objSal.Conv_Allow = ConvAllow;
                                        objSal.Edu_Allow = EduAllow;
                                        objSal.Medi_Allow = MediAllow;
                                        objSal.Basic_RAI = BasicRAI;
                                        objSal.Washing_Allow = WashingAllow;

                                        objSal.Basic_Spl_Allowance = Basic_Spl_Allowance;
                                        objSal.Basic_Uniform = Basic_Uniform;
                                        objSal.Basic_Vehicle_Maintenance = Basic_Vehicle_Maintenance;
                                        objSal.Basic_Communication = Basic_Communication;
                                        objSal.Basic_Journ_Perid_Paper = Basic_Journ_Perid_Paper;
                                        objSal.Basic_Incentives = Basic_Incentives;
                                        objSal.Basic_Incentive_Text = Basic_Incentive_Text;

                                        if (pfEligible == "1")
                                        {
                                            objSal.PfSalary = PFS;
                                            objSal.Emp_PF = PFS;
                                        }
                                        else
                                        {
                                            objSal.PfSalary = "0.00";
                                            objSal.Emp_PF = "0.00";
                                        }

                                        //Sub-Staff OT Hours Set
                                        objSal.OTHoursAmt = OTHoursAmtNew_Str;
                                        objSal.OTHoursNew = OTHoursNew_Str;
                                        objSal.Leave_Credit_Check = Leaver_Credit_Status;

                                        objSal.Fixed_Work_Days = Fixed_Work_Days;
                                        objSal.WH_Work_Days = WH_Work_Days;

                                        //Deduction Others
                                        objSal.Ded_Others1 = DedOthers1;
                                        objSal.Ded_Others2 = DedOthers2;

                                        //Employeer PF And ESI
                                        objSal.EmployeerPFone = EmployeerPFOne;
                                        objSal.EmployeerPFTwo = EmployeerPFTwo;
                                        objSal.EmployeerESI = EmployeerESI;

                                        objSal.Leave_Credit_Days = Leave_Credit_Days_Month;
                                        objSal.Leave_Credit_Add = Leave_Credit_Add_Minus;
                                        objSal.Leave_Credit_Type = Leave_Credit_Type;

                                        //PassFlag = true;

                                        //Check Salary Conformation
                                        DataTable Sal_Confm_DT = new DataTable();
                                        string Sal_Conform_qry = "Select * from [" + SessionEpay + "]..SalaryDetails where EmpNo='" + EmpNo + "' and " +
                                                     "Month='" + ddlMonth.Text + "' and FinancialYear='" + ddlFinYear.SelectedValue + "' and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'" +
                                                     " and convert(datetime,FromDate,105) = convert(datetime,'" + txtFromDate.Text + "',105)" +
                                                     " and convert(datetime, ToDate, 105) = convert(datetime, '" + txtToDate.Text + "', 105) And Salary_Conform='1'";
                                        Sal_Confm_DT = objdata.RptEmployeeMultipleDetails(Sal_Conform_qry);
                                        if (Sal_Confm_DT.Rows.Count == 0)
                                        {
                                            PassFlag = true;
                                        }
                                        else
                                        {
                                            PassFlag = false;
                                        }

                                    }
                                    if (PassFlag == true)
                                    {
                                        if (Updateval == "0")
                                        {
                                            string Del2 = "Delete from [" + SessionEpay + "]..SalaryDetails where EmpNo='" + EmpNo + "' and " +
                                                     "Month='" + ddlMonth.Text + "' and FinancialYear='" + ddlFinYear.SelectedValue + "' and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'" +
                                                     " and convert(datetime,FromDate,105) = convert(datetime,'" + txtFromDate.Text + "',105) and convert(datetime, ToDate, 105) = convert(datetime, '" + txtToDate.Text + "', 105)";
                                            //cn.Open();
                                            SqlCommand cmd_verify3 = new SqlCommand(Del2, cn);
                                            cmd_verify3.ExecuteNonQuery();
                                        }
                                        else if (Updateval == "1")
                                        {
                                            string Del = "Delete from [" + SessionEpay + "]..SalaryDetails where EmpNo='" + EmpNo + "' and " +
                                                     "Month='" + ddlMonth.Text + "' and FinancialYear='" + ddlFinYear.SelectedValue + "' and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'" +
                                                     " and convert(datetime,FromDate,105) = convert(datetime,'" + txtFromDate.Text + "',105) and convert(datetime, ToDate, 105) = convert(datetime, '" + txtToDate.Text + "', 105)";
                                            //cn.Open();
                                            SqlCommand cmd_verify1 = new SqlCommand(Del, cn);
                                            cmd_verify1.ExecuteNonQuery();
                                            MyDate = DateTime.ParseExact(objSal.SalaryDate, "dd/MM/yyyy", null);

                                            TempDate = Convert.ToDateTime(txtTransDate.Text).AddMonths(0).ToShortDateString();
                                            TransDate = DateTime.ParseExact(TempDate, "dd/MM/yyyy", null);

                                            //Get Basic Salary for Salary Master
                                            objSal.BasicforSM = Basic_For_SM;

                                            if (EmpType == "5")
                                            {
                                                BasicAndDA = basic;
                                            }

                                            Query = "";
                                            Query = Query = "Insert into [" + SessionEpay + "]..SalaryDetails(EmpNo,MachineNo,ExisistingCode,FromBankACNo,FromBankName,FromBranch,";
                                            Query = Query + "ToBankACNo,ToBankName,ToBranch,Cash,Totalworkingdays,BasicandDA,ProvidentFund,HRA,ESI,Conveyance,ProfessionalTax,";
                                            Query = Query + "CCA,IncomeTax,GrossEarnings,SalaryAdvanceTrans,MedicalReimburse,PerIncentive,Allowances1,Allowances2,Allowances3,Allowances4,Allowances5,";
                                            Query = Query + "Deduction1,Deduction2,Deduction3,Deduction4,Deduction5,Messdeduction,Hosteldeduction,LossPay,";
                                            Query = Query + "TotalDeductions,TotalPay,NetPay,SalaryDate,Month,Year,FinancialYear,LeaveDays,LOPDays,TransDate,Ccode, Lcode,";
                                            Query = Query + "OverTime,NFh,FDA,VDA,Advance,Stamp,Unioncg,PfSalary,Words,WorkedDays,Process_Mode,Weekoff,CL,Fbasic,FFDA,FHRA,";
                                            Query = Query + "Emp_PF, FromDate, ToDate, HomeDays,HalfNightAmt,FullNightAmt,SpinningAmt,DayIncentive,ThreesidedAmt,SalaryThrough,";
                                            Query = Query + "Wagestype,Basic_SM,BasicAndDANew,BasicHRA,ConvAllow,EduAllow,MediAllow,BasicRAI,WashingAllow,RoundOffNetPay,";
                                            Query = Query + "OTHoursNew,OTHoursAmtNew,Leave_Credit_Use,Fixed_Work_Days,WH_Work_Days,DedOthers1,DedOthers2,";
                                            Query = Query + "EmployeerPFone,EmployeerPFTwo,EmployeerESI,Leave_Credit_Days,Leave_Credit_Add,Leave_Credit_Type,";
                                            Query = Query + "Basic_Spl_Allowance,Basic_Uniform,Basic_Vehicle_Maintenance,Basic_Communication,Basic_Journ_Perid_Paper,Basic_Incentives,Basic_Incentive_Text)";
                                            Query = Query + "Values('" + EmpNo + "','" + EmpNo + "','" + ExistNo + "','" + FromBankACno + "','" + FromBankName + "','" + FromBranch + "','" + FromBankACno + "',";
                                            Query = Query + "'" + FromBankName + "','" + FromBranch + "','" + Cash + "','" + Work + "','" + basic + "','" + PFS + "','0','" + ESI + "','" + ConvAllow + "','" + ProvisionalTax + "','" + CCA + "',";
                                            Query = Query + "'" + IncomTax + "','" + TotalEarnings + "','" + SalaryAdvanceTrans + "','" + MedicalReiburse + "','" + PerIncentive + "','" + All1 + "','" + All2 + "','" + All3 + "','" + Al4 + "','" + All5 + "',";
                                            Query = Query + "'" + Ded1 + "','" + ded2 + "','" + ded3 + "','" + ded4 + "','" + ded5 + "','" + MessDeduction + "','" + HostelDeduction + "','" + lop + "','" + TotalDeductions + "','" + Totalpay + "','" + NetPay + "',";
                                            Query = Query + "convert(datetime,'" + MyDate + "',105),'" + ddlMonth.Text + "','" + Year + "','" + ddlFinYear.SelectedValue + "','" + lopdays + "','" + lopdays + "',Convert(Datetime,'" + TransDate + "',105),'" + SessionCcode + "','" + SessionLcode + "','0','" + NFh + "',";
                                            Query = Query + "'0','0','" + Advance + "','0','" + Union + "','" + PFS + "','" + Words + "','" + EmployeeDays + "','0','" + WeekOff + "','" + cl + "','" + basic + "','0.0','0.0','" + PFS + "',";
                                            Query = Query + "Convert(Datetime,'" + MyDate1 + "',105),Convert(Datetime,'" + MyDate2 + "',105),'0.0','" + HalfNight_Amt + "','" + FullNight_Amt + "','" + SpinningAmt + "',";
                                            Query = Query + "'" + DayIncentive + "','" + ThreeSided_Amt + "','" + SalarythroughType + "','" + Get_Wagestype + "','" + Basic_For_SM + "','" + BasicAndDA + "','" + BasicHRA + "','" + ConvAllow + "',";
                                            Query = Query + "'" + EduAllow + "','" + MediAllow + "','" + BasicRAI + "','" + WashingAllow + "','" + RoundOffNetPay + "','" + OTHoursNew_Str + "','" + OTHoursAmtNew_Str + "','" + Leaver_Credit_Status + "',";
                                            Query = Query + "'" + Fixed_Work_Days + "','" + WH_Work_Days + "','" + DedOthers1 + "','" + DedOthers2 + "','" + EmployeerPFOne + "','" + EmployeerPFTwo + "',";
                                            Query = Query + "'" + EmployeerESI + "','" + Leave_Credit_Days_Month + "','" + Leave_Credit_Add_Minus + "','" + Leave_Credit_Type + "',";
                                            Query = Query + "'" + Basic_Spl_Allowance + "','" + Basic_Uniform + "','" + Basic_Vehicle_Maintenance + "','" + Basic_Communication + "',";
                                            Query = Query + "'" + Basic_Journ_Perid_Paper + "','" + Basic_Incentives + "','" + Basic_Incentive_Text + "')";

                                            objdata.RptEmployeeMultipleDetails(Query);


                                            string Balanceday = "";
                                            Query = "";
                                            Query = "Select BalanceDays from [" + SessionEpay + "]..ContractDetails where EmpNo='" + EmpNo + "' and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and Completed='No'";
                                            dt_Others = objdata.RptEmployeeMultipleDetails(Query);
                                            if (dt_Others.Rows.Count > 0) { Balanceday = dt_Others.Rows[0]["BalanceDays"].ToString(); }
                                            //string Balanceday = objdata.Contract_GetEmpDet(EmpNo, SessionCcode, SessionLcode);
                                            if (Balanceday.Trim() != "")
                                            {
                                                if (Convert.ToDecimal(Balanceday) > 0)
                                                {
                                                    DataTable dt_det = new DataTable();
                                                    Query = "";
                                                    Query = Query + "Select YrDays,FixedDays,Days,ContractType,MonthDays,DecMonth from [" + SessionEpay + "]..ContractDetails where EmpNo='" + EmpNo + "' and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and Completed='No'";
                                                    dt_det = objdata.RptEmployeeMultipleDetails(Query);
                                                    if (dt_det.Rows.Count > 0)
                                                    {
                                                        if (dt_det.Rows[0]["ContractType"].ToString() == "1")
                                                        {
                                                            val = (Convert.ToDecimal(EmployeeDays));
                                                            Balanceday = (Convert.ToDecimal(Balanceday) - val).ToString();
                                                            //objdata.Contract_Reducing(Balanceday, EmpNo, val.ToString(), SessionCcode, SessionLcode);
                                                        }
                                                        else if (dt_det.Rows[0]["ContractType"].ToString() == "2")
                                                        {
                                                            val = (Convert.ToDecimal(EmployeeDays));
                                                            if (val >= Convert.ToDecimal(dt_det.Rows[0]["FixedDays"].ToString()))
                                                            {
                                                                string Mon = (Convert.ToInt32(dt_det.Rows[0]["DecMonth"].ToString()) - 1).ToString();
                                                                Balanceday = (Convert.ToDecimal(Balanceday) - val).ToString();
                                                                //objdata.Contract_Reducing_Month(Balanceday, EmpNo, val.ToString(), SessionCcode, SessionLcode, Mon);
                                                            }
                                                            else
                                                            {
                                                                string Mon = (Convert.ToInt32(dt_det.Rows[0]["DecMonth"].ToString()) - 1).ToString();
                                                                //Balanceday = (Convert.ToDecimal(Balanceday) - val).ToString();
                                                                //objdata.Contract_Reducing(Balanceday, ddlempCodeStaff.SelectedValue, val, SessionCcode, SessionLcode, Mon);
                                                                // objdata.Not_Contract_Reducing_Month(EmpNo, val.ToString(), SessionCcode, SessionLcode);
                                                            }
                                                        }
                                                        else if (dt_det.Rows[0]["ContractType"].ToString() == "3")
                                                        {
                                                            val = (Convert.ToDecimal(EmployeeDays));
                                                            Balanceday = (Convert.ToDecimal(Balanceday) - val).ToString();
                                                            //objdata.Contract_Reducing(Balanceday, EmpNo, val.ToString(), SessionCcode, SessionLcode);
                                                            SaveFlag = true;
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    sucess = true;
                                    cn.Close();
                                    sSourceConnection.Close();

                                }
                                if (sucess == true)
                                {
                                    ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "script", "ProgressBarHide();", true);
                                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Finished Success Fully');", true);
                                    //sSourceConnection.Close();
                                }
                                //btnSalCalc.Enabled = true;
                            }
                        }
                    }
                }
                //btnSalCalc.Enabled = true;
            }
        }
        catch (Exception ex)
        {
            //btnSalCalc.Enabled = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Please Upload Correct File Format...');", true);
            //System.Windows.Forms.MessageBox.Show("Please Upload Correct File Format", "Altius InfoSystems", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
        }


    }
    protected void btnSalDown_Click(object sender, EventArgs e)
    {
        try
        {

            if (ddlCategory.SelectedValue == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select the Category');", true);
            }
            else if (ddlCategory.SelectedValue == "0")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select the Category');", true);
            }

            else if (ddlEmployeeType.SelectedValue == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select the Employee Type');", true);
            }
            else if (ddlEmployeeType.SelectedValue == "0")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select the Employee Type');", true);
            }
            else
            {
                string staff_lab = "";
                string Employee_Type = "";
                if (ddlCategory.SelectedValue == "1")
                {
                    staff_lab = "S";
                }
                else if (ddlCategory.SelectedValue == "2")
                {
                    staff_lab = "L";
                }
                Employee_Type = ddlEmployeeType.SelectedValue.ToString();
                DataTable dt = new DataTable();
                Query = "";
                Query = Query + " Select EM.EmpNo,(EM.FirstName) as EmpName,(EM.MachineID) as MachineNo,(EM.ExistingCode) as ExisistingCode,";
                Query = Query + " (DM.DeptName) as DepartmentNm from Employee_Mst EM inner join Department_Mst DM on EM.DeptCode=DM.DeptCode ";
                Query = Query + " Where EM.LocCode='" + SessionLcode + "' and EM.CompCode='" + SessionCcode + "' and EM.IsActive='Yes' and ";
                Query = Query + " EM.CatName='" + ddlCategory.SelectedItem.Text.ToString() + "' and ";
                Query = Query + " EM.Wages='" + ddlEmployeeType.SelectedItem.Text.ToString() + "'";
                Query = Query + " Order by EM.ExistingCode Asc";

                dt = objdata.RptEmployeeMultipleDetails(Query);

                gvEmp.DataSource = dt;
                gvEmp.DataBind();


                foreach (GridViewRow gvsalDed in gvEmp.Rows)
                {
                    Label lbl_EmpNo = (Label)gvsalDed.FindControl("lblEmpNo");
                    Label lbl_Advance = (Label)gvsalDed.FindControl("lblAdvance");
                    string qry_ot = "";
                    DataTable Advance_Mst_DT = new DataTable();
                    DataTable Advance_Pay_DT = new DataTable();
                    string Advance_Amt = "0.00";
                    string Balance_Amt = "0";
                    string Monthly_Paid_Amt = "0";
                    string Advance_Paid_Amt = "0";


                    if (ddlEmployeeType.SelectedItem.Text != "CIVIL")
                    {
                        qry_ot = "Select * from [" + SessionEpay + "]..AdvancePayment where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
                        qry_ot = qry_ot + " And EmpNo='" + lbl_EmpNo.Text.Trim() + "' And Completed='N'";
                        Advance_Mst_DT = objdata.RptEmployeeMultipleDetails(qry_ot);
                        if (Advance_Mst_DT.Rows.Count != 0)
                        {
                            //get Balance Amt
                            string constr = ConfigurationManager.AppSettings["ConnectionString"];
                            SqlConnection cn = new SqlConnection(constr);
                            cn.Open();
                            qry_ot = "Select isnull(sum(Amount),0) as Paid_Amt from [" + SessionEpay + "]..Advancerepayment where EmpNo='" + lbl_EmpNo.Text.Trim() + "' and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' And AdvanceId='" + Advance_Mst_DT.Rows[0]["ID"] + "'";
                            SqlCommand cmd_wages = new SqlCommand(qry_ot, cn);
                            Advance_Paid_Amt = (cmd_wages.ExecuteScalar()).ToString();
                            Balance_Amt = (Convert.ToDecimal(Advance_Mst_DT.Rows[0]["Amount"].ToString()) - Convert.ToDecimal(Advance_Paid_Amt)).ToString();
                            Monthly_Paid_Amt = Advance_Mst_DT.Rows[0]["MonthlyDeduction"].ToString();
                            if (Convert.ToDecimal(Monthly_Paid_Amt.ToString()) >= Convert.ToDecimal(Balance_Amt.ToString()))
                            {
                                Advance_Amt = (Math.Round(Convert.ToDecimal(Balance_Amt), 2, MidpointRounding.AwayFromZero)).ToString();
                            }
                            else
                            {
                                Advance_Amt = (Math.Round(Convert.ToDecimal(Monthly_Paid_Amt), 2, MidpointRounding.AwayFromZero)).ToString();
                            }
                            cn.Close();
                        }
                        else
                        {
                            Advance_Amt = "0.00";
                        }


                    }
                    else
                    {
                        Advance_Amt = "0.00";
                    }

                    lbl_Advance.Text = Advance_Amt;

                }


                if (dt.Rows.Count > 0)
                {
                    string attachment = "attachment;filename=Deduction.xls";
                    Response.ClearContent();
                    Response.AddHeader("content-disposition", attachment);
                    Response.ContentType = "application/ms-excel";

                    StringWriter stw = new StringWriter();
                    HtmlTextWriter htextw = new HtmlTextWriter(stw);
                    gvEmp.RenderControl(htextw);
                    //gvDownload.RenderControl(htextw);
                    //Response.Write("Contract Details");
                    Response.Write(stw.ToString());
                    Response.End();
                    Response.Clear();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Downloaded Successfully');", true);
                }
            }
        }
        catch (Exception ex)
        {
        }
    }
    public override void VerifyRenderingInServerForm(Control control)
    {
        /* Verifies that the control is rendered */
    }

    protected void btnBank_Click(object sender, EventArgs e)
    {
        bool ErrFlag = false;
        string SSQL = "";
        string Temp_Years = "";
        DataGrid griddept = new DataGrid();
        string Query_Val = "";
        if (ddlFinYear.SelectedValue == "-Select-")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select From Year');", true);
            ErrFlag = true;
        }

        if (ddlMonth.SelectedItem.Text == "-Select-")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select Month');", true);
            ErrFlag = true;
        }
        //Sabapathy

        Temp_Years = ddlFinYear.SelectedItem.Text;
        string[] Years = Temp_Years.Split('-');

        if (!ErrFlag)
        {
            SSQL = "select EM.MachineID,EM.FirstName,EM.BankName,EM.IFSC_Code,EM.AccountNo,SD.NetPay[Payable],''[Payable]";
            SSQL = SSQL + " from Employee_Mst EM inner Join SalaryDetails SD on EM.CompCode=SD.Ccode and EM.LocCode=SD.Lcode and EM.MachineID=SD.EmpNo";
            SSQL = SSQL + " where EM.IsActive='Yes' and Month='" + ddlMonth.SelectedItem.Text + "' and Year='" + Years[0] + "'";
            SSQL = SSQL + " and EM.CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and SD.Ccode='" + SessionCcode + "' and SD.Lcode='" + SessionLcode + "'";
            if (ddlCategory.SelectedItem.Text == "-Select-")
            {
                SSQL = SSQL + " and CatName='" + ddlCategory.SelectedItem.Text + "'";
            }

            SSQL = SSQL + " Order by cast(EM.MachineID as int) ASC";
            DataTable dt = objdata.RptEmployeeMultipleDetails(SSQL);

            griddept.DataSource = dt;
            griddept.DataBind();

            string attachment = "attachment; filename=Bank_Statement_Report.xls";
            Response.ClearContent();
            Response.AddHeader("content-disposition", attachment);
            Response.ContentType = "application/ms-excel";

            StringWriter stw = new StringWriter();
            HtmlTextWriter htextw = new HtmlTextWriter(stw);

            griddept.RenderControl(htextw);

            Response.Write("<table><tr Font-Bold='true'><td colspan='7' align='center'>BANK STATEMENT DETAILS</td></tr></table>");
            Response.Write(stw.ToString());

            Response.End();
        }
    }
}
