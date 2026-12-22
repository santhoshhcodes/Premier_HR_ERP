<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="DepartmentAllot_Main.aspx.cs" Inherits="DepartmentAllot_Main" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript">
        function SaveMsgAlert(msg) {
            alert(msg);
        }
</script>
    <!-- Content Wrapper. Contains page content -->
    <div class="content-wrapper">
        <!-- Main content -->
        <asp:UpdatePanel ID="upNewUser" runat="server">
            <ContentTemplate>
                <section class="content">
                    <div class="row">
                        <div class="col-md-1">
                            <asp:Button ID="btnAddNew" runat="server" CssClass="btn btn-primary" Text="Add New" OnClick="btnAddNew_Click" />
                            <br />
                            <br />
                        </div>
                        <!-- /.col -->
                    </div>
                    <!--/.row-->
                    <div class="row">
                        <div class="col-md-12">
                            <div class="box box-primary">
                                <div class="box-header with-border">
                                    <h3 class="box-title"><i class="fa fa-user-plus text-primary"></i><span>Department Allocation</span></h3>
                                    <div class="box-tools pull-right">
                                        <div class="has-feedback">
                                            <input type="text" id="mainSearch" class="form-control input-sm" placeholder="Search...">
                                            <span class="glyphicon glyphicon-search form-control-feedback"></span>
                                        </div>
                                    </div>
                                    <!-- /.box-tools -->
                                </div>
                                <!-- /.box-header -->
                                <div class="box-body no-padding">
                                    <div class="table-responsive mailbox-messages">
                                        <asp:Repeater ID="Repeater1" runat="server">
                                            <HeaderTemplate>
                                                <table id="example" class="table table-responsive table-bordered table-hover">
                                                    <thead>
                                                        <tr>
                                                            <th>Allocation ID</th>
                                                            <th>Allocation Date</th>
                                                            <th>Shift</th>
                                                            <th>Mode</th>
                                                        </tr>
                                                    </thead>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <tbody>
                                                    <tr>
                                                        <td><%# Eval("DeptAllotID")%></td>
                                                        <td><%# Eval("TransDate")%></td>
                                                        <td><%# Eval("Shift")%></td>
                                                        <td>
                                                            <asp:LinkButton ID="btnEditIssueEntry_Grid" class="btn btn-primary btn-sm fa fa-pencil" runat="server" ToolTip="Edit"
                                                                Text="" CommandArgument='<%# Eval("DeptAllotID")%>' OnCommand="btnEdit_Click">
                                                    </asp:LinkButton>
                                                            <asp:LinkButton ID="btnDeleteEntry_Grid" class="btn btn-danger btn-sm fa fa-trash" runat="server" ToolTip="Delete"
                                                                Text="" OnCommand="btnEntryDelete_Click" CommandArgument='<%# Eval("DeptAllotID")%>' OnClientClick="retun Confirm('Are you sure want to Delete this Item ?')">
                                                    </asp:LinkButton>
                                                        </td>
                                                    </tr>
                                                </tbody>
                                            </ItemTemplate>
                                            <FooterTemplate></table></FooterTemplate>
                                        </asp:Repeater>
                                        <!-- /.table -->
                                        <!-- /.table -->
                                        <!-- /.table -->
                                    </div>
                                    <!-- /.mail-box-messages -->
                                </div>
                                <!-- /.box-body -->
                            </div>
                        </div>
                        <!-- /.col -->
                    </div>
                    <!-- /.row -->
                </section>
                <!-- /.content -->
                <!-- Creates the bootstrap modal where the image will appear -->
            </ContentTemplate>
        </asp:UpdatePanel>


        <script type="text/javascript">
            //Image Click PopUp
            function ImgShow(src) {
                $('#imagepreview').attr('src', src.src); // here asign the image to the modal when the user click the enlarge link
                //var Val = src.getAttribute('data-url').trim();
                //var SpltVal = Val.split("/");
                //$('#myModalLabel').html(SpltVal[5].split(".")[0]);
                //$('#myModalLabel').attr('style', 'font-weight:bold');
                $('#imagemodal').modal('show'); // imagemodal is the id attribute assigned to the bootstrap modal, then i use the show function
            }
        </script>
    </div>
</asp:Content>

