using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using TranslateApp.Data;
using TranslateApp.Models;

namespace TranslateApp.Services
{
    public static class FavoriteService
    {
        public static bool AddFavorite(string sourceText, string translatedText, string sourceLang, string targetLang)
        {
            try
            {
                string query = @"INSERT INTO Favorites (SourceText, TranslatedText, SourceLanguage, TargetLanguage) 
                               VALUES (@source, @translated, @srcLang, @tgtLang)";

                DatabaseHelper.ExecuteNonQuery(query,
                    new SqlParameter("@source", sourceText),
                    new SqlParameter("@translated", translatedText),
                    new SqlParameter("@srcLang", sourceLang),
                    new SqlParameter("@tgtLang", targetLang));
                return true;
            }
            catch { return false; }
        }

        public static List<FavoriteItem> GetAllFavorites()
        {
            var results = new List<FavoriteItem>();
            string query = "SELECT * FROM Favorites ORDER BY CreatedDate DESC";
            DataTable dt = DatabaseHelper.ExecuteQuery(query);

            foreach (DataRow row in dt.Rows)
            {
                results.Add(new FavoriteItem
                {
                    Id = Convert.ToInt32(row["Id"]),
                    SourceText = row["SourceText"].ToString(),
                    TranslatedText = row["TranslatedText"].ToString(),
                    SourceLanguage = row["SourceLanguage"].ToString(),
                    TargetLanguage = row["TargetLanguage"].ToString(),
                    CreatedDate = Convert.ToDateTime(row["CreatedDate"])
                });
            }
            return results;
        }

        public static bool DeleteFavorite(int id)
        {
            try
            {
                DatabaseHelper.ExecuteNonQuery("DELETE FROM Favorites WHERE Id = @id", new SqlParameter("@id", id));
                return true;
            }
            catch { return false; }
        }

        public static bool ClearAllFavorites()
        {
            try
            {
                DatabaseHelper.ExecuteNonQuery("DELETE FROM Favorites");
                return true;
            }
            catch { return false; }
        }
    }
}