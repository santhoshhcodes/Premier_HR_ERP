<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="OTFinalApproval_25072023.aspx.cs" Inherits="OTFinalApproval_25072023" %>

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
                    <h1><i class=" text-primary"></i>OT Final Approval</h1>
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

                                        <div class="col-md-2" runat="server" visible="false">
                                            <div class="form-group">
                                                <label for="exampleInputName">OT Hours</label>
                                                <asp:TextBox ID="txtOTHours" class="form-control" AutoComplete="off" runat="server"></asp:TextBox>
                                            </div>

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
                                        <div class="col-md-4">
                                            <asp:Button ID="Button2" class="btn btn-primary" runat="server" Text="SEARCH" OnClick="btnSearch_Click" />
                                        </div>
                                        <div class="col-md-2" runat="server" visible="false">
                                            <div class="form-group">
                                                <label for="exampleInputName">Shift</label>
                                                <asp:Label ID="txtShift" class="form-control" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                        <div class="col-md-2" runat="server" visible="false">
                                            <div class="form-group">
                                                <label for="exampleInputName">In Time</label>
                                                <asp:Label ID="txtInTime" class="form-control" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                        <div class="col-md-2" runat="server" visible="false">
                                            <div class="form-group">
                                                <label for="exampleInputName">Out Time</label>
                                                <asp:Label ID="txtOutTime" class="form-control" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                        <div class="col-md-1" runat="server" visible="false">
                                            <div class="form-group">
                                                <br />
                                                <asp:Button ID="Button1" class="btn btn-primary" runat="server" Text="ADD" OnClick="btnAdd_Click" />
                                                <asp:HiddenField runat="server" ID="Othrs" />
                                            </div>
                                        </div>

                                    </div>
                                    <div class="row">
                                        <div class="col-md-9"></div>
                                        <div class="col-md-3">
                                            <asp:Button ID="Button4" class="btn btn-success" runat="server" Text="Day Wise" Enabled="true" OnClick="btnView_Click" />
                                            <asp:Button ID="Button3" class="btn btn-success" runat="server" Text="Day Between Days" Enabled="true" OnClick="btnDayBetween_Click" />
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <br />
                                                <asp:CheckBox runat="server" ID="ChkSelect_ALL" class="form-control" Text=" Select ALL" OnCheckedChanged="ChkSelect_ALL_CheckedChanged" AutoPostBack="true" />
                                            </div>
                                        </div>
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <br />
                                                <asp:Button runat="server" ID="Button5" Text="Approve" class="btn btn-success" ValidationGroup="Validate_PayField"
                                                    OnClientClick="ProgressBarShow();" OnClick="Approve_Sent_Click" />
                                                <asp:Button runat="server" ID="BtnMail_Sent" Text="Reject" class="btn btn-danger" ValidationGroup="Validate_PayField"
                                                    OnClientClick="ProgressBarShow();" OnClick="BtnMail_Sent_Click" />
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
                                                                        <th>INTime</th>
                                                                        <th>OutTime</th>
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
                                                                <td><%# Eval("trandate")%></td>
                                                                <td><%# Eval("InTime")%></td>
                                                                <td><%# Eval("OutTime")%></td>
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
                </section>
                <!-- /.content -->
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="Button4" />
                <asp:PostBackTrigger ControlID="Button3" />
            </Triggers>
        </asp:UpdatePanel>

    </div>
</asp:Content>

