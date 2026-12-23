<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Emp_OT_Convert.aspx.cs" Inherits="HR_OT_Emp_OT_Convert" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script src="assets/js/master_list_jquery.min.js"></script>
    <script src="assets/js/master_list_jquery-ui.min.js"></script>
    <link href="assets/css/master_list_jquery-ui.css" rel="stylesheet" type="text/css" />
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
                    $('.datepicker').datepicker({
                        format: "dd/mm/yyyy",
                        autoclose: true
                    });
                }
            });
        };
</script>
    <script type="text/javascript">
        function ProgressBarShow() {
            $('#Download_loader').show();
        }
</script>

    <script type="text/javascript">
        function ProgressBarHide() {
            $('#Download_loader').hide();
        }
</script>
    <!-- begin #content -->
    <div id="content" class="content-wrapper">
        <section class="content">
            <!-- begin breadcrumb -->
            <ol class="breadcrumb pull-right">
                <li><a href="javascript:;">OT Hours</a></li>
                <li class="active">OT Convertion</li>
            </ol>
            <!-- end breadcrumb -->
            <!-- begin page-header -->
            <h1 class="page-header">OT Convertion</h1>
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
                                                <div class="from-group">
                                                    <label class="control-label">From Date</label>
                                                    <asp:TextBox ID="txtfromdate" runat="server" CssClass="form-control datepicker"></asp:TextBox>

                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="from-group">
                                                    <label class="control-label">To Date</label>
                                                    <asp:TextBox ID="txttodate" runat="server" CssClass="form-control datepicker"></asp:TextBox> 
                                                </div>
                                            </div>
                                            
                                            <!-- end col-4 -->

                                            <!-- begin col-4 --> 
                                            <!-- begin col-4 -->
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <br />
                                                    <asp:Button runat="server" ID="btnSearch" Text="Convert OT"
                                                        ValidationGroup="Validate_Field" class="btn btn-success"
                                                        OnClick="btnSearch_Click"  OnClientClick="ProgressBarShow();"/>


                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <br />
                                                    <asp:Button runat="server" ID="btnconvert_Attn" Text="Convert Attendance"
                                                        ValidationGroup="Validate_Field" class="btn btn-success"
                                                        OnClick="Convert_to_IF"  OnClientClick="ProgressBarShow();"/>


                                                </div>
                                            </div>
                                            <!-- end col-4 -->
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
                                                                    <%--<th>MachineID</th>--%>
                                                                    <th>TokenNo</th>
                                                                    <th>EmpName</th> 
                                                                    <th>Department</th>
                                                                    <th>InTime</th>
                                                                    <th>OutTime</th>
                                                                    <th>OTHrs</th>
                                                                    <th>TranDate</th> 
                                                                </tr>
                                                            </thead>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <tr>
                                                            <%--<td><%# Eval("MachineID")%></td>--%>
                                                            <td><%# Eval("TokenNo")%></td>
                                                            <td><%# Eval("EmpName")%></td>
                                                            <td><%# Eval("Dept")%></td>
                                                            <td><%# Eval("InTime")%></td>
                                                            <td><%# Eval("OutTime")%></td> 
                                                            <td><%# Eval("OTHrs")%></td>
                                                            <td><%# Eval("TranDate")%></td> 
                                                        </tr>
                                                    </ItemTemplate>
                                                    <FooterTemplate></table></FooterTemplate>
                                                </asp:Repeater>
                                            </div>
                                        </div>
                                        <!-- table End -->

                                    </div>
                                     <div id="Download_loader" style="display: none" />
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


