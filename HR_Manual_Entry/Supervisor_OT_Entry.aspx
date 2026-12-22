<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Supervisor_OT_Entry.aspx.cs" Inherits="Supervisor_OT_Entry" Title="" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script src="assets/js/master_list_jquery.min.js"></script>
    <script src="assets/js/master_list_jquery-ui.min.js"></script>
    <link href="assets/css/master_list_jquery-ui.css" rel="stylesheet" type="text/css" />
    <script>
        $(document).ready(function () {
            $('#example').dataTable();
            $('.datepicker').datepicker({
                format: "dd/mm/yyyy",
                autoclose: true
            });
        });
    </script>
    <script type="text/javascript">
        //On UpdatePanel Refresh
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        if (prm != null) {
            prm.add_endRequest(function (sender, e) {
                if (sender._postBackSettings.panelsToUpdate != null) {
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
            <!-- begin breadcrumb -->
            <ol class="breadcrumb pull-right">
                <li><a href="javascript:;">Supervisor OT Entry</a></li>
                <li class="active">Supervisor OT Entry</li>
            </ol>
            <!-- end breadcrumb -->
            <!-- begin page-header -->
            <h1 class="page-header">Supervisor OT Entry</h1>
            <asp:Label ID="lblErr" runat="server" Style="font-size: x-large; color: red"></asp:Label>
            <!-- end page-header -->

            <!-- begin row -->
            <div class="row">
                <!-- begin col-12 -->
                <div class="col-md-12">
                    <!-- begin panel -->
                    <div class="panel panel-inverse">

                        <div class="panel-body">
                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                <ContentTemplate>
                                    <div class="form-group">
                                        <div class="row">
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label for="exampleInputName">Employee No</label>
                                                    <asp:DropDownList ID="ddlempno" runat="server" AutoPostBack="true" class="form-control select2" OnSelectedIndexChanged="ddlempno_SelectedIndexChanged">
                                                        <asp:ListItem Value="0" Text="-Select-"></asp:ListItem>
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ControlToValidate="ddlempno" InitialValue="-Select-" Display="Dynamic" ValidationGroup="Item_Validate_Field"
                                                        class="text-danger" ID="RequiredFieldValidator" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                    </asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label for="exampleInputName">Employee Name</label>
                                                    <asp:TextBox ID="txtempname" MaxLength="20" class="form-control" Enabled="false" AutoComplete="off" runat="server"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ControlToValidate="txtempname" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator1" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                    </asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label for="exampleInputName">Date</label>
                                                    <asp:TextBox ID="txtDate" MaxLength="10" class="form-control datepicker" AutoComplete="off" runat="server"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ControlToValidate="txtDate" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator2" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                    </asp:RequiredFieldValidator>
                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterMode="ValidChars" FilterType="Custom,Numbers"
                                                        TargetControlID="txtDate" ValidChars="0123456789/">
                                                    </cc1:FilteredTextBoxExtender>
                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label for="exampleInputName">OT Hours</label>
                                                    <asp:TextBox ID="txtothrs" MaxLength="5" class="form-control" AutoComplete="off" runat="server"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ControlToValidate="txtothrs" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator3" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                    </asp:RequiredFieldValidator>
                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterMode="ValidChars" FilterType="Custom,Numbers"
                                                        TargetControlID="txtothrs" ValidChars="0123456789.">
                                                    </cc1:FilteredTextBoxExtender>
                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label for="exampleInputName">ShiftName</label>
                                                    <asp:DropDownList ID="ddlshiftname" runat="server" class="form-control select2">
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ControlToValidate="ddlshiftname" InitialValue="-Select-" Display="Dynamic" ValidationGroup="Item_Validate_Field"
                                                        class="text-danger" ID="RequiredFieldValidator4" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                    </asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                        </div>
                                        <!-- begin row -->
                                        <div class="row text-center">
                                            <div class="col-md-12 ">
                                                <div class="form-group">
                                                    <br />
                                                    <asp:Button runat="server" ID="btnSave" Text="Save" class="btn btn-success"
                                                        OnClick="btnSave_Click" />
                                                    <asp:Button runat="server" ID="btnClear" Text="Clear" class="btn btn-danger"
                                                        OnClick="btnClear_Click" />
                                                </div>
                                            </div>
                                        </div>
                                        <!-- end row -->

                                        <div class="row">
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label for="exampleInputName">From Date</label>
                                                    <asp:TextBox ID="txtfromdate" MaxLength="20" class="form-control datepicker" AutoComplete="off" runat="server"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ControlToValidate="txtfromdate" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator5" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                    </asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label for="exampleInputName">To Date</label>
                                                    <asp:TextBox ID="txttodate" MaxLength="20" class="form-control datepicker" AutoComplete="off" runat="server"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ControlToValidate="txttodate" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator6" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                    </asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <br />
                                                    <asp:Button runat="server" ID="btnExcelDownLoad" class="btn btn-primary"
                                                        Text="Download" OnClick="btnExcelDownLoad_Click" />
                                                </div>
                                            </div>

                                        </div>



                                        <!-- table start -->
                                        <div class="col-md-12">
                                            <div class="row">
                                                <asp:Repeater ID="Repeater1" runat="server" EnableViewState="false">
                                                    <HeaderTemplate>
                                                        <table id="example" class="display table table-hover table-bordered">
                                                            <thead>
                                                                <tr>
                                                                    <th>Employee No</th>
                                                                    <th>Employee Name</th>
                                                                    <th>Date</th>
                                                                    <th>OT Hrs</th>
                                                                    <th>ShiftName</th>
                                                                    <th>Mode</th>
                                                                </tr>
                                                            </thead>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <tr>
                                                            <td><%# Eval("TokenNo")%></td>
                                                            <td><%# Eval("EmpName")%></td>
                                                            <td><%# Eval("TranDate")%></td>
                                                            <td><%# Eval("OTHrs")%></td>
                                                            <td><%# Eval("ShiftName")%></td>
                                                            <td>
                                                                <asp:LinkButton ID="btnEditIssueEntry_Grid" class="btn btn-primary btn-sm fa fa-pencil" runat="server" ToolTip="Edit"
                                                                    Text="" OnCommand="GridEditEntryClick" CommandArgument="Edit" CommandName='<%# Eval("id")%>'>
                                                                </asp:LinkButton>

                                                                <asp:LinkButton ID="btnDeleteEnquiry_Grid" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Delete"
                                                                    Text="" OnCommand="btnDeleteEnquiry_Grid_Command" CommandArgument="Delete" CommandName='<%# Eval("id")%>'
                                                                    CausesValidation="true" OnClientClick="return confirm('Are you sure you want to delete this OT details?');">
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

                                </ContentTemplate>
                                <Triggers>
                                    <asp:PostBackTrigger ControlID="btnExcelDownLoad" />
                                </Triggers>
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
    <!-- end #content -->






</asp:Content>
