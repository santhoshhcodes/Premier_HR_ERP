<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <title>PREMIER | Login</title>
    <link rel="icon" type="image/png" href="<%= ResolveUrl("assets/images/Fav_Icon.png") %>" />
    <!-- Tell the browser to be responsive to screen width -->
    <meta content="width=device-width, initial-scale=1" name="viewport" />
    <!-- Bootstrap 3.3.7 -->
    <link rel="stylesheet" href="<%= ResolveUrl("assets/adminlte/components/bootstrap/dist/css/bootstrap.min.css") %>" />
    <!-- Font Awesome -->
    <link rel="stylesheet" href="<%= ResolveUrl("assets/adminlte/components/font-awesome/css/font-awesome.min.css") %>" />
    <!-- HTML5 Shim and Respond.js IE8 support of HTML5 elements and media queries -->
    <!--[if lt IE 9]>
    <script src="https://oss.maxcdn.com/html5shiv/3.7.3/html5shiv.min.js"></script>
    <script src="https://oss.maxcdn.com/respond/1.4.2/respond.min.js"></script>
    <![endif]-->
    <!-- Google Font: Poppins (same family as the dashboards) -->
    <link rel="preconnect" href="https://fonts.googleapis.com" />
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin="anonymous" />
    <link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Poppins:wght@400;500;600;700;800&display=swap" />
    <style type="text/css">
        :root {
            --ink: #0f172a;
            --text: #1e293b;
            --label: #334155;
            --muted: #64748b;
            --soft: #94a3b8;
            --line: #e8ecf3;
            --field: #f8fafc;
            --navy: #0b1f44;
            --navy-2: #17356e;
            --indigo: #4338ca;
            --indigo-2: #6366f1;
            --font: "Poppins", "Segoe UI", -apple-system, BlinkMacSystemFont, Roboto, Arial, sans-serif;
        }

        html, body { height: 100%; }
        body.auth-body {
            margin: 0;
            font-family: var(--font);
            font-size: 14px;
            color: var(--text);
            background: #f4f6fb;
            -webkit-font-smoothing: antialiased;
        }
        .auth-body *, .auth-body *::before, .auth-body *::after { box-sizing: border-box; }

        .auth {
            min-height: 100vh;
            display: grid;
            grid-template-columns: minmax(0, 1.15fr) minmax(440px, .85fr);
        }

        /* ---------------------------------------------------------- brand side */
        .auth-hero {
            position: relative;
            display: flex; flex-direction: column; justify-content: space-between;
            padding: 44px 56px 48px;
            color: #fff;
            overflow: hidden;
            background-size: cover; background-position: center; background-repeat: no-repeat;
        }
        .hero-brand { display: flex; align-items: center; gap: 14px; }
        .hero-mark {
            display: inline-flex; align-items: center; justify-content: center;
            width: 46px; height: 46px; border-radius: 14px; font-size: 20px; color: #fff;
            background: rgba(255,255,255,.14);
            border: 1px solid rgba(255,255,255,.28);
            box-shadow: inset 0 1px 0 rgba(255,255,255,.25);
        }
        .hero-brand-text { display: flex; flex-direction: column; line-height: 1.2; font-size: 17px; font-weight: 700; letter-spacing: -.2px; }
        .hero-brand-text small { margin-top: 2px; font-size: 12px; font-weight: 500; color: rgba(255,255,255,.7); letter-spacing: 0; }

        .hero-body { max-width: 540px; }
        .hero-title {
            margin: 0 0 14px;
            font-size: 38px; font-weight: 700; line-height: 1.18; letter-spacing: -.8px; color: #fff;
        }
        .hero-lead { margin: 0 0 34px; font-size: 15px; line-height: 1.65; color: rgba(255,255,255,.78); }

        .hero-feats { list-style: none; margin: 0; padding: 0; display: grid; gap: 16px; }
        .hero-feats li { display: flex; align-items: center; gap: 14px; }
        .hero-feats .ico {
            flex: 0 0 auto;
            display: inline-flex; align-items: center; justify-content: center;
            width: 42px; height: 42px; border-radius: 13px; font-size: 17px; color: #fff;
            background: rgba(255,255,255,.12);
            border: 1px solid rgba(255,255,255,.24);
        }
        .hero-feats strong { display: block; font-size: 14px; font-weight: 600; line-height: 1.3; }
        .hero-feats span.sub { display: block; font-size: 12.5px; color: rgba(255,255,255,.68); }

        /* ---------------------------------------------------------- form side */
        .auth-panel {
            display: flex; flex-direction: column; align-items: center; justify-content: center;
            padding: 40px 28px;
        }
        .auth-card {
            width: 100%; max-width: 430px;
            padding: 38px 38px 34px;
            background: #fff;
            border: 1px solid var(--line);
            border-radius: 22px;
            box-shadow: 0 4px 6px -1px rgba(15,23,42,.05), 0 24px 48px -16px rgba(15,23,42,.16);
        }
        .auth-logo { display: block; width: 190px; max-width: 70%; height: auto; margin: -14px auto 6px auto; }
        .auth-title, .auth-sub { text-align: center; }
        .auth-title { margin: 0 0 6px; font-size: 26px; font-weight: 700; letter-spacing: -.5px; color: var(--ink); }
        .auth-sub { margin: 0 0 26px; font-size: 13.5px; line-height: 1.55; color: var(--muted); }

        .auth .f-group { margin-bottom: 18px; }
        .auth .f-label { display: block; margin: 0 0 7px; font-size: 13px; font-weight: 600; color: var(--label); }
        .auth .f-wrap { position: relative; }
        .auth .f-wrap > .f-ico {
            position: absolute; left: 15px; top: 50%; margin-top: -8px;
            font-size: 16px; line-height: 16px; color: var(--soft); pointer-events: none;
            transition: color .2s ease;
        }
        .auth .f-wrap .form-control {
            display: block; width: 100%; height: 46px;
            padding: 0 44px 0 44px;
            font-family: var(--font); font-size: 14px; font-weight: 500; color: var(--ink);
            background: var(--field);
            border: 1px solid #e2e8f0; border-radius: 12px;
            box-shadow: none;
            transition: border-color .2s ease, box-shadow .2s ease, background .2s ease;
        }
        .auth .f-wrap .form-control::placeholder { color: var(--soft); font-weight: 400; }
        .auth .f-wrap .form-control:hover { background: #fff; }
        .auth .f-wrap .form-control:focus {
            outline: 0; background: #fff;
            border-color: var(--indigo-2);
            box-shadow: 0 0 0 4px rgba(99,102,241,.14);
        }
        .auth .f-wrap:focus-within > .f-ico { color: var(--indigo); }
        .auth .pw-toggle {
            position: absolute; right: 6px; top: 50%; margin-top: -17px;
            width: 34px; height: 34px; padding: 0;
            border: 0; border-radius: 9px; background: transparent;
            font-size: 15px; color: var(--soft); cursor: pointer;
            transition: color .15s ease, background .15s ease;
        }
        .auth .pw-toggle:hover { color: var(--indigo); background: #eef2ff; }

        .auth .pw-banner {
            display: block; margin: 0 0 20px; padding: 12px 14px;
            font-size: 13px; font-weight: 600; color: #3730a3;
            background: #eef2ff; border: 1px solid #e0e7ff; border-radius: 12px;
        }
        .auth .val-msg { display: block; margin-top: 6px; font-size: 12px; font-weight: 500; line-height: 1.5; color: #e11d48 !important; }

        .auth .btn-auth {
            display: block; width: 100%; height: 48px; margin-top: 8px;
            font-family: var(--font); font-size: 14.5px; font-weight: 600; letter-spacing: .2px; color: #fff;
            background: linear-gradient(135deg, var(--indigo-2), var(--indigo));
            border: 0; border-radius: 12px;
            box-shadow: 0 10px 20px -8px var(--indigo);
            cursor: pointer;
            transition: filter .15s ease, box-shadow .2s ease, transform .15s ease;
        }
        .auth .btn-auth:hover { filter: brightness(1.07); box-shadow: 0 14px 24px -8px var(--indigo); }
        .auth .btn-auth:active { transform: translateY(1px); }
        .auth .btn-auth:focus-visible { outline: 3px solid rgba(99,102,241,.4); outline-offset: 2px; }

        .auth-foot { margin-top: 22px; font-size: 12px; color: var(--soft); text-align: center; }

        /* ---------------------------------------------------------- responsive */
        @media (max-width: 991px) {
            .auth { grid-template-columns: minmax(0, 1fr); }
            .auth-hero { display: none; }
            .auth-panel { padding: 28px 16px; }
            .auth-card { padding: 30px 24px 26px; }
        }
        @media (prefers-reduced-motion: reduce) {
            .auth * { transition: none !important; }
        }
    </style>
</head>
<body class="auth-body">
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

        <div class="auth">

            <!-- ============ Brand side ============ -->
            <section class="auth-hero"
                style="background-image: linear-gradient(to top, rgba(11,31,68,.96) 0%, rgba(11,31,68,.78) 42%, rgba(23,53,110,.50) 100%), linear-gradient(135deg, rgba(23,53,110,.55) 0%, rgba(67,56,202,.45) 100%), url('<%= ResolveUrl("assets/images/Premier_logo.png") %>');">
                <div class="hero-brand">
                    <span class="hero-mark"><i class="fa fa-users"></i></span>
                    <span class="hero-brand-text">Premier ERP
                        <small>HR &amp; Payroll</small>
                    </span>
                </div>

                <div class="hero-body">
                    <h2 class="hero-title">Attendance, payroll and people records in one place.</h2>
                    <p class="hero-lead">Sign in to manage shifts, wages, approvals and reports for every unit.</p>
                    <ul class="hero-feats">
                        <li>
                            <span class="ico"><i class="fa fa-clock-o"></i></span>
                            <div>
                                <strong>Live attendance</strong>
                                <span class="sub">Shift strength and biometric punches as they happen</span>
                            </div>
                        </li>
                        <li>
                            <span class="ico"><i class="fa fa-inr"></i></span>
                            <div>
                                <strong>Payroll and wages</strong>
                                <span class="sub">Salary, bonus and OT processing with approvals</span>
                            </div>
                        </li>
                        <li>
                            <span class="ico"><i class="fa fa-bar-chart"></i></span>
                            <div>
                                <strong>Reports across units</strong>
                                <span class="sub">Consolidated HR reports, ready to export</span>
                            </div>
                        </li>
                    </ul>
                </div>
            </section>

            <!-- ============ Form side ============ -->
            <section class="auth-panel">
                <div class="auth-card">
                    <img src="<%= ResolveUrl("assets/images/Premier.png") %>" alt="Premier" class="auth-logo" />
                    <h1 class="auth-title">Sign in</h1>
                    <p class="auth-sub">Enter your User ID and password to continue.</p>

                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>

                            <asp:Label ID="lblpassword" Text="Set a new password to continue." runat="server" Visible="false" CssClass="pw-banner"></asp:Label>

                            <div class="form-group has-feedback" runat="server" visible="false">
                                <label>Company</label>
                                <asp:DropDownList ID="ddlCompany" OnSelectedIndexChanged="ddlCompany_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control" runat="server"></asp:DropDownList>
                            </div>
                            <div class="form-group has-feedback" runat="server" visible="false">
                                <label style="font-size: 16px;">Location</label>
                                <asp:DropDownList ID="ddlLocation" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlLocation_SelectedIndexChanged" runat="server"></asp:DropDownList>
                            </div>
                            <div class="form-group has-feedback" runat="server" visible="false">
                                <label>Financial Year</label>
                                <asp:DropDownList ID="ddlFinYear" CssClass="form-control select2" runat="server"></asp:DropDownList>
                            </div>
                            <div class="form-group has-feedback" runat="server" visible="false">
                                <label style="font-size: 16px;">User Type</label>
                                <asp:DropDownList runat="server" ID="ddlLoginType" class="form-control">
                                    <asp:ListItem Value="STAFF" Text="Employee"></asp:ListItem>
                                    <asp:ListItem Value="System Admin" Text="System Admin"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="f-group" id="divUser" runat="server">
                                <label class="f-label">User ID</label>
                                <div class="f-wrap">
                                    <i class="fa fa-user-o f-ico"></i>
                                    <asp:TextBox ID="txtUserID" CssClass="form-control" AutoComplete="off" runat="server"
                                        placeholder="Enter your User ID" Text=""></asp:TextBox>
                                </div>

                                <%--<asp:RegularExpressionValidator ID="RegularExpressionValidator2" class="form_error" runat="server" ControlToValidate="txtUserID" 
                                    Display ="Dynamic" ValidationExpression="\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" 
                                    ValidationGroup="Validate_Field" ErrorMessage="enter valid email address. Eg. Something@domain.com">
                                </asp:RegularExpressionValidator>--%>
                            </div>

                            <div class="f-group" id="divPass" runat="server">
                                <label class="f-label">Password</label>
                                <div class="f-wrap">
                                    <i class="fa fa-lock f-ico"></i>
                                    <asp:TextBox ID="txtPassword" TextMode="Password" CssClass="form-control" AutoComplete="off" runat="server" Text="ScotoAdmin2020" placeholder="Enter your password"></asp:TextBox>
                                    <button type="button" class="pw-toggle" title="Show password" aria-label="Show password"><i class="fa fa-eye"></i></button>
                                </div>
                            </div>

                            <div class="f-group" id="divnewPass" runat="server" visible="false">
                                <label class="f-label">New Password</label>
                                <div class="f-wrap">
                                    <i class="fa fa-lock f-ico"></i>
                                    <asp:TextBox ID="txtnewPassword" TextMode="Password" CssClass="form-control" AutoComplete="off" runat="server" Text="0" placeholder="New password"></asp:TextBox>
                                    <button type="button" class="pw-toggle" title="Show password" aria-label="Show password"><i class="fa fa-eye"></i></button>
                                </div>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator3" Display="Dynamic" ErrorMessage="Password Minimum 8 characters long with at least one numeric,</br>one upper case character and one special character."
                                    CssClass="val-msg" ForeColor="Red" ValidationExpression="(?=^.{8,45}$)(?=.*\d)(?=.*[a-z])(?=.*[A-Z])(?=.*[!@#$%^&*()_+}{:;?/>.<,])(?!.*\s).*$" ControlToValidate="txtnewPassword" runat="server">
                                </asp:RegularExpressionValidator>
                            </div>

                            <div class="f-group" id="divconpass" runat="server" visible="false">
                                <label class="f-label">Confirm Password</label>
                                <div class="f-wrap">
                                    <i class="fa fa-lock f-ico"></i>
                                    <asp:TextBox ID="txtconfromPassword" TextMode="Password" CssClass="form-control" AutoComplete="off" runat="server" Text="0" placeholder="Re-enter new password"></asp:TextBox>
                                    <button type="button" class="pw-toggle" title="Show password" aria-label="Show password"><i class="fa fa-eye"></i></button>
                                </div>
                            </div>

                            <%--  <button type="submit" class="btn btn-primary btn-block btn-flat">Sign In</button>--%>
                            <asp:Button ID="btnlogin" class="btn-auth" runat="server" Text="Login" OnClick="btnlogin_Click"></asp:Button>
                            <asp:Button ID="btnPasslogin" class="btn-auth" runat="server" Visible="false" Text="Update password" OnClick="btnPasslogin_Click"></asp:Button>

                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>

                <div class="auth-foot">&copy; 2026 Scoto Systec Pvt Ltd. All rights reserved.</div>
            </section>
        </div>
    </form>

    <!-- jQuery 3 -->
    <script src="<%= ResolveUrl("assets/adminlte/components/jquery/dist/jquery.min.js") %>"></script>
    <!-- Bootstrap 3.3.7 -->
    <script src="<%= ResolveUrl("assets/adminlte/components/bootstrap/dist/js/bootstrap.min.js") %>"></script>
    <!-- Select2 -->
    <script src="<%= ResolveUrl("assets/adminlte/components/select2/dist/js/select2.full.min.js") %>"></script>

    <script type="text/javascript">
        $('.select2').select2({

        });

        // Show / hide password (works after UpdatePanel refreshes too)
        document.addEventListener('click', function (e) {
            var btn = e.target.closest ? e.target.closest('.pw-toggle') : null;
            if (!btn) { return; }
            var input = btn.parentNode.querySelector('input');
            if (!input) { return; }
            var show = input.type === 'password';
            input.type = show ? 'text' : 'password';
            btn.title = show ? 'Hide password' : 'Show password';
            btn.setAttribute('aria-label', btn.title);
            btn.firstChild.className = show ? 'fa fa-eye-slash' : 'fa fa-eye';
        });
    </script>
    <script type="text/javascript">
        //On UpdatePanel Refresh
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        if (prm != null) {
            prm.add_endRequest(function (sender, e) {
                if (sender._postBackSettings.panelsToUpdate != null) {
                    $('.select2').select2();
                }
            });
        };
    </script>
</body>
</html>
