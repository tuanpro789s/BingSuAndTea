using System.Collections.Generic;
using System;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using mrp.Models;

namespace mrp.Controllers
{
    public class SanPhamsController : Controller
    {
        private Project_CNPMEntities2 db = new Project_CNPMEntities2();

        // GET: SanPhams
        [HttpGet]
        public ActionResult Index(string tenSP = "", string giaMin = "", string giaMax = "", string maHang = "")
        {
            string min = giaMin, max = giaMax;
            ViewBag.tenSP = tenSP;
            if (giaMin == "")
            {
                ViewBag.giaMin = "";
                min = "0";
            }
            else
            {
                ViewBag.giaMin = giaMin;
                min = giaMin;
            }
            if (max == "")
            {
                max = Int32.MaxValue.ToString();
                ViewBag.giaMax = "";// Int32.MaxValue.ToString(); 
            }
            else
            {
                ViewBag.giaMin = giaMin;
                max = giaMax;
            }
            var sanPhams = db.SanPhams.SqlQuery("SanPham_TimKiem '" + tenSP + "','" + min + "','" + max + "'");
            // Kiểm tra kết quả
            if (!sanPhams.Any())
            {
                ViewBag.TB = "Không có thông tin tìm kiếm.";
            }

            return View(sanPhams.ToList());
        }

        public ActionResult SearchList(string tenSP, decimal? giaMin, decimal? giaMax, string tenHang)
        {
            // Lấy danh sách sản phẩm theo các điều kiện lọc
            var products = db.SanPhams.AsQueryable();

            if (!string.IsNullOrEmpty(tenSP))
                products = products.Where(p => p.TenSP.Contains(tenSP));

            if (giaMin.HasValue)
                products = products.Where(p => p.DonGia >= giaMin.Value);

            if (giaMax.HasValue)
                products = products.Where(p => p.DonGia <= giaMax.Value);

            // Trả về chỉ phần HTML của danh sách sản phẩm
            return PartialView("SearchList", products.ToList());
        }


        public ActionResult SearchProducts(string keyword)
        {
            var products = db.SanPhams
                             .Where(p => p.TenSP.Contains(keyword))
                             .Select(p => new {
                                 p.MaSP,
                                 p.TenSP,
                                 p.DonGia,
                                 p.Anh
                             })
                             .ToList();
            return Json(products, JsonRequestBehavior.AllowGet);
        }

        public JsonResult FilterProducts(string tenSP = "", string giaMin = "", string giaMax = "")
        {
            string min = string.IsNullOrEmpty(giaMin) ? "0" : giaMin;
            string max = string.IsNullOrEmpty(giaMax) ? Int32.MaxValue.ToString() : giaMax;

            var sanPhams = db.SanPhams.SqlQuery(
                "SanPham_TimKiem @tenSP, @min, @max",
                new SqlParameter("@tenSP", tenSP),
                new SqlParameter("@min", min),
                new SqlParameter("@max", max)
            ).ToList();

            return Json(sanPhams, JsonRequestBehavior.AllowGet);
        }


        // GET: SanPhams_64130172/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            SanPham sanPham = db.SanPhams.Find(id);
            if (sanPham == null)
            {
                return HttpNotFound();
            }
            ViewBag.MaHang = new SelectList(db.LoaiSanPhams, "MaLoai", "TenLoai", sanPham.MaLoai);
            return View(sanPham);
        }


        public ActionResult ThanhToan()
        {
            // Lấy giỏ hàng từ session
            var cart = Session["GioHang"] as List<SanPham>;

            // Xóa giỏ hàng khỏi session sau khi thanh toán
            Session["GioHang"] = null;

            // Trả về view thanh toán thành công
            return View();  // Hoặc chuyển đến trang khác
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
