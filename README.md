# 🎓 Learn With Mentor - Nền tảng Kết nối Học viên và Gia sư

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-MVC-512BD4)](https://asp.net/)
[![Entity Framework](https://img.shields.io/badge/Entity_Framework-Core-512BD4)](https://docs.microsoft.com/en-us/ef/core/)
[![SignalR](https://img.shields.io/badge/SignalR-Realtime-00ADD8)](https://dotnet.microsoft.com/apps/aspnet/signalr)
[![Bootstrap](https://img.shields.io/badge/Bootstrap-5-7952B3?logo=bootstrap)](https://getbootstrap.com/)
[![Chart.js](https://img.shields.io/badge/Chart.js-4.4.0-FF6384?logo=chartdotjs)](https://www.chartjs.org/)
[![License](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

## 📖 Giới thiệu

**Learn With Mentor** là một nền tảng giáo dục trực tuyến hiện đại, kết nối học viên với gia sư chất lượng cao. Hệ thống cung cấp giải pháp toàn diện cho việc học tập trực tuyến, từ đăng bài toán, nhận lời giải chi tiết, đến thanh toán trực tuyến an toàn và quản lý học tập thông minh.

### 🌟 Điểm nổi bật

- 🎯 **6 vai trò hoàn chỉnh**: Student, Tutor, University, Mentor, MentorManager, Admin
- 💎 **Hệ thống Premium**: Gói nâng cấp với tính năng đặc quyền
- 👥 **Học nhóm thông minh**: Tạo nhóm, mời bạn bè, chia sẻ chi phí linh hoạt
- 💬 **Chat realtime**: SignalR với typing indicator, unread counter
- 🌐 **Cộng đồng tương tác**: Đăng bài ẩn danh, reactions (like/love/haha/angry)
- 💳 **Thanh toán tích hợp**: SePay Gateway với QR Code & Webhook
- 🤖 **AI Assistant**: Google Gemini AI hỗ trợ 24/7
- 📊 **Thống kê trực quan**: Chart.js với biểu đồ đa dạng
- 🎨 **UI/UX hiện đại**: Material Design, responsive, dark mode
- 🏫 **Quản lý nhà trường**: Tạo lớp học, quản lý giáo viên & học viên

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

## 🎯 Tính năng theo vai trò

### 🎓 Học viên (Student)

<details>
<summary><b>📚 Quản lý bài toán</b></summary>

- ✅ Đăng bài toán (chế độ cá nhân hoặc nhóm)
- ✅ Chọn môn học: Toán, Lý, Hóa, Anh, Văn, Sinh, Sử, Địa
- ✅ Chọn độ khó: Dễ (40k), Trung bình (60k), Khó (90k), Tùy chỉnh
- ✅ Upload hình ảnh (PNG, JPG, JPEG)
- ✅ Upload file đính kèm (PDF, DOC, DOCX - max 10MB)
- ✅ Đặt deadline cho bài toán
- ✅ Xem lời giải chi tiết từ gia sư
- ✅ Đánh giá gia sư (1-5 sao + comment)
- ✅ Chỉnh sửa bài toán (trước khi gia sư nhận)
- ✅ Xóa bài toán (trước khi gia sư nhận)
</details>

<details>
<summary><b>👥 Học nhóm (Group Study)</b></summary>

- ✅ Tạo nhóm học tập từ bài toán
- ✅ Đặt tên nhóm tùy chỉnh
- ✅ Mời bạn bè tham gia (chỉ bạn bè đã kết nối)
- ✅ Chia sẻ chi phí tự động (theo số thành viên)
- ✅ Thanh toán riêng cho từng thành viên
- ✅ Xem thông tin nhóm & danh sách thành viên
- ✅ Rời nhóm (trước khi gia sư nhận bài)
- ✅ Owner có quyền xóa thành viên
- ✅ Xem lời mời nhóm đang chờ
- ✅ Chấp nhận/Từ chối lời mời
</details>

<details>
<summary><b>👫 Kết bạn & Chat</b></summary>

- ✅ Gửi lời mời kết bạn
- ✅ Nhận lời mời kết bạn
- ✅ Chấp nhận/Từ chối lời mời
- ✅ Hủy lời mời đã gửi
- ✅ Hủy kết bạn
- ✅ Chat realtime với SignalR
- ✅ Typing indicator (đang nhập...)
- ✅ Unread message counter
- ✅ Message history
- ✅ Emoji support
- ✅ Auto-scroll to latest message
</details>

<details>
<summary><b>🌐 Cộng đồng (Community)</b></summary>

- ✅ Đăng bài ẩn danh
- ✅ Chọn danh mục: Học tập, Giải trí, Thảo luận, Chia sẻ
- ✅ Bình luận bài viết
- ✅ Reactions: Like, Love, Haha, Angry
- ✅ Realtime updates với SignalR
- ✅ Sửa bài viết (chỉ người đăng)
- ✅ Xóa bài viết (chỉ người đăng)
- ✅ Xem số lượt react & comment
</details>

<details>
<summary><b>💎 Premium Features</b></summary>

- ✅ Xem chi tiết hồ sơ gia sư
- ✅ Xem đánh giá & rating của gia sư
- ✅ Ưu tiên bài đăng
- ✅ Gợi ý gia sư phù hợp
- ✅ Tăng tỉ lệ được nhận
- ✅ Badge "Premium" nổi bật
- ✅ Hạn sử dụng: 30 ngày
</details>

<details>
<summary><b>💳 Thanh toán</b></summary>

- ✅ Thanh toán qua SePay Gateway
- ✅ QR Code thanh toán tự động
- ✅ Webhook cập nhật trạng thái realtime
- ✅ Lịch sử giao dịch đầy đủ
- ✅ Thống kê chi phí theo tháng
- ✅ Export PDF hóa đơn (coming soon)
</details>

<details>
<summary><b>📊 Thống kê cá nhân</b></summary>

- ✅ **Biểu đồ Pie**: Phân bố trạng thái bài toán
- ✅ **Biểu đồ Doughnut**: Phân loại độ khó
- ✅ **Biểu đồ Line**: Xu hướng chi phí học tập
- ✅ **Biểu đồ Bar**: Phân bố môn học
- ✅ **Quick Stats**: Tổng bài đăng, Đã giải, Đang giải, Chờ GV
- ✅ **Cards**: Hiệu suất tổng quan, Môn học, Hoạt động gần đây
</details>

---

### 👨‍🏫 Gia sư (Tutor)

<details>
<summary><b>📋 Nhận bài toán</b></summary>

- ✅ Xem danh sách bài toán chờ giải
- ✅ Lọc theo môn học
- ✅ Lọc theo độ khó
- ✅ Xem chi tiết bài toán trước khi nhận
- ✅ Nhận bài phù hợp với năng lực
- ✅ Xem deadline & giá trị bài toán
</details>

<details>
<summary><b>✍️ Gửi lời giải</b></summary>

- ✅ Soạn lời giải với CKEditor (rich text)
- ✅ Upload file đính kèm (PDF, DOC, DOCX)
- ✅ Theo dõi trạng thái bài toán
- ✅ Xem feedback từ học viên
- ✅ Cập nhật lời giải (nếu cần)
</details>

<details>
<summary><b>📊 Quản lý & Thống kê</b></summary>

- ✅ Dashboard tổng quan
- ✅ Danh sách bài đang làm
- ✅ Lịch sử bài đã giải
- ✅ Thống kê thu nhập
- ✅ **Biểu đồ Doughnut**: Phân loại độ khó
- ✅ **Biểu đồ Bar**: Phân bố môn học
- ✅ **Biểu đồ Line (Dual Axis)**: Xu hướng hoàn thành & Thu nhập
- ✅ **Biểu đồ Horizontal Bar**: Phân bố đánh giá (1-5 sao)
- ✅ **Quick Stats**: Tổng bài nhận, Đã hoàn thành, Đang làm, Thu nhập
- ✅ **Cards**: Hiệu suất, Môn học, Lời giải gần đây
</details>

<details>
<summary><b>⭐ Đánh giá</b></summary>

- ✅ Xem rating trung bình
- ✅ Xem tổng số đánh giá
- ✅ Xem chi tiết từng đánh giá
- ✅ Phân tích đánh giá theo sao
- ✅ Cải thiện chất lượng dựa trên feedback
</details>

<details>
<summary><b>💎 Premium Tutor</b></summary>

- ✅ Hồ sơ nổi bật trong danh sách
- ✅ Badge "Premium Tutor"
- ✅ Nhận yêu cầu nhanh hơn
- ✅ Thống kê chi tiết hơn
- ✅ Ưu tiên hiển thị
</details>

---

### 🏫 Nhà trường (University)

<details>
<summary><b>🏛️ Quản lý lớp học</b></summary>

- ✅ Tạo lớp học mới
- ✅ Đặt tên & mô tả lớp
- ✅ Xem danh sách lớp học
- ✅ Xem chi tiết lớp học
- ✅ Thống kê theo lớp
- ✅ Xóa lớp học (nếu trống)
</details>

<details>
<summary><b>👨‍💼 Quản lý Mentor Manager</b></summary>

- ✅ Tạo tài khoản MentorManager
- ✅ Gán quyền quản lý lớp
- ✅ Danh sách MentorManager
- ✅ Xem thông tin chi tiết
- ✅ Xóa MentorManager
</details>

<details>
<summary><b>👨‍🏫 Quản lý Mentor (Giáo viên)</b></summary>

- ✅ Xem danh sách giáo viên
- ✅ Thêm giáo viên vào lớp
- ✅ Xóa giáo viên khỏi lớp
- ✅ Xem hồ sơ giáo viên
- ✅ Thống kê hiệu suất giảng dạy
</details>

<details>
<summary><b>🎓 Quản lý học viên</b></summary>

- ✅ Xem danh sách học viên
- ✅ Thêm học viên vào lớp
- ✅ Xóa học viên khỏi lớp
- ✅ Xem tiến độ học tập
- ✅ Thống kê kết quả
</details>

<details>
<summary><b>📊 Thống kê & Báo cáo</b></summary>

- ✅ Tổng số lớp học
- ✅ Tổng số giáo viên
- ✅ Tổng số học viên
- ✅ Biểu đồ hoạt động
- ✅ Báo cáo chi tiết
</details>

---

### 👨‍💼 Mentor Manager

<details>
<summary><b>🏛️ Quản lý lớp học được gán</b></summary>

- ✅ Xem danh sách lớp được quản lý
- ✅ Xem chi tiết lớp học
- ✅ Thống kê lớp học
</details>

<details>
<summary><b>👨‍🏫 Quản lý Mentor</b></summary>

- ✅ Tạo tài khoản Mentor
- ✅ Gán Mentor vào lớp
- ✅ Xóa Mentor khỏi lớp
- ✅ Xem danh sách Mentor
- ✅ Xem hồ sơ Mentor
</details>

<details>
<summary><b>📊 Thống kê</b></summary>

- ✅ Số lượng lớp được quản lý
- ✅ Tổng số Mentor
- ✅ Hiệu suất giảng dạy
</details>

---

### 👨‍🏫 Mentor (Giáo viên trong lớp)

<details>
<summary><b>🏛️ Quản lý lớp học</b></summary>

- ✅ Xem danh sách lớp được phân công
- ✅ Xem thông tin lớp học
- ✅ Xem danh sách học viên trong lớp
</details>

<details>
<summary><b>📊 Dashboard</b></summary>

- ✅ Tổng số lớp đang dạy
- ✅ Tổng số học viên
- ✅ Thống kê cơ bản
</details>

---

### 🔐 Quản trị viên (Admin)

<details>
<summary><b>👥 Quản lý người dùng</b></summary>

- ✅ Duyệt tài khoản gia sư mới
- ✅ Xem tất cả users (Student, Tutor, University)
- ✅ Khóa/Mở khóa tài khoản
- ✅ Reset mật khẩu
- ✅ Xóa tài khoản
- ✅ Thống kê theo vai trò
</details>

<details>
<summary><b>👨‍💼 Quản lý Mentor & MentorManager</b></summary>

- ✅ Tạo tài khoản Mentor
- ✅ Tạo tài khoản MentorManager
- ✅ Xem danh sách Mentor
- ✅ Xem danh sách MentorManager
- ✅ Xóa tài khoản
</details>

<details>
<summary><b>📚 Quản lý bài toán</b></summary>

- ✅ Xem tất cả bài toán
- ✅ Lọc theo trạng thái
- ✅ Xem chi tiết bài toán
- ✅ Xóa bài không phù hợp
- ✅ Thống kê theo môn học, độ khó
</details>

<details>
<summary><b>💳 Quản lý thanh toán</b></summary>

- ✅ Xem tất cả giao dịch
- ✅ Lọc theo trạng thái thanh toán
- ✅ Thống kê doanh thu
- ✅ Xử lý khiếu nại
- ✅ Export báo cáo (coming soon)
</details>

<details>
<summary><b>📊 Dashboard & Thống kê</b></summary>

- ✅ **Tổng quan hệ thống**:
  - Tổng users (Student, Tutor, University)
  - Tổng bài toán (theo trạng thái)
  - Tổng giao dịch & doanh thu
  - Số gia sư chờ duyệt

- ✅ **Biểu đồ**:
  - Biểu đồ tròn: Phân bố users theo vai trò
  - Biểu đồ cột: Bài toán theo môn học
  - Biểu đồ đường: Doanh thu theo tháng
  - Biểu đồ cột: Bài toán theo trạng thái

- ✅ **Top Tutors**:
  - Xếp hạng gia sư theo rating
  - Số bài đã giải
  - Thu nhập
</details>

<details>
<summary><b>🛠️ Settings & Logs</b></summary>

- ✅ Cấu hình hệ thống
- ✅ Xem logs hoạt động
- ✅ Quản lý quyền hạn
</details>

---

## 🗄️ Database Schema

### **Core Tables**

#### **Users**
```sql
- Id (PK, int, Identity)
- Username (nvarchar(50), Unique, NOT NULL)
- Password (nvarchar(255), NOT NULL)
- FullName (nvarchar(100), NOT NULL)
- Email (nvarchar(100))
- PhoneNumber (nvarchar(20))
- Role (int: Student=0, Tutor=1, University=2, Admin=3, Mentor=4, MentorManager=5)
- EducationLevel (int, nullable) - TieuHoc, THCS, THPT, DaiHoc
- Grade (nvarchar(50), nullable) - Lớp học (dành cho Student)
- Faculty (nvarchar(100), nullable) - Khoa (dành cho University/Student DaiHoc)
- Major (nvarchar(100), nullable) - Ngành (dành cho University/Student DaiHoc)
- IsApproved (bit, default: false) - Dành cho Tutor
- Bio (nvarchar(MAX), nullable) - Giới thiệu bản thân (Tutor)
- Subjects (nvarchar(500), nullable) - Môn dạy (Tutor)
- Education (nvarchar(200), nullable) - Trình độ học vấn (Tutor)
- ExperienceYears (int, nullable) - Số năm kinh nghiệm (Tutor)
- Certificates (nvarchar(MAX), nullable) - Chứng chỉ (Tutor)
- IsPremium (bit, default: false)
- PremiumExpiredAt (DateTime, nullable)
- RegisteredDate (DateTime, default: GetDate())
```

#### **Problems**
```sql
- Id (PK, int, Identity)
- StudentId (FK -> Users.Id, NOT NULL)
- Title (nvarchar(200), NOT NULL)
- Description (nvarchar(MAX), NOT NULL)
- Type (int: Toan=0, Ly=1, Hoa=2, Anh=3, Van=4, Sinh=5, Su=6, Dia=7)
- SubjectName (nvarchar(100), nullable) - Tên môn cụ thể
- Difficulty (int: Easy=0, Medium=1, Hard=2, options=3)
- ImageUrl (nvarchar(500), nullable)
- AttachmentFile (nvarchar(500), nullable)
- Deadline (DateTime, nullable)
- Price (decimal(18,2), NOT NULL)
- Status (int: WaitingForTutor=0, InProgress=1, Solved=2)
- AssignedTutorId (FK -> Users.Id, nullable)
- CreatedDate (DateTime, default: GetDate())
```

#### **Solutions**
```sql
- Id (PK, int, Identity)
- ProblemId (FK -> Problems.Id, NOT NULL, OnDelete: Cascade)
- TutorId (FK -> Users.Id, NOT NULL)
- Content (nvarchar(MAX), NOT NULL)
- FileUrl (nvarchar(500), nullable)
- SubmittedDate (DateTime, default: GetDate())
- Rating (int, nullable, 1-5)
- Feedback (nvarchar(MAX), nullable)
```

### **Payment Tables**

#### **Payments** (Thanh toán cá nhân)
```sql
- Id (PK, int, Identity)
- StudentId (FK -> Users.Id, NOT NULL)
- ProblemId (FK -> Problems.Id, nullable)
- Amount (decimal(18,2), NOT NULL)
- Status (int: Pending=0, Completed=1, Failed=2)
- CreatedDate (DateTime, default: GetDate())
- CompletedDate (DateTime, nullable)
- TransactionId (nvarchar(100), nullable)
```

#### **GroupPayments** (Thanh toán nhóm)
```sql
- Id (PK, int, Identity)
- GroupId (FK -> ProblemGroups.Id, NOT NULL)
- MemberId (FK -> ProblemGroupMembers.Id, NOT NULL)
- UserId (FK -> Users.Id, NOT NULL)
- Amount (decimal(18,2), NOT NULL)
- Status (int: Pending=0, Completed=1, Failed=2)
- CreatedDate (DateTime, default: GetDate())
- CompletedDate (DateTime, nullable)
- TransactionId (nvarchar(100), nullable)
```

### **Group Study Tables**

#### **ProblemGroups**
```sql
- Id (PK, int, Identity)
- ProblemId (FK -> Problems.Id, NOT NULL, Unique)
- CreatedByUserId (FK -> Users.Id, NOT NULL)
- GroupName (nvarchar(200), NOT NULL)
- TotalPrice (decimal(18,2), NOT NULL)
- PricePerMember (decimal(18,2), NOT NULL)
- Status (int: Active=0, Completed=1, Cancelled=2)
- CreatedAt (DateTime, default: GetDate())
```

#### **ProblemGroupMembers**
```sql
- Id (PK, int, Identity)
- GroupId (FK -> ProblemGroups.Id, NOT NULL)
- UserId (FK -> Users.Id, NOT NULL)
- Role (int: Owner=0, Member=1)
- PaymentStatus (int: Pending=0, Paid=1)
- JoinedAt (DateTime, default: GetDate())
- Constraint: Unique(GroupId, UserId)
```

#### **ProblemGroupInvites**
```sql
- Id (PK, int, Identity)
- GroupId (FK -> ProblemGroups.Id, NOT NULL)
- InvitedUserId (FK -> Users.Id, NOT NULL)
- InvitedByUserId (FK -> Users.Id, NOT NULL)
- Status (int: Pending=0, Accepted=1, Rejected=2, Cancelled=3)
- InvitedAt (DateTime, default: GetDate())
- RespondedAt (DateTime, nullable)
```

### **Social Tables**

#### **Friendships**
```sql
- Id (PK, int, Identity)
- RequesterId (FK -> Users.Id, NOT NULL)
- AddresseeId (FK -> Users.Id, NOT NULL)
- Status (int: Pending=0, Accepted=1, Declined=2)
- RequestedDate (DateTime, default: GetDate())
- RespondedDate (DateTime, nullable)
- Constraint: Unique(RequesterId, AddresseeId)
```

#### **Messages**
```sql
- Id (PK, int, Identity)
- SenderId (FK -> Users.Id, NOT NULL)
- ReceiverId (FK -> Users.Id, NOT NULL)
- Content (nvarchar(MAX), NOT NULL)
- SentDate (DateTime, default: GetDate())
- IsRead (bit, default: false)
- IsDeletedBySender (bit, default: false)
- IsDeletedByReceiver (bit, default: false)
```

### **Community Tables**

#### **CommunityPosts**
```sql
- Id (PK, int, Identity)
- UserId (FK -> Users.Id, NOT NULL)
- Title (nvarchar(300), nullable)
- Content (nvarchar(MAX), NOT NULL)
- Category (nvarchar(50), nullable) - HocTap, GiaiTri, ThaoLuan, ChiaSe
- CreatedAt (DateTime, default: GetDate())
- IsDeleted (bit, default: false)
- IsLocked (bit, default: false)
```

#### **CommunityComments**
```sql
- Id (PK, int, Identity)
- PostId (FK -> CommunityPosts.Id, NOT NULL, OnDelete: Cascade)
- UserId (FK -> Users.Id, NOT NULL)
- Content (nvarchar(MAX), NOT NULL)
- IsAnonymous (bit, default: true)
- CreatedAt (DateTime, default: GetDate())
- IsDeleted (bit, default: false)
```

#### **CommunityPostLikes** (Reactions cho bài đăng)
```sql
- Id (PK, int, Identity)
- PostId (FK -> CommunityPosts.Id, NOT NULL, OnDelete: Cascade)
- UserId (FK -> Users.Id, NOT NULL)
- ReactionType (nvarchar(20), default: 'like') - like, love, haha, angry
- CreatedAt (DateTime, default: GetDate())
- Constraint: Unique(PostId, UserId)
```

#### **CommunityCommentLikes** (Reactions cho bình luận)
```sql
- Id (PK, int, Identity)
- CommentId (FK -> CommunityComments.Id, NOT NULL, OnDelete: Cascade)
- UserId (FK -> Users.Id, NOT NULL)
- ReactionType (nvarchar(20), default: 'like')
- CreatedAt (DateTime, default: GetDate())
- Constraint: Unique(CommentId, UserId)
```

### **Rating Table**

#### **Ratings**
```sql
- Id (PK, int, Identity)
- ProblemId (FK -> Problems.Id, NOT NULL)
- StudentId (FK -> Users.Id, NOT NULL)
- TutorId (FK -> Users.Id, NOT NULL)
- Stars (int, NOT NULL, 1-5)
- Comment (nvarchar(MAX), nullable)
- CreatedAt (DateTime, default: GetDate())
- Constraint: Unique(ProblemId, StudentId)
```

### **University Tables**

#### **UniversityClasses**
```sql
- Id (PK, int, Identity)
- UniversityId (FK -> Users.Id, NOT NULL) - User có role University
- ClassName (nvarchar(200), NOT NULL)
- Description (nvarchar(MAX), nullable)
- CreatedDate (DateTime, default: GetDate())
```

### **Entity Relationships**

```
Users (1) ----< (N) Problems [StudentId]
Users (1) ----< (N) Problems [AssignedTutorId]
Users (1) ----< (N) Solutions [TutorId]
Users (1) ----< (N) Payments [StudentId]
Users (1) ----< (N) ProblemGroups [CreatedByUserId]
Users (1) ----< (N) ProblemGroupMembers [UserId]
Users (1) ----< (N) Friendships [RequesterId]
Users (1) ----< (N) Friendships [AddresseeId]
Users (1) ----< (N) Messages [SenderId]
Users (1) ----< (N) Messages [ReceiverId]
Users (1) ----< (N) CommunityPosts [UserId]
Users (1) ----< (N) CommunityComments [UserId]
Users (1) ----< (N) Ratings [StudentId]
Users (1) ----< (N) Ratings [TutorId]
Users (1) ----< (N) UniversityClasses [UniversityId]

Problems (1) ----< (1) Solutions [ProblemId]
Problems (1) ----< (1) Payments [ProblemId]
Problems (1) ----< (1) ProblemGroups [ProblemId]
Problems (1) ----< (1) Ratings [ProblemId]

ProblemGroups (1) ----< (N) ProblemGroupMembers [GroupId]
ProblemGroups (1) ----< (N) ProblemGroupInvites [GroupId]
ProblemGroups (1) ----< (N) GroupPayments [GroupId]

CommunityPosts (1) ----< (N) CommunityComments [PostId]
CommunityPosts (1) ----< (N) CommunityPostLikes [PostId]
CommunityComments (1) ----< (N) CommunityCommentLikes [CommentId]
```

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

### 🎓 Học viên (Student)
| Username | Password | Ghi chú |
|----------|----------|---------|
| `student1` | `123456` | Tài khoản thường |
| `student2` | `123456` | Tài khoản Premium |

### 👨‍🏫 Gia sư (Tutor)
| Username | Password | Trạng thái |
|----------|----------|------------|
| `tutor1` | `123456` | ✅ Đã duyệt |
| `tutor2` | `123456` | ✅ Đã duyệt (Premium) |
| `tutor3` | `123456` | ⏳ Chờ duyệt |

### 🏫 Nhà trường (University)
| Username | Password | Ghi chú |
|----------|----------|---------|
| `university` | `123456` | Quản lý trường |
| `university2` | `123456` | Phụ trách |

### 👨‍💼 Mentor Manager
| Username | Password | Quyền hạn |
|----------|----------|-----------|
| `mentormanager1` | `123456` | Quản lý lớp A, B |

### 👨‍🏫 Mentor
| Username | Password | Lớp phụ trách |
|----------|----------|---------------|
| `mentor1` | `123456` | Lớp 10A, 11B |

### 🔐 Quản trị viên (Admin)
| Username | Password | Quyền hạn |
|----------|----------|-----------|
| `admin` | `admin123` | **Full access** |

> **Lưu ý**: Đây là tài khoản demo. Trong production, cần thay đổi mật khẩu mạnh hơn và xóa các tài khoản demo.

---

## 🚧 Roadmap & Tính năng tương lai

### 📋 Phase 1 - Core Improvements (Q1 2025)
- [ ] **Email Notifications**
  - Welcome email khi đăng ký
  - Thông báo có bài toán mới (Tutor)
  - Thông báo lời giải đã sẵn sàng (Student)
  - Thông báo thanh toán thành công
  - Reset password qua email

- [ ] **SMS Notifications**
  - OTP xác thực đăng ký
  - Thông báo khẩn cấp
  - Deadline reminder

- [ ] **Advanced Search & Filter**
  - Tìm kiếm gia sư theo kỹ năng, rating, giá
  - Lọc bài toán theo nhiều tiêu chí
  - Tìm kiếm full-text
  - Autocomplete suggestions

### 📋 Phase 2 - Enhanced Features (Q2 2025)
- [ ] **Pagination**
  - Server-side pagination cho tất cả danh sách
  - Lazy loading
  - Infinite scroll

- [ ] **Export Functionality**
  - Export PDF hóa đơn thanh toán
  - Export Excel báo cáo thống kê
  - Export lời giải sang PDF
  - Bulk export

- [ ] **Advanced Analytics**
  - Heatmap hoạt động người dùng
  - Conversion funnel
  - A/B testing dashboard
  - Retention metrics

### 📋 Phase 3 - Collaboration (Q3 2025)
- [ ] **Video Call Support**
  - Tích hợp WebRTC
  - Screen sharing
  - Virtual whiteboard
  - Recording sessions

- [ ] **Live Streaming**
  - Gia sư live giảng bài
  - Q&A realtime
  - Chat tương tác

- [ ] **Collaborative Whiteboard**
  - Vẽ hình học, công thức
  - Realtime collaboration
  - Save & export

### 📋 Phase 4 - Gamification (Q4 2025)
- [ ] **Achievement System**
  - Badges (Beginner, Expert, Master, Legend)
  - Milestones (10 bài, 50 bài, 100 bài)
  - Leaderboard (Weekly, Monthly, All-time)

- [ ] **Points & Rewards**
  - Điểm kinh nghiệm (XP)
  - Level system
  - Đổi điểm lấy voucher giảm giá
  - Daily login rewards

- [ ] **Challenges**
  - Weekly challenges
  - Speed solving contests
  - Team battles

### 📋 Phase 5 - Advanced Tech (2026)
- [ ] **Mobile App**
  - React Native / Flutter
  - Push notifications
  - Offline mode
  - Biometric authentication

- [ ] **Blockchain Integration**
  - Certificate verification
  - Smart contracts cho thanh toán
  - NFT certificates
  - Decentralized storage

- [ ] **AI Enhancements**
  - AI grading system
  - Plagiarism detection
  - Auto-suggest solutions
  - Personalized learning path
  - Sentiment analysis for feedback

- [ ] **Multi-language (i18n)**
  - Tiếng Anh
  - Tiếng Trung
  - Tiếng Nhật
  - Tiếng Hàn

### 📋 Phase 6 - Enterprise Features (Future)
- [ ] **White-label Solution**
  - Custom branding
  - Multi-tenant architecture
  - Isolated databases per school

- [ ] **Advanced Integrations**
  - Google Classroom
  - Microsoft Teams
  - Zoom
  - Moodle LMS

- [ ] **Compliance & Security**
  - GDPR compliance
  - SOC 2 Type II
  - ISO 27001
  - Two-factor authentication (2FA)
  - IP whitelisting

---

## 🐛 Báo lỗi & Đóng góp

Chúng tôi rất hoan nghênh mọi đóng góp từ cộng đồng! Nếu bạn phát hiện lỗi hoặc muốn đề xuất tính năng mới:

### 🔍 Báo lỗi (Bug Report)
1. Kiểm tra [Issues](https://github.com/Toan-Huynh2054/NghienCuuKhoaHoc-AppGiaSu/issues) hiện có
2. Tạo issue mới với template:
   ```markdown
   **Mô tả lỗi**: ...
   **Các bước tái hiện**: ...
   **Kết quả mong đợi**: ...
   **Kết quả thực tế**: ...
   **Screenshots**: (nếu có)
   **Môi trường**: OS, Browser, .NET version
   ```

### 💡 Đề xuất tính năng (Feature Request)
1. Tạo issue với label `enhancement`
2. Mô tả chi tiết tính năng
3. Giải thích lợi ích & use case

### 🛠️ Đóng góp code (Pull Request)
1. Fork repository này
2. Tạo branch mới từ `develop`:
   ```bash
   git checkout -b feature/TenTinhNang
   # hoặc
   git checkout -b bugfix/TenLoi
   ```
3. Commit changes theo [Conventional Commits](https://www.conventionalcommits.org/):
   ```bash
   git commit -m "feat: thêm chức năng XYZ"
   git commit -m "fix: sửa lỗi ABC"
   git commit -m "docs: cập nhật README"
   ```
4. Push to branch:
   ```bash
   git push origin feature/TenTinhNang
   ```
5. Mở Pull Request với:
   - Title rõ ràng
   - Mô tả chi tiết changes
   - Screenshots (nếu có)
   - Link đến issue liên quan

### 📝 Coding Standards
- **C#**: Tuân thủ [Microsoft C# Coding Conventions](https://docs.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/coding-conventions)
- **Naming**: PascalCase cho class/method, camelCase cho biến
- **Comments**: XML comments cho public methods
- **Async**: Sử dụng async/await cho I/O operations
- **Null handling**: Sử dụng nullable reference types
- **LINQ**: Ưu tiên LINQ over loops khi có thể

### ✅ Code Review Checklist
- [ ] Code builds without errors/warnings
- [ ] All tests pass
- [ ] No security vulnerabilities
- [ ] Performance impact considered
- [ ] Documentation updated
- [ ] Backward compatibility maintained

---

## 📄 License

Dự án này được cấp phép theo giấy phép **MIT License**.

```
MIT License

Copyright (c) 2024 Learn With Mentor

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

Xem file [LICENSE](LICENSE) để biết thêm chi tiết.

---

## 👨‍💻 Tác giả & Nhóm phát triển

### 👥 Core Team

**Phạm Minh Hiếu** - *Lead Developer & Founder*
- 🌐 GitHub: [@Toan-Huynh2054](https://github.com/Toan-Huynh2054)
- 📧 Email: hieu.pham@example.com
- 💼 LinkedIn: [linkedin.com/in/pham-minh-hieu](https://linkedin.com/in/pham-minh-hieu)

### 🤝 Contributors

Cảm ơn tất cả những người đã đóng góp cho dự án này!

<!-- ALL-CONTRIBUTORS-LIST:START -->
<!-- Danh sách contributors sẽ được tự động cập nhật -->
<!-- ALL-CONTRIBUTORS-LIST:END -->

Để trở thành contributor, hãy xem [Contributing Guidelines](#-báo-lỗi--đóng-góp).

---

## 🙏 Lời cảm ơn

Dự án này không thể hoàn thành nếu không có sự hỗ trợ từ các công nghệ và cộng đồng:

### 🛠️ Technologies
- [ASP.NET Core Team](https://github.com/dotnet/aspnetcore) - Framework xuất sắc
- [Entity Framework Core](https://github.com/dotnet/efcore) - ORM mạnh mẽ
- [SignalR](https://github.com/SignalR/SignalR) - Realtime communication
- [Bootstrap Team](https://getbootstrap.com/) - CSS framework tuyệt vời
- [Chart.js](https://www.chartjs.org/) - Beautiful charts
- [CKEditor](https://ckeditor.com/) - Rich text editor
- [SweetAlert2](https://sweetalert2.github.io/) - Alert popups
- [Font Awesome](https://fontawesome.com/) & [Bootstrap Icons](https://icons.getbootstrap.com/) - Icon libraries

### 🔌 Services
- [Google Gemini AI](https://ai.google.dev/) - AI assistant
- [SePay](https://sepay.vn/) - Payment gateway
- [Cloudinary](https://cloudinary.com/) - Image hosting (planned)
- [SendGrid](https://sendgrid.com/) - Email service (planned)

### 📚 Learning Resources
- [Microsoft Docs](https://docs.microsoft.com/)
- [Stack Overflow Community](https://stackoverflow.com/)
- [Dev.to](https://dev.to/)
- [YouTube Tutorials](https://youtube.com/)

### 🌟 Inspiration
- [Khan Academy](https://www.khanacademy.org/)
- [Coursera](https://www.coursera.org/)
- [Udemy](https://www.udemy.com/)
- [edX](https://www.edx.org/)

---

## 📞 Liên hệ & Hỗ trợ

### 💬 Cần hỗ trợ?

- 📧 **Email**: support@learnwithmentor.com
- 💬 **Discord**: [Join our community](https://discord.gg/learnwithmentor)
- 🐛 **Bug Reports**: [GitHub Issues](https://github.com/Toan-Huynh2054/NghienCuuKhoaHoc-AppGiaSu/issues)
- 📖 **Documentation**: [Wiki](https://github.com/Toan-Huynh2054/NghienCuuKhoaHoc-AppGiaSu/wiki)
- 💡 **Feature Requests**: [Discussions](https://github.com/Toan-Huynh2054/NghienCuuKhoaHoc-AppGiaSu/discussions)

### 🌐 Mạng xã hội

- 🌟 **GitHub**: [Star this repo](https://github.com/Toan-Huynh2054/NghienCuuKhoaHoc-AppGiaSu)
- 📱 **Facebook**: [LearnWithMentor](https://facebook.com/learnwithmentor)
- 🐦 **Twitter**: [@LearnWithMentor](https://twitter.com/learnwithmentor)
- 📺 **YouTube**: [LearnWithMentor Channel](https://youtube.com/@learnwithmentor)

### 📊 Project Stats

![GitHub stars](https://img.shields.io/github/stars/Toan-Huynh2054/NghienCuuKhoaHoc-AppGiaSu?style=social)
![GitHub forks](https://img.shields.io/github/forks/Toan-Huynh2054/NghienCuuKhoaHoc-AppGiaSu?style=social)
![GitHub watchers](https://img.shields.io/github/watchers/Toan-Huynh2054/NghienCuuKhoaHoc-AppGiaSu?style=social)
![GitHub issues](https://img.shields.io/github/issues/Toan-Huynh2054/NghienCuuKhoaHoc-AppGiaSu)
![GitHub pull requests](https://img.shields.io/github/issues-pr/Toan-Huynh2054/NghienCuuKhoaHoc-AppGiaSu)
![GitHub last commit](https://img.shields.io/github/last-commit/Toan-Huynh2054/NghienCuuKhoaHoc-AppGiaSu)

---

## 📸 Screenshots

### 🏠 Landing Page
<p align="center">
  <img src="screenshots/home.png" alt="Home Page" width="800">
</p>

### 🎓 Student Dashboard
<p align="center">
  <img src="screenshots/student-dashboard.png" alt="Student Dashboard" width="800">
</p>

### 📊 Statistics with Charts
<p align="center">
  <img src="screenshots/statistics.png" alt="Statistics" width="800">
</p>

### 👨‍🏫 Tutor Dashboard
<p align="center">
  <img src="screenshots/tutor-dashboard.png" alt="Tutor Dashboard" width="800">
</p>

### 💬 Realtime Chat
<p align="center">
  <img src="screenshots/chat.png" alt="Chat" width="800">
</p>

### 🌐 Community
<p align="center">
  <img src="screenshots/community.png" alt="Community" width="800">
</p>

> **Note**: Screenshots sẽ được cập nhật khi có UI mới.

---

## 📖 Documentation

### 📚 Tài liệu chi tiết

- [🚀 Quick Start Guide](docs/QUICK_START.md)
- [🏗️ Architecture Overview](docs/ARCHITECTURE.md)
- [🔌 API Documentation](docs/API.md)
- [🗄️ Database Schema](docs/DATABASE.md)
- [🎨 UI/UX Guidelines](docs/UI_UX.md)
- [🔐 Security Best Practices](docs/SECURITY.md)
- [🧪 Testing Guide](docs/TESTING.md)
- [🚀 Deployment Guide](docs/DEPLOYMENT.md)
- [❓ FAQ](docs/FAQ.md)

---

## ⭐ Star History

[![Star History Chart](https://api.star-history.com/svg?repos=Toan-Huynh2054/NghienCuuKhoaHoc-AppGiaSu&type=Date)](https://star-history.com/#Toan-Huynh2054/NghienCuuKhoaHoc-AppGiaSu&Date)

---

<p align="center">
  <b>Nếu bạn thấy dự án này hữu ích, hãy cho chúng tôi một ⭐ trên GitHub!</b>
</p>

<p align="center">
  Made with ❤️ by <a href="https://github.com/Toan-Huynh2054">Phạm Minh Hiếu</a> and <a href="https://github.com/Toan-Huynh2054/NghienCuuKhoaHoc-AppGiaSu/graphs/contributors">contributors</a>
</p>

<p align="center">
  <b>© 2024 Learn With Mentor. All rights reserved.</b>
</p>

---

<div align="center">

### 🌟 Support Us

If this project helps you, please consider:

[![Buy Me A Coffee](https://img.shields.io/badge/Buy%20Me%20A%20Coffee-Support-yellow?style=for-the-badge&logo=buy-me-a-coffee)](https://www.buymeacoffee.com/learnwithmentor)
[![PayPal](https://img.shields.io/badge/PayPal-Donate-blue?style=for-the-badge&logo=paypal)](https://paypal.me/learnwithmentor)
[![GitHub Sponsors](https://img.shields.io/badge/GitHub-Sponsor-pink?style=for-the-badge&logo=github-sponsors)](https://github.com/sponsors/Toan-Huynh2054)

</div>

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
