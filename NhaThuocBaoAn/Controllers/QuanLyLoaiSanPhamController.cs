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
using NhaThuocBaoAn.Models;
namespace NhaThuocBaoAn.Controllers
{
    public class QuanLyLoaiSanPhamController : Controller
    {
        private NhaThuocBaoAnDb db = new NhaThuocBaoAnDb();
        // GET: QuanLyLoaiSanPham
        public ActionResult Index()
        {
            var data = db.LoaiSanPhams.Include(dm => dm.DanhMuc).ToList();
            ViewBag.DanhMuc = db.DanhMucs.ToList();
            return View(data);
        }

        [HttpPost]
        public ActionResult LocDanhMuc(int chonDanhMuc)
        {
            ViewBag.ChonDanhMuc = chonDanhMuc;
            List<LoaiSanPham> data;
            if(chonDanhMuc == 0)
            {
                data = db.LoaiSanPhams.Include(dm => dm.DanhMuc).ToList();
            }
            else
            {
                data = db.LoaiSanPhams.Where(lsp => lsp.danhMucId == chonDanhMuc).ToList();
            }
            
            ViewBag.DanhMuc = db.DanhMucs.ToList();
            return View("Index", data);
        }

        [HttpPost]
        public ActionResult TimKiem(string tuKhoa)
        {
            if (string.IsNullOrEmpty(tuKhoa))
            {
                var dataAll = db.LoaiSanPhams.Include(lsp => lsp.DanhMuc).ToList();
                ViewBag.DanhMuc = db.DanhMucs.ToList();
                return View("Index", dataAll);
            }

            var data = db.LoaiSanPhams.Where(lsp => lsp.tenLoai.Contains(tuKhoa)).Include(lsp => lsp.DanhMuc).ToList();

            ViewBag.DanhMuc = db.DanhMucs.ToList();
            ViewBag.TuKhoa = tuKhoa;
            return View("Index", data);
        }


        [HttpGet]
        public ActionResult Create()
        {
            ViewBag.DanhMuc = db.DanhMucs.ToList();
            ViewBag.Create = true;
            var data = db.LoaiSanPhams.Include(dm => dm.DanhMuc).ToList();
            
            return View("Index", data);
        }

        [HttpPost]
        public ActionResult Create(string ten_loai, int id_danh_muc, string option)
        {
            if (option.Equals("huy"))
            {
                return RedirectToAction("Index");
            }

            LoaiSanPham lsp = new LoaiSanPham();
            lsp.tenLoai = ten_loai;
            lsp.danhMucId = id_danh_muc;
            db.LoaiSanPhams.Add(lsp);
            db.SaveChanges();

           return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            var data = db.LoaiSanPhams.Where(lsp => lsp.id == id).FirstOrDefault();
            ViewBag.DanhMuc = db.DanhMucs.ToList();
            ViewBag.Edit = data;
            var data_lsp = db.LoaiSanPhams.Include(dm => dm.DanhMuc).ToList();

            return View("Index", data_lsp);
        }

        [HttpPost]
        public ActionResult Edit(int id, string ten_loai, int id_danh_muc, string option)
        {
            if (option.Equals("huy"))
            {
                return RedirectToAction("Index");
            }
            var data = db.LoaiSanPhams.Find(id);
            data.tenLoai = ten_loai;
            data.danhMucId = id_danh_muc;
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Delete(int id)
        {
            var data = db.LoaiSanPhams.Where(lsp => lsp.id == id).Include(dm => dm.DanhMuc).FirstOrDefault();
            ViewBag.Delete = data;
            var data_lsp = db.LoaiSanPhams.Include(dm => dm.DanhMuc).ToList();

            return View("Index", data_lsp);
            
        }

        [HttpPost]
        public ActionResult Delete(int id_xoa, string option)
        {
            if (option == "huy")
            {
                return RedirectToAction("Index");
            }

            var loai = db.LoaiSanPhams.Find(id_xoa);
            if (loai == null) return HttpNotFound();

            var sanPhams = db.SanPhams
                .Where(sp => sp.loaiSanPhamId == id_xoa)
                .ToList();

            foreach (var sp in sanPhams)
            {
                // 1. Xóa hình ảnh
                var hinhAnhs = db.HinhAnhs.Where(x => x.sanPhamId == sp.id);
                db.HinhAnhs.RemoveRange(hinhAnhs);

                // 2. Lấy chi tiết sản phẩm
                var chiTiets = db.SanPhamChiTiets
                    .Where(ct => ct.sanPhamId == sp.id)
                    .ToList();

                foreach (var ct in chiTiets)
                {
                    // 3. Xóa giỏ hàng chi tiết
                    var gioHang = db.GioHangChiTiets
                        .Where(x => x.sanPhamChiTietId == ct.id);
                    db.GioHangChiTiets.RemoveRange(gioHang);

                    // 4. Xóa đơn hàng chi tiết
                    var donHang = db.DonHangChiTiets
                        .Where(x => x.sanPhamChiTietId == ct.id);
                    db.DonHangChiTiets.RemoveRange(donHang);
                }

                // 5. Xóa chi tiết sản phẩm
                db.SanPhamChiTiets.RemoveRange(chiTiets);

                // 6. Xóa sản phẩm
                db.SanPhams.Remove(sp);
            }

            // 7. Xóa loại sản phẩm
            db.LoaiSanPhams.Remove(loai);

            db.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}