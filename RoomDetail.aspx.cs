using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using DreamStay.BLL;
using DreamStay.DAL;

namespace DreamStay
{
    public partial class RoomDetail : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string roomId = Request.QueryString["id"];
            if (string.IsNullOrEmpty(roomId))
            {
                Response.Redirect("Rooms.aspx");
                return;
            }

            if (!IsPostBack)
            {
                txtCheckIn.Text = DateTime.Today.ToString("yyyy-MM-dd");
                txtCheckOut.Text = DateTime.Today.AddDays(1).ToString("yyyy-MM-dd");
                LoadRoomDetail(roomId);
            }
        }

        private string GetImageFileName(string roomType)
        {
            switch (roomType)
            {
                case "Deluxe Hướng Biển": return "room-deluxe-ocean.png";
                case "Suite Cao Cấp": return "room-luxury-suite.png";
                case "Villa Gia Đình Cổ Điển": return "room-classic-villa.png";
                case "Standard Hướng Vườn": return "room-standard-garden.png";
                case "Presidential Suite": return "room-presidential.png";
                default: return "main-background-0.png";
            }
        }

        private void LoadRoomDetail(string roomId)
        {
            DataTable dt = DatabaseHelper.ExecuteQuery(
                @"SELECT r.room_id, r.location, r.room_type, r.capacity, r.price, r.hotel_id, ISNULL(h.hotel_name, N'DreamStay Partner') AS hotel_name
                  FROM rooms r LEFT JOIN hotels h ON r.hotel_id = h.hotel_id
                  WHERE r.room_id = @id",
                new[] { new SqlParameter("@id", roomId) }
            );
            if (dt.Rows.Count == 0)
            {
                Response.Redirect("Rooms.aspx");
                return;
            }

            DataRow r = dt.Rows[0];
            string rType = r["room_type"].ToString();
            decimal price = Convert.ToDecimal(r["price"]);

            litRoomId.Text = r["room_id"].ToString();
            litRoomType.Text = rType;
            lnkHotelChannel.Text = r["hotel_name"].ToString();
            lnkHotelChannel.NavigateUrl = "Rooms.aspx?hotel=" + r["hotel_id"].ToString();
            litLocation.Text = r["location"].ToString();
            litCapacity.Text = r["capacity"].ToString();
            litPrice.Text = string.Format("{0:N0}", price);
            imgRoom.ImageUrl = "~/Assets/images/" + GetImageFileName(rType);

            hfUnitPrice.Value = price.ToString("0");
            if (Session["ActiveCouponCode"] != null && Session["ActiveCouponDiscount"] != null)
            {
                hfCouponCode.Value = Session["ActiveCouponCode"].ToString();
                hfDiscountPct.Value = Session["ActiveCouponDiscount"].ToString();
            }

            DataTable dtBookings = DatabaseHelper.ExecuteQuery(
                "SELECT checkin_date, checkout_date, status FROM bookings WHERE room_id = @id AND status <> 'Cancelled' ORDER BY checkin_date",
                new[] { new SqlParameter("@id", roomId) }
            );
            rptSchedule.DataSource = dtBookings;
            rptSchedule.DataBind();
            lblNoSchedule.Visible = (dtBookings.Rows.Count == 0);

            bool bookedToday = false;
            DateTime today = DateTime.Today;
            foreach (DataRow b in dtBookings.Rows)
            {
                DateTime cin = Convert.ToDateTime(b["checkin_date"]).Date;
                DateTime cout = Convert.ToDateTime(b["checkout_date"]).Date;
                if (cin <= today && today < cout)
                {
                    bookedToday = true;
                    break;
                }
            }

            lblCurrentStatus.Text = bookedToday ? "Đang đặt" : "Trống";
            lblCurrentStatus.Style["color"] = bookedToday ? "#e74c3c" : "#2ecc71";
        }

        private void ShowMsg(string text, bool isSuccess)
        {
            lblBookingMsg.Visible = true;
            lblBookingMsg.Text = text;
            lblBookingMsg.Style["background"] = isSuccess ? "rgba(46, 204, 113, 0.2)" : "rgba(231, 76, 60, 0.2)";
            lblBookingMsg.Style["border"] = isSuccess ? "1px solid #2ecc71" : "1px solid #e74c3c";
            lblBookingMsg.Style["color"] = isSuccess ? "#2ecc71" : "#e74c3c";
        }

        protected void btnConfirmBooking_Click(object sender, EventArgs e)
        {
            if (Session["Username"] == null)
            {
                ShowMsg("Vui lòng đăng nhập để đặt phòng!", false);
                return;
            }

            string roomId = Request.QueryString["id"];
            DateTime dIn, dOut;
            if (!DateTime.TryParse(txtCheckIn.Text, out dIn) || !DateTime.TryParse(txtCheckOut.Text, out dOut))
            {
                ShowMsg("Ngày nhận hoặc ngày trả phòng không hợp lệ!", false);
                return;
            }

            int days = (dOut.Date - dIn.Date).Days;
            if (days <= 0)
            {
                ShowMsg("Ngày trả phòng phải sau ngày nhận phòng!", false);
                return;
            }

            decimal unitPrice = decimal.Parse(hfUnitPrice.Value);
            decimal total = days * unitPrice;

            string couponCode = Session["ActiveCouponCode"] as string;
            if (!string.IsNullOrEmpty(couponCode) && Session["ActiveCouponDiscount"] != null)
            {
                int disc = Convert.ToInt32(Session["ActiveCouponDiscount"]);
                total = total - (total * (disc / 100m));
            }

            try
            {
                string username = Session["Username"].ToString();
                string fullName = Session["FullName"].ToString();
                int userLevel = Session["UserLevel"] != null ? Convert.ToInt32(Session["UserLevel"]) : 1;

                HotelController.ProcessRoomBooking(username, fullName, userLevel, roomId, dIn, dOut, total, couponCode);

                Session.Remove("ActiveCouponCode");
                Session.Remove("ActiveCouponDiscount");
                hfCouponCode.Value = "";
                hfDiscountPct.Value = "0";

                LoadRoomDetail(roomId);
                ShowMsg($"Yêu cầu đặt phòng {roomId} đã được gửi thành công!", true);
            }
            catch (Exception ex)
            {
                ShowMsg(ex.Message, false);
            }
        }
    }
}