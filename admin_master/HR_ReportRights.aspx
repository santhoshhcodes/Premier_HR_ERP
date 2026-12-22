<%@ Page Title="HR Attendance Report Rights" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="HR_ReportRights.aspx.cs" Inherits="admin_master_HR_ReportRights" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<script type="text/javascript">
    //On UpdatePanel Refresh
    var prm = Sys.WebForms.PageRequestManager.getInstance();
    if (prm != null) {
        prm.add_endRequest(function(sender, e) {
            if (sender._postBackSettings.panelsToUpdate != null) {
                $('.select2').select2();
                $('#example').dataTable();
            }
        });
    };
</script>

<script type="text/javascript">
    function SaveMsgAlert(msg) 
    {
        alert(msg);
    }
</script>

<!-- begin #content -->
		<div id="content" class="content-wrapper">
		<section class="content">
			<!-- begin breadcrumb -->
			<ol class="breadcrumb pull-right">
				<li><a href="javascript:;">Master</a></li>
				<li class="active">Report Rights</li>
			</ol>
			<!-- end breadcrumb -->
			<!-- begin page-header -->
			<h1 class="page-header">HR Attendance Report Rights</h1>
			<!-- end page-header -->
			
			<!-- begin row -->
			<div class="row">
                <!-- begin col-12 -->
			    <div class="col-md-12">
			        <!-- begin panel -->
                    <div class="panel panel-inverse">
                        
                        <div class="panel-body">
                        <asp:UpdatePanel>
                            <ContentTemplate>
                        <!-- begin row -->
                          <div class="row">
                           <!-- begin col-4 -->
                              <div class="form-group col-md-3">
						        <label for="exampleInputName">User Name</label>
						        <asp:DropDownList ID="txtUserName" runat="server" class="form-control select2" style="Width:100%"
						          AutoPostBack="true" OnSelectedIndexChanged="txtUserName_SelectedIndexChanged">
                                 </asp:DropDownList>
					          </div>
                              <!-- end col-4 -->
                              <!-- begin col-4 -->
                              <div class="form-group col-md-4">
						                <label for="exampleInputName">Report Type</label>
						                <asp:DropDownList ID="txtReportType" runat="server" class="form-control select2" style="Width:100%" AutoPostBack="true" 
						                OnSelectedIndexChanged="txtReportType_SelectedIndexChanged">
                                        </asp:DropDownList>
					                </div>
                              <!-- end col-4 -->
                              
                            
                              <div class="form-group col-md-1">
					            <br />
					            <asp:Button ID="btnView" Width="50" Height="30" class="btn-success"  runat="server" Text="View" ValidationGroup="Item_Validate_Field"  OnClick="btnView_Click"/>
					        </div>
                              </div>
                        <!-- end row -->
                        <div class="col-md-12">
				                <div class="row">
				                    <div class="form-group col-md-3">
				                    <asp:CheckBox id="chkAll" runat="server" Text="Select / UnSelect" Visible="true" 
                                            oncheckedchanged="chkAll_CheckedChanged" AutoPostBack="true"/>
				                    </div>
				                </div>
				            </div>
                    <div class="col-md-12">
				        <div class="row">
				            <asp:Panel ID="GVPanel" runat="server" ScrollBars="None" Visible="true">
				                <asp:GridView id="GVModule" runat="server" AutoGenerateColumns="false" 
				                ClientIDMode="Static" class="gvv display table">
				                    <Columns>
				                        <asp:TemplateField  HeaderText="Report Name" Visible="false">
				                            <ItemTemplate>
				                                <asp:Label id="ReportID" runat="server" Text='<%# Eval("ReportID") %>'/>
				                            </ItemTemplate>
				                        </asp:TemplateField>
				                        <asp:BoundField DataField="ReportName" HeaderText="Report Name" />
				                        <asp:TemplateField  HeaderText="Add">
				                            <ItemTemplate>
				                                <asp:CheckBox id="chkSelect" runat="server"/>
				                            </ItemTemplate>
				                        </asp:TemplateField>
				                      
				                    </Columns>
				                </asp:GridView>
				            </asp:Panel>
					    </div>
					</div>
                    <!-- Button start -->
                    <div class="col-md-12">
                        <div class="row">
                            <div class="txtcenter">
                                <asp:Button ID="btnSave" class="btn btn-success"  runat="server" Text="Save" ValidationGroup="Validate_Field" OnClick="btnSave_Click"/>
                                <%--<asp:Button ID="Button1" class="btn btn-primary" data-toggle="modal" data-target=".bs-example-modal-lg" runat="server" Text="View" />--%>
                                <asp:Button ID="btnCancel" class="btn btn-danger" runat="server" Text="Cancel" OnClick="btnCancel_Click"/>
                            </div>
                        </div>
                    </div>                    
                    <!-- Button end -->       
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


</asp:Content>

