<%@ Page Title="Liên Hệ" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Contact.aspx.cs" Inherits="DreamStay.Contact" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-container">
        <h1 class="page-title">Liên Hệ Với Chúng Tôi</h1>

        <div style="display:grid; grid-template-columns:1fr 1fr 1.6fr; gap:24px;">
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

            <div style="background:#252538; border:1px solid #3d3d5c; border-radius:16px; padding:26px; display:flex; flex-direction:column; position:relative;">
                <h2 style="font-size:22px; text-align:center; margin-bottom:16px;">Vị Trí Của Chúng Tôi</h2>

                <div style="flex:1; min-height:320px; border-radius:12px; overflow:hidden; border:1px solid #3d3d5c; margin-bottom:14px; position:relative;">
                    <iframe width="100%" height="100%" style="border:0; min-height:320px;" loading="lazy"
                        src="https://www.openstreetmap.org/export/embed.html?bbox=106.7625%2C21.0286%2C106.7825%2C21.0386&layer=mapnik&marker=21.0336%2C106.7725">
                    </iframe>

                    <div id="konamiPad" style="position:absolute; left:14px; bottom:14px; background:#252538; border:1px solid #3d3d5c; border-radius:10px; padding:6px; display:grid; grid-template-columns:repeat(5, 28px); gap:3px; align-items:center;">
                        <div></div>
                        <button type="button" class="k-btn" data-dir="up" style="height:26px; background:#1a1a2e; color:#c5a059; border:none; border-radius:5px; cursor:pointer;">▲</button>
                        <div></div>
                        <div></div>
                        <div></div>

                        <button type="button" class="k-btn" data-dir="left" style="height:26px; background:#1a1a2e; color:#c5a059; border:none; border-radius:5px; cursor:pointer;">◀</button>
                        <div></div>
                        <button type="button" class="k-btn" data-dir="right" style="height:26px; background:#1a1a2e; color:#c5a059; border:none; border-radius:5px; cursor:pointer;">▶</button>
                        <button type="button" id="btnKonamiB" style="display:none; height:26px; background:#e74c3c; color:#fff; border:none; border-radius:50%; font-weight:700; cursor:pointer;">B</button>
                        <button type="button" id="btnKonamiA" style="display:none; height:26px; background:#27ae60; color:#fff; border:none; border-radius:50%; font-weight:700; cursor:pointer;">A</button>

                        <div></div>
                        <button type="button" class="k-btn" data-dir="down" style="height:26px; background:#1a1a2e; color:#c5a059; border:none; border-radius:5px; cursor:pointer;">▼</button>
                        <div></div>
                        <div></div>
                        <div></div>
                    </div>
                </div>

                <a href="https://www.google.com/maps/place/21.0336,106.7725" target="_blank" class="btn-gold" style="display:flex; align-items:center; justify-content:center; text-decoration:none;">Mở Google Maps</a>
            </div>
        </div>
    </div>

    <script>
        (function () {
            const seq = ["up", "up", "down", "down", "left", "right", "left", "right"];
            let kState = 0;
            let baState = 0;
            const btnB = document.getElementById("btnKonamiB");
            const btnA = document.getElementById("btnKonamiA");

            document.querySelectorAll(".k-btn").forEach(btn => {
                btn.addEventListener("click", function () {
                    const dir = btn.getAttribute("data-dir") || "";
                    if (dir === seq[kState]) {
                        kState++;
                        if (kState === 8) {
                            kState = 0;
                            if (btnB) btnB.style.display = "inline-block";
                            if (btnA) btnA.style.display = "inline-block";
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
                        if (btnB) btnB.style.display = "none";
                        if (btnA) btnA.style.display = "none";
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