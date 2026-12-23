using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Altius.BusinessAccessLayer.BALDataAccess;

public partial class HR_Master_WW_Wages_Cal : System.Web.UI.Page
{
    BALDataAccess objdata = new BALDataAccess();
    TransactionNoGenerate CommonClass_Function = new TransactionNoGenerate();
    string SessionCcode;
    string SessionLcode;
    string SessionUserID;
    string SessionUserName;

    // false = the page does NOT check Add / Edit / Delete rights (same as Omitted Wages page)
    private const bool ENFORCE_RIGHTS = false;

    private const decimal WORK_DAYS = 26;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            Response.Redirect("../Default.aspx");
            return;
        }
        SessionCcode = Session["Ccode"].ToString();
        SessionLcode = Session["Lcode"].ToString();
        SessionUserName = Session["Usernmdisplay"].ToString();
        SessionUserID = Session["UserId"].ToString();

        if (!IsPostBack)
        {
            Page.Title = "PREMIER :: WW Wages Calculation";
            HtmlGenericControl li = (HtmlGenericControl)(Page.Master.FindControl("Menu_Head_HR_Master"));
            li.Attributes.Add("class", "droplink active open");

            Set_Defaults();
        }

        Load_Data();
    }

    // ---------------------------------------------------------------- helpers

    private class Calc
    {
        public decimal Gross, Wage50, Hra, Other, Conv, GrossA;
        public decimal ErPF, ErESI, ErBonus, Spin, Attn, ErFood, ErAmen, TotalB, GrossCTC;
        public decimal EePF, EeESI, EeFood, EeAmen, TotalD;
        public decimal TakeDay, TakeDayIncl, TakeMonth, TakeMonthIncl, ActualCTC;
    }

    // blank = 0. false only when text is entered but is not a valid non-negative amount
    private bool IsValidAmt(string s)
    {
        s = (s ?? "").Trim();
        if (s == "") return true;
        decimal d;
        return decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out d) && d >= 0;
    }

    private decimal ParseAmt(string s)
    {
        decimal d = 0;
        decimal.TryParse((s ?? "").Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out d);
        return d;
    }

    private decimal R2(decimal v)
    {
        return Math.Round(v, 2, MidpointRounding.AwayFromZero);
    }

    // whole rupee, .5 and above goes up (144.72 -> 145)
    private decimal R0(decimal v)
    {
        return Math.Round(v, 0, MidpointRounding.AwayFromZero);
    }

    // number for a SQL statement (always a dot as decimal separator)
    private string Num(decimal v)
    {
        return v.ToString("0.00", CultureInfo.InvariantCulture);
    }

    private string Esc(string s)
    {
        return (s ?? "").Trim().Replace("'", "''");
    }

    private string Txt(decimal v)
    {
        return v.ToString("0.00", CultureInfo.InvariantCulture);
    }

    private string Txt0(decimal v)
    {
        return v.ToString("0", CultureInfo.InvariantCulture);
    }

    // Shows the real error instead of failing silently
    private void ShowError(string where, Exception ex)
    {
        string msg = (where + " : " + ex.Message).Replace("'", " ").Replace("\r", " ").Replace("\n", " ");
        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "err" + Guid.NewGuid().ToString("N"), "SaveMsgAlert('" + msg + "');", true);
    }

    private void Alert(string msg)
    {
        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "msg" + Guid.NewGuid().ToString("N"), "SaveMsgAlert('" + msg.Replace("'", " ") + "');", true);
    }

    // ---------------------------------------------------------------- calculation (same rules as the WW sheet, column "1 -6 months")

    private Calc Compute()
    {
        // calculated at full precision exactly like the Excel sheet, each value is rounded to 2 decimals only for display / saving
        decimal gross = ParseAmt(txtGross.Text);

        // Earnings - % of Gross Wage Fixed
        decimal wage = gross * 0.50m;
        decimal hra = gross * 0.30m;
        decimal oth = gross * 0.10m;
        decimal conv = gross * 0.10m;
        decimal grossA = wage + hra + oth + conv;

        // Employer liability for CTC
        decimal erPF = wage * 0.12m;
        decimal erESI = wage * 0.0325m;
        decimal erBonus = wage * 0.0833m;
        decimal spin = ParseAmt(txtSpin.Text);
        decimal attn = ParseAmt(txtAttn.Text);
        decimal erFood = ParseAmt(txtErFood.Text);
        decimal erAmen = ParseAmt(txtErAmen.Text);
        decimal totalB = erPF + erESI + erBonus + spin + attn + erFood + erAmen;
        decimal grossCTC = grossA + totalB;

        // Employee deductions
        decimal eePF = wage * 0.12m;
        decimal eeESI = wage * 0.0075m;
        decimal eeFood = ParseAmt(txtEeFood.Text);
        decimal eeAmen = ParseAmt(txtEeAmen.Text);
        decimal totalD = eePF + eeESI + eeFood + eeAmen;

        // Take home
        decimal takeDay = grossA - totalD;
        decimal takeDayIncl = takeDay + attn;

        Calc c = new Calc();
        c.Gross = R2(gross);
        c.Wage50 = R2(wage);
        c.Hra = R2(hra);
        c.Other = R2(oth);
        c.Conv = R2(conv);
        c.GrossA = R2(grossA);
        c.ErPF = R2(erPF);
        c.ErESI = R2(erESI);
        c.ErBonus = R2(erBonus);
        c.Spin = R2(spin);
        c.Attn = R2(attn);
        c.ErFood = R2(erFood);
        c.ErAmen = R2(erAmen);
        c.TotalB = R2(totalB);
        c.GrossCTC = R2(grossCTC);
        c.EePF = R2(eePF);
        c.EeESI = R2(eeESI);
        c.EeFood = R2(eeFood);
        c.EeAmen = R2(eeAmen);
        c.TotalD = R2(totalD);
        // the 5 take-home values are rounded off to whole rupees
        c.TakeDay = R0(takeDay);
        c.TakeDayIncl = R0(takeDayIncl);
        c.TakeMonth = R0(takeDay * WORK_DAYS);
        c.TakeMonthIncl = R0(takeDayIncl * WORK_DAYS);
        c.ActualCTC = R0(grossCTC - totalD);
        return c;
    }

    // puts the calculated (read only) values on the screen
    private void ShowCalc(Calc c)
    {
        txtWage50.Text = Txt(c.Wage50);
        txtHRA.Text = Txt(c.Hra);
        txtOther.Text = Txt(c.Other);
        txtConv.Text = Txt(c.Conv);
        txtGrossA.Text = Txt(c.GrossA);

        txtErPF.Text = Txt(c.ErPF);
        txtErESI.Text = Txt(c.ErESI);
        txtErBonus.Text = Txt(c.ErBonus);
        txtTotalB.Text = Txt(c.TotalB);
        txtGrossCTC.Text = Txt(c.GrossCTC);

        txtEePF.Text = Txt(c.EePF);
        txtEeESI.Text = Txt(c.EeESI);
        txtTotalD.Text = Txt(c.TotalD);

        txtTakeDay.Text = Txt0(c.TakeDay);
        txtTakeDayIncl.Text = Txt0(c.TakeDayIncl);
        txtTakeMonth.Text = Txt0(c.TakeMonth);
        txtTakeMonthIncl.Text = Txt0(c.TakeMonthIncl);
        txtActualCTC.Text = Txt0(c.ActualCTC);
    }

    // new entry: the amounts without a percentage start at 0.00
    private void Set_Defaults()
    {
        txtFromMonth.Text = "";
        txtToMonth.Text = "";
        txtGross.Text = "";

        txtSpin.Text = "0.00";
        txtAttn.Text = "0.00";
        txtErFood.Text = "0.00";
        txtErAmen.Text = "0.00";
        txtEeFood.Text = "0.00";
        txtEeAmen.Text = "0.00";

        ShowCalc(Compute());
    }

    // ---------------------------------------------------------------- save / update

    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            bool RRights_Check = !ENFORCE_RIGHTS || CommonClass_Function.AddRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "WW Wages Cal");
            if (RRights_Check == false)
            {
                Alert("You Do Not Have Rights to Add...");
                return;
            }

            int FromMonth = 0, ToMonth = 0;
            bool ErrFlag = false;

            if (!int.TryParse(txtFromMonth.Text.Trim(), out FromMonth) || FromMonth < 1)
            {
                ErrFlag = true; Alert("Enter a valid From Month...");
            }
            else if (!int.TryParse(txtToMonth.Text.Trim(), out ToMonth) || ToMonth < 1)
            {
                ErrFlag = true; Alert("Enter a valid To Month...");
            }
            else if (ToMonth < FromMonth)
            {
                ErrFlag = true; Alert("To Month should not be less than From Month...");
            }
            else if (!IsValidAmt(txtGross.Text) || ParseAmt(txtGross.Text) <= 0)
            {
                ErrFlag = true; Alert("Enter the Gross Wage Fixed...");
            }
            else if (!IsValidAmt(txtSpin.Text) || !IsValidAmt(txtAttn.Text) || !IsValidAmt(txtErFood.Text) || !IsValidAmt(txtErAmen.Text)
                  || !IsValidAmt(txtEeFood.Text) || !IsValidAmt(txtEeAmen.Text))
            {
                ErrFlag = true; Alert("Enter a valid amount in the allowance / expense fields...");
            }

            // all the totals are always calculated on the server again
            Calc c = Compute();
            ShowCalc(c);
            if (ErrFlag) return;

            TransactionNoGenerate Entry_Log = new TransactionNoGenerate();
            string LogKey = FromMonth + " - " + ToMonth + " months";

            // column name -> value (already formatted for SQL)
            List<string> cols = new List<string>();
            List<string> vals = new List<string>();
            Action<string, string> add = delegate (string col, string val) { cols.Add(col); vals.Add(val); };

            add("FromMonth", FromMonth.ToString());
            add("ToMonth", ToMonth.ToString());
            add("SlabName", "'" + FromMonth + " - " + ToMonth + " months'");
            add("GrossWage", Num(c.Gross));
            add("Wage50", Num(c.Wage50));
            add("HRA30", Num(c.Hra));
            add("OtherAllow10", Num(c.Other));
            add("ConvAllow10", Num(c.Conv));
            add("GrossA", Num(c.GrossA));
            add("Er_PF12", Num(c.ErPF));
            add("Er_ESI325", Num(c.ErESI));
            add("Er_Bonus833", Num(c.ErBonus));
            add("SpinningAllow", Num(c.Spin));
            add("AttnIncentive", Num(c.Attn));
            add("Er_FoodExp", Num(c.ErFood));
            add("Er_Amenities", Num(c.ErAmen));
            add("TotalB", Num(c.TotalB));
            add("GrossCTC", Num(c.GrossCTC));
            add("Ee_PF12", Num(c.EePF));
            add("Ee_ESI075", Num(c.EeESI));
            add("Ee_FoodExp", Num(c.EeFood));
            add("Ee_Amenities", Num(c.EeAmen));
            add("TotalDed", Num(c.TotalD));
            add("TakeHomeDay", Num(c.TakeDay));
            add("TakeHomeDayIncl", Num(c.TakeDayIncl));
            add("TakeHomeMonth", Num(c.TakeMonth));
            add("TakeHomeMonthIncl", Num(c.TakeMonthIncl));
            add("ActualCTCDay", Num(c.ActualCTC));

            string query = "";

            if (btnSave.Text == "Save")
            {
                Entry_Log.Entry_Log_Save(SessionCcode, SessionLcode, SessionUserName, "", LogKey, "Master - WW Wages Cal", "Both", "", "Add");

                // duplicate check : same months and same gross wage
                query = "Select ID from WW_Wages_Cal where FromMonth=" + FromMonth + " And ToMonth=" + ToMonth + " And GrossWage=" + Num(c.Gross);
                query += " And CompCode='" + Esc(SessionCcode) + "' and LocCode='" + Esc(SessionLcode) + "'";
                DataTable DT_Chk = objdata.RptEmployeeMultipleDetails(query);

                if (DT_Chk.Rows.Count != 0)
                {
                    Alert("Entry Already Registered");
                    return;
                }

                add("CompCode", "'" + Esc(SessionCcode) + "'");
                add("LocCode", "'" + Esc(SessionLcode) + "'");
                add("CreatedBy", "'" + Esc(SessionUserName) + "'");
                add("CreatedOn", "GetDate()");

                query = "Insert into WW_Wages_Cal (" + string.Join(",", cols.ToArray()) + ") Values (" + string.Join(",", vals.ToArray()) + ")";
                objdata.RptEmployeeMultipleDetails(query);

                Alert("Saved Successfully...!");
            }
            else if (btnSave.Text == "Update")
            {
                Entry_Log.Entry_Log_Save(SessionCcode, SessionLcode, SessionUserName, "", LogKey, "Master - WW Wages Cal", "Both", "", "Edit");

                List<string> sets = new List<string>();
                for (int i = 0; i < cols.Count; i++) sets.Add(cols[i] + "=" + vals[i]);
                sets.Add("ModifiedBy='" + Esc(SessionUserName) + "'");
                sets.Add("ModifiedOn=GetDate()");

                query = "Update WW_Wages_Cal set " + string.Join(",", sets.ToArray()) + " where ID='" + Esc(txtID.Value) + "'";
                query += " And CompCode='" + Esc(SessionCcode) + "' and LocCode='" + Esc(SessionLcode) + "'";
                objdata.RptEmployeeMultipleDetails(query);

                Alert("Updated Successfully...!");
            }

            Clear_All_Field();
            Load_Data();
        }
        catch (Exception ex)
        {
            ShowError("Save failed", ex);
        }
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        Clear_All_Field();
    }

    private void Clear_All_Field()
    {
        txtID.Value = "";
        btnSave.Text = "Save";
        Set_Defaults();
    }

    // ---------------------------------------------------------------- grid edit / delete

    protected void GridEditEnquiryClick(object sender, CommandEventArgs e)
    {
        try
        {
            bool RRights_Check = !ENFORCE_RIGHTS || CommonClass_Function.ModifyRights_Check(SessionCcode, SessionLcode, SessionUserID, "12", "3", "WW Wages Cal");
            if (RRights_Check == false)
            {
                Alert("You Do Not Have Rights to Edit...");
                return;
            }

            string query = "Select * from WW_Wages_Cal where ID='" + Esc(e.CommandName.ToString()) + "'";
            query += " And CompCode='" + Esc(SessionCcode) + "' and LocCode='" + Esc(SessionLcode) + "'";
            DataTable DT = objdata.RptEmployeeMultipleDetails(query);

            if (DT.Rows.Count != 0)
            {
                DataRow r = DT.Rows[0];
                txtID.Value = r["ID"].ToString();
                txtFromMonth.Text = r["FromMonth"].ToString();
                txtToMonth.Text = r["ToMonth"].ToString();
                txtGross.Text = Txt(ParseAmt(r["GrossWage"].ToString()));

                txtSpin.Text = Txt(ParseAmt(r["SpinningAllow"].ToString()));
                txtAttn.Text = Txt(ParseAmt(r["AttnIncentive"].ToString()));
                txtErFood.Text = Txt(ParseAmt(r["Er_FoodExp"].ToString()));
                txtErAmen.Text = Txt(ParseAmt(r["Er_Amenities"].ToString()));
                txtEeFood.Text = Txt(ParseAmt(r["Ee_FoodExp"].ToString()));
                txtEeAmen.Text = Txt(ParseAmt(r["Ee_Amenities"].ToString()));

                ShowCalc(Compute());
                btnSave.Text = "Update";
            }
            else
            {
                Clear_All_Field();
            }
        }
        catch (Exception ex)
        {
            ShowError("Edit failed", ex);
        }
    }

    protected void GridDeleteEnquiryClick(object sender, CommandEventArgs e)
    {
        try
        {
            bool RRights_Check = !ENFORCE_RIGHTS || CommonClass_Function.DeleteRights_Check(SessionCcode, SessionLcode, SessionUserID, "3", "3", "WW Wages Cal");
            if (RRights_Check == false)
            {
                Alert("You Do Not Have Rights to Delete...");
                return;
            }

            string query = "Select * from WW_Wages_Cal where ID='" + Esc(e.CommandName.ToString()) + "'";
            query += " And CompCode='" + Esc(SessionCcode) + "' and LocCode='" + Esc(SessionLcode) + "'";
            DataTable DT = objdata.RptEmployeeMultipleDetails(query);

            if (DT.Rows.Count != 0)
            {
                string Period = DT.Rows[0]["FromMonth"].ToString() + " - " + DT.Rows[0]["ToMonth"].ToString() + " months";

                TransactionNoGenerate Entry_Log = new TransactionNoGenerate();
                Entry_Log.Entry_Log_Save(SessionCcode, SessionLcode, SessionUserName, "", Period, "Master - WW Wages Cal", "Both", "", "Delete");

                query = "Delete from WW_Wages_Cal where ID='" + Esc(e.CommandName.ToString()) + "'";
                query += " And CompCode='" + Esc(SessionCcode) + "' and LocCode='" + Esc(SessionLcode) + "'";
                objdata.RptEmployeeMultipleDetails(query);

                Alert("Details Deleted Successfully");
            }
            else
            {
                Alert("Details Not Found");
            }

            if (txtID.Value == e.CommandName.ToString()) Clear_All_Field();
            Load_Data();
        }
        catch (Exception ex)
        {
            ShowError("Delete failed", ex);
        }
    }

    // ---------------------------------------------------------------- list

    private void Load_Data()
    {
        try
        {
            string query = "Select ID, FromMonth, ToMonth, SlabName,";
            query += " GrossWage, Wage50, HRA30, OtherAllow10, ConvAllow10, GrossA, TotalB, GrossCTC, TotalDed, TakeHomeDay, TakeHomeMonth, ActualCTCDay";
            query += " from WW_Wages_Cal where CompCode='" + Esc(SessionCcode) + "' and LocCode='" + Esc(SessionLcode) + "'";
            query += " order by FromMonth, ToMonth, ID desc";

            DataTable DT = objdata.RptEmployeeMultipleDetails(query);
            Repeater1.DataSource = DT;
            Repeater1.DataBind();
        }
        catch (Exception ex)
        {
            ShowError("Loading the list failed", ex);
        }
    }
}