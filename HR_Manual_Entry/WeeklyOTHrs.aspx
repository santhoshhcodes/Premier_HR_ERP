<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="WeeklyOTHrs.aspx.cs" Inherits="WeeklyOTHrs" Title="" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <!-- begin #content -->
    <div id="content" class="content-wrapper">
        <section class="content">
            <!-- begin breadcrumb -->
            <ol class="breadcrumb pull-right">
                <li><a href="javascript:;">OT Hours</a></li>
                <li class="active">OT Hours</li>
            </ol>
            <!-- end breadcrumb -->
            <!-- begin page-header -->
            <h1 class="page-header">OT Hours</h1>
            <asp:Label ID="lblErr" runat="server" style="font-size:x-large;color:red"></asp:Label>
            <!-- end page-header -->

            <!-- begin row -->
            <div class="row">
                <!-- begin col-12 -->
                <div class="col-md-12">
                    <!-- begin panel -->
                    <div class="panel panel-inverse">

                        <div class="panel-body">
                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                <ContentTemplate>
                                    <div class="form-group">
                                        <asp:Panel runat="server" Visible="false" ID="pnlOT">
                                            <!-- begin row -->
                                            <div class="row">

                                                <div class="col-md-4">
                                                    <div class="form-group">
                                                        <label>Wages Type</label>
                                                        <asp:DropDownList runat="server" ID="ddlWages" class="form-control select2"
                                                            Style="width: 100%;" AutoPostBack="true"
                                                            OnSelectedIndexChanged="ddlWages_SelectedIndexChanged">
                                                        </asp:DropDownList>
                                                        <asp:RequiredFieldValidator ControlToValidate="ddlWages" InitialValue="0" Display="Dynamic" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator2" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                    </asp:RequiredFieldValidator>
                                                    </div>
                                                </div>

                                                <div class="col-md-4">
                                                    <div class="form-group">
                                                        <label>Token No</label>
                                                        <asp:TextBox runat="server" ID="txtTokenNo" class="form-control"
                                                            AutoPostBack="true" OnTextChanged="txtTokenNo_TextChanged"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-md-4">
                                                    <div class="form-group">
                                                        <label>Machine ID</label>
                                                        <asp:DropDownList runat="server" ID="txtMachineID" class="form-control select2"
                                                            Style="width: 100%;" AutoPostBack="true"
                                                            OnSelectedIndexChanged="txtMachineID_SelectedIndexChanged">
                                                        </asp:DropDownList>
                                                        <asp:RequiredFieldValidator ControlToValidate="txtMachineID" InitialValue="-Select-" Display="Dynamic" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator1" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                    </asp:RequiredFieldValidator>
                                                    </div>
                                                </div>

                                            </div>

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
                                                        <label>Designation</label>
                                                        <asp:Label runat="server" ID="txtDesignation" class="form-control" BackColor="#F3F3F3"></asp:Label>
                                                    </div>
                                                </div>
                                                <!-- end col-4 -->
                                            </div>

                                            <div class="row">
                                                <!-- begin col-4 -->
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>OT Date</label>
                                                        <asp:TextBox runat="server" ID="txtOTDate" class="form-control datepicker" placeholder="dd/MM/YYYY" AutoPostBack="true" OnTextChanged="txtOTDate_Click"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ControlToValidate="txtOTDate" Display="Dynamic" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator3" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                    </asp:RequiredFieldValidator>
                                                        <asp:RequiredFieldValidator ControlToValidate="txtOTDate" Display="Dynamic" ValidationGroup="Validate_FieldView" class="form_error" ID="RequiredFieldValidator5" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                    </asp:RequiredFieldValidator>
                                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterMode="ValidChars" FilterType="Custom,Numbers"
                                                            TargetControlID="txtOTDate" ValidChars="0123456789/">
                                                        </cc1:FilteredTextBoxExtender>
                                                    </div>
                                                </div>
                                                <!-- end col-4 -->
                                                <!-- begin col-4 -->
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>OT Hours</label>
                                                        <asp:TextBox runat="server" ID="txtOTHours" class="form-control"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ControlToValidate="txtOTHours" Display="Dynamic" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator4" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                    </asp:RequiredFieldValidator>
                                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterMode="ValidChars" FilterType="Custom,Numbers"
                                                            TargetControlID="txtOTHours" ValidChars="0123456789.">
                                                        </cc1:FilteredTextBoxExtender>
                                                    </div>
                                                </div>
                                                <!-- end col-4 -->
                                                <!-- begin col-4 -->
                                                <div class="col-md-3">
                                                    <div class="form-group" style="margin-top: 10%;">
                                                        <asp:CheckBox ID="chkSPGInc" runat="server" Checked="true" Visible="false" />
                                                        <%-- Eligible For Spinning Incentive--%>
                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="form-group" style="margin-top: 10%;">
                                                        <asp:CheckBox ID="chkFoodAllownace" runat="server" Checked="true" Visible="false" />
                                                        <%--Eligible For Food Allowance--%>
                                                    </div>
                                                </div>
                                                <!-- end col-4 -->
                                            </div>




                                            <!-- end row -->
                                            <!-- begin row -->
                                            <div class="row">
                                                <div class="col-md-4"></div>
                                                <!-- begin col-4 -->
                                                <div class="col-md-4">
                                                    <div class="form-group">
                                                        <br />
                                                        <asp:Button runat="server" ID="btnAdd" Text="ADD" class="btn btn-success" ValidationGroup="Validate_Field" OnClick="btnAdd_Click" />
                                                    </div>
                                                </div>
                                                <!-- end col-4 -->
                                                <div class="col-md-4"></div>
                                            </div>
                                            <!-- end row -->
                                        </asp:Panel>

                                        <div class="row">
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Choose File</label>
                                                    <asp:FileUpload runat="server" ID="FileUpload" class="form-control" />
                                                </div>
                                            </div>

                                            <div class="col-md-2" runat="server" style="padding-top: 1.8%">
                                                <asp:Button runat="server" ID="btnExcelUpload" class="btn btn-primary"
                                                    Text="Upload" OnClick="btnExcelUpload_Click" />

                                                <asp:Button runat="server" ID="btnExcelDownLoad" class="btn btn-primary"
                                                    Text="Download" OnClick="btnExcelDownLoad_Click" />
                                            </div>
                                        </div>

                                        <div class="row" runat="server" style="padding-top: 1%; padding-bottom: 1%">
                                            <div class="col-md-12">
                                                <asp:Label runat="server" Visible="false"
                                                    Style="font-size: large; font-weight: bold; color: red" ID="lbluploadNewSapNo"
                                                    Text="OT Not Eligible : "></asp:Label>
                                            </div>
                                        </div>

                                        <!-- table start -->
                                        <div class="col-md-12">
                                            <div class="row">
                                                <asp:Repeater ID="Repeater1" runat="server" EnableViewState="false">
                                                    <HeaderTemplate>
                                                        <table id="example" class="display table table-hover table-bordered">
                                                            <thead>
                                                                <tr>
                                                                    <th>ExistingCode</th>
                                                                    <th>Emp Name</th>
                                                                    <th>OT Date</th>
                                                                    <th>ShiftName</th>
                                                                    <th>IN_Time</th>
                                                                    <th>OUT_Time</th>
                                                                    <th>OT Hrs</th>
                                                                    <th>Dept_Name</th>
                                                                    
                                                                </tr>
                                                            </thead>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <tr>
                                                            <td><%# Eval("ExistingCode")%></td>
                                                            <td><%# Eval("EmpName")%></td>
                                                            <td><%# Eval("OTDate_Str")%></td>
                                                            <td><%# Eval("ShiftName")%></td>
                                                            <td><%# Eval("FromTime")%></td>
                                                            <td><%# Eval("ToTime")%></td>
                                                            <td><%# Eval("OTHrs")%></td>
                                                            <td><%# Eval("Dept_Name")%></td>
                                                            <td runat="server" visible="false">
                                                                <asp:LinkButton ID="btnEditIssueEntry_Grid" class="btn btn-primary btn-sm fa fa-pencil" runat="server" ToolTip="Edit"
                                                                    Text="" OnCommand="GridEditEntryClick" CommandArgument='<%# Eval("OTDate_Str")+","+Eval("OTHrs")%>' CommandName='<%# Eval("ExistingCode")%>'>
                                                                </asp:LinkButton>

                                                                <asp:LinkButton ID="btnDeleteEnquiry_Grid" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Delete"
                                                                    Text="" OnCommand="btnDeleteEnquiry_Grid_Command" CommandArgument='<%# Eval("OTDate_Str")+","+Eval("OTHrs")%>' CommandName='<%# Eval("ExistingCode")%>'
                                                                    CausesValidation="true" OnClientClick="return confirm('Are you sure you want to delete this OT details?');">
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
                                                    <asp:Button runat="server" ID="btnView" Text="View" class="btn btn-primary"
                                                        ValidationGroup="Validate_FieldView" OnClick="btnView_Click" Visible="false" />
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
                                    </div>

                                </ContentTemplate>
                                <Triggers>
                                    <asp:PostBackTrigger ControlID="btnExcelUpload" />
                                    <asp:PostBackTrigger ControlID="btnExcelDownLoad" />
                                </Triggers>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                    <!-- end panel -->
                </div>
                <!-- end col-12 -->
            </div>
            <!-- end row -->
        </section>
    </div>
    <!-- end #content -->


    <script src="assets/js/master_list_jquery.min.js"></script>
    <script src="assets/js/master_list_jquery-ui.min.js"></script>
    <link href="assets/css/master_list_jquery-ui.css" rel="stylesheet" type="text/css" />
    <script>
        $(document).ready(function () {
            $('#example').dataTable();
            $('.datepicker').datepicker({
                format: "dd/mm/yyyy",
                autoclose: true
            });
        });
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
                        format: "dd/mm/yyyy",
                        autoclose: true
                    });
                }
            });
        };
    </script>
</asp:Content>
