using Microsoft.AspNetCore.Mvc;
using Webgiasu.Models;
using Webgiasu.Models.ViewModels;
using Webgiasu.Services;

namespace Webgiasu.Controllers
{
    public class MentorManagerController : Controller
    {
        private readonly IUserService _userService;
        private readonly AppDbContext _db;

        public MentorManagerController(IUserService userService, AppDbContext db)
        {
            _userService = userService;
            _db = db;
        }

        private int GetCurrentUserId()
        {
            return HttpContext.Session.GetInt32("UserId") ?? 0;
        }

        private bool IsMentorManager()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            return userRole == UserRole.MentorManager.ToString();
        }

        // Dashboard
        public IActionResult Dashboard()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == 0 || !IsMentorManager())
                    return RedirectToAction("Login", "Account");

                var user = _userService.GetUserById(userId);
                
                // Thống kê
                var totalMentors = _userService.GetUsersByRole(UserRole.Mentor).Count;
                var activeMentors = _db.Users.Count(u => u.Role == UserRole.Mentor && u.IsApproved);
                var totalClasses = _db.UniversityClasses.Count();
                var activeClasses = _db.UniversityClasses.Count(c => c.Status == ClassStatus.Active);

                ViewBag.TotalMentors = totalMentors;
                ViewBag.ActiveMentors = activeMentors;
                ViewBag.TotalClasses = totalClasses;
                ViewBag.ActiveClasses = activeClasses;

                return View(user);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error in MentorManager Dashboard: {ex.Message}");
                TempData["Error"] = "Đã xảy ra lỗi!";
                return RedirectToAction("Login", "Account");
            }
        }

        // Danh sách Mentor
        public IActionResult Mentors()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == 0 || !IsMentorManager())
                    return RedirectToAction("Login", "Account");

                var mentors = _userService.GetUsersByRole(UserRole.Mentor);
                return View(mentors);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error in Mentors: {ex.Message}");
                TempData["Error"] = "Đã xảy ra lỗi!";
                return RedirectToAction("Dashboard");
            }
        }

        // Tạo tài khoản Mentor
        [HttpGet]
        public IActionResult CreateMentor()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == 0 || !IsMentorManager())
                    return RedirectToAction("Login", "Account");

                return View(new CreateUserViewModel());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error in CreateMentor GET: {ex.Message}");
                TempData["Error"] = "Đã xảy ra lỗi!";
                return RedirectToAction("Mentors");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateMentor(CreateUserViewModel model)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == 0 || !IsMentorManager())
                    return RedirectToAction("Login", "Account");

                if (!ModelState.IsValid)
                    return View(model);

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
                    IsApproved = true, // Mentor được tạo bởi MentorManager tự động được duyệt
                    RegisteredDate = DateTime.Now,
                    EducationLevel = model.EducationLevel,
                    Grade = model.Grade,
                    Faculty = model.Faculty,
                    Major = model.Major
                };

                if (_userService.CreateUser(mentor))
                {
                    TempData["Success"] = $"Tạo tài khoản Mentor '{mentor.Username}' thành công!";
                    return RedirectToAction("Mentors");
                }
                else
                {
                    TempData["Error"] = "Không thể tạo tài khoản!";
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error in CreateMentor POST: {ex.Message}");
                TempData["Error"] = "Đã xảy ra lỗi!";
                return View(model);
            }
        }

        // Xóa Mentor
        [HttpPost]
        public IActionResult DeleteMentor(int id)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == 0 || !IsMentorManager())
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
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error in DeleteMentor: {ex.Message}");
                return Json(new { success = false, message = "Đã xảy ra lỗi!" });
            }
        }

        // Reset mật khẩu Mentor
        [HttpPost]
        public IActionResult ResetMentorPassword(int id, string newPassword)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == 0 || !IsMentorManager())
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
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error in ResetMentorPassword: {ex.Message}");
                return Json(new { success = false, message = "Đã xảy ra lỗi!" });
            }
        }

        // Tham gia lớp học (giống University)
        public IActionResult Classes()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == 0 || !IsMentorManager())
                    return RedirectToAction("Login", "Account");

                // Lấy các lớp mà MentorManager đang tham gia
                var myClasses = _db.ClassMembers
                    .Where(cm => cm.UserId == userId)
                    .Select(cm => cm.Class)
                    .ToList();

                return View(myClasses);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error in Classes: {ex.Message}");
                TempData["Error"] = "Đã xảy ra lỗi!";
                return RedirectToAction("Dashboard");
            }
        }

        // Profile
        public IActionResult Profile()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == 0 || !IsMentorManager())
                    return RedirectToAction("Login", "Account");

                var user = _userService.GetUserById(userId);
                return View(user);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error in Profile: {ex.Message}");
                TempData["Error"] = "Đã xảy ra lỗi!";
                return RedirectToAction("Dashboard");
            }
        }

        // Update Profile
        [HttpPost]
        public IActionResult UpdateProfile(string fullName, string email, string phoneNumber)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == 0 || !IsMentorManager())
                    return RedirectToAction("Login", "Account");

                var user = _userService.GetUserById(userId);
                if (user != null)
                {
                    user.FullName = fullName;
                    user.Email = email;
                    user.PhoneNumber = phoneNumber;

                    if (_userService.UpdateUser(user))
                    {
                        HttpContext.Session.SetString("UserName", user.FullName);
                        TempData["Success"] = "Cập nhật hồ sơ thành công!";
                    }
                    else
                    {
                        TempData["Error"] = "Không thể cập nhật hồ sơ!";
                    }
                }

                return RedirectToAction("Profile");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error in UpdateProfile: {ex.Message}");
                TempData["Error"] = "Đã xảy ra lỗi!";
                return RedirectToAction("Profile");
            }
        }

        // Change Password
        [HttpPost]
        public IActionResult ChangePassword(string currentPassword, string newPassword)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == 0 || !IsMentorManager())
                    return RedirectToAction("Login", "Account");

                var user = _userService.GetUserById(userId);
                if (user != null)
                {
                    if (user.Password == currentPassword)
                    {
                        user.Password = newPassword;
                        if (_userService.UpdateUser(user))
                        {
                            TempData["Success"] = "Đổi mật khẩu thành công!";
                        }
                        else
                        {
                            TempData["Error"] = "Không thể đổi mật khẩu!";
                        }
                    }
                    else
                    {
                        TempData["Error"] = "Mật khẩu hiện tại không đúng!";
                    }
                }

                return RedirectToAction("Profile");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error in ChangePassword: {ex.Message}");
                TempData["Error"] = "Đã xảy ra lỗi!";
                return RedirectToAction("Profile");
            }
        }
    }
}
