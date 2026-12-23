<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="HR_RptAttendanceView.aspx.cs" Inherits="HR_Reports_HR_RptAttendanceView" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <!-- begin #content -->
    <div id="content" class="content-wrapper">
        <section class="content">
            <asp:UpdatePanel runat="server" ID="UpdatePanel1">
                <ContentTemplate>
                    <!-- begin breadcrumb -->
                    <ol class="breadcrumb pull-right">
                        <li><a href="javascript:;">Report</a></li>
                        <li class="active">Attendance</li>
                    </ol>
                    <!-- end breadcrumb -->
                    <!-- begin page-header -->
                    <h1 class="page-header">Attendance View</h1>
                    <!-- end page-header -->

                    <!-- begin row -->
                    <div class="row">
                        <!-- begin col-12 -->
                        <div class="col-md-12">
                            <!-- begin panel -->
                            <div class="panel panel-inverse">

                                <div class="panel-body">
                                    <div class="form-group">

                                        <!-- begin row -->
                                        <div class="row">
                                            <!-- begin col-4 -->
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label for="exampleInputName">Employee No / Name</label>
                                                    <asp:DropDownList ID="txtEmp_No_Search" runat="server" class="form-control select2" AutoPostBack="true"
                                                        OnSelectedIndexChanged="txtEmp_No_Search_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                    <asp:DropDownList runat="server" ID="ddlMachineID" class="form-control select2" Style="width: 100%;" AutoPostBack="true" OnSelectedIndexChanged="ddlMachineID_SelectedIndexChanged" Visible="false">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <!-- end col-4 -->
                                            <!-- begin col-4 -->
                                            <div class="col-md-2" runat="server" visible="false">
                                                <div class="form-group">
                                                    <label>Token No</label>
                                                    <asp:DropDownList runat="server" ID="ddlTkno" class="form-control select2" Style="width: 100%;" AutoPostBack="true" OnSelectedIndexChanged="ddlTkno_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <!-- end col-4 -->
                                            <!-- begin col-4 -->
                                            <div class="col-md-4" runat="server" visible="false">
                                                <div class="form-group">
                                                    <label>Emp Name</label>
                                                    <asp:Label runat="server" Enabled="false" ID="txtEmpName" CssClass="form-control"></asp:Label>
                                                </div>
                                            </div>
                                            <!-- end col-4 -->
                                            <!-- begin col-4 -->
                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>From Date</label>
                                                    <asp:TextBox ID="txtFromdate" runat="server" CssClass="form-control datepicker"></asp:TextBox>
                                                </div>
                                            </div>
                                            <!-- end col-4 -->
                                            <!-- begin col-4 -->
                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>To Date</label>
                                                    <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control datepicker"></asp:TextBox>
                                                </div>
                                            </div>
                                            <!-- end col-4 -->
                                        </div>
                                        <!-- begin row -->
                                        <div class="row">
                                            <div class="col-md-4"></div>
                                            <!-- begin col-4 -->
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <br />
                                                    <asp:Button runat="server" ID="btnAttnReport" Text="View" class="btn btn-success" OnClick="btnAttnReport_Click1" />
                                                </div>
                                            </div>
                                            <!-- end col-4 -->
                                            <div class="col-md-4"></div>
                                        </div>
                                        <!-- end row -->
                                        <div class="row">
                                                <!-- table start -->
                                                <div class="col-md-12">
                                                    <div class="row">
                                                        <asp:Repeater ID="Repeater1" runat="server" EnableViewState="true">
                                                            <HeaderTemplate>
                                                                <table id="example" class="display table table-bordered table-hover table-response">
                                                                    <thead>
                                                                        <tr>
                                                                            <th>S.No</th>
                                                                            <th>Days</th>
                                                                            <th>Date</th>
                                                                            <th>Shift</th>
                                                                            <th>IN</th>
                                                                            <th>Lunch Out</th>
                                                                            <th>Lunch In</th>
                                                                            <th>OUT</th>
                                                                            <th>LateHrs</th>
                                                                            <th>EarlyOut</th>
                                                                            <th>Total Hrs</th>
                                                                            <th runat="server" visible="false">Approved Extra Hrs</th>
                                                                            <th runat="server" visible="false">OT Approval</th>
                                                                            <th>Status</th>
                                                                        </tr>
                                                                    </thead>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <tr>
                                                                    <td><%# Container.ItemIndex + 1 %></td>
                                                                    <td><%# Eval("Days")%></td>
                                                                    <td><%# Eval("Date")%></td>
                                                                    <td><%# Eval("Shift")%></td>
                                                                    <td><%# Eval("IN")%></td>
                                                                    <td><%# Eval("LunchIn")%></td>
                                                                    <td><%# Eval("LunchOut")%></td>
                                                                    <td><%# Eval("OUT")%></td>
                                                                    <td><%# Eval("LateHrs")%></td>
                                                                    <td><%# Eval("EarlyOut")%></td>
                                                                    <td><%# Eval("TotalHrs")%></td>
                                                                    <td runat="server" visible="false"><%# Eval("Hrs")%></td>
                                                                    <td runat="server" visible="false"><%# Eval("OTApproval")%></td>
                                                                    <td><%# Eval("Status")%></td>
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
                            <!-- end panel -->
                        </div>
                        <!-- end col-12 -->
                    </div>
                    <!-- end row -->
                </ContentTemplate>
            </asp:UpdatePanel>
        </section>
    </div>
    <!-- end #content -->

    <script type="text/javascript">
        function SaveMsgAlert(msg) {
            alert(msg);
        }
        $('.datepicker').datepicker({
            format: "dd/mm/yyyy",
            autoclose: true
        });
        $('#example').DataTable({
            "paging": false,
            "ordering": false,
            "info": false
        });
    </script>
    <script type="text/javascript">
        //On UpdatePanel Refresh
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        if (prm != null) {
            prm.add_endRequest(function (sender, e) {
                if (sender._postBackSettings.panelsToUpdate != null) {
                    $('.datepicker').datepicker({
                        format: "dd/mm/yyyy",
                        autoclose: true
                    });

                    $('.select2').select2();
                    $('#example').DataTable({
                        "paging": false,
                        "ordering": false,
                        "info": false
                    });
                }
            });
        };
    </script>
</asp:Content>

