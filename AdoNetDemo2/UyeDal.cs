using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdoNetDemo2
{
    public class UyeDal
    {
                public List<Uye> GetAll()
        {
            SqlConnection connection = new SqlConnection(@"server=(localdb)\MSSQLLocalDB;Initial Catalog=Site_Yonetim;Integrated Security=True;;Pooling=False");



        }

        public void Add(Uye uye)
        {
            
        }
    }
}
