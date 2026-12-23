using System;
using System.Data;
using System.Globalization;
using System.Text;

/// <summary>
/// Helper for SalaryCalcPay: reads the amounts saved on the Allowance / Deduction page
/// (table eAlert_Deduction_Det) and carries them into SalaryDetails.
/// Put this file in App_Code next to PayslipPdf.cs.
/// </summary>
public static class AlertDed
{
    // deductions that SalaryCalcPay did not know about (same names as the Excel / eAlert / SalaryDetails column)
    public static readonly string[] Ded = {
        "Gas_Fire_Wood", "CL_Food_Ded_3", "CL_Food_Ded_4", "Agent_Advance", "Women_Worker_Club",
        "Marriage_Deduction", "Petti_Shop_Deduction", "Snacks_Deduction", "Staff_Welfare_Fund",
        "Excess_LOP_Deduction", "Notice_Pay_Recorvery", "Income_Tax"
    };

    // earnings that SalaryCalcPay did not know about
    public static readonly string[] Earn = { "Arrear", "Omitted_Wages", "Refund", "Shift_Allowance", "Perform_Inc" };

    static string[] All()
    {
        string[] all = new string[Ded.Length + Earn.Length];
        Ded.CopyTo(all, 0);
        Earn.CopyTo(all, Ded.Length);
        return all;
    }

    /// <summary>Value of the first listed column that exists in the row and is a number; "0" if none.</summary>
    public static string Get(DataRow r, params string[] names)
    {
        foreach (string n in names)
        {
            if (r.Table.Columns.Contains(n) && r[n] != DBNull.Value)
            {
                decimal d;
                if (decimal.TryParse(Convert.ToString(r[n]), NumberStyles.Any, CultureInfo.InvariantCulture, out d))
                    return d.ToString(CultureInfo.InvariantCulture);
            }
        }
        return "0";
    }

    /// <summary>Adds the extra columns (default "0") to the employee table.</summary>
    public static void AddColumns(DataTable dt)
    {
        foreach (string n in All())
        {
            if (dt.Columns.Contains(n)) continue;
            DataColumn c = new DataColumn(n, typeof(string));
            c.DefaultValue = "0";
            dt.Columns.Add(c);
        }
    }

    /// <summary>Copies the extra amounts from the saved eAlert row into the employee row.</summary>
    public static void Fill(DataRow target, DataRow saved)
    {
        foreach (string n in All()) target[n] = Get(saved, n);
    }

    public static decimal Sum(DataRow r, string[] names)
    {
        decimal total = 0m;
        foreach (string n in names)
        {
            decimal d;
            if (decimal.TryParse(Get(r, n), NumberStyles.Any, CultureInfo.InvariantCulture, out d)) total += d;
        }
        return total;
    }

    /// <summary>",[Gas_Fire_Wood],[CL_Food_Ded_3],..." to append to the Insert column list.</summary>
    public static string Cols()
    {
        StringBuilder sb = new StringBuilder();
        foreach (string n in All()) sb.Append(",[" + n + "]");
        return sb.ToString();
    }

    /// <summary>",'500','0',..." to append to the Insert values, same order as Cols().</summary>
    public static string Vals(DataRow r)
    {
        StringBuilder sb = new StringBuilder();
        foreach (string n in All()) sb.Append(",'" + Get(r, n) + "'");
        return sb.ToString();
    }
}
