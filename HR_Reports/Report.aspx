<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Report.aspx.cs" Inherits="HR_Reports_Report" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register
    Assembly="CrystalDecisions.Web, Version=12.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web"
    TagPrefix="CR" %>

     


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">



    <style type="text/css">
        .CalendarCSS {
            background-color: White;
            color: Black;
            border: 1px solid #646464;
            font-size: xx-large;
            font-weight: bold;
            margin-bottom: 40px;
            margin-top: 20px;
        }
    </style>
    <script type="text/javascript">
        $(document).ready(function () {
            $('.datepicker').datepicker({
                format: "dd/mm/yyyy",
                autoclose: true
            });
            $("ul[id*=myid] li").click(function () {
                alert($(this).html()); // gets innerHTML of clicked li
                alert($(this).text()); // gets text contents of clicked li

            });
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
                    $('.datepicker').datepicker({
                        format: "dd/mm/yyyy",
                        autoclose: true
                    });

                    $('.select2').select2();
                }
            });
        };
    </script>
    <div id="content" class="content-wrapper">
        <section class="content">
            <div class="page-breadcrumb">

                <h1 class="page-header">Report</h1>
            </div>

            <div id="main-wrapper" class="container">
                <div class="row">
                    <div class="col-md-12">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>
                                <div class="col-sm-5">
                                    <div class="panel panel-white">
                                        <div class="panel panel-primary">
                                            <div class="panel-heading clearfix">
                                                <h3 class="panel-title">Report Type</h3>
                                            </div>
                                        </div>
                                        <div class="panel-body">

                                            <div>
                                                <div class="form-group col-md-6">
                                                    <label for="exampleInputName">REPORT NAME</label>
                                                    <asp:DropDownList ID="ddlRptName" runat="server" class="form-control select2" AutoPostBack="true"
                                                        OnSelectedIndexChanged="ddlRptName_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                </div>
                                                <!-- <asp:ListItem Value="6" Text="EMPLOYEE WISE DAY ATTENDANCE - BETWEEN DATES"></asp:ListItem>
                                                            <asp:ListItem Value="7" Text="DAY ATTENDANCE SUMMARY"></asp:ListItem>
                                                            <asp:ListItem Value="8" Text="EMPLOYEE MASTER"></asp:ListItem>
                                                            <asp:ListItem Value="9" Text="EMPLOYEE FULL PROFILE"></asp:ListItem>-->
                                                <div>

                                                    <asp:ListBox ID="ListRptName" runat="server" Width="346px" Height="409px"
                                                        Font-Bold="True" Font-Names="Times New Roman" Font-Size="Medium"
                                                        OnSelectedIndexChanged="ListRptName_SelectedIndexChanged" AutoPostBack="true">
                                                        <asp:ListItem></asp:ListItem>
                                                    </asp:ListBox>
                                                </div>

                                            </div>

                                        </div>
                                    </div>
                                </div>
                                <!-- col-sm-6 -->

                                <div class="col-sm-5">
                                    <div class="panel panel-white">
                                        <div class="panel panel-primary">
                                            <div class="panel-heading clearfix">
                                                <h3 class="panel-title">Report</h3>
                                            </div>
                                        </div>
                                        <div class="panel-body">
                                            <div>
                                                <asp:Label ID="RptLabel" runat="server" Font-Bold="True" Height="100%"
                                                    Width="100%" align="center">Option</asp:Label>
                                            </div>
                                            <div class="form-group row">
                                            </div>
                                            <div class="col-md-12">
                                                <div class="row">
                                                    <div class="form-group col-md-6">
                                                        <label for="exampleInputName">Division</label>
                                                        <asp:DropDownList ID="ddlDivision" runat="server"
                                                            class="form-control select2" AutoPostBack="true"
                                                            OnSelectedIndexChanged="ddlDivision_SelectedIndexChanged">
                                                        </asp:DropDownList>
                                                    </div>
                                                    <div class="form-group col-md-6">
                                                        <label for="exampleInputName">Department</label>
                                                        <asp:DropDownList ID="ddlDepartment" runat="server" class="form-control select2">
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>

                                                <div class="row">

                                                    <div class="form-group col-md-6">
                                                        <label for="exampleInputName">Employee Type</label>
                                                        <asp:DropDownList ID="ddlEmpType" runat="server" class="form-control select2"
                                                            AutoPostBack="true" OnSelectedIndexChanged="ddlEmpType_OnSelectedIndexChanged">
                                                            <asp:ListItem Value="STAFF">Staff</asp:ListItem>
                                                            <asp:ListItem Value="WORKER">Worker</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>

                                                    <div class="form-group col-md-6">
                                                        <label for="exampleInputName">Category</label>
                                                        <asp:DropDownList ID="ddlWagesType" runat="server" class="form-control select2">
                                                        </asp:DropDownList>
                                                    </div>                                                    
                                                </div>

                                                <div class="row">

                                                    <div class="col-md-6">
                                                        <div class="form-group">
                                                            <label>Token No</label>
                                                            <asp:TextBox runat="server" ID="txtTokenNo" class="form-control"
                                                                AutoPostBack="true" OnTextChanged="txtTokenNo_TextChanged"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div class="form-group col-md-6">
                                                        <label for="exampleInputName">Employee Name</label>
                                                        <asp:DropDownList ID="ddlEmpName" runat="server"
                                                            class="form-control select2"
                                                            OnSelectedIndexChanged="ddlEmpName_SelectedIndexChanged">
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>

                                                <div class="row">

                                                    <div class="form-group col-md-6">
                                                        <label for="exampleInputName">Shift</label>
                                                        <asp:DropDownList ID="ddlShift" runat="server" class="form-control select2">
                                                        </asp:DropDownList>
                                                    </div>

                                                    <div class="form-group col-md-6" runat="server" visible="false">
                                                        <label for="exampleInputName">Vehicle Type</label>
                                                        <asp:DropDownList ID="ddlVehicleType" runat="server" class="form-control select2">
                                                            <asp:ListItem Value="ALL">ALL</asp:ListItem>
                                                            <asp:ListItem Value="Company">Company</asp:ListItem>
                                                            <asp:ListItem Value="OWN">OWN</asp:ListItem>
                                                            <asp:ListItem Value="OWN Bus">OWN Bus</asp:ListItem>
                                                            <asp:ListItem Value="Private">Private</asp:ListItem>

                                                        </asp:DropDownList>
                                                    </div>
                                                    <div class="form-group col-md-6">
                                                        <label for="exampleInputName">Route No</label>
                                                        <asp:DropDownList ID="ddlRouteNo" runat="server" class="form-control select2">
                                                            <asp:ListItem Value="1" Text="- select -"></asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>

                                                </div>

                                                <div class="row">
                                                    <div class="form-group col-md-6">
                                                        <label for="exampleInputName">Shift Type</label>
                                                        <asp:DropDownList ID="ddlShiftType" runat="server" class="form-control select2">
                                                            <asp:ListItem Value="1" Text="- select -"></asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>
                                                    <div class="form-group col-md-6">
                                                        <label for="exampleInputName">Year</label>
                                                        <asp:DropDownList ID="ddlYear" runat="server" class="form-control select2">
                                                            <asp:ListItem Value="1" Text="- select -"></asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="form-group col-md-6">
                                                        <label for="exampleInputName">Type of certificate</label>
                                                        <asp:DropDownList ID="ddlTypeofCertificate" runat="server" class="form-control select2">
                                                            <asp:ListItem Value="1" Text="- select -"></asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>
                                                    <div class="form-group col-md-6">
                                                        <label for="exampleInputName">Leave Days</label>
                                                        <asp:TextBox ID="txtLLeaveDays" class="form-control col-md-6" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="form-group col-md-6">
                                                        <label for="exampleInputName">From Date</label>
                                                        <asp:TextBox runat="server" ID="txtFrmdate" class="form-control datepicker col-md-6"
                                                            placeholder="dd/MM/YYYY" AutoComplete="off"></asp:TextBox>
                                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server"
                                                            FilterMode="ValidChars"
                                                            FilterType="UppercaseLetters,LowercaseLetters,Numbers,Custom"
                                                            TargetControlID="txtFrmdate" ValidChars="0123456789/">
                                                        </cc1:FilteredTextBoxExtender>

                                                    </div>
                                                    <div class="form-group col-md-6">
                                                        <label for="exampleInputName">To Date</label>
                                                        <asp:TextBox runat="server" ID="txtTodate" class="form-control datepicker col-md-6"
                                                            placeholder="dd/MM/YYYY" AutoComplete="off"></asp:TextBox>
                                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server"
                                                            FilterMode="ValidChars"
                                                            FilterType="UppercaseLetters,LowercaseLetters,Numbers,Custom"
                                                            TargetControlID="txtTodate" ValidChars="0123456789/">
                                                        </cc1:FilteredTextBoxExtender>
                                                    </div>

                                                </div>

                                                <div class="row" runat="server" id="divPayDate">
                                                    <div class="form-group col-md-6">
                                                        <label for="exampleInputName">PayFrom Date</label>
                                                        <asp:TextBox runat="server" ID="txtpayfromdate" class="form-control datepicker col-md-6" placeholder="dd/MM/YYYY"></asp:TextBox>
                                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server"
                                                            FilterMode="ValidChars"
                                                            FilterType="UppercaseLetters,LowercaseLetters,Numbers,Custom"
                                                            TargetControlID="txtpayfromdate" ValidChars="0123456789/">
                                                        </cc1:FilteredTextBoxExtender>
                                                    </div>
                                                    <div class="form-group col-md-6">
                                                        <label for="exampleInputName">PayTo Date</label>
                                                        <asp:TextBox runat="server" ID="txtpaytodate" class="form-control datepicker col-md-6"
                                                            placeholder="dd/MM/YYYY"></asp:TextBox>
                                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server"
                                                            FilterMode="ValidChars"
                                                            FilterType="UppercaseLetters,LowercaseLetters,Numbers,Custom"
                                                            TargetControlID="txtpaytodate" ValidChars="0123456789/">
                                                        </cc1:FilteredTextBoxExtender>
                                                    </div>

                                                </div>

                                                <div class="row" runat="server" id="divLeftDate">
                                                    <div class="form-group col-md-6">
                                                        <label for="exampleInputName">Left Date</label>
                                                        <asp:TextBox runat="server" ID="txtLeft_Date" class="form-control datepicker col-md-6" placeholder="dd/MM/YYYY"></asp:TextBox>
                                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server"
                                                            FilterMode="ValidChars"
                                                            FilterType="UppercaseLetters,LowercaseLetters,Numbers,Custom"
                                                            TargetControlID="txtpaytodate" ValidChars="0123456789/">
                                                        </cc1:FilteredTextBoxExtender>
                                                    </div>
                                                    <div id="Div_Below_Hours" class="form-group col-md-3" runat="server" visible="true">
                                                        <label for="exampleInputName" visible="false">Below Hrs</label>
                                                        <asp:TextBox ID="txtbelowHrs" class="form-control col-md-6" runat="server"></asp:TextBox>
                                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server"
                                                            FilterMode="ValidChars"
                                                            FilterType="Numbers,Custom"
                                                            TargetControlID="txtbelowHrs" ValidChars="0123456789">
                                                        </cc1:FilteredTextBoxExtender>
                                                    </div>
                                                    <div id="Div_Above_Hours" class="form-group col-md-3" runat="server" visible="true">
                                                        <label for="exampleInputName" visible="false">Above Hrs</label>
                                                        <asp:TextBox ID="txtAboveHrs" class="form-control col-md-6" runat="server"></asp:TextBox>
                                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server"
                                                            FilterMode="ValidChars"
                                                            FilterType="Numbers,Custom"
                                                            TargetControlID="txtAboveHrs" ValidChars="0123456789">
                                                        </cc1:FilteredTextBoxExtender>
                                                    </div>

                                                </div>

                                                <div class="row">
                                                    <div class="form-group col-md-6" id="divPunches" runat="server">
                                                        <label for="exampleInputName">Punches</label>
                                                        <asp:DropDownList ID="ddlPunchingType" runat="server" class="form-control select2">
                                                            <asp:ListItem Value="Single Punching" Text="Single Punching"></asp:ListItem>
                                                            <asp:ListItem Value="Multiple Punching" Text="Multiple Punching"></asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="form-group col-md-3" runat="server" id="divChkNonOtherState">
                                                        <asp:CheckBox ID="ChkNonOtherState" runat="server" />
                                                        Non Other State 
                                                    </div>
                                                    <div class="form-group col-md-3" runat="server" id="divChkOtherState">
                                                        <asp:CheckBox ID="ChkOtherState" runat="server" />
                                                        Other State
                                                    </div>
                                                    <div class="form-group col-md-3" runat="server" id="divchkapproval" visible="false">
                                                        <asp:CheckBox ID="chkapproval" runat="server" Checked="true"
                                                            OnCheckedChanged="chkapproval_CheckedChanged" AutoPostBack="true" />
                                                        Approval
                                                    </div>
                                                    <div class="form-group col-md-3" runat="server" id="divchkPending" visible="false">
                                                        <asp:CheckBox ID="chkPending" runat="server"
                                                            OnCheckedChanged="chkPending_CheckedChanged" AutoPostBack="true" />
                                                        Pending
                                                    </div>

                                                </div>

                                                <div class="row">
                                                    <div class="form-group col-md-6" id="Punching_Type_DIV" runat="server">
                                                        <label for="exampleInputName">Punching Type</label>
                                                        <asp:DropDownList ID="txtPunching_Type" runat="server" class="form-control select2">
                                                            <asp:ListItem Value="Full Punching" Text="Full Punching"></asp:ListItem>
                                                            <asp:ListItem Value="Half Punching" Text="Half Punching"></asp:ListItem>
                                                            <asp:ListItem Value="Absent" Text="Absent"></asp:ListItem>
                                                            <asp:ListItem Value="IN One Punching" Text="IN One Punching"></asp:ListItem>
                                                            <asp:ListItem Value="OUT One Punching" Text="OUT One Punching"></asp:ListItem>
                                                            <asp:ListItem Value="Both One Punching" Text="Both One Punching"></asp:ListItem>
                                                            <asp:ListItem Value="Uneven Punching" Text="Uneven Punching"></asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="form-group col-md-6" runat="server" id="divtxtAppointment_No">
                                                        <label for="exampleInputName">Appointment No</label>
                                                        <asp:DropDownList ID="txtAppointment_No" runat="server" class="form-control select2">
                                                        </asp:DropDownList>
                                                    </div>
                                                    <div class="form-group col-md-6" runat="server" id="divchkBWDate_Hours">
                                                        <label for="exampleInputName">Hours Based Report </label>
                                                        <asp:CheckBox ID="chkBWDate_Hours" runat="server" class="form-control" OnCheckedChanged="chkBWDate_Hours_CheckedChanged" AutoPostBack="true" />
                                                    </div>
                                                    <div class="form-group col-md-6" runat="server" id="Between_Date_Summary_Report">
                                                        <label for="exampleInputName">Between Date Summary Report</label>
                                                        <asp:CheckBox ID="chkBetween_Date_Summary" runat="server" class="form-control" OnCheckedChanged="chkBetween_Date_Summary_CheckedChanged" AutoPostBack="true" />
                                                    </div>
                                                </div>

                                                <div class="row" runat="server" id="divBWOTRpt">
                                                    <div class="form-group col-md-6" runat="server" id="Between_Date_OT_Summary_Report">
                                                        <label for="exampleInputName">Between Date OT Report</label>
                                                        <asp:CheckBox ID="chkOT_Report" runat="server" class="form-control" OnCheckedChanged="chkOT_Report_CheckedChanged" AutoPostBack="true" />
                                                    </div>
                                                    <div class="form-group col-md-6" runat="server" id="Between_Date_Extra_Hours_Report">
                                                        <label for="exampleInputName">Between Extra Hours </label>
                                                        <asp:CheckBox ID="ChkExtrahrs" runat="server" class="form-control" OnCheckedChanged="ChkExtrahrs_CheckedChanged" AutoPostBack="true" />
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="form-group col-md-6" runat="server" id="divBWShiftRpt">
                                                        <label for="exampleInputName">Between Shift Report </label>
                                                        <asp:CheckBox ID="ChkShiftRpt" runat="server" class="form-control" OnCheckedChanged="ChkShiftRpt_CheckedChanged" AutoPostBack="true" />
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="form-group col-md-6">
                                                        <asp:DropDownList ID="ddlIsAct" Visible="false" runat="server" class="form-control col-md-6">
                                                            <asp:ListItem Value="1" Text="- select -"></asp:ListItem>
                                                            <asp:ListItem Value="2" Text="Yes"></asp:ListItem>
                                                            <asp:ListItem Value="3" Text="No"></asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>
                                                    <div class="form-group col-md-6">
                                                        <asp:DropDownList ID="ddlCategory" Visible="false" runat="server" class="form-control col-md-6">
                                                            <asp:ListItem Value="1" Text="- select -"></asp:ListItem>
                                                            <asp:ListItem Value="2" Text="STAFF"></asp:ListItem>
                                                            <asp:ListItem Value="3" Text="LABOUR"></asp:ListItem>

                                                        </asp:DropDownList>
                                                    </div>
                                                </div>

                                                <div class="row">

                                                    <div class="form-group col-md-6">
                                                        <asp:TextBox ID="txtTypeOfCertificate" Visible="false" class="form-control col-md-6"
                                                            runat="server"></asp:TextBox>
                                                    </div>

                                                    <div class="form-group col-md-6">
                                                        <asp:TextBox ID="txtleavedays" class="form-control col-md-6" Visible="false"
                                                            runat="server"></asp:TextBox>

                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="form-group col-md-6">
                                                        <asp:RadioButton ID="OTYes" runat="server" Text="Yes" Visible="false" AutoPostBack="true"
                                                            OnCheckedChanged="OTYes_CheckedChanged" />
                                                        <asp:RadioButton ID="OTNo" runat="server" Text="No" Visible="false" AutoPostBack="true"
                                                            OnCheckedChanged="OTNo_CheckedChanged" />
                                                    </div>

                                                    <div class="form-group col-md-6">
                                                        <asp:Label ID="Label1" runat="server" Text="Gender" Visible="false"></asp:Label>
                                                        <asp:RadioButton ID="RdbGendarM" runat="server" Visible="false" Text="Male" AutoPostBack="true"
                                                            OnCheckedChanged="RdbGendarM_CheckedChanged" />
                                                        <asp:RadioButton ID="RdbGendarF" runat="server" Visible="false" Text="Female" AutoPostBack="true"
                                                            OnCheckedChanged="RdbGendarF_CheckedChanged" />
                                                    </div>
                                                </div>

                                                <div class="txtcenter">
                                                    <div class="form-group row">
                                                        <asp:Button ID="btnExcel" class="btn btn-info" runat="server" Text="Excel"
                                                            OnClick="btnExcel_Click" />
                                                        <asp:Button ID="btnReport" class="btn btn-success" runat="server" Text="Report"
                                                            OnClick="btnReport_Click" />
                                                        <asp:Button ID="btnClear" class="btn btn-danger" runat="server" Text="Clear"
                                                            OnClick="btnClear_Click" />

                                                        



                                                        <asp:Button ID="btnEmployee" class="btn btn-info" runat="server"
                                                            Text="Employee" Visible="false" OnClick="btnEmployee_Click" />
                                                        <asp:Button ID="btnSendMail" class="btn btn-info" runat="server"
                                                            Text="Send To" Visible="false" OnClick="btnSendMail_Click" />

                                                        <asp:Button ID="btnSapConf" class="btn btn-primary" runat="server" 
                                                            Text="Payroll Confirmation" Visible="false" OnClick="btnSapConf_Click" />
                                                    </div>

                                                    <div class="form-group row">

                                                        <asp:Button ID="btnAttendanceDetails" Visible="false" class="btn btn-info" runat="server"
                                                            Text="Attendance Details" OnClick="btnAttendanceDetails_Click" />
                                                        <asp:Button ID="Mail" class="btn btn-info" runat="server"
                                                            Text="Mail" OnClick="Mail_Click" Visible="false" />
                                                        <asp:Button ID="deactive" class="btn btn-info" runat="server"
                                                            Text="Deactive" OnClick="deactive_Click" Visible="false" />
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>

                         
                    </div>
                </div>
            </div>
        </section>
    </div>
</asp:Content>

