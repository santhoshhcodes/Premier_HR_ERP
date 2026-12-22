using System;
using Altius.BusinessAccessLayer.BALDataAccess;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Text;
using System.Web.Services;
using System.Web.Script.Serialization;

public partial class admin_master_NewUserSub : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();
    string SessionCMS;
    string SessionRights;
    string SessionEpay;
    string SessionLocationName;
    string SSQL = "";
    bool ErrFlg = false;
    string SessionCcode = "";
    string SessionLcode = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if ((string)Session["UserID"] == null)
        {
            Response.Redirect("../Default.aspx");
        }
        else
        {
            SessionCcode = Session["Ccode"].ToString();
            SessionLcode = Session["Lcode"].ToString();

            if (!IsPostBack)
            {
                Initial_Data_Table();
                Load_Data_Department_and_Location();
                Load_Designation();

                if ((string)Session["UserIDEdit"] != null)
                {
                    Search(Session["UserIDEdit"].ToString());
                }

            }

            Load_OLD_data();
        }
    }

    private void Load_Data_Department_and_Location()
    {
        try
        {
            SSQL = "";
            DataTable DT = new DataTable();

            if (ddlType.SelectedItem.Text == "Department")
            {
                if (SessionLcode == "PRECOT - M")
                {
                    SSQL = "Select Division[Name] from Division_Master Where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
                    SSQL = SSQL + " and Division <>'PM 1 & 2'";
                }
                else
                {
                    SSQL = " Select DeptName[Name] from Department_Mst where CompCode='" + SessionCcode + "' and ";
                    SSQL = SSQL + " LocCode ='" + SessionLcode + "' ";
                }
            }
            else
            {
                SSQL = "Select Loc_Short[Name] from LocationMst Where Ccode='" + SessionCcode + "' and ";
                SSQL = SSQL + " Lcode Not in ('PRECOT - H','PRECOT - CO','" + SessionLcode + "')";
            }

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            ddlDepartment.DataSource = DT;

            DataRow dr = DT.NewRow();

            dr["Name"] = "-Select-";

            DT.Rows.InsertAt(dr, 0);

            ddlDepartment.DataTextField = "Name";
            ddlDepartment.DataValueField = "Name";
            ddlDepartment.DataBind();
        }
        catch (Exception ex)
        {

        }
    }

    private void Load_Designation()
    {
        SSQL = "";
        SSQL = "Select DesigCode,DesigName from MstDesignation where Ccode='" + SessionCcode + "' and ";
        SSQL = SSQL + " Lcode ='" + SessionLcode + "' and Status='Add'";
        DataTable DT = new DataTable();
        DT = objdata.RptEmployeeMultipleDetails(SSQL);

        txtDesignation.DataSource = DT;

        DataRow dr = DT.NewRow();

        dr["DesigCode"] = "-Select-";
        dr["DesigName"] = "-Select-";

        DT.Rows.InsertAt(dr, 0);

        txtDesignation.DataTextField = "DesigName";
        txtDesignation.DataValueField = "DesigCode";
        txtDesignation.DataBind();
    }
    private void Search(string id)
    {
        try
        {
            SSQL = "";
            SSQL = "Select * from UserDetails where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and UserID='" + id + "'";
            DataTable dt = new DataTable();
            dt = objdata.RptEmployeeMultipleDetails(SSQL);
            if (dt.Rows.Count > 0)
            {
                txtNewUserID.Enabled = false;
                ddlUserRole.SelectedValue = dt.Rows[0]["UserType"].ToString();
                txtNewUserID.Text = dt.Rows[0]["UserID"].ToString();
                txtNewUserName.Text = dt.Rows[0]["UserName"].ToString();
                ddlDepartment.SelectedValue = dt.Rows[0]["DeptName"].ToString();
                hidd_imgPath.Value = dt.Rows[0]["profileImg"].ToString();

                DataTable DT_Sub = new DataTable();

                SSQL = "Select * from UserDetails_Det where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' ";
                SSQL = SSQL + " and UserID='" + id + "'";

                DT_Sub = objdata.RptEmployeeMultipleDetails(SSQL);

                ViewState["DataTable"] = DT_Sub;
                Repeater6.DataSource = DT_Sub;
                Repeater6.DataBind();

                btnSave.Text = "Update";
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtNewUserID.Text == "")
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('Please Enter the User ID')", true);
                ErrFlg = true;
            }

            //if (txtDesignation.SelectedItem.Text == "-Select-")
            //{
            //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('Please Select the Designation')", true); ;
            //    ErrFlg = true;
            //}

            if (txtNewUserName.Text == "")
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('Please Enter the User Name')", true);
                ErrFlg = true;
            }
            if (txtNewPassword.Text == "")
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('Please Enter the Password')", true);
                ErrFlg = true;
            }
            if (txtConfirmPassword.Text == "")
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('Please Enter the Confirm Password')", true);
                ErrFlg = true;
            }
            if (ddlUserRole.SelectedItem.Text == "-Select-")
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('Please Choose the User Role')", true);
                ErrFlg = true;
            }
            if (!ErrFlg)
            {
                if (btnSave.Text == "Update")
                {
                    SSQL = "";
                    SSQL = "Delete from UserDetails where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
                    SSQL = SSQL + " and UserID='" + txtNewUserID.Text + "'";
                    objdata.RptEmployeeMultipleDetails(SSQL);

                    SSQL = " Delete From UserDetails_Det Where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' ";
                    SSQL = SSQL + " and UserID='" + txtNewUserID.Text + "'";
                    objdata.RptEmployeeMultipleDetails(SSQL);

                    SSQL = "Delete from Login where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
                    SSQL = SSQL + " and UserId='" + txtNewUserID.Text + "'";
                    objdata.RptEmployeeMultipleDetails(SSQL);
                }
                if (btnSave.Text == "Save")
                {
                    SSQL = "";
                    SSQL = "Select * from UserDetails where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
                    SSQL = SSQL + " and UserID='" + txtNewUserID.Text + "'";
                    DataTable dt = new DataTable();
                    dt = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (dt.Rows.Count > 0)
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('The User ID Already Present')", true);
                        ErrFlg = true;
                        return;
                    }
                }
                if (!ErrFlg)
                {
                    GetIPAndName getIPAndName = new GetIPAndName();
                    string _IP = getIPAndName.GetIP();
                    string _HostName = getIPAndName.GetName();
                    string imgpath = "/assets/images/empty_profile.png";

                    if (hidd_imgPath.Value != imgpath)
                    {
                        imgpath = hidd_imgPath.Value.ToString();
                    }

                    SSQL = "";
                    SSQL = "Insert into UserDetails(Ccode,Lcode,UserID,UserName,Password,UserType,Designation,isActive,profileImg,";
                    SSQL = SSQL + " CreatedOn,Host_IP,Host_Name,DeptName,CreatedBy,Status,DesigCode) Values ";
                    SSQL = SSQL + " ('" + SessionCcode + "','" + SessionLcode + "','" + txtNewUserID.Text + "','" + txtNewUserName.Text + "',";
                    SSQL = SSQL + " '" + UTF8Encryption(txtNewPassword.Text) + "','" + ddlUserRole.SelectedItem.Text + "',";
                    SSQL = SSQL + " 'HR','" + rbtIsActive.SelectedValue + "','" + imgpath + "',";
                    SSQL = SSQL + " '" + Convert.ToDateTime(DateTime.Now).ToString("dd/MM/yyyy hh:mm tt") + "','" + _IP + "',";
                    SSQL = SSQL + " '" + _HostName + "','" + ddlDepartment.SelectedValue + "','" + Session["UserID"] + "','Approved','0')";
                    objdata.RptEmployeeMultipleDetails(SSQL);

                    SSQL = "";
                    SSQL = "Insert into Login(Ccode,Lcode,UserId,Password,isLoggedIN)";
                    SSQL = SSQL + " values('" + SessionCcode + "','" + SessionLcode + "','" + txtNewUserID.Text + "','" + UTF8Encryption(txtNewPassword.Text) + "','false')";
                    objdata.RptEmployeeMultipleDetails(SSQL);

                    DataTable DT_Sub = new DataTable();

                    DT_Sub = (DataTable)ViewState["DataTable"];

                    for (int i = 0; i < DT_Sub.Rows.Count; i++)
                    {
                        SSQL = "Insert Into UserDetails_Det(Ccode,Lcode,UserID,UserName,Type,Name,CreatedOn,Host_IP,Host_Name,Status) ";
                        SSQL = SSQL + " Values( '" + SessionCcode + "','" + SessionLcode + "','" + txtNewUserID.Text + "',";
                        SSQL = SSQL + " '" + txtNewUserName.Text + "','" + DT_Sub.Rows[i]["Type"].ToString() + "',";
                        SSQL = SSQL + " '" + DT_Sub.Rows[i]["Name"].ToString() + "',GetDate(),'" + _IP + "','" + _HostName + "','Add') ";

                        objdata.RptEmployeeMultipleDetails(SSQL);
                    }

                    btnClear_Click(sender, e);

                    Session.Remove("UserIDEdit");
                    Response.Redirect("NewUserMain.aspx");
                }
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        txtNewPassword.Text = "";
        txtConfirmPassword.Text = "";
        txtDesignation.SelectedItem.Text = "-Select-";
        ddlUserRole.ClearSelection();
        //rbtIsActive.ClearSelection();
        rbtIsActive.SelectedValue = "Yes";
        txtNewUserID.Text = "";
        txtNewUserName.Text = "";

        btnSave.Text = "Save";
    }
    protected void btnBack_Click(object sender, EventArgs e)
    {
        Session.Remove("UserIDEdit");
        Response.Redirect("NewUserMain.aspx");
    }
    private static string UTF8Encryption(string password)
    {
        string strmsg = string.Empty;
        byte[] encode = new byte[password.Length];
        encode = Encoding.UTF8.GetBytes(password);
        strmsg = Convert.ToBase64String(encode);
        return strmsg;
    }

    [WebMethod]
    public static string Called(string id)
    {
        BALDataAccess objdata = new BALDataAccess();
        string SSQL = "";
        bool Status = false;
        SSQL = "Select * from UserDetails where UserID='" + id + "'";
        DataTable dt = new DataTable();
        dt = objdata.RptEmployeeMultipleDetails(SSQL);
        if (dt.Rows.Count > 0)
        {
            Status = true;
        }
        string myJsonString = (new JavaScriptSerializer()).Serialize(Status);
        return myJsonString;
    }

    protected void ddlType_SelectedIndexChanged(object sender, EventArgs e)
    {
        Load_Data_Department_and_Location();
    }

    protected void btnGrdDelete_Click(object sender, CommandEventArgs e)
    {
        try
        {
            DataTable dt = new DataTable();
            dt = (DataTable)ViewState["DataTable"];

            for (int i = 1; i <= dt.Rows.Count; i++)
            {
                if (Convert.ToDecimal(i) == Convert.ToDecimal(e.CommandName))
                {
                    dt.Rows.RemoveAt(Convert.ToInt32(e.CommandName) - 1);
                    dt.AcceptChanges();
                }
                Load_OLD_data();
            }
        }
        catch (Exception ex)
        {

        }
    }

    private void Initial_Data_Table()
    {
        DataTable dt = new DataTable();

        dt.Columns.Add(new DataColumn("Type", typeof(string)));
        dt.Columns.Add(new DataColumn("Name", typeof(string)));

        Repeater6.DataSource = dt;
        Repeater6.DataBind();
        ViewState["DataTable"] = Repeater6.DataSource;
    }

    private void Load_OLD_data()
    {
        DataTable dt = new DataTable();
        dt = (DataTable)ViewState["DataTable"];
        Repeater6.DataSource = dt;
        Repeater6.DataBind();
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable DT = new DataTable();
            bool ErrFlag = false;
            DataRow dr = null;

            if (ddlDepartment.SelectedItem.Text == "-Select-")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Select Department and Location Details..');", true);
            }

            if (!ErrFlag)
            {
                DT = (DataTable)ViewState["DataTable"];

                if (ViewState["DataTable"] != null)
                {
                    for (int i = 0; i < DT.Rows.Count; i++)
                    {
                        if (DT.Rows[i]["Name"].ToString().ToUpper() == ddlDepartment.SelectedItem.Text.ToString().ToUpper())
                        {
                            ErrFlag = true;
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('This Department And Location Already Added..');", true);
                        }
                    }

                    if (!ErrFlag)
                    {
                        dr = DT.NewRow();

                        dr["Type"] = ddlType.SelectedValue;
                        dr["Name"] = ddlDepartment.SelectedValue;

                        DT.Rows.Add(dr);

                        ViewState["DataTable"] = DT;
                        Repeater6.DataSource = DT;
                        Repeater6.DataBind();

                        ddlType.SelectedIndex = 0;
                        ddlType_SelectedIndexChanged(sender, e);
                    }
                }
                else
                {
                    dr = DT.NewRow();

                    dr["Type"] = ddlType.SelectedValue;
                    dr["Name"] = ddlDepartment.SelectedValue;

                    DT.Rows.Add(dr);

                    ViewState["DataTable"] = DT;
                    Repeater6.DataSource = DT;
                    Repeater6.DataBind();

                    ddlType.SelectedIndex = 0;
                    ddlType_SelectedIndexChanged(sender, e);

                }
            }
        }
        catch (Exception ex)
        {
        }
    }
}