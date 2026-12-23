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
using System.IO;
using System.Data.SqlClient;
using System.Text;
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;
using System.Collections.Generic;
using System.Net.Mail;
using System.Net;
using iTextSharp.text;
using iTextSharp.text.pdf;

public partial class All_Unit_MD_Mail_Rpt : System.Web.UI.Page
{
    string SessionCompanyName;
    string SessionLocationName;
    string SessionAdmin;
    string SessionCcode;
    string SessionLcode;
    string SessionUserType;

    string SSQL;

    DataTable mDataSet = new DataTable();
    DataTable dt = new DataTable();
    DataTable presentDT = new DataTable();
    DataTable improperDT = new DataTable();
    DataTable MancostDT = new DataTable();
    BALDataAccess objdata = new BALDataAccess();
    DataTable AutoDataTable = new DataTable();
    DataSet ds = new DataSet();
    string Division;
    string FromDate;
    List<byte[]> All_Module_Report_files_Add = new List<byte[]>();
    string Attach_File_Name = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

            Page.Title = "Spay Module | ALL Unit Managment Mail Report";
            All_Report_Generate_Single_File();
            ClientScript.RegisterStartupScript(typeof(Page), "closePage", "window.close();", true);
        }
    }

    //All_Module_Report_Generate_Single_File Start
    private void All_Report_Generate_Single_File()
    {
        DataTable DT_DT = new DataTable();
        SSQL = "Select Convert(varchar(20),DATEADD(d, -1, GETDATE()),103) as Previous_Date";
        DT_DT = objdata.RptEmployeeMultipleDetails(SSQL);
        FromDate = DT_DT.Rows[0]["Previous_Date"].ToString();
        //FromDate = "11/01/2024";

        SessionCcode = "PRECOT";
        SessionLcode = "";
        SessionAdmin = "1";
        SessionUserType = "1";
        string[] Date_Split = FromDate.Split('/');
        string Month_No = Date_Split[1].ToString();

        Attach_File_Name = "All Unit Allotment And Present Reports_" + Date_Split[0].ToString() + "_" + Date_Split[1].ToString();
        Attach_File_Name = Attach_File_Name + "_" + Date_Split[2].ToString() + ".pdf";

        Report_Salary_Consolidate();
        //Report_Dept_Allocation_Det();

         
        //mail code start
        //Get Mail Address
        string query = "";
        string To_Address = "";
        string CC_Address = "";
        string BCC_Address = "";
        string Mail_Subject = "";
        DataTable DT_Mail = new DataTable();
        query = "Select * from A_MD_Mail_Mst where Ccode='" + SessionCcode + "'";
        DT_Mail = objdata.RptEmployeeMultipleDetails(query);
        if (DT_Mail.Rows.Count != 0)
        {
            To_Address = DT_Mail.Rows[0]["ToAdd"].ToString();
            CC_Address = DT_Mail.Rows[0]["CCAdd"].ToString();
            //BCC_Address = "aatm2005@gmail.com";//DT_Mail.Rows[0][""].ToString();
            Mail_Subject = DT_Mail.Rows[0]["Subject"].ToString();
        }
        if (To_Address != "")
        {
            System.Net.Mail.MailMessage message = new System.Net.Mail.MailMessage();

            message.To.Add(To_Address);
            if (CC_Address != "") { message.CC.Add(CC_Address); }
            if (BCC_Address != "") { message.Bcc.Add(BCC_Address); }
            
            if (Mail_Subject != "")
            {
                message.Subject = Mail_Subject;
            }
            else
            {
                message.Subject = "ALL Unit Allotment & Present Strength Reports";
            }
            message.From = new System.Net.Mail.MailAddress("PRECOT HR REPORT<autoreports@precot.com>", "PRECOT HR REPORT");
            message.Body = "Find the attachment for HR Module ALL Unit Allotment & Present Strength Reports. This mail Auto-Generate Don't Reply...";
            //message.Attachments.Add(new Attachment("test.pdf", "application/pdf"));

            message.Attachments.Add(new Attachment(new MemoryStream(MergeReports(All_Module_Report_files_Add).ToArray()), Attach_File_Name));

            message.IsBodyHtml = false;

            //SmtpClient client = new SmtpClient();

            //client.EnableSsl = true;
            //client.UseDefaultCredentials = false;
            //client.Credentials = new NetworkCredential("aatm2005@gmail.com", "Altius@2005");
            //client.Host = "smtp.gmail.com";
            //client.Port = 587;
            //client.DeliveryMethod = SmtpDeliveryMethod.Network;
            //client.Send(message);

            SmtpClient smtp = new SmtpClient();
            //smtp.Host = "smtp-mail.outlook.com";   // We use gmail as our smtp client
            smtp.Host = "smtp-mail.outlook.com";
            smtp.Port = 587;
            smtp.EnableSsl = true;
            smtp.UseDefaultCredentials = true;
            //smtp.Credentials = new System.Net.NetworkCredential("ncm@naveencotton.com", "Naveen-45675");
            smtp.Credentials = new System.Net.NetworkCredential("autoreports@precot.com", "Vsssjsss@2024");//automail@precot.com Precot@123

            smtp.Send(message);

            message.Attachments.Dispose();


            //Mail Code End

        }

        //Response.End();

    }
    //All_Module_Report_Generate_Single_File End

    //prepare the report bytes
    private byte[] PrepareBytes(Stream stream)
    {
        using (MemoryStream ms = new MemoryStream())
        {
            byte[] buffer = new byte[stream.Length];
            int read;
            while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
            {
                ms.Write(buffer, 0, read);
            }
            return ms.ToArray();
        }
    }

    //Merge the reports 
    private MemoryStream MergeReports(List<byte[]> files)
    {
        if (files.Count > 1)
        {
            PdfReader pdfFile;
            Document doc;
            PdfWriter pCopy;
            MemoryStream msOutput = new MemoryStream();

            pdfFile = new PdfReader(files[0]);

            doc = new Document();
            pCopy = new PdfSmartCopy(doc, msOutput);

            doc.Open();

            for (int k = 0; k < files.Count; k++)
            {
                pdfFile = new PdfReader(files[k]);
                for (int i = 1; i < pdfFile.NumberOfPages + 1; i++)
                {
                    ((PdfSmartCopy)pCopy).AddPage(pCopy.GetImportedPage(pdfFile, i));
                }
                pCopy.FreeReader(pdfFile);
            }

            pdfFile.Close();
            pCopy.Close();
            doc.Close();

            //Response.Clear();
            //Response.Buffer = false;
            //Response.AppendHeader("Content-Type", "application/pdf");
            //Response.AppendHeader("Content-Transfer-Encoding", "binary");
            //Response.AppendHeader("Content-Disposition", "attachment; filename=test.pdf");
            ////Response.Write("C:\\" + pdfFile);
            //Response.End();
            return msOutput;
        }
        else if (files.Count == 1)
        {
            return new MemoryStream(files[0]);
        }

        return null;
    }

    public void Report_Salary_Consolidate()
    {
        AutoDataTable.Columns.Add("CompanyName");
        AutoDataTable.Columns.Add("LocationName");
        AutoDataTable.Columns.Add("UnitII");

        AutoDataTable.Columns.Add("SNo");
        AutoDataTable.Columns.Add("Dept");
        AutoDataTable.Columns.Add("UnitI");
        AutoDataTable.Columns.Add("UnitIII");
        AutoDataTable.Columns.Add("UnitIV");
        AutoDataTable.Columns.Add("BasicSalary");



        SSQL = " Select LocCode,Sum(Emp_Count) as Emp_Count from  Employee_Allotment_Mst_New where LocCode <> 'Precot - H'";
        SSQL = SSQL + " group by LocCode";

        mDataSet = objdata.RptEmployeeMultipleDetails(SSQL);
        if (mDataSet.Rows.Count != 0)
        {
            for (int i = 0; i < mDataSet.Rows.Count; i++)
            {
                //Present Count
                SSQL = "Select Count(Present) as Present from LogTime_Days ";
                SSQL = SSQL + " where  LocCode='" + mDataSet.Rows[i]["LocCode"].ToString() + "' and CompCode='" + SessionCcode + "' and Present !='0.0' ";

                if (FromDate != "")
                {
                    SSQL = SSQL + " and Attn_Date_Str='" + FromDate + "' ";
                }
                presentDT = objdata.RptEmployeeMultipleDetails(SSQL);

                //Improper Count
                SSQL = "select Count(MachineID) as Improper";
                SSQL = SSQL + " from LogTime_Days   ";
                SSQL = SSQL + " where CompCode='" + SessionCcode.ToString() + "' ANd LocCode='" + mDataSet.Rows[i]["LocCode"].ToString() + "'";

                if (FromDate != "")
                {
                    SSQL = SSQL + " and Attn_Date_Str='" + FromDate + "' ";
                }
                SSQL = SSQL + " And TypeName='Improper'";
                improperDT = objdata.RptEmployeeMultipleDetails(SSQL);


                SSQL = "Select ManDayCost from ManDayCost  where CompCode ='" + SessionCcode.ToString() + "' ANd LocCode='" + mDataSet.Rows[i]["LocCode"].ToString() + "'";
                MancostDT = objdata.RptEmployeeMultipleDetails(SSQL);

                //Get Absent Count
                SSQL = " Select isnull(count(A.ExistingCode),0)[Absent] From LogTime_Days A ";
                SSQL = SSQL + " Inner join Employee_Mst B on B.ExistingCode=A.ExistingCode and B.CompCode=A.CompCode And B.LocCode=A.LocCode ";
                SSQL = SSQL + " Where A.CompCode='" + SessionCcode + "' and A.LocCode='" + mDataSet.Rows[i]["LocCode"].ToString() + "'";
                SSQL = SSQL + " and B.LocCode='" + mDataSet.Rows[i]["LocCode"].ToString() + "' and B.CompCode='" + SessionCcode + "' And A.Present=0 ";
                SSQL = SSQL + " And UPPER(DATENAME(weekday,CONVERT(datetime,A.Attn_Date,103)))<>UPPER(B.WeekOff) ";
                SSQL = SSQL + " And CONVERT(datetime,A.Attn_Date,105) = CONVERT(datetime,'" + FromDate + "',103) ";
                SSQL = SSQL + " And B.IsActive='Yes' and A.TimeIN = '' And A.TimeOut = ''";
                DataTable DT_ABS = new DataTable();
                DT_ABS = objdata.RptEmployeeMultipleDetails(SSQL);
                string Absent_Count = "0";
                if (DT_ABS.Rows.Count != 0) { Absent_Count = DT_ABS.Rows[0]["Absent"].ToString(); }

                //Get OT Hrs Total
                SSQL = " Select isnull(Sum(cast(OTHrs as decimal(18,2))),0) as OT from OTHours where CCode='" + SessionCcode + "' And LCode='" + mDataSet.Rows[i]["LocCode"].ToString() + "' and Convert(date,TranDate,103)=Convert(date,'" + FromDate + "',103)";
                DT_ABS = objdata.RptEmployeeMultipleDetails(SSQL);
                string OT_Total_Str = "0";
                if (DT_ABS.Rows.Count != 0) { OT_Total_Str = DT_ABS.Rows[0]["OT"].ToString(); }

                SSQL = "Select * from Company_Mst where CompCode='" + SessionCcode + "' ";
                dt = objdata.RptEmployeeMultipleDetails(SSQL);
                string name = dt.Rows[0]["CompName"].ToString();

                AutoDataTable.NewRow();
                AutoDataTable.Rows.Add();
                AutoDataTable.Rows[i]["CompanyName"] = name;
                AutoDataTable.Rows[i]["LocationName"] = mDataSet.Rows[i]["LocCode"].ToString();
                AutoDataTable.Rows[i]["UnitII"] = mDataSet.Rows[i]["Emp_Count"].ToString();
                AutoDataTable.Rows[i]["SNo"] = i + 1;
                AutoDataTable.Rows[i]["Dept"] = presentDT.Rows[0]["Present"].ToString();
                AutoDataTable.Rows[i]["UnitI"] = improperDT.Rows[0]["Improper"].ToString();
                AutoDataTable.Rows[i]["BasicSalary"] = MancostDT.Rows[0]["ManDayCost"].ToString();
                AutoDataTable.Rows[i]["UnitIII"] = Absent_Count.ToString();
                AutoDataTable.Rows[i]["UnitIV"] = OT_Total_Str.ToString();

            }
            ds.Tables.Add(AutoDataTable);
            ReportDocument report = new ReportDocument();
            report.Load(Server.MapPath("crystal_HR/UnitwiseConsolidate.rpt"));

            report.DataDefinition.FormulaFields["Date_Str"].Text = "'" + FromDate + "'";

            report.Database.Tables[0].SetDataSource(ds.Tables[0]);
            //report.ExportToHttpResponse(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, Response, false, "");
            //CrystalReportViewer1.ReportSource = report;
            Stream stream1 = report.ExportToStream(ExportFormatType.PortableDocFormat);
            All_Module_Report_files_Add.Add(PrepareBytes(stream1));
        }
    }

    public void Report_Dept_Allocation_Det()
    {
        //AutoDataTable.Columns.Add("CompanyName");
        //AutoDataTable.Columns.Add("LocationName");
        //AutoDataTable.Columns.Add("SNo");
        //AutoDataTable.Columns.Add("Dept");
        //AutoDataTable.Columns.Add("UnitI");
        //AutoDataTable.Columns.Add("UnitII");
        //AutoDataTable.Columns.Add("UnitIII");
        //AutoDataTable.Columns.Add("UnitIV");
        DataSet ds1 = new DataSet();
        DataTable DT_Dept_Allot = new DataTable();
        SSQL = " Select DeptName,isnull(Sum(PA_Allot),0) as PA_Allot,isnull(Sum(PB_Allot),0) as PB_Allot,isnull(Sum(PCO_Allot),0) as PCO_Allot,isnull(Sum(PC_Allot),0) as PC_Allot,";
        SSQL = SSQL + " isnull(Sum(PD_Allot),0) as PD_Allot,isnull(Sum(PK_Allot),0) as PK_Allot,isnull(Sum(PM_Allot),0) as PM_Allot,isnull(Sum(PA_Present),0) as PA_Present,";
        SSQL = SSQL + " isnull(Sum(PB_Present),0) as PB_Present,isnull(Sum(PCO_Present),0) as PCO_Present,isnull(Sum(PC_Present),0) as PC_Present,isnull(Sum(PD_Present),0) as PD_Present,";
        SSQL = SSQL + " isnull(Sum(PK_Present),0) as PK_Present,isnull(Sum(PM_Present),0) as PM_Present from (";
        SSQL = SSQL + " Select DeptName,isnull([PRECOT - A],0) as PA_Allot,isnull([PRECOT - B],0) as PB_Allot,isnull([PRECOT - CO],0) as PCO_Allot,isnull([PRECOT - C],0) as PC_Allot,";
        SSQL = SSQL + " isnull([PRECOT - D],0) as PD_Allot,isnull([PRECOT - K],0) as PK_Allot,isnull([PRECOT - M],0) as PM_Allot,'0'PA_Present,'0'PB_Present,'0'PCO_Present,'0'PC_Present,";
        SSQL = SSQL + " '0'PD_Present,'0'PK_Present,'0'PM_Present from (";
        SSQL = SSQL + " Select DeptName ,(LocCode) as Shift_Join, sum(Emp_Count) as Allot from Employee_Allotment_Mst_New where CompCode='" + SessionCcode + "'";
        SSQL = SSQL + " group by DeptName, LocCode ) as p  pivot (max(Allot) for Shift_Join   in ( [PRECOT - A],[PRECOT - B],[PRECOT - CO],[PRECOT - C],[PRECOT - D],[PRECOT - K],[PRECOT - M] )) as pvtt";
        SSQL = SSQL + " Union all";
        SSQL = SSQL + " Select DeptName,'0'PA_Allot,'0'PB_Allot,'0'PCO_Allot,'0'PC_Allot,'0'PD_Allot,'0'PK_Allot,'0'PM_Allot,isnull([PRECOT - A],0) as PA_Present,isnull([PRECOT - B],0) as PB_Present,isnull([PRECOT - CO],0) as PCO_Present,";
        SSQL = SSQL + " isnull([PRECOT - C],0) as PC_Present,isnull([PRECOT - D],0) as PD_Present,isnull([PRECOT - K],0) as PK_Present,isnull([PRECOT - M],0) as PM_Present from (";
        SSQL = SSQL + " Select DeptName ,(LocCode) as Shift_Join, Count(MachineID) as Present from Logtime_days where CompCode='" + SessionCcode + "' and Present <> 0 and Convert(date,Attn_Date,103)=Convert(date,'" + FromDate + "',103)";
        SSQL = SSQL + " group by DeptName, LocCode ) as p  pivot (max(Present) for Shift_Join   in ( [PRECOT - A],[PRECOT - B],[PRECOT - CO],[PRECOT - C],[PRECOT - D],[PRECOT - K],[PRECOT - M] )) as pvtt";
        SSQL = SSQL + " ) as P group by DeptName Order by DeptName";

        DT_Dept_Allot = objdata.RptEmployeeMultipleDetails(SSQL);
        if (DT_Dept_Allot.Rows.Count != 0)
        {
            SSQL = "Select * from Company_Mst where CompCode='" + SessionCcode + "' ";
            dt = objdata.RptEmployeeMultipleDetails(SSQL);
            string name = "";
            if (dt.Rows.Count != 0)
            {
                name = dt.Rows[0]["CompName"].ToString();
            }

            //for (int i = 0; i < mDataSet.Rows.Count; i++)
            //{
            //    SSQL = "Select * from Company_Mst where CompCode='" + SessionCcode + "' ";
            //    dt = objdata.RptEmployeeMultipleDetails(SSQL);
            //    string name = dt.Rows[0]["CompName"].ToString();

            //    AutoDataTable.NewRow();
            //    AutoDataTable.Rows.Add();
            //    AutoDataTable.Rows[i]["CompanyName"] = name;
            //    AutoDataTable.Rows[i]["LocationName"] = SessionLcode;
            //    AutoDataTable.Rows[i]["SNo"] = i + 1;
            //    AutoDataTable.Rows[i]["Dept"] = mDataSet.Rows[i]["DeptName"].ToString();
            //    AutoDataTable.Rows[i]["UnitI"] = mDataSet.Rows[i]["UnitI"].ToString();
            //    AutoDataTable.Rows[i]["UnitII"] = mDataSet.Rows[i]["UnitII"].ToString();
            //    AutoDataTable.Rows[i]["UnitIII"] = mDataSet.Rows[i]["UnitIII"].ToString();
            //    AutoDataTable.Rows[i]["UnitIV"] = mDataSet.Rows[i]["UnitIV"].ToString();
            //}
            ds1.Tables.Add(DT_Dept_Allot);
            ReportDocument report1 = new ReportDocument();
            report1.Load(Server.MapPath("crystal_HR/DeptmentAllotment.rpt"));

            //report1.DataDefinition.FormulaFields["Company_Name"].Text = "'" + name + "'";
            //report1.DataDefinition.FormulaFields["Shift_Date"].Text = "'" + FromDate + "'";

            report1.Database.Tables[0].SetDataSource(ds1.Tables[0]);
            //report.ExportToHttpResponse(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, Response, false, "");
            //CrystalReportViewer1.ReportSource = report;

            Stream stream1 = report1.ExportToStream(ExportFormatType.PortableDocFormat);
            All_Module_Report_files_Add.Add(PrepareBytes(stream1));
        }
    }
}