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


public partial class Emp_AppraisalForm_Sub : System.Web.UI.Page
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
            InitialRefresh_Data();

            Load_Data_Emp();
            //Load_Data_Description();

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
                lblEmpCode.Text = SessionRights;
                ltxtAssPeriod.Text = SessionAssesst;

                btnsearch(sender, e);
                //InitialRefresh_Data();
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

            lblRating.Text = "  5-Excellent     4-Very Good       3-Good      2-Average      1-Below Average ";
        }
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        DataTable DT = new DataTable();
        DataRow dr = null;
        bool ErrFlag = false;

        DT = (DataTable)ViewState["kras"];

        if (ViewState["kras"] != null)
        {
            DT = (DataTable)ViewState["kras"];

            for (int i = 0; i < DT.Rows.Count; i++)
            {
                if (DT.Rows[i]["kras"].ToString().ToUpper() == txtkras.Text.ToString().ToUpper())
                {
                    ErrFlag = true;
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('This Item Already Added..');", true);

                }
            }
        }
        if(!ErrFlag)
        {
            dr = DT.NewRow();
            dr["KRAs"] = txtkras.Text;
            dr["Rating"] = txtrating.Text;

            DT.Rows.Add(dr);
            ViewState["kras"] = DT;
            Repeater1.DataSource = DT;
            Repeater1.DataBind();
            Totalsum();

            txtrating.Text = "";
            txtkras.Text = "";
        }
    }

    public void Totalsum()
    {
        int SumLineTot = 0;
        DataTable DT = new DataTable();
        DT = (DataTable)ViewState["kras"];

        for (int i = 0; i < DT.Rows.Count; i++)
        {
            
            SumLineTot = SumLineTot + Convert.ToInt32(DT.Rows[i]["Rating"]);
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
                SSQL = SSQL + " And EmpNo='" + lblEmpCode.Text + "' and Assessment='" + ltxtAssPeriod.Text + "'";
                DT = objdata.RptEmployeeMultipleDetails(SSQL);
                if (DT.Rows.Count != 0)
                {
                    SaveMode = "Update";
                    SSQL = "Delete from Emp_Appraisel_form_main where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And EmpNo='" + lblEmpCode.Text + "' and Assessment='" + ltxtAssPeriod.Text + "'";

                    objdata.RptEmployeeMultipleDetails(SSQL);

                    SSQL = "Delete from Emp_Appraisel_form_Sub where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' ";
                    SSQL = SSQL + " And EmpNo='" + lblEmpCode.Text + "' and Assessment='" + ltxtAssPeriod.Text + "'";

                    objdata.RptEmployeeMultipleDetails(SSQL);

                }
            }

            //Insert Main Table
            SSQL = " Insert Into Emp_Appraisel_form_main(Ccode,Lcode,EmpNo,EmpName,DOJ,Designation,Qualification,Pre_Exp,Department,Sub_Section,Assessment,";
            SSQL += " Emp_Overall,Approval_Status,Status,Func_Tech_Skills,Behave_Skills,Hiring_Factors,Fitness_Factors)";
            SSQL += " Values('" + SessionCcode + "','" + SessionLcode + "','" + lblEmpCode.Text + "','" + lblName.Text + "','" + Hfdoj.Value + "','" + lblEmpDesig.Text + "','" + lblQualific.Text + "'";
            SSQL += " ,'" + lblPreEXp.Text + "','" + lblEmpDept.Text + "','" + lblSection.Text + "','" + ltxtAssPeriod.Text + "','" + lblOverall.Text + "','0','Add'";
            SSQL += " ,'" + txtFunc.Text + "','" + txtBehave.Text + "','" + txtHire.Text + "','" + txtFit.Text + "')";
            objdata.RptEmployeeMultipleDetails(SSQL);

            DataTable DT_AP = new DataTable();
            DT = (DataTable)ViewState["kras"];
            for (int i = 0; i < DT.Rows.Count; i++)
            {
                SSQL = " Insert Into Emp_Appraisel_form_Sub(Ccode,Lcode,EmpNo,EmpName,Designation,Department,Assessment,";
                SSQL += " Description,Self_Rating,Sup_Rating,HOD_Rating)";
                SSQL += " Values('" + SessionCcode + "','" + SessionLcode + "','" + lblEmpCode.Text + "','" + lblName.Text + "','" + lblEmpDesig.Text + "'";
                SSQL += ",'" + lblEmpDept.Text + "','" + ltxtAssPeriod.Text + "','" + DT.Rows[i]["KRAs"] + "','" + DT.Rows[i]["Rating"] + "','0','0')";
                objdata.RptEmployeeMultipleDetails(SSQL);
            }

            Session["Emp_No"] = lblEmpCode.Text;
            Session["Assesst"] = ltxtAssPeriod.Text;
            //Clear_All_Field();
            btnSave.Text = "Update";
            Response.Redirect("Emp_AppraisalForm_Main.aspx");
        }

    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        ltxtAssPeriod.Text = "";
        txtFunc.Text = "";
        txtBehave.Text = "";
    }

    protected void btnBack_Click(object sender, EventArgs e)
    {
        Response.Redirect("Emp_AppraisalForm_Main.aspx");
    }

    protected void btnsearch(Object sender, EventArgs e)
    {
        DataTable DT_M = new DataTable();
        DataTable DT_S = new DataTable();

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
            txtFunc.Text = DT_M.Rows[0]["Func_Tech_Skills"].ToString();
            txtBehave.Text = DT_M.Rows[0]["Behave_Skills"].ToString();
            txtHire.Text = DT_M.Rows[0]["Hiring_Factors"].ToString();
            txtFit.Text = DT_M.Rows[0]["Fitness_Factors"].ToString();
        }
        SSQL = " Select Description_code[Trans_Id],Description[KRAs],Self_Rating[Rating] from Emp_Appraisel_form_Sub where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and  EmpNo='" + lblEmpCode.Text + "' and Assessment='" + ltxtAssPeriod.Text + "'";
        DT_S = objdata.RptEmployeeMultipleDetails(SSQL);
        if (DT_S.Rows.Count > 0)
        {
            ViewState["kras"] = DT_S;
            Repeater1.DataSource = DT_S;
            Repeater1.DataBind();
        }
        btnSave.Text = "Update";
    }

}