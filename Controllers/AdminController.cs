using Microsoft.AspNetCore.Mvc;
using Webgiasu.Models;
using Webgiasu.Models.ViewModels;
using Webgiasu.Services;

namespace Webgiasu.Controllers
{
    public class AdminController : Controller
    {
        private readonly IUserService _userService;
        private readonly IProblemService _problemService;
        private readonly IPaymentService _paymentService;
        private readonly ISolutionService _solutionService;

        public AdminController(IUserService userService, IProblemService problemService, 
            IPaymentService paymentService, ISolutionService solutionService)
        {
            _userService = userService;
            _problemService = problemService;
            _paymentService = paymentService;
            _solutionService = solutionService;
        }

        private int GetCurrentUserId()
        {
            return HttpContext.Session.GetInt32("UserId") ?? 0;
        }

        public IActionResult Dashboard()
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Account");

            ViewBag.PendingTutorApprovals = _userService.GetPendingTutors().Count;

            var model = new AdminDashboardViewModel
            {
                TotalStudents = _userService.GetUsersByRole(UserRole.Student).Count,
                TotalTutors = _userService.GetUsersByRole(UserRole.Tutor).Count(u => u.IsApproved),
                TotalProblems = _problemService.GetAllProblems().Count,
                TotalRevenue = _paymentService.GetTotalRevenue(),
                PendingTutorApprovals = _userService.GetPendingTutors().Count,
                ActiveProblems = _problemService.GetAllProblems().Count(p => p.Status == ProblemStatus.InProgress || p.Status == ProblemStatus.WaitingForTutor)
            };

            return View(model);
        }

        public IActionResult ManageTutors()
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Account");

            ViewBag.PendingTutorApprovals = _userService.GetPendingTutors().Count;

            var tutors = _userService.GetUsersByRole(UserRole.Tutor);
            return View(tutors);
        }

        public IActionResult PendingTutors()
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Account");

            var pendingTutors = _userService.GetPendingTutors();
            ViewBag.PendingTutorApprovals = pendingTutors.Count;
            return View(pendingTutors);
        }

        [HttpPost]
        public IActionResult ApproveTutor(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Account");

            if (_userService.ApproveTutor(id))
            {
                TempData["Success"] = "Đã duyệt gia sư thành công!";
            }
            else
            {
                TempData["Error"] = "Không thể duyệt gia sư!";
            }
            return RedirectToAction("PendingTutors");
        }

        public IActionResult ManageProblems()
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Account");

            ViewBag.PendingTutorApprovals = _userService.GetPendingTutors().Count;

            var problems = _problemService.GetAllProblems();
            return View(problems);
        }

        public IActionResult ProblemDetails(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Account");

            ViewBag.PendingTutorApprovals = _userService.GetPendingTutors().Count;

            var problem = _problemService.GetProblemById(id);
            if (problem == null)
            {
                return NotFound();
            }

            var model = new ProblemDetailsViewModel
            {
                Problem = problem,
                Student = _userService.GetUserById(problem.StudentId),
                AssignedTutor = problem.AssignedTutorId.HasValue ? _userService.GetUserById(problem.AssignedTutorId.Value) : null,
                Solution = _solutionService.GetSolutionByProblemId(problem.Id)
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult DeleteProblem(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Account");

            if (_problemService.DeleteProblem(id))
            {
                TempData["Success"] = "Xóa bài toán thành công!";
            }
            else
            {
                TempData["Error"] = "Không thể xóa bài toán!";
            }
            return RedirectToAction("ManageProblems");
        }

        public IActionResult ManagePayments()
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Account");

            ViewBag.PendingTutorApprovals = _userService.GetPendingTutors().Count;

            var payments = _paymentService.GetAllPayments();
            return View(payments);
        }

        public IActionResult Statistics()
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Account");

            ViewBag.PendingTutorApprovals = _userService.GetPendingTutors().Count;

            var model = new AdminStatisticsViewModel();

            // Problems by type
            var allProblems = _problemService.GetAllProblems();
            foreach (ProblemType type in Enum.GetValues(typeof(ProblemType)))
            {
                model.ProblemsByType[type] = allProblems.Count(p => p.Type == type);
            }

            // Revenue by month (last 6 months)
            var allPayments = _paymentService.GetAllPayments().Where(p => p.Status == PaymentStatus.Completed);
            for (int i = 5; i >= 0; i--)
            {
                var month = DateTime.Now.AddMonths(-i);
                var monthKey = month.ToString("MM/yyyy");
                var revenue = allPayments.Where(p => p.CompletedDate.HasValue && 
                    p.CompletedDate.Value.Month == month.Month && 
                    p.CompletedDate.Value.Year == month.Year).Sum(p => p.Amount);
                model.RevenueByMonth[monthKey] = revenue;
            }

            // Top tutors
            var tutors = _userService.GetUsersByRole(UserRole.Tutor).Where(t => t.IsApproved).ToList();
            var tutorStats = new Dictionary<int, int>();
            foreach (var tutor in tutors)
            {
                var solutionCount = _solutionService.GetSolutionsByTutorId(tutor.Id).Count;
                tutorStats[tutor.Id] = solutionCount;
            }
            model.TopTutors = tutors.OrderByDescending(t => tutorStats.ContainsKey(t.Id) ? tutorStats[t.Id] : 0).Take(5).ToList();

            return View(model);
        }

        public IActionResult ManageUsers()
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Account");

            ViewBag.PendingTutorApprovals = _userService.GetPendingTutors().Count;

            var users = _userService.GetAllUsers();
            return View(users);
        }

        public IActionResult Reports()
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Account");

            ViewBag.PendingTutorApprovals = _userService.GetPendingTutors().Count;

            // TODO: Implement report model and logic
            return View();
        }

        public IActionResult Settings()
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Account");

            ViewBag.PendingTutorApprovals = _userService.GetPendingTutors().Count;

            // TODO: Implement settings model and logic
            return View();
        }

        public IActionResult Logs()
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Account");

            ViewBag.PendingTutorApprovals = _userService.GetPendingTutors().Count;

            // TODO: Implement logs model and logic
            return View();
        }

        // ==================== MENTOR MANAGER MANAGEMENT ====================
        
        // Danh sách MentorManager
        public IActionResult ManageMentorManagers()
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Account");

            ViewBag.PendingTutorApprovals = _userService.GetPendingTutors().Count;
            ViewBag.TotalMentors = _userService.GetUsersByRole(UserRole.Mentor).Count;

            var mentorManagers = _userService.GetUsersByRole(UserRole.MentorManager);
            return View(mentorManagers);
        }

        // Tạo MentorManager - GET
        [HttpGet]
        public IActionResult CreateMentorManager()
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Account");

            ViewBag.PendingTutorApprovals = _userService.GetPendingTutors().Count;

            return View(new CreateUserViewModel());
        }

        // Tạo MentorManager - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateMentorManager(CreateUserViewModel model)
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Account");

            ViewBag.PendingTutorApprovals = _userService.GetPendingTutors().Count;

            if (!ModelState.IsValid)
                return View(model);

            if (model.Password != model.ConfirmPassword)
            {
                ModelState.AddModelError("ConfirmPassword", "Mật khẩu xác nhận không khớp!");
                return View(model);
            }

            // Kiểm tra username đã tồn tại
            if (_userService.GetUserByUsername(model.Username) != null)
            {
                ModelState.AddModelError("Username", "Tên đăng nhập đã tồn tại!");
                return View(model);
            }

            var mentorManager = new User
            {
                Username = model.Username,
                Password = model.Password,
                FullName = model.FullName,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                Role = UserRole.MentorManager,
                IsApproved = true,
                RegisteredDate = DateTime.Now,
                EducationLevel = model.EducationLevel,
                Grade = model.Grade,
                Faculty = model.Faculty,
                Major = model.Major
            };

            if (_userService.CreateUser(mentorManager))
            {
                TempData["Success"] = $"Tạo tài khoản Quản lý Mentor '{mentorManager.Username}' thành công!";
                return RedirectToAction("ManageMentorManagers");
            }
            else
            {
                TempData["Error"] = "Không thể tạo tài khoản!";
                return View(model);
            }
        }

        // Xóa MentorManager
        [HttpPost]
        public IActionResult DeleteMentorManager(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == 0)
                return Json(new { success = false, message = "Không có quyền!" });

            var mentorManager = _userService.GetUserById(id);
            if (mentorManager == null || mentorManager.Role != UserRole.MentorManager)
                return Json(new { success = false, message = "Không tìm thấy Quản lý Mentor!" });

            if (_userService.DeleteUser(id))
            {
                return Json(new { success = true, message = "Xóa Quản lý Mentor thành công!" });
            }
            else
            {
                return Json(new { success = false, message = "Không thể xóa Quản lý Mentor!" });
            }
        }

        // Reset mật khẩu MentorManager
        [HttpPost]
        public IActionResult ResetMentorManagerPassword(int id, string newPassword)
        {
            var userId = GetCurrentUserId();
            if (userId == 0)
                return Json(new { success = false, message = "Không có quyền!" });

            var mentorManager = _userService.GetUserById(id);
            if (mentorManager == null || mentorManager.Role != UserRole.MentorManager)
                return Json(new { success = false, message = "Không tìm thấy Quản lý Mentor!" });

            mentorManager.Password = newPassword;
            if (_userService.UpdateUser(mentorManager))
            {
                return Json(new { success = true, message = "Reset mật khẩu thành công!" });
            }
            else
            {
                return Json(new { success = false, message = "Không thể reset mật khẩu!" });
            }
        }

        // ==================== MENTOR MANAGEMENT ====================
        
        // Danh sách Mentor
        public IActionResult ManageMentors()
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Account");

            ViewBag.PendingTutorApprovals = _userService.GetPendingTutors().Count;

            var mentors = _userService.GetUsersByRole(UserRole.Mentor);
            return View(mentors);
        }

        // Tạo Mentor - GET
        [HttpGet]
        public IActionResult CreateMentor()
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Account");

            ViewBag.PendingTutorApprovals = _userService.GetPendingTutors().Count;

            return View(new CreateUserViewModel());
        }

        // Tạo Mentor - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateMentor(CreateUserViewModel model)
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Account");

            ViewBag.PendingTutorApprovals = _userService.GetPendingTutors().Count;

            if (!ModelState.IsValid)
                return View(model);

            if (model.Password != model.ConfirmPassword)
            {
                ModelState.AddModelError("ConfirmPassword", "Mật khẩu xác nhận không khớp!");
                return View(model);
            }

            // Kiểm tra username đã tồn tại
            if (_userService.GetUserByUsername(model.Username) != null)
            {
                ModelState.AddModelError("Username", "Tên đăng nhập đã tồn tại!");
                return View(model);
            }

            var mentor = new User
            {
                Username = model.Username,
                Password = model.Password,
                FullName = model.FullName,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                Role = UserRole.Mentor,
                IsApproved = true,
                RegisteredDate = DateTime.Now,
                EducationLevel = model.EducationLevel,
                Grade = model.Grade,
                Faculty = model.Faculty,
                Major = model.Major
            };

            if (_userService.CreateUser(mentor))
            {
                TempData["Success"] = $"Tạo tài khoản Mentor '{mentor.Username}' thành công!";
                return RedirectToAction("ManageMentors");
            }
            else
            {
                TempData["Error"] = "Không thể tạo tài khoản!";
                return View(model);
            }
        }

        // Xóa Mentor
        [HttpPost]
        public IActionResult DeleteMentor(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == 0)
                return Json(new { success = false, message = "Không có quyền!" });

            var mentor = _userService.GetUserById(id);
            if (mentor == null || mentor.Role != UserRole.Mentor)
                return Json(new { success = false, message = "Không tìm thấy Mentor!" });

            if (_userService.DeleteUser(id))
            {
                return Json(new { success = true, message = "Xóa Mentor thành công!" });
            }
            else
            {
                return Json(new { success = false, message = "Không thể xóa Mentor!" });
            }
        }

        // Reset mật khẩu Mentor
        [HttpPost]
        public IActionResult ResetMentorPassword(int id, string newPassword)
        {
            var userId = GetCurrentUserId();
            if (userId == 0)
                return Json(new { success = false, message = "Không có quyền!" });

            var mentor = _userService.GetUserById(id);
            if (mentor == null || mentor.Role != UserRole.Mentor)
                return Json(new { success = false, message = "Không tìm thấy Mentor!" });

            mentor.Password = newPassword;
            if (_userService.UpdateUser(mentor))
            {
                return Json(new { success = true, message = "Reset mật khẩu thành công!" });
            }
            else
            {
                return Json(new { success = false, message = "Không thể reset mật khẩu!" });
            }
        }
    }
}
