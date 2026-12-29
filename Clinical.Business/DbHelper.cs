using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinical.Business
{
    internal static class DbHelper
    {
        private const string ConnectionString = @"Data Source=SEVVALL\MSSQLSERVER2;Initial Catalog =Hastane;Integrated Security=True;Connect Timeout=30";
        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(ConnectionString);
        }
        public static object ToDb(object value)
        {
            return value ?? DBNull.Value;
        }
        public static string GetString(DataRow row ,string column)
        {
            if (!row.Table.Columns.Contains(column) || row[column] == DBNull.Value)
                return null;
            return row[column].ToString();  
        }
        public static int GetInt(DataRow row, string column)
        {
            if (!row.Table.Columns.Contains(column) || row[column] == DBNull.Value)
                return 0;
            return Convert.ToInt32(row[column]);
        }
        public static TimeSpan? GetNullableTime(DataRow row ,string column)
        {
            if (!row.Table.Columns.Contains(column) || row[column] == DBNull.Value)
                return null;
            return (TimeSpan)row[column];
        }

        public static int? GetNullableInt(DataRow row, string column)
        {
            if (!row.Table.Columns.Contains(column) || row[column] == DBNull.Value)
                return null;
            return Convert.ToInt32(row[column]);
        }

        public static DateTime? GetNullableDate(DataRow row, string column)
        {
            if (!row.Table.Columns.Contains(column) || row[column] == DBNull.Value)
                return null;
            return Convert.ToDateTime(row[column]);
        }
        public static bool GetBool (DataRow row,string column)
        {
            if (!row.Table.Columns.Contains(column) || row[column] == DBNull.Value)
                return false;
            return Convert.ToBoolean(row[column]);
        }
        public static Decimal? GetNullableDecimal(DataRow row,string Column)
        {
            if (!row.Table.Columns.Contains(Column) || row[Column] == DBNull.Value)
                return null;
            return Convert.ToDecimal(row[Column]);
        }
    }
}
