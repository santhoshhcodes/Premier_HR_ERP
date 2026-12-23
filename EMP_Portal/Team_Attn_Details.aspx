<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Team_Attn_Details.aspx.cs" Inherits="EMP_Portal_Team_Attn_Details" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        .well1 {
            padding: 15px;
            background: #eeeeee;
            box-shadow: none;
            -webkit-box-shadow: none;
        }

        .LabelColor {
            color: #116dca;
        }

        .BorderStyle {
            border: 1px solid #5f656b;
            color: #020202;
            font-weight: bold;
        }

        .select2 {
            border: 1px solid #5f656b;
            color: #020202;
            font-weight: bold;
        }
    </style>
    <link href="assets/css/master_list_jquery-ui.css" rel="stylesheet" type="text/css" />
    <link href="assets/plugins/ModalPopup/CSS/Popup.css" rel="stylesheet" type="text/css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <!-- begin #content -->
    <div id="content" class="content-wrapper">
        <section class="content">
            <!-- begin breadcrumb -->
            <ol class="breadcrumb pull-right">
                <li><a href="javascript:;">Time Management</a></li>
                <li class="active">My Attendance</li>
            </ol>
            <!-- end breadcrumb -->
            <!-- begin page-header -->
            <h1 class="page-header">My Attendance</h1>
            <!-- end page-header -->

            <!-- begin row -->
            <div class="row">
                <!-- begin col-12 -->
                <div class="col-md-12">
                    <!-- begin panel -->
                    <div class="panel panel-inverse">
                        <div class="panel-body">
                            <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                <ContentTemplate>
                                    <fieldset>
                                        <div class="row">
                                            <div class="col-md-12">
                                                <div class="row">
                                                    <div class="col-md-3">
                                                        <div class="form-group">
                                                            <label for="exampleInputName">Employee No</label>
                                                            <asp:DropDownList ID="txtEmp_No_Search" runat="server" class="form-control select2">
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>

                                                    <div class="col-md-3" runat="server" visible="false">
                                                        <div class="form-group">
                                                            <label>From Date</label>
                                                            <asp:TextBox runat="server" ID="txtfromDate" class="form-control datepicker">
                                                        </asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div class="col-md-3">
                                                        <div class="form-group">
                                                            <label>Month</label>
                                                            <asp:DropDownList runat="server" ID="ddlMonth" class="form-control select2"
                                                                Style="width: 100%;">
                                                                <asp:ListItem Value="-Select-">-Select-</asp:ListItem>
                                                                <asp:ListItem Value="January">January</asp:ListItem>
                                                                <asp:ListItem Value="February">February</asp:ListItem>
                                                                <asp:ListItem Value="March">March</asp:ListItem>
                                                                <asp:ListItem Value="April">April</asp:ListItem>
                                                                <asp:ListItem Value="May">May</asp:ListItem>
                                                                <asp:ListItem Value="June">June</asp:ListItem>
                                                                <asp:ListItem Value="July">July</asp:ListItem>
                                                                <asp:ListItem Value="August">August</asp:ListItem>
                                                                <asp:ListItem Value="September">September</asp:ListItem>
                                                                <asp:ListItem Value="October">October</asp:ListItem>
                                                                <asp:ListItem Value="November">November</asp:ListItem>
                                                                <asp:ListItem Value="December">December</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>

                                                    <div class="col-md-3">
                                                        <div class="form-group">
                                                            <label>Year</label>
                                                            <asp:DropDownList runat="server" ID="ddlFinYear" class="form-control select2" Style="width: 100%;">
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>

                                                    <div class="col-md-3" runat="server" visible="false">
                                                        <div class="form-group">
                                                            <label>To Date</label>
                                                            <asp:TextBox runat="server" ID="txtTodate" class="form-control datepicker">
                                                        </asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div class="col-md-3" runat="server" style="padding-top: 2%">
                                                        <div class="form-group">
                                                            <asp:Button ID="btnGetAttendace" runat="server" Text="Search"
                                                                CssClass="btn btn-success" OnClick="btnGetAttendace_Click" />
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="col-md-12">
                                                        <asp:Repeater ID="Repeater2" runat="server" EnableViewState="true">
                                                            <HeaderTemplate>
                                                                <table id="example"
                                                                    class="display table table-bordered table-hover table-response">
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
                                            </div>
                                        </div>
                                    </fieldset>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </div>

    <script type="text/javascript" src="assets/js/master_list_jquery.min.js"></script>
    <script type="text/javascript" src="assets/js/master_list_jquery-ui.min.js"></script>
    <script src="/assets/js/jquery.min.js"></script>
    <script src="/assets/js/jquery-ui.min.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {

            $('.datepicker').datepicker({
                format: "dd/mm/yyyy",
                autoclose: true
            });


            $("#example").DataTable({
                "destroy": true,
                'processing': true,
                "bPaginate": false,
                "bLengthChange": false,
                "bFilter": false,
                "bInfo": false,
                "bAutoWidth": false,
                "ordering": false,
                "searching": true,
                "scrollY": 300,
                "scrollX": true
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

                    $("#example").DataTable({
                        "destroy": true,
                        'processing': true,
                        "bPaginate": false,
                        "bLengthChange": false,
                        "bFilter": false,
                        "bInfo": false,
                        "bAutoWidth": false,
                        "ordering": false,
                        "searching": true,
                        "scrollY": 300,
                        "scrollX": true
                    });

                }
            });
        };
    </script>
</asp:Content>

