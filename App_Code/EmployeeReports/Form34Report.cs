using System.Data;
using System.Text;

/// <summary>Form No. 34 - declaration of the person to be paid in the event of death (Rule 93 C).</summary>
public class Form34Report : FormReportBase
{
    public Form34Report(ReportDbHelper db) : base(db, "Form34", "Form No. 34")
    {
        _config.DateRange = true;
        _config.Employee = true;
        _config.Dept = true;
    }

    public override DataTable GetData(ReportFilter filter)
    {
        DataTable t = TextTable("Emp Code", "Employee Name", "Nominee", "Relationship", "Address");
        foreach (DataRow e in GetEmployeeRows(filter, true).Rows)
        {
            DataTable n = GetNominees(filter, e);
            DataRow nom = n.Rows.Count > 0 ? n.Rows[0] : null;
            t.Rows.Add(S(e, "ExistingCode"), S(e, "FirstName"), S(nom, "Member_Name"), S(nom, "Relationship"), PermanentAddress(e));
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
            DataTable n = GetNominees(filter, e);
            DataRow nom = n.Rows.Count > 0 ? n.Rows[0] : null;
            if (nom == null) Warn("No nominee recorded for " + S(e, "ExistingCode") + "; nominee lines are blank.");
            string person = "<span class='fill'>" + H(S(nom, "Member_Name")) + "</span>";
            string relation = "<span class='fill'>" + H(S(nom, "Relationship")) + "</span>";

            sb.Append("<div class='page box'><h2 class='c'>").Append(H(company.Name)).Append("</h2>")
              .Append("<div class='c b big'>FORM NO . 34<br/><small>(Prescribed Under Rule 93 C)</small></div>")
              .Append("<p class='ind'>I hereby declare that in the event of my death before resuming work, the dues of my salary ")
              .Append("and other settlement from the company may please be paid to ").Append(person)
              .Append(" who is my ").Append(relation).Append(" and residing at the below address.</p>")
              .Append("<p>எனது இறப்பிற்கு பின்னால் கம்பெனியில் இருந்து எனக்கு சேர வேண்டிய சம்பளம் மற்றும் இதர படிகள் அனைத்தும் திரு/திருமதி ")
              .Append(person).Append(" எனது ").Append(relation)
              .Append(" அவர்களுக்கு வழங்குமாறு கேட்டுக்கொள்கிறேன். மேலும் தற்போது அவர்கள் கீழ்கண்ட விலாசத்தில் வசித்து வருகிறார்கள்.</p>")
              .Append("<p>Address / முகவரி<br/>").Append(H(PermanentAddress(e))).Append("</p>")
              .Append("<p>Thanking You<br/>நன்றி<br/>Your's Faithfully<br/>தங்கள் உண்மையுள்ள</p>")
              .Append("<p>Employee Signature :<br/>தொழிலாளர்கள் கையொப்பம் :</p>")
              .Append("<p class='b'>Witnesses :<br/>சாட்சி</p>");
            Witness(sb, 1, "SARASWATHI.N", "A-19, Premier Mills Staff Qtrs, Bagalur, Hosur Taluk, Krishnagiri Dist, Tamilnadu 635124");
            Witness(sb, 2, "GANAGAVALLI.M", "J-3, Premier Mills Forman Qtrs, Bagalur, Hosur Taluk, Krishnagiri Dist, Tamilnadu 635124");
            sb.Append("</div>");
        }
        return sb.ToString();
    }

    private static void Witness(StringBuilder sb, int no, string name, string address)
    {
        Field(sb, no + ")", "Name", Setting("Report_Witness" + no + "Name", name));
        Field(sb, "", "Address", Setting("Report_Witness" + no + "Address", address));
        Field(sb, "", "Signature", "");
    }
}
