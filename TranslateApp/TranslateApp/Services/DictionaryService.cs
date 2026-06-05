using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using TranslateApp.Data;
using TranslateApp.Models;

namespace TranslateApp.Services
{
    public static class DictionaryService
    {
        /// <summary>
        /// Tìm kiếm từ trong từ điển offline (Anh → Việt)
        /// </summary>
        public static List<DictionaryEntry> SearchEnglishWord(string word)
        {
            var results = new List<DictionaryEntry>();
            string query = @"SELECT * FROM Dictionary 
                           WHERE EnglishWord LIKE @word 
                           ORDER BY 
                             CASE WHEN EnglishWord = @exactWord THEN 0 ELSE 1 END,
                             EnglishWord";

            DataTable dt = DatabaseHelper.ExecuteQuery(query,
                new SqlParameter("@word", "%" + word.Trim().ToLower() + "%"),
                new SqlParameter("@exactWord", word.Trim().ToLower()));

            foreach (DataRow row in dt.Rows)
            {
                results.Add(MapToEntry(row));
            }
            return results;
        }

        /// <summary>
        /// Tìm kiếm từ trong từ điển offline (Việt → Anh)
        /// </summary>
        public static List<DictionaryEntry> SearchVietnameseWord(string word)
        {
            var results = new List<DictionaryEntry>();
            string query = @"SELECT * FROM Dictionary 
                           WHERE VietnameseMeaning LIKE @word 
                           ORDER BY EnglishWord";

            DataTable dt = DatabaseHelper.ExecuteQuery(query,
                new SqlParameter("@word", "%" + word.Trim().ToLower() + "%"));

            foreach (DataRow row in dt.Rows)
            {
                results.Add(MapToEntry(row));
            }
            return results;
        }

        /// <summary>
        /// Tìm chính xác từ tiếng Anh
        /// </summary>
        public static DictionaryEntry FindExactEnglishWord(string word)
        {
            string query = "SELECT TOP 1 * FROM Dictionary WHERE LOWER(EnglishWord) = @word";
            DataTable dt = DatabaseHelper.ExecuteQuery(query,
                new SqlParameter("@word", word.Trim().ToLower()));

            if (dt.Rows.Count > 0)
                return MapToEntry(dt.Rows[0]);

            return null;
        }

        /// <summary>
        /// Gợi ý từ khi gõ (autocomplete)
        /// </summary>
        public static List<string> GetSuggestions(string prefix, int maxResults = 10)
        {
            var suggestions = new List<string>();
            if (string.IsNullOrWhiteSpace(prefix)) return suggestions;

            string query = @"SELECT TOP (@max) EnglishWord FROM Dictionary 
                           WHERE EnglishWord LIKE @prefix 
                           ORDER BY EnglishWord";

            DataTable dt = DatabaseHelper.ExecuteQuery(query,
                new SqlParameter("@max", maxResults),
                new SqlParameter("@prefix", prefix.Trim().ToLower() + "%"));

            foreach (DataRow row in dt.Rows)
            {
                suggestions.Add(row["EnglishWord"].ToString());
            }
            return suggestions;
        }

        /// <summary>
        /// Thêm từ mới vào từ điển (user-defined)
        /// </summary>
        public static bool AddWord(DictionaryEntry entry)
        {
            try
            {
                string query = @"INSERT INTO Dictionary (EnglishWord, VietnameseMeaning, WordType, Phonetic, ExampleSentence, IsUserAdded) 
                               VALUES (@english, @vietnamese, @wordType, @phonetic, @example, 1)";

                DatabaseHelper.ExecuteNonQuery(query,
                    new SqlParameter("@english", entry.EnglishWord.Trim().ToLower()),
                    new SqlParameter("@vietnamese", entry.VietnameseMeaning),
                    new SqlParameter("@wordType", (object)entry.WordType ?? DBNull.Value),
                    new SqlParameter("@phonetic", (object)entry.Phonetic ?? DBNull.Value),
                    new SqlParameter("@example", (object)entry.ExampleSentence ?? DBNull.Value));

                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Cập nhật từ trong từ điển
        /// </summary>
        public static bool UpdateWord(DictionaryEntry entry)
        {
            try
            {
                string query = @"UPDATE Dictionary SET 
                               EnglishWord = @english, 
                               VietnameseMeaning = @vietnamese, 
                               WordType = @wordType, 
                               Phonetic = @phonetic, 
                               ExampleSentence = @example 
                               WHERE Id = @id";

                DatabaseHelper.ExecuteNonQuery(query,
                    new SqlParameter("@id", entry.Id),
                    new SqlParameter("@english", entry.EnglishWord.Trim().ToLower()),
                    new SqlParameter("@vietnamese", entry.VietnameseMeaning),
                    new SqlParameter("@wordType", (object)entry.WordType ?? DBNull.Value),
                    new SqlParameter("@phonetic", (object)entry.Phonetic ?? DBNull.Value),
                    new SqlParameter("@example", (object)entry.ExampleSentence ?? DBNull.Value));

                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Xóa từ khỏi từ điển
        /// </summary>
        public static bool DeleteWord(int id)
        {
            try
            {
                string query = "DELETE FROM Dictionary WHERE Id = @id";
                DatabaseHelper.ExecuteNonQuery(query, new SqlParameter("@id", id));
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Lấy tất cả từ trong từ điển
        /// </summary>
        public static List<DictionaryEntry> GetAllWords()
        {
            var results = new List<DictionaryEntry>();
            string query = "SELECT * FROM Dictionary ORDER BY EnglishWord";
            DataTable dt = DatabaseHelper.ExecuteQuery(query);

            foreach (DataRow row in dt.Rows)
            {
                results.Add(MapToEntry(row));
            }
            return results;
        }

        private static DictionaryEntry MapToEntry(DataRow row)
        {
            return new DictionaryEntry
            {
                Id = Convert.ToInt32(row["Id"]),
                EnglishWord = row["EnglishWord"].ToString(),
                VietnameseMeaning = row["VietnameseMeaning"].ToString(),
                WordType = row["WordType"] == DBNull.Value ? null : row["WordType"].ToString(),
                Phonetic = row["Phonetic"] == DBNull.Value ? null : row["Phonetic"].ToString(),
                ExampleSentence = row["ExampleSentence"] == DBNull.Value ? null : row["ExampleSentence"].ToString(),
                CreatedDate = Convert.ToDateTime(row["CreatedDate"]),
                IsUserAdded = Convert.ToBoolean(row["IsUserAdded"])
            };
        }
    }
}