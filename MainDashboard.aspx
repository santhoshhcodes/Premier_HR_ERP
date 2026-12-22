<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="MainDashboard.aspx.cs" Inherits="MainDashboard" %>

<%@ Register Assembly="System.Web.DataVisualization, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.UI.DataVisualization.Charting" TagPrefix="asp" %>
<%@ Import Namespace="System.Web.UI.DataVisualization.Charting" %>

<%-- Visual-only hook: restyles the charts (colors, fonts, grid) just before they render.
     It runs after your code-behind, so it never changes data or logic. --%>
<script runat="server">
    protected void DashStyleChart(object sender, EventArgs e)
    {
        System.Web.UI.DataVisualization.Charting.Chart ch = (System.Web.UI.DataVisualization.Charting.Chart)sender;

        System.Drawing.Color top = System.Drawing.ColorTranslator.FromHtml("#818CF8");
        System.Drawing.Color bottom = System.Drawing.ColorTranslator.FromHtml("#4F46E5");
        if (ch.ID == "Employee_Strength_DeptWise")
        {
            top = System.Drawing.ColorTranslator.FromHtml("#38BDF8");
            bottom = System.Drawing.ColorTranslator.FromHtml("#0284C7");
        }
        else if (ch.ID == "Current_Year_Emp_Join")
        {
            top = System.Drawing.ColorTranslator.FromHtml("#34D399");
            bottom = System.Drawing.ColorTranslator.FromHtml("#059669");
        }
        else if (ch.ID == "Current_Year_Emp_Left")
        {
            top = System.Drawing.ColorTranslator.FromHtml("#FB7185");
            bottom = System.Drawing.ColorTranslator.FromHtml("#E11D48");
        }

        System.Drawing.Color ink = System.Drawing.ColorTranslator.FromHtml("#334155");
        System.Drawing.Color strong = System.Drawing.ColorTranslator.FromHtml("#0F172A");
        System.Drawing.Color gridColor = System.Drawing.ColorTranslator.FromHtml("#E8ECF3");

        ch.BackColor = System.Drawing.Color.White;
        ch.BorderlineWidth = 0;
        ch.AntiAliasing = AntiAliasingStyles.All;
        ch.TextAntiAliasingQuality = TextAntiAliasingQuality.High;

        foreach (Series s in ch.Series)
        {
            s.Color = top;
            s.BackSecondaryColor = bottom;
            s.BackGradientStyle = GradientStyle.TopBottom;
            s.BorderWidth = 0;
            s.BorderColor = System.Drawing.Color.Transparent;
            s.Font = new System.Drawing.Font("Segoe UI", 10.5f, System.Drawing.FontStyle.Bold);
            s.LabelForeColor = strong;
            s["PointWidth"] = "0.55";
            foreach (DataPoint p in s.Points)
            {
                p.Color = top;
                p.BackSecondaryColor = bottom;
                p.BackGradientStyle = GradientStyle.TopBottom;
                p.BorderWidth = 0;
                p.BorderColor = System.Drawing.Color.Transparent;
            }
        }

        foreach (ChartArea ca in ch.ChartAreas)
        {
            ca.BackColor = System.Drawing.Color.Transparent;
            ca.BorderColor = System.Drawing.Color.Transparent;

            ca.AxisX.Interval = 1;
            ca.AxisX.IsLabelAutoFit = false;
            ca.AxisX.LineColor = gridColor;
            ca.AxisX.MajorGrid.Enabled = false;
            ca.AxisX.MajorTickMark.Enabled = false;
            ca.AxisX.LabelStyle.Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
            ca.AxisX.LabelStyle.ForeColor = ink;
            ca.AxisX.LabelStyle.Angle = -30;
            ca.AxisX.LabelStyle.Interval = 1;

            ca.AxisY.LineColor = System.Drawing.Color.Transparent;
            ca.AxisY.MajorGrid.LineColor = gridColor;
            ca.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
            ca.AxisY.MajorTickMark.Enabled = false;
            ca.AxisY.LabelStyle.Font = new System.Drawing.Font("Segoe UI", 9.5f);
            ca.AxisY.LabelStyle.ForeColor = ink;
        }

        foreach (Legend lg in ch.Legends)
        {
            lg.Enabled = false;
        }
    }
</script>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="https://fonts.googleapis.com/css2?family=Poppins:wght@400;500;600;700;800&display=swap" rel="stylesheet" />
    <style type="text/css">
        /* =====================================================================
           PREMIER DASHBOARD  -  visual layer only (scoped to .dash-page)
           ===================================================================== */
        .dash-page {
            --ink: #0f172a;
            --text: #1e293b;
            --muted: #64748b;
            --line: #e8ecf3;
            --card: #ffffff;
            --radius: 18px;
            --shadow-sm: 0 1px 2px rgba(15,23,42,.04), 0 1px 3px rgba(15,23,42,.06);
            --shadow-md: 0 4px 6px -1px rgba(15,23,42,.05), 0 12px 24px -6px rgba(15,23,42,.10);
            --shadow-lg: 0 20px 40px -12px rgba(15,23,42,.18);
            background:
                radial-gradient(900px 400px at 100% 0%, rgba(99,102,241,.07), transparent 60%),
                radial-gradient(700px 400px at 0% 100%, rgba(14,165,233,.06), transparent 60%),
                #eef2f9 !important;
            font-family: "Poppins", "Segoe UI", -apple-system, Roboto, Arial, sans-serif;
            color: var(--text);
            -webkit-font-smoothing: antialiased;
        }
        .dash-page *, .dash-page *::before, .dash-page *::after { box-sizing: border-box; }
        .dash-page section.content { padding: 22px; }
        .dash-page .box.box-primary { border: 0; background: transparent; box-shadow: none; margin: 0; }
        .dash-page .box-header::before, .dash-page .box-header::after { display: none !important; content: none !important; }

        /* ---------------------------------------------------------------
           HERO BANNER
        --------------------------------------------------------------- */
        .dash-page .box-header.with-border {
            position: relative;
            display: flex !important;
            align-items: flex-start;
            justify-content: space-between;
            flex-wrap: wrap;
            gap: 18px;
            padding: 30px 34px 86px !important;
            border: 0 !important;
            border-radius: 22px;
            color: #fff;
            overflow: hidden;
            background:
                radial-gradient(420px 260px at 92% -10%, rgba(255,255,255,.18), transparent 70%),
                radial-gradient(360px 240px at 60% 130%, rgba(56,189,248,.35), transparent 70%),
                linear-gradient(120deg, #0b1f44 0%, #17356e 42%, #4338ca 100%);
            box-shadow: var(--shadow-lg);
        }
        .dash-page .box-header .box-title {
            margin: 0;
            display: flex;
            align-items: center;
            gap: 16px;
            color: #fff;
        }
        .dash-page .box-header .box-title i {
            display: inline-flex; align-items: center; justify-content: center;
            width: 54px; height: 54px;
            border-radius: 16px;
            font-size: 24px;
            color: #fff !important;
            background: rgba(255,255,255,.14);
            border: 1px solid rgba(255,255,255,.28);
            box-shadow: inset 0 1px 0 rgba(255,255,255,.25);
            backdrop-filter: blur(6px);
        }
        .dash-page .hero-text { display: flex; flex-direction: column; gap: 4px; }
        .dash-page .hero-title { font-size: 28px; font-weight: 800; letter-spacing: -.4px; line-height: 1.1; color: #fff; }
        .dash-page .hero-sub { font-size: 13px; font-weight: 500; color: rgba(255,255,255,.72); letter-spacing: .1px; }

        .dash-page .box-header .box-tools {
            position: static !important; float: none !important;
            margin: 0 !important; right: auto !important;
            display: flex; align-items: center; gap: 12px; flex-wrap: wrap;
        }
        .dash-page .hero-date {
            display: inline-flex; align-items: center; gap: 8px;
            height: 42px; padding: 0 16px;
            border-radius: 12px;
            font-size: 13px; font-weight: 600; color: #fff;
            background: rgba(255,255,255,.12);
            border: 1px solid rgba(255,255,255,.22);
            white-space: nowrap;
        }
        .dash-page .has-feedback { position: relative; margin: 0; }
        .dash-page #mainSearch {
            width: 290px; height: 42px;
            padding: 0 44px 0 18px;
            border-radius: 12px;
            font-size: 13px; color: #fff;
            background: rgba(255,255,255,.12);
            border: 1px solid rgba(255,255,255,.22);
            box-shadow: none;
            transition: all .2s ease;
        }
        .dash-page #mainSearch::placeholder { color: rgba(255,255,255,.65); }
        .dash-page #mainSearch:focus {
            outline: none; color: var(--ink);
            background: #fff; border-color: #fff;
            box-shadow: 0 0 0 4px rgba(255,255,255,.22);
        }
        .dash-page .has-feedback .form-control-feedback {
            width: 42px; height: 42px; line-height: 42px;
            color: rgba(255,255,255,.8);
        }

        /* ---------------------------------------------------------------
           KPI CARDS (overlap the banner)
        --------------------------------------------------------------- */
        .dash-page #main-wrapper.container { width: 100%; max-width: 100%; padding: 0; margin: 0; }
        .dash-page .kpi-row {
            position: relative; z-index: 3;
            display: grid;
            grid-template-columns: repeat(3, minmax(0, 1fr));
            gap: 20px;
            margin: -52px 24px 24px;
        }
        .dash-page .kpi-card {
            --a1: #6366f1; --a2: #4338ca; --soft: #eef2ff;
            position: relative;
            display: flex; align-items: center; gap: 18px;
            padding: 22px 24px;
            background: var(--card);
            border: 1px solid rgba(232,236,243,.9);
            border-radius: var(--radius);
            box-shadow: var(--shadow-md);
            overflow: hidden;
            transition: transform .25s ease, box-shadow .25s ease;
        }
        .dash-page .kpi-card::after {
            content: ""; position: absolute; right: -40px; top: -40px;
            width: 150px; height: 150px; border-radius: 50%;
            background: var(--soft); opacity: .9;
            pointer-events: none;
        }
        .dash-page .kpi-card:hover { transform: translateY(-4px); box-shadow: var(--shadow-lg); }
        .dash-page .kpi-card.kpi-staff  { --a1: #10b981; --a2: #047857; --soft: #ecfdf5; }
        .dash-page .kpi-card.kpi-worker { --a1: #f59e0b; --a2: #d97706; --soft: #fffbeb; }
        .dash-page .kpi-icon {
            position: relative; z-index: 1;
            flex: 0 0 auto;
            display: inline-flex; align-items: center; justify-content: center;
            width: 62px; height: 62px;
            border-radius: 18px;
            font-size: 26px; color: #fff;
            background: linear-gradient(135deg, var(--a1), var(--a2));
            box-shadow: 0 10px 20px -6px var(--a1);
        }
        .dash-page .kpi-body { position: relative; z-index: 1; min-width: 0; display: flex; flex-direction: column; gap: 4px; }
        .dash-page .kpi-text {
            display: block !important; width: 100%;
            margin: 0; padding: 0; border: 0 !important; background: none;
            font-size: 18px; font-weight: 800; color: var(--ink);
            font-style: normal !important; line-height: 1.1;
        }
        .dash-page .kpi-text:empty::before { content: "\2014"; font-size: 32px; color: #cbd5e1; }
        .dash-page .kpi-label {
            display: block !important; width: 100%;
            font-size: 11.5px; font-weight: 600; letter-spacing: .6px;
            text-transform: uppercase; color: var(--muted); line-height: 1.3;
        }
        .dash-page .kpi-num {
            display: block !important; width: 100%; margin-top: 6px;
            font-size: 34px; font-weight: 700; letter-spacing: -.5px; line-height: 1.1;
            color: var(--ink); font-variant-numeric: tabular-nums;
        }
        .dash-page .kpi-asof { font-size: 12px; font-weight: 500; color: #94a3b8; min-height: 16px; }

        /* ---------------------------------------------------------------
           CHART CARDS
        --------------------------------------------------------------- */
        .dash-page .chart-grid {
            display: grid;
            grid-template-columns: repeat(2, minmax(0, 1fr));
            gap: 22px;
            padding: 0 24px 8px;
        }
        .dash-page .dcard {
            --a1: #6366f1; --a2: #4338ca;
            display: flex; flex-direction: column;
            min-width: 0;
            background: var(--card);
            border: 1px solid var(--line);
            border-radius: var(--radius);
            box-shadow: var(--shadow-sm);
            overflow: hidden;
            transition: box-shadow .25s ease, transform .25s ease;
        }
        .dash-page .dcard:hover { box-shadow: var(--shadow-md); transform: translateY(-2px); }
        .dash-page .dcard.c-wages { --a1: #38bdf8; --a2: #0284c7; }
        .dash-page .dcard.c-join  { --a1: #34d399; --a2: #059669; }
        .dash-page .dcard.c-left  { --a1: #fb7185; --a2: #e11d48; }

        .dash-page .dcard-head {
            display: flex; align-items: center; justify-content: space-between;
            flex-wrap: wrap; gap: 14px;
            padding: 18px 22px;
            border-bottom: 1px solid var(--line);
            background: linear-gradient(180deg, #fff, #fbfcfe);
        }
        .dash-page .dcard-titlebox { display: flex; align-items: center; gap: 12px; min-width: 0; }
        .dash-page .dcard-dot {
            flex: 0 0 auto;
            width: 12px; height: 34px; border-radius: 6px;
            background: linear-gradient(180deg, var(--a1), var(--a2));
        }
        .dash-page .dcard-title {
            margin: 0; padding: 0;
            font-size: 16px; font-weight: 700; letter-spacing: -.1px; color: var(--ink);
            line-height: 1.2;
        }
        .dash-page .dcard-sub { display: block; margin-top: 3px; font-size: 12px; font-weight: 500; color: var(--muted); }

        /* filters in header */
        .dash-page .dfilters { display: flex; align-items: center; gap: 8px; flex-wrap: wrap; }
        .dash-page .df-date  { width: 138px; }
        .dash-page .df-year  { width: 118px; }
        .dash-page .df-month { width: 144px; }
        .dash-page .dfilters .form-control,
        .dash-page .dfilters .select2-container--default .select2-selection--single {
            width: 100%;
            height: 38px !important;
            padding: 0 12px;
            font-size: 13px; font-weight: 500; color: var(--ink);
            background: #f8fafc;
            border: 1px solid #e2e8f0;
            border-radius: 10px;
            box-shadow: none;
            transition: border-color .2s, box-shadow .2s, background .2s;
        }
        .dash-page .dfilters .form-control:hover { background: #fff; }
        .dash-page .dfilters .form-control:focus,
        .dash-page .dfilters .select2-container--default.select2-container--focus .select2-selection--single,
        .dash-page .dfilters .select2-container--default.select2-container--open .select2-selection--single {
            background: #fff; outline: none;
            border-color: var(--a1);
            box-shadow: 0 0 0 4px rgba(99,102,241,.14);
        }
        .dash-page .dfilters .select2-container { width: 100% !important; display: block; }
        .dash-page .dfilters .select2-container--default .select2-selection--single .select2-selection__rendered {
            line-height: 36px; padding-left: 12px; padding-right: 26px; color: var(--ink);
        }
        .dash-page .dfilters .select2-container--default .select2-selection--single .select2-selection__arrow { height: 36px; right: 5px; }
        .dash-page .dfilters .select2-container--default .select2-selection--single { padding: 0 !important; }
        .dash-page .dfilters .select2-container--default .select2-selection--single .select2-selection__rendered {
            padding-left: 14px !important; padding-right: 30px !important;
            overflow: visible !important; text-overflow: clip !important; white-space: nowrap;
        }

        .dash-page .btn.btn-success {
            height: 38px; padding: 0 20px;
            border: 0; border-radius: 10px;
            font-size: 13px; font-weight: 700; letter-spacing: .3px; color: #fff;
            background: linear-gradient(135deg, var(--a1), var(--a2));
            box-shadow: 0 6px 14px -4px var(--a2);
            transition: transform .15s ease, box-shadow .2s ease, filter .2s ease;
        }
        .dash-page .btn.btn-success:hover { transform: translateY(-1px); filter: brightness(1.06); box-shadow: 0 10px 18px -4px var(--a2); }
        .dash-page .btn.btn-success:active { transform: translateY(0); }

        .dash-page .kpi-msg {
            display: block; margin: 14px 22px 0; padding: 10px 14px;
            border: 1px solid #fecaca !important; border-radius: 10px;
            background: #fef2f2; color: #b91c1c !important;
            font-size: 13px !important; font-weight: 600; font-style: normal !important;
            height: auto !important;
        }

        .dash-page .dcard-body {
            flex: 1; display: flex; align-items: center; justify-content: center;
            padding: 18px 16px 20px;
            min-height: 380px;
        }
        .dash-page .dcard-body > div { width: 100%; text-align: center; }
        .dash-page .dcard-body img { max-width: 100%; height: auto !important; }

        .dash-page .box-body.no-padding { padding: 0; }
        .dash-page .box-footer.no-padding { padding: 0; background: transparent; border: 0; }

        /* entrance animation */
        @keyframes dashRise { from { opacity: 0; transform: translateY(14px); } to { opacity: 1; transform: none; } }
        .dash-page .kpi-card, .dash-page .dcard { animation: dashRise .55s cubic-bezier(.2,.7,.2,1) both; }
        .dash-page .kpi-card:nth-child(2) { animation-delay: .06s; }
        .dash-page .kpi-card:nth-child(3) { animation-delay: .12s; }
        .dash-page .dcard:nth-child(2) { animation-delay: .08s; }
        .dash-page .dcard:nth-child(3) { animation-delay: .14s; }
        .dash-page .dcard:nth-child(4) { animation-delay: .20s; }
        @media (prefers-reduced-motion: reduce) { .dash-page .kpi-card, .dash-page .dcard { animation: none; } }

        /* ---------------------------------------------------------------
           RESPONSIVE
        --------------------------------------------------------------- */
        @media (max-width: 1199px) {
            .dash-page .chart-grid { grid-template-columns: minmax(0, 1fr); }
        }
        @media (max-width: 899px) {
            .dash-page .kpi-row { grid-template-columns: minmax(0, 1fr); margin-left: 14px; margin-right: 14px; }
            .dash-page .chart-grid { padding: 0 14px 8px; }
            .dash-page section.content { padding: 14px; }
            .dash-page .box-header.with-border { padding: 24px 20px 80px !important; }
            .dash-page #mainSearch { width: 100%; }
            .dash-page .box-header .box-tools { width: 100%; }
            .dash-page .has-feedback { flex: 1; }
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <!-- Content Wrapper. Contains page content -->
    <div class="content-wrapper dash-page">
        <!-- Main content -->
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">

                        <!-- ============ Hero banner ============ -->
                        <div class="box-header with-border">
                            <h3 class="box-title">
                                <i class="fa fa-dashboard text-primary"></i>
                                <span class="hero-text">
                                    <span class="hero-title">Dashboard</span>
                                    <span class="hero-sub">Workforce overview &middot; attendance, wages &amp; movement</span>
                                </span>
                            </h3>
                            <div class="box-tools pull-right">
                                <span class="hero-date" id="heroDate"><i class="fa fa-calendar-o"></i><span id="heroDateText"></span></span>
                                <div class="has-feedback">
                                    <input type="text" id="mainSearch" class="form-control input-sm" placeholder="Search...">
                                    <span class="glyphicon glyphicon-search form-control-feedback"></span>
                                </div>
                            </div>
                        </div>

                        <div id="main-wrapper" class="container">

                            <!-- ============ KPI cards ============ -->
                            <div class="kpi-row">
                                <div class="kpi-card">
                                    <div class="kpi-icon"><i class="fa fa-users"></i></div>
                                    <div class="kpi-body">
                                        <asp:Label ID="lblOnRollStren" runat="server" AutoComplete="off" BorderStyle="None" class="kpi-text" />
                                        <span class="kpi-asof js-asof"></span>
                                    </div>
                                </div>
                                <div class="kpi-card kpi-staff">
                                    <div class="kpi-icon"><i class="fa fa-briefcase"></i></div>
                                    <div class="kpi-body">
                                        <asp:Label ID="lblOnRollStaff" runat="server" AutoComplete="off" BorderStyle="None" class="kpi-text" />
                                        <span class="kpi-asof js-asof"></span>
                                    </div>
                                </div>
                                <div class="kpi-card kpi-worker">
                                    <div class="kpi-icon"><i class="fa fa-industry"></i></div>
                                    <div class="kpi-body">
                                        <asp:Label ID="lblOnRollWorker" runat="server" AutoComplete="off" BorderStyle="None" class="kpi-text" />
                                        <span class="kpi-asof js-asof"></span>
                                    </div>
                                </div>
                            </div>

                            <!-- ============ Charts ============ -->
                            <div class="chart-grid">

                                <!-- Shift wise strength -->
                                <div class="dcard c-shift">
                                    <div class="dcard-head">
                                        <div class="dcard-titlebox">
                                            <span class="dcard-dot"></span>
                                            <div>
                                                <h4 class="dcard-title">Employee Shift Wise Strength</h4>
                                                <span class="dcard-sub">Headcount by shift for the selected date</span>
                                            </div>
                                        </div>
                                        <div class="dfilters">
                                            <div class="df-date">
                                                <asp:TextBox ID="txtShiftDate" runat="server" AutoComplete="off"
                                                    class="form-control datepicker js-shift-date">
                                                </asp:TextBox>
                                            </div>
                                            <asp:Button ID="btnShiftWist" class="btn btn-success" runat="server"
                                                Text="View" OnClick="btnShiftWist_Click" />
                                        </div>
                                    </div>
                                    <div class="dcard-body">
                                        <div>
                                            <asp:Chart ID="Employee_Attendance_ShiftWise" runat="server" Compression="100"
                                                EnableViewState="True" Width="660px" Height="340px" OnPreRender="DashStyleChart">
                                                <Series>
                                                    <asp:Series Name="sreShiftWise" ChartArea="crtShiftWise" ChartType="Column"
                                                        Label="#VALY" IsXValueIndexed="True">
                                                    </asp:Series>
                                                </Series>
                                                <ChartAreas>
                                                    <asp:ChartArea Name="crtShiftWise"></asp:ChartArea>
                                                </ChartAreas>
                                            </asp:Chart>
                                        </div>
                                    </div>
                                </div>

                                <!-- Wages wise strength -->
                                <div class="dcard c-wages">
                                    <div class="dcard-head">
                                        <div class="dcard-titlebox">
                                            <span class="dcard-dot"></span>
                                            <div>
                                                <h4 class="dcard-title">Employee Wages Wise Strength</h4>
                                                <span class="dcard-sub">Headcount by wage category</span>
                                            </div>
                                        </div>
                                        <div class="dfilters">
                                            <div class="df-year">
                                                <asp:DropDownList ID="ddlYear" runat="server" class="form-control select2">
                                                </asp:DropDownList>
                                            </div>
                                            <div class="df-month">
                                                <asp:DropDownList ID="ddlMonth" runat="server" class="form-control select2">
                                                </asp:DropDownList>
                                            </div>
                                            <asp:Button ID="btnempChart" class="btn btn-success" runat="server"
                                                Text="View" OnClick="btnempChart_Click" />
                                        </div>
                                    </div>
                                    <asp:Label ID="Label1" Visible="false" runat="server" AutoComplete="off" BorderStyle="None" class="kpi-msg">
                                    </asp:Label>
                                    <div class="dcard-body">
                                        <div>
                                            <asp:Chart ID="Employee_Strength_DeptWise" runat="server" Compression="100"
                                                EnableViewState="True" Width="660px" Height="340px" OnPreRender="DashStyleChart">
                                                <Series>
                                                    <asp:Series Name="srDeptWise" ChartArea="crtDeptWise" ChartType="Column" Label="#VALY"
                                                        IsXValueIndexed="True">
                                                    </asp:Series>
                                                </Series>
                                                <ChartAreas>
                                                    <asp:ChartArea Name="crtDeptWise"></asp:ChartArea>
                                                </ChartAreas>
                                            </asp:Chart>
                                        </div>
                                    </div>
                                </div>

                                <!-- New joinee -->
                                <div class="dcard c-join">
                                    <div class="dcard-head">
                                        <div class="dcard-titlebox">
                                            <span class="dcard-dot"></span>
                                            <div>
                                                <h4 class="dcard-title">Category Wise New Joinee</h4>
                                                <span class="dcard-sub">New joinees by category</span>
                                            </div>
                                        </div>
                                        <div class="dfilters">
                                            <div class="df-year">
                                                <asp:DropDownList ID="ddlDOJYear" runat="server" class="form-control select2">
                                                </asp:DropDownList>
                                            </div>
                                            <div class="df-month">
                                                <asp:DropDownList ID="ddlDOJMonth" runat="server" class="form-control select2">
                                                </asp:DropDownList>
                                            </div>
                                            <asp:Button ID="btnNewJoin" class="btn btn-success" runat="server"
                                                Text="View" OnClick="btnNewJoin_Click" />
                                        </div>
                                    </div>
                                    <div class="dcard-body">
                                        <div>
                                            <asp:Chart ID="Current_Year_Emp_Join" runat="server" Compression="100"
                                                EnableViewState="True" Width="660px" Height="340px" OnPreRender="DashStyleChart">
                                                <Series>
                                                    <asp:Series Name="Series1" ChartArea="ChartArea1" ChartType="Column"
                                                        Label="#VALY" IsXValueIndexed="True">
                                                    </asp:Series>
                                                </Series>
                                                <ChartAreas>
                                                    <asp:ChartArea Name="ChartArea1"></asp:ChartArea>
                                                </ChartAreas>
                                            </asp:Chart>
                                        </div>
                                    </div>
                                </div>

                                <!-- Left employee -->
                                <div class="dcard c-left">
                                    <div class="dcard-head">
                                        <div class="dcard-titlebox">
                                            <span class="dcard-dot"></span>
                                            <div>
                                                <h4 class="dcard-title">Category Wise Left Employee</h4>
                                                <span class="dcard-sub">Exits by category</span>
                                            </div>
                                        </div>
                                        <div class="dfilters">
                                            <div class="df-year">
                                                <asp:DropDownList ID="ddlDORYear" runat="server" class="form-control select2">
                                                </asp:DropDownList>
                                            </div>
                                            <div class="df-month">
                                                <asp:DropDownList ID="ddlDORMonth" runat="server" class="form-control select2">
                                                </asp:DropDownList>
                                            </div>
                                            <asp:Button ID="btnDOR" class="btn btn-success" runat="server"
                                                Text="View" OnClick="btnDOR_Click" />
                                        </div>
                                    </div>
                                    <div class="dcard-body">
                                        <div>
                                            <asp:Chart ID="Current_Year_Emp_Left" runat="server" Compression="100"
                                                EnableViewState="True" Width="660px" Height="340px" OnPreRender="DashStyleChart">
                                                <Series>
                                                    <asp:Series Name="Series1" ChartArea="ChartArea1" ChartType="Column" Label="#VALY"
                                                        IsXValueIndexed="True">
                                                    </asp:Series>
                                                </Series>
                                                <ChartAreas>
                                                    <asp:ChartArea Name="ChartArea1"></asp:ChartArea>
                                                </ChartAreas>
                                            </asp:Chart>
                                        </div>
                                    </div>
                                </div>

                            </div>
                        </div>

                        <div class="box-body no-padding">
                            <%-- @*<div class="mailbox-controls">
                                    <div class="text-center">
                                        <button type="button" id="btn-export-excel" class="btn btn-success btn-sm"><i class="fa fa-file-excel-o"></i></button>
                                        <button type="button" id="btn-export-pdf" class="btn btn-danger btn-sm"><i class="fa fa-file-pdf-o"></i></button>
                                        <button type="button" id="btn-export-csv" class="btn btn-primary btn-sm"><i class="fa fa-file-text-o"></i></button>
                                    </div>
                                </div>*@--%>
                            <div class="table-responsive mailbox-messages">

                                <!-- /.table -->
                            </div>
                            <!-- /.mail-box-messages -->
                        </div>
                        <!-- /.box-body -->
                        <div class="box-footer no-padding">
                        </div>
                    </div>
                    <div hidden class="callout callout-info" style="margin-bottom: 0!important;">
                        <h4><i class="fa fa-info"></i>Info:</h4>
                        <p>
                        </p>
                    </div>
                </div>
                <!-- /.col -->
            </div>
            <!-- /.row -->
        </section>
        <!-- /.content -->
    </div>

    <%-- Display-only helpers: splits the KPI text into label + big number, counts up, shows today's date. --%>
    <script type="text/javascript">
        (function () {
            function each(list, fn) { Array.prototype.forEach.call(list, fn); }

            function countUp(el, target) {
                var reduce = window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches;
                if (reduce || !window.requestAnimationFrame) { el.textContent = target.toLocaleString('en-IN'); return; }
                var start = null, dur = 800;
                function step(ts) {
                    if (start === null) start = ts;
                    var p = Math.min((ts - start) / dur, 1);
                    var eased = 1 - Math.pow(1 - p, 3);
                    el.textContent = Math.round(target * eased).toLocaleString('en-IN');
                    if (p < 1) window.requestAnimationFrame(step);
                }
                window.requestAnimationFrame(step);
            }

            function init() {
                each(document.querySelectorAll('.kpi-text'), function (el) {
                    if (el.getAttribute('data-done')) return;
                    var raw = (el.textContent || '').replace(/\s+/g, ' ').trim();
                    if (!raw) return;
                    var i = raw.lastIndexOf(':');
                    var label = i > -1 ? raw.substring(0, i).trim() : raw;
                    var val = i > -1 ? raw.substring(i + 1).trim() : '';
                    var num = parseFloat(val.replace(/,/g, ''));
                    el.setAttribute('data-done', '1');
                    el.innerHTML = '<span class="kpi-label"></span><span class="kpi-num"></span>';
                    el.firstChild.textContent = label;
                    var out = el.lastChild;
                    if (!isNaN(num)) { countUp(out, num); } else { out.textContent = val || '—'; }
                });

                var d = document.querySelector('.js-shift-date');
                var asof = d && d.value ? 'As on ' + d.value : '';
                each(document.querySelectorAll('.js-asof'), function (e) { e.textContent = asof; });

                var hd = document.getElementById('heroDateText');
                if (hd && !hd.textContent) {
                    try {
                        hd.textContent = new Date().toLocaleDateString('en-GB', { weekday: 'long', day: 'numeric', month: 'short', year: 'numeric' });
                    } catch (e) { hd.textContent = new Date().toDateString(); }
                }
            }

            if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', init); else init();
            if (window.Sys && Sys.Application && Sys.Application.add_load) Sys.Application.add_load(init);
        })();
    </script>

</asp:Content>
