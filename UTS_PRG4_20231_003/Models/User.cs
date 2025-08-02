using System.Data.SqlClient;
using System.Reflection.PortableExecutable;

namespace UTS_PRG4_20231_003.Models
{
    public class User
    {
        //alamat koneksi database
        private readonly string _connectionString;

        //koneksi sql
        private readonly SqlConnection connection;

        //constructor kelas yang akan kita gunakan untuk mengset-up connection string
        public User(IConfiguration configuration)
        {
            //mengambil konfigurasi connection string dari appsettings.json
            _connectionString = configuration.GetConnectionString("DefaultConnection");

            //koneksi sql menggunakan connection string
            connection = new SqlConnection(_connectionString);
        }

        public UserModel getDataByUsername_Password(string username, string password)
        {
            UserModel userModel = new UserModel();
            try
            {
                string query = "SELECT * FROM akun WHERE username = @p1 AND password = @p2";
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@p1", username);
                cmd.Parameters.AddWithValue("@p2", password);
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    userModel.nama = reader["namauser"].ToString();
                    userModel.username = reader["username"].ToString();
                    userModel.password = reader["password"].ToString();
                }
                else
                {
                    userModel.username = null;
                }

                reader.Close();
                connection.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return userModel;
        }
    }
}
