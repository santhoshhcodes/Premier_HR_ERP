<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Settings.aspx.cs" Inherits="admin_master_Settings" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">



    <!-- begin #content -->
    <div id="content" class="content-wrapper">
        <section class="content">
            <!-- begin breadcrumb -->
            <ol class="breadcrumb pull-right">
                <li><a href="javascript:;">Master</a></li>
                <li class="active">Settings</li>
            </ol>
            <!-- end breadcrumb -->
            <!-- begin page-header -->
            <h1 class="page-header">Manual Attendance Day Lock Settings</h1>
            <!-- end page-header -->

            <!-- begin row -->
            <div class="row">
                <!-- begin col-12 -->
                <div class="col-md-12">
                    <!-- begin panel -->
                    <div class="panel panel-inverse">
                        <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                            <ContentTemplate>
                                <div class="panel-body">
                                    <!-- begin row -->
                                    <div class="row">

                                        <div class="col-md-2" runat="server" visible="false">
                                            <div class="form-group">
                                                <asp:HiddenField ID="hiddenid" runat="server" />
                                                <label>Form Name</label>
                                                <asp:DropDownList runat="server" ID="ddlformname" class="form-control select2"
                                                    Style="width: 100%;" AutoPostBack="true">
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>Day Count</label>
                                                <asp:TextBox runat="server" ID="txtdaycount" class="form-control">
                                                </asp:TextBox>
                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterMode="ValidChars"
                                                    FilterType="Custom,Numbers" TargetControlID="txtdaycount" ValidChars="0123456789">
                                                </cc1:FilteredTextBoxExtender>
                                                <asp:RequiredFieldValidator ControlToValidate="txtdaycount" Display="Dynamic" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator4" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <!-- end col-3 -->


                                        <!-- begin col-4 -->
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <br />
                                                <asp:Button runat="server" ID="btnSave" Text="Save" class="btn btn-success" Visible="false"
                                                    ValidationGroup="Validate_Field" OnClick="btnSave_Click" />
                                                <asp:Button runat="server" ID="btnClear" Text="Clear" class="btn btn-danger"
                                                    OnClick="btnClear_Click" />
                                            </div>
                                        </div>

                                    </div>

                                    <div class="box-body no-padding">
                                        <div class="table-responsive mailbox-messages">
                                            <!-- table start -->
                                            <div class="col-md-12" style="padding-top: 15px">
                                                <div class="row">
                                                    <asp:Repeater ID="Repeater1" runat="server" EnableViewState="false">
                                                        <HeaderTemplate>
                                                            <table id="example" class="display table">
                                                                <thead>
                                                                    <tr>
                                                                        <th runat="server" visible="false">Form Name</th>
                                                                        <th>Day Count</th>
                                                                        <th>Mode</th>
                                                                    </tr>
                                                                </thead>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <tr>
                                                                <td runat="server" visible="false"><%# Eval("Form_Name")%></td>
                                                                <td><%# Eval("Day_Count")%></td>

                                                                <td>
                                                                    <asp:LinkButton ID="btnEditEnquiry_Grid" class="btn btn-success btn-sm fa fa-pencil" runat="server" ToolTip="Edit"
                                                                        Text="" OnCommand="btnEditEnquiry_Grid_Command" CommandArgument="Edit" CommandName='<%# Eval("Form_Name")%>'>
                                                                    </asp:LinkButton>
                                                                    <asp:LinkButton ID="btnDeleteEnquiry_Grid" Visible="false" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Delete"
                                                                        Text="" OnCommand="btnDeleteEnquiry_Grid_Command" CommandArgument="Delete" CommandName='<%# Eval("Form_Name")%>'
                                                                        CausesValidation="true" OnClientClick="return confirm('Are you sure you want to delete this AutoMail_ID_Shift details?');">
                                                                    </asp:LinkButton>
                                                                </td>

                                                            </tr>
                                                        </ItemTemplate>
                                                        <FooterTemplate></table></FooterTemplate>
                                                    </asp:Repeater>
                                                </div>
                                            </div>
                                            <!-- table End -->
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                    <!-- end panel -->
                </div>
                <!-- end col-12 -->
            </div>
            <!-- end row -->
        </section>
    </div>
    <!-- end #content -->

    <script type="text/javascript">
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
                    $('.select2').select2();
                    $('#example').dataTable();
                }
            });
        };
    </script>
    <script type="text/javascript">
        function SaveMsgAlert(msg) {
            alert(msg);
        }
    </script>
</asp:Content>

