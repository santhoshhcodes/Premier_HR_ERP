<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="MstFixed_Strength.aspx.cs" Inherits="HR_Master_MstFixed_Strength" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <script src="assets/js/master_list_jquery.min.js"></script>
<script src="assets/js/master_list_jquery-ui.min.js"></script>
<link href="assets/css/master_list_jquery-ui.css" rel="stylesheet" type="text/css"/>
<%--<script src="assets/js/form-wizards.demo.min.js"></script>--%>
 <script type="text/javascript">
     $(document).ready(function() {
         $('#example').dataTable();
      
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
        prm.add_endRequest(function(sender, e) {
            if (sender._postBackSettings.panelsToUpdate != null) {
                $('.select2').select2();
                $('#example').dataTable();
                $('.datepicker').datepicker({
                    format: "dd/mm/yyyy",
                    autoclose: true
                });
            }
        });
    };
</script>
<%--<asp:UpdatePanel ID="UpdatePanel5" runat="server">
 <ContentTemplate>--%>
 
<!-- begin #content -->
<div id="content" class="content-wrapper">
    <section class="content">
			<!-- begin breadcrumb -->
	    <ol class="breadcrumb pull-right">
			<li><a href="javascript:;">HR Master</a></li>
			<li class="active">Unit Fixed Strength</li>
		</ol>
			<!-- end breadcrumb -->
			<!-- begin page-header -->
		<h1 class="page-header">Unit Fixed Strength</h1>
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
                                <div class="row">
                                    <div class="col-md-6">
                                        <h2>Staff Fixed Strength</h2>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-2">
								        <div class="form-group">
								            <label>Staff Strength</label>
								            <asp:TextBox runat="server" ID="txtStaff_Strength" class="form-control"></asp:TextBox>								       
								        </div>
                                    </div>
                                    <div class="col-md-4">
								        <div class="form-group">
									        <br />
									        <asp:Button runat="server" id="BtnStaff_Save" Text="Save" class="btn btn-success" 
                                                ValidationGroup="ValidateDept_Field" onclick="BtnStaff_Save_Click"/>									        
								        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-6">
                                        <h2>Worker Department Wise Fixed Strength</h2>
                                    </div>
                                </div>
                        <!-- begin row -->
                          <div class="row">
                           <!-- begin col-4 -->
                              <div class="col-md-3">
								<div class="form-group">
								  <label>Department Name</label>
                                    
								  <asp:DropDownList runat="server" ID="txtDeptName" class="form-control select2" 
                                        style="width:100%;">
								  </asp:DropDownList>								  
								</div>
                               </div>
                              <!-- end col-4 -->
                               <!-- begin col-4 -->
                              <div class="col-md-2">
								        <div class="form-group">
								            <label>Dept.Strength</label>
								            <asp:TextBox runat="server" ID="txtDept_Strength" class="form-control"></asp:TextBox>								       
								        </div>
                                    </div>
                              <!-- end col-4 -->
                              <!-- begin col-4 -->
                              
                              
                              <!-- end col-4 -->
                              
                            
                              </div>
                   
                       
                         <div class="row">
                         <div class="col-md-4"></div>
                           <!-- begin col-4 -->
                                <div class="col-md-4">
								 <div class="form-group">
									<br />
									<asp:Button runat="server" id="btnSave" Text="Save" class="btn btn-success" 
                                         ValidationGroup="ValidateDept_Field" onclick="btnSave_Click"/>
								
								 </div>
                               </div>
                              <!-- end col-4 -->
                              <div class="col-md-4"></div>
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
                                                <th>Department Name</th>
                                                <th>Dept.Strength</th>                                                
                                                <th>Mode</th>
                                            </tr>
                                        </thead>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <tr>
                                        <td><%# Container.ItemIndex + 1 %></td>
                                        <td><%# Eval("DeptName")%></td>
                                        <td><%# Eval("Worker_Dept_Strength")%></td>
                                        <%--<td><%# Eval("NFH_Type")%></td>--%>
                                        <td>
                                                    <asp:LinkButton ID="btnEditEnquiry_Grid" class="btn btn-success btn-sm fa fa-pencil"  runat="server" ToolTip="Edit" 
                                                        Text="" OnCommand="GridEditEnquiryClick" CommandArgument="Edit" CommandName='<%# Eval("Dept_ID")%>'></asp:LinkButton>
                                                    <asp:LinkButton ID="btnDeleteEnquiry_Grid" class="btn btn-danger btn-sm fa fa-trash-o"  runat="server" ToolTip="Delete" 
                                                        Text="" OnCommand="GridDeleteEnquiryClick" CommandArgument="Delete" CommandName='<%# Eval("Dept_ID")%>' 
                                                        CausesValidation="true" OnClientClick="return confirm('Are you sure you want to delete this Department Strength details?');">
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
                    </div>
                    <!-- end panel -->
                </div>
                <!-- end col-12 -->
            </div>
            <!-- end row -->
            </section>
        </div>
<!-- end #content -->
<%--</ContentTemplate>
</asp:UpdatePanel>--%>

</asp:Content>

