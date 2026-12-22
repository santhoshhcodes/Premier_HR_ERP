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

public partial class HR_Advance_PTax : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();
    string SessionAdmin;
    string SessionCcode;
    string SessionLcode;
    string SessionUser;
    string SSQL;

    // Persists across postbacks so the Repeater knows whether the textboxes are editable
    protected bool EditMode
    {
        get { return ViewState["EditMode"] != null && (bool)ViewState["EditMode"]; }
        set { ViewState["EditMode"] = value; }
    }

    // Selected grade (EmpType text, same value the Contractor Advance page stores in GradeType). "" when nothing selected.
    private string GradeText
    {
        get
        {
            if (ddlWagesType.SelectedValue == "0" || ddlWagesType.SelectedItem == null) return "";
            return ddlWagesType.SelectedItem.Text.Replace("'", "''");
        }
    }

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
            EditMode = false;
            Load_Grid();
            SetButtons();
        }
    }

    // Same source as the Contractor Advance page
    public void Load_WagesCode()
    {
        DataTable dtdsupp = new DataTable();
        ddlWagesType.Items.Clear();
        SSQL = "Select EmpTypeCd,EmpType from MstEmployeeType where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
        dtdsupp = objdata.RptEmployeeMultipleDetails(SSQL);
        ddlWagesType.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["EmpType"] = "-Select-";
        dr["EmpTypeCd"] = "0";
        dtdsupp.Rows.InsertAt(dr, 0);
        ddlWagesType.DataTextField = "EmpType";
        ddlWagesType.DataValueField = "EmpTypeCd";
        ddlWagesType.DataBind();
    }

    protected void ddlWagesType_SelectedIndexChanged(object sender, EventArgs e)
    {
        EditMode = false;
        if (GradeText != "") Seed_Default_Slabs();
        Load_Grid();
        SetButtons();
    }

    // First time a grade is opened, create its default slabs (editable afterwards)
    private void Seed_Default_Slabs()
    {
        SSQL = "Select ID from PTax where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and GradeType='" + GradeText + "'";
        DataTable DT = objdata.RptEmployeeMultipleDetails(SSQL);
        if (DT.Rows.Count != 0) return;

        string[,] slabs = new string[,]
        {
            { "1", "0",     "21000", "0"   },
            { "2", "21001", "30000", "21"  },
            { "3", "30001", "45000", "53"  },
            { "4", "45001", "60000", "103" },
            { "5", "60001", "75000", "154" },
            { "6", "75001", "NULL",  "204" }
        };

        for (int i = 0; i < slabs.GetLength(0); i++)
        {
            string to = slabs[i, 2] == "NULL" ? "NULL" : "'" + slabs[i, 2] + "'";
            SSQL = "Insert into PTax (SNo,FromAmt,ToAmt,PTaxAmt,Ccode,Lcode,GradeType,ModifiedBy,ModifiedDate) values('";
            SSQL = SSQL + slabs[i, 0] + "','" + slabs[i, 1] + "'," + to + ",'" + slabs[i, 3] + "','" + SessionCcode + "','" + SessionLcode + "','" + GradeText + "','" + SessionUser + "',getDate())";
            objdata.RptEmployeeMultipleDetails(SSQL);
        }
    }

    private void Load_Grid()
    {
        if (GradeText == "")
        {
            Repeater1.DataSource = new DataTable();
            Repeater1.DataBind();
            return;
        }

        SSQL = "Select ID,SNo,Format(FromAmt,'0.##') as FromAmt,isnull(Format(ToAmt,'0.##'),'') as ToAmt,Format(PTaxAmt,'0.##') as PTaxAmt";
        SSQL = SSQL + " from PTax where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and GradeType='" + GradeText + "' order by SNo";
        DataTable DT = objdata.RptEmployeeMultipleDetails(SSQL);
        Repeater1.DataSource = DT;
        Repeater1.DataBind();   // re-evaluates ReadOnly='<%# !EditMode %>'
    }

    // Show Edit in view mode; Save/Cancel in edit mode; nothing until a grade is chosen
    private void SetButtons()
    {
        bool hasGrade = GradeText != "";
        btnEdit.Visible = hasGrade && !EditMode;
        btnSave.Visible = hasGrade && EditMode;
        btnReset.Visible = hasGrade && EditMode;
    }

    protected void btnEdit_Click(object sender, EventArgs e)
    {
        if (GradeText == "") { Alert("Select the Grade Type....!"); return; }
        EditMode = true;
        Load_Grid();      // rebind so the textboxes become editable
        SetButtons();
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            if (GradeText == "") { Alert("Select the Grade Type....!"); return; }

            int count = Repeater1.Items.Count;
            int[] ids = new int[count];
            decimal[] from = new decimal[count];
            decimal?[] to = new decimal?[count];
            decimal[] tax = new decimal[count];

            // 1) read + validate everything first
            //    (on validation failure we return and stay in edit mode so the user can fix it)
            for (int i = 0; i < count; i++)
            {
                RepeaterItem item = Repeater1.Items[i];
                ids[i] = Convert.ToInt32(((HiddenField)item.FindControl("hfID")).Value);
                string sFrom = ((TextBox)item.FindControl("txtFrom")).Text.Trim();
                string sTo = ((TextBox)item.FindControl("txtTo")).Text.Trim();
                string sTax = ((TextBox)item.FindControl("txtPTax")).Text.Trim();
                int row = i + 1;

                if (!decimal.TryParse(sFrom, NumberStyles.Number, CultureInfo.InvariantCulture, out from[i]) || from[i] < 0)
                { Alert("Row " + row + ": enter a valid From Amount....!"); return; }

                if (sTo == "") to[i] = null;
                else
                {
                    decimal t;
                    if (!decimal.TryParse(sTo, NumberStyles.Number, CultureInfo.InvariantCulture, out t) || t < 0)
                    { Alert("Row " + row + ": enter a valid To Amount....!"); return; }
                    to[i] = t;
                }

                if (!decimal.TryParse(sTax, NumberStyles.Number, CultureInfo.InvariantCulture, out tax[i]) || tax[i] < 0)
                { Alert("Row " + row + ": enter a valid P.Tax Amount....!"); return; }

                if (to[i].HasValue && to[i].Value < from[i])
                { Alert("Row " + row + ": To Amount must not be less than From Amount....!"); return; }

                if (!to[i].HasValue && i != count - 1)
                { Alert("Row " + row + ": only the last row can have an empty To Amount (Above)....!"); return; }

                if (i > 0 && to[i - 1].HasValue && from[i] <= to[i - 1].Value)
                { Alert("Row " + row + ": From Amount must be greater than the previous row's To Amount....!"); return; }
            }

            // 2) save (only rows of the selected grade)
            for (int i = 0; i < count; i++)
            {
                string toSql = to[i].HasValue ? "'" + to[i].Value.ToString(CultureInfo.InvariantCulture) + "'" : "NULL";
                SSQL = "Update PTax set FromAmt='" + from[i].ToString(CultureInfo.InvariantCulture) + "',ToAmt=" + toSql;
                SSQL = SSQL + ",PTaxAmt='" + tax[i].ToString(CultureInfo.InvariantCulture) + "',ModifiedBy='" + SessionUser + "',ModifiedDate=getDate()";
                SSQL = SSQL + " where ID='" + ids[i] + "' and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and GradeType='" + GradeText + "'";
                objdata.RptEmployeeMultipleDetails(SSQL);
            }

            EditMode = false;       // back to view mode only after a successful save
            Alert("Saved Successfully....!");
            Load_Grid();
            SetButtons();
        }
        catch (Exception ex)
        {
            Alert("Contact Admin....!");
        }
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        EditMode = false;
        Load_Grid();
        SetButtons();
    }

    private void Alert(string msg)
    {
        ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('" + msg.Replace("'", "\\'") + "');", true);
    }
}