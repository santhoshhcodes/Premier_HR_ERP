<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Exit_Formalities.aspx.cs" Inherits="Default2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">



    <script>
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
                    $('#example').dataTable();
                    $('.select2').select2();
                    $('.datepicker').datepicker({
                        format: "dd/mm/yyyy",
                        autoclose: true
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
                <li><a href="javascript:;">Exit_Formalities</a></li>
                <li class="active">Exit_Formalities</li>
            </ol>
            <!-- end breadcrumb -->
            <!-- begin page-header -->
            <h1 class="page-header">Exit_Formalities </h1>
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
                                    <div class="form-group">
                                        <!-- begin row -->
                                        <div class="row">
                                            <!-- begin col-4 -->
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Employee No </label>
                                                    <asp:DropDownList runat="server" ID="ddlempno" class="form-control select2"
                                                        AutoPostBack="true" Style="width: 100%;" OnSelectedIndexChanged="ddlempno_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <!-- end col-4 -->

                                            <!-- begin col-4 -->
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Employee Name</label>
                                                    <asp:TextBox runat="server" ID="txtempname" class="form-control" ReadOnly="true"
                                                        AutoPostBack="true"></asp:TextBox>
                                                </div>
                                            </div>
                                            <!-- end col-4 -->
                                            <!-- begin col-4 -->
                                            <div class="col-md-4" runat="server" visible="false">
                                                <div class="form-group">
                                                    <label>ID</label>
                                                    <asp:DropDownList runat="server" ID="txtMachineID" class="form-control select2"
                                                        AutoPostBack="true" Style="width: 100%;">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <!-- end col-4 -->

                                            <!-- begin col-4 -->
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Designation</label>
                                                    <asp:TextBox runat="server" ID="txtdesignation" class="form-control" ReadOnly="true"
                                                        AutoPostBack="true"></asp:TextBox>
                                                </div>
                                            </div>
                                            <!-- end col-4 -->

                                        </div>
                                        <!-- end row -->
                                        <!-- begin row -->
                                        <div class="row">
                                            <!-- begin col-4 -->
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>DOJ</label>
                                                    <asp:Label runat="server" ID="txtdoj" class="form-control" BackColor="#F3F3F3"></asp:Label>
                                                </div>
                                            </div>
                                            <!-- end col-4 -->

                                            <div class="col-md-2" runat="server" visible="true">
                                                <div class="form-group">
                                                    <label>Resignation Date</label>
                                                    <asp:TextBox runat="server" ID="txtresignationdate" class="form-control datepicker">
                                                    </asp:TextBox>
                                                </div>
                                            </div>


                                            <div class="col-md-2" runat="server" visible="true">
                                                <div class="form-group">
                                                    <label>Relieving Date</label>
                                                    <asp:TextBox runat="server" ID="txtrelievingdate" class="form-control datepicker">
                                                    </asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-md-3">
                                                <br />
                                                <asp:Button ID="btnadd" class="btn btn-primary" runat="server" Text="Add" OnClick="btnadd_Click" />

                                            </div>




                                            <!-- begin col-4 -->
                                            <div class="col-md-4" runat="server" visible="false">
                                                <div class="form-group">
                                                    <label>Department</label>
                                                    <asp:Label runat="server" ID="txtDepartment" class="form-control" BackColor="#F3F3F3"></asp:Label>
                                                </div>
                                            </div>
                                            <!-- end col-4 -->
                                            <!-- begin col-4 -->
                                            <div class="col-md-4" runat="server" visible="false">
                                                <div class="form-group">
                                                    <label>DOJ</label>
                                                    <asp:Label runat="server" ID="txtDoOJ" class="form-control" BackColor="#F3F3F3"></asp:Label>
                                                </div>
                                            </div>
                                            <!-- end col-4 -->
                                        </div>
                                        <!-- end row -->
                                        <!-- begin row -->
                                        <div class="row">
                                            <!-- begin col-4 -->
                                            <div class="col-md-4" runat="server" visible="false">
                                                <div class="form-group">
                                                    <label class="col-md-12">Salary Type</label>
                                                    <%-- <div class="col-md-8">--%>
                                                    <label class="checkbox-inline">
                                                        <asp:CheckBox ID="chkNewWages" runat="server" AutoPostBack="true" />New Salary
                                       
                                                    </label>
                                                    <label class="checkbox-inline">
                                                        <asp:CheckBox ID="chkOldWages" runat="server" AutoPostBack="true" />Salary Increment
                                       
                                                    </label>
                                                    <%--</div>--%>
                                                </div>
                                            </div>
                                            <!-- end col-4 -->
                                            <!-- begin col-4 -->
                                            <div class="col-md-2" runat="server" visible="false">
                                                <div class="form-group">
                                                    <label>OLD Salary</label>
                                                    <asp:TextBox runat="server" ID="txtOldSalary" class="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <!-- end col-4 -->
                                            <!-- begin col-4 -->
                                            <div class="col-md-2" runat="server" visible="false">
                                                <div class="form-group">
                                                    <label>New Salary</label>
                                                    <asp:TextBox runat="server" ID="txtNewSalary" class="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-md-2" runat="server" visible="false">
                                                <div class="form-group">
                                                    <label>OLD Allowance</label>
                                                    <asp:TextBox runat="server" ID="txtOLD_Allowance" ForeColor="Black" Font-Bold="true" class="form-control"
                                                        Text="0" Enabled="false" BackColor="LightGray"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-md-2" runat="server" visible="false">
                                                <div class="form-group">
                                                    <label>Allowance</label>
                                                    <asp:TextBox runat="server" ID="txtAllowance_Amt" class="form-control" Text="0"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-md-2" runat="server" visible="false">
                                                <div class="form-group">
                                                    <label>Revesion Date</label>
                                                    <asp:TextBox runat="server" ID="txtRevesion_date" class="form-control datepicker" Text=""></asp:TextBox>
                                                </div>
                                            </div>
                                            <!-- end col-4 -->
                                        </div>
                                        <!-- end row -->

                                        <div class="row">
                                            <!-- begin col-4 -->
                                            <div class="col-md-2" runat="server" visible="false">
                                                <div class="form-group">
                                                    <label>Basic</label>
                                                    <asp:TextBox runat="server" ID="txtbasic" class="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <!-- end col-4 -->

                                            <!-- begin col-4 -->
                                            <div class="col-md-2" runat="server" visible="false">
                                                <div class="form-group">
                                                    <label>DA </label>
                                                    <asp:TextBox runat="server" ID="txtda" class="form-control"></asp:TextBox>
                                                </div>
                                            </div>


                                            <!-- begin col-4 -->
                                            <div class="col-md-2" runat="server" visible="false">
                                                <div class="form-group">
                                                    <label>HRA </label>
                                                    <asp:TextBox runat="server" ID="txthra" class="form-control"></asp:TextBox>
                                                </div>
                                            </div>

                                            <!-- table start -->
                                            <div class="col-md-12">
                                                <div class="row">
                                                    <asp:Repeater ID="Repeater1" runat="server">
                                                        <HeaderTemplate>
                                                            <table id="example" class="display table">
                                                                <thead>
                                                                    <tr>

                                                                        <%--<th>MachineID</th>--%>
                                                                        <th>Employee No</th>
                                                                        <th>Employee Name</th>
                                                                        <th>Designation</th>
                                                                        <th>DOJ</th>
                                                                        <th>Resignation Date</th>
                                                                        <th>Relieving Date</th>
                                                                        <th runat="server" visible="false">New Salary</th>
                                                                        <th runat="server" visible="false">Revesion Date</th>
                                                                        <th runat="server" visible="false">Basic</th>
                                                                        <th runat="server" visible="false">DA</th>
                                                                        <th runat="server" visible="false">HRA</th>
                                                                        <th runat="server" visible="false">Old Allow.</th>
                                                                        <th runat="server" visible="false">Allowance</th>
                                                                        <th>Mode</th>
                                                                    </tr>
                                                                </thead>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <tr>
                                                                <%--<td><%# Eval("MachineID")%></td>--%>
                                                                <td><%# Eval("EmpNo")%></td>
                                                                <td><%# Eval("EmpName")%></td>
                                                                <td><%# Eval("Designation")%></td>
                                                                <td><%# Eval("DOJ")%></td>
                                                                <td><%# Eval("Resignation_Date")%></td>
                                                                <td><%# Eval("Relieving_Date")%></td>
                                                                <%--<td runat="server" visible="false"><%# Eval("OLD_Alllowance2")%></td>
                                                                <td runat="server" visible="false"><%# Eval("Alllowance2")%></td>
                                                                <td runat="server" visible="false"><%# Eval("Revesion_date")%></td>
                                                                <td runat="server" visible="false"><%# Eval("Basic")%></td>
                                                                <td runat="server" visible="false"><%# Eval("DA")%></td>
                                                                <td runat="server" visible="false"><%# Eval("HRA")%></td>--%>
                                                                <td>

                                                                    <asp:LinkButton ID="btnPrint1Enquiry_Grid" class="btn btn-primary btn-sm fa fa-print" runat="server" ToolTip="Print"
                                                                        Text="" OnCommand="btnPrint1Enquiry_Grid_OnCommand" CommandArgument='<%#Eval("EmpNo")%>' CommandName='<%# Eval("EmpNo")%>'>
                                                                    </asp:LinkButton>
                                                                    <asp:LinkButton ID="btnPrint2Enquiry_Grid" class="btn btn-primary btn-sm fa fa-print" runat="server" ToolTip="Print"
                                                                        Text="" Visible="false" CommandArgument='<%#Eval("EmpNo")%>' CommandName='<%# Eval("EmpNo")%>'>
                                                                    </asp:LinkButton>

                                                                    <asp:LinkButton ID="btnPrint3Enquiry_Grid" class="btn btn-primary btn-sm fa fa-print" runat="server" ToolTip="Print"
                                                                        Text="" Visible="false" CommandArgument='<%#Eval("EmpNo")%>' CommandName='<%# Eval("EmpNo")%>'>
                                                                    </asp:LinkButton> 
                                                                </td> 
                                                            </tr>
                                                        </ItemTemplate>
                                                        <FooterTemplate></table></FooterTemplate>
                                                    </asp:Repeater>
                                                </div>
                                            </div>

                                        </div>
                                        <!-- begin row -->
                                        <div class="row">
                                            <div class="col-md-4"></div>
                                            <!-- begin col-4 -->
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <br />
                                                    <asp:Button runat="server" ID="btnSave" Text="Save" class="btn btn-success" OnClick="btnSave_Click" />
                                                    <asp:Button runat="server" ID="btnClear" Text="Clear" class="btn btn-danger" OnClick="btnClear_Click" />

                                                </div>
                                            </div>
                                            <!-- end col-4 -->
                                            <div class="col-md-4"></div>
                                        </div>
                                        <!-- end row -->
                                        <!-- table End -->

                                    </div>
                            </ContentTemplate>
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

