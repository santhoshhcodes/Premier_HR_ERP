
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

public partial class Manual_Attn_Mail_Report : System.Web.UI.Page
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

        Manual_Attn_Report();
        ClientScript.RegisterStartupScript(typeof(Page), "closePage", "window.close();", true);
        
       
    }

    private void Manual_Attn_Report()
    {
        try
        {
            DataGrid GvExcel = new DataGrid();

            SSQL = "Select LocCode,EmpNo,ExistingCode,Machine_No,EmpName,AttnStatus,AttnDateStr,TimeIn,TimeOut,LogTimeIn,LogTimeOut,Enter_Date,UserName, ";
            SSQL = SSQL + " Case when ShiftWise='1' Then '1st Half' when ShiftWise='2' Then '2nd Half' when ShiftWise='3' Then 'Full Day' End [ShiftWise], ";
            SSQL = SSQL + " Shift,OTHrs from ManAttn_Details Where Convert(Date,Enter_Date,105)=DATEADD(DAY,-1,Convert(Date,GETDATE(),105)) Order by LocCode";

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


                        facilityWorksheet.Cells["A1:P1"].Merge = true;
                        facilityWorksheet.Cells["A1:P1"].Value = "PRECOT - ALL UNIT";
                        facilityWorksheet.Cells["A1:P1"].Style.Font.Bold = true;
                        facilityWorksheet.Cells["A1:P1"].StyleName = "Center";

                        //facilityWorksheet.Cells["A2"].Value = "Shift IN Time Report Details";
                        facilityWorksheet.Cells["A2:P2"].Merge = true;
                        facilityWorksheet.Cells["A2:P2"].Value = "Manual Attn. Details Report";
                        facilityWorksheet.Cells["A2:P2"].Style.Font.Bold = true;
                        facilityWorksheet.Cells["A2:P2"].StyleName = "Center";

                        facilityWorksheet.Cells["A3"].LoadFromDataTable(DT, true);

                        string Get_Finishing_Rows_No = (Convert.ToDecimal(DT.Rows.Count) + Convert.ToDecimal(5)).ToString();
                        string Get_Border_Rows_No = (Convert.ToDecimal(DT.Rows.Count) + Convert.ToDecimal(3)).ToString();

                        var modelTable = facilityWorksheet.Cells["A1:P" + Get_Border_Rows_No];

                        //// Assign borders
                        //modelTable.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        //modelTable.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                        //modelTable.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        //modelTable.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                        //facilityWorksheet.Cells["A" + Get_Finishing_Rows_No + ":P" + Get_Finishing_Rows_No].Merge = true;
                        //facilityWorksheet.Cells["A" + Get_Finishing_Rows_No + ":P" + Get_Finishing_Rows_No].Value = "Present List Department Wise Summary Details";
                        //facilityWorksheet.Cells["A" + Get_Finishing_Rows_No + ":P" + Get_Finishing_Rows_No].StyleName = "Center";

                        //modelTable = facilityWorksheet.Cells["A" + Get_Finishing_Rows_No + ":P" + Get_Finishing_Rows_No];
                        //// Assign borders
                        //modelTable.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        //modelTable.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                        //modelTable.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        //modelTable.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                        //workSheet.Cells["A3:P3"].AutoFitColumns();

                        //facilityWorksheet.Cells["C" + (Convert.ToDecimal(Get_Finishing_Rows_No) + Convert.ToDecimal(1)).ToString() + ":C" + (Convert.ToDecimal(Get_Finishing_Rows_No) + Convert.ToDecimal(1)).ToString()].Value = "Department Name";
                        //facilityWorksheet.Cells["D" + (Convert.ToDecimal(Get_Finishing_Rows_No) + Convert.ToDecimal(1)).ToString() + ":D" + (Convert.ToDecimal(Get_Finishing_Rows_No) + Convert.ToDecimal(1)).ToString()].Value = "Total Present";

                       
                        workSheet.Cells.AutoFitColumns();



                        package.Save();
                    }



                    string File_Report_Date = Convert.ToDateTime(DateTime.Now).ToString("dd_MM_YYYY").ToString();
                    outputStream.Position = 0;
                    Attachment attachment = new Attachment(outputStream, "Manual_Attn_Report"+ File_Report_Date + ".xlsx", "application/vnd.ms-excel");

                    string To_Address = "munna@precot.com";
                    string CC_Address = Report_CC_Address;
                    string BCC_Address = Report_BCC_Address;
                    string Mail_Subject = Report_Subject;
                    DateTime dateTime = DateTime.UtcNow.Date;

                    if (Mail_Subject == "")
                    {
                        Mail_Subject = "Manual Attn Report " + Convert.ToDateTime(DateTime.Now).ToString("dd/MM/yyyy");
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

                        Mail_Purchase.From = new System.Net.Mail.MailAddress("Manual Attn Report<autoreports@precot.com>", SessionCcode + " - " + SessionLcode);
                        Mail_Purchase.Body = "Find the attachment for Manual Attn Report. This mail Auto-Generate Don't Reply...";
                        Mail_Purchase.Attachments.Add(attachment);

                        Mail_Purchase.IsBodyHtml = false;

                        SmtpClient smtp = new SmtpClient();
                        smtp.Host = "smtp-mail.outlook.com";   // We use gmail as our smtp client
                        //smtp.Host = "smtp-mail.outlook.com";   // We use gmail as our smtp client
                        //smtp.Host = "smtp.zoho.com";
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
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('No Records..');", true);
            }


            
        }


        catch (Exception ex)
        {
            txtMail_error.Text = ex.Message.ToString();
        }
    }

   
}