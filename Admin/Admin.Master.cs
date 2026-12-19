using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using DreamStay.DAL;

namespace DreamStay.Admin
{
    public partial class AdminMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string role = Session["Role"] as string;
            if (role != "staff" && role != "manager" && role != "hotel_manager")
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            litAdminUser.Text = $"{Session["FullName"]} ({role.ToUpper()})";
            pnlManagerOnly.Visible = (role == "manager" || role == "hotel_manager");
        }

        private void ShowAdminAlert(string msg, bool isSuccess)
        {
            lblAdminGlobalMsg.Visible = true;
            lblAdminGlobalMsg.Text = msg;
            lblAdminGlobalMsg.Style["background"] = isSuccess ? "rgba(46, 204, 113, 0.2)" : "rgba(231, 76, 60, 0.2)";
            lblAdminGlobalMsg.Style["border"] = isSuccess ? "1px solid #2ecc71" : "1px solid #e74c3c";
            lblAdminGlobalMsg.Style["color"] = isSuccess ? "#2ecc71" : "#e74c3c";
        }

        protected void btnOpenStaffModal_Click(object sender, EventArgs e)
        {
            pnlStaffModal.Visible = true;
        }

        protected void btnCloseStaff_Click(object sender, EventArgs e)
        {
            pnlStaffModal.Visible = false;
        }

        protected void btnSaveStaff_Click(object sender, EventArgs e)
        {
            string role = Session["Role"] as string;
            if (role != "manager" && role != "hotel_manager")
            {
                ShowAdminAlert("Bạn không có quyền cấp tài khoản nhân viên!", false);
                return;
            }

            string name = txtStaffName.Text.Trim();
            string user = txtStaffUser.Text.Trim();
            string email = txtStaffEmail.Text.Trim();
            string phone = txtStaffPhone.Text.Trim();
            string pw = txtStaffPass.Text;

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(user) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(pw))
            {
                ShowAdminAlert("Không được để trống thông tin nhân viên!", false);
                return;
            }

            try
            {
                string hashed = DatabaseHelper.HashPassword(pw, user);
                DatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO users (full_name, username, email, phone, password, role, user_level) VALUES (@n, @u, @e, @ph, @pw, 'staff', 1)",
                    new[] {
                        new SqlParameter("@n", name),
                        new SqlParameter("@u", user),
                        new SqlParameter("@e", email),
                        new SqlParameter("@ph", phone),
                        new SqlParameter("@pw", hashed)
                    }
                );
                pnlStaffModal.Visible = false;
                ShowAdminAlert($"Đã cấp tài khoản cho nhân viên: {name}", true);
            }
            catch (Exception ex)
            {
                ShowAdminAlert("Lỗi cấp tài khoản: " + ex.Message, false);
            }
        }

        protected void btnOpenVoucherModal_Click(object sender, EventArgs e)
        {
            DataTable dtUsers = DatabaseHelper.ExecuteQuery("SELECT username FROM users WHERE role = 'user'");
            ddlVoucherUser.Items.Clear();
            foreach (DataRow r in dtUsers.Rows)
            {
                ddlVoucherUser.Items.Add(new ListItem(r["username"].ToString(), r["username"].ToString()));
            }
            pnlVoucherModal.Visible = true;
        }

        protected void btnCloseVoucher_Click(object sender, EventArgs e)
        {
            pnlVoucherModal.Visible = false;
        }

        protected void btnSaveVoucher_Click(object sender, EventArgs e)
        {
            string target = ddlVoucherUser.SelectedValue;
            string code = txtVoucherCode.Text.Trim().ToUpper();
            string desc = txtVoucherDesc.Text.Trim();
            int pct = 0;
            int.TryParse(txtVoucherPct.Text, out pct);

            if (string.IsNullOrEmpty(target) || string.IsNullOrEmpty(code) || pct <= 0 || pct > 100)
            {
                ShowAdminAlert("Vui lòng nhập đầy đủ mã voucher và % giảm hợp lệ (1-100)!", false);
                return;
            }

            DatabaseHelper.ExecuteNonQuery(
                "INSERT INTO user_coupons (username, code, description, discount_percent) VALUES (@u, @c, @d, @p)",
                new[] {
                    new SqlParameter("@u", target),
                    new SqlParameter("@c", code),
                    new SqlParameter("@d", desc),
                    new SqlParameter("@p", pct)
                }
            );
            pnlVoucherModal.Visible = false;
            ShowAdminAlert($"Đã tặng voucher {code} (-{pct}%) cho {target}!", true);
        }

        protected void btnAdminLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Default.aspx");
        }
    }
}