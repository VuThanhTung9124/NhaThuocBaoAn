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
    public class QuanLyMaGiamGiaController : Controller
    {
        private NhaThuocBaoAnDb db = new NhaThuocBaoAnDb();
        // GET: QuanLyMaGiamGia
        public ActionResult Index()
        {
            var data = db.MaGiamGias.ToList();
            return View(data);
        }
        [HttpPost]
        public ActionResult CapNhatTrangThai(int id, bool trangThai)
        {
            var ma = db.MaGiamGias.Find(id);

            if (ma != null)
            {
                ma.trangThai = trangThai;
                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(string ma_code,int phan_tram_giam,decimal giam_toi_da,decimal dieu_kien_don_hang,int so_luong,string option)
        {
            if (option == "huy")
            {
                return RedirectToAction("Index");
            }

            MaGiamGia mg = new MaGiamGia();
            mg.maCode = ma_code;
            mg.phanTramGiam = phan_tram_giam;
            mg.giamToiDa = giam_toi_da;
            mg.dieuKienDonHang = dieu_kien_don_hang;
            mg.soLuong = so_luong;
            mg.trangThai = true;

            db.MaGiamGias.Add(mg);
            db.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            var data = db.MaGiamGias.Find(id);
            return View(data);
        }

        [HttpPost]
        public ActionResult Edit(int id,string ma_code,int phan_tram_giam,decimal giam_toi_da,decimal dieu_kien_don_hang,int so_luong,bool trang_thai,string option)
        {
            if (option == "huy")
            {
                return RedirectToAction("Index");
            }

            var data = db.MaGiamGias.Find(id);

            if (data != null)
            {
                data.maCode = ma_code;
                data.phanTramGiam = phan_tram_giam;
                data.giamToiDa = giam_toi_da;
                data.dieuKienDonHang = dieu_kien_don_hang;
                data.soLuong = so_luong;
                data.trangThai = trang_thai;

                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}