# Video Hosting Strategy

## 1. Mục tiêu
Project này là web phim học tập chạy local, không public.
Vì vậy video sẽ được lưu trực tiếp trong project để phát trên chính website.

---

## 2. Cách lưu video
Video được lưu trong:

wwwroot/videos/

Ảnh thumbnail được lưu trong:

wwwroot/images/

Ví dụ:
- /videos/interstellar.mp4
- /images/interstellar.jpg

---

## 3. Nguyên tắc lưu dữ liệu
- File video thật nằm trong thư mục wwwroot/videos
- Database chỉ lưu đường dẫn tương đối
- Web phát video bằng thẻ video HTML

Ví dụ:
VideoUrl = /videos/interstellar.mp4

---

## 4. Luồng upload video
1. Admin mở form thêm phim
2. Chọn file video
3. Server nhận IFormFile
4. Server lưu file vào wwwroot/videos
5. Database lưu VideoUrl
6. User mở trang chi tiết phim
7. Trình duyệt phát video ngay trên web

---

## 5. Luồng xem video
1. Controller lấy thông tin phim từ DB
2. View nhận model Movie
3. View render thẻ video
4. Source của video lấy từ Model.VideoUrl
5. Browser load video trực tiếp từ thư mục static files

---

## 6. Thẻ video mẫu

<video controls width="100%">
    <source src="@Model.VideoUrl" type="video/mp4" />
</video>

---

## 7. Định dạng nên dùng
Khuyên dùng:
- mp4 (H.264)

Lý do:
- trình duyệt hỗ trợ tốt
- dễ test local
- ít lỗi hơn các định dạng khác

---

## 8. Hạn chế của cách này
- file project sẽ nặng hơn
- không tối ưu cho nhiều người dùng
- không có adaptive streaming như Netflix thật
- không phù hợp production lớn

Tuy nhiên với project học tập cá nhân thì hoàn toàn phù hợp.

---

## 9. Hướng mở rộng về sau
Nếu muốn nâng cấp:
- lưu video ở cloud storage
- lưu video ở server media riêng
- dùng HLS hoặc DASH
- thêm phân quyền xem phim
- thêm streaming tối ưu

Hiện tại chưa cần làm các phần này.

---

## 10. Cấu trúc thư mục đề xuất

wwwroot/
- images/
- videos/
- uploads/

Có thể dùng:
- images: lưu thumbnail, poster
- videos: lưu file phim
- uploads: nơi tạm lưu file upload nếu cần

---

## 11. Quy tắc đặt tên file
Nên đặt file dễ quản lý:
- movie-title-2025.mp4
- movie-title-thumb.jpg

Tránh:
- tên file có dấu
- tên file có khoảng trắng dài
- tên file quá khó đọc

---

## 12. Kết luận
Ở giai đoạn hiện tại:
- không dùng host ngoài
- không dùng YouTube
- không dùng cloud
- phát video trực tiếp từ project local

Đây là giải pháp phù hợp nhất cho mục tiêu học tập.