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
using System.Text;
using System.Security.Cryptography;
using System.IO;


public partial class Annual_Appraisal_Form_Emp_AppraisalForm_Sub : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();

    string SessionCcode;
    string SessionLcode;
    string SessionUserID;
    string SessionUserName;
    string SessionRights;
    string SessionAssesst;
    string SessionEmpDept;
    string SessionDesignation;
    string SessionCatName;
    string SSQL = "";
    DateTime date1;
    DateTime Date2 = new DateTime();
    DataTable DT_EM = new DataTable();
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
        SessionEmpDept = Session["EmpDept"].ToString();
        SessionDesignation = Session["EmpDesig"].ToString();

        if (!IsPostBack)
        {
            Load_Data_Emp();
            InitialRefresh_Data();
            if (Session["Empno"] == null)
            {
                //string Auto_Transaction_No = "";
                //TransactionNoGenerate TransNO = new TransactionNoGenerate();

                SessionRights = "";
                SessionAssesst = "";
                //RdpPOType.SelectedValue = "2";

            }
            else
            {
                 
                SessionRights = Session["Empno"].ToString();
                SessionAssesst = Session["Assesst"].ToString();
                SessionCatName = Session["CatName"].ToString();
                ddlEmpno.SelectedValue = SessionRights;
                ltxtAssPeriod.Text = SessionAssesst;

                btnsearch(sender, e);
              
            }
                
        }
        Load_Old_data();
    }

    private void InitialRefresh_Data()
    {
        DataTable DT = new DataTable();
        DT.Columns.Add(new DataColumn("KRAs", typeof(string)));
        DT.Columns.Add(new DataColumn("Rating", typeof(string)));
        Repeater1.DataSource = DT;
        Repeater1.DataBind();
        ViewState["kras"] = Repeater1.DataSource;
    }

    private void Load_Old_data()
    {
        try
        {
            DataTable dt = new DataTable();
            dt = (DataTable)ViewState["kras"];
            Repeater1.DataSource = dt;
            Repeater1.DataBind();
        }
        catch (Exception ex)
        {

        }
    }

    private void Load_Data_Description()
    {
        SSQL = " Select Trans_Id,Description[KRAs],'0' Rating from Annual_Appraisel_Desc where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and Status='Add' order by Trans_id ASC";
        DataTable DT = objdata.RptEmployeeMultipleDetails(SSQL);
        Repeater1.DataSource = DT;
        Repeater1.DataBind();
        ViewState["kras"] = DT;
    }

    private void Load_Data_Emp()
    {
        SSQL = " Select EmpNo from Employee_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and IsActive='Yes' and CatName='LABOUR'";
        SSQL += " and (Report_Person_ID='" + SessionUserID + "' or Report_Person_ID1='" + SessionUserID + "')";
        DT_EM = objdata.RptEmployeeMultipleDetails(SSQL);
        ddlEmpno.DataSource = DT_EM;
        ddlEmpno.DataValueField = "EmpNo";
        ddlEmpno.DataTextField = "EmpNo";
        ddlEmpno.DataBind();
        ddlEmpno.Items.Insert(0,new ListItem("-Select-", "-Select-",true));

        
    }

    protected void ddlEmpno_OnSelectedIndexChanged(object sender,EventArgs e)
    {
        SSQL = " Select EmpNo,FirstName,convert(date,DOJ,103) as DOJ,DeptName,Designation,Qualification,SubSection_Name,CatName";
        SSQL += " ,cast(((((convert(varchar(3),DATEDIFF(MONTH,DOJ, GETDATE())/12)) * 12) + convert(varchar(2),DATEDIFF(MONTH,DOJ, GETDATE()) % 12))) as varchar(20)) + ' Months' as Present_Exp";
        SSQL += " from Employee_Mst Where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and EmpNo='" + ddlEmpno.SelectedValue + "'";
        DT_EM = objdata.RptEmployeeMultipleDetails(SSQL);
        if (DT_EM.Rows.Count > 0)
        {
            SSQL = " Select cast(isnull(cast((sum(convert(int,WorkingYear - (WorkingYear % 1))) * 12) + (sum(case when right(cast(convert(int, (WorkingYear % 1) * 100) as decimal(18,2)),1) = 0 then cast(left(convert(int, (WorkingYear % 1) * 100),1) as decimal(18,2)) else cast(convert(int, (WorkingYear % 1) * 100) as decimal(18,2)) end)) as int),0) as varchar(50)) + ' Months' as Prevoius_Exp";
            SSQL += " from Employee_ExpDet_Mst where EmpNo='" + ddlEmpno.SelectedValue + "' and CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
            DataTable DT_Ex = objdata.RptEmployeeMultipleDetails(SSQL);
            if (DT_Ex.Rows.Count > 0)
            {
                lblPreEXp.Text = DT_Ex.Rows[0]["Prevoius_Exp"].ToString();
            }
            lblName.Text = DT_EM.Rows[0]["FirstName"].ToString();
            lblEmpDept.Text = DT_EM.Rows[0]["FirstName"].ToString();
            lblEmpDesig.Text = DT_EM.Rows[0]["FirstName"].ToString();
            Hfdoj.Value = DT_EM.Rows[0]["DOJ"].ToString();
            lblQualific.Text = DT_EM.Rows[0]["Qualification"].ToString();
            lblSection.Text = DT_EM.Rows[0]["SubSection_Name"].ToString();
            HfCatname.Value = DT_EM.Rows[0]["CatName"].ToString();

            lblRating.Text = "  5-Excellent     4-Very Good       3-Good      2-Average      1-Below Average ";
        }

        Load_Data_Description();
    }
    protected void Repeater1_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {

        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            RepeaterItem Item = e.Item;

            TextBox txtRating = (TextBox)e.Item.FindControl("txtRating");
            int Row = 0;
            string Rating = (e.Item.DataItem as DataRowView)["Rating"].ToString();
            if (Rating != "0")
            {
                txtRating.Text = Rating;

            }
            Row = Row + Convert.ToInt32(txtRating.Text);
            ltxtAssPeriod.Text = Row.ToString();
        }

    }
    protected void Txtrating_OnTextChanged(object sender, EventArgs e)
    {
        try
        {
            //lblErrorMsg.Text = "";

            TextBox button = (sender as TextBox);
            RepeaterItem item = button.NamingContainer as RepeaterItem;
            int index = item.ItemIndex;
            Text_Changed_CTvalue(sender, index);
            ((TextBox)Repeater1.Items[index].FindControl("txtRating")).Focus();
        }
        catch (Exception ex)
        {
            //lblErrorMsg.Text = ex.Message.ToString();
        }
    }
    private void Text_Changed_CTvalue(object sender, int Row_No)
    {
        try
        {

            DataTable dt = new DataTable();

            int i = Row_No;
            dt = (DataTable)ViewState["kras"];
            TextBox txtRating = Repeater1.Items[i].FindControl("txtRating") as TextBox;
            dt.Rows[i]["Rating"] = txtRating.Text;
            ViewState["kras"] = dt;
            Repeater1.DataSource = dt;
            Repeater1.DataBind();
            Totalsum();
        }
        catch (Exception ex)
        {

        }
    }

    public void Totalsum()
        {
        int SumLineTot = 0;

        for (int i = 0; i < Repeater1.Items.Count; i++)
        {
            TextBox txtRating = Repeater1.Items[i].FindControl("txtRating") as TextBox;
            SumLineTot = SumLineTot + Convert.ToInt32(txtRating.Text);
        }
        lblOverall.Text = SumLineTot.ToString();
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        bool ErrFlag = false;
        DataTable DT = new DataTable();
        string SaveMode = "Insert";
        if (!ErrFlag)
        {
            if (btnSave.Text == "Update")
            {
                SSQL = "Select * from Emp_Appraisel_form_main where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' ";
                SSQL = SSQL + " And EmpNo='" + ddlEmpno.SelectedValue + "' and Assessment='" + ltxtAssPeriod.Text + "'";
                DT = objdata.RptEmployeeMultipleDetails(SSQL);
                if (DT.Rows.Count != 0)
                {
                    SaveMode = "Update";
                    SSQL = "Delete from Emp_Appraisel_form_main where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And EmpNo='" + ddlEmpno.SelectedValue + "' and Assessment='" + ltxtAssPeriod.Text + "'";

                    objdata.RptEmployeeMultipleDetails(SSQL);

                    SSQL = "Delete from Emp_Appraisel_form_Sub where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And EmpNo='" + ddlEmpno.SelectedValue + "' and Assessment='" + ltxtAssPeriod.Text + "'";

                    objdata.RptEmployeeMultipleDetails(SSQL);

                }
            }

            //Insert Main Table
            SSQL = " Insert Into Emp_Appraisel_form_main(Ccode,Lcode,EmpNo,EmpName,DOJ,Designation,Qualification,Pre_Exp,Department,Sub_Section,Assessment,";
            SSQL += " Sup_Overall,Approval_Status,Status,Sup_Recommand,sup_Strength,sup_improve,Sup_Remarks,CatName)";
            SSQL += " Values('" + SessionCcode + "','" + SessionLcode + "','" + ddlEmpno.SelectedValue + "','" + lblName.Text + "','" + Hfdoj.Value + "','" + lblEmpDesig.Text + "','" + lblQualific.Text + "'";
            SSQL += " ,'" + lblPreEXp.Text + "','" + lblEmpDept.Text + "','" + lblSection.Text + "','" + ltxtAssPeriod.Text + "','" + lblOverall.Text + "','0','Add'";
            SSQL += " ,'" + txtrecommand.Text + "','" + txtAddSpl.Text + "','"+ txtTrainNeeds.Text +"','"+ txtRemarks.Text +"','"+ HfCatname.Value + "')";
            objdata.RptEmployeeMultipleDetails(SSQL);

            DataTable DT_AP = new DataTable();
            DT = (DataTable)ViewState["kras"];
            for (int i = 0; i < DT.Rows.Count; i++)
            {
                SSQL = " Insert Into Emp_Appraisel_form_Sub(Ccode,Lcode,EmpNo,EmpName,Designation,Department,Assessment,Description_code,";
                SSQL += " Description,Self_Rating,Sup_Rating,HOD_Rating,CatName)";
                SSQL += " Values('" + SessionCcode + "','" + SessionLcode + "','" + ddlEmpno.SelectedValue + "','" + lblName.Text + "','" + lblEmpDesig.Text + "'";
                SSQL += ",'" + lblEmpDept.Text + "','" + ltxtAssPeriod.Text + "','" + DT.Rows[i]["Trans_Id"].ToString() + "','" + DT.Rows[i]["KRAs"] + "','0','" + DT.Rows[i]["Rating"] + "','0','" + HfCatname.Value + "')";
                objdata.RptEmployeeMultipleDetails(SSQL);
            }

            Session["Emp_No"] = ddlEmpno.SelectedValue;
            Session["Assesst"] = ltxtAssPeriod.Text;
            //Clear_All_Field();
            btnSave.Text = "Update";
            Response.Redirect("Emp_AppraisalForm_Labour_Main.aspx");
        }

    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        ltxtAssPeriod.Text = "";
        txtAddSpl.Text = "";
        txtrecommand.Text = "";
        txtRemarks.Text = "";
        txtTrainNeeds.Text = "";
    }

    protected void btnBack_Click(object sender, EventArgs e)
    {
        Response.Redirect("Emp_AppraisalForm_Labour_Main.aspx");
    }

    protected void btnsearch(Object sender, EventArgs e)
    {
        DataTable DT_M = new DataTable();
        DataTable DT_S = new DataTable();

        SSQL = " Select * from Emp_Appraisel_form_main where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and  EmpNo='" + ddlEmpno.SelectedValue + "' and Assessment='" + ltxtAssPeriod.Text + "'";
        DT_M = objdata.RptEmployeeMultipleDetails(SSQL);
        if (DT_M.Rows.Count > 0)
        {
            lblName.Text = DT_M.Rows[0]["EmpName"].ToString();
            lblEmpDept.Text = DT_M.Rows[0]["Department"].ToString();
            Hfdoj.Value = DT_M.Rows[0]["DOJ"].ToString();
            lblEmpDesig.Text = DT_M.Rows[0]["Designation"].ToString();
            lblQualific.Text = DT_M.Rows[0]["Qualification"].ToString();
            lblPreEXp.Text = DT_M.Rows[0]["Pre_Exp"].ToString();
            lblSection.Text = DT_M.Rows[0]["Sub_Section"].ToString();
            ltxtAssPeriod.Text = DT_M.Rows[0]["Assessment"].ToString();
            lblOverall.Text = DT_M.Rows[0]["Sup_Overall"].ToString();
            txtAddSpl.Text = DT_M.Rows[0]["sup_Strength"].ToString();
            txtrecommand.Text = DT_M.Rows[0]["Sup_Recommand"].ToString();
            txtRemarks.Text = DT_M.Rows[0]["Sup_Remarks"].ToString();
            txtTrainNeeds.Text = DT_M.Rows[0]["sup_improve"].ToString();
            HfCatname.Value = DT_M.Rows[0]["CatName"].ToString();
        }
        SSQL = " Select Description_code[Trans_Id],Description[KRAs],Sup_Rating[Rating] from Emp_Appraisel_form_Sub where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and  EmpNo='" + ddlEmpno.SelectedValue + "' and Assessment='" + ltxtAssPeriod.Text + "'";
        DT_S = objdata.RptEmployeeMultipleDetails(SSQL);
        if(DT_S.Rows.Count > 0)
        {
            ViewState["kras"] = DT_S;
            Repeater1.DataSource = DT_S;
            Repeater1.DataBind();
        }
        btnSave.Text = "Update";
    }

}