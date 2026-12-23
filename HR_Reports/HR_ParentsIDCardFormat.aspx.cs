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
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;

public partial class HR_Reports_HR_ParentsIDCardFormat : System.Web.UI.Page
{
    string ShiftType1 = "";
    string Date = "";

    String constr = ConfigurationManager.AppSettings["ConnectionString"];
    SqlConnection con;

    string SessionCompanyName;
    string SessionLocationName;
    string SessionAdmin;
    string SessionCcode;
    string SessionLcode;
    string SessionUserType;
    string WagesType;
    string FromDate;
    string ToDate;
    string ss = "";
    
    BALDataAccess objdata = new BALDataAccess();
    //  EmployeeDetailsClass objEmpDetails = new EmployeeDetailsClass();



    string SSQL = "";

    DataSet ds = new DataSet();

    string Division = "";
    DataTable AutoDTable = new DataTable();
    DataTable DataCell = new DataTable();
    DataTable dt = new DataTable();
    DataTable mDataSet = new DataTable();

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

                Page.Title = "Spay Module | Report-Parents ID Card Format";
                //HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Dashboard"));
                //li.Attributes.Add("class", "droplink active open");
            }
            SessionCcode = Session["Ccode"].ToString();
            SessionLcode = Session["Lcode"].ToString();
            SessionAdmin = Session["Isadmin"].ToString();
            //SessionCompanyName = Session["CompanyName"].ToString();
            //SessionLocationName = Session["LocationName"].ToString();
            SessionUserType = Session["Isadmin"].ToString();


            Division = Request.QueryString["Division"].ToString();
            string TempWages = Request.QueryString["Wages"].ToString();
            WagesType = TempWages.Replace("_", "&");


            FromDate = Request.QueryString["FromDate"].ToString();
            ToDate = Request.QueryString["ToDate"].ToString();

            if (SessionUserType == "2")
            {
                //NonAdminEmployeeIDCard();
            }
            else
            {
                EmployeeIDCard();
            }
        }
    }

    public void EmployeeIDCard()
    {
        ReportDocument report = null;
        try
        {
            DataCell.Columns.Add("CompanyName");
            DataCell.Columns.Add("LocationName");
            DataCell.Columns.Add("ExistingCode");
            DataCell.Columns.Add("EmpName");
            DataCell.Columns.Add("LastName");
            DataCell.Columns.Add("DOB");
            DataCell.Columns.Add("Address");
            DataCell.Columns.Add("DeptName");
            DataCell.Columns.Add("Designation");
            DataCell.Columns.Add("Blood_Group");
            DataCell.Columns.Add("Date_Of_Issue");
            DataCell.Columns.Add("Photo", System.Type.GetType("System.Byte[]"));
            DataCell.Columns.Add("Reg_No");

            SSQL = "Select * from Location_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
            mDataSet = objdata.RptEmployeeMultipleDetails(SSQL);
            string UNIT_REG_No = "";
            string address1 = "";
            string address2 = "";
            if (mDataSet.Rows.Count != 0)
            {
                UNIT_REG_No = mDataSet.Rows[0]["Register_No"].ToString();
                address1 = mDataSet.Rows[0]["Add1"].ToString();
                address2 = mDataSet.Rows[0]["Add2"].ToString();
            }

            SSQL = "select isnull(ExistingCode,'') as [ExistingCode]";
            SSQL += ",isnull(FirstName,'') as [EmpName]";
            SSQL += ",isnull(MiddleInitial,'') as [LastName]";
            SSQL += ",isnull(FamilyDetails,'') as[FatherName]";
            SSQL += ",isnull(BirthDate,'') as [DOB]";
            SSQL += ",isnull(Address1,'') as [Address]";
            SSQL += ",isnull(DeptName,'') as [DeptName]";
            SSQL += ",isnull(Designation,'') as [Designation]";
            SSQL += ",isnull(BloodGroup,'') as [BloodGroup]";
            SSQL += ",isnull(MachineID,'') as [MachineID]";
            SSQL += ",isnull(DOJ,'') as [DOJ]";
            SSQL += " from employee_mst";
            SSQL += " Where CompCode='" + SessionCcode + "'";
            SSQL += " and LocCode='" + SessionLcode + "' And IsActive='Yes'";
            SSQL += " and Wages='" + WagesType + "'";
            SSQL += " And (CONVERT(DateTime,DOJ, 103) between CONVERT(DateTime, '" + FromDate + "', 103) and CONVERT(DateTime, '" + ToDate + "', 103))";
            if (Division != "-Select-")
            {
                SSQL += " and Division='" + Division + "'";
            }
            SSQL += " Order by ExistingCode Asc";

            AutoDTable = objdata.RptEmployeeMultipleDetails(SSQL);

            if (AutoDTable.Rows.Count == 0)
            {
                Response.Write("No employees found for the selected filters.");
                return;
            }

            // ---- lookups moved OUT of the loop ----
            dt = objdata.RptEmployeeMultipleDetails("Select * from Company_Mst");
            string name = dt.Rows[0]["CompName"].ToString();

            DataTable DT_Photo = objdata.RptEmployeeMultipleDetails("Select * from Photo_Path_Det");
            string PhotoDet = DT_Photo.Rows.Count != 0 ? DT_Photo.Rows[0]["Photo_Path"].ToString() : "";

            string UNIT_Folder = "";
            if (SessionLcode.ToUpper() == "UNIT I") { UNIT_Folder = PhotoDet + "/UNIT_I/"; }
            if (SessionLcode.ToUpper() == "UNIT II") { UNIT_Folder = PhotoDet + "/UNIT_II/"; }
            if (SessionLcode.ToUpper() == "UNIT III") { UNIT_Folder = PhotoDet + "/UNIT_III/"; }
            if (SessionLcode.ToUpper() == "UNIT IV") { UNIT_Folder = PhotoDet + "/UNIT_IV/"; }

            string noImagePath = HttpContext.Current.Request.MapPath("~/assets/images/No_Image.jpg");
            byte[] noImageBytes = ShrinkImage(System.IO.File.ReadAllBytes(noImagePath), 300);

            string Current_MOnth_First_Date = "01/" + DateTime.Now.ToString("MM/yyyy");
            DateTime System_Date = Convert.ToDateTime(Current_MOnth_First_Date);

            for (int i = 0; i < AutoDTable.Rows.Count; i++)
            {
                string mid = AutoDTable.Rows[i]["MachineID"].ToString();
                string path = UNIT_Folder + "/ParentPhoto/" + mid + ".jpg";

                byte[] imageByteData;
                if (System.IO.File.Exists(path))
                    imageByteData = ShrinkImage(System.IO.File.ReadAllBytes(path), 300);
                else
                    imageByteData = noImageBytes;

                DateTime DOJ_Date_Format = Convert.ToDateTime(AutoDTable.Rows[i]["DOJ"].ToString());
                string Date_of_Issue = (DOJ_Date_Format.Date < System_Date.Date)
                    ? Current_MOnth_First_Date
                    : DateTime.Now.ToString("dd/MM/yyyy");

                string DOB_Convert_Format = Convert.ToDateTime(AutoDTable.Rows[i]["DOB"]).ToString("dd/MM/yyyy");

                DataRow row = DataCell.NewRow();
                row["CompanyName"] = name;
                row["LocationName"] = SessionLcode;
                row["ExistingCode"] = AutoDTable.Rows[i]["ExistingCode"].ToString();
                row["EmpName"] = AutoDTable.Rows[i]["EmpName"].ToString();
                row["LastName"] = AutoDTable.Rows[i]["FatherName"].ToString();
                row["DOB"] = DOB_Convert_Format;
                row["Address"] = AutoDTable.Rows[i]["Address"].ToString();
                row["DeptName"] = AutoDTable.Rows[i]["DeptName"].ToString();
                row["Designation"] = AutoDTable.Rows[i]["Designation"].ToString();
                row["Blood_Group"] = AutoDTable.Rows[i]["BloodGroup"].ToString();
                row["Date_Of_Issue"] = Date_of_Issue;
                row["Photo"] = imageByteData;
                row["Reg_No"] = UNIT_REG_No;
                DataCell.Rows.Add(row);
            }

            ds.Tables.Add(DataCell);

            report = new ReportDocument();
            report.Load(Server.MapPath("/crystal_HR/Parents_ID_Card_Format_Full_Size.rpt"));
            report.Database.Tables[0].SetDataSource(ds.Tables[0]);

            report.DataDefinition.FormulaFields["add"].Text = "'" + address1 + "" + address2 + "'";

            if (Division != "-Select-")
                report.DataDefinition.FormulaFields["Division_Name_Str"].Text = "'" + "Division:" + "'" + "'" + Division + "'";
            else
                report.DataDefinition.FormulaFields["Division_Name_Str"].Text = "'" + "Division:" + "'";

            // This ends the response itself. The finally block below still runs.
            report.ExportToHttpResponse(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, Response, false, "ParentsIDCard");
        }
        finally
        {
            if (report != null)
            {
                report.Close();
                report.Dispose();
            }
        }
    }

    // Shrinks photos so the report and its temp files stay small
    private static byte[] ShrinkImage(byte[] src, int maxSize)
    {
        if (src == null || src.Length < 100) return src;   // empty or too small to be an image

        try
        {
            using (var ms = new System.IO.MemoryStream(src))
            using (var img = System.Drawing.Image.FromStream(ms, false, false))
            {
                float scale = Math.Min(1f, (float)maxSize / Math.Max(img.Width, img.Height));
                int w = Math.Max(1, (int)(img.Width * scale));
                int h = Math.Max(1, (int)(img.Height * scale));
                using (var bmp = new System.Drawing.Bitmap(w, h))
                {
                    using (var g = System.Drawing.Graphics.FromImage(bmp))
                    {
                        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                        g.DrawImage(img, 0, 0, w, h);
                    }
                    using (var outMs = new System.IO.MemoryStream())
                    {
                        bmp.Save(outMs, System.Drawing.Imaging.ImageFormat.Jpeg);
                        return outMs.ToArray();
                    }
                }
            }
        }
        catch (Exception)
        {
            return null;   // not a valid image
        }
    }

    protected void Page_Unload(object sender, EventArgs e)
    {
    }
}
