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
    public class DistrictBusiness
    {
       
        public List<DistrictContract> GetDistrictByColumn(int CityId ,int status)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = DbHelper.CreateConnection())
            using (SqlCommand cmd = new SqlCommand("sel_DistrictsByColumn", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CityId", CityId);
                cmd.Parameters.AddWithValue("@Status", status);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            List<DistrictContract> list = new List<DistrictContract>();
            foreach(DataRow row in dt.Rows)
            {
                DistrictContract d = new DistrictContract();
                d.DistrictId = DbHelper.GetInt(row,"DistrictId");
                d.DistrictName = DbHelper.GetString(row,"DistrictName");
                list.Add(d);
            }
            return list;
        }

    }
}
