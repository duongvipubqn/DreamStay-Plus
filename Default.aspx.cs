using System;
using System.Web;
using System.Web.UI;

namespace DreamStay
{
    public partial class Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnQuickSearch_Click(object sender, EventArgs e)
        {
            string url = $"Rooms.aspx?loc={HttpUtility.UrlEncode(ddlLocation.SelectedValue)}" +
                         $"&type={HttpUtility.UrlEncode(ddlRoomType.SelectedValue)}" +
                         $"&cap={HttpUtility.UrlEncode(ddlCapacity.SelectedValue)}" +
                         $"&price={HttpUtility.UrlEncode(ddlPriceRange.SelectedValue)}";
            Response.Redirect(url);
        }
    }
}