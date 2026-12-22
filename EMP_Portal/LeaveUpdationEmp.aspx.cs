using Altius.BusinessAccessLayer.BALDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Mail;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class LeaveUpdationEmp : System.Web.UI.Page
{
    System.Web.UI.WebControls.DataGrid grid = new System.Web.UI.WebControls.DataGrid();
    BALDataAccess objdata = new BALDataAccess();
    TransactionNoGenerate CommonClass_Function = new TransactionNoGenerate();
    string SessionCcode;
    string SessionLcode;
    string SessionUserID;
    string SessionUserName;
    string SessionQuotationNo;
    string SessionFinYearCode;
    string SessionFinYearVal;
    string CmpName = "";
    string Cmpaddress = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            Response.Redirect("Default.aspx");
            Response.Write("Your session expired");

        }
        SessionCcode = Session["Ccode"].ToString();
        SessionLcode = Session["Lcode"].ToString();
        SessionUserName = Session["Usernmdisplay"].ToString();
        SessionUserID = Session["UserId"].ToString();
  //      SessionFinYearCode = Session["FinYearCode"].ToString();
 //       SessionFinYearVal = Session["FinYear"].ToString();

        if (!IsPostBack)
        {
            Page.Title = "HR ERP :: Leave History";

            Load_Department();
            Load_SubSection();
            Initial_Data_Referesh();
            txtDate.Text = DateTime.Now.ToString("01/MM/yyyy");
            txtToDate.Text = DateTime.Now.ToString("dd/MM/yyyy");


        }

        if (RdbLeave.SelectedValue == "0")
        {
            Load_Data_Leave();
        }
        else if (RdbLeave.SelectedValue == "1")
        {
            Load_Data_Permission();

        }
        else
        {
            Load_Data_OnDuty();
        }
    }
        private void Load_SubSection()
        {
            string SSQL = "";
            DataTable DT_Check = new DataTable();
            SSQL = "";
            SSQL = "Select * from MstSubSection where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
            ddlSubSection.DataSource = objdata.RptEmployeeMultipleDetails(SSQL);
            ddlSubSection.DataTextField = "SubSection";
            ddlSubSection.DataValueField = "Auto_ID";
            ddlSubSection.DataBind();
            ddlSubSection.Items.Insert(0, new ListItem("-Select-", "-Select-", true));

        }

        private void Initial_Data_Referesh()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add(new DataColumn("EmpName", typeof(string)));
            dt.Columns.Add(new DataColumn("EmpNo", typeof(string)));
            dt.Columns.Add(new DataColumn("FromDate", typeof(string)));
            dt.Columns.Add(new DataColumn("ToDate", typeof(string)));
            dt.Columns.Add(new DataColumn("Days", typeof(string)));
            dt.Columns.Add(new DataColumn("LeaveType", typeof(string)));
            dt.Columns.Add(new DataColumn("Reason", typeof(string)));
            dt.Columns.Add(new DataColumn("AppliedOn", typeof(string)));
            dt.Columns.Add(new DataColumn("Approval", typeof(string)));
            //dt.Columns.Add(new DataColumn("LeaveType", typeof(string)));
            Repeater1.DataSource = dt;
            Repeater1.DataBind();
            ViewState["ItemTable"] = Repeater1.DataSource;

            //dt = Repeater1.DataSource;
        }

        private void Load_OLD_data()
        {
            DataTable dt = new DataTable();
            dt = (DataTable)ViewState["ItemTable"];
            Repeater1.DataSource = dt;
            Repeater1.DataBind();
        }
        private void Load_Data_Leave()
        {
            string SSQL = "";
            DataTable DT_Check = new DataTable();


            SSQL = " Select '' FDate,'' TDate,Appliedon[AppliedOn], Auto_id,Empname,ir.EmpNo,FromDate,ToDate,LeaveType,TotalDays[Days],ir.Reason,";
            SSQL = SSQL + " case when LeaveStatus='0' then 'Pending' when LeaveStatus='1' then '1st Level Approved' when LeaveStatus='2' then '2nd Level Approved' when LeaveStatus='3' then '3rd Level Approved' end Approval";
            SSQL = SSQL + " from Leave_Register_Mst ir join employee_mst em on ir.empno=em.empno where (em.Report_Person_ID = '" + SessionUserID + "' or em.Report_Person_ID1 = '" + SessionUserID + "') and ir.CompCode='" + SessionCcode + "' and ir.LocCode='" + SessionLcode + "' ";
            SSQL = SSQL + " And Convert(Datetime,FromDate,103) >=Convert(Datetime,'" + txtDate.Text + "',103) And Convert(Datetime,FromDate,103) <=Convert(Datetime,'" + txtToDate.Text + "',103) order by Appliedon ASC ";

            DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            Repeater1.DataSource = DT_Check;
            Repeater1.DataBind();

            ViewState["ItemTable"] = Repeater1.DataSource;

    //    Load_Data_Permission();
        }
        private void Load_Data_Permission()
        {
            string SSQL = "";
            DataTable DT_Check = new DataTable();


            SSQL = " Select 'Permission' LeaveType,Applied_on [AppliedOn],'' Reason ,FromDate [FDate],ToDate [TDate],Auto_id,Name as EmpName,ir.EmpNo,FromDate,ToDate,PerMin [Days], ";
            SSQL = SSQL + " case when Status='0' then 'Pending' when Status='1' then '1st Level Approved' when Status='2' then '2nd Level Approved' when Status='3' then '3rd Level Approved' end Approval ";
            SSQL = SSQL + " from MstPermission ir join employee_Mst em on ir.empno=em.empno where (em.Report_Person_ID = '" + SessionUserID + "' or em.Report_Person_ID1 = '" + SessionUserID + "') and ir.LCode='" + SessionLcode + "' ";
            SSQL = SSQL + " And Convert(Datetime,FDate,103) >=Convert(Datetime,'" + txtDate.Text + "',103) And Convert(Datetime,FDate,103) <=Convert(Datetime,'" + txtToDate.Text + "',103) order by Applied_on ASC ";
            DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            Repeater1.DataSource = DT_Check;
            Repeater1.DataBind();

            ViewState["ItemTable"] = Repeater1.DataSource;

        }
        private void Load_Data_OnDuty()
        {
            string SSQL = "";
            DataTable DT_Check = new DataTable();


            SSQL = " Select 'OnDuty' LeaveType,FDate,TDate,Applied_on[AppliedOn], Auto_id,EmpName,TokenNo as EmpNo,OnDutyFromDate as FromDate,OnDutyToDate as ToDate,ir.Reason,Days, ";
            SSQL = SSQL + "case when Status='0' then 'Pending' when Status='1' then '1st Level Approved' when Status='2' then '2nd Level Approved' when Status='3' then '3rd Level Approved' end Approval";
            SSQL = SSQL + " from OnDuty_Mst ir join employee_Mst em on ir.TokenNo=em.empno  where (em.Report_Person_ID = '" + SessionUserID + "' or em.Report_Person_ID1 = '" + SessionUserID + "') and ir.CompCode='" + SessionCcode + "' and ir.LocCode='" + SessionLcode + "' ";
            SSQL = SSQL + " And Convert(Datetime,OnDutyFromDate,103) >=Convert(Datetime,'" + txtDate.Text + "',103) And Convert(Datetime,OnDutyFromDate,103) <=Convert(Datetime,'" + txtToDate.Text + "',103) order by Applied_on ASC ";
            DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            Repeater1.DataSource = DT_Check;
            Repeater1.DataBind();

            ViewState["ItemTable"] = Repeater1.DataSource;

        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string SSQL = "";
            DataTable DT_Check = new DataTable();
            bool ErrFlag = false;

            if (txtDate.Text == "")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You have to Select the Date..');", true);

            }

            if (txtDept_Select.SelectedValue == "-Select-")
            {
                ErrFlag = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Window", "alert('You have to Select the Department Name..');", true);

            }
            //DateTime dtime = Convert.ToDateTime(txtDate.Text.ToString());
            if (RdbLeave.SelectedValue == "0")
            {
                Load_Data_Leave();
            }
            else if (RdbLeave.SelectedValue == "1")
            {
                Load_Data_Permission();

            }
            else
            {
                Load_Data_OnDuty();
            }
        }

        protected void GridApprovalClick(object sender, CommandEventArgs e)
        {
            string SSQL = "";
            DataTable DT_Check = new DataTable();
            DataTable DT_Days = new DataTable();
            DataTable DT_VH = new DataTable();
            DataTable dt_Check = new DataTable();
            string Total_Days = "";
            string EmpNo = "";
            bool ErrFlag = false;
            string msg = "";
            string OTid = e.CommandArgument.ToString();
            DataTable DT_RPT = new DataTable();
            DT_RPT = (DataTable)ViewState["ItemTable"];

            //User Rights Check End
            if (RdbLeave.SelectedValue == "0")
            {
                SSQL = "Select * from Leave_Register_Mst where LeaveStatus='2' And Loccode='" + SessionLcode + "' And CompCode='" + SessionCcode + "' And Auto_ID='" + OTid + "'";
                DT_VH = objdata.RptEmployeeMultipleDetails(SSQL);

                if (DT_VH.Rows[0]["Auto_id"].ToString() != "")
                {
                    string From_Date = DT_VH.Rows[0]["FromDate"].ToString();
                    Total_Days = DT_VH.Rows[0]["TotalDays"].ToString();
                    string Year = From_Date.Substring(6, 4); ;
                    EmpNo = DT_VH.Rows[0]["EmpNo"].ToString();
                    string qwer = DT_VH.Rows[0]["LeaveType"].ToString();

                    if (qwer == "Earned Leave")
                    {
                        SSQL = "Select * from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' ";
                        SSQL = SSQL + " And Trans_Type <> 'Opening' and convert(date,Trans_Date_Str,103) = convert(date,'" + From_Date + "',103)";
                        dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (dt_Check.Rows.Count != 0)
                        {
                            SSQL = " Update EL_Credit_Ledger_Det set Minus_Days='" + Total_Days + "'where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                            SSQL = SSQL + " And Trans_Type <> 'Opening'";
                            objdata.RptEmployeeMultipleDetails(SSQL);
                            // Mail_Checking = true;
                        }

                    }
                    else if (qwer == "Compensation Holiday")
                    {
                        SSQL = "Select * from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' ";
                        SSQL = SSQL + " And Trans_Type <> 'Opening' and convert(date,Trans_Date_Str,103) = convert(date,'" + From_Date + "',103) ";
                        dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (dt_Check.Rows.Count != 0)
                        {
                            SSQL = " Update CF_Credit_Ledger_Det set Minus_Days='" + Total_Days + "'where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                            SSQL = SSQL + " And Trans_Type <> 'Opening'";
                            objdata.RptEmployeeMultipleDetails(SSQL);
                            // Mail_Checking = true;
                        }

                    }
                    else if (qwer == "Loss Of Pay")
                    {
                        //Mail_Checking = true;

                    }
                }
                msg = "Leave";
                SSQL = "Update Leave_Register_Mst set Leavestatus='3' where Auto_id='" + OTid + "' And Loccode='" + SessionLcode + "' And CompCode='" + SessionCcode + "'";
                DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                //Mail_Sendting_Single_Employee(OTid);
                Load_Data_Leave();
            }
            else if (RdbLeave.SelectedValue == "1")
            {
                msg = "Permission";
                SSQL = "Update MstPermission set status='3' where Auto_id='" + OTid + "' And Lcode='" + SessionLcode + "' And CCode='" + SessionCcode + "'";
                //Mail_Sendting_Single_Employee(OTid);
                DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                Load_Data_Permission();
            }
            else
            {
                msg = "OnDuty";
                SSQL = "Update OnDuty_Mst set status='3' where Auto_id='" + OTid + "' And Loccode='" + SessionLcode + "' And CompCode='" + SessionCcode + "'";
                //Mail_Sendting_Single_Employee(OTid);
                DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                Load_Data_OnDuty();
            }

            if (!ErrFlag)
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('" + msg + " Approved Successfully..');", true);

            }

        }

        private void Load_Department()
        {
            string query = "";
            DataTable dtdsupp = new DataTable();
            txtDept_Select.Items.Clear();
            query = "Select *from Department_Mst";
            dtdsupp = objdata.RptEmployeeMultipleDetails(query);
            txtDept_Select.DataSource = dtdsupp;
            DataRow dr = dtdsupp.NewRow();
            dr["DeptCode"] = "0";
            dr["DeptName"] = "-Select-";
            dtdsupp.Rows.InsertAt(dr, 0);
            txtDept_Select.DataTextField = "DeptName";
            txtDept_Select.DataValueField = "DeptCode";
            txtDept_Select.DataBind();
        }
        protected void GridDeleteClick(object sender, CommandEventArgs e)
        {
            string SSQL = "";
            DataTable DT_Check = new DataTable();
            bool ErrFlag = false;
            string msg = "";
            string OTid = e.CommandName.ToString();

            //User Rights Check End

            if (RdbLeave.SelectedValue == "0")
            {
                //get FromData And Machine ID
                DataTable DT_VH = new DataTable();
                DataTable dt_Check = new DataTable();
                SSQL = "Select * from Leave_Register_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Auto_ID='" + OTid + "'";
                DT_VH = objdata.RptEmployeeMultipleDetails(SSQL);
                if (DT_VH.Rows.Count != 0)
                {
                    string From_Date = DT_VH.Rows[0]["FromDate"].ToString();
                    string Year = From_Date.Substring(6, 4);
                    string EmpNo = DT_VH.Rows[0]["EmpNo"].ToString();

                    if (DT_VH.Rows[0]["LeaveType"].ToString() == "Earned Leave")
                    {
                        SSQL = "Select * from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                        SSQL = SSQL + " And Trans_Type <> 'Opening'";
                        dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (dt_Check.Rows.Count != 0)
                        {
                            SSQL = "Delete from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                            SSQL = SSQL + " And Trans_Type <> 'Opening'";
                            objdata.RptEmployeeMultipleDetails(SSQL);
                        }
                    }
                    else if (DT_VH.Rows[0]["LeaveType"].ToString() == "Compensation Holiday")
                    {
                        SSQL = "Select * from CF_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                        SSQL = SSQL + " And Trans_Type <> 'Opening'";
                        dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                        if (dt_Check.Rows.Count != 0)
                        {
                            SSQL = "Delete from CF_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                            SSQL = SSQL + " And Trans_Type <> 'Opening'";
                            objdata.RptEmployeeMultipleDetails(SSQL);
                        }

                    }

                }

                msg = "Leave";
                SSQL = "Update Leave_Register_Mst set Leavestatus='4' where Auto_id='" + OTid + "' And Loccode='" + SessionLcode + "' And CompCode='" + SessionCcode + "'";
                DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                // Mail_Sendting_Single_Employee(OTid);
                Load_Data_Leave();

            }
            else if (RdbLeave.SelectedValue == "1")
            {
                msg = "Permission";
                SSQL = "Update MstPermission set status='4' where Auto_id='" + OTid + "' And Lcode='" + SessionLcode + "' And CCode='" + SessionCcode + "'";
                // Mail_Sendting_Single_Employee(OTid);
                DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                Load_Data_Permission();
            }
            else
            {
                msg = "OnDuty";
                SSQL = "Update OnDuty_Mst set status='4' where Auto_id='" + OTid + "' And Loccode='" + SessionLcode + "' And CompCode='" + SessionCcode + "'";
                //Mail_Sendting_Single_Employee(OTid);
                DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                Load_Data_OnDuty();
            }

            if (!ErrFlag)
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "SaveMsgAlert('" + msg + " Cancelled Successfully..');", true);

            }
        }
        protected void GridEditClick(object sender, CommandEventArgs e)
        {
            string SSQL = "";
            DataTable DT_Check = new DataTable();
            bool ErrFlag = false;
            txtOTHours.Enabled = true;
            Button1.Enabled = true;

            string OTid = e.CommandName.ToString();

            //User Rights Check End

            SSQL = "Select id,OTHrs from OTHours where id='" + OTid + "' And Lcode='" + SessionLcode + "' And CCode='" + SessionCcode + "'";
            DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            if (DT_Check.Rows.Count != 0)
            {
                txtOTHours.Text = DT_Check.Rows[0]["OTHrs"].ToString();
                Othrs.Value = DT_Check.Rows[0]["id"].ToString();
            }

        }
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            string SSQL = "";
            DataTable DT_Check = new DataTable();
            bool ErrFlag = false;

            //string OTid = e.CommandName.ToString();

            //User Rights Check End

            SSQL = "Update OTHours set OTHrs='" + txtOTHours.Text + "' where id='" + Othrs.Value + "' And Lcode='" + SessionLcode + "' And CCode='" + SessionCcode + "'";
            DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
            //Load_Data();
            txtOTHours.Text = "";
            txtOTHours.Enabled = false;
            Button1.Enabled = false;
        }
        private void Get_OTApprove_REPORT()
        {
            bool ErrFlag = false;
            string Employee_Table = "";
            string SSQL = "";
            DataTable dt_ = new DataTable();
            if (RdbLeave.SelectedValue == "0")
            {
                SSQL = "Select A.EmpNo,A.EmpName,A.FromDate,A.ToDate,TotalDays,(CASE WHEN A.LeaveType = 'Earned Leave' THEN 'EL' WHEN A.LeaveType = 'Compensation Holiday' THEN 'CH' Else 'LOP' END) AS Leave_Type,";
                SSQL = SSQL + " a.Appliedon as Leave_Applied_Date,(CASE WHEN A.LeaveStatus = '0' THEN 'Pending' WHEN A.LeaveStatus = '1' THEN '1st Level Approval' WHEN A.LeaveStatus = '2' THEN '2nd Level Approval' WHEN A.LeaveStatus = '3' THEN 'Approved' Else 'LOP' END) as Status";
                SSQL = SSQL + " from Leave_Register_Mst a where Convert (Datetime,a.FromDate,103) >= Convert (Datetime,'" + txtDate.Text + "',103) and Convert(Datetime,a.ToDate,103) <= Convert(Datetime,'" + txtToDate.Text + "',103) ";
                SSQL = SSQL + " Order by Convert(Date,A.FromDate,103) Asc";
                // >= Convert (Datetime,'01/02/2022',103) and  <= Convert(Datetime,'01/03/2022',103)
                //SSQL = " Select a.Empname,a.EmpNo,a.FromDate,a.ToDate,'EL' as LeaveType from Leave_Register_Mst a inner join employee_mst b on a.ExistingCode=b.ExistingCode and a.CompCode=b.CompCode and a.LocCode=b.LocCode ";
                //SSQL = SSQL + " where Convert(Datetime,a.FromDate,103) >=Convert(Datetime,'" + txtDate.Text + "',103) And Convert(Datetime,a.FromDate,103) <=Convert(Datetime,'" + txtToDate.Text + "',103) and LeaveStatus='3' and a.CompCode='" + SessionCcode + "' and a.LocCode='" + SessionLcode + "' ";
                // SSQL = SSQL + " group by Empname,Dept,SubSection,TokenNo,InTime,OutTime,OTHrs,TranDate ";

                dt_ = objdata.RptEmployeeMultipleDetails(SSQL);
            }
            else if (RdbLeave.SelectedValue == "1")
            {
                SSQL = " Select a.Name as EmpName,a.EmpNo,a.FDate as FromDate,a.TDate as ToDate,a.FromDate as FromTime,a.ToDate as ToTime,a.PerMin as TotalHours from MstPermission a inner join employee_mst b on a.empno=b.empno and a.CCode=b.CompCode and a.LCode=b.LocCode ";
                SSQL = SSQL + " where Convert(Datetime,a.FDate,103) >=Convert(Datetime,'" + txtDate.Text + "',103) And Convert(Datetime,a.FDate,103) <=Convert(Datetime,'" + txtToDate.Text + "',103) and Status='3' and a.CCode='" + SessionCcode + "' and a.LCode='" + SessionLcode + "'";
                //SSQL = SSQL + " group by Empname,Dept,SubSection,TokenNo,InTime,OutTime,OTHrs,TranDate ";

                dt_ = objdata.RptEmployeeMultipleDetails(SSQL);
            }
            else
            {
                SSQL = " Select a.EmpName,a.TokenNo as EmpNo,a.OnDutyFromDate as FromDate,a.OnDutyToDate as ToDate,a.Reason as Reason from OnDuty_Mst a inner join employee_mst b on a.TokenNo=b.empno and a.CompCode=b.CompCode and a.LocCode=b.LocCode ";
                SSQL = SSQL + " where Convert(Datetime,a.OnDutyFromDate,103) >=Convert(Datetime,'" + txtDate.Text + "',103) And Convert(Datetime,a.OnDutyFromDate,103) <=Convert(Datetime,'" + txtToDate.Text + "',103) and Status='3' and a.CompCode='" + SessionCcode + "' and a.LocCode='" + SessionLcode + "' ";
                // SSQL = SSQL + " group by Empname,Dept,SubSection,TokenNo,InTime,OutTime,OTHrs,TranDate ";

                dt_ = objdata.RptEmployeeMultipleDetails(SSQL);
            }

            if (dt_.Rows.Count > 0)
            {
                DataTable dt_Cat = new DataTable();
                SSQL = "";
                SSQL = SSQL + "Select Cname,Location,Address1,Address2,Location,Pincode from AdminRights where Ccode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
                //dt = objdata.RptEmployeeMultipleDetails(SSQL);
                dt_Cat = objdata.RptEmployeeMultipleDetails(SSQL);

                if (dt_Cat.Rows.Count > 0)
                {
                    CmpName = dt_Cat.Rows[0]["Cname"].ToString();
                    Cmpaddress = (dt_Cat.Rows[0]["Location"].ToString());
                }

                grid.DataSource = dt_;
                grid.DataBind();
                string attachment = "attachment;filename=Report.xls";
                Response.ClearContent();
                Response.AddHeader("content-disposition", attachment);
                Response.ContentType = "application/ms-excel";
                grid.HeaderStyle.Font.Bold = true;
                System.IO.StringWriter stw = new System.IO.StringWriter();
                HtmlTextWriter htextw = new HtmlTextWriter(stw);
                grid.RenderControl(htextw);
                Response.Write("<table>");
                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='5'>");
                Response.Write("<a style=\"font-weight:bold\">" + CmpName + "</a>");
                Response.Write("--");
                Response.Write("<a style=\"font-weight:bold\">" + Cmpaddress + "</a>");
                Response.Write("</td>");
                Response.Write("</tr>");
                Response.Write("<tr Font-Bold='true' align='center'>");
                Response.Write("<td colspan='5'>");
                if (RdbLeave.SelectedValue == "0")
                {
                    Response.Write("<a style=\"font-weight:bold\">Leave Details Report From : " + txtDate.Text + " To : " + txtToDate.Text);
                }
                else if (RdbLeave.SelectedValue == "1")
                {
                    Response.Write("<a style=\"font-weight:bold\">Permissions Details Report From : " + txtDate.Text + " To : " + txtToDate.Text);
                }
                else
                {
                    Response.Write("<a style=\"font-weight:bold\">OnDuty Details Report From : " + txtDate.Text + " To : " + txtToDate.Text);
                }
                //Response.Write("<a style=\"font-weight:bold\">Leave & Permissions Report");

                Response.Write("</td>");
                Response.Write("</tr>");

                Response.Write("</table>");
                Response.Write(stw.ToString());
                Response.End();
                Response.Clear();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('No Records Found');", true);
            }
        }
        protected void btnView_Click(object sender, EventArgs e)
        {
            Get_OTApprove_REPORT();
        }

        protected void ChkSelect_ALL_CheckedChanged(object sender, EventArgs e)
        {
            for (int i = 0; i < Repeater1.Items.Count; i++)
            {
                ((CheckBox)Repeater1.Items[i].FindControl("ChkPay_Select")).Checked = ChkSelect_ALL.Checked;

            }
        }

        protected void Reject_Sent_Click(object sender, EventArgs e)
        {

            bool Mail_Checking = false;
            DataTable DT_Check = new DataTable();
            DT_Check = (DataTable)ViewState["ItemTable"];
            string query = "";
            try
            {
                for (int i = 0; i < Repeater1.Items.Count; i++)
                {
                    CheckBox chk = (CheckBox)Repeater1.Items[i].FindControl("ChkPay_Select");
                    if (chk.Checked == true)
                    {
                        //Sent Mail Function Call   
                        // All_Module_Report_files_Add.Clear();
                        string Token_No_Str = DT_Check.Rows[i]["Auto_id"].ToString();
                        //PaySlip_Mail_Sendting_Single_Employee(DT_RPT.Rows[i]["Token_No"].ToString());
                        //Update
                        string SSQL = "";
                        string msg = "";
                        DataTable DT_VH = new DataTable();
                        DataTable dt_Check = new DataTable();

                        if (RdbLeave.SelectedValue == "0")
                        {
                            //get FromData And Machine ID

                            SSQL = "Select * from Leave_Register_Mst where Leavestatus='2' and CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Auto_ID='" + DT_Check.Rows[i]["Auto_id"].ToString() + "'";
                            DT_VH = objdata.RptEmployeeMultipleDetails(SSQL);
                            if (DT_VH.Rows[0]["Auto_id"].ToString() != "")
                            {
                                string From_Date = DT_VH.Rows[0]["FromDate"].ToString();
                                string Year = From_Date.Substring(6, 4); ;
                                string EmpNo = DT_VH.Rows[0]["EmpNo"].ToString();

                                if (DT_VH.Rows[0]["LeaveType"].ToString() == "Earned Leave")
                                {
                                    SSQL = "Select * from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' ";
                                    SSQL = SSQL + " And Trans_Type <> 'Opening'";
                                    dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                                    if (dt_Check.Rows.Count != 0)
                                    {
                                        SSQL = "Delete from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' ";
                                        SSQL = SSQL + " And Trans_Type <> 'Opening'";
                                        objdata.RptEmployeeMultipleDetails(SSQL);
                                    }
                                }
                                else if (DT_VH.Rows[0]["LeaveType"].ToString() == "Compensation Holiday")
                                {
                                    SSQL = "Select * from CF_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                                    SSQL = SSQL + " And Trans_Type <> 'Opening'";
                                    dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                                    if (dt_Check.Rows.Count != 0)
                                    {
                                        SSQL = "Delete from CF_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                                        SSQL = SSQL + " And Trans_Type <> 'Opening'";
                                        objdata.RptEmployeeMultipleDetails(SSQL);
                                    }

                                }
                                else if (DT_VH.Rows[0]["LeaveType"].ToString() == "Loss Of Pay")
                                {
                                    Mail_Checking = true;

                                }


                            }

                            msg = "Leave";
                            SSQL = "Update Leave_Register_Mst set Leavestatus='4' where Auto_id='" + DT_Check.Rows[i]["Auto_id"].ToString() + "' And Loccode='" + SessionLcode + "' And CompCode='" + SessionCcode + "'";
                            dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                            //Mail_Sendting_Single_Employee(DT_Check.Rows[i]["Auto_id"].ToString());
                            Mail_Checking = true;


                        }
                        else if (RdbLeave.SelectedValue == "1")
                        {
                            msg = "Permission";
                            SSQL = "Update MstPermission set status='4' where Auto_id='" + DT_Check.Rows[i]["Auto_id"].ToString() + "' And Lcode='" + SessionLcode + "' And CCode='" + SessionCcode + "'";
                            dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                            //Mail_Sendting_Single_Employee(DT_Check.Rows[i]["Auto_id"].ToString());
                            Mail_Checking = true;

                        }
                        else
                        {
                            msg = "OnDuty";
                            SSQL = "Update OnDuty_Mst set status='4' where Auto_id='" + DT_Check.Rows[i]["Auto_id"].ToString() + "' And Loccode='" + SessionLcode + "' And CompCode='" + SessionCcode + "'";
                            dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                            //Mail_Sendting_Single_Employee(DT_Check.Rows[i]["Auto_id"].ToString());
                            Mail_Checking = true;

                        }

                    }
                    // Load_OLD_data();

                }
                btnSearch_Click(sender, e);
                ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "script", "ProgressBarHide();", true);
                if (Mail_Checking == true)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Rejected Successfully...');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert(' Not Rejected...');", true);
                }
            }
            catch (Exception ex)
            {
                string Error_msg = ex.Message.ToString();
                ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "script", "ProgressBarHide();", true);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert(' Failed..." + Error_msg + "');", true);
                //System.Windows.Forms.MessageBox.Show("Please Upload Correct File Format", "Altius InfoSystems", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
            }
        }

        protected void Approve_Sent_Click(object sender, EventArgs e)
        {

            string SSQL = "";
            DataTable DT_Check = new DataTable();
            DataTable DT_Days = new DataTable();
            string Total_Days = "";
            string EmpNo = "";
            bool ErrFlag = false;
            string msg = "";
            //string OTid = e.CommandArgument.ToString();


            bool Mail_Checking = false;
            DataTable DT_RPT = new DataTable();
            DT_RPT = (DataTable)ViewState["ItemTable"];
            string query = "";
            try
            {
                for (int i = 0; i < Repeater1.Items.Count; i++)
                {
                    CheckBox chk = (CheckBox)Repeater1.Items[i].FindControl("ChkPay_Select");
                    if (chk.Checked == true)
                    {
                        //Sent Mail Function Call   
                        // All_Module_Report_files_Add.Clear();
                        string Token_No_Str = DT_RPT.Rows[i]["Auto_id"].ToString();
                        //Update
                        //string SSQL = "";
                        // string msg = "";
                        DataTable DT_VH = new DataTable();
                        DataTable dt_Check = new DataTable();

                        if (RdbLeave.SelectedValue == "0")
                        {

                            SSQL = "Select * from Leave_Register_Mst where LeaveStatus='2' And Loccode='" + SessionLcode + "' And CompCode='" + SessionCcode + "' And Auto_ID='" + DT_RPT.Rows[i]["Auto_id"].ToString() + "'";
                            DT_VH = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_VH.Rows[0]["Auto_id"].ToString() != "")
                            {
                                string From_Date = DT_VH.Rows[0]["FromDate"].ToString();
                                Total_Days = DT_VH.Rows[0]["TotalDays"].ToString();
                                string Year = From_Date.Substring(6, 4); ;
                                EmpNo = DT_VH.Rows[0]["EmpNo"].ToString();
                                string qwer = DT_VH.Rows[0]["LeaveType"].ToString();

                                if (qwer == "Earned Leave")
                                {
                                    SSQL = "Select * from EL_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' ";
                                    SSQL = SSQL + " And Trans_Type <> 'Opening'";
                                    dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                                    if (dt_Check.Rows.Count != 0)
                                    {
                                        SSQL = " Update EL_Credit_Ledger_Det set Minus_Days='" + Total_Days + "'where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                                        SSQL = SSQL + " And Trans_Type <> 'Opening'";
                                        objdata.RptEmployeeMultipleDetails(SSQL);
                                        Mail_Checking = true;
                                    }

                                }
                                else if (qwer == "Compensation Holiday")
                                {
                                    SSQL = "Select * from CF_Credit_Ledger_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' ";
                                    SSQL = SSQL + " And Trans_Type <> 'Opening'";
                                    dt_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                                    if (dt_Check.Rows.Count != 0)
                                    {
                                        SSQL = " Update CF_Credit_Ledger_Det set Minus_Days='" + Total_Days + "'where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " And EL_Year='" + Year + "' And EmpNo='" + EmpNo + "' And Trans_Date_Str='" + From_Date + "'";
                                        SSQL = SSQL + " And Trans_Type <> 'Opening'";
                                        objdata.RptEmployeeMultipleDetails(SSQL);
                                        Mail_Checking = true;
                                    }

                                }
                                else if (qwer == "Loss Of Pay")
                                {
                                    Mail_Checking = true;

                                }
                            }
                            msg = "Leave";
                            SSQL = "Update Leave_Register_Mst set Leavestatus='3' where Auto_id='" + DT_RPT.Rows[i]["Auto_id"].ToString() + "' And Loccode='" + SessionLcode + "' And CompCode='" + SessionCcode + "'";
                            DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                            //Mail_Sendting_Single_Employee(DT_RPT.Rows[i]["Auto_id"].ToString());


                        }
                        else if (RdbLeave.SelectedValue == "1")
                        {
                            msg = "Permission";
                            SSQL = "Update MstPermission set status='3' where Auto_id='" + DT_RPT.Rows[i]["Auto_id"].ToString() + "' And Lcode='" + SessionLcode + "' And CCode='" + SessionCcode + "'";
                            DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                            //Mail_Sendting_Single_Employee(DT_RPT.Rows[i]["Auto_id"].ToString());
                            Mail_Checking = true;

                        }
                        else
                        {
                            msg = "OnDuty";
                            SSQL = "Update OnDuty_Mst set status='3' where Auto_id='" + DT_RPT.Rows[i]["Auto_id"].ToString() + "' And Loccode='" + SessionLcode + "' And CompCode='" + SessionCcode + "'";
                            DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                            //Mail_Sendting_Single_Employee(DT_RPT.Rows[i]["Auto_id"].ToString());
                            Mail_Checking = true;

                        }

                    }
                    //Load_Data_Leave();
                    //Load_Data_Permission();
                    //Load_Data_OnDuty();

                }
                //Load_OLD_data();
                btnSearch_Click(sender, e);
                ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "script", "ProgressBarHide();", true);
                if (Mail_Checking == true)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert('Approved Successfully...');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "SaveMsgAlert(' Not Approved...');", true);
                }
            }
            catch (Exception ex)
            {
                string Error_msg = ex.Message.ToString();
                ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "script", "ProgressBarHide();", true);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "window", "alert(' Failed..." + Error_msg + "');", true);
                //System.Windows.Forms.MessageBox.Show("Please Upload Correct File Format", "Altius InfoSystems", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
            }
        }

        private void Mail_Sendting_Single_Employee(string AutoID)
        {
            //mail code start
            //Get Mail Address
            string query = "";
            string To_Address = "";
            string CC_Address = "";
            string BCC_Address = "";
            string From_Mail_Add = "";
            string From_Mail_Password = "";
            string Mail_Subject = "";
            string Token_No_Str = "";
            string Fromdate = "";
            String Todate = "";
            string FromTime = "";
            string ToTime = "";
            String LeaveType = "";
            string Status = "";
            DataTable DT_Mail = new DataTable();
            DataTable DT = new DataTable();

            //Get From Address And Password 
            From_Mail_Add = "aatm2005@gmail.com";
            From_Mail_Password = "Altius@2005";

            query = "Select * from AA_HR_Mail_Det";
            DT_Mail = objdata.RptEmployeeMultipleDetails(query);
            if (DT_Mail.Rows.Count != 0)
            {
                From_Mail_Add = DT_Mail.Rows[0]["Mail_ID"].ToString();
                From_Mail_Password = DT_Mail.Rows[0]["Mail_Password"].ToString();

            }

            if (RdbLeave.SelectedValue == "0")
            {
                query = "Select EmpNo,FromDate,ToDate,LeaveType,LeaveStatus from Leave_Register_Mst where Auto_ID='" + AutoID + "' and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                DT = objdata.RptEmployeeMultipleDetails(query);

                Token_No_Str = DT.Rows[0]["EmpNo"].ToString();
                Fromdate = DT.Rows[0]["FromDate"].ToString();
                Todate = DT.Rows[0]["ToDate"].ToString();
                LeaveType = DT.Rows[0]["LeaveType"].ToString();
                Status = DT.Rows[0]["LeaveStatus"].ToString();

                if (Status == "3")
                {
                    Mail_Subject = "Your " + LeaveType + " From : " + Fromdate + " TO : " + Todate + " is Approved by Level 3";
                }
                else
                {
                    Mail_Subject = "Your " + LeaveType + " From : " + Fromdate + " TO : " + Todate + " is Rejected by Level 3";
                }

            }
            else if (RdbLeave.SelectedValue == "1")
            {
                query = "Select EmpNo,FromDate,ToDate,FDate,TDate,Status from MstPermission where Auto_ID='" + AutoID + "' and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "'";
                DT = objdata.RptEmployeeMultipleDetails(query);

                Token_No_Str = DT.Rows[0]["EmpNo"].ToString();
                Fromdate = DT.Rows[0]["FDate"].ToString();
                Todate = DT.Rows[0]["TDate"].ToString();
                FromTime = DT.Rows[0]["FromDate"].ToString();
                ToTime = DT.Rows[0]["ToDate"].ToString();
                Status = DT.Rows[0]["Status"].ToString();

                if (Status == "3")
                {
                    Mail_Subject = "Your Applied Permission From: " + Fromdate + " TO : " + Todate + " & Timing:" + FromTime + "-" + ToTime + " is Approved by Level 3";
                }
                else
                {
                    Mail_Subject = "Your Applied Permission From: " + Fromdate + " TO : " + Todate + " & Timing: " + FromTime + "-" + ToTime + " is Rejected by Level 3";
                }

            }
            else
            {
                query = "Select TokenNo,ONDutyFromDate,ONDutyToDate,Days,Status from OnDuty_Mst where Auto_ID='" + AutoID + "' and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                DT = objdata.RptEmployeeMultipleDetails(query);

                Token_No_Str = DT.Rows[0]["TokenNo"].ToString();
                Fromdate = DT.Rows[0]["ONDutyFromDate"].ToString();
                Todate = DT.Rows[0]["ONDutyToDate"].ToString();
                FromTime = DT.Rows[0]["Days"].ToString();
                Status = DT.Rows[0]["Status"].ToString();

                if (Status == "3")
                {
                    Mail_Subject = "Your Applied OnDuty From:" + Fromdate + " TO :" + Todate + " & Days/Hours:" + FromTime + " is Approved by Level 3";
                }
                else
                {
                    Mail_Subject = "Your Applied OnDuty From:" + Fromdate + " TO :" + Todate + " & Days/Hours:" + FromTime + " is Rejected by Level 3";
                }

            }

            query = "Select Mail_ID from Employee_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
            query = query + " And ExistingCode='" + Token_No_Str + "'";
            DT_Mail = objdata.RptEmployeeMultipleDetails(query);
            if (DT_Mail.Rows.Count != 0)
            {
                To_Address = DT_Mail.Rows[0]["Mail_ID"].ToString();

            }
            if (To_Address != "")
            {
                System.Net.Mail.MailMessage message = new System.Net.Mail.MailMessage();

                //message.To.Add(To_Address);
                message.To.Add(To_Address);
                //if (CC_Address != "") { message.CC.Add(CC_Address); }
                //message.Bcc.Add(BCC_Address);
                message.Subject = "Leave/Permission/OD Details";
                message.From = new System.Net.Mail.MailAddress("Leave/Permission/OD Report<" + From_Mail_Add + "> ", "REPORT");
                message.Body = Mail_Subject;
                //message.Attachments.Add(new Attachment("test.pdf", "application/pdf"));
                //Attach_File_Name = "PaySlip_Reports_" + str_month.ToString() + "_" + YR.ToString();
                //Attach_File_Name = Attach_File_Name + "_" + Token_No_Str.ToString() + ".pdf";

                //message.Attachments.Add(new Attachment(new MemoryStream(MergeReports(All_Module_Report_files_Add).ToArray()), Attach_File_Name));

                message.IsBodyHtml = false;
                SmtpClient smtp = new SmtpClient();
                smtp.Host = "smtp.gmail.com";   // We use gmail as our smtp client
                smtp.Port = 587;
                smtp.EnableSsl = true;
                smtp.UseDefaultCredentials = true;
                smtp.Credentials = new System.Net.NetworkCredential(From_Mail_Add, From_Mail_Password);
                smtp.Send(message);
                message.Attachments.Dispose();
                //Mail Code End

            }

            //Response.End();

        }
    }
