<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Employee_Asset.aspx.cs" Inherits="Default2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


<script src="assets/js/master_list_jquery.min.js"></script>
<script src="assets/js/master_list_jquery-ui.min.js"></script>
<link href="assets/css/master_list_jquery-ui.css" rel="stylesheet" type="text/css"/>
<%--<script src="assets/js/form-wizards.demo.min.js"></script>--%>
 <script type="text/javascript">
     $(document).ready(function () {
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
        prm.add_endRequest(function (sender, e) {
            if (sender._postBackSettings.panelsToUpdate != null) {
                $('.select2').select2();
                $('#example').dataTable();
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
				<li><a href="javascript:;">Employee_Asset</a></li>
				<li class="active">Employee_Asset</li>
			</ol>
			<!-- end breadcrumb -->
			<!-- begin page-header -->
			<h1 class="page-header">Employee_Asset</h1>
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
                              <div class="col-md-3" runat="server" visible="false"  >
								<div class="form-group">
								  <label>Year</label>
								  <asp:DropDownList runat="server" ID="ddlYear" class="form-control select2" 
                                        style="width:100%;" AutoPostBack="true">
								  </asp:DropDownList>
								  <asp:HiddenField ID="txtID" runat="server" />
								  <asp:RequiredFieldValidator ControlToValidate="ddlYear" Display="Dynamic" InitialValue="-Select-" ValidationGroup="ValidateDept_Field" class="form_error" ID="RequiredFieldValidator2" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                  </asp:RequiredFieldValidator>
								</div>
                               </div>
                              <!-- end col-4 -->
                               <!-- begin col-4 -->
                              <div class="col-md-2">
								<div class="form-group">
								  <label>EmpNo</label>
								  <asp:DropDownList runat="server" ID="ddlempno" class="form-control select2"></asp:DropDownList>
								  <asp:RequiredFieldValidator ControlToValidate="ddlempno" Display="Dynamic" InitialValue="-Select-" ValidationGroup="ValidateDept_Field" class="form_error" ID="RequiredFieldValidator20" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                  </asp:RequiredFieldValidator>
								</div>
                               </div>
                              <!-- end col-4 -->
                              <!-- begin col-4 -->
                              <div class="col-md-2">
								<div class="form-group">
								  <label>Assets </label>
								  <asp:TextBox runat="server" ID="txtassets" class="form-control"></asp:TextBox>
								  <asp:RequiredFieldValidator ControlToValidate="txtassets" Display="Dynamic"  ValidationGroup="ValidateDept_Field" class="form_error" ID="RequiredFieldValidator1" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                  </asp:RequiredFieldValidator>
								</div>
                               </div>

                              <div class="col-md-3" runat="server" visible="false">
								<div class="form-group">
								  <label>Month</label>
								  <asp:DropDownList runat="server" ID="ddlMonth" class="form-control select2" 
                                        style="width:100%;" AutoPostBack="true" >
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

                              <div class="col-md-2" runat="server" visible="true">
                                                    <div class="form-group">
                                                        <label>Issue_Date</label>
                                                        <asp:TextBox runat="server" ID="txtissue_date" class="form-control datepicker">
                                                        </asp:TextBox>
                                                    </div>
                                                </div>
                              <div class="col-md-2" runat="server" visible="true">
                                                    <div class="form-group">
                                                        <label>Return_Date</label>
                                                        <asp:TextBox runat="server" ID="txtreturn_date" class="form-control datepicker">
                                                        </asp:TextBox>
                                                    </div>
                                                </div>
                              <!-- end col-4 -->
                              <div class="col-md-4" runat="server" visible="false">
                                                <div class="form-group">
                                                    <br />
                                                    <asp:FileUpload ID="FileUpload" runat="server" />
                                                </div>
                                            </div>
                            
                              </div>
                        <!-- end row -->
                         
                       
                         <div class="row">
                         <div class="col-md-4"></div>
                           <!-- begin col-4 -->
                                <div class="col-md-4">
								 <div class="form-group">
									<br />
									<asp:Button runat="server" id="btnSave" Text="Save" class="btn btn-success" 
                                         ValidationGroup="ValidateDept_Field" OnClick="btnSave_Click" />
									<asp:Button runat="server" id="btnClear" Text="Clear" class="btn btn-danger" OnClick="btnClear_Click" />
                                     <asp:Button runat="server" ID="btnUpload" Text="Upload" class="btn btn-success"  Visible="false"/>
                                     <asp:Button runat="server" id="btnDownload" Text="Upload Format Download" class="btn btn-warning" Visible="false" /> 
                                                                           
								 </div>
                               </div>
                              <!-- end col-4 -->
                              <div class="col-md-4"></div>
                         </div>
                        <!-- end row -->
                        
                         <!-- table start -->
					<div class="col-md-12">
					    <div class="row">
					        <asp:Repeater ID="Repeater1" runat="server" >
			                    <HeaderTemplate>
                                    <table id="example" class="display table">
                                        <thead>
                                            <tr>
                                              <%--  <th>S.No</th>--%>
                                               <%-- <th>Year</th>--%>
                                                <th>EmpNo</th>
                                                <th>Asstes</th>
                                                <th>Issue_Date</th>
                                                <th>Return_Date</th>
                                                <th>Mode</th>
                                            </tr>
                                        </thead>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <tr>
                                       <%-- <td><%# Container.ItemIndex + 1 %></td>--%>
                                        <td><%# Eval("EmpNo")%></td>
                                        <td><%# Eval("Assets")%></td>
                                        <td><%# Eval("Issue_Date")%></td>
                                        <td><%# Eval("Return_Date")%></td>
                                       
                                   
                                        <td>
                                                    <asp:LinkButton ID="btnEditEnquiry_Grid" class="btn btn-success btn-sm fa fa-pencil"  runat="server" ToolTip="Edit" 
                                                        Text="" OnCommand="GridEditEnquiryClick"  CommandArgument='<%# Eval("EmpNo")%>' CommandName='<%# Eval("EmpNo")%>'></asp:LinkButton>
                                                    <asp:LinkButton ID="btnDeleteEnquiry_Grid" class="btn btn-danger btn-sm fa fa-trash-o"  runat="server" ToolTip="Delete"  EnableViewState="false"
                                                        Text="" Visible="false" CommandArgument='<%# Eval("Trans_ID")%>' CommandName='<%# Eval("EmpNo")%>' 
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
                                                        <HeaderTemplate>EL Opening Days</HeaderTemplate>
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
<%--</ContentTemplate>
</asp:UpdatePanel>--%>

</asp:Content>

