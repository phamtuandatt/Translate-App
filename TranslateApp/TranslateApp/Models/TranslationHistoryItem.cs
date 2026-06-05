using System;

namespace TranslateApp.Models
{
    public class TranslationHistoryItem
    {
        public int Id { get; set; }
        public string SourceText { get; set; }
        public string TranslatedText { get; set; }
        public string SourceLanguage { get; set; }
        public string TargetLanguage { get; set; }
        public string TranslationSource { get; set; }
        public DateTime CreatedDate { get; set; }

        public string LanguagePair
        {
            get
            {
                string src = SourceLanguage == "en" ? "Anh" : "Việt";
                string tgt = TargetLanguage == "en" ? "Anh" : "Việt";
                return $"{src} → {tgt}";
            }
        }
    }
}