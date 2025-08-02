using System.Data.SqlClient;

namespace UTS_PRG4_20231_003.Models
{
    public class Mobil
    {
        private readonly string _connectionString;

        private readonly SqlConnection connection;

        public Mobil(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");

            connection = new SqlConnection(_connectionString);
        }

        public List<MobilModel> getAllData()
        {
            List<MobilModel> mobilList = new List<MobilModel>();
            try
            {
                string query = "select * from mobil";
                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    MobilModel mobil = new MobilModel
                    {
                        Id = Convert.ToInt32(reader["id_mobil"].ToString()),
                        NamaMobil = reader["nama_mobil"].ToString(),
                        StokMobil = Convert.ToInt32(reader["stok_mobil"].ToString()),

                    };
                    mobilList.Add(mobil);
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return mobilList;
        }
        public MobilModel getData(int id)
        {
            MobilModel mobilList = new MobilModel();
            try
            {
                string query = "select * from mobil where id_mobil=@p1";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@p1", id);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                reader.Read();
                mobilList.Id = Convert.ToInt32(reader["id_mobil"].ToString());
                mobilList.NamaMobil = reader["nama_mobil"].ToString();
                mobilList.StokMobil = Convert.ToInt32(reader["stok_mobil"].ToString());

                reader.Close();
                connection.Close();

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return mobilList;
        }
        public void insertData(MobilModel mobilList)
        {
            try
            {
                string query = "insert into mobil values(@p1,@p2)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@p1", mobilList.NamaMobil);
                command.Parameters.AddWithValue("@p2", mobilList.StokMobil);

                connection.Open();
                command.ExecuteNonQuery();
                connection.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        public void updatetData(MobilModel mobilModel)
        {
            try
            {
                string query = "update mobil " +
                    "set nama_mobil = @p2, " +
                    "stok_mobil = @p3 " +
                    "where id_mobil = @p1";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@p1", mobilModel.Id);
                command.Parameters.AddWithValue("@p2", mobilModel.NamaMobil);
                command.Parameters.AddWithValue("@p3", mobilModel.StokMobil);
                connection.Open();
                command.ExecuteNonQuery();
                connection.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void deleteData(int id)
        {
            try
            {
                string query = "delete from mobil where id_mobil= @p1";
                using SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@p1", id);
                connection.Open();
                command.ExecuteNonQuery();
                connection.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
