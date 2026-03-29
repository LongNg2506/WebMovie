# Database Design

## 1. Mục tiêu database
Database dùng để lưu thông tin phim, thể loại và đường dẫn file video / ảnh.

Hiện tại project học tập nên ưu tiên đơn giản, dễ hiểu, dễ mở rộng.

---

## 2. Database name
MovieWebDb

---

## 3. Bảng chính giai đoạn đầu

### Movies
Lưu thông tin cơ bản của phim.

Các cột:
- Id
- Title
- Description
- ThumbnailUrl
- TrailerUrl
- VideoUrl
- ReleaseYear
- DurationMinutes
- Country
- IsFeatured
- CreatedAt

---

### Genres
Lưu thể loại phim.

Các cột:
- Id
- Name
- Description

---

### MovieGenres
Bảng trung gian giữa Movies và Genres.

Các cột:
- MovieId
- GenreId

---

## 4. Quan hệ
- Một phim có thể có nhiều thể loại
- Một thể loại có thể có nhiều phim
- Movies và Genres quan hệ nhiều-nhiều qua MovieGenres

---

## 5. Mở rộng về sau
Có thể thêm:

### Episodes
Dùng cho phim bộ.
- Id
- MovieId
- Title
- EpisodeNumber
- VideoUrl
- CreatedAt

### Users
Nếu cần đăng nhập.
- Id
- UserName
- Email
- PasswordHash

### Favorites
- Id
- UserId
- MovieId
- CreatedAt

### WatchHistories
- Id
- UserId
- MovieId
- WatchedAt
- ProgressSeconds

### Comments
- Id
- UserId
- MovieId
- Content
- CreatedAt

### Ratings
- Id
- UserId
- MovieId
- Score
- CreatedAt

---

## 6. Model Movie đề xuất

- Id: int
- Title: nvarchar(200)
- Description: nvarchar(max)
- ThumbnailUrl: nvarchar(500)
- TrailerUrl: nvarchar(500)
- VideoUrl: nvarchar(500)
- ReleaseYear: int
- DurationMinutes: int
- Country: nvarchar(100)
- IsFeatured: bit
- CreatedAt: datetime

---

## 7. Model Genre đề xuất

- Id: int
- Name: nvarchar(100)
- Description: nvarchar(500)

---

## 8. Dữ liệu file trong database
Database không lưu file video thật.
Database chỉ lưu đường dẫn tương đối.

Ví dụ:
- ThumbnailUrl = /images/interstellar.jpg
- VideoUrl = /videos/interstellar.mp4

---

## 9. Lý do thiết kế như vậy
- dễ làm
- dễ debug
- phù hợp project local
- học rõ luồng upload file và lưu path
- chưa cần cloud storage
- chưa cần streaming nâng cao

---

## 10. Nguyên tắc migration
Mỗi lần thay đổi model:
1. sửa model
2. sửa DbContext nếu cần
3. Add-Migration
4. Update-Database

---

## 11. Seed data giai đoạn đầu
Nên có dữ liệu mẫu:
- 5 đến 10 phim
- 4 đến 6 thể loại
- vài ảnh thumbnail
- 1 đến 2 video mẫu để test player

---

## 12. Thiết kế cho AI về sau
Nếu thêm AI recommendation có thể thêm bảng:

### AiSearchLogs
- Id
- UserPrompt
- ParsedIntent
- CreatedAt

### RecommendationLogs
- Id
- MovieId
- Reason
- CreatedAt

Hiện tại chưa cần tạo ngay.