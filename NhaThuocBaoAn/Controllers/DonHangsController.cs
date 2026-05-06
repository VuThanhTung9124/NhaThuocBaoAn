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
    public class DonHangsController : Controller
    {
        private NhaThuocBaoAnDb db = new NhaThuocBaoAnDb();

        [HttpGet]
        public ActionResult DonHang()
        {
            if (Session["UserID"] == null)
            {
                return RedirectToAction("DangNhap", "NguoiDung");
            }
            int user_id = (int)Session["UserID"];
            var data = db.HoSoSucKhoes.Where(hssk => hssk.nguoiDungId == user_id).ToList();
            return View(data);
        }

        public ActionResult ThanhCong()
        {
            return View();
        }

        public ActionResult DatHang(string ten_nguoi_nhan, string so_dien_thoai, string tinh_thanh, string quan_huyen, string phuong_xa, string dia_chi_cu_the, string phuong_thuc_thanh_toan, string maGiamGia, string action, int id_user_hssk)
        {
            if (action.Equals("apMaGiamGia"))
            {
                var data_maGiamGia = db.MaGiamGias
                   .Where(mgg => mgg.maCode.Equals(maGiamGia))
                   .FirstOrDefault();
                var data_laySanPham = Session["LaySanPham"] as List<GioHangChiTiet>;
                decimal tongTien = data_laySanPham.Sum(x => (decimal)(x.soLuong * x.SanPhamChiTiet.gia));

                if(data_maGiamGia == null)
                {
                    ViewBag.ErrorMaGiamGia = "Mã giảm giá không tồn tại!!!";
                    Session["TienGiam"] = 0;
                    ViewBag.MaGiamGia = maGiamGia;
                    
                }
                else if(data_maGiamGia.soLuong < 1 || data_maGiamGia.trangThai == false)
                {
                    ViewBag.ErrorMaGiamGia = "Mã giảm giá đã hết lượt sử dụng!!! Vui lòng áp dụng mã giảm giá khác";
                    Session["TienGiam"] = 0;
                    ViewBag.MaGiamGia = maGiamGia;
                    
                }
                else if(data_maGiamGia.dieuKienDonHang > tongTien)
                {
                    ViewBag.ErrorMaGiamGia = "Đơn hàng không thỏa mãn điều kiện!!!";
                    Session["TienGiam"] = 0;
                    ViewBag.MaGiamGia = maGiamGia;
                    
                }
                else
                {
                    Session["MaGiamGia"] = data_maGiamGia.maCode;
                    decimal tienGiamTam = (decimal)(tongTien * (data_maGiamGia.phanTramGiam / 100m));
                    if (tienGiamTam > data_maGiamGia.giamToiDa)
                    {
                        tienGiamTam = (decimal)data_maGiamGia.giamToiDa;
                    }
                    Session["TienGiam"] = tienGiamTam;
                    ViewBag.MaGiamGia = maGiamGia;
                    ViewBag.ErrorMaGiamGiaThanhCong = "Áp dụng mã [" + data_maGiamGia.maCode + "] thành công";
                }
                int user_id_hssk = (int)Session["UserID"];
                var data_hssk = db.HoSoSucKhoes.Where(h => h.nguoiDungId == user_id_hssk).ToList();
                return View("DonHang", data_hssk);
            }

            int nguoi_dung_id = (int)Session["UserID"];
            var data_laySanPhamDH = Session["LaySanPham"] as List<GioHangChiTiet>;

            // 1. KIỂM TRA MÃ TRƯỚC
            decimal tienGiam = 0;
            int? maGiamGiaId = null;
            string maGiamGiaSession = Session["MaGiamGia"] as string;

            if (!string.IsNullOrEmpty(maGiamGiaSession))
            {
                var mgg = db.MaGiamGias.Where(x => x.maCode == maGiamGiaSession).FirstOrDefault();
                if (mgg == null || mgg.soLuong < 1)
                {
                    ViewBag.ErrorMaGiamGia = "Mã giảm giá không còn hợp lệ!";
                    int user_id_hssk = (int)Session["UserID"];
                    var data_hssk = db.HoSoSucKhoes.Where(h => h.nguoiDungId == user_id_hssk).ToList();
                    return View("DonHang", data_hssk);
                }
                tienGiam = (decimal)Session["TienGiam"];
                maGiamGiaId = mgg.id;
                mgg.soLuong -= 1;
                db.SaveChanges();
            }

            // 2. MÃ OK, MỚI LƯU DB
            DiaChi dc = new DiaChi();
            dc.nguoiDungId = nguoi_dung_id;
            dc.tenNguoiNhan = ten_nguoi_nhan;
            dc.soDienThoai = so_dien_thoai;
            dc.diaChiCuThe = dia_chi_cu_the;
            dc.tinhThanh = tinh_thanh;
            dc.quanHuyen = quan_huyen;
            dc.phuongXa = phuong_xa;
            db.DiaChis.Add(dc);
            db.SaveChanges();

            
            DonHang dh = new DonHang();
            dh.nguoiDungId = nguoi_dung_id;
            dh.diaChiId = dc.id;
            dh.trangThaiId = 1;
            dh.tongTien = data_laySanPhamDH.Sum(x => x.SanPhamChiTiet.gia * x.soLuong);
            dh.maGiamGiaId = maGiamGiaId;
            dh.giamGia = tienGiam;
            dh.ngayDat = DateTime.Now;
            db.DonHangs.Add(dh);
            db.SaveChanges();

            foreach (var item in data_laySanPhamDH)
            {
                DonHangChiTiet dhct = new DonHangChiTiet();
                dhct.donHangId = dh.id;
                dhct.sanPhamChiTietId = item.SanPhamChiTiet.id;
                dhct.hoSoSucKhoeId = id_user_hssk;
                dhct.gia = item.SanPhamChiTiet.gia;
                dhct.soLuong = item.soLuong;
                db.DonHangChiTiets.Add(dhct);
            }
            db.SaveChanges();

            ThanhToan tt = new ThanhToan();
            tt.donHangId = dh.id;
            tt.phuongThuc = phuong_thuc_thanh_toan;
            tt.trangThai = "Chờ thanh toán";
            tt.ngayThanhToan = DateTime.Now;
            db.ThanhToans.Add(tt);
            db.SaveChanges();

            foreach (var item_xoa in data_laySanPhamDH)
            {
                if (item_xoa.id > 0)
                {
                    var ghct = db.GioHangChiTiets.Find(item_xoa.id);
                    if (ghct != null)
                    {
                        db.GioHangChiTiets.Remove(ghct);
                    }
                }
            }
            db.SaveChanges();
            db.SaveChanges();

            Session.Remove("MaGiamGia");
            Session.Remove("TienGiam");

            return View("ThanhCong");
        }


        public ActionResult XemDonHang()
        {
            if (Session["UserID"] == null)
            {
                return RedirectToAction("DangNhap", "NguoiDungs");
            }
            int nguoi_dung_id = (int)Session["UserID"];
            var data = db.DonHangs
                .Where(dh => dh.nguoiDungId == nguoi_dung_id)
                .Include(dhct => dhct.DonHangChiTiets)
                .Include(dc => dc.DiaChi)
                .Include(ttdh => ttdh.TrangThaiDonHang)
                .Include(tt => tt.ThanhToans)
                .Include(x => x.DonHangChiTiets.Select(y => y.SanPhamChiTiet.SanPham.HinhAnhs))
                .Include(z => z.DonHangChiTiets.Select(t => t.HoSoSucKhoe))
                .ToList();


            return View(data);
        }

        [HttpGet]
        public ActionResult DoiDiaChi(int donHangId)
        {
            var data = db.DonHangs.Find(donHangId);
            var data_dc = db.DiaChis.Where(dc => dc.id == data.diaChiId).FirstOrDefault();


            ViewBag.DiaChiCanSua = data_dc;

            // load lại danh sách đơn hàng
            int nguoi_dung_id = (int)Session["UserID"];
            var data_dh = db.DonHangs
                .Where(dh => dh.nguoiDungId == nguoi_dung_id)
                .Include(dh => dh.DonHangChiTiets)
                .Include(dh => dh.DiaChi)
                .Include(dh => dh.TrangThaiDonHang)
                .Include(dh => dh.ThanhToans)
                .ToList();

            return View("XemDonHang", data_dh);
        }

        [HttpPost]
        public ActionResult DoiDiaChi(int id_dia_chi, string ten_nguoi_nhan, string so_dien_thoai, string tinh_thanh, string quan_huyen, string phuong_xa, string dia_chi_cu_the, string option)
        {
            if (option.Equals("huy"))
            {
                return RedirectToAction("XemDonHang");
            }
            var data = db.DiaChis.Find(id_dia_chi);
            data.tenNguoiNhan = ten_nguoi_nhan;
            data.soDienThoai = so_dien_thoai;
            data.tinhThanh = tinh_thanh;
            data.quanHuyen = quan_huyen;
            data.phuongXa = phuong_xa;
            data.diaChiCuThe = dia_chi_cu_the;
            db.SaveChanges();

            return RedirectToAction("XemDonHang");
        }

        [HttpGet]
        public ActionResult XoaDonHang(int donHangId)
        {
            int nguoi_dung_id = (int)Session["UserID"];

            var data = db.DonHangs
                .Where(dh => dh.nguoiDungId == nguoi_dung_id)
                .Include(dh => dh.DonHangChiTiets)
                .Include(dh => dh.DiaChi)
                .Include(dh => dh.TrangThaiDonHang)
                .Include(dh => dh.ThanhToans)
                .ToList();

            
            ViewBag.DonHangCanXoa = db.DonHangs.Find(donHangId);

            return View("XemDonHang", data);
        }

        [HttpPost]
        public ActionResult XoaDonHang(int don_hang_id, string option)
        {
            if (option.Equals("huy"))
            {
                return RedirectToAction("XemDonHang");
            }
            var data = db.DonHangs.Find(don_hang_id);
            data.trangThaiId = 6;
            db.SaveChanges();

            return RedirectToAction("XemDonHang");
        }



        [HttpPost]
        public ActionResult LocTrangThai(string option)
        {
            ViewBag.SelectedOption = option;
            if (option.Equals("cho_xac_nhan"))
            {
                int nguoi_dung_id = (int)Session["UserID"];
                var data = db.DonHangs
               .Where(dh => dh.nguoiDungId == nguoi_dung_id && dh.trangThaiId == 1)
               .Include(dhct => dhct.DonHangChiTiets)
               .Include(dc => dc.DiaChi)
               .Include(ttdh => ttdh.TrangThaiDonHang)
               .Include(tt => tt.ThanhToans)
               .Include(x => x.DonHangChiTiets.Select(y => y.SanPhamChiTiet.SanPham.HinhAnhs))
               .ToList();
                return View("XemDonHang", data);
            }
            else if (option.Equals("da_xac_nhan"))
            {
                int nguoi_dung_id = (int)Session["UserID"];
                var data = db.DonHangs
               .Where(dh => dh.nguoiDungId == nguoi_dung_id && dh.trangThaiId == 2)
               .Include(dhct => dhct.DonHangChiTiets)
               .Include(dc => dc.DiaChi)
               .Include(ttdh => ttdh.TrangThaiDonHang)
               .Include(tt => tt.ThanhToans)
               .Include(x => x.DonHangChiTiets.Select(y => y.SanPhamChiTiet.SanPham.HinhAnhs))
               .ToList();
                return View("XemDonHang", data);
            }
            else if (option.Equals("dang_chuan_bi"))
            {
                int nguoi_dung_id = (int)Session["UserID"];
                var data = db.DonHangs
               .Where(dh => dh.nguoiDungId == nguoi_dung_id && dh.trangThaiId == 3)
               .Include(dhct => dhct.DonHangChiTiets)
               .Include(dc => dc.DiaChi)
               .Include(ttdh => ttdh.TrangThaiDonHang)
               .Include(tt => tt.ThanhToans)
               .Include(x => x.DonHangChiTiets.Select(y => y.SanPhamChiTiet.SanPham.HinhAnhs))
               .ToList();
                return View("XemDonHang", data);
            }
            else if (option.Equals("dang_giao"))
            {
                int nguoi_dung_id = (int)Session["UserID"];
                var data = db.DonHangs
               .Where(dh => dh.nguoiDungId == nguoi_dung_id && dh.trangThaiId == 4)
               .Include(dhct => dhct.DonHangChiTiets)
               .Include(dc => dc.DiaChi)
               .Include(ttdh => ttdh.TrangThaiDonHang)
               .Include(tt => tt.ThanhToans)
               .Include(x => x.DonHangChiTiets.Select(y => y.SanPhamChiTiet.SanPham.HinhAnhs))
               .ToList();
                return View("XemDonHang", data);
            }
            else if (option.Equals("da_hoan_thanh"))
            {
                int nguoi_dung_id = (int)Session["UserID"];
                var data = db.DonHangs
               .Where(dh => dh.nguoiDungId == nguoi_dung_id && dh.trangThaiId == 5)
               .Include(dhct => dhct.DonHangChiTiets)
               .Include(dc => dc.DiaChi)
               .Include(ttdh => ttdh.TrangThaiDonHang)
               .Include(tt => tt.ThanhToans)
               .Include(x => x.DonHangChiTiets.Select(y => y.SanPhamChiTiet.SanPham.HinhAnhs))
               .ToList();
                return View("XemDonHang", data);
            }
            else if (option.Equals("da_huy"))
            {
                
                    int nguoi_dung_id = (int)Session["UserID"];
                    var data = db.DonHangs
                   .Where(dh => dh.nguoiDungId == nguoi_dung_id && dh.trangThaiId == 6)
                   .Include(dhct => dhct.DonHangChiTiets)
                   .Include(dc => dc.DiaChi)
                   .Include(ttdh => ttdh.TrangThaiDonHang)
                   .Include(tt => tt.ThanhToans)
                   .Include(x => x.DonHangChiTiets.Select(y => y.SanPhamChiTiet.SanPham.HinhAnhs))
                   .ToList();
                    return View("XemDonHang", data);
                
            }
            else
            {
                int nguoi_dung_id = (int)Session["UserID"];
                var data = db.DonHangs
               .Where(dh => dh.nguoiDungId == nguoi_dung_id)
               .Include(dhct => dhct.DonHangChiTiets)
               .Include(dc => dc.DiaChi)
               .Include(ttdh => ttdh.TrangThaiDonHang)
               .Include(tt => tt.ThanhToans)
               .Include(x => x.DonHangChiTiets.Select(y => y.SanPhamChiTiet.SanPham.HinhAnhs))
               .ToList();
                return View("XemDonHang", data);
            }
            
        }


    }
}
