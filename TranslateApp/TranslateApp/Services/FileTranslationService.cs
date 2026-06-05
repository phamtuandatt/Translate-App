using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace TranslateApp.Services
{
    public static class FileTranslationService
    {
        /// <summary>
        /// Đọc nội dung file TXT
        /// </summary>
        public static string ReadTextFile(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("Không tìm thấy file.", filePath);

            return File.ReadAllText(filePath, Encoding.UTF8);
        }

        /// <summary>
        /// Lưu nội dung đã dịch ra file TXT
        /// </summary>
        public static void SaveTextFile(string filePath, string content)
        {
            File.WriteAllText(filePath, content, Encoding.UTF8);
        }

        /// <summary>
        /// Dịch nội dung file
        /// </summary>
        public static async Task<string> TranslateFileContentAsync(string content, string fromLang, string toLang)
        {
            if (string.IsNullOrWhiteSpace(content))
                return string.Empty;

            // Chia nội dung thành các đoạn nhỏ (API giới hạn ký tự)
            const int maxChunkSize = 450;
            var result = new StringBuilder();

            string[] paragraphs = content.Split(new[] { "\r\n\r\n", "\n\n" }, StringSplitOptions.None);

            foreach (string paragraph in paragraphs)
            {
                if (string.IsNullOrWhiteSpace(paragraph))
                {
                    result.AppendLine();
                    continue;
                }

                if (paragraph.Length <= maxChunkSize)
                {
                    string translated = await TranslationService.TranslateOnlineAsync(paragraph, fromLang, toLang);
                    result.AppendLine(translated);
                }
                else
                {
                    // Chia đoạn dài thành câu
                    string[] sentences = paragraph.Split(new[] { ". ", "! ", "? " }, StringSplitOptions.None);
                    var chunk = new StringBuilder();

                    foreach (string sentence in sentences)
                    {
                        if (chunk.Length + sentence.Length > maxChunkSize)
                        {
                            if (chunk.Length > 0)
                            {
                                string translated = await TranslationService.TranslateOnlineAsync(chunk.ToString(), fromLang, toLang);
                                result.Append(translated);
                                chunk.Clear();
                            }
                        }
                        if (chunk.Length > 0) chunk.Append(". ");
                        chunk.Append(sentence);
                    }

                    if (chunk.Length > 0)
                    {
                        string translated = await TranslationService.TranslateOnlineAsync(chunk.ToString(), fromLang, toLang);
                        result.AppendLine(translated);
                    }
                }

                result.AppendLine();
            }

            return result.ToString().TrimEnd();
        }

        /// <summary>
        /// Kiểm tra loại file có được hỗ trợ không
        /// </summary>
        public static bool IsSupportedFile(string filePath)
        {
            string ext = Path.GetExtension(filePath).ToLower();
            return ext == ".txt";
        }
    }
}