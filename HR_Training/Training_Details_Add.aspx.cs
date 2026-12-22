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


public partial class Default2 : System.Web.UI.Page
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
            Response.Redirect("Default.aspx");
            Response.Write("Your session expired");
        }
        SessionCcode = Session["Ccode"].ToString();
        SessionLcode = Session["Lcode"].ToString();
        SessionUserName = Session["Usernmdisplay"].ToString();
        SessionUserID = Session["UserId"].ToString();
        //SessionRights = Session["Rights"].ToString();

        if (!IsPostBack)
        {
            Page.Title = "HR Module :: Training Details Add";
            //HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Link_Admin_Master"));
            //li.Attributes.Add("class", "droplink active open");  
            Load_Data_EmpDet();
            Load_Training();
            Initial_Data_Referesh();

            if (Session["TRS"] == null)
            {
                SessionCC = "";
            }
            else
            {
                SessionCC = Session["TrainingID"].ToString();
                hfID.Value = SessionCC;
                //txttraineedate.Text = Session["Date"].ToString();
                BtnSearch(sender, e);
            }

        }
        Load_OLD_Data();
    }

    private void Load_Data()
    {
        string query = "";
        DataTable Dt = new DataTable();
        query = "Select * from Training_Details  where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        Dt = objdata.RptEmployeeMultipleDetails(query);
        Repeater1.DataSource = Dt;
        Repeater1.DataBind();
        ViewState["EmpNo"] = Repeater1.DataSource;
    }
    private void Load_Training()
    {
        string query = "";
        DataTable Dt = new DataTable();
        query = "Select * from MstTraining  where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "'";
        Dt = objdata.RptEmployeeMultipleDetails(query);
        ddltraineename.DataSource = Dt;
        ddltraineename.DataValueField = "Training";
        ddltraineename.DataTextField = "Training";
        ddltraineename.DataBind();
        ddltraineename.Items.Insert(0, new ListItem("-Select-", "-Select-"));
    }

    private void Load_Data_EmpDet()
    {
        string query = "";
        DataTable DT = new DataTable();

        //Repeater1.DataSource = DT;
        //Repeater1.DataBind();

        ddlempno.Items.Clear();
        query = "Select CONVERT(varchar(10), EmpNo) as EmpNo from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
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


    private void Initial_Data_Referesh()
    {
        DataTable Dt = new DataTable();
        Dt.Columns.Add(new DataColumn("EmpNo", typeof(string)));
        Dt.Columns.Add(new DataColumn("EmpName", typeof(string)));
        Dt.Columns.Add(new DataColumn("Designation", typeof(string)));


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

    protected void txttraineehours_OnTextChanged(object sender,EventArgs e)
    {
        txtchnaged_Tot_Hours();
    }

    private void txtchnaged_Tot_Hours()
    {
        int nos = Repeater1.Items.Count;
        int tot = (nos * Convert.ToInt32(txttraineehours.Text));
        txttotal.Text = tot.ToString();
    }

    protected void btnadd_Click(Object sender, EventArgs e)
    {
        DataTable DT = new DataTable();
        bool ErrFlag = false;
        DataRow dr = null;
        DT = (DataTable)ViewState["EmpNo"];

        if (!ErrFlag)
        {
            dr = DT.NewRow();

            dr["EmpNo"] = ddlempno.SelectedValue;
            dr["EmpName"] = txtEmpName.Text;
            dr["Designation"] = txtdesignation.Text;

            DT.Rows.Add(dr);
            ViewState["EmpNo"] = DT;
            Repeater1.DataSource = DT;
            Repeater1.DataBind();


            ddlempno.SelectedIndex = 0;
            txtEmpName.Text = "";
            txtdesignation.Text = "";
            txtchnaged_Tot_Hours();

        }
    }



    protected void ddlempno_SelectedIndexChanged(object sender, EventArgs e)
    {
        string query = "";
        DataTable DT = new DataTable();

        query = "Select* from Employee_Mst where CompCode = '" + SessionCcode + "' And LocCode = '" + SessionLcode + "'";
        query = query + " And EmpNo='" + ddlempno.SelectedValue + "'";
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
        SSQL = "Select * from Training_Details_Sub  where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'  And TrainingID='" + hfID.Value + "'";
        DataTable dt = objdata.RptEmployeeMultipleDetails(SSQL);
        if (dt.Rows.Count > 0)
        {
            ddltraineename.SelectedItem.Text = dt.Rows[0]["Trainee_Name"].ToString();
            txttraineedate.Text = dt.Rows[0]["Training_Date"].ToString();
            txttraineehours.Text = dt.Rows[0]["Training_Hours"].ToString();
            txttotal.Text = dt.Rows[0]["Total_Hrs"].ToString();
            ddlType.SelectedValue = dt.Rows[0]["Types"].ToString();
        }

        SSQL = "select * from Training_Details where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'  And TrainingID='" + hfID.Value + "'";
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

        if (ddltraineename.SelectedItem.Text == "-Select-")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the Trainee Name...');", true);
        }

        if (txttraineedate.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the Trainee Date...');", true);
        }

        if (txttraineehours.Text == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the Trainee Hours...');", true);
        }

        if (!ErrFlag)
        {
            if (btnSave.Text != "Update")
            {
                TransactionNoGenerate TransNO = new TransactionNoGenerate();
                string Auto_Transaction_No = "";
                if (Auto_Transaction_No == "")
                {
                    Auto_Transaction_No = TransNO.Auto_Generate_No_Numbering_Setup_Master(SessionCcode, SessionLcode, "Training Details", "3");
                }
                hfID.Value = Auto_Transaction_No;
            }

            if (btnSave.Text == "Update")
            {
                query = " Delete from Training_Details where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'  And TrainingID='" + hfID.Value + "'";
                objdata.RptEmployeeMultipleDetails(query);
                query = " Delete from Training_Details_Sub where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'  And TrainingID='" + hfID.Value + "'";
                objdata.RptEmployeeMultipleDetails(query);
            }



            query = " Insert Into Training_Details_Sub (CompCode,LocCode,TrainingID,Trainee_Name,Training_Date,Training_Hours,Total_Hrs,Types)";
            query = query + " Values ('" + SessionCcode + "','" + SessionLcode + "','" + hfID.Value + "','" + ddltraineename.SelectedItem.Text + "','" + txttraineedate.Text + "','" + txttraineehours.Text + "','" + txttotal.Text + "','" + ddlType.SelectedValue + "')";
            objdata.RptEmployeeMultipleDetails(query);


            Dt = (DataTable)ViewState["EmpNo"];

            for (int i = 0; i < Dt.Rows.Count; i++)
            {


                query = "Insert into Training_Details (CompCode,LocCode,TrainingID,EmpNo,EmpName,Designation,Trainee_Name,Training_Date,Training_Hours,Types) ";
                query = query + " Values('" + SessionCcode + "','" + SessionLcode + "','" + hfID.Value + "','" + Dt.Rows[i]["EmpNo"].ToString() + "','" + Dt.Rows[i]["EmpName"].ToString() + "','" + Dt.Rows[i]["Designation"].ToString() + "',";
                query = query + " '" + ddltraineename.SelectedItem.Text + "','" + txttraineedate.Text + "','" + txttraineehours.Text + "','" + ddlType.SelectedValue + "')";
                objdata.RptEmployeeMultipleDetails(query);

                SSQL = "Insert into Employee_History(Ccode,Lcode,MachineID,ExistingCode,TransDate,EmpName,Reason,Created_On)";
                SSQL = SSQL + " Values('" + SessionCcode + "','" + SessionLcode + "','" + Dt.Rows[i]["EmpNo"].ToString() + "','" + Dt.Rows[i]["EmpNo"].ToString() + "','" + txttraineedate.Text + "','" + Dt.Rows[i]["EmpName"].ToString() + "','TRAINING: Undergone " + ddltraineename.SelectedItem.Text + " from " + txttraineedate.Text + " ','" + DateTime.Now.ToString("dd/MM/yyyy") + "')";
                objdata.RptEmployeeMultipleDetails(SSQL);

            }

            if (SaveMode == "Insert")
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Employee Details Saved Successfully');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Employee Details Updated Successfully');", true);
            }

            Response.Redirect("Training_Details_Main.aspx");

        }

    }

    protected void btnEditEnquiry_GridClick(object sender, CommandEventArgs e)
    {
        string query = "";
        DataTable DT = new DataTable();
        query = "Select * from Training_Details where EmpNo='" + e.CommandName.ToString() + "'";
        query = query + " And CompCode='" + SessionCcode + "'";
        query = query + " And LocCode='" + SessionLcode + "'";
        DT = objdata.RptEmployeeMultipleDetails(query);

        if (DT.Rows.Count != 0)
        {
            ddlempno.SelectedValue = DT.Rows[0]["EmpNo"].ToString();
            txtEmpName.Text = DT.Rows[0]["EmpName"].ToString();
            txtdesignation.Text = DT.Rows[0]["Designation"].ToString();

            btnSave.Text = "Update";
        }
        else
        {
            ddlempno.SelectedValue = "-Select-";
            txtEmpName.Text = "";
            txtdesignation.Text = "";

            btnSave.Text = "Update";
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
        ddlempno.SelectedValue = "-Select-";
        txtEmpName.Text = "";
        txtdesignation.Text = "";
        ddltraineename.ClearSelection();
        txttraineedate.Text = "";
        txttraineehours.Text = "";

    }
    protected void btnClear_Click(Object Sender, EventArgs e)
    {
        Clear_All_Fields();
    }
    protected void btnBack_Click(object sender, EventArgs e)
    {
        Response.Redirect("Training_Details_Main.aspx");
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

                        SSQL = "Select Empno,FirstName,Designation from Employee_Mst where CompCode='"+ SessionCcode +"' and LocCode='"+ SessionLcode +"' And ";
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

                    txtchnaged_Tot_Hours();

                }

            }
        }
        catch (Exception ex)
        {

        }
    }




}
