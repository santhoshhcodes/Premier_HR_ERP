using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;

/// <summary>
/// Turns a form layout into a real PDF with headless Edge / Chrome, which shapes Tamil text correctly.
/// Set appSettings "Report_PdfBrowser" if the browser is installed somewhere unusual.
/// </summary>
public static class FormPdf
{
    private const string Css = @"
@page { size: A4 portrait; margin: 8mm; }
body { margin: 0; }
.pf { color: #000; background: #fff; font-family: ""Times New Roman"", ""Nirmala UI"", ""Latha"", serif; font-size: 13px; line-height: 1.4; }
.pf .page { width: 190mm; margin: 0 auto 16px; padding: 6mm; box-sizing: border-box; page-break-after: always; }
.pf .page:last-child { page-break-after: auto; }
.pf .box { border: 1px solid #000; }
.pf .wage { width: 281mm; padding: 2mm; }
.pf h2 { font-size: 18px; font-weight: bold; margin: 0 0 6px; }
.pf p { margin: 7px 0; }
.pf .c { text-align: center; } .pf .r { text-align: right; } .pf .l { text-align: left; }
.pf .b { font-weight: bold; } .pf .big { font-size: 16px; } .pf .ind { text-indent: 40px; }
.pf .small { font-size: 11px; margin-left: 28px; }
.pf .sec { margin: 10px 0 4px; }
.pf .fld { display: flex; margin: 5px 0; }
.pf .fld .no { width: 28px; } .pf .fld .lb { min-width: 190px; padding-right: 8px; }
.pf .fld .vl { flex: 1; border-bottom: 1px dotted #555; min-height: 18px; }
.pf .fill { display: inline-block; min-width: 140px; border-bottom: 1px solid #000; text-align: center; }
.pf .split { display: flex; justify-content: space-between; margin: 6px 0; }
.pf .sign { margin-top: 38px; }
.pf hr { border: 0; border-top: 1px solid #000; margin: 8px 0; }
.pf table { width: 100%; border-collapse: collapse; margin: 6px 0; }
.pf table.g th, .pf table.g td { border: 1px solid #000; padding: 3px 4px; text-align: center; vertical-align: top; }
.pf table.g td.l { text-align: left; }
.pf table.plain td { padding: 4px; vertical-align: top; }
.pf .wage table { font-size: 9px; } .pf .wage table.g th, .pf .wage table.g td { padding: 2px; }
.pf tr { page-break-inside: avoid; }
.pf .page { margin: 0 auto; }";

    public static byte[] Create(string bodyHtml, bool landscape)
    {
        string browser = FindBrowser();
        string folder = Path.Combine(Path.GetTempPath(), "hrpdf_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        try
        {
            string htmlPath = Path.Combine(folder, "report.html");
            string pdfPath = Path.Combine(folder, "report.pdf");
            string css = landscape ? Css.Replace("A4 portrait", "A4 landscape") : Css;
            File.WriteAllText(htmlPath,
                "<!DOCTYPE html><html><head><meta charset=\"utf-8\"><style>" + css +
                "</style></head><body><div class=\"pf\">" + bodyHtml + "</div></body></html>", Encoding.UTF8);

            ProcessStartInfo start = new ProcessStartInfo(browser,
                "--headless --disable-gpu --no-first-run --no-pdf-header-footer --print-to-pdf-no-header " +
                Setting("Report_PdfBrowserArgs") +
                " --user-data-dir=\"" + Path.Combine(folder, "profile") + "\"" +
                " --print-to-pdf=\"" + pdfPath + "\" \"" + new Uri(htmlPath).AbsoluteUri + "\"");
            start.UseShellExecute = false;
            start.CreateNoWindow = true;

            using (Process process = Process.Start(start))
            {
                if (!process.WaitForExit(90000))
                {
                    process.Kill();
                    throw new InvalidOperationException("PDF creation timed out. Try fewer employees.");
                }
            }

            // The browser can finish writing just after its launcher process exits.
            for (int i = 0; i < 50; i++)
            {
                if (File.Exists(pdfPath))
                {
                    try
                    {
                        byte[] bytes = File.ReadAllBytes(pdfPath);
                        if (bytes.Length > 0) return bytes;
                    }
                    catch (IOException) { }   // still being written
                }
                Thread.Sleep(200);
            }
            throw new InvalidOperationException("The browser did not produce a PDF. Check Report_PdfBrowser / Report_PdfBrowserArgs in web.config.");
        }
        finally
        {
            try { Directory.Delete(folder, true); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }

    private static string Setting(string key)
    {
        return System.Configuration.ConfigurationManager.AppSettings[key] ?? "";
    }

    private static string FindBrowser()
    {
        string configured = Setting("Report_PdfBrowser");
        if (configured.Length > 0 && File.Exists(configured)) return configured;

        string[] roots =
        {
            Environment.GetEnvironmentVariable("ProgramFiles(x86)"),
            Environment.GetEnvironmentVariable("ProgramW6432"),
            Environment.GetEnvironmentVariable("ProgramFiles")
        };
        string[] programs = { @"Microsoft\Edge\Application\msedge.exe", @"Google\Chrome\Application\chrome.exe" };
        foreach (string program in programs)
        {
            foreach (string root in roots)
            {
                if (string.IsNullOrEmpty(root)) continue;
                string path = Path.Combine(root, program);
                if (File.Exists(path)) return path;
            }
        }
        throw new InvalidOperationException("Microsoft Edge or Google Chrome was not found on the server.");
    }
}
