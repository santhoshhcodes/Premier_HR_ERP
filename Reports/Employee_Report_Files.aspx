<%@ Page Title="Employee Report Files" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Employee_Report_Files.aspx.cs" Inherits="Reports_Employee_Profile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">
        function SaveMsgAlert(msg) {
            alert(msg);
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

            <!-- begin row -->
            <div class="row">
                <!-- begin col-12 -->
                <div class="col-md-12">
                    <!-- begin panel -->
                    <div class="panel panel-inverse">
                        <div class="panel-heading">
                            <h4 class="panel-title">Report Filters</h4>
                        </div>
                        <div class="panel-body">
                            <asp:UpdatePanel ID="UptPanel1" runat="server">
                                <ContentTemplate>
                                    <div class="row">
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Report Name <span class="text-danger">*</span></label>
                                                <asp:DropDownList runat="server" ID="ddlReportName" CssClass="form-control select2" Style="width: 100%;">
                                                    <asp:ListItem Value="">-Select Report-</asp:ListItem>
                                                    <asp:ListItem Value="EmployeeProfile">Employee Profile Report</asp:ListItem>
                                                    <asp:ListItem Value="Attendance">Attendance Report</asp:ListItem>
                                                    <asp:ListItem Value="JoiningList">Employee Joining List</asp:ListItem>
                                                    <asp:ListItem Value="RelievingList">Employee Relieving List</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>From Date</label>
                                                <asp:TextBox runat="server" ID="txtFromDate" CssClass="form-control datepicker"
                                                    placeholder="dd/mm/yyyy" autocomplete="off"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>To Date</label>
                                                <asp:TextBox runat="server" ID="txtToDate" CssClass="form-control datepicker"
                                                    placeholder="dd/mm/yyyy" autocomplete="off"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Employee Name</label>
                                                <asp:DropDownList runat="server" ID="ddlEmpName" CssClass="form-control select2" Style="width: 100%;">
                                                    <asp:ListItem Value="0">-All Employees-</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Token No / Emp Code</label>
                                                <asp:TextBox runat="server" ID="txtTokenNo" CssClass="form-control"
                                                    placeholder="Enter Token No" autocomplete="off"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Department</label>
                                                <asp:DropDownList runat="server" ID="ddlDept" CssClass="form-control select2" Style="width: 100%;">
                                                    <asp:ListItem Value="0">-All Departments-</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Employee Type</label>
                                                <asp:DropDownList runat="server" ID="ddlEmpType" CssClass="form-control select2" Style="width: 100%;">
                                                    <asp:ListItem Value="0">-All-</asp:ListItem>
                                                    <asp:ListItem Value="STAFF">Staff</asp:ListItem>
                                                    <asp:ListItem Value="WORKER">Worker</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Status</label>
                                                <asp:DropDownList runat="server" ID="ddlStatus" CssClass="form-control select2" Style="width: 100%;">
                                                    <asp:ListItem Value="ALL">-All-</asp:ListItem>
                                                    <asp:ListItem Value="Active">Active</asp:ListItem>
                                                    <asp:ListItem Value="DeActive">Inactive</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-md-12">
                                            <div class="form-group" style="margin-top: 10px;">
                                                <asp:Button runat="server" ID="btnView" Text="View Report" CssClass="btn btn-success" />
                                                <asp:Button runat="server" ID="btnExcel" Text="Export Excel" CssClass="btn btn-info" />
                                                <asp:Button runat="server" ID="btnClear" Text="Clear" CssClass="btn btn-danger" />
                                            </div>
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                    <!-- end panel -->
                </div>
                <!-- end col-12 -->
            </div>
            <!-- end row -->

            <!-- Report Preview Placeholder (hidden until wired up) -->
            <asp:Panel ID="Result_Panel" runat="server" Visible="false">
                <div class="row">
                    <div class="col-md-12">
                        <div class="panel panel-inverse">
                            <div class="panel-heading">
                                <h4 class="panel-title">Report Output</h4>
                            </div>
                            <div class="panel-body">
                                <div class="table-responsive">
                                    <asp:GridView ID="gvReport" runat="server" CssClass="table table-bordered table-striped" Width="100%">
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>
        </section>
    </div>
    <!-- end #content -->
</asp:Content>
