<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="MstMyActivity.aspx.cs" Inherits="MstMyActivity" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="content-wrapper">
        <!-- begin #content -->
        <section class="content">
            <!-- begin breadcrumb -->
            <ol class="breadcrumb pull-right">
                <li><a href="javascript:;"></a>Leave Management</li>
                <li class="active">My Activity</li>
            </ol>
            <!-- end breadcrumb -->
            <!-- begin page-header -->
            <h1 class="page-header">My Attendance</h1>
            <!-- end page-header -->
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-body">
                            <div id="nav-tabs-custom">
                                <ul class="nav nav-tabs">
                                    <li class="active"><a href="#tab_1" data-toggle="tab">My Leave</a></li>
                                    <li><a href="#tab_2" data-toggle="tab">Permission</a></li>
                                    <li><a href="#tab_3" data-toggle="tab">OD/WFH/WOH/EH</a></li>
                                    <%--   <li><a href="#tab_4" data-toggle="tab">Shift Roster</a></li>--%>
                                </ul>
                                <!-- begin wizard step-1 -->
                                <div class="tab-content">
                                    <div class="tab-pane active" id="tab_1">
                                        <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                            <ContentTemplate>
                                                <fieldset>
                                                    <div class="box-header with-border">
                                                        <h3 class="box-title">
                                                            <label for="exampleInputName">My Leave</label></h3>
                                                    </div>
                                                    <div class="col-md-12">
                                                        <div class="row">
                                                            <div class="col-md-3">
                                                                <div class="form-group">
                                                                    <label class="LabelColor">Employee Code</label>
                                                                    <asp:TextBox ID="txtEmpCode" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>
                                                                </div>
                                                            </div>
                                                            <div class="col-md-3">
                                                                <div class="form-group">
                                                                    <label class="LabelColor">Employee Name</label>
                                                                    <asp:TextBox ID="txtEmpName" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>
                                                                </div>
                                                            </div>
                                                            <div class="col-md-3">
                                                                <div class="form-group">
                                                                    <label class="LabelColor">Employee Dept.</label>
                                                                    <asp:TextBox ID="txtEmpDept" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>
                                                                </div>
                                                            </div>
                                                            <div class="col-md-3">
                                                                <div class="form-group">
                                                                    <label class="LabelColor">Employee Designation</label>
                                                                    <asp:TextBox ID="txtEmpDesig" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>
                                                                </div>
                                                            </div>
                                                        </div>
                                                        <div class="row">
                                                            <!-- begin col-4 -->
                                                            <div class="col-md-2" runat="server" visible="true">
                                                                <div class="form-group">
                                                                    <label class="LabelColor">Leave Type</label>
                                                                    <asp:DropDownList runat="server" ID="ddlLeaveType" class="form-control select2"
                                                                        Style="width: 100%;" OnSelectedIndexChanged="ddlLeaveType_SelectedIndexChanged"
                                                                        AutoPostBack="true">
                                                                    </asp:DropDownList>

                                                                </div>
                                                            </div>
                                                            <div class="col-md-2" runat="server" visible="true">
                                                                <div class="form-group">
                                                                    <label class="LabelColor">Days</label>
                                                                    <asp:DropDownList runat="server" ID="ddlday" class="form-control select2"
                                                                        OnSelectedIndexChanged="ddlday_OnSelectedIndexChanged" Style="width: 100%;" AutoPostBack="true">
                                                                        <asp:ListItem Value="-Select-">-Select-</asp:ListItem>
                                                                        <asp:ListItem Value="Full Day">Full Day</asp:ListItem>
                                                                        <asp:ListItem Value="Fisrt Half">First Half</asp:ListItem>
                                                                        <asp:ListItem Value="Second Half">Second Half</asp:ListItem>
                                                                    </asp:DropDownList>

                                                                </div>
                                                            </div>

                                                            <div class="col-md-2" runat="server" visible="true">
                                                                <div class="form-group">
                                                                    <label class="LabelColor">Reason</label>
                                                                    <asp:DropDownList runat="server" ID="ddlReason" class="form-control select2" Style="width: 100%;" AutoPostBack="true">
                                                                        <asp:ListItem Value="-Select-">-Select-</asp:ListItem>
                                                                        <asp:ListItem Value="Personal">Personal</asp:ListItem>
                                                                        <asp:ListItem Value="Illness">Illness</asp:ListItem>
                                                                        <asp:ListItem Value="Function">Function</asp:ListItem>
                                                                        <asp:ListItem Value="Others">Others</asp:ListItem>
                                                                    </asp:DropDownList>

                                                                </div>
                                                            </div>

                                                            <div class="col-md-3">
                                                                <div class="form-group">
                                                                    <label class="LabelColor">From Date</label>
                                                                    <asp:TextBox runat="server" ID="txtFromDate" class="form-control datepicker" AutoComplete="off" MaxLength="10"
                                                                        onkeydown="return flase" AutoPostBack="true" OnTextChanged="txtToDate_Changed">
                                                                    </asp:TextBox>
                                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" FilterMode="ValidChars"
                                                                        FilterType="Custom,Numbers" TargetControlID="txtFromDate" ValidChars="0123456789/">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                </div>
                                                            </div>

                                                            <div class="col-md-3">
                                                                <div class="form-group">
                                                                    <label class="LabelColor">To Date</label>
                                                                    <asp:TextBox runat="server" ID="txtToDate" class="form-control datepicker" AutoPostBack="true" MaxLength="10"
                                                                        onkeydown="return flase" AutoComplete="off" OnTextChanged="txtToDate_Changed">
                                                                    </asp:TextBox>
                                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterMode="ValidChars"
                                                                        FilterType="Custom,Numbers" TargetControlID="txtToDate" ValidChars="0123456789/">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                </div>
                                                            </div>

                                                            <div class="col-md-2" id="avail" runat="server">
                                                                <div class="form-group">
                                                                    <label class="LabelColor">Avail.</label>
                                                                    <asp:TextBox runat="server" ID="txtAvail" class="form-control" ReadOnly="true">
                                                                    </asp:TextBox>
                                                                </div>
                                                            </div>

                                                            <div class="col-md-2">
                                                                <div class="form-group">
                                                                    <label class="LabelColor">Leave Days</label>
                                                                    <asp:TextBox runat="server" ID="txtTaken" class="form-control" Enabled="false" AutoPostBack="true" OnTextChanged="txtTaken_Changed">
                                                                    </asp:TextBox>
                                                                </div>
                                                            </div>

                                                            <div class="col-md-2" id="bal" runat="server">
                                                                <div class="form-group">
                                                                    <label class="LabelColor">Bal.</label>
                                                                    <asp:TextBox runat="server" ID="txtBal" class="form-control" ReadOnly="true">
                                                                    </asp:TextBox>
                                                                </div>
                                                            </div>

                                                            <!-- begin col-4 -->
                                                            <div class="col-md-3">
                                                                <div class="form-group">
                                                                    <label class="LabelColor">Remark</label>
                                                                    <asp:TextBox runat="server" TextMode="MultiLine" onkeydown="return (event.keyCode!=222);" Style="resize: none" ID="txtRemark" class="form-control">
                                                                    </asp:TextBox>
                                                                </div>
                                                            </div>

                                                            <div class="col-md-4" runat="server" id="Leave_Cancel_Div" visible="false">
                                                                <div class="form-group">
                                                                    <label class="LabelColor">Leave Cancel Reason</label>
                                                                    <asp:TextBox runat="server" TextMode="MultiLine" Style="resize: none" ID="txtLeave_Cancel_Reason" class="form-control">
                                                                    </asp:TextBox>
                                                                    <asp:HiddenField ID="txtCancel_Leave_ID" runat="server" Value="0" />
                                                                </div>
                                                            </div>
                                                            <div class="col-md-4" runat="server" visible="false">
                                                                <div class="form-group">
                                                                    <label class="LabelColor">Applied On</label>
                                                                    <asp:TextBox runat="server" Style="resize: none" ID="txtappliedon" class="form-control">
                                                                    </asp:TextBox>
                                                                </div>
                                                            </div>

                                                            <div class="col-md-3" runat="server" style="padding-top: 1.75%">
                                                                <asp:Button ID="btnLvApply" runat="server" Text="Apply" CssClass="btn btn-success" OnClick="btnLvApply_Click" />
                                                                <asp:Button ID="btnLvCancel" runat="server" Text="Clear" CssClass="btn btn-danger" OnClick="btnLvCancel_Click" />
                                                                <asp:Button ID="btnCancel_Approve_Leave" runat="server" Text="Leave Cancel" CssClass="btn btn-danger" OnClick="btnCancel_Approve_Leave_Click" Visible="false" />
                                                            </div>
                                                        </div>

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
                                                                                        <th>Leave_Date</th>
                                                                                        <%--<th>To Date</th>--%>
                                                                                        <th>Leave_Type</th>
                                                                                        <th>Leave_Days</th>
                                                                                        <th>Taken</th>
                                                                                        <th>Approval_Status</th>
                                                                                        <th>Reason</th>
                                                                                        <th>Remarks</th>
                                                                                        <th>Applied_On</th>
                                                                                        <th>Delete/Cancel</th>
                                                                                    </tr>
                                                                                </thead>
                                                                        </HeaderTemplate>
                                                                        <ItemTemplate>
                                                                            <tr>
                                                                                <td><%# Container.ItemIndex + 1 %></td>
                                                                                <td><%# Eval("FromDate")%> To <%# Eval("ToDate")%></td>
                                                                                <%--<td><%# Eval("ToDate")%></td>--%>
                                                                                <td><%# Eval("LeaveType")%></td>
                                                                                <td><%# Eval("LeaveDays")%></td>
                                                                                <td><%# Eval("TotalDays")%></td>
                                                                                <td><%# Eval("Status")%></td>
                                                                                <td><%# Eval("Reason")%></td>
                                                                                <td><%# Eval("LeaveDesc")%></td>
                                                                                <td><%# Eval("Appliedon")%></td>
                                                                                <td>
                                                                                    <asp:LinkButton ID="btnDeleteGrid" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Delete"
                                                                                        Text="" OnCommand="btnDeleteGrid_Command" CommandArgument='<%# Eval("LeaveStatus")%>' CommandName='<%# Eval("Auto_ID")%>'
                                                                                        CausesValidation="true" OnClientClick="return confirm('Are you sure you want to delete this Leave details?');">
                                                                                    </asp:LinkButton>
                                                                                    <asp:LinkButton ID="BtnAppLeaveCan" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Delete" BackColor="Orange"
                                                                                        Text="" OnCommand="btnApprove_Leave_Cancel_Grid_Command" 
                                                                                        CommandArgument='<%# Eval("LeaveType")+","+ Eval("FromDate")+","+ Eval("ToDate")%>' 
                                                                                        CommandName='<%# Eval("Auto_ID")%>'
                                                                                        CausesValidation="true" OnClientClick="return confirm('Are you sure you want to Cancel this Leave details?');">
                                                                                    </asp:LinkButton>
                                                                                </td>
                                                                            </tr>
                                                                        </ItemTemplate>
                                                                        <FooterTemplate></table></FooterTemplate>
                                                                    </asp:Repeater>
                                                                </div>
                                                            </div>
                                                            <!-- table End -->
                                                        </div>
                                                    </div>
                                                </fieldset>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>

                                    <div class="tab-pane " id="tab_2">
                                        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                            <ContentTemplate>
                                                <fieldset>
                                                    <div class="box-header with-border">
                                                        <h3 class="box-title">
                                                            <label for="exampleInputName">Permission</label></h3>
                                                    </div>
                                                    <div class="col-md-12">
                                                        <div class="row">
                                                            <!-- begin col-4 -->
                                                            <div class="col-md-3" runat="server" visible="false">
                                                                <div class="form-group">
                                                                    <label class="LabelColor">Permission Available Hrs</label>
                                                                    <asp:TextBox runat="server" ID="txtPermissionAvailHrs" Text="NO Limit" class="form-control" Enabled="false">
                                                                    </asp:TextBox>
                                                                </div>
                                                            </div>
                                                            <!-- end col-4 -->
                                                            <!-- begin col-4 -->
                                                            <div class="col-md-2">
                                                                <div class="form-group">
                                                                    <label class="LabelColor">Permission Date</label>
                                                                    <asp:TextBox runat="server" ID="txtPermissionfromdate" class="form-control datepicker" AutoPostBack="true" OnTextChanged="txtPermissionfromdate_OnTextChanged">
                                                                    </asp:TextBox>
                                                                </div>
                                                            </div>
                                                            <!-- end col-4 -->
                                                            <!-- begin col-4 -->
                                                            <div class="col-md-2">
                                                                <div class="form-group">
                                                                    <label class="LabelColor">From Time</label>
                                                                    <asp:DropDownList runat="server" ID="txtpersmisionFrom" class="form-control select2" Style="width: 100%;"
                                                                        AutoPostBack="true" OnSelectedIndexChanged="txtpersmisionFrom_SelectedIndexChanged">
                                                                    </asp:DropDownList>
                                                                </div>
                                                            </div>
                                                            <!-- end col-4 -->
                                                            <!-- begin col-4 -->
                                                            <div class="col-md-2" runat="server" visible="false">
                                                                <div class="form-group">
                                                                    <label class="LabelColor">ToDate</label>
                                                                    <asp:TextBox runat="server" ID="txtPermissiontodate" class="form-control datepicker" Enabled="false">
                                                                    </asp:TextBox>

                                                                </div>
                                                            </div>
                                                            <!-- end col-4 -->
                                                            <!-- begin col-4 -->
                                                            <div class="col-md-2">
                                                                <div class="form-group">
                                                                    <label class="LabelColor">To Time</label>
                                                                    <asp:DropDownList runat="server" ID="txtPermissionTo" class="form-control select2" Style="width: 100%;" OnSelectedIndexChanged="txtPermissionTo_SelectedIndexChanged" AutoPostBack="true">
                                                                    </asp:DropDownList>
                                                                </div>
                                                            </div>
                                                            <!-- end col-4 -->
                                                            <!-- begin col-4 -->
                                                            <div class="col-md-2">
                                                                <div class="form-group">
                                                                    <label class="LabelColor">Total Hrs. Take</label>
                                                                    <asp:TextBox runat="server" ID="txtpermissiontotalhrstake" Enabled="false" Text="0" class="form-control text">
                                                                    </asp:TextBox>
                                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender31" runat="server" FilterMode="ValidChars" FilterType="Custom,Numbers"
                                                                        TargetControlID="txtpermissiontotalhrstake" ValidChars="0123456789.">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                </div>
                                                            </div>
                                                            <div class="col-md-4" runat="server" visible="false">
                                                                <div class="form-group">
                                                                    <label class="LabelColor">Applied On</label>
                                                                    <asp:TextBox runat="server" Style="resize: none" ID="txtPermissionApplied" class="form-control">
                                                                    </asp:TextBox>
                                                                </div>
                                                            </div>
                                                            <div class="col-md-4">
                                                                <div class="form-group">
                                                                    <label class="LabelColor">Reason</label>
                                                                    <asp:TextBox runat="server" TextMode="MultiLine" Style="resize: none" onkeydown="return (event.keyCode!=222);"
                                                                        ID="txtPerm_Reason" class="form-control">
                                                                    </asp:TextBox>
                                                                </div>
                                                            </div>
                                                            <!-- end col-4 -->

                                                        </div>

                                                        <div class="row">
                                                            <br />
                                                            <div class="col-md-5"></div>
                                                            <asp:Button ID="btnApplyPermission" runat="server" Text="Apply" CssClass="btn btn-success" OnClick="btnApplyPermission_Click" />
                                                            <asp:Button ID="btnCancelPermission" runat="server" Text="Clear" CssClass="btn btn-danger" OnClick="btnCancelPermission_Click" />
                                                        </div>

                                                        <div class="row">
                                                            <!-- table start -->
                                                            <div class="col-md-12">
                                                                <div class="row">
                                                                    <asp:Repeater ID="Repeater2" runat="server" EnableViewState="true">
                                                                        <HeaderTemplate>
                                                                            <table id="example2" class="display table table-bordered table-hover table-response">
                                                                                <thead>
                                                                                    <tr>
                                                                                        <th>S.No</th>
                                                                                        <th>Permission_Date</th>
                                                                                        <%--<th>ToDate</th>--%>
                                                                                        <th>FromTime</th>
                                                                                        <th>ToTime</th>
                                                                                        <th>Total_Hours</th>
                                                                                        <th>Reason</th>
                                                                                        <th>Applied_On</th>
                                                                                        <th>Approval_Status</th>
                                                                                        <th>Mode</th>
                                                                                    </tr>
                                                                                </thead>
                                                                        </HeaderTemplate>
                                                                        <ItemTemplate>
                                                                            <tr>
                                                                                <td><%# Container.ItemIndex + 1 %></td>
                                                                                <td><%# Eval("FDate")%></td>
                                                                                <%--<td><%# Eval("TDate")%></td>--%>
                                                                                <td><%# Eval("Fromdate")%></td>
                                                                                <td><%# Eval("Todate")%></td>
                                                                                <td><%# Eval("PerMin")%></td>
                                                                                <td><%# Eval("Perm_Reason")%></td>
                                                                                <td><%# Eval("Applied_on")%></td>
                                                                                <td><%# Eval("Status")%></td>
                                                                                <td>
                                                                                    <asp:LinkButton ID="btnDeletePermission" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Delete"
                                                                                        Text="" OnCommand="btnDeletePermission_Command" CommandArgument='<%#Eval("Status1") %>' CommandName='<%# Eval("Auto_ID")%>'
                                                                                        CausesValidation="true" OnClientClick="return confirm('Are you sure you want to delete this Permission details?');">
                                                                                    </asp:LinkButton>
                                                                                </td>
                                                                            </tr>
                                                                        </ItemTemplate>
                                                                        <FooterTemplate></table></FooterTemplate>
                                                                    </asp:Repeater>
                                                                </div>
                                                            </div>
                                                            <!-- table End -->
                                                        </div>
                                                    </div>
                                                </fieldset>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>

                                    <div class="tab-pane " id="tab_3">
                                        <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                            <ContentTemplate>
                                                <fieldset>
                                                    <div class="box-header with-border">
                                                        <h3 class="box-title">
                                                            <label for="exampleInputName">OD/WFH/WOH/EH</label></h3>
                                                    </div>

                                                    <div class="col-md-12">
                                                        <div class="row">
                                                            <div class="col-md-3">
                                                                <div class="form-group">
                                                                    <label class="LabelColor">Work Type</label>
                                                                    <asp:DropDownList runat="server" ID="ddlType" class="form-control select2" Style="width: 100%;"
                                                                        OnSelectedIndexChanged="ddlType_SelectedIndexChanged" AutoPostBack="true">
                                                                        <%--<asp:ListItem Value="ON Duty" Text="ON Duty"></asp:ListItem>
                                                                        <asp:ListItem Value="Work On Holiday" Text="Work On Holiday"></asp:ListItem>
                                                                        <asp:ListItem Value="Work From Home" Text="Work From Home"></asp:ListItem>
                                                                        <asp:ListItem Value="Extra Hours" Text="Extra Hours"></asp:ListItem>--%>
                                                                    </asp:DropDownList>
                                                                </div>
                                                            </div>
                                                             
                                                            <!-- begin col-4 -->
                                                            <div class="col-md-2">
                                                                <div class="form-group">
                                                                    <label class="LabelColor">Date From</label>
                                                                    <asp:TextBox runat="server" ID="txtoDDatefrom" class="form-control datepicker" OnTextChanged="txtoDDatefrom_OnTextChanged" AutoPostBack="true">
                                                                    </asp:TextBox>
                                                                </div>
                                                            </div>

                                                            <div class="col-md-2">
                                                                <div class="form-group">
                                                                    <label class="LabelColor">Date To</label>
                                                                    <asp:TextBox runat="server" ID="txtODDateTo" OnTextChanged="txtODDateTo_OnTextChanged"
                                                                        AutoPostBack="true" class="form-control datepicker">
                                                                    </asp:TextBox>
                                                                </div>
                                                            </div>

                                                            <div class="col-md-3">
                                                                <div class="form-group">
                                                                    <label class="LabelColor">Session</label>
                                                                    <asp:DropDownList runat="server" ID="ddlODSession" class="form-control select2"
                                                                        Style="width: 100%;" OnSelectedIndexChanged="ddlODSession_SelectedIndexChanged"
                                                                        AutoPostBack="true">
                                                                        <asp:ListItem Value="Full Day">Full Day</asp:ListItem>
                                                                        <asp:ListItem Value="First Half">First Half</asp:ListItem>
                                                                        <asp:ListItem Value="Second Half">Second Half</asp:ListItem>
                                                                    </asp:DropDownList>

                                                                </div>
                                                            </div>

                                                            <div class="col-md-2">
                                                                <div class="form-group">
                                                                    <label class="LabelColor">Days</label>
                                                                    <asp:TextBox runat="server" ID="txtODdays" Enabled="false" AutoComplete="off" class="form-control">
                                                                        <%--AutoPostBack="true" OnTextChanged="txtODdays_TextChanged">--%>
                                                                    </asp:TextBox>
                                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterMode="ValidChars"
                                                                        FilterType="Custom,Numbers" TargetControlID="txtODdays" ValidChars="0123456789.">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                </div>
                                                            </div>

                                                            <div class="col-md-2">
                                                                <div class="form-group">
                                                                    <label class="LabelColor">From Time</label>
                                                                    <asp:DropDownList runat="server" ID="txtODFTime" class="form-control select2" Style="width: 100%;"
                                                                        OnSelectedIndexChanged="txtODFTime_SelectedIndexChanged" AutoPostBack="true">
                                                                    </asp:DropDownList>
                                                                </div>
                                                            </div>

                                                            <div class="col-md-2">
                                                                <div class="form-group">
                                                                    <label class="LabelColor">Total Hours</label>
                                                                    <asp:TextBox runat="server" ID="txtODhrs" class="form-control" AutoPostBack="true"
                                                                        OnTextChanged="txtODhrs_TextChanged">
                                                                    </asp:TextBox>
                                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterMode="ValidChars"
                                                                        FilterType="Custom,Numbers" TargetControlID="txtODhrs" ValidChars="0123456789.">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                </div>
                                                            </div>

                                                            <div class="col-md-2">
                                                                <div class="form-group">
                                                                    <label class="LabelColor">To Time</label>
                                                                    <asp:DropDownList runat="server" ID="txtODTTime" class="form-control select2" Style="width: 100%;" Enabled="false">
                                                                        <%--OnSelectedIndexChanged="txtODTo_SelectedIndexChanged" AutoPostBack="true">--%>
                                                                    </asp:DropDownList>

                                                                </div>
                                                            </div>


                                                            <!-- end col-4 -->

                                                            <div class="col-md-3">
                                                                <div class="form-group">
                                                                    <label class="LabelColor">From Area</label>
                                                                    <asp:TextBox runat="server" ID="txtFromArea" class="form-control">
                                                                    </asp:TextBox>
                                                                </div>
                                                            </div>
                                                            <div class="col-md-3">
                                                                <div class="form-group">
                                                                    <label class="LabelColor">To Area</label>
                                                                    <asp:TextBox runat="server" ID="txtToArea" class="form-control">
                                                                    </asp:TextBox>
                                                                </div>
                                                            </div>
                                                            <div class="col-md-4">
                                                                <div class="form-group">
                                                                    <label class="LabelColor">Reason</label>
                                                                    <asp:TextBox runat="server" ID="txtODReason" onkeydown="return (event.keyCode!=222);" Style="resize: none"
                                                                        TextMode="MultiLine" class="form-control">
                                                                    </asp:TextBox>
                                                                </div>
                                                            </div>
                                                            <div class="col-md-4" runat="server" visible="false">
                                                                <div class="form-group">
                                                                    <label class="LabelColor">Applied On</label>
                                                                    <asp:TextBox runat="server" Style="resize: none" TextMode="MultiLine"
                                                                        ID="txtODapplied" class="form-control">
                                                                    </asp:TextBox>
                                                                </div>
                                                            </div>
                                                        </div>

                                                        <div class="row">
                                                            <br />
                                                            <div class="col-md-5"></div>
                                                            <asp:Button ID="btnApplyOD" runat="server" Text="Apply" CssClass="btn btn-success" OnClick="btnApplyOD_Click" />
                                                            <asp:Button ID="btnCancelOD" runat="server" Text="Clear" CssClass="btn btn-danger" OnClick="btnCancelOD_Click" />
                                                        </div>

                                                        <div class="row">
                                                            <!-- table start -->
                                                            <div class="col-md-12">
                                                                <div class="row">
                                                                    <asp:Repeater ID="Repeater3" runat="server" EnableViewState="true">
                                                                        <HeaderTemplate>
                                                                            <table id="example3" class="display table table-bordered table-hover">
                                                                                <thead>
                                                                                    <tr>
                                                                                        <th>S.No</th>
                                                                                        <th>WorkType</th>
                                                                                        <th>Session</th>
                                                                                        <th>FromDate</th>
                                                                                        <th>ToDate</th>
                                                                                        <th>Days</th>
                                                                                        <th>FromTime</th>
                                                                                        <th>ToTime</th>
                                                                                        <th>Total_Hours</th>
                                                                                        <th>FromArea</th>
                                                                                        <th>ToArea</th>
                                                                                        <th>Reason</th>
                                                                                        <th>Applied_On</th>
                                                                                        <th>ApprovalStatus</th>
                                                                                        <th>Mode</th>
                                                                                    </tr>
                                                                                </thead>
                                                                        </HeaderTemplate>
                                                                        <ItemTemplate>
                                                                            <tr>
                                                                                <td><%# Container.ItemIndex + 1 %></td>
                                                                                <td><%# Eval("WorkType")%></td>
                                                                                <td><%# Eval("Session")%></td>
                                                                                <td><%# Eval("ONDutyFromDate")%></td>
                                                                                <td><%# Eval("ONDutyToDate")%></td>
                                                                                <td><%# Eval("Days")%></td>
                                                                                <td><%# Eval("FDate")%></td>
                                                                                <td><%# Eval("TDate")%></td>
                                                                                <td><%# Eval("Total_hrs")%></td>
                                                                                <td><%# Eval("FromArea")%></td>
                                                                                <td><%# Eval("ToArea")%></td>
                                                                                <td><%# Eval("Reason")%></td>
                                                                                <td><%# Eval("Applied_on")%></td>
                                                                                <td><%# Eval("status")%></td>
                                                                                <td>
                                                                                    <asp:LinkButton ID="btnDeleteOD" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Delete"
                                                                                        Text="" OnCommand="btnDeleteOD_Command" CommandArgument='<%#Eval("Status1") %>' CommandName='<%# Eval("Auto_ID")%>'
                                                                                        CausesValidation="true" OnClientClick="return confirm('Are you sure you want to delete this On Duty details?');">
                                                                                    </asp:LinkButton>
                                                                                </td>
                                                                            </tr>
                                                                        </ItemTemplate>
                                                                        <FooterTemplate></table></FooterTemplate>
                                                                    </asp:Repeater>
                                                                </div>
                                                            </div>
                                                            <!-- table End -->
                                                        </div>
                                                    </div>
                                                </fieldset>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>

                                    <div class="tab-pane " id="tab_4">
                                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                            <ContentTemplate>
                                                <fieldset>
                                                    <div class="box-header with-border">
                                                        <h3 class="box-title">
                                                            <label for="exampleInputName">Shift Roster</label></h3>
                                                    </div>
                                                    <!-- begin row -->
                                                    <div class="row">
                                                        <div class="col-md-4">
                                                            <div class="form-group">
                                                                <label class="LabelColor">Roster Type</label>
                                                                <asp:DropDownList ID="ddlShiftRoster" Enabled="false" CssClass="form-control select2" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlShiftRoster_SelectedIndexChanged" Style="width: 100%"></asp:DropDownList>
                                                            </div>
                                                        </div>

                                                        <!-- end row -->
                                                        <div class="col-md-3">
                                                            <div class="form-group">
                                                                <label class="LabelColor">From Shift</label>
                                                                <asp:DropDownList ID="ddlFromShift" CssClass="form-control select2" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlShiftRoster_SelectedIndexChanged" Style="width: 100%"></asp:DropDownList>
                                                            </div>
                                                        </div>
                                                        <div class="col-md-3">
                                                            <div class="form-group">
                                                                <label class="LabelColor">To Shift</label>
                                                                <asp:DropDownList ID="ddlToShift" CssClass="form-control select2" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlShiftRoster_SelectedIndexChanged" Style="width: 100%"></asp:DropDownList>
                                                            </div>
                                                        </div>
                                                        <div class="col-md-2">
                                                            <div class="form-group">
                                                                <label class="LabelColor">New Shift Date</label>
                                                                <asp:TextBox runat="server" ID="txtNewShiftDate" class="form-control datepicker ">
                                                                </asp:TextBox>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <br />
                                                        <div class="col-md-5"></div>
                                                        <asp:Button ID="btnApplyShiftRoster" runat="server" Text="Apply" CssClass="btn btn-success" OnClick="btnApplyShiftRoster_Click" />
                                                        <asp:Button ID="btnCancelShiftRoster" runat="server" Text="Clear" CssClass="btn btn-danger" OnClick="btnCancelShiftRoster_Click" />
                                                    </div>
                                                    <div class="row">
                                                        <!-- table start -->
                                                        <div class="col-md-12">
                                                            <div class="row">
                                                                <asp:Repeater ID="Repeater4" runat="server" EnableViewState="true">
                                                                    <HeaderTemplate>
                                                                        <table id="example4" class="display table table-bordered table-hover">
                                                                            <thead>
                                                                                <tr>
                                                                                    <th>S.No</th>
                                                                                    <th>Roster</th>
                                                                                    <th>Prev Shift</th>
                                                                                    <th>New Shift</th>
                                                                                    <th>New Shiftdate</th>
                                                                                    <th>Status</th>
                                                                                    <th>Mode</th>
                                                                                </tr>
                                                                            </thead>
                                                                    </HeaderTemplate>
                                                                    <ItemTemplate>
                                                                        <tr>
                                                                            <td><%# Container.ItemIndex + 1 %></td>
                                                                            <td><%# Eval("Roster")%></td>
                                                                            <td><%# Eval("PrevShift")%></td>
                                                                            <td><%# Eval("NewShift")%></td>
                                                                            <td><%# Eval("NewShifDate")%></td>
                                                                            <td><%# Eval("Status")%></td>
                                                                            <td>
                                                                                <asp:LinkButton ID="btnDeleteRoster" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Delete"
                                                                                    Text="" OnCommand="btnDeleteRoster_Command" CommandArgument='<%#Eval("Status1") %>' CommandName='<%# Eval("Auto_ID")%>'
                                                                                    CausesValidation="true" OnClientClick="return confirm('Are you sure you want to delete this Shift Roster Request details?');">
                                                                                </asp:LinkButton>
                                                                            </td>
                                                                        </tr>
                                                                    </ItemTemplate>
                                                                    <FooterTemplate></table></FooterTemplate>
                                                                </asp:Repeater>
                                                            </div>
                                                        </div>
                                                        <!-- table End -->
                                                    </div>
                                                </fieldset>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>

                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </div>

    <script src="/assets/js/jquery.min.js"></script>
    <script src="/assets/js/jquery-ui.min.js"></script>
    <script src="/assets/adminlte/components/jquery/dist/jquery.min.js"></script>

    <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/xlsx/0.13.5/xlsx.full.min.js"></script>
    <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/xlsx/0.13.5/jszip.js"></script>

    <script src="/assets/lib/jquery-ui-1.12.1/jquery-ui.min.js"></script>
    <script src="/assets/js/loadingoverlay.min.js"></script>

    <script src="/assets/adminlte/components/jquery/dist/jquery.min.js"></script>
    <%--<script src="/assets/js/CoreExcel.js"></script>
    <script src="/assets/js/CoreExcel_xls.js"></script>--%>

    <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/xlsx/0.13.5/xlsx.full.min.js"></script>
    <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/xlsx/0.13.5/jszip.js"></script>
    <!--jqueryUI-->
    <script src="/assets/lib/jquery-ui-1.12.1/jquery-ui.min.js"></script>
    <script src="/assets/js/loadingoverlay.min.js"></script>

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
                "ordering": true,
                "searching": true,
                "scrollY": 350,
                "scrollX": true
            });
            $("#example2").DataTable({
                "destroy": true,
                'processing': true,
                "bPaginate": false,
                "bLengthChange": false,
                "bFilter": true,
                "bFilter": true,
                "bInfo": false,
                "bAutoWidth": false,
                "ordering": true,
                "searching": true,
                "scrollY": 350,
                "scrollX": true
            });
            $("#example3").DataTable({
                "destroy": true,
                'processing': true,
                "bPaginate": false,
                "bLengthChange": false,
                "bFilter": true,
                "bFilter": true,
                "bInfo": false,
                "bAutoWidth": false,
                "ordering": true,
                "searching": true,
                "scrollY": 350,
                "scrollX": true
            });
            $("#example4").DataTable({
                "destroy": true,
                'processing': true,
                "bPaginate": false,
                "bLengthChange": false,
                "bFilter": true,
                "bFilter": true,
                "bInfo": false,
                "bAutoWidth": false,
                "ordering": true,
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
                    $("#example").DataTable({
                        "destroy": true,
                        'processing': true,
                        "bPaginate": false,
                        "bLengthChange": false,
                        "bFilter": true,
                        "bFilter": true,
                        "bInfo": false,
                        "bAutoWidth": false,
                        "ordering": true,
                        "searching": true,
                        "scrollY": 350,
                        "scrollX": true
                    });
                    $("#example2").DataTable({
                        "destroy": true,
                        'processing': true,
                        "bPaginate": false,
                        "bLengthChange": false,
                        "bFilter": true,
                        "bFilter": true,
                        "bInfo": false,
                        "bAutoWidth": false,
                        "ordering": true,
                        "searching": true,
                        "scrollY": 350,
                        "scrollX": true
                    });
                    $("#example3").DataTable({
                        "destroy": true,
                        'processing': true,
                        "bPaginate": false,
                        "bLengthChange": false,
                        "bFilter": true,
                        "bFilter": true,
                        "bInfo": false,
                        "bAutoWidth": false,
                        "ordering": true,
                        "searching": true,
                        "scrollY": 350,
                        "scrollX": true
                    });
                    $("#example4").DataTable({
                        "destroy": true,
                        'processing': true,
                        "bPaginate": false,
                        "bLengthChange": false,
                        "bFilter": true,
                        "bFilter": true,
                        "bInfo": false,
                        "bAutoWidth": false,
                        "ordering": true,
                        "searching": true,
                        "scrollY": 350,
                        "scrollX": true
                    });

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

