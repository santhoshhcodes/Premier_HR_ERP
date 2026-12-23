<%@ Page Title="Advance Payment Issue" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="AdvancePay.aspx.cs" Inherits="HR_Advance_AdvancePay" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">
        function SaveMsgAlert(msg) {
            alert(msg);
        }
    </script>


    <script src="assets/js/master_list_jquery.min.js"></script>
    <script src="assets/js/master_list_jquery-ui.min.js"></script>
    <link href="assets/css/master_list_jquery-ui.css" rel="stylesheet" type="text/css" />
    <script>
        $(document).ready(function () {
            $('#example').dataTable();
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

    <!-- begin #content -->
    <div id="content" class="content-wrapper">
        <section class="content">
            <!-- begin breadcrumb -->
            <ol class="breadcrumb pull-right">
                <li><a href="javascript:;">Advance</a></li>
                <li class="active">Advance Payment</li>
            </ol>
            <!-- end breadcrumb -->
            <!-- begin page-header -->
            <h1 class="page-header">Loan Payment</h1>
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
                                        <!-- begin row -->
                                        <div class="row">
                                            <!-- begin col-4 -->
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Grade Type</label>
                                                    <asp:DropDownList runat="server" ID="ddlWagesType" class="form-control select2" Style="width: 100%;"
                                                        AutoPostBack="true" OnSelectedIndexChanged="ddlWagesType_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <!-- end col-4 -->
                                            <!-- begin col-4 -->
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Existing Code</label>
                                                    <asp:DropDownList runat="server" ID="ddlExistingCode" class="form-control select2" Style="width: 100%;"
                                                        AutoPostBack="true" OnSelectedIndexChanged="ddlExistingCode_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <!-- end col-4 -->
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Employee Name</label>
                                                    <asp:Label runat="server" ID="txtEmpName" class="form-control" BackColor="#F3F3F3"></asp:Label>
                                                </div>
                                            </div>
                                        </div>
                                        <!-- end row -->
                                        <!-- begin row -->
                                        <div class="row">
                                            <!-- begin col-4 -->
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Machine ID</label>
                                                    <asp:Label runat="server" ID="txtTokenNo" class="form-control" BackColor="#F3F3F3"></asp:Label>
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
                                            <!-- begin col-4 -->
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Designation</label>
                                                    <asp:Label runat="server" ID="txtDesignation" class="form-control" BackColor="#F3F3F3"></asp:Label>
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
                                                    <label>Basic Salary</label>
                                                    <asp:Label runat="server" ID="txtBasicSal" class="form-control" BackColor="#F3F3F3"></asp:Label>
                                                </div>
                                            </div>
                                            <!-- end col-4 -->
                                            <!-- begin col-4 -->
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Date</label>
                                                    <asp:TextBox runat="server" ID="txtFromDate" class="form-control datepicker"></asp:TextBox>
                                                </div>
                                            </div>
                                            <!-- end col-4 -->
                                            <!-- begin col-4 -->
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Advance Amount</label>
                                                    <asp:TextBox runat="server" ID="txtAdvAmt" class="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <!-- end col-4 -->
                                        </div>
                                        <!-- end row -->

                                        <!-- begin row -->
                                        <div class="row">
                                            <!-- begin col-4 -->
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Balance Amount</label>
                                                    <asp:TextBox runat="server" ID="txtBalanceAmt" class="form-control" Enabled="false" Text="0"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Month</label>
                                                    <asp:DropDownList runat="server" ID="ddlMonth" class="form-control select2"
                                                        Style="width: 100%;">
                                                        <asp:ListItem Value="-Select-">-Select-</asp:ListItem>
                                                        <asp:ListItem Value="January">January</asp:ListItem>
                                                        <asp:ListItem Value="February">February</asp:ListItem>
                                                        <asp:ListItem Value="March">March</asp:ListItem>
                                                        <asp:ListItem Value="April">April</asp:ListItem>
                                                        <asp:ListItem Value="May">May</asp:ListItem>
                                                        <asp:ListItem Value="June">June</asp:ListItem>
                                                        <asp:ListItem Value="July">July</asp:ListItem>
                                                        <asp:ListItem Value="August">August</asp:ListItem>
                                                        <asp:ListItem Value="September">September</asp:ListItem>
                                                        <asp:ListItem Value="October">October</asp:ListItem>
                                                        <asp:ListItem Value="November">November</asp:ListItem>
                                                        <asp:ListItem Value="December">December</asp:ListItem>
                                                    </asp:DropDownList>
                                                    <asp:HiddenField ID="HiddenField1" runat="server" />
                                                    <asp:RequiredFieldValidator ControlToValidate="ddlMonth" Display="Dynamic" InitialValue="-Select-" ValidationGroup="ValidateDept_Field" class="form_error" ID="RequiredFieldValidator3" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                  </asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                            <!-- end col-4 -->
                                            <!-- begin col-4 -->
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>No Of Installment</label>
                                                    <asp:TextBox runat="server" ID="txtNoofMonths" class="form-control"
                                                        AutoPostBack="true" OnTextChanged="txtNoofMonths_TextChanged"></asp:TextBox>
                                                </div>
                                            </div>
                                            <!-- end col-4 -->



                                            <!-- begin col-4 -->
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Monthly Deduction</label>
                                                    <asp:TextBox runat="server" ID="txtMonthlyDed" class="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                        <!-- end row -->
                                        <!-- end col-4 -->
                                        <div class="row">
                                            <!-- begin col-4 -->
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <br />
                                                    <asp:FileUpload ID="filUpload" runat="server" CssClass="btn btn-default fileinput-button" Style="margin-bottom: 20px;" />
                                                </div>
                                            </div>
                                            <!-- end col-4 -->


                                        </div>
                                        <!-- end row -->
                                        <!-- begin row -->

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
                                        <div class="col-md-12">
                                            <div class="row">
                                                <asp:Repeater ID="Repeater1" runat="server" EnableViewState="false">
                                                    <HeaderTemplate>
                                                        <table id="example" class="display table">
                                                            <thead>
                                                                <tr>

                                                                    <%--<th>MachineID</th>--%>
                                                                    <th>EmpNo</th>
                                                                    <th>TransDate</th>
                                                                    <th>Amount</th>
                                                                    <th>Status</th> 
                                                                </tr>
                                                            </thead>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <tr>
                                                            <td><%# Eval("EmpNo")%></td>
                                                            <td><%# Eval("Trans")%></td>
                                                            <td><%# Eval("Amount")%></td>
                                                            <td>
                                                                <asp:Label ID="lblStatus" Width="100%" runat="server" class="control-label" Text='<%# Eval("Status") %>'></asp:Label>
                                                            </td>
                                                            <%--<td runat="server" visible="false">
                                                                <asp:LinkButton ID="btnCancelEnquiry_Grid" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Cancel"
                                                                    Text="" OnCommand="GridCancelEnquiryClick" CommandArgument='<%#Eval("EmpNo")%>' CommandName='<%# Eval("EmpNo")%>'
                                                                    CausesValidation="true" OnClientClick="return confirm('Are you sure you want to Delete this Employee details?');">
                                     </asp:LinkButton>
                                                            </td>--%>

                                                        </tr>
                                                    </ItemTemplate>
                                                    <FooterTemplate></table></FooterTemplate>
                                                </asp:Repeater>
                                            </div>
                                        </div>

                                    </div>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:PostBackTrigger ControlID="btnSave" />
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


</asp:Content>

