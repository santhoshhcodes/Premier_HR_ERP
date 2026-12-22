
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Security.Cryptography;
using System.Collections.Specialized;
using System.Text;
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;
using System.IO;
using System.Configuration;
using System.Data.SqlClient;
using OfficeOpenXml;
using OfficeOpenXml.Style;

using Altius.BusinessAccessLayer.BALDataAccess;
using System.Net.Mail;
using System.Drawing;

public partial class All_Unit_Emp_Man_Hours_Send_Mail : System.Web.UI.Page
{
    string SSQL = "";
    BALDataAccess objdata = new BALDataAccess();
    ReportDocument RD_Report = new ReportDocument();
    TransactionNoGenerate CommonClass_Function = new TransactionNoGenerate();
    string SessionCcode;
    string SessionLcode;
    string SessionUserID;
    string SessionUserName;
    string SessionEnquiryNo;
    string SessionFinYearCode;
    string SessionFinYearVal;
    bool Errflag;

    DataTable DT = new DataTable();
    string TransNo = "";
    string RptName = "";
    string Report_Shift_Name = "";
    string Report_Shift_Type = "";
    string Report_Shift_From_Time = "00:00";
    string Report_Shift_To_Time = "00:00";

    string Report_Shift_BRK_From_Time = "00:00";
    string Report_Shift_BRK_To_Time = "00:00";

    string Break_Date = "";

    string Break_Out_From_Time = "00:00";
    string Break_Out_To_Time = "00:00";
    string Break_In_From_Time = "00:00";
    string Break_In_To_Time = "00:00";

    string Report_ToAddress = "";
    string Report_CC_Address = "";
    string Report_BCC_Address = "";
    string Report_Subject = "";
    string Report_Date_Str = "";
    string Report_Date_Str1 = "";

    List<byte[]> All_Module_Report_files_Add = new List<byte[]>();
    List<byte[]> All_Module_Report_files_Add_Fabric = new List<byte[]>();
    string Attach_File_Name = "";
    string Attach_File_Name_Fabric = "";

    string Prev_Month_From_Date = "";
    string Prev_Month_To_Date = "";
    string Prev_Month_Name = "";
    string Curt_Month_Name = "";
    string Report_ToDate_Str = "";
    string Report_FromDate_Str = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        string query = "";
        DataTable DT_SH = new DataTable();
        DataTable DT_Comm = new DataTable();
        SessionCcode = "PRECOT";
        query = "SELECT Convert(varchar(20), DATEADD(DAY, -1, GETDATE()),103) AS Report_From_Date";
        DT_SH = objdata.RptEmployeeMultipleDetails(query);
        if (DT_SH.Rows.Count != 0)
        {
            Report_FromDate_Str = DT_SH.Rows[0]["Report_From_Date"].ToString();
            Report_ToDate_Str = DT_SH.Rows[0]["Report_From_Date"].ToString();

            SSQL = "SELECT Convert(varchar(20), DATEADD(DAY, -1, convert(date,'" + Report_FromDate_Str + "',103)),103) AS Prev_Date";
            DT_Comm = objdata.RptEmployeeMultipleDetails(SSQL);
            if (DT_Comm.Rows.Count != 0)
            {
                Prev_Month_From_Date = DT_Comm.Rows[0]["Prev_Date"].ToString();
                Prev_Month_To_Date = DT_Comm.Rows[0]["Prev_Date"].ToString();
                Prev_Month_Name = DT_Comm.Rows[0]["Prev_Date"].ToString();
                Curt_Month_Name = Report_FromDate_Str;

                All_Unit_Emp_Total_Work_Hours_Mail();
            }

            ClientScript.RegisterStartupScript(typeof(Page), "closePage", "window.close();", true);
        }
    }

    private void All_Unit_Emp_Total_Work_Hours_Mail()
    {
        try
        {
            DataGrid GvExcel = new DataGrid();
            DataTable DT_Unit = new DataTable();
            DataTable DT_Comm = new DataTable();
            //Worker Process Start
            //Get Location Name Add
            SSQL = "Select * from (";
            SSQL = SSQL + " Select 2 as S_No, LocCode from Location_Mst where LocCode <> 'PRECOT - CO' And LocCode <> 'PRECOT - H'";
            SSQL = SSQL + " ) as P";
            SSQL = SSQL + " Order by S_No,LocCode Asc";
            DT_Unit = objdata.RptEmployeeMultipleDetails(SSQL);

            if (DT_Unit.Rows.Count > 0)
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

                        var centerCheck = facilityWorksheet.Cells["A1:J21"];
                        centerCheck.StyleName = "Center";

                        facilityWorksheet.Cells["A1:J1"].Merge = true;
                        facilityWorksheet.Cells["A1:J1"].Value = "PREMIER LIMITED";
                        facilityWorksheet.Cells["A1:J1"].Style.Font.Bold = true;
                        facilityWorksheet.Cells["A1:J1"].StyleName = "Center";

                        //facilityWorksheet.Cells["A2"].Value = "Shift IN Time Report Details";
                        facilityWorksheet.Cells["A2:J2"].Merge = true;
                        facilityWorksheet.Cells["A2:J2"].Value = "WORKER - TOTAL MAN HOURS AND MAN DAYS :: PERIOD - " + Prev_Month_Name.ToUpper() + " TO " + Curt_Month_Name.ToUpper();
                        facilityWorksheet.Cells["A2:J2"].Style.Font.Bold = true;
                        facilityWorksheet.Cells["A2:J2"].StyleName = "Center";

                        facilityWorksheet.Cells["A3:A4"].Merge = true;
                        facilityWorksheet.Cells["A3:A4"].Value = "S.NO";
                        facilityWorksheet.Cells["A3:A4"].Style.Font.Bold = true;
                        facilityWorksheet.Cells["A3:A4"].StyleName = "Center";

                        facilityWorksheet.Cells["B3:B4"].Merge = true;
                        facilityWorksheet.Cells["B3:B4"].Value = "UNIT NAME";
                        facilityWorksheet.Cells["B3:B4"].Style.Font.Bold = true;
                        facilityWorksheet.Cells["B3:B4"].StyleName = "Center";

                        facilityWorksheet.Cells["C3:E3"].Merge = true;
                        facilityWorksheet.Cells["C3:E3"].Value = Prev_Month_Name.ToUpper();
                        facilityWorksheet.Cells["C3:E3"].Style.Font.Bold = true;
                        facilityWorksheet.Cells["C3:E3"].StyleName = "Center";

                        facilityWorksheet.Cells["F3:H3"].Merge = true;
                        facilityWorksheet.Cells["F3:H3"].Value = Curt_Month_Name.ToUpper();
                        facilityWorksheet.Cells["F3:H3"].Style.Font.Bold = true;
                        facilityWorksheet.Cells["F3:H3"].StyleName = "Center";

                        facilityWorksheet.Cells["I3:J3"].Merge = true;
                        facilityWorksheet.Cells["I3:J3"].Value = "DIFFERENCE (+ OR -)";
                        facilityWorksheet.Cells["I3:J3"].Style.Font.Bold = true;
                        facilityWorksheet.Cells["I3:J3"].StyleName = "Center";

                        facilityWorksheet.Cells["C4:C4"].Merge = true;
                        facilityWorksheet.Cells["C4:C4"].Value = "ONROLL STRENGTH";
                        facilityWorksheet.Cells["C4:C4"].Style.Font.Bold = true;
                        facilityWorksheet.Cells["C4:C4"].StyleName = "Center";

                        facilityWorksheet.Cells["D4:D4"].Merge = true;
                        facilityWorksheet.Cells["D4:D4"].Value = "MAN HOURS";
                        facilityWorksheet.Cells["D4:D4"].Style.Font.Bold = true;
                        facilityWorksheet.Cells["D4:D4"].StyleName = "Center";

                        facilityWorksheet.Cells["E4:E4"].Merge = true;
                        facilityWorksheet.Cells["E4:E4"].Value = "MAN DAYS";
                        facilityWorksheet.Cells["E4:E4"].Style.Font.Bold = true;
                        facilityWorksheet.Cells["E4:E4"].StyleName = "Center";

                        facilityWorksheet.Cells["F4:F4"].Merge = true;
                        facilityWorksheet.Cells["F4:F4"].Value = "ONROLL STRENGTH";
                        facilityWorksheet.Cells["F4:F4"].Style.Font.Bold = true;
                        facilityWorksheet.Cells["F4:F4"].StyleName = "Center";

                        facilityWorksheet.Cells["G4:G4"].Merge = true;
                        facilityWorksheet.Cells["G4:G4"].Value = "MAN HOURS";
                        facilityWorksheet.Cells["G4:G4"].Style.Font.Bold = true;
                        facilityWorksheet.Cells["G4:G4"].StyleName = "Center";

                        facilityWorksheet.Cells["H4:H4"].Merge = true;
                        facilityWorksheet.Cells["H4:H4"].Value = "MAN DAYS";
                        facilityWorksheet.Cells["H4:H4"].Style.Font.Bold = true;
                        facilityWorksheet.Cells["H4:H4"].StyleName = "Center";

                        facilityWorksheet.Cells["I4:I4"].Merge = true;
                        facilityWorksheet.Cells["I4:I4"].Value = "MAN HOURS";
                        facilityWorksheet.Cells["I4:I4"].Style.Font.Bold = true;
                        facilityWorksheet.Cells["I4:I4"].StyleName = "Center";

                        facilityWorksheet.Cells["J4:J4"].Merge = true;
                        facilityWorksheet.Cells["J4:J4"].Value = "MAN DAYS";
                        facilityWorksheet.Cells["J4:J4"].Style.Font.Bold = true;
                        facilityWorksheet.Cells["J4:J4"].StyleName = "Center";
                        string Start_Row_No = "5";
                        for (int i = 0; i < DT_Unit.Rows.Count; i++)
                        {
                            DataTable DT_OnRoll = new DataTable();
                            //Prev Month Roll
                            SSQL = " Select isnull(Sum(Prev_On_Roll_St),0) as Prev_On_Roll_St,isnull(Sum(Curt_On_Roll_St),0) as Curt_On_Roll_St from (";
                            SSQL = SSQL + " Select isnull(Sum(DOJ_Total_St) - Sum(Left_St), 0) as Prev_On_Roll_St,'0' as Curt_On_Roll_St from(";
                            SSQL = SSQL + " Select Count(ExistingCode) as DOJ_Total_St, '0' as Left_St from Employee_Mst where CompCode = '" + SessionCcode + "' And LocCode = '" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
                            SSQL = SSQL + " And Convert(Date, DOJ, 103) <= Convert(Date, '" + Prev_Month_To_Date + "', 103)";
                            SSQL = SSQL + " And CatName in ('WORKER')";
                            SSQL = SSQL + " union all";
                            SSQL = SSQL + " Select '0' as DOJ_Total_St, Count(ExistingCode) as Left_St from Employee_Mst where CompCode = '" + SessionCcode + "' And LocCode = '" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
                            SSQL = SSQL + " And Convert(Date, DOJ,103) <= Convert(Date, '" + Prev_Month_To_Date + "', 103)";
                            SSQL = SSQL + " And CatName in ('WORKER')";
                            SSQL = SSQL + " and convert(datetime, DOR,103) <= convert(datetime, '" + Prev_Month_To_Date + "', 103) And isActive = 'No'";
                            SSQL = SSQL + " ) as V";
                            SSQL = SSQL + " Union All";
                            //Current Month
                            SSQL = SSQL + " Select '0' as Prev_On_Roll_St,isnull(Sum(DOJ_Total_St) - Sum(Left_St), 0) as Curt_On_Roll_St from(";
                            SSQL = SSQL + " Select Count(ExistingCode) as DOJ_Total_St, '0' as Left_St from Employee_Mst where CompCode = '" + SessionCcode + "' And LocCode = '" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
                            SSQL = SSQL + " And Convert(Date, DOJ, 103) <= Convert(Date, '" + Report_ToDate_Str + "', 103)";
                            SSQL = SSQL + " And CatName in ('WORKER')";
                            SSQL = SSQL + " union all";
                            SSQL = SSQL + " Select '0' as DOJ_Total_St, Count(ExistingCode) as Left_St from Employee_Mst where CompCode = '" + SessionCcode + "' And LocCode = '" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
                            SSQL = SSQL + " And Convert(Date, DOJ,103) <= Convert(Date, '" + Report_ToDate_Str + "', 103)";
                            SSQL = SSQL + " And CatName in ('WORKER')";
                            SSQL = SSQL + " and convert(datetime, DOR,103) <= convert(datetime, '" + Report_ToDate_Str + "', 103) And isActive = 'No'";
                            SSQL = SSQL + " ) as V";
                            SSQL = SSQL + " ) as H";
                            DT_OnRoll = objdata.RptEmployeeMultipleDetails(SSQL);


                            //Get Result Worker
                            SSQL = "Select isnull(Sum(Prev_Month_W_hrs),0) as Prev_Month_W_hrs,isnull(Sum(Prev_Month_W_Days),0) as Prev_Month_W_Days,";
                            SSQL = SSQL + " isnull(Sum(Cur_M_W_hrs),0) as Cur_M_W_hrs,isnull(sum(Cur_M_W_Days),0) as Cur_M_W_Days,isnull(Sum(Cur_M_W_hrs),0) - isnull(Sum(Prev_Month_W_hrs),0) as Diff_W_Hrs,";
                            SSQL = SSQL + " isnull(Sum(Cur_M_W_Days),0) - isnull(Sum(Prev_Month_W_Days),0) as Diff_M_Hrs from (";
                            SSQL = SSQL + " Select Sum(cast(A.Total_Hrs as int)) as Prev_Month_W_hrs, Sum(A.Present) as Prev_Month_W_Days,";
                            SSQL = SSQL + " '0' as Cur_M_W_hrs,'0' as Cur_M_W_Days from Logtime_Days A";
                            SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode";
                            SSQL = SSQL + " where A.LocCode='" + DT_Unit.Rows[i]["LocCode"].ToString() + "' And B.LocCode='" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
                            SSQL = SSQL + " And B.CatName in ('WORKER')";
                            SSQL = SSQL + " And Convert(Date,A.Attn_Date,103) >= Convert(Date,'" + Prev_Month_From_Date + "',103)";
                            SSQL = SSQL + " And Convert(Date,A.Attn_Date,103) <= Convert(Date,'" + Prev_Month_To_Date + "',103) And A.Present <> 0";
                            SSQL = SSQL + " union all";
                            SSQL = SSQL + " Select '0' as Prev_Month_W_hrs,'0' as Prev_Month_W_Days, Sum(cast(A.Total_Hrs as int)) as Cur_M_W_hrs, ";
                            SSQL = SSQL + " Sum(A.Present) as Cur_M_W_Days from Logtime_Days A";
                            SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode";
                            SSQL = SSQL + " where A.LocCode='" + DT_Unit.Rows[i]["LocCode"].ToString() + "' And B.LocCode='" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
                            SSQL = SSQL + " And B.CatName in ('WORKER')";
                            SSQL = SSQL + " And Convert(Date,A.Attn_Date,103) >= Convert(Date,'" + Report_FromDate_Str + "',103)";
                            SSQL = SSQL + " And Convert(Date,A.Attn_Date,103) <= Convert(Date,'" + Report_ToDate_Str + "',103) And A.Present <> 0";
                            SSQL = SSQL + " ) as P";
                            DT_Comm = objdata.RptEmployeeMultipleDetails(SSQL);
                            if (DT_Comm.Rows.Count != 0)
                            {
                                if (i == 0)
                                {
                                    Start_Row_No = (Convert.ToDecimal(Start_Row_No) + Convert.ToDecimal(i)).ToString();
                                }
                                else
                                {
                                    Start_Row_No = (Convert.ToDecimal(Start_Row_No) + Convert.ToDecimal(1)).ToString();
                                }
                                string Prev_OnRoll_St = "0";
                                string Curt_OnRoll_St = "0";
                                string Diff_OnRoll_St = "0";
                                if (DT_OnRoll.Rows.Count != 0)
                                {
                                    Prev_OnRoll_St = DT_OnRoll.Rows[0]["Prev_On_Roll_St"].ToString();
                                    Curt_OnRoll_St = DT_OnRoll.Rows[0]["Curt_On_Roll_St"].ToString();
                                }
                                Diff_OnRoll_St = (Convert.ToDecimal(Curt_OnRoll_St) - Convert.ToDecimal(Prev_OnRoll_St)).ToString();

                                facilityWorksheet.Cells["A" + Start_Row_No + ":A" + Start_Row_No].Value = (Convert.ToDecimal(i) + Convert.ToDecimal(1)).ToString();
                                facilityWorksheet.Cells["B" + Start_Row_No + ":B" + Start_Row_No].Value = DT_Unit.Rows[i]["LocCode"].ToString();
                                facilityWorksheet.Cells["C" + Start_Row_No + ":C" + Start_Row_No].Value = Prev_OnRoll_St;
                                facilityWorksheet.Cells["D" + Start_Row_No + ":D" + Start_Row_No].Value = DT_Comm.Rows[0]["Prev_Month_W_hrs"];
                                facilityWorksheet.Cells["E" + Start_Row_No + ":E" + Start_Row_No].Value = DT_Comm.Rows[0]["Prev_Month_W_Days"];
                                facilityWorksheet.Cells["F" + Start_Row_No + ":F" + Start_Row_No].Value = Curt_OnRoll_St;
                                facilityWorksheet.Cells["G" + Start_Row_No + ":G" + Start_Row_No].Value = DT_Comm.Rows[0]["Cur_M_W_hrs"];
                                facilityWorksheet.Cells["H" + Start_Row_No + ":H" + Start_Row_No].Value = DT_Comm.Rows[0]["Cur_M_W_Days"];
                                facilityWorksheet.Cells["I" + Start_Row_No + ":I" + Start_Row_No].Value = DT_Comm.Rows[0]["Diff_W_Hrs"];
                                facilityWorksheet.Cells["J" + Start_Row_No + ":J" + Start_Row_No].Value = DT_Comm.Rows[0]["Diff_M_Hrs"];
                                var Color_Check = facilityWorksheet.Cells["I" + Start_Row_No + ":I" + Start_Row_No];

                                if (Convert.ToDecimal(DT_Comm.Rows[0]["Diff_W_Hrs"]) >= 0)
                                {
                                    Color_Check.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                    Color_Check.Style.Fill.BackgroundColor.SetColor(Color.Orange);
                                }
                                else
                                {
                                    Color_Check.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                    Color_Check.Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                                }
                                Color_Check = facilityWorksheet.Cells["J" + Start_Row_No + ":J" + Start_Row_No];
                                if (Convert.ToDecimal(DT_Comm.Rows[0]["Diff_M_Hrs"]) >= 0)
                                {
                                    Color_Check.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                    Color_Check.Style.Fill.BackgroundColor.SetColor(Color.Orange);
                                }
                                else
                                {
                                    Color_Check.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                    Color_Check.Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                                }
                            }
                        }

                        //Staff Process
                        facilityWorksheet.Cells["A11:J11"].Merge = true;
                        facilityWorksheet.Cells["A11:J11"].Value = "";
                        facilityWorksheet.Cells["A11:J11"].Style.Font.Bold = true;
                        facilityWorksheet.Cells["A11:J11"].StyleName = "Center";

                        facilityWorksheet.Cells["A12:J12"].Merge = true;
                        facilityWorksheet.Cells["A12:J12"].Value = "STAFF - TOTAL MAN HOURS AND MAN DAYS :: PERIOD - " + Prev_Month_Name.ToUpper() + " TO " + Curt_Month_Name.ToUpper();
                        facilityWorksheet.Cells["A12:J12"].Style.Font.Bold = true;
                        facilityWorksheet.Cells["A12:J12"].StyleName = "Center";

                        facilityWorksheet.Cells["A13:A14"].Merge = true;
                        facilityWorksheet.Cells["A13:A14"].Value = "S.NO";
                        facilityWorksheet.Cells["A13:A14"].Style.Font.Bold = true;
                        facilityWorksheet.Cells["A13:A14"].StyleName = "Center";

                        facilityWorksheet.Cells["B13:B14"].Merge = true;
                        facilityWorksheet.Cells["B13:B14"].Value = "UNIT NAME";
                        facilityWorksheet.Cells["B13:B14"].Style.Font.Bold = true;
                        facilityWorksheet.Cells["B13:B14"].StyleName = "Center";

                        facilityWorksheet.Cells["C13:E13"].Merge = true;
                        facilityWorksheet.Cells["C13:E13"].Value = Prev_Month_Name.ToUpper();
                        facilityWorksheet.Cells["C13:E13"].Style.Font.Bold = true;
                        facilityWorksheet.Cells["C13:E13"].StyleName = "Center";

                        facilityWorksheet.Cells["F13:H13"].Merge = true;
                        facilityWorksheet.Cells["F13:H13"].Value = Curt_Month_Name.ToUpper();
                        facilityWorksheet.Cells["F13:H13"].Style.Font.Bold = true;
                        facilityWorksheet.Cells["F13:H13"].StyleName = "Center";

                        facilityWorksheet.Cells["I13:J13"].Merge = true;
                        facilityWorksheet.Cells["I13:J13"].Value = "DIFFERENCE (+ OR -)";
                        facilityWorksheet.Cells["I13:J13"].Style.Font.Bold = true;
                        facilityWorksheet.Cells["I13:J13"].StyleName = "Center";

                        facilityWorksheet.Cells["C14:C14"].Merge = true;
                        facilityWorksheet.Cells["C14:C14"].Value = "ONROLL STRENGTH";
                        facilityWorksheet.Cells["C14:C14"].Style.Font.Bold = true;
                        facilityWorksheet.Cells["C14:C14"].StyleName = "Center";

                        facilityWorksheet.Cells["D14:D14"].Merge = true;
                        facilityWorksheet.Cells["D14:D14"].Value = "MAN HOURS";
                        facilityWorksheet.Cells["D14:D14"].Style.Font.Bold = true;
                        facilityWorksheet.Cells["D14:D14"].StyleName = "Center";

                        facilityWorksheet.Cells["E14:E14"].Merge = true;
                        facilityWorksheet.Cells["E14:E14"].Value = "MAN DAYS";
                        facilityWorksheet.Cells["E14:E14"].Style.Font.Bold = true;
                        facilityWorksheet.Cells["E14:E14"].StyleName = "Center";

                        facilityWorksheet.Cells["F14:F14"].Merge = true;
                        facilityWorksheet.Cells["F14:F14"].Value = "ONROLL STRENGTH";
                        facilityWorksheet.Cells["F14:F14"].Style.Font.Bold = true;
                        facilityWorksheet.Cells["F14:F14"].StyleName = "Center";

                        facilityWorksheet.Cells["G14:G14"].Merge = true;
                        facilityWorksheet.Cells["G14:G14"].Value = "MAN HOURS";
                        facilityWorksheet.Cells["G14:G14"].Style.Font.Bold = true;
                        facilityWorksheet.Cells["G14:G14"].StyleName = "Center";

                        facilityWorksheet.Cells["H14:H14"].Merge = true;
                        facilityWorksheet.Cells["H14:H14"].Value = "MAN DAYS";
                        facilityWorksheet.Cells["H14:H14"].Style.Font.Bold = true;
                        facilityWorksheet.Cells["H14:H14"].StyleName = "Center";

                        facilityWorksheet.Cells["I14:I14"].Merge = true;
                        facilityWorksheet.Cells["I14:I14"].Value = "MAN HOURS";
                        facilityWorksheet.Cells["I14:I14"].Style.Font.Bold = true;
                        facilityWorksheet.Cells["I14:I14"].StyleName = "Center";

                        facilityWorksheet.Cells["J14:J14"].Merge = true;
                        facilityWorksheet.Cells["J14:J14"].Value = "MAN DAYS";
                        facilityWorksheet.Cells["J14:J14"].Style.Font.Bold = true;
                        facilityWorksheet.Cells["J14:J14"].StyleName = "Center";


                        //Get Location Name Add
                        SSQL = "Select * from (Select 1 as S_No, LocCode from Location_mst where LocCode='PRECOT - CO'";
                        SSQL = SSQL + " union all";
                        SSQL = SSQL + " Select 2 as S_No, LocCode from Location_Mst where LocCode <> 'PRECOT - CO' And LocCode <> 'PRECOT - H'";
                        SSQL = SSQL + " ) as P";
                        SSQL = SSQL + " Order by S_No,LocCode Asc";
                        DT_Unit = objdata.RptEmployeeMultipleDetails(SSQL);
                        Start_Row_No = "15";
                        for (int i = 0; i < DT_Unit.Rows.Count; i++)
                        {
                            DataTable DT_OnRoll = new DataTable();
                            //Prev Month Roll
                            SSQL = " Select isnull(Sum(Prev_On_Roll_St),0) as Prev_On_Roll_St,isnull(Sum(Curt_On_Roll_St),0) as Curt_On_Roll_St from (";
                            SSQL = SSQL + " Select isnull(Sum(DOJ_Total_St) - Sum(Left_St), 0) as Prev_On_Roll_St,'0' as Curt_On_Roll_St from(";
                            SSQL = SSQL + " Select Count(ExistingCode) as DOJ_Total_St, '0' as Left_St from Employee_Mst where CompCode = '" + SessionCcode + "' And LocCode = '" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
                            SSQL = SSQL + " And Convert(Date, DOJ, 103) <= Convert(Date, '" + Prev_Month_To_Date + "', 103)";
                            SSQL = SSQL + " And CatName in ('SUB-STAFF','STAFF')";
                            SSQL = SSQL + " union all";
                            SSQL = SSQL + " Select '0' as DOJ_Total_St, Count(ExistingCode) as Left_St from Employee_Mst where CompCode = '" + SessionCcode + "' And LocCode = '" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
                            SSQL = SSQL + " And Convert(Date, DOJ,103) <= Convert(Date, '" + Prev_Month_To_Date + "', 103)";
                            SSQL = SSQL + " And CatName in ('SUB-STAFF','STAFF')";
                            SSQL = SSQL + " and convert(datetime, DOR,103) <= convert(datetime, '" + Prev_Month_To_Date + "', 103) And isActive = 'No'";
                            SSQL = SSQL + " ) as V";
                            SSQL = SSQL + " Union All";
                            //Current Month
                            SSQL = SSQL + " Select '0' as Prev_On_Roll_St,isnull(Sum(DOJ_Total_St) - Sum(Left_St), 0) as Curt_On_Roll_St from(";
                            SSQL = SSQL + " Select Count(ExistingCode) as DOJ_Total_St, '0' as Left_St from Employee_Mst where CompCode = '" + SessionCcode + "' And LocCode = '" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
                            SSQL = SSQL + " And Convert(Date, DOJ, 103) <= Convert(Date, '" + Report_ToDate_Str + "', 103)";
                            SSQL = SSQL + " And CatName in ('SUB-STAFF','STAFF')";
                            SSQL = SSQL + " union all";
                            SSQL = SSQL + " Select '0' as DOJ_Total_St, Count(ExistingCode) as Left_St from Employee_Mst where CompCode = '" + SessionCcode + "' And LocCode = '" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
                            SSQL = SSQL + " And Convert(Date, DOJ,103) <= Convert(Date, '" + Report_ToDate_Str + "', 103)";
                            SSQL = SSQL + " And CatName in ('SUB-STAFF','STAFF')";
                            SSQL = SSQL + " and convert(datetime, DOR,103) <= convert(datetime, '" + Report_ToDate_Str + "', 103) And isActive = 'No'";
                            SSQL = SSQL + " ) as V";
                            SSQL = SSQL + " ) as H";
                            DT_OnRoll = objdata.RptEmployeeMultipleDetails(SSQL);

                            //Get Staff Result
                            SSQL = "Select isnull(Sum(Prev_Month_W_hrs),0) as Prev_Month_W_hrs,isnull(Sum(Prev_Month_W_Days),0) as Prev_Month_W_Days,";
                            SSQL = SSQL + " isnull(Sum(Cur_M_W_hrs),0) as Cur_M_W_hrs,isnull(sum(Cur_M_W_Days),0) as Cur_M_W_Days,isnull(Sum(Cur_M_W_hrs),0) - isnull(Sum(Prev_Month_W_hrs),0) as Diff_W_Hrs,";
                            SSQL = SSQL + " isnull(Sum(Cur_M_W_Days),0) - isnull(Sum(Prev_Month_W_Days),0) as Diff_M_Hrs from (";
                            SSQL = SSQL + " Select Sum(cast(A.Total_Hrs as int)) as Prev_Month_W_hrs, Sum(A.Present) as Prev_Month_W_Days,";
                            SSQL = SSQL + " '0' as Cur_M_W_hrs,'0' as Cur_M_W_Days from Logtime_Days A";
                            SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode";
                            SSQL = SSQL + " where A.LocCode='" + DT_Unit.Rows[i]["LocCode"].ToString() + "' And B.LocCode='" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
                            SSQL = SSQL + " And B.CatName in ('SUB-STAFF','STAFF')";
                            SSQL = SSQL + " And Convert(Date,A.Attn_Date,103) >= Convert(Date,'" + Prev_Month_From_Date + "',103)";
                            SSQL = SSQL + " And Convert(Date,A.Attn_Date,103) <= Convert(Date,'" + Prev_Month_To_Date + "',103) And A.Present <> 0";
                            SSQL = SSQL + " union all";
                            SSQL = SSQL + " Select '0' as Prev_Month_W_hrs,'0' as Prev_Month_W_Days, Sum(cast(A.Total_Hrs as int)) as Cur_M_W_hrs, ";
                            SSQL = SSQL + " Sum(A.Present) as Cur_M_W_Days from Logtime_Days A";
                            SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.ExistingCode=B.ExistingCode";
                            SSQL = SSQL + " where A.LocCode='" + DT_Unit.Rows[i]["LocCode"].ToString() + "' And B.LocCode='" + DT_Unit.Rows[i]["LocCode"].ToString() + "'";
                            SSQL = SSQL + " And B.CatName in ('SUB-STAFF','STAFF')";
                            SSQL = SSQL + " And Convert(Date,A.Attn_Date,103) >= Convert(Date,'" + Report_FromDate_Str + "',103)";
                            SSQL = SSQL + " And Convert(Date,A.Attn_Date,103) <= Convert(Date,'" + Report_ToDate_Str + "',103) And A.Present <> 0";
                            SSQL = SSQL + " ) as P";
                            DT_Comm = objdata.RptEmployeeMultipleDetails(SSQL);
                            if (DT_Comm.Rows.Count != 0)
                            {
                                if (i == 0)
                                {
                                    Start_Row_No = (Convert.ToDecimal(Start_Row_No) + Convert.ToDecimal(i)).ToString();
                                }
                                else
                                {
                                    Start_Row_No = (Convert.ToDecimal(Start_Row_No) + Convert.ToDecimal(1)).ToString();
                                }
                                string Prev_OnRoll_St = "0";
                                string Curt_OnRoll_St = "0";
                                string Diff_OnRoll_St = "0";
                                if (DT_OnRoll.Rows.Count != 0)
                                {
                                    Prev_OnRoll_St = DT_OnRoll.Rows[0]["Prev_On_Roll_St"].ToString();
                                    Curt_OnRoll_St = DT_OnRoll.Rows[0]["Curt_On_Roll_St"].ToString();
                                }
                                Diff_OnRoll_St = (Convert.ToDecimal(Curt_OnRoll_St) - Convert.ToDecimal(Prev_OnRoll_St)).ToString();

                                facilityWorksheet.Cells["A" + Start_Row_No + ":A" + Start_Row_No].Value = (Convert.ToDecimal(i) + Convert.ToDecimal(1)).ToString();
                                facilityWorksheet.Cells["B" + Start_Row_No + ":B" + Start_Row_No].Value = DT_Unit.Rows[i]["LocCode"].ToString();
                                facilityWorksheet.Cells["C" + Start_Row_No + ":C" + Start_Row_No].Value = Prev_OnRoll_St;
                                facilityWorksheet.Cells["D" + Start_Row_No + ":D" + Start_Row_No].Value = DT_Comm.Rows[0]["Prev_Month_W_hrs"];
                                facilityWorksheet.Cells["E" + Start_Row_No + ":E" + Start_Row_No].Value = DT_Comm.Rows[0]["Prev_Month_W_Days"];
                                facilityWorksheet.Cells["F" + Start_Row_No + ":F" + Start_Row_No].Value = Curt_OnRoll_St;
                                facilityWorksheet.Cells["G" + Start_Row_No + ":G" + Start_Row_No].Value = DT_Comm.Rows[0]["Cur_M_W_hrs"];
                                facilityWorksheet.Cells["H" + Start_Row_No + ":H" + Start_Row_No].Value = DT_Comm.Rows[0]["Cur_M_W_Days"];
                                facilityWorksheet.Cells["I" + Start_Row_No + ":I" + Start_Row_No].Value = DT_Comm.Rows[0]["Diff_W_Hrs"];
                                facilityWorksheet.Cells["J" + Start_Row_No + ":J" + Start_Row_No].Value = DT_Comm.Rows[0]["Diff_M_Hrs"];
                                var Color_Check = facilityWorksheet.Cells["I" + Start_Row_No + ":I" + Start_Row_No];

                                if (Convert.ToDecimal(DT_Comm.Rows[0]["Diff_W_Hrs"]) >= 0)
                                {
                                    Color_Check.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                    Color_Check.Style.Fill.BackgroundColor.SetColor(Color.Orange);
                                }
                                else
                                {
                                    Color_Check.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                    Color_Check.Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                                }
                                Color_Check = facilityWorksheet.Cells["J" + Start_Row_No + ":J" + Start_Row_No];
                                if (Convert.ToDecimal(DT_Comm.Rows[0]["Diff_M_Hrs"]) >= 0)
                                {
                                    Color_Check.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                    Color_Check.Style.Fill.BackgroundColor.SetColor(Color.Orange);
                                }
                                else
                                {
                                    Color_Check.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                    Color_Check.Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                                }

                            }
                        }


                        string Get_Finishing_Rows_No = (Convert.ToDecimal(DT.Rows.Count) + Convert.ToDecimal(5)).ToString();
                        string Get_Border_Rows_No = (Convert.ToDecimal(DT.Rows.Count) + Convert.ToDecimal(3)).ToString();

                        var modelTable = facilityWorksheet.Cells["A1:J21"];

                        // Assign borders
                        modelTable.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        modelTable.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                        modelTable.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        modelTable.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;


                        modelTable = facilityWorksheet.Cells["A1:J21"];
                        // Assign borders
                        modelTable.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        modelTable.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                        modelTable.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        modelTable.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                        workSheet.Cells["A1:J21"].AutoFitColumns();

                        //facilityWorksheet.Cells["C" + (Convert.ToDecimal(Get_Finishing_Rows_No) + Convert.ToDecimal(1)).ToString() + ":C" + (Convert.ToDecimal(Get_Finishing_Rows_No) + Convert.ToDecimal(1)).ToString()].Value = "Department Name";
                        //facilityWorksheet.Cells["D" + (Convert.ToDecimal(Get_Finishing_Rows_No) + Convert.ToDecimal(1)).ToString() + ":D" + (Convert.ToDecimal(Get_Finishing_Rows_No) + Convert.ToDecimal(1)).ToString()].Value = "Total Present";


                        //workSheet.Cells["A1:J4"].Style.Font.Color.SetColor(Color.Blue);
                        modelTable = facilityWorksheet.Cells["A1:J4"];
                        modelTable.Style.Font.Bold = true;

                        modelTable = facilityWorksheet.Cells["A12:J14"];
                        modelTable.Style.Font.Bold = true;

                        modelTable = facilityWorksheet.Cells["I5:J10"];
                        modelTable.Style.Font.Bold = true;

                        modelTable = facilityWorksheet.Cells["I15:J21"];
                        modelTable.Style.Font.Bold = true;




                        //facilityWorksheet.Cells.AutoFitColumns();
                        //facilityWorksheet.Cells["A1:J21"].AutoFitColumns();
                        //facilityWorksheet.Cells["C4:C4"].AutoFitColumns();
                        //// a table
                        //facilityWorksheet.Cells[facilityWorksheet.Dimension.Address].AutoFitColumns();
                        ////workSheet.Cells[workSheet.Dimension.Address].AutoFitColumns();

                        //Set the column 1 width to 50
                        double columnWidth = 9;
                        facilityWorksheet.Column(1).Width = columnWidth;
                        columnWidth = 12;
                        facilityWorksheet.Column(2).Width = columnWidth;
                        columnWidth = 18;
                        facilityWorksheet.Column(3).Width = columnWidth;
                        columnWidth = 17;
                        facilityWorksheet.Column(4).Width = columnWidth;
                        columnWidth = 15;
                        facilityWorksheet.Column(5).Width = columnWidth;
                        columnWidth = 18;
                        facilityWorksheet.Column(6).Width = columnWidth;
                        columnWidth = 17;
                        facilityWorksheet.Column(7).Width = columnWidth;
                        columnWidth = 15;
                        facilityWorksheet.Column(8).Width = columnWidth;
                        columnWidth = 17;
                        facilityWorksheet.Column(9).Width = columnWidth;
                        columnWidth = 15;
                        facilityWorksheet.Column(10).Width = columnWidth;
                        //facilityWorksheet.Column(1).Width = columnWidth;

                        package.Save();
                    }
                    string File_Report_Date = Report_FromDate_Str.ToString().Replace('/', '_');
                    outputStream.Position = 0;
                    Attachment attachment = new Attachment(outputStream, "MAN_HOURS_REPORT_DAILY_" + File_Report_Date + ".xlsx", "application/vnd.ms-excel");

                    SSQL = "Select * from Unit_Man_Hours_Mail_Det";
                    DT_Comm = objdata.RptEmployeeMultipleDetails(SSQL);
                    if (DT_Comm.Rows.Count != 0)
                    {
                        Report_ToAddress = DT_Comm.Rows[0]["To_Add"].ToString();
                        Report_CC_Address = DT_Comm.Rows[0]["Cc_Add"].ToString();
                        Report_BCC_Address = DT_Comm.Rows[0]["Bcc_Add"].ToString();
                        Report_Subject = DT_Comm.Rows[0]["Mail_Subject"].ToString();
                    }
                    string To_Address = Report_ToAddress;
                    string CC_Address = Report_CC_Address;
                    string BCC_Address = Report_BCC_Address;
                    string Mail_Subject = Report_Subject + " On " + Report_FromDate_Str;
                    DateTime dateTime = DateTime.UtcNow.Date;

                    if (Mail_Subject == "")
                    {
                        Mail_Subject = "ALL UNIT MAN HOURS REPORT - DAILY " + Report_FromDate_Str;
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

                        Mail_Purchase.From = new System.Net.Mail.MailAddress("SHIFT REPORT<autoreports@precot.com>", SessionCcode + " - " + SessionLcode);
                        Mail_Purchase.Body = "Find the attachment for All Unit Man Hours Reports On " + Report_FromDate_Str + ". This mail Auto-Generate Don't Reply...";
                        Mail_Purchase.Attachments.Add(attachment);

                        Mail_Purchase.IsBodyHtml = false;

                        SmtpClient smtp = new SmtpClient();
                        //smtp.Host = "smtp-mail.outlook.com";   // We use gmail as our smtp client
                        //smtp.Host = "smtp-mail.outlook.com";   // We use gmail as our smtp client
                        //smtp.Host = "smtp.zoho.com";
                        smtp.Host = "smtp-mail.outlook.com";
                        smtp.Port = 587;
                        smtp.EnableSsl = true;

                        smtp.UseDefaultCredentials = true;
                        smtp.Credentials = new System.Net.NetworkCredential("autoreports@precot.com", "Vsssjsss@2024");
                        //automail@precot.com Precot@123
                        //autoreports@precot.com,Vsssjsss@2024 -- 17082024

                        smtp.Send(Mail_Purchase);

                        Mail_Purchase.Attachments.Dispose();
                    }
                }

            }
            else
            {
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('No Records..');", true);
            }


        }

        catch (Exception ex)
        {
            txtMail_error.Text = ex.Message.ToString();
        }
    }
}