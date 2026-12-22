<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Extra_Hours.aspx.cs" Inherits="Extra_Hours" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

   
     <!-- begin #content -->
    <div id="content" class="content-wrapper">
        <section class="content">
            <!-- begin breadcrumb -->
            <ol class="breadcrumb pull-right">
                <li><a href="javascript:;">OT Hours</a></li>
                <li class="active">OT Hours</li>
            </ol>
            <!-- end breadcrumb -->
            <!-- begin page-header -->
            <h1 class="page-header">Extra Hours</h1>
            <asp:Label ID="lblErr" runat="server" style="font-size:x-large;color:red"></asp:Label>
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
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Choose File</label>
                                                    <asp:FileUpload runat="server" ID="FileUpload" class="form-control" />
                                                </div>
                                            </div>

                                            <div class="col-md-2" runat="server" style="padding-top: 1.8%">
                                                <asp:Button runat="server" ID="btnExcelUpload" class="btn btn-primary"
                                                    Text="Upload" OnClick="btnExcelUpload_Click" />

                                                <asp:Button runat="server" ID="btnExcelDownLoad" class="btn btn-primary"
                                                    Text="Download" OnClick="btnExcelDownLoad_Click" />
                                            </div>
                                        </div>

                                        <div class="row" runat="server" style="padding-top: 1%; padding-bottom: 1%">
                                            <div class="col-md-12">
                                                <asp:Label runat="server" Visible="false"
                                                    Style="font-size: large; font-weight: bold; color: red" ID="lbluploadNewSapNo"
                                                    Text="OT Not Eligible : "></asp:Label>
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
                                                                    <th>S.No</th>
                                                                    <th>TokenNo</th>
                                                                    <th>EmpName</th>
                                                                    <th>Date</th>
                                                                    <th>From Time</th>
                                                                    <th>To Time</th>
                                                                    <th>Total Hours</th>                                              
                                                                </tr>
                                                            </thead>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <tr>
                                                            <td><%# Container.ItemIndex+1 %></td>
                                                            <td><%# Eval("TokenNo")%></td>
                                                            <td><%# Eval("EmpName")%></td>
                                                            <td><%# Eval("ONDutyFromDate")%></td>
                                                            <td><%# Eval("FDate")%></td>
                                                            <td><%# Eval("TDate")%></td>
                                                            <td><%# Eval("Total_hrs")%></td>
                                                            <td runat="server" visible="false">
                                                                <asp:LinkButton ID="btnEditIssueEntry_Grid" class="btn btn-primary btn-sm fa fa-pencil" runat="server" ToolTip="Edit"
                                                                    Text="" OnCommand="btnEditIssueEntry_Grid_Command" CommandArgument="Edit" CommandName='<%# Eval("TokenNo")%>'>
                                                                </asp:LinkButton>

                                                                <asp:LinkButton ID="btnDeleteEnquiry_Grid" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Delete"
                                                                    Text="" OnCommand="btnDeleteEnquiry_Grid_Command" CommandArgument="Delete" CommandName='<%# Eval("TokenNo")%>'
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

                                        <!-- begin row -->
                                        <div class="row">
                                            <div class="col-md-4"></div>
                                            <!-- begin col-4 -->
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <br />
                                                    <%--<asp:Button runat="server" ID="btnView" Text="View" class="btn btn-primary"
                                                        ValidationGroup="Validate_FieldView" OnClick="btnView_Click" Visible="false" />--%>
                                                <%--    <asp:Button runat="server" ID="btnSave" Text="Save" class="btn btn-success"
                                                        OnClick="btnSave_Click" />
                                                    <asp:Button runat="server" ID="btnClear" Text="Clear" class="btn btn-danger"
                                                        OnClick="btnClear_Click" />--%>
                                                </div>
                                            </div>
                                            <!-- end col-4 -->
                                            <div class="col-md-4"></div>
                                        </div>
                                        <!-- end row -->
                                    </div>

                                </ContentTemplate>
                                <Triggers>
                                    <asp:PostBackTrigger ControlID="btnExcelUpload" />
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




</asp:Content>

