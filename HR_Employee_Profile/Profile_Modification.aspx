<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Profile_Modification.aspx.cs" Inherits="HR_BasicWages_SalaryUpdate" %>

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
                <li class="active">Profile Modification</li>
            </ol>
            <!-- end breadcrumb -->
            <!-- begin page-header -->
            <h1 class="page-header">Profile Modification</h1>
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
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Machine ID</label>
                                                    <asp:DropDownList runat="server" ID="txtMachineID" class="form-control select2"
                                                        AutoPostBack="true" Style="width: 100%;"
                                                        OnSelectedIndexChanged="txtMachineID_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Token No</label>
                                                    <asp:TextBox runat="server" ID="txtTokenNo" class="form-control" ReadOnly="true"
                                                        AutoPostBack="true" OnTextChanged="txtTokenNo_TextChanged"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Employee Name</label>
                                                    <asp:TextBox runat="server" ID="txtEmpName" class="form-control"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Category</label>
                                                    <asp:DropDownList runat="server" ID="ddlCategory" class="form-control select2">
                                                        <%--AutoPostBack="true" OnSelectedIndexChanged="ddlCategory_OnSelectedIndexChanged">--%>
                                                        <asp:ListItem Value="0" Text="-Select-"></asp:ListItem>
                                                        <asp:ListItem Value="STAFF" Text="STAFF"></asp:ListItem>
                                                        <asp:ListItem Value="SUB-STAFF" Text="SUB-STAFF"></asp:ListItem>
                                                        <asp:ListItem Value="WORKER" Text="WORKER"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Sub Category</label>
                                                    <asp:DropDownList runat="server" ID="ddlSubCategory" class="form-control select2">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Shift</label>
                                                    <asp:DropDownList runat="server" ID="ddlShift" class="form-control select2">
                                                        <asp:ListItem Value="0" Text="-Select-"></asp:ListItem>
                                                        <asp:ListItem Value="GENERAL" Text="GENERAL"></asp:ListItem>
                                                        <asp:ListItem Value="SHIFT" Text="SHIFT"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Department</label>
                                                    <asp:DropDownList runat="server" ID="ddlDeptName" class="form-control select2"
                                                       AutoPostBack="true" OnSelectedIndexChanged="ddlDeptName_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Sub Department</label>
                                                    <asp:DropDownList runat="server" ID="ddlSubDeptName" class="form-control select2"
                                                        AutoPostBack="true" OnSelectedIndexChanged="ddlSubDeptName_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>Postion Name</label>
                                                    <asp:DropDownList runat="server" ID="ddlWorkArea" class="form-control select2">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>Sub Division</label>
                                                    <asp:DropDownList runat="server" ID="ddlSubDivision" class="form-control select2">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>Employee MobileNo</label>
                                                    <asp:TextBox runat="server" ID="txtEmpMobileNo" class="form-control"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>PF No</label>
                                                    <asp:TextBox runat="server" ID="txtPFNo" class="form-control"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>ESI No</label>
                                                    <asp:TextBox runat="server" ID="txtESINo" class="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>OT Eligible</label>
                                                    <asp:DropDownList ID="ddlOTEligible" runat="server" class="form-control select2"
                                                        Style="width: 100%;">
                                                        <asp:ListItem Value="-Select-" Text="-Select-"></asp:ListItem>
                                                        <asp:ListItem Value="Yes" Text="Yes"></asp:ListItem>
                                                        <asp:ListItem Value="No" Text="No"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>Holiday Eligible</label>
                                                    <asp:DropDownList ID="ddlHolidayEligible" runat="server" class="form-control select2"
                                                        Style="width: 100%;">
                                                        <asp:ListItem Value="-Select-" Text="-Select-"></asp:ListItem>
                                                        <asp:ListItem Value="Yes" Text="Yes"></asp:ListItem>
                                                        <asp:ListItem Value="No" Text="No"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>UAN</label>
                                                    <asp:TextBox runat="server" ID="txtUAN" class="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>Week Off</label>
                                                    <asp:DropDownList ID="ddlWeekOff" runat="server" class="form-control select2"
                                                        Width="100%">
                                                        <asp:ListItem Value="0" Text="-Select-"></asp:ListItem>
                                                        <asp:ListItem Value="Sunday" Text="Sunday"></asp:ListItem>
                                                        <asp:ListItem Value="Monday" Text="Monday"></asp:ListItem>
                                                        <asp:ListItem Value="Tuesday" Text="Tuesday"></asp:ListItem>
                                                        <asp:ListItem Value="Wednesday" Text="Wednesday"></asp:ListItem>
                                                        <asp:ListItem Value="Thursday" Text="Thursday"></asp:ListItem>
                                                        <asp:ListItem Value="Friday" Text="Friday"></asp:ListItem>
                                                        <asp:ListItem Value="Saturday" Text="Saturday"></asp:ListItem>
                                                        <%--<asp:ListItem Value="NONE" Text="NONE"></asp:ListItem>--%>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>ALW Category</label>
                                                    <asp:DropDownList ID="ddlALWCate" runat="server" class="form-control select2" Width="100%">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>Classification</label>
                                                    <asp:DropDownList ID="ddlWorkType" runat="server" AutoPostBack="true"
                                                        class="form-control BorderStyle select2" Style="width: 100%;"
                                                        OnSelectedIndexChanged="ddlWorkType_SelectedIndexChanged">
                                                        <asp:ListItem Value="0" Text="Trainee"></asp:ListItem>
                                                        <asp:ListItem Value="1" Text="Probation"></asp:ListItem>
                                                        <asp:ListItem Value="2" Text="On-Roll"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>Confirmation Date</label>
                                                    <asp:TextBox runat="server" ID="txtConfirmation_Date" class="form-control"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>Reporting Person ID1</label>
                                                    <asp:DropDownList ID="ddlRptingPersonID1" runat="server"
                                                        class="form-control BorderStyle select2" Style="width: 100%;"
                                                        AutoPostBack="true"
                                                        OnSelectedIndexChanged="ddlRptingPersonID1_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label class="LabelColor">Reporting Person1</label>
                                                    <asp:Label ID="lblRptingPerson1" runat="server" Style="resize: none"
                                                        class="form-control BorderStyle"></asp:Label>
                                                </div>
                                            </div>

                                        </div>
                                        <!-- end row -->
                                        <!-- begin row -->
                                        <div class="row">
                                            <!-- begin col-4 -->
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
                                                        <asp:Button runat="server" ID="btnReport" Text="Report" class="btn btn-success"
                                                            OnClick="btnReport_Click" />
                                                    </div>
                                                </div>
                                                <!-- end col-4 -->
                                                <div class="col-md-4"></div>
                                            </div>
                                            <!-- end row -->

                                            <!-- table start -->
                                            <div class="col-md-12">
                                                <div class="row">
                                                    <asp:Repeater ID="Repeater1" runat="server" EnableViewState="false" OnItemDataBound="Repeater1_OnItemDataBound">
                                                        <HeaderTemplate>
                                                            <table id="example" class="display table">
                                                                <thead>
                                                                    <tr>

                                                                        <%--<th>MachineID</th>--%>
                                                                        <th>TokenNo</th>
                                                                        <th>EmpName</th>
                                                                        <th>DOB</th>
                                                                        <th>DOJ</th>
                                                                        <th>Department</th>
                                                                        <th>Designation</th>
                                                                        <th>Status</th>
                                                                        <th>Mode</th>
                                                                    </tr>
                                                                </thead>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <tr>
                                                                <td><%# Eval("EmpNo")%></td>
                                                                <td><%# Eval("EmpName")%></td>
                                                                <td><%# Eval("DOB")%></td>
                                                                <td><%# Eval("DOJ")%></td>
                                                                <td><%# Eval("Department")%></td>
                                                                <td><%# Eval("Designation")%></td>
                                                                <td>
                                                                    <asp:Label ID="lblStatus" Width="100%" runat="server" class="form-control" Text='<%# Eval("Status") %>'></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:LinkButton ID="btnCancelEnquiry_Grid" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Cancel"
                                                                        Text="" OnCommand="GridCancelEnquiryClick" CommandArgument='<%#Eval("Trans_ID")%>' CommandName='<%# Eval("EmpNo")%>'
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
                            <Triggers>
                                <asp:PostBackTrigger ControlID="btnReport" />
                            </Triggers>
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

