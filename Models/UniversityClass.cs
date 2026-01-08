namespace Webgiasu.Models
{
    public enum ClassStatus
    {
        Active,      // Đang hoạt động
        Completed,   // Đã hoàn thành
        Cancelled    // Đã hủy
    }

    // Lớp học đại học
    public class UniversityClass
    {
        public int Id { get; set; }
        public string ClassName { get; set; } = string.Empty; // VD: Lập trình Web - K2021
        public string Faculty { get; set; } = string.Empty; // Khoa
        public string Major { get; set; } = string.Empty; // Ngành
        public string SubjectName { get; set; } = string.Empty; // Tên môn học
        public string? Description { get; set; }
        public int UniversityId { get; set; } // ID của nhà trường tạo lớp
        public User? University { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public ClassStatus Status { get; set; }
        public int MaxStudents { get; set; } = 50; // Số lượng học viên tối đa
        
        // Navigation properties
        public ICollection<ClassMember>? Members { get; set; }
        public ICollection<ClassAssignment>? Assignments { get; set; }
    }

    // Thành viên lớp học
    public class ClassMember
    {
        public int Id { get; set; }
        public int ClassId { get; set; }
        public UniversityClass? Class { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; }
        public ClassMemberRole Role { get; set; }
        public DateTime JoinedDate { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public enum ClassMemberRole
    {
        Teacher,        // Giáo viên
        Student,        // Học viên
        MentorManager,  // Quản lý Mentor
        Mentor          // Mentor (được MentorManager quản lý)
    }

    // Bài tập của lớp học
    public class ClassAssignment
    {
        public int Id { get; set; }
        public int ClassId { get; set; }
        public UniversityClass? Class { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public DateTime Deadline { get; set; }
        public string? AttachmentUrl { get; set; }
        public int Points { get; set; } = 10; // Điểm tối đa
        
        // Navigation
        public ICollection<AssignmentSubmission>? Submissions { get; set; }
    }

    // Bài nộp của học viên
    public class AssignmentSubmission
    {
        public int Id { get; set; }
        public int AssignmentId { get; set; }
        public ClassAssignment? Assignment { get; set; }
        public int StudentId { get; set; }
        public User? Student { get; set; }
        public string? Content { get; set; }
        public string? AttachmentUrl { get; set; }
        public DateTime SubmittedDate { get; set; }
        public int? Score { get; set; } // Điểm đạt được
        public string? Feedback { get; set; } // Nhận xét từ giáo viên
        public DateTime? GradedDate { get; set; }
    }
}
