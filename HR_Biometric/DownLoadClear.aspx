<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="DownLoadClear.aspx.cs" Inherits="HR_Biometric_DownLoadClear" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="content" class="content-wrapper">
        <section class="content">
            <ol class="breadcrumb pull-right">
                <li><a href="javascript:;">Bio Metric</a></li>
                <li class="active">DownLoad/Clear</li>
            </ol>

            <h1 class="page-header">DownLoad/Clear </h1>

            <div class="row">
                <div class="col-md-12">
                    <div class="panel panel-inverse">
                        <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                            <ContentTemplate>
                                <div class="panel-body">

                                    <asp:Panel ID="pnlDownloadClear" runat="server" Visible="false">

                                        <div class="row">
                                            <div class="col-md-2" runat="server" visible="false">
                                                <div class="form-group">
                                                    <label>IP Address</label>
                                                    <asp:DropDownList runat="server" ID="ddlIPAddress" class="form-control select2"
                                                        Style="width: 100%;" AutoPostBack="true" OnSelectedIndexChanged="ddlIPAddress_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ControlToValidate="ddlIPAddress" Display="Dynamic" InitialValue="-Select-"
                                                        ValidationGroup="ValidateDept_Field" class="form_error" ID="RequiredFieldValidator1" runat="server"
                                                        EnableClientScript="true" ErrorMessage="This field is required.">
                                                    </asp:RequiredFieldValidator>
                                                </div>
                                            </div>

                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>Machine Name</label>
                                                    <asp:DropDownList runat="server" ID="txtMachineName" class="form-control select2" Style="width: 100%;"></asp:DropDownList>                                                    
                                                </div>
                                            </div>


                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <br />
                                                    <asp:Button runat="server" ID="btndownload" Text="Download" class="btn btn-success" OnClick="btndownload_Click" OnClientClick="ProgressBarShow();" Visible="false"/>
                                                    <asp:Button runat="server" ID="Btnessl_Download" Text="Essl Download" class="btn btn-success" OnClick="Btnessl_Download_Click" OnClientClick="ProgressBarShow();"/>
                                                    <asp:Button runat="server" ID="btndownloadClear" Text="Download/Clear" class="btn btn-danger" OnClick="btndownloadClear_Click" OnClientClick="ProgressBarShow();" Visible="false"/>
                                                    <asp:Button runat="server" ID="btnDocumnet" Text="Document" class="btn btn-danger" OnClick="btnDocumnet_Click" Visible="false" />
                                                    <asp:Button runat="server" ID="btnDo" Text="Duplicate Check" class="btn btn-danger" OnClick="btnDo_Click" Visible="false" OnClientClick="ProgressBarShow();" />
                                                </div>
                                            </div>

                                        </div>

                                        <div class="row">
                                            <asp:Label ID="lblDwnCmpltd" runat="server" Font-Bold="True" Font-Italic="True"
                                                Font-Size="Medium" ForeColor="Red"></asp:Label>
                                        </div>

                                        <asp:HiddenField ID="hfDateInterval" runat="server" />

                                    </asp:Panel>

                                    <div class="row">
                                        <div class="col-md-2" runat="server" visible="false" id="Div_Wages">
                                            <div class="form-group">
                                                <label>Wages Type</label>
                                                <asp:DropDownList runat="server" ID="ddlWages" class="form-control select2" Style="width: 100%;"
                                                    AutoPostBack="true" OnSelectedIndexChanged="ddlWages_SelectedIndexChanged">
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Token Number</label>
                                                <asp:DropDownList runat="server" ID="ddlEmpNo" class="form-control select2">
                                                </asp:DropDownList>
                                                <asp:HiddenField ID="hfFromDate" runat="server" />
                                                <asp:HiddenField ID="hfToDate" runat="server" />
                                            </div>
                                        </div>

                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>From Date</label>
                                                <asp:TextBox runat="server" ID="txtFromDate" class="form-control date_picker" AutoComplete="off"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>To Date</label>
                                                <asp:TextBox runat="server" ID="txtToDate" class="form-control date_picker" AutoComplete="off"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <br />
                                                <asp:Button ID="btnConversion" class="btn btn-success" runat="server"
                                                    Text="Convert" ValidationGroup="Validate_Field" OnClick="btnConversion_Click"
                                                    OnClientClick="ProgressBarShow();" />
                                                <asp:Button ID="btnStaffConversion" class="btn btn-success" runat="server"
                                                    Text="Staff Convert" ValidationGroup="Validate_Field" OnClick="btnStaffConversion_Click"
                                                    OnClientClick="ProgressBarShow();" />
                                                <asp:Button ID="Button1" class="btn btn-success" runat="server" Text="IDConvert" OnClick="Button1_Click" Visible="false" />
                                                <asp:Button ID="BtnCTC_Convert_All_Emp" class="btn btn-success" runat="server" Text="CTC_Convert_All_Emp" OnClick="BtnCTC_Convert_All_Emp_Click" Visible="false" />
                                            </div>
                                        </div>

                                    </div>

                                    <div class="row" runat="server" visible="false">
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <br />
                                                <asp:Button ID="btnRptDownload" class="btn btn-success" runat="server"
                                                    Text="Report Download" ValidationGroup="Validate_Field" OnClick="btnRptDownload_Click"
                                                    OnClientClick="ProgressBarShow();" />

                                            </div>
                                        </div>
                                    </div>
                                    <div id="Download_loader" style="display: none" />
                                </div>
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="btnRptDownload" />
                                <asp:PostBackTrigger ControlID="BtnCTC_Convert_All_Emp" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>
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

            $('.date_picker').datepicker({

                format: "dd/mm/yyyy",
                autoclose: true
            });


            $('.date_picker').datepicker('setStartDate', document.getElementById('<%=hfFromDate.ClientID%>').value);
            $('.date_picker').datepicker('setEndDate', document.getElementById('<%=hfToDate.ClientID%>').value);
        });
    </script>


    <script type="text/javascript">
        //On UpdatePanel Refresh
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        if (prm != null) {
            prm.add_endRequest(function (sender, e) {
                if (sender._postBackSettings.panelsToUpdate != null) {
                    $('.select2').select2();
                    $('.datepicker').datepicker({
                        format: "dd/mm/yyyy",
                        autoclose: true
                    });

                    $('.date_picker').datepicker({
                        format: "dd/mm/yyyy",
                        autoclose: true
                    });

                    $('.date_picker').datepicker('setStartDate', document.getElementById('<%=hfFromDate.ClientID%>').value);
                    $('.date_picker').datepicker('setEndDate', document.getElementById('<%=hfToDate.ClientID%>').value);
                }
            });
        };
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

</asp:Content>

