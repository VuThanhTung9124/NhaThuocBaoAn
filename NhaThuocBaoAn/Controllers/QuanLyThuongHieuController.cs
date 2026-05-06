using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using NhaThuocBaoAn.Models;
namespace NhaThuocBaoAn.Controllers

{
    public class QuanLyThuongHieuController : Controller
    {
        private NhaThuocBaoAnDb db = new NhaThuocBaoAnDb();
        // GET: QuanLyThuongHieu
        public ActionResult Index()
        {
            var data = db.ThuongHieux.ToList();
            return View(data);
        }

        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(string ten_thuong_hieu, string option, HttpPostedFileBase logo)
        {
            if (option == "huy")
                return RedirectToAction("Index");

            // Tạo thương hiệu
            ThuongHieu th = new ThuongHieu
            {
                tenThuongHieu = ten_thuong_hieu,
                loGo = ""
            };
            db.ThuongHieux.Add(th);
            db.SaveChanges();

            // Lưu ảnh
            if (logo != null && logo.ContentLength > 0)
            {
                string folderPath = Server.MapPath("~/Image/ThuongHieu");
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                string fileName = Path.GetFileName(logo.FileName);
                string fullPath = Path.Combine(folderPath, fileName);
                logo.SaveAs(fullPath);

                // Cập nhật tên file vào DB
                th.loGo = fileName;
                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            var th = db.ThuongHieux.FirstOrDefault(x => x.id == id);
            if (th == null) return HttpNotFound();
            return View(th);
        }

        [HttpPost]
        public ActionResult Edit(
            int id,
            string ten_thuong_hieu,
            string logo_cu,
            string option,
            HttpPostedFileBase logo_moi)
        {
            if (option == "huy")
                return RedirectToAction("Index");

            var th = db.ThuongHieux.FirstOrDefault(x => x.id == id);
            if (th == null) return HttpNotFound();

            // Cập nhật tên
            th.tenThuongHieu = ten_thuong_hieu;

            // Nếu người dùng chọn ảnh mới
            if (logo_moi != null && logo_moi.ContentLength > 0)
            {
                string folderPath = Server.MapPath("~/Image/ThuongHieu");
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                string fileName = Path.GetFileName(logo_moi.FileName);
                string fullPath = Path.Combine(folderPath, fileName);
                logo_moi.SaveAs(fullPath);

                th.loGo = fileName; // cập nhật ảnh mới
            }
            // Nếu không chọn ảnh mới → giữ ảnh cũ
            else
            {
                th.loGo = logo_cu;
            }

            db.SaveChanges();
            return RedirectToAction("Index");
        }


        [HttpGet]
        public ActionResult Delete(int id)
        {
            var th = db.ThuongHieux.FirstOrDefault(x => x.id == id);
            if (th == null) return HttpNotFound();
            return View(th);
        }

        [HttpPost]
        public ActionResult Delete(int id, string option)
        {
            if (option == "huy")
                return RedirectToAction("Index");

            var th = db.ThuongHieux
                .Include(x => x.SanPhams
                    .Select(sp => sp.HinhAnhs))
                .Include(x => x.SanPhams
                    .Select(sp => sp.SanPhamChiTiets
                        .Select(ct => ct.GioHangChiTiets)))
                .Include(x => x.SanPhams
                    .Select(sp => sp.SanPhamChiTiets
                        .Select(ct => ct.DonHangChiTiets)))
                .FirstOrDefault(x => x.id == id);

            if (th == null) return HttpNotFound();

            foreach (var sp in th.SanPhams.ToList())
            {
                foreach (var ct in sp.SanPhamChiTiets.ToList())
                {
                    // Xóa GioHangChiTiet
                    db.GioHangChiTiets.RemoveRange(ct.GioHangChiTiets);

                    // Xóa DonHangChiTiet
                    db.DonHangChiTiets.RemoveRange(ct.DonHangChiTiets);
                }

                // Xóa SanPhamChiTiet
                db.SanPhamChiTiets.RemoveRange(sp.SanPhamChiTiets);

                // Xóa HinhAnh
                db.HinhAnhs.RemoveRange(sp.HinhAnhs);
            }

            // Xóa SanPham
            db.SanPhams.RemoveRange(th.SanPhams);

            // Xóa file ảnh logo khỏi server
            if (!string.IsNullOrEmpty(th.loGo))
            {
                string filePath = Server.MapPath("~/Image/ThuongHieu/" + th.loGo);
                if (System.IO.File.Exists(filePath))
                    System.IO.File.Delete(filePath);
            }

            // Xóa ThuongHieu
            db.ThuongHieux.Remove(th);
            db.SaveChanges();

            return RedirectToAction("Index");
        }

    }
}