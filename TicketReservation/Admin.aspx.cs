using System;

namespace TicketReservation
{
    public partial class Admin : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = "Welcome Admin: " + Session["user"];
        }
    }
}