<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.master" CodeFile="Employee_AppointmentLetter.aspx.cs" Inherits="HR_Employee_Profile_Employee_AppointmentLetter" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <!-- begin #content -->
    <div id="content" class="content-wrapper">
        <section class="content">
            <!-- begin breadcrumb -->
            <ol class="breadcrumb pull-right">
                <li><a href="javascript:;">Appointment Letter</a></li>
                <li class="active">Appointment Letter</li>
            </ol>
            <!-- end breadcrumb -->
            <!-- begin page-header -->
            <h1 class="page-header">Appointment Letter </h1>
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
                                    <!-- begin row -->
                                    <div class="row">
                                        <!-- begin col-4 -->
                                        <div class="col-md-3" runat="server" visible="false">
                                            <div class="form-group">
                                                <label>Appointment No</label>
                                                <asp:TextBox ID="txtAppNo" runat="server" CssClass="form-control"></asp:TextBox>
                                                <asp:RequiredFieldValidator ControlToValidate="txtAppNo" Display="Dynamic" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator6" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                                <asp:HiddenField runat="server" ID="HdnAuto_ID" />
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Employee Name</label>
                                                <asp:TextBox ID="txtemployee" runat="server" CssClass="form-control"></asp:TextBox>
                                                <asp:RequiredFieldValidator ControlToValidate="txtemployee" Display="Dynamic" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator4" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                             
                                                <asp:HiddenField runat="server" ID="HiddenField1" />
                                            </div>
                                        </div>
                                          <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Appointment Date</label>
                                                <asp:TextBox ID="txtAppDate" runat="server" CssClass="form-control datepicker"></asp:TextBox>
                                                <asp:RequiredFieldValidator ControlToValidate="txtAppDate" Display="Dynamic" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator2" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                                 <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterMode="ValidChars" FilterType="Custom,Numbers"
                                                    TargetControlID="txtAppDate" ValidChars="0123456789/">
                                                </cc1:FilteredTextBoxExtender>
                                            </div>
                                        </div>
                                      
                                      
                                        <!-- end col-4 -->
                                        <!-- begin col-4 -->
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Designation</label>
                                                <asp:TextBox ID="txtDesig" runat="server" CssClass="form-control"></asp:TextBox>
                                                <asp:RequiredFieldValidator ControlToValidate="txtDesig" Display="Dynamic" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator1" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                                <%-- <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterMode="ValidChars" FilterType="Custom,Numbers"
                                                    TargetControlID="txtDesig" ValidChars="0123456789.">
                                                </cc1:FilteredTextBoxExtender>--%>
                                            </div>
                                        </div>
                                        <!-- end col-4 -->
                                        <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Per Annum</label>
                                                    <asp:RadioButtonList ID="RdpPerAnnum" runat="server" RepeatColumns="2" class="form-control">
                                                        <asp:ListItem Selected="true" Text="CTC" style="padding-right: 40px" Value="CTC"></asp:ListItem>
                                                        <asp:ListItem Selected="False" Text="GROSS" Value="GROSS"></asp:ListItem>                                                        
                                                    </asp:RadioButtonList>
                                                </div>
                                            </div>
                                    </div>
                                    <!-- begin row -->
                                    <div class="row">

                                     
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Annual Salary</label>
                                                <asp:TextBox ID="txtAnnual" runat="server" CssClass="form-control" Text="0"></asp:TextBox>
                                                <asp:RequiredFieldValidator ControlToValidate="txtAnnual" Display="Dynamic" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator11" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" FilterMode="ValidChars" FilterType="Custom,Numbers"
                                                    TargetControlID="txtAnnual" ValidChars="0123456789.">
                                                </cc1:FilteredTextBoxExtender>
                                            </div>
                                        </div>
                                        <!-- end col-4 -->
                                        <!-- begin col-4 -->
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Prepared By</label>
                                                <asp:Label ID="txtPrep" runat="server" Text="Sivaram R" CssClass="form-control" ></asp:Label>
                                               <%-- <asp:RequiredFieldValidator ControlToValidate="txtPrep" Display="Dynamic" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator10" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>--%>
                                               <%-- <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" FilterMode="ValidChars" FilterType="Custom,Numbers"
                                                    TargetControlID="txtPrep" ValidChars="0123456789.">
                                                </cc1:FilteredTextBoxExtender>--%>
                                            </div>
                                        </div>
                                         <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Prepared By Designation</label>
                                                <asp:Label ID="txtPrepDesig" runat="server" Text="General Manager - HRD" CssClass="form-control"></asp:Label>
                                               <%-- <asp:RequiredFieldValidator ControlToValidate="txtPrepDesig" Display="Dynamic" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator3" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>--%>
                                              <%--  <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterMode="ValidChars" FilterType="Custom,Numbers"
                                                    TargetControlID="txtPrepDesig" ValidChars="0123456789.">
                                                </cc1:FilteredTextBoxExtender>--%>
                                            </div>
                                        </div>
                                          <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Address</label>
                                                <asp:TextBox ID="txtAddres" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" Columns="2" Style="resize: none"></asp:TextBox>
                                            </div>
                                        </div>
                                        <!-- end col-4 -->
                                    </div>
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Date of Joining</label>
                                                <asp:TextBox ID="txtdoj" runat="server" CssClass="form-control datepicker"></asp:TextBox>
                                                <asp:RequiredFieldValidator ControlToValidate="txtdoj" Display="Dynamic" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator5" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                                 <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" FilterMode="ValidChars" FilterType="Custom,Numbers"
                                                    TargetControlID="txtdoj" ValidChars="0123456789/">
                                                </cc1:FilteredTextBoxExtender>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Location</label>
                                                <asp:TextBox ID="txtloc" runat="server" CssClass="form-control"></asp:TextBox>
                                                <asp:RequiredFieldValidator ControlToValidate="txtloc" Display="Dynamic" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator7" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                               <%-- <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" FilterMode="ValidChars" FilterType="Custom,Numbers"
                                                    TargetControlID="txtloc" ValidChars="0123456789.">
                                                </cc1:FilteredTextBoxExtender>--%>
                                            </div>
                                        </div>
                                         <div class="col-md-2">
                                            <div class="form-group">
                                                <label>Basic</label>
                                                <asp:TextBox ID="txtBaseSal" runat="server" CssClass="form-control" Text="0"></asp:TextBox>
                                                <asp:RequiredFieldValidator ControlToValidate="txtBaseSal" Display="Dynamic" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator8" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" FilterMode="ValidChars" FilterType="Custom,Numbers"
                                                    TargetControlID="txtBaseSal" ValidChars="0123456789.">
                                                </cc1:FilteredTextBoxExtender>
                                            </div>
                                        </div>
                                         <div class="col-md-2">
                                            <div class="form-group">
                                                <label>DA</label>
                                                <asp:TextBox ID="txtDA" runat="server" CssClass="form-control" Text="0"></asp:TextBox>
                                                <asp:RequiredFieldValidator ControlToValidate="txtDA" Display="Dynamic" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator9" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" FilterMode="ValidChars" FilterType="Custom,Numbers"
                                                    TargetControlID="txtDA" ValidChars="0123456789.">
                                                </cc1:FilteredTextBoxExtender>
                                            </div>
                                        </div>
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>House Rent Allowance</label>
                                                <asp:TextBox ID="txtHRallow" runat="server" CssClass="form-control" Text="0"></asp:TextBox>
                                                <asp:RequiredFieldValidator ControlToValidate="txtHRallow" Display="Dynamic" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator12" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server" FilterMode="ValidChars" FilterType="Custom,Numbers"
                                                    TargetControlID="txtHRallow" ValidChars="0123456789.">
                                                </cc1:FilteredTextBoxExtender>
                                            </div>
                                        </div>
                                    </div>
                                     <div class="row">
                                         
                                         <div class="col-md-2">
                                            <div class="form-group">
                                                <label>Special Allowance</label>
                                                <asp:TextBox ID="txtspAllow" runat="server" CssClass="form-control" Text="0"></asp:TextBox>
                                                <asp:RequiredFieldValidator ControlToValidate="txtspAllow" Display="Dynamic" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator13" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server" FilterMode="ValidChars" FilterType="Custom,Numbers"
                                                    TargetControlID="txtspAllow" ValidChars="0123456789.">
                                                </cc1:FilteredTextBoxExtender>
                                            </div>
                                        </div>
                                         <div class="col-md-2">
                                            <div class="form-group">
                                                <label>Other Allowance</label>
                                                <asp:TextBox ID="txtOtherAllow" runat="server" CssClass="form-control" Text="0"></asp:TextBox>
                                                <asp:RequiredFieldValidator ControlToValidate="txtOtherAllow" Display="Dynamic" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator14" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender12" runat="server" FilterMode="ValidChars" FilterType="Custom,Numbers"
                                                    TargetControlID="txtOtherAllow" ValidChars="0123456789.">
                                                </cc1:FilteredTextBoxExtender>
                                            </div>
                                        </div>
                                           <div class="col-md-2">
                                            <div class="form-group">
                                                <label>PF Contribution @12%</label>
                                                <asp:TextBox ID="txtPF" runat="server" CssClass="form-control" Text="0"></asp:TextBox>
                                                <asp:RequiredFieldValidator ControlToValidate="txtPF" Display="Dynamic" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator15" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender13" runat="server" FilterMode="ValidChars" FilterType="Custom,Numbers"
                                                    TargetControlID="txtPF" ValidChars="0123456789.">
                                                </cc1:FilteredTextBoxExtender>
                                            </div>
                                        </div>
                                         <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Employer ESI Contribution @3.25</label>
                                                <asp:TextBox ID="txtEmpCont" runat="server" CssClass="form-control" Text="0"></asp:TextBox>
                                                <asp:RequiredFieldValidator ControlToValidate="txtEmpCont" Display="Dynamic" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator16" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender14" runat="server" FilterMode="ValidChars" FilterType="Custom,Numbers"
                                                    TargetControlID="txtEmpCont" ValidChars="0123456789.">
                                                </cc1:FilteredTextBoxExtender>
                                            </div>
                                        </div>
                                         <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Employee ESI Contribution @0.75</label>
                                                <asp:TextBox ID="txtESI_Employee" runat="server" CssClass="form-control" Text="0"></asp:TextBox>
                                                <asp:RequiredFieldValidator ControlToValidate="txtESI_Employee" Display="Dynamic" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator20" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterMode="ValidChars" FilterType="Custom,Numbers"
                                                    TargetControlID="txtESI_Employee" ValidChars="0123456789.">
                                                </cc1:FilteredTextBoxExtender>
                                            </div>
                                        </div>
                                        
                                    </div>
                                     <div class="row">
                                         
                                         <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Cost of Company(CTC)</label>
                                                <asp:TextBox ID="txtCOCC" runat="server" CssClass="form-control" Text="0"></asp:TextBox>
                                                <asp:RequiredFieldValidator ControlToValidate="txtCOCC" Display="Dynamic" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator17" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender15" runat="server" FilterMode="ValidChars" FilterType="Custom,Numbers"
                                                    TargetControlID="txtCOCC" ValidChars="0123456789.">
                                                </cc1:FilteredTextBoxExtender>
                                           	 </div>
                                        </div>
                                         <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Total Employee Deduction(C)</label>
                                                <asp:TextBox ID="txtEmpDed" runat="server" CssClass="form-control" Text="0"></asp:TextBox>
                                                <asp:RequiredFieldValidator ControlToValidate="txtEmpDed" Display="Dynamic" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator18" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender16" runat="server" FilterMode="ValidChars" FilterType="Custom,Numbers"
                                                    TargetControlID="txtEmpDed" ValidChars="0123456789.">
                                                </cc1:FilteredTextBoxExtender>
                                           	 </div>
                                        </div>
                                         <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Take Home Pay(A-C)</label>
                                                <asp:TextBox ID="txtthp" runat="server" CssClass="form-control" Text="0"></asp:TextBox>
                                                <asp:RequiredFieldValidator ControlToValidate="txtthp" Display="Dynamic" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator19" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender17" runat="server" FilterMode="ValidChars" FilterType="Custom,Numbers"
                                                    TargetControlID="txtthp" ValidChars="0123456789.">
                                                </cc1:FilteredTextBoxExtender>
                                           	 </div>
                                        </div>
                                         </div>
                                        
                                    <div class="row">
                                        <!-- begin col-4 -->
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <br />
                                                <asp:Button runat="server" ID="btnSave" Text="Save" class="btn btn-success"
                                                    ValidationGroup="Validate_Field" OnClick="btnSave_Click" />
                                                <asp:Button runat="server" ID="btnClear" Text="Clear" class="btn btn-danger"
                                                    OnClick="btnClear_Click" />
                                            </div>
                                        </div>
                                        <!-- end col-4 -->
                                    </div>
                                    <!-- end row -->

                                    <!-- table start -->
                                    <asp:Panel runat="server" ID="Panel1" ScrollBars="Both">
                                        <div class="col-md-12">
                                            <div class="row">
                                                <asp:Repeater ID="Repeater1" runat="server" EnableViewState="false">
                                                    <HeaderTemplate>
                                                        <table class="table table-responsive table-bordered table-hover">
                                                            <thead>
                                                                <tr>                                                                    
                                                                    <th>App.No</th>
                                                                    <th>Name</th>
                                                                    <th>Appointment Date</th>
                                                                    <th>Designation</th>
                                                                    <th>Annual Salary</th>
                                                                    <th>Mode</th>
                                                                </tr>
                                                            </thead>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <tr>                                                            
                                                            <td><%# Eval("AppNo")%></td>
                                                            <td><%# Eval("EmpName")%></td>
                                                            <td><%# Eval("Date_Str")%></td>
                                                            <td><%# Eval("Designation")%></td>
                                                            <td><%# Eval("AnnualSalary")%></td>
                                                           
                                                            <td>
                                                                <asp:LinkButton ID="btnEditEnquiry_Grid" class="btn btn-success btn-sm fa fa-pencil" runat="server" ToolTip="Edit"
                                                                    Text=""  OnCommand="btnEditEnquiry_Grid_Command" CommandArgument="Edit" CommandName='<%# Eval("AppNo")%>'>
                                                                </asp:LinkButton>
                                                                <asp:LinkButton ID="btnDeleteEnquiry_Grid" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Delete"
                                                                    Text="" OnCommand="btnDeleteEnquiry_Grid_Command" CommandArgument="Delete" CommandName='<%# Eval("AppNo")%>'
                                                                    CausesValidation="true" OnClientClick="return confirm('Are you sure you want to delete this Appointment details?');">
                                                                </asp:LinkButton>
                                                                <asp:LinkButton ID="btnPrint_App" class="btn btn-primary btn-sm fa fa-print" runat="server" ToolTip="Print"
                                                                    Text="" OnCommand="btnPrintApp_Command" CommandArgument="Print" CommandName='<%# Eval("AppNo")%>'>
                                                                </asp:LinkButton>
                                                            </td>
                                                        </tr>
                                                    </ItemTemplate>
                                                    <FooterTemplate></table></FooterTemplate>
                                                </asp:Repeater>
                                            </div>
                                        </div>
                                        <!-- table End -->
                                    </asp:Panel>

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


    <script type="text/javascript">
        $(document).ready(function () {
            $('#example').dataTable();
            $('.datepicker').datepicker({
                autoclose: true,
                format: 'dd/mm/yyyy'
            });
        });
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
    <script type="text/javascript">
        function SaveMsgAlert(msg) {
            alert(msg);
        }
    </script>
</asp:Content>

