<%@ Page Title="Employee Report Files" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Employee_Report_Files.aspx.cs" Inherits="Reports_Employee_Profile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">
        function SaveMsgAlert(msg) {
            alert(msg);
        }

        // Submit this one click into a new tab, then restore the form for normal postbacks.
        function openInNewTab() {
            var f = document.forms[0];
            f.target = '_blank';
            setTimeout(function () { f.target = ''; }, 500);
            return true;
        }

        // Re-initialize Select2 & Datepicker after UpdatePanel postbacks
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        if (prm != null) {
            prm.add_endRequest(function (sender, e) {
                if (sender._postBackSettings.panelsToUpdate != null) {
                    $('.select2').select2();
                    $('.datepicker').datepicker({
                        format: "dd/mm/yyyy",
                        autoclose: true,
                        todayHighlight: true
                    });
                }
            });
        }
    </script>

    <!-- begin #content -->
    <div id="content" class="content-wrapper">
        <section class="content">
            <!-- begin breadcrumb -->
            <ol class="breadcrumb pull-right">
                <li><a href="javascript:;">Reports</a></li>
                <li class="active">Employee Report Files</li>
            </ol>
            <!-- end breadcrumb -->

            <!-- begin page-header -->
            <h1 class="page-header">Employee Report Files</h1>
            <!-- end page-header -->

            <asp:UpdatePanel ID="UptPanel1" runat="server">
                <ContentTemplate>
                    <!-- begin row -->
                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel panel-inverse">
                                <div class="panel-heading">
                                    <h4 class="panel-title">
                                        Report Filters
                                        <asp:Label ID="lblHeaderContext" runat="server" CssClass="label label-info pull-right"></asp:Label>
                                    </h4>
                                </div>
                                <div class="panel-body">
                                    <asp:Label ID="lblMessage" runat="server" Visible="false" CssClass="alert alert-danger"
                                        Style="display: block; margin-bottom: 15px;"></asp:Label>

                                    <div class="row">
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Report Name <span class="text-danger">*</span></label>
                                                <asp:DropDownList runat="server" ID="ddlReportName" CssClass="form-control select2"
                                                    Style="width: 100%;" AutoPostBack="true"
                                                    OnSelectedIndexChanged="ddlReportName_SelectedIndexChanged">
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-md-4" id="divFromDate" runat="server">
                                            <div class="form-group">
                                                <label>From Date</label>
                                                <asp:TextBox runat="server" ID="txtFromDate" CssClass="form-control datepicker"
                                                    placeholder="dd/mm/yyyy" autocomplete="off"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-md-4" id="divToDate" runat="server">
                                            <div class="form-group">
                                                <label>To Date</label>
                                                <asp:TextBox runat="server" ID="txtToDate" CssClass="form-control datepicker"
                                                    placeholder="dd/mm/yyyy" autocomplete="off"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-md-4" id="divEmployee" runat="server">
                                            <div class="form-group">
                                                <label>Employee Name</label>
                                                <asp:DropDownList runat="server" ID="ddlEmpName" CssClass="form-control select2"
                                                    Style="width: 100%;">
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-md-4" id="divTokenNo" runat="server">
                                            <div class="form-group">
                                                <label>Token No / Emp Code</label>
                                                <asp:TextBox runat="server" ID="txtTokenNo" CssClass="form-control"
                                                    placeholder="Enter Token No" autocomplete="off"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-md-4" id="divDept" runat="server">
                                            <div class="form-group">
                                                <label>Department</label>
                                                <asp:DropDownList runat="server" ID="ddlDept" CssClass="form-control select2"
                                                    Style="width: 100%;">
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-md-4" id="divEmpType" runat="server">
                                            <div class="form-group">
                                                <label>Employee Type</label>
                                                <asp:DropDownList runat="server" ID="ddlEmpType" CssClass="form-control select2"
                                                    Style="width: 100%;">
                                                    <asp:ListItem Value="0">-All-</asp:ListItem>
                                                    <asp:ListItem Value="STAFF">Staff</asp:ListItem>
                                                    <asp:ListItem Value="WORKER">Worker</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-md-4" id="divStatus" runat="server">
                                            <div class="form-group">
                                                <label>Status</label>
                                                <asp:DropDownList runat="server" ID="ddlStatus" CssClass="form-control select2"
                                                    Style="width: 100%;">
                                                    <asp:ListItem Value="ALL">-All-</asp:ListItem>
                                                    <asp:ListItem Value="Active" Selected="True">Active</asp:ListItem>
                                                    <asp:ListItem Value="DeActive">Inactive</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-md-12">
                                            <div class="form-group" style="margin-top: 10px;">
                                                <asp:Button runat="server" ID="btnView" Text="View Report"
                                                    CssClass="btn btn-success" OnClick="btnView_Click" />
                                                <asp:Button runat="server" ID="btnOpenPdf" Text="View Report" Visible="false"
                                                    CssClass="btn btn-success" OnClientClick="openInNewTab();" OnClick="btnPdf_Click" />
                                                <asp:Button runat="server" ID="btnExcel" Text="Export Excel"
                                                    CssClass="btn btn-info" OnClick="btnExcel_Click" />
                                                <asp:Button runat="server" ID="btnPdf" Text="Export PDF"
                                                    CssClass="btn btn-warning" OnClientClick="openInNewTab();" OnClick="btnPdf_Click" />
                                                <asp:Button runat="server" ID="btnClear" Text="Clear"
                                                    CssClass="btn btn-danger" OnClick="btnClear_Click" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <!-- end row -->

                    <!-- Report Output Panel -->
                    <asp:Panel ID="Result_Panel" runat="server" Visible="false">
                        <div class="row">
                            <div class="col-md-12">
                                <div class="panel panel-inverse">
                                    <div class="panel-heading">
                                        <h4 class="panel-title">
                                            <asp:Label ID="lblReportTitle" runat="server" Text="Report Output"></asp:Label>
                                            <asp:Label ID="lblRecordCount" runat="server" CssClass="label label-primary pull-right"></asp:Label>
                                        </h4>
                                    </div>
                                    <div class="panel-body">
                                        <div class="table-responsive">
                                            <asp:GridView ID="gvReport" runat="server" AutoGenerateColumns="true"
                                                UseAccessibleHeader="true"
                                                CssClass="table table-bordered table-striped table-hover"
                                                EmptyDataText="No records found for the selected filters."
                                                Width="100%">
                                            </asp:GridView>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </asp:Panel>
                </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="btnExcel" />
                    <asp:PostBackTrigger ControlID="btnPdf" />
                    <asp:PostBackTrigger ControlID="btnOpenPdf" />
                </Triggers>
            </asp:UpdatePanel>
        </section>
    </div>
    <!-- end #content -->
</asp:Content>
