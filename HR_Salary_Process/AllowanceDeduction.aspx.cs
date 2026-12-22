using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using Altius.BusinessAccessLayer.BALDataAccess;

public partial class HR_Salary_Process_AllowanceDeduction : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();


    string SessionCcode;
    string SessionLcode;
    string SessionUserID;
    string SessionUserName;
    string SessionRights;
    string SSQL = "";
    string[] iStr3;
    string Query = "";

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


        if (!IsPostBack)
        {
            Page.Title = "HR Module :: Allowance And Deduction";
            //HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Link_Admin_Master"));
            //li.Attributes.Add("class", "droplink active open");
            Initial_Data_Referesh();
            Load_AllowenceAndDeductionDet();
            Fin_Year_Add();
            Load_WagesType();
            Load_Data_EmpDet();
        }
        Load_Data();
    }

    private void Load_WagesType()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        ddlWages.Items.Clear();
        query = "Select *from MstEmployeeType where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        ddlWages.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["EmpTypeCd"] = "0";
        dr["EmpType"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        ddlWages.DataTextField = "EmpType";
        ddlWages.DataValueField = "EmpTypeCd";
        ddlWages.DataBind();
    }

    private void Load_Data_EmpDet()
    {
        string query = "";
        DataTable DT = new DataTable();

        //Repeater1.DataSource = DT;
        //Repeater1.DataBind();

        txtMachineID.Items.Clear();
        query = "Select CONVERT(varchar(10), EmpNo) as EmpNo from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        query = query + " And IsActive='Yes' And Wages='" + ddlWages.SelectedItem.Text + "'";
        DT = objdata.RptEmployeeMultipleDetails(query);
        txtMachineID.DataSource = DT;
        DataRow dr = DT.NewRow();
        dr["EmpNo"] = "-Select-";
        dr["EmpNo"] = "-Select-";
        DT.Rows.InsertAt(dr, 0);
        txtMachineID.DataTextField = "EmpNo";
        txtMachineID.DataValueField = "EmpNo";
        txtMachineID.DataBind();
    }

    protected void txtMachineID_SelectedIndexChanged(object sender, EventArgs e)
    {
        string query;
        DataTable DT = new DataTable();
        if (txtMachineID.SelectedValue != "-Select-")
        {
            query = "Select * from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
            query = query + " And Wages='" + ddlWages.SelectedItem.Text + "' And EmpNo='" + txtMachineID.SelectedItem.Text + "'";
            DT = objdata.RptEmployeeMultipleDetails(query);

            if (DT.Rows.Count != 0)
            {
                txtTokenNo.Text = DT.Rows[0]["ExistingCode"].ToString();
                txtEmpName.Text = DT.Rows[0]["FirstName"].ToString();

            }
            else
            {
                txtMachineID.SelectedValue = "-Select-";
                txtEmpName.Text = "";
                txtTokenNo.Text = "";

            }
        }
        else
        {
            txtMachineID.SelectedValue = "-Select-";
            txtEmpName.Text = "";
            txtTokenNo.Text = "";
        }
    }

    public void Fin_Year_Add()
    {
        int CurrentYear;
        int i;
        //Financial Year Add
        CurrentYear = DateTime.Now.Year;
        if (DateTime.Now.Month >= 1 && DateTime.Now.Month <= 3)
        {
            CurrentYear = CurrentYear - 1;
        }
        else
        {
            CurrentYear = CurrentYear;
        }

        ddlFinYear.Items.Clear();
        ddlFinYear.Items.Add("-Select-");

        for (i = 0; i < 11; i++)
        {
            ddlFinYear.Items.Add(Convert.ToString(CurrentYear) + "-" + Convert.ToString(CurrentYear + 1));
            CurrentYear = CurrentYear - 1;
        }
    }
    public void Load_TwoDates()
    {
        if (ddlMonth.SelectedValue != "-Select-" && ddlFinYear.SelectedValue != "-Select-" && ddlWages.SelectedValue != "0")
        {
            if (ddlWages.SelectedValue != "9")
            {
                decimal Month_Total_days = 0;
                string Month_Last = "";
                string Year_Last = "0";
                string Temp_Years = "";
                string[] Years;
                string FromDate = "";
                string ToDate = "";

                Temp_Years = ddlFinYear.SelectedValue;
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
                //txtToDate.Text = "";
                //txtFromDate.Text = "";
            }

        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        bool ErrFlag = false;
        DataTable DT = new DataTable();
        double Allow3 = 0.0;
        double Mis2 = 0.0;
        double Canteen = 0.0;
        double DedOthers1 = 0.0;
        double DedOthers2 = 0.0;
        double Misc = 0.0;
        double Manual_Ded1 = 0.0;
        double Advance_dbl = 0.0;
        double Manual_Ded2 = 0.0;
        double Manual_Ded3 = 0.0;

        //Check Month
        string Month_Name_Str = "";
        if (ddlWages.SelectedItem.Text.ToUpper() != "MIXING")
        {
            //FromDate Check
            DateTime FrmDate = Convert.ToDateTime(txtFromDate.Text);
            //Month_Name_Str = FrmDate.Month.ToString();

            if (FrmDate.Month.ToString() == "1")
            {
                Month_Name_Str = "January";
            }
            else if (FrmDate.Month.ToString() == "2")
            {
                Month_Name_Str = "February";
            }
            else if (FrmDate.Month.ToString() == "3")
            {
                Month_Name_Str = "March";
            }
            else if (FrmDate.Month.ToString() == "4")
            {
                Month_Name_Str = "April";
            }
            else if (FrmDate.Month.ToString() == "5")
            {
                Month_Name_Str = "May";
            }
            else if (FrmDate.Month.ToString() == "6")
            {
                Month_Name_Str = "June";
            }
            else if (FrmDate.Month.ToString() == "7")
            {
                Month_Name_Str = "July";
            }
            else if (FrmDate.Month.ToString() == "8")
            {
                Month_Name_Str = "August";
            }
            else if (FrmDate.Month.ToString() == "9")
            {
                Month_Name_Str = "September";
            }
            else if (FrmDate.Month.ToString() == "10")
            {
                Month_Name_Str = "October";
            }
            else if (FrmDate.Month.ToString() == "11")
            {
                Month_Name_Str = "November";
            }
            else if (FrmDate.Month.ToString() == "12")
            {
                Month_Name_Str = "December";
            }

            if ((Month_Name_Str).ToUpper() != ddlMonth.SelectedItem.Text.ToUpper())
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Check with MONTH NAME AND FROM DATE.!');", true);
                txtFromDate.Focus();
            }

            //ToDate Month Name Check
            DateTime ToDate = Convert.ToDateTime(txtToDate.Text);
            //Month_Name_Str = FrmDate.Month.ToString();

            if (ToDate.Month.ToString() == "1")
            {
                Month_Name_Str = "January";
            }
            else if (ToDate.Month.ToString() == "2")
            {
                Month_Name_Str = "February";
            }
            else if (ToDate.Month.ToString() == "3")
            {
                Month_Name_Str = "March";
            }
            else if (ToDate.Month.ToString() == "4")
            {
                Month_Name_Str = "April";
            }
            else if (ToDate.Month.ToString() == "5")
            {
                Month_Name_Str = "May";
            }
            else if (ToDate.Month.ToString() == "6")
            {
                Month_Name_Str = "June";
            }
            else if (ToDate.Month.ToString() == "7")
            {
                Month_Name_Str = "July";
            }
            else if (ToDate.Month.ToString() == "8")
            {
                Month_Name_Str = "August";
            }
            else if (ToDate.Month.ToString() == "9")
            {
                Month_Name_Str = "September";
            }
            else if (ToDate.Month.ToString() == "10")
            {
                Month_Name_Str = "October";
            }
            else if (ToDate.Month.ToString() == "11")
            {
                Month_Name_Str = "November";
            }
            else if (ToDate.Month.ToString() == "12")
            {
                Month_Name_Str = "December";
            }

            if ((Month_Name_Str).ToUpper() != ddlMonth.SelectedItem.Text.ToUpper())
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Check with MONTH NAME AND TO DATE.!');", true);
                txtToDate.Focus();
            }

            //Date Check
            int days = DateTime.DaysInMonth(Convert.ToDateTime(txtFromDate.Text).Year, Convert.ToDateTime(txtFromDate.Text).Month);

            if (Left_Val(txtFromDate.Text.ToString(), 2) != "01")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Check FROM DATE.!');", true);
                txtFromDate.Focus();
            }
            if (days.ToString() != Left_Val(txtToDate.Text.ToString(), 2))
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Check TO DATE.!');", true);
                txtToDate.Focus();
            }

            //Check Financial Year
            int CurrentYear;
            string Fin_Year_Str;
            //Financial Year Add
            CurrentYear = Convert.ToDateTime(txtFromDate.Text).Year;
            if (Convert.ToDateTime(txtFromDate.Text).Month >= 1 && Convert.ToDateTime(txtFromDate.Text).Month <= 3)
            {
                CurrentYear = CurrentYear - 1;
            }
            else
            {
                CurrentYear = CurrentYear;
            }
            Fin_Year_Str = Convert.ToString(CurrentYear) + "-" + Convert.ToString(CurrentYear + 1);
            if (Fin_Year_Str != ddlFinYear.SelectedItem.Text)
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Check With Financial Year...!');", true);
            }

        }

        if (txtAllow_Incentive.Text == "")
        {
            Allow3 = 0;
        }
        else
        {
            Allow3 = Convert.ToDouble(txtAllow_Incentive.Text);
        }

        //Deduction
        if (txtAdvance.Text == "")
        {
            Advance_dbl = 0;
        }
        else
        {
            Advance_dbl = Convert.ToDouble(txtAdvance.Text);
        }
        if (txtMis2.Text == "")
        {
            Mis2 = 0;
        }
        else
        {
            Mis2 = Convert.ToDouble(txtMis2.Text);
        }
        if (txtCanteen.Text == "")
        {
            Canteen = 0;
        }
        else
        {
            Canteen = Convert.ToDouble(txtCanteen.Text);
        }

        if (txtMisc.Text == "")
        {
            Misc = 0;
        }
        else
        {
            Misc = Convert.ToDouble(txtMisc.Text);
        }

        if (txtManual_Ded1.Text == "")
        {
            Manual_Ded1 = 0;
        }
        else
        {
            Manual_Ded1 = Convert.ToDouble(txtManual_Ded1.Text);
        }

        if (txtManual_Ded2.Text == "")
        {
            Manual_Ded2 = 0;
        }
        else
        {
            Manual_Ded2 = Convert.ToDouble(txtManual_Ded2.Text);
        }
        if (txtManual_Ded3.Text == "")
        {
            Manual_Ded3 = 0;
        }
        else
        {
            Manual_Ded3 = Convert.ToDouble(txtManual_Ded3.Text);
        }


        if (txtDedOthers1.Text == "")
        {
            DedOthers1 = 0;
        }
        else
        {
            DedOthers1 = Convert.ToDouble(txtDedOthers1.Text);
        }
        if (txtDedOthers2.Text == "")
        {
            DedOthers2 = 0;
        }
        else
        {
            DedOthers2 = Convert.ToDouble(txtDedOthers2.Text);
        }


        if (Allow3 == 0 && Mis2 == 0 && Advance_dbl == 0 && Canteen == 0 && Misc == 0 && Manual_Ded1 == 0 && Manual_Ded2 == 0 && Manual_Ded3 == 0 && DedOthers1 == 0 && DedOthers2 == 0)
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('You have to enter atleast one Allowence or Deduction Amount.!');", true);
        }



        if (!ErrFlag)
        {
            string[] iStr3;
            iStr3 = ddlFinYear.SelectedItem.Text.Split('-');

            SSQL = "Select * from eAlert_Deduction_Det where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
            SSQL = SSQL + " And Month='" + ddlMonth.SelectedItem.Text + "' and FinancialYear='" + iStr3[0] + "' and Wages='" + ddlWages.SelectedItem.Text + "'";
            SSQL = SSQL + " And MachineID='" + txtMachineID.SelectedItem.Text + "' And ExisistingCode='" + txtTokenNo.Text + "'";
            SSQL = SSQL + " And FromDate = '" + Convert.ToDateTime(txtFromDate.Text).ToString("yyyy/MM/dd") + "'";
            SSQL = SSQL + " And ToDate = '" + Convert.ToDateTime(txtToDate.Text).ToString("yyyy/MM/dd") + "'";
            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT.Rows.Count != 0)
            {
                Allow3 = Allow3 + Convert.ToDouble(DT.Rows[0]["allowances3"].ToString());
                Mis2 = Mis2 + Convert.ToDouble(DT.Rows[0]["Misc2"].ToString());
                Advance_dbl = Advance_dbl + Convert.ToDouble(DT.Rows[0]["Advance"].ToString());
                Canteen = Canteen + Convert.ToDouble(DT.Rows[0]["Canteen"].ToString());
                Misc = Misc + Convert.ToDouble(DT.Rows[0]["Misc"].ToString());
                Manual_Ded1 = Manual_Ded1 + Convert.ToDouble(DT.Rows[0]["M_Ded1"].ToString());
                Manual_Ded2 = Manual_Ded2 + Convert.ToDouble(DT.Rows[0]["M_Ded2"].ToString());
                Manual_Ded3 = Manual_Ded3 + Convert.ToDouble(DT.Rows[0]["M_Ded3"].ToString());
                DedOthers1 = DedOthers1 + Convert.ToDouble(DT.Rows[0]["DedOthers1"].ToString());
                DedOthers2 = DedOthers2 + Convert.ToDouble(DT.Rows[0]["DedOthers2"].ToString());

                //Delete OLD Record
                SSQL = "Delete from eAlert_Deduction_Det where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
                SSQL = SSQL + " And Month='" + ddlMonth.SelectedItem.Text + "' and FinancialYear='" + iStr3[0] + "' and Wages='" + ddlWages.SelectedItem.Text + "'";
                SSQL = SSQL + " And MachineID='" + txtMachineID.SelectedItem.Text + "' And ExisistingCode='" + txtTokenNo.Text + "'";
                SSQL = SSQL + " And FromDate = '" + Convert.ToDateTime(txtFromDate.Text).ToString("yyyy/MM/dd") + "'";
                SSQL = SSQL + " And ToDate = '" + Convert.ToDateTime(txtToDate.Text).ToString("yyyy/MM/dd") + "'";
                objdata.RptEmployeeMultipleDetails(SSQL);

            }


            //Insert Allowence And Deduction
            SSQL = "Insert Into eAlert_Deduction_Det(Ccode,Lcode,Month,FinancialYear,Wages,MachineID,ExisistingCode,EmpName,allowances3,";
            SSQL = SSQL + "Misc2,Advance,Canteen,Misc,M_Ded1,M_Ded2,M_Ded3,DedOthers1,DedOthers2,";
            SSQL = SSQL + "FromDate_Str,FromDate,ToDate_Str,ToDate) Values('" + SessionCcode + "','" + SessionLcode + "','" + ddlMonth.SelectedItem.Text + "',";
            SSQL = SSQL + "'" + iStr3[0] + "','" + ddlWages.SelectedItem.Text + "','" + txtMachineID.SelectedItem.Text + "','" + txtTokenNo.Text + "',";
            SSQL = SSQL + "'" + txtEmpName.Text + "','" + Allow3 + "','" + Mis2 + "','" + Advance_dbl + "','" + Canteen + "','" + Misc + "',";
            SSQL = SSQL + "'" + Manual_Ded1 + "','" + Manual_Ded2 + "','" + Manual_Ded3 + "','" + DedOthers1 + "','" + DedOthers2 + "','" + txtFromDate.Text + "',";
            SSQL = SSQL + "'" + Convert.ToDateTime(txtFromDate.Text).ToString("yyyy/MM/dd") + "','" + txtToDate.Text + "',";
            SSQL = SSQL + "'" + Convert.ToDateTime(txtToDate.Text).ToString("yyyy/MM/dd") + "')";
            objdata.RptEmployeeMultipleDetails(SSQL);

            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Allowance And Deduction Saved Successfully.!');", true);
            Load_AllowenceAndDeductionDet();
            Clear_All_Field();
        }
    }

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

    public string Right_Val(string Value, int Length)
    {

        int i = 0;
        i = 0;
        if (Value.Length >= Length)
        {
            //i = Value.Length - Length
            return Value.Substring(Value.Length - Length, Length);
        }
        else
        {
            return Value;
        }
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        Clear_All_Field_ALL_New();
    }

    private void Clear_All_Field()
    {
        //ddlMonth.SelectedValue = "-Select-";
        //ddlFinYear.SelectedValue = "-Select-";
        //ddlWages.SelectedValue = "0";
        txtMachineID.SelectedValue = "-Select-";
        txtEmpName.Text = ""; txtTokenNo.Text = "";
        //txtFromDate.Text = ""; txtToDate.Text = "";
        txtAllow_Incentive.Text = ""; txtAdvance.Text = "";
        txtMis2.Text = ""; txtCanteen.Text = "";
        txtMisc.Text = ""; txtManual_Ded1.Text = "";
        txtDedOthers1.Text = ""; txtDedOthers2.Text = "";
        txtManual_Ded2.Text = ""; txtManual_Ded3.Text = "";
        btnSave.Text = "Save";
        Initial_Data_Referesh();
        Load_AllowenceAndDeductionDet();
    }

    private void Clear_All_Field_ALL_New()
    {
        ddlMonth.SelectedValue = "-Select-";
        ddlFinYear.SelectedValue = "-Select-";
        ddlWages.SelectedValue = "0";
        txtMachineID.SelectedValue = "-Select-";
        txtEmpName.Text = ""; txtTokenNo.Text = "";
        txtFromDate.Text = ""; txtToDate.Text = "";
        txtAllow_Incentive.Text = ""; txtMis2.Text = "";
        txtAdvance.Text = ""; txtCanteen.Text = "";
        txtMisc.Text = ""; txtManual_Ded1.Text = "";
        txtDedOthers1.Text = ""; txtDedOthers2.Text = "";
        txtManual_Ded2.Text = ""; txtManual_Ded3.Text = "";
        btnSave.Text = "Save";
        Initial_Data_Referesh();
        Load_AllowenceAndDeductionDet();
    }
    protected void ddlWages_SelectedIndexChanged(object sender, EventArgs e)
    {
        Load_Data_EmpDet();
        LabelChange();
        Load_AllowenceAndDeductionDet();
        Load_TwoDates();
    }

    public void LabelChange()
    {

    }

    protected void GridDeleteEnquiryClick(object sender, CommandEventArgs e)
    {
        DataTable DT = new DataTable();
        string[] iStr3;
        iStr3 = ddlFinYear.SelectedItem.Text.Split('-');

        SSQL = "Select * from eAlert_Deduction_Det where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
        SSQL = SSQL + " And Month='" + ddlMonth.SelectedItem.Text + "' and FinancialYear='" + iStr3[0] + "' and Wages='" + ddlWages.SelectedItem.Text + "'";
        SSQL = SSQL + " And MachineID='" + e.CommandName.ToString() + "' And ExisistingCode='" + e.CommandArgument.ToString() + "'";
        SSQL = SSQL + " And FromDate = '" + Convert.ToDateTime(txtFromDate.Text).ToString("yyyy/MM/dd") + "'";
        SSQL = SSQL + " And ToDate = '" + Convert.ToDateTime(txtToDate.Text).ToString("yyyy/MM/dd") + "'";
        DT = objdata.RptEmployeeMultipleDetails(SSQL);

        if (DT.Rows.Count != 0)
        {
            //Delete OLD Record
            SSQL = "Delete from eAlert_Deduction_Det where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
            SSQL = SSQL + " And Month='" + ddlMonth.SelectedItem.Text + "' and FinancialYear='" + iStr3[0] + "' and Wages='" + ddlWages.SelectedItem.Text + "'";
            SSQL = SSQL + " And MachineID='" + e.CommandName.ToString() + "' And ExisistingCode='" + e.CommandArgument.ToString() + "'";
            SSQL = SSQL + " And FromDate = '" + Convert.ToDateTime(txtFromDate.Text).ToString("yyyy/MM/dd") + "'";
            SSQL = SSQL + " And ToDate = '" + Convert.ToDateTime(txtToDate.Text).ToString("yyyy/MM/dd") + "'";
            objdata.RptEmployeeMultipleDetails(SSQL);

            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Deleted Successfully.!');", true);

        }
        else
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('No Data found.!');", true);
        }

        Load_AllowenceAndDeductionDet();
    }

    private void Load_AllowenceAndDeductionDet()
    {

        if (ddlMonth.SelectedItem.Text != "-Select-" && ddlFinYear.SelectedItem.Text != "-Select-" && ddlWages.SelectedItem.Text != "-Select-")
        {
            string Year_Last = "0";
            iStr3 = ddlFinYear.SelectedItem.Text.Split('-');
            if ((ddlMonth.SelectedValue == "January") || (ddlMonth.SelectedValue == "February") || (ddlMonth.SelectedValue == "March"))
            {
                //Year_Last = iStr3[1];
                Year_Last = iStr3[0];
            }
            else
            {
                Year_Last = iStr3[0];
            }


            DataTable DT = new DataTable();
            if (ddlWages.SelectedItem.Text.ToString().ToUpper() == "MIXING".ToUpper().ToString())
            {
                if (txtFromDate.Text.ToString() != "" && txtToDate.Text.ToString() != "")
                {
                    SSQL = "Select * from eAlert_Deduction_Det where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
                    SSQL = SSQL + " And Month='" + ddlMonth.SelectedItem.Text + "' and FinancialYear='" + Year_Last + "' and Wages='" + ddlWages.SelectedItem.Text + "'";
                    SSQL = SSQL + " And FromDate = '" + Convert.ToDateTime(txtFromDate.Text).ToString("yyyy/MM/dd") + "'";
                    SSQL = SSQL + " And ToDate = '" + Convert.ToDateTime(txtToDate.Text).ToString("yyyy/MM/dd") + "'";
                    SSQL = SSQL + " Order by ExisistingCode Asc";
                    DT = objdata.RptEmployeeMultipleDetails(SSQL);
                    Repeater1.DataSource = DT;
                    Repeater1.DataBind();

                    ViewState["ItemTable"] = Repeater1.DataSource;
                }
                else
                {
                    Initial_Data_Referesh();
                }
            }
            else
            {
                SSQL = "Select * from eAlert_Deduction_Det where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
                SSQL = SSQL + " And Month='" + ddlMonth.SelectedItem.Text + "' and FinancialYear='" + Year_Last + "' and Wages='" + ddlWages.SelectedItem.Text + "'";
                if (txtFromDate.Text.ToString() != "" && txtToDate.Text.ToString() != "")
                {
                    if (ddlWages.SelectedItem.Text.ToString().ToUpper() == "CIVIL".ToUpper().ToString())
                    {
                        SSQL = SSQL + " And FromDate = '" + Convert.ToDateTime(txtFromDate.Text).ToString("yyyy/MM/dd") + "'";
                        SSQL = SSQL + " And ToDate = '" + Convert.ToDateTime(txtToDate.Text).ToString("yyyy/MM/dd") + "'";
                    }
                }
                SSQL = SSQL + " Order by ExisistingCode Asc";
                DT = objdata.RptEmployeeMultipleDetails(SSQL);
                Repeater1.DataSource = DT;
                Repeater1.DataBind();

                ViewState["ItemTable"] = Repeater1.DataSource;
            }
        }
        else
        {
            Initial_Data_Referesh();
        }
    }

    private void Initial_Data_Referesh()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add(new DataColumn("Ccode", typeof(string)));
        dt.Columns.Add(new DataColumn("Lcode", typeof(string)));
        dt.Columns.Add(new DataColumn("Month", typeof(string)));
        dt.Columns.Add(new DataColumn("FinancialYear", typeof(string)));
        dt.Columns.Add(new DataColumn("Wages", typeof(string)));
        dt.Columns.Add(new DataColumn("MachineID", typeof(string)));
        dt.Columns.Add(new DataColumn("ExisistingCode", typeof(string)));
        dt.Columns.Add(new DataColumn("EmpName", typeof(string)));

        dt.Columns.Add(new DataColumn("Gas_Fire_Wood", typeof(string)));
        dt.Columns.Add(new DataColumn("Mess_Deduction", typeof(string)));
        dt.Columns.Add(new DataColumn("Guest_House", typeof(string)));
        dt.Columns.Add(new DataColumn("CL_Food_Ded1", typeof(string)));
        dt.Columns.Add(new DataColumn("CL_Food_Ded_2", typeof(string)));
        dt.Columns.Add(new DataColumn("CL_Food_Ded_3", typeof(string)));
        dt.Columns.Add(new DataColumn("CL_Food_Ded_4", typeof(string)));
        dt.Columns.Add(new DataColumn("Tea_at_Pay_Time", typeof(string)));
        dt.Columns.Add(new DataColumn("Agent_Advance", typeof(string)));
        dt.Columns.Add(new DataColumn("Donation", typeof(string)));
        dt.Columns.Add(new DataColumn("Medical_Treatment", typeof(string)));
        dt.Columns.Add(new DataColumn("Mask_Shoe", typeof(string)));
        dt.Columns.Add(new DataColumn("Staff_Club", typeof(string)));
        dt.Columns.Add(new DataColumn("Women_Worker_Club", typeof(string)));
        dt.Columns.Add(new DataColumn("Marriage_Deduction", typeof(string)));
        dt.Columns.Add(new DataColumn("Fine", typeof(string)));
        dt.Columns.Add(new DataColumn("Vechicle_Recovery", typeof(string)));
        dt.Columns.Add(new DataColumn("Transport_Advance", typeof(string)));
        dt.Columns.Add(new DataColumn("Aadhar_Card_Photo", typeof(string)));
        dt.Columns.Add(new DataColumn("Health_Insurance", typeof(string)));
        dt.Columns.Add(new DataColumn("Ayah_Deduction", typeof(string)));
        dt.Columns.Add(new DataColumn("DRF", typeof(string)));
        dt.Columns.Add(new DataColumn("Uniform", typeof(string)));
        dt.Columns.Add(new DataColumn("Electricity", typeof(string)));
        dt.Columns.Add(new DataColumn("LWF", typeof(string)));
        dt.Columns.Add(new DataColumn("Cloth_Sales", typeof(string)));
        dt.Columns.Add(new DataColumn("Other_Deduction", typeof(string)));
        dt.Columns.Add(new DataColumn("Petti_Shop_Deduction", typeof(string)));
        dt.Columns.Add(new DataColumn("Snacks_Deduction", typeof(string)));
        dt.Columns.Add(new DataColumn("Staff_Welfare_Fund", typeof(string)));
        dt.Columns.Add(new DataColumn("Excess_LOP_Deduction", typeof(string)));
        dt.Columns.Add(new DataColumn("Notice_Pay_Recorvery", typeof(string)));

        dt.Columns.Add(new DataColumn("FromDate_Str", typeof(string)));
        dt.Columns.Add(new DataColumn("FromDate", typeof(string)));
        dt.Columns.Add(new DataColumn("ToDate_Str", typeof(string)));
        dt.Columns.Add(new DataColumn("ToDate", typeof(string)));

        dt.Columns.Add(new DataColumn("Income_Tax", typeof(string)));
        dt.Columns.Add(new DataColumn("Arrear", typeof(string)));
        dt.Columns.Add(new DataColumn("Omitted_Wages", typeof(string)));
        dt.Columns.Add(new DataColumn("Refund", typeof(string)));
        dt.Columns.Add(new DataColumn("Shift_Allowance", typeof(string)));
        dt.Columns.Add(new DataColumn("Perform_Inc", typeof(string)));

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
    protected void ddlMonth_SelectedIndexChanged(object sender, EventArgs e)
    {
        Load_AllowenceAndDeductionDet();
        Load_TwoDates();
    }
    protected void ddlFinYear_SelectedIndexChanged(object sender, EventArgs e)
    {
        Load_AllowenceAndDeductionDet();
        Load_TwoDates();
    }
    protected void txtFromDate_TextChanged(object sender, EventArgs e)
    {
        Load_AllowenceAndDeductionDet();
        Load_TwoDates();
    }
    protected void txtToDate_TextChanged(object sender, EventArgs e)
    {
        Load_AllowenceAndDeductionDet();
    }
    protected void txtTokenNo_TextChanged(object sender, EventArgs e)
    {
        string query;
        DataTable DT = new DataTable();

        query = "Select * from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        query = query + " And IsActive='Yes' And Wages='" + ddlWages.SelectedItem.Text + "' And ExistingCode='" + txtTokenNo.Text + "'";
        DT = objdata.RptEmployeeMultipleDetails(query);

        if (DT.Rows.Count != 0)
        {
            txtMachineID.SelectedValue = DT.Rows[0]["EmpNo"].ToString();
            txtEmpName.Text = DT.Rows[0]["FirstName"].ToString();

        }
        else
        {
            txtMachineID.SelectedValue = "-Select-";
            txtEmpName.Text = "";
            //txtTokenNo.Text = "";
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Token No not Data found.!');", true);
        }
    }

    // ===================== EXCEL DOWNLOAD / UPLOAD (Excel 97-2003, .xls) =====================

    // amount columns: same names in the Excel file and in eAlert_Deduction_Det
    private static readonly string[] AmountCols = {
        "Gas_Fire_Wood", "Mess_Deduction", "Guest_House", "CL_Food_Ded1", "CL_Food_Ded_2", "CL_Food_Ded_3",
        "CL_Food_Ded_4", "Tea_at_Pay_Time", "Agent_Advance", "Donation", "Medical_Treatment", "Mask_Shoe",
        "Staff_Club", "Women_Worker_Club", "Marriage_Deduction", "Fine", "Vechicle_Recovery", "Transport_Advance",
        "Aadhar_Card_Photo", "Health_Insurance", "Ayah_Deduction", "DRF", "Uniform", "Electricity", "LWF",
        "Cloth_Sales", "Other_Deduction", "Petti_Shop_Deduction", "Snacks_Deduction", "Staff_Welfare_Fund",
        "Excess_LOP_Deduction", "Notice_Pay_Recorvery", "Income_Tax", "Arrear", "Omitted_Wages", "Refund",
        "Shift_Allowance", "Perform_Inc", "OT_Wages"
    };

    private void ShowAlert(string message)
    {
        ScriptManager.RegisterStartupScript(this, this.GetType(), "window",
            "alert('" + HttpUtility.JavaScriptStringEncode(message) + "');", true);
    }

    private static string ExcelConnection(string path)
    {
        return "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + path + ";"
             + "Extended Properties=\"Excel 8.0;HDR=YES" + ";IMEX=1" + "\";"
             + "OLE DB Services=-4;";
    }

    private static bool TryReadDate(string text, out DateTime date)
    {
        return DateTime.TryParseExact(text.Trim(), new[] { "dd/MM/yyyy", "dd-MM-yyyy" },
            CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
    }

    // ---------------------------------- DOWNLOAD ----------------------------------

    protected void btndeduction_Format_Download_Click(object sender, EventArgs e)
    {
        if (ddlWages.SelectedValue == "" || ddlWages.SelectedValue == "0") { ShowAlert("Select the Grade"); return; }
        if (ddlMonth.SelectedIndex == 0) { ShowAlert("Select the Month"); return; }
        if (ddlFinYear.SelectedIndex == 0) { ShowAlert("Select the Fin.Year"); return; }

        byte[] file;
        try
        {
            DataTable employees = new DataTable();
            using (SqlConnection cn = new SqlConnection(ConfigurationManager.AppSettings["ConnectionString"]))
            using (SqlCommand cmd = new SqlCommand(
                "Select EmpNo as MachineID, ExistingCode as ExisistingCode, FirstName as EmpName from Employee_Mst"
                + " Where CompCode=@c and LocCode=@l and IsActive='Yes' and Wages=@w Order by ExistingCode", cn))
            {
                cmd.Parameters.AddWithValue("@c", SessionCcode);
                cmd.Parameters.AddWithValue("@l", SessionLcode);
                cmd.Parameters.AddWithValue("@w", ddlWages.SelectedItem.Text);
                new SqlDataAdapter(cmd).Fill(employees);
            }
            if (employees.Rows.Count == 0) { ShowAlert("No employees found for this Grade"); return; }

            file = CreateWorkbook(employees);
        }
        catch (Exception ex)
        {
            ShowAlert("Download failed: " + ex.Message);
            return;
        }

        // outside the try block, because Response.End stops the thread
        Response.Clear();
        Response.ContentType = "application/vnd.ms-excel";
        Response.AddHeader("content-disposition", "attachment; filename=Deduction_File.xls");
        Response.BinaryWrite(file);
        Response.End();
    }

    // builds a real Excel 97-2003 workbook (Calibri 11, thin borders, sheet "Sheet1") without any extra library
    private static byte[] CreateWorkbook(DataTable employees)
    {
        List<string> names = new List<string> { "MachineID", "ExisistingCode", "EmpName" };
        names.AddRange(AmountCols);

        List<string> texts = new List<string>();      // all text values, referred to by position
        MemoryStream cells = new MemoryStream();

        for (int c = 0; c < names.Count; c++) TextCell(cells, texts, 0, c, names[c]);

        for (int r = 0; r < employees.Rows.Count; r++)
        {
            for (int c = 0; c < names.Count; c++)
            {
                string text = c < 3 ? Convert.ToString(employees.Rows[r][c]) : "0";
                long number;
                if ((c == 0 || c >= 3) && long.TryParse(text, out number)) NumberCell(cells, r + 1, c, number);
                else TextCell(cells, texts, r + 1, c, text);
            }
        }

        // ---- sheet ----
        MemoryStream sheet = new MemoryStream();
        Record(sheet, 0x0809, Words(0x0600, 0x0010, 0x0DBB, 0x07CC, 0, 0, 6, 0));
        Record(sheet, 0x0225, Words(0, 300));                                       // row height 15 pt
        for (int c = 0; c < names.Count; c++)
        {
            int width = c == 2 ? 40 : Math.Max(names[c].Length + 3, 12);              // in characters
            Record(sheet, 0x007D, Words(c, c, width * 256, 16, 0, 0));
        }
        Record(sheet, 0x0200, Words(0, 0, employees.Rows.Count + 1, 0, 0, names.Count, 0));
        cells.WriteTo(sheet);
        Record(sheet, 0x023E, Words(0x06B6, 0, 0, 64, 0, 0, 0, 0, 0));
        Record(sheet, 0x000A, new byte[0]);

        // ---- workbook settings: fonts and cell styles ----
        MemoryStream head = new MemoryStream();
        Record(head, 0x0809, Words(0x0600, 0x0005, 0x0DBB, 0x07CC, 0, 0, 6, 0));
        Record(head, 0x0042, Words(1200));
        Record(head, 0x003D, Words(0, 0, 0x4000, 0x2000, 0x0038, 0, 0, 1, 600));

        List<byte> font = new List<byte>(Words(220, 0, 0x7FFF, 400, 0));              // 220 = 11 pt
        font.AddRange(new byte[] { 0, 2, 0, 0, 7, 1 });                               // 7 = length of "Calibri"
        font.AddRange(System.Text.Encoding.Unicode.GetBytes("Calibri"));
        for (int i = 0; i < 5; i++) Record(head, 0x0031, font.ToArray());

        for (int i = 0; i < 15; i++) Record(head, 0x00E0, Words(0, 0, 0xFFF5, 0x0020, i == 0 ? 0 : 0xF400, 0, 0, 0, 0, 0x20C0));
        Record(head, 0x00E0, Words(0, 0, 0x0001, 0x0020, 0, 0, 0, 0, 0, 0x20C0));     // style 15: normal
        Record(head, 0x00E0, Words(0, 0, 0x0001, 0x0020, 0x2000, 0x1111, 0x2040, 0x2040, 0, 0x20C0));   // style 16: bordered
        Record(head, 0x0293, new byte[] { 0x00, 0x80, 0x00, 0xFF });

        // ---- shared text table (split into several records when long) ----
        MemoryStream strings = new MemoryStream();
        List<byte> part = new List<byte>(BitConverter.GetBytes(texts.Count));
        part.AddRange(BitConverter.GetBytes(texts.Count));
        int type = 0x00FC;
        foreach (string text in texts)
        {
            string value = text.Length > 255 ? text.Substring(0, 255) : text;
            List<byte> item = new List<byte>(Words(value.Length));
            item.Add(1);                                                              // 1 = Unicode
            item.AddRange(System.Text.Encoding.Unicode.GetBytes(value));
            if (part.Count + item.Count > 8224)
            {
                Record(strings, type, part.ToArray());
                part.Clear();
                type = 0x003C;
            }
            part.AddRange(item);
        }
        Record(strings, type, part.ToArray());

        // sheet name record; it stores where the sheet starts in the file
        int sheetStart = (int)head.Length + 4 + 14 + (int)strings.Length + 4;
        List<byte> bound = new List<byte>(BitConverter.GetBytes(sheetStart));
        bound.AddRange(new byte[] { 0, 0, 6, 0 });
        bound.AddRange(System.Text.Encoding.ASCII.GetBytes("Sheet1"));
        Record(head, 0x0085, bound.ToArray());
        strings.WriteTo(head);
        Record(head, 0x000A, new byte[0]);
        sheet.WriteTo(head);

        return WrapAsXlsFile(head.ToArray());
    }

    private static byte[] Words(params int[] values)
    {
        byte[] bytes = new byte[values.Length * 2];
        for (int i = 0; i < values.Length; i++)
        {
            bytes[i * 2] = (byte)values[i];
            bytes[i * 2 + 1] = (byte)(values[i] >> 8);
        }
        return bytes;
    }

    private static void Record(Stream stream, int type, byte[] data)
    {
        stream.Write(Words(type, data.Length), 0, 4);
        stream.Write(data, 0, data.Length);
    }

    private static void TextCell(Stream stream, List<string> texts, int row, int col, string text)
    {
        List<byte> data = new List<byte>(Words(row, col, 16));
        data.AddRange(BitConverter.GetBytes(texts.Count));
        texts.Add(text);
        Record(stream, 0x00FD, data.ToArray());
    }

    private static void NumberCell(Stream stream, int row, int col, double value)
    {
        List<byte> data = new List<byte>(Words(row, col, 16));
        data.AddRange(BitConverter.GetBytes(value));
        Record(stream, 0x0203, data.ToArray());
    }

    // puts the workbook data inside the .xls file container
    private static byte[] WrapAsXlsFile(byte[] book)
    {
        int length = Math.Max((book.Length + 511) / 512 * 512, 4096);
        int dataSectors = length / 512;
        int fatSectors = 1;
        while (fatSectors * 128 < dataSectors + 1 + fatSectors) fatSectors++;
        if (fatSectors > 109) throw new ApplicationException("Too many employees for one Excel file");

        int directory = dataSectors;
        int firstFat = dataSectors + 1;
        byte[] file = new byte[512 * (1 + dataSectors + 1 + fatSectors)];

        // file header
        new byte[] { 0xD0, 0xCF, 0x11, 0xE0, 0xA1, 0xB1, 0x1A, 0xE1 }.CopyTo(file, 0);
        Words(0x003E, 0x0003, 0xFFFE, 9, 6).CopyTo(file, 24);
        PutInt(file, 44, fatSectors);
        PutInt(file, 48, directory);
        PutInt(file, 56, 4096);
        PutInt(file, 60, -2);
        PutInt(file, 68, -2);
        for (int i = 0; i < 109; i++) PutInt(file, 76 + i * 4, i < fatSectors ? firstFat + i : -1);

        book.CopyTo(file, 512);

        // directory
        int dir = 512 * (1 + directory);
        DirectoryEntry(file, dir, "Root Entry", 5, 1, -2, 0);
        DirectoryEntry(file, dir + 128, "Workbook", 2, -1, 0, length);
        DirectoryEntry(file, dir + 256, "", 0, -1, 0, 0);
        DirectoryEntry(file, dir + 384, "", 0, -1, 0, 0);

        // allocation table
        int fat = 512 * (1 + firstFat);
        for (int i = 0; i < fatSectors * 128; i++)
        {
            int next = -1;
            if (i < dataSectors) next = i == dataSectors - 1 ? -2 : i + 1;
            else if (i == directory) next = -2;
            else if (i < firstFat + fatSectors) next = -3;
            PutInt(file, fat + i * 4, next);
        }
        return file;
    }

    private static void DirectoryEntry(byte[] file, int at, string name, byte type, int child, int start, int size)
    {
        System.Text.Encoding.Unicode.GetBytes(name).CopyTo(file, at);
        if (name.Length > 0) Words((name.Length + 1) * 2).CopyTo(file, at + 64);
        file[at + 66] = type;
        file[at + 67] = 1;
        PutInt(file, at + 68, -1);
        PutInt(file, at + 72, -1);
        PutInt(file, at + 76, child);
        PutInt(file, at + 116, start);
        PutInt(file, at + 120, size);
    }

    private static void PutInt(byte[] file, int at, int value)
    {
        BitConverter.GetBytes(value).CopyTo(file, at);
    }

    // ----------------------------------- UPLOAD -----------------------------------

    protected void btnUpload_Click(object sender, EventArgs e)
    {
        if (ddlWages.SelectedValue == "" || ddlWages.SelectedValue == "0") { ShowAlert("Select the Grade"); return; }
        if (ddlMonth.SelectedIndex == 0) { ShowAlert("Select the Month"); return; }
        if (ddlFinYear.SelectedIndex == 0) { ShowAlert("Select the Fin.Year"); return; }

        DateTime from, to;
        if (!TryReadDate(txtFromDate.Text, out from)) { ShowAlert("Enter the From Date as dd/MM/yyyy"); return; }
        if (!TryReadDate(txtToDate.Text, out to)) { ShowAlert("Enter the To Date as dd/MM/yyyy"); return; }
        if (to < from) { ShowAlert("To Date is before From Date"); return; }

        int finYear = from.Month <= 3 ? from.Year - 1 : from.Year;
        if (finYear + "-" + (finYear + 1) != ddlFinYear.SelectedItem.Text) { ShowAlert("Check With Financial Year"); return; }

        if (!FileUpload.HasFile) { ShowAlert("Choose the Excel file to upload"); return; }
        if (Path.GetExtension(FileUpload.FileName).ToLower() != ".xls")
        {
            ShowAlert("Upload an Excel 97-2003 Workbook (.xls) file");
            return;
        }

        string path = null;
        try
        {
            string folder = Server.MapPath("Upload");
            Directory.CreateDirectory(folder);
            path = Path.Combine(folder, Guid.NewGuid().ToString("N") + ".xls");
            FileUpload.SaveAs(path);

            DataTable sheet = ReadWorkbook(path);
            int count = SaveRows(sheet, finYear.ToString(), from, to);

            ShowAlert("Uploaded Successfully. Employees saved: " + count);
            Load_AllowenceAndDeductionDet();
        }
        catch (ApplicationException ex)
        {
            ShowAlert(ex.Message + ". Nothing was uploaded.");
        }
        catch (Exception ex)
        {
            ShowAlert("Upload failed: " + ex.Message);
        }
        finally
        {
            if (path != null) { try { File.Delete(path); } catch { } }
        }
    }

    private static DataTable ReadWorkbook(string path)
    {
        using (OleDbConnection cn = new OleDbConnection(ExcelConnection(path)))
        {
            cn.Open();

            // use Sheet1 if present, otherwise the first worksheet
            DataTable schema = cn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
            List<string> sheets = schema.Rows.Cast<DataRow>()
                .Select(r => r["TABLE_NAME"].ToString())
                .Where(n => n.Trim('\'').EndsWith("$"))
                .ToList();
            if (sheets.Count == 0) throw new ApplicationException("No worksheet found in the file");
            string name = sheets.Contains("Sheet1$") ? "Sheet1$" : sheets[0].Trim('\'');

            DataTable dt = new DataTable();
            using (OleDbDataAdapter da = new OleDbDataAdapter("SELECT * FROM [" + name + "]", cn))
                da.Fill(dt);

            foreach (DataColumn c in dt.Columns) c.ColumnName = c.ColumnName.Replace(" ", "");
            return dt;
        }
    }

    // checks every row and saves all of them, or none
    private int SaveRows(DataTable sheet, string finYear, DateTime from, DateTime to)
    {
        foreach (string col in new[] { "MachineID", "ExisistingCode", "EmpName" }.Concat(AmountCols))
        {
            if (!sheet.Columns.Contains(col)) throw new ApplicationException("Column missing in the file: " + col);
        }

        using (SqlConnection cn = new SqlConnection(ConfigurationManager.AppSettings["ConnectionString"]))
        {
            cn.Open();
            using (SqlTransaction tran = cn.BeginTransaction())   // not committed = rolled back
            {
                using (SqlCommand cmd = new SqlCommand(
                    "Select Count(*) from SalaryDetails where Month=@m and FinancialYear=@y and Ccode=@c and Lcode=@l"
                    + " and convert(datetime,FromDate,105)=@f and convert(datetime,ToDate,105)=@t and Salary_Conform='1'", cn, tran))
                {
                    AddKeys(cmd, finYear);
                    cmd.Parameters.AddWithValue("@f", from);
                    cmd.Parameters.AddWithValue("@t", to);
                    if ((int)cmd.ExecuteScalar() > 0)
                        throw new ApplicationException("Salary is already calculated for " + ddlMonth.SelectedItem.Text);
                }

                HashSet<string> done = new HashSet<string>();
                for (int j = 0; j < sheet.Rows.Count; j++)
                {
                    DataRow row = sheet.Rows[j];
                    string rowNo = " (Excel row " + (j + 2) + ")";
                    string machineId = Convert.ToString(row["MachineID"]).Trim();
                    string code = Convert.ToString(row["ExisistingCode"]).Trim();
                    string empName = Convert.ToString(row["EmpName"]).Trim();

                    if (machineId == "" && code == "" && empName == "") continue;   // blank line
                    if (machineId == "") throw new ApplicationException("Enter the Machine ID" + rowNo);
                    if (code == "") throw new ApplicationException("Enter the Existing Code" + rowNo);
                    if (empName == "") throw new ApplicationException("Enter the Name" + rowNo);
                    if (!done.Add(machineId)) throw new ApplicationException("Employee appears twice" + rowNo);

                    using (SqlCommand cmd = new SqlCommand(
                        "Select Count(*) from Employee_Mst where Convert(varchar(50),EmpNo)=@id and ExistingCode=@code"
                        + " and CompCode=@c and LocCode=@l and Wages=@w", cn, tran))
                    {
                        AddKeys(cmd, finYear);
                        cmd.Parameters.AddWithValue("@id", machineId);
                        cmd.Parameters.AddWithValue("@code", code);
                        if ((int)cmd.ExecuteScalar() == 0)
                            throw new ApplicationException("Employee does not match the selected Grade" + rowNo);
                    }

                    List<string> amounts = new List<string>();
                    foreach (string col in AmountCols)
                    {
                        string text = Convert.ToString(row[col]).Trim();
                        decimal value = 0;
                        if (text != "" && !decimal.TryParse(text, NumberStyles.Any, CultureInfo.CurrentCulture, out value))
                            throw new ApplicationException("Invalid amount in " + col + rowNo);
                        amounts.Add(value.ToString(CultureInfo.InvariantCulture));
                    }

                    // replace the old record of this employee for the month
                    using (SqlCommand cmd = new SqlCommand(
                        "Delete from eAlert_Deduction_Det where Ccode=@c and Lcode=@l and [Month]=@m"
                        + " and FinancialYear=@y and MachineID=@id", cn, tran))
                    {
                        AddKeys(cmd, finYear);
                        cmd.Parameters.AddWithValue("@id", machineId);
                        cmd.ExecuteNonQuery();
                    }

                    string insert = "Insert Into eAlert_Deduction_Det(Ccode,Lcode,[Month],FinancialYear,Wages,MachineID,ExisistingCode,EmpName,"
                        + "FromDate_Str,FromDate,ToDate_Str,ToDate," + string.Join(",", AmountCols.Select(n => "[" + n + "]").ToArray())
                        + ") Values(@c,@l,@m,@y,@w,@id,@code,@name,@fs,@fd,@ts,@td,"
                        + string.Join(",", AmountCols.Select((n, i) => "@a" + i).ToArray()) + ")";

                    using (SqlCommand cmd = new SqlCommand(insert, cn, tran))
                    {
                        AddKeys(cmd, finYear);
                        cmd.Parameters.AddWithValue("@id", machineId);
                        cmd.Parameters.AddWithValue("@code", code);
                        cmd.Parameters.AddWithValue("@name", empName);
                        cmd.Parameters.AddWithValue("@fs", from.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture));
                        cmd.Parameters.AddWithValue("@fd", from.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture));
                        cmd.Parameters.AddWithValue("@ts", to.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture));
                        cmd.Parameters.AddWithValue("@td", to.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture));
                        for (int i = 0; i < amounts.Count; i++) cmd.Parameters.AddWithValue("@a" + i, amounts[i]);
                        cmd.ExecuteNonQuery();
                    }
                }

                if (done.Count == 0) throw new ApplicationException("The file has no employee rows");
                tran.Commit();
                return done.Count;
            }
        }
    }

    private void AddKeys(SqlCommand cmd, string finYear)
    {
        cmd.Parameters.AddWithValue("@c", SessionCcode);
        cmd.Parameters.AddWithValue("@l", SessionLcode);
        cmd.Parameters.AddWithValue("@m", ddlMonth.SelectedItem.Text);
        cmd.Parameters.AddWithValue("@y", finYear);
        cmd.Parameters.AddWithValue("@w", ddlWages.SelectedItem.Text);
    }
}