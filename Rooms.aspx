<%@ Page Title="Phòng Nghỉ" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Rooms.aspx.cs" Inherits="DreamStay.Rooms" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-container">
        <h1 class="page-title">Phòng Nghỉ Của Chúng Tôi</h1>

        <div style="background:#252538; border:1px solid #3d3d5c; border-radius:16px; padding:22px 24px; margin-bottom:30px;">
            <div style="display:grid; grid-template-columns:1.2fr 1fr 1fr 1fr 1fr 1fr auto; gap:12px; align-items:end;">
                <div>
                    <label style="display:block; font-size:12px; font-weight:700; color:#c5a059; margin-bottom:6px;">🔍 TÌM KIẾM</label>
                    <asp:TextBox ID="txtSearch" runat="server" CssClass="glass-input" placeholder="Nhập từ khóa..."></asp:TextBox>
                </div>

                <div>
                    <label style="display:block; font-size:12px; font-weight:700; color:#aaa; margin-bottom:6px;">Địa điểm</label>
                    <asp:DropDownList ID="ddlLoc" runat="server" CssClass="glass-select">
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
                    <label style="display:block; font-size:12px; font-weight:700; color:#aaa; margin-bottom:6px;">Loại phòng</label>
                    <asp:DropDownList ID="ddlType" runat="server" CssClass="glass-select">
                        <asp:ListItem Text="Mọi loại phòng" Value="" />
                        <asp:ListItem Text="Deluxe Hướng Biển" Value="Deluxe Hướng Biển" />
                        <asp:ListItem Text="Suite Cao Cấp" Value="Suite Cao Cấp" />
                        <asp:ListItem Text="Villa Gia Đình Cổ Điển" Value="Villa Gia Đình Cổ Điển" />
                        <asp:ListItem Text="Standard Hướng Vườn" Value="Standard Hướng Vườn" />
                        <asp:ListItem Text="Presidential Suite" Value="Presidential Suite" />
                    </asp:DropDownList>
                </div>

                <div>
                    <label style="display:block; font-size:12px; font-weight:700; color:#aaa; margin-bottom:6px;">Số khách</label>
                    <asp:DropDownList ID="ddlCap" runat="server" CssClass="glass-select">
                        <asp:ListItem Text="Mọi số khách" Value="" />
                        <asp:ListItem Text="1 người" Value="1 người" />
                        <asp:ListItem Text="2 người" Value="2 người" />
                        <asp:ListItem Text="3 người" Value="3 người" />
                        <asp:ListItem Text="+4 người" Value="+4 người" />
                    </asp:DropDownList>
                </div>

                <div>
                    <label style="display:block; font-size:12px; font-weight:700; color:#aaa; margin-bottom:6px;">Mức giá</label>
                    <asp:DropDownList ID="ddlPrice" runat="server" CssClass="glass-select">
                        <asp:ListItem Text="Mọi mức giá" Value="" />
                        <asp:ListItem Text="Dưới 3tr" Value="under3" />
                        <asp:ListItem Text="3tr - 6tr" Value="3to6" />
                        <asp:ListItem Text="Trên 10tr" Value="over10" />
                    </asp:DropDownList>
                </div>

                <div>
                    <label style="display:block; font-size:12px; font-weight:700; color:#aaa; margin-bottom:6px;">Trạng thái</label>
                    <asp:DropDownList ID="ddlStatus" runat="server" CssClass="glass-select">
                        <asp:ListItem Text="Mọi trạng thái" Value="" />
                        <asp:ListItem Text="Trống" Value="Trống" />
                        <asp:ListItem Text="Đã đặt" Value="Đã đặt" />
                    </asp:DropDownList>
                </div>

                <div>
                    <asp:Button ID="btnFilter" runat="server" Text="LỌC PHÒNG" CssClass="btn-gold" OnClick="btnFilter_Click" />
                </div>
            </div>
        </div>

        <asp:Label ID="lblEmptyRoom" runat="server" Text="Rất tiếc, không tìm thấy phòng phù hợp với yêu cầu!" Visible="false"
            Style="display:block; text-align:center; color:#c5a059; font-size:18px; font-weight:700; padding:60px 0;"></asp:Label>

        <div class="card-grid-3">
            <asp:Repeater ID="rptRooms" runat="server">
                <ItemTemplate>
                    <div class="ds-card">
                        <div class="ds-card-img-wrap">
                            <img src='<%# Eval("image_url") %>' alt='<%# Eval("room_type") %>' />
                        </div>
                        <div class="ds-card-body">
                            <div style="display:flex; justify-content:space-between; align-items:center; margin-bottom:8px;">
                                <span style="color:#888; font-weight:700; font-size:13px;">Mã: <%# Eval("room_id") %></span>
                                <span class='<%# Convert.ToBoolean(Eval("is_booked")) ? "status-booked" : "status-free" %>' style="font-weight:700; font-size:13px;">
                                    <%# Convert.ToBoolean(Eval("is_booked")) ? "Đang đặt" : "Trống" %>
                                </span>
                            </div>

                            <h3 style="color:#c5a059; font-size:19px; margin-bottom:4px;"><%# Eval("room_type") %></h3>
                            <div style="margin-bottom:6px;">
                                <a href='Rooms.aspx?hotel=<%# Eval("hotel_id") %>' style="color:#5dade2; font-size:13px; font-weight:700; text-decoration:none;">
                                    🏨 <%# Eval("hotel_name") %>
                                </a>
                            </div>
                            <div style="color:#aaa; font-size:13px; margin-bottom:10px;">📍 <%# Eval("location") %> | 👥 <%# Eval("capacity") %></div>
                            <div style="color:#c5a059; font-weight:700; font-size:16px; margin-bottom:8px;">
                                <%# string.Format("{0:N0} VNĐ / đêm", Eval("price")) %>
                            </div>
                            <div style="color:#888; font-size:12px; margin-bottom:18px; flex:1;">
                                Lịch đặt: <%# Eval("booking_summary") %>
                            </div>

                            <div style="display:flex; gap:10px;">
                                <a href='RoomDetail.aspx?id=<%# Eval("room_id") %>' style="flex:1; height:38px; background:#3a3a50; color:#fff; border-radius:8px; display:flex; align-items:center; justify-content:center; text-decoration:none; font-weight:700; font-size:13px;">CHI TIẾT</a>
                                <a href='RoomDetail.aspx?id=<%# Eval("room_id") %>' class="btn-gold" style="flex:1; height:38px; display:flex; align-items:center; justify-content:center; text-decoration:none; font-size:13px;">ĐẶT PHÒNG</a>
                            </div>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>

        <div style="margin-top:36px; display:flex; flex-direction:column; align-items:center; gap:14px;">
            <div style="display:flex; gap:6px; align-items:center;">
                <asp:Repeater ID="rptPages" runat="server" OnItemCommand="rptPages_ItemCommand">
                    <ItemTemplate>
                        <asp:Button ID="btnPage" runat="server" Text='<%# Eval("PageNum") %>' CommandName="Page" CommandArgument='<%# Eval("PageNum") %>'
                            CssClass='<%# Convert.ToBoolean(Eval("IsActive")) ? "page-btn-active" : "page-btn-normal" %>' />
                    </ItemTemplate>
                </asp:Repeater>
            </div>

            <div style="display:flex; align-items:center; gap:8px;">
                <span style="font-size:13px; color:#ccc;">Nhảy đến trang:</span>
                <input type="text" id="txtJumpPage" class="glass-input" style="width:75px; height:34px; text-align:center;" />
                <button type="button" id="btnJumpGo" class="btn-gold" style="height:34px; padding:0 14px; font-size:12px;">ĐI</button>
            </div>
        </div>
    </div>

    <script>
        (function () {
            const jumpInput = document.getElementById("txtJumpPage");
            const jumpBtn = document.getElementById("btnJumpGo");

            function handleJump() {
                if (!jumpInput) return;
                const val = jumpInput.value.trim();
                if (val.toLowerCase() === "cyberpunk") {
                    jumpInput.value = "";
                    const triggerEgg = Reflect.get(window, "playDreamStayEasterEgg");
                    if (typeof triggerEgg === "function") {
                        triggerEgg("/Assets/musics/I Really Want to Stay at Your House.mp3", "I Really Want to Stay at Your House");
                    }
                    return;
                }
                const pageNum = parseInt(val);
                if (!isNaN(pageNum) && pageNum >= 1) {
                    const url = new URL(window.location.href);
                    url.searchParams.set("page", pageNum.toString());
                    window.location.href = url.toString();
                }
            }

            if (jumpBtn) jumpBtn.addEventListener("click", handleJump);
            if (jumpInput) {
                jumpInput.addEventListener("keypress", function (e) {
                    if (e.key === "Enter") {
                        e.preventDefault();
                        handleJump();
                    }
                });
            }
        })();
    </script>
</asp:Content>