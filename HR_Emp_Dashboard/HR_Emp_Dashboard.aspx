<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="HR_Emp_Dashboard.aspx.cs" Inherits="HR_Emp_Dashboard_HR_Emp_Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="https://fonts.googleapis.com/css2?family=Poppins:wght@400;500;600;700;800&display=swap" rel="stylesheet" />
    <style type="text/css">
        /* PREMIER DASHBOARD - visual layer only (scoped to .dash-page) */
        .dash-page {
            --ink: #0f172a; --text: #1e293b; --muted: #64748b; --line: #e8ecf3; --card: #ffffff; --radius: 18px;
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

        /* HERO */
        .dash-page .box-header.with-border {
            position: relative; display: flex !important; align-items: flex-start; justify-content: space-between;
            flex-wrap: wrap; gap: 18px; padding: 30px 34px 86px !important; border: 0 !important;
            border-radius: 22px; color: #fff; overflow: hidden;
            background:
                radial-gradient(420px 260px at 92% -10%, rgba(255,255,255,.18), transparent 70%),
                radial-gradient(360px 240px at 60% 130%, rgba(56,189,248,.35), transparent 70%),
                linear-gradient(120deg, #0b1f44 0%, #17356e 42%, #4338ca 100%);
            box-shadow: var(--shadow-lg);
        }
        .dash-page .box-header .box-title { margin: 0; display: flex; align-items: center; gap: 16px; color: #fff; }
        .dash-page .box-header .box-title i {
            display: inline-flex; align-items: center; justify-content: center; width: 54px; height: 54px;
            border-radius: 16px; font-size: 24px; color: #fff !important;
            background: rgba(255,255,255,.14); border: 1px solid rgba(255,255,255,.28);
            box-shadow: inset 0 1px 0 rgba(255,255,255,.25); backdrop-filter: blur(6px);
        }
        .dash-page .hero-text { display: flex; flex-direction: column; gap: 4px; }
        .dash-page .hero-title { font-size: 28px; font-weight: 800; letter-spacing: -.4px; line-height: 1.1; color: #fff; }
        .dash-page .hero-sub { font-size: 13px; font-weight: 500; color: rgba(255,255,255,.72); letter-spacing: .1px; }
        .dash-page .box-header .box-tools {
            position: static !important; float: none !important; margin: 0 !important; right: auto !important;
            display: flex; align-items: center; gap: 12px; flex-wrap: wrap;
        }
        .dash-page .hero-date {
            display: inline-flex; align-items: center; gap: 8px; height: 42px; padding: 0 16px; border-radius: 12px;
            font-size: 13px; font-weight: 600; color: #fff; background: rgba(255,255,255,.12);
            border: 1px solid rgba(255,255,255,.22); white-space: nowrap;
        }
        .dash-page .has-feedback { position: relative; margin: 0; }
        .dash-page #mainSearch {
            width: 290px; height: 42px; padding: 0 44px 0 18px; border-radius: 12px; font-size: 13px; color: #fff;
            background: rgba(255,255,255,.12); border: 1px solid rgba(255,255,255,.22); box-shadow: none; transition: all .2s ease;
        }
        .dash-page #mainSearch::placeholder { color: rgba(255,255,255,.65); }
        .dash-page #mainSearch:focus { outline: none; color: var(--ink); background: #fff; border-color: #fff; box-shadow: 0 0 0 4px rgba(255,255,255,.22); }
        .dash-page .has-feedback .form-control-feedback { width: 42px; height: 42px; line-height: 42px; color: rgba(255,255,255,.8); }

        /* KPI */
        .dash-page #main-wrapper.container { width: 100%; max-width: 100%; padding: 0; margin: 0; }
        .dash-page .kpi-row {
            position: relative; z-index: 3; display: grid; grid-template-columns: repeat(3, minmax(0, 1fr));
            gap: 20px; margin: -52px 24px 24px;
        }
        .dash-page .kpi-card {
            --a1: #6366f1; --a2: #4338ca; --soft: #eef2ff;
            position: relative; display: flex; align-items: center; gap: 18px; padding: 22px 24px;
            background: var(--card); border: 1px solid rgba(232,236,243,.9); border-radius: var(--radius);
            box-shadow: var(--shadow-md); overflow: hidden; transition: transform .25s ease, box-shadow .25s ease;
        }
        .dash-page .kpi-card::after {
            content: ""; position: absolute; right: -40px; top: -40px; width: 150px; height: 150px;
            border-radius: 50%; background: var(--soft); opacity: .9; pointer-events: none;
        }
        .dash-page .kpi-card:hover { transform: translateY(-4px); box-shadow: var(--shadow-lg); }
        .dash-page .kpi-card.kpi-staff  { --a1: #10b981; --a2: #047857; --soft: #ecfdf5; }
        .dash-page .kpi-card.kpi-worker { --a1: #f59e0b; --a2: #d97706; --soft: #fffbeb; }
        .dash-page .kpi-icon {
            position: relative; z-index: 1; flex: 0 0 auto; display: inline-flex; align-items: center; justify-content: center;
            width: 62px; height: 62px; border-radius: 18px; font-size: 26px; color: #fff;
            background: linear-gradient(135deg, var(--a1), var(--a2)); box-shadow: 0 10px 20px -6px var(--a1);
        }
        .dash-page .kpi-body { position: relative; z-index: 1; min-width: 0; display: flex; flex-direction: column; gap: 4px; }
        .dash-page .kpi-label { display: block; font-size: 11.5px; font-weight: 600; letter-spacing: .6px; text-transform: uppercase; color: var(--muted); line-height: 1.3; }
        .dash-page .kpi-num { display: block; margin-top: 6px; font-size: 34px; font-weight: 700; letter-spacing: -.5px; line-height: 1.1; color: var(--ink); font-variant-numeric: tabular-nums; }
        .dash-page .kpi-asof { font-size: 12px; font-weight: 500; color: #94a3b8; min-height: 16px; }

        /* CARDS */
        .dash-page .chart-grid { display: grid; grid-template-columns: repeat(2, minmax(0, 1fr)); gap: 22px; padding: 0 24px 8px; }
        .dash-page .chart-grid.one-col { grid-template-columns: minmax(0, 1fr); }
        .dash-page .dcard {
            --a1: #6366f1; --a2: #4338ca;
            display: flex; flex-direction: column; min-width: 0; background: var(--card);
            border: 1px solid var(--line); border-radius: var(--radius); box-shadow: var(--shadow-sm);
            overflow: hidden; transition: box-shadow .25s ease, transform .25s ease;
        }
        .dash-page .dcard:hover { box-shadow: var(--shadow-md); transform: translateY(-2px); }
        .dash-page .dcard.c-wages { --a1: #38bdf8; --a2: #0284c7; }
        .dash-page .dcard.c-join  { --a1: #34d399; --a2: #059669; }
        .dash-page .dcard.c-left  { --a1: #fb7185; --a2: #e11d48; }
        .dash-page .dcard.c-prof  { --a1: #fbbf24; --a2: #d97706; }
        .dash-page .dcard-head {
            display: flex; align-items: center; justify-content: space-between; flex-wrap: wrap; gap: 14px;
            padding: 18px 22px; border-bottom: 1px solid var(--line); background: linear-gradient(180deg, #fff, #fbfcfe);
        }
        .dash-page .dcard-titlebox { display: flex; align-items: center; gap: 12px; min-width: 0; }
        .dash-page .dcard-dot { flex: 0 0 auto; width: 12px; height: 34px; border-radius: 6px; background: linear-gradient(180deg, var(--a1), var(--a2)); }
        .dash-page .dcard-title { display: block; margin: 0; padding: 0; font-size: 16px; font-weight: 700; letter-spacing: -.1px; color: var(--ink); line-height: 1.2; }
        .dash-page .dcard-sub { display: block; margin-top: 3px; font-size: 12px; font-weight: 500; color: var(--muted); }
        .dash-page .dcard-body { flex: 1; display: flex; align-items: center; justify-content: center; padding: 18px 16px 20px; min-height: 380px; }
        .dash-page .dcard-body > div { width: 100%; text-align: center; }
        .dash-page .dcard-body img, .dash-page .split img { max-width: 100%; height: auto !important; }

        /* FILTERS */
        .dash-page .dfilters { display: flex; align-items: center; gap: 8px; flex-wrap: wrap; }
        .dash-page .df-date  { width: 138px; }
        .dash-page .df-emp   { width: 440px; max-width: 100%; }
        .dash-page .dfilters .form-control,
        .dash-page .dfilters .select2-container--default .select2-selection--single {
            width: 100%; height: 38px !important; padding: 0 12px; font-size: 13px; font-weight: 500; color: var(--ink);
            background: #f8fafc; border: 1px solid #e2e8f0; border-radius: 10px; box-shadow: none;
            transition: border-color .2s, box-shadow .2s, background .2s;
        }
        .dash-page .dfilters .form-control:hover { background: #fff; }
        .dash-page .dfilters .form-control:focus,
        .dash-page .dfilters .select2-container--default.select2-container--focus .select2-selection--single,
        .dash-page .dfilters .select2-container--default.select2-container--open .select2-selection--single {
            background: #fff; outline: none; border-color: var(--a1); box-shadow: 0 0 0 4px rgba(99,102,241,.14);
        }
        .dash-page .dfilters .select2-container { width: 100% !important; display: block; }
        .dash-page .dfilters .select2-container--default .select2-selection--single { padding: 0 !important; }
        .dash-page .dfilters .select2-container--default .select2-selection--single .select2-selection__rendered {
            line-height: 36px; padding-left: 14px !important; padding-right: 30px !important; color: var(--ink);
            overflow: hidden; text-overflow: ellipsis; white-space: nowrap;
        }
        .dash-page .dfilters .select2-container--default .select2-selection--single .select2-selection__arrow { height: 36px; right: 5px; }
        .dash-page .btn.btn-success {
            height: 38px; padding: 0 20px; border: 0; border-radius: 10px; font-size: 13px; font-weight: 700; letter-spacing: .3px; color: #fff;
            background: linear-gradient(135deg, var(--a1), var(--a2)); box-shadow: 0 6px 14px -4px var(--a2);
            transition: transform .15s ease, box-shadow .2s ease, filter .2s ease;
        }
        .dash-page .btn.btn-success:hover { transform: translateY(-1px); filter: brightness(1.06); box-shadow: 0 10px 18px -4px var(--a2); }
        .dash-page .btn.btn-success:active { transform: translateY(0); }

        /* TABLES */
        .dash-page .tbl-wrap { border: 1px solid var(--line); border-radius: 14px; overflow: hidden; background: #fff; }
        .dash-page table.dtable, .dash-page .tbl-wrap table { width: 100%; margin: 0 !important; border-collapse: separate; border-spacing: 0; font-size: 13px; }
        .dash-page .dtable thead th, .dash-page .tbl-wrap thead th {
            padding: 12px 16px !important; font-size: 11.5px; font-weight: 700; letter-spacing: .5px; text-transform: uppercase;
            color: #fff; background: linear-gradient(135deg, var(--a1), var(--a2)); border: 0 !important;
        }
        .dash-page .dtable td, .dash-page .tbl-wrap tbody td {
            padding: 11px 16px !important; border: 0 !important; border-bottom: 1px solid var(--line) !important;
            color: var(--text); font-weight: 500; vertical-align: middle;
        }
        .dash-page .dtable tbody tr:nth-child(even), .dash-page .tbl-wrap tbody tr:nth-child(even) { background: #fafbfe; }
        .dash-page .dtable tbody tr:hover, .dash-page .tbl-wrap tbody tr:hover { background: #f1f5ff; }
        .dash-page .dtable tbody tr:last-child td { border-bottom: 0 !important; }
        .dash-page .tbl-wrap td span { font-variant-numeric: tabular-nums; }
        .dash-page .dataTables_wrapper, .dash-page .dataTables_scroll { width: 100%; }
        .dash-page .dataTables_scrollBody { border: 0 !important; }

        .dash-page .box-body.no-padding { padding: 0; }
        .dash-page .box-footer.no-padding { padding: 0; background: transparent; border: 0; }

        @keyframes dashRise { from { opacity: 0; transform: translateY(14px); } to { opacity: 1; transform: none; } }
        .dash-page .kpi-card, .dash-page .dcard, .dash-page .sel-card { animation: dashRise .55s cubic-bezier(.2,.7,.2,1) both; }
        .dash-page .kpi-card:nth-child(2), .dash-page .dcard:nth-child(2) { animation-delay: .08s; }
        .dash-page .kpi-card:nth-child(3), .dash-page .dcard:nth-child(3) { animation-delay: .14s; }
        .dash-page .dcard:nth-child(4) { animation-delay: .20s; }
        @media (prefers-reduced-motion: reduce) { .dash-page .kpi-card, .dash-page .dcard, .dash-page .sel-card { animation: none; } }

        @media (max-width: 1199px) { .dash-page .chart-grid { grid-template-columns: minmax(0, 1fr); } }
        @media (max-width: 899px) {
            .dash-page .kpi-row { grid-template-columns: minmax(0, 1fr); margin-left: 14px; margin-right: 14px; }
            .dash-page .chart-grid { padding: 0 14px 8px; }
            .dash-page section.content { padding: 14px; }
            .dash-page .box-header.with-border { padding: 24px 20px 80px !important; }
            .dash-page #mainSearch { width: 100%; }
            .dash-page .box-header .box-tools { width: 100%; }
            .dash-page .has-feedback { flex: 1; }
        }

        /* ---------- page specific ---------- */
        /* employee selector card overlaps the hero */
        .dash-page .sel-row { position: relative; z-index: 4; margin: -52px 24px 24px; }
        .dash-page .sel-card {
            --a1: #6366f1; --a2: #4338ca;
            display: flex; align-items: center; gap: 18px; padding: 18px 24px;
            background: var(--card); border: 1px solid rgba(232,236,243,.9); border-radius: var(--radius); box-shadow: var(--shadow-md);
        }
        .dash-page .sel-ico {
            flex: 0 0 auto; display: inline-flex; align-items: center; justify-content: center;
            width: 54px; height: 54px; border-radius: 16px; font-size: 24px; color: #fff;
            background: linear-gradient(135deg, var(--a1), var(--a2)); box-shadow: 0 10px 20px -6px var(--a1);
        }
        .dash-page .sel-body { min-width: 0; flex: 1; }
        .dash-page .sel-label { display: block; margin: 0 0 6px; font-size: 11.5px; font-weight: 600; letter-spacing: .6px; text-transform: uppercase; color: var(--muted); }

        .dash-page .hr-grid { display: grid; grid-template-columns: repeat(2, minmax(0, 1fr)); gap: 22px; padding: 0 24px 24px; align-items: start; }
        .dash-page .hr-pad { padding: 18px 20px 22px; }

        /* calendar */
        .dash-page .cal-table { width: 100% !important; border: 0 !important; border-collapse: separate !important; border-spacing: 3px !important; font-family: inherit !important; font-size: 13px !important; background: transparent !important; }
        .dash-page .cal-table td { height: 42px; border: 0 !important; border-radius: 10px; text-align: center; vertical-align: middle; font-weight: 600; }
        .dash-page .cal-table td a { display: block; line-height: 42px; text-decoration: none; color: inherit !important; border-radius: 10px; }
        .dash-page .cal-table .cal-day { background: #f8fafc; color: var(--ink); }
        .dash-page .cal-table .cal-day:hover { background: #eef2ff; }
        .dash-page .cal-table .cal-other { background: transparent; color: #cbd5e1 !important; }
        .dash-page .cal-table .cal-dayhead { height: 30px; background: transparent; color: var(--muted); font-size: 11.5px; font-weight: 700; letter-spacing: .5px; text-transform: uppercase; }
        .dash-page .cal-table .cal-today { box-shadow: inset 0 0 0 2px #6366f1; }
        .dash-page .cal-table .cal-selected { background: linear-gradient(135deg, #6366f1, #4338ca) !important; color: #fff !important; }
        .dash-page .cal-table .cal-title { height: 48px; padding: 0 6px; background: linear-gradient(135deg, #17356e, #4338ca); color: #fff; font-size: 14px; font-weight: 700; }
        .dash-page .cal-table .cal-title table { width: 100%; border-collapse: collapse; }
        .dash-page .cal-table .cal-title td { height: 48px; color: #fff; background: transparent; border-radius: 0; }
        .dash-page .cal-table .cal-title a { color: #fff !important; line-height: 48px; font-size: 16px; }
        .dash-page .cal-table .cal-title a:hover { background: rgba(255,255,255,.14); }
        .dash-page .cal-table .cal-title td:nth-child(2) { text-align: center; }

        .dash-page .punch { display: grid; grid-template-columns: repeat(2, minmax(0, 1fr)); gap: 12px; margin-top: 16px; }
        .dash-page .punch-item {
            display: flex; align-items: center; gap: 12px; padding: 12px 14px; border-radius: 14px; min-height: 58px;
            background: #f8fafc; border: 1px solid var(--line);
        }
        .dash-page .punch-item i {
            flex: 0 0 auto; display: inline-flex; align-items: center; justify-content: center;
            width: 36px; height: 36px; border-radius: 11px; color: #fff; font-size: 15px;
        }
        .dash-page .punch-item.in i  { background: linear-gradient(135deg, #34d399, #059669); }
        .dash-page .punch-item.out i { background: linear-gradient(135deg, #fb7185, #e11d48); }
        .dash-page .punch-item span { font-size: 13px; font-weight: 700; color: var(--ink); }

        /* detail tables */
        .dash-page .dtable-wrap { border: 1px solid var(--line); border-radius: 14px; overflow: hidden; background: #fff; }
        .dash-page .dtable tbody td:nth-child(odd) { color: var(--muted); font-weight: 600; width: 38%; }
        .dash-page .dtable tbody td:nth-child(even) { color: var(--ink); font-weight: 600; }
        .dash-page .dtable.two-col tbody td:nth-child(1) { width: 42%; }


        /* ---- overrides: neutralise colours set from code-behind, fix calendar header ---- */
        .dash-page .dtable tbody tr, .dash-page .dtable tbody tr td { background: transparent !important; background-color: transparent !important; }
        .dash-page .dtable tbody tr:nth-child(even) td { background-color: #fafbfe !important; }
        .dash-page .dtable tbody tr:hover td { background-color: #f1f5ff !important; }
        .dash-page .dtable tbody td:nth-child(odd), .dash-page .dtable tbody td:nth-child(odd) span { color: #64748b !important; font-weight: 600 !important; }
        .dash-page .dtable tbody td:nth-child(even), .dash-page .dtable tbody td:nth-child(even) span { color: #0f172a !important; font-weight: 600 !important; }
        .dash-page .dtable tbody td { font-size: 13px !important; }

        .dash-page .cal-table th, .dash-page .cal-table th.cal-dayhead {
            height: 30px; padding: 0 !important; border: 0 !important; background: transparent !important;
            color: #64748b !important; font-size: 11.5px; font-weight: 700; letter-spacing: .5px; text-transform: uppercase; text-align: center !important;
        }
        .dash-page .cal-table tr:first-child > td { padding: 0 !important; }
        .dash-page .cal-table .cal-title { border-radius: 12px !important; overflow: hidden; }
        .dash-page .cal-table .cal-title td { padding: 0 8px !important; }
        .dash-page .cal-table .cal-title a {
            display: inline-block; min-width: 40px; padding: 0 12px; line-height: 32px !important; height: 32px;
            font-size: 12px !important; font-weight: 700; border-radius: 10px; background: rgba(255,255,255,.16);
        }
        .dash-page .cal-table .cal-title a:hover { background: rgba(255,255,255,.3); }
        .dash-page .cal-table .cal-title td:first-child { text-align: left; }
        .dash-page .cal-table .cal-title td:last-child { text-align: right; }


        /* ---- selected day: light fill + ring (keeps the P / A / leave colours readable); other-month cells ---- */
        .dash-page .cal-table td.cal-selected, .dash-page .cal-table td.cal-today.cal-selected {
            background: #eef2ff !important; color: #0f172a !important; box-shadow: inset 0 0 0 2px #4f46e5; font-weight: 800;
        }
        .dash-page .cal-table td.cal-other { background: #f1f5f9 !important; color: #cbd5e1 !important; }

        @media (max-width: 1199px) { .dash-page .hr-grid { grid-template-columns: minmax(0, 1fr); } }
        @media (max-width: 899px) {
            .dash-page .sel-row { margin-left: 14px; margin-right: 14px; }
            .dash-page .hr-grid { padding: 0 14px 18px; }
            .dash-page .punch { grid-template-columns: minmax(0, 1fr); }
            .dash-page .df-emp { width: 100%; }
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script type="text/javascript">
        //On UpdatePanel Refresh
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        if (prm != null) {
            //alert("DatePicker");
            prm.add_endRequest(function (sender, e) {
                if (sender._postBackSettings.panelsToUpdate != null) {
                    $('.datepicker').datepicker({ format: 'dd/mm/yyyy' });
                    $('.select2').select2();
                }
            });
        };
    </script>

    <div class="content-wrapper dash-page">
        <!-- Main content -->
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">

                        <!-- ============ Hero banner ============ -->
                        <div class="box-header with-border">
                            <h3 class="box-title">
                                <i class="fa fa-id-card text-primary"></i>
                                <span class="hero-text">
                                    <span class="hero-title">Employee Dashboard</span>
                                    <span class="hero-sub">Attendance, working days &amp; employee details</span>
                                </span>
                            </h3>
                            <div class="box-tools pull-right">
                                <span class="hero-date" id="heroDate"><i class="fa fa-calendar-o"></i><span id="heroDateText"></span></span>
                            </div>
                        </div>

                        <div id="main-wrapper" class="container">

                            <!-- ============ Employee selector ============ -->
                            <div class="sel-row">
                                <div class="sel-card">
                                    <div class="sel-ico"><i class="fa fa-user"></i></div>
                                    <div class="sel-body">
                                        <label class="sel-label" for="<%= txtEmp_No_Search.ClientID %>">Employee No / Name</label>
                                        <div class="dfilters">
                                            <div class="df-emp">
                                                <asp:DropDownList ID="txtEmp_No_Search" runat="server" class="form-control select2" AutoPostBack="true"
                                                    OnSelectedIndexChanged="txtEmp_No_Search_SelectedIndexChanged">
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                        <asp:HiddenField runat="server" ID="txtCalendor_Date_Val" />
                                    </div>
                                    <div runat="server" visible="false">
                                        <asp:Button ID="BtnSearch" class="form-control btn btn-primary" runat="server" Text="SEARCH" OnClick="BtnSearch_Click" />
                                    </div>
                                </div>
                            </div>

                            <div class="hr-grid">

                                <!-- ============ Attendance ============ -->
                                <div class="dcard">
                                    <div class="dcard-head">
                                        <div class="dcard-titlebox">
                                            <span class="dcard-dot"></span>
                                            <div>
                                                <asp:Label ID="lblTit1" runat="server" Visible="true" Text="Attendance View" CssClass="dcard-title"></asp:Label>
                                                <span class="dcard-sub">Pick a date to see the in and out time</span>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="hr-pad">
                                        <asp:Calendar ID="Calendar1" runat="server" CssClass="cal-table" Width="100%"
                                            BorderWidth="0px" ShowGridLines="False" DayNameFormat="Short"
                                            NextPrevFormat="CustomText" PrevMonthText="&#8249;" NextMonthText="&#8250;"
                                            OnDayRender="Calendar1_DayRender" OnSelectionChanged="Calendar1_SelectionChanged"
                                            OnVisibleMonthChanged="Calendar1_VisibleMonthChanged">
                                            <DayStyle CssClass="cal-day" />
                                            <DayHeaderStyle CssClass="cal-dayhead" />
                                            <OtherMonthDayStyle CssClass="cal-other" />
                                            <SelectedDayStyle CssClass="cal-selected" />
                                            <SelectorStyle CssClass="cal-day" />
                                            <TodayDayStyle CssClass="cal-today" />
                                            <NextPrevStyle CssClass="cal-title" />
                                            <TitleStyle CssClass="cal-title" />
                                        </asp:Calendar>

                                        <div class="punch">
                                            <div class="punch-item in">
                                                <i class="fa fa-sign-in"></i>
                                                <asp:Label ID="txtINTime_Display" runat="server"></asp:Label>
                                            </div>
                                            <div class="punch-item out">
                                                <i class="fa fa-sign-out"></i>
                                                <asp:Label ID="txtOUTTime_Display" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <!-- ============ Personal details ============ -->
                                <div class="dcard c-wages">
                                    <div class="dcard-head">
                                        <div class="dcard-titlebox">
                                            <span class="dcard-dot"></span>
                                            <div>
                                                <h4 class="dcard-title">Personal Details</h4>
                                                <span class="dcard-sub">Basic information of the employee</span>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="hr-pad">
                                        <div class="dtable-wrap">
                                            <asp:Repeater ID="Repeater1" runat="server" EnableViewState="true" OnItemDataBound="Repeater1_ItemDataBound">
                                                <HeaderTemplate>
                                                    <table id="example" class="dtable two-col table table-hover table-striped">
                                                        <tbody>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <tr id="EMP_ID" runat="server">
                                                        <td><asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description") %>'></asp:Label></td>
                                                        <td><asp:Label ID="lblEmp_Value" runat="server" Text='<%# Eval("Emp_Value") %>'></asp:Label></td>
                                                    </tr>
                                                </ItemTemplate>
                                                <FooterTemplate></tbody></table></FooterTemplate>
                                            </asp:Repeater>
                                        </div>
                                    </div>
                                </div>

                                <!-- ============ Working days summary ============ -->
                                <div class="dcard c-join">
                                    <div class="dcard-head">
                                        <div class="dcard-titlebox">
                                            <span class="dcard-dot"></span>
                                            <div>
                                                <h4 class="dcard-title">Working Days Summary</h4>
                                                <span class="dcard-sub">Attendance totals for the selected month</span>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="hr-pad">
                                        <div class="dtable-wrap">
                                            <asp:Repeater ID="Repeater3" runat="server" EnableViewState="true" OnItemDataBound="Repeater3_ItemDataBound">
                                                <HeaderTemplate>
                                                    <table id="example" class="dtable table table-hover table-striped">
                                                        <tbody>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <tr id="EMP_SAL" runat="server">
                                                        <td><%# Eval("Desc1")%></td>
                                                        <td><%# Eval("Value1")%></td>
                                                        <td><%# Eval("Desc2")%></td>
                                                        <td><%# Eval("Value2")%></td>
                                                    </tr>
                                                </ItemTemplate>
                                                <FooterTemplate></tbody></table></FooterTemplate>
                                            </asp:Repeater>
                                        </div>
                                    </div>
                                </div>

                                <!-- ============ Professional details ============ -->
                                <div class="dcard c-prof">
                                    <div class="dcard-head">
                                        <div class="dcard-titlebox">
                                            <span class="dcard-dot"></span>
                                            <div>
                                                <h4 class="dcard-title">Professional Details</h4>
                                                <span class="dcard-sub">Job and department information</span>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="hr-pad">
                                        <div class="dtable-wrap">
                                            <asp:Repeater ID="Repeater2" runat="server" EnableViewState="true" OnItemDataBound="Repeater2_ItemDataBound">
                                                <HeaderTemplate>
                                                    <table id="example" class="dtable two-col table table-hover table-striped">
                                                        <tbody>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <tr id="EMP_Prof" runat="server">
                                                        <td><%# Eval("Description")%></td>
                                                        <td><%# Eval("Emp_Value")%></td>
                                                    </tr>
                                                </ItemTemplate>
                                                <FooterTemplate></tbody></table></FooterTemplate>
                                            </asp:Repeater>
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

    <%-- Display-only helper: shows today's date in the banner. --%>
    <script type="text/javascript">
        (function () {
            function init() {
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

    <style>
        .scroll-left {
            height: 40px; overflow: hidden; position: relative; background: white; color: blue;
            font-weight: bold; border: 1px solid orange; font-size: 20px;
        }
        .scroll-left p {
            position: absolute; width: 100%; height: 100%; margin: 0; line-height: 50px; text-align: center;
            transform: translateX(100%); animation: scroll-left 15s linear infinite;
        }
        @keyframes scroll-left { 0% { transform: translateX(100%); } 100% { transform: translateX(-100%); } }
    </style>
</asp:Content>
