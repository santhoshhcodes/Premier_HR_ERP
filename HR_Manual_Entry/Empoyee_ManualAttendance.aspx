<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Empoyee_ManualAttendance.aspx.cs" Inherits="HR_Manual_Entry_ManualAttendance" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script>
        $(document).ready(function () {
            $('#example').dataTable();

            $('.datepicker').datepicker({
                format: "dd/mm/yyyy",
                autoclose: true
            });
        });
</script>

    <script type="text/javascript">
        function SaveMsgAlert(msg) {
            swal(msg);
        }
</script>

    <script type="text/javascript">
        function ProgressBarShow() {
            $('#Download_loader').show();
        }
</script>

    <script type="text/javascript">
        function ProgressBarHide() {
            $('#Download_loader').hide();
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
                <li><a href="javascript:;">Time Management</a></li>
                <li class="active">Manual Attendance</li>
            </ol>
            <!-- end breadcrumb -->
            <!-- begin page-header -->
            <h1 class="page-header">Employee Manual Attendance </h1>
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
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Attendance Date</label>
                                                    <asp:TextBox ID="txtDate" runat="server" CssClass="form-control datepicker"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-md-2">
                                                <asp:Button ID="btnSearch" runat="server" Text="Search" class="btn btn-success" OnClick="btnsearch_Onclick" />
                                            </div>
                                            <div class="Col-md-6"></div>
                                        </div>
                                        <div class="row" runat="server" style="padding-top: 1%">
                                            <div class="col-md-12">
                                                <%--<label for="exampleInputName">Status</label>--%>
                                                <asp:Label runat="server" for="exampleInputName" Visible="false"
                                                    Style="font-size: medium; font-weight: bold; color: red" ID="lblLogIN"
                                                    Text=""></asp:Label>
                                            </div>
                                        </div>
                                        <div class="row" runat="server" style="padding-top: 1%">
                                            <div class="col-md-12">
                                                <%--<label for="exampleInputName">Status</label>--%>
                                                <asp:Label runat="server" for="exampleInputName" Visible="false"
                                                    Style="font-size: medium; font-weight: bold; color: red" ID="lblLogOUT"
                                                    Text=" "></asp:Label>
                                            </div>
                                            <!-- end row -->
                                            <div class="row">
                                                <!-- begin col-4 -->
                                                <div class="col-md-4" runat="server" visible="false">
                                                    <div class="form-group">
                                                        <label>Token No</label>
                                                        <asp:DropDownList runat="server" ID="txtExistingCode" class="form-control select2"
                                                            Style="width: 100%;" AutoPostBack="true"
                                                            OnSelectedIndexChanged="txtExistingCode_SelectedIndexChanged">
                                                        </asp:DropDownList>
                                                        <asp:HiddenField ID="txtMachineID" runat="server" />
                                                        <%--<asp:RequiredFieldValidator ControlToValidate="txtExistingCode" InitialValue="-Select-" Display="Dynamic" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator2" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                           </asp:RequiredFieldValidator>--%>
                                                    </div>
                                                </div>
                                                <!-- end col-4 -->
                                                <!-- begin col-4 -->
                                                <div class="col-md-4">
                                                    <div class="form-group">
                                                        <label>Employee Name</label>
                                                        <asp:Label runat="server" ID="txtEmpName" class="form-control" BackColor="#F3F3F3"></asp:Label>

                                                    </div>
                                                </div>
                                                <!-- end col-4 -->
                                                <!-- begin col-4 -->
                                                <div class="col-md-4">
                                                    <div class="form-group">
                                                        <label>Department</label>
                                                        <asp:Label runat="server" ID="txtDepartment" class="form-control" BackColor="#F3F3F3"></asp:Label>
                                                    </div>
                                                </div>
                                                <!-- end col-4 -->
                                            </div>
                                            <!-- end row -->

                                            <div class="row">
                                                <!-- begin col-4 -->
                                                <!-- end col-4 -->
                                                <!-- begin col-4 -->
                                                <div class="col-md-3" runat="server" id="div_ShiftType">
                                                    <div class="form-group">
                                                        <label>Shift Type</label>
                                                        <asp:DropDownList runat="server" ID="ddlShiftType" class="form-control select2" Style="width: 100%">
                                                        </asp:DropDownList>
                                                        <asp:RequiredFieldValidator ControlToValidate="ddlShiftType" InitialValue="-Select-" Display="Dynamic" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator1" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                        </asp:RequiredFieldValidator>
                                                    </div>
                                                </div>
                                                <!-- end col-4 -->
                                                <!-- begin col-4 -->

                                                <!-- end col-4 -->
                                                <!-- begin col-4 -->
                                                <div class="col-md-2">
                                                    <div class="form-group">
                                                        <label>Attnd.Type</label>
                                                        <asp:DropDownList runat="server" ID="ddlAttndType" class="form-control select2" Style="width: 100%">
                                                            <asp:ListItem Value="-Select-">-Select-</asp:ListItem>
                                                            <asp:ListItem Value="P">P</asp:ListItem>
                                                            <asp:ListItem Value="H">H</asp:ListItem>
                                                            <asp:ListItem Value="A">A</asp:ListItem>
                                                        </asp:DropDownList>
                                                        <asp:RequiredFieldValidator ControlToValidate="ddlAttndType" InitialValue="-Select-" Display="Dynamic" ValidationGroup="Validate_Field" class="form_error" ID="RequiredFieldValidator8" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                        </asp:RequiredFieldValidator>
                                                        <asp:TextBox runat="server" ID="txtOTHrs" class="form-control" Visible="false"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <!-- end col-4 -->
                                            </div>

                                            <!-- begin row -->
                                            <asp:Panel ID="Panel1" runat="server" Visible="true">
                                                <div class="row">
                                                    <!-- begin col-4 -->
                                                    <div class="col-md-2">
                                                        <div class="form-group">
                                                            <label>IN Date</label>
                                                            <asp:TextBox runat="server" ID="txtINDate" class="form-control datepicker" placeholder="dd/MM/YYYY"></asp:TextBox>

                                                        </div>
                                                    </div>
                                                    <!-- end col-4 -->
                                                    <!-- begin col-4 -->
                                                    <div class="col-md-3">
                                                        <div class="form-group">
                                                            <label>Time IN(24 hours Format 00:00 to 23:59)</label>
                                                            <asp:TextBox runat="server" ID="txtTimeIN" class="form-control"></asp:TextBox>

                                                        </div>
                                                    </div>
                                                    <!-- end col-4 -->
                                                    <!-- begin col-4 -->
                                                    <div class="col-md-2">
                                                        <div class="form-group">
                                                            <label>OUT Date</label>
                                                            <asp:TextBox runat="server" ID="txtOUTDate" class="form-control datepicker" placeholder="dd/MM/YYYY"></asp:TextBox>

                                                        </div>
                                                    </div>
                                                    <!-- end col-4 -->
                                                    <!-- begin col-4 -->
                                                    <div class="col-md-3">
                                                        <div class="form-group">
                                                            <label>Time OUT(24 hours Format 00:00 to 23:59)</label>
                                                            <asp:TextBox runat="server" ID="txtTimeOUT" class="form-control"></asp:TextBox>

                                                        </div>
                                                    </div>
                                                    <!-- end col-4 -->
                                                </div>
                                            </asp:Panel>
                                            <!-- end row -->
                                            <!-- begin row -->
                                            <div class="row">
                                                <div class="col-md-4"></div>
                                                <!-- begin col-4 -->
                                                <div class="col-md-4">
                                                    <div class="form-group">
                                                        <br />
                                                        <asp:Button runat="server" ID="btnSave" Text="Save" class="btn btn-success"
                                                            ValidationGroup="Validate_Field" OnClick="btnSave_Click" />
                                                        <asp:Button runat="server" ID="btnClear" Text="Clear" class="btn btn-danger"
                                                            OnClick="btnClear_Click" />
                                                    </div>
                                                </div>
                                                <!-- end col-4 -->
                                                <div class="col-md-4"></div>
                                            </div>
                                            <!-- end row -->

                                            <!-- begin row -->
                                            <div id="Download_loader" style="display: none" />
                                        </div>
                                        <!-- end row -->

                                    </div>
                            </ContentTemplate>
                            <Triggers>
                                <%--<asp:PostBackTrigger ControlID="btnDownLoad" />
                                <asp:PostBackTrigger ControlID="btnUpload" />--%>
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

