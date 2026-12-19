<%@ Page Title="Trang Chủ" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="DreamStay.Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <section class="hero-wrapper">
        <div id="heroSlides"></div>

        <div class="hero-glass-box">
            <h1>Sự Sang Trọng Vượt Thời Gian</h1>
            <p>Chào mừng đến với DreamStay, nơi mọi khoảnh khắc là một giấc mơ.</p>

            <div class="quick-filter-grid">
                <div>
                    <label>Địa điểm</label>
                    <asp:DropDownList ID="ddlLocation" runat="server" CssClass="glass-select">
                        <asp:ListItem Text="Mọi địa điểm" Value="" />
                        <asp:ListItem Text="Hạ Long" Value="Hạ Long" />
                        <asp:ListItem Text="Đà Lạt" Value="Đà Lạt" />
                        <asp:ListItem Text="Hồ Chí Minh" Value="Hồ Chí Minh" />
                        <asp:ListItem Text="Cần Thơ" Value="Cần Thơ" />
                        <asp:ListItem Text="Hà Nội" Value="Hà Nội" />
                        <asp:ListItem Text="Huế" Value="Huế" />
                        <asp:ListItem Text="Hải Phòng" Value="Hải Phòng" />
                        <asp:ListItem Text="Phú Quốc" Value="Phú Quốc" />
                        <asp:ListItem Text="Nha Trang" Value="Nha Trang" />
                        <asp:ListItem Text="Quy Nhơn" Value="Quy Nhơn" />
                        <asp:ListItem Text="Vũng Tàu" Value="Vũng Tàu" />
                        <asp:ListItem Text="Hội An" Value="Hội An" />
                        <asp:ListItem Text="Phan Thiết" Value="Phan Thiết" />
                        <asp:ListItem Text="Thanh Hóa" Value="Thanh Hóa" />
                        <asp:ListItem Text="Đà Nẵng" Value="Đà Nẵng" />
                    </asp:DropDownList>
                </div>

                <div>
                    <label>Loại phòng</label>
                    <asp:DropDownList ID="ddlRoomType" runat="server" CssClass="glass-select">
                        <asp:ListItem Text="Mọi loại phòng" Value="" />
                        <asp:ListItem Text="Deluxe Hướng Biển" Value="Deluxe Hướng Biển" />
                        <asp:ListItem Text="Suite Cao Cấp" Value="Suite Cao Cấp" />
                        <asp:ListItem Text="Villa Gia Đình Cổ Điển" Value="Villa Gia Đình Cổ Điển" />
                        <asp:ListItem Text="Standard Hướng Vườn" Value="Standard Hướng Vườn" />
                        <asp:ListItem Text="Presidential Suite" Value="Presidential Suite" />
                    </asp:DropDownList>
                </div>

                <div>
                    <label>Số khách</label>
                    <asp:DropDownList ID="ddlCapacity" runat="server" CssClass="glass-select">
                        <asp:ListItem Text="Mọi số khách" Value="" />
                        <asp:ListItem Text="1 người" Value="1 người" />
                        <asp:ListItem Text="2 người" Value="2 người" />
                        <asp:ListItem Text="3 người" Value="3 người" />
                        <asp:ListItem Text="+4 người" Value="+4 người" />
                    </asp:DropDownList>
                </div>

                <div>
                    <label>Mức giá</label>
                    <asp:DropDownList ID="ddlPriceRange" runat="server" CssClass="glass-select">
                        <asp:ListItem Text="Mọi mức giá" Value="" />
                        <asp:ListItem Text="Dưới 3tr" Value="under3" />
                        <asp:ListItem Text="3tr - 6tr" Value="3to6" />
                        <asp:ListItem Text="Trên 10tr" Value="over10" />
                    </asp:DropDownList>
                </div>

                <div style="display:flex; align-items:flex-end;">
                    <asp:Button ID="btnQuickSearch" runat="server" Text="TÌM PHÒNG NGAY" CssClass="btn-gold" Style="width:100%;" OnClick="btnQuickSearch_Click" />
                </div>
            </div>
        </div>
    </section>

    <script>
        (function () {
            const slideContainer = document.getElementById("heroSlides");
            const totalSlides = 13;
            let currentSlide = 0;

            if (slideContainer) {
                for (let i = 0; i < totalSlides; i++) {
                    const div = document.createElement("div");
                    div.className = "hero-slide" + (i === 0 ? " active" : "");
                    div.style.backgroundImage = `url('/Assets/images/main-background-${i}.png')`;
                    slideContainer.appendChild(div);
                }
            }

            const slides = document.querySelectorAll(".hero-slide");
            if (slides.length > 0) {
                setInterval(() => {
                    slides[currentSlide].classList.remove("active");
                    currentSlide = (currentSlide + 1) % totalSlides;
                    slides[currentSlide].classList.add("active");
                }, 5000);
            }

            let idleSeconds = 0;
            function resetIdleTimer() {
                idleSeconds = 0;
            }

            window.setInterval(() => {
                let st = null;
                try {
                    st = JSON.parse(localStorage.getItem("ds_music_state"));
                } catch (e) { }

                if (!st || !st.playing || st.easterEgg) {
                    return;
                }

                idleSeconds++;
                if (idleSeconds >= 60) {
                    idleSeconds = 0;
                    const triggerEgg = Reflect.get(window, "playDreamStayEasterEgg");
                    if (typeof triggerEgg === "function") {
                        triggerEgg("/Assets/musics/Hope Is the Thing With Feathers.mp3", "Hope Is the Thing With Feathers");
                    }
                }
            }, 1000);

            ["mousemove", "mousedown", "keydown", "scroll", "touchstart"].forEach(evt => {
                document.addEventListener(evt, resetIdleTimer, true);
            });
        })();
    </script>
</asp:Content>