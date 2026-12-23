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

public partial class HR_Master_HR_CompoffCredit_Mst : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();

    string SessionCcode;
    string SessionLcode;
    string SessionUserID;
    string SessionUserName;
    string SessionRights;

    string MonthID;
    string Month;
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
            Page.Title = "PREMIER :: CH Log";
            HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Menu_Head_HR_Master"));
            li.Attributes.Add("class", "droplink active open");
            Fin_Year_Add();

            Load_Data_EmpDet();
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
    private void Load_Data_EmpDet()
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
    protected void txtEmpNo_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        string query = "";
        DataTable DT = new DataTable();

        query = "Select FirstName from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
        query = query + " And Empno='" + txtEmpNo.SelectedValue + "' And IsActive='Yes'";
        DT = objdata.RptEmployeeMultipleDetails(query);
        if (DT.Rows.Count > 0)
        {
            txtEmpName.Text = DT.Rows[0]["FirstName"].ToString();
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        string SaveMode = "Insert";
        string query = "";
        DataTable DT = new DataTable();
        bool ErrFlag = false;

        DataTable DT_NFH = new DataTable();

        if (ddlYear.SelectedValue == "-Select-")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the Comp Off Year...');", true);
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
            if (btnSave.Text == "Save")
            {
                //query = "Select * from CF_Credit_Days_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                //query = query + " And EL_Year='" + ddlYear.SelectedValue + "' And EmpNo='" + txtEmpNo.SelectedValue + "'";
                //DT_NFH = objdata.RptEmployeeMultipleDetails(query);
                //if (DT_NFH.Rows.Count != 0)
                //{
                //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('This Employee was Already Registered');", true);
                //}
                //else
                //{
                query = "Insert into CF_Credit_Days_Mst (CompCode,LocCode,EL_Year,EmpNo,EL_Days) ";
                query = query + " Values ('" + SessionCcode + "','" + SessionLcode + "','" + ddlYear.SelectedValue + "',";
                query = query + " '" + txtEmpNo.SelectedValue + "','" + txtEL_Credit_Days.Text + "')";
                objdata.RptEmployeeMultipleDetails(query);

                EL_Credit_Ledger_OP_Add();

                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Saved Successfully...!');", true);
                //}
            }
            else if (btnSave.Text == "Update")
            {
                query = "Update CF_Credit_Days_Mst set EL_Days='" + txtEL_Credit_Days.Text + "' where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                query = query + " And EL_Year='" + ddlYear.SelectedValue + "' And EmpNo='" + txtEmpNo.SelectedValue + "'";
                objdata.RptEmployeeMultipleDetails(query);

                EL_Credit_Ledger_OP_Add();

                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Updated Successfully...!');", true);
            }

        }
        Load_Data_EL_Credit();
        Clear_All_Field();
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
        string query = "";
        DataTable DT = new DataTable();
        query = "Select * from CF_Credit_Days_Mst where EmpNo='" + e.CommandName.ToString() + "'";
        query = query + " And EL_Year='" + e.CommandArgument.ToString() + "' And CompCode='" + SessionCcode + "'";
        query = query + " And LocCode='" + SessionLcode + "'";
        DT = objdata.RptEmployeeMultipleDetails(query);

        if (DT.Rows.Count != 0)
        {
            query = "Delete from CF_Credit_Days_Mst where EmpNo='" + e.CommandName.ToString() + "'";
            query = query + " And EL_Year='" + e.CommandArgument.ToString() + "' And CompCode='" + SessionCcode + "'";
            query = query + " And LocCode='" + SessionLcode + "'";
            objdata.RptEmployeeMultipleDetails(query);

            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Comp Off Credit Details Deleted Successfully');", true);

        }
        else
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Comp Off Credit Details Not Found');", true);
        }
        Load_Data_EL_Credit();
    }

    protected void GridEditEnquiryClick(object sender, CommandEventArgs e)
    {
        string query = "";
        DataTable DT = new DataTable();
        DataTable DTS= new DataTable();
        query = "Select * from CF_Credit_Days_Mst where EmpNo='" + e.CommandName.ToString() + "'";
        query = query + " And EL_Year='" + e.CommandArgument.ToString() + "' And CompCode='" + SessionCcode + "'";
        query = query + " And LocCode='" + SessionLcode + "'";
        DT = objdata.RptEmployeeMultipleDetails(query);

        if (DT.Rows.Count != 0)
        {
            query = "Select FirstName from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' and Empno='" + e.CommandName.ToString() + "'";
            query = query + " And IsActive='Yes'";
            DTS = objdata.RptEmployeeMultipleDetails(query);
            if (DTS.Rows.Count > 0)
            {
                txtEmpName.Text = DTS.Rows[0]["FirstName"].ToString();
            }
            ddlYear.SelectedValue = DT.Rows[0]["EL_Year"].ToString();
            txtEmpNo.SelectedValue = DT.Rows[0]["EmpNo"].ToString();
            txtEL_Credit_Days.Text = DT.Rows[0]["EL_Days"].ToString();

            btnSave.Text = "Update";
        }
        else
        {
            ddlYear.SelectedValue = "-Select-";
            txtEmpNo.SelectedValue = "-Select-";
            txtEL_Credit_Days.Text = "";
            btnSave.Text = "Save";
        }
    }

    private void Load_Data_EL_Credit()
    {
        string query = "";
        DataTable DT = new DataTable();
        DataTable DT_V = new DataTable();
        //query = "Select EL_Year,EmpNo,EL_Days,'0' as OP_D,'0' as T_D,'0' as CL_D from EL_Credit_Days_Mst where EL_Year='" + ddlYear.SelectedValue + "'";
        query = "Select EM.FirstName[EmpName],CF.EL_Year,CF.EmpNo,isnull(Sum(CF.Add_Days),0) as EL_Days,isnull(Sum(CF.Add_Days),0) as OP_D,";
        query = query + "isnull(Sum(CF.Minus_Days),0) as T_D,isnull((Sum(CF.Add_Days)-Sum(CF.Minus_Days)),0) as CL_D ";
        query = query + " from CF_Credit_Ledger_Det CF inner join Employee_Mst EM on CF.EmpNo=EM.EmpNo  where EL_Year='" + ddlYear.SelectedValue + "' ";

        if (ddlMonth.SelectedItem.Text != "-Select-")
        {
            //query = query + " And Convert(Datetime,Trans_Date,103)>=Convert(Datetime,'" + txtfromDate.Text + "',103)";
            query = query + " And Convert(Datetime,Trans_Date,103)<=Convert(Datetime,'" + txtTodate.Text + "',103)";
        }
        query = query + " And EM.CompCode='" + SessionCcode + "' and EM.LocCode='" + SessionLcode + "'";
        query = query + "group by CF.EL_Year,CF.EmpNo,EM.FirstName";

        DT = objdata.RptEmployeeMultipleDetails(query);
        //for (int i = 0; i < DT.Rows.Count; i++)
        //{
        //    string OP_D = "0";
        //    string Taken_D = "0";
        //    string Closing = "0";

        //    //Get OP
        //    query = "select isnull(Sum(Add_Days),0) as OP_D from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        //    query = query + " And EL_Year='" + ddlYear.SelectedValue + "' And Trans_Type='Opening' And EmpNo='" + DT.Rows[i]["EmpNo"].ToString() + "'";
        //    DT_V = objdata.RptEmployeeMultipleDetails(query);
        //    if (DT_V.Rows.Count !=0) { OP_D = DT_V.Rows[0]["OP_D"].ToString(); }

        //    //Get Taken
        //    query = "select isnull(Sum(Minus_Days),0) as T_D from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        //    query = query + " And EL_Year='" + ddlYear.SelectedValue + "' And EmpNo='" + DT.Rows[i]["EmpNo"].ToString() + "'";
        //    DT_V = objdata.RptEmployeeMultipleDetails(query);
        //    if (DT_V.Rows.Count != 0) { Taken_D = DT_V.Rows[0]["T_D"].ToString(); }
        //    Closing = (Convert.ToDecimal(OP_D) - Convert.ToDecimal(Taken_D)).ToString();

        //    DT.Rows[i]["OP_D"] = OP_D;
        //    DT.Rows[i]["T_D"] = Taken_D;
        //    DT.Rows[i]["CL_D"] = Closing;

        //}

        Repeater1.DataSource = DT;
        Repeater1.DataBind();
    }
    protected void ddlYear_SelectedIndexChanged(object sender, EventArgs e)
    {
        Load_Data_EL_Credit();
    }

    private void EL_Credit_Ledger_OP_Add()
    {
        string query = "";
        DataTable DT_EL = new DataTable();
        string Trans_Date = "01/01/" + ddlYear.SelectedValue.ToString();

        query = "Select * from CF_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        query = query + " And EL_Year='" + ddlYear.SelectedValue + "' And EmpNo='" + txtEmpNo.SelectedValue + "' And Trans_Type='Opening'";
        DT_EL = objdata.RptEmployeeMultipleDetails(query);
        if (DT_EL.Rows.Count != 0)
        {
            query = "Delete from CF_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
            query = query + " And EL_Year='" + ddlYear.SelectedValue + "' And EmpNo='" + txtEmpNo.SelectedValue + "' And Trans_Type='Opening'";
            objdata.RptEmployeeMultipleDetails(query);
        }
        //insert Ledger Trans OP
        query = "Insert Into CF_Credit_Ledger_Det(CompCode,LocCode,EL_Year,EmpNo,Trans_Type,Trans_Date,Trans_Date_Str,Add_Days,Minus_Days) Values('" + SessionCcode + "',";
        query = query + " '" + SessionLcode + "','" + ddlYear.SelectedValue + "','" + txtEmpNo.SelectedValue + "','Opening',Convert(Datetime,'" + Trans_Date + "',103),";
        query = query + " '" + Trans_Date + "','" + txtEL_Credit_Days.Text + "','0')";
        objdata.RptEmployeeMultipleDetails(query);
    }

    protected void btnDownload_Click(object sender, EventArgs e)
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
                string Query = "";
                DataTable dt = new DataTable();
                Query = "";
                Query = Query + " Select EM.EmpNo,(EM.FirstName) as EmpName,(EM.MachineID) as MachineNo,(EM.ExistingCode) as ExisistingCode,";
                Query = Query + " (DM.DeptName) as DepartmentNm from Employee_Mst EM inner join Department_Mst DM on EM.DeptCode=DM.DeptCode ";
                Query = Query + " Where EM.LocCode='" + SessionLcode + "' and EM.CompCode='" + SessionCcode + "' and EM.IsActive='Yes'";
                Query = Query + " Order by EM.ExistingCode Asc";

                dt = objdata.RptEmployeeMultipleDetails(Query);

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
            bool ErrFlag = false;
            string query = "";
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
                            string EL_Days_OP = dt.Rows[i][3].ToString();
                            DataTable DT_NFH = new DataTable();
                            query = "Select * from CF_Credit_Days_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            query = query + " And EL_Year='" + ddlYear.SelectedValue + "' And EmpNo='" + EmpNo + "'";
                            DT_NFH = objdata.RptEmployeeMultipleDetails(query);
                            if (DT_NFH.Rows.Count != 0)
                            {
                                //Update
                                query = "Delete from CF_Credit_Days_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                query = query + " And EL_Year='" + ddlYear.SelectedValue + "' And EmpNo='" + EmpNo + "'";
                            }
                            query = "Insert into CF_Credit_Days_Mst (CompCode,LocCode,EL_Year,EmpNo,EL_Days) ";
                            query = query + " Values ('" + SessionCcode + "','" + SessionLcode + "','" + ddlYear.SelectedValue + "',";
                            query = query + " '" + EmpNo + "','" + EL_Days_OP + "')";
                            objdata.RptEmployeeMultipleDetails(query);

                            //                                
                            DataTable DT_EL = new DataTable();
                            string Trans_Date = "01/01/" + ddlYear.SelectedValue.ToString();

                            query = "Select * from CF_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            query = query + " And EL_Year='" + ddlYear.SelectedValue + "' And EmpNo='" + EmpNo + "' And Trans_Type='Opening'";
                            DT_EL = objdata.RptEmployeeMultipleDetails(query);
                            if (DT_EL.Rows.Count != 0)
                            {
                                query = "Delete from CF_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                query = query + " And EL_Year='" + ddlYear.SelectedValue + "' And EmpNo='" + EmpNo + "' And Trans_Type='Opening'";
                                objdata.RptEmployeeMultipleDetails(query);
                            }
                            //insert Ledger Trans OP
                            query = "Insert Into CF_Credit_Ledger_Det(CompCode,LocCode,EL_Year,EmpNo,Trans_Type,Trans_Date,Trans_Date_Str,Add_Days,Minus_Days) Values('" + SessionCcode + "',";
                            query = query + " '" + SessionLcode + "','" + ddlYear.SelectedValue + "','" + EmpNo + "','Opening',Convert(Datetime,'" + Trans_Date + "',103),";
                            query = query + " '" + Trans_Date + "','" + EL_Days_OP + "','0')";
                            objdata.RptEmployeeMultipleDetails(query);

                        }
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('EL Upload Successfully...!');", true);
                        Load_Data_EL_Credit();
                        Clear_All_Field();
                    }
                }
            }
        }

        catch (Exception ex)
        {
        }
    }

    //public override void VerifyRenderingInServerForm(Control control)
    //{
    //    /* Verifies that the control is rendered */
    //}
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
                string Years;
                string FromDate = "";
                string ToDate = "";

                Temp_Years = ddlYear.SelectedValue;
                //Years = Temp_Years.Split('-');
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
            Load_Data_EL_Credit();
        }
    }
}