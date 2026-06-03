using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebKTra.Models;

namespace WebKTra.Controllers
{
    [Authorize(Roles = "STUDENT")]
    [Route("enroll")]
    public class EnrollController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public EnrollController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Đăng ký môn học
        [HttpPost]
        [Route("add")]
        public async Task<IActionResult> EnrollCourse(int courseId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            // Đảm bảo không đăng ký trùng 1 môn 2 lần
            bool isEnrolled = await _context.Enrollments.AnyAsync(e => e.CourseId == courseId && e.UserId == user.Id);

            if (!isEnrolled)
            {
                var enrollment = new Enrollment
                {
                    CourseId = courseId,
                    UserId = user.Id,
                    EnrollDate = DateTime.Now
                };
                _context.Enrollments.Add(enrollment);
                await _context.SaveChangesAsync();
            }

            // Đăng ký xong load lại trang chủ
            return RedirectToAction("Index", "Home");
        }

        // Hủy đăng ký môn học
        [HttpPost]
        [Route("remove")]
        public async Task<IActionResult> UnenrollCourse(int courseId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            // Tìm record đăng ký để xóa
            var enrollment = await _context.Enrollments.FirstOrDefaultAsync(e => e.CourseId == courseId && e.UserId == user.Id);

            if (enrollment != null)
            {
                _context.Enrollments.Remove(enrollment);
                await _context.SaveChangesAsync();
            }

            // Xóa xong load lại trang chủ
            return RedirectToAction("Index", "Home");
        }

        // Danh sách môn học đã đăng ký của sinh viên
        [HttpGet]
        [Route("my-courses")]
        public async Task<IActionResult> MyCourses()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            // Lấy danh sách đăng ký của sinh viên 
            var myCourses = await _context.Enrollments
                .Include(e => e.Course) // Lấy thông tin môn học
                .Where(e => e.UserId == user.Id)
                .ToListAsync();

            return View(myCourses);
        }
    }
}