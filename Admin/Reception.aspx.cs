using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using DreamStay.BLL;
using DreamStay.DAL;

namespace DreamStay.Admin
{
    public partial class Reception : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindData();
            }
        }

        private void BindData()
        {
            string q = txtSearch.Text.Trim();
            string sql = @"SELECT b.id, c.full_name, b.room_id, b.checkin_date, b.checkout_date, b.total_price, b.status
                           FROM bookings b
                           JOIN customers c ON b.customer_id = c.customer_id
                           WHERE b.status NOT IN ('Completed', 'Cancelled')
                             AND (c.full_name LIKE @q OR b.room_id LIKE @q OR b.status LIKE @q)
                           ORDER BY b.id DESC";
            DataTable dt = DatabaseHelper.ExecuteQuery(sql, new[] { new SqlParameter("@q", "%" + q + "%") });
            gvReception.DataSource = dt;
            gvReception.DataBind();
        }

        private void ShowAlert(string text, bool isSuccess)
        {
            lblMsg.Visible = true;
            lblMsg.Text = text;
            lblMsg.Style["background"] = isSuccess ? "rgba(46, 204, 113, 0.2)" : "rgba(231, 76, 60, 0.2)";
            lblMsg.Style["border"] = isSuccess ? "1px solid #2ecc71" : "1px solid #e74c3c";
            lblMsg.Style["color"] = isSuccess ? "#2ecc71" : "#e74c3c";
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindData();
        }

        protected void gvReception_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string hotelId = Session["HotelId"] as string ?? "";
            string[] args = e.CommandArgument.ToString().Split('|');
            int bookingId = int.Parse(args[0]);

            if (e.CommandName == "ConfirmBooking")
            {
                HotelController.PmsConfirmBooking(bookingId, hotelId);
                ShowAlert($"Đã xác nhận giữ chỗ cho đơn #{bookingId}!", true);
            }
            else if (e.CommandName == "CheckIn")
            {
                HotelController.PmsCheckIn(bookingId, args[1], hotelId);
                ShowAlert($"Khách đã nhận phòng {args[1]}!", true);
            }
            else if (e.CommandName == "CheckOut")
            {
                decimal finalBill = HotelController.PmsCheckOut(bookingId, args[1], decimal.Parse(args[2]), hotelId);
                ShowAlert($"Đã thanh toán gộp (Phòng + F&B): {finalBill:N0} VNĐ và trả phòng {args[1]}!", true);
            }
            else if (e.CommandName == "CancelBooking")
            {
                HotelController.PmsCancelBooking(bookingId, args[1], hotelId);
                ShowAlert($"Đã hủy đơn #{bookingId} và mở trống phòng {args[1]}!", true);
            }

            BindData();
        }
    }
}