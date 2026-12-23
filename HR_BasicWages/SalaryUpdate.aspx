<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="SalaryUpdate.aspx.cs" Inherits="HR_BasicWages_SalaryUpdate" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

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
                    $('.datepicker').datepicker({
                        autoclose: true,
                        format: 'dd/mm/yyyy'
                    });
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
                <li class="active">Salary Update</li>
            </ol>
            <!-- end breadcrumb -->
            <!-- begin page-header -->
            <h1 class="page-header">Salary Update</h1>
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
                                                    <asp:DropDownList runat="server" ID="ddlWages" class="form-control select2"
                                                        AutoPostBack="true" Style="width: 100%;"
                                                        OnSelectedIndexChanged="ddlWages_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <!-- end col-4 -->

                                            <!-- begin col-4 -->
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Token No</label>
                                                    <asp:TextBox runat="server" ID="txtTokenNo" class="form-control" ReadOnly="true"
                                                        AutoPostBack="true" OnTextChanged="txtTokenNo_TextChanged"></asp:TextBox>
                                                </div>
                                            </div>
                                            <!-- end col-4 -->
                                            <!-- begin col-4 -->
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Machine ID</label>
                                                    <asp:DropDownList runat="server" ID="txtMachineID" class="form-control select2"
                                                        AutoPostBack="true" Style="width: 100%;"
                                                        OnSelectedIndexChanged="txtMachineID_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <!-- end col-4 -->
                                        </div>
                                        <!-- end row -->
                                        <!-- begin row -->
                                        <div class="row">
                                            <!-- begin col-4 -->
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Employee Name</label>
                                                    <asp:Label runat="server" ID="txtEmpName" class="form-control" BackColor="#F3F3F3"></asp:Label>
                                                </div>
                                            </div>
                                            <!-- end col-4 -->
                                            <!-- begin col-4 -->
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Department</label>
                                                    <asp:Label runat="server" ID="txtDepartment" class="form-control" BackColor="#F3F3F3"></asp:Label>
                                                </div>
                                            </div>
                                            <!-- end col-4 -->
                                            <!-- begin col-4 -->
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>DOJ</label>
                                                    <asp:Label runat="server" ID="txtDOJ" class="form-control" BackColor="#F3F3F3"></asp:Label>
                                                </div>
                                            </div>
                                            <!-- end col-4 -->
                                        </div>
                                        <!-- end row -->
                                        <!-- begin row -->
                                        <div class="row">
                                            <!-- begin col-4 -->
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label class="col-md-12">Salary Type</label>
                                                    <%-- <div class="col-md-8">--%>
                                                    <label class="checkbox-inline">
                                                        <asp:CheckBox ID="chkNewWages" runat="server" AutoPostBack="true"
                                                            OnCheckedChanged="chkNewWages_CheckedChanged" />New Salary
                                       
                                                    </label>
                                                    <label class="checkbox-inline">
                                                        <asp:CheckBox ID="chkOldWages" runat="server" AutoPostBack="true"
                                                            OnCheckedChanged="chkOldWages_CheckedChanged" />Salary Increment
                                       
                                                    </label>
                                                    <%--</div>--%>
                                                </div>
                                            </div>
                                            <!-- end col-4 -->
                                            <!-- begin col-4 -->
                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>CTC OLD Salary</label>
                                                    <asp:TextBox runat="server" ID="txtOldSalary" class="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <!-- end col-4 -->
                                            <!-- begin col-4 -->
                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>CTC New Salary</label>
                                                    <asp:TextBox runat="server" ID="txtNewSalary" class="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-md-2" runat="server" visible="false">
                                                <div class="form-group">
                                                    <label>OLD Allowance</label>
                                                    <asp:TextBox runat="server" ID="txtOLD_Allowance" ForeColor="Black" Font-Bold="true" class="form-control"
                                                        Text="0" Enabled="false" BackColor="LightGray"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-md-2" runat="server" visible="false">
                                                <div class="form-group">
                                                    <label>Allowance</label>
                                                    <asp:TextBox runat="server" ID="txtAllowance_Amt" class="form-control" Text="0"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-md-2" runat="server">
                                                <div class="form-group">
                                                    <label>Revesion Date</label>
                                                    <asp:TextBox runat="server" ID="txtRevesion_date" class="form-control datepicker" Text="0"></asp:TextBox>
                                                </div>
                                            </div>
                                            <!-- end col-4 -->
                                        </div>
                                        <!-- end row -->

                                        <div class="row" runat="server" visible="false">
                                            <!-- begin col-4 -->
                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>Basic</label>
                                                    <asp:TextBox runat="server" ID="txtbasic" class="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <!-- end col-4 -->

                                            <!-- begin col-4 -->
                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>DA </label>
                                                    <asp:TextBox runat="server" ID="txtda" class="form-control"></asp:TextBox>
                                                </div>
                                            </div>


                                            <!-- begin col-4 -->
                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>HRA</label>
                                                    <asp:TextBox runat="server" ID="txthra" class="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>Conveyance Allowance</label>
                                                    <asp:TextBox runat="server" ID="txtConv" class="form-control"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>Other Allowance</label>
                                                    <asp:TextBox runat="server" ID="txtother" class="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>


                                        <!-- begin row -->
                                        <div class="row">
                                            <div class="col-md-4"></div>
                                            <!-- begin col-4 -->
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <br />
                                                    <asp:Button runat="server" ID="btnSave" Text="Save" class="btn btn-success"
                                                        OnClick="btnSave_Click" />
                                                    <asp:Button runat="server" ID="btnClear" Text="Clear" class="btn btn-danger"
                                                        OnClick="btnClear_Click" />
                                                </div>
                                            </div>
                                            <!-- end col-4 -->
                                            <div class="col-md-4"></div>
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
                                                                    <th>Revesion Date</th>
                                                                    <th runat="server" visible="false">Basic</th>
                                                                    <th runat="server" visible="false">DA</th>
                                                                    <th runat="server" visible="false">HRA</th>
                                                                    <th runat="server" visible="false">Conv Allow.</th>
                                                                    <th runat="server" visible="false">other Allowance</th>
                                                                    <th>Mode</th>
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
                                                            <td><%# Eval("Revesion_date")%></td>
                                                            <td runat="server" visible="false"><%# Eval("Basic")%></td>
                                                            <td runat="server" visible="false"><%# Eval("DA")%></td>
                                                            <td runat="server" visible="false"><%# Eval("HRA")%></td>
                                                            <td runat="server" visible="false"><%# Eval("Conv")%></td>
                                                            <td runat="server" visible="false"><%# Eval("other")%></td>
                                                            <td>
                                                                <%--<asp:LinkButton ID="btnApprvEnquiry_Grid" class="btn btn-success btn-sm fa fa-check"  runat="server" ToolTip="Approve" 
                                           Text="" OnCommand="GridApproveEnquiryClick" CommandArgument='<%#Eval("Payroll_EmpNo")+","+ Eval("ExistingCode")%>' CommandName='<%# Eval("MachineID")%>'
                                           CausesValidation="true" OnClientClick="return confirm('Are you sure you want to Approve this Employee details?');">
                                     </asp:LinkButton>--%>
                                                                <asp:LinkButton ID="btnCancelEnquiry_Grid" class="btn btn-danger btn-sm fa fa-times" runat="server" ToolTip="Decline"
                                                                    Text="" OnCommand="GridCancelEnquiryClick" CommandArgument='<%#Eval("Payroll_EmpNo")+","+ Eval("ExistingCode")%>' CommandName='<%# Eval("MachineID")%>'
                                                                    CausesValidation="true" OnClientClick="return confirm('Are you sure you want to Delete this Employee details?');">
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

