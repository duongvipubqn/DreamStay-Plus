# DreamStay-Plus

Hệ thống quản lý khách sạn & đặt phòng **DreamStay Resort** phát triển trên nền tảng **ASP.NET Web Forms (.NET Framework 4.7.2)** và **SQL Server**, tích hợp thêm đấu trường chiến thuật **ETERNITY Tactix** tại trang Sự kiện.

## Tính năng chính
- **Trang khách hàng**: Tìm kiếm & lọc phòng (`Rooms.aspx`), xem chi tiết & đặt phòng (`RoomDetail.aspx`), dịch vụ (`Services.aspx`), tiện ích (`Utilities.aspx`), sự kiện & voucher (`Events.aspx`), hồ sơ cá nhân (`Profile.aspx`).
- **Quản trị & Lễ tân (`Admin/`)**: Tiếp nhận & check-in/check-out (`Reception.aspx`), quản lý đặt phòng (`Bookings.aspx`), đơn dịch vụ (`Orders.aspx`), CRUD dữ liệu (`ManageCRUD.aspx`), thống kê doanh thu (`Statistics.aspx`), nhật ký & khôi phục hệ thống (`SystemLogs.aspx`).
- **Tích hợp đặc biệt**:
  - Trình phát nhạc nền xuyên trang & hệ thống Easter Eggs (`Assets/js/player_eggs.js`).
  - Trợ lý ảo hỗ trợ khách hàng (`Dreamer`).
  - **ETERNITY Tactix Arena** (`Eternity.aspx`): Mini-game chiến thuật lục giác theo lượt tích hợp ngay trong mục Sự kiện.

## Yêu cầu môi trường
- Visual Studio 2022 / 2026 (ASP.NET & Web Development workload)
- .NET Framework 4.7.2
- SQL Server (cấu hình chuỗi kết nối `DreamStayConn` trong `Web.config`)
