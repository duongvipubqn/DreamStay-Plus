using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using DreamStay.DAL;

namespace DreamStay.BLL
{
    public class HotelController
    {
        public static DataRow Login(string username, string password)
        {
            string hashedPw = DatabaseHelper.HashPassword(password, username);
            DataTable dt = DatabaseHelper.ExecuteQuery(
                "SELECT username, full_name, role, user_level, hotel_id FROM users WHERE username = @u AND password = @p",
                new[] { new SqlParameter("@u", username), new SqlParameter("@p", hashedPw) }
            );
            if (dt.Rows.Count == 0)
            {
                throw new Exception("Tài khoản hoặc mật khẩu không đúng!");
            }
            string hid = dt.Rows[0]["hotel_id"] != DBNull.Value ? dt.Rows[0]["hotel_id"].ToString() : null;
            DatabaseHelper.LogAction(username, "LOGIN", "users", username, null, null, hid);
            return dt.Rows[0];
        }

        public static void Register(string name, string username, string email, string phone, string password, string confirm)
        {
            name = name.Trim();
            username = username.Trim();
            email = email.Trim();
            phone = phone.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(username) ||
                string.IsNullOrEmpty(email) || string.IsNullOrEmpty(phone) ||
                string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirm))
            {
                throw new Exception("Vui lòng nhập đầy đủ thông tin!");
            }

            if (!Regex.IsMatch(email, @"^[a-zA-Z0-9_.+-]+@[a-zA-Z0-9-]+\.[a-zA-Z0-9-.]+$"))
            {
                throw new Exception("Email không đúng định dạng!");
            }

            if (!Regex.IsMatch(phone, @"^\d{9,11}$"))
            {
                throw new Exception("Số điện thoại phải chỉ chứa số và từ 9 đến 11 ký tự!");
            }

            if (password.Length < 6)
            {
                throw new Exception("Mật khẩu phải chứa ít nhất 6 ký tự!");
            }

            if (password != confirm)
            {
                throw new Exception("Mật khẩu không khớp!");
            }

            int dup = Convert.ToInt32(DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM users WHERE username = @u OR email = @e",
                new[] { new SqlParameter("@u", username), new SqlParameter("@e", email) }
            ));
            if (dup > 0)
            {
                throw new Exception("Username hoặc Email đã tồn tại!");
            }

            string hashedPw = DatabaseHelper.HashPassword(password, username);
            DatabaseHelper.ExecuteNonQuery(
                "INSERT INTO users (full_name, username, email, phone, password, role, user_level, hotel_id) VALUES (@n, @u, @e, @ph, @pw, 'user', 1, NULL)",
                new[] {
                    new SqlParameter("@n", name),
                    new SqlParameter("@u", username),
                    new SqlParameter("@e", email),
                    new SqlParameter("@ph", phone),
                    new SqlParameter("@pw", hashedPw)
                }
            );
        }

        public static void ResetPassword(string username, string email, string phone, string newPass, string confirm)
        {
            username = username.Trim();
            email = email.Trim();
            phone = phone.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(phone) || string.IsNullOrEmpty(newPass) || string.IsNullOrEmpty(confirm))
            {
                throw new Exception("Vui lòng nhập đầy đủ thông tin!");
            }

            if (newPass.Length < 6)
            {
                throw new Exception("Mật khẩu mới phải chứa ít nhất 6 ký tự!");
            }

            if (newPass != confirm)
            {
                throw new Exception("Mật khẩu mới không trùng khớp!");
            }

            DataTable dt = DatabaseHelper.ExecuteQuery(
                "SELECT email, phone FROM users WHERE username = @u",
                new[] { new SqlParameter("@u", username) }
            );
            if (dt.Rows.Count == 0)
            {
                throw new Exception("Tên đăng nhập không tồn tại!");
            }

            if (dt.Rows[0]["email"].ToString() != email || dt.Rows[0]["phone"].ToString() != phone)
            {
                throw new Exception("Thông tin xác thực (Email hoặc Số điện thoại) không khớp với tài khoản đã đăng ký!");
            }

            string hashedPw = DatabaseHelper.HashPassword(newPass, username);
            DatabaseHelper.ExecuteNonQuery(
                "UPDATE users SET password = @pw WHERE username = @u",
                new[] { new SqlParameter("@pw", hashedPw), new SqlParameter("@u", username) }
            );
        }

        public static void RegisterPartnerHotel(string ownerUsername, string hotelName, string location, string desc)
        {
            hotelName = hotelName.Trim();
            location = location.Trim();
            desc = desc.Trim();

            if (string.IsNullOrEmpty(hotelName) || string.IsNullOrEmpty(location))
            {
                throw new Exception("Vui lòng nhập tên khách sạn và địa điểm!");
            }

            int hasHotel = Convert.ToInt32(DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM hotels WHERE owner_username = @u",
                new[] { new SqlParameter("@u", ownerUsername) }
            ));
            if (hasHotel > 0)
            {
                throw new Exception("Tài khoản của bạn đã đăng ký khách sạn đối tác trước đó!");
            }

            string newHotelId = "HT_" + DateTime.Now.ToString("mmss");
            DatabaseHelper.ExecuteNonQuery(
                "INSERT INTO hotels (hotel_id, hotel_name, location, owner_username, description, status) VALUES (@hid, @name, @loc, @owner, @desc, N'Chờ duyệt')",
                new[] {
                    new SqlParameter("@hid", newHotelId),
                    new SqlParameter("@name", hotelName),
                    new SqlParameter("@loc", location),
                    new SqlParameter("@owner", ownerUsername),
                    new SqlParameter("@desc", desc)
                }
            );
        }

        public static void ApprovePartnerHotel(string hotelId, string adminUsername)
        {
            DataTable dt = DatabaseHelper.ExecuteQuery(
                "SELECT owner_username FROM hotels WHERE hotel_id = @hid",
                new[] { new SqlParameter("@hid", hotelId) }
            );
            if (dt.Rows.Count == 0) throw new Exception("Không tìm thấy khách sạn đối tác!");

            string owner = dt.Rows[0]["owner_username"].ToString();
            DatabaseHelper.ExecuteNonQuery(
                "UPDATE hotels SET status = N'Hoạt động' WHERE hotel_id = @hid",
                new[] { new SqlParameter("@hid", hotelId) }
            );

            if (!string.IsNullOrEmpty(owner))
            {
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE users SET role = 'hotel_manager', hotel_id = @hid WHERE username = @u",
                    new[] { new SqlParameter("@hid", hotelId), new SqlParameter("@u", owner) }
                );
            }
            DatabaseHelper.LogAction(adminUsername, "APPROVE_HOTEL", "hotels", hotelId);
        }

        public static void ToggleHotelStatus(string hotelId, string newStatus, string adminUsername)
        {
            DatabaseHelper.ExecuteNonQuery(
                "UPDATE hotels SET status = @st WHERE hotel_id = @hid",
                new[] { new SqlParameter("@st", newStatus), new SqlParameter("@hid", hotelId) }
            );
            DatabaseHelper.LogAction(adminUsername, "STATUS_HOTEL", "hotels", hotelId, null, newStatus);
        }

        public static void ProcessRoomBooking(string username, string fullName, int userLevel, string roomId, DateTime dIn, DateTime dOut, decimal total, string couponCode)
        {
            int stayDays = (dOut.Date - dIn.Date).Days;
            if (stayDays <= 0)
            {
                throw new Exception("Ngày trả phòng phải sau ngày nhận phòng!");
            }

            int maxDays = userLevel == 3 ? 30 : (userLevel == 2 ? 14 : 7);
            int maxRooms = userLevel == 3 ? 10 : (userLevel == 2 ? 5 : 3);
            string rankLabel = userLevel == 3 ? "Vàng" : (userLevel == 2 ? "Bạc" : "Đồng");

            if (stayDays > maxDays)
            {
                throw new Exception($"Tối đa {maxDays} ngày cho hạng {rankLabel}!");
            }

            DataTable uInfo = DatabaseHelper.ExecuteQuery(
                "SELECT email, phone FROM users WHERE username = @u",
                new[] { new SqlParameter("@u", username) }
            );
            string uEmail = uInfo.Rows.Count > 0 ? uInfo.Rows[0]["email"].ToString() : "";
            string uPhone = uInfo.Rows.Count > 0 ? uInfo.Rows[0]["phone"].ToString() : "";
            DatabaseHelper.EnsureCustomerProfile(username, fullName, uEmail, uPhone);

            int activeCount = Convert.ToInt32(DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM bookings WHERE customer_id = @cid AND status IN ('Pending', 'Confirmed', 'Stay-in')",
                new[] { new SqlParameter("@cid", username) }
            ));

            if (activeCount >= maxRooms)
            {
                throw new Exception($"Hạng {rankLabel} chỉ được đặt tối đa {maxRooms} phòng!");
            }

            if (!DatabaseHelper.IsRoomAvailable(roomId, dIn, dOut))
            {
                throw new Exception("Khoảng thời gian này đã có người đặt!");
            }

            object unitPriceObj = DatabaseHelper.ExecuteScalar(
                "SELECT price FROM rooms WHERE room_id = @rid",
                new[] { new SqlParameter("@rid", roomId) }
            );
            if (unitPriceObj == null || unitPriceObj == DBNull.Value)
            {
                throw new Exception("Không tìm thấy thông tin phòng!");
            }

            decimal serverTotal = Convert.ToDecimal(unitPriceObj) * stayDays;
            if (!string.IsNullOrEmpty(couponCode))
            {
                object discountObj = DatabaseHelper.ExecuteScalar(
                    "SELECT discount_percent FROM user_coupons WHERE username = @u AND code = @c",
                    new[] { new SqlParameter("@u", username), new SqlParameter("@c", couponCode) }
                );
                if (discountObj == null || discountObj == DBNull.Value)
                {
                    throw new Exception("Mã giảm giá không hợp lệ hoặc đã được sử dụng!");
                }
                int discountPct = Convert.ToInt32(discountObj);
                serverTotal = serverTotal - (serverTotal * (discountPct / 100m));
            }

            DatabaseHelper.ExecuteNonQuery(
                @"INSERT INTO bookings (customer_id, room_id, checkin_date, checkout_date, total_price, status)
                  VALUES (@cid, @rid, @din, @dout, @total, 'Pending')",
                new[] {
                    new SqlParameter("@cid", username),
                    new SqlParameter("@rid", roomId),
                    new SqlParameter("@din", dIn.Date),
                    new SqlParameter("@dout", dOut.Date),
                    new SqlParameter("@total", serverTotal)
                }
            );

            if (!string.IsNullOrEmpty(couponCode))
            {
                DatabaseHelper.ExecuteNonQuery(
                    "DELETE FROM user_coupons WHERE username = @u AND code = @c",
                    new[] { new SqlParameter("@u", username), new SqlParameter("@c", couponCode) }
                );
            }
        }

        private static void VerifyBookingOwnership(int bookingId, string hotelId)
        {
            int owned = Convert.ToInt32(DatabaseHelper.ExecuteScalar(
                @"SELECT COUNT(*) FROM bookings b JOIN rooms r ON b.room_id = r.room_id
                  WHERE b.id = @bid AND r.hotel_id = @hid",
                new[] { new SqlParameter("@bid", bookingId), new SqlParameter("@hid", hotelId) }
            ));
            if (owned == 0)
            {
                throw new Exception("Từ chối truy cập: Đơn đặt phòng không thuộc khách sạn của bạn!");
            }
        }

        public static void PmsConfirmBooking(int bookingId, string hotelId)
        {
            VerifyBookingOwnership(bookingId, hotelId);
            DatabaseHelper.ExecuteNonQuery(
                "UPDATE bookings SET status = 'Confirmed' WHERE id = @id",
                new[] { new SqlParameter("@id", bookingId) }
            );
        }

        public static void PmsCheckIn(int bookingId, string roomId, string hotelId)
        {
            VerifyBookingOwnership(bookingId, hotelId);
            DatabaseHelper.ExecuteNonQuery(
                "UPDATE bookings SET status = 'Stay-in' WHERE id = @id",
                new[] { new SqlParameter("@id", bookingId) }
            );
            DatabaseHelper.ExecuteNonQuery(
                "UPDATE rooms SET status = N'Đã đặt' WHERE room_id = @rid AND hotel_id = @hid",
                new[] { new SqlParameter("@rid", roomId), new SqlParameter("@hid", hotelId) }
            );
        }

        public static decimal PmsCheckOut(int bookingId, string roomId, decimal roomCharge, string hotelId)
        {
            VerifyBookingOwnership(bookingId, hotelId);

            DataTable unpaidOrders = DatabaseHelper.ExecuteQuery(
                "SELECT id, total_price FROM service_orders WHERE booking_id = @bid AND status NOT IN ('Completed', 'Cancelled')",
                new[] { new SqlParameter("@bid", bookingId) }
            );

            decimal serviceCharge = 0;
            List<int> orderIds = new List<int>();
            foreach (DataRow r in unpaidOrders.Rows)
            {
                serviceCharge += Convert.ToDecimal(r["total_price"]);
                orderIds.Add(Convert.ToInt32(r["id"]));
            }

            decimal finalBill = roomCharge + serviceCharge;

            object locObj = DatabaseHelper.ExecuteScalar(
                "SELECT location FROM rooms WHERE room_id = @rid",
                new[] { new SqlParameter("@rid", roomId) }
            );
            string loc = locObj != null ? locObj.ToString() : "Đà Nẵng";

            DatabaseHelper.ExecuteNonQuery(
                "INSERT INTO revenue_history (date, amount, location, hotel_id) VALUES (GETDATE(), @amt, @loc, @hid)",
                new[] {
                    new SqlParameter("@amt", finalBill),
                    new SqlParameter("@loc", loc),
                    new SqlParameter("@hid", hotelId)
                }
            );

            object custObj = DatabaseHelper.ExecuteScalar(
                "SELECT customer_id FROM bookings WHERE id = @id",
                new[] { new SqlParameter("@id", bookingId) }
            );
            if (custObj != null)
            {
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE customers SET total_spending = total_spending + @amt WHERE customer_id = @cid",
                    new[] { new SqlParameter("@amt", finalBill), new SqlParameter("@cid", custObj.ToString()) }
                );
            }

            DatabaseHelper.ExecuteNonQuery(
                "UPDATE bookings SET status = 'Completed' WHERE id = @id",
                new[] { new SqlParameter("@id", bookingId) }
            );
            DatabaseHelper.ExecuteNonQuery(
                "UPDATE rooms SET status = N'Đang dọn' WHERE room_id = @rid AND hotel_id = @hid",
                new[] { new SqlParameter("@rid", roomId), new SqlParameter("@hid", hotelId) }
            );

            foreach (int oid in orderIds)
            {
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE service_orders SET status = 'Completed' WHERE id = @oid",
                    new[] { new SqlParameter("@oid", oid) }
                );
            }

            return finalBill;
        }

        public static void PmsRoomCleaned(string roomId, string hotelId)
        {
            int affected = DatabaseHelper.ExecuteNonQuery(
                "UPDATE rooms SET status = N'Trống' WHERE room_id = @rid AND hotel_id = @hid",
                new[] { new SqlParameter("@rid", roomId), new SqlParameter("@hid", hotelId) }
            );
            if (affected == 0)
            {
                throw new Exception("Phòng không thuộc quyền quản lý của khách sạn bạn!");
            }
        }

        public static void PmsCancelBooking(int bookingId, string roomId, string hotelId)
        {
            VerifyBookingOwnership(bookingId, hotelId);
            DatabaseHelper.ExecuteNonQuery(
                "UPDATE bookings SET status = 'Cancelled' WHERE id = @id",
                new[] { new SqlParameter("@id", bookingId) }
            );
            DatabaseHelper.ExecuteNonQuery(
                "UPDATE rooms SET status = N'Trống' WHERE room_id = @rid AND hotel_id = @hid",
                new[] { new SqlParameter("@rid", roomId), new SqlParameter("@hid", hotelId) }
            );
        }

        public static void PlaceServiceOrder(string roomId, Dictionary<string, int> itemsQty, string itemsStr, decimal total)
        {
            DataTable dtStay = DatabaseHelper.ExecuteQuery(
                @"SELECT TOP 1 b.id AS booking_id, r.hotel_id
                  FROM bookings b JOIN rooms r ON b.room_id = r.room_id
                  WHERE b.room_id = @rid AND b.status = 'Stay-in'
                  ORDER BY b.id DESC",
                new[] { new SqlParameter("@rid", roomId) }
            );
            if (dtStay.Rows.Count == 0)
            {
                throw new Exception("Phòng này hiện không có khách lưu trú!");
            }

            int bookingId = Convert.ToInt32(dtStay.Rows[0]["booking_id"]);
            string hotelId = dtStay.Rows[0]["hotel_id"].ToString();

            using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnStr))
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    foreach (var kv in itemsQty)
                    {
                        using (SqlCommand cmdStock = new SqlCommand(
                            "UPDATE inventory SET stock = stock - @qty WHERE item_name = @name AND hotel_id = @hid AND stock >= @qty", conn, tran))
                        {
                            cmdStock.Parameters.AddWithValue("@qty", kv.Value);
                            cmdStock.Parameters.AddWithValue("@name", kv.Key);
                            cmdStock.Parameters.AddWithValue("@hid", hotelId);
                            if (cmdStock.ExecuteNonQuery() == 0)
                            {
                                throw new Exception($"Sản phẩm '{kv.Key}' tại cơ sở này không đủ tồn kho!");
                            }
                        }
                    }

                    using (SqlCommand cmdOrder = new SqlCommand(
                        "INSERT INTO service_orders (booking_id, room_id, items_detail, total_price, order_date, status) VALUES (@bid, @rid, @detail, @total, GETDATE(), N'Chờ xử lý')", conn, tran))
                    {
                        cmdOrder.Parameters.AddWithValue("@bid", bookingId);
                        cmdOrder.Parameters.AddWithValue("@rid", roomId);
                        cmdOrder.Parameters.AddWithValue("@detail", itemsStr);
                        cmdOrder.Parameters.AddWithValue("@total", total);
                        cmdOrder.ExecuteNonQuery();
                    }

                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        public static void OrderPay(int orderId, string roomId, decimal total, string hotelId)
        {
            DataTable dtRoom = DatabaseHelper.ExecuteQuery(
                "SELECT location FROM rooms WHERE room_id = @rid AND hotel_id = @hid",
                new[] { new SqlParameter("@rid", roomId), new SqlParameter("@hid", hotelId) }
            );
            if (dtRoom.Rows.Count == 0)
            {
                throw new Exception("Đơn hàng không thuộc khách sạn của bạn!");
            }

            string loc = dtRoom.Rows[0]["location"].ToString();

            DatabaseHelper.ExecuteNonQuery(
                "INSERT INTO revenue_history (date, amount, location, hotel_id) VALUES (GETDATE(), @amt, @loc, @hid)",
                new[] {
                    new SqlParameter("@amt", total),
                    new SqlParameter("@loc", loc),
                    new SqlParameter("@hid", hotelId)
                }
            );

            object guestObj = DatabaseHelper.ExecuteScalar(
                "SELECT customer_id FROM bookings WHERE room_id = @rid AND status = 'Stay-in'",
                new[] { new SqlParameter("@rid", roomId) }
            );
            if (guestObj != null)
            {
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE customers SET total_spending = total_spending + @amt WHERE customer_id = @cid",
                    new[] { new SqlParameter("@amt", total), new SqlParameter("@cid", guestObj.ToString()) }
                );
            }

            DatabaseHelper.ExecuteNonQuery(
                "UPDATE service_orders SET status = 'Completed' WHERE id = @oid",
                new[] { new SqlParameter("@oid", orderId) }
            );
        }

        public static void OrderCancel(int orderId, string itemsDetail, string hotelId)
        {
            string[] items = itemsDetail.Split(new[] { ", " }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string itemStr in items)
            {
                int idx = itemStr.LastIndexOf(" (x");
                if (idx > 0)
                {
                    string name = itemStr.Substring(0, idx);
                    int qty = int.Parse(itemStr.Substring(idx + 3).TrimEnd(')'));
                    DatabaseHelper.ExecuteNonQuery(
                        "UPDATE inventory SET stock = stock + @qty WHERE item_name = @name AND hotel_id = @hid",
                        new[] {
                            new SqlParameter("@qty", qty),
                            new SqlParameter("@name", name),
                            new SqlParameter("@hid", hotelId)
                        }
                    );
                }
            }

            DatabaseHelper.ExecuteNonQuery(
                "UPDATE service_orders SET status = 'Cancelled' WHERE id = @oid",
                new[] { new SqlParameter("@oid", orderId) }
            );
        }

        public static void RestoreLog(int logId, string currentUsername, string hotelId)
        {
            DataTable dt = DatabaseHelper.ExecuteQuery(
                "SELECT action_type, table_name, record_id, old_data, new_data FROM system_logs WHERE id = @id AND hotel_id = @hid",
                new[] { new SqlParameter("@id", logId), new SqlParameter("@hid", hotelId) }
            );
            if (dt.Rows.Count == 0) throw new Exception("Không tìm thấy nhật ký thuộc quyền quản lý của khách sạn bạn!");

            DataRow log = dt.Rows[0];
            string actionType = log["action_type"].ToString();
            string tableName = log["table_name"].ToString();
            string recordId = log["record_id"].ToString();
            string oldData = log["old_data"] != DBNull.Value ? log["old_data"].ToString() : null;
            string newData = log["new_data"] != DBNull.Value ? log["new_data"].ToString() : null;

            List<string> cols = DatabaseHelper.GetColumnNames(tableName);
            string idCol = cols[0];
            JavaScriptSerializer js = new JavaScriptSerializer();

            if (actionType == "DELETE" && oldData != null)
            {
                object[] vals = js.Deserialize<object[]>(oldData);
                List<string> paramNames = new List<string>();
                List<SqlParameter> sqlParams = new List<SqlParameter>();
                for (int i = 0; i < cols.Count; i++)
                {
                    paramNames.Add($"@p{i}");
                    sqlParams.Add(new SqlParameter($"@p{i}", vals[i] ?? DBNull.Value));
                }
                DatabaseHelper.ExecuteNonQuery(
                    $"INSERT INTO [{tableName}] ({string.Join(",", cols)}) VALUES ({string.Join(",", paramNames)})",
                    sqlParams.ToArray()
                );
                DatabaseHelper.LogAction(currentUsername, "RESTORE_INSERT", tableName, recordId, null, oldData, hotelId);
            }
            else if ((actionType == "UPDATE" || actionType == "UPDATE_CSV") && oldData != null)
            {
                object[] vals = js.Deserialize<object[]>(oldData);
                List<string> setClauses = new List<string>();
                List<SqlParameter> sqlParams = new List<SqlParameter>();
                for (int i = 1; i < cols.Count; i++)
                {
                    setClauses.Add($"[{cols[i]}] = @p{i}");
                    sqlParams.Add(new SqlParameter($"@p{i}", vals[i] ?? DBNull.Value));
                }
                sqlParams.Add(new SqlParameter("@id", recordId));
                DatabaseHelper.ExecuteNonQuery(
                    $"UPDATE [{tableName}] SET {string.Join(",", setClauses)} WHERE [{idCol}] = @id",
                    sqlParams.ToArray()
                );
                DatabaseHelper.LogAction(currentUsername, "RESTORE_UPDATE", tableName, recordId, newData, oldData, hotelId);
            }
            else if (actionType == "INSERT" || actionType == "INSERT_CSV")
            {
                DatabaseHelper.ExecuteNonQuery(
                    $"DELETE FROM [{tableName}] WHERE [{idCol}] = @id",
                    new[] { new SqlParameter("@id", recordId) }
                );
                DatabaseHelper.LogAction(currentUsername, "RESTORE_DELETE", tableName, recordId, newData, null, hotelId);
            }
            else
            {
                throw new Exception("Không thể khôi phục thao tác này!");
            }
        }
    }
}