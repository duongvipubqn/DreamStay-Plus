<%@ Page Title="Tiện Ích" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Utilities.aspx.cs" Inherits="DreamStay.Utilities" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-container">
        <h1 class="page-title">Tiện Ích Cao Cấp</h1>

        <div style="background:#252538; border:1px solid #3d3d5c; border-radius:16px; padding:20px 24px; margin-bottom:28px; display:grid; grid-template-columns:1.4fr 1fr 1fr 1fr auto; gap:12px; align-items:end;">
            <div>
                <label style="display:block; font-size:12px; font-weight:700; color:#c5a059; margin-bottom:6px;">🔍 TÌM KIẾM</label>
                <asp:TextBox ID="txtSearchUtil" runat="server" CssClass="glass-input" placeholder="Nhập từ khóa cần tìm..."></asp:TextBox>
            </div>
            <div>
                <label style="display:block; font-size:12px; font-weight:700; color:#aaa; margin-bottom:6px;">Khu vực</label>
                <asp:DropDownList ID="ddlArea" runat="server" CssClass="glass-select">
                    <asp:ListItem Text="Mọi khu vực" Value="" />
                    <asp:ListItem Text="Trong nhà" Value="Trong nhà" />
                    <asp:ListItem Text="Ngoài trời" Value="Ngoài trời" />
                </asp:DropDownList>
            </div>
            <div>
                <label style="display:block; font-size:12px; font-weight:700; color:#aaa; margin-bottom:6px;">Trạng thái</label>
                <asp:DropDownList ID="ddlUtilStatus" runat="server" CssClass="glass-select">
                    <asp:ListItem Text="Mọi trạng thái" Value="" />
                    <asp:ListItem Text="Hoạt động" Value="Hoạt động" />
                    <asp:ListItem Text="Bảo trì" Value="Bảo trì" />
                </asp:DropDownList>
            </div>
            <div>
                <label style="display:block; font-size:12px; font-weight:700; color:#aaa; margin-bottom:6px;">Nhiệt độ</label>
                <asp:DropDownList ID="ddlTemp" runat="server" CssClass="glass-select">
                    <asp:ListItem Text="Mọi nhiệt độ" Value="" />
                    <asp:ListItem Text="Mát/Lạnh" Value="Mát/Lạnh" />
                    <asp:ListItem Text="Ấm/Nóng" Value="Ấm/Nóng" />
                </asp:DropDownList>
            </div>
            <div>
                <asp:Button ID="btnFilterUtil" runat="server" Text="LỌC TIỆN ÍCH" CssClass="btn-gold" OnClick="btnFilterUtil_Click" />
            </div>
        </div>

        <asp:Label ID="lblUtilMsg" runat="server" Visible="false" Style="display:block; padding:12px; border-radius:10px; margin-bottom:20px; font-size:14px; font-weight:600; text-align:center;"></asp:Label>

        <div class="card-grid-3">
            <asp:Repeater ID="rptUtilities" runat="server" OnItemCommand="rptUtilities_ItemCommand">
                <ItemTemplate>
                    <div class="ds-card">
                        <div class="ds-card-img-wrap util-img-trigger" data-temp='<%# Eval("Temp") %>' style="cursor:pointer;">
                            <img src='<%# Eval("ImageUrl") %>' alt='<%# Eval("Name") %>' />
                        </div>
                        <div class="ds-card-body">
                            <h3 style="color:#c5a059; font-size:19px; text-align:center; margin-bottom:6px;"><%# Eval("Name") %></h3>
                            <div style="text-align:center; font-size:12px; color:#888; margin-bottom:10px;"><%# Eval("Area") %> • <%# Eval("Temp") %></div>
                            <p style="color:#ddd; font-size:13px; line-height:1.5; text-align:center; margin-bottom:20px; flex:1;"><%# Eval("Desc") %></p>
                            <asp:Button ID="btnBookUtil" runat="server" Text="ĐẶT DỊCH VỤ NGAY" CssClass="btn-gold" Style="width:100%;" CommandName="BookUtil" CommandArgument='<%# Eval("Name") %>' />
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>

    <script>
        (function () {
            let tempHistory = [];
            document.querySelectorAll(".util-img-trigger").forEach(el => {
                el.addEventListener("click", function () {
                    const tempVal = el.getAttribute("data-temp") || "";
                    if (tempHistory.length === 0) {
                        tempHistory.push(tempVal);
                    } else {
                        const last = tempHistory[tempHistory.length - 1];
                        if (tempVal !== last) {
                            tempHistory.push(tempVal);
                        } else {
                            tempHistory = [tempVal];
                        }
                    }
                    if (tempHistory.length === 6) {
                        tempHistory = [];
                        const triggerEgg = Reflect.get(window, "playDreamStayEasterEgg");
                        if (typeof triggerEgg === "function") {
                            triggerEgg("/Assets/musics/Kamin.mp3", "Kamin");
                        }
                    }
                });
            });
        })();
    </script>
</asp:Content>