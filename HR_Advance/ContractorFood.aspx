<%@ Page Title="Contractor Food Deduction" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="ContractorFood.aspx.cs" Inherits="HR_Advance_ContractorFood" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <style>
    .act-btn { display: inline-flex; align-items: center; justify-content: center; width: 36px; height: 36px;
               border-radius: 50%; text-decoration: none !important; cursor: pointer; margin-right: 8px;
               transition: all .18s ease; line-height: 0; }
    .act-btn svg { display: block; }
    .act-edit { background: #e8f0fe; color: #2f6fed !important; }
    .act-edit:hover { background: #2f6fed; color: #fff !important; box-shadow: 0 4px 10px rgba(47,111,237,.40); transform: translateY(-2px); }
    .act-delete { background: #fdeceb; color: #e0483b !important; }
    .act-delete:hover { background: #e0483b; color: #fff !important; box-shadow: 0 4px 10px rgba(224,72,59,.40); transform: translateY(-2px); }
    #example { border-collapse: separate; border-spacing: 0; width: 100%; }
    #example thead th { background: #f6f8fa; color: #5b6770; font-size: 12px; text-transform: uppercase;
                        letter-spacing: .04em; font-weight: 700; border-bottom: 2px solid #e3e8ee !important; padding: 12px 10px; }
    #example tbody td { padding: 12px 10px; vertical-align: middle; border-top: 1px solid #eef1f4; font-size: 13px; }
    #example tbody tr:hover { background: #f9fbfd; }
    .chip { display: inline-block; padding: 3px 12px; border-radius: 12px; font-size: 12px; font-weight: 600; }
    .chip-ok { background: #e6f6ee; color: #0b8a4b; }
    .chip-no { background: #fdecea; color: #c0392b; }
    .chip-wait { background: #fff4e0; color: #b26a00; }
</style>
    <script type="text/javascript">
        function SaveMsgAlert(msg) {
            alert(msg);
        }
    </script>

    <script src="assets/js/master_list_jquery.min.js"></script>
    <script src="assets/js/master_list_jquery-ui.min.js"></script>
    <link href="assets/css/master_list_jquery-ui.css" rel="stylesheet" type="text/css" />
    <style>
        .rbl-canteen input { margin: 0 5px 0 15px; }
        .rbl-canteen label { font-weight: normal; margin-right: 10px; }
    </style>
    <script>
        $(document).ready(function () {
            $('#example').dataTable();
        });
    </script>

    <script type="text/javascript">
        //On UpdatePanel Refresh
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        if (prm != null) {
            prm.add_endRequest(function (sender, e) {
                if (sender._postBackSettings.panelsToUpdate != null) {
                    $('#example').dataTable();
                    $('.select2').select2();
                    $('.datepicker').datepicker({
                        format: "dd/mm/yyyy",
                        autoclose: true
                    });
                }
            });
        };
    </script>

    <!-- begin #content -->
    <div id="content" class="content-wrapper">
        <section class="content">
            <ol class="breadcrumb pull-right">
                <li><a href="javascript:;">Manual Entry</a></li>
                <li class="active">Contractor Food Deduction</li>
            </ol>
            <h1 class="page-header">Contractor Food Deduction</h1>

            <div class="row">
                <div class="col-md-12">
                    <div class="panel panel-inverse">
                        <div class="panel-body">
                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                <ContentTemplate>
                                    <asp:HiddenField runat="server" ID="hfEditID" />
                                    <div class="form-group">

                                        <div class="row">
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Grade Type</label>
                                                    <asp:DropDownList runat="server" ID="ddlWagesType" class="form-control select2" Style="width: 100%;"
                                                        AutoPostBack="true" OnSelectedIndexChanged="ddlWagesType_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Existing Code</label>
                                                    <asp:DropDownList runat="server" ID="ddlExistingCode" class="form-control select2" Style="width: 100%;"
                                                        AutoPostBack="true" OnSelectedIndexChanged="ddlExistingCode_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Employee Name</label>
                                                    <asp:Label runat="server" ID="txtEmpName" class="form-control" BackColor="#F3F3F3"></asp:Label>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Emp No (Machine ID)</label>
                                                    <asp:Label runat="server" ID="txtTokenNo" class="form-control" BackColor="#F3F3F3"></asp:Label>
                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>DOJ</label>
                                                    <asp:Label runat="server" ID="txtDOJ" class="form-control" BackColor="#F3F3F3"></asp:Label>
                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Salary</label>
                                                    <asp:Label runat="server" ID="txtBasicSal" class="form-control" BackColor="#F3F3F3"></asp:Label>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Transfer Date</label>
                                                    <asp:Label runat="server" ID="txtTransDate" class="form-control" BackColor="#F3F3F3"></asp:Label>
                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Canteen Type</label>
                                                    <asp:DropDownList runat="server" ID="ddlCanteenType" class="form-control select2" Style="width: 100%;"
                                                        AutoPostBack="true" OnSelectedIndexChanged="ddlCanteenType_SelectedIndexChanged">
                                                        <asp:ListItem Value="Company" Selected="True">Company</asp:ListItem>
                                                        <asp:ListItem Value="Contractor">Contractor</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <%-- Contractor Name shows only when Canteen Type = Contractor --%>
                                            <asp:Panel runat="server" ID="pnlContractor" Visible="false" CssClass="col-md-3">
                                                <div class="form-group">
                                                    <label>Contractor Name</label>
                                                    <asp:DropDownList runat="server" ID="ddlContractor" class="form-control select2" Style="width: 100%;">
                                                    </asp:DropDownList>
                                                </div>
                                            </asp:Panel>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Month</label>
                                                    <asp:DropDownList runat="server" ID="ddlMonth" class="form-control select2" Style="width: 100%;">
                                                        <asp:ListItem Value="-Select-">-Select-</asp:ListItem>
                                                        <asp:ListItem Value="January">January</asp:ListItem>
                                                        <asp:ListItem Value="February">February</asp:ListItem>
                                                        <asp:ListItem Value="March">March</asp:ListItem>
                                                        <asp:ListItem Value="April">April</asp:ListItem>
                                                        <asp:ListItem Value="May">May</asp:ListItem>
                                                        <asp:ListItem Value="June">June</asp:ListItem>
                                                        <asp:ListItem Value="July">July</asp:ListItem>
                                                        <asp:ListItem Value="August">August</asp:ListItem>
                                                        <asp:ListItem Value="September">September</asp:ListItem>
                                                        <asp:ListItem Value="October">October</asp:ListItem>
                                                        <asp:ListItem Value="November">November</asp:ListItem>
                                                        <asp:ListItem Value="December">December</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Year</label>
                                                    <asp:DropDownList runat="server" ID="ddlYear" class="form-control select2" Style="width: 100%;">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Canteen Amount</label>
                                                    <asp:TextBox runat="server" ID="txtCanteenAmt" class="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-md-4"></div>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <br />
                                                    <asp:Button runat="server" ID="btnSave" Text="Save" class="btn btn-success" OnClick="btnSave_Click" />
                                                    <asp:Button runat="server" ID="btnClear" Text="Clear" class="btn btn-danger" OnClick="btnClear_Click" />
                                                </div>
                                            </div>
                                            <div class="col-md-4"></div>
                                        </div>

                                        <div class="col-md-12">
                                            <div class="row">
                                                <asp:Repeater ID="Repeater1" runat="server" EnableViewState="false">
                                                    <HeaderTemplate>
                                                        <table id="example" class="display table">
                                                            <thead>
                                                                <tr>
                                                                    <th>EmpNo</th>
                                                                    <th>TransDate</th>
                                                                    <th>Canteen</th>
                                                                    <th>Contractor</th>
                                                                    <th>Month</th>
                                                                    <th>Year</th>
                                                                    <th>CanteenAmt</th>
                                                                    <th>Status</th>
                                                                    <th>Mode</th>
                                                                </tr>
                                                            </thead>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <tr>
                                                            <td><%# Eval("EmpNo")%></td>
                                                            <td><%# Eval("Trans")%></td>
                                                            <td><%# Eval("CanteenType")%></td>
                                                            <td><%# Eval("ContractorName")%></td>
                                                            <td><%# Eval("CanteenMonth")%></td>
                                                            <td><%# Eval("CanteenYear")%></td>
                                                            <td><%# Eval("CanteenAmt")%></td>
                                                           <td>
    <span class="chip <%# Eval("StatusCode").ToString() == "1" ? "chip-ok" : (Eval("StatusCode").ToString() == "-1" ? "chip-no" : "chip-wait") %>"><%# Eval("StatusCode").ToString() == "-1" ? "Cancelled" : Eval("Status") %></span>
</td>
<td style="white-space: nowrap;">
    <asp:LinkButton ID="btnEditEnquiry_Grid" runat="server" CssClass="act-btn act-edit" ToolTip="Edit"
        Text='<svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><path d="M12 20h9"/><path d="M16.5 3.5a2.121 2.121 0 0 1 3 3L7 19l-4 1 1-4L16.5 3.5z"/></svg>'
        OnCommand="GridEditEnquiryClick" CommandArgument='<%# Eval("ID")%>' CommandName="Edit"
        Visible='<%# Eval("StatusCode").ToString() == "0" %>' CausesValidation="false">
    </asp:LinkButton>
    <asp:LinkButton ID="btnDeleteEnquiry_Grid" runat="server" CssClass="act-btn act-delete" ToolTip="Delete"
        Text='<svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><polyline points="3 6 5 6 21 6"/><path d="M19 6l-1 14a2 2 0 0 1-2 2H8a2 2 0 0 1-2-2L5 6"/><path d="M10 11v6"/><path d="M14 11v6"/><path d="M9 6V4a1 1 0 0 1 1-1h4a1 1 0 0 1 1 1v2"/></svg>'
        OnCommand="GridDeleteEnquiryClick" CommandArgument='<%# Eval("ID")%>' CommandName="Delete"
        Visible='<%# Eval("StatusCode").ToString() == "0" %>' CausesValidation="false"
        OnClientClick="return confirm('Are you sure you want to delete this entry?');">
    </asp:LinkButton>
</td>
                                                        </tr>
                                                    </ItemTemplate>
                                                    <FooterTemplate></table></FooterTemplate>
                                                </asp:Repeater>
                                            </div>
                                        </div>
                                    </div>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:PostBackTrigger ControlID="btnSave" />
                                </Triggers>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </div>
</asp:Content>
