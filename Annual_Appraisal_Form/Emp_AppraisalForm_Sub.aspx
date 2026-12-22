<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Emp_AppraisalForm_Sub.aspx.cs" Inherits="Emp_AppraisalForm_Sub" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="content-wrapper">
        <section class="content">
            <ol class="breadcrumb pull-right">
                <li><a href="javascript:;">Employee Appraisal</a></li>
                <li class="active">Employee Appraisal Form</li>
            </ol>
            <!-- begin page-header -->
            <h1 class="page-header">Appraisal Form</h1>
            <!-- end page-header -->

            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-body">
                            <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                <ContentTemplate>
                                    <div class="col-md-12">
                                        <div class="row">
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label class="LabelColor">Employee Code</label>
                                                    <asp:Label ID="lblEmpCode" runat="server" CssClass="form-control"></asp:Label>
                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label class="LabelColor">Employee Name</label>
                                                    <asp:Label ID="lblName" runat="server" CssClass="form-control"></asp:Label>
                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label class="LabelColor">Employee Dept.</label>
                                                    <asp:Label ID="lblEmpDept" runat="server" CssClass="form-control"></asp:Label>
                                                    <asp:HiddenField ID="Hfdoj" runat="server" />
                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label class="LabelColor">Employee Designation</label>
                                                    <asp:Label ID="lblEmpDesig" runat="server" CssClass="form-control"></asp:Label>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label class="LabelColor">Qualification</label>
                                                    <asp:Label ID="lblQualific" runat="server" CssClass="form-control"></asp:Label>
                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label class="LabelColor">Previous Experience</label>
                                                    <asp:Label ID="lblPreEXp" runat="server" CssClass="form-control"></asp:Label>
                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label class="LabelColor">Sub Section</label>
                                                    <asp:Label ID="lblSection" runat="server" CssClass="form-control"></asp:Label>
                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label class="LabelColor">Assessment Period</label>
                                                    <asp:TextBox ID="ltxtAssPeriod" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <!-- table start -->
                                            <div class="col-md-12">
                                                <div class="box box-primary">
                                                    <div class="box-header with-border">
                                                        <h3 class="box-title"><i class="fa fa-user-plus text-primary"></i><span>Item Details</span></h3>
                                                    </div>
                                                    <div class="row">
                                                        <div class="col-md-12">
                                                            <div class="col-md-3"></div>
                                                            <div class="col-md-9">
                                                                <asp:Label ID="lblRating" runat="server" Font-Bold="true"></asp:Label>
                                                            </div>
                                                        </div>
                                                        <div class="row">
                                                            <div class="col-md-12">
                                                                <div class="col-md-4">
                                                                    <div class="form-group">
                                                                        <label class="control-label">Key Result Areas</label>
                                                                        <asp:TextBox ID="txtkras" runat="server" Style="resize: none" TextMode="MultiLine" class="form-control"></asp:TextBox>
                                                                    </div>
                                                                </div>
                                                                <div class="col-md-2">
                                                                    <div class="form-group">
                                                                        <label class="control-label">Rating</label>
                                                                        <asp:TextBox ID="txtrating" runat="server" Style="resize: none" class="form-control"></asp:TextBox>
                                                                        <asp:RegularExpressionValidator ID="viewRegularExpressionValidator" runat="server" 
                                                                            ValidationExpression="[0-5]{0,1}" ControlToValidate="txtrating" ErrorMessage="Please Enter Valid numbers only*"></asp:RegularExpressionValidator>
                                                                    </div>
                                                                </div>
                                                                <div class="col-md-2">
                                                                    <div class="form-group">
                                                                        <br />
                                                                        <asp:Button ID="btnAdd" class="btn btn-primary" runat="server" Text="Add" OnClick="btnAdd_Click" />
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>

                                                    </div>
                                                    <div class="row">
                                                        <asp:Repeater ID="Repeater1" runat="server" EnableViewState="false">
                                                            <HeaderTemplate>
                                                                <table id="example" class="display table table-bordered table-hover table-response">
                                                                    <thead>
                                                                        <tr>
                                                                            <th>S.No</th>
                                                                            <th runat="server" style="text-align: center; font-display: block;">Key Result Areas</th>
                                                                            <th>Self Rating</th>
                                                                            <th runat="server" visible="false">Mode</th>
                                                                        </tr>
                                                                    </thead>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <tr>
                                                                    <td><%# Container.ItemIndex + 1 %></td>
                                                                    <td runat="server"><%# Eval("KRAs")%></td>
                                                                    <td>
                                                                        <%# Eval("Rating")%>
                                                                    </td>
                                                                    <%--<td>
                                                                    <asp:LinkButton ID="btnDeleteGrid" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Delete"
                                                                        Text="" OnCommand="btnDeleteGrid_Command" CommandArgument='<%# Eval("LeaveStatus")%>' CommandName='<%# Eval("Auto_ID")%>'
                                                                        CausesValidation="true" OnClientClick="return confirm('Are you sure you want to delete this Leave details?');">
                                                                                    </asp:LinkButton>
                                                                </td>--%>
                                                                </tr>
                                                            </ItemTemplate>
                                                            <FooterTemplate></table></FooterTemplate>
                                                        </asp:Repeater>
                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <div class="col-md-12">
                                                        <div class="col-md-8"></div>
                                                        <div class="col-md-3">
                                                            <div class="form-group">
                                                                <label class="control-label">Overall</label>
                                                                <asp:Label ID="lblOverall" CssClass="form-control" runat="server"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                            <!-- table End -->
                                        </div>
                                        <div class="form-group" runat="server" style="padding-top: 1%">
                                            <asp:Panel ID="pnlAssetSingleGrid" class="panel panel-success" runat="server"
                                                Height="200px" BorderStyle="None">
                                                <div class="col-md-12">
                                                    <div class="row">
                                                        <div class="box box-primary">
                                                            <div class="box-header with-border">
                                                                <h3 class="box-title"><i class="fa fa-user-plus text-primary"></i><span>Training Needs</span></h3>
                                                            </div>
                                                            <div class="row">
                                                                <div class="col-md-4" runat="server">
                                                                    <div class="form-group">
                                                                        <label for="exampleInputName">Functional/Technical Skills</label>
                                                                        <asp:TextBox ID="txtFunc" runat="server" Style="resize: none" TextMode="MultiLine" class="form-control"></asp:TextBox>

                                                                    </div>
                                                                </div>
                                                                <div class="col-md-4">
                                                                    <div class="form-group">
                                                                        <label class="control=label">Behavioral Skills</label>
                                                                        <asp:TextBox ID="txtBehave" runat="server" Style="resize: none" TextMode="MultiLine" class="form-control"></asp:TextBox>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <div class="row">
                                                                <div class="col-md-4" runat="server">
                                                                    <div class="form-group">
                                                                        <label for="exampleInputName">Hindering Factors</label>
                                                                        <asp:TextBox ID="txtHire" runat="server" Style="resize: none" TextMode="MultiLine" class="form-control"></asp:TextBox>

                                                                    </div>
                                                                </div>
                                                                <div class="col-md-4">
                                                                    <div class="form-group">
                                                                        <label class="control=label">Facilitating Factors</label>
                                                                        <asp:TextBox ID="txtFit" runat="server" Style="resize: none" TextMode="MultiLine" class="form-control"></asp:TextBox>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </asp:Panel>
                                        </div>
                                        <div>
                                            <div class="form-group">
                                                <asp:Button ID="btnSave" class="btn btn-primary" runat="server" Text="Save"
                                                    ValidationGroup="Validate_Field" OnClick="btnSave_Click" />

                                                <asp:Button ID="btnCancel" class="btn btn-primary" runat="server" Text="Cancel" OnClick="btnCancel_Click" />
                                                <asp:Button ID="btnBack" class="btn btn-default" runat="server" Text="Back To List" OnClick="btnBack_Click" />
                                            </div>
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </div>
    <script type="text/javascript">
        //On UpdatePanel Refresh
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        if (prm != null) {
            prm.add_endRequest(function (sender, e) {
                if (sender._postBackSettings.panelsToUpdate != null) {
                    $('#example').dataTable();
                    $('#example2').dataTable();
                    $('#example3').dataTable();
                    $('#example4').dataTable();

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

