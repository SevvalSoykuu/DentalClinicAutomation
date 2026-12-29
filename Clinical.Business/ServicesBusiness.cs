using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clinical.Types.Contracts;

namespace Clinical.Business
{
    public class ServicesBusiness
    {
        public List<ServicesContract> GetServiceByColumn(ServicesRequest filter)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = DbHelper.CreateConnection())
            using (SqlCommand cmd = new SqlCommand("sel_ServicesByColumn", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@checkDeleted", filter.checkDeleted);
                cmd.Parameters.AddWithValue("@checkServiceType", filter.checkServiceType);
                cmd.Parameters.AddWithValue("@ServiceTypeId", filter.ServiceTypeId);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
                List<ServicesContract> list = new List<ServicesContract>();
                foreach (DataRow row in dt.Rows)
                {
                    list.Add(MapService(row));
                }
                return list;
            }
        }
        private ServicesContract MapService(DataRow row)
        {
            ServicesContract s = new ServicesContract();
            s.ServiceId = DbHelper.GetInt(row, "ServiceId");
            s.InsertDateTime = DbHelper.GetNullableDate(row, "InsertDateTime");
            s.UpdateDateTime = DbHelper.GetNullableDate(row, "UpdateDateTime");
            s.Fee = DbHelper.GetNullableDecimal(row, "Fee");
            s.Description = DbHelper.GetString(row, "Description");
            s.ServiceTypeId = DbHelper.GetInt(row, "ServiceTypeId");
            return s;
        }
        public ServicesContract GetServiceById(int ServiceId)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = DbHelper.CreateConnection())
            using (SqlCommand cmd = new SqlCommand("sel_ServiceById", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ServiceId", ServiceId);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            if (dt.Rows.Count == 0) return null;
            return MapService(dt.Rows[0]);
        }

        public void Insert(ServicesContract service)
        {
            using (SqlConnection conn = DbHelper.CreateConnection())
            using (SqlCommand cmd = new SqlCommand("insert_Services", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Description", DbHelper.ToDb(service.Description));
                cmd.Parameters.AddWithValue("@ServiceTypeId", DbHelper.ToDb(service.ServiceTypeId));
                cmd.Parameters.AddWithValue("@Fee", DbHelper.ToDb(service.Fee));
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void Update(ServicesContract service)
        {
            using (SqlConnection conn = DbHelper.CreateConnection())
            using (SqlCommand cmd = new SqlCommand("upt_Services", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Description", DbHelper.ToDb(service.Description));
                cmd.Parameters.AddWithValue("@ServiceTypeId", DbHelper.ToDb(service.ServiceTypeId));
                cmd.Parameters.AddWithValue("@Fee", DbHelper.ToDb(service.Fee));
                cmd.Parameters.AddWithValue("@UpdateDateTime", DateTime.Now);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void Delete(int ServiceId)
        {
            using (SqlConnection conn = DbHelper.CreateConnection())
            using (SqlCommand cmd = new SqlCommand("del_Service", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ServiceId", ServiceId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

    }
}
