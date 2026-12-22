<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="ContractorFood_Approval.aspx.cs" Inherits="HR_Advance_ContractorFood_Approval" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <style>
        /* ---- approval screen look ---- */
        .act-btn { display: inline-flex; align-items: center; justify-content: center; width: 38px; height: 38px;
           border-radius: 50%; font-size: 16px; text-decoration: none !important; cursor: pointer;
           margin-right: 8px; transition: all .18s ease; }
.act-approve { background: #e3f6ec; color: #12a15b !important; }
.act-approve:hover { background: #12a15b; color: #fff !important; box-shadow: 0 4px 10px rgba(18,161,91,.40); transform: translateY(-2px); }
.act-cancel { background: #fdeceb; color: #e0483b !important; }
.act-cancel:hover { background: #e0483b; color: #fff !important; box-shadow: 0 4px 10px rgba(224,72,59,.40); transform: translateY(-2px); }
        #example { border-collapse: separate; border-spacing: 0; width: 100%; }
        #example thead th { background: #f6f8fa; color: #5b6770; font-size: 12px; text-transform: uppercase;
                            letter-spacing: .04em; font-weight: 700; border-bottom: 2px solid #e3e8ee !important; padding: 12px 10px; }
        #example tbody td { padding: 12px 10px; vertical-align: middle; border-top: 1px solid #eef1f4; font-size: 13px; }
        #example tbody tr:hover { background: #f9fbfd; }
        .chip { display: inline-block; padding: 3px 12px; border-radius: 12px; font-size: 12px; font-weight: 600; }
        .chip-ok { background: #e6f6ee; color: #0b8a4b; }
        .chip-no { background: #fdecea; color: #c0392b; }
    </style>

    <script src="assets/js/master_list_jquery-ui.min.js"></script>
    <link href="assets/css/master_list_jquery-ui.css" rel="stylesheet" type="text/css" />
    <script>
        $(document).ready(function () {
            $('#example').dataTable();
            $('.datepicker').datepicker({ format: "dd/mm/yyyy", autoclose: true });
        });
    </script>

    <script type="text/javascript">
        function SaveMsgAlert(msg) {
            alert(msg);
        }
    </script>
    <script type="text/javascript">
        //On UpdatePanel Refresh
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        if (prm != null) {
            prm.add_endRequest(function (sender, e) {
                if (sender._postBackSettings.panelsToUpdate != null) {
                    $('#example').dataTable();
                    $('.select2').select2();
                    $('.datepicker').datepicker({ format: "dd/mm/yyyy", autoclose: true });
                }
            });
        };
    </script>

    <!-- begin #content -->
    <div id="content" class="content-wrapper">
        <section class="content">
            <ol class="breadcrumb pull-right">
                <li><a href="javascript:;">Manual Entry</a></li>
                <li class="active">Contractor Food Deduction Approve</li>
            </ol>
            <h1 class="page-header">Contractor Food Deduction Approve</h1>

            <div class="row">
                <div class="col-md-12">
                    <div class="panel panel-inverse">
                        <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                            <ContentTemplate>
                                <div class="panel-body">
                                    <div class="form-group">
                                        <div class="row">
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Type</label>
                                                    <asp:DropDownList runat="server" ID="ddlType" class="form-control select2" Style="width: 100%;" AutoPostBack="true" OnSelectedIndexChanged="ddlType_OnSelectedIndexChanged">
                                                        <asp:ListItem Value="-Select-">-Select-</asp:ListItem>
                                                        <asp:ListItem Value="Pending">Pending</asp:ListItem>
                                                        <asp:ListItem Value="Approved">Approved</asp:ListItem>
                                                        <asp:ListItem Value="Cancel">Cancel</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                        </div>

                                        <asp:Panel runat="server" ID="pnlPending">
                                            <div class="col-md-12">
                                                <div class="row">
                                                    <asp:Repeater ID="Repeater1" runat="server" EnableViewState="false">
                                                        <HeaderTemplate>
                                                            <table id="example" class="display table">
                                                                <thead>
                                                                    <tr>
                                                                        <th>EmpNo</th>
                                                                        <th>Name</th>
                                                                        <th>Grade</th>
                                                                        <th>DOJ</th>
                                                                        <th>Salary</th>
                                                                        <th>TransDate</th>
                                                                        <th>Canteen</th>
                                                                        <th>Contractor</th>
                                                                        <th>Month</th>
                                                                        <th>Year</th>
                                                                        <th>CanteenAmt</th>
                                                                        <th>Mode</th>
                                                                    </tr>
                                                                </thead>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <tr>
                                                                <td><%# Eval("EmpNo")%></td>
                                                                <td><%# Eval("EmpName")%></td>
                                                                <td><%# Eval("GradeType")%></td>
                                                                <td><%# Eval("DOJ")%></td>
                                                                <td><%# Eval("Salary")%></td>
                                                                <td><%# Eval("Trans")%></td>
                                                                <td><%# Eval("CanteenType")%></td>
                                                                <td><%# Eval("ContractorName")%></td>
                                                                <td><%# Eval("CanteenMonth")%></td>
                                                                <td><%# Eval("CanteenYear")%></td>
                                                                <td><%# Eval("CanteenAmt")%></td>
                                                                <td style="white-space: nowrap;">
                                                                    <asp:LinkButton ID="btnApprvEnquiry_Grid" runat="server" CssClass="act-btn act-approve" ToolTip="Approve"
    Text='<i class="fa fa-thumbs-up"></i>' OnCommand="GridApproveEnquiryClick" CommandArgument='<%#Eval("ID")%>' CommandName='<%#Eval("EmpNo")%>'
    CausesValidation="false" OnClientClick="return confirm('Are you sure you want to Approve this entry?');">
</asp:LinkButton>
<asp:LinkButton ID="btnCancelEnquiry_Grid" runat="server" CssClass="act-btn act-cancel" ToolTip="Cancel"
    Text='<i class="fa fa-ban"></i>' OnCommand="GridCancelEnquiryClick" CommandArgument='<%#Eval("ID")%>' CommandName='<%#Eval("EmpNo")%>'
    CausesValidation="false" OnClientClick="return confirm('Are you sure you want to Cancel this entry?');">
</asp:LinkButton>
                                                                </td>
                                                            </tr>
                                                        </ItemTemplate>
                                                        <FooterTemplate></table></FooterTemplate>
                                                    </asp:Repeater>
                                                </div>
                                            </div>
                                        </asp:Panel>

                                        <asp:Panel runat="server" ID="PnlApproved">
                                            <div class="col-md-12">
                                                <div class="row">
                                                    <asp:Repeater ID="Repeater2" runat="server" EnableViewState="false">
                                                        <HeaderTemplate>
                                                            <table id="example" class="display table">
                                                                <thead>
                                                                    <tr>
                                                                        <th>EmpNo</th>
                                                                        <th>Name</th>
                                                                        <th>TransDate</th>
                                                                        <th>Canteen</th>
                                                                        <th>Contractor</th>
                                                                        <th>Month</th>
                                                                        <th>Year</th>
                                                                        <th>CanteenAmt</th>
                                                                    <th>Status</th>
                                                                    </tr>
                                                                </thead>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <tr>
                                                                <td><%# Eval("EmpNo")%></td>
                                                                <td><%# Eval("EmpName")%></td>
                                                                <td><%# Eval("Trans")%></td>
                                                                <td><%# Eval("CanteenType")%></td>
                                                                <td><%# Eval("ContractorName")%></td>
                                                                <td><%# Eval("CanteenMonth")%></td>
                                                                <td><%# Eval("CanteenYear")%></td>
                                                                <td><%# Eval("CanteenAmt")%></td>
                                                            <td><span class="chip chip-ok">Approved</span></td>
                                                            </tr>
                                                        </ItemTemplate>
                                                        <FooterTemplate></table></FooterTemplate>
                                                    </asp:Repeater>
                                                </div>
                                            </div>
                                        </asp:Panel>

                                        <asp:Panel runat="server" ID="PnlCancel">
                                            <div class="col-md-12">
                                                <div class="row">
                                                    <asp:Repeater ID="Repeater3" runat="server" EnableViewState="false">
                                                        <HeaderTemplate>
                                                            <table id="example" class="display table">
                                                                <thead>
                                                                    <tr>
                                                                        <th>EmpNo</th>
                                                                        <th>Name</th>
                                                                        <th>TransDate</th>
                                                                        <th>Canteen</th>
                                                                        <th>Contractor</th>
                                                                        <th>Month</th>
                                                                        <th>Year</th>
                                                                        <th>CanteenAmt</th>
                                                                    <th>Status</th>
                                                                    </tr>
                                                                </thead>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <tr>
                                                                <td><%# Eval("EmpNo")%></td>
                                                                <td><%# Eval("EmpName")%></td>
                                                                <td><%# Eval("Trans")%></td>
                                                                <td><%# Eval("CanteenType")%></td>
                                                                <td><%# Eval("ContractorName")%></td>
                                                                <td><%# Eval("CanteenMonth")%></td>
                                                                <td><%# Eval("CanteenYear")%></td>
                                                                <td><%# Eval("CanteenAmt")%></td>
                                                            <td><span class="chip chip-no">Cancelled</span></td>
                                                            </tr>
                                                        </ItemTemplate>
                                                        <FooterTemplate></table></FooterTemplate>
                                                    </asp:Repeater>
                                                </div>
                                            </div>
                                        </asp:Panel>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>
        </section>
    </div>
</asp:Content>
