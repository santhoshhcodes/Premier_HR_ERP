<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="HR_Letter.aspx.cs" Inherits="Default2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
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
                    $("#tblRFIDocu").DataTable({
                        'processing': true,
                        "bPaginate": false,
                        "bLengthChange": false,
                        "bFilter": true,
                        "bInfo": false,
                        "bAutoWidth": true,
                        "ordering": false,
                        "searching": true,
                        "bDestroy": true
                        //"drawCallback":true
                    });
                }
            });
        };
    </script>

    <!-- begin #content -->
    <div id="content" class="content-wrapper">
        <section class="content">
            <!-- begin breadcrumb -->
            <ol class="breadcrumb pull-right">
                <li><a href="javascript:;">HR Letter</a></li>
                <li class="active">HR Letter</li>
            </ol>
            <!-- end breadcrumb -->
            <!-- begin page-header -->
            <h1 class="page-header">HR Letter </h1>
            <!-- end page-header -->

            <!-- begin row -->
            <div class="row">
                <!-- begin col-12 -->
                <div class="col-md-12">
                    <!-- begin panel -->
                    <div class="panel panel-inverse">
                        <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                            <ContentTemplate>
                                <div class="panel-body">

                                    <!-- begin row -->
                                    <div class="row">
                                        <!-- begin col-3 -->
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>EmpNo</label>
                                                <asp:DropDownList ID="ddlEmpno" runat="server" class="form-control select2" AutoPostBack="true" OnSelectedIndexChanged="ddlEmpno_OnSelectedIndexChanged">
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>Emp Name</label>
                                                <asp:TextBox ID="txtEmpName" runat="server" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>FileName</label>
                                                <asp:TextBox ID="txtfilename" runat="server" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>
                                        <!-- end col-3 -->
                                        <!-- end col-3 -->
                                        <div class="col-md-2" runat="server" visible="false">
                                            <div class="form-group">
                                                <label>DocumentName</label>
                                                <asp:Label ID="lbldoc_name" runat="server" Class="form-control"></asp:Label>
                                            </div>
                                        </div>

                                        <!-- begin col-3 -->
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <br />
                                                <asp:FileUpload ID="FileUpload1" runat="server" />
                                            </div>
                                        </div>
                                        <!-- end col-3 -->
                                        <!-- end col-3 -->
                                        <!-- begin col-4 -->
                                        <!-- begin col-4 -->
                                        <div class="col-md-1">
                                            <div class="form-group">
                                                <br />
                                                <asp:Button runat="server" ID="btnupload" Text="Upload" class="btn btn-primary" OnClick="btnupload_Click1" />
                                            </div>
                                        </div>
                                        <!-- end col-4 -->
                                        <!-- begin col-4 -->
                                        <!-- begin col-4 -->
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <br />
                                                <asp:Button runat="server" ID="btnadd" Text="Add" class="btn btn-primary" OnClick="btnadd_Click" Visible="false" />
                                            </div>
                                        </div>
                                        <!-- end col-4 -->
                                    </div>
                                    <!-- end row -->


                                    <!-- table start -->
                                    <div class="col-md-12">
                                        <div class="row">
                                            <asp:Repeater ID="Repeater1" runat="server" EnableViewState="true">
                                                <HeaderTemplate>
                                                    <table id="tblRFIDocu" class="table table-hover table-bordered table-striped">
                                                        <thead>
                                                            <tr>
                                                                <th>SI.No</th>
                                                                <th>EmpNo</th>
                                                                <th>EmpName</th>
                                                                <th>FileName</th>
                                                                <th>DoucmentName</th>
                                                                <th>Mode</th>
                                                            </tr>
                                                        </thead>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <tr>
                                                        <td><%# Container.ItemIndex + 1 %></td>
                                                        <td><%# Eval("EmpNo")%></td>
                                                        <td><%# Eval("EmpName")%></td>
                                                        <td><%# Eval("F_Name")%></td>
                                                        <td><%# Eval("Doc_Name")%></td>

                                                        <td>
                                                            <asp:UpdatePanel ID="Download" runat="server" RenderMode="Inline" UpdateMode="Conditional">
                                                                <ContentTemplate>
                                                                    <asp:LinkButton ID="btnDownload_Grid" class="btn btn-success btn-sm fa fa-download" runat="server" ToolTip="Download"
                                                                        Text="" OnCommand="btnDownload_Grid_Cllick" CommandArgument='<%# Eval("Doc_Name")%>' CommandName='<%# Eval("Doc_Name")%>'>
                                                                    </asp:LinkButton>
                                                                </ContentTemplate>
                                                                <Triggers>
                                                                    <asp:PostBackTrigger ControlID="btnDownload_Grid" />
                                                                </Triggers>
                                                            </asp:UpdatePanel>

                                                            <asp:LinkButton ID="btnDelete_Grid" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Delete"
                                                                Text="" OnCommand="btnDelete_Grid_Click" CommandArgument='<%# Eval("EmpNo")%>' CommandName='<%# Eval("Trans_ID")%>'
                                                                CausesValidation="true" OnClientClick="return confirm('Are you sure you want to Cancel this Employee details?');">
                                                            </asp:LinkButton>

                                                        </td>
                                                    </tr>
                                                </ItemTemplate>
                                                <FooterTemplate></table></FooterTemplate>
                                            </asp:Repeater>
                                        </div>
                                    </div>
                                    <!-- table End -->
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <br />
                                            <asp:Button runat="server" ID="btnsave" Text="Save" class="btn btn-success" ValidationGroup="Validate_Field" OnClick="btnsave_Click" />
                                            <asp:Button runat="server" ID="btnClear" Text="Clear" class="btn btn-danger" OnClick="btnClear_Click" />
                                        </div>
                                    </div>
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="btnupload" />
                                <%--<asp:PostBackTrigger ControlID="btnsave" />--%>
                            </Triggers>
                        </asp:UpdatePanel>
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

