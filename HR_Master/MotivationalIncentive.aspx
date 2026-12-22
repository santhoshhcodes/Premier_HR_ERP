<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="MotivationalIncentive.aspx.cs" Inherits="HR_MotivationalIncentive" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <!-- begin #content -->
    <div id="content" class="content-wrapper">
        <section class="content">
            <!-- begin breadcrumb -->
            <ol class="breadcrumb pull-right">
                <li><a href="javascript:;">HR Master</a></li>
                <li class="active">Motivational Incentive</li>
            </ol>
            <!-- end breadcrumb -->
            <!-- begin page-header -->
            <h1 class="page-header">Motivational Incentive</h1>
            <!-- end page-header -->

            <!-- begin row -->
            <div class="row">
                <!-- begin col-12 -->
                <div class="col-md-12">
                    <!-- begin panel -->
                    <div class="panel panel-inverse">

                        <div class="panel-body">
                            <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                <ContentTemplate>

                                    <!-- begin row -->
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Grade</label>
                                                <asp:DropDownList runat="server" ID="ddlGrade" class="form-control select2"
                                                    Style="width: 100%;">
                                                </asp:DropDownList>
                                                <asp:RequiredFieldValidator ControlToValidate="ddlGrade" Display="Dynamic" InitialValue="-Select-"
                                                    ValidationGroup="ValidateMotInc_Field" class="form_error" ID="RequiredFieldValidator1" runat="server"
                                                    EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                                <asp:HiddenField runat="server" ID="hfAutotid" />
                                            </div>
                                        </div>

                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>From Days</label>
                                                <asp:TextBox runat="server" ID="txtFromDays" class="form-control" MaxLength="4" Text="0"
                                                    Style="width: 100%;">
                                                </asp:TextBox>
                                                <cc1:FilteredTextBoxExtender ID="ftbFromDays" runat="server" FilterMode="ValidChars"
                                                    FilterType="Custom,Numbers" TargetControlID="txtFromDays" ValidChars="0123456789">
                                                </cc1:FilteredTextBoxExtender>
                                                <asp:RequiredFieldValidator ControlToValidate="txtFromDays" Display="Dynamic"
                                                    ValidationGroup="ValidateMotInc_Field" class="form_error" ID="RequiredFieldValidator2" runat="server"
                                                    EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                            </div>
                                        </div>

                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>To Days</label>
                                                <asp:TextBox runat="server" ID="txtToDays" class="form-control" MaxLength="4" Text="0"
                                                    Style="width: 100%;">
                                                </asp:TextBox>
                                                <cc1:FilteredTextBoxExtender ID="ftbToDays" runat="server" FilterMode="ValidChars"
                                                    FilterType="Custom,Numbers" TargetControlID="txtToDays" ValidChars="0123456789">
                                                </cc1:FilteredTextBoxExtender>
                                                <asp:RequiredFieldValidator ControlToValidate="txtToDays" Display="Dynamic"
                                                    ValidationGroup="ValidateMotInc_Field" class="form_error" ID="RequiredFieldValidator3" runat="server"
                                                    EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                            </div>
                                        </div>

                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Amount</label>
                                                <asp:TextBox runat="server" ID="txtAmount" class="form-control" MaxLength="10" Text="0"
                                                    Style="width: 100%;">
                                                </asp:TextBox>
                                                <cc1:FilteredTextBoxExtender ID="ftbAmount" runat="server" FilterMode="ValidChars"
                                                    FilterType="Custom,Numbers" TargetControlID="txtAmount" ValidChars="0123456789.">
                                                </cc1:FilteredTextBoxExtender>
                                                <asp:RequiredFieldValidator ControlToValidate="txtAmount" Display="Dynamic"
                                                    ValidationGroup="ValidateMotInc_Field" class="form_error" ID="RequiredFieldValidator4" runat="server"
                                                    EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                    </div>
                                    <!-- end row -->

                                    <div class="row">
                                        <div class="col-md-4"></div>
                                        <div class="col-md-8">
                                            <div class="form-group">
                                                <br />
                                                <asp:Button runat="server" ID="btnSave" Text="Save" class="btn btn-success"
                                                    ValidationGroup="ValidateMotInc_Field" OnClick="btnSave_Click" />
                                                <asp:Button runat="server" ID="btnClear" Text="Cancel" class="btn btn-danger"
                                                    CausesValidation="false" OnClick="btnClear_Click" />
                                            </div>
                                        </div>
                                    </div>
                                    <!-- end row -->

                                    <!-- table start -->
                                    <div class="col-md-12">
                                        <div class="row">
                                            <asp:Repeater ID="Repeater1" runat="server" EnableViewState="false">
                                                <HeaderTemplate>
                                                    <table id="example" class="display table">
                                                        <thead>
                                                            <tr>
                                                                <th>S.No</th>
                                                                <th>Grade</th>
                                                                <th>From Days</th>
                                                                <th>To Days</th>
                                                                <th>Amount</th>
                                                                <th>Mode</th>
                                                            </tr>
                                                        </thead>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <tr>
                                                        <td><%# Container.ItemIndex + 1 %></td>
                                                        <td><%# Eval("Grade")%></td>
                                                        <td><%# Eval("FromDays")%></td>
                                                        <td><%# Eval("ToDays")%></td>
                                                        <td><%# Eval("Amount")%></td>
                                                        <td>
                                                            <asp:LinkButton ID="btnEditEnquiry_Grid" class="btn btn-success btn-sm fa fa-pencil" runat="server" ToolTip="Edit"
                                                                Text="" CausesValidation="false" OnCommand="GridEditEnquiryClick" CommandName='<%# Eval("Auto_id")%>'></asp:LinkButton>
                                                            <asp:LinkButton ID="btnDeleteEnquiry_Grid" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Delete"
                                                                Text="" OnCommand="GridDeleteEnquiryClick" CommandName='<%# Eval("Auto_id")%>'
                                                                CausesValidation="false" OnClientClick="return confirm('Are you sure you want to Delete this details?');">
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
