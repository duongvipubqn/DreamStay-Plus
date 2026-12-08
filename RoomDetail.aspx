<%@ Page Title="Chi Tiết Phòng" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="RoomDetail.aspx.cs" Inherits="DreamStay.RoomDetail" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-container">
        <a href="Rooms.aspx" style="display:inline-block; color:#c5a059; font-weight:700; text-decoration:none; margin-bottom:20px;">← QUAY LẠI DANH SÁCH</a>

        <div style="background:#252538; border:1px solid #3d3d5c; border-radius:20px; padding:34px; display:grid; grid-template-columns:1fr 1.1fr; gap:36px;">
            <div>
                <asp:Image ID="imgRoom" runat="server" Style="width:100%; height:360px; object-fit:cover; border-radius:16px; border:2px solid #c5a059;" />

                <div style="background:#131324; border:1px solid #3d3d5c; border-radius:12px; padding:18px; margin-top:20px;">
                    <h4 style="color:#c5a059; margin-bottom:10px; font-size:15px;">📅 Lịch đặt đã có cho phòng này:</h4>
                    <asp:Repeater ID="rptSchedule" runat="server">
                        <ItemTemplate>
                            <div style="color:#ccc; font-size:13px; padding:4px 0;">
                                • <%# string.Format("{0:dd/MM/yyyy}", Eval("checkin_date")) %> → <%# string.Format("{0:dd/MM/yyyy}", Eval("checkout_date")) %> (<%# Eval("status") %>)
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                    <asp:Label ID="lblNoSchedule" runat="server" Text="Chưa có lịch đặt nào." Visible="false" Style="color:#888; font-size:13px;"></asp:Label>
                </div>
            </div>

            <div>
                <h1 style="color:#c5a059; font-size:32px; margin-bottom:6px;">
                    <asp:Literal ID="litRoomType" runat="server"></asp:Literal>
                </h1>
                <div style="color:#888; font-size:14px; margin-bottom:18px;">
                    Mã phòng: <strong><asp:Literal ID="litRoomId" runat="server"></asp:Literal></strong>
                </div>

                <div style="display:flex; flex-direction:column; gap:8px; font-size:16px; font-weight:600; margin-bottom:18px;">
                    <div style="color:#5dade2;">🏨 Đơn vị cung cấp: <asp:HyperLink ID="lnkHotelChannel" runat="server" Style="color:#5dade2; text-decoration:underline;"></asp:HyperLink></div>
                    <div>📍 Địa điểm: <asp:Literal ID="litLocation" runat="server"></asp:Literal></div>
                    <div>👥 Sức chứa: <asp:Literal ID="litCapacity" runat="server"></asp:Literal></div>
                    <div style="color:#c5a059;">💳 Giá niêm yết: <asp:Literal ID="litPrice" runat="server"></asp:Literal> VNĐ / đêm</div>
                    <div>✨ Trạng thái hôm nay: <asp:Label ID="lblCurrentStatus" runat="server"></asp:Label></div>
                </div>

                <p style="color:#aaa; font-size:14px; line-height:1.6; margin-bottom:24px;">
                    Trải nghiệm không gian nghỉ dưỡng đẳng cấp tại DreamStay. Phòng được trang bị nội thất cao cấp, hệ thống điều hòa trung tâm, tivi màn hình lớn và ban công với tầm nhìn tuyệt đẹp. Dịch vụ dọn phòng 24/7 đảm bảo không gian luôn sạch sẽ và thơm mát.
                </p>

                <asp:Label ID="lblBookingMsg" runat="server" Visible="false" Style="display:block; padding:12px; border-radius:10px; margin-bottom:16px; font-size:13px; font-weight:600;"></asp:Label>

                <div style="background:#131324; border:1px solid #3d3d5c; border-radius:14px; padding:20px; margin-bottom:20px;">
                    <div style="display:grid; grid-template-columns:1fr 1fr; gap:16px; margin-bottom:16px;">
                        <div>
                            <label style="display:block; font-size:12px; font-weight:700; color:#aaa; margin-bottom:6px;">NGÀY NHẬN PHÒNG</label>
                            <asp:TextBox ID="txtCheckIn" runat="server" TextMode="Date" CssClass="glass-input"></asp:TextBox>
                        </div>
                        <div>
                            <label style="display:block; font-size:12px; font-weight:700; color:#aaa; margin-bottom:6px;">NGÀY TRẢ PHÒNG</label>
                            <asp:TextBox ID="txtCheckOut" runat="server" TextMode="Date" CssClass="glass-input"></asp:TextBox>
                        </div>
                    </div>

                    <div id="pricePreviewBox" style="text-align:right; font-size:16px; font-weight:700; color:#c5a059;"></div>
                </div>

                <asp:Button ID="btnConfirmBooking" runat="server" Text="XÁC NHẬN ĐẶT PHÒNG NGAY" CssClass="btn-gold" Style="width:100%; height:50px; font-size:15px;" OnClick="btnConfirmBooking_Click" />
            </div>
        </div>
    </div>

    <asp:HiddenField ID="hfUnitPrice" runat="server" Value="0" />
    <asp:HiddenField ID="hfDiscountPct" runat="server" Value="0" />
    <asp:HiddenField ID="hfCouponCode" runat="server" Value="" />

    <script>
        (function () {
            const inEl = document.getElementById("<%= txtCheckIn.ClientID %>");
            const outEl = document.getElementById("<%= txtCheckOut.ClientID %>");
            const priceEl = document.getElementById("<%= hfUnitPrice.ClientID %>");
            const discEl = document.getElementById("<%= hfDiscountPct.ClientID %>");
            const codeEl = document.getElementById("<%= hfCouponCode.ClientID %>");
            const previewEl = document.getElementById("pricePreviewBox");

            function updatePrice() {
                if (!inEl || !outEl || !priceEl || !previewEl) return;
                const d1 = new Date(inEl.value);
                const d2 = new Date(outEl.value);
                const unitPrice = parseFloat(priceEl.value) || 0;
                const disc = parseFloat(discEl ? discEl.value : "0") || 0;
                const code = codeEl ? codeEl.value : "";

                if (isNaN(d1.getTime()) || isNaN(d2.getTime()) || d2 <= d1) {
                    previewEl.textContent = "Ngày trả phòng phải sau ngày nhận phòng!";
                    previewEl.style.color = "#e74c3c";
                    return;
                }

                const days = Math.round((d2.getTime() - d1.getTime()) / (1000 * 60 * 60 * 24));
                let total = days * unitPrice;
                if (disc > 0 && code) {
                    total = total - (total * (disc / 100));
                    previewEl.textContent = `Tổng (${days} đêm, áp mã ${code} -${disc}%): ${Math.round(total).toLocaleString("vi-VN")} VNĐ`;
                } else {
                    previewEl.textContent = `Tổng (${days} đêm): ${Math.round(total).toLocaleString("vi-VN")} VNĐ`;
                }
                previewEl.style.color = "#c5a059";
            }

            if (inEl) inEl.addEventListener("change", updatePrice);
            if (outEl) outEl.addEventListener("change", updatePrice);
            updatePrice();
        })();
    </script>
</asp:Content>