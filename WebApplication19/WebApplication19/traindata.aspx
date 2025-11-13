<%@ Page Language="C#" AutoEventWireup="true" Codebehind="traindata.aspx.cs" Inherits="linqdemo.traindata" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <title>Train Management System</title>
    <style>
        body { font-family: Arial, sans-serif; margin: 20px; }
        .form-container { max-width: 600px; margin: 0 auto; }
        .form-row { margin: 10px 0; }
        .form-row label { display: inline-block; width: 100px; }
        .form-row input { width: 200px; padding: 5px; }
        .button-container { margin: 20px 0; }
        .button-container input { margin: 5px; padding: 8px 15px; }
        .grid-container { margin-top: 20px; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="form-container">
            <h2>Train Management System</h2>
            
            <div class="form-row">
                <label>Train ID:</label>
                <asp:TextBox ID="txtID" runat="server" placeholder="Auto-generated for new trains" />
            </div>
            
            <div class="form-row">
                <label>Name:</label>
                <asp:TextBox ID="txtName" runat="server" />
            </div>
            
            <div class="form-row">
                <label>Type:</label>
                <asp:TextBox ID="txtType" runat="server" />
            </div>
            
            <div class="form-row">
                <label>Arrival:</label>
                <asp:TextBox ID="txtArrival" runat="server" placeholder="HH:MM:SS" />
            </div>
            
            <div class="form-row">
                <label>Departure:</label>
                <asp:TextBox ID="txtDeparture" runat="server" placeholder="HH:MM:SS" />
            </div>
            
            <div class="form-row">
                <label>Start:</label>
                <asp:TextBox ID="txtStart" runat="server" />
            </div>
            
            <div class="form-row">
                <label>End:</label>
                <asp:TextBox ID="txtEnd" runat="server" />
            </div>

            <div class="button-container">
                <asp:Button ID="btnInsert" runat="server" Text="Insert" OnClick="btnInsert_Click" />
                <asp:Button ID="btnUpdate" runat="server" Text="Update" OnClick="btnUpdate_Click" />
                <asp:Button ID="btnDelete" runat="server" Text="Delete" OnClick="btnDelete_Click" />
                <asp:Button ID="btnShow" runat="server" Text="Show All" OnClick="btnShow_Click" />
            </div>
            
            <div class="form-row">
                <label>Search:</label>
                <asp:TextBox ID="txtSearch" runat="server" />
                <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />
            </div>

            <div class="grid-container">
                <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="true" 
                    CssClass="table" Width="100%" CellPadding="5" />
            </div>
        </div>
    </form>
</body>
</html>