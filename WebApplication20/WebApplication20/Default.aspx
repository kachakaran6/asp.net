<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="XMLDemo.aspx.cs" Inherits="WebApplication20.XMLDemo" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>XML Read/Write Demo</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <h2>Read XML Data</h2>
        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="True"></asp:GridView>

        <h2>Add New Student</h2>
        ID: <asp:TextBox ID="txtId" runat="server"></asp:TextBox><br />
        Name: <asp:TextBox ID="txtName" runat="server"></asp:TextBox><br />
        Department: <asp:TextBox ID="txtDept" runat="server"></asp:TextBox><br />
        <asp:Button ID="btnAdd" runat="server" Text="Add Student" OnClick="btnAdd_Click" />
    </div>
    </form>
</body>
</html>