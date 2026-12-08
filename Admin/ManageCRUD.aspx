<%@ Page Title="Quản Trị Dữ Liệu" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="ManageCRUD.aspx.cs" Inherits="DreamStay.Admin.ManageCRUD" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AdminContent" runat="server">
    <h1 style="font-size:26px; margin-bottom:20px;"><asp:Literal ID="litCrudTitle" runat="server"></asp:Literal></h1>

    <div style="background:#252538; border:1px solid #3d3d5c; border-radius:14px; padding:16px 20px; margin-bottom:20px; display:flex; justify-content:space-between; align-items:center; flex-wrap:wrap; gap:12px;">
        <div style="display:flex; gap:10px; align-items:center;">
            <asp:TextBox ID="txtCrudSearch" runat="server" CssClass="glass-input" Style="width:260px;" placeholder="🔍 Nhập từ khóa tìm kiếm..."></asp:TextBox>
            <asp:Button ID="btnCrudSearch" runat="server" Text="TÌM" CssClass="btn-gold" OnClick="btnCrudSearch_Click" />
            <asp:Button ID="btnOpenAdd" runat="server" Text="+ THÊM MỚI" OnClick="btnOpenAdd_Click" Style="height:44px; padding:0 18px; background:#27ae60; color:#fff; border:none; border-radius:10px; font-weight:700; cursor:pointer;" />
        </div>

        <div style="display:flex; gap:10px; align-items:center;">
            <asp:FileUpload ID="fuCsv" runat="server" Style="color:#ccc; font-size:12px; width:200px;" />
            <asp:Button ID="btnImportCsv" runat="server" Text="NHẬP CSV" OnClick="btnImportCsv_Click" Style="height:40px; padding:0 14px; background:#8e44ad; color:#fff; border:none; border-radius:10px; font-weight:700; cursor:pointer;" />
            <asp:Button ID="btnExportCsv" runat="server" Text="XUẤT CSV" OnClick="btnExportCsv_Click" Style="height:40px; padding:0 14px; background:#f39c12; color:#fff; border:none; border-radius:10px; font-weight:700; cursor:pointer;" />
        </div>
    </div>

    <asp:Label ID="lblCrudMsg" runat="server" Visible="false" Style="display:block; padding:12px; border-radius:10px; margin-bottom:16px; font-size:13px; font-weight:600;"></asp:Label>

    <div style="background:#252538; border:1px solid #3d3d5c; border-radius:14px; overflow-x:auto;">
        <asp:GridView ID="gvCrud" runat="server" AutoGenerateColumns="true" Width="100%" GridLines="None"
            OnRowCommand="gvCrud_RowCommand"
            HeaderStyle-BackColor="#131324" HeaderStyle-ForeColor="#c5a059" HeaderStyle-Height="46px"
            RowStyle-BackColor="#1a1a2e" AlternatingRowStyle-BackColor="#202036" RowStyle-Height="44px">
            <Columns>
                <asp:TemplateField HeaderText="THAO TÁC" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <div style="display:flex; gap:6px; justify-content:center; padding:0 8px;">
                            <asp:Button ID="btnEditRow" runat="server" Text="✎ SỬA" CommandName="EditItem" CommandArgument='<%# Container.DataItemIndex %>'
                                Style="background:#3498db; color:#fff; border:none; border-radius:6px; padding:5px 10px; font-size:11px; font-weight:700; cursor:pointer;" />
                            <asp:Button ID="btnDelRow" runat="server" Text="🗑 XÓA" CommandName="DeleteItem" CommandArgument='<%# Container.DataItemIndex %>'
                                Style="background:#e74c3c; color:#fff; border:none; border-radius:6px; padding:5px 10px; font-size:11px; font-weight:700; cursor:pointer;" />
                        </div>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

    <asp:Panel ID="pnlCrudModal" runat="server" Visible="false" Style="position:fixed; inset:0; background:rgba(0,0,0,0.75); z-index:1300; display:flex; align-items:center; justify-content:center; padding:20px;">
        <div style="width:100%; max-width:480px; background:#1a1a2e; border:1px solid #c5a059; border-radius:16px; padding:28px; max-height:85vh; overflow-y:auto;">
            <h3 style="color:#c5a059; text-align:center; margin-bottom:18px;"><asp:Literal ID="litModalMode" runat="server"></asp:Literal></h3>
            <asp:HiddenField ID="hfOriginalId" runat="server" />

            <asp:Repeater ID="rptFormFields" runat="server">
                <ItemTemplate>
                    <div style="margin-bottom:12px;">
                        <label style="display:block; font-size:12px; font-weight:700; color:#aaa; margin-bottom:5px;"><%# Eval("ColName") %></label>
                        <asp:HiddenField ID="hfColName" runat="server" Value='<%# Eval("ColName") %>' />
                        <asp:TextBox ID="txtFieldVal" runat="server" Text='<%# Eval("ColVal") %>' CssClass="glass-input"></asp:TextBox>
                    </div>
                </ItemTemplate>
            </asp:Repeater>

            <div style="display:flex; gap:10px; margin-top:20px;">
                <asp:Button ID="btnSaveRecord" runat="server" Text="LƯU THAY ĐỔI" CssClass="btn-gold" Style="flex:1;" OnClick="btnSaveRecord_Click" />
                <asp:Button ID="btnCloseCrudModal" runat="server" Text="HỦY" OnClick="btnCloseCrudModal_Click" Style="flex:1; background:#3a3a50; color:#fff; border:none; border-radius:10px; font-weight:700; cursor:pointer;" />
            </div>
        </div>
    </asp:Panel>
</asp:Content>