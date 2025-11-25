using System;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using mrp.Models;

namespace mrp.Areas.Admin.Controllers
{
    public class SanPhamsController : Controller
    {
        private Project_CNPMEntities2 db = new Project_CNPMEntities2();

        // GET: Admin/SanPhams_64130172


        public ActionResult Index()
        {
            var sanPhams = db.SanPhams.Include(s => s.LoaiSanPham);
            return View(sanPhams.ToList());
        }

        public ActionResult Search()
        {
            var sanPhams = db.SanPhams.Include(s => s.LoaiSanPham);
            return View(sanPhams.ToList());
        }

        [HttpGet]

        public ActionResult Search(string tenSP = "", string giaMin = "", string giaMax = "")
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

        public ActionResult SearchList(string tenSP, decimal? giaMin, decimal? giaMax)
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

        // GET: Admin/SanPhams_64130172/Details/5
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
            return View(sanPham);
        }

        // GET: Admin/SanPhams_64130172/Create
        public ActionResult Create()
        {
            ViewBag.MaHang = new SelectList(db.LoaiSanPhams, "MaLoai", "TenLoai");
            return View();
        }

        // POST: Admin/SanPhams_64130172/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "MaSP,TenSP,DonGia,SoLuong,Anh,MoTa,MaLoai")] SanPham sanPham)
        {
            //System.Web.HttpPostedFileBase Avatar;
            var imgNV = Request.Files["Avatar"];
            //Lấy thông tin từ input type=file có tên Avatar
            string postedFileName = System.IO.Path.GetFileName(imgNV.FileName);
            //Lưu hình đại diện về Server
            var path = Server.MapPath("~/Image/Products" + postedFileName);
            imgNV.SaveAs(path);

            if (ModelState.IsValid)
            {
                sanPham.Anh = postedFileName;
                db.SanPhams.Add(sanPham);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.MaHang = new SelectList(db.LoaiSanPhams, "MaLoai", "TenLoai", sanPham.MaLoai);
            return View(sanPham);
        }

        // GET: Admin/SanPhams_64130172/Edit/5
        public ActionResult Edit(int? id)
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

        // POST: Admin/SanPhams_64130172/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "MaSP,TenSP,DonGia,SoLuong,Anh,MoTa,MaHang")] SanPham sanPham)
        {
            //System.Web.HttpPostedFileBase Avatar;
            var imgNV = Request.Files["Avatar"];
            //Lấy thông tin từ input type=file có tên Avatar
            string postedFileName = System.IO.Path.GetFileName(imgNV.FileName);
            //Lưu hình đại diện về Server
            if (sanPham.Anh != postedFileName)
            {
                var path = Server.MapPath("~/Images/" + postedFileName);
                imgNV.SaveAs(path);
            }

            if (ModelState.IsValid)
            {
                sanPham.Anh = postedFileName;

                db.Entry(sanPham).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.MaHang = new SelectList(db.LoaiSanPhams, "MaLoai", "TenLoai", sanPham.MaLoai);
            return View(sanPham);
        }

        // GET: Admin/SanPhams_64130172/Delete/5
        public ActionResult Delete(int? id)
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
            return View(sanPham);
        }

        // POST: Admin/SanPhams_64130172/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            SanPham sanPham = db.SanPhams.Find(id);
            db.SanPhams.Remove(sanPham);
            db.SaveChanges();
            return RedirectToAction("Index");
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
