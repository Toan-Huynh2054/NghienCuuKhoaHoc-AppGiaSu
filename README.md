# 🎓 Learn With Mentor - Nền tảng Kết nối Học viên và Gia sư

## 📖 Giới thiệu

**Learn With Mentor** là một nền tảng giáo dục trực tuyến hiện đại, kết nối học viên với gia sư chất lượng. Hệ thống cho phép học viên đăng bài toán, nhận lời giải chi tiết từ gia sư, và thanh toán trực tuyến an toàn.

### ✨ Điểm nổi bật

- 🎯 **4 vai trò**: Student (Học viên), Tutor (Gia sư), University (Nhà trường), Admin (Quản trị viên)
- 💎 **Premium**: Gói nâng cấp với nhiều tính năng đặc biệt
- 👥 **Học nhóm**: Tạo nhóm học tập, chia sẻ chi phí
- 💬 **Chat realtime**: Trò chuyện trực tiếp với SignalR
- 🌐 **Cộng đồng**: Đăng bài, bình luận, tương tác với reactions
- 💳 **Thanh toán SePay**: Tích hợp cổng thanh toán trực tuyến
- 🤖 **AI hỗ trợ**: Tích hợp Google Gemini AI
- 🎨 **UI/UX hiện đại**: Giao diện đẹp mắt, responsive

---

## 🛠️ Công nghệ sử dụng

### Backend
- **ASP.NET Core 8.0 MVC** - Framework chính
- **Entity Framework Core** - ORM để làm việc với database
- **SQL Server** - Hệ quản trị cơ sở dữ liệu
- **SignalR** - Realtime communication (Chat, Community)
- **Session-based Authentication** - Xác thực người dùng

### Frontend
- **Razor Pages** - Template engine
- **Bootstrap 5** - CSS Framework
- **Bootstrap Icons** - Icon library
- **Chart.js** - Biểu đồ thống kê
- **CKEditor** - Rich text editor
- **SweetAlert2** - Alert messages

### External Services
- **SePay Gateway** - Cổng thanh toán trực tuyến
- **Google Gemini AI** - AI assistant
- **Swagger/OpenAPI** - API documentation

---

## 📁 Cấu trúc dự án

```
Webgiasu/
│
├── Controllers/              # Controllers xử lý logic
│   ├── AccountController.cs  # Đăng ký, đăng nhập
│   ├── StudentController.cs  # Chức năng học viên
│   ├── TutorController.cs    # Chức năng gia sư
│   ├── UniversityController.cs # Chức năng nhà trường
│   ├── AdminController.cs    # Quản trị hệ thống
│   ├── PremiumController.cs  # Nâng cấp Premium
│   ├── SePayController.cs    # Webhook thanh toán
│   └── AiController.cs       # AI chatbot
│
├── Models/                   # Data models
│   ├── User.cs              # Người dùng
│   ├── Problem.cs           # Bài toán
│   ├── Solution.cs          # Lời giải
│   ├── Payment.cs           # Thanh toán cá nhân
│   ├── GroupPayment.cs      # Thanh toán nhóm
│   ├── Rating.cs            # Đánh giá
│   ├── Friendship.cs        # Bạn bè
│   ├── Message.cs           # Tin nhắn
│   ├── ProblemGroups.cs     # Nhóm học tập
│   ├── ProblemGroupMember.cs # Thành viên nhóm
│   ├── ProblemGroupInvite.cs # Lời mời nhóm
│   ├── CommunityPost.cs     # Bài đăng cộng đồng
│   ├── CommunityComment.cs  # Bình luận
│   ├── CommunityPostLike.cs # Reaction bài đăng
│   ├── CommunityCommentLike.cs # Reaction bình luận
│   ├── UniversityClass.cs   # Lớp học (nhà trường)
│   └── ViewModels/          # View models
│
├── Services/                # Business logic
│   ├── IUserService.cs / UserService.cs
│   ├── IProblemService.cs / ProblemService.cs
│   ├── ISolutionService.cs / SolutionService.cs
│   ├── IPaymentService.cs / PaymentService.cs
│   ├── IRatingService.cs / RatingService.cs
│   ├── IFriendshipService.cs / FriendshipService.cs
│   ├── IMessageService.cs / MessageService.cs
│   ├── ICommunityService.cs / CommunityService.cs
│   ├── IPremiumService.cs / PremiumService.cs
│   ├── IProblemGroupService.cs / ProblemGroupService.cs
│   ├── GeminiService.cs     # Google AI
│   └── SePayGateway.cs      # SePay integration
│
├── Hubs/                    # SignalR Hubs
│   ├── ChatHub.cs           # Chat realtime
│   └── CommunityHub.cs      # Community realtime
│
├── Views/                   # Razor views
│   ├── Shared/              # Layout chung
│   │   ├── _Layout.cshtml
│   │   ├── _StudentLayout.cshtml
│   │   ├── _TutorLayout.cshtml
│   │   ├── _UniversityLayout.cshtml
│   │   └── _AdminLayout.cshtml
│   ├── Home/
│   ├── Account/
│   ├── Student/
│   ├── Tutor/
│   ├── University/
│   └── Admin/
│
├── wwwroot/                 # Static files
│   ├── css/                 # Stylesheets
│   ├── js/                  # JavaScript
│   ├── images/              # Hình ảnh
│   └── files/               # File tải lên
│
├── Migrations/              # EF Core migrations
├── appsettings.json         # Cấu hình ứng dụng
└── Program.cs               # Entry point
```

---

## 💡 Tính năng chính

### 🎓 Học viên (Student)

#### Quản lý bài toán
- ✅ Đăng bài toán (cá nhân hoặc nhóm)
- ✅ Chọn môn học, độ khó, deadline
- ✅ Upload hình ảnh & file đính kèm
- ✅ Tùy chỉnh giá
- ✅ Xem lời giải từ gia sư
- ✅ Đánh giá & feedback

#### Học nhóm
- ✅ Tạo nhóm học tập
- ✅ Mời bạn bè tham gia
- ✅ Chia sẻ chi phí
- ✅ Thanh toán theo thành viên

#### Kết bạn & Chat
- ✅ Gửi/nhận lời mời kết bạn
- ✅ Quản lý danh sách bạn bè
- ✅ Chat realtime với SignalR
- ✅ Typing indicator
- ✅ Thông báo tin nhắn chưa đọc

#### Cộng đồng
- ✅ Đăng bài ẩn danh
- ✅ Bình luận
- ✅ React (like, love, haha, angry)
- ✅ Sửa/xóa bài viết

#### Premium
- ✅ Xem chi tiết hồ sơ gia sư
- ✅ Ưu tiên bài đăng
- ✅ Gợi ý gia sư phù hợp
- ✅ Tăng tỉ lệ được nhận

#### Thanh toán
- ✅ Thanh toán SePay
- ✅ Lịch sử giao dịch
- ✅ Webhook tự động cập nhật

---

### 👨‍🏫 Gia sư (Tutor)

#### Nhận bài toán
- ✅ Xem danh sách bài toán chờ giải
- ✅ Lọc theo môn học, độ khó
- ✅ Nhận bài phù hợp

#### Gửi lời giải
- ✅ Soạn lời giải chi tiết
- ✅ Upload file đính kèm
- ✅ Theo dõi trạng thái

#### Quản lý
- ✅ Dashboard thống kê
- ✅ Bài đang làm
- ✅ Lịch sử bài đã giải
- ✅ Thu nhập

#### Đánh giá
- ✅ Xem rating từ học viên
- ✅ Phản hồi feedback
- ✅ Cải thiện chất lượng

#### Premium
- ✅ Hồ sơ nổi bật
- ✅ Nhận yêu cầu nhanh hơn
- ✅ Thống kê chi tiết

---

### 🏫 Nhà trường (University)

#### Quản lý lớp học
- ✅ Tạo lớp học
- ✅ Thêm học viên, giáo viên
- ✅ Theo dõi tiến độ
- ✅ Thống kê lớp học

#### Quản lý thành viên
- ✅ Danh sách học viên
- ✅ Danh sách giáo viên
- ✅ Phân quyền
- ✅ Xóa thành viên

#### Thống kê
- ✅ Số lượng lớp học
- ✅ Tổng số thành viên
- ✅ Biểu đồ hoạt động

---

### 🔐 Admin

#### Quản lý người dùng
- ✅ Duyệt tài khoản gia sư
- ✅ Quản lý tất cả user
- ✅ Khóa/mở khóa tài khoản
- ✅ Reset mật khẩu

#### Quản lý bài toán
- ✅ Xem tất cả bài toán
- ✅ Xóa bài không phù hợp
- ✅ Thống kê theo trạng thái

#### Quản lý thanh toán
- ✅ Lịch sử giao dịch
- ✅ Thống kê doanh thu
- ✅ Xử lý khiếu nại

#### Dashboard
- ✅ Tổng quan hệ thống
- ✅ Biểu đồ doanh thu
- ✅ Biểu đồ bài toán
- ✅ Thống kê người dùng
- ✅ Top gia sư

---

## 🗄️ Database Schema

### Users
- Id (PK)
- Username, Password, FullName, Email, PhoneNumber
- Role (Student/Tutor/University/Admin)
- EducationLevel, Grade, Faculty, Major
- IsApproved (cho Tutor)
- IsPremium, PremiumExpiredAt
- Bio, Subjects, Education, ExperienceYears (cho Tutor)
- RegisteredDate

### Problems
- Id (PK), StudentId (FK)
- Title, Description
- Type, SubjectName, Difficulty
- ImageUrl, AttachmentFile
- Deadline, Price
- Status, AssignedTutorId (FK)
- CreatedDate

### Solutions
- Id (PK), ProblemId (FK), TutorId (FK)
- Content, FileUrl
- SubmittedDate, Rating, Feedback

### Payments
- Id (PK), StudentId (FK), ProblemId (FK)
- Amount, Status
- CreatedDate, CompletedDate, TransactionId

### ProblemGroups
- Id (PK), ProblemId (FK), CreatedByUserId (FK)
- GroupName, TotalPrice, PricePerMember
- Status, CreatedAt

### ProblemGroupMembers
- Id (PK), GroupId (FK), UserId (FK)
- Role, PaymentStatus, JoinedAt

### ProblemGroupInvites
- Id (PK), GroupId (FK)
- InvitedUserId (FK), InvitedByUserId (FK)
- Status, InvitedAt, RespondedAt

### GroupPayments
- Id (PK), GroupId (FK), MemberId (FK), UserId (FK)
- Amount, Status
- CreatedDate, CompletedDate, TransactionId

### Friendships
- Id (PK), RequesterId (FK), AddresseeId (FK)
- Status, RequestedDate, RespondedDate

### Messages
- Id (PK), SenderId (FK), ReceiverId (FK)
- Content, SentDate, IsRead
- IsDeletedBySender, IsDeletedByReceiver

### CommunityPosts
- Id (PK), UserId (FK)
- Title, Content, Category
- CreatedAt, IsDeleted, IsLocked

### CommunityComments
- Id (PK), PostId (FK), UserId (FK)
- Content, IsAnonymous
- CreatedAt, IsDeleted

### CommunityPostLikes / CommunityCommentLikes
- Id (PK), PostId/CommentId (FK), UserId (FK)
- ReactionType (like/love/haha/angry)
- CreatedAt

### Ratings
- Id (PK), ProblemId (FK), StudentId (FK), TutorId (FK)
- Stars (1-5), Comment, CreatedAt

### UniversityClasses
- Id (PK), UniversityId (FK)
- ClassName, Description, CreatedDate

---

## 🚀 Cách chạy dự án

### Yêu cầu hệ thống

- **.NET 8.0 SDK** - [Download](https://dotnet.microsoft.com/download)
- **SQL Server** (LocalDB hoặc SQL Server Express)
- **Visual Studio 2022** hoặc **VS Code** hoặc **Rider**
- **Git** (để clone repo)

### Các bước cài đặt

#### 1. Clone repository

```bash
git clone https://github.com/Toan-Huynh2054/NghienCuuKhoaHoc-AppGiaSu.git
cd learnmentor
```

#### 2. Cấu hình Database

Mở file `appsettings.json` và cập nhật connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=LearnWithMentorDB;Trusted_Connection=true;TrustServerCertificate=true"
  }
}
```

#### 3. Chạy Migration

```bash
dotnet ef database update
```

Hoặc sử dụng Package Manager Console trong Visual Studio:

```powershell
Update-Database
```

#### 4. Khôi phục packages

```bash
dotnet restore
```

#### 5. Build project

```bash
dotnet build
```

#### 6. Run project

```bash
dotnet run
```

Hoặc nhấn `F5` trong Visual Studio.

#### 7. Mở trình duyệt

Truy cập: `https://localhost:7xxx` hoặc `http://localhost:5xxx`

---

## 👥 Tài khoản demo

### Học viên
- **Username**: `student1` / **Password**: `123456`
- **Username**: `student2` / **Password**: `123456`

### Gia sư (đã duyệt)
- **Username**: `tutor1` / **Password**: `123456`
- **Username**: `tutor2` / **Password**: `123456`

### Gia sư (chưa duyệt)
- **Username**: `tutor3` / **Password**: `123456`

### Nhà trường
- **Username**: `university` / **Password**: `123456`

### Admin
- **Username**: `admin` / **Password**: `admin123`

---

## 🔧 Cấu hình

### SePay Integration

Trong `appsettings.json`:

```json
{
  "SePay": {
    "AccountNumber": "YOUR_ACCOUNT_NUMBER",
    "AccountName": "YOUR_ACCOUNT_NAME",
    "SecretKey": "YOUR_SECRET_KEY",
    "ApiUrl": "https://api.sepay.vn",
    "QRBaseUrl": "https://qr.sepay.vn/img"
  }
}
```

### Google Gemini AI

Trong `appsettings.json`:

```json
{
  "Gemini": {
    "ApiKey": "YOUR_GEMINI_API_KEY",
    "Model": "gemini-pro"
  }
}
```

---

## 📊 API Documentation

Khi chạy ở môi trường Development, truy cập Swagger UI:

```
https://localhost:7xxx/swagger
```

---

## 🔐 Bảo mật

- ✅ Session-based authentication
- ✅ Role-based authorization
- ✅ CSRF protection
- ✅ SQL injection prevention (EF Core)
- ✅ XSS prevention (Razor encoding)
- ✅ Secure password storage

---

## 🚧 Roadmap & Tính năng tương lai

- [ ] Email notification (đăng ký, reset password, thông báo)
- [ ] SMS notification
- [ ] Export PDF/Excel (hóa đơn, báo cáo)
- [ ] Advanced search & filter
- [ ] Pagination
- [ ] Mobile app (React Native / Flutter)
- [ ] Video call hỗ trợ
- [ ] Gamification (điểm, huy hiệu, xếp hạng)
- [ ] Blockchain cho certificate
- [ ] Multi-language (i18n)

---

## 🐛 Báo lỗi & Đóng góp

Nếu bạn phát hiện lỗi hoặc muốn đóng góp, vui lòng:

1. Fork repository
2. Tạo branch mới (`git checkout -b feature/AmazingFeature`)
3. Commit changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to branch (`git push origin feature/AmazingFeature`)
5. Mở Pull Request

---

## 📄 License

Dự án này được cấp phép theo giấy phép **MIT License**.

---

## 👨‍💻 Tác giả
Phạm minh hiếu

- GitHub: [@Toan-Huynh2054](https://github.com/Toan-Huynh2054)
- Repository: [NghienCuuKhoaHoc-AppGiaSu](https://github.com/Toan-Huynh2054/NghienCuuKhoaHoc-AppGiaSu)

---

## 🙏 Lời cảm ơn

- ASP.NET Core Team
- Bootstrap Team
- SignalR Team
- Chart.js Team
- CKEditor Team
- Google Gemini AI
- SePay

---

## 📞 Liên hệ

Nếu bạn có câu hỏi hoặc cần hỗ trợ, vui lòng liên hệ qua GitHub Issues.

---

**© 2024 Learn With Mentor. All rights reserved.**
