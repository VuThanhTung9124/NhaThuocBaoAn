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
    public class ChatBotController : Controller
    {
        private NhaThuocBaoAnDb db = new NhaThuocBaoAnDb();
        private readonly string groqKey = "";

        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<JsonResult> SendMessage(string message)
        {
            try
            {
                var client = new HttpClient();
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + groqKey);

                // ✅ PROMPT MỚI: AI phân tích intent + tư vấn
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

                if (data == null || data.choices == null || data.choices.Count == 0)
                    return Json(new { success = false, raw = "AI lỗi: " + result });

                string text = (string)data.choices[0].message.content;

                // ✅ Clean JSON
                text = text.Trim();
                text = System.Text.RegularExpressions.Regex.Replace(text, @"```[a-zA-Z]*", "").Trim();
                text = text.Replace("```", "").Trim();

                int start = text.IndexOf('{');
                int end = text.LastIndexOf('}');
                if (start >= 0 && end > start)
                    text = text.Substring(start, end - start + 1);

                dynamic aiObj = JsonConvert.DeserializeObject(text);

                string loiKhuyen = (string)(aiObj.loiKhuyen ?? "Hãy tham khảo dược sĩ.");
                string intent = (string)(aiObj.intent ?? "ask");
                string searchText = (string)(aiObj.searchText ?? "");

                List<string> boostKeywords = new List<string>();
                if (aiObj.boost != null)
                {
                    foreach (var b in aiObj.boost)
                        boostKeywords.Add((string)b);
                }

                // ✅ Chỉ tìm sản phẩm khi intent = "search"
                if (intent == "search" && !string.IsNullOrWhiteSpace(searchText))
                {
                    var searchWords = searchText
                        .ToLower()
                        .Split(new[] { ' ', ',', '.', ';' }, StringSplitOptions.RemoveEmptyEntries);

                    var products = db.SanPhams
                        .Include("HinhAnhs")
                        .ToList()
                        .Select(sp => new
                        {
                            sp,
                            score = TinhDiemNangCao(sp, searchWords, boostKeywords)
                        })
                        .Where(x => x.score > 0) // ✅ Lọc bỏ sản phẩm không liên quan
                        .OrderByDescending(x => x.score)
                        .Take(4)
                        .Select(x => x.sp)
                        .ToList();

                    var ketQua = products.Select(sp => new
                    {
                        id = sp.id,
                        ten = sp.tenSanPham,
                        gia = sp.giaCoBan,
                        anh = sp.HinhAnhs.FirstOrDefault()?.duongDan
                    });

                    return Json(new
                    {
                        success = true,
                        intent = "search",
                        loiKhuyen = loiKhuyen,
                        data = ketQua
                    }, JsonRequestBehavior.AllowGet);
                }

                // ✅ intent = "ask" → chỉ trả lời, không gợi ý sản phẩm
                return Json(new
                {
                    success = true,
                    intent = "ask",
                    loiKhuyen = loiKhuyen,
                    data = (object)null
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, raw = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // ✅ Hàm chấm điểm — lọc sản phẩm không liên quan (score = 0)
        private int TinhDiemNangCao(SanPham sp, string[] searchWords, List<string> boost)
        {
            int score = 0;

            string ten = (sp.tenSanPham ?? "").ToLower();
            string moTa = (sp.moTa ?? "").ToLower();

            foreach (var word in searchWords)
            {
                if (ten.Contains(word)) score += 3;
                if (moTa.Contains(word)) score += 2;
            }

            foreach (var b in boost)
            {
                var kw = b.ToLower();
                if (ten.Contains(kw)) score += 10;
                if (moTa.Contains(kw)) score += 6;
            }

            return score;
        }

    }


}