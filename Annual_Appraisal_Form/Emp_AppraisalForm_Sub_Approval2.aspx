<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Emp_AppraisalForm_Sub_Approval2.aspx.cs" Inherits="Annual_Appraisal_Form_Emp_AppraisalForm_Sub_Approval2" %>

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
            <h1 class="page-header">Annual Appraisal Second Approval</h1>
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
                                                    </div>
                                                    <div class="row">
                                                        <asp:Repeater ID="Repeater1" runat="server" EnableViewState="false" OnItemDataBound="Repeater1_OnItemDataBound">
                                                            <HeaderTemplate>
                                                                <table id="example" class="display table table-bordered table-hover table-response">
                                                                    <thead>
                                                                        <tr>
                                                                            <th>S.No</th>
                                                                            <th runat="server" style="text-align: center; font-display: block;">Key Result Areas</th>
                                                                            <th id="thSelf" runat="server">Self Rating</th>
                                                                            <th id="thsup" runat="server">Supervisor Rating</th>
                                                                            <th>Rating</th>
                                                                            <th runat="server" visible="false">Mode</th>
                                                                        </tr>
                                                                    </thead>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <tr>
                                                                    <td><%# Container.ItemIndex + 1 %></td>
                                                                    <td runat="server" visible="false"><%# Eval("Trans_Id")%></td>
                                                                    <td runat="server"><%# Eval("KRAs")%></td>
                                                                    <td id="tdself" runat="server"><%# Eval("Self_Rating")%></td>
                                                                    <td id="tdSup" runat="server"><%# Eval("Sup_Rating")%></td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtRating" runat="server" CssClass="form-control text-center" Width="70px" Text='<%# Eval("HOD_Rating")%>' AutoPostBack="true" OnTextChanged="Txtrating_OnTextChanged"></asp:TextBox>
                                                                        <asp:RegularExpressionValidator ID="viewRegularExpressionValidator" runat="server"
                                                                            ValidationExpression="[0-5]{0,1}" SetFocusOnError="True" ControlToValidate="txtRating" ValidationGroup="Validate_Field" ErrorMessage="Please Enter Valid numbers only*"></asp:RegularExpressionValidator>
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
                                                        <div class="col-md-3"></div>
                                                        <div class="col-md-3">
                                                            <div class="form-group" id="lblEmp" runat="server" visible="false">
                                                                <label class="control-label">Emp Overall</label>
                                                                <asp:Label ID="lblOverall" CssClass="form-control" runat="server"></asp:Label>
                                                            </div>
                                                        </div>
                                                        <div class="col-md-3">
                                                            <div class="form-group">
                                                                <label class="control-label">Supervisor Overall</label>
                                                                <asp:Label ID="lblsupoverall" CssClass="form-control" runat="server"></asp:Label>
                                                            </div>
                                                        </div>
                                                        <div class="col-md-3">
                                                            <div class="form-group">
                                                                <label class="control-label">HOD Overall</label>
                                                                <asp:Label ID="lblHODOverall" CssClass="form-control" runat="server"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                            <!-- table End -->
                                        </div>
                                        <div class="form-group" runat="server" style="padding-top: 1%">
                                            <asp:Panel ID="pnlAssetSingleGrid" class="panel panel-success" runat="server"
                                                Height="00px" BorderStyle="None">
                                                <div class="col-md-12">
                                                    <div class="row">
                                                        <div class="box box-primary">
                                                            <div class="box-header with-border">
                                                                <h3 class="box-title"><i class="fa fa-user-plus text-primary"></i><span>Training Needs</span></h3>
                                                            </div>
                                                            <div class="row" id="divTraining" runat="server" visible="false">
                                                                <asp:Repeater ID="Repeater2" runat="server" EnableViewState="false">
                                                                    <HeaderTemplate>
                                                                        <table id="example" class="display table table-bordered table-hover table-response">
                                                                            <thead>
                                                                                <tr>
                                                                                    <th>S.No</th>
                                                                                    <th>Nature of Skills</th>
                                                                                    <th>Training Needs Identified by Individual</th>
                                                                                    <th>Training Needs Recommended by Appraiser</th>
                                                                                    <th>Reason for Training Needs (To be filled in by appraiser)</th>
                                                                                </tr>
                                                                            </thead>
                                                                    </HeaderTemplate>
                                                                    <ItemTemplate>
                                                                        <tr>
                                                                            <td><%# Container.ItemIndex + 1 %></td>
                                                                            <td runat="server"><%# Eval("NatureSkills")%></td>
                                                                            <td runat="server"><%# Eval("TrainingNeeds")%></td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtRecommand" runat="server" Text='<%# Eval("TrainRecommd")%>' Height="100%" Width="100%" Style="resize: none" TextMode="MultiLine" class="form-control"></asp:TextBox>

                                                                            </td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtreason" runat="server" Text='<%# Eval("TrainReason")%>' Height="100%" Width="100%" Style="resize: none" TextMode="MultiLine" class="form-control"></asp:TextBox>

                                                                            </td>
                                                                        </tr>
                                                                    </ItemTemplate>
                                                                    <FooterTemplate></table></FooterTemplate>
                                                                </asp:Repeater>
                                                            </div>
                                                            <div class="row" id="divHire" runat="server" visible="false">
                                                                <div class="col-md-4" runat="server">
                                                                    <div class="form-group">
                                                                        <label for="exampleInputName">Hindering Factors</label>
                                                                        <asp:TextBox ID="txtHire" Enabled="false" runat="server" Style="resize: none" TextMode="MultiLine" class="form-control"></asp:TextBox>

                                                                    </div>
                                                                </div>
                                                                <div class="col-md-4">
                                                                    <div class="form-group">
                                                                        <label class="control=label">Facilitating Factors</label>
                                                                        <asp:TextBox ID="txtFit" Enabled="false" runat="server" Style="resize: none" TextMode="MultiLine" class="form-control"></asp:TextBox>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <div class="row">
                                                                <div class="col-md-4">
                                                                    <div class="form-group">
                                                                        <label class="control-label">Recommendation</label>
                                                                        <asp:TextBox ID="txtRec" runat="server" Style="resize: none" TextMode="MultiLine" class="form-control"></asp:TextBox>
                                                                    </div>
                                                                </div>
                                                                <div class="col-md-4">
                                                                    <div class="form-group">
                                                                        <asp:Label ID="lblStngh" runat="server" class="control-label" Font-Bold="true" Text="">Strengths</asp:Label>
                                                                        <asp:TextBox ID="txtstrength" runat="server" Style="resize: none" TextMode="MultiLine" class="form-control"></asp:TextBox>
                                                                    </div>
                                                                </div>
                                                                <div class="col-md-4">
                                                                    <div class="form-group">
                                                                        <asp:Label ID="lblimprove" runat="server" Font-Bold="true" class="control-label">Area of Improvement</asp:Label>
                                                                        <asp:TextBox ID="txtImprove" runat="server" Style="resize: none" TextMode="MultiLine" class="form-control"></asp:TextBox>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <div class="row">
                                                                <div class="col-md-4" id="divremaks" runat="server" visible="false">
                                                                    <div class="form-group">
                                                                        <label class="control-label">Remarks</label>
                                                                        <asp:TextBox ID="txtRemarks" runat="server" Style="resize: none" TextMode="MultiLine" class="form-control"></asp:TextBox>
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
                                                <asp:Button ID="btnApproval" class="btn btn-default" runat="server" Text="Approve" OnClick="btnApproval_Click" />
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

