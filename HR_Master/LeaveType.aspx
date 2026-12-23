<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="LeaveType.aspx.cs" Inherits="HR_Master_LeaveType" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="content" class="content-wrapper">
        <section class="content">
            <asp:Label ID="lblErrMsg" runat="server" Style="color: red; font-size: x-large"></asp:Label>
            <h1 class="page-header">LeaveType </h1>
            <div class="row">
                <div class="col-md-12">
                    <!-- begin panel -->
                    <div class="panel panel-inverse">
                        <div class="panel-body">
                            <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                <ContentTemplate>
                                    <div class="row">
                                        <div class="col-md-12">
                                            <div class="row">
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <asp:HiddenField ID="htnid" runat="server" />
                                                        <label>LeaveType</label>
                                                        <asp:TextBox runat="server" ID="leavetype" class="form-control" Style="width: 100%;"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>ShortName</label>
                                                        <asp:TextBox runat="server" ID="ShortName" class="form-control" Style="width: 100%;"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-md-2">
                                                    <div class="form-group">
                                                        <br />
                                                        <br />
                                                        <asp:CheckBox ID="CheckBox1" runat="server" />
                                                        <%--OnCheckedChanged="chkExment_CheckedChanged" --%>
                                                        <span class="LabelColor">Fixed</span>
                                                    </div>
                                                </div><div class="col-md-2">
                                                    <div class="form-group">
                                                        <br />
                                                        <br />
                                                        <asp:CheckBox ID="Checkman" runat="server" />
                                                        <%--OnCheckedChanged="chkExment_CheckedChanged" --%>
                                                        <span class="LabelColor">Manual Attendance</span>
                                                    </div>
                                                </div>
                                                <div class="col-md-2" runat="server" visible="false">
                                                    <div class="form-group">
                                                        <br />
                                                        <br />
                                                        <asp:CheckBox ID="CheckMulti" runat="server" />
                                                        <%--OnCheckedChanged="chkExment_CheckedChanged" --%>
                                                        <span class="LabelColor">Multiple Dates</span>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-md-4"></div>
                                                <div class="col-md-4">
                                                    <div class="form-group">
                                                        <br />
                                                        <asp:Button runat="server" ID="btnSave" Text="Save" class="btn btn-success"
                                                            ValidationGroup="ValidateDept_Field" OnClick="btnSave_Click" />
                                                        <asp:Button runat="server" ID="btnClear" AutoPostBacK="true" Text="Clear" class="btn btn-danger"
                                                            OnClick="btnClear_Click" />
                                                    </div>
                                                </div>
                                                <div class="col-md-4"></div>
                                            </div>
                                            <!--  endRow-->
                                            <!--Repeater View Start-->
                                            <div class="row">
                                                <div class="col-md-12">
                                                    <asp:Repeater ID="Repeater1" runat="server" EnableViewState="false">
                                                        <HeaderTemplate>
                                                            <table id="example" class="display table">
                                                                <thead>
                                                                    <tr>
                                                                        <th>S.No</th>
                                                                        <th>LeaveType</th>
                                                                        <th>ShortName</th>
                                                                        <th>Fixed</th>
                                                                        <th>Manual Attendence</th>
                                                                        <th runat="server" visible="false">Multiple Dates</th>
                                                                        <th>Mode</th>
                                                                    </tr>
                                                                </thead>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <tr>
                                                                <td><%# Container.ItemIndex + 1 %></td>
                                                                <td><%# Eval("LeaveType")%></td>
                                                                <td><%# Eval("ShortName")%></td>
                                                                <td>
                                                                    <asp:CheckBox runat="server" ID="check" Enabled="false" Checked='<%#Eval("fixed") %>' /></td>
                                                                <td>
                                                                    <asp:CheckBox runat="server" ID="checkMan" Enabled="false" Checked='<%#Eval("visible") %>' /></td> 
                                                                <td runat="server" visible="false">
                                                                    <asp:CheckBox runat="server" ID="checkManMul" Enabled="false" Checked='<%#Eval("MultiDateOpt") %>' /></td>
                                                                <td>
                                                                    <asp:LinkButton ID="btnEditEnquiry_Grid" class="btn btn-success btn-sm fa fa-pencil" runat="server" ToolTip="Edit"
                                                                        Text="" OnCommand="btnEditEnquiry_Grid_Command" CommandArgument="Edit" CommandName='<%# Eval("id")%>'></asp:LinkButton>
                                                                    <asp:LinkButton ID="btnDeleteEnquiry_Grid" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Delete"
                                                                        Text="" OnCommand="GridDeleteEnquiryClick" CommandArgument="Delete" CommandName='<%# Eval("id")%>'
                                                                        CausesValidation="true" OnClientClick="return confirm('Are you sure you want to delete this Leavetype?');">
                                                    </asp:LinkButton>
                                                                </td>
                                                            </tr>
                                                        </ItemTemplate>
                                                        <FooterTemplate></table></FooterTemplate>
                                                    </asp:Repeater>
                                                    <!--Repeator End-->
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </div>

</asp:Content>

