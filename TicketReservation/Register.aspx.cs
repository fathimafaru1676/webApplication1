using System;
using Npgsql;

namespace TicketReservation
{
    public partial class Register : System.Web.UI.Page
    {
        string connString = "Host=localhost;Port=5432;Database=ticketdb;Username=postgres;Password=fathima";

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (txtUser.Text == "" || txtPass.Text == "")
            {
                lblMsg.Text = "Fill all fields!";
                return;
            }

            using (NpgsqlConnection con = new NpgsqlConnection(connString))
            {
                con.Open();

                string query = "INSERT INTO Users (Username, Password, Role) VALUES (@u,@p,@r)";
                NpgsqlCommand cmd = new NpgsqlCommand(query, con);

                cmd.Parameters.AddWithValue("@u", txtUser.Text);
                cmd.Parameters.AddWithValue("@p", txtPass.Text);
                cmd.Parameters.AddWithValue("@r", ddlRole.SelectedValue);

                cmd.ExecuteNonQuery();

                lblMsg.Text = "Registered Successfully!";
            }
        }
    }
}