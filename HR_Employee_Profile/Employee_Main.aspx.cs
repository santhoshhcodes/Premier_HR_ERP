using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using Altius.BusinessAccessLayer.BALDataAccess;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

public partial class HR_Employee_Profile_Employee_Main : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();
    TransactionNoGenerate CommonClass_Function = new TransactionNoGenerate();
    string SessionCcode;
    string SessionLcode;
    string SessionUserID;
    string SessionUserName;
    string SessionRights;
    string SessionAdmin;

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
        SessionAdmin = Session["Isadmin"].ToString();
        if (!IsPostBack)
        {
            Page.Title = "PREMIER | Employee Details";
            HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Menu-EmployeeProfile"));
            //li.Attributes.Add("class", "has-sub active open");

            Session.Remove("MachineID_Apprv");
        }
        CreateEmployeeDisplay();
    }

    protected void GridEditEntryClick(object sender, CommandEventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;

        RRights_Check = CommonClass_Function.ModifyRights_Check(SessionCcode, SessionLcode, SessionUserID, "6", "3", "Employee Profile");
        RRights_Check = true;
        if (RRights_Check == false)
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to edit...');", true);
        }
        if (!EErrFlag)
        {
            Session.Remove("MachineID_Apprv");
            Session["MachineID"] = e.CommandName.ToString();
            Response.Redirect("EmployeeDetails.aspx");
        }
    }

    protected void lbtnAdd_Click(object sender, EventArgs e)
    {
        bool EErrFlag = false;
        bool RRights_Check = false;

        RRights_Check = CommonClass_Function.AddRights_Check(SessionCcode, SessionLcode, SessionUserID, "6", "3", "Employee Profile");

        if (RRights_Check == false)
        {
            EErrFlag = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You Do Not Have Rights to Add...');", true);
        }
        if (!EErrFlag)
        {
            Session.Remove("MachineID");
            Response.Redirect("EmployeeDetails.aspx");
        }
    }
    public void CreateEmployeeDisplay()
    {
        DataTable dtDisplay = new DataTable();
        string IsActive = "";
        string EmpStatus = "";
        string SSQL = "";

        if (rbtnIsActive.SelectedValue == "1" || rbtnIsActive.SelectedValue == "2")
        {
            if (rbtnIsActive.SelectedValue == "1")
            {
                IsActive = "Yes";
            }
            else if (rbtnIsActive.SelectedValue == "2")
            {
                IsActive = "No";
            }

            SSQL = "select MachineID,ExistingCode,FirstName,CatName,Gender,DeptName,Designation,CONVERT(varchar(10),BirthDate,103) as DOB, ";
            SSQL = SSQL + " CONVERT(varchar(10),DOJ,103) as DOJ From Employee_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
            SSQL = SSQL + " And IsActive='" + IsActive + "'";

            if (SessionAdmin == "2")
            {
                SSQL = SSQL + " And Eligible_PF='1'";
            }

            SSQL = SSQL + " Order by ExistingCode Asc";

        }
        if (rbtnIsActive.SelectedValue == "3" || rbtnIsActive.SelectedValue == "4")
        {
            if (rbtnIsActive.SelectedValue == "3")
            {
                EmpStatus = "Pending";
            }
            else if (rbtnIsActive.SelectedValue == "4")
            {
                EmpStatus = "Cancel";
            }
            SSQL = "Select  ES.MachineID,ENJ.ExistingCode,ENJ.FirstName,ENJ.CatName,ENJ.Gender,ENJ.DeptName,ENJ.Designation,CONVERT(varchar(10),ENJ.BirthDate,103) as DOB,";
            SSQL = SSQL + " CONVERT(varchar(10),ENJ.DOJ,103) as DOJ From Employee_Mst_New_Emp ENJ inner join Employee_Mst_Status ES on ES.CompCode=ENJ.CompCode";
            SSQL = SSQL + " And ES.LocCode=ENJ.LocCode And ES.Token_No=ENJ.ExistingCode And ES.MachineID=ENJ.MachineID where ENJ.CompCode='" + SessionCcode + "'";
            SSQL = SSQL + " And ENJ.LocCode='" + SessionLcode + "' And ES.CompCode='" + SessionCcode + "' AND ES.LocCode='" + SessionLcode + "' And ENJ.IsActive='Yes'";
            SSQL = SSQL + " And ES.Emp_Status='" + EmpStatus + "' Order by ES.Token_No Asc";
        }


        dtDisplay = objdata.RptEmployeeMultipleDetails(SSQL);

        //dtdDisplay = objdata.EmployeeDisplay(SessionCcode,SessionLcode);
        if (dtDisplay.Rows.Count > 0)
        {
            Repeater1.DataSource = dtDisplay;
            Repeater1.DataBind();
        }


    }

    protected void rbtnIsActive_SelectedIndexChanged(object sender, EventArgs e)
    {
        CreateEmployeeDisplay();

    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        DataTable Doc_dt = new DataTable();

        if (txtAdharNo.Text != "")
        {
            string SSQL = "";
            //"Select EM.ExistingCode,EM.LocCode from Employee_Doc_Mst ED inner join Employee_Mst EM on ED.EmpNo=EM.EmpNo";
            //SSQL = SSQL + " Where ED.CompCode='" + SessionCcode + "' and EM.CompCode='" + SessionCcode + "' and DocNo='" + txtAdharNo.Text + "'";
            //SSQL = SSQL + " And DocType='Adhar Card'";

            SSQL = "Select ExistingCode,LocCode from Employee_Doc_Mst where CompCode='" + SessionCcode + "' And DocType ='Adhar Card' and DocNo='" + txtAdharNo.Text + "'";

            Doc_dt = objdata.RptEmployeeMultipleDetails(SSQL);

            if (Doc_dt.Rows.Count != 0)
            {
                txtTokenNo.Text = Doc_dt.Rows[0]["ExistingCode"].ToString();
                txtLocation.Text = Doc_dt.Rows[0]["LocCode"].ToString();
            }
            else
            {
                txtTokenNo.Text = "";
                txtLocation.Text = "";
            }
        }
        else
        {
            txtTokenNo.Text = "";
            txtLocation.Text = "";
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('Enter the ADHAR NO...');", true);
        }
    }


    private static readonly string[] TemplateHeaders = new string[] {
        "ShiftType","TypeName","EmpNo","CatName","CatNo","SubCatName","ExistingCode","MachineID","oldEmpno","Title","FirstName","Gender","Nationality","BirthDate","Age","MaritalStatus","DOJ","Dept","Sub-Dept","Designation","PayPeriod_Desc","BaseSalary","PFNo","PFTrust","Nominee","ESINo","StdWrkHrs","OTEligible","Qualification","FamilyDetails","RecuritmentThro","BloodGroup","Handicapped","Height","Weight","Address1","BankName","AccountNo","EmpStatus","IsActive","Wages","RecutersMob","parentsMobile","ParentsPhone","EmployeeMobile","Religion","BusNo","Refrence","Permanent_Dist","Present_Dist","WeekOff","Adolescent","Adolescent_Status","ESICode","PFDOJ","ESIDOJ","IFSC_Code","Emp_Permn_Date","Eligible_PF","Eligible_ESI","BusRoute","RoomNo","Adhar_No","Ration_Card","PanCard","Smart_Card","Taluk_Perm","Taluk_Present","Adolescent_Completed","Adolescent_Comple_Date","Vehicles_Type","Division","PF_Code","UAN","StateName","DOR","MW_Local","OtherState","Salary_Through","OT_Salary","Handicapped_Reason","RecuritmentUnit","RecuriterName","MotnerName","GuardianName","GuardianMobile","NomineeRelation","PFNo_New","Account_Holder_Name","Basic_Sal_Part","DA_Sal_Part","HRA_Sal_Part","WA_Sal_Part","SPL_Allow_Part","Other_Allow_Part","Eligible_TDS","TDS_Perc","Description","ExpNotes","PF_Goverment_Check","Recruitment_Remarks","VehicleNo","Report_Person_ID","Report_Person_Name","ResignDate","SubSection_ID","SubSection_Name","Roster_Name","Report_Person_ID1","Report_Person_Name1","Pensionscheme","PeofeessionalTax","LWF","HolidayEligible","MultiUnit","Emp_Management","Cost_Centre","Business_Unit","Profit_Centre","Flag_Status","ALWCategory","WorkArea","StartNo","Commission_Type","Commission_Fixed_Amt","Commission_Day_Rate","Agent_Advance_Amt","VPF_Type","Total_Gross","EPF_Fixed","Bonus_Fixed","GTY_Fixed","LIC","Eligible_HRD","HRD_Type","Eligible_Temple","Eligible_Education","Eligible_HouseRent","Eligible_Weaver","Eligible_AttnIncentive","Eligible_SPG","SPG_Amt","Eligible_WeavingAllow","Weaving_Allow_Amt","LocCode"
    };

    protected void btnDownload_Click(object sender, EventArgs e)
    {
        try
        {
            ExcelPackage.LicenseContext = LicenseContext.Commercial;
            ExcelPackage excel = new ExcelPackage();
            var workSheet = excel.Workbook.Worksheets.Add("Sheet1");
            workSheet.TabColor = System.Drawing.Color.Black;
            workSheet.DefaultRowHeight = 12;
            workSheet.Row(1).Height = 20;
            workSheet.Row(1).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            workSheet.Row(1).Style.Font.Bold = true;

            for (int i = 0; i < TemplateHeaders.Length; i++)
            {
                workSheet.Cells[1, i + 1].Value = TemplateHeaders[i];
                workSheet.Column(i + 1).AutoFit();
            }

            foreach (string yn in new string[] { "Eligible_PF", "Eligible_ESI" })
            {
                int c = Array.IndexOf(TemplateHeaders, yn) + 1;
                var dv = workSheet.DataValidations.AddListValidation(workSheet.Cells[2, c, 1001, c].Address);
                dv.Formula.Values.Add("Yes");
                dv.Formula.Values.Add("No");
                dv.ShowErrorMessage = true;
                dv.ErrorTitle = "Invalid value";
                dv.Error = "Select Yes or No";
            }

            string excelName = "Employee Details" + Convert.ToDateTime(DateTime.Now).ToString("mmss");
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
            //lblErrorMsg.Text = ex.Message.ToString();
        }
    }

    // ---------- Upload: reads the Excel (.xlsx / .xlsm / .xls) and saves straight into Employee_Mst (no approval) ----------
    protected void btnUpload_Click(object sender, EventArgs e)
    {
        try
        {
            if (!fuEmpUpload.HasFile)
            {
                UploadAlert("Choose the Excel file..!");
                return;
            }
            string ext = Path.GetExtension(fuEmpUpload.FileName).ToLower();
            if (ext != ".xlsx" && ext != ".xlsm" && ext != ".xls")
            {
                UploadAlert("Upload an Excel file (.xls, .xlsx or .xlsm)..!");
                return;
            }

            // Employee_Mst column names / data types
            DataTable dtCols = objdata.RptEmployeeMultipleDetails("Select Top 0 * From Employee_Mst");
            var colTypes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (DataColumn dc in dtCols.Columns)
            {
                Type ty = dc.DataType;
                string tn = "nvarchar";
                if (ty == typeof(DateTime)) tn = "datetime";
                else if (ty == typeof(bool)) tn = "bit";
                else if (ty == typeof(byte) || ty == typeof(short) || ty == typeof(int) || ty == typeof(long) || ty == typeof(decimal) || ty == typeof(double) || ty == typeof(float)) tn = "decimal";
                colTypes[dc.ColumnName] = tn;
            }

            // max text length of every Employee_Mst column, so over-long Excel values can be trimmed instead of failing the insert
            var colLens = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            try
            {
                DataTable dtLen = objdata.RptEmployeeMultipleDetails("Select COLUMN_NAME, CHARACTER_MAXIMUM_LENGTH From INFORMATION_SCHEMA.COLUMNS Where TABLE_NAME='Employee_Mst' And CHARACTER_MAXIMUM_LENGTH Is Not Null");
                foreach (DataRow dl in dtLen.Rows)
                {
                    int ml;
                    if (int.TryParse(dl["CHARACTER_MAXIMUM_LENGTH"].ToString(), out ml) && ml > 0) colLens[dl["COLUMN_NAME"].ToString()] = ml;
                }
            }
            catch { }
            var trimmedCols = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // columns that do NOT allow NULL and have no database default (identity / timestamp columns excluded):
            // when the Excel cell is blank they get 0 / '' / 1900-01-01 instead of failing the insert
            // value = true when the column has a database DEFAULT (then the DEFAULT keyword is used)
            var notNullCols = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
            try
            {
                DataTable dtNn = objdata.RptEmployeeMultipleDetails("Select COLUMN_NAME, COLUMN_DEFAULT From INFORMATION_SCHEMA.COLUMNS Where TABLE_NAME='Employee_Mst' And IS_NULLABLE='NO' And DATA_TYPE Not In ('timestamp','rowversion') And COLUMNPROPERTY(OBJECT_ID('Employee_Mst'), COLUMN_NAME, 'IsIdentity')=0 And COLUMNPROPERTY(OBJECT_ID('Employee_Mst'), COLUMN_NAME, 'IsComputed')=0");
                foreach (DataRow dn in dtNn.Rows) notNullCols[dn["COLUMN_NAME"].ToString()] = !(dn["COLUMN_DEFAULT"] == DBNull.Value);
            }
            catch { }

            // known location codes (longest first) - a CatName such as PSWWRK / PSWSTF starting with one of them selects that location
            var knownLocs = new List<string>();
            try
            {
                DataTable dtLoc = objdata.RptEmployeeMultipleDetails("Select Distinct LocCode From Employee_Mst Where CompCode='" + SessionCcode.Replace("'", "''") + "' And LocCode Is Not Null And LocCode<>''");
                foreach (DataRow dlc in dtLoc.Rows) knownLocs.Add(dlc["LocCode"].ToString().Trim());
                knownLocs = knownLocs.Where(x => x.Length >= 2).OrderByDescending(x => x.Length).ToList();
            }
            catch { }
            var savedByLoc = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            int saved = 0, skipped = 0;
            string firstError = "";

            // first sheet of the file as a plain grid (row 0 = headings), works for .xls and .xlsx / .xlsm
            List<object[]> grid = ReadGrid(fuEmpUpload.PostedFile.InputStream, ext);
            if (grid.Count == 0)
            {
                UploadAlert("The Excel file is empty..!");
                return;
            }

            int headRow = 0;
            int firstRow = 1;
            int lastRow = grid.Count - 1;
            int firstCol = 0;
            int lastCol = grid[0].Length - 1;

            // heading -> real Employee_Mst column (CompCode / LocCode always come from the login)
            var map = new List<KeyValuePair<int, string>>();
            var used = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int c = firstCol; c <= lastCol; c++)
            {
                object hv = grid[headRow][c];
                string h = hv == null ? "" : hv.ToString().Trim();
                if (h == "") continue;
                // renamed template headings -> real Employee_Mst columns
                if (h.Equals("Department", StringComparison.OrdinalIgnoreCase)) h = "DeptGrp";
                else if (h.Equals("Sub-Department", StringComparison.OrdinalIgnoreCase)) h = "DeptName";
                string real = colTypes.Keys.FirstOrDefault(k => k.Equals(h, StringComparison.OrdinalIgnoreCase));
                if (real == null || !used.Add(real)) continue;
                map.Add(new KeyValuePair<int, string>(c, real));
            }

            for (int r = firstRow; r <= lastRow; r++)
            {
                var raw = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                bool any = false;
                foreach (var m in map)
                {
                    object cellVal = m.Key < grid[r].Length ? grid[r][m.Key] : null;
                    string txt = CellText(cellVal, colTypes[m.Value]);
                    raw[m.Value] = txt;
                    if (txt != "") any = true;
                }
                if (!any) continue;                       // blank row

                // Excel has Yes / No for these two columns; the database keeps 1 (Yes) / 2 (No) like the Employee Details page
                foreach (string yn in new string[] { "Eligible_PF", "Eligible_ESI" })
                {
                    if (raw.ContainsKey(yn)) raw[yn] = YesNoToCode(raw[yn]);
                }

                string empNo = raw.ContainsKey("EmpNo") ? raw["EmpNo"] : "";
                if (empNo == "" && raw.ContainsKey("MachineID")) empNo = raw["MachineID"];
                if (empNo == "") { skipped++; continue; }
                raw["EmpNo"] = empNo;
                if (!raw.ContainsKey("MachineID") || raw["MachineID"] == "") raw["MachineID"] = empNo;
                if ((!raw.ContainsKey("ExistingCode") || raw["ExistingCode"] == "") && colTypes.ContainsKey("ExistingCode")) raw["ExistingCode"] = empNo;

                // company / location come from the Excel (CompCode / LocCode columns); blank -> the logged-in company / location
                string rowComp = (raw.ContainsKey("CompCode") && raw["CompCode"] != "") ? raw["CompCode"].Trim() : SessionCcode;
                string rowLoc = (raw.ContainsKey("LocCode") && raw["LocCode"] != "") ? raw["LocCode"].Trim() : "";
                if (rowLoc == "")
                {
                    // no LocCode column -> take it from CatName (PSWWRK / PSWSTF -> PSW), else the logged-in location
                    rowLoc = SessionLcode;
                    string catNm = raw.ContainsKey("CatName") ? raw["CatName"].Trim() : "";
                    foreach (string kl in knownLocs)
                    {
                        if (catNm.StartsWith(kl, StringComparison.OrdinalIgnoreCase)) { rowLoc = kl; break; }
                    }
                }

                // already in Employee_Mst for this company / location -> skip
                DataTable dtDup = objdata.RptEmployeeMultipleDetails("Select EmpNo From Employee_Mst Where CompCode='" + rowComp.Replace("'", "''") + "' And LocCode='" + rowLoc.Replace("'", "''") + "' And EmpNo='" + empNo.Replace("'", "''") + "'");
                if (dtDup.Rows.Count != 0) { skipped++; continue; }

                // defaults used by the Employee Details form when the sheet does not give a value
                SetDefault(raw, colTypes, "TypeName", "REGULAR");
                SetDefault(raw, colTypes, "EmpPrefix", "A");
                SetDefault(raw, colTypes, "IsActive", "Yes");
                SetDefault(raw, colTypes, "EmpStatus", "ON ROLL");
                SetDefault(raw, colTypes, "MachineID_Encrypt", EncryptMachineId(raw["MachineID"]));
                SetDefault(raw, colTypes, "Created_By", SessionUserName);
                if (raw.ContainsKey("StdWrkHrs")) SetDefault(raw, colTypes, "Calculate_Work_Hours", raw["StdWrkHrs"]);

                var cols = new List<string>();
                var vals = new List<string>();
                cols.Add("[CompCode]"); vals.Add("'" + rowComp.Replace("'", "''") + "'");
                cols.Add("[LocCode]"); vals.Add("'" + rowLoc.Replace("'", "''") + "'");
                foreach (var kv in raw)
                {
                    if (kv.Key.Equals("CompCode", StringComparison.OrdinalIgnoreCase) || kv.Key.Equals("LocCode", StringComparison.OrdinalIgnoreCase)) continue;
                    string cellTxt = kv.Value ?? "";
                    int maxLen;
                    if (colTypes[kv.Key] == "nvarchar" && colLens.TryGetValue(kv.Key, out maxLen) && cellTxt.Length > maxLen)
                    {
                        cellTxt = cellTxt.Substring(0, maxLen);
                        trimmedCols.Add(kv.Key + "(" + maxLen + ")");
                    }
                    cols.Add("[" + kv.Key + "]");
                    string lit = SqlLiteral(colTypes[kv.Key], cellTxt);
                    bool hasDef;
                    if (lit == "NULL" && notNullCols.TryGetValue(kv.Key, out hasDef)) lit = hasDef ? "DEFAULT" : DefaultLiteral(colTypes[kv.Key]);
                    vals.Add(lit);
                }
                // NOT NULL columns without a database default that are not in the sheet at all
                foreach (var nnKv in notNullCols)
                {
                    string nn = nnKv.Key;
                    if (nnKv.Value) continue;
                    if (raw.ContainsKey(nn) || nn.Equals("CompCode", StringComparison.OrdinalIgnoreCase) || nn.Equals("LocCode", StringComparison.OrdinalIgnoreCase) || nn.Equals("Created_Date", StringComparison.OrdinalIgnoreCase)) continue;
                    if (!colTypes.ContainsKey(nn)) continue;
                    cols.Add("[" + nn + "]"); vals.Add(DefaultLiteral(colTypes[nn]));
                }
                if (colTypes.ContainsKey("Created_Date") && !raw.ContainsKey("Created_Date"))
                {
                    cols.Add("[Created_Date]"); vals.Add("GetDate()");
                }

                string ins = "Insert Into Employee_Mst (" + string.Join(",", cols.ToArray()) + ") Values (" + string.Join(",", vals.ToArray()) + ")";
                try
                {
                    objdata.RptEmployeeMultipleDetails(ins);
                    saved++;
                    int lc; savedByLoc.TryGetValue(rowLoc, out lc); savedByLoc[rowLoc] = lc + 1;
                }
                catch (Exception exIns)
                {
                    skipped++;
                    if (firstError == "") firstError = (exIns.InnerException != null ? exIns.InnerException.Message : exIns.Message);
                }
            }

            string msg = "Employee Details Uploaded Successfully..! (" + saved + " saved";
            if (skipped > 0) msg += ", " + skipped + " skipped - already exists / invalid";
            msg += ")";
            //if (savedByLoc.Count > 0) msg += " Saved by location: " + string.Join(", ", savedByLoc.Select(x => x.Key + "=" + x.Value).ToArray()) + ".";
            //if (trimmedCols.Count > 0) msg += " Long values trimmed in: " + string.Join(", ", trimmedCols.ToArray()) + ".";
            if (firstError != "") msg += " Error: " + firstError;
            UploadAlert(msg);
            CreateEmployeeDisplay();
        }
        catch (Exception ex)
        {
            UploadAlert("Upload failed: " + ex.Message + (ex.InnerException != null ? " - " + ex.InnerException.Message : ""));
        }
    }

    // ---------- reads the first sheet into a plain grid (row 0 = headings) ----------
    // .xlsx / .xlsm -> EPPlus (as before) ; .xls -> OleDb (built into Windows, nothing to install on most servers)
    private static List<object[]> ReadGrid(Stream stream, string ext)
    {
        if (ext == ".xls") return ReadGridXls(stream);

        var grid = new List<object[]>();
        ExcelPackage.LicenseContext = LicenseContext.Commercial;
        using (var pkg = new ExcelPackage(stream))
        {
            var ws = pkg.Workbook.Worksheets.First();
            if (ws.Dimension == null) return grid;

            int sr = ws.Dimension.Start.Row, er = ws.Dimension.End.Row;
            int sc = ws.Dimension.Start.Column, ec = ws.Dimension.End.Column;
            for (int r = sr; r <= er; r++)
            {
                var arr = new object[ec - sc + 1];
                for (int c = sc; c <= ec; c++) arr[c - sc] = ws.Cells[r, c].Value;
                grid.Add(arr);
            }
        }
        return grid;
    }

    private static List<object[]> ReadGridXls(Stream stream)
    {
        var grid = new List<object[]>();
        string tmp = Path.Combine(Path.GetTempPath(), "empupload_" + Guid.NewGuid().ToString("N") + ".xls");
        try
        {
            using (var fs = new FileStream(tmp, FileMode.Create, FileAccess.Write))
            {
                stream.Position = 0;
                byte[] buf = new byte[81920];
                int n;
                while ((n = stream.Read(buf, 0, buf.Length)) > 0) fs.Write(buf, 0, n);
            }

            // HDR=No so the heading row comes back as row 0; IMEX=1 reads mixed columns as text
            string[] providers = new string[] {
                "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + tmp + ";Extended Properties=\"Excel 8.0;HDR=No;IMEX=1\"",
                "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + tmp + ";Extended Properties=\"Excel 8.0;HDR=No;IMEX=1\""
            };

            DataTable dt = null;
            string lastErr = "";
            foreach (string cs in providers)
            {
                try
                {
                    using (OleDbConnection conn = new OleDbConnection(cs))
                    {
                        conn.Open();
                        DataTable sheets = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                        string sheetName = "";
                        if (sheets != null)
                        {
                            foreach (DataRow sr in sheets.Rows)
                            {
                                string tn = sr["TABLE_NAME"].ToString();
                                if (tn.Contains("_xlnm") || !(tn.EndsWith("$") || tn.EndsWith("$'"))) continue;
                                if (sheetName == "" || tn.Trim('\'').Equals("Sheet1$", StringComparison.OrdinalIgnoreCase)) sheetName = tn;
                            }
                        }
                        if (sheetName == "") throw new Exception("No sheet found in the .xls file");
                        string q = sheetName.StartsWith("'") ? sheetName : "[" + sheetName + "]";
                        dt = new DataTable();
                        new OleDbDataAdapter("Select * From " + q, conn).Fill(dt);
                    }
                    break;
                }
                catch (Exception ex)
                {
                    lastErr = ex.Message;
                    dt = null;
                }
            }

            if (dt == null)
                throw new Exception("Cannot read the .xls file on this server (" + lastErr + "). Save the file as .xlsx and upload again.");

            foreach (DataRow dr in dt.Rows)
            {
                var arr = new object[dt.Columns.Count];
                for (int c = 0; c < arr.Length; c++) arr[c] = dr.IsNull(c) ? null : dr[c];
                grid.Add(arr);
            }
        }
        finally
        {
            try { if (File.Exists(tmp)) File.Delete(tmp); } catch { }
        }
        return grid;
    }

    // Yes -> "1", No -> "2" (1 / 2 typed directly are also accepted)
    private static string YesNoToCode(string v)
    {
        string s = (v ?? "").Trim().ToLower();
        if (s == "yes" || s == "y" || s == "1" || s == "true") return "1";
        if (s == "no" || s == "n" || s == "2" || s == "false") return "2";
        return (v ?? "").Trim();
    }

    private void UploadAlert(string msg)
    {
        msg = msg.Replace("\\", "\\\\").Replace("'", "\\'").Replace("\r", " ").Replace("\n", " ");
        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), Guid.NewGuid().ToString(), "SaveMsgAlert('" + msg + "');", true);
    }

    private static bool IsDateType(string t) { return t == "datetime" || t == "date" || t == "smalldatetime" || t == "datetime2"; }
    private static bool IsNumType(string t)
    {
        return t == "int" || t == "bigint" || t == "smallint" || t == "tinyint" || t == "decimal" || t == "numeric" || t == "float" || t == "real" || t == "money" || t == "smallmoney";
    }

    // cell value -> text (dates become yyyy/MM/dd for date columns, dd/MM/yyyy for text columns)
    private static string CellText(object v, string colType)
    {
        if (v == null || v is DBNull) return "";
        if (v is DateTime)
        {
            DateTime d = (DateTime)v;
            return IsDateType(colType) ? d.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture) : d.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        }
        if (v is double)
        {
            double n = (double)v;
            if (IsDateType(colType)) return DateTime.FromOADate(n).ToString("yyyy/MM/dd", CultureInfo.InvariantCulture);
            if (n == Math.Floor(n) && Math.Abs(n) < 1e15) return ((long)n).ToString(CultureInfo.InvariantCulture);
            return n.ToString(CultureInfo.InvariantCulture);
        }
        if (v is bool) return ((bool)v) ? "1" : "0";

        string s = v.ToString().Trim();
        // .xls read as text (IMEX=1) can give a date as its serial number, e.g. "43101"
        if (IsDateType(colType) && s != "")
        {
            double serial;
            if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out serial) && serial > 1 && serial < 80000)
                return DateTime.FromOADate(serial).ToString("yyyy/MM/dd", CultureInfo.InvariantCulture);
        }
        return s;
    }

    private static string SqlLiteral(string colType, string text)
    {
        text = (text ?? "").Trim();
        bool blank = text == "" || text.Equals("NULL", StringComparison.OrdinalIgnoreCase);
        if (IsDateType(colType))
        {
            if (blank) return "NULL";
            string[] fmts = { "dd-MM-yyyy HH:mm", "dd-MM-yyyy HH:mm:ss", "dd-MM-yyyy", "dd/MM/yyyy HH:mm", "dd/MM/yyyy HH:mm:ss", "dd/MM/yyyy", "yyyy/MM/dd", "yyyy-MM-dd", "yyyy-MM-dd HH:mm:ss" };
            DateTime d;
            if (DateTime.TryParseExact(text, fmts, CultureInfo.InvariantCulture, DateTimeStyles.None, out d)) return "'" + d.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture) + "'";
            return "NULL";
        }
        if (colType == "bit")
        {
            string l = text.ToLower();
            return (l == "1" || l == "yes" || l == "true" || l == "y") ? "1" : "0";
        }
        if (IsNumType(colType))
        {
            if (blank) return "NULL";
            decimal n;
            if (decimal.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out n)) return n.ToString(CultureInfo.InvariantCulture);
            return "NULL";
        }
        return "'" + (blank ? "" : text.Replace("'", "''")) + "'";
    }

    // value used for a blank cell in a column that does not allow NULL
    private static string DefaultLiteral(string colType)
    {
        if (IsDateType(colType)) return "'1900/01/01'";
        if (colType == "bit" || IsNumType(colType)) return "0";
        return "''";
    }

    private static void SetDefault(Dictionary<string, string> raw, Dictionary<string, string> colTypes, string col, string value)
    {
        if (!colTypes.ContainsKey(col)) return;
        string cur;
        if (!raw.TryGetValue(col, out cur) || cur == "" || cur.Equals("NULL", StringComparison.OrdinalIgnoreCase)) raw[col] = value;
    }

    // same routine the Employee Details page uses for MachineID_Encrypt
    private string EncryptMachineId(string plain)
    {
        string passPhrase = "Altius";
        string saltValue = "info@altius.co.in";
        string hashAlgorithm = "SHA1";
        string initVector = "@1B2c3D4e5F6g7H8";
        int passwordIterations = 2;
        int keySize = 256;
        byte[] initVectorBytes = Encoding.ASCII.GetBytes(initVector);
        byte[] saltValueBytes = Encoding.ASCII.GetBytes(saltValue);
        byte[] plainTextBytes = Encoding.UTF8.GetBytes(plain);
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
        return Convert.ToBase64String(cipherTextBytes);
    }
}