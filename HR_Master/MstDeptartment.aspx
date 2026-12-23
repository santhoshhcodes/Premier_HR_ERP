<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="MstDeptartment.aspx.cs" Inherits="HR_Master_MstDeptartment" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <%--<script src="assets/js/form-wizards.demo.min.js"></script>--%>
    <script type="text/javascript">
        $(document).ready(function () {
            $('#example').dataTable();
            $('#example1').dataTable();
            $('#example2').dataTable();
            $('#example3').dataTable();
            $('#example4').dataTable();
            $('#example5').dataTable();
            $('#example6').dataTable();
            $('#example7').dataTable();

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
                    $('#example1').dataTable();
                    $('#example2').dataTable();
                    $('#example3').dataTable();
                    $('#example4').dataTable();
                    $('#example5').dataTable();
                    $('#example6').dataTable();
                    $('#example7').dataTable();
                }
            });
        };
    </script>
    <%--<asp:UpdatePanel runat="server">
<ContentTemplate>--%>
    <!-- begin #content -->
    <div class="content-wrapper">
        <section class="content">
            <!-- begin breadcrumb -->
            <ol class="breadcrumb pull-right">
                <li><a href="javascript:;">Master</a></li>
                <li class="active">Category Master</li>
            </ol>
            <!-- end breadcrumb -->
            <!-- begin page-header -->
            <h1 class="page-header">Category Master </h1>
            <!-- end page-header -->

            <!-- begin row -->
            <div class="row">
                <!-- begin col-12 -->
                <div class="col-md-12">
                    <!-- begin panel -->
                    <div class="panel panel-inverse">

                        <div class="panel-body">

                            <div id="nav-tabs-custom">
                                <ul class="nav nav-tabs">
                                    <li class="active"><a href="#tab_14" data-toggle="tab">Category Master</a></li>
                                    <li><a href="#tab_15" data-toggle="tab">Department</a></li>
                                    <li><a href="#tab_1" data-toggle="tab">Sub Department</a></li>
                                    <li><a href="#tab_2" data-toggle="tab">Designation</a></li>
                                    <li><a href="#tab_16" data-toggle="tab">Jobcard No</a></li>
                                    <li><a href="#tab_3" data-toggle="tab">Grade</a></li>
                                    <%--<li><a href="#tab_9" data-toggle="tab">Division</a></li>--%>
                                    <li><a href="#tab_4" data-toggle="tab">Plant</a></li>
                                    <li runat="server" visible="false"><a href="#tab_5" data-toggle="tab">Taluk</a></li>
                                    <li runat="server" visible="false"><a href="#tab_6" data-toggle="tab">District</a></li>
                                    <li><a href="#tab_7" data-toggle="tab">State</a></li>
                                    <li runat="server" visible="false"><a href="#tab_8" data-toggle="tab">Increment Level</a></li>
                                    <li runat="server" visible="false"><a href="#tab_10" data-toggle="tab">Work Load</a></li>
                                    <li runat="server" visible="false"><a href="#tab_11" data-toggle="tab">Policies</a></li>
                                    <li runat="server" visible="false"><a href="#tab_12" data-toggle="tab">Training</a></li>
                                    <li><a href="#tab_13" data-toggle="tab">Resignation Reason</a></li>
                                    
                                </ul>

                                <div class="tab-content">
                                    <!-- begin wizard step-15 -->
                                    <div class="tab-pane" id="tab_15">
                                        <asp:UpdatePanel ID="UpdatePanel15" runat="server">
                                            <ContentTemplate>
                                                <br />
                                                <legend class="pull-left width-full">Department</legend>
                                                <!-- begin row -->
                                                <div class="row">
                                                    <!-- begin col-4 -->
                                                    <div class="col-md-3">
                                                        <div class="form-group">
                                                            <label>Department Name</label>
                                                            <asp:TextBox runat="server" ID="txtDeptGroup" class="form-control" 
                                                                AutoComplete="off"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ControlToValidate="txtDeptGroup" ValidationGroup="ValidateState_Field" class="form_error"
                                                                ID="RequiredFieldValidator18" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                            </asp:RequiredFieldValidator>
                                                        </div>
                                                    </div>
                                                    <!-- end col-4 -->
                                                    <!-- begin col-4 -->
                                                    <div class="col-md-3" runat="server" style="padding-top: 2%">
                                                        <div class="form-group">
                                                            <asp:Button runat="server" ID="btnSaveDeptGrp" Text="Save" class="btn btn-success"
                                                                OnClick="btnSaveDeptGrp_Click" />
                                                            <%--ValidationGroup="ValidateState_Field"--%>
                                                            <asp:Button runat="server" ID="btnClearDeptGrp" Text="Clear" class="btn btn-danger" OnClick="btnClearDeptGrp_Click" />
                                                        </div>
                                                    </div>
                                                    <!-- end col-4 -->

                                                </div>
                                                <!-- end row -->

                                                <!-- table start -->
                                                <div class="col-md-12">
                                                    <div class="row">
                                                        <asp:Repeater ID="Repeater15" runat="server" EnableViewState="false">
                                                            <HeaderTemplate>
                                                                <table id="example6" class="display table">
                                                                    <thead>
                                                                        <tr>
                                                                            <th>S.No</th>
                                                                            <th>Department_Name</th>
                                                                            <th>Mode</th>
                                                                        </tr>
                                                                    </thead>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <tr>
                                                                    <td><%# Container.ItemIndex + 1 %></td>
                                                                    <td runat="server" visible="false"><%# Eval("DeptGrpCode")%></td>
                                                                    <td><%# Eval("DeptGrpName")%></td>
                                                                    <td>
                                                                        <asp:LinkButton ID="btnDeleteEnquiry_Grid" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Delete"
                                                                            Text="" OnCommand="btnGrdDelDeptGrp_Click" CommandArgument="Delete" CommandName='<%# Eval("DeptGrpCode")%>'
                                                                            CausesValidation="true" OnClientClick="return confirm('Are you sure you want to delete this State details?');">
                                                                        </asp:LinkButton>
                                                                    </td>
                                                                </tr>
                                                            </ItemTemplate>
                                                            <FooterTemplate></table></FooterTemplate>
                                                        </asp:Repeater>
                                                    </div>
                                                </div>
                                                <!-- table End -->
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                    <!-- end wizard step-15 -->
                                    <!-- begin wizard step-1 -->
                                    <div class="tab-pane" id="tab_1">
                                        <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                            <ContentTemplate>
                                                <br />
                                                <legend class="pull-left width-full">Sub Department</legend>

                                                <!-- begin row -->
                                                <div class="row">
                                                    <!-- begin col-4 -->
                                                    <div class="col-md-3" runat="server" visible="false">
                                                        <div class="form-group">
                                                            <label>Department Code</label>
                                                            <asp:TextBox runat="server" ID="txtDeptCode" class="form-control"></asp:TextBox>
                                                            <asp:HiddenField runat="server" ID="txtDeptCodeHide" />
                                                            <asp:RequiredFieldValidator ControlToValidate="txtDeptCode" ValidationGroup="ValidateDept_Field" class="form_error" ID="RequiredFieldValidator1" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                            </asp:RequiredFieldValidator>
                                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" FilterMode="ValidChars" FilterType="Custom,Numbers"
                                                                TargetControlID="txtDeptCode" ValidChars="0123456789">
                                                            </cc1:FilteredTextBoxExtender>
                                                        </div>
                                                    </div>
                                                    <!-- end col-4 -->

                                                    <!-- begin col-4 -->
                                                    <div class="col-md-2">
                                                        <div class="form-group">
                                                            <label>Department Name</label>
                                                            <asp:DropDownList runat="server" ID="ddlDeptGrpName" Style="width: 100%" class="form-control select2">
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <!-- end col-4 -->

                                                    <!-- begin col-4 -->
                                                    <div class="col-md-2">
                                                        <div class="form-group">
                                                            <label>Sub DepartmentName</label>
                                                            <asp:TextBox runat="server" ID="txtSubDeptName" class="form-control" ></asp:TextBox>
                                                            <asp:RequiredFieldValidator ControlToValidate="txtSubDeptName" ValidationGroup="ValidateDept_Field" class="form_error" ID="RequiredFieldValidator2" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                            </asp:RequiredFieldValidator>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-2">
                                                        <div class="form-group">
                                                            <label>Cost Centre</label>
                                                            <asp:TextBox runat="server" ID="txtCost_Centre" class="form-control" ></asp:TextBox>
                                                            <asp:RequiredFieldValidator ControlToValidate="txtCost_Centre" ValidationGroup="ValidateDept_Field" class="form_error" ID="RequiredFieldValidator3" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                            </asp:RequiredFieldValidator>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-2">
                                                        <div class="form-group">
                                                            <label>Business Unit</label>
                                                            <asp:TextBox runat="server" ID="txtBusiness_Unit" class="form-control" ></asp:TextBox>
                                                            <asp:RequiredFieldValidator ControlToValidate="txtBusiness_Unit" ValidationGroup="ValidateDept_Field" class="form_error" ID="RequiredFieldValidator22" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                            </asp:RequiredFieldValidator>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-2">
                                                        <div class="form-group">
                                                            <label>Profit Centre</label>
                                                            <asp:TextBox runat="server" ID="txtProfit_Centre" class="form-control" ></asp:TextBox>
                                                            <asp:RequiredFieldValidator ControlToValidate="txtProfit_Centre" ValidationGroup="ValidateDept_Field" class="form_error" ID="RequiredFieldValidator23" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                            </asp:RequiredFieldValidator>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <!-- end col-4 -->
                                                    <!-- begin col-4 -->
                                                    <div class="col-md-4" runat="server" style="padding-top: 2%">
                                                        <div class="form-group">
                                                            <asp:LinkButton runat="server" ID="btnDeptSave" Text="Save" class="btn btn-success" ValidationGroup="ValidateDept_Field"
                                                                OnClick="btnDeptSave_Click" />
                                                            <asp:LinkButton runat="server" ID="btnDeptClear" Text="Clear" class="btn btn-danger" OnClick="btnDeptClear_Click" />
                                                            <asp:LinkButton runat="server" ID="btnDeptDownload" Text="Download" class="btn btn-success" OnClick="btnDeptDownload_Click" />
                                                        </div>
                                                    </div>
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
                                                                            <th>S.No</th>
                                                                            <th>Department_Name</th>
                                                                            <th>Sub_Department_Name</</th>
                                                                            <th>Cost Centre</</th>
                                                                            <th>Business Unit</</th>
                                                                            <th>Profit Centre</</th>
                                                                            <th>Mode</th>
                                                                        </tr>
                                                                    </thead>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <tr>
                                                                    <td><%# Container.ItemIndex + 1 %></td>
                                                                    <td runat="server" visible="false"><%# Eval("DeptCode")%></td>
                                                                    <td><%# Eval("DeptGrpName")%></td>
                                                                    <td><%# Eval("DeptName")%></td>
                                                                    <td><%# Eval("Cost_Centre")%></td>
                                                                    <td><%# Eval("Business_Unit")%></td>
                                                                    <td><%# Eval("Profit_Centre")%></td>
                                                                    <td>
                                                                        <asp:LinkButton ID="btnEditEnquiry_Grid" class="btn btn-success btn-sm fa fa-pencil" runat="server" ToolTip="Edit"
                                                                            Text="" OnCommand="GridEditEnquiryClick" CommandArgument="Edit" CommandName='<%# Eval("DeptCode")%>'>
                                                                        </asp:LinkButton>
                                                                        <asp:LinkButton ID="btnDeleteEnquiry_Grid" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Delete"
                                                                            Text="" OnCommand="GridDeleteEnquiryClick" CommandArgument="Delete" CommandName='<%# Eval("DeptCode")%>'
                                                                            CausesValidation="true" OnClientClick="return confirm('Are you sure you want to delete this Department details?');">
                                                                        </asp:LinkButton>
                                                                    </td>

                                                                </tr>
                                                            </ItemTemplate>
                                                            <FooterTemplate></table></FooterTemplate>
                                                        </asp:Repeater>
                                                    </div>
                                                </div>
                                                <!-- table End -->

                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                    <!-- end wizard step-1 -->
                                    <!-- begin wizard step-2 -->
                                    <div class="tab-pane" id="tab_2">
                                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                            <ContentTemplate>
                                                <br />
                                                <legend class="pull-left width-full">Designation</legend>

                                                <!-- begin row -->
                                                <div class="row">
                                                    <!-- begin col-4 -->
                                                    <div class="col-md-4">
                                                        <div class="form-group">
                                                            <label>Department</label>
                                                            <asp:DropDownList runat="server" ID="ddlPosDeptNameDemo" class="form-control select2" Style="width: 100%;">
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <!-- end col-4 -->
                                                    <!-- begin col-4 -->
                                                    <div class="col-md-4">
                                                        <div class="form-group">
                                                            <label>Designation</label>
                                                            <asp:TextBox runat="server" ID="txtPositionName" class="form-control"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ControlToValidate="txtPositionName" ValidationGroup="ValidatePosition_Field"
                                                                class="form_error" ID="RequiredFieldValidator4" runat="server" EnableClientScript="true"
                                                                ErrorMessage="This field is required.">
                                                            </asp:RequiredFieldValidator>
                                                        </div>
                                                    </div>
                                                    <!-- end col-4 -->
                                                    <!-- begin col-4 -->
                                                    <div class="col-md-4">
                                                        <div class="form-group">
                                                            <br />
                                                            <asp:Button runat="server" ID="btnDesgnSave" Text="Save" class="btn btn-success" 
                                                                ValidationGroup="ValidatePosition_Field" OnClick="btnDesgnSave_Click" />
                                                            <asp:Button runat="server" ID="btnDesgnClear" Text="Clear" class="btn btn-danger" OnClick="btnDesgnClear_Click" />
                                                            <asp:LinkButton runat="server" ID="btnDesgDownload" Text="Download" class="btn btn-success" OnClick="btnDesgDownload_Click" />
                                                        </div>
                                                    </div>
                                                    <!-- end col-4 -->
                                                </div>
                                                <!-- end row -->

                                                <!-- table start -->
                                                <div class="col-md-12">
                                                    <div class="row">
                                                        <asp:Repeater ID="Repeater2" runat="server" EnableViewState="false">
                                                            <HeaderTemplate>
                                                                <table id="example1" class="display table">
                                                                    <thead>
                                                                        <tr>
                                                                            <th>S.No</th>
                                                                            <th>DeptName</th>
                                                                            <th>Designation</th>
                                                                            <th>Mode</th>
                                                                        </tr>
                                                                    </thead>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <tr>
                                                                    <td><%# Container.ItemIndex + 1 %></td>
                                                                    <td><%# Eval("Department")%></td>
                                                                    <td><%# Eval("WorkArea")%></td>
                                                                    <td>
                                                                        <asp:LinkButton ID="btnDeleteEnquiry_Grid" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Delete"
                                                                            Text="" OnCommand="GridDeleteDesignClick" CommandArgument='<%# Eval("Department")%>' CommandName='<%# Eval("WorkArea")%>'
                                                                            CausesValidation="true" OnClientClick="return confirm('Are you sure you want to delete this Designation details?');">
                                                                        </asp:LinkButton>
                                                                    </td>

                                                                </tr>
                                                            </ItemTemplate>
                                                            <FooterTemplate></table></FooterTemplate>
                                                        </asp:Repeater>
                                                    </div>
                                                </div>
                                                <!-- table End -->



                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                    <!-- end wizard step-2 -->

                                    <!-- begin wizard step-2 -->
                                    <div class="tab-pane" id="tab_16">
                                        <asp:UpdatePanel ID="UpdatePanel16" runat="server">
                                            <ContentTemplate>
                                                <br />
                                                <legend class="pull-left width-full">Position Id(Jobcard No)</legend>

                                                <!-- begin row -->
                                                <div class="row">
                                                    <!-- begin col-4 -->
                                                    <div class="col-md-3">
                                                        <div class="form-group">
                                                            <label>Sub Department</label>
                                                            <asp:DropDownList runat="server" ID="ddlJCSubDeptName" class="form-control select2" Style="width: 100%;"
                                                                AutoPostBack="true" OnSelectedIndexChanged="ddlJCSubDeptName_SelectedIndexChanged">
                                                            </asp:DropDownList>
                                                            <asp:RequiredFieldValidator ControlToValidate="ddlJCSubDeptName" InitialValue="0" ValidationGroup="ValidateDesign_Field"
                                                                class="form_error" ID="RequiredFieldValidator19" runat="server" EnableClientScript="true"
                                                                ErrorMessage="This field is required.">
                                                            </asp:RequiredFieldValidator>
                                                        </div>
                                                    </div>
                                                    <!-- end col-4 -->

                                                    <!-- begin col-4 -->
                                                    <div class="col-md-3">
                                                        <div class="form-group">
                                                            <label>Position Name(Work Area)</label>
                                                            <asp:DropDownList runat="server" ID="ddlJCPositionName" class="form-control select2" Style="width: 100%;">
                                                            </asp:DropDownList>
                                                            <asp:RequiredFieldValidator ControlToValidate="ddlJCPositionName" InitialValue="0" ValidationGroup="ValidateDesign_Field"
                                                                class="form_error" ID="RequiredFieldValidator21" runat="server" EnableClientScript="true"
                                                                ErrorMessage="This field is required.">
                                                            </asp:RequiredFieldValidator>
                                                        </div>
                                                    </div>
                                                    <!-- end col-4 -->

                                                    <!-- begin col-4 -->
                                                    <div class="col-md-3">
                                                        <div class="form-group">
                                                            <label>Position Id(Jobcard No)</label>
                                                            <asp:TextBox runat="server" ID="txtPositionId" class="form-control" Style="text-transform: uppercase"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ControlToValidate="txtPositionId" ValidationGroup="ValidateDesign_Field"
                                                                class="form_error" ID="RequiredFieldValidator20" runat="server" EnableClientScript="true"
                                                                ErrorMessage="This field is required.">
                                                            </asp:RequiredFieldValidator>
                                                        </div>
                                                    </div>
                                                    <!-- end col-4 -->
                                                    <!-- begin col-4 -->
                                                    <div class="col-md-3">
                                                        <div class="form-group">
                                                            <br />
                                                            <asp:Button runat="server" ID="btnSavePositionId" Text="Save" class="btn btn-success" ValidationGroup="ValidateDesign_Field"
                                                                OnClick="btnSavePositionId_Click" />
                                                            <asp:Button runat="server" ID="btnPositionClear" Text="Clear" class="btn btn-danger" OnClick="btnPositionClear_Click" />
                                                            <asp:LinkButton runat="server" ID="btnPositionDownload" Text="Download" class="btn btn-success" OnClick="btnPositionDownload_Click" />
                                                        </div>
                                                    </div>
                                                    <!-- end col-4 -->
                                                </div>
                                                <!-- end row -->

                                                <!-- table start -->
                                                <div class="col-md-12">
                                                    <div class="row">
                                                        <asp:Repeater ID="Repeater16" runat="server" EnableViewState="false">
                                                            <HeaderTemplate>
                                                                <table id="example1" class="display table">
                                                                    <thead>
                                                                        <tr>
                                                                            <th>S.No</th>
                                                                            <th>DeptName</th>
                                                                            <th>PositionName(Work Area)</th>
                                                                            <th>PositionId(Jobcard No)</th>
                                                                            <th>Mode</th>
                                                                        </tr>
                                                                    </thead>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <tr>
                                                                    <td><%# Container.ItemIndex + 1 %></td>
                                                                    <td><%# Eval("Department")%></td>
                                                                    <td><%# Eval("WorkArea")%></td>
                                                                    <td><%# Eval("JobCard_No")%></td>
                                                                    <td>
                                                                        <asp:LinkButton ID="btnDeleteEnquiry_Grid" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Delete"
                                                                            Text="" OnCommand="GridDeleteJobWorkClick" CommandArgument="Delete" CommandName='<%# Eval("JobCard_No")%>'
                                                                            CausesValidation="true" OnClientClick="return confirm('Are you sure you want to delete this Job Work details?');">
                                                                        </asp:LinkButton>
                                                                    </td>

                                                                </tr>
                                                            </ItemTemplate>
                                                            <FooterTemplate></table></FooterTemplate>
                                                        </asp:Repeater>
                                                    </div>
                                                </div>
                                                <!-- table End -->
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                    <!-- end wizard step-2 -->

                                    <!-- begin wizard step-3 -->
                                    <div class="tab-pane" id="tab_3">
                                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                            <ContentTemplate>
                                                <br />
                                                <legend class="pull-left width-full">Grade</legend>
                                                <!-- begin row -->
<div class="row">
    <!-- begin col-3 -->
    <div class="col-md-2">
        <div class="form-group">
            <label>Category</label>
            <asp:DropDownList runat="server" ID="ddlCategory" class="form-control select2" Style="width: 100%">
            </asp:DropDownList>
            <asp:RequiredFieldValidator ControlToValidate="ddlCategory" InitialValue="-Select-" ValidationGroup="ValidateWages_Field" class="form_error" ID="RequiredFieldValidator5" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
            </asp:RequiredFieldValidator>
        </div>
    </div>    
    <!-- end col-3 -->
    <!-- begin col-3 -->
    <div class="col-md-3">
        <div class="form-group">
            <label>Grade</label>
            <asp:TextBox runat="server" ID="txxWagesType" class="form-control"></asp:TextBox>
            <asp:HiddenField ID="txtWagesID" runat="server" />
            <asp:RequiredFieldValidator ControlToValidate="txxWagesType" ValidationGroup="ValidateWages_Field" class="form_error" ID="RequiredFieldValidator6" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
            </asp:RequiredFieldValidator>
        </div>
    </div>
    <!-- end col-3 -->
    <!-- begin col-2 -->
    <div class="col-md-2" runat="server" visible="false">
        <div class="form-group">
            <label>Prefix</label>
            <asp:TextBox runat="server" ID="txtWagesPrefix" class="form-control" Style="text-transform: uppercase"></asp:TextBox>
        </div>
    </div>
    <!-- end col-2 -->
    <!-- begin col-2 -->
    <div class="col-md-2" runat="server" visible="false">
        <div class="form-group">
            <label>Start Number</label>
            <asp:TextBox runat="server" ID="txtWagesStartNo" class="form-control"></asp:TextBox>
            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtenderWagesStartNo" runat="server" FilterMode="ValidChars" FilterType="Custom,Numbers"
                TargetControlID="txtWagesStartNo" ValidChars="0123456789">
            </cc1:FilteredTextBoxExtender>
        </div>
    </div>
    <!-- end col-2 -->
    <!-- begin col-2 -->
    <div class="col-md-2">
        <div class="form-group">
            <br />
            <asp:Button runat="server" ID="btnWagesSave" Text="Save" class="btn btn-success" ValidationGroup="ValidateWages_Field" 
                OnClick="btnWagesSave_Click" />
            <asp:Button runat="server" ID="btnWagesClear" Text="Clear" class="btn btn-danger" OnClick="btnWagesClear_Click" />
        </div>
    </div>
    <!-- end col-2 -->
</div>
<div class="row">
    <div class="col-md-2">
        <asp:LinkButton runat="server" ID="btnWagesDownload" Text="Download" class="btn btn-success" OnClick="btnWagesDownload_Click" />
    </div>
</div>
<!-- end row -->

<!-- table start -->
<div class="col-md-12">
    <div class="row">
        <asp:Repeater ID="Repeater3" runat="server" EnableViewState="false">
            <HeaderTemplate>
                <table id="example2" class="display table">
                    <thead>
                        <tr>
                            <th>S.No</th>
                            <th>Category</th>
                            <th>Type</th>
                            <th>Grade</th>
                            <%--<th>Prefix</th>
                            <th>Start Number</th>--%>
                            <th>Mode</th>
                        </tr>
                    </thead>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td><%# Container.ItemIndex + 1 %></td>
                    <td><%# Eval("EmpCatNo")%></td>
                    <td><%# Eval("EmpCategory")%></td>
                    <td><%# Eval("EmpType")%></td>
                    <%--<td><%# Eval("Prefix")%></td>
                    <td><%# Eval("StartNo")%></td>--%>
                    <td>
                        <asp:LinkButton ID="btnEditWages_Grid" class="btn btn-success btn-sm fa fa-pencil" runat="server" ToolTip="Edit"
                            Text="" OnCommand="GridEditWagesClick" CommandArgument="Edit" CommandName='<%# Eval("EmpTypeCd")%>'>
                        </asp:LinkButton>
                        <asp:LinkButton ID="btnDeleteEnquiry_Grid" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Delete"
                            Text="" OnCommand="GridDeleteWagesClick" CommandArgument="Delete" CommandName='<%# Eval("EmpTypeCd")%>'
                            CausesValidation="true" OnClientClick="return confirm('Are you sure you want to delete this Wages Type details?');">
                        </asp:LinkButton>
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate></table></FooterTemplate>
        </asp:Repeater>
    </div>
</div>
<!-- table End -->


                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                    <!-- end wizard step-3 -->

                                    <!-- begin wizard step-9 -->
                                    <div class="tab-pane" id="tab_9">
                                        <asp:UpdatePanel ID="UpdatePanel9" runat="server">
                                            <ContentTemplate>
                                                <br />
                                                <legend class="pull-left width-full">Division</legend>
                                                <!-- begin row -->
                                                <div class="row">
                                                    <!-- begin col-4 -->
                                                    <div class="col-md-4">
                                                        <div class="form-group">
                                                            <label>Division Name</label>
                                                            <asp:TextBox runat="server" ID="txtSubSectionName" class="form-control"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ControlToValidate="txtSubSectionName" 
                                                                ValidationGroup="ValidateLevel_Field_Sub_Section" class="form_error" 
                                                                ID="RequiredFieldValidator12" runat="server" EnableClientScript="true" 
                                                                ErrorMessage="This field is required.">
                                                            </asp:RequiredFieldValidator>
                                                        </div>
                                                    </div>
                                                    <!-- end col-4 -->
                                                    <!-- begin col-4 -->
                                                    <div class="col-md-4">
                                                        <div class="form-group">
                                                            <br />
                                                            <asp:Button runat="server" ID="btnSubSectionSave" Text="Save" ValidationGroup="ValidateLevel_Field_Sub_Section" class="btn btn-success" OnClick="btnSubSectionSave_Click" />
                                                            <asp:Button runat="server" ID="btnSubSectionClr" Text="Clear" class="btn btn-danger" OnClick="btnSubSectionClr_Click" />
                                                            <asp:LinkButton runat="server" ID="btnSubSectionDownload" Text="Download" class="btn btn-success" OnClick="btnSubSectionDownload_Click" />
                                                        </div>
                                                    </div>
                                                    <!-- end col-4 -->

                                                </div>
                                                <!-- end row -->
                                                <!-- table start -->
                                                <div class="col-md-12">
                                                    <div class="row">
                                                        <asp:Repeater ID="Repeater9" runat="server" EnableViewState="false">
                                                            <HeaderTemplate>
                                                                <table id="example7" class="display table">
                                                                    <thead>
                                                                        <tr>
                                                                            <th>S.No</th>
                                                                            <th>Division Name</th>
                                                                            <th>Mode</th>
                                                                        </tr>
                                                                    </thead>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <tr>
                                                                    <td><%# Container.ItemIndex + 1 %></td>
                                                                    <td><%# Eval("SubSection")%></td>
                                                                    <td>
                                                                        <asp:LinkButton ID="btnDeleteEnquirySubSection_Grid" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Delete"
                                                                            Text="" OnCommand="btnDeleteEnquirySubSection_Grid_Command" CommandArgument="Delete" CommandName='<%# Eval("Auto_ID")%>'
                                                                            CausesValidation="true" OnClientClick="return confirm('Are you sure you want to delete this Sub Section details?');">
                                                                        </asp:LinkButton>
                                                                    </td>
                                                                </tr>
                                                            </ItemTemplate>
                                                            <FooterTemplate></table></FooterTemplate>
                                                        </asp:Repeater>
                                                    </div>
                                                </div>
                                                <!-- table End -->
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                    <!-- end wizard step-9 -->

                                    <!-- begin wizard step-4 -->
                                    <div class="tab-pane" id="tab_4">
                                        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                            <ContentTemplate>
                                                <br />
                                                <legend class="pull-left width-full">Unit Division</legend>
                                                <!-- begin row -->
                                                <div class="row">
                                                    <!-- begin col-4 -->
                                                    <div class="col-md-4">
                                                        <div class="form-group">
                                                            <label>Unit Division</label>
                                                            <asp:TextBox runat="server" ID="txtDivision" class="form-control"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ControlToValidate="txtDivision" ValidationGroup="ValidateDiv_Field" class="form_error" ID="RequiredFieldValidator7" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                            </asp:RequiredFieldValidator>
                                                        </div>
                                                    </div>
                                                    <!-- end col-4 -->
                                                    <!-- begin col-4 -->
                                                    <div class="col-md-4">
                                                        <div class="form-group">
                                                            <br />
                                                            <asp:Button runat="server" ID="btnDivSave" Text="Save" ValidationGroup="ValidateDiv_Field" class="btn btn-success" OnClick="btnDivSave_Click" />
                                                            <asp:Button runat="server" ID="btnDivClear" Text="Clear" class="btn btn-danger" OnClick="btnDivClear_Click" />
                                                            <asp:LinkButton runat="server" ID="btnDivDownload" Text="Download" class="btn btn-success" OnClick="btnDivDownload_Click" />
                                                        </div>
                                                    </div>
                                                    <!-- end col-4 -->

                                                </div>
                                                <!-- end row -->
                                                <!-- table start -->
                                                <div class="col-md-12">
                                                    <div class="row">
                                                        <asp:Repeater ID="Repeater4" runat="server" EnableViewState="false">
                                                            <HeaderTemplate>
                                                                <table id="example3" class="display table">
                                                                    <thead>
                                                                        <tr>
                                                                            <th>S.No</th>
                                                                            <th>Division</th>
                                                                            <th>Mode</th>
                                                                        </tr>
                                                                    </thead>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <tr>
                                                                    <td><%# Container.ItemIndex + 1 %></td>
                                                                    <td><%# Eval("Division")%></td>
                                                                    <td>
                                                                        <asp:LinkButton ID="btnDeleteEnquiry_Grid" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Delete"
                                                                            Text="" OnCommand="GridDeleteDivisionClick" CommandArgument="Delete" CommandName='<%# Eval("Division")%>'
                                                                            CausesValidation="true" OnClientClick="return confirm('Are you sure you want to delete this Division details?');">
                                                                        </asp:LinkButton>
                                                                    </td>
                                                                </tr>
                                                            </ItemTemplate>
                                                            <FooterTemplate></table></FooterTemplate>
                                                        </asp:Repeater>
                                                    </div>
                                                </div>
                                                <!-- table End -->

                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                    <!-- end wizard step-4 -->
                                    <!-- begin wizard step-5 -->
                                    <div class="tab-pane" id="tab_5">
                                        <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                            <ContentTemplate>
                                                <br />
                                                <legend class="pull-left width-full">Taluk</legend>
                                                <!-- begin row -->
                                                <div class="row">
                                                    <!-- begin col-4 -->
                                                    <div class="col-md-3">
                                                        <div class="form-group">
                                                            <label>Taluk</label>
                                                            <asp:TextBox runat="server" ID="txtTaluk" class="form-control" Style="text-transform: uppercase"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ControlToValidate="txtTaluk" ValidationGroup="ValidateTaluk_Field" class="form_error" ID="RequiredFieldValidator8" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                            </asp:RequiredFieldValidator>
                                                        </div>
                                                    </div>
                                                    <!-- end col-4 -->
                                                    <!-- begin col-4 -->
                                                    <div class="col-md-3">
                                                        <div class="form-group">
                                                            <br />
                                                            <asp:Button runat="server" ID="btnTalukSave" Text="Save" class="btn btn-success" ValidationGroup="ValidateTaluk_Field" OnClick="btnTalukSave_Click" />
                                                            <asp:Button runat="server" ID="btnTalukClear" Text="Clear" class="btn btn-danger" OnClick="btnTalukClear_Click" />
                                                        </div>
                                                    </div>
                                                    <!-- end col-4 -->

                                                </div>
                                                <!-- end row -->
                                                <!-- table start -->
                                                <div class="col-md-12">
                                                    <div class="row">
                                                        <asp:Repeater ID="Repeater5" runat="server" EnableViewState="false">
                                                            <HeaderTemplate>
                                                                <table id="example4" class="display table">
                                                                    <thead>
                                                                        <tr>
                                                                            <th>S.No</th>
                                                                            <th>Taluk</th>
                                                                            <th>Mode</th>
                                                                        </tr>
                                                                    </thead>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <tr>
                                                                    <td><%# Container.ItemIndex + 1 %></td>
                                                                    <td><%# Eval("Taluk")%></td>
                                                                    <td>
                                                                        <asp:LinkButton ID="btnDeleteEnquiry_Grid" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Delete"
                                                                            Text="" OnCommand="GridDeleteTalukClick" CommandArgument="Delete" CommandName='<%# Eval("Taluk")%>'
                                                                            CausesValidation="true" OnClientClick="return confirm('Are you sure you want to delete this Taluk details?');">
                                                                        </asp:LinkButton>
                                                                    </td>
                                                                </tr>
                                                            </ItemTemplate>
                                                            <FooterTemplate></table></FooterTemplate>
                                                        </asp:Repeater>
                                                    </div>
                                                </div>
                                                <!-- table End -->

                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                    <!-- end wizard step-5 -->
                                    <!-- begin wizard step-6 -->
                                    <div class="tab-pane" id="tab_6">
                                        <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                                            <ContentTemplate>
                                                <br />
                                                <legend class="pull-left width-full">District</legend>
                                                <!-- begin row -->
                                                <div class="row">
                                                    <!-- begin col-4 -->
                                                    <div class="col-md-3">
                                                        <div class="form-group">
                                                            <label>District</label>
                                                            <asp:TextBox runat="server" ID="txtDistrict" class="form-control" Style="text-transform: uppercase"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ControlToValidate="txtDistrict" ValidationGroup="ValidateDistrict_Field" class="form_error" ID="RequiredFieldValidator9" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                            </asp:RequiredFieldValidator>
                                                        </div>
                                                    </div>
                                                    <!-- end col-4 -->
                                                    <!-- begin col-4 -->
                                                    <div class="col-md-3">
                                                        <div class="form-group">
                                                            <br />
                                                            <asp:Button runat="server" ID="btnDistrictSave" Text="Save" ValidationGroup="ValidateDistrict_Field" class="btn btn-success" OnClick="btnDistrictSave_Click" />
                                                            <asp:Button runat="server" ID="btnDistrictClear" Text="Clear" class="btn btn-danger" OnClick="btnDistrictClear_Click" />
                                                        </div>
                                                    </div>
                                                    <!-- end col-4 -->

                                                </div>
                                                <!-- end row -->
                                                <!-- table start -->
                                                <div class="col-md-12">
                                                    <div class="row">
                                                        <asp:Repeater ID="Repeater6" runat="server" EnableViewState="false">
                                                            <HeaderTemplate>
                                                                <table id="example5" class="display table">
                                                                    <thead>
                                                                        <tr>
                                                                            <th>S.No</th>
                                                                            <th>District</th>
                                                                            <th>Mode</th>
                                                                        </tr>
                                                                    </thead>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <tr>
                                                                    <td><%# Container.ItemIndex + 1 %></td>
                                                                    <td><%# Eval("District")%></td>
                                                                    <td>
                                                                        <asp:LinkButton ID="btnDeleteEnquiry_Grid" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Delete"
                                                                            Text="" OnCommand="GridDeleteDistrictClick" CommandArgument="Delete" CommandName='<%# Eval("District")%>'
                                                                            CausesValidation="true" OnClientClick="return confirm('Are you sure you want to delete this District details?');">
                                                                        </asp:LinkButton>
                                                                    </td>
                                                                </tr>
                                                            </ItemTemplate>
                                                            <FooterTemplate></table></FooterTemplate>
                                                        </asp:Repeater>
                                                    </div>
                                                </div>
                                                <!-- table End -->

                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                    <!-- end wizard step-6 -->
                                    <!-- begin wizard step-7 -->
                                    <div class="tab-pane" id="tab_7">
                                        <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                                            <ContentTemplate>
                                                <br />
                                                <legend class="pull-left width-full">State</legend>
                                                <!-- begin row -->
                                                <div class="row">
                                                    <!-- begin col-4 -->
                                                    <div class="col-md-3">
                                                        <div class="form-group">
                                                            <label>State</label>
                                                            <asp:TextBox runat="server" ID="txtState" class="form-control" Style="text-transform: uppercase"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ControlToValidate="txtState" ValidationGroup="ValidateState_Field" class="form_error" ID="RequiredFieldValidator10" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                            </asp:RequiredFieldValidator>
                                                        </div>
                                                    </div>
                                                    <!-- end col-4 -->
                                                    <!-- begin col-4 -->
                                                    <div class="col-md-3">
                                                        <div class="form-group">
                                                            <br />
                                                            <asp:Button runat="server" ID="btnStateSave" Text="Save" class="btn btn-success" ValidationGroup="ValidateState_Field" OnClick="btnStateSave_Click" />
                                                            <asp:Button runat="server" ID="btnStateClear" Text="Clear" class="btn btn-danger" OnClick="btnStateClear_Click" />
                                                        </div>
                                                    </div>
                                                    <!-- end col-4 -->

                                                </div>
                                                <!-- end row -->

                                                <!-- table start -->
                                                <div class="col-md-12">
                                                    <div class="row">
                                                        <asp:Repeater ID="Repeater7" runat="server" EnableViewState="false">
                                                            <HeaderTemplate>
                                                                <table id="example6" class="display table">
                                                                    <thead>
                                                                        <tr>
                                                                            <th>S.No</th>
                                                                            <th>State</th>
                                                                            <th>Mode</th>
                                                                        </tr>
                                                                    </thead>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <tr>
                                                                    <td><%# Container.ItemIndex + 1 %></td>
                                                                    <td><%# Eval("State")%></td>
                                                                    <td>
                                                                        <asp:LinkButton ID="btnDeleteEnquiry_Grid" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Delete"
                                                                            Text="" OnCommand="GridDeleteStateClick" CommandArgument="Delete" CommandName='<%# Eval("State")%>'
                                                                            CausesValidation="true" OnClientClick="return confirm('Are you sure you want to delete this State details?');">
                                                                        </asp:LinkButton>
                                                                    </td>
                                                                </tr>
                                                            </ItemTemplate>
                                                            <FooterTemplate></table></FooterTemplate>
                                                        </asp:Repeater>
                                                    </div>
                                                </div>
                                                <!-- table End -->
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                    <!-- end wizard step-7 -->
                                    <!-- begin wizard step-8 -->
                                    <div class="tab-pane" id="tab_8">
                                        <asp:UpdatePanel ID="UpdatePanel8" runat="server">
                                            <ContentTemplate>
                                                <br />
                                                <legend class="pull-left width-full">Increment Level</legend>
                                                <!-- begin row -->
                                                <div class="row">
                                                    <!-- begin col-4 -->
                                                    <div class="col-md-4">
                                                        <div class="form-group">
                                                            <label>Increment Level</label>
                                                            <asp:TextBox runat="server" ID="txtLevel" class="form-control" Style="text-transform: uppercase"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ControlToValidate="txtLevel" ValidationGroup="ValidateLevel_Field" class="form_error" ID="RequiredFieldValidator11" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                            </asp:RequiredFieldValidator>
                                                        </div>
                                                    </div>
                                                    <!-- end col-4 -->
                                                    <!-- begin col-4 -->
                                                    <div class="col-md-4">
                                                        <div class="form-group">
                                                            <br />
                                                            <asp:Button runat="server" ID="btnLevelSave" Text="Save" ValidationGroup="ValidateLevel_Field" class="btn btn-success" OnClick="btnLevelSave_Click" />
                                                            <asp:Button runat="server" ID="btnLevelClear" Text="Clear" class="btn btn-danger" OnClick="btnLevelClear_Click" />
                                                        </div>
                                                    </div>
                                                    <!-- end col-4 -->

                                                </div>
                                                <!-- end row -->
                                                <!-- table start -->
                                                <div class="col-md-12">
                                                    <div class="row">
                                                        <asp:Repeater ID="Repeater8" runat="server" EnableViewState="false">
                                                            <HeaderTemplate>
                                                                <table id="example7" class="display table">
                                                                    <thead>
                                                                        <tr>
                                                                            <th>S.No</th>
                                                                            <th>Level</th>
                                                                            <th>Mode</th>
                                                                        </tr>
                                                                    </thead>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <tr>
                                                                    <td><%# Container.ItemIndex + 1 %></td>
                                                                    <td><%# Eval("LevelCode")%></td>
                                                                    <td>
                                                                        <asp:LinkButton ID="btnDeleteEnquiry_Grid" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Delete"
                                                                            Text="" OnCommand="GridDeleteLevelClick" CommandArgument="Delete" CommandName='<%# Eval("LevelCode")%>'
                                                                            CausesValidation="true" OnClientClick="return confirm('Are you sure you want to delete this Level details?');">
                                                                        </asp:LinkButton>
                                                                    </td>
                                                                </tr>
                                                            </ItemTemplate>
                                                            <FooterTemplate></table></FooterTemplate>
                                                        </asp:Repeater>
                                                    </div>
                                                </div>
                                                <!-- table End -->
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                    <!-- end wizard step-8 -->

                                    <!-- begin wizard step-10 -->
                                    <div class="tab-pane" id="tab_10">
                                        <asp:UpdatePanel ID="UpdatePanel10" runat="server">
                                            <ContentTemplate>
                                                <br />
                                                <legend class="pull-left width-full">Work Load</legend>
                                                <!-- begin row -->
                                                <div class="row">
                                                    <!-- begin col-4 -->
                                                    <div class="col-md-4">
                                                        <div class="form-group">
                                                            <label>WorkLoad Name</label>
                                                            <asp:TextBox runat="server" ID="txtgrade" class="form-control" Style="text-transform: uppercase"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ControlToValidate="txtgrade" ValidationGroup="ValidateLevel_Field_Grade" class="form_error" ID="RequiredFieldValidator13" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                            </asp:RequiredFieldValidator>
                                                        </div>
                                                    </div>
                                                    <!-- end col-4 -->
                                                    <!-- begin col-4 -->
                                                    <div class="col-md-4">
                                                        <div class="form-group">
                                                            <br />
                                                            <asp:Button runat="server" ID="btngradesave" Text="Save" ValidationGroup="ValidateLevel_Field_Grade" class="btn btn-success" OnClick="btngradesave_Click" />
                                                            <asp:Button runat="server" ID="btngradeclr" Text="Clear" class="btn btn-danger" OnClick="btngradeClr_Click" />
                                                        </div>
                                                    </div>
                                                    <!-- end col-4 -->

                                                </div>
                                                <!-- end row -->
                                                <!-- table start -->
                                                <div class="col-md-12">
                                                    <div class="row">
                                                        <asp:Repeater ID="Repeater10" runat="server" EnableViewState="false">
                                                            <HeaderTemplate>
                                                                <table id="example7" class="display table">
                                                                    <thead>
                                                                        <tr>
                                                                            <th>S.No</th>
                                                                            <th>WorkLoad Name</th>
                                                                            <th>Mode</th>
                                                                        </tr>
                                                                    </thead>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <tr>
                                                                    <td><%# Container.ItemIndex + 1 %></td>
                                                                    <td><%# Eval("Grade")%></td>
                                                                    <td>
                                                                        <asp:LinkButton ID="btnDeleteEnquirySubSection_Grid" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Delete"
                                                                            Text="" OnCommand="btnDeleteEnquiryGrade_Grid_Command" CommandArgument="Delete" CommandName='<%# Eval("GradeID")%>'
                                                                            CausesValidation="true" OnClientClick="return confirm('Are you sure you want to delete this Sub Section details?');">
                                                                        </asp:LinkButton>
                                                                    </td>
                                                                </tr>
                                                            </ItemTemplate>
                                                            <FooterTemplate></table></FooterTemplate>
                                                        </asp:Repeater>
                                                    </div>
                                                </div>
                                                <!-- table End -->
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                    <!-- end wizard step-10 -->
                                    <!-- begin wizard step-11 -->
                                    <div class="tab-pane" id="tab_11">
                                        <asp:UpdatePanel ID="UpdatePanel11" runat="server">
                                            <ContentTemplate>
                                                <br />
                                                <legend class="pull-left width-full">Grade</legend>
                                                <!-- begin row -->
                                                <div class="row">
                                                    <!-- begin col-4 -->
                                                    <div class="col-md-4">
                                                        <div class="form-group">
                                                            <label>Policy Name</label>
                                                            <asp:TextBox runat="server" ID="txtPolicy" class="form-control" Style="text-transform: uppercase"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ControlToValidate="txtPolicy" ValidationGroup="ValidateLevel_Field_Policy" class="form_error" ID="RequiredFieldValidator14" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                            </asp:RequiredFieldValidator>
                                                        </div>
                                                    </div>
                                                    <!-- end col-4 -->
                                                    <!-- begin col-4 -->
                                                    <div class="col-md-4">
                                                        <div class="form-group">
                                                            <br />
                                                            <asp:Button runat="server" ID="btnPolysave" Text="Save" ValidationGroup="ValidateLevel_Field_Policy" class="btn btn-success" OnClick="btnPolicysave_Click" />
                                                            <asp:Button runat="server" ID="btnpolyclr" Text="Clear" class="btn btn-danger" OnClick="btnPolicyClr_Click" />
                                                        </div>
                                                    </div>
                                                    <!-- end col-4 -->

                                                </div>
                                                <!-- end row -->
                                                <!-- table start -->
                                                <div class="col-md-12">
                                                    <div class="row">
                                                        <asp:Repeater ID="Repeater11" runat="server" EnableViewState="false">
                                                            <HeaderTemplate>
                                                                <table id="example7" class="display table">
                                                                    <thead>
                                                                        <tr>
                                                                            <th>S.No</th>
                                                                            <th>Policies</th>
                                                                            <th>Mode</th>
                                                                        </tr>
                                                                    </thead>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <tr>
                                                                    <td><%# Container.ItemIndex + 1 %></td>
                                                                    <td><%# Eval("Policy")%></td>
                                                                    <td>
                                                                        <asp:LinkButton ID="btnDeleteEnquirySubSection_Grid" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Delete"
                                                                            Text="" OnCommand="btnDeleteEnquiryPolicy_Grid_Command" CommandArgument="Delete" CommandName='<%# Eval("PolicyID")%>'
                                                                            CausesValidation="true" OnClientClick="return confirm('Are you sure you want to delete this Sub Section details?');">
                                                                        </asp:LinkButton>
                                                                    </td>
                                                                </tr>
                                                            </ItemTemplate>
                                                            <FooterTemplate></table></FooterTemplate>
                                                        </asp:Repeater>
                                                    </div>
                                                </div>
                                                <!-- table End -->
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                    <!-- end wizard step-11 -->
                                    <!-- begin wizard step-12 -->
                                    <div class="tab-pane" id="tab_12">
                                        <asp:UpdatePanel ID="UpdatePanel12" runat="server">
                                            <ContentTemplate>
                                                <br />
                                                <legend class="pull-left width-full">Training</legend>
                                                <!-- begin row -->
                                                <div class="row">
                                                    <!-- begin col-4 -->
                                                    <div class="col-md-4">
                                                        <div class="form-group">
                                                            <label>Training Name</label>
                                                            <asp:TextBox runat="server" ID="txttrain" class="form-control" Style="text-transform: uppercase"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ControlToValidate="txttrain" ValidationGroup="ValidateLevel_Field_Train" class="form_error" ID="RequiredFieldValidator15" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                            </asp:RequiredFieldValidator>
                                                        </div>
                                                    </div>
                                                    <!-- end col-4 -->
                                                    <!-- begin col-4 -->
                                                    <div class="col-md-4">
                                                        <div class="form-group">
                                                            <br />
                                                            <asp:Button runat="server" ID="btnTraindsave" Text="Save" ValidationGroup="ValidateLevel_Field_Train" class="btn btn-success" OnClick="btnTrainsave_Click" />
                                                            <asp:Button runat="server" ID="btntrainclr" Text="Clear" class="btn btn-danger" OnClick="btnTrainClr_Click" />
                                                        </div>
                                                    </div>
                                                    <!-- end col-4 -->

                                                </div>
                                                <!-- end row -->
                                                <!-- table start -->
                                                <div class="col-md-12">
                                                    <div class="row">
                                                        <asp:Repeater ID="Repeater12" runat="server" EnableViewState="false">
                                                            <HeaderTemplate>
                                                                <table id="example7" class="display table">
                                                                    <thead>
                                                                        <tr>
                                                                            <th>S.No</th>
                                                                            <th>Training</th>
                                                                            <th>Mode</th>
                                                                        </tr>
                                                                    </thead>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <tr>
                                                                    <td><%# Container.ItemIndex + 1 %></td>
                                                                    <td><%# Eval("Training")%></td>
                                                                    <td>
                                                                        <asp:LinkButton ID="btnDeleteEnquiryTraining_Grid" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Delete"
                                                                            Text="" OnCommand="btnDeleteEnquiryTraining_Grid_Command" CommandArgument="Delete" CommandName='<%# Eval("TrainID")%>'
                                                                            CausesValidation="true" OnClientClick="return confirm('Are you sure you want to delete this Sub Section details?');">
                                                                        </asp:LinkButton>
                                                                    </td>
                                                                </tr>
                                                            </ItemTemplate>
                                                            <FooterTemplate></table></FooterTemplate>
                                                        </asp:Repeater>
                                                    </div>
                                                </div>
                                                <!-- table End -->
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                    <!-- end wizard step-12 -->
                                    <!-- begin wizard step-13 -->
                                    <div class="tab-pane" id="tab_13">
                                        <asp:UpdatePanel ID="UpdatePanel13" runat="server">
                                            <ContentTemplate>
                                                <br />
                                                <legend class="pull-left width-full">Reason Master</legend>
                                                <!-- begin row -->
                                                <div class="row">
                                                    <!-- begin col-4 -->
                                                    <div class="col-md-4">
                                                        <div class="form-group">
                                                            <label>Reason</label>
                                                            <asp:TextBox runat="server" ID="txtReason" class="form-control" Style="text-transform: uppercase"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ControlToValidate="txtreason" ValidationGroup="ValidateLevel_Field_Reason" class="form_error" ID="RequiredFieldValidator16" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                            </asp:RequiredFieldValidator>
                                                        </div>
                                                    </div>
                                                    <!-- end col-4 -->
                                                    <!-- begin col-4 -->
                                                    <div class="col-md-4">
                                                        <div class="form-group">
                                                            <br />
                                                            <asp:Button runat="server" ID="btnReasonSave" Text="Save" ValidationGroup="ValidateLevel_Field_Reason" class="btn btn-success" OnClick="btnReasonSave_Click" />
                                                            <asp:Button runat="server" ID="btnReasonClr" Text="Clear" class="btn btn-danger" OnClick="btnReasonClr_Click" />
                                                            <asp:LinkButton runat="server" ID="btnReasonDownload" Text="Download" class="btn btn-success" OnClick="btnReasonDownload_Click" />
                                                        </div>
                                                    </div>
                                                    <!-- end col-4 -->

                                                </div>
                                                <!-- end row -->
                                                <!-- table start -->
                                                <div class="col-md-12">
                                                    <div class="row">
                                                        <asp:Repeater ID="Repeater13" runat="server" EnableViewState="false">
                                                            <HeaderTemplate>
                                                                <table id="example7" class="display table">
                                                                    <thead>
                                                                        <tr>
                                                                            <th>S.No</th>
                                                                            <th>Reason</th>
                                                                            <th>Mode</th>
                                                                        </tr>
                                                                    </thead>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <tr>
                                                                    <td><%# Container.ItemIndex + 1 %></td>
                                                                    <td><%# Eval("Reason")%></td>
                                                                    <td>
                                                                        <asp:LinkButton ID="btnDeleteEnquiryReason_Grid" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Delete"
                                                                            Text="" OnCommand="btnDeleteEnquiryReason_Grid_Command" CommandArgument="Delete" CommandName='<%# Eval("ReasonID")%>'
                                                                            CausesValidation="true" OnClientClick="return confirm('Are you sure you want to delete this Sub Section details?');">
                                                                        </asp:LinkButton>
                                                                    </td>
                                                                </tr>
                                                            </ItemTemplate>
                                                            <FooterTemplate></table></FooterTemplate>
                                                        </asp:Repeater>
                                                    </div>
                                                </div>
                                                <!-- table End -->
                                            </ContentTemplate>

                                        </asp:UpdatePanel>
                                    </div>
                                    <!-- end wizard step-13 -->
                                    <!-- begin wizard step-14 -->
                                    <div class="tab-pane active" id="tab_14">
                                        <asp:UpdatePanel ID="UpdatePanel14" runat="server">
                                            <ContentTemplate>
                                                <br />
                                                <legend class="pull-left width-full">Category Master</legend>
                                                <!-- begin row -->
                                                <div class="row">
                                                    <!-- begin col-4 -->
                                                    <div class="col-md-4">
                                                        <div class="form-group">
                                                            <label>Category Name</label>
                                                            <asp:TextBox runat="server" ID="txtALWCateName" class="form-control"
                                                                Style="text-transform: uppercase"></asp:TextBox>

                                                            <asp:RequiredFieldValidator ControlToValidate="txtALWCateName"
                                                                ValidationGroup="ValidateLevel_Field_ALWCateName" class="form_error"
                                                                ID="RequiredFieldValidator17" runat="server" EnableClientScript="true"
                                                                ErrorMessage="This field is required.">
                                                            </asp:RequiredFieldValidator>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-2">
                                                        <div class="form-group">
                                                            <label>Type</label>
                                                            <asp:DropDownList runat="server" ID="txtCatType" class="form-control select2" Style="width: 100%">
                                                                <asp:ListItem Value="STAFF" Text="STAFF" Selected="True"></asp:ListItem>
                                                                <asp:ListItem Value="WORKER" Text="WORKER"></asp:ListItem>
                                                            </asp:DropDownList>            
                                                        </div>
                                                    </div>
                                                    <!-- end col-4 -->
                                                    <!-- begin col-4 -->
                                                    <div class="col-md-4">
                                                        <div class="form-group">
                                                            <br />
                                                            <asp:Button runat="server" ID="btnALWCateNameSave" Text="Save" ValidationGroup="ValidateLevel_Field_ALWCateName" class="btn btn-success" OnClick="btnALWCateNameSave_Click" />
                                                            <asp:Button runat="server" ID="btnALWCateNameClr" Text="Clear" class="btn btn-danger" OnClick="btnALWCateNameClr_Click" Visible="false" />
                                                            <asp:LinkButton runat="server" ID="btnALWCateNameDownload" Text="Download" class="btn btn-success" OnClick="btnALWCateNameDownload_Click" Visible="false"/>
                                                        </div>
                                                    </div>
                                                    <!-- end col-4 -->

                                                </div>
                                                <!-- end row -->
                                                <!-- table start -->
                                                <div class="col-md-12">
                                                    <div class="row">
                                                        <asp:Repeater ID="Repeater14" runat="server" EnableViewState="false">
                                                            <HeaderTemplate>
                                                                <table id="example7" class="display table">
                                                                    <thead>
                                                                        <tr>
                                                                            <th>S.No</th>
                                                                            <th>Category Name</th>
                                                                            <th>Type</th>
                                                                            <th>Mode</th>
                                                                        </tr>
                                                                    </thead>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <tr>
                                                                    <td><%# Container.ItemIndex + 1 %></td>
                                                                    <td><%# Eval("Category")%></td>
                                                                    <td><%# Eval("CatType")%></td>                                                                    
                                                                    <td>
                                                                        <asp:LinkButton ID="btnDeleteEnquiryCate_Grid" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Delete"
                                                                            Text="" OnCommand="btnDeleteEnquiryCate_Grid_Command" CommandArgument="Delete" CommandName='<%# Eval("id")%>'
                                                                            CausesValidation="true" OnClientClick="return confirm('Are you sure you want to delete this Sub Section details?');">
                                                                        </asp:LinkButton>
                                                                    </td>
                                                                </tr>
                                                            </ItemTemplate>
                                                            <FooterTemplate></table></FooterTemplate>
                                                        </asp:Repeater>
                                                    </div>
                                                </div>
                                                <!-- table End -->
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:PostBackTrigger ControlID="btnDeptDownload" />
                                                <asp:PostBackTrigger ControlID="btnPositionDownload" />
                                                <asp:PostBackTrigger ControlID="btnDesgDownload" />
                                                <asp:PostBackTrigger ControlID="btnWagesDownload" />
                                                <asp:PostBackTrigger ControlID="btnDivDownload" />
                                                <asp:PostBackTrigger ControlID="btnSubSectionDownload" />
                                                <asp:PostBackTrigger ControlID="btnReasonDownload" />
                                                <asp:PostBackTrigger ControlID="btnALWCateNameDownload" />
                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </div>
                                    <!-- end wizard step-14 -->

                                </div>
                            </div>

                        </div>
                    </div>
                    <!-- end panel -->
                </div>
                <!-- end col-12 -->
            </div>
            <!-- end row -->
        </section>
    </div>
    <!-- end #content -->ipt>
    <%--</ContentTemplate>
</asp:UpdatePanel>--%>
</asp:Content>

