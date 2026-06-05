using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace TranslateApp.Services
{
    public static class TranslationService
    {
        private static readonly HttpClient _httpClient = new HttpClient();

        /// <summary>
        /// Dịch văn bản online sử dụng MyMemory API (miễn phí)
        /// </summary>
        public static async Task<string> TranslateOnlineAsync(string text, string fromLang, string toLang)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            try
            {
                string langPair = $"{fromLang}|{toLang}";
                string encodedText = Uri.EscapeDataString(text);
                string url = $"https://api.mymemory.translated.net/get?q={encodedText}&langpair={langPair}";

                HttpResponseMessage response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                string jsonResponse = await response.Content.ReadAsStringAsync();

                var serializer = new JavaScriptSerializer();
                dynamic result = serializer.Deserialize<dynamic>(jsonResponse);

                if (result != null && result.ContainsKey("responseData"))
                {
                    var responseData = result["responseData"];
                    if (responseData != null && responseData.ContainsKey("translatedText"))
                    {
                        return responseData["translatedText"]?.ToString() ?? text;
                    }
                }

                return text;
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi dịch online: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Phát hiện ngôn ngữ đơn giản dựa trên ký tự Unicode
        /// Tiếng Việt có các ký tự đặc biệt với dấu
        /// </summary>
        public static string DetectLanguage(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return "en";

            // Các ký tự đặc trưng tiếng Việt
            string vietnameseChars = "àáảãạăắằẳẵặâấầẩẫậèéẻẽẹêếềểễệìíỉĩịòóỏõọôốồổỗộơớờởỡợùúủũụưứừửữựỳýỷỹỵđ";
            string upperVietnameseChars = "ÀÁẢÃẠĂẮẰẲẴẶÂẤẦẨẪẬÈÉẺẼẸÊẾỀỂỄỆÌÍỈĨỊÒÓỎÕỌÔỐỒỔỖỘƠỚỜỞỠỢÙÚỦŨỤƯỨỪỬỮỰỲÝỶỸỴĐ";

            string allVietnamese = vietnameseChars + upperVietnameseChars;

            foreach (char c in text)
            {
                if (allVietnamese.IndexOf(c) >= 0)
                    return "vi";
            }

            return "en";
        }
    }
}