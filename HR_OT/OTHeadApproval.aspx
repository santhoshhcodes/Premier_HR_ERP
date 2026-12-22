<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="OTHeadApproval.aspx.cs" Inherits="OTHeadApproval" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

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

    <script type="text/javascript">
        //On UpdatePanel Refresh
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        if (prm != null) {
            //alert("DatePicker");
            prm.add_endRequest(function (sender, e) {
                if (sender._postBackSettings.panelsToUpdate != null) {
                    $('.datepicker').datepicker({ format: 'dd/mm/yyyy' });
                    $('.select2').select2();
                }
            });
        };
</script>
    <div class="content-wrapper">
        <asp:UpdatePanel ID="upSupQtSub" runat="server">
            <ContentTemplate>
                <!-- Content Header (Page header) -->
                <section class="content-header">
                    <h1><i class=" text-primary"></i>OT Head Level Approval</h1>
                </section>
                <!-- Main content -->
                <section class="content">
                    <div class="row">
                        <div class="col-md-12">
                            <!-- Default box -->
                            <div class="box box-primary">
                                <div class="box-body">
                                    <div class="row">

                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label for="exampleInputName">From Date</label>
                                                <asp:TextBox ID="txtDate" MaxLength="20" class="form-control datepicker" AutoComplete="off" runat="server"></asp:TextBox>
                                                <asp:RequiredFieldValidator ControlToValidate="txtDate" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator1" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label for="exampleInputName">To Date</label>
                                                <asp:TextBox ID="txtToDate" MaxLength="20" class="form-control datepicker" AutoComplete="off" runat="server"></asp:TextBox>
                                                <asp:RequiredFieldValidator ControlToValidate="txtToDate" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator4" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label for="exampleInputName">Shift</label>
                                                <asp:DropDownList ID="ddlShift" class="form-control select2" runat="server"></asp:DropDownList>
                                                <asp:RequiredFieldValidator ControlToValidate="ddlShift" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator3" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-2" runat="server" visible="false">
                                            <div class="form-group">
                                                <label for="exampleInputName">OT Date</label>
                                                <asp:TextBox ID="txtOTDate" class="form-control datepicker" AutoComplete="off" runat="server"
                                                    AutoPostBack="true" OnTextChanged="txtOTDate_Click"></asp:TextBox>
                                                <asp:RequiredFieldValidator ControlToValidate="txtOTDate" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator2" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-4" runat="server" visible="false">
                                            <div class="form-group">
                                                <label for="exampleInputName">Employee No / Name</label>
                                                <asp:DropDownList ID="txtEmployee_No_Name" runat="server" class="form-control select2"
                                                    OnSelectedIndexChanged="txtEmployee_No_Name_SelectedIndexChanged" AutoPostBack="true">
                                                </asp:DropDownList>
                                                <asp:HiddenField runat="server" ID="txtEmpNo_Hide" />
                                                <asp:HiddenField runat="server" ID="txtEmpName" />

                                            </div>
                                        </div>
                                        <div class="col-md-2">
                                            <br />
                                            <asp:Button ID="Button2" class="btn btn-primary" runat="server" Text="SEARCH" OnClick="btnSearch_Click" />
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-2" runat="server" visible="false">
                                            <div class="form-group">
                                                <label for="exampleInputName">Department</label>
                                                <asp:DropDownList ID="txtDept_Select" runat="server" class="form-control select2">
                                                </asp:DropDownList>

                                            </div>
                                        </div>
                                        <div class="col-md-2" runat="server" visible="false">
                                            <div class="form-group">
                                                <label for="exampleInputName">Sub Section</label>
                                                <asp:DropDownList ID="ddlSubSection" runat="server" class="form-control select2">
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-md-2" runat="server" visible="true">
                                            <div class="form-group">
                                                <label for="exampleInputName">Shift</label>
                                                <asp:Label ID="txtShift" Enabled="false" class="form-control" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                        <div class="col-md-2" runat="server" visible="true">
                                            <div class="form-group">
                                                <label for="exampleInputName">In Time</label>
                                                <asp:Label ID="txtInTime" Enabled="false" class="form-control" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                        <div class="col-md-2" runat="server" visible="true">
                                            <div class="form-group">
                                                <label for="exampleInputName">Out Time</label>
                                                <asp:Label ID="txtOutTime" Enabled="false" class="form-control" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                        <div class="col-md-2" runat="server" visible="true">
    <div class="form-group">
        <label for="exampleInputName">Multi In</label>
        <asp:Label ID="txtMultiIn" Enabled="false" class="form-control" runat="server"></asp:Label>
    </div>
</div>
<div class="col-md-2" runat="server" visible="true">
    <div class="form-group">
        <label for="exampleInputName">Multi Out</label>
        <asp:Label ID="txtMultiOut" Enabled="false" class="form-control" runat="server"></asp:Label>
    </div>
</div>
                                        <div class="col-md-2" runat="server" visible="true">
                                            <div class="form-group">
                                                <label for="exampleInputName">OT Hours</label>
                                                <asp:TextBox ID="txtOTHours" class="form-control" AutoComplete="off" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-4" runat="server" visible="true">
                                            <div class="form-group">
                                                <br />
                                                <asp:Button ID="Button1" class="btn btn-primary" runat="server" Text="ADD" OnClick="btnAdd_Click" />
                                                <asp:HiddenField runat="server" ID="Othrs" />
                                                <asp:Button ID="Button4" class="btn btn-success" runat="server" Text="Day Wise" Enabled="true" OnClick="btnView_Click" />
                                                <asp:Button ID="Button3" class="btn btn-success" runat="server" Text="Between Days" Enabled="true" OnClick="btnDayBetween_Click" />
                                                <asp:Button ID="Button6" Visible="false" class="btn btn-primary" runat="server" Text="Days Wise OT(Btw)" Enabled="true" OnClick="btnDayWiseOTBtw_Click" />
                                            </div>
                                        </div>

                                    </div>
                                    <div class="row">
                                        <div class="col-md-9"></div>

                                    </div>
                                    <div class="row">
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <br />
                                                <asp:CheckBox runat="server" ID="ChkSelect_ALL" class="form-control" Text=" Select ALL" AutoPostBack="true" OnCheckedChanged="ChkSelect_ALL_CheckedChanged" />
                                            </div>
                                        </div>
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <br />
                                                <asp:Button runat="server" ID="Button5" Text="Approve" class="btn btn-success" ValidationGroup="Validate_PayField"
                                                    OnClick="Approve_Sent_Click" />
                                                <asp:Button runat="server" ID="BtnMail_Sent" Text="Reject" class="btn btn-danger" ValidationGroup="Validate_PayField"
                                                    OnClick="BtnMail_Sent_Click" />
                                            </div>
                                        </div>
                                    </div>
                                    <div class="box-body no-padding">
                                        <div class="table-responsive mailbox-messages">
                                            <div class="row">
                                                <div class="col-md-12">
                                                    <asp:Repeater ID="Repeater1" runat="server" EnableViewState="true">
                                                        <HeaderTemplate>
                                                            <table id="example" class="table table-responsive table-bordered table-hover">
                                                                <thead>
                                                                    <tr>
                                                                        <th>S. No</th>
                                                                        <th>Name</th>
                                                                        <th>TokenNo</th>
                                                                        <th>Date</th>
                                                                        <th>Entry_Type</th>
                                                                        <th>INTime</th>
                                                                        <th>OutTime</th>
                                                                        <th>Multi In</th>
                                                                        <th>Multi Out</th>
                                                                        <th>OTHrs</th>
                                                                        
                                                                        <th>Edit/Approval/Reject</th>
                                                                        <th>Select</th>
                                                                    </tr>
                                                                </thead>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <tr>
                                                                <td><%# Container.ItemIndex + 1 %></td>
                                                                <td runat="server" visible="false"><%# Eval("id")%></td>
                                                                <td><%# Eval("EmpName")%></td>
                                                                <td><%# Eval("TokenNo")%></td>
                                                                <td><%# Eval("Trandate")%></td>
                                                                <td><%# Eval("Update_Status")%></td>
                                                                <td><%# Eval("InTime")%></td>
                                                                <td><%# Eval("OutTime")%></td>
                                                                <td><%# Eval("Multi_IN")%></td>
                                                                <td><%# Eval("Multi_OUT")%></td>
                                                                <td><%# Eval("OTHrs")%></td>
                                                                <td>
                                                                    <asp:LinkButton ID="btnEditGrid" class="btn btn-success btn-sm fa fa-pencil" runat="server" ToolTip="Edit"
                                                                        Text="" OnCommand="GridEditClick" CommandArgument="Edit" CommandName='<%# Eval("id")%>'>
                                                                </asp:LinkButton>
                                                                    <asp:LinkButton ID="GridApproval_Grid" class="btn btn-primary btn-sm fa fa-check-square" runat="server" ToolTip="Approve"
                                                                        Text="" OnCommand="GridApprovalClick" CommandArgument='<%# Eval("id")%>'>
                                                                </asp:LinkButton>
                                                                    <asp:LinkButton ID="btnDeleteGrid" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Delete"
                                                                        Text="" CommandArgument="Delete" OnCommand="GridDeleteClick" CommandName='<%# Eval("id")%>'
                                                                        CausesValidation="true" OnClientClick="return confirm('Are you sure want to Reject this Item ?');">
                                                                </asp:LinkButton>

                                                                    <asp:LinkButton ID="btnconvert" class="btn btn-primary btn-sm bi bi-view-list" runat="server" Visible="false"
                                                                        Text="TO CH" OnCommand="GridconvertClick" CommandArgument="Edit" CommandName='<%# Eval("id")%>'>
                                                                </asp:LinkButton>
                                                                </td>
                                                                <td>
                                                                    <asp:CheckBox ID="ChkPay_Select" Text="" runat="server" />
                                                                </td>
                                                            </tr>
                                                        </ItemTemplate>
                                                        <FooterTemplate></table></FooterTemplate>
                                                    </asp:Repeater>

                                                </div>
                                                <!-- /.col -->
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <%-- <div id="Download_loader" style="display: none" />--%>
                </section>
                <!-- /.content -->
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="Button4" />
                <asp:PostBackTrigger ControlID="Button3" />
                <asp:PostBackTrigger ControlID="Button6" />
            </Triggers>
        </asp:UpdatePanel>

    </div>
    <%--<script src="/assets/adminlte/components/jquery/dist/jquery.min.js"></script>
    <script src="/assets/lib/jquery-ui-1.12.1/jquery-ui.min.js"></script>
    <script src="/assets/js/loadingoverlay.min.js"></script>
    <script src="http://code.jquery.com/jquery-1.7.1.min.js"></script>
    <script src="/assets/adminlte/components/bootstrap-datepicker/dist/js/bootstrap-datepicker.min.js"></script>
    <script src="/assets/adminlte/bootstrap-datepicker/js/bootstrap-datepicker.js"></script>

    <script type="text/javascript">

        $(document).ready(function () {

            $("#example").DataTable({
                'destroy': true,
                'processing': true,
                "bPaginate": false,
                "bLengthChange": false,
                "bFilter": true,
                "bInfo": false,
                "bAutoWidth": false,
                "ordering": false,
                "searching": true,
                "scrollY": 350,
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
                    $('.datepicker').datepicker({ format: 'dd/mm/yyyy', autoclose: true });
                    $('.select2').select2();
                    $("#example").DataTable({
                        'destroy': true,
                        'processing': true,
                        "bPaginate": false,
                        "bLengthChange": false,
                        "bFilter": true,
                        "bInfo": false,
                        "bAutoWidth": false,
                        "ordering": false,
                        "searching": true,
                        "scrollY": 350,
                        "scrollX": true
                    });
                }
            });
        };
</script>

    <script>
        $(document).ready(function () {
            $('.datepicker').datepicker({
                format: "dd/mm/yyyy",
                autoclose: true
            });
        });
    </script>

    <script type="text/javascript">
        function SaveMsgAlert(msg) {
            alert(msg);
        }
    </script>--%>
</asp:Content>

