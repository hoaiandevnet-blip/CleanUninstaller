# CleanUninstaller Pro (Glassmorphic Edition)

**CleanUninstaller Pro** là ứng dụng gỡ cài đặt phần mềm chuyên sâu dành cho Windows với giao diện **Glassmorphism & Windows 11 Fluent Acrylic** sang trọng, hiện đại, được thiết kế nhằm thay thế hoàn hảo cho **IObit Uninstaller** với cam kết **100% KHÔNG QUẢNG CÁO (Ad-Free)**, không pop-up chào mời mua VIP, không phần mềm rác và không chạy ngầm gây tốn tài nguyên.

---

## 💎 Cải tiến Giao diện Glassmorphic & Logo Mới

1. **Hiệu ứng Kính Mờ (Glassmorphism / Fluent Acrylic)**:
   - Tích hợp trực tiếp Windows DWM API (`DwmSetWindowAttribute` Backdrop Type: Acrylic & Mica + Windows 10 Acrylic Blur Behind fallback).
   - Thẻ điều khiển (Floating Cards) làm bằng kính mờ với viền phát sáng phản chiếu ánh sáng (Specular Glass Rim Highlights).
   - Thanh tìm kiếm dạng Capsule kính mờ với viền Neon Emerald tự động phát sáng khi chọn.
   - Nút bấm phát sáng Gradient Emerald 3D và nút Pill kính hiện đại.
   - Bảng danh sách ứng dụng nổi trên nền Acrylic với hiệu ứng hover mượt mà và huy hiệu dung lượng phát sáng.

2. **Logo Thương hiệu Mới (Cyber-Clean Squircle Shield)**:
   - Thiết kế Squircle bo góc chuẩn Windows 11 / Fluent Design.
   - Tấm nền kính Obsidian Glass đa lớp với viền kép Neon Emerald & Cyber Cyan.
   - Chữ biểu tượng "U" khắc nổi 3D với gradient trắng ngọc trai chuyển sang xanh ngọc lục bảo.
   - Ngôi sao lấp lánh (Sparkle Star) ở góc trên tượng trưng cho tính năng dọn dẹp sạch bóng, cùng huy hiệu khiên bảo mật ở góc dưới.

---

## ✨ Tính năng cốt lõi

1. **Quét & Phân loại ứng dụng toàn diện**:
   - Quét cả ứng dụng 64-bit, 32-bit và ứng dụng cài theo tài khoản người dùng (`HKLM`, `HKCU`).
   - Hiển thị biểu tượng ứng dụng gốc sắc nét, tên, nhà phát triển, phiên bản, ngày cài đặt và dung lượng.
   - Phân loại theo tab: **Tất cả chương trình**, **Mới cài gần đây (<60 ngày)**, **Dung lượng lớn (>500MB)**, **Ứng dụng Windows Store (UWP)**.

2. **Dọn tàn dư chuyên sâu (Deep Clean Leftovers Scan)**:
   - Tự động quét sâu sau khi gỡ:
     - Khóa Registry còn sót lại trong `HKCU\Software`, `HKLM\Software`, `WOW6432Node`, `Uninstall`.
     - Thư mục và tệp tin rác trong `%ProgramFiles%`, `%ProgramData%`, `%AppData%`, `%LocalAppData%`.
     - Phím tắt mồ côi trên Desktop và Start Menu.
   - Giao diện duyệt chi tiết và nút **"Dọn sạch tàn dư đã chọn"** chỉ với 1 click.

3. **Gỡ bỏ cưỡng chế (Force Uninstall)**:
   - Xử lý các phần mềm cứng đầu, mã độc hoặc bị lỗi uninstaller.
   - Tự động đóng (Kill) toàn bộ tiến trình liên quan đang chạy ngầm.
   - Xóa sạch thư mục cài đặt, dọn sạch khóa Registry và phím tắt.

4. **Gỡ cài đặt hàng loạt (Batch Uninstall)**:
   - Chọn nhiều phần mềm cùng lúc qua checkbox và nhấn **"Gỡ hàng loạt"** để tiết kiệm thời gian.

5. **Quản lý khởi động cùng Windows (Startup Manager)**:
   - Xem và xóa các phần mềm khởi động cùng hệ thống để giúp máy tính khởi động nhanh hơn.

6. **100% Không quảng cáo & Siêu nhẹ**:
   - Dung lượng chỉ ~160 KB.
   - Chạy trực tiếp mượt mà trên nền tảng .NET Framework và WPF có sẵn trên Windows 10/11 mà không cần cài thêm thư viện phụ thuộc nặng nề.

---

## 🚀 Hướng dẫn cài đặt

### Cách 1: Chạy file cài đặt Setup (Khuyên dùng)
- Mở thư mục: `C:\Users\admin\.gemini\antigravity\scratch\CleanUninstaller\`
- Chạy tệp tin: **`Setup_CleanUninstaller.exe`**
- Giao diện cài đặt Setup Wizard Glassmorphic sẽ hỗ trợ:
  - Chọn thư mục cài đặt (mặc định: `C:\Program Files\CleanUninstaller` hoặc `%LocalAppData%\Programs\CleanUninstaller`).
  - Tự động tạo biểu tượng ngoài màn hình Desktop và trong Start Menu.
  - Tự động tích hợp vào mục *Apps & Features / Add or Remove Programs* của Windows.
  - Tích hợp sẵn trình gỡ bỏ `Uninstall.exe` sạch sẽ khi bạn không muốn sử dụng nữa.

### Cách 2: Sử dụng bản Portable (Chạy ngay không cần cài đặt)
- Bạn có thể chạy trực tiếp: `C:\Users\admin\.gemini\antigravity\scratch\CleanUninstaller\build\CleanUninstaller.exe`

---

## 🛠️ Biên dịch lại mã nguồn
Nhấp đúp chuột vào tệp tin **`build.bat`** để tự động biên dịch lại toàn bộ ứng dụng và tạo ra file cài đặt `Setup_CleanUninstaller.exe`.
