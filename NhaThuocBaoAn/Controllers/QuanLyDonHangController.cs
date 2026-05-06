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
    public class QuanLyDonHangController : Controller
    {
        private NhaThuocBaoAnDb db = new NhaThuocBaoAnDb();
        // GET: QuanLyDonHang
        public ActionResult Index()
        {
            var data = db.DonHangs.ToList();
            ViewBag.TrangThaiDonHang = db.TrangThaiDonHangs.ToList();
            return View(data);
        }

        [HttpPost]
        public ActionResult CapNhatTrangThai(int donHangId, int trangThaiId)
        {
            var donHang = db.DonHangs.Find(donHangId);
            if (donHang != null)
            {
                donHang.trangThaiId = trangThaiId; // cập nhật trạng thái hiện tại
                db.SaveChanges();
            }
            var data = db.DonHangs.ToList();
            ViewBag.TrangThaiDonHang = db.TrangThaiDonHangs.ToList();
            return View("Index", data);
        }

        [HttpGet]
        public ActionResult XemChiTiet(int id)
        {
            
            var data_dh = db.DonHangs
               .Where(dh => dh.id == id)
               .Include(dhct => dhct.DonHangChiTiets)
               .Include(dc => dc.DiaChi)
               .Include(ttdh => ttdh.TrangThaiDonHang)
               .Include(tt => tt.ThanhToans)
               .Include(x => x.DonHangChiTiets.Select(y => y.SanPhamChiTiet.SanPham.HinhAnhs))
               .Include(z => z.DonHangChiTiets.Select(t => t.HoSoSucKhoe))
               .FirstOrDefault();
            ViewBag.DonHang = data_dh;
            var data = db.DonHangs.ToList();
            ViewBag.TrangThaiDonHang = db.TrangThaiDonHangs.ToList();
            return View("Index", data);
        }

        [HttpGet]
        public ActionResult DoiTuongSuDung(int id)
        {
            
            var data = db.HoSoSucKhoes.Where(hssk => hssk.id == id).FirstOrDefault();
           
            return View(data);
        }

        public ActionResult TimKiem(string tuKhoa)
        {
            if (string.IsNullOrEmpty(tuKhoa))
            {
                return View("Index");
            }

            var data = db.DonHangs
                .Where(dh => dh.DiaChi.soDienThoai.Contains(tuKhoa))
                .Include(dc => dc.DiaChi)
                .ToList();
            ViewBag.TrangThaiDonHang = db.TrangThaiDonHangs.ToList();
            return View("Index", data);
        }
    }
}