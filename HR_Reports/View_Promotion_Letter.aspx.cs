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


public partial class View_Promotion_Letter : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();
    string SessionCcode;
    string SessionLcode;
    string SessionAdmin;
    string SessionUseID;

    protected void Page_Load(object sender, EventArgs e)
    {

        SessionCcode = Session["Ccode"].ToString();
        SessionLcode = Session["Lcode"].ToString();
        SessionAdmin = Session["Isadmin"].ToString();
        SessionUseID = Session["UserId"].ToString();

        if (Session["UserId"] == null)
        {
            Response.Redirect("../Default.aspx");
            Response.Write("Your session expired");
        }
        

        if (!IsPostBack)
        {
            Page.Title = "CORAL ERP :: Promotion Letter";
            Initial_Data_Referesh();
            Load_Letter();
            Load_Data();
        }
        
    }


    protected void Initial_Data_Referesh()
    {
        try
        {
            DataTable dt = new DataTable();
            dt.Columns.Add(new DataColumn("F_Name", typeof(string)));
            dt.Columns.Add(new DataColumn("Doc_Name", typeof(string)));
            Repeater2.DataSource = dt;
            Repeater2.DataBind();
            ViewState["doc_Name"] = Repeater2.DataSource;

        }
        catch (Exception ex)
        {

        }
    }

    private void Load_Letter()
    {
        try
        {
            string query = "";
            DataTable dt = new DataTable();
            query = "select distinct Policies_Name from Policies_Upload where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
            dt = objdata.RptEmployeeMultipleDetails(query);
            ddlPolicies.DataSource = dt;
            DataRow dr = dt.NewRow();
            dr["Policies_Name"] = "-Select-";
            dr["Policies_Name"] = "-Select-";
            dt.Rows.InsertAt(dr, 0);
            ddlPolicies.DataValueField = "Policies_Name";
            ddlPolicies.DataTextField = "Policies_Name";
            ddlPolicies.DataBind();
        }
        catch (Exception ex)
        {

        }
    }

    protected void ddlPolicies_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        //Load_Data();
    }
    private void Load_Data()
    {
        try
        {
            string query = "";
            DataTable dt = new DataTable();
            query = " Select F_Name,Doc_Name From Letter_Upload where  Compcode ='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
            query = query + " and EmpNo='"+ SessionUseID +"'";
            dt = objdata.RptEmployeeMultipleDetails(query);
            Repeater2.DataSource = dt;
            Repeater2.DataBind();
            ViewState["doc_Name"] = Repeater2.DataSource;
        }
        catch(Exception ex)
        {

        }
    }



    protected void BtnDownloadgrid_Click(object sender, CommandEventArgs e)
    {
        DataTable dt = new DataTable();
        dt = (DataTable)ViewState["doc_Name"];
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
                        Response.AppendHeader("Content-Disposition", "attachment;filename=Promotion" + Convert.ToDateTime(DateTime.Now).ToString() + ".pdf");
                    }
                    else if (SufStr.ToString() == "ppt" || SufStr.ToString() == "pptx")
                    {
                        Response.AppendHeader("Content-Disposition", "attachment;filename=Promotion" + Convert.ToDateTime(DateTime.Now) + ".ppt");
                    }
                    else if (SufStr.ToString() == "jpg")
                    {
                        Response.AppendHeader("Content-Disposition", "attachment;filename=Promotion" + Convert.ToDateTime(DateTime.Now) + ".jpg");
                    }
                    else if (SufStr.ToString() == "png")
                    {
                        Response.AppendHeader("Content-Disposition", "attachment;filename=Promotion" + Convert.ToDateTime(DateTime.Now) + ".png");
                    }
                    else if (SufStr.ToString() == "zip")
                    {
                        Response.AppendHeader("Content-Disposition", "attachment;filename=Promotion" + Convert.ToDateTime(DateTime.Now) + ".zip");
                    }
                    else if (SufStr.ToString() == "rar")
                    {
                        Response.AppendHeader("Content-Disposition", "attachment;filename=Promotion" + Convert.ToDateTime(DateTime.Now) + ".rar");
                    }


                    Response.Cache.SetCacheability(HttpCacheability.NoCache);
                    Response.TransmitFile(Path);
                    Response.End();
                }
            }
        }

    }

}