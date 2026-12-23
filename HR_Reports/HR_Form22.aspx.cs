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
using System.Security.Cryptography;
using System.Collections.Specialized;
using System.Data.SqlClient;
using System.Globalization;

public partial class HR_Reports_HR_Form22 : System.Web.UI.Page
{
    string SessionCompanyName;
    string SessionLocationName;
    string SessionAdmin;
    string SessionCcode;
    string SessionLcode;
    string SessionUserType;
    string Division;
    string Status;
    double Final_Count;
    string TokenNo;

    double Present_Count;
    double Absent_Count;
    decimal Fixed_Work_Days;
    decimal Month_WH_Count;
    double Present_WH_Count;
    double NFH_Days_Count;
    double NFH_Days_Present_Count;
    BALDataAccess objdata = new BALDataAccess();

    string SSQL = "";
    DataTable AutoDTable = new DataTable();
    DataTable mEmployeeDT = new DataTable();
    DataTable MEmployeeDS = new DataTable();
    DateTime date1;
    DateTime Date2 = new DateTime();
    int intK;
    string FromDate;
    string ToDate;
    string Date_Value_Str;
    string Date_value_str1;
    string[] Time_Minus_Value_Check;
    string WagesType;
    double leaveCount;
    string TempWages = "";
    string SessionUserType_1 = "";
    string Rpt_Type_Str = "Days";
    System.Web.UI.WebControls.DataGrid grid =
                            new System.Web.UI.WebControls.DataGrid();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Isadmin"] == null)
        {
            Response.Redirect("../Default.aspx");
            Response.Write("Your session expired");
        }
        else
        {

            if (!IsPostBack)
            {
                Page.Title = "PRECOT | FORM 22";
            }

            SessionCcode = Session["Ccode"].ToString();
            SessionLcode = Session["Lcode"].ToString();
            SessionUserType = Session["Isadmin"].ToString();
            Status = Request.QueryString["Status"].ToString();
            Division = Request.QueryString["Division"].ToString();
            TempWages = Request.QueryString["Wages"].ToString();
            WagesType = TempWages.Replace("_", "&");
            //WagesType = Request.QueryString["Wages"].ToString();
            TokenNo = Request.QueryString["TokenNo"].ToString();
            FromDate = Request.QueryString["FromDate"].ToString();
            ToDate = Request.QueryString["ToDate"].ToString();
            Rpt_Type_Str = Request.QueryString["Rpt_Type_Str"].ToString();
            SessionUserType_1 = SessionUserType;

            Between_Date_Query_Output();
        }
    }

    private void Between_Date_Query_Output()
    {
        try
        {
            string TableName = "";

            if (Status == "Pending")
            {
                TableName = "Employee_Mst_New_Emp";
            }

            else
            {
                TableName = "Employee_Mst";
            }

            double Total_Time_get;
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            DataTable mLocalDS = new DataTable();
            
            AutoDTable.Columns.Add("SNo");
            AutoDTable.Columns.Add("MachineID");
            AutoDTable.Columns.Add("FirstName");
            AutoDTable.Columns.Add("Gender");
            AutoDTable.Columns.Add("DeptName");
            AutoDTable.Columns.Add("Designation");
            AutoDTable.Columns.Add("DOJ");
            AutoDTable.Columns.Add("ESINo");
            AutoDTable.Columns.Add("PFNo");
            AutoDTable.Columns.Add("UAN");

            date1 = Convert.ToDateTime(FromDate);
            string dat = ToDate;
            Date2 = Convert.ToDateTime(dat);

            DateTime Query_Date_Check = new DateTime();
            DateTime DOJ_Date_Check_Emp = new DateTime();

            int daycount = (int)((Date2 - date1).TotalDays);
            int daysAdded = 0;
            string Query_header = "";
            string Query_Pivot = "";
            while (daycount >= 0)
            {
                DateTime dayy = Convert.ToDateTime(date1.AddDays(daysAdded).ToShortDateString());
                //string day1=string.Format("{MM/dd/yyyy}",date1.AddDays(daysAdded));
                AutoDTable.Columns.Add(Convert.ToString(dayy.Day.ToString()));

                if (daysAdded == 0)
                {
                    Query_header = "isnull([" + dayy.Day.ToString() + "],'A') as [" + dayy.Day.ToString() + "]";
                    Query_Pivot = "[" + dayy.Day.ToString() + "]";
                }
                else
                {
                    Query_header = Query_header + ",isnull([" + dayy.Day.ToString() + "],'A') as [" + dayy.Day.ToString() + "]";
                    Query_Pivot = Query_Pivot + ",[" + dayy.Day.ToString() + "]";
                }
                daycount -= 1;
                daysAdded += 1;
            }

            AutoDTable.Columns.Add("P");
            AutoDTable.Columns.Add("Pay_Leave");


            string query = "";

            query = "Select Gender,DOJ,Designation,PFNo,ESINo,UAN,DeptName,MachineID,ExistingCode,FirstName,CatName[Category],Wages,SubSection_Name[SubCategory],WeekOff," + Query_header + " from ( ";
            query = query + " Select EM.Gender,Convert(varchar(20),EM.DOJ,103) as DOJ,EM.Designation,EM.PFNo,EM.ESINo,EM.UAN,EM.DeptName,EM.MachineID,EM.ExistingCode,EM.FirstName,EM.CatName,EM.Wages,EM.SubSection_Name,EM.WeekOff,";
            query = query + " DATENAME(dd, Attn_Date) as Day_V,isnull(LD.Attn_Status,'')[Presents] From LogTime_Days LD  ";

            //query = query + " (Case when EM.DOJ > LD.Attn_Date then '' when Datename(weekday,LD.Attn_Date)=EM.WeekOff then (CASE WHEN LD.Present = 1.0 THEN 'WH/X' WHEN LD.Present = 0.5 THEN 'WH/H' else 'WH/A' End) ";
            //query = query + " else (CASE WHEN LD.Present = 1.0 THEN 'X' WHEN LD.Present = 0.5 THEN 'H' else 'A' End) end) as Presents ";

            query = query + " Inner join " + TableName + " EM on EM.LocCode=LD.LocCode And EM.CompCode=LD.CompCode And EM.ExistingCode=LD.ExistingCode ";
            query = query + " Where LD.LocCode='" + SessionLcode + "' ";
            query = query + " And CONVERT(datetime,LD.Attn_Date,103) >= CONVERT(datetime,'" + FromDate + "',103) ";
            query = query + " And CONVERT(datetime,LD.Attn_Date,103) <= CONVERT(datetime,'" + ToDate + "',103) ";

            

            if (TokenNo != "")
            {
                query = query + " And LD.ExistingCode='" + TokenNo + "' And EM.ExistingCode='" + TokenNo + "'";
            }

            if (WagesType != "-Select-")
            {
                query = query + " And EM.Wages='" + WagesType + "'";
                query = query + " And LD.Wages='" + WagesType + "'";
            }

            if (Division != "-Select-")
            {
                query = query + " And EM.Division = '" + Division + "'";
            }

            query = query + " And EM.LocCode='" + SessionLcode + "') as CV ";
            query = query + " pivot (max (Presents) for Day_V in (" + Query_Pivot + ")) as AvgIncomePerDay ";
            query = query + " order by ExistingCode Asc";

            dt = objdata.RptEmployeeMultipleDetails(query);


           

            for (int i = 0; i < dt.Rows.Count; i++)
            {

                AutoDTable.NewRow();
                AutoDTable.Rows.Add();

                string MachineID = dt.Rows[i]["MachineID"].ToString();
                int DT_Row = AutoDTable.Rows.Count - 1;
                AutoDTable.Rows[DT_Row]["SNo"] = (Convert.ToDecimal(i) + Convert.ToDecimal(1)).ToString();

                AutoDTable.Rows[DT_Row]["MachineID"] = dt.Rows[i]["MachineID"].ToString();
                AutoDTable.Rows[DT_Row]["FirstName"] = dt.Rows[i]["FirstName"].ToString();
                AutoDTable.Rows[DT_Row]["Gender"] = dt.Rows[i]["Gender"].ToString();
                AutoDTable.Rows[DT_Row]["DeptName"] = dt.Rows[i]["DeptName"].ToString();
                AutoDTable.Rows[DT_Row]["Designation"] = dt.Rows[i]["Designation"].ToString();
                AutoDTable.Rows[DT_Row]["DOJ"] = dt.Rows[i]["DOJ"].ToString();
                AutoDTable.Rows[DT_Row]["ESINo"] = dt.Rows[i]["ESINo"].ToString();
                AutoDTable.Rows[DT_Row]["PFNo"] = dt.Rows[i]["PFNo"].ToString();
                AutoDTable.Rows[DT_Row]["UAN"] = dt.Rows[i]["UAN"].ToString();
                
                daycount = (int)((Date2 - date1).TotalDays);
                daysAdded = 0;

                while (daycount >= 0)
                {
                    DateTime dayy = Convert.ToDateTime(date1.AddDays(daysAdded).ToShortDateString());
                    AutoDTable.Rows[DT_Row]["" + dayy.Day.ToString() + ""] = dt.Rows[i]["" + dayy.Day.ToString() + ""].ToString();

                    daycount -= 1;
                    daysAdded += 1;
                }

                //Summary Details

                //Total Present

                DataTable DT_P = new DataTable();


                if (dt.Rows[i]["Category"].ToString().ToUpper() == "STAFF" || dt.Rows[i]["Category"].ToString().ToUpper() == "A1")
                {

                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName='STAFF' ";
                    SSQL = SSQL + " And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'  ";
                    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_P.Rows.Count > 0)
                    {
                        AutoDTable.Rows[DT_Row]["P"] = DT_P.Rows[0]["Present"].ToString();
                    }
                    else
                    {
                        AutoDTable.Rows[DT_Row]["P"] = "0.00";
                    }

                   
                }
                else
                {
                    string FD_P = "0";
                    string HD_P = "0";

                    //Full Day Present   

                    SSQL = " Select isnull(Sum(Present),0)[Present] From LogTime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                    SSQL = SSQL + " And A.Present=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103) ";

                    DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_P.Rows.Count > 0)
                    {
                        FD_P = DT_P.Rows[0]["Present"].ToString();
                    }

                    //Half Day Present   

                    SSQL = " Select isnull(LEFT(Days, CHARINDEX('.', Days)-1) + cast(('0.' + convert(Varchar(20), cast((Case when Hrs > LEFT(Days, CHARINDEX('.', Days)-1) * 8  ";
                    SSQL = SSQL + " Then Hrs - LEFT(Days, CHARINDEX('.', Days)-1) * 8 else 0 end) as int))) as decimal(18,1)),0)[Present],";
                    SSQL = SSQL + " isnull(LEFT(Days, CHARINDEX('.', Days)-1),0) [RD_Day] From (";

                    SSQL = SSQL + " Select Sum(A.Total_Hrs) Hrs, cast((Sum(A.Total_Hrs)/8) as decimal(18,2)) as Days from Logtime_Days A ";
                    SSQL = SSQL + " Inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode ";
                    SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + SessionLcode + "' and B.CatName!='STAFF' ";
                    SSQL = SSQL + " And A.Present!=1 And A.ExistingCode='" + dt.Rows[i]["ExistingCode"].ToString() + "'";
                    SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) >= CONVERT(datetime,'" + FromDate + "',103) ";
                    SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) <= CONVERT(datetime,'" + ToDate + "',103)) as P ";

                    DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                    if (DT_P.Rows.Count > 0)
                    {
                        HD_P = DT_P.Rows[0]["Present"].ToString();
                    }


                    AutoDTable.Rows[DT_Row]["P"] = (Convert.ToDecimal(FD_P) + Convert.ToDecimal(HD_P)).ToString();
                    
                }

                //Get Paid_Leave
                DataTable DT_P_L = new DataTable();

                SSQL = "Select Isnull(SUM(Cast(TotalDays as decimal(18,2))),'0.00')[LeaveDays] from Leave_Register_Mst";
                SSQL = SSQL + " Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And LeaveStatus='3'";
                SSQL = SSQL + " And EmpNo='" + dt.Rows[i]["ExistingCode"].ToString() + "' and LOP in ('CL','EL','ALW','LTA','CO')";
                SSQL = SSQL + " And CONVERT(datetime,From_Date_Dt,105) >= CONVERT(datetime,'" + FromDate + "',103)";
                SSQL = SSQL + " And CONVERT(datetime, From_Date_Dt,105) <= CONVERT(datetime, '" + ToDate + "', 103)";
                SSQL = SSQL + " And CONVERT(datetime, To_Date_Dt,105) >= CONVERT(datetime, '" + FromDate + "', 103)";
                SSQL = SSQL + " And CONVERT(datetime, To_Date_Dt,105) <= CONVERT(datetime, '" + ToDate + "', 103)";
                DT_P_L = objdata.RptEmployeeMultipleDetails(SSQL);
                if (DT_P_L.Rows.Count !=0)
                {
                    AutoDTable.Rows[DT_Row]["Pay_Leave"] = DT_P_L.Rows[0]["LeaveDays"].ToString();
                }
                else
                {
                    AutoDTable.Rows[DT_Row]["Pay_Leave"] = "0";
                }
                

            }

            if (AutoDTable.Rows.Count != 0)
            {
                string Loc_Address1 = "";
                string Loc_Address2 = "";

                //get Location Add
                DataTable DT_LOC = new DataTable();

                SSQL = "Select * from LocationMst where Ccode='" + SessionCcode + "' And Lcode='" + SessionLcode + "'";
                DT_LOC = objdata.RptEmployeeMultipleDetails(SSQL);
                if (DT_LOC.Rows.Count !=0)
                {
                    Loc_Address1 = DT_LOC.Rows[0]["Add1"].ToString();
                    Loc_Address2 = DT_LOC.Rows[0]["Add2"].ToString();
                }

                DateTime Date11 = Convert.ToDateTime(FromDate);
                DateTime Date12 = Convert.ToDateTime(ToDate);
                string Month_Name = Date11.ToString("MMMM");
                string Year_Str = Date11.Year.ToString();
                int daycount1 = (int)((Date12 - Date11).TotalDays);
                int daysAdded1 = daycount1 + 1;

                grid.DataSource = AutoDTable;
                grid.DataBind();
                string attachment = "attachment;filename=Form22_" + DateTime.Now.ToString("mmss") + ".xls";
                Response.ClearContent();
                Response.AddHeader("content-disposition", attachment);
                Response.ContentType = "application/ms-excel";
                grid.HeaderStyle.Font.Bold = true;
                System.IO.StringWriter stw = new System.IO.StringWriter();
                HtmlTextWriter htextw = new HtmlTextWriter(stw);
                grid.RenderControl(htextw);

                Response.Write("<table><tr><td></td></tr></table>");

                Response.Write("<table border='1'><tr style=\"font-weight:bold;align='center'\"><td colspan='41' align='center'>FORM NO. 22</td></tr></table>");
                Response.Write("<table border='1'>");
                Response.Write("<tr style=\"align='center'\">");
                Response.Write("<td colspan='3' align='center'>Name and Address of the Factory/Establishment</td>");
                Response.Write("<td colspan='3' align='center'>Name and Address of the Principal Employer:</td>");
                Response.Write("<td colspan='16' align='center'>(See Rule 137)</td>");
                Response.Write("<td colspan='10' align='center'>Name and Address of the Contractor (if Any)</td>");
                Response.Write("<td colspan='9' align='center'>Place of work carried on</td>");
                Response.Write("</tr>");

                Response.Write("<tr style=\"font-weight:bold;align='center'\">");
                Response.Write("<td colspan='3' align='center' rowspan='2'>" + Loc_Address1 + "</br> " + Loc_Address2 + "</td>");
                Response.Write("<td colspan='3' align='center' rowspan='2'>" + Loc_Address1 + "</br> " + Loc_Address2 + "</td>");

                Response.Write("<td colspan='16' align='center' rowspan='2'>");
                Response.Write("<table border='1'>");
                Response.Write("<tr style=\"font-weight:bold;align='center'\">");
                Response.Write("<td colspan='16' align='center'>MUSTER ROLL CUM REGISTER OF WAGE / SALARY</td>");
                Response.Write("</tr>");
                Response.Write("<tr style=\"font-weight:bold;align='center'\">");
                Response.Write("<td colspan='16' align='center'>For the month of ........." + Month_Name + ".....Year......" + Year_Str + "..........</td>");
                Response.Write("</tr>");
                Response.Write("</table>");
                Response.Write("</td>");

                Response.Write("<td colspan='10' align='center' rowspan='2'></td>");
                Response.Write("<td colspan='9' align='center' rowspan='2'></td>");
                Response.Write("</tr>");
                Response.Write("<t/r>");
                Response.Write("</table>");

                Response.Write("<table border='1'>");
                Response.Write("<tr>");
                Response.Write("<td rowspan='2'>Sl No</td>");
                Response.Write("<td rowspan='2'>EMP No.</td>");
                Response.Write("<td rowspan='2'>Name of the employee Father / Hunsband' Name</td>");
                Response.Write("<td rowspan='2'>SEX M/F</td>");
                Response.Write("<td rowspan='2'>EMP No.</td>");
                Response.Write("<td rowspan='2'>SAP Code</td>");
                Response.Write("<td rowspan='2'>Desgn / Dept</td>");
                Response.Write("<td rowspan='2'>Date of Joining</td>");
                Response.Write("<td rowspan='2'>ESINo / PFNo</td>");
                Response.Write("<td rowspan='2'>UAN NO</td>");

                Response.Write("<td colspan='" + daysAdded1.ToString() + "' rowspan='2'>");
                Response.Write("<table border='1'>");
                Response.Write("<tr>");
                Response.Write("<td colspan='" + daysAdded1.ToString() + "' align='center'>ATTENDANCE</td>");
                Response.Write("</tr>");
                Response.Write("<tr>");
                for (int i = 1; i <= daysAdded1; i++)
                {
                    Response.Write("<td>" + i.ToString() + "</td>");
                }                
                Response.Write("</tr>");
                Response.Write("</table>");
                Response.Write("</td>");

                Response.Write("<td rowspan='2'>No. of Payable Days</td>");

                Response.Write("</tr>");
                Response.Write("</table>");

                //Value Fill
                Response.Write("<table border='1'>");
                for (int i = 0; i < AutoDTable.Rows.Count; i++)
                {
                    string Gender_str = "";
                    string Total_Paid_Leave = "0";

                    Total_Paid_Leave = (Convert.ToDecimal(AutoDTable.Rows[i]["P"].ToString()) + Convert.ToDecimal(AutoDTable.Rows[i]["Pay_Leave"].ToString())).ToString();

                    Response.Write("<tr>");
                    Response.Write("<td>" + (Convert.ToDecimal(i) + Convert.ToDecimal(1)).ToString() + "</td>");
                    Response.Write("<td>" + AutoDTable.Rows[i]["MachineID"].ToString() + "</td>");
                    Response.Write("<td>" + AutoDTable.Rows[i]["FirstName"].ToString() + "</td>");
                    if (AutoDTable.Rows[i]["Gender"].ToString().ToUpper() == "Male".ToString().ToUpper())
                    {
                        Gender_str = "M";
                    }
                    if (AutoDTable.Rows[i]["Gender"].ToString().ToUpper() == "Female".ToString().ToUpper())
                    {
                        Gender_str = "F";
                    }
                    Response.Write("<td>" + Gender_str + "</td>");
                    Response.Write("<td>" + AutoDTable.Rows[i]["MachineID"].ToString() + "</td>");
                    Response.Write("<td>" + AutoDTable.Rows[i]["MachineID"].ToString() + "</td>");
                    Response.Write("<td>" + AutoDTable.Rows[i]["Designation"].ToString() + " " + AutoDTable.Rows[i]["DeptName"].ToString() + "</td>");
                    Response.Write("<td>" + AutoDTable.Rows[i]["DOJ"].ToString() + "</td>");
                    Response.Write("<td>" + AutoDTable.Rows[i]["ESINo"].ToString() + " / " + AutoDTable.Rows[i]["PFNo"].ToString() + "</td>");
                    Response.Write("<td>" + AutoDTable.Rows[i]["UAN"].ToString() + "</td>");

                    for (int k = 1; k <= daysAdded1; k++)
                    {
                        Response.Write("<td>" + AutoDTable.Rows[i][k.ToString()].ToString() + "</td>");
                    }
                    Response.Write("<td>" + Total_Paid_Leave + "</td>");
                    Response.Write("</tr>");
                }
                Response.Write("</table>");



                //Response.Write(stw.ToString());




                Response.End();
                Response.Clear();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('No More Records..');", true);
            }
        }
        catch (Exception ex)
        {

        }
    }
}