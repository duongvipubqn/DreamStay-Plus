<%@ Page Title="Giới Thiệu" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="About.aspx.cs" Inherits="DreamStay.About" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-container">
        <div class="ds-split-grid" style="align-items:center; margin-bottom:3.5rem;">
            <div style="background:#252538; border:3px solid #c5a059; border-radius:16px; padding:6px; overflow:hidden;">
                <img src="Assets/images/about-main.png" alt="DreamStay" style="width:100%; height:22.5rem; object-fit:cover; border-radius:10px; display:block;" />
            </div>

            <div>
                <h1 style="font-size:38px; margin-bottom:8px;">DreamStay</h1>
                <h3 style="color:#c5a059; font-size:20px; margin-bottom:18px;">Khám Phá Di Sản Của Sự Tinh Tế</h3>
                <p style="color:#ccc; font-size:14px; line-height:1.7; margin-bottom:22px;">
                    Tọa lạc tại vị trí đắc địa, DreamStay là sự giao thoa hoàn hảo giữa kiến trúc cổ điển và tiện nghi hiện đại. Chúng tôi mang đến một không gian nghỉ dưỡng sang trọng, ấm cúng và tinh tế, cam kết đem lại cho quý khách một kỳ nghỉ khó quên.
                </p>
            </div>
        </div>

        <h2 class="page-title">Khu Trưng Bày Huyền Thoại</h2>

        <div class="card-grid-3" id="legendGallery" style="grid-template-columns: repeat(3, minmax(0, 1fr));">
            <div class="ds-card gallery-card" data-idx="0" style="cursor:pointer;">
                <div class="ds-card-img-wrap"><img src="Assets/images/about-kingdom-two-crowns.png" alt="Kingdom Two Crowns" /></div>
                <div class="ds-card-body"><h3 style="color:#c5a059; text-align:center; font-size:18px;">Kingdom Two Crowns</h3></div>
            </div>
            <div class="ds-card gallery-card" data-idx="1" style="cursor:pointer;">
                <div class="ds-card-img-wrap"><img src="Assets/images/about-detroit-become-human.png" alt="Detroit: Become Human" /></div>
                <div class="ds-card-body"><h3 style="color:#c5a059; text-align:center; font-size:18px;">Detroit: Become Human</h3></div>
            </div>
            <div class="ds-card gallery-card" data-idx="2" style="cursor:pointer;">
                <div class="ds-card-img-wrap"><img src="Assets/images/about-stardew-valley.png" alt="Stardew Valley" /></div>
                <div class="ds-card-body"><h3 style="color:#c5a059; text-align:center; font-size:18px;">Stardew Valley</h3></div>
            </div>
            <div class="ds-card gallery-card" data-idx="3" style="cursor:pointer;">
                <div class="ds-card-img-wrap"><img src="Assets/images/about-epic-battle-fantasy-5.png" alt="Epic Battle Fantasy 5" /></div>
                <div class="ds-card-body"><h3 style="color:#c5a059; text-align:center; font-size:18px;">Epic Battle Fantasy 5</h3></div>
            </div>
            <div class="ds-card gallery-card" data-idx="4" id="hi3Card" style="cursor:pointer;">
                <div class="ds-card-img-wrap"><img id="hi3Img" src="Assets/images/about-honkai-impact-3rd.png" alt="Honkai Impact 3rd" /></div>
                <div class="ds-card-body"><h3 id="hi3Title" style="color:#c5a059; text-align:center; font-size:18px;">Honkai Impact 3rd</h3></div>
            </div>
            <div class="ds-card gallery-card" data-idx="5" style="cursor:pointer;">
                <div class="ds-card-img-wrap"><img src="Assets/images/about-katana-zero.png" alt="Katana Zero" /></div>
                <div class="ds-card-body"><h3 style="color:#c5a059; text-align:center; font-size:18px;">Katana Zero</h3></div>
            </div>
            <div class="ds-card gallery-card" data-idx="6" style="cursor:pointer;">
                <div class="ds-card-img-wrap"><img src="Assets/images/about-minecraft.png" alt="Minecraft" /></div>
                <div class="ds-card-body"><h3 style="color:#c5a059; text-align:center; font-size:18px;">Minecraft</h3></div>
            </div>
            <div class="ds-card gallery-card" data-idx="7" style="cursor:pointer;">
                <div class="ds-card-img-wrap"><img src="Assets/images/about-baldurs-gate-3.png" alt="Baldur's Gate 3" /></div>
                <div class="ds-card-body"><h3 style="color:#c5a059; text-align:center; font-size:18px;">Baldur's Gate 3</h3></div>
            </div>
            <div class="ds-card gallery-card" data-idx="8" style="cursor:pointer;">
                <div class="ds-card-img-wrap"><img src="Assets/images/about-muse-dash.png" alt="Muse Dash" /></div>
                <div class="ds-card-body"><h3 style="color:#c5a059; text-align:center; font-size:18px;">Muse Dash</h3></div>
            </div>
        </div>
    </div>

    <script>
        (function () {
            const targetIndices = new Set([0, 2, 3, 5, 6, 8]);
            const clickedIndices = new Set();
            let finalLessonActive = false;

            const hi3Img = document.getElementById("hi3Img");
            const hi3Title = document.getElementById("hi3Title");

            function resetHI3() {
                finalLessonActive = false;
                clickedIndices.clear();
                if (hi3Img) hi3Img.setAttribute("src", "Assets/images/about-honkai-impact-3rd.png");
                if (hi3Title) hi3Title.textContent = "Honkai Impact 3rd";
            }

            document.querySelectorAll(".gallery-card").forEach(card => {
                card.addEventListener("click", function () {
                    const idx = parseInt(card.getAttribute("data-idx") || "-1");
                    if (targetIndices.has(idx)) {
                        if (clickedIndices.has(idx)) {
                            resetHI3();
                        } else {
                            clickedIndices.add(idx);
                            if (clickedIndices.size === 6) {
                                finalLessonActive = true;
                                if (hi3Img) hi3Img.setAttribute("src", "Assets/images/final-lesson.png");
                                if (hi3Title) hi3Title.textContent = "Final Lesson";
                            }
                        }
                    } else if (idx === 4 && finalLessonActive) {
                        const triggerEgg = Reflect.get(window, "playDreamStayEasterEgg");
                        if (typeof triggerEgg === "function") {
                            triggerEgg("/Assets/musics/Nightglow.mp3", "Nightglow");
                        }
                        resetHI3();
                    }
                });
            });
        })();
    </script>
</asp:Content>