using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using Payroll;
using Payroll.Configuration;
using Payroll.Data;
using Altius.BusinessAccessLayer.BALDataAccess;

public partial class HR_Advance_ContractorAdvance : System.Web.UI.Page
{
    // ===== ADJUST IF YOUR AGENT TABLE / COLUMN NAMES ARE DIFFERENT =====
    const string AgentTable = "MstAgent";
    const string AgentNameCol = "AgentName";
    // ===================================================================

    BALDataAccess objdata = new BALDataAccess();
    string SessionAdmin;
    string SessionCcode;
    string SessionLcode;
    string SessionUser;
    string Query;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            Response.Redirect("../Default.aspx");
            return;
        }

        SessionUser = Session["UserId"].ToString();
        SessionAdmin = Session["Isadmin"].ToString();
        SessionCcode = Session["Ccode"].ToString();
        SessionLcode = Session["Lcode"].ToString();

        if (!IsPostBack)
        {
            Load_WagesCode();
            ddlWagesType_SelectedIndexChanged(sender, e);
            Load_Agents();
            txtTransDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
        }

        Load_Empty_Data();
    }

    public void Load_WagesCode()
    {
        DataTable dtdsupp = new DataTable();
        ddlWagesType.Items.Clear();
        Query = "Select EmpTypeCd,EmpType from MstEmployeeType  ";
        dtdsupp = objdata.RptEmployeeMultipleDetails(Query);
        ddlWagesType.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["EmpType"] = "-Select-";
        dr["EmpTypeCd"] = "0";
        dtdsupp.Rows.InsertAt(dr, 0);
        ddlWagesType.DataTextField = "EmpType";
        ddlWagesType.DataValueField = "EmpTypeCd";
        ddlWagesType.DataBind();
    }

    private void Load_Agents()
    {
        DataTable dt = new DataTable();
        ddlAgent.Items.Clear();
        Query = "Select distinct " + AgentNameCol + " from " + AgentTable + " where " + AgentNameCol + " is not null and " + AgentNameCol + "<>'' order by " + AgentNameCol;
        dt = objdata.RptEmployeeMultipleDetails(Query);
        ddlAgent.DataSource = dt;
        DataRow dr = dt.NewRow();
        dr[AgentNameCol] = "-Select-";
        dt.Rows.InsertAt(dr, 0);
        ddlAgent.DataTextField = AgentNameCol;
        ddlAgent.DataValueField = AgentNameCol;
        ddlAgent.DataBind();
    }

    protected void ddlWagesType_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataTable dtdsupp = new DataTable();
        ddlExistingCode.Items.Clear();
        Query = "Select ExistingCode from Employee_Mst where Wages='" + ddlWagesType.SelectedItem.Text + "' and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' And IsActive='Yes'";
        dtdsupp = objdata.RptEmployeeMultipleDetails(Query);
        ddlExistingCode.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["ExistingCode"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        ddlExistingCode.DataTextField = "ExistingCode";
        ddlExistingCode.DataValueField = "ExistingCode";
        ddlExistingCode.DataBind();
    }

    protected void ddlExistingCode_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataTable dtdsupp = new DataTable();

        Query = "Select * from Employee_Mst where ExistingCode='" + ddlExistingCode.SelectedItem.Text + "' and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'  ";
        dtdsupp = objdata.RptEmployeeMultipleDetails(Query);

        if (dtdsupp.Rows.Count != 0)
        {
            txtEmpName.Text = dtdsupp.Rows[0]["FirstName"].ToString();
            txtTokenNo.Text = dtdsupp.Rows[0]["MachineID"].ToString();
            txtBasicSal.Text = dtdsupp.Rows[0]["BaseSalary"].ToString();

            DateTime doj;
            if (dtdsupp.Rows[0]["DOJ"] is DateTime) doj = (DateTime)dtdsupp.Rows[0]["DOJ"];
            else DateTime.TryParse(dtdsupp.Rows[0]["DOJ"].ToString(), out doj);

            if (doj != DateTime.MinValue)
            {
                txtDOJ.Text = doj.ToString("dd/MM/yyyy");
                ViewState["DOJ"] = doj.ToString("dd-MM-yyyy");
            }
            else
            {
                txtDOJ.Text = "";
                ViewState["DOJ"] = null;
            }
        }
        txtTransDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            bool ErrFlag = false;

            if (ddlWagesType.SelectedValue == "0")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Select the Grade Type....!');", true);
                ErrFlag = true;
            }
            else if (ddlExistingCode.SelectedValue == "-Select-")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Select the ExistingCode....!');", true);
                ErrFlag = true;
            }
            else if (txtEmpName.Text == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Search the Employee....!');", true);
                ErrFlag = true;
            }
            else if (ddlAgent.SelectedValue == "-Select-")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Select the Agent Name....!');", true);
                ErrFlag = true;
            }
            else if (txtDeductionDate.Text == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Enter the Advance Date...!');", true);
                ErrFlag = true;
            }
            else if (txtAdvAmt.Text == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Enter the Advance Amount....!');", true);
                ErrFlag = true;
            }

            DateTime dedDate = DateTime.MinValue;
            decimal amt = 0;
            if (!ErrFlag)
            {
                if (!DateTime.TryParseExact(txtDeductionDate.Text.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dedDate))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Enter the Advance Date properly (dd/MM/yyyy)....!');", true);
                    ErrFlag = true;
                }
                else if (!decimal.TryParse(txtAdvAmt.Text.Trim(), out amt) || amt <= 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Enter the Advance Amount Properly....!');", true);
                    ErrFlag = true;
                }
            }

            if (!ErrFlag)
            {
                string dojSql = (ViewState["DOJ"] == null) ? "NULL" : "convert(datetime,'" + ViewState["DOJ"].ToString() + "',105)";
                string dedStr = dedDate.ToString("dd-MM-yyyy");
                string amtStr = amt.ToString(CultureInfo.InvariantCulture);
                string salStr = txtBasicSal.Text.Trim() == "" ? "0" : txtBasicSal.Text.Trim().Replace("'", "''");

                bool isEdit = hfEditID.Value != "";
                if (isEdit)
                {
                    Query = "UPDATE ContractorAdvance set EmpNo='" + txtTokenNo.Text + "',ExistNo='" + ddlExistingCode.SelectedItem.Text + "',EmpName='" + txtEmpName.Text.Replace("'", "''") + "',GradeType='" + ddlWagesType.SelectedItem.Text + "',DOJ=" + dojSql + ",Salary='" + salStr + "',AgentName='" + ddlAgent.SelectedItem.Text.Replace("'", "''") + "',DeductionDate=convert(datetime,'" + dedStr + "',105),AdvanceAmt='" + amtStr + "'";
                    Query = Query + " where ID=" + Convert.ToInt32(hfEditID.Value) + " and (Status is null or Status='0') and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
                    objdata.RptEmployeeMultipleDetails(Query);
                }
                else
                {
                    Query = "INSERT INTO ContractorAdvance (EmpNo,ExistNo,EmpName,GradeType,DOJ,Salary,AgentName,TransDate,DeductionDate,AdvanceAmt,Status,Ccode,Lcode,CreatedBy,CreateDate)";
                    Query = Query + " values('" + txtTokenNo.Text + "','" + ddlExistingCode.SelectedItem.Text + "','" + txtEmpName.Text.Replace("'", "''") + "','" + ddlWagesType.SelectedItem.Text + "',";
                    Query = Query + dojSql + ",'" + salStr + "','" + ddlAgent.SelectedItem.Text.Replace("'", "''") + "',getDate(),convert(datetime,'" + dedStr + "',105),'" + amtStr + "',0,";
                    Query = Query + "'" + SessionCcode + "','" + SessionLcode + "','" + SessionUser + "',getDate())";
                    objdata.RptEmployeeMultipleDetails(Query);
                }

                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('" + (isEdit ? "Updated" : "Saved") + " Successfully....!');", true);
                clear();
                Load_Empty_Data();
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Contact Admin....!');", true);
        }
    }

    protected void GridEditEnquiryClick(object sender, CommandEventArgs e)
    {
        try
        {
            int id = Convert.ToInt32(e.CommandArgument);
            Query = "Select ID,EmpNo,ExistNo,EmpName,GradeType,AgentName,Format(DOJ,'dd/MM/yyyy') as DOJ,Salary,Format(TransDate,'dd/MM/yyyy') as Trans,Format(DeductionDate,'dd/MM/yyyy') as Ded,AdvanceAmt";
            Query = Query + " from ContractorAdvance where ID=" + id + " and (Status is null or Status='0') and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
            DataTable DT = objdata.RptEmployeeMultipleDetails(Query);

            if (DT.Rows.Count == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Only Pending entries can be edited....!');", true);
                return;
            }

            DataRow r = DT.Rows[0];

            ListItem g = ddlWagesType.Items.FindByText(r["GradeType"].ToString());
            ddlWagesType.SelectedValue = (g != null) ? g.Value : "0";
            ddlWagesType_SelectedIndexChanged(null, null);

            string exCode = r["ExistNo"].ToString();
            if (ddlExistingCode.Items.FindByValue(exCode) == null) ddlExistingCode.Items.Add(new ListItem(exCode, exCode));
            ddlExistingCode.SelectedValue = exCode;

            if (ddlAgent.Items.FindByText(r["AgentName"].ToString()) == null) ddlAgent.Items.Add(new ListItem(r["AgentName"].ToString(), r["AgentName"].ToString()));
            ddlAgent.SelectedValue = r["AgentName"].ToString();
            txtEmpName.Text = r["EmpName"].ToString();
            txtTokenNo.Text = r["EmpNo"].ToString();
            txtBasicSal.Text = r["Salary"].ToString();
            txtDOJ.Text = r["DOJ"].ToString();
            ViewState["DOJ"] = (r["DOJ"].ToString() == "") ? null : r["DOJ"].ToString().Replace("/", "-");
            txtTransDate.Text = r["Trans"].ToString();
            txtDeductionDate.Text = r["Ded"].ToString();
            txtAdvAmt.Text = Convert.ToDecimal(r["AdvanceAmt"]).ToString("0.##", CultureInfo.InvariantCulture);

            hfEditID.Value = id.ToString();
            btnSave.Text = "Update";
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Contact Admin....!');", true);
        }
    }

    protected void GridDeleteEnquiryClick(object sender, CommandEventArgs e)
    {
        try
        {
            int id = Convert.ToInt32(e.CommandArgument);
            Query = "Delete from ContractorAdvance where ID=" + id + " and (Status is null or Status='0') and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
            objdata.RptEmployeeMultipleDetails(Query);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Deleted Successfully....!');", true);
            if (hfEditID.Value == id.ToString()) clear();
            Load_Empty_Data();
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Contact Admin....!');", true);
        }
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        clear();
    }

    private void clear()
    {
        hfEditID.Value = "";
        btnSave.Text = "Save";
        txtTokenNo.Text = "";
        txtDeductionDate.Text = "";
        txtAdvAmt.Text = "";
        txtDOJ.Text = "";
        txtBasicSal.Text = "";
        txtEmpName.Text = "";
        txtTransDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
        ViewState["DOJ"] = null;
        ddlWagesType.SelectedValue = "0";
        ddlWagesType_SelectedIndexChanged(null, null);
        ddlExistingCode.SelectedValue = "-Select-";
        ddlAgent.SelectedValue = "-Select-";
    }

    private void Load_Empty_Data()
    {
        string SSQL = "";
        SSQL = "Select ID,isnull(Status,0) as StatusCode,EmpNo,AgentName,Format(TransDate,'dd/MM/yyyy') as Trans,Format(DeductionDate,'dd/MM/yyyy') as Ded,AdvanceAmt as Amount,";
        SSQL = SSQL + " Case when (Status is null or Status='0') then 'Pending' when Status='1' then 'Approved' when Status='-1' then 'Cancel' End Status";
        SSQL = SSQL + " from ContractorAdvance where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' order by ID desc";
        DataTable DT = objdata.RptEmployeeMultipleDetails(SSQL);
        Repeater1.DataSource = DT;
        Repeater1.DataBind();
    }
}