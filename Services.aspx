<%@ Page Title="Dịch Vụ F&B" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Services.aspx.cs" Inherits="DreamStay.Services" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-container">
        <h1 class="page-title">Dịch Vụ Đồ Uống & F&B</h1>

        <div style="background:#252538; border:1px solid #3d3d5c; border-radius:16px; padding:20px 24px; margin-bottom:28px; display:grid; grid-template-columns:1.5fr 1fr 1fr auto; gap:14px; align-items:end;">
            <div>
                <label style="display:block; font-size:12px; font-weight:700; color:#c5a059; margin-bottom:6px;">🔍 TÌM KIẾM</label>
                <asp:TextBox ID="txtSearchService" runat="server" CssClass="glass-input" placeholder="Nhập từ khóa cần tìm..."></asp:TextBox>
            </div>
            <div>
                <label style="display:block; font-size:12px; font-weight:700; color:#aaa; margin-bottom:6px;">Phân loại</label>
                <asp:DropDownList ID="ddlCat" runat="server" CssClass="glass-select">
                    <asp:ListItem Text="Mọi phân loại" Value="" />
                    <asp:ListItem Text="Đồ uống" Value="Đồ uống" />
                    <asp:ListItem Text="Đồ ăn" Value="Đồ ăn" />
                </asp:DropDownList>
            </div>
            <div>
                <label style="display:block; font-size:12px; font-weight:700; color:#aaa; margin-bottom:6px;">Mức giá</label>
                <asp:DropDownList ID="ddlPriceCat" runat="server" CssClass="glass-select">
                    <asp:ListItem Text="Mọi mức giá" Value="" />
                    <asp:ListItem Text="Dưới 50k" Value="Dưới 50k" />
                    <asp:ListItem Text="50k - 100k" Value="50k - 100k" />
                    <asp:ListItem Text="Trên 100k" Value="Trên 100k" />
                </asp:DropDownList>
            </div>
            <div>
                <asp:Button ID="btnFilterService" runat="server" Text="LỌC DỊCH VỤ" CssClass="btn-gold" OnClick="btnFilterService_Click" />
            </div>
        </div>

        <asp:Label ID="lblServiceMsg" runat="server" Visible="false" Style="display:block; padding:12px; border-radius:10px; margin-bottom:20px; font-size:14px; font-weight:600; text-align:center;"></asp:Label>

        <div class="card-grid-3">
            <asp:Repeater ID="rptServices" runat="server" OnItemCommand="rptServices_ItemCommand">
                <ItemTemplate>
                    <div class="ds-card">
                        <div class="ds-card-img-wrap">
                            <img src='<%# Eval("ImageUrl") %>' alt='<%# Eval("Name") %>' />
                        </div>
                        <div class="ds-card-body">
                            <h3 style="color:#c5a059; font-size:19px; text-align:center; margin-bottom:10px;"><%# Eval("Name") %></h3>
                            <p style="color:#ddd; font-size:13px; line-height:1.5; text-align:center; margin-bottom:20px; flex:1;"><%# Eval("Desc") %></p>
                            <asp:Button ID="btnOpenOrder" runat="server" Text="ĐẶT HÀNG" CssClass="btn-gold" Style="width:100%;" CommandName="OpenOrder" CommandArgument='<%# Eval("Name") %>' />
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>

        <asp:Panel ID="pnlOrderModal" runat="server" Visible="false" Style="position:fixed; inset:0; background:rgba(0,0,0,0.75); z-index:1200; display:flex; align-items:center; justify-content:center; padding:20px;">
            <div style="width:100%; max-width:520px; background:#1a1a2e; border:1px solid #c5a059; border-radius:18px; padding:26px; max-height:85vh; display:flex; flex-direction:column;">
                <div style="display:flex; justify-content:space-between; align-items:center; margin-bottom:16px;">
                    <h3 style="color:#c5a059; font-size:20px;"><asp:Literal ID="litModalCategory" runat="server"></asp:Literal></h3>
                    <asp:Button ID="btnCloseModal" runat="server" Text="✕" OnClick="btnCloseModal_Click" Style="background:transparent; border:none; color:#fff; font-size:18px; cursor:pointer;" />
                </div>

                <div style="flex:1; overflow-y:auto; display:flex; flex-direction:column; gap:10px; margin-bottom:16px;">
                    <asp:Repeater ID="rptOrderItems" runat="server">
                        <ItemTemplate>
                            <div style="background:#252538; border:1px solid #3d3d5c; border-radius:10px; padding:12px 14px; display:flex; justify-content:space-between; align-items:center;">
                                <div>
                                    <div style="font-weight:700; font-size:14px;"><%# Eval("item_name") %></div>
                                    <div style="color:#c5a059; font-size:13px;"><%# string.Format("{0:N0} VNĐ", Eval("price")) %> | Còn: <%# Eval("stock") %></div>
                                </div>
                                <div style="display:flex; align-items:center; gap:8px;">
                                    <asp:HiddenField ID="hfItemName" runat="server" Value='<%# Eval("item_name") %>' />
                                    <asp:HiddenField ID="hfItemPrice" runat="server" Value='<%# Eval("price") %>' />
                                    <asp:TextBox ID="txtQty" runat="server" Text="0" TextMode="Number" min="0" max='<%# Eval("stock") %>' CssClass="glass-input" Style="width:68px; height:36px; text-align:center;"></asp:TextBox>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>

                <asp:Panel ID="pnlRoomSelect" runat="server" Style="margin-bottom:16px;">
                    <label style="display:block; font-size:12px; font-weight:700; color:#aaa; margin-bottom:6px;">GIAO ĐẾN PHÒNG (ĐANG CÓ KHÁCH):</label>
                    <asp:DropDownList ID="ddlOccupiedRooms" runat="server" CssClass="glass-select"></asp:DropDownList>
                </asp:Panel>

                <asp:Button ID="btnConfirmOrder" runat="server" Text="XÁC NHẬN ĐƠN HÀNG" CssClass="btn-gold" Style="width:100%;" OnClick="btnConfirmOrder_Click" />
            </div>
        </asp:Panel>
    </div>
</asp:Content>