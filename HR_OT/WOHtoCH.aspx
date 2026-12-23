<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="WOHtoCH.aspx.cs" Inherits="WOHtoCH" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">
        function SaveMsgAlert(msg) {
            alert(msg);
        }
    </script>

    
    <div class="content-wrapper">
        <asp:UpdatePanel ID="upSupQtSub" runat="server">
            <ContentTemplate>
                <!-- Content Header (Page header) -->
                <section class="content-header">
                    <h1><i class=" text-primary"></i>WOH Approval</h1>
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
                                        <div class="col-md-1" runat="server" visible="false">
                                            <div class="form-group">
                                                <label for="exampleInputName">OT Hours</label>
                                                <asp:TextBox ID="txtOTHours" Enabled="false" class="form-control" AutoComplete="off" runat="server"></asp:TextBox>

                                            </div>

                                        </div>
                                        <div class="col-md-3" style="padding-top: 23px" runat="server" visible="false">
                                            <asp:Button ID="Button1" class="btn btn-primary" runat="server" Text="ADD" Enabled="false" OnClick="btnAdd_Click" />

                                            <asp:HiddenField runat="server" ID="Othrs" />
                                        </div>

                                    </div>
                                    <div class="row">
                                        <div class="col-md-3">
                                            <asp:Button ID="Button2" class="btn btn-primary" runat="server" Text="SEARCH" OnClick="btnSearch_Click" />

                                        </div>
                                        <div class="col-md-4"></div>
                                        <div class="col-md-4" runat="server" visible="false">
                                            <asp:Button ID="Button4" class="btn btn-success" runat="server" Text="Day Wise" Enabled="true" OnClick="btnView_Click" />
                                            <asp:Button ID="Button3" class="btn btn-success" runat="server" Text="Day Between Days" Enabled="true" OnClick="btnDayBetween_Click" />
                                        </div>
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <br />
                                                <asp:CheckBox runat="server" ID="ChkSelect_ALL" class="form-control" Text=" Select ALL" OnCheckedChanged="ChkSelect_ALL_CheckedChanged" AutoPostBack="true" />
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <br />
                                                <asp:Button runat="server" ID="Button5" Text="Approve" class="btn btn-success" ValidationGroup="Validate_PayField"
                                                    OnClientClick="ProgressBarShow();" OnClick="Approve_Sent_Click" />
                                                <asp:Button runat="server" ID="BtnMail_Sent" Text="Reject" class="btn btn-danger" ValidationGroup="Validate_PayField"
                                                    OnClientClick="ProgressBarShow();" OnClick="BtnMail_Sent_Click" />
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-md-12">
                                    <div class="row">
                                        
                                            
                                                
                                                <asp:Repeater ID="Repeater1" runat="server" EnableViewState="true">
                                                    <HeaderTemplate>
                                                        <table id="example" class="table table-hover table-striped">
                                                            <thead>
                                                                <tr>
                                                                    <th>S.No</th>
                                                                    <th>Name</th>
                                                                    <th>TokenNo</th>
                                                                    <th>FromDate</th>
                                                                    <th>ToDate</th>
                                                                    <th>Days/Hours</th>
                                                                    <th>Leave_Type</th>
                                                                    <th>Reason</th>
                                                                    <th>Applied_ON</th>
                                                                    <th runat="server" visible="true">Mode</th>
                                                                    <th>Select</th>
                                                                </tr>
                                                            </thead>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <tr>
                                                            <td><%# Container.ItemIndex + 1 %></td>
                                                            <td runat="server" visible="false"><%# Eval("Auto_id")%></td>
                                                            <td><%# Eval("EmpName")%></td>
                                                            <td><%# Eval("EmpNo")%></td>
                                                            <td><%# Eval("FromDate")%></td>
                                                            <td><%# Eval("TODate")%></td>
                                                            <td><%# Eval("Days")%></td>
                                                            <td><%# Eval("LeaveType")%></td>
                                                            <td><%# Eval("Reason")%></td>
                                                            <td><%# Eval("AppliedOn")%></td>
                                                            <td>
                                                                <asp:LinkButton ID="btnconvert" class="btn btn-success btn-sm fa fa-check-square" runat="server" ToolTip="Approve" Visible="true"
                                                                    Text="" OnCommand="GridconvertClick" CommandArgument="Edit" CommandName='<%# Eval("Auto_id")%>'>
                                                                </asp:LinkButton>
                                                                <asp:LinkButton ID="btnDeleteGrid" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Delete"
                                                                    Text=" " CommandArgument="Delete" OnCommand="GridDeleteClick" CommandName='<%# Eval("Auto_id")%>'
                                                                    CausesValidation="true" OnClientClick="return confirm('Are you sure want to Reject this Item ?');">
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
                                        </div>
                                    <!-- /.box-body -->

                                    <!-- /.box-footer-->
                                </div>
                                <!-- /.box -->
                            </div>

                        </div>
                    </div>
                </section>
                <!-- /.content -->
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="Button4" />
                <asp:PostBackTrigger ControlID="Button3" />
            </Triggers>
        </asp:UpdatePanel>

    </div>

    <script src="/assets/js/jquery.min.js"></script>
    <script src="/assets/js/jquery-ui.min.js"></script>
    
    <script type="text/javascript">
        $(document).ready(function () {
            $("#example").DataTable({
                "destroy": true,
                'processing': true,
                "bPaginate": false,
                "bLengthChange": false,
                "bFilter": true,
                "bFilter": true,
                "bInfo": false,
                "bAutoWidth": false,
                "ordering": false,
                "searching": true,
                "scrollY": 200,
                "scrollX": true
            });
        });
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
                    $("#example").DataTable({
                        "destroy": true,
                        'processing': true,
                        "bPaginate": false,
                        "bLengthChange": false,
                        "bFilter": true,
                        "bFilter": true,
                        "bInfo": false,
                        "bAutoWidth": false,
                        "ordering": false,
                        "searching": true,
                        "scrollY": 200,
                        "scrollX": true
                    });
                }
            });
        };
    </script>

</asp:Content>

