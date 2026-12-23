<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HR_EmployeeWiseDayAttendanceReport.aspx.cs" Inherits="HR_Reports_HR_EmployeeWiseDayAttendanceReport" %>
<%@ Register
    Assembly="CrystalDecisions.Web, Version=12.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web"
    TagPrefix="CR" %>


<!DOCTYPE html>

<html>
<head runat="server">
    <title>Report</title>
</head>

<body>
    <form id="form1" runat="server">

        <CR:CrystalReportViewer
            ID="CrystalReportViewer1"
            runat="server"
            
            AutoDataBind="true" />

    </form>
</body>
</html>

























<%--<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">

    <title>Employee Wise Day Attendance Report</title>

    <style type="text/css">
        body {
            margin: 0;
            padding: 0;
            font-family: Arial;
        }

        .report-container {
            width: 100%;
            height: 100vh;
        }
    </style>

</head>

<body>

    <form id="form1" runat="server">

        <div class="report-container">

            <CR:CrystalReportViewer
                ID="CrystalReportViewer1"
                runat="server"
                AutoDataBind="True"
                Width="100%"
                Height="900px"
                EnableDatabaseLogonPrompt="False"
                EnableParameterPrompt="False"
                ToolPanelView="None"
                HasToggleGroupTreeButton="False"
                HasToggleParameterPanelButton="False"
                HasCrystalLogo="False"
                EnableToolTips="True" />

        </div>

    </form>

</body>
</html>--%>