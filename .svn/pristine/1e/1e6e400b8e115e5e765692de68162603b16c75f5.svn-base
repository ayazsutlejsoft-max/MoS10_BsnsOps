using Dapper;
using Dapper.Contrib.Extensions;
using MySql.Data.MySqlClient;
using NTPS5.BsnsOps.Model;
using S5NTP.ErrorPublisher;
using System.Data;
//using System.Data.SqlClient;

namespace S5NTP.DBManagement
{
    public class DapperORM
    {
        private readonly string connectionString;
        private ApplicationDefaults _appDflts;
        S5NTPErrorPublisher errorpublish;
        public DapperORM(ApplicationDefaults configuration)
        {
            _appDflts = configuration;
            connectionString = Convert.ToString(_appDflts.ConnectionStrings.DBConnection);
            errorpublish = new S5NTPErrorPublisher(configuration);
        }

        //Sql Server
        //private static string connectionString = @"uid=sa;pwd=sa1234$;database=RestaurantManagement;server=DESKTOP-K1NNTUN";
        

        /// <summary>
        /// This is used to get scalar values using Stored Procedures
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="procedureName"></param>
        /// <param name="param"></param>
        /// <returns>
        /// int value
        /// </returns>
        public T ExecuteReturnScalar<T>(string procedureName, DynamicParameters? param)
        {
            #region Sql Connectivity
            //using (SqlConnection sqlConn = new SqlConnection(connectionString))
            //{
            //    sqlConn.Open();
            //    return (T)Convert.ChangeType(sqlConn.ExecuteScalar(procedureName, param, commandType: CommandType.StoredProcedure),typeof(T));
            //}
            #endregion

            #region MySql
            using (MySqlConnection sqlConn = new MySqlConnection(connectionString))
            {
                sqlConn.Open();
                return (T)Convert.ChangeType(sqlConn.ExecuteScalar(procedureName, param, commandType: CommandType.StoredProcedure, commandTimeout: _appDflts.TimeOut), typeof(T));
            }
            #endregion
        }

        /// <summary>
        /// this executes only when no return parameters are expected.
        /// this uses stored procedures
        /// this is used for DDL operations
        /// </summary>
        /// <param name="procedureName"></param>
        /// <param name="param"></param>
        public void ExecuteOnly(string procedureName, DynamicParameters? param)
        {
            #region Sql Connectivity
            //using(SqlConnection sqlConn = new SqlConnection(connectionString))
            //{
            //    sqlConn.Open();
            //    sqlConn.Execute(procedureName, param, commandType: CommandType.StoredProcedure);
            //}
            #endregion

            #region MySql
            using (MySqlConnection sqlConn = new MySqlConnection(connectionString))
            {
                sqlConn.Open();
                using (var scope = sqlConn.BeginTransaction())
                {
                    try
                    {                        
                        sqlConn.Execute(procedureName, param, commandType: CommandType.StoredProcedure, transaction: scope, commandTimeout: _appDflts.TimeOut);
                        scope.Commit();
                    }
                    catch
                    {
                        sqlConn.BeginTransaction().Rollback();
                    }
                }
                sqlConn.Close();
            }
            #endregion
        }
        /// <summary>
        /// this returns list of records using stored procedure
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="procedureName"></param>
        /// <param name="param"></param>
        /// <returns>
        /// list Data
        /// </returns>
        public IEnumerable<T> ReturnListData<T>(string procedureName, DynamicParameters? param)
        {
            #region Sql Connectivity
            //using (SqlConnection sqlConn = new SqlConnection(connectionString))
            //{
            //    sqlConn.Open();
            //    return sqlConn.Query<T>(procedureName, param, commandType: CommandType.StoredProcedure);
            //}
            #endregion

            #region MySql
            using (MySqlConnection sqlConn = new MySqlConnection(connectionString))
            {
                sqlConn.Open();
                return sqlConn.Query<T>(procedureName, param, commandType: CommandType.StoredProcedure, commandTimeout: _appDflts.TimeOut);
            }
            #endregion
        }

        /// <summary>
        /// Get All Records Generic Type using Dapper.Contrib
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="tableName"></param>
        /// <returns></returns>
        public IEnumerable<T> GetAllRecordsGenericList<T>() where T : class
        {
            List<T> LstObj = new();
            try
            {
                using (MySqlConnection connection = new(connectionString))
                {
                    connection.Open();
                    LstObj = connection.GetAll<T>(commandTimeout: _appDflts.TimeOut).ToList();
                }
            }
            catch(Exception ex)
            {
                errorpublish.ErrorPublish(ex, "", "");
            }
            return LstObj;
        }

        /// <summary>
        /// Insert Object Entity Generic Type using Dapper.Contrib 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="insObj"></param>
        /// <returns>
        /// inserted row id
        /// </returns>
        public int InsertGeneric<T>(T insObj) where T : class
        {
            int affectedRow = 0;
            try
            {
                using (MySqlConnection connection = new(connectionString))
                {
                    connection.Open();
                    affectedRow = (int)connection.Insert<T>(insObj);
                }
            }
            catch (Exception ex)
            {
                errorpublish.ErrorPublish(ex, "", "");

                if (ex.Message.Contains("Duplicate entry"))
                    affectedRow = -3;
            }
            return affectedRow;
        }

        /// <summary>
        /// Update Object Entity Generic Type using Dapper.Contrib 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="insObj"></param>
        /// <returns>
        /// true / false based on rows affected
        /// </returns>
        public int UpdateGeneric<T>(T insObj) where T : class
        {
            int affectedRow = -1;
            try
            {
                using (MySqlConnection connection = new(connectionString))
                {
                    connection.Open();
                    if (connection.Update<T>(insObj))
                        affectedRow = 0;
                }
            }
            catch (Exception ex)
            {
                errorpublish.ErrorPublish(ex, "", "");
                if (ex.Message.Contains("Duplicate entry"))
                    affectedRow = -3;
            }
            return affectedRow;
        }

        /// <summary>
        /// Delete Object Entity Generic Type using Dapper.Contrib 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="insObj"></param>
        /// <returns>
        /// true / false based on rows affected
        /// </returns>
        public bool DeleteGeneric<T>(T insObj) where T : class
        {
            bool affectedRow = false;
            try
            {
                using (MySqlConnection connection = new(connectionString))
                {
                    connection.Open();
                    affectedRow = connection.Delete<T>(insObj);
                }
            }
            catch (Exception ex)
            {
                errorpublish.ErrorPublish(ex, "", "");
            }
            return affectedRow;
        }
    }
}