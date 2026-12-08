<%@ Page Title="Quản Lý Lễ Tân" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Reception.aspx.cs" Inherits="DreamStay.Admin.Reception" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AdminContent" runat="server">
    <h1 style="font-size:26px; margin-bottom:20px;">Quản Lý Lễ Tân (FOS)</h1>

    <div style="background:#252538; border:1px solid #3d3d5c; border-radius:14px; padding:16px 20px; margin-bottom:20px; display:flex; gap:12px; align-items:center;">
        <asp:TextBox ID="txtSearch" runat="server" CssClass="glass-input" Style="max-width:280px;" placeholder="🔍 Tìm khách hàng, mã phòng..."></asp:TextBox>
        <asp:Button ID="btnSearch" runat="server" Text="TÌM KIẾM" CssClass="btn-gold" OnClick="btnSearch_Click" />
    </div>

    <asp:Label ID="lblMsg" runat="server" Visible="false" Style="display:block; padding:12px; border-radius:10px; margin-bottom:16px; font-size:13px; font-weight:600;"></asp:Label>

    <div style="background:#252538; border:1px solid #3d3d5c; border-radius:14px; overflow:hidden;">
        <asp:GridView ID="gvReception" runat="server" AutoGenerateColumns="false" Width="100%" GridLines="None"
            OnRowCommand="gvReception_RowCommand"
            EmptyDataText="Không có đơn đặt phòng nào đang hoạt động."
            HeaderStyle-BackColor="#131324" HeaderStyle-ForeColor="#c5a059" HeaderStyle-Height="46px"
            RowStyle-BackColor="#1a1a2e" AlternatingRowStyle-BackColor="#202036" RowStyle-Height="48px">
            <Columns>
                <asp:BoundField DataField="id" HeaderText="ID" ItemStyle-HorizontalAlign="Center" />
                <asp:BoundField DataField="full_name" HeaderText="KHÁCH HÀNG" ItemStyle-HorizontalAlign="Center" />
                <asp:BoundField DataField="room_id" HeaderText="PHÒNG" ItemStyle-HorizontalAlign="Center" />
                <asp:BoundField DataField="checkin_date" HeaderText="NGÀY NHẬN" DataFormatString="{0:dd/MM/yyyy}" ItemStyle-HorizontalAlign="Center" />
                <asp:BoundField DataField="checkout_date" HeaderText="NGÀY TRẢ" DataFormatString="{0:dd/MM/yyyy}" ItemStyle-HorizontalAlign="Center" />
                <asp:BoundField DataField="total_price" HeaderText="TIỀN PHÒNG (VNĐ)" DataFormatString="{0:N0}" ItemStyle-HorizontalAlign="Center" />
                <asp:BoundField DataField="status" HeaderText="TRẠNG THÁI" ItemStyle-HorizontalAlign="Center" />
                <asp:TemplateField HeaderText="THAO TÁC" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <div style="display:flex; gap:6px; justify-content:center;">
                            <asp:Button ID="btnConfirm" runat="server" Text="XÁC NHẬN" CommandName="ConfirmBooking" CommandArgument='<%# Eval("id") %>'
                                Visible='<%# Eval("status").ToString() == "Pending" %>'
                                Style="background:#3498db; color:#fff; border:none; border-radius:6px; padding:6px 10px; font-size:11px; font-weight:700; cursor:pointer;" />

                            <asp:Button ID="btnCheckIn" runat="server" Text="NHẬN PHÒNG" CommandName="CheckIn" CommandArgument='<%# Eval("id") + "|" + Eval("room_id") %>'
                                Visible='<%# Eval("status").ToString() == "Confirmed" %>'
                                Style="background:#27ae60; color:#fff; border:none; border-radius:6px; padding:6px 10px; font-size:11px; font-weight:700; cursor:pointer;" />

                            <asp:Button ID="btnCheckOut" runat="server" Text="THANH TOÁN" CommandName="CheckOut" CommandArgument='<%# Eval("id") + "|" + Eval("room_id") + "|" + Eval("total_price") %>'
                                Visible='<%# Eval("status").ToString() == "Stay-in" %>'
                                Style="background:#c5a059; color:#fff; border:none; border-radius:6px; padding:6px 10px; font-size:11px; font-weight:700; cursor:pointer;" />

                            <asp:Button ID="btnCancel" runat="server" Text="HỦY" CommandName="CancelBooking" CommandArgument='<%# Eval("id") + "|" + Eval("room_id") %>'
                                Style="background:#e74c3c; color:#fff; border:none; border-radius:6px; padding:6px 10px; font-size:11px; font-weight:700; cursor:pointer;" />
                        </div>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>