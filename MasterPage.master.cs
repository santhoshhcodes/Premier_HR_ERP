using Altius.BusinessAccessLayer.BALDataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Data;

public partial class MasterPage : System.Web.UI.MasterPage
{
    protected System.Resources.ResourceManager rm;
    protected string PayrollRegisterContentMeta, pageTitle;
    System.Globalization.CultureInfo culterInfo = new System.Globalization.CultureInfo("en-GB");
    BALDataAccess objdata = new BALDataAccess();

    string SessionCcode = "";
    string SessionLcode = "";
    string SessionShortLcode = "";
    string ProfileImg = "";
    string SessionCMS;
    string SessionRights;
    string SessionEpay;
    string SessionLocationName;
    string SesRoleCode = "";
    string SSQL = "";
    string SessionUser = "";
    string SessionUserId = "";
    string SessionCat = "";
    bool ErrFlg = false;

    protected void Page_Load(object sender, EventArgs e)
    {
        if ((string)Session["UserID"] == null)
        {
            Response.Redirect("Default.aspx");
        }
        else
        {
           // lblUserName_side.Text = Session["Usernmdisplay"].ToString();
            lblUserName.Text = Session["Usernmdisplay"].ToString();
            //lblUserEmail.Text = Session["UserId"].ToString();
            SessionUserId= Session["UserId"].ToString();
            SessionCcode = Session["Ccode"].ToString();
            SessionLcode = Session["Lcode"].ToString();

            DataTable DT_User = new DataTable();

            SSQL = "SELECT Title, FirstName FROM Employee_Mst ";
            SSQL = SSQL + "WHERE ExistingCode = '" + SessionUserId + "' ";
            SSQL = SSQL + "AND CompCode = '" + SessionCcode + "' ";
            SSQL = SSQL + "AND LocCode = '" + SessionLcode + "'";

            DT_User = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT_User.Rows.Count > 0)
            {
                lblUserEmail.Text = DT_User.Rows[0]["Title"].ToString()
                                  + " "
                                  + DT_User.Rows[0]["FirstName"].ToString();
                lblUserName_side.Text = DT_User.Rows[0]["Title"].ToString()
                                  + " "
                                  + DT_User.Rows[0]["FirstName"].ToString();
            }
            else
            {
                lblUserEmail.Text = Session["UserId"].ToString();
                lblUserName_side.Text = Session["Usernmdisplay"].ToString();
            }

            lblDesign.Text = Session["UserDesignation"].ToString();
            SessionCcode = Session["Ccode"].ToString();
            SessionLcode = Session["Lcode"].ToString();
            SessionShortLcode = Session["Short_Lcode"].ToString();
            SessionUser = Session["Usernmdisplay"].ToString();
            SessionUserId = Session["UserId"].ToString();
            SesRoleCode = Session["RoleCode"].ToString();
            SessionCat = Session["CatName"].ToString();
            ProfileImg = Session["ProfileImg"] != null ? Session["ProfileImg"].ToString() : "";

            string defaultAvatar = "~/assets/images/avatar.jpg";
            string finalProfileImg = defaultAvatar;

            if (!string.IsNullOrWhiteSpace(ProfileImg))
            {
                string physicalPath = Server.MapPath(ProfileImg);
                if (File.Exists(physicalPath))
                {
                    finalProfileImg = ProfileImg;
                }
            }

            ImgUserProfilePicture.ImageUrl = finalProfileImg;
            ImgUserProfilePicture_head.ImageUrl = finalProfileImg;
            ImgUserProfilePicture_Side.ImageUrl = finalProfileImg;

            if (!IsPostBack)
            {
                //lblLocName.Text = SessionLcode;

                DataTable DT_HeaderLocation = new DataTable();

                SSQL = "SELECT Loc_Short, Loc_Code FROM LocationMst ";
                SSQL += "WHERE Lcode = '" + SessionLcode + "'";

                DT_HeaderLocation = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_HeaderLocation.Rows.Count > 0)
                {
                    lblHeaderLocation.Text = "PREMIER - "
                        + DT_HeaderLocation.Rows[0]["Loc_Short"].ToString()
                        + " - "
                        + DT_HeaderLocation.Rows[0]["Loc_Code"].ToString();
                }

                if (SessionUser != "SCOTO MD")
                {
                    if (SessionUser.ToUpper() == "ADMIN")
                    {
                        DataTable DT = new DataTable();

                        SSQL = @"SELECT 
                Loc_Short + ' - ' + CAST(Loc_Code AS VARCHAR(20)) AS LocationName
             FROM LocationMst
             WHERE Loc_Short NOT IN ('PH')";

                        DT = objdata.RptEmployeeMultipleDetails(SSQL);

                        ddlLocation.DataSource = DT;
                        ddlLocation.DataValueField = "LocationName";
                        ddlLocation.DataTextField = "LocationName";
                        ddlLocation.DataBind();

                        DataTable DT_Loca = new DataTable();

                        SSQL = @"SELECT 
                Loc_Short + ' - ' + CAST(Loc_Code AS VARCHAR(20)) AS LocationName
             FROM LocationMst
             WHERE LCode = '" + SessionLcode + "'";

                        DT_Loca = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_Loca.Rows.Count > 0)
                        {
                            ddlLocation.SelectedValue = DT_Loca.Rows[0]["LocationName"].ToString();
                        }

                        ddlLocation.Visible = true;
                        btnSetLocation.Visible = true;
                    }
                    else
                    {
                        DataTable DT = new DataTable();

                        SSQL = " Select A.LocationName[LocationName] from (  ";
                        SSQL = SSQL + " Select B.Loc_Short + ' - ' + CAST(B.Loc_Code AS VARCHAR(20)) [LocationName] from Employee_Mst A Inner join LocationMst B on B.Lcode = A.LocCode  ";
                        SSQL = SSQL + " Where A.ExistingCode = '" + SessionUserId + "' ";

                        SSQL = SSQL + " Union All ";

                        SSQL = SSQL + " Select B.Loc_Short + ' - ' + CAST(B.Loc_Code AS VARCHAR(20)) [LocationName] from Employee_UnitDet_Mst A Inner join LocationMst B on B.Loc_Short = A.UnitName where A.Ccode='" + SessionCcode + "' ";
                        SSQL = SSQL + " And A.ExistingCode='" + SessionUserId + "' )A ";

                        DT = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT.Rows.Count > 0)
                        {
                            ddlLocation.Items.Clear();

                            ddlLocation.DataSource = DT;
                            ddlLocation.DataTextField = "LocationName";
                            ddlLocation.DataValueField = "LocationName";
                            ddlLocation.DataBind();

                            ddlLocation.Visible = true;
                            btnSetLocation.Visible = true;
                        }

                        else
                        {
                            DataTable DT_Det = new DataTable();

                            SSQL = " Select distinct A.LocationName[LocationName] from (  ";
                            SSQL = SSQL + " Select B.Loc_Short + ' - ' + CAST(B.Loc_Code AS VARCHAR(20)) [LocationName] from UserDetails A Inner join LocationMst B on B.Lcode = A.LCode  ";
                            SSQL = SSQL + " Where A.UserID = '" + SessionUserId + "' ";

                            SSQL = SSQL + " Union All ";

                            SSQL = SSQL + " Select B.Loc_Short + ' - ' + CAST(B.Loc_Code AS VARCHAR(20)) [LocationName] from UserDetails_Det A Inner join LocationMst B on B.Loc_Short = A.Name where A.Ccode='" + SessionCcode + "' ";
                            SSQL = SSQL + " And A.UserID='" + SessionUserId + "' and A.Type='Location' )A ";

                            DT_Det = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_Det.Rows.Count > 0)
                            {
                                ddlLocation.Items.Clear();

                                ddlLocation.DataSource = DT_Det;
                                ddlLocation.DataTextField = "LocationName";
                                ddlLocation.DataValueField = "LocationName";
                                ddlLocation.DataBind();

                                ddlLocation.Visible = true;
                                btnSetLocation.Visible = true;
                            }
                        
                            else
                            {
                                ddlLocation.Visible = false;
                                btnSetLocation.Visible = false;
                            }
                        }
                    }

                    ddlLocation.SelectedValue = SessionShortLcode;
                }
            }

            //ddlLocation.SelectedValue = SessionLcode;
        }

        if (SessionUser != "SCOTO MD")
        {
            All_Module_Disable();
            NonAdmin_User_Rights_Check();
        }

        this.FindControl("Menu_HR_Manual_Entry_With_Approval").Visible = false;

        if (SesRoleCode == "Emp")
        {
            string SelectedLocation = ddlLocation.SelectedItem.Text.Split('-')[0].Trim();

            DataTable DT_EMP_Act = new DataTable();

            SSQL = " Select * from Employee_Mst A Inner join LocationMst B on B.Lcode = A.LocCode ";
            SSQL = SSQL + " where A.ExistingCode = '" + SessionUserId + "' and B.Loc_Short = '" + SelectedLocation + "' ";

            DT_EMP_Act = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT_EMP_Act.Rows.Count > 0)
            {
                Same_Unit_Emp_Portal();
            }
            else
            {
                Other_Unit_Emp_Portal();
            }

            SSQL = "Select Lcode,Loc_Short from LocationMst where Ccode='" + SessionCcode + "' And Loc_Short='" + SelectedLocation + "' ";

            DT_EMP_Act = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT_EMP_Act.Rows.Count > 0)
            {
                Session["Lcode"] = DT_EMP_Act.Rows[0]["Lcode"].ToString();

                Session["Short_Lcode"] = DT_EMP_Act.Rows[0]["Loc_Short"].ToString();
            }

            //Response.Redirect("/EMP_Portal/LeaveApproval.aspx");
        }
    }



    protected void btnSetLocation_Click(object sender, EventArgs e)
    {
        try
        {
            string SSQL = "";
            DataTable DT = new DataTable();

            Session.Remove("Lcode");

            // Get Loc_Short from dropdown text (Example: PCO - 101 => PCO)
            string SelectedLocation = ddlLocation.SelectedItem.Text.Split('-')[0].Trim();

            if (SesRoleCode == "Emp")
            {
                SSQL = " Select * from Employee_Mst A Inner join LocationMst B on B.Lcode = A.LocCode ";
                SSQL = SSQL + " where A.ExistingCode = '" + SessionUserId + "' and B.Loc_Short = '" + SelectedLocation + "' ";

                DT = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT.Rows.Count > 0)
                {
                    Same_Unit_Emp_Portal();
                }
                else
                {
                    Other_Unit_Emp_Portal();
                }

                SSQL = "Select distinct Lcode from LocationMst where Ccode='" + SessionCcode + "' And Loc_Short='" + SelectedLocation + "' ";

                DT = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT.Rows.Count > 0)
                {
                    Session["Lcode"] = DT.Rows[0]["Lcode"].ToString();
                    //Session["Short_Lcode"] = DT.Rows[0]["Loc_Short"].ToString();

                    Response.Redirect("/HR_Emp_Dashboard/Single_Emp_Dashboard.aspx");
                }
            }
            else
            {
                SSQL = "Select distinct Lcode,Loc_Short from LocationMst where Ccode='" + SessionCcode + "' And Loc_Short='" + SelectedLocation + "' ";

                DT = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT.Rows.Count > 0)
                {
                    Session["Lcode"] = DT.Rows[0]["Lcode"].ToString();
                    Session["Short_Lcode"] = DT.Rows[0]["Loc_Short"].ToString();

                    Response.Redirect("/MainDashboard.aspx");
                }
            }
        }
        catch (Exception ex)
        {
            // Handle exception if required
        }
    }


    private void Same_Unit_Emp_Portal()
    {
        try
        {
            this.FindControl("Link_Leave_Management").Visible = true;
            this.FindControl("Link_MyActivity").Visible = true;
            this.FindControl("Mnu_Emp_Manual").Visible = false;

            this.FindControl("Link_Salary_Management").Visible = false;
            this.FindControl("Link_HR_Policies").Visible = true;
            this.FindControl("Link_Emp_Dashboard").Visible = true;
            this.FindControl("Mnu_Employee_Dashboard").Visible = true;
            this.FindControl("Link_HR_Letters").Visible = false;
            this.FindControl("Menu_Head_HR_Appraisal").Visible = false;

            if (SessionCat == "STAFF")
            {
                this.FindControl("Mnu_Emp_Appraisel").Visible = true;
            }

            DataTable DT_Form = new DataTable();
            string query = "";
            query = "Select * from employee_mst ";
            query = query + " Where Report_Person_ID='" + SessionUserId + "'";
            query = query + " And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";

            DT_Form = objdata.RptEmployeeMultipleDetails(query);

            if (DT_Form.Rows.Count != 0)
            {
                this.FindControl("Menu_CHconvert").Visible = true;
                this.FindControl("Mnu_Team_Employee_Dashboard").Visible = true;
                this.FindControl("Mnu_Team_Attendance_Det").Visible = true;
                this.FindControl("Mnu_Team_Total_Attn").Visible = true;
                this.FindControl("leaveUpdation").Visible = true;

                this.FindControl("Mnu_Emp_LeaveApproval").Visible = true;
                this.FindControl("Mnu_Emp_LeaveSecondApproval").Visible = false;
                this.FindControl("Mnu_Emp_OTApproval").Visible = true;
                this.FindControl("Mnu_Emp_OTSecondApproval").Visible = false;
                this.FindControl("Mnu_Emp_Manual_App").Visible = false;
                this.FindControl("Menu_CHconvert").Visible = false;

                this.FindControl("Mnu_Labour_Appraisel").Visible = false;
                this.FindControl("Mnu_Appraisel_First").Visible = false;

            }
            else
            {
                query = "Select * from employee_mst ";
                query = query + " Where Report_Person_ID1='" + SessionUserId + "'";
                query = query + " And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                DT_Form = objdata.RptEmployeeMultipleDetails(query);
                if (DT_Form.Rows.Count != 0)
                {
                    this.FindControl("Mnu_Emp_OTSecondApproval").Visible = true;
                    this.FindControl("Mnu_Emp_LeaveSecondApproval").Visible = true;
                    this.FindControl("Mnu_Appraisel_Second").Visible = false;
                    this.FindControl("leaveUpdation").Visible = true;
                }
                else
                {
                    this.FindControl("Mnu_Team_Attendance_Det").Visible = false;
                    this.FindControl("Mnu_Team_Total_Attn").Visible = false;
                    this.FindControl("Menu_CHconvert").Visible = false;
                    this.FindControl("Mnu_Emp_OTApproval").Visible = false;
                    this.FindControl("Mnu_Emp_LeaveApproval").Visible = false;
                    this.FindControl("Mnu_Emp_OTSecondApproval").Visible = false;
                    this.FindControl("Mnu_Emp_LeaveSecondApproval").Visible = false;
                    this.FindControl("Mnu_Appraisel_First").Visible = false;
                    this.FindControl("Mnu_Appraisel_Second").Visible = false;
                    this.FindControl("Mnu_Emp_Manual_App").Visible = false;
                }
            }
        }
        catch (Exception ex)
        {

        }

    }

    private void Other_Unit_Emp_Portal()
    {
        try
        {
            this.FindControl("Link_Emp_Dashboard").Visible = false;
            this.FindControl("Link_MyActivity").Visible = false;
            this.FindControl("Link_Leave_Management").Visible = true;
            this.FindControl("Link_Salary_Management").Visible = false;
            this.FindControl("Link_HR_Policies").Visible = false;
            this.FindControl("Link_HR_Letters").Visible = false;
            this.FindControl("Menu_Head_HR_Appraisal").Visible = false;

            this.FindControl("Mnu_MyActivity").Visible = false;
            this.FindControl("Mnu_Emp_EL_CL").Visible = false;
            this.FindControl("Mnu_Emp_LeaveApproval").Visible = true;
            this.FindControl("Mnu_Emp_LeaveSecondApproval").Visible = false;
            this.FindControl("Mnu_Emp_OTApproval").Visible = false;
            this.FindControl("Mnu_Emp_OTSecondApproval").Visible = false;
            this.FindControl("Menu_CHconvert").Visible = false;
            this.FindControl("leaveUpdation").Visible = false;
        }
        catch (Exception ex)
        {

        }

    }

    private void All_Module_Disable()
    {
        //this.FindControl("btnStores_Link").Visible = false;
        //this.FindControl("btnMain_Lint").Visible = false;
        //this.FindControl("btnProduction").Visible = false;
        //this.FindControl("btnCotton").Visible = false;
        //this.FindControl("btneAlert_Link").Visible = false;
        //this.FindControl("btnePayroll_Link").Visible = false;
        //this.FindControl("btnQuality_Analysis_Link").Visible = false;
    }

    private void Admin_User_Rights_Check()
    {
        try
        {
            ALL_Menu_Header_Disable();
            ALL_Menu_Header_Forms_Disable();

            string ModuleID = "1";//= Encrypt("5").ToString();
            string MenuID = "";
            DataTable DT_Head = new DataTable();
            DataTable DT_Form = new DataTable();
            //Check with Header Menu
            string query = "Select Distinct Menu_LI_ID,MenuID from Admin_Company_Module_MenuHead_Rights ";
            query = query + " Where ModuleID='" + ModuleID + "'";
            query = query + " And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";

            DT_Head = objdata.RptEmployeeMultipleDetails(query);

            for (int i = 0; i < DT_Head.Rows.Count; i++)
            {
                this.FindControl(DT_Head.Rows[i]["Menu_LI_ID"].ToString()).Visible = true;

                MenuID = DT_Head.Rows[i]["MenuID"].ToString();
                query = "Select Distinct Form_LI_ID from Admin_Company_Module_MenuForm_Rights ";
                query = query + " Where ModuleID='" + ModuleID + "' And MenuID='" + MenuID + "'";
                query = query + " And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";

                DT_Form = objdata.RptEmployeeMultipleDetails(query);
                for (int J = 0; J < DT_Form.Rows.Count; J++)
                {
                    this.FindControl(DT_Form.Rows[J]["Form_LI_ID"].ToString()).Visible = true;
                }
            }
        }
        catch (Exception ex)
        {

        }
    }

    private void NonAdmin_User_Rights_Check()
    {
        try
        {
            ALL_Menu_Header_Disable();
            ALL_Menu_Header_Forms_Disable();
            string ModuleID = "3";
            //string ModuleID = Encrypt("1").ToString();
            string MenuID = "";
            DataTable DT_Head = new DataTable();
            DataTable DT_Form = new DataTable();

            //Check with Header Menu
            string SSQL = "Select Distinct Menu_LI_ID,MenuID from Admin_User_Rights where ";
            SSQL = SSQL + "ModuleID = '" + ModuleID + "' And UserName='" + SessionUser + "'";
            SSQL = SSQL + " And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";

            DT_Head = objdata.RptEmployeeMultipleDetails(SSQL);

            for (int i = 0; i < DT_Head.Rows.Count; i++)
            {
                //this.FindControl(DT_Head.Rows[i]["Menu_LI_ID"].ToString()).Visible = true;

                this.FindControl(DT_Head.Rows[i]["Menu_LI_ID"].ToString()).Visible = true;

                MenuID = DT_Head.Rows[i]["MenuID"].ToString();
                SSQL = "Select Distinct Form_LI_ID from Admin_User_Rights where ";
                SSQL = SSQL + " ModuleID = '" + ModuleID + "' And MenuID='" + MenuID + "' And UserName='" + SessionUser + "'";
                SSQL = SSQL + " And ViewRights='1' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                DT_Form = objdata.RptEmployeeMultipleDetails(SSQL);
                for (int J = 0; J < DT_Form.Rows.Count; J++)
                {
                    this.FindControl(DT_Form.Rows[J]["Form_LI_ID"].ToString()).Visible = true;
                }
            }
            //this.FindControl("Rpt_AllCustomerBalance").Visible = false;
        }
        catch (Exception ex)
        {

        }
    }

    private void Admin_User_Form_Header_Rights_Check()
    {
        ALL_Menu_Header_Disable();
        ALL_Menu_Header_Forms_Disable();
        string ModuleID = "3";
        //string ModuleID = Encrypt("1").ToString();
        string MenuID = "";
        DataTable DT_Head = new DataTable();
        DataTable DT_Form = new DataTable();
        //Check with Header Menu
        string SSQL = "";
        // SSQL = "Select Distinct Menu_LI_ID,MenuID from [" + SessionRights + "]..Company_Module_MenuHead_Rights where ModuleID='" + ModuleID + "'";
        //SSQL = SSQL + " And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";

        SSQL = "Select Distinct MHRL.Menu_LI_ID,MHRL.MenuID from Admin_Company_Module_MenuHead_Rights MHRL ";
        SSQL = SSQL + "Inner join Admin_User_Rights MURL on MURL.Menu_LI_ID=MHRL.Menu_LI_ID  ";
        SSQL = SSQL + " And MURL.UserName='" + SessionUser + "' and MURL.ViewRights='1' ";
        SSQL = SSQL + " Where MHRL.ModuleID='" + ModuleID + "' And  MHRL.CompCode='" + SessionCcode + "' ";
        SSQL = SSQL + " And MHRL.LocCode='" + SessionLcode + "'";

        DT_Head = objdata.RptEmployeeMultipleDetails(SSQL);

        for (int i = 0; i < DT_Head.Rows.Count; i++)
        {
            this.FindControl(DT_Head.Rows[i]["Menu_LI_ID"].ToString()).Visible = true;

            MenuID = DT_Head.Rows[i]["MenuID"].ToString();
            SSQL = "Select Distinct Form_LI_ID from Admin_Company_Module_MenuForm_Rights Where ModuleID='" + ModuleID + "' ";
            SSQL = SSQL + " And MenuID='" + MenuID + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";

            DT_Form = objdata.RptEmployeeMultipleDetails(SSQL);
            for (int J = 0; J < DT_Form.Rows.Count; J++)
            {
                //Modify By Kavin 27_01_2020
                //string SSQL = "";
                DataTable DT_Form_View = new DataTable();

                SSQL = "select ViewRights from Admin_User_Rights where UserName='" + SessionUser + "' and ModuleID='" + ModuleID + "'";
                SSQL = SSQL + " And MenuID ='" + MenuID + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " And Form_LI_ID='" + DT_Form.Rows[J]["Form_LI_ID"].ToString() + "'";

                DT_Form_View = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_Form_View.Rows.Count > 0)
                {
                    if (DT_Form_View.Rows[0]["ViewRights"].ToString() == "1")
                    {
                        this.FindControl(DT_Form.Rows[J]["Form_LI_ID"].ToString()).Visible = true;
                    }
                }
            }
        }
        //this.FindControl("Rpt_AllCustomerBalance").Visible = false;
    }

    private void ALL_Menu_Header_Disable()
    {
        try
        {
            this.FindControl("Link_DashBoard").Visible = false;
            this.FindControl("Link_Admin_Master").Visible = false;
            this.FindControl("Menu_Head_HR_Master").Visible = false;
            this.FindControl("Menu_Head_HR_Bio_Metric").Visible = false;
            this.FindControl("Menu_Head_HR_Basic_Wages").Visible = false;
            this.FindControl("Menu_Head_HR_Employee_Profile").Visible = false;
            this.FindControl("Menu_Head_HR_Training").Visible = false;
            this.FindControl("Menu_Head_HR_Stationery").Visible = false;
            this.FindControl("Menu_Head_HR_Manual_Entry").Visible = false;
            this.FindControl("Menu_Head_LeaveApproval").Visible = false;
            this.FindControl("Menu_Head_OT").Visible = false;
            this.FindControl("Menu_E_Must_App").Visible = false;
            this.FindControl("Menu_Head_HR_Salary_Process").Visible = false;
            this.FindControl("Menu_Head_HR_Bonus_Process").Visible = false;
            this.FindControl("Menu_Head_HR_Reports_ALL").Visible = false;
            this.FindControl("Mnu_Head_Portal").Visible = false;
            this.FindControl("Mnu_Head_Recruitment").Visible = false;
            this.FindControl("Link_Emp_Dashboard").Visible = false;
            this.FindControl("Link_MyActivity").Visible = false;
            this.FindControl("Link_Leave_Management").Visible = false;
            this.FindControl("Link_Salary_Management").Visible = false;
            this.FindControl("Link_HR_Policies").Visible = false;
            this.FindControl("Link_HR_Letters").Visible = false;
            this.FindControl("Menu_Head_HR_Appraisal").Visible = false;

        }
        catch (Exception ex)
        {

        }
    }

    private void ALL_Menu_Header_Forms_Disable()
    {
        try
        {
            //DashBoard
            this.FindControl("Link_DashBoard").Visible = false;

            //Admin Master
            this.FindControl("Mnu_NewUser").Visible = false;
            this.FindControl("Mnu_Company").Visible = false;
            this.FindControl("Mnu_Location").Visible = false;
            this.FindControl("Mnu_UserRights").Visible = false;
            this.FindControl("Mnu_Company_Module_Rights").Visible = false;
            this.FindControl("Mnu_Company_Module_MenuHead_Rights").Visible = false;
            this.FindControl("Mnu_Module_Form_Rights").Visible = false;
            this.FindControl("Mnu_FinYear").Visible = false;
            this.FindControl("Mnu_NumberSetup").Visible = false;
            this.FindControl("Mnu_HR_Report_Rights").Visible = false;


            //HR All Menus False

            //HR Master
            this.FindControl("Menu_HR_Holiday_Mst").Visible = false;
            this.FindControl("Menu_HR_EL_Credit_Mst").Visible = false;
            this.FindControl("Menu_HR_CH_Credit_Mst").Visible = false;
            this.FindControl("Menu_HR_CH_Log").Visible = false;
            this.FindControl("Menu_HR_ELCL_Mst").Visible = false;
            this.FindControl("Menu_HR_Category_Mst").Visible = false;
            this.FindControl("Menu_HR_Arrear_Mst").Visible = false;
            this.FindControl("Menu_HR_Qualification_Mst").Visible = false;
            this.FindControl("Menu_HR_DeActiveDays_Mst").Visible = false;
            this.FindControl("Menu_HR_PF_ESI_Mst").Visible = false;
            this.FindControl("Menu_HR_Basic_Salary_Category_Mst").Visible = false;
            this.FindControl("Menu_HR_Bonus_Category_Mst").Visible = false;
            this.FindControl("Menu_HR_Reporting_Person_Mst").Visible = false;
            this.FindControl("Menu_HR_Leader_Mst").Visible = false;
            this.FindControl("Menu_HR_Policies").Visible = false;
            this.FindControl("Menu_HR_Promotion_Letter").Visible = false;
            this.FindControl("Menu_HR_ShiftAllowance").Visible = false;
            this.FindControl("Menu_HR_LeaveMaster").Visible = false;
            this.FindControl("Menu_HR_Agentmaster").Visible = false;
            this.FindControl("Menu_HR_AutoMailmaster").Visible = false;
            this.FindControl("Menu_HR_Lockmaster").Visible = false;
            this.FindControl("Menu_HR_FixedStrength").Visible = false;
            this.FindControl("Menu_HR_Leave_Allocation").Visible = false;
            this.FindControl("Menu_HR_Classified_Change").Visible = false;


            //HR_BioMetric Download_Mst
            this.FindControl("Menu_HR_BioMetricDownload_Mst").Visible = false;


            //Basic Wages
            this.FindControl("Menu_HR_SalaryUpdate_Trans").Visible = false;
            this.FindControl("Menu_HR_SalaryApprove_Trans").Visible = false;
            this.FindControl("Menu_HR_SalaryCorrection_Trans").Visible = false;
            this.FindControl("Menu_HR_SalaryApprove_List_Trans").Visible = false;

            //Menu_Head_HR_Employee_Profile
            this.FindControl("Menu_HR_Employee_Profile").Visible = false;
            this.FindControl("Menu_HR_Employee_Approval").Visible = false;
            this.FindControl("Menu_HR_Employee_Approval_List").Visible = false;
            this.FindControl("Menu_HR_Employee_Confirm_Details").Visible = false;
            this.FindControl("Menu_HR_Employee_Assets").Visible = false;
            this.FindControl("Menu_HR_Employee_Training").Visible = false;
            this.FindControl("Menu_HR_Employee_Eit_Formalities").Visible = false;
            this.FindControl("Menu_HR_Employee_Relieving_Details").Visible = false;
            this.FindControl("Menu_HR_Employee_Expenses_Details").Visible = false;
            this.FindControl("Menu_HR_Employee_Appointment").Visible = false;
            this.FindControl("Menu_HR_Employee_History").Visible = false;
            this.FindControl("Menu_HR_Employee_Modification").Visible = false;
            this.FindControl("Menu_HR_Employee_Mod_Approval").Visible = false;

            //HR Training

            this.FindControl("Menu_HR_Training_Details").Visible = false;
            this.FindControl("Menu_HR_Training_History").Visible = false;

            //HR Stationery

            this.FindControl("Menu_HR_Stationery_Issue").Visible = false;

            //Manual Entry
            this.FindControl("Menu_HR_Manual_Entry").Visible = false;
            this.FindControl("Menu_HR_Manual_Entry_With_Approval").Visible = false;
            this.FindControl("Menu_HR_Manual_OT_Bulk_Upload").Visible = false;
            this.FindControl("Menu_HR_Weekoff_Upload").Visible = false;
            this.FindControl("Menu_HR_Extra_Hours_Upload").Visible = false;
            this.FindControl("Menu_HR_Manual_Delete").Visible = false;
            this.FindControl("Menu_HR_Manual_Employee_Memo").Visible = false;
            this.FindControl("Menu_HR_Manual_Employee_Memo_Approval").Visible = false;
            this.FindControl("Menu_HR_Manual_Employee_Memo_Reports").Visible = false;
            this.FindControl("Menu_HR_Advance_Issue_Entry").Visible = false;
            this.FindControl("Menu_HR_Advance_Issue_Approval").Visible = false;
            this.FindControl("Menu_HR_Advance_RePayment_Entry").Visible = false;
            this.FindControl("Rpt_HR_Advance_Report").Visible = false;
            this.FindControl("Menu_HR_Supervisor_OT_Entry").Visible = false;

            //HR Approval

            this.FindControl("Menu_LeaveApproval").Visible = false;
            this.FindControl("Menu_HeadLeaveApproval").Visible = false;
            this.FindControl("Menu_LeaveFinalApproval").Visible = false;
            this.FindControl("Menu_LeaveApprovalUpdate").Visible = false;
            this.FindControl("Menu_ManualAttnApproval").Visible = false;
            this.FindControl("Menu_LeaveAfterFinalApproval").Visible = false;
            this.FindControl("Menu_ExtraHourApproval").Visible = false;

            //OT

            this.FindControl("Menu_ManualOT").Visible = false;
            this.FindControl("Menu_OTHeadApproval").Visible = false;
            this.FindControl("Menu_ManualOTApproval").Visible = false;
            this.FindControl("Menu_Emp_ManualAttnApproval2").Visible = false;
            this.FindControl("Menu_Emp_OT_IF").Visible = false;

            //E-Muster Approval
            this.FindControl("Mnu_EMas_App").Visible = false;

            //Salary Process
            this.FindControl("Menu_HR_Allowance_Deduction").Visible = false;
            this.FindControl("Menu_HR_EPay_Transfer").Visible = false;
            this.FindControl("Menu_HR_Attendance_Upload_Process").Visible = false;
            this.FindControl("Menu_HR_Salary_Calculation_Process").Visible = false;

            //Bonus Process
            this.FindControl("Menu_HR_Bonus_Calculation_Process").Visible = false;


            //HR Reports
            this.FindControl("Rpt_HR_Atten_BioMetric_Report").Visible = false;
            this.FindControl("Rpt_HR_Employee_Details_Report").Visible = false;
            this.FindControl("Rpt_HR_Employee_Training_History_Report").Visible = false;
            this.FindControl("Rpt_HR_Stationery_Issue").Visible = false;
            this.FindControl("Rpt_HR_Salary_History_Report").Visible = false;
            this.FindControl("Rpt_HR_Attendance_Report").Visible = false;
            this.FindControl("Rpt_HR_Attendance_View").Visible = false;
            this.FindControl("Rpt_HR_Single_Eml_Leave_Balance_View").Visible = false;
            this.FindControl("Rpt_HR_PF_And_ESI_Report").Visible = false;
            this.FindControl("Rpt_HR_Payslip_Report").Visible = false;
            this.FindControl("Rpt_HR_Payslip_Mail_Report").Visible = false;
            this.FindControl("Rpt_HR_Report_To_Report").Visible = false;
            this.FindControl("Rpt_HR_Canteen_Report").Visible = false;
            this.FindControl("Rpt_HR_PT_Report").Visible = false;
            this.FindControl("Rpt_HR_Punch_Report").Visible = false;


            //HR Portal

            this.FindControl("Mnu_EmpPortal").Visible = false;

            //HR Recruitment
            this.FindControl("Mnu_Vacancy").Visible = false;
            this.FindControl("Mnu_Candidate").Visible = false;

            //HR Dashboard
            this.FindControl("Mnu_Employee_Dashboard").Visible = false;
            this.FindControl("Mnu_Team_Employee_Dashboard").Visible = false;

            //HR Time Management
            //this.FindControl("Mnu_MyAttendance").Visible = false;
            //this.FindControl("Mnu_Team_Attendance_Det").Visible = false;
            //this.FindControl("Mnu_Team_Total_Attn").Visible = false;
            //this.FindControl("Mnu_Emp_Manual").Visible = false;
            //this.FindControl("Mnu_Emp_Manual_App").Visible = false;

            //HR Leave Management

            //this.FindControl("Mnu_MyActivity").Visible = false;
            //this.FindControl("Mnu_Emp_EL_CL").Visible = false;
            //this.FindControl("Mnu_Emp_LeaveApproval").Visible = false;
            //this.FindControl("Mnu_Emp_LeaveSecondApproval").Visible = false;
            //this.FindControl("Mnu_Emp_OTApproval").Visible = false;
            //this.FindControl("Mnu_Emp_OTSecondApproval").Visible = false;
            //this.FindControl("Menu_CHconvert").Visible = false;
            //this.FindControl("leaveUpdation").Visible = false;


            //HR Salary Management
            this.FindControl("Mnu_MyPayslip").Visible = false;

            //HR Policies
            //this.FindControl("Mnu_HR_Policies_View_Leave").Visible = false;
            //this.FindControl("Mnu_HR_Policies_View_Travel").Visible = false;

            //HR Letters
            this.FindControl("Mnu_HR_Promotion_Letter").Visible = false;

            //Annual Appraisal
            this.FindControl("Mnu_Emp_Appraisel").Visible = false;
            this.FindControl("Mnu_Labour_Appraisel").Visible = false;
            this.FindControl("Mnu_Appraisel_First").Visible = false;
            this.FindControl("Mnu_Appraisel_Second").Visible = false;
            this.FindControl("Mnu_Appraisel_Final").Visible = false;
        }
        catch (Exception ex)
        {

        }
    }

    protected void btnSignOut_Click(object sender, EventArgs e)
    {
        try
        {
            SSQL = "";
            SSQL = "Update Login set isLoggedIN='FALSE' where UserID='" + Session["UserID"].ToString() + "' and ";
            SSQL = SSQL + " Ccode ='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";

            objdata.RptEmployeeMultipleDetails(SSQL);
            Response.Redirect(@"/Default.aspx");
        }
        catch (Exception ex)
        {

        }
    }
}
