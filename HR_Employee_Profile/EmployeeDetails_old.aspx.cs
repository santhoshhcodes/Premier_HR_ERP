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
using System.Security.Cryptography;
using System.Collections.Specialized;
using System.Text;
using System.IO;
using AjaxControlToolkit;
using System.Collections.Generic;
using System.Drawing;

public partial class EmployeeDetails_old : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();
    TransactionNoGenerate CommonClass_Function = new TransactionNoGenerate();

    string SessionCcode;
    string SessionLcode;
    string SessionUserID;
    string SessionUserName;
    string SessionRights; string SessionAdmin;
    string SSQL;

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
        SessionAdmin = Session["Isadmin"].ToString();

        if (!IsPostBack)
        {
            Page.Title = "HR Module :: Employee Details";
            //HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Link_Admin_Master"));
            //li.Attributes.Add("class", "droplink active open");

            Load_Date();

            Initial_Data_Referesh();
            Initial_Data1_Referesh();

            Load_OLD_data_EmpExp();
            Load_OLD_data_EmpEdu();

            Initial_Data_EmpExpDet_Referesh();
            Initial_Data_EmpEduDet_Referesh();
            Initial_Data_Family_Member_Referesh();

            Load_Department();
            Load_Community();
            Load_Qualification();
            Load_HostelExp();
            Load_Designation();
            Load_Resignation();
            Load_WagesType();
            //Load_Data_Leader();
            Load_Bank();
            Load_Unit();
            Load_WorkingUnit();
            Load_Taluk();
            Load_District();
            Load_State();
            Load_Recruitment();
            Load_AgentName();

            Load_PFCode();
            Load_ESICode();
            Load_Grade();
            Load_Grades();
            Load_Division();
            Load_Route();
            Load_BusNo();
            Load_SubSection();
            Load_ReportingPerson1();
            Load_ReportingPerson2();
            rbtnSalaryThrough_SelectedIndexChanged(sender, e);
            RdbPFEligible_SelectedIndexChanged(sender, e);
            RdbESIEligible_SelectedIndexChanged(sender, e);
            txtRecruitThrg_SelectedIndexChanged(sender, e);

            RdbTDSEligible_SelectedIndexChanged(sender, e);

            ddlWorkingUnit.SelectedValue = SessionLcode;
            ddlSalaryUnit.SelectedValue = SessionLcode;
            //Image3.Visible = false;
            //img1.Src = "~/assets/images/No_Image.jpg";
            if (SessionAdmin == "2")
            {
                IF_PF_Eligible.Visible = false;
                IF_ESI_Eligible.Visible = false;
                RdbPFEligible.SelectedValue = "1";
                RdbPFEligible_SelectedIndexChanged(sender, e);
                RdbESIEligible.SelectedValue = "1";
                RdbESIEligible_SelectedIndexChanged(sender, e);

                RdbTDSEligible_SelectedIndexChanged(sender, e);
                RdbTDSEligible.SelectedValue = "1";
            }
            else
            {
                IF_PF_Eligible.Visible = true;
                IF_ESI_Eligible.Visible = true;
            }

            if (Session["MachineID"] != null)
            {
                txtMachineID.Text = Session["MachineID"].ToString();
                txtMachineID.Enabled = false;
                btnSearch_Click(sender, e);
            }
            else
            {
                ddlCategory_OnSelectedIndexChanged(sender, e);
            }

            if (Session["MachineID_Apprv"] != null)
            {
                txtMachineID.Text = Session["MachineID_Apprv"].ToString();
                txtMachineID.Enabled = false;
                btnSearch_Click(sender, e);
                btnEmpSave.Enabled = false;
                btnBack.Visible = true;
                btnApprove.Visible = true;
                btnCancel_Approve.Visible = true;
                Approve_Cancel_panel.Visible = true;
                btnEmpSave.Visible = false;
                btnEmpClear.Visible = false;
            }
        }
        //FileUpload1.Attributes["onchange"] = "UploadFile(this)";
        Load_OLD_data();
        Load_OLD_data1();
        Load_OLD_data_EmpExp();
        Load_OLD_data_EmpEdu();
        Load_Family_Member_OLD_data();
    }

    private void Load_Grades()
    {
        SSQL = "";
        SSQL = "Select Grade from MstGrade where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
        ddlSubCategory.DataSource = objdata.RptEmployeeMultipleDetails(SSQL);
        ddlSubCategory.DataTextField = "Grade";
        ddlSubCategory.DataValueField = "Grade";
        ddlSubCategory.DataBind();
        ddlSubCategory.Items.Insert(0, new ListItem("-Select-", "-Select-", true));
    }

    private void Load_ReportingPerson1()
    {
        SSQL = "";
        SSQL = "Select distinct ExistingCode as TokenNo from Employee_mst where Compcode='" + SessionCcode + "' and Loccode='" + SessionLcode + "'";
        ddlRptingPersonID1.DataSource = objdata.RptEmployeeMultipleDetails(SSQL);
        ddlRptingPersonID1.DataTextField = "TokenNo";
        ddlRptingPersonID1.DataValueField = "TokenNo";
        ddlRptingPersonID1.DataBind();
        ddlRptingPersonID1.Items.Insert(0, new ListItem("-Select-", "-Select-", true));
    }
    private void Load_ReportingPerson2()
    {
        SSQL = "";
        SSQL = "Select distinct ExistingCode as TokenNo from Employee_mst where Compcode='" + SessionCcode + "' and Loccode='" + SessionLcode + "'";
        ddlRptingPersonID2.DataSource = objdata.RptEmployeeMultipleDetails(SSQL);
        ddlRptingPersonID2.DataTextField = "TokenNo";
        ddlRptingPersonID2.DataValueField = "TokenNo";
        ddlRptingPersonID2.DataBind();
        ddlRptingPersonID2.Items.Insert(0, new ListItem("-Select-", "-Select-", true));
    }

    private void Load_SubSection()
    {
        SSQL = "";
        SSQL = "Select * from MstSubSection where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
        ddlSubSection.DataSource = objdata.RptEmployeeMultipleDetails(SSQL);
        ddlSubSection.DataTextField = "SubSection";
        ddlSubSection.DataValueField = "Auto_ID";
        ddlSubSection.DataBind();
        ddlSubSection.Items.Insert(0, new ListItem("-Select-", "-Select-", true));
    }

    protected void Upload(object sender, EventArgs e)
    {
        string token_Name = "";

        string UNIT_Folder = "";
        string Doc_Folder = "";
        if (SessionLcode.ToUpper() == "UNIT I") { UNIT_Folder = "Emp_Scan/UNIT_I/Photos/"; }
        if (SessionLcode.ToUpper() == "UNIT II") { UNIT_Folder = "Emp_Scan/UNIT_II/Photos/"; }
        if (SessionLcode.ToUpper() == "UNIT III") { UNIT_Folder = "Emp_Scan/UNIT_III/Photos/"; }
        if (SessionLcode.ToUpper() == "UNIT IV") { UNIT_Folder = "Emp_Scan/UNIT_IV/Photos/"; }

        token_Name = txtTokenID.Text;




        string path_1 = UNIT_Folder;

        //if (FileUpload1.HasFile)
        //{
        // string FileName = Path.GetFileName(FileUpload1.PostedFile.FileName);
        // string Exten = Path.GetExtension(FileUpload1.PostedFile.FileName);

        //FileUpload1.SaveAs(Server.MapPath("~/" + path_1 + token_Name + Exten));
        //}

    }

    public void Load_Date()
    {
        string query = "";
        DataTable dt = new DataTable();
        query = "Select GETDATE() as curDate";
        dt = objdata.RptEmployeeMultipleDetails(query);

        if (dt.Rows.Count != 0)
        {
            txtAge18Comp_Date.Text = Convert.ToDateTime(dt.Rows[0]["curDate"].ToString()).ToString("dd/MM/yyyy");
            txtAdoles_Due_Date.Text = Convert.ToDateTime(dt.Rows[0]["curDate"].ToString()).ToString("dd/MM/yyyy");
            txtCertificate_Date.Text = Convert.ToDateTime(dt.Rows[0]["curDate"].ToString()).ToString("dd/MM/yyyy");

        }
    }

    protected void ddlCategory_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        TransactionNoGenerate TransNO = new TransactionNoGenerate();
        string Auto_Transaction_No = "";
        if (ddlCategory.SelectedItem.Text == "STAFF")
        {
            Auto_Transaction_No = TransNO.Auto_Generate_No_Numbering_Setup_Master_staff(SessionCcode, "STAFF", "3");
        }
        else
        {
            Auto_Transaction_No = TransNO.Auto_Generate_No_Numbering_Setup_Master(SessionCcode, SessionLcode, "LABOUR", "3");
        }
        txtMachineID.Text = Auto_Transaction_No;
        txtExistingCode.Text = Auto_Transaction_No;
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {

        txtBasic.Enabled = false;
        txtBasic_Sal_Part.Enabled = false;
        txtDA_Sal_Part.Enabled = false;
        txtHRA_Sal_Part.Enabled = false;
        txtSPL_Allow_Sal_Part.Enabled = false;
        txtOther_Allow_Sal_Part.Enabled = false;

        //txtFirstName.Enabled = false;
        //txtLastName.Enabled = false;
        //txtDOB.Enabled = false;
        //ddlDepartment.Enabled = false;
        //ddlDesignation.Enabled = false;
        //txtDOJ.Enabled = false;

        DataTable DT_Check = new DataTable();
        string path_3 = "";
        string UNIT_Folder = "";
        SSQL = "Select * from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        SSQL = SSQL + " And EmpNo='" + txtMachineID.Text + "'";
        DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);

        if (DT_Check.Rows.Count == 0)
        {
            SSQL = "Select * from Employee_Mst_New_Emp where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
            SSQL = SSQL + " And EmpNo='" + txtMachineID.Text + "'";
            DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
        }

        if (DT_Check.Rows.Count != 0)
        {

            txtExistingCode.Text = DT_Check.Rows[0]["ExistingCode"].ToString();
            txtTokenID.Text = DT_Check.Rows[0]["EmpNo"].ToString();

            DataTable DT_Photo = new DataTable();
            string SS = "Select *from Photo_Path_Det";
            DT_Photo = objdata.RptEmployeeMultipleDetails(SS);

            string PhotoDet1 = "";
            if (DT_Photo.Rows.Count != 0)
            {
                PhotoDet1 = DT_Photo.Rows[0]["Photo_Path"].ToString();
            }

            //if (SessionLcode.ToUpper() == "UNIT I") { UNIT_Folder = "Emp_Scan/UNIT_I"; }
            //if (SessionLcode.ToUpper() == "UNIT II") { UNIT_Folder = "Emp_Scan/UNIT_II"; }
            //if (SessionLcode.ToUpper() == "UNIT III") { UNIT_Folder = "Emp_Scan/UNIT_III"; }
            //if (SessionLcode.ToUpper() == "UNIT IV") { UNIT_Folder = "Emp_Scan/UNIT_IV"; }

            if (SessionLcode.ToUpper() == "UNIT I") { UNIT_Folder = PhotoDet1 + "/UNIT_I/"; }
            if (SessionLcode.ToUpper() == "UNIT II") { UNIT_Folder = PhotoDet1 + "/UNIT_II/"; }
            if (SessionLcode.ToUpper() == "UNIT III") { UNIT_Folder = PhotoDet1 + "/UNIT_III/"; }
            if (SessionLcode.ToUpper() == "UNIT IV") { UNIT_Folder = PhotoDet1 + "/UNIT_IV/"; } //UNIT_Folder = "Emp_Scan/UNIT_IV/"; }




            //string path_1 = "~/" + UNIT_Folder + "/Photos/" + txtTokenID.Text + ".jpg";
            string path_1 = UNIT_Folder + "/Photos/" + txtTokenID.Text + ".jpg";
            DirectoryInfo di = new DirectoryInfo("@" + UNIT_Folder);
            byte[] imageBytes = new byte[0];
            //File Check
            //if (File.Exists(Server.MapPath(path_1)))
            if (File.Exists((path_1)))
            {
                //txtExistingCode.Text = path_1;
                Image3.Visible = true;
                //Image3.ImageUrl = (@"" + path_1);

                Image3.ImageUrl = "Handler.ashx?f=" + path_1 + "";
                //imageBytes = File.ReadAllBytes(di);
                //imageBytes = File.ReadAllBytes(@"" + path_1);
                //PictureBox imageControl = new PictureBox();

                //imageControl.Width = 400;

                //imageControl.Height = 400;
                //Bitmap image = new Bitmap(path_1);
                //imageControl.Image = (System.Drawing.Image)image;
                //Image3.ImageUrl = ResolveUrl(path_1);
                //img1.Src = (path_1);
            }
            else
            {
                //txtExistingCode.Text = path_1 + " Not Match";
                Image3.Visible = true;
                Image3.ImageUrl = "~/assets/images/No_Image.jpg";
                //img1.Src = "~/assets/images/No_Image.jpg";
            }

            //string path_2 = "~/" + UNIT_Folder + "/ParentPhoto/" + txtTokenID.Text + ".jpg";
            string path_2 = UNIT_Folder + "/ParentPhoto/" + txtTokenID.Text + ".jpg";
            //File Check
            if (File.Exists((path_2)))
            {
                Image1.Visible = true;
                //Image1.ImageUrl = (path_2);
                Image1.ImageUrl = "Handler.ashx?f=" + path_2 + "";
                //img1.Src = (path_2);
            }
            else
            {
                Image1.Visible = true;
                Image1.ImageUrl = "~/assets/images/No_Image.jpg";
                //img1.Src = "~/assets/images/No_Image.jpg";
            }


            txtVehicleNo.Text = DT_Check.Rows[0]["VehicleNo"].ToString();
            ddlRptingPersonID1.SelectedValue = DT_Check.Rows[0]["Report_Person_ID"].ToString();
            ddlRptingPerson1.Text = DT_Check.Rows[0]["Report_Person_Name"].ToString();
            ddlRptingPersonID2.SelectedValue = DT_Check.Rows[0]["Report_Person_ID1"].ToString();
            ddlRptingPerson2.Text = DT_Check.Rows[0]["Report_Person_Name1"].ToString();
            txtResignationdate.Text = DT_Check.Rows[0]["ResignDate"].ToString();
            txtGrade.Text = DT_Check.Rows[0]["Grade"].ToString();
            ddlSubSection.SelectedValue = DT_Check.Rows[0]["SubSection_ID"].ToString();
            txtoldempno.Text = DT_Check.Rows[0]["oldEmpno"].ToString();
            if (DT_Check.Rows[0]["LWF"].ToString() == "Yes")
            {
                rbllwf.SelectedValue = "1";
            }
            else
            {
                rbllwf.SelectedValue = "2";
            }
            if (DT_Check.Rows[0]["Pensionscheme"].ToString() == "Yes")
            {
                rblPen.SelectedValue = "1";
            }
            else
            {
                rblPen.SelectedValue = "2";
            }
            if (DT_Check.Rows[0]["PeofeessionalTax"].ToString() == "Yes")
            {
                rblPro.SelectedValue = "1";
            }
            else
            {
                rblPro.SelectedValue = "2";
            }
            txtFirstName.Text = DT_Check.Rows[0]["FirstName"].ToString();
            txtLastName.Text = DT_Check.Rows[0]["LastName"].ToString();
            ddlCategory.SelectedValue = DT_Check.Rows[0]["CatName"].ToString();
            ddlSubCategory.SelectedValue = DT_Check.Rows[0]["SubCatName"].ToString();
            ddlShift.SelectedValue = DT_Check.Rows[0]["ShiftType"].ToString();
            txtDOB.Text = Convert.ToDateTime(DT_Check.Rows[0]["BirthDate"]).ToString("dd/MM/yyyy");
            txtDOB_TextChanged(sender, e);
            //txtAge.Text = DT_Check.Rows[0]["Age"].ToString();
            ddlGender.SelectedValue = DT_Check.Rows[0]["Gender"].ToString();
            txtDOJ.Text = Convert.ToDateTime(DT_Check.Rows[0]["DOJ"]).ToString("dd/MM/yyyy");
            ddlDepartment.SelectedValue = DT_Check.Rows[0]["DeptCode"].ToString();
            Load_Designation();
            ddlDesignation.SelectedValue = DT_Check.Rows[0]["Designation"].ToString();
            txtQulification.SelectedValue = DT_Check.Rows[0]["Qualification"].ToString();
            if (DT_Check.Rows[0]["EmployeeMobile"].ToString() != "")
            {
                string[] MobileNo = DT_Check.Rows[0]["EmployeeMobile"].ToString().Split('-');
                if (MobileNo.Length == 2)
                {
                    txtEmpMobileNo.Text = MobileNo[1].ToString();
                }
                else
                {
                    txtEmpMobileNo.Text = "";
                }
            }
            ddlOTEligible.SelectedValue = DT_Check.Rows[0]["OTEligible"].ToString();
            ddlWagesType.SelectedValue = DT_Check.Rows[0]["Wages"].ToString();
            ddlWagesType_SelectedIndexChanged(sender, e);
            ddlEmpLevel.SelectedValue = DT_Check.Rows[0]["EmpLevel"].ToString();
            RdbPFEligible.SelectedValue = DT_Check.Rows[0]["Eligible_PF"].ToString();
            txtPFNo.Text = DT_Check.Rows[0]["PFNo_New"].ToString();
            txtPFDate.Text = DT_Check.Rows[0]["PFDOJ"].ToString();
            RdbESIEligible.SelectedValue = DT_Check.Rows[0]["Eligible_ESI"].ToString();
            txtESINo.Text = DT_Check.Rows[0]["ESINo"].ToString();
            txtESIDate.Text = DT_Check.Rows[0]["ESIDOJ"].ToString();

            RdbPFEligible_SelectedIndexChanged(sender, e);
            RdbESIEligible_SelectedIndexChanged(sender, e);
            RdbTDSEligible_SelectedIndexChanged(sender, e);

            txtUAN.Text = DT_Check.Rows[0]["UAN"].ToString();
            ddlPFCode.SelectedValue = DT_Check.Rows[0]["PF_Code"].ToString();
            ddlESICode.SelectedValue = DT_Check.Rows[0]["ESICode"].ToString();
            txtHostelRoom.Text = DT_Check.Rows[0]["RoomNo"].ToString();
            ddlHostelExp.SelectedValue = DT_Check.Rows[0]["HostelExp"].ToString();
            ddlWorkType.SelectedValue = DT_Check.Rows[0]["WorkingType"].ToString();
            ddlVehicleType.SelectedValue = DT_Check.Rows[0]["Vehicles_Type"].ToString();
            Load_BusNo();
            txtBusNo.SelectedValue = DT_Check.Rows[0]["BusNo"].ToString();
            Load_Route();
            txtVillage.SelectedValue = DT_Check.Rows[0]["BusRoute"].ToString();
            if (DT_Check.Rows[0]["IsActive"].ToString() == "Yes")
            {
                dbtnActive.SelectedValue = "1";
            }
            else
            {
                dbtnActive.SelectedValue = "2";
            }
            dbtnActive_SelectedIndexChanged(sender, e);
            txtReliveDate.Text = DT_Check.Rows[0]["DOR"].ToString();
            txtReason.SelectedValue = DT_Check.Rows[0]["Reason"].ToString();
            txt480Days.Text = DT_Check.Rows[0]["Emp_Permn_Date"].ToString();
            txtCertificate.Text = DT_Check.Rows[0]["Certificate"].ToString();


            if (DT_Check.Rows[0]["ExemptedStaff"].ToString() == "1")
            {
                chkExment.Checked = true;
            }
            else
            {
                chkExment.Checked = false;
            }
            txtFormIDate.Text = DT_Check.Rows[0]["FormIObtained"].ToString();

            chkExment_CheckedChanged(sender, e);

            ddlWeekOff.SelectedValue = DT_Check.Rows[0]["WeekOff"].ToString();
            rbtnSalaryThrough.SelectedValue = DT_Check.Rows[0]["Salary_Through"].ToString();
            rbtnSalaryThrough_SelectedIndexChanged(sender, e);
            ddlBankName.SelectedValue = DT_Check.Rows[0]["BankName"].ToString();
            txtIFSC.Text = DT_Check.Rows[0]["IFSC_Code"].ToString();
            txtBranch.Text = DT_Check.Rows[0]["BranchCode"].ToString();
            txtAccNo.Text = DT_Check.Rows[0]["AccountNo"].ToString();
            txtBasic.Text = DT_Check.Rows[0]["BaseSalary"].ToString();
            if (DT_Check.Rows[0]["VPF"].ToString() != "")
            {
                txtVPF.Text = DT_Check.Rows[0]["VPF"].ToString();
            }
            else
            {
                txtVPF.Text = "0";
            }
            if (DT_Check.Rows[0]["Alllowance1"].ToString() != "")
            {
                txtAllowance1.Text = DT_Check.Rows[0]["Alllowance1"].ToString();
            }
            else
            {
                txtAllowance1.Text = "0.0";
            }
            if (DT_Check.Rows[0]["Alllowance2"].ToString() != "")
            {
                txtAllowance2.Text = DT_Check.Rows[0]["Alllowance2"].ToString();
            }
            else
            {
                txtAllowance2.Text = "0.0";
            }
            if (DT_Check.Rows[0]["Deduction1"].ToString() != "")
            {
                txtDeduction1.Text = DT_Check.Rows[0]["Deduction1"].ToString();
            }
            else
            {
                txtDeduction1.Text = "0.0";
            }
            if (DT_Check.Rows[0]["Deduction2"].ToString() != "")
            {
                txtDeduction2.Text = DT_Check.Rows[0]["Deduction2"].ToString();
            }
            else
            {
                txtDeduction2.Text = "0.0";
            }
            if (DT_Check.Rows[0]["OT_Salary"].ToString() != "")
            {
                txtOTSal.Text = DT_Check.Rows[0]["OT_Salary"].ToString();
            }
            else
            {
                txtOTSal.Text = "0.0";
            }
            ddlMartialStatus.SelectedValue = DT_Check.Rows[0]["MaritalStatus"].ToString();
            txtNationality.Text = DT_Check.Rows[0]["Nationality"].ToString();
            txtReligion.Text = DT_Check.Rows[0]["Religion"].ToString();
            txtHeight.Text = DT_Check.Rows[0]["Height"].ToString();
            txtWeight.Text = DT_Check.Rows[0]["Weight"].ToString();

            ddlCommunity.SelectedValue = DT_Check.Rows[0]["Community"].ToString();
            if (DT_Check.Rows[0]["StdWrkHrs"].ToString() == "")
            {
                txtStdWorkingHrs.Text = "0";
            }
            else
            {
                txtStdWorkingHrs.Text = DT_Check.Rows[0]["StdWrkHrs"].ToString();
            }
            if (DT_Check.Rows[0]["Handicapped"].ToString().ToUpper() == "Yes".ToUpper().ToString())
            {
                rbtnPhysically.SelectedValue = "1";
            }
            else
            {
                rbtnPhysically.SelectedValue = "2";
            }
            rbtnPhysically_SelectedIndexChanged(sender, e);
            txtPhyReason.Text = DT_Check.Rows[0]["Handicapped_Reason"].ToString();
            ddlBloodGrp.SelectedValue = DT_Check.Rows[0]["BloodGroup"].ToString();
            txtEmpMobileNo.Text = DT_Check.Rows[0]["EmployeeMobile"].ToString();

            txtRecruitThrg.SelectedValue = DT_Check.Rows[0]["RecuritmentThro"].ToString();
            txtRecruitThrg_SelectedIndexChanged(sender, e);

            txtExistingEmpNo.Text = DT_Check.Rows[0]["ExistingEmpNo"].ToString();
            txtExistingEmpName.Text = DT_Check.Rows[0]["ExistingEmpName"].ToString();
            txtRecruitMobile.Text = DT_Check.Rows[0]["RecutersMob"].ToString();

            txtRefType.SelectedValue = DT_Check.Rows[0]["ReferalType"].ToString();
            txtRefType_SelectedIndexChanged(sender, e);

            txtAgentName.SelectedValue = DT_Check.Rows[0]["AgentName"].ToString();

            txtRefParentsName.Text = DT_Check.Rows[0]["RefParentsName"].ToString();
            txtRefMobileNo.Text = DT_Check.Rows[0]["RefParentsMobile"].ToString();

            txtCommissionAmt.Text = DT_Check.Rows[0]["CommAmount"].ToString();

            //ddlGrade.SelectedValue = DT_Check.Rows[0]["Grade"].ToString();

            ddlDivision.SelectedValue = DT_Check.Rows[0]["Division"].ToString();

            txtLeaveFrom.Text = DT_Check.Rows[0]["LeaveFrom"].ToString();
            txtLeaveTo.Text = DT_Check.Rows[0]["LeaveTo"].ToString();
            txtFestival1.Text = DT_Check.Rows[0]["Festival1"].ToString();
            txtLeaveDays1.Text = DT_Check.Rows[0]["Days1"].ToString();
            txtLeaveFrom2.Text = DT_Check.Rows[0]["LeaveFrom2"].ToString();
            txtLeaveTo2.Text = DT_Check.Rows[0]["LeaveTo2"].ToString();
            txtFestival2.Text = DT_Check.Rows[0]["Festival2"].ToString();
            txtLeaveDays2.Text = DT_Check.Rows[0]["Days2"].ToString();

            txtNominee.Text = DT_Check.Rows[0]["Nominee"].ToString();
            txtNomineeRelation.Text = DT_Check.Rows[0]["NomineeRelation"].ToString();
            txtFatherName.Text = DT_Check.Rows[0]["FamilyDetails"].ToString();
            txtParentMob1.Text = DT_Check.Rows[0]["ParentsPhone"].ToString();
            txtMotherName.Text = DT_Check.Rows[0]["MotnerName"].ToString();
            txtParentMob2.Text = DT_Check.Rows[0]["parentsMobile"].ToString();
            txtGuardianName.Text = DT_Check.Rows[0]["GuardianName"].ToString();
            txtGuardianMobile.Text = DT_Check.Rows[0]["GuardianMobile"].ToString();
            txtPermAddr.Text = DT_Check.Rows[0]["Address1"].ToString();
            txtPermTaluk.SelectedValue = DT_Check.Rows[0]["Taluk_Perm"].ToString();
            txtPermDist.SelectedValue = DT_Check.Rows[0]["Permanent_Dist"].ToString();
            ddlState.SelectedValue = DT_Check.Rows[0]["StateName"].ToString();
            if (DT_Check.Rows[0]["OtherState"].ToString() == "Yes")
            {
                chkOtherState.Checked = true;
            }
            else
            {
                chkOtherState.Checked = false;
            }
            txtTempTaluk.SelectedValue = DT_Check.Rows[0]["Taluk_Present"].ToString();
            txtTempDist.SelectedValue = DT_Check.Rows[0]["Present_Dist"].ToString();
            txtTempAddr.Text = DT_Check.Rows[0]["Address2"].ToString();
            if (DT_Check.Rows[0]["SamepresentAddress"].ToString() == "1")
            {
                chkSame.Checked = true;
            }
            else
            {
                chkSame.Checked = false;
            }
            txtIdenMark1.Text = DT_Check.Rows[0]["IDMark1"].ToString();
            txtIdenMark2.Text = DT_Check.Rows[0]["IDMark2"].ToString();

            txtEmp_PassWord.Text = DT_Check.Rows[0]["New_Password"].ToString();

            if (DT_Check.Rows[0]["Inssurance_Elgbl"].ToString().ToUpper() == "True".ToUpper())
            {
                ChkInsurance_Elgbl.Checked = true;
                ChkInsurance_Elgbl_CheckedChanged(sender, e);
                txtInssurance_Joining_Date.Text = DT_Check.Rows[0]["Inssurance_Join_Date"].ToString();
            }
            else
            {
                ChkInsurance_Elgbl.Checked = false;
                ChkInsurance_Elgbl_CheckedChanged(sender, e);
                txtInssurance_Joining_Date.Text = DT_Check.Rows[0]["Inssurance_Join_Date"].ToString();
            }
            RdpDayscholar_Vehicle.SelectedValue = DT_Check.Rows[0]["Dayscholar_Vehicle"].ToString();
            txtAccount_Holder_Name.Text = DT_Check.Rows[0]["Account_Holder_Name"].ToString();

            txtBasic_Sal_Part.Text = DT_Check.Rows[0]["Basic_Sal_Part"].ToString();
            txtDA_Sal_Part.Text = DT_Check.Rows[0]["DA_Sal_Part"].ToString();
            txtHRA_Sal_Part.Text = DT_Check.Rows[0]["HRA_Sal_Part"].ToString();
            txtWA_Sal_Part.Text = DT_Check.Rows[0]["WA_Sal_Part"].ToString();
            txtSPL_Allow_Sal_Part.Text = DT_Check.Rows[0]["SPL_Allow_Part"].ToString();
            txtOther_Allow_Sal_Part.Text = DT_Check.Rows[0]["Other_Allow_Part"].ToString();
            Rdp_PF_Goverment.SelectedValue = DT_Check.Rows[0]["PF_Goverment_Check"].ToString();

            txtConfirmation_Date.Text = DT_Check.Rows[0]["Confirmation_Date"].ToString();
            txtGroup_DOJ.Text = DT_Check.Rows[0]["Group_DOJ"].ToString();
            txtMail_ID_Emp.Text = DT_Check.Rows[0]["Mail_ID"].ToString();
            txtRecruitment_Remarks.Text = DT_Check.Rows[0]["Recruitment_Remarks"].ToString();

            txtForm_12_No.Text = DT_Check.Rows[0]["Form_12_No"].ToString();

            DataTable dt = new DataTable();
            SSQL = "Select DocType,DocNo,'' as imgurl from Employee_Doc_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ExistingCode='" + txtExistingCode.Text + "'";
            dt = objdata.RptEmployeeMultipleDetails(SSQL);

            for (int k = 0; k < dt.Rows.Count; k++)
            {

                string token_Name = "";


                string Doc_Folder = "";
                //if (SessionLcode.ToUpper() == "UNIT I") { UNIT_Folder = "Emp_Scan/UNIT_I"; }
                //if (SessionLcode.ToUpper() == "UNIT II") { UNIT_Folder = "Emp_Scan/UNIT_II"; }
                //if (SessionLcode.ToUpper() == "UNIT III") { UNIT_Folder = "Emp_Scan/UNIT_III"; }
                //if (SessionLcode.ToUpper() == "UNIT IV") { UNIT_Folder = "Emp_Scan/UNIT_IV"; }

                if (SessionLcode.ToUpper() == "UNIT I") { UNIT_Folder = PhotoDet1 + "/UNIT_I/"; }
                if (SessionLcode.ToUpper() == "UNIT II") { UNIT_Folder = PhotoDet1 + "/UNIT_II/"; }
                if (SessionLcode.ToUpper() == "UNIT III") { UNIT_Folder = PhotoDet1 + "/UNIT_III/"; }
                if (SessionLcode.ToUpper() == "UNIT IV") { UNIT_Folder = PhotoDet1 + "/UNIT_IV/"; } //UNIT_Folder = "Emp_Scan/UNIT_IV/"; }

                if (dt.Rows[k]["DocType"].ToString() == "Adhar Card")
                {
                    Doc_Folder = "/ID_Proof/A_Copy/";
                    token_Name = "A_" + txtTokenID.Text;
                }
                if (dt.Rows[k]["DocType"].ToString() == "Bank Pass Book")
                {
                    Doc_Folder = "/ID_Proof/B_PB_Copy/";
                    token_Name = "A_" + txtTokenID.Text;
                }
                if (dt.Rows[k]["DocType"].ToString() == "Others")
                {
                    Doc_Folder = "/ID_Proof/Other_Copy/";
                    token_Name = "A_" + txtTokenID.Text;
                }
                if (dt.Rows[k]["DocType"].ToString() == "Voter Card")
                {
                    Doc_Folder = "/ID_Proof/V_Copy/";
                    token_Name = "V_" + txtTokenID.Text;
                }
                if (dt.Rows[k]["DocType"].ToString() == "Ration Card")
                {
                    Doc_Folder = "/ID_Proof/R_Copy/";
                    token_Name = "R_" + txtTokenID.Text;
                }
                if (dt.Rows[k]["DocType"].ToString() == "Pan Card")
                {
                    Doc_Folder = "/ID_Proof/P_Copy/";
                    token_Name = "P_" + txtTokenID.Text;
                }
                if (dt.Rows[k]["DocType"].ToString() == "Driving Licence")
                {
                    Doc_Folder = "/ID_Proof/DL_Copy/";
                    token_Name = "DL_" + txtTokenID.Text;
                }
                if (dt.Rows[k]["DocType"].ToString() == "Smart Card")
                {
                    Doc_Folder = "/ID_Proof/SC_Copy/";
                    token_Name = "SC_" + txtTokenID.Text;
                }




                //string filters = "*.jpg;*.png;*.gif";
                string imgurl_Final = "";
                path_3 = UNIT_Folder + Doc_Folder;
                string Exten;
                Exten = ".jpg";
                string impath = path_3 + token_Name + Exten;
                //string FileName = Path.GetFileName(filUpload.PostedFile.FileName);
                // string Exten = Path.GetExtension(filUpload.PostedFile.FileName);

                if (File.Exists(impath))
                {
                    //imgurl_Final = "~/" + impath;
                    imgurl_Final = impath;
                    //Image1.ImageUrl = "Handler.ashx?f=" + path_2 + "";
                    dt.Rows[k]["imgurl"] = "Handler.ashx?f=" + imgurl_Final + ""; //imgurl_Final;
                }
                else
                {
                    imgurl_Final = "~/assets/images/No_Image.jpg";
                    dt.Rows[k]["imgurl"] = imgurl_Final;
                }

                //dt.Rows[k]["imgurl"] = "Handler.ashx?f=" + imgurl_Final + ""; //imgurl_Final;
            }
            ViewState["ItemTable"] = dt;
            Repeater1.DataSource = dt;
            Repeater1.DataBind();

            DataTable dt1 = new DataTable();
            SSQL = "Select *from Adolcent_Emp_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And MachineID='" + txtMachineID.Text + "'";
            dt1 = objdata.RptEmployeeMultipleDetails(SSQL);
            ViewState["CertTable"] = dt1;
            Repeater2.DataSource = dt1;
            Repeater2.DataBind();

            if (txtRecruitThrg.SelectedValue != "-Select-")
            {
                txtRecruitmentName.SelectedValue = DT_Check.Rows[0]["RecuriterName"].ToString();
                txtRecruitmentName_SelectedIndexChanged(sender, e);
                ddlUnit.SelectedValue = DT_Check.Rows[0]["RecuritmentUnit"].ToString().Trim();
            }

            //Employee Exprience Details

            DataTable dtEmpExp = new DataTable();

            SSQL = "Select EmpNo,ExistingCode,CompanyName[CompanyName],Designation[Designation],FromDate[FDate],ToDate[TDate],";
            SSQL = SSQL + " WorkingYear[NoOfYear],Remarks from Employee_ExpDet_Mst where Ccode='" + SessionCcode + "' and ";
            SSQL = SSQL + " LCode ='" + SessionLcode + "' and EmpNo='" + txtMachineID.Text + "' ";

            dtEmpExp = objdata.RptEmployeeMultipleDetails(SSQL);

            if (dtEmpExp.Rows.Count > 0)
            {
                ViewState["EmpExpDet"] = dtEmpExp;
                rptExpDetEmp.DataSource = dtEmpExp;
                rptExpDetEmp.DataBind();
            }

            //Employee Education Details

            DataTable dtEmpEdu = new DataTable();

            SSQL = "Select EmpNo,ExistingCode,InstituteName,CourseName,YearofPassing[PassingYear],Precentage[Precentage],Remarks";
            SSQL = SSQL + " from Employee_EduDet_Mst where Ccode='" + SessionCcode + "' and ";
            SSQL = SSQL + " LCode='" + SessionLcode + "'  and EmpNo='" + txtMachineID.Text + "' ";

            dtEmpEdu = objdata.RptEmployeeMultipleDetails(SSQL);

            if (dtEmpEdu.Rows.Count > 0)
            {
                ViewState["EmpEduDet"] = dtEmpEdu;
                rptEduDetEmp.DataSource = dtEmpEdu;
                rptEduDetEmp.DataBind();
            }

            SSQL = "select * ";
            SSQL = SSQL + " from Employee_Family_Members_Det where Ccode='" + SessionCcode + "' and ";
            SSQL = SSQL + " LCode='" + SessionLcode + "'  and EmpNo='" + txtMachineID.Text + "' ";

            dtEmpEdu = objdata.RptEmployeeMultipleDetails(SSQL);

            if (dtEmpEdu.Rows.Count > 0)
            {
                ViewState["Family_Member_Table"] = dtEmpEdu;
                Repeater_Family.DataSource = dtEmpEdu;
                Repeater_Family.DataBind();
            }
        }
        else
        {
            Clear_All_Field();
        }
    }

    private void Initial_Data_Referesh()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add(new DataColumn("DocType", typeof(string)));
        dt.Columns.Add(new DataColumn("DocNo", typeof(string)));
        dt.Columns.Add(new DataColumn("imgurl", typeof(string)));


        Repeater1.DataSource = dt;
        Repeater1.DataBind();
        ViewState["ItemTable"] = Repeater1.DataSource;

        //dt = Repeater1.DataSource;
    }

    private void Initial_Data1_Referesh()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add(new DataColumn("Certificate_No", typeof(string)));
        dt.Columns.Add(new DataColumn("Certificate_Date_Str", typeof(string)));
        dt.Columns.Add(new DataColumn("Status", typeof(string)));
        dt.Columns.Add(new DataColumn("Next_Due_Date_Str", typeof(string)));
        dt.Columns.Add(new DataColumn("Certificate_Type", typeof(string)));
        dt.Columns.Add(new DataColumn("Remarks", typeof(string)));


        Repeater2.DataSource = dt;
        Repeater2.DataBind();
        ViewState["CertTable"] = Repeater2.DataSource;

        //dt = Repeater1.DataSource;
    }

    private void Load_OLD_data()
    {
        DataTable dt = new DataTable();
        dt = (DataTable)ViewState["ItemTable"];
        Repeater1.DataSource = dt;
        Repeater1.DataBind();
    }

    private void Load_OLD_data1()
    {
        DataTable dt = new DataTable();
        dt = (DataTable)ViewState["CertTable"];
        Repeater2.DataSource = dt;
        Repeater2.DataBind();
    }

    private void Load_OLD_data_EmpExp()
    {
        DataTable dt = new DataTable();
        dt = (DataTable)ViewState["EmpExpDet"];
        rptExpDetEmp.DataSource = dt;
        rptExpDetEmp.DataBind();
    }

    private void Load_OLD_data_EmpEdu()
    {
        DataTable dt = new DataTable();
        dt = (DataTable)ViewState["EmpEduDet"];
        rptEduDetEmp.DataSource = dt;
        rptEduDetEmp.DataBind();
    }
    private void Load_PFCode()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        ddlPFCode.Items.Clear();
        query = "Select *from Location_Mst where LocCode='" + SessionLcode + "'";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        ddlPFCode.DataSource = dtdsupp;
        //DataRow dr = dtdsupp.NewRow();
        //dr["DeptCode"] = "0";
        //dr["DeptName"] = "-Select-";
        //dtdsupp.Rows.InsertAt(dr, 0);
        ddlPFCode.DataTextField = "PF_Code";
        ddlPFCode.DataValueField = "PF_Code";
        ddlPFCode.DataBind();
    }

    private void Load_ESICode()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        ddlESICode.Items.Clear();
        query = "Select *from ESICode_Mst where LocCode='" + SessionLcode + "'";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        ddlESICode.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["ESICode"] = "0";
        dr["ESICode"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        ddlESICode.DataTextField = "ESICode";
        ddlESICode.DataValueField = "ESICode";
        ddlESICode.DataBind();
    }

    private void Load_Grade()
    {
        //string query = "";
        //DataTable dtdsupp = new DataTable();
        //ddlGrade.Items.Clear();
        //query = "Select *from MstGrade";
        //dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        //ddlGrade.DataSource = dtdsupp;
        //DataRow dr = dtdsupp.NewRow();
        //dr["GradeName"] = "-Select-";
        //dr["GradeName"] = "-Select-";
        //dtdsupp.Rows.InsertAt(dr, 0);
        //ddlGrade.DataTextField = "GradeName";
        //ddlGrade.DataValueField = "GradeName";
        //ddlGrade.DataBind();
    }


    private void Load_Department()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        ddlDepartment.Items.Clear();
        query = "Select *from Department_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        ddlDepartment.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["DeptCode"] = "0";
        dr["DeptName"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        ddlDepartment.DataTextField = "DeptName";
        ddlDepartment.DataValueField = "DeptCode";
        ddlDepartment.DataBind();
    }

    private void Load_Community()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        ddlCommunity.Items.Clear();
        query = "Select *from MstCommunity Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        ddlCommunity.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["Community"] = "-Select-";
        dr["Community"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        ddlCommunity.DataTextField = "Community";
        ddlCommunity.DataValueField = "Community";
        ddlCommunity.DataBind();
    }

    private void Load_Qualification()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        txtQulification.Items.Clear();
        query = "Select *from MstQualification";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        txtQulification.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["Qualification"] = "-Select-";
        dr["Qualification"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        txtQulification.DataTextField = "Qualification";
        txtQulification.DataValueField = "Qualification";
        txtQulification.DataBind();
    }

    private void Load_HostelExp()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        ddlHostelExp.Items.Clear();
        query = "Select *from MstCommissionType where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        ddlHostelExp.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["CommType"] = "-Select-";
        dr["CommType"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        ddlHostelExp.DataTextField = "CommType";
        ddlHostelExp.DataValueField = "CommType";
        ddlHostelExp.DataBind();
    }

    private void Load_Designation()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        ddlDesignation.Items.Clear();
        query = "Select *from Designation_Mst where DeptName='" + ddlDepartment.SelectedItem.Text + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        ddlDesignation.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["DesignName"] = "-Select-";
        dr["DesignName"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        ddlDesignation.DataTextField = "DesignName";
        ddlDesignation.DataValueField = "DesignName";
        ddlDesignation.DataBind();
    }
    private void Load_Resignation()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        txtReason.Items.Clear();
        query = "Select * from mstresignReason where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        txtReason.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["Reason"] = "-Select-";
        dr["Reason"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        txtReason.DataTextField = "Reason";
        txtReason.DataValueField = "Reason";
        txtReason.DataBind();
    }

    private void Load_Route()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        txtVillage.Items.Clear();
        query = "Select Distinct RouteName from RouteMst where Type='" + ddlVehicleType.SelectedItem.Text + "' And BusNo='" + txtBusNo.SelectedValue + "'";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        txtVillage.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["RouteName"] = "-Select-";
        dr["RouteName"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        txtVillage.DataTextField = "RouteName";
        txtVillage.DataValueField = "RouteName";
        txtVillage.DataBind();
    }

    private void Load_BusNo()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        txtBusNo.Items.Clear();
        query = "Select Distinct BusNo from RouteMst where Type='" + ddlVehicleType.SelectedItem.Text + "'";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        txtBusNo.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["BusNo"] = "-Select-";
        dr["BusNo"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        txtBusNo.DataTextField = "BusNo";
        txtBusNo.DataValueField = "BusNo";
        txtBusNo.DataBind();
    }

    private void Load_WagesType()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        ddlWagesType.Items.Clear();
        query = "Select * from MstEmployeeType where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "'";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        ddlWagesType.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["EmpType"] = "-Select-";
        dr["EmpType"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        ddlWagesType.DataTextField = "EmpType";
        ddlWagesType.DataValueField = "EmpType";
        ddlWagesType.DataBind();
    }

    private void Load_Data_Leader()
    {
        DataTable dt = new DataTable();
        SSQL = " Select * from MstLeader where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
        dt = objdata.RptEmployeeMultipleDetails(SSQL);
        ddlLeader.DataSource = dt;
        ddlLeader.DataValueField = "Name";
        ddlLeader.DataTextField = "Name";
        ddlLeader.DataBind();
        ddlLeader.Items.Insert(0, new ListItem("-Select-", "-Select-", true));

    }

    protected void ddlDepartment_SelectedIndexChanged(object sender, EventArgs e)
    {
        Load_Designation();
    }

    private void Load_Bank()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        DataTable DT = new DataTable();
        ddlBankName.Items.Clear();
        query = "Select *from MstBank";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        ddlBankName.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["BankName"] = "-Select-";
        dr["BankName"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        ddlBankName.DataTextField = "BankName";
        ddlBankName.DataValueField = "BankName";
        ddlBankName.DataBind();

        query = "Select *from MstBank where Default_Bank='Yes'";
        DT = objdata.RptEmployeeMultipleDetails(query);

        if (DT.Rows.Count != 0)
        {
            ddlBankName.SelectedValue = DT.Rows[0]["BankName"].ToString();
            //txtIFSC.Text = DT.Rows[0]["IFSCCode"].ToString();
            //txtBranch.Text = DT.Rows[0]["Branch"].ToString();
        }
        else
        {
            ddlBankName.SelectedValue = "-Select-";
            //txtIFSC.Text = "";
            //txtBranch.Text = "";
        }
    }

    private void Load_Unit()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        DataTable DT = new DataTable();
        ddlUnit.Items.Clear();
        query = "Select LocCode from Location_Mst where CompCode='" + SessionCcode + "'";
        //query = query + " And LocCode!='" + SessionLcode + "'";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        ddlUnit.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["LocCode"] = "-Select-";
        dr["LocCode"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        ddlUnit.DataTextField = "LocCode";
        ddlUnit.DataValueField = "LocCode";
        ddlUnit.DataBind();

    }

    private void Load_Recruitment()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        DataTable DT = new DataTable();
        txtRecruitmentName.Items.Clear();
        if (txtRecruitThrg.SelectedItem.Text == "Agent")
        {
            query = "Select AgentName as ROName from MstAgent";
        }
        else
        {
            query = "Select ROName from MstRecruitOfficer";
        }
        //query = query + " And LocCode!='" + SessionLcode + "'";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        txtRecruitmentName.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["ROName"] = "-Select-";
        dr["ROName"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        txtRecruitmentName.DataTextField = "ROName";
        txtRecruitmentName.DataValueField = "ROName";
        txtRecruitmentName.DataBind();

    }

    private void Load_AgentName()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        DataTable DT = new DataTable();
        txtAgentName.Items.Clear();

        query = "Select AgentName as ROName from MstAgent";

        //query = query + " And LocCode!='" + SessionLcode + "'";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        txtAgentName.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["ROName"] = "-Select-";
        dr["ROName"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        txtAgentName.DataTextField = "ROName";
        txtAgentName.DataValueField = "ROName";
        txtAgentName.DataBind();

    }

    private void Load_WorkingUnit()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        DataTable DT = new DataTable();
        ddlWorkingUnit.Items.Clear();
        query = "Select LocCode from Location_Mst where CompCode='" + SessionCcode + "'";
        //query = query + " And LocCode!='" + SessionLcode + "'";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        ddlWorkingUnit.DataSource = dtdsupp;
        ddlWorkingUnit.DataTextField = "LocCode";
        ddlWorkingUnit.DataValueField = "LocCode";
        ddlWorkingUnit.DataBind();


        ddlSalaryUnit.Items.Clear();
        ddlSalaryUnit.DataSource = dtdsupp;
        ddlSalaryUnit.DataTextField = "LocCode";
        ddlSalaryUnit.DataValueField = "LocCode";
        ddlSalaryUnit.DataBind();
    }

    private void Load_Taluk()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        DataTable DT = new DataTable();
        txtPermTaluk.Items.Clear();
        query = "Select *from MstTaluk";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        txtPermTaluk.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["Taluk"] = "-Select-";
        dr["Taluk"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        txtPermTaluk.DataTextField = "Taluk";
        txtPermTaluk.DataValueField = "Taluk";
        txtPermTaluk.DataBind();

        txtTempTaluk.Items.Clear();
        txtTempTaluk.DataSource = dtdsupp;
        txtTempTaluk.DataTextField = "Taluk";
        txtTempTaluk.DataValueField = "Taluk";
        txtTempTaluk.DataBind();
    }

    private void Load_District()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        DataTable DT = new DataTable();
        txtPermDist.Items.Clear();
        query = "Select *from MstDistrict";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        txtPermDist.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["District"] = "-Select-";
        dr["District"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        txtPermDist.DataTextField = "District";
        txtPermDist.DataValueField = "District";
        txtPermDist.DataBind();

        txtTempDist.Items.Clear();
        txtTempDist.DataSource = dtdsupp;
        txtTempDist.DataTextField = "District";
        txtTempDist.DataValueField = "District";
        txtTempDist.DataBind();
    }
    private void Load_State()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        DataTable DT = new DataTable();
        ddlState.Items.Clear();
        query = "Select *from MstState";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        ddlState.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["State"] = "-Select-";
        dr["State"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        ddlState.DataTextField = "State";
        ddlState.DataValueField = "State";
        ddlState.DataBind();

    }

    private void Load_Division()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        DataTable DT = new DataTable();
        ddlDivision.Items.Clear();
        query = "Select *from Division_Master where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        ddlDivision.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["Division"] = "-Select-";
        dr["Division"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        ddlDivision.DataTextField = "Division";
        ddlDivision.DataValueField = "Division";
        ddlDivision.DataBind();

    }

    protected void RdbPFEligible_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (RdbPFEligible.SelectedValue == "1")
        {
            txtPFNo.Enabled = true;
            txtPFDate.Enabled = true;
        }
        else
        {
            txtPFNo.Enabled = false;
            txtPFDate.Enabled = false;
        }
    }

    protected void RdbTDSEligible_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (RdbTDSEligible.SelectedValue == "1")
        {
            txtTDSPre.Enabled = true;
        }
        else

        {
            txtTDSPre.Enabled = false;
        }
    }
    protected void ddlRptingPersonID1_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataTable DT_Check = new DataTable();
        SSQL = "Select * from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        SSQL = SSQL + " And EmpNo='" + ddlRptingPersonID1.SelectedValue + "'";
        DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);

        if (DT_Check.Rows.Count != 0)
        {

            ddlRptingPerson1.Text = DT_Check.Rows[0]["FirstName"].ToString();

        }
    }
    protected void ddlRptingPersonID2_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlRptingPersonID1.SelectedValue == ddlRptingPersonID2.SelectedValue)
        {

            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Same Person Not Allowed!!');", true);

            ddlRptingPersonID2.SelectedItem.Text = "-Select-";
            ddlRptingPerson2.Text = "";
        }
        else
        {
            DataTable DT_Check = new DataTable();
            SSQL = "Select * from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
            SSQL = SSQL + " And EmpNo='" + ddlRptingPersonID2.SelectedValue + "'";
            DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT_Check.Rows.Count != 0)
            {

                ddlRptingPerson2.Text = DT_Check.Rows[0]["FirstName"].ToString();

            }
        }
    }
    protected void RdbESIEligible_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (RdbESIEligible.SelectedValue == "1")
        {
            txtESINo.Enabled = true;
            txtESIDate.Enabled = true;
        }
        else
        {
            txtESINo.Enabled = false;
            txtESIDate.Enabled = false;
        }
    }
    protected void rbtnSalaryThrough_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (rbtnSalaryThrough.SelectedValue == "1")
        {
            ddlBankName.Enabled = false;
            txtAccNo.Enabled = false;
        }
        else
        {
            ddlBankName.Enabled = true; ;
            txtAccNo.Enabled = true;
        }
    }
    public void AgeCalc()
    {
        try
        {
            if (txtDOB.Text != "")
            {
                int dt = System.DateTime.Now.Year;
                string date1Day = this.txtDOB.Text.Remove(2);
                string date1Month = this.txtDOB.Text.Substring(3, 2);
                string date1Year = this.txtDOB.Text.Substring(6);
                int date2year = Convert.ToInt32(date1Year.ToString());
                int datediff = dt - date2year;

                if (datediff >= 0)
                {
                    string age = Convert.ToString(datediff);
                    txtAge.Text = age.ToString();

                }
                else
                {
                    bool ErrFlag = false;
                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Give Valid Date');", true);
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Give Valid Date');", true);

                    ErrFlag = true;
                }
            }
            else
            {
                txtAge.Text = "";
            }
        }
        catch (Exception ex)
        {
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Give Valid Date');", true);
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Give Valid Date');", true);

        }

    }
    protected void txtDOB_TextChanged(object sender, EventArgs e)
    {
        AgeCalc();
    }
    protected void txtRecruitThrg_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlUnit.SelectedValue = "-Select-";
        txtRecruitMobile.Text = "";
        if (txtRecruitThrg.SelectedItem.Text == "Recruitment Officer")
        {
            lblRecruit.Visible = true;
            lblAgent.Visible = false;
            txtRecruitmentName.Enabled = true;
            txtRecruitMobile.Enabled = true;
            ddlUnit.Enabled = true;
            txtExistingEmpNo.Enabled = false;
            txtExistingEmpName.Enabled = false;
            txtRefParentsName.Enabled = false;
            txtRefMobileNo.Enabled = false;
        }
        else if (txtRecruitThrg.SelectedItem.Text == "Agent")
        {
            lblAgent.Visible = true;
            lblRecruit.Visible = false;
            txtRecruitmentName.Enabled = true;
            txtRecruitMobile.Enabled = true;
            ddlUnit.Enabled = true;
            txtExistingEmpNo.Enabled = false;
            txtExistingEmpName.Enabled = false;
            txtRefParentsName.Enabled = false;
            txtRefMobileNo.Enabled = false;
        }
        else if (txtRecruitThrg.SelectedItem.Text == "Existing Employee")
        {
            lblAgent.Visible = false;
            lblRecruit.Visible = true;
            txtRecruitmentName.Enabled = false;
            txtRecruitMobile.Enabled = false;
            ddlUnit.Enabled = true;
            txtExistingEmpNo.Enabled = true;
            txtExistingEmpName.Enabled = true;
            txtRefParentsName.Enabled = false;
            txtRefMobileNo.Enabled = false;
        }
        else if (txtRecruitThrg.SelectedItem.Text == "Parents")
        {
            lblAgent.Visible = false;
            lblRecruit.Visible = true;
            txtRecruitmentName.Enabled = false;
            txtRecruitMobile.Enabled = false;
            ddlUnit.Enabled = true;
            txtExistingEmpNo.Enabled = false;
            txtExistingEmpName.Enabled = false;
            txtRefParentsName.Enabled = true;
            txtRefMobileNo.Enabled = true;
        }
        else if (txtRecruitThrg.SelectedItem.Text == "Transfer")
        {
            lblAgent.Visible = false;
            lblRecruit.Visible = true;
            txtRecruitmentName.Enabled = false;
            txtRecruitMobile.Enabled = false;
            ddlUnit.Enabled = true;
            txtExistingEmpNo.Enabled = false;
            txtExistingEmpName.Enabled = false;
            txtRefParentsName.Enabled = false;
            txtRefMobileNo.Enabled = false;
        }
        else
        {
            lblRecruit.Visible = true;
            lblAgent.Visible = false;
            txtRecruitmentName.Enabled = false;
            txtRecruitMobile.Enabled = false;
            ddlUnit.Enabled = false;
            txtExistingEmpNo.Enabled = false;
            txtExistingEmpName.Enabled = false;
            txtRefParentsName.Enabled = false;
            txtRefMobileNo.Enabled = false;
        }
        Load_Recruitment();
    }

    protected void btnEmpSave_Click(object sender, EventArgs e)
    {
        string query = "";
        string PFNO = "";
        DataTable DT_Check = new DataTable();
        string SaveMode = "Insert";
        bool ErrFlag = false;
        string Employee_Save_Table = "";

        if (txtMachineID.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the MachineID..!');", true);
        }

        if (txtExistingCode.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the Existing Code..!');", true);
        }

        if (ddlDivision.SelectedValue == "-Select-")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the Division..!');", true);
        }
        if (ddlCategory.SelectedValue == "0")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the Category..!');", true);
        }

        if (ddlSubCategory.SelectedValue == "0")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the Sub Category..!');", true);
        }


        if (ddlShift.SelectedValue == "0")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the Shift..!');", true);
        }

        if (txtFirstName.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the FirstName..!');", true);
        }

        if (txtLastName.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the LastName..!');", true);
        }

        if (txtDOB.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter Date Of Birth..!');", true);
        }


        if (ddlGender.SelectedValue == "-Select-")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the Gender..!');", true);
        }

        if (txtDOJ.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter Date Of Joining..!');", true);
        }

        if (ddlDepartment.SelectedValue == "0")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the Department..!');", true);
        }

        if (ddlDesignation.SelectedValue == "0")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the Designation..!');", true);
        }


        if (txtEmpMobileNo.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the Mobile NO..!');", true);
        }


        if (ddlOTEligible.SelectedValue == "-Select-")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the OT Eligible..!');", true);
        }


        if (ddlWagesType.SelectedValue == "-Select-")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the Wages..!');", true);
        }

        else if (ddlWagesType.SelectedItem.Text.ToUpper() == "HOSTEL")
        {
            if (txtHostelRoom.Text == "")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the Room No..!');", true);
            }
            if (ddlWorkType.SelectedValue == "0")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the Work Type..!');", true);
            }
            if (ddlHostelExp.SelectedValue == "-Select-")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the Level..!');", true);
            }

        }

        if (ChkInsurance_Elgbl.Checked == true)
        {
            if (txtInssurance_Joining_Date.Text == "")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the Inssurance Joining Date In First Tab..!');", true);
            }
        }


        if (ddlWeekOff.SelectedValue == "0")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the Week OFF..!');", true);
        }

        if (RdbPFEligible.SelectedValue == "1")
        {
            if (txtPFNo.Text == "")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the PF No..!');", true);
            }
            if (txtPFDate.Text == "")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the PF Date..!');", true);
            }
        }

        if (RdbESIEligible.SelectedValue == "1")
        {
            if (txtESINo.Text == "")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the ESI No..!');", true);
            }
            if (txtESIDate.Text == "")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the ESI Date..!');", true);
            }
        }

        if (RdbTDSEligible.SelectedValue == "1")
        {
            if (txtTDSPre.Text == "")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the TDS Percentage..!');", true);
            }
        }

        if (ddlMartialStatus.SelectedValue == "0")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the Martial Status..!');", true);
        }

        if (ddlBloodGrp.SelectedValue == "-Select-")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the Blood Group..!');", true);
        }
        if (txtRecruitThrg.SelectedValue == "-Select-")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the Recruitment Through..!');", true);
        }
        //else if (txtRecruitThrg.SelectedValue == "Recruitment Officer")
        //{
        //    //if (txtRefType.SelectedValue == "-Select-")
        //    //{
        //    //    ErrFlag = true;
        //    //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the Referal Type..!');", true);

        //    //}
        //    //else if (txtRefType.SelectedValue == "Agent")
        //    //{
        //    //    if (txtAgentName.SelectedValue == "-Select-")
        //    //    {

        //    //        ErrFlag = true;
        //    //        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the Agent Name..!');", true);

        //    //    }

        //    //}
        //    //else if (txtRefType.SelectedValue == "Parent")
        //    //{
        //    //    if (txtRefParentsName.Text == "")
        //    //    {

        //    //        ErrFlag = true;
        //    //        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the Parents Name..!');", true);

        //    //    }
        //    //    if (txtRefMobileNo.Text == "")
        //    //    {
        //    //        ErrFlag = true;
        //    //        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the Referall Mobile No..!');", true);
        //    //    }
        //    //}
        //}


        if (ddlWorkType.SelectedItem.Text == "Confirmation")
        {
            if (txtConfirmation_Date.Text == "")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the Confirmation Date..!');", true);
            }
        }
        else
        {
            txtConfirmation_Date.Text = txtDOJ.Text;
        }

        //if (txtNominee.Text == "")
        //{
        //    ErrFlag = true;
        //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the Nominee..!');", true);
        //}


        //if (txtNomineeRelation.Text == "")
        //{
        //    ErrFlag = true;
        //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the Nominee Relationship..!');", true);
        //}

        if (txtFatherName.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the Fathers Name..!');", true);
        }


        if (txtParentMob1.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the Parents Mobile1..!');", true);
        }


        if (txtMotherName.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the Mothers Name..!');", true);
        }

        if (txtPermAddr.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the Permanent Address..!');", true);
        }


        //if (txtPermTaluk.SelectedValue == "-Select-")
        //{
        //    ErrFlag = true;
        //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the Permanent Taluk..!');", true);
        //}


        //if (txtPermDist.SelectedValue == "-Select-")
        //{
        //    ErrFlag = true;
        //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the Permanent District..!');", true);
        //}

        //if (ddlState.SelectedValue == "-Select-")
        //{
        //    ErrFlag = true;
        //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the State..!');", true);
        //}

        //if (txtTempTaluk.SelectedValue == "-Select-")
        //{
        //    ErrFlag = true;
        //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the Temp Taluk..!');", true);
        //}
        //if (txtTempDist.SelectedValue == "-Select-")
        //{
        //    ErrFlag = true;
        //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the Temp District..!');", true);
        //}

        //if (txtTempAddr.Text == "")
        //{
        //    ErrFlag = true;
        //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the Temp Address..!');", true);
        //}

        //if (txtIdenMark1.Text == "")
        //{
        //    ErrFlag = true;
        //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the IDMark1..!');", true);
        //}
        //if (txtIdenMark2.Text == "")
        //{
        //    ErrFlag = true;
        //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert(''Enter the IDMark2..!');", true);
        //}




        //if (ddlWagesType.SelectedItem.Text.ToUpper() == "HOSTEL")
        //{
        //    if (ddlWorkType.SelectedValue == "-Select-")
        //    {
        //        ErrFlag = true;
        //        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the Work Type..!');", true);
        //    }
        //    if (ddlHostelExp.SelectedValue == "-Select-")
        //    {
        //        ErrFlag = true;
        //        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the Level..!');", true);
        //    }
        //}

        //if (rbtnSalaryThrough.SelectedValue == "2")
        //{
        //    if (ddlBankName.SelectedValue == "-Select-")
        //    {
        //        ErrFlag = true;
        //        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the BankName..!');", true);
        //    }

        //    if (txtAccNo.Text == "")
        //    {
        //        ErrFlag = true;
        //        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the Account Number..!');", true);
        //    }
        //}



        if (!ErrFlag)
        {
            SSQL = "Select * from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
            SSQL = SSQL + " And EmpNo='" + txtMachineID.Text + "'";
            DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT_Check.Rows.Count != 0)
            {
                Employee_Save_Table = "Employee_Mst";
            }
            else
            {
                Employee_Save_Table = "Employee_Mst_New_Emp";
            }
        }

        if (!ErrFlag)
        {
            //Check Token No
            SSQL = "";
            SSQL = "Select * from Employee_Mst_New_Emp Where CompCode='" + SessionCcode + "'";
            SSQL = SSQL + " And LocCode='" + SessionLcode + "'";
            SSQL = SSQL + " And MachineID != '" + txtMachineID.Text + "' And ExistingCode = '" + txtExistingCode.Text + "'";
            DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            if (DT_Check.Rows.Count != 0)
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('This TOKEN NO Already Assign to Another Person...');", true);
                txtExistingCode.Focus();
            }

            //Check Token No
            SSQL = "";
            SSQL = "Select * from Employee_Mst Where CompCode='" + SessionCcode + "'";
            SSQL = SSQL + " And LocCode='" + SessionLcode + "'";
            SSQL = SSQL + " And MachineID != '" + txtMachineID.Text + "' And ExistingCode = '" + txtExistingCode.Text + "'";
            DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            if (DT_Check.Rows.Count != 0)
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('This TOKEN NO Already Assign to Another Person...');", true);
                txtExistingCode.Focus();
            }
        }

        if (!ErrFlag)
        {
            if (rbtnSalaryThrough.SelectedValue == "2")
            {
                //Check Bank Account No
                SSQL = "";
                SSQL = "Select * from Employee_Mst_New_Emp Where CompCode='" + SessionCcode + "'";
                SSQL = SSQL + " And LocCode='" + SessionLcode + "'";
                SSQL = SSQL + " And MachineID != '" + txtMachineID.Text + "' And ExistingCode != '" + txtExistingCode.Text + "'";
                SSQL = SSQL + " And AccountNo='" + txtAccNo.Text + "'";
                DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                //if (DT_Check.Rows.Count != 0)
                //{
                //    ErrFlag = true;
                //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('This ACCOUNT NO Already Assign to Another Person...');", true);
                //    txtAccNo.Focus();
                //}

                SSQL = "";
                SSQL = "Select * from Employee_Mst Where CompCode='" + SessionCcode + "'";
                SSQL = SSQL + " And LocCode='" + SessionLcode + "'";
                SSQL = SSQL + " And MachineID != '" + txtMachineID.Text + "' And ExistingCode != '" + txtExistingCode.Text + "'";
                SSQL = SSQL + " And AccountNo='" + txtAccNo.Text + "'";
                DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                //if (DT_Check.Rows.Count != 0)
                //{
                //    ErrFlag = true;
                //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('This ACCOUNT NO Already Assign to Another Person...');", true);
                //    txtAccNo.Focus();
                //}
            }
        }
        if (!ErrFlag)
        {
            if (RdbPFEligible.SelectedValue == "1")
            {
                PFNO = ddlPFCode.SelectedItem.Text + "/" + txtPFNo.Text;
                //Check PF NO

                SSQL = "";
                SSQL = "Select * from Employee_Mst_New_Emp Where CompCode='" + SessionCcode + "'";
                SSQL = SSQL + " And LocCode='" + SessionLcode + "'";
                SSQL = SSQL + " And MachineID != '" + txtMachineID.Text + "' And ExistingCode != '" + txtExistingCode.Text + "'";
                SSQL = SSQL + " And PFNo='" + txtPFNo.Text + "'";
                DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                if (DT_Check.Rows.Count != 0)
                {
                    ErrFlag = true;
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('This PF NO Already Assign to Another Person...');", true);
                    txtPFNo.Focus();
                }

                SSQL = "";
                SSQL = "Select * from Employee_Mst Where CompCode='" + SessionCcode + "'";
                SSQL = SSQL + " And LocCode='" + SessionLcode + "'";
                SSQL = SSQL + " And MachineID != '" + txtMachineID.Text + "' And ExistingCode != '" + txtExistingCode.Text + "'";
                SSQL = SSQL + " And PFNo='" + txtPFNo.Text + "'";
                DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                if (DT_Check.Rows.Count != 0)
                {
                    ErrFlag = true;
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('This PF NO Already Assign to Another Person...');", true);
                    txtPFNo.Focus();
                }
            }
        }

        if (!ErrFlag)
        {
            if (RdbESIEligible.SelectedValue == "1")
            {
                //Check ESI NO
                SSQL = "";
                SSQL = "Select * from Employee_Mst_New_Emp Where CompCode='" + SessionCcode + "'";
                SSQL = SSQL + " And LocCode='" + SessionLcode + "'";
                SSQL = SSQL + " And MachineID != '" + txtMachineID.Text + "' And ExistingCode != '" + txtExistingCode.Text + "'";
                SSQL = SSQL + " And ESINo='" + txtESINo.Text + "'";
                DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                if (DT_Check.Rows.Count != 0)
                {
                    ErrFlag = true;
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('This ESI NO Already Assign to Another Person...');", true);
                    txtPFNo.Focus();
                }

                SSQL = "";
                SSQL = "Select * from Employee_Mst Where CompCode='" + SessionCcode + "'";
                SSQL = SSQL + " And LocCode='" + SessionLcode + "'";
                SSQL = SSQL + " And MachineID != '" + txtMachineID.Text + "' And ExistingCode != '" + txtExistingCode.Text + "'";
                SSQL = SSQL + " And ESINo='" + txtESINo.Text + "'";
                DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                if (DT_Check.Rows.Count != 0)
                {
                    ErrFlag = true;
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('This ESI NO Already Assign to Another Person...');", true);
                    txtPFNo.Focus();
                }
            }
        }

        if (!ErrFlag)
        {
            //Machine ID Encrypt
            string StrMachine_ID_Encrypt = "";
            StrMachine_ID_Encrypt = UTF8Encryption(txtMachineID.Text);

            //check State 

            string Other_State = "";
            if (chkOtherState.Checked == true)
            {
                Other_State = "Yes";
            }
            else
            {
                Other_State = "No";
            }
            string Same_ASPermanent = "";
            if (chkSame.Checked == true)
            {
                Same_ASPermanent = "1";
            }
            else
            {
                Same_ASPermanent = "0";
            }


            //Adolescent
            string Adolescent_Val = "";
            if (chkAdolescent.Checked == true)
            {
                Adolescent_Val = "1";
            }
            else
            {
                Adolescent_Val = "0";
            }




            string Adolescent_Complete_Status = "";
            string Adolescent_Complete_Date = "";
            if (chkAdolescent.Checked == true)
            {
                if (chkAge18Complete.Checked == true)
                {
                    Adolescent_Complete_Status = "1";
                    Adolescent_Complete_Date = txtAge18Comp_Date.Text;
                }
                else
                {
                    Adolescent_Complete_Status = "";
                    Adolescent_Complete_Date = "";
                }
            }
            else
            {
                Adolescent_Complete_Status = "";
                Adolescent_Complete_Date = "";
            }

            string ExemptedStaff = "";
            if (chkExment.Checked == true)
            {
                ExemptedStaff = "1";
            }
            else
            {
                ExemptedStaff = "0";
            }

            string UNIT_Folder = "";
            string Doc_Folder = "";

            DataTable DT_Photo = new DataTable();
            string SS = "Select *from Photo_Path_Det";
            DT_Photo = objdata.RptEmployeeMultipleDetails(SS);

            string PhotoDet = "";
            if (DT_Photo.Rows.Count != 0)
            {
                PhotoDet = DT_Photo.Rows[0]["Photo_Path"].ToString();
            }
            //if (SessionLcode.ToUpper() == "UNIT I") { UNIT_Folder = "Emp_Scan/UNIT_I/"; }
            //if (SessionLcode.ToUpper() == "UNIT II") { UNIT_Folder = "Emp_Scan/UNIT_II/"; }
            //if (SessionLcode.ToUpper() == "UNIT III") { UNIT_Folder = "Emp_Scan/UNIT_III/"; }
            //if (SessionLcode.ToUpper() == "UNIT IV") { UNIT_Folder = "//SABA-PC/To Share/Narmatha/Emp_Scan/UNIT_IV/"; } //UNIT_Folder = "Emp_Scan/UNIT_IV/"; }

            if (SessionLcode.ToUpper() == "UNIT I") { UNIT_Folder = PhotoDet + "/UNIT_I/"; }
            if (SessionLcode.ToUpper() == "UNIT II") { UNIT_Folder = PhotoDet + "/UNIT_II/"; }
            if (SessionLcode.ToUpper() == "UNIT III") { UNIT_Folder = PhotoDet + "/UNIT_III/"; }
            if (SessionLcode.ToUpper() == "UNIT IV") { UNIT_Folder = PhotoDet + "/UNIT_IV/"; } //UNIT_Folder = "Emp_Scan/UNIT_IV/"; }


            string token_Name = txtTokenID.Text;




            string path_1 = UNIT_Folder;

            if (FileUpload1.HasFile)
            {
                Doc_Folder = "Photos/";
                string FileName = Path.GetFileName(FileUpload1.PostedFile.FileName);
                string Exten = Path.GetExtension(FileUpload1.PostedFile.FileName);

                //FileUpload1.SaveAs(Server.MapPath("~/" + path_1 + Doc_Folder + token_Name + Exten));
                FileUpload1.SaveAs((path_1 + Doc_Folder + token_Name + Exten));
            }

            if (FileUpload2.HasFile)
            {
                Doc_Folder = "ParentPhoto/";
                string FileName = Path.GetFileName(FileUpload2.PostedFile.FileName);
                string Exten = Path.GetExtension(FileUpload2.PostedFile.FileName);

                //FileUpload2.SaveAs(Server.MapPath("~/" + path_1 + Doc_Folder + token_Name + Exten));
                FileUpload2.SaveAs((path_1 + Doc_Folder + token_Name + Exten));
            }

            DataTable DT_Emp_Check = new DataTable();
            SSQL = "";
            SSQL = "Select * from " + Employee_Save_Table + " Where CompCode='" + SessionCcode + "'";
            SSQL = SSQL + " And LocCode='" + SessionLcode + "'";
            SSQL = SSQL + " And EmpNo='" + txtMachineID.Text + "'";
            DT_Emp_Check = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT_Emp_Check.Rows.Count != 0)
            {
                SSQL = "";
                SSQL = "Update " + Employee_Save_Table + " Set PFS='" + txtVPF.Text + "',CompCode='" + SessionCcode + "',LocCode='" + SessionLcode + "',TypeName='REGULAR',EmpPrefix='A',EmpNo='" + txtMachineID.Text + "'";
                SSQL = SSQL + ",ExistingCode='" + txtExistingCode.Text + "',MachineID='" + txtMachineID.Text + "',MachineID_Encrypt='" + StrMachine_ID_Encrypt + "',FirstName='" + txtFirstName.Text + "',LastName='" + txtLastName.Text + "',MiddleInitial='" + txtLastName.Text + "'";
                SSQL = SSQL + ",Gender='" + ddlGender.SelectedItem.Text + "',BirthDate='" + Convert.ToDateTime(txtDOB.Text).ToString("yyyy/MM/dd") + "',Age='" + txtAge.Text + "',MaritalStatus='" + ddlMartialStatus.SelectedItem.Text + "',ShiftType='" + ddlShift.SelectedItem.Text + "',CatName='" + ddlCategory.SelectedItem.Text + "',SubCatName='" + ddlSubCategory.SelectedItem.Text + "'";
                SSQL = SSQL + " ,DOJ='" + Convert.ToDateTime(txtDOJ.Text).ToString("yyyy/MM/dd") + "',DeptCode='" + ddlDepartment.SelectedValue + "',DeptName='" + ddlDepartment.SelectedItem.Text + "',Designation='" + ddlDesignation.SelectedItem.Text + "',Description='" + txtDescription.Text + "',Qualification='" + txtQulification.SelectedItem.Text + "',EmployeeMobile='" + txtEmpMobileNo.Text + "'";
                SSQL = SSQL + ",OTEligible='" + ddlOTEligible.SelectedItem.Text + "',Wages='" + ddlWagesType.SelectedItem.Text + "',Eligible_PF='" + RdbPFEligible.SelectedValue + "',PFNo='" + txtPFNo.Text + "',PFDOJ='" + txtPFDate.Text + "',Eligible_ESI='" + RdbESIEligible.SelectedValue + "',ESINo='" + txtESINo.Text + "',ESIDOJ='" + txtESIDate.Text + "'";
                SSQL = SSQL + ",UAN='" + txtUAN.Text + "',PF_Code='" + ddlPFCode.SelectedItem.Text + "',ESICode='" + ddlESICode.SelectedItem.Text + "',RoomNo='" + txtHostelRoom.Text + "',Vehicles_Type='" + ddlVehicleType.SelectedItem.Text + "',BusRoute='" + txtVillage.SelectedItem.Text + "',BusNo='" + txtBusNo.SelectedItem.Text + "',IsActive='" + dbtnActive.SelectedItem.Text + "',EmpStatus='ON ROLL'";
                SSQL = SSQL + ",DOR='" + txtReliveDate.Text + "',Reason='" + txtReason.SelectedValue + "',Emp_Permn_Date='" + txt480Days.Text + "',Certificate='" + txtCertificate.Text + "',WeekOff='" + ddlWeekOff.SelectedItem.Text + "',Salary_Through='" + rbtnSalaryThrough.SelectedValue + "'";

                if (rbtnSalaryThrough.SelectedValue == "1")
                {
                    //SSQL = SSQL + "'','','','',";
                    SSQL = SSQL + ",BankName='" + ddlBankName.SelectedItem.Text + "',IFSC_Code='" + txtIFSC.Text + "',BranchCode='" + txtBranch.Text + "',AccountNo='" + txtAccNo.Text + "'";
                }
                else
                {
                    SSQL = SSQL + ",BankName='" + ddlBankName.SelectedItem.Text + "',IFSC_Code='" + txtIFSC.Text + "',BranchCode='" + txtBranch.Text + "',AccountNo='" + txtAccNo.Text + "'";
                }

                SSQL = SSQL + ",BaseSalary='" + txtBasic.Text + "',VPF='" + txtVPF.Text + "',Alllowance1='" + txtAllowance1.Text + "',Alllowance2='" + txtAllowance2.Text + "',Deduction1='" + txtDeduction1.Text + "',Deduction2='" + txtDeduction2.Text + "'";
                SSQL = SSQL + ",OT_Salary='" + txtOTSal.Text + "',Nationality='" + txtNationality.Text + "',Religion='" + txtReligion.Text + "',Height='" + txtHeight.Text + "',Weight='" + txtWeight.Text + "',StdWrkHrs='" + txtStdWorkingHrs.Text + "',Calculate_Work_Hours='" + txtStdWorkingHrs.Text + "'";
                SSQL = SSQL + ",Handicapped='" + rbtnPhysically.SelectedItem.Text + "',Handicapped_Reason='" + txtPhyReason.Text + "',BloodGroup='" + ddlBloodGrp.SelectedItem.Text + "',RecuritmentThro='" + txtRecruitThrg.SelectedItem.Text + "'";
                SSQL = SSQL + ",RecuritmentUnit='" + ddlUnit.SelectedItem.Text + "',RecuriterName='" + txtRecruitmentName.SelectedItem.Text + "',RecutersMob='" + txtRecruitMobile.Text + "',ExistingEmpNo='" + txtExistingEmpNo.Text + "',ExistingEmpName='" + txtExistingEmpName.Text + "'";
                SSQL = SSQL + ",WorkingUnit='" + ddlWorkingUnit.SelectedItem.Text + "',SalaryUnit='" + ddlSalaryUnit.SelectedItem.Text + "',Grade='" + /*ddlGrade.SelectedItem.Text*/txtGrade.Text + "',Division='" + ddlDivision.SelectedItem.Text + "',Nominee='" + txtNominee.Text + "',FamilyDetails='" + txtFatherName.Text + "',ParentsPhone='" + txtParentMob1.Text + "'";
                SSQL = SSQL + ",MotnerName='" + txtMotherName.Text + "',parentsMobile='" + txtParentMob2.Text + "',GuardianName='" + txtGuardianName.Text + "',GuardianMobile='" + txtGuardianMobile.Text + "'";
                SSQL = SSQL + ",Address1='" + txtPermAddr.Text + "',Taluk_Perm='" + txtPermTaluk.SelectedItem.Text + "',Permanent_Dist='" + txtPermDist.SelectedItem.Text + "',StateName='" + ddlState.SelectedItem.Text + "',OtherState='" + Other_State + "'";
                SSQL = SSQL + ",SamepresentAddress='" + Same_ASPermanent + "',Taluk_Present='" + txtTempTaluk.SelectedItem.Text + "',Present_Dist='" + txtTempDist.SelectedItem.Text + "',Address2='" + txtTempAddr.Text + "'";
                SSQL = SSQL + ",IDMark1='" + txtIdenMark1.Text + "',IDMark2='" + txtIdenMark2.Text + "',RefParentsName='" + txtRefParentsName.Text + "',RefParentsMobile='" + txtRefMobileNo.Text + "',LeaveFrom='" + txtLeaveFrom.Text + "',LeaveTo='" + txtLeaveTo.Text + "',EmpLevel='" + ddlEmpLevel.SelectedItem.Text + "'";
                SSQL = SSQL + " LWF='" + rbllwf.SelectedItem.Text + ",Pensionscheme='" + rblPen.SelectedItem.Text + ",PeofeessionalTax='" + rblPro.SelectedItem.Text + "'";
                if (ddlEmpLevel.SelectedItem.Text == "Trainee")
                {
                    SSQL = SSQL + ",Training_Status='1'";
                }
                else if (ddlEmpLevel.SelectedItem.Text == "SemiSkilled")
                {
                    SSQL = SSQL + ",Training_Status='2'";
                }
                else if (ddlEmpLevel.SelectedItem.Text == "Skilled")
                {
                    SSQL = SSQL + ",Training_Status='3'";
                }
                else
                {
                    SSQL = SSQL + ",Training_Status=''";
                }
                SSQL = SSQL + ",Adolescent='" + Adolescent_Val + "',Adolescent_Status='',Adolescent_Completed='" + Adolescent_Complete_Status + "',Adolescent_Comple_Date='" + Adolescent_Complete_Date + "'";
                SSQL = SSQL + ",Created_By='" + SessionUserName + "',Created_Date=GetDate(),ReferalType='" + txtRefType.SelectedItem.Text + "',AgentName='" + txtAgentName.SelectedItem.Text + "',ExemptedStaff='" + ExemptedStaff + "',FormIObtained='" + txtFormIDate.Text + "',Community='" + ddlCommunity.SelectedItem.Text + "',NomineeRelation='" + txtNomineeRelation.Text + "'";
                SSQL = SSQL + ",Festival1='" + txtFestival1.Text + "',Days1='" + txtLeaveDays1.Text + "',LeaveFrom2='" + txtLeaveFrom2.Text + "',LeaveTo2='" + txtLeaveTo2.Text + "',Festival2='" + txtFestival2.Text + "',Days2='" + txtLeaveDays2.Text + "',CommAmount='" + txtCommissionAmt.Text + "'";
                SSQL = SSQL + ",PF_Goverment_Check='" + Rdp_PF_Goverment.SelectedValue + "'";

                if (ddlWagesType.SelectedItem.Text.ToUpper() != "HOSTEL")
                {
                    SSQL = SSQL + ",HostelExp='-Select-',WorkingType='" + ddlWorkType.SelectedValue + "',ExpNotes='" + txtExpNote.Text + "',PFNo_New='" + txtPFNo.Text + "'";
                    SSQL = SSQL + ",Inssurance_Elgbl='" + ChkInsurance_Elgbl.Checked + "',Inssurance_Join_Date='" + txtInssurance_Joining_Date.Text + "'";
                    SSQL = SSQL + ",Dayscholar_Vehicle='" + RdpDayscholar_Vehicle.SelectedValue + "',Account_Holder_Name='" + txtAccount_Holder_Name.Text + "',Basic_Sal_Part='" + txtBasic_Sal_Part.Text + "'";
                    SSQL = SSQL + ",DA_Sal_Part='" + txtDA_Sal_Part.Text + "',HRA_Sal_Part='" + txtHRA_Sal_Part.Text + "',WA_Sal_Part='" + txtWA_Sal_Part.Text + "',SPL_Allow_Part='" + txtSPL_Allow_Sal_Part.Text + "'";
                    SSQL = SSQL + ",Other_Allow_Part='" + txtOther_Allow_Sal_Part.Text + "',Eligible_TDS='" + RdbTDSEligible.SelectedValue + "',TDS_Perc='0'";
                    SSQL = SSQL + ",Confirmation_Date='" + txtConfirmation_Date.Text + "',Group_DOJ='" + txtGroup_DOJ.Text + "',Mail_ID='" + txtMail_ID_Emp.Text + "',Recruitment_Remarks='" + txtRecruitment_Remarks.Text + "'";
                }
                else
                {
                    SSQL = SSQL + ",HostelExp='" + ddlHostelExp.SelectedItem.Text + "',WorkingType='" + ddlWorkType.SelectedValue + "',ExpNotes='" + txtExpNote.Text + "',PFNo_New='" + txtPFNo.Text + "'";
                    SSQL = SSQL + ",Inssurance_Elgbl='" + ChkInsurance_Elgbl.Checked + "',Inssurance_Join_Date='" + txtInssurance_Joining_Date.Text + "',Dayscholar_Vehicle='" + RdpDayscholar_Vehicle.SelectedValue + "'";
                    SSQL = SSQL + ",Account_Holder_Name='" + txtAccount_Holder_Name.Text + "',Basic_Sal_Part='" + txtBasic_Sal_Part.Text + "',DA_Sal_Part='" + txtDA_Sal_Part.Text + "',HRA_Sal_Part='" + txtHRA_Sal_Part.Text + "'";
                    SSQL = SSQL + ",WA_Sal_Part='" + txtWA_Sal_Part.Text + "',SPL_Allow_Part='" + txtSPL_Allow_Sal_Part.Text + "',Other_Allow_Part='" + txtOther_Allow_Sal_Part.Text + "'";
                    SSQL = SSQL + ",Eligible_TDS='" + RdbTDSEligible.SelectedValue + "',TDS_Perc='0'";
                    SSQL = SSQL + ",Confirmation_Date='" + txtConfirmation_Date.Text + "',Group_DOJ='" + txtGroup_DOJ.Text + "',Mail_ID='" + txtMail_ID_Emp.Text + "',Recruitment_Remarks='" + txtRecruitment_Remarks.Text + "'";
                }

                SSQL = SSQL + ",VehicleNo='" + txtVehicleNo.Text + "',Report_Person_ID='" + ddlRptingPersonID1.SelectedValue + "',Report_Person_Name='" + ddlRptingPerson1.Text + "',Report_Person_ID1='" + ddlRptingPersonID2.SelectedValue + "',Report_Person_Name1='" + ddlRptingPerson2.Text + "'";
                SSQL = SSQL + ",ResignDate='" + txtResignationdate.Text + "',SubSection_ID='" + ddlSubSection.SelectedValue + "',SubSection_Name='" + ddlSubSection.SelectedItem.Text + "',Form_12_No='" + txtForm_12_No.Text + "',Leader='" + ddlLeader.SelectedValue + "',oldEmpno='" + txtoldempno.Text + "'";
                SSQL = SSQL + " ,LWF='" + rbllwf.SelectedItem.Text + "',Pensionscheme='" + rblPen.SelectedItem.Text + "',PeofeessionalTax='" + rblPro.SelectedItem.Text + "',mailid='" + txtmail.Text + "'";


                SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                SSQL = SSQL + " And MachineID='" + txtMachineID.Text + "'";

                objdata.RptEmployeeMultipleDetails(SSQL);
            }
            else
            {
                //SSQL = "";
                //SSQL = "Delete from " + Employee_Save_Table + " Where CompCode='" + SessionCcode + "'";
                //SSQL = SSQL + " And LocCode='" + SessionLcode + "'";
                //SSQL = SSQL + " And EmpNo='" + txtMachineID.Text + "'";
                //objdata.RptEmployeeMultipleDetails(SSQL);

                SSQL = "";
                SSQL = "Insert into " + Employee_Save_Table + " (PFS,CompCode,LocCode,TypeName,EmpPrefix,EmpNo";
                SSQL = SSQL + ",ExistingCode,MachineID,MachineID_Encrypt,FirstName,LastName,MiddleInitial";
                SSQL = SSQL + ",Gender,BirthDate,Age,MaritalStatus,ShiftType,CatName,SubCatName";
                SSQL = SSQL + " ,DOJ,DeptCode,DeptName,Designation,Description,Qualification,EmployeeMobile";
                SSQL = SSQL + ",OTEligible,Wages,Eligible_PF,PFNo,PFDOJ,Eligible_ESI,ESINo,ESIDOJ";
                SSQL = SSQL + ",UAN,PF_Code,ESICode,RoomNo,Vehicles_Type,BusRoute,BusNo,IsActive,EmpStatus";
                SSQL = SSQL + ",DOR,Reason,Emp_Permn_Date,Certificate,WeekOff,Salary_Through";
                SSQL = SSQL + ",BankName,IFSC_Code,BranchCode,AccountNo";
                SSQL = SSQL + ",BaseSalary,VPF,Alllowance1,Alllowance2,Deduction1,Deduction2";
                SSQL = SSQL + ",OT_Salary,Nationality,Religion,Height,Weight,StdWrkHrs,Calculate_Work_Hours";
                SSQL = SSQL + ",Handicapped,Handicapped_Reason,BloodGroup,RecuritmentThro";
                SSQL = SSQL + ",RecuritmentUnit,RecuriterName,RecutersMob,ExistingEmpNo,ExistingEmpName";
                SSQL = SSQL + ",WorkingUnit,SalaryUnit,Grade,Division,Nominee,FamilyDetails,ParentsPhone";
                SSQL = SSQL + ",MotnerName,parentsMobile,GuardianName,GuardianMobile";
                SSQL = SSQL + ",Address1,Taluk_Perm,Permanent_Dist,StateName,OtherState";
                SSQL = SSQL + ",SamepresentAddress,Taluk_Present,Present_Dist,Address2";
                SSQL = SSQL + ",IDMark1,IDMark2,RefParentsName,RefParentsMobile,LeaveFrom,LeaveTo,EmpLevel";
                SSQL = SSQL + ",Training_Status,Adolescent,Adolescent_Status,Adolescent_Completed,Adolescent_Comple_Date";
                SSQL = SSQL + ",Created_By,Created_Date,ReferalType,AgentName,ExemptedStaff,FormIObtained,Community,NomineeRelation";
                SSQL = SSQL + ",Festival1,Days1,LeaveFrom2,LeaveTo2,Festival2,Days2,CommAmount,";
                SSQL = SSQL + " HostelExp,WorkingType,ExpNotes,PFNo_New";
                SSQL = SSQL + ",Inssurance_Elgbl,Inssurance_Join_Date,Dayscholar_Vehicle,Account_Holder_Name,Basic_Sal_Part,DA_Sal_Part";
                SSQL = SSQL + ",HRA_Sal_Part,WA_Sal_Part,SPL_Allow_Part,Other_Allow_Part,Eligible_TDS,TDS_Perc,PF_Goverment_Check";
                SSQL = SSQL + ",Confirmation_Date,Group_DOJ,Mail_ID,Recruitment_Remarks,VehicleNo,Report_Person_ID,Report_Person_Name,Report_Person_ID1,Report_Person_Name1,ResignDate,SubSection_ID,SubSection_Name,Form_12_No,New_Password,Leader";
                SSQL = SSQL += " ,oldEmpno,LWF,Pensionscheme,PeofeessionalTax";
                SSQL = SSQL += ") Values ( ";
                SSQL = SSQL + "'" + txtVPF.Text + "','" + SessionCcode + "','" + SessionLcode + "','REGULAR','A',";
                SSQL = SSQL + "'" + txtMachineID.Text + "','" + txtExistingCode.Text + "','" + txtMachineID.Text + "','" + StrMachine_ID_Encrypt + "',";
                SSQL = SSQL + "'" + txtFirstName.Text + "','" + txtLastName.Text + "','" + txtLastName.Text + "',";
                SSQL = SSQL + "'" + ddlGender.SelectedItem.Text + "','" + Convert.ToDateTime(txtDOB.Text).ToString("yyyy/MM/dd") + "',";
                SSQL = SSQL + "'" + txtAge.Text + "','" + ddlMartialStatus.SelectedItem.Text + "','" + ddlShift.SelectedItem.Text + "',";
                SSQL = SSQL + "'" + ddlCategory.SelectedItem.Text + "','" + ddlSubCategory.SelectedItem.Text + "',";
                SSQL = SSQL + "'" + Convert.ToDateTime(txtDOJ.Text).ToString("yyyy/MM/dd") + "','" + ddlDepartment.SelectedValue + "',";
                SSQL = SSQL + "'" + ddlDepartment.SelectedItem.Text + "','" + ddlDesignation.SelectedItem.Text + "','" + txtDescription.Text + "',";
                SSQL = SSQL + "'" + txtQulification.SelectedItem.Text + "','" + txtEmpMobileNo.Text + "','" + ddlOTEligible.SelectedItem.Text + "',";
                SSQL = SSQL + "'" + ddlWagesType.SelectedItem.Text + "','" + RdbPFEligible.SelectedValue + "','" + txtPFNo.Text + "',";
                SSQL = SSQL + "'" + txtPFDate.Text + "','" + RdbESIEligible.SelectedValue + "','" + txtESINo.Text + "','" + txtESIDate.Text + "',";
                SSQL = SSQL + "'" + txtUAN.Text + "','" + ddlPFCode.SelectedItem.Text + "','" + ddlESICode.SelectedItem.Text + "',";
                SSQL = SSQL + "'" + txtHostelRoom.Text + "','" + ddlVehicleType.SelectedItem.Text + "','" + txtVillage.SelectedItem.Text + "',";
                SSQL = SSQL + "'" + txtBusNo.SelectedItem.Text + "','" + dbtnActive.SelectedItem.Text + "','ON ROLL','" + txtReliveDate.Text + "',";
                SSQL = SSQL + "'" + txtReason.SelectedValue + "','" + txt480Days.Text + "','" + txtCertificate.Text + "','" + ddlWeekOff.SelectedItem.Text + "',";
                SSQL = SSQL + "'" + rbtnSalaryThrough.SelectedValue + "',";
                if (rbtnSalaryThrough.SelectedValue == "1")
                {
                    //SSQL = SSQL + "'','','','',";
                    SSQL = SSQL + "'" + ddlBankName.SelectedItem.Text + "','" + txtIFSC.Text + "','" + txtBranch.Text + "','" + txtAccNo.Text + "',";
                }
                else
                {
                    SSQL = SSQL + "'" + ddlBankName.SelectedItem.Text + "','" + txtIFSC.Text + "','" + txtBranch.Text + "','" + txtAccNo.Text + "',";
                }
                SSQL = SSQL + "'" + txtBasic.Text + "','" + txtVPF.Text + "','" + txtAllowance1.Text + "','" + txtAllowance2.Text + "',";
                SSQL = SSQL + "'" + txtDeduction1.Text + "','" + txtDeduction2.Text + "','" + txtOTSal.Text + "','" + txtNationality.Text + "',";
                SSQL = SSQL + "'" + txtReligion.Text + "','" + txtHeight.Text + "','" + txtWeight.Text + "','" + txtStdWorkingHrs.Text + "','" + txtStdWorkingHrs.Text + "',";
                SSQL = SSQL + "'" + rbtnPhysically.SelectedItem.Text + "','" + txtPhyReason.Text + "','" + ddlBloodGrp.SelectedItem.Text + "',";
                SSQL = SSQL + "'" + txtRecruitThrg.SelectedItem.Text + "','" + ddlUnit.SelectedItem.Text + "','" + txtRecruitmentName.SelectedItem.Text + "',";
                SSQL = SSQL + "'" + txtRecruitMobile.Text + "','" + txtExistingEmpNo.Text + "','" + txtExistingEmpName.Text + "',";
                SSQL = SSQL + "'" + ddlWorkingUnit.SelectedItem.Text + "','" + ddlSalaryUnit.SelectedItem.Text + "','" + /*ddlGrade.SelectedItem.Text*/ txtGrade.Text + "',";
                SSQL = SSQL + "'" + ddlDivision.SelectedItem.Text + "','" + txtNominee.Text + "','" + txtFatherName.Text + "','" + txtParentMob1.Text + "',";
                SSQL = SSQL + "'" + txtMotherName.Text + "','" + txtParentMob2.Text + "','" + txtGuardianName.Text + "','" + txtGuardianMobile.Text + "',";
                SSQL = SSQL + "'" + txtPermAddr.Text + "','" + txtPermTaluk.SelectedItem.Text + "','" + txtPermDist.SelectedItem.Text + "',";
                SSQL = SSQL + "'" + ddlState.SelectedItem.Text + "','" + Other_State + "','" + Same_ASPermanent + "',";
                SSQL = SSQL + "'" + txtTempTaluk.SelectedItem.Text + "','" + txtTempDist.SelectedItem.Text + "','" + txtTempAddr.Text + "',";
                SSQL = SSQL + "'" + txtIdenMark1.Text + "','" + txtIdenMark2.Text + "','" + txtRefParentsName.Text + "','" + txtRefMobileNo.Text + "',";
                SSQL = SSQL + "'" + txtLeaveFrom.Text + "','" + txtLeaveTo.Text + "','" + ddlEmpLevel.SelectedItem.Text + "',";
                if (ddlEmpLevel.SelectedItem.Text == "Trainee")
                {
                    SSQL = SSQL + "'1',";
                }
                else if (ddlEmpLevel.SelectedItem.Text == "SemiSkilled")
                {
                    SSQL = SSQL + "'2',";
                }
                else if (ddlEmpLevel.SelectedItem.Text == "Skilled")
                {
                    SSQL = SSQL + "'3',";
                }
                else
                {
                    SSQL = SSQL + "'',";
                }

                SSQL = SSQL + "'" + Adolescent_Val + "','','" + Adolescent_Complete_Status + "','" + Adolescent_Complete_Date + "',";
                SSQL = SSQL + "'" + SessionUserName + "',GetDate()";
                SSQL = SSQL + ",'" + txtRefType.SelectedItem.Text + "','" + txtAgentName.SelectedItem.Text + "'";
                SSQL = SSQL + ",'" + ExemptedStaff + "','" + txtFormIDate.Text + "','" + ddlCommunity.SelectedItem.Text + "'";
                SSQL = SSQL + ",'" + txtNomineeRelation.Text + "'";
                SSQL = SSQL + ",'" + txtFestival1.Text + "','" + txtLeaveDays1.Text + "','" + txtLeaveFrom2.Text + "'";
                SSQL = SSQL + ",'" + txtLeaveTo2.Text + "','" + txtFestival2.Text + "','" + txtLeaveDays2.Text + "','" + txtCommissionAmt.Text + "'";
                if (ddlWagesType.SelectedItem.Text.ToUpper() != "HOSTEL")
                {
                    SSQL = SSQL + ",'-Select-','" + ddlWorkType.SelectedValue + "','" + txtExpNote.Text + "','" + txtPFNo.Text + "' ";
                    SSQL = SSQL + ",'" + ChkInsurance_Elgbl.Checked + "','" + txtInssurance_Joining_Date.Text + "'";
                    SSQL = SSQL + ",'" + RdpDayscholar_Vehicle.SelectedValue + "','" + txtAccount_Holder_Name.Text + "','" + txtBasic_Sal_Part.Text + "'";
                    SSQL = SSQL + ",'" + txtDA_Sal_Part.Text + "','" + txtHRA_Sal_Part.Text + "','" + txtWA_Sal_Part.Text + "','" + txtSPL_Allow_Sal_Part.Text + "'";
                    SSQL = SSQL + ",'" + txtOther_Allow_Sal_Part.Text + "','" + RdbTDSEligible.SelectedValue + "','0','" + Rdp_PF_Goverment.SelectedValue + "'";
                    SSQL = SSQL + ",'" + txtConfirmation_Date.Text + "','" + txtGroup_DOJ.Text + "','" + txtMail_ID_Emp.Text + "','" + txtRecruitment_Remarks.Text + "'";
                }
                else
                {
                    SSQL = SSQL + ",'" + ddlHostelExp.SelectedItem.Text + "','" + ddlWorkType.SelectedValue + "','" + txtExpNote.Text + "','" + txtPFNo.Text + "'";
                    SSQL = SSQL + ",'" + ChkInsurance_Elgbl.Checked + "','" + txtInssurance_Joining_Date.Text + "','" + RdpDayscholar_Vehicle.SelectedValue + "'";
                    SSQL = SSQL + ",'" + txtAccount_Holder_Name.Text + "','" + txtBasic_Sal_Part.Text + "','" + txtDA_Sal_Part.Text + "','" + txtHRA_Sal_Part.Text + "'";
                    SSQL = SSQL + ",'" + txtWA_Sal_Part.Text + "','" + txtSPL_Allow_Sal_Part.Text + "','" + txtOther_Allow_Sal_Part.Text + "',";
                    SSQL = SSQL + " '" + RdbTDSEligible.SelectedValue + "','0','" + Rdp_PF_Goverment.SelectedValue + "'";
                    SSQL = SSQL + ",'" + txtConfirmation_Date.Text + "','" + txtGroup_DOJ.Text + "','" + txtMail_ID_Emp.Text + "','" + txtRecruitment_Remarks.Text + "'";
                }
                SSQL = SSQL + ",'" + txtVehicleNo.Text + "','" + ddlRptingPersonID1.SelectedValue + "','" + ddlRptingPerson1.Text + "','" + ddlRptingPersonID2.SelectedValue + "','" + ddlRptingPerson2.Text + "','" + txtResignationdate.Text + "'";
                SSQL = SSQL + ",'" + ddlSubSection.SelectedValue + "','" + ddlSubSection.SelectedItem.Text + "','" + txtForm_12_No.Text + "','" + txtDOB.Text + "','" + ddlLeader.SelectedValue + "','" + txtoldempno.Text + "',";
                SSQL = SSQL + " ,'" + rbllwf.SelectedItem.Text + "','" + rblPen.SelectedItem.Text + "','" + rblPro.SelectedItem.Text + "')";

                objdata.RptEmployeeMultipleDetails(SSQL);

            }

            //Schedule Leave start
            DataTable DT_Schedule = new DataTable();

            SSQL = "Select *from ScheduleLeaveDet Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
            SSQL = SSQL + " And MachineID='" + txtMachineID.Text + "'";
            DT_Schedule = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT_Schedule.Rows.Count != 0)
            {
                SSQL = "Delete from ScheduleLeaveDet Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                SSQL = SSQL + " And MachineID='" + txtMachineID.Text + "'";
                objdata.RptEmployeeMultipleDetails(SSQL);
            }


            if (txtLeaveFrom.Text != "" && txtLeaveTo.Text != "")
            {
                SSQL = "";
                SSQL = "Insert into ScheduleLeaveDet(CompCode,LocCode,MachineID,LeaveFrom,LeaveTo,FestivalName,LeaveDays)Values ( ";
                SSQL = SSQL + "'" + SessionCcode + "','" + SessionLcode + "','" + txtMachineID.Text + "',";
                SSQL = SSQL + "'" + txtLeaveFrom.Text + "','" + txtLeaveTo.Text + "','" + txtFestival1.Text + "','" + txtLeaveDays1.Text + "')";
                objdata.RptEmployeeMultipleDetails(SSQL);
            }

            if (txtLeaveFrom2.Text != "" && txtLeaveTo2.Text != "")
            {
                SSQL = "";
                SSQL = "Insert into ScheduleLeaveDet(CompCode,LocCode,MachineID,LeaveFrom,LeaveTo,FestivalName,LeaveDays)Values ( ";
                SSQL = SSQL + "'" + SessionCcode + "','" + SessionLcode + "','" + txtMachineID.Text + "',";
                SSQL = SSQL + "'" + txtLeaveFrom2.Text + "','" + txtLeaveTo2.Text + "','" + txtFestival2.Text + "','" + txtLeaveDays2.Text + "')";
                objdata.RptEmployeeMultipleDetails(SSQL);
            }

            //Schedule Leave end



            //Commission 

            //if (txtRecruitThrg.SelectedItem.Text == "Recruitment Officer")
            //{
            //    DataTable DT_Comm = new DataTable();
            //    string CommAmt = "0";
            //    //Get Commission Amt=
            //    if (txtCommissionAmt.Text.ToString() != "0" && txtCommissionAmt.Text.ToString() != "0.00" && txtCommissionAmt.Text.ToString() != "0.0" && txtCommissionAmt.Text.ToString() != "")
            //    {
            //        CommAmt = txtCommissionAmt.Text;
            //    }
            //    else
            //    {
            //        if (txtRefType.SelectedItem.Text == "Agent")
            //        {
            //            SSQL = "Select * from MstAgent where AgentName='" + txtAgentName.SelectedItem.Text + "'";
            //            DT_Comm = objdata.RptEmployeeMultipleDetails(query);
            //            if (DT_Comm.Rows.Count != 0)
            //            {
            //                txtCommissionAmt.Text = DT_Comm.Rows[0]["Commission"].ToString();
            //                CommAmt = txtCommissionAmt.Text;
            //            }
            //        }
            //        else if (txtRefType.SelectedItem.Text == "Parent")
            //        {
            //            SSQL = "Select * from Commission_Parent_Mst where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
            //            DT_Comm = objdata.RptEmployeeMultipleDetails(query);
            //            if (DT_Comm.Rows.Count != 0)
            //            {
            //                txtCommissionAmt.Text = DT_Comm.Rows[0]["Commission_Amt"].ToString();
            //                CommAmt = txtCommissionAmt.Text;
            //            }
            //        }
            //        else
            //        {
            //            CommAmt = txtCommissionAmt.Text;
            //        }
            //    }

            //    SSQL = "Select *from Commission_Transaction_Ledger Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
            //    SSQL = SSQL + " And Comm_Trans_No='" + txtMachineID.Text + "'";
            //    DT_Comm = objdata.RptEmployeeMultipleDetails(SSQL);
            //    if (DT_Comm.Rows.Count == 0)
            //    {
            //        SSQL = "Insert into Commission_Transaction_Ledger(CompCode,LocCode,TransDate,ReferalType,";
            //        SSQL = SSQL + "ReferalName,Credit,Debit,FormType,Comm_Trans_No,Token_No)Values ( ";
            //        SSQL = SSQL + "'" + SessionCcode + "','" + SessionLcode + "',convert(varchar(10), getdate(), 103),'" + txtRefType.SelectedItem.Text + "',";
            //        if (txtRefType.SelectedItem.Text == "Agent")
            //        {
            //            SSQL = SSQL + "'" + txtAgentName.SelectedItem.Text + "',";
            //        }
            //        else if (txtRefType.SelectedItem.Text == "Parent")
            //        {
            //            SSQL = SSQL + "'" + txtRefParentsName.Text + "',";
            //        }
            //        SSQL = SSQL + "'" + CommAmt + "','0','EmployeeMst','" + txtMachineID.Text + "','" + txtExistingCode.Text + "')";
            //        objdata.RptEmployeeMultipleDetails(SSQL);
            //    }
            //}


            //Employee Level

            if (Employee_Save_Table == "Employee_Mst")
            {
                if (ddlEmpLevel.SelectedItem.Text == "SemiSkilled")
                {
                    DataTable DT_Level = new DataTable();

                    SSQL = "Select *from Training_Level_Change where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
                    SSQL = SSQL + " And EmpNo='" + txtMachineID.Text + "'";
                    DT_Level = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_Level.Rows.Count == 0)
                    {
                        query = "insert into Training_Level_Change(Ccode,Lcode,EmpNo,MachineID,ExistingCode,";
                        query = query + "Training_Level,Level_Date)values('" + SessionCcode + "','" + SessionLcode + "',";
                        query = query + "'" + txtMachineID.Text + "','" + txtMachineID.Text + "',";
                        query = query + "'" + txtExistingCode.Text + "','SemiSkilled',convert(varchar,GETDATE(),103))";
                        objdata.RptEmployeeMultipleDetails(query);
                    }
                }
            }



            //Emp Status Update
            string Emp_Status = "";
            if (Employee_Save_Table == "Employee_Mst_New_Emp")
            {
                Emp_Status = "Pending";
            }
            else
            {
                Emp_Status = "Completed";
            }

            DataTable EmpStatus = new DataTable();
            SSQL = "Select * from Employee_Mst_Status where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
            SSQL = SSQL + " And MachineID='" + txtMachineID.Text + "'";
            EmpStatus = objdata.RptEmployeeMultipleDetails(SSQL);
            if (EmpStatus.Rows.Count != 0)
            {
                //Update
                SSQL = "Update Employee_Mst_Status set Token_No='" + txtExistingCode.Text + "',Emp_Status='" + Emp_Status + "',Cancel_Reson='' where";
                SSQL = SSQL + " CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And MachineID='" + txtMachineID.Text + "'";
                objdata.RptEmployeeMultipleDetails(SSQL);

            }
            else
            {
                //Insert
                SSQL = "Insert Into Employee_Mst_Status(CompCode,LocCode,Token_No,MachineID,Emp_Status,Cancel_Reson)";
                SSQL = SSQL + " Values('" + SessionCcode + "','" + SessionLcode + "','" + txtExistingCode.Text + "','" + txtMachineID.Text + "','" + Emp_Status + "','')";
                objdata.RptEmployeeMultipleDetails(SSQL);
                //InsertDeleteUpdate_Lunch_Server(SSQL)
            }

            DataTable doc_Dt = new DataTable();
            SSQL = "Select * from Employee_Doc_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
            SSQL = SSQL + " And ExistingCode='" + txtExistingCode.Text + "'";
            doc_Dt = objdata.RptEmployeeMultipleDetails(SSQL);

            if (doc_Dt.Rows.Count != 0)
            {
                SSQL = "";
                SSQL = "Delete from Employee_Doc_Mst Where CompCode='" + SessionCcode + "'";
                SSQL = SSQL + " And LocCode='" + SessionLcode + "'";
                SSQL = SSQL + " And ExistingCode='" + txtExistingCode.Text + "'";
                objdata.RptEmployeeMultipleDetails(SSQL);
            }

            DataTable dt = new DataTable();
            dt = (DataTable)ViewState["ItemTable"];
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                query = "Insert Into Employee_Doc_Mst(CompCode,LocCode,EmpNo,ExistingCode,DocType,DocNo,";
                query = query + "Created_By,Created_Date) Values('" + SessionCcode + "',";
                query = query + " '" + SessionLcode + "','" + txtMachineID.Text + "','" + txtExistingCode.Text + "',";
                query = query + " '" + dt.Rows[i]["DocType"].ToString() + "','" + dt.Rows[i]["DocNo"].ToString() + "',";
                query = query + " '" + SessionUserName + "',GetDate())";
                objdata.RptEmployeeMultipleDetails(query);
            }


            query = "delete from Adolcent_Emp_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
            query = query + " And ExistingCode='" + txtExistingCode.Text + "'";
            objdata.RptEmployeeMultipleDetails(query);

            DataTable dt1 = new DataTable();
            dt1 = (DataTable)ViewState["CertTable"];
            for (int i = 0; i < dt1.Rows.Count; i++)
            {
                query = "Insert Into Adolcent_Emp_Det(CompCode,LocCode,ExistingCode,MachineID,BirthDate,BirthDate_Str,";
                query = query + "Certificate_No,Certificate_Date,Certificate_Date_Str,Next_Due_Date,Next_Due_Date_Str,";
                query = query + "Certificate_Type,Remarks) Values('" + SessionCcode + "',";
                query = query + " '" + SessionLcode + "','" + txtExistingCode.Text + "','" + txtMachineID.Text + "',";
                query = query + "convert(datetime,'" + Convert.ToDateTime(txtDOB.Text).ToString("dd/MM/yyyy") + "',103),'" + txtDOB.Text + "',";
                query = query + "'" + dt1.Rows[i]["Certificate_No"].ToString() + "',";
                query = query + "convert(datetime,'" + Convert.ToDateTime(dt1.Rows[i]["Certificate_Date_Str"].ToString()).ToString("dd/MM/yyyy") + "',103),";
                query = query + "'" + dt1.Rows[i]["Certificate_Date_Str"].ToString() + "',";
                query = query + "convert(datetime,'" + Convert.ToDateTime(dt1.Rows[i]["Next_Due_Date_Str"].ToString()).ToString("dd/MM/yyyy") + "',103),";
                query = query + "'" + dt1.Rows[i]["Next_Due_Date_Str"].ToString() + "',";
                query = query + " '" + dt1.Rows[i]["Certificate_Type"].ToString() + "','" + dt1.Rows[i]["Remarks"].ToString() + "')";
                objdata.RptEmployeeMultipleDetails(query);
            }


            query = "delete from Employee_ExpDet_Mst where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "'";
            query = query + " And ExistingCode='" + txtExistingCode.Text + "'";
            objdata.RptEmployeeMultipleDetails(query);

            DataTable dtEmpExpDet = new DataTable();

            dtEmpExpDet = (DataTable)ViewState["EmpExpDet"];

            for (int i = 0; i < dtEmpExpDet.Rows.Count; i++)
            {
                SSQL = "Insert Into Employee_ExpDet_Mst(CCode,LCode,EmpNo,ExistingCode,CompanyName,Designation,FromDate,ToDate,";
                SSQL = SSQL + " WorkingYear,Remarks,UserName,CreateOn)values('" + SessionCcode + "','" + SessionLcode + "',";
                SSQL = SSQL + " '" + txtExistingCode.Text + "','" + txtMachineID.Text + "','" + dtEmpExpDet.Rows[i]["CompanyName"].ToString() + "',";
                SSQL = SSQL + " '" + dtEmpExpDet.Rows[i]["Designation"].ToString() + "','" + dtEmpExpDet.Rows[i]["FDate"].ToString() + "',";
                SSQL = SSQL + "'" + dtEmpExpDet.Rows[i]["TDate"].ToString() + "','" + dtEmpExpDet.Rows[i]["NoOfYear"].ToString() + "',";
                SSQL = SSQL + " '" + dtEmpExpDet.Rows[i]["Remarks"].ToString() + "','" + SessionUserName + "',GetDate())";

                objdata.RptEmployeeMultipleDetails(SSQL);
            }

            query = "delete from Employee_EduDet_Mst where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "'";
            query = query + " And ExistingCode='" + txtExistingCode.Text + "'";

            objdata.RptEmployeeMultipleDetails(query);

            DataTable dtEmpEduDet = new DataTable();
            dtEmpEduDet = (DataTable)ViewState["EmpEduDet"];
            for (int i = 0; i < dtEmpEduDet.Rows.Count; i++)
            {
                SSQL = "Insert Into Employee_EduDet_Mst(CCode,LCode,EmpNo,ExistingCode,InstituteName,CourseName,YearofPassing,";
                SSQL = SSQL + " Precentage,Remarks,UserName,CreateOn)values('" + SessionCcode + "','" + SessionLcode + "',";
                SSQL = SSQL + " '" + txtMachineID.Text + "','" + txtExistingCode.Text + "',";
                SSQL = SSQL + " '" + dtEmpEduDet.Rows[i]["InstituteName"].ToString() + "','" + dtEmpEduDet.Rows[i]["CourseName"].ToString() + "',";
                SSQL = SSQL + " '" + dtEmpEduDet.Rows[i]["PassingYear"].ToString() + "','" + dtEmpEduDet.Rows[i]["Precentage"].ToString() + "',";
                SSQL = SSQL + " '" + dtEmpEduDet.Rows[i]["Remarks"].ToString() + "','" + SessionUserName + "',GetDate())";

                objdata.RptEmployeeMultipleDetails(SSQL);
            }

            //Family Member Details
            query = "delete from Employee_Family_Members_Det where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "'";
            query = query + " And ExistingCode='" + txtExistingCode.Text + "'";
            objdata.RptEmployeeMultipleDetails(query);

            DataTable dtEmpFamilyDet = new DataTable();

            dtEmpFamilyDet = (DataTable)ViewState["Family_Member_Table"];

            for (int i = 0; i < dtEmpFamilyDet.Rows.Count; i++)
            {
                SSQL = "Insert Into Employee_Family_Members_Det(CCode,LCode,EmpNo,ExistingCode,Member_Name,Member_DOB,Member_Age,Relationship,";
                SSQL = SSQL + " Member_Mobile_No,Member_Nominee,Member_Nominee_Per,UserName,CreateOn)values('" + SessionCcode + "','" + SessionLcode + "',";
                SSQL = SSQL + " '" + txtMachineID.Text + "','" + txtExistingCode.Text + "','" + dtEmpFamilyDet.Rows[i]["Member_Name"].ToString() + "',";
                SSQL = SSQL + " '" + dtEmpFamilyDet.Rows[i]["Member_DOB"].ToString() + "','" + dtEmpFamilyDet.Rows[i]["Member_Age"].ToString() + "',";
                SSQL = SSQL + " '" + dtEmpFamilyDet.Rows[i]["Relationship"].ToString() + "','" + dtEmpFamilyDet.Rows[i]["Member_Mobile_No"].ToString() + "',";
                SSQL = SSQL + " '" + dtEmpFamilyDet.Rows[i]["Member_Nominee"].ToString() + "','" + dtEmpFamilyDet.Rows[i]["Member_Nominee_Per"].ToString() + "',";
                SSQL = SSQL + " '" + SessionUserName + "',GetDate())";

                objdata.RptEmployeeMultipleDetails(SSQL);
            }

            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Employee Details Saved Successfully..!');", true);
            Session.Remove("MachineID");
            Clear_All_Field();
            //Response.Redirect("Employee_Main.aspx");
        }
    }

    protected void txtMachineID_TextChanged(object sender, EventArgs e)
    {

        txtTokenID.Text = txtMachineID.Text;

        //DataTable DT = new DataTable();

        //SSQL = "Select * from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        //SSQL = SSQL + " And EmpNo='" + txtMachineID.Text + "'";
        //DT = objdata.RptEmployeeMultipleDetails(SSQL);

        //if (DT.Rows.Count == 0)
        //{
        //    SSQL = "Select * from Employee_Mst_New_Emp where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        //    SSQL = SSQL + " And EmpNo='" + txtMachineID.Text + "'";
        //    DT = objdata.RptEmployeeMultipleDetails(SSQL);

        //    if (DT.Rows.Count != 0)
        //    {
        //        txtMachineID.Text = "";
        //        txtTokenID.Text = "";
        //        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Already Employee No Exists!');", true);
        //    }
        //    else
        //    {
        //        txtTokenID.Text = txtMachineID.Text;
        //    }

        //}
        //else
        //{
        //    txtTokenID.Text = "";
        //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Already Employee No Exists!');", true);
        //}
    }

    protected void chkSame_CheckedChanged(object sender, EventArgs e)
    {
        if (chkSame.Checked == true)
        {
            txtTempAddr.Text = txtPermAddr.Text;

            txtTempTaluk.SelectedValue = txtPermTaluk.SelectedValue;
            txtTempDist.SelectedValue = txtPermDist.SelectedValue;
        }
        else
        {
            txtTempAddr.Text = "";
            txtTempTaluk.SelectedValue = "-Select-";
            txtTempDist.SelectedValue = "-Select-";
        }
    }

    private static string UTF8Encryption_OLD(string password)
    {
        string strmsg = string.Empty;
        byte[] encode = new byte[password.Length];
        encode = Encoding.UTF8.GetBytes(password);
        strmsg = Convert.ToBase64String(encode);
        return strmsg;
    }

    public string UTF8Encryption(string mvarPlanText)
    {
        string cipherText = "";
        try
        {
            string passPhrase = "Altius";
            string saltValue = "info@altius.co.in";
            string hashAlgorithm = "SHA1";
            string initVector = "@1B2c3D4e5F6g7H8";
            int passwordIterations = 2;
            int keySize = 256;
            byte[] initVectorBytes = Encoding.ASCII.GetBytes(initVector);
            byte[] saltValueBytes = Encoding.ASCII.GetBytes(saltValue);
            byte[] plainTextBytes = Encoding.UTF8.GetBytes(mvarPlanText);
            PasswordDeriveBytes password = new PasswordDeriveBytes(passPhrase, saltValueBytes, hashAlgorithm, passwordIterations);
            byte[] keyBytes = password.GetBytes(keySize / 8);
            RijndaelManaged symmetricKey = new RijndaelManaged();
            symmetricKey.Mode = CipherMode.CBC;
            ICryptoTransform encryptor = symmetricKey.CreateEncryptor(keyBytes, initVectorBytes);
            MemoryStream memoryStream = new MemoryStream();
            CryptoStream cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write);
            cryptoStream.Write(plainTextBytes, 0, plainTextBytes.Length);
            cryptoStream.FlushFinalBlock();
            byte[] cipherTextBytes = memoryStream.ToArray();
            memoryStream.Close();
            cryptoStream.Close();
            cipherText = Convert.ToBase64String(cipherTextBytes);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

        return cipherText;
    }


    private static string UTF8Decryption(string encryptpwd)
    {
        string decryptpwd = string.Empty;
        UTF8Encoding encodepwd = new UTF8Encoding();
        Decoder Decode = encodepwd.GetDecoder();
        byte[] todecode_byte = Convert.FromBase64String(encryptpwd);
        int charCount = Decode.GetCharCount(todecode_byte, 0, todecode_byte.Length);
        char[] decoded_char = new char[charCount];
        Decode.GetChars(todecode_byte, 0, todecode_byte.Length, decoded_char, 0);
        decryptpwd = new String(decoded_char);
        return decryptpwd;
    }

    protected void btnEmpClear_Click(object sender, EventArgs e)
    {
        Clear_All_Field();
    }
    protected void btnBack_Click(object sender, EventArgs e)
    {
        Clear_All_Field();
        Response.Redirect("EmployeeApproval.aspx");
    }

    private void Clear_All_Field()
    {
        txtMachineID.Text = ""; txtExistingCode.Text = "";
        txtTokenID.Text = ""; ddlCategory.SelectedValue = "0";
        ddlSubCategory.SelectedItem.Value = "0"; ddlShift.SelectedValue = "0";
        txtFirstName.Text = ""; txtLastName.Text = ""; txtDOB.Text = ""; txtAge.Text = "";
        ddlGender.SelectedValue = "0"; txtDOJ.Text = ""; ddlDepartment.SelectedValue = "0";
        ddlDesignation.SelectedValue = "-Select-"; txtQulification.SelectedValue = "-Select-"; txtEmpMobileNo.Text = "";
        ddlOTEligible.SelectedValue = "-Select-"; ddlWagesType.SelectedValue = "-Select-"; ddlEmpLevel.SelectedValue = "-Select-";
        RdbPFEligible.SelectedValue = "2"; chkExment.Checked = false; txtPFNo.Text = ""; txtPFDate.Text = "";
        RdbESIEligible.SelectedValue = "2"; txtESINo.Text = ""; txtESIDate.Text = "";
        txtUAN.Text = ""; txtHostelRoom.Text = ""; ddlVehicleType.SelectedValue = "-Select-";
        txtVillage.SelectedValue = "-Select-"; txtBusNo.SelectedValue = "-Select-"; dbtnActive.SelectedValue = "1";
        txtReliveDate.Text = ""; txtReason.SelectedValue = "-Select-"; txt480Days.Text = "";
        txtCertificate.Text = ""; ddlWeekOff.SelectedValue = "-Select-";
        rbtnSalaryThrough.SelectedValue = "1"; txtAccNo.Text = "";
        txtBasic.Text = "0.0"; txtVPF.Text = "0.0"; txtAllowance1.Text = "0.0";
        txtAllowance2.Text = "0.0"; txtDeduction1.Text = "0.0"; txtDeduction2.Text = "0.0";
        txtOTSal.Text = "0.0"; ddlMartialStatus.SelectedValue = "0"; txtNationality.Text = "INDIAN";
        txtReligion.Text = ""; txtHeight.Text = ""; txtWeight.Text = ""; txtStdWorkingHrs.Text = "";
        rbtnPhysically.SelectedValue = "2"; txtPhyReason.Text = ""; ddlBloodGrp.SelectedValue = "0";
        txtRecruitThrg.SelectedValue = "-Select-"; txtRecruitMobile.Text = ""; txtExistingEmpNo.Text = "";
        txtExistingEmpName.Text = ""; ddlUnit.SelectedValue = "-Select-"; ddlWorkingUnit.SelectedValue = SessionLcode;
        ddlSalaryUnit.SelectedValue = SessionLcode; /*ddlGrade.SelectedValue = "-Select-";*/ txtGrade.Text = ""; ddlDivision.SelectedValue = "-Select-";
        txtNominee.Text = ""; txtFatherName.Text = ""; txtParentMob1.Text = ""; txtMotherName.Text = ""; txtParentMob2.Text = "";
        txtGuardianName.Text = ""; txtGuardianMobile.Text = ""; txtPermAddr.Text = ""; txtPermDist.SelectedValue = "-Select-";
        txtPermTaluk.SelectedValue = "-Select-"; ddlState.SelectedValue = "-Select-"; chkOtherState.Checked = false;
        txtTempTaluk.SelectedValue = "-Select-"; txtTempDist.SelectedValue = "-Select-"; txtTempAddr.Text = "";
        chkSame.Checked = false; txtIdenMark1.Text = ""; txtIdenMark2.Text = "";
        ddlDocType.SelectedValue = "0"; txtDocNo.Text = ""; txtCommissionAmt.Text = "0"; ddlWorkType.SelectedValue = "0";
        txtExpNote.Text = ""; txtExpNote.Enabled = true;
        txtConfirmation_Date.Text = ""; txtConfirmation_Date.Enabled = false;
        txtGroup_DOJ.Text = "";
        ddlDocType.Enabled = true;
        txtFestival1.Text = ""; txtLeaveDays1.Text = "";
        txtLeaveFrom2.Text = ""; txtLeaveTo2.Text = ""; txtFestival2.Text = ""; txtLeaveDays2.Text = "";

        txtBasic_Sal_Part.Text = "0.0"; txtDA_Sal_Part.Text = "0.0"; txtHRA_Sal_Part.Text = "0.0";
        txtWA_Sal_Part.Text = "0.0"; txtSPL_Allow_Sal_Part.Text = "0.0"; txtOther_Allow_Sal_Part.Text = "0.0";

        txtRefType.SelectedValue = "-Select-"; txtAgentName.SelectedValue = "-Select-";
        txtNomineeRelation.Text = ""; ddlHostelExp.SelectedValue = "-Select-";
        txtMail_ID_Emp.Text = ""; txtRecruitment_Remarks.Text = "";

        Rdp_PF_Goverment.SelectedValue = "2";

        txtRefMobileNo.Enabled = false;
        txtAgentName.Enabled = false;
        txtRefParentsName.Enabled = false;

        txtFormIDate.Text = "";
        txtFormIDate.Enabled = false;

        Load_ESICode();
        Load_PFCode();
        Load_Bank();
        Load_Recruitment();
        Load_AgentName();

        Load_Department();
        Load_Community();
        Load_Qualification();
        Load_HostelExp();
        Load_Designation();
        lblRecruit.Visible = true; lblAgent.Visible = false; txtRecruitmentName.Enabled = false;
        txtRecruitMobile.Enabled = false; ddlUnit.Enabled = false; txtExistingEmpNo.Enabled = false;
        txtExistingEmpName.Enabled = false;


        txtCertificate_No.Text = "";
        txtAdols_Type.SelectedValue = "-Select-";
        txtAdols_Remarks.Text = "";
        txtForm_12_No.Text = "";
        Load_Date();

        ddlDocType.SelectedValue = "0";
        txtDocNo.Text = "";
        Initial_Data_Referesh();
        Initial_Data1_Referesh();
        Load_OLD_data();
        Load_OLD_data1();
        Load_OLD_data_EmpExp();
        Load_OLD_data_EmpEdu();
        txtReason.Enabled = false; txtPhyReason.Enabled = false;
        txtMachineID.Enabled = true;
        Session.Remove("MachineID");
        Session.Remove("MachineID_Apprv");
        btnEmpSave.Text = "Save";
        btnEmpSave.Enabled = true;
        btnBack.Visible = false;

        txtInssurance_Joining_Date.Text = "";
        ChkInsurance_Elgbl.Checked = false;
        txtInssurance_Joining_Date.Enabled = false;

        Image3.ImageUrl = "~/assets/img/login-bg/man-user-50.png";
        Image1.ImageUrl = "~/assets/img/login-bg/man-user-50.png";


        txtVehicleNo.Text = "";
        ddlRptingPersonID1.ClearSelection();
        ddlRptingPersonID2.ClearSelection();
        ddlSubSection.ClearSelection();
        txtResignationdate.Text = "";
    }

    protected void txtRecruitmentName_SelectedIndexChanged(object sender, EventArgs e)
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        if (txtRecruitThrg.SelectedItem.Text == "Agent")
        {
            query = "Select * from MstAgent";
            dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        }
        else if (txtRecruitThrg.SelectedItem.Text == "Recruitment Officer")
        {
            query = "Select * from MstRecruitOfficer where ROName='" + txtRecruitmentName.SelectedValue + "'";
            dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        }
        if (dtdsupp.Rows.Count != 0)
        {
            if (txtRecruitThrg.SelectedItem.Text == "Recruitment Officer")
            {
                txtRecruitmentName.SelectedValue = dtdsupp.Rows[0]["ROName"].ToString();
                ddlUnit.SelectedValue = dtdsupp.Rows[0]["Unit"].ToString();
                txtRecruitMobile.Text = dtdsupp.Rows[0]["Mobile"].ToString();
            }
            else if (txtRecruitThrg.SelectedItem.Text == "Agent")
            {
                txtRecruitmentName.SelectedValue = dtdsupp.Rows[0]["AgentName"].ToString();
                ddlUnit.SelectedValue = "-Select-";
                txtRecruitMobile.Text = dtdsupp.Rows[0]["Mobile"].ToString();
            }
        }
        else
        {
            txtRecruitmentName.SelectedValue = "-Select-";
            ddlUnit.SelectedValue = "-Select-";
            txtRecruitMobile.Text = "";
        }
    }

    protected void GridEditClick(object sender, CommandEventArgs e)
    {
        DataTable qry_dt = new DataTable();
        bool ErrFlag = false;
        string qry = "";

        DataTable dt = new DataTable();

        ddlDocType.SelectedValue = e.CommandArgument.ToString();

        txtDocNo.Text = e.CommandName.ToString();

        ddlDocType.Enabled = false;
    }


    protected void GridDeleteClick(object sender, CommandEventArgs e)
    {
        DataTable qry_dt = new DataTable();
        bool ErrFlag = false;
        string qry = "";

        DataTable dt = new DataTable();
        dt = (DataTable)ViewState["ItemTable"];
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            if (dt.Rows[i]["DocNo"].ToString() == e.CommandName.ToString())
            {
                dt.Rows.RemoveAt(i);
                dt.AcceptChanges();
            }
        }
        ViewState["ItemTable"] = dt;
        Load_OLD_data();

    }


    protected void BtnAdolcent_Add_Click(object sender, EventArgs e)
    {
        DataTable dt = new DataTable();
        DataTable qry_dt = new DataTable();
        bool ErrFlag = false;
        DataRow dr = null;
        string query = "";
        if (txtCertificate_No.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the Certificate No..!');", true);
        }



        if (txtCertificate_Date.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the Certificate Date..');", true);
        }
        if (txtAdoles_Due_Date.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the Adolscent Next Due Date..');", true);
        }

        if (txtAdols_Type.SelectedValue == "-Select-")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the Type of certificate..!');", true);
        }

        if (!ErrFlag)
        {
            // check view state is not null  
            if (ViewState["CertTable"] != null)
            {
                //get datatable from view state   
                dt = (DataTable)ViewState["CertTable"];

                //check Item Already add or not
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if ((dt.Rows[i]["Certificate_No"].ToString().ToUpper() == txtCertificate_No.Text.ToUpper()))
                    {
                        ErrFlag = true;
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('This Certificate Already Added..');", true);
                    }
                }

                if (!ErrFlag)
                {
                    dr = dt.NewRow();
                    dr["Certificate_No"] = txtCertificate_No.Text;
                    dr["Certificate_Date_Str"] = txtCertificate_Date.Text;
                    dr["Next_Due_Date_Str"] = txtAdoles_Due_Date.Text;
                    dr["Certificate_Type"] = txtAdols_Type.SelectedItem.Text;
                    dr["Remarks"] = txtAdols_Remarks.Text;

                    dt.Rows.Add(dr);
                    ViewState["CertTable"] = dt;
                    Repeater2.DataSource = dt;
                    Repeater2.DataBind();


                    txtCertificate_No.Text = "";
                    txtAdols_Type.SelectedValue = "-Select-";
                    txtAdols_Remarks.Text = "";
                    Load_Date();
                }
            }
            else
            {
                dr = dt.NewRow();
                dr["Certificate_No"] = txtCertificate_No.Text;
                dr["Certificate_Date_Str"] = txtCertificate_Date.Text;
                dr["Next_Due_Date_Str"] = txtAdoles_Due_Date.Text;
                dr["Certificate_Type"] = txtAdols_Type.SelectedItem.Text;
                dr["Remarks"] = txtAdols_Remarks.Text;

                dt.Rows.Add(dr);
                ViewState["CertTable"] = dt;
                Repeater2.DataSource = dt;
                Repeater2.DataBind();

                txtCertificate_No.Text = "";
                txtAdols_Type.SelectedValue = "-Select-";
                txtAdols_Remarks.Text = "";
                Load_Date();
            }
        }
    }

    protected string UploadFolderPath = "";
    protected void FileUploadComplete(object sender, EventArgs e)
    {
        DataTable dt = new DataTable();
        DataTable qry_dt = new DataTable();
        bool ErrFlag = false;
        DataRow dr = null;

        if (ddlDocType.SelectedItem.Text == "-Select-")
        {
            ErrFlag = true;
            Response.Write("<script language=javascript>alert('Select the Document Type...');</script>");
            //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the Document Type...');", true);

        }
        if (!ErrFlag)
        {
            if (txtDocNo.Text == "")
            {
                ErrFlag = true;
                Response.Write("<script language=javascript>alert('Enter the Document No.');</script>");

                //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the Document No.');", true);
            }
        }
        if (!ErrFlag)
        {
            if (ddlDocType.SelectedItem.Text == "Adhar Card")
            {
                if ((txtDocNo.Text).Length != 12 || (txtDocNo.Text).Length > 12)
                {
                    ErrFlag = true;
                    Response.Write("<script language=javascript>alert('Check Your ADHAR NO...Only 12 digit Allowed for ADHAR NO.');</script>");

                    //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Check Your ADHAR NO...Only 12 digit Allowed for ADHAR NO.');", true);
                }
            }
        }
        if (!ErrFlag)
        {
            if (ddlDocType.SelectedItem.Text == "Voter Card")
            {
                if ((txtDocNo.Text).Length != 10 || (txtDocNo.Text).Length > 10)
                {
                    ErrFlag = true;
                    Response.Write("<script language=javascript>alert('Check Your VOTER ID NO...Only 10 digit Allowed for VOTER ID NO.');</script>");

                    //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Check Your VOTER ID NO...Only 10 digit Allowed for VOTER ID NO.');", true);
                }
            }
        }
        if (!ErrFlag)
        {
            if (ddlDocType.SelectedItem.Text == "Ration Card")
            {
                if ((txtDocNo.Text).Length != 12 || (txtDocNo.Text).Length > 12)
                {
                    ErrFlag = true;
                    Response.Write("<script language=javascript>alert('Check Your RATION CARD NO...Only 12 digit Allowed for RATION CARD NO.');</script>");

                    //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Check Your RATION CARD NO...Only 12 digit Allowed for RATION CARD NO.');", true);
                }
            }
        }
        if (!ErrFlag)
        {
            if (ddlDocType.SelectedItem.Text == "Pan Card")
            {
                if ((txtDocNo.Text).Length != 10 || (txtDocNo.Text).Length > 10)
                {
                    ErrFlag = true;
                    Response.Write("<script language=javascript>alert('Check Your PAN CARD NO...Only 10 digit Allowed for PAN CARD NO.');</script>");

                    //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Check Your PAN CARD NO...Only 10 digit Allowed for PAN CARD NO.');", true);
                }
            }
        }
        if (!ErrFlag)
        {
            if (ddlDocType.SelectedItem.Text == "Driving Licence")
            {
                if ((txtDocNo.Text).Length != 16 || (txtDocNo.Text).Length > 16)
                {
                    ErrFlag = true;
                    Response.Write("<script language=javascript>alert('Check Your Driving Licence No...Only 16 digit Allowed for Driving Licence No.');</script>");

                    //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Check Your Driving Licence No...Only 16 digit Allowed for Driving Licence No.');", true);
                }
            }
        }
        if (!ErrFlag)
        {
            if (ddlDocType.SelectedItem.Text == "Smart Card")
            {
                if ((txtDocNo.Text).Length != 19 || (txtDocNo.Text).Length > 19)
                {
                    ErrFlag = true;
                    Response.Write("<script language=javascript>alert('Check Your SMART CARD NO...Only 19 digit Allowed for SMART CARD NO.');</script>");

                    //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Check Your SMART CARD NO...Only 19 digit Allowed for SMART CARD NO.');", true);
                }
            }
        }
        if (!ErrFlag)
        {
            string token_Name = "";

            //string UNIT_Folder = "";
            //string Doc_Folder = "";
            //if (SessionLcode.ToUpper() == "UNIT I") { UNIT_Folder = "Emp_Scan/UNIT_I"; }
            //if (SessionLcode.ToUpper() == "UNIT II") { UNIT_Folder = "Emp_Scan/UNIT_II"; }
            //if (SessionLcode.ToUpper() == "UNIT III") { UNIT_Folder = "Emp_Scan/UNIT_III"; }
            //if (SessionLcode.ToUpper() == "UNIT IV") { UNIT_Folder = "Emp_Scan/UNIT_IV"; }

            string UNIT_Folder = "";
            string Doc_Folder = "";

            DataTable DT_Photo = new DataTable();
            string SS = "Select *from Photo_Path_Det";
            DT_Photo = objdata.RptEmployeeMultipleDetails(SS);

            string PhotoDet = "";
            if (DT_Photo.Rows.Count != 0)
            {
                PhotoDet = DT_Photo.Rows[0]["Photo_Path"].ToString();
            }
            //if (SessionLcode.ToUpper() == "UNIT I") { UNIT_Folder = "Emp_Scan/UNIT_I/"; }
            //if (SessionLcode.ToUpper() == "UNIT II") { UNIT_Folder = "Emp_Scan/UNIT_II/"; }
            //if (SessionLcode.ToUpper() == "UNIT III") { UNIT_Folder = "Emp_Scan/UNIT_III/"; }
            //if (SessionLcode.ToUpper() == "UNIT IV") { UNIT_Folder = "//SABA-PC/To Share/Narmatha/Emp_Scan/UNIT_IV/"; } //UNIT_Folder = "Emp_Scan/UNIT_IV/"; }

            if (SessionLcode.ToUpper() == "UNIT I") { UNIT_Folder = PhotoDet + "/UNIT_I/"; }
            if (SessionLcode.ToUpper() == "UNIT II") { UNIT_Folder = PhotoDet + "/UNIT_II/"; }
            if (SessionLcode.ToUpper() == "UNIT III") { UNIT_Folder = PhotoDet + "/UNIT_III/"; }
            if (SessionLcode.ToUpper() == "UNIT IV") { UNIT_Folder = PhotoDet + "/UNIT_IV/"; } //UNIT_Folder = "Emp_Scan/UNIT_IV/"; }


            if (ddlDocType.SelectedItem.Text == "Adhar Card")
            {
                Doc_Folder = "/ID_Proof/A_Copy/";
                token_Name = "A_" + txtTokenID.Text;
            }
            if (ddlDocType.SelectedItem.Text == "Bank Pass Book")
            {
                Doc_Folder = "/ID_Proof/B_PB_Copy/";
                token_Name = "A_" + txtTokenID.Text;
            }
            if (ddlDocType.SelectedItem.Text == "Others")
            {
                Doc_Folder = "/ID_Proof/Other_Copy/";
                token_Name = "A_" + txtTokenID.Text;
            }
            if (ddlDocType.SelectedItem.Text == "Voter Card")
            {
                Doc_Folder = "/ID_Proof/V_Copy/";
                token_Name = "V_" + txtTokenID.Text;
            }
            if (ddlDocType.SelectedItem.Text == "Ration Card")
            {
                Doc_Folder = "/ID_Proof/R_Copy/";
                token_Name = "R_" + txtTokenID.Text;
            }
            if (ddlDocType.SelectedItem.Text == "Pan Card")
            {
                Doc_Folder = "/ID_Proof/P_Copy/";
                token_Name = "P_" + txtTokenID.Text;
            }
            if (ddlDocType.SelectedItem.Text == "Driving Licence")
            {
                Doc_Folder = "/ID_Proof/DL_Copy/";
                token_Name = "DL_" + txtTokenID.Text;
            }
            if (ddlDocType.SelectedItem.Text == "Smart Card")
            {
                Doc_Folder = "/ID_Proof/SC_Copy/";
                token_Name = "SC_" + txtTokenID.Text;
            }



            string path_1 = UNIT_Folder + Doc_Folder;

            if (filUpload.HasFile)
            {
                string FileName = Path.GetFileName(filUpload.PostedFile.FileName);
                string Exten = Path.GetExtension(filUpload.PostedFile.FileName);
                //UploadFolderPath = "~/" + path_1 + token_Name + Exten;

                //filUpload.SaveAs(Server.MapPath("~/" + path_1 + token_Name + Exten));
                filUpload.SaveAs((path_1 + token_Name + Exten));

                Response.Write("<script language=javascript>alert('Saved Successfully...');</script>");
                //filUpload.SaveAs(Server.MapPath(UploadFolderPath + FileName));
                //filUpload.SaveAs("D:/Images/" + Shade_Name.Trim() + Exten);

            }
            // btnDocAdd_Click(sender, e); ;
        }
        //btnDocAdd_Click(sender, e);;
    }

    //protected void FileUploadComplete1(object sender, EventArgs e)
    //{
    //    DataTable dt = new DataTable();
    //    DataTable qry_dt = new DataTable();
    //    bool ErrFlag = false;
    //    DataRow dr = null;
    //    string token_Name = "";

    //    string UNIT_Folder = "";
    //    string Doc_Folder = "";
    //    if (SessionLcode.ToUpper() == "UNIT I") { UNIT_Folder = "Emp_Scan/UNIT_I/Photos/"; }
    //    if (SessionLcode.ToUpper() == "UNIT II") { UNIT_Folder = "Emp_Scan/UNIT_II/Photos/"; }
    //    if (SessionLcode.ToUpper() == "UNIT III") { UNIT_Folder = "Emp_Scan/UNIT_III/Photos/"; }
    //    if (SessionLcode.ToUpper() == "UNIT IV") { UNIT_Folder = "Emp_Scan/UNIT_IV/Photos/"; }

    //    token_Name = txtTokenID.Text;




    //    string path_1 = UNIT_Folder;

    //    if (AsyncFileUpload1.HasFile)
    //    {
    //    string FileName = Path.GetFileName(AsyncFileUpload1.PostedFile.FileName);
    //    string Exten = Path.GetExtension(AsyncFileUpload1.PostedFile.FileName);

    //    AsyncFileUpload1.SaveAs(Server.MapPath("~/" + path_1 + token_Name + Exten));
    //    }
    //}

    public void Doc_Add()
    {
        DataTable dt = new DataTable();
        DataTable qry_dt = new DataTable();
        bool ErrFlag = false;
        DataRow dr = null;
        string query = "";

        if (!ErrFlag)
        {
            // check view state is not null  
            if (ViewState["ItemTable"] != null)
            {
                //get datatable from view state   
                dt = (DataTable)ViewState["ItemTable"];

                //check Item Already add or not
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if ((dt.Rows[i]["DocType"].ToString().ToUpper() == ddlDocType.SelectedItem.Text.ToUpper()))
                    {
                        ErrFlag = true;
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('This Document Already Added..');", true);
                    }
                }



                if (!ErrFlag)
                {

                    dr = dt.NewRow();
                    dr["DocType"] = ddlDocType.SelectedItem.Text;
                    dr["DocNo"] = txtDocNo.Text;



                    //if (filUpload.HasFile)
                    //{
                    //    string FileName = Path.GetFileName(filUpload.PostedFile.FileName);
                    //    string Exten = Path.GetExtension(filUpload.PostedFile.FileName);
                    //    if (Exten == ".jpg")
                    //    {
                    //        filUpload.SaveAs(Server.MapPath("~/Images/" + txtMachineID.Text + Exten));
                    //        //filUpload.SaveAs("D:/Images/" + Shade_Name.Trim() + Exten);
                    //    }
                    //}

                    //string token_Name = "";

                    //string UNIT_Folder = "";
                    //string Doc_Folder = "";
                    //if (SessionLcode.ToUpper() == "UNIT I") { UNIT_Folder = "Emp_Scan/UNIT_I"; }
                    //if (SessionLcode.ToUpper() == "UNIT II") { UNIT_Folder = "Emp_Scan/UNIT_II"; }
                    //if (SessionLcode.ToUpper() == "UNIT III") { UNIT_Folder = "Emp_Scan/UNIT_III"; }
                    //if (SessionLcode.ToUpper() == "UNIT IV") { UNIT_Folder = "Emp_Scan/UNIT_IV"; }

                    //if (ddlDocType.SelectedItem.Text == "Adhar Card")
                    //{
                    //    Doc_Folder = "/ID_Proof/A_Copy/";
                    //    token_Name = "A_" + txtTokenID.Text;
                    //}
                    //if (ddlDocType.SelectedItem.Text == "Voter Card")
                    //{
                    //    Doc_Folder = "/ID_Proof/V_Copy/";
                    //    token_Name = "V_" + txtTokenID.Text;
                    //}
                    //if (ddlDocType.SelectedItem.Text == "Ration Card")
                    //{
                    //    Doc_Folder = "/ID_Proof/R_Copy/";
                    //    token_Name = "R_" + txtTokenID.Text;
                    //}
                    //if (ddlDocType.SelectedItem.Text == "Pan Card")
                    //{
                    //    Doc_Folder = "/ID_Proof/P_Copy/";
                    //    token_Name = "P_" + txtTokenID.Text;
                    //}
                    //if (ddlDocType.SelectedItem.Text == "Driving Licence")
                    //{
                    //    Doc_Folder = "/ID_Proof/DL_Copy/";
                    //    token_Name = "DL_" + txtTokenID.Text;
                    //}
                    //if (ddlDocType.SelectedItem.Text == "Smart Card")
                    //{
                    //    Doc_Folder = "/ID_Proof/SC_Copy/";
                    //    token_Name = "SC_" + txtTokenID.Text;
                    //}



                    //string path_1 = UNIT_Folder + Doc_Folder;

                    //if (filUpload.HasFile)
                    //{
                    //    string FileName = Path.GetFileName(filUpload.PostedFile.FileName);
                    //    string Exten = Path.GetExtension(filUpload.PostedFile.FileName);
                    //    if (Exten == ".jpg")
                    //    {
                    //        filUpload.SaveAs(Server.MapPath("~/" + path_1 + token_Name + Exten));
                    //        //filUpload.SaveAs("D:/Images/" + Shade_Name.Trim() + Exten);
                    //    }
                    //}


                    dt.Rows.Add(dr);
                    ViewState["ItemTable"] = dt;
                    Repeater1.DataSource = dt;
                    Repeater1.DataBind();

                    //Totalsum();


                    ddlDocType.SelectedValue = "0";

                    txtDocNo.Text = "";

                }
            }
            else
            {
                dr = dt.NewRow();
                dr["DocType"] = ddlDocType.SelectedItem.Text;
                dr["DocNo"] = txtDocNo.Text;


                //string Shade_Name = ddlDocType.SelectedItem.Text + "_" + txtMachineID.Text;//txtShadeName.SelectedItem.Text + "-" + txtShadeNo.Text;


                //if (filUpload.HasFile)
                //{
                //    string FileName = Path.GetFileName(filUpload.PostedFile.FileName);
                //    string Exten = Path.GetExtension(filUpload.PostedFile.FileName);
                //    if (Exten == ".jpg")
                //    {
                //        //filUpload.SaveAs(Server.MapPath("~/Images/" + Shade_Name + Exten));
                //        filUpload.SaveAs("D:/Images/" + Shade_Name.Trim() + Exten);
                //    }
                //}


                //string token_Name = "";

                //string UNIT_Folder = "";
                //string Doc_Folder = "";
                //if (SessionLcode.ToUpper() == "UNIT I") { UNIT_Folder = "Emp_Scan/UNIT_I"; }
                //if (SessionLcode.ToUpper() == "UNIT II") { UNIT_Folder = "Emp_Scan/UNIT_II"; }
                //if (SessionLcode.ToUpper() == "UNIT III") { UNIT_Folder = "Emp_Scan/UNIT_III"; }
                //if (SessionLcode.ToUpper() == "UNIT IV") { UNIT_Folder = "Emp_Scan/UNIT_IV"; }

                //if (ddlDocType.SelectedItem.Text == "Adhar Card")
                //{
                //    Doc_Folder = "/ID_Proof/A_Copy/";
                //    token_Name = "A_" + txtTokenID.Text;
                //}
                //if (ddlDocType.SelectedItem.Text == "Voter Card")
                //{
                //    Doc_Folder = "/ID_Proof/V_Copy/";
                //    token_Name = "V_" + txtTokenID.Text;
                //}
                //if (ddlDocType.SelectedItem.Text == "Ration Card")
                //{
                //    Doc_Folder = "/ID_Proof/R_Copy/";
                //    token_Name = "R_" + txtTokenID.Text;
                //}
                //if (ddlDocType.SelectedItem.Text == "Pan Card")
                //{
                //    Doc_Folder = "/ID_Proof/P_Copy/";
                //    token_Name = "P_" + txtTokenID.Text;
                //}
                //if (ddlDocType.SelectedItem.Text == "Driving Licence")
                //{
                //    Doc_Folder = "/ID_Proof/DL_Copy/";
                //    token_Name = "DL_" + txtTokenID.Text;
                //}
                //if (ddlDocType.SelectedItem.Text == "Smart Card")
                //{
                //    Doc_Folder = "/ID_Proof/SC_Copy/";
                //    token_Name = "SC_" + txtTokenID.Text;
                //}



                //string path_1 = UNIT_Folder + Doc_Folder;

                //if (filUpload.HasFile)
                //{
                //    string FileName = Path.GetFileName(filUpload.PostedFile.FileName);
                //    string Exten = Path.GetExtension(filUpload.PostedFile.FileName);
                //    if (Exten == ".jpg")
                //    {
                //        filUpload.SaveAs(Server.MapPath("~/" + path_1 + token_Name + Exten));
                //        //filUpload.SaveAs("D:/Images/" + Shade_Name.Trim() + Exten);
                //    }
                //}


                dt.Rows.Add(dr);
                ViewState["ItemTable"] = dt;
                Repeater1.DataSource = dt;
                Repeater1.DataBind();

                //Totalsum();


                ddlDocType.SelectedValue = "0";

                txtDocNo.Text = "";

            }
        }
    }

    protected void btnDocAdd_Click(object sender, EventArgs e)
    {
        DataTable dt = new DataTable();
        DataTable qry_dt = new DataTable();
        bool ErrFlag = false;
        DataRow dr = null;
        string query = "";

        if (txtMachineID.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the Machine ID...');", true);
        }
        if (ddlDocType.SelectedItem.Text == "-Select-")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the Document Type...');", true);
        }

        if (txtDocNo.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the Document No.');", true);
        }

        if (ddlDocType.SelectedItem.Text == "Adhar Card")
        {
            if ((txtDocNo.Text).Length != 12 || (txtDocNo.Text).Length > 12)
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Check Your ADHAR NO...Only 12 digit Allowed for ADHAR NO.');", true);
            }
            else
            {
                if (txtRecruitThrg.SelectedItem.Text != "ReJoin")
                {
                    DataTable Doc_dt = new DataTable();
                    SSQL = "Select * from Employee_Doc_Mst where CompCode='" + SessionCcode + "' and DocNo='" + txtDocNo.Text + "'";
                    SSQL = SSQL + " And DocType='Adhar Card' And EmpNo!='" + txtMachineID.Text + "'";

                    Doc_dt = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (Doc_dt.Rows.Count != 0)
                    {
                        ErrFlag = true;
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('ADHAR NO Already Exists...');", true);

                    }
                }
            }
        }
        if (ddlDocType.SelectedItem.Text == "Voter Card")
        {
            if ((txtDocNo.Text).Length != 10 || (txtDocNo.Text).Length > 10)
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Check Your VOTER ID NO...Only 10 digit Allowed for VOTER ID NO.');", true);
            }
        }

        if (ddlDocType.SelectedItem.Text == "Ration Card")
        {
            if ((txtDocNo.Text).Length != 12 || (txtDocNo.Text).Length > 12)
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Check Your RATION CARD NO...Only 12 digit Allowed for RATION CARD NO.');", true);
            }
        }

        if (ddlDocType.SelectedItem.Text == "Pan Card")
        {
            if ((txtDocNo.Text).Length != 10 || (txtDocNo.Text).Length > 10)
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Check Your PAN CARD NO...Only 10 digit Allowed for PAN CARD NO.');", true);
            }
        }

        if (ddlDocType.SelectedItem.Text == "Driving Licence")
        {
            if ((txtDocNo.Text).Length != 16 || (txtDocNo.Text).Length > 16)
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Check Your Driving Licence No...Only 16 digit Allowed for Driving Licence No.');", true);
            }
        }
        if (ddlDocType.SelectedItem.Text == "Smart Card")
        {
            if ((txtDocNo.Text).Length != 19 || (txtDocNo.Text).Length > 19)
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Check Your SMART CARD NO...Only 19 digit Allowed for SMART CARD NO.');", true);
            }
        }

        if (!ErrFlag)
        {
            // check view state is not null  
            if (ViewState["ItemTable"] != null)
            {
                //get datatable from view state   
                dt = (DataTable)ViewState["ItemTable"];

                if (ddlDocType.Enabled == false)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        if ((dt.Rows[i]["DocType"].ToString().ToUpper() == ddlDocType.SelectedItem.Text.ToUpper()))
                        {
                            dt.Rows.RemoveAt(i);
                            dt.AcceptChanges();
                        }
                    }
                }

                //check Item Already add or not
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if ((dt.Rows[i]["DocType"].ToString().ToUpper() == ddlDocType.SelectedItem.Text.ToUpper()))
                    {
                        ErrFlag = true;
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('This Document Already Added..');", true);
                    }
                }



                if (!ErrFlag)
                {

                    dr = dt.NewRow();
                    dr["DocType"] = ddlDocType.SelectedItem.Text;
                    dr["DocNo"] = txtDocNo.Text;





                    //if (filUpload.HasFile)
                    //{
                    //    string FileName = Path.GetFileName(filUpload.PostedFile.FileName);
                    //    string Exten = Path.GetExtension(filUpload.PostedFile.FileName);
                    //    if (Exten == ".jpg")
                    //    {
                    //        filUpload.SaveAs(Server.MapPath("~/Images/" + txtMachineID.Text + Exten));
                    //        //filUpload.SaveAs("D:/Images/" + Shade_Name.Trim() + Exten);
                    //    }
                    //}

                    string token_Name = "";

                    //string UNIT_Folder = "";
                    //string Doc_Folder = "";
                    //if (SessionLcode.ToUpper() == "UNIT I") { UNIT_Folder = "Emp_Scan/UNIT_I"; }
                    //if (SessionLcode.ToUpper() == "UNIT II") { UNIT_Folder = "Emp_Scan/UNIT_II"; }
                    //if (SessionLcode.ToUpper() == "UNIT III") { UNIT_Folder = "Emp_Scan/UNIT_III"; }
                    //if (SessionLcode.ToUpper() == "UNIT IV") { UNIT_Folder = "Emp_Scan/UNIT_IV"; }

                    string UNIT_Folder = "";
                    string Doc_Folder = "";

                    DataTable DT_Photo = new DataTable();
                    string SS = "Select *from Photo_Path_Det";
                    DT_Photo = objdata.RptEmployeeMultipleDetails(SS);

                    string PhotoDet = "";
                    if (DT_Photo.Rows.Count != 0)
                    {
                        PhotoDet = DT_Photo.Rows[0]["Photo_Path"].ToString();
                    }
                    //if (SessionLcode.ToUpper() == "UNIT I") { UNIT_Folder = "Emp_Scan/UNIT_I/"; }
                    //if (SessionLcode.ToUpper() == "UNIT II") { UNIT_Folder = "Emp_Scan/UNIT_II/"; }
                    //if (SessionLcode.ToUpper() == "UNIT III") { UNIT_Folder = "Emp_Scan/UNIT_III/"; }
                    //if (SessionLcode.ToUpper() == "UNIT IV") { UNIT_Folder = "//SABA-PC/To Share/Narmatha/Emp_Scan/UNIT_IV/"; } //UNIT_Folder = "Emp_Scan/UNIT_IV/"; }

                    if (SessionLcode.ToUpper() == "UNIT I") { UNIT_Folder = PhotoDet + "/UNIT_I/"; }
                    if (SessionLcode.ToUpper() == "UNIT II") { UNIT_Folder = PhotoDet + "/UNIT_II/"; }
                    if (SessionLcode.ToUpper() == "UNIT III") { UNIT_Folder = PhotoDet + "/UNIT_III/"; }
                    if (SessionLcode.ToUpper() == "UNIT IV") { UNIT_Folder = PhotoDet + "/UNIT_IV/"; } //UNIT_Folder = "Emp_Scan/UNIT_IV/"; }


                    if (ddlDocType.SelectedItem.Text == "Adhar Card")
                    {
                        Doc_Folder = "/ID_Proof/A_Copy/";
                        token_Name = "A_" + txtTokenID.Text;
                    }
                    if (ddlDocType.SelectedItem.Text == "Bank Pass Book")
                    {
                        Doc_Folder = "/ID_Proof/B_PB_Copy/";
                        token_Name = "A_" + txtTokenID.Text;
                    }
                    if (ddlDocType.SelectedItem.Text == "Others")
                    {
                        Doc_Folder = "/ID_Proof/Other_Copy/";
                        token_Name = "A_" + txtTokenID.Text;
                    }
                    if (ddlDocType.SelectedItem.Text == "Voter Card")
                    {
                        Doc_Folder = "/ID_Proof/V_Copy/";
                        token_Name = "V_" + txtTokenID.Text;
                    }
                    if (ddlDocType.SelectedItem.Text == "Ration Card")
                    {
                        Doc_Folder = "/ID_Proof/R_Copy/";
                        token_Name = "R_" + txtTokenID.Text;
                    }
                    if (ddlDocType.SelectedItem.Text == "Pan Card")
                    {
                        Doc_Folder = "/ID_Proof/P_Copy/";
                        token_Name = "P_" + txtTokenID.Text;
                    }
                    if (ddlDocType.SelectedItem.Text == "Driving Licence")
                    {
                        Doc_Folder = "/ID_Proof/DL_Copy/";
                        token_Name = "DL_" + txtTokenID.Text;
                    }
                    if (ddlDocType.SelectedItem.Text == "Smart Card")
                    {
                        Doc_Folder = "/ID_Proof/SC_Copy/";
                        token_Name = "SC_" + txtTokenID.Text;
                    }




                    //string filters = "*.jpg;*.png;*.gif";
                    string imgurl_Final = "";
                    string path_1 = UNIT_Folder + Doc_Folder;
                    string Exten;
                    Exten = ".jpg";
                    string impath = path_1 + token_Name + Exten;
                    //string FileName = Path.GetFileName(filUpload.PostedFile.FileName);
                    // string Exten = Path.GetExtension(filUpload.PostedFile.FileName);

                    if (File.Exists(impath))
                    {
                        //imgurl_Final ="~/"+ impath;
                        imgurl_Final = impath;
                        dr["imgurl"] = "Handler.ashx?f=" + imgurl_Final + ""; //imgurl_Final;
                    }
                    else
                    {
                        imgurl_Final = "~/assets/images/No_Image.jpg";
                        dr["imgurl"] = imgurl_Final;
                    }

                    //string[] filePaths = Directory.GetFiles(Server.MapPath("~/" + impath));
                    //   List<ListItem> files = new List<ListItem>();
                    //   foreach (string filePath in filePaths)
                    //   {
                    //       string fileName = Path.GetFileName(filePath);
                    //       files.Add(new ListItem(fileName, "~/Images/" + fileName));
                    //   }


                    //string Path = ConfigurationManager.AppSettings["path_1"].ToString();

                    //List<string> images = new List<string>();

                    //foreach (string filter in filters.Split(';'))
                    //{
                    //    FileInfo[] fit = new DirectoryInfo(this.Server.MapPath(Path)).GetFiles(filter);
                    //    foreach (FileInfo fi in fit)
                    //    {
                    //        images.Add(String.Format(Path + "/{0}", fi));
                    //    }
                    //}

                    //if (filUpload.HasFile)
                    //{
                    //    string FileName = Path.GetFileName(filUpload.PostedFile.FileName);

                    //    
                    //    {
                    //        filUpload.SaveAs(Server.MapPath("~/" + path_1 + token_Name + Exten));
                    //        //filUpload.SaveAs("D:/Images/" + Shade_Name.Trim() + Exten);
                    //    }
                    //}

                    //dr["imgurl"] = "Handler.ashx?f=" + imgurl_Final + ""; //imgurl_Final;
                    dt.Rows.Add(dr);
                    ViewState["ItemTable"] = dt;
                    Repeater1.DataSource = dt;
                    Repeater1.DataBind();

                    //Totalsum();


                    ddlDocType.SelectedValue = "0";
                    ddlDocType.Enabled = true;
                    txtDocNo.Text = "";
                    txtDigit.InnerText = "";
                }
            }
            else
            {
                dr = dt.NewRow();
                dr["DocType"] = ddlDocType.SelectedItem.Text;
                dr["DocNo"] = txtDocNo.Text;


                //string Shade_Name = ddlDocType.SelectedItem.Text + "_" + txtMachineID.Text;//txtShadeName.SelectedItem.Text + "-" + txtShadeNo.Text;


                //if (filUpload.HasFile)
                //{
                //    string FileName = Path.GetFileName(filUpload.PostedFile.FileName);
                //    string Exten = Path.GetExtension(filUpload.PostedFile.FileName);
                //    if (Exten == ".jpg")
                //    {
                //        //filUpload.SaveAs(Server.MapPath("~/Images/" + Shade_Name + Exten));
                //        filUpload.SaveAs("D:/Images/" + Shade_Name.Trim() + Exten);
                //    }
                //}


                string token_Name = "";

                string UNIT_Folder = "";
                string Doc_Folder = "";

                DataTable DT_Photo = new DataTable();
                string SS = "Select *from Photo_Path_Det";
                DT_Photo = objdata.RptEmployeeMultipleDetails(SS);

                string PhotoDet = "";
                if (DT_Photo.Rows.Count != 0)
                {
                    PhotoDet = DT_Photo.Rows[0]["Photo_Path"].ToString();
                }
                //if (SessionLcode.ToUpper() == "UNIT I") { UNIT_Folder = "Emp_Scan/UNIT_I/"; }
                //if (SessionLcode.ToUpper() == "UNIT II") { UNIT_Folder = "Emp_Scan/UNIT_II/"; }
                //if (SessionLcode.ToUpper() == "UNIT III") { UNIT_Folder = "Emp_Scan/UNIT_III/"; }
                //if (SessionLcode.ToUpper() == "UNIT IV") { UNIT_Folder = "//SABA-PC/To Share/Narmatha/Emp_Scan/UNIT_IV/"; } //UNIT_Folder = "Emp_Scan/UNIT_IV/"; }

                if (SessionLcode.ToUpper() == "UNIT I") { UNIT_Folder = PhotoDet + "/UNIT_I/"; }
                if (SessionLcode.ToUpper() == "UNIT II") { UNIT_Folder = PhotoDet + "/UNIT_II/"; }
                if (SessionLcode.ToUpper() == "UNIT III") { UNIT_Folder = PhotoDet + "/UNIT_III/"; }
                if (SessionLcode.ToUpper() == "UNIT IV") { UNIT_Folder = PhotoDet + "/UNIT_IV/"; } //UNIT_Folder = "Emp_Scan/UNIT_IV/"; }

                if (ddlDocType.SelectedItem.Text == "Adhar Card")
                {
                    Doc_Folder = "/ID_Proof/A_Copy/";
                    token_Name = "A_" + txtTokenID.Text;
                }
                if (ddlDocType.SelectedItem.Text == "Bank Pass Book")
                {
                    Doc_Folder = "/ID_Proof/B_PB_Copy/";
                    token_Name = "A_" + txtTokenID.Text;
                }
                if (ddlDocType.SelectedItem.Text == "Others")
                {
                    Doc_Folder = "/ID_Proof/Other_Copy/";
                    token_Name = "A_" + txtTokenID.Text;
                }
                if (ddlDocType.SelectedItem.Text == "Voter Card")
                {
                    Doc_Folder = "/ID_Proof/V_Copy/";
                    token_Name = "V_" + txtTokenID.Text;
                }
                if (ddlDocType.SelectedItem.Text == "Ration Card")
                {
                    Doc_Folder = "/ID_Proof/R_Copy/";
                    token_Name = "R_" + txtTokenID.Text;
                }
                if (ddlDocType.SelectedItem.Text == "Pan Card")
                {
                    Doc_Folder = "/ID_Proof/P_Copy/";
                    token_Name = "P_" + txtTokenID.Text;
                }
                if (ddlDocType.SelectedItem.Text == "Driving Licence")
                {
                    Doc_Folder = "/ID_Proof/DL_Copy/";
                    token_Name = "DL_" + txtTokenID.Text;
                }
                if (ddlDocType.SelectedItem.Text == "Smart Card")
                {
                    Doc_Folder = "/ID_Proof/SC_Copy/";
                    token_Name = "SC_" + txtTokenID.Text;
                }




                //string filters = "*.jpg;*.png;*.gif";
                string imgurl_Final = "";
                string path_1 = UNIT_Folder + Doc_Folder;
                string Exten;
                Exten = ".jpg";
                string impath = path_1 + token_Name + Exten;
                //string FileName = Path.GetFileName(filUpload.PostedFile.FileName);
                // string Exten = Path.GetExtension(filUpload.PostedFile.FileName);

                if (File.Exists(impath))
                {
                    //imgurl_Final = "~/" + impath;
                    imgurl_Final = impath;
                    dr["imgurl"] = "Handler.ashx?f=" + imgurl_Final + ""; //imgurl_Final;
                }
                else
                {
                    imgurl_Final = "~/assets/images/No_Image.jpg";
                    dr["imgurl"] = imgurl_Final;
                }

                //string[] filePaths = Directory.GetFiles(Server.MapPath("~/" + impath));
                //   List<ListItem> files = new List<ListItem>();
                //   foreach (string filePath in filePaths)
                //   {
                //       string fileName = Path.GetFileName(filePath);
                //       files.Add(new ListItem(fileName, "~/Images/" + fileName));
                //   }


                //string Path = ConfigurationManager.AppSettings["path_1"].ToString();

                //List<string> images = new List<string>();

                //foreach (string filter in filters.Split(';'))
                //{
                //    FileInfo[] fit = new DirectoryInfo(this.Server.MapPath(Path)).GetFiles(filter);
                //    foreach (FileInfo fi in fit)
                //    {
                //        images.Add(String.Format(Path + "/{0}", fi));
                //    }
                //}

                //if (filUpload.HasFile)
                //{
                //    string FileName = Path.GetFileName(filUpload.PostedFile.FileName);

                //    
                //    {
                //        filUpload.SaveAs(Server.MapPath("~/" + path_1 + token_Name + Exten));
                //        //filUpload.SaveAs("D:/Images/" + Shade_Name.Trim() + Exten);
                //    }
                //}

                //dr["imgurl"] = "Handler.ashx?f=" + imgurl_Final + ""; //imgurl_Final;
                dt.Rows.Add(dr);
                ViewState["ItemTable"] = dt;
                Repeater1.DataSource = dt;
                Repeater1.DataBind();

                //Totalsum();


                ddlDocType.SelectedValue = "0";
                ddlDocType.Enabled = true;
                txtDocNo.Text = "";
                txtDigit.InnerText = "";
            }
        }
    }
    protected void rbtnPhysically_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rbtnPhysically.SelectedValue == "1")
        {
            txtPhyReason.Enabled = true;
        }
        else
        {
            txtPhyReason.Enabled = false;
        }
    }
    protected void dbtnActive_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (dbtnActive.SelectedValue == "2")
        {
            txtReason.Enabled = true;
            txtReliveDate.Enabled = true;
        }
        else
        {
            txtReason.Enabled = false;
            txtReliveDate.Enabled = false;
        }
    }
    protected void ddlVehicleType_SelectedIndexChanged(object sender, EventArgs e)
    {
        Load_BusNo();
    }
    protected void txtBusNo_SelectedIndexChanged(object sender, EventArgs e)
    {
        Load_Route();
        if (txtVillage.Items.Count >= 2)
        {
            txtVillage.SelectedIndex = 1;
        }
    }

    protected void GridDeleteClick_Certificate(object sender, CommandEventArgs e)
    {
        DataTable qry_dt = new DataTable();
        bool ErrFlag = false;
        string qry = "";

        DataTable dt = new DataTable();
        dt = (DataTable)ViewState["CertTable"];
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            if (dt.Rows[i]["Certificate_No"].ToString() == e.CommandName.ToString())
            {
                dt.Rows.RemoveAt(i);
                dt.AcceptChanges();
            }
        }
        ViewState["CertTable"] = dt;
        Load_OLD_data1();
    }

    protected void chkAdolescent_CheckedChanged(object sender, EventArgs e)
    {
        if (chkAdolescent.Checked == true)
        {
            chkAge18Complete.Enabled = true;
        }
        else
        {
            chkAge18Complete.Checked = false;
            chkAge18Complete.Enabled = false;
            txtAge18Comp_Date.Enabled = false;
        }
    }

    protected void chkAge18Complete_CheckedChanged(object sender, EventArgs e)
    {
        if (chkAge18Complete.Checked == true)
        {
            txtAge18Comp_Date.Enabled = true;
        }
        else
        {
            txtAge18Comp_Date.Enabled = false;
        }
    }

    protected void txtRefType_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtRefMobileNo.Enabled = false;
        txtAgentName.Enabled = false;
        txtRefParentsName.Enabled = false;

        txtCommissionAmt.Enabled = false;
        txtCommissionAmt.Text = "0";

        txtAgentName.SelectedValue = "-Select-";
        txtRefParentsName.Text = "";
        txtRefMobileNo.Text = "";
        if (txtRefType.SelectedItem.Text == "Agent")
        {
            txtRefMobileNo.Enabled = true;
            txtAgentName.Enabled = true;
            txtRefParentsName.Enabled = false;
            txtCommissionAmt.Enabled = false;
        }
        else if (txtRefType.SelectedItem.Text == "Parent")
        {
            txtAgentName.Enabled = false;
            txtRefParentsName.Enabled = true;
            txtRefMobileNo.Enabled = true;
            txtCommissionAmt.Enabled = true;
        }
    }

    protected void txtAgentName_SelectedIndexChanged(object sender, EventArgs e)
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        if (txtAgentName.SelectedItem.Text != "-Select-")
        {
            query = "Select * from MstAgent where AgentName='" + txtAgentName.SelectedItem.Text + "'";
            dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        }

        if (dtdsupp.Rows.Count != 0)
        {
            txtRefMobileNo.Text = dtdsupp.Rows[0]["Mobile"].ToString();
            txtCommissionAmt.Text = dtdsupp.Rows[0]["Commission"].ToString();
        }
        else
        {
            txtRefMobileNo.Text = "";
            txtCommissionAmt.Text = "0";
        }
    }

    protected void ddlDocType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlDocType.SelectedItem.Text == "Adhar Card")
        {
            txtDigit.InnerText = "12-digit";
        }
        else if (ddlDocType.SelectedItem.Text == "Voter Card")
        {
            txtDigit.InnerText = "10-digit";
        }
        else if (ddlDocType.SelectedItem.Text == "Ration Card")
        {
            txtDigit.InnerText = "12-digit";
        }
        else if (ddlDocType.SelectedItem.Text == "Pan Card")
        {
            txtDigit.InnerText = "10-digit";
        }
        else if (ddlDocType.SelectedItem.Text == "Driving Licence")
        {
            txtDigit.InnerText = "16-digit";
        }
        else if (ddlDocType.SelectedItem.Text == "Smart Card")
        {
            txtDigit.InnerText = "19-digit";
        }
        else if (ddlDocType.SelectedItem.Text == "Bank Pass Book")
        {
            txtDigit.InnerText = "";
        }
        else if (ddlDocType.SelectedItem.Text == "Others")
        {
            txtDigit.InnerText = "";
        }
        else if (ddlDocType.SelectedItem.Text == "Passport")
        {
            txtDigit.InnerText = "8-digit";
        }
        else
        {
            txtDigit.InnerText = "";
        }

    }
    protected void chkExment_CheckedChanged(object sender, EventArgs e)
    {
        if (chkExment.Checked == true)
        {
            txtFormIDate.Enabled = true;
        }
        else
        {
            txtFormIDate.Text = "";
            txtFormIDate.Enabled = false;
        }
    }

    protected void ddlWagesType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlWagesType.SelectedItem.Text.ToUpper() == "HOSTEL")
        {
            ddlWorkType.Enabled = true;
            ddlHostelExp.Enabled = true;
        }
        else
        {
            // ddlWorkType.Enabled = false;
            ddlHostelExp.Enabled = false;
        }
    }
    protected void ddlBankName_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataTable dt = new DataTable();
        string query = "";
        query = "Select *from MstBank where BankName='" + ddlBankName.SelectedItem.Text + "'";
        dt = objdata.RptEmployeeMultipleDetails(query);

        if (dt.Rows.Count != 0)
        {
            //txtIFSC.Text = dt.Rows[0]["IFSCCode"].ToString();
            //txtBranch.Text = dt.Rows[0]["Branch"].ToString();
        }


    }

    protected void btnCancel_Approve_Click(object sender, EventArgs e)
    {
        bool ErrFlag = false;
        if (txtCanecel_Reason_Approve.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the Reason To Cancel..!');", true);
            txtCanecel_Reason_Approve.Focus();
        }

        if (!ErrFlag)
        {
            //Update Employee Status
            SSQL = "Update Employee_Mst_Status set Emp_Status='Cancel',Cancel_Reson='" + txtCanecel_Reason_Approve.Text + "'";
            SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And MachineID='" + txtMachineID.Text + "'";
            objdata.RptEmployeeMultipleDetails(SSQL);

            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Employee Cancelled Successfully..!');", true);

            Clear_All_Field();
            Response.Redirect("EmployeeApproval.aspx");
        }
    }

    protected void btnApprove_Click(object sender, EventArgs e)
    {

        DataTable DT = new DataTable();
        DataTable DT_Check = new DataTable();
        SSQL = "Select * from Employee_Mst_New_Emp Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And MachineID='" + txtMachineID.Text.ToString() + "'";
        DT = objdata.RptEmployeeMultipleDetails(SSQL);
        if (DT.Rows.Count != 0)
        {
            DataTable Cancel_DT = new DataTable();
            SSQL = "Select * from Employee_Mst_Status Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And MachineID='" + txtMachineID.Text.ToString() + "'";
            SSQL = SSQL + " And Emp_Status='Cancel'";
            Cancel_DT = objdata.RptEmployeeMultipleDetails(SSQL);

            if (Cancel_DT.Rows.Count == 0)
            {
                //Insert Employee Master Table
                SSQL = "Select * from Employee_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And MachineID='" + txtMachineID.Text.ToString() + "'";
                DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                if (DT_Check.Rows.Count != 0)
                {
                    SSQL = "Delete from Employee_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And MachineID='" + txtMachineID.Text.ToString() + "'";
                    objdata.RptEmployeeMultipleDetails(SSQL);
                }

                SSQL = "INSERT INTO Employee_Mst Select * from Employee_Mst_New_Emp";
                SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And MachineID='" + txtMachineID.Text.ToString() + "'";
                objdata.RptEmployeeMultipleDetails(SSQL);



                //Employee Level
                DataTable DT_Chk = new DataTable();
                SSQL = "Select * from Employee_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And MachineID='" + txtMachineID.Text.ToString() + "'";
                DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                string EmpLevel = ""; string ExistingCode = "";
                if (DT_Check.Rows.Count != 0)
                {
                    EmpLevel = DT_Check.Rows[0]["EmpLevel"].ToString();
                    ExistingCode = DT_Check.Rows[0]["ExistingCode"].ToString();
                    if (EmpLevel == "Semi-Exp")
                    {
                        DataTable DT_Level = new DataTable();

                        SSQL = "Select *from Training_Level_Change where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
                        SSQL = SSQL + " And EmpNo='" + txtMachineID.Text.ToString() + "'";
                        DT_Level = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_Level.Rows.Count == 0)
                        {
                            SSQL = "insert into Training_Level_Change(Ccode,Lcode,EmpNo,MachineID,ExistingCode,";
                            SSQL = SSQL + "Training_Level,Level_Date)values('" + SessionCcode + "','" + SessionLcode + "',";
                            SSQL = SSQL + "'" + txtMachineID.Text.ToString() + "','" + txtMachineID.Text.ToString() + "',";
                            SSQL = SSQL + "'" + ExistingCode + "','Semi-Exp',convert(varchar,GETDATE(),103))";
                            objdata.RptEmployeeMultipleDetails(SSQL);
                        }
                    }
                }


                //Update Employee Status
                SSQL = "Update Employee_Mst_Status set Emp_Status='Completed',Cancel_Reson=''";
                SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And MachineID='" + txtMachineID.Text.ToString() + "'";
                objdata.RptEmployeeMultipleDetails(SSQL);

                SSQL = "Delete from Employee_Mst_New_Emp Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And MachineID='" + txtMachineID.Text.ToString() + "'";
                objdata.RptEmployeeMultipleDetails(SSQL);

                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Employee Approved Successfully..!');", true);

                Clear_All_Field();
                Response.Redirect("EmployeeApproval.aspx");
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Employee get Cancelled.. Cannot Approve..!');", true);
            }
        }
    }

    protected void ChkInsurance_Elgbl_CheckedChanged(object sender, EventArgs e)
    {
        if (ChkInsurance_Elgbl.Checked == true)
        {
            txtInssurance_Joining_Date.Enabled = true;
        }
        else
        {
            txtInssurance_Joining_Date.Text = "";
            txtInssurance_Joining_Date.Enabled = false;
        }
    }

    protected void ddlWorkType_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (ddlWorkType.SelectedItem.Text == "Confirmation")
        {
            txtConfirmation_Date.Enabled = true;
        }
        else
        {
            txtConfirmation_Date.Enabled = false;
        }
    }

    private void Initial_Data_EmpEduDet_Referesh()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add(new DataColumn("InstituteName", typeof(string)));
        dt.Columns.Add(new DataColumn("CourseName", typeof(string)));
        dt.Columns.Add(new DataColumn("PassingYear", typeof(string)));
        dt.Columns.Add(new DataColumn("Precentage", typeof(string)));
        dt.Columns.Add(new DataColumn("Remarks", typeof(string)));
        rptEduDetEmp.DataSource = dt;
        rptEduDetEmp.DataBind();
        ViewState["EmpEduDet"] = rptEduDetEmp.DataSource;
    }
    private void Initial_Data_EmpExpDet_Referesh()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add(new DataColumn("CompanyName", typeof(string)));
        dt.Columns.Add(new DataColumn("Designation", typeof(string)));
        dt.Columns.Add(new DataColumn("FDate", typeof(string)));
        dt.Columns.Add(new DataColumn("TDate", typeof(string)));
        dt.Columns.Add(new DataColumn("NoOfYear", typeof(string)));
        dt.Columns.Add(new DataColumn("Remarks", typeof(string)));

        rptExpDetEmp.DataSource = dt;
        rptExpDetEmp.DataBind();
        ViewState["EmpExpDet"] = rptExpDetEmp.DataSource;

        //dt = Repeater1.DataSource;
    }


    protected void btnAddEdu_Click(object sender, EventArgs e)
    {
        Boolean ErrFlag = false;
        DataTable DT = new DataTable();
        DataRow dr = null;

        if (txtMachineID.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the Machine ID...');", true);
        }

        if (txtInstiName.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the Institute Name...');", true);
        }

        if (txtCourse.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the Course Name...');", true);
        }

        if (txtPassYear.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the Passing Year...');", true);
        }

        if (txtPrecent.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the Precentage...');", true);
        }

        if (!ErrFlag)
        {
            // check view state is not null  
            if (ViewState["EmpEduDet"] != null)
            {
                DT = (DataTable)ViewState["EmpEduDet"];

                if (!ErrFlag)
                {
                    dr = DT.NewRow();
                    dr["InstituteName"] = txtInstiName.Text;
                    dr["CourseName"] = txtCourse.Text;
                    dr["PassingYear"] = txtPassYear.Text;
                    dr["Precentage"] = txtPrecent.Text;
                    dr["Remarks"] = txtEduRemark.Text;

                    DT.Rows.Add(dr);
                    ViewState["EmpEduDet"] = DT;
                    rptEduDetEmp.DataSource = DT;
                    rptEduDetEmp.DataBind();

                    Load_OLD_data_EmpEdu();

                    txtInstiName.Text = ""; txtCourse.Text = ""; txtPassYear.Text = ""; txtPrecent.Text = "";
                    txtEduRemark.Text = "";
                }

            }
            else
            {
                dr = DT.NewRow();
                dr["InstituteName"] = txtInstiName.Text;
                dr["CourseName"] = txtCourse.Text;
                dr["PassingYear"] = txtPassYear.Text;
                dr["Precentage"] = txtPrecent.Text;
                dr["Remark"] = txtEduRemark.Text;

                DT.Rows.Add(dr);
                ViewState["EmpEduDet"] = DT;
                rptEduDetEmp.DataSource = DT;
                rptEduDetEmp.DataBind();

                Load_OLD_data_EmpEdu();

                txtInstiName.Text = ""; txtCourse.Text = ""; txtPassYear.Text = ""; txtPrecent.Text = "";
                txtEduRemark.Text = "";


            }
        }
    }

    protected void grdbtnEmpEduEdit_Cilck(object sender, CommandEventArgs e)
    {
        string SSQL = "";
        DataTable DT = new DataTable();
        SSQL = "Select EmpNo,ExistingCode,InstituteName,CourseName,YearofPassing,Precentage,Remarks from Employee_EduDet_Mst";
        SSQL = SSQL + " where InstituteName='" + e.CommandName.ToString() + "' and EmpNo='" + txtMachineID.Text + "' and CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
        DT = objdata.RptEmployeeMultipleDetails(SSQL);
        if (DT.Rows.Count > 0)
        {
            txtInstiName.Text = DT.Rows[0]["InstituteName"].ToString();
            txtCourse.Text = DT.Rows[0]["CourseName"].ToString();
            txtPassYear.Text = DT.Rows[0]["YearofPassing"].ToString();
            txtPrecent.Text = DT.Rows[0]["Precentage"].ToString();
            txtEduRemark.Text = DT.Rows[0]["Remarks"].ToString();
            grdbtnEmpEdu_Cilck(sender, e);
        }
    }


    protected void grdbtnEmpEdu_Cilck(object sender, CommandEventArgs e)
    {
        DataTable qry_dt = new DataTable();
        bool ErrFlag = false;
        string qry = "";

        DataTable dt = new DataTable();
        dt = (DataTable)ViewState["EmpEduDet"];
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            if (dt.Rows[i]["InstituteName"].ToString() == e.CommandName.ToString())
            {
                dt.Rows.RemoveAt(i);
                dt.AcceptChanges();
            }
        }
        ViewState["EmpEduDet"] = dt;
        Load_OLD_data_EmpEdu();
    }
    protected void btnAddExp_Click(object sender, EventArgs e)
    {
        Boolean ErrFlag = false;
        DataTable DT = new DataTable();
        DataRow dr = null;

        if (txtMachineID.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the Machine ID...');", true);
        }

        if (txtPrvCompName.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the Company Name...');", true);
        }

        if (txtPrvDesign.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the Designation...');", true);
        }

        if (txtPrvFDate.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the From Date...');", true);
        }

        if (txtPrvTDate.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the To Date...');", true);
        }

        if (txtPrvNoYears.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter Year Of Exp...');", true);
        }


        if (!ErrFlag)
        {
            Prev_Working_Exp_Calc();
            // check view state is not null  
            if (ViewState["EmpExpDet"] != null)
            {
                DT = (DataTable)ViewState["EmpExpDet"];

                if (!ErrFlag)
                {
                    dr = DT.NewRow();
                    dr["CompanyName"] = txtPrvCompName.Text;
                    dr["Designation"] = txtPrvDesign.Text;
                    dr["FDate"] = txtPrvFDate.Text;
                    dr["TDate"] = txtPrvTDate.Text;
                    dr["NoOfYear"] = txtPrvNoYears.Text;
                    dr["Remarks"] = txtExpRemarks.Text;

                    DT.Rows.Add(dr);
                    ViewState["EmpExpDet"] = DT;
                    rptExpDetEmp.DataSource = DT;
                    rptExpDetEmp.DataBind();

                    Load_OLD_data_EmpExp();

                    txtPrvCompName.Text = ""; txtPrvDesign.Text = ""; txtPrvFDate.Text = ""; txtPrvTDate.Text = "";
                    txtPrvNoYears.Text = ""; txtExpRemarks.Text = "";
                }

            }
            else
            {
                dr = DT.NewRow();
                dr["CompanyName"] = txtPrvCompName.Text;
                dr["Designation"] = txtPrvDesign.Text;
                dr["FDate"] = txtPrvFDate.Text;
                dr["TDate"] = txtPrvTDate.Text;
                dr["NoOfYear"] = txtPrvNoYears.Text;
                dr["Remarks"] = txtExpRemarks.Text;

                DT.Rows.Add(dr);
                ViewState["EmpExpDet"] = DT;
                rptExpDetEmp.DataSource = DT;
                rptExpDetEmp.DataBind();

                Load_OLD_data_EmpExp();

                txtPrvCompName.Text = ""; txtPrvDesign.Text = ""; txtPrvFDate.Text = ""; txtPrvTDate.Text = "";
                txtPrvNoYears.Text = ""; txtExpRemarks.Text = "";
            }
        }
    }

    protected void txtFam_DOB_TextChanged(object sender, EventArgs e)
    {
        Family_Mem_AgeCalc();
    }

    public void Family_Mem_AgeCalc()
    {
        try
        {
            if (txtFam_DOB.Text != "")
            {
                int dt = System.DateTime.Now.Year;
                string date1Day = this.txtFam_DOB.Text.Remove(2);
                string date1Month = this.txtFam_DOB.Text.Substring(3, 2);
                string date1Year = this.txtFam_DOB.Text.Substring(6);
                int date2year = Convert.ToInt32(date1Year.ToString());
                int datediff = dt - date2year;

                if (datediff >= 0)
                {
                    string age = Convert.ToString(datediff);
                    txtFam_Age.Text = age.ToString();

                }
                else
                {
                    bool ErrFlag = false;
                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Give Valid Date');", true);
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Give Valid Date');", true);

                    ErrFlag = true;
                }
            }
            else
            {
                txtFam_Age.Text = "";
            }
        }
        catch (Exception ex)
        {
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Give Valid Date');", true);
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Give Valid Date');", true);

        }

    }

    protected void BtnAdd_Family_Click(object sender, EventArgs e)
    {
        Boolean ErrFlag = false;
        DataTable DT = new DataTable();
        DataRow dr = null;

        if (txtFam_Name.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the Family Member Name...');", true);
        }
        if (txtFam_DOB.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the Family Member Date of Birth...');", true);
        }
        if (txtFam_Relationship.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the Family Member Relationship...');", true);
        }




        if (!ErrFlag)
        {
            // check view state is not null  
            if (ViewState["Family_Member_Table"] != null)
            {
                DT = (DataTable)ViewState["Family_Member_Table"];

                if (!ErrFlag)
                {
                    dr = DT.NewRow();
                    dr["Member_Name"] = txtFam_Name.Text;
                    dr["Member_DOB"] = txtFam_DOB.Text;
                    dr["Member_Age"] = txtFam_Age.Text;
                    dr["Relationship"] = txtFam_Relationship.Text;
                    dr["Member_Mobile_No"] = txtFam_Mobile_No.Text;
                    dr["Member_Nominee"] = txtFam_Nominee.Text;
                    dr["Member_Nominee_Per"] = txtFam_Nominee_Percent.Text;

                    DT.Rows.Add(dr);
                    ViewState["Family_Member_Table"] = DT;
                    Repeater_Family.DataSource = DT;
                    Repeater_Family.DataBind();

                    Load_Family_Member_OLD_data();

                    txtFam_Name.Text = ""; txtFam_DOB.Text = ""; txtFam_Age.Text = ""; txtFam_Relationship.Text = "";
                    txtFam_Mobile_No.Text = ""; txtFam_Nominee.Text = ""; txtFam_Nominee_Percent.Text = "";
                }

            }
            else
            {
                dr = DT.NewRow();
                dr["Member_Name"] = txtFam_Name.Text;
                dr["Member_DOB"] = txtFam_DOB.Text;
                dr["Member_Age"] = txtFam_Age.Text;
                dr["Relationship"] = txtFam_Relationship.Text;
                dr["Member_Mobile_No"] = txtFam_Mobile_No.Text;
                dr["Member_Nominee"] = txtFam_Nominee.Text;
                dr["Member_Nominee_Per"] = txtFam_Nominee_Percent.Text;

                DT.Rows.Add(dr);
                ViewState["Family_Member_Table"] = DT;
                Repeater_Family.DataSource = DT;
                Repeater_Family.DataBind();

                Load_Family_Member_OLD_data();

                txtFam_Name.Text = ""; txtFam_DOB.Text = ""; txtFam_Age.Text = ""; txtFam_Relationship.Text = "";
                txtFam_Mobile_No.Text = ""; txtFam_Nominee.Text = ""; txtFam_Nominee_Percent.Text = "";
            }
        }
    }


    protected void GridEdit_Family_Click(object sender, CommandEventArgs e)
    {
        string SSQL = "";
        DataTable DT = new DataTable();

        SSQL = "Select EmpNo,Member_Name,Member_DOB,Member_Age,Relationship,Member_Mobile_No,Member_Nominee,Member_Nominee_Per";
        SSQL = SSQL + " from Employee_Family_Members_Det where Member_Name='" + e.CommandName.ToString() + "' and EmpNo='" + txtMachineID.Text + "' and CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
        DT = objdata.RptEmployeeMultipleDetails(SSQL);
        if (DT.Rows.Count > 0)
        {
            txtFam_Name.Text = DT.Rows[0]["Member_Name"].ToString();
            txtFam_DOB.Text = DT.Rows[0]["Member_DOB"].ToString();
            txtFam_Age.Text = DT.Rows[0]["Member_Age"].ToString();
            txtFam_Relationship.Text = DT.Rows[0]["Relationship"].ToString();
            txtFam_Mobile_No.Text = DT.Rows[0]["Member_Mobile_No"].ToString();
            txtFam_Nominee.Text = DT.Rows[0]["Member_Nominee"].ToString();
            txtFam_Nominee_Percent.Text = DT.Rows[0]["Member_Nominee_Per"].ToString();
            GridDelete_Family_Click(sender, e);
        }

    }

    protected void GridEditClick_Exp(object sender, CommandEventArgs e)
    {
        string SSQL = "";
        DataTable DT = new DataTable();
        SSQL = "Select EmpNo,ExistingCode,CompanyName,Designation,FromDate,ToDate,WorkingYear,Remarks from Employee_ExpDet_Mst";
        SSQL = SSQL + " where CompanyName='" + e.CommandName.ToString() + "' and EmpNo='" + txtMachineID.Text + "' and CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
        DT = objdata.RptEmployeeMultipleDetails(SSQL);
        if (DT.Rows.Count > 0)
        {
            txtPrvCompName.Text = DT.Rows[0]["CompanyName"].ToString();
            txtPrvDesign.Text = DT.Rows[0]["Designation"].ToString();
            txtPrvFDate.Text = DT.Rows[0]["FromDate"].ToString();
            txtPrvTDate.Text = DT.Rows[0]["ToDate"].ToString();
            txtPrvNoYears.Text = DT.Rows[0]["WorkingYear"].ToString();
            txtExpRemarks.Text = DT.Rows[0]["Remarks"].ToString();
            GridDeleteClick_Exp(sender, e);
        }

    }
    protected void GridDelete_Family_Click(object sender, CommandEventArgs e)
    {
        DataTable qry_dt = new DataTable();
        bool ErrFlag = false;
        string qry = "";

        DataTable dt = new DataTable();
        dt = (DataTable)ViewState["Family_Member_Table"];
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            if (dt.Rows[i]["Member_Name"].ToString() == e.CommandName.ToString())
            {
                dt.Rows.RemoveAt(i);
                dt.AcceptChanges();
            }
        }
        ViewState["Family_Member_Table"] = dt;
        Load_Family_Member_OLD_data();

    }
    protected void GridDeleteClick_Exp(object sender, CommandEventArgs e)
    {
        DataTable qry_dt = new DataTable();
        bool ErrFlag = false;
        string qry = "";

        DataTable dt = new DataTable();
        dt = (DataTable)ViewState["EmpExpDet"];
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            if (dt.Rows[i]["CompanyName"].ToString() == e.CommandName.ToString())
            {
                dt.Rows.RemoveAt(i);
                dt.AcceptChanges();
            }
        }
        ViewState["EmpExpDet"] = dt;
        Load_OLD_data_EmpExp();

    }

    private void Load_Family_Member_OLD_data()
    {
        DataTable dt = new DataTable();
        dt = (DataTable)ViewState["Family_Member_Table"];
        Repeater_Family.DataSource = dt;
        Repeater_Family.DataBind();
    }

    private void Initial_Data_Family_Member_Referesh()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add(new DataColumn("Member_Name", typeof(string)));
        dt.Columns.Add(new DataColumn("Member_DOB", typeof(string)));
        dt.Columns.Add(new DataColumn("Member_Age", typeof(string)));
        dt.Columns.Add(new DataColumn("Relationship", typeof(string)));
        dt.Columns.Add(new DataColumn("Member_Mobile_No", typeof(string)));
        dt.Columns.Add(new DataColumn("Member_Nominee", typeof(string)));
        dt.Columns.Add(new DataColumn("Member_Nominee_Per", typeof(string)));

        Repeater_Family.DataSource = dt;
        Repeater_Family.DataBind();
        ViewState["Family_Member_Table"] = Repeater_Family.DataSource;

        //dt = Repeater1.DataSource;
    }
    protected void txtPrvTDate_TextChanged(object sender, EventArgs e)
    {
        Prev_Working_Exp_Calc();
    }

    protected void txtPrvFDate_TextChanged(object sender, EventArgs e)
    {
        Prev_Working_Exp_Calc();
    }

    private void Prev_Working_Exp_Calc()
    {
        string query = "";
        DataTable DT_N = new DataTable();
        txtPrvNoYears.Text = "0";
        if (txtPrvFDate.Text != "" && txtPrvTDate.Text != "")
        {
            query = "Select convert(varchar(3),DATEDIFF(MONTH, Convert(Datetime,'" + txtPrvFDate.Text + "',103), Convert(Datetime,'" + txtPrvTDate.Text + "',103))/12) + '.'";
            query = query + " + convert(varchar(2),DATEDIFF(MONTH, Convert(Datetime,'" + txtPrvFDate.Text + "',103), Convert(Datetime,'" + txtPrvTDate.Text + "',103)) % 12) as Experience";
            DT_N = objdata.RptEmployeeMultipleDetails(query);
            if (DT_N.Rows.Count != 0)
            {
                txtPrvNoYears.Text = DT_N.Rows[0]["Experience"].ToString();
            }
        }
    }

    protected void btnEmp_Paass_Reset_Click(object sender, EventArgs e)
    {
        Boolean ErrFlag = false;
        DataTable DT = new DataTable();
        DataRow dr = null;

        if (txtExistingCode.Text.ToString() == "" || txtMachineID.Text.ToString() == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the Token No And Machine ID...');", true);
        }

        if (!ErrFlag)
        {
            SSQL = "Select * from Employee_Mst where ExistingCode='" + txtExistingCode.Text + "' And MachineID='" + txtMachineID.Text + "'";
            SSQL = SSQL + " And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
            DT = objdata.RptEmployeeMultipleDetails(SSQL);
            if (DT.Rows.Count != 0)
            {
                SSQL = "Update Employee_Mst set New_Password='" + txtEmp_PassWord.Text + "' where ExistingCode='" + txtExistingCode.Text + "' And MachineID='" + txtMachineID.Text + "'";
                SSQL = SSQL + " And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                objdata.RptEmployeeMultipleDetails(SSQL);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Employee Password ReSet Successfully...');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('EMployee No Not Fount...');", true);
            }
        }



    }
}
