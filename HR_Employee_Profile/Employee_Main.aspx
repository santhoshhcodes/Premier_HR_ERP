<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Employee_Main.aspx.cs" Inherits="HR_Employee_Profile_Employee_Main" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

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
    <!-- begin #content -->
    <div id="content" class="content-wrapper">
        <section class="content">
            <!-- begin breadcrumb -->
            <ol class="breadcrumb pull-right">
                <li><a href="javascript:;">Master</a></li>
                <li><a href="javascript:;">EmployeeProfile</a></li>
                <li class="active">EmployeeProfile</li>
            </ol>
            <!-- end breadcrumb -->
            <!-- begin page-header -->
            <h1 class="page-header">Employee Details</h1>
            <!-- end page-header -->

            <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                <ContentTemplate>
                    <!-- begin row -->
                    <div class="row">
                        <!-- begin col-12 -->
                        <div class="col-md-12">
                            <div>
                                <!-- begin panel -->
                                <div class="panel panel-inverse">
                                    <div class="panel-body">
                                        <div class="row" runat="server">
                                            <div class="col-md-1" style="padding-top: 1.9%">
                                                <asp:LinkButton ID="lbtnAdd" runat="server" class="btn btn-success"
                                                    OnClick="lbtnAdd_Click">Add New</asp:LinkButton>
                                            </div>

                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label for="exampleInputName">Aadhar No</label>
                                                    <asp:TextBox ID="txtAdharNo" runat="server" class="form-control" MaxLength="12"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-md-1" style="padding-top: 1.9%">
                                                <div class="form-group">
                                                    <asp:Button runat="server" ID="btnSearch" Text="Search" class="btn btn-primary"
                                                        OnClick="btnSearch_Click" />
                                                </div>
                                            </div>

                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label for="exampleInputName">Employee No</label>
                                                    <asp:TextBox ID="txtTokenNo" runat="server" class="form-control" Enabled="false"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label for="exampleInputName">Location</label>
                                                    <asp:TextBox ID="txtLocation" runat="server" class="form-control" Enabled="false"></asp:TextBox>
                                                </div>
                                            </div>


                                            <div class="col-md-3">
                                                <label for="exampleInputName">Employee ActiveMode</label>
                                                <asp:RadioButtonList ID="rbtnIsActive" runat="server" AutoPostBack="true"
                                                    RepeatDirection="Horizontal" class="form-control"
                                                    OnSelectedIndexChanged="rbtnIsActive_SelectedIndexChanged">
                                                    <asp:ListItem Text="Yes" Value="1" Selected="True" style="padding-right: 15px"></asp:ListItem>
                                                    <asp:ListItem Text="No" Value="2" style="padding-right: 15px"></asp:ListItem>
                                                    <asp:ListItem Text="Pending" Value="3" style="padding-right: 15px"></asp:ListItem>
                                                    <asp:ListItem Text="Cancel" Value="4"></asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label for="exampleInputName">Choose File Name</label>
                                                    <asp:FileUpload runat="server" ID="fuEmpUpload" class="form-control" />
                                                </div>
                                            </div>
                                            <div class="col-md-4" runat="server" style="padding-top:1.8%">
                                                <div class="form-group">
                                                    <asp:Button ID="btnUpload" runat="server" class="btn btn-success" Text="Upload" OnClick="btnUpload_Click" />
                                                    <asp:Button ID="btnDownload" runat="server" class="btn btn-primary" Text="Download" OnClick="btnDownload_Click" />
                                                </div>
                                            </div>
                                        </div>
                                        <div class="box-body no-padding">
                                            <div class="table-responsive mailbox-messages">
                                                <div class="col-md-12">
                                                    <div class="row">
                                                        <div class="form-group">
                                                            <asp:Repeater ID="Repeater1" runat="server" EnableViewState="false">
                                                                <HeaderTemplate>
                                                                    <table id="example" class="table table-responsive table-bordered table-hover">
                                                                        <thead>
                                                                            <tr>
                                                                                <th>Employee_No</th>
                                                                                <th>Name</th>
                                                                                <th>Category</th>
                                                                                <th>Gender</th>
                                                                                <th>DeptName</th>
                                                                                <th>Designation</th>
                                                                                <th>Date_Of_Birth</th>
                                                                                <th>Date_Of_Joining</th>
                                                                                <th>Edit</th>
                                                                            </tr>
                                                                        </thead>
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <tr>
                                                                        <td><%# Eval("ExistingCode")%></td>
                                                                        <td><%# Eval("FirstName")%></td>
                                                                        <td><%# Eval("CatName")%></td>
                                                                        <td><%# Eval("Gender")%></td>
                                                                        <td><%# Eval("DeptName")%></td>
                                                                        <td><%# Eval("Designation")%></td>
                                                                        <td><%# Eval("DOB")%></td>
                                                                        <td><%# Eval("DOJ")%></td>
                                                                        <td>
                                                                            <asp:LinkButton ID="btnEditIssueEntry_Grid" class="btn btn-success btn-sm fa fa-pencil" runat="server" ToolTip="Edit"
                                                                                Text="" OnCommand="GridEditEntryClick" CommandArgument="Edit" CommandName='<%# Eval("MachineID")%>'>
                                                                            </asp:LinkButton>
                                                                        </td>
                                                                    </tr>
                                                                </ItemTemplate>
                                                                <FooterTemplate></table></FooterTemplate>
                                                            </asp:Repeater>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="btnDownload" />
                    <asp:PostBackTrigger ControlID="btnUpload" />
                </Triggers>
            </asp:UpdatePanel>
        </section>
    </div>


</asp:Content>

