using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using DreamStay.BLL;
using DreamStay.DAL;

namespace DreamStay
{
    public partial class Services : Page
    {
        private class ServiceCard
        {
            public string Name { get; set; }
            public string Desc { get; set; }
            public string ImageUrl { get; set; }
            public string Category { get; set; }
            public string PriceRange { get; set; }
        }

        private List<ServiceCard> GetAllCategories()
        {
            return new List<ServiceCard>
            {
                new ServiceCard { Name = "Rượu Vang Đỏ Cao Cấp", Desc = "Hương vị nồng nàn từ những vùng nho nổi tiếng thế giới.", ImageUrl = ResolveUrl("~/Assets/images/service-wine.png"), Category = "Đồ uống", PriceRange = "Trên 100k" },
                new ServiceCard { Name = "Bia Nhập Khẩu", Desc = "Tiger, Heineken và các dòng bia thủ công mát lạnh.", ImageUrl = ResolveUrl("~/Assets/images/service-beer.png"), Category = "Đồ uống", PriceRange = "Dưới 50k" },
                new ServiceCard { Name = "Nước Ngọt & Soda", Desc = "Coca-Cola, Pepsi và các loại nước giải khát đa dạng.", ImageUrl = ResolveUrl("~/Assets/images/service-softdrink.png"), Category = "Đồ uống", PriceRange = "Dưới 50k" },
                new ServiceCard { Name = "Champagne Sang Trọng", Desc = "Dành cho những khoảnh khắc kỷ niệm đặc biệt.", ImageUrl = ResolveUrl("~/Assets/images/service-champagne.png"), Category = "Đồ uống", PriceRange = "Trên 100k" },
                new ServiceCard { Name = "Nước Ép Trái Cây", Desc = "Nguồn vitamin tự nhiên từ trái cây tươi trong ngày.", ImageUrl = ResolveUrl("~/Assets/images/service-juice.png"), Category = "Đồ uống", PriceRange = "50k - 100k" },
                new ServiceCard { Name = "Nước Khoáng Tinh Khiết", Desc = "Sự lựa chọn thanh khiết và đảm bảo sức khỏe.", ImageUrl = ResolveUrl("~/Assets/images/service-water.png"), Category = "Đồ uống", PriceRange = "Dưới 50k" },
                new ServiceCard { Name = "Cà Phê Đặc Sản", Desc = "Pha phin truyền thống hoặc Espresso thơm nồng đánh thức mọi giác quan buổi sáng.", ImageUrl = ResolveUrl("~/Assets/images/service-coffee.png"), Category = "Đồ uống", PriceRange = "50k - 100k" },
                new ServiceCard { Name = "Trà Hoa Thượng Hạng", Desc = "Trà sen Tây Hồ, trà đào cam sả thanh khiết mang lại sự tĩnh tâm tinh tế.", ImageUrl = ResolveUrl("~/Assets/images/service-tea.png"), Category = "Đồ uống", PriceRange = "50k - 100k" },
                new ServiceCard { Name = "Bánh Ngọt Pháp", Desc = "Bánh sừng bò croissant bơ tỏi, bánh mousse mềm mịn chuẩn vị Âu.", ImageUrl = ResolveUrl("~/Assets/images/service-pastry.png"), Category = "Đồ ăn", PriceRange = "50k - 100k" }
            };
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindServices();
            }
        }

        private void BindServices()
        {
            string q = txtSearchService.Text.Trim().ToLower();
            if (q.Contains("memory"))
            {
                rptServices.DataSource = new List<ServiceCard>
                {
                    new ServiceCard
                    {
                        Name = "Ký ức",
                        Desc = "Khơi gợi những ký ức tuyệt đẹp cùng giai điệu vượt thời gian.",
                        ImageUrl = ResolveUrl("~/Assets/images/service-memory.png"),
                        Category = "Đặc biệt",
                        PriceRange = "0đ"
                    }
                };
                rptServices.DataBind();
                return;
            }

            var list = GetAllCategories().Where(s =>
                (string.IsNullOrEmpty(q) || s.Name.ToLower().Contains(q) || s.Desc.ToLower().Contains(q)) &&
                (string.IsNullOrEmpty(ddlCat.SelectedValue) || s.Category == ddlCat.SelectedValue) &&
                (string.IsNullOrEmpty(ddlPriceCat.SelectedValue) || s.PriceRange == ddlPriceCat.SelectedValue)
            ).ToList();

            rptServices.DataSource = list;
            rptServices.DataBind();
        }

        protected void btnFilterService_Click(object sender, EventArgs e)
        {
            lblServiceMsg.Visible = false;
            BindServices();
        }

        protected void rptServices_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "OpenOrder")
            {
                string catName = e.CommandArgument.ToString();
                litModalCategory.Text = catName.ToUpper();
                pnlOrderModal.Visible = true;

                if (catName == "Ký ức")
                {
                    DataTable dtGhost = new DataTable();
                    dtGhost.Columns.Add("item_name");
                    dtGhost.Columns.Add("price", typeof(decimal));
                    dtGhost.Columns.Add("stock", typeof(int));
                    dtGhost.Rows.Add("Memory Reboot", 0, 999);
                    rptOrderItems.DataSource = dtGhost;
                    rptOrderItems.DataBind();
                    pnlRoomSelect.Visible = false;
                    return;
                }

                pnlRoomSelect.Visible = true;
                DataTable dtItems = DatabaseHelper.ExecuteQuery(
                    "SELECT item_name, price, stock FROM inventory WHERE category = @cat",
                    new[] { new SqlParameter("@cat", catName) }
                );
                rptOrderItems.DataSource = dtItems;
                rptOrderItems.DataBind();

                DataTable dtRooms = DatabaseHelper.ExecuteQuery("SELECT room_id FROM rooms WHERE status = N'Đã đặt'");
                ddlOccupiedRooms.Items.Clear();
                if (dtRooms.Rows.Count == 0)
                {
                    ddlOccupiedRooms.Items.Add(new ListItem("Không có phòng đang lưu trú", ""));
                }
                else
                {
                    foreach (DataRow r in dtRooms.Rows)
                    {
                        ddlOccupiedRooms.Items.Add(new ListItem(r["room_id"].ToString(), r["room_id"].ToString()));
                    }
                }
            }
        }

        protected void btnCloseModal_Click(object sender, EventArgs e)
        {
            pnlOrderModal.Visible = false;
        }

        protected void btnConfirmOrder_Click(object sender, EventArgs e)
        {
            if (litModalCategory.Text == "KÝ ỨC")
            {
                int ghostQty = 0;
                foreach (RepeaterItem item in rptOrderItems.Items)
                {
                    TextBox txtQty = (TextBox)item.FindControl("txtQty");
                    int.TryParse(txtQty.Text, out ghostQty);
                }
                if (ghostQty <= 0)
                {
                    ShowServiceAlert("Vui lòng chọn ít nhất một món đồ!", false);
                    return;
                }
                pnlOrderModal.Visible = false;
                ScriptManager.RegisterStartupScript(this, GetType(), "MemoryEgg",
                    "if(window.playDreamStayEasterEgg){window.playDreamStayEasterEgg('/Assets/musics/Memory Reboot.mp3','Memory Reboot');}", true);
                return;
            }

            string roomId = ddlOccupiedRooms.SelectedValue;
            if (string.IsNullOrEmpty(roomId))
            {
                ShowServiceAlert("Hiện tại không có phòng nào đang có khách lưu trú!", false);
                return;
            }

            Dictionary<string, int> updates = new Dictionary<string, int>();
            List<string> details = new List<string>();
            decimal total = 0;

            foreach (RepeaterItem item in rptOrderItems.Items)
            {
                HiddenField hfName = (HiddenField)item.FindControl("hfItemName");
                HiddenField hfPrice = (HiddenField)item.FindControl("hfItemPrice");
                TextBox txtQty = (TextBox)item.FindControl("txtQty");

                int qty = 0;
                int.TryParse(txtQty.Text, out qty);
                if (qty > 0)
                {
                    string name = hfName.Value;
                    decimal price = decimal.Parse(hfPrice.Value);
                    total += qty * price;
                    updates[name] = qty;
                    details.Add($"{name} (x{qty})");
                }
            }

            if (total == 0)
            {
                ShowServiceAlert("Vui lòng chọn ít nhất một món đồ!", false);
                return;
            }

            try
            {
                HotelController.PlaceServiceOrder(roomId, updates, string.Join(", ", details), total);
                pnlOrderModal.Visible = false;
                ShowServiceAlert($"Đơn hàng giao tới phòng {roomId} đã được tiếp nhận! Tổng: {total:N0} VNĐ", true);
            }
            catch (Exception ex)
            {
                ShowServiceAlert(ex.Message, false);
            }
        }

        private void ShowServiceAlert(string msg, bool isSuccess)
        {
            lblServiceMsg.Visible = true;
            lblServiceMsg.Text = msg;
            lblServiceMsg.Style["background"] = isSuccess ? "rgba(46, 204, 113, 0.2)" : "rgba(231, 76, 60, 0.2)";
            lblServiceMsg.Style["border"] = isSuccess ? "1px solid #2ecc71" : "1px solid #e74c3c";
            lblServiceMsg.Style["color"] = isSuccess ? "#2ecc71" : "#e74c3c";
        }
    }
}