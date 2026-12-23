using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

/// <summary>Form V - Service Record (two pages per employee).</summary>
public class ServiceRecord : FormReportBase
{
    public ServiceRecord(ReportDbHelper db) : base(db, "ServiceRecord", "Service Record (Form V)")
    {
        _config.DateRange = true;
        _config.Employee = true;
        _config.Dept = true;
    }

    public override DataTable GetData(ReportFilter filter)
    {
        DataTable t = TextTable("Emp Code", "Employee Name", "Father / Husband", "Sex", "DOB", "DOJ",
            "Department", "Designation", "Qualification", "PF No", "ESI No", "Salary");
        foreach (DataRow e in GetEmployeeRows(filter, true).Rows)
        {
            t.Rows.Add(S(e, "ExistingCode"), S(e, "FirstName"), S(e, "FamilyDetails"), S(e, "Gender"),
                FormatDate(Date(e, "BirthDate")), FormatDate(Date(e, "DOJ")), S(e, "DeptName"), S(e, "Designation"),
                S(e, "Qualification"), First(S(e, "PFNo"), S(e, "UAN")), S(e, "ESINo"), Money(Dec(e, "BaseSalary")));
        }
        return t;
    }

    public override string BuildHtml(ReportFilter filter)
    {
        StringBuilder sb = new StringBuilder();
        DataTable employees = GetEmployeeRows(filter, true);
        if (employees.Rows.Count == 0) { NoRecords(sb); return sb.ToString(); }

        CompanyInfo company = GetCompany(filter);
        foreach (DataRow e in employees.Rows)
        {
            PageOne(sb, filter, company, e);
            PageTwo(sb, filter, company, e);
        }
        return sb.ToString();
    }

    private void PageOne(StringBuilder sb, ReportFilter f, CompanyInfo company, DataRow e)
    {
        string doj = FormatDate(Date(e, "DOJ"));
        sb.Append("<div class='page box'><h2 class='c'>").Append(H(company.Name)).Append("</h2>")
          .Append("<div class='c b'>FORM V<br/>THE INDUSTRIAL EMPLOYMENT (STANDING ORDERS)<br/>")
          .Append("CENTRAL RULES, 1946, <i>Standing Order I, Schedule I-B</i><br/><u>SERVICE RECORD</u></div>")
          .Append("<div class='r'>Service Card DOJ : ").Append(H(doj))
          .Append("<br/>Service Card Closed On : ").Append(H(FormatDate(LeftDate(e)))).Append("</div>");

        Field(sb, "1)", "Employee Code", S(e, "ExistingCode"));
        Field(sb, "2)", "Employee Name", S(e, "FirstName"));
        Field(sb, "3)", "Father's / Husband's Name", S(e, "FamilyDetails"));
        Field(sb, "4)", "Sex", S(e, "Gender"));
        Field(sb, "5)", "Date Of Birth", FormatDate(Date(e, "BirthDate")));
        Field(sb, "6)", "Date Of Joining", doj);
        Field(sb, "7)", "Department & Section", Join(" / ", S(e, "DeptName"), S(e, "SubSection_Name")));
        Field(sb, "8)", "Educational Qualification", S(e, "Qualification"));
        Field(sb, "9)", "Identification Marks", Join(", ", S(e, "IDMark1"), S(e, "IDMark2")));
        Field(sb, "10)", "Provident Fund No", First(S(e, "PFNo"), S(e, "UAN")));
        Field(sb, "11)", "ESI No", S(e, "ESINo"));
        Field(sb, "12)", "Specimen Signature / Thumb Impression", "");

        sb.Append("<div class='sec'>13) Employee History :- (Including transfer, deputation, etc..)</div>")
          .Append("<table class='g'><tr><th>S.No</th><th>Emp Code</th><th>Designation</th><th>Salary Rs.</th>")
          .Append("<th>Effect Date /<br/>DOL</th><th>Left Reason /<br/>Trans</th><th>Remarks</th></tr>");

        int n = 1;
        DateTime? left = LeftDate(e);
        HistoryRow(sb, n++, S(e, "ExistingCode"), S(e, "Designation"), Money(Dec(e, "BaseSalary")),
            doj + (left.HasValue ? " / " + FormatDate(left) : ""), left.HasValue ? S(e, "Reason") : "", "");

        DataTable history = TryQuery("employee history",
            "SELECT * FROM Employee_History WHERE Ccode = @CompCode AND Lcode = @LocCode AND MachineID = @MachineID",
            P("@CompCode", f.CompCode), P("@LocCode", f.LocCode), P("@MachineID", S(e, "MachineID")));
        foreach (DataRow h in history.Rows)
        {
            HistoryRow(sb, n++, S(h, "ExistingCode"), "", "", S(h, "TransDate"), "", S(h, "Reason"));
        }
        for (; n <= 4; n++) HistoryRow(sb, 0, "", "", "", "", "", "");
        sb.Append("</table>");

        sb.Append("<div class='sec'>14) Details Of Disciplinary Action</div>");
        DataTable memos = TryQuery("disciplinary memos",
            @"SELECT * FROM Emp_Memo_Sub WHERE CompCode = @CompCode AND LocCode = @LocCode
              AND Token_No = @Code AND Memo_Status = '1'",
            P("@CompCode", f.CompCode), P("@LocCode", f.LocCode), P("@Code", S(e, "ExistingCode")));
        List<string> lines = new List<string>();
        foreach (DataRow m in memos.Rows)
        {
            lines.Add(Join(" - ", S(m, "Memo_Date"), S(m, "Memo_Issue"), S(m, "Memo_Action"), S(m, "Memo_Reason")));
        }
        Lines(sb, lines);
        sb.Append("</div>");
    }

    private void PageTwo(StringBuilder sb, ReportFilter f, CompanyInfo company, DataRow e)
    {
        sb.Append("<div class='page box'><div class='sec'>15) Details Of Promotion & Increments</div>")
          .Append("<table class='g'><tr><th>S.No</th><th>Date Of Promotion</th><th>Promoted As</th><th>Attested By</th></tr>");
        for (int i = 1; i <= 3; i++) sb.Append("<tr><td>").Append(i).Append(")</td><td></td><td></td><td></td></tr>");
        sb.Append("</table><table class='g'><tr><th>S.No</th><th>Amount Of Increment</th><th>Date Of Increment</th><th>Attested By</th></tr>");

        DataTable increments = TryQuery("salary increments",
            @"SELECT * FROM Salary_Update_Det WHERE CompCode = @CompCode AND LocCode = @LocCode
              AND ExistingCode = @Code AND Approve_Status = 'Approve'",
            P("@CompCode", f.CompCode), P("@LocCode", f.LocCode), P("@Code", S(e, "ExistingCode")));
        int rows = Math.Max(3, increments.Rows.Count);
        for (int i = 0; i < rows; i++)
        {
            DataRow r = i < increments.Rows.Count ? increments.Rows[i] : null;
            sb.Append("<tr><td>").Append(i + 1).Append(")</td><td>")
              .Append(r == null ? "" : Money(Dec(r, "New_Salary") - Dec(r, "OLD_Salary")))
              .Append("</td><td>").Append(H(S(r, "Revesion_date"))).Append("</td><td></td></tr>");
        }
        sb.Append("</table>");

        sb.Append("<div class='sec'>16) Details Of Recommendation & Achievements</div>");
        Lines(sb, new List<string>());
        Field(sb, "17)", "Date Of Resignation / Retirement / Termination", FormatDate(LeftDate(e)));
        Field(sb, "18)", "Exit - Interview Details :", LeftDate(e).HasValue ? S(e, "Reason") : "");

        sb.Append("<div class='r sign'>FOR &nbsp; ").Append(H(company.Name)).Append("</div>")
          .Append("<div class='split'><span>").Append(H(FormatDate(Date(e, "DOJ"))))
          .Append("</span><span>Signature Of Employer</span></div></div>");
    }

    private static void HistoryRow(StringBuilder sb, int no, params string[] cells)
    {
        sb.Append("<tr><td>").Append(no > 0 ? no.ToString() : "&nbsp;").Append("</td>");
        foreach (string c in cells) sb.Append("<td>").Append(H(c)).Append("</td>");
        sb.Append("</tr>");
    }

    private static void Lines(StringBuilder sb, List<string> items)
    {
        int rows = Math.Max(3, items.Count);
        for (int i = 0; i < rows; i++) Field(sb, (i + 1) + ")", "", i < items.Count ? items[i] : "");
    }
}
