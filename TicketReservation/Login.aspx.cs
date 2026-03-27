using System;
using Npgsql;

namespace TicketReservation
{
    public partial class Login : System.Web.UI.Page
    {
        string connString = "Host=localhost;Port=5432;Database=ticketdb;Username=postgres;Password=fathima";

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            using (NpgsqlConnection con = new NpgsqlConnection(connString))
            {
                con.Open();

                string query = "SELECT Role FROM Users WHERE LOWER(Username)=LOWER(@u) AND Password=@p";
                NpgsqlCommand cmd = new NpgsqlCommand(query, con);

                cmd.Parameters.AddWithValue("@u", txtUser.Text);
                cmd.Parameters.AddWithValue("@p", txtPass.Text);

                object role = cmd.ExecuteScalar();

                if (role != null)
                {
                    string userRole = role.ToString().ToLower();

                    Session["user"] = txtUser.Text;

                    if (userRole == "admin")
                        Response.Redirect("Admin.aspx");
                    else
                        Response.Redirect("Booking.aspx");
                }
                else
                {
                    lblMsg.Text = "Invalid Login!";
                }
            }
        }
    }
}