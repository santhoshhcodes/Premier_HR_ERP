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
using System.IO;
using System.Data.OleDb;
using Payroll;
using OfficeOpenXml;
using OfficeOpenXml.Style;

public partial class HR_Master_HR_ELCredit_Mst : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();
    TransactionNoGenerate CommonClass_Function = new TransactionNoGenerate();

    string SessionCcode;
    string SessionLcode;
    string SessionUserID;
    string SessionUserName;
    string SessionRights;

    string MonthID;
    string Month;
    DataTable AutoDTable = new DataTable();
    DataTable DT = new DataTable();
    DataTable DT1 = new DataTable();
    DataTable DT2 = new DataTable();
    string SSQL;
    int count = 0;
    System.Web.UI.WebControls.DataGrid grid =
                        new System.Web.UI.WebControls.DataGrid();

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
            Page.Title = "PREMIER ::EL Credit";

            Fin_Year_Add();
            Load_Data_LeaveType();
            Load_Data_EmpDet();

            //if (SessionUserName == "admin")
            //{
            //    btnSave.Visible = true;
            //    btnUpload.Visible = true;
            //}
            //else
            //{
            //btnSave.Visible = false;
            //btnUpload.Visible = false;
            //}
        }

        Load_Data_EL_Credit();
        Load_TwoDates();
    }

    public void Fin_Year_Add()
    {
        int CurrentYear;


        CurrentYear = System.DateTime.Now.Year;

        ddlYear.Items.Clear();
        ddlYear.Items.Add("-Select-");
        for (int i = 0; i < 11; i++)
        {
            ddlYear.Items.Add(Convert.ToString(CurrentYear));
            CurrentYear = CurrentYear - 1;
        }

    }

    private void Load_Data_LeaveType()
    {
        try
        {
            string SSQL = "";
            DataTable DT = new DataTable();

            ddlleave.Items.Clear();

            SSQL = "Select LeaveType from Hr_leaveType where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
            SSQL = SSQL + " And Fixed=1";

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            ddlleave.DataSource = DT;

            DataRow dr = DT.NewRow();
            dr["LeaveType"] = "-Select-";

            DT.Rows.InsertAt(dr, 0);

            ddlleave.DataTextField = "LeaveType";
            ddlleave.DataValueField = "LeaveType";
            ddlleave.DataBind();
        }
        catch (Exception ex)
        {

        }
    }

    private void Load_Data_EmpDet()
    {
        try
        {
            string SSQL = "";
            DataTable DT = new DataTable();

            //Repeater1.DataSource = DT;
            //Repeater1.DataBind();

            txtEmpNo.Items.Clear();
            SSQL = "Select ExistingCode,(ExistingCode+' -> '+FirstName) as Emp from Employee_Mst where CompCode='" + SessionCcode + "' ";
            SSQL = SSQL + " And LocCode='" + SessionLcode + "' And IsActive='Yes'";
            DT = objdata.RptEmployeeMultipleDetails(SSQL);
            txtEmpNo.DataSource = DT;
            DataRow dr = DT.NewRow();
            dr["ExistingCode"] = "-Select-";
            dr["Emp"] = "-Select-";
            DT.Rows.InsertAt(dr, 0);
            txtEmpNo.DataTextField = "Emp";
            txtEmpNo.DataValueField = "ExistingCode";
            txtEmpNo.DataBind();
        }
        catch (Exception ex)
        {

        }
    }

    protected void txtEmpNo_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string SSQL = "";
            DataTable DT = new DataTable();

            SSQL = "Select FirstName from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
            SSQL = SSQL + " and Empno='" + txtEmpNo.SelectedValue + "' And IsActive='Yes'";

            DT = objdata.RptEmployeeMultipleDetails(SSQL);
            if (DT.Rows.Count > 0)
            {
                txtEmpName.Text = DT.Rows[0]["FirstName"].ToString();
            }
        }
        catch (Exception ex)
        {

        }

    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            string SSQL = "";
            DataTable DT = new DataTable();
            bool ErrFlag = false;

            bool RRights_Check = false;

            RRights_Check = CommonClass_Function.AddRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "EL Credit");

            if (RRights_Check == false)
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Add...');", true);
            }

            DataTable DT_NFH = new DataTable();

            if (ddlYear.SelectedValue == "-Select-")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the EL Year...');", true);
            }

            if (txtEmpNo.SelectedValue == "-Select-")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the Employee No...');", true);
            }

            if (txtEL_Credit_Days.Text == "-Select-")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the EL Days...');", true);
            }



            if (!ErrFlag)
            {
                TransactionNoGenerate Entry_Log = new TransactionNoGenerate();

                if (ddlleave.SelectedItem.Text == "Compensatory Off")
                {
                    if (btnSave.Text == "Save")
                    {
                        Entry_Log.Entry_Log_Save(SessionCcode, SessionLcode, SessionUserName, txtEmpNo.SelectedValue, txtCrDate.Text, "Master - " + ddlleave.SelectedItem.Text, "Both", "", "Add");

                        SSQL = "Insert into CF_Credit_Days_Mst (CompCode,LocCode,EL_Year,EmpNo,EL_Days,TransDate,Reason) ";
                        SSQL = SSQL + " Values ('" + SessionCcode + "','" + SessionLcode + "','" + ddlYear.SelectedValue + "',";
                        SSQL = SSQL + " '" + txtEmpNo.SelectedValue + "','" + txtEL_Credit_Days.Text + "', '" + txtCrDate.Text + "',";
                        SSQL = SSQL + " '" + txtReason.Text + "')";
                        objdata.RptEmployeeMultipleDetails(SSQL);

                        EL_Credit_Ledger_OP_Add();
                    }
                    else
                    {
                        Entry_Log.Entry_Log_Save(SessionCcode, SessionLcode, SessionUserName, txtEmpNo.SelectedValue, txtCrDate.Text, "Master - " + ddlleave.SelectedItem.Text, "Both", "", "Edit");

                        SSQL = "Update CF_Credit_Days_Mst set EL_Days='" + txtEL_Credit_Days.Text + "',Reason='" + txtReason.Text + "' ";
                        SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And EL_Year='" + ddlYear.SelectedValue + "' And EmpNo='" + txtEmpNo.SelectedValue + "'";
                        SSQL = SSQL + " and TransDate ='" + txtCrDate.Text + "'";
                        objdata.RptEmployeeMultipleDetails(SSQL);
                    }
                }
                else
                {
                    if (btnSave.Text == "Save")
                    {

                        Entry_Log.Entry_Log_Save(SessionCcode, SessionLcode, SessionUserName, txtEmpNo.SelectedValue, txtCrDate.Text, "Master - " + ddlleave.SelectedItem.Text, "Both", "", "Add");

                        SSQL = "Select * from EL_Credit_Days_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And EL_Year='" + ddlYear.SelectedValue + "' And EmpNo='" + txtEmpNo.SelectedValue + "' and ";
                        SSQL = SSQL + " LeaveType ='" + ddlleave.SelectedValue + "'";

                        DT_NFH = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_NFH.Rows.Count != 0)
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('This Employee was Already Registered');", true);
                        }
                        else
                        {
                            SSQL = "Insert into EL_Credit_Days_Mst (CompCode,LocCode,EL_Year,EmpNo,EL_Days,LeaveType) ";
                            SSQL = SSQL + " Values ('" + SessionCcode + "','" + SessionLcode + "','" + ddlYear.SelectedValue + "',";
                            SSQL = SSQL + " '" + txtEmpNo.SelectedValue + "','" + txtEL_Credit_Days.Text + "','" + ddlleave.SelectedValue + "')";
                            objdata.RptEmployeeMultipleDetails(SSQL);

                            EL_Credit_Ledger_OP_Add();

                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Saved Successfully...!');", true);
                        }
                    }
                    else if (btnSave.Text == "Update")
                    {
                        Entry_Log.Entry_Log_Save(SessionCcode, SessionLcode, SessionUserName, txtEmpNo.SelectedValue, txtCrDate.Text, "Master - " + ddlleave.SelectedItem.Text, "Both", "", "Edit");

                        SSQL = "Update EL_Credit_Days_Mst set EL_Days='" + txtEL_Credit_Days.Text + "' ";
                        SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And EL_Year='" + ddlYear.SelectedValue + "' And EmpNo='" + txtEmpNo.SelectedValue + "' ";
                        SSQL = SSQL + " And LeaveType='" + ddlleave.SelectedValue + "'";

                        objdata.RptEmployeeMultipleDetails(SSQL);

                        EL_Credit_Ledger_OP_Add();

                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Updated Successfully...!');", true);
                    }
                }
            }
            Load_Data_EL_Credit();
            Clear_All_Field();
        }
        catch (Exception ex)
        {

        }
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        Clear_All_Field();
    }

    private void Clear_All_Field()
    {
        //ddlYear.SelectedValue = "-Select-";
        txtEmpNo.SelectedValue = "-Select-";
        txtEL_Credit_Days.Text = "";
        txtEmpName.Text = "";
        btnSave.Text = "Save";
    }

    protected void GridDeleteEnquiryClick(object sender, CommandEventArgs e)
    {
        try
        {
            string SSQL = "";
            DataTable DT = new DataTable();

            bool RRights_Check = false;
            bool ErrFlag = false;

            RRights_Check = CommonClass_Function.DeleteRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "EL Credit");

            if (RRights_Check == false)
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights...');", true);
            }

            if (!ErrFlag)
            {
                SSQL = "Select * from EL_Credit_Days_Mst where EmpNo='" + e.CommandName.ToString() + "'";
                SSQL = SSQL + " And EL_Year='" + e.CommandArgument.ToString() + "' And CompCode='" + SessionCcode + "'";
                SSQL = SSQL + " And LocCode='" + SessionLcode + "'";
                DT = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT.Rows.Count != 0)
                {
                    string LeaveType = DT.Rows[0]["LeaveType"].ToString();

                    TransactionNoGenerate Entry_Log = new TransactionNoGenerate();

                    Entry_Log.Entry_Log_Save(SessionCcode, SessionLcode, SessionUserName, e.CommandName.ToString(), e.CommandArgument.ToString(), "Master - " + LeaveType, "Both", "", "Delete");

                    SSQL = "Delete from EL_Credit_Days_Mst where EmpNo='" + e.CommandName.ToString() + "'";
                    SSQL = SSQL + " And EL_Year='" + e.CommandArgument.ToString() + "' And CompCode='" + SessionCcode + "'";
                    SSQL = SSQL + " And LocCode='" + SessionLcode + "'";
                    objdata.RptEmployeeMultipleDetails(SSQL);

                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('EL Credit Details Deleted Successfully');", true);

                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('EL Credit Details Not Found');", true);
                }
                Load_Data_EL_Credit();
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void GridEditEnquiryClick(object sender, CommandEventArgs e)
    {
        try
        {
            string[] ELS = e.CommandArgument.ToString().Split(',');
            string SSQL = "";
            DataTable DT = new DataTable();
            DataTable DTS = new DataTable();

            bool RRights_Check = false;
            bool ErrFlag = false;

            RRights_Check = CommonClass_Function.ModifyRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "EL Credit");

            if (RRights_Check == false)
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights...');", true);
            }

            if (!ErrFlag)
            {
                SSQL = "Select * from EL_Credit_Days_Mst where EmpNo='" + e.CommandName.ToString() + "'";
                SSQL = SSQL + " And EL_Year='" + ELS[1] + "' And CompCode='" + SessionCcode + "'";
                SSQL = SSQL + " And LocCode='" + SessionLcode + "' And LeaveType='" + ELS[0] + "'";

                DT = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT.Rows.Count != 0)
                {
                    SSQL = "Select FirstName from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " and Empno='" + e.CommandName.ToString() + "' And IsActive='Yes'";

                    DTS = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DTS.Rows.Count > 0)
                    {
                        txtEmpName.Text = DTS.Rows[0]["FirstName"].ToString();
                    }
                    ddlYear.SelectedValue = DT.Rows[0]["EL_Year"].ToString();
                    ddlleave.SelectedValue = DT.Rows[0]["LeaveType"].ToString();
                    txtEmpNo.SelectedValue = DT.Rows[0]["EmpNo"].ToString();
                    txtEL_Credit_Days.Text = DT.Rows[0]["EL_Days"].ToString();

                    btnSave.Text = "Update";
                    btnSave.Visible = true;
                }
                else
                {
                    ddlYear.SelectedValue = "-Select-";
                    txtEmpNo.SelectedValue = "-Select-";
                    txtEL_Credit_Days.Text = "";
                    btnSave.Text = "Save";
                    btnSave.Visible = false;
                }
            }
        }
        catch (Exception ex)
        {

        }
    }

    private void Load_Data_EL_Credit()
    {
        try
        {
            string SSQL = "";
            DataTable DT = new DataTable();
            DataTable DT_V = new DataTable();

            if (ddlleave.SelectedItem.Text == "Casual Leave")
            {
                SSQL = " Select 'Casual Leave'[LeaveType],EM.FirstName[EmpName],EL.EL_Year,EL.EmpNo,ISNULL(Sum(EL.Add_Days),0)[EL_Days],";
                SSQL = SSQL + " ISNULL(Sum(EL.Add_Days),0)[OP_D],ISNULL(Sum(EL.Minus_Days),0)[T_D],";
                SSQL = SSQL + " ISNULL((Sum(EL.Add_Days)-Sum(EL.Minus_Days)),0)[CL_D],''[Reason],''[TransDate] From CL_Credit_Ledger_Det EL  ";
                SSQL = SSQL + " Inner Join Employee_Mst EM on EL.EmpNo=EM.ExistingCode and EM.CompCode=EL.CompCode and EM.LocCode=EL.LocCode ";
                SSQL = SSQL + " Where EL.EL_Year='" + ddlYear.SelectedValue + "' ";

                if (ddlMonth.SelectedItem.Text != "-Select-")
                {
                    SSQL = SSQL + " And Convert(Datetime,Trans_Date,103)<=Convert(Datetime,'" + txtTodate.Text + "',103)";
                }

                SSQL = SSQL + " And EM.CompCode='" + SessionCcode + "' and EM.LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " Group by EL.EL_Year,EL.EmpNo,EM.FirstName";
            }
            else if (ddlleave.SelectedItem.Text == "Compensatory Off")
            {
                SSQL = "Select 'Compensatory Off'[LeaveType],EM.FirstName[EmpName],CF.EL_Year,CF.EmpNo,CF.Add_Days[EL_Days],0[OP_D],0[T_D],0[CL_D],CF.Reason, ";
                SSQL = SSQL + " CF.Trans_Date_Str[TransDate] From CF_Credit_Ledger_Det CF ";
                SSQL = SSQL + " Inner join Employee_Mst EM on CF.EmpNo=EM.ExistingCode and EM.CompCode=CF.CompCode and EM.LocCode=CF.LocCode ";
                SSQL = SSQL + " Where EL_Year='" + ddlYear.SelectedValue + "' and Trans_Type='Opening' ";
                SSQL = SSQL + " And EM.CompCode='" + SessionCcode + "' and EM.LocCode='" + SessionLcode + "'";

            }
            else
            {
                SSQL = " Select EL.LeaveType,EM.FirstName[EmpName],EL.EL_Year,EL.EmpNo,ISNULL(Sum(EL.Add_Days),0) [EL_Days],";
                SSQL = SSQL + " ISNULL(Sum(EL.Add_Days),0)[OP_D],ISNULL(Sum(EL.Minus_Days),0)[T_D],ISNULL((Sum(EL.Add_Days)-Sum(EL.Minus_Days)),0)[CL_D], ";
                SSQL = SSQL + " ''[Reason],''[TransDate] From EL_Credit_Ledger_Det EL ";
                SSQL = SSQL + " Inner join Employee_Mst EM on EL.EmpNo=EM.ExistingCode and EM.CompCode=EL.CompCode and EM.LocCode=EL.LocCode ";
                SSQL = SSQL + " Where EL_Year='" + ddlYear.SelectedValue + "' ";

                if (ddlMonth.SelectedItem.Text != "-Select-")
                {
                    SSQL = SSQL + " And Convert(Datetime,Trans_Date,103)<=Convert(Datetime,'" + txtTodate.Text + "',103)";
                }

                if (ddlleave.SelectedItem.Text != "-Select-")
                {
                    SSQL = SSQL + " And EL.LeaveType='" + ddlleave.SelectedValue + "' ";
                }

                SSQL = SSQL + " And EM.CompCode='" + SessionCcode + "' and EM.LocCode='" + SessionLcode + "' ";
                SSQL = SSQL + " Group by EL.EL_Year,EL.EmpNo,EM.FirstName,EL.LeaveType ";
            }

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            Repeater1.DataSource = DT;
            Repeater1.DataBind();
        }
        catch (Exception ex)
        {

        }
    }

    protected void ddlYear_SelectedIndexChanged(object sender, EventArgs e)
    {
        Load_Data_EL_Credit();
    }

    private void EL_Credit_Ledger_OP_Add()
    {

        if (ddlleave.SelectedValue == "Compensatory Off")
        {
            string SSQL = "";
            DataTable DT_CF = new DataTable();
            string Trans_Date = "01/01/" + ddlYear.SelectedValue.ToString();

            SSQL = "Select * from CF_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
            SSQL = SSQL + " And EL_Year='" + ddlYear.SelectedValue + "' And EmpNo='" + txtEmpNo.SelectedValue + "' And Trans_Type='Opening'";
            SSQL = SSQL + " and Trans_Date_Str='" + txtCrDate.Text + "'";

            DT_CF = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT_CF.Rows.Count != 0)
            {
                SSQL = "Delete from CF_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                SSQL = SSQL + " And EL_Year='" + ddlYear.SelectedValue + "' And EmpNo='" + txtEmpNo.SelectedValue + "' And Trans_Type='Opening'";
                SSQL = SSQL + " and Trans_Date_Str='" + txtCrDate.Text + "'";
                objdata.RptEmployeeMultipleDetails(SSQL);
            }

            //insert Ledger Trans OP
            SSQL = "Insert Into CF_Credit_Ledger_Det(CompCode,LocCode,EL_Year,EmpNo,Trans_Type,Trans_Date,Trans_Date_Str,Add_Days,Minus_Days,Reason) ";
            SSQL = SSQL + " Values('" + SessionCcode + "','" + SessionLcode + "','" + ddlYear.SelectedValue + "','" + txtEmpNo.SelectedValue + "','Opening',";
            SSQL = SSQL + " '" + Convert.ToDateTime(txtCrDate.Text).ToString("yyyy-MM-dd") + "','" + txtCrDate.Text + "','" + txtEL_Credit_Days.Text + "','0',";
            SSQL = SSQL + " '" + txtReason.Text + "')";

            objdata.RptEmployeeMultipleDetails(SSQL);
        }
        else if (ddlleave.SelectedValue == "Casual Leave")
        {
            string SSQL = "";
            DataTable DT_EL = new DataTable();
            string Trans_Date = "01/01/" + ddlYear.SelectedValue.ToString();

            SSQL = "Select * from CL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
            SSQL = SSQL + " And EL_Year='" + ddlYear.SelectedValue + "' And EmpNo='" + txtEmpNo.SelectedValue + "' And Trans_Type='Opening'";
            DT_EL = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT_EL.Rows.Count != 0)
            {
                SSQL = "Delete from CL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                SSQL = SSQL + " And EL_Year='" + ddlYear.SelectedValue + "' And EmpNo='" + txtEmpNo.SelectedValue + "' And Trans_Type='Opening'";
                objdata.RptEmployeeMultipleDetails(SSQL);
            }

            //insert Ledger Trans OP
            SSQL = "Insert Into CL_Credit_Ledger_Det(CompCode,LocCode,EL_Year,EmpNo,Trans_Type,Trans_Date,Trans_Date_Str,Add_Days,Minus_Days) ";
            SSQL = SSQL + " Values('" + SessionCcode + "','" + SessionLcode + "','" + ddlYear.SelectedValue + "','" + txtEmpNo.SelectedValue + "',";
            SSQL = SSQL + " 'Opening',Convert(Datetime,'" + Trans_Date + "',103),'" + Trans_Date + "','" + txtEL_Credit_Days.Text + "','0')";

            objdata.RptEmployeeMultipleDetails(SSQL);
        }
        else
        {
            string SSQL = "";
            DataTable DT_EL = new DataTable();
            string Trans_Date = "01/01/" + ddlYear.SelectedValue.ToString();

            SSQL = "Select * from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
            SSQL = SSQL + " And EL_Year='" + ddlYear.SelectedValue + "' And EmpNo='" + txtEmpNo.SelectedValue + "' And Trans_Type='Opening' ";
            SSQL = SSQL + " And LeaveType='" + ddlleave.SelectedItem.Text + "'";

            DT_EL = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT_EL.Rows.Count != 0)
            {
                SSQL = "Delete from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                SSQL = SSQL + " And EL_Year='" + ddlYear.SelectedValue + "' And EmpNo='" + txtEmpNo.SelectedValue + "' And Trans_Type='Opening'";
                SSQL = SSQL + " And LeaveType='" + ddlleave.SelectedItem.Text + "'";

                objdata.RptEmployeeMultipleDetails(SSQL);
            }

            //insert Ledger Trans OP

            SSQL = "Insert Into EL_Credit_Ledger_Det(CompCode,LocCode,EL_Year,EmpNo,Trans_Type,Trans_Date,Trans_Date_Str,Add_Days,Minus_Days,LeaveType) ";
            SSQL = SSQL + " Values('" + SessionCcode + "', '" + SessionLcode + "', '" + ddlYear.SelectedValue + "', '" + txtEmpNo.SelectedValue + "', ";
            SSQL = SSQL + " 'Opening',Convert(Datetime,'" + Trans_Date + "',103),'" + Trans_Date + "','" + txtEL_Credit_Days.Text + "',";
            SSQL = SSQL + " '0','" + ddlleave.SelectedItem.Text + "')";

            objdata.RptEmployeeMultipleDetails(SSQL);
        }
    }

    protected void btnDownload_Click(object sender, EventArgs e)
    {
        try
        {

            bool ErrFlg = false;

            if (ddlYear.SelectedValue == "-Select-")
            {
                ErrFlg = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Year is Empty...');", true);
            }

            if (ddlleave.SelectedValue == "-Select-")
            {
                ErrFlg = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Leave Type is Empty...');", true);
            }

            if (!ErrFlg)
            {
                ExcelPackage.LicenseContext = LicenseContext.Commercial;
                ExcelPackage excel = new ExcelPackage();
                var workSheet = excel.Workbook.Worksheets.Add("Sheet1");
                workSheet.TabColor = System.Drawing.Color.Black;
                workSheet.DefaultRowHeight = 12;
                //Header of table  
                //  
                workSheet.Row(1).Height = 20;
                workSheet.Row(1).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                workSheet.Row(1).Style.Font.Bold = true;

                workSheet.Cells[1, 1].Value = "ExistingCode";
                workSheet.Cells[1, 2].Value = "FirstName";
                workSheet.Cells[1, 3].Value = "Opening_Days";
                workSheet.Cells[1, 4].Value = "Leave_Type(" + ddlleave.SelectedValue + ")";

                workSheet.Column(1).AutoFit();
                workSheet.Column(2).AutoFit();
                workSheet.Column(3).AutoFit();
                workSheet.Column(4).AutoFit();

                string excelName = "Opening_Leave_Days_Upload_" + Convert.ToDateTime(DateTime.Now).ToString("mmss");
                using (var memoryStream = new MemoryStream())
                {
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("content-disposition", "attachment; filename=" + excelName + ".xlsx");
                    excel.SaveAs(memoryStream);
                    memoryStream.WriteTo(Response.OutputStream);
                    Response.Flush();
                    Response.End();
                }
            }
        }
        catch (Exception ex)
        {
        }
    }

    protected void btnDownloadOld_Click(object sender, EventArgs e)
    {
        try
        {

            if (ddlYear.SelectedValue == "-Select-")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select the Year');", true);
            }
            else
            {
                string staff_lab = "";
                string Employee_Type = "";
                string SSQL = "";
                DataTable dt = new DataTable();
                SSQL = "";
                SSQL = SSQL + " Select EM.EmpNo,(EM.FirstName) as EmpName,(EM.MachineID) as MachineNo,(EM.ExistingCode) as ExisistingCode,";
                SSQL = SSQL + " (DM.DeptName) as DepartmentNm from Employee_Mst EM inner join Department_Mst DM on EM.DeptCode=DM.DeptCode ";
                SSQL = SSQL + " Where EM.LocCode='" + SessionLcode + "' and EM.CompCode='" + SessionCcode + "' and EM.IsActive='Yes'";
                SSQL = SSQL + " Order by EM.ExistingCode Asc";

                dt = objdata.RptEmployeeMultipleDetails(SSQL);

                gvEmp.DataSource = dt;
                gvEmp.DataBind();

                if (dt.Rows.Count > 0)
                {
                    string attachment = "attachment;filename=EL_Upload.xls";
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

    protected void btnUpload_Click(object sender, EventArgs e)
    {
        try
        {
            bool ErrFlg = false;

            bool RRights_Check = false;

            RRights_Check = CommonClass_Function.AddRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "EL Credit");

            if (RRights_Check == false)
            {
                ErrFlg = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Add...');", true);
            }

            if (ddlYear.SelectedValue == "-Select-")
            {
                ErrFlg = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Year is Empty...');", true);
            }

            if (ddlleave.SelectedValue == "-Select-")
            {
                ErrFlg = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Leave Type is Empty...');", true);
            }

            if (!ErrFlg)
            {
                if (ddlleave.SelectedValue == "ALW Leave")
                {
                    string _pathToSave = "/Upload/Purchase_Rquest/";

                    if (FileUpload.HasFile)
                    {

                        if (!Directory.Exists(Server.MapPath(_pathToSave)))
                        {
                            Directory.CreateDirectory(Server.MapPath(_pathToSave));
                        }
                        FileUpload.SaveAs(Server.MapPath(_pathToSave + FileUpload.FileName));

                    }

                    if (!ErrFlg)
                    {
                        DataRow dr;
                        DataTable DT = new DataTable();
                        if (Path.GetExtension(FileUpload.FileName) == ".xlsx")
                        {
                            ExcelPackage.LicenseContext = LicenseContext.Commercial;
                            ExcelPackage package = new ExcelPackage(FileUpload.FileContent);

                            ExcelWorksheet workSheet = package.Workbook.Worksheets.First();

                            foreach (var firstRowCell in workSheet.Cells[1, 1, 1, workSheet.Dimension.End.Column])
                            {
                                DT.Columns.Add(firstRowCell.Text);
                            }
                            for (var rowNumber = 2; rowNumber <= workSheet.Dimension.End.Row; rowNumber++)
                            {
                                var row = workSheet.Cells[rowNumber, 1, rowNumber, workSheet.Dimension.End.Column];
                                var newRow = DT.NewRow();
                                foreach (var cell in row)
                                {
                                    newRow[cell.Start.Column - 1] = cell.Text;
                                }
                                DT.Rows.Add(newRow);
                            }
                        }

                        string SSQL = "";

                        if (DT.Rows.Count > 0)
                        {
                            DataTable DT_PO = new DataTable();

                            //Excel Validation  
                            for (int i = 0; i < DT.Rows.Count; i++)
                            {
                                DataTable DT_RefNo = new DataTable();

                                SSQL = "Select * from Employee_Mst where Compcode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'   ";
                                SSQL = SSQL + " And ExistingCode ='" + DT.Rows[i]["ExistingCode"].ToString() + "' and IsActive='Yes' and CatName <> 'STAFF' ";

                                DT_RefNo = objdata.RptEmployeeMultipleDetails(SSQL);

                                if (DT_RefNo.Rows.Count > 0)
                                {

                                }
                                else
                                {
                                    ErrFlg = true;
                                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('" + DT.Rows[i]["ExistingCode"].ToString() + " is Not Active...');", true);
                                }
                            }

                            //Add Grid
                            if (!ErrFlg)
                            {
                                for (int i = 0; i < DT.Rows.Count; i++)
                                {
                                    string EmpNo = DT.Rows[i]["ExistingCode"].ToString();
                                    string EL_Days_OP = DT.Rows[i]["Opening_Days"].ToString();
                                    string LeaveType = DT.Rows[i]["Leave_Type(" + ddlleave.SelectedValue + ")"].ToString();

                                    DataTable DT_NFH = new DataTable();

                                    if (LeaveType == "Compensatory Off")
                                    {
                                    }
                                    else
                                    {
                                        SSQL = "Select * from EL_Credit_Days_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " And EL_Year='" + ddlYear.SelectedValue + "' And EmpNo='" + EmpNo + "' and LeaveType='" + LeaveType + "'";
                                        DT_NFH = objdata.RptEmployeeMultipleDetails(SSQL);

                                        if (DT_NFH.Rows.Count != 0)
                                        {
                                            //Update
                                            SSQL = "Delete from EL_Credit_Days_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                            SSQL = SSQL + " And EL_Year='" + ddlYear.SelectedValue + "' And EmpNo='" + EmpNo + "' ";
                                            SSQL = SSQL + " And LeaveType='" + LeaveType + "' ";

                                            objdata.RptEmployeeMultipleDetails(SSQL);
                                        }

                                        SSQL = "Insert into EL_Credit_Days_Mst(CompCode,LocCode,EL_Year,EmpNo,EL_Days,LeaveType,CreateOn,UserId,";
                                        SSQL = SSQL + " UserName,Remarks) Values ('" + SessionCcode + "','" + SessionLcode + "', ";
                                        SSQL = SSQL + " '" + ddlYear.SelectedValue + "','" + EmpNo + "','" + EL_Days_OP + "','" + LeaveType + "',";
                                        SSQL = SSQL + " Getdate(),'" + SessionUserID + "','" + SessionUserName + "','Upload')";

                                        objdata.RptEmployeeMultipleDetails(SSQL);


                                        DataTable DT_EL = new DataTable();
                                        string Trans_Date = "01/01/" + ddlYear.SelectedValue.ToString();

                                        if (LeaveType == "Casual Leave")
                                        {
                                            SSQL = "Select * from CL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And ";
                                            SSQL = SSQL + " LocCode ='" + SessionLcode + "' And EL_Year='" + ddlYear.SelectedValue + "' And";
                                            SSQL = SSQL + " EmpNo='" + EmpNo + "' And Trans_Type='Opening'  ";

                                            DT_EL = objdata.RptEmployeeMultipleDetails(SSQL);

                                            if (DT_EL.Rows.Count != 0)
                                            {
                                                SSQL = "Delete from CL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And ";
                                                SSQL = SSQL + " LocCode ='" + SessionLcode + "' And EL_Year='" + ddlYear.SelectedValue + "' And";
                                                SSQL = SSQL + " EmpNo='" + EmpNo + "' And Trans_Type='Opening' ";

                                                objdata.RptEmployeeMultipleDetails(SSQL);
                                            }

                                            //insert Ledger Trans OP

                                            SSQL = "Insert Into CL_Credit_Ledger_Det(CompCode,LocCode,EL_Year,EmpNo,Trans_Type,Trans_Date,Trans_Date_Str,";
                                            SSQL = SSQL + " Add_Days,Minus_Days,LeaveType,CreateOn,UserId,UserName,Remarks) Values('" + SessionCcode + "',";
                                            SSQL = SSQL + " '" + SessionLcode + "','" + ddlYear.SelectedValue + "','" + EmpNo + "','Opening',";
                                            SSQL = SSQL + " Convert(Datetime,'" + Trans_Date + "',103),'" + Trans_Date + "','" + EL_Days_OP + "','0',";
                                            SSQL = SSQL + " '" + LeaveType + "',GetDate(),'" + SessionUserID + "','" + SessionUserName + "',";
                                            SSQL = SSQL + " 'Upload')";

                                            objdata.RptEmployeeMultipleDetails(SSQL);
                                        }
                                        else
                                        {
                                            SSQL = "Select * from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And ";
                                            SSQL = SSQL + " LocCode ='" + SessionLcode + "' And EL_Year='" + ddlYear.SelectedValue + "' And";
                                            SSQL = SSQL + " EmpNo='" + EmpNo + "' And Trans_Type='Opening' And LeaveType='" + LeaveType + "' ";

                                            DT_EL = objdata.RptEmployeeMultipleDetails(SSQL);

                                            if (DT_EL.Rows.Count != 0)
                                            {
                                                SSQL = "Delete from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And ";
                                                SSQL = SSQL + " LocCode ='" + SessionLcode + "' And EL_Year='" + ddlYear.SelectedValue + "' And";
                                                SSQL = SSQL + " EmpNo='" + EmpNo + "' And Trans_Type='Opening' And LeaveType='" + LeaveType + "' ";

                                                objdata.RptEmployeeMultipleDetails(SSQL);
                                            }

                                            //insert Ledger Trans OP

                                            SSQL = "Insert Into EL_Credit_Ledger_Det(CompCode,LocCode,EL_Year,EmpNo,Trans_Type,Trans_Date,Trans_Date_Str,";
                                            SSQL = SSQL + " Add_Days,Minus_Days,LeaveType,CreateOn,UserId,UserName,Remarks) Values('" + SessionCcode + "',";
                                            SSQL = SSQL + " '" + SessionLcode + "','" + ddlYear.SelectedValue + "','" + EmpNo + "','Opening',";
                                            SSQL = SSQL + " Convert(Datetime,'" + Trans_Date + "',103),'" + Trans_Date + "','" + EL_Days_OP + "','0',";
                                            SSQL = SSQL + " '" + LeaveType + "',GetDate(),'" + SessionUserID + "','" + SessionUserName + "',";
                                            SSQL = SSQL + " 'Upload')";

                                            objdata.RptEmployeeMultipleDetails(SSQL);
                                        }
                                    }
                                }

                                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('EL Upload Successfully...!');", true);
                                Load_Data_EL_Credit();
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void btnUpload_Old_Click(object sender, EventArgs e)
    {
        try
        {
            bool ErrFlag = false;

            string SSQL = "";

            if (ddlYear.SelectedValue == "-Select-")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Select the Year...');", true);
                //System.Windows.Forms.MessageBox.Show("Select the Month", "Altius InfoSystems", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                ErrFlag = true;
            }

            if (!ErrFlag)
            {
                if (FileUpload.HasFile)
                {
                    FileUpload.SaveAs(Server.MapPath("Upload/" + FileUpload.FileName));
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



                    if (!ErrFlag)
                    {
                        for (int i = 0; i < dt.Columns.Count; i++)
                        {
                            dt.Columns[i].ColumnName = dt.Columns[i].ColumnName.Replace(" ", string.Empty).ToString();
                        }
                        sSourceConnection.Close();
                        if (dt.Rows.Count != 0)
                        {
                            for (int i = 0; i < dt.Rows.Count; i++)
                            {
                                string EmpNo = dt.Rows[i][0].ToString();
                                string EL_Days_OP = dt.Rows[i][2].ToString();
                                string LeaveType = dt.Rows[i][3].ToString();

                                DataTable DT_NFH = new DataTable();

                                SSQL = "Select * from EL_Credit_Days_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And EL_Year='" + ddlYear.SelectedValue + "' And EmpNo='" + EmpNo + "' and LeaveType='" + LeaveType + "'";
                                DT_NFH = objdata.RptEmployeeMultipleDetails(SSQL);

                                if (DT_NFH.Rows.Count != 0)
                                {
                                    //Update
                                    SSQL = "Delete from EL_Credit_Days_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " And EL_Year='" + ddlYear.SelectedValue + "' And EmpNo='" + EmpNo + "'";
                                }
                                SSQL = "Insert into EL_Credit_Days_Mst (CompCode,LocCode,EL_Year,EmpNo,EL_Days) ";
                                SSQL = SSQL + " Values ('" + SessionCcode + "','" + SessionLcode + "','" + ddlYear.SelectedValue + "',";
                                SSQL = SSQL + " '" + EmpNo + "','" + EL_Days_OP + "')";
                                objdata.RptEmployeeMultipleDetails(SSQL);

                                //                                
                                DataTable DT_EL = new DataTable();
                                string Trans_Date = "01/01/" + ddlYear.SelectedValue.ToString();

                                SSQL = "Select * from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And EL_Year='" + ddlYear.SelectedValue + "' And EmpNo='" + EmpNo + "' And Trans_Type='Opening'";

                                DT_EL = objdata.RptEmployeeMultipleDetails(SSQL);

                                if (DT_EL.Rows.Count != 0)
                                {
                                    SSQL = "Delete from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " And EL_Year='" + ddlYear.SelectedValue + "' And EmpNo='" + EmpNo + "' And Trans_Type='Opening'";
                                    objdata.RptEmployeeMultipleDetails(SSQL);
                                }

                                //insert Ledger Trans OP
                                SSQL = "Insert Into EL_Credit_Ledger_Det(CompCode,LocCode,EL_Year,EmpNo,Trans_Type,Trans_Date,Trans_Date_Str,Add_Days,Minus_Days) Values('" + SessionCcode + "',";
                                SSQL = SSQL + " '" + SessionLcode + "','" + ddlYear.SelectedValue + "','" + EmpNo + "','Opening',Convert(Datetime,'" + Trans_Date + "',103),";
                                SSQL = SSQL + " '" + Trans_Date + "','" + EL_Days_OP + "','0')";
                                objdata.RptEmployeeMultipleDetails(SSQL);

                            }

                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('EL Upload Successfully...!');", true);

                            Load_Data_EL_Credit();

                            Clear_All_Field();
                        }
                    }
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
    public void Load_TwoDates()
    {
        if (ddlMonth.SelectedValue != "-Select-")
        {
            if (ddlYear.SelectedValue != "-select-")
            {
                decimal Month_Total_days = 0;
                string Month_Last = "";
                string Year_Last = "0";
                string Temp_Years = "";
                string[] Years;
                string FromDate = "";
                string ToDate = "";

                Temp_Years = ddlYear.SelectedValue;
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
                    Year_Last = Temp_Years;
                }
                else
                {
                    Year_Last = Temp_Years;
                }
                FromDate = "01" + "/" + Month_Last + "/" + Year_Last;
                ToDate = Month_Total_days + "/" + Month_Last + "/" + Year_Last;

                txtfromDate.Text = FromDate.ToString();
                txtTodate.Text = ToDate.ToString();

            }
            else
            {
                txtTodate.Text = "";
                txtfromDate.Text = "";
            }

        }
    }
    protected void ddlMonth_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlYear.SelectedValue == "-Select-")
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select Year');", true);
        }
        else
        {
            Load_TwoDates();
            //Load_Data_EL_Credit();
        }
    }

    protected void btnBtnbalELDownload_Click(object sender, EventArgs e)
    {

        try
        {
            AutoDTable.Columns.Add("S.NO");
            AutoDTable.Columns.Add("Emp Code");
            AutoDTable.Columns.Add("Name");
            AutoDTable.Columns.Add("Op.Bal");
            AutoDTable.Columns.Add("Jan");
            AutoDTable.Columns.Add("Feb");
            AutoDTable.Columns.Add("Mar");
            AutoDTable.Columns.Add("Apr");
            AutoDTable.Columns.Add("May");
            AutoDTable.Columns.Add("Jun");
            AutoDTable.Columns.Add("Jul");
            AutoDTable.Columns.Add("Aug");
            AutoDTable.Columns.Add("Sep");
            AutoDTable.Columns.Add("Oct");
            AutoDTable.Columns.Add("Nov");
            AutoDTable.Columns.Add("Dec");
            AutoDTable.Columns.Add("Availed(Tot.Taken)");
            AutoDTable.Columns.Add("Cl.Bal");

            if (ddlYear.SelectedValue == "-Select-")
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select Year');", true);
            }
            else
            {
                if (ddlleave.SelectedValue == "Earned Leave" || ddlleave.SelectedValue == "ALW Leave" || ddlleave.SelectedValue == "Casual Leave" || ddlleave.SelectedValue == "LTA Leave" || ddlleave.SelectedValue == "Compensatory Off")
                {
                    if (ddlleave.SelectedValue == "Compensatory Off")
                    {
                        SSQL = " Select Distinct Existingcode,FirstName From Employee_Mst EM ";
                        SSQL = SSQL + " Inner join CF_Credit_Days_Mst EC on EM.Existingcode=EC.EmpNo and EM.Loccode=EC.Loccode and EM.IsActive='Yes'  ";
                        SSQL = SSQL + " Where EM.Loccode='" + SessionLcode + "' and (EC.EL_Days != '' Or EC.EL_Days Is Not Null) ";
                        SSQL = SSQL + " And EC.EL_Year='" + ddlYear.SelectedValue + "'";
                    }
                    else
                    {
                        SSQL = " Select Distinct Existingcode,FirstName from Employee_Mst EM ";
                        SSQL = SSQL + " Inner join EL_Credit_Days_Mst EC on EM.Existingcode=EC.EmpNo and EM.Loccode=EC.Loccode and EM.IsActive='Yes' ";
                        SSQL = SSQL + " Where EM.Loccode='" + SessionLcode + "' and (EC.EL_Days != '' Or EC.EL_Days Is Not Null) ";
                        SSQL = SSQL + " And EC.LeaveType = '" + ddlleave.SelectedValue + "' And EC.EL_Year='" + ddlYear.SelectedValue + "'";
                    }

                    DT1 = objdata.RptEmployeeMultipleDetails(SSQL);

                    for (int i = 0; i < DT1.Rows.Count; i++)
                    {
                        AutoDTable.NewRow();
                        AutoDTable.Rows.Add();

                        string TableName = "";

                        if (ddlleave.SelectedValue == "Casual Leave")
                        {
                            TableName = "CL_Credit_Ledger_Det";
                        }
                        else if (ddlleave.SelectedValue == "Compensatory Off")
                        {
                            TableName = "CF_Credit_Ledger_Det";
                        }
                        else
                        {
                            TableName = "EL_Credit_Ledger_Det";
                        }

                        SSQL = " Select isnull([1],'0') as [January],isnull([2],'0') as [Febuary],isnull([3],'0') as [March],isnull([4],'0') as [Apr],";
                        SSQL += " Isnull([5],'0') as [May],isnull([6],'0') as [June],isnull([7],'0') as [July],isnull([8],'0') as [August],isnull([9],'0') as [September],";
                        SSQL += " Isnull([10],'0') as [October],isnull([11],'0') as [November],isnull([12],'0') as [December] From (";

                        SSQL += " Select DATEPART(Month, Trans_Date)[Day_V],(Minus_Days) as Presents From  " + TableName + " Where ";

                        if (TableName == "EL_Credit_Ledger_Det")
                        {
                            SSQL += " LeaveType='" + ddlleave.SelectedValue + "' and ";
                        }



                        SSQL += " LocCode='" + SessionLcode + "' and EmpNO='" + DT1.Rows[i]["Existingcode"] + "' and ";
                        SSQL += " EL_Year ='" + ddlYear.SelectedValue + "' ) as A  pivot(sum(Presents) for Day_V in ";
                        SSQL += " ([1],[2],[3],[4],[5],[6],[7],[8],[9],[10],[11],[12])) as av";

                        DT = objdata.RptEmployeeMultipleDetails(SSQL);

                        SSQL = " Select Sum(Convert(Decimal(18,2),EL_Days))[EL_Days] From";

                        if (ddlleave.SelectedValue == "Compensatory Off")
                        {
                            SSQL += " CF_Credit_Days_Mst where EmpNo ='" + DT1.Rows[i]["Existingcode"] + "' ";
                            SSQL += " And EL_Year ='" + ddlYear.SelectedValue + "' ";

                            DT2 = objdata.RptEmployeeMultipleDetails(SSQL);
                        }
                        else
                        {
                            SSQL += " EL_Credit_Days_Mst where EmpNo='" + DT1.Rows[i]["Existingcode"] + "' ";
                            SSQL += " And LeaveType='" + ddlleave.SelectedValue + "' And EL_Year ='" + ddlYear.SelectedValue + "' ";

                            DT2 = objdata.RptEmployeeMultipleDetails(SSQL);
                        }

                        count++;


                        AutoDTable.Rows[i]["S.NO"] = count;
                        AutoDTable.Rows[i]["Emp Code"] = DT1.Rows[i]["ExistingCode"];
                        AutoDTable.Rows[i]["Name"] = DT1.Rows[i]["FirstName"];

                        if (DT2.Rows.Count > 0)
                        {
                            AutoDTable.Rows[i]["Op.Bal"] = DT2.Rows[0]["EL_Days"];
                        }
                        else
                        {
                            AutoDTable.Rows[i]["Op.Bal"] = 0;
                            AutoDTable.Rows[i]["Availed"] = 0;
                            AutoDTable.Rows[i]["Cl.Bal"] = 0;
                        }

                        if (DT.Rows.Count > 0 && DT2.Rows.Count > 0)
                        {
                            AutoDTable.Rows[i]["Jan"] = DT.Rows[0]["January"];
                            AutoDTable.Rows[i]["Feb"] = DT.Rows[0]["Febuary"];
                            AutoDTable.Rows[i]["Mar"] = DT.Rows[0]["March"];
                            AutoDTable.Rows[i]["Apr"] = DT.Rows[0]["Apr"];
                            AutoDTable.Rows[i]["May"] = DT.Rows[0]["May"];
                            AutoDTable.Rows[i]["Jun"] = DT.Rows[0]["June"];
                            AutoDTable.Rows[i]["Jul"] = DT.Rows[0]["July"];
                            AutoDTable.Rows[i]["Aug"] = DT.Rows[0]["August"];
                            AutoDTable.Rows[i]["Sep"] = DT.Rows[0]["September"];
                            AutoDTable.Rows[i]["Oct"] = DT.Rows[0]["October"];
                            AutoDTable.Rows[i]["Nov"] = DT.Rows[0]["November"];
                            AutoDTable.Rows[i]["Dec"] = DT.Rows[0]["December"];
                            AutoDTable.Rows[i]["Availed(Tot.Taken)"] = Convert.ToDecimal(DT.Rows[0]["January"]) + Convert.ToDecimal(DT.Rows[0]["Febuary"]) + Convert.ToDecimal(DT.Rows[0]["March"]) + Convert.ToDecimal(DT.Rows[0]["Apr"]) + Convert.ToDecimal(DT.Rows[0]["May"]) + Convert.ToDecimal(DT.Rows[0]["June"]) + Convert.ToDecimal(DT.Rows[0]["July"]) + Convert.ToDecimal(DT.Rows[0]["August"]) + Convert.ToDecimal(DT.Rows[0]["September"]) + Convert.ToDecimal(DT.Rows[0]["October"]) + Convert.ToDecimal(DT.Rows[0]["November"]) + Convert.ToDecimal(DT.Rows[0]["December"]);
                            AutoDTable.Rows[i]["Cl.Bal"] = (Convert.ToDecimal(DT2.Rows[0]["EL_Days"])) - (Convert.ToDecimal(DT.Rows[0]["January"]) + Convert.ToDecimal(DT.Rows[0]["Febuary"]) + Convert.ToDecimal(DT.Rows[0]["March"]) + Convert.ToDecimal(DT.Rows[0]["Apr"]) + Convert.ToDecimal(DT.Rows[0]["May"]) + Convert.ToDecimal(DT.Rows[0]["June"]) + Convert.ToDecimal(DT.Rows[0]["July"]) + Convert.ToDecimal(DT.Rows[0]["August"]) + Convert.ToDecimal(DT.Rows[0]["September"]) + Convert.ToDecimal(DT.Rows[0]["October"]) + Convert.ToDecimal(DT.Rows[0]["November"]) + Convert.ToDecimal(DT.Rows[0]["December"]));
                        }
                        else
                        {
                            AutoDTable.Rows[i]["Jan"] = 0.0;
                            AutoDTable.Rows[i]["Feb"] = 0.0;
                            AutoDTable.Rows[i]["Mar"] = 0.0;
                            AutoDTable.Rows[i]["Apr"] = 0.0;
                            AutoDTable.Rows[i]["May"] = 0.0;
                            AutoDTable.Rows[i]["Jun"] = 0.0;
                            AutoDTable.Rows[i]["Jul"] = 0.0;
                            AutoDTable.Rows[i]["Aug"] = 0.0;
                            AutoDTable.Rows[i]["Sep"] = 0.0;
                            AutoDTable.Rows[i]["Oct"] = 0.0;
                            AutoDTable.Rows[i]["Nov"] = 0.0;
                            AutoDTable.Rows[i]["Dec"] = 0.0;
                        }
                    }


                    if (AutoDTable.Rows.Count != 0)
                    {
                        grid.DataSource = AutoDTable;
                        grid.DataBind();
                        string attachment = "attachment;filename=LeaveBalanceRpt_" + DateTime.Now.ToString("mmss") + ".xls";
                        Response.ClearContent();
                        Response.AddHeader("content-disposition", attachment);
                        Response.ContentType = "application/ms-excel";
                        grid.HeaderStyle.Font.Bold = true;
                        System.IO.StringWriter stw = new System.IO.StringWriter();
                        HtmlTextWriter htextw = new HtmlTextWriter(stw);
                        grid.RenderControl(htextw);
                        Response.Write("<table>");

                        Response.Write("<tr Font-Bold='true' align='center'>");
                        Response.Write("<td colspan='18' align ='center'>");
                        Response.Write("<a style=\"font-weight:bold\">PREMIER LIMITED</a>");
                        Response.Write("</td>");
                        Response.Write("</tr>");

                        Response.Write("<tr Font-Bold='true' align='center'>");
                        Response.Write("<td colspan='18' align ='center'>");
                        Response.Write("<a style=\"font-weight:bold\">" + SessionLcode + "</a>");
                        Response.Write("</td>");
                        Response.Write("</tr>");

                        Response.Write("<tr Font-Bold='true' align='center'>");
                        Response.Write("<td colspan='18' align ='center'>");
                        Response.Write("<a style=\"font-weight:bold\">Leave Balance Report For " + ddlYear.SelectedValue + "</a>");
                        Response.Write("</td>");
                        Response.Write("</tr>");

                        Response.Write("<tr Font-Bold='true' align='center'>");
                        Response.Write("<td colspan='18' align ='center'>");
                        Response.Write("<a style=\"font-weight:bold\">" + ddlleave.SelectedValue + "</a>");
                        Response.Write("</td>");
                        Response.Write("</tr>");

                        Response.Write("</table>");
                        Response.Write(stw.ToString());
                        Response.End();
                        Response.Clear();
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('NO Records Found');", true);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('NO Records Found');", true);
                }
            }
        }
        catch (Exception ex)
        {

        }
    }


    protected void ddlleave_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddlleave.SelectedItem.Text == "Compensatory Off")
            {
                txtCrDate.Enabled = true;
                txtReason.Enabled = true;

                //txtEmpNo.Enabled = true;
                //btnSave.Visible = true;
                //btnClear.Visible = true;
                //btnUpload.Visible = true;
                //btnDownload.Visible = true;
                //btnALWAutoCalc.Visible = false;
            }
            //else if (ddlleave.SelectedItem.Text == "ALW Leave")
            //{
            //    txtCrDate.Enabled = false;
            //    txtReason.Enabled = false;

            //    txtEmpNo.Enabled = false;
            //    btnSave.Visible = false;
            //    btnClear.Visible = false;
            //    btnUpload.Visible = false;
            //    btnDownload.Visible = false;
            //    btnALWAutoCalc.Visible = true;

            //}
            else
            {
                txtCrDate.Enabled = false;
                txtReason.Enabled = false;

                //txtEmpNo.Enabled = true;
                //btnSave.Visible = true;
                //btnClear.Visible = true;
                //btnUpload.Visible = true;
                //btnDownload.Visible = true;
                //btnALWAutoCalc.Visible = false;
            }

            Load_Data_EL_Credit();
        }
        catch (Exception ex)
        {

        }
    }

    protected void Repeater1_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Header)
        {
            HtmlTableCell thOpening = (HtmlTableCell)e.Item.FindControl("thOpening");
            HtmlTableCell thTaken = (HtmlTableCell)e.Item.FindControl("thTaken");
            HtmlTableCell thClosing = (HtmlTableCell)e.Item.FindControl("thClosing");
            HtmlTableCell thTransDate = (HtmlTableCell)e.Item.FindControl("thTransDate");
            HtmlTableCell thReason = (HtmlTableCell)e.Item.FindControl("thReason");

            if (ddlleave.SelectedValue == "Compensatory Off")
            {
                thOpening.Visible = false;
                thTaken.Visible = false;
                thClosing.Visible = false;
                thTransDate.Visible = true;
                thReason.Visible = true;
            }
            else
            {
                thOpening.Visible = true;
                thTaken.Visible = true;
                thClosing.Visible = true;
                thTransDate.Visible = false;
                thReason.Visible = false;
            }
        }

        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            HtmlTableCell tdOpening = (HtmlTableCell)e.Item.FindControl("tdOpening");
            HtmlTableCell tdTaken = (HtmlTableCell)e.Item.FindControl("tdTaken");
            HtmlTableCell tdClosing = (HtmlTableCell)e.Item.FindControl("tdClosing");
            HtmlTableCell tdTransDate = (HtmlTableCell)e.Item.FindControl("tdTransDate");
            HtmlTableCell tdReason = (HtmlTableCell)e.Item.FindControl("tdReason");

            if (ddlleave.SelectedValue == "Compensatory Off")
            {
                tdOpening.Visible = false;
                tdTaken.Visible = false;
                tdClosing.Visible = false;
                tdTransDate.Visible = true;
                tdReason.Visible = true;
            }
            else
            {
                tdOpening.Visible = true;
                tdTaken.Visible = true;
                tdClosing.Visible = true;
                tdTransDate.Visible = false;
                tdReason.Visible = false;
            }
        }

    }

    protected void btnALWAutoCalc_Click(object sender, EventArgs e)
    {
        try
        {
            string SSQL = "";
            DataTable DT = new DataTable();
            string EmpCode = "";
            DataTable DT_P = new DataTable();
            Boolean ErrFlg = false;


            if (ddlMonth.SelectedItem.Text == "-Select-")
            {
                ErrFlg = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('Month Name Missing');", true);
            }

            if (ddlYear.SelectedItem.Text == "-Select-")
            {
                ErrFlg = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('Year Missing');", true);
            }


            if (!ErrFlg)
            {
                DataTable DT_Mon = new DataTable();
                string Date = "";

                string FromDate = "";
                string ToDate = "";

                DT_Mon = objdata.RptEmployeeMultipleDetails("Select MONTH('" + ddlMonth.SelectedItem.Text + "'+'1 1')[Month]");

                Date = "01/" + DT_Mon.Rows[0]["Month"].ToString() + "/" + ddlYear.SelectedItem.Text;

                DataTable DT_MSED = new DataTable();

                SSQL = "select Format(DATEADD(mm, DATEDIFF(m,0,Convert(Date,'" + Date + "',105)),0),'dd/MM/yyyy')[StartDate],";
                SSQL = SSQL + " Format(cast(DATEADD(s,-1,DATEADD(mm, DATEDIFF(m,0,Convert(Date,'" + Date + "',105))+1,0)) as date),'dd/MM/yyyy')[EndDate]";

                DT_MSED = objdata.RptEmployeeMultipleDetails(SSQL);

                FromDate = DT_MSED.Rows[0]["StartDate"].ToString();
                ToDate = DT_MSED.Rows[0]["EndDate"].ToString();

                if (SessionLcode == "PRECOT - A")
                {
                    SSQL = " Select ExistingCode from Employee_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And IsActive='Yes' and ALWCategory in ('BALE PRESS','CONTRACT','EXT-SCHEME','FNG LOADING','LOADING',";
                    SSQL = SSQL + " 'OSP','POOL','SCHEME')";
                }
                else if (SessionLcode == "PRECOT - B")
                {
                    SSQL = " Select ExistingCode from Employee_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And IsActive='Yes' and ALWCategory='FDW'";
                }
                else if (SessionLcode == "PRECOT - C" || SessionLcode == "PRECOT - D")
                {
                    SSQL = " Select ExistingCode from Employee_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And IsActive='Yes' and ALWCategory in ('ANCILLARY','APPRENTICE','CONTRACT')";
                }

                DT = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT.Rows.Count > 0)
                {
                    for (int i = 0; i < DT.Rows.Count; i++)
                    {
                        EmpCode = DT.Rows[i]["ExistingCode"].ToString();

                        SSQL = "Select Sum(Present)[Total] from LogTime_Days where CompCode='" + SessionCcode + "' ";
                        SSQL = SSQL + " And LocCode='" + SessionLcode + "'  And ExistingCode='" + EmpCode + "' ";
                        SSQL = SSQL + " And Convert(date,Attn_Date_Str,105)>=Convert(date,'" + FromDate + "',105) ";
                        SSQL = SSQL + " And Convert(date,Attn_Date_Str,105)<=Convert(date,'" + ToDate + "',105) ";

                        DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (Convert.ToDecimal(DT_P.Rows[0]["Total"].ToString()) >= 20)
                        {
                            DataTable DT_EL = new DataTable();

                            SSQL = "Select * from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And ";
                            SSQL = SSQL + " LocCode ='" + SessionLcode + "' And EL_Year='" + ddlYear.SelectedValue + "' And";
                            SSQL = SSQL + " EmpNo='" + EmpCode + "' And Trans_Type='Opening' And LeaveType='ALW Leave' ";
                            SSQL = SSQL + " And Convert(date,Trans_Date_Str,105)=Convert(Date,'" + ToDate + "',105)";

                            DT_EL = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_EL.Rows.Count != 0)
                            {
                                SSQL = "Delete from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And ";
                                SSQL = SSQL + " LocCode ='" + SessionLcode + "' And EL_Year='" + ddlYear.SelectedValue + "' And";
                                SSQL = SSQL + " EmpNo='" + EmpCode + "' And Trans_Type='Opening' And LeaveType='ALW Leave' ";
                                SSQL = SSQL + " And Convert(date,Trans_Date_Str,105)=Convert(Date,'" + ToDate + "',105)";

                                objdata.RptEmployeeMultipleDetails(SSQL);
                            }

                            //insert Ledger Trans OP

                            SSQL = "Insert Into EL_Credit_Ledger_Det(CompCode,LocCode,EL_Year,EmpNo,Trans_Type,Trans_Date,Trans_Date_Str,";
                            SSQL = SSQL + " Add_Days,Minus_Days,LeaveType,CreateOn,UserId,UserName,Remarks) Values('" + SessionCcode + "',";
                            SSQL = SSQL + " '" + SessionLcode + "','" + ddlYear.SelectedValue + "','" + EmpCode + "','Opening',";
                            SSQL = SSQL + " Convert(Datetime,'" + ToDate + "',103),'" + ToDate + "','1.00','0',";
                            SSQL = SSQL + " 'ALW Leave',GetDate(),'" + SessionUserID + "','" + SessionUserName + "',";
                            SSQL = SSQL + " 'Upload')";

                            objdata.RptEmployeeMultipleDetails(SSQL);

                            DataTable DT_Cum_ALW = new DataTable();

                            SSQL = "Select * from EL_Credit_Days_Mst where LeaveType='ALW Leave' and EmpNo='" + EmpCode + "' ";
                            SSQL = SSQL + " And EL_Year='" + ddlYear.SelectedItem.Text + "' ";

                            DT_Cum_ALW = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_Cum_ALW.Rows.Count > 0)
                            {
                                SSQL = "Delete from EL_Credit_Days_Mst where LeaveType='ALW Leave' and EmpNo='" + EmpCode + "' ";
                                SSQL = SSQL + " And EL_Year='" + ddlYear.SelectedItem.Text + "' ";

                                objdata.RptEmployeeMultipleDetails(SSQL);
                            }
                            string TotDays = "0";

                            DataTable DT_OpnALW = new DataTable();

                            SSQL = " Select IsNull(Sum(Add_Days),'0')[Open_ALW] from EL_Credit_Ledger_Det where LeaveType='ALW Leave' ";
                            SSQL = SSQL + " And EmpNo='" + EmpCode + "' And EL_Year='" + ddlYear.SelectedItem.Text + "' ";
                            SSQL = SSQL + " And Trans_Type='Opening' ";

                            DT_OpnALW = objdata.RptEmployeeMultipleDetails(SSQL);

                            TotDays = DT_OpnALW.Rows[0]["Open_ALW"].ToString();

                            if (Convert.ToDecimal(TotDays) > 0)
                            {
                                SSQL = "Insert Into EL_Credit_Days_Mst(CompCode,LocCode,EL_Year,EmpNo,EL_Days,LeaveType,CreateOn,UserId,UserName,";
                                SSQL = SSQL + " Remarks) Values ( '" + SessionCcode + "','" + SessionLcode + "','" + ddlYear.SelectedItem.Text + "',";
                                SSQL = SSQL + " '" + EmpCode + "','" + TotDays + "','ALW Leave',Getdate(),'" + SessionUserID + "','" + SessionUserName + "',";
                                SSQL = SSQL + " 'ALW Opening Added on Month')";

                                objdata.RptEmployeeMultipleDetails(SSQL);
                            }

                        }
                    }
                }
            }
            Load_Data_EL_Credit();
        }
        catch (Exception ex)
        {

        }
    }

    protected void btnAutoCalc_EL_CL_Old_Click(object sender, EventArgs e)
    {
        try
        {
            string SSQL = "";
            string WorkType = "";
            DataTable DT = new DataTable();
            DataTable DT_WT = new DataTable();
            DataTable DT_EMP = new DataTable();
            bool Errflg = false;

            string CurYear = DateTime.Now.ToString("yyyy");

            if (ddlYear.SelectedValue == "-Select-")
            {
                Errflg = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Input Missing For Year....');", true);
            }

            if (ddlYear.SelectedValue != CurYear)
            {
                Errflg = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Opening Balance Update Only On Current Year....');", true);
            }

            if (!Errflg)
            {
                SSQL = "Select distinct EmpType from Mst_LeaveAllocation Where CCode='" + SessionCcode + "' ";
                SSQL = SSQL + " and LCode='" + SessionLcode + "'";

                DT_WT = objdata.RptEmployeeMultipleDetails(SSQL);

                for (int i = 0; i < DT_WT.Rows.Count; i++)
                {
                    if (DT_WT.Rows[i]["EmpType"].ToString() == "Trainee")
                    {
                        WorkType = "0";
                    }
                    else if (DT_WT.Rows[i]["EmpType"].ToString() == "Probation")
                    {
                        WorkType = "1";
                    }
                    else if (DT_WT.Rows[i]["EmpType"].ToString() == "On-Roll")
                    {
                        WorkType = "2";
                    }

                    SSQL = "Select LeaveType,NoOfDays from Mst_LeaveAllocation Where CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And EmpType='" + DT_WT.Rows[i]["EmpType"].ToString() + "'";
                    //SSQL = SSQL + " And LeaveType='Casual Leave' ";


                    DT = objdata.RptEmployeeMultipleDetails(SSQL);

                    for (int j = 0; j < DT.Rows.Count; j++)
                    {
                        string OpenDays = DT.Rows[j]["NoOfDays"].ToString();
                        string LeaveType = DT.Rows[j]["LeaveType"].ToString();

                        SSQL = " Select ExistingCode from Employee_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
                        SSQL = SSQL + " And IsActive='Yes' and CatName='STAFF' and WorkingType='" + WorkType + "' ";
                        //SSQL = SSQL + " And ExistingCode in ('11000105','11000108','11000111','11000112')";

                        DT_EMP = objdata.RptEmployeeMultipleDetails(SSQL);

                        for (int k = 0; k < DT_EMP.Rows.Count; k++)
                        {
                            string EmpNo = DT_EMP.Rows[k]["ExistingCode"].ToString();

                            SSQL = " Delete from EL_Credit_Days_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And EL_Year='" + ddlYear.SelectedValue + "' and EmpNo='" + EmpNo + "' ";
                            //and Remarks='Auto Update Opening'
                            SSQL = SSQL + " and LeaveType = '" + LeaveType + "' ";

                            objdata.RptEmployeeMultipleDetails(SSQL);

                            SSQL = "Insert into EL_Credit_Days_Mst(CompCode,LocCode,EL_Year,EmpNo,EL_Days,LeaveType,CreateOn,UserId,UserName,Remarks)";
                            SSQL = SSQL + " Values ('" + SessionCcode + "','" + SessionLcode + "','" + ddlYear.SelectedValue + "','" + EmpNo + "',";
                            SSQL = SSQL + " '" + OpenDays + "','" + LeaveType + "',GetDate(),'" + SessionUserID + "','" + SessionUserName + "',";
                            SSQL = SSQL + " 'Auto Update Opening')";

                            objdata.RptEmployeeMultipleDetails(SSQL);

                            if (LeaveType == "Casual Leave")
                            {

                                SSQL = " Delete from CL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
                                SSQL = SSQL + " And EL_Year='" + ddlYear.SelectedValue + "' and EmpNo='" + EmpNo + "' and Trans_Type='Opening'";
                                SSQL = SSQL + " And LeaveType='" + LeaveType + "'";

                                objdata.RptEmployeeMultipleDetails(SSQL);

                                SSQL = " Insert into CL_Credit_Ledger_Det (CompCode,LocCode,EL_Year,EmpNo,Trans_Type,Trans_Date,Trans_Date_Str,";
                                SSQL = SSQL + " Add_Days,Minus_Days,LeaveType,CreateOn,UserId,UserName,Remarks) Values ('" + SessionCcode + "',";
                                SSQL = SSQL + " '" + SessionLcode + "','" + ddlYear.SelectedValue + "','" + EmpNo + "','Opening',";
                                SSQL = SSQL + " Convert(Datetime,'01/01/" + ddlYear.SelectedValue + "',103),'01/01/" + ddlYear.SelectedValue + "',";
                                SSQL = SSQL + " '" + OpenDays + "','0','" + LeaveType + "',GetDate(),'" + SessionUserID + "',";
                                SSQL = SSQL + " '" + SessionUserName + "','Auto Update Opening')";

                                objdata.RptEmployeeMultipleDetails(SSQL);
                            }
                            else
                            {
                                SSQL = " Delete from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
                                SSQL = SSQL + " And EL_Year='" + ddlYear.SelectedValue + "' and EmpNo='" + EmpNo + "' and Trans_Type='Opening' ";
                                SSQL = SSQL + " And LeaveType='" + LeaveType + "'";

                                objdata.RptEmployeeMultipleDetails(SSQL);

                                SSQL = " Insert into EL_Credit_Ledger_Det (CompCode,LocCode,EL_Year,EmpNo,Trans_Type,Trans_Date,Trans_Date_Str,";
                                SSQL = SSQL + " Add_Days,Minus_Days,LeaveType,CreateOn,UserId,UserName,Remarks) Values ('" + SessionCcode + "',";
                                SSQL = SSQL + " '" + SessionLcode + "','" + ddlYear.SelectedValue + "','" + EmpNo + "','Opening',";
                                SSQL = SSQL + " Convert(Datetime,'01/01/" + ddlYear.SelectedValue + "',103),'01/01/" + ddlYear.SelectedValue + "',";
                                SSQL = SSQL + " '" + OpenDays + "','0','" + LeaveType + "',";
                                SSQL = SSQL + " GetDate(),'" + SessionUserID + "','" + SessionUserName + "','Auto Update Opening')";

                                objdata.RptEmployeeMultipleDetails(SSQL);
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {

        }
    }


    protected void btnAutoCalc_EL_CL_Click(object sender, EventArgs e)
    {
        try
        {
            string SSQL = "";
            string WorkType = "";
            DataTable DT = new DataTable();
            DataTable DT_WT = new DataTable();
            DataTable DT_EMP = new DataTable();
            bool Errflg = false;

            string CurYear = DateTime.Now.ToString("yyyy");

            if (ddlYear.SelectedValue == "-Select-")
            {
                Errflg = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Input Missing For Year....');", true);
            }

            if (ddlYear.SelectedValue != CurYear)
            {
                Errflg = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Opening Balance Update Only On Current Year....');", true);
            }

            if (!Errflg)
            {

                SSQL = "Select distinct EmpType from Mst_LeaveAllocation Where CCode='" + SessionCcode + "' ";
                SSQL = SSQL + " and LCode='" + SessionLcode + "'";

                //SSQL = SSQL + " And EmpType='Trainee' ";


                DT_WT = objdata.RptEmployeeMultipleDetails(SSQL);

                for (int i = 0; i < DT_WT.Rows.Count; i++)
                {
                    if (DT_WT.Rows[i]["EmpType"].ToString() == "Trainee")
                    {
                        WorkType = "0";
                    }
                    else if (DT_WT.Rows[i]["EmpType"].ToString() == "Probation")
                    {
                        WorkType = "1";
                    }
                    else if (DT_WT.Rows[i]["EmpType"].ToString() == "On-Roll")
                    {
                        WorkType = "2";
                    }

                    SSQL = "Select LeaveType,NoOfDays from Mst_LeaveAllocation Where CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And EmpType='" + DT_WT.Rows[i]["EmpType"].ToString() + "'";

                    DT = objdata.RptEmployeeMultipleDetails(SSQL);

                    for (int j = 0; j < DT.Rows.Count; j++)
                    {
                        string OpenDays = DT.Rows[j]["NoOfDays"].ToString();
                        string LeaveType = DT.Rows[j]["LeaveType"].ToString();

                        string Date_Lmit_From = "01/01/" + ddlYear.SelectedValue;
                        string Date_Lmit_To = "31/12/" + ddlYear.SelectedValue;

                        //Old Employee 

                        SSQL = " Select ExistingCode from Employee_Mst where CompCode='" + SessionCcode + "' ";
                        SSQL = SSQL + " and LocCode='" + SessionLcode + "' And IsActive='Yes' and CatName in ('STAFF','Manager','Officer') ";
                        SSQL = SSQL + " and WorkingType='" + WorkType + "' ";
                        SSQL = SSQL + " And Convert(Date,DOJ,105) < Convert(Date,'" + Date_Lmit_From + "',105)";

                        if (txtEmpNo.SelectedItem.Text != "-Select-")
                        {
                            SSQL = SSQL + " And ExistingCode='" + txtEmpNo.SelectedValue + "'";
                        }

                        DT_EMP = objdata.RptEmployeeMultipleDetails(SSQL);

                        for (int k = 0; k < DT_EMP.Rows.Count; k++)
                        {
                            string EmpNo = DT_EMP.Rows[k]["ExistingCode"].ToString();

                            SSQL = " Delete from EL_Credit_Days_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And EL_Year='" + ddlYear.SelectedValue + "' and EmpNo='" + EmpNo + "' ";
                            //and Remarks='Auto Update Opening'";
                            SSQL = SSQL + " and LeaveType = '" + LeaveType + "' ";

                            objdata.RptEmployeeMultipleDetails(SSQL);

                            SSQL = "Insert into EL_Credit_Days_Mst(CompCode,LocCode,EL_Year,EmpNo,EL_Days,LeaveType,CreateOn,UserId,UserName,Remarks)";
                            SSQL = SSQL + " Values ('" + SessionCcode + "','" + SessionLcode + "','" + ddlYear.SelectedValue + "','" + EmpNo + "',";
                            SSQL = SSQL + " '" + OpenDays + "','" + LeaveType + "',GetDate(),'" + SessionUserID + "','" + SessionUserName + "',";
                            SSQL = SSQL + " 'Auto Update Opening')";

                            objdata.RptEmployeeMultipleDetails(SSQL);

                            if (LeaveType == "Casual Leave")
                            {

                                SSQL = " Delete from CL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
                                SSQL = SSQL + " And EL_Year='" + ddlYear.SelectedValue + "' and EmpNo='" + EmpNo + "' and Trans_Type='Opening'";
                                SSQL = SSQL + " And LeaveType='" + LeaveType + "'";

                                objdata.RptEmployeeMultipleDetails(SSQL);

                                SSQL = " Insert into CL_Credit_Ledger_Det (CompCode,LocCode,EL_Year,EmpNo,Trans_Type,Trans_Date,Trans_Date_Str,";
                                SSQL = SSQL + " Add_Days,Minus_Days,LeaveType,CreateOn,UserId,UserName,Remarks) Values ('" + SessionCcode + "',";
                                SSQL = SSQL + " '" + SessionLcode + "','" + ddlYear.SelectedValue + "','" + EmpNo + "','Opening',";
                                SSQL = SSQL + " Convert(Datetime,'01/01/" + ddlYear.SelectedValue + "',103),'01/01/" + ddlYear.SelectedValue + "',";
                                SSQL = SSQL + " '" + OpenDays + "','0','" + LeaveType + "',GetDate(),'" + SessionUserID + "',";
                                SSQL = SSQL + " '" + SessionUserName + "','Auto Update Opening')";

                                objdata.RptEmployeeMultipleDetails(SSQL);
                            }
                            else
                            {
                                SSQL = " Delete from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
                                SSQL = SSQL + " And EL_Year='" + ddlYear.SelectedValue + "' and EmpNo='" + EmpNo + "' and Trans_Type='Opening' ";
                                SSQL = SSQL + " And LeaveType='" + LeaveType + "'";

                                objdata.RptEmployeeMultipleDetails(SSQL);

                                SSQL = " Insert into EL_Credit_Ledger_Det (CompCode,LocCode,EL_Year,EmpNo,Trans_Type,Trans_Date,Trans_Date_Str,";
                                SSQL = SSQL + " Add_Days,Minus_Days,LeaveType,CreateOn,UserId,UserName,Remarks) Values ('" + SessionCcode + "',";
                                SSQL = SSQL + " '" + SessionLcode + "','" + ddlYear.SelectedValue + "','" + EmpNo + "','Opening',";
                                SSQL = SSQL + " Convert(Datetime,'01/01/" + ddlYear.SelectedValue + "',103),'01/01/" + ddlYear.SelectedValue + "',";
                                SSQL = SSQL + " '" + OpenDays + "','0','" + LeaveType + "',";
                                SSQL = SSQL + " GetDate(),'" + SessionUserID + "','" + SessionUserName + "','Auto Update Opening')";

                                objdata.RptEmployeeMultipleDetails(SSQL);
                            }
                        }

                        // New Joiner

                        SSQL = " Select ExistingCode,DOJ,Case When Cast(DAY(DOJ) as int) >= 15 then ";
                        SSQL = SSQL + " DATEDIFF(MONTH,DOJ, Convert(Date,'" + Date_Lmit_To + "',105)) ";
                        SSQL = SSQL + " Else DATEDIFF(MONTH,DOJ,Convert(Date,'" + Date_Lmit_To + "',105))+1 End [MonthCount]  ";
                        SSQL = SSQL + " from Employee_Mst where CompCode='" + SessionCcode + "' ";
                        SSQL = SSQL + " and LocCode='" + SessionLcode + "' And IsActive='Yes' and CatName='STAFF' ";
                        SSQL = SSQL + " and WorkingType='" + WorkType + "' ";
                        SSQL = SSQL + " And Convert(Date,DOJ,105) >= Convert(Date,'" + Date_Lmit_From + "',105)";

                        if (txtEmpNo.SelectedItem.Text != "-Select-")
                        {
                            SSQL = SSQL + " And ExistingCode='" + txtEmpNo.SelectedValue + "'";
                        }

                        DT_EMP = objdata.RptEmployeeMultipleDetails(SSQL);

                        for (int k = 0; k < DT_EMP.Rows.Count; k++)
                        {
                            string[] Decimal_Val;

                            string EmpNo = DT_EMP.Rows[k]["ExistingCode"].ToString();

                            string PerMonth = (Convert.ToDecimal(OpenDays) / 12).ToString();

                            string Tot_OpeningDays = (Convert.ToDecimal(PerMonth) * Convert.ToDecimal(DT_EMP.Rows[k]["MonthCount"].ToString())).ToString();

                            Tot_OpeningDays = Math.Round(Convert.ToDecimal(Tot_OpeningDays), 2, MidpointRounding.AwayFromZero).ToString();

                            Decimal_Val = Convert.ToDecimal(Tot_OpeningDays).ToString().Split('.');

                            //string DeciVal =Math.Round(Convert.ToString)

                            string Net_TotDays = "0";
                            string Decimal_Days = "0";

                            if (Convert.ToDouble(Decimal_Val[1].ToString()) >= 33 && Convert.ToDouble(Decimal_Val[1].ToString()) <= 74)
                            {
                                Decimal_Days = "0.50";
                            }
                            else if (Convert.ToDouble(Decimal_Val[1].ToString()) >= 75)
                            {
                                Decimal_Days = "1";
                            }

                            Net_TotDays = (Convert.ToDouble(Decimal_Val[0].ToString()) + Convert.ToDouble(Decimal_Days)).ToString();

                            SSQL = " Delete from EL_Credit_Days_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And EL_Year='" + ddlYear.SelectedValue + "' and EmpNo='" + EmpNo + "' ";
                            //and Remarks='Auto Update Opening'";
                            SSQL = SSQL + " and LeaveType = '" + LeaveType + "' ";

                            objdata.RptEmployeeMultipleDetails(SSQL);

                            SSQL = "Insert into EL_Credit_Days_Mst(CompCode,LocCode,EL_Year,EmpNo,EL_Days,LeaveType,CreateOn,UserId,UserName,Remarks)";
                            SSQL = SSQL + " Values ('" + SessionCcode + "','" + SessionLcode + "','" + ddlYear.SelectedValue + "','" + EmpNo + "',";
                            SSQL = SSQL + " '" + Net_TotDays + "','" + LeaveType + "',GetDate(),'" + SessionUserID + "','" + SessionUserName + "',";
                            SSQL = SSQL + " 'Auto Update Opening')";

                            objdata.RptEmployeeMultipleDetails(SSQL);

                            if (LeaveType == "Casual Leave")
                            {

                                SSQL = " Delete from CL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
                                SSQL = SSQL + " And EL_Year='" + ddlYear.SelectedValue + "' and EmpNo='" + EmpNo + "' and Trans_Type='Opening'";
                                SSQL = SSQL + " And LeaveType='" + LeaveType + "'";

                                objdata.RptEmployeeMultipleDetails(SSQL);

                                SSQL = " Insert into CL_Credit_Ledger_Det (CompCode,LocCode,EL_Year,EmpNo,Trans_Type,Trans_Date,Trans_Date_Str,";
                                SSQL = SSQL + " Add_Days,Minus_Days,LeaveType,CreateOn,UserId,UserName,Remarks) Values ('" + SessionCcode + "',";
                                SSQL = SSQL + " '" + SessionLcode + "','" + ddlYear.SelectedValue + "','" + EmpNo + "','Opening',";
                                SSQL = SSQL + " Convert(Datetime,'01/01/" + ddlYear.SelectedValue + "',103),'01/01/" + ddlYear.SelectedValue + "',";
                                SSQL = SSQL + " '" + Net_TotDays + "','0','" + LeaveType + "',GetDate(),'" + SessionUserID + "',";
                                SSQL = SSQL + " '" + SessionUserName + "','Auto Update Opening')";

                                objdata.RptEmployeeMultipleDetails(SSQL);
                            }
                            else
                            {
                                SSQL = " Delete from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
                                SSQL = SSQL + " And EL_Year='" + ddlYear.SelectedValue + "' and EmpNo='" + EmpNo + "' and Trans_Type='Opening' ";
                                SSQL = SSQL + " And LeaveType='" + LeaveType + "'";

                                objdata.RptEmployeeMultipleDetails(SSQL);

                                SSQL = " Insert into EL_Credit_Ledger_Det (CompCode,LocCode,EL_Year,EmpNo,Trans_Type,Trans_Date,Trans_Date_Str,";
                                SSQL = SSQL + " Add_Days,Minus_Days,LeaveType,CreateOn,UserId,UserName,Remarks) Values ('" + SessionCcode + "',";
                                SSQL = SSQL + " '" + SessionLcode + "','" + ddlYear.SelectedValue + "','" + EmpNo + "','Opening',";
                                SSQL = SSQL + " Convert(Datetime,'01/01/" + ddlYear.SelectedValue + "',103),'01/01/" + ddlYear.SelectedValue + "',";
                                SSQL = SSQL + " '" + Net_TotDays + "','0','" + LeaveType + "',";
                                SSQL = SSQL + " GetDate(),'" + SessionUserID + "','" + SessionUserName + "','Auto Update Opening')";

                                objdata.RptEmployeeMultipleDetails(SSQL);
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {

        }
    }
}
