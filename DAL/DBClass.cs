using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DBClass
    {
        static private object _synRoot = new Object();
        private static string _strConnection = string.Empty;

        static public string GetConnnection()
        {
            return System.Configuration.ConfigurationManager.ConnectionStrings["ConnectionString"].ToString();
            
        }
        static public string GetConnnectionETraining()
        {
            return System.Configuration.ConfigurationManager.ConnectionStrings["ETrainingConnectionString"].ToString();

        }
        static private DBClass _instance = null;
        private DBClass(string connectionString)
        {

        }

        static public DBClass GetInstance()
        {
            return GetInstance(null);
        }

        static public DBClass GetInstance(string connectionString)
        {

            if (_instance == null)
            {
                lock (_synRoot)
                {
                    if (_instance == null)
                    {

                        _instance = new DBClass(_strConnection);


                    }
                }
            }
            return _instance;
        }

        public DataSet ExecuteProcedureWithParameterForDataSet(string statementName, SqlParameter[] Parameter)
        {
            DataSet ds = new DataSet();

            using (SqlConnection con = new SqlConnection(GetConnnection()))
            {
                try
                {
                    SqlCommand oCommand = new SqlCommand();
                    oCommand.Connection = con;
                    oCommand.CommandText = statementName;
                    oCommand.CommandTimeout = 1200;
                    oCommand.CommandType = CommandType.StoredProcedure;
                    foreach (SqlParameter param in Parameter)
                    {
                        oCommand.Parameters.Add(param);
                    }

                    SqlDataAdapter adpt = new SqlDataAdapter(oCommand);

                    adpt.Fill(ds);
                    oCommand = null;
                    adpt = null;
                }
                catch (Exception e)
                {
                    ds = null;
                    throw new Exception("Error executing query '" + statementName + "' for object.  Cause: " + e.Message);
                }
            }
            return ds;
        }
        public int ExecuteNonQueryWithParameter(string statementName, SqlParameter[] Parameter)
        {
            int Result = 0;
            using (SqlConnection con = new SqlConnection(GetConnnection()))
            {
                try
                {
                    if (con.State == ConnectionState.Closed)
                    {
                        con.Open();
                    }
                    SqlCommand oCommand = new SqlCommand();
                    oCommand.Connection = con;
                    oCommand.CommandTimeout = 1200;
                    oCommand.CommandText = statementName;
                    oCommand.CommandType = CommandType.StoredProcedure;
                    foreach (SqlParameter param in Parameter)
                    {
                        oCommand.Parameters.Add(param);
                    }
                    Result = (Int32)oCommand.ExecuteNonQuery();
                }
                catch (Exception e)
                {

                    throw new Exception("Error executing query '" + statementName + "' for object.  Cause: " + e.Message);
                }
                finally
                {
                    con.Close();
                }
            }
            return Result;
        }
        public DataSet ExecuteProcedureForDataSet(string statementName)
        {
            DataSet ds = new DataSet();
            using (SqlConnection con = new SqlConnection(GetConnnection()))
            {
                try
                {
                    SqlCommand oCommand = new SqlCommand();
                    oCommand.Connection = con;
                    oCommand.CommandText = statementName;
                    oCommand.CommandTimeout = 1200;
                    oCommand.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter adpt = new SqlDataAdapter(oCommand);

                    adpt.Fill(ds);
                    oCommand = null;
                    adpt = null;
                }
                catch (Exception e)
                {
                    ds = null;
                    throw new Exception("Error executing query '" + statementName + "' for object.  Cause: " + e.Message);
                }
            }
            return ds;
        }
        public DataTable ExecuteProcedureWithParameterForDataTable(string statementName, SqlParameter[] Parameter)
        {

            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(GetConnnection()))
            {
                try
                {
                    SqlCommand oCommand = new SqlCommand();
                    oCommand.Connection = con;
                    oCommand.CommandText = statementName;
                    oCommand.CommandTimeout = 1200;
                    oCommand.CommandType = CommandType.StoredProcedure;
                    foreach (SqlParameter param in Parameter)
                    {
                        oCommand.Parameters.Add(param);
                    }

                    SqlDataAdapter adpt = new SqlDataAdapter(oCommand);

                    adpt.Fill(dt);

                    oCommand = null;
                    adpt = null;
                }
                catch (Exception e)
                {
                    dt = null;
                    throw new Exception("Error executing query '" + statementName + "' for object.  Cause: " + e.Message);
                }
            }
            return dt;
        }
        public DataTable ExecuteProcedureWithParameterForDataTable1(string statementName, SqlParameter[] Parameter)
        {

            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(GetConnnectionETraining()))
            {
                try
                {
                    SqlCommand oCommand = new SqlCommand();
                    oCommand.Connection = con;
                    oCommand.CommandText = statementName;
                    oCommand.CommandTimeout = 1200;
                    oCommand.CommandType = CommandType.StoredProcedure;
                    foreach (SqlParameter param in Parameter)
                    {
                        oCommand.Parameters.Add(param);
                    }

                    SqlDataAdapter adpt = new SqlDataAdapter(oCommand);

                    adpt.Fill(dt);

                    oCommand = null;
                    adpt = null;
                }
                catch (Exception e)
                {
                    dt = null;
                    throw new Exception("Error executing query '" + statementName + "' for object.  Cause: " + e.Message);
                }
            }
            return dt;
        }
        public DataTable ExecuteQueryForDataTable(string statementName)
        {


            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(GetConnnection()))
            {
                try
                {
                    SqlCommand command = new SqlCommand(statementName, conn);
                    SqlDataAdapter da = new SqlDataAdapter(command);
                    da.Fill(dt);

                    command = null;
                    da = null;
                }
                catch (Exception e)
                {
                    dt = null;
                    throw new Exception("Error executing query '" + statementName + "' for list.  Cause: " + e.Message);
                }

            }
            return dt;
        }

    }

}
