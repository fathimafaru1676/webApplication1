<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="TicketReservation.Register" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Register</title>
</head>

<body style="font-family:Arial; background-color:#e6f2ff; text-align:center;">
    <form runat="server">

        <h2 style="color:blue;">User Registration</h2>

        Username:<br />
        <asp:TextBox ID="txtUser" runat="server"></asp:TextBox><br /><br />

        Password:<br />
        <asp:TextBox ID="txtPass" runat="server" TextMode="Password"></asp:TextBox><br /><br />

        Role:<br />
        <asp:DropDownList ID="ddlRole" runat="server">
            <asp:ListItem>User</asp:ListItem>
            <asp:ListItem>Admin</asp:ListItem>
        </asp:DropDownList><br /><br />

        <asp:Button ID="btnRegister" runat="server" Text="Register" OnClick="btnRegister_Click" /><br /><br />

        <asp:Label ID="lblMsg" runat="server"></asp:Label>

    </form>
</body>
</html>