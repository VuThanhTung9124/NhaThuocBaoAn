using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using NhaThuocBaoAn.Models;

namespace NhaThuocBaoAn.Controllers
{
    public class GioHangsController : Controller
    {
        private NhaThuocBaoAnDb db = new NhaThuocBaoAnDb();

        [HttpGet]
        public ActionResult ThemGioHang()
        {
            if (Session["UserID"] == null)
            {
                return RedirectToAction("DangNhap", "NguoiDungs");
            }
            else
            {
                int data_nguoiDung = (int)Session["UserID"];
                var data_gioHang = db.GioHangChiTiets
                    .Where(gh => gh.gioHangId == data_nguoiDung)
                    .OrderByDescending(gh => gh.id)
                     .Include(spct => spct.SanPhamChiTiet)
                    .Include(sp => sp.SanPhamChiTiet.SanPham)
                    .Include(sp => sp.SanPhamChiTiet.Size)
                    .Include(dvt => dvt.SanPhamChiTiet.SanPham.DonViTinh)
                     .Include(gh => gh.SanPhamChiTiet.SanPham.LoaiSanPham)      
                    .ToList();
                return View(data_gioHang);
            }

        }

        [HttpPost]
        public ActionResult ThemGioHang(int id, int soLuong)
        {
            if (Session["UserID"] == null)
            {
                return RedirectToAction("DangNhap", "NguoiDungs");
            }
            else
            {
                int data_nguoiDung = (int)Session["UserID"];
                var data = db.GioHangChiTiets
                    .Where(gh => gh.GioHang.id == data_nguoiDung && gh.sanPhamChiTietId == id)
                    .FirstOrDefault();



                if (data == null)
                {
                    GioHangChiTiet ghct = new GioHangChiTiet();
                    ghct.gioHangId = data_nguoiDung;
                    ghct.sanPhamChiTietId = id;
                    ghct.soLuong = soLuong;
                    db.GioHangChiTiets.Add(ghct);
                    db.SaveChanges();

                    var data_gioHang = db.GioHangChiTiets
                    .Where(gh => gh.gioHangId == data_nguoiDung)
                    .OrderByDescending(gh => gh.id)
                    .Include(spct => spct.SanPhamChiTiet)
                    .Include(sp => sp.SanPhamChiTiet.SanPham)
                    .Include(sp => sp.SanPhamChiTiet.Size)
                    .Include(dvt => dvt.SanPhamChiTiet.SanPham.DonViTinh)
                    .ToList();

                    return View(data_gioHang);
                }

                else
                {
                    data.soLuong += soLuong;
                    db.SaveChanges();

                    var data_gioHang = db.GioHangChiTiets
                    .Where(gh => gh.gioHangId == data_nguoiDung)
                    .OrderByDescending(gh => gh.id)
                     .Include(spct => spct.SanPhamChiTiet)
                    .Include(sp => sp.SanPhamChiTiet.SanPham)
                    .Include(sp => sp.SanPhamChiTiet.Size)
                    .Include(dvt => dvt.SanPhamChiTiet.SanPham.DonViTinh)
                    .ToList();
                    return View(data_gioHang);
                }


            }

        }

        [HttpPost]
        public ActionResult MuaNgay(int sanPhamChiTietId, int soLuong)
        {
            if (Session["UserID"] == null)
            {
                return RedirectToAction("DangNhap", "NguoiDungs");
            }

            var spct = db.SanPhamChiTiets
                .Include(x => x.SanPham)
                .Include(x => x.Size)
                .Include(x => x.SanPham.HinhAnhs)
                .Include(x => x.SanPham.DonViTinh)
                .FirstOrDefault(x => x.id == sanPhamChiTietId);

            if (spct == null)
            {
                return RedirectToAction("Index", "SanPhams");
            }

            List<GioHangChiTiet> list = new List<GioHangChiTiet>();

            GioHangChiTiet item = new GioHangChiTiet();
            item.sanPhamChiTietId = spct.id;
            item.soLuong = soLuong;
            item.SanPhamChiTiet = spct;

            list.Add(item);

            Session["LaySanPham"] = list;

            return RedirectToAction("DonHang", "DonHangs");
        }


        public ActionResult CapNhatSoLuong(int id, string TrangThai)
        {
            var data = db.GioHangChiTiets.Find(id);

            if (TrangThai.Equals("TangSoLuong"))
            {
                data.soLuong += 1;
                db.SaveChanges();
            }
            if (TrangThai.Equals("GiamSoLuong"))
            {
                if (data.soLuong <= 1)
                {
                    db.GioHangChiTiets.Remove(data);
                    db.SaveChanges();
                }
                else
                {
                    data.soLuong -= 1;
                    db.SaveChanges();
                }
            }
            return RedirectToAction("ThemGioHang");
        }

    

        public ActionResult XoaSanPham(int id)
        {
            var data = db.GioHangChiTiets.Find(id);
            db.GioHangChiTiets.Remove(data);
            db.SaveChanges();
            return RedirectToAction("ThemGioHang");
        }

        [HttpPost]
        public ActionResult LaySanPham(List<int> checkSanPham)
        {
            var data = db.GioHangChiTiets
                .Where(ghct => checkSanPham.Contains(ghct.id))
                .ToList();
            Session["LaySanPham"] = data;
            return RedirectToAction("DonHang", "DonHangs");
        }

        





    }
}
