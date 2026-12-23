using System;
using System.Data;
using System.Text;

/// <summary>
/// Full and final settlement receipt. There is no settlement table, so amounts are worked out from
/// Employee_Mst, EL_Credit_Ledger_Det, Bonus_Details and AdvancePayment.
/// </summary>
public class FullFinalSettlementReport : FormReportBase
{
    public FullFinalSettlementReport(ReportDbHelper db) : base(db, "FullFinalSettlement", "Full & Final Settlement")
    {
        _config.DateRange = true;   // applies to date of leaving
        _config.Employee = true;
        _config.Dept = true;
    }

    private class Settlement
    {
        public DataRow Emp;
        public DateTime Left;
        public decimal Wage, ElDays, ElAmount, BonusGross, Bonus, GratuityWage, GratuityYears, Gratuity, Unpaid, Deductions;
        public decimal Net;
    }

    private DataTable Leavers(ReportFilter f)
    {
        DataTable all = GetEmployeeRows(f, false);
        DataTable result = all.Clone();
        foreach (DataRow e in all.Rows)
        {
            DateTime? left = LeftDate(e);
            if (!left.HasValue)
            {
                if (HasValue(f.EmpCode)) Warn(S(e, "ExistingCode") + " has no relieving date (DOR), so no settlement was made.");
                continue;
            }
            if (f.FromDate.HasValue && left.Value.Date < f.FromDate.Value) continue;
            if (f.ToDate.HasValue && left.Value.Date > f.ToDate.Value) continue;
            result.ImportRow(e);
        }
        return result;
    }

    private Settlement Calculate(ReportFilter f, DataRow e)
    {
        Settlement s = new Settlement();
        s.Emp = e;
        s.Left = LeftDate(e).Value;
        s.Wage = Dec(e, "BaseSalary");

        // Staff are monthly paid (26 days); everyone else has a daily wage.
        bool monthly = S(e, "CatName").ToUpperInvariant() == "STAFF";
        decimal perDay = monthly ? s.Wage / 26m : s.Wage;

        DataTable el = TryQuery("earned leave ledger",
            @"SELECT ISNULL(SUM(TRY_CONVERT(DECIMAL(10,2), Add_Days)), 0)
                   - ISNULL(SUM(TRY_CONVERT(DECIMAL(10,2), Minus_Days)), 0) AS Balance
              FROM EL_Credit_Ledger_Det
              WHERE CompCode = @CompCode AND LocCode = @LocCode AND EmpNo = @EmpNo AND LeaveType = 'Earned Leave'",
            P("@CompCode", f.CompCode), P("@LocCode", f.LocCode), P("@EmpNo", S(e, "EmpNo")));
        if (el.Rows.Count > 0) s.ElDays = Math.Max(0m, Dec(el.Rows[0], "Balance"));
        s.ElAmount = Math.Round(perDay, 0, MidpointRounding.AwayFromZero) * s.ElDays;

        int bonusYear = s.Left.Month >= 4 ? s.Left.Year : s.Left.Year - 1;
        DataTable bonus = TryQuery("bonus details",
            "SELECT * FROM Bonus_Details WHERE Ccode = @CompCode AND Lcode = @LocCode AND EmpNo = @EmpNo AND Bonus_Year = @Year",
            P("@CompCode", f.CompCode), P("@LocCode", f.LocCode), P("@EmpNo", S(e, "EmpNo")), P("@Year", bonusYear.ToString()));
        if (bonus.Rows.Count > 0)
        {
            s.BonusGross = Dec(bonus.Rows[0], "Gross_Sal");
            s.Bonus = Dec(bonus.Rows[0], "Final_Bonus_Amt");
        }

        // Gratuity: payable after 5 years; a part year over 6 months counts as a full year.
        DateTime? doj = Date(e, "DOJ");
        if (doj.HasValue)
        {
            int months = (s.Left.Year - doj.Value.Year) * 12 + s.Left.Month - doj.Value.Month;
            if (s.Left.Day < doj.Value.Day) months--;
            if (months >= 60)
            {
                s.GratuityYears = months / 12 + (months % 12 >= 6 ? 1 : 0);
                s.GratuityWage = s.Wage;
                decimal fifteenDays = monthly ? s.Wage * 15m / 26m : s.Wage * 15m;
                s.Gratuity = Math.Round(fifteenDays * s.GratuityYears, 0, MidpointRounding.AwayFromZero);
            }
        }

        DataTable advance = TryQuery("advance balance",
            @"SELECT ISNULL(SUM(TRY_CONVERT(DECIMAL(18,2), BalanceAmount)), 0) AS Balance FROM AdvancePayment
              WHERE Ccode = @CompCode AND Lcode = @LocCode AND EmpNo = @EmpNo AND Completed = 'N'",
            P("@CompCode", f.CompCode), P("@LocCode", f.LocCode), P("@EmpNo", S(e, "EmpNo")));
        if (advance.Rows.Count > 0) s.Deductions = Dec(advance.Rows[0], "Balance");

        s.Unpaid = 0m;   // no unpaid-salary source identified
        s.Net = Math.Round(s.ElAmount + s.Bonus + s.Gratuity + s.Unpaid - s.Deductions, 0, MidpointRounding.AwayFromZero);
        return s;
    }

    public override DataTable GetData(ReportFilter filter)
    {
        DataTable t = TextTable("Emp Code", "Employee Name", "Designation", "DOJ", "DOL", "Wages", "EL Days",
            "EL Amount", "Bonus Amount", "Gratuity Amount", "Unpaid Salary", "Deduction Amount", "Net Pay");
        foreach (DataRow e in Leavers(filter).Rows)
        {
            Settlement s = Calculate(filter, e);
            t.Rows.Add(S(e, "ExistingCode"), S(e, "FirstName"), S(e, "Designation"), FormatDate(Date(e, "DOJ")),
                FormatDate(s.Left), Money(s.Wage), Money(s.ElDays), Money(s.ElAmount), Money(s.Bonus),
                Money(s.Gratuity), Money(s.Unpaid), Money(s.Deductions), Money(s.Net));
        }
        return t;
    }

    public override string BuildHtml(ReportFilter filter)
    {
        StringBuilder sb = new StringBuilder();
        DataTable leavers = Leavers(filter);
        if (leavers.Rows.Count == 0) { NoRecords(sb); return sb.ToString(); }

        CompanyInfo company = GetCompany(filter);
        foreach (DataRow e in leavers.Rows) Page(sb, company, Calculate(filter, e));
        return sb.ToString();
    }

    private void Page(StringBuilder sb, CompanyInfo company, Settlement s)
    {
        DataRow e = s.Emp;
        string name = S(e, "FirstName");

        sb.Append("<div class='page box'><h2 class='c'>").Append(H(company.Name)).Append("</h2>")
          .Append("<div class='c b'><u>FULL &amp; FINAL SETTLEMENT</u><br/>முழு / இறுதி கணக்கு முடிப்பு விபரம்</div>")
          .Append("<table class='plain'>");
        Pair(sb, "Emp Name", "பெயர்", name, "Date of Payment", "பணம் வழங்கப்பட்ட தேதி", FormatDate(DateTime.Today));
        Pair(sb, "E.Code", "தொ. எண்", S(e, "ExistingCode"), "DOJ", "வேலைக்கு சேர்ந்த நாள்", FormatDate(Date(e, "DOJ")));
        Pair(sb, "Designation", "பதவி", S(e, "Designation"), "DOL", "வேலையிலிருந்து விலகிய நாள்", FormatDate(s.Left));
        Pair(sb, "Reason for Settlement", "கணக்கு முடிப்பதற்கான காரணம்", S(e, "Reason"), "Wages", "தினசரி ஊதியம்", Money(s.Wage));
        sb.Append("</table><hr/><table class='plain'>");

        Amount(sb, "Leave Salary", "விடுப்பு சம்பளம்", "Earned Leave Days : " + Money(s.ElDays), "Earned Leave Amount : " + Money(s.ElAmount), "");
        Amount(sb, "Bonus", "போனஸ்", "Bonus Gross Amount : " + Money(s.BonusGross), "Bonus Amount : " + Money(s.Bonus), "");
        Amount(sb, "Gratuity", "பணிக்கொடை", "Gratuity Salary : " + Money(s.GratuityWage), "Gratuity Years : " + Money(s.GratuityYears), "Gratuity Amount : " + Money(s.Gratuity));
        Amount(sb, "Un paid Salary", "சம்பள நிலுவை", Money(s.Unpaid), "", "");
        Amount(sb, "Deductions If any", "பிடித்தங்கள் இருந்தால்", Money(s.Deductions), "", "");

        sb.Append("</table><hr/><div class='c b'>RECEIPT / இரசீது</div>")
          .Append("<p>Received with thanks from M/S ").Append(H(company.Name)).Append(" for Rs <span class='fill'>")
          .Append(Money(s.Net)).Append("</span> towards full and final settlement of all my dues and claims during my working period in the company.</p>")
          .Append("<p>எனது / நான் ஆகிய திரு/திருமதி <span class='fill'>").Append(H(name))
          .Append("</span> இந்நிறுவனத்திலிருந்து முழு மற்றும் இறுதியாக கணக்கு முடிக்கப்பட்ட வரவுசெலவு தொகையான ரூ. <span class='fill'>")
          .Append(Money(s.Net))
          .Append("</span> ஐ மிக்க நன்றியுடன் பெற்றுக்கொண்டேன். மேலும் இதன் கையொப்பமிடப்பட்ட மற்றும் சான்றளிக்கப்பட்ட நகலையும் பெற்றுக்கொண்டேன்.</p>")
          .Append("<div class='split sign'><span>Employee Signature<br/>தொழிலாளர் கையொப்பம்</span>")
          .Append("<span>Authorized Signature<br/>நிர்வாகத்தினர் கையொப்பம்</span></div></div>");
    }

    private static string Label(string english, string tamil)
    {
        return H(english) + "<br/><small>" + tamil + "</small>";
    }

    private static void Pair(StringBuilder sb, string l1, string t1, string v1, string l2, string t2, string v2)
    {
        sb.Append("<tr><td>").Append(Label(l1, t1)).Append("</td><td>: ").Append(H(v1))
          .Append("</td><td>").Append(Label(l2, t2)).Append("</td><td>: ").Append(H(v2)).Append("</td></tr>");
    }

    private static void Amount(StringBuilder sb, string label, string tamil, string a, string b, string c)
    {
        sb.Append("<tr><td>").Append(Label(label, tamil)).Append("</td><td>: ").Append(H(a))
          .Append("</td><td>").Append(H(b)).Append("</td><td>").Append(H(c)).Append("</td></tr>");
    }
}
