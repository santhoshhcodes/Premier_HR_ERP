<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Emp_AppraisalForm_Main.aspx.cs" Inherits="Annual_Appraisal_Form_Emp_AppraisalForm_Main" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="content-wrapper">
        <section class="content">
            <h1 class="page-header">Appraisal Form</h1>
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-body">
                            <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                <ContentTemplate>
                                    <div class="row" runat="server">
                                        <div class="col-md-2">
                                            <asp:Button ID="btnAddNew" class="btn btn-primary btn-block margin-bottom" runat="server" Text="Add New" OnClick="btnAddNew_Click" />
                                        </div>
                                        <!-- /.col -->
                                    </div>
                                    <div class="row">
                                        <div class="box-body">
                                            <div class="table-responsive mailbox-messages">
                                                <asp:Repeater ID="Repeater1" runat="server" EnableViewState="true" OnItemDataBound="Repeater1_OnItemDataBound">
                                                    <HeaderTemplate>
                                                        <table id="example" class="table table-responsive table-bordered table-hover">
                                                            <thead>
                                                                <tr>
                                                                    <th>S.No</th>
                                                                    <th>EmpNo</th>
                                                                    <th>EmpName</th>
                                                                    <th>Designation</th>
                                                                    <th>Assessment Period</th>
                                                                    <th>Status</th>
                                                                    <th>Mode</th>
                                                                </tr>
                                                            </thead>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <tr>
                                                            <td><%# Container.ItemIndex + 1 %></td>
                                                            <%--<td runat="server" visible="false"><%# Eval("Trans_Id")%></td>--%>
                                                            <td runat="server"><%# Eval("EmpNo")%></td>
                                                            <td runat="server"><%# Eval("EmpName")%></td>
                                                            <td runat="server"><%# Eval("Designation")%></td>
                                                            <td runat="server"><%# Eval("Assessment")%></td>
                                                            <td>
                                                                <asp:Label ID="lblStatus" Width="80%" runat="server" class="form-control" Text='<%# Eval("Status") %>'></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:LinkButton ID="btnEditGrid" class="btn btn-success btn-sm fa fa-pencil" runat="server" ToolTip="Edit"
                                                                    Text="" OnCommand="btnEditGrid_Command" CommandArgument='<%# Eval("EmpNo")%>' CommandName='<%# Eval("Assessment")%>'>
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
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </div>
    <script src="/assets/adminlte/components/jquery/dist/jquery.min.js"></script>
    <script src="/assets/lib/jquery-ui-1.12.1/jquery-ui.min.js"></script>
    <script src="/assets/js/loadingoverlay.min.js"></script>

    <script type="text/javascript">
        //On UpdatePanel Refresh
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        if (prm != null) {
            prm.add_endRequest(function (sender, e) {
                if (sender._postBackSettings.panelsToUpdate != null) {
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

