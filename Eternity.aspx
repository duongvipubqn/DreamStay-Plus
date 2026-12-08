<%@ Page Title="ETERNITY Tactix" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Eternity.aspx.cs" Inherits="DreamStay.EternityPage" %>

<asp:Content ID="HeadPart" ContentPlaceHolderID="HeadContent" runat="server">
    <link href="~/Assets/css/eternity.css" rel="stylesheet" runat="server" />
</asp:Content>

<asp:Content ID="MainPart" ContentPlaceHolderID="MainContent" runat="server">
    <div class="et-shell">
        <div class="et-topbar">
            <div class="et-brand-group">
                <a href="Events.aspx" class="et-back-btn">← Sự Kiện</a>
                <div class="et-title">⚡ ETERNITY <span>TACTIX</span></div>
                <span class="et-badge">DreamStay Arena</span>
            </div>

            <div class="et-tabs">
                <button type="button" id="tabArenaBtn" class="et-tab-btn active">🎮 Đấu Trường</button>
                <button type="button" id="tabStudioBtn" class="et-tab-btn">🛠️ Chỉ Số & Xưởng Giày</button>
            </div>

            <div class="et-controls-right">
                <select id="selHero" class="et-select" title="Chọn Tướng"></select>
                <select id="selMap" class="et-select" title="Chọn Bản Đồ">
                    <option value="sanctum">🏛️ Thánh Đường Đá Cổ</option>
                    <option value="garden">🌿 Vườn Địa Đàng</option>
                    <option value="abyss">🕳️ Thành Lũy Vực Sâu</option>
                </select>
                <div class="et-ap-pill">
                    <span>AP</span>
                    <div class="et-ap-dots" id="apDots"></div>
                    <span id="apText" style="color:#c5a059;">10/20</span>
                </div>
            </div>
        </div>

        <!-- ARENA VIEW -->
        <div id="arenaView" class="et-arena">
            <aside class="et-panel">
                <div class="et-section-head"><span>👤 Hồ Sơ Tướng</span></div>
                <div class="et-hero-card">
                    <div class="et-avatar" id="heroAvatar">🗡️</div>
                    <div>
                        <div id="heroName" style="font-size:13px; font-weight:700;">Vergo</div>
                        <div id="heroRole" style="font-size:11px; color:#c5a059;">Tactician</div>
                    </div>
                </div>

                <div class="et-bars" id="heroBars"></div>

                <div class="et-section-head">
                    <span>🥾 Trang Bị Giày</span>
                    <button type="button" id="btnQuickForge" class="et-mini-btn">Chỉnh Giày</button>
                </div>
                <div class="et-boot-pill">
                    <span id="bootSummary">🥾 Bốt Hành Quân DreamStay</span>
                </div>

                <div class="et-section-head"><span>📊 Ma Trận Chỉ Số (StatEngine)</span></div>
                <div class="et-stat-grid" id="statGrid"></div>
            </aside>

            <section class="et-center-col">
                <div class="et-timeline">
                    <span style="font-size:11px; font-weight:700; color:#c5a059; white-space:nowrap;">⏱️ THỨ TỰ HÀNH ĐỘNG</span>
                    <div class="et-timeline-items" id="timelineItems"></div>
                    <span id="turnBadge" style="font-size:11px; font-weight:700; color:#fff; white-space:nowrap;">Lượt 1</span>
                </div>

                <div class="et-board-wrap">
                    <svg id="hexBoardSvg" viewBox="-290 -240 580 480"></svg>
                    <div class="et-board-legend">
                        <span>🟩 Đi miễn phí (≤MOV)</span>
                        <span>🟨 Tốn 1 AP</span>
                        <span>🧱 Tường (Chắn tầm)</span>
                        <span>🌿 Bụi (+25 EVA)</span>
                        <span>✴️ Bẫy Gai (-70 HP)</span>
                    </div>
                    <div class="et-coord-pill" id="coordHover">Chọn ô hoặc kỹ năng</div>

                    <div class="et-banner-result" id="matchResultBanner">
                        <div id="resultIcon" style="font-size:52px;">🏆</div>
                        <h2 id="resultTitle" style="color:#c5a059; font-size:26px;">CHIẾN THẮNG!</h2>
                        <p id="resultSub" style="color:#ddd; font-size:14px; max-width:420px;"></p>
                        <button type="button" id="btnBannerReset" class="et-btn-gold">⚔️ Đấu Lại Ngay</button>
                    </div>
                </div>

                <div class="et-dock">
                    <div class="et-skill-list" id="actionDock"></div>
                    <div class="et-turn-controls">
                        <button type="button" id="btnEndTurn" class="et-btn-gold">⌛ Kết Lượt (+10 AP)</button>
                        <button type="button" id="btnResetMatch" class="et-btn-secondary">🔄 Reset Ván Đấu</button>
                    </div>
                </div>
            </section>

            <aside class="et-panel">
                <div class="et-section-head"><span>⚔️ Giám Sát Thực Thể</span></div>
                <div id="vitalsList" style="display:flex; flex-direction:column; gap:8px;"></div>

                <div class="et-section-head"><span>🎯 Xem Trước Sát Thương</span></div>
                <div class="et-preview-box" id="damagePreviewBox">
                    Chọn một kỹ năng tấn công và rê chuột vào kẻ địch để xem tính toán từ <strong>CombatEngine</strong>.
                </div>

                <div class="et-section-head"><span>📜 Nhật Ký Chiến Đấu</span></div>
                <div class="et-log-list" id="combatLogList"></div>
            </aside>
        </div>

        <!-- STUDIO & BOOTS FORGE VIEW -->
        <div id="studioView" class="et-studio">
            <section class="et-panel">
                <div class="et-section-head">
                    <span>🧬 Phân Bổ CoreStats (60 Điểm)</span>
                    <span id="coreBudgetBadge" style="color:#2ecc71;">60 / 60</span>
                </div>
                <p style="font-size:11px; color:#bbb;">Mọi thay đổi đều tính toán trực tiếp bằng <code>StatEngine.CalculateBaseStats</code> trên C# server.</p>
                <div id="coreAllocator" style="display:flex; flex-direction:column; gap:8px;"></div>
                <button type="button" id="btnResetCore" class="et-btn-secondary">↺ Khôi phục chỉ số mặc định của tướng</button>
            </section>

            <section class="et-panel">
                <div class="et-section-head"><span>🛠️ Xưởng Chế Tác Giày Tác Chiến</span></div>
                <div class="et-boot-cat" id="bootCatSelector">
                    <div class="et-cat-card active" data-cat="standard">
                        <div style="font-weight:700; color:#c5a059;">🥾 Phổ Thông</div>
                        <div style="color:#ccc; margin-top:4px;">+1 MOV & +1 Chỉ số</div>
                    </div>
                    <div class="et-cat-card" data-cat="mobility">
                        <div style="font-weight:700; color:#c5a059;">👟 Cơ Động</div>
                        <div style="color:#ccc; margin-top:4px;">+2 MOV (Tốc chiến)</div>
                    </div>
                    <div class="et-cat-card" data-cat="specialized">
                        <div style="font-weight:700; color:#c5a059;">👢 Đặc Chủng</div>
                        <div style="color:#ccc; margin-top:4px;">0 MOV & +2 Chỉ số</div>
                    </div>
                </div>

                <div style="display:grid; grid-template-columns:1fr 1fr; gap:10px; margin-top:6px;">
                    <div>
                        <label style="font-size:11px; color:#c5a059; font-weight:700;">Tên Giày</label>
                        <input type="text" id="inpBootName" class="et-select" style="width:100%; margin-top:4px;" value="Bốt Hành Quân DreamStay" />
                    </div>
                    <div>
                        <label style="font-size:11px; color:#c5a059; font-weight:700;">Biểu Tượng</label>
                        <select id="selBootIcon" class="et-select" style="width:100%; margin-top:4px;">
                            <option value="🥾">🥾 Bốt Hành Quân</option>
                            <option value="👟">👟 Giày Cơ Động</option>
                            <option value="👢">👢 Ủng Chiến Binh</option>
                            <option value="⚡">⚡ Lôi Ảnh Bứt Tốc</option>
                        </select>
                    </div>
                </div>

                <div id="bootStatSelectors" style="display:grid; grid-template-columns:1fr 1fr; gap:10px;">
                    <div id="wrapStat1">
                        <label style="font-size:11px; color:#c5a059; font-weight:700;">Chỉ số phụ 1</label>
                        <select id="selBootStat1" class="et-select" style="width:100%; margin-top:4px;">
                            <option value="PATK">+28 PATK (Công Vật Lý)</option>
                            <option value="MATK">+28 MATK (Công Phép)</option>
                            <option value="PDEF">+32 PDEF (Giáp Vật Lý)</option>
                            <option value="MDEF">+32 MDEF (Kháng Phép)</option>
                            <option value="SPD">+15 SPD (Tốc Độ)</option>
                            <option value="CRT">+12% CRT (Chí Mạng)</option>
                            <option value="HP">+180 HP (Sinh Lực)</option>
                        </select>
                    </div>
                    <div id="wrapStat2" style="display:none;">
                        <label style="font-size:11px; color:#c5a059; font-weight:700;">Chỉ số phụ 2</label>
                        <select id="selBootStat2" class="et-select" style="width:100%; margin-top:4px;">
                            <option value="SPD">+15 SPD (Tốc Độ)</option>
                            <option value="CRT">+12% CRT (Chí Mạng)</option>
                            <option value="PATK">+28 PATK (Công Vật Lý)</option>
                            <option value="MATK">+28 MATK (Công Phép)</option>
                            <option value="PDEF">+32 PDEF (Giáp Vật Lý)</option>
                            <option value="MDEF">+32 MDEF (Kháng Phép)</option>
                            <option value="HP">+180 HP (Sinh Lực)</option>
                        </select>
                    </div>
                </div>

                <button type="button" id="btnApplyBuild" class="et-btn-gold" style="margin-top:auto; padding:12px;">
                    ⚔️ ÁP DỤNG CẤU HÌNH & VÀO ĐẤU TRƯỜNG
                </button>
            </section>

            <section class="et-panel">
                <div class="et-section-head"><span>📊 Xem Trước Toàn Bộ Chỉ Số</span></div>
                <div class="et-stat-grid" id="studioStatPreview"></div>
            </section>
        </div>
    </div>

    <script src="<%= ResolveUrl("~/Assets/js/eternity.js") %>"></script>
</asp:Content>
