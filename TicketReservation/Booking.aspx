<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Booking.aspx.cs" Inherits="TicketReservation.Booking" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Booking</title>
</head>

<body style="font-family:Arial; background-color:#e6f2ff; text-align:center;">
    <form runat="server">

        <h2 style="color:blue;">Ticket Booking</h2>

        Source:<br />
        <asp:DropDownList ID="ddlSource" runat="server">
            <asp:ListItem>Chennai</asp:ListItem>
            <asp:ListItem>Madurai</asp:ListItem>
            <asp:ListItem>Coimbatore</asp:ListItem>
        </asp:DropDownList><br /><br />

        Destination:<br />
        <asp:DropDownList ID="ddlDestination" runat="server">
            <asp:ListItem>Bangalore</asp:ListItem>
            <asp:ListItem>Hyderabad</asp:ListItem>
            <asp:ListItem>Delhi</asp:ListItem>
        </asp:DropDownList><br /><br />

        Travel Date:<br />
        <asp:Calendar ID="calDate" runat="server"></asp:Calendar><br /><br />

        <asp:Button ID="btnBook" runat="server" Text="Book Ticket" OnClick="btnBook_Click" /><br /><br />

        <asp:Label ID="lblMsg" runat="server"></asp:Label>

        <hr />

        <h3>Your Tickets</h3>

        <asp:GridView ID="GridView1" runat="server"></asp:GridView>

    </form>
</body>
</html>