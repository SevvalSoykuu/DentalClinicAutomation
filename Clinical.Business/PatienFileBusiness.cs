using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clinical.Types.Contracts;

namespace Clinical.Business
{
    public class PatienFileBusiness
    {
        public List<PatienFileContract> GetPatienFileByColumn(PatienFileRequest filter)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = DbHelper.CreateConnection())
            using (SqlCommand cmd = new SqlCommand("sel_PatienFileByColumn", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Name", string.IsNullOrWhiteSpace(filter.Name) ? "" : "%" + filter.Name.Trim() + "%");
                cmd.Parameters.AddWithValue("@Surname", string.IsNullOrWhiteSpace(filter.Surname) ? "" : "%" + filter.Surname.Trim() + "%");
                cmd.Parameters.AddWithValue("@StartDate", (object)filter.StartDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@EndDate", (object)filter.EndDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DateFilterActive", filter.DateFilterActive);
                cmd.Parameters.AddWithValue("@Status", filter.Status);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            List<PatienFileContract> list = new List<PatienFileContract>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(MapPatienFile(row));
            }
            return list;
        }
        public PatienFileContract GetPatienFileById(int GetPatienFileByPatienId)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = DbHelper.CreateConnection())
            using (SqlCommand cmd = new SqlCommand("sel_PatienFileById", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PatienId", GetPatienFileByPatienId);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            if (dt.Rows.Count == 0)
                return null;
            return MapPatienFile(dt.Rows[0]);
        }
        private PatienFileContract MapPatienFile(DataRow row)
        {
            PatienFileContract patienFile = new PatienFileContract();
            patienFile.PatienFileId = DbHelper.GetNullableInt(row, "PatienFileId");
            patienFile.PatienId = DbHelper.GetNullableInt(row, "PatienId");
            patienFile.InsertDateTime = DbHelper.GetNullableDate(row, "InsertDateTime");
            patienFile.UpdateDateTime = DbHelper.GetNullableDate(row, "UpdateDateTime");
            patienFile.PatienName = DbHelper.GetString(row, "PatienName");
            return patienFile;
        }
        public int Insert(int patienId)
        {
            using (SqlConnection conn = DbHelper.CreateConnection())
            using (SqlCommand cmd = new SqlCommand("insert_PatienFile", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PatienId", patienId);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public void Delete(int PatienFileId)
        {
            using (SqlConnection conn = DbHelper.CreateConnection())
            using (SqlCommand cmd = new SqlCommand("del_PatienFile", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PatienFileId", PatienFileId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }


    }
}