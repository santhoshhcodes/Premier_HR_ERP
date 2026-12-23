<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Deduction_GL_Mapping.aspx.cs" Inherits="HR_Master_Deduction_GL_Mapping" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <!-- begin #content -->
<div id="content" class="content-wrapper">
<script type="text/javascript">
    function SaveMsgAlert(msg) 
    {
        alert(msg);
    }
</script>
    <section class="content">
    <ol class="breadcrumb pull-right">
	    <li class="active">Deduction GL Mapping</li>
	</ol>
	<h1 class="page-header">Deduction GL Mapping</h1>
	<div class="row">
        <div class="col-md-12">
		    <div class="panel panel-inverse">
                
                <div class="panel-body">
                    <asp:UpdatePanel ID="Basic" runat="server">
                    <ContentTemplate>
                    <div class="form-group">
                        <h5>Staff And Worker Deduction GL Mapping Details</h5>
                        <div class="row">                            
                            <div class="col-md-2">
								<div class="form-group">
								    <label>Grade</label>
								    <asp:DropDownList runat="server" ID="ddlEmployeeType" AutoPostBack="true"
                                        class="form-control select2" style="width:100%;" 
                                        onselectedindexchanged="ddlEmployeeType_SelectedIndexChanged">
							 	    </asp:DropDownList>
								</div>
                            </div>
							<div class="col-md-2">
								<div class="form-group">
								    <label>Deduction</label>
								    <asp:DropDownList runat="server" ID="txtDeduction_List" class="form-control select2" style="width:100%;">
							 	    </asp:DropDownList>
								</div>
                            </div>
							<div class="col-md-2">
								<div class="form-group">
								    <label>GL Code</label>
								    <asp:TextBox runat="server" ID="txtGL_Code" class="form-control" style="width:100%;"></asp:TextBox>
								</div>
                            </div>
							<div class="col-md-2">
								<div class="form-group">
								    <label>GL Description</label>
								    <asp:TextBox runat="server" ID="txtGl_Description" class="form-control" style="width:100%;"></asp:TextBox>
								</div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-5"></div>
                            <div class="col-md-4">
								<div class="form-group">
									<br />
									<asp:Button runat="server" id="btnSave" Text="Save" class="btn btn-success" 
                                        onclick="btnSave_Click" />
									<asp:Button runat="server" id="btnClear" Text="Clear" class="btn btn-danger" 
                                        onclick="btnClear_Click" Visible="false"/>
						    	</div>
                            </div>
                            <div class="col-md-3"></div>
                        </div>

                        <div class="col-md-12">
                                        <div class="row">
                                            <asp:Repeater ID="Repeater1" runat="server" EnableViewState="false">
                                                <HeaderTemplate>
                                                    <table id="example" class="display table">
                                                        <thead>
                                                            <tr>
                                                                <th>Grade</th>
                                                                <th>Deduction</th>
                                                                <th>GL Code</th>
                                                                <th>GL Description</th>
                                                                <th>Mode</th>
                                                            </tr>
                                                        </thead>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <tr>
                                                        <td><%# Eval("Grade")%></td>
                                                        <td><%# Eval("Deduction_Name")%></td>
                                                        <td><%# Eval("GL_Code")%></td>
                                                        <td><%# Eval("GL_Desc")%></td>
                                                        <td>
                                                            <asp:LinkButton ID="btnEditEnquiry_Grid" class="btn btn-success btn-sm fa fa-pencil" runat="server" ToolTip="Edit"
                                                                Text="" OnCommand="GridEditEnquiryClick" CommandArgument='<%# Eval("Deduction_Name")%>' CommandName='<%# Eval("Grade")%>'>
                                                            </asp:LinkButton>
                                                            <asp:LinkButton ID="btnDeleteEnquiry_Grid" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Delete"
                                                                Text="" OnCommand="GridDeleteEnquiryClick" CommandArgument='<%# Eval("Deduction_Name")%>' CommandName='<%# Eval("Grade")%>'
                                                                CausesValidation="true" OnClientClick="return confirm('Are you sure you want to delete this Qualification details?');">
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
                    </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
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

</asp:Content>

