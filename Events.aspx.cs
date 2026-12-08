using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;
using DreamStay.DAL;

namespace DreamStay
{
    public partial class Events : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                rptEvents.DataSource = new[]
                {
                    new { Title = "ĐẤU TRƯỜNG ETERNITY TACTIX", Subtitle = "⚡ SỰ KIỆN ĐẶC BIỆT ⚡", Desc = "Trải nghiệm đấu trường chiến thuật lục giác theo lượt (Hex-Grid Turn-Based) ngay tại DreamStay — chọn tướng, chế tác trang bị và so tài AI.", Icon = "⚡", IsGame = true },
                    new { Title = "GIẤC MƠ VƯỢT THỜI GIAN", Subtitle = "✨ THỬ THÁCH ✨", Desc = "Quay video trải nghiệm để nhận 03 đêm nghỉ dưỡng tại Presidential Suite trị giá 100M+.", Icon = "🏆", IsGame = false },
                    new { Title = "ĐÊM ĐIỆN ẢNH PENACONY", Subtitle = "🎬 GIẢI TRÍ 🎬", Desc = "Thưởng thức những siêu phẩm điện ảnh dưới bầu trời sao tại Sky Bar hằng đêm.", Icon = "🍿", IsGame = false },
                    new { Title = "HÓA TRANG COSPLAY", Subtitle = "🎭 LỄ HỘI 🎭", Desc = "Tham gia lễ hội hóa trang và nhận ngay voucher giảm giá 50% cho tất cả dịch vụ ăn uống.", Icon = "🎭", IsGame = false },
                    new { Title = "TIỆC TRÀ CHIỀU HOÀNG GIA", Subtitle = "🍰 THƯ THƯỞNG 🍰", Desc = "Thưởng thức set trà chiều thượng hạng cùng các loại bánh ngọt Pháp tinh tế tại sảnh đón hoàng gia.", Icon = "🍰", IsGame = false },
                    new { Title = "KHOẢNH KHẮC MỘNG MƠ SPA", Subtitle = "💆 TÁI TẠO 💆", Desc = "Liệu pháp massage đá nóng và xông hơi thảo dược giúp giải tỏa căng thẳng, phục hồi năng lượng.", Icon = "💆", IsGame = false },
                    new { Title = "HỘI NGHỊ THƯỢNG ĐỈNH", Subtitle = "💼 DOANH NHÂN 💼", Desc = "Phòng đại tiệc sang trọng hỗ trợ tối đa cho các buổi hội thảo, ký kết và gala dinner đẳng cấp.", Icon = "💼", IsGame = false },
                    new { Title = "GIAI ĐIỆU CỦA BIỂN CẢ", Subtitle = "🎵 KHÔNG GIAN 🎵", Desc = "Đêm nhạc Acoustic sống động hòa cùng tiếng sóng biển rì rào tại bãi biển riêng tư hằng đêm.", Icon = "🎸", IsGame = false },
                    new { Title = "HOÀNG HÔN RỰC RỠ", Subtitle = "🍹 CUỘC SỐNG 🍹", Desc = "Thưởng thức menu cocktail sáng tạo và ngắm nhìn hoàng hôn lộng lẫy tại Sky Bar tầng thượng.", Icon = "🍹", IsGame = false },
                    new { Title = "MỸ VỊ Á - ÂU NĂM SAO", Subtitle = "🍲 ẨM THỰC 🍲", Desc = "Khám phá hành trình ẩm thực phong phú được chuẩn bị bởi đội ngũ đầu bếp tại Nhà Hàng The Golden.", Icon = "🍲", IsGame = false },
                    new { Title = "KỶ NGUYÊN SỐ CYBERSPACE", Subtitle = "👾 KỸ THUẬT SỐ 👾", Desc = "Khai phá không gian ảo hiện đại tại resort và khám phá những bí mật kỹ thuật số ẩn giấu.", Icon = "👾", IsGame = false }
                };
                rptEvents.DataBind();
            }
        }

        private string GenerateEventVoucherCode(string title)
        {
            string noD = title.Replace("Đ", "D").Replace("đ", "d");
            string normalized = noD.Normalize(NormalizationForm.FormD);
            StringBuilder sb = new StringBuilder();
            foreach (char c in normalized)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }
            string[] words = sb.ToString().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string initials = string.Concat(words.Select(w => w[0])).ToUpper();
            initials = Regex.Replace(initials, @"[^\w]", "");
            return "EV_" + initials;
        }

        protected void rptEvents_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "JoinEvent")
            {
                if (Session["Username"] == null)
                {
                    ShowEventAlert("Vui lòng đăng nhập để đăng ký tham gia sự kiện!", false);
                    return;
                }

                string username = Session["Username"].ToString();
                string title = e.CommandArgument.ToString();
                string code = GenerateEventVoucherCode(title);

                int exists = Convert.ToInt32(DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM user_coupons WHERE username = @u AND code = @c",
                    new[] { new SqlParameter("@u", username), new SqlParameter("@c", code) }
                ));

                if (exists > 0)
                {
                    ShowEventAlert($"Bạn đã đăng ký tham gia sự kiện '{title}' trước đó rồi!", false);
                    return;
                }

                DatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO user_coupons (username, code, description, discount_percent) VALUES (@u, @c, @desc, 15)",
                    new[] {
                        new SqlParameter("@u", username),
                        new SqlParameter("@c", code),
                        new SqlParameter("@desc", $"Voucher quà tặng từ sự kiện: {title}")
                    }
                );

                ShowEventAlert($"Đăng ký thành công '{title}'! Mã giảm giá {code} (-15%) đã được gửi vào Kho Voucher của bạn!", true);
            }
        }

        private void ShowEventAlert(string msg, bool isSuccess)
        {
            lblEventMsg.Visible = true;
            lblEventMsg.Text = msg;
            lblEventMsg.Style["background"] = isSuccess ? "rgba(46, 204, 113, 0.2)" : "rgba(231, 76, 60, 0.2)";
            lblEventMsg.Style["border"] = isSuccess ? "1px solid #2ecc71" : "1px solid #e74c3c";
            lblEventMsg.Style["color"] = isSuccess ? "#2ecc71" : "#e74c3c";
        }
    }
}