using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace CallCenterATS.DataAccess
{
    public static class DbHelper
    {
        private static string ConnectionString => ConfigurationManager.ConnectionStrings["ATSConnection"].ConnectionString;
        public static SqlConnection GetConnection() => new SqlConnection(ConnectionString);

        public static DataTable GetTable(string sql, params SqlParameter[] parameters)
        {
            using (var cn = GetConnection())
            using (var cmd = new SqlCommand(sql, cn))
            using (var da = new SqlDataAdapter(cmd))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                try
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
                finally
                {
                    cmd.Parameters.Clear();
                }
            }
        }

        public static int Execute(string sql, params SqlParameter[] parameters)
        {
            using (var cn = GetConnection())
            using (var cmd = new SqlCommand(sql, cn))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                try
                {
                    cn.Open();
                    return cmd.ExecuteNonQuery();
                }
                finally
                {
                    cmd.Parameters.Clear();
                }
            }
        }

        public static object Scalar(string sql, params SqlParameter[] parameters)
        {
            using (var cn = GetConnection())
            using (var cmd = new SqlCommand(sql, cn))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                try
                {
                    cn.Open();
                    return cmd.ExecuteScalar();
                }
                finally
                {
                    cmd.Parameters.Clear();
                }
            }
        }

        public static SqlParameter P(string name, object value) =>
            new SqlParameter(name, value ?? DBNull.Value);
    }
}
