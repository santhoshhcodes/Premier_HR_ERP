<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="AutoMail_ID_Shift.aspx.cs" Inherits="admin_master_AutoMail_ID_Shift" %>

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
                <li class="active">Auto MailID Shift</li>
            </ol>
            <!-- end breadcrumb -->
            <!-- begin page-header -->
            <h1 class="page-header">Auto MailID Shift</h1>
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
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">

                                                <asp:HiddenField ID="hiddenid" runat="server" />
                                                <label>Shift</label>
                                                <asp:DropDownList runat="server" ID="ddlshift" class="form-control select2"
                                                    Style="width: 100%;" AutoPostBack="true">
                                                </asp:DropDownList>
                                                <asp:RequiredFieldValidator ControlToValidate="ddlshift" Display="Dynamic" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator2" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                            </div>
                                        </div>

                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Shift Type</label>
                                                <asp:DropDownList runat="server" ID="ddlshifttype" class="form-control select2"
                                                    Style="width: 100%;" AutoPostBack="true">
                                                    <asp:ListItem Value="--SELECT--" Text="--SELECT--"></asp:ListItem>
                                                    <asp:ListItem Value="GENERAL" Text="GENERAL"></asp:ListItem>
                                                    <asp:ListItem Value="SHIFT" Text="SHIFT"></asp:ListItem>
                                                </asp:DropDownList>

                                                <asp:RequiredFieldValidator ControlToValidate="ddlshifttype" Display="Dynamic" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator3" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                            </div>
                                        </div>

                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>Mail Time</label>
                                                <asp:TextBox runat="server" ID="txtmailtime" class="form-control">
                                                </asp:TextBox>

                                                <asp:RequiredFieldValidator ControlToValidate="txtmailtime" Display="Dynamic" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator4" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                            </div>
                                        </div>

                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>Shift From</label>
                                                <asp:TextBox runat="server" ID="txtshiftfrom" class="form-control">
                                                </asp:TextBox>
                                                <asp:RequiredFieldValidator ControlToValidate="txtshiftfrom" Display="Dynamic" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator1" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                            </div>
                                        </div>

                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>Shift To</label>
                                                <asp:TextBox runat="server" ID="txtshiftto" class="form-control">
                                                </asp:TextBox>

                                                <asp:RequiredFieldValidator ControlToValidate="txtshiftto" Display="Dynamic" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator5" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                            </div>
                                        </div>

                                    </div>

                                    <div class="row">
                                        <!-- begin col-3 -->
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label>To Address</label>
                                                <asp:TextBox runat="server" ID="txttoaddress" class="form-control" Rows="3" TextMode="MultiLine"
                                                    Style="resize: none">
                                                </asp:TextBox>
                                                <asp:RequiredFieldValidator ControlToValidate="txttoaddress" Display="Dynamic"
                                                    ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator6"
                                                    runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <!-- end col-3 -->

                                        <!-- begin col-3 -->
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label>CC Add</label>
                                                <asp:TextBox runat="server" ID="txtccadd" class="form-control" Rows="3" TextMode="MultiLine"
                                                    Style="resize: none">
                                                </asp:TextBox>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <!-- begin col-3 -->
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label>BCC Add</label>
                                                <asp:TextBox runat="server" ID="txtbccadd" class="form-control" Rows="3" TextMode="MultiLine"
                                                    Style="resize: none">
                                                </asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <br />
                                                <asp:Button runat="server" ID="btnSave" Text="Save" class="btn btn-success"
                                                    ValidationGroup="Validate_Field" OnClick="btnSave_Click" />
                                                <asp:Button runat="server" ID="btnClear" Text="Clear" class="btn btn-danger"
                                                    OnClick="btnClear_Click" />
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-md-12">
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
                                                                                <th>Shift</th>
                                                                                <th>Shift_Type</th>
                                                                                <th>Mail_Time</th>
                                                                                <th>Shift_From</th>
                                                                                <th>Shift_To</th>
                                                                                <th>To_Address</th>
                                                                                <th>CC_Address</th>
                                                                                <th>BCC_Address</th>
                                                                                <th>Edit</th>
                                                                            </tr>
                                                                        </thead>
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <tr>
                                                                        <td><%# Eval("Shift")%></td>
                                                                        <td><%# Eval("Shift_Type")%></td>
                                                                        <td><%# Eval("Mail_Time")%></td>
                                                                        <td><%# Eval("Shift_From")%></td>
                                                                        <td><%# Eval("Shift_To")%></td>
                                                                        <td><%# Eval("ToAddress")%></td>
                                                                        <td><%# Eval("CC_Add")%></td>
                                                                        <td><%# Eval("BCC_Add")%></td>
                                                                        <td>
                                                                            <asp:LinkButton ID="btnEditEnquiry_Grid" class="btn btn-success btn-sm fa fa-pencil" runat="server" ToolTip="Edit"
                                                                                Text="" OnCommand="btnEditEnquiry_Grid_Command" CommandArgument="Edit" CommandName='<%# Eval("Shift")%>'>
                                                                            </asp:LinkButton>
                                                                            <asp:LinkButton Visible="false" ID="btnDeleteEnquiry_Grid" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Delete"
                                                                                Text="" OnCommand="btnDeleteEnquiry_Grid_Command" CommandArgument="Delete" CommandName='<%# Eval("Shift")%>'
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

