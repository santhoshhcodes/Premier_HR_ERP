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
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html;
using iTextSharp.text.html.simpleparser;
using Altius.BusinessAccessLayer.BALDataAccess;

public partial class HR_Reports_HR_RptPayEmployeeDet : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();
    System.Globalization.CultureInfo culterInfo = new System.Globalization.CultureInfo("en-GB");
    string SessionAdmin;
    string Stafflabour;
    string SessionCcode;
    string SessionLcode;
    string SessionUserType;
    string Emp_ESI_Code;
    string SSQL;
    String CurrentYear1;
    static int CurrentYear;

    System.Web.UI.WebControls.DataGrid grid =
                            new System.Web.UI.WebControls.DataGrid();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            Response.Redirect("../Default.aspx");
            Response.Write("Your session expired");
        }
        SessionAdmin = Session["Isadmin"].ToString();
        SessionCcode = Session["Ccode"].ToString();
        SessionLcode = Session["Lcode"].ToString();
        SessionUserType = Session["Isadmin"].ToString();
        string ss = Session["UserId"].ToString();
        if (SessionAdmin == "1")
        {
            // PanelOnrole.Visible = true;
        }
        else
        {
            // PanelOnrole.Visible = false;
        }
        if (!IsPostBack)
        {
            // DropDwonCategory();
            alldropdownadd();
            //ESICode_load();
            Load_Division_Name();
            ddlcategory_SelectedIndexChanged(sender, e);
        }
        //lblComany.Text = SessionCcode + " - " + SessionLcode;
        //lblusername.Text = Session["Usernmdisplay"].ToString();


        //  IFUserType();
    }

    private void Load_Division_Name()
    {
        string query = "";
        DataTable DIV_DT = new DataTable();
        query = "Select '0' as Row_Num,'-Select-' as Division union All ";
        query = query + "Select '1' as Row_Num,Division from Division_Master";
        query = query + " where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        query = query + " Order by Row_Num,Division Asc";

        DIV_DT = objdata.RptEmployeeMultipleDetails(query);
        ddlDivision.DataSource = DIV_DT;
        ddlDivision.DataTextField = "Division";
        ddlDivision.DataValueField = "Division";
        ddlDivision.DataBind();
    }
    public void alldropdownadd()
    {

        //Year Add

        CurrentYear1 = DateTime.Now.Year.ToString();
        CurrentYear = Convert.ToUInt16(CurrentYear1.ToString());
        //if (DateTime.Now.Month >= 1 && DateTime.Now.Month <= 3)
        //{
        //    CurrentYear = CurrentYear - 1;
        //}
        ddlFromYear.Items.Add("-Select-");
        ddlToYear.Items.Add("-Select-");
        ddlMonth.Items.Add("-Select-");
        ddlSortBy.Items.Add("-Select-");
        for (int i = 0; i < 50; i++)
        {

            string tt = CurrentYear1;
            ddlFromYear.Items.Add(tt.ToString());
            ddlToYear.Items.Add(tt.ToString());
            CurrentYear = CurrentYear - 1;
            string cy = Convert.ToString(CurrentYear);
            CurrentYear1 = cy;
        }
        //int currentYear = Utility.GetFinancialYear;
        //DataTable DT_Yr = new DataTable();
        //DT_Yr = objdata.RptEmployeeMultipleDetails("SELECT YEAR(getdate()) as Current_Year");
        //int DB_Current_Year = Convert.ToInt32(DT_Yr.Rows[0][0].ToString());


        //for (int i = 1950; i <= DB_Current_Year; i++)
        //{
        //    ddlFromYear.Items.Add(i.ToString());
        //    ddlToYear.Items.Add(i.ToString());
        //    //currentYear = currentYear - 1;
        //}
        //Month Add
        System.Globalization.DateTimeFormatInfo mfi = new
        System.Globalization.DateTimeFormatInfo();
        string strMonthName = "";
        for (int i = 0; i <= 11; i++)
        {
            strMonthName = mfi.GetAbbreviatedMonthName(i + 1).ToString();
            ddlMonth.Items.Add(strMonthName);
        }

        //Qualification
        DataTable dtQuali = new DataTable();
        SSQL = "Select '-Select-' as Qualification  Union All  ";
        SSQL = SSQL + " Select Distinct (Qualification) from Employee_Mst where LocCode='" + SessionLcode + "'";
        dtQuali = objdata.RptEmployeeMultipleDetails(SSQL);
        ddlQualification.DataSource = dtQuali;
        ddlQualification.DataTextField = "Qualification";
        ddlQualification.DataValueField = "Qualification";
        ddlQualification.DataBind();

        //Designation
        DataTable dtDesign = new DataTable();

        //  SSQL = "Select '--Select-----' DesignName, 0 as DesignationNo union";
        SSQL = "Select '-Select-' as Designation, '0' as DesignationNo union All  ";
        SSQL = SSQL + " Select DesignName as Designation  ,1 as DesignationNo from Designation_Mst where CompCode='" + SessionCcode + "' And Loccode='" + SessionLcode + "'  Order by DesignationNo,Designation ASC";
        dtDesign = objdata.RptEmployeeMultipleDetails(SSQL);
        for (int i = 0; i <= dtDesign.Rows.Count - 1; i++)
        {
            dtDesign.Rows[i][1] = i;
        }
        ddlDesignation.DataSource = dtDesign;
        ddlDesignation.DataTextField = "Designation";
        ddlDesignation.DataValueField = "DesignationNo";
        ddlDesignation.DataBind();

        //Sortby Add
        ddlSortBy.Items.Add("Employee No");
        ddlSortBy.Items.Add("Employee Name");
        ddlSortBy.Items.Add("Machine No");
        ddlSortBy.Items.Add("Exisisting Code");
        ddlSortBy.Items.Add("Date of Joining");
        ddlSortBy.Items.Add("De-Activate Date");
        ddlSortBy.Items.Add("Date of Birth");
        ddlSortBy.Items.Add("Qualification");
        ddlSortBy.Items.Add("Department");
        ddlSortBy.Items.Add("Designation");
        ddlSortBy.Items.Add("Employee Type");


    }
    protected void ddlcategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataTable dtempty = new DataTable();
        ddlDept.DataSource = dtempty;
        ddlDept.DataBind();
        //griddept.DataSource = dtempty;
        //griddept.DataBind();
        if (ddlRptCategory.SelectedValue == "1")
        {
            Stafflabour = "S";
        }
        else if (ddlRptCategory.SelectedValue == "2")
        {
            Stafflabour = "L";
        }
        else
        {
            Stafflabour = "0";
        }
        DataTable dtDip = new DataTable();
        SSQL = "Select '0' as DeptCode,'-Select-' as DeptName union ";
        SSQL = SSQL + " Select DeptCode,DeptName  from Department_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        dtDip = objdata.RptEmployeeMultipleDetails(SSQL);
        if (dtDip.Rows.Count > 1)
        {
            ddlDept.DataSource = dtDip;
            ddlDept.DataTextField = "DeptName";
            ddlDept.DataValueField = "DeptCode";
            ddlDept.DataBind();
        }
        else
        {
            DataTable dt = new DataTable();
            ddlDept.DataSource = dtempty;
            ddlDept.DataBind();
        }
        //Employee Type
        DataTable dtemp = new DataTable();
        SSQL = "Select '0' as EmpTypeCd,'-Select-' as EmpType union ";
        SSQL = SSQL + " Select EmpTypeCd,EmpType from MstEmployeeType where EmpCategory='" + ddlRptCategory.SelectedValue + "' And Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
        if (SessionUserType == "2")
        {
            SSQL = SSQL + "  EmpType ='CIVIL' ";
        }
        dtemp = objdata.RptEmployeeMultipleDetails(SSQL);
        ddlEmpType.DataSource = dtemp;
        ddlEmpType.DataTextField = "EmpType";
        ddlEmpType.DataValueField = "EmpTypeCd";
        ddlEmpType.DataBind();

        //Clear All DropDown Box
        ddlDept.SelectedIndex = 0;
        ddlFromYear.SelectedIndex = 0;
        ddlToYear.SelectedIndex = 0;
        ddlMonth.SelectedIndex = 0;
        ddlQualification.SelectedIndex = 0;
        ddlDesignation.SelectedIndex = 0;
        ddlEmpType.SelectedIndex = 0;
        ddlSortBy.SelectedIndex = 0;
        //Result_Panel.Visible = false;
    }
    protected void btnBonusView_Click(object sender, EventArgs e)
    {
        bool ErrFlag = false;

        string Query_Val = "";


        if (ddlRptCategory.SelectedValue == "0")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select Employee Category');", true);
            ErrFlag = true;
        }


        if (ddlSortBy.SelectedIndex == 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select Sort By');", true);
            ErrFlag = true;
        }

        //if (ddlrptReport.SelectedIndex == 0)
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select Export Type');", true);
        //    ErrFlag = true;
        //}





        if (!ErrFlag)
        {
            btnClick_Click(sender, e);

            string attachment = "attachment; filename=DepartmentwiseEmployee.doc";
            Response.ClearContent();
            Response.AddHeader("content-disposition", attachment);
            Response.ContentType = "application/ms-excel";
            StringWriter stw = new StringWriter();
            HtmlTextWriter htextw = new HtmlTextWriter(stw);
            if (chkDeActive.Checked == true)
            {
                GridViewdeactiveded.RenderControl(htextw);
            }
            else
            {
                griddept.RenderControl(htextw);
            }
            Response.Write("<table><tr Font-Bold='true'><td colspan='13' align='center'>EMPLOYEE DETAILS</td></tr></table>");
            Response.Write(stw.ToString());
            Response.End();
        }
    }

    protected void btnBonusExcelView_Click(object sender, EventArgs e)
    {
        bool ErrFlag = false;

        string Query_Val = "";


        //if (ddlRptCategory.SelectedValue == "0")
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select Employee Category');", true);
        //    ErrFlag = true;
        //}
        //Sabapathy

        if (ddlSortBy.SelectedIndex == 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select Sort By');", true);
            ErrFlag = true;
        }

        //if (ddlrptReport.SelectedIndex == 0)
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select Export Type');", true);
        //     ErrFlag = true;
        //}

        if (!ErrFlag)
        {
            btnClick_Click(sender, e);

            string attachment = "attachment; filename=EmployeeDetailsReport_" + Convert.ToDateTime(DateTime.Now).ToString("mmss") + ".xls";
            Response.ClearContent();
            Response.AddHeader("content-disposition", attachment);
            Response.ContentType = "application/ms-excel";

            StringWriter stw = new StringWriter();
            HtmlTextWriter htextw = new HtmlTextWriter(stw);

            if (chkDeActive.Checked == true)
            {
                GridViewdeactiveded.RenderControl(htextw);
            }
            else
            {

                griddept.RenderControl(htextw);
            }
            //Response.Write("<table><tr Font-Bold='true'><td colspan='107' align='center'>PREMIER LIMITED</td></tr></table>");
            Response.Write("<table>");
            Response.Write("<tr Font-Bold='true' align='center'>");
            Response.Write("<td colspan='107'>");
            Response.Write("<a style=\"font-weight:bold\">PREMIER LIMITED - " + SessionLcode.ToString() + "</a>");
            Response.Write("</td>");
            Response.Write("</tr>");
            Response.Write("<tr Font-Bold='true' align='center'>");
            Response.Write("<td colspan='107'>");
            Response.Write("<a style=\"font-weight:bold\">EMPLOYEE PROFILE DETAILS</a>");
            Response.Write("</td>");
            Response.Write("</tr>");
            Response.Write("</table>");
            Response.Write(stw.ToString());

            Response.End();
        }
    }
    protected void btnBank_Click(object sender, EventArgs e)
    {
        bool ErrFlag = false;

        string Query_Val = "";


        if (ddlFromYear.SelectedValue == "-Select-")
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

        if (ddlSortBy.SelectedIndex == 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select Sort By');", true);
            ErrFlag = true;
        }

        if (!ErrFlag)
        {
            SSQL = "select EM.MachineID,EM.FirstName,EM.BankName,EM.IFSC_Code,EM.AccountNo,SD.NetPay[Payable],''[Payable]";
            SSQL = SSQL + " from Employee_Mst EM inner Join SalaryDetails SD on EM.CompCode=SD.Ccode and EM.LocCode=SD.Lcode and EM.MachineID=SD.EmpNo";
            SSQL = SSQL + " where EM.IsActive='Yes' and Month='" + ddlMonth.SelectedItem.Text + "' and Year='" + ddlFromYear.SelectedItem.Text + "'";
            SSQL = SSQL + " and EM.CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and SD.Ccode='" + SessionCcode + "' and SD.Lcode='" + SessionLcode + "'";
            if (ddlRptCategory.SelectedItem.Text == "-Select-")
            {
                SSQL = SSQL + " and CatName='" + ddlRptCategory.SelectedItem.Text + "'";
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

    protected void btnBonusPDFView_Click(object sender, EventArgs e)
    {
        bool ErrFlag = false;

        string Query_Val = "";


        if (ddlRptCategory.SelectedValue == "0")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select Employee Category');", true);
            ErrFlag = true;
        }
        //Sabapathy

        if (ddlSortBy.SelectedIndex == 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select Sort By');", true);
            ErrFlag = true;
        }

        //if (ddlrptReport.SelectedIndex == 0)
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select Export Type');", true);
        //     ErrFlag = true;
        //}






        if (!ErrFlag)
        {
            btnClick_Click(sender, e);

            string attachment = "attachment; filename=DepartmentwiseEmployee.pdf";
            Response.ClearContent();
            Response.AddHeader("content-disposition", attachment);
            Response.ContentType = "application/pdf";
            StringWriter stw = new StringWriter();

            HtmlTextWriter htextw = new HtmlTextWriter(stw);
            if (chkDeActive.Checked == true)
            {
                GridViewdeactiveded.RenderControl(htextw);
            }
            else
            {
                griddept.RenderControl(htextw);
            }
            Document document = new Document(PageSize.A4, 10f, 10f, 10f, 10f);


            PdfWriter.GetInstance(document, Response.OutputStream);
            document.Open();
            StringReader str = new StringReader(stw.ToString());
            HTMLWorker htmlworker = new HTMLWorker(document);
            htmlworker.Parse(str);
            document.Close();
            Response.Write(document);
            Response.End();
        }
    }
    protected void btnconfirmation_Click(object sender, EventArgs e)
    {
        bool ErrFlag = false;

        string Query_Val = "";
        decimal Month_Total_days = 0;
        string Month_Last = "";
        string Year_Last = "0";
        string Temp_Years = "";
        string[] Years;
        string FromDate = "";
        string ToDate = "";


        if (ddlFromYear.SelectedValue == "----Select----")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select From Year');", true);
            ErrFlag = true;
        }

        if (ddlMonth.SelectedItem.Text == "-Select-")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select Month');", true);
            ErrFlag = true;
        }
        //Month to Dates
        if (ddlMonth.SelectedValue != "-Select-")
        {
            if (ddlFromYear.SelectedValue != "----Select----")
            {
                Temp_Years = ddlFromYear.SelectedValue;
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
                    int yrs = (Convert.ToInt32(Temp_Years) + 1);
                    if ((yrs % 4) == 0)
                    {
                        Month_Total_days = 29;
                    }
                    else
                    {
                        Month_Total_days = 28;
                    }
                }
                switch (ddlMonth.SelectedValue)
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

                FromDate.ToString();
                ToDate.ToString();

            }
            else
            {
                FromDate = "";
                ToDate = "";
            }

        }
        if (!ErrFlag)
        {
            SSQL = "select EM.MachineID,EM.FirstName,EM.Gender,EM.DeptName,EM.Designation,FORMAT(convert(date,DOJ,103),'dd/MM/yyyy') [Date of Joining]";
            SSQL = SSQL + " from Employee_Mst EM inner join Employee_Confirm_Details EC on EM.CompCode = EC.Ccode and EM.LocCode=EC.Lcode";
            SSQL = SSQL + " and EM.EmpNo!=EC.MachineID where EM.IsActive='Yes' and EM.CompCode='" + SessionCcode + "'and EM.LocCode='" + SessionLcode + "'";
            if (ddlRptCategory.SelectedItem.Text != "-Select-")
            {
                SSQL = SSQL + " and CatName='" + ddlRptCategory.SelectedItem.Text + "'";
            }
            SSQL = SSQL + " and convert(date,EM.DOJ,103) >= DATEADD(DD,-180,CONVERT(date,'" + FromDate + "',103))";
            SSQL = SSQL + " and convert(date,EM.DOJ,103) <= DATEADD(DD,-180,CONVERT(date,'" + ToDate + "',103))";
            SSQL = SSQL + " Order by cast(EM.MachineID as int) ASC";

            DataTable dt = objdata.RptEmployeeMultipleDetails(SSQL);

            if (dt.Rows.Count > 0)
            {
                griddept.DataSource = dt;
                griddept.DataBind();

                string attachment = "attachment; filename=Employee_Confirmation_Report.xls";
                Response.ClearContent();
                Response.AddHeader("content-disposition", attachment);
                Response.ContentType = "application/ms-excel";

                StringWriter stw = new StringWriter();
                HtmlTextWriter htextw = new HtmlTextWriter(stw);

                griddept.RenderControl(htextw);


                Response.Write("<table><tr Font-Bold='true'><td colspan='6' align='center'>PREMIER LIMITED</td></tr></table>");
                Response.Write("<table><tr Font-Bold='true'><td colspan='6' align='center'>" + SessionCcode + "-" + SessionLcode + "</td></tr></table>");
                Response.Write("<table><tr Font-Bold='true'><td colspan='6' align='center'>EMPLOYEE CONFIRMATION DETAILS</td></tr></table>");

                Response.Write(stw.ToString());

                Response.End();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('No More Records..');", true);
            }
        }
    }


    protected void btnClick_Click(object sender, EventArgs e)
    {
        bool ErrFlag = false;
        string Query_Val = "";
        string Category = "0";
        string DOBandDOJ = "";
        string SortFieldName = "";
        string tbl_From_Year = "";
        string tbl_To_Year = "";
        int tbl_Month = 0;
        try
        {
            //if (ddlRptCategory.SelectedValue == "0")
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select Employee Category');", true);
            //    //System.Windows.Forms.MessageBox.Show("Select Employee Category", "Altius InfoSystems", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
            //    ErrFlag = true;
            //}
            //Sabapathy

            if (ddlSortBy.SelectedIndex == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select Sort By');", true);
                //System.Windows.Forms.MessageBox.Show("Select Employee Category", "Altius InfoSystems", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                ErrFlag = true;
            }
            if (!ErrFlag)
            {
                //Category
                if (ddlRptCategory.SelectedValue == "1") { Category = "STAFF"; }
                if (ddlRptCategory.SelectedValue == "2") { Category = "WORKER"; }

                ////DateTime currentdate = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy"));
                ////string tdate = currentdate.ToString("dd/MM/yyyy");
                ////ED.MachineID,ED.Division,ED.SubCatName,,ED.EmpLevel
                //Query_Val = "";
                //Query_Val = "Select ED.ExistingCode,ED.FirstName,ED.LastName";
                //SSQL = SSQL + " ,convert(varchar,ED.BirthDate,106) as DOB, ";
                //SSQL = SSQL + "  DATEDIFF(YY, ED.BirthDate, GETDATE()) -  CASE WHEN RIGHT(CONVERT(varchar, GETDATE(), 12), 4) >= ";
                //SSQL = SSQL + "  RIGHT(CONVERT(varchar, ED.BirthDate, 12), 4) THEN 0 ELSE 1 END AS Age, ";

                ////SSQL = SSQL + " (case when ED.IsActive = 'Yes' then (convert(varchar(3),DATEDIFF(MONTH, ED.BirthDate,'" + tdate + "')/12) + '.' + convert(varchar(2),DATEDIFF(MONTH, ED.BirthDate, '" + tdate + "') % 12))";
                ////SSQL = SSQL + " else (convert(varchar(3),DATEDIFF(MONTH, ED.BirthDate, '" + tdate + "')/12) + '.' + convert(varchar(2),DATEDIFF(MONTH, ED.BirthDate, '" + tdate + "') % 12)) end";
                ////SSQL = SSQL + " ) as Age,";


                //SSQL = SSQL + "ED.Gender,convert(varchar,ED.DOJ,106) as DOJ,";
                //SSQL = SSQL + "convert(varchar(3),DATEDIFF(MONTH, ED.DOJ, GETDATE())/12) + '.' + convert(varchar(2),DATEDIFF(MONTH, ED.DOJ, GETDATE()) % 12) AS Current_Experience,";
                //SSQL = SSQL + "'' as Previous_Experience,'' as Total_Experience,";
                //SSQL = SSQL + "ED.DeptName,ED.Designation";
                //SSQL = SSQL + ",ED.Qualification,ED.EmployeeMobile,ED.OTEligible,ED.Wages";
                //SSQL = SSQL + ",Case isnull(ED.Eligible_PF,1) When  1 then 'Yes' When  2 then 'No' end as Eligible_PF";
                //SSQL = SSQL + ",ED.PFNo,convert(varchar,ED.PFDOJ,106) as PFDOJ,Case isnull(ED.Eligible_ESI,1) When  1 then 'Yes' When  2 then 'No' end as Eligible_ESI,ED.ESINo,convert(varchar,ED.ESIDOJ,106) as ESIDOJ";
                //SSQL = SSQL + ",ED.UAN,ED.PF_Code,ED.ESICode,ED.RoomNo,ED.Vehicles_Type as Vehicle_Type,ED.BusRoute,ED.BusNo";
                //SSQL = SSQL + ",convert(varchar,ED.DOR,106) as Deactivedate,ED.Reason,ED.WeekOff,ED.FormIObtained";
                //SSQL = SSQL + ",Case isnull(ED.Salary_Through,1) When  1 then 'Cash' When  2 then 'Bank' Else '' End as Salarythrough";
                //SSQL = SSQL + ",ED.BankName,ED.IFSC_Code,ED.BranchCode,ED.AccountNo";
                //SSQL = SSQL + ",ED.BaseSalary,ED.Alllowance2 as Allowance,ED.VPF,ED.MaritalStatus,ED.Nationality,ED.Religion,ED.Height,ED.Weight,ED.Community";
                ////SSQL = SSQL + ",ED.Handicapped,ED.Handicapped_Reason,ED.BloodGroup,ED.RecuritmentThro,ED.RecuriterName";
                ////SSQL = SSQL + ",ED.RecuritmentUnit,ED.RecutersMob,ED.ExistingEmpNo,ED.ExistingEmpName,ED.ReferalType,ED.AgentName";
                ////SSQL = SSQL + ",ED.RefParentsName,ED.RefParentsMobile";
                ////SSQL = SSQL + ",ED.CommAmount as CommAmt,ED.LeaveFrom,ED.LeaveTo,ED.Festival1,ED.Days1,ED.LeaveFrom2,ED.LeaveTo2,ED.Festival2,ED.Days2";
                ////SSQL = SSQL + ",ED.Certificate,ED.Nominee,ED.NomineeRelation,ED.FamilyDetails as FatherName,ED.ParentsPhone";
                ////SSQL = SSQL + ",ED.MotnerName as MotherName,ED.parentsMobile as ParentsMobile,ED.GuardianName,ED.GuardianMobile";
                //SSQL = SSQL + ",ED.Address1,ED.Taluk_Perm,ED.Permanent_Dist,ED.StateName,ED.OtherState,ED.SubSection_Name as [Sub Section]";
                ////SSQL = SSQL + ",ED.Taluk_Present,ED.Present_Dist,ED.Address2";
                ////SSQL = SSQL + ",ED.IDMark1,ED.IDMark2";
                ////SSQL = SSQL + ",'' as Adhar_Card ,''as Voter_Card,'' as Ration_Card,'' as Pan_Card,'' as Driving_Licence,'' as Smart_Card ";
                ////SSQL = SSQL + ",'' as Bank_Pass_Book,'' as Passport ,Grade ";
                ////SSQL = SSQL + ",VehicleNo,Report_Person_Name as [Reporting Person],ResignDate as [Resignation Date],SubSection_Name as [Sub Section]";
                //SSQL = SSQL + " From Employee_Mst ED ";
                //SSQL = SSQL + " Inner join MstEmployeeType ME on ED.Wages=ME.EmpType and ED.CompCode=ME.Ccode and ED.LocCode=ME.Lcode ";


                SSQL = " Select ED.ShiftType,ED.TypeName,ED.EmpNo,ED.ExistingCode,ED.MachineID,ED.Division AS Plant,ED.Wages,ED.SubSection_Name,ED.CatName, ";
                SSQL = SSQL + " ED.SubCatName,ED.EmpLevel,ED.Grade,ED.DeptCode,ED.DeptName AS Sub_Department,ED.Cost_Centre,ED.Business_Unit,ED.Profit_Centre,ED.Designation,ED.WeekOff,ED.AgentName,ED.Title,ED.FirstName,";
                SSQL = SSQL + " ED.EmployeeMobile,ED.Gender,ED.BirthDate,ED.Age,ED.Qualification,ED.MaritalStatus,ED.Nationality,ED.Address1,ED.Address2,";
                SSQL = SSQL + " ED.Permanent_Dist,ED.Present_Dist,ED.StateName,ED.OtherState,ED.DOJ,ED.Emp_Permn_Date,ED.DOR,ED.UAN,";
                SSQL = SSQL + " Case When ED.Eligible_PF = '1' Then 'Yes' When ED.Eligible_PF='0' Then 'No' Else '' End [Eligible_PF],ED.PFNo,ED.PFNo_New,";
                SSQL = SSQL + " ED.PFDOJ,ED.PF_Code,ED.PFTrust,";
                SSQL = SSQL + " Case When ED.Eligible_ESI = '1' Then 'Yes' When ED.Eligible_ESI='0' Then 'No' Else '' End [Eligible_ESI],";
                SSQL = SSQL + " ED.ESINo,ED.ESICode,ED.ESIDOJ,ED.Inssurance_Elgbl,ED.Inssurance_Join_Date,ED.OTEligible,ED.Account_Holder_Name,ED.BankName,";
                SSQL = SSQL + " ED.BranchCode,ED.IFSC_Code,ED.AccountNo,ED.Adhar_No,ED.Voter_ID,ED.DL_No,ED.Passport_No,ED.Ration_Card,ED.PanCard,ED.Smart_Card,";
                SSQL = SSQL + " ED.Other_Card_No,ED.Nominee,ED.NomineeRelation,ED.MotnerName,ED.GuardianName,ED.GuardianMobile,ED.BloodGroup,ED.Handicapped,";
                SSQL = SSQL + " ED.Height,ED.Weight,ED.Religion,ED.Refrence,ED.Handicapped_Reason,ED.Reason,";
                SSQL = SSQL + " Case When ED.Adolescent='1' Then 'Yes' when ED.Adolescent='0' Then 'No' Else '' End [Adolescent],ED.Adolescent_Status,";
                SSQL = SSQL + " ED.Adolescent_Completed,ED.Adolescent_Comple_Date,ED.Vehicles_Type,ED.LevelName,ED.WorkingType,ED.RecuritmentUnit,";
                SSQL = SSQL + " ED.RecuriterName,ED.ExistingEmpNo,ED.ExistingEmpName,ED.WorkingUnit,ED.RefParentsName,ED.RefParentsMobile,ED.LeaveFrom,";
                SSQL = SSQL + " ED.LeaveTo,ED.EmpLevel_Reason,ED.ReferalType,ED.Community,ED.Dayscholar_Vehicle,ED.Description,ED.Mail_ID,";
                SSQL = SSQL + " ED.Recruitment_Remarks,ED.VehicleNo,ED.Report_Person_ID,ED.Report_Person_Name,ED.ResignDate,ED.Pensionscheme,ED.PeofeessionalTax,";
                SSQL = SSQL + " isnull(Convert(varchar(3),DATEDIFF(MONTH, ED.DOJ, GETDATE())/12) + '.' + convert(varchar(2),DATEDIFF(MONTH, ED.DOJ, GETDATE()) % 12),0) [Current_Experience],";
                SSQL = SSQL + " ''[Previous_Experience],''[Total_Experience] From Employee_Mst ED ";
                SSQL = SSQL + " Inner join MstEmployeeType ME on ED.Wages=ME.EmpType and ED.CompCode=ME.Ccode and ED.LocCode=ME.Lcode ";
                SSQL = SSQL + " Where ED.CompCode='" + SessionCcode + "' and ED.LocCode='" + SessionLcode + "'";

                if (SessionUserType == "2")
                {
                    SSQL = SSQL + " And ME.EmpTypeCd !='5' and ED.Eligible_PF='1'";
                }
                if (ddlRptCategory.SelectedValue != "0")
                {
                    SSQL = SSQL + " And ED.CatName = '" + Category + "'";
                }

                if (rbtngender.SelectedIndex == 1) { SSQL = SSQL + " And ED.Gender='Male'"; }
                if (rbtngender.SelectedIndex == 2) { SSQL = SSQL + " And ED.Gender='Female'"; }
                if (ddlDept.SelectedIndex != 0) { SSQL = SSQL + " And ED.DeptName = '" + ddlDept.SelectedItem.Text.ToString() + "'"; }

                tbl_From_Year = ddlFromYear.SelectedItem.Text.ToString();
                tbl_To_Year = ddlToYear.SelectedItem.Text.ToString();
                tbl_Month = ddlMonth.SelectedIndex;

                if (RdbDOJDOB.SelectedIndex == 0) { DOBandDOJ = "ED.DOJ"; }
                if (RdbDOJDOB.SelectedIndex == 1) { DOBandDOJ = "ED.BirthDate"; }

                if (DOBandDOJ != "")
                {
                    if (ddlFromYear.SelectedIndex != 0 && ddlToYear.SelectedIndex != 0) { SSQL = SSQL + " And Year(" + DOBandDOJ + ") >= '" + tbl_From_Year + "' And Year(" + DOBandDOJ + ") <= '" + tbl_To_Year + "'"; }
                    if (ddlFromYear.SelectedIndex != 0 && ddlMonth.SelectedIndex != 0) { SSQL = SSQL + " And Year(" + DOBandDOJ + ") = '" + tbl_From_Year + "' And Month(" + DOBandDOJ + ") = '" + tbl_Month + "'"; }
                    if (ddlFromYear.SelectedIndex != 0 && ddlMonth.SelectedIndex == 0 && ddlToYear.SelectedIndex == 0) { SSQL = SSQL + " And Year(" + DOBandDOJ + ") = '" + tbl_From_Year + "'"; }
                    if (ddlFromYear.SelectedIndex == 0 && ddlMonth.SelectedIndex != 0 && ddlToYear.SelectedIndex == 0) { SSQL = SSQL + " And Month(" + DOBandDOJ + ") = '" + tbl_Month + "'"; }
                }
                if (ddlQualification.SelectedIndex != 0) { SSQL = SSQL + " and ED.Qualification = '" + ddlQualification.SelectedItem.Text.ToString() + "'"; }
                if (ddlDesignation.SelectedIndex != 0) { SSQL = SSQL + " and ED.Designation = '" + ddlDesignation.SelectedItem.Text.ToString() + "'"; }
                if (ddlEmpType.SelectedIndex != 0) { SSQL = SSQL + " and ME.EmpType = '" + ddlEmpType.SelectedItem.Text.ToString() + "'"; }
                if (chkDeActive.Checked == false) { SSQL = SSQL + " and ED.IsActive = 'Yes'"; }
                if (chkDeActive.Checked == true) { SSQL = SSQL + " and ED.IsActive = 'No'"; }

                if (ddlDivision.Text.ToString() != "" && ddlDivision.Text.ToString() != "-Select-")
                {
                    SSQL = SSQL + " and ED.Division='" + ddlDivision.Text.ToString() + "'";
                }

                //Deactive Date Check
                if (chkDeActive.Checked == true)
                {
                    string Deactive_From_date = txtDeActFrom.Text.ToString();
                    string Deactive_To_Date = txtDeActTo.Text.ToString();
                    DateTime Deactive_From_Date_DB_Format;
                    DateTime Deactive_To_Date_DB_Format;

                    if (Deactive_From_date.ToString() != "" && Deactive_To_Date.ToString() != "")
                    {
                        SSQL = SSQL + " And convert(Datetime,ED.DOR,103) >= convert(datetime, '" + Deactive_From_date + "', 103)";
                        SSQL = SSQL + " And convert(Datetime,ED.DOR,103) <= convert(datetime, '" + Deactive_To_Date + "', 103)";
                    }
                }

                //Set Order by
                SortFieldName = "";
                if (ddlSortBy.SelectedValue == "Employee No") { SortFieldName = "ED.EmpNo"; }
                if (ddlSortBy.SelectedValue == "Employee Name") { SortFieldName = "ED.FirstName"; }
                if (ddlSortBy.SelectedValue == "Machine No") { SortFieldName = "ED.MachineID"; }
                if (ddlSortBy.SelectedValue == "Exisisting Code") { SortFieldName = "ED.ExistingCode"; }
                if (ddlSortBy.SelectedValue == "Date of Joining") { SortFieldName = "ED.DOJ"; }
                if (ddlSortBy.SelectedValue == "De-Activate Date") { SortFieldName = "ED.DOR"; }
                if (ddlSortBy.SelectedValue == "Date of Birth") { SortFieldName = "ED.BirthDate"; }
                if (ddlSortBy.SelectedValue == "Qualification") { SortFieldName = "ED.Qualification"; }
                if (ddlSortBy.SelectedValue == "Department") { SortFieldName = "ED.DeptCode"; }
                if (ddlSortBy.SelectedValue == "Designation") { SortFieldName = "ED.Designation"; }
                if (ddlSortBy.SelectedValue == "Employee Type") { SortFieldName = "ME.EmpType"; }


                if (SortFieldName != "") { SSQL = SSQL + " Order by " + SortFieldName + " Asc"; }

                DataTable dt = new DataTable();
                DataTable dt1 = new DataTable();
                DataTable dt2 = new DataTable();

                dt = objdata.RptEmployeeMultipleDetails(SSQL);

                string doctype = "";

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    SSQL = "Select Distinct DocType  from Employee_Doc_Mst ";

                    dt1 = objdata.RptEmployeeMultipleDetails(SSQL);

                    for (int iRow = 0; iRow < dt1.Rows.Count; iRow++)
                    {
                        string Total_Experience = "0";
                        string Current_Experience = dt.Rows[i]["Current_Experience"].ToString();
                        string Previous_Experience = "0";

                        DataTable DT_Pr_E = new DataTable();

                        SSQL = "Select isnull(Sum(Cast(WorkingYear as decimal(18,2))),0) as Prev_Exp from Employee_ExpDet_Mst ";
                        SSQL = SSQL + " Where ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' ";
                        SSQL = SSQL + " And Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' ";

                        DT_Pr_E = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_Pr_E.Rows.Count != 0)
                        {
                            dt.Rows[i]["Previous_Experience"] = DT_Pr_E.Rows[0]["Prev_Exp"].ToString();
                            Previous_Experience = DT_Pr_E.Rows[0]["Prev_Exp"].ToString();
                        }

                        Total_Experience = (Convert.ToDecimal(Current_Experience) + Convert.ToDecimal(Previous_Experience)).ToString();
                        dt.Rows[i]["Total_Experience"] = Total_Experience;
                        doctype = dt1.Rows[iRow]["DocType"].ToString();

                        SSQL = "Select * from Employee_Doc_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'  ";
                        SSQL = SSQL + " and DocType='" + doctype + "' and ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' ";

                        dt2 = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (dt2.Rows.Count != 0)
                        {
                            //if (doctype == "Adhar Card")
                            //{
                            //    dt.Rows[i]["Adhar_Card"] = dt2.Rows[0]["DocNo"].ToString();
                            //}
                            //if (doctype == "Voter Card")
                            //{
                            //    dt.Rows[i]["Voter_Card"] = dt2.Rows[0]["DocNo"].ToString();
                            //}
                            //if (doctype == "Ration Card")
                            //{
                            //    dt.Rows[i]["Ration_Card"] = dt2.Rows[0]["DocNo"].ToString();
                            //}
                            //if (doctype == "Pan Card")
                            //{
                            //    dt.Rows[i]["Pan_Card"] = dt2.Rows[0]["DocNo"].ToString();
                            //}
                            //if (doctype == "Driving Licence")
                            //{
                            //    dt.Rows[i]["Driving_Licence"] = dt2.Rows[0]["DocNo"].ToString();
                            //}
                            //if (doctype == "Smart Card")
                            //{
                            //    dt.Rows[i]["Smart_Card"] = dt2.Rows[0]["DocNo"].ToString();
                            //}
                            //if (doctype == "Bank Pass Book")
                            //{
                            //    dt.Rows[i]["Bank_Pass_Book"] = dt2.Rows[0]["DocNo"].ToString();
                            //}
                            //if (doctype == "Passport")
                            //{
                            //    dt.Rows[i]["Passport"] = dt2.Rows[0]["DocNo"].ToString();
                            //}
                        }

                    }
                }
                griddept.DataSource = dt;
                griddept.DataBind();
                GridViewdeactiveded.DataSource = dt;
                GridViewdeactiveded.DataBind();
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

    protected void Btnexperience_Click(object sender, EventArgs e)
    {
        string Emp_Category = "";
        string Department = "";
        string Employee_Type = "";

        if (ddlRptCategory.SelectedIndex != 0)
        {
            Emp_Category = ddlRptCategory.SelectedItem.Text.ToString();
        }

        if (ddlDept.SelectedIndex != 0)
        {
            Department = ddlDept.SelectedItem.Text.ToString();
        }

        if (ddlEmpType.SelectedIndex != 0)
        {
            Employee_Type = ddlEmpType.SelectedItem.Text.ToString();
        }

        ResponseHelper.Redirect("HR_RptEmp_Exp_Report.aspx?Cate=" + Emp_Category + "&Dept=" + Department + "&Emp_Type=" + Employee_Type, "_blank", "");
    }



    protected void btnDeactiveList_Click(object sender, EventArgs e)
    {
        bool ErrFlag = false;
        string Category = "0";
        string DOBandDOJ = "";
        string SortFieldName = "";
        string tbl_From_Year = "";
        string tbl_To_Year = "";
        int tbl_Month = 0;
        try
        {

            if (ddlSortBy.SelectedIndex == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select Sort By');", true);
                ErrFlag = true;
            }

            if (!ErrFlag)
            {
                //Category
                if (ddlRptCategory.SelectedValue == "1") { Category = "STAFF"; }
                if (ddlRptCategory.SelectedValue == "2") { Category = "WORKER"; }

                SSQL = " Select EmpNo,CatName,ExistingCode,oldEmpno,FirstName,Format(Convert(Date,DOJ,103),'dd/MM/yyyy')[Date_of_Joining],";
                SSQL = SSQL + " Case When DOR='' then '' Else Format(Convert(Date,DOR,103),'dd/MM/yyyy') End[Date_of_Releaving],";
                SSQL = SSQL + " YEAR(Convert(date,DOR,105))[Year],DeptName,Designation,EmpLevel,'0.0'[Closing_CH],'0.0'[Closing_CL],";
                SSQL = SSQL + " '0.0'[Closing_EL],'0.0'[Closing_ALW] from Employee_Mst ED ";
                SSQL = SSQL + " Inner join MstEmployeeType ME on ED.Wages=ME.EmpType and ED.CompCode=ME.Ccode and ED.LocCode=ME.Lcode";
                SSQL = SSQL + " Where LocCode='" + SessionLcode + "' and IsActive='No' ";

                //SSQL = SSQL + " And EmpNo='11000132'";

                if (SessionUserType == "2")
                {
                    SSQL = SSQL + " And ME.EmpTypeCd !='5' and ED.Eligible_PF='1'";
                }
                if (ddlRptCategory.SelectedValue != "0")
                {
                    SSQL = SSQL + " And ED.CatName = '" + Category + "'";
                }

                if (rbtngender.SelectedIndex == 1) { SSQL = SSQL + " And ED.Gender='Male'"; }
                if (rbtngender.SelectedIndex == 2) { SSQL = SSQL + " And ED.Gender='Female'"; }
                if (ddlDept.SelectedIndex != 0) { SSQL = SSQL + " And ED.DeptName = '" + ddlDept.SelectedItem.Text.ToString() + "'"; }

                tbl_From_Year = ddlFromYear.SelectedItem.Text.ToString();
                tbl_To_Year = ddlToYear.SelectedItem.Text.ToString();
                tbl_Month = ddlMonth.SelectedIndex;

                if (RdbDOJDOB.SelectedIndex == 0) { DOBandDOJ = "ED.DOJ"; }
                if (RdbDOJDOB.SelectedIndex == 1) { DOBandDOJ = "ED.BirthDate"; }

                if (DOBandDOJ != "")
                {
                    if (ddlFromYear.SelectedIndex != 0 && ddlToYear.SelectedIndex != 0) { SSQL = SSQL + " And Year(" + DOBandDOJ + ") >= '" + tbl_From_Year + "' And Year(" + DOBandDOJ + ") <= '" + tbl_To_Year + "'"; }
                    if (ddlFromYear.SelectedIndex != 0 && ddlMonth.SelectedIndex != 0) { SSQL = SSQL + " And Year(" + DOBandDOJ + ") = '" + tbl_From_Year + "' And Month(" + DOBandDOJ + ") = '" + tbl_Month + "'"; }
                    if (ddlFromYear.SelectedIndex != 0 && ddlMonth.SelectedIndex == 0 && ddlToYear.SelectedIndex == 0) { SSQL = SSQL + " And Year(" + DOBandDOJ + ") = '" + tbl_From_Year + "'"; }
                    if (ddlFromYear.SelectedIndex == 0 && ddlMonth.SelectedIndex != 0 && ddlToYear.SelectedIndex == 0) { SSQL = SSQL + " And Month(" + DOBandDOJ + ") = '" + tbl_Month + "'"; }
                }
                if (ddlQualification.SelectedIndex != 0) { SSQL = SSQL + " and ED.Qualification = '" + ddlQualification.SelectedItem.Text.ToString() + "'"; }
                if (ddlDesignation.SelectedIndex != 0) { SSQL = SSQL + " and ED.Designation = '" + ddlDesignation.SelectedItem.Text.ToString() + "'"; }
                if (ddlEmpType.SelectedIndex != 0) { SSQL = SSQL + " and ME.EmpType = '" + ddlEmpType.SelectedItem.Text.ToString() + "'"; }
                //if (chkDeActive.Checked == false) { SSQL = SSQL + " and ED.IsActive = 'Yes'"; }
                //if (chkDeActive.Checked == true) { SSQL = SSQL + " and ED.IsActive = 'No'"; }

                if (ddlDivision.Text.ToString() != "" && ddlDivision.Text.ToString() != "-Select-")
                {
                    SSQL = SSQL + " and ED.Division='" + ddlDivision.Text.ToString() + "'";
                }


                string Deactive_From_date = txtDeActFrom.Text.ToString();
                string Deactive_To_Date = txtDeActTo.Text.ToString();

                if (Deactive_From_date.ToString() != "" && Deactive_To_Date.ToString() != "")
                {
                    SSQL = SSQL + " And convert(Datetime,ED.DOR,103) >= convert(datetime, '" + Deactive_From_date + "', 103)";
                    SSQL = SSQL + " And convert(Datetime,ED.DOR,103) <= convert(datetime, '" + Deactive_To_Date + "', 103)";
                }


                //Set Order by
                SortFieldName = "";
                if (ddlSortBy.SelectedValue == "Employee No") { SortFieldName = "ED.EmpNo"; }
                if (ddlSortBy.SelectedValue == "Employee Name") { SortFieldName = "ED.FirstName"; }
                if (ddlSortBy.SelectedValue == "Machine No") { SortFieldName = "ED.MachineID"; }
                if (ddlSortBy.SelectedValue == "Exisisting Code") { SortFieldName = "ED.ExistingCode"; }
                if (ddlSortBy.SelectedValue == "Date of Joining") { SortFieldName = "ED.DOJ"; }
                if (ddlSortBy.SelectedValue == "De-Activate Date") { SortFieldName = "ED.DOR"; }
                if (ddlSortBy.SelectedValue == "Date of Birth") { SortFieldName = "ED.BirthDate"; }
                if (ddlSortBy.SelectedValue == "Qualification") { SortFieldName = "ED.Qualification"; }
                if (ddlSortBy.SelectedValue == "Department") { SortFieldName = "ED.DeptCode"; }
                if (ddlSortBy.SelectedValue == "Designation") { SortFieldName = "ED.Designation"; }
                if (ddlSortBy.SelectedValue == "Employee Type") { SortFieldName = "ME.EmpType"; }

                if (SortFieldName != "") { SSQL = SSQL + " Order by " + SortFieldName + " Asc"; }

                DataTable dt = new DataTable();
                DataTable dt1 = new DataTable();
                DataTable dt2 = new DataTable();

                dt = objdata.RptEmployeeMultipleDetails(SSQL);

                string doctype = "";
                 
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataTable DT_Bal = new DataTable();

                        string Year = dt.Rows[i]["Year"].ToString();
                        string EmpNo = dt.Rows[i]["EmpNo"].ToString();
                        string CCode = SessionCcode;
                        string LCode = SessionLcode;

                        SSQL = " Select P.LeaveType,Sum(P.ClosingDay)[Balance_Days] From ( ";

                        SSQL = SSQL + " Select LeaveType,Sum(Add_Days)-Sum(Minus_Days)[ClosingDay] from EL_Credit_Ledger_Det ";
                        SSQL = SSQL + " Where CompCode='" + CCode + "' and LocCode='" + LCode + "' And  EL_Year='" + Year + "' ";
                        SSQL = SSQL + " And EmpNo='" + EmpNo + "' Group by LeaveType Having (Sum(Add_Days)-Sum(Minus_Days))>0 ";

                        SSQL = SSQL + " Union All ";

                        SSQL = SSQL + " Select LeaveType,Sum(Add_Days)-Sum(Minus_Days)[ClosingDay] from CL_Credit_Ledger_Det ";
                        SSQL = SSQL + " Where CompCode='" + CCode + "' and LocCode='" + LCode + "' And  EL_Year='" + Year + "' ";
                        SSQL = SSQL + " And EmpNo='" + EmpNo + "' Group by LeaveType Having (Sum(Add_Days)-Sum(Minus_Days))>0 ";

                        SSQL = SSQL + " Union All ";

                        SSQL = SSQL + " Select 'Comp. Off'[LeaveType],Sum(Add_Days)-Sum(Minus_Days)[ClosingDay] from CF_Credit_Ledger_Det ";
                        SSQL = SSQL + " Where CompCode='" + CCode + "' and LocCode='" + LCode + "' And  EL_Year='" + Year + "' ";
                        SSQL = SSQL + " And EmpNo='" + EmpNo + "' Having (Sum(Add_Days)-Sum(Minus_Days))>0) P";
                        SSQL = SSQL + " Group by P.LeaveType    ";

                        DT_Bal = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_Bal.Rows.Count > 0)
                        {
                            for (int j = 0; j < DT_Bal.Rows.Count; j++)
                            {
                                if (DT_Bal.Rows[j]["LeaveType"].ToString() == "Comp. Off")
                                {
                                    dt.Rows[i]["Closing_CH"] = DT_Bal.Rows[j]["Balance_Days"].ToString();
                                }

                                if (DT_Bal.Rows[j]["LeaveType"].ToString() == "Casual Leave")
                                {
                                    dt.Rows[i]["Closing_CL"] = DT_Bal.Rows[j]["Balance_Days"].ToString();
                                }

                                if (DT_Bal.Rows[j]["LeaveType"].ToString() == "Earned Leave")
                                {
                                    dt.Rows[i]["Closing_EL"] = DT_Bal.Rows[j]["Balance_Days"].ToString();
                                }

                                if (DT_Bal.Rows[j]["LeaveType"].ToString() == "ALW Leave")
                                {
                                    dt.Rows[i]["Closing_ALW"] = DT_Bal.Rows[j]["Balance_Days"].ToString();
                                }
                            }
                        }
                    }

                    griddept.DataSource = dt;
                    griddept.DataBind();
                    GridViewdeactiveded.DataSource = dt;
                    GridViewdeactiveded.DataBind(); 

                    string attachment = "attachment; filename=Employee_Deactive_Details_Report_" + Convert.ToDateTime(DateTime.Now).ToString("mmss") + ".xls";
                    Response.ClearContent();
                    Response.AddHeader("content-disposition", attachment);
                    Response.ContentType = "application/ms-excel";

                    StringWriter stw = new StringWriter();
                    HtmlTextWriter htextw = new HtmlTextWriter(stw);

                    if (chkDeActive.Checked == true)
                    {
                        GridViewdeactiveded.RenderControl(htextw);
                    }
                    else
                    {
                        griddept.RenderControl(htextw);
                    }

                    //Response.Write("<table><tr Font-Bold='true'><td colspan='107' align='center'>PREMIER LIMITED</td></tr></table>");
                    Response.Write("<table>");
                    Response.Write("<tr Font-Bold='true' align='center'>");
                    Response.Write("<td colspan='15'>");
                    Response.Write("<a style=\"font-weight:bold\">PREMIER LIMITED - " + SessionLcode.ToString() + "</a>");
                    Response.Write("</td>");
                    Response.Write("</tr>");
                    Response.Write("<tr Font-Bold='true' align='center'>");
                    Response.Write("<td colspan='15'>");
                    Response.Write("<a style=\"font-weight:bold\">EMPLOYEE DEACTIVE(RELIEVING) LIST</a>");
                    Response.Write("</td>");
                    Response.Write("</tr>");
                    Response.Write("</table>");
                    Response.Write(stw.ToString());

                    Response.End();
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

    protected void btnEmpActiveList_Click(object sender, EventArgs e)
    {
        bool ErrFlag = false;
        string Category = "0";
        string DOBandDOJ = "";
        string SortFieldName = "";
        string tbl_From_Year = "";
        string tbl_To_Year = "";
        int tbl_Month = 0;
        try
        {

            if (ddlSortBy.SelectedIndex == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select Sort By');", true);
                ErrFlag = true;
            }
            if (!ErrFlag)
            {
                //Category
                if (ddlRptCategory.SelectedValue == "1") { Category = "STAFF"; }
                if (ddlRptCategory.SelectedValue == "2") { Category = "WORKER"; }

                SSQL = " Select EmpNo,CatName,ExistingCode,oldEmpno,FirstName,Format(Convert(Date,DOJ,103),'dd/MM/yyyy')[Date_of_Joining],";
                SSQL = SSQL + " DeptName,Designation,EmpLevel from Employee_Mst ED ";
                SSQL = SSQL + " Inner join MstEmployeeType ME on ED.Wages=ME.EmpType and ED.CompCode=ME.Ccode and ED.LocCode=ME.Lcode";
                SSQL = SSQL + " Where LocCode='" + SessionLcode + "' and IsActive<>'No' ";

                if (SessionUserType == "2")
                {
                    SSQL = SSQL + " And ME.EmpTypeCd !='5' and ED.Eligible_PF='1'";
                }
                if (ddlRptCategory.SelectedValue != "0")
                {
                    SSQL = SSQL + " And ED.CatName = '" + Category + "'";
                }

                if (rbtngender.SelectedIndex == 1) { SSQL = SSQL + " And ED.Gender='Male'"; }
                if (rbtngender.SelectedIndex == 2) { SSQL = SSQL + " And ED.Gender='Female'"; }
                if (ddlDept.SelectedIndex != 0) { SSQL = SSQL + " And ED.DeptName = '" + ddlDept.SelectedItem.Text.ToString() + "'"; }

                tbl_From_Year = ddlFromYear.SelectedItem.Text.ToString();
                tbl_To_Year = ddlToYear.SelectedItem.Text.ToString();
                tbl_Month = ddlMonth.SelectedIndex;

                if (RdbDOJDOB.SelectedIndex == 0) { DOBandDOJ = "ED.DOJ"; }
                if (RdbDOJDOB.SelectedIndex == 1) { DOBandDOJ = "ED.BirthDate"; }

                if (DOBandDOJ != "")
                {
                    if (ddlFromYear.SelectedIndex != 0 && ddlToYear.SelectedIndex != 0) { SSQL = SSQL + " And Year(" + DOBandDOJ + ") >= '" + tbl_From_Year + "' And Year(" + DOBandDOJ + ") <= '" + tbl_To_Year + "'"; }
                    if (ddlFromYear.SelectedIndex != 0 && ddlMonth.SelectedIndex != 0) { SSQL = SSQL + " And Year(" + DOBandDOJ + ") = '" + tbl_From_Year + "' And Month(" + DOBandDOJ + ") = '" + tbl_Month + "'"; }
                    if (ddlFromYear.SelectedIndex != 0 && ddlMonth.SelectedIndex == 0 && ddlToYear.SelectedIndex == 0) { SSQL = SSQL + " And Year(" + DOBandDOJ + ") = '" + tbl_From_Year + "'"; }
                    if (ddlFromYear.SelectedIndex == 0 && ddlMonth.SelectedIndex != 0 && ddlToYear.SelectedIndex == 0) { SSQL = SSQL + " And Month(" + DOBandDOJ + ") = '" + tbl_Month + "'"; }
                }
                if (ddlQualification.SelectedIndex != 0) { SSQL = SSQL + " and ED.Qualification = '" + ddlQualification.SelectedItem.Text.ToString() + "'"; }
                if (ddlDesignation.SelectedIndex != 0) { SSQL = SSQL + " and ED.Designation = '" + ddlDesignation.SelectedItem.Text.ToString() + "'"; }
                if (ddlEmpType.SelectedIndex != 0) { SSQL = SSQL + " and ME.EmpType = '" + ddlEmpType.SelectedItem.Text.ToString() + "'"; }
                //if (chkDeActive.Checked == false) { SSQL = SSQL + " and ED.IsActive = 'Yes'"; }
                //if (chkDeActive.Checked == true) { SSQL = SSQL + " and ED.IsActive = 'No'"; }

                if (ddlDivision.Text.ToString() != "" && ddlDivision.Text.ToString() != "-Select-")
                {
                    SSQL = SSQL + " and ED.Division='" + ddlDivision.Text.ToString() + "'";
                }


                string Deactive_From_date = txtDeActFrom.Text.ToString();
                string Deactive_To_Date = txtDeActTo.Text.ToString();

                if (Deactive_From_date.ToString() != "" && Deactive_To_Date.ToString() != "")
                {
                    SSQL = SSQL + " And convert(Datetime,ED.DOJ,103) >= convert(datetime, '" + Deactive_From_date + "', 103)";
                    SSQL = SSQL + " And convert(Datetime,ED.DOJ,103) <= convert(datetime, '" + Deactive_To_Date + "', 103)";
                }


                //Set Order by
                SortFieldName = "";
                if (ddlSortBy.SelectedValue == "Employee No") { SortFieldName = "ED.EmpNo"; }
                if (ddlSortBy.SelectedValue == "Employee Name") { SortFieldName = "ED.FirstName"; }
                if (ddlSortBy.SelectedValue == "Machine No") { SortFieldName = "ED.MachineID"; }
                if (ddlSortBy.SelectedValue == "Exisisting Code") { SortFieldName = "ED.ExistingCode"; }
                if (ddlSortBy.SelectedValue == "Date of Joining") { SortFieldName = "ED.DOJ"; }
                if (ddlSortBy.SelectedValue == "De-Activate Date") { SortFieldName = "ED.DOR"; }
                if (ddlSortBy.SelectedValue == "Date of Birth") { SortFieldName = "ED.BirthDate"; }
                if (ddlSortBy.SelectedValue == "Qualification") { SortFieldName = "ED.Qualification"; }
                if (ddlSortBy.SelectedValue == "Department") { SortFieldName = "ED.DeptCode"; }
                if (ddlSortBy.SelectedValue == "Designation") { SortFieldName = "ED.Designation"; }
                if (ddlSortBy.SelectedValue == "Employee Type") { SortFieldName = "ME.EmpType"; }

                if (SortFieldName != "") { SSQL = SSQL + " Order by " + SortFieldName + " Asc"; }

                DataTable dt = new DataTable();
                DataTable dt1 = new DataTable();
                DataTable dt2 = new DataTable();

                dt = objdata.RptEmployeeMultipleDetails(SSQL);

                string doctype = "";

                griddept.DataSource = dt;
                griddept.DataBind();
                GridViewdeactiveded.DataSource = dt;
                GridViewdeactiveded.DataBind();

                if (dt.Rows.Count > 0)
                {
                    string attachment = "attachment; filename=Employee_Active_Details_Report_" + Convert.ToDateTime(DateTime.Now).ToString("mmss") + ".xls";
                    Response.ClearContent();
                    Response.AddHeader("content-disposition", attachment);
                    Response.ContentType = "application/ms-excel";

                    StringWriter stw = new StringWriter();
                    HtmlTextWriter htextw = new HtmlTextWriter(stw);

                    if (chkDeActive.Checked == true)
                    {
                        GridViewdeactiveded.RenderControl(htextw);
                    }
                    else
                    {
                        griddept.RenderControl(htextw);
                    }

                    //Response.Write("<table><tr Font-Bold='true'><td colspan='107' align='center'>PREMIER LIMITED</td></tr></table>");
                    Response.Write("<table>");
                    Response.Write("<tr Font-Bold='true' align='center'>");
                    Response.Write("<td colspan='9'>");
                    Response.Write("<a style=\"font-weight:bold\">PREMIER LIMITED - " + SessionLcode.ToString() + "</a>");
                    Response.Write("</td>");
                    Response.Write("</tr>");
                    Response.Write("<tr Font-Bold='true' align='center'>");
                    Response.Write("<td colspan='9'>");
                    Response.Write("<a style=\"font-weight:bold\">EMPLOYEE ACTIVE(JOINING) LIST</a>");
                    Response.Write("</td>");
                    Response.Write("</tr>");
                    Response.Write("</table>");
                    Response.Write(stw.ToString());

                    Response.End();
                }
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
}
