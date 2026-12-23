<%@ Page Title="Deduction Master" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="MstDeduction.aspx.cs" Inherits="HR_Master_MstDeduction" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <style>
        .act-btn { display: inline-flex; align-items: center; justify-content: center; width: 36px; height: 36px;
                   border-radius: 50%; text-decoration: none !important; cursor: pointer; margin-right: 8px;
                   transition: all .18s ease; line-height: 0; }
        .act-btn svg { display: block; }
        .act-edit { background: #e8f0fe; color: #2f6fed !important; }
        .act-edit:hover { background: #2f6fed; color: #fff !important; box-shadow: 0 4px 10px rgba(47,111,237,.40); transform: translateY(-2px); }
        .act-delete { background: #fdeceb; color: #e0483b !important; }
        .act-delete:hover { background: #e0483b; color: #fff !important; box-shadow: 0 4px 10px rgba(224,72,59,.40); transform: translateY(-2px); }
        #example { border-collapse: separate; border-spacing: 0; width: 100%; }
        #example thead th { background: #f6f8fa; color: #5b6770; font-size: 12px; text-transform: uppercase;
                            letter-spacing: .04em; font-weight: 700; border-bottom: 2px solid #e3e8ee !important; padding: 12px 10px; }
        #example tbody td { padding: 12px 10px; vertical-align: middle; border-top: 1px solid #eef1f4; font-size: 13px; }
        #example tbody tr:hover { background: #f9fbfd; }
        .sec-title { font-weight: 700; color: #1f3a63; border-bottom: 2px solid #e3e8ee; padding-bottom: 6px; margin: 5px 0 15px 0; }
    </style>

    <div id="content" class="content-wrapper">
        <section class="content">
            <ol class="breadcrumb pull-right">
                <li><a href="javascript:;">Master</a></li>
                <li class="active">Deduction Master</li>
            </ol>
            <h1 class="page-header">Deduction Master</h1>

            <div class="row">
                <div class="col-md-12">
                    <div class="panel panel-inverse">
                        <asp:UpdatePanel ID="upDeduction" runat="server">
                            <ContentTemplate>
                                <div class="panel-body">
                                    <asp:HiddenField ID="hfID" runat="server" />

                                    <!-- ===================== 1. HRD DEDUCTION ===================== -->
                                    <h4 class="sec-title">1. HRD Deduction</h4>
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Grade</label>
                                                <asp:DropDownList ID="ddlGrade" runat="server" class="form-control select2" Style="width: 100%;">
                                                </asp:DropDownList>
                                                <asp:RequiredFieldValidator ControlToValidate="ddlGrade" InitialValue="-Select-" Display="Dynamic"
                                                    ValidationGroup="Validate_HRD" class="form_error" ID="rfvGrade" runat="server"
                                                    EnableClientScript="true" ErrorMessage="Select the grade.">
                                                </asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Family Amount</label>
                                                <asp:TextBox runat="server" ID="txtFamilyAmt" class="form-control" MaxLength="10" Text="0.00"></asp:TextBox>
                                                <cc1:FilteredTextBoxExtender ID="ftFamily" runat="server" FilterMode="ValidChars" FilterType="Custom,Numbers"
                                                    TargetControlID="txtFamilyAmt" ValidChars="0123456789.">
                                                </cc1:FilteredTextBoxExtender>
                                                <asp:RequiredFieldValidator ControlToValidate="txtFamilyAmt" Display="Dynamic"
                                                    ValidationGroup="Validate_HRD" class="form_error" ID="rfvFamily" runat="server"
                                                    EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Bachelor Amount</label>
                                                <asp:TextBox runat="server" ID="txtBachelorAmt" class="form-control" MaxLength="10" Text="0.00"></asp:TextBox>
                                                <cc1:FilteredTextBoxExtender ID="ftBachelor" runat="server" FilterMode="ValidChars" FilterType="Custom,Numbers"
                                                    TargetControlID="txtBachelorAmt" ValidChars="0123456789.">
                                                </cc1:FilteredTextBoxExtender>
                                                <asp:RequiredFieldValidator ControlToValidate="txtBachelorAmt" Display="Dynamic"
                                                    ValidationGroup="Validate_HRD" class="form_error" ID="rfvBachelor" runat="server"
                                                    EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <br />
                                                <asp:Button runat="server" ID="btnSave" Text="Save" class="btn btn-success"
                                                    ValidationGroup="Validate_HRD" OnClick="btnSave_Click" />
                                                <asp:Button runat="server" ID="btnCancel" Text="Cancel" class="btn btn-danger"
                                                    CausesValidation="false" OnClick="btnCancel_Click" />
                                            </div>
                                        </div>
                                    </div>

                                    <div class="col-md-12">
                                        <div class="row">
                                            <asp:Repeater ID="Repeater1" runat="server" EnableViewState="false">
                                                <HeaderTemplate>
                                                    <table id="example" class="display table">
                                                        <thead>
                                                            <tr>
                                                                <th>S.No</th>
                                                                <th>Grade</th>
                                                                <th>Family Amount</th>
                                                                <th>Bachelor Amount</th>
                                                                <th>Mode</th>
                                                            </tr>
                                                        </thead>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <tr>
                                                        <td><%# Container.ItemIndex + 1 %></td>
                                                        <td><%# Eval("Grade")%></td>
                                                        <td><%# Eval("FamilyAmt", "{0:0.00}")%></td>
                                                        <td><%# Eval("BachelorAmt", "{0:0.00}")%></td>
                                                        <td style="white-space: nowrap;">
                                                            <asp:LinkButton ID="btnEditGrid" runat="server" CssClass="act-btn act-edit" ToolTip="Edit"
                                                                Text='<svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><path d="M12 20h9"/><path d="M16.5 3.5a2.121 2.121 0 0 1 3 3L7 19l-4 1 1-4L16.5 3.5z"/></svg>'
                                                                OnCommand="GridEditClick" CommandArgument='<%# Eval("ID")%>' CommandName="Edit" CausesValidation="false">
                                                            </asp:LinkButton>
                                                            <asp:LinkButton ID="btnDeleteGrid" runat="server" CssClass="act-btn act-delete" ToolTip="Delete"
                                                                Text='<svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><polyline points="3 6 5 6 21 6"/><path d="M19 6l-1 14a2 2 0 0 1-2 2H8a2 2 0 0 1-2-2L5 6"/><path d="M10 11v6"/><path d="M14 11v6"/><path d="M9 6V4a1 1 0 0 1 1-1h4a1 1 0 0 1 1 1v2"/></svg>'
                                                                OnCommand="GridDeleteClick" CommandArgument='<%# Eval("ID")%>' CommandName="Delete" CausesValidation="false"
                                                                OnClientClick="return confirm('Are you sure you want to delete this HRD deduction?');">
                                                            </asp:LinkButton>
                                                        </td>
                                                    </tr>
                                                </ItemTemplate>
                                                <FooterTemplate></table></FooterTemplate>
                                            </asp:Repeater>
                                        </div>
                                    </div>

                                    <!-- ===================== 2-5. OTHER DEDUCTIONS ===================== -->
                                    <div class="row" style="margin-top: 25px;">
                                        <div class="col-md-12">
                                            <h4 class="sec-title">Other Deduction And Allowances </h4>
                                            <asp:HiddenField ID="hfIDOther" runat="server" />
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Amenities Amount</label>
                                                <asp:TextBox runat="server" ID="txtAmenitiesAmt" class="form-control" MaxLength="10" Text="0.00"></asp:TextBox>
                                                <cc1:FilteredTextBoxExtender ID="ftAmenities" runat="server" FilterMode="ValidChars" FilterType="Custom,Numbers"
                                                    TargetControlID="txtAmenitiesAmt" ValidChars="0123456789.">
                                                </cc1:FilteredTextBoxExtender>
                                                <asp:RequiredFieldValidator ControlToValidate="txtAmenitiesAmt" Display="Dynamic"
                                                    ValidationGroup="Validate_Other" class="form_error" ID="rfvAmenitiesAmt" runat="server"
                                                    EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Temple Deduction</label>
                                                <asp:TextBox runat="server" ID="txtTempleAmt" class="form-control" MaxLength="10" Text="0.00"></asp:TextBox>
                                                <cc1:FilteredTextBoxExtender ID="ftTemple" runat="server" FilterMode="ValidChars" FilterType="Custom,Numbers"
                                                    TargetControlID="txtTempleAmt" ValidChars="0123456789.">
                                                </cc1:FilteredTextBoxExtender>
                                                <asp:RequiredFieldValidator ControlToValidate="txtTempleAmt" Display="Dynamic"
                                                    ValidationGroup="Validate_Other" class="form_error" ID="rfvTempleAmt" runat="server"
                                                    EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Educational Deduction Amount</label>
                                                <asp:TextBox runat="server" ID="txtEducationAmt" class="form-control" MaxLength="10" Text="0.00"></asp:TextBox>
                                                <cc1:FilteredTextBoxExtender ID="ftEducation" runat="server" FilterMode="ValidChars" FilterType="Custom,Numbers"
                                                    TargetControlID="txtEducationAmt" ValidChars="0123456789.">
                                                </cc1:FilteredTextBoxExtender>
                                                <asp:RequiredFieldValidator ControlToValidate="txtEducationAmt" Display="Dynamic"
                                                    ValidationGroup="Validate_Other" class="form_error" ID="rfvEducationAmt" runat="server"
                                                    EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>House Rent Allowance Amount</label>
                                                <asp:TextBox runat="server" ID="txtHouseRentAmt" class="form-control" MaxLength="10" Text="0.00"></asp:TextBox>
                                                <cc1:FilteredTextBoxExtender ID="ftHouseRent" runat="server" FilterMode="ValidChars" FilterType="Custom,Numbers"
                                                    TargetControlID="txtHouseRentAmt" ValidChars="0123456789.">
                                                </cc1:FilteredTextBoxExtender>
                                                <asp:RequiredFieldValidator ControlToValidate="txtHouseRentAmt" Display="Dynamic"
                                                    ValidationGroup="Validate_Other" class="form_error" ID="rfvHouseRentAmt" runat="server"
                                                    EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>LTC Amount</label>
                                                <asp:TextBox runat="server" ID="txtLTCAmt" class="form-control" MaxLength="10" Text="0.00"></asp:TextBox>
                                                <cc1:FilteredTextBoxExtender ID="ftLTC" runat="server" FilterMode="ValidChars" FilterType="Custom,Numbers"
                                                    TargetControlID="txtLTCAmt" ValidChars="0123456789.">
                                                </cc1:FilteredTextBoxExtender>
                                                <asp:RequiredFieldValidator ControlToValidate="txtLTCAmt" Display="Dynamic"
                                                    ValidationGroup="Validate_Other" class="form_error" ID="rfvLTCAmt" runat="server"
                                                    EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>WW Canteen Amount / Day</label>
                                                <asp:TextBox runat="server" ID="txtWWCanteenAmt" class="form-control" MaxLength="10" Text="0.00"></asp:TextBox>
                                                <cc1:FilteredTextBoxExtender ID="ftWWCanteen" runat="server" FilterMode="ValidChars" FilterType="Custom,Numbers"
                                                    TargetControlID="txtWWCanteenAmt" ValidChars="0123456789.">
                                                </cc1:FilteredTextBoxExtender>
                                                <asp:RequiredFieldValidator ControlToValidate="txtWWCanteenAmt" Display="Dynamic"
                                                    ValidationGroup="Validate_Other" class="form_error" ID="rfvWWCanteenAmt" runat="server"
                                                    EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <br />
                                                <asp:Button runat="server" ID="btnSaveOther" Text="Save" class="btn btn-success"
                                                    ValidationGroup="Validate_Other" OnClick="btnSaveOther_Click" />
                                                <asp:Button runat="server" ID="btnCancelOther" Text="Cancel" class="btn btn-danger"
                                                    CausesValidation="false" OnClick="btnCancelOther_Click" />
                                            </div>
                                        </div>
                                    </div>

                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>
        </section>
    </div>

    <script type="text/javascript">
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
                    $('.select2').select2();
                    $('#example').dataTable();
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
