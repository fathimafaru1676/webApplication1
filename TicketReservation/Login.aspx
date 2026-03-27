<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="TicketReservation.Login" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Login</title>
</head>

<body style="font-family:Arial; background-color:#e6f2ff; text-align:center;">
    <form runat="server">

        <h2 style="color:blue;">Login</h2>

        Username:<br />
        <asp:TextBox ID="txtUser" runat="server"></asp:TextBox><br /><br />

        Password:<br />
        <asp:TextBox ID="txtPass" runat="server" TextMode="Password"></asp:TextBox><br /><br />

        <asp:Button ID="btnLogin" runat="server" Text="Login" OnClick="btnLogin_Click" /><br /><br />

        <asp:Label ID="lblMsg" runat="server"></asp:Label>

    </form>
</body>
</html>