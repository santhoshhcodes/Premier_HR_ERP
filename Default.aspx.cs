using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Altius.BusinessAccessLayer.BALDataAccess;

public partial class _Default : System.Web.UI.Page
{
    protected System.Resources.ResourceManager rm;
    protected string PayrollRegisterContentMeta, pageTitle;
    System.Globalization.CultureInfo culterInfo = new System.Globalization.CultureInfo("en-GB");
    BALDataAccess objdata = new BALDataAccess();
    string SessionCMS;
    string SessionRights;
    string SessionEpay;
    string SessionLocationName;
    string SSQL = "";
    bool ErrFlg = false;

    protected void Page_Load(object sender, EventArgs e)
    {
        Session.Remove("UserId");
        Session.Remove("RoleCode");
        Session.Remove("Isadmin");
        Session.Remove("Usernmdisplay");
        Session.Remove("Ccode");
        Session.Remove("Lcode");
        Session.Remove("CompanyName");
        Session.Remove("LocationName");
        Session.Remove("ProfileImg");
        Session.Remove("FinYearCode");
        Session.Remove("FinYear");

        if (!IsPostBack)
        {
            Load_Company();
            Load_location();
        }
    }

    private void Load_FinYear()
    {
        DataTable dtempty = new DataTable();
        ddlFinYear.DataSource = dtempty;
        ddlFinYear.DataBind();
        DataTable dt = new DataTable();

        string query = "Select YearCode,FinacialYear from MstFinacialYear where Ccode='" + ddlCompany.SelectedValue + "' And ";
        query = query + " Lcode ='" + ddlLocation.SelectedValue + "' Order by YearCode desc";
        dt = objdata.RptEmployeeMultipleDetails(query);

        ddlFinYear.DataSource = dt;
        ddlFinYear.DataTextField = "FinacialYear";
        ddlFinYear.DataValueField = "YearCode";
        ddlFinYear.DataBind();
    }

    private void Load_Company()
    {
        SSQL = "Select (Ccode+'-'+Name) as Name,* from CompanyMst";
        ddlCompany.DataSource = objdata.RptEmployeeMultipleDetails(SSQL);
        ddlCompany.DataTextField = "Name";
        ddlCompany.DataValueField = "Ccode";
        ddlCompany.DataBind();
    }

    protected void ddlCompany_SelectedIndexChanged(object sender, EventArgs e)
    {
        //if (ddlCompany.SelectedValue != "-Select-")
        //Load_location();
    }

    // Now filters by an explicit company code so it can be reloaded for
    // whichever company the logging-in user actually belongs to.
    private void Load_location(string ccode = null)
    {
        string companyCode = string.IsNullOrEmpty(ccode) ? ddlCompany.SelectedValue : ccode;

        SSQL = "select * from LocationMst where Ccode='" + companyCode + "'";
        ddlLocation.DataSource = objdata.RptEmployeeMultipleDetails(SSQL);
        ddlLocation.DataTextField = "Lcode";
        ddlLocation.DataValueField = "Lcode";
        ddlLocation.DataBind();
        ddlLocation.Items.Insert(0, new ListItem("-Select-", "-Select-"));
    }

    // Sets a DropDownList's SelectedValue only if that value actually exists
    // in its Items collection, avoiding the "SelectedValue is invalid" crash.
    // Returns false (and leaves the dropdown untouched) if the value isn't found.
    private bool TrySetDropDownValue(DropDownList ddl, string value)
    {
        if (ddl.Items.FindByValue(value) != null)
        {
            ddl.SelectedValue = value;
            return true;
        }
        return false;
    }

    protected void btnlogin_Click(object sender, EventArgs e)
    {
        try
        {
            UserRegistrationClass objuser = new UserRegistrationClass();
            string _PassW = UTF8Decryption("UHJlY290QDEyMzQ=");
            string _PassW_PM = UTF8Decryption("VG1zQDEyMzQ=");

            string userId = txtUserID.Text.Trim();
            string password = txtPassword.Text.Trim();

            DataTable DT_L_CHK = new DataTable();
            SSQL = "Select * from Login where Lcode not in ('PRECOT - H') And UserId='" + userId + "' and Password='" + UTF8Encryption(password) + "'";
            DT_L_CHK = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT_L_CHK.Rows.Count != 0)
            {
                ddlLoginType.SelectedValue = "System Admin";

                // Match the dropdown to the user's own company before touching location
                string adminCcode = DT_L_CHK.Rows[0]["Ccode"].ToString().Trim();
                string adminLcode = DT_L_CHK.Rows[0]["Lcode"].ToString().Trim();

                if (!TrySetDropDownValue(ddlCompany, adminCcode))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Window",
                        "alert('Company " + adminCcode + " not found for this login.');", true);
                    ErrFlg = true;
                }
                else
                {
                    Load_location(adminCcode);

                    if (!TrySetDropDownValue(ddlLocation, adminLcode))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Window",
                            "alert('Location " + adminLcode + " not found for company " + adminCcode + ".');", true);
                        ErrFlg = true;
                    }
                    else
                    {
                        ddlLocation_SelectedIndexChanged(sender, e);
                    }
                }
            }
            else
            {
                SSQL = "Select FirstName,EmpNo,DeptName,Designation,Password_Status,CatName,LocCode,CompCode ";
                SSQL = SSQL + " From Employee_Mst where Empno='" + userId + "' and New_Password='" + password + "' ";
                SSQL = SSQL + " And isActive='yes'";

                DT_L_CHK = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_L_CHK.Rows.Count != 0)
                {
                    ddlLoginType.SelectedValue = "STAFF";

                    string staffCcode = DT_L_CHK.Rows[0]["CompCode"].ToString().Trim();
                    string staffLcode = DT_L_CHK.Rows[0]["LocCode"].ToString().Trim();

                    if (!TrySetDropDownValue(ddlCompany, staffCcode))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Window",
                            "alert('Company " + staffCcode + " not found for this login.');", true);
                        ErrFlg = true;
                    }
                    else
                    {
                        Load_location(staffCcode);

                        if (!TrySetDropDownValue(ddlLocation, staffLcode))
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window",
                                "alert('Location " + staffLcode + " not found for company " + staffCcode + ".');", true);
                            ErrFlg = true;
                        }
                        else
                        {
                            ddlLocation_SelectedIndexChanged(sender, e);
                        }
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Check the username and password...');", true);
                    ErrFlg = true;
                }
            }

            if (!ErrFlg)
            {
                string _EncryptPassword = UTF8Encryption(password);
                string _Password = UTF8Decryption("YWRtaW4=");

                if (ddlLoginType.SelectedValue == "System Admin")
                {
                    SSQL = "Select * from Login where Ccode='" + ddlCompany.SelectedValue + "' and Lcode='" + ddlLocation.SelectedValue + "'";
                    SSQL = SSQL + " and  UserId='" + userId + "' and Password='" + UTF8Encryption(password) + "'";
                    DataTable login_dt = new DataTable();
                    login_dt = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (login_dt.Rows.Count > 0)
                    {
                        bool _isLoggedIN = false;
                        _isLoggedIN = Convert.ToBoolean(login_dt.Rows[0]["isLoggedIN"]);

                        SSQL = " Select * from UserDetails where UserID='" + userId + "' and  Ccode='" + ddlCompany.SelectedValue + "' ";
                        SSQL = SSQL + " and LCode='" + ddlLocation.SelectedValue + "' and Status='Approved'";

                        DataTable User_dt = new DataTable();
                        User_dt = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (User_dt.Rows.Count > 0)
                        {
                            SSQL = "select * from CompanyMst where Ccode='" + ddlCompany.SelectedValue + "'";
                            DataTable Ccode_Dt = new DataTable();
                            Ccode_Dt = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (Ccode_Dt.Rows.Count > 0)
                            {
                                SSQL = "Select * from LocationMst where Ccode='" + ddlCompany.SelectedValue + "' and Lcode='" + ddlLocation.SelectedValue + "'";
                                DataTable Lcode_Dt = new DataTable();
                                Lcode_Dt = objdata.RptEmployeeMultipleDetails(SSQL);

                                if (Lcode_Dt.Rows.Count > 0)
                                {
                                    Session["Ccode"] = Ccode_Dt.Rows[0]["Ccode"].ToString();
                                    Session["Lcode"] = Lcode_Dt.Rows[0]["Lcode"].ToString();
                                    Session["CompanyName"] = Ccode_Dt.Rows[0]["Name"].ToString();
                                    Session["LocationName"] = Lcode_Dt.Rows[0]["LocName"].ToString();
                                    Session["Short_Lcode"] = Lcode_Dt.Rows[0]["Loc_Short"].ToString();
                                    Session["UserId"] = userId;
                                    Session["CatName"] = "Manager";
                                    Session["RoleCode"] = User_dt.Rows[0]["UserType"].ToString();
                                    Session["Isadmin"] = User_dt.Rows[0]["UserType"].ToString();
                                    Session["Usernmdisplay"] = User_dt.Rows[0]["UserName"].ToString();
                                    Session["UserDesignation"] = User_dt.Rows[0]["Designation"].ToString();
                                    Session["ProfileImg"] = User_dt.Rows[0]["profileImg"].ToString();

                                    DataTable DT_Det = new DataTable();

                                    SSQL = "Select B.Name[DeptName] from UserDetails A ";
                                    SSQL = SSQL + " Inner join UserDetails_Det B on B.UserName=A.UserName and B.Ccode=A.Ccode and B.LCode=A.Lcode ";
                                    SSQL = SSQL + " Where A.UserID='" + userId + "' and  A.Ccode='" + ddlCompany.SelectedValue + "' ";
                                    SSQL = SSQL + " And A.LCode='" + ddlLocation.SelectedValue + "' And B.Type='Department' ";
                                    SSQL = SSQL + " And A.Status='Approved'";

                                    DT_Det = objdata.RptEmployeeMultipleDetails(SSQL);

                                    string DeptName = "";
                                    Session["DeptName"] = "";

                                    if (DT_Det.Rows.Count > 0)
                                    {
                                        for (int i = 0; i < DT_Det.Rows.Count; i++)
                                        {
                                            DeptName = DeptName == "" ? DT_Det.Rows[i]["DeptName"].ToString()
                                                                       : DeptName + "," + DT_Det.Rows[i]["DeptName"].ToString();
                                        }
                                        Session["DeptName"] = DeptName;
                                    }

                                    // Update the login flag BEFORE redirecting -
                                    // code after Response.Redirect() never runs.
                                    SSQL = "update Login set isLoggedIN='TRUE' where Ccode='" + ddlCompany.SelectedValue + "' and ";
                                    SSQL = SSQL + " Lcode ='" + ddlLocation.SelectedValue + "' and UserID='" + userId + "'";
                                    objdata.RptEmployeeMultipleDetails(SSQL);

                                    Response.Redirect("MainDashboard.aspx");
                                }
                            }
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('The User is not Approved');", true);
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('The User ID or Password is Incorrect');", true);
                    }
                }

                if (ddlLoginType.SelectedValue == "STAFF")
                {
                    Session["UserId"] = userId;
                    objuser.UserCode = userId;
                    objuser.Password = UTF8Encryption(password);
                    string pwd = UTF8Decryption("YWRtaW4=");
                    objuser.Ccode = ddlCompany.SelectedValue;
                    objuser.Lcode = ddlLocation.SelectedValue;

                    DataTable DT_S = new DataTable();
                    SSQL = "Select Loc_Short from LocationMst Where Lcode='" + objuser.Lcode + "' ";
                    DT_S = objdata.RptEmployeeMultipleDetails(SSQL);

                    SSQL = "Select FirstName,EmpNo,DeptName,Designation,Password_Status,CatName from Employee_Mst where CompCode='" + objuser.Ccode + "' And LocCode='" + objuser.Lcode + "'";
                    SSQL = SSQL + " and Empno='" + userId + "' and New_Password='" + password + "' and isActive='Yes' and CatName in ('STAFF','Manager','Officer','Director')";
                    DataTable dt_emp = new DataTable();
                    dt_emp = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (dt_emp.Rows.Count > 0)
                    {
                        if (dt_emp.Rows[0]["Password_Status"].ToString() == "1")
                        {
                            Session["RoleCode"] = "Emp";
                            Session["Isadmin"] = "Emp";
                            Session["Usernmdisplay"] = dt_emp.Rows[0]["Firstname"].ToString();
                            Session["EmpCode"] = dt_emp.Rows[0]["EmpNo"].ToString();
                            Session["EmpDept"] = dt_emp.Rows[0]["DeptName"].ToString();
                            Session["EmpDesig"] = dt_emp.Rows[0]["Designation"].ToString();
                            Session["UserDesignation"] = dt_emp.Rows[0]["Designation"].ToString();
                            Session["CatName"] = dt_emp.Rows[0]["CatName"].ToString();
                            Session["Ccode"] = objuser.Ccode;
                            Session["Lcode"] = objuser.Lcode;
                            Session["Short_Lcode"] = DT_S.Rows.Count > 0 ? DT_S.Rows[0]["Loc_Short"].ToString() : "";
                            Session["UserType"] = ddlLoginType.SelectedValue;
                            Session["ProfileImg"] = "";

                            Response.Redirect("/HR_Emp_Dashboard/Single_Emp_Dashboard.aspx");
                        }
                        else if (dt_emp.Rows[0]["Password_Status"].ToString() == "" || dt_emp.Rows[0]["Password_Status"].ToString() == "0")
                        {
                            lblpassword.Visible = true;
                            divUser.Visible = false;
                            divPass.Visible = false;
                            divconpass.Visible = true;
                            divnewPass.Visible = true;
                            btnlogin.Visible = false;
                            btnPasslogin.Visible = true;
                            btnlogin.Text = "Change Password";
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('User Name and password Incorrect ');", true);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex.ToString());
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window",
                "alert('" + ex.Message.Replace("'", "") + "');", true);
        }
    }

    protected void btnPasslogin_Click(object sender, EventArgs e)
    {
        UserRegistrationClass objuser = new UserRegistrationClass();
        bool ErrFlag = false;
        DataTable DT = new DataTable();
        Session["UserId"] = txtUserID.Text.Trim();
        objuser.UserCode = txtUserID.Text.Trim();
        objuser.Password = UTF8Encryption(txtPassword.Text.Trim());
        objuser.Ccode = ddlCompany.SelectedValue;
        objuser.Lcode = ddlLocation.SelectedValue;

        if (txtnewPassword.Text.ToString() == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Enter the New Paswword...');", true);
        }

        if (txtconfromPassword.Text.ToString() == "")
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Enter the Conform Paswword...');", true);
        }

        if (txtnewPassword.Text.ToString() != txtconfromPassword.Text.ToString())
        {
            ErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('New Password And Conform Password not Matched...');", true);
        }

        if (btnlogin.Text == "Change Password")
        {
            if (!ErrFlag)
            {
                SSQL = "Select * from Employee_Mst where MachineID='" + txtUserID.Text + "' and CompCode='" + objuser.Ccode + "' and LocCode='" + objuser.Lcode + "'";
                DT = objdata.RptEmployeeMultipleDetails(SSQL);
                if (DT.Rows.Count != 0)
                {
                    SSQL = "Update Employee_Mst set Password_Status='1',New_Password='" + txtconfromPassword.Text + "' where MachineID='" + txtUserID.Text + "' and CompCode='" + objuser.Ccode + "' and LocCode='" + objuser.Lcode + "'";
                    objdata.RptEmployeeMultipleDetails(SSQL);

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Password Changes updated...');", true);

                    lblpassword.Visible = false;
                    divUser.Visible = true;
                    divPass.Visible = true;
                    divconpass.Visible = false;
                    divnewPass.Visible = false;
                    btnlogin.Visible = true;
                    btnPasslogin.Visible = false;
                    btnlogin.Text = "Login";
                }
            }
        }
    }

    private static string UTF8Encryption(string password)
    {
        string strmsg = string.Empty;
        byte[] encode = Encoding.UTF8.GetBytes(password);
        strmsg = Convert.ToBase64String(encode);
        return strmsg;
    }

    private static string UTF8Decryption(string encryptpwd)
    {
        string decryptpwd = string.Empty;
        UTF8Encoding encodepwd = new UTF8Encoding();
        Decoder Decode = encodepwd.GetDecoder();
        byte[] todecode_byte = Convert.FromBase64String(encryptpwd);
        int charCount = Decode.GetCharCount(todecode_byte, 0, todecode_byte.Length);
        char[] decoded_char = new char[charCount];
        Decode.GetChars(todecode_byte, 0, todecode_byte.Length, decoded_char, 0);
        decryptpwd = new String(decoded_char);
        return decryptpwd;
    }

    protected void ddlLocation_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataTable dtempty = new DataTable();
        ddlFinYear.DataSource = dtempty;
        ddlFinYear.DataBind();
        DataTable dt = new DataTable();

        string query = "Select YearCode,FinacialYear from MstFinacialYear where Ccode='" + ddlCompany.SelectedValue + "' And ";
        query = query + " Lcode ='" + ddlLocation.SelectedValue + "' Order by YearCode desc";

        dt = objdata.RptEmployeeMultipleDetails(query);

        ddlFinYear.DataSource = dt;
        ddlFinYear.DataTextField = "FinacialYear";
        ddlFinYear.DataValueField = "YearCode";
        ddlFinYear.DataBind();
    }
}