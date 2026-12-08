using System;
using System.IO;
using System.Web.UI;

namespace DreamStay
{
    public partial class Index : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string username = Session["Username"] as string;
            string role = Session["Role"] as string;

            if (!string.IsNullOrEmpty(username))
            {
                lnkLogin.Visible = false;
                lnkProfile.Visible = true;

                string avatarRel = $"~/Assets/images/avatars/{username}.png";
                string avatarAbs = Server.MapPath(avatarRel);
                if (File.Exists(avatarAbs))
                {
                    imgNavAvatar.ImageUrl = avatarRel + "?t=" + DateTime.Now.Ticks;
                }
                else
                {
                    imgNavAvatar.ImageUrl = "~/Assets/images/default-avatar.png";
                }

                if (role == "hotel_staff" || role == "hotel_manager")
                {
                    lnkAdmin.NavigateUrl = "~/Admin/Reception.aspx";
                    lnkAdmin.Visible = true;
                }
                else if (role == "platform_admin")
                {
                    lnkAdmin.NavigateUrl = "~/Admin/PlatformPartners.aspx";
                    lnkAdmin.Visible = true;
                }
            }
            else
            {
                lnkLogin.Visible = true;
                lnkProfile.Visible = false;
                lnkAdmin.Visible = false;
            }
        }
    }
}