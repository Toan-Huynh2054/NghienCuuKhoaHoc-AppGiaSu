using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Webgiasu.Models;

namespace Webgiasu.Controllers
{
    public class UniversityController : Controller
    {
        private readonly AppDbContext _db;

        public UniversityController(AppDbContext db)
        {
            _db = db;
        }

        // Dashboard
        public IActionResult Dashboard()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var user = _db.Users.Find(userId);
            if (user == null || user.Role != UserRole.University)
                return RedirectToAction("Login", "Account");

            // Thống kê
            var totalClasses = _db.UniversityClasses.Count(c => c.UniversityId == userId);
            var activeClasses = _db.UniversityClasses.Count(c => c.UniversityId == userId && c.Status == ClassStatus.Active);
            var totalStudents = _db.ClassMembers
                .Where(cm => cm.Class!.UniversityId == userId && cm.Role == ClassMemberRole.Student)
                .Select(cm => cm.UserId)
                .Distinct()
                .Count();
            var totalTeachers = _db.ClassMembers
                .Where(cm => cm.Class!.UniversityId == userId && cm.Role == ClassMemberRole.Teacher)
                .Select(cm => cm.UserId)
                .Distinct()
                .Count();

            ViewBag.TotalClasses = totalClasses;
            ViewBag.ActiveClasses = activeClasses;
            ViewBag.TotalStudents = totalStudents;
            ViewBag.TotalTeachers = totalTeachers;

            // Lớp học gần đây
            var recentClasses = _db.UniversityClasses
                .Where(c => c.UniversityId == userId)
                .OrderByDescending(c => c.CreatedDate)
                .Take(5)
                .ToList();

            return View(recentClasses);
        }

        // Danh sách lớp học
        public IActionResult MyClasses()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var classes = _db.UniversityClasses
                .Include(c => c.Members)
                .Where(c => c.UniversityId == userId)
                .OrderByDescending(c => c.CreatedDate)
                .ToList();

            return View(classes);
        }

        // Tạo lớp học mới
        [HttpGet]
        public IActionResult CreateClass()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            return View();
        }

        [HttpPost]
        public IActionResult CreateClass(UniversityClass model)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.UniversityId = userId.Value;
            model.CreatedDate = DateTime.Now;
            model.Status = ClassStatus.Active;

            _db.UniversityClasses.Add(model);
            _db.SaveChanges();

            TempData["Success"] = "Tạo lớp học thành công!";
            return RedirectToAction("MyClasses");
        }

        // Chi tiết lớp học
        public IActionResult ClassDetails(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var classInfo = _db.UniversityClasses
                .Include(c => c.Members)
                    .ThenInclude(m => m.User)
                .Include(c => c.Assignments)
                .FirstOrDefault(c => c.Id == id && c.UniversityId == userId);

            if (classInfo == null)
            {
                TempData["Error"] = "Không tìm thấy lớp học!";
                return RedirectToAction("MyClasses");
            }

            return View(classInfo);
        }

        // Thêm thành viên vào lớp
        [HttpPost]
        public IActionResult AddMember(int classId, string username, ClassMemberRole role)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return Json(new { success = false, message = "Chưa đăng nhập" });

            var classInfo = _db.UniversityClasses.FirstOrDefault(c => c.Id == classId && c.UniversityId == userId);
            if (classInfo == null)
                return Json(new { success = false, message = "Không tìm thấy lớp học" });

            var user = _db.Users.FirstOrDefault(u => u.Username == username);
            if (user == null)
                return Json(new { success = false, message = "Không tìm thấy người dùng" });

            // Kiểm tra role phù hợp
            if (role == ClassMemberRole.Student && user.Role != UserRole.Student)
                return Json(new { success = false, message = "Người dùng không phải học viên" });

            if (role == ClassMemberRole.Teacher && user.Role != UserRole.Tutor)
                return Json(new { success = false, message = "Người dùng không phải giáo viên" });

            // Kiểm tra đã là thành viên chưa
            var existing = _db.ClassMembers.FirstOrDefault(cm => cm.ClassId == classId && cm.UserId == user.Id);
            if (existing != null)
                return Json(new { success = false, message = "Người dùng đã là thành viên" });

            var member = new ClassMember
            {
                ClassId = classId,
                UserId = user.Id,
                Role = role,
                JoinedDate = DateTime.Now,
                IsActive = true
            };

            _db.ClassMembers.Add(member);
            _db.SaveChanges();

            return Json(new { success = true, message = "Thêm thành viên thành công" });
        }

        // Xóa thành viên
        [HttpPost]
        public IActionResult RemoveMember(int memberId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return Json(new { success = false, message = "Chưa đăng nhập" });

            var member = _db.ClassMembers
                .Include(m => m.Class)
                .FirstOrDefault(m => m.Id == memberId);

            if (member == null || member.Class?.UniversityId != userId)
                return Json(new { success = false, message = "Không tìm thấy thành viên" });

            _db.ClassMembers.Remove(member);
            _db.SaveChanges();

            return Json(new { success = true, message = "Xóa thành viên thành công" });
        }

        // Quản lý học viên
        public IActionResult Students()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var students = _db.ClassMembers
                .Include(cm => cm.User)
                .Include(cm => cm.Class)
                .Where(cm => cm.Class!.UniversityId == userId && cm.Role == ClassMemberRole.Student)
                .Select(cm => new
                {
                    Student = cm.User,
                    Classes = _db.ClassMembers
                        .Include(m => m.Class)
                        .Where(m => m.UserId == cm.UserId && m.Class!.UniversityId == userId && m.Role == ClassMemberRole.Student)
                        .Select(m => m.Class)
                        .ToList()
                })
                .GroupBy(x => x.Student!.Id)
                .Select(g => g.First())
                .ToList();

            return View(students);
        }

        // Quản lý giáo viên
        public IActionResult Teachers()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var teachers = _db.ClassMembers
                .Include(cm => cm.User)
                .Include(cm => cm.Class)
                .Where(cm => cm.Class!.UniversityId == userId && cm.Role == ClassMemberRole.Teacher)
                .Select(cm => new
                {
                    Teacher = cm.User,
                    Classes = _db.ClassMembers
                        .Include(m => m.Class)
                        .Where(m => m.UserId == cm.UserId && m.Class!.UniversityId == userId && m.Role == ClassMemberRole.Teacher)
                        .Select(m => m.Class)
                        .ToList()
                })
                .GroupBy(x => x.Teacher!.Id)
                .Select(g => g.First())
                .ToList();

            return View(teachers);
        }

        // Thống kê
        public IActionResult Statistics()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            // Thống kê tổng quan
            var totalClasses = _db.UniversityClasses.Count(c => c.UniversityId == userId);
            var activeClasses = _db.UniversityClasses.Count(c => c.UniversityId == userId && c.Status == ClassStatus.Active);
            var completedClasses = _db.UniversityClasses.Count(c => c.UniversityId == userId && c.Status == ClassStatus.Completed);
            
            var totalStudents = _db.ClassMembers
                .Where(cm => cm.Class!.UniversityId == userId && cm.Role == ClassMemberRole.Student)
                .Select(cm => cm.UserId)
                .Distinct()
                .Count();
                
            var totalTeachers = _db.ClassMembers
                .Where(cm => cm.Class!.UniversityId == userId && cm.Role == ClassMemberRole.Teacher)
                .Select(cm => cm.UserId)
                .Distinct()
                .Count();

            // Thống kê theo tháng (6 tháng gần nhất)
            var sixMonthsAgo = DateTime.Now.AddMonths(-6);
            var monthlyStats = _db.UniversityClasses
                .Where(c => c.UniversityId == userId && c.CreatedDate >= sixMonthsAgo)
                .GroupBy(c => new { c.CreatedDate.Year, c.CreatedDate.Month })
                .Select(g => new
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    Count = g.Count()
                })
                .OrderBy(x => x.Year)
                .ThenBy(x => x.Month)
                .ToList();

            // Thống kê theo khoa
            var facultyStats = _db.UniversityClasses
                .Where(c => c.UniversityId == userId)
                .GroupBy(c => c.Faculty)
                .Select(g => new
                {
                    Faculty = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Count)
                .ToList();

            // Top 5 lớp có nhiều học viên nhất
            var topClasses = _db.UniversityClasses
                .Include(c => c.Members)
                .Where(c => c.UniversityId == userId)
                .OrderByDescending(c => c.Members.Count(m => m.Role == ClassMemberRole.Student))
                .Take(5)
                .Select(c => new
                {
                    ClassName = c.ClassName,
                    StudentCount = c.Members.Count(m => m.Role == ClassMemberRole.Student)
                })
                .ToList();

            ViewBag.TotalClasses = totalClasses;
            ViewBag.ActiveClasses = activeClasses;
            ViewBag.CompletedClasses = completedClasses;
            ViewBag.TotalStudents = totalStudents;
            ViewBag.TotalTeachers = totalTeachers;
            ViewBag.MonthlyStats = monthlyStats;
            ViewBag.FacultyStats = facultyStats;
            ViewBag.TopClasses = topClasses;

            return View();
        }
    }
}
