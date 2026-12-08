using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using DreamStay.BLL;

namespace DreamStay
{
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                SetActiveTab("login");
            }
        }

        private void SetActiveTab(string tab)
        {
            pnlLogin.Visible = (tab == "login");
            pnlRegister.Visible = (tab == "register");
            pnlForgot.Visible = (tab == "forgot");

            btnTabLogin.Style["background"] = tab == "login" ? "#c5a059" : "transparent";
            btnTabLogin.Style["color"] = tab == "login" ? "#fff" : "#aaa";

            btnTabRegister.Style["background"] = tab == "register" ? "#c5a059" : "transparent";
            btnTabRegister.Style["color"] = tab == "register" ? "#fff" : "#aaa";

            btnTabForgot.Style["background"] = tab == "forgot" ? "#c5a059" : "transparent";
            btnTabForgot.Style["color"] = tab == "forgot" ? "#fff" : "#aaa";
        }

        private void ShowAlert(string text, bool isSuccess)
        {
            lblMessage.Visible = true;
            lblMessage.Text = text;
            lblMessage.Style["background"] = isSuccess ? "rgba(46, 204, 113, 0.2)" : "rgba(231, 76, 60, 0.2)";
            lblMessage.Style["border"] = isSuccess ? "1px solid #2ecc71" : "1px solid #e74c3c";
            lblMessage.Style["color"] = isSuccess ? "#2ecc71" : "#e74c3c";
        }

        protected void SwitchTab_Click(object sender, EventArgs e)
        {
            lblMessage.Visible = false;
            Button btn = (Button)sender;
            SetActiveTab(btn.CommandArgument);
        }

        protected void btnDoLogin_Click(object sender, EventArgs e)
        {
            try
            {
                DataRow user = HotelController.Login(txtLoginUser.Text.Trim(), txtLoginPass.Text);
                Session["Username"] = user["username"].ToString();
                Session["FullName"] = user["full_name"].ToString();
                Session["Role"] = user["role"].ToString();
                Session["UserLevel"] = Convert.ToInt32(user["user_level"]);
                Session["HotelId"] = user["hotel_id"] != DBNull.Value ? user["hotel_id"].ToString() : null;

                string targetUrl = Session["Role"].ToString() == "platform_admin" ? "Admin/PlatformPartners.aspx" : "Default.aspx";
                ScriptManager.RegisterStartupScript(this, GetType(), "AuthReload",
                    $"if(window.parent && window.parent !== window){{window.parent.location.href='Index.aspx';}}else{{window.location.href='{targetUrl}';}}", true);
            }
            catch (Exception ex)
            {
                ShowAlert(ex.Message, false);
            }
        }

        protected void btnDoRegister_Click(object sender, EventArgs e)
        {
            try
            {
                HotelController.Register(
                    txtRegName.Text,
                    txtRegUser.Text,
                    txtRegEmail.Text,
                    txtRegPhone.Text,
                    txtRegPass.Text,
                    txtRegConfirm.Text
                );
                SetActiveTab("login");
                ShowAlert("Đăng ký thành công! Bạn có thể đăng nhập ngay.", true);
            }
            catch (Exception ex)
            {
                ShowAlert(ex.Message, false);
            }
        }

        protected void btnDoReset_Click(object sender, EventArgs e)
        {
            try
            {
                HotelController.ResetPassword(
                    txtForgotUser.Text,
                    txtForgotEmail.Text,
                    txtForgotPhone.Text,
                    txtForgotNewPass.Text,
                    txtForgotConfirm.Text
                );
                SetActiveTab("login");
                ShowAlert("Mật khẩu đã được thay đổi thành công!", true);
            }
            catch (Exception ex)
            {
                ShowAlert(ex.Message, false);
            }
        }
    }
}