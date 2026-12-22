<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Emp_ManAtt_Approval.aspx.cs" Inherits="HR_OT_OT_Approval" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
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
                    <h1><i class=" text-primary"></i>Miss Punch First Level Approval</h1>
                </section>
                <!-- Main content -->
                <section class="content">
                    <div class="row">
                        <div class="col-md-12">
                            <!-- Default box -->
                            <div class="box box-primary">
                                <div class="box-body">
                                    <div class="row">

                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label for="exampleInputName">From Date</label>
                                                <asp:TextBox ID="txtDate" MaxLength="20" class="form-control datepicker" AutoComplete="off" runat="server"></asp:TextBox>
                                                <asp:RequiredFieldValidator ControlToValidate="txtDate" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator1" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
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
                                        <div class="col-md-3" runat="server" visible="false">
                                            <div class="form-group">
                                                <label for="exampleInputName">Sub Section</label>
                                                <asp:DropDownList ID="ddlSubSection" runat="server" class="form-control select2">
                                                </asp:DropDownList>

                                            </div>
                                        </div>


                                    </div>
                                    <div class="row">
                                        <div class="col-md-12">
                                            <div class="col-md-3">
                                                <asp:Button ID="Button2" class="btn btn-primary" runat="server" Text="SEARCH" OnClick="btnSearch_Click" />
                                                <%--<asp:Button ID="Button3" class="btn btn-success" runat="server" Visible="false" Text="OT PROCESS" OnClick="btnSave_Click" />--%>
                                            </div>
                                            <div class="col-md-5"></div>
                                            <div class="col-md-2">
                                                <asp:CheckBox runat="server" ID="ChkSelect_ALL" class="form-control" Text=" Select ALL" OnCheckedChanged="ChkSelect_ALL_CheckedChanged" AutoPostBack="true" />
                                            </div>
                                            <div class="col=md-2">
                                                <asp:Button runat="server" ID="Approve_Sent" Text="Approve" class="btn btn-success" ValidationGroup="Validate_PayField" OnClientClick="ProgressBarShow();" OnClick="Approve_Sent_Click" />
                                                <asp:Button runat="server" ID="Reject_Sent" Text="Reject" class="btn btn-danger" ValidationGroup="Validate_PayField" OnClientClick="ProgressBarShow();" OnClick="Reject_Sent_Click" />
                                            </div>
                                        </div>
                                    </div> 
                                    <div class="row">
                                        <div class="col-md-12"> 
                                            <br /> 
                                            <asp:Repeater ID="Repeater1" runat="server" EnableViewState="true">
                                                <HeaderTemplate>
                                                    <table id="example" class="table table-hover table-striped">
                                                        <thead>
                                                            <tr>
                                                                <th>S. No</th>
                                                                <th>TokenNo</th>
                                                                <th>Name</th>
                                                                <th>INDate</th>
                                                                <th>INTime</th>
                                                                <th>OutDate</th>
                                                                <th>OutTime</th>
                                                                <th>Attendance Date</th>
                                                                <th>Mode</th>
                                                                <th>Select</th>
                                                            </tr>
                                                        </thead>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <tr>
                                                        <td><%# Container.ItemIndex + 1 %></td>
                                                        <td runat="server" visible="false"><%# Eval("Trans_ID")%></td>
                                                        <td><%# Eval("EmpNo")%></td>
                                                        <td><%# Eval("FirstName")%></td>
                                                        <td><%# Eval("TimeIn")%></td>
                                                        <td><%# Eval("LogTimeIn")%></td>
                                                        <td><%# Eval("TimeOut")%></td>                                                        
                                                        <td><%# Eval("LogTimeOut")%></td>
                                                        <td><%# Eval("AttnDate")%></td>
                                                        <%--<td><%# Eval("AttnStatus")%></td>--%>
                                                        <td runat="server" visible="true">
                                                            <asp:LinkButton ID="GridApproval_Grid" class="btn btn-primary btn-sm fa fa-check-square" runat="server" ToolTip="Approve"
                                                                Text="" OnCommand="GridApprovalClick" CommandArgument='<%# Eval("Trans_ID")%>'>
                                                            </asp:LinkButton>
                                                            <asp:LinkButton ID="btnDeleteGrid" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Delete"
                                                                Text=" " CommandArgument="Delete" OnCommand="GridDeleteClick" CommandName='<%# Eval("Trans_ID")%>'
                                                                CausesValidation="true" OnClientClick="return confirm('Are you sure want to Reject this Item ?');">
                                                            </asp:LinkButton>
                                                        </td>
                                                        <td>
                                                            <asp:CheckBox ID="ChkPay_Select" Text="" runat="server"  />
                                                        </td>
                                                    </tr>
                                                </ItemTemplate>
                                                <FooterTemplate></table></FooterTemplate>
                                            </asp:Repeater>



                                        </div>
                                        <!-- /.col -->
                                    </div>


                                </div>
                                <!-- /.box-body -->

                                <!-- /.box-footer-->
                            </div>
                            <!-- /.box -->
                        </div>

                    </div>

                </section>
                <!-- /.content -->
            </ContentTemplate>
        </asp:UpdatePanel>

    </div>
</asp:Content>

