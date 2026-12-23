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
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Globalization;
using System.IO;
using System.Data.SqlClient;

public partial class WeeklyOTHrs : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();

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
            Page.Title = "PREMIER :: Manual OT";
            //HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Link_Admin_Master"));
            //li.Attributes.Add("class", "droplink active open");
            Initial_Data_Referesh();
            Load_WagesType();
            Load_Data_EmpDet();

            Load_Data();
            if (Session["Auto_ID"] != null)
            {
                btn_Search(sender, e);
            }

        }
        Load_OLD_data();
    }

    private void btn_Search(object sender, EventArgs e)
    {
        SSQL = "";
        SSQL = "Select Wages,ExistingCode,MachineID,EmpName,Dept_Name,Designation,OTDate_Sr,OTHrs from Weekly_OTHours";
        SSQL = SSQL + " where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and Auto_ID='" + Session["Auto_ID"] + "'";
        DataTable dt_Edit = new DataTable();
        dt_Edit = objdata.RptEmployeeMultipleDetails(SSQL);
        if (dt_Edit.Rows.Count > 0)
        {
            ddlWages.SelectedValue = dt_Edit.Rows[0]["Wages"].ToString();
            txtTokenNo.Text = dt_Edit.Rows[0]["ExistingCode"].ToString();
            txtMachineID.SelectedValue = dt_Edit.Rows[0]["MachineID"].ToString();
            txtEmpName.Text = dt_Edit.Rows[0]["EmpName"].ToString();
            txtDepartment.Text = dt_Edit.Rows[0]["Dept_Name"].ToString();
            txtDesignation.Text = dt_Edit.Rows[0]["Designation"].ToString();
            txtOTDate.Text = dt_Edit.Rows[0]["OTDate_Sr"].ToString();
            txtOTHours.Text = dt_Edit.Rows[0]["OTHrs"].ToString();
            btnSave.Text = "Update";
        }
    }

    private void Initial_Data_Referesh()
    {
        DataTable dt = new DataTable();

        dt.Columns.Add(new DataColumn("MachineID", typeof(string)));
        dt.Columns.Add(new DataColumn("ExistingCode", typeof(string)));
        dt.Columns.Add(new DataColumn("EmpName", typeof(string)));
        dt.Columns.Add(new DataColumn("OTDate_Str", typeof(string)));
        dt.Columns.Add(new DataColumn("OTHrs", typeof(string)));
        dt.Columns.Add(new DataColumn("ShiftName", typeof(string)));
        dt.Columns.Add(new DataColumn("FromTime", typeof(string)));
        dt.Columns.Add(new DataColumn("ToTime", typeof(string)));


        Repeater1.DataSource = dt;
        Repeater1.DataBind();

        ViewState["ItemTable"] = dt;

        //dt = Repeater1.DataSource;
    }
    private void Load_OLD_data()
    {
        DataTable dt = new DataTable();
        dt = (DataTable)ViewState["ItemTable"];
        Repeater1.DataSource = dt;
        Repeater1.DataBind();
    }
    private void Load_Data()
    {
        try
        {
            DataTable DT = new DataTable();

            SSQL = " Select EmpName,Dept[Dept_Name],TokenNo[ExistingCode],InTime[FromTime],OutTime[ToTime],OTHrs,TranDate[OTDate_Str], ";
            SSQL = SSQL + " Subsection,ShiftName From OTHours Where CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "' ";
            SSQL = SSQL + " And Status='0' And Update_Status='OT Bulk Upload' ";

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            ViewState["ItemTable"] = DT;
            Repeater1.DataSource = DT;
            Repeater1.DataBind();
        }
        catch (Exception ex)
        {

        }
    }

    private void Load_WagesType()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        ddlWages.Items.Clear();
        query = "Select *from MstEmployeeType";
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

    public void Load_OTHrs()
    {
        string query = "";
        DataTable DT = new DataTable();
        if (txtOTDate.Text != "" && ddlWages.SelectedItem.Text != "-Select-")
        {
            query = "Select WT.Wages,WT.MachineID,WT.ExistingCode,WT.EmpName,WT.OTDate_Str,WT.OTHrs,";
            query = query + "WT.Dept_Name,WT.Designation,WT.SPG_Inc,WT.Food_Inc from Weekly_OTHours WT inner join Employee_Mst EM on WT.MachineID=EM.MachineID";
            query = query + " where EM.CompCode='" + SessionCcode + "' And EM.LocCode='" + SessionLcode + "' And EM.IsActive='Yes'";
            query = query + " And WT.CompCode='" + SessionCcode + "' And WT.LocCode='" + SessionLcode + "' And EM.Wages='" + ddlWages.SelectedItem.Text + "'";
            //if (txtOTDate.Text != "")
            //{
            query = query + " And WT.OTDate_Str='" + txtOTDate.Text + "'";
            //}
            DT = objdata.RptEmployeeMultipleDetails(query);

            ViewState["ItemTable"] = DT;
            Repeater1.DataSource = DT;
            Repeater1.DataBind();
        }
        else
        {
            Initial_Data_Referesh();
        }
    }

    protected void ddlWages_SelectedIndexChanged(object sender, EventArgs e)
    {
        Load_Data_EmpDet();
        Load_OTHrs();
    }
    protected void txtOTDate_Click(object sender, EventArgs e)
    {
        // Load_OTHrs();
        //string query = "";
        //DataTable DT = new DataTable();
        //if (txtOTDate.Text != "" && ddlWages.SelectedItem.Text != "-Select-")
        //{
        //query = "Select WT.Wages,WT.MachineID,WT.ExistingCode,WT.EmpName,WT.OTDate_Str,WT.OTHrs,";
        //query = query + "WT.Dept_Name,WT.Designation,WT.SPG_Inc from Weekly_OTHours WT inner join Employee_Mst EM on WT.MachineID=EM.MachineID";
        //query = query + " where EM.CompCode='" + SessionCcode + "' And EM.LocCode='" + SessionLcode + "' And EM.IsActive='Yes'";
        //query = query + " And WT.CompCode='" + SessionCcode + "' And WT.LocCode='" + SessionLcode + "' And WT.OTDate_Str='" + txtOTDate.Text + "'";
        ////if (ddlWages.SelectedItem.Text != "")
        ////{
        //    query = query + " And EM.Wages='" + ddlWages.SelectedItem.Text + "'";
        ////}
        //DT = objdata.RptEmployeeMultipleDetails(query);

        //ViewState["ItemTable"] = DT;
        //Repeater1.DataSource = DT;
        //Repeater1.DataBind();
        //}
        //else
        //{
        //    Initial_Data_Referesh();
        //}
    }
    protected void txtMachineID_SelectedIndexChanged(object sender, EventArgs e)
    {
        string query;
        DataTable DT = new DataTable();
        if (txtMachineID.SelectedItem.Text != "-Select-")
        {
            query = "Select * from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
            query = query + " And Wages='" + ddlWages.SelectedItem.Text + "' And EmpNo='" + txtMachineID.SelectedItem.Text + "'";
            DT = objdata.RptEmployeeMultipleDetails(query);

            if (DT.Rows.Count != 0)
            {
                txtTokenNo.Text = DT.Rows[0]["ExistingCode"].ToString();
                txtEmpName.Text = DT.Rows[0]["FirstName"].ToString();
                txtDepartment.Text = DT.Rows[0]["DeptName"].ToString();
                txtDesignation.Text = DT.Rows[0]["Designation"].ToString();
            }
            else
            {
                txtMachineID.SelectedValue = "-Select-";
                txtEmpName.Text = "";
                txtDepartment.Text = "";
                txtDesignation.Text = "";
                txtTokenNo.Text = "";
            }
        }
        else
        {
            txtMachineID.SelectedValue = "-Select-";
            txtEmpName.Text = "";
            txtDepartment.Text = "";
            txtDesignation.Text = "";
            txtTokenNo.Text = "";
        }
    }

    private void Clear_All_Field()
    {
        ddlWages.SelectedValue = "-Select-";
        txtMachineID.SelectedValue = "-Select-";
        txtEmpName.Text = "";
        txtDepartment.Text = "";
        txtDesignation.Text = "";
        txtOTDate.Text = ""; txtOTHours.Text = "";
        txtTokenNo.Text = "";
        chkSPGInc.Checked = true;
        chkFoodAllownace.Checked = true;
        Initial_Data_Referesh();
        //Load_Data();
        btnSave.Text = "Save";
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        bool ErrFlag = false;
        DataTable DT = new DataTable();
        DataTable DT_Check = new DataTable();

        DT_Check = (DataTable)ViewState["ItemTable"];
        if (DT_Check.Rows.Count == 0)
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('You have to enter atleast one Employee OT Details...!');", true);
        }

        if (!ErrFlag)
        {
            DataTable dt = new DataTable();
            dt = (DataTable)ViewState["ItemTable"];
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                SSQL = "Select * from Weekly_OTHours where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                SSQL = SSQL + " And Wages='" + dt.Rows[i]["Wages"].ToString() + "' and MachineID='" + dt.Rows[i]["MachineID"].ToString() + "'";
                SSQL = SSQL + " And ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' And OTDate_Str='" + dt.Rows[i]["OTDate_Str"].ToString() + "'";
                DT = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT.Rows.Count != 0)
                {
                    //Delete OLD Record
                    SSQL = "Delete from Weekly_OTHours where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And Wages='" + dt.Rows[i]["Wages"].ToString() + "' and MachineID='" + dt.Rows[i]["MachineID"].ToString() + "'";
                    SSQL = SSQL + " And ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' And OTDate_Str='" + dt.Rows[i]["OTDate_Str"].ToString() + "'";
                    objdata.RptEmployeeMultipleDetails(SSQL);
                }

                //Insert Weekly OT HOURS
                SSQL = "Insert Into Weekly_OTHours(CompCode,LocCode,Wages,MachineID,ExistingCode,EmpName,OTDate_Str,OTDate,OTHrs,Created_Date,Created_By,SPG_Inc,Dept_Name,Designation,Food_Inc,Approval_Status)";
                SSQL = SSQL + " Values('" + SessionCcode + "','" + SessionLcode + "','" + dt.Rows[i]["Wages"].ToString() + "','" + dt.Rows[i]["MachineID"].ToString() + "','" + dt.Rows[i]["ExistingCode"].ToString() + "',";
                SSQL = SSQL + "'" + dt.Rows[i]["EmpName"].ToString() + "','" + dt.Rows[i]["OTDate_Str"].ToString() + "','" + Convert.ToDateTime(dt.Rows[i]["OTDate_Str"].ToString()).ToString("yyyy/MM/dd") + "','" + dt.Rows[i]["OTHrs"].ToString() + "',";
                SSQL = SSQL + "GetDate(),'" + SessionUserName + "','" + dt.Rows[i]["SPG_Inc"].ToString() + "','" + dt.Rows[i]["Dept_Name"].ToString() + "','" + dt.Rows[i]["Designation"].ToString() + "','" + dt.Rows[i]["Food_Inc"].ToString() + "','0')";
                objdata.RptEmployeeMultipleDetails(SSQL);


            }
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('OT HOURS Saved Successfully..');", true);
            Clear_All_Field();
        }
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        Clear_All_Field();

    }

    protected void GridDeleteEnquiryClick(object sender, CommandEventArgs e)
    {
        //string query = "";
        //DataTable DT = new DataTable();
        //SSQL = "Select * from Weekly_OTHours where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        //SSQL = SSQL + " and MachineID='" + e.CommandName.ToString() + "'";
        //SSQL = SSQL + " And OTDate_Str='" + e.CommandArgument.ToString() + "'";
        //DT = objdata.RptEmployeeMultipleDetails(SSQL);
        //if (DT.Rows.Count != 0)
        //{
        //    query = "Delete from Weekly_OTHours where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        //    SSQL = SSQL + " and MachineID='" + e.CommandName.ToString() + "'";
        //    SSQL = SSQL + " And OTDate_Str='" + e.CommandArgument.ToString() + "'"; 
        //    objdata.RptEmployeeMultipleDetails(query);

        //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('OT HOURS Deleted Successfully');", true);

        //}
        //else
        //{
        //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Bank Not Found');", true);
        //}
        //Load_Data();



        DataTable qry_dt = new DataTable();
        bool ErrFlag = false;
        string qry = "";
        string OTDate = "";
        string OTHr = "";
        string[] OTDet = e.CommandArgument.ToString().Split(',');

        if (OTDet.Length == 2)
        {
            OTDate = OTDet[0].ToString();
            OTHr = OTDet[1].ToString();
        }

        DataTable dt = new DataTable();
        dt = (DataTable)ViewState["ItemTable"];
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            if (dt.Rows[i]["ExistingCode"].ToString() == e.CommandName.ToString() && dt.Rows[i]["OTDate_Str"].ToString() == OTDate.ToString())
            {
                //dt.Rows.RemoveAt(i);
                //dt.AcceptChanges();

                SSQL = "Delete from OTHours where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                SSQL = SSQL + " And TokenNo[ExistingCode]='" + e.CommandName.ToString() + "'";
                SSQL = SSQL + "  And OTDate_Str='" + OTDate.ToString() + "'";
                objdata.RptEmployeeMultipleDetails(SSQL);



                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Deleted Successfully..');", true);

            }
        }
        ViewState["ItemTable"] = dt;
        Load_OTHrs();
        Load_OLD_data();
    }

    protected void GridEditEntryClick(object sender, CommandEventArgs e)
    {
        DataTable DT_Check = new DataTable();
        string OTDate = "";
        string OTHr = "";
        string[] OTDet = e.CommandArgument.ToString().Split(',');

        if (OTDet.Length == 2)
        {
            OTDate = OTDet[0].ToString();
            OTHr = OTDet[1].ToString();
        }

        SSQL = "Select *from Employee_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        SSQL = SSQL + " And MachineID='" + e.CommandName.ToString() + "'";
        DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);

        if (DT_Check.Rows.Count != 0)
        {
            ddlWages.SelectedValue = DT_Check.Rows[0]["Wages"].ToString();
            //ddlWages_SelectedIndexChanged(sender, e);
            txtMachineID.SelectedValue = e.CommandName.ToString();
            txtMachineID_SelectedIndexChanged(sender, e);

            txtOTDate.Text = OTDate.ToString();
            txtOTHours.Text = OTHr.ToString();

            DataTable DT = new DataTable();
            //get datatable from view state   
            DT = (DataTable)ViewState["ItemTable"];
            for (int i = 0; i < DT.Rows.Count; i++)
            {
                if (DT.Rows[i]["MachineID"].ToString() == e.CommandName.ToString() && DT.Rows[i]["OTDate_Str"].ToString() == OTDate.ToString())
                {
                    DT.Rows.RemoveAt(i);
                    DT.AcceptChanges();
                }
            }
            ViewState["ItemTable"] = DT;
        }

        Load_OLD_data();
    }
    //protected void GridEditEntryClick(object sender, CommandEventArgs e)
    //{
    //DataTable DT_Check = new DataTable();
    //string OTDate = "";
    //string OTHr = "";
    //string[] OTDet=e.CommandArgument.ToString().Split(',');

    //if (OTDet.Length == 2)
    //{
    //    OTDate = OTDet[0].ToString();
    //    OTHr = OTDet[1].ToString();
    //}

    //SSQL = "Select *from Employee_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
    //SSQL = SSQL + " And MachineID='" + e.CommandName.ToString() + "'";
    //DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);

    //if (DT_Check.Rows.Count != 0)
    //{
    //    ddlWages.SelectedValue = DT_Check.Rows[0]["Wages"].ToString();
    //    ddlWages_SelectedIndexChanged(sender, e);
    //    txtMachineID.SelectedValue = e.CommandName.ToString();
    //    txtMachineID_SelectedIndexChanged(sender, e);

    //    txtOTDate.Text = OTDate.ToString();
    //    txtOTHours.Text = OTHr.ToString();
    //}
    //Load_Data();
    //}

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        bool ErrFlag = false;
        DataTable DT = new DataTable();
        DataRow dr = null;

        if (txtOTHours.Text == "" || txtOTHours.Text == "0")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the OT Hours...!');", true);
        }

        if (!ErrFlag)
        {
            if (ViewState["ItemTable"] != null)
            {
                //get datatable from view state   
                DT = (DataTable)ViewState["ItemTable"];

                //check Item Already add or not
                for (int i = 0; i < DT.Rows.Count; i++)
                {
                    if (DT.Rows[i]["MachineID"].ToString().ToUpper() == txtMachineID.SelectedValue.ToString().ToUpper() && DT.Rows[i]["OTDate_Str"].ToString() == txtOTDate.Text.ToString())
                    {
                        ErrFlag = true;
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('This Employee Already Added..');", true);
                    }
                }
                if (!ErrFlag)
                {
                    dr = DT.NewRow();
                    dr["MachineID"] = txtMachineID.SelectedItem.Text;
                    dr["ExistingCode"] = txtTokenNo.Text;
                    dr["EmpName"] = txtEmpName.Text;
                    dr["OTDate_Str"] = txtOTDate.Text;
                    dr["OTHrs"] = txtOTHours.Text;
                    dr["Dept_Name"] = txtDepartment.Text;
                    dr["Designation"] = txtDesignation.Text;
                    dr["Wages"] = ddlWages.SelectedItem.Text;
                    dr["SPG_Inc"] = chkSPGInc.Checked;
                    dr["Food_Inc"] = chkFoodAllownace.Checked;
                    DT.Rows.Add(dr);
                    ViewState["ItemTable"] = DT;
                    Repeater1.DataSource = DT;
                    Repeater1.DataBind();
                    Load_OLD_data();

                    // ddlWages.SelectedValue = "-Select-";
                    txtMachineID.SelectedValue = "-Select-";
                    txtEmpName.Text = "";
                    txtDepartment.Text = "";
                    txtDesignation.Text = "";
                    //  txtOTDate.Text = ""; 
                    txtOTHours.Text = "";
                    txtTokenNo.Text = "";
                    chkSPGInc.Checked = true;
                    chkFoodAllownace.Checked = true;
                }
            }
            else
            {
                dr = DT.NewRow();
                dr["MachineID"] = txtMachineID.SelectedItem.Text;
                dr["ExistingCode"] = txtTokenNo.Text;
                dr["EmpName"] = txtEmpName.Text;
                dr["OTDate_Str"] = txtOTDate.Text;
                dr["OTHrs"] = txtOTHours.Text;
                dr["Dept_Name"] = txtDepartment.Text;
                dr["Designation"] = txtDesignation.Text;
                dr["Wages"] = ddlWages.SelectedItem.Text;
                dr["SPG_Inc"] = chkSPGInc.Checked;
                dr["Food_Inc"] = chkFoodAllownace.Checked;
                DT.Rows.Add(dr);
                ViewState["ItemTable"] = DT;
                Repeater1.DataSource = DT;
                Repeater1.DataBind();
                Load_OLD_data();

                ddlWages.SelectedValue = "-Select-";
                txtMachineID.SelectedValue = "-Select-";
                txtEmpName.Text = "";
                txtDepartment.Text = "";
                txtDesignation.Text = "";
                txtOTDate.Text = ""; txtOTHours.Text = "";
                txtTokenNo.Text = "";
                chkSPGInc.Checked = true;
                chkFoodAllownace.Checked = true;
            }
        }
    }

    protected void btnView_Click(object sender, EventArgs e)
    {
        Load_Data();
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
            txtDepartment.Text = DT.Rows[0]["DeptName"].ToString();
            txtDesignation.Text = DT.Rows[0]["Designation"].ToString();
        }
        else
        {
            txtMachineID.SelectedValue = "-Select-";
            txtEmpName.Text = "";
            txtDepartment.Text = "";
            txtDesignation.Text = "";
            //txtTokenNo.Text = "";
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Token No not Data found.!');", true);
        }
    }

    protected void btnExcelUpload_Click(object sender, EventArgs e)
    {
        try
        {
            bool ErrFlag = false;

            string _pathToSave = "/asset/uploads/OT/";

            if (FileUpload.HasFile)
            {

                if (!Directory.Exists(Server.MapPath(_pathToSave)))
                {
                    Directory.CreateDirectory(Server.MapPath(_pathToSave));
                }
                FileUpload.SaveAs(Server.MapPath(_pathToSave + FileUpload.FileName));

            }

            if (!ErrFlag)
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
                else
                {
                    ErrFlag = true;
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Excel Format Mismatch, Kindly Check it Out.....');", true);
                }

                string SSQL = "";

                if (DT.Rows.Count > 0)
                {
                    DataTable dtExcel = new DataTable();

                    DT.Columns.Add("CreateOn");
                    DT.Columns.Add("Unit");
                    DT.Columns.Add("TransNo");

                    string TransNo = DateTime.Now.ToString("ddMMyyyyhhmmss");

                    for (int i = 0; DT.Rows.Count > i; i++)
                    {
                        DT.Rows[i]["CreateOn"] = DateTime.Now.ToString("dd/MM/yyyy hh:mm:sss");
                        DT.Rows[i]["Unit"] = SessionLcode;
                        DT.Rows[i]["TransNo"] = TransNo;
                    }


                    String constr = ConfigurationManager.AppSettings["ConnectionString"];
                    using (SqlConnection connection = new SqlConnection(constr))
                    using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection))
                    {
                        connection.Open();
                        bulkCopy.DestinationTableName = "OTHours_Demo";

                        bulkCopy.WriteToServer(DT);
                        connection.Close();
                    }

                    for (int i = 0; DT.Rows.Count > i; i++)
                    {

                        SSQL = " Select * from OTHours_Demo where Unit='" + SessionLcode + "' and TransNo='" + TransNo + "'";
                        SSQL = SSQL + " And EmpNo='" + DT.Rows[i]["EmpNo"].ToString() + "' ";
                        SSQL = SSQL + " And Convert(Date,Date,105)=Convert(Date,'" + DT.Rows[i]["Date"].ToString() + "',105) ";

                        dtExcel = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (dtExcel.Rows.Count > 1)
                        {
                            ErrFlag = true;
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Same Employee in Same Date Duplicate Record, " + DT.Rows[i]["EmpNo"].ToString() + "..');", true);
                        }

                        //Activate Check
                        SSQL = " Select FirstName,DeptName,SubSection_Name from Employee_Mst Where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' And ";
                        SSQL = SSQL + " ExistingCode='" + DT.Rows[i]["EmpNo"].ToString() + "' and IsActive='Yes'";

                        dtExcel = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (dtExcel.Rows.Count > 0)
                        {

                        }
                        else
                        {
                            ErrFlag = true;
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('This Employee Already Deactive, " + DT.Rows[i]["EmpNo"].ToString() + "..');", true);

                            //SSQL = "Insert into OT_Emp_Temp (EmpNo,Date,OT_HR,Shift,Type) values('" + DT.Rows[i]["EmpNo"].ToString() + "',";
                            //SSQL = SSQL + " '" + DT.Rows[i]["Date"].ToString() + "','" + DT.Rows[i]["OT_Hours"].ToString() + "',";
                            //SSQL = SSQL + " '" + DT.Rows[i]["ShiftName"].ToString() + "','IsActive')";

                            //objdata.RptEmployeeMultipleDetails(SSQL);
                        }


                        //OT Eligible Check
                        SSQL = " Select FirstName,DeptName,SubSection_Name from Employee_Mst Where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' And ";
                        SSQL = SSQL + " ExistingCode='" + DT.Rows[i]["EmpNo"].ToString() + "' and OTEligible='Yes'  ";

                        dtExcel = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (dtExcel.Rows.Count > 0)
                        {

                        }
                        else
                        {
                            ErrFlag = true;
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('This Employee Not Eligible For OT , " + DT.Rows[i]["EmpNo"].ToString() + "..');", true);

                            //SSQL = "Insert into OT_Emp_Temp (EmpNo,Date,OT_HR,Shift,Type) values('" + DT.Rows[i]["EmpNo"].ToString() + "',";
                            //SSQL = SSQL + " '" + DT.Rows[i]["Date"].ToString() + "','" + DT.Rows[i]["OT_Hours"].ToString() + "',";
                            //SSQL = SSQL + " '" + DT.Rows[i]["ShiftName"].ToString() + "','OTEligible')";

                            //objdata.RptEmployeeMultipleDetails(SSQL);

                        }


                        //Present Check
                        SSQL = "Select Present,Format(cast(TimeIN as datetime),'HH:mm')[TimeIN] from LogTime_Days where CompCode='" + SessionCcode + "' ";
                        SSQL = SSQL + " And LocCode='" + SessionLcode + "' and MachineID ='" + DT.Rows[i]["EmpNo"].ToString() + "' ";
                        SSQL = SSQL + " And Convert(Date,Attn_Date_Str,105)=Convert(Date,'" + DT.Rows[i]["Date"].ToString() + "',105)";

                        dtExcel = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (dtExcel.Rows.Count > 0)
                        {
                            if (dtExcel.Rows[0]["Present"].ToString() == "1.0")
                            {

                            }
                            else
                            {
                                ErrFlag = true;
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('This Employee " + DT.Rows[i]["EmpNo"].ToString() + ", Not Present For This Date " + DT.Rows[i]["Date"].ToString() + "..');", true);
                            }
                        }
                        else
                        {
                            ErrFlag = true;
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('This Employee " + DT.Rows[i]["EmpNo"].ToString() + ", Not Present For This Date " + DT.Rows[i]["Date"].ToString() + "..');", true);
                        }
                    }

                    if (!ErrFlag)
                    {
                        for (int i = 0; DT.Rows.Count > i; i++)
                        {
                            ErrFlag = false;
                            SSQL = " Select FirstName,DeptName,SubSection_Name from Employee_Mst Where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' And ";
                            SSQL = SSQL + " ExistingCode='" + DT.Rows[i]["EmpNo"].ToString() + "' and IsActive='Yes' and OTEligible='Yes'  ";

                            dtExcel = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (dtExcel.Rows.Count > 0)
                            {

                                DataTable DT_OT_ExData = new DataTable();

                                SSQL = " Select * from OTHours where CCode='" + SessionCcode + "' and  LCode='" + SessionLcode + "' and TokenNo='" + DT.Rows[i]["EmpNo"].ToString() + "' ";
                                SSQL = SSQL + "  and Convert(Date,TranDate,105)= Convert(Date,'" + DT.Rows[i]["Date"].ToString() + "',105) ";

                                DT_OT_ExData = objdata.RptEmployeeMultipleDetails(SSQL);

                                if (DT_OT_ExData.Rows.Count > 0)
                                {
                                    SSQL = " Delete from OTHours Where CCode='" + SessionCcode + "' and  LCode='" + SessionLcode + "' and TokenNo='" + DT.Rows[i]["EmpNo"].ToString() + "' ";
                                    SSQL = SSQL + " And Convert(Date,TranDate,105)=Convert(Date,'" + DT.Rows[i]["Date"].ToString() + "',105) ";

                                    DT_OT_ExData = objdata.RptEmployeeMultipleDetails(SSQL);
                                }


                                DataTable DT_Shift = new DataTable();

                                SSQL = " Select EndTime,StartOUT_Days,EndOUT_Days from Shift_Mst Where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And ShiftDesc='" + DT.Rows[i]["ShiftName"].ToString() + "'";

                                DT_Shift = objdata.RptEmployeeMultipleDetails(SSQL);

                                if (DT_Shift.Rows.Count > 0)
                                {
                                    DataTable DT_DateAttn = new DataTable();

                                    SSQL = "Select Present,Format(cast(TimeIN as datetime),'HH:mm')[TimeIN] from LogTime_Days where CompCode='" + SessionCcode + "' ";
                                    SSQL = SSQL + " And LocCode='" + SessionLcode + "' and MachineID ='" + DT.Rows[i]["EmpNo"].ToString() + "' ";
                                    SSQL = SSQL + " And Convert(Date,Attn_Date_Str,105)=Convert(Date,'" + DT.Rows[i]["Date"].ToString() + "',105)";

                                    DT_DateAttn = objdata.RptEmployeeMultipleDetails(SSQL);

                                    if (DT_DateAttn.Rows.Count > 0)
                                    {
                                        if (Convert.ToDecimal(DT_DateAttn.Rows[0]["Present"].ToString()) == 1)
                                        {

                                            DateTime ShiftdateEndIN_Check = new DateTime();
                                            string Time_IN_Date_Merge = "";
                                            string Out_Time_Check = "";
                                            string FromDate = "";
                                            string InTime = DT_DateAttn.Rows[0]["TimeIN"].ToString();
                                            string Shift_OutTime = DT_Shift.Rows[0]["EndTime"].ToString();

                                            string OT_Hour = DT.Rows[i]["OT_Hours"].ToString();

                                            string OutTime = OT_Hour;
                                            //string[] Time_Spilit1 = OutTime.Split(':');

                                            if (Convert.ToInt32(OutTime[0]) < 12)
                                            {
                                                FromDate = Convert.ToDateTime(DT.Rows[i]["Date"].ToString()).AddDays(1).ToString();
                                            }
                                            else
                                            {
                                                FromDate = Convert.ToDateTime(DT.Rows[i]["Date"].ToString()).AddDays(0).ToString();
                                            }

                                            Time_IN_Date_Merge = Convert.ToDateTime(FromDate).ToString("dd/MM/yyyy") + " " + Shift_OutTime;
                                            ShiftdateEndIN_Check = Convert.ToDateTime(Time_IN_Date_Merge);
                                            ShiftdateEndIN_Check = ShiftdateEndIN_Check.AddHours(Convert.ToDouble(DT.Rows[i]["OT_Hours"].ToString()));

                                            Out_Time_Check = String.Format("{0:HH:mm}", ShiftdateEndIN_Check);

                                            DataTable dtItemDet = new DataTable();

                                            SSQL = " Insert into OTHours(EmpName,Dept,TokenNo,InTime,OutTime,OTHrs,TranDate,Subsection,Status,CCode,LCode,";
                                            SSQL = SSQL + " Update_Status,CreateBy,CreateOn,ShiftName) Values('" + dtExcel.Rows[0]["FirstName"].ToString() + "',";
                                            SSQL = SSQL + " '" + dtExcel.Rows[0]["DeptName"].ToString() + "','" + DT.Rows[i]["EmpNo"].ToString() + "',";
                                            SSQL = SSQL + " '" + InTime + "','" + Out_Time_Check + "','" + OT_Hour + "',";
                                            SSQL = SSQL + " '" + DT.Rows[i]["Date"].ToString() + "','" + dtExcel.Rows[0]["SubSection_Name"].ToString() + "',";
                                            SSQL = SSQL + " '0','" + SessionCcode + "','" + SessionLcode + "','OT Bulk Upload','" + SessionUserName + "',";
                                            SSQL = SSQL + " GetDate(),'" + DT.Rows[i]["ShiftName"].ToString().ToUpper() + "')";

                                            objdata.RptEmployeeMultipleDetails(SSQL);
                                        }
                                    }

                                }
                            }
                            else
                            {
                                string EmpNo;
                                EmpNo = DT.Rows[i]["EmpNo"].ToString();

                                lbluploadNewSapNo.Visible = true;


                                lbluploadNewSapNo.Text = lbluploadNewSapNo.Text + EmpNo + ",";
                            }

                        }
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('OT Details Upload Successfully.!');", true);
                    }
                    DataTable DT_OT = new DataTable();

                    SSQL = " Select EmpName,Dept[Dept_Name],TokenNo[ExistingCode],InTime[FromTime],OutTime[ToTime],OTHrs,TranDate[OTDate_Str], ";
                    SSQL = SSQL + " Subsection,ShiftName From OTHours Where CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And Status='0' And Update_Status='OT Bulk Upload' ";

                    DT_OT = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_OT.Rows.Count > 0)
                    {
                        Repeater1.DataSource = DT_OT;
                        Repeater1.DataBind();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            lblErr.Text = ex.ToString();
        }
    }

    protected void btnExcelDownLoad_Click(object sender, EventArgs e)
    {
        try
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
            workSheet.Cells[1, 1].Value = "EmpNo";
            workSheet.Cells[1, 2].Value = "Date";
            workSheet.Cells[1, 3].Value = "OT_Hours";
            workSheet.Cells[1, 4].Value = "ShiftName";

            workSheet.Column(1).AutoFit();
            workSheet.Column(2).AutoFit();
            workSheet.Column(3).AutoFit();
            workSheet.Column(4).AutoFit();

            string excelName = "OT_Upload_" + Convert.ToDateTime(DateTime.Now).ToString("mmss");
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
        catch (Exception ex)
        {

        }
    }

    protected void btnDeleteEnquiry_Grid_Command(object sender, CommandEventArgs e)
    {
        DataTable qry_dt = new DataTable();
        bool ErrFlag = false;
        string qry = "";
        string OTDate = "";
        string OTHr = "";
        string[] OTDet = e.CommandArgument.ToString().Split(',');

        if (OTDet.Length == 2)
        {
            OTDate = OTDet[0].ToString();
            OTHr = OTDet[1].ToString();
        }

        DataTable dt = new DataTable();
        dt = (DataTable)ViewState["ItemTable"];
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            if (dt.Rows[i]["ExistingCode"].ToString() == e.CommandName.ToString() && dt.Rows[i]["OTDate_Str"].ToString() == OTDate.ToString())
            {
                //dt.Rows.RemoveAt(i);
                //dt.AcceptChanges();

                SSQL = "Delete from OTHours where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                SSQL = SSQL + " And TokenNo[ExistingCode]='" + e.CommandName.ToString() + "'";
                SSQL = SSQL + "  And OTDate_Str='" + OTDate.ToString() + "'";
                objdata.RptEmployeeMultipleDetails(SSQL);



                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Deleted Successfully..');", true);

            }
        }
        ViewState["ItemTable"] = dt;
        Load_OTHrs();
        Load_OLD_data();
    }
}
