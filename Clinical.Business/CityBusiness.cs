using Clinical.Types.Contracts;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinical.Business
{
    public class CityBusiness
    {
        public List<CityContract> GetCityByColumn(int status)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = DbHelper.CreateConnection())
            using (SqlCommand cmd = new SqlCommand("sel_CityByColumn", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Status", status);  
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            List<CityContract> list=new List<CityContract>();
            foreach(DataRow row in dt.Rows)
            {
                CityContract c = new CityContract();
                c.CityId = DbHelper.GetInt(row, "CityId");
                c.CityName =DbHelper.GetString(row, "CityName");
                list.Add(c);

            }
            return list;
        }
    }
}
