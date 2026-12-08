<%@ Page Title="Tài Khoản" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="DreamStay.Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div style="display:flex; justify-content:center; align-items:center; min-height:calc(100vh - 72px); padding:30px 15px;">
        <div style="width:100%; max-width:420px; background:#252538; border:1px solid #3d3d5c; border-radius:18px; padding:36px 32px; box-shadow:0 15px 40px rgba(0,0,0,0.5);">
            
            <div style="display:flex; gap:8px; margin-bottom:28px; background:#131324; padding:6px; border-radius:12px;">
                <asp:Button ID="btnTabLogin" runat="server" Text="ĐĂNG NHẬP" OnClick="SwitchTab_Click" CommandArgument="login" Style="flex:1; height:38px; border:none; border-radius:8px; font-weight:700; cursor:pointer;" />
                <asp:Button ID="btnTabRegister" runat="server" Text="ĐĂNG KÝ" OnClick="SwitchTab_Click" CommandArgument="register" Style="flex:1; height:38px; border:none; border-radius:8px; font-weight:700; cursor:pointer;" />
                <asp:Button ID="btnTabForgot" runat="server" Text="QUÊN MK" OnClick="SwitchTab_Click" CommandArgument="forgot" Style="flex:1; height:38px; border:none; border-radius:8px; font-weight:700; cursor:pointer;" />
            </div>

            <asp:Label ID="lblMessage" runat="server" Visible="false" Style="display:block; padding:12px; border-radius:10px; margin-bottom:18px; font-size:13px; font-weight:600; text-align:center;"></asp:Label>

            <asp:Panel ID="pnlLogin" runat="server">
                <h2 style="text-align:center; font-size:28px; margin-bottom:6px;">Đăng Nhập</h2>
                <p style="text-align:center; color:#aaa; font-size:13px; margin-bottom:24px;">Chào mừng bạn trở lại!</p>

                <div style="margin-bottom:14px;">
                    <asp:TextBox ID="txtLoginUser" runat="server" CssClass="glass-input" placeholder="Tài khoản"></asp:TextBox>
                </div>
                <div style="margin-bottom:14px;">
                    <asp:TextBox ID="txtLoginPass" runat="server" CssClass="glass-input" TextMode="Password" placeholder="Mật khẩu"></asp:TextBox>
                </div>

                <div style="display:flex; justify-content:space-between; align-items:center; margin-bottom:22px; font-size:13px;">
                    <label style="display:flex; align-items:center; gap:6px; cursor:pointer; color:#ccc;">
                        <input type="checkbox" id="chkShowLoginPass" /> Hiện mật khẩu
                    </label>
                </div>

                <asp:Button ID="btnDoLogin" runat="server" Text="ĐĂNG NHẬP" CssClass="btn-gold" Style="width:100%;" OnClick="btnDoLogin_Click" />
            </asp:Panel>

            <asp:Panel ID="pnlRegister" runat="server" Visible="false">
                <h2 style="text-align:center; font-size:28px; margin-bottom:6px;">Tạo Tài Khoản</h2>
                <p style="text-align:center; color:#aaa; font-size:13px; margin-bottom:20px;">Đăng ký tài khoản thành viên DreamStay.</p>

                <div style="display:flex; flex-direction:column; gap:12px; margin-bottom:16px;">
                    <asp:TextBox ID="txtRegName" runat="server" CssClass="glass-input" placeholder="Họ và tên"></asp:TextBox>
                    <asp:TextBox ID="txtRegUser" runat="server" CssClass="glass-input" placeholder="Tên đăng nhập"></asp:TextBox>
                    <asp:TextBox ID="txtRegEmail" runat="server" CssClass="glass-input" placeholder="Email"></asp:TextBox>
                    <asp:TextBox ID="txtRegPhone" runat="server" CssClass="glass-input" placeholder="Số điện thoại"></asp:TextBox>
                    <asp:TextBox ID="txtRegPass" runat="server" CssClass="glass-input" TextMode="Password" placeholder="Mật khẩu (tối thiểu 6 ký tự)"></asp:TextBox>
                    <asp:TextBox ID="txtRegConfirm" runat="server" CssClass="glass-input" TextMode="Password" placeholder="Nhập lại mật khẩu"></asp:TextBox>
                </div>

                <label style="display:flex; align-items:center; gap:6px; cursor:pointer; color:#ccc; font-size:13px; margin-bottom:20px;">
                    <input type="checkbox" id="chkShowRegPass" /> Hiện mật khẩu
                </label>

                <asp:Button ID="btnDoRegister" runat="server" Text="ĐĂNG KÝ NGAY" CssClass="btn-gold" Style="width:100%;" OnClick="btnDoRegister_Click" />
            </asp:Panel>

            <asp:Panel ID="pnlForgot" runat="server" Visible="false">
                <h2 style="text-align:center; font-size:28px; margin-bottom:6px;">Quên Mật Khẩu</h2>
                <p style="text-align:center; color:#aaa; font-size:13px; margin-bottom:20px;">Nhập thông tin xác thực để đặt lại mật khẩu.</p>

                <div style="display:flex; flex-direction:column; gap:12px; margin-bottom:22px;">
                    <asp:TextBox ID="txtForgotUser" runat="server" CssClass="glass-input" placeholder="Tên đăng nhập"></asp:TextBox>
                    <asp:TextBox ID="txtForgotEmail" runat="server" CssClass="glass-input" placeholder="Email đã đăng ký"></asp:TextBox>
                    <asp:TextBox ID="txtForgotPhone" runat="server" CssClass="glass-input" placeholder="Số điện thoại đã đăng ký"></asp:TextBox>
                    <asp:TextBox ID="txtForgotNewPass" runat="server" CssClass="glass-input" TextMode="Password" placeholder="Mật khẩu mới"></asp:TextBox>
                    <asp:TextBox ID="txtForgotConfirm" runat="server" CssClass="glass-input" TextMode="Password" placeholder="Nhập lại mật khẩu mới"></asp:TextBox>
                </div>

                <asp:Button ID="btnDoReset" runat="server" Text="CẬP NHẬT MẬT KHẨU" CssClass="btn-gold" Style="width:100%;" OnClick="btnDoReset_Click" />
            </asp:Panel>
        </div>
    </div>

    <script>
        (function () {
            const chkLogin = document.getElementById("chkShowLoginPass");
            if (chkLogin) {
                chkLogin.addEventListener("change", function () {
                    const p = document.getElementById("<%= txtLoginPass.ClientID %>");
                    if (p) p.setAttribute("type", chkLogin.checked ? "text" : "password");
                });
            }

            const chkReg = document.getElementById("chkShowRegPass");
            if (chkReg) {
                chkReg.addEventListener("change", function () {
                    const p1 = document.getElementById("<%= txtRegPass.ClientID %>");
                    const p2 = document.getElementById("<%= txtRegConfirm.ClientID %>");
                    const mode = chkReg.checked ? "text" : "password";
                    if (p1) p1.setAttribute("type", mode);
                    if (p2) p2.setAttribute("type", mode);
                });
            }
        })();
    </script>
</asp:Content>