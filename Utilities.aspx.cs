using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using DreamStay.DAL;

namespace DreamStay
{
    public partial class Utilities : Page
    {
        private class UtilityItem
        {
            public string Name { get; set; }
            public string Desc { get; set; }
            public string ImageUrl { get; set; }
            public string Area { get; set; }
            public string Status { get; set; }
            public string Temp { get; set; }
        }

        private List<UtilityItem> GetAllUtilities()
        {
            return new List<UtilityItem>
            {
                new UtilityItem { Name = "Hồ Bơi Vô Cực", Desc = "Thư giãn và đắm mình trong làn nước mát với tầm nhìn bao trọn bờ biển.", ImageUrl = ResolveUrl("~/Assets/images/utility-pool.png"), Area = "Ngoài trời", Status = "Hoạt động", Temp = "Mát/Lạnh" },
                new UtilityItem { Name = "Nhà Hàng The Golden", Desc = "Khám phá tinh hoa ẩm thực Á-Âu với các món ăn từ nguyên liệu tươi ngon nhất.", ImageUrl = ResolveUrl("~/Assets/images/utility-restaurant.png"), Area = "Trong nhà", Status = "Hoạt động", Temp = "Ấm/Nóng" },
                new UtilityItem { Name = "Mộng Mơ Spa", Desc = "Tái tạo năng lượng với các liệu pháp spa và massage chuyên nghiệp.", ImageUrl = ResolveUrl("~/Assets/images/utility-spa.png"), Area = "Trong nhà", Status = "Hoạt động", Temp = "Ấm/Nóng" },
                new UtilityItem { Name = "Fitness Center", Desc = "Duy trì thói quen luyện tập với trung tâm thể hình hiện đại.", ImageUrl = ResolveUrl("~/Assets/images/utility-gym.png"), Area = "Trong nhà", Status = "Hoạt động", Temp = "Mát/Lạnh" },
                new UtilityItem { Name = "Sky Bar Tầng Thượng", Desc = "Ngắm hoàng hôn lãng mạn và thưởng thức cocktail sáng tạo.", ImageUrl = ResolveUrl("~/Assets/images/utility-skybar.png"), Area = "Ngoài trời", Status = "Hoạt động", Temp = "Mát/Lạnh" },
                new UtilityItem { Name = "Phòng Đại Tiệc", Desc = "Không gian tổ chức sự kiện lý tưởng với trang thiết bị hiện đại.", ImageUrl = ResolveUrl("~/Assets/images/utility-ballroom.png"), Area = "Trong nhà", Status = "Hoạt động", Temp = "Ấm/Nóng" },
                new UtilityItem { Name = "Sảnh Đón Hoàng Gia", Desc = "Không gian sảnh lộng lẫy tráng lệ chào đón quý khách bằng trà hoa cúc và dịch vụ concierge.", ImageUrl = ResolveUrl("~/Assets/images/utility-lobby.png"), Area = "Trong nhà", Status = "Hoạt động", Temp = "Ấm/Nóng" },
                new UtilityItem { Name = "Vườn Thượng Uyển", Desc = "Khu vườn hoàng gia xanh mướt ngập tràn kỳ hoa dị thảo, nơi dạo bước tĩnh tâm tuyệt vời.", ImageUrl = ResolveUrl("~/Assets/images/utility-garden.png"), Area = "Ngoài trời", Status = "Hoạt động", Temp = "Mát/Lạnh" },
                new UtilityItem { Name = "Bãi Biển Riêng Tư", Desc = "Bờ cát trắng mịn màng trải dài ôm lấy làn nước trong vắt, biệt lập hoàn toàn.", ImageUrl = ResolveUrl("~/Assets/images/utility-beach.png"), Area = "Ngoài trời", Status = "Hoạt động", Temp = "Mát/Lạnh" }
            };
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindUtilities();
            }
        }

        private void BindUtilities()
        {
            string q = txtSearchUtil.Text.Trim().ToLower();
            var list = GetAllUtilities().Where(u =>
                (string.IsNullOrEmpty(q) || u.Name.ToLower().Contains(q) || u.Desc.ToLower().Contains(q)) &&
                (string.IsNullOrEmpty(ddlArea.SelectedValue) || u.Area == ddlArea.SelectedValue) &&
                (string.IsNullOrEmpty(ddlUtilStatus.SelectedValue) || u.Status == ddlUtilStatus.SelectedValue) &&
                (string.IsNullOrEmpty(ddlTemp.SelectedValue) || u.Temp == ddlTemp.SelectedValue)
            ).ToList();

            rptUtilities.DataSource = list;
            rptUtilities.DataBind();
        }

        protected void btnFilterUtil_Click(object sender, EventArgs e)
        {
            lblUtilMsg.Visible = false;
            BindUtilities();
        }

        protected void rptUtilities_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "BookUtil")
            {
                if (Session["Username"] == null)
                {
                    ShowUtilAlert("Vui lòng đăng nhập để đặt chỗ tiện ích!", false);
                    return;
                }

                string username = Session["Username"].ToString();
                string utilName = e.CommandArgument.ToString();

                DatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO utility_bookings (customer_id, utility_name, booking_date, status) VALUES (@cid, @name, GETDATE(), 'Pending')",
                    new[] { new SqlParameter("@cid", username), new SqlParameter("@name", utilName) }
                );
                DatabaseHelper.LogAction(username, "INSERT", "utility_bookings", utilName, null, $"Đặt dịch vụ: {utilName}");

                ShowUtilAlert($"Đã đặt chỗ dịch vụ trải nghiệm '{utilName}' thành công! Yêu cầu đã gửi đến lễ tân.", true);
            }
        }

        private void ShowUtilAlert(string msg, bool isSuccess)
        {
            lblUtilMsg.Visible = true;
            lblUtilMsg.Text = msg;
            lblUtilMsg.Style["background"] = isSuccess ? "rgba(46, 204, 113, 0.2)" : "rgba(231, 76, 60, 0.2)";
            lblUtilMsg.Style["border"] = isSuccess ? "1px solid #2ecc71" : "1px solid #e74c3c";
            lblUtilMsg.Style["color"] = isSuccess ? "#2ecc71" : "#e74c3c";
        }
    }
}