using System;
using System.Data;
using System.Data.SqlClient;

namespace UcakRezervasyon.Managers
{
    // Veritabanı işlerini tek bir noktadan yönetmek için bu sınıfı kullanıyoruz.
    internal class DatabaseManager
    {
        private static DatabaseManager _instance;
        private string _connectionString;

        // Constructor private çünkü dışarıdan 'new' ile üretilmesini istemiyoruz (Singleton)
        private DatabaseManager()
        {
            // Şimdilik connection string'i buraya gömdüm. İleride App.config'e taşıyabiliriz.
            _connectionString = @"Server=HAYRUNNISA\SQLEXPRESS;Database=UcakBiletiDB;Integrated Security=true;";
        }

        // Projenin her yerinden aynı instance'a erişmek için
        public static DatabaseManager Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new DatabaseManager();
                return _instance;
            }
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

        // Select sorguları için genel metot (DataTable döner)
        public DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (parameters != null)
                            cmd.Parameters.AddRange(parameters);

                        conn.Open();
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt); // Gelen veriyi tabloya dolduruyoruz
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Veritabanı sorgu hatası: " + ex.Message);
            }
            return dt;
        }

        // Insert, Update, Delete işlemleri için (Etkilenen satır sayısını döner)
        public int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (parameters != null)
                            cmd.Parameters.AddRange(parameters);

                        conn.Open();
                        return cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Veritabanı işlem hatası: " + ex.Message);
            }
        }

        // Tek bir değer döndüren sorgular için (Örn: Count, ID alma vs.)
        public object ExecuteScalar(string query, SqlParameter[] parameters = null)
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (parameters != null)
                            cmd.Parameters.AddRange(parameters);

                        conn.Open();
                        return cmd.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Veritabanı scalar sorgu hatası: " + ex.Message);
            }
        }
    }
}