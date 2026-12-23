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

public partial class HR_Advance_ContractorFood : System.Web.UI.Page
{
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
            Load_Years();
            Load_Contractors();
            txtTransDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
        }

        // rebind on every request so the Edit / Delete icons fire their events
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

    // years: 2023 to 2040, current year selected
    private void Load_Years()
    {
        ddlYear.Items.Clear();
        for (int y = 2023; y <= 2040; y++)
        {
            ddlYear.Items.Add(new ListItem(y.ToString(), y.ToString()));
        }
        ddlYear.SelectedValue = DateTime.Now.Year.ToString();
    }

    // contractor names come from the Canteen Contractor master
    private void Load_Contractors()
    {
        ddlContractor.Items.Clear();
        DataTable dt = objdata.RptEmployeeMultipleDetails("Select Name from MstCanteenContractor where Name is not null and Name<>'' order by Name");
        DataRow dr = dt.NewRow();
        dr["Name"] = "-Select-";
        dt.Rows.InsertAt(dr, 0);
        ddlContractor.DataSource = dt;
        ddlContractor.DataTextField = "Name";
        ddlContractor.DataValueField = "Name";
        ddlContractor.DataBind();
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

    // Company (default) / Contractor -> Contractor Name radio list appears only for Contractor
    protected void ddlCanteenType_SelectedIndexChanged(object sender, EventArgs e)
    {
        bool isContractor = ddlCanteenType.SelectedValue == "Contractor";
        pnlContractor.Visible = isContractor;
        if (!isContractor)
        {
            ddlContractor.SelectedValue = "-Select-";
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            bool ErrFlag = false;
            bool isContractor = ddlCanteenType.SelectedValue == "Contractor";
            decimal canteenAmt = 0;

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
            else if (isContractor && ddlContractor.SelectedValue == "-Select-")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Select the Contractor Name....!');", true);
                ErrFlag = true;
            }
            else if (ddlMonth.SelectedValue == "-Select-")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Select the Month....!');", true);
                ErrFlag = true;
            }
            else if (ddlYear.SelectedValue == "-Select-")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Select the Year....!');", true);
                ErrFlag = true;
            }
            else if (!decimal.TryParse(txtCanteenAmt.Text.Trim(), out canteenAmt) || canteenAmt <= 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Enter the Canteen Amount Properly....!');", true);
                ErrFlag = true;
            }

            if (!ErrFlag)
            {
                string dojSql = (ViewState["DOJ"] == null) ? "NULL" : "convert(datetime,'" + ViewState["DOJ"].ToString() + "',105)";
                string salStr = txtBasicSal.Text.Trim() == "" ? "0" : txtBasicSal.Text.Trim().Replace("'", "''");

                string contractorSql = isContractor ? "'" + ddlContractor.SelectedValue.Replace("'", "''") + "'" : "NULL";
                string monthSql = "'" + ddlMonth.SelectedValue + "'";
                string yearSql = "'" + ddlYear.SelectedValue + "'";
                string canteenSql = "'" + canteenAmt.ToString(CultureInfo.InvariantCulture) + "'";

                bool isEdit = hfEditID.Value != "";
                if (isEdit)
                {
                    Query = "UPDATE ContractorFoodDeduction set EmpNo='" + txtTokenNo.Text + "',ExistNo='" + ddlExistingCode.SelectedItem.Text + "',EmpName='" + txtEmpName.Text.Replace("'", "''") + "',GradeType='" + ddlWagesType.SelectedItem.Text + "',DOJ=" + dojSql + ",Salary='" + salStr + "'";
                    Query = Query + ",CanteenType='" + ddlCanteenType.SelectedValue + "',ContractorName=" + contractorSql + ",CanteenMonth=" + monthSql + ",CanteenYear=" + yearSql + ",CanteenAmt=" + canteenSql;
                    Query = Query + " where ID=" + Convert.ToInt32(hfEditID.Value) + " and (Status is null or Status='0') and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
                    objdata.RptEmployeeMultipleDetails(Query);
                }
                else
                {
                    Query = "INSERT INTO ContractorFoodDeduction (EmpNo,ExistNo,EmpName,GradeType,DOJ,Salary,TransDate,CanteenType,ContractorName,CanteenMonth,CanteenYear,CanteenAmt,Status,Ccode,Lcode,CreatedBy,CreateDate)";
                    Query = Query + " values('" + txtTokenNo.Text + "','" + ddlExistingCode.SelectedItem.Text + "','" + txtEmpName.Text.Replace("'", "''") + "','" + ddlWagesType.SelectedItem.Text + "',";
                    Query = Query + dojSql + ",'" + salStr + "',getDate(),";
                    Query = Query + "'" + ddlCanteenType.SelectedValue + "'," + contractorSql + "," + monthSql + "," + yearSql + "," + canteenSql + ",0,";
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
            Query = "Select ID,EmpNo,ExistNo,EmpName,GradeType,Format(DOJ,'dd/MM/yyyy') as DOJ,Salary,Format(TransDate,'dd/MM/yyyy') as Trans,";
            Query = Query + " CanteenType,isnull(ContractorName,'') as ContractorName,isnull(CanteenMonth,'') as CanteenMonth,isnull(Cast(CanteenYear as varchar(10)),'') as CanteenYear,isnull(Format(CanteenAmt,'0.##'),'') as CanteenAmt";
            Query = Query + " from ContractorFoodDeduction where ID=" + id + " and (Status is null or Status='0') and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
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

            txtEmpName.Text = r["EmpName"].ToString();
            txtTokenNo.Text = r["EmpNo"].ToString();
            txtBasicSal.Text = r["Salary"].ToString();
            txtDOJ.Text = r["DOJ"].ToString();
            ViewState["DOJ"] = (r["DOJ"].ToString() == "") ? null : r["DOJ"].ToString().Replace("/", "-");
            txtTransDate.Text = r["Trans"].ToString();

            bool isContractor = r["CanteenType"].ToString() == "Contractor";
            ddlCanteenType.SelectedValue = isContractor ? "Contractor" : "Company";
            pnlContractor.Visible = isContractor;
            ddlContractor.SelectedValue = "-Select-";
            if (isContractor)
            {
                string cn = r["ContractorName"].ToString();
                if (cn != "" && ddlContractor.Items.FindByValue(cn) == null) ddlContractor.Items.Add(new ListItem(cn, cn));
                if (cn != "") ddlContractor.SelectedValue = cn;
            }
            ddlMonth.SelectedValue = (ddlMonth.Items.FindByValue(r["CanteenMonth"].ToString()) != null) ? r["CanteenMonth"].ToString() : "-Select-";
            ddlYear.SelectedValue = (ddlYear.Items.FindByValue(r["CanteenYear"].ToString()) != null) ? r["CanteenYear"].ToString() : DateTime.Now.Year.ToString();
            txtCanteenAmt.Text = r["CanteenAmt"].ToString();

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
            Query = "Delete from ContractorFoodDeduction where ID=" + id + " and (Status is null or Status='0') and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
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
        txtDOJ.Text = "";
        txtBasicSal.Text = "";
        txtEmpName.Text = "";
        txtTransDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
        ViewState["DOJ"] = null;
        ddlWagesType.SelectedValue = "0";
        ddlWagesType_SelectedIndexChanged(null, null);
        ddlExistingCode.SelectedValue = "-Select-";
        ddlCanteenType.SelectedValue = "Company";
        pnlContractor.Visible = false;
        ddlContractor.SelectedValue = "-Select-";
        ddlMonth.SelectedValue = "-Select-";
        ddlYear.SelectedValue = DateTime.Now.Year.ToString();
        txtCanteenAmt.Text = "";
    }

    private void Load_Empty_Data()
    {
        string SSQL = "";
        SSQL = "Select ID,isnull(Status,0) as StatusCode,EmpNo,Format(TransDate,'dd/MM/yyyy') as Trans,CanteenType,isnull(ContractorName,'') as ContractorName,";
        SSQL = SSQL + " isnull(CanteenMonth,'') as CanteenMonth,isnull(Cast(CanteenYear as varchar(10)),'') as CanteenYear,isnull(Format(CanteenAmt,'0.##'),'') as CanteenAmt,";
        SSQL = SSQL + " Case when (Status is null or Status='0') then 'Pending' when Status='1' then 'Approved' when Status='-1' then 'Cancel' End Status";
        SSQL = SSQL + " from ContractorFoodDeduction where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' order by ID desc";
        DataTable DT = objdata.RptEmployeeMultipleDetails(SSQL);
        Repeater1.DataSource = DT;
        Repeater1.DataBind();
    }
}