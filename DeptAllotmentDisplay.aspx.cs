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


public partial class DeptAllotmentDisplay : System.Web.UI.Page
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
    BALDataAccess objdata = new BALDataAccess();
    DataTable AutoDataTable = new DataTable();
    DataSet ds = new DataSet();
    string Division;
    string FromDate;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

            Page.Title = "Spay Module | Report-Allotment Report";
            
            DataTable DT_DT = new DataTable();
            SSQL = "Select Convert(varchar(20),DATEADD(d, -1, GETDATE()),103) as Previous_Date";
            DT_DT = objdata.RptEmployeeMultipleDetails(SSQL);
            FromDate = DT_DT.Rows[0]["Previous_Date"].ToString();
            FromDate = "27/06/2023";

            SessionCcode = "PRECOT";
            SessionLcode = "";
            SessionAdmin = "1";
            SessionUserType = "1";
            Report();
        }



    }

    public void Report()
    {
        //AutoDataTable.Columns.Add("CompanyName");
        //AutoDataTable.Columns.Add("LocationName");
        //AutoDataTable.Columns.Add("SNo");
        //AutoDataTable.Columns.Add("Dept");
        //AutoDataTable.Columns.Add("UnitI");
        //AutoDataTable.Columns.Add("UnitII");
        //AutoDataTable.Columns.Add("UnitIII");
        //AutoDataTable.Columns.Add("UnitIV");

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

        mDataSet = objdata.RptEmployeeMultipleDetails(SSQL);
        if (mDataSet.Rows.Count != 0)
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
            ds.Tables.Add(mDataSet);
            ReportDocument report = new ReportDocument();
            report.Load(Server.MapPath("crystal_HR/DeptmentAllotment.rpt"));

            report.DataDefinition.FormulaFields["Company_Name"].Text = "'" + name + "'";
            report.DataDefinition.FormulaFields["Shift_Date"].Text = "'" + FromDate + "'";

            report.Database.Tables[0].SetDataSource(ds.Tables[0]);
            report.ExportToHttpResponse(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, Response, false, "");
            CrystalReportViewer1.ReportSource = report;
        }
    }

    protected void Page_Unload(object sender, EventArgs e)
    {
        CrystalReportViewer1.Dispose();
    }
}