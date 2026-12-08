using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using DreamStay.BLL;
using DreamStay.DAL;

namespace DreamStay.Admin
{
    public partial class SystemLogs : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"] as string != "manager")
            {
                Response.Redirect("Reception.aspx");
                return;
            }
            if (!IsPostBack)
            {
                BindAllLogs();
            }
        }

        private void BindAllLogs()
        {
            gvSystemLogs.DataSource = DatabaseHelper.ExecuteQuery("SELECT id, timestamp, username, action_type, table_name, record_id FROM system_logs ORDER BY id DESC");
            gvSystemLogs.DataBind();

            gvPmsHistory.DataSource = DatabaseHelper.ExecuteQuery(
                "SELECT b.id, c.full_name, b.room_id, b.total_price FROM bookings b JOIN customers c ON b.customer_id = c.customer_id WHERE b.status = 'Completed' ORDER BY b.id DESC"
            );
            gvPmsHistory.DataBind();

            gvFbHistory.DataSource = DatabaseHelper.ExecuteQuery(
                "SELECT id, room_id, items_detail, total_price FROM service_orders WHERE status = 'Completed' ORDER BY id DESC"
            );
            gvFbHistory.DataBind();
        }

        protected void gvSystemLogs_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Restore")
            {
                try
                {
                    int logId = int.Parse(e.CommandArgument.ToString());
                    string username = Session["Username"] as string ?? "admin";
                    string hotelId = Session["HotelId"] as string ?? "";
                    HotelController.RestoreLog(logId, username, hotelId);
                    BindAllLogs();
                    ShowLogAlert($"Đã khôi phục (Rollback) thành công nhật ký #{logId}!", true);
                }
                catch (Exception ex)
                {
                    ShowLogAlert("Lỗi khôi phục: " + ex.Message, false);
                }
            }
        }

        protected void btnClearLogs_Click(object sender, EventArgs e)
        {
            DatabaseHelper.ExecuteNonQuery("DELETE FROM system_logs");
            BindAllLogs();
            ShowLogAlert("Đã dọn dẹp sạch toàn bộ lịch sử giám sát hệ thống!", true);
        }

        private void ShowLogAlert(string msg, bool isSuccess)
        {
            lblLogMsg.Visible = true;
            lblLogMsg.Text = msg;
            lblLogMsg.Style["background"] = isSuccess ? "rgba(46, 204, 113, 0.2)" : "rgba(231, 76, 60, 0.2)";
            lblLogMsg.Style["border"] = isSuccess ? "1px solid #2ecc71" : "1px solid #e74c3c";
            lblLogMsg.Style["color"] = isSuccess ? "#2ecc71" : "#e74c3c";
        }
    }
}