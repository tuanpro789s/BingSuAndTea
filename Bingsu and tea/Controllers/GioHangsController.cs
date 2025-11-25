using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using mrp.Models;  // Thay đổi namespace phù hợp dự án bạn

namespace mrp.Controllers
{
    public class GioHangController : Controller
    {
        private Project_CNPMEntities2 db = new Project_CNPMEntities2();

        // GET: GioHang/XemGioHang

        [HttpPost]
        public ActionResult ThemVaoGioHang(int maSP, int soLuong = 1)
        {
            if (Session["MaKHss"] == null)
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            int maTK = Convert.ToInt32(Session["MaKHss"]);

            var sp = db.SanPhams.Find(maSP);
            if (sp == null)
            {
                TempData["Message"] = "Sản phẩm không tồn tại.";
                return RedirectToAction("XemGioHang");
            }

            // Kiểm tra sản phẩm đã có trong giỏ chưa
            var item = db.GioHangs.FirstOrDefault(g => g.MaTK == maTK && g.MaSP == maSP);
            if (item == null)
            {
                // Thêm mới
                item = new GioHang
                {
                    MaTK = maTK,
                    MaSP = maSP,
                    SoLuong = soLuong,
                    DonGia = sp.DonGia,
                    Total = sp.DonGia * soLuong
                };
                db.GioHangs.Add(item);
            }
            else
            {
                // Cập nhật số lượng
                item.SoLuong += soLuong;
                item.Total = item.DonGia * item.SoLuong;
            }
            db.SaveChanges();

            TempData["Message"] = "Thêm sản phẩm vào giỏ hàng thành công!";
            return RedirectToAction("XemGioHang");
        }

        public ActionResult XemGioHang()
        {
            // Kiểm tra đăng nhập
            if (Session["MaKHss"] == null)
            {
                TempData["Message"] = "Bạn cần đăng nhập để xem giỏ hàng!";
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            int maTK = Convert.ToInt32(Session["MaKHss"]);

            // Lấy danh sách giỏ hàng theo tài khoản
            var gioHangItems = db.GioHangs
                                 .Where(g => g.MaTK == maTK)
                                 .Include(g => g.SanPham) // load luôn thông tin sản phẩm
                                 .ToList();

            // Tính tổng tiền
            decimal tongTienGioHang = gioHangItems.Sum(item => item.Total ?? 0);

            ViewBag.TongTienGioHang = tongTienGioHang;
            ViewBag.SoLuongSanPham = gioHangItems.Sum(item => item.SoLuong ?? 0);

            if (!gioHangItems.Any())
            {
                ViewBag.ThongBao = "Giỏ hàng của bạn đang trống.";
            }

            return View(gioHangItems);
        }

        // POST: GioHang/CapNhatSoLuong
        [HttpPost]
        public JsonResult CapNhatSoLuong(int maGH, int soLuongMoi)
        {
            try
            {
                var item = db.GioHangs.Find(maGH);
                if (item == null)
                {
                    return Json(new { success = false, message = "Sản phẩm không tồn tại trong giỏ hàng." });
                }

                if (soLuongMoi <= 0)
                {
                    return Json(new { success = false, message = "Số lượng phải lớn hơn 0." });
                }

                item.SoLuong = soLuongMoi;
                item.Total = item.DonGia * soLuongMoi;

                db.Entry(item).State = EntityState.Modified;
                db.SaveChanges();

                return Json(new { success = true, message = "Cập nhật số lượng thành công." });
            }
            catch (Exception ex)
            {
                // Ghi log hoặc xử lý lỗi
                return Json(new { success = false, message = "Lỗi khi cập nhật số lượng: " + ex.Message });
            }
        }

        // POST: GioHang/XoaSanPhamKhoiGio
        [HttpPost]
        public JsonResult XoaSanPhamKhoiGio(int maGH)
        {
            try
            {
                var item = db.GioHangs.Find(maGH);
                if (item == null)
                {
                    return Json(new { success = false, message = "Sản phẩm không tồn tại trong giỏ hàng." });
                }

                db.GioHangs.Remove(item);
                db.SaveChanges();

                return Json(new { success = true, message = "Xóa sản phẩm khỏi giỏ hàng thành công." });
            }
            catch (Exception ex)
            {
                // Ghi log hoặc xử lý lỗi
                return Json(new { success = false, message = "Lỗi khi xóa sản phẩm: " + ex.Message });
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
