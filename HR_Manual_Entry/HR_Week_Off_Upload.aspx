<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="HR_Week_Off_Upload.aspx.cs" Inherits="HR_Manual_Entry_HR_Week_Off_Upload" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">




    <%--<asp:UpdatePanel ID="UpdatePanel5" runat="server">
 <ContentTemplate>--%>

    <!-- begin #content -->
    <div id="content" class="content-wrapper">
        <section class="content">
            <!-- begin breadcrumb -->
            <ol class="breadcrumb pull-right">
                <li><a href="javascript:;">Manual Entry</a></li>
                <li class="active">WeekOff Upload</li>
            </ol>
            <!-- end breadcrumb -->
            <!-- begin page-header -->
            <h1 class="page-header">WeekOff Upload</h1>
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
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Division</label>
                                                <asp:DropDownList runat="server" ID="txtDivision" class="form-control select2">
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Category</label>
                                                <asp:DropDownList runat="server" ID="ddlWages" class="form-control select2">
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>SubCategory</label>
                                                <asp:DropDownList runat="server" ID="txtSubCategory" class="form-control select2">
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Emp.No / Name</label>
                                                <asp:DropDownList runat="server" ID="txtEmpNo" class="form-control select2">
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-2" runat="server">
                                            <div class="form-group">
                                                <label for="exampleInputName">Date</label>
                                                <asp:TextBox ID="txtDate" MaxLength="20" class="form-control datepicker" AutoComplete="off" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label for="exampleInputName">Select Uploading Excel File</label>
                                                <asp:FileUpload ID="fileUpload" runat="server" class="btn btn-default btn-rounded" name="filUpload" />
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-4"></div>
                                        <!-- begin col-4 -->
                                        <div class="col-md-8">
                                            <div class="form-group">
                                                <br />
                                                <asp:Button runat="server" ID="btnUpload" Text="Upload" class="btn btn-success"
                                                    OnClick="btnUpload_Click" />
                                                <asp:Button runat="server" ID="btnDownload" Text="Download" class="btn btn-danger"
                                                    OnClick="btnDownload_Click" />
                                            </div>
                                        </div>
                                        <!-- end col-8 -->
                                    </div>

                                    <asp:Panel runat="server" ID="pnlUpdate" Visible="false">
                                        <div class="row">
                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label for="exampleInputName">Employee No</label>
                                                    <asp:Label ID="lblEmpNo" class="form-control" runat="server"></asp:Label>
                                                    <asp:HiddenField ID="hfAutoId" runat="server" />
                                                </div>
                                            </div>
                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label for="exampleInputName">Employee Name</label>
                                                    <asp:Label ID="lblEmpName" class="form-control" runat="server"></asp:Label>
                                                </div>
                                            </div>
                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label for="exampleInputName">Weekly Off</label>
                                                    <asp:DropDownList ID="ddlWeekOff" class="form-control" runat="server">
                                                        <asp:ListItem Value="SUNDAY" Text="Sunday"></asp:ListItem>
                                                        <asp:ListItem Value="MONDAY" Text="Monday"></asp:ListItem>
                                                        <asp:ListItem Value="TUESDAY" Text="Tuesday"></asp:ListItem>
                                                        <asp:ListItem Value="WEDNESDAY" Text="Wednesday"></asp:ListItem>
                                                        <asp:ListItem Value="THURSDAY" Text="Thursday"></asp:ListItem>
                                                        <asp:ListItem Value="FRIDAY" Text="Friday"></asp:ListItem>
                                                        <asp:ListItem Value="SATURDAY" Text="Saturday"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label for="exampleInputName">FromDate</label>
                                                    <asp:TextBox ID="txtFromDate" class="form-control datepicker" runat="server"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label for="exampleInputName">ToDate</label>
                                                    <asp:TextBox ID="txtToDate" class="form-control datepicker" runat="server"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-md-2" runat="server" style="padding-top: 1.8%">
                                                <div class="form-group">
                                                    <asp:Button runat="server" ID="btnUpdate" Text="Update" class="btn btn-success"
                                                        OnClick="btnUpdate_Click" />
                                                </div>
                                            </div>
                                        </div>
                                    </asp:Panel>
                                    <!-- end row -->
                                    <div class="col-md-12">
                                        <div class="row">
                                            <asp:Repeater ID="Repeater1" runat="server" EnableViewState="false">
                                                <HeaderTemplate>
                                                    <table id="example" class="display table table-hover table-bordered">
                                                        <thead>
                                                            <tr>
                                                                <th>EmpNo</th>
                                                                <th>EmpName</th>
                                                                <th>WeekOff</th>
                                                                <th>Year</th>
                                                                <th>Applied_On</th>
                                                                <th>FromDate</th>
                                                                <th>ToDate</th>
                                                                <th>Edit_Delete</th>
                                                            </tr>
                                                        </thead>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <tr>
                                                        <td runat="server" visible="false"><%# Eval("AutoId")%></td>
                                                        <td><%# Eval("EmpNo")%></td>
                                                        <td><%# Eval("EmpName")%></td>
                                                        <td><%# Eval("Weekoff")%></td>
                                                        <td><%# Eval("Year")%></td>
                                                        <td><%# Eval("Applied_On")%></td>
                                                        <td><%# Eval("FromDate")%></td>
                                                        <td><%# Eval("ToDate")%></td>
                                                        <td>
                                                            <asp:LinkButton ID="btnEditIssueEntry_Grid" class="btn btn-primary btn-sm fa fa-pencil" runat="server" ToolTip="Edit"
                                                                Text="" OnCommand="btnGrdEdit_Click" CommandArgument='<%# Eval("AutoId")%>' CommandName='<%# Eval("EmpNo")%>'>
                                                            </asp:LinkButton>

                                                            <asp:LinkButton ID="btnDeleteEnquiry_Grid" class="btn btn-danger btn-sm fa fa-trash-o" runat="server" ToolTip="Delete"
                                                                Text="" OnCommand="btnGrdDel_Click" CommandArgument='<%# Eval("AutoId")%>' CommandName='<%# Eval("EmpNo")%>'
                                                                CausesValidation="true" OnClientClick="return confirm('Are you sure you want to delete?');">
                                                            </asp:LinkButton>
                                                        </td>

                                                    </tr>
                                                </ItemTemplate>
                                                <FooterTemplate></table></FooterTemplate>
                                            </asp:Repeater>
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
    <script src="/assets/adminlte/components/jquery/dist/jquery.min.js"></script>
    <script src="/assets/lib/jquery-ui-1.12.1/jquery-ui.min.js"></script>
    <script src="/assets/js/loadingoverlay.min.js"></script>
    <script src="http://code.jquery.com/jquery-1.7.1.min.js"></script>
    <script src="/assets/adminlte/components/bootstrap-datepicker/dist/js/bootstrap-datepicker.min.js"></script>
    <script src="/assets/adminlte/bootstrap-datepicker/js/bootstrap-datepicker.js"></script>

    <script>
        $(document).ready(function () {
            $('.datepicker').datepicker({
                format: "dd/mm/yyyy",
                autoclose: true
            });
        });
    </script>

    <script type="text/javascript">

        //On UpdatePanel Refresh
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        if (prm != null) {
            prm.add_endRequest(function (sender, e) {
                if (sender._postBackSettings.panelsToUpdate != null) {
                    $('.select2').select2();
                    $('.datepicker').datepicker({ autoclose: true, format: 'dd/mm/yyyy' });
                }
            });
        };
    </script>
</asp:Content>

