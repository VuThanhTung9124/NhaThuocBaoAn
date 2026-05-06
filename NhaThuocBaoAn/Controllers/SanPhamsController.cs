using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Newtonsoft.Json;
using NhaThuocBaoAn.Models;

namespace NhaThuocBaoAn.Controllers
{
    public class SanPhamsController : Controller
    {
        private NhaThuocBaoAnDb db = new NhaThuocBaoAnDb();

        public ActionResult XemSanPham(int trang = 1)
        {
            var tatCa = db.SanPhams
                .Include(sp => sp.HinhAnhs)
                .Include(sp => sp.LoaiSanPham)
                .ToList();

            int tongSoTrang = Math.Max(1, (int)Math.Ceiling((double)tatCa.Count / 12));
            var data = tatCa.Skip((trang - 1) * 12).Take(12).ToList();

            ViewBag.SoLuongSanPham = tatCa.Count();
            ViewBag.TrangHienTai = trang;
            ViewBag.TongSoTrang = tongSoTrang;
            ViewBag.UrlPhanTrang = "/SanPhams/XemSanPham?trang=";

            Session["DanhMuc"] = db.DanhMucs.ToList();
            Session["ThuongHieu"] = db.ThuongHieux.ToList();

            return View(data);
        }

        public ActionResult TrangChu()
        {
            var data = db.SanPhams
    .Include(sp => sp.HinhAnhs)
    .Include(sp => sp.LoaiSanPham)
    .OrderByDescending(sp => sp.SanPhamChiTiets
        .SelectMany(spct => spct.DonHangChiTiets)
        .Sum(dhct => dhct.soLuong))
    .Take(8)
    .ToList();

            ViewBag.SanPhamBanChay = data;
            if (Session["UserID"] != null)
            {
                var taiKhoan = (int)Session["UserID"];
                var data_soLuongDonHang = db.DonHangs.Where(dh => dh.nguoiDungId == taiKhoan).Count();
                var data_soLuongGioHang = db.GioHangs.Where(gh => gh.nguoiDungId == taiKhoan).Count();
                Session["SoLuongDonHang"] = data_soLuongDonHang;
                Session["SoLuongGioHang"] = data_soLuongGioHang;
            }


            ViewBag.LoaiSanPham = db.LoaiSanPhams.ToList();
            ViewBag.DanhSachThuongHieu = db.ThuongHieux.ToList();


            return View();
        }

        [HttpGet]
        public ActionResult DanhChoKhachHang(string option)
        {
            var data = db.SanPhams
                .Include(sp => sp.HinhAnhs)
                .Include(sp => sp.LoaiSanPham)
                .OrderByDescending(sp => sp.SanPhamChiTiets
                    .SelectMany(spct => spct.DonHangChiTiets)
                    .Sum(dhct => dhct.soLuong))
                .Take(8)
                .ToList();

            ViewBag.SanPhamBanChay = data;
            ViewBag.LoaiSanPham = db.LoaiSanPhams.ToList();
            ViewBag.DanhSachThuongHieu = db.ThuongHieux.ToList();
            //ViewBag.MaGiamGia = db.MaGiamGias.ToList();

            if (!string.IsNullOrEmpty(option))
            {
                switch (option)
                {
                    case "lien_he":
                        ViewBag.LienHe = true;
                        break;
                    case "tu_van":
                        ViewBag.TuVan = true;
                        break;
                    case "tra_cuu":
                        ViewBag.TraCuu = true;
                        break;
                    case "chi_tieu":
                        ViewBag.ChiTieu = true;
                        break;
                    case "thong_bao":
                        ViewBag.ThongBao = db.MaGiamGias.ToList();
                        break;
                    case "huy":
                        return View("TrangChu");
                        break;
                }
            }
            return View("TrangChu");
        }

        public ActionResult TimKiem(string timKiemSanPham, int trang = 1)
        {
            var tatCa = db.SanPhams
                .Where(tk => tk.tenSanPham.Contains(timKiemSanPham))
                .Include(ha => ha.HinhAnhs)
                .Include(ha => ha.LoaiSanPham)
                .ToList();

            int tongSoTrang = Math.Max(1, (int)Math.Ceiling((double)tatCa.Count / 12));
            if (trang < 1) trang = 1;
            if (trang > tongSoTrang) trang = tongSoTrang;

            var data = tatCa.Skip((trang - 1) * 12).Take(12).ToList();

            ViewBag.TenSanPhamTimKiem = timKiemSanPham;
            ViewBag.LoaiSanPham = db.LoaiSanPhams.ToList();
            ViewBag.DanhSachThuongHieu = db.ThuongHieux.ToList();
            ViewBag.SoLuongSanPham = tatCa.Count;
            ViewBag.TrangHienTai = trang;
            ViewBag.TongSoTrang = tongSoTrang;
            ViewBag.UrlPhanTrang = $"/SanPhams/TimKiem?timKiemSanPham={timKiemSanPham}&trang=";

            Session["DanhMuc"] = db.DanhMucs.ToList();
            Session["ThuongHieu"] = db.ThuongHieux.ToList();

            return View("XemSanPham", data);
        }


        //public ActionResult LocGia(string batDau, string ketThuc, string khoangGia)
        //{

        //    decimal batdau;
        //    decimal ketthuc;


        //    if (!string.IsNullOrEmpty(batDau))
        //    {
        //        batdau = decimal.Parse(batDau);
        //    }
        //    else
        //    {
        //        batdau = 0;
        //    }
        //    if (!string.IsNullOrEmpty(ketThuc))
        //    {
        //        ketthuc = decimal.Parse(ketThuc);
        //    }
        //    else
        //    {
        //        var tienMax = db.SanPhams
        //            .OrderByDescending(sp => sp.giaCoBan)

        //            .FirstOrDefault();
        //        ketthuc = tienMax.giaCoBan ?? 0;
        //    }

        //    if (!string.IsNullOrEmpty(khoangGia))
        //    {
        //        if (khoangGia.Equals("thap"))
        //        {
        //            batdau = 0;
        //            ketthuc = 100000;
        //        }
        //        if (khoangGia.Equals("trungBinh"))
        //        {
        //            batdau = 100000;
        //            ketthuc = 500000;
        //        }
        //        if (khoangGia.Equals("cao"))
        //        {
        //            batdau = 500000;
        //            var tienMax = db.SanPhams
        //                .OrderByDescending(sp => sp.giaCoBan)

        //                .FirstOrDefault();
        //            ketthuc = tienMax.giaCoBan ?? 0;
        //        }
        //    }


        //    ViewBag.BatDau = batdau.ToString("#,##0").Replace(",", ".");
        //    ViewBag.KetThuc = ketthuc.ToString("#,##0").Replace(",", ".");
        //    ViewBag.KhoangGia = khoangGia;



        //    var data = db.SanPhams
        //        .Where(sp => sp.giaCoBan >= batdau && sp.giaCoBan <= ketthuc)
        //        .ToList();
        //    ViewBag.SoLuongSanPham = data.Count();
        //    //Lọc danh mục 
        //    var data_danhMuc = db.DanhMucs.ToList();
        //    Session["DanhMuc"] = data_danhMuc;

        //    //Lọc thương hiệu
        //    var data_thuongHieuok = db.ThuongHieux.ToList();
        //    Session["ThuongHieu"] = data_thuongHieuok;

        //    return View("XemSanPham", data);
        //}

       
        public ActionResult XemChiTiet(int id)
        {
            List<int> danhMucID = new List<int> { 1, 2, 4 };

            var canhBao = db.SanPhams
                .Where(sp => sp.id == id && danhMucID.Contains(sp.LoaiSanPham.DanhMuc.id))
                .FirstOrDefault();

            if(canhBao != null)
            {
                ViewBag.CanhBao = true;
            }

            
            var data = db.SanPhams
                .Where(kt => kt.id == id)
                .Include(ha => ha.HinhAnhs)
                .Include(th => th.ThuongHieu)
                .Include(dvt => dvt.DonViTinh)
                .FirstOrDefault();
            var data_SoLuongBan = db.DonHangChiTiets
                .Where(dhct => dhct.SanPhamChiTiet.SanPham.id == id)
                .Sum(x => x.soLuong);

            if (data_SoLuongBan == null)
            {
                TempData["SoLuongBan"] = 0;
            }
            else
            {
                TempData["SoLuongBan"] = data_SoLuongBan;
            }



            var data_size = db.Sizes
                .Where(sz => sz.donViTinhId == data.DonViTinh.id)
                .ToList();
            ViewBag.DonViTinh = data_size;

            var danh_muc_id_can_tim = data.LoaiSanPham.DanhMuc.id;



            var data_ramdom = db.SanPhams
                .Include(ha => ha.HinhAnhs)
            .OrderBy(x => Guid.NewGuid())
            .Where(rd => rd.LoaiSanPham.DanhMuc.id == danh_muc_id_can_tim)
            .Take(4)
            .ToList();
            ViewBag.Ramdom = data_ramdom;

            var donViTinhCuaSanPham = data.DonViTinh.id;
            var sizeDonViTinh = db.Sizes.Where(sz => sz.donViTinhId == donViTinhCuaSanPham).Select(s => s.id).ToList();

            var data_sanPhamChiTiet = db.SanPhamChiTiets
                .Where(ct => ct.sanPhamId == id)
                .Any();

            if (!data_sanPhamChiTiet)
            {
                int heSo = 1;
                foreach (var item_sizeID in sizeDonViTinh)
                {
                    SanPhamChiTiet spct = new SanPhamChiTiet();
                    spct.sanPhamId = id;
                    spct.sizeId = item_sizeID;
                    spct.gia = data.giaCoBan * heSo;
                    spct.soLuongTon = 100;
                    heSo++;
                    db.SanPhamChiTiets.Add(spct);
                    db.SaveChanges();

                }
            }

            return View(data);
        }


        //     public ActionResult LocThuongHieu(int id)
        //     {
        //         var data_thuongHieu = db.SanPhams
        //             .Where(sp => sp.thuongHieuId == id)
        //             .Include(ha => ha.HinhAnhs)
        //             .ToList();
        //         ViewBag.ThuongHieuDaChon = id;
        //         ViewBag.DanhMuc = db.DanhMucs.ToList();

        //         ViewBag.SoLuongSanPham = data_thuongHieu.Count();
        //         //Lọc danh mục 
        //         var data_danhMuc = db.DanhMucs.ToList();
        //         Session["DanhMuc"] = data_danhMuc;

        //         //Lọc thương hiệu
        //         var data_thuongHieuok = db.ThuongHieux.ToList();
        //         Session["ThuongHieu"] = data_thuongHieuok;


        //         return View("XemSanPham", data_thuongHieu);
        //     }

        //     [HttpPost]
        //     public ActionResult LocDanhMuc(int chonDanhMuc)
        //     {
        //         if (chonDanhMuc == 0)
        //         {
        //             var data = db.SanPhams
        //             .ToList();
        //             ViewBag.SoLuongSanPham = data.Count();
        //             ViewBag.DanhMucDaChon = chonDanhMuc;
        //             //Lọc danh mục 
        //             var data_danhMuc = db.DanhMucs.ToList();
        //             Session["DanhMuc"] = data_danhMuc;

        //             //Lọc thương hiệu
        //             var data_thuongHieu = db.ThuongHieux.ToList();
        //             Session["ThuongHieu"] = data_thuongHieu;

        //             return View("XemSanPham", data);

        //         }
        //         else
        //         {
        //             var data = db.SanPhams
        //                             .Where(sp => sp.LoaiSanPham.DanhMuc.id == chonDanhMuc)
        //                             .ToList();
        //             ViewBag.SoLuongSanPham = data.Count();
        //             ViewBag.DanhMucDaChon = chonDanhMuc;
        //             //Lọc danh mục 
        //             var data_danhMuc = db.DanhMucs.ToList();
        //             Session["DanhMuc"] = data_danhMuc;

        //             //Lọc thương hiệu
        //             var data_thuongHieu = db.ThuongHieux.ToList();
        //             Session["ThuongHieu"] = data_thuongHieu;
        //             return View("XemSanPham", data);
        //         }



        //     }

        //     [HttpPost]
        //     public ActionResult SapXep(string chonSapXep)
        //     {
        //         ViewBag.SapXepDaChon = chonSapXep;
        //         Session["DanhMuc"] = db.DanhMucs.ToList();
        //         Session["ThuongHieu"] = db.ThuongHieux.ToList();

        //         if (chonSapXep.Equals("macDinh"))
        //         {
        //             var data = db.SanPhams.ToList();
        //             return View("XemSanPham", data);
        //         }
        //         else if (chonSapXep.Equals("tangDan"))
        //         {
        //             var data = db.SanPhams
        //                 .OrderBy(sp => sp.giaCoBan)
        //                 .ToList();
        //             return View("XemSanPham", data);
        //         }
        //         else if (chonSapXep.Equals("giamDan"))
        //         {
        //             var data = db.SanPhams
        //                 .OrderByDescending(sp => sp.giaCoBan)
        //                 .ToList();
        //             return View("XemSanPham", data);
        //         }
        //         else if (chonSapXep.Equals("sanPhamMoi"))
        //         {
        //             var data = db.SanPhams
        //                 .OrderByDescending(sp => sp.id)
        //                 .ToList();
        //             return View("XemSanPham", data);
        //         }
        //         else
        //         {
        //             var data = db.SanPhams
        //.Include(sp => sp.HinhAnhs)
        //.Include(sp => sp.LoaiSanPham)
        //.OrderByDescending(sp => sp.SanPhamChiTiets
        //    .SelectMany(spct => spct.DonHangChiTiets)
        //    .Sum(dhct => dhct.soLuong))
        //.ToList();
        //             return View("XemSanPham", data);
        //         }

        //     }

        // Lưu bộ lọc khi POST
        [HttpPost]
        public ActionResult LocSanPham(int chonDanhMuc = 0, int id = 0, string batDau = null,
                                 string ketThuc = null, string khoangGia = null, string sapXep = null)
        {
            // Lưu bộ lọc vào Session
            Session["loc_chonDanhMuc"] = chonDanhMuc;
            Session["loc_id"] = id;
            Session["loc_batDau"] = batDau;
            Session["loc_ketThuc"] = ketThuc;
            Session["loc_khoangGia"] = khoangGia;
            Session["loc_sapXep"] = sapXep ?? "macDinh";

            return RedirectToAction("LocSanPham", new { trang = 1 });
        }


        [HttpGet]
        public ActionResult LocSanPham(int trang = 1)
        {
            int chonDanhMuc = (int)(Session["loc_chonDanhMuc"] ?? 0);
            int id = (int)(Session["loc_id"] ?? 0);
            string batDau = Session["loc_batDau"] as string;
            string ketThuc = Session["loc_ketThuc"] as string;
            string khoangGia = Session["loc_khoangGia"] as string;
            string sapXep = Session["loc_sapXep"] as string;

            var query = db.SanPhams
                .Include(sp => sp.HinhAnhs)
                .Include(sp => sp.LoaiSanPham)
                .Include(sp => sp.SanPhamChiTiets.Select(spct => spct.DonHangChiTiets))
                .AsQueryable();

            if (chonDanhMuc != 0)
                query = query.Where(sp => sp.LoaiSanPham.DanhMuc.id == chonDanhMuc);
            if (id != 0)
                query = query.Where(sp => sp.thuongHieuId == id);
            if (!string.IsNullOrEmpty(batDau))
            {
                decimal bd = decimal.Parse(batDau.Replace(".", ""));
                query = query.Where(sp => sp.giaCoBan >= bd);
            }
            if (!string.IsNullOrEmpty(ketThuc))
            {
                decimal kt = decimal.Parse(ketThuc.Replace(".", ""));
                query = query.Where(sp => sp.giaCoBan <= kt);
            }
            switch (sapXep)
            {
                case "tangDan": query = query.OrderBy(sp => sp.giaCoBan); break;
                case "giamDan": query = query.OrderByDescending(sp => sp.giaCoBan); break;
                case "sanPhamMoi": query = query.OrderByDescending(sp => sp.id); break;
                case "banChayNhat":
                    query = query.OrderByDescending(sp => sp.SanPhamChiTiets
                        .SelectMany(spct => spct.DonHangChiTiets)
                        .Sum(dhct => dhct.soLuong)); break;
            }

            var tatCa = query.ToList();
            int tongSoTrang = Math.Max(1, (int)Math.Ceiling((double)tatCa.Count / 12));
            if (trang < 1) trang = 1;
            if (trang > tongSoTrang) trang = tongSoTrang;

            var data = tatCa.Skip((trang - 1) * 12).Take(12).ToList();

            ViewBag.DanhMucDaChon = chonDanhMuc;
            ViewBag.ThuongHieuDaChon = id;
            ViewBag.BatDau = batDau;
            ViewBag.KetThuc = ketThuc;
            ViewBag.KhoangGia = khoangGia;
            ViewBag.SapXepDaChon = sapXep ?? "macDinh";
            ViewBag.SoLuongSanPham = tatCa.Count;
            ViewBag.TrangHienTai = trang;
            ViewBag.TongSoTrang = tongSoTrang;
            ViewBag.UrlPhanTrang = "/SanPhams/LocSanPham?trang=";

            Session["DanhMuc"] = db.DanhMucs.ToList();
            Session["ThuongHieu"] = db.ThuongHieux.ToList();

            return View("XemSanPham", data);
        }




// Thêm action này vào class SanPhamsController
public async Task<JsonResult> LayThongTinThoiTiet()
    {
        try
        {
            var httpClient = new HttpClient();

            // ✅ Bước 1: Lấy thời tiết Ninh Bình từ OpenWeatherMap (free)
            // Đăng ký tại: https://openweathermap.org/api → lấy API key miễn phí
            string weatherKey = ""; // <-- thay key của bạn vào đây
            string city = "Ninh Binh,VN";

            var weatherUrl = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={weatherKey}&units=metric&lang=vi";
            var weatherResp = await httpClient.GetStringAsync(weatherUrl);
            dynamic weatherData = JsonConvert.DeserializeObject(weatherResp);

            double nhietDo = (double)(weatherData.main.temp);
            double doAm = (double)(weatherData.main.humidity);
            string moTaThoiTiet = (string)(weatherData.weather[0].description);

            // ✅ Bước 2: AI phân tích thời tiết → từ khóa sản phẩm + lời khuyên
            string groqKey = "";
            httpClient.DefaultRequestHeaders.Clear();
            httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + groqKey);

            var aiRequest = new
            {
                model = "llama-3.1-8b-instant",
                messages = new[]
                {
                new {
                    role = "system",
                    content =
                        "Bạn là dược sĩ. Dựa vào thông tin thời tiết, hãy:\n" +
                        "1. Phân tích nguy cơ bệnh có thể xảy ra\n" +
                        "2. Đưa ra lời khuyên sức khỏe ngắn gọn\n" +
                        "3. Liệt kê từ khóa tìm kiếm sản phẩm phù hợp\n\n" +
                        "Trả JSON DUY NHẤT:\n" +
                        "{\n" +
                        "  \"loiKhuyen\": \"...\",\n" +
                        "  \"mamBenh\": \"...\",\n" +
                        "  \"tuKhoa\": [\"từ khóa 1\", \"từ khóa 2\", \"...\"]\n" +
                        "}"
                },
                new {
                    role = "user",
                    content = $"Thời tiết hiện tại: {moTaThoiTiet}, nhiệt độ {nhietDo}°C, độ ẩm {doAm}%"
                }
            }
            };

            var aiJson = JsonConvert.SerializeObject(aiRequest);
            var aiContent = new StringContent(aiJson, Encoding.UTF8, "application/json");
            var aiResp = await httpClient.PostAsync("https://api.groq.com/openai/v1/chat/completions", aiContent);
            var aiResult = await aiResp.Content.ReadAsStringAsync();

            dynamic aiData = JsonConvert.DeserializeObject(aiResult);
            string aiText = (string)aiData.choices[0].message.content;

            // Clean JSON
            aiText = aiText.Trim();
            aiText = System.Text.RegularExpressions.Regex.Replace(aiText, @"```[a-zA-Z]*", "").Trim();
            aiText = aiText.Replace("```", "").Trim();
            int s = aiText.IndexOf('{'), e = aiText.LastIndexOf('}');
            if (s >= 0 && e > s) aiText = aiText.Substring(s, e - s + 1);

            dynamic aiObj = JsonConvert.DeserializeObject(aiText);
            string loiKhuyen = (string)(aiObj.loiKhuyen ?? "");
            string mamBenh = (string)(aiObj.mamBenh ?? "");

            var tuKhoa = new List<string>();
            if (aiObj.tuKhoa != null)
                foreach (var kw in aiObj.tuKhoa)
                    tuKhoa.Add(((string)kw).ToLower());

            // ✅ Bước 3: Tìm sản phẩm phù hợp theo từ khóa AI
            var tatCaSanPham = db.SanPhams
                .Include("HinhAnhs")
                .Include("LoaiSanPham")
                .ToList();

            var sanPhamPhuHop = tatCaSanPham
                .Select(sp => new
                {
                    sp,
                    diem = TinhDiemThoiTiet(sp, tuKhoa)
                })
                .Where(x => x.diem > 0)
                .OrderByDescending(x => x.diem)
                .Take(8)
                .Select(x => new
                {
                    id = x.sp.id,
                    ten = x.sp.tenSanPham,
                    gia = x.sp.giaCoBan,
                    loai = x.sp.LoaiSanPham != null ? x.sp.LoaiSanPham.tenLoai : "",
                    anh = x.sp.HinhAnhs.FirstOrDefault() != null
                          ? x.sp.HinhAnhs.FirstOrDefault().duongDan
                          : ""
                })
                .ToList();

            return Json(new
            {
                success = true,
                nhietDo = nhietDo,
                doAm = doAm,
                moTa = moTaThoiTiet,
                loiKhuyen = loiKhuyen,
                mamBenh = mamBenh,
                sanPhams = sanPhamPhuHop
            }, JsonRequestBehavior.AllowGet);
        }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message,
                    inner = ex.InnerException?.Message,
                    stack = ex.StackTrace
                }, JsonRequestBehavior.AllowGet);
            }
        }

    // Hàm chấm điểm sản phẩm theo từ khóa thời tiết
    private int TinhDiemThoiTiet(SanPham sp, List<string> tuKhoa)
    {
        int diem = 0;
        string ten = (sp.tenSanPham ?? "").ToLower();
        string moTa = (sp.moTa ?? "").ToLower();
        string tp = (sp.thanhPhan ?? "").ToLower();

        foreach (var kw in tuKhoa)
        {
            if (ten.Contains(kw)) diem += 10;
            if (moTa.Contains(kw)) diem += 5;
            if (tp.Contains(kw)) diem += 3;
        }
        return diem;
    }



}
}
