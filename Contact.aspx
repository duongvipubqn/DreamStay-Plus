<%@ Page Title="Liên Hệ" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Contact.aspx.cs" Inherits="DreamStay.Contact" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-container">
        <h1 class="page-title">Liên Hệ Với Chúng Tôi</h1>

        <div style="display:grid; grid-template-columns:repeat(2, minmax(0, 1fr)); gap:1.5rem;">
            <div style="background:#252538; border:1px solid #3d3d5c; border-radius:16px; padding:26px;">
                <h2 style="font-size:22px; text-align:center; margin-bottom:18px;">Gửi Tin Nhắn</h2>

                <div style="display:flex; flex-direction:column; gap:12px; margin-bottom:16px;">
                    <asp:TextBox ID="txtContactName" runat="server" CssClass="glass-input" placeholder="Họ và tên"></asp:TextBox>
                    <asp:TextBox ID="txtContactEmail" runat="server" CssClass="glass-input" placeholder="Email"></asp:TextBox>
                    <asp:TextBox ID="txtContactSubject" runat="server" CssClass="glass-input" placeholder="Chủ đề"></asp:TextBox>
                    <asp:TextBox ID="txtContactMsg" runat="server" TextMode="MultiLine" Rows="5" CssClass="glass-input" Style="height:140px; padding:12px; resize:none;" placeholder="Nội dung tin nhắn"></asp:TextBox>
                </div>

                <asp:Label ID="lblContactFeedback" runat="server" Visible="false" Style="display:block; text-align:center; font-size:13px; font-weight:600; margin-bottom:12px;"></asp:Label>

                <asp:Button ID="btnSendContact" runat="server" Text="GỬI TIN NHẮN" CssClass="btn-gold" Style="width:100%;" OnClick="btnSendContact_Click" />
            </div>

            <div style="background:#252538; border:1px solid #3d3d5c; border-radius:16px; padding:26px;">
                <h2 style="font-size:22px; text-align:center; margin-bottom:22px;">Thông Tin Liên Hệ</h2>

                <div style="display:flex; flex-direction:column; gap:18px;">
                    <div>
                        <div style="color:#c5a059; font-weight:700; font-size:15px;">📍 Địa chỉ:</div>
                        <div style="color:#fff; font-size:14px; margin-top:4px;">123 Đại lộ Thượng Lưu, TP. Biển</div>
                    </div>
                    <div>
                        <div style="color:#c5a059; font-weight:700; font-size:15px;">📞 Điện thoại:</div>
                        <div style="color:#fff; font-size:14px; margin-top:4px;">(+84) 123 456 789</div>
                    </div>
                    <div>
                        <div style="color:#c5a059; font-weight:700; font-size:15px;">✉️ Email:</div>
                        <div style="color:#fff; font-size:14px; margin-top:4px;">info@khachsanmongmo.vn</div>
                    </div>
                    <div>
                        <div style="color:#c5a059; font-weight:700; font-size:15px;">🕒 Giờ mở cửa:</div>
                        <div style="color:#fff; font-size:14px; margin-top:4px;">6:00 AM - 9:00 PM</div>
                    </div>
                </div>
            </div>

            <div style="grid-column:1 / -1; background:#252538; border:1px solid #3d3d5c; border-radius:16px; padding:26px; display:flex; flex-direction:column; position:relative;">
                <h2 style="font-size:22px; text-align:center; margin-bottom:16px;">Vị Trí Của Chúng Tôi</h2>

                <div style="height:460px; border-radius:12px; overflow:hidden; border:1px solid #3d3d5c; margin-bottom:14px; position:relative;">
                    <link rel="stylesheet" href="https://unpkg.com/leaflet@1.9.4/dist/leaflet.css" />
                    <div id="osmLeafletMap" style="width:100%; height:100%; min-height:460px;"></div>
                    <div id="mapScaleLabel" style="position:absolute; left:12px; top:12px; z-index:500; background:rgba(255,255,255,0.92); color:#222; border:1px solid rgba(0,0,0,0.2); border-radius:6px; padding:4px 10px; font-size:12px; font-weight:700; box-shadow:0 1px 4px rgba(0,0,0,0.2); pointer-events:none;">1:18.000</div>

                    <div id="konamiPad" style="position:absolute; left:12px; bottom:24px; z-index:500; background:rgba(255,255,255,0.92); border:1px solid rgba(0,0,0,0.2); border-radius:8px; padding:4px; box-shadow:0 1px 5px rgba(0,0,0,0.22); display:grid; grid-template-columns:repeat(3, 24px); grid-template-rows:repeat(3, 24px); gap:2px; align-items:center; justify-items:center;">
                        <button type="button" class="k-btn" data-dir="up" style="grid-column:2; grid-row:1; width:24px; height:24px; padding:0; background:#f4f4f4; color:#222; border:1px solid rgba(0,0,0,0.12); border-radius:4px; font-size:11px; line-height:1; cursor:pointer;">▲</button>
                        <button type="button" class="k-btn" data-dir="left" style="grid-column:1; grid-row:2; width:24px; height:24px; padding:0; background:#f4f4f4; color:#222; border:1px solid rgba(0,0,0,0.12); border-radius:4px; font-size:11px; line-height:1; cursor:pointer;">◀</button>
                        <button type="button" class="k-btn" data-dir="right" style="grid-column:3; grid-row:2; width:24px; height:24px; padding:0; background:#f4f4f4; color:#222; border:1px solid rgba(0,0,0,0.12); border-radius:4px; font-size:11px; line-height:1; cursor:pointer;">▶</button>
                        <button type="button" class="k-btn" data-dir="down" style="grid-column:2; grid-row:3; width:24px; height:24px; padding:0; background:#f4f4f4; color:#222; border:1px solid rgba(0,0,0,0.12); border-radius:4px; font-size:11px; line-height:1; cursor:pointer;">▼</button>
                        <div id="konamiActions" style="display:none; position:absolute; left:calc(100% + 6px); top:50%; transform:translateY(-50%); background:rgba(255,255,255,0.92); border:1px solid rgba(0,0,0,0.2); border-radius:8px; padding:4px; box-shadow:0 1px 5px rgba(0,0,0,0.22); gap:4px; align-items:center;">
                            <button type="button" id="btnKonamiB" style="width:26px; height:26px; padding:0; background:#e74c3c; color:#fff; border:none; border-radius:50%; font-weight:700; cursor:pointer;">B</button>
                            <button type="button" id="btnKonamiA" style="width:26px; height:26px; padding:0; background:#27ae60; color:#fff; border:none; border-radius:50%; font-weight:700; cursor:pointer;">A</button>
                        </div>
                    </div>
                </div>

                <a href="https://www.google.com/maps/place/21.0336,106.7725" target="_blank" class="btn-gold" style="display:flex; align-items:center; justify-content:center; text-decoration:none;">Mở Google Maps</a>
            </div>
        </div>
    </div>

    <script src="https://unpkg.com/leaflet@1.9.4/dist/leaflet.js"></script>
    <script>
        (function () {
            const scaleLabel = document.getElementById("mapScaleLabel");
            const markerLat = 21.0336;
            const markerLon = 106.7725;
            const map = L.map("osmLeafletMap", { zoomControl: false }).setView([markerLat, markerLon], 15);
            L.control.zoom({ position: "topright" }).addTo(map);
            L.tileLayer("https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png", {
                maxZoom: 19,
                attribution: "&copy; OpenStreetMap"
            }).addTo(map);
            L.marker([markerLat, markerLon]).addTo(map);

            function updateMapScale() {
                if (!scaleLabel) return;
                const center = map.getCenter();
                const zoom = map.getZoom();
                const metersPerPx = 156543.03392 * Math.cos(center.lat * Math.PI / 180) / Math.pow(2, zoom);
                const screenMetersPerPx = 0.0254 / 96;
                const denom = Math.max(100, Math.round(metersPerPx / screenMetersPerPx / 100) * 100);
                scaleLabel.textContent = "1:" + denom.toLocaleString("vi-VN");
            }

            map.on("zoom move resize", updateMapScale);
            updateMapScale();

            const seq = ["up", "up", "down", "down", "left", "right", "left", "right"];
            let kState = 0;
            let baState = 0;
            const konamiActions = document.getElementById("konamiActions");
            const btnB = document.getElementById("btnKonamiB");
            const btnA = document.getElementById("btnKonamiA");

            document.querySelectorAll(".k-btn").forEach(btn => {
                btn.addEventListener("click", function () {
                    const dir = btn.getAttribute("data-dir") || "";
                    const size = map.getSize();
                    const dx = Math.round(size.x * 0.2);
                    const dy = Math.round(size.y * 0.2);
                    if (dir === "up") map.panBy([0, -dy], { animate: true });
                    else if (dir === "down") map.panBy([0, dy], { animate: true });
                    else if (dir === "left") map.panBy([-dx, 0], { animate: true });
                    else if (dir === "right") map.panBy([dx, 0], { animate: true });

                    if (dir === seq[kState]) {
                        kState++;
                        if (kState === 8) {
                            kState = 0;
                            if (konamiActions) konamiActions.style.display = "flex";
                        }
                    } else {
                        kState = dir === "up" ? 1 : 0;
                    }
                });
            });

            if (btnB) {
                btnB.addEventListener("click", function () {
                    baState = 1;
                });
            }

            if (btnA) {
                btnA.addEventListener("click", function () {
                    if (baState === 1) {
                        baState = 0;
                        if (konamiActions) konamiActions.style.display = "none";
                        const triggerEgg = Reflect.get(window, "playDreamStayEasterEgg");
                        if (typeof triggerEgg === "function") {
                            triggerEgg("/Assets/musics/Megalovania.mp3", "Megalovania");
                        }
                    } else {
                        baState = 0;
                    }
                });
            }
        })();
    </script>
</asp:Content>