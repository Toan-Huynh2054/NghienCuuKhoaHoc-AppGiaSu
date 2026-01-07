using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Webgiasu.Models;
using Webgiasu.Services;

namespace Webgiasu.Controllers
{
    public class MentorController : Controller
    {
        private readonly IUserService _userService;
        private readonly AppDbContext _db;

        public MentorController(IUserService userService, AppDbContext db)
        {
            _userService = userService;
            _db = db;
        }

        private int GetCurrentUserId()
        {
            return HttpContext.Session.GetInt32("UserId") ?? 0;
        }

        private bool IsMentor()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            return userRole == UserRole.Mentor.ToString();
        }

        // Dashboard
        public IActionResult Dashboard()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == 0 || !IsMentor())
                    return RedirectToAction("Login", "Account");

                var user = _userService.GetUserById(userId);
                
                // Thống kê các lớp học đang tham gia
                var myClasses = _db.ClassMembers
                    .Include(cm => cm.Class)
                    .Where(cm => cm.UserId == userId)
                    .Select(cm => cm.Class)
                    .ToList();

                ViewBag.TotalClasses = myClasses.Count;
                ViewBag.ActiveClasses = myClasses.Count(c => c.Status == ClassStatus.Active);

                return View(user);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error in Mentor Dashboard: {ex.Message}");
                TempData["Error"] = "Đã xảy ra lỗi!";
                return RedirectToAction("Login", "Account");
            }
        }

        // Danh sách lớp học đang tham gia
        public IActionResult Classes()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == 0 || !IsMentor())
                    return RedirectToAction("Login", "Account");

                var myClasses = _db.ClassMembers
                    .Include(cm => cm.Class)
                        .ThenInclude(c => c.Members)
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
                if (userId == 0 || !IsMentor())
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
                if (userId == 0 || !IsMentor())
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
                if (userId == 0 || !IsMentor())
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
