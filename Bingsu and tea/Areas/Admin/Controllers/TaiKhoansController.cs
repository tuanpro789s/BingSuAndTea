using System.Linq;
using System.Web.Mvc;
using mrp.Models; // Your models namespace
using System.Collections.Generic;
using System.Data.Entity; // If using Entity Framework

namespace mrp.Areas.Admin.Controllers
{
    public class TaiKhoansController : Controller
    {
        private Project_CNPMEntities2 db = new Project_CNPMEntities2(); // Replace YourDbContext

        // GET: Admin/TaiKhoans/Search
        // Handles initial load and non-AJAX search
        public ActionResult Search(string hoTen, string email, int? pq) // pq might be int if it's a role ID
        {
            IQueryable<TaiKhoan> taiKhoans = db.TaiKhoans.Include(t => t.PhanQuyen); // Eager load PhanQuyen

            if (!string.IsNullOrEmpty(hoTen))
            {
                taiKhoans = taiKhoans.Where(tk => tk.HoTen.Contains(hoTen));
            }

            if (!string.IsNullOrEmpty(email))
            {
                taiKhoans = taiKhoans.Where(tk => tk.Email.Contains(email));
            }

            if (pq.HasValue && pq.Value > 0) // Assuming 0 or null means "-- Chọn quyền --"
            {
                // Assuming TaiKhoan has a MaPQ (foreign key for role) or similar
                taiKhoans = taiKhoans.Where(tk => tk.MaPQ == pq.Value);
            }

            var model = taiKhoans.OrderBy(tk => tk.HoTen).ToList();

            // Populate ViewBag for search criteria persistence and dropdown
            ViewBag.hoTen = hoTen;
            ViewBag.email = email;
            // Assuming you have a PhanQuyen table/model for roles
            // Adjust "MaPQ" and "TenPQ" to your PhanQuyen model's properties
            ViewBag.pq = new SelectList(db.PhanQuyens.OrderBy(p => p.TenPQ), "MaPQ", "TenPQ", pq);

            if (Request.IsAjaxRequest()) // If called via AJAX (e.g., from initial empty filter)
            {
                return PartialView("SearchList", model);
            }

            return View(model);
        }

        // GET: Admin/TaiKhoans/SearchList
        // Returns PARTIAL VIEW for AJAX updates
        public ActionResult SearchList(string hoTen, string email, int? pq)
        {
            IQueryable<TaiKhoan> taiKhoans = db.TaiKhoans.Include(t => t.PhanQuyen);

            if (!string.IsNullOrEmpty(hoTen))
            {
                taiKhoans = taiKhoans.Where(tk => tk.HoTen.Contains(hoTen));
            }

            if (!string.IsNullOrEmpty(email))
            {
                taiKhoans = taiKhoans.Where(tk => tk.Email.Contains(email));
            }

            if (pq.HasValue && pq.Value > 0)
            {
                taiKhoans = taiKhoans.Where(tk => tk.MaPQ == pq.Value);
            }

            var model = taiKhoans.OrderBy(tk => tk.HoTen).ToList();
            return PartialView("SearchList", model);
        }

        // GET: Admin/TaiKhoans/GetTaiKhoanSuggestions
        // For autocomplete suggestions for HoTen or Email
        public JsonResult GetTaiKhoanSuggestions(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword) || keyword.Length < 2)
            {
                return Json(new List<object>(), JsonRequestBehavior.AllowGet);
            }

            var suggestions = db.TaiKhoans
                                .Where(tk => tk.HoTen.Contains(keyword) || tk.Email.Contains(keyword))
                                .Select(tk => new {
                                    HoTen = tk.HoTen,
                                    Email = tk.Email
                                    // Add other fields you might want to show or use in the suggestion
                                })
                                .Take(10) // Limit the number of suggestions
                                .ToList();
            return Json(suggestions, JsonRequestBehavior.AllowGet);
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