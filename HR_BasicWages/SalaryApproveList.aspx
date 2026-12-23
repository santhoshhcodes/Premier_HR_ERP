<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="SalaryApproveList.aspx.cs" Inherits="HR_BasicWages_SalaryApproveList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script src="assets/js/master_list_jquery.min.js"></script>
    <script src="assets/js/master_list_jquery-ui.min.js"></script>
    <link href="assets/css/master_list_jquery-ui.css" rel="stylesheet" type="text/css" />
    <script>
        $(document).ready(function () {
            $('#example').dataTable();
        });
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
            prm.add_endRequest(function (sender, e) {
                if (sender._postBackSettings.panelsToUpdate != null) {
                    $('#example').dataTable();
                    $('.select2').select2();
                }
            });
        };
</script>

    <!-- begin #content -->
    <div id="content" class="content-wrapper">
        <section class="content">
            <!-- begin breadcrumb -->
            <ol class="breadcrumb pull-right">
                <li><a href="javascript:;">Basic Update</a></li>
                <li class="active">Salary Approved List</li>
            </ol>
            <!-- end breadcrumb -->
            <!-- begin page-header -->
            <h1 class="page-header">Salary Approved List</h1>
            <!-- end page-header -->

            <!-- begin row -->
            <div class="row">
                <!-- begin col-12 -->
                <div class="col-md-12">
                    <!-- begin panel -->
                    <div class="panel panel-inverse">
                        <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                            <ContentTemplate>
                                <div class="panel-body">
                                    <div class="form-group">
                                        <!-- begin row -->
                                        <div class="row">
                                            <!-- begin col-4 -->
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Wages Type</label>
                                                    <asp:DropDownList runat="server" ID="ddlWages" class="form-control select2" Style="width: 100%;">
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ControlToValidate="ddlWages" InitialValue="-Select-" Display="Dynamic" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator1" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                               </asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                            <!-- end col-4 -->

                                            <!-- begin col-4 -->
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label class="col-md-12">Salary Type</label>
                                                    <label class="checkbox-inline">
                                                        <asp:CheckBox ID="chkNewWages" runat="server" AutoPostBack="true"
                                                            OnCheckedChanged="chkNewWages_CheckedChanged" />New Salary
                                       
                                                    </label>
                                                    <label class="checkbox-inline">
                                                        <asp:CheckBox ID="chkOldWages" runat="server" AutoPostBack="true"
                                                            OnCheckedChanged="chkOldWages_CheckedChanged" />Salary Increment
                                       
                                                    </label>

                                                </div>
                                            </div>
                                            <!-- end col-4 -->
                                            <!-- begin col-4 -->
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <br />
                                                    <asp:Button runat="server" ID="btnSearch" Text="Search"
                                                        ValidationGroup="Validate_Field" class="btn btn-success"
                                                        OnClick="btnSearch_Click" />

                                                </div>
                                            </div>
                                            <!-- end col-4 -->
                                        </div>
                                        <!-- end row -->


                                        <!-- table start -->
                                        <div class="col-md-12">
                                            <div class="row">
                                                <asp:Repeater ID="Repeater1" runat="server" EnableViewState="false">
                                                    <HeaderTemplate>
                                                        <table id="example" class="display table">
                                                            <thead>
                                                                <tr>
                                                                    <%--<th>MachineID</th>--%>
                                                                    <th>TokenNo</th>
                                                                    <th>EmpName</th>
                                                                    <th>DOJ</th>
                                                                    <th>Department</th>
                                                                    <th>Old Salary</th>
                                                                    <th>New Salary</th>
                                                                    <th runat="server" visible="false">Old Allow.</th>
                                                                    <th runat="server" visible="false">Allowance</th>
                                                                    <th runat="server" visible="false">Basic_Sal_Part </th>
                                                                    <th runat="server" visible="false">DA_Sal_Part </th>
                                                                    <th runat="server" visible="false">HRA_Sal_Part </th>
                                                                </tr>
                                                            </thead>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <tr>
                                                            <%--<td><%# Eval("MachineID")%></td>--%>
                                                            <td><%# Eval("ExistingCode")%></td>
                                                            <td><%# Eval("FirstName")%></td>
                                                            <td><%# Eval("DOJ")%></td>
                                                            <td><%# Eval("DeptName")%></td>
                                                            <td><%# Eval("OLD_Salary")%></td>
                                                            <td><%# Eval("New_Salary")%></td>
                                                            <td runat="server" visible="false"><%# Eval("OLD_Alllowance2")%></td>
                                                            <td runat="server" visible="false"><%# Eval("Alllowance2")%></td>
                                                            <td runat="server" visible="false"><%# Eval("Basic")%></td>
                                                            <td runat="server" visible="false"><%# Eval("DA")%></td>
                                                            <td runat="server" visible="false"><%# Eval("HRA")%></td>

                                                        </tr>
                                                    </ItemTemplate>
                                                    <FooterTemplate></table></FooterTemplate>
                                                </asp:Repeater>
                                            </div>
                                        </div>
                                        <!-- table End -->

                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                    <!-- end panel -->
                </div>
                <!-- end col-12 -->
            </div>
            <!-- end row -->
        </section>
    </div>
    <!-- end #content -->


</asp:Content>

