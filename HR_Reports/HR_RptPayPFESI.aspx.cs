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
using Altius.BusinessAccessLayer.BALDataAccess;
using System.Data.SqlClient;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System.Globalization;

public partial class HR_Reports_HR_RptPayPFESI : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();
    DateTime TransDate;
    string SessionAdmin;
    string Stafflabour;
    string SessionCcode;
    string SessionLcode;
    string SessionUserType;
    string SessionUserName;
    string SessionUserID;
    string SessionRights;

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
        SessionRights = ""; //Session["Rights"].ToString();
        SessionUserType = Session["Isadmin"].ToString();
        if (!IsPostBack)
        {
            Months_load();
            Load_Division();
            Load_WagesType();
        }
    }

    private void Months_load()
    {

        //Financial Year Add
        int currentYear = Utility.GetFinancialYear;
        txtFinancial_Year.Items.Add("-Select-");
        txtFrom_Month.Items.Add("-Select-");
        txtPFMonth.Items.Add("-Select-");
        for (int i = 0; i <= 11; i++)
        {
            txtFinancial_Year.Items.Add(new System.Web.UI.WebControls.ListItem(currentYear.ToString() + "-" + Convert.ToString(currentYear + 1), currentYear.ToString()));
            currentYear = currentYear - 1;
        }
        txtFinancial_Year.SelectedIndex = 1;
        //Single Year Add
        txtYear.Items.Add("-Select-");
        currentYear = Utility.GetCurrentYearOnly;
        for (int i = 0; i < 10; i++)
        {
            txtYear.Items.Add(new System.Web.UI.WebControls.ListItem(currentYear.ToString(), currentYear.ToString()));
            //  ddlShowYear.Items.Add(new ListItem(currentYear.ToString() + "-" + Convert.ToString(currentYear + 1), currentYear.ToString()));
            currentYear = currentYear - 1;
        }
        txtYear.SelectedIndex = 1;


        //Month Add
        System.Globalization.DateTimeFormatInfo mfi = new
        System.Globalization.DateTimeFormatInfo();
        string strMonthName = "";
        for (int i = 3; i <= 11; i++)
        {
            //strMonthName = mfi.GetAbbreviatedMonthName(i + 1).ToString();
            strMonthName = mfi.GetMonthName(i + 1).ToString();
            txtFrom_Month.Items.Add(strMonthName);
            txtPFMonth.Items.Add(strMonthName);
        }
        for (int i = 0; i <= 2; i++)
        {
            strMonthName = mfi.GetMonthName(i + 1).ToString();
            txtFrom_Month.Items.Add(strMonthName);
            txtPFMonth.Items.Add(strMonthName);
        }

    }

    private void Load_Division()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        txtDivision.Items.Clear();
        txtDivision_PF.Items.Clear();
        query = "Select * from Division_Master where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";

        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        txtDivision.DataSource = dtdsupp;
        txtDivision_PF.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["Division"] = "-Select-";
        dr["Division"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);



        txtDivision.DataTextField = "Division";
        txtDivision.DataValueField = "Division";
        txtDivision.DataBind();

        txtDivision_PF.DataTextField = "Division";
        txtDivision_PF.DataValueField = "Division";
        txtDivision_PF.DataBind();
    }
    private void Load_WagesType()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        txtEmployeeType.Items.Clear();
        query = "Select *from MstEmployeeType";
        if (ddlcategory.SelectedItem.Text == "STAFF")
        {
            query = query + " where EmpCategory='1'";
        }
        else if (ddlcategory.SelectedItem.Text == "LABOUR")
        {
            query = query + " where EmpCategory='2'";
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

    protected void ddlcategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        Load_WagesType();
    }

    protected void btnexport_Click(object sender, EventArgs e)
    {
        //All Header Details Get
        string CmpName = "";
        string Cmpaddress = "";
        string From_Month_DB = "";
        string Department_ID = "";
        string NetPay_Count = "";
        bool ErrFlag = false;
        string query = "";
        DataTable NetPay_DT = new DataTable();

        if (txtFrom_Month.SelectedValue == "" || txtFrom_Month.SelectedValue == "-Select-")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select the Month Properly');", true);
            ErrFlag = true;
        }

        int YR = 0;
        if (!ErrFlag)
        {
            if (txtFrom_Month.SelectedItem.Text == "January")
            {
                YR = Convert.ToInt32(txtFinancial_Year.SelectedValue);
                YR = YR + 1;
            }
            else if (txtFrom_Month.SelectedItem.Text == "February")
            {
                YR = Convert.ToInt32(txtFinancial_Year.SelectedValue);
                YR = YR + 1;
            }
            else if (txtFrom_Month.SelectedItem.Text == "March")
            {
                YR = Convert.ToInt32(txtFinancial_Year.SelectedValue);
                YR = YR + 1;
            }
            else
            {
                YR = Convert.ToInt32(txtFinancial_Year.SelectedValue);
            }

            if (txtFrom_Month.SelectedValue != "0") { From_Month_DB = txtFrom_Month.SelectedItem.Text.ToString(); }

            int Fin_Year_DB = 0;
            string[] Fin_Year_Split = txtFinancial_Year.SelectedItem.Text.Split('-');
            Fin_Year_DB = Convert.ToInt32(Fin_Year_Split[0].ToString());

            string Str_ChkLeft = "";
            if (ChkLeft.Checked == true)
            {
                Str_ChkLeft = "1";
            }
            else { Str_ChkLeft = "0"; }

            ResponseHelper.Redirect("HR_RptPFESIView.aspx?Months=" + From_Month_DB + "&yr=" + Fin_Year_DB + "&ReportType=" + rbsalary.SelectedValue + "&Leftdate=" + txtLeftDate.Text + "&Division=" + txtDivision.Text.ToString() + "&Left_Emp=" + Str_ChkLeft.ToString(), "_blank", "");



            ////OLD Report Command
            //query = "Select Distinct EmpDet.Department,MstDpt.DepartmentNm,SalDet.WagesType from EmployeeDetails EmpDet" + 
            //        " inner Join MstDepartment as MstDpt on MstDpt.DepartmentCd = EmpDet.Department" +
            //        " inner Join SalaryDetails SalDet on SalDet.EmpNo=EmpDet.EmpNo where EmpDet.Ccode='" + SessionCcode + "'" +
            //        " and EmpDet.Lcode='" + SessionLcode + "' and SalDet.WagesType='" + rbsalary.SelectedValue + "'" + 
            //        " and SalDet.Month='" + From_Month_DB + "' and SalDet.FinancialYear='" + Fin_Year_DB + "'" +
            //        " Order by MstDpt.DepartmentNm Asc";

            //SqlCommand cmd = new SqlCommand(query, con);
            //DataTable Department_Dt = new DataTable();
            //SqlDataAdapter sda = new SqlDataAdapter(cmd);
            //con.Open();
            //sda.Fill(Department_Dt);
            //con.Close();

            ////Excel Write
            //string attachment = "attachment; filename=SalaryAbstractDetails.xls";
            //Response.ClearContent();
            //Response.AddHeader("content-disposition", attachment);
            //Response.ContentType = "application/ms-excel";

            //DataTable dt = new DataTable();
            //dt = objdata.Company_retrive(SessionCcode, SessionLcode);
            //if (dt.Rows.Count > 0)
            //{
            //    CmpName = dt.Rows[0]["Cname"].ToString();
            //    Cmpaddress = (dt.Rows[0]["Address1"].ToString() + ", " + dt.Rows[0]["Address2"].ToString() + ", " + dt.Rows[0]["Location"].ToString() + "-" + dt.Rows[0]["Pincode"].ToString());
            //}

            //StringWriter stw = new StringWriter();
            //HtmlTextWriter htextw = new HtmlTextWriter(stw);
            ////griddept.RenderControl(htextw);

            //Response.Write("<table>");
            //Response.Write("<tr align='Center'>");
            //Response.Write("<td colspan='16' style='font-size:16.0pt;font-weight:bold;text-decoration:underline;''>");
            //Response.Write("MURUGAN TEXTILES");
            //Response.Write("</td>");
            //Response.Write("</tr>");
            //Response.Write("<tr align='Center'>");
            //Response.Write("<td colspan='16' style='font-size:13.0pt;font-weight:bold;text-decoration:underline;''>");
            //Response.Write("" + SessionLcode + "");
            //Response.Write("</td>");
            //Response.Write("</tr>");
            //Response.Write("<tr align='Center'>");
            //Response.Write("<td colspan='16' style='font-size:12.0pt;font-weight:bold;text-decoration:underline;''>");
            //Response.Write("" + Cmpaddress + "");
            //Response.Write("</td>");
            //Response.Write("</tr>");

            //if (rbsalary.SelectedValue == "2")
            //{
            //    Response.Write("<tr align='center'>");
            //    Response.Write("<td colspan='16' style='font-size:11.0pt;font-weight:bold;text-decoration:underline;''>");
            //    Response.Write("SALARY ABSTRACT THE MONTH OF " + txtFrom_Month.SelectedValue.ToUpper().ToString() + " - " + YR);
            //    Response.Write("</td>");
            //    Response.Write("</tr>");
            //}
            //else
            //{
            //    Response.Write("<tr align='center'>");
            //    Response.Write("<td colspan='16' style='font-size:11.0pt;font-weight:bold;text-decoration:underline;''>");
            //    Response.Write("SALARY ABSTRACT THE MONTH OF " + txtfrom.Text + " - " + txtTo.Text);
            //    Response.Write("</td>");
            //    Response.Write("</tr>");
            //}
            //Response.Write("</table>");

            ////Report Column Heading Add
            //Response.Write("<table border='1' style='font-weight:bold;'><tr align='center' style='vertical-align: middle;'>");
            //Response.Write("<td rowspan='3'>S.NO</td><td rowspan='3'>DEPARTMENT</td><td colspan='4'>STAFFS</td>");

            //Response.Write("<td colspan='7'>LABOUR</td><td rowspan='3'>BANK <br/>TOTAL <br/>AMOUNT</td><td rowspan='3'>CASH <br/>TOTAL <br/>AMOUNT</td><td rowspan='3'>GRAND <br/>TOTAL <br/>AMOUNT</td>");
            ////Response.Write("<td colspan='8'>LABOUR</td><td rowspan='3'>BANK <br/>TOTAL <br/>AMOUNT</td><td rowspan='3'>CASH <br/>TOTAL <br/>AMOUNT</td><td rowspan='3'>GRAND <br/>TOTAL <br/>AMOUNT</td>");

            //Response.Write("</tr><tr align='center' style='vertical-align: middle;'>");
            //Response.Write("<td colspan='2'>GENERAL</td><td colspan='2'>REGULAR</td><td colspan='2'>WORKERS</td><td colspan='2'>CONTRACT</td>");
            //Response.Write("<td rowspan='2'>LEADER COMMISION <br/>& INSENTIVE</td><td rowspan='2'>LABOUR <br/>INSENTIVE</td><td rowspan='2'>HOSTEL GIRLS <br/>INSENTIVE</td>");

            ////Response.Write("<td rowspan='2'>OT Amount</td>");

            //Response.Write("</tr><tr align='center' style='vertical-align: middle;'>");
            //Response.Write("<td>BANK</td><td>CASH</td><td>BANK</td><td>CASH</td><td>BANK</td><td>CASH</td><td>BANK</td><td>CASH</td>");
            //Response.Write("</tr></table>");


            //Int32 Grand_Tot_Start;
            //Int32 Grand_Tot_End;
            //Grand_Tot_Start = 7;
            //for (int i = 0; i < Department_Dt.Rows.Count; i++)
            //{
            //    NetPay_Count = "";
            //    Response.Write("<table border='1'><tr>");
            //    Response.Write("<td>" + (Convert.ToDecimal(i) + Convert.ToDecimal(1)).ToString() + "</td>");
            //    Response.Write("<td align='center'>" + Department_Dt.Rows[i]["DepartmentNm"].ToString() + "</td>");
            //    Department_ID = Department_Dt.Rows[i]["Department"].ToString();

            //    //General Staff Bank Sum Total
            //    query = "Select sum(SalDet.NetPay) as NetPay from SalaryDetails SalDet,EmployeeDetails EmpDet,OfficialProfile OP where EmpDet.EmpNo=SalDet.EmpNo and OP.EmpNo=SalDet.EmpNo" +
            //    " and SalDet.Month='" + From_Month_DB + "' and SalDet.FinancialYear='" + Fin_Year_DB + "' and EmpDet.StafforLabor='S'" +
            //    " and EmpDet.Ccode='" + SessionCcode + "' and EmpDet.Lcode='" + SessionLcode + "' and SalDet.Salarythrough='2'" +
            //    " and EmpDet.Department='" + Department_ID + "' and SalDet.WagesType='" + rbsalary.SelectedValue + "' and EmpDet.EmployeeType='1'";
            //    NetPay_DT = objdata.RptEmployeeMultipleDetails(query);
            //    if (NetPay_DT.Rows[0][0].ToString() != "" && NetPay_DT.Rows[0][0].ToString() != "0.00") { NetPay_Count = NetPay_DT.Rows[0][0].ToString(); }
            //    Response.Write("<td>" + NetPay_Count + "</td>"); NetPay_Count = "";

            //    //General Staff CASH Sum Total
            //    query = "Select sum(SalDet.NetPay) as NetPay from SalaryDetails SalDet,EmployeeDetails EmpDet,OfficialProfile OP where EmpDet.EmpNo=SalDet.EmpNo and OP.EmpNo=SalDet.EmpNo" +
            //    " and SalDet.Month='" + From_Month_DB + "' and SalDet.FinancialYear='" + Fin_Year_DB + "' and EmpDet.StafforLabor='S'" +
            //    " and EmpDet.Ccode='" + SessionCcode + "' and EmpDet.Lcode='" + SessionLcode + "' and SalDet.Salarythrough='1'" +
            //    " and EmpDet.Department='" + Department_ID + "' and SalDet.WagesType='" + rbsalary.SelectedValue + "' and EmpDet.EmployeeType='1'";
            //    NetPay_DT = objdata.RptEmployeeMultipleDetails(query);
            //    if (NetPay_DT.Rows[0][0].ToString() != "" && NetPay_DT.Rows[0][0].ToString() != "0.00") { NetPay_Count = NetPay_DT.Rows[0][0].ToString(); }
            //    Response.Write("<td>" + NetPay_Count + "</td>"); NetPay_Count = "";

            //    //REGULAR Staff Bank Sum Total
            //    query = "Select sum(SalDet.NetPay) as NetPay from SalaryDetails SalDet,EmployeeDetails EmpDet,OfficialProfile OP where EmpDet.EmpNo=SalDet.EmpNo and OP.EmpNo=SalDet.EmpNo" +
            //    " and SalDet.Month='" + From_Month_DB + "' and SalDet.FinancialYear='" + Fin_Year_DB + "' and EmpDet.StafforLabor='S'" +
            //    " and EmpDet.Ccode='" + SessionCcode + "' and EmpDet.Lcode='" + SessionLcode + "' and SalDet.Salarythrough='2'" +
            //    " and EmpDet.Department='" + Department_ID + "' and SalDet.WagesType='" + rbsalary.SelectedValue + "' and EmpDet.EmployeeType='2'";
            //    NetPay_DT = objdata.RptEmployeeMultipleDetails(query);
            //    if (NetPay_DT.Rows[0][0].ToString() != "" && NetPay_DT.Rows[0][0].ToString() != "0.00") { NetPay_Count = NetPay_DT.Rows[0][0].ToString(); }
            //    Response.Write("<td>" + NetPay_Count + "</td>"); NetPay_Count = "";

            //    //REGULAR Staff CASH Sum Total
            //    query = "Select sum(SalDet.NetPay) as NetPay from SalaryDetails SalDet,EmployeeDetails EmpDet,OfficialProfile OP where EmpDet.EmpNo=SalDet.EmpNo and OP.EmpNo=SalDet.EmpNo" +
            //    " and SalDet.Month='" + From_Month_DB + "' and SalDet.FinancialYear='" + Fin_Year_DB + "' and EmpDet.StafforLabor='S'" +
            //    " and EmpDet.Ccode='" + SessionCcode + "' and EmpDet.Lcode='" + SessionLcode + "' and SalDet.Salarythrough='1'" +
            //    " and EmpDet.Department='" + Department_ID + "' and SalDet.WagesType='" + rbsalary.SelectedValue + "' and EmpDet.EmployeeType='2'";
            //    NetPay_DT = objdata.RptEmployeeMultipleDetails(query);
            //    if (NetPay_DT.Rows[0][0].ToString() != "" && NetPay_DT.Rows[0][0].ToString() != "0.00") { NetPay_Count = NetPay_DT.Rows[0][0].ToString(); }
            //    Response.Write("<td>" + NetPay_Count + "</td>"); NetPay_Count = "";

            //    //WORKER LABOUR Bank Sum Total
            //    query = "Select sum(SalDet.NetPay) as NetPay from SalaryDetails SalDet,EmployeeDetails EmpDet,OfficialProfile OP where EmpDet.EmpNo=SalDet.EmpNo and OP.EmpNo=SalDet.EmpNo" +
            //    " and SalDet.Month='" + From_Month_DB + "' and SalDet.FinancialYear='" + Fin_Year_DB + "' and EmpDet.StafforLabor='L'" +
            //    " and EmpDet.Ccode='" + SessionCcode + "' and EmpDet.Lcode='" + SessionLcode + "' and SalDet.Salarythrough='2'" +
            //    " and EmpDet.Department='" + Department_ID + "' and SalDet.WagesType='" + rbsalary.SelectedValue + "' and EmpDet.EmployeeType='4'";
            //    NetPay_DT = objdata.RptEmployeeMultipleDetails(query);
            //    if (NetPay_DT.Rows[0][0].ToString() != "" && NetPay_DT.Rows[0][0].ToString() != "0.00") { NetPay_Count = NetPay_DT.Rows[0][0].ToString(); }
            //    Response.Write("<td>" + NetPay_Count + "</td>"); NetPay_Count = "";



            //    //WORKER LABOUR CASH Sum Total
            //    query = "Select sum(SalDet.NetPay) as NetPay from SalaryDetails SalDet,EmployeeDetails EmpDet,OfficialProfile OP where EmpDet.EmpNo=SalDet.EmpNo and OP.EmpNo=SalDet.EmpNo" +
            //    " and SalDet.Month='" + From_Month_DB + "' and SalDet.FinancialYear='" + Fin_Year_DB + "' and EmpDet.StafforLabor='L'" +
            //    " and EmpDet.Ccode='" + SessionCcode + "' and EmpDet.Lcode='" + SessionLcode + "' and SalDet.Salarythrough='1'" +
            //    " and EmpDet.Department='" + Department_ID + "' and SalDet.WagesType='" + rbsalary.SelectedValue + "' and EmpDet.EmployeeType='4'";
            //    NetPay_DT = objdata.RptEmployeeMultipleDetails(query);
            //    if (NetPay_DT.Rows[0][0].ToString() != "" && NetPay_DT.Rows[0][0].ToString() != "0.00") { NetPay_Count = NetPay_DT.Rows[0][0].ToString(); }
            //    Response.Write("<td>" + NetPay_Count + "</td>"); NetPay_Count = "";

            //    //CONTRACT LABOUR Bank Sum Total
            //    query = "Select sum(SalDet.NetPay) as NetPay from SalaryDetails SalDet,EmployeeDetails EmpDet,OfficialProfile OP where EmpDet.EmpNo=SalDet.EmpNo and OP.EmpNo=SalDet.EmpNo" +
            //    " and SalDet.Month='" + From_Month_DB + "' and SalDet.FinancialYear='" + Fin_Year_DB + "' and EmpDet.StafforLabor='L'" +
            //    " and EmpDet.Ccode='" + SessionCcode + "' and EmpDet.Lcode='" + SessionLcode + "' and SalDet.Salarythrough='2'" +
            //    " and EmpDet.Department='" + Department_ID + "' and SalDet.WagesType='" + rbsalary.SelectedValue + "' and EmpDet.EmployeeType='3'";
            //    NetPay_DT = objdata.RptEmployeeMultipleDetails(query);
            //    if (NetPay_DT.Rows[0][0].ToString() != "" && NetPay_DT.Rows[0][0].ToString() != "0.00") { NetPay_Count = NetPay_DT.Rows[0][0].ToString(); }
            //    Response.Write("<td>" + NetPay_Count + "</td>"); NetPay_Count = "";

            //    //CONTRACT LABOUR CASH Sum Total
            //    query = "Select sum(SalDet.NetPay) as NetPay from SalaryDetails SalDet,EmployeeDetails EmpDet,OfficialProfile OP where EmpDet.EmpNo=SalDet.EmpNo and OP.EmpNo=SalDet.EmpNo" +
            //    " and SalDet.Month='" + From_Month_DB + "' and SalDet.FinancialYear='" + Fin_Year_DB + "' and EmpDet.StafforLabor='L'" +
            //    " and EmpDet.Ccode='" + SessionCcode + "' and EmpDet.Lcode='" + SessionLcode + "' and SalDet.Salarythrough='1'" +
            //    " and EmpDet.Department='" + Department_ID + "' and SalDet.WagesType='" + rbsalary.SelectedValue + "' and EmpDet.EmployeeType='3'";
            //    NetPay_DT = objdata.RptEmployeeMultipleDetails(query);
            //    if (NetPay_DT.Rows[0][0].ToString() != "" && NetPay_DT.Rows[0][0].ToString() != "0.00") { NetPay_Count = NetPay_DT.Rows[0][0].ToString(); }
            //    Response.Write("<td>" + NetPay_Count + "</td>"); NetPay_Count = "";

            //    //LEADER COMMISION & INSENTIVE Amount
            //    query = "Select round(sum(TL.TLCommission) + sum(TL.TLIncentive),0) as NetPay  from TeamLeader_Commission TL,EmployeeDetails ED,SalaryDetails SalDet where ED.EmpNo=TL.TLEmpNo and SalDet.EmpNo=TL.TLEmpNo" +
            //    " and TL.Months='" + From_Month_DB + "' and TL.FinancialYear='" + Fin_Year_DB + "' and TL.Ccode='" + SessionCcode + "' and TL.Lcode='" + SessionLcode + "' and ED.Department='" + Department_ID + "' and SalDet.WagesType='" + rbsalary.SelectedValue + "'";
            //    NetPay_DT = objdata.RptEmployeeMultipleDetails(query);
            //    if (NetPay_DT.Rows[0][0].ToString() != "" && NetPay_DT.Rows[0][0].ToString() != "0.00") { NetPay_Count = NetPay_DT.Rows[0][0].ToString(); }
            //    Response.Write("<td>" + NetPay_Count + "</td>"); NetPay_Count = "";

            //    //Workers labour Incentive Amount
            //    query = "Select round(sum(WI.Amount),0) as NetPay from EmployeeDetails ED,Worker_Incentive WI,SalaryDetails SalDet where WI.EmpNo=ED.EmpNo and SalDet.EmpNo=WI.EmpNo" +
            //    " and ED.Ccode='" + SessionCcode + "' and ED.Lcode='" + SessionLcode + "' and WI.Ccode='" + SessionCcode + "' and WI.Lcode='" + SessionLcode + "'" +
            //    " and WI.Months='" + From_Month_DB + "' and WI.Fyear='" + Fin_Year_DB + "' and ED.Department='" + Department_ID + "' and SalDet.WagesType='" + rbsalary.SelectedValue + "'";
            //    NetPay_DT = objdata.RptEmployeeMultipleDetails(query);
            //    if (NetPay_DT.Rows[0][0].ToString() != "" && NetPay_DT.Rows[0][0].ToString() != "0.00") { NetPay_Count = NetPay_DT.Rows[0][0].ToString(); }
            //    Response.Write("<td>" + NetPay_Count + "</td>"); NetPay_Count = "";

            //    //Hostel labour Incentive Amount
            //    query = "Select SUM(Amt) AS NetPay from EmployeeDetails ED,HostelIncentive_data HI,SalaryDetails SalDet where HI.EmpNo=ED.EmpNo and SalDet.EmpNo=HI.EmpNo and HI.Ccode='" + SessionCcode + "'" +
            //    " and HI.Lcode='" + SessionLcode + "' and HI.Months='" + From_Month_DB + "' and HI.Finance='" + Fin_Year_DB + "' and ED.Ccode='" + SessionCcode + "'" +
            //    " and ED.Lcode='" + SessionLcode + "' and ED.Department='" + Department_ID + "' and SalDet.WagesType='" + rbsalary.SelectedValue + "'";
            //    NetPay_DT = objdata.RptEmployeeMultipleDetails(query);
            //    if (NetPay_DT.Rows[0][0].ToString() != "" && NetPay_DT.Rows[0][0].ToString() != "0.00") { NetPay_Count = NetPay_DT.Rows[0][0].ToString(); }
            //    Response.Write("<td>" + NetPay_Count + "</td>"); NetPay_Count = "";

            //    ////OT Amount Calculate
            //    //query = "Select SUM(SalDet.OverTime) AS OverTime from SalaryDetails SalDet,EmployeeDetails ED where SalDet.EmpNo=ED.EmpNo and SalDet.Ccode='" + SessionCcode + "'" +
            //    //" and SalDet.Lcode='" + SessionLcode + "' and SalDet.Month='" + From_Month_DB + "' and SalDet.FinancialYear='" + Fin_Year_DB + "' and ED.Ccode='" + SessionCcode + "'" +
            //    //" and ED.Lcode='" + SessionLcode + "' and ED.Department='" + Department_ID + "' and SalDet.WagesType='" + rbsalary.SelectedValue + "'";
            //    //NetPay_DT = objdata.RptEmployeeMultipleDetails(query);
            //    //if (NetPay_DT.Rows[0][0].ToString() != "" && NetPay_DT.Rows[0][0].ToString() != "0.00") { NetPay_Count = NetPay_DT.Rows[0][0].ToString(); }
            //    //Response.Write("<td>" + NetPay_Count + "</td>"); NetPay_Count = "";

            //    //Bank Total Amount
            //    query = "Select sum(SalDet.NetPay) as NetPay from SalaryDetails SalDet,EmployeeDetails EmpDet,MstDepartment MstDpt,OfficialProfile OP where EmpDet.EmpNo=SalDet.EmpNo and MstDpt.DepartmentCd = EmpDet.Department and OP.EmpNo=SalDet.EmpNo" +
            //    " and SalDet.Month='" + From_Month_DB + "' and SalDet.FinancialYear='" + Fin_Year_DB + "' and EmpDet.Ccode='" + SessionCcode + "' and EmpDet.Lcode='" + SessionLcode + "' and SalDet.Salarythrough='2' and EmpDet.Department='" + Department_ID + "' and SalDet.WagesType='" + rbsalary.SelectedValue + "'";
            //    NetPay_DT = objdata.RptEmployeeMultipleDetails(query);
            //    if (NetPay_DT.Rows[0][0].ToString() != "" && NetPay_DT.Rows[0][0].ToString() != "0.00") { NetPay_Count = NetPay_DT.Rows[0][0].ToString(); }
            //    Response.Write("<td>" + NetPay_Count + "</td>"); NetPay_Count = "";

            //    //Cash Total Amount
            //    query = "Select sum(SalDet.NetPay) as NetPay from SalaryDetails SalDet,EmployeeDetails EmpDet,MstDepartment MstDpt,OfficialProfile OP where EmpDet.EmpNo=SalDet.EmpNo and MstDpt.DepartmentCd = EmpDet.Department and OP.EmpNo=SalDet.EmpNo" +
            //    " and SalDet.Month='" + From_Month_DB + "' and SalDet.FinancialYear='" + Fin_Year_DB + "' and EmpDet.Ccode='" + SessionCcode + "' and EmpDet.Lcode='" + SessionLcode + "' and SalDet.Salarythrough='1' and EmpDet.Department='" + Department_ID + "' and SalDet.WagesType='" + rbsalary.SelectedValue + "'";
            //    NetPay_DT = objdata.RptEmployeeMultipleDetails(query);
            //    if (NetPay_DT.Rows[0][0].ToString() != "" && NetPay_DT.Rows[0][0].ToString() != "0.00") { NetPay_Count = NetPay_DT.Rows[0][0].ToString(); }
            //    Response.Write("<td>" + NetPay_Count + "</td>"); NetPay_Count = "";

            //    //Grand Total Amount
            //    Grand_Tot_Start++;
            //    Response.Write("<td>=sum(K" + Grand_Tot_Start.ToString() + ":O" + Grand_Tot_Start.ToString() + ")</td>");
            //    //Response.Write("<td>=sum(C" + Grand_Tot_Start.ToString() + ":N" + Grand_Tot_Start.ToString() + ")</td>");

            //    Response.Write("</tr></table>");

            //}
            ////Final Total Amount
            //if (Department_Dt.Rows.Count.ToString() != "0")
            //{
            //    Grand_Tot_End = Grand_Tot_Start;
            //    Response.Write("<table border='1'><tr>");
            //    Response.Write("<td colspan='2' align='right'>TOTAL AMOUNT</td>");

            //    Response.Write("<td>=sum(C8:C" + Grand_Tot_End.ToString() + ")</td>");
            //    Response.Write("<td>=sum(D8:D" + Grand_Tot_End.ToString() + ")</td>");
            //    Response.Write("<td>=sum(E8:E" + Grand_Tot_End.ToString() + ")</td>");
            //    Response.Write("<td>=sum(F8:F" + Grand_Tot_End.ToString() + ")</td>");
            //    Response.Write("<td>=sum(G8:G" + Grand_Tot_End.ToString() + ")</td>");
            //    Response.Write("<td>=sum(H8:H" + Grand_Tot_End.ToString() + ")</td>");
            //    Response.Write("<td>=sum(I8:I" + Grand_Tot_End.ToString() + ")</td>");
            //    Response.Write("<td>=sum(J8:J" + Grand_Tot_End.ToString() + ")</td>");
            //    Response.Write("<td>=sum(K8:K" + Grand_Tot_End.ToString() + ")</td>");
            //    Response.Write("<td>=sum(L8:L" + Grand_Tot_End.ToString() + ")</td>");
            //    Response.Write("<td>=sum(M8:M" + Grand_Tot_End.ToString() + ")</td>");
            //    Response.Write("<td>=sum(N8:N" + Grand_Tot_End.ToString() + ")</td>");
            //    Response.Write("<td>=sum(O8:O" + Grand_Tot_End.ToString() + ")</td>");
            //    Response.Write("<td>=sum(P8:P" + Grand_Tot_End.ToString() + ")</td>");

            //    //Response.Write("<td>=sum(Q8:Q" + Grand_Tot_End.ToString() + ")</td>");

            //    Response.Write("</tr></table>");
            //}
            //Response.End();
            //Response.Clear();
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Downloaded Successfully');", true);
        }
    }

    protected void btnPFForm3A_Click(object sender, EventArgs e)
    {

        bool ErrFlag = false;
        string query = "";
        DataTable NetPay_DT = new DataTable();

        if (ddlcategory.SelectedValue == "0" || ddlcategory.SelectedValue == "")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select the Category');", true);
            ErrFlag = true;
        }
        else if ((txtEmployeeType.SelectedValue == "") || (txtEmployeeType.SelectedValue == "0"))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select the Employee Type');", true);
            ErrFlag = true;
        }
        else if (txt3AFromDate.Text == "" || txt3AToDate.Text == "")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select the FROM DATE And TO DATE');", true);
            ErrFlag = true;
        }


        if (!ErrFlag)
        {
            if (ddlcategory.SelectedValue == "STAFF") { Stafflabour = "STAFF"; }
            else if (ddlcategory.SelectedValue == "LABOUR") { Stafflabour = "LABOUR"; }


            string Str_ChkLeft = "";
            if (ChkLeft.Checked == true)
            {
                Str_ChkLeft = "1";
            }
            else { Str_ChkLeft = "0"; }

            ResponseHelper.Redirect("HR_Payroll_ViewReport.aspx?Cate=" + Stafflabour + "&ExemptedStaff=" + "" + "&Depat=" + "" + "&Months=" + "" + "&yr=" + "2014" + "&fromdate=" + txt3AFromDate.Text + "&ToDate=" + txt3AToDate.Text + "&Salary=" + "1" + "&CashBank=" + "1" + "&ESICode=" + "" + "&EmpTypeCd=" + txtEmployeeType.SelectedValue.ToString() + "&EmpType=" + txtEmployeeType.SelectedItem.Text.ToString() + "&PayslipType=" + "1" + "&PFTypePost=" + "" + "&Left_Emp=" + Str_ChkLeft.ToString() + "&Leftdate=" + txtLeftDate.Text + "&Division=" + txtDivision_PF.Text.ToString() + "&Report_Type=PF_Form3A_REPORT", "_blank", "");
        }

    }

    protected void btnPFAddLeft_Click(object sender, EventArgs e)
    {
        try
        {
            bool ErrFlag = false;
            string CmpName = "";
            string Cmpaddress = "";
            string query = "";

            //if (ddlcategory.SelectedValue == "0")
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Select the Category');", true);
            //    ErrFlag = true;
            //}
            //else if ((txtEmployeeType.SelectedValue == "") || (txtEmployeeType.SelectedValue == "0"))
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Select the Employee Type');", true);
            //    ErrFlag = true;
            //}

            if ((txtPFMonth.SelectedValue == "0") || (txtPFMonth.SelectedValue == "-Select-"))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select the Months');", true);
                ErrFlag = true;
            }
            else if ((txtYear.SelectedValue == "0") || (txtYear.SelectedValue == "-Select-"))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select the Year Months');", true);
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



                    //Result Start
                    string Salarymonth = txtPFMonth.SelectedValue.ToString();
                    int monthInDigit = DateTime.ParseExact(Salarymonth, "MMMM", CultureInfo.CurrentCulture).Month;

                    string fromdate_str = "";
                    string Month_str = "";
                    string ToDate_str = "";
                    int Month_Last_Day_Int = DateTime.DaysInMonth(Convert.ToInt32(txtYear.SelectedValue.ToString()), monthInDigit);
                    string Month_Last_Day = Month_Last_Day_Int.ToString();
                    if (monthInDigit.ToString().Length == 2)
                    {
                        Month_str = monthInDigit.ToString();
                    }
                    else
                    {
                        Month_str = "0" + monthInDigit.ToString();
                    }
                    fromdate_str = "01." + Month_str + "." + txtYear.SelectedValue.ToString();
                    ToDate_str = Month_Last_Day + "." + Month_str + "." + txtYear.SelectedValue.ToString();

                    //PF Addition for Selected the Month
                    query = "Select ED.EmpNo,ED.ExistingCode as ExisistingCode,ED.FirstName as EmpName,ED.FamilyDetails as FatherName,MD.DeptName as DepartmentNm,convert(varchar,ED.BirthDate,103) as DOB, " +
                    " convert(varchar,ED.PFDOJ,103) as PFDOJ,ED.PFNo as PFnumber,ED.ESINo as ESICnumber from Employee_Mst ED " +
                        //" inner Join OfficialProfile OP on OP.EmpNo=ED.EmpNo " +
                    " inner Join Department_Mst MD on MD.DeptCode=ED.DeptCode " +
                    " where ED.CompCode='" + SessionCcode + "' And ED.LocCode='" + SessionLcode + "'" +
                    " And ED.Eligible_PF='1'" +
                    " And Month(convert(datetime,ED.PFDOJ, 105))='" + monthInDigit + "' And Year(convert(datetime,ED.PFDOJ, 105))='" + txtYear.SelectedValue.ToString() + "'";

                    if ((txtEmployeeType.SelectedValue == "") || (txtEmployeeType.SelectedValue == "0"))
                    {
                    }
                    else
                    {
                        query = query + " and ED.Wages='" + txtEmployeeType.SelectedItem.Text.ToString() + "'";
                    }
                    if (txtDivision_PF.SelectedItem.Text.ToString() != "" && txtDivision_PF.SelectedItem.Text.ToString() != "-Select-")
                    {
                        query = query + " and ED.Division='" + txtDivision_PF.SelectedItem.Text.ToString() + "'";
                    }
                    query = query + " Order by ED.ExistingCode Asc";
                    DataTable dt_1 = new DataTable();
                    dt_1 = objdata.RptEmployeeMultipleDetails(query);


                    //SqlCommand cmd = new SqlCommand(query, con);
                    //DataTable dt_1 = new DataTable();
                    //SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    ////DataSet ds1 = new DataSet();
                    //con.Open();
                    //sda.Fill(dt_1);
                    //con.Close();
                    GVPFAddition.DataSource = dt_1;
                    GVPFAddition.DataBind();

                    //PF Deletion for Selected the Month
                    query = "Select ED.EmpNo,ED.ExistingCode as ExisistingCode,ED.FirstName as EmpName,ED.FamilyDetails as FatherName,MD.DeptName as DepartmentNm,convert(varchar,ED.BirthDate,103) as DOB, " +
                    " convert(varchar,ED.PFDOJ,103) as PFDOJ,ED.PFNo as PFnumber,ED.ESINo as ESICnumber,convert(varchar,ED.DOR,103) as LEFT_Date from Employee_Mst ED " +
                        //" inner Join OfficialProfile OP on OP.EmpNo=ED.EmpNo " +
                    " inner Join Department_Mst MD on MD.DeptCode=ED.DeptCode " +
                    " where ED.CompCode='" + SessionCcode + "' And ED.LocCode='" + SessionLcode + "'" +
                    " And ED.Eligible_PF='1'" +
                    " And Month(convert(datetime,ED.DOR, 105))='" + monthInDigit + "' And Year(convert(datetime,ED.DOR, 105))='" + txtYear.SelectedValue.ToString() + "'";
                    if ((txtEmployeeType.SelectedValue == "") || (txtEmployeeType.SelectedValue == "0"))
                    {
                    }
                    else
                    {
                        query = query + " and ED.Wages='" + txtEmployeeType.SelectedItem.Text.ToString() + "'";
                    }
                    if (txtDivision_PF.SelectedItem.Text.ToString() != "" && txtDivision_PF.SelectedItem.Text.ToString() != "-Select-")
                    {
                        query = query + " and ED.Division='" + txtDivision_PF.Text.ToString() + "'";
                    }
                    query = query + " Order by ED.DOR,ED.ExistingCode Asc";

                    //cmd = new SqlCommand(query, con);
                    //sda = new SqlDataAdapter(cmd);
                    DataTable dt_PF_Deletion = new DataTable();

                    dt_PF_Deletion = objdata.RptEmployeeMultipleDetails(query);

                    //con.Open();
                    //sda.Fill(dt_PF_Deletion);
                    //con.Close();
                    GVPFDeletion.DataSource = dt_PF_Deletion;
                    GVPFDeletion.DataBind();

                    if (dt_PF_Deletion.Rows.Count == 0 && dt_1.Rows.Count == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('No Record Found...');", true);
                        ErrFlag = true;
                    }
                    if (!ErrFlag)
                    {

                        //Company Details Find
                        string attachment = "attachment;filename=PFAddition_Deletion.xls";
                        Response.ClearContent();
                        Response.AddHeader("content-disposition", attachment);
                        Response.ContentType = "application/ms-excel";
                        DataTable dt = new DataTable();
                        //dt = objdata.Company_retrive(SessionCcode, SessionLcode);
                        query = "Select Cname,Location,Address1,Address2,Location,Pincode from AdminRights where Ccode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
                        dt = objdata.RptEmployeeMultipleDetails(query);
                        if (dt.Rows.Count > 0)
                        {
                            CmpName = dt.Rows[0]["Cname"].ToString();
                            Cmpaddress = (dt.Rows[0]["Address1"].ToString() + ", " + dt.Rows[0]["Address2"].ToString() + "-" + dt.Rows[0]["Pincode"].ToString());
                        }

                        StringWriter stw = new StringWriter();
                        HtmlTextWriter htextw = new HtmlTextWriter(stw);
                        GVPFAddition.RenderControl(htextw);

                        Response.Write("<table>");
                        Response.Write("<tr align='Center'>");
                        Response.Write("<td colspan='10'>");
                        Response.Write("" + CmpName + "");
                        Response.Write("</td>");
                        Response.Write("</tr>");
                        Response.Write("<tr align='Center'>");
                        Response.Write("<td colspan='10'>");
                        Response.Write("" + SessionLcode + "");
                        Response.Write("</td>");
                        Response.Write("</tr>");
                        Response.Write("<tr align='Center'>");
                        Response.Write("<td colspan='10'>");
                        Response.Write("" + Cmpaddress + "");
                        Response.Write("</td>");
                        Response.Write("</tr>");
                        string Salary_Head = "PF ADDITION AND DELETION REPORT FOR THE PERIOD FROM " + fromdate_str + " TO " + ToDate_str;

                        if (txtEmployeeType.SelectedValue.ToString() == "1") { Salary_Head = "STAFF PF ADDITION AND DELETION REPORT FOR THE PERIOD FROM " + fromdate_str + " TO " + ToDate_str; }
                        if (txtEmployeeType.SelectedValue.ToString() == "2") { Salary_Head = "SUB-STAFF PF ADDITION AND DELETION REPORT FOR THE PERIOD FROM " + fromdate_str + " TO " + ToDate_str; }
                        if (txtEmployeeType.SelectedValue.ToString() == "3") { Salary_Head = "REGULAR PF ADDITION AND DELETION REPORT FOR THE PERIOD FROM " + fromdate_str + " TO " + ToDate_str; }
                        if (txtEmployeeType.SelectedValue.ToString() == "4") { Salary_Head = "HOSTEL PF ADDITION AND DELETION REPORT FOR THE PERIOD FROM " + fromdate_str + " TO " + ToDate_str; }
                        if (txtEmployeeType.SelectedValue.ToString() == "5") { Salary_Head = "CIVIL PF ADDITION AND DELETION REPORT FOR THE PERIOD FROM " + fromdate_str + " TO " + ToDate_str; }
                        if (txtEmployeeType.SelectedValue.ToString() == "6") { Salary_Head = "Watch & Ward PF ADDITION AND DELETION REPORT FOR THE PERIOD FROM " + fromdate_str + " TO " + ToDate_str; }
                        if ((txtEmployeeType.SelectedValue == "") || (txtEmployeeType.SelectedValue == "0"))
                        {
                            Salary_Head = "PF ADDITION AND DELETION REPORT FOR THE PERIOD FROM " + fromdate_str + " TO " + ToDate_str;
                        }

                        Response.Write("<tr align='Center'><td colspan='10'>");
                        Response.Write(Salary_Head);
                        Response.Write("</td></tr>");
                        Response.Write("</table>");
                        Response.Write("<table>");
                        Response.Write("<tr align='Left'><td></td><td colspan='2'style='font-weight:bold;text-decoration:underline;'>PF Addition</td></tr>");
                        Response.Write("<tr><td colspan='3'></td></tr>");
                        Response.Write("</table>");

                        //gvSalary.RenderControl(htextw);
                        //Response.Write("Contract Details");

                        //PF Addition
                        Response.Write("<table>");
                        Response.Write("<tr><td></td>");
                        Response.Write("<td>" + stw.ToString() + "</td>");
                        Response.Write("</tr></table>");
                        Response.Write("<table>");
                        Response.Write("<tr><td></td></tr>");
                        Response.Write("</table>");

                        //PF Deletion
                        StringWriter stw_PFDeletion = new StringWriter();
                        HtmlTextWriter htextw_PFDeletion = new HtmlTextWriter(stw_PFDeletion);
                        GVPFDeletion.RenderControl(htextw_PFDeletion);

                        Response.Write("<table>");
                        Response.Write("<tr align='Left'><td></td><td colspan='2'style='font-weight:bold;text-decoration:underline;'>PF Deletion</td></tr>");
                        Response.Write("<tr><td colspan='3'></td></tr>");
                        Response.Write("</table>");

                        Response.Write("<table>");
                        Response.Write("<tr><td></td>");
                        Response.Write("<td>" + stw_PFDeletion.ToString() + "</td>");
                        Response.Write("</tr></table>");

                        Response.End();
                        Response.Clear();
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Downloaded Successfully');", true);

                    }






                    //Result End

                }
            }
        }
        catch (Exception ex)
        {
        }
    }

    protected void btnESIAddLeft_Click(object sender, EventArgs e)
    {
        try
        {
            bool ErrFlag = false;
            string CmpName = "";
            string Cmpaddress = "";
            string query = "";

            //if (ddlcategory.SelectedValue == "0")
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Select the Category');", true);
            //    ErrFlag = true;
            //}
            //else if ((txtEmployeeType.SelectedValue == "") || (txtEmployeeType.SelectedValue == "0"))
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Select the Employee Type');", true);
            //    ErrFlag = true;
            //}

            if ((txtPFMonth.SelectedValue == "0") || (txtPFMonth.SelectedValue == "-Select-"))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select the Months');", true);
                ErrFlag = true;
            }
            else if ((txtYear.SelectedValue == "0") || (txtYear.SelectedValue == "-Select-"))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select the Year Months');", true);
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

                    //Result Start
                    string Salarymonth = txtPFMonth.SelectedValue.ToString();
                    int monthInDigit = DateTime.ParseExact(Salarymonth, "MMMM", CultureInfo.CurrentCulture).Month;

                    string fromdate_str = "";
                    string Month_str = "";
                    string ToDate_str = "";
                    int Month_Last_Day_Int = DateTime.DaysInMonth(Convert.ToInt32(txtYear.SelectedValue.ToString()), monthInDigit);
                    string Month_Last_Day = Month_Last_Day_Int.ToString();
                    if (monthInDigit.ToString().Length == 2)
                    {
                        Month_str = monthInDigit.ToString();
                    }
                    else
                    {
                        Month_str = "0" + monthInDigit.ToString();
                    }
                    fromdate_str = "01." + Month_str + "." + txtYear.SelectedValue.ToString();
                    ToDate_str = Month_Last_Day + "." + Month_str + "." + txtYear.SelectedValue.ToString();

                    //ESI Addition for Selected the Month
                    query = "Select ED.EmpNo,ED.ExistingCode as ExisistingCode,ED.FirstName as EmpName,ED.FamilyDetails as FatherName,MD.DeptName as DepartmentNm,convert(varchar,ED.BirthDate,103) as DOB, " +
                    " convert(varchar,ED.ESIDOJ,103) as ESIDOJ,ED.PFNo as PFnumber,ED.ESINo as ESICnumber from Employee_Mst ED " +
                        //" inner Join OfficialProfile OP on OP.EmpNo=ED.EmpNo " +
                    " inner Join Department_Mst MD on MD.DeptCode=ED.DeptCode " +
                    " where ED.CompCode='" + SessionCcode + "' And ED.LocCode='" + SessionLcode + "'" +
                    " And ED.Eligible_PF='1'" +
                    " And Month(convert(datetime,ED.ESIDOJ,105))='" + monthInDigit + "' And Year(convert(datetime,ED.ESIDOJ,105))='" + txtYear.SelectedValue.ToString() + "'";

                    if ((txtEmployeeType.SelectedValue == "") || (txtEmployeeType.SelectedValue == "0"))
                    {
                    }
                    else
                    {
                        query = query + " and ED.Wages='" + txtEmployeeType.SelectedItem.Text.ToString() + "'";
                    }
                    if (txtDivision_PF.SelectedItem.Text.ToString() != "" && txtDivision_PF.SelectedItem.Text.ToString() != "-Select-")
                    {
                        query = query + " and ED.Division='" + txtDivision_PF.SelectedItem.Text.ToString() + "'";
                    }
                    query = query + " Order by ED.ExistingCode Asc";

                    DataTable dt_1 = new DataTable();
                    dt_1 = objdata.RptEmployeeMultipleDetails(query);

                    //SqlCommand cmd = new SqlCommand(query, con);
                    //DataTable dt_1 = new DataTable();
                    //SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    ////DataSet ds1 = new DataSet();
                    //con.Open();
                    //sda.Fill(dt_1);
                    //con.Close();

                    GVESIAddition.DataSource = dt_1;
                    GVESIAddition.DataBind();

                    //ESI Deletion for Selected the Month
                    query = "Select ED.EmpNo,ED.ExistingCode as ExisistingCode,ED.FirstName as EmpName,ED.FamilyDetails as FatherName,MD.DeptName as DepartmentNm,convert(varchar,ED.BirthDate,103) as DOB, " +
                    " convert(varchar,ED.ESIDOJ,103) as ESIDOJ,ED.PFNo as PFnumber,ED.ESINo as ESICnumber,convert(varchar,ED.DOR,103) as LEFT_Date from Employee_Mst ED " +
                        //" inner Join OfficialProfile OP on OP.EmpNo=ED.EmpNo " +
                    " inner Join Department_Mst MD on MD.DeptCode=ED.DeptCode " +
                    " where ED.CompCode='" + SessionCcode + "' And ED.LocCode='" + SessionLcode + "'" +
                    " And ED.Eligible_PF='1'" +
                    " And Month(convert(datetime,ED.DOR,105))='" + monthInDigit + "' And Year(convert(datetime,ED.DOR,105))='" + txtYear.SelectedValue.ToString() + "'";
                    if ((txtEmployeeType.SelectedValue == "") || (txtEmployeeType.SelectedValue == "0"))
                    {
                    }
                    else
                    {
                        query = query + " and ED.EmployeeType='" + txtEmployeeType.SelectedItem.Text.ToString() + "'";
                    }
                    if (txtDivision_PF.SelectedItem.Text.ToString() != "" && txtDivision_PF.SelectedItem.Text.ToString() != "-Select-")
                    {
                        query = query + " and ED.Division='" + txtDivision_PF.SelectedItem.Text.ToString() + "'";
                    }

                    query = query + " Order by ED.DOR,ED.ExistingCode Asc";

                    DataTable dt_ESI_Deletion = new DataTable();
                    dt_ESI_Deletion = objdata.RptEmployeeMultipleDetails(query);
                    //cmd = new SqlCommand(query, con);
                    //sda = new SqlDataAdapter(cmd);
                    //DataTable dt_ESI_Deletion = new DataTable();
                    //con.Open();
                    //sda.Fill(dt_ESI_Deletion);
                    //con.Close();
                    GVESIDeletion.DataSource = dt_ESI_Deletion;
                    GVESIDeletion.DataBind();

                    if (dt_ESI_Deletion.Rows.Count == 0 && dt_1.Rows.Count == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('No Record Found...');", true);
                        ErrFlag = true;
                    }
                    if (!ErrFlag)
                    {
                        //Company Details Find
                        string attachment = "attachment;filename=ESIAddition_Deletion.xls";
                        Response.ClearContent();
                        Response.AddHeader("content-disposition", attachment);
                        Response.ContentType = "application/ms-excel";
                        DataTable dt = new DataTable();
                        //dt = objdata.Company_retrive(SessionCcode, SessionLcode);
                        query = "Select Cname,Location,Address1,Address2,Location,Pincode from AdminRights where Ccode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
                        dt = objdata.RptEmployeeMultipleDetails(query);
                        if (dt.Rows.Count > 0)
                        {
                            CmpName = dt.Rows[0]["Cname"].ToString();
                            Cmpaddress = (dt.Rows[0]["Address1"].ToString() + ", " + dt.Rows[0]["Address2"].ToString() + "-" + dt.Rows[0]["Pincode"].ToString());
                        }

                        StringWriter stw = new StringWriter();
                        HtmlTextWriter htextw = new HtmlTextWriter(stw);
                        GVESIAddition.RenderControl(htextw);

                        Response.Write("<table>");
                        Response.Write("<tr align='Center'>");
                        Response.Write("<td colspan='10'>");
                        Response.Write("" + CmpName + "");
                        Response.Write("</td>");
                        Response.Write("</tr>");
                        Response.Write("<tr align='Center'>");
                        Response.Write("<td colspan='10'>");
                        Response.Write("" + SessionLcode + "");
                        Response.Write("</td>");
                        Response.Write("</tr>");
                        Response.Write("<tr align='Center'>");
                        Response.Write("<td colspan='10'>");
                        Response.Write("" + Cmpaddress + "");
                        Response.Write("</td>");
                        Response.Write("</tr>");
                        string Salary_Head = "ESI ADDITION AND DELETION REPORT FOR THE PERIOD FROM " + fromdate_str + " TO " + ToDate_str;

                        if (txtEmployeeType.SelectedValue.ToString() == "1") { Salary_Head = "STAFF ESI ADDITION AND DELETION REPORT FOR THE PERIOD FROM " + fromdate_str + " TO " + ToDate_str; }
                        if (txtEmployeeType.SelectedValue.ToString() == "2") { Salary_Head = "SUB-STAFF ESI ADDITION AND DELETION REPORT FOR THE PERIOD FROM " + fromdate_str + " TO " + ToDate_str; }
                        if (txtEmployeeType.SelectedValue.ToString() == "3") { Salary_Head = "REGULAR ESI ADDITION AND DELETION REPORT FOR THE PERIOD FROM " + fromdate_str + " TO " + ToDate_str; }
                        if (txtEmployeeType.SelectedValue.ToString() == "4") { Salary_Head = "HOSTEL ESI ADDITION AND DELETION REPORT FOR THE PERIOD FROM " + fromdate_str + " TO " + ToDate_str; }
                        if (txtEmployeeType.SelectedValue.ToString() == "5") { Salary_Head = "CIVIL ESI ADDITION AND DELETION REPORT FOR THE PERIOD FROM " + fromdate_str + " TO " + ToDate_str; }
                        if (txtEmployeeType.SelectedValue.ToString() == "6") { Salary_Head = "Watch & Ward ESI ADDITION AND DELETION REPORT FOR THE PERIOD FROM " + fromdate_str + " TO " + ToDate_str; }
                        if ((txtEmployeeType.SelectedValue == "") || (txtEmployeeType.SelectedValue == "0"))
                        {
                            Salary_Head = "ESI ADDITION AND DELETION REPORT FOR THE PERIOD FROM " + fromdate_str + " TO " + ToDate_str;
                        }

                        Response.Write("<tr align='Center'><td colspan='10'>");
                        Response.Write(Salary_Head);
                        Response.Write("</td></tr>");
                        Response.Write("</table>");
                        Response.Write("<table>");
                        Response.Write("<tr align='Left'><td></td><td colspan='2'style='font-weight:bold;text-decoration:underline;'>ESI Addition</td></tr>");
                        Response.Write("<tr><td colspan='3'></td></tr>");
                        Response.Write("</table>");

                        //gvSalary.RenderControl(htextw);
                        //Response.Write("Contract Details");

                        //ESI Addition
                        Response.Write("<table>");
                        Response.Write("<tr><td></td>");
                        Response.Write("<td>" + stw.ToString() + "</td>");
                        Response.Write("</tr></table>");
                        Response.Write("<table>");
                        Response.Write("<tr><td></td></tr>");
                        Response.Write("</table>");

                        //ESI Deletion
                        StringWriter stw_ESIDeletion = new StringWriter();
                        HtmlTextWriter htextw_ESIDeletion = new HtmlTextWriter(stw_ESIDeletion);
                        GVESIDeletion.RenderControl(htextw_ESIDeletion);

                        Response.Write("<table>");
                        Response.Write("<tr align='Left'><td></td><td colspan='2'style='font-weight:bold;text-decoration:underline;'>ESI Deletion</td></tr>");
                        Response.Write("<tr><td colspan='3'></td></tr>");
                        Response.Write("</table>");

                        Response.Write("<table>");
                        Response.Write("<tr><td></td>");
                        Response.Write("<td>" + stw_ESIDeletion.ToString() + "</td>");
                        Response.Write("</tr></table>");

                        Response.End();
                        Response.Clear();
                        //ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Downloaded Successfully');", true);
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Downloaded Success Fully');", true);

                    }






                    //Result End

                }
            }
        }
        catch (Exception ex)
        {
        }
    }

    protected void btnEmpAddLeft_Click(object sender, EventArgs e)
    {
        try
        {
            bool ErrFlag = false;
            string CmpName = "";
            string Cmpaddress = "";
            string query = "";
            DataTable dt_EmpDeletion = new DataTable();
            DataTable dt_1 = new DataTable();
            //if (ddlcategory.SelectedValue == "0")
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Select the Category');", true);
            //    ErrFlag = true;
            //}
            //else if ((txtEmployeeType.SelectedValue == "") || (txtEmployeeType.SelectedValue == "0"))
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Select the Employee Type');", true);
            //    ErrFlag = true;
            //}

            if ((txtPFMonth.SelectedValue == "0") || (txtPFMonth.SelectedValue == "-Select-"))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select the Month');", true);
                ErrFlag = true;
            }
            else if ((txtYear.SelectedValue == "0") || (txtYear.SelectedValue == "-Select-"))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select the Year');", true);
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

                    //Result Start
                    string Salarymonth = txtPFMonth.SelectedValue.ToString();
                    int monthInDigit = DateTime.ParseExact(Salarymonth, "MMMM", CultureInfo.CurrentCulture).Month;
                    string fromdate_str = "";
                    string Month_str = "";
                    string ToDate_str = "";
                    int Month_Last_Day_Int = DateTime.DaysInMonth(Convert.ToInt32(txtYear.SelectedValue.ToString()), monthInDigit);
                    string Month_Last_Day = Month_Last_Day_Int.ToString();
                    if (monthInDigit.ToString().Length == 2)
                    {
                        Month_str = monthInDigit.ToString();
                    }
                    else
                    {
                        Month_str = "0" + monthInDigit.ToString();
                    }
                    fromdate_str = "01." + Month_str + "." + txtYear.SelectedValue.ToString();
                    ToDate_str = Month_Last_Day + "." + Month_str + "." + txtYear.SelectedValue.ToString();

                    if (Chkbox.Checked == false)
                    {
                        //Employee Addition
                        query = "Select ED.EmpNo,ED.ExistingCode as ExisistingCode,ED.FirstName as EmpName,ED.FamilyDetails as FatherName,MD.DeptName as DepartmentNm,ED.Designation," +
                        " convert(varchar,ED.DOJ,103) as DOJ," +
                        " Case isnull(ED.Eligible_PF,2) When 1 then convert(varchar,ED.PFDOJ,103) Else '' End as PFDOJ," +
                        " Case isnull(ED.Eligible_PF,2) When 1 then ED.PFNo Else '' End as PFnumber," +
                        " Case isnull(ED.Eligible_ESI,2) When 1 then convert(varchar,ED.ESIDOJ,103) Else '' End as ESIDOJ," +
                        " Case isnull(ED.Eligible_ESI,2) When 1 then ED.ESINo Else '' End as ESICnumber,cast(ED.BaseSalary as decimal(18,2)) as Base" +
                        " from Employee_Mst ED inner Join Department_Mst MD on MD.DeptCode=ED.DeptCode" + // inner Join OfficialProfile OP on OP.EmpNo=ED.EmpNo " +
                            //" inner Join SalaryMaster SM on SM.EmpNo=ED.EmpNo inner Join MstDepartment MD on MD.DepartmentCd=ED.Department" +
                        " where ED.CompCode='" + SessionCcode + "' And ED.LocCode='" + SessionLcode + "'" +
                        " And Month(ED.DOJ)='" + monthInDigit + "' And Year(ED.DOJ)='" + txtYear.SelectedValue.ToString() + "'";

                        if ((txtEmployeeType.SelectedValue == "") || (txtEmployeeType.SelectedValue == "0"))
                        {
                            //Skip
                        }
                        else
                        {
                            query = query + " And ED.Wages='" + txtEmployeeType.SelectedItem.Text.ToString() + "'";
                        }
                        if (txtDivision_PF.SelectedItem.Text.ToString() != "" && txtDivision_PF.SelectedItem.Text.ToString() != "-Select-")
                        {
                            query = query + " and ED.Division='" + txtDivision_PF.SelectedItem.Text.ToString() + "'";
                        }
                        query = query + "Order by ED.ExistingCode Asc";

                        dt_1 = objdata.RptEmployeeMultipleDetails(query);

                        //SqlCommand cmd = new SqlCommand(query, con);
                        //DataTable dt_1 = new DataTable();
                        //SqlDataAdapter sda = new SqlDataAdapter(cmd);
                        ////DataSet ds1 = new DataSet();
                        //con.Open();
                        //sda.Fill(dt_1);
                        //con.Close();

                        GVEmpAddLeft.DataSource = dt_1;
                        GVEmpAddLeft.DataBind();

                        //Employee Deletion
                        query = "Select ED.EmpNo,ED.ExistingCode as ExisistingCode,ED.FirstName as EmpName,ED.FamilyDetails as FatherName,MD.DeptName as DepartmentNm,ED.Designation," +
                        " convert(varchar,ED.DOJ,103) as DOJ," +
                        " Case isnull(ED.Eligible_PF,2) When 1 then convert(varchar,ED.PFDOJ,103) Else '' End as PFDOJ," +
                        " Case isnull(ED.Eligible_PF,2) When 1 then ED.PFNo Else '' End as PFnumber," +
                        " Case isnull(ED.Eligible_ESI,2) When 1 then convert(varchar,ED.ESIDOJ,103) Else '' End as ESIDOJ," +
                        " Case isnull(ED.Eligible_ESI,2) When 1 then ED.ESINo Else '' End as ESICnumber,cast(ED.BaseSalary as decimal(18,2)) as Base," +
                        " convert(varchar,ED.DOR,103) as Left_Date" +
                        " from Employee_Mst ED inner Join Department_Mst MD on MD.DeptCode=ED.DeptCode" + //inner Join OfficialProfile OP on OP.EmpNo=ED.EmpNo " +
                            //" inner Join SalaryMaster SM on SM.EmpNo=ED.EmpNo inner Join MstDepartment MD on MD.DepartmentCd=ED.Department" +
                        " where ED.CompCode='" + SessionCcode + "' And ED.LocCode='" + SessionLcode + "'" +
                        " And Month(convert(datetime,ED.DOR, 105))='" + monthInDigit + "' And Year(convert(datetime,ED.DOR, 105))='" + txtYear.SelectedValue.ToString() + "'";

                        if ((txtEmployeeType.SelectedValue == "") || (txtEmployeeType.SelectedValue == "0"))
                        {
                            //Skip
                        }
                        else
                        {
                            query = query + " And ED.Wages='" + txtEmployeeType.SelectedItem.Text.ToString() + "'";
                        }
                        if (txtDivision_PF.SelectedItem.Text.ToString() != "" && txtDivision_PF.SelectedItem.Text.ToString() != "-Select-")
                        {
                            query = query + " and ED.Division='" + txtDivision_PF.SelectedItem.Text.ToString() + "'";
                        }

                        query = query + "Order by ED.DOR,ED.ExistingCode Asc";

                        dt_EmpDeletion = objdata.RptEmployeeMultipleDetails(query);
                        GVEmpDeletion.DataSource = dt_EmpDeletion;
                        GVEmpDeletion.DataBind();

                    }
                    else if (Chkbox.Checked == true)
                    {

                        query = "Select ED.EmpNo,ED.ExistingCode as ExisistingCode,ED.FirstName as EmpName,ED.FamilyDetails as FatherName,MD.DeptName as DepartmentNm,ED.Designation," +
                       " convert(varchar,ED.DOJ,103) as DOJ," +
                       " Case isnull(ED.Eligible_PF,2) When 1 then convert(varchar,ED.PFDOJ,103) Else '' End as PFDOJ," +
                       " Case isnull(ED.Eligible_PF,2) When 1 then ED.PFNo Else '' End as PFnumber," +
                       " Case isnull(ED.Eligible_ESI,2) When 1 then convert(varchar,ED.ESIDOJ,103) Else '' End as ESIDOJ," +
                       " Case isnull(ED.Eligible_ESI,2) When 1 then ED.ESINo Else '' End as ESICnumber,cast(ED.BaseSalary as decimal(18,2)) as Base" +
                       " from Employee_Mst ED inner Join Department_Mst MD on MD.DeptCode=ED.DeptCode" + // inner Join OfficialProfile OP on OP.EmpNo=ED.EmpNo " +
                            //" inner Join SalaryMaster SM on SM.EmpNo=ED.EmpNo inner Join MstDepartment MD on MD.DepartmentCd=ED.Department" +
                       " where ED.CompCode='" + SessionCcode + "' And ED.LocCode='" + SessionLcode + "'" +
                       " And DATEDIFF(YEAR, ED.BirthDate, GETDATE())< 18" +
                       " And Month(ED.DOJ)='" + monthInDigit + "' And Year(ED.DOJ)='" + txtYear.SelectedValue.ToString() + "'";

                        if ((txtEmployeeType.SelectedValue == "") || (txtEmployeeType.SelectedValue == "0"))
                        {
                            //Skip
                        }
                        else
                        {
                            query = query + " And ED.Wages='" + txtEmployeeType.SelectedItem.Text.ToString() + "'";
                        }
                        if (txtDivision_PF.SelectedItem.Text.ToString() != "" && txtDivision_PF.SelectedItem.Text.ToString() != "-Select-")
                        {
                            query = query + " and ED.Division='" + txtDivision_PF.SelectedItem.Text.ToString() + "'";
                        }
                        query = query + "Order by ED.ExistingCode Asc";

                        dt_1 = objdata.RptEmployeeMultipleDetails(query);
                        GVEmpAddLeft.DataSource = dt_1;
                        GVEmpAddLeft.DataBind();
                    }
                    //cmd = new SqlCommand(query, con);
                    //DataTable dt_EmpDeletion = new DataTable();
                    //sda = new SqlDataAdapter(cmd);
                    //con.Open();
                    //sda.Fill(dt_EmpDeletion);
                    //con.Close();



                    if (dt_EmpDeletion.Rows.Count == 0 && dt_1.Rows.Count == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('No Record Found...');", true);
                        ErrFlag = true;
                    }
                    if (!ErrFlag)
                    {
                        //Company Details Find
                        string attachment = "attachment;filename=Employee_Addition_Deletion.xls";
                        Response.ClearContent();
                        Response.AddHeader("content-disposition", attachment);
                        Response.ContentType = "application/ms-excel";
                        DataTable dt = new DataTable();
                        //dt = objdata.Company_retrive(SessionCcode, SessionLcode);
                        query = "Select Cname,Location,Address1,Address2,Location,Pincode from AdminRights where Ccode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
                        dt = objdata.RptEmployeeMultipleDetails(query);
                        if (dt.Rows.Count > 0)
                        {
                            CmpName = dt.Rows[0]["Cname"].ToString();
                            Cmpaddress = (dt.Rows[0]["Address1"].ToString() + ", " + dt.Rows[0]["Address2"].ToString() + "-" + dt.Rows[0]["Pincode"].ToString());
                        }

                        StringWriter stw = new StringWriter();
                        HtmlTextWriter htextw = new HtmlTextWriter(stw);
                        GVEmpAddLeft.RenderControl(htextw);

                        Response.Write("<table>");
                        Response.Write("<tr align='Center'>");
                        Response.Write("<td colspan='13'>");
                        Response.Write("" + CmpName + "");
                        Response.Write("</td>");
                        Response.Write("</tr>");
                        Response.Write("<tr align='Center'>");
                        Response.Write("<td colspan='13'>");
                        Response.Write("" + SessionLcode + "");
                        Response.Write("</td>");
                        Response.Write("</tr>");
                        Response.Write("<tr align='Center'>");
                        Response.Write("<td colspan='13'>");
                        Response.Write("" + Cmpaddress + "");
                        Response.Write("</td>");
                        Response.Write("</tr>");

                        string Salary_Head = "";
                        if (Chkbox.Checked == false)
                        {
                            Salary_Head = "ADDITION AND DELETION REPORT FOR THE PERIOD FROM " + fromdate_str + " TO " + ToDate_str;
                        }

                        if (Chkbox.Checked == true)
                        {
                            Salary_Head = " ADLOSCENT ADDITION  REPORT FOR THE PERIOD FROM " + fromdate_str + " TO " + ToDate_str;
                        }

                        if (txtEmployeeType.SelectedValue.ToString() == "1") { Salary_Head = "STAFF ADDITION AND DELETION REPORT FOR THE PERIOD FROM " + fromdate_str + " TO " + ToDate_str; }
                        if (txtEmployeeType.SelectedValue.ToString() == "2") { Salary_Head = "SUB-STAFF ADDITION AND DELETION REPORT FOR THE PERIOD FROM " + fromdate_str + " TO " + ToDate_str; }
                        if (txtEmployeeType.SelectedValue.ToString() == "3") { Salary_Head = "REGULAR ADDITION AND DELETION REPORT FOR THE PERIOD FROM " + fromdate_str + " TO " + ToDate_str; }
                        if (txtEmployeeType.SelectedValue.ToString() == "4") { Salary_Head = "HOSTEL ADDITION AND DELETION REPORT FOR THE PERIOD FROM " + fromdate_str + " TO " + ToDate_str; }
                        if (txtEmployeeType.SelectedValue.ToString() == "5") { Salary_Head = "CIVIL ADDITION AND DELETION REPORT FOR THE PERIOD FROM " + fromdate_str + " TO " + ToDate_str; }
                        if (txtEmployeeType.SelectedValue.ToString() == "6") { Salary_Head = "Watch & Ward ADDITION AND DELETION REPORT FOR THE PERIOD FROM " + fromdate_str + " TO " + ToDate_str; }

                        Response.Write("<tr align='Center'><td colspan='13'>");
                        Response.Write(Salary_Head);
                        Response.Write("</td></tr>");
                        Response.Write("<tr align='Center'><td colspan='13'></td></tr>");
                        Response.Write("</table>");
                        if (Chkbox.Checked == false)
                        {
                            Response.Write("<table>");
                            Response.Write("<tr align='Left'><td></td><td colspan='4'style='font-weight:bold;text-decoration:underline;'>New Employee Enrollment For The Month Of " + txtPFMonth.SelectedValue.ToString() + " - " + txtYear.SelectedValue.ToString() + "</td></tr>");
                            Response.Write("<tr><td colspan='3'></td></tr>");
                            Response.Write("</table>");

                            //gvSalary.RenderControl(htextw);
                            //Response.Write("Contract Details");

                            //Employee Addition
                            Response.Write("<table>");
                            Response.Write("<tr><td></td>");
                            Response.Write("<td>" + stw.ToString() + "</td>");
                            Response.Write("</tr></table>");
                            Response.Write("<table>");
                            Response.Write("<tr><td></td></tr>");
                            Response.Write("</table>");


                            //Employee Deletion Det
                            StringWriter stw_EmpDeletion = new StringWriter();
                            HtmlTextWriter htextw_EmpDeletion = new HtmlTextWriter(stw_EmpDeletion);
                            GVEmpDeletion.RenderControl(htextw_EmpDeletion);

                            Response.Write("<table>");
                            Response.Write("<tr align='Left'><td></td><td colspan='4'style='font-weight:bold;text-decoration:underline;'>Employee Deletion For the Month Of " + txtPFMonth.SelectedValue.ToString() + " - " + txtYear.SelectedValue.ToString() + "</td></tr>");
                            Response.Write("<tr><td colspan='3'></td></tr>");
                            Response.Write("</table>");

                            Response.Write("<table>");
                            Response.Write("<tr><td></td>");
                            Response.Write("<td>" + stw_EmpDeletion.ToString() + "</td>");
                            Response.Write("</tr></table>");
                        }
                        if (Chkbox.Checked == true)
                        {
                            Response.Write("<table>");
                            Response.Write("<tr align='Left'><td></td><td colspan='4'style='font-weight:bold;text-decoration:underline;'>New Employee Enrollment For The Month Of " + txtPFMonth.SelectedValue.ToString() + " - " + txtYear.SelectedValue.ToString() + "</td></tr>");
                            Response.Write("<tr><td colspan='3'></td></tr>");
                            Response.Write("</table>");

                            //gvSalary.RenderControl(htextw);
                            //Response.Write("Contract Details");

                            //Employee Addition
                            Response.Write("<table>");
                            Response.Write("<tr><td></td>");
                            Response.Write("<td>" + stw.ToString() + "</td>");
                            Response.Write("</tr></table>");
                            Response.Write("<table>");
                            Response.Write("<tr><td></td></tr>");
                            Response.Write("</table>");
                        }
                        Response.Write("<table>");
                        Response.Write("<tr><td></td></tr><tr><td></td></tr>");
                        Response.Write("</table>");

                        Response.End();
                        Response.Clear();
                        //ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Downloaded Successfully');", true);
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Downloaded Success Fully');", true);

                    }

                    //Result End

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

    protected void BtnPF_Report_Excel_Click(object sender, EventArgs e)
    {
        //All Header Details Get
        string CmpName = "";
        string Cmpaddress = "";
        string From_Month_DB = "";
        string Department_ID = "";
        string NetPay_Count = "";
        bool ErrFlag = false;
        string query = "";
        DataTable NetPay_DT = new DataTable();

        if (txtFrom_Month.SelectedValue == "" || txtFrom_Month.SelectedValue == "-Select-")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select the Month Properly');", true);
            ErrFlag = true;
        }

        int YR = 0;
        if (!ErrFlag)
        {
            if (txtFrom_Month.SelectedItem.Text == "January")
            {
                YR = Convert.ToInt32(txtFinancial_Year.SelectedValue);
                YR = YR + 1;
            }
            else if (txtFrom_Month.SelectedItem.Text == "February")
            {
                YR = Convert.ToInt32(txtFinancial_Year.SelectedValue);
                YR = YR + 1;
            }
            else if (txtFrom_Month.SelectedItem.Text == "March")
            {
                YR = Convert.ToInt32(txtFinancial_Year.SelectedValue);
                YR = YR + 1;
            }
            else
            {
                YR = Convert.ToInt32(txtFinancial_Year.SelectedValue);
            }

            if (txtFrom_Month.SelectedValue != "0") { From_Month_DB = txtFrom_Month.SelectedItem.Text.ToString(); }

            int Fin_Year_DB = 0;
            string[] Fin_Year_Split = txtFinancial_Year.SelectedItem.Text.Split('-');
            Fin_Year_DB = Convert.ToInt32(Fin_Year_Split[0].ToString());

            string Str_ChkLeft = "";
            if (ChkLeft.Checked == true)
            {
                Str_ChkLeft = "1";
            }
            else { Str_ChkLeft = "0"; }

            query = "Select EmpDet.UAN,SalDet.EmpNo,EmpDet.ExistingCode as ExisistingCode,EmpDet.FirstName as EmpName,EmpDet.FamilyDetails as FatherName,MstDpt.DeptName as DepartmentNm," +
            " EmpDet.DeptName as Department,EmpDet.Designation,SalDet.WorkedDays,SalDet.NFh,AttnDet.ThreeSided as OTDays,SalDet.CL," +
            " SalDet.WH_Work_Days,'' as Leave_Credit,SalDet.LOPDays,SalDet.Losspay,SalDet.Basic_SM,SalDet.BasicAndDANew," +
            " SalDet.BasicHRA,SalDet.ConvAllow,SalDet.EduAllow,SalDet.MediAllow,SalDet.BasicRAI,SalDet.WashingAllow," +
            " SalDet.allowances1,SalDet.allowances2,SalDet.allowances3,SalDet.allowances4,SalDet.allowances5," +
            " SalDet.Deduction1,SalDet.Deduction2,SalDet.Deduction3,SalDet.Deduction4,SalDet.Deduction5," +
            " SalDet.Advance,SalDet.ProvidentFund,SalDet.ESI,SalDet.GrossEarnings,SalDet.TotalDeductions," +
            " SalDet.FullNightAmt,SalDet.DayIncentive,SalDet.ThreesidedAmt,SalDet.OTHoursNew,SalDet.OTHoursAmtNew," +
            " cast(SalDet.DedOthers1 as decimal(18,2)) as DedOthers1,cast(SalDet.DedOthers2 as decimal(18,2)) as DedOthers2," +
            " SalDet.Words,SalDet.Month,SalDet.Year,SalDet.LeaveDays," +
            " SalDet.SalaryDate,convert(varchar,EmpDet.DOJ,105) as Dateofjoining,EmpDet.PFNo as PFnumber,EmpDet.ESINo as ESICnumber," +
            " SalDet.EmployeerPFone,SalDet.EmployeerPFTwo,SalDet.EmployeerESI,ET.EmpTypeCd as EmployeeType," +
            " SalDet.Basic_Spl_Allowance,SalDet.Basic_Uniform,SalDet.Basic_Vehicle_Maintenance," +
            " SalDet.Basic_Communication,SalDet.Basic_Journ_Perid_Paper,SalDet.Basic_Incentives," +
            " Convert(Varchar(20),SalDet.FromDate,103) as FromDate,Convert(Varchar(20),SalDet.ToDate,103) as ToDate," + 
            " DATEDIFF(dd,SalDet.FromDate,SalDet.ToDate) as Month_Count,EmpDet.WeekOff," +
            " SalDet.Emp_PF_Goverment,SalDet.Employeer_PF1_Goverment,SalDet.Employeer_PF2_Goverment" +
            " from Employee_Mst EmpDet inner Join SalaryDetails SalDet on EmpDet.EmpNo=SalDet.EmpNo" +
            " inner Join Department_Mst as MstDpt on MstDpt.DeptCode = EmpDet.DeptCode" +
            " inner Join AttenanceDetails as AttnDet on EmpDet.EmpNo=AttnDet.EmpNo And SalDet.Month=AttnDet.Months And AttnDet.EmpNo=SalDet.EmpNo And AttnDet.Months='" + txtFrom_Month.SelectedItem.Text + "' AND AttnDet.FinancialYear='" + txtFinancial_Year.SelectedValue + "'" +
                //" inner Join OfficialProfile OP on OP.EmpNo=SalDet.EmpNo where " +
            " inner join MstEmployeeType ET on ET.EmpType=EmpDet.Wages" +
            " where SalDet.Month='" + txtFrom_Month.SelectedItem.Text + "' AND SalDet.FinancialYear='" + txtFinancial_Year.SelectedValue + "' and EmpDet.CompCode='" + SessionCcode + "'" +
            " And AttnDet.Months='" + txtFrom_Month.SelectedItem.Text + "' AND AttnDet.FinancialYear='" + txtFinancial_Year.SelectedValue + "'" +
            " and EmpDet.LocCode='" + SessionLcode + "'" +
            " and (ET.EmpTypeCd='1' or ET.EmpTypeCd='3' or ET.EmpTypeCd='4' or ET.EmpTypeCd='6' or ET.EmpTypeCd='7')" +
            " And SalDet.Ccode='" + SessionCcode + "' And SalDet.Lcode='" + SessionLcode + "'" +
            " And AttnDet.Ccode='" + SessionCcode + "' And AttnDet.Lcode='" + SessionLcode + "'";
            //PF Check
            query = query + " and (EmpDet.Eligible_PF='1') And SalDet.Emp_PF_Goverment >= 1";
            

            //Activate Employee Check
            if (Str_ChkLeft == "1") { query = query + " and EmpDet.IsActive='No' and Month(convert(datetime,EmpDet.DOR,105))=Month(convert(datetime,'" + txtLeftDate.Text + "', 105)) And Year(convert(datetime,EmpDet.DOR,105))=Year(convert(datetime,'" + txtLeftDate.Text + "', 105))"; }
            //if (Left_Employee == "2") { query = query + " and EmpDet.ActivateMode='N'"; }
            else
            {
                //if (Left_Date != "") { query = query + " and EmpDet.deactivedate > convert(datetime,'" + Left_Date + "', 105)"; }
                if (txtLeftDate.Text.ToString() != "") { query = query + " and (convert(datetime,EmpDet.DOR,105) > convert(datetime,'" + txtLeftDate.Text + "', 105) Or EmpDet.IsActive='Yes')"; }
            }

            //Add Division Condition
            if (txtDivision.SelectedItem.Text != "" && txtDivision.SelectedItem.Text != "-Select-")
            {
                query = query + " and EmpDet.Division='" + txtDivision.SelectedItem.Text + "'";
            }


            query = query + "group by EmpDet.UAN,SalDet.EmpNo,EmpDet.ExistingCode,EmpDet.FirstName,EmpDet.FamilyDetails,MstDpt.DeptName," +
            " EmpDet.DeptName,EmpDet.Designation,SalDet.WorkedDays,SalDet.NFh,AttnDet.ThreeSided,SalDet.CL," +
            " SalDet.WH_Work_Days,SalDet.LOPDays,SalDet.Losspay,SalDet.Basic_SM,SalDet.BasicAndDANew," +
            " SalDet.BasicHRA,SalDet.ConvAllow,SalDet.EduAllow,SalDet.MediAllow,SalDet.BasicRAI,SalDet.WashingAllow," +
            " SalDet.allowances1,SalDet.allowances2,SalDet.allowances3,SalDet.allowances4,SalDet.allowances5," +
            " SalDet.Deduction1,SalDet.Deduction2,SalDet.Deduction3,SalDet.Deduction4,SalDet.Deduction5," +
            " SalDet.Advance,SalDet.ProvidentFund,SalDet.ESI,SalDet.GrossEarnings,SalDet.TotalDeductions," +
            " SalDet.FullNightAmt,SalDet.DayIncentive,SalDet.ThreesidedAmt,SalDet.OTHoursNew,SalDet.OTHoursAmtNew," +
            " SalDet.DedOthers1,SalDet.DedOthers2,SalDet.Words,SalDet.Month,SalDet.Year,SalDet.LeaveDays," +
            " SalDet.SalaryDate,EmpDet.DOJ,EmpDet.PFNo,EmpDet.ESINo,SalDet.EmployeerPFone,SalDet.EmployeerPFTwo,SalDet.EmployeerESI,ET.EmpTypeCd," +
            " SalDet.Basic_Spl_Allowance,SalDet.Basic_Uniform,SalDet.Basic_Vehicle_Maintenance," +
            " SalDet.Basic_Communication,SalDet.Basic_Journ_Perid_Paper,SalDet.Basic_Incentives," +
            " SalDet.FromDate,SalDet.ToDate,EmpDet.WeekOff," +
            " SalDet.Emp_PF_Goverment,SalDet.Employeer_PF1_Goverment,SalDet.Employeer_PF2_Goverment";
            
            query = query + " Order by EmpDet.PFNo Asc";
            //query = query + " Order by EmpDet.ExistingCode Asc";
            DataTable DT_PF = new DataTable();
            DT_PF = objdata.RptEmployeeMultipleDetails(query);

            if (DT_PF.Rows.Count != 0)
            {
                string Month_From_Date = DT_PF.Rows[0]["FromDate"].ToString();
                string Month_To_Date = DT_PF.Rows[0]["ToDate"].ToString();
                string Month_Day_Count = DT_PF.Rows[0]["Month_Count"].ToString();
                string Emp_Week_Of = DT_PF.Rows[0]["WeekOff"].ToString();
                Month_Day_Count = (Convert.ToDecimal(Month_Day_Count) + Convert.ToDecimal(1)).ToString();


                //Excel Write
                string attachment = "attachment; filename=PF_Report.xls";
                Response.ClearContent();
                Response.AddHeader("content-disposition", attachment);
                Response.ContentType = "application/ms-excel";
                StringWriter stw = new StringWriter();
                HtmlTextWriter htextw = new HtmlTextWriter(stw);
                
                // Heading Add
                Response.Write("<table border='1' style='font-weight: bold;'><tr>");
                Response.Write("<td>EMP NO</td><td>UAN</td><td>NAME</td><td>GROSS WAGE</td><td>EPF WAGES</td><td>EPS WAGES</td>");
                Response.Write("<td>EDLI WAGES</td><td>EPF CONTRIBUTION</td><td>EPS CONTRIBUTION</td>");
                Response.Write("<td>EPF EPS DIFFERENCE</td><td>NCP DAYS</td><td>REFUND</td>");
                Response.Write("</tr></table>");


                //Value Fill
                Response.Write("<table border='1'>");
                for (int i = 0; i < DT_PF.Rows.Count; i++)
                {
                    string basicsalary = "0";
                    string PF_Wages = "0";
                    string Week_of_FromDate_Check = Month_From_Date;
                    string WH_Count = "0";
                    string Fixed_Working_Days = "0";
                    string Month_Day_Count_Final = Month_Day_Count;
                    DataTable DT_COM = new DataTable();
                    basicsalary = (Convert.ToDecimal(DT_PF.Rows[i]["BasicAndDANew"].ToString()) + Convert.ToDecimal(DT_PF.Rows[i]["ConvAllow"].ToString())).ToString();
                    basicsalary = (Convert.ToDecimal(basicsalary) + Convert.ToDecimal(DT_PF.Rows[i]["WashingAllow"].ToString())).ToString();
                    basicsalary = (Convert.ToDecimal(basicsalary) + Convert.ToDecimal(DT_PF.Rows[i]["Basic_Spl_Allowance"].ToString())).ToString();
                    basicsalary = (Convert.ToDecimal(basicsalary) + Convert.ToDecimal(DT_PF.Rows[i]["BasicRAI"].ToString())).ToString();
                    if (Convert.ToDecimal(basicsalary) >= Convert.ToDecimal(15000))
                    {
                        PF_Wages = "15000";
                    }
                    else
                    {
                        PF_Wages = basicsalary;
                    }

                    //Current Month DOJ Checking
                    query = "Select Convert(Varchar(20),DOJ,103) as DOJ,DATEDIFF(dd,DOJ,Convert(Datetime,'" + Month_To_Date + "',103)) as Month_Count from Employee_Mst where DATENAME(Month,DOJ)=DATENAME(Month,Convert(Datetime,'" + Month_From_Date + "',103))";
                    query = query + " And DATENAME(Year,DOJ)=DATENAME(Year,Convert(Datetime,'" + Month_From_Date + "',103)) And ExistingCode='" + DT_PF.Rows[i]["ExisistingCode"].ToString() + "'";
                    query = query + " And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    DT_COM = objdata.RptEmployeeMultipleDetails(query);
                    if (DT_COM.Rows.Count != 0)
                    {
                        Week_of_FromDate_Check = DT_COM.Rows[0]["DOJ"].ToString();
                        Month_Day_Count_Final = DT_COM.Rows[0]["Month_Count"].ToString();
                        Month_Day_Count_Final = (Convert.ToDecimal(Month_Day_Count_Final) + Convert.ToDecimal(1)).ToString();
                    }
                    //Get Week of Count                    
                    query = "Select isnull(COUNT(Distinct Attn_Date),0) as WH_Count from LogTime_Days where Attn_Date >=Convert(Datetime,'" + Week_of_FromDate_Check + "',103)";
                    query = query + " And Attn_Date <= Convert(Datetime,'" + Month_To_Date + "',103) And DATENAME(dw, Attn_Date)='" + Emp_Week_Of + "'";
                    query = query + " And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    DT_COM = objdata.RptEmployeeMultipleDetails(query);
                    if (DT_COM.Rows.Count != 0)
                    {
                        WH_Count = DT_COM.Rows[0]["WH_Count"].ToString();
                    }

                    Fixed_Working_Days = (Convert.ToDecimal(Month_Day_Count_Final) - Convert.ToDecimal(WH_Count)).ToString();
                    string NCP_Days = "0";
                    if (Convert.ToDecimal(DT_PF.Rows[i]["WorkedDays"].ToString()) >= Convert.ToDecimal(Fixed_Working_Days))
                    {
                        NCP_Days = "0";
                    }
                    else
                    {
                        NCP_Days = (Convert.ToDecimal(Fixed_Working_Days) - Convert.ToDecimal(DT_PF.Rows[i]["WorkedDays"].ToString())).ToString();
                        NCP_Days = (Math.Round(Convert.ToDecimal(NCP_Days), 0, MidpointRounding.AwayFromZero)).ToString();
                    }

                    Response.Write("<tr>");
                    Response.Write("<td>" + DT_PF.Rows[i]["ExisistingCode"].ToString() + "</td>");
                    Response.Write("<td>" + DT_PF.Rows[i]["UAN"].ToString() + "</td>");
                    Response.Write("<td>" + DT_PF.Rows[i]["EmpName"].ToString() + "</td>");
                    Response.Write("<td>" + basicsalary + "</td>");
                    Response.Write("<td>" + PF_Wages + "</td>");
                    Response.Write("<td>" + PF_Wages + "</td>");
                    Response.Write("<td>" + PF_Wages + "</td>");
                    //Response.Write("<td>" + DT_PF.Rows[i]["ProvidentFund"].ToString() + "</td>");
                    //Response.Write("<td>" + DT_PF.Rows[i]["EmployeerPFone"].ToString() + "</td>");
                    //Response.Write("<td>" + DT_PF.Rows[i]["EmployeerPFTwo"].ToString() + "</td>");

                    Response.Write("<td>" + DT_PF.Rows[i]["Emp_PF_Goverment"].ToString() + "</td>");
                    Response.Write("<td>" + DT_PF.Rows[i]["Employeer_PF1_Goverment"].ToString() + "</td>");
                    Response.Write("<td>" + DT_PF.Rows[i]["Employeer_PF2_Goverment"].ToString() + "</td>");

                    Response.Write("<td>" + NCP_Days + "</td>");
                    Response.Write("<td>0</td>");
                    Response.Write("</tr>");
                }
                Response.Write("</table>");

                Response.End();
                Response.Clear();
            }
            

            //DataTable dt = new DataTable();
            //dt = objdata.Company_retrive(SessionCcode, SessionLcode);
            //if (dt.Rows.Count > 0)
            //{
            //    CmpName = dt.Rows[0]["Cname"].ToString();
            //    Cmpaddress = (dt.Rows[0]["Address1"].ToString() + ", " + dt.Rows[0]["Address2"].ToString() + ", " + dt.Rows[0]["Location"].ToString() + "-" + dt.Rows[0]["Pincode"].ToString());
            //}

            
            ////griddept.RenderControl(htextw);

            //Response.Write("<table>");
            //Response.Write("<tr align='Center'>");
            //Response.Write("<td colspan='16' style='font-size:16.0pt;font-weight:bold;text-decoration:underline;''>");
            //Response.Write("MURUGAN TEXTILES");
            //Response.Write("</td>");
            //Response.Write("</tr>");
            //Response.Write("<tr align='Center'>");
            //Response.Write("<td colspan='16' style='font-size:13.0pt;font-weight:bold;text-decoration:underline;''>");
            //Response.Write("" + SessionLcode + "");
            //Response.Write("</td>");
            //Response.Write("</tr>");
            //Response.Write("<tr align='Center'>");
            //Response.Write("<td colspan='16' style='font-size:12.0pt;font-weight:bold;text-decoration:underline;''>");
            //Response.Write("" + Cmpaddress + "");
            //Response.Write("</td>");
            //Response.Write("</tr>");

            //if (rbsalary.SelectedValue == "2")
            //{
            //    Response.Write("<tr align='center'>");
            //    Response.Write("<td colspan='16' style='font-size:11.0pt;font-weight:bold;text-decoration:underline;''>");
            //    Response.Write("SALARY ABSTRACT THE MONTH OF " + txtFrom_Month.SelectedValue.ToUpper().ToString() + " - " + YR);
            //    Response.Write("</td>");
            //    Response.Write("</tr>");
            //}
            //else
            //{
            //    Response.Write("<tr align='center'>");
            //    Response.Write("<td colspan='16' style='font-size:11.0pt;font-weight:bold;text-decoration:underline;''>");
            //    Response.Write("SALARY ABSTRACT THE MONTH OF " + txtfrom.Text + " - " + txtTo.Text);
            //    Response.Write("</td>");
            //    Response.Write("</tr>");
            //}
            //Response.Write("</table>");

            ////Report Column Heading Add
            //Response.Write("<table border='1' style='font-weight:bold;'><tr align='center' style='vertical-align: middle;'>");
            //Response.Write("<td rowspan='3'>S.NO</td><td rowspan='3'>DEPARTMENT</td><td colspan='4'>STAFFS</td>");

            //Response.Write("<td colspan='7'>LABOUR</td><td rowspan='3'>BANK <br/>TOTAL <br/>AMOUNT</td><td rowspan='3'>CASH <br/>TOTAL <br/>AMOUNT</td><td rowspan='3'>GRAND <br/>TOTAL <br/>AMOUNT</td>");
            ////Response.Write("<td colspan='8'>LABOUR</td><td rowspan='3'>BANK <br/>TOTAL <br/>AMOUNT</td><td rowspan='3'>CASH <br/>TOTAL <br/>AMOUNT</td><td rowspan='3'>GRAND <br/>TOTAL <br/>AMOUNT</td>");

            //Response.Write("</tr><tr align='center' style='vertical-align: middle;'>");
            //Response.Write("<td colspan='2'>GENERAL</td><td colspan='2'>REGULAR</td><td colspan='2'>WORKERS</td><td colspan='2'>CONTRACT</td>");
            //Response.Write("<td rowspan='2'>LEADER COMMISION <br/>& INSENTIVE</td><td rowspan='2'>LABOUR <br/>INSENTIVE</td><td rowspan='2'>HOSTEL GIRLS <br/>INSENTIVE</td>");

            ////Response.Write("<td rowspan='2'>OT Amount</td>");

            //Response.Write("</tr><tr align='center' style='vertical-align: middle;'>");
            //Response.Write("<td>BANK</td><td>CASH</td><td>BANK</td><td>CASH</td><td>BANK</td><td>CASH</td><td>BANK</td><td>CASH</td>");
            //Response.Write("</tr></table>");


            //Int32 Grand_Tot_Start;
            //Int32 Grand_Tot_End;
            //Grand_Tot_Start = 7;
            //for (int i = 0; i < Department_Dt.Rows.Count; i++)
            //{
            //    NetPay_Count = "";
            //    Response.Write("<table border='1'><tr>");
            //    Response.Write("<td>" + (Convert.ToDecimal(i) + Convert.ToDecimal(1)).ToString() + "</td>");
            //    Response.Write("<td align='center'>" + Department_Dt.Rows[i]["DepartmentNm"].ToString() + "</td>");
            //    Department_ID = Department_Dt.Rows[i]["Department"].ToString();

            //    //General Staff Bank Sum Total
            //    query = "Select sum(SalDet.NetPay) as NetPay from SalaryDetails SalDet,EmployeeDetails EmpDet,OfficialProfile OP where EmpDet.EmpNo=SalDet.EmpNo and OP.EmpNo=SalDet.EmpNo" +
            //    " and SalDet.Month='" + From_Month_DB + "' and SalDet.FinancialYear='" + Fin_Year_DB + "' and EmpDet.StafforLabor='S'" +
            //    " and EmpDet.Ccode='" + SessionCcode + "' and EmpDet.Lcode='" + SessionLcode + "' and SalDet.Salarythrough='2'" +
            //    " and EmpDet.Department='" + Department_ID + "' and SalDet.WagesType='" + rbsalary.SelectedValue + "' and EmpDet.EmployeeType='1'";
            //    NetPay_DT = objdata.RptEmployeeMultipleDetails(query);
            //    if (NetPay_DT.Rows[0][0].ToString() != "" && NetPay_DT.Rows[0][0].ToString() != "0.00") { NetPay_Count = NetPay_DT.Rows[0][0].ToString(); }
            //    Response.Write("<td>" + NetPay_Count + "</td>"); NetPay_Count = "";

            //    //General Staff CASH Sum Total
            //    query = "Select sum(SalDet.NetPay) as NetPay from SalaryDetails SalDet,EmployeeDetails EmpDet,OfficialProfile OP where EmpDet.EmpNo=SalDet.EmpNo and OP.EmpNo=SalDet.EmpNo" +
            //    " and SalDet.Month='" + From_Month_DB + "' and SalDet.FinancialYear='" + Fin_Year_DB + "' and EmpDet.StafforLabor='S'" +
            //    " and EmpDet.Ccode='" + SessionCcode + "' and EmpDet.Lcode='" + SessionLcode + "' and SalDet.Salarythrough='1'" +
            //    " and EmpDet.Department='" + Department_ID + "' and SalDet.WagesType='" + rbsalary.SelectedValue + "' and EmpDet.EmployeeType='1'";
            //    NetPay_DT = objdata.RptEmployeeMultipleDetails(query);
            //    if (NetPay_DT.Rows[0][0].ToString() != "" && NetPay_DT.Rows[0][0].ToString() != "0.00") { NetPay_Count = NetPay_DT.Rows[0][0].ToString(); }
            //    Response.Write("<td>" + NetPay_Count + "</td>"); NetPay_Count = "";

            //    //REGULAR Staff Bank Sum Total
            //    query = "Select sum(SalDet.NetPay) as NetPay from SalaryDetails SalDet,EmployeeDetails EmpDet,OfficialProfile OP where EmpDet.EmpNo=SalDet.EmpNo and OP.EmpNo=SalDet.EmpNo" +
            //    " and SalDet.Month='" + From_Month_DB + "' and SalDet.FinancialYear='" + Fin_Year_DB + "' and EmpDet.StafforLabor='S'" +
            //    " and EmpDet.Ccode='" + SessionCcode + "' and EmpDet.Lcode='" + SessionLcode + "' and SalDet.Salarythrough='2'" +
            //    " and EmpDet.Department='" + Department_ID + "' and SalDet.WagesType='" + rbsalary.SelectedValue + "' and EmpDet.EmployeeType='2'";
            //    NetPay_DT = objdata.RptEmployeeMultipleDetails(query);
            //    if (NetPay_DT.Rows[0][0].ToString() != "" && NetPay_DT.Rows[0][0].ToString() != "0.00") { NetPay_Count = NetPay_DT.Rows[0][0].ToString(); }
            //    Response.Write("<td>" + NetPay_Count + "</td>"); NetPay_Count = "";

            //    //REGULAR Staff CASH Sum Total
            //    query = "Select sum(SalDet.NetPay) as NetPay from SalaryDetails SalDet,EmployeeDetails EmpDet,OfficialProfile OP where EmpDet.EmpNo=SalDet.EmpNo and OP.EmpNo=SalDet.EmpNo" +
            //    " and SalDet.Month='" + From_Month_DB + "' and SalDet.FinancialYear='" + Fin_Year_DB + "' and EmpDet.StafforLabor='S'" +
            //    " and EmpDet.Ccode='" + SessionCcode + "' and EmpDet.Lcode='" + SessionLcode + "' and SalDet.Salarythrough='1'" +
            //    " and EmpDet.Department='" + Department_ID + "' and SalDet.WagesType='" + rbsalary.SelectedValue + "' and EmpDet.EmployeeType='2'";
            //    NetPay_DT = objdata.RptEmployeeMultipleDetails(query);
            //    if (NetPay_DT.Rows[0][0].ToString() != "" && NetPay_DT.Rows[0][0].ToString() != "0.00") { NetPay_Count = NetPay_DT.Rows[0][0].ToString(); }
            //    Response.Write("<td>" + NetPay_Count + "</td>"); NetPay_Count = "";

            //    //WORKER LABOUR Bank Sum Total
            //    query = "Select sum(SalDet.NetPay) as NetPay from SalaryDetails SalDet,EmployeeDetails EmpDet,OfficialProfile OP where EmpDet.EmpNo=SalDet.EmpNo and OP.EmpNo=SalDet.EmpNo" +
            //    " and SalDet.Month='" + From_Month_DB + "' and SalDet.FinancialYear='" + Fin_Year_DB + "' and EmpDet.StafforLabor='L'" +
            //    " and EmpDet.Ccode='" + SessionCcode + "' and EmpDet.Lcode='" + SessionLcode + "' and SalDet.Salarythrough='2'" +
            //    " and EmpDet.Department='" + Department_ID + "' and SalDet.WagesType='" + rbsalary.SelectedValue + "' and EmpDet.EmployeeType='4'";
            //    NetPay_DT = objdata.RptEmployeeMultipleDetails(query);
            //    if (NetPay_DT.Rows[0][0].ToString() != "" && NetPay_DT.Rows[0][0].ToString() != "0.00") { NetPay_Count = NetPay_DT.Rows[0][0].ToString(); }
            //    Response.Write("<td>" + NetPay_Count + "</td>"); NetPay_Count = "";



            //    //WORKER LABOUR CASH Sum Total
            //    query = "Select sum(SalDet.NetPay) as NetPay from SalaryDetails SalDet,EmployeeDetails EmpDet,OfficialProfile OP where EmpDet.EmpNo=SalDet.EmpNo and OP.EmpNo=SalDet.EmpNo" +
            //    " and SalDet.Month='" + From_Month_DB + "' and SalDet.FinancialYear='" + Fin_Year_DB + "' and EmpDet.StafforLabor='L'" +
            //    " and EmpDet.Ccode='" + SessionCcode + "' and EmpDet.Lcode='" + SessionLcode + "' and SalDet.Salarythrough='1'" +
            //    " and EmpDet.Department='" + Department_ID + "' and SalDet.WagesType='" + rbsalary.SelectedValue + "' and EmpDet.EmployeeType='4'";
            //    NetPay_DT = objdata.RptEmployeeMultipleDetails(query);
            //    if (NetPay_DT.Rows[0][0].ToString() != "" && NetPay_DT.Rows[0][0].ToString() != "0.00") { NetPay_Count = NetPay_DT.Rows[0][0].ToString(); }
            //    Response.Write("<td>" + NetPay_Count + "</td>"); NetPay_Count = "";

            //    //CONTRACT LABOUR Bank Sum Total
            //    query = "Select sum(SalDet.NetPay) as NetPay from SalaryDetails SalDet,EmployeeDetails EmpDet,OfficialProfile OP where EmpDet.EmpNo=SalDet.EmpNo and OP.EmpNo=SalDet.EmpNo" +
            //    " and SalDet.Month='" + From_Month_DB + "' and SalDet.FinancialYear='" + Fin_Year_DB + "' and EmpDet.StafforLabor='L'" +
            //    " and EmpDet.Ccode='" + SessionCcode + "' and EmpDet.Lcode='" + SessionLcode + "' and SalDet.Salarythrough='2'" +
            //    " and EmpDet.Department='" + Department_ID + "' and SalDet.WagesType='" + rbsalary.SelectedValue + "' and EmpDet.EmployeeType='3'";
            //    NetPay_DT = objdata.RptEmployeeMultipleDetails(query);
            //    if (NetPay_DT.Rows[0][0].ToString() != "" && NetPay_DT.Rows[0][0].ToString() != "0.00") { NetPay_Count = NetPay_DT.Rows[0][0].ToString(); }
            //    Response.Write("<td>" + NetPay_Count + "</td>"); NetPay_Count = "";

            //    //CONTRACT LABOUR CASH Sum Total
            //    query = "Select sum(SalDet.NetPay) as NetPay from SalaryDetails SalDet,EmployeeDetails EmpDet,OfficialProfile OP where EmpDet.EmpNo=SalDet.EmpNo and OP.EmpNo=SalDet.EmpNo" +
            //    " and SalDet.Month='" + From_Month_DB + "' and SalDet.FinancialYear='" + Fin_Year_DB + "' and EmpDet.StafforLabor='L'" +
            //    " and EmpDet.Ccode='" + SessionCcode + "' and EmpDet.Lcode='" + SessionLcode + "' and SalDet.Salarythrough='1'" +
            //    " and EmpDet.Department='" + Department_ID + "' and SalDet.WagesType='" + rbsalary.SelectedValue + "' and EmpDet.EmployeeType='3'";
            //    NetPay_DT = objdata.RptEmployeeMultipleDetails(query);
            //    if (NetPay_DT.Rows[0][0].ToString() != "" && NetPay_DT.Rows[0][0].ToString() != "0.00") { NetPay_Count = NetPay_DT.Rows[0][0].ToString(); }
            //    Response.Write("<td>" + NetPay_Count + "</td>"); NetPay_Count = "";

            //    //LEADER COMMISION & INSENTIVE Amount
            //    query = "Select round(sum(TL.TLCommission) + sum(TL.TLIncentive),0) as NetPay  from TeamLeader_Commission TL,EmployeeDetails ED,SalaryDetails SalDet where ED.EmpNo=TL.TLEmpNo and SalDet.EmpNo=TL.TLEmpNo" +
            //    " and TL.Months='" + From_Month_DB + "' and TL.FinancialYear='" + Fin_Year_DB + "' and TL.Ccode='" + SessionCcode + "' and TL.Lcode='" + SessionLcode + "' and ED.Department='" + Department_ID + "' and SalDet.WagesType='" + rbsalary.SelectedValue + "'";
            //    NetPay_DT = objdata.RptEmployeeMultipleDetails(query);
            //    if (NetPay_DT.Rows[0][0].ToString() != "" && NetPay_DT.Rows[0][0].ToString() != "0.00") { NetPay_Count = NetPay_DT.Rows[0][0].ToString(); }
            //    Response.Write("<td>" + NetPay_Count + "</td>"); NetPay_Count = "";

            //    //Workers labour Incentive Amount
            //    query = "Select round(sum(WI.Amount),0) as NetPay from EmployeeDetails ED,Worker_Incentive WI,SalaryDetails SalDet where WI.EmpNo=ED.EmpNo and SalDet.EmpNo=WI.EmpNo" +
            //    " and ED.Ccode='" + SessionCcode + "' and ED.Lcode='" + SessionLcode + "' and WI.Ccode='" + SessionCcode + "' and WI.Lcode='" + SessionLcode + "'" +
            //    " and WI.Months='" + From_Month_DB + "' and WI.Fyear='" + Fin_Year_DB + "' and ED.Department='" + Department_ID + "' and SalDet.WagesType='" + rbsalary.SelectedValue + "'";
            //    NetPay_DT = objdata.RptEmployeeMultipleDetails(query);
            //    if (NetPay_DT.Rows[0][0].ToString() != "" && NetPay_DT.Rows[0][0].ToString() != "0.00") { NetPay_Count = NetPay_DT.Rows[0][0].ToString(); }
            //    Response.Write("<td>" + NetPay_Count + "</td>"); NetPay_Count = "";

            //    //Hostel labour Incentive Amount
            //    query = "Select SUM(Amt) AS NetPay from EmployeeDetails ED,HostelIncentive_data HI,SalaryDetails SalDet where HI.EmpNo=ED.EmpNo and SalDet.EmpNo=HI.EmpNo and HI.Ccode='" + SessionCcode + "'" +
            //    " and HI.Lcode='" + SessionLcode + "' and HI.Months='" + From_Month_DB + "' and HI.Finance='" + Fin_Year_DB + "' and ED.Ccode='" + SessionCcode + "'" +
            //    " and ED.Lcode='" + SessionLcode + "' and ED.Department='" + Department_ID + "' and SalDet.WagesType='" + rbsalary.SelectedValue + "'";
            //    NetPay_DT = objdata.RptEmployeeMultipleDetails(query);
            //    if (NetPay_DT.Rows[0][0].ToString() != "" && NetPay_DT.Rows[0][0].ToString() != "0.00") { NetPay_Count = NetPay_DT.Rows[0][0].ToString(); }
            //    Response.Write("<td>" + NetPay_Count + "</td>"); NetPay_Count = "";

            //    ////OT Amount Calculate
            //    //query = "Select SUM(SalDet.OverTime) AS OverTime from SalaryDetails SalDet,EmployeeDetails ED where SalDet.EmpNo=ED.EmpNo and SalDet.Ccode='" + SessionCcode + "'" +
            //    //" and SalDet.Lcode='" + SessionLcode + "' and SalDet.Month='" + From_Month_DB + "' and SalDet.FinancialYear='" + Fin_Year_DB + "' and ED.Ccode='" + SessionCcode + "'" +
            //    //" and ED.Lcode='" + SessionLcode + "' and ED.Department='" + Department_ID + "' and SalDet.WagesType='" + rbsalary.SelectedValue + "'";
            //    //NetPay_DT = objdata.RptEmployeeMultipleDetails(query);
            //    //if (NetPay_DT.Rows[0][0].ToString() != "" && NetPay_DT.Rows[0][0].ToString() != "0.00") { NetPay_Count = NetPay_DT.Rows[0][0].ToString(); }
            //    //Response.Write("<td>" + NetPay_Count + "</td>"); NetPay_Count = "";

            //    //Bank Total Amount
            //    query = "Select sum(SalDet.NetPay) as NetPay from SalaryDetails SalDet,EmployeeDetails EmpDet,MstDepartment MstDpt,OfficialProfile OP where EmpDet.EmpNo=SalDet.EmpNo and MstDpt.DepartmentCd = EmpDet.Department and OP.EmpNo=SalDet.EmpNo" +
            //    " and SalDet.Month='" + From_Month_DB + "' and SalDet.FinancialYear='" + Fin_Year_DB + "' and EmpDet.Ccode='" + SessionCcode + "' and EmpDet.Lcode='" + SessionLcode + "' and SalDet.Salarythrough='2' and EmpDet.Department='" + Department_ID + "' and SalDet.WagesType='" + rbsalary.SelectedValue + "'";
            //    NetPay_DT = objdata.RptEmployeeMultipleDetails(query);
            //    if (NetPay_DT.Rows[0][0].ToString() != "" && NetPay_DT.Rows[0][0].ToString() != "0.00") { NetPay_Count = NetPay_DT.Rows[0][0].ToString(); }
            //    Response.Write("<td>" + NetPay_Count + "</td>"); NetPay_Count = "";

            //    //Cash Total Amount
            //    query = "Select sum(SalDet.NetPay) as NetPay from SalaryDetails SalDet,EmployeeDetails EmpDet,MstDepartment MstDpt,OfficialProfile OP where EmpDet.EmpNo=SalDet.EmpNo and MstDpt.DepartmentCd = EmpDet.Department and OP.EmpNo=SalDet.EmpNo" +
            //    " and SalDet.Month='" + From_Month_DB + "' and SalDet.FinancialYear='" + Fin_Year_DB + "' and EmpDet.Ccode='" + SessionCcode + "' and EmpDet.Lcode='" + SessionLcode + "' and SalDet.Salarythrough='1' and EmpDet.Department='" + Department_ID + "' and SalDet.WagesType='" + rbsalary.SelectedValue + "'";
            //    NetPay_DT = objdata.RptEmployeeMultipleDetails(query);
            //    if (NetPay_DT.Rows[0][0].ToString() != "" && NetPay_DT.Rows[0][0].ToString() != "0.00") { NetPay_Count = NetPay_DT.Rows[0][0].ToString(); }
            //    Response.Write("<td>" + NetPay_Count + "</td>"); NetPay_Count = "";

            //    //Grand Total Amount
            //    Grand_Tot_Start++;
            //    Response.Write("<td>=sum(K" + Grand_Tot_Start.ToString() + ":O" + Grand_Tot_Start.ToString() + ")</td>");
            //    //Response.Write("<td>=sum(C" + Grand_Tot_Start.ToString() + ":N" + Grand_Tot_Start.ToString() + ")</td>");

            //    Response.Write("</tr></table>");

            //}
            ////Final Total Amount
            //if (Department_Dt.Rows.Count.ToString() != "0")
            //{
            //    Grand_Tot_End = Grand_Tot_Start;
            //    Response.Write("<table border='1'><tr>");
            //    Response.Write("<td colspan='2' align='right'>TOTAL AMOUNT</td>");

            //    Response.Write("<td>=sum(C8:C" + Grand_Tot_End.ToString() + ")</td>");
            //    Response.Write("<td>=sum(D8:D" + Grand_Tot_End.ToString() + ")</td>");
            //    Response.Write("<td>=sum(E8:E" + Grand_Tot_End.ToString() + ")</td>");
            //    Response.Write("<td>=sum(F8:F" + Grand_Tot_End.ToString() + ")</td>");
            //    Response.Write("<td>=sum(G8:G" + Grand_Tot_End.ToString() + ")</td>");
            //    Response.Write("<td>=sum(H8:H" + Grand_Tot_End.ToString() + ")</td>");
            //    Response.Write("<td>=sum(I8:I" + Grand_Tot_End.ToString() + ")</td>");
            //    Response.Write("<td>=sum(J8:J" + Grand_Tot_End.ToString() + ")</td>");
            //    Response.Write("<td>=sum(K8:K" + Grand_Tot_End.ToString() + ")</td>");
            //    Response.Write("<td>=sum(L8:L" + Grand_Tot_End.ToString() + ")</td>");
            //    Response.Write("<td>=sum(M8:M" + Grand_Tot_End.ToString() + ")</td>");
            //    Response.Write("<td>=sum(N8:N" + Grand_Tot_End.ToString() + ")</td>");
            //    Response.Write("<td>=sum(O8:O" + Grand_Tot_End.ToString() + ")</td>");
            //    Response.Write("<td>=sum(P8:P" + Grand_Tot_End.ToString() + ")</td>");

            //    //Response.Write("<td>=sum(Q8:Q" + Grand_Tot_End.ToString() + ")</td>");

            //    Response.Write("</tr></table>");
            //}
            //Response.End();
            //Response.Clear();
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Downloaded Successfully');", true);
        }
    }


    protected void BtnESI_Report_Excel_Click(object sender, EventArgs e)
    {
        //All Header Details Get
        string CmpName = "";
        string Cmpaddress = "";
        string From_Month_DB = "";
        string Department_ID = "";
        string NetPay_Count = "";
        bool ErrFlag = false;
        string query = "";
        DataTable NetPay_DT = new DataTable();

        if (txtFrom_Month.SelectedValue == "" || txtFrom_Month.SelectedValue == "-Select-")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Select the Month Properly');", true);
            ErrFlag = true;
        }

        int YR = 0;
        if (!ErrFlag)
        {
            if (txtFrom_Month.SelectedItem.Text == "January")
            {
                YR = Convert.ToInt32(txtFinancial_Year.SelectedValue);
                YR = YR + 1;
            }
            else if (txtFrom_Month.SelectedItem.Text == "February")
            {
                YR = Convert.ToInt32(txtFinancial_Year.SelectedValue);
                YR = YR + 1;
            }
            else if (txtFrom_Month.SelectedItem.Text == "March")
            {
                YR = Convert.ToInt32(txtFinancial_Year.SelectedValue);
                YR = YR + 1;
            }
            else
            {
                YR = Convert.ToInt32(txtFinancial_Year.SelectedValue);
            }

            if (txtFrom_Month.SelectedValue != "0") { From_Month_DB = txtFrom_Month.SelectedItem.Text.ToString(); }

            int Fin_Year_DB = 0;
            string[] Fin_Year_Split = txtFinancial_Year.SelectedItem.Text.Split('-');
            Fin_Year_DB = Convert.ToInt32(Fin_Year_Split[0].ToString());

            string Str_ChkLeft = "";
            if (ChkLeft.Checked == true)
            {
                Str_ChkLeft = "1";
            }
            else { Str_ChkLeft = "0"; }

            string Prev_Month_FromDate = "";
            string Prev_Month_TODate = "";
            DataTable DT_Prev = new DataTable();
            query = "Select Distinct Convert(varchar(20),(DATEADD(mm,-1, FromDate)),103) as Prev_Month_From,Convert(varchar(20),(DATEADD(mm,-1, ToDate)),103) as Prev_Month_To from SalaryDetails";
            query = query + " where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' And Month='" + txtFrom_Month.SelectedItem.Text + "' And FinancialYear='" + txtFinancial_Year.SelectedValue + "'";
            DT_Prev = objdata.RptEmployeeMultipleDetails(query);
            if (DT_Prev.Rows.Count != 0)
            {
                Prev_Month_FromDate = DT_Prev.Rows[0]["Prev_Month_From"].ToString();
                Prev_Month_TODate = DT_Prev.Rows[0]["Prev_Month_To"].ToString();

                query = "Select * from (";
                query = query + " Select EmpDet.ExistingCode,EmpDet.ESINo,EmpDet.FirstName,SalDet.WorkedDays,SalDet.WH_Work_Days,AttnDet.Days,AttnDet.LWW_Days,SalDet.GrossEarnings,'' as DOR_Date from Employee_Mst EmpDet";
                query = query + " inner Join SalaryDetails SalDet on EmpDet.EmpNo=SalDet.EmpNo";
                query = query + " inner Join AttenanceDetails as AttnDet on EmpDet.EmpNo=AttnDet.EmpNo And SalDet.Month=AttnDet.Months And AttnDet.EmpNo=SalDet.EmpNo And AttnDet.FinancialYear=SalDet.FinancialYear";
                query = query + " where SalDet.Month='" + txtFrom_Month.SelectedItem.Text + "' AND SalDet.FinancialYear='" + txtFinancial_Year.SelectedValue + "' and EmpDet.CompCode='" + SessionCcode + "'";
                query = query + " And AttnDet.Months = '" + txtFrom_Month.SelectedItem.Text + "' AND AttnDet.FinancialYear = '" + txtFinancial_Year.SelectedValue + "' And EmpDet.LocCode='" + SessionLcode + "'";
                query = query + " And SalDet.Ccode='" + SessionCcode + "' And SalDet.Lcode='" + SessionLcode + "'";
                query = query + " And AttnDet.Ccode='" + SessionCcode + "' And AttnDet.Lcode='" + SessionLcode + "'";
                query = query + " and (EmpDet.Eligible_ESI='1')";
                //Activate Employee Check
                if (Str_ChkLeft == "1") { query = query + " and EmpDet.IsActive='No' and Month(convert(datetime,EmpDet.DOR,105))=Month(convert(datetime,'" + txtLeftDate.Text + "', 105)) And Year(convert(datetime,EmpDet.DOR,105))=Year(convert(datetime,'" + txtLeftDate.Text + "', 105))"; }
                else
                {
                    //if (Left_Date != "") { query = query + " and EmpDet.deactivedate > convert(datetime,'" + Left_Date + "', 105)"; }
                    if (txtLeftDate.Text.ToString() != "") { query = query + " and (convert(datetime,EmpDet.DOR,105) > convert(datetime,'" + txtLeftDate.Text + "', 105) Or EmpDet.IsActive='Yes')"; }
                }

                //Add Division Condition
                if (txtDivision.SelectedItem.Text != "" && txtDivision.SelectedItem.Text != "-Select-")
                {
                    query = query + " and EmpDet.Division='" + txtDivision.SelectedItem.Text + "'";
                }

                query = query + " Union All";
                query = query + " Select ExistingCode,ESINo,FirstName,'0' as WorkedDays,'0' as WH_Work_Days,'0' as Days,'0' as LWW_Days,'0' as GrossEarnings,DOR as DOR_Date from Employee_Mst";
                query = query + " where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Eligible_ESI='1' And IsActive='No'";
                query = query + " And Month(convert(datetime,DOR,105))=Month(convert(datetime,'" + Prev_Month_FromDate + "', 105)) ";
                query = query + " And Year(convert(datetime,DOR,105))=Year(convert(datetime,'" + Prev_Month_FromDate + "', 105))";

                query = query + " ) as P Order by ExistingCode asc";

                DataTable DT_PF = new DataTable();
                DT_PF = objdata.RptEmployeeMultipleDetails(query);
                if (DT_PF.Rows.Count != 0)
                {

                    //Excel Write
                    string attachment = "attachment; filename=ESI_Report.xls";
                    Response.ClearContent();
                    Response.AddHeader("content-disposition", attachment);
                    Response.ContentType = "application/ms-excel";
                    StringWriter stw = new StringWriter();
                    HtmlTextWriter htextw = new HtmlTextWriter(stw);

                    // Heading Add
                    Response.Write("<table border='1' style='font-weight: bold;'><tr>");
                    Response.Write("<td>EMP NO</td><td>IP Number</td><td>IP Name</td><td>No of Days for which wages paid/payable during the month</td><td>Total Monthly Wages</td>");
                    Response.Write("<td> Reason Code for Zero workings days(numeric only; provide 0 for all other reasons- Click on the link for reference)</td><td> Last Working Day</td>");
                    Response.Write("</tr></table>");


                    //Value Fill
                    Response.Write("<table border='1'>");
                    for (int i = 0; i < DT_PF.Rows.Count; i++)
                    {
                        Response.Write("<tr>");
                        Response.Write("<td>" + DT_PF.Rows[i]["ExistingCode"].ToString() + "</td>");
                        Response.Write("<td>" + DT_PF.Rows[i]["ESINo"].ToString() + "</td>");
                        Response.Write("<td>" + DT_PF.Rows[i]["FirstName"].ToString() + "</td>");
                        Response.Write("<td>" + DT_PF.Rows[i]["WorkedDays"].ToString() + "</td>");
                        Response.Write("<td>" + DT_PF.Rows[i]["GrossEarnings"].ToString() + "</td>");
                        Response.Write("<td></td>");
                        Response.Write("<td>" + DT_PF.Rows[i]["DOR_Date"].ToString() + "</td>");
                        Response.Write("</tr>");
                    }
                    Response.Write("</table>");

                    Response.End();
                    Response.Clear();

                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('No Record Found...');", true);
                }






                //ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Downloaded Successfully');", true);
            }
            else             
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('No Record Found...');", true);
            }
        }
    }
}
