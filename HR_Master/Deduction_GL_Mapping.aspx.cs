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

public partial class HR_Master_Deduction_GL_Mapping : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();
    string SessionAdmin;
    string SessionCcode;
    string SessionLcode;
    string Query = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            Response.Redirect("../Default.aspx");
            Response.Write("Your session expired");
        }
        string ss = Session["UserId"].ToString();
        SessionAdmin = Session["Isadmin"].ToString();
        SessionCcode = Session["Ccode"].ToString();
        SessionLcode = Session["Lcode"].ToString();
        if (!IsPostBack)
        {
            Load_grade_Det();
            Load_Deduction_Det();
        }
        Load_Data_GL();
    }

    private void Load_grade_Det()
    {
        DataTable dtdsupp = new DataTable();
        ddlEmployeeType.Items.Clear();
        //Query = "Select EmpTypeCd,EmpType from MstEmployeeType where EmpCategory='" + ddlCategory.SelectedValue + "'";
        //Query = "Select '-----Select------' EmpType union ";
        Query = "Select EmpType from mstEmployeeType where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
        dtdsupp = objdata.RptEmployeeMultipleDetails(Query);
        ddlEmployeeType.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["EmpType"] = "-Select-";
        dr["EmpType"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        ddlEmployeeType.DataTextField = "EmpType";
        ddlEmployeeType.DataValueField = "EmpType";
        ddlEmployeeType.DataBind();
        
    }

    private void Load_Deduction_Det()
    {
        DataTable dtdsupp = new DataTable();
        txtDeduction_List.Items.Clear();
        //Query = "Select EmpTypeCd,EmpType from MstEmployeeType where EmpCategory='" + ddlCategory.SelectedValue + "'";
        //Query = "Select '-Select-' as Ded_List union ";
        Query = "Select Deduction_Name as Ded_List from MstDeduction_List where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        dtdsupp = objdata.RptEmployeeMultipleDetails(Query);
        txtDeduction_List.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["Ded_List"] = "-Select-";
        dr["Ded_List"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        txtDeduction_List.DataTextField = "Ded_List";
        txtDeduction_List.DataValueField = "Ded_List";
        txtDeduction_List.DataBind();

    }


    protected void ddlEmployeeType_SelectedIndexChanged(object sender, EventArgs e)
    {        
       // Load_Data();

    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            String MsgFlag = "Insert";
            DataTable dt = new DataTable();
            Query = "select * from MstDeduction_GL_Det where Grade='" + ddlEmployeeType.SelectedValue + "' and Deduction_Name='" + txtDeduction_List.SelectedValue + "' and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
            dt = objdata.RptEmployeeMultipleDetails(Query);
            if (dt.Rows.Count > 0)
            {
                Query = "Delete from MstDeduction_GL_Det where Grade='" + ddlEmployeeType.SelectedValue + "' and Deduction_Name='" + txtDeduction_List.SelectedValue + "' and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                dt = objdata.RptEmployeeMultipleDetails(Query);
                MsgFlag = "Update";
            }

            Query = "";
            Query = Query + "Insert into MstDeduction_GL_Det(CompCode,LocCode,Grade,Deduction_Name,GL_Code,GL_Desc) Values('" + SessionCcode + "','" + SessionLcode + "',";
            Query = Query + "'" + ddlEmployeeType.SelectedValue + "','" + txtDeduction_List.SelectedValue + "','" + txtGL_Code.Text + "','" + txtGl_Description.Text + "')";
            objdata.RptEmployeeMultipleDetails(Query);
            Clear();
            Load_Data_GL();
            if (MsgFlag == "Insert")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Saved Successfully');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Update Successfully');", true);
            }
        }
        catch (Exception Ex)
        {

        }
    }
    protected void btnClear_Click(object sender, EventArgs e)
    {
        Clear();
    }
    public void Clear()
    {
        txtDeduction_List.SelectedIndex = 0;
        txtGL_Code.Text = "";
        txtGl_Description.Text = "";
        //txtBasic.Text = "0";
        //txtSpl.Text = "0";
        //txtHRA.Text = "0";
        //txtvehicle.Text = "0";
        //txtCommunication.Text = "0";
        //txtJornal.Text = "0";
        //txtUniform.Text = "0";
        //txtConv.Text = "0";
        //txtEdu.Text = "0";
        //txtMedi.Text = "0";
        //txtWash.Text = "0";
        //txtIncentive.Text = "0";
        //txtRAI.Text = "0";
        //txtMedi.Text = "0";
        ////ddlCategory.SelectedIndex = "0";
        ////ddlEmployeeType.SelectedValue = "0";
    }

    

    private void Load_Data_GL()
    {
        string query = "";
        DataTable DT = new DataTable();
        query = "Select * from MstDeduction_GL_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        
        query = query + " Order by Grade,Deduction_Name Asc";
        DT = objdata.RptEmployeeMultipleDetails(query);
        Repeater1.DataSource = DT;
        Repeater1.DataBind();
    }

    protected void GridDeleteEnquiryClick(object sender, CommandEventArgs e)
    {
        try
        {
            string query;
            DataTable DT = new DataTable();

            query = "select * from MstDeduction_GL_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Grade='" + e.CommandName.ToString() + "'";
            query = query + " And Deduction_Name='" + e.CommandArgument.ToString() + "'";
            DT = objdata.RptEmployeeMultipleDetails(query);

            if (DT.Rows.Count > 0)
            {
                query = "Delete from MstDeduction_GL_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Grade='" + e.CommandName.ToString() + "'";
                query = query + " And Deduction_Name='" + e.CommandArgument.ToString() + "'";
                objdata.RptEmployeeMultipleDetails(query);

                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('GL Code Deleted Successfully...!');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('GL Code Not Found..!');", true);
            }
            Load_Data_GL();

        }
        catch (Exception ex)
        {

        }
    }

    protected void GridEditEnquiryClick(object sender, CommandEventArgs e)
    {
        try
        {
            string query;
            DataTable DT = new DataTable();

            query = "select * from MstDeduction_GL_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Grade='" + e.CommandName.ToString() + "'";
            query = query + " And Deduction_Name='" + e.CommandArgument.ToString() + "'";
            DT = objdata.RptEmployeeMultipleDetails(query);

            if (DT.Rows.Count > 0)
            {
                ddlEmployeeType.SelectedValue = DT.Rows[0]["Grade"].ToString();
                txtDeduction_List.SelectedValue = DT.Rows[0]["Deduction_Name"].ToString();
                txtGL_Code.Text = DT.Rows[0]["GL_Code"].ToString();
                txtGl_Description.Text = DT.Rows[0]["GL_Desc"].ToString();
            }
            else
            {
                ddlEmployeeType.SelectedIndex = 0;
                txtDeduction_List.SelectedIndex = 0;
                txtGL_Code.Text = "";
                txtGl_Description.Text = "";
            }

        }
        catch (Exception ex)
        {

        }
    }
}