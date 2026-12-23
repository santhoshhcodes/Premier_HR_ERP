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

using Payroll;
using Payroll.Data;
using Payroll.Configuration;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html;
using iTextSharp.text.html.simpleparser;
using System.Data.SqlClient;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

public partial class MstMyAttendace : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();

    string SessionCcode;
    string SessionLcode;
    string SessionUserID;
    string SessionUserName;
    string SessionRights;
    string SessionEmpDept;
    string SessionDesignation;
    string SSQL = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            Response.Redirect("../Default.aspx");
            Response.Write("Your session expired");
        }

        SessionCcode = Session["Ccode"].ToString();
        SessionLcode = Session["Lcode"].ToString();
        SessionUserName = Session["Usernmdisplay"].ToString();
        SessionUserID = Session["UserId"].ToString();
        // SessionRights = Session["Rights"].ToString();
        SessionEmpDept = Session["EmpDept"].ToString();
        SessionDesignation = Session["EmpDesig"].ToString();

        if (!IsPostBack)
        {
            Initial_Data_Referesh();
            //txtfromDate.Text = Convert.ToString(DateTime.Now.AddDays(-1).ToString("dd/MM/yyyy"));
            //txtTodate.Text = Convert.ToString(DateTime.Now.AddDays(-1).ToString("dd/MM/yyyy"));
            //txtfromDate.Text = "01/08/2021";
            //txtTodate.Text = "01/08/2021";
            //GetAttendance(txtfromDate.Text, txtTodate.Text);
            //Months_load();
            int currentYear = Utility.GetFinancialYear;
            for (int i = 0; i < 10; i++)
            {
                ddlFinYear.Items.Add(new System.Web.UI.WebControls.ListItem(currentYear.ToString() + "-" + Convert.ToString(currentYear + 1), currentYear.ToString()));
                //  ddlShowYear.Items.Add(new ListItem(currentYear.ToString() + "-" + Convert.ToString(currentYear + 1), currentYear.ToString()));
                currentYear = currentYear - 1;
            }
            //int currentYear = Utility.GetFinancialYear;
            //for (int i = 0; i < 10; i++)
            //{
            //    ddlFinYear.Items.Add(new ListItem(currentYear.ToString() + "-" + Convert.ToString(currentYear + 1), currentYear.ToString()));
            //    //  ddlShowYear.Items.Add(new ListItem(currentYear.ToString() + "-" + Convert.ToString(currentYear + 1), currentYear.ToString()));
            //    currentYear = currentYear - 1;
            //}
            ddlMonth.SelectedValue = DateTime.Now.ToString("MMMM");
            Load_TwoDates();
            btnGetAttendace_Click(sender, e);
            //Load_Data();
        }

        Load_OLD_data();
    }
    public void Load_TwoDates()
    {
        if (ddlMonth.SelectedValue != "-Select-" && ddlFinYear.SelectedValue != "-Select-")
        {
            decimal Month_Total_days = 0;
            string Month_Last = "";
            string Year_Last = "0";
            string Temp_Years = "";
            string[] Years;
            string FromDate = "";
            string ToDate = "";

            Temp_Years = ddlFinYear.SelectedItem.Text;

            Years = Temp_Years.Split('-');
            if ((ddlMonth.SelectedValue == "January") || (ddlMonth.SelectedValue == "March") || (ddlMonth.SelectedValue == "May") || (ddlMonth.SelectedValue == "July") || (ddlMonth.SelectedValue == "August") || (ddlMonth.SelectedValue == "October") || (ddlMonth.SelectedValue == "December"))
            {
                Month_Total_days = 31;
            }
            else if ((ddlMonth.SelectedValue == "April") || (ddlMonth.SelectedValue == "June") || (ddlMonth.SelectedValue == "September") || (ddlMonth.SelectedValue == "November"))
            {
                Month_Total_days = 30;
            }

            else if (ddlMonth.SelectedValue == "February")
            {
                int yrs = (Convert.ToInt32(Years[0]) + 1);
                if ((yrs % 4) == 0)
                {
                    Month_Total_days = 29;
                }
                else
                {
                    Month_Total_days = 28;
                }
            }
            switch (ddlMonth.SelectedItem.Text)
            {
                case "January":
                    Month_Last = "01";
                    break;
                case "February":
                    Month_Last = "02";
                    break;
                case "March":
                    Month_Last = "03";
                    break;
                case "April":
                    Month_Last = "04";
                    break;
                case "May":
                    Month_Last = "05";
                    break;
                case "June":
                    Month_Last = "06";
                    break;
                case "July":
                    Month_Last = "07";
                    break;
                case "August":
                    Month_Last = "08";
                    break;
                case "September":
                    Month_Last = "09";
                    break;
                case "October":
                    Month_Last = "10";
                    break;
                case "November":
                    Month_Last = "11";
                    break;
                case "December":
                    Month_Last = "12";
                    break;
                default:
                    break;
            }

            if ((ddlMonth.SelectedValue == "January") || (ddlMonth.SelectedValue == "February") || (ddlMonth.SelectedValue == "March"))
            {
                Year_Last = Years[1];
            }
            else
            {
                Year_Last = Years[0];
            }
            FromDate = "01" + "/" + Month_Last + "/" + Year_Last;
            ToDate = Month_Total_days + "/" + Month_Last + "/" + Year_Last;

            txtfromDate.Text = FromDate.ToString();
            txtTodate.Text = ToDate.ToString();


        }
        else
        {
            txtTodate.Text = "";
            txtfromDate.Text = "";
        }
    }
    private void Months_load()
    {
        string query = "";
        DataTable dtdsupp = new DataTable();
        ddlMonth.Items.Clear();
        query = "Select ID,Months from MonthDetails order by ID ASC";
        dtdsupp = objdata.RptEmployeeMultipleDetails(query);
        ddlMonth.DataSource = dtdsupp;
        DataRow dr = dtdsupp.NewRow();
        dr["ID"] = "0";
        dr["Months"] = "-Select-";
        dtdsupp.Rows.InsertAt(dr, 0);
        ddlMonth.DataTextField = "Months";
        ddlMonth.DataValueField = "ID";
        ddlMonth.DataBind();
    }

    //protected void ddlMonth_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    Load_TwoDates();
    //}
    //protected void ddlFinYear_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    //Load_TwoDates();
    //}
    private void GetAttendance(string from, string To)
    {

        DataTable AutoDataTable = new DataTable();
        DataTable DT = new DataTable();

        AutoDataTable.Columns.Add("Sno");
        AutoDataTable.Columns.Add("Days");
        AutoDataTable.Columns.Add("Hrs");
        AutoDataTable.Columns.Add("Date");
        AutoDataTable.Columns.Add("Shift");
        AutoDataTable.Columns.Add("IN");
        AutoDataTable.Columns.Add("LunchIN");
        AutoDataTable.Columns.Add("LunchOut");
        AutoDataTable.Columns.Add("OUT");
        AutoDataTable.Columns.Add("LateHrs");
        AutoDataTable.Columns.Add("EarlyOut");
        AutoDataTable.Columns.Add("TotalHrs");
        AutoDataTable.Columns.Add("OTApproval");
        AutoDataTable.Columns.Add("Status");



        string[] Time;
        string LateHrs = "";
        string LateOutHrs = "";
        string TotHrs = "";
        string Hrs = "";
        string EarlyOut = "";
        decimal LateTime;
        string FromDate = txtfromDate.Text;
        string ToDate = txtTodate.Text;
        string FromLunchIN = FromDate + " 13:30";
        string ToLunchIN = FromDate + " 15:00";
        string FromLunchOUT = FromDate + " 14:00";
        string TOLunchOUT = FromDate + " 16:00";
        string LunchIN = "";
        string LunchOUT = "";
        string ODDay = "";
        string ODTime = "";
        string Present = "";
        string OT_Approval = "";
        string Leave = "";
        DataTable OD_P = new DataTable();
        DataTable PP_P = new DataTable();
        DataTable DT_L = new DataTable();

        DataTable dt = new DataTable();
        if (txtfromDate.Text != "" && txtTodate.Text != "")
        {
            SSQL = "";
            SSQL = "Select LateIN,EarlyOUT,'' as LunchIn,'' as LunchOut,A.ExistingCode as TokenNo,format(convert(datetime2,Attn_Date_Str,103),'dddd') AS Days, A.TimeIn,B.ShiftType,A.Present, " +
                " Case when A.Present='0.0' then 'Absent' " +
                " when A.Present='0.5' then 'Half Day' when A.Present='1.0' then 'Present' End as Status,A.Total_Hrs1 as TotalHrs, " +
                "A.Attn_Date_Str as Date, A.TimeIN as [IN]," +
                " A.TimeOUT as [OUT],B.MachineID_Encrypt  from LogTime_Days A inner Join Employee_Mst B On A.MachineID=B.MachineID " +
                "and A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and A.MachineID='" + Session["EmpCode"].ToString() + "' ";
            SSQL = SSQL + " and Convert(datetime,A.Attn_Date,103)>=Convert(datetime,'" + txtfromDate.Text + "',103) " +
                "and Convert(datetime,A.Attn_Date,103)<=Convert(datetime,'" + txtTodate.Text + "',103) order by Date ASC ";

            //SSQL= SSQL + "inner Join LogTime_IN C on C.MachineID = B.MachineID_Encrypt and C.CompCode = '" + SessionCcode + "' and C.LocCode = '" + SessionLcode + "' and B.MachineID = '" + Session["EmpCode"].ToString() + "' And C.TimeIN >= Convert(datetime,'" + FromLunchOUT + "', 103) And C.TimeIN <= Convert(datetime, '" + TOLunchOUT + "', 103)";

            //SSQL = SSQL + "inner Join LogTime_Out D on D.MachineID= B.MachineID_Encrypt and D.CompCode='" + SessionCcode + "'and D.LocCode='" + SessionLcode + "' and B.MachineID='" + Session["EmpCode"].ToString() + "' And D.TimeOUT >=Convert(datetime,'" + FromLunchIN + "',103) And D.TimeOUT <=Convert(datetime,'" + ToLunchIN + "',103)";

            //SSQL = SSQL + " Select A.TimeIN [LunchIn] from LogTime_IN A inner join Employee_Mst B on " +
            //    "A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.MachineID='" + Session["EmpCode"].ToString() + "'" +
            //    " And A.TimeIN >=Convert(datetime,'" + FromLunchOUT + "',103) And A.TimeIN <=Convert(datetime,'" + TOLunchOUT + "',103) Union";

            //SSQL = SSQL + " Select A.TimeOUT[Lunchout] from LogTime_Out A inner join Employee_Mst B on " +
            //   "A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.MachineID='" + Session["EmpCode"].ToString() + "'" +
            //   " And A.TimeOUT >=Convert(datetime,'" + FromLunchIN + "',103) And A.TimeOUT <=Convert(datetime,'" + ToLunchIN + "',103)";


            dt = objdata.RptEmployeeMultipleDetails(SSQL);

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                LunchIN = dt.Rows[i]["LunchIn"].ToString();
                LunchOUT = dt.Rows[i]["LunchOut"].ToString();
                LateHrs = dt.Rows[i]["LateIN"].ToString();
                EarlyOut = dt.Rows[i]["EarlyOUT"].ToString();
                Present = dt.Rows[i]["Present"].ToString();


                string H_type = "";

                //if (LateHrs != "")
                //{
                //    LateHrs = LateHrs.Substring(0, 5);
                //    LateHrs = LateHrs.Replace(':', '.');
                //    //LateTime = LateHrs;
                //}
                //else
                //{
                //    LateHrs = "";

                //}


                //string TimeIn = "09.00";
                //string eArly_Out_Time = "06:30";
                //SSQL = "Select * from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ShiftDesc='" + dt.Rows[i]["ShiftType"].ToString() + "'";
                //DataTable DT_SH = new DataTable();
                //DT_SH = objdata.RptEmployeeMultipleDetails(SSQL);
                //if (DT_SH.Rows.Count != 0)
                //{
                //    TimeIn = DT_SH.Rows[0]["StartTime"].ToString().Replace(':','.');                    
                //    if (dt.Rows[i]["ShiftType"].ToString()== "GENERAL") { eArly_Out_Time = "06.30"; }
                //    if (dt.Rows[i]["ShiftType"].ToString() == "SHIFT1") { eArly_Out_Time = "02.30"; }
                //    if (dt.Rows[i]["ShiftType"].ToString() == "SHIFT2") { eArly_Out_Time = "10.30"; }
                //    if (dt.Rows[i]["ShiftType"].ToString() == "SHIFT3") { eArly_Out_Time = "06.30"; }
                //}
                //if (LateHrs != "")
                //{
                //    if (Convert.ToDecimal(LateHrs.ToString()) > Convert.ToDecimal(TimeIn.ToString()))
                //    {
                //        TotHrs = (Convert.ToDecimal(LateHrs) - Convert.ToDecimal("09.00")).ToString();
                //    }
                //    else
                //    {
                //        TotHrs = "0";
                //    }
                //}
                //else
                //{
                //    TotHrs = "0";
                //}

                DataTable OTM = new DataTable();
                SSQL = "";
                SSQL = "Select OTHrs,case when Status='0' then 'Pending' when Status='1' then '1st Level Approved' ";
                SSQL = SSQL + " when Status='2' then '2nd Level Approved' when Status='3' then '3rd Level Approved' End OT_Approval from OTHours ";
                SSQL = SSQL + " where CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "' and TokenNo='" + dt.Rows[i]["TokenNo"].ToString() + "' and Trandate='" + dt.Rows[i]["Date"].ToString() + "'";
                OTM = objdata.RptEmployeeMultipleDetails(SSQL);

                if (OTM.Rows.Count > 0)
                {
                    OT_Approval = OTM.Rows[0]["OT_Approval"].ToString();
                }
                else
                {
                    OT_Approval = "-";
                }

                SSQL = "";
                SSQL = "Select OTHrs from OTHours where CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "' and TokenNo='" + dt.Rows[i]["TokenNo"].ToString() + "' and Trandate='" + dt.Rows[i]["Date"].ToString() + "'";
                DT = objdata.RptEmployeeMultipleDetails(SSQL);
                if (DT.Rows.Count > 0)
                {
                    Hrs = DT.Rows[0]["OTHrs"].ToString();
                }
                else
                {
                    Hrs = "0";
                }
                //if (EarlyOut != "")
                //{
                //    LateOutHrs = EarlyOut.Substring(0, 5);
                //    LateOutHrs = LateOutHrs.Replace(':', '.');
                //    //LateTime = LateHrs;

                //    eArly_Out_Time = "18.30";


                //    if (Convert.ToDecimal(LateOutHrs.ToString()) < Convert.ToDecimal(eArly_Out_Time.ToString()))
                //    {
                //        EarlyOut = (Convert.ToDecimal(LateOutHrs) - Convert.ToDecimal("06.30")).ToString();
                //    }
                //    else
                //    {
                //        EarlyOut = "0";
                //    }
                //}
                //else
                //{
                //    EarlyOut = "0";
                //}

                //string Date = "";
                //Date = Convert.ToDateTime(dt.Rows[i]["Date"].ToString()).ToString("yyyy-MM-dd");

                /////NFH
                //DataTable NFH_DT = new DataTable();
                //SSQL = "select NFHDate,H_Type from NFH_Mst where convert(date,DateStr,103) = convert(date,'" + Convert.ToDateTime(dt.Rows[i]["Date"].ToString()) + "',103)";
                //NFH_DT = objdata.RptEmployeeMultipleDetails(SSQL);

                //if (NFH_DT.Rows.Count != 0)
                //{
                //    H_type = NFH_DT.Rows[0]["H_Type"].ToString();
                //}

                //if (Present == "0.0" || Present == "0.5")
                //{

                //SSQL = "select * from OnDuty_Mst where TokenNo = '" + dt.Rows[i]["TokenNo"].ToString() + "' and ONDutyFromDate>='" + Convert.ToDateTime(dt.Rows[i]["Date"].ToString()).ToString("dd-MM-yyyy") + "'";
                //SSQL = SSQL + " and ONDutyToDate<='" + Convert.ToDateTime(dt.Rows[i]["Date"].ToString()).ToString("dd-MM-yyyy") + "' and Status ='3' ";

                //SSQL = "Select * from Onduty_Mst where CONVERT(Datetime,'" + dt.Rows[i]["Date"].ToString() + "',103) between convert(datetime,ONDutyFromDate,103)";
                //SSQL = SSQL + " and convert(datetime,ONDutyToDate,103) and Status='3' and TokenNo='" + dt.Rows[i]["TokenNo"].ToString() + "'";

                //OD_P = objdata.RptEmployeeMultipleDetails(SSQL);

                //if (OD_P.Rows.Count != 0)
                //{
                //    if (Present == "0.0" || Present == "0.5")
                //    {
                //        if (dt.Rows[i]["TimeIN"].ToString() != "")
                //        {
                //            if (Convert.ToDateTime(dt.Rows[i]["TimeIN"]) < Convert.ToDateTime("12:00"))
                //            {
                //                if (OD_P.Rows[0]["WorkType"].ToString() == "Work On Holiday")
                //                {
                //                    ODTime = "P/WOH";
                //                }
                //                else if (OD_P.Rows[0]["WorkType"].ToString() == "Work From Home")
                //                {
                //                    ODTime = "P/WFH";
                //                }
                //                else
                //                {
                //                    ODTime = "P/OD";
                //                }
                //            }
                //            else
                //            {
                //                if (OD_P.Rows[0]["WorkType"].ToString() == "Work On Holiday")
                //                {
                //                    ODTime = "WOH/P";
                //                }
                //                else if (OD_P.Rows[0]["WorkType"].ToString() == "Work From Home")
                //                {
                //                    ODTime = "WFH/P";
                //                }
                //                else
                //                {
                //                    ODTime = "OD/P";
                //                }
                //            }
                //        }
                //        else
                //        {
                //            if (OD_P.Rows[0]["WorkType"].ToString() == "Work On Holiday")
                //            {
                //                ODTime = "WOH/P";
                //            }
                //            else if (OD_P.Rows[0]["WorkType"].ToString() == "Work From Home")
                //            {
                //                ODTime = "WFH/P";
                //            }
                //            else
                //            {
                //                ODTime = "OD/P";
                //            }
                //        }
                //    }
                //    else
                //    {
                //        if (OD_P.Rows[0]["WorkType"].ToString() == "Work On Holiday")
                //        {
                //            ODTime = "WOH";
                //        }
                //        else if (OD_P.Rows[0]["WorkType"].ToString() == "Work From Home")
                //        {
                //            ODTime = "WFH";
                //        }
                //        else
                //        {
                //            ODTime = "OD";
                //        }
                //    }

                //}

                //SSQL ="select * from MstPermission where EmpNo = '" + dt.Rows[i]["TokenNo"].ToString() + "' and FDate='" + Convert.ToDateTime(dt.Rows[i]["Date"].ToString()).ToString("dd-MM-yyyy") + "'";
                //SSQL = SSQL + " and ToDate='" + Convert.ToDateTime(dt.Rows[i]["Date"].ToString()).ToString("dd-MM-yyyy") + "' and Status='3'";

                //SSQL = "Select * from MstPermission where EmpNo = '" + dt.Rows[i]["TokenNo"].ToString() + "' and Convert(date,FDate,103)=CONVERT(Datetime,'" + dt.Rows[i]["Date"].ToString() + "',103)";
                //SSQL = SSQL + " and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and Status='3'";

                //PP_P = objdata.RptEmployeeMultipleDetails(SSQL);

                //if (PP_P.Rows.Count != 0)
                //{
                //    ODDay = "Present(P)";
                //}


                //}

                //SSQL = "Select TotalDays,LeaveType,LeaveDays from Leave_Register_Mst where EmpNo='" + dt.Rows[i]["TokenNo"].ToString() + "' ";
                ////SSQL = SSQL + " and convert(date,FromDate,103) >= convert(date,'" + Convert.ToDateTime(dt.Rows[i]["Date"].ToString()) + "',103) and convert(date,ToDate,103) <= convert(date,'" + Convert.ToDateTime(dt.Rows[i]["Date"].ToString()) + "',103) and LeaveStatus='3'";
                //SSQL = SSQL + " And CONVERT(Datetime,'" + dt.Rows[i]["Date"].ToString() + "',103) between convert(datetime, FromDate,103) and convert(datetime, ToDate,103) ";//and LeaveStatus='3'
                //DT_L = objdata.RptEmployeeMultipleDetails(SSQL);

                //if (DT_L.Rows.Count != 0)
                //{
                //    if (DT_L.Rows[0]["TotalDays"].ToString() == "0.5")
                //    {
                //        if (dt.Rows[i]["TimeIN"].ToString() == "")
                //        {
                //            if (DT_L.Rows[0]["LeaveDays"].ToString().ToUpper() == "Second Half".ToString().ToUpper())
                //            {
                //                if (DT_L.Rows[0]["LeaveType"].ToString() == "Earned Leave")
                //                {
                //                    Leave = "E/P";
                //                }
                //                else if (DT_L.Rows[0]["LeaveType"].ToString() == "Casual Leave")
                //                {
                //                    Leave = "CL/P";
                //                }
                //                else if (DT_L.Rows[0]["LeaveType"].ToString() == "Compensation Holiday")
                //                {
                //                    Leave = "CH/P";
                //                }
                //                else if (DT_L.Rows[0]["LeaveType"].ToString() == "ESI Leave")
                //                {
                //                    Leave = "ES/P";
                //                }
                //                else if (DT_L.Rows[0]["LeaveType"].ToString() == "COVID Leave")
                //                {
                //                    Leave = "CD/P";
                //                }
                //                else
                //                {
                //                    Leave = "LOP/P";
                //                }
                //            }
                //            else
                //            {
                //                if (DT_L.Rows[0]["LeaveType"].ToString() == "Earned Leave")
                //                {
                //                    Leave = "P/E";
                //                }
                //                else if (DT_L.Rows[0]["LeaveType"].ToString() == "Casual Leave")
                //                {
                //                    Leave = "P/CL";
                //                }
                //                else if (DT_L.Rows[0]["LeaveType"].ToString() == "Compensation Holiday")
                //                {
                //                    Leave = "P/CH";
                //                }
                //                else if (DT_L.Rows[0]["LeaveType"].ToString() == "ESI Leave")
                //                {
                //                    Leave = "P/ES";
                //                }
                //                else if (DT_L.Rows[0]["LeaveType"].ToString() == "COVID Leave")
                //                {
                //                    Leave = "P/CD";
                //                }
                //                else
                //                {
                //                    Leave = "P/LOP";
                //                }
                //            }
                //        }
                //        else
                //        {
                //            if (Convert.ToDateTime(dt.Rows[i]["TimeIN"]) < Convert.ToDateTime("12:00"))
                //            {
                //                if (DT_L.Rows[0]["LeaveType"].ToString() == "Earned Leave")
                //                {
                //                    Leave = "P/E";
                //                }
                //                else if (DT_L.Rows[0]["LeaveType"].ToString() == "Casual Leave")
                //                {
                //                    Leave = "P/CL";
                //                }
                //                else if (DT_L.Rows[0]["LeaveType"].ToString() == "Compensation Holiday")
                //                {
                //                    Leave = "P/CH";
                //                }
                //                else if (DT_L.Rows[0]["LeaveType"].ToString() == "ESI Leave")
                //                {
                //                    Leave = "P/ES";
                //                }
                //                else if (DT_L.Rows[0]["LeaveType"].ToString() == "COVID Leave")
                //                {
                //                    Leave = "P/CD";
                //                }
                //                else
                //                {
                //                    Leave = "P/LOP";
                //                }
                //            }
                //            else
                //            {
                //                if (DT_L.Rows[0]["LeaveType"].ToString() == "Earned Leave")
                //                {
                //                    Leave = "E/P";
                //                }
                //                else if (DT_L.Rows[0]["LeaveType"].ToString() == "Casual Leave")
                //                {
                //                    Leave = "CL/P";
                //                }
                //                else if (DT_L.Rows[0]["LeaveType"].ToString() == "Compensation Holiday")
                //                {
                //                    Leave = "CH/P";
                //                }
                //                else if (DT_L.Rows[0]["LeaveType"].ToString() == "ESI Leave")
                //                {
                //                    Leave = "ES/P";
                //                }
                //                else if (DT_L.Rows[0]["LeaveType"].ToString() == "COVID Leave")
                //                {
                //                    Leave = "CD/P";
                //                }
                //                else
                //                {
                //                    Leave = "LOP/P";
                //                }
                //            }
                //        }
                //    }
                //    else
                //    {
                //        Leave = DT_L.Rows[0]["LeaveType"].ToString();
                //    }
                //}

                //Get Lunch IN Query
                SSQL = "Select Convert(Time,TimeIN,103) as TimeIN from LogTime_IN where CompCOde='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And MachineID='" + dt.Rows[i]["MachineID_Encrypt"].ToString() + "'";
                SSQL = SSQL + " And TimeIN >= '" + Convert.ToDateTime(dt.Rows[i]["Date"].ToString()).ToString("yyyy-MM-dd") + " 12:00" + "'";
                SSQL = SSQL + " And TimeIN <= '" + Convert.ToDateTime(dt.Rows[i]["Date"].ToString()).ToString("yyyy-MM-dd") + " 15:00" + "'";
                DT = objdata.RptEmployeeMultipleDetails(SSQL);
                if (DT.Rows.Count != 0)
                {
                    LunchIN = Convert.ToDateTime(DT.Rows[0]["TimeIN"].ToString()).ToString("hh:mm tt");
                }
                else
                {
                    LunchIN = "";
                }

                //Get Lunch OUT Query
                SSQL = "Select Convert(Time,TimeOUT,103) as TimeOUT  from LogTime_OUT where CompCOde='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And MachineID='" + dt.Rows[i]["MachineID_Encrypt"].ToString() + "'";
                SSQL = SSQL + " And TimeOUT >= '" + Convert.ToDateTime(dt.Rows[i]["Date"].ToString()).ToString("yyyy-MM-dd") + " 12:00" + "'";
                SSQL = SSQL + " And TimeOUT <= '" + Convert.ToDateTime(dt.Rows[i]["Date"].ToString()).ToString("yyyy-MM-dd") + " 15:00" + "'";
                DT = objdata.RptEmployeeMultipleDetails(SSQL);
                if (DT.Rows.Count != 0)
                {
                    LunchOUT = Convert.ToDateTime(DT.Rows[0]["TimeOUT"].ToString()).ToString("hh:mm tt");
                }
                else
                {
                    LunchOUT = "";
                }

                AutoDataTable.NewRow();
                AutoDataTable.Rows.Add();

                AutoDataTable.Rows[AutoDataTable.Rows.Count - 1]["Sno"] = AutoDataTable.Rows.Count;
                AutoDataTable.Rows[AutoDataTable.Rows.Count - 1]["Days"] = dt.Rows[i]["Days"].ToString();
                AutoDataTable.Rows[AutoDataTable.Rows.Count - 1]["Date"] = dt.Rows[i]["Date"].ToString();
                AutoDataTable.Rows[AutoDataTable.Rows.Count - 1]["Shift"] = dt.Rows[i]["ShiftType"].ToString();
                AutoDataTable.Rows[AutoDataTable.Rows.Count - 1]["IN"] = dt.Rows[i]["IN"].ToString();
                AutoDataTable.Rows[AutoDataTable.Rows.Count - 1]["LunchIn"] = LunchOUT; //dt.Rows[i]["LunchIn"].ToString();
                AutoDataTable.Rows[AutoDataTable.Rows.Count - 1]["LunchOut"] = LunchIN;// dt.Rows[i]["LunchOut"].ToString();
                AutoDataTable.Rows[AutoDataTable.Rows.Count - 1]["OUT"] = dt.Rows[i]["OUT"].ToString();
                AutoDataTable.Rows[AutoDataTable.Rows.Count - 1]["LateHrs"] = LateHrs;
                AutoDataTable.Rows[AutoDataTable.Rows.Count - 1]["TotalHrs"] = dt.Rows[i]["TotalHrs"].ToString();
                AutoDataTable.Rows[AutoDataTable.Rows.Count - 1]["OTApproval"] = OT_Approval;
                AutoDataTable.Rows[AutoDataTable.Rows.Count - 1]["EarlyOut"] = EarlyOut;
                AutoDataTable.Rows[AutoDataTable.Rows.Count - 1]["Hrs"] = Hrs;

                //status Column get in logtime_days
                DataTable DT_Stat = new DataTable();
                SSQL = "Select Attn_Status from Logtime_Days where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' And MachineID='" + dt.Rows[i]["TokenNo"].ToString() + "'";
                SSQL = SSQL + " and Convert(datetime,Attn_Date,103)=Convert(datetime,'" + dt.Rows[i]["Date"].ToString() + "',103)";
                DT_Stat = objdata.RptEmployeeMultipleDetails(SSQL);
                if (DT_Stat.Rows.Count != 0)
                {
                    AutoDataTable.Rows[AutoDataTable.Rows.Count - 1]["Status"] = DT_Stat.Rows[0]["Attn_Status"].ToString();
                }
                else
                {
                    AutoDataTable.Rows[AutoDataTable.Rows.Count - 1]["Status"] = "";
                }

                //if (NFH_DT.Rows.Count != 0)
                //{
                //    AutoDataTable.Rows[AutoDataTable.Rows.Count - 1]["Status"] = H_type;
                //}
                //else if (DT_L.Rows.Count != 0)
                //{
                //    AutoDataTable.Rows[AutoDataTable.Rows.Count - 1]["Status"] = Leave;
                //}
                //else if (OD_P.Rows.Count != 0)
                //{
                //    AutoDataTable.Rows[AutoDataTable.Rows.Count - 1]["Status"] = ODTime;
                //}
                //else if (PP_P.Rows.Count != 0)
                //{
                //    AutoDataTable.Rows[AutoDataTable.Rows.Count - 1]["Status"] = ODDay;
                //}
                //else if (dt.Rows[i]["Days"].ToString() == "Sunday")
                //{
                //    AutoDataTable.Rows[AutoDataTable.Rows.Count - 1]["Status"] = "Weekly Off";
                //}
                //else
                //{
                //    AutoDataTable.Rows[AutoDataTable.Rows.Count - 1]["Status"] = dt.Rows[i]["Status"].ToString();
                //}

            }

            if (dt.Rows.Count <= 0)
            {

                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('No Records Found')", true);
            }
            Repeater2.DataSource = AutoDataTable;
            Repeater2.DataBind();

            ViewState["ItemTable"] = Repeater2.DataSource;
        }
    }

    protected void btnGetAttendace_Click(object sender, EventArgs e)
    {
        Load_TwoDates();
        bool ErrFlag = false;
        //if (txtfromDate.Text == "")
        //{
        //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('Please Select the from date properly')", true);
        //    ErrFlag = true;
        //    return;

        //}
        //if (txtTodate.Text == "")
        //{
        //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('Please Select the from to properly')", true);
        //    ErrFlag = true;
        //    return;

        //}
        if (!ErrFlag)
        {
            GetAttendance(txtfromDate.Text, txtTodate.Text);
        }
        Load_OLD_data();
    }

    private void Initial_Data_Referesh()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add(new DataColumn("Days", typeof(string)));
        dt.Columns.Add(new DataColumn("Date", typeof(string)));
        dt.Columns.Add(new DataColumn("Shift", typeof(string)));
        dt.Columns.Add(new DataColumn("IN", typeof(string)));
        dt.Columns.Add(new DataColumn("LunchIn", typeof(string)));

        dt.Columns.Add(new DataColumn("LunchOut", typeof(string)));
        dt.Columns.Add(new DataColumn("OUT", typeof(string)));
        dt.Columns.Add(new DataColumn("LateHrs", typeof(string)));
        dt.Columns.Add(new DataColumn("EarlyOut", typeof(string)));
        dt.Columns.Add(new DataColumn("TotalHrs", typeof(string)));
        dt.Columns.Add(new DataColumn("OTApproval", typeof(string)));
        dt.Columns.Add(new DataColumn("Hrs", typeof(string)));
        dt.Columns.Add(new DataColumn("Status", typeof(string)));

        Repeater2.DataSource = dt;
        Repeater2.DataBind();
        ViewState["ItemTable"] = Repeater2.DataSource;

        //dt = Repeater1.DataSource;
    }

    private void Load_OLD_data()
    {
        DataTable dt = new DataTable();
        dt = (DataTable)ViewState["ItemTable"];
        Repeater2.DataSource = dt;
        Repeater2.DataBind();
    }
}