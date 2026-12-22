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

public partial class HR_BasicWages_SalaryApprove : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();
    TransactionNoGenerate CommonClass_Function = new TransactionNoGenerate();
    string SessionCcode;
    string SessionLcode;
    string SessionUserID;
    string SessionUserName;
    string SessionRights;
    string SSQL = "";
    string SessionUserType;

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
        //SessionRights = Session["Rights"].ToString();
        SessionUserType = Session["Isadmin"].ToString();

        if (!IsPostBack)
        {
            Page.Title = "HR Module :: Salary Update";
            //HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Link_Admin_Master"));
            //li.Attributes.Add("class", "droplink active open");
            Initial_Data_Referesh();
            Load_WagesType();
        }
        Load_Data();
    }

    private void Initial_Data_Referesh()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add(new DataColumn("ExistingCode", typeof(string)));
        dt.Columns.Add(new DataColumn("FirstName", typeof(string)));
        dt.Columns.Add(new DataColumn("DOJ", typeof(string)));
        dt.Columns.Add(new DataColumn("DeptName", typeof(string)));
        //dt.Columns.Add(new DataColumn("Payroll_EmpNo", typeof(string)));
        dt.Columns.Add(new DataColumn("OLD_Salary", typeof(string)));
        dt.Columns.Add(new DataColumn("New_Salary", typeof(string)));
        //dt.Columns.Add(new DataColumn("OLD_Alllowance2", typeof(string)));
        //dt.Columns.Add(new DataColumn("Alllowance2", typeof(string)));
        dt.Columns.Add(new DataColumn("Revesion_date", typeof(string)));
        dt.Columns.Add(new DataColumn("Basic", typeof(string)));
        dt.Columns.Add(new DataColumn("DA", typeof(string)));
        dt.Columns.Add(new DataColumn("HRA", typeof(string)));
        dt.Columns.Add(new DataColumn("Conv", typeof(string)));
        dt.Columns.Add(new DataColumn("other", typeof(string)));


        Repeater1.DataSource = dt;
        Repeater1.DataBind();

        ViewState["ItemTable"] = Repeater1.DataSource;

        //dt = Repeater1.DataSource;
    }

    private void Load_Data()
    {
        DataTable dt = new DataTable();
        dt = (DataTable)ViewState["ItemTable"];

        Repeater1.DataSource = dt;
        Repeater1.DataBind();

    }

    private void Load_WagesType()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        ddlWages.Items.Clear();
        query = "Select * from MstEmployeeType where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        ddlWages.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["EmpType"] = "-Select-";
        dr["EmpType"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        ddlWages.DataTextField = "EmpType";
        ddlWages.DataValueField = "EmpType";
        ddlWages.DataBind();
    }

    protected void GridApproveEnquiryClick(object sender, CommandEventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;

        RRights_Check = CommonClass_Function.ApproveRights_Check(SessionCcode, SessionLcode, SessionUserID, "5", "3", "Salary Approve");

        if (RRights_Check == false)
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Approve...');", true);
        }
        if (!EErrFlag)
        {
            try
            {
                DataTable DT = new DataTable();
                string Machine_ID_Str = "";
                string Token_No_Str = "";
                string Payroll_Emp_No = "";
                string[] PayrollStr;
                DataTable dt = new DataTable();
                PayrollStr = e.CommandArgument.ToString().Split(',');
                Payroll_Emp_No = PayrollStr[0].ToString();
                Token_No_Str = PayrollStr[1].ToString();
                Machine_ID_Str = e.CommandName.ToString();
                string SSQL = "";

                SSQL = "Select * from Salary_Update_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                SSQL = SSQL + " and Wages='" + ddlWages.SelectedItem.Text + "' And MachineID='" + Machine_ID_Str + "'";
                SSQL = SSQL + " And ExistingCode='" + Token_No_Str + "' And Payroll_EmpNo='" + Payroll_Emp_No + "'";
                SSQL = SSQL + " And (Approve_Status='Pending' or Approve_Status='Cancel' or Approve_Status='Rechecked')";
                DT = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT.Rows.Count != 0)
                {
                    //Update Salary Master
                    //  if(ddlWages.SelectedItem.Text.ToUpper() == ("REGULAR").ToUpper())
                    //  {
                    //     SSQL = "Update [NAVEEN_ERP_HR_Payroll]..SalaryMaster set Base='" + DT.Rows[0]["New_Salary"].ToString() + "',Alllowance1amt='20.00'";
                    //     SSQL = SSQL + " Where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' And EmpNo='" + Payroll_Emp_No + "'";
                    //  }
                    // else if(ddlWages.SelectedItem.Text.ToUpper() == ("HOSTEL").ToUpper())
                    //  {
                    //    SSQL = "Update [NAVEEN_ERP_HR_Payroll]..SalaryMaster set Base='" + DT.Rows[0]["New_Salary"].ToString() + "',Alllowance1amt='20.00',Deduction1='43'";
                    //    SSQL = SSQL + " Where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' And EmpNo='" + Payroll_Emp_No + "'";
                    // }
                    //else
                    //  {
                    //      SSQL = "Update [NAVEEN_ERP_HR_Payroll]..SalaryMaster set Base='" + DT.Rows[0]["New_Salary"].ToString() + "'";
                    //      SSQL = SSQL + " Where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' And EmpNo='" + Payroll_Emp_No + "'";
                    // }
                    // objdata.RptEmployeeMultipleDetails(SSQL);

                    //Update Base Salary IN eAlert Employee Master
                    SSQL = "Update Employee_Mst set BaseSalary='" + DT.Rows[0]["New_Salary"].ToString() + "',Basic_Sal_Part= '" + DT.Rows[0]["Basic"].ToString() + "', DA_Sal_Part= '" + DT.Rows[0]["DA"].ToString() + "', HRA_Sal_Part = '" + DT.Rows[0]["HRA"].ToString() + "',Alllowance2='" + DT.Rows[0]["Alllowance2"].ToString() + "',";
                    SSQL = SSQL + " SPL_Allow_Part='" + DT.Rows[0]["Conv"].ToString() + "',Other_Allow_Part='" + DT.Rows[0]["Other"].ToString() + "'";
                    SSQL = SSQL + " where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And MachineID='" + Machine_ID_Str + "' And ExistingCode='" + Token_No_Str + "'";
                    //SSQL = SSQL + " ";
                    objdata.RptEmployeeMultipleDetails(SSQL);

                    SSQL = "Update Employee_Mst_New_Emp set BaseSalary='" + DT.Rows[0]["New_Salary"].ToString() + "',Basic_Sal_Part= '" + DT.Rows[0]["Basic"].ToString() + "', DA_Sal_Part= '" + DT.Rows[0]["DA"].ToString() + "', HRA_Sal_Part= '" + DT.Rows[0]["HRA"].ToString() + "',Alllowance2='" + DT.Rows[0]["Alllowance2"].ToString() + "',";
                    SSQL = SSQL + " SPL_Allow_Part='" + DT.Rows[0]["Conv"].ToString() + "',Other_Allow_Part='" + DT.Rows[0]["Other"].ToString() + "'";
                    SSQL = SSQL + " where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And MachineID='" + Machine_ID_Str + "' And ExistingCode='" + Token_No_Str + "'";

                    objdata.RptEmployeeMultipleDetails(SSQL);
                }
                //Update Status

                SSQL = "Update Salary_Update_Det set Approve_Status='Approve',Salary_Update_Date=GetDate()";
                SSQL = SSQL + " where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                SSQL = SSQL + " And ExistingCode='" + Token_No_Str + "' And MachineID='" + Machine_ID_Str + "'";
                SSQL = SSQL + " And (Approve_Status='Pending' or Approve_Status='Cancel' or Approve_Status='Rechecked')";
                objdata.RptEmployeeMultipleDetails(SSQL);

                SSQL = "Insert into Employee_History(Ccode,Lcode,MachineID,ExistingCode,TransDate,EmpName,Reason,Created_On)";
                SSQL = SSQL + " Values('" + SessionCcode + "','" + SessionLcode + "','" + Token_No_Str + "','" + Machine_ID_Str + "','" + DateTime.Now.ToString("dd/MM/yyyy") + "','" + DT.Rows[0]["FirstName"] + "',' SALARY : Gross Salary of Rs. " + DT.Rows[0]["New_Salary"] + "/-','" + DateTime.Now.ToString("dd/MM/yyyy") + "')";
                objdata.RptEmployeeMultipleDetails(SSQL);

                //Staff Salary Update
                string query = "";
                DataTable DT_New = new DataTable();
                Boolean ErrFlag = false;

                query = "select Wages,isnull(BaseSalary,'0') as BaseSalary,ExistingCode from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Wages in ('Staff','Manager','Foreman') And ExistingCode='" + Token_No_Str + "'";
                DT_New = objdata.RptEmployeeMultipleDetails(query);
                if (DT_New.Rows.Count != 0)
                {
                    //for (int i = 0; i < DT_New.Rows.Count; i++)
                    //{
                        string Wages_Type = DT_New.Rows[0]["Wages"].ToString();
                        string Emp_Token_No = DT_New.Rows[0]["ExistingCode"].ToString();
                        
                        string Emp_CTC_Current = DT_New.Rows[0]["BaseSalary"].ToString();
                        if (Emp_CTC_Current != "")
                        {
                            Staff_Fixed_Salary_Calculation(Emp_Token_No, Emp_CTC_Current, Wages_Type);
                            ErrFlag = true;
                        }
                    //}
                }

                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('Approved Successfully.!');", true);
                btnSearch_Click(sender, e);
            }
            catch (Exception)
            {

                throw;
            }
        }
    }

    protected void GridCancelEnquiryClick(object sender, CommandEventArgs e)
    {
        DataTable DT = new DataTable();
        string Machine_ID_Str = "";
        string Token_No_Str = "";
        string Payroll_Emp_No = "";
        string[] PayrollStr;
        PayrollStr = e.CommandArgument.ToString().Split(',');
        Payroll_Emp_No = PayrollStr[0].ToString();
        Token_No_Str = PayrollStr[1].ToString();
        Machine_ID_Str = e.CommandName.ToString();

        lblEmpNo.Text = Machine_ID_Str;
        lblTokenNo.Text = Token_No_Str;

    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        bool ErrFlag = false;
        DataTable DT = new DataTable();
        string Salary_Type = "";
        string Approve_Status = "";
        string SSQL = "";

        if (chkNewWages.Checked == false && chkOldWages.Checked == false)
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select Salary Type.!');", true);
        }

        if (chkNewWages.Checked == true)
        {
            Salary_Type = "New";
        }
        else
        {
            Salary_Type = "Increment";
        }

        if (ddlType.SelectedItem.Text == "Pending")
        {
            Approve_Status = "Pending";
        }
        else if (ddlType.SelectedItem.Text == "Cancel")
        {
            Approve_Status = "Cancel";
        }
        else if (ddlType.SelectedItem.Text == "Rechecked")
        {
            Approve_Status = "Rechecked";
        }
        else
        {
            Approve_Status = "";
        }

        DataTable Sal_Ds = new DataTable();
        SSQL = "Select * from Salary_Update_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        SSQL = SSQL + " And Approve_Status='" + Approve_Status + "' and Wages='" + ddlWages.SelectedItem.Text + "'";
        SSQL = SSQL + " And Salary_Type='" + Salary_Type + "'";
        SSQL = SSQL + " Order by ExistingCode Asc";
        Sal_Ds = objdata.RptEmployeeMultipleDetails(SSQL);

        Repeater1.DataSource = Sal_Ds;
        Repeater1.DataBind();
        ViewState["ItemTable"] = Repeater1.DataSource;
    }

    private void Load_Salary_Data()
    {

    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;

        RRights_Check = CommonClass_Function.ApproveRights_Check(SessionCcode, SessionLcode, SessionUserID, "5", "3", "Salary Approve");

        if (RRights_Check == false)
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Cancel...');", true);
        }
        if (!EErrFlag)
        {
            try
            {
                if (lblEmpNo.Text != "" && lblTokenNo.Text != "" && txtReason.Text != "")
                {
                    //Update Status
                    SSQL = "Update Salary_Update_Det set Approve_Status='Cancel',Reason='" + txtReason.Text + "'";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And MachineID='" + lblEmpNo.Text + "'";
                    SSQL = SSQL + " And ExistingCode='" + lblTokenNo.Text + "'";
                    objdata.RptEmployeeMultipleDetails(SSQL);


                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Cancelled Successfully.!');", true);
                    btnSearch_Click(sender, e);
                    lblEmpNo.Text = "";
                    lblTokenNo.Text = "";
                    txtReason.Text = "";
                }
                else
                {
                    if (lblEmpNo.Text == "")
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the Employee to Cancel.!');", true);
                    }
                    else if (txtReason.Text == "")
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the reason.!');", true);
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
    protected void chkNewWages_CheckedChanged(object sender, EventArgs e)
    {
        if (chkNewWages.Checked == true)
        {
            chkOldWages.Checked = false;
        }
    }

    protected void chkOldWages_CheckedChanged(object sender, EventArgs e)
    {
        if (chkOldWages.Checked == true)
        {
            chkNewWages.Checked = false;
        }
    }

    private void Staff_Fixed_Salary_Calculation(string Token_No_Str, string Basic_CTC_Salary_str, string Emp_Type_Str)
    {
        string PF_Fixed_Amt = "0";
        string PF_Fixed_Percentage = "0";
        string Current_CTC = Basic_CTC_Salary_str.ToString();
        string Fixed_basic = "0";
        string Fixed_HRA = "0";
        string Fixed_BAM = "0";
        string Fixed_Spl_Allow = "0";
        string Total_Gross = "0";
        string Fixed_EPF = "0";
        string Fixed_Bonus = "0";
        string Fixed_GTY = "0";
        string Fixed_Supper_Annuation = "0";
        DataTable DT_Comm = new DataTable();
        string query = "";

        //txtBasic_Sal_Part.Text = "0.00";
        //txtDA_Sal_Part.Text = "0.00";
        //txtHRA_Sal_Part.Text = "0.00";
        //txtWA_Sal_Part.Text = "0.00";
        //txtSPL_Allow_Sal_Part.Text = "0.00";
        //txtOther_Allow_Sal_Part.Text = "0.00";

        //txtTotal_Gross_Sal.Value = "0.00";
        //txtEPF_Fixed.Value = "0.00";
        //txtBonus_Fixed.Value = "0.00";
        //txtGTY_Fixed.Value = "0.00";

        query = "select * from MstESIPF where Ccode='" + SessionCcode + "'and Lcode='" + SessionLcode + "'";
        DT_Comm = objdata.RptEmployeeMultipleDetails(query);
        if (DT_Comm.Rows.Count != 0)
        {
            PF_Fixed_Amt = DT_Comm.Rows[0]["StaffSalary"].ToString();
            PF_Fixed_Percentage = DT_Comm.Rows[0]["PF_per"].ToString();
        }

        Fixed_basic = CalculateBaseSalary(Convert.ToDecimal(Current_CTC)).ToString();
        Fixed_basic = (Math.Round(Convert.ToDecimal(Fixed_basic), 0, MidpointRounding.AwayFromZero)).ToString();

        Fixed_HRA = ((Convert.ToDecimal(Current_CTC) * Convert.ToDecimal(30)) / (Convert.ToDecimal(100))).ToString();
        Fixed_HRA = (Math.Round(Convert.ToDecimal(Fixed_HRA), 0, MidpointRounding.AwayFromZero)).ToString();

        if (Convert.ToDecimal(Fixed_basic) <= Convert.ToDecimal(21000))
        {
            Fixed_BAM = "700";
        }
        else
        {
            Fixed_BAM = "0";
        }

        Total_Gross = (Convert.ToDecimal(Fixed_basic) * Convert.ToDecimal(2)).ToString();
        Total_Gross = (Math.Round(Convert.ToDecimal(Total_Gross), 0, MidpointRounding.AwayFromZero)).ToString();

        Fixed_Spl_Allow = ((Convert.ToDecimal(Total_Gross)) - (Convert.ToDecimal(Fixed_basic) + Convert.ToDecimal(1600) + Convert.ToDecimal(Fixed_HRA) + Convert.ToDecimal(Fixed_BAM))).ToString();
        Fixed_Spl_Allow = (Math.Round(Convert.ToDecimal(Fixed_Spl_Allow), 0, MidpointRounding.AwayFromZero)).ToString();



        if (Convert.ToDecimal(Fixed_basic) <= Convert.ToDecimal(21000))
        {
            Fixed_Bonus = "700";
        }
        else
        {
            Fixed_Bonus = "0";
        }

        Fixed_GTY = ((Convert.ToDecimal(Fixed_basic) / Convert.ToDecimal(26)) * (Convert.ToDecimal(15))).ToString();
        Fixed_GTY = (Convert.ToDecimal(Fixed_GTY) / Convert.ToDecimal(12)).ToString();
        Fixed_GTY = (Math.Round(Convert.ToDecimal(Fixed_GTY), 0, MidpointRounding.AwayFromZero)).ToString();



        if (Emp_Type_Str.ToString().ToUpper() == "Manager".ToString().ToUpper())
        {
            Fixed_Supper_Annuation = ((Convert.ToDecimal(Fixed_basic) * Convert.ToDecimal(15)) / (Convert.ToDecimal(100))).ToString();
            Fixed_Supper_Annuation = (Math.Round(Convert.ToDecimal(Fixed_Supper_Annuation), 0, MidpointRounding.AwayFromZero)).ToString();
            string EPF_CTC_20_Percent = "0";

            EPF_CTC_20_Percent = ((Convert.ToDecimal(Current_CTC) * Convert.ToDecimal(20)) / (Convert.ToDecimal(100))).ToString();
            EPF_CTC_20_Percent = (Math.Round(Convert.ToDecimal(EPF_CTC_20_Percent), 0, MidpointRounding.AwayFromZero)).ToString();
            if (Convert.ToDecimal(EPF_CTC_20_Percent) <= Convert.ToDecimal(PF_Fixed_Amt))
            {
                Fixed_EPF = ((Convert.ToDecimal(PF_Fixed_Amt) * Convert.ToDecimal(PF_Fixed_Percentage)) / (Convert.ToDecimal(100))).ToString();
                Fixed_EPF = (Math.Round(Convert.ToDecimal(Fixed_EPF), 0, MidpointRounding.AwayFromZero)).ToString();
            }
            else
            {
                Fixed_EPF = ((Convert.ToDecimal(EPF_CTC_20_Percent) * Convert.ToDecimal(PF_Fixed_Percentage)) / (Convert.ToDecimal(100))).ToString();
                Fixed_EPF = (Math.Round(Convert.ToDecimal(Fixed_EPF), 0, MidpointRounding.AwayFromZero)).ToString();
            }
        }
        else
        {
            if (Convert.ToDecimal(Fixed_basic) >= Convert.ToDecimal(PF_Fixed_Amt))
            {
                Fixed_EPF = ((Convert.ToDecimal(PF_Fixed_Amt) * Convert.ToDecimal(PF_Fixed_Percentage)) / (Convert.ToDecimal(100))).ToString();
                Fixed_EPF = (Math.Round(Convert.ToDecimal(Fixed_EPF), 0, MidpointRounding.AwayFromZero)).ToString();
            }
            else
            {
                Fixed_EPF = ((Convert.ToDecimal(Fixed_basic) * Convert.ToDecimal(PF_Fixed_Percentage)) / (Convert.ToDecimal(100))).ToString();
                Fixed_EPF = (Math.Round(Convert.ToDecimal(Fixed_EPF), 0, MidpointRounding.AwayFromZero)).ToString();
            }
        }

        SSQL = "";
        SSQL = "Update Employee_Mst Set Total_Gross='" + Total_Gross + "',EPF_Fixed='" + Fixed_EPF + "',Bonus_Fixed='" + Fixed_Bonus + "',GTY_Fixed='" + Fixed_GTY + "',";
        SSQL = SSQL + " Basic_Sal_Part='" + Fixed_basic + "',DA_Sal_Part='1600',HRA_Sal_Part='" + Fixed_HRA + "',WA_Sal_Part='" + Fixed_BAM + "',SPL_Allow_Part='" + Fixed_Spl_Allow + "',";
        SSQL = SSQL + " Other_Allow_Part='" + Fixed_Supper_Annuation + "'";
        SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ExistingCode='" + Token_No_Str + "'";
        objdata.RptEmployeeMultipleDetails(SSQL);

        //txtBasic_Sal_Part.Text = Fixed_basic;
        //txtDA_Sal_Part.Text = "1600";
        //txtHRA_Sal_Part.Text = Fixed_HRA;
        //txtWA_Sal_Part.Text = Fixed_BAM;
        //txtSPL_Allow_Sal_Part.Text = Fixed_Spl_Allow;
        //txtOther_Allow_Sal_Part.Text = Fixed_Supper_Annuation;

        //txtTotal_Gross_Sal.Value = Total_Gross;
        //txtEPF_Fixed.Value = Fixed_EPF;
        //txtBonus_Fixed.Value = Fixed_Bonus;
        //txtGTY_Fixed.Value = Fixed_GTY;

    }

    public static decimal CalculateBaseSalary(decimal c13)
    {
        // Pre-calculated constant factors to keep code clean and fast
        const decimal GratuityFactor = 15m / (26m * 12m); // ~0.0480769
        const decimal PfFactor = 0.12m;

        // Bracket 1 & 2 share the same divisor (2 + 12% + Gratuity)
        const decimal DivisorBrackets1And2 = 2m + PfFactor + GratuityFactor; // ~2.1680769
        const decimal DivisorBracket3 = 2m + GratuityFactor;                 // ~2.0480769

        // Calculate upper limits for the IF conditions
        decimal threshold1 = (21000m * 2m) + 700m + (21000m * PfFactor) + (21000m * GratuityFactor); // 45,463.46
        decimal threshold2 = (25000m * 2m) + (25000m * PfFactor) + (25000m * GratuityFactor);       // 54,206.73

        // Nested IF logic mapped to if-else statements
        if (c13 <= threshold1)
        {
            return (c13 - 700m) / DivisorBrackets1And2;
        }
        else if (c13 <= threshold2)
        {
            return c13 / DivisorBrackets1And2;
        }
        else
        {
            return (c13 - 3000m) / DivisorBracket3;
        }
    }
}
