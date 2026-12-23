<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="LeaveFinalApproval.aspx.cs" Inherits="EMP_Portal_LeaveFinalApproval" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="content-wrapper">
        <asp:UpdatePanel ID="upSupQtSub" runat="server">
            <ContentTemplate>

                <section class="content-header">
                    <h1><i class=" text-primary"></i>Leave/Permission/OD/WFH/WOH/EH Approval</h1>
                </section>

                <section class="content">
                    <div class="row">
                        <div class="col-md-12">
                            <!-- Default box -->
                            <div class="box box-primary">
                                <div class="box-body">
                                    <div class="row">
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>Leave Status</label>
                                                <asp:DropDownList ID="ddlStatus" runat="server" class="form-control select2" AutoPostBack="true"
                                                    OnSelectedIndexChanged="ddlStatus_OnSelectedIndexChanged">
                                                    <asp:ListItem Value="Pending">Pending</asp:ListItem>
                                                    <asp:ListItem Value="Approval">Approval</asp:ListItem>
                                                    <asp:ListItem Value="Cancel">Cancel</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Leave Option</label>
                                                <asp:RadioButtonList ID="RdbLeave" OnSelectedIndexChanged="RdbLeave_OnSelectedIndexChanged"
                                                    runat="server" RepeatColumns="3" class="form-control" AutoPostBack="true">
                                                    <asp:ListItem Selected="True" Text="Leave" style="padding-right: 5px" Value="0"></asp:ListItem>
                                                    <asp:ListItem Selected="False" Text="Permission" style="padding-right: 5px" Value="1"></asp:ListItem>
                                                    <asp:ListItem Selected="False" Text="OD/WFH/WOH/EH" Value="2"></asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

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
                                                <asp:RequiredFieldValidator ControlToValidate="txtToDate" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator2" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                            </div>
                                        </div>

                                        <div class="col-md-3" runat="server" visible="false">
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

                                        <div class="col-md-2" runat="server" style="padding-top: 1.8%">
                                            <div class="form-group">
                                                <asp:Button ID="Button2" class="btn btn-primary" runat="server" Text="Search" OnClick="btnSearch_Click" />
                                                <asp:Button runat="server" ID="Reject_Sent" Text="Reject" class="btn btn-danger"
                                                    ValidationGroup="Validate_PayField" OnClientClick="ProgressBarShow();"
                                                    Visible="false" OnClick="Reject_Sent_Click" />
                                                <asp:Button ID="Button4" class="btn btn-success" runat="server" Text="View" Enabled="true" OnClick="btnView_Click" />
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-md-1" runat="server" visible="false">
                                            <div class="form-group">
                                                <label for="exampleInputName">OT Hours</label>
                                                <asp:TextBox ID="txtOTHours" Enabled="false" class="form-control" AutoComplete="off" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-md-12">

                                            <div class="col-md-7"></div>
                                            <div class="col-md-2" runat="server" visible="false">
                                                <asp:CheckBox runat="server" ID="ChkSelect_ALL" class="form-control" Text=" Select ALL" OnCheckedChanged="ChkSelect_ALL_CheckedChanged" AutoPostBack="true" />
                                            </div>
                                            <div class="col-md-2">
                                                <asp:Button runat="server" ID="Approve_Sent" Text="Approve" class="btn btn-success" ValidationGroup="Validate_PayField" OnClientClick="ProgressBarShow();" OnClick="Approve_Sent_Click" Visible="false" />

                                                <asp:HiddenField runat="server" ID="Othrs" />
                                                <asp:Button ID="Button1" class="btn btn-primary" Visible="false" runat="server" Text="ADD" Enabled="false" OnClick="btnAdd_Click" />
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-md-12">
                                            <asp:Repeater ID="Repeater1" runat="server" EnableViewState="true">
                                                <HeaderTemplate>
                                                    <table id="example" class="table table-hover table-striped">
                                                        <thead>
                                                            <tr>
                                                                <th>S_No</th>
                                                                <th>Name</th>
                                                                <th>TokenNo</th>
                                                                <th>FromDate</th>
                                                                <th>ToDate</th>
                                                                <th>Days/Hours</th>
                                                                <th>Leave_Type</th>
                                                                <th>Reason</th>
                                                                <th>Applied_ON</th>
                                                                <th runat="server" visible="true">Mode</th>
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
                                                        <td runat="server" visible="true">
                                                            <asp:LinkButton ID="GridApproval_Grid" class="btn btn-primary btn-sm fa fa-check-square" runat="server" ToolTip="Approve"
                                                                Text=" " OnCommand="GridApprovalClick" CommandArgument='<%# Eval("Auto_id")%>'>
                                                            </asp:LinkButton>
                                                            <asp:LinkButton ID="btnDeleteGrid" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Delete"
                                                                Text=" " CommandArgument="Delete" OnCommand="GridDeleteClick" CommandName='<%# Eval("Auto_id")%>'
                                                                CausesValidation="true" OnClientClick="return confirm('Are you sure want to Reject this Item ?');">
                                                            </asp:LinkButton>
                                                        </td>
                                                    </tr>
                                                </ItemTemplate>
                                                <FooterTemplate></table></FooterTemplate>
                                            </asp:Repeater>
                                        </div>

                                        <div class="col-md-12">
                                            <asp:Repeater ID="Repeater2" runat="server" EnableViewState="true">
                                                <HeaderTemplate>
                                                    <table id="example" class="table table-hover table-striped">
                                                        <thead>
                                                            <tr>
                                                                <th>S_No</th>
                                                                <th>Name</th>
                                                                <th>TokenNo</th>
                                                                <th>FromDate</th>
                                                                <th>ToDate</th>
                                                                <th>Days/Hours</th>
                                                                <th>Leave_Type</th>
                                                                <th>Reason</th>
                                                                <th>Applied_ON</th>
                                                                <th runat="server" visible="false">Mode</th>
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
                                                        <td runat="server" visible="false">
                                                            <asp:LinkButton ID="GridApproval_Grid" class="btn btn-primary btn-sm fa fa-check-square" runat="server" ToolTip="Approve"
                                                                Text=" " OnCommand="GridApprovalClick" CommandArgument='<%# Eval("Auto_id")%>'>
                                                            </asp:LinkButton>
                                                            <asp:LinkButton ID="btnDeleteGrid" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Delete"
                                                                Text=" " CommandArgument="Delete" OnCommand="GridDeleteClick" CommandName='<%# Eval("Auto_id")%>'
                                                                CausesValidation="true" OnClientClick="return confirm('Are you sure want to Reject this Item ?');">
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
            <Triggers>
                <asp:PostBackTrigger ControlID="Button4" />
            </Triggers>
        </asp:UpdatePanel>

    </div>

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
                    $('.datepicker').datepicker({ format: 'dd/mm/yyyy', autoclose: true });
                    $('.select2').select2();
                }
            });
        };
    </script>

</asp:Content>

