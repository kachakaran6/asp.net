<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="StudentCRUD.Default" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Student CRUD with GridView</title>
</head>
<body>
    <form id="form1" runat="server">
        <div style="font-family: Arial; padding:20px;">
            <h2>Student Registration - CRUD Example</h2>

            <!-- Input Fields -->
            First Name: <asp:TextBox ID="txtFirstName" runat="server" /><br /><br />
            Last Name: <asp:TextBox ID="txtLastName" runat="server" /><br /><br />
            DOB: <asp:TextBox ID="txtDOB" runat="server" TextMode="Date" /><br /><br />
            Email: <asp:TextBox ID="txtEmail" runat="server" /><br /><br />
            Contact: <asp:TextBox ID="txtContact" runat="server" /><br /><br />
            Gender: <asp:TextBox ID="txtGender" runat="server" /><br /><br />
            Address: <asp:TextBox ID="txtAddress" runat="server" /><br /><br />
            City: <asp:TextBox ID="txtCity" runat="server" /><br /><br />
            Pin Code: <asp:TextBox ID="txtPin" runat="server" /><br /><br />

            <asp:Button ID="btnInsert" runat="server" Text="Insert" OnClick="btnInsert_Click" />
          
            <br /><br />

            <!-- 🔎 Search Section -->
<asp:Label ID="lblSearch" runat="server" Text="Search by City: " />
<asp:TextBox ID="txtSearchCity" runat="server"></asp:TextBox>
<asp:Button ID="Button1" runat="server" Text="Search" OnClick="btnSearch_Click" />
<asp:Button ID="btnShowAll" runat="server" Text="Show All" OnClick="btnShowAll_Click" />
<br /><br />

            <!-- GridView -->
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False"
                DataKeyNames="Id" OnRowEditing="GridView1_RowEditing"
                OnRowUpdating="GridView1_RowUpdating" OnRowCancelingEdit="GridView1_RowCancelingEdit"
                OnRowDeleting="GridView1_RowDeleting"
                CssClass="table table-bordered" Width="100%">
                <Columns>
                    <asp:BoundField DataField="Id" HeaderText="ID" ReadOnly="True" />
                    <asp:BoundField DataField="FirstName" HeaderText="First Name" />
                    <asp:BoundField DataField="LastName" HeaderText="Last Name" />
                    <asp:BoundField DataField="DOB" HeaderText="Date of Birth" DataFormatString="{0:yyyy-MM-dd}" />
                    <asp:BoundField DataField="Email" HeaderText="Email" />
                    <asp:BoundField DataField="ContactNumber" HeaderText="Contact" />
                    <asp:BoundField DataField="Gender" HeaderText="Gender" />
                    <asp:BoundField DataField="Address" HeaderText="Address" />
                    <asp:BoundField DataField="City" HeaderText="City" />
                    <asp:BoundField DataField="PinCode" HeaderText="Pin Code" />
                    <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" />
                </Columns>
            </asp:GridView>

        </div>
    </form>
</body>
</html>
