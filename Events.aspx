<%@ Page Title="Sự Kiện" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Events.aspx.cs" Inherits="DreamStay.Events" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-container">
        <h1 class="page-title">Sự Kiện & Khuyến Mãi</h1>

        <asp:Label ID="lblEventMsg" runat="server" Visible="false" Style="display:block; max-width:920px; margin:0 auto 24px auto; padding:14px; border-radius:12px; font-size:14px; font-weight:600; text-align:center;"></asp:Label>

        <div style="max-width:57.5rem; margin:0 auto; display:flex; flex-direction:column; gap:1.25rem;">
            <asp:Repeater ID="rptEvents" runat="server" OnItemCommand="rptEvents_ItemCommand">
                <ItemTemplate>
                    <div style='<%# Convert.ToBoolean(Eval("IsGame")) ? "background:linear-gradient(135deg, rgba(19,19,36,0.98), rgba(37,37,56,0.95)); border:1px solid #c5a059; box-shadow:0 0.75rem 2rem rgba(197,160,89,0.16); border-radius:1.125rem; padding:1.75rem 2rem; display:flex; justify-content:space-between; align-items:center; gap:1.5rem;" : "background:#131324; border:1px solid #3d3d5c; border-radius:1.125rem; padding:1.75rem 2rem; display:flex; justify-content:space-between; align-items:center; gap:1.5rem;" %>'>
                        <div>
                            <div style="color:#c5a059; font-weight:700; font-size:0.875rem; margin-bottom:0.375rem;"><%# Eval("Subtitle") %></div>
                            <h2 style="color:#fff; font-size:1.5rem; margin-bottom:0.625rem;"><%# Eval("Title") %></h2>
                            <p style="color:#ccc; font-size:0.875rem; line-height:1.5; margin-bottom:1.125rem;"><%# Eval("Desc") %></p>
                            <div style="display:flex; flex-wrap:wrap; gap:0.75rem; align-items:center;">
                                <asp:HyperLink ID="lnkPlayEternity" runat="server" NavigateUrl="~/Eternity.aspx" Visible='<%# Convert.ToBoolean(Eval("IsGame")) %>' CssClass="btn-gold" Style="display:inline-flex; align-items:center; gap:0.5rem; text-decoration:none; background:linear-gradient(135deg, #c5a059, #a67c32);">⚡ CHƠI ETERNITY NGAY</asp:HyperLink>
                                <asp:Button ID="btnJoinEvent" runat="server" Text="ĐĂNG KÝ THAM GIA NGAY" CssClass="btn-gold" Style='<%# Convert.ToBoolean(Eval("IsGame")) ? "background:rgba(255,255,255,0.08); border:1px solid #c5a059;" : "" %>' CommandName="JoinEvent" CommandArgument='<%# Eval("Title") %>' />
                            </div>
                        </div>
                        <div class="event-icon-trigger" data-title='<%# Eval("Title") %>' data-isgame='<%# Eval("IsGame") %>' style="font-size:4.25rem; cursor:pointer; user-select:none; flex-shrink:0;">
                            <%# Eval("Icon") %>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>

    <script>
        (function () {
            let cyberClicks = 0;
            document.querySelectorAll(".event-icon-trigger").forEach(el => {
                el.addEventListener("click", function () {
                    if (el.getAttribute("data-isgame") === "True") {
                        window.location.href = "Eternity.aspx";
                        return;
                    }
                    const title = el.getAttribute("data-title") || "";
                    if (title === "KỶ NGUYÊN SỐ CYBERSPACE") {
                        cyberClicks++;
                        if (cyberClicks === 5) {
                            cyberClicks = 0;
                            const triggerEgg = Reflect.get(window, "playDreamStayEasterEgg");
                            if (typeof triggerEgg === "function") {
                                triggerEgg("/Assets/musics/A Cybers World.mp3", "A Cyber's World");
                            }
                        }
                    }
                });
            });
        })();
    </script>
</asp:Content>