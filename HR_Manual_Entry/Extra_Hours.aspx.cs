using Altius.BusinessAccessLayer.BALDataAccess;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Extra_Hours : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();

    string SessionCcode;
    string SessionLcode;
    string SessionUserID;
    string SessionUserName;
    string SessionRights;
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
        //SessionRights = Session["Rights"].ToString();

        if (!IsPostBack)
        {
            Page.Title = "PREMIER :: Manual Extra Hours";
            Initial_Data_Referesh();
            // Load_OLD_data();
            Load_Data();

        }

        Load_OLD_data();

    }

    private void Load_Data()
    {
        try
        {
            string query = "";
            DataTable DT = new DataTable();

            query = " Select TokenNo,EmpName,ONDutyFromDate,ONDutyToDate,Days,FromArea,ToArea,Reason,FDate, ";
            query = query + " TDate,Total_hrs,Session From OnDuty_Mst Where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
            query = query + " And Status='0' And WorkType='Extra Hours' And Reason='Extra Hours Bulk Upload'";

            DT = objdata.RptEmployeeMultipleDetails(query);

            ViewState["ItemTable"] = DT;
            Repeater1.DataSource = DT;
            Repeater1.DataBind();
        }
        catch (Exception ex)
        {

        }
    }

    private void Initial_Data_Referesh()
    {
        DataTable dt = new DataTable();

        dt.Columns.Add(new DataColumn("TokenNo", typeof(string)));
        dt.Columns.Add(new DataColumn("EmpName", typeof(string)));
        dt.Columns.Add(new DataColumn("ONDutyFromDate", typeof(string)));
        dt.Columns.Add(new DataColumn("FDate", typeof(string)));
        dt.Columns.Add(new DataColumn("TDate", typeof(string)));
        dt.Columns.Add(new DataColumn("Total_hrs", typeof(string)));

        Repeater1.DataSource = dt;
        Repeater1.DataBind();

        ViewState["ItemTable"] = dt;

        //dt = Repeater1.DataSource;
    }

    private void Load_OLD_data()
    {
        DataTable dt = new DataTable();
        dt = (DataTable)ViewState["ItemTable"];
        Repeater1.DataSource = dt;
        Repeater1.DataBind();
    }

    protected void btnExcelUpload_Click(object sender, EventArgs e)
    {
        try
        {
            bool Errflag = false;

            string pathToSave = "/asset/Uploads/Extra/";

            if (FileUpload.HasFile)
            {
                if (!Directory.Exists(Server.MapPath(pathToSave)))
                {
                    Directory.CreateDirectory(Server.MapPath(pathToSave));
                }
                FileUpload.SaveAs(Server.MapPath(pathToSave + FileUpload.FileName));
            }

            if (!Errflag)
            {
                DataRow dr;
                DataTable DT = new DataTable();

                if (Path.GetExtension(FileUpload.FileName) == ".xlsx")
                {
                    ExcelPackage.LicenseContext = LicenseContext.Commercial;
                    ExcelPackage package = new ExcelPackage(FileUpload.FileContent);

                    ExcelWorksheet worksheet = package.Workbook.Worksheets.First();

                    foreach (var firstRowCell in worksheet.Cells[1, 1, 1, worksheet.Dimension.End.Column])
                    {
                        DT.Columns.Add(firstRowCell.Text);
                    }
                    for (var rowNumber = 2; rowNumber <= worksheet.Dimension.End.Row; rowNumber++)
                    {
                        var row = worksheet.Cells[rowNumber, 1, rowNumber, worksheet.Dimension.End.Column];
                        var newrow = DT.NewRow();
                        foreach (var cell in row)
                        {
                            newrow[cell.Start.Column - 1] = cell.Text;
                        }
                        DT.Rows.Add(newrow);
                    }
                }

                string query = "";

                if (DT.Rows.Count > 0)
                {
                    DataTable dtExcel = new DataTable();
                    DataTable dt = new DataTable();
                    string InTime = "";
                    string OutTime = "";
                    decimal TotalHrs = 0;

                    for (int j = 0; j < DT.Rows.Count; j++)
                    {
                        //Activate Check
                        string SSQL = "";
                        SSQL = " Select FirstName,DeptName,SubSection_Name from Employee_Mst Where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' And ";
                        SSQL = SSQL + " ExistingCode='" + DT.Rows[j]["Emp No"].ToString() + "' and IsActive='Yes'";

                        dtExcel = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (dtExcel.Rows.Count > 0)
                        {

                        }
                        else
                        {
                            Errflag = true;
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('This Employee Already Deactive, " + DT.Rows[j]["Emp No"].ToString() + "..');", true);
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('This Employee Already Deactive, " + DT.Rows[j]["Emp No"].ToString() + "..');", true);

                        }
                    }

                    if (!Errflag)
                    {

                        for (int i = 0; DT.Rows.Count > i; i++)
                        {


                            //if(InTime != "" && OutTime !="")
                            //{
                            //    DateTime In = System.Convert.ToDateTime(InTime);
                            //    DateTime Out = System.Convert.ToDateTime(OutTime);
                            //    TimeSpan ts = new TimeSpan();
                            //    ts = Out.Subtract(In);

                            //    TotalHrs = (ts.Hours);

                            //    if (Convert.ToDecimal(ts.Minutes) >= Convert.ToDecimal(15) && Convert.ToDecimal(ts.Minutes) <= Convert.ToDecimal(44))
                            //    {
                            //        TotalHrs = (Convert.ToDecimal(TotalHrs) + Convert.ToDecimal(0.5));
                            //    }

                            //    if (Convert.ToDecimal(ts.Minutes) >= Convert.ToDecimal(45) && Convert.ToDecimal(ts.Minutes) <= Convert.ToDecimal(59))
                            //    {
                            //        TotalHrs = (Convert.ToDecimal(TotalHrs) + Convert.ToDecimal(1));
                            //    }

                            //}
                            //else
                            //{
                            //    TotalHrs = 0;
                            //}

                            query = " Select * from OnDuty_Mst Where CompCode='" + SessionCcode + "' and  LocCode='" + SessionLcode + "' and TokenNo='" + DT.Rows[i]["Emp No"].ToString() + "' ";
                            query = query + " And Convert(Date,ONDutyFromDate,103)= Convert(date,'" + DT.Rows[i]["Date"].ToString() + "',103) ";

                            dt = objdata.RptEmployeeMultipleDetails(query);
                            if (dt.Rows.Count > 0)
                            {

                                query = " Delete from OnDuty_Mst Where CompCode='" + SessionCcode + "' and  LocCode='" + SessionLcode + "' and TokenNo='" + DT.Rows[i]["Emp No"].ToString() + "' ";
                                query = query + " And Convert(Date,ONDutyFromDate,103)= Convert(date,'" + DT.Rows[i]["Date"].ToString() + "',103) ";
                                objdata.RptEmployeeMultipleDetails(query);
                            }

                            query = " Insert into OnDuty_Mst(CompCode,LocCode,TokenNo,EmpName,ONDutyFromDate,ONDutyToDate,Days,FromArea,ToArea,Reason,Status,FDate, ";
                            query = query + " TDate,Applied_on,Total_hrs,WorkType,Session)Values('" + SessionCcode + "','" + SessionLcode + "','" + DT.Rows[i]["Emp No"] + "', ";
                            query = query + " '" + DT.Rows[i]["EmpName"] + "','" + DT.Rows[i]["Date"] + "','" + DT.Rows[i]["Date"] + "','1', ";
                            query = query + " '','','Extra Hours Bulk Upload','0','" + DT.Rows[i]["From Time"] + "','" + DT.Rows[i]["To Time"] + "' ";
                            query = query + " , '" + DateTime.Now.ToString("dd/MM/yyyy") + "','" + DT.Rows[i]["Total Hrs"] + "','Extra Hours','Both') ";
                            objdata.RptEmployeeMultipleDetails(query);


                        }

                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "alert('Extra Hours Upload Successfully.!');", true);
                        Load_Data();
                    }





                }


            }

        }
        catch (Exception ex)
        {
            lblErr.Text = ex.ToString();
        }

    }

    protected void btnExcelDownLoad_Click(object sender, EventArgs e)
    {
        DataTable DT = new DataTable();
        try
        {
            ExcelPackage.LicenseContext = LicenseContext.Commercial;
            ExcelPackage excel = new ExcelPackage();
            var workSheet = excel.Workbook.Worksheets.Add("Sheet1");
            workSheet.TabColor = System.Drawing.Color.Black;
            workSheet.DefaultRowHeight = 12;
            //Header of table  
            //  
            workSheet.Row(1).Height = 20;
            workSheet.Row(1).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            workSheet.Row(1).Style.Font.Bold = true;
            workSheet.Cells[1, 1].Value = "Emp No";
            workSheet.Cells[1, 2].Value = "EmpName";
            workSheet.Cells[1, 3].Value = "Date";
            workSheet.Cells[1, 4].Value = "From Time";
            workSheet.Cells[1, 5].Value = "To Time";
            workSheet.Cells[1, 6].Value = "Total Hrs";


            workSheet.Column(1).AutoFit();
            workSheet.Column(2).AutoFit();
            workSheet.Column(3).AutoFit();
            workSheet.Column(4).AutoFit();
            workSheet.Column(5).AutoFit();
            workSheet.Column(6).AutoFit();


            string excelName = "Extra_Hours" + Convert.ToDateTime(DateTime.Now).ToString("mmss");
            using (var memoryStream = new MemoryStream())
            {
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", "attachment; filename=" + excelName + ".xlsx");
                excel.SaveAs(memoryStream);
                memoryStream.WriteTo(Response.OutputStream);
                Response.Flush();
                Response.End();
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void btnDeleteEnquiry_Grid_Command(object sender, CommandEventArgs e)
    {

    }

    protected void btnEditIssueEntry_Grid_Command(object sender, CommandEventArgs e)
    {

    }

    //protected void btnSave_Click(object sender, EventArgs e)
    //{

    //}

    //protected void btnClear_Click(object sender, EventArgs e)
    //{

    //}
}
