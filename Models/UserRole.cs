namespace Webgiasu.Models
{
    public enum UserRole
    {
        Student,
        Tutor,
        Admin,
        University, // Nhà trường đại học
        MentorManager, // Quản lý Mentor - được Admin cấp, có thể tạo Mentor
        Mentor // Mentor - được Admin hoặc MentorManager cấp
    }
}
