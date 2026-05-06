using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using NhaThuocBaoAn.Models;

namespace NhaThuocBaoAn.Controllers
{
    public class QuanLySanPhamController : Controller
    {
        private NhaThuocBaoAnDb db = new NhaThuocBaoAnDb();
        // GET: QuanTriVien
        public ActionResult SanPham()
        {
            var data = db.SanPhams
                .Include(ha => ha.HinhAnhs)
                .Include(th => th.ThuongHieu)
                .Include(dvt => dvt.DonViTinh)
                .Include(lsp => lsp.LoaiSanPham)
                .ToList();
            ViewBag.DanhMuc = db.DanhMucs.ToList();
            return View(data);
        }

       

        public ActionResult XemSanPham(int id)
        {
            var data = db.SanPhams
                .Where(sp => sp.id == id)
                .Include(sp => sp.HinhAnhs)
                .Include(sp => sp.ThuongHieu)
                .Include(sp => sp.DonViTinh)
                .Include(lsp => lsp.LoaiSanPham)
                .Include(dm => dm.LoaiSanPham.DanhMuc)
                .FirstOrDefault();
            ViewBag.XemSanPham = data;

            var data_sp = db.SanPhams
                .Include(ha => ha.HinhAnhs)
                .Include(th => th.ThuongHieu)
                .Include(dvt => dvt.DonViTinh)
                .Include(lsp => lsp.LoaiSanPham)
                .ToList();
            ViewBag.DanhMuc = db.DanhMucs.ToList();
            return View("SanPham", data_sp);
        }

        [HttpGet]
        public ActionResult ThemSanPham()
        {
            ViewBag.LoaiSanPham = db.LoaiSanPhams.ToList();
            ViewBag.DonViTinh = db.DonViTinhs.ToList();
            ViewBag.ThuongHieu = db.ThuongHieux.ToList();
            ViewBag.DanhMuc = db.DanhMucs.ToList();

            ViewBag.ThemSanPham = true;
            var data_sp = db.SanPhams
                .Include(ha => ha.HinhAnhs)
                .Include(th => th.ThuongHieu)
                .Include(dvt => dvt.DonViTinh)
                .Include(lsp => lsp.LoaiSanPham)
                .ToList();
            return View("SanPham", data_sp);
        }

        [HttpPost]
        public ActionResult ThemSanPham(
    string ten_san_pham,
    string gia_co_ban,
    int loai_san_pham,
    int don_vi_tinh,
    int thuong_hieu,
    string mo_ta,
    string thanh_phan,
    string doi_tuong_su_dung,
    string option,
    HttpPostedFileBase hinh_anh_1,
    HttpPostedFileBase hinh_anh_2,
    HttpPostedFileBase hinh_anh_3)
        {
            if (option == "huy")
                return RedirectToAction("SanPham");

            // Tạo sản phẩm
            SanPham sp = new SanPham
            {
                tenSanPham = ten_san_pham,
                moTa = mo_ta,
                thanhPhan = thanh_phan,
                doiTuongSuDung = doi_tuong_su_dung,
                giaCoBan = decimal.Parse(gia_co_ban),
                loaiSanPhamId = loai_san_pham,
                thuongHieuId = thuong_hieu,
                donViTinhId = don_vi_tinh,
                trangThai = true
            };
            db.SanPhams.Add(sp);
            db.SaveChanges(); // SaveChanges trước để có sp.id

            // Tạo folder nếu chưa có
            string folderPath = Server.MapPath("~/Image/SanPham");
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            // Hàm lưu ảnh
            Action<HttpPostedFileBase> saveImage = (file) =>
            {
                if (file != null && file.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(file.FileName);
                    string fullPath = Path.Combine(folderPath, fileName);
                    file.SaveAs(fullPath);
                    db.HinhAnhs.Add(new HinhAnh
                    {
                        sanPhamId = sp.id,
                        duongDan = fileName
                    });
                }
            };

            saveImage(hinh_anh_1);
            saveImage(hinh_anh_2);
            saveImage(hinh_anh_3);
            db.SaveChanges();

            return RedirectToAction("SanPham");
        }

        public ActionResult SuaSanPham(int id)
        {
            var data = db.SanPhams
                .Where(sp => sp.id == id)
                .Include(sp => sp.HinhAnhs)
                .FirstOrDefault();
            ViewBag.SuaSanPham = data;
            var data_sp = db.SanPhams
                .Include(ha => ha.HinhAnhs)
                .Include(th => th.ThuongHieu)
                .Include(dvt => dvt.DonViTinh)
                .Include(lsp => lsp.LoaiSanPham)
                .ToList();

            ViewBag.LoaiSanPham = new SelectList(db.LoaiSanPhams.ToList(), "id", "tenLoai", data.loaiSanPhamId);
            ViewBag.DonViTinh = new SelectList(db.DonViTinhs.ToList(), "id", "tenDonVi", data.donViTinhId);
            ViewBag.ThuongHieu = new SelectList(db.ThuongHieux.ToList(), "id", "tenThuongHieu", data.thuongHieuId);
            ViewBag.DanhMuc = db.DanhMucs.ToList();

            return View("SanPham", data_sp);
        }

        [HttpPost]
        public ActionResult XacNhanSuaSanPham(
            int id,
            string ten_san_pham,
            decimal gia_co_ban,
            int loai_san_pham,
            int don_vi_tinh,
            int thuong_hieu,
            string mo_ta,
            string thanh_phan,
            string doi_tuong_su_dung,
            string trang_thai,
            string option)
        {
            if (option == "huy")
                return RedirectToAction("SanPham");

            // Cập nhật thông tin sản phẩm
            var data = db.SanPhams
                .Where(sp => sp.id == id)
                .Include(sp => sp.HinhAnhs)
                .FirstOrDefault();

            data.tenSanPham = ten_san_pham;
            data.moTa = mo_ta;
            data.thanhPhan = thanh_phan;
            data.doiTuongSuDung = doi_tuong_su_dung;
            data.giaCoBan = gia_co_ban;
            data.loaiSanPhamId = loai_san_pham;
            data.donViTinhId = don_vi_tinh;
            data.thuongHieuId = thuong_hieu;
            data.trangThai = trang_thai == "true";

            // Cập nhật hình ảnh
            var dsHinhAnh = data.HinhAnhs.ToList();

            string folderPath = Server.MapPath("~/Image/SanPham");
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            for (int i = 0; i < dsHinhAnh.Count; i++)
            {
                var file = Request.Files["files_" + i]; // ✅ SỬA Ở ĐÂY

                if (file != null && file.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(file.FileName);
                    string fullPath = Path.Combine(folderPath, fileName);
                    file.SaveAs(fullPath);

                    dsHinhAnh[i].duongDan = fileName;
                }
            }

            db.SaveChanges();
            return RedirectToAction("SanPham");
        }

        public ActionResult XoaSanPham(int id)
        {
            var data = db.SanPhams.Where(sp => sp.id == id).FirstOrDefault();
            ViewBag.XoaSanPham = data;
            var data_sp = db.SanPhams
                .Include(ha => ha.HinhAnhs)
                .Include(th => th.ThuongHieu)
                .Include(dvt => dvt.DonViTinh)
                .Include(lsp => lsp.LoaiSanPham)
                .ToList();
            ViewBag.DanhMuc = db.DanhMucs.ToList();
            return View("SanPham", data_sp);
        }

        [HttpPost]
        public ActionResult XacNhanXoaSanPham(int sanPhamId, string action)
        {
            if (action == "xoa")
            {
                // Load đầy đủ các bảng liên quan
                var data = db.SanPhams
                    .Where(sp => sp.id == sanPhamId)
                    .Include(sp => sp.HinhAnhs)
                    .Include(sp => sp.SanPhamChiTiets)
                    .FirstOrDefault();

                // Lấy danh sách SanPhamChiTiet
                var dsChiTiet = db.SanPhamChiTiets
                    .Where(ct => ct.sanPhamId == sanPhamId)
                    .ToList();

                foreach (var chiTiet in dsChiTiet)
                {
                    // Xóa GioHangChiTiet
                    var dsGioHang = db.GioHangChiTiets
                        .Where(g => g.sanPhamChiTietId == chiTiet.id)
                        .ToList();
                    db.GioHangChiTiets.RemoveRange(dsGioHang);

                    // Xóa DonHangChiTiet
                    var dsDonHang = db.DonHangChiTiets
                        .Where(d => d.sanPhamChiTietId == chiTiet.id)
                        .ToList();
                    db.DonHangChiTiets.RemoveRange(dsDonHang);
                }

                // Xóa SanPhamChiTiet
                db.SanPhamChiTiets.RemoveRange(dsChiTiet);

                // Xóa HinhAnh
                db.HinhAnhs.RemoveRange(data.HinhAnhs);

                // Xóa SanPham
                db.SanPhams.Remove(data);

                db.SaveChanges();
                return RedirectToAction("SanPham");
            }
            else
            {
                return RedirectToAction("SanPham");
            }
        }

        [HttpPost]
        public ActionResult LocVaSapXep(string tuKhoa, int chonDanhMuc = 0, string chonSapXep = "macDinh")
        {
            // Lưu lại để View giữ đúng option đang chọn
            ViewBag.TuKhoa = tuKhoa;
            ViewBag.ChonDanhMuc = chonDanhMuc;
            ViewBag.ChonSapXep = chonSapXep;
            ViewBag.DanhMuc = db.DanhMucs.ToList();

            var query = db.SanPhams
                .Include(ha => ha.HinhAnhs)
                .Include(th => th.ThuongHieu)
                .Include(dvt => dvt.DonViTinh)
                .Include(lsp => lsp.LoaiSanPham.DanhMuc)
                .AsQueryable();

            // LỌC TỪ KHÓA
            if (!string.IsNullOrEmpty(tuKhoa))
                query = query.Where(sp => sp.tenSanPham.Contains(tuKhoa));

            // LỌC DANH MỤC
            if (chonDanhMuc != 0)
                query = query.Where(sp => sp.LoaiSanPham.DanhMuc.id == chonDanhMuc);

            // SẮP XẾP
            if (chonSapXep == "tangDan")
                query = query.OrderBy(sp => sp.giaCoBan);
            else if (chonSapXep == "giamDan")
                query = query.OrderByDescending(sp => sp.giaCoBan);

            var data = query.ToList();

            // Xử lý bán chạy riêng vì cần SelectMany
            if (chonSapXep == "banChay")
            {
                data = data.OrderByDescending(sp =>
                    sp.SanPhamChiTiets
                      .SelectMany(ct => ct.DonHangChiTiets)
                      .Sum(dh => dh.soLuong)
                ).ToList();
            }

            return View("SanPham", data);
        }
    }
}