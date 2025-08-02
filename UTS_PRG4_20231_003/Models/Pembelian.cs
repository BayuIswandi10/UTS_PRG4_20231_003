using System.Data.SqlClient;

namespace UTS_PRG4_20231_003.Models
{
    public class Pembelian
    {
        private readonly string _connectionString;
        private readonly SqlConnection connection;

        public Pembelian(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
            connection = new SqlConnection(_connectionString);
        }

        public List<PembelianModel> GetAllData()
        {
            List<PembelianModel> beliList = new List<PembelianModel>();

            try
            {
                string query = "SELECT * FROM pembelian";
                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    PembelianModel pembelian = new PembelianModel()
                    {
                        id = Convert.ToInt32(reader["id_pemesanan"]),
                        id_mobil = Convert.ToInt32(reader["id_mobil"]),
                        jumlah = Convert.ToInt32(reader["jumlah_pembelian"]),
                    };
                    beliList.Add(pembelian);
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return beliList;
        }

        public List<MobilModel> GetAllMobil()
        {
            List<MobilModel> mobilList = new List<MobilModel>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                string query = "SELECT * FROM mobil";
                SqlCommand command = new SqlCommand(query, connection);
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    MobilModel mobil = new MobilModel()
                    {
                        Id = Convert.ToInt32(reader["id_mobil"]),
                        NamaMobil = reader["nama_mobil"].ToString(),
                        StokMobil = Convert.ToInt32(reader["stok_mobil"]),

                    };

                    mobilList.Add(mobil);
                }

                reader.Close();
            }
            return mobilList;
        }

        public PembelianModel getData(int id)
        {
            PembelianModel pembelianModel = new PembelianModel();
            try
            {
                string query = "select * from pembelian where id_pemesanan=@p1";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@p1", id);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                reader.Read();

                pembelianModel.id = Convert.ToInt32(reader["id_pemesanan"].ToString());
                pembelianModel.id_mobil = Convert.ToInt32(reader["id_mobil"].ToString());
                pembelianModel.jumlah = Convert.ToInt32(reader["jumlah_pembelian"].ToString());

                reader.Close();
                connection.Close();

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return pembelianModel;
        }

        public void insertData(PembelianModel pembelianModel)
        {
            try
            {
                string query = "INSERT INTO pembelian values (@id_mobil, @jumlah_pembelian)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@id_mobil", pembelianModel.id_mobil);
                command.Parameters.AddWithValue("@jumlah_pembelian", pembelianModel.jumlah);
                connection.Open();
                command.ExecuteNonQuery();
                connection.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void updateData(PembelianModel pembelianModel)
        {
            try
            {
                string query = " update pembelian " +
                    " set id_mobil = @p2 " +
                    ", jumlah_pembelian = @p3 " +

                    " where id_pemesanan = @p1 ";
                using SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@p1", pembelianModel.id);
                command.Parameters.AddWithValue("@p2", pembelianModel.id_mobil);
                command.Parameters.AddWithValue("@p3", pembelianModel.jumlah);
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
                string query = "delete from pembelian where id_pemesanan= @p1";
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
