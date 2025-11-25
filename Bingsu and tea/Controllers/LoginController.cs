using System.Data.Entity.Validation;
using System.Linq;
using System.Web.Mvc;
using mrp.Models;
// Thêm thư viện băm mật khẩu, ví dụ: using BCrypt.Net;

namespace mrp.Controllers
{
    public class LoginController : Controller
    {
            Project_CNPMEntities2 db = new Project_CNPMEntities2();

        public ActionResult DangKy()
        {
            return View(); // Cân nhắc truyền vào một DangKyViewModel mới: return View(new DangKyViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken] // Nên thêm ValidateAntiForgeryToken cho POST actions
        public ActionResult DangKy(TaiKhoan taiKhoan) // Tốt hơn: public ActionResult DangKy(DangKyViewModel viewModel)
        {
            // Nếu dùng ViewModel, bạn cần kiểm tra ModelState.IsValid trước
            // if (ModelState.IsValid) { ... }

            try
            {
                if (db.TaiKhoans.Any(x => x.Email == taiKhoan.Email)) // Hoặc viewModel.Email
                {
                    ViewBag.Notification = "Tài khoản Email đã tồn tại!";
                    return View(taiKhoan); // Hoặc return View(viewModel);
                }
                else
                {
                    // *** BĂM MẬT KHẨU TRƯỚC KHI LƯU ***
                    // Ví dụ với BCrypt.Net (cần cài đặt package: Install-Package BCrypt.Net-Next)
                    // string hashedPassword = BCrypt.Net.BCrypt.HashPassword(taiKhoan.MatKhau); // Hoặc viewModel.MatKhau
                    // taiKhoan.MatKhau = hashedPassword;

                    // Gán MaPQ mặc định cho người dùng mới, ví dụ: 4 là vai trò User
                    // Giá trị này nên được lấy từ một enum hoặc hằng số để dễ quản lý
                    const int DEFAULT_USER_ROLE_ID = 4; // Giả sử 4 là MaPQ cho "User"
                    taiKhoan.MaPQ = DEFAULT_USER_ROLE_ID;

                    db.TaiKhoans.Add(taiKhoan);
                    db.SaveChanges();

                    // Không lưu mật khẩu vào Session.
                    // Chỉ lưu các thông tin cần thiết và an toàn.
                    // Session["TenKHss"] = taiKhoan.HoTen;
                    // Session["MaKHss"] = taiKhoan.MaTK.ToString(); // ĐÚNG: Lưu MaTK
                    // Session["Tkss"] = taiKhoan.Email;
                    // Session["MaPQss"] = taiKhoan.MaPQ.ToString();

                    TempData["SuccessMessage"] = "Đăng ký thành công! Vui lòng đăng nhập.";
                    return RedirectToAction("DangNhap", "Login");
                }
            }
            catch (DbEntityValidationException ex)
            {
                foreach (var entityValidationErrors in ex.EntityValidationErrors)
                {
                    foreach (var validationError in entityValidationErrors.ValidationErrors)
                    {
                        ModelState.AddModelError(validationError.PropertyName, validationError.ErrorMessage);
                        // System.Diagnostics.Debug.WriteLine($"Property: {validationError.PropertyName} Error: {validationError.ErrorMessage}");
                    }
                }
                return View(taiKhoan); // Hoặc return View(viewModel);
            }
            // return View(taiKhoan); // Hoặc return View(viewModel);
        }

        public ActionResult DangXuat()
        {
            Session.Clear();
            Session.Abandon(); // Đảm bảo session bị hủy hoàn toàn
            Response.Cookies.Add(new System.Web.HttpCookie("ASP.NET_SessionId", "") { Expires = System.DateTime.Now.AddYears(-1) }); // Xóa cookie session
            return RedirectToAction("DangNhap", "Login", new { areas = "" });
        }

        [HttpGet]
        public ActionResult DangNhap()
        {
            return View(); // Cân nhắc: return View(new DangNhapViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DangNhap(TaiKhoan taiKhoanInput) // Tốt hơn: public ActionResult DangNhap(DangNhapViewModel viewModel)
        {
            // if (ModelState.IsValid) { ... } // Nếu dùng ViewModel

            var emailToLogin = taiKhoanInput.Email; // Hoặc viewModel.Email
            var passwordToLogin = taiKhoanInput.MatKhau; // Hoặc viewModel.MatKhau

            var userAccount = db.TaiKhoans.FirstOrDefault(x => x.Email.Equals(emailToLogin));

            if (userAccount != null)
            {
                // *** KIỂM TRA MẬT KHẨU ĐÃ BĂM ***
                // Ví dụ với BCrypt.Net
                // bool isPasswordCorrect = BCrypt.Net.BCrypt.Verify(passwordToLogin, userAccount.MatKhau);
                // if (isPasswordCorrect)

                // TẠM THỜI SỬ DỤNG SO SÁNH TRỰC TIẾP (KHÔNG AN TOÀN - CẦN THAY THẾ)
                if (userAccount.MatKhau.Equals(passwordToLogin)) // THAY THẾ BẰNG LOGIC BĂM MẬT KHẨU
                {
                    Session["MaKHss"] = userAccount.MaTK.ToString();
                    Session["Tkss"] = userAccount.Email;
                    Session["TenKHss"] = userAccount.HoTen;
                    Session["MaPQss"] = userAccount.MaPQ;
                    Session["AnhDaiDien"] = userAccount.Anh; // Thêm nếu bạn muốn hiển thị ảnh đại diện

                    // Logic chuyển hướng dựa trên MaPQ
                    if (userAccount.MaPQ == 1) // Admin
                    {
                        return RedirectToAction("Index", "SanPhams", new { area = "Admin" });
                    }
                    else if (userAccount.MaPQ == 2) // Manager
                    {
                        return RedirectToAction("Index", "Manager", new { area = "Manager" });
                    }
                    else if (userAccount.MaPQ == 3) // Deliverer
                    {
                        return RedirectToAction("Index", "Deliverer", new { area = "Deliverer" });
                    }
                    else // Người dùng thường (ví dụ MaPQ = 0)
                    {
                        return RedirectToAction("Index", "Home", new { area = "" }); // Hoặc trang chủ người dùng
                    }
                }
                else
                {
                    ViewBag.Notification = "Sai tài khoản hoặc mật khẩu!";
                }
            }
            else
            {
                ViewBag.Notification = "Sai tài khoản hoặc mật khẩu!";
            }
            return View(taiKhoanInput); // Hoặc return View(viewModel);
        }
    }
}