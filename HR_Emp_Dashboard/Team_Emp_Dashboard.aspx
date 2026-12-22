<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Team_Emp_Dashboard.aspx.cs" Inherits="HR_Emp_Dashboard_Team_Emp_Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
        <script type="text/javascript">
        //On UpdatePanel Refresh
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        if (prm != null) {
            //alert("DatePicker");
            prm.add_endRequest(function (sender, e) {
                if (sender._postBackSettings.panelsToUpdate != null) {
                    $('.datepicker').datepicker({ format: 'dd/mm/yyyy' });
                    $('.select2').select2();
                }
            });
        };
    </script>

    <div class="content-wrapper">
        <!-- Main content -->
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">                        
                        

                        <div class="box-header with-border">
                            <h3 class="box-title"><i class="@entityIcon text-primary"></i><span>Dashboard</span></h3>                            
                        </div>

                        <div id="main-wrapper" class="container">
                            <div class="row">
                                <div class="col-md-4">
                                    <div class="form-group">
                                        <label for="exampleInputName">Employee No / Name</label>
                                        <asp:DropDownList ID="txtEmp_No_Search" runat="server" class="form-control select2" AutoPostBack="true"
                                            OnSelectedIndexChanged="txtEmp_No_Search_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        <asp:HiddenField runat="server" ID="txtCalendor_Date_Val" />
                                    </div>
                                </div>
                                <div class="col-md-2" runat="server" visible="false">
                                    <div class="form-group">
                                        <label for="exampleInputName">-</label><br />
                                        <asp:Button ID="BtnSearch" class="form-control btn btn-primary" runat="server" Text="SEARCH" OnClick="BtnSearch_Click" />                                    
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-6">
                                    <div class="box-header with-border" style="background-color:orange;font-weight:bold;">
                                        <asp:Label ID="lblTit1" runat="server" Visible="true" class="box-title">
                                        <i class="@entityIcon text-primary"></i><span>Attendance View</span></asp:Label>
                                    </div>
                                    
                                    <asp:Calendar ID="Calendar1" runat="server" BackColor="#FFFFCC" BorderColor="#FFCC66"  
                                        BorderWidth="1px" DayNameFormat="Shortest" Font-Names="Verdana" Font-Size="8pt"  
                                        ForeColor="#663399" ShowGridLines="True" OnDayRender="Calendar1_DayRender" OnSelectionChanged="Calendar1_SelectionChanged"  
                                        OnVisibleMonthChanged="Calendar1_VisibleMonthChanged">  
                                        <SelectedDayStyle BackColor="#CCCCFF" Font-Bold="True" />  
                                        <SelectorStyle BackColor="#FFCC66" />  
                                        <TodayDayStyle BackColor="#FFCC66" ForeColor="White" />  
                                        <OtherMonthDayStyle ForeColor="#CC9966" />  
                                        <NextPrevStyle Font-Size="9pt" ForeColor="#FFFFCC" />  
                                        <DayHeaderStyle BackColor="#FFCC66" Font-Bold="True" Height="1px" />  
                                        <TitleStyle BackColor="#990000" Font-Bold="True" Font-Size="9pt" ForeColor="#FFFFCC" />  
                                    </asp:Calendar> 
                                    <br />         
                                    <asp:Label ID="txtINTime_Display" style="color:black;font-weight:bold;" runat="server"></asp:Label>
                                    <br />
                                    <asp:Label ID="txtOUTTime_Display" style="color:black;font-weight:bold;" runat="server"></asp:Label>
                                    
                                </div>

                                <div class="col-sm-6">                                    
                                    <asp:Repeater ID="Repeater1" runat="server" EnableViewState="true" OnItemDataBound="Repeater1_ItemDataBound">
                                        <HeaderTemplate>
                                            <table id="example" class="table table-hover table-striped">
                                                        <thead>
                                                            <tr style="background-color:orange;">
                                                                <th colspan='2'>PERSONAL DETAILS</th>                                                                
                                                            </tr>
                                                        </thead>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <tr id="EMP_ID" runat="server">
                                                        <td><asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description") %>'></asp:Label></td>
                                                        <td><asp:Label ID="lblEmp_Value" runat="server" Text='<%# Eval("Emp_Value") %>'></asp:Label></td>
                                                        
                                                    </tr>
                                                </ItemTemplate>
                                                <FooterTemplate></table></FooterTemplate>
                                            </asp:Repeater>
                                </div>

                                <div class="col-sm-6">                                    
                                    <asp:Repeater ID="Repeater3" runat="server" EnableViewState="true"  OnItemDataBound="Repeater3_ItemDataBound">
                                        <HeaderTemplate>
                                            <table id="example" class="table table-hover table-striped">  
                                                <thead>
                                                            <tr style="background-color:orange;">
                                                                <th colspan='4'>WORKING DAYS SUMMARY DETAILS</th>                                                                
                                                            </tr>
                                                        </thead>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <tr id="EMP_SAL" runat="server">                                                        
                                                        <td><%# Eval("Desc1")%></td>
                                                        <td><%# Eval("Value1")%></td>  
                                                        <td><%# Eval("Desc2")%></td>
                                                        <td><%# Eval("Value2")%></td>
                                                    </tr>
                                                </ItemTemplate>
                                                <FooterTemplate></table></FooterTemplate>
                                            </asp:Repeater>
                                </div>
                                <div class="col-sm-6">
                                    <asp:Repeater ID="Repeater2" runat="server" EnableViewState="true" OnItemDataBound="Repeater2_ItemDataBound">
                                        <HeaderTemplate>
                                            <table id="example" class="table table-hover table-striped">
                                                        <thead>
                                                            <tr style="background-color:orange;">
                                                                <th colspan='2'>PROFESSIONAL DETAILS</th>                                                                
                                                            </tr>
                                                        </thead>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <tr id="EMP_Prof" runat="server">                                              
                                                        <td><%# Eval("Description")%></td>
                                                        <td><%# Eval("Emp_Value")%></td>                                                        
                                                    </tr>
                                                </ItemTemplate>
                                                <FooterTemplate></table></FooterTemplate>
                                            </asp:Repeater>
                                    
                                </div>
                            </div>
                        </div>

                        <div class="box-body no-padding">
                            <%-- @*<div class="mailbox-controls">
                                    <div class="text-center">
                                        <button type="button" id="btn-export-excel" class="btn btn-success btn-sm"><i class="fa fa-file-excel-o"></i></button>
                                        <button type="button" id="btn-export-pdf" class="btn btn-danger btn-sm"><i class="fa fa-file-pdf-o"></i></button>
                                        <button type="button" id="btn-export-csv" class="btn btn-primary btn-sm"><i class="fa fa-file-text-o"></i></button>
                                    </div>
                                </div>*@--%>
                            <div class="table-responsive mailbox-messages">

                                <!-- /.table -->
                            </div>
                            <!-- /.mail-box-messages -->
                        </div>
                        <!-- /.box-body -->
                        <div class="box-footer no-padding">
                        </div>
                    </div>
                    <div hidden class="callout callout-info" style="margin-bottom: 0!important;">
                        <h4><i class="fa fa-info"></i>Info:</h4>
                        <p>
                        </p>
                    </div>
                </div>
                <!-- /.col -->
            </div>
            <!-- /.row -->
        </section>
        <!-- /.content -->
    </div>



    <style>
.scroll-left {
 height: 40px;	
 overflow: hidden;
 position: relative;
 background: white;
 color: blue;
 font-weight:bold;
 border: 1px solid orange;
 font-size:20px;
}
.scroll-left p {
 position: absolute;
 width: 100%;
 height: 100%;
 margin: 0;
 line-height: 50px;
 text-align: center;
 /* Starting position */
 transform:translateX(100%);
 /* Apply animation to this element */
 animation: scroll-left 15s linear infinite;
}
/* Move it (define the animation) */
@keyframes scroll-left {
 0%   {
 transform: translateX(100%); 		
 }
 100% {
 transform: translateX(-100%); 
 }
}
</style>
</asp:Content>

