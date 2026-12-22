<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="HR_Punching_Report.aspx.cs" Inherits="Reporting_To_Report" %>

<script runat="server">


</script>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div id="content" class="content-wrapper">
        <section class="content">

            <ol class="breadcrumb pull-right">
                <li><a href="javascript:;">Report</a></li>
                <li class="active">Punching Report</li>
            </ol>

            <h1 class="page-header">Punching Report</h1>
            
            <div class="row">
                <div class="col-md-12">
                    <div class="panel panel-inverse">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>
                                <div class="panel-body">
                                    <div class="form-group">
                                        <div class="row">
                                            <div class="col-md-3" runat="server" visible="false">
                                                <div class="form-group">
                                                    <label>Employee Type</label>
                                                    <asp:DropDownList runat="server" ID="ddlEmployee" class="form-control select2"
                                                        Style="width: 100%;" AutoPostBack="true" OnSelectedIndexChanged="ddlEmployee_OnSelectedIndexChanged">
                                                    </asp:DropDownList>
                                                    <asp:HiddenField ID="HiddenField1" runat="server" />
                                                    <%--<asp:RequiredFieldValidator ControlToValidate="ddlYear" Display="Dynamic" InitialValue="-Select-" ValidationGroup="ValidateDept_Field" class="form_error" ID="RequiredFieldValidator3" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                    </asp:RequiredFieldValidator>--%>
                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Token No</label>
                                                    <asp:DropDownList runat="server" ID="ddlEmpNo" class="form-control select2" Style="width: 100%;">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-md-3" runat="server" visible="false">
                                                <div class="form-group">
                                                    <label>Year</label>
                                                    <asp:DropDownList runat="server" ID="ddlYear" class="form-control select2"
                                                        Style="width: 100%;" AutoPostBack="true" OnSelectedIndexChanged="ddlYear_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                    <asp:HiddenField ID="txtID" runat="server" />
                                                    <asp:RequiredFieldValidator ControlToValidate="ddlYear" Display="Dynamic" InitialValue="-Select-" ValidationGroup="ValidateDept_Field" class="form_error" ID="RequiredFieldValidator2" runat="server" EnableClientScript="true" ErrorMessage="This field is required.">
                                                    </asp:RequiredFieldValidator>
                                                </div>
                                            </div>

                                            <div class="col-md-3" runat="server" visible="true">
                                                <div class="form-group">
                                                    <label>Attendance Date</label>
                                                    <asp:TextBox runat="server" ID="txtfromDate" class="form-control datepicker">
                                                    </asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-md-3" runat="server" visible="false">
                                                <div class="form-group">
                                                    <label>To Date</label>
                                                    <asp:TextBox runat="server" ID="txtTodate" class="form-control datepicker">
                                                    </asp:TextBox>
                                                </div>
                                            </div>
                                        
                                            <div class="col-md-6" style="padding-top:2.2%">
                                                <div class="form-group">
                                                    <asp:Button runat="server" ID="btndownload" Text="Download Attendance Punch" class="btn btn-success" OnClick="btndownload_Click" />
                                                    <asp:Button runat="server" ID="BtnMachine_Data" Text="Download Machine Punch" class="btn btn-success" OnClick="BtnMachine_Data_Click" />
                                                    <asp:Button runat="server" ID="BtnExtraHour_Data" Text="Download Machine Punch(Extra Hour) " class="btn btn-success" OnClick="BtnExtraHour_Data_Click" />
                                                </div>
                                            </div>
                                            <!-- end col-4 -->
                                            <div class="col-md-4"></div>
                                        </div>
                                        <!-- end row -->

                                    </div>
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="btndownload" />
                                <asp:PostBackTrigger ControlID="BtnMachine_Data" />
                                <asp:PostBackTrigger ControlID="BtnExtraHour_Data" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </div>
                </div>

                <!-- end panel -->
            </div>
            <!-- end col-12 -->
        </section>
    </div>

    <script type="text/javascript">
        function SaveMsgAlert(msg) {
            alert(msg);
        }
    </script>


    <script src="assets/js/master_list_jquery.min.js"></script>
    <script src="assets/js/master_list_jquery-ui.min.js"></script>
    <link href="assets/css/master_list_jquery-ui.css" rel="stylesheet" type="text/css" />
    <script>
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
                    $('.select2').select2();
                    $('.datepicker').datepicker({
                        format: "dd/mm/yyyy",
                        autoclose: true
                    });
                }
            });
        };

    </script>

</asp:Content>

