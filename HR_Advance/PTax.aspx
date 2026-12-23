<%@ Page Title="P.Tax" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="PTax.aspx.cs" Inherits="HR_Advance_PTax" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript">
        function SaveMsgAlert(msg) {
            alert(msg);
        }
    </script>

    <!-- begin #content -->
    <div id="content" class="content-wrapper">
        <section class="content">
            <!-- begin breadcrumb -->
            <ol class="breadcrumb pull-right">
                <li><a href="javascript:;">Manual Entry</a></li>
                <li class="active">P.Tax</li>
            </ol>
            <!-- end breadcrumb -->
            <h1 class="page-header">P.Tax</h1>

            <div class="row">
                <div class="col-md-12">
                    <div class="panel panel-inverse">
                        <div class="panel-body">

                            <div class="row">
                                <div class="col-md-4">
                                    <div class="form-group">
                                        <label>Grade Type</label>
                                        <asp:DropDownList ID="ddlWagesType" runat="server" CssClass="form-control select2" AutoPostBack="true" OnSelectedIndexChanged="ddlWagesType_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-md-8">
                                    <%-- plain table (not class="table") so the master page DataTable plugin does not touch the inputs --%>
                                    <asp:Repeater ID="Repeater1" runat="server">
                                        <HeaderTemplate>
                                            <table class="table-bordered" style="width: 100%; border-collapse: collapse;">
                                                <thead>
                                                    <tr style="background: #f4f4f4;">
                                                        <th style="width: 10%; padding: 8px;">S.No</th>
                                                        <th style="padding: 8px;">From Amount</th>
                                                        <th style="padding: 8px;">To Amount</th>
                                                        <th style="padding: 8px;">P.Tax Amount</th>
                                                    </tr>
                                                </thead>
                                                <tbody>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <tr>
                                                <td style="padding: 6px;">
                                                    <asp:HiddenField ID="hfID" runat="server" Value='<%# Eval("ID") %>' />
                                                    <asp:Label ID="lblSNo" runat="server" Text='<%# Eval("SNo") %>'></asp:Label>
                                                </td>
                                                <td style="padding: 6px;">
                                                    <asp:TextBox ID="txtFrom" runat="server" CssClass="form-control" Text='<%# Eval("FromAmt") %>' ReadOnly='<%# !EditMode %>'></asp:TextBox>
                                                </td>
                                                <td style="padding: 6px;">
                                                    <asp:TextBox ID="txtTo" runat="server" CssClass="form-control" Text='<%# Eval("ToAmt") %>' placeholder="Above" ReadOnly='<%# !EditMode %>'></asp:TextBox>
                                                </td>
                                                <td style="padding: 6px;">
                                                    <asp:TextBox ID="txtPTax" runat="server" CssClass="form-control" Text='<%# Eval("PTaxAmt") %>' ReadOnly='<%# !EditMode %>'></asp:TextBox>
                                                </td>
                                            </tr>
                                        </ItemTemplate>
                                        <FooterTemplate></tbody></table></FooterTemplate>
                                    </asp:Repeater>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-md-8">
                                    <div class="form-group">
                                        <br />
                                        <asp:Button runat="server" ID="btnEdit" Text="Edit" CssClass="btn btn-primary" OnClick="btnEdit_Click" />
                                        <asp:Button runat="server" ID="btnSave" Text="Save" CssClass="btn btn-success" OnClick="btnSave_Click" />
                                        <asp:Button runat="server" ID="btnReset" Text="Cancel" CssClass="btn btn-default" OnClick="btnReset_Click" />
                                    </div>
                                </div>
                            </div>

                        </div>
                    </div>
                </div>
            </div>
        </section>
    </div>
    <!-- end #content -->

</asp:Content>
