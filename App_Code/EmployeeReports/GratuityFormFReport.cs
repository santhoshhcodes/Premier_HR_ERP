using System;
using System.Data;
using System.Text;

/// <summary>Tamilnadu Payment of Gratuity Rules 1973 - Form 'F' nomination (two pages).</summary>
public class GratuityFormFReport : FormReportBase
{
    public GratuityFormFReport(ReportDbHelper db) : base(db, "GratuityFormF", "Gratuity Rules - Form F Nomination")
    {
        _config.DateRange = true;
        _config.Employee = true;
        _config.Dept = true;
    }

    public override DataTable GetData(ReportFilter filter)
    {
        DataTable t = TextTable("Emp Code", "Employee Name", "Nominee", "Relationship", "Nominee DOB", "Share %");
        foreach (DataRow e in GetEmployeeRows(filter, true).Rows)
        {
            DataTable noms = GetNominees(filter, e);
            if (noms.Rows.Count == 0) t.Rows.Add(S(e, "ExistingCode"), S(e, "FirstName"), "", "", "", "");
            foreach (DataRow n in noms.Rows)
            {
                t.Rows.Add(S(e, "ExistingCode"), S(e, "FirstName"), S(n, "Member_Name"), S(n, "Relationship"),
                    S(n, "Member_DOB"), S(n, "Member_Nominee_Per"));
            }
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
            DataTable noms = GetNominees(filter, e);
            if (noms.Rows.Count == 0) Warn("No nominee recorded for " + S(e, "ExistingCode") + "; nominee table is blank.");
            Nomination(sb, company, e, noms);
            Statement(sb, company, e);
        }
        return sb.ToString();
    }

    private void Nomination(StringBuilder sb, CompanyInfo company, DataRow e, DataTable noms)
    {
        sb.Append("<div class='page box'><div class='c b big'>THE TAMILNADU PAYMENT OF GRATUITY RULES - 1973<br/>FORM 'F'</div>")
          .Append("<div class='c'>See sub-rule (1) of Rule 6</div>")
          .Append("<p>To,<br/>").Append(H(company.Name)).Append("<br/>").Append(H(company.Address)).Append("</p>")
          .Append("<p>I, Shri/Shrimati/Kumari <span class='fill'>").Append(H(S(e, "FirstName")))
          .Append("</span><br/><span class='c' style='display:block'>(Name in full here)</span></p>")
          .Append("<p>whose particulars are given in the statement below, hereby nominate the person(s) mentioned below to receive ")
          .Append("the gratuity payable after my death as also the gratuity standing to my credit in the event of my death before ")
          .Append("that amount has become payable, or having become payable has not been paid and direct that the said amount of ")
          .Append("gratuity shall be paid in proportion indicated against the name(s) of the nominee(s).</p>")
          .Append("<p>2. I hereby certify that the person(s) mentioned is/are a member(s) of my family within the meaning of clause (h) ")
          .Append("of Section 2 of the Payment of Gratuity Act, 1972.</p>")
          .Append("<p>3. I hereby declare that I have no family within the meaning of clause (h) of Section 2 of the Act.</p>")
          .Append("<p>4. (a) My father/mother/parents is/are not dependent on me.<br/>")
          .Append("(b) My husband's father/mother/parents is/are not dependent on my husband.</p>")
          .Append("<p>5. I have excluded my husband from my family by a notice dated the ________ to the Controlling Authority ")
          .Append("in terms of the proviso to clause (h) of Section 2 of the said Act.</p>")
          .Append("<p>6. Nomination made herein invalidates my previous nomination.</p>")
          .Append("<div class='c b'>Nominee(s)</div><table class='g'><tr><th>Name in full with full<br/>address of nominee(s)</th>")
          .Append("<th>Relationship with the<br/>employee</th><th>Age of<br/>nominee</th><th>Proportion by which the<br/>gratuity will be shared</th></tr>")
          .Append("<tr><td>(1)</td><td>(2)</td><td>(3)</td><td>(4)</td></tr>");

        int rows = Math.Max(1, noms.Rows.Count);
        for (int i = 0; i < rows; i++)
        {
            DataRow n = i < noms.Rows.Count ? noms.Rows[i] : null;
            string age = First(S(n, "Member_DOB"), S(n, "Member_Age"));
            string share = S(n, "Member_Nominee_Per");
            sb.Append("<tr><td>").Append(H(S(n, "Member_Name")))
              .Append("</td><td>").Append(H(S(n, "Relationship")))
              .Append("</td><td>").Append(H(age))
              .Append("</td><td>").Append(H(share.Length > 0 ? share + " %" : "")).Append("</td></tr>");
        }
        sb.Append("</table></div>");
    }

    private void Statement(StringBuilder sb, CompanyInfo company, DataRow e)
    {
        string date = FormatDate(Date(e, "DOJ"));
        sb.Append("<div class='page box'><div class='c b'>Statement</div>");
        Field(sb, "1.", "Name of employee in full", S(e, "FirstName"));
        Field(sb, "2.", "Sex", S(e, "Gender"));
        Field(sb, "3.", "Religion", S(e, "Religion"));
        Field(sb, "4.", "Whether unmarried / married / widow / widower", S(e, "MaritalStatus"));
        Field(sb, "5.", "Department/Branch/Section where employed", S(e, "DeptName"));
        Field(sb, "6.", "Post held with Ticket No. or Serial No., if any", Join("  /  ", S(e, "Designation"), S(e, "ExistingCode")));
        Field(sb, "7.", "Date of appointment", date);
        Field(sb, "8.", "Permanent address", PermanentAddress(e));

        sb.Append("<div class='split sign'><span>Place : ").Append(H(Setting("Report_Place", "Bagalur"))).Append("<br/>Date : ")
          .Append(H(date)).Append("</span><span>Signature / Thumb - impression of the<br/>Employee</span></div><hr/>")
          .Append("<div class='c b'>Declaration by witnesses</div><p>Nomination signed/thumb-impressed before me.</p>")
          .Append("<div class='split'><span>Name in full and full address of witnesses.</span><span>Signature of Witnesses.</span></div>");
        Field(sb, "1.", Setting("Report_Witness1Name", "SARASWATHI.N"), "");
        sb.Append("<div class='small'>").Append(H(Setting("Report_Witness1Address",
            "A-19, Premier Mills Staff Qtrs, Bagalur, Hosur Taluk, Krishnagiri Dist, Tamilnadu 635124"))).Append("</div>");
        Field(sb, "2.", Setting("Report_Witness2Name", "GANAGAVALLI.M"), "");
        sb.Append("<div class='small'>").Append(H(Setting("Report_Witness2Address",
            "J-3, Premier Mills Forman Qtrs, Bagalur, Hosur Taluk, Krishnagiri Dist, Tamilnadu 635124"))).Append("</div><hr/>")
          .Append("<div class='c b'>CERTIFICATE BY THE EMPLOYER</div>")
          .Append("<p>Certified that the particulars of the above nomination have been verified and recorded in this establishment.</p>")
          .Append("<div class='split'><span>Employer's reference No., if any</span><span>").Append(H(company.Name)).Append("<br/>")
          .Append(H(company.Address)).Append("</span></div>")
          .Append("<div class='split sign'><span>Date : ").Append(H(date))
          .Append("</span><span>Signature of the employer /<br/>Officer Authorised designation</span>")
          .Append("<span>Name and address of the Establishment<br/>Or rubber stamp there of</span></div><hr/>")
          .Append("<div class='c b'><u>ACKNOWLEDGEMENT BY THE EMPLOYEE</u></div>")
          .Append("<p>Received the duplicate copy of nomination in Form \"F\" filled by me and duly certified by the employer.</p>")
          .Append("<div class='split sign'><span>Date : ").Append(H(date)).Append("</span><span>Signature of the Employee</span></div>")
          .Append("<div>Note :- Strike out the words / paragraphs not applicable.</div></div>");
    }
}
