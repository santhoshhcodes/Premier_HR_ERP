<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="HR_ELCredit_Mst.aspx.cs" Inherits="HR_Master_HR_ELCredit_Mst" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div id="content" class="content-wrapper">
        <section class="content">
            <!-- begin breadcrumb -->
            <ol class="breadcrumb pull-right">
                <li><a href="javascript:;">HR Master</a></li>
                <li class="active">EL Credit</li>
            </ol>
            <!-- end breadcrumb -->
            <!-- begin page-header -->
            <h1 class="page-header">EL Credit Details</h1>
            <!-- end page-header -->

            <!-- begin row -->
            <div class="row">
                <!-- begin col-12 -->
                <div class="col-md-12">
                    <!-- begin panel -->
                    <div class="panel panel-inverse">

                        <div class="panel-body">
                            <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                <ContentTemplate>

                                    <!-- begin row -->
                                    <div class="row">
                                        <!-- begin col-4 -->
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>Year</label>
                                                <asp:DropDownList runat="server" ID="ddlYear" class="form-control select2" Style="width: 100%;">
                                                    <%--AutoPostBack="true" OnSelectedIndexChanged="ddlYear_SelectedIndexChanged"--%>
                                                </asp:DropDownList>
                                                <asp:HiddenField ID="txtID" runat="server" />
                                                <asp:RequiredFieldValidator ControlToValidate="ddlYear" Display="Dynamic" InitialValue="-Select-" ValidationGroup="ValidateDept_Field" class="form_error" ID="RequiredFieldValidator2" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                            </div>
                                        </div>

                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>Month</label>
                                                <asp:DropDownList runat="server" ID="ddlMonth" class="form-control select2"
                                                    Style="width: 100%;" AutoPostBack="true" OnSelectedIndexChanged="ddlMonth_SelectedIndexChanged">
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
                                                <asp:RequiredFieldValidator ControlToValidate="ddlYear" Display="Dynamic" InitialValue="-Select-" ValidationGroup="ValidateDept_Field" class="form_error" ID="RequiredFieldValidator3" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                            </div>
                                        </div>

                                        <!-- end col-4 -->
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>Leave Type</label>
                                                <asp:DropDownList runat="server" ID="ddlleave" class="form-control select2" AutoPostBack="true"
                                                    OnSelectedIndexChanged="ddlleave_SelectedIndexChanged">
                                                </asp:DropDownList>
                                                <asp:RequiredFieldValidator ControlToValidate="ddlleave" Display="Dynamic"
                                                    InitialValue="-Select-" ValidationGroup="ValidateDept_Field" class="form_error"
                                                    D="RequiredFieldValidator4" runat="server" EnableClientScript="true"
                                                    ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <!-- begin col-4 -->
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>EmpNo</label>
                                                <asp:DropDownList runat="server" ID="txtEmpNo" class="form-control select2" AutoPostBack="true" OnSelectedIndexChanged="txtEmpNo_OnSelectedIndexChanged"></asp:DropDownList>
                                                <asp:RequiredFieldValidator ControlToValidate="txtEmpNo" Display="Dynamic" InitialValue="-Select-" ValidationGroup="ValidateDept_Field" class="form_error" ID="RequiredFieldValidator20" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Emp Name</label>
                                                <asp:TextBox runat="server" ReadOnly="true" ID="txtEmpName" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>
                                        <!-- end col-4 -->
                                        <!-- begin col-4 -->
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>No.of.Days Credit</label>
                                                <asp:TextBox runat="server" ID="txtEL_Credit_Days" class="form-control"></asp:TextBox>
                                                <asp:RequiredFieldValidator ControlToValidate="txtEL_Credit_Days" Display="Dynamic" ValidationGroup="ValidateDept_Field" class="form_error" ID="RequiredFieldValidator1" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                            </div>
                                        </div>

                                        <div class="col-md-2" runat="server">
                                            <div class="form-group">
                                                <label>Credit Date</label>
                                                <asp:TextBox runat="server" ID="txtCrDate" class="form-control datepicker">
                                                </asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-md-4" runat="server">
                                            <div class="form-group">
                                                <label>Reason</label>
                                                <asp:TextBox runat="server" ID="txtReason" Rows="2" TextMode="MultiLine" Style="resize: none"
                                                    class="form-control">
                                                </asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-md-3" runat="server" visible="false">
                                            <div class="form-group">
                                                <label>From Date</label>
                                                <asp:TextBox runat="server" ID="TextBox2" class="form-control datepicker">
                                                </asp:TextBox>
                                            </div>
                                        </div>


                                        <div class="col-md-3" runat="server" visible="false">
                                            <div class="form-group">
                                                <label>From Date</label>
                                                <asp:TextBox runat="server" ID="txtfromDate" class="form-control datepicker">
                                                </asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-3" runat="server" visible="false">
                                            <div class="form-group">
                                                <label>To Date</label>
                                                <asp:TextBox runat="server" ID="txtTodate" class="form-control datepicker">
                                                </asp:TextBox>
                                            </div>
                                        </div>
                                        <!-- end col-4 -->
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <br />
                                                <asp:FileUpload ID="FileUpload" runat="server" />
                                            </div>
                                        </div>
                                    </div>
                                    <!-- end row -->


                                    <div class="row">
                                        <div class="col-md-3"></div>
                                        <!-- begin col-4 -->
                                        <div class="col-md-8">
                                            <div class="form-group">
                                                <br />
                                                <asp:Button runat="server" ID="btnSave" Text="Save" class="btn btn-success"
                                                    ValidationGroup="ValidateDept_Field" OnClick="btnSave_Click" />
                                                <asp:Button runat="server" ID="btnClear" Text="Clear" class="btn btn-danger"
                                                    OnClick="btnClear_Click" />
                                                <asp:Button runat="server" ID="btnUpload" Text="Upload" class="btn btn-success"
                                                    OnClick="btnUpload_Click" />
                                                <asp:Button runat="server" ID="btnDownload" Text="Download" class="btn btn-warning"
                                                    OnClick="btnDownload_Click" />
                                                <asp:Button runat="server" ID="btnDownloadOld" Visible="false" Text="Upload Format Download" class="btn btn-warning"
                                                    OnClick="btnDownloadOld_Click" />
                                                <asp:Button runat="server" ID="BtnbalEL" Text="Leave Balance" class="btn btn-sucess"
                                                    OnClick="btnBtnbalELDownload_Click" />

                                                <asp:Button runat="server" ID="btnALWAutoCalc" Text="ALW Auto Calculate" class="btn btn-success" Visible="false"
                                                    OnClick="btnALWAutoCalc_Click" />

                                                 <asp:Button runat="server" ID="btnAutoCalc_EL_CL" Text="Auto Opening(EL & CL)" class="btn btn-success"
                                                    OnClick="btnAutoCalc_EL_CL_Click" />
                                            </div>
                                        </div>
                                        <!-- end col-8 -->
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
                                                                <th>S.No</th>
                                                                <th>Leave Type</th>
                                                                <th>Year</th>
                                                                <th>EmpNo</th>
                                                                <th>Emp Name</th>
                                                                <th>No.of.Days</th>
                                                                <th runat="server" id="thOpening">Opening</th>
                                                                <th runat="server" id="thTaken">Taken</th>
                                                                <th runat="server" id="thClosing">Closing</th>
                                                                <th runat="server" id="thTransDate">TransDate</th>
                                                                <th runat="server" id="thReason">Reason</th>
                                                                <th>Mode</th>
                                                            </tr>
                                                        </thead>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <tr>
                                                        <td><%# Container.ItemIndex + 1 %></td>
                                                        <td><%# Eval("LeaveType")%></td>
                                                        <td><%# Eval("EL_Year")%></td>
                                                        <td><%# Eval("EmpNo")%></td>
                                                        <td><%# Eval("EmpName")%></td>
                                                        <td><%# Eval("EL_Days")%></td>
                                                        <td runat="server" id="tdOpening"><%# Eval("OP_D")%></td>
                                                        <td runat="server" id="tdTaken"><%# Eval("T_D")%></td>
                                                        <td runat="server" id="tdClosing"><%# Eval("CL_D")%></td>
                                                        <td runat="server" id="tdTransDate"><%# Eval("TransDate")%></td>
                                                        <td runat="server" id="tdReason"><%# Eval("Reason")%></td>
                                                        <%--<td><%# Eval("NFH_Type")%></td>--%>
                                                        <td>
                                                            <asp:LinkButton ID="btnEditEnquiry_Grid" class="btn btn-success btn-sm fa fa-pencil" runat="server" ToolTip="Edit"
                                                                Text="" OnCommand="GridEditEnquiryClick" CommandArgument='<%#Eval("LeaveType")+","+Eval("EL_Year")%>' CommandName='<%# Eval("EmpNo")%>'></asp:LinkButton>
                                                            <asp:LinkButton ID="btnDeleteEnquiry_Grid" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Delete"
                                                                Text="" OnCommand="GridDeleteEnquiryClick" Visible="false" CommandArgument='<%# Eval("EL_Year")%>' CommandName='<%# Eval("EmpNo")%>'
                                                                CausesValidation="true" OnClientClick="return confirm('Are you sure you want to delete this EL Credit details?');">
                                                            </asp:LinkButton>
                                                        </td>

                                                    </tr>
                                                </ItemTemplate>
                                                <FooterTemplate></table></FooterTemplate>
                                            </asp:Repeater>
                                        </div>
                                    </div>
                                    <!-- table End -->
                                    <div class="form-group">
                                        <div class="row">
                                            <asp:GridView ID="gvEmp" runat="server" AutoGenerateColumns="false">
                                                <Columns>
                                                    <asp:TemplateField>
                                                        <HeaderTemplate>EmpNo</HeaderTemplate>
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblEmpNo" runat="server" Text='<%# Eval("EmpNo") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <HeaderTemplate>ExistingCode</HeaderTemplate>
                                                        <ItemTemplate>
                                                            <asp:Label ID="ExistingCode" runat="server" Text='<%# Eval("ExisistingCode") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <HeaderTemplate>FirstName</HeaderTemplate>
                                                        <ItemTemplate>
                                                            <asp:Label ID="FirstName" runat="server" Text='<%# Eval("EmpName") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <HeaderTemplate>Opening Days</HeaderTemplate>
                                                        <ItemTemplate>
                                                            <asp:Label ID="Days" runat="server" Text="0"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <HeaderTemplate>Leave Type</HeaderTemplate>
                                                        <ItemTemplate>
                                                            <asp:Label ID="Days" runat="server" Text="0"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:PostBackTrigger ControlID="btnDownload" />
                                    <asp:PostBackTrigger ControlID="btnUpload" />
                                    <asp:PostBackTrigger ControlID="BtnbalEL" />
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

    <script src="assets/js/master_list_jquery.min.js"></script>
    <script src="assets/js/master_list_jquery-ui.min.js"></script>
    <link href="assets/css/master_list_jquery-ui.css" rel="stylesheet" type="text/css" />
    <%--<script src="assets/js/form-wizards.demo.min.js"></script>--%>
    <script type="text/javascript">
        $(document).ready(function () {
            $('#example').dataTable();
            $('.select2').select2();
            $('.datepicker').datepicker({
                autoclose: true,
                format: 'dd/mm/yyyy'
            });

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
                    $('.select2').select2();
                    $('#example').dataTable();
                    $('.datepicker').datepicker({
                        autoclose: true,
                        format: 'dd/mm/yyyy'
                    });
                }
            });
        };
    </script>

</asp:Content>

