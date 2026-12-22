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


public partial class Annual_Appraisal_Form_Emp_AppraisalForm_Sub_Approval1 : System.Web.UI.Page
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
    string SessioncatName;
    string Sessioncat;
    string SSQL = "";
    string Approve = "";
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
        Sessioncat = Session["CatName"].ToString(); 

        if (!IsPostBack)
        {
            Load_Data_Emp();
            //Load_Data_Description();
            InitialRefresh_TrainData();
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
                SessioncatName = Session["Category"].ToString();
                lblEmpCode.Text = SessionRights;
                ltxtAssPeriod.Text = SessionAssesst;

                btnsearch(sender, e);
                //InitialRefresh_Data();
            }

        }
        Load_Old_data();
        Load_Old_Traindata();
    }

    private void InitialRefresh_Data()
    {
        DataTable DT = new DataTable();
        DT.Columns.Add(new DataColumn("KRAs", typeof(string)));
        DT.Columns.Add(new DataColumn("Rating", typeof(string)));
        Repeater2.DataSource = DT;
        Repeater2.DataBind();
        ViewState["Train"] = Repeater2.DataSource;
    }

    private void InitialRefresh_TrainData()
    {
        DataTable DT = new DataTable();
        DT.Columns.Add(new DataColumn("NatureSkills", typeof(string)));
        DT.Columns.Add(new DataColumn("TrainingNeeds", typeof(string)));
        DT.Columns.Add(new DataColumn("TrainRecommd", typeof(string)));
        DT.Columns.Add(new DataColumn("TrainReason", typeof(string)));

        DT.Rows.Add("Functional/Technical skills");
        DT.Rows.Add("Behavioural skills");
        Repeater2.DataSource = DT;
        Repeater2.DataBind();
        ViewState["Train"] = Repeater1.DataSource;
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
    private void Load_Old_Traindata()
    {
        try
        {
            DataTable dt = new DataTable();
            dt = (DataTable)ViewState["Train"];
            Repeater2.DataSource = dt;
            Repeater2.DataBind();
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
        SSQL = " Select EmpNo,FirstName,convert(date,DOJ,103) as DOJ,DeptName,Designation,Qualification,SubSection_Name";
        SSQL += " ,cast(((((convert(varchar(3),DATEDIFF(MONTH,DOJ, GETDATE())/12)) * 12) + convert(varchar(2),DATEDIFF(MONTH,DOJ, GETDATE()) % 12))) as varchar(20)) + ' Months' as Present_Exp";
        SSQL += " from Employee_Mst Where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' and EmpNo='" + SessionUserID + "'";
        DT_EM = objdata.RptEmployeeMultipleDetails(SSQL);
        if (DT_EM.Rows.Count > 0)
        {
            SSQL = " Select cast(isnull(cast((sum(convert(int,WorkingYear - (WorkingYear % 1))) * 12) + (sum(case when right(cast(convert(int, (WorkingYear % 1) * 100) as decimal(18,2)),1) = 0 then cast(left(convert(int, (WorkingYear % 1) * 100),1) as decimal(18,2)) else cast(convert(int, (WorkingYear % 1) * 100) as decimal(18,2)) end)) as int),0) as varchar(50)) + ' Months' as Prevoius_Exp";
            SSQL += " from Employee_ExpDet_Mst where EmpNo='" + SessionUserID + "' and CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
            DataTable DT_Ex = objdata.RptEmployeeMultipleDetails(SSQL);
            if (DT_Ex.Rows.Count > 0)
            {
                lblPreEXp.Text = DT_Ex.Rows[0]["Prevoius_Exp"].ToString();
            }
            lblEmpCode.Text = SessionUserID;
            lblName.Text = SessionUserName;
            lblEmpDept.Text = SessionEmpDept;
            lblEmpDesig.Text = SessionDesignation;
            Hfdoj.Value = DT_EM.Rows[0]["DOJ"].ToString();
            lblQualific.Text = DT_EM.Rows[0]["Qualification"].ToString();
            lblSection.Text = DT_EM.Rows[0]["SubSection_Name"].ToString();

            lblRating.Text = "  5 Excellent     4-Very Good       3-Good      2-Average      1-Below Average ";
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
            dt.Rows[i]["Sup_Rating"] = txtRating.Text;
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
        lblsupoverall.Text = SumLineTot.ToString();
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        bool ErrFlag = false;
        DataTable DT = new DataTable();
        DataTable DT_T = new DataTable();
        DT_T = (DataTable)ViewState["Train"];
        DataTable DT_AP = new DataTable();
        DT_AP = (DataTable)ViewState["kras"];
        string SaveMode = "Insert";
        if (!ErrFlag)
        {

            TextBox FtxtRecommand = Repeater2.Items[0].FindControl("txtRecommand") as TextBox;
            TextBox Ftxtreason = Repeater2.Items[0].FindControl("txtreason") as TextBox;
            TextBox BtxtRecommand = Repeater2.Items[1].FindControl("txtRecommand") as TextBox;
            TextBox Btxtreason = Repeater2.Items[1].FindControl("txtreason") as TextBox;
            if (btnSave.Text == "Update")
            {
                SSQL = "Select * from Emp_Appraisel_form_main where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' ";
                SSQL = SSQL + " And EmpNo='" + lblEmpCode.Text + "' and Assessment='" + ltxtAssPeriod.Text + "'";
                DT = objdata.RptEmployeeMultipleDetails(SSQL);
                if (DT.Rows.Count != 0)
                {
                    SaveMode = "Update";
                    SSQL = "Update Emp_Appraisel_form_main set Sup_Overall='" + lblsupoverall.Text + "',Sup_Func_Skills='" + FtxtRecommand.Text + "'";
                    SSQL += " ,Sup_Training_Reason_Func='" + Ftxtreason.Text + "',Sup_Behave_Skills='" + BtxtRecommand.Text + "',Sup_Remarks='"+ txtRemarks.Text +"'";
                    SSQL += " ,Sup_Training_Reason_behave='" + Btxtreason.Text + "',Sup_Recommand='" + txtRec.Text + "',sup_Strength='" + txtstrength.Text + "',sup_improve='" + txtImprove.Text + "'";
                    SSQL += " where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' and EmpNo='" + lblEmpCode.Text + "' and Assessment='" + ltxtAssPeriod.Text + "'";

                    objdata.RptEmployeeMultipleDetails(SSQL);

                    for (int i = 0; i < DT_AP.Rows.Count; i++)
                    {
                        SSQL = " Update Emp_Appraisel_Form_Sub set Sup_Rating= '" + DT_AP.Rows[i]["Sup_Rating"] + "' where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' and ";
                        SSQL += " EmpNo='" + lblEmpCode.Text + "' and Assessment='" + ltxtAssPeriod.Text + "' and Description='" + DT_AP.Rows[i]["KRAs"] + "'";
                        objdata.RptEmployeeMultipleDetails(SSQL);
                    }
                }
            }
            //Insert Main Table  
            Session["Emp_No"] = lblEmpCode.Text;

            Session["Assesst"] = ltxtAssPeriod.Text;
            //Clear_All_Field();
            btnSave.Text = "Update";

            if (Approve == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Saved Successfully!');", true);
                //Response.Redirect("Emp_AppraisalForm_Main.aspx");
            }

        }

    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        ltxtAssPeriod.Text = "";
        // txtFunc.Text = "";
        // txtBehave.Text = "";
    }

    protected void btnBack_Click(object sender, EventArgs e)
    {
        Response.Redirect("Emp_AppraisalForm_Main_Approval1.aspx");
    }

    protected void btnsearch(Object sender, EventArgs e)
    {
        DataTable DT_M = new DataTable();
        DataTable DT_S = new DataTable();
        DataTable DT_T = new DataTable();
        ltxtAssPeriod.Enabled = false;
        lblOverall.Enabled = false;


        if(SessioncatName=="LABOUR")
        {
            divTraining.Visible = false;
            divremaks.Visible = true;
            lblEmp.Visible = false;
            divHire.Visible=false;
            lblStngh.Text = "Additional Responsibility & Special Assignments";
            lblimprove.Text = "Training Needs";
        }
        else
        {
            divTraining.Visible = true;
            divremaks.Visible = false;
            lblEmp.Visible = true;
            divHire.Visible = true;
        }

        //txtFunc.Enabled = false;
        //txtBehave.Enabled = false;
        SSQL = " Select * from Emp_Appraisel_form_main where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and  EmpNo='" + lblEmpCode.Text + "' and Assessment='" + ltxtAssPeriod.Text + "'";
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
            lblOverall.Text = DT_M.Rows[0]["Emp_Overall"].ToString();
            // txtFunc.Text = DT_M.Rows[0]["Func_Tech_Skills"].ToString();
            //txtBehave.Text = DT_M.Rows[0]["Behave_Skills"].ToString();
            lblsupoverall.Text = DT_M.Rows[0]["Sup_Overall"].ToString();
            //txtsupTech.Text = DT_M.Rows[0]["Sup_Func_Skills"].ToString();
            //txtsupBehave.Text = DT_M.Rows[0]["Sup_Behave_Skills"].ToString();
            txtRec.Text = DT_M.Rows[0]["Sup_Recommand"].ToString();
            txtstrength.Text = DT_M.Rows[0]["sup_Strength"].ToString();
            txtImprove.Text = DT_M.Rows[0]["sup_improve"].ToString();
            txtRemarks.Text = DT_M.Rows[0]["Sup_Remarks"].ToString();
            txtHire.Text = DT_M.Rows[0]["Hiring_Factors"].ToString();
            txtFit.Text = DT_M.Rows[0]["Fitness_Factors"].ToString();
            //txtRemarks.Text = DT_M.Rows[0]["Sup_Remarks"].ToString();
        }
        SSQL = " Select Description_code[Trans_Id],Description[KRAs],Self_Rating,Sup_Rating from Emp_Appraisel_form_Sub where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and  EmpNo='" + lblEmpCode.Text + "' and Assessment='" + ltxtAssPeriod.Text + "'";
        DT_S = objdata.RptEmployeeMultipleDetails(SSQL);
        if (DT_S.Rows.Count > 0)
        {
            ViewState["kras"] = DT_S;
            Repeater1.DataSource = DT_S;
            Repeater1.DataBind();
        }
        SSQL = " Select 'Functional/Technical Skills'NatureSkills,Func_Tech_Skills[TrainingNeeds],Sup_Func_Skills[TrainRecommd],Sup_Training_Reason_Func[TrainReason] from Emp_Appraisel_Form_Main where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and  EmpNo='" + lblEmpCode.Text + "' and Assessment='" + ltxtAssPeriod.Text + "'";
        SSQL += " UNION ALL";
        SSQL += " Select 'Behavioral Skills'NatureSkills,Behave_Skills[TrainingNeeds],Sup_Behave_Skills[TrainRecommd],Sup_Training_Reason_behave[TrainReason] from Emp_Appraisel_Form_Main where Ccode = '" + SessionCcode + "' and Lcode = '" + SessionLcode + "' and EmpNo = '" + lblEmpCode.Text + "' and Assessment = '" + ltxtAssPeriod.Text + "'";
        DT_T = objdata.RptEmployeeMultipleDetails(SSQL);
        if (DT_T.Rows.Count > 0)
        {
            ViewState["Train"] = DT_T;
            Repeater2.DataSource = DT_T;
            Repeater2.DataBind();
        }


        btnSave.Text = "Update";
    }

    protected void Repeater1_OnItemDataBound(object sender,RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Header)
        {

            HtmlTableCell tdself = (HtmlTableCell)e.Item.FindControl("tdself");
            if (SessioncatName == "LABOUR")
            {
                tdself.Visible = false;
            }
            else
            {
                tdself.Visible = true;
            }
        }

        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            HtmlTableCell thself = (HtmlTableCell)e.Item.FindControl("thself");
            if (SessioncatName == "LABOUR")
            {
                thself.Visible = false;
            }
            else
            {
                thself.Visible = true;
            }
        }

    }
    protected void btnApproval_Click(object sender, EventArgs e)
    {
        DataTable DT_M = new DataTable();
        Approve = "Approve";

        btnSave_Click(sender, e);

        SSQL = "Select * from Emp_Appraisel_form_main where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' ";
        SSQL = SSQL + " And EmpNo='" + lblEmpCode.Text + "' and Assessment='" + ltxtAssPeriod.Text + "' and Approval_Status='0'";
        DT_M = objdata.RptEmployeeMultipleDetails(SSQL);
        if (DT_M.Rows.Count > 0)
        {
            SSQL = "Update Emp_Appraisel_Form_Main set Approval_Status='1',ApprovedBy='" + SessionUserName + "',ApprovedDate=GETDATE() where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' ";
            SSQL = SSQL + " And EmpNo='" + lblEmpCode.Text + "' and Assessment='" + ltxtAssPeriod.Text + "' and Approval_Status='0'";
            objdata.RptEmployeeMultipleDetails(SSQL);
        }

        Response.Redirect("Emp_AppraisalForm_Main_Approval1.aspx");
    }
}