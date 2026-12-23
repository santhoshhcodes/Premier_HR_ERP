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

public partial class EmployeeDeActive : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();

    string SessionCcode;
    string SessionLcode;
    string SessionUserID;
    string SessionUserName;
    string SessionRights;

    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserId"] == null)
        //{
        //    Response.Redirect("Default.aspx");
        //    Response.Write("Your session expired");
        //}
        //SessionCcode = "PRECOT";
        //SessionLcode = "PRECOT - A";
        //Load_EmpDeActive();
        //SessionLcode = "PRECOT - B";
        //Load_EmpDeActive();
        //SessionLcode = "PRECOT - C";
        //Load_EmpDeActive();
        //SessionLcode = "PRECOT - D";
        //Load_EmpDeActive();
        ////SessionLcode = "PRECOT - H";
        ////Load_EmpDeActive();
        //SessionLcode = "PRECOT - K";
        //Load_EmpDeActive();
        //SessionLcode = "PRECOT - M";
        //Load_EmpDeActive();
        //SessionLcode = "PRECOT - CO";
        //Load_EmpDeActive();
        //lblmsg.Text = "Employee De-Activate Completed Successfully";

        //ClientScript.RegisterStartupScript(typeof(Page), "closePage", "window.close();", true);
    }

    public void Load_EmpDeActive()
    {
        try
        {
            string query = "";
            DataTable dt = new DataTable();

            DataTable DT_Leave = new DataTable();
            DataTable DT_Emp = new DataTable();

            query = "Select MD.EmpType,MD.Days,convert(varchar,GETDATE(),103) as CurrDate from MstDeActiveDays MD";
            query = query + " where MD.Ccode='" + SessionCcode + "' And MD.Lcode='" + SessionLcode + "' ";//And MD.EmpType='M4'
            dt = objdata.RptEmployeeMultipleDetails(query);

            if (dt.Rows.Count != 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    int days = 37;
                    if (dt.Rows[i]["Days"].ToString() != "")
                    {
                        days = Convert.ToInt32(dt.Rows[i]["Days"]);
                    }
                    DateTime Date1 = Convert.ToDateTime(dt.Rows[i]["CurrDate"].ToString()).AddDays(-days);
                    DateTime Date2 = Convert.ToDateTime(dt.Rows[i]["CurrDate"].ToString());

                    DataTable DT_Log1 = new DataTable();
                    //check Present count in LogTime Days
                    query = "Select ED.EmpNo,count(LD.Present) as Presents from Employee_Mst ED ";
                    query = query + "inner join LogTime_Days LD on ED.EmpNo=LD.MachineID";
                    query = query + " where ED.CompCode='" + SessionCcode + "' And ED.LocCode='" + SessionLcode + "' And ED.IsActive='Yes'";
                    query = query + " And ED.Wages='" + dt.Rows[i]["EmpType"].ToString() + "'";
                    query = query + " And LD.CompCode='" + SessionCcode + "' And LD.LocCode='" + SessionLcode + "'";
                    query = query + " And CONVERT(DATETIME,LD.Attn_Date_Str, 103)>=CONVERT(DATETIME,'" + Date1.ToString("dd/MM/yyyy") + "',103) ";
                    query = query + " And CONVERT(DATETIME,LD.Attn_Date_Str, 103)<=CONVERT(DATETIME,'" + Date2.ToString("dd/MM/yyyy") + "',103)";
                    //query = query + " and LD.ExistingCode='25000181'";
                    query = query + " And LD.TimeIn='' And ED.SubSection_Name !='PERMANENT WORKER' Group by ED.EmpNo having SUM(LD.Present)='0.0'";

                    DT_Log1 = objdata.RptEmployeeMultipleDetails(query);


                    //string pre2 = Convert.ToDecimal(DT_Log1.Rows[0]["Presents"].ToString()).ToString();

                    if (DT_Log1.Rows.Count != 0)
                    {
                        for (int j = 0; j < DT_Log1.Rows.Count; j++)
                        {
                            //string pre = Convert.ToDecimal(DT_Log1.Rows[j]["Presents"].ToString()).ToString();
                            //check Leave in Leave Resister
                            query = "Select * from Leave_Register_Mst where CompCode='" + SessionCcode + "'";
                            query = query + " And LocCode='" + SessionLcode + "' And EmpNo='" + DT_Log1.Rows[j]["EmpNo"].ToString() + "'";
                            query = query + " And CONVERT(DATETIME,FromDate, 103)>=CONVERT(DATETIME,'" + Date1.ToString("dd/M/yyyy") + "',103)";
                            query = query + " And CONVERT(DATETIME,FromDate, 103)<=CONVERT(DATETIME,'" + Date2.ToString("dd/M/yyyy") + "',103)";
                            DT_Leave = objdata.RptEmployeeMultipleDetails(query);

                            if (DT_Leave.Rows.Count == 0)
                            {
                                if (Convert.ToDecimal(DT_Log1.Rows[j]["Presents"].ToString()) >= Convert.ToDecimal(days.ToString()))
                                {
                                    query = "Update Employee_Mst set IsActive='No',DOR='" + dt.Rows[i]["CurrDate"].ToString() + "'";
                                    query = query + " where CompCode='" + SessionCcode + "'";
                                    query = query + " And LocCode='" + SessionLcode + "' And EmpNo='" + DT_Log1.Rows[j]["EmpNo"].ToString() + "'";
                                    //objdata.RptEmployeeMultipleDetails(query);
                                }

                            }
                        }
                    }
                }
            }
        }
        catch (Exception Ex)
        {
            throw;
        }
    }
}