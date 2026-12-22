<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="ManualAttendance.aspx.cs" Inherits="HR_Manual_Entry_ManualAttendance" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">


    <!-- begin #content -->
    <div id="content" class="content-wrapper">
        <section class="content">
            <!-- begin breadcrumb -->
            <ol class="breadcrumb pull-right">
                <li><a href="javascript:;">Manual</a></li>
                <li class="active">Manual Attendance</li>
            </ol>
            <!-- end breadcrumb -->

            <!-- begin page-header -->
            <h1 class="page-header">Manual Attendance </h1>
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
                                        <div class="row" runat="server" visible="false">
                                            <!-- begin col-4 -->
                                            <div class="form-group col-md-2">
                                                <asp:CheckBox ID="chkapproval" runat="server" Checked="true"
                                                    OnCheckedChanged="chkapproval_CheckedChanged" AutoPostBack="true" />
                                                Approval											
                                            </div>
                                            <div class="form-group col-md-2">
                                                <asp:CheckBox ID="chkPending" runat="server"
                                                    OnCheckedChanged="chkPending_CheckedChanged" AutoPostBack="true" />
                                                Pending											
                                            </div>
                                            <div class="col-md-6">
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Token No</label>
                                                    <asp:DropDownList runat="server" ID="txtExistingCode" class="form-control select2"
                                                        Style="width: 100%;" AutoPostBack="true" onchange="ProgressBarShow();"
                                                        OnSelectedIndexChanged="txtExistingCode_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                    <asp:HiddenField ID="txtMachineID" runat="server" />
                                                    <asp:HiddenField ID="hfWeekoff" runat="server" />
                                                    <asp:HiddenField ID="hfDateInterval" runat="server" />
                                                    <asp:HiddenField ID="hfDOJ" runat="server" />
                                                </div>
                                            </div>
                                            <div class="col-md-3" runat="server" visible="false">
                                                <div class="form-group">
                                                    <label>Employee Name</label>
                                                    <asp:Label runat="server" ID="txtEmpName" class="form-control" BackColor="#F3F3F3"></asp:Label>

                                                </div>
                                            </div>

                                            <div class="col-md-3" runat="server" visible="false">
                                                <div class="form-group">
                                                    <label>Department</label>
                                                    <asp:Label runat="server" ID="txtDepartment" class="form-control" BackColor="#F3F3F3"></asp:Label>
                                                </div>
                                            </div>

                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>Year</label>
                                                    <asp:DropDownList runat="server" ID="ddlYear" class="form-control select2"
                                                        Style="width: 100%;">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>Month</label>
                                                    <asp:DropDownList runat="server" ID="ddlMonth" class="form-control select2" onchange="ProgressBarShow();"
                                                        Style="width: 100%;" AutoPostBack="true" OnSelectedIndexChanged="ddlMonth_SelectedIndexChanged">
                                                        <%--<asp:ListItem Value="-Select-">-Select-</asp:ListItem>
                                                        <asp:ListItem Value="01">January</asp:ListItem>
                                                        <asp:ListItem Value="02">February</asp:ListItem>
                                                        <asp:ListItem Value="03">March</asp:ListItem>
                                                        <asp:ListItem Value="04">April</asp:ListItem>
                                                        <asp:ListItem Value="05">May</asp:ListItem>
                                                        <asp:ListItem Value="06">June</asp:ListItem>
                                                        <asp:ListItem Value="07">July</asp:ListItem>
                                                        <asp:ListItem Value="08">August</asp:ListItem>
                                                        <asp:ListItem Value="09">September</asp:ListItem>
                                                        <asp:ListItem Value="10">October</asp:ListItem>
                                                        <asp:ListItem Value="11">November</asp:ListItem>
                                                        <asp:ListItem Value="12">December</asp:ListItem>--%>
                                                    </asp:DropDownList>
                                                    <asp:HiddenField ID="hfLockFromDate" runat="server" />
                                                    <asp:HiddenField ID="hfLockToDate" runat="server" />
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-md-12">
                                                <div class="box-body no-padding">
                                                    <div class="box box-primary">
                                                        <br />
                                                        <div class="row">
                                                            <div class="col-md-12">
                                                                <asp:Label ID="lblNote" runat="server" Style="font-size: x-large; background-color: yellow; color: red; border: none"
                                                                    Text="Note : ND (No Data) *Convertion Not Properly Or No Records"></asp:Label>
                                                            </div>
                                                        </div>
                                                        <div class="row">
                                                            <div class="col-md-12">
                                                                <asp:Panel ID="Panel6" runat="server">

                                                                    <asp:Repeater ID="rptDays" runat="server" EnableViewState="false" OnItemDataBound="rptDays_OnItemDataBound">
                                                                        <HeaderTemplate>
                                                                            <table id="tblManualTable" style="border-color: black" class="table table-hover table-bordered table-striped">
                                                                                <thead>
                                                                                    <tr>
                                                                                        <th runat="server" visible="false" style="width: 350px">S.No</th>

                                                                                        <th runat="server" style="background-color: brown; border-color: black">
                                                                                            <asp:Label class="form-control" ID="thDay" Text="Day" BorderStyle="None" Width="90px"
                                                                                                Style="text-align: center; background-color: brown; font-size: large; color: antiquewhite"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label class="form-control" ID="thDay1" Text="1" BorderStyle="None" Width="70px"
                                                                                                Style="text-align: center; background-color: antiquewhite; font-size: large; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label class="form-control" ID="thDay2" Text="2" BorderStyle="None" Width="70px"
                                                                                                Style="text-align: center; background-color: antiquewhite; font-size: large; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label class="form-control" ID="thDay3" Text="3" BorderStyle="None" Width="70px"
                                                                                                Style="text-align: center; background-color: antiquewhite; font-size: large; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label class="form-control" ID="thDay4" Text="4" BorderStyle="None" Width="70px"
                                                                                                Style="text-align: center; background-color: antiquewhite; font-size: large; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label class="form-control" ID="thDay5" Text="5" BorderStyle="None" Width="70px"
                                                                                                Style="text-align: center; background-color: antiquewhite; font-size: large; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label class="form-control" ID="thDay6" Text="6" BorderStyle="None" Width="70px"
                                                                                                Style="text-align: center; background-color: antiquewhite; font-size: large; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label class="form-control" ID="thDay7" Text="7" BorderStyle="None" Width="70px"
                                                                                                Style="text-align: center; background-color: antiquewhite; font-size: large; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label class="form-control" ID="thDay8" Text="8" BorderStyle="None" Width="70px"
                                                                                                Style="text-align: center; background-color: antiquewhite; font-size: large; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label class="form-control" ID="thDay9" Text="9" BorderStyle="None" Width="70px"
                                                                                                Style="text-align: center; background-color: antiquewhite; font-size: large; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label class="form-control" ID="thDay10" Text="10" BorderStyle="None" Width="70px"
                                                                                                Style="text-align: center; background-color: antiquewhite; font-size: large; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label class="form-control" ID="thDay11" Text="11" BorderStyle="None" Width="70px"
                                                                                                Style="text-align: center; background-color: antiquewhite; font-size: large; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label class="form-control" ID="thDay12" Text="12" BorderStyle="None" Width="70px"
                                                                                                Style="text-align: center; background-color: antiquewhite; font-size: large; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label class="form-control" ID="thDay13" Text="13" BorderStyle="None" Width="70px"
                                                                                                Style="text-align: center; background-color: antiquewhite; font-size: large; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label class="form-control" ID="thDay14" Text="14" BorderStyle="None" Width="70px"
                                                                                                Style="text-align: center; background-color: antiquewhite; font-size: large; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label class="form-control" ID="thDay15" Text="15" BorderStyle="None" Width="70px"
                                                                                                Style="text-align: center; background-color: antiquewhite; font-size: large; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label class="form-control" ID="thDay16" Text="16" BorderStyle="None" Width="70px"
                                                                                                Style="text-align: center; background-color: antiquewhite; font-size: large; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label class="form-control" ID="thDay17" Text="17" BorderStyle="None" Width="70px"
                                                                                                Style="text-align: center; background-color: antiquewhite; font-size: large; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label class="form-control" ID="thDay18" Text="18" BorderStyle="None" Width="70px"
                                                                                                Style="text-align: center; background-color: antiquewhite; font-size: large; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label class="form-control" ID="thDay19" Text="19" BorderStyle="None" Width="70px"
                                                                                                Style="text-align: center; background-color: antiquewhite; font-size: large; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label class="form-control" ID="thDay20" Text="20" BorderStyle="None" Width="70px"
                                                                                                Style="text-align: center; background-color: antiquewhite; font-size: large; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label class="form-control" ID="thDay21" Text="21" BorderStyle="None" Width="70px"
                                                                                                Style="text-align: center; background-color: antiquewhite; font-size: large; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label class="form-control" ID="thDay22" Text="22" BorderStyle="None" Width="70px"
                                                                                                Style="text-align: center; background-color: antiquewhite; font-size: large; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label class="form-control" ID="thDay23" Text="23" BorderStyle="None" Width="70px"
                                                                                                Style="text-align: center; background-color: antiquewhite; font-size: large; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label class="form-control" ID="thDay24" Text="24" BorderStyle="None" Width="70px"
                                                                                                Style="text-align: center; background-color: antiquewhite; font-size: large; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label class="form-control" ID="thDay25" Text="25" BorderStyle="None" Width="70px"
                                                                                                Style="text-align: center; background-color: antiquewhite; font-size: large; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label class="form-control" ID="thDay26" Text="26" BorderStyle="None" Width="70px"
                                                                                                Style="text-align: center; background-color: antiquewhite; font-size: large; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label class="form-control" ID="thDay27" Text="27" BorderStyle="None" Width="70px"
                                                                                                Style="text-align: center; background-color: antiquewhite; font-size: large; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label class="form-control" ID="thDay28" Text="28" BorderStyle="None" Width="70px"
                                                                                                Style="text-align: center; background-color: antiquewhite; font-size: large; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th id="th29" runat="server" visible="false" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label class="form-control" ID="thDay29" Text="29" BorderStyle="None" Width="70px"
                                                                                                Style="text-align: center; background-color: antiquewhite; font-size: large; color: brown"
                                                                                                runat="server"></asp:Label></th>

                                                                                        <th id="th30" runat="server" visible="false" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label class="form-control" ID="thDay30" Text="30" BorderStyle="None" Width="70px"
                                                                                                Style="text-align: center; background-color: antiquewhite; font-size: large; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th id="th31" runat="server" visible="false" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label class="form-control" ID="thDay31" Text="31" BorderStyle="None" Width="70px"
                                                                                                Style="text-align: center; background-color: antiquewhite; font-size: large; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>
                                                                                    </tr>
                                                                                </thead>
                                                                        </HeaderTemplate>
                                                                        <ItemTemplate>
                                                                            <tr>
                                                                                <td runat="server" visible="false" style="width: 350px"><%# Eval("c")%></td>

                                                                                <td style="border-color: black; background-color: yellow; font: bold;" runat="server" id="Shift">
                                                                                    <asp:Label ID="lblShift" runat="server" Text='<%# Eval("ShiftDay")%>'
                                                                                        Style="text-align: center; font: bold; background-color: yellow; font-size: large">
                                                                                    </asp:Label>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td1">
                                                                                    <asp:LinkButton ID="lb1" runat="server" Text='<%# Eval("1")%>'
                                                                                        Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;"
                                                                                        CommandArgument="01" CommandName='<%# Eval("ShiftDay")%>'></asp:LinkButton>
                                                                                    <%--OnCommand="lb1_OnCommand" OnClientClick="ProgressBarShow();" ></asp:LinkButton>--%>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td2">
                                                                                    <asp:LinkButton ID="lb2" Style="width: 100%; font: bold; text-align: center; border: none; color: black; font-weight: 700;"
                                                                                        Text='<%# Eval("2")%>' runat="server" CommandArgument="02" CommandName='<%# Eval("ShiftDay")%>'></asp:LinkButton>
                                                                                    <%--OnCommand="lb1_OnCommand" OnClientClick="ProgressBarShow();"--%>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td3">
                                                                                    <asp:LinkButton ID="lb3" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;" runat="server" Text='<%# Eval("3")%>'
                                                                                        CommandArgument="03" CommandName='<%# Eval("ShiftDay")%>'></asp:LinkButton>
                                                                                    <%--OnCommand="lb1_OnCommand" OnClientClick="ProgressBarShow();"--%>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td4">
                                                                                    <asp:LinkButton ID="lb4" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;" runat="server" Text='<%# Eval("4")%>'
                                                                                        CommandArgument="04" CommandName='<%# Eval("ShiftDay")%>'></asp:LinkButton>
                                                                                    <%--OnClientClick="ProgressBarShow();" OnCommand="lb1_OnCommand"--%>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td5">
                                                                                    <asp:LinkButton ID="lb5" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;" runat="server" Text='<%# Eval("5")%>'
                                                                                        CommandArgument="05" CommandName='<%# Eval("ShiftDay")%>'></asp:LinkButton>
                                                                                    <%--OnClientClick="ProgressBarShow();"  OnCommand="lb1_OnCommand"--%>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td6">
                                                                                    <asp:LinkButton ID="lb6" Style="width: 100%; border: none; color: black; font-weight: 700;" runat="server" Text='<%# Eval("6")%>'
                                                                                        CommandArgument="06" CommandName='<%# Eval("ShiftDay")%>'></asp:LinkButton>
                                                                                    <%--OnClientClick="ProgressBarShow();" OnCommand="lb1_OnCommand"--%>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td7">
                                                                                    <asp:LinkButton ID="lb7" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;" runat="server" Text='<%# Eval("7")%>'
                                                                                        CommandArgument="07" CommandName='<%# Eval("ShiftDay")%>'></asp:LinkButton>
                                                                                    <%--OnClientClick="ProgressBarShow();" OnCommand="lb1_OnCommand"--%>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td8">
                                                                                    <asp:LinkButton ID="lb8" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;" runat="server" Text='<%# Eval("8")%>'
                                                                                        CommandArgument="08" CommandName='<%# Eval("ShiftDay")%>'></asp:LinkButton>
                                                                                    <%--OnClientClick="ProgressBarShow();" OnCommand="lb1_OnCommand"--%>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td9">
                                                                                    <asp:LinkButton ID="lb9" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;" runat="server" Text='<%# Eval("9")%>'
                                                                                        CommandArgument="09" CommandName='<%# Eval("ShiftDay")%>'></asp:LinkButton>
                                                                                    <%--OnClientClick="ProgressBarShow();" OnCommand="lb1_OnCommand"--%>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td10">
                                                                                    <asp:LinkButton ID="lb10" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;" runat="server" Text='<%# Eval("10")%>'
                                                                                        CommandArgument="10" CommandName='<%# Eval("ShiftDay")%>'></asp:LinkButton>
                                                                                    <%--OnClientClick="ProgressBarShow();" OnCommand="lb1_OnCommand"--%>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td11">
                                                                                    <asp:LinkButton ID="lb11" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;" runat="server" Text='<%# Eval("11")%>'
                                                                                        CommandArgument="11" CommandName='<%# Eval("ShiftDay")%>'></asp:LinkButton>
                                                                                    <%--OnClientClick="ProgressBarShow();" OnCommand="lb1_OnCommand"--%>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td12">
                                                                                    <asp:LinkButton ID="lb12" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;" runat="server" Text='<%# Eval("12")%>'
                                                                                        CommandArgument="12" CommandName='<%# Eval("ShiftDay")%>'></asp:LinkButton>
                                                                                    <%--OnCommand="lb1_OnCommand"--%>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td13">
                                                                                    <asp:LinkButton ID="lb13" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;" runat="server" Text='<%# Eval("13")%>'
                                                                                        CommandArgument="13" CommandName='<%# Eval("ShiftDay")%>'></asp:LinkButton>
                                                                                    <%--OnClientClick="ProgressBarShow();" OnCommand="lb1_OnCommand"--%>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td14">
                                                                                    <asp:LinkButton ID="lb14" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;" runat="server" Text='<%# Eval("14")%>'
                                                                                        CommandArgument="14" CommandName='<%# Eval("ShiftDay")%>'></asp:LinkButton>
                                                                                    <%--OnClientClick="ProgressBarShow();" OnCommand="lb1_OnCommand"--%>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td15">
                                                                                    <asp:LinkButton ID="lb15" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;" runat="server" Text='<%# Eval("15")%>'
                                                                                        CommandArgument="15" CommandName='<%# Eval("ShiftDay")%>'></asp:LinkButton>
                                                                                    <%--OnClientClick="ProgressBarShow();" OnCommand="lb1_OnCommand"--%>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td16">
                                                                                    <asp:LinkButton ID="lb16" runat="server" Text='<%# Eval("16")%>'
                                                                                        Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;"
                                                                                        CommandArgument="16" CommandName='<%# Eval("ShiftDay")%>'></asp:LinkButton>
                                                                                    <%-- --%>
                                                                                    <%--OnClientClick="ProgressBarShow();" OnCommand="lb1_OnCommand"--%>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td17">
                                                                                    <asp:LinkButton ID="lb17" Style="width: 100%; border: none; color: black; font-weight: 700;" runat="server" Text='<%# Eval("17")%>'
                                                                                        CommandArgument="17" CommandName='<%# Eval("ShiftDay")%>'></asp:LinkButton>
                                                                                    <%--OnClientClick="ProgressBarShow();" OnCommand="lb1_OnCommand"--%>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td18">
                                                                                    <asp:LinkButton ID="lb18" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;" runat="server" Text='<%# Eval("18")%>'
                                                                                        CommandArgument="18" CommandName='<%# Eval("ShiftDay")%>'></asp:LinkButton>
                                                                                    <%--OnClientClick="ProgressBarShow();" OnCommand="lb1_OnCommand"--%>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td19">
                                                                                    <asp:LinkButton ID="lb19" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;" runat="server" Text='<%# Eval("19")%>'
                                                                                        CommandArgument="19" CommandName='<%# Eval("ShiftDay")%>'></asp:LinkButton>
                                                                                    <%--OnClientClick="ProgressBarShow();" OnCommand="lb1_OnCommand"--%>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td20">
                                                                                    <asp:LinkButton ID="lb20" Style="width: 100%; border: none; color: black; font-weight: 700;" runat="server" Text='<%# Eval("20")%>'
                                                                                        CommandArgument="20" CommandName='<%# Eval("ShiftDay")%>'></asp:LinkButton>
                                                                                    <%--OnClientClick="ProgressBarShow();" OnCommand="lb1_OnCommand"--%>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td21">
                                                                                    <asp:LinkButton ID="lb21" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;" runat="server" Text='<%# Eval("21")%>'
                                                                                        CommandArgument="21" CommandName='<%# Eval("ShiftDay")%>'></asp:LinkButton>
                                                                                    <%--OnClientClick="ProgressBarShow();" OnCommand="lb1_OnCommand"--%>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td22">
                                                                                    <asp:LinkButton ID="lb22" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;" runat="server" Text='<%# Eval("22")%>'
                                                                                        CommandArgument="22" CommandName='<%# Eval("ShiftDay")%>'></asp:LinkButton>
                                                                                    <%--OnClientClick="ProgressBarShow();" OnCommand="lb1_OnCommand"--%>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td23">
                                                                                    <asp:LinkButton ID="lb23" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;" runat="server" Text='<%# Eval("23")%>'
                                                                                        CommandArgument="23" CommandName='<%# Eval("ShiftDay")%>'></asp:LinkButton>
                                                                                    <%--OnClientClick="ProgressBarShow();" OnCommand="lb1_OnCommand"--%>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td24">
                                                                                    <asp:LinkButton ID="lb24" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;" runat="server" Text='<%# Eval("24")%>'
                                                                                        CommandArgument="24" CommandName='<%# Eval("ShiftDay")%>'></asp:LinkButton>
                                                                                    <%--OnClientClick="ProgressBarShow();" OnCommand="lb1_OnCommand"--%>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td25">
                                                                                    <asp:LinkButton ID="lb25" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;" runat="server" Text='<%# Eval("25")%>'
                                                                                        CommandArgument="25" CommandName='<%# Eval("ShiftDay")%>'></asp:LinkButton>
                                                                                    <%--OnClientClick="ProgressBarShow();" OnCommand="lb1_OnCommand"--%>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td26">
                                                                                    <asp:LinkButton ID="lb26" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;" runat="server" Text='<%# Eval("26")%>'
                                                                                        CommandArgument="26" CommandName='<%# Eval("ShiftDay")%>'></asp:LinkButton>
                                                                                    <%--OnClientClick="ProgressBarShow();" OnCommand="lb1_OnCommand"--%>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td27">
                                                                                    <asp:LinkButton ID="lb27" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;" runat="server" Text='<%# Eval("27")%>'
                                                                                        CommandArgument="27" CommandName='<%# Eval("ShiftDay")%>'></asp:LinkButton>
                                                                                    <%--OnClientClick="ProgressBarShow();" OnCommand="lb1_OnCommand"--%>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td28">
                                                                                    <asp:LinkButton ID="lb28" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700" runat="server" Text='<%# Eval("28")%>'
                                                                                        CommandArgument="28" CommandName='<%# Eval("ShiftDay")%>'></asp:LinkButton>
                                                                                    <%--OnClientClick="ProgressBarShow();" OnCommand="lb1_OnCommand"--%>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" id="td29" runat="server" visible="false">
                                                                                    <asp:LinkButton ID="lb29" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700" runat="server" Text='<%# Eval("29")%>'
                                                                                        CommandArgument="29" CommandName='<%# Eval("ShiftDay")%>'></asp:LinkButton>
                                                                                    <%--OnClientClick="ProgressBarShow();" OnCommand="lb1_OnCommand"--%>
                                                                                </td>

                                                                                <td id="td30" style="border-color: black; text-align: center;" runat="server" visible="false">
                                                                                    <asp:LinkButton ID="lb30" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;" runat="server" Text='<%# Eval("30")%>'
                                                                                        CommandArgument="30" CommandName='<%# Eval("ShiftDay")%>'></asp:LinkButton>
                                                                                    <%--OnClientClick="ProgressBarShow();" OnCommand="lb1_OnCommand"--%>
                                                                                </td>
                                                                                <td id="td31" style="border-color: black; text-align: center;" runat="server" visible="false">
                                                                                    <asp:LinkButton ID="lb31" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;" runat="server" Text='<%# Eval("31")%>'
                                                                                        CommandArgument="31" CommandName='<%# Eval("ShiftDay")%>'></asp:LinkButton>
                                                                                    <%--OnClientClick="ProgressBarShow();" OnCommand="lb1_OnCommand"--%>
                                                                                </td>
                                                                            </tr>
                                                                        </ItemTemplate>
                                                                        <FooterTemplate></table></FooterTemplate>
                                                                    </asp:Repeater>

                                                                    <br />

                                                                    <asp:Repeater ID="RptSummary" runat="server" EnableViewState="false" Visible="true">
                                                                        <HeaderTemplate>
                                                                            <table id="tblSummary" style="border-color: black" class="table table-hover table-bordered table-striped">
                                                                                <thead>
                                                                                    <tr>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label Text="Present" BorderStyle="None" Width="70px"
                                                                                                Style="text-align: center; background-color: antiquewhite; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label Text="Half_Day/RoundOff_Day" BorderStyle="None"
                                                                                                Style="text-align: center; background-color: antiquewhite; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label Text="Weeklyoff_Present" BorderStyle="None"
                                                                                                Style="text-align: center; background-color: antiquewhite; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label Text="Ist_Shift_Days" BorderStyle="None"
                                                                                                Style="text-align: center; background-color: antiquewhite; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>
                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label Text="2nd_Shift_Days" BorderStyle="None"
                                                                                                Style="text-align: center; background-color: antiquewhite; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label Text="3rd_Shift_Days" BorderStyle="None"
                                                                                                Style="text-align: center; background-color: antiquewhite; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label Text="OnDuty" BorderStyle="None"
                                                                                                Style="text-align: center; background-color: antiquewhite; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>
                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label Text="Compensatory_Off" BorderStyle="None"
                                                                                                Style="text-align: center; background-color: antiquewhite; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label Text="Casual_Leave" BorderStyle="None"
                                                                                                Style="text-align: center; background-color: antiquewhite; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>
                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label Text="Earned_Leave" BorderStyle="None"
                                                                                                Style="text-align: center; background-color: antiquewhite; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label Text="Absent" BorderStyle="None"
                                                                                                Style="text-align: center; background-color: antiquewhite; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label Text="ESI_Leave" BorderStyle="None"
                                                                                                Style="text-align: center; background-color: antiquewhite; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label Text="Holiday" BorderStyle="None"
                                                                                                Style="text-align: center; background-color: antiquewhite; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label Text="Weekly_Off" BorderStyle="None"
                                                                                                Style="text-align: center; background-color: antiquewhite; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label Text="Permission" BorderStyle="None"
                                                                                                Style="text-align: center; background-color: antiquewhite; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label Text="Holiday_Present" BorderStyle="None"
                                                                                                Style="text-align: center; background-color: antiquewhite; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label Text="WorkOn_Holiday" BorderStyle="None"
                                                                                                Style="text-align: center; background-color: antiquewhite; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>
                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label Text="Loss_Of_Pay" BorderStyle="None"
                                                                                                Style="text-align: center; background-color: antiquewhite; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label Text="Sick_Leave" BorderStyle="None"
                                                                                                Style="text-align: center; background-color: antiquewhite; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label Text="OverTime_Hours" BorderStyle="None"
                                                                                                Style="text-align: center; background-color: antiquewhite; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>
                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label Text="Personal_Leave" BorderStyle="None"
                                                                                                Style="text-align: center; background-color: antiquewhite; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>
                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label Text="LTA_Leave" BorderStyle="None"
                                                                                                Style="text-align: center; background-color: antiquewhite; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label Text="ALW_Leave" BorderStyle="None"
                                                                                                Style="text-align: center; background-color: antiquewhite; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label Text="Lay_Off_Day" BorderStyle="None"
                                                                                                Style="text-align: center; background-color: antiquewhite; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label Text="No_Work" BorderStyle="None"
                                                                                                Style="text-align: center; background-color: antiquewhite; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label Text="Work_Hour" BorderStyle="None"
                                                                                                Style="text-align: center; background-color: antiquewhite; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                        <th runat="server" style="background-color: antiquewhite; border-color: black">
                                                                                            <asp:Label Text="Suspension_Day" BorderStyle="None"
                                                                                                Style="text-align: center; background-color: antiquewhite; color: brown"
                                                                                                runat="server"></asp:Label>
                                                                                        </th>

                                                                                    </tr>
                                                                                </thead>
                                                                        </HeaderTemplate>
                                                                        <ItemTemplate>
                                                                            <tr>


                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td3">
                                                                                    <asp:LinkButton ID="lb3" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;"
                                                                                        runat="server" Text='<%# Eval("P")%>' CommandArgument="03" CommandName='<%# Eval("P")%>'></asp:LinkButton>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td32">
                                                                                    <asp:LinkButton ID="LinkButton1" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;"
                                                                                        runat="server" Text='<%# Eval("HD_RD")%>' CommandArgument="03" CommandName='<%# Eval("HD_RD")%>'></asp:LinkButton>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td33">
                                                                                    <asp:LinkButton ID="LinkButton2" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;"
                                                                                        runat="server" Text='<%# Eval("WP")%>' CommandArgument="03" CommandName='<%# Eval("WP")%>'></asp:LinkButton>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td34">
                                                                                    <asp:LinkButton ID="LinkButton3" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;"
                                                                                        runat="server" Text='<%# Eval("FS")%>' CommandArgument="03" CommandName='<%# Eval("FS")%>'></asp:LinkButton>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td35">
                                                                                    <asp:LinkButton ID="LinkButton4" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;"
                                                                                        runat="server" Text='<%# Eval("SS")%>' CommandArgument="03" CommandName='<%# Eval("SS")%>'></asp:LinkButton>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td36">
                                                                                    <asp:LinkButton ID="LinkButton5" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;"
                                                                                        runat="server" Text='<%# Eval("TS")%>' CommandArgument="03" CommandName='<%# Eval("TS")%>'></asp:LinkButton>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td37">
                                                                                    <asp:LinkButton ID="LinkButton6" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;"
                                                                                        runat="server" Text='<%# Eval("OD")%>' CommandArgument="03" CommandName='<%# Eval("OD")%>'></asp:LinkButton>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td38">
                                                                                    <asp:LinkButton ID="LinkButton7" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;"
                                                                                        runat="server" Text='<%# Eval("CO")%>' CommandArgument="03" CommandName='<%# Eval("CO")%>'></asp:LinkButton>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td39">
                                                                                    <asp:LinkButton ID="LinkButton8" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;"
                                                                                        runat="server" Text='<%# Eval("CL")%>' CommandArgument="03" CommandName='<%# Eval("CL")%>'></asp:LinkButton>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td40">
                                                                                    <asp:LinkButton ID="LinkButton9" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;"
                                                                                        runat="server" Text='<%# Eval("EL")%>' CommandArgument="03" CommandName='<%# Eval("EL")%>'></asp:LinkButton>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td42">
                                                                                    <asp:LinkButton ID="LinkButton11" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;"
                                                                                        runat="server" Text='<%# Eval("A")%>' CommandArgument="03" CommandName='<%# Eval("A")%>'></asp:LinkButton>
                                                                                </td>


                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td41">
                                                                                    <asp:LinkButton ID="LinkButton10" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;"
                                                                                        runat="server" Text='<%# Eval("ESL")%>' CommandArgument="03" CommandName='<%# Eval("ESL")%>'></asp:LinkButton>
                                                                                </td>


                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td43">
                                                                                    <asp:LinkButton ID="LinkButton12" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;"
                                                                                        runat="server" Text='<%# Eval("H")%>' CommandArgument="03" CommandName='<%# Eval("H")%>'></asp:LinkButton>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td44">
                                                                                    <asp:LinkButton ID="LinkButton13" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;"
                                                                                        runat="server" Text='<%# Eval("WO")%>' CommandArgument="03" CommandName='<%# Eval("WO")%>'></asp:LinkButton>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td45">
                                                                                    <asp:LinkButton ID="LinkButton14" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;"
                                                                                        runat="server" Text='<%# Eval("PM")%>' CommandArgument="03" CommandName='<%# Eval("PM")%>'></asp:LinkButton>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td46">
                                                                                    <asp:LinkButton ID="LinkButton15" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;"
                                                                                        runat="server" Text='<%# Eval("HP")%>' CommandArgument="03" CommandName='<%# Eval("HP")%>'></asp:LinkButton>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td47">
                                                                                    <asp:LinkButton ID="LinkButton16" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;"
                                                                                        runat="server" Text='<%# Eval("WOH")%>' CommandArgument="03" CommandName='<%# Eval("WOH")%>'></asp:LinkButton>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td48">
                                                                                    <asp:LinkButton ID="LinkButton17" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;"
                                                                                        runat="server" Text='<%# Eval("LOP")%>' CommandArgument="03" CommandName='<%# Eval("LOP")%>'></asp:LinkButton>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td55">
                                                                                    <asp:LinkButton ID="LinkButton24" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;"
                                                                                        runat="server" Text='<%# Eval("SL")%>' CommandArgument="03" CommandName='<%# Eval("SL")%>'></asp:LinkButton>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td49">
                                                                                    <asp:LinkButton ID="LinkButton18" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;"
                                                                                        runat="server" Text='<%# Eval("OTH")%>' CommandArgument="03" CommandName='<%# Eval("OTH")%>'></asp:LinkButton>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td50">
                                                                                    <asp:LinkButton ID="LinkButton19" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;"
                                                                                        runat="server" Text='<%# Eval("PL")%>' CommandArgument="03" CommandName='<%# Eval("PL")%>'></asp:LinkButton>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td51">
                                                                                    <asp:LinkButton ID="LinkButton20" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;"
                                                                                        runat="server" Text='<%# Eval("LTA")%>' CommandArgument="03" CommandName='<%# Eval("LTA")%>'></asp:LinkButton>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td52">
                                                                                    <asp:LinkButton ID="LinkButton21" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;"
                                                                                        runat="server" Text='<%# Eval("ALW")%>' CommandArgument="03" CommandName='<%# Eval("ALW")%>'></asp:LinkButton>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td56">
                                                                                    <asp:LinkButton ID="LinkButton25" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;"
                                                                                        runat="server" Text='<%# Eval("LOD")%>' CommandArgument="03" CommandName='<%# Eval("LOD")%>'></asp:LinkButton>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td53">
                                                                                    <asp:LinkButton ID="LinkButton22" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;"
                                                                                        runat="server" Text='<%# Eval("NW")%>' CommandArgument="03" CommandName='<%# Eval("NW")%>'></asp:LinkButton>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td54">
                                                                                    <asp:LinkButton ID="LinkButton23" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;"
                                                                                        runat="server" Text='<%# Eval("WH")%>' CommandArgument="03" CommandName='<%# Eval("WH")%>'></asp:LinkButton>
                                                                                </td>

                                                                                <td style="border-color: black; text-align: center;" runat="server" id="td57">
                                                                                    <asp:LinkButton ID="LinkButton26" Style="width: 100%; text-align: center; border: none; color: black; font-weight: 700;"
                                                                                        runat="server" Text='<%# Eval("SU")%>' CommandArgument="03" CommandName='<%# Eval("SU")%>'></asp:LinkButton>
                                                                                </td>

                                                                            </tr>
                                                                        </ItemTemplate>
                                                                        <FooterTemplate></table></FooterTemplate>
                                                                    </asp:Repeater>

                                                                </asp:Panel>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <!--Grid End-->

                                        <asp:Panel runat="server" ID="pnlAttn" Visible="false">
                                            <div class="row">
                                                <div class="col-md-2">
                                                    <div class="form-group">
                                                        <label>Date Option</label>
                                                        <asp:CheckBox runat="server" ID="chkMultiDateSelect" class="form-control" BorderColor="Red" Enabled="true"
                                                            Text="Multi Date" Style="padding-right: 20px" onchange="ProgressBarShow();"
                                                            AutoPostBack="true" OnCheckedChanged="chkMultiDateSelect_CheckedChanged"></asp:CheckBox>
                                                    </div>
                                                </div>

                                                <div class="col-md-2">
                                                    <div class="form-group">
                                                        <label>Shift Type</label>
                                                        <asp:DropDownList runat="server" ID="ddlShiftType" class="form-control select2"
                                                            AutoPostBack="true" OnSelectedIndexChanged="ddlShiftType_SelectedIndexChanged">
                                                        </asp:DropDownList>
                                                        <asp:HiddenField ID="hfAddDays" runat="server" Value="0" />
                                                    </div>
                                                </div>

                                                <div class="col-md-2">
                                                    <div class="form-group">
                                                        <label>Shift Half</label>
                                                        <asp:DropDownList runat="server" ID="ddlShift" class="form-control select2" Style="width: 100%"
                                                            onchange="ProgressBarShow();"
                                                            AutoPostBack="true" OnSelectedIndexChanged="ddlShift_SelectedIndexChanged">
                                                            <asp:ListItem Value="1">First Half</asp:ListItem>
                                                            <asp:ListItem Value="2">Second Half</asp:ListItem>
                                                            <asp:ListItem Value="3">Both</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>

                                                <div class="col-md-2">
                                                    <div class="form-group">
                                                        <label>Leave Type</label>
                                                        <asp:DropDownList runat="server" ID="ddlLeaveType" class="form-control select2" Style="width: 100%"
                                                            onchange="ProgressBarShow();"
                                                            AutoPostBack="true" OnSelectedIndexChanged="ddlLeaveType_SelectedIndexChanged">
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>

                                                <div class="col-md-2">
                                                    <div class="form-group">
                                                        <label>From Date</label>
                                                        <asp:TextBox runat="server" ID="txtShiftDate" class="form-control date_picker"
                                                            AutoPostBack="true" OnTextChanged="txtShiftDate_OnTextChanged"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-md-2">
                                                    <div class="form-group">
                                                        <label>To Date</label>
                                                        <asp:TextBox runat="server" ID="txtToDate" Enabled="false" class="form-control date_picker"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-md-2">
                                                    <div class="form-group">
                                                        <label>Total Days</label>
                                                        <asp:Label runat="server" ID="lblLeaveApply" class="form-control" Text="0.5"></asp:Label>
                                                    </div>
                                                </div>

                                                <div class="col-md-2">
                                                    <div class="form-group">
                                                        <label>Available Leave</label>
                                                        <asp:Label runat="server" ID="lblAvailBal" class="form-control" Text="0"></asp:Label>
                                                    </div>
                                                </div>

                                                <div class="col-md-2">
                                                    <div class="form-group">
                                                        <asp:Label runat="server" ID="lblLeaveBalHD" Font-Bold="true" Font-Size="Medium">Leave Balance</asp:Label>
                                                        <asp:Label runat="server" ID="lblLeaveBal" class="form-control" Text="0"></asp:Label>
                                                    </div>
                                                </div>



                                                <div class="col-md-2">
                                                    <div class="form-group">
                                                        <label>ShiftWise</label>
                                                        <asp:RadioButtonList ID="RdbShiftWise" runat="server" class="form-control"
                                                            RepeatDirection="Horizontal"
                                                            OnSelectedIndexChanged="RdbShiftWise_SelectedIndexChanged" AutoPostBack="true">
                                                            <asp:ListItem Value="1" Text="Yes" style="padding-right: 40px" Selected="True"></asp:ListItem>
                                                            <asp:ListItem Value="2" Text="No"></asp:ListItem>
                                                        </asp:RadioButtonList>
                                                    </div>
                                                </div>

                                                <div class="col-md-2">
                                                    <div class="form-group">
                                                        <label class="LabelColor">From Time(24 Hrs)</label>
                                                        <asp:TextBox runat="server" ID="txtFromTime" class="form-control" Style="width: 100%;"
                                                            placeholder="HH:mm" MaxLength="5">
                                                        </asp:TextBox>
                                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterMode="ValidChars"
                                                            FilterType="Custom,Numbers" TargetControlID="txtFromTime" ValidChars="0123456789:">
                                                        </cc1:FilteredTextBoxExtender>
                                                    </div>
                                                </div>

                                                <div class="col-md-2">
                                                    <div class="form-group">
                                                        <label class="LabelColor">To Time(24 Hrs)</label>
                                                        <asp:TextBox runat="server" ID="txtToTime" class="form-control" Style="width: 100%;" MaxLength="5"
                                                            placeholder="HH:mm" AutoPostBack="true" OnTextChanged="txtToTime_TextChanged">
                                                        </asp:TextBox>
                                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterMode="ValidChars"
                                                            FilterType="Custom,Numbers" TargetControlID="txtToTime" ValidChars="0123456789:">
                                                        </cc1:FilteredTextBoxExtender>
                                                    </div>
                                                </div>

                                                <div class="col-md-2">
                                                    <div class="form-group">
                                                        <label class="LabelColor">Total Hrs. Take</label>
                                                        <asp:TextBox runat="server" ID="txtTotHr" Enabled="false" Text="0" class="form-control text">
                                                        </asp:TextBox>
                                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterMode="ValidChars"
                                                            FilterType="Custom,Numbers" TargetControlID="txtTotHr" ValidChars="0123456789.">
                                                        </cc1:FilteredTextBoxExtender>
                                                    </div>
                                                </div>

                                                <div class="col-md-2">
                                                    <div class="form-group">
                                                        <label class="LabelColor">OT Hour</label>
                                                        <asp:TextBox runat="server" ID="txtOTHour" Text="0" class="form-control text" Visible="false"
                                                            AutoComplete="off" AutoPostBack="true" OnTextChanged="txtOTHour_TextChanged">
                                                        </asp:TextBox>
                                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" FilterMode="ValidChars"
                                                            FilterType="Custom,Numbers" TargetControlID="txtOTHour" ValidChars="0123456789.">
                                                        </cc1:FilteredTextBoxExtender>
                                                    </div>
                                                </div>


                                            </div>

                                            <div class="row">
                                                <div class="col-md-4"></div>

                                                <div class="col-md-4">
                                                    <div class="form-group">
                                                        <br />
                                                        <asp:Button runat="server" ID="btnSave" Text="Save" class="btn btn-success"
                                                            OnClientClick="ProgressBarShow();" OnClick="btnSave_Click" />
                                                        <asp:Button runat="server" ID="btnClear" Text="Clear" class="btn btn-danger"
                                                            OnClick="btnClear_Click" />
                                                    </div>
                                                </div>

                                                <div class="col-md-4"></div>
                                            </div>
                                        </asp:Panel>
                                    </div>
                                    <div id="Download_loader" style="display: none" />
                                </div>


                                </div>
                            </ContentTemplate>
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

            $('.date_picker').datepicker('setStartDate', document.getElementById('<%=hfLockFromDate.ClientID%>').value);
            $('.date_picker').datepicker('setEndDate', document.getElementById('<%=hfLockToDate.ClientID%>').value);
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
                    $('.select2').select2();
                    $('.datepicker').datepicker({
                        format: "dd/mm/yyyy",
                        autoclose: true
                    });
                    //console.log("S_Date");
                    $('.date_picker').datepicker({

                        format: "dd/mm/yyyy",
                        autoclose: true
                    });


                    <%--$('.date_picker').datepicker('setStartDate', document.getElementById('<%=hfLockFromDate.ClientID%>').value);
                    $('.date_picker').datepicker('setEndDate', document.getElementById('<%=hfLockToDate.ClientID%>').value);--%>

                    //console.log("E_Date");
                }
            });
        };
    </script>


    <script type="text/javascript">
        $(document).ready(function () {

            $("#tblManualTable").DataTable({
                "destroy": true,
                "processing": true,
                "bPaginate": false,
                "bLengthChange": false,
                "bFilter": true,
                "bInfo": false,
                "bAutoWidth": false,
                "ordering": false,
                "searching": false,
                "scrollY": 250,
                "scrollX": true
            });

            //188792724


            //1887892724
            //Ramzan@12345

            $("#tblSummary").DataTable({
                "destroy": true,
                "processing": true,
                "bPaginate": false,
                "bLengthChange": false,
                "bFilter": true,
                "bInfo": false,
                "bAutoWidth": false,
                "ordering": false,
                "searching": false,
                "scrollY": 100,
                "scrollX": true
            });
        });
    </script>

    <script type="text/javascript">
        //On UpdatePanel Refresh
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        if (prm != null) {
            prm.add_endRequest(function (sender, e) {
                if (sender._postBackSettings.panelsToUpdate != null) {

                    $('.datepicker').datepicker({ format: 'dd/mm/yyyy', autoclose: true });
                    $('.date_picker').datepicker({ format: 'dd/mm/yyyy', autoclose: true });
                    $('.date_picker').datepicker('setStartDate', document.getElementById('<%=hfDOJ.ClientID%>').value);
                    $('.date_picker').datepicker('setEndDate', document.getElementById('<%=hfLockToDate.ClientID%>').value);

                    $('.select2').select2();

                    $("#tblManualTable").DataTable({
                        "destroy": true,
                        "processing": true,
                        "bPaginate": false,
                        "bLengthChange": false,
                        "bFilter": true,
                        "bInfo": false,
                        "bAutoWidth": false,
                        "ordering": false,
                        "searching": false,
                        "scrollY": 400,
                        "scrollX": true
                    });

                    $("#tblSummary").DataTable({
                        "destroy": true,
                        "processing": true,
                        "bPaginate": false,
                        "bLengthChange": false,
                        "bFilter": true,
                        "bInfo": false,
                        "bAutoWidth": false,
                        "ordering": false,
                        "searching": false,
                        "scrollY": 100,
                        "scrollX": true
                    });
                }
            });
        };
    </script>


</asp:Content>

