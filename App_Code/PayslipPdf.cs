using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;

/// <summary>
/// Payslip PDF built directly in code (iTextSharp) - no Crystal Report / .rpt / .ttx needed.
/// One A4 page per employee. Only earnings / deductions that are not zero are printed,
/// so the table is always compact and the columns line up.
/// Put this file in App_Code (or anywhere that is compiled with the site).
/// </summary>
public static class PayslipPdf
{
    // ------------------------------------------------------------------
    //  Earnings / deductions printed on the payslip.
    //  { caption on the payslip,  SalaryDetails column  }
    //  "A|B" = use column A, or B if A does not exist in the table.
    //  Add / rename / remove a line here and it flows through query + layout.
    // ------------------------------------------------------------------
    public static readonly string[][] Earnings = new string[][] {
        new[]{"Basic",                    "BasicAndDANew"},
        new[]{"HRA",                      "BasicHRA"},
        new[]{"CA",                       "Conveyance|ConvAllow"},
        new[]{"Special Allowance",        "Basic_Spl_Allowance"},
        new[]{"BAM",                      "WashingAllow"},
        new[]{"Super Annuation",          "BasicRAI"},
        new[]{"Arrear",                   "Arrear"},
        new[]{"Omitted Wages / Refund",   "#OMIT"},                 // Omitted_Wages + Refund
        new[]{"Performance Incentive",    "Perform_Inc"},
        new[]{"Attn. Incentive",          "Work_Attn_Inc"},
        new[]{"SPG Allowance",            "SPG_Allowance"},
        new[]{"Weaving Allowance",        "Weaving_Allowance"},
        new[]{"Shift Allowance",          "Shift_Allowance"},
        new[]{"Over Time Wages",          "OTHoursAmtNew"},
        new[]{"House Rent Allowance",     "Staff_Outside_HRA"},
        new[]{"Motivational Incentive",   "Motivational_Incentive"},
    };

    public static readonly string[][] Deductions = new string[][] {
        new[]{"PF Deduction",             "ProvidentFund"},
        new[]{"ESI",                      "ESI"},
        new[]{"VPF",                      "EMP_VPF"},
        new[]{"LIC",                      "LIC_Ded"},
        new[]{"HRD",                      "Deduction1"},
        new[]{"Income Tax",               "Income_Tax"},
        new[]{"P.Tax",                    "IncomeTax"},
        new[]{"Gas / Fire Wood",          "Gas_Fire_Wood"},
        new[]{"Canteen Deduction",        "Canteen_Auto"},
        new[]{"Mess Deduction",           "Messdeduction"},
        new[]{"Guest House",              "Hosteldeduction"},
        new[]{"CL Food Deduction 1",      "Deduction3"},
        new[]{"CL Food Deduction 2",      "Deduction4"},
        new[]{"CL Food Deduction 3",      "CL_Food_Ded_3"},
        new[]{"CL Food Deduction 4",      "CL_Food_Ded_4"},
        new[]{"Tea at Pay Time",          "Deduction2"},
        new[]{"Agent Advance",            "Agent_Advance"},
        new[]{"Donation",                 "Deduction5"},
        new[]{"Medical Claim",            "MedicalReimburse"},
        new[]{"Medical Treatment",        "Medical_Treatment"},
        new[]{"Mask / Shoe",              "Stamp"},
        new[]{"Staff Club",               "DedOthers1"},
        new[]{"Women Worker Club",        "Women_Worker_Club"},
        new[]{"Marriage Deduction",       "Marriage_Deduction"},
        new[]{"Fine",                     "Unioncg"},
        new[]{"Vehicle Recovery",         "DedOthers2"},
        new[]{"Transport Advance",        "M_Ded1"},
        new[]{"Aadhar Card / Photo",      "M_Ded2"},
        new[]{"Advance",                  "Monthly_Advance"},
        new[]{"Loan",                     "Advance"},
        new[]{"Health Insurance",         "M_Ded3"},
        new[]{"Ayah Deduction",           "Ayah_Deduction"},
        new[]{"DRF",                      "DRF"},
        new[]{"Uniform",                  "Uniform"},
        new[]{"Electricity",              "Electricity"},
        new[]{"LWF",                      "LWF"},
        new[]{"Cloth Sales",              "Cloth_Sales"},
        new[]{"Amenities",                "Amenties"},
        new[]{"Other Deduction",          "Other_Deduction"},
        new[]{"Temple Deduction",         "Temple_Deduction"},
        new[]{"Educational Deduction",    "Educational_Deduction"},
        new[]{"Petti Shop Deduction",     "Petti_Shop_Deduction"},
        new[]{"Snacks Deduction",         "Snacks_Deduction"},
        new[]{"Staff Welfare Fund",       "Staff_Welfare_Fund"},
        new[]{"Excess LOP Deduction",     "Excess_LOP_Deduction"},
        new[]{"Notice Pay Recovery",      "Notice_Pay_Recorvery"},
    };

    // ------------------------------------------------------------------
    //  SQL helper: returns ",Cast(...) as [E_0],Cast(...) as [D_0] ..."
    //  to append to the select list.  'have' = column names of SalaryDetails
    //  (pass null to assume every column exists).
    // ------------------------------------------------------------------
    public static string SelectColumns(ICollection<string> have)
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        for (int i = 0; i < Earnings.Length; i++) AppendCol(sb, "E_" + i, Earnings[i][1], have);
        for (int i = 0; i < Deductions.Length; i++) AppendCol(sb, "D_" + i, Deductions[i][1], have);
        return sb.ToString();
    }

    static void AppendCol(System.Text.StringBuilder sb, string alias, string spec, ICollection<string> have)
    {
        string expr = null;
        if (spec == "#OMIT")
        {
            List<string> p = new List<string>();
            if (Has(have, "Omitted_Wages")) p.Add("IsNull(Cast(SalDet.Omitted_Wages as decimal(18,2)),0)");
            if (Has(have, "Refund")) p.Add("IsNull(Cast(SalDet.Refund as decimal(18,2)),0)");
            if (p.Count > 0) expr = string.Join("+", p.ToArray());
        }
        else
        {
            foreach (string c in spec.Split('|'))
            {
                if (Has(have, c)) { expr = "IsNull(Cast(SalDet." + c + " as decimal(18,2)),0)"; break; }
            }
        }
        if (expr == null) return;            // column not in this database -> simply not printed
        sb.Append(",Cast(" + expr + " as decimal(18,2)) as [" + alias + "]");
    }

    static bool Has(ICollection<string> have, string col)
    {
        if (have == null || have.Count == 0) return true;
        foreach (string h in have) if (string.Equals(h, col, StringComparison.OrdinalIgnoreCase)) return true;
        return false;
    }

    // ------------------------------------------------------------------
    //  PDF
    // ------------------------------------------------------------------
    static readonly GrayColor Black = new GrayColor(0);
    static readonly GrayColor Grey = new GrayColor(190);

    static iTextSharp.text.Font MkFont(float size, bool bold)
    {
        return FontFactory.GetFont(FontFactory.HELVETICA, size, bold ? iTextSharp.text.Font.BOLD : iTextSharp.text.Font.NORMAL);
    }

    static string Txt(DataRow r, string col)
    {
        if (!r.Table.Columns.Contains(col) || r[col] == DBNull.Value) return "";
        string s = Convert.ToString(r[col], CultureInfo.InvariantCulture).Trim();
        if (s == "-Select-" || s.ToUpper() == "NULL") return "";
        return s;
    }

    static decimal Dec(DataRow r, string col)
    {
        if (!r.Table.Columns.Contains(col) || r[col] == DBNull.Value) return 0m;
        decimal d;
        return decimal.TryParse(Convert.ToString(r[col], CultureInfo.InvariantCulture), NumberStyles.Any, CultureInfo.InvariantCulture, out d) ? d : 0m;
    }

    static string Amt(decimal d) { return d.ToString("#,##0.00", CultureInfo.InvariantCulture); }

    static PdfPCell Cell(string text, iTextSharp.text.Font f, int align)
    {
        PdfPCell c = new PdfPCell(new Phrase(text, f));
        c.HorizontalAlignment = align;
        c.VerticalAlignment = Element.ALIGN_MIDDLE;
        c.Border = iTextSharp.text.Rectangle.NO_BORDER;
        c.PaddingLeft = 5; c.PaddingRight = 5; c.PaddingTop = 3; c.PaddingBottom = 4;
        return c;
    }

    static void Sides(PdfPCell c, float l, float r, float t, float b, GrayColor col)
    {
        c.Border = iTextSharp.text.Rectangle.NO_BORDER;
        if (l > 0) { c.Border |= iTextSharp.text.Rectangle.LEFT_BORDER; c.BorderWidthLeft = l; }
        if (r > 0) { c.Border |= iTextSharp.text.Rectangle.RIGHT_BORDER; c.BorderWidthRight = r; }
        if (t > 0) { c.Border |= iTextSharp.text.Rectangle.TOP_BORDER; c.BorderWidthTop = t; }
        if (b > 0) { c.Border |= iTextSharp.text.Rectangle.BOTTOM_BORDER; c.BorderWidthBottom = b; }
        c.BorderColor = col;
    }

    static iTextSharp.text.Image LoadLogo(string logoPath)
    {
        try
        {
            if (!string.IsNullOrEmpty(logoPath) && File.Exists(logoPath)) return iTextSharp.text.Image.GetInstance(logoPath);
        }
        catch { }
        try { return iTextSharp.text.Image.GetInstance(Convert.FromBase64String(PayslipLogo.Base64)); }
        catch { return null; }
    }

    /// <summary>One A4 page per row of dtPay. logoPath = physical path of logo file (optional).</summary>
    public static byte[] Build(DataTable dtPay, string logoPath)
    {
        using (MemoryStream ms = new MemoryStream())
        {
            Document doc = new Document(PageSize.A4, 30, 30, 30, 30);
            PdfWriter.GetInstance(doc, ms);
            doc.Open();
            iTextSharp.text.Image logo = LoadLogo(logoPath);

            bool first = true;
            foreach (DataRow r in dtPay.Rows)
            {
                if (!first) doc.NewPage();
                first = false;
                AddSlip(doc, r, logo);
            }
            doc.Close();
            return ms.ToArray();
        }
    }

    static void AddSlip(Document doc, DataRow r, iTextSharp.text.Image logo)
    {
        iTextSharp.text.Font fb = MkFont(9f, true), fn = MkFont(9f, false);

        // ---------- title : logo + company name + address ----------
        PdfPTable head = new PdfPTable(new float[] { 22f, 78f });
        head.WidthPercentage = 100;
        PdfPCell lc = new PdfPCell();
        lc.Border = iTextSharp.text.Rectangle.NO_BORDER;
        lc.VerticalAlignment = Element.ALIGN_MIDDLE;
        if (logo != null)
        {
            iTextSharp.text.Image li = iTextSharp.text.Image.GetInstance(logo);
            li.ScaleToFit(100f, 34f);
            lc.AddElement(li);
        }
        head.AddCell(lc);
        PdfPCell tc = new PdfPCell();
        tc.Border = iTextSharp.text.Rectangle.NO_BORDER;
        tc.VerticalAlignment = Element.ALIGN_MIDDLE;
        Paragraph p1 = new Paragraph(Txt(r, "LocName"), MkFont(12f, true)); p1.SpacingAfter = 3f;
        tc.AddElement(p1);
        tc.AddElement(new Paragraph(Txt(r, "LocAddress"), MkFont(10f, true)));
        head.AddCell(tc);
        head.SpacingAfter = 12f;
        doc.Add(head);

        // ---------- employee box : 4 blocks of label / value ----------
        string[][][] blocks = new string[][][] {
            new[]{ new[]{"Month","Month"}, new[]{"Emp Code","EmpCode"}, new[]{"PF No","PFNo"}, new[]{"Days present","DaysPresent#"} },
            new[]{ new[]{"Branch","Branch"}, new[]{"Employee Name","EmployeeName"}, new[]{"Department","Department"}, new[]{"ESIC No","ESICNo"}, new[]{"Days Paid","DaysPaid#"} },
            new[]{ new[]{"Division","Division"}, new[]{"Designation","Designation"}, new[]{"UAN No","UANNo"} },
            new[]{ new[]{"Basic Rate","BasicRate#,"}, new[]{"DOJ","DOJ"}, new[]{"Bank A/C No","BankAccNo"} },
        };
        PdfPTable box = new PdfPTable(new float[] { 54f, 70f, 70f, 120f, 50f, 64f, 50f, 70f });
        box.WidthPercentage = 100;
        int rows = 5;
        for (int row = 0; row < rows; row++)
        {
            for (int b = 0; b < 4; b++)
            {
                string label = "", val = "";
                if (row < blocks[b].Length)
                {
                    label = blocks[b][row][0];
                    string src = blocks[b][row][1];
                    if (src.EndsWith("#,")) val = Amt(Dec(r, src.Substring(0, src.Length - 2)));
                    else if (src.EndsWith("#")) val = Dec(r, src.Substring(0, src.Length - 1)).ToString("0.00", CultureInfo.InvariantCulture);
                    else if (src != "") val = Txt(r, src);
                }
                PdfPCell cl = Cell(label, fb, Element.ALIGN_LEFT);
                PdfPCell cv = Cell(val, fb, Element.ALIGN_LEFT);
                float top = row == 0 ? 1f : 0f, bot = row == rows - 1 ? 1f : 0f;
                Sides(cl, b == 0 ? 1f : 0.75f, 0f, top, bot, Black);          // vertical divider before every block
                Sides(cv, 0f, b == 3 ? 1f : 0f, top, bot, Black);
                if (row == 0) { cl.PaddingTop = 7; cv.PaddingTop = 7; }
                if (row == rows - 1) { cl.PaddingBottom = 8; cv.PaddingBottom = 8; }
                box.AddCell(cl); box.AddCell(cv);
            }
        }
        box.SpacingAfter = 16f;
        doc.Add(box);

        // ---------- earnings / deductions (non-zero rows only) ----------
        List<string[]> earn = new List<string[]>();
        List<string[]> ded = new List<string[]>();
        decimal sumE = 0m, sumD = 0m;
        for (int i = 0; i < Earnings.Length; i++)
        {
            decimal v = Dec(r, "E_" + i);
            if (v == 0m) continue;
            earn.Add(new[] { Earnings[i][0], Amt(v) }); sumE += v;
        }
        for (int i = 0; i < Deductions.Length; i++)
        {
            decimal v = Dec(r, "D_" + i);
            if (v == 0m) continue;
            ded.Add(new[] { Deductions[i][0], Amt(v) }); sumD += v;
        }
        decimal totE = Dec(r, "TotalEarnings"), totD = Dec(r, "TotalDeductions"), net = Dec(r, "NetPay");
        // anything that is in the totals but not in a listed column is shown, so the slip always adds up
        if (totE - sumE > 0.004m) earn.Add(new[] { "Other Earnings", Amt(totE - sumE) });
        if (totD - sumD > 0.004m) ded.Add(new[] { "Other Deductions", Amt(totD - sumD) });
        if (totE == 0m) totE = sumE;
        if (totD == 0m) totD = sumD;

        PdfPTable t = new PdfPTable(new float[] { 160f, 107f, 160f, 108f });
        t.WidthPercentage = 100;
        t.HeaderRows = 1;

        string[] heads = { "Earnings", "Amount", "Deduction & Recoveries", "Amount" };
        for (int c = 0; c < 4; c++)
        {
            PdfPCell h = Cell(heads[c], fb, (c == 1 || c == 3) ? Element.ALIGN_RIGHT : Element.ALIGN_LEFT);
            h.PaddingTop = 6; h.PaddingBottom = 7;
            Sides(h, 1f, c == 3 ? 1f : 0f, 1f, 1f, Black);
            t.AddCell(h);
        }

        int n = Math.Max(Math.Max(earn.Count, ded.Count), 1);
        for (int i = 0; i < n; i++)
        {
            string[] e = i < earn.Count ? earn[i] : new[] { "", "" };
            string[] d = i < ded.Count ? ded[i] : new[] { "", "" };
            string[] cells = { e[0], e[1], d[0], d[1] };
            for (int c = 0; c < 4; c++)
            {
                PdfPCell k = Cell(cells[c], fb, (c == 1 || c == 3) ? Element.ALIGN_RIGHT : Element.ALIGN_LEFT);
                k.PaddingTop = 5; k.PaddingBottom = 6;
                Sides(k, 1f, c == 3 ? 1f : 0f, 0f, 0.25f, Black);
                k.BorderColorBottom = Grey;                            // thin grey line between rows
                t.AddCell(k);
            }
        }

        // totals row
        string[] tot = { "Amount Total :", Amt(totE), "Amount Total :", Amt(totD) };
        for (int c = 0; c < 4; c++)
        {
            PdfPCell k = Cell(tot[c], fb, (c == 1 || c == 3) ? Element.ALIGN_RIGHT : Element.ALIGN_LEFT);
            k.PaddingTop = 6; k.PaddingBottom = 8;
            Sides(k, 1f, c == 3 ? 1f : 0f, 1f, 0f, Black);
            t.AddCell(k);
        }

        // net pay row : words on the left, amount on the right
        string words = Txt(r, "NetPayWords");
        PdfPCell nl = Cell("Net Pay :   " + words, fb, Element.ALIGN_LEFT);
        nl.Colspan = 2; nl.PaddingTop = 7; nl.PaddingBottom = 8;
        Sides(nl, 1f, 0f, 1f, 1f, Black);
        t.AddCell(nl);
        PdfPCell nr = Cell("Net Pay :", fb, Element.ALIGN_LEFT);
        nr.PaddingTop = 7; nr.PaddingBottom = 8;
        Sides(nr, 1f, 0f, 1f, 1f, Black);
        t.AddCell(nr);
        PdfPCell na = Cell(Amt(net), fb, Element.ALIGN_RIGHT);
        na.PaddingTop = 7; na.PaddingBottom = 8;
        Sides(na, 0f, 1f, 1f, 1f, Black);
        t.AddCell(na);

        t.SpacingAfter = 40f;
        doc.Add(t);

        // ---------- signatures ----------
        PdfPTable sg = new PdfPTable(new float[] { 34f, 32f, 34f });
        sg.WidthPercentage = 100;
        PdfPCell s1 = Cell("Employee Signature", MkFont(8.5f, false), Element.ALIGN_CENTER);
        Sides(s1, 0f, 0f, 0.5f, 0f, Black);
        PdfPCell s2 = Cell("", fn, Element.ALIGN_CENTER);
        PdfPCell s3 = Cell("Authorised Signatory", MkFont(8.5f, false), Element.ALIGN_CENTER);
        Sides(s3, 0f, 0f, 0.5f, 0f, Black);
        sg.AddCell(s1); sg.AddCell(s2); sg.AddCell(s3);
        doc.Add(sg);
    }
}