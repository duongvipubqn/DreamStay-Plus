using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using DreamStay.BLL;
using DreamStay.DAL;

namespace DreamStay.Admin
{
    public partial class Orders : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindOrders();
            }
        }

        private void BindOrders()
        {
            DataTable dt = DatabaseHelper.ExecuteQuery(
                "SELECT id, room_id, items_detail, total_price, order_date, status FROM service_orders WHERE status NOT IN ('Completed', 'Cancelled') ORDER BY order_date DESC"
            );
            gvOrders.DataSource = dt;
            gvOrders.DataBind();
        }

        protected void gvOrders_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string[] args = e.CommandArgument.ToString().Split('|');
            int orderId = int.Parse(args[0]);

            if (e.CommandName == "ConfirmOrd")
            {
                DatabaseHelper.ExecuteNonQuery("UPDATE service_orders SET status = N'Đã xác nhận' WHERE id = @id", new[] { new SqlParameter("@id", orderId) });
                ShowOrderAlert($"Đã xác nhận đơn hàng #{orderId}!", true);
            }
            else if (e.CommandName == "DeliverOrd")
            {
                DatabaseHelper.ExecuteNonQuery("UPDATE service_orders SET status = N'Đang giao' WHERE id = @id", new[] { new SqlParameter("@id", orderId) });
                ShowOrderAlert($"Đơn hàng #{orderId} đang được giao!", true);
            }
            else if (e.CommandName == "PayOrd")
            {
                string hotelId = Session["HotelId"] as string ?? "";
                HotelController.OrderPay(orderId, args[1], decimal.Parse(args[2]), hotelId);
                ShowOrderAlert($"Đã thanh toán đơn #{orderId} và cộng doanh thu!", true);
            }
            else if (e.CommandName == "CancelOrd")
            {
                string hotelId = Session["HotelId"] as string ?? "";
                HotelController.OrderCancel(orderId, args[1], hotelId);
                ShowOrderAlert($"Đã hủy đơn #{orderId} và hoàn trả tồn kho!", true);
            }

            BindOrders();
        }

        private void ShowOrderAlert(string msg, bool isSuccess)
        {
            lblOrderMsg.Visible = true;
            lblOrderMsg.Text = msg;
            lblOrderMsg.Style["background"] = isSuccess ? "rgba(46, 204, 113, 0.2)" : "rgba(231, 76, 60, 0.2)";
            lblOrderMsg.Style["border"] = isSuccess ? "1px solid #2ecc71" : "1px solid #e74c3c";
            lblOrderMsg.Style["color"] = isSuccess ? "#2ecc71" : "#e74c3c";
        }
    }
}