using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Altius.BusinessAccessLayer.BALDataAccess;

public partial class HR_Master_MstDeduction : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();

    string SessionCcode;
    string SessionLcode;
    string SessionUserID;
    string SessionUserName;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            Response.Redirect("../Default.aspx");
            return;
        }
        SessionCcode = Session["Ccode"].ToString();
        SessionLcode = Session["Lcode"].ToString();
        SessionUserID = Session["UserId"].ToString();
        SessionUserName = Session["Usernmdisplay"] != null ? Session["Usernmdisplay"].ToString() : SessionUserID;

        if (!IsPostBack)
        {
            Page.Title = "PREMIER :: Deduction Master";
            HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Menu_Head_HR_Master"));
            if (li != null) li.Attributes.Add("class", "droplink active open");

            Load_Grade();
            Load_OtherDeduction();
        }

        Load_Data();
    }

    // Grade list = same source as the "Grade" dropdown (Wages Type) on Employee Details
    private void Load_Grade()
    {
        string query = "Select Distinct EmpType from MstEmployeeType where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "' Order by EmpType";
        DataTable DT = objdata.RptEmployeeMultipleDetails(query);

        ddlGrade.Items.Clear();
        ddlGrade.DataSource = DT;
        ddlGrade.DataTextField = "EmpType";
        ddlGrade.DataValueField = "EmpType";
        ddlGrade.DataBind();
        ddlGrade.Items.Insert(0, new ListItem("-Select-", "-Select-"));
    }

    private void Load_Data()
    {
        string query = "Select ID,Grade,FamilyAmt,BachelorAmt from MstDeduction_HRD";
        query = query + " where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' order by ID desc";
        DataTable DT = objdata.RptEmployeeMultipleDetails(query);
        Repeater1.DataSource = DT;
        Repeater1.DataBind();
    }

    // parse a numeric text box; blank = 0; returns false if invalid / negative
    private bool TryAmount(string text, out decimal value)
    {
        value = 0;
        text = (text ?? "").Trim();
        if (text == "") return true;
        if (!decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out value)) return false;
        return value >= 0;
    }

    private string Fmt(decimal d)
    {
        return d.ToString("0.00", CultureInfo.InvariantCulture);
    }

    // ---------------- HRD deduction ----------------

    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            if (ddlGrade.SelectedValue == "-Select-" || ddlGrade.SelectedValue == "")
            {
                Alert("Select the Grade...!");
                return;
            }

            decimal family, bachelor;
            if (!TryAmount(txtFamilyAmt.Text, out family))
            {
                Alert("Enter a valid Family Amount...!");
                return;
            }
            if (!TryAmount(txtBachelorAmt.Text, out bachelor))
            {
                Alert("Enter a valid Bachelor Amount...!");
                return;
            }

            string grade = ddlGrade.SelectedValue.Replace("'", "''");
            bool isEdit = (btnSave.Text == "Update" && hfID.Value != "");
            int editId = isEdit ? Convert.ToInt32(hfID.Value) : 0;

            // duplicate grade check (ignore the row being edited)
            string query = "Select ID from MstDeduction_HRD where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
            query = query + " And Grade='" + grade + "' And ID<>" + editId;
            DataTable DT = objdata.RptEmployeeMultipleDetails(query);
            if (DT.Rows.Count > 0)
            {
                Alert("HRD Deduction for this Grade Already Exists!");
                return;
            }

            if (isEdit)
            {
                query = "Update MstDeduction_HRD set Grade='" + grade + "',FamilyAmt=" + Fmt(family) + ",BachelorAmt=" + Fmt(bachelor);
                query = query + ",ModifiedBy='" + SessionUserName.Replace("'", "''") + "',ModifiedOn=GetDate()";
                query = query + " where ID=" + editId + " And Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
                objdata.RptEmployeeMultipleDetails(query);
                Alert("HRD Deduction Updated Successfully...!");
            }
            else
            {
                query = "Insert into MstDeduction_HRD (Ccode,Lcode,Grade,FamilyAmt,BachelorAmt,CreatedBy,CreatedOn)";
                query = query + " values('" + SessionCcode + "','" + SessionLcode + "','" + grade + "'," + Fmt(family) + "," + Fmt(bachelor);
                query = query + ",'" + SessionUserName.Replace("'", "''") + "',GetDate())";
                objdata.RptEmployeeMultipleDetails(query);
                Alert("HRD Deduction Saved Successfully...!");
            }

            Load_Data();
            Clear_HRD_Field();
        }
        catch (Exception ex)
        {
            Alert("Contact Admin....!");
        }
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Clear_HRD_Field();
    }

    protected void GridEditClick(object sender, CommandEventArgs e)
    {
        try
        {
            int id = Convert.ToInt32(e.CommandArgument);
            string query = "Select ID,Grade,FamilyAmt,BachelorAmt from MstDeduction_HRD where ID=" + id;
            query = query + " And Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
            DataTable DT = objdata.RptEmployeeMultipleDetails(query);

            if (DT.Rows.Count > 0)
            {
                hfID.Value = DT.Rows[0]["ID"].ToString();

                string grade = DT.Rows[0]["Grade"].ToString();
                if (ddlGrade.Items.FindByValue(grade) == null)
                {
                    // grade removed from Category Master since saving - keep it editable
                    ddlGrade.Items.Add(new ListItem(grade, grade));
                }
                ddlGrade.SelectedValue = grade;

                txtFamilyAmt.Text = Convert.ToDecimal(DT.Rows[0]["FamilyAmt"]).ToString("0.00");
                txtBachelorAmt.Text = Convert.ToDecimal(DT.Rows[0]["BachelorAmt"]).ToString("0.00");
                btnSave.Text = "Update";
            }
            else
            {
                Clear_HRD_Field();
            }
        }
        catch (Exception ex)
        {
            Alert("Contact Admin....!");
        }
    }

    protected void GridDeleteClick(object sender, CommandEventArgs e)
    {
        try
        {
            int id = Convert.ToInt32(e.CommandArgument);
            string query = "Select ID from MstDeduction_HRD where ID=" + id;
            query = query + " And Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
            DataTable DT = objdata.RptEmployeeMultipleDetails(query);

            if (DT.Rows.Count > 0)
            {
                query = "Delete from MstDeduction_HRD where ID=" + id;
                query = query + " And Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
                objdata.RptEmployeeMultipleDetails(query);
                Alert("HRD Deduction Deleted Successfully...!");
            }
            else
            {
                Alert("No Data Found..!");
            }
            Clear_HRD_Field();
            Load_Data();
        }
        catch (Exception ex)
        {
            Alert("Contact Admin....!");
        }
    }

    private void Clear_HRD_Field()
    {
        hfID.Value = "";
        Load_Grade();
        txtFamilyAmt.Text = "0.00";
        txtBachelorAmt.Text = "0.00";
        btnSave.Text = "Save";
    }

    // ---------------- Other deductions ----------------

    // Other deductions: always a single record per Ccode/Lcode.
    // Row exists  -> fields read-only, button shows "Edit"
    // Edit click  -> fields editable, button shows "Update" (Cancel visible)
    // Update      -> saves, back to read-only
    // No row yet  -> fields editable, button shows "Save"
    protected void btnSaveOther_Click(object sender, EventArgs e)
    {
        try
        {
            if (btnSaveOther.Text == "Edit")
            {
                SetOtherEditable(true);
                btnSaveOther.Text = "Update";
                btnCancelOther.Visible = true;
                return;
            }

            decimal amenities, temple, education, houseRent, ltc, wwCanteen;
            if (!TryAmount(txtAmenitiesAmt.Text, out amenities)) { Alert("Enter a valid Amenities Amount...!"); return; }
            if (!TryAmount(txtTempleAmt.Text, out temple)) { Alert("Enter a valid Temple Deduction...!"); return; }
            if (!TryAmount(txtEducationAmt.Text, out education)) { Alert("Enter a valid Educational Deduction Amount...!"); return; }
            if (!TryAmount(txtHouseRentAmt.Text, out houseRent)) { Alert("Enter a valid House Rent Deduction Amount...!"); return; }
            if (!TryAmount(txtLTCAmt.Text, out ltc)) { Alert("Enter a valid LTC Amount...!"); return; }
            if (!TryAmount(txtWWCanteenAmt.Text, out wwCanteen)) { Alert("Enter a valid WW Canteen Amount / Day...!"); return; }

            string user = SessionUserName.Replace("'", "''");
            string query;
            bool isUpdate = (btnSaveOther.Text == "Update" && hfIDOther.Value != "");

            if (!isUpdate)
            {
                // guard: never create a second row
                DataTable chk = objdata.RptEmployeeMultipleDetails("Select Top 1 ID from MstDeduction_Other where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'");
                if (chk.Rows.Count > 0)
                {
                    hfIDOther.Value = chk.Rows[0]["ID"].ToString();
                    isUpdate = true;
                }
            }

            if (isUpdate)
            {
                query = "Update MstDeduction_Other set AmenitiesAmt=" + Fmt(amenities) + ",TempleAmt=" + Fmt(temple);
                query = query + ",EducationAmt=" + Fmt(education) + ",HouseRentAmt=" + Fmt(houseRent);
                query = query + ",LTCAmt=" + Fmt(ltc) + ",WWCanteenAmtPerDay=" + Fmt(wwCanteen);
                query = query + ",ModifiedBy='" + user + "',ModifiedOn=GetDate()";
                query = query + " where ID=" + Convert.ToInt32(hfIDOther.Value) + " And Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
                objdata.RptEmployeeMultipleDetails(query);
                Alert("Other Deduction Updated Successfully...!");
            }
            else
            {
                query = "Insert into MstDeduction_Other (Ccode,Lcode,AmenitiesAmt,TempleAmt,EducationAmt,HouseRentAmt,LTCAmt,WWCanteenAmtPerDay,CreatedBy,CreatedOn)";
                query = query + " values('" + SessionCcode + "','" + SessionLcode + "'," + Fmt(amenities) + "," + Fmt(temple);
                query = query + "," + Fmt(education) + "," + Fmt(houseRent) + "," + Fmt(ltc) + "," + Fmt(wwCanteen);
                query = query + ",'" + user + "',GetDate())";
                objdata.RptEmployeeMultipleDetails(query);
                Alert("Other Deduction Saved Successfully...!");
            }
            Load_OtherDeduction();   // reload -> read-only with "Edit"
        }
        catch (Exception ex)
        {
            Alert("Contact Admin....!");
        }
    }

    protected void btnCancelOther_Click(object sender, EventArgs e)
    {
        Load_OtherDeduction();   // discard changes, back to read-only (or blank form if no row)
    }

    private void Load_OtherDeduction()
    {
        string query = "Select Top 1 ID,AmenitiesAmt,TempleAmt,EducationAmt,HouseRentAmt,isnull(LTCAmt,0) as LTCAmt,isnull(WWCanteenAmtPerDay,0) as WWCanteenAmtPerDay from MstDeduction_Other";
        query = query + " where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "' order by ID desc";
        DataTable DT = objdata.RptEmployeeMultipleDetails(query);

        if (DT.Rows.Count > 0)
        {
            hfIDOther.Value = DT.Rows[0]["ID"].ToString();
            txtAmenitiesAmt.Text = Convert.ToDecimal(DT.Rows[0]["AmenitiesAmt"]).ToString("0.00");
            txtTempleAmt.Text = Convert.ToDecimal(DT.Rows[0]["TempleAmt"]).ToString("0.00");
            txtEducationAmt.Text = Convert.ToDecimal(DT.Rows[0]["EducationAmt"]).ToString("0.00");
            txtHouseRentAmt.Text = Convert.ToDecimal(DT.Rows[0]["HouseRentAmt"]).ToString("0.00");
            txtLTCAmt.Text = Convert.ToDecimal(DT.Rows[0]["LTCAmt"]).ToString("0.00");
            txtWWCanteenAmt.Text = Convert.ToDecimal(DT.Rows[0]["WWCanteenAmtPerDay"]).ToString("0.00");
            SetOtherEditable(false);
            btnSaveOther.Text = "Edit";
            btnCancelOther.Visible = false;
        }
        else
        {
            hfIDOther.Value = "";
            txtAmenitiesAmt.Text = "0.00";
            txtTempleAmt.Text = "0.00";
            txtEducationAmt.Text = "0.00";
            txtHouseRentAmt.Text = "0.00";
            txtLTCAmt.Text = "0.00";
            txtWWCanteenAmt.Text = "0.00";
            SetOtherEditable(true);
            btnSaveOther.Text = "Save";
            btnCancelOther.Visible = true;
        }
    }

    private void SetOtherEditable(bool editable)
    {
        txtAmenitiesAmt.ReadOnly = !editable;
        txtTempleAmt.ReadOnly = !editable;
        txtEducationAmt.ReadOnly = !editable;
        txtHouseRentAmt.ReadOnly = !editable;
        txtLTCAmt.ReadOnly = !editable;
        txtWWCanteenAmt.ReadOnly = !editable;
    }

    private void Alert(string msg)
    {
        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('" + msg + "');", true);
    }
}