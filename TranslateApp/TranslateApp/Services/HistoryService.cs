using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using TranslateApp.Data;
using TranslateApp.Models;

namespace TranslateApp.Services
{
    public static class HistoryService
    {
        public static void AddHistory(string sourceText, string translatedText, string sourceLang, string targetLang, string translationSource)
        {
            string query = @"INSERT INTO TranslationHistory (SourceText, TranslatedText, SourceLanguage, TargetLanguage, TranslationSource) 
                           VALUES (@source, @translated, @srcLang, @tgtLang, @tSource)";

            DatabaseHelper.ExecuteNonQuery(query,
                new SqlParameter("@source", sourceText),
                new SqlParameter("@translated", translatedText),
                new SqlParameter("@srcLang", sourceLang),
                new SqlParameter("@tgtLang", targetLang),
                new SqlParameter("@tSource", translationSource));
        }

        public static List<TranslationHistoryItem> GetAllHistory()
        {
            var results = new List<TranslationHistoryItem>();
            string query = "SELECT * FROM TranslationHistory ORDER BY CreatedDate DESC";
            DataTable dt = DatabaseHelper.ExecuteQuery(query);

            foreach (DataRow row in dt.Rows)
            {
                results.Add(new TranslationHistoryItem
                {
                    Id = Convert.ToInt32(row["Id"]),
                    SourceText = row["SourceText"].ToString(),
                    TranslatedText = row["TranslatedText"].ToString(),
                    SourceLanguage = row["SourceLanguage"].ToString(),
                    TargetLanguage = row["TargetLanguage"].ToString(),
                    TranslationSource = row["TranslationSource"].ToString(),
                    CreatedDate = Convert.ToDateTime(row["CreatedDate"])
                });
            }
            return results;
        }

        public static bool DeleteHistory(int id)
        {
            try
            {
                DatabaseHelper.ExecuteNonQuery("DELETE FROM TranslationHistory WHERE Id = @id", new SqlParameter("@id", id));
                return true;
            }
            catch { return false; }
        }

        public static bool ClearAllHistory()
        {
            try
            {
                DatabaseHelper.ExecuteNonQuery("DELETE FROM TranslationHistory");
                return true;
            }
            catch { return false; }
        }
    }
}