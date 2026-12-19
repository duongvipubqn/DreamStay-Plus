<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Index.aspx.cs" Inherits="DreamStay.Index" %>
<!DOCTYPE html>
<html lang="vi">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>DreamStay Resort</title>
    <link href="Assets/css/dreamstay.css" rel="stylesheet" type="text/css" />
    <style>
        html, body {
            margin: 0;
            padding: 0;
            height: 100vh;
            overflow: hidden;
            background: #1a1a2e;
        }
        #contentFrame {
            flex: 1;
            width: 100%;
            min-height: 0;
            border: none;
            display: block;
        }
    </style>
</head>
<body>
    <form id="formShell" runat="server" style="height:100vh; display:flex; flex-direction:column;">
        <header class="navbar-dreamstay" style="position:relative; flex-shrink:0;">
            <div class="nav-left-group">
                <div id="brandLogo" class="brand-rainbow">
                    <span>D</span><span>r</span><span>e</span><span>a</span><span>m</span><span>S</span><span>t</span><span>a</span><span>y</span>
                </div>
                <div class="music-player-bar">
                    <button type="button" class="music-btn" id="btnPrevAlbum" title="Lùi Album">⏮</button>
                    <button type="button" class="music-btn" id="btnPrevTrack" title="Bài trước">⏪</button>
                    <button type="button" class="music-btn" id="btnPlayPause" title="Phát / Tạm dừng">▶</button>
                    <button type="button" class="music-btn" id="btnNextTrack" title="Bài tiếp theo">⏩</button>
                    <button type="button" class="music-btn" id="btnNextAlbum" title="Tiến Album">⏭</button>
                    <div class="track-title" id="trackTitle">🎵 Sunlit Arcade I</div>
                    <input type="range" id="volumeSlider" class="volume-slider" min="0" max="100" value="50" />
                    <button type="button" class="music-btn" id="btnModeAlbum" title="Phát liên tục danh sách">⇄</button>
                    <button type="button" class="music-btn mode-inactive" id="btnModeOne" title="Lặp lại bài hiện tại">↻</button>
                    <button type="button" class="music-btn mode-inactive" id="btnModeSingle" title="Phát xong tự động dừng">✖</button>
                </div>
            </div>

            <div class="nav-right-group">
                <nav class="nav-links" id="mainNav">
                    <a href="Default.aspx" target="contentFrame" class="shell-nav-link active">Trang chủ</a>
                    <a href="About.aspx" target="contentFrame" class="shell-nav-link">Giới thiệu</a>
                    <a href="Rooms.aspx" target="contentFrame" class="shell-nav-link">Phòng nghỉ</a>
                    <a href="Services.aspx" target="contentFrame" class="shell-nav-link">Dịch vụ</a>
                    <a href="Utilities.aspx" target="contentFrame" class="shell-nav-link">Tiện ích</a>
                    <a href="Events.aspx" target="contentFrame" class="shell-nav-link">Sự kiện</a>
                    <a href="Contact.aspx" target="contentFrame" class="shell-nav-link">Liên hệ</a>
                    <asp:HyperLink ID="lnkAdmin" runat="server" NavigateUrl="~/Admin/Reception.aspx" Target="contentFrame" CssClass="admin-link" Visible="false">Quản lý</asp:HyperLink>
                </nav>

                <asp:HyperLink ID="lnkLogin" runat="server" NavigateUrl="~/Login.aspx" Target="contentFrame" CssClass="btn-auth">ĐĂNG NHẬP</asp:HyperLink>
                <asp:HyperLink ID="lnkProfile" runat="server" NavigateUrl="~/Profile.aspx" Target="contentFrame" Visible="false">
                    <asp:Image ID="imgNavAvatar" runat="server" CssClass="avatar-nav" />
                </asp:HyperLink>
            </div>
        </header>

        <audio id="bgAudioPlayer" preload="none"></audio>

        <iframe id="contentFrame" name="contentFrame" src="Default.aspx"></iframe>

        <button type="button" class="dreamer-fab" id="btnToggleChat">💬 Dreamer</button>

        <div class="dreamer-box" id="dreamerBox">
            <div style="background:#131324; padding:14px 16px; display:flex; justify-content:space-between; align-items:center; border-bottom:1px solid #3d3d5c;">
                <span style="color:#c5a059; font-weight:700; font-size:15px;">🤖 DREAMER SUPPORT</span>
                <div style="display:flex; gap:6px;">
                    <button type="button" id="btnClearChat" style="background:#e74c3c; color:#fff; border:none; border-radius:6px; padding:4px 8px; font-size:11px; font-weight:700; cursor:pointer;">XÓA CHAT</button>
                    <button type="button" id="btnSetApiKey" style="background:#252538; color:#fff; border:1px solid #3d3d5c; border-radius:6px; padding:4px 8px; font-size:11px; font-weight:700; cursor:pointer;">API KEY</button>
                </div>
            </div>
            <div id="chatMessages" style="flex:1; padding:14px; overflow-y:auto; display:flex; flex-direction:column; gap:10px;"></div>
            <div style="background:#131324; padding:12px; display:flex; gap:8px; border-top:1px solid #3d3d5c;">
                <input type="text" id="chatInput" class="glass-input" placeholder="Nhập tin nhắn..." style="height:38px;" />
                <button type="button" id="btnSendChat" class="btn-gold" style="height:38px; padding:0 16px;">GỬI</button>
            </div>
        </div>

        <script src="Assets/js/player_eggs.js"></script>
        <script>
            (function () {
                function syncRootScale() {
                    const leftEl = document.querySelector(".nav-left-group");
                    const rightEl = document.querySelector(".nav-right-group");
                    const availablePx = document.documentElement.clientWidth || window.innerWidth;
                    if (!leftEl || !rightEl || !availablePx) return;

                    const currentFs = parseFloat(getComputedStyle(document.documentElement).fontSize) || 16;
                    const chromePx = (3.25 * currentFs) + 6;
                    const neededPx = leftEl.scrollWidth + rightEl.scrollWidth + chromePx;
                    const nextFs = Math.min(16, Math.max(8, currentFs * (availablePx / neededPx)));

                    if (Math.abs(nextFs - currentFs) > 0.05) {
                        document.documentElement.style.fontSize = nextFs.toFixed(2) + "px";
                    }
                }
                syncRootScale();
                if (document.fonts && document.fonts.ready) {
                    document.fonts.ready.then(syncRootScale);
                }
                if (typeof ResizeObserver === "function") {
                    const ro = new ResizeObserver(syncRootScale);
                    ro.observe(document.documentElement);
                    const leftEl = document.querySelector(".nav-left-group");
                    const rightEl = document.querySelector(".nav-right-group");
                    if (leftEl) ro.observe(leftEl);
                    if (rightEl) ro.observe(rightEl);
                } else {
                    window.addEventListener("resize", syncRootScale);
                }

                const links = document.querySelectorAll(".shell-nav-link");
                links.forEach(a => {
                    a.addEventListener("click", function () {
                        links.forEach(x => x.classList.remove("active"));
                        a.classList.add("active");
                    });
                });

                window.addEventListener("message", function (e) {
                    if (!e.data || typeof e.data !== "object") return;
                    if (e.data.type === "DREAMSTAY_EASTER_EGG") {
                        const triggerEgg = Reflect.get(window, "playDreamStayEasterEgg");
                        if (typeof triggerEgg === "function") {
                            triggerEgg(e.data.src, e.data.title);
                        }
                    } else if (e.data.type === "DREAMSTAY_AUTH_CHANGED") {
                        window.location.reload();
                    }
                });
            })();
        </script>
        <script src="/Assets/js/nuke_egg.js"></script>
    </form>
</body>
</html>