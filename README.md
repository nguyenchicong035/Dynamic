# Dynamic

Bản tham khảo C# của **Ciiboard Windows Companion 2.0.0** (WPF), dịch ngược bằng ILSpy từ bản cài Windows. Đây không phải mã nguồn gốc do tác giả phát hành.

## Thư mục

| Dự án | Nội dung |
| --- | --- |
| [CBoard.Windows](CBoard.Windows/) | Giao diện WPF, Island, ghi chú, ảnh chụp và quay màn hình |
| [CBoard.Windows.Core](CBoard.Windows.Core/) | Kết nối thiết bị, chia sẻ, LAN, giao thức và lưu trữ |
| [CBoard.Windows.Office](CBoard.Windows.Office/) | Công cụ PDF, bảng tính, tài liệu và hình ảnh |
| [cboard-hook](cboard-hook/) | Chương trình hỗ trợ nhận sự kiện từ AI agent |

Các tệp có tên một ký tự được đặt lại tên theo nội dung. Một tệp có thể chứa nhiều kiểu thuộc các namespace khác nhau, nên tên tệp có thể mô tả hai nhóm chức năng. Tên kiểu, thành viên, chuỗi giao diện và đường dẫn tài nguyên WPF được giữ nguyên.

## Trạng thái build

Bản này dùng để đọc mã, chưa thể build trực tiếp. Các dự án khai báo `netcoreapp1.0` trong khi ứng dụng dùng .NET 10. Các DLL được tham chiếu qua `extract/lib/app` không có trong kho. Giao diện còn ở dạng BAML, một số khai báo C# trùng tên và dữ liệu nhúng chưa được khôi phục.