using System;
using System.Collections.Generic;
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
using System.Net;
using System.Drawing;

public partial class Default2 : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();
    string SessionCcode;
    string SessionLcode;
    string SessionUserID;
    string SessionAdmin;
    bool ErrFlag = true;
    string DataRow;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            Response.Redirect("../Default.aspx");
            Response.Write("Your session expired");

        }
        SessionCcode = Session["Ccode"].ToString();
        SessionLcode = Session["Lcode"].ToString();
        SessionAdmin = Session["Isadmin"].ToString();


        if (!IsPostBack)
        {
            Page.Title = "HR Module :: Master";
            //HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Link_Admin_Master"));
            //li.Attributes.Add("class", "droplink active open");
            Initial_Data_Referesh();
            Load_Data();
            Load_Policies();
        }
        Load_OLD_Data();

    }


    protected void Initial_Data_Referesh()
    {

        try
        {

            DataTable dt = new DataTable();
            dt.Columns.Add(new DataColumn("Policies_Name", typeof(string)));
            dt.Columns.Add(new DataColumn("F_Name", typeof(string)));
            dt.Columns.Add(new DataColumn("Doc_Name", typeof(string)));
            Repeater1.DataSource = dt;
            Repeater1.DataBind();
            ViewState["Doc_Name"] = Repeater1.DataSource;

        }
        catch (Exception ex)
        {

        }
    }

    private void Load_OLD_Data()
    {
        DataTable dt = new DataTable();
        dt = (DataTable)ViewState["Doc_Name"];
        Repeater1.DataSource = dt;
        Repeater1.DataBind();
    }

    private void Load_Policies()
    {
        string SSQL = "";
        DataTable DT = new DataTable();

        SSQL = "Select * from MstPolicy where Ccode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
        DT = objdata.RptEmployeeMultipleDetails(SSQL);
        txtPolicies.DataSource = DT;
        txtPolicies.DataTextField = "Policy";
        txtPolicies.DataValueField = "Policy";
        txtPolicies.DataBind();
        txtPolicies.Items.Insert(0, new ListItem("-Select-", "-Select-"));
    }

    private void Load_Data()
    {
        string query = "";
        DataTable dt = new DataTable();
        query = " Select Policies_Name,F_Name,Doc_Name From Policies_Upload where  Compcode ='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
        dt = objdata.RptEmployeeMultipleDetails(query);

        Repeater1.DataSource = dt;
        Repeater1.DataBind();
        ViewState["Doc_Name"] = Repeater1.DataSource;

    }
    protected void btnDownload_Grid_Cllick(object sender, CommandEventArgs e)
    {
        DataTable dt = new DataTable();
        dt = (DataTable)ViewState["Doc_Name"];
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            if (dt.Rows[i]["Doc_Name"].ToString() == e.CommandName.ToString())
            {
                string F_Name = e.CommandName.ToString();
                string[] SplitStr = F_Name.Split('.');

                string SufStr = SplitStr[1].ToString();

                string Path = MapPath("~/assets/uploads/CORAL/Document/" + F_Name);
                WebClient user = new WebClient();

                byte[] vs = user.DownloadData(Path);


                if (vs != null)
                {
                    Response.ContentType = "Application/pdf";

                    if (SufStr.ToString() == "pdf")
                    {
                        Response.AppendHeader("Content-Disposition", "attachment;filename=Policies" + txtfilename.Text + ".pdf");
                    }
                    else if (SufStr.ToString() == "ppt" || SufStr.ToString() == "pptx")
                    {
                        Response.AppendHeader("Content-Disposition", "attachment;filename=Policies" + txtfilename.Text + ".ppt");
                    }
                    else if (SufStr.ToString() == "jpg")
                    {
                        Response.AppendHeader("Content-Disposition", "attachment;filename=Policies" + txtfilename.Text + ".jpg");
                    }
                    else if (SufStr.ToString() == "png")
                    {
                        Response.AppendHeader("Content-Disposition", "attachment;filename=Policies" + txtfilename.Text + ".png");
                    }
                    else if (SufStr.ToString() == "zip")
                    {
                        Response.AppendHeader("Content-Disposition", "attachment;filename=Policies" + txtfilename.Text + ".zip");
                    }
                    else if (SufStr.ToString() == "rar")
                    {
                        Response.AppendHeader("Content-Disposition", "attachment;filename=Policies" + txtfilename.Text + ".rar");
                    }


                    Response.Cache.SetCacheability(HttpCacheability.NoCache);
                    Response.TransmitFile(Path);
                    Response.End();
                }
            }
        }

    }


    protected void btnupload_Click1(object sender, EventArgs e)
    {

        if (FileUpload1.HasFile)
        {
            string F_Name = FileUpload1.FileName.ToString();
            string fpath = "~/assets/uploads/CORAL/Document/";
            FileUpload1.SaveAs(Server.MapPath(fpath + F_Name));
            lbldoc_name.Text = F_Name;
            DataTable dt = new DataTable();
            bool ErrFlag = false;
            DataRow dr = null;
            dt = (DataTable)ViewState["Doc_Name"];

            if (txtfilename.Text == "")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Enter FileName');", true);
            }

            if (lbldoc_name.Text == "")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Upload DocumentName');", true);
            }
            if (!ErrFlag)
            {
                dr = dt.NewRow();

                dr["Policies_Name"] = txtPolicies.Text;
                dr["F_Name"] = txtfilename.Text;
                dr["Doc_Name"] = F_Name;

                dt.Rows.Add(dr);
                ViewState["Doc_Name"] = dt;
                Repeater1.DataSource = dt;
                Repeater1.DataBind();

            }
            txtPolicies.SelectedIndex = 0;
            txtfilename.Text = "";
            lbldoc_name.Text = "";
            //btnadd_Click(sender, e);

        }


    }

    protected void btnDelete_Grid_Click(object sender, CommandEventArgs e)
    {
        DataTable dt = new DataTable();
        string SSQL = "";
        SSQL = "Delete From Policies_Upload where Doc_Name='" + e.CommandName.ToString() + "' and compcode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
        objdata.RptEmployeeMultipleDetails(SSQL);
        Load_Data();

    }


    void Clear()
    {
        txtfilename.Text = "";
        lbldoc_name.Text = "";
    }


    protected void btnadd_Click(object sender, EventArgs e)
    {

    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        txtPolicies.Text = "";
        txtfilename.Text = "";
        lbldoc_name.Text = "";
    }

    protected void btnsave_Click(object sender, EventArgs e)
    {
        try
        {
            string SSQL;
            DataTable DT_Check = new DataTable();

            if (btnsave.Text == "Save")

            {
                SSQL = "Delete From Policies_Upload where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                objdata.RptEmployeeMultipleDetails(SSQL);

                DataTable dt = (DataTable)ViewState["Doc_Name"];

                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    SSQL = "Insert Into Policies_Upload (CompCode,LocCode,Policies_Name,F_Name,Doc_Name)";
                    SSQL = SSQL + " Values('" + SessionCcode + "','" + SessionLcode + "','" + dt.Rows[i]["Policies_Name"].ToString() + "','" + dt.Rows[i]["F_Name"].ToString() + "','" + dt.Rows[i]["Doc_Name"].ToString() + "')";
                    objdata.RptEmployeeMultipleDetails(SSQL);

                }
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert(' Saved Successfully');", true);
                Clear();
                Load_Data();
            }


        }
        catch (Exception ex)
        {

        }
    }
}







