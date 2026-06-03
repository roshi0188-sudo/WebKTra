using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebKTra.ViewModels;

namespace WebKTra.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly SignInManager<IdentityUser> _signInManager; // Bổ sung SignInManager để xử lý đăng nhập

        // Cập nhật constructor để tiêm SignInManager
        public AccountController(
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager,
            SignInManager<IdentityUser> signInManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _signInManager = signInManager; // Gán giá trị
        }

        // CHỨC NĂNG ĐĂNG KÝ (REGISTER)

        // GET: Hiển thị form đăng ký
        public IActionResult Register()
        {
            return View();
        }

        // POST: Xử lý dữ liệu đăng ký
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                // 1. Tạo đối tượng người dùng mới
                var user = new IdentityUser
                {
                    UserName = model.Username,
                    Email = model.Email
                };

                // 2. Lưu vào bảng AspNetUsers (Identity tự mã hóa Password)
                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    // 3. Kiểm tra xem Role "STUDENT" đã tồn tại chưa, chưa thì tạo mới
                    if (!await _roleManager.RoleExistsAsync("STUDENT"))
                    {
                        await _roleManager.CreateAsync(new IdentityRole("STUDENT"));
                    }

                    // 4. Gán role mặc định cho user vừa đăng ký
                    await _userManager.AddToRoleAsync(user, "STUDENT");

                    // Đăng ký thành công, chuyển hướng về trang Đăng nhập
                    TempData["SuccessMessage"] = "Đăng ký tài khoản thành công! Vui lòng đăng nhập.";
                    return RedirectToAction("Login", "Account");
                }

                // Nếu có lỗi (ví dụ: trùng email, mật khẩu yếu), hiển thị lỗi ra View
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            // Nếu dữ liệu không hợp lệ, trả lại form
            return View(model);
        }
        //CHỨC NĂNG ĐĂNG NHẬP (LOGIN)
        // GET: Hiển thị form đăng nhập
        public IActionResult Login()
        {
            return View();
        }

        // POST: Xử lý dữ liệu đăng nhập
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Gọi SignInManager để kiểm tra Username và Password
                var result = await _signInManager.PasswordSignInAsync(model.Username, model.Password, isPersistent: false, lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    // Đăng nhập thành công -> chuyển về trang Home theo yêu cầu đề bài
                    return RedirectToAction("Index", "Home");
                }

                // Nếu sai mật khẩu hoặc tài khoản không tồn tại
                ModelState.AddModelError(string.Empty, "Tên đăng nhập hoặc mật khẩu không chính xác.");
            }

            // Trả về lại form nếu có lỗi
            return View(model);
        }

        // GET: Xử lý Đăng xuất
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}