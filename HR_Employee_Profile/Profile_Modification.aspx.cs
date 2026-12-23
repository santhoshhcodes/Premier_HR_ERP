using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using Altius.BusinessAccessLayer.BALDataAccess;

public partial class HR_BasicWages_SalaryUpdate : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();
    TransactionNoGenerate CommonClass_Function = new TransactionNoGenerate();
    string SessionCcode;
    string SessionLcode;
    string SessionUserID;
    string SessionUserName;
    string SessionRights;
    string SSQL = "";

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
            Page.Title = "PREMIER :: Profile Modification";
            //HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Link_Admin_Master"));
            //li.Attributes.Add("class", "droplink active open");
            Initial_Data_Referesh();

            Load_Department_Group();
            Load_Department();
            Load_Data_WorkArea();
            Load_Data_ALWCate();
            Load_SubSection();
            Load_WagesType();
            Load_Data_EmpDet();
            Load_ReportingPerson1();
            Load_Griddata();
        }
        Load_Data();
    }

    private void Initial_Data_Referesh()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add(new DataColumn("EmpNo", typeof(string)));
        dt.Columns.Add(new DataColumn("EmpName", typeof(string)));
        dt.Columns.Add(new DataColumn("DOB", typeof(string)));
        dt.Columns.Add(new DataColumn("DOJ", typeof(string)));
        dt.Columns.Add(new DataColumn("DeptName", typeof(string)));
        dt.Columns.Add(new DataColumn("Designation", typeof(string)));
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

    protected void GridApproveEnquiryClick(object sender, CommandEventArgs e)
    {
    }
    protected void GridCancelEnquiryClick(object sender, CommandEventArgs e)
    {
        DataTable DT = new DataTable();

        string MachineID = e.CommandName.ToString();
        string ExstCode = e.CommandArgument.ToString();
        //string[] Existing = ExstCode.Split(',');
        //string ExisitingCode = Existing[1].ToString();

        SSQL = "Select * from Profile_Modification where Ccode='" + SessionCcode + "'";
        SSQL = SSQL + " and Lcode='" + SessionLcode + "' and Status='0' and EmpNo='" + MachineID + "' and Trans_ID='" + ExstCode + "'";

        DT = objdata.RptEmployeeMultipleDetails(SSQL);

        if (DT.Rows.Count != 0)
        {
            SSQL = "Delete from Profile_Modification where Ccode='" + SessionCcode + "'";
            SSQL = SSQL + " and Lcode='" + SessionLcode + "' and Status='0' and EmpNo='" + MachineID + "' and Trans_ID='" + ExstCode + "'";
            objdata.RptEmployeeMultipleDetails(SSQL);

            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Profile Modification Details Deleted Successfully.!');", true);
            ddlWages_SelectedIndexChanged(sender, e);
            Load_Griddata();
        }
    }

    private void Load_Data_EmpDet()
    {
        try
        {
            string query = "";
            DataTable DT = new DataTable();

            txtMachineID.Items.Clear();

            query = "Select ExistingCode,(ExistingCode+' -> '+FirstName) as Emp from Employee_Mst where CompCode='" + SessionCcode + "' ";
            query = query + " And LocCode='" + SessionLcode + "' And IsActive='Yes'";

            DT = objdata.RptEmployeeMultipleDetails(query);

            txtMachineID.DataSource = DT;

            DataRow dr = DT.NewRow();
            dr["ExistingCode"] = "-Select-";
            dr["Emp"] = "-Select-";
            DT.Rows.InsertAt(dr, 0);
            txtMachineID.DataTextField = "Emp";
            txtMachineID.DataValueField = "ExistingCode";
            txtMachineID.DataBind();
        }
        catch (Exception ex)
        {

        }
    }
    protected void txtMachineID_SelectedIndexChanged(object sender, EventArgs e)
    {
        string query;
        DataTable DT = new DataTable();

        query = "Select * from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        query = query + " And ExistingCode='" + txtMachineID.SelectedValue + "'";
        DT = objdata.RptEmployeeMultipleDetails(query);

        if (DT.Rows.Count != 0)
        {
            txtTokenNo.Text = DT.Rows[0]["ExistingCode"].ToString();
            txtEmpName.Text = DT.Rows[0]["FirstName"].ToString();

            ddlCategory.SelectedValue = DT.Rows[0]["CatName"].ToString();
            ddlSubCategory.SelectedValue = DT.Rows[0]["Wages"].ToString();
            ddlShift.SelectedValue = DT.Rows[0]["ShiftType"].ToString();
            ddlDeptName.SelectedValue = DT.Rows[0]["DeptGrp"].ToString();
            ddlDeptName_SelectedIndexChanged(sender, e);
            ddlSubDeptName.SelectedValue = DT.Rows[0]["DeptName"].ToString();
            ddlSubDeptName_SelectedIndexChanged(sender, e);
            ddlWorkArea.SelectedValue = DT.Rows[0]["WorkArea"].ToString();
            ddlSubDivision.SelectedValue = DT.Rows[0]["SubSection_Name"].ToString();


            txtEmpMobileNo.Text = DT.Rows[0]["EmployeeMobile"].ToString();
            txtPFNo.Text = DT.Rows[0]["PFNo"].ToString();
            txtESINo.Text = DT.Rows[0]["ESINo"].ToString();
            ddlOTEligible.SelectedValue = DT.Rows[0]["OTEligible"].ToString();
            ddlHolidayEligible.SelectedValue = DT.Rows[0]["HolidayEligible"].ToString();
            txtUAN.Text = DT.Rows[0]["UAN"].ToString();
            ddlWeekOff.SelectedValue = DT.Rows[0]["WeekOff"].ToString();
            ddlALWCate.SelectedValue = DT.Rows[0]["ALWCategory"].ToString();
            ddlWorkType.SelectedValue = DT.Rows[0]["WorkingType"].ToString();
            txtConfirmation_Date.Text = DT.Rows[0]["Confirmation_Date"].ToString();
            ddlRptingPersonID1.SelectedValue = DT.Rows[0]["Report_Person_ID"].ToString();
            lblRptingPerson1.Text = DT.Rows[0]["Report_Person_Name"].ToString();
            //txtOLD_Allowance.Text = DT.Rows[0]["Alllowance2"].ToString();

        }
        else
        {
            ddlCategory.SelectedItem.Text = DT.Rows[0]["DeptName"].ToString();
            ddlSubCategory.SelectedItem.Text = DT.Rows[0]["DeptName"].ToString();
            ddlShift.SelectedItem.Text = DT.Rows[0]["DeptName"].ToString();
            ddlDeptName.SelectedItem.Text = DT.Rows[0]["DeptName"].ToString();
            ddlSubDeptName.SelectedItem.Text = DT.Rows[0]["DeptName"].ToString();
            ddlWorkArea.SelectedItem.Text = DT.Rows[0]["DeptName"].ToString();
            ddlSubDivision.SelectedItem.Text = DT.Rows[0]["DeptName"].ToString();


            txtEmpMobileNo.Text = Convert.ToDateTime(DT.Rows[0]["BirthDate"]).ToString("dd/MM/yyyy");
            txtPFNo.Text = Convert.ToDateTime(DT.Rows[0]["DOJ"]).ToString("dd/MM/yyyy");
            txtESINo.Text = DT.Rows[0]["Designation"].ToString();
            ddlOTEligible.SelectedItem.Text = DT.Rows[0]["DeptName"].ToString();
            ddlHolidayEligible.SelectedItem.Text = DT.Rows[0]["DeptName"].ToString();
            txtUAN.Text = DT.Rows[0]["DeptName"].ToString();
            ddlWeekOff.SelectedItem.Text = DT.Rows[0]["DeptName"].ToString();
            ddlALWCate.SelectedItem.Text = DT.Rows[0]["DeptName"].ToString();
            ddlWorkType.SelectedItem.Text = DT.Rows[0]["DeptName"].ToString();
            txtConfirmation_Date.Text = DT.Rows[0]["DeptName"].ToString();
            ddlRptingPersonID1.SelectedItem.Text = DT.Rows[0]["DeptName"].ToString();
            lblRptingPerson1.Text = DT.Rows[0]["DeptName"].ToString();
        }
        //Get_Current_Salary();
    }

    protected void ddlWages_SelectedIndexChanged(object sender, EventArgs e)
    {
        Load_Data_EmpDet();

        bool ErrFlag = false;
        DataTable DT = new DataTable();
        string Salary_Type = "";
        string Approve_Status = "";
    }

    private void Load_Griddata()
    {

        DataTable Sal_Ds = new DataTable();

        SSQL = "Select Trans_ID,EmpNo,EmpName,DOB,DOJ,Department,Designation,";
        SSQL = SSQL + "Case when Status='0' then 'Pending' else 'Approved' End Status ";
        SSQL = SSQL + " from Profile_Modification where Ccode='" + SessionCcode + "'";
        SSQL = SSQL + " and Lcode='" + SessionLcode + "'";

        Sal_Ds = objdata.RptEmployeeMultipleDetails(SSQL);

        Repeater1.DataSource = Sal_Ds;
        Repeater1.DataBind();
        ViewState["ItemTable"] = Sal_Ds;
    }
    private void Clear_All_Field()
    {
        ddlSubCategory.SelectedValue = "-Select-";
        txtMachineID.SelectedValue = "-Select-";
        txtEmpName.Text = "";
        txtTokenNo.Text = "";
        ddlCategory.SelectedIndex = 0;
        ddlSubCategory.SelectedIndex = 0;
        ddlShift.SelectedIndex = 0;
        ddlDeptName.SelectedIndex = 0;
        ddlSubDeptName.SelectedIndex = 0;
        ddlWorkArea.SelectedIndex = 0;
        ddlSubDivision.SelectedIndex = 0;


        txtEmpMobileNo.Text = "";
        txtPFNo.Text = "";
        txtESINo.Text = "";
        ddlOTEligible.SelectedIndex = 0;
        ddlHolidayEligible.SelectedIndex = 0;
        txtUAN.Text = "";
        ddlWeekOff.SelectedIndex = 0;
        ddlALWCate.SelectedIndex = 0;
        ddlWorkType.SelectedIndex = 0;
        txtConfirmation_Date.Text = "";
        ddlRptingPersonID1.SelectedIndex = 0;
        lblRptingPerson1.Text = "";
    }

    protected void btnSave_Old_Click(object sender, EventArgs e)
    {
        try
        {
            bool EErrFlag = false;
            bool RRights_Check = false;

            RRights_Check = CommonClass_Function.AddRights_Check(SessionCcode, SessionLcode, SessionUserID, "6", "3", "Employee_Modifiation");

            if (RRights_Check == false)
            {
                EErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Save...');", true);
            }
            if (!EErrFlag)
            {
                bool ErrFlag = false;
                DataTable Base_DS = new DataTable();
                DataTable mDataSet = new DataTable();

                if (!ErrFlag)
                {

                    //string Salary_Type = "";

                    //SSQL = "Insert Into Profile_Modification(Ccode,Lcode,Category,EmpNo,EmpName,DOB,DOJ,Department,Designation,Status,Date)";
                    //SSQL = SSQL + " Values('" + SessionCcode + "','" + SessionLcode + "','" + ddlWages.SelectedValue + "','" + txtMachineID.SelectedValue + "'";
                    //SSQL = SSQL + ",'" + txtEmpName.Text + "','" + txtdob.Text + "','" + txtDOJ.Text + "','" + txtDepartment.SelectedItem.Text + "','" + txtDesgn.SelectedValue + "','0','" + txtEff.Text + "')";
                    //objdata.RptEmployeeMultipleDetails(SSQL);

                    //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('This Employee Profile Added Successfully..');", true);

                    ////Clear_All_Field();
                    //txtMachineID.SelectedValue = "-Select-";
                    //txtEmpName.Text = "";
                    //txtTokenNo.Text = "";
                    //txtDepartment.SelectedValue = "-Select-";
                    //txtDesgn.SelectedIndex = 0;
                    //txtDOJ.Text = "";
                    //ddlWages_SelectedIndexChanged(sender, e);
                    //Load_Griddata();
                }

            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        Clear_All_Field();
        ddlWages_SelectedIndexChanged(sender, e);
        Load_Griddata();
    }

    protected void txtTokenNo_TextChanged(object sender, EventArgs e)
    {
        string query;
        DataTable DT = new DataTable();

        query = "Select * from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        query = query + " And IsActive='Yes' And Wages='" + ddlSubCategory.SelectedItem.Text + "' And ExistingCode='" + txtTokenNo.Text + "'";
        DT = objdata.RptEmployeeMultipleDetails(query);

        if (DT.Rows.Count != 0)
        {
            txtMachineID.SelectedValue = DT.Rows[0]["EmpNo"].ToString();
            txtEmpName.Text = DT.Rows[0]["FirstName"].ToString();
            //txtDepartment.Text = DT.Rows[0]["DeptName"].ToString();
            //txtDOJ.Text = Convert.ToDateTime(DT.Rows[0]["DOJ"]).ToString("dd/MM/yyyy");
            //txtdob.Text = Convert.ToDateTime(DT.Rows[0]["BirthDate"]).ToString("dd/MM/yyyy");
            //txtDesgn.Text = DT.Rows[0]["Designation"].ToString();

        }
        else
        {
            txtMachineID.SelectedValue = "-Select-";
            txtEmpName.Text = "";
            //txtDepartment.SelectedIndex = 0;
            //txtDOJ.Text = "";
            //txtdob.Text = "";
            //txtDesgn.SelectedIndex = 0;
            //txtTokenNo.Text = "";
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Token No not Data found.!');", true);
        }
    }

    protected void Repeater1_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            RepeaterItem Item = e.Item;

            Label lblStatus = Item.FindControl("lblStatus") as Label;

            if (lblStatus.Text == "Successfully")
            {
                lblStatus.BackColor = Color.Green;
                lblStatus.ForeColor = Color.White;

            }
            else if (lblStatus.Text == "Pending")
            {
                lblStatus.BackColor = Color.Red;
                lblStatus.ForeColor = Color.White;

            }
            else
            {
                lblStatus.BackColor = Color.Green;
                lblStatus.ForeColor = Color.White;
            }
        }
    }

    protected void btnReport_Click(object sender, EventArgs e)
    {
        bool ErrFlag = false;
        string SSQL = "";
        DataGrid grid = new DataGrid();
        DataTable DT = new DataTable();

        if (ddlSubCategory.SelectedItem.Text == "-Select-")
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select Wages Type.!');", true);
            ErrFlag = true;
        }
        if (!ErrFlag)
        {
            SSQL = "Select EmpNo,EmpName,DOB,DOJ,Department,Designation,Date from Profile_Modification where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and Status='1'";
            SSQL = SSQL + " and Category='" + ddlSubCategory.SelectedItem.Text + "'";
            DT = objdata.RptEmployeeMultipleDetails(SSQL);
            if (DT.Rows.Count > 0)
            {
                grid.DataSource = DT;
                grid.DataBind();
                string attachment = "attachment;filename=MODIFICATION_REPORT.xls";
                Response.ClearContent();
                Response.AddHeader("content-disposition", attachment);
                Response.ContentType = "application/ms-excel";
                grid.HeaderStyle.Font.Bold = true;
                System.IO.StringWriter stw = new System.IO.StringWriter();
                HtmlTextWriter htextw = new HtmlTextWriter(stw);
                grid.RenderControl(htextw);
                Response.Write("<table>");

                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='7'>");
                Response.Write("<a style=\"font-weight:bold\">Profile Modification -" + Session["Lcode"].ToString() + "-" + ddlSubCategory.SelectedItem.Text + "</a>");

                Response.Write("</td>");
                Response.Write("</tr>");

                Response.Write("</table>");
                Response.Write(stw.ToString());
                Response.End();
                Response.Clear();
            }
            else
            {

            }

        }
    }

    private void Load_Data_ALWCate()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();

        ddlALWCate.Items.Clear();

        query = "Select Category from Mst_ALWLeave_Cate where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
        query = query + " And Status!='Delete'";

        dtdsupp = objdata.RptEmployeeMultipleDetails(query);

        ddlALWCate.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();

        dr["Category"] = "-Select-";

        dtdsupp.Rows.InsertAt(dr, 0);

        ddlALWCate.DataTextField = "Category";
        ddlALWCate.DataValueField = "Category";
        ddlALWCate.DataBind();
    }

    private void Load_Department_Group()
    {
        try
        {
            string SSQL = "";
            DataTable dtdsupp = new DataTable();
            ddlDeptName.Items.Clear();

            SSQL = "Select * from Mst_DepartmentGroup where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "'";
            SSQL = SSQL + " And Status<>'Delete' ";

            dtdsupp = objdata.RptEmployeeMultipleDetails(SSQL);

            ddlDeptName.DataSource = dtdsupp;
            DataRow dr = dtdsupp.NewRow();

            dr["DeptGrpName"] = "-Select-";
            dtdsupp.Rows.InsertAt(dr, 0);
            ddlDeptName.DataTextField = "DeptGrpName";
            ddlDeptName.DataValueField = "DeptGrpName";
            ddlDeptName.DataBind();
        }
        catch (Exception ex)
        {

        }
    }

    private void Load_Department()
    {
        try
        {
            string query = "";
            DataTable dtdsupp = new DataTable();
            ddlSubDeptName.Items.Clear();
            query = "Select * from Department_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
            query = query + " And DeptGrpName='" + ddlDeptName.SelectedValue + "'";

            dtdsupp = objdata.RptEmployeeMultipleDetails(query);
            ddlSubDeptName.DataSource = dtdsupp;
            DataRow dr = dtdsupp.NewRow();

            dr["DeptName"] = "-Select-";
            dtdsupp.Rows.InsertAt(dr, 0);
            ddlSubDeptName.DataTextField = "DeptName";
            ddlSubDeptName.DataValueField = "DeptName";
            ddlSubDeptName.DataBind();
        }
        catch (Exception ex)
        {

        }
    }


    private void Load_Data_WorkArea()
    {
        try
        {
            DataTable DT = new DataTable();
            SSQL = "";

            SSQL = "Select WorkArea from Web_Work_Area_Mst where Ccode='" + SessionCcode + "' ";
            SSQL = SSQL + " and Lcode='" + SessionLcode + "' And Department='" + ddlSubDeptName.SelectedValue + "'";

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            ddlWorkArea.DataSource = DT;

            DataRow dr = DT.NewRow();

            dr["WorkArea"] = "-Select-";

            DT.Rows.InsertAt(dr, 0);

            ddlWorkArea.DataTextField = "WorkArea";
            ddlWorkArea.DataValueField = "WorkArea";
            ddlWorkArea.DataBind();

        }
        catch (Exception ex)
        {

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

    protected void ddlRptingPersonID1_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataTable DT_Check = new DataTable();
        SSQL = "Select * from Employee_Mst where CompCode='" + SessionCcode + "' ";
        //And LocCode='" + SessionLcode + "'";
        SSQL = SSQL + " And EmpNo='" + ddlRptingPersonID1.SelectedValue + "'";
        DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);

        if (DT_Check.Rows.Count != 0)
        {

            lblRptingPerson1.Text = DT_Check.Rows[0]["FirstName"].ToString();

        }
    }

    private void Load_WagesType()
    {
        try
        {
            string query = "";
            DataTable dtdsupp = new DataTable();
            ddlSubCategory.Items.Clear();
            query = "Select * from MstEmployeeType where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "'";
            dtdsupp = objdata.RptEmployeeMultipleDetails(query);
            ddlSubCategory.DataSource = dtdsupp;
            DataRow dr = dtdsupp.NewRow();
            dr["EmpType"] = "-Select-";
            dr["EmpType"] = "-Select-";
            dtdsupp.Rows.InsertAt(dr, 0);
            ddlSubCategory.DataTextField = "EmpType";
            ddlSubCategory.DataValueField = "EmpType";
            ddlSubCategory.DataBind();
        }
        catch (Exception ex)
        {

        }
    }

    protected void ddlDeptName_SelectedIndexChanged(object sender, EventArgs e)
    {
        Load_Department();
    }

    protected void ddlSubDeptName_SelectedIndexChanged(object sender, EventArgs e)
    {
        //Load_Designation();
        Load_Data_WorkArea();
    }

    private void Load_SubSection()
    {
        try
        {
            SSQL = "";
            SSQL = "Select * from MstSubSection where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
            ddlSubDivision.DataSource = objdata.RptEmployeeMultipleDetails(SSQL);
            ddlSubDivision.DataTextField = "SubSection";
            ddlSubDivision.DataValueField = "SubSection";
            ddlSubDivision.DataBind();
            ddlSubDivision.Items.Insert(0, new ListItem("-Select-", "-Select-", true));
        }
        catch (Exception ex)
        {

        }
    }

    private void Load_ReportingPerson1()
    {
        try
        {
            SSQL = "Select distinct ExistingCode as TokenNo from Employee_mst where IsActive='Yes' and CatName <>'WORKER' ";
            SSQL = SSQL + " And Compcode='" + SessionCcode + "'";
            ddlRptingPersonID1.DataSource = objdata.RptEmployeeMultipleDetails(SSQL);
            ddlRptingPersonID1.DataTextField = "TokenNo";
            ddlRptingPersonID1.DataValueField = "TokenNo";
            ddlRptingPersonID1.DataBind();
            ddlRptingPersonID1.Items.Insert(0, new ListItem("-Select-", "-Select-", true));
        }
        catch (Exception ex)
        {

        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            bool EErrFlag = false;
            bool RRights_Check = false;

            RRights_Check = CommonClass_Function.AddRights_Check(SessionCcode, SessionLcode, SessionUserID, "6", "3", "Employee_Modifiation");

            RRights_Check = true;

            if (RRights_Check == false)
            {
                EErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Save...');", true);
            }
            if (!EErrFlag)
            {
                bool ErrFlag = false;
                DataTable Base_DS = new DataTable();
                DataTable mDataSet = new DataTable();

                if (!ErrFlag)
                {
                    SSQL = " Update Employee_Mst Set FirstName='" + txtEmpName.Text + "',CatName='" + ddlCategory.SelectedValue + "',";
                    SSQL = SSQL + " Wages ='" + ddlSubCategory.SelectedValue + "',ShiftType='" + ddlShift.SelectedValue + "',";
                    SSQL = SSQL + " DeptGrp='" + ddlDeptName.SelectedValue + "',DeptName='" + ddlSubDeptName.SelectedValue + "',";
                    SSQL = SSQL + " WorkArea='" + ddlWorkArea.SelectedValue + "',SubSection_Name='" + ddlSubDivision.SelectedValue + "',";
                    SSQL = SSQL + " EmployeeMobile='" + txtEmpMobileNo.Text + "',PFNo='" + txtPFNo.Text + "',ESINo='" + txtESINo.Text + "',";
                    SSQL = SSQL + " OTEligible='" + ddlOTEligible.SelectedValue + "',HolidayEligible='" + ddlHolidayEligible.SelectedValue + "',";
                    SSQL = SSQL + " UAN='" + txtUAN.Text + "',WeekOff='" + ddlWeekOff.SelectedValue + "',ALWCategory='" + ddlALWCate.SelectedValue + "',";
                    SSQL = SSQL + " WorkingType='" + ddlWorkType.SelectedValue + "',Confirmation_Date='" + txtConfirmation_Date.Text + "',";
                    SSQL = SSQL + " Report_Person_ID ='" + ddlRptingPersonID1.SelectedValue + "',Report_Person_Name='" + lblRptingPerson1.Text + "'";
                    SSQL = SSQL + " Where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and ExistingCode='" + txtTokenNo.Text + "'";

                    objdata.RptEmployeeMultipleDetails(SSQL);
                }
            }
        }
        catch (Exception ex)
        {

        }
    }
}
