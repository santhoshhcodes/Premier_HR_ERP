<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Mst_Emp_Classification_Changed.aspx.cs" Inherits="Mst_Emp_Classification_Changed" Title="" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script src="assets/js/master_list_jquery.min.js"></script>
    <script src="assets/js/master_list_jquery-ui.min.js"></script>
    <link href="assets/css/master_list_jquery-ui.css" rel="stylesheet" type="text/css" />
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
    <div class="content-wrapper">
        <asp:UpdatePanel ID="UpdatePanel5" runat="server">
            <ContentTemplate>
                <ol class="breadcrumb pull-right">
                    <li><a href="javascript:;">Master</a></li>
                    <li class="active">Employee Openning Leave Update</li>
                </ol>

                <section class="content-header">
                    <h1><i class=" text-primary"></i>Employee Openning Leave Update</h1>
                </section>
                <section class="content">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel panel-inverse">
                                <div class="panel-body">
                                    <div class="row">

                                         <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Employee No</label>
                                                <asp:DropDownList runat="server" ID="ddlEmpName" class="form-control select2" AutoPostBack="true"
                                                    OnSelectedIndexChanged="ddlEmpName_SelectedIndexChanged">                         
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>Employee Type</label>
                                                <asp:DropDownList runat="server" ID="ddlEmpType" class="form-control select2">
                                                    <asp:ListItem Value="Trainee">Trainee</asp:ListItem>
                                                    <asp:ListItem Value="On-Roll">On-Roll</asp:ListItem>
                                                    <asp:ListItem Value="Probation">Probation</asp:ListItem>                                                    
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>Leave Type</label>
                                                <asp:DropDownList runat="server" ID="ddlLeaveType" class="form-control select2">
                                                    <asp:ListItem Value="Casual Leave">Casual Leave</asp:ListItem>
                                                    <asp:ListItem Value="Earned Leave">Earned Leave</asp:ListItem>
                                                </asp:DropDownList>                                                
                                            </div>
                                        </div>

                                        <div class="col-md-2" runat="server" id="divComm">
                                            <div class="form-group">
                                                <label>No Of Days</label>
                                                <asp:TextBox runat="server" ID="txtNoOfDays" class="form-control" Text="0.00"></asp:TextBox>
                                                <asp:RequiredFieldValidator ControlToValidate="txtNoOfDays" Display="Dynamic" ValidationGroup="Validate_Field"
                                                    class="form_error" ID="RequiredFieldValidator3" runat="server" EnableClientScript="true"
                                                    ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterMode="ValidChars"
                                                    FilterType="Custom,Numbers" TargetControlID="txtNoOfDays" ValidChars="0123456789.">
                                                </cc1:FilteredTextBoxExtender>
                                            </div>
                                        </div>
                                    
                                        <div class="col-md-2" runat="server" style="padding-top:1.8%">
                                            <div class="form-group">
                                                <asp:Button runat="server" ID="btnSave" Text="Save" class="btn btn-success"
                                                    ValidationGroup="Validate_Field" OnClick="btnSave_Click" />
                                                <asp:Button runat="server" ID="btnClear" Text="Clear" class="btn btn-danger"
                                                    OnClick="btnClear_Click" />
                                            </div>
                                        </div>                                      
                                    </div>
                                    
                                    <div class="col-md-12">
                                        <div class="row">
                                            <asp:Repeater ID="Repeater1" runat="server" EnableViewState="false">
                                                <HeaderTemplate>
                                                    <table id="example" class="display table">
                                                        <thead>
                                                            <tr>
                                                                <th>Employee_Type</th>
                                                                <th>Leave_Type</th>
                                                                <th>NoOfDays</th>
                                                                <th>Mode</th>
                                                            </tr>
                                                        </thead>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <tr>
                                                        <td><%# Eval("EmpType")%></td>
                                                        <td><%# Eval("LeaveType")%></td>
                                                        <td><%# Eval("NoOfDays")%></td>
                                                        <td>
                                                            <asp:LinkButton ID="btnEditEnquiry_Grid" class="btn btn-success btn-sm fa fa-pencil" runat="server" ToolTip="Edit"
                                                                Text="" OnCommand="GridEditEnquiryClick" CommandArgument='<%# Eval("LeaveType")%>' CommandName='<%# Eval("EmpType")%>'>
                                                            </asp:LinkButton>
                                                            <asp:LinkButton ID="btnDeleteEnquiry_Grid" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Delete"
                                                                Text="" OnCommand="GridDeleteEnquiryClick" CommandArgument='<%# Eval("LeaveType")%>' CommandName='<%# Eval("EmpType")%>'
                                                                CausesValidation="true" OnClientClick="return confirm('Are you sure you want to delete this Agent details?');">
                                                            </asp:LinkButton>
                                                        </td>

                                                    </tr>
                                                </ItemTemplate>
                                                <FooterTemplate></table></FooterTemplate>
                                            </asp:Repeater>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </section>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>

