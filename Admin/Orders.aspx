<%@ Page Title="Quản Lý Đơn Hàng F&B" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Orders.aspx.cs" Inherits="DreamStay.Admin.Orders" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AdminContent" runat="server">
    <h1 style="font-size:26px; margin-bottom:20px;">Quản Lý Đơn Hàng (F&amp;B)</h1>

    <asp:Label ID="lblOrderMsg" runat="server" Visible="false" Style="display:block; padding:12px; border-radius:10px; margin-bottom:16px; font-size:13px; font-weight:600;"></asp:Label>

    <div style="background:#252538; border:1px solid #3d3d5c; border-radius:14px; overflow:hidden;">
        <asp:GridView ID="gvOrders" runat="server" AutoGenerateColumns="false" Width="100%" GridLines="None"
            OnRowCommand="gvOrders_RowCommand"
            EmptyDataText="Hiện không có đơn hàng F&B nào đang chờ xử lý."
            HeaderStyle-BackColor="#131324" HeaderStyle-ForeColor="#c5a059" HeaderStyle-Height="46px"
            RowStyle-BackColor="#1a1a2e" AlternatingRowStyle-BackColor="#202036" RowStyle-Height="48px">
            <Columns>
                <asp:BoundField DataField="id" HeaderText="ID" ItemStyle-HorizontalAlign="Center" />
                <asp:BoundField DataField="room_id" HeaderText="PHÒNG" ItemStyle-HorizontalAlign="Center" />
                <asp:BoundField DataField="items_detail" HeaderText="CHI TIẾT MÓN" />
                <asp:BoundField DataField="total_price" HeaderText="TỔNG TIỀN (VNĐ)" DataFormatString="{0:N0}" ItemStyle-HorizontalAlign="Center" />
                <asp:BoundField DataField="order_date" HeaderText="THỜI GIAN" DataFormatString="{0:dd/MM/yyyy HH:mm}" ItemStyle-HorizontalAlign="Center" />
                <asp:BoundField DataField="status" HeaderText="TRẠNG THÁI" ItemStyle-HorizontalAlign="Center" />
                <asp:TemplateField HeaderText="THAO TÁC" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <div style="display:flex; gap:6px; justify-content:center;">
                            <asp:Button ID="btnConfirmOrd" runat="server" Text="XÁC NHẬN" CommandName="ConfirmOrd" CommandArgument='<%# Eval("id") %>'
                                Visible='<%# Eval("status").ToString() == "Chờ xử lý" %>'
                                Style="background:#3498db; color:#fff; border:none; border-radius:6px; padding:6px 10px; font-size:11px; font-weight:700; cursor:pointer;" />

                            <asp:Button ID="btnDeliverOrd" runat="server" Text="ĐANG GIAO" CommandName="DeliverOrd" CommandArgument='<%# Eval("id") %>'
                                Visible='<%# Eval("status").ToString() == "Đã xác nhận" %>'
                                Style="background:#27ae60; color:#fff; border:none; border-radius:6px; padding:6px 10px; font-size:11px; font-weight:700; cursor:pointer;" />

                            <asp:Button ID="btnPayOrd" runat="server" Text="THANH TOÁN" CommandName="PayOrd" CommandArgument='<%# Eval("id") + "|" + Eval("room_id") + "|" + Eval("total_price") %>'
                                Visible='<%# Eval("status").ToString() == "Đang giao" %>'
                                Style="background:#c5a059; color:#fff; border:none; border-radius:6px; padding:6px 10px; font-size:11px; font-weight:700; cursor:pointer;" />

                            <asp:Button ID="btnCancelOrd" runat="server" Text="HỦY &amp; HOÀN KHO" CommandName="CancelOrd" CommandArgument='<%# Eval("id") + "|" + Eval("items_detail") %>'
                                Style="background:#e74c3c; color:#fff; border:none; border-radius:6px; padding:6px 10px; font-size:11px; font-weight:700; cursor:pointer;" />
                        </div>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>