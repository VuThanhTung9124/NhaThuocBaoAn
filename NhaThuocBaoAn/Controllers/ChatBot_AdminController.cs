using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using Newtonsoft.Json;
using NhaThuocBaoAn.Models;

namespace NhaThuocBaoAn.Controllers
{
    public class ChatBot_AdminController : Controller
    {
        private NhaThuocBaoAnDb db = new NhaThuocBaoAnDb();
        private readonly string groqKey = "";

        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<JsonResult> Ask(string message)
        {
            try
            {
                var client = new HttpClient();
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + groqKey);

                // 🔥 PROMPT CHẶN AI BỊA
                var requestBody = new
                {
                    model = "llama-3.1-8b-instant",
                    messages = new[]
                    {
                        new {
                            role = "system",
                            content =
                                "Bạn là dược sĩ tư vấn cho nhà thuốc. Nhiệm vụ:\n" +
                                "1. Phân tích câu hỏi để xác định người dùng đang HỎI hay đang TÌM MUA sản phẩm.\n" +
                                "2. Đưa ra lời khuyên/giải thích ngắn gọn, dễ hiểu.\n" +
                                "3. Nếu người dùng cần sản phẩm cụ thể, tạo từ khóa tìm kiếm.\n\n" +

                                "Quy tắc xác định intent:\n" +
                                "- intent = \"search\": người dùng hỏi MUA thuốc/sản phẩm, hỏi CÓ BÁN không, hỏi tên thuốc cụ thể, " +
                                "  cần điều trị triệu chứng rõ ràng (đau đầu, ho, sốt...), muốn GỢI Ý sản phẩm.\n" +
                                "- intent = \"ask\": câu hỏi kiến thức/thông tin (thuốc X là gì, tác dụng phụ, cách dùng chung chung, " +
                                "  hỏi về bệnh, hỏi liều lượng đã có thuốc rồi), chào hỏi, hội thoại thông thường.\n\n" +

                                "Trả về JSON DUY NHẤT, không thêm text ngoài JSON:\n" +
                                "{\n" +
                                "  \"loiKhuyen\": \"...\",\n" +
                                "  \"intent\": \"search\" hoặc \"ask\",\n" +
                                "  \"searchText\": \"...\" (chỉ điền nếu intent = search, còn lại để \"\"),\n" +
                                "  \"boost\": [\"...\"] (chỉ điền nếu intent = search, còn lại để [])\n" +
                                "}"
                        },
                        new {
                            role = "user",
                            content = message
                        }
                    }
                };

                var json = JsonConvert.SerializeObject(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync("https://api.groq.com/openai/v1/chat/completions", content);
                var result = await response.Content.ReadAsStringAsync();

                dynamic data = JsonConvert.DeserializeObject(result);
                string text = (string)data.choices[0].message.content;

                // clean JSON
                text = text.Trim();
                text = System.Text.RegularExpressions.Regex.Replace(text, @"```[a-zA-Z]*", "").Trim();
                text = text.Replace("```", "").Trim();

                int start = text.IndexOf('{');
                int end = text.LastIndexOf('}');
                if (start >= 0 && end > start)
                    text = text.Substring(start, end - start + 1);

                dynamic aiObj = JsonConvert.DeserializeObject(text);

                string reply = (string)(aiObj.reply ?? "");
                string intent = (string)(aiObj.intent ?? "analysis");
                string searchText = (string)(aiObj.searchText ?? "");

                // =========================================
                // 🔥 XỬ LÝ DỮ LIỆU THẬT (QUAN TRỌNG NHẤT)
                // =========================================

                if (intent == "statistic")
                {
                    // 👉 Tổng sản phẩm
                    if (searchText.Contains("sản phẩm"))
                    {
                        int total = db.SanPhams.Count();

                        return Json(new
                        {
                            success = true,
                            reply = $"Tổng sản phẩm hiện có: {total}\n\n→ Đây là toàn bộ sản phẩm đang được quản lý trong hệ thống."
                        });
                    }

                    // 👉 Tổng khách hàng
                    if (searchText.Contains("khách"))
                    {
                        int total = db.NguoiDungs.Count();

                        return Json(new
                        {
                            success = true,
                            reply = $"Tổng khách hàng: {total}\n\n→ Đây là số tài khoản đã đăng ký."
                        });
                    }

                    // 👉 Doanh thu hôm nay
                    if (searchText.Contains("doanh thu"))
                    {
                        var today = DateTime.Today;

                        decimal revenue = db.DonHangs
                            .Where(x => x.ngayDat >= today)
                            .Sum(x => (decimal?)x.tongTien) ?? 0;

                        return Json(new
                        {
                            success = true,
                            reply = $"Doanh thu hôm nay: {revenue:N0} VNĐ\n\n→ Dữ liệu lấy trực tiếp từ đơn hàng."
                        });
                    }

                    // 👉 Sản phẩm bán chạy
                    if (searchText.Contains("bán chạy"))
                    {
                        var top = db.DonHangChiTiets
                            .GroupBy(x => x.sanPhamChiTietId)
                            .Select(g => new
                            {
                                id = g.Key,
                                total = g.Sum(x => x.soLuong)
                            })
                            .OrderByDescending(x => x.total)
                            .FirstOrDefault();

                        if (top != null)
                        {
                            return Json(new
                            {
                                success = true,
                                reply = $"Sản phẩm bán chạy nhất có ID: {top.id}\n\n→ Tổng số lượng bán: {top.total}"
                            });
                        }
                    }
                }

                // =========================================

                return Json(new
                {
                    success = true,
                    reply = reply
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, raw = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}