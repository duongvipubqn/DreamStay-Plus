using System;
using System.Collections.Generic;
using System.Data;
using System.Web.Script.Serialization;
using System.Web.UI;
using DreamStay.DAL;

namespace DreamStay.Admin
{
    public partial class Statistics : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadStats();
            }
        }

        private void LoadStats()
        {
            DataTable dtRooms = DatabaseHelper.ExecuteQuery("SELECT price, status FROM rooms");
            int total = dtRooms.Rows.Count;
            decimal sumPrice = 0, maxPrice = 0;
            int activeRooms = 0;

            Dictionary<string, int> statusDict = new Dictionary<string, int>
            {
                { "Trống", 0 }, { "Đã đặt", 0 }, { "Đang dọn", 0 }, { "Bảo trì", 0 }
            };

            foreach (DataRow r in dtRooms.Rows)
            {
                decimal p = Convert.ToDecimal(r["price"]);
                string st = r["status"].ToString();
                sumPrice += p;
                if (p > maxPrice) maxPrice = p;
                if (st == "Đã đặt" || st == "Bảo trì") activeRooms++;
                if (statusDict.ContainsKey(st)) statusDict[st]++;
                else statusDict[st] = 1;
            }

            decimal avgPrice = total > 0 ? sumPrice / total : 0;
            double ratio = total > 0 ? (double)activeRooms / total * 100.0 : 0;

            litTotalRooms.Text = total.ToString();
            litAvgPrice.Text = string.Format("{0:N0} VNĐ", avgPrice);
            litMaxPrice.Text = string.Format("{0:N0} VNĐ", maxPrice);
            litOccupancy.Text = $"{ratio:0.0}%";

            DataTable dtRev = DatabaseHelper.ExecuteQuery("SELECT location, SUM(amount) AS total_amt FROM revenue_history GROUP BY location");
            List<string> locLabels = new List<string>();
            List<decimal> locAmounts = new List<decimal>();
            foreach (DataRow r in dtRev.Rows)
            {
                locLabels.Add(r["location"].ToString());
                locAmounts.Add(Convert.ToDecimal(r["total_amt"]));
            }
            if (locLabels.Count == 0)
            {
                locLabels.Add("Chưa có dữ liệu");
                locAmounts.Add(0);
            }

            JavaScriptSerializer js = new JavaScriptSerializer();
            hfLocLabels.Value = js.Serialize(locLabels);
            hfLocAmounts.Value = js.Serialize(locAmounts);
            hfStatusLabels.Value = js.Serialize(new List<string>(statusDict.Keys));
            hfStatusCounts.Value = js.Serialize(new List<int>(statusDict.Values));
        }
    }
}