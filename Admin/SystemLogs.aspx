<%@ Page Title="Nhật Ký & Doanh Thu" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="SystemLogs.aspx.cs" Inherits="DreamStay.Admin.SystemLogs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AdminContent" runat="server">
    <div style="display:flex; justify-content:space-between; align-items:center; margin-bottom:18px;">
        <h1 style="font-size:26px;">Nhật Ký Hệ Thống &amp; Rollback</h1>
        <asp:Button ID="btnClearLogs" runat="server" Text="🗑 XÓA TOÀN BỘ NHẬT KÝ" OnClick="btnClearLogs_Click" Style="height:38px; padding:0 16px; background:#e74c3c; color:#fff; border:none; border-radius:8px; font-weight:700; cursor:pointer;" />
    </div>

    <asp:Label ID="lblLogMsg" runat="server" Visible="false" Style="display:block; padding:12px; border-radius:10px; margin-bottom:16px; font-size:13px; font-weight:600;"></asp:Label>

    <div style="background:#252538; border:1px solid #3d3d5c; border-radius:14px; overflow:hidden; margin-bottom:32px; max-height:360px; overflow-y:auto;">
        <asp:GridView ID="gvSystemLogs" runat="server" AutoGenerateColumns="false" Width="100%" GridLines="None"
            OnRowCommand="gvSystemLogs_RowCommand"
            HeaderStyle-BackColor="#131324" HeaderStyle-ForeColor="#c5a059" HeaderStyle-Height="44px"
            RowStyle-BackColor="#1a1a2e" AlternatingRowStyle-BackColor="#202036" RowStyle-Height="42px">
            <Columns>
                <asp:BoundField DataField="id" HeaderText="ID" ItemStyle-HorizontalAlign="Center" />
                <asp:BoundField DataField="timestamp" HeaderText="THỜI GIAN" DataFormatString="{0:dd/MM/yyyy HH:mm:ss}" ItemStyle-HorizontalAlign="Center" />
                <asp:BoundField DataField="username" HeaderText="TÀI KHOẢN" ItemStyle-HorizontalAlign="Center" />
                <asp:BoundField DataField="action_type" HeaderText="THAO TÁC" ItemStyle-HorizontalAlign="Center" />
                <asp:BoundField DataField="table_name" HeaderText="BẢNG" ItemStyle-HorizontalAlign="Center" />
                <asp:BoundField DataField="record_id" HeaderText="ID BẢN GHI" ItemStyle-HorizontalAlign="Center" />
                <asp:TemplateField HeaderText="KHÔI PHỤC" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:Button ID="btnRestore" runat="server" Text="↩ ROLLBACK" CommandName="Restore" CommandArgument='<%# Eval("id") %>'
                            Visible='<%# Eval("action_type").ToString() != "LOGIN" && !Eval("action_type").ToString().StartsWith("RESTORE") %>'
                            Style="background:#2ecc71; color:#fff; border:none; border-radius:6px; padding:5px 10px; font-size:11px; font-weight:700; cursor:pointer;" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

    <div style="display:grid; grid-template-columns:repeat(auto-fit, minmax(min(100%, 22rem), 1fr)); gap:20px;">
        <div style="background:#252538; border:1px solid #3d3d5c; border-radius:14px; padding:18px;">
            <h3 style="color:#c5a059; font-size:16px; margin-bottom:12px;">LỊCH SỬ TRẢ PHÒNG (PMS)</h3>
            <asp:GridView ID="gvPmsHistory" runat="server" AutoGenerateColumns="false" Width="100%" GridLines="None"
                HeaderStyle-BackColor="#131324" HeaderStyle-ForeColor="#c5a059" HeaderStyle-Height="40px"
                RowStyle-BackColor="#1a1a2e" RowStyle-Height="38px">
                <Columns>
                    <asp:BoundField DataField="id" HeaderText="ID" ItemStyle-HorizontalAlign="Center" />
                    <asp:BoundField DataField="full_name" HeaderText="KHÁCH" ItemStyle-HorizontalAlign="Center" />
                    <asp:BoundField DataField="room_id" HeaderText="PHÒNG" ItemStyle-HorizontalAlign="Center" />
                    <asp:BoundField DataField="total_price" HeaderText="TIỀN PHÒNG" DataFormatString="{0:N0}" ItemStyle-HorizontalAlign="Center" />
                </Columns>
            </asp:GridView>
        </div>

        <div style="background:#252538; border:1px solid #3d3d5c; border-radius:14px; padding:18px;">
            <h3 style="color:#c5a059; font-size:16px; margin-bottom:12px;">LỊCH SỬ ĐƠN HÀNG (F&amp;B)</h3>
            <asp:GridView ID="gvFbHistory" runat="server" AutoGenerateColumns="false" Width="100%" GridLines="None"
                HeaderStyle-BackColor="#131324" HeaderStyle-ForeColor="#c5a059" HeaderStyle-Height="40px"
                RowStyle-BackColor="#1a1a2e" RowStyle-Height="38px">
                <Columns>
                    <asp:BoundField DataField="id" HeaderText="ID" ItemStyle-HorizontalAlign="Center" />
                    <asp:BoundField DataField="room_id" HeaderText="PHÒNG" ItemStyle-HorizontalAlign="Center" />
                    <asp:BoundField DataField="items_detail" HeaderText="MÓN ĐÃ ĐẶT" />
                    <asp:BoundField DataField="total_price" HeaderText="THÀNH TIỀN" DataFormatString="{0:N0}" ItemStyle-HorizontalAlign="Center" />
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>