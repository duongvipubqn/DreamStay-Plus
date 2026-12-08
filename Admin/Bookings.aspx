<%@ Page Title="Quản Lý Đặt Lịch Tiện Ích" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Bookings.aspx.cs" Inherits="DreamStay.Admin.Bookings" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AdminContent" runat="server">
    <h1 style="font-size:26px; margin-bottom:20px;">Quản Lý Đặt Lịch Tiện Ích (RES)</h1>

    <div style="background:#252538; border:1px solid #3d3d5c; border-radius:14px; overflow:hidden;">
        <asp:GridView ID="gvUtilityBookings" runat="server" AutoGenerateColumns="false" Width="100%" GridLines="None"
            OnRowCommand="gvUtilityBookings_RowCommand"
            EmptyDataText="Chưa có lịch đặt tiện ích nào."
            HeaderStyle-BackColor="#131324" HeaderStyle-ForeColor="#c5a059" HeaderStyle-Height="46px"
            RowStyle-BackColor="#1a1a2e" AlternatingRowStyle-BackColor="#202036" RowStyle-Height="48px">
            <Columns>
                <asp:BoundField DataField="id" HeaderText="ID" ItemStyle-HorizontalAlign="Center" />
                <asp:BoundField DataField="customer_id" HeaderText="MÃ KHÁCH" ItemStyle-HorizontalAlign="Center" />
                <asp:BoundField DataField="utility_name" HeaderText="TÊN TIỆN ÍCH" ItemStyle-HorizontalAlign="Center" />
                <asp:BoundField DataField="booking_date" HeaderText="NGÀY ĐẶT" DataFormatString="{0:dd/MM/yyyy HH:mm}" ItemStyle-HorizontalAlign="Center" />
                <asp:BoundField DataField="status" HeaderText="TRẠNG THÁI" ItemStyle-HorizontalAlign="Center" />
                <asp:TemplateField HeaderText="THAO TÁC" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <div style="display:flex; gap:6px; justify-content:center;">
                            <asp:Button ID="btnApp" runat="server" Text="XÁC NHẬN" CommandName="Approve" CommandArgument='<%# Eval("id") %>'
                                Visible='<%# Eval("status").ToString() == "Pending" %>'
                                Style="background:#3498db; color:#fff; border:none; border-radius:6px; padding:6px 10px; font-size:11px; font-weight:700; cursor:pointer;" />

                            <asp:Button ID="btnDone" runat="server" Text="HOÀN THÀNH" CommandName="Complete" CommandArgument='<%# Eval("id") %>'
                                Visible='<%# Eval("status").ToString() == "Confirmed" %>'
                                Style="background:#27ae60; color:#fff; border:none; border-radius:6px; padding:6px 10px; font-size:11px; font-weight:700; cursor:pointer;" />

                            <asp:Button ID="btnCan" runat="server" Text="HỦY" CommandName="Cancel" CommandArgument='<%# Eval("id") %>'
                                Visible='<%# Eval("status").ToString() == "Pending" || Eval("status").ToString() == "Confirmed" %>'
                                Style="background:#c5a059; color:#fff; border:none; border-radius:6px; padding:6px 10px; font-size:11px; font-weight:700; cursor:pointer;" />

                            <asp:Button ID="btnDel" runat="server" Text="XÓA" CommandName="DeleteRow" CommandArgument='<%# Eval("id") %>'
                                Style="background:#e74c3c; color:#fff; border:none; border-radius:6px; padding:6px 10px; font-size:11px; font-weight:700; cursor:pointer;" />
                        </div>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>