using System;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using DreamStay.DAL;

namespace DreamStay.Admin
{
    public partial class Bookings : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindUtilityBookings();
            }
        }

        private void BindUtilityBookings()
        {
            gvUtilityBookings.DataSource = DatabaseHelper.ExecuteQuery("SELECT id, customer_id, utility_name, booking_date, status FROM utility_bookings ORDER BY id DESC");
            gvUtilityBookings.DataBind();
        }

        protected void gvUtilityBookings_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id = int.Parse(e.CommandArgument.ToString());
            if (e.CommandName == "Approve")
            {
                DatabaseHelper.ExecuteNonQuery("UPDATE utility_bookings SET status = 'Confirmed' WHERE id = @id", new[] { new SqlParameter("@id", id) });
            }
            else if (e.CommandName == "Complete")
            {
                DatabaseHelper.ExecuteNonQuery("UPDATE utility_bookings SET status = 'Completed' WHERE id = @id", new[] { new SqlParameter("@id", id) });
            }
            else if (e.CommandName == "Cancel")
            {
                DatabaseHelper.ExecuteNonQuery("UPDATE utility_bookings SET status = 'Cancelled' WHERE id = @id", new[] { new SqlParameter("@id", id) });
            }
            else if (e.CommandName == "DeleteRow")
            {
                DatabaseHelper.ExecuteNonQuery("DELETE FROM utility_bookings WHERE id = @id", new[] { new SqlParameter("@id", id) });
            }
            BindUtilityBookings();
        }
    }
}