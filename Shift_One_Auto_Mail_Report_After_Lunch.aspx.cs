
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

public partial class Shift_One_Auto_Mail_Report_After_Lunch : System.Web.UI.Page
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

    protected void Page_Load(object sender, EventArgs e)
    {
        string query = "";
        DataTable DT_SH = new DataTable();
        DataTable DT_SH_A = new DataTable();
        DataTable DT_SH_GH = new DataTable();
        string Current_Date_Get = "";
        string Search_Mail_Time = "";
        query = "Select FORMAT(GETDATE(), 'HH') as Mail_Time";
        DT_SH = objdata.RptEmployeeMultipleDetails(query);
        if (DT_SH.Rows.Count != 0)
        {
            Search_Mail_Time = DT_SH.Rows[0]["Mail_Time"].ToString();
        }

        //Search_Mail_Time = "";
        //Get Company,Location And Shift_Mail
        //Search_Mail_Time = "8";
        if (Search_Mail_Time != "")
        {

            //Search_Mail_Time = "6";

            query = "SELECT Distinct CompCode,LocCode,Shift_From,Shift_To,ToAddress,CC_Add,BCC_Add,Subject,Add_Days,";
            query = query + " Break_IN,Break_OUT,Convert(varchar(20),DATEADD(day, Add_Days, GetDate()),103) as Report_Date,";
            query = query + " Convert(varchar(20),DATEADD(day, ToAdd_Days, GetDate()),103) as Report_ToDate from HR_Daily_Shift_Mail_Address ";
            query = query + " Where Mail_Time2 >= '" + Search_Mail_Time + "' And Mail_Time2 <= '" + Search_Mail_Time + "'";
            query = query + " Order by LocCode Asc";
            //query = query + " And LocCode='Precot - M'";

            DT_SH = objdata.RptEmployeeMultipleDetails(query);

            if (DT_SH.Rows.Count != 0)
            {
                for (int Q = 0; Q < DT_SH.Rows.Count; Q++)
                {
                    if (DT_SH.Rows[Q]["LocCode"].ToString().ToUpper() == "PRECOT - M".ToString().ToUpper())
                    {
                        query = "SELECT Shift from HR_Daily_Shift_Mail_Address Where Mail_Time2 >= '" + Search_Mail_Time + "'";
                        query = query + " And Mail_Time2 <= '" + Search_Mail_Time + "' And CompCode='" + DT_SH.Rows[Q]["CompCode"].ToString() + "' ";
                        query = query + " And LocCode='" + DT_SH.Rows[Q]["LocCode"].ToString() + "' And Shift_From = '" + DT_SH.Rows[Q]["Shift_From"].ToString() + "' ";
                        query = query + " And Shift_To = '" + DT_SH.Rows[Q]["Shift_To"].ToString() + "'";

                        DT_SH_A = objdata.RptEmployeeMultipleDetails(query);

                        for (int kj = 0; kj < DT_SH_A.Rows.Count; kj++)
                        {
                            if (kj == 0)
                            {
                                Report_Shift_Name = DT_SH_A.Rows[kj]["Shift"].ToString();
                            }
                            else
                            {
                                Report_Shift_Name = Report_Shift_Name + ", " + DT_SH_A.Rows[kj]["Shift"].ToString();
                            }
                        }
                        SessionCcode = DT_SH.Rows[Q]["CompCode"].ToString();
                        SessionLcode = DT_SH.Rows[Q]["LocCode"].ToString();
                        Report_Shift_Type = "";//DT_SH.Rows[Q]["Shift_Type"].ToString();
                        Report_Shift_From_Time = DT_SH.Rows[Q]["Shift_From"].ToString();
                        Report_Shift_To_Time = DT_SH.Rows[Q]["Shift_To"].ToString();

                        Report_Shift_BRK_From_Time = DT_SH.Rows[Q]["Break_IN"].ToString();
                        Report_Shift_BRK_To_Time = DT_SH.Rows[Q]["Break_OUT"].ToString();


                        Report_ToAddress = DT_SH.Rows[Q]["ToAddress"].ToString();
                        Report_CC_Address = DT_SH.Rows[Q]["CC_Add"].ToString();
                        Report_BCC_Address = DT_SH.Rows[Q]["BCC_Add"].ToString();
                        Report_Subject = DT_SH.Rows[Q]["Subject"].ToString();
                        Report_Date_Str = DT_SH.Rows[Q]["Report_Date"].ToString();
                        Report_Date_Str1 = DT_SH.Rows[Q]["Report_ToDate"].ToString();
                        //Report_Date_Str = "07/01/2024";
                        //Report_Date_Str1 = "07/01/2024";
                        Shift_Daily_Mail_Report_Sent_Function_Call_M_Unit(Report_Date_Str, Report_Date_Str1, Report_Shift_From_Time, Report_Shift_To_Time, Report_Shift_BRK_From_Time, Report_Shift_BRK_To_Time);
                    }
                    else
                    {

                        query = "SELECT Distinct CompCode,LocCode,Shift,Shift_From,Shift_Type,Shift_To,ToAddress,CC_Add,BCC_Add,Subject,Add_Days,";
                        query = query + " Break_IN,Break_OUT,Convert(varchar(20),DATEADD(day, Add_Days, GetDate()),103)[Report_Date],";
                        query = query + " Convert(varchar(20),DATEADD(day, ToAdd_Days, GetDate()),103)[Report_ToDate] from HR_Daily_Shift_Mail_Address";
                        query = query + " Where Mail_Time2 >= '" + Search_Mail_Time + "' And Mail_Time2 <= '" + Search_Mail_Time + "'";
                        query = query + " And LocCode='" + DT_SH.Rows[Q]["LocCode"].ToString() + "'";

                        DT_SH_GH = objdata.RptEmployeeMultipleDetails(query);

                        for (int iq = 0; iq < DT_SH_GH.Rows.Count; iq++)
                        {

                            Report_Shift_Name = DT_SH_GH.Rows[iq]["Shift"].ToString();

                            SessionCcode = DT_SH_GH.Rows[iq]["CompCode"].ToString();
                            SessionLcode = DT_SH_GH.Rows[iq]["LocCode"].ToString();
                            Report_Shift_Type = DT_SH_GH.Rows[iq]["Shift_Type"].ToString();
                            Report_Shift_From_Time = DT_SH_GH.Rows[iq]["Shift_From"].ToString();
                            Report_Shift_To_Time = DT_SH_GH.Rows[iq]["Shift_To"].ToString();

                            Report_Shift_BRK_From_Time = DT_SH_GH.Rows[iq]["Break_IN"].ToString();
                            Report_Shift_BRK_To_Time = DT_SH_GH.Rows[iq]["Break_OUT"].ToString();

                            Report_ToAddress = DT_SH_GH.Rows[iq]["ToAddress"].ToString();
                            Report_CC_Address = DT_SH_GH.Rows[iq]["CC_Add"].ToString();
                            Report_BCC_Address = DT_SH_GH.Rows[iq]["BCC_Add"].ToString();
                            Report_Subject = DT_SH_GH.Rows[iq]["Subject"].ToString();
                            Report_Date_Str = DT_SH_GH.Rows[iq]["Report_Date"].ToString();
                            Report_Date_Str1 = DT_SH_GH.Rows[iq]["Report_ToDate"].ToString();

                            //Report_Date_Str = "07/01/2024";
                            //Report_Date_Str1 = "07/01/2024";

                            Shift_Daily_Mail_Report_Sent_Function_Call(Report_Date_Str, Report_Date_Str1, Report_Shift_From_Time, Report_Shift_To_Time, Report_Shift_BRK_From_Time, Report_Shift_BRK_To_Time);
                        }
                    }
                }
                ClientScript.RegisterStartupScript(typeof(Page), "closePage", "window.close();", true);
            }
            else
            {
                txtMail_error.Text = "Mail not senting this time. because No Records fount in this shift time..";
            }
        }

        //SessionCcode = "PRECOT";
        //SessionLcode = "PRECOT - A";

        //Shift_Daily_Mail_Report_Sent_Function_Call_M_Unit("", "", "", "", "", "");
    }

    private void Shift_Daily_Mail_Report_Sent_Function_Call_M_Unit(string Report_Date, string Report_Date1, string Search_From_Time, string Search_To_Time, string Break_From_Time, string Break_To_Time)
    {
        try
        {
            DataGrid GvExcel = new DataGrid();

            // PM - 1
            if (Report_Shift_Name == "SHIFT1")
            {
                //Time Input 
                //Day   : 08:00 To 16:00 
                //Break : 11:00 To 14:30

                Search_From_Time = "07:00";
                Search_To_Time = "10:30";
                Break_From_Time = "10:59";
                Break_To_Time = "14:30";
                Break_Date = Report_Date;

            }
            else if (Report_Shift_Name == "SHIFT2")
            {
                //Time Input 
                //Day   : 16:00 To 00:00 
                //Break : 19:00 To 22:30

                Search_From_Time = "15:30";
                Search_To_Time = "18:30";
                Break_From_Time = "18:59";
                Break_To_Time = "22:31";
                Break_Date = Report_Date;
            }
            else if (Report_Shift_Name == "SHIFT3")
            {
                //Time Input 
                //Day   : 00:00 To 08:00 
                //Break : 01:30 To 04:30

                Search_From_Time = "22:30";
                Search_To_Time = "02:30";
                Break_From_Time = "01:29";
                Break_To_Time = "04:31";
                Break_Date = Report_Date1;
            }
            else if (Report_Shift_Name == "SHIFT4")
            {
                //Time Input 
                //Day   : 20:00 To 04:00 
                //Break : 01:30 To 03:30

                Search_From_Time = "19:30";
                Search_To_Time = "21:30";
                Break_From_Time = "01:29";
                Break_To_Time = "03:31";
                Break_Date = Report_Date1;
            }

            SSQL = " Select  B.Division[Unit],B.DeptName,B.EmpLevel[Category],B.MachineID,B.oldEmpno[OLD_EmpNo],B.FirstName[EmpName],";

            //Day IN

            SSQL = SSQL + " (Select Top (1) (Format(cast(A.TimeIN as datetime),'HH:mm tt')) from LogTime_IN A ";
            SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=A.MachineID and B.CompCode=A.CompCode and B.LocCode=A.LocCode ";
            SSQL = SSQL + " where A.Compcode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And A.MachineID=C.MachineID and ";
            SSQL = SSQL + " Convert (Datetime,TimeIN,105) >= Convert(Datetime, '" + Report_Date + " " + Search_From_Time + "',105) And ";
            SSQL = SSQL + " Convert (Datetime,TimeIN,105) <= Convert(Datetime, '" + Report_Date1 + " " + Search_To_Time + "',105)) [Day_In], ";

            //Break Out

            SSQL = SSQL + " (Select Top (1) Format(cast(A.TimeOut as datetime),'hh:mm tt') from LogTime_OUT A ";
            SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=A.MachineID and B.CompCode=A.CompCode and B.LocCode=A.LocCode ";
            SSQL = SSQL + " where A.Compcode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And A.MachineID=C.MachineID and ";
            SSQL = SSQL + " Convert (Datetime,TimeOut,105) >= Convert(Datetime, '" + Break_Date + " " + Break_From_Time + "',105) And ";
            SSQL = SSQL + " Convert (Datetime,TimeOut,105) <= Convert(Datetime, '" + Break_Date + " " + Break_To_Time + "',105)) [Break_Out], ";

            //Break IN

            SSQL = SSQL + " (Select Top (1) (Format(cast(A.TimeIN as datetime),'HH:mm tt')) from LogTime_IN A ";
            SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=A.MachineID and B.CompCode=A.CompCode and B.LocCode=A.LocCode ";
            SSQL = SSQL + " where A.Compcode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And A.MachineID=C.MachineID and ";
            SSQL = SSQL + " Convert (Datetime,TimeIN,105) >= Convert(Datetime, '" + Break_Date + " " + Break_From_Time + "',105) And ";
            SSQL = SSQL + " Convert (Datetime,TimeIN,105) <= Convert(Datetime, '" + Break_Date + " " + Break_To_Time + "',105)) [Break_IN] ";

            SSQL = SSQL + " From LogTime_IN C ";
            SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=C.MachineID and B.CompCode=C.CompCode and B.LocCode=C.LocCode ";
            SSQL = SSQL + " where C.Compcode='" + SessionCcode + "' And C.LocCode='" + SessionLcode + "' And Division='PM 1' and B.Wages<>'M1' And ";
            SSQL = SSQL + " Convert (Datetime,TimeIN,105) >= Convert(Datetime, '" + Report_Date + " " + Search_From_Time + "',105) And ";
            SSQL = SSQL + " Convert (Datetime,TimeIN,105) <= Convert(Datetime, '" + Report_Date1 + " " + Search_To_Time + "',105) ";
            SSQL = SSQL + " Order by C.TimeIN Asc,C.MachineID ";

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
                        facilityWorksheet.Cells["A2:H2"].Value = "Shift IN Time Report Details (PM_1) - " + Report_Date + " - " + Report_Shift_Name;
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

                        SSQL = " Select B.DeptName,Count(*)[Total Presesnt] From LogTime_IN C ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID = C.MachineID and B.CompCode = C.CompCode and B.LocCode = C.LocCode ";
                        SSQL = SSQL + " Where C.Compcode = '" + SessionCcode + "' And C.LocCode = '" + SessionLcode + "' And Division='PM 1' And ";
                        SSQL = SSQL + " B.Wages<>'M1' And ";
                        SSQL = SSQL + " Convert (Datetime,TimeIN,105) >= Convert(Datetime, '" + Report_Date + " " + Search_From_Time + "',105) And ";
                        SSQL = SSQL + " Convert (Datetime,TimeIN,105) <= Convert(Datetime, '" + Report_Date1 + " " + Search_To_Time + "',105) ";
                        SSQL = SSQL + " Group by B.DeptName Order by B.DeptName Asc ";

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
                            SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And B.CompCode='" + SessionCcode + "' ";
                            SSQL = SSQL + " And B.LocCode='" + SessionLcode + "' and B.Division='PM 1' and B.Wages<>'M1' ";
                            //SSQL = SSQL + " And B.ShiftType='" + Report_Shift_Type + "'";
                            SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Report_Date).ToString("yyyy/MM/dd") + " " + Search_From_Time + "'";
                            SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Report_Date1).ToString("yyyy/MM/dd") + " " + Search_To_Time + "'";
                            SSQL = SSQL + " Group by B.DeptName,B.EmpNo";
                            SSQL = SSQL + " ) As P";

                            SSQL = " Select isnull(Count(B.MachineID),0) as [Total_Presesnt] From LogTime_IN C ";
                            SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=C.MachineID and B.CompCode=C.CompCode and B.LocCode=C.LocCode ";
                            SSQL = SSQL + " where C.Compcode='" + SessionCcode + "' And C.LocCode='" + SessionLcode + "' And Division='PM 1' and ";
                            SSQL = SSQL + " B.Wages<>'M1' And ";
                            SSQL = SSQL + " Convert (Datetime,TimeIN,105) >= Convert(Datetime, '" + Report_Date + " " + Search_From_Time + "',105) And ";
                            SSQL = SSQL + " Convert (Datetime,TimeIN,105) <= Convert(Datetime, '" + Report_Date1 + " " + Search_To_Time + "',105) ";
                            SSQL = SSQL + " Group by B.DeptName,B.MachineID ";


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
                    string File_Report_Date = Report_Date.ToString().Replace('/', '_');
                    outputStream.Position = 0;
                    Attachment attachment = new Attachment(outputStream, Report_Shift_Name + "_Report_On_PM_1_" + File_Report_Date + ".xlsx", "application/vnd.ms-excel");

                    string To_Address = Report_ToAddress;
                    string CC_Address = Report_CC_Address;
                    string BCC_Address = Report_BCC_Address;
                    string Mail_Subject = Report_Subject;
                    DateTime dateTime = DateTime.UtcNow.Date;

                    if (Mail_Subject == "")
                    {
                        Mail_Subject = "Shift Report Details (PM_1) " + dateTime.ToString("dd/MM/yyyy");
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
                        Mail_Purchase.Body = "Find the attachment for SHIFT REPORTS. This mail Auto-Generate Don't Reply...";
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
                        smtp.Credentials = new System.Net.NetworkCredential("autoreports@precot.com", "Vsssjsss@2024");//automail@precot.com Precot@123

                        smtp.Send(Mail_Purchase);

                        Mail_Purchase.Attachments.Dispose();
                    }
                }

            }
            else
            {
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('No Records..');", true);
            }


            //*************************************************************************************************************************************************
            //*************************************************************************************************************************************************

            //PM - 2

            SSQL = " Select  B.Division[Unit],B.DeptName,B.EmpLevel[Category],B.MachineID,B.oldEmpno[OLD_EmpNo],B.FirstName[EmpName],";

            //Day IN

            SSQL = SSQL + " (Select Top (1) (Format(cast(A.TimeIN as datetime),'HH:mm tt')) from LogTime_IN A ";
            SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=A.MachineID and B.CompCode=A.CompCode and B.LocCode=A.LocCode ";
            SSQL = SSQL + " where A.Compcode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And A.MachineID=C.MachineID and ";
            SSQL = SSQL + " Convert (Datetime,TimeIN,105) >= Convert(Datetime, '" + Report_Date + " " + Search_From_Time + "',105) And ";
            SSQL = SSQL + " Convert (Datetime,TimeIN,105) <= Convert(Datetime, '" + Report_Date1 + " " + Search_To_Time + "',105)) [Day_In], ";

            //Break Out

            SSQL = SSQL + " (Select Top (1) Format(cast(A.TimeOut as datetime),'hh:mm tt') from LogTime_OUT A ";
            SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=A.MachineID and B.CompCode=A.CompCode and B.LocCode=A.LocCode ";
            SSQL = SSQL + " where A.Compcode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And A.MachineID=C.MachineID and ";
            SSQL = SSQL + " Convert (Datetime,TimeOut,105) >= Convert(Datetime, '" + Break_Date + " " + Break_From_Time + "',105) And ";
            SSQL = SSQL + " Convert (Datetime,TimeOut,105) <= Convert(Datetime, '" + Break_Date + " " + Break_To_Time + "',105)) [Break_Out], ";

            //Break IN

            SSQL = SSQL + " (Select Top (1) (Format(cast(A.TimeIN as datetime),'HH:mm tt')) from LogTime_IN A ";
            SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=A.MachineID and B.CompCode=A.CompCode and B.LocCode=A.LocCode ";
            SSQL = SSQL + " where A.Compcode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And A.MachineID=C.MachineID and ";
            SSQL = SSQL + " Convert (Datetime,TimeIN,105) >= Convert(Datetime, '" + Break_Date + " " + Break_From_Time + "',105) And ";
            SSQL = SSQL + " Convert (Datetime,TimeIN,105) <= Convert(Datetime, '" + Break_Date + " " + Break_To_Time + "',105)) [Break_IN] ";

            SSQL = SSQL + " From LogTime_IN C ";
            SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=C.MachineID and B.CompCode=C.CompCode and B.LocCode=C.LocCode ";
            SSQL = SSQL + " where C.Compcode='" + SessionCcode + "' And C.LocCode='" + SessionLcode + "' And Division='PM 2' and B.Wages<>'M1' And ";
            SSQL = SSQL + " Convert (Datetime,TimeIN,105) >= Convert(Datetime, '" + Report_Date + " " + Search_From_Time + "',105) And ";
            SSQL = SSQL + " Convert (Datetime,TimeIN,105) <= Convert(Datetime, '" + Report_Date1 + " " + Search_To_Time + "',105) ";
            SSQL = SSQL + " Order by C.TimeIN Asc,C.MachineID ";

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
                        facilityWorksheet.Cells["A2:H2"].Value = "Shift IN Time Report Details (PM_2) - " + Report_Date + " - " + Report_Shift_Name;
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

                        SSQL = " Select B.DeptName,Count(*)[Total Presesnt] From LogTime_IN C ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID = C.MachineID and B.CompCode = C.CompCode and B.LocCode = C.LocCode ";
                        SSQL = SSQL + " Where C.Compcode = '" + SessionCcode + "' And C.LocCode = '" + SessionLcode + "' And Division='PM 2' And ";
                        SSQL = SSQL + " B.Wages<>'M1' And ";
                        SSQL = SSQL + " Convert (Datetime,TimeIN,105) >= Convert(Datetime, '" + Report_Date + " " + Search_From_Time + "',105) And ";
                        SSQL = SSQL + " Convert (Datetime,TimeIN,105) <= Convert(Datetime, '" + Report_Date1 + " " + Search_To_Time + "',105) ";
                        SSQL = SSQL + " Group by B.DeptName Order by B.DeptName Asc ";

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

                            ////Total Add
                            //SSQL = "Select isnull(Count(EmpNo),0) as [Total_Presesnt] from (";
                            //SSQL = SSQL + " Select B.DeptName,B.EmpNo,FORMAT(Min(A.TimeIN), 'hh:mm tt', 'en-US') as Intime from LogTime_IN A";
                            //SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.MachineID=B.MachineID";
                            //SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And B.CompCode='" + SessionCcode + "' ";
                            //SSQL = SSQL + " And B.LocCode='" + SessionLcode + "' and B.Division='PM 2' and B.Wages<>'M1' ";
                            ////SSQL = SSQL + " And B.ShiftType='" + Report_Shift_Type + "'";
                            //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Report_Date).ToString("yyyy/MM/dd") + " " + Search_From_Time + "'";
                            //SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Report_Date1).ToString("yyyy/MM/dd") + " " + Search_To_Time + "'";
                            //SSQL = SSQL + " Group by B.DeptName,B.EmpNo";
                            //SSQL = SSQL + " ) As P";

                            SSQL = " Select isnull(Count(B.MachineID),0) as [Total_Presesnt] From LogTime_IN C ";
                            SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=C.MachineID and B.CompCode=C.CompCode and B.LocCode=C.LocCode ";
                            SSQL = SSQL + " where C.Compcode='" + SessionCcode + "' And C.LocCode='" + SessionLcode + "' And Division='PM 1' and ";
                            SSQL = SSQL + " B.Wages<>'M1' And ";
                            SSQL = SSQL + " Convert (Datetime,TimeIN,105) >= Convert(Datetime, '" + Report_Date + " " + Search_From_Time + "',105) And ";
                            SSQL = SSQL + " Convert (Datetime,TimeIN,105) <= Convert(Datetime, '" + Report_Date1 + " " + Search_To_Time + "',105) ";
                            SSQL = SSQL + " Group by B.DeptName,B.MachineID ";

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

                    string File_Report_Date = Report_Date.ToString().Replace('/', '_');
                    outputStream.Position = 0;
                    Attachment attachment = new Attachment(outputStream, Report_Shift_Name + "_Report_On_PM_2_" + File_Report_Date + ".xlsx", "application/vnd.ms-excel");

                    string To_Address = Report_ToAddress;
                    string CC_Address = Report_CC_Address;
                    string BCC_Address = Report_BCC_Address;
                    string Mail_Subject = Report_Subject;
                    DateTime dateTime = DateTime.UtcNow.Date;

                    if (Mail_Subject == "")
                    {
                        Mail_Subject = "Shift Report Details (PM_2) " + dateTime.ToString("dd/MM/yyyy");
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
                        Mail_Purchase.Body = "Find the attachment for SHIFT REPORTS. This mail Auto-Generate Don't Reply...";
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
                        smtp.Credentials = new System.Net.NetworkCredential("autoreports@precot.com", "Vsssjsss@2024");//automail@precot.com Precot@123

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

    private void Shift_Daily_Mail_Report_Sent_Function_Call(string Report_Date, string Report_Date1, string Search_From_Time, string Search_To_Time, string Break_From_Time, string Break_To_Time)
    {
        try
        {
            DataGrid GvExcel = new DataGrid();

            if (SessionLcode == "PRECOT - A")
            {
                if (Report_Shift_Name == "SHIFT1")
                {
                    //Time Input 
                    //Day   : 08:00 To 16:30 
                    //Break : 11:00 To 14:00

                    Search_From_Time = "07:00";
                    Search_To_Time = "10:00";
                    Break_From_Time = "10:59";
                    Break_To_Time = "14:01";
                    Break_Date = Report_Date;


                }
                else if (Report_Shift_Name == "SHIFT2")
                {
                    //Time Input 
                    //Day   : 16:30 To 01:00 
                    //Break : 19:00 To 22:30

                    Search_From_Time = "16:00";
                    Search_To_Time = "18:00";
                    Break_From_Time = "18:59";
                    Break_To_Time = "22:31";
                    Break_Date = Report_Date;

                }
                else if (Report_Shift_Name == "SHIFT3")
                {
                    //Time Input 
                    //Day   : 01:00 To 08:00 
                    //Break : 19:00 To 22:30

                    Report_Date = Report_Date1;

                    Search_From_Time = "00:30";
                    Search_To_Time = "02:15";
                    Break_From_Time = "02:59";
                    Break_To_Time = "06:31";
                    Break_Date = Report_Date;
                }
            }
            else if (SessionLcode == "PRECOT - B")
            {
                if (Report_Shift_Name == "SHIFT1")
                {
                    //Time Input 
                    //Day   : 08:00 To 16:30 
                    //Break : 11:00 To 14:00

                    Search_From_Time = "07:00";
                    Search_To_Time = "10:00";
                    Break_From_Time = "10:59";
                    Break_To_Time = "14:01";
                    Break_Date = Report_Date;

                }
                else if (Report_Shift_Name == "SHIFT2")
                {
                    //Time Input 
                    //Day   : 16:30 To 01:00 
                    //Break : 19:00 To 22:00

                    Search_From_Time = "16:00";
                    Search_To_Time = "18:00";
                    Break_From_Time = "18:59";
                    Break_To_Time = "22:01";
                    Break_Date = Report_Date;
                }
                else if (Report_Shift_Name == "SHIFT3")
                {
                    //Time Input 
                    //Day   : 01:00 To 08:00 
                    //Break : 03:00 To 06:00

                    Report_Date = Report_Date1;

                    Search_From_Time = "00:30";
                    Search_To_Time = "02:15";
                    Break_From_Time = "02:59";
                    Break_To_Time = "06:01";
                    Break_Date = Report_Date;
                }
            }
            else if (SessionLcode == "PRECOT - C" || SessionLcode == "PRECOT - D")
            {
                if (Report_Shift_Name == "SHIFT1")
                {
                    //Time Input 
                    //Day   : 08:00 To 16:30 
                    //Break : 11:00 To 13:30

                    Search_From_Time = "07:00";
                    Search_To_Time = "10:00";
                    Break_From_Time = "10:59";
                    Break_To_Time = "13:01";
                    Break_Date = Report_Date;
                }
                else if (Report_Shift_Name == "SHIFT2")
                {
                    //Time Input 
                    //Day   : 16:30 To 01:00 
                    //Break : 19:00 To 21:30

                    Search_From_Time = "16:00";
                    Search_To_Time = "18:00";
                    Break_From_Time = "18:59";
                    Break_To_Time = "21:31";
                    Break_Date = Report_Date;
                }
                else if (Report_Shift_Name == "SHIFT3")
                {
                    //Report_Date = Report_Date1;

                    //Time Input 
                    //Day   : 01:00 To 08:00 
                    //Break : 03:00 To 05:30

                    Search_From_Time = "23:59";
                    Search_To_Time = "02:15";
                    Break_From_Time = "02:59";
                    Break_To_Time = "05:31";
                    Break_Date = Report_Date1;
                }
            }
            else if (SessionLcode == "PRECOT - K")
            {
                if (Report_Shift_Name == "SHIFT1")
                {
                    //Time Input 
                    //Day   : 06:00 To 14:00 
                    //Break : 08:00 To 09:30

                    Search_From_Time = "05:10";
                    Search_To_Time = "07:30";
                    Break_From_Time = "07:59";
                    Break_To_Time = "09:31";
                    Break_Date = Report_Date;
                }
                else if (Report_Shift_Name == "SHIFT2")
                {
                    //Time Input 
                    //Day   : 14:00 To 22:00 
                    //Break : 19:30 To 21:30

                    Search_From_Time = "13:30";
                    Search_To_Time = "15:30";
                    Break_From_Time = "19:29";
                    Break_To_Time = "21:31";
                    Break_Date = Report_Date;
                }
                else if (Report_Shift_Name == "SHIFT3")
                {
                    //Time Input 
                    //Day   : 22:00 To 06:00 
                    //Break : 00:01 To 02:00

                    //Report_Date = Report_Date1;

                    Search_From_Time = "21:30";
                    Search_To_Time = "23:30";
                    Break_From_Time = "00:01";
                    Break_To_Time = "02:01";
                    Break_Date = Report_Date;
                }
            }

            if (SessionLcode == "PRECOT - A")
            {
                SSQL = " Select  B.Division[Unit],B.Wages[Category],B.DeptName,B.SubSection_Name[EmpLevel],B.MachineID,B.oldEmpno[OLD_EmpNo],B.FirstName[EmpName],";
            }
            else
            {
                SSQL = " Select  B.Division[Unit],B.Wages[Category],B.DeptName,B.EmpLevel[EmpLevel],B.MachineID,B.oldEmpno[OLD_EmpNo],B.FirstName[EmpName],";
            }
            //Day IN

            SSQL = SSQL + " (Select Top (1) (Format(cast(A.TimeIN as datetime),'HH:mm tt')) from LogTime_IN A ";
            SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=A.MachineID and B.CompCode=A.CompCode and B.LocCode=A.LocCode ";
            SSQL = SSQL + " where A.Compcode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And A.MachineID=C.MachineID and ";
            SSQL = SSQL + " Convert (Datetime,TimeIN,105) >= Convert(Datetime, '" + Report_Date + " " + Search_From_Time + "',105) And ";
            SSQL = SSQL + " Convert (Datetime,TimeIN,105) <= Convert(Datetime, '" + Report_Date1 + " " + Search_To_Time + "',105)) [Day_In], ";

            //Break Out

            SSQL = SSQL + " (Select Top (1) Format(cast(A.TimeOut as datetime),'hh:mm tt') from LogTime_OUT A ";
            SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=A.MachineID and B.CompCode=A.CompCode and B.LocCode=A.LocCode ";
            SSQL = SSQL + " where A.Compcode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And A.MachineID=C.MachineID and ";
            SSQL = SSQL + " Convert (Datetime,TimeOut,105) >= Convert(Datetime, '" + Break_Date + " " + Break_From_Time + "',105) And ";
            SSQL = SSQL + " Convert (Datetime,TimeOut,105) <= Convert(Datetime, '" + Break_Date + " " + Break_To_Time + "',105)) [Break_Out], ";

            //Break IN

            SSQL = SSQL + " (Select Top (1) (Format(cast(A.TimeIN as datetime),'HH:mm tt')) from LogTime_IN A ";
            SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=A.MachineID and B.CompCode=A.CompCode and B.LocCode=A.LocCode ";
            SSQL = SSQL + " where A.Compcode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And A.MachineID=C.MachineID and ";
            SSQL = SSQL + " Convert (Datetime,TimeIN,105) >= Convert(Datetime, '" + Break_Date + " " + Break_From_Time + "',105) And ";
            SSQL = SSQL + " Convert (Datetime,TimeIN,105) <= Convert(Datetime, '" + Break_Date + " " + Break_To_Time + "',105)) [Break_IN] ";

            SSQL = SSQL + " From LogTime_IN C ";
            SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=C.MachineID and B.CompCode=C.CompCode and B.LocCode=C.LocCode ";
            SSQL = SSQL + " where C.Compcode='" + SessionCcode + "' And C.LocCode='" + SessionLcode + "' And ";
            SSQL = SSQL + " Convert (Datetime,TimeIN,105) >= Convert(Datetime, '" + Report_Date + " " + Search_From_Time + "',105) And ";
            SSQL = SSQL + " Convert (Datetime,TimeIN,105) <= Convert(Datetime, '" + Report_Date1 + " " + Search_To_Time + "',105) ";
            SSQL = SSQL + " Order by B.Division,B.Wages,B.DeptName,B.MachineID";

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

                        facilityWorksheet.Cells["A1:J1"].Merge = true;
                        facilityWorksheet.Cells["A1:J1"].Value = SessionLcode.ToUpper();
                        facilityWorksheet.Cells["A1:J1"].Style.Font.Bold = true;
                        facilityWorksheet.Cells["A1:J1"].StyleName = "Center";

                        //facilityWorksheet.Cells["A2"].Value = "Shift IN Time Report Details";
                        facilityWorksheet.Cells["A2:J2"].Merge = true;
                        facilityWorksheet.Cells["A2:J2"].Value = "Shift IN Time Report Details - " + Report_Date + " - " + Report_Shift_Name;
                        facilityWorksheet.Cells["A2:J2"].Style.Font.Bold = true;
                        facilityWorksheet.Cells["A2:J2"].StyleName = "Center";

                        facilityWorksheet.Cells["A3"].LoadFromDataTable(DT, true);

                        string Get_Finishing_Rows_No = (Convert.ToDecimal(DT.Rows.Count) + Convert.ToDecimal(5)).ToString();
                        string Get_Border_Rows_No = (Convert.ToDecimal(DT.Rows.Count) + Convert.ToDecimal(3)).ToString();

                        var modelTable = facilityWorksheet.Cells["A1:J" + Get_Border_Rows_No];

                        // Assign borders
                        modelTable.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        modelTable.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                        modelTable.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        modelTable.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                        facilityWorksheet.Cells["A" + Get_Finishing_Rows_No + ":J" + Get_Finishing_Rows_No].Merge = true;
                        facilityWorksheet.Cells["A" + Get_Finishing_Rows_No + ":J" + Get_Finishing_Rows_No].Value = "Present List Department Wise Summary Details";
                        facilityWorksheet.Cells["A" + Get_Finishing_Rows_No + ":J" + Get_Finishing_Rows_No].StyleName = "Center";

                        modelTable = facilityWorksheet.Cells["A" + Get_Finishing_Rows_No + ":J" + Get_Finishing_Rows_No];
                        // Assign borders
                        modelTable.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        modelTable.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                        modelTable.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        modelTable.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                        workSheet.Cells["A3:J3"].AutoFitColumns();

                        //facilityWorksheet.Cells["C" + (Convert.ToDecimal(Get_Finishing_Rows_No) + Convert.ToDecimal(1)).ToString() + ":C" + (Convert.ToDecimal(Get_Finishing_Rows_No) + Convert.ToDecimal(1)).ToString()].Value = "Department Name";
                        //facilityWorksheet.Cells["D" + (Convert.ToDecimal(Get_Finishing_Rows_No) + Convert.ToDecimal(1)).ToString() + ":D" + (Convert.ToDecimal(Get_Finishing_Rows_No) + Convert.ToDecimal(1)).ToString()].Value = "Total Present";

                        DataTable DT_DPT = new DataTable();

                        //SSQL = "Select DeptName as [Department Name],Count(EmpNo) as [Total Presesnt] from (";
                        //SSQL = SSQL + " Select B.DeptName,B.EmpNo,FORMAT(Min(A.TimeIN), 'hh:mm tt', 'en-US') as Intime from LogTime_IN A";
                        //SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.MachineID=B.MachineID";
                        //SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And B.CompCode='" + SessionCcode + "' And B.LocCode='" + SessionLcode + "'";
                        //SSQL = SSQL + " And B.ShiftType='" + Report_Shift_Type + "'";
                        //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Report_Date).ToString("yyyy/MM/dd") + " " + Search_From_Time + "'";
                        //SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Report_Date1).ToString("yyyy/MM/dd") + " " + Search_To_Time + "'";
                        //SSQL = SSQL + " Group by B.DeptName,B.EmpNo";
                        //SSQL = SSQL + " ) As P";
                        //SSQL = SSQL + " group by DeptName Order by DeptName Asc";


                        SSQL = " Select B.DeptName,Count(*)[Total Presesnt] From LogTime_IN C ";
                        SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=C.MachineID and B.CompCode=C.CompCode and B.LocCode=C.LocCode ";
                        SSQL = SSQL + " Where C.Compcode='" + SessionCcode + "' And C.LocCode='" + SessionLcode + "' And ";
                        SSQL = SSQL + " Convert (Datetime,TimeIN,105) >= Convert(Datetime, '" + Report_Date + " " + Search_From_Time + "',105) And ";
                        SSQL = SSQL + " Convert (Datetime,TimeIN,105) <= Convert(Datetime, '" + Report_Date1 + " " + Search_To_Time + "',105) ";
                        SSQL = SSQL + " Group by B.DeptName Order by B.DeptName Asc ";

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
                            //SSQL = "Select isnull(Count(EmpNo),0) as [Total_Presesnt] from (";
                            //SSQL = SSQL + " Select B.DeptName,B.EmpNo,FORMAT(Min(A.TimeIN), 'hh:mm tt', 'en-US') as Intime from LogTime_IN A";
                            //SSQL = SSQL + " inner join Employee_Mst B on A.CompCode=B.CompCode And A.LocCode=B.LocCode And A.MachineID=B.MachineID";
                            //SSQL = SSQL + " where A.CompCode='" + SessionCcode + "' And A.LocCode='" + SessionLcode + "' And B.CompCode='" + SessionCcode + "' And B.LocCode='" + SessionLcode + "'";
                            //SSQL = SSQL + " And B.ShiftType='" + Report_Shift_Type + "'";
                            //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Report_Date).ToString("yyyy/MM/dd") + " " + Search_From_Time + "'";
                            //SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Report_Date1).ToString("yyyy/MM/dd") + " " + Search_To_Time + "'";
                            //SSQL = SSQL + " Group by B.DeptName,B.EmpNo";
                            //SSQL = SSQL + " ) As P";

                            SSQL = " Select isnull(Count(B.MachineID),0)[Total_Presesnt] From LogTime_IN C ";
                            SSQL = SSQL + " Inner join Employee_Mst B on B.MachineID=C.MachineID and B.CompCode=C.CompCode and B.LocCode=C.LocCode ";
                            SSQL = SSQL + " Where C.Compcode='" + SessionCcode + "' And C.LocCode='" + SessionLcode + "' And ";
                            SSQL = SSQL + " Convert (Datetime,TimeIN,105) >= Convert(Datetime, '" + Report_Date + " " + Search_From_Time + "',105) And ";
                            SSQL = SSQL + " Convert (Datetime,TimeIN,105) <= Convert(Datetime, '" + Report_Date1 + " " + Search_To_Time + "',105) ";
                            //SSQL = SSQL + " Group by B.DeptName ";

                            DT_DPT = objdata.RptEmployeeMultipleDetails(SSQL);
                            if (DT_DPT.Rows.Count != 0)
                            {
                                string Total_Row_Count = (Convert.ToDecimal(Summary_Border_Row_Count) + Convert.ToDecimal(1)).ToString();
                                facilityWorksheet.Cells["D" + Total_Row_Count + ":D" + Total_Row_Count].Value = "Shift Total Present";
                                facilityWorksheet.Cells["E" + Total_Row_Count + ":E" + Total_Row_Count].Value = DT_DPT.Rows[0]["Total_Presesnt"];

                                var RightStyle = package.Workbook.Styles.CreateNamedStyle("Right");
                                RightStyle.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                                facilityWorksheet.Cells["D" + Total_Row_Count + ":D" + Total_Row_Count].StyleName = "Right";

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
                    string File_Report_Date = Report_Date.ToString().Replace('/', '_');
                    outputStream.Position = 0;
                    Attachment attachment = new Attachment(outputStream, Report_Shift_Name + "_Report_On_" + File_Report_Date + ".xlsx", "application/vnd.ms-excel");

                    string To_Address = Report_ToAddress;
                    string CC_Address = Report_CC_Address;
                    string BCC_Address = Report_BCC_Address;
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

                        Mail_Purchase.From = new System.Net.Mail.MailAddress("SHIFT REPORT<autoreports@precot.com>", SessionCcode + " - " + SessionLcode);
                        Mail_Purchase.Body = "Find the attachment for SHIFT REPORTS. This mail Auto-Generate Don't Reply...";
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
                        smtp.Credentials = new System.Net.NetworkCredential("autoreports@precot.com", "Vsssjsss@2024");//automail@precot.com Precot@123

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