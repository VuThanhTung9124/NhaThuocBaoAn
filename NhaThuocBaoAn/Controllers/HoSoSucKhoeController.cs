using NhaThuocBaoAn.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NhaThuocBaoAn.Controllers
{
    public class HoSoSucKhoeController : Controller
    {
        private NhaThuocBaoAnDb db = new NhaThuocBaoAnDb();
        // GET: HoSoSucKhoe
        public ActionResult Index()
        {
            if (Session["UserID"] == null)
            {
                return RedirectToAction("DangNhap", "NguoiDungs");
            }
            int nguoiDung = (int)Session["UserID"];
            var data = db.HoSoSucKhoes
                .Where(hssk => hssk.nguoiDungId == nguoiDung)
                .ToList();
            return View(data);
        }

        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(string hoTen, string ngaySinh, string gioiTinh, string chieuCao, string canNang, string nhomMau, string diUng, string benhNen, string moiQuanHe,string thuocDangDung, string ghiChu)
        {
            int nguoiDung = (int)Session["UserID"];
            HoSoSucKhoe hssk = new HoSoSucKhoe();
            hssk.nguoiDungId = nguoiDung;
            hssk.hoTen = hoTen;
            hssk.ngaySinh = DateTime.Parse(ngaySinh);
            if (gioiTinh.Equals("Nam"))
            {
                hssk.gioiTinh = "Nam";
            }
            else
            {
                hssk.gioiTinh = "Nữ";
            }
            hssk.chieuCao = float.Parse(chieuCao);
            hssk.canNang = float.Parse(canNang);
            if (nhomMau.Equals("macDinh"))
            {
                hssk.nhomMau = "Mặc định";
            }
            else if (nhomMau.Equals("A"))
            {
                hssk.nhomMau = "A";
            }
            else if (nhomMau.Equals("B"))
            {
                hssk.nhomMau = "B";
            }
            else if (nhomMau.Equals("AB"))
            {
                hssk.nhomMau = "AB";
            }
            else
            {
                hssk.nhomMau = "O";
            }
            hssk.diUng = diUng;
            hssk.benhNen = benhNen;
            hssk.moiQuanHe = moiQuanHe;
            hssk.thuocDangDung = thuocDangDung;
            hssk.ghiChu = ghiChu;
            hssk.ngayTao = DateTime.Now;

            db.HoSoSucKhoes.Add(hssk);
            db.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            var data = db.HoSoSucKhoes
                .Where(hssk => hssk.id == id)
                .FirstOrDefault();

            return View(data);
        }

        [HttpPost]
        public ActionResult Edit(int id, string hoTen, string ngaySinh, string gioiTinh, string chieuCao, string canNang, string nhomMau, string diUng, string benhNen, string moiQuanHe, string thuocDangDung, string ghiChu)
        {
            var data = db.HoSoSucKhoes
                .Where(hs => hs.id == id)
                .FirstOrDefault();

            data.hoTen = hoTen;
            data.ngaySinh = DateTime.Parse(ngaySinh);
            if (gioiTinh.Equals("Nam"))
            {
                data.gioiTinh = "Nam";
            }
            else
            {
                data.gioiTinh = "Nữ";
            }
            data.chieuCao = float.Parse(chieuCao);
            data.canNang = float.Parse(canNang);
            if (nhomMau.Equals("macDinh"))
            {
                data.nhomMau = "Mặc định";
            }
            else if (nhomMau.Equals("A"))
            {
                data.nhomMau = "A";
            }
            else if (nhomMau.Equals("B"))
            {
                data.nhomMau = "B";
            }
            else if (nhomMau.Equals("AB"))
            {
                data.nhomMau = "AB";
            }
            else
            {
                data.nhomMau = "O";
            }
            data.diUng = diUng;
            data.benhNen = benhNen;
            data.moiQuanHe = moiQuanHe;
            data.thuocDangDung = thuocDangDung;
            data.ghiChu = ghiChu;
            data.ngayTao = DateTime.Now;

            db.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Delete(int id)
        {
            var data = db.HoSoSucKhoes.Where(hssk => hssk.id == id).FirstOrDefault();
            return View(data);
        }

        [HttpPost]
        public ActionResult Delete(int id_xoa_hssk, string option)
        {
            if (option.Equals("huy"))
            {
                return RedirectToAction("Index");
            }
            else
            {
                var data = db.HoSoSucKhoes.Where(hssk => hssk.id == id_xoa_hssk).FirstOrDefault();
                db.HoSoSucKhoes.Remove(data);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
        }
    }
}