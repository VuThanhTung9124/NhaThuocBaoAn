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
    public class NguoiDungsController : Controller
    {
        private NhaThuocBaoAnDb db = new NhaThuocBaoAnDb();

        [HttpGet]
        public ActionResult DangNhap()
        {
            return View();
        }

        [HttpPost]
        public ActionResult DangNhap(string ten_dang_nhap, string mat_khau)
        {
            var data = db.NguoiDungs
                .Where(nd => nd.tenDangNhap.Equals(ten_dang_nhap) && nd.matKhau.Equals(mat_khau))
                .FirstOrDefault();

            

            if (data != null)
            {
                if (data.vaiTro.Equals("admin"))
                {
                    return RedirectToAction("SanPham", "QuanLySanPham");
                }
                if (data.trangThai == false)
                {
                    ViewBag.ErrorDangNhap = "Tài khoản đã bị khóa!!! Vui lòng liên hệ CSKH để được hỗ trợ.";
                    return View();
                }

                Session["UserID"] = data.id;
                    Session["UserName"] = data.hoTen;
                    ViewBag.ErrorDangNhap = "Dang nhap thanh cong";
                    return RedirectToAction("TrangChu", "SanPhams");
            }
        
            else
            {
                ViewBag.ErrorDangNhap = "Tài khoản hoặc mật khẩu không chính xác!";
                return View();
            }



        }

        [HttpGet]
        public ActionResult DangKy()
        {
            return View();
        }

        [HttpPost]
        public ActionResult DangKy(string ten_dang_nhap, string ho_va_ten, string email, string so_dien_thoai, string mat_khau, string xac_nhan_mat_khau)
        {
            
            if (!mat_khau.Equals(xac_nhan_mat_khau))
            {
                ViewBag.ErrorDangKy = "Mật khẩu không khớp";
                return View();
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(so_dien_thoai, @"^[0-9]{10}$"))
            {
                ViewBag.ErrorDangKy = "Số điện thoại không hợp lệ";
                return View();
            }

            var data = db.NguoiDungs
                .Where(tk => tk.tenDangNhap.Equals(ten_dang_nhap) || tk.email.Equals(email) || tk.soDienThoai.Equals(so_dien_thoai))
                .FirstOrDefault();

            if (data != null)
            {
                ViewBag.ErrorDangKy = "Tài khoản đã tồn tại";
                return View();
            }

            NguoiDung nd = new NguoiDung();
            nd.tenDangNhap = ten_dang_nhap;
            nd.matKhau = mat_khau;
            nd.hoTen = ho_va_ten;
            nd.email = email;
            nd.soDienThoai = so_dien_thoai;
            nd.vaiTro = "user";
            nd.trangThai = true;

            GioHang gh = new GioHang();
            gh.nguoiDungId = nd.id;

            db.NguoiDungs.Add(nd);
            db.GioHangs.Add(gh);
            db.SaveChanges();
            ViewBag.ErrorDangKy = "Đăng ký thành công";
            return View();

        }
    }
}
