<%@ Page Title="Canteen Contractor Master" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="MstCanteenContractor.aspx.cs" Inherits="HR_Master_MstCanteenContractor" %>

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
    .chip { display: inline-block; padding: 3px 12px; border-radius: 12px; font-size: 12px; font-weight: 600; }
    .chip-ok { background: #e6f6ee; color: #0b8a4b; }
    .chip-no { background: #fdecea; color: #c0392b; }
    .chip-wait { background: #fff4e0; color: #b26a00; }
</style>
    <!-- begin #content -->
    <div id="content" class="content-wrapper">
        <section class="content">
            <ol class="breadcrumb pull-right">
                <li><a href="javascript:;">Master</a></li>
                <li class="active">Canteen Contractor</li>
            </ol>
            <h1 class="page-header">Canteen Contractor</h1>

            <div class="row">
                <div class="col-md-12">
                    <div class="panel panel-inverse">
                        <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                            <ContentTemplate>
                                <div class="panel-body">
                                    <asp:HiddenField ID="hfID" runat="server" />
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Name</label>
                                                <asp:TextBox runat="server" ID="txtName" class="form-control"></asp:TextBox>
                                                <asp:RequiredFieldValidator ControlToValidate="txtName" Display="Dynamic"
                                                    ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator1"
                                                    runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Contact No</label>
                                                <asp:TextBox runat="server" ID="txtContact" class="form-control" MaxLength="15"></asp:TextBox>
                                                <asp:RequiredFieldValidator ControlToValidate="txtContact" Display="Dynamic"
                                                    ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator2"
                                                    runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Address</label>
                                                <asp:TextBox runat="server" ID="txtAddress" class="form-control" TextMode="MultiLine" Rows="2"></asp:TextBox>
                                                <asp:RequiredFieldValidator ControlToValidate="txtAddress" Display="Dynamic"
                                                    ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator3"
                                                    runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                </asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <br />
                                                <asp:Button runat="server" ID="btnSave" Text="Save" class="btn btn-success"
                                                    ValidationGroup="Validate_Field" OnClick="btnSave_Click" />
                                                <asp:Button runat="server" ID="btnClear" Text="Clear" class="btn btn-danger"
                                                    OnClick="btnClear_Click" />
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
                                                                <th>ID</th>
                                                                <th>Name</th>
                                                                <th>Contact No</th>
                                                                <th>Address</th>
                                                                <th>Mode</th>
                                                            </tr>
                                                        </thead>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <tr>
                                                        <td><%# Eval("ID")%></td>
                                                        <td><%# Eval("Name")%></td>
                                                        <td><%# Eval("ContactNo")%></td>
                                                        <td><%# Eval("Address")%></td>
                                                        <td style="white-space: nowrap;">
                                                        <asp:LinkButton ID="btnEditEnquiry_Grid" runat="server" CssClass="act-btn act-edit" ToolTip="Edit"
                                                                        Text='<svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><path d="M12 20h9"/><path d="M16.5 3.5a2.121 2.121 0 0 1 3 3L7 19l-4 1 1-4L16.5 3.5z"/></svg>'
                                                                        OnCommand="GridEditEnquiryClick" CommandArgument='<%# Eval("ID")%>' CommandName="Edit" CausesValidation="false">
                                                        </asp:LinkButton>
                                                        <asp:LinkButton ID="btnDeleteEnquiry_Grid" runat="server" CssClass="act-btn act-delete" ToolTip="Delete"
                                                                        Text='<svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><polyline points="3 6 5 6 21 6"/><path d="M19 6l-1 14a2 2 0 0 1-2 2H8a2 2 0 0 1-2-2L5 6"/><path d="M10 11v6"/><path d="M14 11v6"/><path d="M9 6V4a1 1 0 0 1 1-1h4a1 1 0 0 1 1 1v2"/></svg>'
                                                                        OnCommand="GridDeleteEnquiryClick" CommandArgument='<%# Eval("ID")%>' CommandName="Delete" CausesValidation="false"
                                                                        OnClientClick="return confirm('Are you sure you want to delete this Canteen Contractor?');">
                                                        </asp:LinkButton>
                                                        </td>
                                                    </tr>
                                                </ItemTemplate>
                                                <FooterTemplate></table></FooterTemplate>
                                            </asp:Repeater>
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
    <!-- end #content -->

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
