using System;
using Clinical.Types.Contracts;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinical.Business
{
    public class EmployeeTypeDrBusiness
    {
        public List<EmployeeTypeDrContract> GetDentistList()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = DbHelper.CreateConnection())
            using (SqlCommand cmd = new SqlCommand("sel_EmployeesByType", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            List<EmployeeTypeDrContract> list = new List<EmployeeTypeDrContract>();
            foreach (DataRow row in dt.Rows)
            {
                EmployeeTypeDrContract e = new EmployeeTypeDrContract();
                e.EmployeeId = DbHelper.GetInt(row, "EmployeeId");
                e.EmployeeName = DbHelper.GetString(row, "EmployeeName");
                list.Add(e);
            }
            return list;
        }
    }
}
