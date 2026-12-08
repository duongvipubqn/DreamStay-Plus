using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DreamStay.DAL;

namespace DreamStay
{
    public partial class Rooms : Page
    {
        private const int PageSize = 12;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (!string.IsNullOrEmpty(Request.QueryString["loc"])) ddlLoc.SelectedValue = Request.QueryString["loc"];
                if (!string.IsNullOrEmpty(Request.QueryString["type"])) ddlType.SelectedValue = Request.QueryString["type"];
                if (!string.IsNullOrEmpty(Request.QueryString["cap"])) ddlCap.SelectedValue = Request.QueryString["cap"];
                if (!string.IsNullOrEmpty(Request.QueryString["price"])) ddlPrice.SelectedValue = Request.QueryString["price"];
                if (!string.IsNullOrEmpty(Request.QueryString["status"])) ddlStatus.SelectedValue = Request.QueryString["status"];
                if (!string.IsNullOrEmpty(Request.QueryString["q"])) txtSearch.Text = Request.QueryString["q"];

                int page = 1;
                int.TryParse(Request.QueryString["page"], out page);
                if (page < 1) page = 1;

                BindRooms(page);
            }
        }

        private string GetImageFileName(string roomType)
        {
            switch (roomType)
            {
                case "Deluxe Hướng Biển": return "room-deluxe-ocean.png";
                case "Suite Cao Cấp": return "room-luxury-suite.png";
                case "Villa Gia Đình Cổ Điển": return "room-classic-villa.png";
                case "Standard Hướng Vườn": return "room-standard-garden.png";
                case "Presidential Suite": return "room-presidential.png";
                default: return "main-background-0.png";
            }
        }

        private void BindRooms(int currentPage)
        {
            string sql = @"SELECT r.room_id, r.location, r.room_type, r.status, r.capacity, r.price, r.hotel_id, ISNULL(h.hotel_name, N'DreamStay Partner') AS hotel_name
                           FROM rooms r
                           LEFT JOIN hotels h ON r.hotel_id = h.hotel_id
                           WHERE ISNULL(h.status, N'Hoạt động') = N'Hoạt động'";
            List<SqlParameter> p = new List<SqlParameter>();

            string hotelFilter = Request.QueryString["hotel"];
            if (!string.IsNullOrEmpty(hotelFilter))
            {
                sql += " AND r.hotel_id = @hid";
                p.Add(new SqlParameter("@hid", hotelFilter));
            }
            if (!string.IsNullOrEmpty(ddlLoc.SelectedValue))
            {
                sql += " AND r.location = @loc";
                p.Add(new SqlParameter("@loc", ddlLoc.SelectedValue));
            }
            if (!string.IsNullOrEmpty(ddlType.SelectedValue))
            {
                sql += " AND r.room_type = @type";
                p.Add(new SqlParameter("@type", ddlType.SelectedValue));
            }
            if (!string.IsNullOrEmpty(ddlCap.SelectedValue))
            {
                sql += " AND r.capacity = @cap";
                p.Add(new SqlParameter("@cap", ddlCap.SelectedValue));
            }
            if (ddlPrice.SelectedValue == "under3")
            {
                sql += " AND r.price < 3000000";
            }
            else if (ddlPrice.SelectedValue == "3to6")
            {
                sql += " AND r.price BETWEEN 3000000 AND 6000000";
            }
            else if (ddlPrice.SelectedValue == "over10")
            {
                sql += " AND r.price > 10000000";
            }

            DataTable dtRaw = DatabaseHelper.ExecuteQuery(sql, p.ToArray());
            DataTable dtAllBookings = DatabaseHelper.ExecuteQuery(
                "SELECT room_id, checkin_date, checkout_date FROM bookings WHERE status <> 'Cancelled' AND checkout_date > CAST(GETDATE() AS DATE) ORDER BY checkin_date"
            );

            DateTime today = DateTime.Today;
            string search = txtSearch.Text.Trim().ToLower();
            string statusFilter = ddlStatus.SelectedValue;

            DataTable dtFiltered = new DataTable();
            dtFiltered.Columns.Add("room_id");
            dtFiltered.Columns.Add("hotel_id");
            dtFiltered.Columns.Add("hotel_name");
            dtFiltered.Columns.Add("location");
            dtFiltered.Columns.Add("room_type");
            dtFiltered.Columns.Add("capacity");
            dtFiltered.Columns.Add("price", typeof(decimal));
            dtFiltered.Columns.Add("image_url");
            dtFiltered.Columns.Add("is_booked", typeof(bool));
            dtFiltered.Columns.Add("booking_summary");

            foreach (DataRow r in dtRaw.Rows)
            {
                string rid = r["room_id"].ToString();
                string hid = r["hotel_id"].ToString();
                string hname = r["hotel_name"].ToString();
                string loc = r["location"].ToString();
                string rtype = r["room_type"].ToString();
                string cap = r["capacity"].ToString();
                decimal price = Convert.ToDecimal(r["price"]);

                DataRow[] roomBookings = dtAllBookings.Select($"room_id = '{rid}'");
                bool isBookedNow = false;
                List<string> upcomingStrs = new List<string>();

                foreach (DataRow b in roomBookings)
                {
                    DateTime cin = Convert.ToDateTime(b["checkin_date"]).Date;
                    DateTime cout = Convert.ToDateTime(b["checkout_date"]).Date;
                    if (cin <= today && today < cout)
                    {
                        isBookedNow = true;
                    }
                    upcomingStrs.Add($"{cin:dd/MM} - {cout:dd/MM}");
                }

                if (statusFilter == "Trống" && isBookedNow) continue;
                if (statusFilter == "Đã đặt" && !isBookedNow) continue;

                if (!string.IsNullOrEmpty(search))
                {
                    bool match = rid.ToLower().Contains(search) ||
                                 loc.ToLower().Contains(search) ||
                                 rtype.ToLower().Contains(search) ||
                                 cap.ToLower().Contains(search);
                    if (!match) continue;
                }

                string summary = "Chưa có lịch đặt";
                if (upcomingStrs.Count > 0)
                {
                    summary = string.Join(", ", upcomingStrs.Take(2));
                    if (upcomingStrs.Count > 2) summary += $" +{upcomingStrs.Count - 2} lịch khác";
                }

                dtFiltered.Rows.Add(
                    rid,
                    hid,
                    hname,
                    loc,
                    rtype,
                    cap,
                    price,
                    ResolveUrl("~/Assets/images/" + GetImageFileName(rtype)),
                    isBookedNow,
                    summary
                );
            }

            int totalItems = dtFiltered.Rows.Count;
            int totalPages = Math.Max(1, (int)Math.Ceiling((double)totalItems / PageSize));
            if (currentPage > totalPages) currentPage = totalPages;

            DataTable dtPaged = dtFiltered.Clone();
            int startIdx = (currentPage - 1) * PageSize;
            for (int i = startIdx; i < Math.Min(startIdx + PageSize, totalItems); i++)
            {
                dtPaged.ImportRow(dtFiltered.Rows[i]);
            }

            rptRooms.DataSource = dtPaged;
            rptRooms.DataBind();
            lblEmptyRoom.Visible = (totalItems == 0);

            List<object> pageList = new List<object>();
            for (int i = 1; i <= totalPages; i++)
            {
                pageList.Add(new { PageNum = i, IsActive = (i == currentPage) });
            }
            rptPages.DataSource = pageList;
            rptPages.DataBind();
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            string url = $"Rooms.aspx?loc={HttpUtility.UrlEncode(ddlLoc.SelectedValue)}" +
                         $"&type={HttpUtility.UrlEncode(ddlType.SelectedValue)}" +
                         $"&cap={HttpUtility.UrlEncode(ddlCap.SelectedValue)}" +
                         $"&price={HttpUtility.UrlEncode(ddlPrice.SelectedValue)}" +
                         $"&status={HttpUtility.UrlEncode(ddlStatus.SelectedValue)}" +
                         $"&q={HttpUtility.UrlEncode(txtSearch.Text.Trim())}&page=1";
            Response.Redirect(url);
        }

        protected void rptPages_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Page")
            {
                string url = $"Rooms.aspx?loc={HttpUtility.UrlEncode(ddlLoc.SelectedValue)}" +
                             $"&type={HttpUtility.UrlEncode(ddlType.SelectedValue)}" +
                             $"&cap={HttpUtility.UrlEncode(ddlCap.SelectedValue)}" +
                             $"&price={HttpUtility.UrlEncode(ddlPrice.SelectedValue)}" +
                             $"&status={HttpUtility.UrlEncode(ddlStatus.SelectedValue)}" +
                             $"&q={HttpUtility.UrlEncode(txtSearch.Text.Trim())}&page={e.CommandArgument}";
                Response.Redirect(url);
            }
        }
    }
}