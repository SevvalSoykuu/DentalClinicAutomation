using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using Clinical.Types.Contracts;
using System.Data;

namespace Clinical.Business
{
    public class AppointmentBusiness
    {
        public List<AppointmentContract> GetAppointmentsByColumn(AppointmentRequest filter)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = DbHelper.CreateConnection())
            using (SqlCommand cmd = new SqlCommand("sel_AppointmentsByColumn", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@name", (object)filter.name ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@surname", (object)filter.surname ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DateFilterActive", (object)filter.DateFilterActive ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@InsertTimeFilter", (object)filter.InsertTimeFilter ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@StartDateTime", (object)filter.StartDateTime ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@EndDateTime", (object)filter.EndDateTime ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@StartInsertTime", (object)filter.StartInsertTime ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@EndInsertTime", (object)filter.EndInsertTime ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Status", !filter.DeletedFilterActive);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            List<AppointmentContract> list = new List<AppointmentContract>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(MapAppointment(row));
            }
            return list;
        }
        private AppointmentContract MapAppointment(DataRow row)
        {
            AppointmentContract a = new AppointmentContract();
            a.PatienId = DbHelper.GetInt(row, "PatienId");
            a.PatienAppointmentId = DbHelper.GetInt(row, "PatienAppointmentId");
            a.Status = DbHelper.GetInt(row, "Status");
            a.EmployeeId = DbHelper.GetInt(row, "EmployeeId");
            a.PatienFileId = DbHelper.GetNullableInt(row, "PatienFileId");
            a.InsertDateTime = DbHelper.GetNullableDate(row, "InsertDateTime");
            a.UpdateDateTime = DbHelper.GetNullableDate(row, "UpdateDateTime");
            a.AppointmentDate = DbHelper.GetNullableDate(row, "AppointmentDate");
            a.EndTime = DbHelper.GetNullableTime(row, "EndTime");
            a.StartTime = DbHelper.GetNullableTime(row, "StartTime");
            a.Description = DbHelper.GetString(row, "Description");
            a.ProcessTime = DbHelper.GetString(row, "ProcessTime");
            a.PatienName = DbHelper.GetString(row, "PatienName");
            a.DoctorName = DbHelper.GetString(row, "DoctorName");
            string surgeryColumn = row.Table.Columns.Contains("IsSurgeryRequired") ? "IsSurgeryRequired" : "RequiresSurgery";
            a.IsSurgeryRequired = DbHelper.GetBool(row, surgeryColumn);
            return a;
        }
        
        public AppointmentContract GetAppointmentById(int PatienAppointmentId)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = DbHelper.CreateConnection())
            using (SqlCommand cmd = new SqlCommand("sel_AppointmentById", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("PatienAppointmentId", PatienAppointmentId);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            if (dt.Rows.Count == 0) return null;
            return MapAppointment(dt.Rows[0]);
        }
        public void UpdateAppointmentFileId(int selectedPatienAppointmentId, int patienFileId)
        {
            using (SqlConnection conn = DbHelper.CreateConnection())
            using (SqlCommand cmd = new SqlCommand("upt_AppointmentFileId", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PatienFileId", patienFileId);
                cmd.Parameters.AddWithValue("@AppointmentId", selectedPatienAppointmentId);
                conn.Open();
                cmd.ExecuteNonQuery();    /*  System.Data.SqlClient.SqlException: 
                                           *  'Procedure or function 'upt_AppointmentFileId' expects parameter '@AppointmentId', which was not supplied.' */
            }
        }
        public void Delete(int PatienAppointmentId)
        {
            using (SqlConnection conn = DbHelper.CreateConnection())
            using (SqlCommand cmd = new SqlCommand("del_Appointments", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PatienAppointmentId", PatienAppointmentId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void Insert(AppointmentContract appointment)
        {
            using (SqlConnection conn = DbHelper.CreateConnection())
            using (SqlCommand cmd = new SqlCommand("insert_PatienAppointment", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PatienId", DbHelper.ToDb(appointment.PatienId));
                cmd.Parameters.AddWithValue("@EmployeeId", DbHelper.ToDb(appointment.EmployeeId));
                cmd.Parameters.AddWithValue("@AppointmentDate", DbHelper.ToDb(appointment.AppointmentDate));
                cmd.Parameters.AddWithValue("@StartTime", DbHelper.ToDb(appointment.StartTime));
                cmd.Parameters.AddWithValue("@EndTime", DbHelper.ToDb(appointment.EndTime));
                cmd.Parameters.AddWithValue("@Description", DbHelper.ToDb(appointment.Description));
                cmd.Parameters.AddWithValue("@RequiresSurgery", DbHelper.ToDb(appointment.IsSurgeryRequired));
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void Update(AppointmentContract appointment)
        {
            using (SqlConnection conn = DbHelper.CreateConnection())
            using (SqlCommand cmd = new SqlCommand("upt_PatienAppointment", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PatienAppointmentId", appointment.PatienAppointmentId);
                cmd.Parameters.AddWithValue("@PatienId", appointment.PatienId);
                cmd.Parameters.AddWithValue("@EmployeeId", appointment.EmployeeId);
                cmd.Parameters.AddWithValue("@Description", appointment.Description);
                cmd.Parameters.AddWithValue("@AppointmentDate", appointment.AppointmentDate);
                cmd.Parameters.AddWithValue("@UpdateDateTime", DateTime.Now);
                cmd.Parameters.AddWithValue("@RequiresSurgery", appointment.IsSurgeryRequired);
                cmd.Parameters.AddWithValue("@StartTime", appointment.StartTime);
                cmd.Parameters.AddWithValue("@EndTime", appointment.EndTime);
                cmd.Parameters.AddWithValue("@PatienFileId", appointment.PatienFileId > 0 ? (object)appointment.PatienFileId : DBNull.Value);
                 
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void DeleteAppointmentsForFile(int SelectedPatienAppointmentId)
        {
            using (SqlConnection conn = DbHelper.CreateConnection())
            using (SqlCommand cmd = new SqlCommand("del_AppointmentsForFile", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PatienAppointmentId", SelectedPatienAppointmentId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}

