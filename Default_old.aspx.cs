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

            //ddlLocation.SelectedItem.Text = "UNIT I";
            //ddlLocation.SelectedValue = "UNIT I";

            Load_FinYear();

            //ddlFinYear.SelectedValue = "1";
            //ddlFinYear.SelectedItem.Text = "2020_2021";
        }
    }

    private void Load_FinYear()
    {
        DataTable dtempty = new DataTable();
        ddlFinYear.DataSource = dtempty;
        ddlFinYear.DataBind();
        DataTable dt = new DataTable();

        string query = "";
        query = "Select YearCode,FinacialYear from MstFinacialYear where Ccode='" + ddlCompany.SelectedValue + "' And ";
        query = query + " Lcode ='" + ddlLocation.SelectedValue + "' Order by YearCode desc";
        dt = objdata.RptEmployeeMultipleDetails(query);

        ddlFinYear.DataSource = dt;
        ddlFinYear.DataTextField = "FinacialYear";
        ddlFinYear.DataValueField = "YearCode";
        ddlFinYear.DataBind();
    }

    private void Load_Company()
    {
        SSQL = "";
        SSQL = "Select (Ccode+'-'+Name) as Name,* from CompanyMst";
        ddlCompany.DataSource = objdata.RptEmployeeMultipleDetails(SSQL);
        ddlCompany.DataTextField = "Name";
        ddlCompany.DataValueField = "Ccode";
        ddlCompany.DataBind();
        //ddlCompany.Items.Insert(0, new ListItem("-Select-", "-Select-", true));
    }

    protected void ddlCompany_SelectedIndexChanged(object sender, EventArgs e)
    {
        //if (ddlCompany.SelectedValue != "-Select-")
        //Load_location();
    }

    private void Load_location()
    {
        SSQL = "";
        SSQL = "select * from LocationMst where Ccode='" + ddlCompany.SelectedValue + "'";
        ddlLocation.DataSource = objdata.RptEmployeeMultipleDetails(SSQL);
        ddlLocation.DataTextField = "Lcode";
        ddlLocation.DataValueField = "Lcode";
        ddlLocation.DataBind();
        ddlLocation.Items.Insert(0, new ListItem("-Select-", "-Select-"));
    }

    protected void btnlogin_Click(object sender, EventArgs e)
    {
        try
        {
            UserRegistrationClass objuser = new UserRegistrationClass();
            if (ddlCompany.SelectedValue == "-Select-")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Enter the Company ');", true);
                ErrFlg = true;
            }
            if (ddlLocation.SelectedValue == "-Select-")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Enter the Unit ');", true);
                ErrFlg = true;
            }
            if (!ErrFlg)
            {
                string _EncryptPassword = UTF8Encryption(txtPassword.Text);


                string _Password = UTF8Decryption("YWRtaW4yMDIw");

                if (ddlLoginType.SelectedValue == "System Admin")
                {
                    SSQL = "";
                    SSQL = "Select * from Login where Ccode='" + ddlCompany.SelectedValue + "' and Lcode='" + ddlLocation.SelectedValue + "'";
                    SSQL = SSQL + " and  UserId='" + txtUserID.Text + "' and Password='" + UTF8Encryption(txtPassword.Text) + "'";
                    DataTable login_dt = new DataTable();
                    login_dt = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (login_dt.Rows.Count > 0)
                    {
                        bool _isLoggedIN = false;
                        _isLoggedIN = Convert.ToBoolean(login_dt.Rows[0]["isLoggedIN"]);

                        SSQL = "";
                        SSQL = "select * from UserDetails where UserID='" + txtUserID.Text + "' and  Ccode='" + ddlCompany.SelectedValue + "' and LCode='" + ddlLocation.SelectedValue + "' ";
                        SSQL = SSQL + " and Status='Approved'";
                        DataTable User_dt = new DataTable();
                        User_dt = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (User_dt.Rows.Count > 0)
                        {
                            SSQL = "";
                            SSQL = "select * from CompanyMst where Ccode='" + ddlCompany.SelectedValue + "'";
                            DataTable Ccode_Dt = new DataTable();
                            Ccode_Dt = objdata.RptEmployeeMultipleDetails(SSQL);
                            if (Ccode_Dt.Rows.Count > 0)
                            {
                                SSQL = "";
                                SSQL = "Select * from LocationMst where Ccode='" + ddlCompany.SelectedValue + "' and Lcode='" + ddlLocation.SelectedValue + "'";
                                DataTable Lcode_Dt = new DataTable();
                                Lcode_Dt = objdata.RptEmployeeMultipleDetails(SSQL);
                                if (Lcode_Dt.Rows.Count > 0)
                                {
                                    Session["Ccode"] = Ccode_Dt.Rows[0]["Ccode"].ToString();
                                    Session["Lcode"] = Lcode_Dt.Rows[0]["Lcode"].ToString();
                                    Session["CompanyName"] = Ccode_Dt.Rows[0]["Name"].ToString();
                                    Session["LocationName"] = Lcode_Dt.Rows[0]["LocName"].ToString();
                                    Session["UserId"] = txtUserID.Text;
                                    Session["CatName"] = "Manager";
                                    Session["RoleCode"] = User_dt.Rows[0]["UserType"].ToString();
                                    Session["Isadmin"] = User_dt.Rows[0]["UserType"].ToString();
                                    Session["Usernmdisplay"] = User_dt.Rows[0]["UserName"].ToString();
                                    Session["UserDesignation"] = User_dt.Rows[0]["Designation"].ToString();
                                    Session["ProfileImg"] = User_dt.Rows[0]["profileImg"].ToString();

                                    //Session["FinYearCode"] = ddlFinYear.SelectedValue;
                                    //Session["FinYear"] = ddlFinYear.SelectedItem.Text.ToString();


                                    Response.Redirect("MainDashboard.aspx");

                                    SSQL = "";

                                    SSQL = "update Login set isLoggedIN='TRUE' where Ccode='" + ddlCompany.SelectedValue + "' and ";
                                    SSQL = SSQL + " Lcode ='" + ddlLocation.SelectedValue + "' and UserID='" + txtUserID.Text + "'";

                                    objdata.RptEmployeeMultipleDetails(SSQL);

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
                    Session["UserId"] = txtUserID.Text.Trim();
                    objuser.UserCode = txtUserID.Text.Trim();
                    objuser.Password = UTF8Encryption(txtPassword.Text.Trim());
                    //string pwd = UTF8Decryption("YWRtaW4=");
                    objuser.Ccode = ddlCompany.SelectedValue;
                    objuser.Lcode = ddlLocation.SelectedValue;

                    SSQL = "";
                    SSQL = "Select FirstName,EmpNo,DeptName,Designation,Password_Status,CatName from Employee_Mst where CompCode='" + objuser.Ccode + "' And LocCode='" + objuser.Lcode + "'";
                    SSQL = SSQL + " and Empno='" + txtUserID.Text + "' and New_Password='" + txtPassword.Text + "' and isActive='yes'";
                    DataTable dt_emp = new DataTable();
                    dt_emp = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (dt_emp.Rows.Count > 0)
                    {
                        if (dt_emp.Rows[0]["Password_Status"].ToString() == "1")
                        {
                            //if (Session["Isadmin"].ToString() == "1")
                            //{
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
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Please give the correct input');", true);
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
        //string pwd = UTF8Decryption("YWRtaW4=");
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

                    //SSQL = "Update Login set Password='" + UTF8Encryption(txtNew_Password.Text) + "' where UserID='" + SessionUserID + "' And Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
                    //objdata.RptEmployeeMultipleDetails(SSQL);

                    //lblpassword.Text = "Password Changed Successfully";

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
        byte[] encode = new byte[password.Length];
        encode = Encoding.UTF8.GetBytes(password);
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

        string query = "";
        query = "Select YearCode,FinacialYear from MstFinacialYear where Ccode='" + ddlCompany.SelectedValue + "' And ";
        query = query + " Lcode ='" + ddlLocation.SelectedValue + "' Order by YearCode desc";

        dt = objdata.RptEmployeeMultipleDetails(query);

        ddlFinYear.DataSource = dt;
        ddlFinYear.DataTextField = "FinacialYear";
        ddlFinYear.DataValueField = "YearCode";
        ddlFinYear.DataBind();
    }

    private void Sample_Check()
    {
        ////Summary Details

        ////Total Present

        //DataTable DT_P = new DataTable();


        //if (dt.Rows[i]["Category"].ToString().ToUpper() == "STAFF" || dt.Rows[i]["Category"].ToString().ToUpper() == "A1")
        //{

        //    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
        //    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
        //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
        //    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'  ";
        //    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
        //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
        //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

        //    DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

        //    if (DT_P.Rows.Count > 0)
        //    {
        //        AutoDTable.Rows[DT_Row]["P"] = DT_P.Rows[0]["Present"].ToString();
        //    }
        //    else
        //    {
        //        AutoDTable.Rows[DT_Row]["P"] = "0.00";
        //    }

        //    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
        //    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
        //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
        //    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' and A.Present<>1  ";
        //    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
        //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
        //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

        //    DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

        //    if (DT_P.Rows.Count > 0)
        //    {
        //        AutoDTable.Rows[DT_Row]["HD_RD"] = DT_P.Rows[0]["Present"].ToString();
        //    }
        //    else
        //    {
        //        AutoDTable.Rows[DT_Row]["HD_RD"] = "0.00";
        //    }
        //}
        //else
        //{
        //    string FD_P = "0";
        //    string HD_P = "0";

        //    //Full Day Present   

        //    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
        //    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
        //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
        //    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
        //    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
        //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
        //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

        //    DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

        //    if (DT_P.Rows.Count > 0)
        //    {
        //        FD_P = DT_P.Rows[0]["Present"].ToString();
        //    }

        //    //Half Day Present   

        //    SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
        //    SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),0)[Present],";
        //    SSQL = SSQL + " isnull(LEFT(Days, CHARINDEX('.', Days)-1),0) [RD_Day] From (";

        //    SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
        //    SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
        //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
        //    SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
        //    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
        //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
        //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

        //    DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

        //    if (DT_P.Rows.Count > 0)
        //    {
        //        HD_P = DT_P.Rows[0]["Present"].ToString();
        //    }


        //    AutoDTable.Rows[DT_Row]["P"] = (Convert.ToDecimal(FD_P) + Convert.ToDecimal(HD_P)).ToString();
        //    AutoDTable.Rows[DT_Row]["HD_RD"] = DT_P.Rows[0]["RD_Day"].ToString();
        //}

        ////Total Weekly off Present Day

        //DataTable DT_WP = new DataTable();

        //if (dt.Rows[i]["Category"].ToString().ToUpper() == "STAFF" || dt.Rows[i]["Category"].ToString().ToUpper() == "A1")
        //{

        //    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
        //    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
        //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
        //    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
        //    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
        //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
        //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

        //    DT_WP = objdata.RptEmployeeMultipleDetails(SSQL);

        //    if (DT_WP.Rows.Count > 0)
        //    {
        //        AutoDTable.Rows[DT_Row]["WP"] = DT_WP.Rows[0]["Present"].ToString();
        //    }
        //    else
        //    {
        //        AutoDTable.Rows[DT_Row]["WP"] = "0.00";
        //    }
        //}
        //else
        //{
        //    string FD_WP = "0";
        //    string HD_WP = "0";

        //    //Full Day Present   

        //    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
        //    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
        //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
        //    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
        //    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
        //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
        //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

        //    DT_WP = objdata.RptEmployeeMultipleDetails(SSQL);

        //    if (DT_WP.Rows.Count > 0)
        //    {
        //        FD_WP = DT_WP.Rows[0]["Present"].ToString();
        //    }

        //    //Half Day Present   

        //    SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
        //    SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),0)[Present] From (";
        //    SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
        //    SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
        //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
        //    SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
        //    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
        //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
        //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

        //    DT_WP = objdata.RptEmployeeMultipleDetails(SSQL);

        //    if (DT_WP.Rows.Count > 0)
        //    {
        //        HD_WP = DT_WP.Rows[0]["Present"].ToString();
        //    }


        //    AutoDTable.Rows[DT_Row]["WP"] = (Convert.ToDecimal(FD_WP) + Convert.ToDecimal(HD_WP)).ToString();
        //}

        ////Total First Shift Days

        //DataTable DT_FS = new DataTable();

        //if (dt.Rows[i]["Category"].ToString().ToUpper() == "STAFF" || dt.Rows[i]["Category"].ToString().ToUpper() == "A1")
        //{
        //    SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
        //    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
        //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
        //    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' And A.Shift in ('GENERAL','SHIFT1','SHIFT4','No Shift') ";
        //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
        //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

        //    DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

        //    if (DT_FS.Rows.Count > 0)
        //    {
        //        AutoDTable.Rows[DT_Row]["FS"] = DT_FS.Rows[0]["Present"].ToString();
        //    }
        //    else
        //    {
        //        AutoDTable.Rows[DT_Row]["FS"] = "0.00";
        //    }
        //}
        //else
        //{
        //    string FD_FS = "0";
        //    string HD_FS = "0";

        //    //Full Day Present
        //    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
        //    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
        //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
        //    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
        //    SSQL = SSQL + " And A.Shift in('GENERAL','SHIFT1','SHIFT4','No Shift') ";
        //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
        //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

        //    DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

        //    if (DT_FS.Rows.Count > 0)
        //    {
        //        FD_FS = DT_FS.Rows[0]["Present"].ToString();
        //    }

        //    //Half Day Present   

        //    SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
        //    SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),'0.00')[Present] From (";
        //    SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
        //    SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
        //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
        //    SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
        //    SSQL = SSQL + " And A.Shift in('GENERAL','SHIFT1','SHIFT4','No Shift') ";
        //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
        //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

        //    DT_FS = objdata.RptEmployeeMultipleDetails(SSQL);

        //    if (DT_FS.Rows.Count > 0)
        //    {
        //        HD_FS = DT_FS.Rows[0]["Present"].ToString();
        //    }


        //    AutoDTable.Rows[DT_Row]["FS"] = (Convert.ToDecimal(FD_FS) + Convert.ToDecimal(HD_FS)).ToString();
        //}

        ////Total Second Shift Days

        //DataTable DT_SS = new DataTable();

        //if (dt.Rows[i]["Category"].ToString().ToUpper() == "STAFF" || dt.Rows[i]["Category"].ToString().ToUpper() == "A1")
        //{
        //    SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
        //    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
        //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
        //    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' And A.Shift='SHIFT2' ";
        //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
        //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

        //    DT_SS = objdata.RptEmployeeMultipleDetails(SSQL);

        //    if (DT_SS.Rows.Count > 0)
        //    {
        //        AutoDTable.Rows[DT_Row]["SS"] = DT_SS.Rows[0]["Present"].ToString();
        //    }
        //    else
        //    {
        //        AutoDTable.Rows[DT_Row]["SS"] = "0.00";
        //    }
        //}
        //else
        //{
        //    string FD_SS = "0";
        //    string HD_SS = "0";

        //    //Full Day Present   

        //    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
        //    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
        //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
        //    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' and A.Shift='SHIFT2' ";
        //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
        //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

        //    DT_SS = objdata.RptEmployeeMultipleDetails(SSQL);

        //    if (DT_SS.Rows.Count > 0)
        //    {
        //        FD_SS = DT_SS.Rows[0]["Present"].ToString();
        //    }

        //    //Half Day Present   

        //    SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
        //    SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),'0.00') [Present] From (";
        //    SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
        //    SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
        //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
        //    SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' and A.Shift='SHIFT2' ";
        //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
        //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

        //    DT_SS = objdata.RptEmployeeMultipleDetails(SSQL);

        //    if (DT_SS.Rows.Count > 0)
        //    {
        //        HD_SS = DT_SS.Rows[0]["Present"].ToString();
        //    }

        //    AutoDTable.Rows[DT_Row]["SS"] = (Convert.ToDecimal(FD_SS) + Convert.ToDecimal(HD_SS)).ToString();
        //}


        ////Total Third Shift Days

        //DataTable DT_TS = new DataTable();

        //if (dt.Rows[i]["Category"].ToString().ToUpper() == "STAFF" || dt.Rows[i]["Category"].ToString().ToUpper() == "A1")
        //{
        //    SSQL = " Select isnull(Sum(Present),0)[Present] from LogTime_Days A ";
        //    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
        //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
        //    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' And A.Shift in ('SHIFT3','SHIFT5') ";
        //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
        //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

        //    DT_TS = objdata.RptEmployeeMultipleDetails(SSQL);

        //    if (DT_TS.Rows.Count > 0)
        //    {
        //        AutoDTable.Rows[DT_Row]["TS"] = DT_TS.Rows[0]["Present"].ToString();
        //    }
        //    else
        //    {
        //        AutoDTable.Rows[DT_Row]["TS"] = "0.00";
        //    }
        //}
        //else
        //{
        //    string FD_TS = "0";
        //    string HD_TS = "0";

        //    //Full Day Present   

        //    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
        //    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
        //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
        //    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
        //    SSQL = SSQL + " And A.Shift in('SHIFT3','SHIFT5') ";
        //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
        //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

        //    DT_TS = objdata.RptEmployeeMultipleDetails(SSQL);

        //    if (DT_TS.Rows.Count > 0)
        //    {
        //        FD_TS = DT_TS.Rows[0]["Present"].ToString();
        //    }

        //    //Half Day Present   

        //    SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
        //    SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),'0.00')[Present] From (";
        //    SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
        //    SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
        //    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
        //    SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
        //    SSQL = SSQL + " And A.Shift in('SHIFT3','SHIFT5') ";
        //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
        //    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

        //    DT_TS = objdata.RptEmployeeMultipleDetails(SSQL);

        //    if (DT_TS.Rows.Count > 0)
        //    {
        //        HD_TS = DT_TS.Rows[0]["Present"].ToString();
        //    }

        //    AutoDTable.Rows[DT_Row]["TS"] = (Convert.ToDecimal(FD_TS) + Convert.ToDecimal(HD_TS)).ToString();
        //}


        ////Total OnDuty----------------------------------------------------------------------------------------------------------

        //DataTable DT_OD = new DataTable();

        //string FD_OD = "0";
        //string HD_OD = "0";

        //SSQL = " Select isnull(Sum(Cast(Days as Decimal(18,2))),'0.00')[OD_Days] from OnDuty_Mst A ";
        //SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.TokenNo and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
        //SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3'  ";
        //SSQL = SSQL + " And A.TokenNo='" + dt.Rows[i]["ExistingCode"].ToString() + "' And (WorkType='OnDuty' or WorkType='ON Duty') and Days<>'0' ";
        //SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
        //SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
        //SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
        //SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

        //DT_OD = objdata.RptEmployeeMultipleDetails(SSQL);

        //if (DT_OD.Rows.Count > 0)
        //{
        //    FD_OD = DT_OD.Rows[0]["OD_Days"].ToString();
        //}

        //SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), Cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8 ";
        //SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),'0.00')[Present] From (";
        //SSQL = SSQL + " Select Sum(cast(A.Total_Hrs as decimal(18,2))) Hrs, cast((Sum(cast(A.Total_Hrs as decimal(18,2)))/8) as decimal(18,2)) as Days ";
        //SSQL = SSQL + " From OnDuty_Mst A Inner join Employee_Mst B on B.ExistingCode=A.TokenNo and B.CompCode=A.CompCode And B.LocCode=A.LocCode";
        //SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3' ";
        //SSQL = SSQL + " And A.TokenNo='" + dt.Rows[i]["ExistingCode"].ToString() + "' And (WorkType='OnDuty' or WorkType='ON Duty') and Days='0' ";
        //SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
        //SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
        //SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
        //SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ) as p";

        //DT_OD = objdata.RptEmployeeMultipleDetails(SSQL);

        //if (DT_OD.Rows.Count > 0)
        //{
        //    HD_OD = DT_OD.Rows[0]["Present"].ToString();
        //}

        //AutoDTable.Rows[DT_Row]["OD"] = (Convert.ToDecimal(FD_OD) + Convert.ToDecimal(HD_OD)).ToString();

        ////----------------------------------------------------------------------------------------------------------


        ////All Leave Types

        //DataTable DT_LV = new DataTable();

        //AutoDTable.Rows[DT_Row]["CO"] = "0.00";
        //AutoDTable.Rows[DT_Row]["CL"] = "0.00";
        //AutoDTable.Rows[DT_Row]["EL"] = "0.00";
        //AutoDTable.Rows[DT_Row]["ESL"] = "0.00";
        //AutoDTable.Rows[DT_Row]["LOP"] = "0.00";
        //AutoDTable.Rows[DT_Row]["PL"] = "0.00";
        //AutoDTable.Rows[DT_Row]["LTA"] = "0.00";
        //AutoDTable.Rows[DT_Row]["ALW"] = "0.00";
        //AutoDTable.Rows[DT_Row]["NW"] = "0.00";

        //SSQL = " Select LOP,Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
        //SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3' ";
        //SSQL = SSQL + " And EmpNo='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
        //SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
        //SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
        //SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
        //SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
        //SSQL = SSQL + " Group by LOP ";

        //DT_LV = objdata.RptEmployeeMultipleDetails(SSQL);

        //if (DT_LV.Rows.Count > 0)
        //{
        //    for (int l = 0; l < DT_LV.Rows.Count; l++)
        //    {
        //        if (DT_LV.Rows[l]["LOP"].ToString() == "CO")
        //        {
        //            AutoDTable.Rows[DT_Row]["CO"] = DT_LV.Rows[l]["LeaveDays"].ToString();
        //        }
        //        else if (DT_LV.Rows[l]["LOP"].ToString() == "CL")
        //        {
        //            AutoDTable.Rows[DT_Row]["CL"] = DT_LV.Rows[l]["LeaveDays"].ToString();
        //        }
        //        else if (DT_LV.Rows[l]["LOP"].ToString() == "EL")
        //        {
        //            AutoDTable.Rows[DT_Row]["EL"] = DT_LV.Rows[l]["LeaveDays"].ToString();
        //        }
        //        else if (DT_LV.Rows[l]["LOP"].ToString() == "ESL")
        //        {
        //            AutoDTable.Rows[DT_Row]["ESL"] = DT_LV.Rows[l]["LeaveDays"].ToString();
        //        }
        //        else if (DT_LV.Rows[l]["LOP"].ToString() == "LOP")
        //        {
        //            AutoDTable.Rows[DT_Row]["LOP"] = DT_LV.Rows[l]["LeaveDays"].ToString();
        //        }
        //        else if (DT_LV.Rows[l]["LOP"].ToString() == "PL")
        //        {
        //            AutoDTable.Rows[DT_Row]["PL"] = DT_LV.Rows[l]["LeaveDays"].ToString();
        //        }
        //        else if (DT_LV.Rows[l]["LOP"].ToString() == "LTA")
        //        {
        //            AutoDTable.Rows[DT_Row]["LTA"] = DT_LV.Rows[l]["LeaveDays"].ToString();
        //        }
        //        else if (DT_LV.Rows[l]["LOP"].ToString() == "ALW")
        //        {
        //            AutoDTable.Rows[DT_Row]["ALW"] = DT_LV.Rows[l]["LeaveDays"].ToString();
        //        }
        //        else if (DT_LV.Rows[l]["LOP"].ToString() == "NW")
        //        {
        //            AutoDTable.Rows[DT_Row]["NW"] = DT_LV.Rows[l]["LeaveDays"].ToString();
        //        }
        //    }
        //}


        ////Total Absent-----------------------------------------------------

        //DataTable DT_A = new DataTable();
        //DateTime Date1_A = Convert.ToDateTime(FromDate);
        //DateTime Date2_A = Convert.ToDateTime(ToDate);

        //int daycount_A = (int)((Date2_A - Date1_A).TotalDays);
        //int daysAdded_A = daycount_A + 1;

        //string Final_Total_Days = "0";
        //string Final_Absent_Days = "0";
        //string Total_Leave_And_OD_Days = "0";
        //string Total_Present_Days = AutoDTable.Rows[DT_Row]["P"].ToString();
        //Final_Total_Days = daysAdded_A.ToString();

        //SSQL = " Select Sum(isnull(P.OD_Days,0)) as OD_Days,Sum(isnull(P.WeekOff,0)) as [WeekOff],Sum(isnull(P.LeaveDays,0)) as [LeaveDays] From (";

        //SSQL = SSQL + " Select isnull(Sum(Cast(Days as Decimal(18,2))),'0.00')[OD_Days],0[WeekOff],0[LeaveDays] from OnDuty_Mst A ";
        //SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.TokenNo and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
        //SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3'  ";
        //SSQL = SSQL + " And A.TokenNo='" + dt.Rows[i]["ExistingCode"].ToString() + "' And (WorkType='OnDuty' or WorkType='ON Duty') and Days<>'0' ";
        //SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
        //SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
        //SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
        //SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

        //SSQL = SSQL + " UNION ALL";

        //SSQL = SSQL + " Select 0 [OD_Days],isnull(Count(*),0)[WeekOff],0[LeaveDays] from LogTime_Days A ";
        //SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode";
        //SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
        //SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' ";
        //SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
        //SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
        //SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)";

        //SSQL = SSQL + " UNION ALL ";

        //SSQL = SSQL + " Select 0 [OD_Days],0[WeekOff],Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst ";
        //SSQL = SSQL + " Where CompCode='" + SessionCcode + "' and  Loccode='" + SessionLcode + "' ";
        //SSQL = SSQL + " And LeaveStatus='3' and ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' ";
        //SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
        //SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103)  ";
        //SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
        //SSQL = SSQL + " And CONVERT(datetime,To_Date_Dt,105) <= CONVERT(datetime,'" + ToDate + "',103))P ";

        //DT_A = objdata.RptEmployeeMultipleDetails(SSQL);

        //if (DT_A.Rows.Count > 0)
        //{
        //    Total_Leave_And_OD_Days = (Convert.ToDecimal(DT_A.Rows[0]["LeaveDays"].ToString()) + Convert.ToDecimal(DT_A.Rows[0]["OD_Days"].ToString())).ToString();
        //    Total_Leave_And_OD_Days = (Convert.ToDecimal(Total_Leave_And_OD_Days) + Convert.ToDecimal(DT_A.Rows[0]["WeekOff"].ToString())).ToString();
        //}
        //Final_Absent_Days = (Convert.ToDecimal(Final_Total_Days) - (Convert.ToDecimal(Total_Leave_And_OD_Days) + Convert.ToDecimal(Total_Present_Days))).ToString();
        //if (Convert.ToDecimal(Final_Absent_Days) <= 0)
        //{
        //    Final_Absent_Days = "0";
        //}
        //AutoDTable.Rows[DT_Row]["A"] = Final_Absent_Days;


        ////-----------------------------------------------------------------


        ////Total Holiday(NFH)

        //DataTable DT_NFH = new DataTable();

        //SSQL = " Select Isnull(Count(*),'0')[NFH] from NFH_Mst A ";
        //SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
        //SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
        //SSQL = SSQL + " And CONVERT(datetime,A.NFHDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

        //DT_NFH = objdata.RptEmployeeMultipleDetails(SSQL);

        //if (DT_NFH.Rows.Count > 0)
        //{
        //    AutoDTable.Rows[DT_Row]["H"] = DT_NFH.Rows[0]["NFH"].ToString();
        //}
        //else
        //{
        //    AutoDTable.Rows[DT_Row]["H"] = "0.00";
        //}


        ////Total Weekly Off

        //DataTable DT_WO = new DataTable();

        //SSQL = " Select isnull(Count(*),0)[WeekOff] from LogTime_Days A ";
        //SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode";
        //SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
        //SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "' ";
        //SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))=UPPER(B.WeekOff) ";
        //SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
        //SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)";

        //DT_WO = objdata.RptEmployeeMultipleDetails(SSQL);

        //if (DT_WO.Rows.Count > 0)
        //{
        //    AutoDTable.Rows[DT_Row]["WO"] = DT_WO.Rows[0]["WeekOff"].ToString();
        //}
        //else
        //{
        //    AutoDTable.Rows[DT_Row]["WO"] = "0.00";
        //}

        ////Total Permission

        //DataTable DT_PM = new DataTable();

        //SSQL = " Select Isnull(Sum(Permin),'0.00')[Permission] from MstPermission ";
        //SSQL = SSQL + " Where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "'  And Status='3' ";
        //SSQL = SSQL + " And EmpNo='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
        //SSQL = SSQL + " And CONVERT(datetime,FDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
        //SSQL = SSQL + " And CONVERT(datetime,FDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
        //SSQL = SSQL + " And CONVERT(datetime,TDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
        //SSQL = SSQL + " And CONVERT(datetime,TDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

        //DT_PM = objdata.RptEmployeeMultipleDetails(SSQL);

        //if (DT_PM.Rows.Count > 0)
        //{
        //    AutoDTable.Rows[DT_Row]["PM"] = DT_PM.Rows[0]["Permission"].ToString();
        //}
        //else
        //{
        //    AutoDTable.Rows[DT_Row]["PM"] = "0.00";
        //}


        ////Total Holiday Present


        //DataTable DT_HP = new DataTable();

        //SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A  ";
        //SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
        //SSQL = SSQL + " Inner join NFH_Mst C on C.CompCode=A.CompCode And C.LocCode=A.LocCode ";
        //SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' ";
        //SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
        //SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) = CONVERT(datetime,C.NFHDate,103) ";
        //SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
        //SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

        //DT_HP = objdata.RptEmployeeMultipleDetails(SSQL);

        //if (DT_HP.Rows.Count > 0)
        //{
        //    AutoDTable.Rows[DT_Row]["HP"] = DT_HP.Rows[0]["Present"].ToString();
        //}
        //else
        //{
        //    AutoDTable.Rows[DT_Row]["HP"] = "0.00";
        //}

        ////Total Work on Holdiay

        //DataTable DT_WOH = new DataTable();

        //SSQL = " Select isnull(Sum(Cast(Days as Decimal(18,2))),'0.00')[WOH] From OnDuty_Mst A ";
        //SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.Status='3' ";
        //SSQL = SSQL + " And A.TokenNo='" + dt.Rows[i]["ExistingCode"].ToString() + "' And WorkType='Work On Holiday' ";
        //SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
        //SSQL = SSQL + " And CONVERT(datetime,ONDutyFromDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";
        //SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) >= CONVERT(datetime,'" + FromDate + "',103)";
        //SSQL = SSQL + " And CONVERT(datetime,ONDutyToDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

        //DT_WOH = objdata.RptEmployeeMultipleDetails(SSQL);

        //if (DT_WOH.Rows.Count > 0)
        //{
        //    AutoDTable.Rows[DT_Row]["WOH"] = DT_WOH.Rows[0]["WOH"].ToString();
        //}
        //else
        //{
        //    AutoDTable.Rows[DT_Row]["WOH"] = "0.00";
        //}


        ////Total OT Hour

        //DataTable DT_OT = new DataTable();

        //SSQL = " Select Isnull(Sum(Cast(OTHrs as decimal(18,2))),'0.00')[OT_Hr] from OTHours where CCode='" + SessionCcode + "'  ";
        //SSQL = SSQL + " And LCode='" + SessionLcode + "' And Status='3' And TokenNo='" + dt.Rows[i]["ExistingCode"].ToString() + "' ";
        //SSQL = SSQL + " And CONVERT(datetime,TranDate,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
        //SSQL = SSQL + " And CONVERT(datetime,TranDate,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

        //DT_OT = objdata.RptEmployeeMultipleDetails(SSQL);

        //if (DT_OT.Rows.Count > 0)
        //{
        //    AutoDTable.Rows[DT_Row]["OTH"] = DT_OT.Rows[0]["OT_Hr"].ToString();
        //}
        //else
        //{
        //    AutoDTable.Rows[DT_Row]["OTH"] = "0.00";
        //}

        ////Total Work Hour


        //AutoDTable.Rows[DT_Row]["WH"] = "0.00";
    }
}