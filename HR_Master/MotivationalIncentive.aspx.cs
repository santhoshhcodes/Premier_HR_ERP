using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Altius.BusinessAccessLayer.BALDataAccess;

public partial class HR_MotivationalIncentive : System.Web.UI.Page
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
        SessionUserName = Session["Usernmdisplay"].ToString();
        SessionUserID = Session["UserId"].ToString();

        if (!IsPostBack)
        {
            Page.Title = "PREMIER :: Motivational Incentive Master";
            HtmlGenericControl li = Page.Master.FindControl("Menu_Head_HR_Master") as HtmlGenericControl;
            if (li != null)
            {
                li.Attributes.Add("class", "droplink active open");
            }
            Load_Grade();
        }

        Load_Data_MotivationalIncentive();
    }

    // Grade = same list the Employee Details page shows (MstEmployeeType.EmpType), for the logged-in company / unit
    private void Load_Grade()
    {
        string query = "Select Distinct EmpType from MstEmployeeType where CCode='" + SessionCcode.Replace("'", "''") + "'";
        query = query + " And LCode='" + SessionLcode.Replace("'", "''") + "' Order by EmpType";
        DataTable dt = objdata.RptEmployeeMultipleDetails(query);

        DataRow dr = dt.NewRow();
        dr["EmpType"] = "-Select-";
        dt.Rows.InsertAt(dr, 0);

        ddlGrade.Items.Clear();
        ddlGrade.DataSource = dt;
        ddlGrade.DataTextField = "EmpType";
        ddlGrade.DataValueField = "EmpType";
        ddlGrade.DataBind();
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            string query = "";
            DataTable DT = new DataTable();
            bool ErrFlag = false;

            int fromDays, toDays;
            decimal amount;

            if (ddlGrade.SelectedValue == "-Select-")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Select the Grade..!');", true);
            }
            else if (!int.TryParse(txtFromDays.Text.Trim(), out fromDays) || !int.TryParse(txtToDays.Text.Trim(), out toDays))
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter valid From Days and To Days..!');", true);
            }
            else if (!decimal.TryParse(txtAmount.Text.Trim(), out amount) || amount <= 0)
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter a valid Amount..!');", true);
            }
            else if (fromDays > toDays)
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('From Days cannot be greater than To Days..!');", true);
            }
            else
            {
                string grade = ddlGrade.SelectedValue.Replace("'", "''");
                string editId = "0";
                if (btnSave.Text == "Update")
                {
                    int tmp;
                    editId = int.TryParse(hfAutotid.Value, out tmp) ? tmp.ToString() : "0";
                }

                // same grade must not have overlapping day ranges
                query = "Select * from MstMotivationalIncentive where Ccode='" + SessionCcode.Replace("'", "''") + "'";
                query = query + " And Lcode='" + SessionLcode.Replace("'", "''") + "' And Grade='" + grade + "'";
                query = query + " And Auto_id<>" + editId;
                query = query + " And FromDays<=" + toDays + " And ToDays>=" + fromDays;
                DT = objdata.RptEmployeeMultipleDetails(query);

                if (DT.Rows.Count != 0)
                {
                    ErrFlag = true;
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('This day range overlaps an existing range for this Grade..!');", true);
                }
                else if (btnSave.Text == "Save")
                {
                    query = "Insert into MstMotivationalIncentive (Ccode,Lcode,Grade,FromDays,ToDays,Amount,CreatedBy,CreatedOn) ";
                    query = query + " Values ('" + SessionCcode.Replace("'", "''") + "','" + SessionLcode.Replace("'", "''") + "','" + grade + "',";
                    query = query + " " + fromDays + "," + toDays + "," + amount.ToString("0.00") + ",'" + SessionUserName.Replace("'", "''") + "',GetDate())";
                    objdata.RptEmployeeMultipleDetails(query);
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Saved Successfully...!');", true);
                }
                else if (btnSave.Text == "Update")
                {
                    query = "Update MstMotivationalIncentive set Grade='" + grade + "',FromDays=" + fromDays + ",ToDays=" + toDays;
                    query = query + ",Amount=" + amount.ToString("0.00");
                    query = query + " Where Ccode='" + SessionCcode.Replace("'", "''") + "' And Lcode='" + SessionLcode.Replace("'", "''") + "'";
                    query = query + " And Auto_id=" + editId;
                    objdata.RptEmployeeMultipleDetails(query);
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Updated Successfully...!');", true);
                }
            }

            if (!ErrFlag)
            {
                Clear_All_Field();
            }
            Load_Data_MotivationalIncentive();
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script",
                "SaveMsgAlert('Error: " + ex.Message.Replace("'", " ").Replace("\r", " ").Replace("\n", " ") + "');", true);
        }
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        Clear_All_Field();
    }

    private void Clear_All_Field()
    {
        ddlGrade.SelectedValue = "-Select-";
        txtFromDays.Text = "0";
        txtToDays.Text = "0";
        txtAmount.Text = "0";
        hfAutotid.Value = "";
        btnSave.Text = "Save";
    }

    protected void GridDeleteEnquiryClick(object sender, CommandEventArgs e)
    {
        try
        {
            int id;
            if (!int.TryParse(e.CommandName, out id)) return;

            string query = "Delete from MstMotivationalIncentive where Auto_id=" + id;
            query = query + " And Ccode='" + SessionCcode.Replace("'", "''") + "'";
            query = query + " And Lcode='" + SessionLcode.Replace("'", "''") + "'";
            objdata.RptEmployeeMultipleDetails(query);

            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Motivational Incentive Deleted Successfully');", true);
            Clear_All_Field();
            Load_Data_MotivationalIncentive();
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script",
                "SaveMsgAlert('Error: " + ex.Message.Replace("'", " ").Replace("\r", " ").Replace("\n", " ") + "');", true);
        }
    }

    protected void GridEditEnquiryClick(object sender, CommandEventArgs e)
    {
        try
        {
            int id;
            if (!int.TryParse(e.CommandName, out id)) return;

            string query = "Select * from MstMotivationalIncentive Where Auto_id=" + id;
            query = query + " And Ccode='" + SessionCcode.Replace("'", "''") + "'";
            query = query + " And Lcode='" + SessionLcode.Replace("'", "''") + "'";
            DataTable DT = objdata.RptEmployeeMultipleDetails(query);

            if (DT.Rows.Count != 0)
            {
                string grade = DT.Rows[0]["Grade"].ToString();
                if (ddlGrade.Items.FindByValue(grade) == null)
                {
                    // grade no longer in the master list - keep it selectable so the record can still be edited
                    ddlGrade.Items.Add(new ListItem(grade, grade));
                }
                ddlGrade.SelectedValue = grade;
                txtFromDays.Text = DT.Rows[0]["FromDays"].ToString();
                txtToDays.Text = DT.Rows[0]["ToDays"].ToString();
                txtAmount.Text = Convert.ToDecimal(DT.Rows[0]["Amount"]).ToString("0.00");
                hfAutotid.Value = id.ToString();
                btnSave.Text = "Update";
            }
            else
            {
                Clear_All_Field();
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script",
                "SaveMsgAlert('Error: " + ex.Message.Replace("'", " ").Replace("\r", " ").Replace("\n", " ") + "');", true);
        }
    }

    private void Load_Data_MotivationalIncentive()
    {
        string query = "Select * from MstMotivationalIncentive where Ccode='" + SessionCcode.Replace("'", "''") + "'";
        query = query + " and Lcode='" + SessionLcode.Replace("'", "''") + "' Order by Grade,FromDays";
        DataTable DT = objdata.RptEmployeeMultipleDetails(query);

        Repeater1.DataSource = DT;
        Repeater1.DataBind();
    }

    public override void VerifyRenderingInServerForm(Control control)
    {
        /* Verifies that the control is rendered */
    }
}