using System;
using System.Collections;
using System.Configuration;
using System.Data;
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
using OfficeOpenXml;
using OfficeOpenXml.Style;


public partial class Department_Allot : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();

    string SessionCcode;
    string SessionLcode;
    string SessionUserID;
    string SessionUserName;
    string SessionRights;
    string SessionCC;
    string SSQL = "";
    bool ErrFlag = true;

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
            Page.Title = "HR Module :: Department Allocation";
            Load_Data_EmpDet();
            Load_Data_Dept();
            Load_Data_Shift();
            Load_Data_Category();
            Initial_Data_Referesh();

            if (Session["TRS"] == null)
            {
                SessionCC = "";
                txtdate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            }
            else
            {
                SessionCC = Session["TrainingID"].ToString();
                hfID.Value = SessionCC;
                BtnSearch(sender, e);
            }

        }
        Load_OLD_Data();
    }

    private void Load_Data_EmpDet()
    {
        string query = "";
        DataTable DT = new DataTable();

        //Repeater1.DataSource = DT;
        //Repeater1.DataBind();

        ddlempno.Items.Clear();
        query = "Select CONVERT(nvarchar(10),ExistingCode) as EmpNo from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        DT = objdata.RptEmployeeMultipleDetails(query);
        ddlempno.DataSource = DT;
        DataRow dr = DT.NewRow();
        dr["EmpNo"] = "-Select-";
        dr["EmpNo"] = "-Select-";
        DT.Rows.InsertAt(dr, 0);
        ddlempno.DataTextField = "EmpNo";
        ddlempno.DataValueField = "EmpNo";
        ddlempno.DataBind();

    }

    private void Load_Data_Dept()
    {
        DataTable DT = new DataTable();
        SSQL = " Select DeptName from Department_Mst";
        DT = objdata.RptEmployeeMultipleDetails(SSQL);
        ddldeptallot.DataSource = DT;
        ddldeptallot.DataValueField = "DeptName";
        ddldeptallot.DataTextField = "DeptName";
        ddldeptallot.DataBind();
        ddldeptallot.Items.Insert(0, new ListItem("-Select-", "-Select-", true));
    }

    private void Load_Data_Category()
    {
        DataTable DT = new DataTable();
        SSQL = " Select * from MstCategory";
        DT = objdata.RptEmployeeMultipleDetails(SSQL);
        ddlCategroy.DataSource = DT;
        ddlCategroy.DataValueField = "CatID";
        ddlCategroy.DataTextField = "Category";
        ddlCategroy.DataBind();
        ddlCategroy.Items.Insert(0, new ListItem("-Select-", "-Select-", true));
    }
    private void Load_Data_Shift()
    {
        DataTable DT = new DataTable();
        SSQL = " Select ShiftDesc from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        DT = objdata.RptEmployeeMultipleDetails(SSQL);
        ddlshift.DataSource = DT;
        ddlshift.DataValueField = "ShiftDesc";
        ddlshift.DataTextField = "ShiftDesc";
        ddlshift.DataBind();
        ddlshift.Items.Insert(0, new ListItem("-Select-", "-Select-", true));
    }


    private void Initial_Data_Referesh()
    {
        DataTable Dt = new DataTable();
        Dt.Columns.Add(new DataColumn("EmpNo", typeof(string)));
        Dt.Columns.Add(new DataColumn("EmpName", typeof(string)));
        Dt.Columns.Add(new DataColumn("Designation", typeof(string)));
        Dt.Columns.Add(new DataColumn("Dept_Allot", typeof(string)));

        Repeater1.DataSource = Dt;
        Repeater1.DataBind();

        ViewState["EmpNo"] = Repeater1.DataSource;
    }
    private void Load_OLD_Data()
    {
        DataTable dt = new DataTable();
        dt = (DataTable)ViewState["EmpNo"];
        Repeater1.DataSource = dt;
        Repeater1.DataBind();
    }
    protected void btnadd_Click(Object sender, EventArgs e)
    {
        DataTable DT = new DataTable();
        bool ErrFlag = false;
        DataRow dr = null;
        DT = (DataTable)ViewState["EmpNo"];

        for (int j = 0; j < DT.Rows.Count; j++)
        {
            if (DT.Rows[j]["EmpNo"].ToString() == ddlempno.SelectedItem.Text)
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('Already Empno is added...');", true);
            }
        }

        if (!ErrFlag)
        {
            dr = DT.NewRow();

            dr["EmpNo"] = ddlempno.SelectedValue;
            dr["EmpName"] = txtEmpName.Text;
            dr["Designation"] = txtdesignation.Text;
            dr["Dept_Allot"] = ddldeptallot.SelectedItem.Text;

            DT.Rows.Add(dr);
            ViewState["EmpNo"] = DT;
            Repeater1.DataSource = DT;
            Repeater1.DataBind();


            ddlempno.ClearSelection();
            txtEmpName.Text = "";
            txtdesignation.Text = "";
            ddldeptallot.ClearSelection();

        }
    }



    protected void ddlempno_SelectedIndexChanged(object sender, EventArgs e)
    {
        string query = "";
        DataTable DT = new DataTable();

        query = "Select* from Employee_Mst where CompCode = '" + SessionCcode + "' And LocCode = '" + SessionLcode + "'";
        query = query + " And ExistingCode='" + ddlempno.SelectedValue + "'";
        DT = objdata.RptEmployeeMultipleDetails(query);

        if (DT.Rows.Count != 0)
        {

            txtEmpName.Text = DT.Rows[0]["FirstName"].ToString();
            txtdesignation.Text = DT.Rows[0]["Designation"].ToString();
        }
        else
        {
            txtEmpName.Text = "";
            txtdesignation.Text = "";
        }
    }

    protected void BtnSearch(Object sender, EventArgs e)
    {
        SSQL = "Select * from Mst_DepartmentAttocation_Main  where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'  And DeptAllotID='" + hfID.Value + "'";
        DataTable dt = objdata.RptEmployeeMultipleDetails(SSQL);
        if (dt.Rows.Count > 0)
        {
            txtdate.Text = dt.Rows[0]["TransDate"].ToString();
            ddlshift.SelectedItem.Text = dt.Rows[0]["Shift"].ToString();
        }

        SSQL = "select * from Mst_DepartmentAttocation_Sub where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'  And DeptAllotID='" + hfID.Value + "'";
        DataTable SQ = objdata.RptEmployeeMultipleDetails(SSQL);
        if (SQ.Rows.Count > 0)
        {
            ViewState["EmpNo"] = SQ;
            Repeater1.DataSource = SQ;
            Repeater1.DataBind();
        }
        btnSave.Text = "Update";
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {

        string SaveMode = "Insert";
        string query = "";
        DataTable Dt = new DataTable();
        bool ErrFlag = false;

        SSQL = " Select* from Mst_DepartmentAttocation_Main where Ccode = '" + SessionCcode + "' And Lcode = '" + SessionLcode + "'";
        SSQL += " And TransDate='" + txtdate.Text + "' And Shift='" + ddlshift.SelectedItem.Text + "'";
        Dt = objdata.RptEmployeeMultipleDetails(SSQL);
        if (Dt.Rows.Count > 0)
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Already Alloted For this Date and Shift...');", true);
        }

        if (!ErrFlag)
        {
            if (btnSave.Text != "Update")
            {
                TransactionNoGenerate TransNO = new TransactionNoGenerate();
                string Auto_Transaction_No = "";
                if (Auto_Transaction_No == "")
                {
                    Auto_Transaction_No = TransNO.Auto_Generate_No_Numbering_Setup_Master(SessionCcode, SessionLcode, "Department Allocation", "3");
                }
                hfID.Value = Auto_Transaction_No;
            }

            if (btnSave.Text == "Update")
            {
                query = " Delete from Mst_DepartmentAttocation_Main where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'  And DeptAllotID='" + hfID.Value + "'";
                objdata.RptEmployeeMultipleDetails(query);
                query = " Delete from Mst_DepartmentAttocation_Sub where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'  And DeptAllotID='" + hfID.Value + "'";
                objdata.RptEmployeeMultipleDetails(query);
            }



            query = " Insert Into Mst_DepartmentAttocation_Main (Ccode,Lcode,DeptAllotID,TransDate,Shift,Status,Created_date)";
            query = query + " Values ('" + SessionCcode + "','" + SessionLcode + "','" + hfID.Value + "','" + txtdate.Text + "','" + ddlshift.SelectedValue + "','Add',GETDATE())";
            objdata.RptEmployeeMultipleDetails(query);


            Dt = (DataTable)ViewState["EmpNo"];

            for (int i = 0; i < Dt.Rows.Count; i++)
            {

                query = "Insert into Mst_DepartmentAttocation_Sub (Ccode,Lcode,DeptAllotID,TransDate,Shift,Empno,EmpName,Designation,Dept_Allot) ";
                query = query + " Values('" + SessionCcode + "','" + SessionLcode + "','" + hfID.Value + "','" + txtdate.Text + "','" + ddlshift.SelectedItem.Text + "','" + Dt.Rows[i]["EmpNo"].ToString() + "','" + Dt.Rows[i]["EmpName"].ToString() + "','" + Dt.Rows[i]["Designation"].ToString() + "',";
                query = query + " '" + Dt.Rows[i]["Dept_Allot"].ToString() + "')";
                objdata.RptEmployeeMultipleDetails(query);


            }

            if (SaveMode == "Insert")
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('Allocation Details Saved Successfully');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('Aloocation Details Updated Successfully');", true);
            }

            Response.Redirect("DepartmentAllot_Main.aspx");

        }

    }

    protected void btnDeleteEnquiry_GridClick(object sender, CommandEventArgs e)
    {
        DataTable DT = new DataTable();
        string query = "";
        DataTable dt = new DataTable();
        dt = (DataTable)ViewState["EmpNo"];
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            if (dt.Rows[i]["EmpNo"].ToString() == e.CommandName.ToString())
            {
                dt.Rows.RemoveAt(i);
                dt.AcceptChanges();
            }
        }
        ViewState["EmpNo"] = dt;
        Load_OLD_Data();

    }

    private void Clear_All_Fields()
    {
        txtdate.Text = DateTime.Now.ToString("dd/MM/yyyy");
        ddlempno.ClearSelection();
        txtEmpName.Text = "";
        txtdesignation.Text = "";
        ddlshift.ClearSelection();
        Initial_Data_Referesh();

    }
    protected void btnClear_Click(Object Sender, EventArgs e)
    {
        Clear_All_Fields();
    }
    protected void btnBack_Click(object sender, EventArgs e)
    {
        Response.Redirect("DepartmentAllot_Main.aspx");
    }

    protected void btnExcelUpload_Click(object sender, EventArgs e)
    {
        bool ErrFlag = false;

        decimal tmpindex = 0;

        try
        {
            //lblErrorMsg.Text = "";
            string _pathToSave = "/Upload/Training/";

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
                if (Path.GetExtension(FileUpload.FileName) == ".xlsx" || Path.GetExtension(FileUpload.FileName) == ".xls")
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
                    DataTable dtExcel = new DataTable();

                    for (int i = 0; DT.Rows.Count > i; i++)
                    {
                        tmpindex = i;

                        ErrFlag = false;

                        SSQL = "Select Empno,FirstName,Designation from Employee_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' And ";
                        SSQL = SSQL + " EmpNo='" + DT.Rows[i][0].ToString() + "' ";

                        dtExcel = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (dtExcel.Rows.Count > 0)
                        {
                            DataTable dtItemDet = new DataTable();

                            dtItemDet = (DataTable)ViewState["EmpNo"];

                            for (int k = 0; dtItemDet.Rows.Count > k; k++)
                            {
                                if (dtItemDet.Rows[k]["EmpNo"].ToString() == dtExcel.Rows[0]["EmpNo"].ToString())
                                {

                                    ErrFlag = true;
                                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('This Item Already Added..');", true);

                                    //DupliSapNo = dtItemDet.Rows[k]["SAPNo"].ToString();

                                }
                            }
                            if (!ErrFlag)
                            {
                                dr = dtItemDet.NewRow();
                                dr["EmpNo"] = DT.Rows[i][0].ToString();
                                dr["EmpName"] = dtExcel.Rows[0]["FirstName"].ToString();
                                dr["Designation"] = dtExcel.Rows[0]["Designation"].ToString();


                                dtItemDet.Rows.Add(dr);
                                ViewState["EmpNo"] = dtItemDet;
                                Repeater1.DataSource = dtItemDet;
                                Repeater1.DataBind();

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
