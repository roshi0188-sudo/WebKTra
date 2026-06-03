using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebKTra.Models;
using WebKTra.Helpers;
using Microsoft.AspNetCore.Identity;

namespace WebKTra.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager; 
        public HomeController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(int? pageNumber, string? searchString)
        {
            // Lưu từ khóa tìm kiếm
            ViewData["CurrentFilter"] = searchString;

            int pageSize = 5;
            var courses = _context.Courses.AsQueryable();

            // Lọc theo tên nếu có từ khóa
            if (!string.IsNullOrEmpty(searchString))
            {
                courses = courses.Where(c => c.Name.Contains(searchString));
            }

            var paginatedCourses = await PaginatedList<Course>.CreateAsync(courses.OrderBy(c => c.Id).AsNoTracking(), pageNumber ?? 1, pageSize);

            List<int> enrolledCourseIds = new List<int>();
            if (User.Identity.IsAuthenticated && User.IsInRole("STUDENT"))
            {
                var userId = _userManager.GetUserId(User);
                enrolledCourseIds = await _context.Enrollments.Where(e => e.UserId == userId).Select(e => e.CourseId).ToListAsync();
            }
            ViewBag.EnrolledCourseIds = enrolledCourseIds;

            return View(paginatedCourses);
        }
    }
}