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
    public class QuanLyTaiKhoanController : Controller
    {
        private NhaThuocBaoAnDb db = new NhaThuocBaoAnDb();
        // GET: QuanLyTaiKhoan
        public ActionResult Index()
        {
            var data = db.NguoiDungs.Where(nd=> nd.vaiTro == "user").Include(dh => dh.DonHangs).ToList();
            return View(data);
        }

        [HttpPost]
        public ActionResult CapNhatTrangThai(int id, bool trangThai)
        {
            var user = db.NguoiDungs.Find(id);

            if (user != null)
            {
                user.trangThai = trangThai;
                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult TimKiem(string tuKhoa)
        {
            if (string.IsNullOrEmpty(tuKhoa))
            {
                var data_tk = db.NguoiDungs.Include(dh => dh.DonHangs).ToList();
                return View("Index", data_tk);
            }
            ViewBag.TuKhoa = tuKhoa;
            var data = db.NguoiDungs.Where(nd => nd.soDienThoai.Contains(tuKhoa) || nd.email.Contains(tuKhoa)).ToList();
            return View("Index", data);
        }

        [HttpPost]
        public ActionResult LocTrangThai(string trangThai)
        {
            ViewBag.TrangThai = trangThai;
            List<NguoiDung> data_tt;
            if (trangThai.Equals("all"))
            {
                data_tt = db.NguoiDungs.Where(nd => nd.vaiTro == "user").Include(dh => dh.DonHangs).ToList();
            }
            else if (trangThai.Equals("hoatDong"))
            {
                 data_tt = db.NguoiDungs.Where(nd => nd.vaiTro == "user" && nd.trangThai == true).Include(dh => dh.DonHangs).ToList();
            }
            else
            {
                 data_tt = db.NguoiDungs.Where(nd => nd.vaiTro == "user" && nd.trangThai == false).Include(dh => dh.DonHangs).ToList();
            }
            return View("Index", data_tt);
        }
    }
}