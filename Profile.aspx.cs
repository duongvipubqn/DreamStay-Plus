using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using DreamStay.BLL;
using DreamStay.DAL;

namespace DreamStay
{
    public partial class Profile : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Username"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                SetProfileTab("info");
                LoadProfileData();
            }
        }

        private void SetProfileTab(string tab)
        {
            pnlInfo.Visible = (tab == "info");
            pnlHistory.Visible = (tab == "history");
            pnlCoupons.Visible = (tab == "coupons");
            pnlPartner.Visible = (tab == "partner");

            btnTabInfo.Style["background"] = tab == "info" ? "#c5a059" : "transparent";
            btnTabInfo.Style["color"] = tab == "info" ? "#fff" : "#aaa";

            btnTabHistory.Style["background"] = tab == "history" ? "#c5a059" : "transparent";
            btnTabHistory.Style["color"] = tab == "history" ? "#fff" : "#aaa";

            btnTabCoupons.Style["background"] = tab == "coupons" ? "#c5a059" : "transparent";
            btnTabCoupons.Style["color"] = tab == "coupons" ? "#fff" : "#aaa";

            btnTabPartner.Style["background"] = tab == "partner" ? "#c5a059" : "transparent";
            btnTabPartner.Style["color"] = tab == "partner" ? "#fff" : "#aaa";
        }

        private void ShowMsg(string text, bool isSuccess)
        {
            lblProfileMsg.Visible = true;
            lblProfileMsg.Text = text;
            lblProfileMsg.Style["background"] = isSuccess ? "rgba(46, 204, 113, 0.2)" : "rgba(231, 76, 60, 0.2)";
            lblProfileMsg.Style["border"] = isSuccess ? "1px solid #2ecc71" : "1px solid #e74c3c";
            lblProfileMsg.Style["color"] = isSuccess ? "#2ecc71" : "#e74c3c";
        }

        private void LoadProfileData()
        {
            string username = Session["Username"].ToString();
            DataTable dtUser = DatabaseHelper.ExecuteQuery(
                "SELECT full_name, email, phone, role, user_level FROM users WHERE username = @u",
                new[] { new SqlParameter("@u", username) }
            );

            if (dtUser.Rows.Count > 0)
            {
                DataRow r = dtUser.Rows[0];
                litFullNameTitle.Text = r["full_name"].ToString().ToUpper();
                txtEditName.Text = r["full_name"].ToString();
                txtEditEmail.Text = r["email"].ToString();
                txtEditPhone.Text = r["phone"].ToString();

                string role = r["role"].ToString();
                litRole.Text = role == "platform_admin" ? "Quản trị Sàn" :
                               (role == "hotel_manager" ? "Quản lý Cơ sở" :
                               (role == "hotel_staff" ? "Nhân viên Cơ sở" : "Khách hàng"));

                int lvl = Convert.ToInt32(r["user_level"]);
                litRank.Text = lvl == 3 ? "Vàng" : (lvl == 2 ? "Bạc" : "Đồng");
            }

            LoadAvatar();

            DataTable dtBookings = DatabaseHelper.ExecuteQuery(
                "SELECT id, room_id, checkin_date, checkout_date, total_price, status FROM bookings WHERE customer_id = @u ORDER BY id DESC",
                new[] { new SqlParameter("@u", username) }
            );
            gvBookings.DataSource = dtBookings;
            gvBookings.DataBind();

            DataTable dtCoupons = DatabaseHelper.ExecuteQuery(
                "SELECT code, description, discount_percent FROM user_coupons WHERE username = @u",
                new[] { new SqlParameter("@u", username) }
            );
            rptCoupons.DataSource = dtCoupons;
            rptCoupons.DataBind();
            lblNoCoupon.Visible = (dtCoupons.Rows.Count == 0);

            DataTable dtPartner = DatabaseHelper.ExecuteQuery(
                "SELECT hotel_id, hotel_name, status FROM hotels WHERE owner_username = @u",
                new[] { new SqlParameter("@u", username) }
            );
            if (dtPartner.Rows.Count > 0)
            {
                pnlPartnerForm.Visible = false;
                DataRow hp = dtPartner.Rows[0];
                litPartnerStatus.Text = $"<div style='background:#131324; border:1px solid #c5a059; border-radius:12px; padding:18px; text-align:center;'>" +
                                        $"<div style='color:#c5a059; font-weight:700; font-size:16px; margin-bottom:6px;'>🏨 {hp["hotel_name"]} ({hp["hotel_id"]})</div>" +
                                        $"<div style='color:#fff; font-size:14px;'>Trạng thái hồ sơ: <strong>{hp["status"]}</strong></div></div>";
            }
            else
            {
                pnlPartnerForm.Visible = true;
                litPartnerStatus.Text = "";
            }
        }

        private void LoadAvatar()
        {
            string username = Session["Username"].ToString();
            string relPath = $"~/Assets/images/avatars/{username}.png";
            if (File.Exists(Server.MapPath(relPath)))
            {
                imgProfileAvatar.ImageUrl = relPath + "?t=" + DateTime.Now.Ticks;
            }
            else
            {
                imgProfileAvatar.ImageUrl = "~/Assets/images/default-avatar.png";
            }
        }

        protected void SwitchProfileTab_Click(object sender, EventArgs e)
        {
            lblProfileMsg.Visible = false;
            SetProfileTab(((Button)sender).CommandArgument);
        }

        protected void btnSaveProfile_Click(object sender, EventArgs e)
        {
            string username = Session["Username"].ToString();
            string newName = txtEditName.Text.Trim();
            string newEmail = txtEditEmail.Text.Trim();
            string newPhone = txtEditPhone.Text.Trim();
            string newPass = txtEditNewPass.Text;

            if (string.IsNullOrEmpty(newName) || string.IsNullOrEmpty(newEmail))
            {
                ShowMsg("Không được để trống Họ tên hoặc Email!", false);
                return;
            }

            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE users SET full_name = @n, email = @e, phone = @ph WHERE username = @u",
                    new[] {
                        new SqlParameter("@n", newName),
                        new SqlParameter("@e", newEmail),
                        new SqlParameter("@ph", newPhone),
                        new SqlParameter("@u", username)
                    }
                );

                if (!string.IsNullOrEmpty(newPass))
                {
                    if (newPass.Length < 6)
                    {
                        ShowMsg("Mật khẩu mới phải ít nhất 6 ký tự!", false);
                        return;
                    }
                    string hashed = DatabaseHelper.HashPassword(newPass, username);
                    DatabaseHelper.ExecuteNonQuery(
                        "UPDATE users SET password = @pw WHERE username = @u",
                        new[] { new SqlParameter("@pw", hashed), new SqlParameter("@u", username) }
                    );
                }

                Session["FullName"] = newName;
                LoadProfileData();
                ShowMsg("Đã cập nhật hồ sơ thành công!", true);
            }
            catch (Exception ex)
            {
                ShowMsg("Lỗi cập nhật: " + ex.Message, false);
            }
        }

        protected void btnUploadAvatar_Click(object sender, EventArgs e)
        {
            if (!fuAvatar.HasFile)
            {
                ShowMsg("Vui lòng chọn file ảnh trước khi tải lên!", false);
                return;
            }

            string ext = Path.GetExtension(fuAvatar.FileName).ToLower();
            if (ext != ".png" && ext != ".jpg" && ext != ".jpeg" && ext != ".webp")
            {
                ShowMsg("Chỉ hỗ trợ định dạng ảnh PNG, JPG, JPEG, WEBP!", false);
                return;
            }

            string username = Session["Username"].ToString();
            string dir = Server.MapPath("~/Assets/images/avatars/");
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

            fuAvatar.SaveAs(Path.Combine(dir, $"{username}.png"));
            Response.Redirect("Profile.aspx");
        }

        protected void btnDeleteAvatar_Click(object sender, EventArgs e)
        {
            string username = Session["Username"].ToString();
            string absPath = Server.MapPath($"~/Assets/images/avatars/{username}.png");
            if (File.Exists(absPath))
            {
                File.Delete(absPath);
                Response.Redirect("Profile.aspx");
            }
            else
            {
                ShowMsg("Bạn chưa có ảnh đại diện nào để xóa!", false);
            }
        }

        protected void rptCoupons_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "UseCoupon")
            {
                string[] parts = e.CommandArgument.ToString().Split('|');
                Session["ActiveCouponCode"] = parts[0];
                Session["ActiveCouponDiscount"] = int.Parse(parts[1]);
                Response.Redirect("Rooms.aspx");
            }
        }

        protected void btnRegisterPartner_Click(object sender, EventArgs e)
        {
            try
            {
                string username = Session["Username"].ToString();
                HotelController.RegisterPartnerHotel(username, txtPartnerHotelName.Text, txtPartnerLocation.Text, txtPartnerDesc.Text);
                LoadProfileData();
                ShowMsg("Đã gửi hồ sơ đăng ký khách sạn đối tác! Vui lòng chờ Quản trị Sàn xét duyệt.", true);
            }
            catch (Exception ex)
            {
                ShowMsg(ex.Message, false);
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            ScriptManager.RegisterStartupScript(this, GetType(), "LogoutReload",
                "if(window.parent && window.parent !== window){window.parent.location.href='Index.aspx';}else{window.location.href='Default.aspx';}", true);
        }
    }
}