<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Department_Allot.aspx.cs" Inherits="Department_Allot" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript">
        function SaveMsgAlert(msg) {
            alert(msg);
        }
        $('.datepicker').datepicker({
            format: "dd/mm/yyyy",
            autoclose: true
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
                }
            });
        };
    </script>
    <!-- begin #content -->
    <div id="content" class="content-wrapper">
        <section class="content">
            <asp:UpdatePanel runat="server" ID="UpdatePanel1">
                <ContentTemplate>
                    <!-- begin breadcrumb -->
                    <ol class="breadcrumb pull-right">
                        <li><a href="javascript:;">HR Master</a></li>
                        <li class="active">Department Allocation</li>
                    </ol>
                    <!-- end breadcrumb -->
                    <!-- begin page-header -->
                    <h1 class="page-header">Department Allocation</h1>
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
                                            <div class="col-md-2" runat="server" visible="false">
                                                <div class="form-group">
                                                    <label>Token No</label>
                                                    <asp:DropDownList runat="server" ID="ddlTkno" class="form-control select2" Style="width: 100%;" AutoPostBack="true">
                                                    </asp:DropDownList>
                                                    <asp:HiddenField ID="hfID" runat="server" />
                                                </div>
                                            </div>
                                            <!-- end col-4 -->
                                            <!-- begin col-4 -->
                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>Date</label>
                                                    <asp:TextBox ID="txtdate" runat="server" Class="form-control datepicker"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>Shift</label>
                                                    <asp:DropDownList ID="ddlshift" runat="server" Class="form-control select2"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <!-- end col-4 -->
                                            <!-- begin col-4 -->
                                            <!-- end col-4 -->
                                        </div>
                                        <!-- begin row -->
                                        <div class="row">
                                            <!-- begin col-4 -->
                                            <div class="col-md-2" runat="server" visible="true">
                                                <div class="form-group">
                                                    <label>EmpNo</label>
                                                    <asp:DropDownList runat="server" ID="ddlempno" class="form-control select2" Style="width: 100%;" AutoPostBack="true" OnSelectedIndexChanged="ddlempno_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <!-- end col-4 -->
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Employee Name</label>
                                                    <asp:Label runat="server" ID="txtEmpName" class="form-control" BackColor="#F3F3F3"></asp:Label>
                                                </div>
                                            </div>

                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Designation</label>
                                                    <asp:Label runat="server" ID="txtdesignation" class="form-control" BackColor="#F3F3F3"></asp:Label>
                                                </div>
                                            </div>
                                            <div class="col-md-2" runat="server" visible="true">
                                                <div class="form-group">
                                                    <label>Allocation Department</label>
                                                    <asp:DropDownList runat="server" ID="ddldeptallot" class="form-control select2" Style="width: 100%;" AutoPostBack="true" OnSelectedIndexChanged="ddlempno_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-md-2" runat="server" visible="true">
                                                <div class="form-group">
                                                    <label>Category</label>
                                                    <asp:DropDownList runat="server" ID="ddlCategroy" class="form-control select2" Style="width: 100%;" AutoPostBack="true" OnSelectedIndexChanged="ddlempno_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-md-2" runat="server" visible="true">
                                                <div class="form-group">
                                                    <label>Work Type</label>
                                                    <asp:DropDownList runat="server" ID="ddlWorkType" class="form-control select2" Style="width: 100%;">
                                                        <asp:ListItem Text="REGULAR" Value="1"></asp:ListItem>
                                                        <asp:ListItem Text="OT" Value="0"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-md-2" runat="server" visible="true">
                                                <div class="form-group">
                                                    <label>Type</label>
                                                    <asp:DropDownList runat="server" ID="ddlType" class="form-control select2" Style="width: 100%;">
                                                        <asp:ListItem Text="Leader" Value="1"></asp:ListItem>
                                                        <asp:ListItem Text="Worker" Value="0"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-md-2" runat="server" visible="true">
                                                <div class="form-group">
                                                    <label>Hours</label>
                                                    <asp:TextBox runat="server" ID="txthours" class="form-control" Style="width: 100%;">
                                                    </asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-md-2">
                                                <br />
                                                <asp:Button ID="btnadd" class="btn btn-primary" runat="server" Text="Add" OnClick="btnadd_Click" />

                                            </div>

                                            <!-- begin col-4 -->
                                            <div class="col-md-4" runat="server" visible="false">

                                                <div class="form-group">
                                                    <br />
                                                    <asp:Button runat="server" ID="btnReport" Text="Report" class="btn btn-success" />
                                                </div>
                                            </div>
                                            <!-- end col-4 -->
                                            <div class="col-md-4"></div>
                                        </div>
                                        <div class="row" style="padding-top: 1.5%" runat="server">

                                            <div class="col-md-4" runat="server" visible="false">
                                                <asp:FileUpload runat="server" ID="FileUpload" class="form-control" />
                                            </div>

                                            <div class="col-md-2" runat="server" visible="false">
                                                <asp:Button runat="server" ID="btnExcelUpload" class="btn btn-success"
                                                    Text="Upload" OnClick="btnExcelUpload_Click" />
                                            </div>
                                            <!-- table start -->
                                            <div class="col-md-12">
                                                <div class="row">
                                                    <asp:Repeater ID="Repeater1" runat="server" EnableViewState="false">
                                                        <HeaderTemplate>
                                                            <table id="example" class="display table">
                                                                <thead>
                                                                    <tr>
                                                                        <th>EmpNo</th>
                                                                        <th>EmpName</th>
                                                                        <th>Designation</th>
                                                                        <th>Allocated Department</th>
                                                                        <th>Mode</th>
                                                                    </tr>
                                                                </thead>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <tr>
                                                                <td><%# Eval("EmpNo")%></td>
                                                                <td><%# Eval("EmpName")%></td>
                                                                <td><%# Eval("Designation")%></td>
                                                                <td><%# Eval("Dept_Allot")%></td>
                                                                <td>
                                                                    <asp:LinkButton ID="btnDeleteEnquiry_Grid" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Delete"
                                                                        Text="" OnCommand="btnDeleteEnquiry_GridClick" CommandArgument="Delete" CommandName='<%# Eval("EmpNo")%>'
                                                                        CausesValidation="true" OnClientClick="return confirm('Are you sure you want to delete this Qualification details?');">
                                                                    </asp:LinkButton>
                                                                </td>

                                                            </tr>
                                                        </ItemTemplate>
                                                        <FooterTemplate></table></FooterTemplate>
                                                    </asp:Repeater>
                                                </div>
                                            </div>
                                            <!-- table End -->

                                            <!-- begin row -->
                                            <div class="row">
                                                <div class="col-md-4"></div>
                                                <!-- begin col-4 -->
                                                <div class="col-md-4">
                                                    <div class="form-group">
                                                        <br />
                                                        <asp:Button runat="server" ID="btnSave" Text="Save" class="btn btn-success" OnClick="btnSave_Click" />
                                                        <asp:Button runat="server" ID="btnClear" Text="Clear" class="btn btn-danger" OnClick="btnClear_Click" />
                                                        <asp:Button ID="btnBack" class="btn btn-default" runat="server" Text="Back To List" OnClick="btnBack_Click" />
                                                    </div>
                                                </div>
                                                <!-- end col-4 -->
                                                <div class="col-md-4"></div>
                                            </div>
                                            <!-- end row -->

                                        </div>
                                    </div>
                                </div>
                                <!-- end panel -->
                            </div>
                            <!-- end col-12 -->
                        </div>
                        <!-- end row -->
                </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="btnReport" />
                    <asp:PostBackTrigger ControlID="btnExcelUpload" />
                </Triggers>
            </asp:UpdatePanel>
        </section>
    </div>
    <!-- end #content -->

</asp:Content>

