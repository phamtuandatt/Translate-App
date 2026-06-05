using System;

namespace TranslateApp.Models
{
    public class DictionaryEntry
    {
        public int Id { get; set; }
        public string EnglishWord { get; set; }
        public string VietnameseMeaning { get; set; }
        public string WordType { get; set; }
        public string Phonetic { get; set; }
        public string ExampleSentence { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsUserAdded { get; set; }

        public override string ToString()
        {
            string type = string.IsNullOrEmpty(WordType) ? "" : $" ({WordType})";
            return $"{EnglishWord}{type}: {VietnameseMeaning}";
        }
    }
}