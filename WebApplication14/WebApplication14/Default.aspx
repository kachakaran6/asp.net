<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="WebApplication14._Default" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Train Management</title>
    <style> body{font-family:Segoe UI, Arial; margin:20px;} table{border-collapse:collapse;} td{padding:6px;} .msg{color:red;} </style>
</head>
<body>
    <form id="form1" runat="server">
        <h2>Train Management System</h2>
        <asp:Label ID="lblMsg" runat="server" CssClass="msg" />
        <table>
            <tr><td>Train ID:</td><td><asp:TextBox ID="txtID" runat="server" ReadOnly="true" /></td></tr>
            <tr><td>Name:</td><td><asp:TextBox ID="txtName" runat="server" /></td></tr>
            <tr><td>Type:</td><td><asp:TextBox ID="txtType" runat="server" /></td></tr>
            <tr><td>Arrival (HH:mm):</td><td><asp:TextBox ID="txtArrival" runat="server" /></td></tr>
            <tr><td>Departure (HH:mm):</td><td><asp:TextBox ID="txtDeparture" runat="server" /></td></tr>
            <tr><td>Start:</td><td><asp:TextBox ID="txtStart" runat="server" /></td></tr>
            <tr><td>End:</td><td><asp:TextBox ID="txtEnd" runat="server" /></td></tr>
            <tr><td colspan="2">
                <asp:Button ID="btnInsert" runat="server" Text="Insert" OnClick="btnInsert_Click" />
                <asp:Button ID="btnUpdate" runat="server" Text="Update" OnClick="btnUpdate_Click" />
                <asp:Button ID="btnDelete" runat="server" Text="Delete" OnClick="btnDelete_Click" />
            </td></tr>
        </table>

        <div style="margin-top:12px;">
            Search: <asp:TextBox ID="txtSearch" runat="server" />
            <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />
            <asp:Button ID="btnShow" runat="server" Text="Show All" OnClick="btnShow_Click" />
        </div>

        <br />
        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false" DataKeyNames="train_id"
            OnSelectedIndexChanged="GridView1_SelectedIndexChanged" Width="100%">
            <Columns>
                <asp:CommandField ShowSelectButton="True" />
                <asp:BoundField DataField="train_id" HeaderText="ID" ReadOnly="true" />
                <asp:BoundField DataField="train_name" HeaderText="Name" />
                <asp:BoundField DataField="train_type" HeaderText="Type" />
                <asp:BoundField DataField="arrival_time" HeaderText="Arrival" />
                <asp:BoundField DataField="departure_time" HeaderText="Departure" />
                <asp:BoundField DataField="start_location" HeaderText="Start" />
                <asp:BoundField DataField="end_location" HeaderText="End" />
            </Columns>
        </asp:GridView>
    </form>
</body>
</html>
