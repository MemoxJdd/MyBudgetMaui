using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdoNetDemo
{
    public class UyeDal
    {
            public DataTable GetAll()
             {
            SqlConnection connection = new SqlConnection(@"server=
            ( LAPTOP - JN6C6REN)\MSSQLSERVER01; Initial Catalog = SiteYonetim; Integrated Security = True;Pooling=False") ;
            if (connection.State == ConnectionState.Closed)
            {
                connection.Open();
            }
            SqlCommand command=new SqlCommand("select * from Uyeler",connection);
           SqlDataReader reader= command.ExecuteReader();
            DataTable datatable = new DataTable();
            datatable.Load(reader);
            reader.Close();
            connection.Close();
            return datatable;

        }

    }
}
