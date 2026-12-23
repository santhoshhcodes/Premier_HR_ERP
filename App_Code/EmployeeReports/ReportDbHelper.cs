using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

public class ReportDbHelper
{
    private readonly string _connStr;

    public ReportDbHelper()
    {
        _connStr = ConfigurationManager.AppSettings["ConnectionString"];
        if (string.IsNullOrEmpty(_connStr))
        {
            throw new InvalidOperationException("AppSettings['ConnectionString'] is missing in web.config.");
        }
    }

    public DataTable GetEmployees(string compCode, string locCode)
    {
        string sql = @"SELECT ExistingCode,
                              ExistingCode + ' - ' + ISNULL(FirstName, '') AS DisplayName
                       FROM Employee_Mst
                       WHERE CompCode = @CompCode AND LocCode = @LocCode
                       ORDER BY ExistingCode";

        SqlParameter[] parameters = new SqlParameter[]
        {
            new SqlParameter("@CompCode", compCode ?? string.Empty),
            new SqlParameter("@LocCode", locCode ?? string.Empty)
        };

        return ExecuteQuery(sql, parameters);
    }

    public DataTable GetDepartments(string compCode, string locCode)
    {
        string sql = @"SELECT DISTINCT DeptName
                       FROM Department_Mst
                       WHERE CompCode = @CompCode AND LocCode = @LocCode
                         AND ISNULL(DeptName, '') <> ''
                       ORDER BY DeptName";

        SqlParameter[] parameters = new SqlParameter[]
        {
            new SqlParameter("@CompCode", compCode ?? string.Empty),
            new SqlParameter("@LocCode", locCode ?? string.Empty)
        };

        return ExecuteQuery(sql, parameters);
    }

    public DataTable ExecuteQuery(string sql, SqlParameter[] parameters)
    {
        DataTable dt = new DataTable();
        using (SqlConnection con = new SqlConnection(_connStr))
        using (SqlCommand cmd = new SqlCommand(sql, con))
        {
            cmd.CommandTimeout = 120;
            if (parameters != null && parameters.Length > 0)
            {
                cmd.Parameters.AddRange(parameters);
            }
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                da.Fill(dt);
            }
        }
        return dt;
    }

    public DataTable ExecuteStoredProcedure(string spName, SqlParameter[] parameters)
    {
        DataTable dt = new DataTable();
        using (SqlConnection con = new SqlConnection(_connStr))
        using (SqlCommand cmd = new SqlCommand(spName, con))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 120;
            if (parameters != null && parameters.Length > 0)
            {
                cmd.Parameters.AddRange(parameters);
            }
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                da.Fill(dt);
            }
        }
        return dt;
    }
}
