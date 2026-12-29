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
    public class PatienBusiness
    {
        public List<PatienContract> GetPatienByColumn(PatienRequest filter)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = DbHelper.CreateConnection())
            using (SqlCommand cmd = new SqlCommand("Sel_PatienByColumn", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Name", (object)filter.Name ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Surname",(object)filter.Surname ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DateFiltreActive", filter.CheckDateFilter);
                cmd.Parameters.AddWithValue("@BeginDate", (object)filter.BeginDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@EndDate",(object)filter.EndDate ?? DBNull.Value);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }  
            }
            List<PatienContract> list = new List<PatienContract>();
            foreach(DataRow row in dt.Rows)
            {
                list.Add(MapPatien(row));
            }
            return list;
        }
        private PatienContract MapPatien(DataRow row)
        {
            PatienContract p = new PatienContract();
            p.PatienId = DbHelper.GetInt(row, "PatienId");
            p.Name=DbHelper.GetString(row, "Name");
            p.Surname = DbHelper.GetString(row,"Surname");
            p.BirthDay = DbHelper.GetNullableDate(row,"BirthDay");
            p.Adress=DbHelper.GetString(row,"Adress");
            p.InsertDateTime = DbHelper.GetNullableDate(row,"InsertDateTime");
            p.UpdateDateTime = DbHelper.GetNullableDate(row,"UpdateDateTime");
            p.Phone=DbHelper.GetString(row,"Phone");    
            p.DistrictName = DbHelper.GetString(row,"DistrictName");
            p.CityName = DbHelper.GetString(row,"CityName");
            p.Status=DbHelper.GetNullableInt(row,"Status");
            p.CityId=DbHelper.GetNullableInt(row,"CityId");
            p.DistrictId=DbHelper.GetNullableInt(row,"DistrictId");
            return p;
        }
        public PatienContract GetPatienById(int PatienId)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = DbHelper.CreateConnection())
            using (SqlCommand cmd = new SqlCommand("Sel_PatienById",conn))
            {
                cmd.CommandType=CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PatienId", PatienId);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            if (dt.Rows.Count == 0) { return null; }
            return MapPatien(dt.Rows[0]);
        }

        public void Insert(PatienContract patien)
        {
            using (SqlConnection conn = DbHelper.CreateConnection()) 
            using (SqlCommand cmd = new SqlCommand("insert_Patien", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Name",DbHelper.ToDb(patien.Name));
                cmd.Parameters.AddWithValue("@Surname", DbHelper.ToDb(patien.Surname));
                cmd.Parameters.AddWithValue("@BirthDay", DbHelper.ToDb(patien.BirthDay));
                cmd.Parameters.AddWithValue("@Phone", DbHelper.ToDb(patien.Phone));
                cmd.Parameters.AddWithValue("@Adress", DbHelper.ToDb(patien.Adress));
                cmd.Parameters.AddWithValue("@CityId", DbHelper.ToDb(patien.CityId));
                cmd.Parameters.AddWithValue("@DistrictId", DbHelper.ToDb(patien.DistrictId));
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void Delete(int PatienId)
        {
            using (SqlConnection conn =DbHelper.CreateConnection())
            using (SqlCommand cmd = new SqlCommand("del_Patien", conn))
            {
                cmd.CommandType= CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PatienId", PatienId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void Update(PatienContract patien)
        {
            using (SqlConnection conn = DbHelper.CreateConnection())
            using (SqlCommand cmd = new SqlCommand("upt_Patien",conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PatienId",patien.PatienId);
                cmd.Parameters.AddWithValue("@Name",DbHelper.ToDb(patien.Name));
                cmd.Parameters.AddWithValue("@Surname",DbHelper.ToDb(patien.Surname));
                cmd.Parameters.AddWithValue("@Phone",DbHelper.ToDb(patien.Phone));
                cmd.Parameters.AddWithValue("@Adress",DbHelper.ToDb(patien.Adress));
                cmd.Parameters.AddWithValue("@BirthDay",DbHelper.ToDb(patien.BirthDay));
                cmd.Parameters.AddWithValue("@UpdateDateTime", DateTime.Now);
                cmd.Parameters.AddWithValue("@CityId", DbHelper.ToDb(patien.CityId));
                cmd.Parameters.AddWithValue("@DistrictId", DbHelper.ToDb(patien.DistrictId));
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
