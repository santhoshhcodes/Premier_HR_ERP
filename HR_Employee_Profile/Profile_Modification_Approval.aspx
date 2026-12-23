<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Profile_Modification_Approval.aspx.cs" Inherits="HR_BasicWages_SalaryApprove" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script>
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
                    $('#example').dataTable();
                    $('.select2').select2();
                }
            });
        };
</script>

    <!-- begin #content -->
    <div id="content" class="content-wrapper">
        <section class="content">
            <!-- begin breadcrumb -->
            <ol class="breadcrumb pull-right">
                <li><a href="javascript:;">Employee Profile</a></li>
                <li class="active">Modification Approve</li>
            </ol>
            <!-- end breadcrumb -->
            <!-- begin page-header -->
            <h1 class="page-header">Modification Approval</h1>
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
                                    <div class="form-group">
                                        <!-- begin row -->
                                        <div class="row">
                                            <!-- begin col-4 -->
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Wages Type</label>
                                                    <asp:DropDownList runat="server" ID="ddlWages" class="form-control select2" Style="width: 100%;" AutoPostBack="true" OnSelectedIndexChanged="ddlWages_OnSelectedIndexChanged">
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ControlToValidate="ddlWages" InitialValue="-Select-" Display="Dynamic" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator1" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                               </asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                            <!-- end col-4 -->
                                            <!-- begin col-4 -->
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Type</label>
                                                    <asp:DropDownList runat="server" ID="ddlType" class="form-control select2" Style="width: 100%;" AutoPostBack="true" OnSelectedIndexChanged="ddlType_OnSelectedIndexChanged" >
                                                        <asp:ListItem Value="-Select-">-Select-</asp:ListItem>
                                                        <asp:ListItem Value="Pending">Pending</asp:ListItem>
                                                        <asp:ListItem Value="Approved">Approved</asp:ListItem>
                                                        <asp:ListItem Value="Cancel">Cancel</asp:ListItem>
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ControlToValidate="ddlType" InitialValue="-Select-" Display="Dynamic" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator2" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                               </asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                            <!-- end col-4 -->
                                        </div>
                                        <!-- end row -->
                                        <!-- table start -->
                                        <asp:Panel runat="server" ID="pnlPending">
                                            <div class="col-md-12">
                                                <div class="row">
                                                    <asp:Repeater ID="Repeater1" runat="server" EnableViewState="false">
                                                        <HeaderTemplate>
                                                            <table id="example" class="display table">
                                                                <thead>
                                                                    <tr>
                                                                        <th>TokenNo</th>
                                                                        <th>EmpName</th>
                                                                        <th>DOB</th>
                                                                        <th>DOJ</th>
                                                                        <th>Department</th>
                                                                        <th>Designation</th> 
                                                                        <th>Mode</th>
                                                                    </tr>
                                                                </thead>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <tr>
                                                                <td><%# Eval("EmpNo")%></td>
                                                                <td><%# Eval("EmpName")%></td>
                                                                <td><%# Eval("DOB")%></td>
                                                                <td><%# Eval("DOJ")%></td>
                                                                <td><%# Eval("Department")%></td>
                                                                <td><%# Eval("Designation")%></td>
                                                                <td>
                                                                    <asp:LinkButton ID="btnApprvEnquiry_Grid" class="btn btn-success btn-sm fa fa-check" runat="server" ToolTip="Approve"
                                                                        Text="" OnCommand="GridApproveEnquiryClick" CommandArgument='<%#Eval("Trans_ID")%>' CommandName='<%#Eval("EmpNo")%>'
                                                                        CausesValidation="true" OnClientClick="return confirm('Are you sure you want to Approve this Employee details?');">
                                     </asp:LinkButton>
                                                                    <asp:LinkButton ID="btnCancelEnquiry_Grid" class="btn btn-danger btn-sm fa fa-times" runat="server" ToolTip="Decline"
                                                                        Text="" OnCommand="GridCancelEnquiryClick" CommandArgument='<%#Eval("Trans_ID")%>' CommandName='<%#Eval("EmpNo")%>'
                                                                        CausesValidation="true" OnClientClick="return confirm('Are you sure you want to Cancel this Employee details?');">
                                     </asp:LinkButton>
                                                                </td>
                                                            </tr>
                                                        </ItemTemplate>
                                                        <FooterTemplate></table></FooterTemplate>
                                                    </asp:Repeater>
                                                </div>
                                            </div>
                                        </asp:Panel>
                                        <!-- table End -->
                                        <asp:Panel runat="server" ID="PnlApproved">
                                            <div class="col-md-12">
                                                <div class="row">
                                                    <asp:Repeater ID="Repeater2" runat="server" EnableViewState="false">
                                                        <HeaderTemplate>
                                                            <table id="example" class="display table">
                                                                <thead>
                                                                    <tr>
                                                                        <th>TokenNo</th>
                                                                        <th>EmpName</th>
                                                                        <th>DOB</th>
                                                                        <th>DOJ</th>
                                                                        <th>Department</th>
                                                                        <th>Designation</th> 
                                                                    </tr>
                                                                </thead>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <tr>
                                                                <td><%# Eval("EmpNo")%></td>
                                                                <td><%# Eval("EmpName")%></td>
                                                                <td><%# Eval("DOB")%></td>
                                                                <td><%# Eval("DOJ")%></td>
                                                                <td><%# Eval("Department")%></td>
                                                                <td><%# Eval("Designation")%></td>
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
                                                                        <th>TokenNo</th>
                                                                        <th>EmpName</th>
                                                                        <th>DOB</th>
                                                                        <th>DOJ</th>
                                                                        <th>Department</th>
                                                                        <th>Designation</th> 
                                                                    </tr>
                                                                </thead>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <tr>
                                                                <td><%# Eval("EmpNo")%></td>
                                                                <td><%# Eval("EmpName")%></td>
                                                                <td><%# Eval("DOB")%></td>
                                                                <td><%# Eval("DOJ")%></td>
                                                                <td><%# Eval("Department")%></td>
                                                                <td><%# Eval("Designation")%></td>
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
                    <!-- end panel -->
                </div>
                <!-- end col-12 -->
            </div>
            <!-- end row -->
        </section>
    </div>
    <!-- end #content -->


</asp:Content>

