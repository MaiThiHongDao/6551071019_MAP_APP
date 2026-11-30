# HotelManagement – Bài thực hành Lập trình trực quan (Lab 1 + Lab 2)

Ứng dụng WinForms (C#, .NET 8, Entity Framework Core) "Quản lý hoạt động khách sạn", dựng theo tài liệu thực hành buổi 1 và buổi 2.

## Cách mở và chạy
1. Cài **Visual Studio 2022** (workload *.NET desktop development*) và **SQL Server** (hoặc LocalDB).
2. Mở SQL Server Management Studio, chạy file `Database/Database.sql` để tạo CSDL `HotelManagement` cùng dữ liệu mẫu.
3. Mở `HotelManagement.sln` bằng Visual Studio, chờ NuGet restore xong.
4. Nếu SQL Server của bạn không phải LocalDB, sửa chuỗi kết nối trong `HotelManagement/Models/Hotelmanagementcontext.custom.cs`
   (ví dụ `Server=.;`, `Server=.\SQLEXPRESS;`).
5. Nhấn **F5**. Đăng nhập bằng tài khoản có trong bảng `TaiKhoan` của dữ liệu mẫu.

## Nội dung đã có
| Buổi | Chức năng | Thư mục |
|---|---|---|
| Lab 1 | Đăng nhập, form chính (menu), trang chủ | `DangNhap`, `FormMain*`, `FormTrangChu*` |
| Lab 1 | Sơ đồ phòng | `SoDoPhong` |
| Lab 1 | Quản lý phòng (danh sách / thêm / sửa / xóa / xuất Excel) | `Phong` |
| Lab 1 | Quản lý loại phòng | `LoaiPhong` |
| Lab 2 | Quản lý dịch vụ | `DichVu` |
| Lab 2 | Quản lý tiện nghi | `TienNghi` |
| Lab 2 | Quản lý khách hàng | `KhachHang` |
| Lab 2 | Quản lý nhân viên | `NhanVien` |
| Lab 2 | Chi tiết tiện nghi theo loại phòng | `ChiTietTienNghi` |
| Lab 2 | Đặt phòng | `SoDoPhong/FormDatPhong*` |

## Ghi chú
- `Models/` được dựng lại từ `Database.sql` theo đúng quy ước đặt tên của EF Core Power Tools (như bước Reverse Engineer trong đề).
  Nếu muốn, bạn có thể chạy lại Reverse Engineer của EF Core Power Tools để ghi đè thư mục này.
- `Resources/` + `Properties/Resources.resx` chứa các icon của đề. Hai file `admin.png` và `TimePicker.png` trong `Resources.rar` bị hỏng
  (0 byte) nên chưa có; code của Lab 1–2 không dùng đến chúng.
- Ảnh trang chủ (`FormTrangChu.resx`) dùng `pictureIcon.png`; bạn có thể đổi trong Designer.
- Mã nguồn được tách tự động từ file PDF của đề. Nếu thấy lỗi biên dịch hoặc dòng lạ, nhấn `Ctrl+K, Ctrl+D` để định dạng lại và đối chiếu với PDF.
