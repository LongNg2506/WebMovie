# AI Workflow Rules

## 1. Mục tiêu file này
File này giúp ChatGPT / Claude hiểu cách làm việc với project.
AI phải bám theo cấu trúc và mục tiêu của dự án.

---

## 2. Thông tin dự án
- Tên dự án: MovieWeb
- Loại dự án: Web phim kiểu Netflix bản học tập
- Công nghệ: ASP.NET Core MVC + SQL Server + EF Core
- Mục tiêu: học cách xây dựng web phim và tích hợp AI
- Môi trường hiện tại: local, không public

---

## 3. AI được dùng để làm gì
- giải thích kiến trúc
- sinh code từng bước
- sửa lỗi
- đề xuất cấu trúc project
- sinh model, controller, service, view
- hỗ trợ tích hợp AI API
- gợi ý cách tổ chức database
- tạo tài liệu kỹ thuật
- refactor code cho dễ hiểu hơn

---

## 4. Quy tắc khi AI sinh code
AI phải:
- ưu tiên code dễ hiểu
- ưu tiên cách làm phù hợp người mới học
- dùng ASP.NET Core MVC
- dùng EF Core
- dùng SQL Server
- dùng Razor Views
- tránh overengineering
- không tự đổi kiến trúc nếu chưa được yêu cầu
- giữ controller gọn
- đưa business logic vào service
- khi thêm tính năng mới phải nói rõ cần tạo file nào

---

## 5. Quy tắc output
Khi AI trả lời code:
1. Giải thích ngắn chức năng
2. Liệt kê file cần tạo / sửa
3. Viết code theo từng file
4. Giải thích cách chạy
5. Nếu có migration thì ghi rõ lệnh

---

## 6. Cách AI nên hiểu project
Project này:
- không cần chuẩn production quá cao ở giai đoạn đầu
- ưu tiên chạy được trước
- ưu tiên học được luồng xử lý
- có thể dùng file video local trong wwwroot/videos
- có thể dùng ảnh local trong wwwroot/images

---

## 7. Quy tắc khi thêm AI thật vào website
Khi tích hợp OpenAI hoặc Claude:
- tạo interface riêng cho provider
- không viết code gọi AI rải rác nhiều nơi
- tạo thư mục Services/AI
- cấu hình API key trong appsettings hoặc user secrets
- không hardcode API key trong source code
- tách logic gọi AI khỏi controller

---

## 8. Cấu trúc AI đề xuất

Services/
- AI/
  - IAiProvider.cs
  - OpenAiProvider.cs
  - ClaudeProvider.cs
  - AiMovieService.cs

---

## 9. Use cases AI dự kiến
### Use case 1
Tìm phim bằng mô tả tự nhiên
Ví dụ:
"gợi ý phim buồn nhưng đẹp"

### Use case 2
Sinh mô tả phim cho admin

### Use case 3
Sinh tagline phim

### Use case 4
Giải thích vì sao nên xem phim này

---

## 10. Những điều AI không nên tự làm
- không tự sửa toàn bộ project khi chưa được yêu cầu
- không đổi database tùy tiện
- không thêm nhiều pattern phức tạp nếu không cần
- không thêm microservice
- không dùng cấu trúc quá nặng cho project học tập

---

## 11. Prompt mẫu khi làm việc với AI
- Hãy đọc PROJECT.md và DATABASE.md trước khi viết code
- Hãy tạo model Movie theo đúng kiến trúc hiện tại
- Hãy tạo MoviesController + MovieService cho project MVC này
- Hãy giúp tôi thêm chức năng upload video local vào wwwroot/videos
- Hãy giúp tôi tích hợp OpenAI theo cấu trúc trong AI_WORKFLOW.md