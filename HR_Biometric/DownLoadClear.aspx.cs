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
using System.Data.SqlClient;
using Altius.BusinessAccessLayer.BALDataAccess;
using System.Security.Cryptography;
using System.Collections.Specialized;
using System.Text;
using Org.BouncyCastle.Utilities;
using System.IO;

using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Net.Mail;

public partial class HR_Biometric_DownLoadClear : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();
    TransactionNoGenerate CommonClass_Function = new TransactionNoGenerate();

    string SessionCcode;
    string SessionLcode;
    string SessionUserID;
    string SessionUserName;
    string SessionRights;
    string[] Time_Minus_Value_Check;
    public zkemkeeper.CZKEMClass axCZKEM1 = new zkemkeeper.CZKEMClass();
    private int iMachineNumber = 1;
    private bool bIsConnected = false;
    String constr = ConfigurationManager.AppSettings["ConnectionString"];
    SqlConnection con;
    string LocCode;
    bool Errflag;
    bool Berrflag;
    bool Connect = false;
    bool Check_Download_Clear_Error = false;
    DataTable mLocalDS = new DataTable();
    string SSQL = "";
    bool isPresent = false;
    string SessionUserType;
    string Automatic_Status_Str = "";
    string Mac = "";
    long Random_No_Get;

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("../Default.aspx");
                Response.Write("Your session expired");
            }
            else
            {
                SessionCcode = Session["Ccode"].ToString();
                SessionLcode = Session["Lcode"].ToString();
                SessionUserName = Session["Usernmdisplay"].ToString();
                SessionUserID = Session["UserId"].ToString();
                //SessionRights = Session["Rights"].ToString();
                SessionUserType = Session["Isadmin"].ToString();

                con = new SqlConnection(constr);
            }

            if (!IsPostBack)
            {
                Page.Title = "PREMIER :: Download Clear";
                HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Menu_Head_HR_Bio_Metric"));
                li.Attributes.Add("class", "droplink active open");


                //if (SessionUserType == "1")
                //{
                Div_Wages.Visible = true;
                //}
                //else
                //{
                //    Div_Wages.Visible = false;
                //}

                IPAddress();
                lblDwnCmpltd.Text = "";
                Load_WagesType();
                Load_Data_EmployeeMst();
                Load_Machine_ShortName();

                DataTable DT_Date = new DataTable();
                DataTable DT_DL = new DataTable();

                if (SessionUserType == "HR User")
                {
                    SSQL = "Select Day_Count from Settings_Date_Lock where LCode='" + SessionLcode + "'";
                    DT_DL = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_DL.Rows.Count > 0)
                    {
                        hfDateInterval.Value = DT_DL.Rows[0]["Day_Count"].ToString();
                    }
                    else
                    {
                        hfDateInterval.Value = "0";
                    }

                    SSQL = " Select Format(DATEADD(DAY,-" + hfDateInterval.Value + ",GETDATE()),'dd/MM/yyyy')[FromDate], ";
                    SSQL = SSQL + " Format(GetDate(),'dd/MM/yyyy')[ToDate] ";

                    DT_Date = objdata.RptEmployeeMultipleDetails(SSQL);

                    hfFromDate.Value = DT_Date.Rows[0]["FromDate"].ToString();
                    hfToDate.Value = DT_Date.Rows[0]["ToDate"].ToString();

                    pnlDownloadClear.Visible = false;
                }
                else
                {
                    pnlDownloadClear.Visible = true;
                }
            }
            //Load_EmpNo();
        }
        catch (Exception ex)
        {

        }
    }

    private void Load_Data_EmployeeMst()
    {
        try
        {
            string SSQL = "";
            DataTable DT = new DataTable();

            //Repeater1.DataSource = DT;
            //Repeater1.DataBind();

            ddlEmpNo.Items.Clear();

            SSQL = "Select ExistingCode,(ExistingCode+' -> '+FirstName)[EmpName] From Employee_Mst Where CompCode='" + SessionCcode + "' ";
            SSQL = SSQL + " And LocCode='" + SessionLcode + "'  And IsActive='Yes'";

            if (ddlWages.SelectedItem.Text != "-Select-")
            {
                SSQL = SSQL + " And Wages ='" + ddlWages.SelectedItem.Text + "'";
            }

            DT = objdata.RptEmployeeMultipleDetails(SSQL);

            ddlEmpNo.DataSource = DT;

            DataRow dr = DT.NewRow();

            dr["ExistingCode"] = "-Select-";
            dr["EmpName"] = "-Select-";

            DT.Rows.InsertAt(dr, 0);
            ddlEmpNo.DataTextField = "EmpName";
            ddlEmpNo.DataValueField = "ExistingCode";
            ddlEmpNo.DataBind();
        }
        catch (Exception ex)
        {

        }
    }

    private void Load_WagesType()
    {
        try
        {
            string query = "";
            DataTable dtdsupp = new DataTable();
            ddlWages.Items.Clear();

            query = "Select EmpType from MstEmployeeType where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";

            dtdsupp = objdata.RptEmployeeMultipleDetails(query);

            ddlWages.DataSource = dtdsupp;

            DataRow dr = dtdsupp.NewRow();
            dr["EmpType"] = "-Select-";
            dr["EmpType"] = "-Select-";

            dtdsupp.Rows.InsertAt(dr, 0);
            ddlWages.DataTextField = "EmpType";
            ddlWages.DataValueField = "EmpType";
            ddlWages.DataBind();
        }
        catch (Exception ex)
        {

        }
    }

    protected void btnDocumnet_Click(object sender, EventArgs e)
    {
        DataTable dt1 = new DataTable();


        SSQL = "SELECT *FROM Employee_Mst where Adhar_No <>'' or Voter_ID <>'' or DL_No <>'' or Passport_No <> '' or";
        SSQL = SSQL + " Ration_Card <>'' or PanCard<>'' or Smart_Card <>'' or Other_Card_No <>'' ";
        SSQL = SSQL + " and LocCode='" + SessionLcode + "' and CompCode='" + SessionCcode + "' ";
        dt1 = objdata.RptEmployeeMultipleDetails(SSQL);

        for (int i = 0; i < dt1.Rows.Count; i++)
        {

            if (dt1.Rows[i]["Adhar_No"].ToString() != "")
            {

                SSQL = "insert into Employee_Doc_Mst (CompCode,LocCode,EmpNo,ExistingCode,DocType,DocNo,Doc_Img,Created_By,Created_Date) ";
                SSQL = SSQL + "Values ('" + SessionCcode + "','" + SessionLcode + "','" + dt1.Rows[i]["MachineID"] + "','" + dt1.Rows[i]["ExistingCode"] + "',";
                SSQL = SSQL + " 'Adhar Card','" + dt1.Rows[i]["Adhar_No"].ToString() + "','','" + SessionUserName + "',GetDate())";
                objdata.RptEmployeeMultipleDetails(SSQL);
            }
            if (dt1.Rows[i]["Voter_ID"].ToString() != "")
            {

                SSQL = "insert into Employee_Doc_Mst (CompCode,LocCode,EmpNo,ExistingCode,DocType,DocNo,Doc_Img,Created_By,Created_Date) ";
                SSQL = SSQL + "Values ('" + SessionCcode + "','" + SessionLcode + "','" + dt1.Rows[i]["MachineID"] + "','" + dt1.Rows[i]["ExistingCode"] + "',";
                SSQL = SSQL + " 'Voter Card','" + dt1.Rows[i]["Voter_ID"].ToString() + "','','" + SessionUserName + "',GetDate())";
                objdata.RptEmployeeMultipleDetails(SSQL);
            }

            if (dt1.Rows[i]["DL_No"].ToString() != "")
            {

                SSQL = "insert into Employee_Doc_Mst (CompCode,LocCode,EmpNo,ExistingCode,DocType,DocNo,Doc_Img,Created_By,Created_Date) ";
                SSQL = SSQL + "Values ('" + SessionCcode + "','" + SessionLcode + "','" + dt1.Rows[i]["MachineID"] + "','" + dt1.Rows[i]["ExistingCode"] + "',";
                SSQL = SSQL + " 'Driving Licence','" + dt1.Rows[i]["DL_No"].ToString() + "','','" + SessionUserName + "',GetDate())";
                objdata.RptEmployeeMultipleDetails(SSQL);
            }

            if (dt1.Rows[i]["Passport_No"].ToString() != "")
            {

                SSQL = "insert into Employee_Doc_Mst (CompCode,LocCode,EmpNo,ExistingCode,DocType,DocNo,Doc_Img,Created_By,Created_Date) ";
                SSQL = SSQL + "Values ('" + SessionCcode + "','" + SessionLcode + "','" + dt1.Rows[i]["MachineID"] + "','" + dt1.Rows[i]["ExistingCode"] + "',";
                SSQL = SSQL + " 'Passport','" + dt1.Rows[i]["Passport_No"].ToString() + "','','" + SessionUserName + "',GetDate())";
                objdata.RptEmployeeMultipleDetails(SSQL);
            }

            if (dt1.Rows[i]["Ration_Card"].ToString() != "")
            {

                SSQL = "insert into Employee_Doc_Mst (CompCode,LocCode,EmpNo,ExistingCode,DocType,DocNo,Doc_Img,Created_By,Created_Date) ";
                SSQL = SSQL + "Values ('" + SessionCcode + "','" + SessionLcode + "','" + dt1.Rows[i]["MachineID"] + "','" + dt1.Rows[i]["ExistingCode"] + "',";
                SSQL = SSQL + " 'Ration Card','" + dt1.Rows[i]["Ration_Card"].ToString() + "','','" + SessionUserName + "',GetDate())";
                objdata.RptEmployeeMultipleDetails(SSQL);
            }

            if (dt1.Rows[i]["PanCard"].ToString() != "")
            {

                SSQL = "insert into Employee_Doc_Mst (CompCode,LocCode,EmpNo,ExistingCode,DocType,DocNo,Doc_Img,Created_By,Created_Date) ";
                SSQL = SSQL + "Values ('" + SessionCcode + "','" + SessionLcode + "','" + dt1.Rows[i]["MachineID"] + "','" + dt1.Rows[i]["ExistingCode"] + "',";
                SSQL = SSQL + " 'Pan Card','" + dt1.Rows[i]["PanCard"].ToString() + "','','" + SessionUserName + "',GetDate())";
                objdata.RptEmployeeMultipleDetails(SSQL);
            }
            if (dt1.Rows[i]["Smart_Card"].ToString() != "")
            {

                SSQL = "insert into Employee_Doc_Mst (CompCode,LocCode,EmpNo,ExistingCode,DocType,DocNo,Doc_Img,Created_By,Created_Date) ";
                SSQL = SSQL + "Values ('" + SessionCcode + "','" + SessionLcode + "','" + dt1.Rows[i]["MachineID"] + "','" + dt1.Rows[i]["ExistingCode"] + "',";
                SSQL = SSQL + " 'Smart Card','" + dt1.Rows[i]["Smart_Card"].ToString() + "','','" + SessionUserName + "',GetDate())";
                objdata.RptEmployeeMultipleDetails(SSQL);
            }

            if (dt1.Rows[i]["Other_Card_No"].ToString() != "")
            {

                SSQL = "insert into Employee_Doc_Mst (CompCode,LocCode,EmpNo,ExistingCode,DocType,DocNo,Doc_Img,Created_By,Created_Date) ";
                SSQL = SSQL + "Values ('" + SessionCcode + "','" + SessionLcode + "','" + dt1.Rows[i]["MachineID"] + "','" + dt1.Rows[i]["ExistingCode"] + "',";
                SSQL = SSQL + " 'Others','" + dt1.Rows[i]["Other_Card_No"].ToString() + "','','" + SessionUserName + "',GetDate())";
                objdata.RptEmployeeMultipleDetails(SSQL);
            }

        }
        ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Data Saved Successfully');", true);

    }



    public void IPAddress()
    {
        DataTable dtdsupp = new DataTable();
        string query = "";

        ddlIPAddress.Items.Clear();
        query = "Select (IPAddress + ' | ' + IPMode) as IPAddress from IPAddress_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        ddlIPAddress.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["IPAddress"] = "-Select-";
        dr["IPAddress"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        ddlIPAddress.DataTextField = "IPAddress";
        ddlIPAddress.DataValueField = "IPAddress";
        ddlIPAddress.DataBind();
    }

    public void Load_Machine_ShortName()
    {
        DataTable dtdsupp = new DataTable();
        string query = "";

        txtMachineName.Items.Clear();
        query = "Select Machine_Name from IPAddress_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        txtMachineName.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["Machine_Name"] = "-Select-";
        dr["Machine_Name"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        txtMachineName.DataTextField = "Machine_Name";
        txtMachineName.DataValueField = "Machine_Name";
        txtMachineName.DataBind();
    }

    public void Bin()
    {
        if (ddlIPAddress.SelectedValue.Trim() == "")
        {
            // MessageBox.Show("IP and Port cannot be null", "Error");
            return;
        }
        int idwErrorCode = 0;


        int port = 4370;


        if (Errflag == true)
        {
            lblDwnCmpltd.Text = "DOWNLOAD PROCESSING.......";

            Errflag = true;
        }

        string[] IP_Add_Spilit = ddlIPAddress.Text.Split(new string[] { " | " }, StringSplitOptions.None);
        string Final_IP_Address = IP_Add_Spilit[0].ToString();
        bIsConnected = axCZKEM1.Connect_Net(Final_IP_Address, Convert.ToInt32(port));
        if (bIsConnected == true)
        {

            iMachineNumber = 1;//In fact,when you are using the tcp/ip communication,this parameter will be ignored,that is any integer will all right.Here we use 1.
            axCZKEM1.RegEvent(iMachineNumber, 65535);//Here you can register the realtime events that you want to be triggered(the parameters 65535 means registering all)
        }
        else
        {
            axCZKEM1.GetLastError(ref idwErrorCode);
            // MessageBox.Show("Unable to connect the device,ErrorCode=" + idwErrorCode.ToString(), "Error");

            //System.Threading.Thread.Sleep(3000);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('Unable to connect the device');", true);
            Connect = true;


        }
        //Cursor = Cursors.Default;
    }

    private double IIf(bool p, object p_2, int p_3)
    {
        throw new NotImplementedException();
    }

    public string Left_Val(string Value, int Length)
    {

        if (Value.Length >= Length)
        {
            return Value.Substring(0, Length);
        }
        else
        {
            return Value;
        }
    }

    public string Right_Val(string Value, int Length)
    {

        int i = 0;
        i = 0;
        if (Value.Length >= Length)
        {
            //i = Value.Length - Length
            return Value.Substring(Value.Length - Length, Length);
        }
        else
        {
            return Value;
        }
    }

    private string Strings(int p)
    {
        throw new NotImplementedException();
    }

    protected void btndownload_Click(object sender, EventArgs e)
    {
        try
        {
            lblDwnCmpltd.Text = "";
            Errflag = true;
            //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "ProgressBarShow();", true);
            if (bIsConnected == false)
            {
                //MessageBox.Show("Please connect the device first", "Error");
                //return
            }
            string sdwEnrollNumber = "";
            int idwVerifyMode = 0;
            int idwInOutMode = 0;
            int idwYear = 0;
            int idwMonth = 0;
            int idwDay = 0;
            int idwHour = 0;
            int idwMinute = 0;
            int idwSecond = 0;
            int idwWorkcode = 0;
            int idwErrorCode = 0;
            //bool download_completed;
            Bin();
            string[] IP_Add_Spilit = ddlIPAddress.Text.Split(new string[] { " | " }, StringSplitOptions.None);
            string Final_IP_Address = IP_Add_Spilit[0].ToString();

            axCZKEM1.EnableDevice(iMachineNumber, false);//disable the device
            if (axCZKEM1.ReadGeneralLogData(iMachineNumber))//read all the attendance records to the memory
            {
                while (axCZKEM1.SSR_GetGeneralLogData(iMachineNumber, out sdwEnrollNumber, out idwVerifyMode,
                           out idwInOutMode, out idwYear, out idwMonth, out idwDay, out idwHour, out idwMinute, out idwSecond, ref idwWorkcode))//get records from the memory
                {
                    if (sdwEnrollNumber == "Mjc0Mg==")
                    {
                        sdwEnrollNumber = "Mjc0Mg==";
                    }
                    string Mode = "";
                    lblDwnCmpltd.Text = "Download Processing....";
                    DataTable IP_Da = new DataTable();
                    string IP_check = "select IPMode from IPAddress_Mst where IpAddress='" + Final_IP_Address + "' and  CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";

                    IP_Da = objdata.RptEmployeeMultipleDetails(IP_check);
                    if (IP_Da.Rows.Count == 0)
                    {
                    }
                    else
                    {
                        Mode = IP_Da.Rows[0]["IPMode"].ToString();
                    }
                    DateTime date = new DateTime();
                    date = Convert.ToDateTime(idwYear.ToString() + "-" + idwMonth.ToString() + "-" + idwDay.ToString() + " " + idwHour.ToString() + ":" + idwMinute.ToString() + ":" + idwSecond.ToString());
                    string Query = "";
                    string Chck_Date = idwYear.ToString() + "/" + idwMonth.ToString() + "/" + idwDay.ToString();

                    //Encry Code
                    //string strmsg = string.Empty;
                    //byte[] encode = new byte[sdwEnrollNumber.Length];
                    //encode = Encoding.UTF8.GetBytes(sdwEnrollNumber);
                    //sdwEnrollNumber = Convert.ToBase64String(encode);
                    //sdwEnrollNumber = UTF8Encryption(sdwEnrollNumber);

                    if (Mode == "IN")
                    {
                        Query = "delete from LogTime_IN where MachineID='" + sdwEnrollNumber + "' and TimeIN='" + date.ToString("yyyy/MM/dd HH:mm:ss") + "' and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                        SqlCommand cmd_del = new SqlCommand(Query, con);
                        con.Open();
                        cmd_del.ExecuteNonQuery();
                        con.Close();

                        Query = "insert into LogTime_IN(CompCode,LocCode,IPAddress,MachineID,TimeIN)values('" + SessionCcode + "','" + SessionLcode + "','" + Final_IP_Address + "','" + sdwEnrollNumber + "','" + date.ToString("yyyy/MM/dd HH:mm:ss") + "')";
                        SqlCommand cmd_upd1 = new SqlCommand(Query, con);
                        con.Open();
                        cmd_upd1.ExecuteNonQuery();
                        con.Close();
                    }

                    if (Mode == "OUT")
                    {
                        Query = "delete from LogTime_OUT where MachineID='" + sdwEnrollNumber + "' and TimeOUT='" + date.ToString("yyyy/MM/dd HH:mm:ss") + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "'";
                        SqlCommand cmd_del = new SqlCommand(Query, con);
                        con.Open();
                        cmd_del.ExecuteNonQuery();
                        con.Close();

                        Query = "insert into LogTime_OUT(CompCode,LocCode,IPAddress,MachineID,TimeOUT)values('" + SessionCcode + "','" + SessionLcode + "','" + Final_IP_Address + "','" + sdwEnrollNumber + "','" + date.ToString("yyyy/MM/dd HH:mm:ss") + "')";
                        SqlCommand cmd_upd1 = new SqlCommand(Query, con);
                        con.Open();
                        cmd_upd1.ExecuteNonQuery();
                        con.Close();
                    }
                    if (Mode == "LUNCH")
                    {
                        Query = "delete from LogTime_Lunch where MachineID='" + sdwEnrollNumber + "' and TimeIN='" + date.ToString("yyyy/MM/dd HH:mm:ss") + "' and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                        SqlCommand cmd_del = new SqlCommand(Query, con);
                        con.Open();
                        cmd_del.ExecuteNonQuery();
                        con.Close();

                        Query = "insert into LogTime_Lunch(CompCode,LocCode,IPAddress,MachineID,TimeIN)values('" + SessionCcode + "','" + SessionLcode + "','" + Final_IP_Address + "','" + sdwEnrollNumber + "','" + date.ToString("yyyy/MM/dd HH:mm:ss") + "')";
                        SqlCommand cmd_upd1 = new SqlCommand(Query, con);
                        con.Open();
                        cmd_upd1.ExecuteNonQuery();
                        con.Close();
                    }
                    if (Mode == "LUNCH IN")
                    {
                        Query = "delete from LogTimeLunch_IN where MachineID='" + sdwEnrollNumber + "' and TimeIN='" + date.ToString("yyyy/MM/dd HH:mm:ss") + "' and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                        SqlCommand cmd_del = new SqlCommand(Query, con);
                        con.Open();
                        cmd_del.ExecuteNonQuery();
                        con.Close();

                        Query = "insert into LogTimeLunch_IN(CompCode,LocCode,IPAddress,MachineID,TimeIN)values('" + SessionCcode + "','" + SessionLcode + "','" + Final_IP_Address + "','" + sdwEnrollNumber + "','" + date.ToString("yyyy/MM/dd HH:mm:ss") + "')";
                        SqlCommand cmd_upd1 = new SqlCommand(Query, con);
                        con.Open();
                        cmd_upd1.ExecuteNonQuery();
                        con.Close();
                    }
                    if (Mode == "LUNCH OUT")
                    {
                        Query = "delete from LogTimeLunch_OUT where MachineID='" + sdwEnrollNumber + "' and TimeOUT='" + date.ToString("yyyy/MM/dd HH:mm:ss") + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "'";
                        SqlCommand cmd_del = new SqlCommand(Query, con);
                        con.Open();
                        cmd_del.ExecuteNonQuery();
                        con.Close();

                        Query = "insert into LogTimeLunch_OUT(CompCode,LocCode,IPAddress,MachineID,TimeOUT)values('" + SessionCcode + "','" + SessionLcode + "','" + Final_IP_Address + "','" + sdwEnrollNumber + "','" + date.ToString("yyyy/MM/dd HH:mm:ss") + "')";
                        SqlCommand cmd_upd1 = new SqlCommand(Query, con);
                        con.Open();
                        cmd_upd1.ExecuteNonQuery();
                        con.Close();
                    }

                    if (Mode == "HOSTEL LUNCH")
                    {
                        Query = "delete from LogTimeHostel_Lunch where MachineID='" + sdwEnrollNumber + "' and TimeIN='" + date.ToString("yyyy/MM/dd HH:mm:ss") + "' and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                        SqlCommand cmd_del = new SqlCommand(Query, con);
                        con.Open();
                        cmd_del.ExecuteNonQuery();
                        con.Close();

                        string Datestr = date.ToString("dd/MM/yyyy");
                        string BreakForm = Datestr + " 07:30";
                        string BreakTo = Datestr + " 10:00";
                        string LunchFrom = Datestr + " 11:30";
                        string LunchTo = Datestr + " 15:00";
                        string DinnerFrom = Datestr + " 18:30";
                        string DinnerTo = Datestr + " 23:00";
                        DateTime BFo = Convert.ToDateTime(BreakForm);
                        DateTime BTo = Convert.ToDateTime(BreakTo);
                        DateTime LFo = Convert.ToDateTime(LunchFrom);
                        DateTime LTo = Convert.ToDateTime(LunchTo);
                        DateTime DFo = Convert.ToDateTime(DinnerFrom);
                        DateTime DTo = Convert.ToDateTime(DinnerTo);
                        if (BFo <= date && BTo >= date)
                        {
                            Query = "insert into LogTimeHostel_Lunch(CompCode,LocCode,IPAddress,MachineID,TimeIN,Status)";
                            Query = Query + "values('" + SessionCcode + "','" + SessionLcode + "','" + Final_IP_Address + "','" + sdwEnrollNumber + "','" + date.ToString("yyyy/MM/dd HH:mm:ss") + "','BreakFast')";
                            SqlCommand cmd_upd1 = new SqlCommand(Query, con);
                            con.Open();
                            cmd_upd1.ExecuteNonQuery();
                            con.Close();
                        }
                        else if (LFo <= date && LTo >= date)
                        {
                            Query = "insert into LogTimeHostel_Lunch(CompCode,LocCode,IPAddress,MachineID,TimeIN,Status)";
                            Query = Query + "values('" + SessionCcode + "','" + SessionLcode + "','" + Final_IP_Address + "','" + sdwEnrollNumber + "','" + date.ToString("yyyy/MM/dd HH:mm:ss") + "','Lunch')";
                            SqlCommand cmd_upd1 = new SqlCommand(Query, con);
                            con.Open();
                            cmd_upd1.ExecuteNonQuery();
                            con.Close();
                        }
                        else if (DFo <= date && DTo >= date)
                        {
                            Query = "insert into LogTimeHostel_Lunch(CompCode,LocCode,IPAddress,MachineID,TimeIN,Status)";
                            Query = Query + "values('" + SessionCcode + "','" + SessionLcode + "','" + Final_IP_Address + "','" + sdwEnrollNumber + "','" + date.ToString("yyyy/MM/dd HH:mm:ss") + "','Dinner')";
                            SqlCommand cmd_upd1 = new SqlCommand(Query, con);
                            con.Open();
                            cmd_upd1.ExecuteNonQuery();
                            con.Close();
                        }
                        else
                        {
                            Query = "insert into LogTimeHostel_Lunch(CompCode,LocCode,IPAddress,MachineID,TimeIN,Status)";
                            Query = Query + "values('" + SessionCcode + "','" + SessionLcode + "','" + Final_IP_Address + "','" + sdwEnrollNumber + "','" + date.ToString("yyyy/MM/dd HH:mm:ss") + "','NotMatch')";
                            SqlCommand cmd_upd1 = new SqlCommand(Query, con);
                            con.Open();
                            cmd_upd1.ExecuteNonQuery();
                            con.Close();
                        }

                    }

                    if (Mode == "SALARY")
                    {
                        Query = "delete from LogTime_SALARY where MachineID='" + sdwEnrollNumber + "' and Payout='" + date.ToString("yyyy/MM/dd HH:mm:ss") + "' and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                        SqlCommand cmd_del = new SqlCommand(Query, con);
                        con.Open();
                        cmd_del.ExecuteNonQuery();
                        con.Close();

                        Query = "insert into LogTime_SALARY(CompCode,LocCode,IPAddress,MachineID,Payout)values('" + SessionCcode + "','" + SessionLcode + "','" + Final_IP_Address + "','" + sdwEnrollNumber + "','" + date.ToString("yyyy/MM/dd HH:mm:ss") + "')";
                        SqlCommand cmd_upd1 = new SqlCommand(Query, con);
                        con.Open();
                        cmd_upd1.ExecuteNonQuery();
                        con.Close();
                    }

                    if (Mode == "BONUS")
                    {
                        Query = "delete from LogTime_BONUS where MachineID='" + sdwEnrollNumber + "' and Bonusout='" + date.ToString("yyyy/MM/dd HH:mm:ss") + "' and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                        SqlCommand cmd_del = new SqlCommand(Query, con);
                        con.Open();
                        cmd_del.ExecuteNonQuery();
                        con.Close();

                        Query = "insert into LogTime_BONUS(CompCode,LocCode,IPAddress,MachineID,Bonusout)values('" + SessionCcode + "','" + SessionLcode + "','" + Final_IP_Address + "','" + sdwEnrollNumber + "','" + date.ToString("yyyy/MM/dd HH:mm:ss") + "')";
                        SqlCommand cmd_upd1 = new SqlCommand(Query, con);
                        con.Open();
                        cmd_upd1.ExecuteNonQuery();
                        con.Close();
                    }

                    if (Mode == "WORKINGHOUSE")
                    {
                        Query = "delete from WorkingHouse_IN where MachineID='" + sdwEnrollNumber + "' and TimeIN='" + date.ToString("yyyy/MM/dd HH:mm:ss") + "' and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                        SqlCommand cmd_del = new SqlCommand(Query, con);
                        con.Open();
                        cmd_del.ExecuteNonQuery();
                        con.Close();

                        Query = "insert into WorkingHouse_IN(CompCode,LocCode,IPAddress,MachineID,TimeIN)values('" + SessionCcode + "','" + SessionLcode + "','" + Final_IP_Address + "','" + sdwEnrollNumber + "','" + date.ToString("yyyy/MM/dd HH:mm:ss") + "')";
                        SqlCommand cmd_upd1 = new SqlCommand(Query, con);
                        con.Open();
                        cmd_upd1.ExecuteNonQuery();
                        con.Close();
                    }

                    if (Mode == "CANTEEN")
                    {
                        Query = "Delete from LogTime_Canteen where MachineID='" + sdwEnrollNumber + "' and TimeIN='" + date.ToString("yyyy/MM/dd HH:mm:ss") + "' and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                        SqlCommand cmd_del = new SqlCommand(Query, con);
                        con.Open();
                        cmd_del.ExecuteNonQuery();
                        con.Close();

                        Query = "Insert Into LogTime_Canteen(CompCode,LocCode,IPAddress,MachineID,TimeIN)values('" + SessionCcode + "','" + SessionLcode + "','" + Final_IP_Address + "','" + sdwEnrollNumber + "','" + date.ToString("yyyy/MM/dd HH:mm:ss") + "')";
                        SqlCommand cmd_upd1 = new SqlCommand(Query, con);
                        con.Open();
                        cmd_upd1.ExecuteNonQuery();
                        con.Close();
                    }
                    // StoreDays(sdwEnrollNumber, date);

                }
            }
            else
            {
                Check_Download_Clear_Error = true;
                // Cursor = Cursors.Default;
                axCZKEM1.GetLastError(ref idwErrorCode);
                if (idwErrorCode != 0)
                {
                    //MessageBox.Show("Reading data from terminal failed,ErrorCode: " + idwErrorCode.ToString(), "Error");
                }
                else
                {
                    //MessageBox.Show("No data from terminal returns!", "Error");
                }
            }
            axCZKEM1.EnableDevice(iMachineNumber, true);//enable the device
            if (Errflag == true && Connect == false)
            {

                lblDwnCmpltd.Text = "DOWNLOAD COMPLETED....";
                //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "ProgressBarHide();", true);
                ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "script", "ProgressBarHide();", true);
                ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "window", "alert('DOWNLOAD COMPLETED....');", true);

                //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('DOWNLOAD COMPLETED....');", true);
                Errflag = true;
            }
            else
            {
                Check_Download_Clear_Error = true;
                lblDwnCmpltd.Text = "Machine Can't Ping";
                // ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "ProgressBarHide();", true);
                ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "script", "ProgressBarHide();", true);
                //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Machine Can't Ping....');", true);
                Errflag = true;
            }
            ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "script", "ProgressBarHide();", true);
        }



        catch (Exception ex)
        {
            ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "script", "ProgressBarHide();", true);
            Check_Download_Clear_Error = true;
            throw new Exception("Error: " + ex.Message);
        }
    }

    private static string UTF8Encryption_OLD(string password)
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

    protected void btndownloadClear_Click(object sender, EventArgs e)
    {
        //if (TxtCompcode.Text == "")
        //{
        //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Give Company Name');", true);
        //    Errflag = true;
        //}
        //if (ddlLocationCode.SelectedItem.Text == "")
        //{
        //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Give Location Name');", true);
        //    Errflag = true;
        //}
        lblDwnCmpltd.Text = "";
        if (ddlIPAddress.SelectedItem.Text == "")
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "window", "alert('Give IP Address');", true);
            Errflag = true;
        }
        Check_Download_Clear_Error = false;
        btndownload_Click(sender, e);

        if (Check_Download_Clear_Error == false)
        {

            TFT_Machine_Attn_Log_Clear();
            ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "script", "ProgressBarHide();", true);
            ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "window", "alert('DOWNLOAD CLEARED SUCCESSFULLY....');", true);
        }
        ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "script", "ProgressBarHide();", true);

    }

    public void TFT_Machine_Attn_Log_Clear()
    {
        bool bConn = false;
        int idwErrorCode = 0;
        int iMachineNumber = 0;
        int port = 4370;
        //the serial number of the device.After connecting the device ,this value will be changed.
        string[] IP_Add_Spilit = ddlIPAddress.Text.Split(new string[] { " | " }, StringSplitOptions.None);
        string Final_IP_Address = IP_Add_Spilit[0].ToString();
        bConn = axCZKEM1.Connect_Net(Final_IP_Address, Convert.ToInt32(port));

        //mdiMain.AxSB100PC1.SetIPAddress(Trim(iStr3(0)), CLng("5005"), CLng("0"))
        if (bConn == false)
        {
            //MessageBox.Show("Not connected.", "Altius", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            return;
        }


        iMachineNumber = 1;
        axCZKEM1.EnableDevice(iMachineNumber, false);

        //disable the device
        if (axCZKEM1.ClearGLog(iMachineNumber) == true)
        {
            axCZKEM1.RefreshData(iMachineNumber);
            //the data in the device should be refreshed
            //MsgBox("All att Logs have been cleared from teiminal!", MsgBoxStyle.Information, "Success")
        }
        else
        {
            axCZKEM1.GetLastError(ref idwErrorCode);
            //MsgBox("Operation failed,ErrorCode=" & idwErrorCode, MsgBoxStyle.Exclamation, "Error")
        }

        //enable the device
        axCZKEM1.EnableDevice(iMachineNumber, true);
    }

    protected void btnConversion_Click(object sender, EventArgs e)
    {
        try
        {

            bool RRights_Check = false;
            bool ErrFlag = false;

                RRights_Check = CommonClass_Function.AddRights_Check(SessionCcode, SessionLcode, SessionUserID, "4", "3", "Download / Clear");

            if (RRights_Check == false)
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights...');", true);
            }


            if (!ErrFlag)
            {
                string Attn_Date_Str1 = txtFromDate.Text;
                string Attn_Date_Str2 = txtToDate.Text;
                bool ErrFlag_1 = false;
                //Delete Exisiting Date Record Start
                DateTime Date1 = Convert.ToDateTime(Attn_Date_Str1);
                DateTime Date2 = Convert.ToDateTime(Attn_Date_Str2);

                int daycount = (int)((Date2 - Date1).TotalDays);
                int daysAdded = daycount + 1;

                if (ddlEmpNo.SelectedItem.Text == "")
                {
                    //if (daycount != 0)
                    //{
                    //    if (SessionUserType != "1")
                    //    {
                    //        ErrFlag_1 = true;
                    //        ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('You do not have rights to convert multiple date..');", true);
                    //        ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "script", "ProgressBarHide();", true);
                    //    }
                    //}
                }
                if (!ErrFlag_1)
                {
                    //for (int ik = 0; (ik <= (daysAdded - 1)); ik++)
                    //{
                    //    string Date_Value_Str = "";
                    //    Date_Value_Str = Convert.ToDateTime(Attn_Date_Str1).AddDays(ik).ToShortDateString();
                    //    SSQL = "Delete from LogTime_Days where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Attn_Date_Str='" + Date_Value_Str + "'";
                    //    if (txtTokenNumber.Text != "")
                    //    {
                    //        SSQL = SSQL + " And ExistingCode='" + txtTokenNumber.Text + "'";
                    //    }
                    //    if (ddlWages.SelectedValue != "-Select-")
                    //    {
                    //        SSQL = SSQL + " And Wages='" + ddlWages.SelectedItem.Text + "'";
                    //    }
                    //    objdata.RptEmployeeMultipleDetails(SSQL);
                    //}
                    SSQL = "Delete from LogTime_Days where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And CONVERT(date,Attn_Date,103) >= CONVERT(Date,'" + txtFromDate.Text + "',103)";
                    SSQL = SSQL + " And CONVERT(date,Attn_Date,103) <= CONVERT(Date,'" + txtToDate.Text + "',103)";

                    if (ddlEmpNo.SelectedItem.Text != "-Select-")
                    {
                        SSQL = SSQL + " And ExistingCode='" + ddlEmpNo.SelectedValue + "'";
                    }
                    if (ddlWages.SelectedValue != "-Select-")
                    {
                        SSQL = SSQL + " And Wages='" + ddlWages.SelectedItem.Text + "'";
                    }
                    objdata.RptEmployeeMultipleDetails(SSQL);
                    //Delete Exisiting Date Record End

                    DataTable Emp_DS = new DataTable();
                    long Emp_Machine;
                    string Search_Machine_ID = "";
                    if (txtFromDate.Text != "" && txtToDate.Text != "")
                    {
                        SSQL = "Select * from Employee_MST where Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And (IsActive='Yes' or CONVERT(DATETIME,DOR,103)>= CONVERT(DATETIME,'" + Convert.ToDateTime(Attn_Date_Str1).ToString("dd/MM/yyyy") + "',103))";

                        if (ddlEmpNo.SelectedItem.Text != "-Select-")
                        {
                            SSQL = SSQL + " And ExistingCode='" + ddlEmpNo.SelectedValue + "'";
                        }

                        if (ddlWages.SelectedValue != "-Select-")
                        {
                            SSQL = SSQL + " And Wages='" + ddlWages.SelectedItem.Text + "'";
                        }
                        // And IsActive='Yes'";
                        Emp_DS = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (Emp_DS.Rows.Count != 0)
                        {
                            //Approved Employee Save to Days
                            for (int i = 0; i < Emp_DS.Rows.Count; i++)
                            {
                                Search_Machine_ID = Emp_DS.Rows[i]["MachineID"].ToString();

                                TransactionNoGenerate Conversion_Fun = new TransactionNoGenerate();

                                Conversion_Fun.Get_Working_Days_Save_DB(SessionCcode, SessionLcode, SessionUserName, Search_Machine_ID, Attn_Date_Str1, Attn_Date_Str2, "Automatic");
                                
                                //Extra Hour Calculation
                                //Conversion_Fun.Get_ExtraHours_Save_DB(SessionCcode, SessionLcode, Search_Machine_ID, Attn_Date_Str1, Attn_Date_Str2);

                                //Get_Working_Days_Save_DB(Search_Machine_ID, Attn_Date_Str1, Attn_Date_Str2);

                                Mac = Search_Machine_ID;
                            }


                            ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('CONVERSION COMPLETED..');", true);
                            ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "script", "ProgressBarHide();", true);
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('No Record Found...');", true);
                        }

                    }
                    else
                    {
                        //ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "script", "ProgressBarHide();", true);
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter From Date and To Date');", true);

                    }
                }
                ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "script", "ProgressBarHide();", true);
            }
        }
        catch (Exception ex)
        {
            lblDwnCmpltd.Text = ex.Message.ToString();
            string macg = Mac;
            ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "script", "ProgressBarHide();", true);
        }

    }

    protected void btnStaffConversion_Click(object sender, EventArgs e)
    {
        try
        {

            bool RRights_Check = false;
            bool ErrFlag = false;

            RRights_Check = CommonClass_Function.AddRights_Check(SessionCcode, SessionLcode, SessionUserID, "4", "3", "Download / Clear");

            if (RRights_Check == false)
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights...');", true);
            }


            if (!ErrFlag)
            {
                string Attn_Date_Str1 = txtFromDate.Text;
                string Attn_Date_Str2 = txtToDate.Text;
                bool ErrFlag_1 = false;
                //Delete Exisiting Date Record Start
                DateTime Date1 = Convert.ToDateTime(Attn_Date_Str1);
                DateTime Date2 = Convert.ToDateTime(Attn_Date_Str2);

                int daycount = (int)((Date2 - Date1).TotalDays);
                int daysAdded = daycount + 1;

                if (ddlEmpNo.SelectedItem.Text == "")
                {
                    //if (daycount != 0)
                    //{
                    //    if (SessionUserType != "1")
                    //    {
                    //        ErrFlag_1 = true;
                    //        ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('You do not have rights to convert multiple date..');", true);
                    //        ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "script", "ProgressBarHide();", true);
                    //    }
                    //}
                }
                if (!ErrFlag_1)
                {
                    //for (int ik = 0; (ik <= (daysAdded - 1)); ik++)
                    //{
                    //    string Date_Value_Str = "";
                    //    Date_Value_Str = Convert.ToDateTime(Attn_Date_Str1).AddDays(ik).ToShortDateString();
                    //    SSQL = "Delete from LogTime_Days where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Attn_Date_Str='" + Date_Value_Str + "'";
                    //    if (txtTokenNumber.Text != "")
                    //    {
                    //        SSQL = SSQL + " And ExistingCode='" + txtTokenNumber.Text + "'";
                    //    }
                    //    if (ddlWages.SelectedValue != "-Select-")
                    //    {
                    //        SSQL = SSQL + " And Wages='" + ddlWages.SelectedItem.Text + "'";
                    //    }
                    //    objdata.RptEmployeeMultipleDetails(SSQL);
                    //}
                    SSQL = "Delete from LogTime_Days where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And CONVERT(date,Attn_Date,103) >= CONVERT(Date,'" + txtFromDate.Text + "',103)";
                    SSQL = SSQL + " And CONVERT(date,Attn_Date,103) <= CONVERT(Date,'" + txtToDate.Text + "',103)";
                    SSQL = SSQL + " And Wages in ('Staff','Assist. Gen Manager','Assistant Manager','DO - Admin','DO - Technical',";
                    SSQL = SSQL + " 'Manager','O - Admin','O - Technical','President','SO - Admin','SO - Technical','TRG 1 Trainee') ";
                     
                    if (ddlEmpNo.SelectedItem.Text != "-Select-")
                    {
                        SSQL = SSQL + " And ExistingCode='" + ddlEmpNo.SelectedValue + "'";
                    }
                    if (ddlWages.SelectedValue != "-Select-")
                    {
                        SSQL = SSQL + " And Wages in ('" + ddlWages.SelectedItem.Text + "')";
                    }
                    objdata.RptEmployeeMultipleDetails(SSQL);
                    //Delete Exisiting Date Record End

                    DataTable Emp_DS = new DataTable();
                    long Emp_Machine;
                    string Search_Machine_ID = "";
                    if (txtFromDate.Text != "" && txtToDate.Text != "")
                    {
                        SSQL = "Select * from Employee_MST where Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And (IsActive='Yes' or CONVERT(DATETIME,DOR,103)>= CONVERT(DATETIME,'" + Convert.ToDateTime(Attn_Date_Str1).ToString("dd/MM/yyyy") + "',103))";
                        SSQL = SSQL + " And Wages in ('Assist. Gen Manager','Assistant Manager','DO - Admin','DO - Technical',";
                        SSQL = SSQL + " 'Manager','O - Admin','O - Technical','President','SO - Admin','SO - Technical','TRG 1 Trainee') ";

                        if (ddlEmpNo.SelectedItem.Text != "-Select-")
                        {
                            SSQL = SSQL + " And ExistingCode='" + ddlEmpNo.SelectedValue + "'";
                        }

                        if (ddlWages.SelectedValue != "-Select-")
                        {
                            SSQL = SSQL + " And Wages='" + ddlWages.SelectedItem.Text + "'";
                        }
                        // And IsActive='Yes'";
                        Emp_DS = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (Emp_DS.Rows.Count != 0)
                        {
                            //Approved Employee Save to Days
                            for (int i = 0; i < Emp_DS.Rows.Count; i++)
                            {
                                Search_Machine_ID = Emp_DS.Rows[i]["MachineID"].ToString();

                                TransactionNoGenerate Conversion_Fun = new TransactionNoGenerate();

                                Conversion_Fun.Get_Working_Days_Save_DB(SessionCcode, SessionLcode, SessionUserName, Search_Machine_ID, Attn_Date_Str1, Attn_Date_Str2, "Automatic");

                                //Extra Hour Calculation
                                Conversion_Fun.Get_ExtraHours_Save_DB(SessionCcode, SessionLcode, Search_Machine_ID, Attn_Date_Str1, Attn_Date_Str2);

                                //Get_Working_Days_Save_DB(Search_Machine_ID, Attn_Date_Str1, Attn_Date_Str2);

                                Mac = Search_Machine_ID;
                            }


                            ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('CONVERSION COMPLETED..');", true);
                            ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "script", "ProgressBarHide();", true);
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('No Record Found...');", true);
                        }

                    }
                    else
                    {
                        //ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "script", "ProgressBarHide();", true);
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter From Date and To Date');", true);

                    }
                }
                ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "script", "ProgressBarHide();", true);
            }
        }
        catch (Exception ex)
        {
            lblDwnCmpltd.Text = ex.Message.ToString();
            string macg = Mac;
            ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "script", "ProgressBarHide();", true);
        }

    }
    protected void btnDo_Click(object sender, EventArgs e)
    {
        try
        {
            SSQL = " Select * from Duplicate_convertion";
            DataTable DT = objdata.RptEmployeeMultipleDetails(SSQL);
            for (int i = 0; i < DT.Rows.Count; i++)
            {
                string Ccode = DT.Rows[i]["CompCode"].ToString();
                string Lcode = DT.Rows[i]["LocCode"].ToString();
                string Search_Machine_ID = DT.Rows[i]["ExistingCode"].ToString();
                string Attn_Date_Str1 = DT.Rows[i]["Attn_Date_Str"].ToString();
                string Attn_Date_Str2 = DT.Rows[i]["Attn_Date_Str"].ToString();

                TransactionNoGenerate Conversion_Fun = new TransactionNoGenerate();
                Conversion_Fun.Get_Working_Days_Save_DB(Ccode, Lcode, "Admin", Search_Machine_ID, Attn_Date_Str1, Attn_Date_Str2, "Automatic");
            }

            ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('CONVERSION COMPLETED..');", true);
            ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "script", "ProgressBarHide();", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert('" + ex.Message.ToString() + "');", true);
        }
    }

    public void Get_Working_Days_Save_DB_OLD_ONE(string Get_Machine_ID, string Get_Punching_Date1, string Get_Punching_Date2)
    {
        try
        {
            DateTime Date1 = Convert.ToDateTime(Get_Punching_Date1);
            DateTime Date2 = Convert.ToDateTime(Get_Punching_Date2);

            int daycount = (int)((Date2 - Date1).TotalDays);
            int daysAdded = daycount + 1;

            int intI;
            int intK;
            int intCol;
            string Fin_Year = "";
            string Months_Full_Str = "";
            string Date_Col_Str = "";
            int Month_Int = 1;
            string Spin_Machine_ID_Str = "";

            string[] Time_Minus_Value_Check;

            DataTable mLocalDS = new DataTable();

            DataTable mLocalDS1 = new DataTable();

            //Attn_Flex Col Add Var
            string[] Att_Date_Check;
            string Att_Already_Date_Check;
            string Att_Year_Check = "";
            int Month_Name_Change;
            string halfPresent = "0";
            int EPay_Total_Days_Get = 0;
            intCol = 4;
            Month_Name_Change = 1;


            EPay_Total_Days_Get = 1;

            intI = 2;
            intK = 1;

            bool ErrFlag = false;


            DataTable Emp_DS = new DataTable();

            SSQL = "Select * from Employee_Mst where CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "'";
            SSQL = SSQL + " And MachineID='" + Get_Machine_ID + "'";
            Emp_DS = objdata.RptEmployeeMultipleDetails(SSQL);

            if (Emp_DS.Rows.Count > 0)
            {
                ErrFlag = false;
            }
            else
            {
                ErrFlag = true;
            }
            if (!ErrFlag)
            {
                for (int intRow = 0; intRow < Emp_DS.Rows.Count; intRow++)
                {
                    intK = 1;

                    string Emp_Total_Work_Time_1 = "00:00";
                    //Get Employee Week OF DAY
                    DataTable DS_WH = new DataTable();
                    string Emp_WH_Day;
                    string DOJ_Date_Str;
                    string MachineID1 = Emp_DS.Rows[intRow]["MachineID"].ToString();

                    string Query = " Select * from Employee_Mst where MachineID='" + MachineID1 + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' ";
                    DS_WH = objdata.RptEmployeeMultipleDetails(Query);
                    if (DS_WH.Rows.Count != 0)
                    {
                        Emp_WH_Day = DS_WH.Rows[0]["WeekOff"].ToString();
                        DOJ_Date_Str = DS_WH.Rows[0]["DOJ"].ToString();
                    }
                    else
                    {
                        Emp_WH_Day = "";
                        DOJ_Date_Str = "";
                    }

                    int colIndex = intK;
                    string DayofWeekName = "";
                    decimal Weekoff_Count = 0;
                    isPresent = false;
                    bool isWHPresent = false;
                    decimal Present_Count = 0;
                    decimal Present_WH_Count = 0;
                    int Appsent_Count = 0;
                    decimal Final_Count = 0;
                    decimal Total_Days_Count = 0;
                    string Already_Date_Check;
                    int Days_Insert_RowVal = 0;
                    decimal FullNight_Shift_Count = 0;
                    int NFH_Days_Count = 0;
                    decimal NFH_Days_Present_Count = 0;
                    Already_Date_Check = "";
                    string Year_Check = "";
                    string Time_IN_Str = "";
                    string Time_Out_Str = "";
                    int g = 1;

                    double OT_Time;

                    OT_Time = 0;

                    string INTime = "";
                    string Multi_IN_Store = "";
                    string Multi_OUT_Store = "";
                    string OUTTime = "";

                    for (intCol = 0; (intCol <= (daysAdded - 1)); intCol++)
                    {

                        Emp_Total_Work_Time_1 = "00:00";
                        string Machine_ID_Str = "";
                        string OT_Week_OFF_Machine_No;
                        string Date_Value_Str = "";
                        string Total_Time_get = "";
                        string Final_OT_Work_Time_1 = "";
                        string Attn_Status = "";
                        string Shift_Off_Status = "";
                        //DataSet mLocalDS = new DataSet();

                        //DataTable mLocalDS = new DataTable();

                        decimal Month_WH_Count = 0;
                        int j = 0;
                        double time_Check_dbl = 0;
                        string Date_Value_Str1 = "";
                        string Employee_Shift_Name_DB = "No Shift";
                        isPresent = false;
                        isWHPresent = false;

                        //Shift Change Check Variable Declaration Start
                        DateTime InTime_Check = new DateTime();
                        DateTime InToTime_Check = new DateTime();
                        TimeSpan InTime_TimeSpan;
                        string From_Time_Str = "";
                        string To_Time_Str = "";
                        //DataSet DS_InTime = new DataSet();
                        DataTable DS_Time = new DataTable();
                        //DataSet DS_Time = new DataSet();
                        DataTable DS_InTime = new DataTable();
                        DateTime EmpdateIN_Change = new DateTime();
                        DataTable InsertData = new DataTable();
                        string Final_InTime = "";
                        string Final_OutTime = "";
                        string Final_Shift = "";

                        int K = 0;
                        bool Shift_Check_blb = false;
                        string Shift_Start_Time_Change;
                        string Shift_End_Time_Change;
                        string Employee_Time_Change = "";
                        DateTime ShiftdateStartIN_Change = new DateTime();
                        DateTime ShiftdateEndIN_Change = new DateTime();

                        //Shift Change Check Variable Declaration End
                        string Employee_Punch = "";
                        string Employee_OUT_PUNCH = "";
                        Spin_Machine_ID_Str = Emp_DS.Rows[intRow]["MachineID"].ToString();

                        if (Spin_Machine_ID_Str == "1015")
                        {
                            Spin_Machine_ID_Str = "1015";
                        }

                        Machine_ID_Str = Emp_DS.Rows[intRow]["MachineID"].ToString();//UTF8Encryption()
                                                                                     //Machine_ID_Str = Emp_DS.Rows[intRow]["MachineID_Encrypt"].ToString();
                        OT_Week_OFF_Machine_No = Emp_DS.Rows[intRow]["MachineID"].ToString();
                        Date_Value_Str = Convert.ToDateTime(Get_Punching_Date1).AddDays(intCol).ToShortDateString();
                        Date_Value_Str1 = Convert.ToDateTime(Date_Value_Str).AddDays(1).ToShortDateString();

                        string Out_Punch_Date = Convert.ToDateTime(Get_Punching_Date1).AddDays(-1).ToShortDateString();
                        string Previous_Date = Convert.ToDateTime(Date_Value_Str).AddDays(-1).ToShortDateString();
                        //TimeIN Get

                        Multi_IN_Store = "";
                        Multi_OUT_Store = "";
                        string Check_Previous_Date_S3 = "No";

                        SSQL = "Select Top 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";
                        mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                        //check with Previous Day Shift3
                        SSQL = "Select Top 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Previous_Date).ToString("yyyy/MM/dd") + " " + "19:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:45' Order by TimeIN ASC";
                        mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (mLocalDS.Rows.Count != 0)
                        {
                            Check_Previous_Date_S3 = "Yes";
                            SSQL = "Select Top 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:50' Order by TimeIN ASC";
                            mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                            //SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                            //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "11:30' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "06:30' Order by TimeIN ASC";
                            //mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                        }
                        else
                        {
                            SSQL = "Select Top 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";
                            mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                        }

                        if (Machine_ID_Str == "HqkNX5fl7DFCIm9t/Zq5Fw==")
                        {
                            Machine_ID_Str = "HqkNX5fl7DFCIm9t/Zq5Fw==";
                        }

                        ///Shift Check And Out Query Change
                        DataTable Shift_Ds1 = new DataTable();
                        string Start_IN1 = "";
                        string End_In1 = "";
                        string Shift_Name_Store1 = "No Shift";
                        DateTime ShiftdateStartIN_Check1 = new DateTime();
                        DateTime ShiftdateEndIN_Check1 = new DateTime();
                        DateTime EmpdateIN_Check1 = new DateTime();
                        if (mLocalDS.Rows.Count == 0)
                        {
                            Employee_Punch = "";
                        }
                        else
                        {
                            Employee_Punch = mLocalDS.Rows[0][0].ToString();
                        }
                        if (mLocalDS.Rows.Count != 0)
                        {
                            SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            if (Emp_DS.Rows[intRow]["ShiftType"].ToString().ToUpper() == "GENERAL".ToString().ToUpper())
                            {
                                SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                            }
                            else
                            {
                                SSQL = SSQL + " And ShiftDesc <> 'GENERAL'";
                            }
                            SSQL = SSQL + " Order by ShiftDesc Asc";
                            Shift_Ds1 = objdata.RptEmployeeMultipleDetails(SSQL);
                            if (Shift_Ds1.Rows.Count != 0)
                            {
                                SSQL = "Select * from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";

                                if (Emp_DS.Rows[intRow]["ShiftType"].ToString().ToUpper() == "GENERAL".ToString().ToUpper()) // || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Watch & Ward").ToUpper()) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Manager").ToUpper()))
                                {
                                    SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                                }
                                else
                                {
                                    //SSQL = SSQL + " And ShiftDesc like '%SHIFT%'";
                                }

                                Shift_Ds1 = objdata.RptEmployeeMultipleDetails(SSQL);
                                Shift_Check_blb = false;
                                for (K = 0; K < Shift_Ds1.Rows.Count; K++)
                                {
                                    Start_IN1 = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds1.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds1.Rows[K]["StartIN"].ToString();
                                    End_In1 = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds1.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds1.Rows[K]["EndIN"].ToString();

                                    ShiftdateStartIN_Check1 = Convert.ToDateTime(Start_IN1);
                                    ShiftdateEndIN_Check1 = Convert.ToDateTime(End_In1);
                                    EmpdateIN_Check1 = Convert.ToDateTime(Employee_Punch);
                                    if (EmpdateIN_Check1 >= ShiftdateStartIN_Check1 && EmpdateIN_Check1 <= ShiftdateEndIN_Check1)
                                    {
                                        Shift_Name_Store1 = Shift_Ds1.Rows[K]["ShiftDesc"].ToString();
                                        break;
                                    }
                                }
                            }
                        }


                        //TimeOUT Get
                        if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT3".ToString().ToUpper())
                        {
                            SSQL = "Select Top 1 TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "13:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "10:00' Order by TimeOUT Desc";
                        }
                        else if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT5".ToString().ToUpper())
                        {
                            SSQL = "Select Top 1 TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "17:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "11:00' Order by TimeOUT Desc";
                        }
                        else
                        {
                            if (Check_Previous_Date_S3 == "Yes")
                            {
                                SSQL = "Select Top 1 TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "08:59' Order by TimeOUT Desc";
                            }
                            else
                            {
                                SSQL = "Select Top 1 TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "06:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "04:00' Order by TimeOUT Desc";
                            }
                        }
                        mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);

                        //if (mLocalDS.Rows.Count == 0 && mLocalDS1.Rows.Count == 0)
                        //{
                        //    //Here Out Punch Check
                        //    //SSQL = OutPunch_Get(Machine_ID_Str, Date_Value_Str, Date_Value_Str1, Out_Punch_Date);
                        //    //mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                        //}

                        //Shift Change Check Start
                        //if (mLocalDS.Rows.Count != 0)
                        //{
                        //    InTime_Check = Convert.ToDateTime(mLocalDS.Rows[0]["TimeIN"].ToString());
                        //    InToTime_Check = InTime_Check.AddHours(2);

                        //    InTime_Check = Convert.ToDateTime(string.Format(Convert.ToString(InTime_Check), "HH:mm:ss"));
                        //    InToTime_Check = Convert.ToDateTime(string.Format(Convert.ToString(InToTime_Check), "HH:mm:ss"));

                        //    //Old Time check error for 24 format

                        //    string TimeIN = InTime_Check.ToString();
                        //    string[] TimeIN_Split = TimeIN.Split(' ');
                        //    string TimeIN1 = TimeIN_Split[1].ToString();
                        //    string[] final = TimeIN1.Split(':');
                        //    string Final_IN = "";
                        //    if (Convert.ToInt32(InTime_Check.Hour) >= 10)
                        //    {
                        //        if (Convert.ToInt32(InTime_Check.Minute) >= 10)
                        //        {
                        //            Final_IN = InTime_Check.Hour + ":" + InTime_Check.Minute;
                        //        }
                        //        else
                        //        {
                        //            Final_IN = InTime_Check.Hour + ":0" + InTime_Check.Minute;
                        //        }
                        //    }
                        //    else
                        //    {
                        //        if (Convert.ToInt32(InTime_Check.Minute) >= 10)
                        //        {
                        //            Final_IN = "0" + InTime_Check.Hour + ":" + InTime_Check.Minute;
                        //        }
                        //        else
                        //        {
                        //            Final_IN = "0" + InTime_Check.Hour + ":0" + InTime_Check.Minute;
                        //        }
                        //    }


                        //    string TimeOUT = InToTime_Check.ToString();
                        //    string[] TimeOUT_Split = TimeOUT.Split(' ');
                        //    string TimeOUT1 = TimeOUT_Split[1].ToString();
                        //    string[] final1 = TimeOUT1.Split(':');
                        //    string Final_IN1 = "";
                        //    if (Convert.ToInt32(InToTime_Check.Hour) >= 10)
                        //    {
                        //        if (Convert.ToInt32(InToTime_Check.Minute) >= 10)
                        //        {
                        //            Final_IN1 = InToTime_Check.Hour + ":" + InToTime_Check.Minute;
                        //        }
                        //        else
                        //        {
                        //            Final_IN1 = InToTime_Check.Hour + ":0" + InToTime_Check.Minute;
                        //        }
                        //    }
                        //    else
                        //    {
                        //        if (Convert.ToInt32(InToTime_Check.Minute) >= 10)
                        //        {
                        //            Final_IN1 = "0" + InToTime_Check.Hour + ":" + InToTime_Check.Minute;
                        //        }
                        //        else
                        //        {
                        //            Final_IN1 = "0" + InToTime_Check.Hour + ":0" + InToTime_Check.Minute;
                        //        }
                        //    }
                        //    string Final_IN_Date = InTime_Check.Date.ToString("dd/MM/yyyy");
                        //    string Final_IN_Date1 = InToTime_Check.Date.ToString("dd/MM/yyyy");
                        //    //string[] Night_Time_Check = Final_IN.Split(':');
                        //    ////Two Hours OutTime Check
                        //    //if (Night_Time_Check[0] == "00")
                        //    //{
                        //    //    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                        //    //            " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                        //    //}
                        //    //else
                        //    //{
                        //    //    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                        //    //            " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                        //    //}
                        //    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                        //                " And TimeOUT >='" + Convert.ToDateTime(Final_IN_Date).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN + "' And TimeOUT <='" + Convert.ToDateTime(Final_IN_Date1).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                        //    DS_Time = objdata.RptEmployeeMultipleDetails(SSQL);
                        //    if (DS_Time.Rows.Count != 0)
                        //    {
                        //        //After Out In Time Check
                        //        DateTime OUT_Winth_InTime_Check = Convert.ToDateTime(DS_Time.Rows[0]["TimeOUT"].ToString());
                        //        if (Convert.ToInt32(OUT_Winth_InTime_Check.Hour) >= 10)
                        //        {
                        //            if (Convert.ToInt32(OUT_Winth_InTime_Check.Minute) >= 10)
                        //            {
                        //                Final_IN1 = OUT_Winth_InTime_Check.Hour + ":" + OUT_Winth_InTime_Check.Minute;
                        //            }
                        //            else
                        //            {
                        //                Final_IN1 = OUT_Winth_InTime_Check.Hour + ":0" + OUT_Winth_InTime_Check.Minute;
                        //            }
                        //        }
                        //        else
                        //        {
                        //            if (Convert.ToInt32(OUT_Winth_InTime_Check.Minute) >= 10)
                        //            {
                        //                Final_IN1 = "0" + OUT_Winth_InTime_Check.Hour + ":" + OUT_Winth_InTime_Check.Minute;
                        //            }
                        //            else
                        //            {
                        //                Final_IN1 = "0" + OUT_Winth_InTime_Check.Hour + ":0" + OUT_Winth_InTime_Check.Minute;
                        //            }
                        //        }
                        //        string After_Final_Out_Date1 = OUT_Winth_InTime_Check.Date.ToString("dd/MM/yyyy");

                        //        if (After_Final_Out_Date1 == Date_Value_Str1)
                        //        {
                        //            SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'" +
                        //                   " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                        //        }
                        //        else
                        //        {
                        //            SSQL = "Select TimeIN from LogTime_IN where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                        //            " And TimeIN >='" + Convert.ToDateTime(After_Final_Out_Date1).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                        //        }
                        //        DS_InTime = objdata.RptEmployeeMultipleDetails(SSQL);
                        //        if (DS_InTime.Rows.Count != 0)
                        //        {
                        //            //DataSet Shift_DS_Change = new DataSet();

                        //            DataTable Shift_DS_Change = new DataTable();

                        //            Final_InTime = DS_InTime.Rows[0]["TimeIN"].ToString();
                        //            //Check With IN Time Shift
                        //            SSQL = "Select * from Shift_Mst Where ShiftDesc like '%SHIFT%'";
                        //            SSQL = SSQL + " And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        //            Shift_DS_Change = objdata.RptEmployeeMultipleDetails(SSQL);
                        //            Shift_Check_blb = false;
                        //            for (int k = 0; k < Shift_DS_Change.Rows.Count; k++)
                        //            {
                        //                Shift_Start_Time_Change = Date_Value_Str + " " + Shift_DS_Change.Rows[k]["StartIN"].ToString();
                        //                if (Shift_DS_Change.Rows[k]["EndIN_Days"].ToString() == "1")
                        //                {
                        //                    Shift_End_Time_Change = Date_Value_Str1 + " " + Shift_DS_Change.Rows[k]["EndIN"].ToString();
                        //                }
                        //                else
                        //                {
                        //                    Shift_End_Time_Change = Date_Value_Str + " " + Shift_DS_Change.Rows[k]["EndIN"].ToString();
                        //                }

                        //                ShiftdateStartIN_Change = System.Convert.ToDateTime(Shift_Start_Time_Change);
                        //                ShiftdateEndIN_Change = System.Convert.ToDateTime(Shift_End_Time_Change);

                        //                if (EmpdateIN_Change >= ShiftdateStartIN_Change && EmpdateIN_Change <= ShiftdateEndIN_Change)
                        //                {
                        //                    Final_Shift = Shift_DS_Change.Rows[k]["ShiftDesc"].ToString();
                        //                    Shift_Check_blb = true;
                        //                    break;
                        //                }
                        //                ShiftdateStartIN_Change = System.Convert.ToDateTime(Shift_Start_Time_Change);
                        //                ShiftdateEndIN_Change = System.Convert.ToDateTime(Shift_End_Time_Change);
                        //                EmpdateIN_Change = System.Convert.ToDateTime(Final_InTime);
                        //                if (EmpdateIN_Change >= ShiftdateStartIN_Change && EmpdateIN_Change <= ShiftdateEndIN_Change)
                        //                {
                        //                    Final_Shift = Shift_DS_Change.Rows[k]["ShiftDesc"].ToString();
                        //                    Shift_Check_blb = true;
                        //                    break;
                        //                }
                        //            }
                        //            if (Shift_Check_blb == true)
                        //            {

                        //                //IN Time Query Update
                        //                string Querys = "";
                        //                Querys = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'" +
                        //                " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                        //                mLocalDS = objdata.RptEmployeeMultipleDetails(Querys);

                        //                if (Final_Shift.ToUpper() == "SHIFT2")
                        //                {
                        //                    Querys = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                        //                    " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "13:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "03:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                        //                }
                        //                else
                        //                {
                        //                    Querys = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                        //                            " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "17:40' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";

                        //                }
                        //                mLocalDS1 = objdata.RptEmployeeMultipleDetails(Querys);
                        //            }
                        //            else
                        //            {
                        //                //Get Employee In Time
                        //                SSQL = "Select TimeIN from LogTime_IN where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                        //                " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                        //                mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                        //                //TimeOUT Get
                        //                SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                        //                       " And TimeOUT >'" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                        //                mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                        //            }
                        //        }
                        //        else
                        //        {
                        //            //Get Employee In Time
                        //            SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'" +
                        //                   " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                        //            mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                        //            //TimeOUT Get
                        //            //SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                        //            //      " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                        //            SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                        //            " And TimeOUT >'" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "23:55" + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";

                        //            mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                        //            if (mLocalDS1.Rows.Count == 0)
                        //            {
                        //                SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                        //                " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";

                        //                mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                        //            }

                        //        }
                        //    }
                        //    else
                        //    {
                        //        //Get Employee In Time
                        //        SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'" +
                        //               " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                        //        mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                        //        //TimeOUT Get
                        //        SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                        //              " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                        //        mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                        //    }
                        //}
                        //Shift Change Check End 


                        if (mLocalDS.Rows.Count <= 0)
                        {
                            Time_IN_Str = "";
                            INTime = "";
                        }
                        else
                        {
                            DateTime datetime1 = Convert.ToDateTime(mLocalDS.Rows[0][0].ToString());
                            INTime = datetime1.ToString("hh:mm tt");
                            DataTable DT_MUL_IN = new DataTable();
                            //SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                            //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";

                            SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Previous_Date).ToString("yyyy/MM/dd") + " " + "19:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:45' Order by TimeIN ASC";
                            DT_MUL_IN = objdata.RptEmployeeMultipleDetails(SSQL);
                            if (DT_MUL_IN.Rows.Count != 0)
                            {
                                SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:50' Order by TimeIN ASC";
                                DT_MUL_IN = objdata.RptEmployeeMultipleDetails(SSQL);
                            }
                            else
                            {
                                SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";
                                DT_MUL_IN = objdata.RptEmployeeMultipleDetails(SSQL);
                            }


                            DT_MUL_IN = objdata.RptEmployeeMultipleDetails(SSQL);
                            for (int IN_M = 0; IN_M < DT_MUL_IN.Rows.Count; IN_M++)
                            {
                                DateTime datetime_INM = Convert.ToDateTime(DT_MUL_IN.Rows[IN_M][0].ToString());
                                if (IN_M == 0)
                                {
                                    Multi_IN_Store = datetime_INM.ToString("hh:mm tt");
                                }
                                else
                                {
                                    Multi_IN_Store = Multi_IN_Store + "," + datetime_INM.ToString("hh:mm tt");
                                }
                            }
                            //INTime = string.Format("{0:hh:mm tt}", mLocalDS.Rows[0][0].ToString());
                        }

                        if (mLocalDS1.Rows.Count <= 0)
                        {
                            Time_Out_Str = "";
                            OUTTime = "";
                        }
                        else
                        {
                            DateTime datetime = Convert.ToDateTime(mLocalDS1.Rows[mLocalDS1.Rows.Count - 1][0].ToString());
                            OUTTime = datetime.ToString("hh:mm tt");
                            //TimeOUT Get
                            DataTable DT_MUL_OUT = new DataTable();
                            if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT3".ToString().ToUpper())
                            {
                                SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "13:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "10:00' Order by TimeOUT Asc";
                            }
                            if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT5".ToString().ToUpper())
                            {
                                SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "17:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "11:00' Order by TimeOUT Asc";
                            }
                            else
                            {
                                if (Check_Previous_Date_S3 == "Yes")
                                {
                                    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "08:59' Order by TimeOUT Asc";
                                }
                                else
                                {
                                    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "06:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "04:00' Order by TimeOUT Asc";
                                }

                            }
                            DT_MUL_OUT = objdata.RptEmployeeMultipleDetails(SSQL);

                            for (int IN_O = 0; IN_O < DT_MUL_OUT.Rows.Count; IN_O++)
                            {
                                DateTime datetime_INO = Convert.ToDateTime(DT_MUL_OUT.Rows[IN_O][0].ToString());
                                if (IN_O == 0)
                                {
                                    Multi_OUT_Store = datetime_INO.ToString("hh:mm tt");
                                }
                                else
                                {
                                    Multi_OUT_Store = Multi_OUT_Store + "," + datetime_INO.ToString("hh:mm tt");
                                }
                            }

                            //OUTTime = string.Format(Convert.ToString(datetime), "HH:mm:ss tt");
                            //OUTTime = string.Format("{0:hh:mm tt}", mLocalDS1.Rows[0][0].ToString());

                        }

                        if (mLocalDS.Rows.Count == 0)
                        {
                            Employee_Punch = "";
                        }
                        else
                        {
                            Employee_Punch = mLocalDS.Rows[0][0].ToString();
                        }
                        if (mLocalDS.Rows.Count > 1)
                        {
                            for (int tin = 0; tin < mLocalDS.Rows.Count; tin++)
                            {
                                Time_IN_Str = mLocalDS.Rows[tin][0].ToString();
                                if (mLocalDS1.Rows.Count > tin)
                                {
                                    Time_Out_Str = mLocalDS1.Rows[tin][0].ToString();
                                }
                                else if (mLocalDS1.Rows.Count > mLocalDS.Rows.Count)
                                {
                                    Time_Out_Str = mLocalDS1.Rows[mLocalDS1.Rows.Count - 1][0].ToString();
                                }
                                else
                                {
                                    Time_Out_Str = "";
                                }
                                TimeSpan ts4 = new TimeSpan();
                                ts4 = Convert.ToDateTime(string.Format("{0:hh\\:mm}", Emp_Total_Work_Time_1)).TimeOfDay;
                                if (mLocalDS.Rows.Count <= 0)
                                {
                                    Time_IN_Str = "";
                                }
                                else
                                {
                                    Time_IN_Str = mLocalDS.Rows[tin][0].ToString();
                                }
                                if (Time_IN_Str == "" || Time_Out_Str == "")
                                {
                                    time_Check_dbl = time_Check_dbl;
                                }
                                else
                                {

                                    DateTime date1 = System.Convert.ToDateTime(Time_IN_Str);
                                    DateTime date2 = System.Convert.ToDateTime(Time_Out_Str);
                                    TimeSpan ts = new TimeSpan();
                                    ts = date2.Subtract(date1);

                                    //& ":" & Trim(ts.Minutes)
                                    Total_Time_get = (ts.Hours).ToString();
                                    ts4 = ts4.Add(ts);
                                    Total_Time_get = ts4.Hours.ToString();
                                    //OT Time Get
                                    Emp_Total_Work_Time_1 = (ts4.Hours) + ":" + (ts4.Minutes);
                                    Emp_Total_Work_Time_1 = (ts4.Hours) + ":" + (ts4.Minutes);

                                    if (Left_Val(ts4.Minutes.ToString(), 1) == "-" || Left_Val(ts4.Hours.ToString(), 1) == "-" || Emp_Total_Work_Time_1 == "0:-1")
                                    {
                                        Emp_Total_Work_Time_1 = "00:00";

                                    }
                                    if (Left_Val(Total_Time_get, 1) == "-")
                                    {
                                        date2 = System.Convert.ToDateTime(Time_Out_Str).AddDays(1);
                                        ts = date2.Subtract(date1);
                                        ts = date2.Subtract(date1);
                                        Total_Time_get = (ts.Hours).ToString();
                                        time_Check_dbl = double.Parse(Total_Time_get);
                                        Emp_Total_Work_Time_1 = (ts.Hours) + ":" + (ts.Minutes).ToString();
                                        Time_Minus_Value_Check = Emp_Total_Work_Time_1.Split(':');

                                        if (Left_Val(Time_Minus_Value_Check[0], 1) == "-" || Left_Val(Time_Minus_Value_Check[1], 1) == "-")
                                        {
                                            Emp_Total_Work_Time_1 = "00:00";
                                        }
                                        if (Left_Val(Emp_Total_Work_Time_1, 1) == "0:" || Emp_Total_Work_Time_1 == "0:1" || Emp_Total_Work_Time_1 == "0:-3")
                                        {
                                            Emp_Total_Work_Time_1 = "00:00";
                                        }

                                    }
                                    else
                                    {
                                        //time_Check_dbl = time_Check_dbl + double.Parse(Total_Time_get);
                                        time_Check_dbl = double.Parse(Total_Time_get);
                                    }
                                }

                                //break;

                            }//For End
                        }
                        else
                        {
                            TimeSpan ts4 = new TimeSpan();
                            ts4 = Convert.ToDateTime(string.Format("{0:hh\\:mm}", Emp_Total_Work_Time_1)).TimeOfDay;

                            if (mLocalDS.Rows.Count <= 0)
                            {
                                Time_IN_Str = "";
                            }
                            else
                            {
                                Time_IN_Str = mLocalDS.Rows[0][0].ToString();
                            }
                            for (int tout = 0; tout < mLocalDS1.Rows.Count; tout++)
                            {
                                if (mLocalDS1.Rows.Count <= 0)
                                {
                                    Time_Out_Str = "";
                                }
                                else
                                {
                                    Time_Out_Str = mLocalDS1.Rows[0][0].ToString();
                                }

                                //break;

                            }
                            //Emp_Total_Work_Time
                            if (Time_IN_Str == "" || Time_Out_Str == "")
                            {
                                time_Check_dbl = 0;
                            }
                            else
                            {
                                DateTime date1 = System.Convert.ToDateTime(Time_IN_Str);
                                DateTime date2 = System.Convert.ToDateTime(Time_Out_Str);
                                TimeSpan ts = new TimeSpan();
                                ts = date2.Subtract(date1);
                                ts = date2.Subtract(date1);
                                Total_Time_get = (ts.Hours).ToString();
                                ts4 = ts4.Add(ts);
                                //OT Time Get
                                Emp_Total_Work_Time_1 = (ts4.Hours) + ":" + (ts4.Minutes);
                                Time_Minus_Value_Check = Emp_Total_Work_Time_1.Split(':');

                                if (Left_Val(Time_Minus_Value_Check[0], 1) == "-" || Left_Val(Time_Minus_Value_Check[1], 1) == "-")
                                {
                                    Emp_Total_Work_Time_1 = "00:00";
                                }
                                if (Left_Val(Emp_Total_Work_Time_1, 1) == "0:" || Emp_Total_Work_Time_1 == "0:-1" || Emp_Total_Work_Time_1 == "0:-3")
                                {
                                    Emp_Total_Work_Time_1 = "00:00";
                                }
                                if (Left_Val(Total_Time_get, 1) == "-")
                                {

                                    date2 = System.Convert.ToDateTime(Time_Out_Str).AddDays(1);
                                    ts = date2.Subtract(date1);
                                    ts = date2.Subtract(date1);
                                    Total_Time_get = ts.Hours.ToString();
                                    time_Check_dbl = double.Parse(Total_Time_get);
                                    Emp_Total_Work_Time_1 = (ts.Hours) + ":" + (ts.Minutes);
                                    Time_Minus_Value_Check = Emp_Total_Work_Time_1.Split(':');
                                    if (Left_Val(Time_Minus_Value_Check[0], 1) == "-" || Left_Val(Time_Minus_Value_Check[1], 1) == "-")
                                    {
                                        Emp_Total_Work_Time_1 = "00:00";

                                        time_Check_dbl = 0;
                                    }
                                    if (Left_Val(Emp_Total_Work_Time_1, 1) == "0:" || Emp_Total_Work_Time_1 == "0:-1" || Emp_Total_Work_Time_1 == "0:-3")
                                    {
                                        Emp_Total_Work_Time_1 = "00:00";

                                        time_Check_dbl = 0;
                                    }
                                }
                                else
                                {
                                    time_Check_dbl = double.Parse(Total_Time_get);
                                }
                            }
                        }
                        //Emp_Total_Work_Time

                        //Above 45 Mints Round off
                        string[] Time_Spilit = Emp_Total_Work_Time_1.Split(':');
                        string hours_str = Time_Spilit[0].ToString();
                        string Minuts_str = Time_Spilit[1].ToString();
                        string Final_Hours_Day = "0";

                        string[] Time_Spilit1 = Emp_Total_Work_Time_1.Split(':');
                        string Hrs_Str12 = Time_Spilit1[0].ToString();

                        string Minutes_Str12 = Time_Spilit1[1].ToString();
                        string Minus_Add12 = "0";
                        if (Convert.ToDouble(Minutes_Str12) >= 11 && Convert.ToDouble(Minutes_Str12) <= 20)
                        {
                            Minus_Add12 = "0.25";
                        }
                        if (Convert.ToDouble(Minutes_Str12) >= 21 && Convert.ToDouble(Minutes_Str12) <= 40)
                        {
                            Minus_Add12 = "0.50";
                        }
                        if (Convert.ToDouble(Minutes_Str12) >= 41 && Convert.ToDouble(Minutes_Str12) <= 59)
                        {
                            Minus_Add12 = "1";
                        }
                        Final_Hours_Day = (Convert.ToDecimal(Hrs_Str12) + Convert.ToDecimal(Minus_Add12)).ToString();

                        time_Check_dbl = Convert.ToDouble(Final_Hours_Day);


                        Employee_OUT_PUNCH = Time_Out_Str;

                        //Emp_Total_Work_Time
                        string Emp_Total_Work_Time = "";
                        string Final_OT_Work_Time = "00:00";
                        string Final_OT_Work_Time_Val = "00:00";
                        Emp_Total_Work_Time = Emp_Total_Work_Time_1;
                        //Find Week OFF
                        string Employee_Week_Name = "";
                        string Assign_Week_Name = "";
                        //mLocalDS = Nothing
                        Employee_Week_Name = Convert.ToDateTime(Date_Value_Str).DayOfWeek.ToString();
                        //SSQL = "Select WeekOff from Shiftrrecording where MachineNo='" + OT_Week_OFF_Machine_No + "'";
                        //mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                        //if (mLocalDS.Rows.Count <= 0)
                        //{
                        //    Assign_Week_Name = "";
                        //}
                        //else
                        //{
                        //    //Assign_Week_Name = mLocalDS.Tables(0).Rows(0)(0)
                        //    Assign_Week_Name = "";
                        //}

                        //NFH Days Check Start
                        bool NFH_Day_Check = false;
                        DateTime NFH_Date = new DateTime();
                        DateTime DOJ_Date_Format = new DateTime();
                        String qry_nfh = "Select NFHDate from NFH_Mst where NFHDate=convert(varchar,'" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + "',103)";
                        mLocalDS = objdata.RptEmployeeMultipleDetails(qry_nfh);
                        //If mLocalDS.Tables(0).Rows.Count > 0 Then
                        //    'Date OF Joining Check Start
                        //    If DOJ_Date_Str <> "" Then
                        //        NFH_Date = mLocalDS.Tables(0).Rows(0)("NFHDate")
                        //        DOJ_Date_Format = DOJ_Date_Str
                        //        If DOJ_Date_Format.Date < NFH_Date.Date Then
                        //            'isPresent = True
                        //            NFH_Day_Check = True
                        //            NFH_Days_Count = NFH_Days_Count + 1
                        //        Else
                        //            'Skip
                        //       End If
                        //    Else
                        //        'isPresent = True
                        //        NFH_Day_Check = True
                        //        NFH_Days_Count = NFH_Days_Count + 1
                        //    End If
                        //    'Date OF Joining Check End
                        //End If
                        //NFH Days Check End

                        if (Employee_Week_Name.ToUpper() == Assign_Week_Name.ToUpper())
                        {
                            //Skip
                        }
                        else
                        {
                            //Get Employee Work Time
                            Double Calculate_Attd_Work_Time = 0;
                            Double Calculate_Attd_Work_Time_half = 0;
                            if (SessionLcode.ToString().ToUpper() == "PRECOT - H".ToString().ToUpper())
                            {
                                Calculate_Attd_Work_Time_half = 3.0;
                                Calculate_Attd_Work_Time = 5.49;
                            }
                            else
                            {
                                Calculate_Attd_Work_Time_half = 4.0;
                                Calculate_Attd_Work_Time = 7.0;
                            }



                            string Wages_Name_Check = "";
                            DataTable MDS_DS = new DataTable();
                            SSQL = "Select * from Employee_MST where MachineID='" + OT_Week_OFF_Machine_No + "' and CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            MDS_DS = objdata.RptEmployeeMultipleDetails(SSQL);
                            if (MDS_DS.Rows.Count != 0)
                            {
                                Wages_Name_Check = MDS_DS.Rows[0]["Wages"].ToString();
                            }
                            //if(((Wages_Name_Check).ToUpper()== ("STAFF")) || ((Wages_Name_Check).ToUpper() == ("Watch & Ward").ToUpper()) || ((Wages_Name_Check).ToUpper()== ("Manager").ToUpper()))
                            //{
                            //    Calculate_Attd_Work_Time = 8;
                            //}
                            //else
                            //{
                            //    Calculate_Attd_Work_Time = 8;
                            //}

                            string Employee_Work_Time = "0.0";
                            string[] Timing_Spilit = Emp_Total_Work_Time_1.Split(':');
                            Employee_Work_Time = Timing_Spilit[0].ToString() + "." + Timing_Spilit[1].ToString();
                            halfPresent = "0"; //Half Days Calculate Start
                                               //if (time_Check_dbl >= Calculate_Attd_Work_Time_half && time_Check_dbl < Calculate_Attd_Work_Time)
                            if (Convert.ToDouble(Employee_Work_Time) >= Calculate_Attd_Work_Time_half && Convert.ToDouble(Employee_Work_Time) < Calculate_Attd_Work_Time)
                            {
                                isPresent = true;
                                halfPresent = "1";
                            }
                            //Half Days Calculate End
                            //if (time_Check_dbl >= Calculate_Attd_Work_Time)
                            if (Convert.ToDouble(Employee_Work_Time) >= Calculate_Attd_Work_Time)
                            {
                                isPresent = true;
                                halfPresent = "0";
                            }
                        }

                        //Shift Check Code Start
                        DataTable Shift_Ds = new DataTable();
                        string Start_IN = "";
                        string End_In = "";
                        string Shift_Name_Store = "";
                        bool Shift_Check_blb_Check = false;

                        DateTime ShiftdateStartIN_Check = new DateTime();
                        DateTime ShiftdateEndIN_Check = new DateTime();
                        DateTime EmpdateIN_Check = new DateTime();
                        //if( isPresent == true)
                        //{
                        //    Shift_Check_blb_Check = false;
                        //    if((Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("STAFF")) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper()== ("Watch & Ward")))
                        //    {
                        //        Employee_Shift_Name_DB = "GENERAL";
                        //    }
                        //    else
                        //    {

                        //        //Shift Master Check Code Start
                        //        SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ShiftDesc <> 'GENERAL' Order by ShiftDesc Asc";
                        //        Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                        //        if(Shift_Ds.Rows.Count != 0 )
                        //        {
                        //            SSQL = "Select * from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ShiftDesc like '%SHIFT%'";
                        //            Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                        //            Shift_Check_blb = false;
                        //            for(K = 0;K < Shift_Ds.Rows.Count;K++)
                        //            {
                        //                Start_IN = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["StartIN"].ToString();
                        //                End_In = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["EndIN"].ToString();

                        //                ShiftdateStartIN_Check = Convert.ToDateTime(Start_IN);
                        //                ShiftdateEndIN_Check = Convert.ToDateTime(End_In);
                        //                EmpdateIN_Check = Convert.ToDateTime(Employee_Punch);
                        //                if(EmpdateIN_Check >= ShiftdateStartIN_Check && EmpdateIN_Check <= ShiftdateEndIN_Check)
                        //                {
                        //                    Employee_Shift_Name_DB = Shift_Ds.Rows[K]["ShiftDesc"].ToString();
                        //                    Shift_Check_blb_Check = true ;
                        //                    break;
                        //                }
                        //            }
                        //            if(Shift_Check_blb_Check == false)
                        //            {
                        //                Employee_Shift_Name_DB = "No Shift";
                        //            }
                        //        }
                        //        else
                        //        {
                        //            Employee_Shift_Name_DB = "No Shift";
                        //        }
                        //        //Shift Master Check Code End

                        //    }
                        //}
                        //else
                        //{
                        //    Shift_Name_Store = "No Shift";
                        //}



                        if (Time_IN_Str != "")
                        {
                            Shift_Check_blb_Check = false;
                            //if ((Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("STAFF")) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Watch & Ward").ToUpper()) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() ==("Manager").ToUpper()))
                            //{
                            //    Employee_Shift_Name_DB = "GENERAL";
                            //}
                            //else
                            //{

                            //Shift Master Check Code Start
                            //SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ShiftDesc <> 'GENERAL' Order by ShiftDesc Asc";

                            SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            if (Emp_DS.Rows[intRow]["ShiftType"].ToString().ToUpper() == "GENERAL".ToString().ToUpper())
                            {
                                SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                            }
                            else
                            {
                                SSQL = SSQL + " And ShiftDesc <> 'GENERAL'";
                            }
                            SSQL = SSQL + " Order by ShiftDesc Asc";
                            Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                            if (Shift_Ds.Rows.Count != 0)
                            {
                                SSQL = "Select * from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'"; //And ShiftDesc like '%SHIFT%'";
                                                                                                                                           //if ((Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("STAFF")) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Watch & Ward").ToUpper()) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Manager").ToUpper()))
                                                                                                                                           //{
                                                                                                                                           //    SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                                                                                                                                           //}
                                                                                                                                           //else
                                                                                                                                           //{
                                                                                                                                           //    SSQL = SSQL + " And ShiftDesc like '%SHIFT%'";
                                                                                                                                           //}

                                if (Emp_DS.Rows[intRow]["ShiftType"].ToString().ToUpper() == "GENERAL".ToString().ToUpper()) // || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Watch & Ward").ToUpper()) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Manager").ToUpper()))
                                {
                                    SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                                }
                                else
                                {
                                    //SSQL = SSQL + " And ShiftDesc like '%SHIFT%'";
                                }

                                Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                                Shift_Check_blb = false;
                                for (K = 0; K < Shift_Ds.Rows.Count; K++)
                                {
                                    Start_IN = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["StartIN"].ToString();
                                    End_In = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["EndIN"].ToString();

                                    ShiftdateStartIN_Check = Convert.ToDateTime(Start_IN);
                                    ShiftdateEndIN_Check = Convert.ToDateTime(End_In);
                                    EmpdateIN_Check = Convert.ToDateTime(Employee_Punch);
                                    if (EmpdateIN_Check >= ShiftdateStartIN_Check && EmpdateIN_Check <= ShiftdateEndIN_Check)
                                    {
                                        Employee_Shift_Name_DB = Shift_Ds.Rows[K]["ShiftDesc"].ToString();
                                        Shift_Check_blb_Check = true;
                                        break;
                                    }
                                }
                                if (Shift_Check_blb_Check == false)
                                {
                                    Employee_Shift_Name_DB = "No Shift";
                                }
                            }
                            else
                            {
                                Employee_Shift_Name_DB = "No Shift";
                            }
                            //Shift Master Check Code End

                            //}
                        }
                        else
                        {
                            Shift_Name_Store = "No Shift";
                            Employee_Shift_Name_DB = "No Shift";
                        }

                        //Shift Check Code End



                        string ShiftType = "";
                        string Pre_Abs = "";
                        if (isPresent == true)
                        {

                            if (Employee_Shift_Name_DB != "No Shift")
                            {
                                ShiftType = "Proper";

                                if (halfPresent == "1")
                                {
                                    Pre_Abs = "Half Day";
                                }
                                else
                                {
                                    Pre_Abs = "Present";
                                }

                            }
                            else
                            {
                                ShiftType = "Mismatch";

                                if (halfPresent == "1")
                                {
                                    Pre_Abs = "Half Day";
                                }
                                else
                                {
                                    Pre_Abs = "Present";
                                }

                            }

                        }
                        else
                        {

                            if (INTime == "" && OUTTime == "")
                            {
                                ShiftType = "Leave";
                                Employee_Shift_Name_DB = "Leave";
                                Pre_Abs = "Leave";

                            }
                            else if (INTime == "")
                            {
                                if (OUTTime != "")
                                {
                                    ShiftType = "Improper";
                                }
                                Pre_Abs = "Absent";

                            }
                            else if (OUTTime == "")
                            {
                                if (INTime != "")
                                {
                                    ShiftType = "Improper";
                                }
                                Pre_Abs = "Absent";

                            }
                            else if (INTime != "" && OUTTime != "")
                            {
                                ShiftType = "Absent";
                                Pre_Abs = "Absent";

                            }
                        }

                        //LateIN & EarlyOUT Check by Selva
                        string LateIN = "";
                        string EarlyOUT = "";
                        string EmpIN = "";
                        string EmpOUT = "";
                        string StartOUT = "";
                        string EndOUT = "";

                        if (Time_IN_Str != "")
                        {



                            DateTime ShiftStartOUT_Check;
                            DateTime ShiftEndOUT_Check;
                            DateTime EmpdateOUT_Check;

                            SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And ShiftDesc = '" + Employee_Shift_Name_DB + "'";
                            SSQL = SSQL + " Order by ShiftDesc Asc";
                            Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                            if (Shift_Ds.Rows.Count != 0)
                            {
                                SSQL = "Select * from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'"; //And ShiftDesc like '%SHIFT%'";
                                SSQL = SSQL + " And ShiftDesc = '" + Employee_Shift_Name_DB + "'";

                                Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                                Shift_Check_blb = false;
                                for (K = 0; K < Shift_Ds.Rows.Count; K++)
                                {
                                    //  Start_IN = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["StartIN"].ToString();
                                    End_In = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["StartTime"].ToString();

                                    ShiftdateEndIN_Check = Convert.ToDateTime(End_In);

                                    EmpdateIN_Check = Convert.ToDateTime(Employee_Punch);
                                    if (EmpdateIN_Check > ShiftdateEndIN_Check)
                                    {
                                        TimeSpan ts;
                                        ts = EmpdateIN_Check - ShiftdateEndIN_Check;
                                        LateIN = ts.Hours.ToString("00") + ":" + ts.Minutes.ToString("00");
                                        Shift_Check_blb = true;
                                        break;
                                    }

                                }
                                if ((Employee_Shift_Name_DB != "No Shift" && Employee_OUT_PUNCH != ""))
                                {
                                    SSQL = "";
                                    SSQL = "Select * from Shift_mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " and ShiftDesc='" + Employee_Shift_Name_DB + "'";
                                    DataTable dt_ = new DataTable();
                                    dt_ = objdata.RptEmployeeMultipleDetails(SSQL);
                                    if (dt_.Rows.Count > 0)
                                    {
                                        //  Start_IN = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[0]["StartIN"].ToString();
                                        //  End_In = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[0]["EndIN"].ToString();
                                        StartOUT = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(dt_.Rows[0]["StartOUT_Days"])).ToString("dd/MM/yyyy") + " " + dt_.Rows[0]["EndTime"].ToString();
                                        //   EndOUT = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndOUT_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[0]["EndOUT"].ToString();
                                        EmpdateOUT_Check = Convert.ToDateTime(Employee_OUT_PUNCH);
                                        ShiftStartOUT_Check = Convert.ToDateTime(StartOUT);

                                        if (EmpdateOUT_Check < ShiftStartOUT_Check)
                                        {
                                            TimeSpan ts;
                                            ts = ShiftStartOUT_Check - EmpdateOUT_Check;
                                            EarlyOUT = ts.Hours.ToString("00") + ":" + ts.Minutes.ToString("00");
                                            Shift_Check_blb = true;
                                            //break;
                                        }
                                    }

                                }
                            }
                        }


                        //Week OF Day Check
                        bool Check_Week_Off_DOJ = false;
                        string Attn_Date_Day = DateTime.Parse(Date_Value_Str).DayOfWeek.ToString();
                        if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())
                        {

                            //'Check DOJ Date to Report Date
                            DateTime Week_Off_Date;
                            DateTime WH_DOJ_Date_Format;

                            if (((Emp_DS.Rows[intRow]["Wages"].ToString().Trim().ToUpper()) == ("STAFF").ToUpper()) || ((Emp_DS.Rows[intRow]["Wages"].ToString().Trim().ToUpper()) == ("Watch & Ward").ToUpper()))
                            {
                                if (DOJ_Date_Str == "")
                                {
                                    Week_Off_Date = Convert.ToDateTime(Date_Value_Str); //Report Date
                                    WH_DOJ_Date_Format = Convert.ToDateTime(DOJ_Date_Str);
                                    if (WH_DOJ_Date_Format <= Week_Off_Date)
                                    {
                                        Check_Week_Off_DOJ = true;
                                    }
                                    else
                                    {
                                        Check_Week_Off_DOJ = false;
                                    }
                                }
                                else
                                {
                                    Check_Week_Off_DOJ = true;
                                }
                            }
                            else
                            {
                                Check_Week_Off_DOJ = true;
                            }

                            Month_WH_Count = Month_WH_Count + 1;
                            if (isPresent == true)
                            {
                                if (NFH_Day_Check == false)
                                {
                                    if (halfPresent == "1")
                                    {
                                        Present_WH_Count = Convert.ToDecimal(Convert.ToDouble(Present_WH_Count) + (0.5));
                                    }
                                    else if (halfPresent == "0")
                                    {
                                        Present_WH_Count = Present_WH_Count + 1;
                                    }
                                }
                            }

                        }

                        if (isPresent == true)
                        {
                            if (halfPresent == "1")
                            {
                                Present_Count = Convert.ToDecimal(Convert.ToDouble(Present_Count) + (0.5));
                            }
                            else if (halfPresent == "0")
                            {
                                Present_Count = Present_Count + 1;
                            }
                        }
                        else
                        {
                            Appsent_Count = Appsent_Count + 1;
                        }
                        //'colIndex += shiftCount
                        //intK += 1


                        //OT Hrs Checking
                        string OT_Hrs_Save = "0";
                        string HRS_Eligible_Checking = "0";
                        if (Emp_DS.Rows[intRow]["OTEligible"].ToString().ToUpper() == "Yes".ToString().ToUpper())
                        {
                            string[] Hrs_Spilit1 = Emp_Total_Work_Time_1.Split(':');
                            string Hrs_Str1 = Hrs_Spilit1[0].ToString();
                            if (Convert.ToDecimal(time_Check_dbl) >= Convert.ToDecimal(9))
                            {
                                string Minutes_Str1 = Hrs_Spilit1[1].ToString();
                                string Minus_Add1 = "0";
                                string Final_Hours1 = "0";
                                if (Convert.ToDouble(Minutes_Str1) >= 11 && Convert.ToDouble(Minutes_Str1) <= 20)
                                {
                                    Minus_Add1 = "0.25";
                                }
                                if (Convert.ToDouble(Minutes_Str1) >= 21 && Convert.ToDouble(Minutes_Str1) <= 40)
                                {
                                    Minus_Add1 = "0.50";
                                }
                                if (Convert.ToDouble(Minutes_Str1) >= 41 && Convert.ToDouble(Minutes_Str1) <= 59)
                                {
                                    Minus_Add1 = "1";
                                }

                                Final_Hours1 = ((Convert.ToDecimal(time_Check_dbl) - Convert.ToDecimal(8)) + Convert.ToDecimal(Minus_Add1)).ToString();
                                OT_Hrs_Save = Final_Hours1;
                            }
                        }

                        //OT Hours Save Table
                        //Attendance Status
                        if (Pre_Abs == "Half Day")
                        {
                            Shift_Off_Status = "1";
                        }
                        else if (Pre_Abs == "Half Day" && Employee_Shift_Name_DB == "No Shift")
                        {
                            Shift_Off_Status = "2";
                        }
                        else
                        {
                            Shift_Off_Status = "3";
                        }

                        if (Pre_Abs == "Present" || Pre_Abs == "Half Day")
                        {
                            Attn_Status = "P";
                        }
                        else
                        {
                            Attn_Status = "A";
                        }

                        if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())
                        {
                            Attn_Status = "WO";
                        }

                        SSQL = "Select * from  Leave_Register_Mst where EmpNo = '" + Machine_ID_Str + "' and CompCode = '" + SessionCcode + "' and LocCode = '" + SessionLcode + "' and LeaveStatus = '3'";
                        SSQL += " And Convert(datetime,'" + Convert.ToDateTime(Date_Value_Str).ToString("dd/MM/yyyy") + "',103) between convert(datetime, FromDate,103) and convert(datetime, ToDate,103)";
                        DataTable dt_leave = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (dt_leave.Rows.Count > 0)
                        {
                            Attn_Status = dt_leave.Rows[0]["LOP"].ToString();
                        }

                        SSQL = "Select * from Onduty_Mst where Convert(datetime,'" + Convert.ToDateTime(Date_Value_Str).ToString("dd/MM/yyyy") + "',103) between convert(datetime,ONDutyFromDate,103)";
                        SSQL = SSQL + " and convert(datetime,ONDutyToDate,103) and Status='3' and TokenNo='" + Machine_ID_Str + "'";
                        DataTable DT_O = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (DT_O.Rows.Count > 0)
                        {
                            if (DT_O.Rows[0]["WorkType"].ToString() == "Work From Home")
                            {
                                Attn_Status = "WFH";
                            }
                            else if (DT_O.Rows[0]["WorkType"].ToString() == "Work On Holiday")
                            {
                                Attn_Status = "WOH";
                            }
                            else
                            {
                                Attn_Status = "OD";
                            }
                        }

                        SSQL = "Select * from MstPermission where EmpNo = '" + Machine_ID_Str + "' and Convert(date,FDate,103)=CONVERT(Datetime,'" + Date_Value_Str + "',103)";
                        SSQL = SSQL + " and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and Status='3'";

                        DataTable DT_P = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (DT_P.Rows.Count > 0)
                        {
                            Attn_Status = "P";
                        }

                        SSQL = "Select * from NFH_Mst where CONVERT(date,Datestr,103) >= CONVERT(date,'" + Date_Value_Str + "',103) and CONVERT(date,Datestr,103) <= CONVERT(date,'" + Date_Value_Str + "',103)";
                        SSQL += " And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        DataTable NFH = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (NFH.Rows.Count > 0)
                        {
                            Attn_Status = "H";
                        }


                        //string SSQL = "";
                        DataTable DT_Check = new DataTable();
                        DataTable mDataSet = new DataTable();
                        //Update Employee Worked_Days


                        //SSQL = "Delete from LogTime_Days where MachineID='" + Get_Machine_ID + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Attn_Date_Str='" + Date_Value_Str + "'";
                        //objdata.RptEmployeeMultipleDetails(SSQL);

                        SSQL = " Select * from OTHours where trandate='" + Date_Value_Str + "' and TokenNo='" + Emp_DS.Rows[intRow]["ExistingCode"] + "' and status='3' and CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
                        DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (DT_Check.Rows.Count == 0)
                        {

                            SSQL = " Select * from OTHours where trandate='" + Date_Value_Str + "' and TokenNo='" + Emp_DS.Rows[intRow]["ExistingCode"] + "' and CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
                            DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                            if (DT_Check.Rows.Count > 0)
                            {
                                string status = DT_Check.Rows[0]["Status"].ToString();
                                if (status == "0")
                                {
                                    SSQL = "Delete from OTHours where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "' And TranDate='" + Date_Value_Str + "' and TokenNo='" + Emp_DS.Rows[intRow]["ExistingCode"] + "'";
                                    objdata.RptEmployeeMultipleDetails(SSQL);

                                    if (OT_Hrs_Save != "0")
                                    {
                                        SSQL = "Insert Into OTHours(Ccode,Lcode,EmpName,Dept,TokenNo,InTime,OutTime,OTHrs,TranDate,Status,SubSection) Values('" + SessionCcode + "',";
                                        SSQL = SSQL + " '" + SessionLcode + "','" + Emp_DS.Rows[intRow]["FirstName"] + "','" + Emp_DS.Rows[intRow]["DeptName"] + "','" + Emp_DS.Rows[intRow]["ExistingCode"] + "','" + INTime + "','" + OUTTime + "',";
                                        SSQL = SSQL + " '" + OT_Hrs_Save + "','" + Date_Value_Str + "','" + status + "','" + Emp_DS.Rows[intRow]["SubSection_Name"].ToString() + "')";
                                        objdata.RptEmployeeMultipleDetails(SSQL);
                                    }
                                }

                            }
                            else
                            {
                                if (OT_Hrs_Save != "0")
                                {
                                    SSQL = "Insert Into OTHours(Ccode,Lcode,EmpName,Dept,TokenNo,InTime,OutTime,OTHrs,TranDate,Status,SubSection) Values('" + SessionCcode + "',";
                                    SSQL = SSQL + " '" + SessionLcode + "','" + Emp_DS.Rows[intRow]["FirstName"] + "','" + Emp_DS.Rows[intRow]["DeptName"] + "','" + Emp_DS.Rows[intRow]["ExistingCode"] + "','" + INTime + "','" + OUTTime + "',";
                                    SSQL = SSQL + " '" + OT_Hrs_Save + "','" + Date_Value_Str + "','0','" + Emp_DS.Rows[intRow]["SubSection_Name"].ToString() + "')";
                                    objdata.RptEmployeeMultipleDetails(SSQL);
                                }
                            }
                        }
                        SSQL = "Insert Into LogTime_Days(CompCode,LocCode,MachineID,ExistingCode,FirstName,LastName,DeptName,";
                        SSQL = SSQL + "Designation,DOJ,Wages,Present,Wh_Check,Wh_Count,Wh_Present_Count,Shift,Total_Hrs,Attn_Date_Str,Attn_Date,";
                        SSQL = SSQL + "TimeIN,TimeOUT,Total_Hrs1,TypeName,Present_Absent,Division,Multi_IN,Multi_OUT,OT_Hrs,LateIN,EarlyOUT,Attn_Status,EntryStatus,ShiftOffStatus)";
                        SSQL = SSQL + " Values('" + SessionCcode + "','" + SessionLcode + "','" + Get_Machine_ID + "','" + Emp_DS.Rows[intRow]["ExistingCode"] + "',";
                        SSQL = SSQL + "'" + Emp_DS.Rows[intRow]["FirstName"] + "','" + Emp_DS.Rows[intRow]["LastName"] + "',";
                        SSQL = SSQL + "'" + Emp_DS.Rows[intRow]["DeptName"] + "','" + Emp_DS.Rows[intRow]["Designation"] + "',";
                        SSQL = SSQL + "'" + Emp_DS.Rows[intRow]["DOJ"] + "','" + Emp_DS.Rows[intRow]["Wages"] + "','" + Present_Count + "','" + Check_Week_Off_DOJ + "',";
                        SSQL = SSQL + "'" + Month_WH_Count + "','" + Present_WH_Count + "','" + Employee_Shift_Name_DB + "','" + time_Check_dbl + "','" + Date_Value_Str + "','" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + "',";
                        SSQL = SSQL + "'" + INTime + "','" + OUTTime + "','" + Emp_Total_Work_Time_1 + "','" + ShiftType + "','" + Pre_Abs + "','" + Emp_DS.Rows[intRow]["Division"].ToString() + "','" + Multi_IN_Store + "','" + Multi_OUT_Store + "','" + OT_Hrs_Save + "','" + LateIN + "','" + EarlyOUT + "',";
                        SSQL = SSQL + "'" + Attn_Status + "','Automatic','" + Shift_Off_Status + "')";
                        objdata.RptEmployeeMultipleDetails(SSQL);


                        //Log_ImproperDays
                        //if (ShiftType.ToUpper().ToString() == "Improper".ToUpper().ToString())
                        //{
                        //    SSQL = "Select * from Log_ImproperDays where MachineID='" + Get_Machine_ID + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Attn_Date_Str='" + Date_Value_Str + "'";
                        //    mDataSet = objdata.RptEmployeeMultipleDetails(SSQL);
                        //    if (mDataSet.Rows.Count != 0)
                        //    {
                        //        SSQL = "Delete from Log_ImproperDays where MachineID='" + Get_Machine_ID + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Attn_Date_Str='" + Date_Value_Str + "'";
                        //        objdata.RptEmployeeMultipleDetails(SSQL);
                        //    }
                        //    SSQL = "Insert Into Log_ImproperDays(CompCode,LocCode,MachineID,ExistingCode,Attn_Date_Str,TimeIN,TimeOUT,Total_Hrs1,TypeName,Total_Hrs) Values('" + SessionCcode + "','" + SessionLcode + "',";
                        //    SSQL = SSQL + "'" + Get_Machine_ID + "','" + Emp_DS.Rows[intRow]["ExistingCode"] + "','" + Date_Value_Str + "','" + INTime + "','" + OUTTime + "','" + Emp_Total_Work_Time_1 + "',";
                        //    SSQL = SSQL + "'" + ShiftType + "','" + time_Check_dbl + "')";
                        //    objdata.RptEmployeeMultipleDetails(SSQL);
                        //}


                        Present_Count = 0;
                        Check_Week_Off_DOJ = false;
                        Month_WH_Count = 0;
                        Present_WH_Count = 0;
                        Employee_Shift_Name_DB = "No Shift";
                        //'Employee_Shift_Name_DB
                        //'Final_Count = Present_Count
                        //'Month_WH_Count
                        //'Present_WH_Count
                        //'time_Check_dbl
                    }

                    intI += 1;
                    Total_Days_Count = 0;
                    Final_Count = 0;
                    Appsent_Count = 0;
                    Present_Count = 0;
                    //Month_WH_Count = 0;
                    Present_WH_Count = 0;
                    NFH_Days_Count = 0;
                    NFH_Days_Present_Count = 0;
                }
            }
        }
        catch (Exception ex)
        {
            lblDwnCmpltd.Text = ex.Message.ToString();
            ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "script", "ProgressBarHide();", true);
        }
    }


    public void Get_Working_Days_Save_DB(string Get_Machine_ID, string Get_Punching_Date1, string Get_Punching_Date2)
    {
        try
        {
            long Random_No_Fixed = 1;
            DateTime Date1 = Convert.ToDateTime(Get_Punching_Date1);
            DateTime Date2 = Convert.ToDateTime(Get_Punching_Date2);

            int daycount = (int)((Date2 - Date1).TotalDays);
            int daysAdded = daycount + 1;

            int intI;
            int intK;
            int intCol;
            string Fin_Year = "";
            string Months_Full_Str = "";
            string Date_Col_Str = "";
            int Month_Int = 1;
            string Spin_Machine_ID_Str = "";

            string[] Time_Minus_Value_Check;

            DataTable mLocalDS = new DataTable();

            DataTable mLocalDS1 = new DataTable();

            //Attn_Flex Col Add Var
            string[] Att_Date_Check;
            string Att_Already_Date_Check;
            string Att_Year_Check = "";
            int Month_Name_Change;
            string halfPresent = "0";
            int EPay_Total_Days_Get = 0;
            intCol = 4;
            Month_Name_Change = 1;


            EPay_Total_Days_Get = 1;

            intI = 2;
            intK = 1;

            bool ErrFlag = false;


            DataTable Emp_DS = new DataTable();

            SSQL = "Select * from Employee_Mst where CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "'";
            SSQL = SSQL + " And MachineID='" + Get_Machine_ID + "'";
            Emp_DS = objdata.RptEmployeeMultipleDetails(SSQL);

            if (Emp_DS.Rows.Count > 0)
            {
                ErrFlag = false;
            }
            else
            {
                ErrFlag = true;
            }
            if (!ErrFlag)
            {

                for (int intRow = 0; intRow < Emp_DS.Rows.Count; intRow++)
                {
                    intK = 1;

                    string Emp_Total_Work_Time_1 = "00:00";
                    //Get Employee Week OF DAY
                    DataTable DS_WH = new DataTable();
                    string Emp_WH_Day;
                    string DOJ_Date_Str;
                    string MachineID1 = Emp_DS.Rows[intRow]["MachineID"].ToString();

                    DOJ_Date_Str = Emp_DS.Rows[intRow]["DOJ"].ToString();

                    int colIndex = intK;
                    string DayofWeekName = "";
                    decimal Weekoff_Count = 0;
                    isPresent = false;
                    bool isWHPresent = false;
                    decimal Present_Count = 0;
                    decimal Present_WH_Count = 0;
                    int Appsent_Count = 0;
                    decimal Final_Count = 0;
                    decimal Total_Days_Count = 0;
                    string Already_Date_Check;
                    int Days_Insert_RowVal = 0;
                    decimal FullNight_Shift_Count = 0;
                    int NFH_Days_Count = 0;
                    decimal NFH_Days_Present_Count = 0;
                    Already_Date_Check = "";
                    string Year_Check = "";
                    string Time_IN_Str = "";
                    string Time_Out_Str = "";
                    int g = 1;

                    double OT_Time;

                    OT_Time = 0;

                    string INTime = "";
                    string Multi_IN_Store = "";
                    string Multi_OUT_Store = "";
                    string OUTTime = "";

                    for (intCol = 0; (intCol <= (daysAdded - 1)); intCol++)
                    {

                        Emp_Total_Work_Time_1 = "00:00";
                        string Machine_ID_Str = "";
                        string OT_Week_OFF_Machine_No;
                        string Date_Value_Str = "";
                        string Total_Time_get = "";
                        string Final_OT_Work_Time_1 = "";
                        string Attn_Status = "";
                        string LeaveTaken = "0";
                        string Hours = "0";
                        string Shift_Off_Status = "";
                        //DataSet mLocalDS = new DataSet();

                        //DataTable mLocalDS = new DataTable();

                        decimal Month_WH_Count = 0;
                        int j = 0;
                        double time_Check_dbl = 0;
                        string Date_Value_Str1 = "";
                        string Employee_Shift_Name_DB = "No Shift";
                        isPresent = false;
                        isWHPresent = false;

                        //Shift Change Check Variable Declaration Start
                        DateTime InTime_Check = new DateTime();
                        DateTime InToTime_Check = new DateTime();
                        TimeSpan InTime_TimeSpan;
                        string From_Time_Str = "";
                        string To_Time_Str = "";
                        //DataSet DS_InTime = new DataSet();
                        DataTable DS_Time = new DataTable();
                        //DataSet DS_Time = new DataSet();
                        DataTable DS_InTime = new DataTable();
                        DateTime EmpdateIN_Change = new DateTime();
                        DataTable InsertData = new DataTable();
                        string Final_InTime = "";
                        string Final_OutTime = "";
                        string Final_Shift = "";

                        int K = 0;
                        bool Shift_Check_blb = false;
                        string Shift_Start_Time_Change;
                        string Shift_End_Time_Change;
                        string Employee_Time_Change = "";
                        DateTime ShiftdateStartIN_Change = new DateTime();
                        DateTime ShiftdateEndIN_Change = new DateTime();

                        //Shift Change Check Variable Declaration End
                        string Employee_Punch = "";
                        string Employee_OUT_PUNCH = "";
                        Spin_Machine_ID_Str = Emp_DS.Rows[intRow]["MachineID"].ToString();

                        if (Spin_Machine_ID_Str == "1015")
                        {
                            Spin_Machine_ID_Str = "1015";
                        }

                        Machine_ID_Str = Emp_DS.Rows[intRow]["MachineID"].ToString();//UTF8Encryption()
                                                                                     //Machine_ID_Str = Emp_DS.Rows[intRow]["MachineID_Encrypt"].ToString();
                        OT_Week_OFF_Machine_No = Emp_DS.Rows[intRow]["MachineID"].ToString();
                        Date_Value_Str = Convert.ToDateTime(Get_Punching_Date1).AddDays(intCol).ToShortDateString();
                        Date_Value_Str1 = Convert.ToDateTime(Date_Value_Str).AddDays(1).ToShortDateString();

                        string Out_Punch_Date = Convert.ToDateTime(Get_Punching_Date1).AddDays(-1).ToShortDateString();
                        string Previous_Date = Convert.ToDateTime(Date_Value_Str).AddDays(-1).ToShortDateString();


                        //Weekly off upload table check
                        DateTime da = Convert.ToDateTime(Date_Value_Str.ToString());
                        string UploadMonth = da.ToString("MMMM");
                        string UploadYear = da.Year.ToString();
                        DataTable DT_WH_UP = new DataTable();
                        SSQL = "Select * from Mstweekoff_Upload_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And EmpNo='" + Emp_DS.Rows[intRow]["MachineID"].ToString() + "' And Month='" + UploadMonth + "' And Year='" + UploadYear + "'";
                        DT_WH_UP = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (DT_WH_UP.Rows.Count != 0)
                        {
                            Emp_WH_Day = DT_WH_UP.Rows[0]["Weekoff"].ToString();
                        }
                        else
                        {
                            Emp_WH_Day = Emp_DS.Rows[intRow]["WeekOff"].ToString();
                        }


                        //TimeIN Get

                        Multi_IN_Store = "";
                        Multi_OUT_Store = "";
                        string Check_Previous_Date_S3 = "No";
                        Automatic_Status_Str = "Automatic";

                        //SSQL = "Select Top 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                        //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";
                        //mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                        //check with Previous Day Shift3
                        SSQL = "Select Top 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Previous_Date).ToString("yyyy/MM/dd") + " " + "19:00' ";
                        SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:45' Order by TimeIN ASC";

                        mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (mLocalDS.Rows.Count != 0)
                        {
                            SSQL = "Select Top 1 TimeOut from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And TimeOut >='" + Convert.ToDateTime(Previous_Date).ToString("yyyy/MM/dd") + " " + "11:00' ";
                            SSQL = SSQL + " And TimeOut <='" + Convert.ToDateTime(Previous_Date).ToString("yyyy/MM/dd") + " " + "01:59' Order by TimeOut ASC";
                            mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (mLocalDS.Rows.Count == 0)
                            {
                                Check_Previous_Date_S3 = "Yes";

                                // 1st IN and 1st Out Method  24072023
                                //SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' ";
                                //SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:50' Order by TimeIN ASC";

                                SSQL = "Select Top 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' ";
                                SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:50' Order by TimeIN ASC";

                                mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                                //Old
                                //SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "11:30' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "06:30' Order by TimeIN ASC";
                                //mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                            }
                            else
                            {
                                // 1st IN and 1st Out Method  24072023
                                //SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' ";
                                //SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";

                                SSQL = "Select Top 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' ";
                                SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";

                                mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                            }
                        }
                        else
                        {
                            // 1st IN and 1st Out Method  24072023
                            //SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                            //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' And ";
                            //SSQL = SSQL + " TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";


                            SSQL = "Select Top 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' And ";
                            SSQL = SSQL + " TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";

                            mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                        }

                        if (Machine_ID_Str == "HqkNX5fl7DFCIm9t/Zq5Fw==")
                        {
                            Machine_ID_Str = "HqkNX5fl7DFCIm9t/Zq5Fw==";
                        }

                        ///Shift Check And Out Query Change
                        DataTable Shift_Ds1 = new DataTable();
                        string Start_IN1 = "";
                        string End_In1 = "";
                        string Shift_Name_Store1 = "No Shift";
                        DateTime ShiftdateStartIN_Check1 = new DateTime();
                        DateTime ShiftdateEndIN_Check1 = new DateTime();
                        DateTime EmpdateIN_Check1 = new DateTime();
                        if (mLocalDS.Rows.Count == 0)
                        {
                            Employee_Punch = "";
                        }
                        else
                        {
                            Employee_Punch = mLocalDS.Rows[0][0].ToString();
                        }
                        string Shift_Name_Store = "";
                        bool Shift_Check_blb_Check = false;

                        if (mLocalDS.Rows.Count != 0)
                        {
                            SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            if (Emp_DS.Rows[intRow]["ShiftType"].ToString().ToUpper() == "GENERAL".ToString().ToUpper())
                            {
                                SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                            }
                            else
                            {
                                //SSQL = SSQL + " And ShiftDesc <> 'GENERAL'";
                            }
                            SSQL = SSQL + " Order by ShiftDesc Asc";
                            Shift_Ds1 = objdata.RptEmployeeMultipleDetails(SSQL);
                            if (Shift_Ds1.Rows.Count != 0)
                            {
                                SSQL = "Select * from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";

                                if (Emp_DS.Rows[intRow]["ShiftType"].ToString().ToUpper() == "GENERAL".ToString().ToUpper()) // || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Watch & Ward").ToUpper()) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Manager").ToUpper()))
                                {
                                    SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                                }
                                else
                                {
                                    //SSQL = SSQL + " And ShiftDesc like '%SHIFT%'";
                                }

                                Shift_Ds1 = objdata.RptEmployeeMultipleDetails(SSQL);
                                Shift_Check_blb = false;
                                for (K = 0; K < Shift_Ds1.Rows.Count; K++)
                                {
                                    Start_IN1 = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds1.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds1.Rows[K]["StartIN"].ToString();
                                    End_In1 = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds1.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds1.Rows[K]["EndIN"].ToString();

                                    ShiftdateStartIN_Check1 = Convert.ToDateTime(Start_IN1);
                                    ShiftdateEndIN_Check1 = Convert.ToDateTime(End_In1);
                                    EmpdateIN_Check1 = Convert.ToDateTime(Employee_Punch);
                                    if (EmpdateIN_Check1 >= ShiftdateStartIN_Check1 && EmpdateIN_Check1 <= ShiftdateEndIN_Check1)
                                    {
                                        Shift_Name_Store1 = Shift_Ds1.Rows[K]["ShiftDesc"].ToString();
                                        Employee_Shift_Name_DB = Shift_Ds1.Rows[K]["ShiftDesc"].ToString();
                                        Shift_Check_blb_Check = true;
                                        break;
                                    }
                                }
                                if (Shift_Check_blb_Check == false)
                                {
                                    Employee_Shift_Name_DB = "No Shift";
                                }
                            }
                            else
                            {
                                Shift_Name_Store = "No Shift";
                                Employee_Shift_Name_DB = "No Shift";
                            }
                        }
                        else
                        {
                            Shift_Name_Store = "No Shift";
                            Employee_Shift_Name_DB = "No Shift";
                        }

                        //Time IN Change
                        if (SessionLcode.ToString().ToUpper() == "PRECOT - H".ToString().ToUpper())
                        {
                            if (mLocalDS.Rows.Count != 0)
                            {
                                string Display_Value = "";
                                DataTable DT_RS_H = new DataTable();
                                DateTime timeValue = Convert.ToDateTime(mLocalDS.Rows[0]["TimeIN"].ToString());
                                Display_Value = timeValue.ToString("HH:mm").ToString();
                                SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' and StartTime='" + Display_Value + "'";
                                DT_RS_H = objdata.RptEmployeeMultipleDetails(SSQL);
                                if (DT_RS_H.Rows.Count != 0)
                                {
                                    //Time in Change here
                                    string Final_Time_In = "";
                                    string GetRndpm = GetRandom(Convert.ToInt32(Random_No_Fixed), 15);
                                    Random_No_Get = Convert.ToInt64(GetRndpm);
                                    DateTime NewDT = Convert.ToDateTime(mLocalDS.Rows[0]["TimeIN"].ToString());

                                    NewDT = NewDT.AddMinutes(Random_No_Get); //'It adds Random Minutes from the Time IN datetime.
                                    Final_Time_In = Convert.ToDateTime(NewDT).ToString("yyyy/MM/dd HH:mm:ss");
                                    //Final_Time_In = (Convert.ToDateTime(NewDT.ToString("yyyy/MM/dd HH:mm:ss"))).ToString();
                                    SSQL = "Select cast('" + Final_Time_In + "' as datetime) as InTime";


                                    DT_RS_H = objdata.RptEmployeeMultipleDetails(SSQL);

                                    if (DT_RS_H.Rows.Count != 0)
                                    {
                                        SSQL = "Update LogTime_IN set TimeIN='" + Convert.ToDateTime(DT_RS_H.Rows[0]["InTime"]).ToString("yyyy/MM/dd HH:mm:ss") + "' ";
                                        SSQL = SSQL + " Where MachineID='" + Machine_ID_Str + "' And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " And TimeIN ='" + Convert.ToDateTime(mLocalDS.Rows[0]["TimeIN"]).ToString("yyyy/MM/dd HH:mm:ss") + "'";
                                        objdata.RptEmployeeMultipleDetails(SSQL);

                                        mLocalDS.Rows[0]["TimeIN"] = DT_RS_H.Rows[0]["InTime"];
                                    }
                                }
                            }
                        }

                        //TimeOUT Get
                        if (mLocalDS.Rows.Count != 0)
                        {
                            if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT3".ToString().ToUpper())
                            {
                                // 1st IN and 1st Out Method  24072023
                                //SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                //SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "13:00' And ";
                                //SSQL = SSQL + " TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "10:00' Order by TimeOUT";

                                SSQL = "Select Top 1 TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "13:00' And ";
                                SSQL = SSQL + " TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "10:00' Order by TimeOUT Desc";
                            }
                            else if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT5".ToString().ToUpper())
                            {
                                // 1st IN and 1st Out Method  24072023

                                //SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                //SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "17:00' ";
                                //SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "11:00' Order by TimeOUT";

                                SSQL = "Select Top 1 TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "17:00' ";
                                SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "11:00' Order by TimeOUT Desc";
                            }
                            else
                            {
                                if (Check_Previous_Date_S3 == "Yes")
                                {
                                    // 1st IN and 1st Out Method  24072023
                                    //SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                    //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    //SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' ";
                                    //SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "08:59' Order by TimeOUT";

                                    SSQL = "Select Top 1 TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' ";
                                    SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "08:59' Order by TimeOUT Desc";
                                }
                                else
                                {
                                    if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT1".ToString().ToUpper() || Shift_Name_Store1.ToString().ToUpper() == "SHIFT4".ToString().ToUpper() || Shift_Name_Store1.ToString().ToUpper() == "GENERAL".ToString().ToUpper())
                                    {
                                        // 1st IN and 1st Out Method  24072023

                                        //SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                        //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        //SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "06:00' ";
                                        //SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "00:01' Order by TimeOUT ";


                                        SSQL = "Select Top 1 TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "06:00' ";
                                        SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "00:01' Order by TimeOUT Desc ";
                                    }
                                    else
                                    {
                                        if (mLocalDS.Rows.Count != 0)
                                        {
                                            // 1st IN and 1st Out Method  24072023

                                            //SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                            //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                            //SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "06:00' ";
                                            //SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "08:00' Order by TimeOUT";

                                            SSQL = "Select Top 1 TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                            SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "06:00' ";
                                            SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "08:00' Order by TimeOUT Desc ";
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            // 1st IN and 1st Out Method  24072023

                            //SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                            //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            //SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' ";
                            //SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "00:01' Order by TimeOUT ";

                            SSQL = "Select Top 1 TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' ";
                            SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "00:01' Order by TimeOUT Desc ";
                        }
                        mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);

                        //Time Out Change
                        if (SessionLcode.ToString().ToUpper() == "PRECOT - H".ToString().ToUpper())
                        {
                            if (mLocalDS1.Rows.Count != 0)
                            {
                                string Display_Value = "";
                                DataTable DT_RS_H = new DataTable();
                                DateTime timeValue = Convert.ToDateTime(mLocalDS1.Rows[0]["TimeOUT"].ToString());
                                Display_Value = timeValue.ToString("HH:mm").ToString();
                                SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' and EndTime='" + Display_Value + "'";
                                DT_RS_H = objdata.RptEmployeeMultipleDetails(SSQL);
                                if (DT_RS_H.Rows.Count != 0)
                                {
                                    //Time in Change here
                                    string Final_Time_In = "";
                                    string GetRndpm = GetRandom(Convert.ToInt32(Random_No_Fixed), 15);
                                    Random_No_Get = Convert.ToInt64(GetRndpm);
                                    DateTime NewDT = Convert.ToDateTime(mLocalDS1.Rows[0]["TimeOUT"].ToString());

                                    NewDT = NewDT.AddMinutes(Random_No_Get); //'It adds Random Minutes from the Time IN datetime.
                                    Final_Time_In = Convert.ToDateTime(NewDT).ToString("yyyy/MM/dd HH:mm:ss");
                                    //Final_Time_In = (Convert.ToDateTime(NewDT.ToString("yyyy/MM/dd HH:mm:ss"))).ToString();
                                    SSQL = "Select cast('" + Final_Time_In + "' as datetime) as OutTime";
                                    DT_RS_H = objdata.RptEmployeeMultipleDetails(SSQL);
                                    if (DT_RS_H.Rows.Count != 0)
                                    {
                                        SSQL = "Update LogTime_OUT set TimeOUT='" + Convert.ToDateTime(DT_RS_H.Rows[0]["OutTime"]).ToString("yyyy/MM/dd HH:mm:ss") + "' where MachineID='" + Machine_ID_Str + "'";
                                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " And TimeOUT ='" + Convert.ToDateTime(mLocalDS1.Rows[0]["TimeOUT"]).ToString("yyyy/MM/dd HH:mm:ss") + "'";
                                        objdata.RptEmployeeMultipleDetails(SSQL);

                                        mLocalDS1.Rows[0]["TimeOUT"] = DT_RS_H.Rows[0]["OutTime"];
                                    }
                                }
                            }
                        }


                        //if (mLocalDS.Rows.Count == 0 && mLocalDS1.Rows.Count == 0)
                        //{
                        //    //Here Out Punch Check
                        //    //SSQL = OutPunch_Get(Machine_ID_Str, Date_Value_Str, Date_Value_Str1, Out_Punch_Date);
                        //    //mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                        //}

                        //Shift Change Check Start
                        //if (mLocalDS.Rows.Count != 0)
                        //{
                        //    InTime_Check = Convert.ToDateTime(mLocalDS.Rows[0]["TimeIN"].ToString());
                        //    InToTime_Check = InTime_Check.AddHours(2);

                        //    InTime_Check = Convert.ToDateTime(string.Format(Convert.ToString(InTime_Check), "HH:mm:ss"));
                        //    InToTime_Check = Convert.ToDateTime(string.Format(Convert.ToString(InToTime_Check), "HH:mm:ss"));

                        //    //Old Time check error for 24 format

                        //    string TimeIN = InTime_Check.ToString();
                        //    string[] TimeIN_Split = TimeIN.Split(' ');
                        //    string TimeIN1 = TimeIN_Split[1].ToString();
                        //    string[] final = TimeIN1.Split(':');
                        //    string Final_IN = "";
                        //    if (Convert.ToInt32(InTime_Check.Hour) >= 10)
                        //    {
                        //        if (Convert.ToInt32(InTime_Check.Minute) >= 10)
                        //        {
                        //            Final_IN = InTime_Check.Hour + ":" + InTime_Check.Minute;
                        //        }
                        //        else
                        //        {
                        //            Final_IN = InTime_Check.Hour + ":0" + InTime_Check.Minute;
                        //        }
                        //    }
                        //    else
                        //    {
                        //        if (Convert.ToInt32(InTime_Check.Minute) >= 10)
                        //        {
                        //            Final_IN = "0" + InTime_Check.Hour + ":" + InTime_Check.Minute;
                        //        }
                        //        else
                        //        {
                        //            Final_IN = "0" + InTime_Check.Hour + ":0" + InTime_Check.Minute;
                        //        }
                        //    }


                        //    string TimeOUT = InToTime_Check.ToString();
                        //    string[] TimeOUT_Split = TimeOUT.Split(' ');
                        //    string TimeOUT1 = TimeOUT_Split[1].ToString();
                        //    string[] final1 = TimeOUT1.Split(':');
                        //    string Final_IN1 = "";
                        //    if (Convert.ToInt32(InToTime_Check.Hour) >= 10)
                        //    {
                        //        if (Convert.ToInt32(InToTime_Check.Minute) >= 10)
                        //        {
                        //            Final_IN1 = InToTime_Check.Hour + ":" + InToTime_Check.Minute;
                        //        }
                        //        else
                        //        {
                        //            Final_IN1 = InToTime_Check.Hour + ":0" + InToTime_Check.Minute;
                        //        }
                        //    }
                        //    else
                        //    {
                        //        if (Convert.ToInt32(InToTime_Check.Minute) >= 10)
                        //        {
                        //            Final_IN1 = "0" + InToTime_Check.Hour + ":" + InToTime_Check.Minute;
                        //        }
                        //        else
                        //        {
                        //            Final_IN1 = "0" + InToTime_Check.Hour + ":0" + InToTime_Check.Minute;
                        //        }
                        //    }
                        //    string Final_IN_Date = InTime_Check.Date.ToString("dd/MM/yyyy");
                        //    string Final_IN_Date1 = InToTime_Check.Date.ToString("dd/MM/yyyy");
                        //    //string[] Night_Time_Check = Final_IN.Split(':');
                        //    ////Two Hours OutTime Check
                        //    //if (Night_Time_Check[0] == "00")
                        //    //{
                        //    //    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                        //    //            " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                        //    //}
                        //    //else
                        //    //{
                        //    //    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                        //    //            " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                        //    //}
                        //    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                        //                " And TimeOUT >='" + Convert.ToDateTime(Final_IN_Date).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN + "' And TimeOUT <='" + Convert.ToDateTime(Final_IN_Date1).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                        //    DS_Time = objdata.RptEmployeeMultipleDetails(SSQL);
                        //    if (DS_Time.Rows.Count != 0)
                        //    {
                        //        //After Out In Time Check
                        //        DateTime OUT_Winth_InTime_Check = Convert.ToDateTime(DS_Time.Rows[0]["TimeOUT"].ToString());
                        //        if (Convert.ToInt32(OUT_Winth_InTime_Check.Hour) >= 10)
                        //        {
                        //            if (Convert.ToInt32(OUT_Winth_InTime_Check.Minute) >= 10)
                        //            {
                        //                Final_IN1 = OUT_Winth_InTime_Check.Hour + ":" + OUT_Winth_InTime_Check.Minute;
                        //            }
                        //            else
                        //            {
                        //                Final_IN1 = OUT_Winth_InTime_Check.Hour + ":0" + OUT_Winth_InTime_Check.Minute;
                        //            }
                        //        }
                        //        else
                        //        {
                        //            if (Convert.ToInt32(OUT_Winth_InTime_Check.Minute) >= 10)
                        //            {
                        //                Final_IN1 = "0" + OUT_Winth_InTime_Check.Hour + ":" + OUT_Winth_InTime_Check.Minute;
                        //            }
                        //            else
                        //            {
                        //                Final_IN1 = "0" + OUT_Winth_InTime_Check.Hour + ":0" + OUT_Winth_InTime_Check.Minute;
                        //            }
                        //        }
                        //        string After_Final_Out_Date1 = OUT_Winth_InTime_Check.Date.ToString("dd/MM/yyyy");

                        //        if (After_Final_Out_Date1 == Date_Value_Str1)
                        //        {
                        //            SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'" +
                        //                   " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                        //        }
                        //        else
                        //        {
                        //            SSQL = "Select TimeIN from LogTime_IN where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                        //            " And TimeIN >='" + Convert.ToDateTime(After_Final_Out_Date1).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                        //        }
                        //        DS_InTime = objdata.RptEmployeeMultipleDetails(SSQL);
                        //        if (DS_InTime.Rows.Count != 0)
                        //        {
                        //            //DataSet Shift_DS_Change = new DataSet();

                        //            DataTable Shift_DS_Change = new DataTable();

                        //            Final_InTime = DS_InTime.Rows[0]["TimeIN"].ToString();
                        //            //Check With IN Time Shift
                        //            SSQL = "Select * from Shift_Mst Where ShiftDesc like '%SHIFT%'";
                        //            SSQL = SSQL + " And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        //            Shift_DS_Change = objdata.RptEmployeeMultipleDetails(SSQL);
                        //            Shift_Check_blb = false;
                        //            for (int k = 0; k < Shift_DS_Change.Rows.Count; k++)
                        //            {
                        //                Shift_Start_Time_Change = Date_Value_Str + " " + Shift_DS_Change.Rows[k]["StartIN"].ToString();
                        //                if (Shift_DS_Change.Rows[k]["EndIN_Days"].ToString() == "1")
                        //                {
                        //                    Shift_End_Time_Change = Date_Value_Str1 + " " + Shift_DS_Change.Rows[k]["EndIN"].ToString();
                        //                }
                        //                else
                        //                {
                        //                    Shift_End_Time_Change = Date_Value_Str + " " + Shift_DS_Change.Rows[k]["EndIN"].ToString();
                        //                }

                        //                ShiftdateStartIN_Change = System.Convert.ToDateTime(Shift_Start_Time_Change);
                        //                ShiftdateEndIN_Change = System.Convert.ToDateTime(Shift_End_Time_Change);

                        //                if (EmpdateIN_Change >= ShiftdateStartIN_Change && EmpdateIN_Change <= ShiftdateEndIN_Change)
                        //                {
                        //                    Final_Shift = Shift_DS_Change.Rows[k]["ShiftDesc"].ToString();
                        //                    Shift_Check_blb = true;
                        //                    break;
                        //                }
                        //                ShiftdateStartIN_Change = System.Convert.ToDateTime(Shift_Start_Time_Change);
                        //                ShiftdateEndIN_Change = System.Convert.ToDateTime(Shift_End_Time_Change);
                        //                EmpdateIN_Change = System.Convert.ToDateTime(Final_InTime);
                        //                if (EmpdateIN_Change >= ShiftdateStartIN_Change && EmpdateIN_Change <= ShiftdateEndIN_Change)
                        //                {
                        //                    Final_Shift = Shift_DS_Change.Rows[k]["ShiftDesc"].ToString();
                        //                    Shift_Check_blb = true;
                        //                    break;
                        //                }
                        //            }
                        //            if (Shift_Check_blb == true)
                        //            {

                        //                //IN Time Query Update
                        //                string Querys = "";
                        //                Querys = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'" +
                        //                " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                        //                mLocalDS = objdata.RptEmployeeMultipleDetails(Querys);

                        //                if (Final_Shift.ToUpper() == "SHIFT2")
                        //                {
                        //                    Querys = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                        //                    " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "13:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "03:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                        //                }
                        //                else
                        //                {
                        //                    Querys = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                        //                            " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "17:40' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";

                        //                }
                        //                mLocalDS1 = objdata.RptEmployeeMultipleDetails(Querys);
                        //            }
                        //            else
                        //            {
                        //                //Get Employee In Time
                        //                SSQL = "Select TimeIN from LogTime_IN where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                        //                " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                        //                mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                        //                //TimeOUT Get
                        //                SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                        //                       " And TimeOUT >'" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                        //                mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                        //            }
                        //        }
                        //        else
                        //        {
                        //            //Get Employee In Time
                        //            SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'" +
                        //                   " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                        //            mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                        //            //TimeOUT Get
                        //            //SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                        //            //      " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                        //            SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                        //            " And TimeOUT >'" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "23:55" + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";

                        //            mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                        //            if (mLocalDS1.Rows.Count == 0)
                        //            {
                        //                SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                        //                " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";

                        //                mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                        //            }

                        //        }
                        //    }
                        //    else
                        //    {
                        //        //Get Employee In Time
                        //        SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'" +
                        //               " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                        //        mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                        //        //TimeOUT Get
                        //        SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                        //              " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                        //        mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                        //    }
                        //}
                        //Shift Change Check End 


                        if (mLocalDS.Rows.Count <= 0)
                        {
                            Time_IN_Str = "";
                            INTime = "";
                        }
                        else
                        {
                            DateTime datetime1 = Convert.ToDateTime(mLocalDS.Rows[0][0].ToString());
                            INTime = datetime1.ToString("hh:mm tt");
                            DataTable DT_MUL_IN = new DataTable();
                            //SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                            //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";
                            //SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                            //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Previous_Date).ToString("yyyy/MM/dd") + " " + "19:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:45' Order by TimeIN ASC";
                            //DT_MUL_IN = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (Check_Previous_Date_S3 == "Yes")
                            {
                                SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' ";
                                SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:50' Order by TimeIN ASC";

                                DT_MUL_IN = objdata.RptEmployeeMultipleDetails(SSQL);
                            }
                            else
                            {
                                SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' ";
                                SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";

                                DT_MUL_IN = objdata.RptEmployeeMultipleDetails(SSQL);
                            }
                            for (int IN_M = 0; IN_M < DT_MUL_IN.Rows.Count; IN_M++)
                            {
                                DateTime datetime_INM = Convert.ToDateTime(DT_MUL_IN.Rows[IN_M][0].ToString());
                                if (IN_M == 0)
                                {
                                    Multi_IN_Store = datetime_INM.ToString("hh:mm tt");
                                }
                                else
                                {
                                    Multi_IN_Store = Multi_IN_Store + "," + datetime_INM.ToString("hh:mm tt");
                                }
                            }
                            //INTime = string.Format("{0:hh:mm tt}", mLocalDS.Rows[0][0].ToString());
                        }

                        if (mLocalDS1.Rows.Count <= 0)
                        {
                            Time_Out_Str = "";
                            OUTTime = "";
                        }
                        else
                        {
                            DateTime datetime = Convert.ToDateTime(mLocalDS1.Rows[mLocalDS1.Rows.Count - 1][0].ToString());
                            OUTTime = datetime.ToString("hh:mm tt");
                            //TimeOUT Get
                            DataTable DT_MUL_OUT = new DataTable();
                            if (mLocalDS.Rows.Count != 0)
                            {
                                if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT3".ToString().ToUpper())
                                {
                                    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "13:00' ";
                                    SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "10:00' Order by TimeOUT Asc";
                                }
                                if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT5".ToString().ToUpper())
                                {
                                    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "17:00' ";
                                    SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "11:00' Order by TimeOUT Asc";
                                }
                                else
                                {
                                    if (Check_Previous_Date_S3 == "Yes")
                                    {
                                        SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' ";
                                        SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "08:59' Order by TimeOUT Asc";
                                    }
                                    else
                                    {
                                        if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT1".ToString().ToUpper() || Shift_Name_Store1.ToString().ToUpper() == "SHIFT4".ToString().ToUpper() || Shift_Name_Store1.ToString().ToUpper() == "GENERAL".ToString().ToUpper())
                                        {
                                            SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                            SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "06:00' ";
                                            SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "00:01' Order by TimeOUT Asc";
                                        }
                                        else
                                        {
                                            if (Time_IN_Str != "")
                                            {
                                                SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                                SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "06:00' ";
                                                SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "08:00' Order by TimeOUT Asc";
                                            }
                                        }
                                    }

                                }
                            }
                            else
                            {
                                SSQL = "Select Top 1 TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' ";
                                SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "00:01' Order by TimeOUT Asc";
                            }

                            DT_MUL_OUT = objdata.RptEmployeeMultipleDetails(SSQL);

                            for (int IN_O = 0; IN_O < DT_MUL_OUT.Rows.Count; IN_O++)
                            {
                                DateTime datetime_INO = Convert.ToDateTime(DT_MUL_OUT.Rows[IN_O][0].ToString());
                                if (IN_O == 0)
                                {
                                    Multi_OUT_Store = datetime_INO.ToString("hh:mm tt");
                                }
                                else
                                {
                                    Multi_OUT_Store = Multi_OUT_Store + "," + datetime_INO.ToString("hh:mm tt");
                                }
                            }

                            //OUTTime = string.Format(Convert.ToString(datetime), "HH:mm:ss tt");
                            //OUTTime = string.Format("{0:hh:mm tt}", mLocalDS1.Rows[0][0].ToString());

                        }

                        if (mLocalDS.Rows.Count == 0)
                        {
                            Employee_Punch = "";
                        }
                        else
                        {
                            Employee_Punch = mLocalDS.Rows[0][0].ToString();
                        }
                        if (mLocalDS.Rows.Count > 1)
                        {
                            for (int tin = 0; tin < mLocalDS.Rows.Count; tin++)
                            {
                                Time_IN_Str = mLocalDS.Rows[tin][0].ToString();
                                if (mLocalDS1.Rows.Count > tin)
                                {
                                    Time_Out_Str = mLocalDS1.Rows[tin][0].ToString();
                                }
                                else if (mLocalDS1.Rows.Count > mLocalDS.Rows.Count)
                                {
                                    Time_Out_Str = mLocalDS1.Rows[mLocalDS1.Rows.Count - 1][0].ToString();
                                }
                                else
                                {
                                    Time_Out_Str = "";
                                }
                                TimeSpan ts4 = new TimeSpan();
                                ts4 = Convert.ToDateTime(string.Format("{0:hh\\:mm}", Emp_Total_Work_Time_1)).TimeOfDay;
                                if (mLocalDS.Rows.Count <= 0)
                                {
                                    Time_IN_Str = "";
                                }
                                else
                                {
                                    Time_IN_Str = mLocalDS.Rows[tin][0].ToString();
                                }
                                if (Time_IN_Str == "" || Time_Out_Str == "")
                                {
                                    time_Check_dbl = time_Check_dbl;
                                }
                                else
                                {

                                    DateTime date1 = System.Convert.ToDateTime(Time_IN_Str);
                                    DateTime date2 = System.Convert.ToDateTime(Time_Out_Str);
                                    TimeSpan ts = new TimeSpan();
                                    ts = date2.Subtract(date1);

                                    //& ":" & Trim(ts.Minutes)
                                    Total_Time_get = (ts.Hours).ToString();
                                    ts4 = ts4.Add(ts);
                                    Total_Time_get = ts4.Hours.ToString();
                                    //OT Time Get
                                    Emp_Total_Work_Time_1 = (ts4.Hours) + ":" + (ts4.Minutes);
                                    Emp_Total_Work_Time_1 = (ts4.Hours) + ":" + (ts4.Minutes);

                                    if (Left_Val(ts4.Minutes.ToString(), 1) == "-" || Left_Val(ts4.Hours.ToString(), 1) == "-" || Emp_Total_Work_Time_1 == "0:-1")
                                    {
                                        Emp_Total_Work_Time_1 = "00:00";

                                    }
                                    if (Left_Val(Total_Time_get, 1) == "-")
                                    {
                                        date2 = System.Convert.ToDateTime(Time_Out_Str).AddDays(1);
                                        ts = date2.Subtract(date1);
                                        ts = date2.Subtract(date1);
                                        Total_Time_get = (ts.Hours).ToString();
                                        time_Check_dbl = double.Parse(Total_Time_get);
                                        Emp_Total_Work_Time_1 = (ts.Hours) + ":" + (ts.Minutes).ToString();
                                        Time_Minus_Value_Check = Emp_Total_Work_Time_1.Split(':');

                                        if (Left_Val(Time_Minus_Value_Check[0], 1) == "-" || Left_Val(Time_Minus_Value_Check[1], 1) == "-")
                                        {
                                            Emp_Total_Work_Time_1 = "00:00";
                                        }
                                        if (Left_Val(Emp_Total_Work_Time_1, 1) == "0:" || Emp_Total_Work_Time_1 == "0:1" || Emp_Total_Work_Time_1 == "0:-3")
                                        {
                                            Emp_Total_Work_Time_1 = "00:00";
                                        }

                                    }
                                    else
                                    {
                                        //time_Check_dbl = time_Check_dbl + double.Parse(Total_Time_get);
                                        time_Check_dbl = double.Parse(Total_Time_get);
                                    }
                                }

                                //break;

                            }//For End
                        }
                        else
                        {
                            TimeSpan ts4 = new TimeSpan();
                            ts4 = Convert.ToDateTime(string.Format("{0:hh\\:mm}", Emp_Total_Work_Time_1)).TimeOfDay;

                            if (mLocalDS.Rows.Count <= 0)
                            {
                                Time_IN_Str = "";
                            }
                            else
                            {
                                Time_IN_Str = mLocalDS.Rows[0][0].ToString();
                            }
                            for (int tout = 0; tout < mLocalDS1.Rows.Count; tout++)
                            {
                                if (mLocalDS1.Rows.Count <= 0)
                                {
                                    Time_Out_Str = "";
                                }
                                else
                                {
                                    Time_Out_Str = mLocalDS1.Rows[0][0].ToString();
                                }

                                //break;

                            }
                            //Emp_Total_Work_Time
                            if (Time_IN_Str == "" || Time_Out_Str == "")
                            {
                                time_Check_dbl = 0;
                            }
                            else
                            {
                                DateTime date1 = System.Convert.ToDateTime(Time_IN_Str);
                                DateTime date2 = System.Convert.ToDateTime(Time_Out_Str);
                                TimeSpan ts = new TimeSpan();
                                ts = date2.Subtract(date1);
                                ts = date2.Subtract(date1);
                                Total_Time_get = (ts.Hours).ToString();
                                ts4 = ts4.Add(ts);
                                //OT Time Get
                                Emp_Total_Work_Time_1 = (ts4.Hours) + ":" + (ts4.Minutes);
                                Time_Minus_Value_Check = Emp_Total_Work_Time_1.Split(':');

                                if (Left_Val(Time_Minus_Value_Check[0], 1) == "-" || Left_Val(Time_Minus_Value_Check[1], 1) == "-")
                                {
                                    Emp_Total_Work_Time_1 = "00:00";
                                }
                                if (Left_Val(Emp_Total_Work_Time_1, 1) == "0:" || Emp_Total_Work_Time_1 == "0:-1" || Emp_Total_Work_Time_1 == "0:-3")
                                {
                                    Emp_Total_Work_Time_1 = "00:00";
                                }
                                if (Left_Val(Total_Time_get, 1) == "-")
                                {

                                    date2 = System.Convert.ToDateTime(Time_Out_Str).AddDays(1);
                                    ts = date2.Subtract(date1);
                                    ts = date2.Subtract(date1);
                                    Total_Time_get = ts.Hours.ToString();
                                    time_Check_dbl = double.Parse(Total_Time_get);
                                    Emp_Total_Work_Time_1 = (ts.Hours) + ":" + (ts.Minutes);
                                    Time_Minus_Value_Check = Emp_Total_Work_Time_1.Split(':');
                                    if (Left_Val(Time_Minus_Value_Check[0], 1) == "-" || Left_Val(Time_Minus_Value_Check[1], 1) == "-")
                                    {
                                        Emp_Total_Work_Time_1 = "00:00";

                                        time_Check_dbl = 0;
                                    }
                                    if (Left_Val(Emp_Total_Work_Time_1, 1) == "0:" || Emp_Total_Work_Time_1 == "0:-1" || Emp_Total_Work_Time_1 == "0:-3")
                                    {
                                        Emp_Total_Work_Time_1 = "00:00";

                                        time_Check_dbl = 0;
                                    }
                                }
                                else
                                {
                                    time_Check_dbl = double.Parse(Total_Time_get);
                                }
                            }
                        }
                        //Emp_Total_Work_Time

                        //Above 45 Mints Round off
                        string[] Time_Spilit = Emp_Total_Work_Time_1.Split(':');
                        string hours_str = Time_Spilit[0].ToString();
                        string Minuts_str = Time_Spilit[1].ToString();
                        string Final_Hours_Day = "0";

                        string[] Time_Spilit1 = Emp_Total_Work_Time_1.Split(':');
                        string Hrs_Str12 = Time_Spilit1[0].ToString();

                        string Minutes_Str12 = Time_Spilit1[1].ToString();
                        string Minus_Add12 = "0";
                        //if (Convert.ToDouble(Minutes_Str12) >= 11 && Convert.ToDouble(Minutes_Str12) <= 20)
                        //{
                        //    Minus_Add12 = "0.25";
                        //}
                        //if (Convert.ToDouble(Minutes_Str12) >= 21 && Convert.ToDouble(Minutes_Str12) <= 40)
                        //{
                        //    Minus_Add12 = "0.50";
                        //}
                        if (Convert.ToDouble(Minutes_Str12) >= 45 && Convert.ToDouble(Minutes_Str12) <= 59)
                        {
                            Minus_Add12 = "1";
                        }
                        Final_Hours_Day = (Convert.ToDecimal(Hrs_Str12) + Convert.ToDecimal(Minus_Add12)).ToString();

                        time_Check_dbl = Convert.ToDouble(Final_Hours_Day);

                        //Permission Hour Checking

                        DataTable DT_Permiss_Chk = new DataTable();

                        double dbl_Permiss_Hour = 0;

                        SSQL = "Select * from MstPermission where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' And Status='3' ";
                        SSQL = SSQL + " and EmpNo='" + Machine_ID_Str + "' and FDate='" + Date_Value_Str + "'";

                        DT_Permiss_Chk = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_Permiss_Chk.Rows.Count > 0)
                        {
                            dbl_Permiss_Hour = time_Check_dbl + Convert.ToDouble(DT_Permiss_Chk.Rows[0]["PerMin"].ToString());
                        }
                        else
                        {
                            dbl_Permiss_Hour = time_Check_dbl;
                        }

                        Employee_OUT_PUNCH = Time_Out_Str;

                        //Emp_Total_Work_Time
                        string Emp_Total_Work_Time = "";
                        string Final_OT_Work_Time = "00:00";
                        string Final_OT_Work_Time_Val = "00:00";
                        Emp_Total_Work_Time = Emp_Total_Work_Time_1;
                        //Find Week OFF
                        string Employee_Week_Name = "";
                        string Assign_Week_Name = "";
                        //mLocalDS = Nothing
                        Employee_Week_Name = Convert.ToDateTime(Date_Value_Str).DayOfWeek.ToString();
                        //SSQL = "Select WeekOff from Shiftrrecording where MachineNo='" + OT_Week_OFF_Machine_No + "'";
                        //mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                        //if (mLocalDS.Rows.Count <= 0)
                        //{
                        //    Assign_Week_Name = "";
                        //}
                        //else
                        //{
                        //    //Assign_Week_Name = mLocalDS.Tables(0).Rows(0)(0)
                        //    Assign_Week_Name = "";
                        //}

                        //NFH Days Check Start
                        bool NFH_Day_Check = false;
                        DateTime NFH_Date = new DateTime();
                        DateTime DOJ_Date_Format = new DateTime();
                        String qry_nfh = "Select NFHDate from NFH_Mst where NFHDate=convert(varchar,'" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + "',103)";
                        mLocalDS = objdata.RptEmployeeMultipleDetails(qry_nfh);
                        //If mLocalDS.Tables(0).Rows.Count > 0 Then
                        //    'Date OF Joining Check Start
                        //    If DOJ_Date_Str <> "" Then
                        //        NFH_Date = mLocalDS.Tables(0).Rows(0)("NFHDate")
                        //        DOJ_Date_Format = DOJ_Date_Str
                        //        If DOJ_Date_Format.Date < NFH_Date.Date Then
                        //            'isPresent = True
                        //            NFH_Day_Check = True
                        //            NFH_Days_Count = NFH_Days_Count + 1
                        //        Else
                        //            'Skip
                        //       End If
                        //    Else
                        //        'isPresent = True
                        //        NFH_Day_Check = True
                        //        NFH_Days_Count = NFH_Days_Count + 1
                        //    End If
                        //    'Date OF Joining Check End
                        //End If
                        //NFH Days Check End

                        if (Employee_Week_Name.ToUpper() == Assign_Week_Name.ToUpper())
                        {
                            //Skip
                        }
                        else
                        {
                            //Get Employee Work Time
                            Double Calculate_Attd_Work_Time = 0;
                            Double Calculate_Attd_Work_Time_half = 0;

                            if (SessionLcode == "PRECOT - H")
                            {
                                Calculate_Attd_Work_Time_half = 3.0;
                                Calculate_Attd_Work_Time = 5.00;
                            }
                            else
                            {
                                Calculate_Attd_Work_Time_half = 4.0;
                                if (SessionLcode.ToString().ToUpper() == "PRECOT - A".ToString().ToUpper() || SessionLcode.ToString().ToUpper() == "PRECOT - B".ToString().ToUpper() ||
                                    SessionLcode.ToString().ToUpper() == "PRECOT - C" || SessionLcode.ToString().ToUpper() == "PRECOT - D".ToString().ToUpper())
                                {
                                    if (Shift_Name_Store1 == "SHIFT3")
                                    {
                                        Calculate_Attd_Work_Time = 7.00;
                                    }
                                    else
                                    {
                                        Calculate_Attd_Work_Time = 8.00;
                                    }
                                }
                                else
                                {
                                    Calculate_Attd_Work_Time = 8.00;
                                }
                            }


                            string Wages_Name_Check = "";
                            DataTable MDS_DS = new DataTable();
                            Wages_Name_Check = Emp_DS.Rows[intRow]["Wages"].ToString();
                            //SSQL = "Select * from Employee_MST where MachineID='" + OT_Week_OFF_Machine_No + "' and CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            //MDS_DS = objdata.RptEmployeeMultipleDetails(SSQL);
                            //if (MDS_DS.Rows.Count != 0)
                            //{
                            //    Wages_Name_Check = MDS_DS.Rows[0]["Wages"].ToString();
                            //}
                            //if(((Wages_Name_Check).ToUpper()== ("STAFF")) || ((Wages_Name_Check).ToUpper() == ("Watch & Ward").ToUpper()) || ((Wages_Name_Check).ToUpper()== ("Manager").ToUpper()))
                            //{
                            //    Calculate_Attd_Work_Time = 8;
                            //}
                            //else
                            //{
                            //    Calculate_Attd_Work_Time = 8;
                            //}

                            string Employee_Work_Time = "0.0";
                            string[] Timing_Spilit = Emp_Total_Work_Time_1.Split(':');
                            Employee_Work_Time = Timing_Spilit[0].ToString() + "." + Timing_Spilit[1].ToString();
                            halfPresent = "0";

                            if (Convert.ToDouble(dbl_Permiss_Hour) >= Calculate_Attd_Work_Time_half && Convert.ToDouble(dbl_Permiss_Hour) < Calculate_Attd_Work_Time)
                            {
                                isPresent = true;
                                halfPresent = "1";
                            }
                            //Half Days Calculate End

                            //if (time_Check_dbl >= Calculate_Attd_Work_Time)
                            if (Convert.ToDouble(dbl_Permiss_Hour) >= Calculate_Attd_Work_Time)
                            {
                                isPresent = true;
                                halfPresent = "0";
                            }
                        }

                        //Shift Check Code Start
                        DataTable Shift_Ds = new DataTable();
                        string Start_IN = "";
                        string End_In = "";


                        DateTime ShiftdateStartIN_Check = new DateTime();
                        DateTime ShiftdateEndIN_Check = new DateTime();
                        DateTime EmpdateIN_Check = new DateTime();
                        //if( isPresent == true)
                        //{
                        //    Shift_Check_blb_Check = false;
                        //    if((Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("STAFF")) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper()== ("Watch & Ward")))
                        //    {
                        //        Employee_Shift_Name_DB = "GENERAL";
                        //    }
                        //    else
                        //    {

                        //        //Shift Master Check Code Start
                        //        SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ShiftDesc <> 'GENERAL' Order by ShiftDesc Asc";
                        //        Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                        //        if(Shift_Ds.Rows.Count != 0 )
                        //        {
                        //            SSQL = "Select * from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ShiftDesc like '%SHIFT%'";
                        //            Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                        //            Shift_Check_blb = false;
                        //            for(K = 0;K < Shift_Ds.Rows.Count;K++)
                        //            {
                        //                Start_IN = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["StartIN"].ToString();
                        //                End_In = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["EndIN"].ToString();

                        //                ShiftdateStartIN_Check = Convert.ToDateTime(Start_IN);
                        //                ShiftdateEndIN_Check = Convert.ToDateTime(End_In);
                        //                EmpdateIN_Check = Convert.ToDateTime(Employee_Punch);
                        //                if(EmpdateIN_Check >= ShiftdateStartIN_Check && EmpdateIN_Check <= ShiftdateEndIN_Check)
                        //                {
                        //                    Employee_Shift_Name_DB = Shift_Ds.Rows[K]["ShiftDesc"].ToString();
                        //                    Shift_Check_blb_Check = true ;
                        //                    break;
                        //                }
                        //            }
                        //            if(Shift_Check_blb_Check == false)
                        //            {
                        //                Employee_Shift_Name_DB = "No Shift";
                        //            }
                        //        }
                        //        else
                        //        {
                        //            Employee_Shift_Name_DB = "No Shift";
                        //        }
                        //        //Shift Master Check Code End

                        //    }
                        //}
                        //else
                        //{
                        //    Shift_Name_Store = "No Shift";
                        //}



                        //if (Time_IN_Str != "")
                        //{
                        //    Shift_Check_blb_Check = false;
                        //    //if ((Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("STAFF")) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Watch & Ward").ToUpper()) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() ==("Manager").ToUpper()))
                        //    //{
                        //    //    Employee_Shift_Name_DB = "GENERAL";
                        //    //}
                        //    //else
                        //    //{

                        //    //Shift Master Check Code Start
                        //    //SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ShiftDesc <> 'GENERAL' Order by ShiftDesc Asc";

                        //    SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        //    if (Emp_DS.Rows[intRow]["ShiftType"].ToString().ToUpper() == "GENERAL".ToString().ToUpper())
                        //    {
                        //        SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                        //    }
                        //    else
                        //    {
                        //        SSQL = SSQL + " And ShiftDesc <> 'GENERAL'";
                        //    }
                        //    SSQL = SSQL + " Order by ShiftDesc Asc";
                        //    Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                        //    if (Shift_Ds.Rows.Count != 0)
                        //    {
                        //        SSQL = "Select * from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'"; //And ShiftDesc like '%SHIFT%'";
                        //                                                                                                                   //if ((Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("STAFF")) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Watch & Ward").ToUpper()) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Manager").ToUpper()))
                        //                                                                                                                   //{
                        //                                                                                                                   //    SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                        //                                                                                                                   //}
                        //                                                                                                                   //else
                        //                                                                                                                   //{
                        //                                                                                                                   //    SSQL = SSQL + " And ShiftDesc like '%SHIFT%'";
                        //                                                                                                                   //}

                        //        if (Emp_DS.Rows[intRow]["ShiftType"].ToString().ToUpper() == "GENERAL".ToString().ToUpper()) // || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Watch & Ward").ToUpper()) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Manager").ToUpper()))
                        //        {
                        //            SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                        //        }
                        //        else
                        //        {
                        //            SSQL = SSQL + " And ShiftDesc like '%SHIFT%'";
                        //        }

                        //        Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                        //        Shift_Check_blb = false;
                        //        for (K = 0; K < Shift_Ds.Rows.Count; K++)
                        //        {
                        //            Start_IN = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["StartIN"].ToString();
                        //            End_In = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["EndIN"].ToString();

                        //            ShiftdateStartIN_Check = Convert.ToDateTime(Start_IN);
                        //            ShiftdateEndIN_Check = Convert.ToDateTime(End_In);
                        //            EmpdateIN_Check = Convert.ToDateTime(Employee_Punch);
                        //            if (EmpdateIN_Check >= ShiftdateStartIN_Check && EmpdateIN_Check <= ShiftdateEndIN_Check)
                        //            {
                        //                Employee_Shift_Name_DB = Shift_Ds.Rows[K]["ShiftDesc"].ToString();
                        //                Shift_Check_blb_Check = true;
                        //                break;
                        //            }
                        //        }
                        //        if (Shift_Check_blb_Check == false)
                        //        {
                        //            Employee_Shift_Name_DB = "No Shift";
                        //        }
                        //    }
                        //    else
                        //    {
                        //        Employee_Shift_Name_DB = "No Shift";
                        //    }
                        //    //Shift Master Check Code End

                        //    //}
                        //}
                        //else
                        //{
                        //    Shift_Name_Store = "No Shift";
                        //    Employee_Shift_Name_DB = "No Shift";
                        //}

                        //Shift Check Code End



                        string ShiftType = "";
                        string Pre_Abs = "";


                        string Ist_Half_Status = "";
                        string IInd_Half_Status = "";

                        if (isPresent == true)
                        {

                            if (Employee_Shift_Name_DB != "No Shift")
                            {
                                ShiftType = "Proper";

                                if (halfPresent == "1")
                                {
                                    Pre_Abs = "Half Day";
                                }
                                else
                                {
                                    Pre_Abs = "Present";
                                }

                            }
                            else
                            {
                                ShiftType = "Mismatch";

                                if (halfPresent == "1")
                                {
                                    Pre_Abs = "Half Day";
                                }
                                else
                                {
                                    Pre_Abs = "Present";
                                }

                            }

                        }
                        else
                        {

                            if (INTime == "" && OUTTime == "")
                            {
                                ShiftType = "Leave";
                                Employee_Shift_Name_DB = "Leave";
                                Pre_Abs = "Leave";

                            }
                            else if (INTime == "")
                            {
                                if (OUTTime != "")
                                {
                                    ShiftType = "Improper";
                                }
                                Pre_Abs = "Absent";

                            }
                            else if (OUTTime == "")
                            {
                                if (INTime != "")
                                {
                                    ShiftType = "Improper";
                                }
                                Pre_Abs = "Absent";
                            }
                            else if (INTime != "" && OUTTime != "")
                            {
                                ShiftType = "Absent";
                                Pre_Abs = "Absent";
                            }
                        }

                        //LateIN & EarlyOUT Check by Selva
                        string LateIN = "";
                        string EarlyOUT = "";
                        string EmpIN = "";
                        string EmpOUT = "";
                        string StartOUT = "";
                        string EndOUT = "";

                        if (Time_IN_Str != "")
                        {
                            DateTime ShiftStartOUT_Check;
                            DateTime ShiftEndOUT_Check;
                            DateTime EmpdateOUT_Check;

                            SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And ShiftDesc = '" + Employee_Shift_Name_DB + "' Order by ShiftDesc Asc";

                            Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (Shift_Ds.Rows.Count != 0)
                            {
                                SSQL = "Select * from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'"; //And ShiftDesc like '%SHIFT%'";
                                SSQL = SSQL + " And ShiftDesc = '" + Employee_Shift_Name_DB + "'";

                                Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                                Shift_Check_blb = false;
                                for (K = 0; K < Shift_Ds.Rows.Count; K++)
                                {
                                    //  Start_IN = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["StartIN"].ToString();
                                    End_In = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["StartTime"].ToString();

                                    ShiftdateEndIN_Check = Convert.ToDateTime(End_In);

                                    EmpdateIN_Check = Convert.ToDateTime(Employee_Punch);
                                    if (EmpdateIN_Check > ShiftdateEndIN_Check)
                                    {
                                        TimeSpan ts;
                                        ts = EmpdateIN_Check - ShiftdateEndIN_Check;
                                        LateIN = ts.Hours.ToString("00") + ":" + ts.Minutes.ToString("00");
                                        Shift_Check_blb = true;
                                        break;
                                    }

                                }
                                if ((Employee_Shift_Name_DB != "No Shift" && Employee_OUT_PUNCH != ""))
                                {
                                    SSQL = "";
                                    SSQL = "Select * from Shift_mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " and ShiftDesc='" + Employee_Shift_Name_DB + "'";
                                    DataTable dt_ = new DataTable();
                                    dt_ = objdata.RptEmployeeMultipleDetails(SSQL);
                                    if (dt_.Rows.Count > 0)
                                    {
                                        //  Start_IN = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[0]["StartIN"].ToString();
                                        //  End_In = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[0]["EndIN"].ToString();
                                        StartOUT = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(dt_.Rows[0]["StartOUT_Days"])).ToString("dd/MM/yyyy") + " " + dt_.Rows[0]["EndTime"].ToString();
                                        //   EndOUT = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndOUT_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[0]["EndOUT"].ToString();
                                        EmpdateOUT_Check = Convert.ToDateTime(Employee_OUT_PUNCH);
                                        ShiftStartOUT_Check = Convert.ToDateTime(StartOUT);

                                        if (EmpdateOUT_Check < ShiftStartOUT_Check)
                                        {
                                            TimeSpan ts;
                                            ts = ShiftStartOUT_Check - EmpdateOUT_Check;
                                            EarlyOUT = ts.Hours.ToString("00") + ":" + ts.Minutes.ToString("00");
                                            Shift_Check_blb = true;
                                            //break;
                                        }
                                    }

                                }
                            }
                        }


                        //Week OF Day Check
                        bool Check_Week_Off_DOJ = false;
                        string Attn_Date_Day = DateTime.Parse(Date_Value_Str).DayOfWeek.ToString();
                        if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())
                        {

                            //'Check DOJ Date to Report Date
                            DateTime Week_Off_Date;
                            DateTime WH_DOJ_Date_Format;

                            if (((Emp_DS.Rows[intRow]["Wages"].ToString().Trim().ToUpper()) == ("STAFF").ToUpper()) || ((Emp_DS.Rows[intRow]["Wages"].ToString().Trim().ToUpper()) == ("Watch & Ward").ToUpper()))
                            {
                                if (DOJ_Date_Str == "")
                                {
                                    Week_Off_Date = Convert.ToDateTime(Date_Value_Str); //Report Date
                                    WH_DOJ_Date_Format = Convert.ToDateTime(DOJ_Date_Str);
                                    if (WH_DOJ_Date_Format <= Week_Off_Date)
                                    {
                                        Check_Week_Off_DOJ = true;
                                    }
                                    else
                                    {
                                        Check_Week_Off_DOJ = false;
                                    }
                                }
                                else
                                {
                                    Check_Week_Off_DOJ = true;
                                }
                            }
                            else
                            {
                                Check_Week_Off_DOJ = true;
                            }

                            Month_WH_Count = Month_WH_Count + 1;
                            if (isPresent == true)
                            {
                                if (NFH_Day_Check == false)
                                {
                                    if (halfPresent == "1")
                                    {
                                        Present_WH_Count = Convert.ToDecimal(Convert.ToDouble(Present_WH_Count) + (0.5));
                                    }
                                    else if (halfPresent == "0")
                                    {
                                        Present_WH_Count = Present_WH_Count + 1;
                                    }
                                }
                            }

                        }

                        if (isPresent == true)
                        {
                            if (halfPresent == "1")
                            {
                                Present_Count = Convert.ToDecimal(Convert.ToDouble(Present_Count) + (0.5));
                            }
                            else if (halfPresent == "0")
                            {
                                Present_Count = Present_Count + 1;
                            }
                        }
                        else
                        {
                            Appsent_Count = Appsent_Count + 1;
                        }
                        //'colIndex += shiftCount
                        //intK += 1


                        ////OT Hrs Checking
                        //string OT_Hrs_Save = "0";
                        //string HRS_Eligible_Checking = "0";
                        //if (Emp_DS.Rows[intRow]["OTEligible"].ToString().ToUpper() == "Yes".ToString().ToUpper())
                        //{
                        //    string[] Hrs_Spilit1 = Emp_Total_Work_Time_1.Split(':');
                        //    string Hrs_Str1 = Hrs_Spilit1[0].ToString();
                        //    if (Convert.ToDecimal(time_Check_dbl) >= Convert.ToDecimal(9))
                        //    {
                        //        string Minutes_Str1 = Hrs_Spilit1[1].ToString();
                        //        string Minus_Add1 = "0";
                        //        string Final_Hours1 = "0";
                        //        //if (Convert.ToDouble(Minutes_Str1) >= 11 && Convert.ToDouble(Minutes_Str1) <= 20)
                        //        //{
                        //        //    Minus_Add1 = "0.25";
                        //        //}
                        //        //if (Convert.ToDouble(Minutes_Str1) >= 21 && Convert.ToDouble(Minutes_Str1) <= 40)
                        //        //{
                        //        //    Minus_Add1 = "0.50";
                        //        //}
                        //        //if (Convert.ToDouble(Minutes_Str1) >= 41 && Convert.ToDouble(Minutes_Str1) <= 59)
                        //        //{
                        //        //    Minus_Add1 = "1";
                        //        //}

                        //        Final_Hours1 = ((Convert.ToDecimal(time_Check_dbl) - Convert.ToDecimal(8))).ToString();
                        //        OT_Hrs_Save = Final_Hours1;
                        //    }
                        //}

                        ////OT Hours Save Table

                        //Attendance Status
                        if (Pre_Abs == "Half Day")
                        {
                            Shift_Off_Status = "1";
                        }
                        else if (Pre_Abs == "Half Day" && Employee_Shift_Name_DB == "No Shift")
                        {
                            Shift_Off_Status = "2";
                        }
                        else
                        {
                            Shift_Off_Status = "3";
                        }


                        if (Pre_Abs == "Present")
                        {
                            Attn_Status = "P";

                            Ist_Half_Status = "P";
                            IInd_Half_Status = "P";
                        }
                        else if (Pre_Abs == "Half Day")
                        {
                            if (Pre_Abs == "Half Day")
                            {
                                Attn_Status = "P/A";

                                Ist_Half_Status = "P";
                                IInd_Half_Status = "A";
                            }
                            if (Pre_Abs == "Half Day" && Employee_Shift_Name_DB == "No Shift")
                            {
                                Attn_Status = "A/P";

                                Ist_Half_Status = "A";
                                IInd_Half_Status = "P";
                            }
                        }
                        else
                        {
                            Attn_Status = "A";

                            Ist_Half_Status = "A";
                            IInd_Half_Status = "A";
                        }


                        if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())
                        {
                            Attn_Status = "WO";

                            Ist_Half_Status = "WO";
                            IInd_Half_Status = "WO";
                        }

                        if (Present_WH_Count == Convert.ToDecimal(1) || Present_WH_Count == Convert.ToDecimal(0.5))
                        {
                            if (Pre_Abs == "Present")
                            {
                                Attn_Status = "WP";

                                Ist_Half_Status = "WP";
                                IInd_Half_Status = "WP";
                            }
                            else if (Pre_Abs == "Half Day")
                            {
                                if (Pre_Abs == "Half Day")
                                {
                                    Attn_Status = "WP/WO";

                                    Ist_Half_Status = "WP";
                                    IInd_Half_Status = "WO";
                                }
                                if (Pre_Abs == "Half Day" && Employee_Shift_Name_DB == "No Shift")
                                {
                                    Attn_Status = "WO/WP";

                                    Ist_Half_Status = "WO";
                                    IInd_Half_Status = "WP";
                                }
                            }
                            else
                            {
                                Attn_Status = "WO";

                                Ist_Half_Status = "WO";
                                IInd_Half_Status = "WO";
                            }

                        }

                        SSQL = "Select * from  Leave_Register_Mst where EmpNo = '" + Machine_ID_Str + "' and CompCode = '" + SessionCcode + "' ";
                        SSQL = SSQL + " And LocCode = '" + SessionLcode + "' and LeaveStatus = '3'";
                        SSQL += " And Convert(datetime,'" + Convert.ToDateTime(Date_Value_Str).ToString("dd/MM/yyyy") + "',103) ";
                        SSQL = SSQL + " between convert(datetime, FromDate,103) and convert(datetime, ToDate,103)";

                        DataTable dt_leave = objdata.RptEmployeeMultipleDetails(SSQL);


                        //if (dt_leave.Rows.Count > 0)
                        //{
                        //    Automatic_Status_Str = "Manual";
                        //    Attn_Status = dt_leave.Rows[0]["LOP"].ToString();
                        //    if (Convert.ToDecimal(dt_leave.Rows[0]["TotalDays"].ToString()) <= 1)
                        //    {
                        //        LeaveTaken = dt_leave.Rows[0]["TotalDays"].ToString();
                        //        Hours = "0";
                        //    }
                        //    else
                        //    {
                        //        LeaveTaken = "1";
                        //        Hours = "0";
                        //    }
                        //}


                        if (dt_leave.Rows.Count > 0 && (Emp_WH_Day).ToUpper() != (Attn_Date_Day).ToUpper())
                        {
                            if (Attn_Status == "A")
                            {
                                Attn_Status = dt_leave.Rows[0]["LOP"].ToString();

                                Ist_Half_Status = dt_leave.Rows[0]["LOP"].ToString();
                                IInd_Half_Status = dt_leave.Rows[0]["LOP"].ToString();
                            }
                            else
                            {
                                if (Attn_Status == "P/A")
                                {
                                    Attn_Status = "P/" + dt_leave.Rows[0]["LOP"].ToString();

                                    Ist_Half_Status = "P";
                                    IInd_Half_Status = dt_leave.Rows[0]["LOP"].ToString();

                                }
                                else if (Attn_Status == "A/P")
                                {
                                    Attn_Status = dt_leave.Rows[0]["LOP"].ToString() + "/P";

                                    Ist_Half_Status = dt_leave.Rows[0]["LOP"].ToString();
                                    IInd_Half_Status = "P";
                                }
                                else
                                {
                                    Attn_Status = "P/" + dt_leave.Rows[0]["LOP"].ToString();

                                    Ist_Half_Status = "P";
                                    IInd_Half_Status = dt_leave.Rows[0]["LOP"].ToString();
                                }
                            }

                            if (Convert.ToDecimal(dt_leave.Rows[0]["TotalDays"].ToString()) <= 1)
                            {
                                LeaveTaken = dt_leave.Rows[0]["TotalDays"].ToString();
                                Hours = "0";
                            }
                            else
                            {
                                LeaveTaken = "1";
                                Hours = "0";
                            }
                        }

                        SSQL = "Select * from Onduty_Mst where Convert(datetime,'" + Convert.ToDateTime(Date_Value_Str).ToString("dd/MM/yyyy") + "',103) ";
                        SSQL = SSQL + " between convert(datetime,ONDutyFromDate,103)";
                        SSQL = SSQL + " and convert(datetime,ONDutyToDate,103) and Status='3' and TokenNo='" + Machine_ID_Str + "'";

                        DataTable DT_O = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_O.Rows.Count > 0)
                        {
                            Automatic_Status_Str = "Manual";
                            if (DT_O.Rows[0]["WorkType"].ToString() == "Work From Home")
                            {
                                Attn_Status = "WFH";

                                Ist_Half_Status = "WFH";
                                IInd_Half_Status = "WFH";
                            }
                            else if (DT_O.Rows[0]["WorkType"].ToString() == "Work On Holiday")
                            {
                                Attn_Status = "WOH";

                                Ist_Half_Status = "WOH";
                                IInd_Half_Status = "WOH";
                            }
                            else if (DT_O.Rows[0]["WorkType"].ToString() == "Work Hours")
                            {
                                Attn_Status = "WH";

                                Ist_Half_Status = "WH";
                                IInd_Half_Status = "WH";

                            }
                            else if (DT_O.Rows[0]["WorkType"].ToString() == "Extra Hours")
                            {
                                Attn_Status = "EH";

                                Ist_Half_Status = "EH";
                                IInd_Half_Status = "EH";
                            }
                            else
                            {
                                if (Attn_Status == "A")
                                {
                                    Attn_Status = "OD";

                                    Ist_Half_Status = "OD";
                                    IInd_Half_Status = "OD";
                                }
                                else
                                {
                                    if (Attn_Status == "P/A")
                                    {
                                        Attn_Status = "P/OD";

                                        Ist_Half_Status = "P";
                                        IInd_Half_Status = "OD";
                                    }
                                    else if (Attn_Status == "A/P")
                                    {
                                        Attn_Status = "OD/P";

                                        Ist_Half_Status = "OD";
                                        IInd_Half_Status = "P";
                                    }
                                }
                            }
                            if (Convert.ToDecimal(DT_O.Rows[0]["Days"].ToString()) <= 1)
                            {
                                LeaveTaken = DT_O.Rows[0]["Days"].ToString();
                                Hours = DT_O.Rows[0]["Total_hrs"].ToString();
                            }
                            else
                            {
                                LeaveTaken = "1";
                                Hours = "0";
                            }
                        }

                        SSQL = "Select * from MstPermission where EmpNo = '" + Machine_ID_Str + "' and Convert(date,FDate,103)=CONVERT(Datetime,'" + Date_Value_Str + "',103)";
                        SSQL = SSQL + " and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and Status='3'";

                        DataTable DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_P.Rows.Count > 0)
                        {
                            Automatic_Status_Str = "Manual";
                            Attn_Status = "P";
                            LeaveTaken = "0";
                            Hours = DT_P.Rows[0]["PerMin"].ToString();

                            Ist_Half_Status = "P";
                            IInd_Half_Status = "P";
                        }

                        SSQL = "Select * from NFH_Mst where CONVERT(date,Datestr,103) >= CONVERT(date,'" + Date_Value_Str + "',103) and CONVERT(date,Datestr,103) <= CONVERT(date,'" + Date_Value_Str + "',103)";
                        SSQL += " And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";

                        DataTable NFH = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (NFH.Rows.Count > 0)
                        {
                            Attn_Status = "H";

                            Ist_Half_Status = "H";
                            IInd_Half_Status = "H";
                        }


                        //string SSQL = "";
                        DataTable DT_Check = new DataTable();
                        DataTable mDataSet = new DataTable();
                        //Update Employee Worked_Days
                        //SSQL = "Select * from LogTime_Days where MachineID='" + Get_Machine_ID + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Attn_Date_Str='" + Date_Value_Str + "'";
                        //mDataSet = objdata.RptEmployeeMultipleDetails(SSQL);
                        //if (mDataSet.Rows.Count != 0)
                        //{

                        SSQL = "Delete from LogTime_Days where MachineID='" + Get_Machine_ID + "' And CompCode='" + SessionCcode + "' And ";
                        SSQL = SSQL + " LocCode ='" + SessionLcode + "' And Attn_Date_Str='" + Date_Value_Str + "'";

                        objdata.RptEmployeeMultipleDetails(SSQL);


                        //    //SSQL = "Delete from OTHours where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And TranDate='" + Date_Value_Str + "'";
                        //    //objdata.RptEmployeeMultipleDetails(SSQL);


                        //}

                        SSQL = "Insert Into LogTime_Days(CompCode,LocCode,MachineID,ExistingCode,FirstName,LastName,DeptName,";
                        SSQL = SSQL + " Designation,DOJ,Wages,Present,Wh_Check,Wh_Count,Wh_Present_Count,Shift,Total_Hrs,Attn_Date_Str,Attn_Date,";
                        SSQL = SSQL + " TimeIN,TimeOUT,Total_Hrs1,TypeName,Present_Absent,Division,Multi_IN,Multi_OUT,OT_Hrs,LateIN,EarlyOUT,";
                        SSQL = SSQL + " Attn_Status,EntryStatus,ShiftOffStatus,LeaveTaken,TakenHours,CreateBy,CreateOn,Ist_Half_Status,IInd_Half_Status)";
                        SSQL = SSQL + " Values('" + SessionCcode + "','" + SessionLcode + "','" + Get_Machine_ID + "','" + Emp_DS.Rows[intRow]["ExistingCode"] + "',";
                        SSQL = SSQL + " '" + Emp_DS.Rows[intRow]["FirstName"] + "','" + Emp_DS.Rows[intRow]["LastName"] + "',";
                        SSQL = SSQL + " '" + Emp_DS.Rows[intRow]["DeptName"] + "','" + Emp_DS.Rows[intRow]["Designation"] + "',";
                        SSQL = SSQL + " '" + Emp_DS.Rows[intRow]["DOJ"] + "','" + Emp_DS.Rows[intRow]["Wages"] + "','" + Present_Count + "',";
                        SSQL = SSQL + " '" + Check_Week_Off_DOJ + "','" + Month_WH_Count + "','" + Present_WH_Count + "','" + Employee_Shift_Name_DB + "',";
                        SSQL = SSQL + " '" + time_Check_dbl + "','" + Date_Value_Str + "','" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + "',";
                        SSQL = SSQL + " '" + INTime + "','" + OUTTime + "','" + Emp_Total_Work_Time_1 + "','" + ShiftType + "','" + Pre_Abs + "',";
                        SSQL = SSQL + " '" + Emp_DS.Rows[intRow]["Division"].ToString() + "','" + Multi_IN_Store + "','" + Multi_OUT_Store + "',";
                        SSQL = SSQL + " '0','" + LateIN + "','" + EarlyOUT + "','" + Attn_Status + "','" + Automatic_Status_Str + "',";
                        SSQL = SSQL + " '" + Shift_Off_Status + "','" + LeaveTaken + "','" + Hours + "','" + SessionUserName + "',GetDate(),";
                        SSQL = SSQL + " '" + Ist_Half_Status + "','" + IInd_Half_Status + "')";
                        objdata.RptEmployeeMultipleDetails(SSQL);


                        //Log_ImproperDays
                        //if (ShiftType.ToUpper().ToString() == "Improper".ToUpper().ToString())
                        //{
                        //    SSQL = "Select * from Log_ImproperDays where MachineID='" + Get_Machine_ID + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Attn_Date_Str='" + Date_Value_Str + "'";
                        //    mDataSet = objdata.RptEmployeeMultipleDetails(SSQL);
                        //    if (mDataSet.Rows.Count != 0)
                        //    {
                        //        SSQL = "Delete from Log_ImproperDays where MachineID='" + Get_Machine_ID + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Attn_Date_Str='" + Date_Value_Str + "'";
                        //        objdata.RptEmployeeMultipleDetails(SSQL);
                        //    }
                        //    SSQL = "Insert Into Log_ImproperDays(CompCode,LocCode,MachineID,ExistingCode,Attn_Date_Str,TimeIN,TimeOUT,Total_Hrs1,TypeName,Total_Hrs) Values('" + SessionCcode + "','" + SessionLcode + "',";
                        //    SSQL = SSQL + "'" + Get_Machine_ID + "','" + Emp_DS.Rows[intRow]["ExistingCode"] + "','" + Date_Value_Str + "','" + INTime + "','" + OUTTime + "','" + Emp_Total_Work_Time_1 + "',";
                        //    SSQL = SSQL + "'" + ShiftType + "','" + time_Check_dbl + "')";
                        //    objdata.RptEmployeeMultipleDetails(SSQL);
                        //}


                        Present_Count = 0;
                        Check_Week_Off_DOJ = false;
                        Month_WH_Count = 0;
                        Present_WH_Count = 0;
                        Employee_Shift_Name_DB = "No Shift";
                        //'Employee_Shift_Name_DB
                        //'Final_Count = Present_Count
                        //'Month_WH_Count
                        //'Present_WH_Count
                        //'time_Check_dbl
                    }

                    intI += 1;
                    Total_Days_Count = 0;
                    Final_Count = 0;
                    Appsent_Count = 0;
                    Present_Count = 0;
                    //Month_WH_Count = 0;
                    Present_WH_Count = 0;
                    NFH_Days_Count = 0;
                    NFH_Days_Present_Count = 0;
                }
            }
        }
        catch (Exception ex)
        {

        }
    }

    public void Get_Working_Days_Save_DB_22072023_Kavin_istIN_Last_Out(string Get_Machine_ID, string Get_Punching_Date1, string Get_Punching_Date2)
    {
        try
        {
            long Random_No_Fixed = 1;
            DateTime Date1 = Convert.ToDateTime(Get_Punching_Date1);
            DateTime Date2 = Convert.ToDateTime(Get_Punching_Date2);

            int daycount = (int)((Date2 - Date1).TotalDays);
            int daysAdded = daycount + 1;

            int intI;
            int intK;
            int intCol;
            string Fin_Year = "";
            string Months_Full_Str = "";
            string Date_Col_Str = "";
            int Month_Int = 1;
            string Spin_Machine_ID_Str = "";

            string[] Time_Minus_Value_Check;

            DataTable mLocalDS = new DataTable();

            DataTable mLocalDS1 = new DataTable();

            //Attn_Flex Col Add Var
            string[] Att_Date_Check;
            string Att_Already_Date_Check;
            string Att_Year_Check = "";
            int Month_Name_Change;
            string halfPresent = "0";
            int EPay_Total_Days_Get = 0;
            intCol = 4;
            Month_Name_Change = 1;


            EPay_Total_Days_Get = 1;

            intI = 2;
            intK = 1;

            bool ErrFlag = false;


            DataTable Emp_DS = new DataTable();

            SSQL = "Select * from Employee_Mst where CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "'";
            SSQL = SSQL + " And MachineID='" + Get_Machine_ID + "'";
            Emp_DS = objdata.RptEmployeeMultipleDetails(SSQL);

            if (Emp_DS.Rows.Count > 0)
            {
                ErrFlag = false;
            }
            else
            {
                ErrFlag = true;
            }
            if (!ErrFlag)
            {

                for (int intRow = 0; intRow < Emp_DS.Rows.Count; intRow++)
                {
                    intK = 1;

                    string Emp_Total_Work_Time_1 = "00:00";
                    //Get Employee Week OF DAY
                    DataTable DS_WH = new DataTable();
                    string Emp_WH_Day;
                    string DOJ_Date_Str;
                    string MachineID1 = Emp_DS.Rows[intRow]["MachineID"].ToString();

                    DOJ_Date_Str = Emp_DS.Rows[intRow]["DOJ"].ToString();

                    int colIndex = intK;
                    string DayofWeekName = "";
                    decimal Weekoff_Count = 0;
                    isPresent = false;
                    bool isWHPresent = false;
                    decimal Present_Count = 0;
                    decimal Present_WH_Count = 0;
                    int Appsent_Count = 0;
                    decimal Final_Count = 0;
                    decimal Total_Days_Count = 0;
                    string Already_Date_Check;
                    int Days_Insert_RowVal = 0;
                    decimal FullNight_Shift_Count = 0;
                    int NFH_Days_Count = 0;
                    decimal NFH_Days_Present_Count = 0;
                    Already_Date_Check = "";
                    string Year_Check = "";
                    string Time_IN_Str = "";
                    string Time_Out_Str = "";
                    int g = 1;

                    double OT_Time;

                    OT_Time = 0;

                    string INTime = "";
                    string Multi_IN_Store = "";
                    string Multi_OUT_Store = "";
                    string OUTTime = "";

                    for (intCol = 0; (intCol <= (daysAdded - 1)); intCol++)
                    {

                        Emp_Total_Work_Time_1 = "00:00";
                        string Machine_ID_Str = "";
                        string OT_Week_OFF_Machine_No;
                        string Date_Value_Str = "";
                        string Total_Time_get = "";
                        string Final_OT_Work_Time_1 = "";
                        string Attn_Status = "";
                        string LeaveTaken = "0";
                        string Hours = "0";
                        string Shift_Off_Status = "";
                        //DataSet mLocalDS = new DataSet();

                        //DataTable mLocalDS = new DataTable();

                        decimal Month_WH_Count = 0;
                        int j = 0;
                        double time_Check_dbl = 0;
                        string Date_Value_Str1 = "";
                        string Employee_Shift_Name_DB = "No Shift";
                        isPresent = false;
                        isWHPresent = false;

                        //Shift Change Check Variable Declaration Start
                        DateTime InTime_Check = new DateTime();
                        DateTime InToTime_Check = new DateTime();
                        TimeSpan InTime_TimeSpan;
                        string From_Time_Str = "";
                        string To_Time_Str = "";
                        //DataSet DS_InTime = new DataSet();
                        DataTable DS_Time = new DataTable();
                        //DataSet DS_Time = new DataSet();
                        DataTable DS_InTime = new DataTable();
                        DateTime EmpdateIN_Change = new DateTime();
                        DataTable InsertData = new DataTable();
                        string Final_InTime = "";
                        string Final_OutTime = "";
                        string Final_Shift = "";

                        int K = 0;
                        bool Shift_Check_blb = false;
                        string Shift_Start_Time_Change;
                        string Shift_End_Time_Change;
                        string Employee_Time_Change = "";
                        DateTime ShiftdateStartIN_Change = new DateTime();
                        DateTime ShiftdateEndIN_Change = new DateTime();

                        //Shift Change Check Variable Declaration End
                        string Employee_Punch = "";
                        string Employee_OUT_PUNCH = "";
                        Spin_Machine_ID_Str = Emp_DS.Rows[intRow]["MachineID"].ToString();

                        if (Spin_Machine_ID_Str == "1015")
                        {
                            Spin_Machine_ID_Str = "1015";
                        }

                        Machine_ID_Str = Emp_DS.Rows[intRow]["MachineID"].ToString();//UTF8Encryption()
                                                                                     //Machine_ID_Str = Emp_DS.Rows[intRow]["MachineID_Encrypt"].ToString();
                        OT_Week_OFF_Machine_No = Emp_DS.Rows[intRow]["MachineID"].ToString();
                        Date_Value_Str = Convert.ToDateTime(Get_Punching_Date1).AddDays(intCol).ToShortDateString();
                        Date_Value_Str1 = Convert.ToDateTime(Date_Value_Str).AddDays(1).ToShortDateString();

                        string Out_Punch_Date = Convert.ToDateTime(Get_Punching_Date1).AddDays(-1).ToShortDateString();
                        string Previous_Date = Convert.ToDateTime(Date_Value_Str).AddDays(-1).ToShortDateString();


                        //Weekly off upload table check
                        DateTime da = Convert.ToDateTime(Date_Value_Str.ToString());
                        string UploadMonth = da.ToString("MMMM");
                        string UploadYear = da.Year.ToString();
                        DataTable DT_WH_UP = new DataTable();
                        SSQL = "Select * from Mstweekoff_Upload_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And EmpNo='" + Emp_DS.Rows[intRow]["MachineID"].ToString() + "' And Month='" + UploadMonth + "' And Year='" + UploadYear + "'";
                        DT_WH_UP = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (DT_WH_UP.Rows.Count != 0)
                        {
                            Emp_WH_Day = DT_WH_UP.Rows[0]["Weekoff"].ToString();
                        }
                        else
                        {
                            Emp_WH_Day = Emp_DS.Rows[intRow]["WeekOff"].ToString();
                        }


                        //TimeIN Get

                        Multi_IN_Store = "";
                        Multi_OUT_Store = "";
                        string Check_Previous_Date_S3 = "No";
                        Automatic_Status_Str = "Automatic";

                        //SSQL = "Select Top 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                        //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";
                        //mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                        //check with Previous Day Shift3
                        SSQL = "Select Top 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Previous_Date).ToString("yyyy/MM/dd") + " " + "19:00' ";
                        SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:45' Order by TimeIN ASC";

                        mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (mLocalDS.Rows.Count != 0)
                        {
                            SSQL = "Select Top 1 TimeOut from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And TimeOut >='" + Convert.ToDateTime(Previous_Date).ToString("yyyy/MM/dd") + " " + "11:00' ";
                            SSQL = SSQL + " And TimeOut <='" + Convert.ToDateTime(Previous_Date).ToString("yyyy/MM/dd") + " " + "22:59' Order by TimeOut ASC";
                            mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (mLocalDS.Rows.Count == 0)
                            {
                                Check_Previous_Date_S3 = "Yes";

                                SSQL = "Select Top 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' ";
                                SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:50' Order by TimeIN ASC";

                                mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                                //SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "11:30' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "06:30' Order by TimeIN ASC";
                                //mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                            }
                            else
                            {
                                SSQL = "Select Top 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' ";
                                SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";

                                mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                            }
                        }
                        else
                        {
                            SSQL = "Select Top 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' And ";
                            SSQL = SSQL + " TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";

                            mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                        }

                        if (Machine_ID_Str == "HqkNX5fl7DFCIm9t/Zq5Fw==")
                        {
                            Machine_ID_Str = "HqkNX5fl7DFCIm9t/Zq5Fw==";
                        }

                        ///Shift Check And Out Query Change
                        DataTable Shift_Ds1 = new DataTable();
                        string Start_IN1 = "";
                        string End_In1 = "";
                        string Shift_Name_Store1 = "No Shift";
                        DateTime ShiftdateStartIN_Check1 = new DateTime();
                        DateTime ShiftdateEndIN_Check1 = new DateTime();
                        DateTime EmpdateIN_Check1 = new DateTime();
                        if (mLocalDS.Rows.Count == 0)
                        {
                            Employee_Punch = "";
                        }
                        else
                        {
                            Employee_Punch = mLocalDS.Rows[0][0].ToString();
                        }
                        string Shift_Name_Store = "";
                        bool Shift_Check_blb_Check = false;

                        if (mLocalDS.Rows.Count != 0)
                        {
                            SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            if (Emp_DS.Rows[intRow]["ShiftType"].ToString().ToUpper() == "GENERAL".ToString().ToUpper())
                            {
                                SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                            }
                            else
                            {
                                //SSQL = SSQL + " And ShiftDesc <> 'GENERAL'";
                            }
                            SSQL = SSQL + " Order by ShiftDesc Asc";
                            Shift_Ds1 = objdata.RptEmployeeMultipleDetails(SSQL);
                            if (Shift_Ds1.Rows.Count != 0)
                            {
                                SSQL = "Select * from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";

                                if (Emp_DS.Rows[intRow]["ShiftType"].ToString().ToUpper() == "GENERAL".ToString().ToUpper()) // || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Watch & Ward").ToUpper()) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Manager").ToUpper()))
                                {
                                    SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                                }
                                else
                                {
                                    //SSQL = SSQL + " And ShiftDesc like '%SHIFT%'";
                                }

                                Shift_Ds1 = objdata.RptEmployeeMultipleDetails(SSQL);
                                Shift_Check_blb = false;
                                for (K = 0; K < Shift_Ds1.Rows.Count; K++)
                                {
                                    Start_IN1 = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds1.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds1.Rows[K]["StartIN"].ToString();
                                    End_In1 = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds1.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds1.Rows[K]["EndIN"].ToString();

                                    ShiftdateStartIN_Check1 = Convert.ToDateTime(Start_IN1);
                                    ShiftdateEndIN_Check1 = Convert.ToDateTime(End_In1);
                                    EmpdateIN_Check1 = Convert.ToDateTime(Employee_Punch);
                                    if (EmpdateIN_Check1 >= ShiftdateStartIN_Check1 && EmpdateIN_Check1 <= ShiftdateEndIN_Check1)
                                    {
                                        Shift_Name_Store1 = Shift_Ds1.Rows[K]["ShiftDesc"].ToString();
                                        Employee_Shift_Name_DB = Shift_Ds1.Rows[K]["ShiftDesc"].ToString();
                                        Shift_Check_blb_Check = true;
                                        break;
                                    }
                                }
                                if (Shift_Check_blb_Check == false)
                                {
                                    Employee_Shift_Name_DB = "No Shift";
                                }
                            }
                            else
                            {
                                Shift_Name_Store = "No Shift";
                                Employee_Shift_Name_DB = "No Shift";
                            }
                        }
                        else
                        {
                            Shift_Name_Store = "No Shift";
                            Employee_Shift_Name_DB = "No Shift";
                        }

                        //Time IN Change
                        if (SessionLcode.ToString().ToUpper() == "PRECOT - H".ToString().ToUpper())
                        {
                            if (mLocalDS.Rows.Count != 0)
                            {
                                string Display_Value = "";
                                DataTable DT_RS_H = new DataTable();
                                DateTime timeValue = Convert.ToDateTime(mLocalDS.Rows[0]["TimeIN"].ToString());
                                Display_Value = timeValue.ToString("HH:mm").ToString();
                                SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' and StartTime='" + Display_Value + "'";
                                DT_RS_H = objdata.RptEmployeeMultipleDetails(SSQL);
                                if (DT_RS_H.Rows.Count != 0)
                                {
                                    //Time in Change here
                                    string Final_Time_In = "";
                                    string GetRndpm = GetRandom(Convert.ToInt32(Random_No_Fixed), 15);
                                    Random_No_Get = Convert.ToInt64(GetRndpm);
                                    DateTime NewDT = Convert.ToDateTime(mLocalDS.Rows[0]["TimeIN"].ToString());

                                    NewDT = NewDT.AddMinutes(Random_No_Get); //'It adds Random Minutes from the Time IN datetime.
                                    Final_Time_In = Convert.ToDateTime(NewDT).ToString("yyyy/MM/dd HH:mm:ss");
                                    //Final_Time_In = (Convert.ToDateTime(NewDT.ToString("yyyy/MM/dd HH:mm:ss"))).ToString();
                                    SSQL = "Select cast('" + Final_Time_In + "' as datetime) as InTime";


                                    DT_RS_H = objdata.RptEmployeeMultipleDetails(SSQL);

                                    if (DT_RS_H.Rows.Count != 0)
                                    {
                                        SSQL = "Update LogTime_IN set TimeIN='" + Convert.ToDateTime(DT_RS_H.Rows[0]["InTime"]).ToString("yyyy/MM/dd HH:mm:ss") + "' ";
                                        SSQL = SSQL + " Where MachineID='" + Machine_ID_Str + "' And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " And TimeIN ='" + Convert.ToDateTime(mLocalDS.Rows[0]["TimeIN"]).ToString("yyyy/MM/dd HH:mm:ss") + "'";
                                        objdata.RptEmployeeMultipleDetails(SSQL);

                                        mLocalDS.Rows[0]["TimeIN"] = DT_RS_H.Rows[0]["InTime"];
                                    }
                                }
                            }
                        }

                        //TimeOUT Get
                        if (mLocalDS.Rows.Count != 0)
                        {
                            if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT3".ToString().ToUpper())
                            {
                                SSQL = "Select Top 1 TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "13:00' And ";
                                SSQL = SSQL + " TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "10:00' Order by TimeOUT Desc";
                            }
                            else if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT5".ToString().ToUpper())
                            {
                                SSQL = "Select Top 1 TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "17:00' ";
                                SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "11:00' Order by TimeOUT Desc";
                            }
                            else
                            {
                                if (Check_Previous_Date_S3 == "Yes")
                                {
                                    SSQL = "Select Top 1 TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' ";
                                    SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "08:59' Order by TimeOUT Desc";
                                }
                                else
                                {
                                    if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT1".ToString().ToUpper() || Shift_Name_Store1.ToString().ToUpper() == "SHIFT4".ToString().ToUpper() || Shift_Name_Store1.ToString().ToUpper() == "GENERAL".ToString().ToUpper())
                                    {
                                        SSQL = "Select Top 1 TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "06:00' ";
                                        SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "00:01' Order by TimeOUT Desc";
                                    }
                                    else
                                    {
                                        if (mLocalDS.Rows.Count != 0)
                                        {
                                            SSQL = "Select Top 1 TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                            SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "06:00' ";
                                            SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "08:00' Order by TimeOUT Desc";
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            SSQL = "Select Top 1 TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' ";
                            SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "00:01' Order by TimeOUT Desc";
                        }
                        mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);

                        //Time Out Change
                        if (SessionLcode.ToString().ToUpper() == "PRECOT - H".ToString().ToUpper())
                        {
                            if (mLocalDS1.Rows.Count != 0)
                            {
                                string Display_Value = "";
                                DataTable DT_RS_H = new DataTable();
                                DateTime timeValue = Convert.ToDateTime(mLocalDS1.Rows[0]["TimeOUT"].ToString());
                                Display_Value = timeValue.ToString("HH:mm").ToString();
                                SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' and EndTime='" + Display_Value + "'";
                                DT_RS_H = objdata.RptEmployeeMultipleDetails(SSQL);
                                if (DT_RS_H.Rows.Count != 0)
                                {
                                    //Time in Change here
                                    string Final_Time_In = "";
                                    string GetRndpm = GetRandom(Convert.ToInt32(Random_No_Fixed), 15);
                                    Random_No_Get = Convert.ToInt64(GetRndpm);
                                    DateTime NewDT = Convert.ToDateTime(mLocalDS1.Rows[0]["TimeOUT"].ToString());

                                    NewDT = NewDT.AddMinutes(Random_No_Get); //'It adds Random Minutes from the Time IN datetime.
                                    Final_Time_In = Convert.ToDateTime(NewDT).ToString("yyyy/MM/dd HH:mm:ss");
                                    //Final_Time_In = (Convert.ToDateTime(NewDT.ToString("yyyy/MM/dd HH:mm:ss"))).ToString();
                                    SSQL = "Select cast('" + Final_Time_In + "' as datetime) as OutTime";
                                    DT_RS_H = objdata.RptEmployeeMultipleDetails(SSQL);
                                    if (DT_RS_H.Rows.Count != 0)
                                    {
                                        SSQL = "Update LogTime_OUT set TimeOUT='" + Convert.ToDateTime(DT_RS_H.Rows[0]["OutTime"]).ToString("yyyy/MM/dd HH:mm:ss") + "' where MachineID='" + Machine_ID_Str + "'";
                                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " And TimeOUT ='" + Convert.ToDateTime(mLocalDS1.Rows[0]["TimeOUT"]).ToString("yyyy/MM/dd HH:mm:ss") + "'";
                                        objdata.RptEmployeeMultipleDetails(SSQL);

                                        mLocalDS1.Rows[0]["TimeOUT"] = DT_RS_H.Rows[0]["OutTime"];
                                    }
                                }
                            }
                        }


                        //if (mLocalDS.Rows.Count == 0 && mLocalDS1.Rows.Count == 0)
                        //{
                        //    //Here Out Punch Check
                        //    //SSQL = OutPunch_Get(Machine_ID_Str, Date_Value_Str, Date_Value_Str1, Out_Punch_Date);
                        //    //mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                        //}

                        //Shift Change Check Start
                        //if (mLocalDS.Rows.Count != 0)
                        //{
                        //    InTime_Check = Convert.ToDateTime(mLocalDS.Rows[0]["TimeIN"].ToString());
                        //    InToTime_Check = InTime_Check.AddHours(2);

                        //    InTime_Check = Convert.ToDateTime(string.Format(Convert.ToString(InTime_Check), "HH:mm:ss"));
                        //    InToTime_Check = Convert.ToDateTime(string.Format(Convert.ToString(InToTime_Check), "HH:mm:ss"));

                        //    //Old Time check error for 24 format

                        //    string TimeIN = InTime_Check.ToString();
                        //    string[] TimeIN_Split = TimeIN.Split(' ');
                        //    string TimeIN1 = TimeIN_Split[1].ToString();
                        //    string[] final = TimeIN1.Split(':');
                        //    string Final_IN = "";
                        //    if (Convert.ToInt32(InTime_Check.Hour) >= 10)
                        //    {
                        //        if (Convert.ToInt32(InTime_Check.Minute) >= 10)
                        //        {
                        //            Final_IN = InTime_Check.Hour + ":" + InTime_Check.Minute;
                        //        }
                        //        else
                        //        {
                        //            Final_IN = InTime_Check.Hour + ":0" + InTime_Check.Minute;
                        //        }
                        //    }
                        //    else
                        //    {
                        //        if (Convert.ToInt32(InTime_Check.Minute) >= 10)
                        //        {
                        //            Final_IN = "0" + InTime_Check.Hour + ":" + InTime_Check.Minute;
                        //        }
                        //        else
                        //        {
                        //            Final_IN = "0" + InTime_Check.Hour + ":0" + InTime_Check.Minute;
                        //        }
                        //    }


                        //    string TimeOUT = InToTime_Check.ToString();
                        //    string[] TimeOUT_Split = TimeOUT.Split(' ');
                        //    string TimeOUT1 = TimeOUT_Split[1].ToString();
                        //    string[] final1 = TimeOUT1.Split(':');
                        //    string Final_IN1 = "";
                        //    if (Convert.ToInt32(InToTime_Check.Hour) >= 10)
                        //    {
                        //        if (Convert.ToInt32(InToTime_Check.Minute) >= 10)
                        //        {
                        //            Final_IN1 = InToTime_Check.Hour + ":" + InToTime_Check.Minute;
                        //        }
                        //        else
                        //        {
                        //            Final_IN1 = InToTime_Check.Hour + ":0" + InToTime_Check.Minute;
                        //        }
                        //    }
                        //    else
                        //    {
                        //        if (Convert.ToInt32(InToTime_Check.Minute) >= 10)
                        //        {
                        //            Final_IN1 = "0" + InToTime_Check.Hour + ":" + InToTime_Check.Minute;
                        //        }
                        //        else
                        //        {
                        //            Final_IN1 = "0" + InToTime_Check.Hour + ":0" + InToTime_Check.Minute;
                        //        }
                        //    }
                        //    string Final_IN_Date = InTime_Check.Date.ToString("dd/MM/yyyy");
                        //    string Final_IN_Date1 = InToTime_Check.Date.ToString("dd/MM/yyyy");
                        //    //string[] Night_Time_Check = Final_IN.Split(':');
                        //    ////Two Hours OutTime Check
                        //    //if (Night_Time_Check[0] == "00")
                        //    //{
                        //    //    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                        //    //            " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                        //    //}
                        //    //else
                        //    //{
                        //    //    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                        //    //            " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                        //    //}
                        //    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                        //                " And TimeOUT >='" + Convert.ToDateTime(Final_IN_Date).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN + "' And TimeOUT <='" + Convert.ToDateTime(Final_IN_Date1).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                        //    DS_Time = objdata.RptEmployeeMultipleDetails(SSQL);
                        //    if (DS_Time.Rows.Count != 0)
                        //    {
                        //        //After Out In Time Check
                        //        DateTime OUT_Winth_InTime_Check = Convert.ToDateTime(DS_Time.Rows[0]["TimeOUT"].ToString());
                        //        if (Convert.ToInt32(OUT_Winth_InTime_Check.Hour) >= 10)
                        //        {
                        //            if (Convert.ToInt32(OUT_Winth_InTime_Check.Minute) >= 10)
                        //            {
                        //                Final_IN1 = OUT_Winth_InTime_Check.Hour + ":" + OUT_Winth_InTime_Check.Minute;
                        //            }
                        //            else
                        //            {
                        //                Final_IN1 = OUT_Winth_InTime_Check.Hour + ":0" + OUT_Winth_InTime_Check.Minute;
                        //            }
                        //        }
                        //        else
                        //        {
                        //            if (Convert.ToInt32(OUT_Winth_InTime_Check.Minute) >= 10)
                        //            {
                        //                Final_IN1 = "0" + OUT_Winth_InTime_Check.Hour + ":" + OUT_Winth_InTime_Check.Minute;
                        //            }
                        //            else
                        //            {
                        //                Final_IN1 = "0" + OUT_Winth_InTime_Check.Hour + ":0" + OUT_Winth_InTime_Check.Minute;
                        //            }
                        //        }
                        //        string After_Final_Out_Date1 = OUT_Winth_InTime_Check.Date.ToString("dd/MM/yyyy");

                        //        if (After_Final_Out_Date1 == Date_Value_Str1)
                        //        {
                        //            SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'" +
                        //                   " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                        //        }
                        //        else
                        //        {
                        //            SSQL = "Select TimeIN from LogTime_IN where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                        //            " And TimeIN >='" + Convert.ToDateTime(After_Final_Out_Date1).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                        //        }
                        //        DS_InTime = objdata.RptEmployeeMultipleDetails(SSQL);
                        //        if (DS_InTime.Rows.Count != 0)
                        //        {
                        //            //DataSet Shift_DS_Change = new DataSet();

                        //            DataTable Shift_DS_Change = new DataTable();

                        //            Final_InTime = DS_InTime.Rows[0]["TimeIN"].ToString();
                        //            //Check With IN Time Shift
                        //            SSQL = "Select * from Shift_Mst Where ShiftDesc like '%SHIFT%'";
                        //            SSQL = SSQL + " And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        //            Shift_DS_Change = objdata.RptEmployeeMultipleDetails(SSQL);
                        //            Shift_Check_blb = false;
                        //            for (int k = 0; k < Shift_DS_Change.Rows.Count; k++)
                        //            {
                        //                Shift_Start_Time_Change = Date_Value_Str + " " + Shift_DS_Change.Rows[k]["StartIN"].ToString();
                        //                if (Shift_DS_Change.Rows[k]["EndIN_Days"].ToString() == "1")
                        //                {
                        //                    Shift_End_Time_Change = Date_Value_Str1 + " " + Shift_DS_Change.Rows[k]["EndIN"].ToString();
                        //                }
                        //                else
                        //                {
                        //                    Shift_End_Time_Change = Date_Value_Str + " " + Shift_DS_Change.Rows[k]["EndIN"].ToString();
                        //                }

                        //                ShiftdateStartIN_Change = System.Convert.ToDateTime(Shift_Start_Time_Change);
                        //                ShiftdateEndIN_Change = System.Convert.ToDateTime(Shift_End_Time_Change);

                        //                if (EmpdateIN_Change >= ShiftdateStartIN_Change && EmpdateIN_Change <= ShiftdateEndIN_Change)
                        //                {
                        //                    Final_Shift = Shift_DS_Change.Rows[k]["ShiftDesc"].ToString();
                        //                    Shift_Check_blb = true;
                        //                    break;
                        //                }
                        //                ShiftdateStartIN_Change = System.Convert.ToDateTime(Shift_Start_Time_Change);
                        //                ShiftdateEndIN_Change = System.Convert.ToDateTime(Shift_End_Time_Change);
                        //                EmpdateIN_Change = System.Convert.ToDateTime(Final_InTime);
                        //                if (EmpdateIN_Change >= ShiftdateStartIN_Change && EmpdateIN_Change <= ShiftdateEndIN_Change)
                        //                {
                        //                    Final_Shift = Shift_DS_Change.Rows[k]["ShiftDesc"].ToString();
                        //                    Shift_Check_blb = true;
                        //                    break;
                        //                }
                        //            }
                        //            if (Shift_Check_blb == true)
                        //            {

                        //                //IN Time Query Update
                        //                string Querys = "";
                        //                Querys = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'" +
                        //                " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                        //                mLocalDS = objdata.RptEmployeeMultipleDetails(Querys);

                        //                if (Final_Shift.ToUpper() == "SHIFT2")
                        //                {
                        //                    Querys = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                        //                    " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "13:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "03:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                        //                }
                        //                else
                        //                {
                        //                    Querys = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                        //                            " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "17:40' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";

                        //                }
                        //                mLocalDS1 = objdata.RptEmployeeMultipleDetails(Querys);
                        //            }
                        //            else
                        //            {
                        //                //Get Employee In Time
                        //                SSQL = "Select TimeIN from LogTime_IN where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                        //                " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                        //                mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                        //                //TimeOUT Get
                        //                SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                        //                       " And TimeOUT >'" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                        //                mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                        //            }
                        //        }
                        //        else
                        //        {
                        //            //Get Employee In Time
                        //            SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'" +
                        //                   " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                        //            mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                        //            //TimeOUT Get
                        //            //SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                        //            //      " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                        //            SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                        //            " And TimeOUT >'" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "23:55" + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";

                        //            mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                        //            if (mLocalDS1.Rows.Count == 0)
                        //            {
                        //                SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                        //                " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";

                        //                mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                        //            }

                        //        }
                        //    }
                        //    else
                        //    {
                        //        //Get Employee In Time
                        //        SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'" +
                        //               " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                        //        mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                        //        //TimeOUT Get
                        //        SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                        //              " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                        //        mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                        //    }
                        //}
                        //Shift Change Check End 


                        if (mLocalDS.Rows.Count <= 0)
                        {
                            Time_IN_Str = "";
                            INTime = "";
                        }
                        else
                        {
                            DateTime datetime1 = Convert.ToDateTime(mLocalDS.Rows[0][0].ToString());
                            INTime = datetime1.ToString("hh:mm tt");
                            DataTable DT_MUL_IN = new DataTable();
                            //SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                            //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";
                            //SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                            //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Previous_Date).ToString("yyyy/MM/dd") + " " + "19:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:45' Order by TimeIN ASC";
                            //DT_MUL_IN = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (Check_Previous_Date_S3 == "Yes")
                            {
                                SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' ";
                                SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:50' Order by TimeIN ASC";

                                DT_MUL_IN = objdata.RptEmployeeMultipleDetails(SSQL);
                            }
                            else
                            {
                                SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' ";
                                SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";

                                DT_MUL_IN = objdata.RptEmployeeMultipleDetails(SSQL);
                            }
                            for (int IN_M = 0; IN_M < DT_MUL_IN.Rows.Count; IN_M++)
                            {
                                DateTime datetime_INM = Convert.ToDateTime(DT_MUL_IN.Rows[IN_M][0].ToString());
                                if (IN_M == 0)
                                {
                                    Multi_IN_Store = datetime_INM.ToString("hh:mm tt");
                                }
                                else
                                {
                                    Multi_IN_Store = Multi_IN_Store + "," + datetime_INM.ToString("hh:mm tt");
                                }
                            }
                            //INTime = string.Format("{0:hh:mm tt}", mLocalDS.Rows[0][0].ToString());
                        }

                        if (mLocalDS1.Rows.Count <= 0)
                        {
                            Time_Out_Str = "";
                            OUTTime = "";
                        }
                        else
                        {
                            DateTime datetime = Convert.ToDateTime(mLocalDS1.Rows[mLocalDS1.Rows.Count - 1][0].ToString());
                            OUTTime = datetime.ToString("hh:mm tt");
                            //TimeOUT Get
                            DataTable DT_MUL_OUT = new DataTable();
                            if (mLocalDS.Rows.Count != 0)
                            {
                                if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT3".ToString().ToUpper())
                                {
                                    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "13:00' ";
                                    SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "10:00' Order by TimeOUT Asc";
                                }
                                if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT5".ToString().ToUpper())
                                {
                                    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "17:00' ";
                                    SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "11:00' Order by TimeOUT Asc";
                                }
                                else
                                {
                                    if (Check_Previous_Date_S3 == "Yes")
                                    {
                                        SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' ";
                                        SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "08:59' Order by TimeOUT Asc";
                                    }
                                    else
                                    {
                                        if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT1".ToString().ToUpper() || Shift_Name_Store1.ToString().ToUpper() == "SHIFT4".ToString().ToUpper() || Shift_Name_Store1.ToString().ToUpper() == "GENERAL".ToString().ToUpper())
                                        {
                                            SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                            SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "06:00' ";
                                            SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "00:01' Order by TimeOUT Asc";
                                        }
                                        else
                                        {
                                            if (Time_IN_Str != "")
                                            {
                                                SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                                SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "06:00' ";
                                                SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "08:00' Order by TimeOUT Asc";
                                            }
                                        }
                                    }

                                }
                            }
                            else
                            {
                                SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' ";
                                SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "00:01' Order by TimeOUT Asc";
                            }

                            DT_MUL_OUT = objdata.RptEmployeeMultipleDetails(SSQL);

                            for (int IN_O = 0; IN_O < DT_MUL_OUT.Rows.Count; IN_O++)
                            {
                                DateTime datetime_INO = Convert.ToDateTime(DT_MUL_OUT.Rows[IN_O][0].ToString());
                                if (IN_O == 0)
                                {
                                    Multi_OUT_Store = datetime_INO.ToString("hh:mm tt");
                                }
                                else
                                {
                                    Multi_OUT_Store = Multi_OUT_Store + "," + datetime_INO.ToString("hh:mm tt");
                                }
                            }

                            //OUTTime = string.Format(Convert.ToString(datetime), "HH:mm:ss tt");
                            //OUTTime = string.Format("{0:hh:mm tt}", mLocalDS1.Rows[0][0].ToString());

                        }

                        if (mLocalDS.Rows.Count == 0)
                        {
                            Employee_Punch = "";
                        }
                        else
                        {
                            Employee_Punch = mLocalDS.Rows[0][0].ToString();
                        }
                        if (mLocalDS.Rows.Count > 1)
                        {
                            for (int tin = 0; tin < mLocalDS.Rows.Count; tin++)
                            {
                                Time_IN_Str = mLocalDS.Rows[tin][0].ToString();
                                if (mLocalDS1.Rows.Count > tin)
                                {
                                    Time_Out_Str = mLocalDS1.Rows[tin][0].ToString();
                                }
                                else if (mLocalDS1.Rows.Count > mLocalDS.Rows.Count)
                                {
                                    Time_Out_Str = mLocalDS1.Rows[mLocalDS1.Rows.Count - 1][0].ToString();
                                }
                                else
                                {
                                    Time_Out_Str = "";
                                }
                                TimeSpan ts4 = new TimeSpan();
                                ts4 = Convert.ToDateTime(string.Format("{0:hh\\:mm}", Emp_Total_Work_Time_1)).TimeOfDay;
                                if (mLocalDS.Rows.Count <= 0)
                                {
                                    Time_IN_Str = "";
                                }
                                else
                                {
                                    Time_IN_Str = mLocalDS.Rows[tin][0].ToString();
                                }
                                if (Time_IN_Str == "" || Time_Out_Str == "")
                                {
                                    time_Check_dbl = time_Check_dbl;
                                }
                                else
                                {

                                    DateTime date1 = System.Convert.ToDateTime(Time_IN_Str);
                                    DateTime date2 = System.Convert.ToDateTime(Time_Out_Str);
                                    TimeSpan ts = new TimeSpan();
                                    ts = date2.Subtract(date1);

                                    //& ":" & Trim(ts.Minutes)
                                    Total_Time_get = (ts.Hours).ToString();
                                    ts4 = ts4.Add(ts);
                                    Total_Time_get = ts4.Hours.ToString();
                                    //OT Time Get
                                    Emp_Total_Work_Time_1 = (ts4.Hours) + ":" + (ts4.Minutes);
                                    Emp_Total_Work_Time_1 = (ts4.Hours) + ":" + (ts4.Minutes);

                                    if (Left_Val(ts4.Minutes.ToString(), 1) == "-" || Left_Val(ts4.Hours.ToString(), 1) == "-" || Emp_Total_Work_Time_1 == "0:-1")
                                    {
                                        Emp_Total_Work_Time_1 = "00:00";

                                    }
                                    if (Left_Val(Total_Time_get, 1) == "-")
                                    {
                                        date2 = System.Convert.ToDateTime(Time_Out_Str).AddDays(1);
                                        ts = date2.Subtract(date1);
                                        ts = date2.Subtract(date1);
                                        Total_Time_get = (ts.Hours).ToString();
                                        time_Check_dbl = double.Parse(Total_Time_get);
                                        Emp_Total_Work_Time_1 = (ts.Hours) + ":" + (ts.Minutes).ToString();
                                        Time_Minus_Value_Check = Emp_Total_Work_Time_1.Split(':');

                                        if (Left_Val(Time_Minus_Value_Check[0], 1) == "-" || Left_Val(Time_Minus_Value_Check[1], 1) == "-")
                                        {
                                            Emp_Total_Work_Time_1 = "00:00";
                                        }
                                        if (Left_Val(Emp_Total_Work_Time_1, 1) == "0:" || Emp_Total_Work_Time_1 == "0:1" || Emp_Total_Work_Time_1 == "0:-3")
                                        {
                                            Emp_Total_Work_Time_1 = "00:00";
                                        }

                                    }
                                    else
                                    {
                                        //time_Check_dbl = time_Check_dbl + double.Parse(Total_Time_get);
                                        time_Check_dbl = double.Parse(Total_Time_get);
                                    }
                                }

                                //break;

                            }//For End
                        }
                        else
                        {
                            TimeSpan ts4 = new TimeSpan();
                            ts4 = Convert.ToDateTime(string.Format("{0:hh\\:mm}", Emp_Total_Work_Time_1)).TimeOfDay;

                            if (mLocalDS.Rows.Count <= 0)
                            {
                                Time_IN_Str = "";
                            }
                            else
                            {
                                Time_IN_Str = mLocalDS.Rows[0][0].ToString();
                            }
                            for (int tout = 0; tout < mLocalDS1.Rows.Count; tout++)
                            {
                                if (mLocalDS1.Rows.Count <= 0)
                                {
                                    Time_Out_Str = "";
                                }
                                else
                                {
                                    Time_Out_Str = mLocalDS1.Rows[0][0].ToString();
                                }

                                //break;

                            }
                            //Emp_Total_Work_Time
                            if (Time_IN_Str == "" || Time_Out_Str == "")
                            {
                                time_Check_dbl = 0;
                            }
                            else
                            {
                                DateTime date1 = System.Convert.ToDateTime(Time_IN_Str);
                                DateTime date2 = System.Convert.ToDateTime(Time_Out_Str);
                                TimeSpan ts = new TimeSpan();
                                ts = date2.Subtract(date1);
                                ts = date2.Subtract(date1);
                                Total_Time_get = (ts.Hours).ToString();
                                ts4 = ts4.Add(ts);
                                //OT Time Get
                                Emp_Total_Work_Time_1 = (ts4.Hours) + ":" + (ts4.Minutes);
                                Time_Minus_Value_Check = Emp_Total_Work_Time_1.Split(':');

                                if (Left_Val(Time_Minus_Value_Check[0], 1) == "-" || Left_Val(Time_Minus_Value_Check[1], 1) == "-")
                                {
                                    Emp_Total_Work_Time_1 = "00:00";
                                }
                                if (Left_Val(Emp_Total_Work_Time_1, 1) == "0:" || Emp_Total_Work_Time_1 == "0:-1" || Emp_Total_Work_Time_1 == "0:-3")
                                {
                                    Emp_Total_Work_Time_1 = "00:00";
                                }
                                if (Left_Val(Total_Time_get, 1) == "-")
                                {

                                    date2 = System.Convert.ToDateTime(Time_Out_Str).AddDays(1);
                                    ts = date2.Subtract(date1);
                                    ts = date2.Subtract(date1);
                                    Total_Time_get = ts.Hours.ToString();
                                    time_Check_dbl = double.Parse(Total_Time_get);
                                    Emp_Total_Work_Time_1 = (ts.Hours) + ":" + (ts.Minutes);
                                    Time_Minus_Value_Check = Emp_Total_Work_Time_1.Split(':');
                                    if (Left_Val(Time_Minus_Value_Check[0], 1) == "-" || Left_Val(Time_Minus_Value_Check[1], 1) == "-")
                                    {
                                        Emp_Total_Work_Time_1 = "00:00";

                                        time_Check_dbl = 0;
                                    }
                                    if (Left_Val(Emp_Total_Work_Time_1, 1) == "0:" || Emp_Total_Work_Time_1 == "0:-1" || Emp_Total_Work_Time_1 == "0:-3")
                                    {
                                        Emp_Total_Work_Time_1 = "00:00";

                                        time_Check_dbl = 0;
                                    }
                                }
                                else
                                {
                                    time_Check_dbl = double.Parse(Total_Time_get);
                                }
                            }
                        }
                        //Emp_Total_Work_Time

                        //Above 45 Mints Round off
                        string[] Time_Spilit = Emp_Total_Work_Time_1.Split(':');
                        string hours_str = Time_Spilit[0].ToString();
                        string Minuts_str = Time_Spilit[1].ToString();
                        string Final_Hours_Day = "0";

                        string[] Time_Spilit1 = Emp_Total_Work_Time_1.Split(':');
                        string Hrs_Str12 = Time_Spilit1[0].ToString();

                        string Minutes_Str12 = Time_Spilit1[1].ToString();
                        string Minus_Add12 = "0";
                        //if (Convert.ToDouble(Minutes_Str12) >= 11 && Convert.ToDouble(Minutes_Str12) <= 20)
                        //{
                        //    Minus_Add12 = "0.25";
                        //}
                        //if (Convert.ToDouble(Minutes_Str12) >= 21 && Convert.ToDouble(Minutes_Str12) <= 40)
                        //{
                        //    Minus_Add12 = "0.50";
                        //}
                        if (Convert.ToDouble(Minutes_Str12) >= 45 && Convert.ToDouble(Minutes_Str12) <= 59)
                        {
                            Minus_Add12 = "1";
                        }
                        Final_Hours_Day = (Convert.ToDecimal(Hrs_Str12) + Convert.ToDecimal(Minus_Add12)).ToString();

                        time_Check_dbl = Convert.ToDouble(Final_Hours_Day);

                        Employee_OUT_PUNCH = Time_Out_Str;

                        //Emp_Total_Work_Time
                        string Emp_Total_Work_Time = "";
                        string Final_OT_Work_Time = "00:00";
                        string Final_OT_Work_Time_Val = "00:00";
                        Emp_Total_Work_Time = Emp_Total_Work_Time_1;
                        //Find Week OFF
                        string Employee_Week_Name = "";
                        string Assign_Week_Name = "";
                        //mLocalDS = Nothing
                        Employee_Week_Name = Convert.ToDateTime(Date_Value_Str).DayOfWeek.ToString();
                        //SSQL = "Select WeekOff from Shiftrrecording where MachineNo='" + OT_Week_OFF_Machine_No + "'";
                        //mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                        //if (mLocalDS.Rows.Count <= 0)
                        //{
                        //    Assign_Week_Name = "";
                        //}
                        //else
                        //{
                        //    //Assign_Week_Name = mLocalDS.Tables(0).Rows(0)(0)
                        //    Assign_Week_Name = "";
                        //}

                        //NFH Days Check Start
                        bool NFH_Day_Check = false;
                        DateTime NFH_Date = new DateTime();
                        DateTime DOJ_Date_Format = new DateTime();
                        String qry_nfh = "Select NFHDate from NFH_Mst where NFHDate=convert(varchar,'" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + "',103)";
                        mLocalDS = objdata.RptEmployeeMultipleDetails(qry_nfh);
                        //If mLocalDS.Tables(0).Rows.Count > 0 Then
                        //    'Date OF Joining Check Start
                        //    If DOJ_Date_Str <> "" Then
                        //        NFH_Date = mLocalDS.Tables(0).Rows(0)("NFHDate")
                        //        DOJ_Date_Format = DOJ_Date_Str
                        //        If DOJ_Date_Format.Date < NFH_Date.Date Then
                        //            'isPresent = True
                        //            NFH_Day_Check = True
                        //            NFH_Days_Count = NFH_Days_Count + 1
                        //        Else
                        //            'Skip
                        //       End If
                        //    Else
                        //        'isPresent = True
                        //        NFH_Day_Check = True
                        //        NFH_Days_Count = NFH_Days_Count + 1
                        //    End If
                        //    'Date OF Joining Check End
                        //End If
                        //NFH Days Check End

                        if (Employee_Week_Name.ToUpper() == Assign_Week_Name.ToUpper())
                        {
                            //Skip
                        }
                        else
                        {
                            //Get Employee Work Time
                            Double Calculate_Attd_Work_Time = 0;
                            Double Calculate_Attd_Work_Time_half = 0;

                            if (SessionLcode == "PRECOT - H")
                            {
                                Calculate_Attd_Work_Time_half = 3.0;
                                Calculate_Attd_Work_Time = 5.00;
                            }
                            else
                            {
                                Calculate_Attd_Work_Time_half = 4.0;
                                if (SessionLcode.ToString().ToUpper() == "PRECOT - A".ToString().ToUpper() || SessionLcode.ToString().ToUpper() == "PRECOT - B".ToString().ToUpper() ||
                                    SessionLcode.ToString().ToUpper() == "PRECOT - C" || SessionLcode.ToString().ToUpper() == "PRECOT - D".ToString().ToUpper())
                                {
                                    if (Shift_Name_Store1 == "SHIFT3")
                                    {
                                        Calculate_Attd_Work_Time = 7.00;
                                    }
                                    else
                                    {
                                        Calculate_Attd_Work_Time = 8.00;
                                    }
                                }
                                else
                                {
                                    Calculate_Attd_Work_Time = 8.00;
                                }
                            }


                            string Wages_Name_Check = "";
                            DataTable MDS_DS = new DataTable();
                            Wages_Name_Check = Emp_DS.Rows[intRow]["Wages"].ToString();
                            //SSQL = "Select * from Employee_MST where MachineID='" + OT_Week_OFF_Machine_No + "' and CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            //MDS_DS = objdata.RptEmployeeMultipleDetails(SSQL);
                            //if (MDS_DS.Rows.Count != 0)
                            //{
                            //    Wages_Name_Check = MDS_DS.Rows[0]["Wages"].ToString();
                            //}
                            //if(((Wages_Name_Check).ToUpper()== ("STAFF")) || ((Wages_Name_Check).ToUpper() == ("Watch & Ward").ToUpper()) || ((Wages_Name_Check).ToUpper()== ("Manager").ToUpper()))
                            //{
                            //    Calculate_Attd_Work_Time = 8;
                            //}
                            //else
                            //{
                            //    Calculate_Attd_Work_Time = 8;
                            //}

                            string Employee_Work_Time = "0.0";
                            string[] Timing_Spilit = Emp_Total_Work_Time_1.Split(':');
                            Employee_Work_Time = Timing_Spilit[0].ToString() + "." + Timing_Spilit[1].ToString();
                            halfPresent = "0"; //Half Days Calculate Start
                                               //if (time_Check_dbl >= Calculate_Attd_Work_Time_half && time_Check_dbl < Calculate_Attd_Work_Time)
                            if (Convert.ToDouble(time_Check_dbl) >= Calculate_Attd_Work_Time_half && Convert.ToDouble(time_Check_dbl) < Calculate_Attd_Work_Time)
                            {
                                isPresent = true;
                                halfPresent = "1";
                            }
                            //Half Days Calculate End
                            //if (time_Check_dbl >= Calculate_Attd_Work_Time)
                            if (Convert.ToDouble(time_Check_dbl) >= Calculate_Attd_Work_Time)
                            {
                                isPresent = true;
                                halfPresent = "0";
                            }
                        }

                        //Shift Check Code Start
                        DataTable Shift_Ds = new DataTable();
                        string Start_IN = "";
                        string End_In = "";


                        DateTime ShiftdateStartIN_Check = new DateTime();
                        DateTime ShiftdateEndIN_Check = new DateTime();
                        DateTime EmpdateIN_Check = new DateTime();
                        //if( isPresent == true)
                        //{
                        //    Shift_Check_blb_Check = false;
                        //    if((Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("STAFF")) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper()== ("Watch & Ward")))
                        //    {
                        //        Employee_Shift_Name_DB = "GENERAL";
                        //    }
                        //    else
                        //    {

                        //        //Shift Master Check Code Start
                        //        SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ShiftDesc <> 'GENERAL' Order by ShiftDesc Asc";
                        //        Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                        //        if(Shift_Ds.Rows.Count != 0 )
                        //        {
                        //            SSQL = "Select * from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ShiftDesc like '%SHIFT%'";
                        //            Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                        //            Shift_Check_blb = false;
                        //            for(K = 0;K < Shift_Ds.Rows.Count;K++)
                        //            {
                        //                Start_IN = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["StartIN"].ToString();
                        //                End_In = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["EndIN"].ToString();

                        //                ShiftdateStartIN_Check = Convert.ToDateTime(Start_IN);
                        //                ShiftdateEndIN_Check = Convert.ToDateTime(End_In);
                        //                EmpdateIN_Check = Convert.ToDateTime(Employee_Punch);
                        //                if(EmpdateIN_Check >= ShiftdateStartIN_Check && EmpdateIN_Check <= ShiftdateEndIN_Check)
                        //                {
                        //                    Employee_Shift_Name_DB = Shift_Ds.Rows[K]["ShiftDesc"].ToString();
                        //                    Shift_Check_blb_Check = true ;
                        //                    break;
                        //                }
                        //            }
                        //            if(Shift_Check_blb_Check == false)
                        //            {
                        //                Employee_Shift_Name_DB = "No Shift";
                        //            }
                        //        }
                        //        else
                        //        {
                        //            Employee_Shift_Name_DB = "No Shift";
                        //        }
                        //        //Shift Master Check Code End

                        //    }
                        //}
                        //else
                        //{
                        //    Shift_Name_Store = "No Shift";
                        //}



                        //if (Time_IN_Str != "")
                        //{
                        //    Shift_Check_blb_Check = false;
                        //    //if ((Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("STAFF")) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Watch & Ward").ToUpper()) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() ==("Manager").ToUpper()))
                        //    //{
                        //    //    Employee_Shift_Name_DB = "GENERAL";
                        //    //}
                        //    //else
                        //    //{

                        //    //Shift Master Check Code Start
                        //    //SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ShiftDesc <> 'GENERAL' Order by ShiftDesc Asc";

                        //    SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        //    if (Emp_DS.Rows[intRow]["ShiftType"].ToString().ToUpper() == "GENERAL".ToString().ToUpper())
                        //    {
                        //        SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                        //    }
                        //    else
                        //    {
                        //        SSQL = SSQL + " And ShiftDesc <> 'GENERAL'";
                        //    }
                        //    SSQL = SSQL + " Order by ShiftDesc Asc";
                        //    Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                        //    if (Shift_Ds.Rows.Count != 0)
                        //    {
                        //        SSQL = "Select * from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'"; //And ShiftDesc like '%SHIFT%'";
                        //                                                                                                                   //if ((Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("STAFF")) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Watch & Ward").ToUpper()) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Manager").ToUpper()))
                        //                                                                                                                   //{
                        //                                                                                                                   //    SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                        //                                                                                                                   //}
                        //                                                                                                                   //else
                        //                                                                                                                   //{
                        //                                                                                                                   //    SSQL = SSQL + " And ShiftDesc like '%SHIFT%'";
                        //                                                                                                                   //}

                        //        if (Emp_DS.Rows[intRow]["ShiftType"].ToString().ToUpper() == "GENERAL".ToString().ToUpper()) // || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Watch & Ward").ToUpper()) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Manager").ToUpper()))
                        //        {
                        //            SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                        //        }
                        //        else
                        //        {
                        //            SSQL = SSQL + " And ShiftDesc like '%SHIFT%'";
                        //        }

                        //        Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                        //        Shift_Check_blb = false;
                        //        for (K = 0; K < Shift_Ds.Rows.Count; K++)
                        //        {
                        //            Start_IN = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["StartIN"].ToString();
                        //            End_In = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["EndIN"].ToString();

                        //            ShiftdateStartIN_Check = Convert.ToDateTime(Start_IN);
                        //            ShiftdateEndIN_Check = Convert.ToDateTime(End_In);
                        //            EmpdateIN_Check = Convert.ToDateTime(Employee_Punch);
                        //            if (EmpdateIN_Check >= ShiftdateStartIN_Check && EmpdateIN_Check <= ShiftdateEndIN_Check)
                        //            {
                        //                Employee_Shift_Name_DB = Shift_Ds.Rows[K]["ShiftDesc"].ToString();
                        //                Shift_Check_blb_Check = true;
                        //                break;
                        //            }
                        //        }
                        //        if (Shift_Check_blb_Check == false)
                        //        {
                        //            Employee_Shift_Name_DB = "No Shift";
                        //        }
                        //    }
                        //    else
                        //    {
                        //        Employee_Shift_Name_DB = "No Shift";
                        //    }
                        //    //Shift Master Check Code End

                        //    //}
                        //}
                        //else
                        //{
                        //    Shift_Name_Store = "No Shift";
                        //    Employee_Shift_Name_DB = "No Shift";
                        //}

                        //Shift Check Code End



                        string ShiftType = "";
                        string Pre_Abs = "";


                        string Ist_Half_Status = "";
                        string IInd_Half_Status = "";

                        if (isPresent == true)
                        {

                            if (Employee_Shift_Name_DB != "No Shift")
                            {
                                ShiftType = "Proper";

                                if (halfPresent == "1")
                                {
                                    Pre_Abs = "Half Day";
                                }
                                else
                                {
                                    Pre_Abs = "Present";
                                }

                            }
                            else
                            {
                                ShiftType = "Mismatch";

                                if (halfPresent == "1")
                                {
                                    Pre_Abs = "Half Day";
                                }
                                else
                                {
                                    Pre_Abs = "Present";
                                }

                            }

                        }
                        else
                        {

                            if (INTime == "" && OUTTime == "")
                            {
                                ShiftType = "Leave";
                                Employee_Shift_Name_DB = "Leave";
                                Pre_Abs = "Leave";

                            }
                            else if (INTime == "")
                            {
                                if (OUTTime != "")
                                {
                                    ShiftType = "Improper";
                                }
                                Pre_Abs = "Absent";

                            }
                            else if (OUTTime == "")
                            {
                                if (INTime != "")
                                {
                                    ShiftType = "Improper";
                                }
                                Pre_Abs = "Absent";
                            }
                            else if (INTime != "" && OUTTime != "")
                            {
                                ShiftType = "Absent";
                                Pre_Abs = "Absent";
                            }
                        }

                        //LateIN & EarlyOUT Check by Selva
                        string LateIN = "";
                        string EarlyOUT = "";
                        string EmpIN = "";
                        string EmpOUT = "";
                        string StartOUT = "";
                        string EndOUT = "";

                        if (Time_IN_Str != "")
                        {
                            DateTime ShiftStartOUT_Check;
                            DateTime ShiftEndOUT_Check;
                            DateTime EmpdateOUT_Check;

                            SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And ShiftDesc = '" + Employee_Shift_Name_DB + "' Order by ShiftDesc Asc";

                            Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (Shift_Ds.Rows.Count != 0)
                            {
                                SSQL = "Select * from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'"; //And ShiftDesc like '%SHIFT%'";
                                SSQL = SSQL + " And ShiftDesc = '" + Employee_Shift_Name_DB + "'";

                                Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                                Shift_Check_blb = false;
                                for (K = 0; K < Shift_Ds.Rows.Count; K++)
                                {
                                    //  Start_IN = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["StartIN"].ToString();
                                    End_In = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["StartTime"].ToString();

                                    ShiftdateEndIN_Check = Convert.ToDateTime(End_In);

                                    EmpdateIN_Check = Convert.ToDateTime(Employee_Punch);
                                    if (EmpdateIN_Check > ShiftdateEndIN_Check)
                                    {
                                        TimeSpan ts;
                                        ts = EmpdateIN_Check - ShiftdateEndIN_Check;
                                        LateIN = ts.Hours.ToString("00") + ":" + ts.Minutes.ToString("00");
                                        Shift_Check_blb = true;
                                        break;
                                    }

                                }
                                if ((Employee_Shift_Name_DB != "No Shift" && Employee_OUT_PUNCH != ""))
                                {
                                    SSQL = "";
                                    SSQL = "Select * from Shift_mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " and ShiftDesc='" + Employee_Shift_Name_DB + "'";
                                    DataTable dt_ = new DataTable();
                                    dt_ = objdata.RptEmployeeMultipleDetails(SSQL);
                                    if (dt_.Rows.Count > 0)
                                    {
                                        //  Start_IN = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[0]["StartIN"].ToString();
                                        //  End_In = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[0]["EndIN"].ToString();
                                        StartOUT = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(dt_.Rows[0]["StartOUT_Days"])).ToString("dd/MM/yyyy") + " " + dt_.Rows[0]["EndTime"].ToString();
                                        //   EndOUT = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndOUT_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[0]["EndOUT"].ToString();
                                        EmpdateOUT_Check = Convert.ToDateTime(Employee_OUT_PUNCH);
                                        ShiftStartOUT_Check = Convert.ToDateTime(StartOUT);

                                        if (EmpdateOUT_Check < ShiftStartOUT_Check)
                                        {
                                            TimeSpan ts;
                                            ts = ShiftStartOUT_Check - EmpdateOUT_Check;
                                            EarlyOUT = ts.Hours.ToString("00") + ":" + ts.Minutes.ToString("00");
                                            Shift_Check_blb = true;
                                            //break;
                                        }
                                    }

                                }
                            }
                        }


                        //Week OF Day Check
                        bool Check_Week_Off_DOJ = false;
                        string Attn_Date_Day = DateTime.Parse(Date_Value_Str).DayOfWeek.ToString();
                        if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())
                        {

                            //'Check DOJ Date to Report Date
                            DateTime Week_Off_Date;
                            DateTime WH_DOJ_Date_Format;

                            if (((Emp_DS.Rows[intRow]["Wages"].ToString().Trim().ToUpper()) == ("STAFF").ToUpper()) || ((Emp_DS.Rows[intRow]["Wages"].ToString().Trim().ToUpper()) == ("Watch & Ward").ToUpper()))
                            {
                                if (DOJ_Date_Str == "")
                                {
                                    Week_Off_Date = Convert.ToDateTime(Date_Value_Str); //Report Date
                                    WH_DOJ_Date_Format = Convert.ToDateTime(DOJ_Date_Str);
                                    if (WH_DOJ_Date_Format <= Week_Off_Date)
                                    {
                                        Check_Week_Off_DOJ = true;
                                    }
                                    else
                                    {
                                        Check_Week_Off_DOJ = false;
                                    }
                                }
                                else
                                {
                                    Check_Week_Off_DOJ = true;
                                }
                            }
                            else
                            {
                                Check_Week_Off_DOJ = true;
                            }

                            Month_WH_Count = Month_WH_Count + 1;
                            if (isPresent == true)
                            {
                                if (NFH_Day_Check == false)
                                {
                                    if (halfPresent == "1")
                                    {
                                        Present_WH_Count = Convert.ToDecimal(Convert.ToDouble(Present_WH_Count) + (0.5));
                                    }
                                    else if (halfPresent == "0")
                                    {
                                        Present_WH_Count = Present_WH_Count + 1;
                                    }
                                }
                            }

                        }

                        if (isPresent == true)
                        {
                            if (halfPresent == "1")
                            {
                                Present_Count = Convert.ToDecimal(Convert.ToDouble(Present_Count) + (0.5));
                            }
                            else if (halfPresent == "0")
                            {
                                Present_Count = Present_Count + 1;
                            }
                        }
                        else
                        {
                            Appsent_Count = Appsent_Count + 1;
                        }
                        //'colIndex += shiftCount
                        //intK += 1


                        //OT Hrs Checking
                        string OT_Hrs_Save = "0";
                        string HRS_Eligible_Checking = "0";
                        if (Emp_DS.Rows[intRow]["OTEligible"].ToString().ToUpper() == "Yes".ToString().ToUpper())
                        {
                            string[] Hrs_Spilit1 = Emp_Total_Work_Time_1.Split(':');
                            string Hrs_Str1 = Hrs_Spilit1[0].ToString();
                            if (Convert.ToDecimal(time_Check_dbl) >= Convert.ToDecimal(9))
                            {
                                string Minutes_Str1 = Hrs_Spilit1[1].ToString();
                                string Minus_Add1 = "0";
                                string Final_Hours1 = "0";
                                //if (Convert.ToDouble(Minutes_Str1) >= 11 && Convert.ToDouble(Minutes_Str1) <= 20)
                                //{
                                //    Minus_Add1 = "0.25";
                                //}
                                //if (Convert.ToDouble(Minutes_Str1) >= 21 && Convert.ToDouble(Minutes_Str1) <= 40)
                                //{
                                //    Minus_Add1 = "0.50";
                                //}
                                //if (Convert.ToDouble(Minutes_Str1) >= 41 && Convert.ToDouble(Minutes_Str1) <= 59)
                                //{
                                //    Minus_Add1 = "1";
                                //}

                                Final_Hours1 = ((Convert.ToDecimal(time_Check_dbl) - Convert.ToDecimal(8))).ToString();
                                OT_Hrs_Save = Final_Hours1;
                            }
                        }

                        //OT Hours Save Table

                        //Attendance Status
                        if (Pre_Abs == "Half Day")
                        {
                            Shift_Off_Status = "1";
                        }
                        else if (Pre_Abs == "Half Day" && Employee_Shift_Name_DB == "No Shift")
                        {
                            Shift_Off_Status = "2";
                        }
                        else
                        {
                            Shift_Off_Status = "3";
                        }


                        if (Pre_Abs == "Present")
                        {
                            Attn_Status = "P";

                            Ist_Half_Status = "P";
                            IInd_Half_Status = "P";
                        }
                        else if (Pre_Abs == "Half Day")
                        {
                            if (Pre_Abs == "Half Day")
                            {
                                Attn_Status = "P/A";

                                Ist_Half_Status = "P";
                                IInd_Half_Status = "A";
                            }
                            if (Pre_Abs == "Half Day" && Employee_Shift_Name_DB == "No Shift")
                            {
                                Attn_Status = "A/P";

                                Ist_Half_Status = "A";
                                IInd_Half_Status = "P";
                            }
                        }
                        else
                        {
                            Attn_Status = "A";

                            Ist_Half_Status = "A";
                            IInd_Half_Status = "A";
                        }


                        if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())
                        {
                            Attn_Status = "WO";

                            Ist_Half_Status = "WO";
                            IInd_Half_Status = "WO";
                        }

                        if (Present_WH_Count == Convert.ToDecimal(1) || Present_WH_Count == Convert.ToDecimal(0.5))
                        {
                            if (Pre_Abs == "Present")
                            {
                                Attn_Status = "WP";

                                Ist_Half_Status = "WP";
                                IInd_Half_Status = "WP";
                            }
                            else if (Pre_Abs == "Half Day")
                            {
                                if (Pre_Abs == "Half Day")
                                {
                                    Attn_Status = "WP/WO";

                                    Ist_Half_Status = "WP";
                                    IInd_Half_Status = "WO";
                                }
                                if (Pre_Abs == "Half Day" && Employee_Shift_Name_DB == "No Shift")
                                {
                                    Attn_Status = "WO/WP";

                                    Ist_Half_Status = "WO";
                                    IInd_Half_Status = "WP";
                                }
                            }
                            else
                            {
                                Attn_Status = "WO";

                                Ist_Half_Status = "WO";
                                IInd_Half_Status = "WO";
                            }

                        }

                        SSQL = "Select * from  Leave_Register_Mst where EmpNo = '" + Machine_ID_Str + "' and CompCode = '" + SessionCcode + "' ";
                        SSQL = SSQL + " And LocCode = '" + SessionLcode + "' and LeaveStatus = '3'";
                        SSQL += " And Convert(datetime,'" + Convert.ToDateTime(Date_Value_Str).ToString("dd/MM/yyyy") + "',103) ";
                        SSQL = SSQL + " between convert(datetime, FromDate,103) and convert(datetime, ToDate,103)";

                        DataTable dt_leave = objdata.RptEmployeeMultipleDetails(SSQL);


                        //if (dt_leave.Rows.Count > 0)
                        //{
                        //    Automatic_Status_Str = "Manual";
                        //    Attn_Status = dt_leave.Rows[0]["LOP"].ToString();
                        //    if (Convert.ToDecimal(dt_leave.Rows[0]["TotalDays"].ToString()) <= 1)
                        //    {
                        //        LeaveTaken = dt_leave.Rows[0]["TotalDays"].ToString();
                        //        Hours = "0";
                        //    }
                        //    else
                        //    {
                        //        LeaveTaken = "1";
                        //        Hours = "0";
                        //    }
                        //}


                        if (dt_leave.Rows.Count > 0)
                        {
                            if (Attn_Status == "A")
                            {
                                Attn_Status = dt_leave.Rows[0]["LOP"].ToString();

                                Ist_Half_Status = dt_leave.Rows[0]["LOP"].ToString();
                                IInd_Half_Status = dt_leave.Rows[0]["LOP"].ToString();
                            }
                            else
                            {
                                if (Attn_Status == "P/A")
                                {
                                    Attn_Status = "P/" + dt_leave.Rows[0]["LOP"].ToString();

                                    Ist_Half_Status = "P";
                                    IInd_Half_Status = dt_leave.Rows[0]["LOP"].ToString();

                                }
                                else if (Attn_Status == "A/P")
                                {
                                    Attn_Status = dt_leave.Rows[0]["LOP"].ToString() + "/P";

                                    Ist_Half_Status = dt_leave.Rows[0]["LOP"].ToString();
                                    IInd_Half_Status = "P";
                                }
                                else
                                {
                                    Attn_Status = "P/" + dt_leave.Rows[0]["LOP"].ToString();

                                    Ist_Half_Status = "P";
                                    IInd_Half_Status = dt_leave.Rows[0]["LOP"].ToString();
                                }
                            }

                            if (Convert.ToDecimal(dt_leave.Rows[0]["TotalDays"].ToString()) <= 1)
                            {
                                LeaveTaken = dt_leave.Rows[0]["TotalDays"].ToString();
                                Hours = "0";
                            }
                            else
                            {
                                LeaveTaken = "1";
                                Hours = "0";
                            }
                        }

                        SSQL = "Select * from Onduty_Mst where Convert(datetime,'" + Convert.ToDateTime(Date_Value_Str).ToString("dd/MM/yyyy") + "',103) ";
                        SSQL = SSQL + " between convert(datetime,ONDutyFromDate,103)";
                        SSQL = SSQL + " and convert(datetime,ONDutyToDate,103) and Status='3' and TokenNo='" + Machine_ID_Str + "'";

                        DataTable DT_O = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_O.Rows.Count > 0)
                        {
                            Automatic_Status_Str = "Manual";
                            if (DT_O.Rows[0]["WorkType"].ToString() == "Work From Home")
                            {
                                Attn_Status = "WFH";

                                Ist_Half_Status = "WFH";
                                IInd_Half_Status = "WFH";
                            }
                            else if (DT_O.Rows[0]["WorkType"].ToString() == "Work On Holiday")
                            {
                                Attn_Status = "WOH";

                                Ist_Half_Status = "WOH";
                                IInd_Half_Status = "WOH";
                            }
                            else if (DT_O.Rows[0]["WorkType"].ToString() == "Work Hours")
                            {
                                Attn_Status = "WH";

                                Ist_Half_Status = "WH";
                                IInd_Half_Status = "WH";

                            }
                            else if (DT_O.Rows[0]["WorkType"].ToString() == "Extra Hours")
                            {
                                Attn_Status = "EH";

                                Ist_Half_Status = "EH";
                                IInd_Half_Status = "EH";
                            }
                            else
                            {
                                if (Attn_Status == "A")
                                {
                                    Attn_Status = "OD";

                                    Ist_Half_Status = "OD";
                                    IInd_Half_Status = "OD";
                                }
                                else
                                {
                                    if (Attn_Status == "P/A")
                                    {
                                        Attn_Status = "P/OD";

                                        Ist_Half_Status = "P";
                                        IInd_Half_Status = "OD";
                                    }
                                    else if (Attn_Status == "A/P")
                                    {
                                        Attn_Status = "OD/P";

                                        Ist_Half_Status = "OD";
                                        IInd_Half_Status = "P";
                                    }
                                }
                            }
                            if (Convert.ToDecimal(DT_O.Rows[0]["Days"].ToString()) <= 1)
                            {
                                LeaveTaken = DT_O.Rows[0]["Days"].ToString();
                                Hours = DT_O.Rows[0]["Total_hrs"].ToString();
                            }
                            else
                            {
                                LeaveTaken = "1";
                                Hours = "0";
                            }
                        }

                        SSQL = "Select * from MstPermission where EmpNo = '" + Machine_ID_Str + "' and Convert(date,FDate,103)=CONVERT(Datetime,'" + Date_Value_Str + "',103)";
                        SSQL = SSQL + " and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and Status='3'";

                        DataTable DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_P.Rows.Count > 0)
                        {
                            Automatic_Status_Str = "Manual";
                            Attn_Status = "P";
                            LeaveTaken = "0";
                            Hours = DT_P.Rows[0]["PerMin"].ToString();

                            Ist_Half_Status = "P";
                            IInd_Half_Status = "P";
                        }

                        SSQL = "Select * from NFH_Mst where CONVERT(date,Datestr,103) >= CONVERT(date,'" + Date_Value_Str + "',103) and CONVERT(date,Datestr,103) <= CONVERT(date,'" + Date_Value_Str + "',103)";
                        SSQL += " And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";

                        DataTable NFH = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (NFH.Rows.Count > 0)
                        {
                            Attn_Status = "H";

                            Ist_Half_Status = "H";
                            IInd_Half_Status = "H";
                        }


                        //string SSQL = "";
                        DataTable DT_Check = new DataTable();
                        DataTable mDataSet = new DataTable();
                        //Update Employee Worked_Days
                        //SSQL = "Select * from LogTime_Days where MachineID='" + Get_Machine_ID + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Attn_Date_Str='" + Date_Value_Str + "'";
                        //mDataSet = objdata.RptEmployeeMultipleDetails(SSQL);
                        //if (mDataSet.Rows.Count != 0)
                        //{

                        SSQL = "Delete from LogTime_Days where MachineID='" + Get_Machine_ID + "' And CompCode='" + SessionCcode + "' And ";
                        SSQL = SSQL + " LocCode ='" + SessionLcode + "' And Attn_Date_Str='" + Date_Value_Str + "'";

                        objdata.RptEmployeeMultipleDetails(SSQL);


                        //    //SSQL = "Delete from OTHours where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And TranDate='" + Date_Value_Str + "'";
                        //    //objdata.RptEmployeeMultipleDetails(SSQL);


                        //}
                        SSQL = " Select * from OTHours where trandate='" + Date_Value_Str + "' and TokenNo='" + Emp_DS.Rows[intRow]["ExistingCode"] + "' and status='3' and CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
                        DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (DT_Check.Rows.Count == 0)
                        {

                            SSQL = " Select * from OTHours where trandate='" + Date_Value_Str + "' and TokenNo='" + Emp_DS.Rows[intRow]["ExistingCode"] + "' and CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
                            DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                            if (DT_Check.Rows.Count > 0)
                            {
                                string status = DT_Check.Rows[0]["Status"].ToString();
                                if (status == "0")
                                {
                                    SSQL = "Delete from OTHours where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "' And TranDate='" + Date_Value_Str + "' and TokenNo='" + Emp_DS.Rows[intRow]["ExistingCode"] + "'";
                                    objdata.RptEmployeeMultipleDetails(SSQL);

                                    if (OT_Hrs_Save != "0")
                                    {
                                        SSQL = "Insert Into OTHours(Ccode,Lcode,EmpName,Dept,TokenNo,InTime,OutTime,OTHrs,TranDate,Status,SubSection) Values('" + SessionCcode + "',";
                                        SSQL = SSQL + " '" + SessionLcode + "','" + Emp_DS.Rows[intRow]["FirstName"] + "','" + Emp_DS.Rows[intRow]["DeptName"] + "','" + Emp_DS.Rows[intRow]["ExistingCode"] + "','" + INTime + "','" + OUTTime + "',";
                                        SSQL = SSQL + " '" + OT_Hrs_Save + "','" + Date_Value_Str + "','" + status + "','" + Emp_DS.Rows[intRow]["SubSection_Name"].ToString() + "')";
                                        objdata.RptEmployeeMultipleDetails(SSQL);
                                    }
                                }

                            }
                            else
                            {
                                if (OT_Hrs_Save != "0")
                                {
                                    SSQL = "Insert Into OTHours(Ccode,Lcode,EmpName,Dept,TokenNo,InTime,OutTime,OTHrs,TranDate,Status,SubSection) Values('" + SessionCcode + "',";
                                    SSQL = SSQL + " '" + SessionLcode + "','" + Emp_DS.Rows[intRow]["FirstName"] + "','" + Emp_DS.Rows[intRow]["DeptName"] + "','" + Emp_DS.Rows[intRow]["ExistingCode"] + "','" + INTime + "','" + OUTTime + "',";
                                    SSQL = SSQL + " '" + OT_Hrs_Save + "','" + Date_Value_Str + "','0','" + Emp_DS.Rows[intRow]["SubSection_Name"].ToString() + "')";
                                    objdata.RptEmployeeMultipleDetails(SSQL);
                                }
                            }
                        }
                        SSQL = "Insert Into LogTime_Days(CompCode,LocCode,MachineID,ExistingCode,FirstName,LastName,DeptName,";
                        SSQL = SSQL + " Designation,DOJ,Wages,Present,Wh_Check,Wh_Count,Wh_Present_Count,Shift,Total_Hrs,Attn_Date_Str,Attn_Date,";
                        SSQL = SSQL + " TimeIN,TimeOUT,Total_Hrs1,TypeName,Present_Absent,Division,Multi_IN,Multi_OUT,OT_Hrs,LateIN,EarlyOUT,";
                        SSQL = SSQL + " Attn_Status,EntryStatus,ShiftOffStatus,LeaveTaken,TakenHours,CreateBy,CreateOn,Ist_Half_Status,IInd_Half_Status)";
                        SSQL = SSQL + " Values('" + SessionCcode + "','" + SessionLcode + "','" + Get_Machine_ID + "','" + Emp_DS.Rows[intRow]["ExistingCode"] + "',";
                        SSQL = SSQL + " '" + Emp_DS.Rows[intRow]["FirstName"] + "','" + Emp_DS.Rows[intRow]["LastName"] + "',";
                        SSQL = SSQL + " '" + Emp_DS.Rows[intRow]["DeptName"] + "','" + Emp_DS.Rows[intRow]["Designation"] + "',";
                        SSQL = SSQL + " '" + Emp_DS.Rows[intRow]["DOJ"] + "','" + Emp_DS.Rows[intRow]["Wages"] + "','" + Present_Count + "',";
                        SSQL = SSQL + " '" + Check_Week_Off_DOJ + "','" + Month_WH_Count + "','" + Present_WH_Count + "','" + Employee_Shift_Name_DB + "',";
                        SSQL = SSQL + " '" + time_Check_dbl + "','" + Date_Value_Str + "','" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + "',";
                        SSQL = SSQL + " '" + INTime + "','" + OUTTime + "','" + Emp_Total_Work_Time_1 + "','" + ShiftType + "','" + Pre_Abs + "',";
                        SSQL = SSQL + " '" + Emp_DS.Rows[intRow]["Division"].ToString() + "','" + Multi_IN_Store + "','" + Multi_OUT_Store + "',";
                        SSQL = SSQL + " '" + OT_Hrs_Save + "','" + LateIN + "','" + EarlyOUT + "','" + Attn_Status + "','" + Automatic_Status_Str + "',";
                        SSQL = SSQL + " '" + Employee_Shift_Name_DB + "','" + LeaveTaken + "','" + Hours + "','" + SessionUserName + "',GetDate(),";
                        SSQL = SSQL + " '" + Ist_Half_Status + "','" + IInd_Half_Status + "')";
                        objdata.RptEmployeeMultipleDetails(SSQL);


                        //Log_ImproperDays
                        //if (ShiftType.ToUpper().ToString() == "Improper".ToUpper().ToString())
                        //{
                        //    SSQL = "Select * from Log_ImproperDays where MachineID='" + Get_Machine_ID + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Attn_Date_Str='" + Date_Value_Str + "'";
                        //    mDataSet = objdata.RptEmployeeMultipleDetails(SSQL);
                        //    if (mDataSet.Rows.Count != 0)
                        //    {
                        //        SSQL = "Delete from Log_ImproperDays where MachineID='" + Get_Machine_ID + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Attn_Date_Str='" + Date_Value_Str + "'";
                        //        objdata.RptEmployeeMultipleDetails(SSQL);
                        //    }
                        //    SSQL = "Insert Into Log_ImproperDays(CompCode,LocCode,MachineID,ExistingCode,Attn_Date_Str,TimeIN,TimeOUT,Total_Hrs1,TypeName,Total_Hrs) Values('" + SessionCcode + "','" + SessionLcode + "',";
                        //    SSQL = SSQL + "'" + Get_Machine_ID + "','" + Emp_DS.Rows[intRow]["ExistingCode"] + "','" + Date_Value_Str + "','" + INTime + "','" + OUTTime + "','" + Emp_Total_Work_Time_1 + "',";
                        //    SSQL = SSQL + "'" + ShiftType + "','" + time_Check_dbl + "')";
                        //    objdata.RptEmployeeMultipleDetails(SSQL);
                        //}


                        Present_Count = 0;
                        Check_Week_Off_DOJ = false;
                        Month_WH_Count = 0;
                        Present_WH_Count = 0;
                        Employee_Shift_Name_DB = "No Shift";
                        //'Employee_Shift_Name_DB
                        //'Final_Count = Present_Count
                        //'Month_WH_Count
                        //'Present_WH_Count
                        //'time_Check_dbl
                    }

                    intI += 1;
                    Total_Days_Count = 0;
                    Final_Count = 0;
                    Appsent_Count = 0;
                    Present_Count = 0;
                    //Month_WH_Count = 0;
                    Present_WH_Count = 0;
                    NFH_Days_Count = 0;
                    NFH_Days_Present_Count = 0;
                }
            }
        }
        catch (Exception ex)
        {

        }
    }

    public void Get_Working_Days_Save_DB_Pending_Employee(string Get_Machine_ID, string Get_Punching_Date1, string Get_Punching_Date2)
    {
        DateTime Date1 = Convert.ToDateTime(Get_Punching_Date1);
        DateTime Date2 = Convert.ToDateTime(Get_Punching_Date2);

        int daycount = (int)((Date2 - Date1).TotalDays);
        int daysAdded = daycount + 1;

        int intI;
        int intK;
        int intCol;
        string Fin_Year = "";
        string Months_Full_Str = "";
        string Date_Col_Str = "";
        int Month_Int = 1;
        string Spin_Machine_ID_Str = "";

        string[] Time_Minus_Value_Check;

        DataTable mLocalDS = new DataTable();

        DataTable mLocalDS1 = new DataTable();

        //Attn_Flex Col Add Var
        string[] Att_Date_Check;
        string Att_Already_Date_Check;
        string Att_Year_Check = "";
        int Month_Name_Change;
        string halfPresent = "0";
        int EPay_Total_Days_Get = 0;
        intCol = 4;
        Month_Name_Change = 1;


        EPay_Total_Days_Get = 1;

        intI = 2;
        intK = 1;

        bool ErrFlag = false;


        DataTable Emp_DS = new DataTable();

        SSQL = "Select * from Employee_Mst_New_Emp where CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "'";
        SSQL = SSQL + " And MachineID='" + Get_Machine_ID + "'";
        Emp_DS = objdata.RptEmployeeMultipleDetails(SSQL);

        if (Emp_DS.Rows.Count == 0)
        {
            SSQL = "Select * from Employee_Mst_New_Emp where CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "'";
            SSQL = SSQL + " And MachineID='" + Get_Machine_ID + "'";
            Emp_DS = objdata.RptEmployeeMultipleDetails(SSQL);

            if (Emp_DS.Rows.Count == 0)
            {
            }
        }

        if (Emp_DS.Rows.Count > 0)
        {
            ErrFlag = false;
        }
        else
        {
            ErrFlag = true;
        }
        if (!ErrFlag)
        {
            for (int intRow = 0; intRow < Emp_DS.Rows.Count; intRow++)
            {
                intK = 1;

                string Emp_Total_Work_Time_1 = "00:00";
                //Get Employee Week OF DAY
                DataTable DS_WH = new DataTable();
                string Emp_WH_Day;
                string DOJ_Date_Str;
                string MachineID1 = Emp_DS.Rows[intRow]["MachineID"].ToString();

                string Query = " Select * from Employee_Mst_New_Emp where MachineID='" + MachineID1 + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' ";
                DS_WH = objdata.RptEmployeeMultipleDetails(Query);
                if (DS_WH.Rows.Count != 0)
                {
                    Emp_WH_Day = DS_WH.Rows[0]["WeekOff"].ToString();
                    DOJ_Date_Str = DS_WH.Rows[0]["DOJ"].ToString();
                }
                else
                {
                    Emp_WH_Day = "";
                    DOJ_Date_Str = "";
                }

                int colIndex = intK;
                string DayofWeekName = "";
                decimal Weekoff_Count = 0;
                isPresent = false;
                bool isWHPresent = false;
                decimal Present_Count = 0;
                decimal Present_WH_Count = 0;
                int Appsent_Count = 0;
                decimal Final_Count = 0;
                decimal Total_Days_Count = 0;
                string Already_Date_Check;
                int Days_Insert_RowVal = 0;
                decimal FullNight_Shift_Count = 0;
                int NFH_Days_Count = 0;
                decimal NFH_Days_Present_Count = 0;
                Already_Date_Check = "";
                string Year_Check = "";
                string Time_IN_Str = "";
                string Time_Out_Str = "";
                int g = 1;

                double OT_Time;

                OT_Time = 0;

                string INTime = "";
                string Multi_IN_Store = "";
                string Multi_OUT_Store = "";
                string OUTTime = "";

                for (intCol = 0; (intCol <= (daysAdded - 1)); intCol++)
                {

                    Emp_Total_Work_Time_1 = "00:00";
                    string Machine_ID_Str = "";
                    string OT_Week_OFF_Machine_No;
                    string Date_Value_Str = "";
                    string Total_Time_get = "";
                    string Final_OT_Work_Time_1 = "";
                    //DataSet mLocalDS = new DataSet();

                    //DataTable mLocalDS = new DataTable();

                    decimal Month_WH_Count = 0;
                    int j = 0;
                    double time_Check_dbl = 0;
                    string Date_Value_Str1 = "";
                    string Employee_Shift_Name_DB = "No Shift";
                    isPresent = false;
                    isWHPresent = false;

                    //Shift Change Check Variable Declaration Start
                    DateTime InTime_Check = new DateTime();
                    DateTime InToTime_Check = new DateTime();
                    TimeSpan InTime_TimeSpan;
                    string From_Time_Str = "";
                    string To_Time_Str = "";
                    //DataSet DS_InTime = new DataSet();
                    DataTable DS_Time = new DataTable();
                    //DataSet DS_Time = new DataSet();
                    DataTable DS_InTime = new DataTable();
                    DateTime EmpdateIN_Change = new DateTime();
                    DataTable InsertData = new DataTable();
                    string Final_InTime = "";
                    string Final_OutTime = "";
                    string Final_Shift = "";

                    int K = 0;
                    bool Shift_Check_blb = false;
                    string Shift_Start_Time_Change;
                    string Shift_End_Time_Change;
                    string Employee_Time_Change = "";
                    DateTime ShiftdateStartIN_Change = new DateTime();
                    DateTime ShiftdateEndIN_Change = new DateTime();

                    //Shift Change Check Variable Declaration End
                    string Employee_Punch = "";
                    string Employee_OUT_PUNCH = "";
                    Spin_Machine_ID_Str = Emp_DS.Rows[intRow]["MachineID"].ToString();

                    if (Spin_Machine_ID_Str == "1019")
                    {
                        Spin_Machine_ID_Str = "1019";
                    }

                    Machine_ID_Str = Emp_DS.Rows[intRow]["MachineID"].ToString();//UTF8Encryption()
                    //Machine_ID_Str = Emp_DS.Rows[intRow]["MachineID_Encrypt"].ToString();
                    OT_Week_OFF_Machine_No = Emp_DS.Rows[intRow]["MachineID"].ToString();
                    Date_Value_Str = Convert.ToDateTime(Get_Punching_Date1).AddDays(intCol).ToShortDateString();
                    Date_Value_Str1 = Convert.ToDateTime(Date_Value_Str).AddDays(1).ToShortDateString();

                    string Out_Punch_Date = Convert.ToDateTime(Get_Punching_Date1).AddDays(-1).ToShortDateString();
                    string Previous_Date = Convert.ToDateTime(Date_Value_Str).AddDays(-1).ToShortDateString();
                    //TimeIN Get

                    Multi_IN_Store = "";
                    Multi_OUT_Store = "";

                    SSQL = "Select Top 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";
                    mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                    //check with Previous Day Shift3
                    SSQL = "Select Top 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Previous_Date).ToString("yyyy/MM/dd") + " " + "22:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "01:00' Order by TimeIN ASC";
                    mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (mLocalDS.Rows.Count != 0)
                    {
                        SSQL = "Select Top 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";
                        mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                        //SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                        //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "11:30' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "06:30' Order by TimeIN ASC";
                        //mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                    }
                    else
                    {
                        SSQL = "Select Top 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";
                        mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                    }

                    if (Machine_ID_Str == "HqkNX5fl7DFCIm9t/Zq5Fw==")
                    {
                        Machine_ID_Str = "HqkNX5fl7DFCIm9t/Zq5Fw==";
                    }

                    ///Shift Check And Out Query Change
                    DataTable Shift_Ds1 = new DataTable();
                    string Start_IN1 = "";
                    string End_In1 = "";
                    string Shift_Name_Store1 = "No Shift";
                    DateTime ShiftdateStartIN_Check1 = new DateTime();
                    DateTime ShiftdateEndIN_Check1 = new DateTime();
                    DateTime EmpdateIN_Check1 = new DateTime();
                    if (mLocalDS.Rows.Count == 0)
                    {
                        Employee_Punch = "";
                    }
                    else
                    {
                        Employee_Punch = mLocalDS.Rows[0][0].ToString();
                    }
                    if (mLocalDS.Rows.Count != 0)
                    {
                        SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        if (Emp_DS.Rows[intRow]["ShiftType"].ToString().ToUpper() == "GENERAL".ToString().ToUpper())
                        {
                            SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                        }
                        else
                        {
                            SSQL = SSQL + " And ShiftDesc <> 'GENERAL'";
                        }
                        SSQL = SSQL + " Order by ShiftDesc Asc";
                        Shift_Ds1 = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (Shift_Ds1.Rows.Count != 0)
                        {
                            SSQL = "Select * from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";

                            if (Emp_DS.Rows[intRow]["ShiftType"].ToString().ToUpper() == "GENERAL".ToString().ToUpper()) // || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Watch & Ward").ToUpper()) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Manager").ToUpper()))
                            {
                                SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                            }
                            else
                            {
                                //SSQL = SSQL + " And ShiftDesc like '%SHIFT%'";
                            }

                            Shift_Ds1 = objdata.RptEmployeeMultipleDetails(SSQL);
                            Shift_Check_blb = false;
                            for (K = 0; K < Shift_Ds1.Rows.Count; K++)
                            {
                                Start_IN1 = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds1.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds1.Rows[K]["StartIN"].ToString();
                                End_In1 = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds1.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds1.Rows[K]["EndIN"].ToString();

                                ShiftdateStartIN_Check1 = Convert.ToDateTime(Start_IN1);
                                ShiftdateEndIN_Check1 = Convert.ToDateTime(End_In1);
                                EmpdateIN_Check1 = Convert.ToDateTime(Employee_Punch);
                                if (EmpdateIN_Check1 >= ShiftdateStartIN_Check1 && EmpdateIN_Check1 <= ShiftdateEndIN_Check1)
                                {
                                    Shift_Name_Store1 = Shift_Ds1.Rows[K]["ShiftDesc"].ToString();
                                    break;
                                }
                            }
                        }
                    }


                    //TimeOUT Get
                    if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT3".ToString().ToUpper())
                    {
                        SSQL = "Select Top 1 TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "13:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "10:00' Order by TimeOUT Desc";
                    }
                    else
                    {
                        SSQL = "Select Top 1 TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "06:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "04:00' Order by TimeOUT Desc";
                    }
                    mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);

                    //if (mLocalDS.Rows.Count == 0 && mLocalDS1.Rows.Count == 0)
                    //{
                    //    //Here Out Punch Check
                    //    //SSQL = OutPunch_Get(Machine_ID_Str, Date_Value_Str, Date_Value_Str1, Out_Punch_Date);
                    //    //mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                    //}

                    //Shift Change Check Start
                    //if (mLocalDS.Rows.Count != 0)
                    //{
                    //    InTime_Check = Convert.ToDateTime(mLocalDS.Rows[0]["TimeIN"].ToString());
                    //    InToTime_Check = InTime_Check.AddHours(2);

                    //    InTime_Check = Convert.ToDateTime(string.Format(Convert.ToString(InTime_Check), "HH:mm:ss"));
                    //    InToTime_Check = Convert.ToDateTime(string.Format(Convert.ToString(InToTime_Check), "HH:mm:ss"));

                    //    //Old Time check error for 24 format

                    //    string TimeIN = InTime_Check.ToString();
                    //    string[] TimeIN_Split = TimeIN.Split(' ');
                    //    string TimeIN1 = TimeIN_Split[1].ToString();
                    //    string[] final = TimeIN1.Split(':');
                    //    string Final_IN = "";
                    //    if (Convert.ToInt32(InTime_Check.Hour) >= 10)
                    //    {
                    //        if (Convert.ToInt32(InTime_Check.Minute) >= 10)
                    //        {
                    //            Final_IN = InTime_Check.Hour + ":" + InTime_Check.Minute;
                    //        }
                    //        else
                    //        {
                    //            Final_IN = InTime_Check.Hour + ":0" + InTime_Check.Minute;
                    //        }
                    //    }
                    //    else
                    //    {
                    //        if (Convert.ToInt32(InTime_Check.Minute) >= 10)
                    //        {
                    //            Final_IN = "0" + InTime_Check.Hour + ":" + InTime_Check.Minute;
                    //        }
                    //        else
                    //        {
                    //            Final_IN = "0" + InTime_Check.Hour + ":0" + InTime_Check.Minute;
                    //        }
                    //    }


                    //    string TimeOUT = InToTime_Check.ToString();
                    //    string[] TimeOUT_Split = TimeOUT.Split(' ');
                    //    string TimeOUT1 = TimeOUT_Split[1].ToString();
                    //    string[] final1 = TimeOUT1.Split(':');
                    //    string Final_IN1 = "";
                    //    if (Convert.ToInt32(InToTime_Check.Hour) >= 10)
                    //    {
                    //        if (Convert.ToInt32(InToTime_Check.Minute) >= 10)
                    //        {
                    //            Final_IN1 = InToTime_Check.Hour + ":" + InToTime_Check.Minute;
                    //        }
                    //        else
                    //        {
                    //            Final_IN1 = InToTime_Check.Hour + ":0" + InToTime_Check.Minute;
                    //        }
                    //    }
                    //    else
                    //    {
                    //        if (Convert.ToInt32(InToTime_Check.Minute) >= 10)
                    //        {
                    //            Final_IN1 = "0" + InToTime_Check.Hour + ":" + InToTime_Check.Minute;
                    //        }
                    //        else
                    //        {
                    //            Final_IN1 = "0" + InToTime_Check.Hour + ":0" + InToTime_Check.Minute;
                    //        }
                    //    }
                    //    string Final_IN_Date = InTime_Check.Date.ToString("dd/MM/yyyy");
                    //    string Final_IN_Date1 = InToTime_Check.Date.ToString("dd/MM/yyyy");
                    //    //string[] Night_Time_Check = Final_IN.Split(':');
                    //    ////Two Hours OutTime Check
                    //    //if (Night_Time_Check[0] == "00")
                    //    //{
                    //    //    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                    //    //            " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                    //    //}
                    //    //else
                    //    //{
                    //    //    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                    //    //            " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                    //    //}
                    //    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                    //                " And TimeOUT >='" + Convert.ToDateTime(Final_IN_Date).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN + "' And TimeOUT <='" + Convert.ToDateTime(Final_IN_Date1).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                    //    DS_Time = objdata.RptEmployeeMultipleDetails(SSQL);
                    //    if (DS_Time.Rows.Count != 0)
                    //    {
                    //        //After Out In Time Check
                    //        DateTime OUT_Winth_InTime_Check = Convert.ToDateTime(DS_Time.Rows[0]["TimeOUT"].ToString());
                    //        if (Convert.ToInt32(OUT_Winth_InTime_Check.Hour) >= 10)
                    //        {
                    //            if (Convert.ToInt32(OUT_Winth_InTime_Check.Minute) >= 10)
                    //            {
                    //                Final_IN1 = OUT_Winth_InTime_Check.Hour + ":" + OUT_Winth_InTime_Check.Minute;
                    //            }
                    //            else
                    //            {
                    //                Final_IN1 = OUT_Winth_InTime_Check.Hour + ":0" + OUT_Winth_InTime_Check.Minute;
                    //            }
                    //        }
                    //        else
                    //        {
                    //            if (Convert.ToInt32(OUT_Winth_InTime_Check.Minute) >= 10)
                    //            {
                    //                Final_IN1 = "0" + OUT_Winth_InTime_Check.Hour + ":" + OUT_Winth_InTime_Check.Minute;
                    //            }
                    //            else
                    //            {
                    //                Final_IN1 = "0" + OUT_Winth_InTime_Check.Hour + ":0" + OUT_Winth_InTime_Check.Minute;
                    //            }
                    //        }
                    //        string After_Final_Out_Date1 = OUT_Winth_InTime_Check.Date.ToString("dd/MM/yyyy");

                    //        if (After_Final_Out_Date1 == Date_Value_Str1)
                    //        {
                    //            SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'" +
                    //                   " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                    //        }
                    //        else
                    //        {
                    //            SSQL = "Select TimeIN from LogTime_IN where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                    //            " And TimeIN >='" + Convert.ToDateTime(After_Final_Out_Date1).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                    //        }
                    //        DS_InTime = objdata.RptEmployeeMultipleDetails(SSQL);
                    //        if (DS_InTime.Rows.Count != 0)
                    //        {
                    //            //DataSet Shift_DS_Change = new DataSet();

                    //            DataTable Shift_DS_Change = new DataTable();

                    //            Final_InTime = DS_InTime.Rows[0]["TimeIN"].ToString();
                    //            //Check With IN Time Shift
                    //            SSQL = "Select * from Shift_Mst Where ShiftDesc like '%SHIFT%'";
                    //            SSQL = SSQL + " And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    //            Shift_DS_Change = objdata.RptEmployeeMultipleDetails(SSQL);
                    //            Shift_Check_blb = false;
                    //            for (int k = 0; k < Shift_DS_Change.Rows.Count; k++)
                    //            {
                    //                Shift_Start_Time_Change = Date_Value_Str + " " + Shift_DS_Change.Rows[k]["StartIN"].ToString();
                    //                if (Shift_DS_Change.Rows[k]["EndIN_Days"].ToString() == "1")
                    //                {
                    //                    Shift_End_Time_Change = Date_Value_Str1 + " " + Shift_DS_Change.Rows[k]["EndIN"].ToString();
                    //                }
                    //                else
                    //                {
                    //                    Shift_End_Time_Change = Date_Value_Str + " " + Shift_DS_Change.Rows[k]["EndIN"].ToString();
                    //                }

                    //                ShiftdateStartIN_Change = System.Convert.ToDateTime(Shift_Start_Time_Change);
                    //                ShiftdateEndIN_Change = System.Convert.ToDateTime(Shift_End_Time_Change);

                    //                if (EmpdateIN_Change >= ShiftdateStartIN_Change && EmpdateIN_Change <= ShiftdateEndIN_Change)
                    //                {
                    //                    Final_Shift = Shift_DS_Change.Rows[k]["ShiftDesc"].ToString();
                    //                    Shift_Check_blb = true;
                    //                    break;
                    //                }
                    //                ShiftdateStartIN_Change = System.Convert.ToDateTime(Shift_Start_Time_Change);
                    //                ShiftdateEndIN_Change = System.Convert.ToDateTime(Shift_End_Time_Change);
                    //                EmpdateIN_Change = System.Convert.ToDateTime(Final_InTime);
                    //                if (EmpdateIN_Change >= ShiftdateStartIN_Change && EmpdateIN_Change <= ShiftdateEndIN_Change)
                    //                {
                    //                    Final_Shift = Shift_DS_Change.Rows[k]["ShiftDesc"].ToString();
                    //                    Shift_Check_blb = true;
                    //                    break;
                    //                }
                    //            }
                    //            if (Shift_Check_blb == true)
                    //            {

                    //                //IN Time Query Update
                    //                string Querys = "";
                    //                Querys = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'" +
                    //                " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                    //                mLocalDS = objdata.RptEmployeeMultipleDetails(Querys);

                    //                if (Final_Shift.ToUpper() == "SHIFT2")
                    //                {
                    //                    Querys = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                    //                    " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "13:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "03:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                    //                }
                    //                else
                    //                {
                    //                    Querys = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                    //                            " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "17:40' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";

                    //                }
                    //                mLocalDS1 = objdata.RptEmployeeMultipleDetails(Querys);
                    //            }
                    //            else
                    //            {
                    //                //Get Employee In Time
                    //                SSQL = "Select TimeIN from LogTime_IN where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                    //                " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                    //                mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                    //                //TimeOUT Get
                    //                SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                    //                       " And TimeOUT >'" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                    //                mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                    //            }
                    //        }
                    //        else
                    //        {
                    //            //Get Employee In Time
                    //            SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'" +
                    //                   " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                    //            mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                    //            //TimeOUT Get
                    //            //SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                    //            //      " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                    //            SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                    //            " And TimeOUT >'" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "23:55" + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";

                    //            mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                    //            if (mLocalDS1.Rows.Count == 0)
                    //            {
                    //                SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                    //                " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";

                    //                mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                    //            }

                    //        }
                    //    }
                    //    else
                    //    {
                    //        //Get Employee In Time
                    //        SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'" +
                    //               " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                    //        mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                    //        //TimeOUT Get
                    //        SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                    //              " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                    //        mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                    //    }
                    //}
                    //Shift Change Check End 


                    if (mLocalDS.Rows.Count <= 0)
                    {
                        Time_IN_Str = "";
                        INTime = "";
                    }
                    else
                    {
                        DateTime datetime1 = Convert.ToDateTime(mLocalDS.Rows[0][0].ToString());
                        INTime = datetime1.ToString("hh:mm tt");
                        DataTable DT_MUL_IN = new DataTable();
                        SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";
                        DT_MUL_IN = objdata.RptEmployeeMultipleDetails(SSQL);
                        for (int IN_M = 0; IN_M < DT_MUL_IN.Rows.Count; IN_M++)
                        {
                            DateTime datetime_INM = Convert.ToDateTime(DT_MUL_IN.Rows[IN_M][0].ToString());
                            if (IN_M == 0)
                            {
                                Multi_IN_Store = datetime_INM.ToString("hh:mm tt");
                            }
                            else
                            {
                                Multi_IN_Store = Multi_IN_Store + "," + datetime_INM.ToString("hh:mm tt");
                            }
                        }
                        //INTime = string.Format("{0:hh:mm tt}", mLocalDS.Rows[0][0].ToString());
                    }

                    if (mLocalDS1.Rows.Count <= 0)
                    {
                        Time_Out_Str = "";
                        OUTTime = "";
                    }
                    else
                    {
                        DateTime datetime = Convert.ToDateTime(mLocalDS1.Rows[mLocalDS1.Rows.Count - 1][0].ToString());
                        OUTTime = datetime.ToString("hh:mm tt");
                        //TimeOUT Get
                        DataTable DT_MUL_OUT = new DataTable();
                        if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT3".ToString().ToUpper())
                        {
                            SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "13:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "10:00' Order by TimeOUT Asc";
                        }
                        else
                        {
                            SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "06:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "04:00' Order by TimeOUT Asc";
                        }
                        DT_MUL_OUT = objdata.RptEmployeeMultipleDetails(SSQL);

                        for (int IN_O = 0; IN_O < DT_MUL_OUT.Rows.Count; IN_O++)
                        {
                            DateTime datetime_INO = Convert.ToDateTime(DT_MUL_OUT.Rows[IN_O][0].ToString());
                            if (IN_O == 0)
                            {
                                Multi_OUT_Store = datetime_INO.ToString("hh:mm tt");
                            }
                            else
                            {
                                Multi_OUT_Store = Multi_OUT_Store + "," + datetime_INO.ToString("hh:mm tt");
                            }
                        }

                        //OUTTime = string.Format(Convert.ToString(datetime), "HH:mm:ss tt");
                        //OUTTime = string.Format("{0:hh:mm tt}", mLocalDS1.Rows[0][0].ToString());

                    }

                    if (mLocalDS.Rows.Count == 0)
                    {
                        Employee_Punch = "";
                    }
                    else
                    {
                        Employee_Punch = mLocalDS.Rows[0][0].ToString();
                    }
                    if (mLocalDS.Rows.Count > 1)
                    {
                        for (int tin = 0; tin < mLocalDS.Rows.Count; tin++)
                        {
                            Time_IN_Str = mLocalDS.Rows[tin][0].ToString();
                            if (mLocalDS1.Rows.Count > tin)
                            {
                                Time_Out_Str = mLocalDS1.Rows[tin][0].ToString();
                            }
                            else if (mLocalDS1.Rows.Count > mLocalDS.Rows.Count)
                            {
                                Time_Out_Str = mLocalDS1.Rows[mLocalDS1.Rows.Count - 1][0].ToString();
                            }
                            else
                            {
                                Time_Out_Str = "";
                            }
                            TimeSpan ts4 = new TimeSpan();
                            ts4 = Convert.ToDateTime(string.Format("{0:hh\\:mm}", Emp_Total_Work_Time_1)).TimeOfDay;
                            if (mLocalDS.Rows.Count <= 0)
                            {
                                Time_IN_Str = "";
                            }
                            else
                            {
                                Time_IN_Str = mLocalDS.Rows[tin][0].ToString();
                            }
                            if (Time_IN_Str == "" || Time_Out_Str == "")
                            {
                                time_Check_dbl = time_Check_dbl;
                            }
                            else
                            {

                                DateTime date1 = System.Convert.ToDateTime(Time_IN_Str);
                                DateTime date2 = System.Convert.ToDateTime(Time_Out_Str);
                                TimeSpan ts = new TimeSpan();
                                ts = date2.Subtract(date1);

                                //& ":" & Trim(ts.Minutes)
                                Total_Time_get = (ts.Hours).ToString();
                                ts4 = ts4.Add(ts);
                                Total_Time_get = ts4.Hours.ToString();
                                //OT Time Get
                                Emp_Total_Work_Time_1 = (ts4.Hours) + ":" + (ts4.Minutes);
                                Emp_Total_Work_Time_1 = (ts4.Hours) + ":" + (ts4.Minutes);

                                if (Left_Val(ts4.Minutes.ToString(), 1) == "-" || Left_Val(ts4.Hours.ToString(), 1) == "-" || Emp_Total_Work_Time_1 == "0:-1")
                                {
                                    Emp_Total_Work_Time_1 = "00:00";

                                }
                                if (Left_Val(Total_Time_get, 1) == "-")
                                {
                                    date2 = System.Convert.ToDateTime(Time_Out_Str).AddDays(1);
                                    ts = date2.Subtract(date1);
                                    ts = date2.Subtract(date1);
                                    Total_Time_get = (ts.Hours).ToString();
                                    time_Check_dbl = double.Parse(Total_Time_get);
                                    Emp_Total_Work_Time_1 = (ts.Hours) + ":" + (ts.Minutes).ToString();
                                    Time_Minus_Value_Check = Emp_Total_Work_Time_1.Split(':');

                                    if (Left_Val(Time_Minus_Value_Check[0], 1) == "-" || Left_Val(Time_Minus_Value_Check[1], 1) == "-")
                                    {
                                        Emp_Total_Work_Time_1 = "00:00";
                                    }
                                    if (Left_Val(Emp_Total_Work_Time_1, 1) == "0:" || Emp_Total_Work_Time_1 == "0:1" || Emp_Total_Work_Time_1 == "0:-3")
                                    {
                                        Emp_Total_Work_Time_1 = "00:00";
                                    }

                                }
                                else
                                {
                                    //time_Check_dbl = time_Check_dbl + double.Parse(Total_Time_get);
                                    time_Check_dbl = double.Parse(Total_Time_get);
                                }
                            }

                            //break;

                        }//For End
                    }
                    else
                    {
                        TimeSpan ts4 = new TimeSpan();
                        ts4 = Convert.ToDateTime(string.Format("{0:hh\\:mm}", Emp_Total_Work_Time_1)).TimeOfDay;

                        if (mLocalDS.Rows.Count <= 0)
                        {
                            Time_IN_Str = "";
                        }
                        else
                        {
                            Time_IN_Str = mLocalDS.Rows[0][0].ToString();
                        }
                        for (int tout = 0; tout < mLocalDS1.Rows.Count; tout++)
                        {
                            if (mLocalDS1.Rows.Count <= 0)
                            {
                                Time_Out_Str = "";
                            }
                            else
                            {
                                Time_Out_Str = mLocalDS1.Rows[0][0].ToString();
                            }

                            //break;

                        }
                        //Emp_Total_Work_Time
                        if (Time_IN_Str == "" || Time_Out_Str == "")
                        {
                            time_Check_dbl = 0;
                        }
                        else
                        {
                            DateTime date1 = System.Convert.ToDateTime(Time_IN_Str);
                            DateTime date2 = System.Convert.ToDateTime(Time_Out_Str);
                            TimeSpan ts = new TimeSpan();
                            ts = date2.Subtract(date1);
                            ts = date2.Subtract(date1);
                            Total_Time_get = (ts.Hours).ToString();
                            ts4 = ts4.Add(ts);
                            //OT Time Get
                            Emp_Total_Work_Time_1 = (ts4.Hours) + ":" + (ts4.Minutes);
                            Time_Minus_Value_Check = Emp_Total_Work_Time_1.Split(':');

                            if (Left_Val(Time_Minus_Value_Check[0], 1) == "-" || Left_Val(Time_Minus_Value_Check[1], 1) == "-")
                            {
                                Emp_Total_Work_Time_1 = "00:00";
                            }
                            if (Left_Val(Emp_Total_Work_Time_1, 1) == "0:" || Emp_Total_Work_Time_1 == "0:-1" || Emp_Total_Work_Time_1 == "0:-3")
                            {
                                Emp_Total_Work_Time_1 = "00:00";
                            }
                            if (Left_Val(Total_Time_get, 1) == "-")
                            {

                                date2 = System.Convert.ToDateTime(Time_Out_Str).AddDays(1);
                                ts = date2.Subtract(date1);
                                ts = date2.Subtract(date1);
                                Total_Time_get = ts.Hours.ToString();
                                time_Check_dbl = double.Parse(Total_Time_get);
                                Emp_Total_Work_Time_1 = (ts.Hours) + ":" + (ts.Minutes);
                                Time_Minus_Value_Check = Emp_Total_Work_Time_1.Split(':');
                                if (Left_Val(Time_Minus_Value_Check[0], 1) == "-" || Left_Val(Time_Minus_Value_Check[1], 1) == "-")
                                {
                                    Emp_Total_Work_Time_1 = "00:00";

                                    time_Check_dbl = 0;
                                }
                                if (Left_Val(Emp_Total_Work_Time_1, 1) == "0:" || Emp_Total_Work_Time_1 == "0:-1" || Emp_Total_Work_Time_1 == "0:-3")
                                {
                                    Emp_Total_Work_Time_1 = "00:00";

                                    time_Check_dbl = 0;
                                }
                            }
                            else
                            {
                                time_Check_dbl = double.Parse(Total_Time_get);
                            }
                        }
                    }
                    //Emp_Total_Work_Time

                    Employee_OUT_PUNCH = Time_Out_Str;

                    //Emp_Total_Work_Time
                    string Emp_Total_Work_Time = "";
                    string Final_OT_Work_Time = "00:00";
                    string Final_OT_Work_Time_Val = "00:00";
                    Emp_Total_Work_Time = Emp_Total_Work_Time_1;
                    //Find Week OFF
                    string Employee_Week_Name = "";
                    string Assign_Week_Name = "";
                    //mLocalDS = Nothing
                    Employee_Week_Name = Convert.ToDateTime(Date_Value_Str).DayOfWeek.ToString();
                    SSQL = "Select WeekOff from Shiftrrecording where MachineNo='" + OT_Week_OFF_Machine_No + "'";
                    mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (mLocalDS.Rows.Count <= 0)
                    {
                        Assign_Week_Name = "";
                    }
                    else
                    {
                        //Assign_Week_Name = mLocalDS.Tables(0).Rows(0)(0)
                        Assign_Week_Name = "";
                    }

                    //NFH Days Check Start
                    bool NFH_Day_Check = false;
                    DateTime NFH_Date = new DateTime();
                    DateTime DOJ_Date_Format = new DateTime();
                    String qry_nfh = "Select NFHDate from NFH_Mst where NFHDate=convert(varchar,'" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + "',103)";
                    mLocalDS = objdata.RptEmployeeMultipleDetails(qry_nfh);
                    //If mLocalDS.Tables(0).Rows.Count > 0 Then
                    //    'Date OF Joining Check Start
                    //    If DOJ_Date_Str <> "" Then
                    //        NFH_Date = mLocalDS.Tables(0).Rows(0)("NFHDate")
                    //        DOJ_Date_Format = DOJ_Date_Str
                    //        If DOJ_Date_Format.Date < NFH_Date.Date Then
                    //            'isPresent = True
                    //            NFH_Day_Check = True
                    //            NFH_Days_Count = NFH_Days_Count + 1
                    //        Else
                    //            'Skip
                    //       End If
                    //    Else
                    //        'isPresent = True
                    //        NFH_Day_Check = True
                    //        NFH_Days_Count = NFH_Days_Count + 1
                    //    End If
                    //    'Date OF Joining Check End
                    //End If
                    //NFH Days Check End

                    if (Employee_Week_Name.ToUpper() == Assign_Week_Name.ToUpper())
                    {
                        //Skip
                    }
                    else
                    {
                        //Get Employee Work Time
                        Double Calculate_Attd_Work_Time = 0;
                        Double Calculate_Attd_Work_Time_half = 0;
                        Calculate_Attd_Work_Time_half = 5.0;
                        Calculate_Attd_Work_Time = 7.20;


                        string Wages_Name_Check = "";
                        DataTable MDS_DS = new DataTable();
                        SSQL = "Select * from Employee_Mst_New_Emp where MachineID='" + OT_Week_OFF_Machine_No + "' and CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        MDS_DS = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (MDS_DS.Rows.Count != 0)
                        {
                            Wages_Name_Check = MDS_DS.Rows[0]["Wages"].ToString();
                        }
                        //if(((Wages_Name_Check).ToUpper()== ("STAFF")) || ((Wages_Name_Check).ToUpper() == ("Watch & Ward").ToUpper()) || ((Wages_Name_Check).ToUpper()== ("Manager").ToUpper()))
                        //{
                        //    Calculate_Attd_Work_Time = 8;
                        //}
                        //else
                        //{
                        //    Calculate_Attd_Work_Time = 8;
                        //}

                        string Employee_Work_Time = "0.0";
                        string[] Timing_Spilit = Emp_Total_Work_Time_1.Split(':');
                        Employee_Work_Time = Timing_Spilit[0].ToString() + "." + Timing_Spilit[1].ToString();
                        halfPresent = "0"; //Half Days Calculate Start
                        //if (time_Check_dbl >= Calculate_Attd_Work_Time_half && time_Check_dbl < Calculate_Attd_Work_Time)
                        if (Convert.ToDouble(Employee_Work_Time) >= Calculate_Attd_Work_Time_half && Convert.ToDouble(Employee_Work_Time) < Calculate_Attd_Work_Time)
                        {
                            isPresent = true;
                            halfPresent = "1";
                        }
                        //Half Days Calculate End
                        //if (time_Check_dbl >= Calculate_Attd_Work_Time)
                        if (Convert.ToDouble(Employee_Work_Time) >= Calculate_Attd_Work_Time)
                        {
                            isPresent = true;
                            halfPresent = "0";
                        }
                    }

                    //Shift Check Code Start
                    DataTable Shift_Ds = new DataTable();
                    string Start_IN = "";
                    string End_In = "";
                    string Shift_Name_Store = "";
                    bool Shift_Check_blb_Check = false;

                    DateTime ShiftdateStartIN_Check = new DateTime();
                    DateTime ShiftdateEndIN_Check = new DateTime();
                    DateTime EmpdateIN_Check = new DateTime();
                    //if( isPresent == true)
                    //{
                    //    Shift_Check_blb_Check = false;
                    //    if((Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("STAFF")) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper()== ("Watch & Ward")))
                    //    {
                    //        Employee_Shift_Name_DB = "GENERAL";
                    //    }
                    //    else
                    //    {

                    //        //Shift Master Check Code Start
                    //        SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ShiftDesc <> 'GENERAL' Order by ShiftDesc Asc";
                    //        Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                    //        if(Shift_Ds.Rows.Count != 0 )
                    //        {
                    //            SSQL = "Select * from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ShiftDesc like '%SHIFT%'";
                    //            Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                    //            Shift_Check_blb = false;
                    //            for(K = 0;K < Shift_Ds.Rows.Count;K++)
                    //            {
                    //                Start_IN = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["StartIN"].ToString();
                    //                End_In = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["EndIN"].ToString();

                    //                ShiftdateStartIN_Check = Convert.ToDateTime(Start_IN);
                    //                ShiftdateEndIN_Check = Convert.ToDateTime(End_In);
                    //                EmpdateIN_Check = Convert.ToDateTime(Employee_Punch);
                    //                if(EmpdateIN_Check >= ShiftdateStartIN_Check && EmpdateIN_Check <= ShiftdateEndIN_Check)
                    //                {
                    //                    Employee_Shift_Name_DB = Shift_Ds.Rows[K]["ShiftDesc"].ToString();
                    //                    Shift_Check_blb_Check = true ;
                    //                    break;
                    //                }
                    //            }
                    //            if(Shift_Check_blb_Check == false)
                    //            {
                    //                Employee_Shift_Name_DB = "No Shift";
                    //            }
                    //        }
                    //        else
                    //        {
                    //            Employee_Shift_Name_DB = "No Shift";
                    //        }
                    //        //Shift Master Check Code End

                    //    }
                    //}
                    //else
                    //{
                    //    Shift_Name_Store = "No Shift";
                    //}



                    if (Time_IN_Str != "")
                    {
                        Shift_Check_blb_Check = false;
                        //if ((Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("STAFF")) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Watch & Ward").ToUpper()) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() ==("Manager").ToUpper()))
                        //{
                        //    Employee_Shift_Name_DB = "GENERAL";
                        //}
                        //else
                        //{

                        //Shift Master Check Code Start
                        //SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ShiftDesc <> 'GENERAL' Order by ShiftDesc Asc";

                        SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        if (Emp_DS.Rows[intRow]["ShiftType"].ToString().ToUpper() == "GENERAL".ToString().ToUpper())
                        {
                            SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                        }
                        else
                        {
                            SSQL = SSQL + " And ShiftDesc <> 'GENERAL'";
                        }
                        SSQL = SSQL + " Order by ShiftDesc Asc";
                        Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (Shift_Ds.Rows.Count != 0)
                        {
                            SSQL = "Select * from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'"; //And ShiftDesc like '%SHIFT%'";
                            //if ((Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("STAFF")) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Watch & Ward").ToUpper()) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Manager").ToUpper()))
                            //{
                            //    SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                            //}
                            //else
                            //{
                            //    SSQL = SSQL + " And ShiftDesc like '%SHIFT%'";
                            //}

                            if (Emp_DS.Rows[intRow]["ShiftType"].ToString().ToUpper() == "GENERAL".ToString().ToUpper()) // || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Watch & Ward").ToUpper()) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Manager").ToUpper()))
                            {
                                SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                            }
                            else
                            {
                                //SSQL = SSQL + " And ShiftDesc like '%SHIFT%'";
                            }

                            Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                            Shift_Check_blb = false;
                            for (K = 0; K < Shift_Ds.Rows.Count; K++)
                            {
                                Start_IN = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["StartIN"].ToString();
                                End_In = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["EndIN"].ToString();

                                ShiftdateStartIN_Check = Convert.ToDateTime(Start_IN);
                                ShiftdateEndIN_Check = Convert.ToDateTime(End_In);
                                EmpdateIN_Check = Convert.ToDateTime(Employee_Punch);
                                if (EmpdateIN_Check >= ShiftdateStartIN_Check && EmpdateIN_Check <= ShiftdateEndIN_Check)
                                {
                                    Employee_Shift_Name_DB = Shift_Ds.Rows[K]["ShiftDesc"].ToString();
                                    Shift_Check_blb_Check = true;
                                    break;
                                }
                            }
                            if (Shift_Check_blb_Check == false)
                            {
                                Employee_Shift_Name_DB = "No Shift";
                            }
                        }
                        else
                        {
                            Employee_Shift_Name_DB = "No Shift";
                        }
                        //Shift Master Check Code End

                        //}
                    }
                    else
                    {
                        Shift_Name_Store = "No Shift";
                        Employee_Shift_Name_DB = "No Shift";
                    }

                    //Shift Check Code End



                    string ShiftType = "";
                    string Pre_Abs = "";
                    if (isPresent == true)
                    {

                        if (Employee_Shift_Name_DB != "No Shift")
                        {
                            ShiftType = "Proper";

                            if (halfPresent == "1")
                            {
                                Pre_Abs = "Half Day";
                            }
                            else
                            {
                                Pre_Abs = "Present";
                            }

                        }
                        else
                        {
                            ShiftType = "Mismatch";

                            if (halfPresent == "1")
                            {
                                Pre_Abs = "Half Day";
                            }
                            else
                            {
                                Pre_Abs = "Present";
                            }

                        }

                    }
                    else
                    {

                        if (INTime == "" && OUTTime == "")
                        {
                            ShiftType = "Leave";
                            Employee_Shift_Name_DB = "Leave";
                            Pre_Abs = "Leave";

                        }
                        else if (INTime == "")
                        {
                            if (OUTTime != "")
                            {
                                ShiftType = "Improper";
                            }
                            Pre_Abs = "Absent";

                        }
                        else if (OUTTime == "")
                        {
                            if (INTime != "")
                            {
                                ShiftType = "Improper";
                            }
                            Pre_Abs = "Absent";

                        }
                        else if (INTime != "" && OUTTime != "")
                        {
                            ShiftType = "Absent";
                            Pre_Abs = "Absent";

                        }
                    }

                    //LateIN & EarlyOUT Check by Selva
                    string LateIN = "";
                    string EarlyOUT = "";
                    string EmpIN = "";
                    string EmpOUT = "";
                    string StartOUT = "";
                    string EndOUT = "";

                    if (Time_IN_Str != "")
                    {



                        DateTime ShiftStartOUT_Check;
                        DateTime ShiftEndOUT_Check;
                        DateTime EmpdateOUT_Check;

                        SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        if (Emp_DS.Rows[intRow]["ShiftType"].ToString().ToUpper() == "GENERAL".ToString().ToUpper())
                        {
                            SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                        }
                        else
                        {
                            SSQL = SSQL + " And ShiftDesc <> 'GENERAL'";
                        }
                        SSQL = SSQL + " Order by ShiftDesc Asc";
                        Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (Shift_Ds.Rows.Count != 0)
                        {
                            SSQL = "Select * from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'"; //And ShiftDesc like '%SHIFT%'";

                            if (Emp_DS.Rows[intRow]["ShiftType"].ToString().ToUpper() == "GENERAL".ToString().ToUpper())
                            {
                                SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                            }
                            else
                            {
                                //SSQL = SSQL + " And ShiftDesc like '%SHIFT%'";
                            }

                            Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                            Shift_Check_blb = false;
                            for (K = 0; K < Shift_Ds.Rows.Count; K++)
                            {
                                //  Start_IN = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["StartIN"].ToString();
                                End_In = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["EndIN"].ToString();
                                StartOUT = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["StartOUT_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["StartOUT"].ToString();
                                //  EndOUT = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndOUT_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["EndOUT"].ToString();

                                //  ShiftdateStartIN_Check = Convert.ToDateTime(Start_IN);
                                ShiftdateEndIN_Check = Convert.ToDateTime(End_In);

                                ShiftStartOUT_Check = Convert.ToDateTime(StartOUT);
                                //  ShiftEndOUT_Check = Convert.ToDateTime(EndOUT);

                                EmpdateIN_Check = Convert.ToDateTime(Employee_Punch);
                                //  EmpdateOUT_Check = Convert.ToDateTime(Employee_OUT_PUNCH);
                                if (Employee_Shift_Name_DB == "No Shift")
                                {
                                    if (EmpdateIN_Check >= ShiftdateEndIN_Check && EmpdateIN_Check <= ShiftStartOUT_Check)
                                    {
                                        TimeSpan ts;
                                        ts = EmpdateIN_Check - ShiftdateEndIN_Check;
                                        LateIN = ts.Hours.ToString("00") + ":" + ts.Minutes.ToString("00");
                                        Shift_Check_blb = true;
                                        break;
                                    }
                                }
                            }
                            if ((Employee_Shift_Name_DB != "No Shift" && Employee_OUT_PUNCH != "") || Shift_Check_blb)
                            {
                                SSQL = "";
                                SSQL = "Select * from Shift_mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " and ShiftDesc='" + Employee_Shift_Name_DB + "'";
                                DataTable dt_ = new DataTable();
                                dt_ = objdata.RptEmployeeMultipleDetails(SSQL);
                                if (dt_.Rows.Count > 0)
                                {
                                    //  Start_IN = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[0]["StartIN"].ToString();
                                    //  End_In = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[0]["EndIN"].ToString();
                                    StartOUT = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(dt_.Rows[0]["StartOUT_Days"])).ToString("dd/MM/yyyy") + " " + dt_.Rows[0]["StartOUT"].ToString();
                                    //   EndOUT = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndOUT_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[0]["EndOUT"].ToString();
                                    EmpdateOUT_Check = Convert.ToDateTime(Employee_OUT_PUNCH);
                                    ShiftStartOUT_Check = Convert.ToDateTime(StartOUT);

                                    if (EmpdateOUT_Check >= ShiftdateEndIN_Check && EmpdateOUT_Check <= ShiftStartOUT_Check)
                                    {
                                        TimeSpan ts;
                                        ts = ShiftStartOUT_Check - EmpdateOUT_Check;
                                        EarlyOUT = ts.Hours.ToString("00") + ":" + ts.Minutes.ToString("00");
                                        Shift_Check_blb = true;
                                        //break;
                                    }
                                }

                            }
                        }
                    }


                    //Week OF Day Check
                    bool Check_Week_Off_DOJ = false;
                    string Attn_Date_Day = DateTime.Parse(Date_Value_Str).DayOfWeek.ToString();
                    if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())
                    {

                        //'Check DOJ Date to Report Date
                        DateTime Week_Off_Date;
                        DateTime WH_DOJ_Date_Format;

                        if (((Emp_DS.Rows[intRow]["Wages"].ToString().Trim().ToUpper()) == ("STAFF").ToUpper()) || ((Emp_DS.Rows[intRow]["Wages"].ToString().Trim().ToUpper()) == ("Watch & Ward").ToUpper()))
                        {
                            if (DOJ_Date_Str == "")
                            {
                                Week_Off_Date = Convert.ToDateTime(Date_Value_Str); //Report Date
                                WH_DOJ_Date_Format = Convert.ToDateTime(DOJ_Date_Str);
                                if (WH_DOJ_Date_Format <= Week_Off_Date)
                                {
                                    Check_Week_Off_DOJ = true;
                                }
                                else
                                {
                                    Check_Week_Off_DOJ = false;
                                }
                            }
                            else
                            {
                                Check_Week_Off_DOJ = true;
                            }
                        }
                        else
                        {
                            Check_Week_Off_DOJ = true;
                        }

                        Month_WH_Count = Month_WH_Count + 1;
                        if (isPresent == true)
                        {
                            if (NFH_Day_Check == false)
                            {
                                if (halfPresent == "1")
                                {
                                    Present_WH_Count = Convert.ToDecimal(Convert.ToDouble(Present_WH_Count) + (0.5));
                                }
                                else if (halfPresent == "0")
                                {
                                    Present_WH_Count = Present_WH_Count + 1;
                                }
                            }
                        }

                    }

                    if (isPresent == true)
                    {
                        if (halfPresent == "1")
                        {
                            Present_Count = Convert.ToDecimal(Convert.ToDouble(Present_Count) + (0.5));
                        }
                        else if (halfPresent == "0")
                        {
                            Present_Count = Present_Count + 1;
                        }
                    }
                    else
                    {
                        Appsent_Count = Appsent_Count + 1;
                    }
                    //'colIndex += shiftCount
                    //intK += 1


                    //OT Hrs Checking
                    string OT_Hrs_Save = "0";
                    string HRS_Eligible_Checking = "0";
                    if (Emp_DS.Rows[intRow]["OTEligible"].ToString().ToUpper() == "Yes".ToString().ToUpper())
                    {
                        string Attn_Date_Day1 = DateTime.Parse(Date_Value_Str).DayOfWeek.ToString();
                        if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day1).ToUpper())
                        {
                            string[] Hrs_Spilit1 = Emp_Total_Work_Time_1.Split(':');
                            string Hrs_Str1 = Hrs_Spilit1[0].ToString();
                            string Minutes_Str1 = Hrs_Spilit1[1].ToString();
                            string Minus_Add1 = "0";
                            string Final_Hours1 = "0";
                            if (Convert.ToDouble(Minutes_Str1) >= 11 && Convert.ToDouble(Minutes_Str1) <= 20)
                            {
                                Minus_Add1 = "0.25";
                            }
                            if (Convert.ToDouble(Minutes_Str1) >= 21 && Convert.ToDouble(Minutes_Str1) <= 40)
                            {
                                Minus_Add1 = "0.50";
                            }
                            if (Convert.ToDouble(Minutes_Str1) >= 41 && Convert.ToDouble(Minutes_Str1) <= 59)
                            {
                                Minus_Add1 = "1";
                            }

                            Final_Hours1 = (Convert.ToDecimal(Hrs_Str1) + Convert.ToDecimal(Minus_Add1)).ToString();
                            OT_Hrs_Save = Final_Hours1;
                        }
                        else
                        {
                            if (isPresent == true)
                            {
                                string[] Hrs_Spilit = Emp_Total_Work_Time_1.Split(':');
                                string Hrs_Str = Hrs_Spilit[0].ToString();
                                string Minutes_Str = Hrs_Spilit[1].ToString();
                                string Minus_Add = "0";
                                string Final_Hours = "0";
                                if (Convert.ToDouble(Minutes_Str) >= 11 && Convert.ToDouble(Minutes_Str) <= 20)
                                {
                                    Minus_Add = "0.25";
                                }
                                if (Convert.ToDouble(Minutes_Str) >= 21 && Convert.ToDouble(Minutes_Str) <= 40)
                                {
                                    Minus_Add = "0.50";
                                }
                                if (Convert.ToDouble(Minutes_Str) >= 41 && Convert.ToDouble(Minutes_Str) <= 59)
                                {
                                    Minus_Add = "1";
                                }

                                Final_Hours = (Convert.ToDecimal(Hrs_Str) + Convert.ToDecimal(Minus_Add)).ToString();
                                if (Emp_DS.Rows[intRow]["ShiftType"].ToString().ToUpper() == "GENERAL")
                                {
                                    if (Convert.ToDecimal(Final_Hours) >= Convert.ToDecimal(10.5))
                                    {
                                        HRS_Eligible_Checking = (Convert.ToDecimal(Final_Hours) - Convert.ToDecimal(9.5)).ToString();
                                        OT_Hrs_Save = HRS_Eligible_Checking;
                                    }
                                }
                                if (Emp_DS.Rows[intRow]["ShiftType"].ToString().ToUpper() == "SHIFT")
                                {
                                    if (Convert.ToDecimal(Final_Hours) >= Convert.ToDecimal(9.5))
                                    {
                                        HRS_Eligible_Checking = (Convert.ToDecimal(Final_Hours) - Convert.ToDecimal(8.5)).ToString();
                                        OT_Hrs_Save = HRS_Eligible_Checking;
                                    }
                                }

                            }
                        }
                    }

                    //OT Hours Save Table


                    //string SSQL = "";
                    DataTable DT_Check = new DataTable();
                    DataTable mDataSet = new DataTable();
                    //Update Employee Worked_Days
                    SSQL = "Select * from LogTime_Days where MachineID='" + Get_Machine_ID + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Attn_Date_Str='" + Date_Value_Str + "'";
                    mDataSet = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (mDataSet.Rows.Count != 0)
                    {

                        SSQL = "Delete from LogTime_Days where MachineID='" + Get_Machine_ID + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Attn_Date_Str='" + Date_Value_Str + "'";
                        objdata.RptEmployeeMultipleDetails(SSQL);
                        //SSQL = "Delete from OTHours where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And TranDate='" + Date_Value_Str + "'";
                        //objdata.RptEmployeeMultipleDetails(SSQL);


                    }
                    SSQL = " Select * from OTHours where trandate='" + Date_Value_Str + "' and dept='" + Emp_DS.Rows[intRow]["DeptName"] + "' and SubSection='" + Emp_DS.Rows[intRow]["Subsection_Name"].ToString() + "' and status='3' and CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "' ";
                    DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_Check.Rows.Count == 0)
                    {



                        SSQL = " Select * from OTHours where trandate='" + Date_Value_Str + "' and dept='" + Emp_DS.Rows[intRow]["DeptName"] + "' and SubSection='" + Emp_DS.Rows[intRow]["Subsection_Name"].ToString() + "'  and CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "' ";
                        DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (DT_Check.Rows.Count > 0)
                        {
                            string status = DT_Check.Rows[0]["Status"].ToString();
                            if (status == "0")
                            {
                                SSQL = "Delete from OTHours where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "' And TranDate='" + Date_Value_Str + "' and TokenNo='" + Emp_DS.Rows[intRow]["ExistingCode"] + "'";
                                objdata.RptEmployeeMultipleDetails(SSQL);

                                if (OT_Hrs_Save != "0")
                                {
                                    SSQL = "Insert Into OTHours(Ccode,Lcode,EmpName,Dept,TokenNo,InTime,OutTime,OTHrs,TranDate,Status,SubSection) Values('" + SessionCcode + "',";
                                    SSQL = SSQL + " '" + SessionLcode + "','" + Emp_DS.Rows[intRow]["FirstName"] + "','" + Emp_DS.Rows[intRow]["DeptName"] + "','" + Emp_DS.Rows[intRow]["ExistingCode"] + "','" + INTime + "','" + OUTTime + "',";
                                    SSQL = SSQL + " '" + OT_Hrs_Save + "','" + Date_Value_Str + "','" + status + "','" + Emp_DS.Rows[intRow]["SubSection_Name"].ToString() + "')";
                                    objdata.RptEmployeeMultipleDetails(SSQL);
                                }
                            }

                        }
                        else
                        {
                            if (OT_Hrs_Save != "0")
                            {
                                SSQL = "Insert Into OTHours(Ccode,Lcode,EmpName,Dept,TokenNo,InTime,OutTime,OTHrs,TranDate,Status,SubSection) Values('" + SessionCcode + "',";
                                SSQL = SSQL + " '" + SessionLcode + "','" + Emp_DS.Rows[intRow]["FirstName"] + "','" + Emp_DS.Rows[intRow]["DeptName"] + "','" + Emp_DS.Rows[intRow]["ExistingCode"] + "','" + INTime + "','" + OUTTime + "',";
                                SSQL = SSQL + " '" + OT_Hrs_Save + "','" + Date_Value_Str + "','0','" + Emp_DS.Rows[intRow]["SubSection_Name"].ToString() + "')";
                                objdata.RptEmployeeMultipleDetails(SSQL);
                            }
                        }
                    }
                    SSQL = "Insert Into LogTime_Days(CompCode,LocCode,MachineID,ExistingCode,FirstName,LastName,DeptName,";
                    SSQL = SSQL + "Designation,DOJ,Wages,Present,Wh_Check,Wh_Count,Wh_Present_Count,Shift,Total_Hrs,Attn_Date_Str,Attn_Date,";
                    SSQL = SSQL + "TimeIN,TimeOUT,Total_Hrs1,TypeName,Present_Absent,Division,Multi_IN,Multi_OUT,OT_Hrs,LateIN,EarlyOUT)";
                    SSQL = SSQL + " Values('" + SessionCcode + "','" + SessionLcode + "','" + Get_Machine_ID + "','" + Emp_DS.Rows[intRow]["ExistingCode"] + "',";
                    SSQL = SSQL + "'" + Emp_DS.Rows[intRow]["FirstName"] + "','" + Emp_DS.Rows[intRow]["LastName"] + "',";
                    SSQL = SSQL + "'" + Emp_DS.Rows[intRow]["DeptName"] + "','" + Emp_DS.Rows[intRow]["Designation"] + "',";
                    SSQL = SSQL + "'" + Emp_DS.Rows[intRow]["DOJ"] + "','" + Emp_DS.Rows[intRow]["Wages"] + "','" + Present_Count + "','" + Check_Week_Off_DOJ + "',";
                    SSQL = SSQL + "'" + Month_WH_Count + "','" + Present_WH_Count + "','" + Employee_Shift_Name_DB + "','" + time_Check_dbl + "','" + Date_Value_Str + "','" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + "',";
                    SSQL = SSQL + "'" + INTime + "','" + OUTTime + "','" + Emp_Total_Work_Time_1 + "','" + ShiftType + "','" + Pre_Abs + "','" + Emp_DS.Rows[intRow]["Division"].ToString() + "','" + Multi_IN_Store + "','" + Multi_OUT_Store + "','" + OT_Hrs_Save + "','" + LateIN + "','" + EarlyOUT + "')";
                    objdata.RptEmployeeMultipleDetails(SSQL);


                    //Log_ImproperDays
                    if (ShiftType.ToUpper().ToString() == "Improper".ToUpper().ToString())
                    {
                        SSQL = "Select * from Log_ImproperDays where MachineID='" + Get_Machine_ID + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Attn_Date_Str='" + Date_Value_Str + "'";
                        mDataSet = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (mDataSet.Rows.Count != 0)
                        {
                            SSQL = "Delete from Log_ImproperDays where MachineID='" + Get_Machine_ID + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Attn_Date_Str='" + Date_Value_Str + "'";
                            objdata.RptEmployeeMultipleDetails(SSQL);
                        }
                        SSQL = "Insert Into Log_ImproperDays(CompCode,LocCode,MachineID,ExistingCode,Attn_Date_Str,TimeIN,TimeOUT,Total_Hrs1,TypeName,Total_Hrs) Values('" + SessionCcode + "','" + SessionLcode + "',";
                        SSQL = SSQL + "'" + Get_Machine_ID + "','" + Emp_DS.Rows[intRow]["ExistingCode"] + "','" + Date_Value_Str + "','" + INTime + "','" + OUTTime + "','" + Emp_Total_Work_Time_1 + "',";
                        SSQL = SSQL + "'" + ShiftType + "','" + time_Check_dbl + "')";
                        objdata.RptEmployeeMultipleDetails(SSQL);
                    }


                    Present_Count = 0;
                    Check_Week_Off_DOJ = false;
                    Month_WH_Count = 0;
                    Present_WH_Count = 0;
                    Employee_Shift_Name_DB = "No Shift";
                    //'Employee_Shift_Name_DB
                    //'Final_Count = Present_Count
                    //'Month_WH_Count
                    //'Present_WH_Count
                    //'time_Check_dbl
                }

                intI += 1;
                Total_Days_Count = 0;
                Final_Count = 0;
                Appsent_Count = 0;
                Present_Count = 0;
                //Month_WH_Count = 0;
                Present_WH_Count = 0;
                NFH_Days_Count = 0;
                NFH_Days_Present_Count = 0;
            }
        }

    }

    public void Get_Working_Days_Save_DB_Pending_Employee_OLD(string Get_Machine_ID, string Get_Punching_Date1, string Get_Punching_Date2)
    {
        DateTime Date1 = Convert.ToDateTime(Get_Punching_Date1);
        DateTime Date2 = Convert.ToDateTime(Get_Punching_Date2);

        int daycount = (int)((Date2 - Date1).TotalDays);
        int daysAdded = daycount + 1;

        int intI;
        int intK;
        int intCol;
        string Fin_Year = "";
        string Months_Full_Str = "";
        string Date_Col_Str = "";
        int Month_Int = 1;
        string Spin_Machine_ID_Str = "";

        string[] Time_Minus_Value_Check;

        DataTable mLocalDS = new DataTable();

        DataTable mLocalDS1 = new DataTable();

        //Attn_Flex Col Add Var
        string[] Att_Date_Check;
        string Att_Already_Date_Check;
        string Att_Year_Check = "";
        int Month_Name_Change;
        string halfPresent = "0";
        int EPay_Total_Days_Get = 0;
        intCol = 4;
        Month_Name_Change = 1;


        EPay_Total_Days_Get = 1;

        intI = 2;
        intK = 1;

        bool ErrFlag = false;


        DataTable Emp_DS = new DataTable();

        SSQL = "Select * from Employee_Mst where CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "'";
        SSQL = SSQL + " And MachineID='" + Get_Machine_ID + "'";
        Emp_DS = objdata.RptEmployeeMultipleDetails(SSQL);

        if (Emp_DS.Rows.Count == 0)
        {
            SSQL = "Select * from Employee_Mst_New_Emp where CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "'";
            SSQL = SSQL + " And MachineID='" + Get_Machine_ID + "'";
            Emp_DS = objdata.RptEmployeeMultipleDetails(SSQL);

            if (Emp_DS.Rows.Count == 0)
            {
            }
        }

        if (Emp_DS.Rows.Count > 0)
        {
            ErrFlag = false;
        }
        else
        {
            ErrFlag = true;
        }
        if (!ErrFlag)
        {
            for (int intRow = 0; intRow < Emp_DS.Rows.Count; intRow++)
            {
                intK = 1;

                string Emp_Total_Work_Time_1 = "00:00";
                //Get Employee Week OF DAY
                DataTable DS_WH = new DataTable();
                string Emp_WH_Day;
                string DOJ_Date_Str;
                string MachineID1 = Emp_DS.Rows[intRow]["MachineID"].ToString();

                string Query = " Select * from Employee_Mst_New_Emp where MachineID='" + MachineID1 + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' ";
                DS_WH = objdata.RptEmployeeMultipleDetails(Query);
                if (DS_WH.Rows.Count != 0)
                {
                    Emp_WH_Day = DS_WH.Rows[0]["WeekOff"].ToString();
                    DOJ_Date_Str = DS_WH.Rows[0]["DOJ"].ToString();
                }
                else
                {
                    Emp_WH_Day = "";
                    DOJ_Date_Str = "";
                }

                int colIndex = intK;
                string DayofWeekName = "";
                decimal Weekoff_Count = 0;
                isPresent = false;
                bool isWHPresent = false;
                decimal Present_Count = 0;
                decimal Present_WH_Count = 0;
                int Appsent_Count = 0;
                decimal Final_Count = 0;
                decimal Total_Days_Count = 0;
                string Already_Date_Check;
                int Days_Insert_RowVal = 0;
                decimal FullNight_Shift_Count = 0;
                int NFH_Days_Count = 0;
                decimal NFH_Days_Present_Count = 0;
                Already_Date_Check = "";
                string Year_Check = "";
                string Time_IN_Str = "";
                string Time_Out_Str = "";
                int g = 1;

                double OT_Time;

                OT_Time = 0;

                string INTime = "";
                string Multi_IN_Store = "";
                string OUTTime = "";
                string Multi_OUT_Store = "";

                for (intCol = 0; (intCol <= (daysAdded - 1)); intCol++)
                {

                    Emp_Total_Work_Time_1 = "00:00";
                    string Machine_ID_Str = "";
                    string OT_Week_OFF_Machine_No;
                    string Date_Value_Str = "";
                    string Total_Time_get = "";
                    string Final_OT_Work_Time_1 = "";
                    //DataSet mLocalDS = new DataSet();

                    //DataTable mLocalDS = new DataTable();

                    decimal Month_WH_Count = 0;
                    int j = 0;
                    double time_Check_dbl = 0;
                    string Date_Value_Str1 = "";
                    string Employee_Shift_Name_DB = "No Shift";
                    isPresent = false;
                    isWHPresent = false;

                    //Shift Change Check Variable Declaration Start
                    DateTime InTime_Check = new DateTime();
                    DateTime InToTime_Check = new DateTime();
                    TimeSpan InTime_TimeSpan;
                    string From_Time_Str = "";
                    string To_Time_Str = "";
                    //DataSet DS_InTime = new DataSet();
                    DataTable DS_Time = new DataTable();
                    //DataSet DS_Time = new DataSet();
                    DataTable DS_InTime = new DataTable();
                    DateTime EmpdateIN_Change = new DateTime();
                    DataTable InsertData = new DataTable();
                    string Final_InTime = "";
                    string Final_OutTime = "";
                    string Final_Shift = "";

                    int K = 0;
                    bool Shift_Check_blb = false;
                    string Shift_Start_Time_Change;
                    string Shift_End_Time_Change;
                    string Employee_Time_Change = "";
                    DateTime ShiftdateStartIN_Change = new DateTime();
                    DateTime ShiftdateEndIN_Change = new DateTime();

                    //Shift Change Check Variable Declaration End
                    string Employee_Punch = "";
                    Spin_Machine_ID_Str = Emp_DS.Rows[intRow]["MachineID"].ToString();

                    if (Spin_Machine_ID_Str == "305140")
                    {
                        Spin_Machine_ID_Str = "305140";
                    }

                    Machine_ID_Str = UTF8Encryption(Emp_DS.Rows[intRow]["MachineID"].ToString());
                    //Machine_ID_Str = Emp_DS.Rows[intRow]["MachineID_Encrypt"].ToString();
                    OT_Week_OFF_Machine_No = Emp_DS.Rows[intRow]["MachineID"].ToString();
                    Date_Value_Str = Convert.ToDateTime(Get_Punching_Date1).AddDays(intCol).ToShortDateString();
                    Date_Value_Str1 = Convert.ToDateTime(Date_Value_Str).AddDays(1).ToShortDateString();
                    string Out_Punch_Date = Convert.ToDateTime(Get_Punching_Date1).AddDays(-1).ToShortDateString();
                    string Previous_Date = Convert.ToDateTime(Get_Punching_Date1).AddDays(-1).ToShortDateString();

                    Multi_IN_Store = "";
                    Multi_OUT_Store = "";

                    //TimeIN Get
                    SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";
                    mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                    //check with Previous Day Shift3
                    SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Previous_Date).ToString("yyyy/MM/dd") + " " + "22:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "01:00' Order by TimeIN ASC";
                    mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (mLocalDS.Rows.Count != 0)
                    {
                        SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "11:30' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "06:30' Order by TimeIN ASC";
                        mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                    }
                    else
                    {
                        SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";
                        mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                    }


                    //TimeOUT Get
                    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "10:00' Order by TimeOUT Asc";
                    mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (mLocalDS.Rows.Count == 0 && mLocalDS1.Rows.Count == 0)
                    {
                        //Here Out Punch Check
                        SSQL = OutPunch_Get(Machine_ID_Str, Date_Value_Str, Date_Value_Str1, Out_Punch_Date);
                        mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                    }

                    //Shift Change Check Start
                    //if (mLocalDS.Rows.Count != 0)
                    //{
                    //    InTime_Check = Convert.ToDateTime(mLocalDS.Rows[0]["TimeIN"].ToString());
                    //    InToTime_Check = InTime_Check.AddHours(2);

                    //    InTime_Check = Convert.ToDateTime(string.Format(Convert.ToString(InTime_Check), "HH:mm:ss"));
                    //    InToTime_Check = Convert.ToDateTime(string.Format(Convert.ToString(InToTime_Check), "HH:mm:ss"));

                    //    //Old Time check error for 24 format

                    //    string TimeIN = InTime_Check.ToString();
                    //    string[] TimeIN_Split = TimeIN.Split(' ');
                    //    string TimeIN1 = TimeIN_Split[1].ToString();
                    //    string[] final = TimeIN1.Split(':');
                    //    string Final_IN = "";
                    //    if (Convert.ToInt32(InTime_Check.Hour) >= 10)
                    //    {
                    //        if (Convert.ToInt32(InTime_Check.Minute) >= 10)
                    //        {
                    //            Final_IN = InTime_Check.Hour + ":" + InTime_Check.Minute;
                    //        }
                    //        else
                    //        {
                    //            Final_IN = InTime_Check.Hour + ":0" + InTime_Check.Minute;
                    //        }
                    //    }
                    //    else
                    //    {
                    //        if (Convert.ToInt32(InTime_Check.Minute) >= 10)
                    //        {
                    //            Final_IN = "0" + InTime_Check.Hour + ":" + InTime_Check.Minute;
                    //        }
                    //        else
                    //        {
                    //            Final_IN = "0" + InTime_Check.Hour + ":0" + InTime_Check.Minute;
                    //        }
                    //    }


                    //    string TimeOUT = InToTime_Check.ToString();
                    //    string[] TimeOUT_Split = TimeOUT.Split(' ');
                    //    string TimeOUT1 = TimeOUT_Split[1].ToString();
                    //    string[] final1 = TimeOUT1.Split(':');
                    //    string Final_IN1 = "";
                    //    if (Convert.ToInt32(InToTime_Check.Hour) >= 10)
                    //    {
                    //        if (Convert.ToInt32(InToTime_Check.Minute) >= 10)
                    //        {
                    //            Final_IN1 = InToTime_Check.Hour + ":" + InToTime_Check.Minute;
                    //        }
                    //        else
                    //        {
                    //            Final_IN1 = InToTime_Check.Hour + ":0" + InToTime_Check.Minute;
                    //        }
                    //    }
                    //    else
                    //    {
                    //        if (Convert.ToInt32(InToTime_Check.Minute) >= 10)
                    //        {
                    //            Final_IN1 = "0" + InToTime_Check.Hour + ":" + InToTime_Check.Minute;
                    //        }
                    //        else
                    //        {
                    //            Final_IN1 = "0" + InToTime_Check.Hour + ":0" + InToTime_Check.Minute;
                    //        }
                    //    }
                    //    string Final_IN_Date = InTime_Check.Date.ToString("dd/MM/yyyy");
                    //    string Final_IN_Date1 = InToTime_Check.Date.ToString("dd/MM/yyyy");
                    //    //Two Hours OutTime Check
                    //    //SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                    //    //        " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                    //    //DS_Time = objdata.RptEmployeeMultipleDetails(SSQL);
                    //    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                    //                " And TimeOUT >='" + Convert.ToDateTime(Final_IN_Date).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN + "' And TimeOUT <='" + Convert.ToDateTime(Final_IN_Date1).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                    //    DS_Time = objdata.RptEmployeeMultipleDetails(SSQL);
                    //    if (DS_Time.Rows.Count != 0)
                    //    {
                    //        //After Out In Time Check
                    //        DateTime OUT_Winth_InTime_Check = Convert.ToDateTime(DS_Time.Rows[0]["TimeOUT"].ToString());
                    //        if (Convert.ToInt32(OUT_Winth_InTime_Check.Hour) >= 10)
                    //        {
                    //            if (Convert.ToInt32(OUT_Winth_InTime_Check.Minute) >= 10)
                    //            {
                    //                Final_IN1 = OUT_Winth_InTime_Check.Hour + ":" + OUT_Winth_InTime_Check.Minute;
                    //            }
                    //            else
                    //            {
                    //                Final_IN1 = OUT_Winth_InTime_Check.Hour + ":0" + OUT_Winth_InTime_Check.Minute;
                    //            }
                    //        }
                    //        else
                    //        {
                    //            if (Convert.ToInt32(OUT_Winth_InTime_Check.Minute) >= 10)
                    //            {
                    //                Final_IN1 = "0" + OUT_Winth_InTime_Check.Hour + ":" + OUT_Winth_InTime_Check.Minute;
                    //            }
                    //            else
                    //            {
                    //                Final_IN1 = "0" + OUT_Winth_InTime_Check.Hour + ":0" + OUT_Winth_InTime_Check.Minute;
                    //            }
                    //        }
                    //        string After_Final_Out_Date1 = OUT_Winth_InTime_Check.Date.ToString("dd/MM/yyyy");

                    //        if (After_Final_Out_Date1 == Date_Value_Str1)
                    //        {
                    //            SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'" +
                    //                   " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                    //        }
                    //        else
                    //        {
                    //            SSQL = "Select TimeIN from LogTime_IN where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                    //            " And TimeIN >='" + Convert.ToDateTime(After_Final_Out_Date1).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                    //        }
                    //        //SSQL = "Select TimeIN from LogTime_IN where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                    //        //" And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                    //        DS_InTime = objdata.RptEmployeeMultipleDetails(SSQL);
                    //        if (DS_InTime.Rows.Count != 0)
                    //        {
                    //            //DataSet Shift_DS_Change = new DataSet();

                    //            DataTable Shift_DS_Change = new DataTable();

                    //            Final_InTime = DS_InTime.Rows[0]["TimeIN"].ToString();
                    //            //Check With IN Time Shift
                    //            SSQL = "Select * from Shift_Mst Where ShiftDesc like '%SHIFT%'";
                    //            SSQL = SSQL + " And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                    //            Shift_DS_Change = objdata.RptEmployeeMultipleDetails(SSQL);
                    //            Shift_Check_blb = false;
                    //            for (int k = 0; k < Shift_DS_Change.Rows.Count; k++)
                    //            {
                    //                Shift_Start_Time_Change = Date_Value_Str + " " + Shift_DS_Change.Rows[k]["StartIN"].ToString();
                    //                if (Shift_DS_Change.Rows[k]["EndIN_Days"].ToString() == "1")
                    //                {
                    //                    Shift_End_Time_Change = Date_Value_Str1 + " " + Shift_DS_Change.Rows[k]["EndIN"].ToString();
                    //                }
                    //                else
                    //                {
                    //                    Shift_End_Time_Change = Date_Value_Str + " " + Shift_DS_Change.Rows[k]["EndIN"].ToString();
                    //                }

                    //                ShiftdateStartIN_Change = System.Convert.ToDateTime(Shift_Start_Time_Change);
                    //                ShiftdateEndIN_Change = System.Convert.ToDateTime(Shift_End_Time_Change);

                    //                if (EmpdateIN_Change >= ShiftdateStartIN_Change && EmpdateIN_Change <= ShiftdateEndIN_Change)
                    //                {
                    //                    Final_Shift = Shift_DS_Change.Rows[k]["ShiftDesc"].ToString();
                    //                    Shift_Check_blb = true;
                    //                    break;
                    //                }
                    //                ShiftdateStartIN_Change = System.Convert.ToDateTime(Shift_Start_Time_Change);
                    //                ShiftdateEndIN_Change = System.Convert.ToDateTime(Shift_End_Time_Change);
                    //                EmpdateIN_Change = System.Convert.ToDateTime(Final_InTime);
                    //                if (EmpdateIN_Change >= ShiftdateStartIN_Change && EmpdateIN_Change <= ShiftdateEndIN_Change)
                    //                {
                    //                    Final_Shift = Shift_DS_Change.Rows[k]["ShiftDesc"].ToString();
                    //                    Shift_Check_blb = true;
                    //                    break;
                    //                }
                    //            }
                    //            if (Shift_Check_blb == true)
                    //            {

                    //                //IN Time Query Update
                    //                string Querys = "";
                    //                Querys = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'" +
                    //                " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                    //                mLocalDS = objdata.RptEmployeeMultipleDetails(Querys);

                    //                if (Final_Shift.ToUpper() == "SHIFT2")
                    //                {
                    //                    Querys = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                    //                    " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "13:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "03:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                    //                }
                    //                else
                    //                {
                    //                    Querys = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                    //                            " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "17:40' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";

                    //                }
                    //                mLocalDS1 = objdata.RptEmployeeMultipleDetails(Querys);
                    //            }
                    //            else
                    //            {
                    //                //Get Employee In Time
                    //                SSQL = "Select TimeIN from LogTime_IN where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                    //                " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                    //                mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                    //                //TimeOUT Get
                    //                SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                    //                       " And TimeOUT >'" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                    //                mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                    //            }
                    //        }
                    //        else
                    //        {
                    //            //Get Employee In Time
                    //            SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'" +
                    //                   " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                    //            mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                    //            //TimeOUT Get
                    //            //SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                    //            //      " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                    //            SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                    //            " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";

                    //            mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);

                    //        }
                    //    }
                    //    else
                    //    {
                    //        //Get Employee In Time
                    //        SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'" +
                    //               " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                    //        mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                    //        //TimeOUT Get
                    //        SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                    //              " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                    //        mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                    //    }
                    //}
                    //Shift Change Check End 


                    if (mLocalDS.Rows.Count <= 0)
                    {
                        Time_IN_Str = "";
                        INTime = "";
                    }
                    else
                    {
                        DateTime datetime1 = Convert.ToDateTime(mLocalDS.Rows[0][0].ToString());
                        INTime = datetime1.ToString("hh:mm tt");
                        for (int IN_M = 0; IN_M < mLocalDS.Rows.Count; IN_M++)
                        {
                            DateTime datetime_INM = Convert.ToDateTime(mLocalDS.Rows[IN_M][0].ToString());
                            if (IN_M == 0)
                            {
                                Multi_IN_Store = datetime_INM.ToString("hh:mm tt");
                            }
                            else
                            {
                                Multi_IN_Store = Multi_IN_Store + "," + datetime_INM.ToString("hh:mm tt");
                            }
                        }
                        //INTime = string.Format("{0:hh:mm tt}", mLocalDS.Rows[0][0].ToString());
                    }

                    if (mLocalDS1.Rows.Count <= 0)
                    {
                        Time_Out_Str = "";
                        OUTTime = "";
                    }
                    else
                    {
                        DateTime datetime = Convert.ToDateTime(mLocalDS1.Rows[mLocalDS1.Rows.Count - 1][0].ToString());
                        OUTTime = datetime.ToString("hh:mm tt");
                        for (int IN_O = 0; IN_O < mLocalDS1.Rows.Count; IN_O++)
                        {
                            DateTime datetime_INO = Convert.ToDateTime(mLocalDS1.Rows[IN_O][0].ToString());
                            if (IN_O == 0)
                            {
                                Multi_OUT_Store = datetime_INO.ToString("hh:mm tt");
                            }
                            else
                            {
                                Multi_OUT_Store = Multi_IN_Store + "," + datetime_INO.ToString("hh:mm tt");
                            }
                        }
                        //OUTTime = string.Format(Convert.ToString(datetime), "HH:mm:ss tt");
                        //OUTTime = string.Format("{0:hh:mm tt}", mLocalDS1.Rows[0][0].ToString());

                    }


                    if (mLocalDS.Rows.Count == 0)
                    {
                        Employee_Punch = "";
                    }
                    else
                    {
                        Employee_Punch = mLocalDS.Rows[0][0].ToString();
                    }
                    if (mLocalDS.Rows.Count > 1)
                    {
                        for (int tin = 0; tin < mLocalDS.Rows.Count; tin++)
                        {
                            Time_IN_Str = mLocalDS.Rows[tin][0].ToString();
                            if (mLocalDS1.Rows.Count > tin)
                            {
                                Time_Out_Str = mLocalDS1.Rows[tin][0].ToString();
                            }
                            else if (mLocalDS1.Rows.Count > mLocalDS.Rows.Count)
                            {
                                Time_Out_Str = mLocalDS1.Rows[mLocalDS1.Rows.Count - 1][0].ToString();
                            }
                            else
                            {
                                Time_Out_Str = "";
                            }
                            TimeSpan ts4 = new TimeSpan();
                            ts4 = Convert.ToDateTime(string.Format("{0:hh\\:mm}", Emp_Total_Work_Time_1)).TimeOfDay;
                            if (mLocalDS.Rows.Count <= 0)
                            {
                                Time_IN_Str = "";
                            }
                            else
                            {
                                Time_IN_Str = mLocalDS.Rows[tin][0].ToString();
                            }
                            if (Time_IN_Str == "" || Time_Out_Str == "")
                            {
                                time_Check_dbl = time_Check_dbl;
                            }
                            else
                            {

                                DateTime date1 = System.Convert.ToDateTime(Time_IN_Str);
                                DateTime date2 = System.Convert.ToDateTime(Time_Out_Str);
                                TimeSpan ts = new TimeSpan();
                                ts = date2.Subtract(date1);

                                //& ":" & Trim(ts.Minutes)
                                Total_Time_get = (ts.Hours).ToString();
                                ts4 = ts4.Add(ts);
                                Total_Time_get = ts4.Hours.ToString();
                                //OT Time Get
                                Emp_Total_Work_Time_1 = (ts4.Hours) + ":" + (ts4.Minutes);
                                Emp_Total_Work_Time_1 = (ts4.Hours) + ":" + (ts4.Minutes);

                                if (Left_Val(ts4.Minutes.ToString(), 1) == "-" || Left_Val(ts4.Hours.ToString(), 1) == "-" || Emp_Total_Work_Time_1 == "0:-1")
                                {
                                    Emp_Total_Work_Time_1 = "00:00";

                                }
                                if (Left_Val(Total_Time_get, 1) == "-")
                                {
                                    date2 = System.Convert.ToDateTime(Time_Out_Str).AddDays(1);
                                    ts = date2.Subtract(date1);
                                    ts = date2.Subtract(date1);
                                    Total_Time_get = (ts.Hours).ToString();
                                    time_Check_dbl = double.Parse(Total_Time_get);
                                    Emp_Total_Work_Time_1 = (ts.Hours) + ":" + (ts.Minutes).ToString();
                                    Time_Minus_Value_Check = Emp_Total_Work_Time_1.Split(':');

                                    if (Left_Val(Time_Minus_Value_Check[0], 1) == "-" || Left_Val(Time_Minus_Value_Check[1], 1) == "-")
                                    {
                                        Emp_Total_Work_Time_1 = "00:00";
                                    }
                                    if (Left_Val(Emp_Total_Work_Time_1, 1) == "0:" || Emp_Total_Work_Time_1 == "0:1" || Emp_Total_Work_Time_1 == "0:-3")
                                    {
                                        Emp_Total_Work_Time_1 = "00:00";
                                    }

                                }
                                else
                                {
                                    //time_Check_dbl = time_Check_dbl + double.Parse(Total_Time_get);
                                    time_Check_dbl = double.Parse(Total_Time_get);
                                }
                            }

                            //break;

                        }//For End
                    }
                    else
                    {
                        TimeSpan ts4 = new TimeSpan();
                        ts4 = Convert.ToDateTime(string.Format("{0:hh\\:mm}", Emp_Total_Work_Time_1)).TimeOfDay;

                        if (mLocalDS.Rows.Count <= 0)
                        {
                            Time_IN_Str = "";
                        }
                        else
                        {
                            Time_IN_Str = mLocalDS.Rows[0][0].ToString();
                        }
                        for (int tout = 0; tout < mLocalDS1.Rows.Count; tout++)
                        {
                            if (mLocalDS1.Rows.Count <= 0)
                            {
                                Time_Out_Str = "";
                            }
                            else
                            {
                                Time_Out_Str = mLocalDS1.Rows[0][0].ToString();
                            }

                            //break;

                        }
                        //Emp_Total_Work_Time
                        if (Time_IN_Str == "" || Time_Out_Str == "")
                        {
                            time_Check_dbl = 0;
                        }
                        else
                        {
                            DateTime date1 = System.Convert.ToDateTime(Time_IN_Str);
                            DateTime date2 = System.Convert.ToDateTime(Time_Out_Str);
                            TimeSpan ts = new TimeSpan();
                            ts = date2.Subtract(date1);
                            ts = date2.Subtract(date1);
                            Total_Time_get = (ts.Hours).ToString();
                            ts4 = ts4.Add(ts);
                            //OT Time Get
                            Emp_Total_Work_Time_1 = (ts4.Hours) + ":" + (ts4.Minutes);
                            Time_Minus_Value_Check = Emp_Total_Work_Time_1.Split(':');

                            if (Left_Val(Time_Minus_Value_Check[0], 1) == "-" || Left_Val(Time_Minus_Value_Check[1], 1) == "-")
                            {
                                Emp_Total_Work_Time_1 = "00:00";
                            }
                            if (Left_Val(Emp_Total_Work_Time_1, 1) == "0:" || Emp_Total_Work_Time_1 == "0:-1" || Emp_Total_Work_Time_1 == "0:-3")
                            {
                                Emp_Total_Work_Time_1 = "00:00";
                            }
                            if (Left_Val(Total_Time_get, 1) == "-")
                            {

                                date2 = System.Convert.ToDateTime(Time_Out_Str).AddDays(1);
                                ts = date2.Subtract(date1);
                                ts = date2.Subtract(date1);
                                Total_Time_get = ts.Hours.ToString();
                                time_Check_dbl = double.Parse(Total_Time_get);
                                Emp_Total_Work_Time_1 = (ts.Hours) + ":" + (ts.Minutes);
                                Time_Minus_Value_Check = Emp_Total_Work_Time_1.Split(':');
                                if (Left_Val(Time_Minus_Value_Check[0], 1) == "-" || Left_Val(Time_Minus_Value_Check[1], 1) == "-")
                                {
                                    Emp_Total_Work_Time_1 = "00:00";

                                    time_Check_dbl = 0;
                                }
                                if (Left_Val(Emp_Total_Work_Time_1, 1) == "0:" || Emp_Total_Work_Time_1 == "0:-1" || Emp_Total_Work_Time_1 == "0:-3")
                                {
                                    Emp_Total_Work_Time_1 = "00:00";

                                    time_Check_dbl = 0;
                                }
                            }
                            else
                            {
                                time_Check_dbl = double.Parse(Total_Time_get);
                            }
                        }
                    }
                    //Emp_Total_Work_Time

                    //Emp_Total_Work_Time
                    string Emp_Total_Work_Time = "";
                    string Final_OT_Work_Time = "00:00";
                    string Final_OT_Work_Time_Val = "00:00";
                    Emp_Total_Work_Time = Emp_Total_Work_Time_1;
                    //Find Week OFF
                    string Employee_Week_Name = "";
                    string Assign_Week_Name = "";
                    //mLocalDS = Nothing
                    Employee_Week_Name = Convert.ToDateTime(Date_Value_Str).DayOfWeek.ToString();
                    SSQL = "Select WeekOff from Shiftrrecording where MachineNo='" + OT_Week_OFF_Machine_No + "'";
                    mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (mLocalDS.Rows.Count <= 0)
                    {
                        Assign_Week_Name = "";
                    }
                    else
                    {
                        //Assign_Week_Name = mLocalDS.Tables(0).Rows(0)(0)
                        Assign_Week_Name = "";
                    }

                    //NFH Days Check Start
                    bool NFH_Day_Check = false;
                    DateTime NFH_Date = new DateTime();
                    DateTime DOJ_Date_Format = new DateTime();
                    String qry_nfh = "Select NFHDate from NFH_Mst where NFHDate=convert(varchar,'" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + "',103)";
                    mLocalDS = objdata.RptEmployeeMultipleDetails(qry_nfh);
                    //If mLocalDS.Tables(0).Rows.Count > 0 Then
                    //    'Date OF Joining Check Start
                    //    If DOJ_Date_Str <> "" Then
                    //        NFH_Date = mLocalDS.Tables(0).Rows(0)("NFHDate")
                    //        DOJ_Date_Format = DOJ_Date_Str
                    //        If DOJ_Date_Format.Date < NFH_Date.Date Then
                    //            'isPresent = True
                    //            NFH_Day_Check = True
                    //            NFH_Days_Count = NFH_Days_Count + 1
                    //        Else
                    //            'Skip
                    //       End If
                    //    Else
                    //        'isPresent = True
                    //        NFH_Day_Check = True
                    //        NFH_Days_Count = NFH_Days_Count + 1
                    //    End If
                    //    'Date OF Joining Check End
                    //End If
                    //NFH Days Check End

                    if (Employee_Week_Name.ToUpper() == Assign_Week_Name.ToUpper())
                    {
                        //Skip
                    }
                    else
                    {
                        //Get Employee Work Time
                        Double Calculate_Attd_Work_Time = 0;
                        Double Calculate_Attd_Work_Time_half = 0;
                        Calculate_Attd_Work_Time_half = 5.0;
                        Calculate_Attd_Work_Time = 7.20;

                        string Wages_Name_Check = "";
                        DataTable MDS_DS = new DataTable();
                        SSQL = "Select * from Employee_MST where MachineID='" + OT_Week_OFF_Machine_No + "' and CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        MDS_DS = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (MDS_DS.Rows.Count != 0)
                        {
                            Wages_Name_Check = MDS_DS.Rows[0]["Wages"].ToString();
                        }
                        //if (((Wages_Name_Check).ToUpper() == ("STAFF")) || ((Wages_Name_Check).ToUpper() == ("Watch & Ward").ToUpper()) || ((Wages_Name_Check).ToUpper() == ("Manager").ToUpper()))
                        //{
                        //    Calculate_Attd_Work_Time = 8;
                        //}
                        //else
                        //{
                        //    Calculate_Attd_Work_Time = 8;
                        //}

                        string Employee_Work_Time = "0.0";
                        string[] Timing_Spilit = Emp_Total_Work_Time_1.Split(':');
                        Employee_Work_Time = Timing_Spilit[0].ToString() + "." + Timing_Spilit[1].ToString();
                        halfPresent = "0"; //Half Days Calculate Start
                        //if (time_Check_dbl >= Calculate_Attd_Work_Time_half && time_Check_dbl < Calculate_Attd_Work_Time)
                        if (Convert.ToDouble(Employee_Work_Time) >= Calculate_Attd_Work_Time_half && Convert.ToDouble(Employee_Work_Time) < Calculate_Attd_Work_Time)
                        {
                            isPresent = true;
                            halfPresent = "1";
                        }
                        //Half Days Calculate End
                        //if (time_Check_dbl >= Calculate_Attd_Work_Time)
                        if (Convert.ToDouble(Employee_Work_Time) >= Calculate_Attd_Work_Time)
                        {
                            isPresent = true;
                            halfPresent = "0";
                        }
                    }

                    //Shift Check Code Start
                    DataTable Shift_Ds = new DataTable();
                    string Start_IN = "";
                    string End_In = "";
                    string Shift_Name_Store = "";
                    bool Shift_Check_blb_Check = false;

                    DateTime ShiftdateStartIN_Check = new DateTime();
                    DateTime ShiftdateEndIN_Check = new DateTime();
                    DateTime EmpdateIN_Check = new DateTime();
                    //if( isPresent == true)
                    //{
                    //    Shift_Check_blb_Check = false;
                    //    if((Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("STAFF")) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper()== ("Watch & Ward")))
                    //    {
                    //        Employee_Shift_Name_DB = "GENERAL";
                    //    }
                    //    else
                    //    {

                    //        //Shift Master Check Code Start
                    //        SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ShiftDesc <> 'GENERAL' Order by ShiftDesc Asc";
                    //        Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                    //        if(Shift_Ds.Rows.Count != 0 )
                    //        {
                    //            SSQL = "Select * from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ShiftDesc like '%SHIFT%'";
                    //            Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                    //            Shift_Check_blb = false;
                    //            for(K = 0;K < Shift_Ds.Rows.Count;K++)
                    //            {
                    //                Start_IN = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["StartIN"].ToString();
                    //                End_In = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["EndIN"].ToString();

                    //                ShiftdateStartIN_Check = Convert.ToDateTime(Start_IN);
                    //                ShiftdateEndIN_Check = Convert.ToDateTime(End_In);
                    //                EmpdateIN_Check = Convert.ToDateTime(Employee_Punch);
                    //                if(EmpdateIN_Check >= ShiftdateStartIN_Check && EmpdateIN_Check <= ShiftdateEndIN_Check)
                    //                {
                    //                    Employee_Shift_Name_DB = Shift_Ds.Rows[K]["ShiftDesc"].ToString();
                    //                    Shift_Check_blb_Check = true ;
                    //                    break;
                    //                }
                    //            }
                    //            if(Shift_Check_blb_Check == false)
                    //            {
                    //                Employee_Shift_Name_DB = "No Shift";
                    //            }
                    //        }
                    //        else
                    //        {
                    //            Employee_Shift_Name_DB = "No Shift";
                    //        }
                    //        //Shift Master Check Code End

                    //    }
                    //}
                    //else
                    //{
                    //    Shift_Name_Store = "No Shift";
                    //}



                    if (Time_IN_Str != "")
                    {
                        Shift_Check_blb_Check = false;
                        //if ((Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("STAFF")) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Watch & Ward").ToUpper()) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Manager").ToUpper()))
                        //{
                        //    Employee_Shift_Name_DB = "GENERAL";
                        //}
                        //else
                        //{

                        //Shift Master Check Code Start
                        //SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ShiftDesc <> 'GENERAL' Order by ShiftDesc Asc";
                        SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        if ((Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("STAFF")) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Watch & Ward").ToUpper()) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Manager").ToUpper()))
                        {
                            SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                        }
                        else
                        {
                            SSQL = SSQL + " And ShiftDesc <> 'GENERAL'";
                        }
                        SSQL = SSQL + " Order by ShiftDesc Asc";
                        Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (Shift_Ds.Rows.Count != 0)
                        {
                            SSQL = "Select * from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'"; //And ShiftDesc like '%SHIFT%'";
                            if ((Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("STAFF")) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Watch & Ward").ToUpper()) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Manager").ToUpper()))
                            {
                                SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                            }
                            else
                            {
                                //SSQL = SSQL + " And ShiftDesc like '%SHIFT%'";
                            }
                            Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                            Shift_Check_blb = false;
                            for (K = 0; K < Shift_Ds.Rows.Count; K++)
                            {
                                Start_IN = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["StartIN"].ToString();
                                End_In = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["EndIN"].ToString();

                                ShiftdateStartIN_Check = Convert.ToDateTime(Start_IN);
                                ShiftdateEndIN_Check = Convert.ToDateTime(End_In);
                                EmpdateIN_Check = Convert.ToDateTime(Employee_Punch);
                                if (EmpdateIN_Check >= ShiftdateStartIN_Check && EmpdateIN_Check <= ShiftdateEndIN_Check)
                                {
                                    Employee_Shift_Name_DB = Shift_Ds.Rows[K]["ShiftDesc"].ToString();
                                    Shift_Check_blb_Check = true;
                                    break;
                                }
                            }
                            if (Shift_Check_blb_Check == false)
                            {
                                Employee_Shift_Name_DB = "No Shift";
                            }
                        }
                        else
                        {
                            Employee_Shift_Name_DB = "No Shift";
                        }
                        //Shift Master Check Code End

                        //}
                    }
                    else
                    {
                        Shift_Name_Store = "No Shift";
                        Employee_Shift_Name_DB = "No Shift";
                    }

                    //Shift Check Code End



                    string ShiftType = "";
                    string Pre_Abs = "";
                    if (isPresent == true)
                    {

                        if (Employee_Shift_Name_DB != "No Shift")
                        {
                            ShiftType = "Proper";

                            if (halfPresent == "1")
                            {
                                Pre_Abs = "Half Day";
                            }
                            else
                            {
                                Pre_Abs = "Present";
                            }

                        }
                        else
                        {
                            ShiftType = "Mismatch";

                            if (halfPresent == "1")
                            {
                                Pre_Abs = "Half Day";
                            }
                            else
                            {
                                Pre_Abs = "Present";
                            }

                        }

                    }
                    else
                    {

                        if (INTime == "" && OUTTime == "")
                        {
                            ShiftType = "Leave";
                            Employee_Shift_Name_DB = "Leave";
                            Pre_Abs = "Leave";

                        }
                        else if (INTime == "")
                        {
                            if (OUTTime != "")
                            {
                                ShiftType = "Improper";
                            }
                            Pre_Abs = "Absent";

                        }
                        else if (OUTTime == "")
                        {
                            if (INTime != "")
                            {
                                ShiftType = "Improper";
                            }
                            Pre_Abs = "Absent";

                        }
                        else if (INTime != "" && OUTTime != "")
                        {
                            ShiftType = "Absent";
                            Pre_Abs = "Absent";

                        }
                    }





                    //Week OF Day Check
                    bool Check_Week_Off_DOJ = false;
                    string Attn_Date_Day = DateTime.Parse(Date_Value_Str).DayOfWeek.ToString();
                    if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())
                    {

                        //'Check DOJ Date to Report Date
                        DateTime Week_Off_Date;
                        DateTime WH_DOJ_Date_Format;

                        if (((Emp_DS.Rows[intRow]["Wages"].ToString().Trim().ToUpper()) == ("STAFF").ToUpper()) || ((Emp_DS.Rows[intRow]["Wages"].ToString().Trim().ToUpper()) == ("Watch & Ward").ToUpper()))
                        {
                            if (DOJ_Date_Str == "")
                            {
                                Week_Off_Date = Convert.ToDateTime(Date_Value_Str); //Report Date
                                WH_DOJ_Date_Format = Convert.ToDateTime(DOJ_Date_Str);
                                if (WH_DOJ_Date_Format <= Week_Off_Date)
                                {
                                    Check_Week_Off_DOJ = true;
                                }
                                else
                                {
                                    Check_Week_Off_DOJ = false;
                                }
                            }
                            else
                            {
                                Check_Week_Off_DOJ = true;
                            }
                        }
                        else
                        {
                            Check_Week_Off_DOJ = true;
                        }

                        Month_WH_Count = Month_WH_Count + 1;
                        if (isPresent == true)
                        {
                            if (NFH_Day_Check == false)
                            {
                                if (halfPresent == "1")
                                {
                                    Present_WH_Count = Convert.ToDecimal(Convert.ToDouble(Present_WH_Count) + (0.5));
                                }
                                else if (halfPresent == "0")
                                {
                                    Present_WH_Count = Present_WH_Count + 1;
                                }
                            }
                        }

                    }

                    if (isPresent == true)
                    {
                        if (halfPresent == "1")
                        {
                            Present_Count = Convert.ToDecimal(Convert.ToDouble(Present_Count) + (0.5));
                        }
                        else if (halfPresent == "0")
                        {
                            Present_Count = Present_Count + 1;
                        }
                    }
                    else
                    {
                        Appsent_Count = Appsent_Count + 1;
                    }
                    //'colIndex += shiftCount
                    //intK += 1

                    //OT Hrs Checking
                    string OT_Hrs_Save = "0";
                    string HRS_Eligible_Checking = "0";
                    if (isPresent == true)
                    {
                        if (halfPresent == "1")
                        {
                            HRS_Eligible_Checking = (Convert.ToDecimal(time_Check_dbl) - Convert.ToDecimal(4)).ToString();
                            if (Convert.ToDecimal(HRS_Eligible_Checking) >= 2)
                            {
                                OT_Hrs_Save = HRS_Eligible_Checking.ToString();
                            }
                        }
                        else if (halfPresent == "0")
                        {
                            if (time_Check_dbl >= 10)
                            {
                                HRS_Eligible_Checking = (Convert.ToDecimal(time_Check_dbl) - Convert.ToDecimal(8)).ToString();
                                OT_Hrs_Save = HRS_Eligible_Checking;
                            }
                        }
                    }
                    else
                    {
                        if (time_Check_dbl >= 2)
                        {
                            OT_Hrs_Save = time_Check_dbl.ToString();
                        }
                    }

                    DataTable mDataSet = new DataTable();
                    //Update Employee Worked_Days
                    SSQL = "Select * from LogTime_Days where MachineID='" + Get_Machine_ID + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Attn_Date_Str='" + Date_Value_Str + "'";
                    mDataSet = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (mDataSet.Rows.Count != 0)
                    {
                        SSQL = "Delete from LogTime_Days where MachineID='" + Get_Machine_ID + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Attn_Date_Str='" + Date_Value_Str + "'";
                        objdata.RptEmployeeMultipleDetails(SSQL);
                    }
                    SSQL = "Insert Into LogTime_Days(CompCode,LocCode,MachineID,ExistingCode,FirstName,LastName,DeptName,";
                    SSQL = SSQL + "Designation,DOJ,Wages,Present,Wh_Check,Wh_Count,Wh_Present_Count,Shift,Total_Hrs,Attn_Date_Str,Attn_Date,";
                    SSQL = SSQL + "TimeIN,TimeOUT,Total_Hrs1,TypeName,Present_Absent,Division,Multi_IN,Multi_OUT,OT_Hrs)";
                    SSQL = SSQL + " Values('" + SessionCcode + "','" + SessionLcode + "','" + Get_Machine_ID + "','" + Emp_DS.Rows[intRow]["ExistingCode"] + "',";
                    SSQL = SSQL + "'" + Emp_DS.Rows[intRow]["FirstName"] + "','" + Emp_DS.Rows[intRow]["LastName"] + "',";
                    SSQL = SSQL + "'" + Emp_DS.Rows[intRow]["DeptName"] + "','" + Emp_DS.Rows[intRow]["Designation"] + "',";
                    SSQL = SSQL + "'" + Emp_DS.Rows[intRow]["DOJ"] + "','" + Emp_DS.Rows[intRow]["Wages"] + "','" + Present_Count + "','" + Check_Week_Off_DOJ + "',";
                    SSQL = SSQL + "'" + Month_WH_Count + "','" + Present_WH_Count + "','" + Employee_Shift_Name_DB + "','" + time_Check_dbl + "','" + Date_Value_Str + "','" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + "',";
                    SSQL = SSQL + "'" + INTime + "','" + OUTTime + "','" + Emp_Total_Work_Time_1 + "','" + ShiftType + "','" + Pre_Abs + "','" + Emp_DS.Rows[intRow]["Division"].ToString() + "','" + Multi_IN_Store + "','" + Multi_OUT_Store + "','" + OT_Hrs_Save + "')";
                    objdata.RptEmployeeMultipleDetails(SSQL);


                    //Log_ImproperDays
                    if (ShiftType.ToUpper().ToString() == "Improper".ToUpper().ToString())
                    {
                        SSQL = "Select * from Log_ImproperDays where MachineID='" + Get_Machine_ID + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Attn_Date_Str='" + Date_Value_Str + "'";
                        mDataSet = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (mDataSet.Rows.Count != 0)
                        {
                            SSQL = "Delete from Log_ImproperDays where MachineID='" + Get_Machine_ID + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Attn_Date_Str='" + Date_Value_Str + "'";
                            objdata.RptEmployeeMultipleDetails(SSQL);
                        }
                        SSQL = "Insert Into Log_ImproperDays(CompCode,LocCode,MachineID,ExistingCode,Attn_Date_Str,TimeIN,TimeOUT,Total_Hrs1,TypeName,Total_Hrs) Values('" + SessionCcode + "','" + SessionLcode + "',";
                        SSQL = SSQL + "'" + Get_Machine_ID + "','" + Emp_DS.Rows[intRow]["ExistingCode"] + "','" + Date_Value_Str + "','" + INTime + "','" + OUTTime + "','" + Emp_Total_Work_Time_1 + "',";
                        SSQL = SSQL + "'" + ShiftType + "','" + time_Check_dbl + "')";
                        objdata.RptEmployeeMultipleDetails(SSQL);
                    }

                    Present_Count = 0;
                    Check_Week_Off_DOJ = false;
                    Month_WH_Count = 0;
                    Present_WH_Count = 0;
                    Employee_Shift_Name_DB = "No Shift";
                    //'Employee_Shift_Name_DB
                    //'Final_Count = Present_Count
                    //'Month_WH_Count
                    //'Present_WH_Count
                    //'time_Check_dbl
                }

                intI += 1;
                Total_Days_Count = 0;
                Final_Count = 0;
                Appsent_Count = 0;
                Present_Count = 0;
                //Month_WH_Count = 0;
                Present_WH_Count = 0;
                NFH_Days_Count = 0;
                NFH_Days_Present_Count = 0;
            }
        }

    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        string SS = "";
        DataTable DT = new DataTable();

        SS = "Select Distinct MachineID from Employee_Mst_New_Emp";
        DT = objdata.RptEmployeeMultipleDetails(SS);

        for (int i = 0; i < DT.Rows.Count; i++)
        {
            SS = "Update Employee_Mst_New_Emp set MachineID_Encrypt_New='" + UTF8Encryption(DT.Rows[i]["MachineID"].ToString()) + "'";
            SS = SS + " where MachineID='" + DT.Rows[i]["MachineID"].ToString() + "'";
            objdata.RptEmployeeMultipleDetails(SS);
        }

        SS = "Select Distinct MachineID from Employee_Mst";
        DT = objdata.RptEmployeeMultipleDetails(SS);

        for (int i = 0; i < DT.Rows.Count; i++)
        {
            SS = "Update Employee_Mst set MachineID_Encrypt_New='" + UTF8Encryption(DT.Rows[i]["MachineID"].ToString()) + "'";
            SS = SS + " where MachineID='" + DT.Rows[i]["MachineID"].ToString() + "'";
            objdata.RptEmployeeMultipleDetails(SS);
        }

        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Convertion Completed...');", true);

        //string machineid = "";
        //machineid = UTF8Encryption(txtTokenNumber.Text);
        //txtFromDate.Text = machineid;

    }

    public string OutPunch_Get(string MachineID_Out, string OUT_Date_Str, string OUT_Date_Str1, string Time_Previous_Date)
    {
        string query = "";
        string SSQL = "";
        DataTable mLocalDS_New = new DataTable();
        DataTable mDataSet_New = new DataTable();

        SSQL = "Select MachineID,Max(TimeOUT) as [TimeOUT] from LogTime_OUT where MachineID='" + MachineID_Out + "'";
        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
        SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(OUT_Date_Str).ToString("yyyy/MM/dd") + " " + "08:00' And TimeOUT <='" + Convert.ToDateTime(OUT_Date_Str1).ToString("yyyy/MM/dd") + " " + "10:00'";
        SSQL = SSQL + " Group By MachineID";
        SSQL = SSQL + " Order By Max(TimeOUT)";
        mLocalDS_New = objdata.RptEmployeeMultipleDetails(SSQL);

        if (mLocalDS_New.Rows.Count == 0)
        {
            query = "";
            return query;
        }
        else
        {
            for (int iTabRow = 0; iTabRow < mLocalDS_New.Rows.Count; iTabRow++)
            {
                string Machine_ID_Check = "";
                string Time_IN_Check_Shift = "";
                string Time_OUT_Check = "";

                Machine_ID_Check = mLocalDS_New.Rows[iTabRow]["MachineID"].ToString();
                SSQL = "Select MachineID,TimeIN from LogTime_IN where MachineID='" + Machine_ID_Check + "' And Compcode='" + SessionCcode + "'";
                SSQL = SSQL + " And LocCode='" + SessionLcode + "'";
                SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(OUT_Date_Str).ToString("yyyy/MM/dd") + " " + "02:00'";
                SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(OUT_Date_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN Desc";
                mDataSet_New = objdata.RptEmployeeMultipleDetails(SSQL);
                if (mDataSet_New.Rows.Count == 0)
                {
                    Time_IN_Check_Shift = "";
                    Time_OUT_Check = mLocalDS_New.Rows[iTabRow]["TimeOUT"].ToString();
                    //Check Night Shift IN Time
                    //2nd Shift Check
                    string Shift_Start_Time = OUT_Date_Str + " " + "06:00";
                    string Shift_End_Time = OUT_Date_Str + " " + "10:00";
                    string Employee_Time = "";
                    DateTime ShiftdateStartIN;
                    DateTime ShiftdateEndIN;
                    DateTime EmpdateIN;

                    Employee_Time = Time_OUT_Check;
                    ShiftdateStartIN = System.Convert.ToDateTime(Shift_Start_Time);
                    ShiftdateEndIN = System.Convert.ToDateTime(Shift_End_Time);
                    EmpdateIN = System.Convert.ToDateTime(Employee_Time);

                    if ((EmpdateIN >= ShiftdateStartIN) && (EmpdateIN <= ShiftdateEndIN))
                    {
                        //Check Previous Day Night Shift In Time
                        SSQL = "Select MachineID,TimeIN from LogTime_IN where MachineID='" + Machine_ID_Check + "' And Compcode='" + SessionCcode + "'";
                        SSQL = SSQL + " And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Time_Previous_Date).ToString("yyyy/MM/dd") + " " + "18:00'";
                        SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(OUT_Date_Str).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN Desc";
                        mDataSet_New = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (mDataSet_New.Rows.Count <= 0)
                        {
                            SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + MachineID_Out + "'";
                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(OUT_Date_Str).ToString("yyyy/MM/dd") + " " + "08:00' And TimeOUT <='" + Convert.ToDateTime(OUT_Date_Str1).ToString("yyyy/MM/dd") + " " + "10:00'";
                            SSQL = SSQL + " Order by TimeOUT";
                            query = SSQL;
                            return query;
                        }
                        else
                        {
                            query = "";
                            return query;
                        }
                    }
                    else
                    {
                        //Check With Next Date
                        Shift_Start_Time = OUT_Date_Str1 + " " + "07:00";
                        Shift_End_Time = OUT_Date_Str1 + " " + "09:45";
                        Employee_Time = Time_OUT_Check;

                        ShiftdateStartIN = System.Convert.ToDateTime(Shift_Start_Time);
                        ShiftdateEndIN = System.Convert.ToDateTime(Shift_End_Time);
                        EmpdateIN = System.Convert.ToDateTime(Employee_Time);

                        if ((EmpdateIN >= ShiftdateStartIN) && (EmpdateIN <= ShiftdateEndIN))
                        {
                            SSQL = "Select MachineID,TimeIN from LogTime_IN where MachineID='" + Machine_ID_Check + "' And Compcode='" + SessionCcode + "'";
                            SSQL = SSQL + " And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(OUT_Date_Str1).ToString("yyyy/MM/dd") + " " + "06:00' And TimeIN <='" + Convert.ToDateTime(OUT_Date_Str1).ToString("yyyy/MM/dd") + " " + "09:45' Order by TimeIN Desc";
                            mDataSet_New = objdata.RptEmployeeMultipleDetails(SSQL);
                            if (mDataSet_New.Rows.Count <= 0)
                            {
                                //Check With Current Date Night Shift
                                SSQL = "Select MachineID,TimeIN from LogTime_IN where MachineID='" + Machine_ID_Check + "' And Compcode='" + SessionCcode + "'";
                                SSQL = SSQL + " And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(OUT_Date_Str).ToString("yyyy/MM/dd") + " " + "18:00' And TimeIN <='" + Convert.ToDateTime(OUT_Date_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN Desc";
                                mDataSet_New = objdata.RptEmployeeMultipleDetails(SSQL);
                                if (mDataSet_New.Rows.Count <= 0)
                                {
                                    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + MachineID_Out + "'";
                                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(OUT_Date_Str).ToString("yyyy/MM/dd") + " " + "08:00' And TimeOUT <='" + Convert.ToDateTime(OUT_Date_Str1).ToString("yyyy/MM/dd") + " " + "10:00'";
                                    SSQL = SSQL + " Order by TimeOUT";
                                    query = SSQL;
                                    return query;
                                }
                                else
                                {
                                    query = "";
                                    return query;
                                }
                            }
                            else
                            {
                                query = "";
                                return query;
                            }
                        }
                        else
                        {
                            SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + MachineID_Out + "'";
                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(OUT_Date_Str).ToString("yyyy/MM/dd") + " " + "08:00' And TimeOUT <='" + Convert.ToDateTime(OUT_Date_Str1).ToString("yyyy/MM/dd") + " " + "10:00'";
                            SSQL = SSQL + " Order by TimeOUT";
                            query = SSQL;
                            return query;
                        }
                    }

                }
                else
                {
                    query = "";
                    return query;
                }
            }
        }

        return query;
    }


    public string UTF8Encryption(string mvarPlanText)
    {
        string cipherText = "";
        try
        {
            string passPhrase = "Altius";
            string saltValue = "info@altius.co.in";
            string hashAlgorithm = "SHA1";
            string initVector = "@1B2c3D4e5F6g7H8";
            int passwordIterations = 2;
            int keySize = 256;
            byte[] initVectorBytes = Encoding.ASCII.GetBytes(initVector);
            byte[] saltValueBytes = Encoding.ASCII.GetBytes(saltValue);
            byte[] plainTextBytes = Encoding.UTF8.GetBytes(mvarPlanText);
            PasswordDeriveBytes password = new PasswordDeriveBytes(passPhrase, saltValueBytes, hashAlgorithm, passwordIterations);
            byte[] keyBytes = password.GetBytes(keySize / 8);
            RijndaelManaged symmetricKey = new RijndaelManaged();
            symmetricKey.Mode = CipherMode.CBC;
            ICryptoTransform encryptor = symmetricKey.CreateEncryptor(keyBytes, initVectorBytes);
            MemoryStream memoryStream = new MemoryStream();
            CryptoStream cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write);
            cryptoStream.Write(plainTextBytes, 0, plainTextBytes.Length);
            cryptoStream.FlushFinalBlock();
            byte[] cipherTextBytes = memoryStream.ToArray();
            memoryStream.Close();
            cryptoStream.Close();
            cipherText = Convert.ToBase64String(cipherTextBytes);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

        return cipherText;
    }
    protected void ddlIPAddress_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblDwnCmpltd.Text = "";
    }

    public static string GetRandom(int Min, int Max)
    {
        System.Random Generator = new System.Random();

        return Generator.Next(Min, Max).ToString();
    }

    protected void ddlWages_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            Load_Data_EmployeeMst();
        }
        catch (Exception ex)
        {

        }
    }

    protected void btnRptDownload_Click(object sender, EventArgs e)
    {

        try
        {
            DataTable DT = new DataTable();
            string TransNo = "";
            string RptName = "";
            string Report_Shift_Name = "";
            string Report_Shift_Type = "";
            string Report_Shift_From_Time = "00:00";
            string Report_Shift_To_Time = "00:00";
            string Report_ToAddress = "";
            string Report_CC_Address = "";
            string Report_BCC_Address = "";
            string Report_Subject = "";
            string Report_Date_Str = "";
            string Report_Date_Str1 = "";

            string query = "";
            DataTable DT_SH = new DataTable();
            string Current_Date_Get = "";
            string Search_Mail_Time = "";

            System.IO.StringWriter stw = new System.IO.StringWriter();
            HtmlTextWriter htextw = new HtmlTextWriter(stw);

            query = "Select FORMAT(Convert(Date'01/07/2023', 'HH') as Mail_Time";
            //DT_SH = objdata.RptEmployeeMultipleDetails(query);
            //if (DT_SH.Rows.Count != 0)
            //{
            //    Search_Mail_Time = DT_SH.Rows[0]["Mail_Time"].ToString();
            //}

            Search_Mail_Time = "16";

            //Get Company,Location And Shift_Mail
            if (Search_Mail_Time != "")
            {
                query = "SELECT CompCode,LocCode,Shift,Shift_Type,Shift_From,Shift_To,ToAddress,CC_Add,BCC_Add,Subject,Add_Days,";
                query = query + " Convert(varchar(20),DATEADD(day, Add_Days, GetDate()),103) as Report_Date,Convert(varchar(20),";
                query = query + " DATEADD(day, ToAdd_Days, GetDate()),103) as Report_ToDate from HR_Daily_Shift_Mail_Address ";
                query = query + " Where Mail_Time >= '" + Search_Mail_Time + "' And Mail_Time <= '" + Search_Mail_Time + "'";

                DT_SH = objdata.RptEmployeeMultipleDetails(query);

                if (DT_SH.Rows.Count != 0)
                {
                    for (int Q = 0; Q < DT_SH.Rows.Count; Q++)
                    {
                        SessionCcode = DT_SH.Rows[Q]["CompCode"].ToString();
                        SessionLcode = DT_SH.Rows[Q]["LocCode"].ToString();
                        Report_Shift_Name = DT_SH.Rows[Q]["Shift"].ToString();
                        Report_Shift_Type = DT_SH.Rows[Q]["Shift_Type"].ToString();
                        Report_Shift_From_Time = DT_SH.Rows[Q]["Shift_From"].ToString();
                        Report_Shift_To_Time = DT_SH.Rows[Q]["Shift_To"].ToString();
                        Report_ToAddress = DT_SH.Rows[Q]["ToAddress"].ToString();
                        Report_CC_Address = DT_SH.Rows[Q]["CC_Add"].ToString();
                        Report_BCC_Address = DT_SH.Rows[Q]["BCC_Add"].ToString();
                        Report_Subject = DT_SH.Rows[Q]["Subject"].ToString();
                        //Report_Date_Str = DT_SH.Rows[Q]["Report_Date"].ToString();
                        //Report_Date_Str1 = DT_SH.Rows[Q]["Report_ToDate"].ToString();
                        Report_Date_Str = "01/07/2023";
                        Report_Date_Str1 = "01/07/2023";

                    }
                    ClientScript.RegisterStartupScript(typeof(Page), "closePage", "window.close();", true);
                }
                else
                {
                    //txtMail_error.Text = "Mail not senting this time. because No Records fount in this shift time..";
                }

                DataGrid GvExcel = new DataGrid();


                SSQL = "Select B.Division as Unit,B.DeptName,B.Grade as WorkLoad,B.Wages as Category,B.EmpNo,B.oldEmpno as OLD_EmpNo,B.FirstName as EmpName,";
                SSQL = SSQL + " FORMAT(Min(A.TimeIN), 'hh:mm tt', 'en-US') as Intime from LogTime_IN A";
                SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.MachineID=B.MachineID";
                SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And B.CompCode='" + SessionCcode + "' And B.LocCode='" + SessionLcode + "'";
                SSQL = SSQL + " And B.ShiftType='" + Report_Shift_Type + "'";
                SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Report_Date_Str).ToString("yyyy/MM/dd") + " " + Report_Shift_From_Time + "'";
                SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Report_Date_Str1).ToString("yyyy/MM/dd") + " " + Report_Shift_To_Time + "'";
                SSQL = SSQL + " Group by B.Division,B.DeptName,B.Grade,B.Wages,B.EmpNo,B.oldEmpno,B.FirstName";
                SSQL = SSQL + " Order by B.DeptName,cast(B.EmpNo as decimal(18,0)) Asc";

                DT = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT.Rows.Count > 0)
                {
                    ExcelPackage.LicenseContext = LicenseContext.Commercial;
                    ExcelPackage excel = new ExcelPackage();
                    var workSheet = excel.Workbook.Worksheets.Add("Sheet1");
                    workSheet.TabColor = System.Drawing.Color.Black;
                    workSheet.DefaultRowHeight = 12;
                    workSheet.Cells.AutoFitColumns();

                    using (var memoryStream = new MemoryStream())
                    {
                        MemoryStream outputStream = new MemoryStream();
                        using (ExcelPackage package = new ExcelPackage(outputStream))
                        {
                            ExcelWorksheet facilityWorksheet = package.Workbook.Worksheets.Add("sheetName");
                            var centerStyle = package.Workbook.Styles.CreateNamedStyle("Center");
                            centerStyle.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                            facilityWorksheet.Cells["A1:H1"].Merge = true;
                            facilityWorksheet.Cells["A1:H1"].Value = SessionLcode.ToUpper();
                            facilityWorksheet.Cells["A1:H1"].Style.Font.Bold = true;
                            facilityWorksheet.Cells["A1:H1"].StyleName = "Center";

                            //facilityWorksheet.Cells["A2"].Value = "Shift IN Time Report Details";
                            facilityWorksheet.Cells["A2:H2"].Merge = true;
                            facilityWorksheet.Cells["A2:H2"].Value = "Shift IN Time Report Details - " + DateTime.Now.ToString("dd/MM/yyyy") + " - " + Report_Shift_Name;
                            facilityWorksheet.Cells["A2:H2"].Style.Font.Bold = true;
                            facilityWorksheet.Cells["A2:H2"].StyleName = "Center";

                            facilityWorksheet.Cells["A3"].LoadFromDataTable(DT, true);

                            string Get_Finishing_Rows_No = (Convert.ToDecimal(DT.Rows.Count) + Convert.ToDecimal(5)).ToString();
                            string Get_Border_Rows_No = (Convert.ToDecimal(DT.Rows.Count) + Convert.ToDecimal(3)).ToString();

                            var modelTable = facilityWorksheet.Cells["A1:H" + Get_Border_Rows_No];

                            // Assign borders
                            modelTable.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                            modelTable.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                            modelTable.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                            modelTable.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                            facilityWorksheet.Cells["A" + Get_Finishing_Rows_No + ":H" + Get_Finishing_Rows_No].Merge = true;
                            facilityWorksheet.Cells["A" + Get_Finishing_Rows_No + ":H" + Get_Finishing_Rows_No].Value = "Present List Department Wise Summary Details";
                            facilityWorksheet.Cells["A" + Get_Finishing_Rows_No + ":H" + Get_Finishing_Rows_No].StyleName = "Center";

                            modelTable = facilityWorksheet.Cells["A" + Get_Finishing_Rows_No + ":H" + Get_Finishing_Rows_No];
                            // Assign borders
                            modelTable.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                            modelTable.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                            modelTable.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                            modelTable.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                            workSheet.Cells["A3:H3"].AutoFitColumns();

                            //facilityWorksheet.Cells["C" + (Convert.ToDecimal(Get_Finishing_Rows_No) + Convert.ToDecimal(1)).ToString() + ":C" + (Convert.ToDecimal(Get_Finishing_Rows_No) + Convert.ToDecimal(1)).ToString()].Value = "Department Name";
                            //facilityWorksheet.Cells["D" + (Convert.ToDecimal(Get_Finishing_Rows_No) + Convert.ToDecimal(1)).ToString() + ":D" + (Convert.ToDecimal(Get_Finishing_Rows_No) + Convert.ToDecimal(1)).ToString()].Value = "Total Present";

                            DataTable DT_DPT = new DataTable();

                            SSQL = "Select DeptName as [Department Name],Count(EmpNo) as [Total Presesnt] from (";
                            SSQL = SSQL + " Select B.DeptName,B.EmpNo,FORMAT(Min(A.TimeIN), 'hh:mm tt', 'en-US') as Intime from LogTime_IN A";
                            SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.MachineID=B.MachineID";
                            SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And B.CompCode='" + SessionCcode + "' And B.LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And B.ShiftType='" + Report_Shift_Type + "'";
                            SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Report_Date_Str).ToString("yyyy/MM/dd") + " " + Report_Shift_From_Time + "'";
                            SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Report_Date_Str1).ToString("yyyy/MM/dd") + " " + Report_Shift_To_Time + "'";
                            SSQL = SSQL + " Group by B.DeptName,B.EmpNo";
                            SSQL = SSQL + " ) As P";
                            SSQL = SSQL + " group by DeptName Order by DeptName Asc";
                            DT_DPT = objdata.RptEmployeeMultipleDetails(SSQL);
                            string Summary_Border_Row_Count = (Convert.ToDecimal(Get_Finishing_Rows_No) + Convert.ToDecimal(1)).ToString();
                            Summary_Border_Row_Count = (Convert.ToDecimal(DT_DPT.Rows.Count) + Convert.ToDecimal(Summary_Border_Row_Count)).ToString();

                            if (DT_DPT.Rows.Count != 0)
                            {
                                facilityWorksheet.Cells["D" + (Convert.ToDecimal(Get_Finishing_Rows_No) + Convert.ToDecimal(1)).ToString()].LoadFromDataTable(DT_DPT, true);
                                Summary_Border_Row_Count = (Convert.ToDecimal(Get_Finishing_Rows_No) + Convert.ToDecimal(1)).ToString();
                                Summary_Border_Row_Count = (Convert.ToDecimal(DT_DPT.Rows.Count) + Convert.ToDecimal(Summary_Border_Row_Count)).ToString();

                                modelTable = facilityWorksheet.Cells["D" + (Convert.ToDecimal(Get_Finishing_Rows_No) + Convert.ToDecimal(1)).ToString() + ":E" + Summary_Border_Row_Count];
                                // Assign borders
                                modelTable.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                                modelTable.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                                modelTable.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                                modelTable.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                                //Total Add
                                SSQL = "Select isnull(Count(EmpNo),0) as [Total_Presesnt] from (";
                                SSQL = SSQL + " Select B.DeptName,B.EmpNo,FORMAT(Min(A.TimeIN), 'hh:mm tt', 'en-US') as Intime from LogTime_IN A";
                                SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.MachineID=B.MachineID";
                                SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And B.CompCode='" + SessionCcode + "' And B.LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And B.ShiftType='" + Report_Shift_Type + "'";
                                SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Report_Date_Str).ToString("yyyy/MM/dd") + " " + Report_Shift_From_Time + "'";
                                SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Report_Date_Str1).ToString("yyyy/MM/dd") + " " + Report_Shift_To_Time + "'";
                                SSQL = SSQL + " Group by B.DeptName,B.EmpNo";
                                SSQL = SSQL + " ) As P";
                                DT_DPT = objdata.RptEmployeeMultipleDetails(SSQL);
                                if (DT_DPT.Rows.Count != 0)
                                {
                                    string Total_Row_Count = (Convert.ToDecimal(Summary_Border_Row_Count) + Convert.ToDecimal(1)).ToString();
                                    facilityWorksheet.Cells["D" + Total_Row_Count + ":D" + Total_Row_Count].Value = "Shift Total Present";
                                    facilityWorksheet.Cells["E" + Total_Row_Count + ":E" + Total_Row_Count].Value = DT_DPT.Rows[0]["Total_Presesnt"];

                                    var RightStyle = package.Workbook.Styles.CreateNamedStyle("Right");
                                    RightStyle.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                                    facilityWorksheet.Cells["E" + Total_Row_Count + ":E" + Total_Row_Count].StyleName = "Right";

                                    modelTable = facilityWorksheet.Cells["D" + Total_Row_Count + ":E" + Total_Row_Count];
                                    // Assign borders
                                    modelTable.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                                    modelTable.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                                    modelTable.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                                    modelTable.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;


                                }
                            }

                            workSheet.Cells.AutoFitColumns();



                            package.Save();
                        }
                        string File_Report_Date = Report_Date_Str.ToString().Replace('/', '_');
                        outputStream.Position = 0;
                        Attachment attachment = new Attachment(outputStream, Report_Shift_Name + "_Report_On_" + File_Report_Date + ".xlsx", "application/vnd.ms-excel");

                        string To_Address = Report_ToAddress;
                        //string To_Address = "kavinprasath.m@scoto.in";
                        string CC_Address = Report_CC_Address;
                        //string CC_Address = "suriya.p@scoto.in";
                        string BCC_Address = Report_BCC_Address;
                        //string BCC_Address = "suriya.p@scoto.in";
                        string Mail_Subject = Report_Subject;
                        DateTime dateTime = DateTime.UtcNow.Date;

                        if (Mail_Subject == "")
                        {
                            Mail_Subject = "Shift Report Details " + dateTime.ToString("dd/MM/yyyy");
                        }


                        if (To_Address != "")
                        {
                            System.Net.Mail.MailMessage Mail_Purchase = new System.Net.Mail.MailMessage();
                            //Mail_Purchase.To.Add("automail@precot.com");
                            Mail_Purchase.To.Add(To_Address);
                            if (CC_Address != "")
                            {
                                Mail_Purchase.CC.Add(CC_Address);
                            }
                            if (BCC_Address != "")
                            {
                                Mail_Purchase.Bcc.Add(BCC_Address);
                            }

                            Mail_Purchase.Subject = Mail_Subject;

                            Mail_Purchase.From = new System.Net.Mail.MailAddress("SHIFT REPORT<automail@precot.com>", SessionCcode + " - " + SessionLcode);
                            Mail_Purchase.Body = "Find the attachment for SHIFT REPORTS. This mail Auto-Generate Don't Reply...";
                            Mail_Purchase.Attachments.Add(attachment);

                            Mail_Purchase.IsBodyHtml = false;

                            SmtpClient smtp = new SmtpClient();
                            smtp.Host = "smtp-mail.outlook.com";   // We use gmail as our smtp client
                                                                   //smtp.Host = "smtp-mail.outlook.com";   // We use gmail as our smtp client
                                                                   //smtp.Host = "smtp.zoho.com";
                            smtp.Port = 587;
                            smtp.EnableSsl = true;

                            smtp.UseDefaultCredentials = true;
                            smtp.Credentials = new System.Net.NetworkCredential("automail@precot.com", "vty@Sx5/ED");//automail@precot.com Precot@123

                            smtp.Send(Mail_Purchase);

                            Mail_Purchase.Attachments.Dispose();

                            //    Response.Write(stw.ToString());
                            //Response.End();
                            //Response.Clear();
                        }
                    }
                }
                else
                {
                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('No Records..');", true);
                }
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void Btnessl_Download_Click(object sender, EventArgs e)
    {

        try
        {
            bool EErrFlag = false;

            if (txtMachineName.SelectedIndex == 0)
            {
                EErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Select the Machine Name...');", true);
            }
            if (txtFromDate.Text.ToString() == "")
            {
                EErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Select the FromDate...');", true);
            }
            if (txtToDate.Text.ToString() == "")
            {
                EErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Select the ToDate...');", true);
            }

            if (!EErrFlag)
            {
                string query = "";
                String constr = ConfigurationManager.AppSettings["ConnectionString_Essl"];
                SqlConnection con = new SqlConnection(constr);
                con.Open();
                DataTable DT_essl_Value = new DataTable();

                string[] date_spilt;
                string Month_No = "";
                string Year_No = "";
                string essl_Table_Name = "";
                date_spilt = txtFromDate.Text.ToString().Split('/');
                Month_No = (Convert.ToInt32(date_spilt[1].ToString())).ToString();
                Year_No = date_spilt[2].ToString();
                essl_Table_Name = "DeviceLogs_" + Month_No + "_" + Year_No;
                string Mode_type = "";
                if (txtMachineName.SelectedValue.ToString().ToUpper() == "STAFF - IN".ToUpper() || txtMachineName.SelectedValue.ToString().ToUpper() == "SPG MALE IN".ToUpper() ||
                    txtMachineName.SelectedValue.ToString().ToUpper() == "BLCNG-IN".ToUpper() || txtMachineName.SelectedValue.ToString().ToUpper() == "WVG-IN".ToUpper() ||
                    txtMachineName.SelectedValue.ToString().ToUpper() == "SPG-WW-IN".ToUpper() || txtMachineName.SelectedValue.ToString().ToUpper() == "FWH -IN".ToUpper())
                {
                    Mode_type = "IN";
                }
                else
                {
                    Mode_type = "OUT";
                }

                query = "Select '" + SessionCcode + "' as CompCode,'" + SessionLcode + "' as LocCode,B.SerialNumber as IPAddress,A.UserId as MachineID,a.LogDate,'" + Mode_type + "' as Mode_type from " + essl_Table_Name + " A";
                query = query + " inner join Devices B on A.DeviceId = B.DeviceId";
                query = query + " where B.DeviceSName in ('" + txtMachineName.SelectedValue + "')";
                query = query + " And A.LogDate >='" + Convert.ToDateTime(txtFromDate.Text).ToString("yyyy/MM/dd") + " " + "00:00' ";
                query = query + " And A.LogDate <='" + Convert.ToDateTime(txtToDate.Text).ToString("yyyy/MM/dd") + " " + "23:59' Order by LogDate Asc";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.CommandTimeout = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["SqlCommandTimeOut"]);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(DT_essl_Value);
                con.Close();

                SSQL = "Delete from LogTime_essl_Temp";
                objdata.RptEmployeeMultipleDetails(SSQL);


                if (DT_essl_Value.Rows.Count != 0)
                {
                    String Premier_constr = ConfigurationManager.AppSettings["ConnectionString"];
                    using (SqlConnection connection = new SqlConnection(Premier_constr))
                    using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection))
                    {
                        connection.Open();
                        bulkCopy.DestinationTableName = "LogTime_essl_Temp";

                        bulkCopy.WriteToServer(DT_essl_Value);
                        connection.Close();
                    }
                }

                query = "Insert Into logtime_in";
                query = query + " Select A.CompCode,A.LocCode,A.IPAddress,A.MachineID,A.LogDate from LogTime_essl_Temp A";
                query = query + " where A.CompCode = '" + SessionCcode + "' And A.LocCode = '" + SessionLcode + "' And A.Mode_type = 'IN'";
                query = query + " And logDate not in (select TimeIN from logtime_in B where B.CompCode = '" + SessionCcode + "' And B.LocCode = '" + SessionLcode + "' and B.MachineID = A.MachineID";
                query = query + " And B.CompCode = A.CompCode And A.LocCode = B.LocCode And A.LogDate = B.TimeIN)";
                objdata.RptEmployeeMultipleDetails(query);

                query = "Insert into LogTime_OUT";
                query = query + " Select A.CompCode,A.LocCode,A.IPAddress,A.MachineID,A.LogDate from LogTime_essl_Temp A";
                query = query + " where A.CompCode = '" + SessionCcode + "' And A.LocCode = '" + SessionLcode + "' And A.Mode_type = 'Out'";
                query = query + " And logDate not in (select TimeOUT from LogTime_OUT B where B.CompCode = '" + SessionCcode + "' And B.LocCode = '" + SessionLcode + "' and B.MachineID = A.MachineID";
                query = query + " And B.CompCode = A.CompCode And A.LocCode = B.LocCode And A.LogDate = B.TimeOUT)";
                objdata.RptEmployeeMultipleDetails(query);

                SSQL = "Delete from LogTime_essl_Temp";
                objdata.RptEmployeeMultipleDetails(SSQL);

                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('Employee Punching Updated...');", true);
            }

        }
        catch (Exception ex)
        {

        }
    }

    protected void BtnCTC_Convert_All_Emp_Click(object sender, EventArgs e)
    {
        string query = "";
        DataTable DT_New = new DataTable();
        Boolean ErrFlag = false;

        query = "select Wages,isnull(BaseSalary,'0') as BaseSalary,ExistingCode from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Wages in ('Staff','Manager','Foreman','Graduate Assistant')";
        DT_New = objdata.RptEmployeeMultipleDetails(query);
        if (DT_New.Rows.Count != 0)
        {
            for (int i = 0; i < DT_New.Rows.Count; i++)
            {
                string Wages_Type = DT_New.Rows[i]["Wages"].ToString();
                string Emp_Token_No = DT_New.Rows[i]["ExistingCode"].ToString();
                if (Emp_Token_No== "PWS000217")
                {
                    string sddssd = "0";
                }
                string Emp_CTC_Current = DT_New.Rows[i]["BaseSalary"].ToString();
                if (Emp_CTC_Current != "")
                {
                    Staff_Fixed_Salary_Calculation(Emp_Token_No, Emp_CTC_Current, Wages_Type);
                    ErrFlag = true;
                }
            }
            if (ErrFlag == true)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('CTC Updated..');", true);
            }
        }
    }

    private void Staff_Fixed_Salary_Calculation(string Token_No_Str, string Basic_CTC_Salary_str, string Emp_Type_Str)
    {
        string PF_Fixed_Amt = "0";
        string PF_Fixed_Percentage = "0";
        string Current_CTC = Basic_CTC_Salary_str.ToString();
        string Fixed_basic = "0";
        string Fixed_HRA = "0";
        string Fixed_BAM = "0";
        string Fixed_Spl_Allow = "0";
        string Total_Gross = "0";
        string Fixed_EPF = "0";
        string Fixed_Bonus = "0";
        string Fixed_GTY = "0";
        string Fixed_Supper_Annuation = "0";
        DataTable DT_Comm = new DataTable();
        string query = "";

        //txtBasic_Sal_Part.Text = "0.00";
        //txtDA_Sal_Part.Text = "0.00";
        //txtHRA_Sal_Part.Text = "0.00";
        //txtWA_Sal_Part.Text = "0.00";
        //txtSPL_Allow_Sal_Part.Text = "0.00";
        //txtOther_Allow_Sal_Part.Text = "0.00";

        //txtTotal_Gross_Sal.Value = "0.00";
        //txtEPF_Fixed.Value = "0.00";
        //txtBonus_Fixed.Value = "0.00";
        //txtGTY_Fixed.Value = "0.00";

        query = "select * from MstESIPF where Ccode='" + SessionCcode + "'and Lcode='" + SessionLcode + "'";
        DT_Comm = objdata.RptEmployeeMultipleDetails(query);
        if (DT_Comm.Rows.Count != 0)
        {
            PF_Fixed_Amt = DT_Comm.Rows[0]["StaffSalary"].ToString();
            PF_Fixed_Percentage = DT_Comm.Rows[0]["PF_per"].ToString();
        }

        Fixed_basic = CalculateBaseSalary(Convert.ToDecimal(Current_CTC)).ToString();
        Fixed_basic = (Math.Round(Convert.ToDecimal(Fixed_basic), 0, MidpointRounding.AwayFromZero)).ToString();

        Fixed_HRA = ((Convert.ToDecimal(Current_CTC) * Convert.ToDecimal(30)) / (Convert.ToDecimal(100))).ToString();
        Fixed_HRA = (Math.Round(Convert.ToDecimal(Fixed_HRA), 0, MidpointRounding.AwayFromZero)).ToString();

        if (Convert.ToDecimal(Fixed_basic) <= Convert.ToDecimal(21000))
        {
            Fixed_BAM = "700";
        }
        else
        {
            Fixed_BAM = "0";
        }

        Total_Gross = (Convert.ToDecimal(Fixed_basic) * Convert.ToDecimal(2)).ToString();
        Total_Gross = (Math.Round(Convert.ToDecimal(Total_Gross), 0, MidpointRounding.AwayFromZero)).ToString();

        Fixed_Spl_Allow = ((Convert.ToDecimal(Total_Gross)) - (Convert.ToDecimal(Fixed_basic) + Convert.ToDecimal(1600) + Convert.ToDecimal(Fixed_HRA) + Convert.ToDecimal(Fixed_BAM))).ToString();
        Fixed_Spl_Allow = (Math.Round(Convert.ToDecimal(Fixed_Spl_Allow), 0, MidpointRounding.AwayFromZero)).ToString();



        if (Convert.ToDecimal(Fixed_basic) <= Convert.ToDecimal(21000))
        {
            Fixed_Bonus = "700";
        }
        else
        {
            Fixed_Bonus = "0";
        }

        Fixed_GTY = ((Convert.ToDecimal(Fixed_basic) / Convert.ToDecimal(26)) * (Convert.ToDecimal(15))).ToString();
        Fixed_GTY = (Convert.ToDecimal(Fixed_GTY) / Convert.ToDecimal(12)).ToString();
        Fixed_GTY = (Math.Round(Convert.ToDecimal(Fixed_GTY), 0, MidpointRounding.AwayFromZero)).ToString();



        if (Emp_Type_Str.ToString().ToUpper() == "Manager".ToString().ToUpper())
        {
            Fixed_Supper_Annuation = ((Convert.ToDecimal(Fixed_basic) * Convert.ToDecimal(15)) / (Convert.ToDecimal(100))).ToString();
            Fixed_Supper_Annuation = (Math.Round(Convert.ToDecimal(Fixed_Supper_Annuation), 0, MidpointRounding.AwayFromZero)).ToString();
            string EPF_CTC_20_Percent = "0";

            EPF_CTC_20_Percent = ((Convert.ToDecimal(Current_CTC) * Convert.ToDecimal(20)) / (Convert.ToDecimal(100))).ToString();
            EPF_CTC_20_Percent = (Math.Round(Convert.ToDecimal(EPF_CTC_20_Percent), 0, MidpointRounding.AwayFromZero)).ToString();
            if (Convert.ToDecimal(EPF_CTC_20_Percent) <= Convert.ToDecimal(PF_Fixed_Amt))
            {
                Fixed_EPF = ((Convert.ToDecimal(PF_Fixed_Amt) * Convert.ToDecimal(PF_Fixed_Percentage)) / (Convert.ToDecimal(100))).ToString();
                Fixed_EPF = (Math.Round(Convert.ToDecimal(Fixed_EPF), 0, MidpointRounding.AwayFromZero)).ToString();
            }
            else
            {
                Fixed_EPF = ((Convert.ToDecimal(EPF_CTC_20_Percent) * Convert.ToDecimal(PF_Fixed_Percentage)) / (Convert.ToDecimal(100))).ToString();
                Fixed_EPF = (Math.Round(Convert.ToDecimal(Fixed_EPF), 0, MidpointRounding.AwayFromZero)).ToString();
            }
        }
        else
        {
            if (Convert.ToDecimal(Fixed_basic) >= Convert.ToDecimal(PF_Fixed_Amt))
            {
                Fixed_EPF = ((Convert.ToDecimal(PF_Fixed_Amt) * Convert.ToDecimal(PF_Fixed_Percentage)) / (Convert.ToDecimal(100))).ToString();
                Fixed_EPF = (Math.Round(Convert.ToDecimal(Fixed_EPF), 0, MidpointRounding.AwayFromZero)).ToString();
            }
            else
            {
                Fixed_EPF = ((Convert.ToDecimal(Fixed_basic) * Convert.ToDecimal(PF_Fixed_Percentage)) / (Convert.ToDecimal(100))).ToString();
                Fixed_EPF = (Math.Round(Convert.ToDecimal(Fixed_EPF), 0, MidpointRounding.AwayFromZero)).ToString();
            }
        }

        SSQL = "";
        SSQL = "Update Employee_Mst Set Total_Gross='" + Total_Gross + "',EPF_Fixed='" + Fixed_EPF + "',Bonus_Fixed='" + Fixed_Bonus + "',GTY_Fixed='" + Fixed_GTY + "',";
        SSQL = SSQL + " Basic_Sal_Part='" + Fixed_basic + "',DA_Sal_Part='1600',HRA_Sal_Part='" + Fixed_HRA + "',WA_Sal_Part='" + Fixed_BAM + "',SPL_Allow_Part='" + Fixed_Spl_Allow + "',";
        SSQL = SSQL + " Other_Allow_Part='" + Fixed_Supper_Annuation + "'";
        SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ExistingCode='" + Token_No_Str + "'";
        objdata.RptEmployeeMultipleDetails(SSQL);

        //txtBasic_Sal_Part.Text = Fixed_basic;
        //txtDA_Sal_Part.Text = "1600";
        //txtHRA_Sal_Part.Text = Fixed_HRA;
        //txtWA_Sal_Part.Text = Fixed_BAM;
        //txtSPL_Allow_Sal_Part.Text = Fixed_Spl_Allow;
        //txtOther_Allow_Sal_Part.Text = Fixed_Supper_Annuation;

        //txtTotal_Gross_Sal.Value = Total_Gross;
        //txtEPF_Fixed.Value = Fixed_EPF;
        //txtBonus_Fixed.Value = Fixed_Bonus;
        //txtGTY_Fixed.Value = Fixed_GTY;

    }

    public static decimal CalculateBaseSalary(decimal c13)
    {
        // Pre-calculated constant factors to keep code clean and fast
        const decimal GratuityFactor = 15m / (26m * 12m); // ~0.0480769
        const decimal PfFactor = 0.12m;

        // Bracket 1 & 2 share the same divisor (2 + 12% + Gratuity)
        const decimal DivisorBrackets1And2 = 2m + PfFactor + GratuityFactor; // ~2.1680769
        const decimal DivisorBracket3 = 2m + GratuityFactor;                 // ~2.0480769

        // Calculate upper limits for the IF conditions
        decimal threshold1 = (21000m * 2m) + 700m + (21000m * PfFactor) + (21000m * GratuityFactor); // 45,463.46
        decimal threshold2 = (25000m * 2m) + (25000m * PfFactor) + (25000m * GratuityFactor);       // 54,206.73

        // Nested IF logic mapped to if-else statements
        if (c13 <= threshold1)
        {
            return (c13 - 700m) / DivisorBrackets1And2;
        }
        else if (c13 <= threshold2)
        {
            return c13 / DivisorBrackets1And2;
        }
        else
        {
            return (c13 - 3000m) / DivisorBracket3;
        }
    }
}
