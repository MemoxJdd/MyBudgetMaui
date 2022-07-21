using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace adonetsql
{
    public class UyeDal
    {
        SqlConnection _connection = new SqlConnection(
                @"server=hpjn6c6ren\mssqlserver01;initial catalog=SiteYonetim;integrated security=true");
        public List<Uye> GetAll()
        {

            ConnectionControl();
            SqlCommand command = new SqlCommand("select * from Uyeler",_connection);
            SqlDataReader reader = command.ExecuteReader();

           List<Uye> uyeler = new List<Uye>();

            while(reader.Read())
            {
                Uye uye = new Uye
                {
                    Id =Convert.ToInt32( reader["Id"]),
                    KategoriId = Convert.ToInt32(reader["KategoriId"]),
                    DaireId = Convert.ToInt32(reader["DaireId"]),
                    UyeAdSoyad = Convert.ToString(reader["UyeAdSoyad"]),
                    Telefon = Convert.ToString(reader["Telefon"]),
                    AidatTurId = Convert.ToInt32(reader["AidatTurId"])

                };
                uyeler.Add(uye);
            }

            reader.Close();
            _connection.Close();
            return uyeler;
        }
        public DataTable GetAll2()
        {
            ConnectionControl();
            SqlCommand command = new SqlCommand("select * from Uyeler", _connection);

            SqlDataReader reader = command.ExecuteReader();
            DataTable dataTable = new DataTable();
            dataTable.Load(reader);
            reader.Close();
            _connection.Close();
            return dataTable;
        }

        private void ConnectionControl()
        {
            if (_connection.State == ConnectionState.Closed)
            {
                _connection.Open();
            }
        }

        public void Add(Uye uye)
        {
            ConnectionControl();
            SqlCommand command = new SqlCommand(
                "Insert into Uyeler values(@KategoriId,@DaireId,@UyeAdSoyad,@AidatTurId,@Telefon)",_connection);
            command.Parameters.AddWithValue("@KategoriId", uye.KategoriId);
            command.Parameters.AddWithValue("@DaireId", uye.DaireId);
            command.Parameters.AddWithValue("@UyeAdSoyad", uye.UyeAdSoyad);
            command.Parameters.AddWithValue("@AidatTurId", uye.AidatTurId);
           command.Parameters.AddWithValue("@Telefon", uye.Telefon);
            command.ExecuteNonQuery();
            _connection.Close();
        }
    }
}
