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


public partial class AllUnitConsolidateReportDisplay : System.Web.UI.Page
{
    string SessionCompanyName;
    string SessionLocationName;
    string SessionAdmin;
    string SessionCcode;
    string SessionLcode;
    string SessionUserType;
    string SessionUnit;
    string FromDate;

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

    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            Page.Title = "Spay Module | All Unit Consolidated Report";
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
            report.ExportToHttpResponse(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, Response, false, "");
            CrystalReportViewer1.ReportSource = report;
        }
    }

    protected void Page_Unload(object sender, EventArgs e)
    {
        CrystalReportViewer1.Dispose();
    }
}