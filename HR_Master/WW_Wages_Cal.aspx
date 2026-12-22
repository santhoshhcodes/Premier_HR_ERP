<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="WW_Wages_Cal.aspx.cs" Inherits="HR_Master_WW_Wages_Cal" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div id="content" class="content-wrapper">
        <section class="content">

            <ol class="breadcrumb pull-right">
                <li><a href="javascript:;">HR Master</a></li>
                <li class="active">WW Wages Calculation</li>
            </ol>

            <h1 class="page-header">WW Wages Calculation</h1>

            <!-- begin row -->
            <div class="row">
                <!-- begin col-12 -->
                <div class="col-md-12">
                    <!-- begin panel -->
                    <div class="panel panel-inverse">

                        <div class="panel-body">
                            <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                <ContentTemplate>

                                    <asp:HiddenField ID="txtID" runat="server" />

                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>From Month</label>
                                                <asp:TextBox runat="server" ID="txtFromMonth" class="form-control" autocomplete="off" MaxLength="3"></asp:TextBox>
                                                <asp:RequiredFieldValidator ControlToValidate="txtFromMonth" Display="Dynamic"
                                                    ValidationGroup="ValidateDept_Field" class="form_error" ID="rfvFromMonth"
                                                    runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                                <asp:RegularExpressionValidator ControlToValidate="txtFromMonth" Display="Dynamic"
                                                    ValidationGroup="ValidateDept_Field" class="form_error" ID="revFromMonth"
                                                    runat="server" ValidationExpression="^[1-9]\d{0,2}$" ErrorMessage="Enter a valid month.">
                                                </asp:RegularExpressionValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>To Month</label>
                                                <asp:TextBox runat="server" ID="txtToMonth" class="form-control" autocomplete="off" MaxLength="3"></asp:TextBox>
                                                <asp:RequiredFieldValidator ControlToValidate="txtToMonth" Display="Dynamic"
                                                    ValidationGroup="ValidateDept_Field" class="form_error" ID="rfvToMonth"
                                                    runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                                <asp:RegularExpressionValidator ControlToValidate="txtToMonth" Display="Dynamic"
                                                    ValidationGroup="ValidateDept_Field" class="form_error" ID="revToMonth"
                                                    runat="server" ValidationExpression="^[1-9]\d{0,2}$" ErrorMessage="Enter a valid month.">
                                                </asp:RegularExpressionValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Gross Wage Fixed (Per day Rs.)</label>
                                                <asp:TextBox runat="server" ID="txtGross" class="form-control" onkeyup="CalcAll();" onfocus="var t=this;setTimeout(function(){t.select();},0);" autocomplete="off"></asp:TextBox>
                                                <asp:RequiredFieldValidator ControlToValidate="txtGross" Display="Dynamic"
                                                    ValidationGroup="ValidateDept_Field" class="form_error" ID="rfvGross"
                                                    runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                                <asp:RegularExpressionValidator ControlToValidate="txtGross" Display="Dynamic"
                                                    ValidationGroup="ValidateDept_Field" class="form_error" ID="rev_txtGross"
                                                    runat="server" ValidationExpression="^\d+(\.\d{1,2})?$" ErrorMessage="Enter a valid amount.">
                                                </asp:RegularExpressionValidator>
                                            </div>
                                        </div>
                                    </div>
                                    <h4 style="margin-top:15px;"><b>Earnings</b></h4>
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Wage - 50%</label>
                                                <asp:TextBox runat="server" ID="txtWage50" class="form-control " ReadOnly="true"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>HRA - 30%</label>
                                                <asp:TextBox runat="server" ID="txtHRA" class="form-control " ReadOnly="true"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Other Allowance - 10%</label>
                                                <asp:TextBox runat="server" ID="txtOther" class="form-control " ReadOnly="true"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Conveyance Allowance - 10%</label>
                                                <asp:TextBox runat="server" ID="txtConv" class="form-control " ReadOnly="true"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Gross (A)</label>
                                                <asp:TextBox runat="server" ID="txtGrossA" class="form-control " ReadOnly="true"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <h4 style="margin-top:15px;"><b>Employer Liability for CTC</b></h4>
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>PF - 12%</label>
                                                <asp:TextBox runat="server" ID="txtErPF" class="form-control " ReadOnly="true"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>ESI - 3.25%</label>
                                                <asp:TextBox runat="server" ID="txtErESI" class="form-control " ReadOnly="true"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Bonus - 8.33%</label>
                                                <asp:TextBox runat="server" ID="txtErBonus" class="form-control " ReadOnly="true"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Spinning Allowance (avg)</label>
                                                <asp:TextBox runat="server" ID="txtSpin" class="form-control" onkeyup="CalcAll();" onfocus="var t=this;setTimeout(function(){t.select();},0);" autocomplete="off"></asp:TextBox>
                                                <asp:RegularExpressionValidator ControlToValidate="txtSpin" Display="Dynamic"
                                                    ValidationGroup="ValidateDept_Field" class="form_error" ID="rev_txtSpin"
                                                    runat="server" ValidationExpression="^\d+(\.\d{1,2})?$" ErrorMessage="Enter a valid amount.">
                                                </asp:RegularExpressionValidator>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Attendance Incentive</label>
                                                <asp:TextBox runat="server" ID="txtAttn" class="form-control" onkeyup="CalcAll();" onfocus="var t=this;setTimeout(function(){t.select();},0);" autocomplete="off"></asp:TextBox>
                                                <asp:RegularExpressionValidator ControlToValidate="txtAttn" Display="Dynamic"
                                                    ValidationGroup="ValidateDept_Field" class="form_error" ID="rev_txtAttn"
                                                    runat="server" ValidationExpression="^\d+(\.\d{1,2})?$" ErrorMessage="Enter a valid amount.">
                                                </asp:RegularExpressionValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Food Expenses</label>
                                                <asp:TextBox runat="server" ID="txtErFood" class="form-control" onkeyup="CalcAll();" onfocus="var t=this;setTimeout(function(){t.select();},0);" autocomplete="off"></asp:TextBox>
                                                <asp:RegularExpressionValidator ControlToValidate="txtErFood" Display="Dynamic"
                                                    ValidationGroup="ValidateDept_Field" class="form_error" ID="rev_txtErFood"
                                                    runat="server" ValidationExpression="^\d+(\.\d{1,2})?$" ErrorMessage="Enter a valid amount.">
                                                </asp:RegularExpressionValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Amenities</label>
                                                <asp:TextBox runat="server" ID="txtErAmen" class="form-control" onkeyup="CalcAll();" onfocus="var t=this;setTimeout(function(){t.select();},0);" autocomplete="off"></asp:TextBox>
                                                <asp:RegularExpressionValidator ControlToValidate="txtErAmen" Display="Dynamic"
                                                    ValidationGroup="ValidateDept_Field" class="form_error" ID="rev_txtErAmen"
                                                    runat="server" ValidationExpression="^\d+(\.\d{1,2})?$" ErrorMessage="Enter a valid amount.">
                                                </asp:RegularExpressionValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Total (B)</label>
                                                <asp:TextBox runat="server" ID="txtTotalB" class="form-control " ReadOnly="true"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Gross CTC (A+B) (C)</label>
                                                <asp:TextBox runat="server" ID="txtGrossCTC" class="form-control " ReadOnly="true"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <h4 style="margin-top:15px;"><b>Less : Employee's Deduction from Gross</b></h4>
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>PF - 12%</label>
                                                <asp:TextBox runat="server" ID="txtEePF" class="form-control " ReadOnly="true"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>ESI - 0.75%</label>
                                                <asp:TextBox runat="server" ID="txtEeESI" class="form-control " ReadOnly="true"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Food Expenses</label>
                                                <asp:TextBox runat="server" ID="txtEeFood" class="form-control" onkeyup="CalcAll();" onfocus="var t=this;setTimeout(function(){t.select();},0);" autocomplete="off"></asp:TextBox>
                                                <asp:RegularExpressionValidator ControlToValidate="txtEeFood" Display="Dynamic"
                                                    ValidationGroup="ValidateDept_Field" class="form_error" ID="rev_txtEeFood"
                                                    runat="server" ValidationExpression="^\d+(\.\d{1,2})?$" ErrorMessage="Enter a valid amount.">
                                                </asp:RegularExpressionValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Amenities</label>
                                                <asp:TextBox runat="server" ID="txtEeAmen" class="form-control" onkeyup="CalcAll();" onfocus="var t=this;setTimeout(function(){t.select();},0);" autocomplete="off"></asp:TextBox>
                                                <asp:RegularExpressionValidator ControlToValidate="txtEeAmen" Display="Dynamic"
                                                    ValidationGroup="ValidateDept_Field" class="form_error" ID="rev_txtEeAmen"
                                                    runat="server" ValidationExpression="^\d+(\.\d{1,2})?$" ErrorMessage="Enter a valid amount.">
                                                </asp:RegularExpressionValidator>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Total Deduction (D)</label>
                                                <asp:TextBox runat="server" ID="txtTotalD" class="form-control " ReadOnly="true"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <h4 style="margin-top:15px;"><b>Take Home</b></h4>
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Take Home / Day (A-D)</label>
                                                <asp:TextBox runat="server" ID="txtTakeDay" class="form-control " ReadOnly="true"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Take Home / Day (incl. Attn. Incentive)</label>
                                                <asp:TextBox runat="server" ID="txtTakeDayIncl" class="form-control " ReadOnly="true"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Take Home / Month</label>
                                                <asp:TextBox runat="server" ID="txtTakeMonth" class="form-control " ReadOnly="true"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Take Home / Month (incl. Attn. Incentive)</label>
                                                <asp:TextBox runat="server" ID="txtTakeMonthIncl" class="form-control " ReadOnly="true"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Actual CTC after Deductions / Day</label>
                                                <asp:TextBox runat="server" ID="txtActualCTC" class="form-control " ReadOnly="true"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-md-4"></div>
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <br />
                                                <asp:Button runat="server" ID="btnSave" Text="Save" class="btn btn-success"
                                                    ValidationGroup="ValidateDept_Field" OnClick="btnSave_Click" />
                                                <asp:Button runat="server" ID="btnClear" Text="Clear" class="btn btn-danger"
                                                    OnClick="btnClear_Click" CausesValidation="false" />
                                            </div>
                                        </div>
                                        <div class="col-md-4"></div>
                                    </div>

                                    <!-- table start -->
                                    <div class="col-md-12">
                                        <div class="ww-table-wrap">
                                            <asp:Repeater ID="Repeater1" runat="server" EnableViewState="false">
                                                <HeaderTemplate>
                                                    <table id="example" class="display table" style="width:100%;">
                                                        <thead>
                                                            <tr>
                                                                <th>S.No</th>
                                                                <th>From Month</th>
                                                                <th>To Month</th>
                                                                <th>Gross Wage</th>
                                                                <th>Wage 50%</th>
                                                                <th>HRA 30%</th>
                                                                <th>Other 10%</th>
                                                                <th>Conv. 10%</th>
                                                                <th>Gross (A)</th>
                                                                <th>Total (B)</th>
                                                                <th>Gross CTC (C)</th>
                                                                <th>Total Ded. (D)</th>
                                                                <th>Take Home / Day</th>
                                                                <th>Take Home / Month</th>
                                                                <th>Actual CTC / Day</th>
                                                                <th>Mode</th>
                                                            </tr>
                                                        </thead>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <tr>
                                                        <td><%# Container.ItemIndex + 1 %></td>
                                                        <td><%# Eval("FromMonth")%></td>
                                                        <td><%# Eval("ToMonth")%></td>
                                                        <td><%# Eval("GrossWage", "{0:0.00}")%></td>
                                                        <td><%# Eval("Wage50", "{0:0.00}")%></td>
                                                        <td><%# Eval("HRA30", "{0:0.00}")%></td>
                                                        <td><%# Eval("OtherAllow10", "{0:0.00}")%></td>
                                                        <td><%# Eval("ConvAllow10", "{0:0.00}")%></td>
                                                        <td><%# Eval("GrossA", "{0:0.00}")%></td>
                                                        <td><%# Eval("TotalB", "{0:0.00}")%></td>
                                                        <td><%# Eval("GrossCTC", "{0:0.00}")%></td>
                                                        <td><%# Eval("TotalDed", "{0:0.00}")%></td>
                                                        <td><%# Eval("TakeHomeDay", "{0:0}")%></td>
                                                        <td><%# Eval("TakeHomeMonth", "{0:0}")%></td>
                                                        <td><%# Eval("ActualCTCDay", "{0:0}")%></td>
                                                        <td>
                                                            <asp:LinkButton ID="btnEditEnquiry_Grid" class="btn btn-success btn-sm fa fa-pencil" runat="server" ToolTip="Edit"
                                                                Text="" OnCommand="GridEditEnquiryClick" CommandArgument="Edit" CommandName='<%# Eval("ID")%>'
                                                                CausesValidation="false"></asp:LinkButton>
                                                            <asp:LinkButton ID="btnDeleteEnquiry_Grid" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Delete"
                                                                Text="" OnCommand="GridDeleteEnquiryClick" CommandArgument="Delete" CommandName='<%# Eval("ID")%>'
                                                                CausesValidation="false" OnClientClick="return confirm('Are you sure you want to delete this WW Wages entry?');">
                                                            </asp:LinkButton>
                                                        </td>
                                                    </tr>
                                                </ItemTemplate>
                                                <FooterTemplate></table></FooterTemplate>
                                            </asp:Repeater>
                                        </div>
                                    </div>
                                    <!-- table End -->

                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                    <!-- end panel -->
                </div>
                <!-- end col-12 -->
            </div>
            <!-- end row -->
        </section>
    </div>

    <style type="text/css">
        /* the list has many columns - keep it inside the panel and scroll sideways instead of breaking the layout */
        .ww-table-wrap { width: 100%; overflow-x: auto; margin-top: 15px; }
        .ww-table-wrap .dataTables_wrapper { min-width: 100%; }
        #example { width: 100% !important; }
        #example th, #example td { white-space: nowrap; padding: 8px 10px; font-size: 13px; vertical-align: middle; }
        #example th { padding-right: 24px; } /* room for the sort arrow */
    </style>

    <script src="assets/js/master_list_jquery.min.js"></script>
    <script src="assets/js/master_list_jquery-ui.min.js"></script>
    <link href="assets/css/master_list_jquery-ui.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript">
        $(document).ready(function () {
            $('#example').dataTable();
        });
    </script>
    <script type="text/javascript">
        function SaveMsgAlert(msg) {
            alert(msg);
        }

        // ---- control ids ----
        var IDS = {
            gross: '<%= txtGross.ClientID %>',
            wage50: '<%= txtWage50.ClientID %>', hra: '<%= txtHRA.ClientID %>',
            other: '<%= txtOther.ClientID %>', conv: '<%= txtConv.ClientID %>', grossA: '<%= txtGrossA.ClientID %>',
            erPF: '<%= txtErPF.ClientID %>', erESI: '<%= txtErESI.ClientID %>', erBonus: '<%= txtErBonus.ClientID %>',
            spin: '<%= txtSpin.ClientID %>', attn: '<%= txtAttn.ClientID %>',
            erFood: '<%= txtErFood.ClientID %>', erAmen: '<%= txtErAmen.ClientID %>',
            totalB: '<%= txtTotalB.ClientID %>', grossCTC: '<%= txtGrossCTC.ClientID %>',
            eePF: '<%= txtEePF.ClientID %>', eeESI: '<%= txtEeESI.ClientID %>',
            eeFood: '<%= txtEeFood.ClientID %>', eeAmen: '<%= txtEeAmen.ClientID %>', totalD: '<%= txtTotalD.ClientID %>',
            takeDay: '<%= txtTakeDay.ClientID %>', takeDayIncl: '<%= txtTakeDayIncl.ClientID %>',
            takeMonth: '<%= txtTakeMonth.ClientID %>', takeMonthIncl: '<%= txtTakeMonthIncl.ClientID %>',
            actualCTC: '<%= txtActualCTC.ClientID %>'
        };
        var WORK_DAYS = 26;

        function gv(k) {
            var x = parseFloat(document.getElementById(IDS[k]).value);
            return (isNaN(x) || x < 0) ? 0 : x;
        }
        // whole rupee (.5 and above goes up) e.g. 144.72 -> 145
        function sv0(k, val) {
            var r = val < 0 ? -Math.round(-val + 1e-9) : Math.round(val + 1e-9);
            document.getElementById(IDS[k]).value = r.toFixed(0);
        }
        function sv(k, val) { document.getElementById(IDS[k]).value = (Math.round((val + 1e-9) * 100) / 100).toFixed(2); }

        // same rules as the server (and the Excel sheet): full precision, shown with 2 decimals
        function CalcAll() {
            var g = gv('gross');
            var wage = g * 0.50, hra = g * 0.30, oth = g * 0.10, conv = g * 0.10;
            var grossA = wage + hra + oth + conv;

            var erPF = wage * 0.12, erESI = wage * 0.0325, erBonus = wage * 0.0833;
            var spin = gv('spin'), attn = gv('attn'), erFood = gv('erFood'), erAmen = gv('erAmen');
            var totalB = erPF + erESI + erBonus + spin + attn + erFood + erAmen;
            var grossCTC = grossA + totalB;

            var eePF = wage * 0.12, eeESI = wage * 0.0075;
            var eeFood = gv('eeFood'), eeAmen = gv('eeAmen');
            var totalD = eePF + eeESI + eeFood + eeAmen;

            var takeDay = grossA - totalD;
            var takeDayIncl = takeDay + attn;

            sv('wage50', wage); sv('hra', hra); sv('other', oth); sv('conv', conv); sv('grossA', grossA);
            sv('erPF', erPF); sv('erESI', erESI); sv('erBonus', erBonus);
            sv('totalB', totalB); sv('grossCTC', grossCTC);
            sv('eePF', eePF); sv('eeESI', eeESI); sv('totalD', totalD);
            sv0('takeDay', takeDay); sv0('takeDayIncl', takeDayIncl);
            sv0('takeMonth', takeDay * WORK_DAYS); sv0('takeMonthIncl', takeDayIncl * WORK_DAYS);
            sv0('actualCTC', grossCTC - totalD);
        }
    </script>
    <script type="text/javascript">
        //On UpdatePanel Refresh
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        if (prm != null) {
            prm.add_endRequest(function (sender, e) {
                if (sender._postBackSettings.panelsToUpdate != null) {
                    $('.select2').select2();
                    $('#example').dataTable();
                }
            });
        };
    </script>
</asp:Content>
