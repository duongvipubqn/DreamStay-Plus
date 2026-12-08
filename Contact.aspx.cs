using System;
using System.Data.SqlClient;
using System.Web.UI;
using DreamStay.DAL;

namespace DreamStay
{
    public partial class Contact : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnSendContact_Click(object sender, EventArgs e)
        {
            string name = txtContactName.Text.Trim();
            string email = txtContactEmail.Text.Trim();
            string subject = txtContactSubject.Text.Trim();
            string msg = txtContactMsg.Text.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(msg))
            {
                lblContactFeedback.Visible = true;
                lblContactFeedback.Text = "Vui lòng điền đầy đủ các trường thông tin!";
                lblContactFeedback.Style["color"] = "#e74c3c";
                return;
            }

            DatabaseHelper.ExecuteNonQuery(
                "INSERT INTO contact_messages (name, email, subject, message, timestamp) VALUES (@n, @e, @s, @m, GETDATE())",
                new[] {
                    new SqlParameter("@n", name),
                    new SqlParameter("@e", email),
                    new SqlParameter("@s", subject),
                    new SqlParameter("@m", msg)
                }
            );

            txtContactName.Text = "";
            txtContactEmail.Text = "";
            txtContactSubject.Text = "";
            txtContactMsg.Text = "";

            lblContactFeedback.Visible = true;
            lblContactFeedback.Text = "Tin nhắn đã được gửi và lưu trữ thành công vào hệ thống!";
            lblContactFeedback.Style["color"] = "#c5a059";
        }
    }
}