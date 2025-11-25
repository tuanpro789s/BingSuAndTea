using System.Linq;
using System.Web.Mvc;
using mrp.Models;

public class LoaiSanPhamsController : Controller
{
    private Project_CNPMEntities2 db = new Project_CNPMEntities2();

    // GET: Hiển thị tất cả loại sản phẩm (menu tabs)
    public ActionResult Index()
    {
        ViewBag.MaLoaiDangChon = 0; // 0: Tất cả
        var danhSachLoai = db.LoaiSanPhams.ToList();
        return View("Index", danhSachLoai); // Trả về view có menu tabs
    }

    // GET: Hiển thị sản phẩm theo từng loại
    public ActionResult SanPhamTheoLoai(int id)
    {
        ViewBag.MaLoaiDangChon = id;
        var danhSachLoai = db.LoaiSanPhams.ToList();
        // Lấy danh sách sản phẩm theo MaLoai
        var danhSachSanPham = db.SanPhams.Where(sp => sp.MaLoai == id).ToList();
        // Truyền cả danh sách loại (cho menu) và danh sách sản phẩm đến View
        ViewBag.SanPhamTheoLoai = danhSachSanPham;
        return View("Index", danhSachLoai); // Vẫn trả về view Index để hiển thị menu và sản phẩm
    }

    // GET: Hiển thị tất cả sản phẩm (cho tab "TẤT CẢ")
    public ActionResult TatCaSanPham()
    {
        ViewBag.MaLoaiDangChon = 0;
        var danhSachLoai = db.LoaiSanPhams.ToList();
        var tatCaSanPham = db.SanPhams.ToList();
        ViewBag.SanPhamTheoLoai = tatCaSanPham;
        return View("Index", danhSachLoai);
    }
}