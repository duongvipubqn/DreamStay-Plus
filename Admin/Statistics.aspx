<%@ Page Title="Thống Kê Doanh Thu" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Statistics.aspx.cs" Inherits="DreamStay.Admin.Statistics" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AdminContent" runat="server">
    <h1 style="font-size:26px; margin-bottom:20px;">Báo Cáo Doanh Thu &amp; Hiệu Suất</h1>

    <div style="display:grid; grid-template-columns:repeat(auto-fit, minmax(min(100%, 11rem), 1fr)); gap:16px; margin-bottom:28px;">
        <div style="background:#252538; border:1px solid #3d3d5c; border-radius:14px; padding:20px; text-align:center;">
            <div style="color:#aaa; font-size:13px; margin-bottom:6px;">TỔNG SỐ PHÒNG</div>
            <div style="color:#fff; font-size:24px; font-weight:700;"><asp:Literal ID="litTotalRooms" runat="server"></asp:Literal></div>
        </div>
        <div style="background:#252538; border:1px solid #3d3d5c; border-radius:14px; padding:20px; text-align:center;">
            <div style="color:#aaa; font-size:13px; margin-bottom:6px;">GIÁ TRUNG BÌNH</div>
            <div style="color:#c5a059; font-size:24px; font-weight:700;"><asp:Literal ID="litAvgPrice" runat="server"></asp:Literal></div>
        </div>
        <div style="background:#252538; border:1px solid #3d3d5c; border-radius:14px; padding:20px; text-align:center;">
            <div style="color:#aaa; font-size:13px; margin-bottom:6px;">MỨC GIÁ CAO NHẤT</div>
            <div style="color:#fff; font-size:24px; font-weight:700;"><asp:Literal ID="litMaxPrice" runat="server"></asp:Literal></div>
        </div>
        <div style="background:#252538; border:1px solid #3d3d5c; border-radius:14px; padding:20px; text-align:center;">
            <div style="color:#aaa; font-size:13px; margin-bottom:6px;">HIỆU SUẤT PHÒNG</div>
            <div style="color:#2ecc71; font-size:24px; font-weight:700;"><asp:Literal ID="litOccupancy" runat="server"></asp:Literal></div>
        </div>
    </div>

    <div style="display:grid; grid-template-columns:repeat(auto-fit, minmax(min(100%, 22rem), 1fr)); gap:24px;">
        <div style="background:#252538; border:1px solid #3d3d5c; border-radius:16px; padding:24px;">
            <h3 style="color:#fff; text-align:center; margin-bottom:16px;">Doanh Thu Theo Khu Vực (VNĐ)</h3>
            <canvas id="revenueChart" height="160"></canvas>
        </div>

        <div style="background:#252538; border:1px solid #3d3d5c; border-radius:16px; padding:24px;">
            <h3 style="color:#fff; text-align:center; margin-bottom:16px;">Tỷ Lệ Tình Trạng Phòng</h3>
            <canvas id="statusChart" height="160"></canvas>
        </div>
    </div>

    <asp:HiddenField ID="hfLocLabels" runat="server" />
    <asp:HiddenField ID="hfLocAmounts" runat="server" />
    <asp:HiddenField ID="hfStatusLabels" runat="server" />
    <asp:HiddenField ID="hfStatusCounts" runat="server" />

    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
    <script>
        (function () {
            const chartLib = Reflect.get(window, "Chart");
            if (typeof chartLib !== "function") return;

            const locLabels = JSON.parse(document.getElementById("<%= hfLocLabels.ClientID %>").value || "[]");
            const locAmounts = JSON.parse(document.getElementById("<%= hfLocAmounts.ClientID %>").value || "[]");
            const statusLabels = JSON.parse(document.getElementById("<%= hfStatusLabels.ClientID %>").value || "[]");
    const statusCounts = JSON.parse(document.getElementById("<%= hfStatusCounts.ClientID %>").value || "[]");

    const ctx1 = document.getElementById("revenueChart");
    if (ctx1) {
        new chartLib(ctx1, {
            type: "bar",
            data: {
                labels: locLabels,
                datasets: [{
                    label: "Doanh thu (VNĐ)",
                    data: locAmounts,
                    backgroundColor: "#c5a059",
                    borderRadius: 6
                }]
            },
            options: {
                plugins: { legend: { display: false } },
                scales: {
                    x: { ticks: { color: "#fff" } },
                    y: { ticks: { color: "#fff" } }
                }
            }
        });
    }

    const ctx2 = document.getElementById("statusChart");
    if (ctx2) {
        new chartLib(ctx2, {
            type: "pie",
            data: {
                labels: statusLabels,
                datasets: [{
                    data: statusCounts,
                    backgroundColor: ["#2ecc71", "#e74c3c", "#f1c40f", "#95a5a6"]
                }]
            },
            options: {
                plugins: {
                    legend: { labels: { color: "#fff" } }
                }
            }
        });
    }
})();
</script>
</asp:Content>