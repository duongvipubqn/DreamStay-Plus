<%@ Page Title="Hồ Sơ Cá Nhân" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="DreamStay.Profile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-container">
        <div style="max-width:960px; margin:0 auto; background:#252538; border:1px solid #3d3d5c; border-radius:20px; padding:32px;">
            
            <div style="display:flex; gap:10px; margin-bottom:28px; background:#131324; padding:6px; border-radius:12px;">
                <asp:Button ID="btnTabInfo" runat="server" Text="👤 THÔNG TIN" OnClick="SwitchProfileTab_Click" CommandArgument="info" Style="flex:1; height:42px; border:none; border-radius:8px; font-weight:700; cursor:pointer;" />
                <asp:Button ID="btnTabHistory" runat="server" Text="📜 LỊCH SỬ ĐẶT" OnClick="SwitchProfileTab_Click" CommandArgument="history" Style="flex:1; height:42px; border:none; border-radius:8px; font-weight:700; cursor:pointer;" />
                <asp:Button ID="btnTabCoupons" runat="server" Text="🎁 KHO VOUCHER" OnClick="SwitchProfileTab_Click" CommandArgument="coupons" Style="flex:1; height:42px; border:none; border-radius:8px; font-weight:700; cursor:pointer;" />
                <asp:Button ID="btnTabPartner" runat="server" Text="🏨 ĐỐI TÁC SÀN" OnClick="SwitchProfileTab_Click" CommandArgument="partner" Style="flex:1; height:42px; border:none; border-radius:8px; font-weight:700; cursor:pointer;" />
            </div>

            <asp:Label ID="lblProfileMsg" runat="server" Visible="false" Style="display:block; padding:12px; border-radius:10px; margin-bottom:20px; font-size:13px; font-weight:600; text-align:center;"></asp:Label>

            <asp:Panel ID="pnlInfo" runat="server">
                <div style="display:grid; grid-template-columns:280px 1fr; gap:36px; align-items:start;">
                    <div style="text-align:center;">
                        <asp:Image ID="imgProfileAvatar" runat="server" Style="width:240px; height:240px; border-radius:16px; border:2px solid #c5a059; object-fit:cover; margin-bottom:14px; background:#131324;" />
                        <div style="margin-bottom:10px;">
                            <asp:FileUpload ID="fuAvatar" runat="server" Style="color:#ccc; font-size:12px; width:100%;" />
                        </div>
                        <div style="display:flex; gap:8px; justify-content:center;">
                            <asp:Button ID="btnUploadAvatar" runat="server" Text="ĐỔI ẢNH" CssClass="btn-gold" Style="height:36px; padding:0 14px; font-size:12px;" OnClick="btnUploadAvatar_Click" />
                            <asp:Button ID="btnDeleteAvatar" runat="server" Text="XÓA ẢNH" OnClick="btnDeleteAvatar_Click" Style="height:36px; padding:0 14px; font-size:12px; background:#e74c3c; color:#fff; border:none; border-radius:10px; font-weight:700; cursor:pointer;" />
                        </div>
                    </div>

                    <div>
                        <h2 style="color:#c5a059; font-size:24px; margin-bottom:6px;">
                            <asp:Literal ID="litFullNameTitle" runat="server"></asp:Literal>
                        </h2>
                        <p style="color:#aaa; font-size:14px; margin-bottom:22px;">
                            Quyền hạn: <strong style="color:#fff;"><asp:Literal ID="litRole" runat="server"></asp:Literal></strong> | 
                            Hạng thành viên: <strong style="color:#c5a059;"><asp:Literal ID="litRank" runat="server"></asp:Literal></strong>
                        </p>

                        <div style="display:grid; grid-template-columns:1fr 1fr; gap:14px; margin-bottom:14px;">
                            <div>
                                <label style="display:block; font-size:12px; color:#aaa; margin-bottom:6px;">Họ và Tên</label>
                                <asp:TextBox ID="txtEditName" runat="server" CssClass="glass-input"></asp:TextBox>
                            </div>
                            <div>
                                <label style="display:block; font-size:12px; color:#aaa; margin-bottom:6px;">Email</label>
                                <asp:TextBox ID="txtEditEmail" runat="server" CssClass="glass-input"></asp:TextBox>
                            </div>
                        </div>

                        <div style="display:grid; grid-template-columns:1fr 1fr; gap:14px; margin-bottom:22px;">
                            <div>
                                <label style="display:block; font-size:12px; color:#aaa; margin-bottom:6px;">Số điện thoại</label>
                                <asp:TextBox ID="txtEditPhone" runat="server" CssClass="glass-input"></asp:TextBox>
                            </div>
                            <div>
                                <label style="display:block; font-size:12px; color:#aaa; margin-bottom:6px;">Mật khẩu mới (bỏ trống nếu không đổi)</label>
                                <asp:TextBox ID="txtEditNewPass" runat="server" CssClass="glass-input" TextMode="Password"></asp:TextBox>
                            </div>
                        </div>

                        <div style="display:flex; gap:12px;">
                            <asp:Button ID="btnSaveProfile" runat="server" Text="LƯU THAY ĐỔI" CssClass="btn-gold" OnClick="btnSaveProfile_Click" />
                            <asp:Button ID="btnLogout" runat="server" Text="ĐĂNG XUẤT" OnClick="btnLogout_Click" Style="height:44px; padding:0 24px; background:#e74c3c; color:#fff; border:none; border-radius:10px; font-weight:700; cursor:pointer;" />
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <asp:Panel ID="pnlHistory" runat="server" Visible="false">
                <asp:GridView ID="gvBookings" runat="server" AutoGenerateColumns="false" Width="100%" GridLines="None"
                    EmptyDataText="Bạn chưa có lịch sử đặt phòng nào."
                    HeaderStyle-BackColor="#131324" HeaderStyle-ForeColor="#c5a059" HeaderStyle-Height="44px"
                    RowStyle-BackColor="#1a1a2e" AlternatingRowStyle-BackColor="#202036" RowStyle-Height="42px">
                    <Columns>
                        <asp:BoundField DataField="id" HeaderText="MÃ ĐƠN" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="room_id" HeaderText="PHÒNG" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="checkin_date" HeaderText="NGÀY NHẬN" DataFormatString="{0:dd/MM/yyyy}" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="checkout_date" HeaderText="NGÀY TRẢ" DataFormatString="{0:dd/MM/yyyy}" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="total_price" HeaderText="TỔNG TIỀN (VNĐ)" DataFormatString="{0:N0}" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="status" HeaderText="TRẠNG THÁI" ItemStyle-HorizontalAlign="Center" />
                    </Columns>
                </asp:GridView>
            </asp:Panel>

            <asp:Panel ID="pnlCoupons" runat="server" Visible="false">
                <asp:Repeater ID="rptCoupons" runat="server" OnItemCommand="rptCoupons_ItemCommand">
                    <ItemTemplate>
                        <div style="background:#131324; border:1px solid #3d3d5c; border-radius:12px; padding:16px 20px; margin-bottom:12px; display:flex; justify-content:space-between; align-items:center;">
                            <div style="display:flex; align-items:center; gap:16px;">
                                <span style="font-size:32px;">🎟️</span>
                                <div>
                                    <div style="color:#c5a059; font-weight:700; font-size:16px;">Code: <%# Eval("code") %> (-<%# Eval("discount_percent") %>%)</div>
                                    <div style="color:#ccc; font-size:13px;"><%# Eval("description") %></div>
                                </div>
                            </div>
                            <asp:Button ID="btnUseCoupon" runat="server" Text="DÙNG NGAY" CommandName="UseCoupon"
                                CommandArgument='<%# Eval("code") + "|" + Eval("discount_percent") %>'
                                Style="background:transparent; border:1px solid #c5a059; color:#c5a059; padding:8px 18px; border-radius:8px; font-weight:700; cursor:pointer;" />
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
                <asp:Label ID="lblNoCoupon" runat="server" Text="Bạn chưa có voucher nào. Hãy tham gia sự kiện để nhận quà!" Visible="false" Style="display:block; text-align:center; color:#888; padding:40px 0;"></asp:Label>
            </asp:Panel>

            <asp:Panel ID="pnlPartner" runat="server" Visible="false">
                <div style="max-width:560px; margin:0 auto;">
                    <h2 style="color:#c5a059; font-size:22px; margin-bottom:8px; text-align:center;">Đăng Ký Mở Kênh Khách Sạn Đối Tác</h2>
                    <p style="color:#aaa; font-size:13px; text-align:center; margin-bottom:22px;">
                        Sau khi gửi yêu cầu và được Quản trị Sàn phê duyệt, tài khoản của bạn sẽ trở thành Quản lý Cơ sở (Hotel Manager) với không gian quản trị riêng biệt.
                    </p>

                    <asp:Literal ID="litPartnerStatus" runat="server"></asp:Literal>

                    <asp:Panel ID="pnlPartnerForm" runat="server">
                        <div style="display:flex; flex-direction:column; gap:14px; margin-bottom:20px;">
                            <div>
                                <label style="display:block; font-size:12px; color:#aaa; margin-bottom:6px;">Tên Khách Sạn / Khu Nghỉ Dưỡng</label>
                                <asp:TextBox ID="txtPartnerHotelName" runat="server" CssClass="glass-input" placeholder="VD: Luminara Boutique Đà Lạt"></asp:TextBox>
                            </div>
                            <div>
                                <label style="display:block; font-size:12px; color:#aaa; margin-bottom:6px;">Tỉnh / Thành phố tọa lạc</label>
                                <asp:TextBox ID="txtPartnerLocation" runat="server" CssClass="glass-input" placeholder="VD: Đà Lạt"></asp:TextBox>
                            </div>
                            <div>
                                <label style="display:block; font-size:12px; color:#aaa; margin-bottom:6px;">Mô tả giới thiệu cơ sở</label>
                                <asp:TextBox ID="txtPartnerDesc" runat="server" TextMode="MultiLine" Rows="3" CssClass="glass-input" Style="height:90px; padding:12px; resize:none;" placeholder="Mô tả quy mô, phong cách kiến trúc..."></asp:TextBox>
                            </div>
                        </div>
                        <asp:Button ID="btnRegisterPartner" runat="server" Text="GỬI HỒ SƠ ĐĂNG KÝ ĐỐI TÁC" CssClass="btn-gold" Style="width:100%;" OnClick="btnRegisterPartner_Click" />
                    </asp:Panel>
                </div>
            </asp:Panel>
        </div>
    </div>
</asp:Content>