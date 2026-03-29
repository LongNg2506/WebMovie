# MovieWeb Project Overview

## 1. Mục tiêu dự án
Đây là project học tập cá nhân để tìm hiểu cách xây dựng một website xem phim kiểu Netflix bằng C#.

Project không hướng tới public production ở giai đoạn đầu.
Mục tiêu hiện tại là:
- học ASP.NET Core MVC
- học Entity Framework Core
- học SQL Server
- học cách tổ chức project thực tế
- học cách tích hợp AI vào project
- học cách phát video trực tiếp trên web nội bộ/local

---

## 2. Công nghệ sử dụng
- ASP.NET Core MVC
- C#
- Entity Framework Core
- SQL Server
- Razor Views
- Bootstrap / CSS custom
- Local file storage cho video và ảnh
- Có kế hoạch tích hợp OpenAI hoặc Claude API

---

## 3. Phạm vi giai đoạn đầu
Project chỉ phục vụ học tập cá nhân, chạy local trên máy cá nhân.

Chức năng giai đoạn đầu:
- xem danh sách phim
- xem chi tiết phim
- phát video ngay trên website
- tìm kiếm phim
- phân loại theo thể loại
- admin thêm / sửa / xóa phim
- lưu đường dẫn video trong database
- video được lưu trong thư mục của project

---

## 4. Kiến trúc dự án
Cấu trúc theo MVC:

- Controllers: nhận request, xử lý điều hướng
- Models: entity, viewmodel, dto
- Data: DbContext và cấu hình database
- Services: business logic
- Views: giao diện Razor
- wwwroot: css, js, images, videos

Luồng xử lý cơ bản:

Browser
-> Controller
-> Service
-> DbContext
-> SQL Server
-> Service
-> Controller
-> View

---

## 5. Cấu trúc thư mục dự kiến

MovieWeb/
- Controllers/
- Models/
- Data/
- Services/
- Views/
- wwwroot/
  - css/
  - js/
  - images/
  - videos/
- PROJECT.md
- AI_WORKFLOW.md
- DATABASE.md
- VIDEO_HOSTING.md
- TODO.md
- Program.cs
- appsettings.json

---

## 6. Chức năng chính

### Người dùng
- xem trang chủ
- xem danh sách phim
- xem chi tiết phim
- xem video trực tiếp trên web
- tìm kiếm phim
- lọc theo thể loại
- xem phim nổi bật / mới cập nhật

### Admin
- thêm phim
- sửa phim
- xóa phim
- upload ảnh thumbnail
- upload video
- quản lý thể loại

---

## 7. Chức năng AI dự kiến
AI chưa phải ưu tiên ngay ở bản đầu, nhưng sẽ được thiết kế để bổ sung sau.

Các chức năng AI dự kiến:
- tìm phim bằng mô tả tự nhiên
- gợi ý phim theo sở thích
- sinh mô tả phim cho admin
- sinh tagline / từ khóa / nội dung SEO
- chatbot gợi ý phim
- hỗ trợ phân loại phim theo mood / genre

AI sẽ không truy cập DB trực tiếp.
Backend C# sẽ gọi API AI rồi xử lý dữ liệu trả về.

---

## 8. Quy tắc code
- Controller không chứa business logic phức tạp
- Business logic đặt trong Services
- Dùng async/await khi làm việc với DB hoặc file
- Không query database trong View
- Tên class, file, folder phải thống nhất
- Ưu tiên code dễ hiểu, phù hợp người mới học
- Chưa tối ưu quá sớm
- Làm chức năng nhỏ, chạy được trước rồi mới mở rộng

---

## 9. Luồng thêm phim
1. Admin mở trang tạo phim
2. Nhập thông tin phim
3. Chọn thumbnail
4. Chọn file video
5. Server lưu ảnh vào wwwroot/images
6. Server lưu video vào wwwroot/videos
7. Database lưu đường dẫn tương đối
8. Người dùng mở trang chi tiết phim
9. Web phát video bằng thẻ video HTML

---

## 10. Luồng xem phim
1. User vào trang danh sách phim
2. Chọn phim
3. Controller lấy thông tin phim từ database
4. View hiển thị thông tin phim
5. Thẻ video đọc đường dẫn VideoUrl
6. Trình duyệt phát video trực tiếp từ thư mục wwwroot/videos

---

## 11. Giai đoạn phát triển
### Phase 1
- setup project
- tạo database
- tạo Movies CRUD
- phát video local

### Phase 2
- thêm Genre
- thêm Movie Detail
- làm giao diện đẹp hơn

### Phase 3
- thêm upload thumbnail và video
- thêm tìm kiếm
- thêm phân loại phim

### Phase 4
- thêm AI search
- thêm AI recommendation
- thêm AI content generation cho admin

---

## 12. Mục tiêu hiện tại
Tập trung vào:
- hoàn thiện nền tảng MVC
- lưu dữ liệu bằng SQL Server
- phát phim trực tiếp trên web local
- viết code gọn, dễ học, dễ nhờ AI hỗ trợ