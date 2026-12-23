<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="View_Policies_Leave.aspx.cs" Inherits="Default3" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="content-wrapper">
        <section class="content">

            <!--/.row-->
            <div class="row">
                <div class="col-md-12">

                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title"><i class="fa fa-user-plus text-primary"></i><span>View_Policies</span></h3>
                            
                            <!-- /.box-tools -->
                            <div class="row" runat="server" visible="false">
                                <div class="col-md-12">
                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label class="LabelColor">Travel Policies</label>
                                            <asp:DropDownList ID="ddlPolicies" runat="server" class="form-control select2" AutoPostBack="true" Style="width: 100%;" OnSelectedIndexChanged="ddlPolicies_OnSelectedIndexChanged"></asp:DropDownList>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <!-- /.box-header -->
                            <div class="box-body no-padding">
                                
                                    <div class="col-md-12" runat="server" style="padding-top: 15px">
                                        <div class="row">
                                            <asp:Repeater ID="Repeater2" runat="server" EnableViewState="true">
                                                <HeaderTemplate>
                                                    <table id="example" class="table table-responsive table-bordered table-hover">
                                                        <thead>
                                                            <tr>

                                                                <th>S.No</th>
                                                                <th>F_Name</th>
                                                                <th>Doc_Name</th>
                                                                <th>Mode</th>
                                                            </tr>
                                                        </thead>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <tr>
                                                        <td><%# Container.ItemIndex + 1 %></td>
                                                        <td><%# Eval("F_Name")%></td>
                                                        <td><%# Eval("Doc_Name")%></td>
                                                        <td>
                                                            <asp:UpdatePanel ID="Download" runat="server" RenderMode="Inline" UpdateMode="Conditional">
                                                                <ContentTemplate>
                                                                    <asp:LinkButton ID="BtnDownloadgrid" class="btn btn-primary btn-sm fa fa-download" runat="server" ToolTip="Download"
                                                                        OnCommand="BtnDownloadgrid_Click" CommandArgument="Edit" CommandName='<%# Eval("Doc_Name")%>'>
                                                                    </asp:LinkButton>
                                                                </ContentTemplate>
                                                                <Triggers>
                                                                    <asp:PostBackTrigger ControlID="BtnDownloadgrid" />
                                                                </Triggers>
                                                            </asp:UpdatePanel>
                                                        </td>
                                                    </tr>
                                                </ItemTemplate>
                                                <FooterTemplate></table></FooterTemplate>
                                            </asp:Repeater>
                                        </div>
                                    </div>
                                    <!-- /.table -->
                                
                                <!-- /.mail-box-messages -->
                            </div>
                            <!-- /.box-body -->
                        </div>
                    </div>
                </div>
                <!-- /.col -->
            </div>
            <!-- /.row -->
        </section>
    </div>

    <script src="/assets/js/jquery.min.js"></script>
    <script src="/assets/js/jquery-ui.min.js"></script>
    
    <script type="text/javascript">
        $(document).ready(function () {
            $("#example").DataTable({
                "destroy": true,
                'processing': true,
                "bPaginate": false,
                "bLengthChange": false,
                "bFilter": true,
                "bFilter": true,
                "bInfo": false,
                "bAutoWidth": false,
                "ordering": false,
                "searching": true,
                "scrollY": 200,
                "scrollX": true
            });
        });
    </script>

    <script type="text/javascript">
        //On UpdatePanel Refresh
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        if (prm != null) {
            //alert("DatePicker");
            prm.add_endRequest(function (sender, e) {
                if (sender._postBackSettings.panelsToUpdate != null) {
                    
                    $("#example").DataTable({
                        "destroy": true,
                        'processing': true,
                        "bPaginate": false,
                        "bLengthChange": false,
                        "bFilter": true,
                        "bFilter": true,
                        "bInfo": false,
                        "bAutoWidth": false,
                        "ordering": false,
                        "searching": true,
                        "scrollY": 200,
                        "scrollX": true
                    });
                }
            });
        };
    </script>
</asp:Content>

