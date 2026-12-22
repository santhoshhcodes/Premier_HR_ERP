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

public partial class HR_Master_MstDeptartment : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();
    TransactionNoGenerate CommonClass_Function = new TransactionNoGenerate();
    string SessionCcode;
    string SessionLcode;
    string SessionUserID;
    string SessionUserName;
    string SessionRights;
    string SSQL = "";
    string SessionTransNo = "";

    string SessionSubDeptTransNo = "";
    System.Web.UI.WebControls.DataGrid grid = new System.Web.UI.WebControls.DataGrid();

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
            Page.Title = "PREMIER :: Master";
            HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Menu_Head_HR_Master"));
            li.Attributes.Add("class", "droplink active open");

            Load_Data_DeptGrp();
            Load_Department();
            Load_Data_SubDeptName();
            Load_Data_PositionName();
        }

        Load_Data_Department_Group();

        Load_Data_Dept();
        Load_Data_Category();
        Load_Data_Grid_PositionName();
        Load_Data_PositionId();

        Load_Data_WagesType();
        Load_Data_Division();
        Load_Data_Taluk();
        Load_Data_District();
        Load_Data_State();
        Load_Data_Level();
        Load_SubSection();
        Load_Grade();
        Load_Policy();
        Load_Training();
        Load_Reason();
        Load_Data_ALWCategory();
    }

    private void Load_Data_Category()
    {
        try
        {
            string previousValue = ddlCategory.SelectedValue; // capture what the user picked, before rebinding wipes it

            string SSQL = "";
            DataTable DT = new DataTable();
            ddlCategory.Items.Clear();

            //SSQL = "Select Distinct CateName from MstLocationCategory ";
            //SSQL = SSQL + " Where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";

            SSQL = "Select Category as CateName from Mst_ALWLeave_Cate where CompCode='" + SessionCcode + "' ANd LocCode='" + SessionLcode + "'";

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            ddlCategory.DataSource = DT;
            DataRow dr = DT.NewRow();

            dr["CateName"] = "-Select-";
            DT.Rows.InsertAt(dr, 0);

            ddlCategory.DataTextField = "CateName";
            ddlCategory.DataValueField = "CateName";
            ddlCategory.DataBind();

            // restore the user's selection if it still exists in the reloaded list
            if (ddlCategory.Items.FindByValue(previousValue) != null)
            {
                ddlCategory.SelectedValue = previousValue;
            }
        }
        catch (Exception ex)
        {

        }
    }
    private void Load_Data_PositionName()
    {
        try
        {
            DataTable DT = new DataTable();
            SSQL = "";

            SSQL = "Select WorkArea[PositionName] from Web_Work_Area_Mst where Ccode='" + SessionCcode + "' ";
            SSQL = SSQL + " and Lcode='" + SessionLcode + "' and Department='" + ddlJCSubDeptName.SelectedItem.Text + "'";

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            ddlJCPositionName.DataSource = DT;

            DataRow dr = DT.NewRow();

            dr["PositionName"] = "-Select-";

            DT.Rows.InsertAt(dr, 0);

            ddlJCPositionName.DataTextField = "PositionName";
            ddlJCPositionName.DataValueField = "PositionName";
            ddlJCPositionName.DataBind();
        }
        catch (Exception ex)
        {

        }
    }

    protected void ddlJCSubDeptName_SelectedIndexChanged(object sender, EventArgs e)
    {
        Load_Data_PositionName();
    }

    private void Load_Data_SubDeptName()
    {
        try
        {
            DataTable DT = new DataTable();
            SSQL = "";

            SSQL = "Select DeptName[SubDeptName] from Department_Mst where CompCode='" + SessionCcode + "' ";
            SSQL = SSQL + " and LocCode='" + SessionLcode + "'";

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            ddlJCSubDeptName.DataSource = DT;

            DataRow dr = DT.NewRow();

            dr["SubDeptName"] = "-Select-";

            DT.Rows.InsertAt(dr, 0);

            ddlJCSubDeptName.DataTextField = "SubDeptName";
            ddlJCSubDeptName.DataValueField = "SubDeptName";
            ddlJCSubDeptName.DataBind();
        }
        catch (Exception ex)
        {

        }
    }

    private void Load_Data_DeptGrp()
    {
        try
        {
            DataTable DT = new DataTable();
            SSQL = "";

            SSQL = "Select DeptGrpCode,DeptGrpName from Mst_DepartmentGroup where Ccode='" + SessionCcode + "' ";
            SSQL = SSQL + " and Lcode='" + SessionLcode + "'";

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            ddlDeptGrpName.DataSource = DT;

            DataRow dr = DT.NewRow();

            dr["DeptGrpName"] = "-Select-";

            DT.Rows.InsertAt(dr, 0);

            ddlDeptGrpName.DataTextField = "DeptGrpName";
            ddlDeptGrpName.DataValueField = "DeptGrpName";
            ddlDeptGrpName.DataBind();

        }
        catch (Exception ex)
        {

        }
    }

    private void Load_SubSection()
    {
        SSQL = "";
        SSQL = "Select * from MstSubSection where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
        Repeater9.DataSource = objdata.RptEmployeeMultipleDetails(SSQL);
        Repeater9.DataBind();
    }

    private void Load_Grade()
    {
        SSQL = "";
        SSQL = "Select * from MstGrade where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
        Repeater10.DataSource = objdata.RptEmployeeMultipleDetails(SSQL);
        Repeater10.DataBind();
    }
    private void Load_Policy()
    {
        SSQL = "";
        SSQL = "Select * from MstPolicy where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
        Repeater11.DataSource = objdata.RptEmployeeMultipleDetails(SSQL);
        Repeater11.DataBind();
    }
    private void Load_Training()
    {
        SSQL = "";
        SSQL = "Select * from MstTraining where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
        Repeater12.DataSource = objdata.RptEmployeeMultipleDetails(SSQL);
        Repeater12.DataBind();
    }
    private void Load_Reason()
    {
        SSQL = "";
        SSQL = "Select * from MstResignReason where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
        Repeater13.DataSource = objdata.RptEmployeeMultipleDetails(SSQL);
        Repeater13.DataBind();
    }

    private void Load_Data_ALWCategory()
    {
        SSQL = "";
        SSQL = "Select * from Mst_ALWLeave_Cate where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
        Repeater14.DataSource = objdata.RptEmployeeMultipleDetails(SSQL);
        Repeater14.DataBind();
    }

    private void Load_Department()
    {
        try
        {
            string query = "";
            DataTable dtdsupp = new DataTable();
            ddlPosDeptNameDemo.Items.Clear();

            query = "Select * from Department_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";

            dtdsupp = objdata.RptEmployeeMultipleDetails(query);

            ddlPosDeptNameDemo.DataSource = dtdsupp;

            DataRow dr = dtdsupp.NewRow();

            dr["DeptCode"] = "-Select-";
            dr["DeptName"] = "-Select-";

            dtdsupp.Rows.InsertAt(dr, 0);

            ddlPosDeptNameDemo.DataTextField = "DeptName";
            ddlPosDeptNameDemo.DataValueField = "DeptCode";
            ddlPosDeptNameDemo.DataBind();
        }
        catch (Exception ex)
        {

        }
    }

    private void Load_Data_Department_Group()
    {
        try
        {
            string SSQL = "";
            DataTable DT = new DataTable();
            SSQL = "Select * from Mst_DepartmentGroup where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "'";
            SSQL = SSQL + " And Status<>'Delete'";

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            Repeater15.DataSource = DT;
            Repeater15.DataBind();
        }
        catch (Exception ex)
        {

        }
    }

    private void Load_Data_Dept()
    {
        string query = "";
        DataTable DT = new DataTable();
        query = "Select * from Department_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        DT = objdata.RptEmployeeMultipleDetails(query);
        Repeater1.DataSource = DT;
        Repeater1.DataBind();
    }

    private void Load_Data_Grid_PositionName()
    {
        string query = "";
        DataTable DT = new DataTable();
        query = "Select Department,WorkArea from Web_Work_Area_Mst where Ccode='" + SessionCcode + "' ";
        query = query + " And Lcode='" + SessionLcode + "' Order by Department,WorkArea ";
        DT = objdata.RptEmployeeMultipleDetails(query);
        Repeater2.DataSource = DT;
        Repeater2.DataBind();
    }

    private void Load_Data_PositionId()
    {
        string query = "";
        DataTable DT = new DataTable();
        query = "Select Department,WorkArea,JobCard_No from Web_JobCard_Mst where Ccode='" + SessionCcode + "' ";
        query = query + " And Lcode='" + SessionLcode + "' Order by Department,WorkArea,JobCard_No ";
        DT = objdata.RptEmployeeMultipleDetails(query);
        Repeater16.DataSource = DT;
        Repeater16.DataBind();
    }

    private void Load_Data_WagesType()
    {
        string query = "";
        DataTable DT = new DataTable();
        query = "Select EmpTypeCd,EmpType,EmpCategory,Prefix,StartNo,EmpCatNo from MstEmployeeType";
        query = query + " where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "'";
        DT = objdata.RptEmployeeMultipleDetails(query);
        Repeater3.DataSource = DT;
        Repeater3.DataBind();
    }

    private void Load_Data_Division()
    {
        string query = "";
        DataTable DT = new DataTable();
        query = "Select * from Division_Master where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        DT = objdata.RptEmployeeMultipleDetails(query);
        Repeater4.DataSource = DT;
        Repeater4.DataBind();
    }

    private void Load_Data_Taluk()
    {
        string query = "";
        DataTable DT = new DataTable();
        query = "Select * from MstTaluk";
        DT = objdata.RptEmployeeMultipleDetails(query);
        Repeater5.DataSource = DT;
        Repeater5.DataBind();
    }

    private void Load_Data_District()
    {
        string query = "";
        DataTable DT = new DataTable();
        query = "Select * from MstDistrict";
        DT = objdata.RptEmployeeMultipleDetails(query);
        Repeater6.DataSource = DT;
        Repeater6.DataBind();
    }

    private void Load_Data_State()
    {
        string query = "";
        DataTable DT = new DataTable();
        query = "Select * from MstState";
        DT = objdata.RptEmployeeMultipleDetails(query);
        Repeater7.DataSource = DT;
        Repeater7.DataBind();
    }

    private void Load_Data_Level()
    {
        string query = "";
        DataTable DT = new DataTable();
        query = "Select * from LevelMaster where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        DT = objdata.RptEmployeeMultipleDetails(query);
        Repeater8.DataSource = DT;
        Repeater8.DataBind();
    }
    protected void GridEditEnquiryClick(object sender, CommandEventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;

        RRights_Check = CommonClass_Function.ModifyRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Category Master");

        if (RRights_Check == false)
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Edit...');", true);
        }
        if (!EErrFlag)
        {
            string query = "";
            DataTable DT = new DataTable();
            query = "Select * from Department_Mst where DeptCode='" + e.CommandName.ToString() + "'";
            query = query + " And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
            DT = objdata.RptEmployeeMultipleDetails(query);

            if (DT.Rows.Count != 0)
            {
                ddlDeptGrpName.SelectedValue= DT.Rows[0]["DeptGrpName"].ToString();
                txtDeptCode.Text = DT.Rows[0]["DeptCodeSort"].ToString();
                txtDeptCodeHide.Value = DT.Rows[0]["DeptCode"].ToString();
                txtSubDeptName.Text = DT.Rows[0]["DeptName"].ToString();

                txtCost_Centre.Text = DT.Rows[0]["Cost_Centre"].ToString();
                txtBusiness_Unit.Text = DT.Rows[0]["Business_Unit"].ToString();
                txtProfit_Centre.Text = DT.Rows[0]["Profit_Centre"].ToString();

                btnDeptSave.Text = "Update";
            }
            else
            {
                txtDeptCode.Text = "";
                txtDeptCodeHide.Value = "";
                txtSubDeptName.Text = "";
            }
        }

    }

    protected void GridDeleteEnquiryClick(object sender, CommandEventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;

        RRights_Check = CommonClass_Function.DeleteRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Category Master");

        if (RRights_Check == false)
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to delete...');", true);
        }
        if (!EErrFlag)
        {
            try
            {
                string query = "";
                DataTable DT = new DataTable();
                query = "Select * from Department_Mst where DeptCode='" + e.CommandName.ToString() + "'";
                query = query + " And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                DT = objdata.RptEmployeeMultipleDetails(query);

                if (DT.Rows.Count != 0)
                {
                    query = "Delete from Department_Mst where DeptCode='" + e.CommandName.ToString() + "'";
                    query = query + " And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    objdata.RptEmployeeMultipleDetails(query);

                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Department Deleted Successfully');", true);

                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Department Not Found');", true);
                }
                Load_Data_Dept();
                Load_Department();
            }
            catch (Exception)
            {

                throw;
            }
        }
    }

    protected void btnDeptSave_Click(object sender, EventArgs e)
    {
        try
        {
            bool EErrFlag = false;
            bool RRights_Check = false;

            RRights_Check = CommonClass_Function.AddRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Category Master");

            if (RRights_Check == false)
            {
                EErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Add...');", true);
            }
            if (!EErrFlag)
            {
                try
                {
                    string SSQL = "";
                    DataTable DT_Check = new DataTable();
                    string SaveMode = "Insert";
                    bool ErrFlag = false;

                    TransactionNoGenerate Entry_Log = new TransactionNoGenerate();

                    if (btnDeptSave.Text == "Update")
                    {
                        Entry_Log.Entry_Log_Save(SessionCcode, SessionLcode, SessionUserName, txtSubDeptName.Text.ToUpper(), "", "Master - Department", "", "", "Edit");

                        SaveMode = "Update";

                        SSQL = "Update Department_Mst set DeptName='" + txtSubDeptName.Text + "',DeptGrpName='" + ddlDeptGrpName.SelectedValue + "',Cost_Centre='" + txtCost_Centre.Text + "',";
                        SSQL = SSQL + " Business_Unit='" + txtBusiness_Unit.Text + "',Profit_Centre='" + txtProfit_Centre.Text + "'";
                        SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
                        SSQL = SSQL + " And DeptCode='" + txtDeptCodeHide.Value + "' ";
                        objdata.RptEmployeeMultipleDetails(SSQL);
                    }
                    else if (btnDeptSave.Text == "Save")
                    {
                        TransactionNoGenerate TransNO = new TransactionNoGenerate();
                        string Auto_Transaction_No = TransNO.Auto_Generate_No_Numbering_Setup_Master(SessionCcode, SessionLcode, "Sub Department", "3");
                        if (Auto_Transaction_No == "")
                        {
                            ErrFlag = true;
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Auto Generate Transaction No Error... Contact Server Admin');", true);
                        }
                        else
                        {
                            txtDeptCode.Text = Auto_Transaction_No;
                        }

                        SSQL = "Select * from Department_Mst where DeptCode='" + txtDeptCode.Text + "' And DeptName='" + txtSubDeptName.Text + "'";
                        SSQL = SSQL + " And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";

                        DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_Check.Rows.Count == 0)
                        {
                            Entry_Log.Entry_Log_Save(SessionCcode, SessionLcode, SessionUserName, txtSubDeptName.Text.ToUpper(), "", "Master - Department", "", "", "Add");

                            SaveMode = "Insert";

                            SSQL = "Insert Into Department_Mst(CompCode,LocCode,DeptCode,DeptName,DeptGrpName,Status,UserCode,UserName,";
                            SSQL = SSQL + " CreateOn,Cost_Centre,Business_Unit,Profit_Centre)Values('" + SessionCcode + "','" + SessionLcode + "','" + txtDeptCode.Text + "',";
                            SSQL = SSQL + " '" + txtSubDeptName.Text + "','" + ddlDeptGrpName.SelectedItem.Text + "','Add',";
                            SSQL = SSQL + " '" + SessionUserID + "','" + SessionUserName + "',Getdate(),'" + txtCost_Centre.Text + "','" + txtBusiness_Unit.Text + "','" + txtProfit_Centre.Text + "')";

                            objdata.RptEmployeeMultipleDetails(SSQL);
                        }
                        else
                        {
                            SaveMode = "Error";
                        }
                    }

                    if (SaveMode == "Insert")
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Department Saved Successfully');", true);
                    }
                    else if (SaveMode == "Update")
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Department Updated Successfully');", true);
                    }
                    else if (SaveMode == "Error")
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Department Details Already Exsits');", true);
                    }
                    Load_Data_Dept();
                    Load_Department();
                    Clear_All_Field();
                }
                catch (Exception)
                {

                    throw;
                }
            }
        }
        catch (Exception ex)
        {

        }
    }


    protected void btnDeptClear_Click(object sender, EventArgs e)
    {
        Clear_All_Field();
    }

    protected void GridDeleteJobWorkClick(object sender, CommandEventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;

        RRights_Check = CommonClass_Function.DeleteRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Category Master");

        if (RRights_Check == false)
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to delete...');", true);
        }
        if (!EErrFlag)
        {
            try
            {
                string query = "";
                DataTable DT = new DataTable();

                query = "Select * from Web_JobCard_Mst Where JobCard_No='" + e.CommandName.ToString() + "' ";
                query = query + " And CCode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";

                DT = objdata.RptEmployeeMultipleDetails(query);

                if (DT.Rows.Count != 0)
                {
                    query = "Delete from Web_JobCard_Mst Where JobCard_No='" + e.CommandName.ToString() + "' ";
                    query = query + " And CCode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";

                    objdata.RptEmployeeMultipleDetails(query);

                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Job Work Deleted Successfully');", true);

                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Job Work Not Found');", true);
                }

                Load_Data_PositionId();
            }
            catch (Exception)
            {

                throw;
            }
        }

    }

    protected void btnSavePositionId_Click(object sender, EventArgs e)
    {
        try
        {
            bool EErrFlag = false;
            bool RRights_Check = false;

            RRights_Check = CommonClass_Function.AddRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Category Master");

            if (RRights_Check == false)
            {
                EErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Add...');", true);
            }
            if (!EErrFlag)
            {
                try
                {
                    string SSQL = "";
                    DataTable DT_Check = new DataTable();
                    string SaveMode = "Insert";
                    bool ErrFlag = false;

                    TransactionNoGenerate Entry_Log = new TransactionNoGenerate();

                    if (btnDeptSave.Text == "Update")
                    {
                        Entry_Log.Entry_Log_Save(SessionCcode, SessionLcode, SessionUserName, txtSubDeptName.Text.ToUpper(), "", "Master - Position Id(Jobcard Code)", "", "", "Edit");

                        SaveMode = "Update";

                        SSQL = "Update Web_JobCard_Mst set Department='" + ddlJCSubDeptName.SelectedItem.Text + "',";
                        SSQL = SSQL + " WorkArea ='" + ddlJCPositionName.SelectedValue + "',JobCard_No='" + txtPositionId.Text + "', ";
                        SSQL = SSQL + " UpdatedBy='" + SessionUserID + "',UpdatedTime=GetDate()";
                        SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
                        SSQL = SSQL + " And JobCard_No='" + txtPositionId.Text + "' ";

                        objdata.RptEmployeeMultipleDetails(SSQL);
                    }
                    else if (btnDeptSave.Text == "Save")
                    {
                        //TransactionNoGenerate TransNO = new TransactionNoGenerate();
                        //string Auto_Transaction_No = TransNO.Auto_Generate_No_Numbering_Setup_Master(SessionCcode, SessionLcode, "Sub Department", "3");
                        //if (Auto_Transaction_No == "")
                        //{
                        //    ErrFlag = true;
                        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Auto Generate Transaction No Error... Contact Server Admin');", true);
                        //}
                        //else
                        //{
                        //    txtDeptCode.Text = Auto_Transaction_No;
                        //}

                        SSQL = "Select * from Web_JobCard_Mst where JobCard_No='" + txtPositionId.Text + "' ";
                        SSQL = SSQL + " And WorkArea='" + ddlJCPositionName.SelectedValue + "'";
                        SSQL = SSQL + " And CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "'";

                        DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_Check.Rows.Count == 0)
                        {
                            Entry_Log.Entry_Log_Save(SessionCcode, SessionLcode, SessionUserName, txtSubDeptName.Text.ToUpper(), "", "Master - Position Id(Jobcard Code)", "", "", "Add");

                            SaveMode = "Insert";

                            SSQL = "Insert Into Web_JobCard_Mst(Ccode,Lcode,Department,WorkArea,JobCard_No,CreatedBy,CreatedTime,UpdatedBy,";
                            SSQL = SSQL + " UpdatedTime)Values('" + SessionCcode + "','" + SessionLcode + "','" + ddlJCSubDeptName.SelectedValue + "',";
                            SSQL = SSQL + " '" + ddlJCPositionName.SelectedValue + "','" + txtPositionId.Text + "','" + SessionUserID + "',";
                            SSQL = SSQL + " Getdate(),'','') ";

                            objdata.RptEmployeeMultipleDetails(SSQL);
                        }
                        else
                        {
                            SaveMode = "Error";
                        }
                    }

                    if (SaveMode == "Insert")
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Department Saved Successfully');", true);
                    }
                    else if (SaveMode == "Update")
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Department Updated Successfully');", true);
                    }
                    else if (SaveMode == "Error")
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Department Details Already Exsits');", true);
                    }
                    Load_Data_Dept();
                    Load_Department();
                    Load_Data_PositionId();
                    Clear_All_Field();
                }
                catch (Exception)
                {

                    throw;
                }
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void btnPositionDownload_Click(object sender, EventArgs e)
    {
        try
        {
        }
        catch (Exception ex)
        {

        }
    }

    protected void btnPositionClear_Click(object sender, EventArgs e)
    {
        Clear_All_Field();
    }

    private void Clear_All_Field()
    {
        //Department
        txtDeptGroup.Text = "";
        btnSaveDeptGrp.Text = "Save";

        //Sub-Department
        ddlDeptGrpName.SelectedIndex = 0;
        txtDeptCode.Text = "";
        txtDeptCodeHide.Value = "";
        txtSubDeptName.Text = "";
        btnDeptSave.Text = "Save";

        //Position Name(Work Area)
        ddlPosDeptNameDemo.SelectedIndex = 0;
        txtPositionName.Text = "";
        btnDesgnSave.Text = "Save";

        //Position Id(Jobcard No)
        ddlJCSubDeptName.SelectedIndex = 0;
        Load_Data_PositionName();
        ddlJCPositionName.SelectedIndex = 0;
        txtPositionId.Text = "";
        btnSavePositionId.Text = "Save";

        txtWagesID.Value = "";
        txxWagesType.Text = "";
        ddlCategory.SelectedValue = "-Select-";
        txtWagesPrefix.Text = "";      
        txtWagesStartNo.Text = "";

        btnWagesSave.Text = "Save";

        txtDivision.Text = "";
        btnDivSave.Text = "Save";

        txtTaluk.Text = "";
        btnTalukSave.Text = "Save";

        txtDistrict.Text = "";
        btnDistrictSave.Text = "Save";

        txtState.Text = "";
        btnStateSave.Text = "Save";

        txtLevel.Text = "";
        btnLevelSave.Text = "Save";

        txtCost_Centre.Text = "";
        txtBusiness_Unit.Text = "";
        txtProfit_Centre.Text = "";

        Load_Department();
    }

    protected void GridDeleteDesignClick(object sender, CommandEventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;

        RRights_Check = CommonClass_Function.DeleteRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Category Master");

        if (RRights_Check == false)
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to delete...');", true);
        }
        if (!EErrFlag)
        {
            try
            {
                string query = "";
                DataTable DT = new DataTable();

                query = "Select * from Web_Work_Area_Mst Where Department='" + e.CommandArgument.ToString() + "' ";
                query = query + " And WorkArea='" + e.CommandName.ToString() + "'And CCode='" + SessionCcode + "' ";
                query = query + " And Lcode='" + SessionLcode + "'";

                DT = objdata.RptEmployeeMultipleDetails(query);

                if (DT.Rows.Count != 0)
                {
                    query = "Delete from Web_Work_Area_Mst Where Department='" + e.CommandArgument.ToString() + "' ";
                    query = query + " And  WorkArea='" + e.CommandName.ToString() + "' And CCode='" + SessionCcode + "' ";
                    query = query + " And Lcode='" + SessionLcode + "'";

                    objdata.RptEmployeeMultipleDetails(query);

                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Designation Deleted Successfully');", true);

                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Designation Not Found');", true);
                }

                Load_Data_Grid_PositionName();
            }
            catch (Exception)
            {

                throw;
            }
        }

    }

    protected void btnDesgnSave_Click(object sender, EventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;

        RRights_Check = CommonClass_Function.AddRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Category Master");

        if (RRights_Check == false)
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Add...');", true);
        }
        if (!EErrFlag)
        {
            try
            {
                string query = "";
                DataTable DT_Check = new DataTable();
                string SaveMode = "Insert";
                bool ErrFlag = false;

                TransactionNoGenerate Entry_Log = new TransactionNoGenerate();

                if (btnDeptSave.Text == "Save")
                {
                    query = "Select * from Web_Work_Area_Mst where Department='" + ddlPosDeptNameDemo.SelectedItem.Text + "' ";
                    query = query + " And WorkArea='" + txtPositionName.Text + "' And Ccode='" + SessionCcode + "' ";
                    query = query + " And LCode='" + SessionLcode + "'";

                    DT_Check = objdata.RptEmployeeMultipleDetails(query);

                    if (DT_Check.Rows.Count == 0)
                    {
                        Entry_Log.Entry_Log_Save(SessionCcode, SessionLcode, SessionUserName, txtPositionName.Text, "", "Master - Designation", "", "", "Add");

                        SaveMode = "Insert";

                        query = "Insert Into Web_Work_Area_Mst(Ccode,Lcode,Department,WorkArea,CreatedBy,CreatedTime,UpdatedBy,";
                        query = query + " UpdatedTime)Values('" + SessionCcode + "','" + SessionLcode + "',";
                        query = query + " '" + ddlPosDeptNameDemo.SelectedItem.Text + "','" + txtPositionName.Text + "','" + SessionUserID + "',";
                        query = query + " GetDate(),'','')";

                        objdata.RptEmployeeMultipleDetails(query);
                    }
                    else
                    {
                        SaveMode = "Error";

                        //query = "Insert Into Web_Work_Area_Mst(Ccode,Lcode,Department,WorkArea,CreatedBy,CreatedTime,UpdatedBy,";
                        //query = query + " UpdatedTime)Values('" + SessionCcode + "','" + SessionLcode + "',";
                        //query = query + " '" + ddlPosDeptName.SelectedItem.Text + "','" + txtPositionName.Text + "','" + SessionUserID + "',";
                        //query = query + " GetDate(),'','')";

                        //objdata.RptEmployeeMultipleDetails(query);
                    }
                }

                if (SaveMode == "Insert")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Designation Saved Successfully');", true);
                }
                else if (SaveMode == "Error")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Designation Details Already Exsits');", true);
                }

                Load_Data_Grid_PositionName();

                Clear_All_Field();
            }
            catch (Exception)
            {
                throw;
            }
        }
    }

    protected void btnDesgnClear_Click(object sender, EventArgs e)
    {
        Clear_All_Field();
    }

    protected void GridEditWagesClick(object sender, CommandEventArgs e)
    {
        string query = "";
        DataTable DT = new DataTable();
        query = "Select * from MstEmployeeType where EmpTypeCd='" + e.CommandName.ToString() + "'";
        query = query + " And Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
        DT = objdata.RptEmployeeMultipleDetails(query);

        if (DT.Rows.Count != 0)
        {
            txtWagesID.Value = DT.Rows[0]["EmpTypeCd"].ToString();
            txxWagesType.Text = DT.Rows[0]["EmpType"].ToString();
            ddlCategory.SelectedValue = DT.Rows[0]["EmpCatNo"].ToString();
            txtWagesPrefix.Text = DT.Rows[0]["Prefix"].ToString();
            txtWagesStartNo.Text = DT.Rows[0]["StartNo"].ToString();

            btnWagesSave.Text = "Update";
        }
    }

    protected void GridDeleteWagesClick(object sender, CommandEventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;

        RRights_Check = CommonClass_Function.DeleteRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Category Master");

        if (RRights_Check == false)
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to delete...');", true);
        }
        if (!EErrFlag)
        {
            try
            {
                string query = "";
                DataTable DT = new DataTable();
                query = "Select * from MstEmployeeType where EmpTypeCd='" + e.CommandName.ToString() + "'";
                query = query + " And Ccode = '" + SessionCcode + "' and Lcode = '" + SessionLcode + "'";
                DT = objdata.RptEmployeeMultipleDetails(query);

                if (DT.Rows.Count != 0)
                {
                    query = "Delete from MstEmployeeType where EmpTypeCd='" + e.CommandName.ToString() + "'";
                    query = query + " And Ccode = '" + SessionCcode + "' and Lcode = '" + SessionLcode + "'";
                    objdata.RptEmployeeMultipleDetails(query);

                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('WagesType Deleted Successfully');", true);

                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('WagesType Not Found');", true);
                }
                Load_Data_WagesType();
            }
            catch (Exception)
            {

                throw;
            }
        }
    }

    protected void btnWagesSave_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid)
        {
            return;
        }

        if (ddlCategory.SelectedValue == "-Select-" || ddlCategory.SelectedValue == "")
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Please select a Category.');", true);
            return;
        }

        bool EErrFlag = false;
        bool RRights_Check = false;

        RRights_Check = CommonClass_Function.AddRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Category Master");

        if (RRights_Check == false)
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Add...');", true);
        }
        if (!EErrFlag)
        {
            try
            {
                string query = "";
                DataTable DT_Check = new DataTable();
                string SaveMode = "Insert";
                bool ErrFlag = false;
                string CattypeName = "";
                query = "Select * from Mst_ALWLeave_Cate where CompCode='" + SessionCcode + "' ANd LocCode='" + SessionLcode + "' And Category='" + ddlCategory.SelectedValue + "'";
                DT_Check = objdata.RptEmployeeMultipleDetails(query);
                if (DT_Check.Rows.Count !=0)
                {
                    CattypeName = DT_Check.Rows[0]["CatType"].ToString();
                }
                TransactionNoGenerate Entry_Log = new TransactionNoGenerate();

                if (btnWagesSave.Text == "Update")
                {
                    Entry_Log.Entry_Log_Save(SessionCcode, SessionLcode, SessionUserName, txxWagesType.Text, "", "Master - Wages Type", "", "", "Edit");

                    SaveMode = "Update";

                    query = "Update MstEmployeeType set EmpType='" + txxWagesType.Text.ToUpper() + "',";
                    query = query + " EmpCategory ='" + CattypeName + "',";
                    query = query + " Prefix='" + txtWagesPrefix.Text.ToUpper() + "',";
                    query = query + " StartNo='" + txtWagesStartNo.Text + "',";
                    query = query + " EmpCatNo= '" + ddlCategory.SelectedValue + "'";
                    query = query + " where EmpTypeCd='" + txtWagesID.Value + "'";
                    query = query + " And Ccode = '" + SessionCcode + "' and Lcode = '" + SessionLcode + "'";

                    objdata.RptEmployeeMultipleDetails(query);
                }
                else if (btnWagesSave.Text == "Save")
                {
                    query = "Select * from MstEmployeeType where EmpType='" + txxWagesType.Text.ToUpper() + "' ";
                    query = query + " And EmpCatNo='" + ddlCategory.SelectedValue + "' And Ccode = '" + SessionCcode + "' ";
                    query = query + " And Lcode = '" + SessionLcode + "'";

                    DT_Check = objdata.RptEmployeeMultipleDetails(query);

                    if (DT_Check.Rows.Count == 0)
                    {
                        Entry_Log.Entry_Log_Save(SessionCcode, SessionLcode, SessionUserName, txxWagesType.Text, "", "Master - Wages Type", "", "", "Add");

                        SaveMode = "Insert";

                        query = "Insert Into MstEmployeeType(EmpType,EmpCategory,Ccode,Lcode,Prefix,StartNo,EmpCatNo) Values (";
                        query = query + " '" + txxWagesType.Text + "','" + CattypeName + "',";
                        query = query + " '" + SessionCcode + "','" + SessionLcode + "',";
                        query = query + " '" + txtWagesPrefix.Text.ToUpper() + "','" + txtWagesStartNo.Text + "','" + ddlCategory.SelectedValue + "')";

                        objdata.RptEmployeeMultipleDetails(query);
                    }
                    else
                    {
                        SaveMode = "Error";
                    }
                }

                if (SaveMode == "Insert")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('WagesType Saved Successfully');", true);
                }
                else if (SaveMode == "Update")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('WagesType Updated Successfully');", true);
                }
                else if (SaveMode == "Error")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('WagesType Details Already Exsits');", true);
                }
                Load_Data_WagesType();
                Clear_All_Field();
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
    protected void btnWagesClear_Click(object sender, EventArgs e)
    {
        Clear_All_Field();
    }

    protected void GridDeleteDivisionClick(object sender, CommandEventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;

        RRights_Check = CommonClass_Function.DeleteRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Category Master");

        if (RRights_Check == false)
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to delete...');", true);
        }
        if (!EErrFlag)
        {
            try
            {
                string query = "";
                DataTable DT = new DataTable();
                query = "Select * from Division_Master where Division='" + e.CommandName.ToString() + "'";
                query = query + " And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                DT = objdata.RptEmployeeMultipleDetails(query);

                if (DT.Rows.Count != 0)
                {
                    query = "Delete from Division_Master where Division='" + e.CommandName.ToString() + "'";
                    query = query + " And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    objdata.RptEmployeeMultipleDetails(query);

                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Division Deleted Successfully');", true);

                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Division Not Found');", true);
                }
                Load_Data_Division();
            }
            catch (Exception)
            {

                throw;
            }
        }
    }

    protected void btnDivSave_Click(object sender, EventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;

        RRights_Check = CommonClass_Function.AddRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Category Master");

        if (RRights_Check == false)
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Add...');", true);
        }
        if (!EErrFlag)
        {
            try
            {
                string query = "";
                DataTable DT_Check = new DataTable();
                string SaveMode = "Insert";
                bool ErrFlag = false;

                TransactionNoGenerate Entry_Log = new TransactionNoGenerate();

                if (btnDivSave.Text == "Save")
                {
                    query = "Select *from Division_Master where Division='" + txtDivision.Text.ToUpper() + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    DT_Check = objdata.RptEmployeeMultipleDetails(query);

                    if (DT_Check.Rows.Count == 0)
                    {
                        Entry_Log.Entry_Log_Save(SessionCcode, SessionLcode, SessionUserName, txtDivision.Text, "", "Master - Division", "", "", "Add");

                        SaveMode = "Insert";
                        query = "Insert Into Division_Master(CompCode,LocCode,Division)";
                        query = query + " Values ('" + SessionCcode + "','" + SessionLcode + "','" + txtDivision.Text.ToUpper() + "')";
                        objdata.RptEmployeeMultipleDetails(query);
                    }
                    else
                    {
                        SaveMode = "Error";
                    }
                }

                if (SaveMode == "Insert")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Division Saved Successfully');", true);
                }
                else if (SaveMode == "Update")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Division Updated Successfully');", true);
                }
                else if (SaveMode == "Error")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Division Details Already Exsits');", true);
                }
                Load_Data_Division();
                Clear_All_Field();
            }
            catch (Exception)
            {

                throw;
            }
        }
    }

    protected void btnDivClear_Click(object sender, EventArgs e)
    {
        Clear_All_Field();
    }

    protected void GridDeleteTalukClick(object sender, CommandEventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;

        RRights_Check = CommonClass_Function.DeleteRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Category Master");

        if (RRights_Check == false)
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to delete...');", true);
        }
        if (!EErrFlag)
        {
            try
            {
                string query = "";
                DataTable DT = new DataTable();
                query = "Select * from MstTaluk where Taluk='" + e.CommandName.ToString() + "'";
                DT = objdata.RptEmployeeMultipleDetails(query);

                TransactionNoGenerate Entry_Log = new TransactionNoGenerate();

                if (DT.Rows.Count != 0)
                {
                    string Taluk = DT.Rows[0]["Taluk"].ToString();

                    Entry_Log.Entry_Log_Save(SessionCcode, SessionLcode, SessionUserName, Taluk, "", "Master - Taluk", "", "", "Delete");

                    query = "Delete from MstTaluk where Taluk='" + e.CommandName.ToString() + "'";
                    objdata.RptEmployeeMultipleDetails(query);

                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Taluk Deleted Successfully');", true);

                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Taluk Not Found');", true);
                }
                Load_Data_Taluk();
            }
            catch (Exception)
            {

                throw;
            }
        }
    }

    protected void btnTalukSave_Click(object sender, EventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;

        RRights_Check = CommonClass_Function.AddRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Category Master");

        if (RRights_Check == false)
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Add...');", true);
        }
        if (!EErrFlag)
        {
            try
            {
                string query = "";
                DataTable DT_Check = new DataTable();
                string SaveMode = "Insert";
                bool ErrFlag = false;


                TransactionNoGenerate Entry_Log = new TransactionNoGenerate();

                if (btnDivSave.Text == "Save")
                {
                    query = "Select *from MstTaluk where Taluk='" + txtTaluk.Text.ToUpper() + "'";
                    DT_Check = objdata.RptEmployeeMultipleDetails(query);

                    if (DT_Check.Rows.Count == 0)
                    {
                        Entry_Log.Entry_Log_Save(SessionCcode, SessionLcode, SessionUserName, txtTaluk.Text, "", "Master - Taluk", "", "", "Add");

                        SaveMode = "Insert";
                        query = "Insert Into MstTaluk(Taluk)";
                        query = query + " Values ('" + txtTaluk.Text.ToUpper() + "')";
                        objdata.RptEmployeeMultipleDetails(query);
                    }
                    else
                    {
                        SaveMode = "Error";
                    }
                }

                if (SaveMode == "Insert")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Taluk Saved Successfully');", true);
                }
                else if (SaveMode == "Update")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Taluk Updated Successfully');", true);
                }
                else if (SaveMode == "Error")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Taluk Details Already Exsits');", true);
                }
                Load_Data_Taluk();
                Clear_All_Field();
            }
            catch (Exception)
            {

                throw;
            }
        }
    }

    protected void btnTalukClear_Click(object sender, EventArgs e)
    {
        Clear_All_Field();
    }

    protected void GridDeleteDistrictClick(object sender, CommandEventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;

        RRights_Check = CommonClass_Function.DeleteRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Category Master");

        if (RRights_Check == false)
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to delete...');", true);
        }
        if (!EErrFlag)
        {
            try
            {
                string query = "";
                DataTable DT = new DataTable();
                query = "Select * from MstDistrict where District='" + e.CommandName.ToString() + "'";

                DT = objdata.RptEmployeeMultipleDetails(query);

                TransactionNoGenerate Entry_Log = new TransactionNoGenerate();

                if (DT.Rows.Count != 0)
                {
                    string District = DT.Rows[0]["District"].ToString();

                    Entry_Log.Entry_Log_Save(SessionCcode, SessionLcode, SessionUserName, District, "", "Master - District", "", "", "Delete");

                    query = "Delete from MstDistrict where District='" + e.CommandName.ToString() + "'";

                    objdata.RptEmployeeMultipleDetails(query);

                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('District Deleted Successfully');", true);

                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('District Not Found');", true);
                }
                Load_Data_District();
            }
            catch (Exception)
            {

                throw;
            }
        }
    }

    protected void btnDistrictSave_Click(object sender, EventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;

        RRights_Check = CommonClass_Function.AddRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Category Master");

        if (RRights_Check == false)
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Add...');", true);
        }
        if (!EErrFlag)
        {
            try
            {
                string query = "";
                DataTable DT_Check = new DataTable();
                string SaveMode = "Insert";
                bool ErrFlag = false;

                TransactionNoGenerate Entry_Log = new TransactionNoGenerate();

                if (btnDivSave.Text == "Save")
                {
                    query = "Select *from MstDistrict where District='" + txtDistrict.Text.ToUpper() + "'";
                    DT_Check = objdata.RptEmployeeMultipleDetails(query);

                    if (DT_Check.Rows.Count == 0)
                    {
                        Entry_Log.Entry_Log_Save(SessionCcode, SessionLcode, SessionUserName, txtDistrict.Text, "", "Master - District", "", "", "Add");

                        SaveMode = "Insert";
                        query = "Insert Into MstDistrict(District)";
                        query = query + " Values ('" + txtDistrict.Text.ToUpper() + "')";
                        objdata.RptEmployeeMultipleDetails(query);
                    }
                    else
                    {
                        SaveMode = "Error";
                    }
                }

                if (SaveMode == "Insert")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('District Saved Successfully');", true);
                }
                else if (SaveMode == "Update")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('District Updated Successfully');", true);
                }
                else if (SaveMode == "Error")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('District Details Already Exsits');", true);
                }
                Load_Data_District();
                Clear_All_Field();
            }
            catch (Exception)
            {

                throw;
            }
        }
    }

    protected void btnDistrictClear_Click(object sender, EventArgs e)
    {
        Clear_All_Field();
    }

    protected void GridDeleteStateClick(object sender, CommandEventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;

        RRights_Check = CommonClass_Function.DeleteRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Category Master");

        if (RRights_Check == false)
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to delete...');", true);
        }
        if (!EErrFlag)
        {
            try
            {
                string query = "";
                DataTable DT = new DataTable();
                query = "Select * from MstState where State='" + e.CommandName.ToString() + "'";

                DT = objdata.RptEmployeeMultipleDetails(query);

                TransactionNoGenerate Entry_Log = new TransactionNoGenerate();

                if (DT.Rows.Count != 0)
                {
                    string State = DT.Rows[0]["State"].ToString();

                    Entry_Log.Entry_Log_Save(SessionCcode, SessionLcode, SessionUserName, State, "", "Master - State", "", "", "Delete");

                    query = "Delete from MstState where State='" + e.CommandName.ToString() + "'";
                    objdata.RptEmployeeMultipleDetails(query);

                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('State Deleted Successfully');", true);

                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('State Not Found');", true);
                }
                Load_Data_State();
            }
            catch (Exception)
            {

                throw;
            }
        }
    }

    protected void btnStateSave_Click(object sender, EventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;

        RRights_Check = CommonClass_Function.AddRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Category Master");

        if (RRights_Check == false)
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Add...');", true);
        }
        if (!EErrFlag)
        {
            try
            {
                string query = "";
                DataTable DT_Check = new DataTable();
                string SaveMode = "Insert";
                bool ErrFlag = false;

                TransactionNoGenerate Entry_Log = new TransactionNoGenerate();

                if (btnDivSave.Text == "Save")
                {
                    query = "Select *from MstState where State='" + txtState.Text.ToUpper() + "'";
                    DT_Check = objdata.RptEmployeeMultipleDetails(query);

                    if (DT_Check.Rows.Count == 0)
                    {
                        Entry_Log.Entry_Log_Save(SessionCcode, SessionLcode, SessionUserName, txtState.Text, "", "Master - State", "", "", "Add");

                        SaveMode = "Insert";
                        query = "Insert Into MstState(State)";
                        query = query + " Values ('" + txtState.Text.ToUpper() + "')";
                        objdata.RptEmployeeMultipleDetails(query);
                    }
                    else
                    {
                        SaveMode = "Error";
                    }
                }

                if (SaveMode == "Insert")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('State Saved Successfully');", true);
                }
                else if (SaveMode == "Update")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('State Updated Successfully');", true);
                }
                else if (SaveMode == "Error")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('State Details Already Exsits');", true);
                }
                Load_Data_State();
                Clear_All_Field();
            }
            catch (Exception)
            {

                throw;
            }
        }
    }

    protected void btnStateClear_Click(object sender, EventArgs e)
    {
        Clear_All_Field();
    }

    protected void GridDeleteLevelClick(object sender, CommandEventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;

        RRights_Check = CommonClass_Function.DeleteRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Category Master");

        if (RRights_Check == false)
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to delete...');", true);
        }
        if (!EErrFlag)
        {
            try
            {
                string query = "";
                DataTable DT = new DataTable();
                query = "Select * from LevelMaster where LevelCode='" + e.CommandName.ToString() + "'";
                query = query + " And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";

                DT = objdata.RptEmployeeMultipleDetails(query);

                TransactionNoGenerate Entry_Log = new TransactionNoGenerate();

                if (DT.Rows.Count != 0)
                {
                    string LevelCode = DT.Rows[0]["DT.Rows"].ToString();

                    Entry_Log.Entry_Log_Save(SessionCcode, SessionLcode, SessionUserName, LevelCode, "", "Master - State", "", "", "Delete");

                    query = "Delete from LevelMaster where LevelCode='" + e.CommandName.ToString() + "'";
                    query = query + " And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    objdata.RptEmployeeMultipleDetails(query);

                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Level Deleted Successfully');", true);

                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Level Not Found');", true);
                }
                Load_Data_Level();
            }
            catch (Exception)
            {

                throw;
            }
        }
    }

    protected void btnLevelSave_Click(object sender, EventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;

        RRights_Check = CommonClass_Function.AddRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Category Master");

        if (RRights_Check == false)
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Add...');", true);
        }
        if (!EErrFlag)
        {
            try
            {
                string query = "";
                DataTable DT_Check = new DataTable();
                string SaveMode = "Insert";
                bool ErrFlag = false;

                TransactionNoGenerate Entry_Log = new TransactionNoGenerate();

                if (btnDivSave.Text == "Save")
                {
                    query = "Select *from LevelMaster where LevelCode='" + txtLevel.Text.ToUpper() + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    DT_Check = objdata.RptEmployeeMultipleDetails(query);

                    if (DT_Check.Rows.Count == 0)
                    {
                        Entry_Log.Entry_Log_Save(SessionCcode, SessionLcode, SessionUserName, txtLevel.Text, "", "Master - Increment Level", "", "", "Add");

                        SaveMode = "Insert";
                        query = "Insert Into LevelMaster(CompCode,LocCode,LevelCode)";
                        query = query + " Values ('" + SessionCcode + "','" + SessionLcode + "','" + txtLevel.Text.ToUpper() + "')";
                        objdata.RptEmployeeMultipleDetails(query);
                    }
                    else
                    {
                        SaveMode = "Error";
                    }
                }

                if (SaveMode == "Insert")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Level Saved Successfully');", true);
                }
                else if (SaveMode == "Update")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Level Updated Successfully');", true);
                }
                else if (SaveMode == "Error")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Level Details Already Exsits');", true);
                }
                Load_Data_Level();
                Clear_All_Field();
            }
            catch (Exception)
            {

                throw;
            }
        }
    }

    protected void btnLevelClear_Click(object sender, EventArgs e)
    {
        Clear_All_Field();
    }

    protected void btnSubSectionSave_Click(object sender, EventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;

        RRights_Check = CommonClass_Function.AddRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Category Master");

        if (RRights_Check == false)
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Add...');", true);
        }
        if (!EErrFlag)
        {
            try
            {
                string query = "";
                DataTable DT_Check = new DataTable();
                string SaveMode = "Insert";
                bool ErrFlag = false;

                TransactionNoGenerate Entry_Log = new TransactionNoGenerate();

                if (btnDivSave.Text == "Save")
                {
                    query = "Select *from MstSubSection where SubSection='" + txtSubSectionName.Text.ToUpper() + "' And Ccode='" + SessionCcode + "' And LCode='" + SessionLcode + "'";
                    DT_Check = objdata.RptEmployeeMultipleDetails(query);

                    if (DT_Check.Rows.Count == 0)
                    {
                        Entry_Log.Entry_Log_Save(SessionCcode, SessionLcode, SessionUserName, txtSubSectionName.Text, "", "Master - Sub Section", "", "", "Add");

                        SaveMode = "Insert";
                        query = "Insert Into MstSubSection(CCode,Lcode,SubSection)";
                        query = query + " Values ('" + SessionCcode + "','" + SessionLcode + "','" + txtSubSectionName.Text + "')";
                        objdata.RptEmployeeMultipleDetails(query);
                    }
                    else
                    {
                        SaveMode = "Error";
                    }
                }

                if (SaveMode == "Insert")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Sub Section Saved Successfully');", true);
                }
                else if (SaveMode == "Update")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Sub Section Updated Successfully');", true);
                }
                else if (SaveMode == "Error")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Sub Section Details Already Exsits');", true);
                }
                Load_SubSection();
                Clear_SubSection();
            }
            catch (Exception)
            {

                throw;
            }
        }
    }

    protected void btnSubSectionClr_Click(object sender, EventArgs e)
    {
        Clear_SubSection();
    }
    protected void btngradeClr_Click(object sender, EventArgs e)
    {
        Clear_Grade();
    }
    protected void btnPolicyClr_Click(object sender, EventArgs e)
    {

        Clear_Policy();
    }
    protected void btnTrainClr_Click(object sender, EventArgs e)
    {

        Clear_Train();
    }
    protected void btnReasonClr_Click(object sender, EventArgs e)
    {

        Clear_Reason();
    }

    private void Clear_SubSection()
    {
        txtSubSectionName.Text = "";
        btnSubSectionSave.Text = "Save";
        Load_SubSection();
    }

    private void Clear_Grade()
    {
        txtgrade.Text = "";
        btngradesave.Text = "Save";
        Load_Grade();
    }

    private void Clear_Policy()
    {
        txtPolicy.Text = "";
        btnPolysave.Text = "Save";
        Load_Policy();
    }
    private void Clear_Train()
    {
        txttrain.Text = "";
        btnTraindsave.Text = "Save";
        Load_Training();
    }

    private void Clear_Reason()
    {
        txtReason.Text = "";
        btnReasonSave.Text = "Save";
        Load_Reason();
    }

    private void Clear_ALWCategory()
    {
        txtALWCateName.Text = "";
        btnALWCateNameSave.Text = "Save";
        Load_Data_ALWCategory();
    }

    protected void btnDeleteEnquirySubSection_Grid_Command(object sender, CommandEventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;

        RRights_Check = CommonClass_Function.DeleteRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Category Master");

        if (RRights_Check == false)
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to delete...');", true);
        }
        if (!EErrFlag)
        {
            try
            {
                SSQL = "";
                DataTable DT = new DataTable();

                SSQL = "Select * from MstSubSection where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and Auto_ID='" + e.CommandName.ToString() + "'";

                DT = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT.Rows.Count > 0)
                {
                    string SubSection = DT.Rows[0]["SubSection"].ToString();

                    TransactionNoGenerate Entry_Log = new TransactionNoGenerate();

                    Entry_Log.Entry_Log_Save(SessionCcode, SessionLcode, SessionUserName, SubSection, "", "Master - Sub Section", "", "", "Delete");

                    SSQL = "Delete from MstSubSection where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and Auto_ID='" + e.CommandName.ToString() + "'";
                    objdata.RptEmployeeMultipleDetails(SSQL);
                    Load_SubSection();
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
    protected void btnDeleteEnquiryGrade_Grid_Command(object sender, CommandEventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;

        RRights_Check = CommonClass_Function.DeleteRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Category Master");

        if (RRights_Check == false)
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to delete...');", true);
        }

        if (!EErrFlag)
        {

            SSQL = "";
            DataTable DT = new DataTable();

            SSQL = "Select * From MstGrade where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and GradeID='" + e.CommandName.ToString() + "'";

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT.Rows.Count > 0)
            {
                string Grade = DT.Rows[0]["Grade"].ToString();

                TransactionNoGenerate Entry_Log = new TransactionNoGenerate();

                Entry_Log.Entry_Log_Save(SessionCcode, SessionLcode, SessionUserName, Grade, "", "Master - Grade", "", "", "Delete");

                SSQL = "Delete from MstGrade where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and GradeID='" + e.CommandName.ToString() + "'";
                objdata.RptEmployeeMultipleDetails(SSQL);
                Load_Grade();
            }
        }
    }

    protected void btnDeleteEnquiryPolicy_Grid_Command(object sender, CommandEventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;

        RRights_Check = CommonClass_Function.DeleteRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Category Master");

        if (RRights_Check == false)
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to delete...');", true);
        }

        if (!EErrFlag)
        {
            SSQL = "";
            DataTable DT = new DataTable();

            SSQL = "Select * from MstPolicy where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and PolicyID='" + e.CommandName.ToString() + "'";

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT.Rows.Count > 0)
            {
                string Policy = DT.Rows[0]["Policy"].ToString();

                TransactionNoGenerate Entry_Log = new TransactionNoGenerate();

                Entry_Log.Entry_Log_Save(SessionCcode, SessionLcode, SessionUserName, Policy, "", "Master - Policy", "", "", "Delete");

                SSQL = "Delete from MstPolicy where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and PolicyID='" + e.CommandName.ToString() + "'";
                objdata.RptEmployeeMultipleDetails(SSQL);
                Load_Policy();
            }
        }
    }

    protected void btnDeleteEnquiryTraining_Grid_Command(object sender, CommandEventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;

        RRights_Check = CommonClass_Function.DeleteRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Category Master");

        if (RRights_Check == false)
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to delete...');", true);
        }

        if (!EErrFlag)
        {
            SSQL = "";
            DataTable DT = new DataTable();

            SSQL = "Select * from MstTraining where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and TrainID='" + e.CommandName.ToString() + "'";

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT.Rows.Count > 0)
            {
                string Training = DT.Rows[0]["Training"].ToString();

                TransactionNoGenerate Entry_Log = new TransactionNoGenerate();

                Entry_Log.Entry_Log_Save(SessionCcode, SessionLcode, SessionUserName, Training, "", "Master - Training", "", "", "Delete");

                SSQL = "Delete from MstTraining where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and TrainID='" + e.CommandName.ToString() + "'";

                objdata.RptEmployeeMultipleDetails(SSQL);
                Load_Training();
            }
        }
    }
    protected void btnDeleteEnquiryReason_Grid_Command(object sender, CommandEventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;

        RRights_Check = CommonClass_Function.DeleteRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Category Master");

        if (RRights_Check == false)
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to delete...');", true);
        }

        if (!EErrFlag)
        {
            SSQL = "";

            DataTable DT = new DataTable();

            SSQL = "Select * from MstResignReason where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and ReasonID='" + e.CommandName.ToString() + "'";

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT.Rows.Count > 0)
            {
                string Reason = DT.Rows[0]["Reason"].ToString();

                TransactionNoGenerate Entry_Log = new TransactionNoGenerate();

                Entry_Log.Entry_Log_Save(SessionCcode, SessionLcode, SessionUserName, Reason, "", "Master - Reason", "", "", "Delete");

                SSQL = "Delete from MstResignReason where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and ReasonID='" + e.CommandName.ToString() + "'";
                objdata.RptEmployeeMultipleDetails(SSQL);
                Load_Reason();
            }
        }
    }


    protected void btnDeleteEnquiryCate_Grid_Command(object sender, CommandEventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;

        RRights_Check = CommonClass_Function.DeleteRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Category Master");

        if (RRights_Check == false)
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to delete...');", true);
        }

        if (!EErrFlag)
        {
            SSQL = "";

            DataTable DT = new DataTable();

            SSQL = "Select * from Mst_ALWLeave_Cate where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
            SSQL = SSQL + " And ID='" + e.CommandName.ToString() + "'";

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT.Rows.Count > 0)
            {
                string Reason = DT.Rows[0]["Category"].ToString();

                TransactionNoGenerate Entry_Log = new TransactionNoGenerate();

                Entry_Log.Entry_Log_Save(SessionCcode, SessionLcode, SessionUserName, Reason, "", "Master - ALWCategory", "", "", "Delete");

                SSQL = "Delete from Mst_ALWLeave_Cate where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " and ID='" + e.CommandName.ToString() + "'";

                objdata.RptEmployeeMultipleDetails(SSQL);

                Load_Data_ALWCategory();
            }
        }
    }
    protected void btngradesave_Click(object sender, EventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;

        RRights_Check = CommonClass_Function.AddRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Category Master");

        if (RRights_Check == false)
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Add...');", true);
        }
        if (!EErrFlag)
        {
            try
            {
                string query = "";
                DataTable DT_Check = new DataTable();
                string SaveMode = "Insert";
                bool ErrFlag = false;

                TransactionNoGenerate Entry_Log = new TransactionNoGenerate();

                if (btnDivSave.Text == "Save")
                {
                    query = "Select * from MstGrade where Grade='" + txtgrade.Text.ToUpper() + "' And Ccode='" + SessionCcode + "' And LCode='" + SessionLcode + "'";
                    DT_Check = objdata.RptEmployeeMultipleDetails(query);

                    if (DT_Check.Rows.Count == 0)
                    {
                        Entry_Log.Entry_Log_Save(SessionCcode, SessionLcode, SessionUserName, txtgrade.Text, "", "Master - Work Load", "", "", "Add");

                        SaveMode = "Insert";
                        query = "Insert Into MstGrade(CCode,Lcode,Grade)";
                        query = query + " Values ('" + SessionCcode + "','" + SessionLcode + "','" + txtgrade.Text.ToUpper() + "')";
                        objdata.RptEmployeeMultipleDetails(query);
                    }
                    else
                    {
                        SaveMode = "Error";
                    }
                }

                if (SaveMode == "Insert")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Work Load Saved Successfully');", true);
                }
                else if (SaveMode == "Update")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Work Load Updated Successfully');", true);
                }
                else if (SaveMode == "Error")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Work Load Details Already Exsits');", true);
                }
                Load_Grade();
                Clear_Grade();
            }
            catch (Exception)
            {

                throw;
            }
        }
    }

    protected void btnPolicysave_Click(object sender, EventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;

        RRights_Check = CommonClass_Function.AddRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Category Master");

        if (RRights_Check == false)
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Add...');", true);
        }
        if (!EErrFlag)
        {
            try
            {
                string query = "";
                DataTable DT_Check = new DataTable();
                string SaveMode = "Insert";
                bool ErrFlag = false;

                TransactionNoGenerate Entry_Log = new TransactionNoGenerate();

                if (btnDivSave.Text == "Save")
                {
                    query = "Select * from MstPolicy where Policy='" + txtPolicy.Text.ToUpper() + "' And Ccode='" + SessionCcode + "' And LCode='" + SessionLcode + "'";
                    DT_Check = objdata.RptEmployeeMultipleDetails(query);

                    if (DT_Check.Rows.Count == 0)
                    {
                        Entry_Log.Entry_Log_Save(SessionCcode, SessionLcode, SessionUserName, txtPolicy.Text, "", "Master - Policy", "", "", "Add");

                        SaveMode = "Insert";
                        query = "Insert Into MstPolicy(CCode,Lcode,Policy)";
                        query = query + " Values ('" + SessionCcode + "','" + SessionLcode + "','" + txtPolicy.Text.ToUpper() + "')";
                        objdata.RptEmployeeMultipleDetails(query);
                    }
                    else
                    {
                        SaveMode = "Error";
                    }
                }

                if (SaveMode == "Insert")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Policy Saved Successfully');", true);
                }
                else if (SaveMode == "Update")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Policy Updated Successfully');", true);
                }
                else if (SaveMode == "Error")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Policy Details Already Exsits');", true);
                }
                Load_Policy();
                Clear_Policy();
            }
            catch (Exception)
            {

                throw;
            }
        }
    }

    protected void btnTrainsave_Click(object sender, EventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;

        RRights_Check = CommonClass_Function.AddRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Category Master");

        if (RRights_Check == false)
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Add...');", true);
        }
        if (!EErrFlag)
        {
            try
            {
                string query = "";
                DataTable DT_Check = new DataTable();
                string SaveMode = "Insert";
                bool ErrFlag = false;

                TransactionNoGenerate Entry_Log = new TransactionNoGenerate();

                if (btnDivSave.Text == "Save")
                {
                    query = "Select * from MstTraining where Training='" + txttrain.Text.ToUpper() + "' And Ccode='" + SessionCcode + "' And LCode='" + SessionLcode + "'";
                    DT_Check = objdata.RptEmployeeMultipleDetails(query);

                    if (DT_Check.Rows.Count == 0)
                    {
                        Entry_Log.Entry_Log_Save(SessionCcode, SessionLcode, SessionUserName, txttrain.Text, "", "Master - Training", "", "", "Add");

                        SaveMode = "Insert";
                        query = "Insert Into MstTraining(CCode,Lcode,Training)";
                        query = query + " Values ('" + SessionCcode + "','" + SessionLcode + "','" + txttrain.Text.ToUpper() + "')";
                        objdata.RptEmployeeMultipleDetails(query);
                    }
                    else
                    {
                        SaveMode = "Error";
                    }
                }

                if (SaveMode == "Insert")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Training Saved Successfully');", true);
                }
                else if (SaveMode == "Update")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Training Updated Successfully');", true);
                }
                else if (SaveMode == "Error")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Training Details Already Exsits');", true);
                }
                Load_Training();
                Clear_Train();
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
    protected void btnReasonSave_Click(object sender, EventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;

        RRights_Check = CommonClass_Function.AddRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Category Master");

        if (RRights_Check == false)
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Add...');", true);
        }
        if (!EErrFlag)
        {
            try
            {
                string query = "";
                DataTable DT_Check = new DataTable();
                string SaveMode = "Insert";
                bool ErrFlag = false;

                TransactionNoGenerate Entry_Log = new TransactionNoGenerate();

                if (btnDivSave.Text == "Save")
                {
                    query = "Select * from MstResignReason where Reason='" + txtReason.Text.ToUpper() + "' And Ccode='" + SessionCcode + "' And LCode='" + SessionLcode + "'";
                    DT_Check = objdata.RptEmployeeMultipleDetails(query);

                    if (DT_Check.Rows.Count == 0)
                    {
                        Entry_Log.Entry_Log_Save(SessionCcode, SessionLcode, SessionUserName, txtReason.Text, "", "Master - Reason", "", "", "Add");

                        SaveMode = "Insert";
                        query = "Insert Into MstResignReason(CCode,Lcode,Reason)";
                        query = query + " Values ('" + SessionCcode + "','" + SessionLcode + "','" + txtReason.Text.ToUpper() + "')";
                        objdata.RptEmployeeMultipleDetails(query);
                    }
                    else
                    {
                        SaveMode = "Error";
                    }
                }

                if (SaveMode == "Insert")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Reason Saved Successfully');", true);
                }
                else if (SaveMode == "Update")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Reason Updated Successfully');", true);
                }
                else if (SaveMode == "Error")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Reason Details Already Exsits');", true);
                }
                Load_Reason();
                Clear_Reason();
            }
            catch (Exception)
            {

                throw;
            }
        }
    }

    protected void btnDeptDownload_Click(object sender, EventArgs e)
    {
        try
        {
            string SSQL = "";
            DataTable DT = new DataTable();

            SSQL = " Select LocCode,DeptName from Department_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT.Rows.Count > 0)
            {
                grid.DataSource = DT;
                grid.DataBind();
                string attachment = "attachment;filename=Department_Master_" + DateTime.Now.ToString("mmss") + ".xls";
                Response.ClearContent();
                Response.AddHeader("content-disposition", attachment);
                Response.ContentType = "application/ms-excel";
                grid.HeaderStyle.Font.Bold = true;
                System.IO.StringWriter stw = new System.IO.StringWriter();
                HtmlTextWriter htextw = new HtmlTextWriter(stw);
                grid.RenderControl(htextw);
                Response.Write("<table>");

                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='2' align ='center'>");
                Response.Write("<a style=\"font-weight:bold\">PREMIER LIMITED</a>");
                Response.Write("</td>");
                Response.Write("</tr>");

                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='2' align ='center'>");
                Response.Write("<a style=\"font-weight:bold\">" + SessionLcode + "</a>");
                Response.Write("</td>");
                Response.Write("</tr>");

                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='2' align ='center'>");
                Response.Write("<a style=\"font-weight:bold\">Department Master</a>");
                Response.Write("</td>");
                Response.Write("</tr>");

                Response.Write("</table>");
                Response.Write(stw.ToString());
                Response.End();
                Response.Clear();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('No Records.....');", true);
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void btnDesgDownload_Click(object sender, EventArgs e)
    {
        try
        {
            string SSQL = "";
            DataTable DT = new DataTable();

            SSQL = " Select DeptName,DesignName from Designation_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT.Rows.Count > 0)
            {
                grid.DataSource = DT;
                grid.DataBind();
                string attachment = "attachment;filename=Designation_Master_" + DateTime.Now.ToString("mmss") + ".xls";
                Response.ClearContent();
                Response.AddHeader("content-disposition", attachment);
                Response.ContentType = "application/ms-excel";
                grid.HeaderStyle.Font.Bold = true;
                System.IO.StringWriter stw = new System.IO.StringWriter();
                HtmlTextWriter htextw = new HtmlTextWriter(stw);
                grid.RenderControl(htextw);
                Response.Write("<table>");

                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='2' align ='center'>");
                Response.Write("<a style=\"font-weight:bold\">PREMIER LIMITED</a>");
                Response.Write("</td>");
                Response.Write("</tr>");

                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='2' align ='center'>");
                Response.Write("<a style=\"font-weight:bold\">" + SessionLcode + "</a>");
                Response.Write("</td>");
                Response.Write("</tr>");

                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='2' align ='center'>");
                Response.Write("<a style=\"font-weight:bold\">Designation Master</a>");
                Response.Write("</td>");
                Response.Write("</tr>");

                Response.Write("</table>");
                Response.Write(stw.ToString());
                Response.End();
                Response.Clear();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('No Records.....');", true);
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void btnWagesDownload_Click(object sender, EventArgs e)
    {
        try
        {
            string SSQL = "";
            DataTable DT = new DataTable();

            SSQL = " Select EmpType[WagesType],Case When EmpCategory='1' Then 'STAFF' Else 'WORKER' End [Category] from MstEmployeeType ";
            SSQL = SSQL + " Where CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";



            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT.Rows.Count > 0)
            {
                grid.DataSource = DT;
                grid.DataBind();
                string attachment = "attachment;filename=WagesType_Master_" + DateTime.Now.ToString("mmss") + ".xls";
                Response.ClearContent();
                Response.AddHeader("content-disposition", attachment);
                Response.ContentType = "application/ms-excel";
                grid.HeaderStyle.Font.Bold = true;
                System.IO.StringWriter stw = new System.IO.StringWriter();
                HtmlTextWriter htextw = new HtmlTextWriter(stw);
                grid.RenderControl(htextw);
                Response.Write("<table>");

                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='2' align ='center'>");
                Response.Write("<a style=\"font-weight:bold\">PREMIER LIMITED</a>");
                Response.Write("</td>");
                Response.Write("</tr>");

                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='2' align ='center'>");
                Response.Write("<a style=\"font-weight:bold\">" + SessionLcode + "</a>");
                Response.Write("</td>");
                Response.Write("</tr>");

                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='2' align ='center'>");
                Response.Write("<a style=\"font-weight:bold\">Wages Type Master</a>");
                Response.Write("</td>");
                Response.Write("</tr>");

                Response.Write("</table>");
                Response.Write(stw.ToString());
                Response.End();
                Response.Clear();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('No Records.....');", true);
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void btnDivDownload_Click(object sender, EventArgs e)
    {
        try
        {
            string SSQL = "";
            DataTable DT = new DataTable();

            SSQL = " Select LocCode,Division[DivisionName] from Division_Master ";
            SSQL = SSQL + " Where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT.Rows.Count > 0)
            {
                grid.DataSource = DT;
                grid.DataBind();
                string attachment = "attachment;filename=Division_Master_" + DateTime.Now.ToString("mmss") + ".xls";
                Response.ClearContent();
                Response.AddHeader("content-disposition", attachment);
                Response.ContentType = "application/ms-excel";
                grid.HeaderStyle.Font.Bold = true;
                System.IO.StringWriter stw = new System.IO.StringWriter();
                HtmlTextWriter htextw = new HtmlTextWriter(stw);
                grid.RenderControl(htextw);
                Response.Write("<table>");

                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='2' align ='center'>");
                Response.Write("<a style=\"font-weight:bold\">PREMIER LIMITED</a>");
                Response.Write("</td>");
                Response.Write("</tr>");

                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='2' align ='center'>");
                Response.Write("<a style=\"font-weight:bold\">" + SessionLcode + "</a>");
                Response.Write("</td>");
                Response.Write("</tr>");

                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='2' align ='center'>");
                Response.Write("<a style=\"font-weight:bold\">Division Master</a>");
                Response.Write("</td>");
                Response.Write("</tr>");

                Response.Write("</table>");
                Response.Write(stw.ToString());
                Response.End();
                Response.Clear();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('No Records.....');", true);
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void btnSubSectionDownload_Click(object sender, EventArgs e)
    {
        try
        {
            string SSQL = "";
            DataTable DT = new DataTable();

            SSQL = " Select LCode,SubSection[SubSectionName] from MstSubSection ";
            SSQL = SSQL + " Where CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT.Rows.Count > 0)
            {
                grid.DataSource = DT;
                grid.DataBind();
                string attachment = "attachment;filename=SubSection_Master_" + DateTime.Now.ToString("mmss") + ".xls";
                Response.ClearContent();
                Response.AddHeader("content-disposition", attachment);
                Response.ContentType = "application/ms-excel";
                grid.HeaderStyle.Font.Bold = true;
                System.IO.StringWriter stw = new System.IO.StringWriter();
                HtmlTextWriter htextw = new HtmlTextWriter(stw);
                grid.RenderControl(htextw);
                Response.Write("<table>");

                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='2' align ='center'>");
                Response.Write("<a style=\"font-weight:bold\">PREMIER LIMITED</a>");
                Response.Write("</td>");
                Response.Write("</tr>");

                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='2' align ='center'>");
                Response.Write("<a style=\"font-weight:bold\">" + SessionLcode + "</a>");
                Response.Write("</td>");
                Response.Write("</tr>");

                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='2' align ='center'>");
                Response.Write("<a style=\"font-weight:bold\">SubSection Master</a>");
                Response.Write("</td>");
                Response.Write("</tr>");

                Response.Write("</table>");
                Response.Write(stw.ToString());
                Response.End();
                Response.Clear();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('No Records.....');", true);
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void btnReasonDownload_Click(object sender, EventArgs e)
    {
        try
        {
            string SSQL = "";
            DataTable DT = new DataTable();

            SSQL = " Select LCode,Reason[ResignationReason] from MstResignReason ";
            SSQL = SSQL + " Where CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT.Rows.Count > 0)
            {
                grid.DataSource = DT;
                grid.DataBind();
                string attachment = "attachment;filename=Resignation_Reason_Master_" + DateTime.Now.ToString("mmss") + ".xls";
                Response.ClearContent();
                Response.AddHeader("content-disposition", attachment);
                Response.ContentType = "application/ms-excel";
                grid.HeaderStyle.Font.Bold = true;
                System.IO.StringWriter stw = new System.IO.StringWriter();
                HtmlTextWriter htextw = new HtmlTextWriter(stw);
                grid.RenderControl(htextw);
                Response.Write("<table>");

                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='2' align ='center'>");
                Response.Write("<a style=\"font-weight:bold\">PREMIER LIMITED</a>");
                Response.Write("</td>");
                Response.Write("</tr>");

                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='2' align ='center'>");
                Response.Write("<a style=\"font-weight:bold\">" + SessionLcode + "</a>");
                Response.Write("</td>");
                Response.Write("</tr>");

                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='2' align ='center'>");
                Response.Write("<a style=\"font-weight:bold\">Resignation Reason Master</a>");
                Response.Write("</td>");
                Response.Write("</tr>");

                Response.Write("</table>");
                Response.Write(stw.ToString());
                Response.End();
                Response.Clear();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('No Records.....');", true);
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void btnALWCateNameSave_Click(object sender, EventArgs e)
    {
        try
        {
            bool EErrFlag = false;
            bool RRights_Check = false;

            RRights_Check = CommonClass_Function.AddRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Category Master");

            if (RRights_Check == false)
            {
                EErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Add...');", true);
            }
            if (!EErrFlag)
            {
                try
                {
                    string query = "";
                    DataTable DT_Check = new DataTable();
                    string SaveMode = "Insert";
                    bool ErrFlag = false;

                    TransactionNoGenerate Entry_Log = new TransactionNoGenerate();

                    if (btnALWCateNameSave.Text == "Save")
                    {
                        query = "Select * from Mst_ALWLeave_Cate where Category='" + txtALWCateName.Text.ToUpper() + "' ";
                        query = query + " And CompCode='" + SessionCcode + "' And CompCode='" + SessionLcode + "'";

                        DT_Check = objdata.RptEmployeeMultipleDetails(query);

                        if (DT_Check.Rows.Count == 0)
                        {
                            Entry_Log.Entry_Log_Save(SessionCcode, SessionLcode, SessionUserName, txtALWCateName.Text, "", "Master - ALW Category", "", "", "Add");

                            SaveMode = "Insert";
                            query = "Insert Into Mst_ALWLeave_Cate(CompCode,LocCode,Category,Status,UserCode,UserName,CreateOn,CatType)";
                            query = query + " Values ('" + SessionCcode + "','" + SessionLcode + "','" + txtALWCateName.Text.ToUpper() + "',";
                            query = query + " 'Add','" + SessionUserID + "','" + SessionUserName + "',GetDate(),'" + txtCatType.SelectedValue + "')";

                            objdata.RptEmployeeMultipleDetails(query);
                        }
                        else
                        {
                            SaveMode = "Error";
                        }
                    }

                    if (SaveMode == "Insert")
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Category Saved Successfully');", true);
                    }
                    else if (SaveMode == "Update")
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Category Updated Successfully');", true);
                    }
                    else if (SaveMode == "Error")
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Category Details Already Exsits');", true);
                    }

                    Load_Data_ALWCategory();
                    Clear_ALWCategory();
                }
                catch (Exception)
                {

                    throw;
                }
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void btnALWCateNameClr_Click(object sender, EventArgs e)
    {
        try
        {
        }
        catch (Exception ex)
        {

        }
    }

    protected void btnALWCateNameDownload_Click(object sender, EventArgs e)
    {
        try
        {
            string SSQL = "";
            DataTable DT = new DataTable();

            SSQL = " Select LCode,Reason[ResignationReason] from MstResignReason ";
            SSQL = SSQL + " Where CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT.Rows.Count > 0)
            {
                grid.DataSource = DT;
                grid.DataBind();
                string attachment = "attachment;filename=Resignation_Reason_Master_" + DateTime.Now.ToString("mmss") + ".xls";
                Response.ClearContent();
                Response.AddHeader("content-disposition", attachment);
                Response.ContentType = "application/ms-excel";
                grid.HeaderStyle.Font.Bold = true;
                System.IO.StringWriter stw = new System.IO.StringWriter();
                HtmlTextWriter htextw = new HtmlTextWriter(stw);
                grid.RenderControl(htextw);
                Response.Write("<table>");

                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='2' align ='center'>");
                Response.Write("<a style=\"font-weight:bold\">PREMIER LIMITED</a>");
                Response.Write("</td>");
                Response.Write("</tr>");

                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='2' align ='center'>");
                Response.Write("<a style=\"font-weight:bold\">" + SessionLcode + "</a>");
                Response.Write("</td>");
                Response.Write("</tr>");

                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='2' align ='center'>");
                Response.Write("<a style=\"font-weight:bold\">Resignation Reason Master</a>");
                Response.Write("</td>");
                Response.Write("</tr>");

                Response.Write("</table>");
                Response.Write(stw.ToString());
                Response.End();
                Response.Clear();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('No Records.....');", true);
            }
        }
        catch (Exception ex)
        {

        }
    }


    protected void btnSaveDeptGrp_Click(object sender, EventArgs e)
    {
        try
        {
            bool EErrFlag = false;
            bool RRights_Check = false;

            RRights_Check = CommonClass_Function.AddRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Category Master");

            if (RRights_Check == false)
            {
                EErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Add...');", true);
            }
            if (!EErrFlag)
            {
                try
                {
                    string SSQL = "";
                    DataTable DT_Check = new DataTable();
                    string SaveMode = "Insert";
                    bool ErrFlag = false;

                    if (btnSaveDeptGrp.Text != "Update")
                    {
                        if (!ErrFlag)
                        {
                            TransactionNoGenerate TransNO = new TransactionNoGenerate();
                            string Auto_Transaction_No = TransNO.Auto_Generate_No_Numbering_Setup_Master(SessionCcode, SessionLcode, "Department Group", "3");
                            if (Auto_Transaction_No == "")
                            {
                                ErrFlag = true;
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Auto Generate Transaction No Error... Contact Server Admin');", true);
                            }
                            else
                            {
                                SessionTransNo = Auto_Transaction_No;
                            }
                        }
                    }

                    TransactionNoGenerate Entry_Log = new TransactionNoGenerate();

                    if (btnDivSave.Text == "Save")
                    {
                        SSQL = " Select * from Mst_DepartmentGroup where CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "' ";
                        SSQL = SSQL + " and DeptGrpName='" + txtDeptGroup.Text + "'";

                        DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_Check.Rows.Count == 0)
                        {
                            Entry_Log.Entry_Log_Save(SessionCcode, SessionLcode, SessionUserName, txtDeptGroup.Text, "", "Master - Department Group", "", "", "Add");

                            SaveMode = "Insert";

                            SSQL = "Insert Into Mst_DepartmentGroup(CCode,LCode,DeptGrpCode,DeptGrpName,Status,UserCode,UserName,";
                            SSQL = SSQL + " CreateOn) Values ('" + SessionCcode + "','" + SessionLcode + "','" + SessionTransNo + "',";
                            SSQL = SSQL + " '" + txtDeptGroup.Text + "','Add','" + SessionUserID + "','" + SessionUserName + "',";
                            SSQL = SSQL + " Getdate())";

                            objdata.RptEmployeeMultipleDetails(SSQL);
                        }
                        else
                        {
                            Entry_Log.Entry_Log_Save(SessionCcode, SessionLcode, SessionUserName, txtDeptGroup.Text, "", "Master - Department Group", "", "", "Update");

                            SaveMode = "Update";

                            SSQL = "Update Mst_DepartmentGroup Set DeptGrpName='" + txtDeptGroup.Text + "' Where Ccode='" + SessionCcode + "' ";
                            SSQL = SSQL + " And LCode='" + SessionLcode + "' and DeptGrpCode='" + SessionTransNo + "' ";

                            objdata.RptEmployeeMultipleDetails(SSQL);
                        }
                    }

                    if (SaveMode == "Insert")
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Saved Successfully');", true);
                    }
                    else if (SaveMode == "Update")
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Updated Successfully');", true);
                    }
                    else if (SaveMode == "Error")
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Details Already Exsits');", true);
                    }

                    Load_Data_Department_Group();
                    Clear_All_Field();
                }
                catch (Exception)
                {

                    throw;
                }
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void btnClearDeptGrp_Click(object sender, EventArgs e)
    {
        Clear_All_Field();
    }


    protected void btnGrdDelDeptGrp_Click(object sender, CommandEventArgs e)
    {
        try
        {
            bool EErrFlag = false;
            bool RRights_Check = false;

            RRights_Check = CommonClass_Function.DeleteRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "Category Master");

            if (RRights_Check == false)
            {
                EErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to delete...');", true);
            }

            if (!EErrFlag)
            {
                try
                {
                    string SSQL = "";
                    DataTable DT = new DataTable();
                    SSQL = "Select * from Mst_DepartmentGroup where Ccode='" + SessionCcode + "' and LCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " and DeptGrpCode='" + e.CommandName.ToString() + "'";

                    DT = objdata.RptEmployeeMultipleDetails(SSQL);

                    TransactionNoGenerate Entry_Log = new TransactionNoGenerate();

                    if (DT.Rows.Count != 0)
                    {
                        string State = DT.Rows[0]["DeptGrpName"].ToString();

                        Entry_Log.Entry_Log_Save(SessionCcode, SessionLcode, SessionUserName, State, "", "Master - State", "", "", "Delete");

                        SSQL = "Delete from Mst_DepartmentGroup where Ccode='" + SessionCcode + "' and LCode='" + SessionLcode + "' ";
                        SSQL = SSQL + " and DeptGrpCode='" + e.CommandName.ToString() + "'";

                        objdata.RptEmployeeMultipleDetails(SSQL);

                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Deleted Successfully');", true);

                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('State Not Found');", true);
                    }
                    Load_Data_Department_Group();
                }
                catch (Exception)
                {

                    throw;
                }
            }
        }
        catch (Exception ex)
        {

        }
    }
}
