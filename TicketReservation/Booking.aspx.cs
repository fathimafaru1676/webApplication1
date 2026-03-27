using System;
using System.Data;
using Npgsql;

namespace TicketReservation
{
    public partial class Booking : System.Web.UI.Page
    {
        string connString = "Host=localhost;Port=5432;Database=ticketdb;Username=postgres;Password=fathima";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadTickets();
            }
        }

        protected void btnBook_Click(object sender, EventArgs e)
        {
            using (NpgsqlConnection con = new NpgsqlConnection(connString))
            {
                con.Open();

                string query = "INSERT INTO Tickets (UserId, Source, Destination, TravelDate) VALUES (@uid,@s,@d,@date)";
                NpgsqlCommand cmd = new NpgsqlCommand(query, con);

                cmd.Parameters.AddWithValue("@uid", 1);
                cmd.Parameters.AddWithValue("@s", ddlSource.SelectedValue);
                cmd.Parameters.AddWithValue("@d", ddlDestination.SelectedValue);
                cmd.Parameters.AddWithValue("@date", calDate.SelectedDate);

                cmd.ExecuteNonQuery();

                lblMsg.Text = "Ticket Booked Successfully!";
            }

            LoadTickets();
        }

        void LoadTickets()
        {
            using (NpgsqlConnection con = new NpgsqlConnection(connString))
            {
                con.Open();

                string query = "SELECT * FROM Tickets";
                NpgsqlDataAdapter da = new NpgsqlDataAdapter(query, con);
                DataTable dt = new DataTable();

                da.Fill(dt);
                GridView1.DataSource = dt;
                GridView1.DataBind();
            }
        }
    }
}